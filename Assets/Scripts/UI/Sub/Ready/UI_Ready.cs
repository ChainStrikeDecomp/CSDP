using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;
using static UI_TopInfo;

[CanBack]
public class UI_Ready : Base_UI_Ready
{
    private GameObject[,] GJGLNHFEMCC;
    private GameObject[,] JGDKIPGJKKE;
    private UI_Ready_Arrangement_Slot_MyCharacter[,] MHDLOBAJGLM;
    private UI_Ready_Arrangement_Slot_Enemy[,] JMNKMOMEJIJ;
    private UILabel AMMEJJHOBBK;
    private UILabel EGIGBKBLNJF;
    private GameObject PDLFFHLFJDH;
    private Coroutine CELHOLKNMOJ;
    private int PNEMAOGMCHC;
    private GameObject[] HAOJPENAFEE;
    private GameObject LIIBKNKDPID;
    private List<GameDefine.FriendRepresentativeObj> AIEMIIJGOHN;
    private UI_UPGridReuse FFGEGLEJKLH;
    private WaitForSeconds PIKLMHLNAIN;
    private bool NGKOLNKGODE;

    public UI_Ready()
    {
        GJGLNHFEMCC = new GameObject[5, 7];
        JGDKIPGJKKE = new GameObject[5, 7];
        MHDLOBAJGLM = new UI_Ready_Arrangement_Slot_MyCharacter[5, 7];
        JMNKMOMEJIJ = new UI_Ready_Arrangement_Slot_Enemy[5, 7];
        HAOJPENAFEE = new GameObject[5];
        PIKLMHLNAIN = new(1.0f);
    }

