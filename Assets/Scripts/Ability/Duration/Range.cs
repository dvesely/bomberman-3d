using UnityEngine;

[CreateAssetMenu(fileName = "New Range", menuName = "Abilities/Range")]
public class Range : DurationAbility
{
    public uint range;

    protected override void OnApply()
    {
        player.GiveRangeServer(range);
    }

    protected override void OnExpired()
    {
        player.ResetRangeServer();
    }
}

