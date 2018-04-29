using System;

public enum ScoreType
{
    KILL,
    SELF_KILL,
    DEATH,
    WinRound,
}

public static class ScoreUtil
{
    public static int ToNumber(this ScoreType scoreType)
    {
        switch (scoreType)
        {
            case ScoreType.WinRound:
                return 100;
            case ScoreType.KILL:
                return 200;
            case ScoreType.SELF_KILL:
                return -50;
            case ScoreType.DEATH:
                return -100;
            default:
                throw new NotImplementedException(String.Format("{1}.{0} není ještě ohodnoceno.", scoreType, scoreType.GetType()));
        }
    }
}
