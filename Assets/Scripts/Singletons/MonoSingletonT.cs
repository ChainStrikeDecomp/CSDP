using UnityEngine;

// converted-ish
public class MonoSingletonT<T> : MonoBehaviour where T : MonoSingletonT<T>
{
    public static T _instance;
    public static T Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<T>(); // this is an assumption
                //if (_instance != null) _instance.name = string.Format("dynamically retrieved {0}", typeof(T));
            }

            if (_instance == null)
            {
                GameObject newInstance = new();
                newInstance.name = string.Format("dynamically generated {0}", typeof(T));
                _instance = newInstance.AddComponent<T>();
            }
            return _instance;
        }
    }

    public static bool hasInstance()
    {
        return _instance != null;
    }

    public void OnApplicationQuit()
    {
        _instance = null;
    }

    public void OnDestroy()
    {
        _instance = null;
    }
}
