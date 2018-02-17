using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class DurationAbilityController : NetworkBehaviour
{
    public static DurationAbilityController SpawnServer(DurationAbility ability)
    {
        var controller = Prefab.Instantiate<DurationAbilityController>("Buff/Buff");

        Utils.SpawnWithAuthority(controller.gameObject, ability.Player);
        
        controller.InitServer(ability);

        return controller;
        //controller = Utils.Spawn(controller);
        //controller.InitServer(ability);
    }

    public Action<DurationAbility> OnExpiredServer = delegate { };

    public DurationAbility Ability { get { return ability; } }

    private DurationAbility ability;
            
    private float currentDuration;    
    private float startDuration;
    private Image icon;
    private Image spin;

    public void InitServer(DurationAbility ability)
    {
        this.ability = ability;
        SetDuration(ability.Duration, ability.Duration);
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        if (isServer) return;

        Utils.SetActive(gameObject, false);
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        Utils.SetActive(gameObject, true);
    }

    public override void OnStartAuthority()
    {
        base.OnStartAuthority();

        icon = transform.Find("Icon").GetComponent<Image>();
        spin = transform.Find("Spin").GetComponent<Image>();

        Utils.SetActive(gameObject, true);

        if (isServer)
        {
            if (ApplyServer())
            {
                SetIcon(ability.Icon.name);
                AddBuff();
            }
        }
        else
        {
            CmdApply(GamePlayer.Local.gameObject);
        }
    }

    public void SetDurationServer(float value)
    {
        SetDuration(value);        

        var conn = ability.Player.connectionToClient;

        if (conn != null)
            TargetSetDuration(conn, value);
    }

    private void SetDuration(float value)
    {
        SetDuration(value, value);
    }

    [Command]
    private void CmdApply(GameObject goPlayer)
    {
        if (ApplyServer())
        {
            TargetApply(goPlayer.GetComponent<GamePlayer>().connectionToClient, ability.Icon.name, startDuration, currentDuration);
        }
    }

    [TargetRpc]
    private void TargetApply(NetworkConnection conn, string iconName, float startDuration, float currentDuration)
    {
        SetDuration(startDuration, currentDuration);
        SetIcon(iconName);
        OnApplyClient();
    }

    private void OnApplyClient()
    {
        StartDuration();
        AddBuff();
    }

    private void SetDuration(float startDuration, float currentDuration)
    {
        if (startDuration <= 0 || currentDuration <= 0) throw new ArgumentException("Hodnota musi byt vetsi nez nula.");

        this.startDuration = startDuration;
        this.currentDuration = currentDuration;                
    }

    [TargetRpc]
    private void TargetSetDuration(NetworkConnection connection, float value)
    {
        print("NEW DURATION");
        SetDuration(value);
    }

    private void SetIcon(string iconName)
    {
        icon.sprite = Resources.Load<Sprite>("Images/BuffIcons/" + iconName);
    }

    private void StartDuration()
    {
        StartCoroutine(DurationCoroutine());
    }

    private bool ApplyServer()
    {
        var r = ability.Apply();        

        if (r)
        {
            StartDuration();
        }

        return r;
    }

    private void AddBuff()
    {
        GameGUI.AddBuff(this);
    }

    public bool ExpireServer()
    {
        var r = ability.Expire();

        if (r)
        {
            RemoveBuffServer();
            OnExpiredServer(ability);
            Utils.DestroyServer(netId);
        }

        return r;
    }

    [TargetRpc]
    private void TargetRemoveBuff(NetworkConnection conn)
    {
        RemoveBuff();
    }

    private bool RemoveBuff()
    {
        return GameGUI.RemoveBuff(netId);
    }

    private void RemoveBuffServer()
    {
        if (connectionToClient == null)
            RemoveBuff();
        else
            TargetRemoveBuff(connectionToClient);
    }

    private void RefreshSpin()
    {
        if (!hasAuthority) return;
        
        spin.fillAmount = currentDuration / startDuration;
    }

    IEnumerator DurationCoroutine()
    {
        while (currentDuration > 0)
        {
            yield return new WaitForEndOfFrame();
            currentDuration -= Time.deltaTime;
            RefreshSpin();
        }

        if (isServer)
            ExpireServer();
    }
}