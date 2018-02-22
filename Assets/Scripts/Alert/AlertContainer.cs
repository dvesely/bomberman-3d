using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public class AlertContainer : MonoBehaviour
{
    private static AlertContainer Singleton;

    public AlertWindow alertBottom;

    private void Awake()
    {
        Utils.CreateSingleton(ref Singleton, this, true);
    }
}