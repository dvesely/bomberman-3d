using System;
using UnityEngine;
using System.Collections;

public class Cooldown
{
    public float Value
    {
        get
        {
            return current;
        }
        set
        {
            if (value < 0)
                current = 0;
            else
                current = value;
        }
    }

    public float Max
    {
        get { return max; }
    }

    public float Percent
    {
        get
        {
            if (max == 0)
                return 0;

            return Value / max;
        }
    }    

    public bool IsReady
    {
        get { return Value == 0; }
    }

    private readonly float max;

    private float current;        

    public Cooldown(float currentValue, float maxCooldown)
    {
        Value = currentValue;
        max = maxCooldown;        
    }

    public void RefreshCooldown(float seconds)
    {
        Value = max;
    }
}

