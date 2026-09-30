using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Refinery_Direction_Result : BaseSubUI
{
    public void SetData(ItemObj EFIHBIMFICB)
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UISprite this_00;
        UIAtlas LNENGBAHBKI;
        UIButton pUVar5;
        List<EventDelegate> GKMEFHBPPKM;
        CommonRscStr GStack_d0;
        ItemTableStr GStack_b0;
        ItemObj GStack_58;

        GStack_58 = EFIHBIMFICB;
        SoundHelper.Play("se_ui_pop", 0.0f);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Title/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("equip_making_02");
        pUVar2.text = pSVar4;
        pTVar3 = TableManager.Instance;
        GStack_b0 = pTVar3.GetItemInfo(EFIHBIMFICB.mId);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Label_Contents");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("refinery_0008");
        pSVar4 = UtilityClass.StrFormat_1("{0} {1}", GStack_b0.mNameStr, pSVar4);
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Reward/Slot/Item");
        this_00 = pTVar1.GetComponent<UISprite>();
        pTVar3 = TableManager.Instance;
        GStack_d0 = pTVar3.GetCommonRscInfo(GStack_b0.mCommonRscTableId);
        LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_d0.mRsc1);
        this_00.atlas = LNENGBAHBKI;
        this_00.spriteName = GStack_d0.mRsc1_Sprite;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Button_Ok");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar5.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Refinery_Direction_Result);
            return;
        });
        pTVar1 = pUVar5.transform;
        pTVar1 = pTVar1.Find("Label_No");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0001");
        pUVar2.text = pSVar4;
        var pUVar5_00 = this.GetComponent<UIPlayTween>();
        pUVar5_00.Play(true);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Reward/Slot/Label_Data");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pSVar4 = Inlined.FUN_024e6208(GStack_58.mCount, "N0");
        pUVar2.text = pSVar4;
        return;
    }
}