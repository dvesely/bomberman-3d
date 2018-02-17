using System;

public class Immortal : DurationAbility
{
    protected override void OnApply()
    {
        player.Immortal(true);
    }

    protected override void OnExpired()
    {
        player.Immortal(false);
    }
}
