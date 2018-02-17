using System;
using UnityEngine.Networking;

public class ScoreMessage : MessageBase
{
    int score;

    public ScoreMessage(int score)
    {
        this.score = score;
    }
}

