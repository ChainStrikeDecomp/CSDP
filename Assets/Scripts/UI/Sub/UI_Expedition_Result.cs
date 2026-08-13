using System;
using System.Collections.Generic;
using UnityEngine;

[CanBack]
public class UI_Expedition_Result : BaseSubUI
{
    private UI_Popup_Result_Repeat.eSTATE _MFMGLOBMDGH_k__BackingField;
    private List<GameDefine.RepeatReward> GMCAEAABCFN;
    private UI_UPGridReuse OKANNJAGFLH;
    private List<GameDefine.RepeatReward> MFCAHDGJIBG;
    private UIButton GKMOCADMDEJ;
    private UILabel BNPMJPDIFAO;
    private UILabel OPANHAOLCHC;
    private GameObject DKNHFFOAHLN;
    private UIButton BIPCOGONBLJ;
    private UILabel GDFGKAEMJND;
    private UILabel AMIMGFPCKDO;
    private GameObject LEHJPBBFLAL;
    private UIButton GEEBCHFPLPA;
    private UILabel MBNOBAALPAG;
    private GameObject NCIAICLCJKJ;

    public UI_Popup_Result_Repeat.eSTATE mState
    {
        get => _MFMGLOBMDGH_k__BackingField;
    }

    public void Init(Dictionary<string, object> KPKFOPLHEJN)
    {
        this.SetInfo(KPKFOPLHEJN);
        this.SetExp(KPKFOPLHEJN);
        this.SetReward(KPKFOPLHEJN);
        this.SetOk(KPKFOPLHEJN);
        return;
    }

    private void SetInfo(Dictionary<string, object> kPKFOPLHEJN)
    {
        throw new NotImplementedException();
    }

    private void SetExp(Dictionary<string, object> kPKFOPLHEJN)
    {
        throw new NotImplementedException();
    }

    private void SetReward(Dictionary<string, object> kPKFOPLHEJN)
    {
        throw new NotImplementedException();
    }

    private void SetOk(Dictionary<string, object> kPKFOPLHEJN)
    {
        throw new NotImplementedException();
    }

    public override void CustomBackFunction()
    {
        this.ClickOK();
        this.CustomBackFunction();
        return;
    }

    private void ClickOK()
    {
        throw new NotImplementedException();
    }

    public void Refresh(UI_Popup_Result_Repeat.eSTATE DJGCFHHJPLL)
    {
        int NFCBLLCLGHM;
        UI_UPGridReuse this_00;

        this._MFMGLOBMDGH_k__BackingField = DJGCFHHJPLL;
        this.SetSell();
        this.SetDismantle();
        this.SetSelect();
        this_00 = this.OKANNJAGFLH;
        NFCBLLCLGHM = this.MFCAHDGJIBG.Count;
        this_00.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    private void SetSelect()
    {
        throw new NotImplementedException();
    }

    private void SetDismantle()
    {
        throw new NotImplementedException();
    }

    private void SetSell()
    {
        throw new NotImplementedException();
    }
}