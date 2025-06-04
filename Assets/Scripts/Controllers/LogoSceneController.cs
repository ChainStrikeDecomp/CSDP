using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LogoSceneController : MonoBehaviour
{
    public void Start()
    {
        UIManager this_00;
        this_00 = UIManager.Instance;
        this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Logo);
        return;
    }
}
