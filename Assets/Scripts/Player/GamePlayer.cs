using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using System.Collections.Generic;
using CustomInventory;
using System;
using System.Collections;
using System.Linq;

[RequireComponent(typeof(Player), typeof(CharacterController), typeof(AudioSource))]
public class GamePlayer : NetworkBehaviour
{
    public const float BASE_SPEED = 5f;
    public const int MAX_HEALTH = 100;
    public const int START_HEALTH = 1;
    public const uint RANGE_INIT_VALUE = 0;

    public const float MAX_PLANT_DISTANCE = 4f;

    //const int MIN_DISTACE_OF_OTHER_PLAYER_FOR_RESPAWN = 1;
    //const int RESPAWN_AFTER_DEATH = 3;//seconds

    private static readonly Color FREEZE_BODY_COLOR = Color.blue;
    private static readonly Color NORMAL_BODY_COLOR = Color.white;
    private static readonly Color UNDAMAGEABLE_BODY_COLOR = Color.red;

    private enum AnimationEnum
    {
        Chuze,
        //Rychlost,
        Smrt,
        Rychlost,
        Postoje,
        Respawn,
    }

    public static GamePlayer Local
    {
        get
        {
            if (Player.Local == null) return null;

            return Player.Local.GetComponent<GamePlayer>();
        }
    }

    public static IEnumerable<GamePlayer> GetAllPlayers()
    {
        return FindObjectsOfType<GamePlayer>();
    }

    public static IEnumerable<GamePlayer> GetAlivePlayers()
    {
        return GetAllPlayers().Where(x => !x.IsDead);
    }

    public class CooldownItem
    {
        public float Cooldown { get; private set; }
        public bool Ready { get { return Cooldown == 0; } }

        private float maxValue;

        public CooldownItem()
            : this(0) { }

        public CooldownItem(float cooldown)
        {
            SetCooldown(cooldown);
        }

        public float Percent()
        {
            return maxValue > 0 ? Cooldown / maxValue : 0;
        }

        public void DescreaseCooldown(float amount)
        {
            SetCooldown(Cooldown - amount);
        }

        public void SetCooldown(float cooldown)
        {
            maxValue = Cooldown = cooldown < 0 ? 0 : cooldown;
        }
    }

    [Command]
    public void CmdTakePickUp(PickUpEnum type)
    {
        PickUpController.GivePlayerServer(type, this);
    }

    #region Server Variables
    [SyncVar(hook = "OnChangeSpeedHook")]
    public float _speedServer;

    //[SyncVar]
    private uint _minRangeServer;

    [SyncVar(hook = "OnChangeHealthHook")]
    private int _healthServer;
    [SyncVar(hook = "OnChangeScoreHook")]
    private int _scoreServer;
    [SyncVar(hook = "OnChangeKillsHook")]
    private int _killsServer;
    [SyncVar(hook = "OnChangeDeathsHook")]
    private int _deathsServer;
    [SyncVar(hook = "OnChangeIsDeadHook")]
    private bool _isDeadServer;
    [SyncVar(hook = "OnChangeFreezeHook")]
    private bool _isFreezeServer;
    //private int cooldownValue;
    [SyncVar(hook = "OnChangeIsDamageableHook")]
    private bool _isDamageableServer;
    [SyncVar]
    private bool _canMoveAndPlantBombServer;
    [SyncVar]
    private bool _canRotateWithCameraServer;
    [SyncVar]
    private bool _isConnectedToGameServer;

    private Dictionary<NetworkInstanceId, uint> playerKills;

    #endregion

    public float plantDistance = 2.0f;

    public Player Player { get { return _player; } }
    public int Health { get { return _healthServer; } }

    public Camera PlayerCamera { get { return playerCamera; } }

    public CameraController CameraController { get { return cameraController; } }


    public void SetLayerForPlayerAndCamera(LayerEnum layer)
    {
        int cullingMask;
        switch (layer)
        {
            case LayerEnum.RemotePlayer:
                cullingMask = -1;
                break;
            default:
                cullingMask = Layer.ExcludeLayer(layer);
                break;
        }

        Layer.SetLayerRecursively(gameObject, layer);
        PlayerCamera.cullingMask = cullingMask;
    }

    //public void SetLayerForPlayerAndCamera(LayerEnum layer, int cameraCullingMask)
    //{
    //    Layer.SetLayerRecursively(gameObject, layer);
    //    PlayerCamera.cullingMask = cameraCullingMask;
    //}

    public uint MinRangeServer
    {
        get
        {
            return _minRangeServer;
        }

        private set
        {
            _minRangeServer = value;
        }
    }

    public bool IsDamageable
    {
        get { return _isDamageableServer; }
        private set
        {
            _isDamageableServer = value;
        }
    }

    //public PlayerGUI gui { get; private set; }
    public InventoryItem InventoryItem
    {
        get
        {
            return inventory.Current.Data;
        }
    }

    public Inventory Inventory
    {
        get { return inventory; }
    }

