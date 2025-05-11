using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class SingletonT<T> : Object
    where T : class, new()
{
    private static T MMLFMJGHBAG;

    public static T Instance
    {
        get
        {
            if (MMLFMJGHBAG == null) MMLFMJGHBAG = new T();
            return MMLFMJGHBAG;
        }
    }
}
