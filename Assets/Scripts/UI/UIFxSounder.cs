using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIFxSounder : MonoBehaviour
{
    public Type mFxType;

    public enum Type
    {
        UI_Beep = 0,
        UI_Button_OK = 1,
        UI_Button_Cancel = 2,
        UI_Popup = 3,
        UI_Button_Select = 4
    }

}
