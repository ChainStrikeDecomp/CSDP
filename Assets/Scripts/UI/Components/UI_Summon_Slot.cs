using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Summon_Slot : MonoBehaviour
{
    private UI_Summon CAGAMGOHHOE;
    private UILabel CMNFNLHNELN;
    private UILabel NDAKLLPDLML;
    private UILabel JGBOECLOOEG;
    private UILabel HEBCMCALNFI;
    private GameObject BHPPBOPFHJE;
    private TweenScale BJCJAOFKCMM; 
    private UISprite PHLKOKIHKLC;
    private GameDefine.SummonInfoStr _NELMHDOIJFG_k__BackingField;

    public SummonInfoStr mSummonInfo { get => _NELMHDOIJFG_k__BackingField; set => _NELMHDOIJFG_k__BackingField = value; }

    public void Awake()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar3;
        GameObject pGVar4;
        TweenScale pTVar5;
        UISprite pUVar6;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, ClickSlotItem);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Detail");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.CMNFNLHNELN = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Free");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.NDAKLLPDLML = pUVar3;
        pUVar3.text = "";
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Timebar_Free/Label_Time");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.JGBOECLOOEG = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Timebar_Free");
        pGVar4 = pTVar1.gameObject;
        this.BHPPBOPFHJE = pGVar4;
        pTVar1 = this.transform;
        pTVar5 = pTVar1.GetComponent<TweenScale>();
        this.BJCJAOFKCMM = pTVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Sprite_Icon");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Event");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.HEBCMCALNFI = pUVar3;
        return;
    }

    public void ClickSlotItem()
    {
        bool bVar1;
        UI_Summon_Slot pUVar2;

        pUVar2 = this.CAGAMGOHHOE.GetSeletedSummonSlot();
        bVar1 = pUVar2 == this;
        if (bVar1)
        {
            return;
        }
        pUVar2 = this.CAGAMGOHHOE.GetSeletedSummonSlot();
        bVar1 = pUVar2 != null;
        if (bVar1)
        {
            pUVar2 = this.CAGAMGOHHOE.GetSeletedSummonSlot();
            pUVar2.BJCJAOFKCMM.ResetToBeginning();
            pUVar2 = this.CAGAMGOHHOE.GetSeletedSummonSlot();
            pUVar2.BJCJAOFKCMM.PlayReverse();
        }
        this.BJCJAOFKCMM.ResetToBeginning();
        this.BJCJAOFKCMM.PlayForward();
        this.CAGAMGOHHOE.ClickSummonSlot(this);
        SoundHelper.Play("se_ui_smon_select02", 0.0f);
        return;
    }

    public void Start()
    {
        return;
    }

    public void Update()
    {
        bool bVar2;
        int iVar3;
        UserInfo pUVar4;
        TableManager pTVar5;
        string pSVar6;
        UIAtlas LNENGBAHBKI;
        object pOVar7;
        object IBCMBJBAJOD;
        object FJIFEIABLFE;
        GameObject pGVar8;
        UILabel pUVar9;
        UISprite this_00;
        Color LNENGBAHBKI_00;
        SummonInfoStr GStack_250;
        SummonInfoStr GStack_1b0;
        SummonInfoStr uStack_110_1;
        GameDefine.CommonRscStr uStack_110;
        TimeSpan TStack_48;
        string method_00;

        TStack_48 = new();
        pUVar4 = UserInfo.Instance;
        uStack_110_1 = this._NELMHDOIJFG_k__BackingField;
        GStack_1b0 = uStack_110_1;
        bVar2 = pUVar4.CheckSummonOfferWallTime(GStack_1b0);
        if (bVar2)
        {
            pGVar8 = this.BHPPBOPFHJE;
            UtilityClass.SetActiveSafe(pGVar8, false);
            pGVar8 = this.NDAKLLPDLML.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, true);
            pUVar9 = this.CMNFNLHNELN;
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("summon_0117");
            pUVar9.text = pSVar6;
            pUVar9 = this.CMNFNLHNELN;
            LNENGBAHBKI_00 = Color.yellow;
            pUVar9.color = LNENGBAHBKI_00;
            pTVar5 = TableManager.Instance;
            uStack_110 = pTVar5.GetCommonRscInfo(this._NELMHDOIJFG_k__BackingField.mShopRsc);
            this_00 = this.PHLKOKIHKLC;
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(uStack_110.mRsc1);
            this_00.atlas = LNENGBAHBKI;
            this.PHLKOKIHKLC.spriteName = uStack_110.mRsc1_Sprite;
        }
        else
        {
            pGVar8 = this.BHPPBOPFHJE;
            if ((this._NELMHDOIJFG_k__BackingField.mOfferwallHour) < (1))
            {
                bVar2 = false;
            }
            else
            {
                bVar2 = true;
            }
            UtilityClass.SetActiveSafe(pGVar8, bVar2);
            pGVar8 = this.NDAKLLPDLML.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
            if ((0) < (this._NELMHDOIJFG_k__BackingField.mOfferwallHour))
            {
                pGVar8 = this.JGBOECLOOEG.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, true);
                pUVar4 = UserInfo.Instance;
                uStack_110_1 = this._NELMHDOIJFG_k__BackingField;
                GStack_250 = uStack_110_1;
                TStack_48 = pUVar4.GetRemainSummonOfferWallTime(GStack_250);
                iVar3 = TStack_48.Days;
                pUVar9 = this.JGBOECLOOEG;
                if ((iVar3) < (1))
                {
                    pOVar7 = TStack_48.Hours.ToString();
                    IBCMBJBAJOD = TStack_48.Minutes.ToString();
                    FJIFEIABLFE = TStack_48.Seconds.ToString();
                    method_00 = UtilityClass.StrFormat("{0:D2}:{1:D2}:{2:D2}", pOVar7, IBCMBJBAJOD, FJIFEIABLFE);
                }
                else
                {
                    pOVar7 = TStack_48.Days.ToString();
                    pTVar5 = TableManager.Instance;
                    pSVar6 = pTVar5.GetDescription("common0043");
                    method_00 = UtilityClass.StrFormat("{0}{1}", pOVar7, pSVar6);
                }
                pUVar9.text = method_00;
            }
            this.RefreshData();
        }
        return;
    }

    public void RefreshData()
    {
        string pSVar1;
        int iVar2;
        UserInfo pUVar3;
        TableManager this_00;
        object IBCMBJBAJOD;
        string pSVar4;
        UIAtlas LNENGBAHBKI;
        UILabel pUVar5;
        UISprite this_01;
        Color LNENGBAHBKI_00;
        int iStack_90;
        int iStack_44;

        iStack_44 = 0;
        pUVar5 = this.CMNFNLHNELN;
        LNENGBAHBKI_00 = Color.white;
        pUVar5.color = LNENGBAHBKI_00;
        pUVar3 = UserInfo.Instance;
        iVar2 = pUVar3.GetGoodsCount(this._NELMHDOIJFG_k__BackingField.mPriceType);
        pSVar1 = "FF2626";
        pSVar4 = "FFFFFF";
        if ((iVar2) < (this._NELMHDOIJFG_k__BackingField.mPriceValue))
        {
            this_00 = TableManager.Instance;
            iVar2 = this._NELMHDOIJFG_k__BackingField.mShopDimRsc;
            pSVar4 = pSVar1;
        }
        else
        {
            this_00 = TableManager.Instance;
            iVar2 = this._NELMHDOIJFG_k__BackingField.mShopRsc;
        }
        var iStack_90_1 = this_00.GetCommonRscInfo(iVar2);
        pUVar5 = this.CMNFNLHNELN;
        pUVar3 = UserInfo.Instance;
        iStack_44 = pUVar3.GetGoodsCount(this._NELMHDOIJFG_k__BackingField.mPriceType);
        IBCMBJBAJOD = Inlined.FUN_024e61d4(iStack_44);
        iStack_90 = this._NELMHDOIJFG_k__BackingField.mPriceValue;
        pSVar4 = UtilityClass.StrFormat("[{0}]{1}[-]/{2}", pSVar4, IBCMBJBAJOD, iStack_90);
        pUVar5.text = pSVar4;
        this_01 = this.PHLKOKIHKLC;
        LNENGBAHBKI = UIUtilityClass.LoadAtlas(iStack_90_1.mRsc1);
        this_01.atlas = LNENGBAHBKI;
        this.PHLKOKIHKLC.spriteName = iStack_90_1.mRsc1_Sprite;
        return;
    }

    public void SetData(UI_Summon LLHGOKOKLFA, SummonInfoStr KDKDABOMHEC)
    {
        int iVar1;
        GameObject pGVar2;
        TableManager this_00;
        UILabel this_01;

        this.CAGAMGOHHOE = LLHGOKOKLFA;
        this._NELMHDOIJFG_k__BackingField = KDKDABOMHEC;
        iVar1 = KDKDABOMHEC.mId;
        if ((iVar1) != (UI_Summon.EVENT_SUMMON_ID))
        {
            iVar1 = KDKDABOMHEC.mId;
            if ((iVar1) != (UI_Summon.EVENT_SUMMON_ID_2))
            {
                pGVar2 = this.HEBCMCALNFI.gameObject;
                pGVar2.SetActive(false);
                this.RefreshData();
                return;
            }
        }
        pGVar2 = this.HEBCMCALNFI.gameObject;
        pGVar2.SetActive(true);
        this_01 = this.HEBCMCALNFI;
        this_00 = TableManager.Instance;
        var method_00 = this_00.GetDescription("summon_0154");
        this_01.text = method_00;
        this.RefreshData();
        return;
    }
}