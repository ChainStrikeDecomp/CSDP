using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UIFxSounder : MonoBehaviour
{
    public Type mFxType;
    private Dictionary<Type, string> KAKEAOFPBMF;

    public enum Type
    {
        UI_Beep = 0,
        UI_Button_OK = 1,
        UI_Button_Cancel = 2,
        UI_Popup = 3,
        UI_Button_Select = 4
    }

    public UIFxSounder()
    {
        Dictionary<Type, string> this_00;

        this.mFxType = Type.UI_Button_OK;
        this_00 = new();
        this_00.Add(Type.UI_Beep, "Remain/Sound/Fx/se_ui_beep");
        this_00.Add(Type.UI_Button_Cancel, "Remain/Sound/Fx/se_ui_button_cancel");
        this_00.Add(Type.UI_Popup, "Remain/Sound/Fx/se_ui_pop");
        this_00.Add(Type.UI_Button_OK, "Remain/Sound/Fx/se_ui_button_ok");
        this_00.Add(Type.UI_Button_Select, "Remain/Sound/Fx/se_ui_button_select");
        this.KAKEAOFPBMF = this_00;
        return;
    }

    public void OnClick()
    {
        string GFFFOMGMHHB;

        GFFFOMGMHHB = this.KAKEAOFPBMF[this.mFxType];
        SoundHelper.PlayDirect(UPSoundManager.Type.Fx, GFFFOMGMHHB, false);
        return;
    }

}
