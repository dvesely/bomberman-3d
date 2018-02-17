using UnityEngine;
using System.Collections;
using UnityEngine.Networking;
using System.Linq;
using System;


/*
 explodebox je docasny objekt pro overeni funkcnosti, pozdeji se nahradi "plamenem" nebo se na explode box da animovana textura
 */
//public enum BombEnum { Default, Trigger }

[RequireComponent(typeof(AudioLooper))]
public class BombController : NetworkBehaviour
{
    enum BombRotationEnum { Identity, PlayerRotation }

    public const float BOMB_SPAWN_Y = 0f;
    public const float BOMB_SPAWN_Y_THRESHHOLD = .0001f;

    const BombRotationEnum BOMB_ROTATION = BombRotationEnum.Identity;


    public static void InstantiateAndSpawnServer(BombController bombName, Vector3 pos, Quaternion rotation, GamePlayer player)
    {
        if (BOMB_ROTATION == BombRotationEnum.Identity)
        {
            rotation = Quaternion.identity;
        }

        var bombGO = Instantiate(bombName, new Vector3(pos.x, BOMB_SPAWN_Y, pos.z), rotation);
        
        SpawnServer(bombGO, player);
    }    

    private static void SpawnServer(BombController bomb, GamePlayer player)
    {
        bomb.SetOwner(player);

        if (bomb.Range < player.MinRangeServer)
            bomb.SetRange(player.MinRangeServer);

        bomb.SpawnServer(player);
    }

    public static bool IsPositionValidForBomb(Vector3 position, out FloorController closestGround)
    {
        var tag = TagEnum.Ground;
        closestGround = null;

        Collider[] colls = Physics.OverlapSphere(position, .1f);
        
        var floors = colls.Select(x => x.GetComponent<FloorController>()).OfType<FloorController>();
        
        if (floors.Count() == 0) return false;

        var minDistance = float.MaxValue;
        foreach (var col in floors)
        {
            float distance = Vector3.Distance(position, col.transform.position);

            if (distance < minDistance)
            {
                closestGround = col;
                minDistance = distance;
            }
        }
        
        return closestGround.IsFree();
    }

    //public static string DefaultBombName
    //{
    //    get
    //    {
    //        return "Default";
    //    }
    //}

    public Bomb bomb;
    //public uint range = 4; // dosah bomby
    //public uint damage = 100; // domluvit se na hodnote a zmenit na privatni
    //public uint delayExplosion = 2; // za jak dlouho bomba vybuchne
    //public uint durationExplosion = 2;//doba po kterou bude trvat vybuch bomby
    //public uint cooldown = 3;


    public GamePlayer Owner { get; private set; }
    public int Damage { get { return bomb.damage; } }
    public float Cooldown { get { return bomb.cooldown; } }
    public uint Range { get { return bomb.range; } }
    public float DurationExplosion { get { return bomb.durationExplosion; } }
    public float DelayExplosion { get { return bomb.delayExplosion; } }
    public BoxCollider BoxxCollider { get { return GetComponentInChildren<BoxCollider>(); } }

    //public Cooldown Cooldown { get; private set; }
    private AudioClip explosionClip;
    private ExplodeBoxController explodeBox;
    private AudioLooper audioLooper;

    private float forwardDistance, backwardDistance, rightDistance, leftDistance;//pocet boxu v urcitem smeru

    private float currentBlowUpTime = 0;
    private bool isBlowUp = false;

    private void Awake()
    {
        audioLooper = GetComponent<AudioLooper>();
    }

    private void Start()
    {
        audioLooper.Play(DelayExplosion);
    }

    public override void OnStartServer()
    {
        base.OnStartServer();

        explodeBox = Prefab.Load<ExplodeBoxController>("Bomb/ExplodeBox");
        explosionClip = Resources.Load<AudioClip>("Sounds/Bomb_Explosion2");       

        currentBlowUpTime = DelayExplosion;

        StartCoroutine(BlowUpCoroutine());
        //Cooldown = new Cooldown();
    }    

