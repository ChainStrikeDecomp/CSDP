using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Popup_Buff_Tooltip : BaseSubUI
{
    private TweenAlpha CJFHKOCHLFA;
    private UILabel COFOPIBLIOD;
    private Item[] MNFAKHIGPFJ;
    private UIGrid KNLGJKILICE;
    private float BDCHCIKGMOE;
    private UISprite MHGONPEKLOG;
    private float FDGFLPMANJI;
    private UILabel HMGMLAPEKHK;
    private Vector3 GJECCIAPDCN;

    public class Item : MonoBehaviour
    {
        public UILabel mLbTitle;
        public UILabel mLbDesc;
    }

    public struct Data
    {
        public string mTitle;
        public string mDesc;
    }

    public UI_Popup_Buff_Tooltip() : base()
    {
        MNFAKHIGPFJ = new Item[0x1e];
        GJECCIAPDCN = Vector3.zero;
    }

    public void Init()
    {
        int iVar1;
        TweenAlpha this_00;
        Transform pTVar2;
        UISprite this_01;
        UIGrid pUVar3;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        GameObject BGPFPBHEKJL;
        Vector3 VVar7;

        this_00 = this.GetComponent<TweenAlpha>();
        this.CJFHKOCHLFA = this_00;
        this_00.enabled = false;
        this.InitItems();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base");
        this_01 = pTVar2.GetComponent<UISprite>();
        this.MHGONPEKLOG = this_01;
        iVar1 = this_01.height;
        this.FDGFLPMANJI = iVar1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Grid");
        pUVar3 = pTVar2.GetComponent<UIGrid>();
        this.KNLGJKILICE = pUVar3;
        this.BDCHCIKGMOE = pUVar3.cellHeight;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Grid/Item_X");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.COFOPIBLIOD = pUVar4;
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle0064");
        pUVar4.text = pSVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label_Goal");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar4;
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle0049");
        pUVar4.text = pSVar6;
        pTVar2 = this.HMGMLAPEKHK.transform;
        VVar7 = pTVar2.localPosition;
        this.GJECCIAPDCN.x = VVar7.x;
        this.GJECCIAPDCN.y = VVar7.y;
        this.GJECCIAPDCN.z = VVar7.z;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void InitItems()
    {
        Transform pTVar1;
        GameObject this_00;
        Item original;
        UILabel pUVar2;
        UILabel pUVar3;
        long lVar4;
        Item this_01;
        Transform pTVar6;
        Item[] pUVar7;
        uint uVar8;
        Vector3 value;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Grid/Item");
        this_00 = pTVar1.gameObject;
        original = this_00.AddComponent<Item>();
        pTVar1 = original.transform;
        pTVar1 = pTVar1.Find("Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        original.mLbTitle = pUVar2;
        pTVar1 = original.transform;
        pTVar1 = pTVar1.Find("Label_Description");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        original.mLbDesc = pUVar3;
        pUVar7 = this.MNFAKHIGPFJ;
        if ((pUVar7) != (null))
        {
            pUVar7[0] = original;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Grid");
            uVar8 = 1;
            while (true)
            {
                if ((this.MNFAKHIGPFJ.Length) <= (uVar8))
                {
                    return;
                }
                this_01 = Instantiate<Item>(original);
                pTVar6 = this_01.transform;
                pTVar6.parent = pTVar1;
                if ((this_01) == (null))
                {
                    break;
                }
                pTVar6 = this_01.transform;
                value = Vector3.one;
                pTVar6.localScale = value;
                pUVar7 = this.MNFAKHIGPFJ;
                lVar4 = uVar8;
                uVar8 = (uVar8) + (1);
                pUVar7[lVar4] = this_01;
            }
        }
    }

    public override void UpdateTarget()
    {
        GameObject this_00;
        this_00 = this.gameObject;
        this_00.SetActive(false);
        return;
    }

    public void Hide(Action ACNMKHLKKMF)
    {
        List<EventDelegate> GKMEFHBPPKM;

        this.CJFHKOCHLFA.ResetToBeginning();
        this.CJFHKOCHLFA.PlayForward();
        GKMEFHBPPKM = this.CJFHKOCHLFA.onFinished;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            GameObject this_00;

            this_00 = this.gameObject;
            this_00.SetActive(false);
            if ((ACNMKHLKKMF) != (null))
            {
                ACNMKHLKKMF.Invoke();
                return;
            }
            return;
        });
        return;
    }

    public void Show(BattlePawn IGBLBAECHJP)
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.CJFHKOCHLFA.ResetToBeginning();
        this.CJFHKOCHLFA.enabled = false;
        this.SetText(IGBLBAECHJP);
        return;
    }

    public void SetText(BattlePawn IGBLBAECHJP)
    {
        Vector3 b;
        bool bVar3;
        int iVar4;
        List<Data> this_00;
        BattlePartyManager this_01;
        BattleParty this_02;
        TableManager pTVar5;
        string pUVar6;
        BattlePawnStatus pBVar7;
        string pSVar8;
        string pSVar9;
        string FJIFEIABLFE;
        GameObject pGVar11;
        Transform this_03;
        string ppSVar12;
        UIGrid pUVar13;
        int index;
        UILabel pUVar14;
        Item[] pUVar15;
        Data UVar16;
        Vector3 VVar17;
        BattlePawnStatStr GStack_6c8;
        BattlePawnStatStr GStack_628;
        BattlePawnStatStr GStack_588;
        BattlePawnStatStr GStack_4e8;
        BattlePawnStatStr GStack_448;
        BattlePawnStatStr GStack_3a8;
        BattlePawnStatStr GStack_308;
        BattlePawnStatStr GStack_268;
        BattlePawnStatStr GStack_1c8;
        BattlePawnStatStr GStack_128;
        List<Data> pLStack_88;

        GStack_128 = new();
        GStack_1c8 = new();
        GStack_268 = new();
        GStack_308 = new();
        GStack_3a8 = new();
        this_00 = new();
        pLStack_88 = this_00;
        this_01 = BattlePartyManager.Instance;
        iVar4 = IGBLBAECHJP.GetPartyUID();
        this_02 = this_01.GetPartyByUID(iVar4);
        GStack_448 = this_02.GetAddStatByLeaderSkill();
        GStack_128 = GStack_448;
        pTVar5 = TableManager.Instance;
        pUVar6 = pTVar5.GetDescription("battle0050");
        AddString_SelectPawnToopTip(pLStack_88, pUVar6, GStack_128);
        pBVar7 = IGBLBAECHJP.GetStatus();
        GStack_4e8 = pBVar7.GetAddStatByStageSkill_1();
        GStack_1c8 = GStack_4e8;
        pTVar5 = TableManager.Instance;
        pUVar6 = pTVar5.GetDescription("battle0051");
        AddString_SelectPawnToopTip(pLStack_88, pUVar6, GStack_1c8);
        pBVar7 = IGBLBAECHJP.GetStatus();
        GStack_588 = pBVar7.GetAddStatByNexusSkill();
        GStack_268 = GStack_588;
        pTVar5 = TableManager.Instance;
        pUVar6 = pTVar5.GetDescription("battle0052");
        AddString_SelectPawnToopTip(pLStack_88, pUVar6, GStack_268);
        pBVar7 = IGBLBAECHJP.GetStatus();
        GStack_628 = pBVar7.GetAddStatByGuildBuff();
        GStack_308 = GStack_628;
        pTVar5 = TableManager.Instance;
        pUVar6 = pTVar5.GetDescription("guild_default_59");
        AddString_SelectPawnToopTip(pLStack_88, pUVar6, GStack_308);
        pBVar7 = IGBLBAECHJP.GetStatus();
        GStack_6c8 = pBVar7.GetAddStatByCollection();
        GStack_3a8 = GStack_6c8;
        pTVar5 = TableManager.Instance;
        pUVar6 = pTVar5.GetDescription("collection_set_1");
        AddString_SelectPawnToopTip(pLStack_88, pUVar6, GStack_3a8);
        iVar4 = IGBLBAECHJP.GetAddStatBySuddenDeath();
        if ((0) < (iVar4))
        {
            pTVar5 = TableManager.Instance;
            pSVar8 = pTVar5.GetDescription("battle0053");
            pTVar5 = TableManager.Instance;
            bVar3 = pTVar5.IsBlockedFunctionControl("201_7_4");
            if (bVar3)
            {
                pTVar5 = TableManager.Instance;
                ppSVar12 = "common1001";
            }
            else
            {
                pTVar5 = TableManager.Instance;
                ppSVar12 = "sudden_death_01";
            }
            pSVar9 = pTVar5.GetDescription(ppSVar12);
            pTVar5 = TableManager.Instance;
            FJIFEIABLFE = pTVar5.GetDescription("battle0054");
            pSVar9 = UtilityClass.StrFormat("{0} {1}% {2}", pSVar9, iVar4, FJIFEIABLFE);
            UVar16.mDesc = pSVar9;
            UVar16.mTitle = pSVar8;
            this_00.Add(UVar16);
        }
        index = 0;
        do
        {
            if ((this.MNFAKHIGPFJ.Length) <= (index))
            {
                pGVar11 = this.COFOPIBLIOD.gameObject;
                iVar4 = this_00.Count;
                UtilityClass.SetActiveSafe(pGVar11, (iVar4) == (0));
                iVar4 = this.GetActiveItem();
                this.MHGONPEKLOG.height = Mathf.FloorToInt((this.FDGFLPMANJI) + ((this.BDCHCIKGMOE) * ((iVar4) + (-(1)))));
                this_03 = this.HMGMLAPEKHK.transform;
                VVar17 = this.GJECCIAPDCN;
                b = new(0, (this.BDCHCIKGMOE) * ((iVar4) + (-(1))), 0);
                VVar17 = VVar17 + b;
                this_03.localPosition = VVar17;
                pUVar13 = this.KNLGJKILICE;
                pUVar13.Reposition();
                return;
            }
            iVar4 = this_00.Count;
            pUVar15 = this.MNFAKHIGPFJ;
            pGVar11 = pUVar15[index].gameObject;
            if ((index) < (iVar4))
            {
                UtilityClass.SetActiveSafe(pGVar11, true);
                pUVar15 = this.MNFAKHIGPFJ;
                pUVar14 = pUVar15[index].mLbTitle;
                UVar16 = this_00[index];
                pUVar14.text = UVar16.mTitle;
                pUVar15 = this.MNFAKHIGPFJ;
                pUVar14 = pUVar15[index].mLbDesc;
                UVar16 = this_00[index];
                pUVar14.text = UVar16.mDesc;
            }
            else
            {
                UtilityClass.SetActiveSafe(pGVar11, false);
            }
            index = (index) + (1);
        } while (true);
    }

    public void AddString_SelectPawnToopTip(List<Data> NPCGMCIPLPE, string MLPGFHMAGED, BattlePawnStatStr ACDIFCDPBKH)
    {
        ushort uVar1;
        ObscuredInt OVar2;
        string pSVar3;
        int iVar4;
        TableManager pTVar5;
        string pSVar6;
        string pSVar8;
        string ppSVar9;
        Data item;
        Data item_00;
        Data item_01;
        Data item_02;
        Data item_03;
        Data item_04;
        Data item_05;
        Data item_06;
        int iStack_54;

        OVar2 = ACDIFCDPBKH.mAttackValue;
        iVar4 = (OVar2);
        if ((iVar4) != (0))
        {
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("common1001");
            OVar2 = ACDIFCDPBKH.mAttackValue;
            iVar4 = (OVar2);
            iStack_54 = Mathf.Abs(iVar4);
            iVar4 = (ACDIFCDPBKH.mAttackValue);
            pSVar3 = "{0} {1}% {2}";
            if ((iVar4) < (1))
            {
                pTVar5 = TableManager.Instance;
                ppSVar9 = "battle0055";
            }
            else
            {
                pTVar5 = TableManager.Instance;
                ppSVar9 = "battle0054";
            }
            pSVar8 = pTVar5.GetDescription(ppSVar9);
            pSVar6 = UtilityClass.StrFormat(pSVar3, pSVar6, iStack_54, pSVar8);
            item.mDesc = pSVar6;
            item.mTitle = MLPGFHMAGED;
            NPCGMCIPLPE.Add(item);
        }
        OVar2 = ACDIFCDPBKH.mDefenseValue;
        iVar4 = (OVar2);
        if ((iVar4) != (0))
        {
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("common1002");
            OVar2 = ACDIFCDPBKH.mDefenseValue;
            iVar4 = (OVar2);
            iStack_54 = Mathf.Abs(iVar4);
            iVar4 = (ACDIFCDPBKH.mDefenseValue);
            pSVar3 = "{0} {1}% {2}";
            if ((iVar4) < (1))
            {
                pTVar5 = TableManager.Instance;
                ppSVar9 = "battle0055";
            }
            else
            {
                pTVar5 = TableManager.Instance;
                ppSVar9 = "battle0054";
            }
            pSVar8 = pTVar5.GetDescription(ppSVar9);
            pSVar6 = UtilityClass.StrFormat(pSVar3, pSVar6, iStack_54, pSVar8);
            item_00.mDesc = pSVar6;
            item_00.mTitle = MLPGFHMAGED;
            NPCGMCIPLPE.Add(item_00);
        }
        OVar2 = ACDIFCDPBKH.mHPValue;
        iVar4 = (OVar2);
        if ((iVar4) != (0))
        {
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("common1004");
            OVar2 = ACDIFCDPBKH.mHPValue;
            iVar4 = (OVar2);
            iStack_54 = Mathf.Abs(iVar4);
            iVar4 = (ACDIFCDPBKH.mHPValue);
            pSVar3 = "{0} {1}% {2}";
            if ((iVar4) < (1))
            {
                pTVar5 = TableManager.Instance;
                ppSVar9 = "battle0055";
            }
            else
            {
                pTVar5 = TableManager.Instance;
                ppSVar9 = "battle0054";
            }
            pSVar8 = pTVar5.GetDescription(ppSVar9);
            pSVar6 = UtilityClass.StrFormat(pSVar3, pSVar6, iStack_54, pSVar8);
            item_01.mDesc = pSVar6;
            item_01.mTitle = MLPGFHMAGED;
            NPCGMCIPLPE.Add(item_01);
        }
        OVar2 = ACDIFCDPBKH.mCoopAttackValue;
        iVar4 = (OVar2);
        if ((iVar4) != (0))
        {
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("common1003");
            OVar2 = ACDIFCDPBKH.mCoopAttackValue;
            iVar4 = (OVar2);
            iStack_54 = Mathf.Abs(iVar4);
            iVar4 = (ACDIFCDPBKH.mCoopAttackValue);
            pSVar3 = "{0} {1}% {2}";
            if ((iVar4) < (1))
            {
                pTVar5 = TableManager.Instance;
                ppSVar9 = "battle0055";
            }
            else
            {
                pTVar5 = TableManager.Instance;
                ppSVar9 = "battle0054";
            }
            pSVar8 = pTVar5.GetDescription(ppSVar9);
            pSVar6 = UtilityClass.StrFormat(pSVar3, pSVar6, iStack_54, pSVar8);
            item_02.mDesc = pSVar6;
            item_02.mTitle = MLPGFHMAGED;
            NPCGMCIPLPE.Add(item_02);
        }
        OVar2 = ACDIFCDPBKH.mCriticalRate;
        iVar4 = (OVar2);
        if ((iVar4) != (0))
        {
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("common1005");
            OVar2 = ACDIFCDPBKH.mCriticalRate;
            iVar4 = (OVar2);
            iStack_54 = Mathf.Abs(iVar4);
            iVar4 = (ACDIFCDPBKH.mCriticalRate);
            pSVar3 = "{0} {1}% {2}";
            if ((iVar4) < (1))
            {
                pTVar5 = TableManager.Instance;
                ppSVar9 = "battle0055";
            }
            else
            {
                pTVar5 = TableManager.Instance;
                ppSVar9 = "battle0054";
            }
            pSVar8 = pTVar5.GetDescription(ppSVar9);
            pSVar6 = UtilityClass.StrFormat(pSVar3, pSVar6, iStack_54, pSVar8);
            item_03.mDesc = pSVar6;
            item_03.mTitle = MLPGFHMAGED;
            NPCGMCIPLPE.Add(item_03);
        }
        OVar2 = ACDIFCDPBKH.mCriticalDamageRate;
        iVar4 = (OVar2);
        if ((iVar4) != (0))
        {
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("common1006");
            OVar2 = ACDIFCDPBKH.mCriticalDamageRate;
            iVar4 = (OVar2);
            iStack_54 = Mathf.Abs(iVar4);
            iVar4 = (ACDIFCDPBKH.mCriticalDamageRate);
            pSVar3 = "{0} {1}% {2}";
            if ((iVar4) < (1))
            {
                pTVar5 = TableManager.Instance;
                ppSVar9 = "battle0055";
            }
            else
            {
                pTVar5 = TableManager.Instance;
                ppSVar9 = "battle0054";
            }
            pSVar8 = pTVar5.GetDescription(ppSVar9);
            pSVar6 = UtilityClass.StrFormat(pSVar3, pSVar6, iStack_54, pSVar8);
            item_04.mDesc = pSVar6;
            item_04.mTitle = MLPGFHMAGED;
            NPCGMCIPLPE.Add(item_04);
        }
        OVar2 = ACDIFCDPBKH.mSpellHitRate;
        iVar4 = (OVar2);
        if ((iVar4) != (0))
        {
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("common1007");
            OVar2 = ACDIFCDPBKH.mSpellHitRate;
            iVar4 = (OVar2);
            iStack_54 = Mathf.Abs(iVar4);
            iVar4 = (ACDIFCDPBKH.mSpellHitRate);
            pSVar3 = "{0} {1}% {2}";
            if ((iVar4) < (1))
            {
                pTVar5 = TableManager.Instance;
                ppSVar9 = "battle0055";
            }
            else
            {
                pTVar5 = TableManager.Instance;
                ppSVar9 = "battle0054";
            }
            pSVar8 = pTVar5.GetDescription(ppSVar9);
            pSVar6 = UtilityClass.StrFormat(pSVar3, pSVar6, iStack_54, pSVar8);
            item_05.mDesc = pSVar6;
            item_05.mTitle = MLPGFHMAGED;
            NPCGMCIPLPE.Add(item_05);
        }
        OVar2 = ACDIFCDPBKH.mSpellResistanceRate;
        iVar4 = (OVar2);
        if ((iVar4) != (0))
        {
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("common1008");
            OVar2 = ACDIFCDPBKH.mSpellResistanceRate;
            iVar4 = (OVar2);
            iStack_54 = Mathf.Abs(iVar4);
            iVar4 = (ACDIFCDPBKH.mSpellResistanceRate);
            pSVar3 = "{0} {1}% {2}";
            if ((iVar4) < (1))
            {
                pTVar5 = TableManager.Instance;
                ppSVar9 = "battle0055";
            }
            else
            {
                pTVar5 = TableManager.Instance;
                ppSVar9 = "battle0054";
            }
            pSVar8 = pTVar5.GetDescription(ppSVar9);
            pSVar6 = UtilityClass.StrFormat(pSVar3, pSVar6, iStack_54, pSVar8);
            item_06.mDesc = pSVar6;
            item_06.mTitle = MLPGFHMAGED;
            NPCGMCIPLPE.Add(item_06);
        }
        return;
    }

    public int GetActiveItem()
    {
        bool bVar1;
        GameObject this_00;
        int iVar3;
        Item[] pUVar4;
        int uVar5;

        uVar5 = 1;
        iVar3 = 1;
        while (true)
        {
            if ((this.MNFAKHIGPFJ.Length) <= (uVar5))
            {
                return iVar3;
            }
            pUVar4 = this.MNFAKHIGPFJ;
            if ((pUVar4.Length) <= (uVar5))
            {
                break;
            }
            this_00 = pUVar4[uVar5].gameObject;
            bVar1 = this_00.activeSelf;
            iVar3 = (iVar3) + (bVar1 ? 1 : 0);
            uVar5 = (uVar5) + (1);
        }

        return 1;
    }
}