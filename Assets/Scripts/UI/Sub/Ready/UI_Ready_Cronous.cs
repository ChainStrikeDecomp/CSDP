using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UI_TopInfo;
using static UIManager;
using static UPResourceManager;

[CanBack]
public class UI_Ready_Cronous : Base_UI_Ready
{
    private GameObject[,] GJGLNHFEMCC;
    private UI_Ready_Arrangement_Slot_MyCharacter[,] MHDLOBAJGLM;
    private UI_Ready_Arrangement_Slot_Enemy[,] JMNKMOMEJIJ;
    private UILabel AMMEJJHOBBK;
    private UILabel EGIGBKBLNJF;
    private GameObject PDLFFHLFJDH;
    private Coroutine CELHOLKNMOJ;
    private int PNEMAOGMCHC;
    private GameObject[] HAOJPENAFEE;
    private GameObject LIIBKNKDPID;
    private GameDefine.ChapterType IGILNEJCCIA;
    private GameDefine.CronustowerStr PFGMOMFMBPA;
    private WaitForSeconds PIKLMHLNAIN;
    private UIToggle JIMDPFCDMCA;
    private GameObject AFMPNMILKBJ;
    private UI_Battle_Notification_Repeat FFHHALMAMLF;
    private UIToggle CBIGHHEPDPA;
    private GameObject NKJGEEFBEEG;
    private WaitForSeconds DLOCDCJCBEK;

