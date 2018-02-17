//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;

//public class Buff
//{
//    public float ElapsedTime { get; private set; }    
//    public DurationAbility Ability { get; private set; }
    
//    public Buff(DurationAbility ability)
//    {
//        Ability = ability;
//        ElapsedTime = ability.Duration;
//    }

//    public void Debuff()
//    {        
//        //Ability.Expire();        
//    }

//    public override bool Equals(object obj)
//    {
//        if (!(obj is Buff))
//        {
//            return false;
//        }

//        var buff = (Buff)obj;
//        return EqualityComparer<DurationAbility>.Default.Equals(Ability, buff.Ability);
//    }

//    public override int GetHashCode()
//    {
//        var hashCode = -823460463;
//        hashCode = hashCode * -1521134295 + base.GetHashCode();
//        hashCode = hashCode * -1521134295 + EqualityComparer<DurationAbility>.Default.GetHashCode(Ability);
//        return hashCode;
//    }

//    public void Apply()
//    {
//        //Ability.Apply();
//    }
//}
