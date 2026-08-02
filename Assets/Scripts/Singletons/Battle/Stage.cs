using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Tutorial;
using UnityEngine;
using static BattleRule;
using static GameDefine;

public class Stage : MonoSingletonT<Stage>
{
    private int NKGAAGJPCAN;
    private int NEOJPJEOJDG;
    private List<Round> INPDIIAIACC;
    private ScreenDecoManager LMFMNCDLHDM; 
    private WaitForSeconds NEFDENBJMKC;
    private List<GameDefine.CacheFont> CHGIPELDMDA;
    private EStageState NBHJNBMGHPM;

    public int CurrentRoundIndex { get => NKGAAGJPCAN; }
    public int CurrentWaveIndex { get => NEOJPJEOJDG; set { return; } }
    public int TotalRoundCount { get => INPDIIAIACC.Count; }

    public enum EStageState
    {
        None = 0,
        PrepareRound = 1,
        BeginRound = 2,
        PlayRound = 3,
        ClearRound = 4,
        Ending = 5
    }

    private void Awake()
    {
        return;
    }

    private void Start()
    {
        return;
    }

    private new void OnDestroy()
    {
        bool bVar1;
        int iVar2;
        ScreenDecoManager pSVar3;
        int index;
        List<CacheFont> this_00;
        CacheFont GStack_68;

        this.StopAllCoroutines();
        pSVar3 = this.LMFMNCDLHDM;
        bVar1 = pSVar3 != null;
        if (bVar1)
        {
            pSVar3 = this.LMFMNCDLHDM;
            Destroy(pSVar3);
            this.LMFMNCDLHDM = null;
        }
        this.INPDIIAIACC.Clear();
        this.INPDIIAIACC = null;
        if ((this.CHGIPELDMDA) != (null))
        {
            iVar2 = this.CHGIPELDMDA.Count;
            index = 0;
            while (true)
            {
                this_00 = this.CHGIPELDMDA;
                if ((iVar2) <= (index))
                {
                    break;
                }
                GStack_68 = this_00[index];
                GStack_68.font = null;
                GStack_68.bitmapFont = null;
                this.CHGIPELDMDA[index] = GStack_68;
                index = (index) + (1);
            }
            this_00.Clear();
            this.CHGIPELDMDA = null;
        }
        return;
    }

    public Stage()
    {
        List<Round> this_00;
        List<CacheFont> this_01;

        this.NKGAAGJPCAN = -(1);
        this.NEOJPJEOJDG = -(1);
        this_00 = new();
        this.INPDIIAIACC = this_00;
        this_01 = new();
        this.CHGIPELDMDA = this_01;
    }

    public int GetCurrentStageLimitTurnCount()
    {
        TableManager this_00;
        GameInfo this_01;
        StageStr GStack_220;
        StageStr local_128;

        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        local_128 = this_01.CurrentStage;
        GStack_220 = this_00.GetStage_1(local_128.mID);
        return GStack_220.mLimitTurnCount;
    }

    public void HideAttackRange(bool PLANKJMLMDI)
    {
        bool bVar1;
        Round pRVar2;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        pRVar2.HideAttackRange(PLANKJMLMDI);
        return;
    }

    public Round GetRound(int NIAOLDPKEHA)
    {
        int iVar1;
        Round pDVar2;
        Round pRVar3;
        if ((-(1)) < (NIAOLDPKEHA))
        {
            iVar1 = this.INPDIIAIACC.Count;
            if ((NIAOLDPKEHA) < (iVar1))
            {
                pDVar2 = this.INPDIIAIACC[NIAOLDPKEHA];
                if ((pDVar2) is (null))
                {
                    return null;
                }
                if ((this.INPDIIAIACC) != (null))
                {
                    pRVar3 = this.INPDIIAIACC[NIAOLDPKEHA];
                    return pRVar3;
                }
            }
        }
        return null;
    }

    public void ShowAttackRange(bool PLANKJMLMDI, List<Vector2> LEFFDGDJLMK, GameDefine.ETILE_SHOW_COLOR_TYPE MNHMJBLHNJF, BattlePawn IGBLBAECHJP, BattlePawnSkillStr NMFCICMOPHD)
    {
        bool bVar1;
        Round pRVar2;
        BattlePawnSkillStr GStack_1a0;
        BattlePawnSkillStr auStack_f8;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (!(bVar1))
        {
            pRVar2 = this.GetRound(this.NKGAAGJPCAN);
            auStack_f8 = NMFCICMOPHD;
            GStack_1a0 = auStack_f8;
            pRVar2.ShowAttackRange(PLANKJMLMDI, LEFFDGDJLMK, MNHMJBLHNJF, IGBLBAECHJP, GStack_1a0);
        }
        return;
    }

    public void HideTileTargetMarkAll()
    {
        bool bVar1;
        Round pRVar2;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        pRVar2.HideTileTargetMarkAll();
        return;
    }

    public void HideTileMarkForTutorial(Vector2 ILFONPCPNGD)
    {
        bool bVar1;
        Round pRVar2;
        Vector2 ILFONPCPNGD_00;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        ILFONPCPNGD_00 = ILFONPCPNGD;
        pRVar2.HideTileMarkForTutorial(ILFONPCPNGD_00);
        return;
    }

    public void ShowTileMarkForTutorial(Vector2 ILFONPCPNGD)
    {
        bool bVar1;
        Round pRVar2;
        Vector2 ILFONPCPNGD_00;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        ILFONPCPNGD_00 = ILFONPCPNGD;
        pRVar2.ShowTileMarkForTutorial(ILFONPCPNGD_00);
        return;
    }

    public void StartLoading()
    {
        IEnumerator routine;
        routine = this.Prepare();
        this.StartCoroutine(routine);
        return;
    }

    public IEnumerator Prepare()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar3;
        int iVar4 = 0;
        EDevicePerformanceType GVar5;
        GameDefine.ESTAGE_TYPE GVar6;
        RealTimePvPManager.EREALTIMEPVP_STATE RVar7;
        TimeController this_00;
        TableManager this_01;
        TCPRealTimePVPData this_02;
        DungeonClearMissionManager this_03;
        DungeonRankMissionManager this_04;
        Round this_05;
        ScreenDirectionManager this_06;
        RandomClass pRVar8;
        ScreenDecoManager this_07;
        EffectDataManager pEVar9;
        RealTimePvPManager pRVar10;
        UIManager pUVar11;
        GameInfo pGVar12;
        BattleRule this_08;
        BattleCamera this_09;
        WaitForSeconds pWVar13;
        SystemOption this_10;
        IEnumerator routine;
        BattlePartyManager pBVar14;
        BattleParty this_11;
        bool uVar17;
        LoadingTimeProfiler pLVar19;
        UPTutorialManager this_12;
        UI_Battle this_13;
        BattleChartManager this_14;
        UI_Arena_Synchronization this_15;
        GameInfo this_16;
        RealTimePvPManager.ETCP_SERVER_TYPE EODEHPPLFGM;
        EGRAPHIC_QUALITY_TYPE EODEHPPLFGM_00;
        Stage this_17;
        UI_Loading pUVar25;
        int NIAOLDPKEHA;
        float fVar26;
        GameTableDataStr GVar27;
        StageStr GStack_300;
        StageStr GStack_208;
        StageStr auStack_110;

        UI_Loading JMKHKLNBEAM = null;
        int NBMNPBDMELP = 0;

