using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Tutorial;
using UnityEngine;
using static GameDefine;

public class BattleRule : MonoSingletonT<BattleRule>
{
    private List<int> OOGLCKFLPAG;
    private List<int> JDDEJMHAMBN;
    private List<int> MIABLBBPFOC;
    private List<int> FLCJADDDCIE;
    private int PELCFJHFEDC;
    private List<int> JCEGFDOBAAL;
    private List<int> JGGACKEACGB;
    private List<int> EMBOANCFHAL;
    private List<int> DNGIEMJLEHP;
    private List<int> PJLJPKFJCCI;
    private List<int> IEIKOMEPBEG;
    private List<int> OJJJLMKCABA;
    private List<BattlePawn> OBKAPKOJMKJ;
    private bool GFKPHNPCPDG;
    private List<int> FMDCMNLKNGL;
    private List<int> DIJDNAHFGBP;
    private List<int> GFMMGELBDBP;
    private List<int> MNDJGBPONAG;
    private List<int> MIMMJFJDLGJ;
    private List<int> DENCPFEPDIA;
    public int mLastCoopAttackerUID;
    public int mCoopOverlapDamageValue;
    public int mCoopOverlapShareDamageValue;
    private StringBuilder EBMOJMIMMKE;
    private int DOHMDCDJPIH;
    private bool IMAEGAIDDAA;
    private bool BKAFKPIDALF;
    private const float ENILOAGDLNI = 0.2f;
    private EBATTLE_RULE_STATE AGIGKBCNFEH;
    private EBATTLE_RULE_STATE IEDLEDCBPCA;
    private EBATTLE_RULE_STATE EAOKCDJLPOO;
    private TurnManager ECHLHPKPELI;
    private int LHCDPIOFCHH;
    private int GGEBJLBMPCG;
    private Dictionary<int, int> BHNMCGHAKCF;
    private int BKMHMGGJMHI;
    private Dictionary<int, int> LCKBFMIHMMP;
    private Dictionary<int, int> EJAANKGCLHA;
    private Vector2 JBMHLKKICAG;
    private List<int> LIMCOEJMNKO;
    private Vector2 OHGNJPIAOCK;
    private GameDefine.EBATTLE_RESULT_TYPE GCHBFFMDEMN;
    private List<int> JOLNDLDHEEJ;
    private int MKPDKJCAFDK;
    private bool PHIPMAIELLC;
    private bool GBCHOHKHIIF;
    private int CGOGJEPDEKF;
    private GameDefine.EBATTLE_RESULT_TYPE PEJNOEKIKNE;
    private WaitForSeconds GLFJMAKKJLH;
    private bool NMIEKBKDHMP;
    private SuddenDeathStr PMLCNDOBEOO;
    private bool JDOAANAGMON;
    private int FDMIJBFFOMO;
    private int ILMFGJIKHDK;
    private List<GameDefine.EPROMOTE_GUIDE_BATTLE_CHECK_TYPE> AJAMBLKHKND;
    private int GIEFJAMDEBD;
    private Coroutine LHGJMGIJEMA;
    private int DFGEHKAIEPI;
    private EBATTLE_RULE_STATE MHGKEHIOKCN;
    private float LKMMLKABHEH;
    private Dictionary<EBATTLE_RULE_STATE, float> DJCAFODHJBO;
    private int ANIOFNGELKE;
    private bool DOFFJJFNMBE;
    private Dictionary<int, List<int>> AJPOHJNGPPB;
    private List<BattlePawn> JAJMEJJDNKL;
    private int NAJLILDIHHB;
    private bool PPKDFNHHANK;
    private bool BGKHDLOIEOJ;
    private List<int> FNFFEJODFAA;
    private bool ANIGHMANPJN;
    private bool KABENNIEHOG;
    private WaitForSeconds BMAIPMFIKGB;
    private int BFEKCMFAOAF;
    private int MJDLMPNKJND;
    private bool DBDKMMGIBPH;
    private int OBGJNEOBFIA;
    private List<int> BDKLJGFFIGE;
    private List<BattlePawn> AKDHMIHJDJI;
    private List<int> OACPDGLECJL;
    private int PJDAGPPLHJB;
    private int APKKFJABHIL;
    private List<int> NCHKHFJFABF;
    private bool LLHFKBLOJPI;
    private List<int> CLNPDGIIHKA;
    private WaitForSeconds FBBLEOMADCM;

