using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_MessageBox_Move : BaseSubUI
{
    private const int BPDNGPLCNDO = 10;
    private Action<Action> _callback;
    private GameObject EDFGNHCDMDO;
    private UILabel CMMJJOLCNCF;
    private UILabel PIEJLFHAJMK;
    private UILabel LAMFCBEGODJ;
    private UIButton PKPPFAJIFPL;
    private UIButton EKDFEAMKDON;
    private UIPlayTween LKLKNNMFJCM;
    private UIPanel CMFICEJLLBA;
    private int DDKFIOIFDJK;

    private event Action<Action> KAKOMPAAAII;

    public enum Action
    {
        OKorNO = 0,
        Yes = 1
    }

    public override void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UILabel pUVar3;
        UIButton pUVar4;
        UIPlayTween pUVar6;
        List<EventDelegate> pLVar7;

        base.Awake();
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Background");
        pGVar2 = pTVar1.gameObject;
        this.EDFGNHCDMDO = pGVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Background/Title/Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.CMMJJOLCNCF = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Background/Label_Contents");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.PIEJLFHAJMK = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Background/Label_Contents02");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.LAMFCBEGODJ = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Background/UI_MessageBox_Change_Btn_No");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.PKPPFAJIFPL = pUVar4;
        pLVar7 = pUVar4.onClick;
        EventDelegate.Set(pLVar7, this.OKorNO);
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Background/UI_MessageBox_Change_Btn_Yes");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.EKDFEAMKDON = pUVar4;
        pLVar7 = pUVar4.onClick;
        EventDelegate.Set(pLVar7, this.OnClicked_Yes);
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox");
        pUVar6 = pTVar1.GetComponent<UIPlayTween>();
        this.LKLKNNMFJCM = pUVar6;
        return;
    }


    public override void CustomBackFunction()
    {
        this.SetVisible(false);
        if ((this._callback) != (null))
        {
            this._callback.Invoke(0);
            return;
        }
        return;
    }

    private void SetVisible(bool v)
    {
        throw new NotImplementedException();
    }

    private void OKorNO()
    {
        throw new NotImplementedException();
    }

    private void OnClicked_Yes()
    {
        throw new NotImplementedException();
    }

    public void SetBodyPos(Vector3 AOBHAHKJLNJ)
    {
        Transform this_00;
        this_00 = this.PIEJLFHAJMK.transform;
        this_00.localPosition = AOBHAHKJLNJ;
        return;
    }

    public void Show_YesNo(string AHFAENKFOJE, string NIALLLEJJJA, string AACDGMKJPIM, string MOEGCBPHBAM, string DNPCLAAMBEK, Action<Action> CLMJEMIFADL)
    {
        bool bVar1;
        UI_MessageBox_Move this_00;
        UILabel pUVar3;

        this.SetVisible(true);
        this.SetTitle(AHFAENKFOJE);
        pUVar3 = this.PIEJLFHAJMK;
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            this.PIEJLFHAJMK.text = NIALLLEJJJA;
        }
        pUVar3 = this.LAMFCBEGODJ;
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            this.LAMFCBEGODJ.text = AACDGMKJPIM;
        }
        this_00 = this;
        this.HideAllButtons();
        this_00.EnableButton(this.EKDFEAMKDON, MOEGCBPHBAM);
        this_00.EnableButton(this.PKPPFAJIFPL, DNPCLAAMBEK);
        this._callback = CLMJEMIFADL;
        this.LKLKNNMFJCM.Play(true);
        return;
    }

    private void EnableButton(UIButton eKDFEAMKDON, string mOEGCBPHBAM)
    {
        throw new NotImplementedException();
    }

    private void HideAllButtons()
    {
        throw new NotImplementedException();
    }

    private void SetTitle(string aHFAENKFOJE)
    {
        throw new NotImplementedException();
    }
}