        while (true)
        {
            auStack_110 = new();
            if ((DKPPOLODFOJ) < (0xb))
            {
                this_17 = this;
                switch (DKPPOLODFOJ)
                {
                    case 0:
                        DKPPOLODFOJ = -(1);
                        pUVar11 = UIManager.Instance;
                        pUVar25 = pUVar11.GetSubUI(UIManager.eSUB_UI.UI_Loading) as UI_Loading;
                        JMKHKLNBEAM = pUVar25;
                        pLVar19 = LoadingTimeProfiler.Instance;
                        pLVar19.ProfilingLoad("DungeonTotal");
                        pGVar12 = GameInfo.Instance;
                        iVar4 = pGVar12.TotalRoundCount;
                        NBMNPBDMELP = iVar4;
                        BattleComponents.Regist<DungeonClearMissionManager>();
                        BattleComponents.Regist<DungeonRankMissionManager>();
                        BattleComponents.Regist<BattlePartyManager>();
                        BattleComponents.Regist<ScreenDirectionManager>();
                        BattleComponents.Regist<ScreenFlashManager>();
                        BattleComponents.Regist<TimeController>();
                        BattleComponents.Regist<BattleRule>();
                        BattleComponents.Regist<BattleChartManager>();
                        this_00 = TimeController.Instance;
                        this_00.Init();
                        this_01 = TableManager.Instance;
                        GVar27 = this_01.GetGameInfo(0x927d1, 0);
                        iVar4 = Convert.ToInt32(GVar27.mValue01);
                        pGVar12 = GameInfo.Instance;
                        bVar3 = pGVar12.IsClearedStage(iVar4, true);
                        if (bVar3 && !EditorGameOption.IsBattleToolMode)
                        {
                            pGVar12 = GameInfo.Instance;
                            GStack_208 = pGVar12.CurrentStage;
                            if ((GStack_208.mStage_type) != ESTAGE_TYPE.REALTIME_PVP_STAGE)
                            {
                                pGVar12 = GameInfo.Instance;
                                bVar3 = pGVar12.IsKeepAuto;
                                if (bVar3)
                                {
                                    pGVar12 = GameInfo.Instance;
                                    this_16 = GameInfo.Instance;
                                    bVar3 = this_16.GetAutoBattleLocal();
                                    pGVar12.IsAutoBattle = bVar3;
                                    if ((JMKHKLNBEAM) != (null))
                                    {
                                        JMKHKLNBEAM.SetProgress(0.0f);
                                        HNDLHAEMIJF = null;
                                        DKPPOLODFOJ = 1;
                                        yield return HNDLHAEMIJF; continue;
                                    }
                                    break;
                                }
                            }
                        }
                        pGVar12 = GameInfo.Instance;
                        bVar3 = false;
                        pGVar12.IsAutoBattle = bVar3;
                        if ((JMKHKLNBEAM) != (null))
                        {
                            JMKHKLNBEAM.SetProgress(0.0f);
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 1;
                            yield return HNDLHAEMIJF; continue;
                        }
                        break;
                    case 1:
                        DKPPOLODFOJ = -(1);
                        this_07 = ScriptableObject.CreateInstance<ScreenDecoManager>();
                        this_17.LMFMNCDLHDM = this_07;
                        this_07.NotifyLoading(NBMNPBDMELP);
                        JMKHKLNBEAM.SetProgress(0.05f);
                        HNDLHAEMIJF = null;
                        iVar4 = 2;
                        break;
                    case 2:
                        DKPPOLODFOJ = -(1);
                        this_03 = DungeonClearMissionManager.Instance;
                        this_03.Init();
                        this_04 = DungeonRankMissionManager.Instance;
                        this_04.Init();
                        JMKHKLNBEAM.SetProgress(0.1f);
                        HNDLHAEMIJF = null;
                        iVar4 = 3;
                        break;
                    case 3:
                        DKPPOLODFOJ = -(1);
                        pLVar19 = LoadingTimeProfiler.Instance;
                        pLVar19.ProfilingLoad("Map");
                        if ((0) < (NBMNPBDMELP))
                        {
                            NIAOLDPKEHA = 0;
                            do
                            {
                                this_05 = new(NIAOLDPKEHA);
                                this_17.INPDIIAIACC.Add(this_05);
                                NIAOLDPKEHA = (NIAOLDPKEHA) + (1);
                            } while ((NIAOLDPKEHA) < (NBMNPBDMELP));
                        }
                        pLVar19 = LoadingTimeProfiler.Instance;
                        pLVar19.ProfilingLoad("Map");
                        pUVar25 = JMKHKLNBEAM;
                        pRVar8 = RandomClass.Instance;
                        fVar26 = pRVar8.Random_BaseFloat(0.45f, 0.55f, false);
                        pUVar25.SetProgress(fVar26);
                        HNDLHAEMIJF = null;
                        iVar4 = 4;
                        break;
                    case 4:
                        DKPPOLODFOJ = -(1);
                        pLVar19 = LoadingTimeProfiler.Instance;
                        pLVar19.ProfilingLoad("CharacterTotal");
                        GVar5 = DeviceInfo.GetDeviceMemoryType();
                        if ((GVar5) < (GameDefine.EDevicePerformanceType.Normal))
                        {
                            pGVar12 = GameInfo.Instance;
                            GStack_208 = pGVar12.CurrentStage;
                            if ((GStack_208.mID) != (100))
                            {
                                pBVar14 = BattlePartyManager.Instance;
                                iVar4 = NBMNPBDMELP;
                                bVar3 = false;
                            } else
                            {
                                pBVar14 = BattlePartyManager.Instance;
                                bVar3 = true;
                                iVar4 = 0;
                            }
                        }
                        else
                        {
                            pBVar14 = BattlePartyManager.Instance;
                            iVar4 = NBMNPBDMELP;
                            bVar3 = false;
                        }
                        pBVar14.CreateParty(iVar4, bVar3);
                        this_14 = BattleChartManager.Instance;
                        this_14.Init();
                        pLVar19 = LoadingTimeProfiler.Instance;
                        pLVar19.ProfilingLoad("CharacterTotal");
                        pUVar25 = JMKHKLNBEAM;
                        pRVar8 = RandomClass.Instance;
                        fVar26 = pRVar8.Random_BaseFloat(0.65f, 0.75f, false);
                        pUVar25.SetProgress(fVar26);
                        HNDLHAEMIJF = null;
                        iVar4 = 5;
                        break;
                    case 5:
                        DKPPOLODFOJ = -(1);
                        pLVar19 = LoadingTimeProfiler.Instance;
                        pLVar19.ProfilingLoad("Effect");
                        pEVar9 = EffectDataManager.Instance;
                        if ((pEVar9) != (null))
                        {
                            pEVar9.PreLoadingEffect_InDungeon(true);
                            pWVar13 = new(1.0f);
                            HNDLHAEMIJF = pWVar13;
                            DKPPOLODFOJ = 6;
                            yield return HNDLHAEMIJF; continue;
                        }
                        break;
                    case 6:
                        DKPPOLODFOJ = -(1);
                        pEVar9 = EffectDataManager.Instance;
                        pEVar9.PreLoadingEffect_InDungeon(false);
                        pLVar19 = LoadingTimeProfiler.Instance;
                        pLVar19.ProfilingLoad("Effect");
                        pUVar25 = JMKHKLNBEAM;
                        pRVar8 = RandomClass.Instance;
                        fVar26 = pRVar8.Random_BaseFloat(0.75f, 0.8f, false);
                        pUVar25.SetProgress(fVar26);
                        HNDLHAEMIJF = null;
                        iVar4 = 7;
                        break;
                    case 7:
                        DKPPOLODFOJ = -(1);
                        this_06 = ScreenDirectionManager.Instance;
                        this_06.Init();
                        pUVar25 = JMKHKLNBEAM;
                        pRVar8 = RandomClass.Instance;
                        fVar26 = pRVar8.Random_BaseFloat(0.85f, 0.9f, false);
                        pUVar25.SetProgress(fVar26);
                        HNDLHAEMIJF = null;
                        iVar4 = 8;
                        break;
                    case 8:
                        DKPPOLODFOJ = -(1);
                        pLVar19 = LoadingTimeProfiler.Instance;
                        pLVar19.ProfilingLoad("Dungeon UI Create");
                        pUVar11 = UIManager.Instance;
                        pUVar11.CreateMainUI(UIManager.eMAIN_UI.UI_Battle);
                        pLVar19 = LoadingTimeProfiler.Instance;
                        pLVar19.ProfilingLoad("Dungeon UI Create");
                        pLVar19 = LoadingTimeProfiler.Instance;
                        pLVar19.ProfilingLoad("Dungeon UI Init");
                        this_13 = UI_Battle.Instance;
                        this_13.Init();
                        pLVar19 = LoadingTimeProfiler.Instance;
                        pLVar19.ProfilingLoad("Dungeon UI Init");
                        this_17.PreCachingUIResources();
                        JMKHKLNBEAM.SetProgress(1.0f);
                        HNDLHAEMIJF = null;
                        iVar4 = 9;
                        break;
                    case 9:
                        DKPPOLODFOJ = -(1);
                        pGVar12 = GameInfo.Instance;
                        GStack_208 = pGVar12.CurrentStage;
                        SoundHelper.Play(GStack_208.mSoundBattle, 0.0f);
                        pGVar12 = GameInfo.Instance;
                        GStack_300 = pGVar12.CurrentStage;
                        SoundHelper.Play(GStack_300.mSoundAmbient, 0.0f);
                        pGVar12 = GameInfo.Instance;
                        GVar6 = pGVar12.GetStageType();
                        if (GVar6 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
                        {
                            pRVar10 = RealTimePvPManager.Instance;
                            RVar7 = pRVar10.GetRealTimePvpState();
                            if ((RVar7) == (RealTimePvPManager.EREALTIMEPVP_STATE.BATTLE))
                            {
                                bVar3 = EditorGameOption.ProtoBufRealTimePvp;
                                if (bVar3)
                                {
                                    pRVar10 = RealTimePvPManager.Instance;
                                    this_02 = new TCPRealTimePVPData_ProtoDungeonLoadingComplete();
                                    EODEHPPLFGM = RealTimePvPManager.ETCP_SERVER_TYPE.MATCHING;
                                }
                                else
                                {
                                    pRVar10 = RealTimePvPManager.Instance;
                                    this_02 = new TCPRealTimePVPData_DungeonLoadingComplete();
                                    EODEHPPLFGM = RealTimePvPManager.ETCP_SERVER_TYPE.BATTLE;
                                }
                                pRVar10.Send(EODEHPPLFGM, this_02);
                                pRVar10 = RealTimePvPManager.Instance;
                                bVar3 = pRVar10.GetMatchingUserDungeonLoadingComplete();
                                if (!(bVar3))
                                {
                                    pUVar11 = UIManager.Instance;
                                    this_15 = pUVar11.CreateSubUI(UIManager.eSUB_UI.UI_Arena_Synchronization) as UI_Arena_Synchronization;
                                    this_15.SetDimmed(0.0f);
                                    pRVar10 = RealTimePvPManager.Instance;
                                    bVar3 = pRVar10.GetMatchingUserDungeonLoadingComplete();
                                    if (bVar3)
                                    {
                                        pUVar11 = UIManager.Instance;
                                        pUVar11.DeleteSubUI(UIManager.eSUB_UI.UI_Arena_Synchronization);
                                    } else
                                    {
                                        iVar4 = 10;
                                        HNDLHAEMIJF = null;
                                        break;
                                    }
                                }
                            }
                        }
                    code_r0x019624f4:
                        pGVar12 = GameInfo.Instance;
                        bVar3 = pGVar12.IsAutoBattle;
                        if (bVar3)
                        {
                            pGVar12 = GameInfo.Instance;
                            pGVar12.SetScreenSleepTime_Never();
                        }
                        bVar3 = Flag.IsOpenning;
                        if (bVar3)
                        {
                            this_08 = BattleRule.Instance;
                            this_08.SetTutorialPrequelBattleMode(true);
                            this_17.CreateTileMarkEffectForTutorial();
                        }
                        this_09 = BattleCamera.Instance;
                        fVar26 = this_09.DungeonIntroEnd_Time;
                        pWVar13 = new(fVar26);
                        this_17.NEFDENBJMKC = pWVar13;
                        EODEHPPLFGM_00 = GameDefine.EGRAPHIC_QUALITY_TYPE.LOW;
                        LocalPlayerData.GetInt(LocalPlayerData.Type.GRAPHIC_QUALITY);
                        this_10 = SystemOption.Instance;
                        this_10.SetGraphicQualityPrefab(EODEHPPLFGM_00, false);
                        this_17.GotoState(Stage.EStageState.PrepareRound);
                        routine = this_17.FSM();
                        this_17.StartCoroutine(routine);
                        pBVar14 = BattlePartyManager.Instance;
                        this_11 = pBVar14.GetUserParty();
                        var GStack_208_stat = this_11.GetAddStatByLeaderSkill();
                        var auStack_110_stat = GStack_208_stat;
                        var GStack_300_stat = new BattlePawnStatStr();
                        uVar17 = auStack_110_stat.Equals(GStack_300_stat);
                        if (!uVar17)
                        {
                            Quest.Manager.Counting(Quest.Enum.HighCond._189, 1);
                        }
                        pLVar19 = LoadingTimeProfiler.Instance;
                        pLVar19.ProfilingLoad("DungeonTotal");
                        pLVar19 = LoadingTimeProfiler.Instance;
                        pLVar19.ProfilingLoad("\n");
                        this_12 = UPTutorialManager.Instance;
                        this_12.Check();
                        yield break;
                    case 10:
                        DKPPOLODFOJ = -(1);
                        pRVar10 = RealTimePvPManager.Instance;
                        bVar3 = pRVar10.GetMatchingUserDungeonLoadingComplete();
                        if (bVar3)
                        {
                            pUVar11 = UIManager.Instance;
                            pUVar11.DeleteSubUI(UIManager.eSUB_UI.UI_Arena_Synchronization);
                            goto code_r0x019624f4;
                        }
                        iVar4 = 10;
                        HNDLHAEMIJF = null;
                        break;
                }
                DKPPOLODFOJ = iVar4;
                bVar3 = true;
            }
            else
            {
                bVar3 = false;
            }

            if (bVar3)
            {
                yield return HNDLHAEMIJF;
                continue;
            } else
            {
                yield break;
            }
        }
    }

