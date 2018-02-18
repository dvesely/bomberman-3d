public class AbilityPick : PickUpController
{
    public Ability ability;
 
    public override void Give(GamePlayer player)
    {    
        ability.ApplyServer(player);
    }
}