    public bool IsDeadServer
    {
        get
        {
            if (!isServer) throw new ArgumentException("Vlastnost IsDeadPlayer neni volana na serveru.");

            return _isDeadServer;
        }

        private set
        {
            if (!isServer) throw new ArgumentException("Vlastnost IsDeadPlayer nelze nastavit mimo server.");

            //if (value) SetAnimation(AnimationEnum.Smrt);
            //else SetAnimation(AnimationEnum.Respawn);

            _isDeadServer = value;
        }
    }

    public bool IsDead
    {
        get { return _isDeadServer; }
    }

    public int Score { get { return _scoreServer; } }
    public int Kills { get { return _killsServer; } }
    public int Deaths { get { return _deathsServer; } }

    public bool CanMoveAndPlant
    {
        get { return !IsDead && _canMoveAndPlantBombServer; }        
    }

    public bool CanRotateWithCamera
    {
        get { return _canRotateWithCameraServer; }
        //private set { _canRotateWithCameraServer = value; }
    }

    public bool IsFreezed
    {
        get { return _isFreezeServer; }
    }

#region "Events"
    public event Action<int> OnChangeHealth = delegate { };
    public event Action<int> OnChangeKills = delegate { };
    public event Action<int> OnChangeDeaths = delegate { };
    public event Action<int> OnChangeScore = delegate { };

    public event Action<float> OnChangeCooldown = delegate { };    
    public event Action<bool> OnChangeCanPlantBomb = delegate { };
    public event Action<bool> OnChangeIsDamageable = delegate { };

    public event Action OnDestroyEvent = delegate { };

    public event Action<bool> OnChangeIsDead = delegate { };
    public event Action OnDieEvent = delegate { };
    public event Action OnAliveEvent = delegate { };    

    public event Action OnFreeze = delegate { };
    public event Action OnUnFreeze = delegate { };

    public event Action OnInitLocalPlayer = delegate { };    
#endregion

    private Camera playerCamera;
    private CharacterController charController;
    //private CharacterMovement characterMovement;
    private CustomInventory.Inventory inventory;
    private Player _player;
    private Animator animator;
    private NetworkAnimator netAnimator;
    private Transform bodyTransform;

    private FloorController activeFloor;

    private SkinnedMeshRenderer playerBodyMesh;

    //private bool _isDeadLocal;

    //private float speed;
    //private 
    //server
    public bool CanPlantBombLocal
    {
        get { return !_waitForAnswerByServer && _canPlantBomb; }
        private set
        {
            _canPlantBomb = value;
            OnChangeCanPlantBomb(value);
        }
    }

    private bool WaitForAnswerByServer
    {
        get { return _waitForAnswerByServer; }
        set
        {
            _waitForAnswerByServer = value;
            //CanPlantBomb = Canl; !value;
        }
    }

    public bool IsConnectedToGameServer { get { return _isConnectedToGameServer; } }

    public object Where { get; internal set; }

    private List<NetworkInstanceId> hitByBombs;
    private Dictionary<DurationAbility, DurationAbilityController> buffsServer;

    private bool _canPlantBomb;
    private bool _waitForAnswerByServer;

    private Vector3 positionToPlantBombLocal;

    private GameObject gameOverGUI;
    private CameraController cameraController;

    private void Awake()
    {
        _player = GetComponent<Player>();
        playerBodyMesh = GetComponentInChildren<SkinnedMeshRenderer>();
        charController = GetComponentInChildren<CharacterController>(true);


        InitCameras();
        bodyTransform = transform.FindChild("Postava");
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        InitPlayerOnServer();
    }

    public override void OnStartLocalPlayer()
    {
        base.OnStartLocalPlayer();
        InitLocalplayer();
    }

    public void InitLocalplayer()
    {
        //if (Camera.main != null)
        //Utils.SetActive(Camera.main, false);

        cameraController.enabled = true;
        SetActiveCamera(true);
        activeCamera = playerCamera;        
        //characterMovement = GetComponent<CharacterMovement>();

        CanPlantBombLocal = false;

        Player.ChangeNicknameEvent += GameGUI.SetNicknameInGameMenu;

        InitInventoryLocal();
        OnInitLocalPlayer();
    }

    public override void OnStartClient()
    {
        InitAnimator();
    }

    private void Start()
    {
        ScoreTable.AddPlayer(this, _killsServer, _deathsServer, _scoreServer);        

        InitCameras();
        SetEventsForAllPlayers();

        if (isLocalPlayer)
        {
            GameGUI.Init(this);
            CmdConnectedToGame();
        }
        else
        {
            InitRemotePlayer();
        }

        if (isServer)
        {
            InitInventoryServer();
        }

    }

    private void InitRemotePlayer()
    {
        SetActiveCamera(false);
    }

    private void ChangeBodyToFreezeColor()
    {
        ChangeBodyColor(FREEZE_BODY_COLOR);
    }

    private void ChangeBodyToUndamageableColor()
    {
        ChangeBodyColor(UNDAMAGEABLE_BODY_COLOR);
    }

    private void ChangeBodyToNormalColor()
    {
        ChangeBodyColor(NORMAL_BODY_COLOR);
    }

    private void ChangeBodyColor(Color color)
    {
        playerBodyMesh.GetComponent<Renderer>().material.color = color;
    }