    public void CreateTileMarkEffectForTutorial()
    {
        bool bVar1;
        int iVar2;
        Round pRVar3;
        int NIAOLDPKEHA;

        NIAOLDPKEHA = 0;
        while (true)
        {
            iVar2 = this.INPDIIAIACC.Count;
            if ((iVar2) <= (NIAOLDPKEHA))
            {
                break;
            }
            pRVar3 = this.GetRound(NIAOLDPKEHA);
            bVar1 = object.Equals(pRVar3, null);
            if (!(bVar1))
            {
                pRVar3 = this.GetRound(NIAOLDPKEHA);
                pRVar3.CreateTileMarkEffectForTutorial();
            }
            NIAOLDPKEHA = (NIAOLDPKEHA) + (1);
        }
        return;
    }

    public void CreateTileTargetMarkEffect()
    {
        bool bVar1;
        int iVar2;
        Round pRVar3;
        int NIAOLDPKEHA;

        NIAOLDPKEHA = 0;
        while (true)
        {
            iVar2 = this.INPDIIAIACC.Count;
            if ((iVar2) <= (NIAOLDPKEHA))
            {
                break;
            }
            pRVar3 = this.GetRound(NIAOLDPKEHA);
            bVar1 = object.Equals(pRVar3, null);
            if (!(bVar1))
            {
                pRVar3 = this.GetRound(NIAOLDPKEHA);
                pRVar3.CreateTileTargetMarkEffect();
            }
            NIAOLDPKEHA = (NIAOLDPKEHA) + (1);
        }
        return;
    }

