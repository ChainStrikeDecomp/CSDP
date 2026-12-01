using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Common_MaterialTooltip : BaseSubUI
{
    private UILabel LJGPIBIDCMC;
    private UILabel CPJBNAHENGN;
    private UISprite PHLKOKIHKLC;
    private UILabel HOGJIPHFPNN;

    public override void Awake()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar3;
        UISprite pUVar4;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Button_Close");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Description");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.CPJBNAHENGN = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Portrait_base/Portrait");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Quantity");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.HOGJIPHFPNN = pUVar3;
        return;
    }


    public override void UpdateTarget()
    {
        GameObject this_00;

        this_00 = this.gameObject;
        this_00.SetActive(false);
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip);
        return;
    }

    public void SetData(ItemTableStr IEKHCBHNJPG)
    {
        TableManager this_00;
        UserInfo this_01;
        ItemObj GVar1;
        CommonRscStr GStack_70;
        CommonRscStr GStack_50;

        this.LJGPIBIDCMC.text = IEKHCBHNJPG.mNameStr;
        this.CPJBNAHENGN.text = IEKHCBHNJPG.mDescriptionStr;
        this_00 = TableManager.Instance;
        GStack_50 = this_00.GetCommonRscInfo(IEKHCBHNJPG.mCommonRscTableId);
        GStack_70.mRsc1 = GStack_50.mRsc1;
        GStack_70.mId = GStack_50.mId;
        GStack_70.mRscInfoStr = GStack_50.mRscInfoStr;
        GStack_70.mRsc1_Sprite = GStack_50.mRsc1_Sprite;
        this.SetIcon(GStack_70);
        this_01 = UserInfo.Instance;
        GVar1 = this_01.GetItemObj(IEKHCBHNJPG.mTableID);
        this.SetTotalCount(GVar1.mCount, (IEKHCBHNJPG.mType) != EITEM_TYPE.event_item);
        return;
    }

    public void SetIcon(CommonRscStr DDIPELAIPNO)
    {
        UIAtlas LNENGBAHBKI;
        UISprite this_00;
        string IKJABLBJKOG;

        this_00 = this.PHLKOKIHKLC;
        IKJABLBJKOG = DDIPELAIPNO.mRsc1;
        LNENGBAHBKI = UIUtilityClass.LoadAtlas(IKJABLBJKOG);
        this_00.atlas = LNENGBAHBKI;
        this.PHLKOKIHKLC.spriteName = DDIPELAIPNO.mRsc1_Sprite;
        return;
    }

    public void SetTotalCount(int NPKGEJBHFOE, bool BLEEFFLNHIC)
    {
        GameObject this_00;
        TableManager this_01;
        string pSVar1;
        object IBCMBJBAJOD;
        UILabel this_02;
        int iStack_24;

        iStack_24 = NPKGEJBHFOE;
        this_00 = this.HOGJIPHFPNN.gameObject;
        this_00.SetActive(BLEEFFLNHIC);
        this_02 = this.HOGJIPHFPNN;
        this_01 = TableManager.Instance;
        pSVar1 = this_01.GetDescription("guardianmanage_0188");
        IBCMBJBAJOD = Inlined.FUN_024e6208(iStack_24, "N0");
        pSVar1 = UtilityClass.StrFormat("{0} : {1}", pSVar1, IBCMBJBAJOD);
        this_02.text = pSVar1;
        return;
    }

    public void SetData_1(GoodsStr JDDLFBIPNEG)
    {
        int NPKGEJBHFOE;
        TableManager this_00;
        UserInfo this_01;
        CommonRscStr GStack_70;
        CommonRscStr GStack_50;

        this.LJGPIBIDCMC.text = JDDLFBIPNEG.mNameDesStr;
        this.CPJBNAHENGN.text = JDDLFBIPNEG.mDescriptionStr;
        this_00 = TableManager.Instance;
        GStack_50 = this_00.GetCommonRscInfo(JDDLFBIPNEG.mResourceID);
        GStack_70.mRsc1 = GStack_50.mRsc1;
        GStack_70.mId = GStack_50.mId;
        GStack_70.mRscInfoStr = GStack_50.mRscInfoStr;
        GStack_70.mRsc1_Sprite = GStack_50.mRsc1_Sprite;
        this.SetIcon(GStack_70);
        this_01 = UserInfo.Instance;
        NPKGEJBHFOE = this_01.GetGoodsCount((EGAME_GOODS_TYPE)JDDLFBIPNEG.mID);
        this.SetTotalCount(NPKGEJBHFOE, true);
        return;
    }

    public void SetData_2(RandomBoxItemInfo FPFPKMALOOM)
    {
        TableManager pTVar1;
        string pSVar2;
        UILabel pUVar3;
        CommonRscStr GStack_80;
        CommonRscStr GStack_60;

        pUVar3 = this.LJGPIBIDCMC;
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription(FPFPKMALOOM.mTitle);
        pUVar3.text = pSVar2;
        pUVar3 = this.CPJBNAHENGN;
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription(FPFPKMALOOM.mDescription);
        pUVar3.text = pSVar2;
        pTVar1 = TableManager.Instance;
        GStack_60 = pTVar1.GetCommonRscInfoByKey(FPFPKMALOOM.mCommonRscId);
        GStack_80.mRsc1 = GStack_60.mRsc1;
        GStack_80.mId = GStack_60.mId;
        GStack_80.mRscInfoStr = GStack_60.mRscInfoStr;
        GStack_80.mRsc1_Sprite = GStack_60.mRsc1_Sprite;
        this.SetIcon(GStack_80);
        this.SetTotalCount(0, false);
        return;
    }

    public void SetActiveTotalCount(bool ALFACNADOGJ)
    {
        GameObject this_00;
        this_00 = this.HOGJIPHFPNN.gameObject;
        this_00.SetActive(ALFACNADOGJ);
        return;
    }
}