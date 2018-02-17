using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public class DurationAbilityComparer : IEqualityComparer<DurationAbility>
{
    public static bool Compare(DurationAbility durationAbility, DurationAbilityEnum durationAbilityType)
    {
        return durationAbility.name.ToLower() == durationAbilityType.ToString().ToLower();
    }

    public bool Equals(DurationAbility x, DurationAbility y)
    {
        return x != null && y != null && x.name == y.name;
    }

    public int GetHashCode(DurationAbility obj)
    {
        return obj.name.GetHashCode(); 
    }
}