using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "New Freeze", menuName = "Abilities/Freeze")]
public class Freeze : DurationAbility
{    
    public override void ApplyServer(GamePlayer p)
    {//metoda vsem zivim hracum prida debuff pro zmrazeni
        
        GamePlayer.GetAlivePlayers()
            .Where(x=> x != p)//odebere hrace, ktery debuff sebral
            .ToList()
            .ForEach(AddOrExtendBuffForPlayerServer);//prida vsem playerum debuff
    }
    
    protected override void OnApplyServer()
    {
        player.FreezeServer();
    }
    
    protected override void OnExpiredServer()
    {
        player.UnFreezeServer();
    }

}
