using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "New Freeze", menuName = "Abilities/Freeze")]
public class Freeze : DurationAbility
{
    public Freeze()
    {
        //Duration = 10;
    }
    //voalno na serveru
    public override void Apply(GamePlayer p)
    {//metoda vsem zivim hracum prida debuff pro zmrazeni
        
        GamePlayer.GetAlivePlayers()
            .Where(x=> x != p)//odebere hrace, ktery debuff sebral
            .ToList()
            .ForEach(AddOrExtendBuffForPlayerServer);//prida vsem playerum debuff
    }
    //volano na klientovi
    protected override void OnApply()
    {//toto uz je volano na kazdem hraci zvlast
        player.FreezeServer();
    }
    //volano na klientovi
    protected override void OnExpired()
    {//toto uz je volano na kazdem hraci zvlast
        player.UnFreezeServer();
    }

}
