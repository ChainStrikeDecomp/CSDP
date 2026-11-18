using Goto;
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
using static UPResourceManager;
using static WorldBossAttackManager;

[CanBack]
public class UI_Ready_WorldBoss : Base_UI_Ready
{
    private GameObject[,] GJGLNHFEMCC;
    private GameObject[,] JGDKIPGJKKE;
    private UI_Ready_Arrangement_Slot_MyCharacter[,] MHDLOBAJGLM;
    private UI_Ready_Arrangement_Slot_Enemy[,] JMNKMOMEJIJ;
    private UILabel AMMEJJHOBBK;
    private UILabel EGIGBKBLNJF;
    private GameObject PDLFFHLFJDH;
    private UILabel NADEEDOBENL;
    private Coroutine CELHOLKNMOJ;
    private int PNEMAOGMCHC;
    private WaitForSeconds PIKLMHLNAIN;
    private eTYPE IJJNPDEFMJL;

    public enum eTYPE
    {
        WORLD_BOSS = 0,
        WORLD_BOSS_ATTACK = 1
    }

    public void Init(UI_Ready_WorldBoss.eTYPE BPNAGFPLDCE)
    {
        bool bVar2;
        GameDefine.ESTAGE_TYPE GVar3;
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
        WorldBossAttackManager this_02;
        UI_CommonSort_Character this_03;
        UISprite pUVar15;
        UIButton FAMJCIPKINI;
        List<EventDelegate> pLVar18;
        StageStr GStack_158;

        this.IJJNPDEFMJL = BPNAGFPLDCE;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_ReleaseAll/Icon");
        UIUtilityClass.SetTextImageSprite_1(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Background/Info_Arrange/Enemy_Original/Boss");
        UIUtilityClass.SetTextImageSprite_1(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_UserCharList/Scroll View/Slot/New");
        UIUtilityClass.SetTextImageSprite_1(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("List/Info_FriendCharList/Scroll View/Slot/New");
        UIUtilityClass.SetTextImageSprite_1(pTVar4);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Background/Info_Arrange/MyCharacter_Original/Leader");
        UIUtilityClass.SetTextImageSprite_1(pTVar4);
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
        pLVar18 = pUVar8.onClick;
        EventDelegate.Set(pLVar18, this.ClickBack);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Dimmed");
        pUVar8 = pTVar4.GetComponent<UIButton>();
        pLVar18 = pUVar8.onClick;
        EventDelegate.Set(pLVar18, this.ClickThis);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_ReleaseAll");
        pUVar8 = pTVar4.GetComponent<UIButton>();
        pLVar18 = pUVar8.onClick;
        EventDelegate.Set(pLVar18, this.DoReleaseAll);
        pTVar4 = pUVar8.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar10 = pTVar4.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("common0020");
        pUVar10.text = pSVar12;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Auto");
        AEGAPEGBCOF = pTVar4.GetComponent<UIEventTrigger>();
        pLVar18 = AEGAPEGBCOF.onClick;
        EventDelegate.Set(pLVar18, this.DoAutoArrange);
        pTVar4 = AEGAPEGBCOF.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar10 = pTVar4.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("lobby_0016");
        if ((pUVar10) != (null))
        {
            pUVar10.text = pSVar12;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Btn_Reset");
            bVar2 = pTVar4 != null;
            if (bVar2)
            {
                var pUVar8_00 = pTVar4.GetComponent<UIEventTrigger>();
                pLVar18 = pUVar8_00.onClick;
                EventDelegate.Set(pLVar18, this.DoRearrange);
                pTVar13 = pUVar8_00.transform;
                pTVar13 = pTVar13.Find("Label");
                pUVar10 = pTVar13.GetComponent<UILabel>();
                pTVar11 = TableManager.Instance;
                pSVar12 = pTVar11.GetDescription("battleready0053");
                pUVar10.text = pSVar12;
                pGVar14 = pTVar4.gameObject;
                pGVar14.SetActive(false);
            }
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("UI_Ready_WorldBoss_Btn_Arrange");
            pUVar8 = pTVar4.GetComponent<UIButton>();
            pGVar14 = pUVar8.gameObject;
            pTVar4 = pGVar14.transform;
            pTVar4 = pTVar4.Find("Label");
            pUVar10 = pTVar4.GetComponent<UILabel>();
            pTVar11 = TableManager.Instance;
            pSVar12 = pTVar11.GetDescription("battleready0060");
            pUVar10.text = pSVar12;
            pLVar18 = pUVar8.onClick;
            EventDelegate.Set(pLVar18, this.DoArrange);
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Btn_Tooltip");
            pGVar14 = pTVar4.gameObject;
            pTVar4 = pGVar14.transform;
            pTVar4 = pTVar4.Find("Label_description");
            pUVar10 = pTVar4.GetComponent<UILabel>();
            this.SetTooltip(AEGAPEGBCOF, null, pGVar14, pUVar10);
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("StageFrame/Stage");
            if ((pTVar4) != (null))
            {
                pUVar10 = pTVar4.GetComponent<UILabel>();
                pGVar5 = GameInfo.Instance;
                GVar3 = pGVar5.GetStageType();
                if (GVar3 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
                {
                    this_02 = WorldBossAttackManager.Instance;
                    GStack_158.mStage_NameStr = this_02.GetBossName();
                }
                else
                {
                    pGVar5 = GameInfo.Instance;
                    GStack_158 = pGVar5.CurrentStage;
                }
                pUVar10.text = GStack_158.mStage_NameStr;
                pTVar4 = this.transform;
                pTVar4 = pTVar4.Find("EnemyArea/Label_Main");
                pUVar10 = pTVar4.GetComponent<UILabel>();
                this.NADEEDOBENL = pUVar10;
                this.InitStartButton();
                this.InitCharTabs();
                this.InitLeader();
                this.InitCharList("List/Info_UserCharList/Scroll View/Grid");
                pTVar4 = this.transform;
                pTVar4 = pTVar4.Find("List/Info_UserCharList/Button_Sort");
                pGVar14 = pTVar4.gameObject;
                this_03 = pGVar14.AddComponent<UI_CommonSort_Character>();
                this_03.Init(this.SetCharList, ECHARACTER_MATERIAL_TYPE.NONE, string.Empty);
                this.InitRank();
                this.InitGoalButton();
                this.InitFirstTurn();
                this.InitRange();
                this.InitArrangedSlots();
                this.InitLeftInfo();
                this.InitRageButton();
                this.InitEnemies();
                pTVar4 = this.transform;
                pTVar4 = pTVar4.Find("Good_Info/Label-cost");
                pUVar10 = pTVar4.GetComponent<UILabel>();
                this.KCEEOHCFJBA = pUVar10;
                pTVar4 = this.transform;
                pTVar4 = pTVar4.Find("Good_Info/Icon");
                pUVar15 = pTVar4.GetComponent<UISprite>();
                this.GEEGEJJPFEB = pUVar15;
                this.SetCurTicket();
                pTVar4 = this.transform;
                pTVar4 = pTVar4.Find("Black/Sprite");
                pUVar15 = pTVar4.GetComponent<UISprite>();
                this.ELOEDJOJBCH = pUVar15;
                this.DisableBlock();
                this.InitLimitButton();
                if ((this.LOOBBJGDEEF) != (null))
                {
                    pTVar4 = this.LOOBBJGDEEF.Find("UI_Ready_WorldBoss_Btn_Auto_Battle");
                    FAMJCIPKINI = pTVar4.GetComponent<UIButton>();
                    this.InitAutoBattle(FAMJCIPKINI);
                    return;
                }
            }
        }
    }

    public void InitLimitButton()
    {
        bool bVar1;
        Transform pTVar2;
        GameObject this_00;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Limit");
        var x = pTVar2.GetComponent<UIEventTrigger>();
        bVar1 = x == null;
        if (bVar1)
        {
            return;
        }
        this_00 = x.gameObject;
        this_00.SetActive(false);
        return;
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

    public void InitArrangedSlots()
    {
        bool bVar2;
        int iVar3;
        GameDefine.ESTAGE_TYPE GVar4;
        TableManager pTVar5;
        GameInfo pGVar6;
        Transform pTVar7;
        GameObject original;
        GameObject this_00;
        Transform pTVar8;
        GameObject BGPFPBHEKJL;
        UserInfo this_04;
        List<ArrangedChar> this_05;
        TableManager this_06;
        int index;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar11;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar12;
        GameObject[,] pGVar13;
        int uVar15;
        int uVar16;
        StageUserPlacementTableStr GVar17;
        Vector3 VVar18;
        CharacterObj GStack_420;

        pTVar5 = TableManager.Instance;
        pGVar6 = GameInfo.Instance;
        var auStack_198 = pGVar6.CurrentStage;
        GVar17 = pTVar5.GetStageUserPlacementTable(auStack_198.mUserPlacementTableID);
        pTVar7 = this.transform;
        pTVar7 = pTVar7.Find("Background/Info_Arrange/MyCharacter_Original");
        original = pTVar7.gameObject;
        UtilityClass.SetActiveSafe(original, false);
        uVar16 = 0;
        do
        {
            iVar3 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar3) <= (uVar16))
            {
                pGVar6 = GameInfo.Instance;
                GVar4 = pGVar6.GetStageType();
                if (GVar4 != ESTAGE_TYPE.WORLD_BOSS_ATTACK)
                {
                    this_04 = UserInfo.Instance;
                    this_05 = this_04.LoadArrangedChars(false);
                    index = 0;
                    while (true)
                    {
                        iVar3 = this_05.Count;
                        if ((iVar3) <= (index))
                        {
                            break;
                        }
                        var auStack_198_00 = this_05[index];
                        if ((auStack_198_00.mIsFriend) == (false))
                        {
                            auStack_198_00 = this_05[index];
                            if ((auStack_198_00.mCharObj.mID) != (0))
                            {
                                pTVar5 = TableManager.Instance;
                                this_06 = TableManager.Instance;
                                auStack_198_00 = this_05[index];
                                var auStack_2a0 = this_06.GetCharacterTable(auStack_198_00.mCharObj.mID);
                                bVar2 = pTVar5.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_2a0.mCharacterGroupUID);
                                if (!(bVar2))
                                {
                                    pUVar11 = this.MHDLOBAJGLM;
                                    auStack_198_00 = this_05[index];
                                    var lVar14 = auStack_198_00.mX;
                                    auStack_198_00 = this_05[index];
                                    pUVar12 = pUVar11[lVar14, auStack_198_00.mY];
                                    bVar2 = pUVar12 != null;
                                    if (bVar2)
                                    {
                                        auStack_198_00 = this_05[index];
                                        GStack_420 = auStack_198_00.mCharObj;
                                        pUVar12.SetCharacter(GStack_420);
                                        var auStack_2a0_00 = this_05[index];
                                        pUVar12.SetLeader((auStack_2a0_00.mIsLeader) != (false));
                                    }
                                }
                            }
                        }
                        index = (index) + (1);
                    }
                }
                return;
            }
            uVar15 = 0;
            while (true)
            {
                iVar3 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar3) <= (uVar15))
                {
                    break;
                }
                var auStack_198_00 = new UPVector2();
                Inlined.FUN_01b28c18(uVar16, uVar15, ref auStack_198_00);
                bVar2 = GVar17.mLocationInfoDictionary.ContainsKey(auStack_198_00);
                if (bVar2)
                {
                    this_00 = GameObject.Instantiate<GameObject>(original);
                    pUVar12 = this_00.AddComponent<UI_Ready_Arrangement_Slot_MyCharacter>();
                    pTVar7 = pUVar12.transform;
                    pGVar13 = this.GJGLNHFEMCC;
                    pTVar8 = pGVar13[uVar16, uVar15].transform;
                    pTVar8 = pTVar8.parent;
                    pTVar7.parent = pTVar8;
                    pTVar7 = pUVar12.transform;
                    VVar18 = Vector3.zero;
                    pTVar7.localPosition = VVar18;
                    pTVar7 = pUVar12.transform;
                    VVar18 = Vector3.one;
                    pTVar7.localScale = VVar18;
                    var auStack_198_01 = new Vector2(uVar16, uVar15);
                    pUVar12.Init(this, auStack_198_01, this.ClickArrangedSlot, this.TurnOnRange, this.TurnOffRange, string.Empty);
                    BGPFPBHEKJL = pUVar12.gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    pUVar11 = this.MHDLOBAJGLM;
                    pUVar11[uVar16, uVar15] = pUVar12;
                }
                uVar15 = (uVar15) + (1);
            }
            uVar16 = (uVar16) + (1);
        } while (true);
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
                pGVar9[(uVar6), (lVar7)] = pGVar3;
            }
            uVar6 = (uVar6) + (1);
        } while (true);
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
        Transform pTVar2;
        GameInfo this_00;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        List<EventDelegate> pLVar9;
        StageStr GStack_158;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Ready_WorldBoss_Btn_Info");
        var pUVar3 = pTVar2.GetComponent<UIEventTrigger>();
        this_00 = GameInfo.Instance;
        GStack_158 = this_00.CurrentStage;
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Background/Label");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        if ((GStack_158.mStageSkillTableID) == (0))
        {
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("battleready0038");
            pUVar4.text = pSVar6;
            pLVar9 = pUVar3.onPress;
            EventDelegate.Set(pLVar9, () =>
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
            pLVar9 = pUVar3.onRelease;
            EventDelegate.Set(pLVar9, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Story);
                return;
            });
        }
        else
        {
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("battleready0039");
            pUVar4.text = pSVar6;
            pLVar9 = pUVar3.onPress;
            EventDelegate.Set(pLVar9, () =>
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
            pLVar9 = pUVar3.onRelease;
            EventDelegate.Set(pLVar9, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Dungeon);
                return;
            });
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Ready_WorldBoss_Btn_Objective");
        pUVar3 = pTVar2.GetComponent<UIEventTrigger>();
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Background/Label");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battleready0039");
        pUVar4.text = pSVar6;
        pLVar9 = pUVar3.onPress;
        EventDelegate.Set(pLVar9, () =>
        {
            GameDefine.ESTAGE_TYPE GVar2;
            UIManager this_00;
            UI_Goal_Ready_Pvp this_01;
            GameInfo this_02;
            Transform this_03;
            Transform value;
            UI_Goal_Ready_Pvp.eTYPE EODEHPPLFGM;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Pvp) as UI_Goal_Ready_Pvp;
            this_02 = GameInfo.Instance;
            GVar2 = this_02.GetStageType();
            if (GVar2 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
            {
                EODEHPPLFGM = UI_Goal_Ready_Pvp.eTYPE.WORLDBOSS_ATTACK;
            }
            else
            {
                EODEHPPLFGM = UI_Goal_Ready_Pvp.eTYPE.WORLDBOSS;
            }
            this_01.Init(EODEHPPLFGM);
            this_03 = this_01.transform;
            value = this.transform;
            this_03.parent = value;
            return;
        });
        pLVar9 = pUVar3.onRelease;
        EventDelegate.Set(pLVar9, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Pvp);
            return;
        });
        return;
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

    public void InitLeader()
    {
        GameDefine.ESTAGE_TYPE GVar1;
        int iVar2;
        Transform pTVar3;
        GameObject this_00;
        UI_Ready_LeaderSlot pUVar4;
        UILabel pUVar5;
        UserInfo this_02;
        List<ArrangedChar> this_03;
        GameInfo this_04;
        int index;
        CharacterObj GStack_120;

        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("LeaderSlot");
        this_00 = pTVar3.gameObject;
        pUVar4 = this_00.AddComponent<UI_Ready_LeaderSlot>();
        this.HAJCHLCHPKB = pUVar4;
        pUVar4.Init(eTEAM._1, this.ClickLeaderSlot);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Leader_Info/Label_description");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        this.LBPNDNABHID = pUVar5;
        this_02 = UserInfo.Instance;
        this_03 = this_02.LoadArrangedChars(false);
        pUVar4 = this.HAJCHLCHPKB;
        pUVar5 = this.LBPNDNABHID;
        GStack_120 = new();
        this.SetLeaderSlot(pUVar4, pUVar5, GStack_120);
        this_04 = GameInfo.Instance;
        GVar1 = this_04.GetStageType();
        if (GVar1 != ESTAGE_TYPE.WORLD_BOSS_ATTACK)
        {
            index = 0;
            while (true)
            {
                iVar2 = this_03.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                var auStack_228 = this_03[index];
                if ((auStack_228.mIsLeader) != (false))
                {
                    pUVar4 = this.HAJCHLCHPKB;
                    pUVar5 = this.LBPNDNABHID;
                    auStack_228 = this_03[index];
                    this.SetLeaderSlot(pUVar4, pUVar5, auStack_228.mCharObj);
                }
                index = (index) + (1);
            }
        }
        return;
    }

    public void InitCharTabs()
    {
        TableManager this_00;
        string LNENGBAHBKI;
        Transform pTVar1;
        UILabel pUVar2;

        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("battleready0005");
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Button_tab-myteam/Sprite-toggle/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pUVar2.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Button_tab-myteam/Background/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pUVar2.text = LNENGBAHBKI;
        return;
    }

    public void InitStartButton()
    {
        Transform pTVar1;
        UISprite this_01;
        TableManager pTVar3;
        GameInfo this_02;
        UIAtlas LNENGBAHBKI;
        UILabel pUVar4;
        string pSVar5;
        List<EventDelegate> GKMEFHBPPKM;
        int iStack_1a4;
        CommonRscStr GStack_1a0;
        GoodsStr GStack_180;
        StageStr GStack_138;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_GameStart");
        var pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.StartBattle);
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
        pSVar5 = UtilityClass.StrFormat("-{0}", iStack_1a4);
        pUVar4.text = pSVar5;
        return;
    }

    public void DoArrange()
    {
        NetworkManager this_00;
        GameInfo this_01;
        HttpData_GetManagedDeck this_02;
        StageStr GStack_138;

        this_00 = NetworkManager.Instance;
        this_01 = GameInfo.Instance;
        GStack_138 = this_01.CurrentStage;
        this_02 = new(GStack_138.mChapter_id);
        this_00.SendPacket<HttpData_GetManagedDeck>(this_02, (Dictionary<string, object> IHDIMAPMCNH) =>
        {
            GameDefine.ESTAGE_TYPE GVar3;
            UserInfo pUVar4;
            UIManager this_00;
            UI_Ready_Deck_List this_01;
            GameInfo this_02;
            List<List<BattleDeckObj>> HFINEAOMDHN;
            UI_Ready_Deck_List.eDECK_TYPE JMGNAOJMGAJ;

            pUVar4 = UserInfo.Instance;
            pUVar4.DeckSetting(IHDIMAPMCNH);
            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Deck_List) as UI_Ready_Deck_List;
            this_02 = GameInfo.Instance;
            GVar3 = this_02.GetStageType();
            if (GVar3 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
            {
                pUVar4 = UserInfo.Instance;
                HFINEAOMDHN = pUVar4.mDeckGroupList;
                JMGNAOJMGAJ = UI_Ready_Deck_List.eDECK_TYPE.WORLD_BOSS_ATTACK;
            }
            else
            {
                pUVar4 = UserInfo.Instance;
                HFINEAOMDHN = pUVar4.mDeckGroupList;
                JMGNAOJMGAJ = UI_Ready_Deck_List.eDECK_TYPE.WORLD_BOSS;
            }
            this_01.CreateDeckList(JMGNAOJMGAJ, HFINEAOMDHN, UI_Ready_Deck_List.eLINE._3);
            return;
        }, true);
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

    public void DoAutoArrange()
    {
        bool bVar1;
        GameDefine.ESTAGE_TYPE GVar2;
        int iVar3;
        ECHAR_ATTACK_RANGE_TYPE GVar4;
        UserInfo this_00;
        CharacterObj[] collection;
        List<CharacterObj> pLVar5;
        GameInfo pGVar6;
        WorldBossAttackManager this_02;
        TableManager pTVar7;
        int iVar8;
        int CKNCLBKBLOG;
        ECHAR_ATTACK_RANGE_TYPE uVar9;
        int iStack_45c;
        CharacterObj GStack_458;
        StageStr GStack_398;
        CharacterObj GStack_2a0;
        CharacterObj GStack_1e0;
        CharacterObj GStack_120;

        this_00 = UserInfo.Instance;
        collection = this_00.GetCharObjs();
        pLVar5 = new(collection);
        pLVar5 = this.GetSortedCharObjs(pLVar5);
        var this_01 = new List<CharacterObj>();
        pGVar6 = GameInfo.Instance;
        GVar2 = pGVar6.GetStageType();
        if (GVar2 != ESTAGE_TYPE.WORLD_BOSS_ATTACK)
        {
            uVar9 = ECHAR_ATTACK_RANGE_TYPE.ROOK;
        LAB_01c6ba70:
            pGVar6 = GameInfo.Instance;
            GStack_398 = pGVar6.CurrentStage;
            iVar8 = GStack_398.mUser_character;
            iVar3 = this_01.Count;
            if ((iVar3) < (iVar8))
            {
                iVar8 = 0;
                do
                {
                    iVar3 = pLVar5.Count;
                    if ((iVar3) <= (iVar8))
                    {
                        bVar1 = (ECHAR_ATTACK_RANGE_TYPE.KNIGHT) < (uVar9);
                        uVar9 = (uVar9) + (1);
                        if (bVar1)
                        {
                            this.DoArrangeAll(this_01);
                            return;
                        }
                        goto LAB_01c6ba70;
                    }
                    pTVar7 = TableManager.Instance;
                    var GStack_398_00 = pLVar5[iVar8];
                    var GStack_2a0_00 = pTVar7.GetCharacterTable(GStack_398_00.mID);
                    CKNCLBKBLOG = GStack_2a0_00.mAttackRangeTableID;
                    pTVar7 = TableManager.Instance;
                    GVar4 = pTVar7.GetAttackRangeType(CKNCLBKBLOG);
                    if (GVar4 == uVar9)
                    {
                        GStack_458 = pLVar5[iVar8];
                        bVar1 = this.IsOverlap(GStack_458, this_01, false);
                        if (!(bVar1))
                        {
                            GStack_398_00 = pLVar5[iVar8];
                            this_01.Add(GStack_398_00);
                            bVar1 = (ECHAR_ATTACK_RANGE_TYPE.KNIGHT) < (uVar9);
                            uVar9 = (uVar9) + (1);
                            if (bVar1)
                            {
                                this.DoArrangeAll(this_01);
                                return;
                            }
                            goto LAB_01c6ba70;
                        }
                    }
                    iVar8 = (iVar8) + (1);
                } while (true);
            }
            this.DoArrangeAll(this_01);
            return;
        }
        iStack_45c = 0;
    LAB_01c6b9f4:
        pGVar6 = GameInfo.Instance;
        GStack_398 = pGVar6.CurrentStage;
        if ((iStack_45c) < (GStack_398.mUser_character))
        {
            iVar8 = 0;
            do
            {
                iVar3 = pLVar5.Count;
                if ((iVar3) <= (iVar8))
                {
                    iStack_45c = (iStack_45c) + (1);
                    goto LAB_01c6b9f4;
                }
                this_02 = WorldBossAttackManager.Instance;
                GStack_120 = pLVar5[iVar8];
                bVar1 = this_02.isBanChar(GStack_120);
                if (!(bVar1))
                {
                    GStack_1e0 = pLVar5[iVar8];
                    bVar1 = this.IsOverlap(GStack_1e0, this_01, false);
                    if (!(bVar1))
                    {
                        GStack_2a0 = pLVar5[iVar8];
                        var GStack_398_01 = GStack_2a0;
                        bVar1 = this_01.Contains(GStack_398_01);
                        if (!(bVar1))
                        {
                            GStack_398_01 = pLVar5[iVar8];
                            this_01.Add(GStack_398_01);
                            iStack_45c = (iStack_45c) + (1);
                            goto LAB_01c6b9f4;
                        }
                    }
                }
                iVar8 = (iVar8) + (1);
            } while (true);
        }
        this.DoArrangeAll(this_01);
        return;
    }

    public void DoReleaseAll()
    {
        this.ClearCharSlots();
        this.SetLeader(new());
        this.CheckAttackRange();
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

    public void ClickBack()
    {
        UIManager pUVar2;
        UI_TopInfo this_00;
        eGOODS[] pUVar4;
        string ppSVar6;

        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_WorldBoss);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Mouse);
        pUVar2 = UIManager.Instance;
        this_00 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
        if ((this.IJJNPDEFMJL) == eTYPE.WORLD_BOSS_ATTACK)
        {
            pUVar4 = new UI_TopInfo.eGOODS[1];
            pUVar4[0] = UI_TopInfo.eGOODS.DIMENSION_ENERGY_ATTACK;
            this_00.ShowOtherType(pUVar4);
            ppSVar6 = "bgm_worldboss_attack_ready";
        }
        else
        {
            if ((this.IJJNPDEFMJL) != (0))
            {
                return;
            }
            pUVar4 = new UI_TopInfo.eGOODS[1];
            pUVar4[0] = UI_TopInfo.eGOODS.DIMENSION_ENERGY;
            this_00.ShowOtherType(pUVar4);
            ppSVar6 = "bgm_worldboss_ready";
        }
        SoundHelper.Play(ppSVar6, 0.0f);
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickBack();
        return;
    }

    public void LoadDeckSetting(List<BattleDeckObj> HFINEAOMDHN)
    {
        bool bVar1;
        int fVar2;
        float fVar3;
        bool bVar4;
        GameDefine.ESTAGE_TYPE GVar5;
        int iVar6;
        UserInfo this_00;
        GameInfo this_01;
        WorldBossAttackManager pWVar8;
        int index;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar12;
        UI_Ready_Arrangement_Slot_MyCharacter this_02;
        BattleDeckObj GStack_458;
        BattleDeckObj GStack_200;

        this.DoReleaseAll();
        bVar1 = false;
        index = 0;
        do
        {
            iVar6 = HFINEAOMDHN.Count;
            if ((iVar6) <= (index))
            {
                if (bVar1)
                {
                    pWVar8 = WorldBossAttackManager.Instance;
                    pWVar8.ShowSeasonBanOverlap();
                }
                this.SetNormalState();
                return;
            }
            this_00 = UserInfo.Instance;
            GStack_200 = HFINEAOMDHN[index];
            var auStack_130 = this_00.GetCharObj(GStack_200.mCharUID);
            fVar2 = auStack_130.mID;
            iVar6 = auStack_130.mUID;
            this_01 = GameInfo.Instance;
            GVar5 = this_01.GetStageType();
            if (GVar5 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
            {
                pWVar8 = WorldBossAttackManager.Instance;
                var auStack_2c0 = auStack_130;
                bVar4 = pWVar8.isSeasonBan(auStack_2c0);
                if (bVar4)
                {
                    bVar1 = true;
                }
                else
                {
                    pWVar8 = WorldBossAttackManager.Instance;
                    var auStack_380 = auStack_130;
                    bVar4 = pWVar8.isUseBanChar(auStack_380);
                    if (((fVar2) != 0) && (!(bVar4)))
                    {
                        pUVar12 = this.MHDLOBAJGLM;
                        var auStack_130_00 = HFINEAOMDHN[index];
                        fVar3 = auStack_130_00.mLocation.x;
                        GStack_200 = HFINEAOMDHN[index];
                        this_02 = pUVar12[(int)fVar3, (int)GStack_200.mLocation.y];
                        bVar4 = this_02 != null;
                        if (bVar4)
                        {
                            var auStack_440 = auStack_130;
                            this_02.SetCharacter(auStack_440);
                            GStack_200 = HFINEAOMDHN[index];
                            this_02.SetLeader((GStack_200.mIsLeader) != (false));
                            GStack_458 = HFINEAOMDHN[index];
                            if ((GStack_458.mIsLeader) != (false))
                            {
                                this.SetLeader(auStack_130);
                            }
                        }
                    }
                }
            }
            else if (fVar2 != 0)
            {
                pUVar12 = this.MHDLOBAJGLM;
                var auStack_130_00 = HFINEAOMDHN[index];
                fVar3 = auStack_130_00.mLocation.x;
                GStack_200 = HFINEAOMDHN[index];
                this_02 = pUVar12[(int)fVar3, (int)GStack_200.mLocation.y];
                bVar4 = this_02 != null;
                if (bVar4)
                {
                    var auStack_440 = auStack_130;
                    this_02.SetCharacter(auStack_440);
                    GStack_200 = HFINEAOMDHN[index];
                    this_02.SetLeader((GStack_200.mIsLeader) != (false));
                    GStack_458 = HFINEAOMDHN[index];
                    if ((GStack_458.mIsLeader) != (false))
                    {
                        this.SetLeader(auStack_130);
                    }
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public UI_Ready_WorldBoss()
    {
        GameObject[,] pGVar1;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar2;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar3;
        WaitForSeconds this_00;

        pGVar1 = new GameObject[5, 7];
        this.GJGLNHFEMCC = pGVar1;
        pGVar1 = new GameObject[5, 7];
        this.JGDKIPGJKKE = pGVar1;
        pUVar2 = new UI_Ready_Arrangement_Slot_MyCharacter[5, 7];
        this.MHDLOBAJGLM = pUVar2;
        pUVar3 = new UI_Ready_Arrangement_Slot_Enemy[5, 7];
        this.JMNKMOMEJIJ = pUVar3;
        this_00 = new(1.0f);
        this.PIKLMHLNAIN = this_00;
        return;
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
        bool bVar4;
        WorldBossAttackManager pWVar5;
        UIManager this_00;
        UI_Ready_Overlap this_01;
        TableManager pTVar6;
        string AHBJNFOEKMG;
        UPTutorialManager this_02;
        TableManager this_03;
        CharacterObj GStack_4d0;
        CharacterObj GStack_290;
        CharacterObj GStack_1d0;
        CharacterTableStr GStack_110;

        if ((this.IJJNPDEFMJL) == eTYPE.WORLD_BOSS_ATTACK)
        {
            pWVar5 = WorldBossAttackManager.Instance;
            GStack_1d0 = EANLOPNHBIE;
            bVar4 = pWVar5.isSeasonBan(GStack_1d0);
            if (bVar4)
            {
                pWVar5 = WorldBossAttackManager.Instance;
                if ((pWVar5) != (null))
                {
                    pWVar5.ShowSeasonBanOverlap();
                    return;
                }
            }
            pWVar5 = WorldBossAttackManager.Instance;
            GStack_290 = EANLOPNHBIE;
            bVar4 = pWVar5.isUseBanChar(GStack_290);
            if (bVar4)
            {
                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Overlap) as UI_Ready_Overlap;
                pTVar6 = TableManager.Instance;
                if ((pTVar6) != (null))
                {
                    AHBJNFOEKMG = pTVar6.GetDescription("worldboss_attack_0015");
                    this_01.Init(UI_Ready_Overlap.eMessageType.CUSTOM, AHBJNFOEKMG);
                    return;
                }
            }
        }
        pGVar1 = this.FNFGNLGLPEC;
        var uVar10 = pGVar1.Equals(EANLOPNHBIE);
        if (!uVar10)
        {
            if ((EANLOPNHBIE.mID) != (0))
            {
                pTVar6 = TableManager.Instance;
                this_03 = TableManager.Instance;
                GStack_110 = this_03.GetCharacterTable(EANLOPNHBIE.mID);
                bVar4 = pTVar6.IsBlockedFunctionControlInt("char_batch_dimmed", GStack_110.mCharacterGroupUID);
                if (bVar4)
                {
                    if ((this.OKANNJAGFLH) != (null))
                    {
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    }
                    return;
                }
            }
            if ((this.CEJDHGKAMBK) != (false))
            {
                var auStack_350 = EANLOPNHBIE;
                var GStack_110_00 = auStack_350;
                var x = this.GetArrangedSlot(GStack_110_00);
                bVar4 = x != null;
                if (bVar4)
                {
                    var auStack_410 = EANLOPNHBIE;
                    GStack_110_00 = auStack_410;
                    this.SetLeader(GStack_110_00);
                    if ((this.OKANNJAGFLH) != (null))
                    {
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    }
                    return;
                }
            }
            this.TurnOffRange();
            this.SetNormalState();
            this.FNFGNLGLPEC = EANLOPNHBIE;
            GStack_4d0 = EANLOPNHBIE;
            this.SetArrangementState(GStack_4d0);
            this.CEJDHGKAMBK = false;
        }
        else
        {
            this_02 = UPTutorialManager.Instance;
            bVar4 = this_02.IsRunning;
            if (!(bVar4))
            {
                this.ClearSeletedChar();
            }
        }
        if ((this.OKANNJAGFLH) != (null))
        {
            this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
        }
        return;
    }

    public override UI_Ready_Arrangement_Slot_MyCharacter GetArrangedSlot(CharacterObj EANLOPNHBIE)
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int lVar10;
        int uVar11;
        int uVar12;
        CharacterObj GStack_1e0;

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
                    var auStack_120 = GStack_1e0;
                    var auStack_2a0 = EANLOPNHBIE;
                    var uVar6 = auStack_120.Equals(auStack_2a0);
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
        CharacterObj pGVar1;
        CharacterObj pGVar2;
        bool bVar3;
        UI_Ready_Slot this_00;
        WorldBossAttackManager pWVar9;
        TableManager this_03;
        TableManager this_04;
        CharacterObj[] pGVar11;
        CharacterObj GStack_4e0;
        CharacterObj GStack_420;
        CharacterObj GStack_2a0;

        this_00 = KPABBBGBLAP.GetComponent<UI_Ready_Slot>();
        pGVar11 = this.FKMGCHPHCGI;
        var GStack_120 = pGVar11[FGNBLEPEEJI];
        GStack_2a0 = GStack_120;
        this_00.SetData(GStack_2a0, this.ClickListSlot, this.ShowPlayerInfo);
        pGVar1 = this_00._HJFDJPOFPHH_k__BackingField;
        var auStack_1e0 = pGVar1;
        var uVar7 = auStack_1e0.Equals(new CharacterObj());
        if (uVar7)
        {
            return;
        }
        pGVar2 = this.FNFGNLGLPEC;
        uVar7 = pGVar2.Equals(new CharacterObj());
        if (!uVar7)
        {
            GStack_120 = pGVar1;
            uVar7 = pGVar2.Equals(GStack_120);
            if (!uVar7)
            {
                if ((this.IJJNPDEFMJL) == eTYPE.WORLD_BOSS_ATTACK)
                {
                    pWVar9 = WorldBossAttackManager.Instance;
                    pGVar11 = this.FKMGCHPHCGI;
                    GStack_120 = pGVar11[FGNBLEPEEJI];
                    GStack_4e0 = GStack_120;
                    bVar3 = pWVar9.isBanChar(GStack_4e0);
                    this_00.SetBan(bVar3);
                }
                else if (this.IJJNPDEFMJL != eTYPE.WORLD_BOSS) goto LAB_01c65974;
                bVar3 = true;
                this_00.SetDimmed(bVar3);
                bVar3 = false;
            }
            else
            {
                this_00.SetDimmed(false);
                bVar3 = true;
            }
        }
        else
        {
            if ((this.IJJNPDEFMJL) == eTYPE.WORLD_BOSS_ATTACK)
            {
                pWVar9 = WorldBossAttackManager.Instance;
                pGVar11 = this.FKMGCHPHCGI;
                GStack_120 = pGVar11[FGNBLEPEEJI];
                GStack_420 = GStack_120;
                bVar3 = pWVar9.isBanChar(GStack_420);
                this_00.SetBan(bVar3);
            }
            else if (this.IJJNPDEFMJL != eTYPE.WORLD_BOSS) goto LAB_01c65974;
            bVar3 = false;
            this_00.SetDimmed(bVar3);
            bVar3 = false;
        }
        this_00.SetSelecting(bVar3);
    LAB_01c65974:
        if ((this_00._HJFDJPOFPHH_k__BackingField.mID) != (0))
        {
            this_03 = TableManager.Instance;
            this_04 = TableManager.Instance;
            var GStack_120_00 = this_04.GetCharacterTable(this_00._HJFDJPOFPHH_k__BackingField.mID);
            bVar3 = this_03.IsBlockedFunctionControlInt("char_batch_dimmed", GStack_120_00.mCharacterGroupUID);
            if (bVar3)
            {
                this_00.SetDimmed(true);
                this_00.SetSelecting(false);
            }
        }
        var auStack_5a0 = pGVar1;
        GStack_120 = auStack_5a0;
        var x = this.GetArrangedSlot(GStack_120);
        bVar3 = x != null;
        this_00.SetSelection(bVar3);
        return;
    }

    public override void SetCharList(GameDefine.ESORT_ORDER LGEMNOIOBAB, GameDefine.ESORT_DIRECTION NJCBOPDJKFA)
    {
        base.SetCharList(LGEMNOIOBAB, NJCBOPDJKFA);
        return;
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

    public void ClearCharSlots()
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar4;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar5;
        int uVar6;
        int uVar7;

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
                pUVar5 = pUVar4[(uVar6), (uVar7)];
                bVar1 = pUVar5 != null;
                if (bVar1)
                {
                    pUVar4 = this.MHDLOBAJGLM;
                    pUVar5 = pUVar4[(uVar6), (uVar7)];
                    pUVar5.SetCharacter(new());
                }
                uVar7 = (uVar7) + (1);
            }
            uVar6 = (uVar6) + (1);
        } while (true);
    }

    public void DoArrangeAll(List<CharacterObj> PHMFKOIKBMB)
    {
        int CKNCLBKBLOG;
        int iVar1;
        List<CharacterObj> this_00;
        TableManager pTVar2;
        CharacterObj item;
        int iVar7;

        iVar1 = PHMFKOIKBMB.Count;
        if ((iVar1) != (0))
        {
            this.DoReleaseAll();
            iVar7 = 0;
            while (true)
            {
                iVar1 = PHMFKOIKBMB.Count;
                if ((iVar1) <= (iVar7))
                {
                    break;
                }
                pTVar2 = TableManager.Instance;
                var auStack_120 = PHMFKOIKBMB[iVar7];
                var auStack_2a0 = pTVar2.GetCharacterTable(auStack_120.mID);
                if ((auStack_2a0.mCharacterStatType) == ECHARACTER_STAT_TYPE.ATTACK)
                {
                    var auStack_1e0 = PHMFKOIKBMB[iVar7];
                    PHMFKOIKBMB.RemoveAt(iVar7);
                    var auStack_360 = auStack_1e0;
                    auStack_120 = auStack_360;
                    item = auStack_120;
                    PHMFKOIKBMB.Insert(0, item);
                    break;
                }
                iVar7 = (iVar7) + (1);
            }
            this.ArrangeAuto(PHMFKOIKBMB);
            this_00 = new();
            iVar7 = 0;
            while (true)
            {
                iVar1 = PHMFKOIKBMB.Count;
                if ((iVar1) <= (iVar7))
                {
                    break;
                }
                pTVar2 = TableManager.Instance;
                var auStack_120 = PHMFKOIKBMB[iVar7];
                var auStack_2a0 = pTVar2.GetCharacterTable(auStack_120.mID);
                CKNCLBKBLOG = auStack_2a0.mLeaderSkillTableID;
                if ((auStack_2a0.mLeaderSkillTableID) != (0))
                {
                    pTVar2 = TableManager.Instance;
                    var auStack_120_00 = pTVar2.GetSkillTable(CKNCLBKBLOG);
                    if (auStack_120_00.mIsLeaderSkill != false && (auStack_120_00.mLeaderSkillActiveChapterTypeEnum == ESKILL_CHATER_TYPE.GUILD_BATTLE || auStack_120_00.mLeaderSkillActiveChapterTypeEnum == ESKILL_CHATER_TYPE.NONE))
                    {
                        auStack_120 = PHMFKOIKBMB[iVar7];
                        this_00.Add(auStack_120);
                    }
                }
                iVar7 = (iVar7) + (1);
            }
            iVar1 = this_00.Count;
            CharacterObj puVar4;
            if ((iVar1) == (0))
            {
                var auStack_2a0 = PHMFKOIKBMB[0];
                var auStack_420 = auStack_2a0;
                puVar4 = auStack_420;
            }
            else
            {
                var auStack_2a0 = this.GetCharObj_Leader(this_00);
                var auStack_4e0 = auStack_2a0;
                puVar4 = auStack_4e0;
            }
            var auStack_120_01 = puVar4;
            this.SetLeader(auStack_120_01);
            this.ClearSeletedChar();
            SoundHelper.Play("se_ui_dungeon 01_standby_02", 0.0f);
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
        UI_Ready_Arrangement_Slot_MyCharacter pUVar6;
        List<CharacterPlacementTableStr> this_03;
        int uVar12;
        int uVar13;
        int iVar14;
        int iVar15;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar16;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar18;
        UI_Ready_Arrangement_Slot_Enemy this_04;
        PlacementTableStr GVar21;
        Vector2 VVar22;
        Vector2 VVar23;
        CharacterPlacementTableStr GStack_690;
        CharacterPlacementTableStr GStack_518;
        CharacterPlacementTableStr GStack_3a0;
        StageStr GStack_228;

        uVar12 = 0;
        while (true)
        {
            iVar4 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar4) <= (uVar12))
            {
                break;
            }
            uVar13 = 0;
            while (true)
            {
                iVar4 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar4) <= (uVar13))
                {
                    break;
                }
                pUVar16 = this.MHDLOBAJGLM;
                pUVar6 = pUVar16[(uVar12), (uVar13)];
                bVar3 = pUVar6 != null;
                if (bVar3)
                {
                    pUVar16 = this.MHDLOBAJGLM;
                    pUVar16[(uVar12), (uVar13)].SetInAttackRange(false);
                }
                uVar13 = (uVar13) + (1);
            }
            uVar12 = (uVar12) + (1);
        }
        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        var GStack_3a0_00 = this_01.CurrentStage;
        iVar4 = this.PNEMAOGMCHC;
        GStack_228 = GStack_3a0_00;
        GVar21 = this_00.GetPlacementTable(GStack_228, iVar4);
        this_03 = GVar21.mCharacterPlacementList;
        if ((this_03) != (null))
        {
            iVar4 = this_03.Count;
            if ((0) < (iVar4))
            {
                iVar14 = 0;
                do
                {
                    GStack_3a0 = this_03[iVar14];
                    fVar2 = GStack_3a0.mStartPositionX;
                    GStack_518 = this_03[iVar14];
                    fVar1 = GStack_518.mStartPositionY;
                    GStack_690 = this_03[iVar14];
                    VVar22.y = fVar1;
                    VVar22.x = fVar2;
                    pLVar5 = this.GetAttackRanges(GStack_690.mCharacterTableID, VVar22, EDIRECTION.DIRECTION_DOWN);
                    iVar15 = 0;
                    while (true)
                    {
                        iVar4 = pLVar5.Count;
                        if ((iVar4) <= (iVar15))
                        {
                            break;
                        }
                        pUVar16 = this.MHDLOBAJGLM;
                        VVar22 = pLVar5[iVar15];
                        VVar23 = pLVar5[iVar15];
                        pUVar6 = pUVar16[((int)VVar22.x), ((int)VVar23.y)];
                        bVar3 = pUVar6 != null;
                        if (bVar3)
                        {
                            var auStack_130 = pUVar6.mCharObj;
                            var uVar10 = auStack_130.Equals(new CharacterObj());
                            if (!uVar10)
                            {
                                pUVar6.SetInAttackRange(true);
                            }
                        }
                        iVar15 = (iVar15) + (1);
                    }
                    iVar14 = (iVar14) + (1);
                    iVar4 = this_03.Count;
                } while ((iVar14) < (iVar4));
            }
            uVar12 = 0;
            while (true)
            {
                iVar4 = this.JMNKMOMEJIJ.GetLength(0);
                if ((iVar4) <= (uVar12))
                {
                    break;
                }
                uVar13 = 0;
                while (true)
                {
                    iVar4 = this.JMNKMOMEJIJ.GetLength(1);
                    if ((iVar4) <= (uVar13))
                    {
                        break;
                    }
                    pUVar18 = this.JMNKMOMEJIJ;
                    pUVar18[(uVar12), (uVar13)].SetInAttackRange(false);
                    uVar13 = (uVar13) + (1);
                }
                uVar12 = (uVar12) + (1);
            }
            this_02 = this.GetValidCharSlots();
            iVar14 = 0;
            while (true)
            {
                iVar4 = this_02.Count;
                if ((iVar4) <= (iVar14))
                {
                    break;
                }
                pUVar6 = this_02[iVar14];
                var GStack_3a0_01 = pUVar6.mCharObj;
                iVar4 = GStack_3a0_01.mID;
                pUVar6 = this_02[iVar14];
                VVar22 = pUVar6.V2Position;
                pLVar5 = this.GetAttackRanges(iVar4, VVar22, EDIRECTION.DIRECTION_UP);
                iVar15 = 0;
                while (true)
                {
                    iVar4 = pLVar5.Count;
                    if ((iVar4) <= (iVar15))
                    {
                        break;
                    }
                    pUVar18 = this.JMNKMOMEJIJ;
                    VVar22 = pLVar5[iVar15];
                    VVar23 = pLVar5[iVar15];
                    this_04 = pUVar18[((int)VVar22.x), ((int)VVar23.y)];
                    var uVar10 = this_04.EnemyTable.Equals(new CharacterPlacementTableStr());
                    if (!uVar10)
                    {
                        this_04.SetInAttackRange(true);
                    }
                    iVar15 = (iVar15) + (1);
                }
                iVar14 = (iVar14) + (1);
            }
        }
        return;
    }

    public void ClickArrangedSlot(UI_Ready_Arrangement_Slot_MyCharacter.eSTATE DJGCFHHJPLL, CharacterObj EANLOPNHBIE, Vector2 POPOPJDMDDO)
    {
        bool bVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        int iVar4;
        ECHAR_ATTACK_RANGE_TYPE EODEHPPLFGM;
        WorldBossManager pWVar5;
        GameInfo pGVar6;
        TableManager pTVar7;
        UPTutorialManager this_00;
        UI_Ready_Arrangement_Slot_MyCharacter this_01;
        List<CharacterObj> pLVar13;
        UIManager pUVar14;
        IEnumerator routine;
        Coroutine pCVar15;
        WorldBossManager this_03;
        CharacterObj pGVar17;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar22;
        float fVar24;
        float fVar25;
        CharacterObj GStack_ea8;
        CharacterObj GStack_d28;
        CharacterObj GStack_c68;
        CharacterObj GStack_ba8;
        CharacterObj GStack_ae8;
        CharacterTableStr GStack_a28;
        CharacterObj GStack_970;
        CharacterObj GStack_8b0;
        CharacterObj GStack_7f0;
        CharacterObj GStack_730;
        CharacterObj GStack_670;
        CharacterObj GStack_5b0;
        CharacterObj GStack_4f0;
        CharacterObj GStack_430;
        CharacterObj GStack_370;
        CharacterObj GStack_2b0;
        CharacterObj GStack_1f0;
        CharacterObj GStack_130;
        bool uVar11;

        fVar25 = POPOPJDMDDO.y;
        fVar24 = POPOPJDMDDO.x;
        switch (DJGCFHHJPLL)
        {
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL:
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX:
                if ((this.IJJNPDEFMJL) == eTYPE.WORLD_BOSS_ATTACK)
                {
                    GStack_430 = this.FNFGNLGLPEC;
                    pLVar13 = this.GetArrangedChars();
                    bVar2 = this.IsOverlap(GStack_430, pLVar13, false);
                    if (bVar2)
                    {
                        this.ShowOverlapPopup();
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    this.FNFGNLGLPEC = EANLOPNHBIE;
                    uVar11 = this.FNFGNLGLPEC.Equals(new CharacterObj());
                    if (uVar11)
                    {
                        this.ClearSeletedChar();
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    GStack_4f0 = EANLOPNHBIE;
                    pGVar17 = GStack_4f0;
                }
                else
                {
                    if ((this.IJJNPDEFMJL) != (0))
                    {
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    GStack_1f0 = this.FNFGNLGLPEC;
                    pLVar13 = this.GetArrangedChars();
                    bVar2 = this.IsOverlap(GStack_1f0, pLVar13, false);
                    if (bVar2)
                    {
                        this.ShowOverlapPopup();
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    uVar11 = this.FNFGNLGLPEC.Equals(new CharacterObj());
                    if (!uVar11)
                    {
                        pWVar5 = WorldBossManager.Instance;
                        GStack_130 = this.FNFGNLGLPEC;
                        GStack_2b0 = GStack_130;
                        bVar2 = pWVar5.IsValidPos(GStack_2b0, POPOPJDMDDO);
                        if (!(bVar2))
                        {
                            pWVar5 = WorldBossManager.Instance;
                            this_03 = WorldBossManager.Instance;
                            EODEHPPLFGM = this_03.GetRangeType(POPOPJDMDDO);
                            pWVar5.ShowNonvalidPos(EODEHPPLFGM);
                            this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                            return;
                        }
                    }
                    this.FNFGNLGLPEC = EANLOPNHBIE;
                    uVar11 = this.FNFGNLGLPEC.Equals(new CharacterObj());
                    if (uVar11)
                    {
                        this.ClearSeletedChar();
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    GStack_370 = EANLOPNHBIE;
                    pGVar17 = GStack_370;
                }
                this.SetArrangementState(pGVar17);
                routine = this.StartTurnOnRange(EANLOPNHBIE.mID, POPOPJDMDDO, EDIRECTION.DIRECTION_UP);
                pCVar15 = this.StartCoroutine(routine);
                this.CELHOLKNMOJ = pCVar15;
                this.HAJCHLCHPKB.SetEffect(true);
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.PLACE:
                pGVar6 = GameInfo.Instance;
                GVar3 = pGVar6.GetStageType();
                pGVar17 = this.FNFGNLGLPEC;
                if (GVar3 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
                {
                    GStack_5b0 = pGVar17;
                    pLVar13 = this.GetArrangedChars();
                    bVar2 = this.IsOverlap(GStack_5b0, pLVar13, false);
                    if (!(bVar2))
                    {
                        GStack_670 = pGVar17;
                        pGVar17 = GStack_670;
                        this.ArrangeCharacter(pGVar17, POPOPJDMDDO, true);
                        this.ClearSeletedChar();
                        SoundHelper.Play("se_ui_dungeon 02_install", 0.0f);
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                }
                else
                {
                    GStack_730 = pGVar17;
                    pLVar13 = this.GetArrangedChars();
                    bVar2 = this.IsOverlap(GStack_730, pLVar13, false);
                    if (!(bVar2))
                    {
                        GStack_130 = pGVar17;
                        pLVar13 = this.GetArrangedChars();
                        GStack_7f0 = GStack_130;
                        bVar2 = this.IsOverlapDirection(GStack_7f0, pLVar13);
                        if (bVar2)
                        {
                            pUVar14 = UIManager.Instance;
                            var this_02 = pUVar14.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Overlap) as UI_Ready_Overlap;
                            this_02.Init(UI_Ready_Overlap.eMessageType.OVERLAP_DIRECTION, string.Empty);
                            this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                            return;
                        }
                        GStack_8b0 = pGVar17;
                        pGVar17 = GStack_8b0;
                        this.ArrangeCharacter(pGVar17, POPOPJDMDDO, true);
                        this.ClearSeletedChar();
                        SoundHelper.Play("se_ui_dungeon 02_install", 0.0f);
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                }
                this.ShowOverlapPopup();
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE:
                pGVar6 = GameInfo.Instance;
                GVar3 = pGVar6.GetStageType();
                pGVar17 = this.FNFGNLGLPEC;
                if (GVar3 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
                {
                    GStack_970 = pGVar17;
                    pLVar13 = this.GetArrangedChars();
                    bVar2 = this.IsOverlap(GStack_970, pLVar13, false);
                    if (bVar2)
                    {
                        pTVar7 = TableManager.Instance;
                        pUVar22 = this.MHDLOBAJGLM;
                        GStack_130 = pUVar22[((int)fVar24), ((int)fVar25)].mCharObj;
                        var auStack_f68 = pTVar7.GetCharacterTable(GStack_130.mID);
                        pTVar7 = TableManager.Instance;
                        GStack_a28 = pTVar7.GetCharacterTable(this.FNFGNLGLPEC.mID);
                        if ((auStack_f68.mCharacterGroupUID) != (GStack_a28.mCharacterGroupUID))
                        {
                            this.ShowOverlapPopup();
                            this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                            return;
                        }
                    }
                    GStack_ae8 = pGVar17;
                    pGVar17 = GStack_ae8;
                }
                else
                {
                    GStack_ba8 = pGVar17;
                    pLVar13 = this.GetArrangedChars();
                    bVar2 = this.IsOverlap(GStack_ba8, pLVar13, false);
                    if (bVar2)
                    {
                        pTVar7 = TableManager.Instance;
                        pUVar22 = this.MHDLOBAJGLM;
                        GStack_130 = pUVar22[((int)fVar24), ((int)fVar25)].mCharObj;
                        var auStack_f68 = pTVar7.GetCharacterTable(GStack_130.mID);
                        pTVar7 = TableManager.Instance;
                        GStack_a28 = pTVar7.GetCharacterTable(this.FNFGNLGLPEC.mID);
                        if ((auStack_f68.mCharacterGroupUID) != (GStack_a28.mCharacterGroupUID))
                        {
                            this.ShowOverlapPopup();
                            this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                            return;
                        }
                    }
                    pTVar7 = TableManager.Instance;
                    pUVar22 = this.MHDLOBAJGLM;
                    GStack_130 = pUVar22[((int)fVar24), ((int)fVar25)].mCharObj;
                    var auStack_f68_00 = pTVar7.GetCharacterTable(GStack_130.mID);
                    pTVar7 = TableManager.Instance;
                    GStack_a28 = pTVar7.GetCharacterTable(this.FNFGNLGLPEC.mID);
                    if ((auStack_f68_00.mCharacterGroupUID) != (GStack_a28.mAttackRangeTableID))
                    {
                        GStack_130 = pGVar17;
                        pLVar13 = this.GetArrangedChars();
                        GStack_c68 = GStack_130;
                        bVar2 = this.IsOverlapDirection(GStack_c68, pLVar13);
                        if (bVar2)
                        {
                            pUVar14 = UIManager.Instance;
                            var this_02 = pUVar14.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Overlap) as UI_Ready_Overlap;
                            this_02.Init(UI_Ready_Overlap.eMessageType.OVERLAP_DIRECTION, string.Empty);
                            this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                            return;
                        }
                    }
                    GStack_d28 = pGVar17;
                    pGVar17 = GStack_d28;
                }
                this.ArrangeCharacter(pGVar17, POPOPJDMDDO, true);
                this.ClearSeletedChar();
                SoundHelper.Play("se_ui_dungeon 02_install", 0.0f);
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.SELECTED:
                this_00 = UPTutorialManager.Instance;
                bVar2 = this_00.IsRunning;
                if (bVar2)
                {
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
                var auStack_de8 = EANLOPNHBIE;
                GStack_130 = auStack_de8;
                this_01 = this.GetArrangedSlot(GStack_130);
                GStack_130 = new();
                GStack_ea8 = GStack_130;
                this_01.SetCharacter(GStack_ea8);
                this.ClearSeletedChar();
                pLVar13 = this.GetArrangedChars();
                iVar4 = pLVar13.Count;
                if ((0) < (iVar4))
                {
                    GStack_130 = this.mLeader0;
                    var auStack_f68 = GStack_130;
                    uVar11 = EANLOPNHBIE.Equals(auStack_f68);
                    if (!uVar11)
                    {
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    pLVar13 = this.GetArrangedChars();
                    pLVar13 = this.GetSortedCharObjs(pLVar13);
                    auStack_f68 = pLVar13[0];
                    var auStack_1028 = auStack_f68;
                    GStack_130 = auStack_1028;
                    break;
                }
                GStack_130 = new();
                break;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.WAIT_LEADER:
                uVar11 = EANLOPNHBIE.Equals(new CharacterObj());
                if (uVar11)
                {
                    this.ClearSeletedChar();
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
                var auStack_10e8 = EANLOPNHBIE;
                GStack_130 = auStack_10e8;
                break;
            default:
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
        }
        this.SetLeader(GStack_130);
        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
        return;
    }

    public void ClickLeaderSlot()
    {
        CharacterObj pGVar1;
        bool bVar2;
        int iVar3;
        List<CharacterObj> this_00;
        UI_Ready_LeaderSlot this_01;

        pGVar1 = this.FNFGNLGLPEC;
        var uVar6 = pGVar1.Equals(new CharacterObj());
        if (!uVar6)
        {
            var auStack_1c0 = pGVar1;
            var auStack_100 = auStack_1c0;
            var x = this.GetArrangedSlot(auStack_100);
            bVar2 = x != null;
            if (bVar2)
            {
                var auStack_280 = pGVar1;
                auStack_100 = auStack_280;
                this.SetLeader(auStack_100);
            }
        }
        else
        {
            this_00 = this.GetArrangedChars();
            iVar3 = this_00.Count;
            if ((0) < (iVar3))
            {
                bVar2 = this.CEJDHGKAMBK;
                this.CEJDHGKAMBK = !bVar2;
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

    public List<CharacterObj> GetArrangedChars()
    {
        bool bVar1;
        int iVar2;
        List<CharacterObj> this_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar10;
        int uVar11;
        CharacterObj GStack_2a0;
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
                x = pUVar8[(lVar12), (uVar11)];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    GStack_120 = pUVar8[(lVar12), (uVar11)].mCharObj;
                    var auStack_1e0 = GStack_120;
                    var uVar6 = auStack_1e0.Equals(new CharacterObj());
                    if (!uVar6)
                    {
                        pUVar8 = this.MHDLOBAJGLM;
                        GStack_2a0 = pUVar8[(lVar12), (uVar11)].mCharObj;
                        GStack_120 = GStack_2a0;
                        this_00.Add(GStack_120);
                    }
                }
                uVar11 = (uVar11) + (1);
            }
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public void SetArrangementState(CharacterObj EANLOPNHBIE)
    {
        List<CharacterObj> pLVar1;

        pLVar1 = this.GetArrangedChars();

        var unaff_x19 = EANLOPNHBIE;
        var unaff_x20 = this;

        // FUN_01c6800c
        bool bVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        int iVar4;
        GameInfo pGVar5;
        List<CharacterObj> pLVar6;
        WorldBossManager this_01;
        TableManager pTVar12;
        UI_Ready_Arrangement_Slot_MyCharacter.eSTATE DJGCFHHJPLL;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar13;
        UI_Ready_Arrangement_Slot_MyCharacter this_00;
        int uVar15;
        int uVar16;
        bool uVar10;

        pGVar5 = GameInfo.Instance;
        var stack0x000003c8 = pGVar5.CurrentStage;
        pLVar6 = unaff_x20.GetArrangedChars();
        var stack0x00000308 = stack0x000003c8;
        unaff_x20.IsOverlap(unaff_x19, pLVar6, false);
        uVar16 = 0;
        do
        {
            iVar4 = unaff_x20.MHDLOBAJGLM.GetLength(0);
            if ((iVar4) <= (uVar16))
            {
                return;
            }
            uVar15 = 0;
            var unaff_x29_58 = uVar16;
            while (true)
            {
                iVar4 = unaff_x20.MHDLOBAJGLM.GetLength(1);
                if ((iVar4) <= (uVar15))
                {
                    break;
                }
                pUVar13 = unaff_x20.MHDLOBAJGLM;
                this_00 = pUVar13[(unaff_x29_58), (uVar15)];
                bVar2 = this_00 != null;
                if (bVar2)
                {
                    pGVar5 = GameInfo.Instance;
                    GVar3 = pGVar5.GetStageType();
                    if (GVar3 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
                    {
                        var stack0x000003c8_00 = unaff_x19;
                        pLVar6 = unaff_x20.GetArrangedChars();
                        var stack0x00000248 = stack0x000003c8_00;
                        bVar2 = unaff_x20.IsOverlap(stack0x00000248, pLVar6, false);
                        if (bVar2)
                        {
                            stack0x000003c8_00 = this_00.mCharObj;
                            var stack0x000004c0_00 = stack0x000003c8_00;
                            uVar10 = stack0x000004c0_00.Equals(new CharacterObj());
                            if (!uVar10)
                            {
                                pTVar12 = TableManager.Instance;
                                var stack0x00000188_00 = pTVar12.GetCharacterTable(unaff_x19.mID);
                                pTVar12 = TableManager.Instance;
                                stack0x000003c8_00 = this_00.mCharObj;
                                var stack0x000000d0 = pTVar12.GetCharacterTable(stack0x000003c8_00.mID);
                                if ((stack0x00000188_00.mCharacterGroupUID) == stack0x000000d0.mCharacterGroupUID)
                                {
                                    DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE;
                                    this_00.SetState(DJGCFHHJPLL);
                                    uVar15 = (uVar15) + (1);
                                    continue;
                                }
                            }
                            DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX;
                            this_00.SetState(DJGCFHHJPLL);
                            uVar15 = (uVar15) + (1);
                            continue;
                        }
                        stack0x000003c8_00 = this_00.mCharObj;
                        var stack0x000004c0 = stack0x000003c8_00;
                        var stack0x00000188 = unaff_x19;
                        uVar10 = stack0x000004c0.Equals(stack0x00000188);
                        if (!uVar10)
                        {
                            stack0x000003c8_00 = this_00.mCharObj;
                            stack0x000004c0 = stack0x000003c8_00;
                            uVar10 = stack0x000004c0.Equals(new CharacterObj());
                            if (!uVar10)
                            {
                                DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE;
                            }
                            else
                            {
                                DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.PLACE;
                            }
                        }
                        else
                        {
                            DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.SELECTED;
                        }
                    }
                    else
                    {
                        this_01 = WorldBossManager.Instance;
                        var stack0x000003c8_01 = unaff_x19;
                        var stack0x00000188 = new Vector2(uVar16, uVar15);
                        var stack0x00000010 = stack0x000003c8_01;
                        bVar2 = this_01.IsValidPos(stack0x00000010, stack0x00000188);
                        if (bVar2)
                        {
                            stack0x000003c8_01 = this_00.mCharObj;
                            var stack0x000004c0 = stack0x000003c8_01;
                            var stack0x00000188_00 = unaff_x19;
                            uVar10 = stack0x000004c0.Equals(stack0x00000188_00);
                            if (!uVar10)
                            {
                                stack0x000003c8_01 = this_00.mCharObj;
                                stack0x000004c0 = stack0x000003c8_01;
                                uVar10 = stack0x000004c0.Equals(new CharacterObj());
                                if (!uVar10)
                                {
                                    DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE;
                                }
                                else
                                {
                                    DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.PLACE;
                                }
                            }
                            else
                            {
                                DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.SELECTED;
                            }
                        }
                        else
                        {
                            DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX;
                        }
                    }
                    this_00.SetState(DJGCFHHJPLL);
                }
                uVar15 = (uVar15) + (1);
            }
            uVar16 = (uVar16) + (1);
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

    public void SetNormalState()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        List<CharacterObj> this_00;
        GameInfo this_01;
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
                if ((this.FKMGCHPHCGI) != (null))
                {
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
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
                x = pUVar5[(uVar6), (uVar7)];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar5 = this.MHDLOBAJGLM;
                    pUVar5[(uVar6), (uVar7)].SetState((iVar2) == (GStack_158.mUser_character) ? UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX : UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL);
                }
                uVar7 = (uVar7) + (1);
            }
            uVar6 = (uVar6) + (1);
        } while (true);
    }

    public void SetRound(int JALOEOJMAMF)
    {
        List<Vector2> this_00;
        float fVar1;
        int iVar3;
        TableManager pTVar4;
        GameInfo pGVar5;
        WaveManager this_01;
        string LNENGBAHBKI;
        List<CharacterPlacementTableStr> this_03;
        int uVar8;
        UILabel pUVar9;
        GameObject[,] pGVar10;
        GameObject pGVar11;
        int uVar12;
        int iVar13;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar14;
        UI_Ready_Arrangement_Slot_Enemy this_04;
        PlacementTableStr GVar17;
        Vector2 VVar18;
        Vector2 VVar19;
        CharacterPlacementTableStr GStack_af8;
        CharacterPlacementTableStr GStack_980;
        CharacterTableStr GStack_808;
        CharacterPlacementTableStr GStack_750;
        CharacterPlacementTableStr GStack_5d8;
        int iStack_74;

        this.PNEMAOGMCHC = JALOEOJMAMF;
        pTVar4 = TableManager.Instance;
        pGVar5 = GameInfo.Instance;
        var auStack_460 = pGVar5.CurrentStage;
        var GStack_2e8 = auStack_460;
        GVar17 = pTVar4.GetPlacementTable(GStack_2e8, JALOEOJMAMF);
        this_03 = GVar17.mCharacterPlacementList;
        if ((this_03) != (null))
        {
            uVar8 = 0;
            while (true)
            {
                iVar3 = this.JMNKMOMEJIJ.GetLength(0);
                if ((iVar3) <= (uVar8))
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
                    pUVar14 = this.JMNKMOMEJIJ;
                    pGVar11 = pUVar14[(uVar8), (uVar12)].gameObject;
                    UtilityClass.SetActiveSafe(pGVar11, false);
                    uVar12 = (uVar12) + (1);
                }
                uVar8 = (uVar8) + (1);
            }
            iVar3 = this_03.Count;
            pGVar5 = GameInfo.Instance;
            auStack_460 = pGVar5.CurrentStage;
            if ((auStack_460.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
            {
                this_01 = WaveManager.Instance;
                iVar3 = this_01.GetAppearBattlePawnCount();
            }
            if ((iVar3) < (1))
            {
                iStack_74 = 0;
            }
            else
            {
                iVar13 = 0;
                do
                {
                    var auStack_460_00 = this_03[iVar13];
                    fVar1 = auStack_460_00.mStartPositionX;
                    GStack_5d8 = this_03[iVar13];
                    var VStack_80 = new Vector2(fVar1, GStack_5d8.mStartPositionY);
                    pTVar4 = TableManager.Instance;
                    GStack_750 = this_03[iVar13];
                    GStack_808 = pTVar4.GetCharacterTable(GStack_750.mCharacterTableID);
                    var GStack_138 = GStack_808;
                    pUVar14 = this.JMNKMOMEJIJ;
                    this_04 = pUVar14[((int)VStack_80.x), ((int)VStack_80.y)];
                    GStack_980 = this_03[iVar13];
                    var bVar2 = Inlined.FUN_01a25b84(GStack_138);
                    GStack_af8 = GStack_980;
                    this_04.SetData(GStack_af8, this.TurnOnRange, !bVar2);
                    iVar13 = (iVar13) + (1);
                } while ((iVar3) != (iVar13));
                iStack_74 = 0;
                if ((0) < (iVar3))
                {
                    iVar13 = 0;
                    do
                    {
                        pTVar4 = TableManager.Instance;
                        var auStack_460_00 = this_03[iVar13];
                        var GStack_5d8_00 = pTVar4.GetCharacterTable(auStack_460_00.mCharacterTableID);
                        var GStack_1f0 = GStack_5d8_00;
                        var uVar7 = Inlined.FUN_01a25b94(GStack_1f0);
                        if (!uVar7)
                        {
                            iStack_74 = (iStack_74) + (1);
                        }
                        iVar13 = (iVar13) + (1);
                    } while ((iVar3) != (iVar13));
                }
            }
            pUVar9 = this.AMMEJJHOBBK;
            LNENGBAHBKI = Inlined.FUN_024e61d4(iStack_74);
            pUVar9.text = LNENGBAHBKI;
            uVar8 = 0;
            while (true)
            {
                iVar3 = this.JGDKIPGJKKE.GetLength(0);
                if ((iVar3) <= (uVar8))
                {
                    break;
                }
                uVar12 = 0;
                while (true)
                {
                    iVar3 = this.JGDKIPGJKKE.GetLength(1);
                    if ((iVar3) <= (uVar12))
                    {
                        break;
                    }
                    pGVar10 = this.JGDKIPGJKKE;
                    pGVar11 = pGVar10[(uVar8), (uVar12)];
                    UtilityClass.SetActiveSafe(pGVar11, false);
                    uVar12 = (uVar12) + (1);
                }
                uVar8 = (uVar8) + (1);
            }
            pGVar5 = GameInfo.Instance;
            var auStack_460_01 = pGVar5.GetMapTableByRound(JALOEOJMAMF);
            this_00 = auStack_460_01.mBlockTileList;
            iVar13 = 0;
            while (true)
            {
                iVar3 = this_00.Count;
                if ((iVar3) <= (iVar13))
                {
                    break;
                }
                pGVar10 = this.JGDKIPGJKKE;
                VVar18 = this_00[iVar13];
                VVar19 = this_00[iVar13];
                pGVar11 = pGVar10[((int)VVar18.x), ((int)VVar19.y)];
                UtilityClass.SetActiveSafe(pGVar11, true);
                iVar13 = (iVar13) + (1);
            }
            pUVar9 = this.NADEEDOBENL;
            pTVar4 = TableManager.Instance;
            pGVar5 = GameInfo.Instance;
            auStack_460 = pGVar5.CurrentStage;
            var method_00 = pTVar4.GetDescription(auStack_460.mProperty_Summary);
            pUVar9.text = method_00;
            this.CheckAttackRange();
            this.TurnOffRange();
            this.SetChainSkillState(this.MHDLOBAJGLM, this.JMNKMOMEJIJ);
        }
        return;
    }

    public void StartBattle()
    {
        bool bVar1;
        WorldBossManager pWVar2;
        GameInfo pGVar3;
        List<CharacterObj> IAJBENMNGCK;
        TableManager pTVar4;
        WorldBossAttackManager pWVar5;
        WorldBossAttackManager pAVar6;
        CommonMessageBox pCVar7;
        string pSVar8;
        string pSVar12;
        ChapterStr GStack_d8;

        if ((this.IJJNPDEFMJL) == eTYPE.WORLD_BOSS_ATTACK)
        {
            pWVar5 = WorldBossAttackManager.Instance;
            bVar1 = pWVar5.IsOpened();
            if (!(bVar1))
            {
                pWVar5 = WorldBossAttackManager.Instance;
                pWVar5.ShowNonSeason();
                return;
            }
            bVar1 = UIUtilityClass.IsEnoughSlot(1);
            if (bVar1)
            {
                pAVar6 = WorldBossAttackManager.Instance;
                bVar1 = pAVar6.mLastUserNickName.Equals(string.Empty);
                if (!(bVar1))
                {
                    pCVar7 = CommonMessageBox.Instance;
                    pTVar4 = TableManager.Instance;
                    pSVar8 = pTVar4.GetDescription("worldboss_attack_0018");
                    pCVar7.ShowOk(pSVar8, string.Empty, string.Empty, (UI_MessageBox.Action HAIGDEJKPGC) =>
                    {
                        if ((HAIGDEJKPGC) != (UI_MessageBox.Action.OKorNO))
                        {
                            return;
                        }
                        this.ClickBack();
                        return;
                    });
                    return;
                }
                var pMVar10_00 = this.GetArrangedChars();
                bVar1 = this.IsValidStart(pMVar10_00, true);
                if (!(bVar1))
                {
                    return;
                }
                pMVar10_00 = this.GetArrangedChars();
                bVar1 = this.IsSatisfiedLeaderSkill(pMVar10_00);
                if (bVar1)
                {
                    this.InnerStartBattle();
                    return;
                }
                pCVar7 = CommonMessageBox.Instance;
                pTVar4 = TableManager.Instance;
                pSVar8 = pTVar4.GetDescription("battleready0062");
                pSVar12 = string.Empty;
                pCVar7.ShowYesNo(pSVar8, pSVar12, pSVar12, (UI_MessageBox.Action JPJMAICOPIE) =>
                {
                    if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                    {
                        this.InnerStartBattle();
                        return;
                    }
                    return;
                });
            }
            else
            {
                pTVar4 = TableManager.Instance;
                pSVar8 = pTVar4.GetDescription("common_msg0013");
                pCVar7 = CommonMessageBox.Instance;
                pSVar12 = string.Empty;
                pCVar7.ShowYesNo(pSVar8, pSVar12, pSVar12, (UI_MessageBox.Action HAIGDEJKPGC) =>
                {
                    ToReverse pTVar1;
                    GameInfo this_00;
                    StageStr GStack_128;
                    int iStack_24;

                    if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                    {
                        pTVar1 = ToReverse.Begin(Goto.Type.StageNotReady);
                        pTVar1 = pTVar1.GotoType(Goto.Type.Char, 0, 0);
                        this_00 = GameInfo.Instance;
                        GStack_128 = this_00.CurrentStage;
                        iStack_24 = GStack_128.mID;
                        pTVar1 = pTVar1.Parameter(iStack_24, null, true);
                        pTVar1.End();
                    }
                    return;
                });
            }
            return;
        }
        if ((this.IJJNPDEFMJL) != (0))
        {
            return;
        }
        pWVar2 = WorldBossManager.Instance;
        pGVar3 = GameInfo.Instance;
        GStack_d8 = pGVar3.CurrentChapter;
        bVar1 = pWVar2.IsOpened(GStack_d8.mID);
        if (!(bVar1))
        {
            pWVar2 = WorldBossManager.Instance;
            if ((pWVar2) != (null))
            {
                pWVar2.ShowNonSeason();
                return;
            }
        }
        IAJBENMNGCK = this.GetArrangedChars();
        bVar1 = this.IsValidStart(IAJBENMNGCK, true);
        if (!(bVar1))
        {
            return;
        }
        pGVar3 = GameInfo.Instance;
        GStack_d8 = pGVar3.CurrentChapter;
        if ((GStack_d8.mType) == ChapterType.Equipment)
        {
            bVar1 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.EQUIP, 0);
            if (!(bVar1))
            {
                pCVar7 = CommonMessageBox.Instance;
                pTVar4 = TableManager.Instance;
                pSVar8 = pTVar4.GetDescription("letter_sys_008");
                pSVar12 = string.Empty;
                pCVar7.ShowYesNo(pSVar8, pSVar12, pSVar12, (UI_MessageBox.Action JPJMAICOPIE) =>
                {
                    ActionPack HOEKIKJFBFP;
                    bool bVar1;
                    TableManager this_00;
                    UIManager this_01;
                    ActionPack TStack_30;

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
                        TStack_30 = new();
                        Inlined.FUN_01c238e4(ref TStack_30, Goto.Type.Char, 2, 0);
                        HOEKIKJFBFP.mValue2 = TStack_30.mValue2;
                        HOEKIKJFBFP.mType = TStack_30.mType;
                        HOEKIKJFBFP.mValue1 = TStack_30.mValue1;
                        UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, ELOADING_DESCRIPTION_TYPE.NONE);
                    }
                    return;
                });
                return;
            }
            bVar1 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.RELIC, 0);
            if (!(bVar1))
            {
                pTVar4 = TableManager.Instance;
                bVar1 = pTVar4.IsBlockedFunctionControl("DungeonEquipHardHide");
                if (!(bVar1))
                {
                    pCVar7 = CommonMessageBox.Instance;
                    pTVar4 = TableManager.Instance;
                    pSVar8 = pTVar4.GetDescription("letter_sys_011");
                    pSVar12 = string.Empty;
                    pCVar7.ShowYesNo(pSVar8, pSVar12, pSVar12, (UI_MessageBox.Action JPJMAICOPIE) =>
                    {
                        ActionPack HOEKIKJFBFP;
                        bool bVar1;
                        TableManager this_00;
                        UIManager this_01;
                        ActionPack TStack_30;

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
                            TStack_30 = new();
                            Inlined.FUN_01c238e4(ref TStack_30, Goto.Type.Char, 2, 1);
                            HOEKIKJFBFP.mValue2 = TStack_30.mValue2;
                            HOEKIKJFBFP.mType = TStack_30.mType;
                            HOEKIKJFBFP.mValue1 = TStack_30.mValue1;
                            UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, ELOADING_DESCRIPTION_TYPE.NONE);
                        }
                        return;
                    });
                    return;
                }
            }
        }
        var pMVar10 = this.GetArrangedChars();
        bVar1 = this.IsSatisfiedLeaderSkill(pMVar10);
        if (bVar1)
        {
            this.InnerStartBattle();
            return;
        }
        pCVar7 = CommonMessageBox.Instance;
        pTVar4 = TableManager.Instance;
        pSVar8 = pTVar4.GetDescription("battleready0062");
        pSVar12 = string.Empty;
        pCVar7.ShowYesNo(pSVar8, pSVar12, pSVar12, (UI_MessageBox.Action JPJMAICOPIE) =>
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
                BGPFPBHEKJL = pGVar3[(uVar4), (uVar5)];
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

    public void UpdateArrangedLeader()
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar9;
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
                pUVar9 = pUVar8[(uVar11), (uVar12)];
                bVar1 = pUVar9 != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    pUVar9 = pUVar8[(uVar11), (uVar12)];
                    GStack_1e0 = pUVar9.mCharObj;
                    var auStack_120 = GStack_1e0;
                    GStack_2a0 = this.mLeader0;
                    var auStack_360 = GStack_2a0;
                    var uVar6 = auStack_120.Equals(auStack_360);
                    if (!uVar6)
                    {
                        bVar1 = false;
                    }
                    else
                    {
                        GStack_1e0 = pUVar9.mCharObj;
                        auStack_120 = GStack_1e0;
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

    public List<UI_Ready_Arrangement_Slot_MyCharacter> GetValidCharSlots()
    {
        bool bVar1;
        int iVar2;
        List<UI_Ready_Arrangement_Slot_MyCharacter> this_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar10;
        int uVar11;
        CharacterObj GStack_1e0;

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
                x = pUVar8[(lVar12), (uVar11)];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    GStack_1e0 = pUVar8[(lVar12), (uVar11)].mCharObj;
                    var auStack_120 = GStack_1e0;
                    var uVar6 = auStack_120.Equals(new CharacterObj());
                    if (!uVar6)
                    {
                        pUVar8 = this.MHDLOBAJGLM;
                        this_00.Add(pUVar8[(lVar12), (uVar11)]);
                    }
                }
                uVar11 = (uVar11) + (1);
            }
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public void ArrangeAuto(List<CharacterObj> IAJBENMNGCK)
    {
        GameDefine.ESTAGE_TYPE GVar1;
        int iVar2;
        List<UI_Ready_Arrangement_Slot_MyCharacter> this_00;
        GameInfo this_01;
        UI_Ready_Arrangement_Slot_MyCharacter this_02;
        TableManager pTVar3;
        CharacterObj EANLOPNHBIE;
        int index;
        int CKNCLBKBLOG;
        float fVar4;
        float fVar5;
        float fVar6;
        Vector2 VVar8;
        CharacterObj GStack_3c0;
        CharacterAttackRangeTableStr GStack_300;
        CharacterTableStr GStack_2d0;
        CharacterObj GStack_218;
        CharacterObj GStack_158;
        Vector2 VStack_98;

        this_00 = this.GetClearedSlot();
        index = 0;
        fVar6 = 1.0f;
        do
        {
            iVar2 = IAJBENMNGCK.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            this_01 = GameInfo.Instance;
            GVar1 = this_01.GetStageType();
            if (GVar1 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
            {
                GStack_158 = IAJBENMNGCK[index];
                this_02 = this_00[index];
                VVar8 = this_02.V2Position;
                GStack_218 = GStack_158;
                EANLOPNHBIE = GStack_218;
                this.ArrangeCharacter(EANLOPNHBIE, VVar8, false);
                index = (index) + (1);
                continue;
            }
            pTVar3 = TableManager.Instance;
            GStack_158 = IAJBENMNGCK[index];
            GStack_2d0 = pTVar3.GetCharacterTable(GStack_158.mID);
            CKNCLBKBLOG = GStack_2d0.mAttackRangeTableID;
            pTVar3 = TableManager.Instance;
            GStack_300 = pTVar3.GetAttackRangeTable(CKNCLBKBLOG);
            VStack_98 = Vector2.zero;
            fVar5 = fVar6;
            switch (GStack_300.mAttackRangeTypeEnum)
            {
                case ECHAR_ATTACK_RANGE_TYPE.ROOK:
                    fVar4 = 2.0f;
                    fVar5 = 0.0f;
                    break;
                case ECHAR_ATTACK_RANGE_TYPE.BISHOP:
                    fVar4 = 0.0f;
                    fVar5 = 2.0f;
                    break;
                case ECHAR_ATTACK_RANGE_TYPE.KING:
                    fVar4 = 4.0f;
                    fVar5 = 2.0f;
                    break;
                case ECHAR_ATTACK_RANGE_TYPE.KNIGHT:
                    fVar4 = 3.0f;
                    break;
                case ECHAR_ATTACK_RANGE_TYPE.QUEEN:
                    fVar4 = fVar6;
                    break;
                default:
                    GStack_158 = IAJBENMNGCK[index];
                    VVar8 = VStack_98;
                    GStack_3c0 = GStack_158;
                    EANLOPNHBIE = GStack_3c0;
                    this.ArrangeCharacter(EANLOPNHBIE, VVar8, false);
                    index = (index) + (1);
                    continue;
            }
            VStack_98 = new(fVar4, fVar5);
            GStack_158 = IAJBENMNGCK[index];
            VVar8 = VStack_98;
            GStack_3c0 = GStack_158;
            EANLOPNHBIE = GStack_3c0;
            this.ArrangeCharacter(EANLOPNHBIE, VVar8, false);
            index = (index) + (1);
        } while (true);
    }

    public void ArrangeCharacter(CharacterObj EANLOPNHBIE, Vector2 POPOPJDMDDO, bool PIOJOPNLCPD)
    {
        bool bVar1;
        UI_Ready_Arrangement_Slot_MyCharacter this_00;
        IEnumerator routine;
        Coroutine pCVar3;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar9;
        UI_Ready_Arrangement_Slot_MyCharacter this_01;
        CharacterObj GStack_5b0;
        CharacterObj GStack_430;
        CharacterObj GStack_370;
        CharacterObj GStack_130;

        this.TurnOffRange();
        var auStack_2b0 = EANLOPNHBIE;
        GStack_130 = auStack_2b0;
        this_00 = this.GetArrangedSlot(GStack_130);
        pUVar9 = this.MHDLOBAJGLM;
        this_01 = pUVar9[((int)POPOPJDMDDO.x), ((int)POPOPJDMDDO.y)];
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
            var auStack_1f0_00 = GStack_130;
            GStack_430 = this.mLeader0;
            var auStack_4f0 = GStack_430;
            var uVar6_00 = auStack_1f0_00.Equals(auStack_4f0);
            if (uVar6_00)
            {
                this.SetLeader(new());
            }
        }
        GStack_130 = EANLOPNHBIE;
        GStack_5b0 = GStack_130;
        this_01.SetCharacter(GStack_5b0);
        if (PIOJOPNLCPD)
        {
            routine = this.StartTurnOnRange(EANLOPNHBIE.mID, POPOPJDMDDO, EDIRECTION.DIRECTION_UP);
            pCVar3 = this.StartCoroutine(routine);
            this.CELHOLKNMOJ = pCVar3;
        }
        GStack_130 = this.mLeader0;
        var auStack_1f0 = GStack_130;
        var uVar6 = auStack_1f0.Equals(new CharacterObj());
        if (uVar6)
        {
            var auStack_670 = EANLOPNHBIE;
            GStack_130 = auStack_670;
            this.SetLeader(GStack_130);
        }
        this.UpdateArrangedLeader();
        this.CheckAttackRange();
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

    public void InnerStartBattle()
    {
        int iVar1;
        UserInfo this_00;
        List<ArrangedChar> AOKBDPHONBO;
        List<int> this_01;
        List<CharacterObj> this_02;
        NetworkManager this_03;
        GameInfo pGVar2;
        WorldBossAttackManager this_06;
        UI_Ready_Arrangement_Slot_MyCharacter[,] NHEKCHJJJHP;
        int index;
        WorldBossAttackSeasonObj WStack_268;
        CharacterObj GStack_120;

        this_00 = UserInfo.Instance;
        NHEKCHJJJHP = this.MHDLOBAJGLM;
        var auStack_218 = this.mLeader0;
        GStack_120 = auStack_218;
        AOKBDPHONBO = this.GetArrangedInfo(NHEKCHJJJHP, GStack_120);
        this_00.SaveArrangedChar(AOKBDPHONBO);
        this_01 = new();
        this_02 = this.GetArrangedChars();
        index = 0;
        do
        {
            iVar1 = this_02.Count;
            if ((iVar1) <= (index))
            {
                if ((this.IJJNPDEFMJL) == eTYPE.WORLD_BOSS_ATTACK)
                {
                    this_03 = NetworkManager.Instance;
                    this_06 = WorldBossAttackManager.Instance;
                    WStack_268 = this_06.mWorldBossAttackSeasonObj;
                    pGVar2 = GameInfo.Instance;
                    var auStack_218_00 = pGVar2.CurrentStage;
                    var this_04 = new HttpData_StartWorldBossAttack(WStack_268.mSeason, auStack_218_00.mID, this_01);
                    this_03.SendPacket(this_04, (Dictionary<string, object> KPKFOPLHEJN) =>
                    {
                        int iVar1;
                        WorldBossAttackManager this_00;
                        WorldBossAttackManager pAVar2;
                        object pUVar3;
                        string pSVar4;
                        UPSceneManager this_01;

                        this_00 = WorldBossAttackManager.Instance;
                        this_00.InitIngame();
                        pAVar2 = WorldBossAttackManager.Instance;
                        pUVar3 = KPKFOPLHEJN["dungeon_unique_key"];
                        pSVar4 = Convert.ToString(pUVar3);
                        pAVar2.mDungeon_unique_key = pSVar4;
                        pAVar2 = WorldBossAttackManager.Instance;
                        pUVar3 = KPKFOPLHEJN["best_damage"];
                        iVar1 = Convert.ToInt32(pUVar3);
                        pAVar2.mBest_damage = iVar1;
                        this.EnableBlock(true);
                        this_01 = UPSceneManager.Instance;
                        this_01.ChangeScene(UPSceneManager.SceneType.BattleLoading, false, null);
                        return;
                    }, true);
                }
                else
                {
                    if ((this.IJJNPDEFMJL) != (0))
                    {
                        return;
                    }
                    this_03 = NetworkManager.Instance;
                    pGVar2 = GameInfo.Instance;
                    var auStack_218_00 = pGVar2.CurrentStage;
                    var this_04 = new HttpData_StartWorldBoss(auStack_218_00.mID, this_01);
                    this_03.SendPacket(this_04, (Dictionary<string, object> KPKFOPLHEJN) =>
                    {
                        int iVar1;
                        WorldBossManager pAVar2;
                        object pUVar3;
                        string pSVar4;
                        UPSceneManager this_00;

                        pAVar2 = WorldBossManager.Instance;
                        pUVar3 = KPKFOPLHEJN["dungeon_unique_key"];
                        pSVar4 = Convert.ToString(pUVar3);
                        pAVar2.mDungeon_unique_key = pSVar4;
                        pAVar2 = WorldBossManager.Instance;
                        pUVar3 = KPKFOPLHEJN["boss_best_damage"];
                        iVar1 = Convert.ToInt32(pUVar3);
                        pAVar2.mBoss_best_damage = iVar1;
                        this.EnableBlock(true);
                        this_00 = UPSceneManager.Instance;
                        this_00.ChangeScene(UPSceneManager.SceneType.BattleLoading, false, null);
                        return;
                    }, true);
                }
                return;
            }
            auStack_218 = this_02[index];
            if ((auStack_218.mIsFriendChar) == (false))
            {
                auStack_218 = this_02[index];
                this_01.Add(auStack_218.mUID);
            }
            index = (index) + (1);
        } while (true);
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
                x = pUVar4[(uVar5), (uVar6)];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar4 = this.MHDLOBAJGLM;
                    pUVar4[(uVar5), (uVar6)].SetState(UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.WAIT_LEADER);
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
        UI_Ready_WorldBoss this_01;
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
                        goto bottom;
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
                    BGPFPBHEKJL = pGVar5[(uVar1), (uVar2)];
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    index = (index) + (1);
                }
            }
            yield break;
        bottom:
            yield return HNDLHAEMIJF; continue;
        }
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
                pUVar9 = pUVar8[(uVar6), (uVar7)];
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
        var GStack_2e0_00 = this_02.CurrentStage;
        iVar4 = this.PNEMAOGMCHC;
        GStack_168 = GStack_2e0_00;
        GVar12 = this_01.GetPlacementTable(GStack_168, iVar4);
        this_04 = GVar12.mCharacterPlacementList;
        if (((this_04) != (null)) && 0 < this_04.Count)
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
                    pUVar9 = pUVar8[((int)VVar13.x), ((int)VVar14.y)];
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
        PlacementTableStr GVar16;
        Vector2 VVar17;
        CharacterPlacementTableStr GStack_518;
        CharacterPlacementTableStr GStack_3a0;
        StageStr GStack_228;

        if ((NJCBOPDJKFA) == (EDIRECTION.DIRECTION_UP))
        {
            VVar17 = Vector2.zero;
            this_00 = new();
            this_01 = TableManager.Instance;
            this_02 = GameInfo.Instance;
            var GStack_3a0_00 = this_02.CurrentStage;
            iVar3 = this.PNEMAOGMCHC;
            GStack_228 = GStack_3a0_00;
            GVar16 = this_01.GetPlacementTable(GStack_228, iVar3);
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
                var lVar13 = uVar11;
                while (true)
                {
                    iVar3 = this.MHDLOBAJGLM.GetLength(1);
                    if ((iVar3) <= (uVar12))
                    {
                        break;
                    }
                    pUVar9 = this.MHDLOBAJGLM;
                    x = pUVar9[(lVar13), (uVar12)];
                    bVar2 = x != null;
                    if (bVar2)
                    {
                        pUVar9 = this.MHDLOBAJGLM;
                        var GStack_3a0_01 = pUVar9[(lVar13), (uVar12)].mCharObj;
                        var auStack_130 = GStack_3a0_01;
                        var uVar7 = auStack_130.Equals(new CharacterObj());
                        if (!uVar7)
                        {
                            pUVar9 = this.MHDLOBAJGLM;
                            VVar17 = pUVar9[(lVar13), (uVar12)].V2Position;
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
}