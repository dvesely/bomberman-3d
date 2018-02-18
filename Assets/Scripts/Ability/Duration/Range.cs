using UnityEngine;

[CreateAssetMenu(fileName = "New Range", menuName = "Abilities/Range")]
public class Range : DurationAbility
{
    public uint range;

    protected override void OnApplyServer()
    {
        player.GiveRangeServer(range);
    }

    protected override void OnExpiredServer()
    {
        player.ResetRangeServer();
    }
}