    public enum EBATTLE_RULE_STATE
    {
        None = 0,
        AppearEnemyBoss = 1,
        AppearEnemy = 2,
        Story_Intro = 3,
        AppearUser = 4,
        ShowUI = 5,
        ActivePassive_RoundStart = 6,
        StartTurn = 7,
        EnableTurn = 8,
        ApplyKeepDamage = 9,
        ActivePassive_PreMissionCheck_1 = 10,
        MissionCheck_1 = 11,
        StoryCheck_1 = 12,
        ApplyKeepHeal = 13,
        ActivePassive_TurnStart = 14,
        ActivePassive_TurnStart1 = 15,
        StoryCheck_PreCheckWaitingCoolSkill = 16,
        Waiting_ChangeTurnDirection = 17,
        Decide = 18,
        Check_PrepareWaitingCoolSkill = 19,
        SetInfo_SkillReAct = 20,
        AttackerAction = 21,
        TargetAction_ActiveSkillTarget_FinalHitSkill = 22,
        TargetAction_Waiting_CounterAttack = 23,
        TargetAction_CounterAttackTarget_FinalHitSkill = 24,
        Remain_MoveToPos = 25,
        ActivePassive_PreMissionCheck_2 = 26,
        MissionCheck_2 = 27,
        ApplyPassive_DamagedTargetParty = 28,
        StoryCheck_2 = 29,
        Continue_Prepare_WaitingCollSkill = 30,
        MoveToTile = 31,
        ApplyPassive_ReachDestination = 32,
        Check_SkillReAct = 33,
        Check_RemainAP = 34,
        ActivePassive_TurnEnd1 = 35,
        ActivePassive_TurnEnd2 = 36,
        ActivePassive_TurnEnd3 = 37,
        StoryCheck_TurnEnd3 = 38,
        Reduce_SpellKeepTurn = 39,
        ActivePassive_TurnEnd4 = 40,
        ActivePassive_PreMissionCheck_3 = 41,
        MissionCheck_3 = 42,
        StoryCheck_3 = 43,
        Reduce_SkillCoolTime = 44,
        Reduce_TurnCount = 45,
        MissionCheck_4 = 46,
        Check_BonusTurn = 47,
        EndTurn = 48,
        Check_EndRound = 49,
        SetNextRound = 50,
        Show_EndRound_Direction = 51,
        StoryCheck_RoundEnd = 52,
        Check_Continue = 53,
        Show_BattleResult = 54,
        Next_Round = 55,
        GameEnd = 56
    }

    private struct SuddenDeathStr
    {
        public int mStartActivateTurn;
        public int mAccumulateInterval;
        public int mIncreaseDamageRate;
    }

