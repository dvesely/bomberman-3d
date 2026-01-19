using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public enum SoundEnum { PickUp, Exploze, Hurt, Die, WoodBoxCrack, FootStep }
public class Sound
{
    public static AudioClip Load(string path)
    {
        return Utils.Load<AudioClip>("Sound/" + path);
    }

    public static AudioClip Load(SoundEnum sound)
    {
        return Load(sound.ToString());
    }
}
