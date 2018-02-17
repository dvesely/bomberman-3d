using UnityEngine;

public abstract class Ability : ScriptableObject
{
    public abstract void Apply(GamePlayer player);    
}