using System;

public class EmptyException : Exception
{
    public EmptyException()
    {
    }

    public EmptyException(string msg) 
        : base(msg)
    {
    }

    public EmptyException(string msg, Exception inner)
        : base(msg, inner)
    {
    }

}

