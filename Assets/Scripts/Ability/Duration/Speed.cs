using UnityEngine;
[CreateAssetMenu(fileName = "New Speed", menuName = "Abilities/Speed")]
public class Speed : DurationAbility
{
    public float speed = 1.3f;
    
    private float flatSpeed;


    protected override void OnApplyServer()        
    {
        var oldSpeed = player._speedServer;
        flatSpeed = Mathf.Round(Mathf.Abs(oldSpeed * speed) * 1000) / 1000;//rounded to 3 decimal places                
        flatSpeed -= oldSpeed;

        //player.CmdGiveSpeed(flatSpeed);
        player.GiveSpeedServer(flatSpeed);
        
        //player.speed += flatSpeed;
    }

    protected override void OnExpiredServer()
    {
        if (player)
            player.GiveSpeedServer(-flatSpeed);
    }

}
