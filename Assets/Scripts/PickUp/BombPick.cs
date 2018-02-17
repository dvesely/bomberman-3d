using System;

public class BombPick : PickUpController
{
    public Bomb bomb;
    public int count;

    public override void Give(GamePlayer player)
    {
        player.AddToInventoryServer(bomb, count);
        //player.AddToInventory(bomb.name, count);
    }
}