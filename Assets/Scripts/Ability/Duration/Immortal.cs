using UnityEngine;

[CreateAssetMenu(fileName = "New Immortal", menuName = "Abilities/Immortal")]
public class Immortal : DurationAbility
{
    protected override void OnApplyServer()
    {
        player.SetDamageableServer(false);
    }

    protected override void OnExpiredServer()
    {
        player.SetDamageableServer(true);
    }
}
