using Story;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_MessageBox : BaseSubUI
{
    private const int BPDNGPLCNDO = 10;
    private Action<Action> _callback;
    private GameObject EDFGNHCDMDO;
    private UILabel CMMJJOLCNCF;
    private UILabel PIEJLFHAJMK;
    private UILabel LAMFCBEGODJ;
    private UIButton PKPPFAJIFPL;
    private UIButton EKDFEAMKDON;
    private UIButton DCLMDOKOAAK;
    private UISprite GLLOEOAIOPH;
    private UIPlayTween LKLKNNMFJCM;
    private UIToggle MOKNJOMKKFL;
    private UILabel GPFIFJNABLJ;
    private UIButton CFKPLPLJFEH;
    private UIButton PICCANJGPAH;
    private UIButton JAGOKGPNHIJ;
    private UIPanel CMFICEJLLBA;
    private CommonMessageBox.DepthDefine DDKFIOIFDJK;
    private EType ENOKKJGCEJJ;
    private UILabel AEKFDMDNNHJ;

    private event Action<Action> KAKOMPAAAII;

    public enum Action
    {
        OKorNO = 0,
        Yes = 1,
        Select_1 = 2,
        Select_2 = 3
    }

    public enum EType
    {
        NONE = 0,
        OK = 1,
        YES_NO = 2,
        TWO_SELECT_AND_CLOSE = 3,
        TWO_SELECT = 4
    }

    public override void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UILabel pUVar3;
        UIButton pUVar4;
        Callback pEVar5;
        UISprite pUVar6;
        UIPlayTween pUVar7;
        UIToggle pUVar8;
        List<EventDelegate> pLVar9;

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
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Background/SubContents/Label_SubContents");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.LAMFCBEGODJ = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Background/Button_No");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.PKPPFAJIFPL = pUVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Background/Button_Close");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.CFKPLPLJFEH = pUVar4;
        pLVar9 = pUVar4.onClick;
        pEVar5 = () => SetVisible(false);
        EventDelegate.Set(pLVar9, pEVar5);
        pLVar9 = this.PKPPFAJIFPL.onClick;
        pEVar5 = OnClicked_OKorNO;
        EventDelegate.Set(pLVar9, pEVar5);
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Background/Button_Yes");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.EKDFEAMKDON = pUVar4;
        pLVar9 = pUVar4.onClick;
        pEVar5 = OnClicked_Yes;
        EventDelegate.Set(pLVar9, pEVar5);
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Background/Button_Ok");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.DCLMDOKOAAK = pUVar4;
        pLVar9 = pUVar4.onClick;
        pEVar5 = OnClicked_OKorNO;
        EventDelegate.Set(pLVar9, pEVar5);
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Background/SubContents/Icon");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.GLLOEOAIOPH = pUVar6;
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox");
        pUVar7 = pTVar1.GetComponent<UIPlayTween>();
        this.LKLKNNMFJCM = pUVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("MessageBox/Background/SubContents_CheckBox/Toggle");
        pUVar8 = pTVar1.GetComponent<UIToggle>();
        this.MOKNJOMKKFL = pUVar8;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("MessageBox/Background/SubContents_CheckBox/Label_SubContents_CheckBox");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GPFIFJNABLJ = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Background/Button_Select1");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.PICCANJGPAH = pUVar4;
        pLVar9 = pUVar4.onClick;
        pEVar5 = OnClicked_Select1;
        EventDelegate.Set(pLVar9, pEVar5);
        pTVar1 = this.LOOBBJGDEEF.Find("MessageBox/Background/Button_Select2");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.JAGOKGPNHIJ = pUVar4;
        pLVar9 = pUVar4.onClick;
        pEVar5 = OnClicked_Select2;
        EventDelegate.Set(pLVar9, pEVar5);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("MessageBox/Background/SubContents_Monstone/Label_SubContents_CheckBox");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.AEKFDMDNNHJ = pUVar3;
        return;
    }

    public void Hide()
    {
        this.SetVisible(false);
        return;
    }

    public void SetBodyPos(Vector3 AOBHAHKJLNJ)
    {
        Transform this_00;
        this_00 = this.PIEJLFHAJMK.transform;
        this_00.localPosition = (AOBHAHKJLNJ);
        return;
    }

    public void SetIcon(EGAME_GOODS_TYPE OMFLOJFMKNO)
    {
        GameObject pGVar1;
        string ppSVar2;
        UISprite this_00;

        pGVar1 = this.GLLOEOAIOPH.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        switch (OMFLOJFMKNO)
        {
            case GameDefine.EGAME_GOODS_TYPE.GOLD:
                this_00 = this.GLLOEOAIOPH;
                ppSVar2 = "ui_common_good_12";
                break;
            case GameDefine.EGAME_GOODS_TYPE.ELYON:
                this_00 = this.GLLOEOAIOPH;
                ppSVar2 = "ui_common_good_13";
                break;
            case GameDefine.EGAME_GOODS_TYPE.PVP_TICKET:
                this_00 = this.GLLOEOAIOPH;
                ppSVar2 = "ui_common_good_14";
                break;
            case GameDefine.EGAME_GOODS_TYPE.PVE_TICKET:
                this_00 = this.GLLOEOAIOPH;
                ppSVar2 = "ui_common_good_15";
                break;
            case GameDefine.EGAME_GOODS_TYPE.NORMAL_SUMMON_TICKET:
            case GameDefine.EGAME_GOODS_TYPE.HIGH_SUMMON_TICKET:
            case GameDefine.EGAME_GOODS_TYPE.LEGEND_SUMMON_TICKET:
                if (this.GLLOEOAIOPH != null)
                {
                    pGVar1 = this.GLLOEOAIOPH.gameObject;
                    UtilityClass.SetActiveSafe(pGVar1, false);
                    return;
                }
                this_00 = this.GLLOEOAIOPH;
                ppSVar2 = "ui_common_good_18";
                break;
            case GameDefine.EGAME_GOODS_TYPE.FRIENDSHIP_POINT:
                this_00 = this.GLLOEOAIOPH;
                ppSVar2 = "ui_common_good_18";
                break;
            case GameDefine.EGAME_GOODS_TYPE.CHALLENGE_TICKET:
                this_00 = this.GLLOEOAIOPH;
                ppSVar2 = "ui_common_good_20";
                break;
            case GameDefine.EGAME_GOODS_TYPE.HONOR_POINT:
                this_00 = this.GLLOEOAIOPH;
                ppSVar2 = "ui_common_good_21";
                break;
            case GameDefine.EGAME_GOODS_TYPE.GUILD_WAR_COIN:
                this_00 = this.GLLOEOAIOPH;
                ppSVar2 = "ui_common_good_39";
                break;
            default:
                if (this.GLLOEOAIOPH != null)
                {
                    pGVar1 = this.GLLOEOAIOPH.gameObject;
                    UtilityClass.SetActiveSafe(pGVar1, false);
                    return;
                }
                this_00 = this.GLLOEOAIOPH;
                ppSVar2 = "ui_common_good_18";
                break;
        }
        this_00.spriteName = (ppSVar2);
        return;
    }

    public void Show_OK(string AHFAENKFOJE, string NIALLLEJJJA, string AACDGMKJPIM, string BPNPIIOEDDL, Action<Action> CLMJEMIFADL)
    {
        bool bVar1;
        UI_MessageBox this_00;
        UILabel pUVar3;

        this.SetVisible(true);
        this.SetTitle(AHFAENKFOJE);
        pUVar3 = this.PIEJLFHAJMK;
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            this.PIEJLFHAJMK.text = (NIALLLEJJJA);
        }
        pUVar3 = this.LAMFCBEGODJ;
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            this.LAMFCBEGODJ.text = (AACDGMKJPIM);
        }
        this_00 = this;
        this.HideAllButtons();
        this_00.EnableButton(this.DCLMDOKOAAK, BPNPIIOEDDL);
        this._callback = CLMJEMIFADL;
        this.ENOKKJGCEJJ = EType.OK;
        this.LKLKNNMFJCM.Play(true);
        this.ActiveSubMonstone(false);
        return;
    }

    public void Show_YesNo(string AHFAENKFOJE, string NIALLLEJJJA, string AACDGMKJPIM, string MOEGCBPHBAM, string DNPCLAAMBEK, Action<Action> CLMJEMIFADL)
    {
        bool bVar1;
        UI_MessageBox this_00;
        UILabel pUVar3;

        this.SetVisible(true);
        this.SetTitle(AHFAENKFOJE);
        pUVar3 = this.PIEJLFHAJMK;
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            this.PIEJLFHAJMK.text = (NIALLLEJJJA);
        }
        pUVar3 = this.LAMFCBEGODJ;
        bVar1 = pUVar3 != null;
        if (bVar1)
        {
            this.LAMFCBEGODJ.text = (AACDGMKJPIM);
        }
        this_00 = this;
        this.HideAllButtons();
        this_00.EnableButton(this.EKDFEAMKDON, MOEGCBPHBAM);
        this_00.EnableButton(this.PKPPFAJIFPL, DNPCLAAMBEK);
        this._callback = CLMJEMIFADL;
        this.ENOKKJGCEJJ = EType.YES_NO;
        this.LKLKNNMFJCM.Play(true);
        this.ActiveSubMonstone(false);
        return;
    }


    public void ActiveSubMonstone(bool ALFACNADOGJ)
    {
        Transform pTVar1;
        GameObject this_00;
        pTVar1 = this.AEKFDMDNNHJ.transform;
        pTVar1 = pTVar1.parent;
        this_00 = pTVar1.gameObject;
        this_00.SetActive(ALFACNADOGJ);
        return;
    }

    public void EnableButton(UIButton ECMENLGHMLB, string NNAHIDHNOAG)
    {
        GameObject BGPFPBHEKJL;
        UILabel this_00;
        BGPFPBHEKJL = ECMENLGHMLB.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this_00 = ECMENLGHMLB.GetComponentInChildren<UILabel>();
        this_00.text = (NNAHIDHNOAG);
        return;
    }

    public void HideAllButtons()
    {
        GameObject pGVar1;

        pGVar1 = this.DCLMDOKOAAK.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.EKDFEAMKDON.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.PKPPFAJIFPL.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.PICCANJGPAH.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.JAGOKGPNHIJ.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.CFKPLPLJFEH.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        this.SetActive_CheckBox(false);
        return;
    }

    public void SetActive_CheckBox(bool HMJKFJGNEOP)
    {
        Transform pTVar1;
        GameObject this_00;
        pTVar1 = this.MOKNJOMKKFL.transform;
        pTVar1 = pTVar1.parent;
        this_00 = pTVar1.gameObject;
        this_00.SetActive(HMJKFJGNEOP);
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
            pUVar2.text = (AHFAENKFOJE);
            return;
        }
        return;
    }

    public void SetVisible(bool JMCHNEEBCJC)
    {
        if (EDFGNHCDMDO != null)
        {
            UtilityClass.SetActiveSafe(transform.gameObject, JMCHNEEBCJC);
            if (JMCHNEEBCJC)
            {
                SetUIDepth(0);
            }    
        }
    }

    public void SetUIDepth(CommonMessageBox.DepthDefine MPFFGBMJENO)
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
            this.DDKFIOIFDJK = (CommonMessageBox.DepthDefine)iVar3;
        }
        bVar2 = Manager.IsPlay;
        if (!(bVar2))
        {
            pUVar4 = this.CMFICEJLLBA;
            if ((MPFFGBMJENO) == (0))
            {
                MPFFGBMJENO = this.DDKFIOIFDJK;
            }
            pUVar4.depth = (int)(MPFFGBMJENO);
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
        MPFFGBMJENO = (CommonMessageBox.DepthDefine)((iVar3) + (10));
        pUVar4.depth = (int)(MPFFGBMJENO);
        return;
    }

    public override void CustomBackFunction()
    {
        if ((this.ENOKKJGCEJJ) == EType.TWO_SELECT)
        {
            this.OnClicked_Select1();
            return;
        }
        this.OnClicked_OKorNO();
        return;
    }


    private void OnClicked_Select2()
    {
        SetVisible(false);
        if (_callback != null)
            _callback.Invoke(UI_MessageBox.Action.Select_2);
    }

    private void OnClicked_Select1()
    {
        SetVisible(false);
        if (_callback != null)
            _callback.Invoke(UI_MessageBox.Action.Select_1);
    }

    private void OnClicked_Yes()
    {
        SetVisible(false);
        if (_callback != null)
            _callback.Invoke(UI_MessageBox.Action.Yes);
    }

    private void OnClicked_OKorNO()
    {
        SetVisible(false);
        if (_callback != null)
            _callback.Invoke(UI_MessageBox.Action.OKorNO);
    }

    public void Show_SelectTwo(string AHFAENKFOJE, string NIALLLEJJJA, string AACDGMKJPIM, string NAKDACFCHAO, string PCIPPBPNEPM, Action<Action> CLMJEMIFADL)
    {
        bool bVar1;
        Transform pTVar2;
        GameObject BGPFPBHEKJL;
        UI_MessageBox this_00;
        UILabel pUVar4;

        this.SetVisible(true);
        this.SetTitle(AHFAENKFOJE);
        pUVar4 = this.PIEJLFHAJMK;
        bVar1 = pUVar4 != null;
        if (bVar1)
        {
            this.PIEJLFHAJMK.text = NIALLLEJJJA;
        }
        pUVar4 = this.LAMFCBEGODJ;
        bVar1 = pUVar4 != null;
        if (bVar1)
        {
            this.LAMFCBEGODJ.text = AACDGMKJPIM;
        }
        pTVar2 = this.MOKNJOMKKFL.transform;
        pTVar2 = pTVar2.parent;
        BGPFPBHEKJL = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this_00 = this;
        this.HideAllButtons();
        this_00.EnableButton(this.PICCANJGPAH, NAKDACFCHAO);
        this_00.EnableButton(this.JAGOKGPNHIJ, PCIPPBPNEPM);
        this._callback = CLMJEMIFADL;
        this.ENOKKJGCEJJ =EType.TWO_SELECT;
        this.LKLKNNMFJCM.Play(true);
        this.ActiveSubMonstone(false);
        return;
    }

    public void Show_SelectTwoAndClose(string AHFAENKFOJE, string NIALLLEJJJA, string AACDGMKJPIM, string NAKDACFCHAO, string PCIPPBPNEPM, Action<Action> CLMJEMIFADL)
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UI_MessageBox this_00;
        UILabel pUVar5;

        this.SetVisible(true);
        this.SetTitle(AHFAENKFOJE);
        pUVar5 = this.PIEJLFHAJMK;
        bVar1 = pUVar5 != null;
        if (bVar1)
        {
            this.PIEJLFHAJMK.text = NIALLLEJJJA;
        }
        pUVar5 = this.LAMFCBEGODJ;
        bVar1 = pUVar5 != null;
        if (bVar1)
        {
            this.LAMFCBEGODJ.text = AACDGMKJPIM;
        }
        pTVar2 = this.MOKNJOMKKFL.transform;
        pTVar2 = pTVar2.parent;
        pGVar3 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        this_00 = this;
        this.HideAllButtons();
        this_00.EnableButton(this.PICCANJGPAH, NAKDACFCHAO);
        this_00.EnableButton(this.JAGOKGPNHIJ, PCIPPBPNEPM);
        pGVar3 = this.CFKPLPLJFEH.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, true);
        this._callback = CLMJEMIFADL;
        this.ENOKKJGCEJJ = EType.TWO_SELECT_AND_CLOSE;
        this.LKLKNNMFJCM.Play(true);
        this.ActiveSubMonstone(false);
        return;
    }

    public void SetCheckBox(bool AEILAEKADPI, string NNAHIDHNOAG)
    {
        this.MOKNJOMKKFL.value = AEILAEKADPI;
        this.GPFIFJNABLJ.text = NNAHIDHNOAG;
        return;
    }

    public bool GetToggleValue()
    {
        bool bVar1;
        bVar1 = this.MOKNJOMKKFL.value;
        return bVar1;
    }
}
