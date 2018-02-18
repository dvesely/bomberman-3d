using UnityEngine;

public abstract class Ability : ScriptableObject
{
    public abstract void ApplyServer(GamePlayer player);    
}