    public void Awake()
    {
        TurnManager this_00;
        Dictionary<int, int> pDVar1;
        List<int> pLVar2;
        Vector2 VVar3;
        Vector2 VStack_48;

        this_00 = new();
        this.ECHLHPKPELI = this_00;
        this.LHCDPIOFCHH = 0;
        this.BKMHMGGJMHI = 0;
        pDVar1 = new();
        this.LCKBFMIHMMP = pDVar1;
        VStack_48 = new(-1, -1);
        this.JBMHLKKICAG.x = VStack_48.x;
        this.JBMHLKKICAG.y = VStack_48.y;
        pLVar2 = new();
        this.LIMCOEJMNKO = pLVar2;
        this.PHIPMAIELLC = false;
        pDVar1 = new();
        this.BHNMCGHAKCF = pDVar1;
        pDVar1 = new();
        this.EJAANKGCLHA = pDVar1;
        VVar3 = Vector2.zero;
        this.OHGNJPIAOCK.x = VVar3.x;
        this.OHGNJPIAOCK.y = VVar3.y;
        this.GCHBFFMDEMN = 0;
        this.GBCHOHKHIIF = false;
        this.CGOGJEPDEKF = 0;
        this.ANIOFNGELKE = 0;
        Flag.IsBattleStartTurn = false;
        this.PEJNOEKIKNE = 0;
        this.FDMIJBFFOMO = 0;
        this.ILMFGJIKHDK = -(1);
        this.JDOAANAGMON = false;
        pLVar2 = new();
        this.JOLNDLDHEEJ = pLVar2;
        this.MKPDKJCAFDK = 0;
        this.AJAMBLKHKND = new();
        this.GIEFJAMDEBD = 0;
        this.NMIEKBKDHMP = true;
        this.DFGEHKAIEPI = 0;
        if ((this.DJCAFODHJBO) != (null))
        {
            this.DJCAFODHJBO.Add(EBATTLE_RULE_STATE.AttackerAction, 7.0f);
        }
        this.Inner_Awake_ActivePassive_TutorialPrequelBattle();
        this.Inner_Awake_ActivePassive_RoundStart();
        this.Inner_Awake_ActivePassive_TurnStart();
        this.Inner_Awake_ApplyKeepDamage();
        this.Inner_Awake_ApplyKeepHeal();
        this.Inner_Awake_AttackerAction();
        this.Inner_Awake_TargetAction_ActiveSkillTarget_FinalHitSkill();
        this.InitCounterAttackInfo();
        this.Inner_Awake_Remain_MoveToPos();
        this.Inner_Awake_ApplyPassive_ReachDestination();
        this.Inner_Awake_Reduce_SpellKeepTurn();
        this.Inner_Awake_ApplyPassive_PreMissionCheck_1();
        this.Inner_Awake_ApplyPassive_PreMissionCheck_3();
        this.Inner_Awake_Show_EndRound_Direction();
        this.Inner_Awake_Reduce_SkillCoolTime();
        this.Inner_Awake_ActivePassive_TurnEnd1();
        this.Inner_Awake_ActivePassive_TurnEnd2();
        this.Inner_Awake_ActivePassive_TurnEnd4();
        this.DOFFJJFNMBE = false;
        this.DOHMDCDJPIH = 0;
        return;
    }

    public new void OnDestroy()
    {
        if ((this.ECHLHPKPELI) != (null))
        {
            this.ECHLHPKPELI.OnDestroy();
            this.ECHLHPKPELI = null;
        }
        this.LHCDPIOFCHH = 0;
        this.LCKBFMIHMMP.Clear();
        this.BKMHMGGJMHI = 0;
        this.LIMCOEJMNKO.Clear();
        this.LIMCOEJMNKO = null;
        this.JOLNDLDHEEJ.Clear();
        this.MKPDKJCAFDK = 0;
        this.AJAMBLKHKND.Clear();
        if ((this.DJCAFODHJBO) != (null))
        {
            this.DJCAFODHJBO.Clear();
        }
        this.Inner_Destroy_ActivePassive_RoundStart();
        this.Inner_Destroy_ActivePassive_TurnStart();
        this.Inner_Destroy_ApplyKeepDamage();
        this.Inner_Destroy_ApplyKeepHeal();
        this.Inner_Destroy_AttackerAction();
        this.Inner_Destroy_TargetAction_ActiveSkillTarget_FinalHitSkill();
        this.Inner_Destroy_TargetAction_Waiting_CounterAttack();
        this.Inner_Destroy_Remain_MoveToPos();
        this.Inner_Destroy_ApplyPassive_ReachDestination();
        this.Inner_Destroy_Reduce_SpellKeepTurn();
        this.Inner_Destroy_ApplyPassive_PreMissionCheck_1();
        this.Inner_Destroy_ApplyPassive_PreMissionCheck_3();
        this.Inner_Destroy_Show_EndRound_Direction();
        this.Inner_Destroy_Reduce_SkillCoolTime();
        this.Inner_Destroy_ActivePassive_TurnEnd1();
        this.Inner_Destroy_ActivePassive_TurnEnd2();
        this.Inner_Destroy_ActivePassive_TurnEnd4();
        return;
    }

