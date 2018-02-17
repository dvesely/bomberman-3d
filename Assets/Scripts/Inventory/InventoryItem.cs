using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class InventoryItem : NetworkBehaviour
{

    public static InventoryItem SpawnServer(Bomb bomb, GamePlayer player)
    {
        if (!player.isServer) return null;

        var item = New();

        item.InitServer(bomb);

        return Utils.SpawnWithAuthority(item.gameObject, player) ? item : null;
    }

    private static InventoryItem New()
    {
        var prefab = Prefab.Instantiate<InventoryItem>("Inventory/InventoryItem");
        
        return prefab;
    }

    public BombController Bomb { get; private set; }    
    //public Bomb Bomb { get; private set; }

    public bool IsReady
    {
        get
        {
            return isReadyServer && _isReady;
        }

        private set
        {
            _isReady = value;

            if (!value)//pokud se nastavuje na false, tak se provede vzdy i na clientovi
                OnChangeReady(false);
            else if (isReadyServer)//pokud se nastavuje na true, tak jenom pouze pokud na serveru je take true
                OnChangeReady(true);
        }
    }
    public string BombName { get { return bombNameServer; } }
    public string IconName { get { return bombIconNameServer; } }
    public float CooldownPercent { get { return cooldown.Percent; } }
    //public float cooldown;
    public Action<float, float> OnChangeCooldown = delegate { };
    public Action<bool> OnChangeReady = delegate { };

    [SyncVar]
    private string bombNameServer;
    [SyncVar]
    private string bombIconNameServer;

    [SyncVar(hook ="OnChangeReadyHook")]
    private bool isReadyServer;

    private Cooldown cooldown;    
    private NetworkIdentity networkIdentity;
    private NetworkConnection connection { get { return networkIdentity.clientAuthorityOwner; } }

    private bool _isReady;

    public override void OnStartAuthority()
    {
        base.OnStartAuthority();
        Init();
    }

    public override void OnStartServer()
    {
        SetReadyServer(true);
        Init();
    }

    private void InitServer(Bomb bomb)
    {
        bombNameServer = bomb.name;
        bombIconNameServer = bomb.icon.name;
    }

    public bool Init()
    {
        var bombName = bombNameServer;

        Bomb = Prefab.Load<BombController>("Bomb/" + bombName);
        
        IsReady = true;

        networkIdentity = GetComponent<NetworkIdentity>();

        name = bombName;
        SetCooldown(0, Bomb.Cooldown);

        return true;
    }

    public void StartCooldownClient()
    {
        StartCooldown(cooldown.Max);
        isReadyServer = false;
    }

    public void StartCooldownServer()
    {
        SetReadyServer(false);
        StartCooldown(cooldown.Max);
    }

    private void StartCooldown(float seconds)
    {                
        StartCoroutine(CooldownCoroutine(seconds));
    }

    private void SetReadyServer(bool value)
    {
        isReadyServer = value;
        //IsReady = value;
    }

    private void SetCooldown(float value, float max)
    {
        cooldown = new Cooldown(value, max);
    }

    private void RefreshCooldown(float seconds)
    {
        cooldown.RefreshCooldown(seconds);
    }

    private IEnumerator CooldownCoroutine(float seconds)
    {
        IsReady = false;
        RefreshCooldown(seconds);
        while (cooldown.Value > 0)        
        {
            yield return new WaitForEndOfFrame();            
            cooldown.Value -= Time.deltaTime;
            OnChangeCooldown(cooldown.Value, cooldown.Percent);
        }

        if (isServer)
        {            
            isReadyServer = true;
        }

        IsReady = true;
    }

    private void OnChangeReadyHook(bool value)
    {
        if (!isServer)
        {
            isReadyServer = value;
            IsReady = value;
        }            
    }

    public override bool Equals(object obj)
    {
        var item = obj as InventoryItem;
        return item != null && bombNameServer.Equals(item.bombNameServer);
    }

    public override int GetHashCode()
    {
        return 213546490 + EqualityComparer<string>.Default.GetHashCode(bombNameServer);
    }
}