    protected virtual void SpawnServer(GamePlayer player)
    {
        NetworkServer.Spawn(gameObject);
    }

    public void SetRange(uint range)
    {
        if (range > 0)
            bomb.range = range;
    }

    public BombController SetOwner(GamePlayer player)
    {
        Owner = player;
        return this;
    }

    private IEnumerator GenerateExplosion()
    {
        if (isBlowUp) yield return null;

        var range = Range;

        var forwardDirection = transform.forward;
        var backwardDirection = -transform.forward;
        var leftDirection = -transform.right;
        var rightDirection = transform.right;

        forwardDistance = backwardDistance = leftDistance = rightDistance = range;

        isBlowUp = true;

        // po delay bomba vybuchne a do AudioClipu se nacte zvuk exploze
        RpcSetBombAfterExplosion();
        
        SpawnExplodeBox(transform.position);//vybuch na miste bomby


        RaycastHit hit;

        if (IsWallInDirection(forwardDirection, range, out hit))
        {
            forwardDistance = Math.Min(range, hit.distance);
        }
        if (IsWallInDirection(backwardDirection, range, out hit))
        {
            backwardDistance = Math.Min(range, hit.distance);
        }
        if (IsWallInDirection(leftDirection, range, out hit))
        {
            leftDistance = Math.Min(range, hit.distance);
        }
        if (IsWallInDirection(rightDirection, range, out hit))
        {
            rightDistance = Math.Min(range, hit.distance);
        }

        var max = Mathf.Max(forwardDistance, backwardDistance, leftDistance, rightDistance);
        
        for (uint i = 1; i <= max; i++)
        {
            if (i <= forwardDistance)
                SpawnExplodeBoxes(forwardDirection, i);//forward

            if (i <= backwardDistance)
                SpawnExplodeBoxes(backwardDirection, i);//backward

            if (i <= leftDistance)
                SpawnExplodeBoxes(leftDirection, i);//left

            if (i <= rightDistance)
                SpawnExplodeBoxes(rightDirection, i);//right
            
            yield return new WaitForSeconds(0.1f);
        }

        Utils.DestroyServerFor(this, bomb.durationExplosion);
    }

    private void SpawnExplodeBoxes(Vector3 direction, uint offset)
    {
        SpawnExplodeBox(transform.position + direction * offset);
    }

    private bool IsWallInDirection(Vector3 direction, float maxDistance, out RaycastHit hit)
    {
        var ray = new Ray(transform.position, direction);

        return Physics.Raycast(ray, out hit, maxDistance, Layer.OnlyLayer(LayerEnum.Wall));        
    }

    private void SpawnExplodeBox(Vector3 position)
    {
        var r = transform.rotation;
        var explodeBox = Instantiate(this.explodeBox, position, r) as ExplodeBoxController;

        explodeBox.Init(this);

        NetworkServer.Spawn(explodeBox.gameObject);

        SetParentMessage.SendToAll(explodeBox.gameObject, gameObject);
        //Utils.Spawn(ExplodeBox, position, r);
    }

    private IEnumerator BlowUpCoroutine()
    {
        yield return new WaitForSeconds(DelayExplosion);

        BlowUpServer();
    }

    public void BlowUpServer()
    {
        if (isBlowUp) return;

        StartCoroutine(GenerateExplosion());
    }

    public void BlowUpServer(uint delay)
    {
        if (currentBlowUpTime > delay)
            currentBlowUpTime = delay;
    }

    [ClientRpc]
    public void RpcSetBombAfterExplosion()
    {
        var audioSource = GetComponent<AudioSource>();

        audioSource.clip = explosionClip;
        audioSource.Play();
        audioSource.loop = false;
        audioSource.maxDistance = 100;

        GetComponentsInChildren<Renderer>().ToList().ForEach(x => x.enabled = false);
        GetComponentsInChildren<Collider>().ToList().ForEach(x => x.enabled = false);
    }

    [Command]
    public void CmdBlowUp()
    {
        BlowUpServer();
    }
}