    private void InitPlayerOnServer()
    {
        _healthServer = START_HEALTH;
        _scoreServer = 0;
        _killsServer = 0;
        _deathsServer = 0;
        _isDamageableServer = true;
        _speedServer = BASE_SPEED;
        _canMoveAndPlantBombServer = true;
        _isConnectedToGameServer = false;

        MinRangeServer = RANGE_INIT_VALUE;
        hitByBombs = new List<NetworkInstanceId>();
        playerKills = new Dictionary<NetworkInstanceId, uint>();
        buffsServer = new Dictionary<DurationAbility, DurationAbilityController>(new DurationAbilityComparer());

        inventory = new CustomInventory.Inventory();

        inventory.OnRemoveItem += (item) =>
        {
            Utils.DestroyServer(item.gameObject);
        };

        Game.AddPlayer(this);
        OnDestroyEvent += () =>
        {   
            Game.RemovePlayer(this);
        };
    }

    private void InitInventoryLocal()
    {
        if (!isServer)
            inventory = new CustomInventory.Inventory();
    }

    private void InitAnimator()
    {
        animator = GetComponentInChildren<Animator>();
        netAnimator = GetComponentInChildren<NetworkAnimator>();

        //netAnimator.SetParameterAutoSend(0, true);
        //netAnimator.SetParameterAutoSend(1, true);
        netAnimator.SetParameterAutoSend(0, true);

        //netAnimator.SetTrigger(AnimationEnum.Chuze.ToString());
        //netAnimator.SetTrigger(AnimationEnum.Postoje.ToString());
        //netAnimator.SetTrigger(AnimationEnum.Rychlost.ToString());
        //netAnimator.SetTrigger(AnimationEnum.Smrt.ToString());

        //foreach (var param in Enum.GetValues(typeof(AnimationEnum)))
        //{
        //    netAnimator.SetParameterAutoSend((int)param, true);
        //}
    }

    //private List<Buff> buffs = new List<Buff>();
    //public void AddBuffServer(DurationAbility ability)
    //{
    //    var buff = new Buff(ability);

    //    RemoveBuff(buff);

    //    buffs.Add(buff);

    //    buff.Apply();

    //    TargetAddBuff(connectionToClient, buff.Ability.Icon.name, buff.Ability.Duration);
    //}    

    //[TargetRpc]
    //private void TargetAddBuff(NetworkConnection conn, string iconName, float duration)
    //{
    //    var bc = Prefab.Instantiate<BuffController>("Buff/Buff");

    //    bc.Init(iconName, duration);
    //}

    //private void RemoveBuff(Buff item)
    //{
    //    var removingBuff = buffs.Find( x => x.Equals(item));

    //    if (removingBuff == null) return;

    //    removingBuff.Debuff();        

    //    buffs.Remove(removingBuff);
    //}

    /*
    public void AddToInventory(BombController bomb, int count)
    {
        inventory.Add(new InventoryItem(bomb), count);
    }*/

    //public void AddToInventory(string bombName, int count)
    //{
    //    var newItem = InventoryItem.New(bombName);
    //    GameGUI.AppendToInventory(newItem);
    //    inventory.Add(newItem, count);
    //}

    public bool ExistBuffServer(DurationAbility buff)
    {
        return buffsServer.ContainsKey(buff);
    }

    public bool ExistBuffServer(DurationAbilityEnum durationAbilityType)
    {
        return buffsServer.Where(x => DurationAbility.Compare(x.Key, durationAbilityType)).Count() > 0;
    }

    public void AddBuffServer(DurationAbilityController buffController)
    {
        buffsServer.Add(buffController.Ability, buffController);
        buffController.OnExpiredServer += (x) => buffsServer.Remove(x);
    }

    public DurationAbilityController GetBuffServer(DurationAbilityEnum durationAbilityType)
    {
        return buffsServer.Where(x => DurationAbilityComparer.Compare(x.Key, durationAbilityType)).Select(x => x.Value).FirstOrDefault();
    }

    public DurationAbilityController GetBuffServer(DurationAbility buff)
    {
        return buffsServer[buff];
    }

    private void RemoveAllBuffsServer()
    {
        var buffs = buffsServer.Values.ToArray();
        foreach (DurationAbilityController buffController in buffs)
        {
            buffController.ExpireServer();
        }
    }

    //public void AddDurationAbilityServer(DurationAbility durationAbility)
    //{
    //    if (!isServer) return;

    //    AddBuffServer(durationAbility);
    //}

    //[Command]
    //public void CmdGiveSpeed(float amount)
    //{
    //    GiveSpeedServer(amount);
    //}

    public void GiveSpeedServer(float amount)
    {
        if (!isServer) return;

        _speedServer += amount;
    }

    public void FreezeServer()
    {
        if (!isServer) return;
        _isFreezeServer = true;
    }

    public void UnFreezeServer()
    {
        if (!isServer) return;
        _isFreezeServer = false;
    }

    public void SetDamageableServer(bool value)
    {
        IsDamageable = value;
    }

    public void SetCanRotateWithCameraServer(bool value)
    {
        _canRotateWithCameraServer = value;
    }

