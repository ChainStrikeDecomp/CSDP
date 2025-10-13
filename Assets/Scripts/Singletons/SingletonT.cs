using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SingletonT<T>
    where T : class, new()
{
    private static T MMLFMJGHBAG = new();

    public static T Instance
    {
        get
        {
            return MMLFMJGHBAG;
        }
    }
}