    public void CreateWarningTileEffect()
    {
        bool bVar1;
        int iVar2;
        Round pRVar3;
        int NIAOLDPKEHA;

        NIAOLDPKEHA = 0;
        while (true)
        {
            iVar2 = this.INPDIIAIACC.Count;
            if ((iVar2) <= (NIAOLDPKEHA))
            {
                break;
            }
            pRVar3 = this.GetRound(NIAOLDPKEHA);
            bVar1 = object.Equals(pRVar3, null);
            if (!(bVar1))
            {
                pRVar3 = this.GetRound(NIAOLDPKEHA);
                pRVar3.CreateWarningTileEffect();
            }
            NIAOLDPKEHA = (NIAOLDPKEHA) + (1);
        }
        return;
    }

    public void GotoState(EStageState CJOJAPCEGCB)
    {
        string message;
        EStageState local_38;
        EStageState local_34;

        local_34 = this.NBHJNBMGHPM;
        local_38 = CJOJAPCEGCB;
        message = UtilityClass.StrFormat("Change Stage State From {0} To {1}", local_34.ToString(), local_38.ToString());
        LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 6, null);
        this.NBHJNBMGHPM = CJOJAPCEGCB;
        return;
    }

    public IEnumerator FSM()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        IEnumerator pIVar3;
        Coroutine pCVar4;
        int iVar5;
        Stage this_01;

        while (true)
        {
            switch (DKPPOLODFOJ)
            {
                case 0:
                case 7:
                    this_01 = this;
                    DKPPOLODFOJ = -(1);
                    var auVar6 = this_01.NBHJNBMGHPM.Equals(EStageState.None);
                    if (!auVar6)
                    {
                        switch (this_01.NBHJNBMGHPM)
                        {
                            case EStageState.None:
                                pIVar3 = this_01.None();
                                pCVar4 = this_01.StartCoroutine(pIVar3);
                                iVar5 = 1;
                                break;
                            case EStageState.PrepareRound:
                                pIVar3 = this_01.PrepareRound();
                                pCVar4 = this_01.StartCoroutine(pIVar3);
                                iVar5 = 2;
                                break;
                            case EStageState.BeginRound:
                                pIVar3 = this_01.BeginRound();
                                pCVar4 = this_01.StartCoroutine(pIVar3);
                                iVar5 = 3;
                                break;
                            case EStageState.PlayRound:
                                pIVar3 = this_01.PlayRound();
                                pCVar4 = this_01.StartCoroutine(pIVar3);
                                iVar5 = 4;
                                break;
                            case EStageState.ClearRound:
                                pIVar3 = this_01.ClearRound();
                                pCVar4 = this_01.StartCoroutine(pIVar3);
                                iVar5 = 5;
                                break;
                            case EStageState.Ending:
                                pIVar3 = this_01.Ending();
                                pCVar4 = this_01.StartCoroutine(pIVar3);
                                iVar5 = 6;
                                break;
                            default:
                                pCVar4 = null;
                                iVar5 = 7;
                                HNDLHAEMIJF = pCVar4;
                                DKPPOLODFOJ = iVar5;
                                yield return HNDLHAEMIJF; continue;
                        }
                        HNDLHAEMIJF = pCVar4;
                        DKPPOLODFOJ = iVar5;
                        yield return HNDLHAEMIJF; continue;
                    }
                    break;
                case 1:
                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                    DKPPOLODFOJ = -(1);
                    break;
                default:
                    yield break;
            }
            pCVar4 = null;
            iVar5 = 7;
            HNDLHAEMIJF = pCVar4;
            DKPPOLODFOJ = iVar5;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public IEnumerator None()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2;

        while (true)
        {
            bVar1 = false;
            if ((DKPPOLODFOJ) == (1))
            {
                iVar2 = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                iVar2 = 1;
                DKPPOLODFOJ = -(1);
                bVar1 = true;
                HNDLHAEMIJF = null;
            }
            DKPPOLODFOJ = iVar2;
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            } else
            {
                yield break;
            }
        }
    }

    public IEnumerator PrepareRound()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        Stage this_00;
        this_00 = this;
        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.NBHJNBMGHPM) == EStageState.PrepareRound)
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00) != (null))
                {
                    this_00.BeginState_PrepareRound();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator BeginRound()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        Stage this_00;
        this_00 = this;
        while (true)
        {
            if (((DKPPOLODFOJ) - 1) >= 0 && ((DKPPOLODFOJ) - 1) < (2))
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.NBHJNBMGHPM) == EStageState.BeginRound)
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00) != (null))
                {
                    this_00.BeginState_BeginRound();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator PlayRound()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        Stage pSVar1;
        pSVar1 = this;
        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((pSVar1.NBHJNBMGHPM) == EStageState.PlayRound)
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((pSVar1) != (null))
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator ClearRound()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        Stage this_00;
        this_00 = this;
        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.NBHJNBMGHPM) == EStageState.ClearRound)
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00) != (null))
                {
                    this_00.BeginState_ClearRound();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator Ending()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        Stage this_00;
        this_00 = this;
        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.NBHJNBMGHPM) == EStageState.Ending)
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00) != (null))
                {
                    this_00.BeginState_Ending();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void BeginState_PrepareRound()
    {
        int iVar1;
        Round this_00;
        int index;

        this.NextRound();
        if ((0) < (this.NEOJPJEOJDG))
        {
            this.NotifyPrepareRound();
            this.GotoState(Stage.EStageState.BeginRound);
            return;
        }
        index = this.NKGAAGJPCAN;
        if ((index) < (1))
        {
            iVar1 = this.INPDIIAIACC.Count;
            if ((iVar1) <= (index))
            {
                this.LoadPlayScene();
                return;
            }
            index = this.NKGAAGJPCAN;
        }
        this_00 = this.INPDIIAIACC[index];
        this_00.SetActive_MapResource(false);
        this.LoadPlayScene();
        return;
    }

    public void BeginState_BeginRound()
    {
        bool bVar2;
        Stage this_00;
        BattleRule this_01;
        EBATTLE_RULE_STATE BJEPGOLHPMH;

        this_00 = Stage.Instance;
        bVar2 = this_00.IsBossAppearDirection();
        if (bVar2)
        {
            this_01 = BattleRule.Instance;
            BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.AppearEnemyBoss;
        }
        else
        {
            this_01 = BattleRule.Instance;
            BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.AppearEnemy;
        }
        this_01.GotoState(BJEPGOLHPMH);
        this.GotoState(Stage.EStageState.PlayRound);
        return;
    }

    public void BeginState_ClearRound()
    {
        bool bVar1;
        UI_Battle this_00;
        int iVar3;

        this_00 = UI_Battle.Instance;
        this_00.ShowIngameUI(false);
        iVar3 = this.NKGAAGJPCAN;
        if ((iVar3) == (0))
        {
            Story.Manager.Check(Story.Enum.MainType.Round1_Leave, Excute_ClearRound);
            iVar3 = this.NKGAAGJPCAN;
        }
        if ((iVar3) == (1))
        {
            Story.Manager.Check(Story.Enum.MainType.Round2_Leave, Excute_ClearRound);
        }
        bVar1 = Flag.IsOpenning;
        if (bVar1)
        {
            this.HideTileMarkAllForTutorial();
            this.HideTileTargetMarkAll();
            return;
        }
        return;
    }

    public void BeginState_Ending()
    {
        BattlePartyManager this_00;
        GameInfo this_01;

        this_00 = BattlePartyManager.Instance;
        this_00.NotifyClearRound(this.NKGAAGJPCAN);
        this_01 = GameInfo.Instance;
        this_01.RollbackScreenSleepTime();
        return;
    }

    public int GetCurrentMapTile(Vector2 CGBNABAHNKJ)
    {
        bool bVar1;
        int iVar2;
        Round pRVar3;
        Vector2 CGBNABAHNKJ_00;

        pRVar3 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar3, null);
        if (bVar1)
        {
            return 0;
        }
        pRVar3 = this.GetRound(this.NKGAAGJPCAN);
        CGBNABAHNKJ_00 = CGBNABAHNKJ;
        iVar2 = pRVar3.GetTile(CGBNABAHNKJ_00);
        return iVar2;
    }

    public void HideTileMarkAllForTutorial()
    {
        bool bVar1;
        Round pRVar2;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        pRVar2.HideTileMarkAllForTutorial();
        return;
    }

    public bool IsBossAppearDirection()
    {
        int LILCPCEJMAP;
        TableManager this_00;
        GameInfo this_01;
        Stage pAVar1;
        StageStr GStack_248;
        RoundTableStr GStack_150;
        StageStr GStack_128;

        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        GStack_128 = this_01.CurrentStage;
        pAVar1 = Stage.Instance;
        LILCPCEJMAP = pAVar1.NKGAAGJPCAN;
        GStack_248 = GStack_128;
        GStack_150 = this_00.GetRoundTable(GStack_248, LILCPCEJMAP);
        return GStack_150.mIsAppearDirection;
    }

    public void LoadPlayScene()
    {
        Round this_00;
        UPSceneManager this_01;
        GameInfo this_02;
        MapTableStr GStack_78;

        this_00 = this.INPDIIAIACC[this.NKGAAGJPCAN];
        this_00.NotifyPrepare();
        this_01 = UPSceneManager.Instance;
        this_02 = GameInfo.Instance;
        GStack_78 = this_02.GetMapTableByRound(this.NKGAAGJPCAN);
        this_01.LoadPlayScene(GStack_78.mSceneNameStr, () =>
        {
            IEnumerator routine;
            UIManager pUVar1;

            UtilityClass.DeviceTestLogger("FSM Prepare", string.Empty);
            routine = this.CoroutineLoadPlaySceneComplete();
            this.StartCoroutine(routine);
            UtilityClass.DeviceTestLogger("FSM Prepare2", string.Empty);
            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Loading);
            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            return;
        });
        return;
    }

    public void NextRound()
    {
        int val2;
        int val1;
        int val2_00;
        GameInfo this_00;
        StageStr GStack_128;

        this_00 = GameInfo.Instance;
        GStack_128 = this_00.CurrentStage;
        if ((GStack_128.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
        {
            this.NKGAAGJPCAN = 0;
            this.NEOJPJEOJDG = (this.NEOJPJEOJDG) + (1);
        }
        else
        {
            val2 = (this.NKGAAGJPCAN) + (1);
            this.NKGAAGJPCAN = val2;
            this.NEOJPJEOJDG = 0;
            Math.Max(0, val2);
            val1 = this.NKGAAGJPCAN;
            val2_00 = this.INPDIIAIACC.Count;
            Math.Min(val1, val2_00);
        }
        return;
    }

    public void NotifyPrepareRound()
    {
        int iVar1;
        int iVar2;
        int IDHGKKFODNL;
        Round pRVar3;
        BattlePartyManager this_00;
        BattleCamera this_01;
        DungeonClearMissionManager this_02;
        DungeonRankMissionManager this_03;
        BattleRule this_04;
        ScreenDirectionManager this_05;
        ScreenDecoManager this_06;

        iVar1 = this.NKGAAGJPCAN;
        if (((-(1)) < (iVar1)) && iVar1 < TotalRoundCount)
        {
            pRVar3 = this.GetRound(this.NKGAAGJPCAN);
            pRVar3.InitTile();
        }
        this_00 = BattlePartyManager.Instance;
        this_00.NotifyPrepareRound(this.NKGAAGJPCAN);
        this_01 = BattleCamera.Instance;
        this_01.NotifyPrepareRound(this.NKGAAGJPCAN);
        this_06 = this.LMFMNCDLHDM;
        iVar2 = this.NKGAAGJPCAN;
        IDHGKKFODNL = this.TotalRoundCount;
        this_06.NotifyPrepareRound(iVar2, IDHGKKFODNL);
        this_02 = DungeonClearMissionManager.Instance;
        this_02.NotifyPrepareRound(this.NKGAAGJPCAN);
        this_03 = DungeonRankMissionManager.Instance;
        this_03.NotifyPrepareRound();
        this_04 = BattleRule.Instance;
        this_04.NotifyPrepareRound(this.NKGAAGJPCAN);
        this_05 = ScreenDirectionManager.Instance;
        this_05.NotifyPrepareRound(this.NKGAAGJPCAN);
        pRVar3 = this.GetRound(this.NKGAAGJPCAN);
        pRVar3.NotifyPrepareRound();
        return;
    }

    public float GetCurrentMap_GetCharacterLightProbeSetValue()
    {
        bool bVar1;
        Round pRVar2;
        float fVar3;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return 0.0f;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        fVar3 = pRVar2.GetCurrentMap_CharacterLightProbeSetValue();
        return fVar3;
    }

    public Color GetCurrentMap_GetCharacterOutRimColor()
    {
        bool bVar1;
        Round pRVar2;
        Color CVar3;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            CVar3 = Color.white;
            return CVar3;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        CVar3 = pRVar2.GetCurrentMap_CharacterOutRimColor();
        return CVar3;
    }

    public float GetCurrentMap_ShadowLengthX()
    {
        bool bVar1;
        Round pRVar2;
        float fVar3;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return 0.0f;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        fVar3 = pRVar2.GetCurrentMap_CharacterShadowLengthX();
        return fVar3;
    }

    public float GetCurrentMap_ShadowLengthY()
    {
        bool bVar1;
        Round pRVar2;
        float fVar3;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return 0.0f;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        fVar3 = pRVar2.GetCurrentMap_CharacterShadowLengthY();
        return fVar3;
    }

    public float GetCurrentMap_ShadowPower()
    {
        bool bVar1;
        Round pRVar2;
        float fVar3;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return 0.0f;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        fVar3 = pRVar2.GetCurrentMap_CharacterShadowPower();
        return fVar3;
    }

    public int GetCurrentMapHeight()
    {
        bool bVar1;
        int iVar2;
        Round pRVar3;

        pRVar3 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar3, null);
        if (bVar1)
        {
            return 0;
        }
        pRVar3 = this.GetRound(this.NKGAAGJPCAN);
        iVar2 = pRVar3.GetMapHeight();
        return iVar2;
    }

    public int GetCurrentMapWidth()
    {
        bool bVar1;
        int iVar2;
        Round pRVar3;

        pRVar3 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar3, null);
        if (bVar1)
        {
            return 0;
        }
        pRVar3 = this.GetRound(this.NKGAAGJPCAN);
        iVar2 = pRVar3.GetMapWidth();
        return iVar2;
    }

    public float GetMapBloom_Intensity()
    {
        bool bVar1;
        Round pRVar2;
        float fVar3;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return 0.0f;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        fVar3 = pRVar2.GetMapBloom_Intensity();
        return fVar3;
    }

    public float GetMapBloom_Radius()
    {
        bool bVar1;
        Round pRVar2;
        float fVar3;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return 0.0f;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        fVar3 = pRVar2.GetMapBloom_Radius();
        return fVar3;
    }

    public float GetMapBloom_SoftKnee()
    {
        bool bVar1;
        Round pRVar2;
        float fVar3;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return 0.0f;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        fVar3 = pRVar2.GetMapBloom_SoftKnee();
        return fVar3;
    }

    public float GetMapBloom_ThresholdGamma()
    {
        bool bVar1;
        Round pRVar2;
        float fVar3;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return 0.0f;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        fVar3 = pRVar2.GetMapBloom_ThresholdGamma();
        return fVar3;
    }

    public bool IsFirstDungeonEnter()
    {
        if (((this.NKGAAGJPCAN) == (0)) && ((this.NEOJPJEOJDG) == (0)))
        {
            return true;
        }
        return false;
    }

    public bool IsMapBloom_AntiFlicker()
    {
        bool bVar1;
        Round pRVar2;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return false;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = pRVar2.IsMapBloom_AntiFlicker();
        return bVar1;
    }

    public void SetCurrentMapTile(Vector2 CGBNABAHNKJ, List<Vector2> MBABIMEILAI, int LAGADCPBHJG)
    {
        bool bVar1;
        Round pRVar2;
        Vector2 CGBNABAHNKJ_00;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        CGBNABAHNKJ_00 = CGBNABAHNKJ;
        pRVar2.SetTile(CGBNABAHNKJ_00, MBABIMEILAI, LAGADCPBHJG);
        return;
    }

    public void PreCachingUIResources()
    {
        UIFont pIVar1;
        int iVar2;
        List<List<BattlePawnSpellStr>> this_00;
        string item;
        bool bVar3;
        EDevicePerformanceType GVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        FontStyle FVar10;
        BattlePartyManager this_01;
        List<BattlePawn> this_02;
        List<string> this_03;
        List<string> this_04;
        List<string> this_05;
        BattlePawn this_06;
        List<BattlePawnSpellStr> this_07;
        TableManager pTVar11;
        TableManager this_08;
        string pDVar12;
        GameObject pGVar13;
        UISprite this_09;
        UI_Battle pUVar14;
        Transform pTVar15;
        UILabel[] pUVar16;
        UISprite[] pUVar16_sprite;
        Font pFVar17;
        UIAtlas pIVar19;
        UIFont pSVar20;
        string pSVar20_s;
        StringBuilder this_10;
        char[] pCVar21;
        string[] pSVar23;
        UIAtlas pUVar24;
        int iVar26;
        uint uVar30;
        UISprite pUVar31;
        int iVar32;
        int index;
        CommonRscEnumData.Data pCVar33;
        UILabel ppUVar34;
        int index_00;
        CacheFont GStack_168;
        BattlePawnSkillStr auStack_108;
        BattlePawnSpellStr auStack_108_spell;
        SpellTableStr auStack_150;
        SpellResourceTableStr auStack_108_rsc;
        CommonRscStr auStack_108_comm;
        CacheFont auStack_108_font;
        CacheFont auStack_150_font;

        GVar4 = DeviceInfo.GetDeviceMemoryType();
        if ((GameDefine.EDevicePerformanceType.Low) < (GVar4))
        {
            this_01 = BattlePartyManager.Instance;
            this_02 = this_01.GetAllRoundAllPawnList(true);
            iVar5 = this_02.Count;
            this_03 = new();
            this_04 = new();
            this_05 = new();
            if ((0) < (iVar5))
            {
                iVar26 = 0;
                do
                {
                    this_06 = this_02[iVar26];
                    iVar6 = this_06.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ALL);
                    if ((0) < (iVar6))
                    {
                        iVar32 = 0;
                        do
                        {
                            auStack_108 = this_06.GetNormalSkill(iVar32, GameDefine.ESKILL_DIVIDE_TYPE.ALL);
                            item = auStack_108.mDescriptionStr;
                            pDVar12 = auStack_108.mIconNameStr;
                            this_00 = auStack_108.mSpellList;
                            iVar2 = auStack_108.mTotalHitValue;
                            bVar3 = string.IsNullOrEmpty(auStack_108.mDescriptionStr);
                            if (!(bVar3))
                            {
                                iVar7 = item.Length;
                                if ((1) < (iVar7))
                                {
                                    bVar3 = this_03.Contains(item);
                                    if (!(bVar3))
                                    {
                                        this_03.Add(item);
                                    }
                                }
                            }
                            bVar3 = string.IsNullOrEmpty(pDVar12);
                            if (!(bVar3))
                            {
                                iVar7 = pDVar12.Length;
                                if ((1) < (iVar7))
                                {
                                    bVar3 = this_05.Contains(pDVar12);
                                    if (!(bVar3))
                                    {
                                        this_05.Add(pDVar12);
                                    }
                                }
                            }
                            if ((0) < (iVar2))
                            {
                                index = 0;
                                do
                                {
                                    this_07 = this_00[index];
                                    iVar7 = this_07.Count;
                                    if ((0) < (iVar7))
                                    {
                                        index_00 = 0;
                                        do
                                        {
                                            pTVar11 = TableManager.Instance;
                                            auStack_108_spell = this_07[index_00];
                                            auStack_150 = pTVar11.GetSpellTable(auStack_108_spell.mTableID);
                                            pDVar12 = auStack_150.mSpellExplanationInDescriptionTableStr;
                                            iVar9 = auStack_150.mTableID;
                                            bVar3 = string.IsNullOrEmpty(auStack_150.mSpellExplanationInDescriptionTableStr);
                                            if (!(bVar3))
                                            {
                                                iVar8 = pDVar12.Length;
                                                if ((1) < (iVar8))
                                                {
                                                    bVar3 = this_03.Contains(pDVar12);
                                                    if (!(bVar3))
                                                    {
                                                        this_03.Add(pDVar12);
                                                    }
                                                }
                                            }
                                            pTVar11 = TableManager.Instance;
                                            auStack_108_rsc = pTVar11.GetSpellResourceTableBySpellTableID(iVar9);
                                            pDVar12 = auStack_108_rsc.mSpecial_effect;
                                            bVar3 = string.IsNullOrEmpty(auStack_108_rsc.mSpecial_effect);
                                            if (!(bVar3))
                                            {
                                                iVar9 = pDVar12.Length;
                                                if ((1) < (iVar9))
                                                {
                                                    bVar3 = this_04.Contains(pDVar12);
                                                    if (!(bVar3))
                                                    {
                                                        this_04.Add(pDVar12);
                                                    }
                                                }
                                            }
                                            index_00 = (index_00) + (1);
                                        } while ((iVar7) != (index_00));
                                    }
                                    index = (index) + (1);
                                } while ((index) != (iVar2));
                            }
                            iVar32 = (iVar32) + (1);
                        } while ((iVar32) != (iVar6));
                    }
                    iVar26 = (iVar26) + (1);
                } while ((iVar26) != (iVar5));
            }
            pTVar11 = TableManager.Instance;
            this_08 = TableManager.Instance;
            pCVar33 = CommonRscEnumData.mStr_ResistanceDescriptionTableID;
            auStack_108_comm = this_08.GetCommonRscInfo(pCVar33.mId);
            pDVar12 = pTVar11.GetDescription(auStack_108_comm.mRscInfoStr);
            this_03.Add(pDVar12);
            pTVar11 = TableManager.Instance;
            pDVar12 = pTVar11.GetDescription("battle0037");
            this_03.Add(pDVar12);
            pGVar13 = this.gameObject;
            this_09 = pGVar13.AddComponent<UISprite>();
            pUVar14 = UI_Battle.Instance;
            pGVar13 = pUVar14.gameObject;
            pTVar15 = pGVar13.transform;
            pUVar16 = pTVar15.GetComponentsInChildren<UILabel>();
            uVar30 = 0;
            while (true)
            {
                if ((pUVar16.Length) <= (uVar30))
                {
                    break;
                }
                ppUVar34 = pUVar16[uVar30];
                pFVar17 = ppUVar34.trueTypeFont;
                pSVar20 = ppUVar34.bitmapFont;
                iVar5 = ppUVar34.fontSize;
                FVar10 = ppUVar34.fontStyle;

                auStack_108_font = new()
                {
                    font = pFVar17,
                    bitmapFont = pSVar20,
                    size = iVar5,
                    style = FVar10
                };
                this.CHGIPELDMDA.Add(auStack_108_font);
                uVar30 = (uVar30) + (1);
            }
            iVar5 = this_03.Count;
            iVar6 = this.CHGIPELDMDA.Count;
            if ((0) < (iVar5))
            {
                iVar26 = 0;
                do
                {
                    if ((0) < (iVar6))
                    {
                        iVar32 = 0;
                        do
                        {
                            auStack_108_font = this.CHGIPELDMDA[iVar32];
                            pFVar17 = auStack_108_font.font;
                            bVar3 = pFVar17 != null;
                            if (bVar3)
                            {
                                auStack_108_font = this.CHGIPELDMDA[iVar32];
                                pFVar17 = auStack_108_font.font;
                                auStack_150_font = this.CHGIPELDMDA[iVar32];
                                iVar7 = auStack_150_font.size;
                                GStack_168 = this.CHGIPELDMDA[iVar32];
                                FVar10 = GStack_168.style;
                                pDVar12 = this_03[iVar26];
                                UtilityClass.PrecacheFontGlyphs(pFVar17, iVar7, FVar10, pDVar12);
                            }
                            auStack_108_font = this.CHGIPELDMDA[iVar32];
                            if ((auStack_108_font.bitmapFont) != (null))
                            {
                                auStack_108_font = this.CHGIPELDMDA[iVar32];
                                pSVar20 = auStack_108_font.bitmapFont;
                                pIVar19 = pSVar20.atlas;
                                this_09.atlas = pIVar19;
                                auStack_150_font = this.CHGIPELDMDA[iVar32];
                                pIVar1 = auStack_150_font.bitmapFont;
                                pSVar20_s = pIVar1.spriteName;
                                this_09.spriteName = pSVar20_s;
                            }
                            iVar32 = (iVar32) + (1);
                        } while ((iVar32) != (iVar6));
                    }
                    iVar26 = (iVar26) + (1);
                } while ((iVar26) != (iVar5));
            }
            pUVar14 = UI_Battle.Instance;
            pGVar13 = pUVar14.gameObject;
            pTVar15 = pGVar13.transform;
            pUVar16_sprite = pTVar15.GetComponentsInChildren<UISprite>();
            uVar30 = 0;
            while (true)
            {
                if ((pUVar16_sprite.Length) <= (uVar30))
                {
                    break;
                }
                pUVar31 = pUVar16_sprite[uVar30];
                pIVar19 = pUVar31.atlas;
                this_09.atlas = pIVar19;
                pUVar31 = pUVar16_sprite[uVar30];
                pSVar20_s = pUVar31.spriteName;
                this_09.spriteName = pSVar20_s;
                uVar30 = (uVar30) + (1);
            }
            this_10 = new();
            iVar5 = this_05.Count;
            if ((0) < (iVar5))
            {
                iVar26 = 0;
                do
                {
                    pDVar12 = this_05[iVar26];
                    pCVar21 = new char[1];
                    pCVar21[0] = '#';
                    pSVar23 = pDVar12.Split(pCVar21);
                    pSVar20_s = pSVar23[0];
                    pUVar24 = UIUtilityClass.LoadAtlas(pSVar20_s);
                    this_09.atlas = pUVar24;
                    this_09.spriteName = pSVar23[1];
                    iVar26 = (iVar26) + (1);
                } while ((iVar5) != (iVar26));
            }
            iVar5 = this_10.Length;
            this_10.Remove(0, iVar5);
            iVar5 = this_04.Count;
            if ((0) < (iVar5))
            {
                iVar26 = 0;
                do
                {
                    pDVar12 = this_04[iVar26];
                    pCVar21 = new char[1];
                    pCVar21[0] = '#';
                    pSVar23 = pDVar12.Split(pCVar21);
                    pSVar20_s = pSVar23[0];
                    pUVar24 = UIUtilityClass.LoadAtlas(pSVar20_s);
                    this_09.atlas = pUVar24;
                    this_09.spriteName = pSVar23[1];
                    iVar26 = (iVar26) + (1);
                } while ((iVar5) != (iVar26));
            }
            GameObject.Destroy(this_09);
        }
        return;
    }

    public IEnumerator CoroutineLoadPlaySceneComplete()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        int GKNKCCCADCJ = 0;

        int iVar1;
        bool bVar2;
        UPSceneManager pUVar3;
        Stage pSVar4;
        Stage pAVar5;
        UI_Battle this_00;
        BattleCamera this_02;
        WaitForSeconds pWVar6;
        Stage this_03;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            this_03 = this;
            if ((iVar1) == (2))
            {
                DKPPOLODFOJ = -(1);
                pSVar4 = Stage.Instance;
                bVar2 = pSVar4.IsBossAppearDirection();
                if (!(bVar2))
                {
                    this_03.GotoState(Stage.EStageState.BeginRound);
                }
                bVar2 = false;
            }
            else
            {
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    iVar1 = (GKNKCCCADCJ) + (1);
                    GKNKCCCADCJ = iVar1;
                    if ((0x13) < (iVar1))
                    {
                        pUVar3 = UPSceneManager.Instance;
                        pUVar3.EndFade(null, 0.0f);
                        this_03.PlayEffect_RoundStart();
                        pSVar4 = Stage.Instance;
                        bVar2 = pSVar4.IsBossAppearDirection();
                        if (bVar2)
                        {
                            this_03.GotoState(Stage.EStageState.BeginRound);
                        }
                        pAVar5 = Stage.Instance;
                        if (((pAVar5.NKGAAGJPCAN) == (0)) && (pAVar5.NEOJPJEOJDG == (0)))
                        {
                            this_02 = BattleCamera.Instance;
                            if ((this_02) != (null))
                            {
                                this_02.DungeonIntroEffect();
                                if ((this_03) != (null))
                                {
                                    pWVar6 = this_03.NEFDENBJMKC;
                                    DKPPOLODFOJ = 2;
                                    HNDLHAEMIJF = pWVar6;
                                    yield return HNDLHAEMIJF; continue;
                                }
                            }
                        }
                        if ((0) < (this_03.NKGAAGJPCAN))
                        {
                            this_00 = UI_Battle.Instance;
                            this_00.SetFade(false, () =>
                            {
                                bool bVar1;
                                Stage this_00;

                                this_00 = Stage.Instance;
                                bVar1 = this_00.IsBossAppearDirection();
                                if (bVar1)
                                {
                                    return;
                                }
                                this.GotoState(Stage.EStageState.BeginRound);
                                return;
                            });
                        }
                        yield break;
                    }
                }
                else
                {
                    if ((iVar1) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    this_03.NotifyPrepareRound();
                    pUVar3 = UPSceneManager.Instance;
                    pUVar3.BeginFade(null, 0.0f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                    GKNKCCCADCJ = 0;
                }
                bVar2 = true;
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
            }
            if (bVar2)
            {
                yield return HNDLHAEMIJF;
                continue;
            } else
            {
                yield break;
            }
        }
    }

    public void HideWarningTileEffect(int GIEFNOMKNBA)
    {
        bool bVar1;
        Round pRVar2;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        pRVar2.HideWarningTileEffect(GIEFNOMKNBA);
        return;
    }

    public void NotifyDiePawnForMapDirection()
    {
        bool bVar1;
        int PFKCOOFLJKJ;
        Round pRVar2;
        BattlePartyManager this_00;
        BattleParty this_01;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetEnemyParty();
        PFKCOOFLJKJ = this_01.GetMemberCount(false, true);
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        pRVar2.NotifyDieEnemyPartyPawn(PFKCOOFLJKJ);
        return;
    }

    public void StartMapAnimation_End()
    {
        bool bVar1;
        Round pRVar2;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        pRVar2.StartMapAnimation_End();
        return;
    }

    public void StartMapAnimation_Start()
    {
        bool bVar1;
        Round pRVar2;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        pRVar2.StartMapAnimation_Start();
        return;
    }

    public void PlayEffect_RoundStart()
    {
        bool bVar1;
        Round pRVar2;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        pRVar2.PlayEffect_RoundStart();
        return;
    }

    public void SetScreenEffect(GameDefine.ESCREEN_DIRECTION_TYPE GFDCMHJJHFD)
    {
        bool bVar1;
        Round pRVar2;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        pRVar2.SetScreenEffect(GFDCMHJJHFD);
        return;
    }

    public void PlayDafaultMapAnimation()
    {
        bool bVar1;
        Round pRVar2;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        pRVar2.PlayDafaultMapAnimation();
        return;
    }

    public void EndScreenDecoHide()
    {
        this.LMFMNCDLHDM.EndHide();
        return;
    }

    public Transform GetCurrentMap_ResourceTransform()
    {
        bool bVar1;
        Round pRVar2;
        Transform pTVar3;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return null;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        pTVar3 = pRVar2.GetMapResourceTransform();
        return pTVar3;
    }

    public void ResetShowHide()
    {
        bool bVar1;
        Round pRVar2;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        pRVar2.ResetShowHide();
        return;
    }

    public void ShowWarningTileEffect_ScreenDirection(bool ONABENKMFJP)
    {
        bool bVar1;
        Round pRVar2;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        pRVar2.ShowWarningTileEffect_ScreenDirection(ONABENKMFJP);
        return;
    }

    public void StartScreenDecoHide()
    {
        this.LMFMNCDLHDM.StartHide();
        return;
    }

    public void Excute_ClearRound()
    {
        GameInfo this_00;
        BattlePartyManager this_01;
        UI_Battle this_02;
        Action this_03;
        StageStr GStack_128;

        this_00 = GameInfo.Instance;
        GStack_128 = this_00.CurrentStage;
        if ((GStack_128.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
        {
            this_01 = BattlePartyManager.Instance;
            this_01.NotifyClearRound(this.NKGAAGJPCAN);
            this.GotoState(Stage.EStageState.PrepareRound);
        }
        else
        {
            this_02 = UI_Battle.Instance;
            this_02.SetFade(true, () =>
            {
                int iVar1;
                int iVar2;
                BattlePartyManager this_00;
                Round pDVar3;
                Round this_01;

                this_00 = BattlePartyManager.Instance;
                this_00.NotifyClearRound(this.NKGAAGJPCAN);
                iVar1 = this.NKGAAGJPCAN;
                if ((-(1)) < (iVar1))
                {
                    iVar2 = this.INPDIIAIACC.Count;
                    if ((iVar1) < (iVar2))
                    {
                        pDVar3 = this.INPDIIAIACC[this.NKGAAGJPCAN];
                        if ((pDVar3) is not (null))
                        {
                            this_01 = this.INPDIIAIACC[this.NKGAAGJPCAN];
                            this_01.NotifyClear();
                        }
                    }
                }
                this.GotoState(Stage.EStageState.PrepareRound);
                return;
            });
        }
        return;
    }

    public void ShowTileTargetMark(Vector2 ILFONPCPNGD)
    {
        bool bVar1;
        Round pRVar2;
        Vector2 ILFONPCPNGD_00;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        ILFONPCPNGD_00 = ILFONPCPNGD;
        pRVar2.ShowTileTargetMark(ILFONPCPNGD_00);
        return;
    }

    public void GuildbossPhasechangeShader()
    {
        bool bVar1;
        Round pRVar2;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        pRVar2.GuildbossPhasechangeShader();
        return;
    }

    public IntRect GetMapRectWithoutBigBoss()
    {
        bool bVar1;
        Round pRVar2;
        IntRect GVar3;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        GVar3 = new();
        if (!(bVar1))
        {
            pRVar2 = this.GetRound(this.NKGAAGJPCAN);
            GVar3 = pRVar2.GetMapRectWithoutBigBoss();
        }
        return GVar3;
    }

    public bool GetIsTouchInTile(Vector2 HCDMIDFEIBA)
    {
        bool bVar1;
        Round pRVar2;
        Vector2 HCDMIDFEIBA_00;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return false;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        HCDMIDFEIBA_00 = HCDMIDFEIBA;
        bVar1 = pRVar2.GetIsTouchInTile(HCDMIDFEIBA_00);
        return bVar1;
    }

    public bool IsWarningTile(Vector2 ILFONPCPNGD)
    {
        bool bVar1;
        Round pRVar2;
        Vector2 ILFONPCPNGD_00;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = Equals(pRVar2, null);
        if (bVar1)
        {
            return false;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        ILFONPCPNGD_00 = ILFONPCPNGD;
        bVar1 = pRVar2.IsWarningTile(ILFONPCPNGD_00);
        return bVar1;
    }

    public bool IsEndRoundClear()
    {
        bool bVar1;
        int iVar2;
        BattleRule this_00;
        GameInfo this_01;
        WaveManager this_02;
        int iVar3;
        StageStr GStack_128;

        this_00 = BattleRule.Instance;
        bVar1 = this_00.IsStageClearForCheat();
        if (!(bVar1))
        {
            this_01 = GameInfo.Instance;
            GStack_128 = this_01.CurrentStage;
            if ((GStack_128.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
            {
                iVar3 = this.NEOJPJEOJDG;
                this_02 = WaveManager.Instance;
                iVar2 = this_02.GetTotalWaveCount();
            }
            else
            {
                iVar3 = this.NKGAAGJPCAN;
                iVar2 = this.TotalRoundCount;
            }
            if ((iVar3) < ((iVar2) + (-(1))))
            {
                return false;
            }
        }
        return true;
    }

    public void StartGameEnd(EBATTLE_RESULT_TYPE NLJDAHGDMBH)
    {
        this.GotoState(Stage.EStageState.Ending);
        return;
    }

    public void StartRoundEnd()
    {
        this.GotoState(Stage.EStageState.ClearRound);
        return;
    }

    public void ShowWarningTileEffect(int GIEFNOMKNBA, List<Vector2> LGFIPLCALIN)
    {
        bool bVar1;
        Round pRVar2;

        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        bVar1 = object.Equals(pRVar2, null);
        if (bVar1)
        {
            return;
        }
        pRVar2 = this.GetRound(this.NKGAAGJPCAN);
        pRVar2.ShowWarningTileEffect(GIEFNOMKNBA, LGFIPLCALIN);
        return;
    }
}