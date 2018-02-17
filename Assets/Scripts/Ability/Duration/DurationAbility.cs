using UnityEngine;
using System.Collections;
using System;

public enum DurationAbilityEnum { Freeze, Range, Speed }

abstract public class DurationAbility : Ability
{

    public static bool Compare(DurationAbility durationAbility, DurationAbilityEnum durationAbilityType)
    {
        return DurationAbilityComparer.Compare(durationAbility, durationAbilityType);
    }

    public static DurationAbility New(DurationAbility ability, GamePlayer player)
    {
        var newAbility = Instantiate(ability, player.transform) as DurationAbility;

        newAbility.name = ability.name;
        newAbility.Init(player);

        return newAbility;
    }

    public Sprite Icon;
    public float Duration;
    

    public GamePlayer Player { get { return player; } }

    protected GamePlayer player;

    private bool isApplied;
    private bool isExpired;    

    abstract protected void OnApply();
    abstract protected void OnExpired();

    public void Init(GamePlayer player)
    {
        this.player = player;
        isApplied = isExpired = false;
    }
    
    public override void Apply(GamePlayer p)
    {
        AddOrExtendBuffForPlayerServer(p);
    }

    public bool Apply()
    {
        if (isApplied) return false;

        isApplied = true;
        OnApply();

        return true;
    }

    public bool Expire()
    {
        if (isExpired) return false;

        isExpired = true;
        OnExpired();     
        
        return true;
    }

    public bool Equals(DurationAbility o)
    {
        return o != null && o.Icon.name.Equals(Icon.name);
    }
    
    protected void AddOrExtendBuffForPlayerServer(GamePlayer player)
    {
        if (player.ExistBuffServer(this))
        {
            player.GetBuffServer(this).SetDurationServer(Duration);
        }
        else
        {
            var newDurationAbility = New(this, player);
            var controller = DurationAbilityController.SpawnServer(newDurationAbility);

            player.AddBuffServer(controller);
        }
    }
}