    public void Init()
    {
        bool bVar2;
        Transform pTVar3;
        GameInfo pGVar4;
        WaveManager this_00;
        TableManager pTVar5;
        UIManager pUVar6;
        UI_Ready_Mouse this_01;
        UIButton pUVar8;
        UILabel pUVar10;
        string pSVar11;
        UIEventTrigger AEGAPEGBCOF;
        Transform pTVar12;
        GameObject pGVar13;
        UI_CommonSort_Character this_02;
        UISprite pUVar14;
        UIButton FAMJCIPKINI;
        List<EventDelegate> pLVar18;
        StageStr GStack_158;

        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Btn_ReleaseAll/Icon");
        UIUtilityClass.SetTextImageSprite_1(pTVar3);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Background/Info_Arrange/Enemy_Original/Boss");
        UIUtilityClass.SetTextImageSprite_1(pTVar3);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("List/Info_UserCharList/Scroll View/Slot/New");
        UIUtilityClass.SetTextImageSprite_1(pTVar3);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("List/Info_FriendCharList/Scroll View/Slot/New");
        UIUtilityClass.SetTextImageSprite_1(pTVar3);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Background/Info_Arrange/MyCharacter_Original/Leader");
        UIUtilityClass.SetTextImageSprite_1(pTVar3);
        pGVar4 = GameInfo.Instance;
        GStack_158 = pGVar4.CurrentStage;
        if ((GStack_158.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
        {
            this_00 = WaveManager.Instance;
            this_00.Init();
        }
        pGVar4 = GameInfo.Instance;
        var GStack_158_00 = pGVar4.CurrentChapter;
        this.IGILNEJCCIA = GStack_158_00.mType;
        if ((GStack_158_00.mType) == ChapterType.Cronous)
        {
            pTVar5 = TableManager.Instance;
            pGVar4 = GameInfo.Instance;
            GStack_158 = pGVar4.CurrentStage;
            var auStack_188 = pTVar5.GetCronustowerInfo(GStack_158.mID);
            this.PFGMOMFMBPA = auStack_188;
        }
        pUVar6 = UIManager.Instance;
        pUVar6.DeleteSubUI(UIManager.eSUB_UI.UI_TopInfo);
        pUVar6 = UIManager.Instance;
        this_01 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Mouse) as UI_Ready_Mouse;
        this_01.Init(this, false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Button_Back");
        pUVar8 = pTVar3.GetComponent<UIButton>();
        pLVar18 = pUVar8.onClick;
        EventDelegate.Set(pLVar18, this.ClickBack);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Dimmed");
        pUVar8 = pTVar3.GetComponent<UIButton>();
        pLVar18 = pUVar8.onClick;
        EventDelegate.Set(pLVar18, this.ClickThis);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Btn_ReleaseAll");
        pUVar8 = pTVar3.GetComponent<UIButton>();
        pLVar18 = pUVar8.onClick;
        EventDelegate.Set(pLVar18, this.DoReleaseAll);
        pTVar3 = pUVar8.transform;
        pTVar3 = pTVar3.Find("Label");
        pUVar10 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar11 = pTVar5.GetDescription("common0020");
        pUVar10.text = pSVar11;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Btn_Auto");
        AEGAPEGBCOF = pTVar3.GetComponent<UIEventTrigger>();
        pLVar18 = AEGAPEGBCOF.onClick;
        EventDelegate.Set(pLVar18, this.DoAutoArrange);
        pTVar3 = AEGAPEGBCOF.transform;
        pTVar3 = pTVar3.Find("Label");
        pUVar10 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar11 = pTVar5.GetDescription("lobby_0016");
        pUVar10.text = pSVar11;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Btn_Reset");
        bVar2 = pTVar3 != null;
        if (bVar2)
        {
            var pUVar8_00 = pTVar3.GetComponent<UIEventTrigger>();
            pLVar18 = pUVar8.onClick;
            EventDelegate.Set(pLVar18, this.DoRearrange);
            pTVar12 = pUVar8.transform;
            pTVar12 = pTVar12.Find("Label");
            pUVar10 = pTVar12.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar11 = pTVar5.GetDescription("battleready0053");
            pUVar10.text = pSVar11;
            pGVar13 = pTVar3.gameObject;
            pGVar13.SetActive(false);
        }
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Btn_Tooltip");
        pGVar13 = pTVar3.gameObject;
        pTVar3 = pGVar13.transform;
        pTVar3 = pTVar3.Find("Label_description");
        pUVar10 = pTVar3.GetComponent<UILabel>();
        this.SetTooltip(AEGAPEGBCOF, null, pGVar13, pUVar10);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("StageFrame/Stage");
        pUVar10 = pTVar3.GetComponent<UILabel>();
        pGVar4 = GameInfo.Instance;
        GStack_158 = pGVar4.CurrentStage;
        pUVar10.text = GStack_158.mStage_NameStr;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("StageFrame/Game Level");
        pGVar13 = pTVar3.gameObject;
        bVar2 = ((this.IGILNEJCCIA) != ChapterType.Event) && ((this.IGILNEJCCIA) != ChapterType.Week);
        UtilityClass.SetActiveSafe(pGVar13, bVar2);
        this.InitStartButton();
        this.InitCharTabs();
        this.InitLeader();
        this.InitCharList("List/Info_UserCharList/Scroll View/Grid");
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("List/Info_UserCharList/Button_Sort@Old01");
        pGVar13 = pTVar3.gameObject;
        pGVar13.SetActive(false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("List/Info_UserCharList/Button_Sort");
        pGVar13 = pTVar3.gameObject;
        this_02 = pGVar13.AddComponent<UI_CommonSort_Character>();
        this_02.Init(this.SetCharList, ECHARACTER_MATERIAL_TYPE.NONE, string.Empty);
        pGVar13 = this_02.gameObject;
        pGVar13.SetActive(true);
        this.InitStageLv();
        this.InitRank();
        this.InitGoalButton();
        this.InitFirstTurn();
        this.InitSideTab();
        this.InitRange();
        this.InitArrangedSlots();
        this.InitLeftInfo();
        this.InitEnemies();
        this.InitCombatPower();
        this.SetCombatPower();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Good_Info/Label-cost");
        pUVar10 = pTVar3.GetComponent<UILabel>();
        this.KCEEOHCFJBA = pUVar10;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Good_Info/Icon");
        pUVar14 = pTVar3.GetComponent<UISprite>();
        this.GEEGEJJPFEB = pUVar14;
        this.SetCurTicket();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("UI_Ready_Cronous_Btn_Guide");
        pGVar13 = pTVar3.gameObject;
        pGVar4 = GameInfo.Instance;
        GStack_158_00 = pGVar4.CurrentChapter;
        if ((GStack_158_00.mType) == ChapterType.Week)
        {
            bVar2 = true;
        }
        else
        {
            pGVar4 = GameInfo.Instance;
            GStack_158_00 = pGVar4.CurrentChapter;
            bVar2 = (GStack_158_00.mType) == ChapterType.Event;
        }
        UtilityClass.SetActiveSafe(pGVar13, bVar2);
        pGVar4 = GameInfo.Instance;
        GStack_158_00 = pGVar4.CurrentChapter;
        if ((GStack_158_00.mType) == ChapterType.Week)
        {
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("UI_Ready_Cronous_Btn_Guide");
            pUVar8 = pTVar3.GetComponent<UIButton>();
            pLVar18 = pUVar8.onClick;
            EventDelegate.Set(pLVar18, () =>
            {
                UIManager this_00;
                UI_Settings_Help this_01;

                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
                this_01.Init(0x29234, false, null);
                return;
            });
        }
        else
        {
            pGVar4 = GameInfo.Instance;
            GStack_158_00 = pGVar4.CurrentChapter;
            if ((GStack_158_00.mType) == ChapterType.Event)
            {
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("UI_Ready_Cronous_Btn_Guide");
                pUVar8 = pTVar3.GetComponent<UIButton>();
                pLVar18 = pUVar8.onClick;
                EventDelegate.Set(pLVar18, () =>
                {
                    UIManager this_00;
                    UI_Settings_Help this_01;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
                    this_01.Init(0x2786c, false, null);
                    return;
                });
            }
        }
        this.InitCronousSeriesBattle();
        this.InitEventRepeatBattle();
        this.InitRageButton();
        pTVar3 = this.LOOBBJGDEEF.Find("UI_Ready_Cronous_Btn_Auto_Battle");
        pTVar12 = this.LOOBBJGDEEF.Find("UI_Dungeon_Week_Btn_Auto_Battle");
        pGVar4 = GameInfo.Instance;
        GStack_158_00 = pGVar4.CurrentChapter;
        if ((GStack_158_00.mType) == ChapterType.Week)
        {
            pGVar13 = pTVar3.gameObject;
            pGVar13.SetActive(false);
        }
        else
        {
            pGVar13 = pTVar12.gameObject;
            pGVar13.SetActive(false);
            pTVar12 = pTVar3;
        }
        FAMJCIPKINI = pTVar12.GetComponent<UIButton>();
        this.InitAutoBattle(FAMJCIPKINI);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Black/Sprite");
        if ((pTVar3) != (null))
        {
            pUVar14 = pTVar3.GetComponent<UISprite>();
            this.ELOEDJOJBCH = pUVar14;
            this.DisableBlock();
            return;
        }
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickBack();
        return;
    }

    public UI_Ready_Cronous()
    {
        GameObject[,] pGVar1;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar2;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar3;
        GameObject[] pGVar4;
        WaitForSeconds pWVar5;

        pGVar1 = new GameObject[5, 7];
        this.GJGLNHFEMCC = pGVar1;
        pUVar2 = new UI_Ready_Arrangement_Slot_MyCharacter[5, 7];
        this.MHDLOBAJGLM = pUVar2;
        pUVar3 = new UI_Ready_Arrangement_Slot_Enemy[5, 7];
        this.JMNKMOMEJIJ = pUVar3;
        pGVar4 = new GameObject[5];
        this.HAOJPENAFEE = pGVar4;
        pWVar5 = new(2.0f);
        this.PIKLMHLNAIN = pWVar5;
        pWVar5 = new(3.0f);
        this.DLOCDCJCBEK = pWVar5;
        return;
    }

    public override void ClearSeletedChar()
    {
        base.ClearSeletedChar();
        this.SetNormalState();
        this.CEJDHGKAMBK = false;
        this.HAJCHLCHPKB.SetEffect(false);
        this.SetCombatPower();
        return;
    }

    public override void ClickListSlot(CharacterObj EANLOPNHBIE)
    {
        CharacterObj pGVar1;
        bool bVar2;
        TableManager pTVar3;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        GameInfo pGVar4;
        TableManager this_01;
        int iVar10;
        int iVar11;
        CharacterObj GStack_440;

        pTVar3 = TableManager.Instance;
        var auStack_200 = pTVar3.GetCharacterTable(EANLOPNHBIE.mID);
        var auStack_108 = auStack_200;
        iVar11 = (int)this.IGILNEJCCIA;
        if ((iVar11) == (8))
        {
            iVar11 = this.PFGMOMFMBPA.mGrade;
            if ((iVar11) == (2))
            {
                iVar10 = EANLOPNHBIE.mCronusHardDie;
                if ((iVar10) == (1))
                {
                    this_00 = CommonMessageBox.Instance;
                    pTVar3 = TableManager.Instance;
                    if ((pTVar3) != (null))
                    {
                        NIALLLEJJJA = pTVar3.GetDescription("cronous_tower_txt_27");
                        if ((this_00) != (null))
                        {
                            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                            return;
                        }
                    }
                }
            }
            else if (iVar11 == 1)
            {
                iVar10 = EANLOPNHBIE.mCronusDie;
                if ((iVar10) == (1))
                {
                    this_00 = CommonMessageBox.Instance;
                    pTVar3 = TableManager.Instance;
                    if ((pTVar3) != (null))
                    {
                        NIALLLEJJJA = pTVar3.GetDescription("cronous_tower_txt_27");
                        if ((this_00) != (null))
                        {
                            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                            return;
                        }
                    }
                }
            }
            pGVar4 = GameInfo.Instance;
            var auStack_200_00 = pGVar4.CurrentStage;
            if ((0) < (auStack_200_00.mBanAttackRangeId))
            {
                pGVar4 = GameInfo.Instance;
                auStack_200_00 = pGVar4.CurrentStage;
                var uVar5 = Inlined.FUN_024e5400(auStack_108.mAttackRangeTableID, auStack_200_00.mBanAttackRangeId);
                if (uVar5)
                {
                    return;
                }
            }
            iVar11 = (int)this.IGILNEJCCIA;
        }
        if (((iVar11) == (10)) && ((EANLOPNHBIE.mAbleToWeekDungeon) == (false)))
        {
            return;
        }
        pGVar1 = this.FNFGNLGLPEC;
        var auStack_200_01 = EANLOPNHBIE;
        var uVar5_00 = pGVar1.Equals(auStack_200_01);
        if (!uVar5_00)
        {
            if ((EANLOPNHBIE.mID) != (0))
            {
                pTVar3 = TableManager.Instance;
                this_01 = TableManager.Instance;
                auStack_200 = this_01.GetCharacterTable(EANLOPNHBIE.mID);
                bVar2 = pTVar3.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_200.mCharacterGroupUID);
                if (bVar2)
                {
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
            }
            if ((this.CEJDHGKAMBK) != (false))
            {
                var auStack_2c0 = EANLOPNHBIE;
                auStack_200_01 = auStack_2c0;
                var x = this.GetArrangedSlot(auStack_200_01);
                bVar2 = x != null;
                if (bVar2)
                {
                    var auStack_380 = EANLOPNHBIE;
                    auStack_200_01 = auStack_380;
                    this.SetLeader(auStack_200_01);
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
            }
            this.TurnOffRange();
            this.SetNormalState();
            this.FNFGNLGLPEC = EANLOPNHBIE;
            pGVar1 = EANLOPNHBIE;
            GStack_440 = EANLOPNHBIE;
            this.SetArrangementState(GStack_440);
            this.CEJDHGKAMBK = false;
        }
        else
        {
            this.ClearSeletedChar();
        }
        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
        return;
    }

    public override UI_Ready_Arrangement_Slot_MyCharacter GetArrangedSlot(CharacterObj EANLOPNHBIE)
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar11;
        int uVar12;

        uVar11 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar11))
            {
                return null;
            }
            uVar12 = 0;
            var lVar10 = uVar11;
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
                    var auStack_120 = pUVar8[lVar10, uVar12]._HJFDJPOFPHH_k__BackingField;
                    var auStack_1e0 = EANLOPNHBIE;
                    var uVar6 = auStack_120.Equals(auStack_1e0);
                    if (uVar6)
                    {
                        pUVar8 = this.MHDLOBAJGLM;
                        return pUVar8[lVar10, uVar12];
                    }
                }
                uVar12 = (uVar12) + (1);
            }
            uVar11 = (uVar11) + (1);
        } while (true);
    }

    protected override void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        int iVar1;

        iVar1 = (int)this.IGILNEJCCIA;
        if ((iVar1) == (0xd))
        {
            this.InitSlot_EventDungeon(KPABBBGBLAP, FGNBLEPEEJI);
            return;
        }
        if ((iVar1) != (10))
        {
            if ((iVar1) == (8))
            {
                this.InitSlot_Cronous(KPABBBGBLAP, FGNBLEPEEJI);
                return;
            }
            return;
        }
        this.InitSlot_WeekDungeon(KPABBBGBLAP, FGNBLEPEEJI);
        return;
    }

    public override void SetCharList(GameDefine.ESORT_ORDER LGEMNOIOBAB, GameDefine.ESORT_DIRECTION NJCBOPDJKFA)
    {
        bool bVar1;
        UserInfo pUVar2;
        CharacterObj[] pGVar3;
        UI_UPGridReuse x;

        x = this.OKANNJAGFLH;
        bVar1 = x != null;
        if (!(bVar1))
        {
            return;
        }
        pUVar2 = UserInfo.Instance;
        pUVar2.SaveSortOrder(LGEMNOIOBAB, ECHARACTER_MATERIAL_TYPE.NONE);
        pUVar2 = UserInfo.Instance;
        pGVar3 = pUVar2.GetSortedChars(LGEMNOIOBAB, NJCBOPDJKFA, true, (this.IGILNEJCCIA) == (ChapterType.Week), null, ELEGEND_CHAR_TYPE.NORMAL);
        pGVar3 = this.GetVaildCharObjs(pGVar3);
        this.FKMGCHPHCGI = pGVar3;
        if ((pGVar3) != (null))
        {
            if ((this.OKANNJAGFLH) != (null))
            {
                this.OKANNJAGFLH.UpdateSlotDatas(pGVar3.Length);
                return;
            }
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

    public void ClickBack()
    {
        bool bVar2;
        eMAIN_UI UVar3;
        UIManager pUVar4;
        UPSceneManager this_00;
        BaseMainUI x;
        UI_Dungeon_Event this_01;
        UI_Cronous this_02;
        UI_TopInfo this_03;
        GameInfo this_04;
        eGOODS[] MKIHBKGJBNC;
        UI_TopInfo.eGOODS UVar6;
        ChapterStr GStack_b8;

        pUVar4 = UIManager.Instance;
        UVar3 = pUVar4.GetCurrentMainUiType();
        if ((UVar3) == (UIManager.eMAIN_UI.UI_Dungeon_Week))
        {
            this_00 = UPSceneManager.Instance;
            this_00.BeginFade(() =>
            {
                bool bVar2;
                UIManager pUVar3;
                BaseMainUI x;
                UI_Dungeon_Week this_00;

                pUVar3 = UIManager.Instance;
                pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Cronous);
                pUVar3 = UIManager.Instance;
                pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Mouse);
                SoundHelper.Play("bg_adventure", 0.0f);
                pUVar3 = UIManager.Instance;
                x = pUVar3.GetCurrentMainUI() as UI_Dungeon_Week;
                bVar2 = x != null;
                if (!(bVar2))
                {
                    return;
                }
                pUVar3 = UIManager.Instance;
                this_00 = pUVar3.GetCurrentMainUI() as UI_Dungeon_Week;
                this_00.Init();
                return;
            }, 0.01f, false, ELOADING_DESCRIPTION_TYPE.NONE);
            return;
        }
        pUVar4 = UIManager.Instance;
        UVar3 = pUVar4.GetCurrentMainUiType();
        if ((UVar3) == (UIManager.eMAIN_UI.UI_Dungeon_Event))
        {
            pUVar4 = UIManager.Instance;
            x = pUVar4.GetCurrentMainUI() as UI_Dungeon_Event;
            bVar2 = x != null;
            if (bVar2)
            {
                pUVar4 = UIManager.Instance;
                this_01 = pUVar4.GetCurrentMainUI() as UI_Dungeon_Event;
                this_01.SetEffect(true);
            }
        }
        pUVar4 = UIManager.Instance;
        this_02 = pUVar4.GetCurrentMainUI() as UI_Cronous;
        bVar2 = this_02 != null;
        if (bVar2)
        {
            this_02.SetParticleObjects(true);
        }
        pUVar4 = UIManager.Instance;
        pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Cronous);
        pUVar4 = UIManager.Instance;
        pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Mouse);
        pUVar4 = UIManager.Instance;
        this_03 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        this_04 = GameInfo.Instance;
        GStack_b8 = this_04.CurrentChapter;
        MKIHBKGJBNC = new UI_TopInfo.eGOODS[1];
        if ((GStack_b8.mType) == ChapterType.Evolution_Material)
        {
            UVar6 = UI_TopInfo.eGOODS.CHALLENGE;
        }
        else
        {
            UVar6 = UI_TopInfo.eGOODS.PVE;
        }
        MKIHBKGJBNC[0] = UVar6;
        this_03.ShowOtherType(MKIHBKGJBNC);
        SoundHelper.Play("bg_adventure", 0.0f);
        return;
    }

    public void InitCharTabs()
    {
        Transform pTVar1;
        UIToggle pUVar2;
        TableManager this_01;
        string LNENGBAHBKI;
        UILabel pUVar3;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Button_tab-myteam");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        GKMEFHBPPKM = pUVar2.onChange;
        EventDelegate.Add(GKMEFHBPPKM, this.ClearSeletedChar);
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("battleready0005");
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Button_tab-myteam/Sprite-toggle/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar3.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Button_tab-myteam/Background/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar3.text = LNENGBAHBKI;
        return;
    }

    public void InitEventRepeatBattle()
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UIToggle pUVar4;
        GameInfo this_00;
        UILabel this_01;
        TableManager this_02;
        string LNENGBAHBKI;
        UIButton pUVar5;
        ChapterStr GStack_b8;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Ready_Cronous_Btn_Repeat");
        pGVar3 = pTVar2.gameObject;
        this.NKJGEEFBEEG = pGVar3;
        pUVar4 = pGVar3.GetComponent<UIToggle>();
        this.CBIGHHEPDPA = pUVar4;
        this_00 = GameInfo.Instance;
        GStack_b8 = this_00.CurrentChapter;
        pGVar3 = this.NKJGEEFBEEG;
        UtilityClass.SetActiveSafe(pGVar3, (GStack_b8.mType) == ChapterType.Event);
        if ((GStack_b8.mType) == ChapterType.Event)
        {
            pUVar4 = this.CBIGHHEPDPA;
            bVar1 = LocalPlayerData.GetBool(LocalPlayerData.Type.REPEAT_BATTLE);
            if (bVar1)
            {
                bVar1 = UIUtilityClass.IsValidRepeatStage();
            }
            else
            {
                bVar1 = false;
            }
            pUVar4.Set(bVar1, true);
            pTVar2 = this.NKJGEEFBEEG.transform;
            pTVar2 = pTVar2.Find("Label");
            this_01 = pTVar2.GetComponent<UILabel>();
            this_02 = TableManager.Instance;
            LNENGBAHBKI = this_02.GetDescription("battleready0064");
            this_01.text = LNENGBAHBKI;
            pUVar5 = this.NKJGEEFBEEG.GetComponent<UIButton>();
            var GKMEFHBPPKM = pUVar5.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                bool bVar2;
                UIManager this_00;
                UI_Result_Repeat_Option this_01;
                CommonMessageBox this_03;
                TableManager pTVar3;
                string NIALLLEJJJA;
                string AHFAENKFOJE;

                bVar2 = this.CBIGHHEPDPA.value;
                if (!(bVar2))
                {
                    return;
                }
                bVar2 = UIUtilityClass.IsValidRepeatStage();
                if (bVar2)
                {
                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_Repeat_Option) as UI_Result_Repeat_Option;
                    this_01.Init(() =>
                    {
                        this.CBIGHHEPDPA.Set(false, true);
                        return;
                    });
                    return;
                }
                this_03 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                NIALLLEJJJA = pTVar3.GetDescription("dungeon_popup_txt_31");
                pTVar3 = TableManager.Instance;
                AHFAENKFOJE = pTVar3.GetDescription("common0003");
                if ((this_03) != (null))
                {
                    this_03.ShowOk(NIALLLEJJJA, string.Empty, AHFAENKFOJE, (UI_MessageBox.Action JPJMAICOPIE) =>
                    {
                        this.CBIGHHEPDPA.Set(false, true);
                        return;
                    });
                    return;
                }
            });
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

    public void InitSideTab()
    {
        int iVar1;
        int iVar2;
        GameInfo pGVar3;
        Transform pTVar4;
        GameObject pGVar5;
        UILabel pUVar6;
        TableManager pTVar7;
        string pSVar8;
        UIToggle this_00;
        string pSVar10;
        int iVar12;
        int iStack_15c;
        StageStr GStack_158;

        pGVar3 = GameInfo.Instance;
        GStack_158 = pGVar3.CurrentStage;
        if ((GStack_158.mWaveID) < (1))
        {
            pGVar3 = GameInfo.Instance;
            GStack_158 = pGVar3.CurrentStage;
            iVar2 = GStack_158.mRoundTableIDList.Count;
            iVar12 = 0;
            do
            {
                iVar1 = (iVar12) + (1);
                pSVar8 = UtilityClass.StrFormat("Background/Round/Tab_Round{0}", iVar1);
                pTVar4 = this.transform;
                pTVar4 = pTVar4.Find(pSVar8);
                pTVar4 = pTVar4.Find("Checkmark/Label");
                pUVar6 = pTVar4.GetComponent<UILabel>();
                pTVar7 = TableManager.Instance;
                pSVar10 = pTVar7.GetDescription("battleready0003");
                iStack_15c = iVar1;
                pSVar10 = UtilityClass.StrFormat(pSVar10, iStack_15c);
                pUVar6.text = pSVar10;
                pTVar4 = this.transform;
                pTVar4 = pTVar4.Find(pSVar8);
                var pOVar11 = pTVar4.GetComponent<UIToggle>();
                var tgRound = pOVar11;
                var nRound = iVar12;
                var GKMEFHBPPKM = tgRound.onChange;
                EventDelegate.Add(GKMEFHBPPKM, () =>
                {
                    bool bVar1;

                    bVar1 = tgRound.value;
                    if (bVar1)
                    {
                        this.SetEnemysByRound(nRound);
                        return;
                    }
                    return;
                });
                if ((iVar2) <= (iVar12))
                {
                    pGVar5 = tgRound.gameObject;
                    UtilityClass.SetActiveSafe(pGVar5, false);
                }
                iVar12 = iVar1;
            } while ((iVar1) != (3));
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Background/Wave");
            pGVar5 = pTVar4.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
        }
        else
        {
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Background/Wave");
            pGVar5 = pTVar4.gameObject;
            UtilityClass.SetActiveSafe(pGVar5, true);
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Background/Wave/Checkmark/Label");
            pUVar6 = pTVar4.GetComponent<UILabel>();
            pTVar7 = TableManager.Instance;
            pSVar8 = pTVar7.GetDescription("battle0044");
            pUVar6.text = pSVar8;
            iVar12 = 1;
            do
            {
                pSVar8 = UtilityClass.StrFormat("Background/Round/Tab_Round{0}", iVar12);
                pTVar4 = this.transform;
                pTVar4 = pTVar4.Find(pSVar8);
                this_00 = pTVar4.GetComponent<UIToggle>();
                pGVar5 = this_00.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, false);
                iVar12 = (iVar12) + (1);
            } while ((iVar12) != (4));
        }
        return;
    }

    public void DoReleaseAll()
    {
        this.ClearCharSlots();
        this.SetLeader(new());
        this.CheckAttackRange();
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
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar6;
        GameObject[,] pGVar7;
        int uVar9;
        int uVar10;
        Vector3 VVar11;
        Vector2 VStack_88;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info_Arrange/Enemy_Original");
        original = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(original, false);
        uVar9 = 0;
        do
        {
            iVar1 = this.JMNKMOMEJIJ.GetLength(0);
            if ((iVar1) <= (uVar9))
            {
                this.SetEnemysByRound(0);
                return;
            }
            uVar10 = 0;
            while (true)
            {
                iVar1 = this.JMNKMOMEJIJ.GetLength(1);
                if ((iVar1) <= (uVar10))
                {
                    break;
                }
                this_00 = Instantiate<GameObject>(original);
                this_01 = this_00.AddComponent<UI_Ready_Arrangement_Slot_Enemy>();
                VStack_88 = new(uVar9, uVar10);
                this_01.Init(VStack_88);
                pTVar2 = this_01.transform;
                pGVar7 = this.GJGLNHFEMCC;
                pTVar4 = pGVar7[uVar9, uVar10].transform;
                pTVar4 = pTVar4.parent;
                pTVar2.parent = pTVar4;
                pTVar2 = this_01.transform;
                VVar11 = Vector3.zero;
                pTVar2.localPosition = VVar11;
                pTVar2 = this_01.transform;
                VVar11 = Vector3.one;
                pTVar2.localScale = VVar11;
                pUVar6 = this.JMNKMOMEJIJ;
                pUVar6[uVar9, uVar10] = this_01;
                BGPFPBHEKJL = this_01.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                uVar10 = (uVar10) + (1);
            }
            uVar9 = (uVar9) + (1);
        } while (true);
    }

    public void ClickThis()
    {
        this.ClearSeletedChar();
        return;
    }

    public void DoRearrange()
    {
        List<CharacterObj> pLVar1;

        pLVar1 = this.GetArrangedChars();
        pLVar1 = this.GetSortedCharObjs(pLVar1);
        this.DoArrangeAll(pLVar1);
        return;
    }

    public void InitGoalButton()
    {
        int iVar1;
        Transform pTVar3;
        UIEventTrigger this_00;
        UILabel this_01;
        TableManager pTVar4;
        string pSVar5;
        List<EventDelegate> pLVar8;

        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Btn_Objective");
        this_00 = pTVar3.GetComponent<UIEventTrigger>();
        iVar1 = (int)this.IGILNEJCCIA;
        pTVar3 = this_00.transform;
        pTVar3 = pTVar3.Find("Background/Label");
        this_01 = pTVar3.GetComponent<UILabel>();
        if ((iVar1) == (10))
        {
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("battleready0038");
            this_01.text = pSVar5;
            pLVar8 = this_00.onPress;
            EventDelegate.Set(pLVar8, () =>
            {
                UIManager this_00;
                UI_Goal_Ready_Story this_01;
                Transform this_02;
                Transform value;

                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Story) as UI_Goal_Ready_Story;
                this_01.Init();
                this_01.SetData(false, true);
                this_02 = this_01.transform;
                value = this.transform;
                this_02.parent = value;
                return;
            });
            pLVar8 = this_00.onRelease;
            EventDelegate.Set(pLVar8, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Story);
                return;
            });
        }
        else
        {
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("battleready0039");
            this_01.text = pSVar5;
            pLVar8 = this_00.onPress;
            EventDelegate.Set(pLVar8, () =>
            {
                UIManager this_00;
                UI_Goal_Ready_Dungeon this_01;
                Transform this_02;
                Transform value;

                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Dungeon) as UI_Goal_Ready_Dungeon;
                this_01.Init();
                this_02 = this_01.transform;
                value = this.transform;
                this_02.parent = value;
                return;
            });
            pLVar8 = this_00.onRelease;
            EventDelegate.Set(pLVar8, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Dungeon);
                return;
            });
        }
        return;
    }

    public void InitLeader()
    {
        Transform pTVar1;
        GameObject this_00;
        UI_Ready_LeaderSlot pUVar2;
        UILabel JJDACFGKCKA;
        CharacterObj GStack_f0;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("LeaderSlot");
        this_00 = pTVar1.gameObject;
        pUVar2 = this_00.AddComponent<UI_Ready_LeaderSlot>();
        this.HAJCHLCHPKB = pUVar2;
        pUVar2.Init(eTEAM._1, this.ClickLeaderSlot);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Leader_Info/Label_description");
        JJDACFGKCKA = pTVar1.GetComponent<UILabel>();
        pUVar2 = this.HAJCHLCHPKB;
        this.LBPNDNABHID = JJDACFGKCKA;
        GStack_f0 = new();
        this.SetLeaderSlot(pUVar2, JJDACFGKCKA, GStack_f0);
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
        LNENGBAHBKI = UtilityClass.StrFormat("/{0}", iStack_34);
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
                n = UtilityClass.StrFormat_1("Background/Info_Arrange/Slots/Slots{0}/Slot_{1}/Range", uStack_64, iStack_68);
                pGVar9 = this.GJGLNHFEMCC;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find(n);
                pGVar3 = pTVar2.gameObject;
                var lVar7 = uVar8;
                uVar8 = (uVar8) + (1);
                pGVar9[uVar6, lVar7] = pGVar3;
            }
            uVar6 = (uVar6) + (1);
        } while (true);
    }

    public void InitRank()
    {
        Transform pTVar1;
        UISprite this_00;
        GameInfo this_01;
        GameInfo this_02;
        GameObject BGPFPBHEKJL;
        string ppSVar2;
        DungeonStageObj GStack_160;
        StageStr GStack_128;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Rank/Sprite");
        this_00 = pTVar1.GetComponent<UISprite>();
        this_01 = GameInfo.Instance;
        this_02 = GameInfo.Instance;
        GStack_128 = this_02.CurrentStage;
        GStack_160 = this_01.GetStageInProgress(GStack_128.mID);
        if ((GStack_160.mRank) == BattleRank.S)
        {
            ppSVar2 = "ui_re_rank_s";
        }
        else if (GStack_160.mRank == BattleRank.A)
        {
            ppSVar2 = "ui_re_rank_a";
        }
        else
        {
            if ((GStack_160.mRank) == BattleRank.None)
            {
                pTVar1 = this_00.transform;
                pTVar1 = pTVar1.parent;
                BGPFPBHEKJL = pTVar1.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                UIUtilityClass.SetTextImageSprite(this_00);
                return;
            }
            ppSVar2 = "ui_re_rank_b";
        }
        this_00.spriteName = ppSVar2;
        UIUtilityClass.SetTextImageSprite(this_00);
        return;
    }

    public void UpdateArrangedLeader()
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar9;
        int uVar11;
        int uVar12;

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
                pUVar9 = pUVar8[uVar11, uVar12];
                bVar1 = pUVar9 != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    pUVar9 = pUVar8[uVar11, uVar12];
                    var auStack_120 = pUVar9._HJFDJPOFPHH_k__BackingField;
                    var GStack_1e0 = this.mLeader0;
                    var auStack_2a0 = GStack_1e0;
                    var uVar6 = auStack_120.Equals(auStack_2a0);
                    if (!uVar6)
                    {
                        bVar1 = false;
                    }
                    else
                    {
                        auStack_120 = pUVar9._HJFDJPOFPHH_k__BackingField;
                        uVar6 = auStack_120.Equals(new CharacterObj());
                        if (uVar6)
                        {
                            bVar1 = false;
                        }
                        else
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

    public void TurnOffRange()
    {
        int iVar1;
        GameObject[,] pGVar3;
        GameObject BGPFPBHEKJL;
        int uVar4;
        int uVar5;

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

    public void DoAutoArrange()
    {
        bool bVar1;
        int iVar2;
        UserInfo this_00;
        CharacterObj[] collection;
        List<CharacterObj> pLVar3;
        List<CharacterObj> this_01;
        GameInfo pGVar4;
        TableManager pTVar5;
        TableManager this_02;
        CharacterObj PFNNHDEAADG;
        int iVar7;
        int index;
        CharacterObj GStack_5d0;
        CharacterObj GStack_510;
        CharacterObj GStack_450;

        this_00 = UserInfo.Instance;
        collection = this_00.GetCharObjs();
        pLVar3 = new(collection);
        pLVar3 = this.GetSortedCharObjs(pLVar3);
        this_01 = new();
        index = 0;
        do
        {
            iVar2 = pLVar3.Count;
            if ((iVar2) <= (index))
            {
                this.DoArrangeAll(this_01);
                return;
            }
            iVar2 = this_01.Count;
            pGVar4 = GameInfo.Instance;
            var auStack_210 = pGVar4.CurrentStage;
            if ((auStack_210.mUser_character) <= (iVar2))
            {
                this.DoArrangeAll(this_01);
                return;
            }
            pTVar5 = TableManager.Instance;
            var auStack_210_00 = pLVar3[index];
            var auStack_390 = pTVar5.GetCharacterTable(auStack_210_00.mID);
            var auStack_118 = auStack_390;
            if ((this.IGILNEJCCIA) != ChapterType.Cronous || (auStack_210.mBanAttackRangeId) < (1) || !Inlined.FUN_024e5400(auStack_118.mAttackRangeTableID, auStack_210.mBanAttackRangeId))
            {
                pTVar5 = TableManager.Instance;
                this_02 = TableManager.Instance;
                auStack_210_00 = pLVar3[index];
                auStack_390 = this_02.GetCharacterTable(auStack_210_00.mID);
                bVar1 = pTVar5.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_390.mCharacterGroupUID);
                if (!(bVar1))
                {
                    iVar7 = (int)this.IGILNEJCCIA;
                    if ((iVar7) == (8))
                    {
                        iVar7 = this.PFGMOMFMBPA.mGrade;
                        if ((iVar7) == (1))
                        {
                            auStack_210_00 = pLVar3[index];
                            if ((auStack_210_00.mCronusDie) == (1))
                            {
                                iVar7 = (int)this.IGILNEJCCIA;
                                if ((iVar7) != (8))
                                {
                                    if ((iVar7) == (10))
                                    {
                                        auStack_210_00 = pLVar3[index];
                                        if ((auStack_210_00.mAbleToWeekDungeon) != (false))
                                        {
                                            auStack_210_00 = pLVar3[index];
                                            GStack_510 = auStack_210_00;
                                            PFNNHDEAADG = GStack_510;
                                            bVar1 = this.IsOverlap(PFNNHDEAADG, this_01, false);
                                            if (!(bVar1))
                                            {
                                                auStack_210_00 = pLVar3[index];
                                                this_01.Add(auStack_210_00);
                                            }
                                            index = (index) + (1);
                                            continue;
                                        }
                                        iVar7 = (int)this.IGILNEJCCIA;
                                    }
                                    if ((iVar7) != (0xd))
                                    {
                                        index = (index) + (1);
                                        continue;
                                    }
                                    auStack_210_00 = pLVar3[index];
                                    GStack_5d0 = auStack_210_00;
                                    PFNNHDEAADG = GStack_5d0;
                                    bVar1 = this.IsOverlap(PFNNHDEAADG, this_01, false);
                                    if (!(bVar1))
                                    {
                                        auStack_210_00 = pLVar3[index];
                                        this_01.Add(auStack_210_00);
                                    }
                                    index = (index) + (1);
                                    continue;
                                }
                                iVar7 = this.PFGMOMFMBPA.mGrade;
                                if ((iVar7) != (2))
                                {
                                    index = (index) + (1);
                                    continue;
                                }
                                auStack_210_00 = pLVar3[index];
                                if ((auStack_210_00.mCronusHardDie) == (1))
                                {
                                    iVar7 = (int)this.IGILNEJCCIA;
                                    if ((iVar7) == (10))
                                    {
                                        auStack_210_00 = pLVar3[index];
                                        if ((auStack_210_00.mAbleToWeekDungeon) != (false))
                                        {
                                            auStack_210_00 = pLVar3[index];
                                            GStack_510 = auStack_210_00;
                                            PFNNHDEAADG = GStack_510;
                                            bVar1 = this.IsOverlap(PFNNHDEAADG, this_01, false);
                                            if (!(bVar1))
                                            {
                                                auStack_210_00 = pLVar3[index];
                                                this_01.Add(auStack_210_00);
                                            }
                                            index = (index) + (1);
                                            continue;
                                        }
                                        iVar7 = (int)this.IGILNEJCCIA;
                                    }
                                    if ((iVar7) != (0xd))
                                    {
                                        index = (index) + (1);
                                        continue;
                                    }
                                    auStack_210_00 = pLVar3[index];
                                    GStack_5d0 = auStack_210_00;
                                    PFNNHDEAADG = GStack_5d0;
                                    bVar1 = this.IsOverlap(PFNNHDEAADG, this_01, false);
                                    if (!(bVar1))
                                    {
                                        auStack_210_00 = pLVar3[index];
                                        this_01.Add(auStack_210_00);
                                    }
                                    index = (index) + (1);
                                    continue;
                                }
                                auStack_210_00 = pLVar3[index];
                                GStack_450 = auStack_210_00;
                                PFNNHDEAADG = GStack_450;
                            }
                            else
                            {
                                auStack_210_00 = pLVar3[index];
                                var GStack_2d0 = auStack_210_00;
                                PFNNHDEAADG = GStack_2d0;
                            }
                        }
                        else
                        {
                            if ((iVar7) != (2))
                            {
                                index = (index) + (1);
                                continue;
                            }
                            auStack_210_00 = pLVar3[index];
                            if ((auStack_210_00.mCronusHardDie) == (1))
                            {
                                iVar7 = (int)this.IGILNEJCCIA;
                                if ((iVar7) == (10))
                                {
                                    auStack_210_00 = pLVar3[index];
                                    if ((auStack_210_00.mAbleToWeekDungeon) != (false))
                                    {
                                        auStack_210_00 = pLVar3[index];
                                        GStack_510 = auStack_210_00;
                                        PFNNHDEAADG = GStack_510;
                                        bVar1 = this.IsOverlap(PFNNHDEAADG, this_01, false);
                                        if (!(bVar1))
                                        {
                                            auStack_210_00 = pLVar3[index];
                                            this_01.Add(auStack_210_00);
                                        }
                                        index = (index) + (1);
                                        continue;
                                    }
                                    iVar7 = (int)this.IGILNEJCCIA;
                                }
                                if ((iVar7) != (0xd))
                                {
                                    index = (index) + (1);
                                    continue;
                                }
                                auStack_210_00 = pLVar3[index];
                                GStack_5d0 = auStack_210_00;
                                PFNNHDEAADG = GStack_5d0;
                                bVar1 = this.IsOverlap(PFNNHDEAADG, this_01, false);
                                if (!(bVar1))
                                {
                                    auStack_210_00 = pLVar3[index];
                                    this_01.Add(auStack_210_00);
                                }
                                index = (index) + (1);
                                continue;
                            }
                            auStack_210_00 = pLVar3[index];
                            GStack_450 = auStack_210_00;
                            PFNNHDEAADG = GStack_450;
                        }
                    }
                    else
                    {
                        if ((iVar7) == (10))
                        {
                            auStack_210_00 = pLVar3[index];
                            if ((auStack_210_00.mAbleToWeekDungeon) != (false))
                            {
                                auStack_210_00 = pLVar3[index];
                                GStack_510 = auStack_210_00;
                                PFNNHDEAADG = GStack_510;
                                bVar1 = this.IsOverlap(PFNNHDEAADG, this_01, false);
                                if (!(bVar1))
                                {
                                    auStack_210_00 = pLVar3[index];
                                    this_01.Add(auStack_210_00);
                                }
                                index = (index) + (1);
                                continue;
                            }
                            iVar7 = (int)this.IGILNEJCCIA;
                        }
                        if ((iVar7) != (0xd))
                        {
                            index = (index) + (1);
                            continue;
                        }
                        auStack_210_00 = pLVar3[index];
                        GStack_5d0 = auStack_210_00;
                        PFNNHDEAADG = GStack_5d0;
                    }
                    bVar1 = this.IsOverlap(PFNNHDEAADG, this_01, false);
                    if (!(bVar1))
                    {
                        auStack_210_00 = pLVar3[index];
                        this_01.Add(auStack_210_00);
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public void InitCronousSeriesBattle()
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UIToggle pUVar4;
        GameInfo pGVar5;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        UIButton pUVar6;
        UI_Battle_Notification_Repeat this_03;
        IEnumerator routine;
        ChapterStr GStack_c8;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Repeat_Cronous");
        pGVar3 = pTVar2.gameObject;
        this.AFMPNMILKBJ = pGVar3;
        pUVar4 = pGVar3.GetComponent<UIToggle>();
        this.JIMDPFCDMCA = pUVar4;
        pGVar5 = GameInfo.Instance;
        GStack_c8 = pGVar5.CurrentChapter;
        if ((GStack_c8.mType) == ChapterType.Cronous)
        {
            bVar1 = (this.PFGMOMFMBPA.mIsHidden) == (0);
        }
        else
        {
            bVar1 = false;
        }
        pGVar3 = this.AFMPNMILKBJ;
        UtilityClass.SetActiveSafe(pGVar3, bVar1);
        if (bVar1)
        {
            pUVar4 = this.JIMDPFCDMCA;
            bVar1 = LocalPlayerData.GetBool(LocalPlayerData.Type.CRONUS_SERIES_BATTLE);
            if (bVar1)
            {
                bVar1 = UIUtilityClass.IsValidCronousSeriesBattle(0);
            }
            else
            {
                bVar1 = false;
            }
            pUVar4.Set(bVar1, true);
            pTVar2 = this.AFMPNMILKBJ.transform;
            pTVar2 = pTVar2.Find("Label");
            this_00 = pTVar2.GetComponent<UILabel>();
            this_01 = TableManager.Instance;
            LNENGBAHBKI = this_01.GetDescription("continuous_battle_01");
            this_00.text = LNENGBAHBKI;
            pUVar6 = this.AFMPNMILKBJ.GetComponent<UIButton>();
            var GKMEFHBPPKM = pUVar6.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                bool bVar2;
                CommonMessageBox pCVar3;
                TableManager pTVar4;
                string pSVar5;
                string pSVar6;
                string pSVar7;

                bVar2 = this.JIMDPFCDMCA.value;
                if (!(bVar2))
                {
                    return;
                }
                bVar2 = UIUtilityClass.IsValidCronousSeriesBattle(0);
                if (bVar2)
                {
                    pCVar3 = CommonMessageBox.Instance;
                    pTVar4 = TableManager.Instance;
                    pSVar5 = pTVar4.GetDescription("continuous_battle_02");
                    pTVar4 = TableManager.Instance;
                    pSVar6 = pTVar4.GetDescription("continuous_battle_03");
                    pTVar4 = TableManager.Instance;
                    pSVar7 = pTVar4.GetDescription("common0003");
                    pCVar3.ShowYesNo(pSVar5, pSVar6, pSVar7, (UI_MessageBox.Action JPJMAICOPIE) =>
                    {
                        if ((JPJMAICOPIE) != (UI_MessageBox.Action.OKorNO))
                        {
                            return;
                        }
                        this.JIMDPFCDMCA.Set(false, true);
                        return;
                    });
                    return;
                }
                pCVar3 = CommonMessageBox.Instance;
                pTVar4 = TableManager.Instance;
                pSVar5 = pTVar4.GetDescription("continuous_battle_04");
                pTVar4 = TableManager.Instance;
                pSVar6 = pTVar4.GetDescription("continuous_battle_05");
                pTVar4 = TableManager.Instance;
                pSVar7 = pTVar4.GetDescription("common0003");
                pCVar3.ShowOk(pSVar5, pSVar6, pSVar7, (UI_MessageBox.Action JPJMAICOPIE) =>
                {
                    this.JIMDPFCDMCA.Set(false, true);
                    return;
                });
                return;
            });
            pGVar5 = GameInfo.Instance;
            bVar1 = pGVar5.IsEnableCronusSeriesBattleNext();
            if (!(bVar1))
            {
                pGVar5 = GameInfo.Instance;
                bVar1 = pGVar5.IsPlayingCronusSeriesBattle();
                if (bVar1)
                {
                    pGVar5 = GameInfo.Instance;
                    pGVar5.ShowCronousSeriesBattleReward();
                }
            }
            pGVar5 = GameInfo.Instance;
            bVar1 = pGVar5.IsPlayingCronusSeriesBattle();
            if (bVar1)
            {
                this.DoAutoArrange();
                bVar1 = UIUtilityClass.IsValidCronousSeriesBattle(0);
                if (!(bVar1))
                {
                    this.FFHHALMAMLF.TurnOffCronousSeriesBattle();
                }
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("UI_Ready_Cronous_Notification_Repeat");
                pGVar3 = pTVar2.gameObject;
                this_03 = pGVar3.AddComponent<UI_Battle_Notification_Repeat>();
                this.FFHHALMAMLF = this_03;
                this_03.InitCronousSeries(true);
                this.FFHHALMAMLF.SetDepth(0x3e9);
                pGVar3 = this.FFHHALMAMLF.gameObject;
                pGVar5 = GameInfo.Instance;
                bVar1 = pGVar5.IsPlayingCronusSeriesBattle();
                UtilityClass.SetActiveSafe(pGVar3, bVar1);
                routine = this.StartDelayedSeriesBattle();
                this.StartCoroutine(routine);
            }
        }
        return;
    }

    public void InitSlot_Cronous(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        CharacterObj pGVar1;
        bool bVar2;
        UI_Ready_Slot this_00;
        TableManager pTVar8;
        GameInfo pGVar9;
        TableManager this_03;
        int iVar10;
        CharacterObj[] pGVar12;

        this_00 = KPABBBGBLAP.GetComponent<UI_Ready_Slot>();
        pGVar12 = this.FKMGCHPHCGI;
        var GStack_510 = pGVar12[FGNBLEPEEJI];
        var GStack_298 = GStack_510;
        this_00.SetData(GStack_298, this.ClickListSlot, this.ShowPlayerInfo);
        var auStack_358 = this_00.mCharObj;
        var auStack_120 = auStack_358;
        var uVar6 = auStack_120.Equals(new CharacterObj());
        if (uVar6)
        {
            return;
        }
        pTVar8 = TableManager.Instance;
        GStack_510 = this_00.mCharObj;
        var auStack_1d8 = pTVar8.GetCharacterTable(GStack_510.mID);
        iVar10 = this.PFGMOMFMBPA.mGrade;
        if ((iVar10) == (1))
        {
            GStack_510 = this_00.mCharObj;
            if ((GStack_510.mCronusDie) != (1))
            {
                iVar10 = this.PFGMOMFMBPA.mGrade;
                if ((iVar10) == (2) && (this_00.mCharObj.mCronusHardDie) == (1))
                {
                    bVar2 = true;
                    this_00.SetDie(bVar2);
                    this_00.SetDimmed(false);
                    bVar2 = false;
                }
                else
                {
                    pGVar9 = GameInfo.Instance;
                    var GStack_510_00 = pGVar9.CurrentStage;
                    if ((0) < (GStack_510_00.mBanAttackRangeId))
                    {
                        pGVar9 = GameInfo.Instance;
                        GStack_510_00 = pGVar9.CurrentStage;
                        uVar6 = Inlined.FUN_024e5400(auStack_1d8.mAttackRangeTableID, GStack_510_00.mBanAttackRangeId);
                        if (uVar6)
                        {
                            this_00.SetDie(false);
                            this_00.SetDimmed(false);
                            this_00.SetSelecting(false);
                            bVar2 = true;
                            this_00.SetBan(bVar2);
                            GStack_510 = this_00.mCharObj;
                            if ((GStack_510.mID) != (0))
                            {
                                pTVar8 = TableManager.Instance;
                                this_03 = TableManager.Instance;
                                GStack_510 = this_00.mCharObj;
                                var auStack_358_00 = this_03.GetCharacterTable(GStack_510.mID);
                                bVar2 = pTVar8.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_358_00.mCharacterGroupUID);
                                if (bVar2)
                                {
                                    this_00.SetDimmed(true);
                                    this_00.SetSelecting(false);
                                }
                            }
                            auStack_358 = this_00.mCharObj;
                            var auStack_5d0_00 = auStack_358;
                            GStack_510 = auStack_5d0_00;
                            var x_00 = this.GetArrangedSlot(GStack_510);
                            bVar2 = x_00 != null;
                            this_00.SetSelection(bVar2);
                            return;
                        }
                    }
                    pGVar1 = this.FNFGNLGLPEC;
                    uVar6 = pGVar1.Equals(new CharacterObj());
                    if (uVar6)
                    {
                        bVar2 = false;
                        this_00.SetDie(bVar2);
                        this_00.SetDimmed(false);
                        bVar2 = false;
                    }
                    else
                    {
                        GStack_510 = this_00.mCharObj;
                        auStack_358 = GStack_510;
                        uVar6 = pGVar1.Equals(auStack_358);
                        this_00.SetDie(false);
                        if (!uVar6)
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
                }
            }
            else
            {
                bVar2 = true;
                this_00.SetDie(bVar2);
                this_00.SetDimmed(false);
                bVar2 = false;
            }
        }
        else
        {
            if ((iVar10) == (2) && (this_00.mCharObj.mCronusHardDie) == (1))
            {
                bVar2 = true;
                this_00.SetDie(bVar2);
                this_00.SetDimmed(false);
                bVar2 = false;
            }
            else
            {
                pGVar9 = GameInfo.Instance;
                var GStack_510_00 = pGVar9.CurrentStage;
                if ((0) < (GStack_510_00.mBanAttackRangeId))
                {
                    pGVar9 = GameInfo.Instance;
                    GStack_510_00 = pGVar9.CurrentStage;
                    uVar6 = Inlined.FUN_024e5400(auStack_1d8.mAttackRangeTableID, GStack_510_00.mBanAttackRangeId);
                    if (uVar6)
                    {
                        this_00.SetDie(false);
                        this_00.SetDimmed(false);
                        this_00.SetSelecting(false);
                        bVar2 = true;
                        this_00.SetBan(bVar2);
                        GStack_510 = this_00.mCharObj;
                        if ((GStack_510.mID) != (0))
                        {
                            pTVar8 = TableManager.Instance;
                            this_03 = TableManager.Instance;
                            GStack_510 = this_00.mCharObj;
                            var auStack_358_00 = this_03.GetCharacterTable(GStack_510.mID);
                            bVar2 = pTVar8.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_358_00.mCharacterGroupUID);
                            if (bVar2)
                            {
                                this_00.SetDimmed(true);
                                this_00.SetSelecting(false);
                            }
                        }
                        auStack_358 = this_00.mCharObj;
                        var auStack_5d0_00 = auStack_358;
                        GStack_510 = auStack_5d0_00;
                        var x_00 = this.GetArrangedSlot(GStack_510);
                        bVar2 = x_00 != null;
                        this_00.SetSelection(bVar2);
                        return;
                    }
                }
                pGVar1 = this.FNFGNLGLPEC;
                uVar6 = pGVar1.Equals(new CharacterObj());
                if (uVar6)
                {
                    bVar2 = false;
                    this_00.SetDie(bVar2);
                    this_00.SetDimmed(false);
                    bVar2 = false;
                }
                else
                {
                    GStack_510 = this_00.mCharObj;
                    auStack_358 = GStack_510;
                    uVar6 = pGVar1.Equals(auStack_358);
                    this_00.SetDie(false);
                    if (!uVar6)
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
            }
        }
        this_00.SetSelecting(bVar2);
        bVar2 = false;
        this_00.SetBan(bVar2);
        GStack_510 = this_00.mCharObj;
        if ((GStack_510.mID) != (0))
        {
            pTVar8 = TableManager.Instance;
            this_03 = TableManager.Instance;
            GStack_510 = this_00.mCharObj;
            var auStack_358_00 = this_03.GetCharacterTable(GStack_510.mID);
            bVar2 = pTVar8.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_358_00.mCharacterGroupUID);
            if (bVar2)
            {
                this_00.SetDimmed(true);
                this_00.SetSelecting(false);
            }
        }
        auStack_358 = this_00.mCharObj;
        var auStack_5d0 = auStack_358;
        GStack_510 = auStack_5d0;
        var x = this.GetArrangedSlot(GStack_510);
        bVar2 = x != null;
        this_00.SetSelection(bVar2);
        return;
    }

    public void InitSlot_EventDungeon(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        CharacterObj pGVar1;
        bool bVar2;
        UI_Ready_Slot this_00;
        TableManager this_03;
        TableManager this_04;
        CharacterObj[] pGVar9;

        this_00 = KPABBBGBLAP.GetComponent<UI_Ready_Slot>();
        pGVar9 = this.FKMGCHPHCGI;
        var GStack_110 = pGVar9[FGNBLEPEEJI];
        var GStack_290 = GStack_110;
        this_00.SetData(GStack_290, this.ClickListSlot, this.ShowPlayerInfo);
        var auStack_350 = this_00.mCharObj;
        var auStack_1d0 = auStack_350;
        var uVar6 = auStack_1d0.Equals(new CharacterObj());
        if (uVar6)
        {
            return;
        }
        pGVar1 = this.FNFGNLGLPEC;
        uVar6 = pGVar1.Equals(new CharacterObj());
        if (!uVar6)
        {
            GStack_110 = this_00.mCharObj;
            auStack_350 = GStack_110;
            uVar6 = pGVar1.Equals(auStack_350);
            this_00.SetDie(false);
            if (uVar6)
            {
                this_00.SetDimmed(false);
                bVar2 = true;
                this_00.SetSelecting(bVar2);
                this_00.SetBan(false);
                GStack_110 = this_00.mCharObj;
                if ((GStack_110.mID) != (0))
                {
                    this_03 = TableManager.Instance;
                    this_04 = TableManager.Instance;
                    GStack_110 = this_00.mCharObj;
                    var auStack_350_00 = this_04.GetCharacterTable(GStack_110.mID);
                    bVar2 = this_03.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_350_00.mAttackRangeTableID);
                    if (bVar2)
                    {
                        this_00.SetDimmed(true);
                        this_00.SetSelecting(false);
                    }
                }
                auStack_350 = this_00.mCharObj;
                var auStack_4d0_00 = auStack_350;
                GStack_110 = auStack_4d0_00;
                var x_00 = this.GetArrangedSlot(GStack_110);
                bVar2 = x_00 != null;
                this_00.SetSelection(bVar2);
                return;
            }
            this_00.SetDimmed(true);
        }
        else
        {
            this_00.SetDie(false);
            this_00.SetDimmed(false);
        }
        bVar2 = false;
        this_00.SetSelecting(bVar2);
        this_00.SetBan(false);
        GStack_110 = this_00.mCharObj;
        if ((GStack_110.mID) != (0))
        {
            this_03 = TableManager.Instance;
            this_04 = TableManager.Instance;
            GStack_110 = this_00.mCharObj;
            var auStack_350_00 = this_04.GetCharacterTable(GStack_110.mID);
            bVar2 = this_03.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_350_00.mAttackRangeTableID);
            if (bVar2)
            {
                this_00.SetDimmed(true);
                this_00.SetSelecting(false);
            }
        }
        auStack_350 = this_00.mCharObj;
        var auStack_4d0 = auStack_350;
        GStack_110 = auStack_4d0;
        var x = this.GetArrangedSlot(GStack_110);
        bVar2 = x != null;
        this_00.SetSelection(bVar2);
        return;
    }

    public void InitSlot_WeekDungeon(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        CharacterObj pGVar1;
        bool bVar2;
        UI_Ready_Slot this_00;
        TableManager this_03;
        TableManager this_04;
        CharacterObj[] pGVar9;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        CharacterObj auStack_4d0;

        this_00 = KPABBBGBLAP.GetComponent<UI_Ready_Slot>();
        pGVar9 = this.FKMGCHPHCGI;
        var GStack_110 = pGVar9[FGNBLEPEEJI];
        var GStack_290 = GStack_110;
        this_00.SetData(GStack_290, this.ClickListSlot, this.ShowPlayerInfo);
        var auStack_350 = this_00.mCharObj;
        var auStack_1d0 = auStack_350;
        var uVar6 = auStack_1d0.Equals(new CharacterObj());
        if (uVar6)
        {
            return;
        }
        GStack_110 = this_00.mCharObj;
        if ((GStack_110.mAbleToWeekDungeon) == (false))
        {
            this_00.SetDie(false);
            this_00.SetDimmed(false);
            this_00.SetSelecting(false);
            bVar2 = true;
            this_00.SetBan(bVar2);
            GStack_110 = this_00.mCharObj;
            if ((GStack_110.mID) != (0))
            {
                this_03 = TableManager.Instance;
                this_04 = TableManager.Instance;
                GStack_110 = this_00.mCharObj;
                var auStack_350_00 = this_04.GetCharacterTable(GStack_110.mID);
                bVar2 = this_03.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_350_00.mAttackRangeTableID);
                if (bVar2)
                {
                    this_00.SetDimmed(true);
                    this_00.SetSelecting(false);
                }
            }
            auStack_350 = this_00.mCharObj;
            auStack_4d0 = auStack_350;
            GStack_110 = auStack_4d0;
            x = this.GetArrangedSlot(GStack_110);
            bVar2 = x != null;
            this_00.SetSelection(bVar2);
            return;
        }
        pGVar1 = this.FNFGNLGLPEC;
        uVar6 = pGVar1.Equals(new CharacterObj());
        if (!uVar6)
        {
            GStack_110 = this_00.mCharObj;
            auStack_350 = GStack_110;
            uVar6 = pGVar1.Equals(auStack_350);
            this_00.SetDie(false);
            if (!uVar6)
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
            this_00.SetDie(false);
            this_00.SetDimmed(false);
            bVar2 = false;
        }
        this_00.SetSelecting(bVar2);
        bVar2 = false;
        this_00.SetBan(bVar2);
        GStack_110 = this_00.mCharObj;
        if ((GStack_110.mID) != (0))
        {
            this_03 = TableManager.Instance;
            this_04 = TableManager.Instance;
            GStack_110 = this_00.mCharObj;
            var auStack_350_00 = this_04.GetCharacterTable(GStack_110.mID);
            bVar2 = this_03.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_350_00.mAttackRangeTableID);
            if (bVar2)
            {
                this_00.SetDimmed(true);
                this_00.SetSelecting(false);
            }
        }
        auStack_350 = this_00.mCharObj;
        auStack_4d0 = auStack_350;
        GStack_110 = auStack_4d0;
        x = this.GetArrangedSlot(GStack_110);
        bVar2 = x != null;
        this_00.SetSelection(bVar2);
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
        string ppSVar3;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("StageFrame/Game Level/Label");
        this_00 = pTVar2.GetComponent<UILabel>();
        this_01 = GameInfo.Instance;
        GVar1 = this_01.CurrentComplex;
        if ((GVar1) == (ComplexType.HELL))
        {
            this_02 = TableManager.Instance;
            ppSVar3 = "selectstage_0003";
        }
        else if (GVar1 == ComplexType.HARD)
        {
            this_02 = TableManager.Instance;
            ppSVar3 = "selectstage_0002";
        }
        else
        {
            if ((GVar1) != (ComplexType.NORMAL))
            {
                LNENGBAHBKI = string.Empty;
                this_00.text = LNENGBAHBKI;
                return;
            }
            this_02 = TableManager.Instance;
            ppSVar3 = "selectstage_0001";
        }
        LNENGBAHBKI = this_02.GetDescription(ppSVar3);
        this_00.text = LNENGBAHBKI;
        return;
    }

    public void InitStartButton()
    {
        int iVar1;
        CRONUS_GRADE IHPAGGKEFLD;
        Transform pTVar3;
        UIButton pUVar4;
        UISprite this_01;
        GameInfo pGVar5;
        string pSVar6;
        UILabel pUVar7;
        TableManager this_02;
        UIManager this_03;
        UI_Cronous this_04;
        object[] BHHJNHCDMPF;
        List<EventDelegate> GKMEFHBPPKM;
        StageStr GStack_148;

        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Btn_GameStart");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar4.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.StartBattle);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Btn_GameStart/Background/Label-cost/Icon");
        this_01 = pTVar3.GetComponent<UISprite>();
        pGVar5 = GameInfo.Instance;
        GStack_148 = pGVar5.CurrentStage;
        pSVar6 = UIUtilityClass.GetGoodsIcon_Small(GStack_148.mTicket_type);
        this_01.spriteName = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Btn_GameStart/Background/Label");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        pSVar6 = this_02.GetDescription("battleready0035");
        pUVar7.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Btn_GameStart/Background/Label-cost");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        iVar1 = (int)this.IGILNEJCCIA;
        if (((iVar1) != (0xd)) && ((iVar1) != (10)))
        {
            if ((iVar1) != (8))
            {
                return;
            }
            this_03 = UIManager.Instance;
            this_04 = this_03.GetCurrentMainUI() as UI_Cronous;
            IHPAGGKEFLD = this_04.CurrentGrade;
            if ((this.PFGMOMFMBPA.mIsHidden) == (0))
            {
                pGVar5 = GameInfo.Instance;
                var GStack_148_00 = pGVar5.GetCronusRecordData((int)IHPAGGKEFLD);
                if ((this.PFGMOMFMBPA.mFloor) <= (GStack_148_00.mCurrentFloor))
                {
                    BHHJNHCDMPF = Array.Empty<object>();
                    pSVar6 = UtilityClass.StrFormat_6("-0", BHHJNHCDMPF);
                    pUVar7.text = pSVar6;
                    return;
                }
            }
        }
        pSVar6 = UtilityClass.StrFormat("-{0}", UIUtilityClass.GetNeedTicket());
        pUVar7.text = pSVar6;
        return;
    }

    public void SetArrangementState(CharacterObj EANLOPNHBIE)
    {
        bool bVar2;
        bool bVar3;
        int iVar4;
        int iVar5;
        List<CharacterObj> pLVar6;
        GameInfo this_00;
        TableManager pTVar8;
        UI_Ready_Arrangement_Slot_MyCharacter.eSTATE DJGCFHHJPLL;
        int uVar13;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar14;
        UI_Ready_Arrangement_Slot_MyCharacter this_01;
        int uVar18;
        CharacterObj GStack_398;
        CharacterTableStr GStack_2d8;

        pLVar6 = this.GetArrangedChars();
        iVar4 = pLVar6.Count;
        this_00 = GameInfo.Instance;
        var auStack_218 = this_00.CurrentStage;
        pLVar6 = this.GetArrangedChars();
        GStack_398 = EANLOPNHBIE;
        bVar2 = this.IsOverlap(GStack_398, pLVar6, false);
        uVar18 = 0;
        do
        {
            iVar5 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar5) <= (uVar18))
            {
                return;
            }
            uVar13 = 0;
            while (true)
            {
                iVar5 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar5) <= (uVar13))
                {
                    break;
                }
                pUVar14 = this.MHDLOBAJGLM;
                this_01 = pUVar14[uVar18, uVar13];
                bVar3 = this_01 != null;
                if (bVar3)
                {
                    if (bVar2)
                    {
                        pTVar8 = TableManager.Instance;
                        GStack_2d8 = pTVar8.GetCharacterTable(EANLOPNHBIE.mID);
                        var sVar1 = GStack_2d8.mCharacterGroupUID;
                        var auStack_120 = this_01._HJFDJPOFPHH_k__BackingField;
                        var uVar11 = auStack_120.Equals(new CharacterObj());
                        if (!uVar11)
                        {
                            pTVar8 = TableManager.Instance;
                            var auStack_218_00 = pTVar8.GetCharacterTable(this_01._HJFDJPOFPHH_k__BackingField.mID);
                            if ((sVar1) != (auStack_218_00.mCharacterGroupUID))
                            {
                                uVar13 = (uVar13) + (1);
                                continue;
                            }
                            DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE;
                        }
                        else
                        {
                            DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX;
                        }
                    }
                    else
                    {
                        var auStack_120 = this_01._HJFDJPOFPHH_k__BackingField;
                        var uVar11 = auStack_120.Equals(EANLOPNHBIE);
                        if (!uVar11)
                        {
                            auStack_120 = this_01._HJFDJPOFPHH_k__BackingField;
                            uVar11 = auStack_120.Equals(new CharacterObj());
                            if (!uVar11)
                            {
                                DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE;
                            }
                            else
                            {
                                if ((iVar4) == (auStack_218.mUser_character))
                                {
                                    var auStack_458 = EANLOPNHBIE;
                                    var auStack_218_00 = auStack_458;
                                    var x = this.GetArrangedSlot(auStack_218_00);
                                    bVar3 = x != null;
                                    if (!(bVar3))
                                    {
                                        uVar13 = (uVar13) + (1);
                                        continue;
                                    }
                                }
                                DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.PLACE;
                            }
                        }
                        else
                        {
                            DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.SELECTED;
                        }
                    }
                    this_01.SetState(DJGCFHHJPLL);
                }
                uVar13 = (uVar13) + (1);
            }
            uVar18 = (uVar18) + (1);
        } while (true);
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
        int uVar9;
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
                pGVar7 = pGVar8[((int)GVar2) - 1];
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

    public void SetNormalState()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        List<CharacterObj> this_00;
        GameInfo this_01;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar6;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar7;
        int uVar8;
        StageStr GStack_158;

        this_00 = this.GetArrangedChars();
        iVar2 = this_00.Count;
        this_01 = GameInfo.Instance;
        GStack_158 = this_01.CurrentStage;
        uVar7 = 0;
        do
        {
            iVar3 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar3) <= (uVar7))
            {
                this.SetCharacterNumber();
                this.CheckAttackRange();
                if ((this.FKMGCHPHCGI) != (null))
                {
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                }
                this.SetChainSkillState(this.MHDLOBAJGLM, this.JMNKMOMEJIJ);
                return;
            }
            uVar8 = 0;
            while (true)
            {
                iVar3 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar3) <= (uVar8))
                {
                    break;
                }
                pUVar6 = this.MHDLOBAJGLM;
                x = pUVar6[uVar7, uVar8];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar6 = this.MHDLOBAJGLM;
                    pUVar6[uVar7, uVar8].SetState((iVar2) == (GStack_158.mUser_character) ? UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX : UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL);
                }
                uVar8 = (uVar8) + (1);
            }
            uVar7 = (uVar7) + (1);
        } while (true);
    }

    public void InitArrangedSlots()
    {
        float fVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        TableManager pTVar5;
        GameInfo pGVar6;
        Transform pTVar7;
        GameObject original;
        GameObject this_00;
        Transform pTVar8;
        GameObject BGPFPBHEKJL;
        UserInfo pUVar9;
        List<ArrangedChar> pLVar10;
        List<ArrangedChar> this_04;
        TableManager pTVar12;
        int iVar15;
        int iVar16;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar18;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar19;
        UI_Ready_LeaderSlot pUVar20;
        GameObject[,] pGVar21;
        UILabel pUVar23;
        int uVar24;
        int uVar25;
        StageUserPlacementTableStr GVar26;
        Vector3 VVar27;
        CharacterObj GStack_aa8;
        CharacterObj GStack_9e8;
        CharacterObj GStack_928;
        CharacterObj GStack_868;
        CharacterObj GStack_7a8;
        ArrangedChar GStack_6e8;
        CharacterObj GStack_5e0;

        pTVar5 = TableManager.Instance;
        pGVar6 = GameInfo.Instance;
        var auStack_198 = pGVar6.CurrentStage;
        GVar26 = pTVar5.GetStageUserPlacementTable(auStack_198.mUserPlacementTableID);
        pTVar7 = this.transform;
        pTVar7 = pTVar7.Find("Background/Info_Arrange/MyCharacter_Original");
        original = pTVar7.gameObject;
        UtilityClass.SetActiveSafe(original, false);
        uVar25 = 0;
        while (true)
        {
            iVar3 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar3) <= (uVar25))
            {
                break;
            }
            uVar24 = 0;
            while (true)
            {
                iVar3 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar3) <= (uVar24))
                {
                    break;
                }
                var auStack_198_00 = new UPVector2();
                Inlined.FUN_01b28c18(uVar25, uVar24, ref auStack_198_00);
                bVar2 = GVar26.mLocationInfoDictionary.ContainsKey(auStack_198_00);
                if (bVar2)
                {
                    this_00 = GameObject.Instantiate<GameObject>(original);
                    pUVar19 = this_00.AddComponent<UI_Ready_Arrangement_Slot_MyCharacter>();
                    pTVar7 = pUVar19.transform;
                    pGVar21 = this.GJGLNHFEMCC;
                    pTVar8 = pGVar21[uVar25, uVar24].transform;
                    pTVar8 = pTVar8.parent;
                    pTVar7.parent = pTVar8;
                    pTVar7 = pUVar19.transform;
                    VVar27 = Vector3.zero;
                    pTVar7.localPosition = VVar27;
                    pTVar7 = pUVar19.transform;
                    VVar27 = Vector3.one;
                    pTVar7.localScale = VVar27;
                    var auStack_198_01 = new Vector2(uVar25, uVar24);
                    pUVar19.Init(this, auStack_198_01, this.ClickArrangedSlot, this.TurnOnRange, this.TurnOffRange, string.Empty);
                    BGPFPBHEKJL = pUVar19.gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    pUVar18 = this.MHDLOBAJGLM;
                    pUVar18[uVar25, uVar24] = pUVar19;
                }
                uVar24 = (uVar24) + (1);
            }
            uVar25 = (uVar25) + (1);
        }
        pTVar5 = TableManager.Instance;
        bVar2 = pTVar5.IsBlockedFunctionControl("block_cronous_save_arrange");
        if (!(bVar2))
        {
            pGVar6 = GameInfo.Instance;
            var auStack_198_00 = pGVar6.CurrentChapter;
            if ((auStack_198_00.mType) == ChapterType.Event)
            {
                pUVar9 = UserInfo.Instance;
                pLVar10 = pUVar9.LoadArrangedChars(false);
                iVar16 = 0;
                while (true)
                {
                    iVar3 = pLVar10.Count;
                    if ((iVar3) <= (iVar16))
                    {
                        break;
                    }
                    var auStack_198_01 = pLVar10[iVar16];
                    if ((auStack_198_01.mIsFriend) == (false))
                    {
                        auStack_198_01 = pLVar10[iVar16];
                        if ((auStack_198_01.mCharObj.mID) != (0))
                        {
                            pTVar5 = TableManager.Instance;
                            pTVar12 = TableManager.Instance;
                            auStack_198_01 = pLVar10[iVar16];
                            var auStack_358 = pTVar12.GetCharacterTable(auStack_198_01.mCharObj.mID);
                            bVar2 = pTVar5.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_358.mAttackRangeTableID);
                            if (!(bVar2))
                            {
                                pUVar18 = this.MHDLOBAJGLM;
                                auStack_198_01 = pLVar10[iVar16];
                                fVar1 = auStack_198_01.mX;
                                var lVar22 = auStack_198_01.mX;
                                var auStack_358_00 = pLVar10[iVar16];
                                pUVar19 = pUVar18[lVar22, auStack_358_00.mY];
                                var auStack_460 = pLVar10[iVar16];
                                var auStack_520 = auStack_460.mCharObj;
                                GStack_5e0 = auStack_520;
                                pUVar19.SetCharacter(GStack_5e0);
                                GStack_6e8 = pLVar10[iVar16];
                                if ((GStack_6e8.mIsLeader) != (false))
                                {
                                    pUVar20 = this.HAJCHLCHPKB;
                                    pUVar23 = this.LBPNDNABHID;
                                    auStack_198_01 = pLVar10[iVar16];
                                    GStack_7a8 = auStack_198_01.mCharObj;
                                    this.SetLeaderSlot(pUVar20, pUVar23, GStack_7a8);
                                    this.UpdateArrangedLeader();
                                }
                            }
                        }
                    }
                    iVar16 = (iVar16) + (1);
                }
            }
        }
        pGVar6 = GameInfo.Instance;
        var auStack_198_02 = pGVar6.CurrentChapter;
        if ((auStack_198_02.mType) == ChapterType.Cronous)
        {
            pUVar9 = UserInfo.Instance;
            pLVar10 = pUVar9.LoadArrangedChars(false);
            this_04 = new();
            iVar16 = 0;
            while (true)
            {
                iVar3 = pLVar10.Count;
                if ((iVar3) <= (iVar16))
                {
                    break;
                }
                var auStack_198_01 = pLVar10[iVar16];
                if ((auStack_198_01.mIsFriend) == (false))
                {
                    auStack_198_01 = pLVar10[iVar16];
                    if ((auStack_198_01.mCharObj.mID) != (0))
                    {
                        pTVar5 = TableManager.Instance;
                        pTVar12 = TableManager.Instance;
                        auStack_198_01 = pLVar10[iVar16];
                        var auStack_358 = pTVar12.GetCharacterTable(auStack_198_01.mCharObj.mID);
                        bVar2 = pTVar5.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_358.mAttackRangeTableID);
                        if (!(bVar2))
                        {
                            pTVar5 = TableManager.Instance;
                            auStack_198_01 = pLVar10[iVar16];
                            var auStack_460 = pTVar5.GetCharacterTable(auStack_198_01.mCharObj.mID);
                            var auStack_250 = auStack_460;
                            pGVar6 = GameInfo.Instance;
                            var auStack_358_00 = pGVar6.CurrentStage;
                            if ((0) < (auStack_358_00.mBanAttackRangeId))
                            {
                                pGVar6 = GameInfo.Instance;
                                auStack_198 = pGVar6.CurrentStage;
                                var uVar11 = Inlined.FUN_024e5400(auStack_250.mAttackRangeTableID, auStack_198.mBanAttackRangeId);
                                if (uVar11)
                                {
                                    iVar16 = (iVar16) + (1);
                                    continue;
                                }
                            }
                            iVar15 = this.PFGMOMFMBPA.mGrade;
                            if ((iVar15) == (1))
                            {
                                auStack_198_01 = pLVar10[iVar16];
                                if ((auStack_198_01.mCharObj.mCronusDie) == (1))
                                {
                                    iVar16 = (iVar16) + (1);
                                    continue;
                                }
                                iVar15 = this.PFGMOMFMBPA.mGrade;
                            }
                            if ((iVar15) == (2))
                            {
                                auStack_198_01 = pLVar10[iVar16];
                                if ((auStack_198_01.mCharObj.mCronusHardDie) == (1))
                                {
                                    iVar16 = (iVar16) + (1);
                                    continue;
                                }
                            }
                            pUVar18 = this.MHDLOBAJGLM;
                            auStack_198_01 = pLVar10[iVar16];
                            fVar1 = auStack_198_01.mX;
                            var lVar22 = auStack_198_01.mX;
                            var auStack_358_01 = pLVar10[iVar16];
                            pUVar19 = pUVar18[lVar22, auStack_358_01.mY];
                            bVar2 = pUVar19 == null;
                            if (!(bVar2))
                            {
                                auStack_358_01 = pLVar10[iVar16];
                                var auStack_198_03 = auStack_358_01;
                                this_04.Add(auStack_198_03);
                            }
                        }
                    }
                }
                iVar16 = (iVar16) + (1);
            }
            iVar3 = this_04.Count;
            if ((iVar3) != (0))
            {
                iVar3 = this_04.Count;
                iVar4 = pLVar10.Count;
                if ((iVar3) == (iVar4))
                {
                    iVar16 = 0;
                    while (true)
                    {
                        iVar3 = this_04.Count;
                        if ((iVar3) <= (iVar16))
                        {
                            break;
                        }
                        pUVar18 = this.MHDLOBAJGLM;
                        var auStack_198_01 = this_04[iVar16];
                        fVar1 = auStack_198_01.mX;
                        var lVar22 = auStack_198_01.mX;
                        var auStack_358 = this_04[iVar16];
                        pUVar19 = pUVar18[lVar22, auStack_358.mY];
                        bVar2 = pUVar19 == null;
                        if (!(bVar2))
                        {
                            auStack_198_01 = this_04[iVar16];
                            var auStack_460 = auStack_198_01.mCharObj;
                            GStack_868 = auStack_460;
                            pUVar19.SetCharacter(GStack_868);
                            auStack_358 = this_04[iVar16];
                            if ((auStack_358.mIsLeader) != (false))
                            {
                                pUVar20 = this.HAJCHLCHPKB;
                                pUVar23 = this.LBPNDNABHID;
                                auStack_198_01 = this_04[iVar16];
                                GStack_928 = auStack_198_01.mCharObj;
                                this.SetLeaderSlot(pUVar20, pUVar23, GStack_928);
                                this.UpdateArrangedLeader();
                            }
                        }
                        iVar16 = (iVar16) + (1);
                    }
                }
            }
        }
        pGVar6 = GameInfo.Instance;
        var auStack_198_04 = pGVar6.CurrentChapter;
        if ((auStack_198_04.mType) == ChapterType.Week)
        {
            pUVar9 = UserInfo.Instance;
            pLVar10 = pUVar9.LoadArrangedChars(false);
            iVar16 = 0;
            while (true)
            {
                iVar3 = pLVar10.Count;
                if ((iVar3) <= (iVar16))
                {
                    break;
                }
                var auStack_198_01 = pLVar10[iVar16];
                if ((auStack_198_01.mIsFriend) == (false))
                {
                    auStack_198_01 = pLVar10[iVar16];
                    if ((auStack_198_01.mCharObj.mID) != (0))
                    {
                        pTVar5 = TableManager.Instance;
                        pTVar12 = TableManager.Instance;
                        auStack_198_01 = pLVar10[iVar16];
                        var auStack_358 = pTVar12.GetCharacterTable(auStack_198_01.mCharObj.mID);
                        bVar2 = pTVar5.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_358.mAttackRangeTableID);
                        if (!(bVar2))
                        {
                            auStack_198_01 = pLVar10[iVar16];
                            if ((auStack_198_01.mCharObj.mAbleToWeekDungeon) != (false))
                            {
                                pUVar18 = this.MHDLOBAJGLM;
                                auStack_198_01 = pLVar10[iVar16];
                                fVar1 = auStack_198_01.mX;
                                var lVar22 = auStack_198_01.mX;
                                var auStack_358_01 = pLVar10[iVar16];
                                pUVar19 = pUVar18[lVar22, auStack_358_01.mY];
                                bVar2 = pUVar19 == null;
                                if (!(bVar2))
                                {
                                    auStack_198_01 = pLVar10[iVar16];
                                    var auStack_460 = auStack_198_01.mCharObj;
                                    GStack_9e8 = auStack_460;
                                    pUVar19.SetCharacter(GStack_9e8);
                                    auStack_358_01 = pLVar10[iVar16];
                                    if ((auStack_358_01.mIsLeader) != (false))
                                    {
                                        pUVar20 = this.HAJCHLCHPKB;
                                        pUVar23 = this.LBPNDNABHID;
                                        auStack_198_01 = pLVar10[iVar16];
                                        GStack_aa8 = auStack_198_01.mCharObj;
                                        this.SetLeaderSlot(pUVar20, pUVar23, GStack_aa8);
                                        this.UpdateArrangedLeader();
                                    }
                                }
                            }
                        }
                    }
                }
                iVar16 = (iVar16) + (1);
            }
        }
        return;
    }

    public void CheckAttackRange()
    {
        float fVar1;
        float fVar2;
        bool bVar3;
        int iVar4;
        TableManager this_00;
        GameInfo this_01;
        List<Vector2> pLVar5;
        List<UI_Ready_Arrangement_Slot_MyCharacter> this_02;
        UI_Ready_Arrangement_Slot_MyCharacter pDVar6;
        List<CharacterPlacementTableStr> this_03;
        int uVar14;
        int uVar15;
        int iVar16;
        int iVar17;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar18;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar19;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar20;
        UI_Ready_Arrangement_Slot_Enemy this_04;
        PlacementTableStr GVar23;
        Vector2 VVar24;
        Vector2 VVar25;
        CharacterPlacementTableStr GStack_690;
        CharacterPlacementTableStr GStack_518;
        CharacterPlacementTableStr GStack_3a0;
        StageStr GStack_228;

        uVar14 = 0;
        while (true)
        {
            iVar4 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar4) <= (uVar14))
            {
                break;
            }
            uVar15 = 0;
            while (true)
            {
                iVar4 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar4) <= (uVar15))
                {
                    break;
                }
                pUVar18 = this.MHDLOBAJGLM;
                pUVar19 = pUVar18[uVar14, uVar15];
                bVar3 = pUVar19 != null;
                if (bVar3)
                {
                    pUVar18 = this.MHDLOBAJGLM;
                    pUVar18[uVar14, uVar15].SetInAttackRange(false);
                }
                uVar15 = (uVar15) + (1);
            }
            uVar14 = (uVar14) + (1);
        }
        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        iVar4 = this.PNEMAOGMCHC;
        GStack_228 = this_01.CurrentStage;
        GVar23 = this_00.GetPlacementTable(GStack_228, iVar4);
        this_03 = GVar23.mCharacterPlacementList;
        if ((this_03) != (null))
        {
            //Vector2.zero;
            iVar4 = this_03.Count;
            if ((0) < (iVar4))
            {
                iVar16 = 0;
                do
                {
                    GStack_3a0 = this_03[iVar16];
                    fVar2 = GStack_3a0.mStartPositionX;
                    GStack_518 = this_03[iVar16];
                    fVar1 = GStack_518.mStartPositionY;
                    GStack_690 = this_03[iVar16];
                    VVar24.y = fVar1;
                    VVar24.x = fVar2;
                    pLVar5 = this.GetAttackRanges(GStack_690.mCharacterTableID, VVar24, EDIRECTION.DIRECTION_DOWN);
                    iVar17 = 0;
                    while (true)
                    {
                        iVar4 = pLVar5.Count;
                        if ((iVar4) <= (iVar17))
                        {
                            break;
                        }
                        pUVar18 = this.MHDLOBAJGLM;
                        VVar24 = pLVar5[iVar17];
                        VVar25 = pLVar5[iVar17];
                        pUVar19 = pUVar18[(int)VVar24.x, (int)VVar25.y];
                        bVar3 = pUVar19 != null;
                        if (bVar3)
                        {
                            var auStack_130 = pUVar19._HJFDJPOFPHH_k__BackingField;
                            GStack_3a0 = new();
                            var uVar10 = auStack_130.Equals(new CharacterObj());
                            if (!uVar10)
                            {
                                pUVar19.SetInAttackRange(true);
                            }
                        }
                        iVar17 = (iVar17) + (1);
                    }
                    iVar16 = (iVar16) + (1);
                    iVar4 = this_03.Count;
                } while ((iVar16) < (iVar4));
            }
            uVar14 = 0;
            while (true)
            {
                iVar4 = this.JMNKMOMEJIJ.GetLength(0);
                if ((iVar4) <= (uVar14))
                {
                    break;
                }
                uVar15 = 0;
                while (true)
                {
                    iVar4 = this.JMNKMOMEJIJ.GetLength(1);
                    if ((iVar4) <= (uVar15))
                    {
                        break;
                    }
                    pUVar20 = this.JMNKMOMEJIJ;
                    pUVar20[uVar14, uVar15].SetInAttackRange(false);
                    uVar15 = (uVar15) + (1);
                }
                uVar14 = (uVar14) + (1);
            }
            this_02 = this.GetValidCharSlots();
            iVar16 = 0;
            while (true)
            {
                iVar4 = this_02.Count;
                if ((iVar4) <= (iVar16))
                {
                    break;
                }
                pDVar6 = this_02[iVar16];
                iVar4 = pDVar6._HJFDJPOFPHH_k__BackingField.mID;
                pDVar6 = this_02[iVar16];
                pLVar5 = this.GetAttackRanges(iVar4, pDVar6._LDFJLLMAGKE_k__BackingField, EDIRECTION.DIRECTION_UP);
                iVar17 = 0;
                while (true)
                {
                    iVar4 = pLVar5.Count;
                    if ((iVar4) <= (iVar17))
                    {
                        break;
                    }
                    pUVar20 = this.JMNKMOMEJIJ;
                    VVar24 = pLVar5[iVar17];
                    VVar25 = pLVar5[iVar17];
                    this_04 = pUVar20[(int)VVar24.x, (int)VVar25.y];
                    var uVar10 = this_04.EnemyTable.Equals(new CharacterPlacementTableStr());
                    if (!uVar10)
                    {
                        this_04.SetInAttackRange(true);
                    }
                    iVar17 = (iVar17) + (1);
                }
                iVar16 = (iVar16) + (1);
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
        int uVar6;
        int uVar7;
        CharacterObj GStack_1e0;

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
                    GStack_1e0 = new();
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
        int iVar2;
        List<CharacterObj> this_00;
        bool bVar7;
        UI_Ready_LeaderSlot this_01;

        pGVar1 = this.FNFGNLGLPEC;
        var uVar5 = pGVar1.Equals(new CharacterObj());
        if (uVar5)
        {
            this_00 = this.GetArrangedChars();
            iVar2 = this_00.Count;
            if ((0) < (iVar2))
            {
                bVar7 = this.CEJDHGKAMBK;
                this.CEJDHGKAMBK = !bVar7;
                if ((bVar7) == (false))
                {
                    this.ClearSeletedChar();
                    this.SetSelectLeaderState();
                    this_01 = this.HAJCHLCHPKB;
                    bVar7 = true;
                }
                else
                {
                    this.SetNormalState();
                    this_01 = this.HAJCHLCHPKB;
                    bVar7 = false;
                }
                this_01.SetEffect(bVar7);
            }
            return;
        }
        var auStack_1c0 = pGVar1;
        var auStack_100 = auStack_1c0;
        var unaff_x21 = this.GetArrangedSlot(auStack_100);
        // unsure if this is right.
        if (unaff_x21 != null)
        {
            this.SetLeader(unaff_x21.mCharObj);
        }
        return;
    }

    public List<CharacterObj> GetArrangedChars()
    {
        bool bVar1;
        int iVar2;
        List<CharacterObj> this_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar10;
        int uVar11;
        CharacterObj GStack_120;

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
            var lVar12 = uVar10;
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
                    var auStack_1e0 = pUVar8[lVar12, uVar11]._HJFDJPOFPHH_k__BackingField;
                    var uVar6 = auStack_1e0.Equals(new CharacterObj());
                    if (!uVar6)
                    {
                        pUVar8 = this.MHDLOBAJGLM;
                        var auStack_2a0 = pUVar8[lVar12, uVar11]._HJFDJPOFPHH_k__BackingField;
                        GStack_120 = auStack_2a0;
                        this_00.Add(GStack_120);
                    }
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

        iStack_34 = 0;
        this_00 = this.GetArrangedChars();
        iStack_34 = this_00.Count;
        this_02 = this.EGIGBKBLNJF;
        LNENGBAHBKI = Inlined.FUN_024e61d4(iStack_34);
        this_02.text = LNENGBAHBKI;
        iVar1 = iStack_34;
        BGPFPBHEKJL = this.PDLFFHLFJDH;
        this_01 = GameInfo.Instance;
        GStack_130 = this_01.CurrentStage;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) == (GStack_130.mUser_character));
        return;
    }

    public IEnumerator StartDelayedSeriesBattle()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        GameInfo pGVar2;
        GameObject BGPFPBHEKJL;
        WaitForSeconds pWVar3;
        UI_Ready_Cronous this_00;

        while (true)
        {
            this_00 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pGVar2 = GameInfo.Instance;
                bVar1 = pGVar2.IsPlayingCronusSeriesBattle();
                if (bVar1)
                {
                    bVar1 = UIUtilityClass.IsValidCronousSeriesBattle(0);
                    if (!(bVar1))
                    {
                        yield break;
                    }
                    pGVar2 = GameInfo.Instance;
                    bVar1 = pGVar2.IsEnableCronusSeriesBattleNext();
                    if (bVar1)
                    {
                        BGPFPBHEKJL = this_00.FFHHALMAMLF.gameObject;
                        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                        this_00.StartBattle();
                    }
                    else
                    {
                        pGVar2 = GameInfo.Instance;
                        pGVar2.ShowCronousSeriesBattleReward();
                    }
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00) != (null))
                {
                    pWVar3 = this_00.DLOCDCJCBEK;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar3;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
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

    public void ClickArrangedSlot(UI_Ready_Arrangement_Slot_MyCharacter.eSTATE DJGCFHHJPLL, CharacterObj EANLOPNHBIE, Vector2 POPOPJDMDDO)
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter this_00;
        List<CharacterObj> pLVar3;
        IEnumerator routine;
        Coroutine pCVar8;
        CharacterObj pGVar9;
        CharacterObj GStack_650;
        CharacterObj GStack_590;
        CharacterObj GStack_410;
        CharacterObj GStack_350;
        CharacterObj GStack_290;
        CharacterObj GStack_1d0;
        CharacterObj GStack_110;

        switch (DJGCFHHJPLL)
        {
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL:
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX:
                pGVar9 = this.FNFGNLGLPEC;
                GStack_1d0 = pGVar9;
                pLVar3 = this.GetArrangedChars();
                bVar1 = this.IsOverlap(GStack_1d0, pLVar3, false);
                if (bVar1)
                {
                    this.ShowOverlapPopup();
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
                this.FNFGNLGLPEC = EANLOPNHBIE;
                pGVar9 = EANLOPNHBIE;
                var uVar6 = pGVar9.Equals(new CharacterObj());
                if (!uVar6)
                {
                    GStack_290 = EANLOPNHBIE;
                    this.SetArrangementState(GStack_290);
                    routine = this.StartTurnOnRange(EANLOPNHBIE.mID, POPOPJDMDDO, EDIRECTION.DIRECTION_UP);
                    pCVar8 = this.StartCoroutine(routine);
                    this.CELHOLKNMOJ = pCVar8;
                    this.HAJCHLCHPKB.SetEffect(true);
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
                break;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.PLACE:
                GStack_350 = this.FNFGNLGLPEC;
                pGVar9 = GStack_350;
                this.ArrangeCharacter(pGVar9, POPOPJDMDDO, true);
                this.ClearSeletedChar();
                SoundHelper.Play("se_ui_dungeon 02_install", 0.0f);
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE:
                GStack_410 = this.FNFGNLGLPEC;
                pGVar9 = GStack_410;
                this.ArrangeCharacter(pGVar9, POPOPJDMDDO, true);
                this.ClearSeletedChar();
                SoundHelper.Play("se_ui_dungeon 02_install", 0.0f);
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.SELECTED:
                var auStack_4d0 = EANLOPNHBIE;
                GStack_110 = auStack_4d0;
                this_00 = this.GetArrangedSlot(GStack_110);
                GStack_110 = new();
                GStack_590 = GStack_110;
                this_00.SetCharacter(GStack_590);
                this.ClearSeletedChar();
                pLVar3 = this.GetArrangedChars();
                iVar2 = pLVar3.Count;
                if ((iVar2) < (1))
                {
                    GStack_110 = new();
                }
                else
                {
                    GStack_110 = this.mLeader0;
                    GStack_650 = GStack_110;
                    uVar6 = EANLOPNHBIE.Equals(GStack_650);
                    if (!uVar6)
                    {
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    pLVar3 = this.GetArrangedChars();
                    pLVar3 = this.GetSortedCharObjs(pLVar3);
                    GStack_650 = pLVar3[0];
                    var auStack_710 = GStack_650;
                    GStack_110 = auStack_710;
                }
                this.SetLeader(GStack_110);
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.WAIT_LEADER:
                GStack_110 = new();
                uVar6 = EANLOPNHBIE.Equals(new CharacterObj());
                if (!uVar6)
                {
                    var auStack_7d0 = EANLOPNHBIE;
                    this.SetLeader(auStack_7d0);
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
                break;
            default:
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
        }
        this.ClearSeletedChar();
        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
        return;
    }

    public void DoArrangeAll(List<CharacterObj> PHMFKOIKBMB)
    {
        Vector2 VVar1;
        bool bVar3;
        int iVar4;
        List<UI_Ready_Arrangement_Slot_MyCharacter> NPCKEONNFMM;
        List<UI_Ready_Arrangement_Slot_Enemy> this_00;
        List<Vector2> this_01;
        List<CharacterObj> this_02;
        TableManager pTVar7;
        GameInfo this_03;
        int iVar9;
        int index;
        int index_00;
        UI_Ready_Arrangement_Slot_MyCharacter KGJHCLOONOM;
        int iVar12;
        Vector2 rhs;
        int iStack_5d8;
        int iStack_5c4;
        CharacterObj GStack_440;

        iVar4 = PHMFKOIKBMB.Count;
        if ((iVar4) != (0))
        {
            this.DoReleaseAll();
            iVar9 = 0;
            while (true)
            {
                iVar4 = PHMFKOIKBMB.Count;
                if ((iVar4) <= (iVar9))
                {
                    break;
                }
                pTVar7 = TableManager.Instance;
                var auStack_140 = PHMFKOIKBMB[iVar9];
                var auStack_2c0 = pTVar7.GetCharacterTable(auStack_140.mID);
                if ((auStack_2c0.mCharacterStatType) == ECHARACTER_STAT_TYPE.ATTACK)
                {
                    var auStack_200 = PHMFKOIKBMB[iVar9];
                    PHMFKOIKBMB.RemoveAt(iVar9);
                    var auStack_380 = auStack_200;
                    auStack_140 = auStack_380;
                    PHMFKOIKBMB.Insert(0, auStack_140);
                    break;
                }
                iVar9 = (iVar9) + (1);
            }
            NPCKEONNFMM = this.GetClearedSlot();
            this_00 = this.GetEnemySlots();
            iStack_5d8 = 0;
            while (true)
            {
                iVar4 = PHMFKOIKBMB.Count;
                if ((iVar4) <= (iStack_5d8))
                {
                    break;
                }
                iVar4 = NPCKEONNFMM.Count;
                if ((iVar4) == (0))
                {
                    NPCKEONNFMM = this.GetEmptySlots();
                }
                iVar9 = 0;
                KGJHCLOONOM = null;
                iStack_5c4 = 0;
                List<UI_Ready_Arrangement_Slot_Enemy> pMStack_5f8 = null;
                while (true)
                {
                    iVar4 = NPCKEONNFMM.Count;
                    if ((iVar4) <= (iVar9))
                    {
                        break;
                    }
                    var auStack_140_03 = PHMFKOIKBMB[iStack_5d8];
                    iVar4 = auStack_140_03.mID;
                    var pDVar5 = NPCKEONNFMM[iVar9];
                    this_01 = this.GetAttackRanges(iVar4, pDVar5._LDFJLLMAGKE_k__BackingField, EDIRECTION.DIRECTION_UP);
                    var pMVar6 = new List<UI_Ready_Arrangement_Slot_Enemy>();
                    index = 0;
                    iVar12 = 0;
                    while (true)
                    {
                        iVar4 = this_01.Count;
                        if ((iVar4) <= (index))
                        {
                            break;
                        }
                        index_00 = 0;
                        while (true)
                        {
                            iVar4 = this_00.Count;
                            if ((iVar4) <= (index_00))
                            {
                                break;
                            }
                            var pDVar5_00 = this_00[index_00];
                            VVar1 = pDVar5_00._LDFJLLMAGKE_k__BackingField;
                            rhs = this_01[index];
                            bVar3 = VVar1 == rhs;
                            if (bVar3)
                            {
                                iVar12 = (iVar12) + (1);
                                pDVar5_00 = this_00[index_00];
                                pMVar6.Add(pDVar5_00);
                            }
                            index_00 = (index_00) + (1);
                        }
                        index = (index) + (1);
                    }
                    if (((iStack_5c4) == (0)) || ((iStack_5c4) < (iVar12)))
                    {
                        KGJHCLOONOM = NPCKEONNFMM[iVar9];
                        pMStack_5f8 = pMVar6;
                        iStack_5c4 = iVar12;
                    }
                    else if (iStack_5c4 == iVar12)
                    {
                        pDVar5 = NPCKEONNFMM[iVar9];
                        if ((pDVar5._BAOMKGILABH_k__BackingField) < (KGJHCLOONOM._BAOMKGILABH_k__BackingField))
                        {
                            KGJHCLOONOM = NPCKEONNFMM[iVar9];
                            pMStack_5f8 = pMVar6;
                            iStack_5c4 = iVar12;
                        }
                    }
                    iVar9 = (iVar9) + (1);
                }
                var auStack_140 = PHMFKOIKBMB[iStack_5d8];
                VVar1 = KGJHCLOONOM._LDFJLLMAGKE_k__BackingField;
                GStack_440 = auStack_140;
                this.ArrangeCharacter(GStack_440, VVar1, false);
                bVar3 = NPCKEONNFMM.Remove(KGJHCLOONOM);
                this.RemoveBetweenSlots(NPCKEONNFMM, KGJHCLOONOM, pMStack_5f8);
                iStack_5d8 = (iStack_5d8) + (1);
            }
            this_02 = new();
            iVar9 = 0;
            while (true)
            {
                iVar4 = PHMFKOIKBMB.Count;
                if ((iVar4) <= (iVar9))
                {
                    break;
                }
                pTVar7 = TableManager.Instance;
                var auStack_140 = PHMFKOIKBMB[iVar9];
                var auStack_2c0 = pTVar7.GetCharacterTable(auStack_140.mID);
                iVar12 = auStack_2c0.mLeaderSkillTableID;
                if ((auStack_2c0.mLeaderSkillTableID) != (0))
                {
                    pTVar7 = TableManager.Instance;
                    var auStack_140_00 = pTVar7.GetSkillTable(iVar12);
                    var uVar2 = auStack_140_00.mLeaderSkillActiveChapterTypeEnum;
                    if ((auStack_140_00.mIsLeaderSkill) != (false))
                    {
                        if ((auStack_140_00.mLeaderSkillActiveChapterTypeEnum) != (0))
                        {
                            this_03 = GameInfo.Instance;
                            var auStack_140_01 = this_03.CurrentChapter;
                            if ((uVar2) != (auStack_140_01.mLeaderSkillChapterTypeEnum))
                            {
                                iVar9 = (iVar9) + (1);
                                continue;
                            }
                        }
                        auStack_140 = PHMFKOIKBMB[iVar9];
                        this_02.Add(auStack_140);
                    }
                }
                iVar9 = (iVar9) + (1);
            }
            iVar4 = this_02.Count;
            if ((iVar4) == (0))
            {
                var auStack_2c0 = PHMFKOIKBMB[0];
                var auStack_500 = auStack_2c0;
                this.SetLeader(auStack_500);
            }
            else
            {
                var auStack_2c0 = this.GetCharObj_Leader(this_02);
                var auStack_5c0 = auStack_2c0;
                this.SetLeader(auStack_5c0);
            }
            this.ClearSeletedChar();
            SoundHelper.Play("se_ui_dungeon 01_standby_02", 0.0f);
        }
        return;
    }

    public void SetEnemysByRound(int JALOEOJMAMF)
    {
        float fVar1;
        int iVar2;
        int iVar3;
        TableManager pTVar4;
        GameInfo pGVar5;
        GameObject BGPFPBHEKJL;
        WaveManager this_00;
        List<CharacterPlacementTableStr> this_02;
        UILabel this_03;
        int uVar8;
        int iVar9;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar10;
        UI_Ready_Arrangement_Slot_Enemy this_04;
        int uVar11;
        PlacementTableStr GVar13;
        CharacterPlacementTableStr GStack_808;
        CharacterPlacementTableStr GStack_690;
        CharacterPlacementTableStr GStack_518;
        StageStr GStack_228;
        CharacterTableStr GStack_130;
        int iStack_74;

        iStack_74 = 0;
        this.PNEMAOGMCHC = JALOEOJMAMF;
        pTVar4 = TableManager.Instance;
        pGVar5 = GameInfo.Instance;
        var auStack_3a0 = pGVar5.CurrentStage;
        GStack_228 = auStack_3a0;
        GVar13 = pTVar4.GetPlacementTable(GStack_228, JALOEOJMAMF);
        this_02 = GVar13.mCharacterPlacementList;
        if ((this_02) != (null))
        {
            uVar8 = 0;
            while (true)
            {
                iVar2 = this.JMNKMOMEJIJ.GetLength(0);
                if ((iVar2) <= (uVar8))
                {
                    break;
                }
                uVar11 = 0;
                while (true)
                {
                    iVar2 = this.JMNKMOMEJIJ.GetLength(1);
                    if ((iVar2) <= (uVar11))
                    {
                        break;
                    }
                    pUVar10 = this.JMNKMOMEJIJ;
                    BGPFPBHEKJL = pUVar10[uVar8, uVar11].gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                    uVar11 = (uVar11) + (1);
                }
                uVar8 = (uVar8) + (1);
            }
            iVar3 = this_02.Count;
            pGVar5 = GameInfo.Instance;
            auStack_3a0 = pGVar5.CurrentStage;
            if ((auStack_3a0.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
            {
                this_00 = WaveManager.Instance;
                iVar3 = this_00.GetAppearBattlePawnCount();
            }
            //Vector2.zero;
            if ((iVar3) < (1))
            {
                iStack_74 = 0;
            }
            else
            {
                iVar9 = 0;
                do
                {
                    var auStack_3a0_00 = this_02[iVar9];
                    fVar1 = auStack_3a0_00.mStartPositionX;
                    GStack_518 = this_02[iVar9];
                    pUVar10 = this.JMNKMOMEJIJ;
                    this_04 = pUVar10[(int)fVar1, (int)GStack_518.mStartPositionY];
                    GStack_690 = this_02[iVar9];
                    GStack_808 = GStack_690;
                    this_04.SetData(GStack_808, this.TurnOnRange, true);
                    iVar9 = (iVar9) + (1);
                } while ((iVar3) != (iVar9));
                iStack_74 = 0;
                if ((0) < (iVar3))
                {
                    iVar9 = 0;
                    do
                    {
                        pTVar4 = TableManager.Instance;
                        var auStack_3a0_00 = this_02[iVar9];
                        var GStack_518_00 = pTVar4.GetCharacterTable(auStack_3a0_00.mCharacterTableID);
                        GStack_130 = GStack_518_00;
                        var uVar7 = Inlined.FUN_01a25b94(GStack_130);
                        if (!uVar7)
                        {
                            iStack_74 = (iStack_74) + (1);
                        }
                        iVar9 = (iVar9) + (1);
                    } while ((iVar3) != (iVar9));
                }
            }
            this_03 = this.AMMEJJHOBBK;
            this_03.text = Inlined.FUN_024e61d4(iStack_74);
            this.CheckAttackRange();
            this.TurnOffRange();
        }
        return;
    }

    public void StartBattle()
    {
        bool bVar2;
        eMAIN_UI UVar3;
        GameInfo pGVar4;
        UIManager pUVar5;
        BaseMainUI pBVar6;
        UI_Dungeon_Week this_01;
        UI_Dungeon_Event this_02;
        List<CharacterObj> IAJBENMNGCK;
        CommonMessageBox this_03;
        TableManager this_04;
        string NIALLLEJJJA;
        ChapterStr GStack_170;
        ChapterStr GStack_e8;

        pGVar4 = GameInfo.Instance;
        GStack_e8 = pGVar4.CurrentChapter;
        if ((GStack_e8.mType) == ChapterType.Week)
        {
            pUVar5 = UIManager.Instance;
            UVar3 = pUVar5.GetCurrentMainUiType();
            if ((UVar3) != (UIManager.eMAIN_UI.UI_Dungeon_Week))
            {
                goto LAB_01bbec34;
            }
            pUVar5 = UIManager.Instance;
            pBVar6 = pUVar5.GetCurrentMainUI();
            bVar2 = pBVar6 != null;
            if (!(bVar2))
            {
                goto LAB_01bbec34;
            }
            pUVar5 = UIManager.Instance;
            this_01 = pUVar5.GetCurrentMainUI() as UI_Dungeon_Week;
            bVar2 = this_01.CheckValidDay();
        }
        else
        {
            pGVar4 = GameInfo.Instance;
            GStack_e8 = pGVar4.CurrentChapter;
            if ((GStack_e8.mType) != ChapterType.Event)
            {
                goto LAB_01bbec34;
            }
            pUVar5 = UIManager.Instance;
            UVar3 = pUVar5.GetCurrentMainUiType();
            if ((UVar3) != (UIManager.eMAIN_UI.UI_Dungeon_Event))
            {
                goto LAB_01bbec34;
            }
            pUVar5 = UIManager.Instance;
            pBVar6 = pUVar5.GetCurrentMainUI();
            bVar2 = pBVar6 != null;
            if (!(bVar2))
            {
                goto LAB_01bbec34;
            }
            pUVar5 = UIManager.Instance;
            this_02 = pUVar5.GetCurrentMainUI() as UI_Dungeon_Event;
            pGVar4 = GameInfo.Instance;
            GStack_e8 = pGVar4.CurrentChapter;
            GStack_170 = GStack_e8;
            bVar2 = this_02.CheckValid(GStack_170);
        }
        if (!(bVar2))
        {
            return;
        }
    LAB_01bbec34:
        var pMVar7 = this.GetArrangedChars();
        var arrangedChars = pMVar7;
        bVar2 = this.IsValidStart(pMVar7, true);
        if (bVar2)
        {
            IAJBENMNGCK = this.GetArrangedChars();
            pMVar7 = null;
            bVar2 = this.IsSatisfiedLeaderSkill(IAJBENMNGCK);
            if (bVar2)
            {
                this.InnerStartBattle(arrangedChars);
            }
            else
            {
                this_03 = CommonMessageBox.Instance;
                this_04 = TableManager.Instance;
                NIALLLEJJJA = this_04.GetDescription("battleready0062");
                this_03.ShowYesNo(NIALLLEJJJA, string.Empty, string.Empty, (UI_MessageBox.Action JPJMAICOPIE) =>
                {
                    if ((JPJMAICOPIE) != (UI_MessageBox.Action.Yes))
                    {
                        return;
                    }
                    this.InnerStartBattle(arrangedChars);
                    return;
                });
            }
        }
        return;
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
        VStack_270 = new(POPOPJDMDDO.x, POPOPJDMDDO.y);
        pLVar1 = this.GetEnemyPos(NJCBOPDJKFA);
        pLVar1 = UIUtilityClass.CalculateMoveRange(ALDBJDMLJFN, VStack_270, NJCBOPDJKFA, GStack_170.mMapTableID, pLVar1);
        return pLVar1;
    }

    public void ArrangeCharacter(CharacterObj AOAMHCAMHJI, Vector2 POPOPJDMDDO, bool PIOJOPNLCPD)
    {
        bool bVar1;
        UI_Ready_Arrangement_Slot_MyCharacter this_00;
        IEnumerator routine;
        Coroutine pCVar3;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar10;
        UI_Ready_Arrangement_Slot_MyCharacter this_01;

        this.TurnOffRange();
        var auStack_2b0 = AOAMHCAMHJI;
        var GStack_130 = auStack_2b0;
        this_00 = this.GetArrangedSlot(GStack_130);
        pUVar10 = this.MHDLOBAJGLM;
        this_01 = pUVar10[(int)POPOPJDMDDO.x, (int)POPOPJDMDDO.y];
        bVar1 = this_00 != null;
        if (bVar1)
        {
            GStack_130 = this_01._HJFDJPOFPHH_k__BackingField;
            var GStack_370 = GStack_130;
            this_00.SetCharacter(GStack_370);
        }
        else
        {
            var auStack_1f0_00 = this_01._HJFDJPOFPHH_k__BackingField;
            GStack_130 = this.mLeader0;
            var auStack_430 = GStack_130;
            var uVar6_00 = auStack_1f0_00.Equals(auStack_430);
            if (uVar6_00)
            {
                var auStack_4f0 = AOAMHCAMHJI;
                GStack_130 = auStack_4f0;
                this.SetLeader(GStack_130);
            }
        }
        var GStack_5b0 = AOAMHCAMHJI;
        this_01.SetCharacter(GStack_5b0);
        if (PIOJOPNLCPD)
        {
            routine = this.StartTurnOnRange(AOAMHCAMHJI.mID, POPOPJDMDDO, EDIRECTION.DIRECTION_UP);
            pCVar3 = this.StartCoroutine(routine);
            this.CELHOLKNMOJ = pCVar3;
        }
        GStack_130 = this.mLeader0;
        var auStack_1f0 = GStack_130;
        var uVar6 = auStack_1f0.Equals(new CharacterObj());
        if (uVar6)
        {
            var auStack_670 = AOAMHCAMHJI;
            GStack_130 = auStack_670;
            this.SetLeader(GStack_130);
        }
        this.UpdateArrangedLeader();
        this.CheckAttackRange();
        return;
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
        int uVar6;
        int index;
        int uVar7;
        int index_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar9;
        PlacementTableStr GVar12;
        Vector2 VVar13;
        Vector2 VVar14;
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
                    pUVar9._AMOOPFEDGGE_k__BackingField = 0;
                    this_00.Add(pUVar9);
                }
                uVar7 = (uVar7) + (1);
            }
            uVar6 = (uVar6) + (1);
        }
        this_01 = TableManager.Instance;
        this_02 = GameInfo.Instance;
        var GStack_2e0_00 = this_02.CurrentStage;
        iVar4 = this.PNEMAOGMCHC;
        GStack_168 = GStack_2e0_00;
        GVar12 = this_01.GetPlacementTable(GStack_168, iVar4);
        this_04 = GVar12.mCharacterPlacementList;
        if ((this_04) != (null))
        {
            //Vector2.zero;
            iVar4 = this_04.Count;
            if ((0) < (iVar4))
            {
                index = 0;
                do
                {
                    GStack_2e0 = this_04[index];
                    fVar2 = GStack_2e0.mStartPositionX;
                    GStack_458 = this_04[index];
                    fVar1 = GStack_458.mStartPositionY;
                    GStack_5d0 = this_04[index];
                    VVar13.y = fVar1;
                    VVar13.x = fVar2;
                    this_03 = this.GetAttackRanges(GStack_5d0.mCharacterTableID, VVar13, EDIRECTION.DIRECTION_DOWN);
                    index_00 = 0;
                    while (true)
                    {
                        iVar4 = this_03.Count;
                        if ((iVar4) <= (index_00))
                        {
                            break;
                        }
                        pUVar8 = this.MHDLOBAJGLM;
                        VVar13 = this_03[index_00];
                        VVar14 = this_03[index_00];
                        pUVar9 = pUVar8[(int)VVar13.x, (int)VVar14.y];
                        bVar3 = pUVar9 != null;
                        if (bVar3)
                        {
                            pUVar9._BAOMKGILABH_k__BackingField = (pUVar9._BAOMKGILABH_k__BackingField) + (1);
                        }
                        index_00 = (index_00) + (1);
                    }
                    index = (index) + (1);
                    iVar4 = this_04.Count;
                } while ((index) < (iVar4));
            }
        }
        return this_00;
    }

    public List<UI_Ready_Arrangement_Slot_MyCharacter> GetEmptySlots()
    {
        bool bVar1;
        int iVar2;
        List<UI_Ready_Arrangement_Slot_MyCharacter> this_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter item;
        int uVar10;
        int uVar11;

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
                item = pUVar8[uVar10, uVar11];
                bVar1 = item != null;
                if (bVar1)
                {
                    var auStack_120 = item._HJFDJPOFPHH_k__BackingField;
                    var uVar6 = auStack_120.Equals(new CharacterObj());
                    if (uVar6)
                    {
                        this_00.Add(item);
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
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar8;
        int uVar10;
        int uVar11;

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
                var uVar6 = pGVar1.Equals(new CharacterPlacementTableStr());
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

    public List<UI_Ready_Arrangement_Slot_MyCharacter> GetValidCharSlots()
    {
        bool bVar1;
        int iVar2;
        List<UI_Ready_Arrangement_Slot_MyCharacter> this_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar10;
        int uVar11;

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
            var lVar12 = uVar10;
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
                    var auStack_120 = pUVar8[lVar12, uVar11]._HJFDJPOFPHH_k__BackingField;
                    var uVar6 = auStack_120.Equals(new CharacterObj());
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

    public void RemoveBetweenSlots(List<UI_Ready_Arrangement_Slot_MyCharacter> NPCKEONNFMM, UI_Ready_Arrangement_Slot_MyCharacter KGJHCLOONOM, List<UI_Ready_Arrangement_Slot_Enemy> CNANLAENMJJ)
    {
        bool bVar1;
        int iVar2;
        TableManager pTVar3;
        int index;
        int index_00;
        Vector2 VVar5;
        Vector2 VVar6;
        Vector2 VVar7;
        CharacterAttackRangeTableStr GStack_180;
        CharacterTableStr GStack_150;
        Vector2 VStack_98;

        pTVar3 = TableManager.Instance;
        GStack_150 = pTVar3.GetCharacterTable(KGJHCLOONOM._HJFDJPOFPHH_k__BackingField.mID);
        pTVar3 = TableManager.Instance;
        GStack_180 = pTVar3.GetAttackRangeTable(GStack_150.mAttackRangeTableID);
        if ((GStack_180.mAttackRangeTypeEnum) != ECHAR_ATTACK_RANGE_TYPE.KNIGHT)
        {
            index = 0;
            while (true)
            {
                iVar2 = CNANLAENMJJ.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                var pDVar4 = CNANLAENMJJ[index];
                VVar5 = pDVar4._LDFJLLMAGKE_k__BackingField;
                VVar6 = KGJHCLOONOM._LDFJLLMAGKE_k__BackingField;
                VStack_98 = VVar5 - VVar6;
                VVar5 = Inlined.FUN_031e8cc4(VStack_98);
                index_00 = 0;
                while (true)
                {
                    iVar2 = NPCKEONNFMM.Count;
                    if ((iVar2) <= (index_00))
                    {
                        break;
                    }
                    var pDVar4_00 = NPCKEONNFMM[index_00];
                    VVar6 = pDVar4_00._LDFJLLMAGKE_k__BackingField;
                    VVar7 = KGJHCLOONOM._LDFJLLMAGKE_k__BackingField;
                    VStack_98 = VVar6 - VVar7;
                    VVar6 = Inlined.FUN_031e8cc4(VStack_98);
                    VVar7.x = VVar5.x;
                    VVar7.y = VVar5.y;
                    bVar1 = VVar7 == VVar6;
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

    public void SetSelectLeaderState()
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar4;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar5;
        int uVar6;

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

    public IEnumerator StartTurnOnRange(int nID, Vector2 v2Position, EDIRECTION eDirection)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int uVar1;
        int uVar2;
        int iVar3;
        List<Vector2> this_00;
        GameObject[,] pGVar5;
        UI_Ready_Cronous this_01;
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
                this_00 = this_01.GetAttackRanges(nID, v2Position, eDirection);
                index = 0;
                while (true)
                {
                    iVar3 = this_00.Count;
                    if ((iVar3) <= (index))
                    {
                        HNDLHAEMIJF = this_01.PIKLMHLNAIN;
                        DKPPOLODFOJ = 1;
                        goto _continue;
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
            }
            yield break;
        _continue:
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void InnerStartBattle(List<CharacterObj> AOKBDPHONBO)
    {
        int iVar2;
        UserInfo this_00;
        List<ArrangedChar> AOKBDPHONBO_00;
        List<int> this_01;
        NetworkManager this_02;
        GameInfo pGVar3;
        int iVar5;
        UI_Ready_Arrangement_Slot_MyCharacter[,] NHEKCHJJJHP;
        StageStr GStack_218;
        CharacterObj GStack_120;

        this_00 = UserInfo.Instance;
        NHEKCHJJJHP = this.MHDLOBAJGLM;
        GStack_120 = this.mLeader0;
        AOKBDPHONBO_00 = this.GetArrangedInfo(NHEKCHJJJHP, GStack_120);
        this_00.SaveArrangedChar(AOKBDPHONBO_00);
        this_01 = new();
        iVar5 = 0;
        while (true)
        {
            iVar2 = AOKBDPHONBO.Count;
            if ((iVar2) <= (iVar5))
            {
                iVar5 = (int)this.IGILNEJCCIA;
                if ((iVar5) == (0xd))
                {
                    this_02 = NetworkManager.Instance;
                    pGVar3 = GameInfo.Instance;
                    GStack_218 = pGVar3.CurrentStage;
                    var this_03 = new HttpData_StartEventDungeon(GStack_218.mID, this_01);
                    this_02.SendPacket(this_03, this.StartPacketRecv_Event, true);
                    return;
                }
                else if (iVar5 == 10)
                {
                    this_02 = NetworkManager.Instance;
                    pGVar3 = GameInfo.Instance;
                    GStack_218 = pGVar3.CurrentStage;
                    var this_03 = new HttpData_DayDungeonStart(GStack_218.mID, this_01);
                    this_02.SendPacket(this_03, this.StartPacketRecv_Week, true);
                    return;
                }
                else
                {
                    if ((iVar5) != (8))
                    {
                        return;
                    }
                    if ((this.PFGMOMFMBPA.mIsHidden) == (1))
                    {
                        this_02 = NetworkManager.Instance;
                        pGVar3 = GameInfo.Instance;
                        GStack_218 = pGVar3.CurrentStage;
                        var this_03 = new HttpData_CronusHiddenDungeonStart(GStack_218.mID, this_01);
                        this_02.SendPacket(this_03, this.StartPacketRecv_Hidden, true);
                        return;
                    }
                    else
                    {
                        this_02 = NetworkManager.Instance;
                        pGVar3 = GameInfo.Instance;
                        GStack_218 = pGVar3.CurrentStage;
                        var this_03 = new HttpData_CronusDungeonStart(GStack_218.mID, this_01);
                        this_02.SendPacket(this_03, this.StartPacketRecv, true);
                        return;
                    }
                }
            }
            var GStack_218_00 = AOKBDPHONBO[iVar5];
            if ((this_01) == (null))
            {
                break;
            }
            this_01.Add(GStack_218_00.mUID);
            iVar5 = (iVar5) + (1);
        }
    }

    public List<Vector2> GetEnemyPos(GameDefine.EDIRECTION NJCBOPDJKFA)
    {
        float fVar1;
        bool bVar2;
        int iVar3;
        List<Vector2> this_00;
        TableManager this_01;
        GameInfo this_02;
        List<CharacterPlacementTableStr> this_03;
        int index;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar9;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar11;
        int uVar12;
        PlacementTableStr GVar14;
        Vector2 item;
        CharacterPlacementTableStr GStack_518;
        CharacterPlacementTableStr GStack_3a0;
        StageStr GStack_228;

        this_00 = new();
        if ((NJCBOPDJKFA) == (EDIRECTION.DIRECTION_UP))
        {
            this_01 = TableManager.Instance;
            this_02 = GameInfo.Instance;
            iVar3 = this.PNEMAOGMCHC;
            GStack_228 = this_02.CurrentStage;
            GVar14 = this_01.GetPlacementTable(GStack_228, iVar3);
            this_03 = GVar14.mCharacterPlacementList;
            //Vector2.zero;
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
                item.y = GStack_518.mStartPositionY;
                item.x = fVar1;
                this_00.Add(item);
                index = (index) + (1);
            }
        }
        else
        {
            uVar11 = 0;
            while (true)
            {
                iVar3 = this.MHDLOBAJGLM.GetLength(0);
                if ((iVar3) <= (uVar11))
                {
                    break;
                }
                uVar12 = 0;
                var lVar13 = uVar11;
                while (true)
                {
                    iVar3 = this.MHDLOBAJGLM.GetLength(1);
                    if ((iVar3) <= (uVar12))
                    {
                        break;
                    }
                    pUVar9 = this.MHDLOBAJGLM;
                    x = pUVar9[lVar13, uVar12];
                    bVar2 = x != null;
                    if (bVar2)
                    {
                        pUVar9 = this.MHDLOBAJGLM;
                        var auStack_130 = pUVar9[lVar13, uVar12]._HJFDJPOFPHH_k__BackingField;
                        var uVar7 = auStack_130.Equals(new CharacterObj());
                        if (!uVar7)
                        {
                            pUVar9 = this.MHDLOBAJGLM;
                            this_00.Add(pUVar9[lVar13, uVar12]._LDFJLLMAGKE_k__BackingField);
                        }
                    }
                    uVar12 = (uVar12) + (1);
                }
                uVar11 = (uVar11) + (1);
            }
        }
        return this_00;
    }

    public void StartPacketRecv_Event(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        GameInfo pGVar3;
        Dictionary<string, object> HHHAAPFAKPI;
        UIManager this_00;
        UPSceneManager this_01;

        bVar2 = this.NKJGEEFBEEG.activeSelf;
        if (bVar2)
        {
            bVar2 = this.CBIGHHEPDPA.value;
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
        bVar2 = GDCDAPAAKAG.ContainsKey("dungeon_stage_info");
        if (bVar2)
        {
            pGVar3 = GameInfo.Instance;
            HHHAAPFAKPI = GDCDAPAAKAG["dungeon_stage_info"] as Dictionary<string, object>;
            pGVar3.UpdateClearedStage(HHHAAPFAKPI);
        }
        this_00 = UIManager.Instance;
        if ((this_00) != (null))
        {
            this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
            this.EnableBlock(true);
            this_01 = UPSceneManager.Instance;
            if ((this_01) != (null))
            {
                this_01.ChangeScene(UPSceneManager.SceneType.BattleLoading, false, null);
                return;
            }
        }
    }

    public void StartPacketRecv_Hidden(Dictionary<string, object> GDCDAPAAKAG)
    {
        int HHHAAPFAKPI;
        GameInfo pPVar1;
        object value;
        string pSVar2;
        UIManager this_00;
        UPSceneManager this_01;

        HHHAAPFAKPI = this.PFGMOMFMBPA.mGrade;
        LocalPlayerData.SetData_3(LocalPlayerData.Type.CRONUS_GRADE, HHHAAPFAKPI);
        pPVar1 = GameInfo.Instance;
        value = GDCDAPAAKAG["dungeon_unique_key"];
        pSVar2 = Convert.ToString(value);
        pPVar1.DungeonUniqueKey = pSVar2;
        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        this.EnableBlock(true);
        this_01 = UPSceneManager.Instance;
        this_01.ChangeScene(UPSceneManager.SceneType.BattleLoading, false, null);
        return;
    }

    public void StartPacketRecv_Week(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        GameInfo this_00;
        Dictionary<string, object> HHHAAPFAKPI;
        UIManager this_01;
        UPSceneManager this_02;

        bVar2 = GDCDAPAAKAG.ContainsKey("dungeon_stage_info");
        if (bVar2)
        {
            this_00 = GameInfo.Instance;
            HHHAAPFAKPI = GDCDAPAAKAG["dungeon_stage_info"] as Dictionary<string, object>;
            this_00.UpdateClearedStage(HHHAAPFAKPI);
        }
        this_01 = UIManager.Instance;
        this_01.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        this.EnableBlock(true);
        this_02 = UPSceneManager.Instance;
        if ((this_02) != (null))
        {
            this_02.ChangeScene(UPSceneManager.SceneType.BattleLoading, false, null);
            return;
        }
    }

    public void StartPacketRecv(Dictionary<string, object> GDCDAPAAKAG)
    {
        int HHHAAPFAKPI;
        bool bVar2;
        GameInfo pGVar3;
        Dictionary<string, object> HHHAAPFAKPI_00;
        UIManager this_00;
        UPSceneManager this_01;

        bVar2 = this.AFMPNMILKBJ.activeSelf;
        if (bVar2)
        {
            bVar2 = this.JIMDPFCDMCA.value;
            if (!(bVar2))
            {
                bVar2 = UIUtilityClass.IsValidCronousSeriesBattle(0);
                if (bVar2)
                {
                    pGVar3 = GameInfo.Instance;
                    pGVar3.TurnOffCronusSeriesBattle();
                }
            }
            else
            {
                pGVar3 = GameInfo.Instance;
                bVar2 = pGVar3.IsPlayingCronusSeriesBattle();
                if (!(bVar2))
                {
                    pGVar3 = GameInfo.Instance;
                    pGVar3.StartCronusSeriesBattle();
                }
            }
        }
        else
        {
            bVar2 = UIUtilityClass.IsValidCronousSeriesBattle(0);
            if (bVar2)
            {
                pGVar3 = GameInfo.Instance;
                pGVar3.TurnOffCronusSeriesBattle();
            }
        }
        HHHAAPFAKPI = this.PFGMOMFMBPA.mGrade;
        LocalPlayerData.SetData_3(LocalPlayerData.Type.CRONUS_GRADE, HHHAAPFAKPI);
        bVar2 = GDCDAPAAKAG.ContainsKey("dungeon_stage_info");
        if (bVar2)
        {
            pGVar3 = GameInfo.Instance;
            HHHAAPFAKPI_00 = GDCDAPAAKAG["dungeon_stage_info"] as Dictionary<string, object>;
            pGVar3.UpdateClearedStage(HHHAAPFAKPI_00);
        }
        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        this.EnableBlock(true);
        this_01 = UPSceneManager.Instance;
        if ((this_01) != (null))
        {
            this_01.ChangeScene(UPSceneManager.SceneType.BattleLoading, false, null);
            return;
        }
    }
}