    public void Update()
    {
        float fVar1;
        float fVar2;
        fVar2 = this.LKMMLKABHEH;
        if (((0.0) < (fVar2)) && ((this.MHGKEHIOKCN) != (0)))
        {
            fVar1 = Time.deltaTime;
            fVar2 = (fVar2) - (fVar1);
            this.LKMMLKABHEH = fVar2;
            if ((fVar2) <= (0.0))
            {
                this.LKMMLKABHEH = 0.0f;
                this.SetState(this.MHGKEHIOKCN);
                this.MHGKEHIOKCN = 0;
            }
        }
        return;
    }

    public void SetState(EBATTLE_RULE_STATE BJEPGOLHPMH)
    {
        EBATTLE_RULE_STATE BVar1;
        object IPJKHGDPJFJ;
        long plVar2;
        object IBCMBJBAJOD;
        EBATTLE_RULE_STATE pBVar3;
        string message;
        IEnumerator routine;
        Coroutine pCVar4;
        float OJGPLCECPJI;
        int local_38;
        EBATTLE_RULE_STATE local_34;

        local_34 = BJEPGOLHPMH;
        local_38 = Time.frameCount;
        IPJKHGDPJFJ = local_38.ToString();
        IBCMBJBAJOD = local_34.ToString();
        message = UtilityClass.StrFormat("{0}, State: {1}", IPJKHGDPJFJ, IBCMBJBAJOD);
        LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_BATTLE_RULE, 0, null);
        BVar1 = this.AGIGKBCNFEH;
        this.AGIGKBCNFEH = local_34;
        this.StopCoroutineInnerGotoState(BVar1);
        this.StartCoroutineInnerGotoState(this.AGIGKBCNFEH);
        if ((this.LHGJMGIJEMA) != (null))
        {
            this.StopCoroutine(this.LHGJMGIJEMA);
        }
        BVar1 = this.AGIGKBCNFEH;
        if (((BattleRule.EBATTLE_RULE_STATE.GameEnd) < (BVar1)) || ((((1L) << (((int)BVar1) & (0x3f))) & (long)(0x1e000000004000eU)) == (0)))
        {
            OJGPLCECPJI = this.GetCoroutineWaitingTime(BVar1);
            routine = this.CoroutineCheckErrorPauseState(OJGPLCECPJI);
            pCVar4 = this.StartCoroutine(routine);
            this.LHGJMGIJEMA = pCVar4;
        }
        return;
    }

    private IEnumerator CoroutineCheckErrorPauseState(float oJGPLCECPJI)
    {
        throw new NotImplementedException();
    }

    private float GetCoroutineWaitingTime(EBATTLE_RULE_STATE bVar1)
    {
        throw new NotImplementedException();
    }

    private void StartCoroutineInnerGotoState(EBATTLE_RULE_STATE aGIGKBCNFEH)
    {
        throw new NotImplementedException();
    }

    private void StopCoroutineInnerGotoState(EBATTLE_RULE_STATE bVar1)
    {
        throw new NotImplementedException();
    }

    private void Inner_Destroy_ActivePassive_TurnEnd4()
    {
        throw new NotImplementedException();
    }

    private void Inner_Destroy_ActivePassive_TurnEnd2()
    {
        throw new NotImplementedException();
    }

    private void Inner_Destroy_ActivePassive_TurnEnd1()
    {
        throw new NotImplementedException();
    }

    private void Inner_Destroy_Reduce_SkillCoolTime()
    {
        throw new NotImplementedException();
    }

    private void Inner_Destroy_Show_EndRound_Direction()
    {
        throw new NotImplementedException();
    }

    private void Inner_Destroy_ApplyPassive_PreMissionCheck_3()
    {
        throw new NotImplementedException();
    }

    private void Inner_Destroy_ApplyPassive_PreMissionCheck_1()
    {
        throw new NotImplementedException();
    }

    private void Inner_Destroy_Reduce_SpellKeepTurn()
    {
        throw new NotImplementedException();
    }

    private void Inner_Destroy_ApplyPassive_ReachDestination()
    {
        throw new NotImplementedException();
    }

    private void Inner_Destroy_Remain_MoveToPos()
    {
        throw new NotImplementedException();
    }

    private void Inner_Destroy_TargetAction_Waiting_CounterAttack()
    {
        throw new NotImplementedException();
    }

    private void Inner_Destroy_TargetAction_ActiveSkillTarget_FinalHitSkill()
    {
        throw new NotImplementedException();
    }

    private void Inner_Destroy_AttackerAction()
    {
        throw new NotImplementedException();
    }

    private void Inner_Destroy_ApplyKeepHeal()
    {
        throw new NotImplementedException();
    }

    private void Inner_Destroy_ApplyKeepDamage()
    {
        throw new NotImplementedException();
    }

    private void Inner_Destroy_ActivePassive_TurnStart()
    {
        throw new NotImplementedException();
    }

    private void Inner_Destroy_ActivePassive_RoundStart()
    {
        throw new NotImplementedException();
    }

    private void Inner_Awake_ActivePassive_TurnEnd4()
    {
        throw new NotImplementedException();
    }

    private void Inner_Awake_ActivePassive_TurnEnd2()
    {
        throw new NotImplementedException();
    }

    private void Inner_Awake_ActivePassive_TurnEnd1()
    {
        throw new NotImplementedException();
    }

    private void Inner_Awake_Reduce_SkillCoolTime()
    {
        throw new NotImplementedException();
    }

    private void Inner_Awake_Show_EndRound_Direction()
    {
        throw new NotImplementedException();
    }

    private void Inner_Awake_ApplyPassive_PreMissionCheck_3()
    {
        throw new NotImplementedException();
    }

    private void Inner_Awake_ApplyPassive_PreMissionCheck_1()
    {
        throw new NotImplementedException();
    }

    private void Inner_Awake_Reduce_SpellKeepTurn()
    {
        throw new NotImplementedException();
    }

    private void Inner_Awake_ApplyPassive_ReachDestination()
    {
        throw new NotImplementedException();
    }

    private void Inner_Awake_Remain_MoveToPos()
    {
        throw new NotImplementedException();
    }

    private void InitCounterAttackInfo()
    {
        throw new NotImplementedException();
    }

    private void Inner_Awake_TargetAction_ActiveSkillTarget_FinalHitSkill()
    {
        throw new NotImplementedException();
    }

    private void Inner_Awake_AttackerAction()
    {
        throw new NotImplementedException();
    }

    private void Inner_Awake_ApplyKeepHeal()
    {
        throw new NotImplementedException();
    }

    private void Inner_Awake_ApplyKeepDamage()
    {
        throw new NotImplementedException();
    }

    private void Inner_Awake_ActivePassive_TurnStart()
    {
        throw new NotImplementedException();
    }

    private void Inner_Awake_ActivePassive_RoundStart()
    {
        throw new NotImplementedException();
    }

    private void Inner_Awake_ActivePassive_TutorialPrequelBattle()
    {
        throw new NotImplementedException();
    }

    public BattleRule()
    {
        StringBuilder this_00;
        WaitForSeconds pWVar1;
        Dictionary<EBATTLE_RULE_STATE, float> this_01;
        List<int> pLVar2;

        this_00 = new();
        this.EBMOJMIMMKE = this_00;
        pWVar1 = new(0.2f);
        this.GLFJMAKKJLH = pWVar1;
        this_01 = new();
        this.DJCAFODHJBO = this_01;
        pWVar1 = new(0.5f);
        this.BMAIPMFIKGB = pWVar1;
        pLVar2 = new();
        this.OACPDGLECJL = pLVar2;
        pLVar2 = new();
        this.NCHKHFJFABF = pLVar2;
        pWVar1 = new(1.0f);
        this.FBBLEOMADCM = pWVar1;
    }

    public void NotifyEnd_BattleResult()
    {
        if ((this.LKMMLKABHEH) <= (0.0))
        {
            this.SetState(EBATTLE_RULE_STATE.GameEnd);
            return;
        }
        this.MHGKEHIOKCN = EBATTLE_RULE_STATE.GameEnd;
        return;
    }

    public void GotoState(EBATTLE_RULE_STATE BJEPGOLHPMH)
    {
        if (BJEPGOLHPMH != EBATTLE_RULE_STATE.Remain_MoveToPos && 0.0f < LKMMLKABHEH)
        {
            MHGKEHIOKCN = BJEPGOLHPMH;
            return;
        }
        SetState(BJEPGOLHPMH);
    }

    public int GetCurrentRoundLimitTurnCount()
    {
        int iVar1;
        iVar1 = this.ECHLHPKPELI.GetCurrentRoundLimitTurnCount();
        return iVar1;
    }

    public int GetCurrentTurnPartyUID()
    {
        int iVar1;
        iVar1 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
        return iVar1;
    }

    public int GetUserCurrentSpendTurnCount()
    {
        int iVar1;
        iVar1 = this.ECHLHPKPELI.GetUserCurrentSpendTurnCount();
        return iVar1;
    }

    public void NotifyBattleGiveUp()
    {
        bool bVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        RealTimePvPManager.EREALTIMEPVP_STATE RVar4;
        GameInfo this_00;
        RealTimePvPManager pRVar5;
        RealTimePvPManager this_01;
        TCPRealTimePVPData this_02;
        RealTimePvPManager.ETCP_SERVER_TYPE EODEHPPLFGM;
        EBATTLE_RESULT_TYPE iVar6;
        RealTimeBattleRankObj GStack_78;

        if ((this.PEJNOEKIKNE) == (0))
        {
            this_00 = GameInfo.Instance;
            GVar3 = this_00.GetStageType();
            if (GVar3 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
            {
                pRVar5 = RealTimePvPManager.Instance;
                RVar4 = pRVar5.GetRealTimePvpState();
                if ((RVar4) == (RealTimePvPManager.EREALTIMEPVP_STATE.BATTLE))
                {
                    bVar2 = EditorGameOption.ProtoBufRealTimePvp;
                    if (bVar2)
                    {
                        this_01 = RealTimePvPManager.Instance;
                        pRVar5 = RealTimePvPManager.Instance;
                        GStack_78 = pRVar5.MyOrWatchUserInfo;
                        this_02 = new TcpRealTimePVPData_ProtoNotifyBattleGiveUp(GStack_78.mUserId);
                        EODEHPPLFGM = RealTimePvPManager.ETCP_SERVER_TYPE.MATCHING;
                    }
                    else
                    {
                        this_01 = RealTimePvPManager.Instance;
                        pRVar5 = RealTimePvPManager.Instance;
                        GStack_78 = pRVar5.MyOrWatchUserInfo;
                        this_02 = new TcpRealTimePVPData_NotifyBattleGiveUp(GStack_78.mUserId);
                        EODEHPPLFGM = RealTimePvPManager.ETCP_SERVER_TYPE.BATTLE;
                    }
                    this_01.Send(EODEHPPLFGM, this_02);
                    pRVar5 = RealTimePvPManager.Instance;
                    if ((pRVar5) != (null))
                    {
                        pRVar5.ShowArenaBlock();
                        return;
                    }
                }
                iVar6 = EBATTLE_RESULT_TYPE.DRAW;
            }
            else
            {
                iVar6 = EBATTLE_RESULT_TYPE.FAIL;
            }
            this.PEJNOEKIKNE = iVar6;
        }
        return;
    }

    public void NotifyTurnEnd(int AGPPIFAPBJM)
    {
        bool bVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        RealTimePvPManager.EREALTIMEPVP_STATE RVar4;
        BattlePartyManager pBVar5;
        Stage pSVar6;
        GameInfo this_00;
        RealTimePvPManager pRVar7;
        TCPRealTimePVPData this_01;
        RealTimePvPManager.ETCP_SERVER_TYPE EODEHPPLFGM;

        pBVar5 = BattlePartyManager.Instance;
        pBVar5.HideAllSelectMark();
        pBVar5 = BattlePartyManager.Instance;
        pBVar5.HideAllShareDamageLine();
        pBVar5 = BattlePartyManager.Instance;
        pBVar5.HideAllAttackGuide(0);
        pBVar5 = BattlePartyManager.Instance;
        pBVar5.ResetTargetMark();
        pSVar6 = Stage.Instance;
        pSVar6.HideAttackRange(false);
        pSVar6 = Stage.Instance;
        pSVar6.HideAttackRange(true);
        this_00 = GameInfo.Instance;
        GVar3 = this_00.GetStageType();
        if (GVar3 != ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            this.Inner_NotifyTurnEnd(AGPPIFAPBJM);
            return;
        }
        pRVar7 = RealTimePvPManager.Instance;
        RVar4 = pRVar7.GetRealTimePvpState();
        if ((RVar4) != (RealTimePvPManager.EREALTIMEPVP_STATE.BATTLE))
        {
            return;
        }
        bVar2 = EditorGameOption.ProtoBufRealTimePvp;
        if (bVar2)
        {
            pRVar7 = RealTimePvPManager.Instance;
            this_01 = new TCPRealTimePVPData_ProtoNotifyTurnEnd(AGPPIFAPBJM);
            EODEHPPLFGM = RealTimePvPManager.ETCP_SERVER_TYPE.MATCHING;
        }
        else
        {
            pRVar7 = RealTimePvPManager.Instance;
            this_01 = new TCPRealTimePVPData_NotifyTurnEnd(AGPPIFAPBJM);
            EODEHPPLFGM = RealTimePvPManager.ETCP_SERVER_TYPE.BATTLE;
        }
        pRVar7.Send(EODEHPPLFGM, this_01);
        pRVar7 = RealTimePvPManager.Instance;
        pRVar7.ShowArenaBlock();
        return;
    }

    public bool CheckUsedActiveSkill(BattlePawn IGBLBAECHJP, BattlePawnSkillStr JLAEHBJFNMH)
    {
        bool bVar1;
        int iVar2;
        List<int> this_00;
        bool uVar5;
        int index;
        Dictionary<int, List<int>> pDVar7;
        BattlePawnSkillStr aEStack_1b0;
        BattlePawnSkillStr GStack_108;

        pDVar7 = this.AJPOHJNGPPB;
        iVar2 = IGBLBAECHJP.GetUID();
        bVar1 = pDVar7.ContainsKey(iVar2);
        if (bVar1)
        {
            pDVar7 = this.AJPOHJNGPPB;
            iVar2 = IGBLBAECHJP.GetUID();
            this_00 = pDVar7[iVar2];
            index = 0;
            do
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (index))
                {
                    bVar1 = false;
                    return bVar1;
                }
                iVar2 = this_00[index];
                GStack_108 = IGBLBAECHJP.GetNormalSkill(iVar2, GameDefine.ESKILL_DIVIDE_TYPE.ALL);
                aEStack_1b0 = GStack_108;
                uVar5 = JLAEHBJFNMH.Equals(aEStack_1b0);
                index = (index) + (1);
            } while (!uVar5);
            bVar1 = true;
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public void Inner_NotifyTurnEnd(int AGPPIFAPBJM)
    {
        BattlePartyManager this_00;
        ReplayManager this_01;
        TCPRealTimePVPData_NotifyTurnEnd this_02;

        this_00 = BattlePartyManager.Instance;
        this_00.HideAllAttackGuide(0);
        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Decide)
        {
            this_01 = ReplayManager.Instance;
            this_02 = new(AGPPIFAPBJM);
            this_01.AddReplayBuffer(this_02);
            if ((this.LKMMLKABHEH) <= (0.0))
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd1);
                return;
            }
            this.MHGKEHIOKCN = EBATTLE_RULE_STATE.ActivePassive_TurnEnd1;
        }
        return;
    }

    internal bool IsTutorialPrequelBattleMode()
    {
        throw new NotImplementedException();
    }

    internal bool IsUserPartyCanCoopAttackForTutorial(int GAOMHIDIAED, int KKAIGNGFNCN)
    {
        throw new NotImplementedException();
    }
}