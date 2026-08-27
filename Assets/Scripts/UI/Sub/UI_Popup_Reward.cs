using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Popup_Reward : BaseSubUI
{
    private UI_PortraitInfo PDGIBBMGFPM;
    private UI_PortraitInfo_Equip DGBNKFAGGGI;
    private UISprite NJHPCANBICL;
    private UILabel BBKOGNLDFOP;
    private UILabel PFABKBNEAMD;
    private WaitForSeconds KDMFJOENAKA;
    private Action CMOCBFLPEFG;
    private Action<GameDefine.ShopStr> COJMJKOKPFP;

    public override void CustomBackFunction()
    {
        UIManager this_00;

        base.CustomBackFunction();
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Reward);
        if ((this.CMOCBFLPEFG) != (null))
        {
            this.CMOCBFLPEFG.Invoke();
            return;
        }
        return;
    }

    public UI_Popup_Reward()
    {
        WaitForSeconds this_00;

        this_00 = new(0.3f);
        this.KDMFJOENAKA = this_00;
    }

    public void Init(string GAFAKDPMIEG, string JOPFAMBEBEI, RewardItemObj LDINNJBBFJJ, Action LBMPJHPMJKA, int PLKKJMFEJAA, string PNKODJJAHCG)
    {
        throw new NotImplementedException();
    }

    public void Show(bool EHBAEIFKANF, Action JJLPJHIJHKJ)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, EHBAEIFKANF);
        if ((JJLPJHIJHKJ) != (null))
        {
            JJLPJHIJHKJ.Invoke();
            return;
        }
        return;
    }
}