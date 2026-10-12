using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Shop_Select_Character : BaseSubUI
{
    private Transform JMEODLGHBMN;
    private UI_UPGridReuse OKANNJAGFLH;
    private Action<GameDefine.ShopStr> IJLGLEFNBMO;
    private List<GameDefine.ShopStr> JOBJAJDELGE;
    private GameDefine.ShopStr EKEAOMALLMJ;
    private UILabel LJGPIBIDCMC;

    public void Set(DisplayProductStr GPAENHMKAJL, Transform DMPCKJLPPBC, Action<ShopStr> LKPEJKPAIPB)
    {
        int NFCBLLCLGHM;
        List<ShopStr> pLVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        UI_UPGridReuse this_02;
        List<EventDelegate> pLVar9;
        DisplayProductStr GStack_60;

        var this_00 = this.transform;
        this.JMEODLGHBMN = DMPCKJLPPBC;
        this.IJLGLEFNBMO = LKPEJKPAIPB;
        GStack_60 = GPAENHMKAJL;
        pLVar1 = this.GetShopStrs(GStack_60);
        this.JOBJAJDELGE = pLVar1;
        pTVar2 = this_00.Find("Base/Label_Cha");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar3;
        pTVar2 = this_00.Find("Base/Title/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("shop_10051_desc_2");
        pUVar3.text = pSVar5;
        pTVar2 = this_00.Find("Group_Info/Label_Info");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("shop_10051_desc_3");
        pUVar3.text = pSVar5;
        pTVar2 = this_00.Find("UI_Shop_Select_Character_Btn_Ok/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("summon_0141");
        pUVar3.text = pSVar5;
        pTVar2 = this_00.Find("Btn_Close");
        var pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar9 = pUVar6.onClick;
        EventDelegate.Set(pLVar9, this.ClickBack);
        pTVar2 = this_00.Find("UI_Shop_Select_Character_Btn_Ok");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        pLVar9 = pUVar6.onClick;
        EventDelegate.Set(pLVar9, this.ClickSelect);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scroll View/Grid");
        var pUVar6_00 = pTVar2.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar6_00;
        pUVar6_00.InitSlots<UI_CharSlot>(this.InitSlot);
        this_02 = this.OKANNJAGFLH;
        NFCBLLCLGHM = this.JOBJAJDELGE.Count;
        this_02.UpdateSlotDatas(NFCBLLCLGHM);
        this.SetSelected(0);
        return;
    }

    public void ClickBack()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Select_Character);
        return;
    }

    public void ClickSelect()
    {
        Transform pTVar1;
        UILabel this_00;
        string LNENGBAHBKI;
        GameObject this_01;
        UI_PortraitInfo this_02;

        var this_03 = this.IJLGLEFNBMO;
        if ((this_03) != (null))
        {
            var GStack_140_00 = this.EKEAOMALLMJ;
            this_03.Invoke(GStack_140_00);
        }
        pTVar1 = this.JMEODLGHBMN.Find("item_Char/UI_Shop_Btn_Select/Label");
        this_00 = pTVar1.GetComponent<UILabel>();
        var GStack_240 = this.EKEAOMALLMJ;
        var GStack_140 = this.GetCharTable(GStack_240);
        var GStack_2f8 = GStack_140;
        LNENGBAHBKI = this.GetCharName(GStack_2f8);
        this_00.text = LNENGBAHBKI;
        pTVar1 = this.JMEODLGHBMN.Find("item_Char/Group_Char_Slot");
        this_01 = pTVar1.gameObject;
        this_02 = this_01.AddComponent<UI_PortraitInfo>();
        this_02.Init();
        var GStack_4b0 = this.EKEAOMALLMJ;
        var GStack_3b0 = this.GetCharTable(GStack_4b0);
        var GStack_590 = GStack_3b0;
        this_02.SetData_1(GStack_590, EPARTY_TYPE.USER, 1, new());
        var pUVar2 = this_02.gameObject;
        pUVar2.SetActive(true);
        this.ClickBack();
        return;
    }

    public List<ShopStr> GetShopStrs(DisplayProductStr GPAENHMKAJL)
    {
        int iVar1;
        List<ShopStr> this_00;
        TableManager this_01;
        int index;
        ShopStr GStack_260;
        ShopStr GStack_160;

        this_00 = new();
        index = 0;
        while (true)
        {
            iVar1 = GPAENHMKAJL.mShopIdList.Count;
            if ((iVar1) <= (index))
            {
                return this_00;
            }
            this_01 = TableManager.Instance;
            iVar1 = GPAENHMKAJL.mShopIdList[index];
            GStack_260 = this_01.GetShopTable(iVar1);
            if ((this_00) == (null))
            {
                break;
            }
            GStack_160 = GStack_260;
            this_00.Add(GStack_160);
            index = (index) + (1);
        }
        return null;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        UI_CharSlot this_01;
        UI_PortraitInfo pUVar5;
        GameObject this_04;

        var nIndex = FGNBLEPEEJI;
        this_01 = KPABBBGBLAP.GetComponent<UI_CharSlot>();
        var GStack_1f8 = this.JOBJAJDELGE[nIndex];
        var GStack_3b0 = GStack_1f8;
        var GStack_2b0 = this.GetCharTable(GStack_3b0);
        var auStack_f8 = GStack_2b0;
        var uVar3 = auStack_f8.Equals(new CharacterTableStr());
        if (!uVar3)
        {
            this_01.SetData(new(), (CharacterObj IHDIMAPMCNH) =>
            {
                this.SetSelected(nIndex);
                return;
            }, null);
            pUVar5 = this_01.mPortrait;
            GStack_2b0 = auStack_f8;
            var GStack_5e0 = GStack_2b0;
            pUVar5.SetData_1(GStack_5e0, EPARTY_TYPE.USER, 1, new());
            pUVar5 = this_01.mPortrait;
            this_04 = pUVar5.gameObject;
            this_04.SetActive(true);
        }
        return;
    }

    public void SetSelected(int IDMNGAEOCBB)
    {
        int iVar1;
        GameObject[] pGVar2;
        UI_CharSlot pUVar4;
        string LNENGBAHBKI;
        UILabel this_00;
        uint uVar7;
        CharacterTableStr GStack_4c0;
        ShopStr GStack_408;
        CharacterTableStr GStack_308;
        ShopStr GStack_250;
        ShopStr GStack_150;

        uVar7 = 0;
        while (true)
        {
            pGVar2 = this.OKANNJAGFLH.Slots;
            iVar1 = pGVar2.Length;
            pGVar2 = this.OKANNJAGFLH.Slots;
            if ((iVar1) <= (uVar7))
            {
                break;
            }
            pUVar4 = pGVar2[uVar7].GetComponent<UI_CharSlot>();
            pUVar4.SetSelecting(false);
            uVar7 = (uVar7) + (1);
        }
        pUVar4 = pGVar2[IDMNGAEOCBB].GetComponent<UI_CharSlot>();
        pUVar4.SetSelecting(true);
        GStack_150 = this.JOBJAJDELGE[IDMNGAEOCBB];
        this.EKEAOMALLMJ = GStack_150;
        this_00 = this.LJGPIBIDCMC;
        GStack_250 = this.JOBJAJDELGE[IDMNGAEOCBB];
        GStack_408 = GStack_250;
        GStack_308 = this.GetCharTable(GStack_408);
        GStack_4c0 = GStack_308;
        LNENGBAHBKI = this.GetCharName(GStack_4c0);
        this_00.text = LNENGBAHBKI;
        return;
    }

    public string GetCharName(CharacterTableStr HPFPEOIINDC)
    {
        TableManager this_00;
        string pSVar5;
        string pSVar6;

        var uVar3 = HPFPEOIINDC.Equals(new CharacterTableStr());
        pSVar6 = string.Empty;
        if (!uVar3)
        {
            pSVar6 = HPFPEOIINDC.mCharNameStr;
            this_00 = TableManager.Instance;
            pSVar5 = this_00.GetDescription("summon_0150");
            pSVar5 = UtilityClass.StrFormat(pSVar5, HPFPEOIINDC.mGrade);
            pSVar6 = UtilityClass.StrFormat_1("{0} {1}", pSVar5, pSVar6);
        }
        return pSVar6;
    }

    public CharacterTableStr GetCharTable(ShopStr FFMDEOBDBOE)
    {
        int iVar1;
        TableManager pTVar2;
        List<RewardTableStr> this_00;
        List<InnerPackageDataStr> this_01;
        int index;
        int index_00;
        PackageStr GVar3;
        RewardTableStr GStack_88;

        pTVar2 = TableManager.Instance;
        GVar3 = pTVar2.GetPackageTable(FFMDEOBDBOE.mPackageId);
        this_01 = GVar3.mRewards;
        index = 0;
        do
        {
            iVar1 = this_01.Count;
            if ((iVar1) <= (index))
            {
                return new();
            }
            pTVar2 = TableManager.Instance;
            var GStack_88_00 = this_01[index];
            this_00 = pTVar2.GetRewardTable(GStack_88_00.mRewardTableID);
            index_00 = 0;
            while (true)
            {
                iVar1 = this_00.Count;
                if ((iVar1) <= (index_00))
                {
                    break;
                }
                GStack_88 = this_00[index_00];
                if ((GStack_88.mType) == EGAME_GOODS_TYPE.CHAR)
                {
                    pTVar2 = TableManager.Instance;
                    if ((this_00) != (null))
                    {
                        GStack_88 = this_00[index_00];
                        if ((pTVar2) != (null))
                        {
                            return pTVar2.GetCharacterTable(GStack_88.mRewardID);
                        }
                    }
                }
                index_00 = (index_00) + (1);
            }
            index = (index) + (1);
        } while (true);
    }
}