    private void SetEventsForAllPlayers()
    {
        OnFreeze += ChangeBodyToFreezeColor;
        OnUnFreeze += ChangeBodyToNormalColor;

        OnChangeIsDamageable += (value) =>
        {
            if (value)
                ChangeBodyToNormalColor();
            else
                ChangeBodyToUndamageableColor();
        };
    }

    private void InitInventoryServer()
    {
        inventory.RemoveAllExpectFirst();
        TargetClearInventory(connectionToClient);
        AddToInventoryServer(Bomb.DEFAULT);
    }

    [TargetRpc]
    private void TargetClearInventory(NetworkConnection conn)
    {
        inventory.RemoveAllExpectFirst();
    }

    //public void AddToInventoryServer(string bombName)
    //{
    //    AddToInventoryServer(bombName, Inventory.Inventory.COUNT_INFINITE);
    //}

    public void AddToInventoryServer(Bomb bomb)
    {
        AddToInventoryServer(bomb, Inventory.COUNT_INFINITE);
    }

    public void AddToInventoryServer(Bomb bomb, int count)
    {
        //AddToInventory(bombName, Inventory.Inventory.COUNT_INFINITE);      
        var newItem = inventory[bomb.name];
        if (newItem == null)
        {
            newItem = InventoryItem.SpawnServer(bomb, this);

            if (newItem == null) return;
        }

        if (connectionToClient.hostId == -1)
        {//host
            AddToInventory(newItem, count);
        }
        else
        {
            inventory.Add(newItem, count);//pridani i na server
            TargetAddToInventory(connectionToClient, newItem.netId, count);
        }
    }

    [TargetRpc]
    private void TargetAddToInventory(NetworkConnection conn, NetworkInstanceId itemNetId, int count)
    {
        var item = Utils.FindComponentOnClientByNetId<InventoryItem>(itemNetId);
        AddToInventory(item, count);
    }

    private void AddToInventory(InventoryItem item, int count)
    {
        //GameGUI.AppendToInventory(item);        
        inventory.Add(item, count);
    }

    private void Update()
    {
        if (!isLocalPlayer || GameController.GameOver) return;

        //Debug.LogFormat("Dead: {0} Grounded: {1}", IsDead, charController.isGrounded);

        if (Input.GetKeyDown(Keymap.GameMenu))
        {
            GameGUI.ToggleGameMenu();
        }

        if (!GameGUI.IsOpenGameMenu)
        {
            ToggleScoreTable();

            if (Input.GetAxis("Mouse ScrollWheel") != 0)
            {
                if (Input.GetAxis("Mouse ScrollWheel") < 0)
                {
                    inventory.ToPrev();
                }
                else
                {
                    inventory.ToNext();
                }

                //zkouska(ref transform.rotation);
            }
        }

        if (!CanMoveAndPlant)
        {
            //charController.Move(Vector3.zero);            
            return;
        }

        if (Input.GetKeyDown(Keymap.SwitchCamera))
        {
            SwitchCamera();
        }

        if (IsFreezed) return;

        if (GameGUI.IsOpenGameMenu) return;

        if (Input.GetButtonDown(Keymap.Fire) && CanPlantBombLocal && InventoryItem.IsReady)
        {
            TryPlantBomb();
        }

        Move();
        MoveAnimation();
    }

