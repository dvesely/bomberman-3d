using UnityEngine;

[CreateAssetMenu(fileName = "New Heal", menuName = "Abilities/Heal")]
public class Heal : Ability
{
    public int health;

    public override void ApplyServer(GamePlayer player)
    {
        player.GiveHealthServer(health);
    }
}
