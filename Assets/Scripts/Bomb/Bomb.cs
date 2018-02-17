using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;


[CreateAssetMenu(fileName = "New Bomb", menuName = "Bomb")]
public class Bomb : ScriptableObject
{
    //public static readonly string DEFAULT = "DEFAULT";
    public static Bomb DEFAULT
    {
        get
        {
            if (_defaultBomb == null)
            {
                _defaultBomb = Get("Default");
            }

            return _defaultBomb;
        }
    }

    private static Bomb _defaultBomb;

    public static Bomb Get(string name)
    {
        return Utils.Load<Bomb>("DataObjects/Bomb/"+name, true);
    }

    public Sprite icon;    
    //public bool trigger;
    public uint range;
    public int damage;    
    public float delayExplosion;
    public float durationExplosion;
    public float cooldown;    
}