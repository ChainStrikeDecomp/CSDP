using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static GameDefine.SaveData_RepeatOption;

[CanBack]
public class UI_Result_Repeat_Option : BaseSubUI
{
    private Action PEOJEGONINK;
    private UILabel CLBPGHHJPOK;
    private int CNPNKFPCCBP;
    private UIToggle MCNOLBPNDAE;
    private UIToggle JOODJKKHBBO;
    private UIToggle CJKABEABNFN;
    private UIToggle EJDPCLMPJOG;
    private UIToggle OGHHKPGGCAM;
    private UIToggle OLPKFJCNBBE;

    public override void CustomBackFunction()
    {
        Action this_00;

        this_00 = this.PEOJEGONINK;
        if ((this_00) != (null))
        {
            this_00.Invoke();
        }
        Close();
        return;
    }

    public void Init(Action PEKCEGADOCP)
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;
        GameObject pGVar7;

        this.PEOJEGONINK = PEKCEGADOCP;
        pTVar1 = this.LOOBBJGDEEF.Find("Title/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battleready0064");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List01/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("expedition_0012");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Label_Info");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("dungeon_popup_txt_36_2");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List02/UI_Result_Repeat_Option_Btn_Help01/ToolTip/Description");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("dungeon_popup_txt_34");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List03/UI_Result_Repeat_Option_Btn_Help02/ToolTip/Description");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("dungeon_popup_txt_33");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List06/UI_Result_Repeat_Option_Btn_Help03/ToolTip/Description");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("dungeon_popup_txt_35");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List07/UI_Result_Repeat_Option_Btn_Help04/ToolTip/Description");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("dungeon_popup_txt_36");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("UI_Result_Repeat_Option_Btn_Cancel/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0008");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("UI_Result_Repeat_Option_Btn_Ok/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0112");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("UI_Result_Repeat_Option_Btn_Cancel");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, ClickCancel);
        pTVar1 = this.LOOBBJGDEEF.Find("UI_Result_Repeat_Option_Btn_Ok");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, ClickSave);
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List02/UI_Result_Repeat_Option_Btn_Option01");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, () => { this.OpenEquipOption(GameDefine.eREPEAT_EQUIP.DISMANTLE); });
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List03/UI_Result_Repeat_Option_Btn_Option02");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, () => { this.OpenEquipOption(GameDefine.eREPEAT_EQUIP.SELL); });
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List02/UI_Result_Repeat_Option_Btn_Help01");
        var pUVar5_et = pTVar1.GetComponent<UIEventTrigger>();
        pTVar1 = pUVar5_et.transform;
        pTVar1 = pTVar1.Find("ToolTip");
        pGVar7 = pTVar1.gameObject;
        var tg1 = pGVar7;
        EventDelegate.Set(pUVar5_et.onPress, () => { tg1.SetActive(true); });
        EventDelegate.Set(pUVar5_et.onRelease, () => { tg1.SetActive(false); });
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List03/UI_Result_Repeat_Option_Btn_Help02");
        pUVar5_et = pTVar1.GetComponent<UIEventTrigger>();
        pTVar1 = pUVar5_et.transform;
        pTVar1 = pTVar1.Find("ToolTip");
        var pOVar8 = pTVar1.gameObject;
        // pOVar8
        var tg2 = pOVar8;
        EventDelegate.Set(pUVar5_et.onPress, () => { tg2.SetActive(true); });
        EventDelegate.Set(pUVar5_et.onRelease, () => { tg2.SetActive(false); });
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List06/UI_Result_Repeat_Option_Btn_Help03");
        pUVar5_et = pTVar1.GetComponent<UIEventTrigger>();
        pTVar1 = pUVar5_et.transform;
        pTVar1 = pTVar1.Find("ToolTip");
        pGVar7 = pTVar1.gameObject;
        if ((pUVar5_et) != (null))
        {
            // pGVar7
            var tg3 = pGVar7;
            EventDelegate.Set(pUVar5_et.onPress, () => { tg3.SetActive(true); });
            EventDelegate.Set(pUVar5_et.onRelease, () => { tg3.SetActive(false); });
            pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List07/UI_Result_Repeat_Option_Btn_Help04");
            pUVar5_et = pTVar1.GetComponent<UIEventTrigger>();
            pTVar1 = pUVar5_et.transform;
            pTVar1 = pTVar1.Find("ToolTip");
            pOVar8 = pTVar1.gameObject;
            if ((pUVar5_et) != (null))
            {
                // pOVar8
                var tg4 = pOVar8;
                EventDelegate.Set(pUVar5_et.onPress, () => { tg4.SetActive(true); });
                EventDelegate.Set(pUVar5_et.onRelease, () => { tg4.SetActive(false); });
                this.InitTgs();
                this.InitCount();
                return;
            }
        }
    }

    public void OpenEquipOption(GameDefine.eREPEAT_EQUIP DJGCFHHJPLL)
    {
        UIManager pUVar2;
        UI_Char_Equip_Popup_Equip_Auto_Sell this_00;
        GameDefine.eREPEAT_EQUIP DJGCFHHJPLL_00;

        if ((DJGCFHHJPLL) == (eREPEAT_EQUIP.SELL))
        {
            pUVar2 = UIManager.Instance;
            this_00 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Auto_Sell) as UI_Char_Equip_Popup_Equip_Auto_Sell;
            DJGCFHHJPLL_00 = eREPEAT_EQUIP.SELL;
        }
        else
        {
            if ((DJGCFHHJPLL) != (eREPEAT_EQUIP.DISMANTLE))
            {
                return;
            }
            pUVar2 = UIManager.Instance;
            this_00 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Auto_Sell) as UI_Char_Equip_Popup_Equip_Auto_Sell;
            DJGCFHHJPLL_00 = eREPEAT_EQUIP.DISMANTLE;
        }
        this_00.Init(DJGCFHHJPLL_00);
        return;
    }

    public void InitCount()
    {
        List<Count> this_00;
        bool bVar1;
        int IKNPJEDDCOB;
        Transform pTVar2;
        UILabel pUVar3;
        UIEventTrigger pUVar4;
        GameInfo this_01;
        Count GVar8;
        List<EventDelegate> pLVar10;
        SaveData_RepeatOption GStack_50;

        pTVar2 = this.LOOBBJGDEEF.Find("Group_List/List01/Counte/Label_Counter");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.CLBPGHHJPOK = pUVar3;
        pTVar2 = this.LOOBBJGDEEF.Find("Group_List/List01/Counte/UI_Result_Repeat_Option_Btn_Left");
        pUVar4 = pTVar2.GetComponent<UIEventTrigger>();
        pLVar10 = pUVar4.onClick;
        EventDelegate.Set(pLVar10, () =>
        {
            this.SetCount((this.CNPNKFPCCBP) + (-(1)));
            return;
        });
        pTVar2 = this.LOOBBJGDEEF.Find("Group_List/List01/Counte/UI_Result_Repeat_Option_Btn_Right");
        pUVar4 = pTVar2.GetComponent<UIEventTrigger>();
        pLVar10 = pUVar4.onClick;
        EventDelegate.Set(pLVar10, () =>
        {
            this.SetCount((this.CNPNKFPCCBP) + (1));
            return;
        });
        this_01 = GameInfo.Instance;
        GStack_50 = this_01.LoadRepeatOption();
        var auVar13 = GStack_50.Equals(new SaveData_RepeatOption());
        if (!auVar13)
        {
            bVar1 = GStack_50.mCount.Exists((Count LGMPNDOONNL) =>
            {
                GameInfo this_00;
                ChapterStr GStack_a8;
                this_00 = GameInfo.Instance;
                GStack_a8 = this_00.CurrentChapter;
                return (GStack_a8.mType) == (LGMPNDOONNL.mChapterType);
            });
            if (bVar1)
            {
                this_00 = GStack_50.mCount;
                GVar8 = this_00.Find((Count LGMPNDOONNL) =>
                {
                    GameInfo this_00;
                    ChapterStr GStack_a8;

                    this_00 = GameInfo.Instance;
                    GStack_a8 = this_00.CurrentChapter;
                    return (GStack_a8.mType) == (LGMPNDOONNL.mChapterType);
                });
                IKNPJEDDCOB = GVar8.mValue;
                this.SetCount(IKNPJEDDCOB);
                return;
            }
        }
        IKNPJEDDCOB = this.GetMaximum();
        this.SetCount(IKNPJEDDCOB);
        return;
    }

    public void InitTgs()
    {
        bool LNENGBAHBKI;
        Transform pTVar1;
        UIToggle pUVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        GameInfo this_00;
        SaveData_RepeatOption GStack_50;

        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List02/Toggle_Check");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        this.MCNOLBPNDAE = pUVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List03/Toggle_Check");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        this.JOODJKKHBBO = pUVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List04/Toggle_Check");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        this.CJKABEABNFN = pUVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List05/Toggle_Check");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        this.EJDPCLMPJOG = pUVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List06/Toggle_Check");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        this.OGHHKPGGCAM = pUVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("Group_List/List07/Toggle_Check");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        this.OLPKFJCNBBE = pUVar2;
        pTVar1 = this.MCNOLBPNDAE.transform;
        pTVar1 = pTVar1.parent;
        pTVar1 = pTVar1.Find("Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("chain_battle_002");
        pUVar3.text = pSVar5;
        pTVar1 = this.JOODJKKHBBO.transform;
        pTVar1 = pTVar1.parent;
        pTVar1 = pTVar1.Find("Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("chain_battle_001");
        pUVar3.text = pSVar5;
        pTVar1 = this.CJKABEABNFN.transform;
        pTVar1 = pTVar1.parent;
        pTVar1 = pTVar1.Find("Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("chain_battle_003");
        pUVar3.text = pSVar5;
        pTVar1 = this.EJDPCLMPJOG.transform;
        pTVar1 = pTVar1.parent;
        pTVar1 = pTVar1.Find("Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("chain_battle_004");
        pUVar3.text = pSVar5;
        pTVar1 = this.OGHHKPGGCAM.transform;
        pTVar1 = pTVar1.parent;
        pTVar1 = pTVar1.Find("Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("chain_battle_005");
        pUVar3.text = pSVar5;
        pTVar1 = this.OLPKFJCNBBE.transform;
        pTVar1 = pTVar1.parent;
        pTVar1 = pTVar1.Find("Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("chain_battle_006");
        pUVar3.text = pSVar5;
        this_00 = GameInfo.Instance;
        GStack_50 = this_00.LoadRepeatOption();
        var uVar8 = GStack_50.Equals(new SaveData_RepeatOption());
        if (!uVar8)
        {
            // boxing artifacts...?
            //GStack_50.mEquipDismantle = SUB81(pGVar9.mCount[1], 0);
            //GStack_50 = pGVar9;
            LNENGBAHBKI = (GStack_50.mEquipDismantle) != (false);
            this.MCNOLBPNDAE.value = LNENGBAHBKI;
            this.JOODJKKHBBO.value = (GStack_50.mEquipSell) != (false);
            this.CJKABEABNFN.value = (GStack_50.mCharMaxLv) != (false);
            this.EJDPCLMPJOG.value = (GStack_50.mIgnoreDepeat) != (false);
            this.OGHHKPGGCAM.value = (GStack_50.mVibration) != (false);
            this.OLPKFJCNBBE.value = (GStack_50.mUseFriend) != (false);
        }
        return;
    }

    public void Close()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Result_Repeat_Option);
        return;
    }

    public void ClickCancel()
    {
        var this_00 = this.PEOJEGONINK;
        if ((this_00) != (null))
        {
            this_00.Invoke();
        }
        this.Close();
        return;
    }

    public void ClickSave()
    {
        SaveData_RepeatOption.Count item;
        bool bVar1;
        bool bVar2;
        GameInfo pGVar3;
        SaveData_RepeatOption MDDAJLPGJNB;
        ChapterStr GStack_c8;

        pGVar3 = GameInfo.Instance;
        GStack_c8 = pGVar3.CurrentChapter;
        item.mValue = this.CNPNKFPCCBP;
        item.mChapterType = GStack_c8.mType;
        var method_00 = new List<SaveData_RepeatOption.Count>();
        method_00.Add(item);
        bVar1 = this.MCNOLBPNDAE.value;
        bVar2 = this.JOODJKKHBBO.value;
        MDDAJLPGJNB.mEquipSell = bVar2;
        MDDAJLPGJNB.mEquipDismantle = bVar1;
        bVar1 = this.CJKABEABNFN.value;
        MDDAJLPGJNB.mCharMaxLv = bVar1;
        bVar1 = this.EJDPCLMPJOG.value;
        MDDAJLPGJNB.mIgnoreDepeat = bVar1;
        bVar1 = this.OGHHKPGGCAM.value;
        bVar2 = this.OLPKFJCNBBE.value;
        MDDAJLPGJNB.mVibration = bVar1;
        MDDAJLPGJNB.mUseFriend = bVar2;
        pGVar3 = GameInfo.Instance;
        MDDAJLPGJNB.mCount = method_00;
        pGVar3.SaveRepeatOption(MDDAJLPGJNB);
        this.Close();
        return;
    }

    public int GetMaximum()
    {
        GameInfo pGVar3;
        TableManager pTVar4;
        DungeonLimitTalbeStr GVar5;
        GameTableDataStr GVar6;
        InnerDungeonLimitTalbeStr GStack_d0;
        ChapterStr GStack_b8;

        pGVar3 = GameInfo.Instance;
        GStack_b8 = pGVar3.CurrentChapter;
        if ((GStack_b8.mType) < ChapterType.Cronous)
        {
            if (GStack_b8.mType == ChapterType.NormalBattle || GStack_b8.mType == ChapterType.Equipment || GStack_b8.mType == ChapterType.Evolution_Material)
            {
                pTVar4 = TableManager.Instance;
                GVar6 = pTVar4.GetGameInfo(0x6419b, 0);
                return GVar6.mValue01;
            }
            if (GStack_b8.mType == ChapterType.PVP || GStack_b8.mType == ChapterType.All_Material || GStack_b8.mType == ChapterType.RealTime_PVP)
            {
                return 0;
            }
            if ((GStack_b8.mType) != ChapterType.Awaken_Material)
            {
                if ((GStack_b8.mType) != ChapterType.Event)
                {
                    if ((GStack_b8.mType) != ChapterType.Legend_Material)
                    {
                        return 0;
                    }
                    pGVar3 = GameInfo.Instance;
                    GStack_b8 = pGVar3.CurrentChapter;
                    if ((GStack_b8.mDungeonLimitId) == (10000))
                    {
                        pTVar4 = TableManager.Instance;
                        GVar6 = pTVar4.GetGameInfo(0x6419b, 0);
                        return GVar6.mValue01;
                    }
                }
            }
        }
        else
        {
            if ((GStack_b8.mType) != ChapterType.Event)
            {
                if ((GStack_b8.mType) != ChapterType.Legend_Material)
                {
                    return 0;
                }
                pGVar3 = GameInfo.Instance;
                GStack_b8 = pGVar3.CurrentChapter;
                if ((GStack_b8.mDungeonLimitId) == (10000))
                {
                    pTVar4 = TableManager.Instance;
                    GVar6 = pTVar4.GetGameInfo(0x6419b, 0);
                    return GVar6.mValue01;
                }
            }
        }
        pTVar4 = TableManager.Instance;
        pGVar3 = GameInfo.Instance;
        GStack_b8 = pGVar3.CurrentChapter;
        GVar5 = pTVar4.GetDungeonLimitTable(GStack_b8.mDungeonLimitId);
        GStack_d0 = GVar5.list[0];
        return GStack_d0.enterLimit;
    }

    public void SetCount(int IKNPJEDDCOB)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        string LNENGBAHBKI;
        UILabel this_00;

        uVar1 = this.GetMinimum();
        iVar2 = this.GetMaximum();
        iVar3 = iVar2;
        if ((uVar1) <= (IKNPJEDDCOB))
        {
            iVar3 = IKNPJEDDCOB;
            if (iVar2 < IKNPJEDDCOB)
            {
                iVar3 = this.GetMinimum();
            }
        }
        this.CNPNKFPCCBP = iVar3;
        this_00 = this.CLBPGHHJPOK;
        LNENGBAHBKI = Inlined.FUN_024e61d4(this.CNPNKFPCCBP);
        this_00.text = LNENGBAHBKI;
        return;
    }

    public int GetMinimum()
    {
        GameInfo this_00;
        TableManager this_01;
        GameTableDataStr GVar2;
        ChapterStr GStack_a8;

        this_00 = GameInfo.Instance;
        GStack_a8 = this_00.CurrentChapter;
        if ((GStack_a8.mType) < ChapterType.Cronous)
        {
            if (GStack_a8.mType == ChapterType.NormalBattle || GStack_a8.mType == ChapterType.Equipment || GStack_a8.mType == ChapterType.Evolution_Material)
            {
                this_01 = TableManager.Instance;
                GVar2 = this_01.GetGameInfo(0x6419a, 0);
                return GVar2.mValue01;
            }
            if (GStack_a8.mType == ChapterType.PVP || GStack_a8.mType == ChapterType.All_Material || GStack_a8.mType == ChapterType.RealTime_PVP)
            {
                return 0;
            }
            if ((GStack_a8.mType) == ChapterType.Awaken_Material)
            {
                return 1;
            }
        }
        if (GStack_a8.mType != ChapterType.Legend_Material && GStack_a8.mType != ChapterType.Event)
        {
            return 0;
        }
        return 1;
    }
}