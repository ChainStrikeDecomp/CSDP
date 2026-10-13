using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Shop_Popup_Type_Detail : BaseSubUI
{
    private UILabel HMGMLAPEKHK;
    private UILabel OKECODHKCIO;
    private UI_Shop.ShopGoodsIcon MIEMIHOHCDJ;

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        GameObject this_00;
        UI_Shop.ShopGoodsIcon pUVar3;
        UIButton pUVar4;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Title/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Group_Goods/Label_Contents");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.OKECODHKCIO = pUVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Group_Goods");
        this_00 = pTVar1.gameObject;
        pUVar3 = this_00.AddComponent<UI_Shop.ShopGoodsIcon>();
        this.MIEMIHOHCDJ = pUVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Background/Button_Confirm");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar4.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Type_Detail);
            return;
        });
        return;
    }

    public void Set_1(ItemTableStr IEKHCBHNJPG)
    {
        TableManager this_00;
        UI_Shop.ShopGoodsIcon this_01;
        string pSVar1;
        ItemTableStr GStack_d8;
        itemBoostInfo aGStack_88;
        int iStack_34;

        if ((IEKHCBHNJPG.mTableID) == (800))
        {
            this_00 = TableManager.Instance;
            aGStack_88 = this_00.GetItemBoostInfo(IEKHCBHNJPG.mTableID);
            pSVar1 = IEKHCBHNJPG.mNameStr;
            iStack_34 = aGStack_88.mHourTime;
            pSVar1 = string.Format(pSVar1, iStack_34);
        }
        else
        {
            pSVar1 = IEKHCBHNJPG.mNameStr;
        }
        this.HMGMLAPEKHK.text = pSVar1;
        this.OKECODHKCIO.text = IEKHCBHNJPG.mDescriptionStr;
        this_01 = this.MIEMIHOHCDJ;
        var aGStack_88_00 = IEKHCBHNJPG;
        GStack_d8 = aGStack_88_00;
        this_01.SetItem(GStack_d8, null);
        return;
    }

    public void Set_3(EquipmentMainStr OJHKLJIPLEE)
    {
        UI_Shop.ShopGoodsIcon this_00;
        EquipmentMainStr GStack_110;

        this.HMGMLAPEKHK.text = OJHKLJIPLEE.mNameDesStr;
        this.OKECODHKCIO.text = OJHKLJIPLEE.mNameDesStr;
        this_00 = this.MIEMIHOHCDJ;
        var auStack_a8 = OJHKLJIPLEE;
        GStack_110 = auStack_a8;
        this_00.SetEquip(GStack_110, null);
        return;
    }

    public void Set(GoodsStr EDGEOEAJJGL)
    {
        UI_Shop.ShopGoodsIcon this_00;
        GoodsStr GStack_c0;

        this.HMGMLAPEKHK.text = EDGEOEAJJGL.mNameDesStr;
        this.OKECODHKCIO.text = EDGEOEAJJGL.mDescriptionStr;
        this_00 = this.MIEMIHOHCDJ;
        var auStack_78 = EDGEOEAJJGL;
        GStack_c0 = auStack_78;
        this_00.SetGoods(GStack_c0, null);
        return;
    }

}