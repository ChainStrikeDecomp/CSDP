using System;
using System.Collections;
using System.Collections.Generic;
using Tutorial;
using UnityEngine;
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
    public int CurrentWaveIndex { get => NEOJPJEOJDG; }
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
        bVar1 = pRVar2 == null;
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
                if ((pDVar2) == (null))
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

    internal void HideTileTargetMarkAll()
    {
        throw new NotImplementedException();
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
}