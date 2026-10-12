using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Shop_Popup_Item : BaseSubUI
{
    private UILabel HMGMLAPEKHK;
    private UISprite PHLKOKIHKLC;
    private UILabel LLNFGECFNDH;
    private UILabel CPJBNAHENGN;
    private UIButton KDCOCEDKADD;

    public override void Awake()
    {
        Transform pTVar1;
        Transform pTVar2;
        UILabel pUVar3;
        UISprite pUVar4;
        UIButton pUVar5;
        UIButton pUVar6;
        TableManager pTVar7;
        string pSVar8;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.LOOBBJGDEEF.Find("Base");
        pTVar2 = pTVar1.Find("Title/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar3;
        pTVar2 = pTVar1.Find("Item/Icon");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar4;
        pTVar2 = pTVar1.Find("Label_ETC");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.LLNFGECFNDH = pUVar3;
        pTVar2 = pTVar1.Find("Group_Data/Base/Label_Description");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.CPJBNAHENGN = pUVar3;
        pTVar2 = pTVar1.Find("Btn_Buy");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        this.KDCOCEDKADD = pUVar5;
        pTVar2 = pTVar1.Find("Btn_Cancel");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar6.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Item);
            return;
        });
        pTVar2 = pTVar1.Find("Btn_Buy/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("shop0046");
        pUVar3.text = pSVar8;
        pTVar1 = pTVar1.Find("Btn_Cancel/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("common0008");
        pUVar3.text = pSVar8;
        return;
    }

    public void Set(MagicShopSlotObj IEFBJBIHLOJ, Action<MagicShopSlotObj> KECDAHMHGMD)
    {
        TableManager pTVar2;
        UIAtlas pUVar3;
        string pSVar5;
        UserInfo this_01;
        List<ItemObj> this_02;
        List<EventDelegate> GKMEFHBPPKM;
        UILabel pUVar6;
        UISprite pUVar7;
        int iStack_e8;
        CommonRscStr GStack_e0;
        
        var buyAction = KECDAHMHGMD;
        var GStack_c0 = IEFBJBIHLOJ;
        var slotObj = IEFBJBIHLOJ;
        if (slotObj.mType != (2))
        {
            pTVar2 = TableManager.Instance;
            var GStack_c0_00 = pTVar2.GetGoodsTable((EGAME_GOODS_TYPE)slotObj.mType);
            pTVar2 = TableManager.Instance;
            GStack_e0 = pTVar2.GetCommonRscInfo(GStack_c0_00.mResourceID);
            pUVar7 = this.PHLKOKIHKLC;
            pUVar3 = UIUtilityClass.LoadAtlas(GStack_e0.mRsc1);
            pUVar7.atlas = pUVar3;
            this.PHLKOKIHKLC.spriteName = GStack_e0.mRsc1_Sprite;
            pUVar6 = this.HMGMLAPEKHK;
            pSVar5 = UtilityClass.StrFormat_1("{0} x{1}", GStack_c0_00.mNameDesStr, slotObj.mRewardValue);
            pUVar6.text = pSVar5;
            pTVar2 = TableManager.Instance;
            var unaff_x24 = pTVar2.GetDescription("guardianmanage_0188");
            var stack08 = UserInfo.Instance.GetGoodsCount((EGAME_GOODS_TYPE)slotObj.mType);
            var LNENGBAHBKI = UtilityClass.StrFormat("{0}\n{1:N0}", unaff_x24, stack08);
            pUVar6 = LLNFGECFNDH;
            pUVar6.text = LNENGBAHBKI;
            CPJBNAHENGN.text = GStack_c0_00.mDescriptionStr;
            GKMEFHBPPKM = this.KDCOCEDKADD.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                MagicShopSlotObj GStack_80;

                var auStack_e0 = slotObj;
                GStack_80 = auStack_e0;
                buyAction.Invoke(GStack_80);
                return;
            });
            return;
        }
        pTVar2 = TableManager.Instance;
        var GStack_c0_01 = pTVar2.GetItemInfo(slotObj.mRewardId);
        pTVar2 = TableManager.Instance;
        GStack_e0 = pTVar2.GetCommonRscInfo(GStack_c0_01.mCommonRscTableId);
        pUVar7 = this.PHLKOKIHKLC;
        pUVar3 = UIUtilityClass.LoadAtlas(GStack_e0.mRsc1);
        pUVar7.atlas = pUVar3;
        this.PHLKOKIHKLC.spriteName = GStack_e0.mRsc1_Sprite;
        pUVar6 = this.HMGMLAPEKHK;
        pSVar5 = UtilityClass.StrFormat_1("{0} x{1}", GStack_c0_01.mNameStr, slotObj.mRewardValue);
        pUVar6.text = pSVar5;
        pUVar6 = this.LLNFGECFNDH;
        pTVar2 = TableManager.Instance;
        pSVar5 = pTVar2.GetDescription("guardianmanage_0188");
        this_01 = UserInfo.Instance;
        this_02 = this_01.GetItemObjs((EITEM_TYPE)GStack_c0.mType);
        iStack_e8 = this_02.Count;
        pSVar5 = UtilityClass.StrFormat_1("{0}\n{1:N0}", pSVar5, iStack_e8);
        pUVar6.text = pSVar5;
        this.CPJBNAHENGN.text = GStack_c0_01.mDescriptionStr;
        GKMEFHBPPKM = this.KDCOCEDKADD.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            MagicShopSlotObj GStack_80;

            var auStack_e0 = slotObj;
            GStack_80 = auStack_e0;
            buyAction.Invoke(GStack_80);
            return;
        });
        return;
    }
}