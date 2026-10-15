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
        EventDelegate.Set(pLVar7, this.OnClicked_OKorNO);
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

    public void SetVisible(bool JMCHNEEBCJC)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        GameObject x;

        x = this.EDFGNHCDMDO;
        bVar1 = x == null;
        if (!(bVar1))
        {
            BGPFPBHEKJL = this.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, JMCHNEEBCJC);
            if (JMCHNEEBCJC)
            {
                this.SetUIDepth(0);
                return;
            }
        }
        return;
    }

    public void OnClicked_OKorNO()
    {
        this.SetVisible(false);
        if ((this._callback) != (null))
        {
            this._callback.Invoke(Action.OKorNO);
            return;
        }
        return;
    }

    public void OnClicked_Yes()
    {
        this.SetVisible(false);
        if ((this._callback) != (null))
        {
            this._callback.Invoke(Action.Yes);
            return;
        }
        return;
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

    public void EnableButton(UIButton ECMENLGHMLB, string NNAHIDHNOAG)
    {
        GameObject BGPFPBHEKJL;
        UILabel this_00;

        BGPFPBHEKJL = ECMENLGHMLB.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this_00 = ECMENLGHMLB.GetComponentInChildren<UILabel>();
        this_00.text = NNAHIDHNOAG;
        return;
    }

    public void HideAllButtons()
    {
        GameObject pGVar1;

        pGVar1 = this.EKDFEAMKDON.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.PKPPFAJIFPL.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        return;
    }

    public void SetTitle(string AHFAENKFOJE)
    {
        bool bVar1;
        TableManager this_00;
        UILabel pUVar2;

        pUVar2 = this.CMMJJOLCNCF;
        bVar1 = pUVar2 != null;
        if (bVar1)
        {
            bVar1 = string.IsNullOrEmpty(AHFAENKFOJE);
            pUVar2 = this.CMMJJOLCNCF;
            if (bVar1)
            {
                this_00 = TableManager.Instance;
                AHFAENKFOJE = this_00.GetDescription("common0003");
            }
            pUVar2.text = AHFAENKFOJE;
            return;
        }
        return;
    }

    public void SetUIDepth(int MPFFGBMJENO)
    {
        bool bVar2;
        int iVar3;
        Transform this_00;
        UIManager this_01;
        UI_Story this_02;
        UIPanel pUVar4;

        pUVar4 = this.CMFICEJLLBA;
        bVar2 = pUVar4 == null;
        if (bVar2)
        {
            this_00 = this.LOOBBJGDEEF.Find("MessageBox");
            pUVar4 = this_00.GetComponent<UIPanel>();
            this.CMFICEJLLBA = pUVar4;
            iVar3 = pUVar4.depth;
            this.DDKFIOIFDJK = iVar3;
        }
        bVar2 = Story.Manager.IsPlay;
        if (!(bVar2))
        {
            pUVar4 = this.CMFICEJLLBA;
            if ((MPFFGBMJENO) == (0))
            {
                MPFFGBMJENO = this.DDKFIOIFDJK;
            }
            pUVar4.depth = MPFFGBMJENO;
            return;
        }
        this_01 = UIManager.Instance;
        this_02 = this_01.GetSubUI(UIManager.eSUB_UI.UI_Story) as UI_Story;
        bVar2 = this_02 != null;
        if (!(bVar2))
        {
            return;
        }
        pUVar4 = this.CMFICEJLLBA;
        iVar3 = this_02.PanelDepth;
        MPFFGBMJENO = (iVar3) + (10);
        pUVar4.depth = MPFFGBMJENO;
        return;
    }
}