    private void LateUpdate()
    {
        if (!isLocalPlayer || !CanMoveAndPlant) return;

        InActiveFloor();

        if (!WaitForAnswerByServer)
        {
            Ray ray = activeCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit))
            {//hrac miri na nejaky objekt               
                FloorController closestFloor;
#if DEBUG
                //print("Raycast HIT (TAG): "+hit.transform.tag);
#endif
                if (Utils.CompareTag(hit.transform, TagEnum.Ground)
                    && hit.distance <= MAX_PLANT_DISTANCE
                    && BombController.IsPositionValidForBomb(hit.point, out closestFloor)
                    )//miri na policko do urcite vzdalenosti
                {
                    if (!CanPlantBombLocal)
                    {
                        CanPlantBombLocal = true;
                    }

                    ActiveFloor(closestFloor);
                    return;
                }
            }
        }

        if (CanPlantBombLocal)
        {
            CanPlantBombLocal = false;
        }
    }

    private void InActiveFloor()
    {
        if (activeFloor == null) return;

        activeFloor.SetHighlight(false);
        activeFloor = null;
    }

    private void ActiveFloor(FloorController floor)
    {
        if (floor == null) return;

        positionToPlantBombLocal = floor.transform.position;
        floor.SetHighlight(true);
        activeFloor = floor;
    }

    /*
// Use this for initialization
void Awake() {

   SetStaticLocalPlayer();

   //gui
   gui = new PlayerGUI("Canvas/GUI/GameGUI");

   //inventory
   inventory = new Inventory<BombController>();
   inventory.Add(Resources.Load<BombController>("Prefabs/BasicBomb"), 0);

   hitBombs = new LinkedList<int>();

   //gameobjects
   gameOverGUI = GameObject.Find("GUI/GameOverGUI");

   //components
   rb = GetComponent<Rigidbody>();
   playerCamera = transform.GetComponentInChildren<Camera>();
   charController = GetComponent<CharacterController>();        

   //variables
   gameOverGUI.SetActive(false);
   Immortal(false);
   speed = BASE_SPEED;

   inventory.ChangeCurrent += (obj, evt) =>
   {
       var item = inventory.Current;
       BombController bomb = item.Data;
       int count = item.Count;

       gui.bombImage.sprite = Resources.Load<Sprite>("Images/" + bomb.name);
       gui.ammoText.text = count == 0 ? ('\u221E').ToString() : count.ToString();

       gui.spinBombImage.fillAmount = bomb.Cooldown.Percent;

       //health
       //gui.healthText.text = statsController.health + " / " + statsController.maxHealth;
   };
   inventory.ChangeCurrentCount += (item) =>
   {
       int count = item.Count;
       gui.ammoText.text = count == 0 ? ('\u221E').ToString() : count.ToString();
   };
}

void OnGUI()
{
   gui.cooldownBombText.text = Mathf.Ceil(inventory.Current.Data.Cooldown.Value).ToString();

   //score        
   gui.scoreText.text = score.ToString();

   //bomb
   BombController bomb = inventory.Current.Data;

   //if (item.cooldown > 0 && !gui.cooldownBomb.activeSelf)
   if (bomb.IsReady)
   {
       gui.cooldownBomb.SetActive(true);//show cooldown spin and timer            
   }
}

// Update is called once per frame
void Update () {

   print(isLocalPlayer);
   if (Game.IsPause())
       return;

   if (!IsAlive)
       gameOver();

   BombController bomb = inventory.Current.Data;

   if (Input.GetButtonDown("Fire1") && bomb.IsReady && currentField != null && currentField.IsFree())
   {
       plantBomb(currentField);      
   }

   if (Input.GetAxis("Mouse ScrollWheel") != 0)
   {
       if (Input.GetAxis("Mouse ScrollWheel") < 0)
       {
           inventory.ToPrev();
       }
       else
       {
           inventory.ToNext();
       }

       //zkouska(ref transform.rotation);
   }        
   showRadius();        
}
*/

    private void Move()
    {
        if (!charController.enabled) return;

        var forward = Input.GetKey(Keymap.Forward);
        var backward = Input.GetKey(Keymap.Backward);
        var left = Input.GetKey(Keymap.Left);
        var right = Input.GetKey(Keymap.Right);

        float vertical = forward == backward ? 0 : forward ? 1 : -1;
        float horizontal = left == right ? 0 : right ? 1 : -1;
        float movement = _speedServer * Time.deltaTime;
        Vector3 position = transform.forward * vertical * movement;

        position += transform.right * horizontal * movement;

        charController.Move(position);

        //characterMovement.Move(position);

        float newAngle = 0;

        if (left != right)
        {
            if (forward == backward)
            {
                newAngle = left ? -90 : 90;
            }
            else
            {
                if (left)
                    newAngle = forward ? -45 : 45;
                else
                    newAngle = backward ? -45 : 45;
            }
        }

        if (newAngle != 0 || bodyTransform.rotation != transform.rotation)
            bodyTransform.rotation = transform.rotation * Quaternion.Euler(0f, newAngle, 0f);
    }

    private void MoveAnimation()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        var animationSpeed = vertical * _speedServer;

        if (animationSpeed == 0)
        {
            SetAnimation(AnimationEnum.Postoje);
        }
        else
        {
            SetAnimation(AnimationEnum.Chuze);
            SetAnimation(AnimationEnum.Rychlost, animationSpeed);
            //animator.SetFloat("Rychlost", animationSpeed);            
        }

        //if (Input.GetKeyDown(Keymap.Forward))
        //{//forward
        //    SetAnimation(AnimationEnum.Chuze);
        //    SetAnimation(AnimationEnum.Rychlost, speed);
        //}
        //else if (Input.GetKeyUp(Keymap.Forward))
        //{
        //    SetAnimation(AnimationEnum.Postoje);
        //}


        //if (Input.GetKeyDown(Keymap.Backward))
        //{//backward
        //    SetAnimation(AnimationEnum.Chuze);
        //    SetAnimation(AnimationEnum.Rychlost, -1 * speed);
        //}
        //else if (Input.GetKeyUp(Keymap.Backward))
        //{
        //    SetAnimation(AnimationEnum.Postoje);
        //}


        //if (Input.GetKeyDown(Keymap.Left))
        //{//left
        //    SetAnimation(AnimationEnum.Chuze);
        //    SetAnimation(AnimationEnum.Rychlost, -1 * speed);
        //}
        //else if (Input.GetKeyUp(Keymap.Left))
        //{
        //    SetAnimation(AnimationEnum.Postoje);
        //}


        //if (Input.GetKeyDown(Keymap.Right))
        //{//right
        //    SetAnimation(AnimationEnum.Chuze);
        //    SetAnimation(AnimationEnum.Rychlost, speed);
        //}
        //else if (Input.GetKeyUp(Keymap.Right))
        //{
        //    SetAnimation(AnimationEnum.Postoje);
        //}

    }

    private void ToggleScoreTable()
    {
        var show = Input.GetKey(Keymap.ScoreTable);
        ScoreTable.Show(show);
    }

    private void SetAnimation(string name)
    {
        netAnimator.SetTrigger(name);
    }

    private void SetAnimation(AnimationEnum animation)
    {
        SetAnimation(animation.ToString());
    }

    //private void SetAnimation(AnimationEnum animation, bool value)
    //{
    //    netAnimator.SetBool(animation.ToString(), value);
    //}

    private void SetAnimation(AnimationEnum animation, float value)
    {
        var animationString = animation.ToString();
        animator.SetFloat(animationString, value);
        netAnimator.SetParameterAutoSend(animator.GetLayerIndex(animationString), true);        
    }

    private void SetAnimationServerToAllClients(AnimationEnum animation)
    {
        //animator.SetTrigger(animation.ToString());
        RpcSetAnimation(animation.ToString());
    }

    [ClientRpc]
    private void RpcSetAnimation(string name)
    {
        animator.SetTrigger(name);
        netAnimator.SetTrigger(name);
    }

    public void GiveHealthServer(int amount)
    {
        if (_healthServer + amount < MAX_HEALTH)
            amount += _healthServer;
        else
            amount = MAX_HEALTH;

        SetHealthServer(amount);
    }

    private void SetHealthServer(int amount)
    {
        if (amount < 0) throw new ArgumentException("Hodnota zdraví nemůže být menší než nula.");

        _healthServer = amount;
    }

    private void TakeDamageServer(int amount)
    {
        TakeDamageServer(amount, null);
    }

    private void TakeDamageServer(int amount, Action action)
    {
        if (_healthServer - amount <= 0)
        {
            _healthServer = 0;
            _deathsServer++;

            DieServer();

            if (action != null)
            {
                action();
            }
        }
        else
        {
            _healthServer -= amount;
            //PlayClipMessage.SendToAll(SoundEnum.Hurt, transform.position, 5);
            RpcPlaySound(SoundEnum.Hurt);
        }
    }

    public void TakeDamageServer(BombController bomb)
    {
        if (!isServer || !IsDamageable || IsDeadServer)
            return;

        var bombNetId = bomb.netId;

        if (GetHitByBombServer(bombNetId)) return;//stejnou bombou byl jiz zasazen

        var amount = bomb.Damage;

        if (IsFreezed)
        {
            //UnFreezeServer();
            var freezeBuff = GetBuffServer(DurationAbilityEnum.Freeze);
            if (freezeBuff != null)
            {
                freezeBuff.ExpireServer();
            }
            else
            {
                UnFreezeServer();
            }
        }

        TakeDamageServer(bomb.Damage, () => GiveKillByBombServer(Utils.FindComponentOnServerByNetId<BombController>(bombNetId)));

        //if (_healthServer - amount <= 0)
        //{
        //    _healthServer = 0;
        //    _deathsServer++;

        //    DieServer();

        //    GiveKillByBombServer(Utils.FindComponentOnServerByNetId<BombController>(bombNetId));
        //}
        //else
        //{
        //    _healthServer -= amount;
        //    //PlayClipMessage.SendToAll(SoundEnum.Hurt, transform.position, 5);
        //    RpcPlaySound(SoundEnum.Hurt);
        //}

    }

    public void PlaySoundStep()
    {
        CmdPlaySound(SoundEnum.FootStep);
    }

    [Command]
    private void CmdPlaySound(SoundEnum sound)
    {
        RpcPlaySound(sound);
    }

    [ClientRpc]
    private void RpcPlaySound(SoundEnum sound)
    {
        var audio = GetComponent<AudioSource>();
        audio.clip = Sound.Load(sound);
        audio.Play();
    }

    public bool GetHitByBombServer(NetworkInstanceId bombNetId)
    {
        foreach (var netId in hitByBombs)
        {
            if (netId == bombNetId)
                return true;
        }

        hitByBombs.Add(bombNetId);

        return false;
    }

    private void CmdConnectedToGame()
    {
        _isConnectedToGameServer = true;
    }

    [Command]
    public void CmdKill()
    {
        TakeDamageServer(Health);
    }
    
    public void CanMoveAndPlantServer(bool value)
    {
        if (!isServer)
            throw new NotSupportedException("GamePlayer.CanMoveAndPlantServer je volana na strane klienta.");

        _canMoveAndPlantBombServer = value;
    }

    private void GiveKillByBombServer(BombController bomb)
    {
        if (!isServer) return;

        var gamePlayer = bomb.Owner;

        if (gamePlayer != this)
        {
            gamePlayer._killsServer++;
        }

        GiveScoreForPlayerServer(gamePlayer);
    }

    private void GiveScoreForPlayerServer(GamePlayer gamePlayer)
    {
        if (!isServer) return;

        ScoreType scoreType;

        if (gamePlayer == this)
        {
            scoreType = ScoreType.SELF_KILL;
        }
        else
        {
            scoreType = ScoreType.KILL;
        }

        gamePlayer.GiveScoreServer(scoreType);
    }

    public void GiveScoreServer(ScoreType score)
    {
        _scoreServer += score.ToNumber();
    }

    private void DieServer()
    {
        IsDeadServer = true;
        SetAnimationServerToAllClients(AnimationEnum.Smrt);

        if (connectionToClient != null)
        {
            TargetDie(connectionToClient);
        }

        RemoveAllBuffsServer();
        //PlayClipMessage.SendToAll(SoundEnum.Die, transform.position);
        RpcPlaySound(SoundEnum.Die);
        //TryRespawnFor(RESPAWN_AFTER_DEATH);
    }

    [TargetRpc]
    private void TargetDie(NetworkConnection conn)
    {
        InActiveFloor();
    }

    //private void StartRespawnTimer()
    //{
    //    StartCoroutine(Utils.ActionEverySecondCoroutine(RESPAWN_AFTER_DEATH, RespawnTimer));
    //}

    #region "Respawn"
    public void RespawnServer(Transform transform)
    {
        RpcSetPosition(transform.position, transform.rotation);
        //SetAnimation(AnimationEnum.Respawn);
        SetAnimationServerToAllClients(AnimationEnum.Respawn);
        AlertWindow.CloseForPlayer(this);
        InitAliveServer();
        if (connectionToClient != null)
            TargetRespawn(connectionToClient);
        else
            RespawnClient();
    }

    [TargetRpc]
    private void TargetRespawn(NetworkConnection conn)
    {
        RespawnClient();
    }

    private void RespawnClient()
    {
        //CameraHelper.SetupCurrent(PlayerCamera);
        CameraController.SetFirstPersonView();
    }

    //private void TryRespawnFor(int seconds)
    //{
    //    StartCoroutine(Utils.ActionForCoroutine(seconds, RespawnServer));
    //}
    //private void RespawnServer()
    //{
    //    const int NEXT_TRY = 5;

    //    var freeSpawns = SpawnController.GetAllFreeSpawns();

    //    if (freeSpawns.Length == 0)
    //    {
    //        AlertWindow.ShowForPlayer("Zatím neexistuje žádné bezpečné místo na zrození. Chvilku strpení...", this);
    //        TryRespawnFor(NEXT_TRY);
    //    }
    //    else
    //    {            
    //        var i = SpawnRadom.Next(freeSpawns.Length);
    //        var newSpawn = freeSpawns[i].transform;
    //        RpcSetPosition(newSpawn.position, newSpawn.rotation);
    //        SetAnimationServerToAllClients(AnimationEnum.Respawn);
    //        AlertWindow.CloseForPlayer(this);
    //        InitAliveServer();
    //    }
    //}

    //private void RespawnTimer(int second)
    //{
    //    GameGUI.ShowRespawnTimer(true);
    //    GameGUI.SetRespawnTimer(second);        

    //    if (second == 0)
    //    {
    //        GameGUI.ShowRespawnTimer(false);
    //    }
    //}
    #endregion;  

    private void InitAliveServer()
    {
        InitInventoryServer();
        SetHealthServer(START_HEALTH);
        IsDeadServer = false;
    }

    [ClientRpc]
    private void RpcSetPosition(Vector3 spawnPosition, Quaternion rotation)
    {
        transform.position = spawnPosition;
        transform.rotation = rotation;
    }

    public void KilledBy(GamePlayer enemy)
    {
        CmdKilledBy(enemy.netId);
    }

    public void GiveRangeServer(uint range)
    {
        if (range > 0)
            MinRangeServer = range;
    }

    public void ResetRangeServer()
    {
        MinRangeServer = RANGE_INIT_VALUE;
    }

    /// <summary>
    /// Polozi bombu pokud na pozici miste neni zadny object, jinak se nic nestane
    /// </summary>
    /// <param name="field"></param>
    private bool TryPlantBomb()
    {
        Vector3 playerPosition = transform.position;
        //Vector3 bombPosition = new Vector3(playerPosition.x, BombController.BOMB_SPAWN_Y, playerPosition.z) + transform.forward * 2;
        InventoryItem item = inventory.Current.Data;
        BombController bomb = item.Bomb;

        if (!item.IsReady || !CanPlantBombLocal)
        {//bomb ma jeste stale cooldown nebo na miste kde ma byt polozena je prekazka (bomba, explosionBox, zed, atd.)
            return false;
        }

        var bombName = inventory.Current.Data.BombName;
        var bombRotation = transform.rotation;

        WaitForAnswerByServer = true;

        CmdSpawnBomb(bombName, positionToPlantBombLocal, bombRotation);

        return true;
    }

    private void SpawnBombServer(string bombName, Vector3 bombPosition, Quaternion rotation)
    {
        if (!isServer) return;

        var item = inventory[bombName];
        FloorController closestFloor;

        if (!item.IsReady || !BombController.IsPositionValidForBomb(bombPosition, out closestFloor))
        {
            TargetBombWasNotPlanted(connectionToClient);
            return;
        }

        BombController.InstantiateAndSpawnServer(item.Bomb, closestFloor.transform.position, closestFloor.transform.rotation, this);

        if (connectionToClient.hostId != -1)//neni host
            TargetBombWasPlanted(connectionToClient, bombName);
        else//host
            WaitForAnswerByServer = false;

        item.StartCooldownServer();
        inventory.RemoveCount(bombName);
    }

    [TargetRpc]
    private void TargetBombWasNotPlanted(NetworkConnection conn)
    {
        WaitForAnswerByServer = false;
    }

    [TargetRpc]
    private void TargetBombWasPlanted(NetworkConnection conn, string bombName)
    {
        var item = inventory[bombName];
        inventory.RemoveCount(bombName);
        item.StartCooldownClient();
        WaitForAnswerByServer = false;
    }

    [Command]
    private void CmdSpawnBomb(string bombName, Vector3 bombPosition, Quaternion rotation)
    {
        SpawnBombServer(bombName, bombPosition, rotation);
    }

    [Command]
    public void CmdGiveScore(ScoreType score)
    {
        GiveScoreServer(score);
    }

    [Command]
    private void CmdKilledBy(NetworkInstanceId enemyNetId)
    {
        if (!playerKills.ContainsKey(enemyNetId))
        {//hrac byl zabit nepritelem poprve            
            playerKills[enemyNetId] = 0;
        }
        else
        {//hrac byl zabit nepritelem vicekrat
            playerKills[enemyNetId]++;
        }

        _killsServer++;
    }

    public void RenderBody(bool value)
    {
        //Utils.SetActive(GetComponentInChildren<SkinnedMeshRenderer>().gameObject, value);
    }

    //private void showRadius()
    //{
    //    uint range = inventory.Current.Data.Bomb.Range;

    //    //if (range < minBombRange)
    //    //    range = minBombRange;

    //    if (currentField != null)
    //    {
    //        currentField.hideRangeOfBomb();
    //        currentField = null;
    //    }

    //    Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

    //    if (Physics.Raycast(ray, out hit))
    //    {//hrac miri na nejaky objekt
    //        if (Utils.CompareTag(hit.transform, Tag.Ground) && hit.distance < plantDistance && hit.distance > 1)//miri na policko do urcite vzdalenosti
    //        {
    //            FieldController tmp = hit.transform.gameObject.GetComponent<FieldController>();
    //            tmp.showRangeOfBomb(range, true);
    //            currentField = tmp;
    //        }
    //    }
    //}

    private void InitCameras()
    {
        cameraController = GetComponentInChildren<CameraController>(true);
        playerCamera = cameraController.GetComponent<Camera>();
    }

    private Camera activeCamera;
    private Camera camera3rdPerson;

    private void SwitchCamera()
    {
        if (camera3rdPerson == null)
        {
            camera3rdPerson = transform.Find("Camera 3rdPerson").GetComponent<Camera>();
        }

        var isActive1stPerson = activeCamera == playerCamera;

        activeCamera = isActive1stPerson ? camera3rdPerson : playerCamera;

        CameraHelper.SetupCurrent(activeCamera, true);

        //Utils.SetActive(playerCamera, !isActive1stPerson);
        //Utils.SetActive(camera3rdPerson, isActive1stPerson);
    }

    private void SetActiveCamera(bool active)
    {
        if (active)
            CameraHelper.SetupCurrent(playerCamera, true);

        Utils.SetActive(playerCamera, active);
    }

    private void gameOver()
    {
        Game.GameOver();
        gameOverGUI.SetActive(true);

    }

    private GamePlayer FindGamePlayerByNetId(NetworkInstanceId netId)
    {
        var player = Utils.FindComponentOnServerByNetId<GamePlayer>(netId);

        if (player == null)
            throw new ArgumentException(
                        String.Format("Object s NetId({0}) neobsahuje komponentu '{1}'.",
                            netId,
                            typeof(GamePlayer)
                        ));
        return player;
    }

    public void GameOver()
    {
        GameGUI.HideGameMenu();
        ScoreTable.Hide();
    }

    private void OnChangeHealthHook(int amount)
    {
        OnChangeHealth(amount);
        if (!isServer)
            _healthServer = amount;
    }

    private void OnChangeKillsHook(int kills)
    {
        OnChangeKills(kills);
        if (!isServer)
            _killsServer = kills;
    }

    private void OnChangeDeathsHook(int amount)
    {
        OnChangeDeaths(amount);
        if (!isServer)
            _deathsServer = amount;
    }

    private void OnChangeScoreHook(int score)
    {
        OnChangeScore(score);
        if (!isServer)
            _scoreServer = score;
    }

    private void OnChangeSpeedHook(float speed)
    {
        if (isServer) return;

        _speedServer = speed;
    }

    private void OnChangeIsDeadHook(bool value)
    {
        OnChangeIsDead(value);
        if (value)
        {
            OnDieEvent();
        }            
        else
        {
            OnAliveEvent();
        }

        charController.enabled = !value;

        if (!isServer) _isDeadServer = value;
    }

    private void OnChangeFreezeHook(bool value)
    {
        if (value)
            OnFreeze();
        else
            OnUnFreeze();

        if (!isServer)
            _isFreezeServer = value;
    }

    private void OnChangeIsDamageableHook(bool value)
    {
        OnChangeIsDamageable(value);
        if (!isServer)
            IsDamageable = value;
    }

    private void OnDestroy()
    {
        if (Network.connections.Count() == 0)
            return;

        OnDestroyEvent();
    }
}
