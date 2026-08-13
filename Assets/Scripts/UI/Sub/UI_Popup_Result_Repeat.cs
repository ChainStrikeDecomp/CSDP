
using System.Collections;
using System;
using System.Collections.Generic;
using static EventDelegate;
using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Popup_Result_Repeat : BaseSubUI
{
    private eSTATE _MFMGLOBMDGH_k__BackingField;
    private List<GameDefine.RepeatReward> GMCAEAABCFN;
    private UI_UPGridReuse OKANNJAGFLH;
    private List<GameDefine.RepeatReward> MFCAHDGJIBG;
    private UIButton GKMOCADMDEJ;
    private UILabel BNPMJPDIFAO;
    private UILabel OPANHAOLCHC;
    private UIButton BIPCOGONBLJ;
    private UILabel GDFGKAEMJND;
    private UILabel AMIMGFPCKDO;
    private UIButton EEONLPMOEDK;
    private UIButton GEEBCHFPLPA;
    private UILabel MBNOBAALPAG;
    private UILabel CACMBLIBJGM;
    private bool FMNNKNMGMLI;

    public eSTATE mState
    {
        get => _MFMGLOBMDGH_k__BackingField;
    }

    public enum eSTATE
    {
        ALL = 0,
        SELECT = 1
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UI_UPGridReuse pUVar5;
        UIButton pUVar6;
        IEnumerator routine;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battleresult_0046");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Scroll View/Grid");
        pUVar5 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar5;
        pUVar5.InitSlots<UI_Popup_Result_Repeat_Slot>(InitSlot);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Popup_Result_Repeat_Btn_Exit");
        var pUVar5_bt = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5_bt.onClick, () =>
        {
            UIManager.Instance.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Result_Repeat);
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Popup_Result_Repeat_Btn_Sell");
        pUVar6 = pTVar1.GetComponent<UIButton>();
        this.GKMOCADMDEJ = pUVar6;
        pTVar1 = pUVar6.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.BNPMJPDIFAO = pUVar2;
        pTVar1 = this.GKMOCADMDEJ.transform;
        pTVar1 = pTVar1.Find("Label_Cost");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.OPANHAOLCHC = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Popup_Result_Repeat_Btn_Disassemble");
        pUVar6 = pTVar1.GetComponent<UIButton>();
        this.BIPCOGONBLJ = pUVar6;
        pTVar1 = pUVar6.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.GDFGKAEMJND = pUVar2;
        pTVar1 = this.BIPCOGONBLJ.transform;
        pTVar1 = pTVar1.Find("Label_Cost");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.AMIMGFPCKDO = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Popup_Result_Repeat_Button_Ok");
        pUVar6 = pTVar1.GetComponent<UIButton>();
        this.EEONLPMOEDK = pUVar6;
        pTVar1 = pUVar6.transform;
        pTVar1 = pTVar1.Find("Label_No");
        if ((pTVar1) != (null))
        {
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("common0001");
            pUVar2.text = pSVar4;
            EventDelegate.Set(this.EEONLPMOEDK.onClick, () =>
            {
                UIManager.Instance.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Result_Repeat);
            });
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("UI_Popup_Result_Repeat_Btn_Select");
            pUVar6 = pTVar1.GetComponent<UIButton>();
            this.GEEBCHFPLPA = pUVar6;
            pTVar1 = pUVar6.transform;
            pTVar1 = pTVar1.Find("Label");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.MBNOBAALPAG = pUVar2;
            EventDelegate.Set(this.GEEBCHFPLPA.onClick, () =>
            {
                List<RepeatReward> pLVar1;
                UI_Popup_Result_Repeat.eSTATE DJGCFHHJPLL;

                if ((this._MFMGLOBMDGH_k__BackingField) == eSTATE.SELECT)
                {
                    DJGCFHHJPLL = eSTATE.ALL;
                    this.GMCAEAABCFN = null;
                }
                else
                {
                    if ((this._MFMGLOBMDGH_k__BackingField) != eSTATE.ALL)
                    {
                        return;
                    }
                    pLVar1 = this.GetRepeatRewards_Equip(this.MFCAHDGJIBG);
                    DJGCFHHJPLL = UI_Popup_Result_Repeat.eSTATE.SELECT;
                    this.GMCAEAABCFN = pLVar1;
                }
                this.Refresh(DJGCFHHJPLL);
                return;
            });
            pTVar1 = this.LOOBBJGDEEF.Find("Group_Result_Battle/Label_Result_Battle");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("guild_default_48");
            pUVar2.text = pSVar4;
            pTVar1 = this.transform;
            if ((pTVar1) != (null))
            {
                pTVar1 = pTVar1.Find("Group_Result_Battle/Label_Result_Battle_Num");
                if ((pTVar1) != (null))
                {
                    pUVar2 = pTVar1.GetComponent<UILabel>();
                    this.CACMBLIBJGM = pUVar2;
                    this._MFMGLOBMDGH_k__BackingField = 0;
                    this.FMNNKNMGMLI = false;
                    routine = this.StartVibrate();
                    this.StartCoroutine(routine);
                    return;
                }
            }
        }
    }

    public void Refresh(eSTATE DJGCFHHJPLL)
    {
        throw new NotImplementedException();
    }

    private List<RepeatReward> GetRepeatRewards_Equip(List<GameDefine.RepeatReward> AFHDMBEDCCC)
    {
        throw new NotImplementedException();
    }

    private void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        throw new NotImplementedException();
    }

    public IEnumerator StartVibrate()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        int GKNKCCCADCJ = 0;

        int iVar1;
        GameInfo this_00;
        WaitForSeconds this_01;
        UI_Popup_Result_Repeat this_02;
        SaveData_RepeatOption GVar2;

        while (true)
        {
            this_02 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_02.Vibrate();
                iVar1 = (GKNKCCCADCJ) + (1);
                GKNKCCCADCJ = iVar1;
                if ((iVar1) < (5))
                {
                    this_01 = new(60.0f);
                    HNDLHAEMIJF = this_01;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = GameInfo.Instance;
                GVar2 = this_00.LoadRepeatOption();
                if (GVar2.mVibration != false)
                {
                    this_02.Vibrate();
                    GKNKCCCADCJ = 0;
                    this_01 = new(60.0f);
                    HNDLHAEMIJF = this_01;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }

    }

    private void Vibrate()
    {
        throw new NotImplementedException();
    }

    internal void SetData_CronousSeriesBattle(List<GameDefine.RepeatReward> AFHDMBEDCCC, int ADBLFDBCEHE, int MDKNCCLALFM, int OCPOLAHBDAN, int OIEOKCOBHNG, int OLOHLNCODGG)
    {
        throw new NotImplementedException();
    }

    internal void SetData(List<RepeatReward> mFCAHDGJIBG, int hAJEOANJKDA, int jIILCIFAGGL, int oNGODLFINME, int lLMJCFCOMAD, int bDADMCMONIA)
    {
        throw new NotImplementedException();
    }
}