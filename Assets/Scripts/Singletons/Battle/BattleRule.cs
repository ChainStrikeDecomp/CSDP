using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Tutorial;
using UnityEngine;
using UnityEngine.UIElements;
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
    public EBATTLE_RULE_STATE AGIGKBCNFEH;
    private EBATTLE_RULE_STATE IEDLEDCBPCA;
    private EBATTLE_RULE_STATE EAOKCDJLPOO;
    private TurnManager ECHLHPKPELI;
    public int LHCDPIOFCHH;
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
    public bool BGKHDLOIEOJ;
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

    public EBATTLE_RULE_STATE CurrentState { get => AGIGKBCNFEH; }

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
        this.JGGACKEACGB.Clear();
        this.JGGACKEACGB = null;
        return;
    }

    private void Inner_Destroy_ActivePassive_TurnEnd2()
    {
        this.JCEGFDOBAAL.Clear();
        this.JCEGFDOBAAL = null;
        return;
    }

    private void Inner_Destroy_ActivePassive_TurnEnd1()
    {
        this.FLCJADDDCIE.Clear();
        this.FLCJADDDCIE = null;
        return;
    }

    private void Inner_Destroy_Reduce_SkillCoolTime()
    {
        this.ResetUsedActiveSkillInfo();
        this.AJPOHJNGPPB.Clear();
        return;
    }

    private void Inner_Destroy_Show_EndRound_Direction()
    {
        this.BDKLJGFFIGE.Clear();
        this.BDKLJGFFIGE = null;
        return;
    }

    private void Inner_Destroy_ApplyPassive_PreMissionCheck_3()
    {
        this.JDDEJMHAMBN.Clear();
        this.JDDEJMHAMBN = null;
        return;
    }

    private void Inner_Destroy_ApplyPassive_PreMissionCheck_1()
    {
        this.OOGLCKFLPAG.Clear();
        this.OOGLCKFLPAG = null;
        return;
    }

    private void Inner_Destroy_Reduce_SpellKeepTurn()
    {
        this.JAJMEJJDNKL.Clear();
        this.JAJMEJJDNKL = null;
        this.NAJLILDIHHB = 0;
        return;
    }

    private void Inner_Destroy_ApplyPassive_ReachDestination()
    {
        this.OBKAPKOJMKJ.Clear();
        this.OBKAPKOJMKJ = null;
        return;
    }

    private void Inner_Destroy_Remain_MoveToPos()
    {
        this.BGKHDLOIEOJ = false;
        this.FNFFEJODFAA.Clear();
        this.FNFFEJODFAA = null;
        return;
    }

    private void Inner_Destroy_TargetAction_Waiting_CounterAttack()
    {
        this.InitCounterAttackInfo();
        this.NCHKHFJFABF.Clear();
        this.NCHKHFJFABF = null;
        return;
    }

    private void Inner_Destroy_TargetAction_ActiveSkillTarget_FinalHitSkill()
    {
        this.AKDHMIHJDJI.Clear();
        this.AKDHMIHJDJI = null;
        return;
    }

    private void Inner_Destroy_AttackerAction()
    {
        int length;
        StringBuilder this_00;

        this.FMDCMNLKNGL.Clear();
        this.FMDCMNLKNGL = null;
        this.DIJDNAHFGBP.Clear();
        this.DIJDNAHFGBP = null;
        this.GFMMGELBDBP.Clear();
        this.GFMMGELBDBP = null;
        this.MNDJGBPONAG.Clear();
        this.MNDJGBPONAG = null;
        this.MIMMJFJDLGJ.Clear();
        this.MIMMJFJDLGJ = null;
        this.DENCPFEPDIA.Clear();
        this_00 = this.EBMOJMIMMKE;
        this.DENCPFEPDIA = null;
        if ((this_00) != (null))
        {
            length = this_00.Length;
            this_00.Remove(0, length);
            this.EBMOJMIMMKE = null;
        }
        return;
    }

    private void Inner_Destroy_ApplyKeepHeal()
    {
        this.IEIKOMEPBEG.Clear();
        this.IEIKOMEPBEG = null;
        this.OJJJLMKCABA.Clear();
        this.OJJJLMKCABA = null;
        return;
    }

    private void Inner_Destroy_ApplyKeepDamage()
    {
        this.DNGIEMJLEHP.Clear();
        this.DNGIEMJLEHP = null;
        this.PJLJPKFJCCI.Clear();
        this.PJLJPKFJCCI = null;
        return;
    }

    private void Inner_Destroy_ActivePassive_TurnStart()
    {
        this.EMBOANCFHAL.Clear();
        this.EMBOANCFHAL = null;
        return;
    }

    private void Inner_Destroy_ActivePassive_RoundStart()
    {
        this.MIABLBBPFOC.Clear();
        this.MIABLBBPFOC = null;
        return;
    }

    private void Inner_Awake_ActivePassive_TurnEnd4()
    {
        this.JGGACKEACGB = new();
        return;
    }

    private void Inner_Awake_ActivePassive_TurnEnd2()
    {
        this.JCEGFDOBAAL = new();
        return;
    }

    private void Inner_Awake_ActivePassive_TurnEnd1()
    {
        this.FLCJADDDCIE = new();
        this.PELCFJHFEDC = 0;
        return;
    }

    private void Inner_Awake_Reduce_SkillCoolTime()
    {
        this.AJPOHJNGPPB = new();
        return;
    }

    private void Inner_Awake_Show_EndRound_Direction()
    {
        this.BDKLJGFFIGE = new();
        return;
    }

    private void Inner_Awake_ApplyPassive_PreMissionCheck_3()
    {
        List<int> this_00;

        this_00 = new();
        this.JDDEJMHAMBN = this_00;
        return;
    }

    private void Inner_Awake_ApplyPassive_PreMissionCheck_1()
    {
        List<int> this_00;

        this_00 = new();
        this.OOGLCKFLPAG = this_00;
        return;
    }

    private void Inner_Awake_Reduce_SpellKeepTurn()
    {
        this.JAJMEJJDNKL = new();
        this.NAJLILDIHHB = 0;
        return;
    }

    private void Inner_Awake_ApplyPassive_ReachDestination()
    {
        this.OBKAPKOJMKJ = new();
        return;
    }

    private void Inner_Awake_Remain_MoveToPos()
    {
        this.BGKHDLOIEOJ = false;
        this.FNFFEJODFAA = new();
        return;
    }

    private void InitCounterAttackInfo()
    {
        this.PJDAGPPLHJB = 0;
        this.APKKFJABHIL = 0;
        this.NCHKHFJFABF.Clear();
        return;
    }

    private void Inner_Awake_TargetAction_ActiveSkillTarget_FinalHitSkill()
    {
        this.AKDHMIHJDJI = new();
        return;
    }

    private void Inner_Awake_AttackerAction()
    {
        int length;
        List<int> pLVar1;
        StringBuilder this_00;

        pLVar1 = new();
        this.FMDCMNLKNGL = pLVar1;
        pLVar1 = new();
        this.DIJDNAHFGBP = pLVar1;
        this.GFKPHNPCPDG = false;
        pLVar1 = new();
        this.GFMMGELBDBP = pLVar1;
        pLVar1 = new();
        this.MNDJGBPONAG = pLVar1;
        pLVar1 = new();
        this.MIMMJFJDLGJ = pLVar1;
        pLVar1 = new();
        this_00 = this.EBMOJMIMMKE;
        this.DENCPFEPDIA = pLVar1;
        this.mCoopOverlapDamageValue = 0;
        this.mCoopOverlapShareDamageValue = 0;
        if ((this_00) != (null))
        {
            length = this_00.Length;
            this_00.Remove(0, length);
            this.EBMOJMIMMKE.AppendFormat("{0}_{1}", "camerashake", "1100");
            return;
        }
    }

    private void Inner_Awake_ApplyKeepHeal()
    {
        this.IEIKOMEPBEG = new();
        this.OJJJLMKCABA = new();
        return;
    }

    private void Inner_Awake_ApplyKeepDamage()
    {
        this.DNGIEMJLEHP = new();
        this.PJLJPKFJCCI = new();
        return;
    }

    private void Inner_Awake_ActivePassive_TurnStart()
    {
        this.EMBOANCFHAL = new();
        return;
    }

    private void Inner_Awake_ActivePassive_RoundStart()
    {
        List<int> this_00;

        this_00 = new();
        this.MIABLBBPFOC = this_00;
        return;
    }

    private void Inner_Awake_ActivePassive_TutorialPrequelBattle()
    {
        List<int> this_00;

        this.LLHFKBLOJPI = false;
        this_00 = new();
        this.CLNPDGIIHKA = this_00;
        return;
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

    public List<int> GetTutorialUserPartyDidActionPawnUIDList()
    {
        int iVar1;
        Stage this_00;
        List<int> this_01;

        if ((this.LLHFKBLOJPI) != (false))
        {
            this_00 = Stage.Instance;
            iVar1 = this_00.CurrentRoundIndex;
            if ((iVar1) == (0))
            {
                return this.CLNPDGIIHKA;
            }
        }
        this_01 = new();
        return this_01;
    }

    public bool IsExistBossInUserPartyForTutorial()
    {
        bool bVar1;
        int iVar2;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE KJOBEDEELDL;
        int iVar3;
        BattlePartyManager this_00;
        BattleParty this_01;
        BattlePawn pBVar4;
        List<BattlePawn> this_02;
        int IDMNGAEOCBB;
        int index;
        Vector2 VVar5;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetUserParty();
        iVar2 = this_01.GetMemberCount(false, false);
        if ((0) < (iVar2))
        {
            IDMNGAEOCBB = 0;
            do
            {
                pBVar4 = this_01.GetMemberByIndex(IDMNGAEOCBB, false, false);
                VVar5 = pBVar4.GetStandTile();
                KDKICOPMFKN = pBVar4.GetCurrentDirection();
                KJOBEDEELDL = pBVar4.GetPartyType();
                iVar3 = pBVar4.GetAttackRangeTableID();
                this_02 = BattleUtility.GetTargetListInRange(VVar5, KDKICOPMFKN, KJOBEDEELDL, iVar3, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                index = 0;
                while (true)
                {
                    iVar3 = this_02.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    pBVar4 = this_02[index];
                    bVar1 = pBVar4.GetIsBoss();
                    index = (index) + (1);
                    if (bVar1)
                    {
                        return true;
                    }
                }
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            } while ((IDMNGAEOCBB) < (iVar2));
        }
        return false;
    }

    public bool IsMinHPMemberInUserPartyForTutorial(int JGFEFMGJIAI)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        BattlePartyManager this_00;
        BattleParty this_01;
        BattlePawn this_02;
        BattlePawnStatus pBVar5;
        int IDMNGAEOCBB;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetUserParty();
        iVar2 = this_01.GetMemberCount(false, false);
        if ((0) < (iVar2))
        {
            IDMNGAEOCBB = 0;
            do
            {
                this_02 = this_01.GetMemberByIndex(IDMNGAEOCBB, false, false);
                pBVar5 = this_02.GetStatus();
                iVar3 = pBVar5.GetHPValue_Current();
                pBVar5 = this_02.GetStatus();
                iVar4 = pBVar5.GetHPValue_Origin();
                iVar1 = 0;
                if ((iVar4) != (0))
                {
                    iVar1 = (iVar3) / (iVar4);
                }
                if (((iVar1) * (100)) < (JGFEFMGJIAI))
                {
                    return true;
                }
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            } while ((IDMNGAEOCBB) < (iVar2));
        }
        return false;
    }

    public void RunDecideForTutorial()
    {
        bool bVar1;
        int iVar2;
        EBATTLE_RULE_STATE eVar2;
        BattlePartyManager this_00;
        EBATTLE_RULE_STATE BJEPGOLHPMH;

        if ((this.DOFFJJFNMBE) != (false))
        {
            this.DOFFJJFNMBE = false;
            if (((this.BKAFKPIDALF) == (false)) && ((this.IMAEGAIDDAA) == (false)))
            {
                bVar1 = this.IsAllMemberNotAction();
                if (!(bVar1))
                {
                    this_00 = BattlePartyManager.Instance;
                    iVar2 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
                    this_00.EnableController(iVar2);
                    return;
                }
                if ((this.LKMMLKABHEH) <= (0.0f))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd1;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                eVar2 = EBATTLE_RULE_STATE.ActivePassive_TurnEnd1;
            }
            else
            {
                if ((this.LKMMLKABHEH) <= (0.0f))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Check_EndRound;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                eVar2 = EBATTLE_RULE_STATE.Check_EndRound;
            }
            this.MHGKEHIOKCN = eVar2;
        }
        return;
    }

    public bool IsAllMemberNotAction()
    {
        bool bVar1;
        int iVar2;
        EPARTY_TYPE KEKGGPKAPND;
        BattlePartyManager this_00;
        BattleParty this_01;
        List<int> this_02;
        UI_Battle this_03;

        this_00 = BattlePartyManager.Instance;
        iVar2 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
        this_01 = this_00.GetPartyByUID(iVar2);
        this_02 = this_01.GetCanActionMemberList();
        iVar2 = this_02.Count;
        if ((iVar2) == (0))
        {
            bVar1 = this.IsShowTurnSkipMessage();
            if (bVar1)
            {
                this_03 = UI_Battle.Instance;
                KEKGGPKAPND = this_01.GetPartyType();
                this_03.ShowNotification_NonMove(KEKGGPKAPND);
            }
            bVar1 = true;
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public bool IsShowTurnSkipMessage()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        BattlePartyManager this_00;
        BattleParty this_01;
        List<int> this_02;
        BattlePawn this_03;
        int IDMNGAEOCBB;

        this_00 = BattlePartyManager.Instance;
        iVar2 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
        this_01 = this_00.GetPartyByUID(iVar2);
        iVar2 = this_01.GetMemberCount(false, false);
        iVar3 = this_01.GetMemberCount(false, false);
        if ((iVar3) < (1))
        {
            return false;
        }
        this_02 = this_01.GetDidActionPawnUIDList();
        iVar3 = this_02.Count;
        if ((iVar3) == (0))
        {
            iVar3 = this_01.GetActionPoint();
            iVar4 = this_01.GetActionPointDefault();
            if ((iVar3) == (iVar4))
            {
                return true;
            }
            if ((iVar2) < (1))
            {
                return true;
            }
        }
        else if (iVar2 < 1)
        {
            return true;
        }
        IDMNGAEOCBB = 0;
        while (true)
        {
            this_03 = this_01.GetMemberByIndex(IDMNGAEOCBB, false, false);
            bVar1 = this_03.IsAppliedSpell_NotAction();
            if (!(bVar1))
            {
                break;
            }
            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            if ((iVar2) <= (IDMNGAEOCBB))
            {
                return true;
            }
        }
        bVar1 = this_03.IsAppliedSpell_NotMove();
        if (bVar1)
        {
            bVar1 = this_03.IsAppliedSpell_NotSkill();
            if (bVar1)
            {
                return true;
            }
            return false;
        }
        return false;
    }

    public void SetWaitingDecideForTutorial()
    {
        if ((this.DOFFJJFNMBE) != (false))
        {
            return;
        }
        this.DOFFJJFNMBE = true;
        return;
    }

    public void SetTutorialPrequelBattleMode(bool KFANMCOGEGM)
    {
        this.LLHFKBLOJPI = KFANMCOGEGM;
        return;
    }

    public void NotifyActiveSkillAttackerEffectByDirection()
    {
        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.AttackerAction)
        {
            this.InnerCheckActionEnd_AttackerAction();
            return;
        }
        return;
    }

    public void NotifyPrepareRound(int NIAOLDPKEHA)
    {
        List<int> pLVar1;
        Vector2 VVar2;
        Vector2 local_38;

        Flag.IsBattleMoveEnd = false;
        this.NMIEKBKDHMP = true;
        if ((this.ECHLHPKPELI) != (null))
        {
            this.ECHLHPKPELI.NotifyPrepareRound(NIAOLDPKEHA);
        }
        this.PEJNOEKIKNE = 0;
        this.LHCDPIOFCHH = 0;
        this.BKMHMGGJMHI = 0;
        this.LCKBFMIHMMP.Clear();
        local_38 = new(-1, -1);
        pLVar1 = this.LIMCOEJMNKO;
        this.JBMHLKKICAG = local_38;
        pLVar1.Clear();
        this.GGEBJLBMPCG = -(1);
        if ((this.BHNMCGHAKCF) != (null))
        {
            this.BHNMCGHAKCF.Clear();
        }
        if ((this.EJAANKGCLHA) != (null))
        {
            this.EJAANKGCLHA.Clear();
        }
        this.PHIPMAIELLC = false;
        VVar2 = Vector2.zero;
        pLVar1 = this.JOLNDLDHEEJ;
        this.OHGNJPIAOCK.x = VVar2.x;
        this.OHGNJPIAOCK.y = VVar2.y;
        this.GCHBFFMDEMN = 0;
        this.GBCHOHKHIIF = false;
        this.FDMIJBFFOMO = 0;
        this.ILMFGJIKHDK = -(1);
        this.JDOAANAGMON = false;
        this.EAOKCDJLPOO = 0;
        if ((pLVar1) != (null))
        {
            pLVar1.Clear();
        }
        this.MKPDKJCAFDK = 0;
        if ((this.CLNPDGIIHKA) != (null))
        {
            this.CLNPDGIIHKA.Clear();
        }
        this.DOFFJJFNMBE = false;
        this.Inner_NotifyPrepareRound_ActivePassive_RoundStart();
        this.Inner_NotifyPrepareRound_ActivePassive_TurnStart();
        this.Inner_NotifyPrepareRound_ApplyKeepDamage();
        this.Inner_NotifyPrepareRound_ApplyKeepHeal();
        this.Inner_NotifyPrepareRound_AttackerAction();
        this.Inner_NotifyPrepareRound_TargetAction_ActiveSkillTarget_FinalHitSkill();
        this.Inner_NotifyPrepare_TargetAction_Waiting_CounterAttack();
        this.Inner_NotifyPrepareRound_Remain_MoveToPos();
        this.Inner_NotifyPrepareRound_ApplyPassive_ReachDestination();
        this.Inner_NotifyPrepareRound_Reduce_SpellKeepTurn();
        this.Inner_NotifyPrepareRound_ApplyPassive_PreMissionCheck_1();
        this.Inner_NotifyPrepareRound_ApplyPassive_PreMissionCheck_3();
        this.Inner_NotifyPrepareRound_Show_EndRound_Direction();
        this.ResetUsedActiveSkillInfo();
        this.Inner_NotifyPrepareRound_ActivePassive_TurnEnd1();
        this.Inner_NotifyPrepareRound_ActivePassive_TurnEnd2();
        this.Inner_NotifyPrepareRound_ActivePassive_TurnEnd4();
        this.ResetMutationAllPawnInCurrentRound();
        return;
    }

    public void CheckMoveEnd_Remain_MoveToPos()
    {
        int iVar1;
        int iVar2;
        BattlePartyManager this_00;

        if ((this.BGKHDLOIEOJ) != (false))
        {
            iVar1 = this.FNFFEJODFAA.Count;
            iVar2 = this.AKDHMIHJDJI.Count;
            if ((iVar2) <= (iVar1))
            {
                this_00 = BattlePartyManager.Instance;
                this_00.ResetTargetMark();
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.MissionCheck_2);
                    return;
                }
                this.MHGKEHIOKCN = EBATTLE_RULE_STATE.MissionCheck_2;
            }
        }
        return;
    }

    public GameDefine.EBATTLE_RESULT_TYPE GetBattleResultTypeEnum()
    {
        return this.GCHBFFMDEMN;
    }

    public int GetCoopOverlapDamage()
    {
        return this.mCoopOverlapDamageValue;
    }

    public int GetCoopOverlapShareDamage()
    {
        return this.mCoopOverlapShareDamageValue;
    }

    public void Inner_NotifyPrepare_TargetAction_Waiting_CounterAttack()
    {
        this.InitCounterAttackInfo();
        this.AKDHMIHJDJI.Clear();
        this.NCHKHFJFABF.Clear();
        return;
    }

    public void Inner_NotifyPrepareRound_ActivePassive_RoundStart()
    {
        this.MIABLBBPFOC.Clear();
        return;
    }

    public void Inner_NotifyPrepareRound_ActivePassive_TurnEnd1()
    {
        this.FLCJADDDCIE.Clear();
        this.PELCFJHFEDC = 0;
        return;
    }

    public void Inner_NotifyPrepareRound_ActivePassive_TurnEnd2()
    {
        this.JCEGFDOBAAL.Clear();
        return;
    }

    public void Inner_NotifyPrepareRound_ActivePassive_TurnEnd4()
    {
        this.JGGACKEACGB.Clear();
        return;
    }

    public void Inner_NotifyPrepareRound_ActivePassive_TurnStart()
    {
        this.EMBOANCFHAL.Clear();
        return;
    }

    public void Inner_NotifyPrepareRound_ApplyKeepDamage()
    {
        this.DNGIEMJLEHP.Clear();
        this.PJLJPKFJCCI.Clear();
        return;
    }

    public void Inner_NotifyPrepareRound_ApplyKeepHeal()
    {
        this.IEIKOMEPBEG.Clear();
        this.OJJJLMKCABA.Clear();
        return;
    }

    public void Inner_NotifyPrepareRound_ApplyPassive_PreMissionCheck_1()
    {
        this.OOGLCKFLPAG.Clear();
        return;
    }

    public void Inner_NotifyPrepareRound_ApplyPassive_PreMissionCheck_3()
    {
        this.JDDEJMHAMBN.Clear();
        return;
    }

    public void Inner_NotifyPrepareRound_ApplyPassive_ReachDestination()
    {
        this.OBKAPKOJMKJ.Clear();
        return;
    }

    public void Inner_NotifyPrepareRound_AttackerAction()
    {
        this.FMDCMNLKNGL.Clear();
        this.DIJDNAHFGBP.Clear();
        this.GFKPHNPCPDG = false;
        this.GFMMGELBDBP.Clear();
        this.MNDJGBPONAG.Clear();
        this.MIMMJFJDLGJ.Clear();
        this.DENCPFEPDIA.Clear();
        this.mLastCoopAttackerUID = 0;
        this.mCoopOverlapDamageValue = 0;
        this.mCoopOverlapShareDamageValue = 0;
        return;
    }

    public void Inner_NotifyPrepareRound_Reduce_SpellKeepTurn()
    {
        this.JAJMEJJDNKL.Clear();
        this.NAJLILDIHHB = 0;
        return;
    }

    public void Inner_NotifyPrepareRound_Remain_MoveToPos()
    {
        this.BGKHDLOIEOJ = false;
        this.FNFFEJODFAA.Clear();
        return;
    }

    public void Inner_NotifyPrepareRound_Show_EndRound_Direction()
    {
        this.BDKLJGFFIGE.Clear();
        return;
    }

    public void Inner_NotifyPrepareRound_TargetAction_ActiveSkillTarget_FinalHitSkill()
    {
        this.AKDHMIHJDJI.Clear();
        return;
    }

    public void InnerCheckActionEnd_AttackerAction()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        EPARTY_TYPE GVar4;
        int ABFKJFDHEAK;
        BattlePartyManager pBVar5;
        BattlePawn this_00;
        List<int> this_01;
        BattlePawn this_02;
        UI_Battle this_03;
        BattleParty this_04;
        int iVar6;
        int index;
        List<int> this_05;

        this.JDOAANAGMON = false;
        pBVar5 = BattlePartyManager.Instance;
        this_00 = pBVar5.GetPawnByUID(this.LHCDPIOFCHH, false);
        iVar2 = this_00.GetAllAttackRangeEffectCountByDistance();
        this_01 = this_00.GetDamagedTargetUID_EachTurn();
        index = 0;
        iVar6 = 0;
        while (true)
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (index))
            {
                break;
            }
            this_05 = this.FMDCMNLKNGL;
            iVar3 = this_01[index];
            bVar1 = this_05.Contains(iVar3);
            if (!(bVar1))
            {
                pBVar5 = BattlePartyManager.Instance;
                iVar3 = this_01[index];
                this_02 = pBVar5.GetPawnByUID(iVar3, false);
                bVar1 = this_02.IsDead();
                iVar6 = (iVar6) + (bVar1 ? 0 : 1);
            }
            index = (index) + (1);
        }
        if ((((iVar6) < (1)) && ((iVar2) < (1))) && ((this.GFKPHNPCPDG) != (false)))
        {
            iVar2 = this.GFMMGELBDBP.Count;
            if ((iVar2) < (1))
            {
                iVar2 = this.MNDJGBPONAG.Count;
                if ((iVar2) < (1))
                {
                    iVar2 = this.MIMMJFJDLGJ.Count;
                    if ((iVar2) < (1))
                    {
                        this_03 = UI_Battle.Instance;
                        this_03.OffTargetMark();
                        GVar4 = this_00.GetPartyType();
                        if (GVar4 == (GameDefine.EPARTY_TYPE.USER))
                        {
                            iVar2 = this_00.GetTotalDamage_CurrentTurn();
                            Quest.Manager.Counting(Quest.Enum.HighCond._144, iVar2);
                            pBVar5 = BattlePartyManager.Instance;
                            this_04 = pBVar5.GetUserParty();
                            ABFKJFDHEAK = this_00.GetTotalDamage_CurrentTurn();
                            this_04.AddTotalDamage_Stage(ABFKJFDHEAK);
                        }
                        ResetMutationAllPawnInCurrentRound();
                        if ((this.LKMMLKABHEH) <= (0.0f))
                        {
                            this.SetState(BattleRule.EBATTLE_RULE_STATE.TargetAction_ActiveSkillTarget_FinalHitSkill);
                            return;
                        }
                        this.MHGKEHIOKCN = EBATTLE_RULE_STATE.TargetAction_ActiveSkillTarget_FinalHitSkill;
                    }
                }
            }
        }
        return;
    }

    public bool IsDoingPassiveSkill_UseActiveSkill()
    {
        int iVar1;

        iVar1 = this.JOLNDLDHEEJ.Count;
        return (0) < (iVar1);
    }

    public bool IsLastCoopAttacker(int LAGADCPBHJG)
    {
        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.AttackerAction)
        {
            return (this.mLastCoopAttackerUID) == (LAGADCPBHJG);
        }
        return false;
    }

    public bool IsStartTurn_Enemy()
    {
        bool bVar1;
        bVar1 = this.ECHLHPKPELI.IsStartTurn_Enemy();
        return bVar1;
    }

    public void NotifyActionEnd_ReduceSpellKeepTurn(BattlePawn AJJEPFPPHON)
    {
        bool bVar1;
        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Reduce_SpellKeepTurn)
        {
            bVar1 = this.JAJMEJJDNKL.Contains(AJJEPFPPHON);
            if (bVar1)
            {
                this.JAJMEJJDNKL.Remove(AJJEPFPPHON);
                return;
            }
        }
        return;
    }

    public void NotifyActiveSkillAttackerActionEnd(int LAGADCPBHJG)
    {
        int iVar1;
        BattlePartyManager this_00;
        BattlePawn this_01;
        BattlePawnStatus this_02;

        if (((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.AttackerAction) && ((this.LHCDPIOFCHH) == (LAGADCPBHJG)))
        {
            this.GFKPHNPCPDG = true;
            this.InnerCheckActionEnd_AttackerAction();
            this_00 = BattlePartyManager.Instance;
            this_01 = this_00.GetPawnByUID(LAGADCPBHJG, false);
            this_02 = this_01.GetStatus();
            iVar1 = this_02.GetHPValue_Current();
            if ((iVar1) < (1))
            {
                this_01.GotoState_Die();
                return;
            }
        }
        return;
    }

    public void NotifyAppearEnd_Enemy()
    {
        int iVar1;
        GameInfo this_00;
        UI_Battle this_01;
        UI_Battle_RoundAni.eSTATE DJGCFHHJPLL;
        StageStr GStack_128;

        iVar1 = (this.BFEKCMFAOAF) + (1);
        this.BFEKCMFAOAF = iVar1;
        if ((iVar1) == (this.MJDLMPNKJND))
        {
            this.DBDKMMGIBPH = false;
            this_00 = GameInfo.Instance;
            GStack_128 = this_00.CurrentStage;
            if ((GStack_128.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
            {
                this_01 = UI_Battle.Instance;
                DJGCFHHJPLL = UI_Battle_RoundAni.eSTATE.WAVE;
                this_01.ShowStart(DJGCFHHJPLL, () =>
                {
                    bool bVar1;
                    Stage this_00;
                    ScreenDirectionManager this_01;

                    this.DBDKMMGIBPH = true;
                    this_00 = Stage.Instance;
                    bVar1 = this_00.IsBossAppearDirection();
                    if (!(bVar1))
                    {
                        return;
                    }
                    this_01 = ScreenDirectionManager.Instance;
                    this_01.EndScreenDirection(GameDefine.ESCREEN_DIRECTION_TYPE.DIMMED);
                    this.CheckAppearEnd_EnemyBossAll();
                    return;
                });
            }
            else
            {
                this_01 = UI_Battle.Instance;
                DJGCFHHJPLL = UI_Battle_RoundAni.eSTATE.STAGE;
                this_01.ShowStart(DJGCFHHJPLL, () =>
                {
                    bool bVar1;
                    Stage this_00;
                    ScreenDirectionManager this_01;

                    this.DBDKMMGIBPH = true;
                    this_00 = Stage.Instance;
                    bVar1 = this_00.IsBossAppearDirection();
                    if (!(bVar1))
                    {
                        return;
                    }
                    this_01 = ScreenDirectionManager.Instance;
                    this_01.EndScreenDirection(GameDefine.ESCREEN_DIRECTION_TYPE.DIMMED);
                    this.CheckAppearEnd_EnemyBossAll();
                    return;
                });
            }
        }
        return;
    }

    public void NotifyAppearEnd_EnemyBoss()
    {
        this.KABENNIEHOG = true;
        this.CheckAppearEnd_EnemyBossAll();
        return;
    }

    public void NotifyAppearEnd_User()
    {
        int iVar1;
        int iVar2;
        BattlePartyManager this_00;
        BattleParty this_01;

        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.AppearUser)
        {
            iVar1 = (this.OBGJNEOBFIA) + (1);
            this.OBGJNEOBFIA = iVar1;
            this_00 = BattlePartyManager.Instance;
            this_01 = this_00.GetUserParty();
            iVar2 = this_01.GetMemberCount(false, true);
            if ((iVar2) <= (iVar1))
            {
                if ((this.LKMMLKABHEH) <= (0.0f))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.ShowUI);
                    return;
                }
                this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.ShowUI;
            }
        }
        return;
    }

    public void NotifyEnd_ContinuePrepareWaitingCoolSkillAnimation(int LAGADCPBHJG)
    {
        if (((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Continue_Prepare_WaitingCollSkill) && ((this.LHCDPIOFCHH) == (LAGADCPBHJG)))
        {
            this.GotoNextState_Continue_Prepare_WaitingCoolSkill();
            return;
        }
        return;
    }

    public void NotifyEnd_MoveToTile(int LAGADCPBHJG)
    {
        object[] args;
        string message;
        int iStack_38;
        int iStack_34;

        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.MoveToTile)
        {
            if ((this.LHCDPIOFCHH) == (LAGADCPBHJG))
            {
                Flag.IsBattleMoveEnd = true;
                if ((this.LKMMLKABHEH) <= (0.0f))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.ApplyPassive_ReachDestination);
                    return;
                }
                this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.ApplyPassive_ReachDestination;
            }
            else
            {
                args = new object[4];
                args[0] = "NotifyEnd_MoveToTile error ! : ";
                iStack_34 = this.LHCDPIOFCHH;
                args[1] = iStack_34;
                args[2] = ", ";
                iStack_38 = LAGADCPBHJG;
                args[3] = iStack_38;
                message = string.Concat(args);
                LogClass.DebugLogWarning(message, null);
            }
        }
        return;
    }

    public void NotifyEnd_PrepareWaitingCoolSkillAnimation(int LAGADCPBHJG)
    {
        if (((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Check_PrepareWaitingCoolSkill) && ((this.LHCDPIOFCHH) == (LAGADCPBHJG)))
        {
            if ((this.LKMMLKABHEH) <= (0.0f))
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.Check_RemainAP);
                return;
            }
            this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.Check_RemainAP;
        }
        return;
    }

    public void NotifyEndDirection_RoundEnd(int LAGADCPBHJG)
    {
        bool bVar1;
        int iVar2;

        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Show_EndRound_Direction)
        {
            bVar1 = this.BDKLJGFFIGE.Contains(LAGADCPBHJG);
            if (bVar1)
            {
                this.BDKLJGFFIGE.Remove(LAGADCPBHJG);
                iVar2 = this.BDKLJGFFIGE.Count;
                if ((iVar2) < (1))
                {
                    if ((this.LKMMLKABHEH) <= (0.0))
                    {
                        this.SetState(BattleRule.EBATTLE_RULE_STATE.Check_Continue);
                        return;
                    }
                    this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.Check_Continue;
                }
            }
        }
        return;
    }

    public void NotifyMoveEnd_CounterAttaker(int LAGADCPBHJG)
    {
        bool bVar1;

        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Remain_MoveToPos)
        {
            bVar1 = this.FNFFEJODFAA.Contains(LAGADCPBHJG);
            if (!(bVar1))
            {
                this.FNFFEJODFAA.Add(LAGADCPBHJG);
                this.CheckMoveEnd_Remain_MoveToPos();
                return;
            }
        }
        return;
    }

    public void NotifyMoveEnd_SourcePawn(int LAGADCPBHJG)
    {
        if (((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Remain_MoveToPos) && ((this.LHCDPIOFCHH) == (LAGADCPBHJG)))
        {
            this.BGKHDLOIEOJ = true;
            this.CheckMoveEnd_Remain_MoveToPos();
            return;
        }
        return;
    }

    public void NotifyReduceSpellKeepTurnAdjustAni(bool KOCHDOHCGLO)
    {
        this.PPKDFNHHANK = KOCHDOHCGLO;
        return;
    }

    public void NotifySummonGimmickTowerEnd(int DHKPGIGNAHD)
    {
        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.AttackerAction)
        {
            this.GFMMGELBDBP.Remove(DHKPGIGNAHD);
            this.InnerCheckActionEnd_AttackerAction();
            return;
        }
        return;
    }

    public void NotifyWaitingActiveSkillActionEnd()
    {
        bool bVar1;

        bVar1 = this.BHNMCGHAKCF.ContainsKey(this.LHCDPIOFCHH);
        if (bVar1)
        {
            this.BHNMCGHAKCF.Remove(this.LHCDPIOFCHH);
            this.LCKBFMIHMMP.Remove(this.LHCDPIOFCHH);
        }
        bVar1 = this.EJAANKGCLHA.ContainsKey(this.LHCDPIOFCHH);
        if (bVar1)
        {
            this.EJAANKGCLHA.Remove(this.LHCDPIOFCHH);
            return;
        }
        return;
    }

    public void RemoveCounterAttackPawn(BattlePawn AJJEPFPPHON)
    {
        bool bVar1;
        bVar1 = this.AKDHMIHJDJI.Contains(AJJEPFPPHON);
        if (!(bVar1))
        {
            return;
        }
        this.AKDHMIHJDJI.Remove(AJJEPFPPHON);
        return;
    }

    public void ResetMutationAllPawnInCurrentRound()
    {
        int iVar1;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        BattlePawn this_02;
        int index;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetCurrentRoundAllPawnList(false);
        index = 0;
        while (true)
        {
            iVar1 = this_01.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            this_02 = this_01[index];
            if ((this_02) == (null))
            {
                break;
            }
            this_02.ResetMutation();
            index = (index) + (1);
        }
    }

    public void ResetUsedActiveSkillInfo()
    {
        int iVar1;
        Dictionary<int, List<int>>.KeyCollection pDVar2;
        int[] array;
        List<int> this_00;
        int uVar4;

        pDVar2 = this.AJPOHJNGPPB.Keys;
        iVar1 = pDVar2.Count;
        array = new int[iVar1];
        pDVar2 = this.AJPOHJNGPPB.Keys;
        pDVar2.CopyTo(array, 0);
        uVar4 = 0;
        while (true)
        {
            if ((array.Length) <= (uVar4))
            {
                return;
            }
            if ((this.AJPOHJNGPPB) == (null))
            {
                break;
            }
            this_00 = this.AJPOHJNGPPB[array[uVar4]];
            this_00.Clear();
            uVar4 = (uVar4) + (1);
        }
    }

    public void CheckAppearEnd_EnemyBossAll()
    {
        Stage this_00;
        BattleCamera this_01;
        BattlePartyManager this_02;
        UIManager this_03;

        this_00 = Stage.Instance;
        this_00.PlayDafaultMapAnimation();
        if ((((this.KABENNIEHOG) == (false)) || ((this.DBDKMMGIBPH) == (false))) || ((this.ANIGHMANPJN) != (false)))
        {
            return;
        }
        if ((0.0) < (this.LKMMLKABHEH))
        {
            this.MHGKEHIOKCN = EBATTLE_RULE_STATE.AppearEnemy;
        }
        else
        {
            this.SetState(BattleRule.EBATTLE_RULE_STATE.AppearEnemy);
        }
        this_01 = BattleCamera.Instance;
        this_01.BlendingGuildBossCameraFov();
        this_02 = BattlePartyManager.Instance;
        this_02.ResetSpecialCameraParent();
        this_03 = UIManager.Instance;
        this_03.DeleteSubUI(UIManager.eSUB_UI.UI_Battle_Boss_Direction_Skip);
        return;
    }

    public void GotoNextState_Continue_Prepare_WaitingCoolSkill()
    {
        if (((0) < (this.FDMIJBFFOMO)) && ((-(1)) < (this.ILMFGJIKHDK)))
        {
            this.GotoFromSkillReActToNext();
            return;
        }
        if ((this.LKMMLKABHEH) <= (0.0f))
        {
            this.SetState(BattleRule.EBATTLE_RULE_STATE.ApplyPassive_ReachDestination);
            return;
        }
        this.MHGKEHIOKCN = EBATTLE_RULE_STATE.ApplyPassive_ReachDestination;
        return;
    }

    public void AddChargingCanceledPawn(int BPEEGAMCDDK)
    {
        this.OACPDGLECJL.Add(BPEEGAMCDDK);
        return;
    }

    public int GetSourcePawnUID()
    {
        return this.LHCDPIOFCHH;
    }

    public void GotoFromSkillReActToNext()
    {
        EBATTLE_RULE_STATE iVar1;

        if ((this.IEDLEDCBPCA) == EBATTLE_RULE_STATE.ActivePassive_TurnEnd1)
        {
            if ((this.LKMMLKABHEH) <= (0.0))
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd1);
                return;
            }
            iVar1 = EBATTLE_RULE_STATE.ActivePassive_TurnEnd1;
        }
        else
        {
            if ((this.IEDLEDCBPCA) != EBATTLE_RULE_STATE.Check_SkillReAct)
            {
                return;
            }
            if ((this.LKMMLKABHEH) <= (0.0))
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.ApplyPassive_ReachDestination);
                return;
            }
            iVar1 = BattleRule.EBATTLE_RULE_STATE.ApplyPassive_ReachDestination;
        }
        this.MHGKEHIOKCN = iVar1;
        return;
    }

    public void NotifyActiveSkillDamageTargetActionEnd(int LAGADCPBHJG)
    {
        bool bVar1;

        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.AttackerAction)
        {
            bVar1 = this.FMDCMNLKNGL.Contains(LAGADCPBHJG);
            if (!(bVar1))
            {
                bVar1 = this.DIJDNAHFGBP.Contains(LAGADCPBHJG);
                if (!(bVar1))
                {
                    this.FMDCMNLKNGL.Add(LAGADCPBHJG);
                    this.DIJDNAHFGBP.Add(LAGADCPBHJG);
                }
                this.InnerCheckActionEnd_AttackerAction();
                return;
            }
        }
        return;
    }

    public void NotifyCounterAttackerActionEnd(int LAGADCPBHJG)
    {
        bool bVar1;

        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.TargetAction_Waiting_CounterAttack)
        {
            bVar1 = this.NCHKHFJFABF.Contains(LAGADCPBHJG);
            if (!(bVar1))
            {
                this.NCHKHFJFABF.Add(LAGADCPBHJG);
                this.StartCounterAttack();
                return;
            }
        }
        return;
    }

    public void NotifyCounterAttackTargetActionEnd(int LAGADCPBHJG)
    {
        if (((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.TargetAction_Waiting_CounterAttack) && ((this.LHCDPIOFCHH) == (LAGADCPBHJG)))
        {
            this.APKKFJABHIL = (this.APKKFJABHIL) + (1);
            this.StartCounterAttack();
            return;
        }
        return;
    }

    public void NotifyKeepDamageEnd(int LAGADCPBHJG)
    {
        int iVar1;
        int iVar2;

        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.ApplyKeepDamage)
        {
            this.PJLJPKFJCCI.Add(LAGADCPBHJG);
            iVar1 = this.PJLJPKFJCCI.Count;
            iVar2 = this.DNGIEMJLEHP.Count;
            if ((iVar2) <= (iVar1))
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.ActivePassive_PreMissionCheck_1);
                    return;
                }
                this.MHGKEHIOKCN = EBATTLE_RULE_STATE.ActivePassive_PreMissionCheck_1;
            }
        }
        return;
    }

    public void NotifyUsedActiveSkill(int LAGADCPBHJG, int CGJMPPHBDIJ)
    {
        bool bVar1;
        List<int> pLVar2;

        bVar1 = this.AJPOHJNGPPB.ContainsKey(LAGADCPBHJG);
        if (!(bVar1))
        {
            pLVar2 = new();
            pLVar2.Add(CGJMPPHBDIJ);
            this.AJPOHJNGPPB.Add(LAGADCPBHJG, pLVar2);
            return;
        }
        pLVar2 = this.AJPOHJNGPPB[LAGADCPBHJG];
        bVar1 = pLVar2.Contains(CGJMPPHBDIJ);
        if (bVar1)
        {
            return;
        }
        pLVar2.Add(CGJMPPHBDIJ);
        this.AJPOHJNGPPB[LAGADCPBHJG] = pLVar2;
        return;
    }

    public void SetStateWaitTime(float JNILDNGEGBM)
    {
        if ((this.LKMMLKABHEH) <= (JNILDNGEGBM))
        {
            this.LKMMLKABHEH = JNILDNGEGBM;
        }
        return;
    }

    public void NotifyCancelWaitingCoolSkill(int LAGADCPBHJG)
    {
        bool bVar1;
        BattlePartyManager this_00;
        BattlePawn AJJEPFPPHON;

        bVar1 = this.BHNMCGHAKCF.ContainsKey(LAGADCPBHJG);
        if (bVar1)
        {
            this.BHNMCGHAKCF.Remove(LAGADCPBHJG);
            this.LCKBFMIHMMP.Remove(LAGADCPBHJG);
        }
        bVar1 = this.EJAANKGCLHA.ContainsKey(LAGADCPBHJG);
        if (bVar1)
        {
            this.EJAANKGCLHA.Remove(LAGADCPBHJG);
        }
        if ((this.AGIGKBCNFEH) != EBATTLE_RULE_STATE.Reduce_SpellKeepTurn)
        {
            if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.AttackerAction)
            {
                this.NotifyActiveSkillDamageTargetActionEnd(LAGADCPBHJG);
                return;
            }
            return;
        }
        this_00 = BattlePartyManager.Instance;
        AJJEPFPPHON = this_00.GetPawnByUID(LAGADCPBHJG, false);
        this.NotifyActionEnd_ReduceSpellKeepTurn(AJJEPFPPHON);
        return;
    }

    public void StartCounterAttack()
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        BattlePartyManager this_00;
        BattlePawn pBVar4;
        BattlePawnStatus this_01;

        this_00 = BattlePartyManager.Instance;
        pBVar4 = this_00.GetPawnByUID(this.LHCDPIOFCHH, true);
        this_01 = pBVar4.GetStatus();
        iVar3 = this_01.GetHPValue_Current();
        if ((iVar3) < (1))
        {
            if ((this.LKMMLKABHEH) <= (0.0))
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.TargetAction_CounterAttackTarget_FinalHitSkill);
                return;
            }
            this.MHGKEHIOKCN = EBATTLE_RULE_STATE.TargetAction_CounterAttackTarget_FinalHitSkill;
        }
        else
        {
            bVar2 = this.CheckCounterAttackActionEnd();
            if (!(bVar2))
            {
                iVar1 = this.PJDAGPPLHJB;
                if ((iVar1) <= (this.APKKFJABHIL))
                {
                    iVar3 = this.NCHKHFJFABF.Count;
                    if ((iVar1) <= (iVar3))
                    {
                        pBVar4 = this.AKDHMIHJDJI[this.PJDAGPPLHJB];
                        this.PJDAGPPLHJB = (this.PJDAGPPLHJB) + (1);
                        if ((pBVar4) != (null))
                        {
                            pBVar4.GotoState_StartCounterAttack(this.LHCDPIOFCHH);
                            pBVar4.Reset_EachHit();
                            return;
                        }
                    }
                }
            }
        }
        return;
    }

    public bool CheckCounterAttackActionEnd()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        BattlePartyManager this_00;
        BattlePawn this_01;
        int iVar4;

        iVar4 = this.APKKFJABHIL;
        iVar2 = this.AKDHMIHJDJI.Count;
        if ((iVar2) <= (iVar4))
        {
            iVar2 = this.NCHKHFJFABF.Count;
            iVar3 = this.AKDHMIHJDJI.Count;
            if ((iVar3) <= (iVar2))
            {
                iVar4 = 0;
                while (true)
                {
                    iVar2 = this.NCHKHFJFABF.Count;
                    if ((iVar2) <= (iVar4))
                    {
                        break;
                    }
                    this_00 = BattlePartyManager.Instance;
                    iVar2 = this.NCHKHFJFABF[iVar4];
                    this_01 = this_00.GetPawnByUID(iVar2, false);
                    bVar1 = this_01 != null;
                    if (bVar1)
                    {
                        bVar1 = this_01.IsDead();
                        if (bVar1)
                        {
                            this_01.GotoState_Die();
                        }
                    }
                    iVar4 = (iVar4) + (1);
                }
                if ((0.0) < (this.LKMMLKABHEH))
                {
                    this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.TargetAction_CounterAttackTarget_FinalHitSkill;
                }
                else
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.TargetAction_CounterAttackTarget_FinalHitSkill);
                }
                return true;
            }
        }
        return false;
    }

    public void SetTargetList_ThisTurn(List<int> BONIGDDLPGB)
    {
        this.LIMCOEJMNKO = BONIGDDLPGB;
        return;
    }

    public void CheckPromoteGuide_UseSkill(ESPELL_TYPE BCOMEAPPIDP, BattlePawn FMDACMJKPGK, List<int> HFNHLGMIEHP)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        GameDefine.EFRIEND_FOE_TYPE GVar6;
        GameInfo this_00;
        Stage this_01;
        TableManager pTVar7;
        BattlePartyManager pBVar8;
        BattlePawn pBVar9;
        int iVar10;
        StageStr GStack_158;

        GVar2 = FMDACMJKPGK.GetPartyType();
        if (GVar2 == (GameDefine.EPARTY_TYPE.USER))
        {
            this_00 = GameInfo.Instance;
            GStack_158 = this_00.CurrentStage;
            this_01 = Stage.Instance;
            iVar3 = this_01.CurrentRoundIndex;
            iVar3 = GStack_158.mRoundTableIDList[iVar3];
            pTVar7 = TableManager.Instance;
            bVar1 = pTVar7.GetTrainingMissionIsComplete(Quest.Enum.HighCond._200);

            var iVar3_sub = iVar3 - 4012;

            // the Contains here is not from source, but it's the cleanest way (I think) to express:
            // ((((1L) << (((iVar3) - (0xfacU)) & (0x3f))) & (0x20080200401U)) != (0)))
            // eventually most of these 1L left-shifts should follow this pattern.
            if ((!bVar1) &&
                new[] { 0, 10, 21, 31, 41 }.Contains(iVar3_sub) && 
                (((BCOMEAPPIDP)) == ESPELL_TYPE.DEFENSE_DOWN) && 
                ((HFNHLGMIEHP) != (null)) && 
                0 < HFNHLGMIEHP.Count)
            {
                iVar5 = HFNHLGMIEHP.Count;
                iVar10 = 0;
                do
                {
                    pBVar8 = BattlePartyManager.Instance;
                    iVar4 = HFNHLGMIEHP[iVar10];
                    pBVar9 = pBVar8.GetPawnByUID(iVar4, true);
                    iVar4 = pBVar9.GetCharacterTableID();

                    var iVar4_sub = iVar4 - 400030;

                    if (new[] { 0, 10, 20, 30 }.Contains(iVar4_sub) || 
                        ((iVar4) == 400170) || ((iVar4) == 400160))
                    {
                        bVar1 = this.AJAMBLKHKND.Contains(0);
                        if (!(bVar1))
                        {
                            this.AJAMBLKHKND.Add(0);
                        }
                    }
                    iVar10 = (iVar10) + (1);
                } while ((iVar5) != (iVar10));
            }
            pTVar7 = TableManager.Instance;
            bVar1 = pTVar7.GetTrainingMissionIsComplete(Quest.Enum.HighCond._201);

            iVar3_sub = iVar3 - 5012;
            var iVar3_sub2 = iVar3 - 5083;
            if ((!(bVar1)) &&
                ((new[] { 0, 10, 20, 30, 40, 51, 61 }.Contains(iVar3_sub)) 
                || (new[] { 0, 10, 20 }.Contains(iVar3_sub2))) 
                && (BCOMEAPPIDP == ESPELL_TYPE.IGNORE_PIERCING) 
                && (HFNHLGMIEHP != null) 
                && (0 < HFNHLGMIEHP.Count))
            {
                iVar5 = HFNHLGMIEHP.Count;
                iVar10 = 0;
                do
                {
                    pBVar8 = BattlePartyManager.Instance;
                    iVar4 = HFNHLGMIEHP[iVar10];
                    pBVar9 = pBVar8.GetPawnByUID(iVar4, true);
                    GVar2 = pBVar9.GetPartyType();
                    GVar6 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, GVar2);
                    if (GVar6 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                    {
                        bVar1 = this.AJAMBLKHKND.Contains(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_2);
                        if (!(bVar1))
                        {
                            this.AJAMBLKHKND.Add(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_2);
                        }
                    }
                    iVar10 = (iVar10) + (1);
                } while ((iVar5) != (iVar10));
            }
            pTVar7 = TableManager.Instance;
            bVar1 = pTVar7.GetTrainingMissionIsComplete(Quest.Enum.HighCond._203);

            iVar3_sub = iVar3 - 5212;
            iVar3_sub2 = iVar3 - 5283;
            if (((!(bVar1)) 
                && (new[] { 0, 10, 20, 30, 40, 51, 61 }.Contains(iVar3_sub) 
                || new[] { 0, 10, 20 }.Contains(iVar3_sub2))) 
                && (BCOMEAPPIDP == ESPELL_TYPE.REMOVE_DEBUFF) 
                && ((HFNHLGMIEHP) != (null))
                && (0 < HFNHLGMIEHP.Count))
            {
                iVar5 = HFNHLGMIEHP.Count;
                iVar10 = 0;
                do
                {
                    pBVar8 = BattlePartyManager.Instance;
                    iVar5 = HFNHLGMIEHP[iVar10];
                    pBVar9 = pBVar8.GetPawnByUID(iVar5, true);
                    GVar2 = pBVar9.GetPartyType();
                    GVar6 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, GVar2);
                    if (GVar6 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                    {
                        bVar1 = this.AJAMBLKHKND.Contains(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_4);
                        if (!(bVar1))
                        {
                            this.AJAMBLKHKND.Add(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_4);
                        }
                    }
                    iVar10 = (iVar10) + (1);
                } while ((iVar3) != (iVar10));
            }
        }
        return;
    }

    public void AddCounterAttackPawn(BattlePawn AJJEPFPPHON)
    {
        bool bVar1;
        bVar1 = this.AKDHMIHJDJI.Contains(AJJEPFPPHON);
        if (bVar1)
        {
            return;
        }
        this.AKDHMIHJDJI.Add(AJJEPFPPHON);
        return;
    }

    public bool IsBeCounterAttackTarget(BattlePawn AJJEPFPPHON)
    {
        bool bVar1;
        bVar1 = this.AKDHMIHJDJI.Contains(AJJEPFPPHON);
        return !bVar1;
    }

    public bool IsChargingCanceledPawn(int BPEEGAMCDDK)
    {
        bool bVar1;
        bVar1 = this.OACPDGLECJL.Contains(BPEEGAMCDDK);
        return bVar1;
    }

    public void NotifyKeepHealEnd(int LAGADCPBHJG)
    {
        int iVar1;
        int iVar2;

        this.OJJJLMKCABA.Add(LAGADCPBHJG);
        iVar1 = this.OJJJLMKCABA.Count;
        iVar2 = this.IEIKOMEPBEG.Count;
        if ((iVar2) <= (iVar1))
        {
            if ((this.LKMMLKABHEH) <= (0.0))
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnStart);
                return;
            }
            this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnStart;
        }
        return;
    }

    public void AddActiveSkillNotDamageTarget(int LAGADCPBHJG, ESPELL_TYPE CHIBKDCMKAF)
    {
        bool bVar1;
        int iVar2;
        BattleCamera this_00;
        string MOIMOPLJOOJ;
        StringBuilder pSVar3;
        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.AttackerAction)
        {
            bVar1 = this.MNDJGBPONAG.Contains(LAGADCPBHJG);
            if (!(bVar1))
            {
                iVar2 = this.MNDJGBPONAG.Count;
                if ((CHIBKDCMKAF == ESPELL_TYPE.RELOCATE) && ((iVar2) < (1)))
                {
                    this_00 = BattleCamera.Instance;
                    pSVar3 = this.EBMOJMIMMKE;
                    MOIMOPLJOOJ = pSVar3.ToString();
                    this_00.PlayAnimation(MOIMOPLJOOJ);
                }
                this.MNDJGBPONAG.Add(LAGADCPBHJG);
                return;
            }
        }
        return;
    }

    public void AddCoopDamage(int HMFCFKMEJKO)
    {
        this.mCoopOverlapDamageValue = (this.mCoopOverlapDamageValue) + (HMFCFKMEJKO);
        return;
    }

    public void AddCoopShareDamage(int HMFCFKMEJKO)
    {
        this.mCoopOverlapShareDamageValue = (this.mCoopOverlapShareDamageValue) + (HMFCFKMEJKO);
        return;
    }

    public void AddSummonGimmickTower(int DHKPGIGNAHD)
    {
        bool bVar1;
        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.AttackerAction)
        {
            bVar1 = this.GFMMGELBDBP.Contains(DHKPGIGNAHD);
            if (!(bVar1))
            {
                this.GFMMGELBDBP.Add(DHKPGIGNAHD);
                return;
            }
        }
        return;
    }

    public void AddTurnParty(int AGPPIFAPBJM)
    {
        bool bVar1;
        BattlePartyManager this_00;
        BattleParty this_01;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPartyByUID(AGPPIFAPBJM);
        bVar1 = this_01.IsNotTurnParty();
        if (bVar1)
        {
            return;
        }
        this.ECHLHPKPELI.AddTurnParty(AGPPIFAPBJM);
        return;
    }

    public int GetCoopAttackerCount()
    {
        int iVar1;

        iVar1 = this.DENCPFEPDIA.Count;
        return iVar1;
    }

    public void RemoveTurnParty(int AGPPIFAPBJM)
    {
        bool bVar1;
        BattlePartyManager this_00;
        BattleParty this_01;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPartyByUID(AGPPIFAPBJM);
        bVar1 = this_01.IsNotTurnParty();
        if (bVar1)
        {
            return;
        }
        this.ECHLHPKPELI.RemoveTurnParty(AGPPIFAPBJM);
        return;
    }

    public void ResetByBossPhaseChange()
    {
        this.GGEBJLBMPCG = 0;
        this.LIMCOEJMNKO.Clear();
        return;
    }

    public void AddChangeActionPointPartyUID(int AGPPIFAPBJM)
    {
        bool bVar1;

        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.AttackerAction)
        {
            bVar1 = this.MIMMJFJDLGJ.Contains(AGPPIFAPBJM);
            if (!(bVar1))
            {
                this.MIMMJFJDLGJ.Add(AGPPIFAPBJM);
                return;
            }
        }
        return;
    }

    public GameDefine.EBATTLE_RESULT_TYPE GetForceBattleEnd()
    {
        return this.PEJNOEKIKNE;
    }

    public void NotifyActiveSkillNotDamageTargetActionEnd(int LAGADCPBHJG, ESPELL_TYPE CHIBKDCMKAF)
    {
        bool bVar1;
        int iVar2;
        BattleCamera this_00;

        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.AttackerAction)
        {
            bVar1 = this.MNDJGBPONAG.Contains(LAGADCPBHJG);
            if (bVar1)
            {
                this.MNDJGBPONAG.Remove(LAGADCPBHJG);
                iVar2 = this.MNDJGBPONAG.Count;
                if ((CHIBKDCMKAF == ESPELL_TYPE.RELOCATE) && ((iVar2) < (1)))
                {
                    this_00 = BattleCamera.Instance;
                    this_00.StopShake(1100);
                }
                this.InnerCheckActionEnd_AttackerAction();
                return;
            }
        }
        return;
    }

    public void NotifyChangeActionPointEnd(int AGPPIFAPBJM)
    {
        bool bVar1;

        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.AttackerAction)
        {
            bVar1 = this.MIMMJFJDLGJ.Contains(AGPPIFAPBJM);
            if (bVar1)
            {
                this.MIMMJFJDLGJ.Remove(AGPPIFAPBJM);
                this.InnerCheckActionEnd_AttackerAction();
                return;
            }
        }
        return;
    }

    public void NotifyStartBossUI()
    {
        this.MJDLMPNKJND = 1;
        this.NotifyAppearEnd_Enemy();
        return;
    }

    public BattlePawnStatStr GetAddStatByObjectBuff(ref GameDefine.ObjectBuffInfoStr OBIFAAMIIKM, BattlePawn LADICFBOOEI, ref JoinBattleCharacterStr OIPMFCBIBJB)
    {
        ESKILL_TARGET_TYPE iVar1;
        List<SkillHitInfoStr> this_00;
        int iVar2;
        int JAGEBEIHFIP;
        ECHAR_ATTACK_RANGE_TYPE GVar3;
        int CKAJPLFPCFJ;
        TableManager pTVar4;
        SkillHitInfoStr this_01;
        int index;
        GameDefine.SpellTableStr GStack_218;
        SkillTableLevelDataStr GStack_1d0;
        GameDefine.SpellTableStr GStack_148;
        BattlePawnStatStr GStack_100;

        GStack_148 = new();
        GStack_100 = BattlePawnStatStr.New();
        iVar2 = OBIFAAMIIKM.mSkillTableIDList.Count;
        if ((0) < (iVar2))
        {
            index = 0;
            while (true)
            {
                iVar2 = OBIFAAMIIKM.mSkillTableIDList.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pTVar4 = TableManager.Instance;
                iVar2 = OBIFAAMIIKM.mSkillTableIDList[index];
                JAGEBEIHFIP = OBIFAAMIIKM.mSkillLevelList[index];
                GStack_1d0 = pTVar4.GetSkillTableLevelData(iVar2, JAGEBEIHFIP);
                this_00 = GStack_1d0.mHitInfoList;
                iVar1 = GStack_1d0.mTargetTypeEnum;
                pTVar4 = TableManager.Instance;
                this_01 = this_00[0];
                iVar2 = this_01.mSpellTableIDList[0];
                GStack_218 = pTVar4.GetSpellTable(iVar2);
                GStack_148 = GStack_218;
                switch (iVar1)
                {
                    case ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_CHARACTER_ROOK:
                        GVar3 = LADICFBOOEI.GetAttackRangeTypeEnum();
                        if (GVar3 == ECHAR_ATTACK_RANGE_TYPE.ROOK)
                        {
                            CKAJPLFPCFJ = OBIFAAMIIKM.mSkillLevelList[index];
                            InnerAddStatByNexusSkill(ref GStack_148, LADICFBOOEI, ref OIPMFCBIBJB, CKAJPLFPCFJ, ref GStack_100);
                        }
                        break;
                    case ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_CHARACTER_BISHIP:
                        GVar3 = LADICFBOOEI.GetAttackRangeTypeEnum();
                        if (GVar3 == ECHAR_ATTACK_RANGE_TYPE.BISHOP)
                        {
                            CKAJPLFPCFJ = OBIFAAMIIKM.mSkillLevelList[index];
                            InnerAddStatByNexusSkill(ref GStack_148, LADICFBOOEI, ref OIPMFCBIBJB, CKAJPLFPCFJ, ref GStack_100);
                        }
                        break;
                    case ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_CHARACTER_KING:
                        GVar3 = LADICFBOOEI.GetAttackRangeTypeEnum();
                        if (GVar3 == ECHAR_ATTACK_RANGE_TYPE.KING)
                        {
                            CKAJPLFPCFJ = OBIFAAMIIKM.mSkillLevelList[index];
                            InnerAddStatByNexusSkill(ref GStack_148, LADICFBOOEI, ref OIPMFCBIBJB, CKAJPLFPCFJ, ref GStack_100);
                        }
                        break;
                    case ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_CHARACTER_KNIGHT:
                        GVar3 = LADICFBOOEI.GetAttackRangeTypeEnum();
                        if (GVar3 == ECHAR_ATTACK_RANGE_TYPE.KNIGHT)
                        {
                            CKAJPLFPCFJ = OBIFAAMIIKM.mSkillLevelList[index];
                            InnerAddStatByNexusSkill(ref GStack_148, LADICFBOOEI, ref OIPMFCBIBJB, CKAJPLFPCFJ, ref GStack_100);
                        }
                        break;
                    case ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_CHARACTER_QUEEN:
                        GVar3 = LADICFBOOEI.GetAttackRangeTypeEnum();
                        if (GVar3 == ECHAR_ATTACK_RANGE_TYPE.QUEEN)
                        {
                            CKAJPLFPCFJ = OBIFAAMIIKM.mSkillLevelList[index];
                            InnerAddStatByNexusSkill(ref GStack_148, LADICFBOOEI, ref OIPMFCBIBJB, CKAJPLFPCFJ, ref GStack_100);
                        }
                        break;
                }
                index = (index) + (1);
            }
        }
        return GStack_100;
    }

    public void InnerAddStatByNexusSkill(ref SpellTableStr PDJEHDKOFFI, BattlePawn LADICFBOOEI, ref JoinBattleCharacterStr OIPMFCBIBJB, int CKAJPLFPCFJ, ref BattlePawnStatStr EGIFAGIIBFD)
    {
        int iVar2;
        ObscuredInt OVar7;

        switch (PDJEHDKOFFI.mTypeEnum)
        {
            case ESPELL_TYPE.NEXUS_SKILL_ORIGIN_HP_UP:
                iVar2 = PDJEHDKOFFI.mChangeValue01;
                OVar7 = EGIFAGIIBFD.mHPValue;
                OVar7 = (OVar7) + ((iVar2) * ((CKAJPLFPCFJ) + (-(1))));
                EGIFAGIIBFD.mHPValue = OVar7;
                break;
            case ESPELL_TYPE.NEXUS_SKILL_ORIGIN_ATTACK_UP:
                iVar2 = PDJEHDKOFFI.mChangeValue01;
                OVar7 = EGIFAGIIBFD.mAttackValue;
                OVar7 = (OVar7) + ((iVar2) * ((CKAJPLFPCFJ) + (-(1))));
                EGIFAGIIBFD.mAttackValue = OVar7;
                break;
            case ESPELL_TYPE.NEXUS_SKILL_ORIGIN_DEFENSE_UP:
                iVar2 = PDJEHDKOFFI.mChangeValue01;
                OVar7 = EGIFAGIIBFD.mDefenseValue;
                OVar7 = (OVar7) + ((iVar2) * ((CKAJPLFPCFJ) + (-(1))));
                EGIFAGIIBFD.mDefenseValue = OVar7;
                break;
            case ESPELL_TYPE.NEXUS_SKILL_ORIGIN_COOP_ATTACK_UP:
                iVar2 = PDJEHDKOFFI.mChangeValue01;
                OVar7 = EGIFAGIIBFD.mCoopAttackValue;
                OVar7 = (OVar7) + ((iVar2) * ((CKAJPLFPCFJ) + (-(1))));
                EGIFAGIIBFD.mCoopAttackValue = OVar7;
                break;
            case ESPELL_TYPE.NEXUS_SKILL_ORIGIN_CRITICAL_DAMAGE_RATE_UP:
                iVar2 = PDJEHDKOFFI.mChangeValue01;
                OVar7 = EGIFAGIIBFD.mCriticalDamageRate;
                OVar7 = (OVar7) + ((iVar2) * ((CKAJPLFPCFJ) + (-(1))));
                EGIFAGIIBFD.mCriticalDamageRate = OVar7;
                break;
            default:
                return;
        }
        return;
    }

    public void NotifyMoveDecideEnd(int GAOMHIDIAED, Vector2 ADHOAFACOOF)
    {
        BattlePartyManager this_00;

        this.LHCDPIOFCHH = GAOMHIDIAED;
        this.OHGNJPIAOCK.x = ADHOAFACOOF.x;
        this.OHGNJPIAOCK.y = ADHOAFACOOF.y;
        this_00 = BattlePartyManager.Instance;
        this_00.GetPawnByUID(this.LHCDPIOFCHH, true);
        if ((this.LKMMLKABHEH) <= (0.0))
        {
            this.SetState(BattleRule.EBATTLE_RULE_STATE.MoveToTile);
            return;
        }
        this.MHGKEHIOKCN = EBATTLE_RULE_STATE.MoveToTile;
        return;
    }

    public bool IsDecideState()
    {
        return (this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Decide;
    }

    public bool IsFirstUserTurnInCurrentRound()
    {
        return this.NMIEKBKDHMP;
    }
}