    public void Init()
    {
        bool bVar3;
        Transform pTVar4;
        GameInfo pGVar5;
        WaveManager this_00;
        UIManager pUVar6;
        UI_Ready_Mouse this_01;
        UIButton pUVar8;
        UILabel pUVar10;
        TableManager pTVar11;
        string pSVar12;
        UIEventTrigger AEGAPEGBCOF;
        Transform pTVar13;
        GameObject pGVar14;
        UI_CommonSort_Character this_03;
        UISprite pUVar15;
        UIButton pUVar16;
        string ppSVar19;
        StageStr GStack_158;

        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_ReleaseAll/Icon");
        UIUtilityClass.SetTextImageSprite(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Background/Info_Arrange/Enemy_Original/Boss");
        UIUtilityClass.SetTextImageSprite(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_UserCharList/Scroll View/Slot/New");
        UIUtilityClass.SetTextImageSprite(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_FriendCharList/Scroll View/Slot/New");
        UIUtilityClass.SetTextImageSprite(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Background/Info_Arrange/MyCharacter_Original/Leader");
        UIUtilityClass.SetTextImageSprite(pTVar4);
        pGVar5 = GameInfo.Instance;
        GStack_158 = pGVar5.CurrentStage;
        if ((GStack_158.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
        {
            this_00 = WaveManager.Instance;
            this_00.Init();
        }
        pUVar6 = UIManager.Instance;
        pUVar6.DeleteSubUI(UIManager.eSUB_UI.UI_TopInfo);
        pUVar6 = UIManager.Instance;
        this_01 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Mouse) as UI_Ready_Mouse;
        this_01.Init(this, false);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Button_Back");
        pUVar8 = pTVar4.GetComponent<UIButton>();
        EventDelegate.Set(pUVar8.onClick, ClickBack);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Dimmed");
        pUVar8 = pTVar4.GetComponent<UIButton>();
        EventDelegate.Set(pUVar8.onClick, ClickThis);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_ReleaseAll");
        pUVar8 = pTVar4.GetComponent<UIButton>();
        EventDelegate.Set(pUVar8.onClick, DoReleaseAll);
        pTVar4 = pUVar8.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar10 = pTVar4.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("common0020");
        pUVar10.text = pSVar12;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Auto");
        AEGAPEGBCOF = pTVar4.GetComponent<UIEventTrigger>();
        EventDelegate.Set(AEGAPEGBCOF.onClick, DoAutoArrange);
        pTVar4 = AEGAPEGBCOF.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar10 = pTVar4.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("lobby_0016");
        pUVar10.text = pSVar12;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Reset");
        bVar3 = pTVar4 != null;
        if (bVar3)
        {
            var pUVar8_et = pTVar4.GetComponent<UIEventTrigger>();
            EventDelegate.Set(pUVar8_et.onClick, DoRearrange);
            pTVar13 = pUVar8.transform;
            pTVar13 = pTVar13.Find("Label");
            pUVar10 = pTVar13.GetComponent<UILabel>();
            pTVar11 = TableManager.Instance;
            pSVar12 = pTVar11.GetDescription("battleready0053");
            pUVar10.text = pSVar12;
            pGVar14 = pTVar4.gameObject;
            pGVar14.SetActive(false);
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Tooltip");
        pGVar14 = pTVar4.gameObject;
        pTVar4 = pGVar14.transform;
        pTVar4 = pTVar4.Find("Label_description");
        pUVar10 = pTVar4.GetComponent<UILabel>();
        this.SetTooltip(AEGAPEGBCOF, null, pGVar14, pUVar10);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("StageFrame/Name/Stage");
        pUVar10 = pTVar4.GetComponent<UILabel>();
        pGVar5 = GameInfo.Instance;
        var GStack_158_ch = pGVar5.CurrentChapter;
        if ((GStack_158_ch.mType) == ChapterType.Equipment)
        {
            pGVar5 = GameInfo.Instance;
            GStack_158 = pGVar5.CurrentStage;
            if ((GStack_158.mTicket_type) != EGAME_GOODS_TYPE.HONOR_POINT)
            {
                pGVar5 = GameInfo.Instance;
                GStack_158 = pGVar5.CurrentStage;
                if ((GStack_158.mID) == (0x14be))
                {
                    pTVar11 = TableManager.Instance;
                    ppSVar19 = "selectstage_0989";
                }
                else
                {
                    pGVar5 = GameInfo.Instance;
                    GStack_158 = pGVar5.CurrentStage;
                    if ((GStack_158.mID) == (0x14c8))
                    {
                        pTVar11 = TableManager.Instance;
                        ppSVar19 = "selectstage_0990";
                    }
                    else
                    {
                        pTVar11 = TableManager.Instance;
                        ppSVar19 = "selectstage_0991";
                    }
                }
                GStack_158.mStage_NameStr = pTVar11.GetDescription(ppSVar19);
            }
            else
            {
                pGVar5 = GameInfo.Instance;
                GStack_158 = pGVar5.CurrentStage;
            }
        } else
        {
            pGVar5 = GameInfo.Instance;
            GStack_158 = pGVar5.CurrentStage;
        }
        pUVar10.text = GStack_158.mStage_NameStr;
        this.InitStartButton();
        this.InitCharTabs();
        this.InitLeader();
        this.InitCharList("List/Info_UserCharList/Scroll View/Grid");
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_FriendCharList/Scroll View/Grid");
        var pUVar8_grid = pTVar4.GetComponent<UI_UPGridReuse>();
        this.FFGEGLEJKLH = pUVar8_grid;
        pUVar8_grid.InitSlots<UI_Ready_Slot_Friend>(InitSlot_Friend);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Button_Sort@Old01");
        pGVar14 = pTVar4.gameObject;
        pGVar14.SetActive(false);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Button_Sort");
        pGVar14 = pTVar4.gameObject;
        this_03 = pGVar14.AddComponent<UI_CommonSort_Character>();
        this_03.Init(SetCharList, GameDefine.ECHARACTER_MATERIAL_TYPE.NONE, string.Empty);
        pGVar14 = this_03.gameObject;
        pGVar14.SetActive(true);
        this.InitStageLv();
        this.InitRank();
        this.InitGoalButton();
        this.InitStageInfo();
        this.InitFirstTurn();
        this.InitRoundTab();
        this.InitRange();
        this.InitBlocks();
        this.InitArrangedSlots();
        this.InitLeftInfo();
        this.InitRageButton();
        this.InitEnemies();
        this.InitCombatPower();
        this.SetCombatPower();
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Good_Info/Label-cost");
        pUVar10 = pTVar4.GetComponent<UILabel>();
        this.KCEEOHCFJBA = pUVar10;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Good_Info/Icon");
        if ((pTVar4) != (null))
        {
            pUVar15 = pTVar4.GetComponent<UISprite>();
            this.GEEGEJJPFEB = pUVar15;
            base.SetCurTicket();
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Black/Sprite");
            pUVar15 = pTVar4.GetComponent<UISprite>();
            this.ELOEDJOJBCH = pUVar15;
            this.DisableBlock();
            pTVar4 = this.LOOBBJGDEEF.Find("UI_Ready_Btn_Repeat");
            if ((pTVar4) != (null))
            {
                pUVar16 = pTVar4.GetComponent<UIButton>();
                this.InitRepeatBattle(pUVar16);
                pTVar4 = this.LOOBBJGDEEF.Find("UI_Ready_Btn_Auto_Battle");
                pUVar16 = pTVar4.GetComponent<UIButton>();
                this.InitAutoBattle(pUVar16);
                return;
            }
        }
    }

    public override void SetCharList(GameDefine.ESORT_ORDER LGEMNOIOBAB, GameDefine.ESORT_DIRECTION NJCBOPDJKFA)
    {
        bool bVar1;
        GameDefine.ESORT_ORDER HJPNBNKHEJO;
        GameDefine.ESORT_DIRECTION NJCBOPDJKFA_00;
        int NFCBLLCLGHM;
        UserInfo pUVar2;
        UI_UPGridReuse pUVar3;
        List<FriendRepresentativeObj> pLVar4;

        base.SetCharList(LGEMNOIOBAB, NJCBOPDJKFA);
        pUVar3 = this.FFGEGLEJKLH;
        bVar1 = pUVar3 != null;
        if (!bVar1 || AIEMIIJGOHN == null)
        {
            return;
        }
        pLVar4 = AIEMIIJGOHN;
        pUVar2 = UserInfo.Instance;
        HJPNBNKHEJO = pUVar2.LoadSortOrder(GameDefine.ECHARACTER_MATERIAL_TYPE.NONE);
        pUVar2 = UserInfo.Instance;
        NJCBOPDJKFA_00 = pUVar2.LoadSortDirection(GameDefine.ECHARACTER_MATERIAL_TYPE.NONE);
        pLVar4 = UIUtilityClass.GetSortedFriendRepObjs(pLVar4, HJPNBNKHEJO, NJCBOPDJKFA_00);
        pUVar3 = this.FFGEGLEJKLH;
        this.AIEMIIJGOHN = pLVar4;
        NFCBLLCLGHM = pLVar4.Count;
        pUVar3.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    public void ClickBack()
    {
        bool bVar2;
        UIManager pUVar3;
        UI_TopInfo this_00;
        GameInfo this_01;
        TableManager this_02;
        eGOODS[] MKIHBKGJBNC;
        ChapterStr GStack_a8;

        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Ready);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Mouse);
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        this_01 = GameInfo.Instance;
        GStack_a8 = this_01.CurrentChapter;
        if ((GStack_a8.mType) == ChapterType.Equipment)
        {
            this_02 = TableManager.Instance;
            bVar2 = this_02.IsBlockedFunctionControl("DungeonEquipHardHide");
            if (!(bVar2))
            {
                MKIHBKGJBNC = new eGOODS[2];
                MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.PVE;
                MKIHBKGJBNC[1] = UI_TopInfo.eGOODS.EQUIP_CHALLENGE;
                this_00.ShowOtherType(MKIHBKGJBNC);
                SoundHelper.Play("bg_adventure", 0.0f);
                return;
            }
        }
        MKIHBKGJBNC = new eGOODS[1];
        MKIHBKGJBNC[0] = UI_TopInfo.eGOODS.PVE;
        this_00.ShowOtherType(MKIHBKGJBNC);
        SoundHelper.Play("bg_adventure", 0.0f);
        return;
    }

    public void ClickThis()
    {
        bool bVar1;
        UPTutorialManager this_00;

        this_00 = UPTutorialManager.Instance;
        bVar1 = this_00.IsRunning;
        if (bVar1)
        {
            return;
        }
        this.ClearSeletedChar();
        return;
    }

    public void DoAutoArrange()
    {
        bool bVar1;
        int iVar2;
        ECHAR_ATTACK_RANGE_TYPE GVar3;
        UserInfo this_00;
        CharacterObj[] collection;
        List<CharacterObj> pLVar4;
        List<CharacterObj> this_01;
        List<CharacterObj> this_02;
        GameInfo pGVar5;
        TableManager pTVar6;
        TableManager pTVar7;
        int iVar8;
        int iVar9;
        int uVar10;
        CharacterObj GStack_510;
        CharacterObj GStack_450;
        CharacterTableStr GStack_390;
        CharacterTableStr auStack_2d8;
        CharacterObj GStack_218;
        StageStr GStack_158;

        this_00 = UserInfo.Instance;
        collection = this_00.GetCharObjs();
        pLVar4 = new(collection);
        pLVar4 = this.GetSortedCharObjs(pLVar4);
        this_01 = new();
        this_02 = this_01;
        bVar1 = IsLimitArrange();
        if (bVar1)
        {
            uVar10 = 1;
        LAB_01d4b1f0:
            pGVar5 = GameInfo.Instance;
            GStack_158 = pGVar5.CurrentStage;
            iVar8 = GStack_158.mUser_character;
            iVar2 = this_01.Count;
            if ((iVar2) < (iVar8))
            {
                iVar8 = 0;
                do
                {
                    iVar2 = pLVar4.Count;
                    if ((iVar2) <= (iVar8))
                    {
                        bVar1 = 4 < (uVar10);
                        uVar10 = (uVar10) + (1);
                        if (bVar1)
                        {
                            this.DoArrangeAll(this_01);
                            return;
                        }
                        goto LAB_01d4b1f0;
                    }
                    pTVar6 = TableManager.Instance;
                    var GStack_158_ch = pLVar4[iVar8];
                    auStack_2d8 = pTVar6.GetCharacterTable(GStack_158_ch.mID);
                    iVar9 = auStack_2d8.mAttackRangeTableID;
                    pTVar6 = TableManager.Instance;
                    GVar3 = pTVar6.GetAttackRangeType(iVar9);
                    if (GVar3 == (ECHAR_ATTACK_RANGE_TYPE) uVar10)
                    {
                        GStack_158_ch = pLVar4[iVar8];
                        GStack_218 = GStack_158_ch;
                        bVar1 = this.IsOverlap(GStack_218, this_01, false);
                        if (!(bVar1))
                        {
                            var auStack_2d8_ch = pLVar4[iVar8];
                            GStack_158_ch = auStack_2d8_ch;
                            this_01.Add(GStack_158_ch);
                            bVar1 = 4 < (uVar10);
                            uVar10 = (uVar10) + (1);
                            if (bVar1)
                            {
                                this.DoArrangeAll(this_01);
                                return;
                            }
                            goto LAB_01d4b1f0;
                        }
                    }
                    iVar8 = (iVar8) + (1);
                } while (true);
            }
            this.DoArrangeAll(this_01);
            return;
        }
        pGVar5 = GameInfo.Instance;
        GStack_158 = pGVar5.CurrentStage;
        if ((GStack_158.mCompulsoryAttackRange) == (0))
        {
            iVar8 = 0;
            while (true)
            {
                iVar2 = pLVar4.Count;
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                pGVar5 = GameInfo.Instance;
                GStack_158 = pGVar5.CurrentStage;
                iVar9 = GStack_158.mUser_character;
                iVar2 = this_01.Count;
                if ((iVar9) <= (iVar2))
                {
                    break;
                }
                pTVar6 = TableManager.Instance;
                pTVar7 = TableManager.Instance;
                var GStack_158_ch = pLVar4[iVar8];
                auStack_2d8 = pTVar7.GetCharacterTable(GStack_158_ch.mID);
                bVar1 = pTVar6.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_2d8.mCharacterGroupUID);
                if (!(bVar1))
                {
                    GStack_158_ch = pLVar4[iVar8];
                    GStack_510 = GStack_158_ch;
                    bVar1 = this.IsOverlap(GStack_510, this_01, false);
                    if (!(bVar1))
                    {
                        var auStack_2d8_ch = pLVar4[iVar8];
                        GStack_158_ch = auStack_2d8_ch;
                        this_01.Add(GStack_158_ch);
                    }
                }
                iVar8 = (iVar8) + (1);
            }
        }
        else
        {
            iVar8 = 0;
            while (true)
            {
                iVar2 = pLVar4.Count;
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                pGVar5 = GameInfo.Instance;
                GStack_158 = pGVar5.CurrentStage;
                iVar9 = GStack_158.mUser_character;
                iVar2 = this_01.Count;
                if ((iVar9) <= (iVar2))
                {
                    break;
                }
                pTVar6 = TableManager.Instance;
                pTVar7 = TableManager.Instance;
                var GStack_158_ch = pLVar4[iVar8];
                auStack_2d8 = pTVar7.GetCharacterTable(GStack_158_ch.mID);
                bVar1 = pTVar6.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_2d8.mCharacterGroupUID);
                if (!(bVar1))
                {
                    pTVar6 = TableManager.Instance;
                    var auStack_2d8_ch = pLVar4[iVar8];
                    GStack_390 = pTVar6.GetCharacterTable(auStack_2d8_ch.mID);
                    iVar9 = GStack_390.mAttackRangeTableID;
                    pTVar6 = TableManager.Instance;
                    GVar3 = pTVar6.GetAttackRangeType(iVar9);
                    pGVar5 = GameInfo.Instance;
                    GStack_158 = pGVar5.CurrentStage;
                    if (GVar3 == (ECHAR_ATTACK_RANGE_TYPE) (GStack_158.mCompulsoryAttackRange - 100))
                    {
                        GStack_158_ch = pLVar4[iVar8];
                        GStack_450 = GStack_158_ch;
                        bVar1 = this.IsOverlap(GStack_450, this_01, false);
                        if (!(bVar1))
                        {
                            auStack_2d8_ch = pLVar4[iVar8];
                            GStack_158_ch = auStack_2d8_ch;
                            this_01.Add(GStack_158_ch);
                        }
                    }
                }
                iVar8 = (iVar8) + (1);
            }
        }
        this.DoArrangeAll(this_01);
        return;
    }

    public bool IsLimitArrange()
    {
        GameInfo this_00;
        StageStr GStack_118;

        this_00 = GameInfo.Instance;
        GStack_118 = this_00.CurrentStage;
        return (GStack_118.mRangeCharacterRestriction) == (1);
    }

    public void DoRearrange()
    {
        List<CharacterObj> pLVar1;

        pLVar1 = this.GetArrangedChars();
        pLVar1 = this.GetSortedCharObjs(pLVar1);
        this.DoArrangeAll(pLVar1);
        return;
    }

    public void DoReleaseAll()
    {
        CharacterObj auStack_f0;

        this.ClearCharSlots();
        auStack_f0 = new();
        SetLeader(auStack_f0);
        this.CheckAttackRange();
        return;
    }

    public void DoArrangeAll(List<CharacterObj> PHMFKOIKBMB)
    {
        int CKNCLBKBLOG;
        bool bVar1;
        int iVar2;
        int iVar3;
        List<UI_Ready_Arrangement_Slot_MyCharacter> NPCKEONNFMM;
        List<UI_Ready_Arrangement_Slot_Enemy> this_00;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar4;
        List<Vector2> this_01;
        UI_Ready_Arrangement_Slot_Enemy this_02;
        UI_Ready_Arrangement_Slot_Enemy item;
        List<CharacterObj> this_03;
        TableManager pTVar6;
        CharacterObj pGVar7;
        int iVar8;
        int index;
        int index_00;
        int iVar11;
        UI_Ready_Arrangement_Slot_MyCharacter this_04;
        Vector2 lhs;
        Vector2 rhs;
        Vector2 VVar16;
        Vector2 VVar17;
        int iStack_5d4;
        int iStack_5c8;
        CharacterObj auStack_5c0;
        CharacterObj GStack_500;
        CharacterObj GStack_440;
        CharacterObj auStack_380;
        CharacterObj auStack_2c0;
        CharacterObj auStack_200;
        CharacterObj auStack_140;
        List<UI_Ready_Arrangement_Slot_Enemy> pMStack_5f8 = new();

        auStack_200 = new();
        iVar2 = PHMFKOIKBMB.Count;
        if ((iVar2) != (0))
        {
            this.DoReleaseAll();
            iVar8 = 0;
            while (true)
            {
                iVar2 = PHMFKOIKBMB.Count;
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                pTVar6 = TableManager.Instance;
                auStack_140 = PHMFKOIKBMB[iVar8];
                var auStack_2c0_cht = pTVar6.GetCharacterTable(auStack_140.mID);
                if ((auStack_2c0_cht.mCharacterStatType) == ECHARACTER_STAT_TYPE.ATTACK)
                {
                    auStack_2c0 = PHMFKOIKBMB[iVar8];
                    auStack_200 = auStack_2c0;
                    PHMFKOIKBMB.RemoveAt(iVar8);
                    auStack_380 = auStack_200;
                    auStack_140 = auStack_380;
                    PHMFKOIKBMB.Insert(0, auStack_140);
                    break;
                }
                iVar8 = (iVar8) + (1);
            }
            NPCKEONNFMM = this.GetClearedSlot();
            this_00 = this.GetEnemySlots();
            iStack_5d4 = 0;
            while (true)
            {
                iVar2 = PHMFKOIKBMB.Count;
                if ((iVar2) <= (iStack_5d4))
                {
                    break;
                }
                iVar2 = NPCKEONNFMM.Count;
                if ((iVar2) == (0))
                {
                    NPCKEONNFMM = this.GetEmptySlots();
                }
                iVar8 = 0;
                this_04 = null;
                iStack_5c8 = 0;
                while (true)
                {
                    iVar2 = NPCKEONNFMM.Count;
                    if ((iVar2) <= (iVar8))
                    {
                        break;
                    }
                    auStack_140 = PHMFKOIKBMB[iStack_5d4];
                    iVar2 = auStack_140.mID;
                    pUVar4 = NPCKEONNFMM[iVar8];
                    VVar16 = pUVar4.V2Position;
                    VVar17 = VVar16;
                    this_01 = this.GetAttackRanges(iVar2, VVar17, GameDefine.EDIRECTION.DIRECTION_UP);
                    var pMVar5 = new List<UI_Ready_Arrangement_Slot_Enemy>();
                    index = 0;
                    iVar11 = 0;
                    while (true)
                    {
                        iVar2 = this_01.Count;
                        if ((iVar2) <= (index))
                        {
                            break;
                        }
                        index_00 = 0;
                        while (true)
                        {
                            iVar2 = this_00.Count;
                            if ((iVar2) <= (index_00))
                            {
                                break;
                            }
                            this_02 = this_00[index_00];
                            lhs = this_02.V2Position;
                            rhs = this_01[index];
                            bVar1 = lhs == rhs;
                            if (bVar1)
                            {
                                iVar11 = (iVar11) + (1);
                                item = this_00[index_00];
                                pMVar5.Add(item);
                            }
                            index_00 = (index_00) + (1);
                        }
                        index = (index) + (1);
                    }
                    if (((iStack_5c8) == (0)) || ((iStack_5c8) < (iVar11)))
                    {
                        pMStack_5f8 = pMVar5;
                        this_04 = NPCKEONNFMM[iVar8];
                        iStack_5c8 = iVar11;
                    }
                    else if (iStack_5c8 == iVar11)
                    {
                        pUVar4 = NPCKEONNFMM[iVar8];
                        iVar2 = pUVar4.mAttackedValue;
                        iVar3 = this_04.mAttackedValue;
                        if ((iVar2) < (iVar3))
                        {
                            pMStack_5f8 = pMVar5;
                            this_04 = NPCKEONNFMM[iVar8];
                            iStack_5c8 = iVar11;
                        }
                    }
                    iVar8 = (iVar8) + (1);
                }
                auStack_140 = PHMFKOIKBMB[iStack_5d4];
                VVar17 = this_04.V2Position;
                GStack_440 = auStack_140;
                VVar16 = VVar17;
                this.ArrangeCharacter(GStack_440, VVar16, false);
                bVar1 = NPCKEONNFMM.Remove(this_04);
                RemoveBetweenSlots(NPCKEONNFMM, this_04, pMStack_5f8);
                iStack_5d4 = (iStack_5d4) + (1);
            }
            this_03 = new();
            iVar8 = 0;
            while (true)
            {
                iVar2 = PHMFKOIKBMB.Count;
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                pTVar6 = TableManager.Instance;
                auStack_140 = PHMFKOIKBMB[iVar8];
                var auStack_2c0_cht = pTVar6.GetCharacterTable(auStack_140.mID);
                CKNCLBKBLOG = auStack_2c0_cht.mLeaderSkillTableID;
                if ((auStack_2c0_cht.mLeaderSkillTableID) != (0))
                {
                    pTVar6 = TableManager.Instance;
                    var auStack_140_sk = pTVar6.GetSkillTable(CKNCLBKBLOG);
                    if (((auStack_140_sk.mIsLeaderSkill) != false) && auStack_140_sk.mLeaderSkillActiveChapterTypeEnum < ESKILL_CHATER_TYPE.PVP)
                    {
                        auStack_2c0 = PHMFKOIKBMB[iVar8];
                        auStack_140 = auStack_2c0;
                        this_03.Add(auStack_140);
                    }
                }
                iVar8 = (iVar8) + (1);
            }
            iVar2 = this_03.Count;
            if ((iVar2) == (0))
            {
                auStack_2c0 = PHMFKOIKBMB[0];
                GStack_500 = auStack_2c0;
                pGVar7 = GStack_500;
            }
            else
            {
                auStack_2c0 = this.GetCharObj_Leader(this_03);
                auStack_5c0 = auStack_2c0;
                pGVar7 = auStack_5c0;
            }
            auStack_140 = pGVar7;
            SetLeader(auStack_140);
            this.ClearSeletedChar();
            SoundHelper.Play("se_ui_dungeon 01_standby_02", 0.0f);
        }
        return;
    }

    public void RemoveBetweenSlots(List<UI_Ready_Arrangement_Slot_MyCharacter> NPCKEONNFMM, UI_Ready_Arrangement_Slot_MyCharacter KGJHCLOONOM, List<UI_Ready_Arrangement_Slot_Enemy> CNANLAENMJJ)
    {
        bool bVar1;
        int iVar2;
        TableManager pTVar3;
        UI_Ready_Arrangement_Slot_Enemy this_00;
        UI_Ready_Arrangement_Slot_MyCharacter this_01;
        int index;
        int index_00;
        Vector2 uVar5;
        Vector2 fVar4;
        Vector2 VVar8;
        Vector2 VVar9;
        Vector2 rhs;
        CharacterAttackRangeTableStr GStack_240;
        CharacterTableStr GStack_210;
        CharacterObj GStack_158;
        Vector2 VStack_98;

        pTVar3 = TableManager.Instance;
        GStack_158 = KGJHCLOONOM.mCharObj;
        GStack_210 = pTVar3.GetCharacterTable(GStack_158.mID);
        pTVar3 = TableManager.Instance;
        GStack_240 = pTVar3.GetAttackRangeTable(GStack_210.mAttackRangeTableID);
        if ((GStack_240.mAttackRangeTypeEnum) != ECHAR_ATTACK_RANGE_TYPE.KNIGHT)
        {
            index = 0;
            while (true)
            {
                iVar2 = CNANLAENMJJ.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                this_00 = CNANLAENMJJ[index];
                VVar9 = this_00.V2Position;
                VVar8 = KGJHCLOONOM.V2Position;
                VStack_98 = VVar9 - VVar8;
                uVar5 = Inlined.FUN_031e8cc4(VStack_98);
                index_00 = 0;
                while (true)
                {
                    iVar2 = NPCKEONNFMM.Count;
                    if ((iVar2) <= (index_00))
                    {
                        break;
                    }
                    this_01 = NPCKEONNFMM[index_00];
                    VVar8 = this_01.V2Position;
                    VVar9 = KGJHCLOONOM.V2Position;
                    VStack_98 = VVar8 - VVar9;
                    fVar4 = Inlined.FUN_031e8cc4(VStack_98);
                    VVar8 = uVar5;
                    rhs = fVar4;
                    bVar1 = VVar8 == rhs;
                    if (bVar1)
                    {
                        NPCKEONNFMM.RemoveAt(index_00);
                        index_00 = (index_00) + (-(1));
                    }
                    index_00 = (index_00) + (1);
                }
                index = (index) + (1);
            }
        }
        return;
    }

    public void InitBlocks()
    {
        int iVar1;
        string n;
        Transform pTVar2;
        GameObject pGVar3;
        int uVar6;
        long lVar7;
        int uVar8;
        GameObject[,] pGVar9;
        int iStack_68;
        int uStack_64;

        uVar6 = 0;
        do
        {
            iVar1 = this.JGDKIPGJKKE.GetLength(0);
            if ((iVar1) <= (uVar6))
            {
                return;
            }
            uVar8 = 0;
            while (true)
            {
                iVar1 = this.JGDKIPGJKKE.GetLength(1);
                if ((iVar1) <= (uVar8))
                {
                    break;
                }
                uStack_64 = uVar8;
                iVar1 = this.JGDKIPGJKKE.GetLength(0);
                iStack_68 = (uVar6) + ((iVar1) * (uVar8));
                n = UtilityClass.StrFormat("Background/Info_Arrange/Slots/Slots{0}/Slot_{1}/Disable", uStack_64.ToString(), iStack_68.ToString());
                pGVar9 = this.JGDKIPGJKKE;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find(n);
                pGVar3 = pTVar2.gameObject;
                lVar7 = uVar8;
                uVar8 = (uVar8) + (1);
                pGVar9[uVar6, lVar7] = pGVar3;
            }
            uVar6 = (uVar6) + (1);
        } while (true);
    }

    public void InitArrangedSlots()
    {
        bool bVar1;
        int iVar2;
        TableManager pTVar3;
        GameInfo this_00;
        Transform pTVar4;
        GameObject original;
        GameObject this_01;
        Transform pTVar5;
        GameObject BGPFPBHEKJL;
        UserInfo this_05;
        List<ArrangedChar> this_06;
        TableManager this_07;
        int index;

        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar9;
        GameObject[,] pGVar10;
        long lVar11;
        int uVar12;
        int uVar13;
        StageUserPlacementTableStr GVar14;
        Vector3 VVar15;
        CharacterObj GStack_420;
        CharacterObj auStack_360;
        ArrangedChar auStack_2a0;
        ArrangedChar auStack_198;

        pTVar3 = TableManager.Instance;
        this_00 = GameInfo.Instance;
        var auStack_198_stg = this_00.CurrentStage;
        GVar14 = pTVar3.GetStageUserPlacementTable(auStack_198_stg.mUserPlacementTableID);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Background/Info_Arrange/MyCharacter_Original");
        original = pTVar4.gameObject;
        UtilityClass.SetActiveSafe(original, false);
        uVar13 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar13))
            {
                this_05 = UserInfo.Instance;
                this_06 = this_05.LoadArrangedChars(false);
                index = 0;
                do
                {
                    iVar2 = this_06.Count;
                    if ((iVar2) <= (index))
                    {
                        return;
                    }
                    auStack_198 = this_06[index];
                    if ((auStack_198.mIsFriend) == (false))
                    {
                        auStack_198 = this_06[index];
                        if ((auStack_198.mCharObj.mID) != (0))
                        {
                            pTVar3 = TableManager.Instance;
                            this_07 = TableManager.Instance;
                            auStack_198 = this_06[index];
                            var auStack_2a0_t = this_07.GetCharacterTable(auStack_198.mCharObj.mID);
                            bVar1 = pTVar3.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_2a0_t.mCharacterGroupUID);
                            if (!(bVar1))
                            {
                                pUVar8 = this.MHDLOBAJGLM;
                                auStack_198 = this_06[index];
                                iVar2 = auStack_198.mX;
                                lVar11 = auStack_198.mX;
                                auStack_2a0 = this_06[index];
                                pUVar9 = pUVar8[lVar11, auStack_2a0.mY];
                                bVar1 = pUVar9 != null;
                                if (bVar1)
                                {
                                    auStack_198 = this_06[index];
                                    auStack_360 = auStack_198.mCharObj;
                                    GStack_420 = auStack_360;
                                    pUVar9.SetCharacter(GStack_420);
                                    auStack_2a0 = this_06[index];
                                    pUVar9.SetLeader((auStack_2a0.mIsLeader) != (false));
                                }
                            }
                        }
                    }
                    index = (index) + (1);
                } while (true);
            }
            uVar12 = 0;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar12))
                {
                    break;
                }
                UPVector2 auStack_198_uv = new(uVar13, uVar12);
                bVar1 = GVar14.mLocationInfoDictionary.ContainsKey(auStack_198_uv);
                if (bVar1)
                {
                    this_01 = GameObject.Instantiate<GameObject>(original);
                    pUVar9 = this_01.AddComponent<UI_Ready_Arrangement_Slot_MyCharacter>();
                    pTVar4 = pUVar9.transform;
                    pGVar10 = this.GJGLNHFEMCC;
                    pTVar5 = pGVar10[uVar13, uVar12].transform;
                    pTVar5 = pTVar5.parent;
                    pTVar4.parent = pTVar5;
                    pTVar4 = pUVar9.transform;
                    VVar15 = Vector3.zero;
                    pTVar4.localPosition = VVar15;
                    pTVar4 = pUVar9.transform;
                    VVar15 = Vector3.one;
                    pTVar4.localScale = VVar15;
                    var auStack_198_v = new Vector2(uVar13, uVar12);
                    pUVar9.Init(this, auStack_198_v, ClickArrangedSlot, TurnOnRange, TurnOffRange, string.Empty);
                    BGPFPBHEKJL = pUVar9.gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    pUVar8 = this.MHDLOBAJGLM;
                    pUVar8[uVar13, uVar12] = pUVar9;
                }
                uVar12 = (uVar12) + (1);
            }
            uVar13 = (uVar13) + (1);
        } while (true);
    }

    public void ClickArrangedSlot(UI_Ready_Arrangement_Slot_MyCharacter.eSTATE DJGCFHHJPLL, CharacterObj EANLOPNHBIE, Vector2 POPOPJDMDDO)
    {
        bool bVar2;
        int iVar3;
        GameInfo this_01;
        IEnumerator routine;
        Coroutine pCVar4;
        TableManager pTVar5;
        UIManager pUVar7;
        UI_Ready_Overlap this_02;
        bool uVar10;
        UPTutorialManager this_03;
        UI_Ready_Arrangement_Slot_MyCharacter this_04;
        List<CharacterObj> pLVar12;
        CharacterObj pGVar13;
        int uVar16;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar18;
        int uVar20;
        long lVar21;
        CharacterObj GStack_990;
        CharacterObj GStack_8d0;
        CharacterTableStr GStack_810;
        CharacterObj GStack_758;
        CharacterObj GStack_698;
        CharacterObj GStack_5d8;
        CharacterObj GStack_518;
        CharacterObj GStack_458;
        CharacterObj GStack_398;
        CharacterObj GStack_2d8;
        CharacterObj GStack_218;

        switch (DJGCFHHJPLL)
        {
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL:
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX:
                this_01 = GameInfo.Instance;
                var GStack_158 = this_01.CurrentStage;
                if ((GStack_158.mCompulsoryAttackRange) != (0))
                {
                    var GStack_158_1 = this.FNFGNLGLPEC;
                    pLVar12 = this.GetArrangedChars();
                    GStack_218 = GStack_158_1;
                    pGVar13 = GStack_218;
                    bVar2 = this.IsOverlap(pGVar13, pLVar12, false);
                    if (bVar2)
                    {
                        this.ShowOverlapPopup_1(UI_Ready_Overlap.eMessageType.OVERLAP_CHAR);
                        if ((this.OKANNJAGFLH) != (null))
                        {
                            this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                            return;
                        }
                        return;
                    }
                }
                bVar2 = this.IsLimitArrange();
                if (bVar2)
                {
                    var GStack_158_1 = this.FNFGNLGLPEC;
                    pLVar12 = this.GetArrangedChars();
                    GStack_2d8 = GStack_158_1;
                    bVar2 = this.IsOverlap(GStack_2d8, pLVar12, false);
                    if (bVar2)
                    {
                        base.ShowOverlapPopup();
                        if ((this.OKANNJAGFLH) != (null))
                        {
                            this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                            return;
                        }
                        return;
                    }
                }
                var GStack_158_2 = this.FNFGNLGLPEC;
                pLVar12 = this.GetArrangedChars();
                GStack_398 = GStack_158_2;
                bVar2 = this.IsOverlap(GStack_398, pLVar12, false);
                if (bVar2)
                {
                    if ((this.OKANNJAGFLH) != (null))
                    {
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    return;
                }
                this.FNFGNLGLPEC = EANLOPNHBIE;
                pGVar13 = this.FNFGNLGLPEC;
                GStack_158 = new();
                uVar10 = pGVar13.Equals(new CharacterObj());
                if (!uVar10)
                {
                    GStack_458 = EANLOPNHBIE;
                    this.SetArrangementState(GStack_458, false);
                    routine = this.StartTurnOnRange(EANLOPNHBIE.mID, POPOPJDMDDO, GameDefine.EDIRECTION.DIRECTION_UP);
                    pCVar4 = this.StartCoroutine(routine);
                    this.CELHOLKNMOJ = pCVar4;
                    this.HAJCHLCHPKB.SetEffect(true);
                    if ((this.OKANNJAGFLH) != (null))
                    {
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    return;
                }
                break;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.PLACE:
                bVar2 = this.IsLimitArrange();
                if (bVar2)
                {
                    GStack_518 = this.FNFGNLGLPEC;
                    pLVar12 = this.GetArrangedChars();
                    pGVar13 = GStack_518;
                    bVar2 = this.IsOverlap(pGVar13, pLVar12, false);
                    if (bVar2)
                    {
                        base.ShowOverlapPopup();
                        if ((this.OKANNJAGFLH) != (null))
                        {
                            this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                            return;
                        }
                        return;
                    }
                }
                bVar2 = this.IsLimitArrange();
                if (bVar2)
                {
                    var GStack_158_3 = this.FNFGNLGLPEC;
                    pLVar12 = this.GetArrangedChars();
                    GStack_5d8 = GStack_158_3;
                    bVar2 = base.IsOverlapDirection(GStack_5d8, pLVar12);
                    if (bVar2)
                    {
                        pUVar7 = UIManager.Instance;
                        this_02 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Overlap) as UI_Ready_Overlap;
                        this_02.Init(UI_Ready_Overlap.eMessageType.OVERLAP_DIRECTION, string.Empty);
                        if ((this.OKANNJAGFLH) != (null))
                        {
                            this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                            return;
                        }
                        return;
                    }
                }
                GStack_698 = this.FNFGNLGLPEC;
                pGVar13 = GStack_698;
                this.ArrangeCharacter(pGVar13, POPOPJDMDDO, true);
                this.ClearSeletedChar();
                SoundHelper.Play("se_ui_dungeon 02_install", 0.0f);
                if ((this.OKANNJAGFLH) != (null))
                {
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
                return;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE:
                bVar2 = this.IsLimitArrange();
                if (bVar2)
                {
                    GStack_758 = this.FNFGNLGLPEC;
                    pLVar12 = this.GetArrangedChars();
                    pGVar13 = GStack_758;
                    bVar2 = this.IsOverlap(pGVar13, pLVar12, false);
                    if (bVar2)
                    {
                        pTVar5 = TableManager.Instance;
                        pUVar18 = this.MHDLOBAJGLM;
                        uVar20 = (int)POPOPJDMDDO.x;
                        uVar16 = (int)POPOPJDMDDO.y;
                        lVar21 = pUVar18.GetLength(1);
                        var GStack_158_4 = pUVar18[uVar20, uVar16].mCharObj;
                        var auStack_bd0 = pTVar5.GetCharacterTable(GStack_158_4.mID);
                        pTVar5 = TableManager.Instance;
                        uVar16 = this.FNFGNLGLPEC.mID;
                        GStack_810 = pTVar5.GetCharacterTable(uVar16);
                        if ((auStack_bd0.mCharacterGroupUID) != (GStack_810.mCharacterGroupUID))
                        {
                            base.ShowOverlapPopup();
                            if ((this.OKANNJAGFLH) != (null))
                            {
                                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                                return;
                            }
                            return;
                        }
                    }
                }
                bVar2 = this.IsLimitArrange();
                if (bVar2)
                {
                    pTVar5 = TableManager.Instance;
                    pUVar18 = this.MHDLOBAJGLM;
                    uVar20 = (int)POPOPJDMDDO.x;
                    uVar16 = (int)POPOPJDMDDO.y;
                    lVar21 = pUVar18.GetLength(1);
                    var GStack_158_4 = pUVar18[uVar20, uVar16].mCharObj;
                    var auStack_bd0 = pTVar5.GetCharacterTable(GStack_158_4.mID);
                    pTVar5 = TableManager.Instance;
                    GStack_810 = pTVar5.GetCharacterTable(this.FNFGNLGLPEC.mID);
                    if ((auStack_bd0.mAttackRangeTableID) != (GStack_810.mAttackRangeTableID))
                    {
                        var GStack_158_6 = this.FNFGNLGLPEC;
                        pLVar12 = this.GetArrangedChars();
                        GStack_8d0 = GStack_158_6;
                        bVar2 = base.IsOverlapDirection(GStack_8d0, pLVar12);
                        if (bVar2)
                        {
                            pUVar7 = UIManager.Instance;
                            this_02 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Overlap) as UI_Ready_Overlap;
                            this_02.Init(UI_Ready_Overlap.eMessageType.OVERLAP_DIRECTION, string.Empty);
                            if ((this.OKANNJAGFLH) != (null))
                            {
                                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                                return;
                            }
                            return;
                        }
                    }
                }
                GStack_990 = this.FNFGNLGLPEC;
                pGVar13 = GStack_990;
                this.ArrangeCharacter(pGVar13, POPOPJDMDDO, true);
                this.ClearSeletedChar();
                SoundHelper.Play("se_ui_dungeon 02_install", 0.0f);
                if ((this.OKANNJAGFLH) != (null))
                {
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
                return;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.SELECTED:
                this_03 = UPTutorialManager.Instance;
                bVar2 = this_03.IsRunning;
                if (bVar2)
                {
                    if ((this.OKANNJAGFLH) != (null))
                    {
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    return;
                }
                var auStack_a50 = EANLOPNHBIE;
                var GStack_158_5 = auStack_a50;
                this_04 = this.GetArrangedSlot(GStack_158_5);
                this_04.SetCharacter(new());
                this.ClearSeletedChar();
                pLVar12 = this.GetArrangedChars();
                iVar3 = pLVar12.Count;
                if ((0) < (iVar3))
                {
                    var GStack_158_6 = this.mLeader0;
                    var auStack_bd0 = GStack_158_6;
                    uVar10 = EANLOPNHBIE.Equals(auStack_bd0);
                    if (!uVar10)
                    {
                        if ((this.OKANNJAGFLH) != (null))
                        {
                            this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                            return;
                        }
                        return;
                    }
                    pLVar12 = this.GetArrangedChars();
                    pLVar12 = this.GetSortedCharObjs(pLVar12);
                    auStack_bd0 = pLVar12[0];
                    var auStack_c90 = auStack_bd0;
                    this.SetLeader(auStack_c90);
                    if ((this.OKANNJAGFLH) != (null))
                    {
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    return;
                }
                this.SetLeader(new());
                if ((this.OKANNJAGFLH) != (null))
                {
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
                return;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.WAIT_LEADER:
                uVar10 = EANLOPNHBIE.Equals(new CharacterObj());
                if (!uVar10)
                {
                    var auStack_d50 = EANLOPNHBIE;
                    this.SetLeader(auStack_d50);
                    if ((this.OKANNJAGFLH) != (null))
                    {
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    return;
                }
                break;
            default:
                if ((this.OKANNJAGFLH) != (null))
                {
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
                return;
        }
        this.ClearSeletedChar();
        if ((this.OKANNJAGFLH) != (null))
        {
            this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
            return;
        }
        return;
    }

    public void InitCharTabs()
    {
        Transform pTVar1;
        TableManager pTVar4;
        string pSVar5;
        UILabel pUVar6;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Button_tab-myteam");
        var pOVar2 = pTVar1.GetComponent<UIToggle>();
        EventDelegate.Add(pOVar2.onChange, () =>
        {
            bool bVar1;
            bVar1 = pOVar2.value;
            if (bVar1)
            {
                this.ClearSeletedChar();
                return;
            }
            return;
        });
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battleready0005");
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Button_tab-myteam/Sprite-toggle/Label");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pUVar6.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Button_tab-myteam/Background/Label");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pUVar6.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Button_tab-Friend");
        pOVar2 = pTVar1.GetComponent<UIToggle>();
        EventDelegate.Add(pOVar2.onChange, () =>
        {
            bool bVar1;
            TableManager pTVar2;
            CommonMessageBox this_00;
            string NIALLLEJJJA;

            bVar1 = pOVar2.value;
            if (!(bVar1))
            {
                return;
            }
            pTVar2 = TableManager.Instance;
            bVar1 = pTVar2.IsBlockedFunctionControl("ui_ready_friend");
            this.ClearSeletedChar();
            if (bVar1)
            {
                this_00 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
                this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                return;
            }
            this.SetFriendList();
            return;
        });
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battleready0006");
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Button_tab-Friend/Sprite-toggle/Label");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pUVar6.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Button_tab-Friend/Background/Label");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pUVar6.text = pSVar5;
        return;
    }

    public void SetFriendList()
    {
        Transform pTVar1;
        UILabel this_01;
        TableManager this_02;
        string LNENGBAHBKI;
        NetworkManager this_03;

        if ((this.AIEMIIJGOHN) != (null))
        {
            return;
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Info_FriendCharList/Scroll View/Label_None");
        this_01 = pTVar1.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("battleready0044");
        this_01.text = LNENGBAHBKI;
        this_03 = NetworkManager.Instance;
        var lbNone = this_01;
        this_03.SendPacket<HttpData_FriendRepresentativeList>(new(), (GDCDAPAAKAG) =>
        {
            bool bVar2;
            int iVar3;
            GameDefine.ESORT_ORDER HJPNBNKHEJO;
            GameDefine.ESORT_DIRECTION NJCBOPDJKFA;
            List<FriendRepresentativeObj> pLVar4;
            List<object> this_00;
            Dictionary<string, object> GNBGAECDLEP;
            UserInfo pUVar5;
            GameObject BGPFPBHEKJL;
            UI_UPGridReuse this_01;
            int index;
            FriendRepresentativeObj GStack_290;
            FriendRepresentativeObj GStack_178;

            pLVar4 = new();
            this.AIEMIIJGOHN = pLVar4;
            bVar2 = GDCDAPAAKAG.ContainsKey("friend_representative_list");
            if (bVar2)
            {
                this_00 = GDCDAPAAKAG["friend_representative_list"] as List<object>;
                index = 0;
                while (true)
                {
                    iVar3 = this_00.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    pLVar4 = this.AIEMIIJGOHN;
                    GNBGAECDLEP = this_00[index] as Dictionary<string, object>;
                    GStack_290 = ServerObjectParser.ParseFriendRepresentativeList(GNBGAECDLEP);
                    GStack_178 = GStack_290;
                    pLVar4.Add(GStack_178);
                    index = (index) + (1);
                }
            }
            pLVar4 = this.AIEMIIJGOHN;
            pUVar5 = UserInfo.Instance;
            HJPNBNKHEJO = pUVar5.LoadSortOrder(GameDefine.ECHARACTER_MATERIAL_TYPE.NONE);
            pUVar5 = UserInfo.Instance;
            NJCBOPDJKFA = pUVar5.LoadSortDirection(GameDefine.ECHARACTER_MATERIAL_TYPE.NONE);
            pLVar4 = UIUtilityClass.GetSortedFriendRepObjs(pLVar4, HJPNBNKHEJO, NJCBOPDJKFA);
            this.AIEMIIJGOHN = pLVar4;
            this_01 = this.FFGEGLEJKLH;
            iVar3 = this.AIEMIIJGOHN.Count;
            this_01.UpdateSlotDatas(iVar3);
            BGPFPBHEKJL = lbNone.gameObject;
            pLVar4 = this.AIEMIIJGOHN;
            if ((pLVar4) != (null))
            {
                iVar3 = pLVar4.Count;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar3) == (0));
                return;
            }
        }, true);
        return;
    }

    public void InitCombatPower()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        GameObject[] pGVar8;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Difficult Level");
        pGVar2 = pTVar1.gameObject;
        pGVar8 = this.HAOJPENAFEE;
        this.LIIBKNKDPID = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Difficult Level/VERY EASY");
        pGVar2 = pTVar1.gameObject;
        pGVar8[0] = pGVar2;
        pGVar8 = this.HAOJPENAFEE;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Difficult Level/EASY");
        pGVar2 = pTVar1.gameObject;
        pGVar8[1] = pGVar2;
        pGVar8 = this.HAOJPENAFEE;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Difficult Level/NORMAL");
        pGVar2 = pTVar1.gameObject;
        pGVar8[2] = pGVar2;
        pGVar8 = this.HAOJPENAFEE;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Difficult Level/HARD");
        pGVar2 = pTVar1.gameObject;
        pGVar8[3] = pGVar2;
        pGVar8 = this.HAOJPENAFEE;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Difficult Level/VERY HARD");
        pGVar2 = pTVar1.gameObject;
        pGVar8[4] = pGVar2;
        pGVar8 = this.HAOJPENAFEE;
        pUVar5 = pGVar8[0].GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("difficulty_txt_01");
        pUVar5.text = pSVar7;
        pGVar8 = this.HAOJPENAFEE;
        pUVar5 = pGVar8[1].GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("difficulty_txt_02");
        if ((pUVar5) != (null))
        {
            pUVar5.text = pSVar7;
            pGVar8 = this.HAOJPENAFEE;
            pUVar5 = pGVar8[2].GetComponent<UILabel>();
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("difficulty_txt_03");
            pUVar5.text = pSVar7;
            pGVar8 = this.HAOJPENAFEE;
            if ((pGVar8[3]) != (null))
            {
                pUVar5 = pGVar8[3].GetComponent<UILabel>();
                pTVar6 = TableManager.Instance;
                pSVar7 = pTVar6.GetDescription("difficulty_txt_04");
                pUVar5.text = pSVar7;
                pGVar8 = this.HAOJPENAFEE;
                if ((4) < (pGVar8.Length))
                {
                    pUVar5 = pGVar8[4].GetComponent<UILabel>();
                    pTVar6 = TableManager.Instance;
                    if ((pTVar6) != (null))
                    {
                        pSVar7 = pTVar6.GetDescription("difficulty_txt_05");
                        if ((pUVar5) != (null))
                        {
                            pUVar5.text = pSVar7;
                            return;
                        }
                    }
                }
            }
        }
    }

    public void InitEnemies()
    {
        int iVar1;
        Transform pTVar2;
        GameObject original;
        GameObject this_00;
        UI_Ready_Arrangement_Slot_Enemy this_01;
        Transform pTVar4;
        GameObject BGPFPBHEKJL;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar5;
        GameObject[,] pGVar6;
        int uVar8;
        int uVar9;
        Vector3 VVar10;
        Vector2 VStack_88;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info_Arrange/Enemy_Original");
        original = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(original, false);
        uVar8 = 0;
        do
        {
            iVar1 = this.JMNKMOMEJIJ.GetLength(0);
            if ((iVar1) <= (uVar8))
            {
                this.SetRound(0);
                return;
            }
            uVar9 = 0;
            while (true)
            {
                iVar1 = this.JMNKMOMEJIJ.GetLength(1);
                if ((iVar1) <= (uVar9))
                {
                    break;
                }
                this_00 = GameObject.Instantiate<GameObject>(original);
                this_01 = this_00.AddComponent<UI_Ready_Arrangement_Slot_Enemy>();
                VStack_88 = new(uVar8, uVar9);
                this_01.Init(VStack_88);
                pTVar2 = this_01.transform;
                pGVar6 = this.GJGLNHFEMCC;
                pTVar4 = pGVar6[uVar8, uVar9].transform;
                pTVar4 = pTVar4.parent;
                pTVar2.parent = pTVar4;
                pTVar2 = this_01.transform;
                VVar10 = Vector3.zero;
                pTVar2.localPosition = VVar10;
                pTVar2 = this_01.transform;
                VVar10 = Vector3.one;
                pTVar2.localScale = VVar10;
                pUVar5 = this.JMNKMOMEJIJ;
                pUVar5[uVar8, uVar9] = this_01;
                BGPFPBHEKJL = this_01.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                uVar9 = (uVar9) + (1);
            }
            uVar8 = (uVar8) + (1);
        } while (true);
    }

    public void SetRound(int JALOEOJMAMF)
    {
        List<Vector2> this_00;
        float fVar1;
        int iVar2;
        TableManager pTVar3;
        GameInfo pGVar4;
        WaveManager this_01;
        bool uVar6;
        string LNENGBAHBKI;
        List<CharacterPlacementTableStr> this_03;
        uint uVar7;
        UILabel this_04;
        GameObject[,] pGVar8;
        GameObject pGVar9;
        uint uVar10;
        int iVar11;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar12;
        UI_Ready_Arrangement_Slot_Enemy this_05;
        long lVar13;
        PlacementTableStr GVar15;
        Vector2 VVar16;
        Vector2 VVar17;
        CharacterPlacementTableStr GStack_810;
        CharacterPlacementTableStr GStack_698;
        CharacterPlacementTableStr GStack_520;
        StageStr GStack_230;
        Vector2 VStack_80;
        int iStack_74;

        iStack_74 = 0;
        this.PNEMAOGMCHC = JALOEOJMAMF;
        pTVar3 = TableManager.Instance;
        pGVar4 = GameInfo.Instance;
        var auStack_3a8 = pGVar4.CurrentStage;
        GStack_230 = auStack_3a8;
        GVar15 = pTVar3.GetPlacementTable(GStack_230, JALOEOJMAMF);
        this_03 = GVar15.mCharacterPlacementList;
        if ((this_03) != (null))
        {
            uVar7 = 0;
            while (true)
            {
                iVar2 = this.JMNKMOMEJIJ.GetLength(0);
                if ((iVar2) <= (uVar7))
                {
                    break;
                }
                uVar10 = 0;
                while (true)
                {
                    iVar2 = this.JMNKMOMEJIJ.GetLength(1);
                    if ((iVar2) <= (uVar10))
                    {
                        break;
                    }
                    pUVar12 = this.JMNKMOMEJIJ;
                    lVar13 = pUVar12.GetLength(1);
                    pGVar9 = pUVar12[uVar7, uVar10].gameObject;
                    UtilityClass.SetActiveSafe(pGVar9, false);
                    uVar10 = (uVar10) + (1);
                }
                uVar7 = (uVar7) + (1);
            }
            iVar2 = this_03.Count;
            pGVar4 = GameInfo.Instance;
            auStack_3a8 = pGVar4.CurrentStage;
            if ((auStack_3a8.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
            {
                this_01 = WaveManager.Instance;
                iVar2 = this_01.GetAppearBattlePawnCount();
            }
            if ((iVar2) < (1))
            {
                iStack_74 = 0;
            }
            else
            {
                iVar11 = 0;
                do
                {
                    var auStack_3a8_1 = this_03[iVar11];
                    fVar1 = auStack_3a8_1.mStartPositionX;
                    GStack_520 = this_03[iVar11];
                    VStack_80 = new(fVar1, GStack_520.mStartPositionY);
                    pUVar12 = this.JMNKMOMEJIJ;
                    lVar13 = pUVar12.GetLength(1);
                    this_05 = pUVar12[(int)VStack_80.x, (int)VStack_80.y];
                    GStack_698 = this_03[iVar11];
                    GStack_810 = GStack_698;
                    this_05.SetData(GStack_810, this.TurnOnRange, true);
                    iVar11 = (iVar11) + (1);
                } while ((iVar2) != (iVar11));
                iStack_74 = 0;
                if ((0) < (iVar2))
                {
                    iVar11 = 0;
                    do
                    {
                        pTVar3 = TableManager.Instance;
                        var auStack_3a8_1 = this_03[iVar11];
                        var GStack_520_1 = pTVar3.GetCharacterTable(auStack_3a8_1.mCharacterTableID);
                        var auStack_138 = GStack_520_1;
                        uVar6 = Inlined.FUN_01a25b94(auStack_138);
                        if (!uVar6)
                        {
                            iStack_74 = (iStack_74) + (1);
                        }
                        iVar11 = (iVar11) + (1);
                    } while ((iVar2) != (iVar11));
                }
            }
            this_04 = this.AMMEJJHOBBK;
            LNENGBAHBKI = Inlined.FUN_024e61d4(iStack_74);
            this_04.text = LNENGBAHBKI;
            uVar7 = 0;
            while (true)
            {
                iVar2 = this.JGDKIPGJKKE.GetLength(0);
                if ((iVar2) <= (uVar7))
                {
                    break;
                }
                uVar10 = 0;
                while (true)
                {
                    iVar2 = this.JGDKIPGJKKE.GetLength(1);
                    if ((iVar2) <= (uVar10))
                    {
                        break;
                    }
                    pGVar8 = this.JGDKIPGJKKE;
                    lVar13 = pGVar8.GetLength(1);
                    pGVar9 = pGVar8[uVar7, uVar10];
                    UtilityClass.SetActiveSafe(pGVar9, false);
                    uVar10 = (uVar10) + (1);
                }
                uVar7 = (uVar7) + (1);
            }
            pGVar4 = GameInfo.Instance;
            var auStack_3a8_2 = pGVar4.GetMapTableByRound(JALOEOJMAMF);
            this_00 = auStack_3a8_2.mBlockTileList;
            iVar11 = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (iVar11))
                {
                    break;
                }
                pGVar8 = this.JGDKIPGJKKE;
                VVar16 = this_00[iVar11];
                VVar17 = this_00[iVar11];
                lVar13 = pGVar8.GetLength(1);
                pGVar9 = pGVar8[(int)VVar16.x, (int)VVar17.y];
                UtilityClass.SetActiveSafe(pGVar9, true);
                iVar11 = (iVar11) + (1);
            }
            this.CheckAttackRange();
            this.TurnOffRange();
            base.SetChainSkillState(this.MHDLOBAJGLM, this.JMNKMOMEJIJ);
        }
        return;
    }

    public void InitFirstTurn()
    {
        TableManager pTVar1;
        GameInfo this_00;
        Transform pTVar2;
        GameObject pGVar3;
        UILabel pUVar4;
        string pSVar5;
        StageStr GStack_268;
        RoundTableStr GStack_170;
        StageStr GStack_148;

        pTVar1 = TableManager.Instance;
        this_00 = GameInfo.Instance;
        GStack_148 = this_00.CurrentStage;
        GStack_268 = GStack_148;
        GStack_170 = pTVar1.GetRoundTable(GStack_268, 0);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Player/Add_Firstattack");
        pGVar3 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, (GStack_170.mStartTurnTypeEnum) == ESTAGE_START_TURN_TYPE.USER_TURN);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Label - PlayerTurn");
        pGVar3 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, (GStack_170.mStartTurnTypeEnum) == ESTAGE_START_TURN_TYPE.USER_TURN);
        pUVar4 = pGVar3.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        pSVar5 = pTVar1.GetDescription("battle0041");
        pUVar4.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Enemy/Add_Firstattack");
        pGVar3 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, (GStack_170.mStartTurnTypeEnum) == ESTAGE_START_TURN_TYPE.ENEMY_TURN);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Label - EnemyTurn");
        pGVar3 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, (GStack_170.mStartTurnTypeEnum) == ESTAGE_START_TURN_TYPE.ENEMY_TURN);
        pUVar4 = pGVar3.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        pSVar5 = pTVar1.GetDescription("battle0040");
        pUVar4.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Label - RandomTurn");
        pGVar3 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, (GStack_170.mStartTurnTypeEnum) == ESTAGE_START_TURN_TYPE.RANDOM);
        pUVar4 = pGVar3.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        pSVar5 = pTVar1.GetDescription("battleready0054");
        pUVar4.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Label");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        pSVar5 = pTVar1.GetDescription("battleready0046");
        pUVar4.text = pSVar5;
        return;
    }

    public void InitGoalButton()
    {
        Transform pTVar1;
        UIEventTrigger this_00;
        GameInfo pGVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        StageStr GStack_148;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Objective");
        this_00 = pTVar1.GetComponent<UIEventTrigger>();
        pGVar2 = GameInfo.Instance;
        GStack_148 = pGVar2.CurrentStage;
        if ((GStack_148.mStageSkillTableID) == (0))
        {
            pGVar2 = GameInfo.Instance;
            GStack_148 = pGVar2.CurrentStage;
            if ((GStack_148.mCompulsoryAttackRange) == (0))
            {
                pTVar1 = this_00.transform;
                pTVar1 = pTVar1.Find("Background/Label");
                pUVar3 = pTVar1.GetComponent<UILabel>();
                pTVar4 = TableManager.Instance;
                pSVar5 = pTVar4.GetDescription("battleready0038");
                pUVar3.text = pSVar5;
                EventDelegate.Set(this_00.onPress, () =>
                {
                    UIManager this_00;
                    Transform this_02;
                    Transform value;

                    this_00 = UIManager.Instance;
                    var this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Story) as UI_Goal_Ready_Story;
                    this_01.Init();
                    this_01.SetData(false, true);
                    this_02 = this_01.transform;
                    value = this.transform;
                    this_02.parent = value;
                    return;
                });
                EventDelegate.Set(this_00.onRelease, () =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Story);
                    return;
                });
                return;
            }
        }
        pTVar1 = this_00.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battleready0039");
        pUVar3.text = pSVar5;
        EventDelegate.Set(this_00.onPress, () =>
        {
            UIManager this_00;
            UI_Goal_Ready_Dungeon this_01;
            Transform this_02;
            Transform value;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Dungeon) as UI_Goal_Ready_Dungeon;
            this_01.Init();
            this_01.SetInfoData();
            this_02 = this_01.transform;
            value = this.transform;
            this_02.parent = value;
            return;
        });
        EventDelegate.Set(this_00.onRelease, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Dungeon);
            return;
        });
        return;
    }

    public void InitLeader()
    {
        int iVar1;
        Transform pTVar2;
        GameObject this_00;
        UI_Ready_LeaderSlot pUVar3;
        UILabel pUVar4;
        UserInfo this_02;
        List<ArrangedChar> this_03;
        int index;
        CharacterObj GStack_2e8;
        ArrangedChar auStack_228;
        CharacterObj GStack_120;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("LeaderSlot");
        this_00 = pTVar2.gameObject;
        pUVar3 = this_00.AddComponent<UI_Ready_LeaderSlot>();
        this.HAJCHLCHPKB = pUVar3;
        pUVar3.Init(Base_UI_Ready.eTEAM._1, ClickLeaderSlot);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Leader_Info/Label_description");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.LBPNDNABHID = pUVar4;
        this_02 = UserInfo.Instance;
        this_03 = this_02.LoadArrangedChars(false);
        pUVar3 = this.HAJCHLCHPKB;
        pUVar4 = this.LBPNDNABHID;
        GStack_120 = new();
        this.SetLeaderSlot(pUVar3, pUVar4, GStack_120);
        index = 0;
        while (true)
        {
            iVar1 = this_03.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            auStack_228 = this_03[index];
            if ((auStack_228.mIsLeader) != (false))
            {
                pUVar3 = this.HAJCHLCHPKB;
                pUVar4 = this.LBPNDNABHID;
                auStack_228 = this_03[index];
                GStack_2e8 = auStack_228.mCharObj;
                this.SetLeaderSlot(pUVar3, pUVar4, GStack_2e8);
            }
            index = (index) + (1);
        }
        return;
    }

    public void InitLeftInfo()
    {
        Transform pTVar1;
        UILabel pUVar2;
        GameInfo this_00;
        string LNENGBAHBKI;
        GameObject pGVar3;
        StageStr GStack_138;
        int iStack_34;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Info/Enemy/Count");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.AMMEJJHOBBK = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Info/Player/Total");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_00 = GameInfo.Instance;
        GStack_138 = this_00.CurrentStage;
        iStack_34 = GStack_138.mUser_character;
        LNENGBAHBKI = UtilityClass.StrFormat("/{0}", iStack_34.ToString());
        pUVar2.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Info/Player/Count");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.EGIGBKBLNJF = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Info/Player/Effect");
        pGVar3 = pTVar1.gameObject;
        this.PDLFFHLFJDH = pGVar3;
        this.SetCharacterNumber();
        return;
    }

    public void InitRange()
    {
        int iVar1;
        string n;
        Transform pTVar2;
        GameObject pGVar3;
        int uVar6;
        long lVar7;
        int uVar8;
        GameObject[,] pGVar9;
        int iStack_68;
        int uStack_64;

        uVar6 = 0;
        do
        {
            iVar1 = this.GJGLNHFEMCC.GetLength(0);
            if ((iVar1) <= (uVar6))
            {
                this.TurnOffRange();
                return;
            }
            uVar8 = 0;
            while (true)
            {
                iVar1 = this.GJGLNHFEMCC.GetLength(1);
                if ((iVar1) <= (uVar8))
                {
                    break;
                }
                uStack_64 = uVar8;
                iVar1 = this.GJGLNHFEMCC.GetLength(0);
                iStack_68 = (uVar6) + ((iVar1) * (uVar8));
                n = UtilityClass.StrFormat("Background/Info_Arrange/Slots/Slots{0}/Slot_{1}/Range", uStack_64.ToString(), iStack_68.ToString());
                pGVar9 = this.GJGLNHFEMCC;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find(n);
                pGVar3 = pTVar2.gameObject;
                lVar7 = uVar8;
                uVar8 = (uVar8) + (1);
                pGVar9[uVar6, lVar7] = pGVar3;
            }
            uVar6 = (uVar6) + (1);
        } while (true);
    }

    public void InitRank()
    {
        GameDefine.ESTAGE_TYPE GVar1;
        Transform pTVar2;
        UISprite this_00;
        GameInfo pGVar3;
        GameInfo this_01;
        GameObject pGVar4;
        string ppSVar5;
        DungeonStageObj GStack_170;
        StageStr GStack_138;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Rank/Sprite");
        this_00 = pTVar2.GetComponent<UISprite>();
        pGVar3 = GameInfo.Instance;
        this_01 = GameInfo.Instance;
        GStack_138 = this_01.CurrentStage;
        GStack_170 = pGVar3.GetStageInProgress(GStack_138.mID);
        pTVar2 = this_00.transform;
        pTVar2 = pTVar2.parent;
        pGVar4 = pTVar2.gameObject;
        pGVar3 = GameInfo.Instance;
        GVar1 = pGVar3.GetStageType();
        UtilityClass.SetActiveSafe(pGVar4, GVar1 == ESTAGE_TYPE.STORY_STAGE);
        if ((GStack_170.mRank) == BattleRank.S)
        {
            ppSVar5 = "ui_re_rank_s";
        }
        else if (GStack_170.mRank == BattleRank.A)
        {
            ppSVar5 = "ui_re_rank_a";
        }
        else
        {
            if ((GStack_170.mRank) == BattleRank.None)
            {
                pTVar2 = this_00.transform;
                pTVar2 = pTVar2.parent;
                pGVar4 = pTVar2.gameObject;
                UtilityClass.SetActiveSafe(pGVar4, false);
                UIUtilityClass.SetTextImageSprite(this_00);
                return;
            }
            ppSVar5 = "ui_re_rank_b";
        }
        this_00.spriteName = ppSVar5;
        UIUtilityClass.SetTextImageSprite(this_00);
        return;
    }

    public void InitRoundTab()
    {
        int iVar1;
        int iVar2;
        GameInfo this_00;
        string n;
        Transform pTVar4;
        UILabel this_02;
        TableManager this_03;
        string pSVar5;
        GameObject BGPFPBHEKJL;
        int iVar7;
        int iStack_15c;
        StageStr GStack_158;

        this_00 = GameInfo.Instance;
        GStack_158 = this_00.CurrentStage;
        iVar2 = GStack_158.mRoundTableIDList.Count;
        iVar7 = 0;
        do
        {
            iVar1 = (iVar7) + (1);
            n = UtilityClass.StrFormat("Background/Round/Tab_Round{0}", iVar1.ToString());
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find(n);
            pTVar4 = pTVar4.Find("Checkmark/Label");
            this_02 = pTVar4.GetComponent<UILabel>();
            this_03 = TableManager.Instance;
            pSVar5 = this_03.GetDescription("battleready0003");
            iStack_15c = iVar1;
            pSVar5 = UtilityClass.StrFormat(pSVar5, iStack_15c.ToString());
            this_02.text = pSVar5;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find(n);
            var pOVar6 = pTVar4.GetComponent<UIToggle>();
            var round = iVar7;
            EventDelegate.Add(pOVar6.onChange, () =>
            {
                bool bVar1;

                bVar1 = pOVar6.value;
                if (bVar1)
                {
                    this.SetRound(round);
                    return;
                }
                return;
            });
            if ((iVar2) <= (iVar7))
            {
                BGPFPBHEKJL = pOVar6.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            }
            iVar7 = iVar1;
        } while ((iVar1) != (3));
        return;
    }

    public void InitSlot_Friend(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        GameInfo this_00;
        StageStr GStack_138;

        this_00 = GameInfo.Instance;
        GStack_138 = this_00.CurrentStage;
        if ((GStack_138.mCompulsoryAttackRange) == (0))
        {
            this.InitSlot_FriendNormal(KPABBBGBLAP, FGNBLEPEEJI);
        }
        else
        {
            this.InitSlot_FriendCompulsoryAttackRange(KPABBBGBLAP, FGNBLEPEEJI);
        }
        return;
    }

    public void InitSlot_FriendNormal(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        CharacterObj pGVar1;
        bool bVar2;
        UI_Ready_Slot_Friend this_00;
        bool uVar5;
        FriendRepresentativeObj GStack_570;
        FriendRepresentativeObj GStack_458;
        FriendRepresentativeObj GStack_280;

        this_00 = KPABBBGBLAP.GetComponent<UI_Ready_Slot_Friend>();
        var auStack_168 = this.AIEMIIJGOHN[FGNBLEPEEJI];
        GStack_280 = auStack_168;
        this_00.SetData(GStack_280, this.ClickListFriendSlot, this.ShowFriendCharInfo);
        pGVar1 = this.FNFGNLGLPEC;
        uVar5 = pGVar1.Equals(new CharacterObj());
        if (!uVar5)
        {
            auStack_168 = this_00.mFriendRepObj;
            uVar5 = pGVar1.Equals(auStack_168.mCharObj);
            if (uVar5)
            {
                this_00.SetDimmed(false);
                bVar2 = true;
                goto LAB_01d43854;
            }
            bVar2 = true;
        }
        else
        {
            bVar2 = this.ExistFriendChar();
            if (bVar2)
            {
                bVar2 = true;
            }
            else
            {
                bVar2 = false;
            }
        }
        this_00.SetDimmed(bVar2);
        bVar2 = false;
    LAB_01d43854:
        this_00.SetSelecting(bVar2);
        auStack_168 = this_00.mFriendRepObj;
        var GStack_458_00 = auStack_168.mCharObj;
        var x = this.GetArrangedSlot(GStack_458_00);
        bVar2 = x != null;
        this_00.SetSelection(bVar2);
        GStack_458 = this_00.mFriendRepObj;
        this_00.SetPoint((GStack_458.mState) == EFREIND_STATE.FRIENDSHIP);
        GStack_570 = this_00.mFriendRepObj;
        if ((GStack_570.mState) == EFREIND_STATE.DONT_USE)
        {
            this_00.SetDimmed(true);
        }
        return;
    }

    public void InitSlot_FriendCompulsoryAttackRange(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        CharacterObj pGVar1;
        bool bVar2;
        ECHAR_ATTACK_RANGE_TYPE GVar3;
        UI_Ready_Slot_Friend this_00;
        TableManager pTVar8;
        GameInfo this_03;
        FriendRepresentativeObj GStack_398;

        this_00 = KPABBBGBLAP.GetComponent<UI_Ready_Slot_Friend>();
        var auStack_280 = this.AIEMIIJGOHN[FGNBLEPEEJI];
        GStack_398 = auStack_280;
        this_00.SetData(GStack_398, this.ClickListFriendSlot, this.ShowFriendCharInfo);
        var auStack_4b0 = this_00.mFriendRepObj;
        var auStack_168 = auStack_4b0;
        var uVar6 = auStack_168.mCharObj.Equals(new CharacterObj());
        if (uVar6)
        {
            return;
        }
        pTVar8 = TableManager.Instance;
        auStack_280 = this_00.mFriendRepObj;
        var auStack_688 = pTVar8.GetCharacterTable(auStack_280.mCharObj.mID);
        pTVar8 = TableManager.Instance;
        GVar3 = pTVar8.GetAttackRangeType(auStack_688.mAttackRangeTableID);
        this_03 = GameInfo.Instance;
        var auStack_4b0_00 = this_03.CurrentStage;
        if (GVar3 != ((ECHAR_ATTACK_RANGE_TYPE)(auStack_4b0_00.mCompulsoryAttackRange - 100)))
        {
            if ((this_00) != (null))
            {
                this_00.SetCronusBan(true);
                this_00.SetDimmed(false);
                this_00.SetSelecting(false);
                return;
            }
        }
        pGVar1 = this.FNFGNLGLPEC;
        uVar6 = pGVar1.Equals(new CharacterObj());
        if (!uVar6)
        {
            auStack_280 = this_00.mFriendRepObj;
            var auStack_4b0_01 = auStack_280.mCharObj;
            uVar6 = pGVar1.Equals(auStack_4b0_01);
            if (uVar6)
            {
                this_00.SetDimmed(false);
                bVar2 = true;
                goto LAB_01d433b4;
            }
            bVar2 = true;
        }
        else
        {
            bVar2 = this.ExistFriendChar();
            if (bVar2)
            {
                bVar2 = true;
            }
            else
            {
                bVar2 = false;
            }
        }
        this_00.SetDimmed(bVar2);
        bVar2 = false;
    LAB_01d433b4:
        this_00.SetSelecting(bVar2);
        this_00.SetCronusBan(false);
        auStack_280 = this_00.mFriendRepObj;
        var auStack_570 = auStack_280.mCharObj;
        var auStack_4b0_02 = auStack_570;
        var x = this.GetArrangedSlot(auStack_4b0_02);
        bVar2 = x != null;
        if ((this_00) != (null))
        {
            this_00.SetSelection(bVar2);
            auStack_4b0 = this_00.mFriendRepObj;
            this_00.SetPoint((auStack_4b0.mState) == EFREIND_STATE.FRIENDSHIP);
            var auStack_688_00 = this_00.mFriendRepObj;
            if ((auStack_688_00.mState) == EFREIND_STATE.DONT_USE)
            {
                this_00.SetDimmed(true);
            }
            return;
        }
    }

    public void InitStageInfo()
    {
        bool bVar1;
        Transform pTVar2;
        GameObject BGPFPBHEKJL;
        UIEventTrigger this_00;
        UILabel this_01;
        TableManager this_02;
        string LNENGBAHBKI;

        bVar1 = IsLimitArrange();
        if (!(bVar1))
        {
            return;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Ready_Btn_Info");
        BGPFPBHEKJL = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this_00 = BGPFPBHEKJL.GetComponent<UIEventTrigger>();
        pTVar2 = this_00.transform;
        pTVar2 = pTVar2.Find("Background/Label");
        this_01 = pTVar2.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("battleready0039");
        this_01.text = LNENGBAHBKI;
        EventDelegate.Set(this_00.onPress, () =>
        {
            UIManager this_00;
            UI_Goal_Ready_Pvp this_01;
            Transform this_02;
            Transform value;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Pvp) as UI_Goal_Ready_Pvp;
            this_01.Init(UI_Goal_Ready_Pvp.eTYPE.ONLYONEATTACKRANGE);
            this_02 = this_01.transform;
            value = this.transform;
            this_02.parent = value;
            return;
        });
        EventDelegate.Set(this_00.onRelease, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Pvp);
            return;
        });
        return;
    }

    public void InitStageLv()
    {
        ComplexType GVar1;
        Transform pTVar2;
        UILabel this_00;
        GameInfo this_01;
        TableManager this_02;
        string LNENGBAHBKI;
        GameObject pGVar3;
        UITable pUVar4;
        string ppSVar5;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("StageFrame/Name/Level");
        this_00 = pTVar2.GetComponent<UILabel>();
        this_01 = GameInfo.Instance;
        GVar1 = this_01.CurrentComplex;
        if ((GVar1) == (GameDefine.ComplexType.HELL))
        {
            this_02 = TableManager.Instance;
            ppSVar5 = "selectstage_0003";
        }
        else if (GVar1 == GameDefine.ComplexType.HARD)
        {
            this_02 = TableManager.Instance;
            ppSVar5 = "selectstage_0002";
        }
        else
        {
            if ((GVar1) != (GameDefine.ComplexType.NORMAL))
            {
                pGVar3 = this_00.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("StageFrame/Name/Bar");
                pGVar3 = pTVar2.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("StageFrame/Name");
                pUVar4 = pTVar2.GetComponent<UITable>();
                pUVar4.Reposition();
                return;
            }
            this_02 = TableManager.Instance;
            ppSVar5 = "selectstage_0001";
        }
        LNENGBAHBKI = this_02.GetDescription(ppSVar5);
        this_00.text = LNENGBAHBKI;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("StageFrame/Name");
        pUVar4 = pTVar2.GetComponent<UITable>();
        pUVar4.Reposition();
        return;
    }

    public void InitStartButton()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UISprite this_01;
        TableManager pTVar3;
        GameInfo this_02;
        UIAtlas LNENGBAHBKI;
        UILabel pUVar4;
        string pSVar5;
        int iStack_1a4;
        CommonRscStr GStack_1a0;
        GoodsStr GStack_180;
        StageStr GStack_138;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_GameStart");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar2.onClick, StartBattle);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_GameStart/Background/Label-cost/Icon");
        this_01 = pTVar1.GetComponent<UISprite>();
        pTVar3 = TableManager.Instance;
        this_02 = GameInfo.Instance;
        GStack_138 = this_02.CurrentStage;
        GStack_180 = pTVar3.GetGoodsTable(GStack_138.mTicket_type);
        pTVar3 = TableManager.Instance;
        GStack_1a0 = pTVar3.GetCommonRscInfo(GStack_180.mReward_ResourceId);
        LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_1a0.mRsc1);
        this_01.atlas = LNENGBAHBKI;
        this_01.spriteName = GStack_1a0.mRsc1_Sprite;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_GameStart/Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar5 = pTVar3.GetDescription("battleready0035");
        pUVar4.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_GameStart/Background/Label-cost");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        iStack_1a4 = UIUtilityClass.GetNeedTicket();
        pSVar5 = UtilityClass.StrFormat("-{0}", iStack_1a4.ToString());
        pUVar4.text = pSVar5;
        return;
    }

    public void ReFriendRepresentativeList()
    {
        Transform pTVar1;
        UILabel pUVar2;
        NetworkManager this_01;
        HttpData_FriendRepresentativeList BMNGCPCMGPJ;
        FriendRepresentativeObj GStack_158;

        GStack_158 = this.GetArrangedFriendRepObj();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Info_FriendCharList/Scroll View/Label_None");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_01 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_01.SendPacket<HttpData_FriendRepresentativeList>(BMNGCPCMGPJ, (GDCDAPAAKAG) =>
        {
            bool bVar2;
            int iVar3;
            GameDefine.ESORT_ORDER HJPNBNKHEJO;
            GameDefine.ESORT_DIRECTION NJCBOPDJKFA;
            List<FriendRepresentativeObj> pLVar4;
            List<object> this_00;
            Dictionary<string, object> GNBGAECDLEP;
            UserInfo pUVar5;
            GameObject BGPFPBHEKJL;
            UI_Ready_Arrangement_Slot_MyCharacter this_01;
            List<CharacterObj> pLVar6;
            UI_UPGridReuse this_02;
            int index;
            CharacterObj GStack_350;
            FriendRepresentativeObj GStack_290;
            FriendRepresentativeObj GStack_178;

            pLVar4 = new();
            this.AIEMIIJGOHN = pLVar4;
            bVar2 = GDCDAPAAKAG.ContainsKey("friend_representative_list");
            if (bVar2)
            {
                this_00 = GDCDAPAAKAG["friend_representative_list"] as List<object>;
                index = 0;
                while (true)
                {
                    iVar3 = this_00.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    pLVar4 = this.AIEMIIJGOHN;
                    GNBGAECDLEP = this_00[index] as Dictionary<string, object>;
                    GStack_290 = ServerObjectParser.ParseFriendRepresentativeList(GNBGAECDLEP);
                    GStack_178 = GStack_290;
                    pLVar4.Add(GStack_178);
                    index = (index) + (1);
                }
            }
            pLVar4 = this.AIEMIIJGOHN;
            pUVar5 = UserInfo.Instance;
            HJPNBNKHEJO = pUVar5.LoadSortOrder(GameDefine.ECHARACTER_MATERIAL_TYPE.NONE);
            pUVar5 = UserInfo.Instance;
            NJCBOPDJKFA = pUVar5.LoadSortDirection(GameDefine.ECHARACTER_MATERIAL_TYPE.NONE);
            pLVar4 = UIUtilityClass.GetSortedFriendRepObjs(pLVar4, HJPNBNKHEJO, NJCBOPDJKFA);
            this.AIEMIIJGOHN = pLVar4;
            this_02 = this.FFGEGLEJKLH;
            iVar3 = this.AIEMIIJGOHN.Count;
            this_02.UpdateSlotDatas(iVar3);
            BGPFPBHEKJL = pUVar2.gameObject;
            pLVar4 = this.AIEMIIJGOHN;
            iVar3 = pLVar4.Count;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar3) == (0));
            this_01 = GetArrangedSlot(GStack_158.mCharObj);
            GStack_350 = new();
            this_01.SetCharacter(GStack_350);
            this.ClearSeletedChar();
            pLVar6 = this.GetArrangedChars();
            iVar3 = pLVar6.Count;
            CharacterObj GStack_178_ch;
            if ((iVar3) < (1))
            {
                GStack_178_ch = new();
            }
            else
            {
                pLVar6 = this.GetArrangedChars();
                pLVar6 = this.GetSortedCharObjs(pLVar6);
                GStack_178_ch = pLVar6[0];
            }
            SetLeader(GStack_178_ch);
            return;
        }, true);
        return;
    }

    public void SetCombatPower()
    {
        int iVar1;
        GameDefine.ECOMBAT_POWER_LEVEL GVar2;
        GameInfo pGVar3;
        List<CharacterObj> pLVar4;
        bool LNENGBAHBKI;
        GameObject pGVar7;
        GameObject[] pGVar8;
        uint uVar9;
        CharacterObj GStack_2c8;
        CharacterObj GStack_208;
        StageStr GStack_148;

        pGVar3 = GameInfo.Instance;
        GStack_148 = pGVar3.CurrentStage;
        if ((GStack_148.mDifficulty) != (0))
        {
            pLVar4 = this.GetArrangedChars();
            iVar1 = pLVar4.Count;
            if ((iVar1) != (0))
            {
                pGVar7 = this.LIIBKNKDPID;
                UtilityClass.SetActiveSafe(pGVar7, true);
                pLVar4 = this.GetArrangedChars();
                GStack_208 = this.HAJCHLCHPKB.mCharObj;
                GStack_2c8 = GStack_208;
                iVar1 = UIUtilityClass.GetCombatPower_Arranged(pLVar4, GStack_2c8);
                pGVar3 = GameInfo.Instance;
                GStack_148 = pGVar3.CurrentStage;
                GVar2 = UIUtilityClass.GetCombatLevel(iVar1, GStack_148.mDifficulty);
                uVar9 = 0;
                while (true)
                {
                    pGVar8 = this.HAOJPENAFEE;
                    if ((pGVar8.Length) <= (uVar9))
                    {
                        break;
                    }
                    pGVar7 = pGVar8[uVar9];
                    UtilityClass.SetActiveSafe(pGVar7, false);
                    uVar9 = (uVar9) + (1);
                }
                pGVar7 = pGVar8[(int) GVar2 - 1];
                LNENGBAHBKI = true;
                UtilityClass.SetActiveSafe(pGVar7, LNENGBAHBKI);
                return;
            }
        }
        pGVar7 = this.LIIBKNKDPID;
        LNENGBAHBKI = false;
        UtilityClass.SetActiveSafe(pGVar7, LNENGBAHBKI);
        return;
    }

    public void ArrangeCharacter(CharacterObj EANLOPNHBIE, Vector2 POPOPJDMDDO, bool PIOJOPNLCPD)
    {
        bool bVar1;
        UI_Ready_Arrangement_Slot_MyCharacter this_00;
        IEnumerator routine;
        Coroutine pCVar3;
        bool uVar6;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar9;
        UI_Ready_Arrangement_Slot_MyCharacter this_01;
        CharacterObj auStack_670;
        CharacterObj GStack_5b0;
        CharacterObj aEStack_4f0;
        CharacterObj GStack_430;
        CharacterObj GStack_370;
        CharacterObj auStack_2b0;
        CharacterObj aEStack_1f0;
        CharacterObj GStack_130;

        this.TurnOffRange();
        auStack_2b0 = EANLOPNHBIE;
        GStack_130 = auStack_2b0;
        this_00 = GetArrangedSlot(GStack_130);
        pUVar9 = this.MHDLOBAJGLM;
        this_01 = pUVar9[(int)POPOPJDMDDO.x, (int)POPOPJDMDDO.y];
        bVar1 = this_00 != null;
        if (bVar1)
        {
            GStack_130 = this_01.mCharObj;
            GStack_370 = GStack_130;
            this_00.SetCharacter(GStack_370);
        }
        else
        {
            GStack_130 = this_01.mCharObj;
            aEStack_1f0 = GStack_130;
            GStack_430 = this.mLeader0;
            aEStack_4f0 = GStack_430;
            uVar6 = aEStack_1f0.Equals(aEStack_4f0);
            if (uVar6)
            {
                GStack_130 = new();
                SetLeader(GStack_130);
            }
        }
        GStack_130 = EANLOPNHBIE;
        GStack_5b0 = GStack_130;
        this_01.SetCharacter(GStack_5b0);
        if (PIOJOPNLCPD)
        {
            routine = this.StartTurnOnRange(EANLOPNHBIE.mID, POPOPJDMDDO, GameDefine.EDIRECTION.DIRECTION_UP);
            pCVar3 = this.StartCoroutine(routine);
            this.CELHOLKNMOJ = pCVar3;
        }
        GStack_130 = this.mLeader0;
        aEStack_1f0 = GStack_130;
        GStack_430 = new();
        uVar6 = aEStack_1f0.Equals(GStack_430);
        if (uVar6)
        {
            auStack_670 = EANLOPNHBIE;
            GStack_130 = auStack_670;
            SetLeader(GStack_130);
        }
        this.UpdateArrangedLeader();
        this.CheckAttackRange();
        return;
    }

    public void UpdateArrangedLeader()
    {
        bool bVar1;
        int iVar2;
        bool uVar6;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar9;
        long lVar10;
        int uVar11;
        int uVar12;
        CharacterObj GStack_2a0;
        CharacterObj GStack_1e0;

        uVar11 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar11))
            {
                return;
            }
            uVar12 = 0;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar12))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                lVar10 = pUVar8.GetLength(1);
                pUVar9 = pUVar8[uVar11, uVar12];
                bVar1 = pUVar9 != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    lVar10 = pUVar8.GetLength(1);
                    pUVar9 = pUVar8[uVar11, uVar12];
                    GStack_1e0 = pUVar9.mCharObj;
                    var auStack_120 = GStack_1e0;
                    GStack_2a0 = this.mLeader0;
                    var auStack_360 = GStack_2a0;
                    uVar6 = auStack_120.Equals(auStack_360);
                    if (!uVar6)
                    {
                        bVar1 = false;
                    }
                    else
                    {
                        GStack_1e0 = pUVar9.mCharObj;
                        auStack_120 = GStack_1e0;
                        GStack_2a0 = new();
                        uVar6 = auStack_120.Equals(GStack_2a0);
                        bVar1 = false;
                        if (!uVar6)
                        {
                            bVar1 = true;
                        }
                    }
                    pUVar9.SetLeader(bVar1);
                }
                uVar12 = (uVar12) + (1);
            }
            uVar11 = (uVar11) + (1);
        } while (true);
    }

    public void CheckAttackRange()
    {
        float fVar1;
        bool bVar2;
        int iVar3;
        TableManager this_00;
        GameInfo this_01;
        List<Vector2> pLVar4;
        List<UI_Ready_Arrangement_Slot_MyCharacter> this_02;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar5;
        bool uVar9;
        List<CharacterPlacementTableStr> this_03;
        uint uVar11;
        uint uVar12;
        int iVar13;
        int iVar14;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar15;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar16;
        UI_Ready_Arrangement_Slot_Enemy this_04;
        float fVar18;
        PlacementTableStr GVar21;
        Vector2 VVar22;
        Vector2 POPOPJDMDDO;
        CharacterPlacementTableStr GStack_690;
        CharacterPlacementTableStr GStack_518;
        CharacterPlacementTableStr GStack_3a0;
        StageStr GStack_228;
        CharacterPlacementTableStr aEStack_130;

        aEStack_130 = new();
        uVar11 = 0;
        while (true)
        {
            iVar3 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar3) <= (uVar11))
            {
                break;
            }
            uVar12 = 0;
            while (true)
            {
                iVar3 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar3) <= (uVar12))
                {
                    break;
                }
                pUVar15 = this.MHDLOBAJGLM;
                pUVar5 = pUVar15[uVar11, uVar12];
                bVar2 = pUVar5 != null;
                if (bVar2)
                {
                    pUVar15 = this.MHDLOBAJGLM;
                    pUVar15[uVar11, uVar12].SetInAttackRange(false);
                }
                uVar12 = (uVar12) + (1);
            }
            uVar11 = (uVar11) + (1);
        }
        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        var GStack_3a0_stg = this_01.CurrentStage;
        iVar3 = this.PNEMAOGMCHC;
        GStack_228 = GStack_3a0_stg;
        GVar21 = this_00.GetPlacementTable(GStack_228, iVar3);
        this_03 = GVar21.mCharacterPlacementList;
        if ((this_03) != (null))
        {
            iVar3 = this_03.Count;
            if ((0) < (iVar3))
            {
                iVar13 = 0;
                do
                {
                    GStack_3a0 = this_03[iVar13];
                    fVar1 = GStack_3a0.mStartPositionX;
                    GStack_518 = this_03[iVar13];
                    fVar18 = GStack_518.mStartPositionY;
                    GStack_690 = this_03[iVar13];
                    VVar22 = new(fVar1, fVar18);
                    pLVar4 = this.GetAttackRanges(GStack_690.mCharacterTableID, VVar22, GameDefine.EDIRECTION.DIRECTION_DOWN);
                    iVar14 = 0;
                    while (true)
                    {
                        iVar3 = pLVar4.Count;
                        if ((iVar3) <= (iVar14))
                        {
                            break;
                        }
                        pUVar15 = this.MHDLOBAJGLM;
                        VVar22 = pLVar4[iVar14];
                        pUVar5 = pUVar15[(int)VVar22.x, (int)VVar22.y];
                        bVar2 = pUVar5 != null;
                        if (bVar2)
                        {
                            var GStack_3a0_ch = pUVar5.mCharObj;
                            var aEStack_130_ch = GStack_3a0_ch;
                            GStack_518 = new();
                            uVar9 = aEStack_130_ch.Equals(GStack_518);
                            if (!uVar9)
                            {
                                pUVar5.SetInAttackRange(true);
                            }
                        }
                        iVar14 = (iVar14) + (1);
                    }
                    iVar13 = (iVar13) + (1);
                    iVar3 = this_03.Count;
                } while ((iVar13) < (iVar3));
            }
            uVar11 = 0;
            while (true)
            {
                iVar3 = this.JMNKMOMEJIJ.GetLength(0);
                if ((iVar3) <= (uVar11))
                {
                    break;
                }
                uVar12 = 0;
                while (true)
                {
                    iVar3 = this.JMNKMOMEJIJ.GetLength(1);
                    if ((iVar3) <= (uVar12))
                    {
                        break;
                    }
                    pUVar16 = this.JMNKMOMEJIJ;
                    pUVar16[uVar11, uVar12].SetInAttackRange(false);
                    uVar12 = (uVar12) + (1);
                }
                uVar11 = (uVar11) + (1);
            }
            this_02 = this.GetValidCharSlots();
            iVar13 = 0;
            while (true)
            {
                iVar3 = this_02.Count;
                if ((iVar3) <= (iVar13))
                {
                    break;
                }
                pUVar5 = this_02[iVar13];
                var GStack_3a0_ch = pUVar5.mCharObj;
                iVar3 = GStack_3a0_ch.mID;
                pUVar5 = this_02[iVar13];
                VVar22 = pUVar5.V2Position;
                POPOPJDMDDO = VVar22;
                pLVar4 = this.GetAttackRanges(iVar3, POPOPJDMDDO, GameDefine.EDIRECTION.DIRECTION_UP);
                iVar14 = 0;
                while (true)
                {
                    iVar3 = pLVar4.Count;
                    if ((iVar3) <= (iVar14))
                    {
                        break;
                    }
                    pUVar16 = this.JMNKMOMEJIJ;
                    VVar22 = pLVar4[iVar14];
                    this_04 = pUVar16[(int)VVar22.x, (int)VVar22.y];
                    GStack_3a0 = new();
                    uVar9 = this_04.EnemyTable.Equals(GStack_3a0);
                    if (!uVar9)
                    {
                        this_04.SetInAttackRange(true);
                    }
                    iVar14 = (iVar14) + (1);
                }
                iVar13 = (iVar13) + (1);
            }
        }
        return;
    }

    public void ClearCharSlots()
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar4;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar5;
        uint uVar6;
        uint uVar7;
        CharacterObj GStack_1e0;
        CharacterObj auStack_120;

        uVar6 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar6))
            {
                return;
            }
            uVar7 = 0;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar7))
                {
                    break;
                }
                pUVar4 = this.MHDLOBAJGLM;
                pUVar5 = pUVar4[uVar6, uVar7];
                bVar1 = pUVar5 != null;
                if (bVar1)
                {
                    pUVar4 = this.MHDLOBAJGLM;
                    pUVar5 = pUVar4[uVar6, uVar7];
                    auStack_120 = new();
                    GStack_1e0 = auStack_120;
                    pUVar5.SetCharacter(GStack_1e0);
                }
                uVar7 = (uVar7) + (1);
            }
            uVar6 = (uVar6) + (1);
        } while (true);
    }

    public void ClickLeaderSlot()
    {
        CharacterObj pGVar1;
        bool bVar2;
        int iVar3;
        bool uVar6;
        List<CharacterObj> this_00;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        UI_Ready_LeaderSlot this_01;
        CharacterObj auStack_280;
        CharacterObj auStack_1c0;
        CharacterObj aEStack_100;

        pGVar1 = this.FNFGNLGLPEC;
        aEStack_100 = new();
        uVar6 = pGVar1.Equals(aEStack_100);
        if (!uVar6)
        {
            auStack_1c0 = pGVar1;
            aEStack_100 = auStack_1c0;
            x = GetArrangedSlot(aEStack_100);
            bVar2 = x != null;
            if (bVar2)
            {
                auStack_280 = pGVar1;
                aEStack_100 = auStack_280;
                SetLeader(aEStack_100);
            }
        }
        else
        {
            this_00 = this.GetArrangedChars();
            iVar3 = this_00.Count;
            if ((0) < (iVar3))
            {
                bVar2 = this.CEJDHGKAMBK;
                this.CEJDHGKAMBK = (bVar2) ^ true;
                if ((bVar2) == (false))
                {
                    this.ClearSeletedChar();
                    this.SetSelectLeaderState();
                    this_01 = this.HAJCHLCHPKB;
                    bVar2 = true;
                }
                else
                {
                    this.SetNormalState();
                    this_01 = this.HAJCHLCHPKB;
                    bVar2 = false;
                }
                this_01.SetEffect(bVar2);
            }
        }
        return;
    }

    public void SetNormalState()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        List<CharacterObj> this_00;
        GameInfo this_01;
        UI_UPGridReuse this_02;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar5;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar6;
        int uVar7;
        StageStr GStack_158;

        this_00 = this.GetArrangedChars();
        iVar2 = this_00.Count;
        this_01 = GameInfo.Instance;
        GStack_158 = this_01.CurrentStage;
        uVar6 = 0;
        do
        {
            iVar3 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar3) <= (uVar6))
            {
                this.SetCharacterNumber();
                this.CheckAttackRange();
                this.SetCombatPower();
                if ((this.FKMGCHPHCGI) != (null))
                {
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                }
                if ((this.AIEMIIJGOHN) != (null))
                {
                    this_02 = this.FFGEGLEJKLH;
                    iVar2 = this.AIEMIIJGOHN.Count;
                    this_02.UpdateSlotDatas(iVar2);
                }
                this.SetChainSkillState(this.MHDLOBAJGLM, this.JMNKMOMEJIJ);
                return;
            }
            uVar7 = 0;
            while (true)
            {
                iVar3 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar3) <= (uVar7))
                {
                    break;
                }
                pUVar5 = this.MHDLOBAJGLM;
                x = pUVar5[uVar6, uVar7];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar5 = this.MHDLOBAJGLM;
                    pUVar5[uVar6, uVar7].SetState((iVar2) == (GStack_158.mUser_character) ? UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX : UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL);
                }
                uVar7 = (uVar7) + (1);
            }
            uVar6 = (uVar6) + (1);
        } while (true);
    }

    public List<CharacterObj> GetArrangedChars()
    {
        bool bVar1;
        int iVar2;
        List<CharacterObj> this_00;
        bool uVar6;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        uint uVar10;
        uint uVar11;
        long lVar12;
        CharacterObj GStack_2a0;
        CharacterObj aEStack_1e0;
        CharacterObj GStack_120;

        aEStack_1e0 = new();
        this_00 = new();
        uVar10 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar10))
            {
                return this_00;
            }
            uVar11 = 0;
            lVar12 = uVar10;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar11))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                x = pUVar8[lVar12, uVar11];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    GStack_120 = pUVar8[lVar12, uVar11].mCharObj;
                    aEStack_1e0 = GStack_120;
                    GStack_2a0 = new();
                    uVar6 = aEStack_1e0.Equals(GStack_2a0);
                    if (!uVar6)
                    {
                        pUVar8 = this.MHDLOBAJGLM;
                        GStack_2a0 = pUVar8[lVar12, uVar11].mCharObj;
                        GStack_120 = GStack_2a0;
                        this_00.Add(GStack_120);
                    }
                }
                uVar11 = (uVar11) + (1);
            }
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public FriendRepresentativeObj GetArrangedFriendRepObj()
    {
        int iVar1;
        List<CharacterObj> this_00;
        bool uVar4;
        int index;
        int index_00;
        CharacterObj aEStack_410;
        CharacterObj GStack_350;
        CharacterObj auStack_290;
        FriendRepresentativeObj auStack_178;

        auStack_178 = new();
        this_00 = this.GetArrangedChars();
        index = 0;
        do
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                return new();
            }
            auStack_290 = this_00[index];
            if ((auStack_290.mIsFriendChar) != (false))
            {
                index_00 = 0;
                while (true)
                {
                    iVar1 = this.AIEMIIJGOHN.Count;
                    if ((iVar1) <= (index_00))
                    {
                        break;
                    }
                    auStack_178 = this.AIEMIIJGOHN[index_00];
                    GStack_350 = this_00[index];
                    aEStack_410 = GStack_350;
                    uVar4 = auStack_178.mCharObj.Equals(aEStack_410);
                    if (uVar4)
                    {
                        if ((this.AIEMIIJGOHN) != (null))
                        {
                            return this.AIEMIIJGOHN[index_00];
                        }
                    }
                    index_00 = (index_00) + (1);
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public List<Vector2> GetAttackRanges(int ALDBJDMLJFN, Vector2 POPOPJDMDDO, GameDefine.EDIRECTION NJCBOPDJKFA)
    {
        int LILCPCEJMAP;
        TableManager this_00;
        GameInfo this_01;
        List<Vector2> pLVar1;
        Vector2 VStack_270;
        StageStr GStack_268;
        RoundTableStr GStack_170;
        StageStr GStack_148;

        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        GStack_148 = this_01.CurrentStage;
        LILCPCEJMAP = this.PNEMAOGMCHC;
        GStack_268 = GStack_148;
        GStack_170 = this_00.GetRoundTable(GStack_268, LILCPCEJMAP);
        VStack_270 = POPOPJDMDDO;
        pLVar1 = this.GetEnemyPos(NJCBOPDJKFA);
        pLVar1 = UIUtilityClass.CalculateMoveRange(ALDBJDMLJFN, VStack_270, NJCBOPDJKFA, GStack_170.mMapTableID, pLVar1);
        return pLVar1;
    }

    public List<Vector2> GetEnemyPos(GameDefine.EDIRECTION NJCBOPDJKFA)
    {
        float fVar1;
        bool bVar2;
        int iVar3;
        List<Vector2> this_00;
        bool uVar7;
        TableManager this_01;
        GameInfo this_02;
        List<CharacterPlacementTableStr> this_03;
        int index;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar9;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        long lVar10;
        int uVar11;
        int uVar12;
        int lVar13;
        PlacementTableStr GVar16;
        Vector2 VVar17;
        CharacterPlacementTableStr GStack_518;
        CharacterPlacementTableStr GStack_3a0;

        if ((NJCBOPDJKFA) == (GameDefine.EDIRECTION.DIRECTION_UP))
        {
            this_00 = new();
            this_01 = TableManager.Instance;
            this_02 = GameInfo.Instance;
            var GStack_3a0_1 = this_02.CurrentStage;
            iVar3 = this.PNEMAOGMCHC;
            var GStack_228_1 = GStack_3a0_1;
            GVar16 = this_01.GetPlacementTable(GStack_228_1, iVar3);
            this_03 = GVar16.mCharacterPlacementList;
            index = 0;
            while (true)
            {
                iVar3 = this_03.Count;
                if ((iVar3) <= (index))
                {
                    break;
                }
                GStack_3a0 = this_03[index];
                fVar1 = GStack_3a0.mStartPositionX;
                GStack_518 = this_03[index];
                VVar17.y = GStack_518.mStartPositionY;
                VVar17.x = fVar1;
                this_00.Add(VVar17);
                index = (index) + (1);
            }
        }
        else
        {
            this_00 = new();
            uVar11 = 0;
            while (true)
            {
                iVar3 = this.MHDLOBAJGLM.GetLength(0);
                if ((iVar3) <= (uVar11))
                {
                    break;
                }
                uVar12 = 0;
                lVar13 = uVar11;
                while (true)
                {
                    iVar3 = this.MHDLOBAJGLM.GetLength(1);
                    if ((iVar3) <= (uVar12))
                    {
                        break;
                    }
                    pUVar9 = this.MHDLOBAJGLM;
                    lVar10 = pUVar9.GetLength(1);
                    x = pUVar9[lVar13, uVar12];
                    bVar2 = x != null;
                    if (bVar2)
                    {
                        pUVar9 = this.MHDLOBAJGLM;
                        lVar10 = pUVar9.GetLength(1);
                        var GStack_3a0_1 = pUVar9[lVar13, uVar12].mCharObj;
                        var auStack_130 = GStack_3a0_1;
                        uVar7 = auStack_130.Equals(new CharacterObj());
                        if (!uVar7)
                        {
                            pUVar9 = this.MHDLOBAJGLM;
                            lVar10 = pUVar9.GetLength(1);
                            VVar17 = pUVar9[lVar13, uVar12].V2Position;
                            this_00.Add(VVar17);
                        }
                    }
                    uVar12 = (uVar12) + (1);
                }
                uVar11 = (uVar11) + (1);
            }
        }
        return this_00;
    }

    public List<UI_Ready_Arrangement_Slot_MyCharacter> GetClearedSlot()
    {
        float fVar1;
        float fVar2;
        bool bVar3;
        int iVar4;
        List<UI_Ready_Arrangement_Slot_MyCharacter> this_00;
        TableManager this_01;
        GameInfo this_02;
        List<Vector2> this_03;
        List<CharacterPlacementTableStr> this_04;
        uint uVar6;
        int index;
        uint uVar7;
        int index_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar9;
        PlacementTableStr GVar14;
        Vector2 POPOPJDMDDO;
        CharacterPlacementTableStr GStack_5d0;
        CharacterPlacementTableStr GStack_458;
        CharacterPlacementTableStr GStack_2e0;
        StageStr GStack_168;

        this_00 = new();
        uVar6 = 0;
        while (true)
        {
            iVar4 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar4) <= (uVar6))
            {
                break;
            }
            uVar7 = 0;
            while (true)
            {
                iVar4 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar4) <= (uVar7))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                pUVar9 = pUVar8[uVar6, uVar7];
                bVar3 = pUVar9 != null;
                if (bVar3)
                {
                    pUVar9.mAttackableValue = 0;
                    this_00.Add(pUVar9);
                }
                uVar7 = (uVar7) + (1);
            }
            uVar6 = (uVar6) + (1);
        }
        this_01 = TableManager.Instance;
        this_02 = GameInfo.Instance;
        var GStack_2e0_stg = this_02.CurrentStage;
        iVar4 = this.PNEMAOGMCHC;
        GStack_168 = GStack_2e0_stg;
        GVar14 = this_01.GetPlacementTable(GStack_168, iVar4);
        this_04 = GVar14.mCharacterPlacementList;
        if (((this_04) != (null)) && 0 < this_04.Count)
        {
            iVar4 = this_04.Count;
            index = 0;
            do
            {
                GStack_2e0 = this_04[index];
                fVar2 = GStack_2e0.mStartPositionX;
                GStack_458 = this_04[index];
                fVar1 = GStack_458.mStartPositionY;
                GStack_5d0 = this_04[index];
                POPOPJDMDDO.y = fVar1;
                POPOPJDMDDO.x = fVar2;
                this_03 = this.GetAttackRanges(GStack_5d0.mCharacterTableID, POPOPJDMDDO, GameDefine.EDIRECTION.DIRECTION_DOWN);
                index_00 = 0;
                while (true)
                {
                    iVar4 = this_03.Count;
                    if ((iVar4) <= (index_00))
                    {
                        break;
                    }
                    pUVar8 = this.MHDLOBAJGLM;
                    var VVar13 = this_03[index_00];
                    pUVar9 = pUVar8[(int)VVar13.x, (int)VVar13.y];
                    bVar3 = pUVar9 != null;
                    if (bVar3)
                    {
                        iVar4 = pUVar9.mAttackedValue;
                        pUVar9.mAttackedValue = (iVar4) + (1);
                    }
                    index_00 = (index_00) + (1);
                }
                index = (index) + (1);
                iVar4 = this_04.Count;
            } while ((index) < (iVar4));
        }
        return this_00;
    }

    public List<UI_Ready_Arrangement_Slot_MyCharacter> GetEmptySlots()
    {
        bool bVar1;
        int iVar2;
        List<UI_Ready_Arrangement_Slot_MyCharacter> this_00;
        bool uVar6;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter this_01;
        uint uVar10;
        uint uVar11;
        CharacterObj aEStack_2a0;
        CharacterObj GStack_1e0;
        CharacterObj aEStack_120;

        aEStack_120 = new();
        this_00 = new();
        uVar10 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar10))
            {
                return this_00;
            }
            uVar11 = 0;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar11))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                this_01 = pUVar8[uVar10, uVar11];
                bVar1 = this_01 != null;
                if (bVar1)
                {
                    GStack_1e0 = this_01.mCharObj;
                    aEStack_120 = GStack_1e0;
                    aEStack_2a0 = new();
                    uVar6 = aEStack_120.Equals(aEStack_2a0);
                    if (uVar6)
                    {
                        this_00.Add(this_01);
                    }
                }
                uVar11 = (uVar11) + (1);
            }
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public List<UI_Ready_Arrangement_Slot_Enemy> GetEnemySlots()
    {
        CharacterPlacementTableStr pGVar1;
        int iVar2;
        List<UI_Ready_Arrangement_Slot_Enemy> this_00;
        bool uVar6;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar8;
        uint uVar10;
        uint uVar11;
        CharacterPlacementTableStr aEStack_1d8;

        this_00 = new();
        uVar10 = 0;
        do
        {
            iVar2 = this.JMNKMOMEJIJ.GetLength(0);
            if ((iVar2) <= (uVar10))
            {
                return this_00;
            }
            uVar11 = 0;
            while (true)
            {
                iVar2 = this.JMNKMOMEJIJ.GetLength(1);
                if ((iVar2) <= (uVar11))
                {
                    break;
                }
                pUVar8 = this.JMNKMOMEJIJ;
                pGVar1 = pUVar8[uVar10, uVar11].EnemyTable;
                aEStack_1d8 = new();
                uVar6 = pGVar1.Equals(aEStack_1d8);
                if (!uVar6)
                {
                    pUVar8 = this.JMNKMOMEJIJ;
                    this_00.Add(pUVar8[uVar10, uVar11]);
                }
                uVar11 = (uVar11) + (1);
            }
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public void SetCharacterNumber()
    {
        int iVar1;
        List<CharacterObj> this_00;
        string LNENGBAHBKI;
        GameInfo this_01;
        GameObject BGPFPBHEKJL;
        UILabel this_02;
        StageStr GStack_130;
        int iStack_34;

        this_00 = this.GetArrangedChars();
        iStack_34 = this_00.Count;
        this_02 = this.EGIGBKBLNJF;
        LNENGBAHBKI = iStack_34.ToString();
        this_02.text = LNENGBAHBKI;
        iVar1 = iStack_34;
        BGPFPBHEKJL = this.PDLFFHLFJDH;
        this_01 = GameInfo.Instance;
        GStack_130 = this_01.CurrentStage;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) == (GStack_130.mUser_character));
        return;
    }

    public void StartBattle()
    {
        bool bVar1;
        List<CharacterObj> IAJBENMNGCK;
        GameInfo this_00;
        TableManager pTVar2;
        CommonMessageBox this_01;
        string NIALLLEJJJA;
        string AACDGMKJPIM;
        ChapterStr GStack_c8;

        IAJBENMNGCK = this.GetArrangedChars();
        bVar1 = this.IsValidStart(IAJBENMNGCK, true);
        if (!(bVar1))
        {
            return;
        }
        this_00 = GameInfo.Instance;
        GStack_c8 = this_00.CurrentChapter;
        if ((GStack_c8.mType) == ChapterType.Equipment)
        {
            bVar1 = UIUtilityClass.IsEnoughEquipSlot(GameDefine.EQUIPMENT_TYPE.EQUIP, 0);
            if (!(bVar1))
            {
                this_01 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                NIALLLEJJJA = pTVar2.GetDescription("letter_sys_008");
                AACDGMKJPIM = string.Empty;
                this_01.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (JPJMAICOPIE) =>
                {
                    ActionPack HOEKIKJFBFP;
                    bool bVar1;
                    TableManager this_00;
                    UIManager this_01;

                    if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                    {
                        this_00 = TableManager.Instance;
                        bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                        if (bVar1)
                        {
                            this_01 = UIManager.Instance;
                            this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                            return;
                        }
                        HOEKIKJFBFP = new();
                        UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                    }
                    return;
                });
                return;
            }
            bVar1 = UIUtilityClass.IsEnoughEquipSlot(GameDefine.EQUIPMENT_TYPE.RELIC, 0);
            if (!(bVar1))
            {
                pTVar2 = TableManager.Instance;
                bVar1 = pTVar2.IsBlockedFunctionControl("DungeonEquipHardHide");
                if (!(bVar1))
                {
                    this_01 = CommonMessageBox.Instance;
                    pTVar2 = TableManager.Instance;
                    NIALLLEJJJA = pTVar2.GetDescription("letter_sys_011");
                    AACDGMKJPIM = string.Empty;
                    this_01.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (JPJMAICOPIE) =>
                    {
                        ActionPack HOEKIKJFBFP;
                        bool bVar1;
                        TableManager this_00;
                        UIManager this_01;

                        if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                        {
                            this_00 = TableManager.Instance;
                            bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                            if (bVar1)
                            {
                                this_01 = UIManager.Instance;
                                this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                                return;
                            }
                            HOEKIKJFBFP = new();
                            UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                        }
                        return;
                    });
                    return;
                }
            }
        }
        var pMVar3 = this.GetArrangedChars();
        bVar1 = this.IsSatisfiedLeaderSkill(pMVar3);
        if (bVar1)
        {
            this.InnerStartBattle();
            return;
        }
        this_01 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        NIALLLEJJJA = pTVar2.GetDescription("battleready0062");
        AACDGMKJPIM = string.Empty;
        this_01.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (JPJMAICOPIE) =>
        {
            if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
            {
                this.InnerStartBattle();
                return;
            }
            return;
        });
        return;
    }

    public void InnerStartBattle()
    {
        int iVar1;
        ComplexType HHHAAPFAKPI;
        UserInfo pUVar2;
        List<int> this_00;
        List<CharacterObj> this_01;
        GameInfo pGVar4;
        UIManager this_02;
        UPSceneManager this_03;
        NetworkManager this_04;
        HttpData_StartDungeon this_05;
        UI_Ready_Arrangement_Slot_MyCharacter[,] NHEKCHJJJHP;
        int index;
        FriendRepresentativeObj GStack_560;
        StageStr GStack_448;
        FriendRepresentativeObj GStack_350;
        CharacterObj GStack_120;

        pUVar2 = UserInfo.Instance;
        NHEKCHJJJHP = this.MHDLOBAJGLM;
        var GStack_560_1 = this.mLeader0;
        GStack_120 = GStack_560_1;
        var pMVar3 = base.GetArrangedInfo(NHEKCHJJJHP, GStack_120);
        pUVar2.SaveArrangedChar(pMVar3);
        pUVar2 = UserInfo.Instance;
        var auStack_238 = this.GetArrangedFriendRepObj();
        GStack_350 = auStack_238;
        pUVar2.mFriendRepObj = GStack_350;
        this_00 = new();
        this_01 = this.GetArrangedChars();
        index = 0;
        while (true)
        {
            iVar1 = this_01.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            var auStack_238_1 = this_01[index];
            if ((auStack_238_1.mIsFriendChar) == (false))
            {
                auStack_238_1 = this_01[index];
                this_00.Add(auStack_238_1.mUID);
            }
            index = (index) + (1);
        }
        if ((LocalPlayerData.mSeason2) == (false))
        {
            this_04 = NetworkManager.Instance;
            pGVar4 = GameInfo.Instance;
            GStack_448 = pGVar4.CurrentStage;
            pUVar2 = UserInfo.Instance;
            auStack_238 = pUVar2.mFriendRepObj;
            pUVar2 = UserInfo.Instance;
            GStack_560 = pUVar2.mFriendRepObj;
            this_05 = new(GStack_448.mID, auStack_238.mUser_id, GStack_560.mCharObj.mUID, this_00);
            this_04.SendPacket<HttpData_StartDungeon>(this_05, (IHDIMAPMCNH) =>
            {
                int HHHAAPFAKPI;
                bool bVar2;
                ComplexType HHHAAPFAKPI_00;
                GameObject this_00;
                GameInfo pGVar3;
                UserInfo pUVar4;
                bool uVar7;
                Dictionary<string, object> HHHAAPFAKPI_01;
                UIManager this_01;
                UPSceneManager this_02;

                this_00 = this.GPOHJPHOOCH.gameObject;
                bVar2 = this_00.activeSelf;
                if (bVar2)
                {
                    bVar2 = this.GPOHJPHOOCH.value;
                    if (!(bVar2))
                    {
                        bVar2 = UIUtilityClass.IsValidRepeatStage();
                        if (bVar2)
                        {
                            pGVar3 = GameInfo.Instance;
                            pGVar3.TurnOffRepeatBattle();
                        }
                    }
                    else
                    {
                        pGVar3 = GameInfo.Instance;
                        pGVar3.StartRepeatBattle();
                        pGVar3 = GameInfo.Instance;
                        pGVar3.DiscountRepeatBattle();
                    }
                }
                else
                {
                    bVar2 = UIUtilityClass.IsValidRepeatStage();
                    if (bVar2)
                    {
                        pGVar3 = GameInfo.Instance;
                        pGVar3.TurnOffRepeatBattle();
                    }
                }
                pGVar3 = GameInfo.Instance;
                var auStack_290 = pGVar3.CurrentChapter;
                if ((auStack_290.mType) == ChapterType.NormalBattle)
                {
                    pGVar3 = GameInfo.Instance;
                    auStack_290 = pGVar3.CurrentChapter;
                    HHHAAPFAKPI = auStack_290.mChapter_button;
                    LocalPlayerData.SetData_3(LocalPlayerData.Type.LAST_WORLD_MAP_CHAPTER, HHHAAPFAKPI);
                    pGVar3 = GameInfo.Instance;
                    HHHAAPFAKPI_00 = pGVar3.CurrentComplex;
                    LocalPlayerData.SetData_3(LocalPlayerData.Type.LAST_WORLD_MAP_COMPLEX, (int)HHHAAPFAKPI_00);
                }
                pUVar4 = UserInfo.Instance;
                var auStack_290_1 = pUVar4.mFriendRepObj;
                var auStack_178 = auStack_290_1;
                uVar7 = auStack_178.Equals(new FriendRepresentativeObj());
                if (!uVar7)
                {
                    pUVar4 = UserInfo.Instance;
                    auStack_290_1 = pUVar4.mFriendRepObj;
                    if ((0) < auStack_290_1.mUser_id)
                    {
                        Achievement.Clear(8);
                    }
                }
                bVar2 = IHDIMAPMCNH.ContainsKey("dungeon_stage_info");
                if (!(bVar2))
                {
                    this_01 = UIManager.Instance;
                    this_01.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                    this.EnableBlock(true);
                    this_02 = UPSceneManager.Instance;
                    if ((this_02) != (null))
                    {
                        this_02.ChangeScene(UPSceneManager.SceneType.BattleLoading, false, null);
                        return;
                    }
                    return;
                }
                pGVar3 = GameInfo.Instance;
                HHHAAPFAKPI_01 = IHDIMAPMCNH["dungeon_stage_info"] as Dictionary<string, object>;
                pGVar3.UpdateClearedStage(HHHAAPFAKPI_01);
                this_01 = UIManager.Instance;
                this_01.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                this.EnableBlock(true);
                this_02 = UPSceneManager.Instance;
                if ((this_02) != (null))
                {
                    this_02.ChangeScene(UPSceneManager.SceneType.BattleLoading, false, null);
                    return;
                }
                return;
            }, true);
        }
        else
        {
            pGVar4 = GameInfo.Instance;
            var auStack_238_1 = pGVar4.CurrentChapter;
            if ((auStack_238_1.mType) == ChapterType.NormalBattle)
            {
                pGVar4 = GameInfo.Instance;
                auStack_238_1 = pGVar4.CurrentChapter;
                LocalPlayerData.SetData_3(LocalPlayerData.Type.LAST_WORLD_MAP_CHAPTER, auStack_238_1.mChapter_button);
                pGVar4 = GameInfo.Instance;
                HHHAAPFAKPI = pGVar4.CurrentComplex;
                LocalPlayerData.SetData_3(LocalPlayerData.Type.LAST_WORLD_MAP_COMPLEX, (int)HHHAAPFAKPI);
            }
            this_02 = UIManager.Instance;
            this_02.CreateSubUI(UIManager.eSUB_UI.UI_Block);
            this.EnableBlock(true);
            this_03 = UPSceneManager.Instance;
            this_03.ChangeScene(UPSceneManager.SceneType.BattleLoading, false, null);
        }
        return;
    }

    public void TurnOffRange()
    {
        int iVar1;
        GameObject[,] pGVar3;
        GameObject BGPFPBHEKJL;
        uint uVar4;
        uint uVar5;

        if ((this.CELHOLKNMOJ) != (null))
        {
            this.StopCoroutine(this.CELHOLKNMOJ);
        }
        uVar4 = 0;
        do
        {
            iVar1 = this.GJGLNHFEMCC.GetLength(0);
            if ((iVar1) <= (uVar4))
            {
                return;
            }
            uVar5 = 0;
            while (true)
            {
                iVar1 = this.GJGLNHFEMCC.GetLength(1);
                if ((iVar1) <= (uVar5))
                {
                    break;
                }
                pGVar3 = this.GJGLNHFEMCC;
                BGPFPBHEKJL = pGVar3[uVar4, uVar5];
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                uVar5 = (uVar5) + (1);
            }
            uVar4 = (uVar4) + (1);
        } while (true);
    }

    public void TurnOnRange(int ALDBJDMLJFN, Vector2 POPOPJDMDDO, GameDefine.EDIRECTION NJCBOPDJKFA)
    {
        IEnumerator routine;
        Coroutine pCVar1;
        routine = this.StartTurnOnRange(ALDBJDMLJFN, POPOPJDMDDO, NJCBOPDJKFA);
        pCVar1 = this.StartCoroutine(routine);
        this.CELHOLKNMOJ = pCVar1;
        return;
    }

    protected override void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        GameInfo pGVar1;
        StageStr GStack_148;

        pGVar1 = GameInfo.Instance;
        GStack_148 = pGVar1.CurrentStage;
        if ((GStack_148.mCompulsoryAttackRange) == (0))
        {
            pGVar1 = GameInfo.Instance;
            GStack_148 = pGVar1.CurrentStage;
            this.InitSlot_Normal(KPABBBGBLAP, FGNBLEPEEJI);
        }
        else
        {
            this.InitSlot_CompulsoryAttackRange(KPABBBGBLAP, FGNBLEPEEJI);
        }
        return;
    }

    public void InitSlot_Normal(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        CharacterObj pGVar1;
        bool bVar2;
        UI_Ready_Slot this_00;
        Action<CharacterObj> this_01;
        Action<CharacterObj> this_02;
        bool uVar6;
        TableManager pTVar8;
        TableManager this_03;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        CharacterObj[] pGVar10;
        CharacterObj GStack_2a0;
        CharacterObj GStack_120;

        this_00 = KPABBBGBLAP.GetComponent<UI_Ready_Slot>();
        pGVar10 = this.FKMGCHPHCGI;
        GStack_120 = pGVar10[FGNBLEPEEJI];
        this_01 = this.ClickListSlot;
        this_02 = this.ShowPlayerInfo;
        GStack_2a0 = GStack_120;
        this_00.SetData(GStack_2a0, this_01, this_02);
        var auStack_360 = this_00.mCharObj;
        var auStack_1e0 = auStack_360;
        uVar6 = auStack_1e0.Equals(new CharacterObj());
        if (uVar6)
        {
            return;
        }
        pTVar8 = TableManager.Instance;
        GStack_120 = this_00.mCharObj;
        var auStack_360_1 = pTVar8.GetCharacterTable(GStack_120.mID);
        pGVar1 = this.FNFGNLGLPEC;
        uVar6 = pGVar1.Equals(new CharacterObj());
        if (!uVar6)
        {
            GStack_120 = this_00.mCharObj;
            auStack_360 = GStack_120;
            uVar6 = pGVar1.Equals(auStack_360);
            if (uVar6)
            {
                this_00.SetDimmed(false);
                bVar2 = true;
            }
            else
            {
                this_00.SetDimmed(true);
                bVar2 = false;
            }
        }
        else
        {
            this_00.SetDimmed(false);
            bVar2 = false;
        }
        this_00.SetSelecting(bVar2);
        GStack_120 = this_00.mCharObj;
        if ((GStack_120.mID) != (0))
        {
            pTVar8 = TableManager.Instance;
            this_03 = TableManager.Instance;
            GStack_120 = this_00.mCharObj;
            auStack_360_1 = this_03.GetCharacterTable(GStack_120.mID);
            bVar2 = pTVar8.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_360_1.mCharacterGroupUID);
            if (bVar2)
            {
                this_00.SetDimmed(true);
                this_00.SetSelecting(false);
            }
        }
        auStack_360 = this_00.mCharObj;
        var auStack_4e0 = auStack_360;
        GStack_120 = auStack_4e0;
        x = this.GetArrangedSlot(GStack_120);
        bVar2 = x != null;
        if ((this_00) != (null))
        {
            this_00.SetSelection(bVar2);
            return;
        }
    }

    public void InitSlot_CompulsoryAttackRange(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        CharacterObj pGVar1;
        bool bVar2;
        ECHAR_ATTACK_RANGE_TYPE GVar3;
        UI_Ready_Slot this_00;
        TableManager pTVar9;
        GameInfo this_03;
        TableManager this_04;
        CharacterObj[] pGVar11;

        this_00 = KPABBBGBLAP.GetComponent<UI_Ready_Slot>();
        pGVar11 = this.FKMGCHPHCGI;
        var GStack_458 = pGVar11[FGNBLEPEEJI];
        var GStack_1e0 = GStack_458;
        this_00.SetData(GStack_1e0, this.ClickListSlot, this.ShowPlayerInfo);
        var auStack_2a0 = this_00.mCharObj;
        var auStack_120 = auStack_2a0;
        var uVar7 = auStack_120.Equals(new CharacterObj());
        if (uVar7)
        {
            return;
        }
        pTVar9 = TableManager.Instance;
        auStack_2a0 = this_00.mCharObj;
        var GStack_360 = pTVar9.GetCharacterTable(auStack_2a0.mID);
        pTVar9 = TableManager.Instance;
        GVar3 = pTVar9.GetAttackRangeType(GStack_360.mAttackRangeTableID);
        this_03 = GameInfo.Instance;
        var GStack_458_00 = this_03.CurrentStage;
        if (GVar3 != ((ECHAR_ATTACK_RANGE_TYPE)(GStack_458_00.mCompulsoryAttackRange - 100)))
        {
            this_00.SetBan(true);
            this_00.SetDimmed(false);
            this_00.SetSelecting(false);
            GStack_458 = this_00.mCharObj;
            if ((GStack_458.mID) != (0))
            {
                pTVar9 = TableManager.Instance;
                this_04 = TableManager.Instance;
                GStack_458 = this_00.mCharObj;
                var auStack_2a0_01 = this_04.GetCharacterTable(GStack_458.mID);
                bVar2 = pTVar9.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_2a0_01.mCharacterGroupUID);
                if (bVar2)
                {
                    this_00.SetDimmed(true);
                    this_00.SetSelecting(false);
                }
            }
            auStack_2a0 = this_00.mCharObj;
            var auStack_518_00 = auStack_2a0;
            GStack_458 = auStack_518_00;
            var x_00 = this.GetArrangedSlot(GStack_458);
            bVar2 = x_00 != null;
            this_00.SetSelection(bVar2);
            return;
        }
        pGVar1 = this.FNFGNLGLPEC;
        uVar7 = pGVar1.Equals(new CharacterObj());
        if (!uVar7)
        {
            GStack_458 = this_00.mCharObj;
            auStack_2a0 = GStack_458;
            uVar7 = pGVar1.Equals(auStack_2a0);
            if (!uVar7)
            {
                this_00.SetDimmed(true);
                bVar2 = false;
            }
            else
            {
                this_00.SetDimmed(false);
                bVar2 = true;
            }
        }
        else
        {
            this_00.SetDimmed(false);
            bVar2 = false;
        }
        this_00.SetSelecting(bVar2);
        this_00.SetBan(false);
        GStack_458 = this_00.mCharObj;
        if ((GStack_458.mID) != (0))
        {
            pTVar9 = TableManager.Instance;
            this_04 = TableManager.Instance;
            GStack_458 = this_00.mCharObj;
            var auStack_2a0_01 = this_04.GetCharacterTable(GStack_458.mID);
            bVar2 = pTVar9.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_2a0_01.mCharacterGroupUID);
            if (bVar2)
            {
                this_00.SetDimmed(true);
                this_00.SetSelecting(false);
            }
        }
        auStack_2a0 = this_00.mCharObj;
        var auStack_518 = auStack_2a0;
        GStack_458 = auStack_518;
        var x = this.GetArrangedSlot(GStack_458);
        bVar2 = x != null;
        this_00.SetSelection(bVar2);
        return;
    }

    public List<UI_Ready_Arrangement_Slot_MyCharacter> GetValidCharSlots()
    {
        bool bVar1;
        int iVar2;
        List<UI_Ready_Arrangement_Slot_MyCharacter> this_00;
        bool uVar6;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        uint uVar10;
        uint uVar11;
        long lVar12;
        CharacterObj aEStack_2a0;
        CharacterObj GStack_1e0;
        CharacterObj aEStack_120;

        this_00 = new();
        uVar10 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar10))
            {
                return this_00;
            }
            uVar11 = 0;
            lVar12 = uVar10;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar11))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                x = pUVar8[lVar12, uVar11];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    GStack_1e0 = pUVar8[lVar12, uVar11].mCharObj;
                    aEStack_120 = GStack_1e0;
                    aEStack_2a0 = new();
                    uVar6 = aEStack_120.Equals(aEStack_2a0);
                    if (!uVar6)
                    {
                        pUVar8 = this.MHDLOBAJGLM;
                        this_00.Add(pUVar8[lVar12, uVar11]);
                    }
                }
                uVar11 = (uVar11) + (1);
            }
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public void SetSelectLeaderState()
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar4;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        uint uVar5;
        uint uVar6;

        uVar5 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar5))
            {
                return;
            }
            uVar6 = 0;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar6))
                {
                    break;
                }
                pUVar4 = this.MHDLOBAJGLM;
                x = pUVar4[uVar5, uVar6];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar4 = this.MHDLOBAJGLM;
                    pUVar4[uVar5, uVar6].SetState(UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.WAIT_LEADER);
                }
                uVar6 = (uVar6) + (1);
            }
            uVar5 = (uVar5) + (1);
        } while (true);
    }

    public IEnumerator StartTurnOnRange(int ALDBJDMLJFN, Vector2 POPOPJDMDDO, GameDefine.EDIRECTION NJCBOPDJKFA)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int uVar1;
        int uVar2;
        int iVar3;
        List<Vector2> this_00;
        GameObject[,] pGVar5;
        UI_Ready this_01;
        int index;
        GameObject BGPFPBHEKJL;
        Vector2 VVar10;

        while (true)
        {
            this_01 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_01.TurnOffRange();
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = this_01.GetAttackRanges(ALDBJDMLJFN, POPOPJDMDDO, NJCBOPDJKFA);
                index = 0;
                while (true)
                {
                    iVar3 = this_00.Count;
                    if ((iVar3) <= (index))
                    {
                        HNDLHAEMIJF = this_01.PIKLMHLNAIN;
                        DKPPOLODFOJ = 1;
                        goto _loop;
                    }
                    pGVar5 = this_01.GJGLNHFEMCC;
                    if ((this_00) == (null))
                    {
                        break;
                    }
                    VVar10 = this_00[index];
                    uVar1 = Mathf.FloorToInt(VVar10.x);
                    VVar10 = this_00[index];
                    uVar2 = Mathf.FloorToInt(VVar10.y);
                    BGPFPBHEKJL = pGVar5[uVar1, uVar2];
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    index = (index) + (1);
                }
            _loop:
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public void RemoveCharForTutorial(int LNNEJFGDNIM)
    {
        bool bVar1;
        int iVar2;
        bool uVar6;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter this_00;
        long lVar9;
        uint uVar10;
        uint uVar11;
        CharacterObj GStack_360;
        CharacterObj aEStack_2a0;
        CharacterObj GStack_1e0;
        CharacterObj aEStack_120;

        aEStack_120 = new();
        uVar10 = 0;
        while (true)
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar10))
            {
                break;
            }
            uVar11 = 0;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar11))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                lVar9 = pUVar8.GetLength(1);
                this_00 = pUVar8[uVar10, uVar11];
                bVar1 = this_00 != null;
                if (bVar1)
                {
                    GStack_1e0 = this_00.mCharObj;
                    aEStack_120 = GStack_1e0;
                    aEStack_2a0 = new();
                    uVar6 = aEStack_120.Equals(aEStack_2a0);
                    if (!uVar6)
                    {
                        GStack_1e0 = this_00.mCharObj;
                        if ((GStack_1e0.mID) == (LNNEJFGDNIM))
                        {
                            aEStack_120 = new();
                            GStack_1e0 = new();
                            GStack_360 = GStack_1e0;
                            this_00.SetCharacter(GStack_360);
                            this_00.SetInAttackRange(false);
                        }
                    }
                }
                uVar11 = (uVar11) + (1);
            }
            uVar10 = (uVar10) + (1);
        }
        if ((this.OKANNJAGFLH) != (null))
        {
            this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
            return;
        }
    }

    public override void SetLeader(CharacterObj EANLOPNHBIE)
    {
        UI_Ready_LeaderSlot GHPNMNPENMN;
        UILabel JJDACFGKCKA;
        CharacterObj GStack_f0;

        GHPNMNPENMN = this.HAJCHLCHPKB;
        JJDACFGKCKA = this.LBPNDNABHID;
        GStack_f0 = EANLOPNHBIE;
        this.SetLeaderSlot(GHPNMNPENMN, JJDACFGKCKA, GStack_f0);
        this.UpdateArrangedLeader();
        this.ClearSeletedChar();
        return;
    }

    public override UI_Ready_Arrangement_Slot_MyCharacter GetArrangedSlot(CharacterObj EANLOPNHBIE)
    {
        bool bVar1;
        int iVar2;
        bool uVar6;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        long lVar9;
        long lVar10;
        int uVar11;
        int uVar12;
        CharacterObj auStack_2a0;
        CharacterObj GStack_1e0;
        CharacterObj auStack_120;

        uVar11 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar11))
            {
                return null;
            }
            uVar12 = 0;
            lVar10 = uVar11;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar12))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                x = pUVar8[lVar10, uVar12];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    GStack_1e0 = pUVar8[lVar10, uVar12].mCharObj;
                    auStack_120 = GStack_1e0;
                    auStack_2a0 = EANLOPNHBIE;
                    uVar6 = auStack_120.Equals(auStack_2a0);
                    if (uVar6)
                    {
                        pUVar8 = this.MHDLOBAJGLM;
                        if ((uVar11) < pUVar8.GetLength(0))
                        {
                            lVar9 = pUVar8.GetLength(1);
                            if ((uVar12) < (lVar9))
                            {
                                return pUVar8[lVar10, uVar12];
                            }
                        }
                    }
                }
                uVar12 = (uVar12) + (1);
            }
            uVar11 = (uVar11) + (1);
        } while (true);
    }

    public override void ClearSeletedChar()
    {
        base.ClearSeletedChar();
        this.SetNormalState();
        this.CEJDHGKAMBK = false;
        this.HAJCHLCHPKB.SetEffect(false);
        return;
    }

    public override void ClickListSlot(CharacterObj EANLOPNHBIE)
    {
        CharacterObj pGVar1;
        bool bVar2;
        ECHAR_ATTACK_RANGE_TYPE GVar3;
        int NFCBLLCLGHM;
        GameInfo pGVar4;
        TableManager pTVar5;
        bool uVar8;
        UPTutorialManager this_00;
        TableManager this_01;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        UI_UPGridReuse this_02;
        CharacterObj auStack_380;
        CharacterObj auStack_2c0;
        CharacterTableStr GStack_200;
        StageStr auStack_148;
        CharacterTableStr auStack_148_ch;
        CharacterObj auStack_148_cho;

        pGVar4 = GameInfo.Instance;
        auStack_148 = pGVar4.CurrentStage;
        if ((auStack_148.mCompulsoryAttackRange) != (0))
        {
            pTVar5 = TableManager.Instance;
            GStack_200 = pTVar5.GetCharacterTable(EANLOPNHBIE.mID);
            pTVar5 = TableManager.Instance;
            GVar3 = pTVar5.GetAttackRangeType(GStack_200.mAttackRangeTableID);
            pGVar4 = GameInfo.Instance;
            auStack_148 = pGVar4.CurrentStage;
            if ((int)GVar3 != (auStack_148.mCompulsoryAttackRange - 100))
            {
                this.ShowOverlapPopup_1(UI_Ready_Overlap.eMessageType.FOLLOWING_DUNGEON_DIRECTION);
                return;
            }
        }
        pGVar1 = this.FNFGNLGLPEC;
        uVar8 = pGVar1.Equals(EANLOPNHBIE);
        if (!uVar8)
        {
            if ((EANLOPNHBIE.mID) != (0))
            {
                pTVar5 = TableManager.Instance;
                this_01 = TableManager.Instance;
                auStack_148_ch = this_01.GetCharacterTable(EANLOPNHBIE.mID);
                bVar2 = pTVar5.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_148_ch.mCharacterGroupUID);
                if (bVar2)
                {
                    if ((this.OKANNJAGFLH) != (null))
                    {
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        if ((this.AIEMIIJGOHN) != (null))
                        {
                            this_02 = this.FFGEGLEJKLH;
                            NFCBLLCLGHM = this.AIEMIIJGOHN.Count;
                            this_02.UpdateSlotDatas(NFCBLLCLGHM);
                        }
                        return;
                    }
                    return;
                }
            }
            if ((this.CEJDHGKAMBK) != (false))
            {
                auStack_2c0 = EANLOPNHBIE;
                auStack_148_cho = auStack_2c0;
                x = GetArrangedSlot(auStack_148_cho);
                bVar2 = x != null;
                if (bVar2)
                {
                    auStack_380 = EANLOPNHBIE;
                    auStack_148_cho = auStack_380;
                    SetLeader(auStack_148_cho);
                    if ((this.OKANNJAGFLH) != (null))
                    {
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        if ((this.AIEMIIJGOHN) != (null))
                        {
                            this_02 = this.FFGEGLEJKLH;
                            NFCBLLCLGHM = this.AIEMIIJGOHN.Count;
                            this_02.UpdateSlotDatas(NFCBLLCLGHM);
                        }
                        return;
                    }
                    return;
                }
            }
            this.TurnOffRange();
            this.SetNormalState();
            this.FNFGNLGLPEC = EANLOPNHBIE;
            pGVar1 = this.FNFGNLGLPEC;
            this.SetArrangementState(pGVar1, this.NGKOLNKGODE);
            this.CEJDHGKAMBK = false;
        }
        else
        {
            this_00 = UPTutorialManager.Instance;
            bVar2 = this_00.IsRunning;
            if (!(bVar2))
            {
                this.ClearSeletedChar();
            }
        }
        if ((this.OKANNJAGFLH) != (null))
        {
            this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
            if ((this.AIEMIIJGOHN) != (null))
            {
                this_02 = this.FFGEGLEJKLH;
                NFCBLLCLGHM = this.AIEMIIJGOHN.Count;
                this_02.UpdateSlotDatas(NFCBLLCLGHM);
            }
            return;
        }
    }

    public override void CustomBackFunction()
    {
        this.CustomBackFunction();
        this.ClickBack();
        return;
    }

    public void SetArrangementState(CharacterObj EANLOPNHBIE, bool MKFCAKIMCJO)
    {
        short sVar1;
        bool bVar2;
        bool bVar3;
        int iVar4;
        bool uVar5;
        int iVar6;
        List<CharacterObj> pLVar7;
        GameInfo this_00;
        TableManager pTVar12;
        bool uVar13;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        UI_Ready_Arrangement_Slot_MyCharacter.eSTATE DJGCFHHJPLL;
        CharacterObj PFNNHDEAADG;
        int uVar14;
        int uVar15;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar16;
        UI_Ready_Arrangement_Slot_MyCharacter this_01;
        CharacterObj GStack_4b0;
        CharacterTableStr GStack_3f0;
        StageStr auStack_330;
        CharacterObj GStack_3f0_obj;

        pLVar7 = this.GetArrangedChars();
        iVar4 = pLVar7.Count;
        this_00 = GameInfo.Instance;
        auStack_330 = this_00.CurrentStage;
        GStack_3f0_obj = EANLOPNHBIE;
        pLVar7 = this.GetArrangedChars();
        GStack_4b0 = GStack_3f0_obj;
        PFNNHDEAADG = GStack_4b0;
        bVar2 = this.IsOverlap(PFNNHDEAADG, pLVar7, MKFCAKIMCJO);
        var auStack_5c8 = this.GetArrangedFriendRepObj();
        var auStack_178 = auStack_5c8;
        var auStack_688 = EANLOPNHBIE;
        uVar5 = auStack_178.mCharObj.Equals(auStack_688);
        uVar14 = 0;
        do
        {
            iVar6 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar6) <= (uVar14))
            {
                return;
            }
            uVar15 = 0;
            while (true)
            {
                iVar6 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar6) <= (uVar15))
                {
                    break;
                }
                pUVar16 = this.MHDLOBAJGLM;
                this_01 = pUVar16[uVar14, uVar15];
                bVar3 = this_01 != null;
                if (bVar3)
                {
                    if (bVar2)
                    {
                        pTVar12 = TableManager.Instance;
                        GStack_3f0 = pTVar12.GetCharacterTable(EANLOPNHBIE.mID);
                        sVar1 = GStack_3f0.mCharacterGroupUID;
                        var auStack_5c8_ch = this_01.mCharObj;
                        var auStack_238 = auStack_5c8_ch;
                        var auStack_330_ch = EANLOPNHBIE;
                        uVar13 = auStack_238.Equals(auStack_330_ch);
                        if (!uVar13)
                        {
                            auStack_5c8_ch = this_01.mCharObj;
                            auStack_238 = auStack_5c8_ch;
                            auStack_330_ch = new CharacterObj();
                            uVar13 = auStack_238.Equals(auStack_330_ch);
                            if (!uVar13)
                            {
                                if (uVar5)
                                {
                                    DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.PLACE;
                                } else
                                {
                                    DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX;
                                }
                                this_01.SetState(DJGCFHHJPLL);
                                uVar15 = (uVar15) + (1);
                                continue;
                            }
                            pTVar12 = TableManager.Instance;
                            auStack_5c8_ch = this_01.mCharObj;
                            var auStack_330_tb = pTVar12.GetCharacterTable(auStack_5c8_ch.mID);
                            if (((sVar1) == (auStack_330_tb.mCharacterGroupUID)) || uVar5)
                            {
                                DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE;
                                this_01.SetState(DJGCFHHJPLL);
                            }
                            uVar15 = (uVar15) + (1);
                            continue;
                        }
                        DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.SELECTED;
                    }
                    else
                    {
                        var auStack_5c8_ch = this_01.mCharObj;
                        var auStack_238 = auStack_5c8_ch;
                        var auStack_330_ch = EANLOPNHBIE;
                        uVar13 = auStack_238.Equals(auStack_330_ch);
                        if (uVar13)
                        {
                            DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.SELECTED;
                            this_01.SetState(DJGCFHHJPLL);
                            uVar15 = (uVar15) + (1);
                            continue;
                        }
                        auStack_5c8_ch = this_01.mCharObj;
                        auStack_238 = auStack_5c8_ch;
                        auStack_330_ch = new();
                        uVar13 = auStack_238.Equals(auStack_330_ch);
                        if (!uVar13)
                        {
                            DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE;
                        }
                        else
                        {
                            if ((iVar4) == (auStack_330.mUser_character))
                            {
                                var auStack_748 = EANLOPNHBIE;
                                auStack_5c8_ch = auStack_748;
                                x = GetArrangedSlot(auStack_5c8_ch);
                                bVar3 = x != null;
                                if (!(bVar3))
                                {
                                    uVar15 = (uVar15) + (1);
                                    continue;
                                }
                            }
                            DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.PLACE;
                        }
                    }
                    this_01.SetState(DJGCFHHJPLL);
                }
                uVar15 = (uVar15) + (1);
            }
            uVar14 = (uVar14) + (1);
        } while (true);
    }

    public void ClickListFriendSlot(FriendRepresentativeObj BHKLIOJCGLA)
    {
        bool bVar1;
        CommonMessageBox pCVar2;
        TableManager pTVar3;
        bool uVar6;
        string pSVar8;
        string ppSVar10;

        var aGStack_228 = BHKLIOJCGLA;
        var friendCharObj = BHKLIOJCGLA;
        var pOVar9 = friendCharObj.mCharObj;
        var auStack_2e8 = pOVar9;
        var auStack_110 = auStack_2e8;
        var x = this.GetArrangedSlot(auStack_110);
        bVar1 = x == null;
        if ((bVar1) && this.ExistFriendChar())
        {
            pCVar2 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            ppSVar10 = "battleready0007";
        }
        else
        {
            bVar1 = this.ExistFriendChar();
            if (!(bVar1))
            {
                if ((friendCharObj.mState) == (EFREIND_STATE.FRIENDSHIP))
                {
                    var aGStack_228_00 = pOVar9;
                    uVar6 = this.FNFGNLGLPEC.Equals(aGStack_228_00);
                    if (!uVar6)
                    {
                        pTVar3 = TableManager.Instance;
                        var aGStack_228_01 = pTVar3.GetFriendshipTable(100);
                        var nNeedPoint = aGStack_228_01.mValue;
                        pTVar3 = TableManager.Instance;
                        pSVar8 = pTVar3.GetDescription("battleready0041");
                        pSVar8 = UtilityClass.StrFormat(pSVar8, nNeedPoint);
                        pCVar2 = CommonMessageBox.Instance;
                        if ((pCVar2) != (null))
                        {
                            pCVar2.ShowYesNo(pSVar8, string.Empty, string.Empty, (IHDIMAPMCNH) =>
                            {
                                UserInfo this_00;
                                UserGoodsObj pGVar1;
                                CommonMessageBox this_01;
                                TableManager this_02;
                                string NIALLLEJJJA;

                                if ((IHDIMAPMCNH) == (UI_MessageBox.Action.Yes))
                                {
                                    this_00 = UserInfo.Instance;
                                    pGVar1 = this_00.Goods;
                                    if ((pGVar1.mFriendshipPoint) < (nNeedPoint))
                                    {
                                        this_01 = CommonMessageBox.Instance;
                                        this_02 = TableManager.Instance;
                                        NIALLLEJJJA = this_02.GetDescription("battleready0042");
                                        this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                                        return;
                                    }
                                    this.NGKOLNKGODE = true;
                                    var auStack_1c0 = friendCharObj.mCharObj;
                                    var auStack_100 = auStack_1c0;
                                    this.ClickListSlot(auStack_100);
                                    this.NGKOLNKGODE = false;
                                }
                                return;
                            });
                            return;
                        }
                    }
                }
            }
            if ((friendCharObj.mState) != EFREIND_STATE.DONT_USE)
            {
                this.NGKOLNKGODE = true;
                var auStack_3a8 = pOVar9;
                var aGStack_228_02 = auStack_3a8;
                this.ClickListSlot(aGStack_228_02);
                this.NGKOLNKGODE = false;
                return;
            }
            pCVar2 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            ppSVar10 = "battleready0043";
        }
        pSVar8 = pTVar3.GetDescription(ppSVar10);
        if ((pCVar2) != (null))
        {
            pCVar2.ShowOk(pSVar8, string.Empty, string.Empty, null);
            return;
        }
    }

    public bool ExistFriendChar()
    {
        int iVar1;
        List<CharacterObj> this_00;
        int index;
        CharacterObj GStack_f0;

        this_00 = this.GetArrangedChars();
        index = 0;
        do
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                return false;
            }
            GStack_f0 = this_00[index];
            index = (index) + (1);
        } while ((GStack_f0.mIsFriendChar) == (false));
        return true;
    }

    public void ShowFriendCharInfo(FriendRepresentativeObj BHKLIOJCGLA)
    {
        UIManager this_00;
        UI_Popup_PlayerInfo_Detail this_01;
        List<EquipmentObj> JKPIFMEIOFG;
        CharEquipmentObj GStack_450;
        CharacterObj GStack_420;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo_Detail) as UI_Popup_PlayerInfo_Detail;
        var auStack_160 = BHKLIOJCGLA;
        var auStack_220 = auStack_160.mCharObj;
        JKPIFMEIOFG = BHKLIOJCGLA.mEquipObjs;
        var auStack_338 = BHKLIOJCGLA;
        var uStack_360 = auStack_338.mCharEquipObj;

        GStack_420 = auStack_220;
        GStack_450 = uStack_360;
        this_01.Init(GStack_420, JKPIFMEIOFG, GStack_450);
        return;
    }
}