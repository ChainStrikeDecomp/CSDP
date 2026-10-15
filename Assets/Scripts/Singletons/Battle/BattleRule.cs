using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Tutorial;
using UnityEngine;
using static GameDefine;
using static Story.Enum;

public class BattleRule : MonoSingletonT<BattleRule>
{
    private List<int> OOGLCKFLPAG;
    private List<int> JDDEJMHAMBN;
    private List<int> MIABLBBPFOC;
    public List<int> FLCJADDDCIE;
    public int PELCFJHFEDC;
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
    public EBATTLE_RULE_STATE IEDLEDCBPCA;
    private EBATTLE_RULE_STATE EAOKCDJLPOO;
    public TurnManager ECHLHPKPELI;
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
    public int FDMIJBFFOMO;
    private int ILMFGJIKHDK;
    private List<GameDefine.EPROMOTE_GUIDE_BATTLE_CHECK_TYPE> AJAMBLKHKND;
    private int GIEFJAMDEBD;
    private Coroutine LHGJMGIJEMA;
    private int DFGEHKAIEPI;
    public EBATTLE_RULE_STATE MHGKEHIOKCN;
    public float LKMMLKABHEH;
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
        object IBCMBJBAJOD;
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
        if (((BattleRule.EBATTLE_RULE_STATE.GameEnd) < (BVar1)) || 
        (BVar1 != EBATTLE_RULE_STATE.AppearUser && BVar1 != EBATTLE_RULE_STATE.AppearEnemy && BVar1 != EBATTLE_RULE_STATE.Story_Intro && 
         BVar1 != EBATTLE_RULE_STATE.Decide && BVar1 != EBATTLE_RULE_STATE.Check_Continue && BVar1 != EBATTLE_RULE_STATE.Show_BattleResult && 
         BVar1 != EBATTLE_RULE_STATE.Next_Round && BVar1 != EBATTLE_RULE_STATE.GameEnd))
        {
            OJGPLCECPJI = this.GetCoroutineWaitingTime(BVar1);
            routine = this.CoroutineCheckErrorPauseState(OJGPLCECPJI);
            pCVar4 = this.StartCoroutine(routine);
            this.LHGJMGIJEMA = pCVar4;
        }
        return;
    }

    public IEnumerator CoroutineCheckErrorPauseState(float OJGPLCECPJI)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        float fTime = OJGPLCECPJI;

        EPAWN_ANIMATION_TYPE GVar2;
        int iVar3;
        WaitForSeconds this_00;
        BattlePartyManager this_01;
        List<BattlePawn> this_02;
        Pawn this_03;
        IEnumerator routine;
        Coroutine pCVar4;
        object pOVar6;
        string pSVar8;
        object[] args;
        BattleRule this_04;
        int index;
        float seconds;
        int iStack_5c;
        int iStack_58;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_04 = this;
                this_01 = BattlePartyManager.Instance;
                this_02 = this_01.GetCurrentRoundAllPawnList(true);
                index = 0;
                while (true)
                {
                    iVar3 = this_02.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    this_03 = this_02[index];
                    GVar2 = this_03.GetCurrentPlayAnimationTypeEnum();
                    if (GVar2 != EPAWN_ANIMATION_TYPE.NONE)
                    {
                        GVar2 = this_03.GetCurrentPlayAnimationTypeEnum();
                        if (GVar2 != EPAWN_ANIMATION_TYPE.IDLE)
                        {
                            GVar2 = this_03.GetCurrentPlayAnimationTypeEnum();
                            if (GVar2 != EPAWN_ANIMATION_TYPE.STAND)
                            {
                                GVar2 = this_03.GetCurrentPlayAnimationTypeEnum();
                                if (GVar2 != EPAWN_ANIMATION_TYPE.STUN)
                                {
                                    GVar2 = this_03.GetCurrentPlayAnimationTypeEnum();
                                    if (GVar2 != EPAWN_ANIMATION_TYPE.FREEZE)
                                    {
                                        GVar2 = this_03.GetCurrentPlayAnimationTypeEnum();
                                        if (GVar2 != EPAWN_ANIMATION_TYPE.PREPARE_LOOP)
                                        {
                                            GVar2 = this_03.GetCurrentPlayAnimationTypeEnum();
                                            if (GVar2 != EPAWN_ANIMATION_TYPE.SKILL01_WAIT)
                                            {
                                                GVar2 = this_03.GetCurrentPlayAnimationTypeEnum();
                                                if (GVar2 != EPAWN_ANIMATION_TYPE.SKILL02_WAIT)
                                                {
                                                    GVar2 = this_03.GetCurrentPlayAnimationTypeEnum();
                                                    if (GVar2 != EPAWN_ANIMATION_TYPE.SKILL03_WAIT)
                                                    {
                                                        GVar2 = this_03.GetCurrentPlayAnimationTypeEnum();
                                                        if (GVar2 != EPAWN_ANIMATION_TYPE.SKILL04_WAIT)
                                                        {
                                                            GVar2 = this_03.GetCurrentPlayAnimationTypeEnum();
                                                            if (GVar2 != EPAWN_ANIMATION_TYPE.SKILL05_WAIT)
                                                            {
                                                                routine = this_04.CoroutineCheckErrorPauseState(2.0f);
                                                                pCVar4 = this_04.StartCoroutine(routine);
                                                                this_04.LHGJMGIJEMA = pCVar4;
                                                                yield break;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    index = (index) + (1);
                }
                if ((0.0f) < (this_04.LKMMLKABHEH))
                {
                    routine = this_04.CoroutineCheckErrorPauseState(2.0f);
                    pCVar4 = this_04.StartCoroutine(routine);
                    this_04.LHGJMGIJEMA = pCVar4;
                    yield break;
                }
                pOVar6 = this_04.AGIGKBCNFEH.ToString();
                pSVar8 = UtilityClass.StrFormat("BattleRule ì?´ ë©?ì¶°ì??ì??: {0}", pOVar6);
                Debug.LogWarning(pSVar8);
                if ((this_04.AGIGKBCNFEH) == EBATTLE_RULE_STATE.AttackerAction)
                {
                    args = new object[7];
                    pOVar6 = Inlined.FUN_01240194(this_04.GFKPHNPCPDG);
                    args[0] = pOVar6;
                    args[1] = ", ";
                    args[2] = this_04.GFMMGELBDBP.Count;
                    args[3] = ", ";
                    iStack_58 = this_04.MNDJGBPONAG.Count;
                    args[4] = iStack_58;
                    args[5] = ", ";
                    iStack_5c = this_04.MIMMJFJDLGJ.Count;
                    args[6] = iStack_5c;
                    pSVar8 = string.Concat(args);
                    Debug.LogWarning(pSVar8);
                }
                this_04.GotoNextStateByErrorPause();
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                seconds = fTime;
                this_00 = new(seconds);
                HNDLHAEMIJF = this_00;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }

    }

    public float GetCoroutineWaitingTime(EBATTLE_RULE_STATE IINBFAGPPKF)
    {
        bool bVar1;
        float fVar2;

        bVar1 = this.DJCAFODHJBO.ContainsKey(IINBFAGPPKF);
        if (!(bVar1))
        {
            return 5.0f;
        }
        fVar2 = this.DJCAFODHJBO[IINBFAGPPKF];
        return fVar2;
    }


    public void StartCoroutineInnerGotoState(EBATTLE_RULE_STATE BJEPGOLHPMH)
    {
        IEnumerator routine;

        // TODO: make this switch on the enum, not an int...
        var method_00 = (int)BJEPGOLHPMH;
        switch (method_00)
        {
            case 0x0:
                routine = this.None();
                break;
            case 0x1:
                routine = this.AppearEnemyBoss();
                break;
            case 0x2:
                routine = this.AppearEnemy();
                break;
            case 0x3:
                routine = this.Story_Intro();
                break;
            case 0x4:
                routine = this.AppearUser();
                break;
            case 0x5:
                routine = this.ShowUI();
                break;
            case 0x6:
                routine = this.ActivePassive_RoundStart();
                break;
            case 0x7:
                routine = this.StartTurn();
                break;
            case 0x8:
                routine = this.EnableTurn();
                break;
            case 0x9:
                routine = this.ApplyKeepDamage();
                break;
            case 0xa:
                routine = this.ActivePassive_PreMissionCheck_1();
                break;
            case 0xb:
                routine = this.MissionCheck_1();
                break;
            case 0xc:
                routine = this.StoryCheck_1();
                break;
            case 0xd:
                routine = this.ApplyKeepHeal();
                break;
            case 0xe:
                routine = this.ActivePassive_TurnStart();
                break;
            case 0xf:
                routine = this.ActivePassive_TurnStart1();
                break;
            case 0x10:
                routine = this.StoryCheck_PreCheckWaitingCoolSkill();
                break;
            case 0x11:
                routine = this.Waiting_ChangeTurnDirection();
                break;
            case 0x12:
                routine = this.Decide();
                break;
            case 0x13:
                routine = this.Check_PrepareWaitingCoolSkill();
                break;
            case 0x14:
                routine = this.SetInfo_SkillReAct();
                break;
            case 0x15:
                routine = this.AttackerAction();
                break;
            case 0x16:
                routine = this.TargetAction_ActiveSkillTarget_FinalHitSkill();
                break;
            case 0x17:
                routine = this.TargetAction_Waiting_CounterAttack();
                break;
            case 0x18:
                routine = this.TargetAction_CounterAttackTarget_FinalHitSkill();
                break;
            case 0x19:
                routine = this.Remain_MoveToPos();
                break;
            case 0x1a:
                routine = this.ActivePassive_PreMissionCheck_2();
                break;
            case 0x1b:
                routine = this.MissionCheck_2();
                break;
            case 0x1c:
                routine = this.ApplyPassive_DamagedTargetParty();
                break;
            case 0x1d:
                routine = this.StoryCheck_2();
                break;
            case 0x1e:
                routine = this.Continue_Prepare_WaitingCollSkill();
                break;
            case 0x1f:
                routine = this.MoveToTile();
                break;
            case 0x20:
                routine = this.ApplyPassive_ReachDestination();
                break;
            case 0x21:
                routine = this.Check_SkillReAct();
                break;
            case 0x22:
                routine = this.Check_RemainAP();
                break;
            case 0x23:
                routine = this.ActivePassive_TurnEnd1();
                break;
            case 0x24:
                routine = this.ActivePassive_TurnEnd2();
                break;
            case 0x25:
                routine = this.ActivePassive_TurnEnd3();
                break;
            case 0x26:
                routine = this.StoryCheck_TurnEnd3();
                break;
            case 0x27:
                routine = this.Reduce_SpellKeepTurn();
                break;
            case 0x28:
                routine = this.ActivePassive_TurnEnd4();
                break;
            case 0x29:
                routine = this.ActivePassive_PreMissionCheck_3();
                break;
            case 0x2a:
                routine = this.MissionCheck_3();
                break;
            case 0x2b:
                routine = this.StoryCheck_3();
                break;
            case 0x2c:
                routine = this.Reduce_SkillCoolTime();
                break;
            case 0x2d:
                routine = this.Reduce_TurnCount();
                break;
            case 0x2e:
                routine = this.MissionCheck_4();
                break;
            case 0x2f:
                routine = this.Check_BonusTurn();
                break;
            case 0x30:
                routine = this.EndTurn();
                break;
            case 0x31:
                routine = this.Check_EndRound();
                break;
            case 0x32:
                routine = this.SetNextRound();
                break;
            case 0x33:
                routine = this.Show_EndRound_Direction();
                break;
            case 0x34:
                routine = this.StoryCheck_RoundEnd();
                break;
            case 0x35:
                routine = this.Check_Continue();
                break;
            case 0x36:
                routine = this.Show_BattleResult();
                break;
            case 0x37:
                routine = this.Next_Round();
                break;
            case 0x38:
                routine = this.GameEnd();
                break;
            default:
                return;
        }
        this.StartCoroutine(routine);
        return;
    }


    public void StopCoroutineInnerGotoState(EBATTLE_RULE_STATE HJNFMOJOIGP)
    {
        IEnumerator routine;

        // TODO: make this switch on the enum, not an int...
        var method_00 = (int) HJNFMOJOIGP;
        switch (method_00)
        {
            case 0x0:
                routine = this.None();
                break;
            case 0x1:
                routine = this.AppearEnemyBoss();
                break;
            case 0x2:
                routine = this.AppearEnemy();
                break;
            case 0x3:
                routine = this.Story_Intro();
                break;
            case 0x4:
                routine = this.AppearUser();
                break;
            case 0x5:
                routine = this.ShowUI();
                break;
            case 0x6:
                routine = this.ActivePassive_RoundStart();
                break;
            case 0x7:
                routine = this.StartTurn();
                break;
            case 0x8:
                routine = this.EnableTurn();
                break;
            case 0x9:
                routine = this.ApplyKeepDamage();
                break;
            case 0xa:
                routine = this.ActivePassive_PreMissionCheck_1();
                break;
            case 0xb:
                routine = this.MissionCheck_1();
                break;
            case 0xc:
                routine = this.StoryCheck_1();
                break;
            case 0xd:
                routine = this.ApplyKeepHeal();
                break;
            case 0xe:
                routine = this.ActivePassive_TurnStart();
                break;
            case 0xf:
                routine = this.ActivePassive_TurnStart1();
                break;
            case 0x10:
                routine = this.StoryCheck_PreCheckWaitingCoolSkill();
                break;
            case 0x11:
                routine = this.Waiting_ChangeTurnDirection();
                break;
            case 0x12:
                routine = this.Decide();
                break;
            case 0x13:
                routine = this.Check_PrepareWaitingCoolSkill();
                break;
            case 0x14:
                routine = this.SetInfo_SkillReAct();
                break;
            case 0x15:
                routine = this.AttackerAction();
                break;
            case 0x16:
                routine = this.TargetAction_ActiveSkillTarget_FinalHitSkill();
                break;
            case 0x17:
                routine = this.TargetAction_Waiting_CounterAttack();
                break;
            case 0x18:
                routine = this.TargetAction_CounterAttackTarget_FinalHitSkill();
                break;
            case 0x19:
                routine = this.Remain_MoveToPos();
                break;
            case 0x1a:
                routine = this.ActivePassive_PreMissionCheck_2();
                break;
            case 0x1b:
                routine = this.MissionCheck_2();
                break;
            case 0x1c:
                routine = this.ApplyPassive_DamagedTargetParty();
                break;
            case 0x1d:
                routine = this.StoryCheck_2();
                break;
            case 0x1e:
                routine = this.Continue_Prepare_WaitingCollSkill();
                break;
            case 0x1f:
                routine = this.MoveToTile();
                break;
            case 0x20:
                routine = this.ApplyPassive_ReachDestination();
                break;
            case 0x21:
                routine = this.Check_SkillReAct();
                break;
            case 0x22:
                routine = this.Check_RemainAP();
                break;
            case 0x23:
                routine = this.ActivePassive_TurnEnd1();
                break;
            case 0x24:
                routine = this.ActivePassive_TurnEnd2();
                break;
            case 0x25:
                routine = this.ActivePassive_TurnEnd3();
                break;
            case 0x26:
                routine = this.StoryCheck_TurnEnd3();
                break;
            case 0x27:
                routine = this.Reduce_SpellKeepTurn();
                break;
            case 0x28:
                routine = this.ActivePassive_TurnEnd4();
                break;
            case 0x29:
                routine = this.ActivePassive_PreMissionCheck_3();
                break;
            case 0x2a:
                routine = this.MissionCheck_3();
                break;
            case 0x2b:
                routine = this.StoryCheck_3();
                break;
            case 0x2c:
                routine = this.Reduce_SkillCoolTime();
                break;
            case 0x2d:
                routine = this.Reduce_TurnCount();
                break;
            case 0x2e:
                routine = this.MissionCheck_4();
                break;
            case 0x2f:
                routine = this.Check_BonusTurn();
                break;
            case 0x30:
                routine = this.EndTurn();
                break;
            case 0x31:
                routine = this.Check_EndRound();
                break;
            case 0x32:
                routine = this.SetNextRound();
                break;
            case 0x33:
                routine = this.Show_EndRound_Direction();
                break;
            case 0x34:
                routine = this.StoryCheck_RoundEnd();
                break;
            case 0x35:
                routine = this.Check_Continue();
                break;
            case 0x36:
                routine = this.Show_BattleResult();
                break;
            case 0x37:
                routine = this.Next_Round();
                break;
            case 0x38:
                routine = this.GameEnd();
                break;
            default:
                return;
        }
        this.StopCoroutine(routine);
        return;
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

    public bool IsTutorialPrequelBattleMode()
    {
        return this.LLHFKBLOJPI;
    }

    public bool IsUserPartyCanCoopAttackForTutorial(int GAOMHIDIAED, int KKAIGNGFNCN)
    {
        bool bVar1;
        BattlePartyManager this_00;
        BattleParty this_01;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetUserParty();
        bVar1 = this_01.IsCoopAvailableForTutorial(GAOMHIDIAED, KKAIGNGFNCN);
        return bVar1;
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
        // this is a cop-out for a bug i can't figure out, it was not in the source.
        // i suspect it's caused by BattleRule being destroyed and recreated in scene changes.
        // this bool is set by NotifyAppearEnd_Enemy, which happens in round 1, but not in round 2.
        //this.DBDKMMGIBPH = true;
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

    public IEnumerator ActivePassive_PreMissionCheck_1()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.ActivePassive_PreMissionCheck_1)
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
                    this_00.StartPassiveSkill_PreMissionCheck_1();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator ActivePassive_PreMissionCheck_2()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleCamera this_00;
        int iVar1;
        BattleRule this_01;

        while (true)
        {
            if ((DKPPOLODFOJ) < (4))
            {
                this_01 = this;
                switch (DKPPOLODFOJ)
                {
                    case 0:
                        DKPPOLODFOJ = -(1);
                        this_01.StartPassiveSkill_PreMissionCheck_2();
                        this_00 = BattleCamera.Instance;
                        if ((this_00) != (null))
                        {
                            this_00.MoveToDefault();
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 1;
                            yield return HNDLHAEMIJF; continue;
                        }
                        break;
                    case 1:
                        iVar1 = 2;
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = iVar1;
                        yield return HNDLHAEMIJF; continue;
                    case 2:
                        DKPPOLODFOJ = -(1);
                        this_01.EndPassiveSkill_PreMissionCheck_2();
                        break;
                    case 3:
                        DKPPOLODFOJ = -(1);
                        break;
                }
                if ((this_01.AGIGKBCNFEH) == EBATTLE_RULE_STATE.ActivePassive_PreMissionCheck_2)
                {
                    HNDLHAEMIJF = null;
                    iVar1 = 3;
                    DKPPOLODFOJ = iVar1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator ActivePassive_PreMissionCheck_3()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.ActivePassive_PreMissionCheck_3)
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
                    this_00.StartPassiveSkill_PreMissionCheck_3();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator ActivePassive_RoundStart()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        BattlePartyManager this_00;
        int iVar2;
        BattleRule this_01;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            this_01 = this;
            if (iVar1 == 2 || iVar1 == 3)
            {
                DKPPOLODFOJ = -(1);
                if ((this_01.AGIGKBCNFEH) == EBATTLE_RULE_STATE.ActivePassive_RoundStart)
                {
                    iVar2 = 3;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else
            {
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    this_01.StartRoundStartPassive();
                    HNDLHAEMIJF = null;
                    iVar2 = 2;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
                if ((iVar1) == (0))
                {
                    DKPPOLODFOJ = -(1);
                    this_00 = BattlePartyManager.Instance;
                    if ((this_00) != (null))
                    {
                        this_00.NotifyStartIdle();
                        if ((this_01) != (null))
                        {
                            this_01.CheckRoundStartPassivePawn();
                            this_01.StartPreRoundStartPassive();
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 1;
                            yield return HNDLHAEMIJF; continue;
                        }
                    }
                }
            }
            yield break;
        }
    }

    public IEnumerator ActivePassive_TurnEnd1()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.ActivePassive_TurnEnd1)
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
                    this_00.InnerCheck_ActivePassive_TurnEnd1();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator ActivePassive_TurnEnd2()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.ActivePassive_TurnEnd2)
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
                    this_00.StartPassiveSkill_TurnEnd2();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator ActivePassive_TurnEnd3()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.ActivePassive_TurnEnd3)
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
                    this_00.CheckTurnEnd3Passive();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator ActivePassive_TurnEnd4()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.ActivePassive_TurnEnd4)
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
                    this_00.StartPassiveSkill_TurnEnd4();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator ActivePassive_TurnStart()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar2;
        BattleRule this_00;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            this_00 = this;


            if (iVar1 == 2 || iVar1 == 3)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.ActivePassive_TurnStart)
                {
                    iVar2 = 3;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else
            {
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    this_00.StartTurnStartPassive();
                    HNDLHAEMIJF = null;
                    iVar2 = 2;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
                if ((iVar1) == (0))
                {
                    DKPPOLODFOJ = -(1);
                    if ((this_00) != (null))
                    {
                        this_00.CheckTurnStartPassivePawn();
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }

    public IEnumerator ActivePassive_TurnStart1()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.ActivePassive_TurnStart1)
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
                    this_00.CheckTurnStart1Passive();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator AppearEnemy()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2;
        ECHARACTER_TYPE GVar3;
        int iVar4;
        Pawn this_00;
        BattlePawn pBVar5;
        TimeController this_01;
        BattlePartyManager pBVar6;
        BattleParty pBVar7;
        List<BattlePawn> pLVar8;
        Stage pSVar9;
        WaitForSeconds pWVar10;
        BattleRule this_03;
        int iVar11;
        int iVar12;

        int CFHJHJJKFOO = 0;
        int EDLAHANBHJC = 0;
        List<BattlePawn> PHDFEHAEBFL = null;

        this_03 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2 || DKPPOLODFOJ == 3)
            {
                iVar11 = CFHJHJJKFOO;
                iVar12 = EDLAHANBHJC;
                DKPPOLODFOJ = -(1);
                if ((iVar11) < (iVar12))
                {
                    this_00 = PHDFEHAEBFL[iVar11];
                    this_00.SetActive(true);
                    pBVar5 = PHDFEHAEBFL[CFHJHJJKFOO];
                    pBVar5.GotoState_Default(GameDefine.EBATTLE_PAWN_STATE.APPEAR);
                    iVar12 = EDLAHANBHJC;
                    iVar11 = (CFHJHJJKFOO) + (1);
                    CFHJHJJKFOO = iVar11;
                }
                if ((iVar12) <= (iVar11))
                {
                    if ((this_03.DBDKMMGIBPH) != (false))
                    {
                        this_03.GotoState(BattleRule.EBATTLE_RULE_STATE.Story_Intro);
                        yield break;
                    }
                    iVar11 = CFHJHJJKFOO;
                    iVar12 = EDLAHANBHJC;
                }
                if ((iVar11) < (iVar12))
                {
                    pWVar10 = this_03.GLFJMAKKJLH;
                    DKPPOLODFOJ = 2;
                    bVar1 = true;
                    HNDLHAEMIJF = pWVar10;
                }
                else
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 3;
                    bVar1 = true;
                }
            }
            else
            {
                if ((DKPPOLODFOJ) == (0))
                {
                    DKPPOLODFOJ = -(1);
                    this_01 = TimeController.Instance;
                    this_01.NotifyChangeSlow(1.0f);
                    pBVar6 = BattlePartyManager.Instance;
                    pBVar7 = pBVar6.GetEnemyParty();
                    pLVar8 = new();
                    PHDFEHAEBFL = pLVar8;
                    CFHJHJJKFOO = 0;
                    EDLAHANBHJC = 0;
                    pSVar9 = Stage.Instance;
                    iVar2 = pSVar9.CurrentWaveIndex;
                    if ((iVar2) < (1))
                    {
                        pSVar9 = Stage.Instance;
                        bVar1 = pSVar9.IsBossAppearDirection();
                        if (!(bVar1))
                        {
                            this_03.MJDLMPNKJND = 1;
                            this_03.NotifyAppearEnd_Enemy();
                        }
                    }
                    else
                    {
                        iVar2 = pBVar7.GetMemberCount(false, true);
                        if ((0) < (iVar2))
                        {
                            iVar11 = 0;
                            do
                            {
                                pBVar5 = pBVar7.GetMemberByIndex(iVar11, false, true);
                                GVar3 = pBVar5.GetCharacterTypeEnum();
                                if (GVar3 != (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                                {
                                    pLVar8 = PHDFEHAEBFL;
                                    EDLAHANBHJC = (EDLAHANBHJC) + (1);
                                    pBVar5 = pBVar7.GetMemberByIndex(iVar11, false, true);
                                    pLVar8.Add(pBVar5);
                                }
                                iVar11 = (iVar11) + (1);
                            } while ((iVar2) != (iVar11));
                        }
                        pBVar6 = BattlePartyManager.Instance;
                        iVar2 = pBVar6.GetEnemyFriendPartyCount();
                        if ((0) < (iVar2))
                        {
                            iVar11 = 0;
                            do
                            {
                                pBVar6 = BattlePartyManager.Instance;
                                pBVar7 = pBVar6.GetEnemyFriendPartyByIndex(iVar11);
                                bVar1 = pBVar7.IsDelayAddTurnGroup();
                                if (!(bVar1))
                                {
                                    iVar4 = pBVar7.GetMemberCount(false, true);
                                    if ((0) < (iVar4))
                                    {
                                        iVar12 = 0;
                                        do
                                        {
                                            pBVar5 = pBVar7.GetMemberByIndex(iVar12, false, true);
                                            GVar3 = pBVar5.GetCharacterTypeEnum();
                                            if (GVar3 != (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                                            {
                                                bVar1 = pBVar5.IsFixedMoveType();
                                                if (!(bVar1))
                                                {
                                                    pLVar8 = PHDFEHAEBFL;
                                                    EDLAHANBHJC = (EDLAHANBHJC) + (1);
                                                    pBVar5 = pBVar7.GetMemberByIndex(iVar12, false, true);
                                                    pLVar8.Add(pBVar5);
                                                }
                                            }
                                            iVar12 = (iVar12) + (1);
                                        } while ((iVar4) != (iVar12));
                                    }
                                }
                                iVar11 = (iVar11) + (1);
                            } while ((iVar11) != (iVar2));
                        }
                        iVar2 = PHDFEHAEBFL.Count;
                        if ((1) < (iVar2))
                        {
                            pLVar8 = PHDFEHAEBFL;
                            pLVar8.Sort(BattleUtility.ComparePawnSlotLow);
                        }
                        this_03.MJDLMPNKJND = EDLAHANBHJC;
                        if ((EDLAHANBHJC) < (1))
                        {
                            this_03.MJDLMPNKJND = 1;
                            this_03.NotifyAppearEnd_Enemy();
                        }
                    }
                    this_03.BFEKCMFAOAF = 0;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
                bVar1 = false;
            }
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public IEnumerator AppearEnemyBoss()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        EPARTY_TYPE GVar2;
        int iVar3;
        Stage this_00;
        UI_Battle this_01;
        BattleCamera pBVar4;
        BattlePartyManager pBVar5;
        List<BattlePawn> this_02;
        UIManager this_03;
        UPResourceManager this_04;
        Transform GAKPIMLGPOI;
        RuntimeAnimatorController OMDFKCNBFPL;
        GameInfo this_05;
        WaitForSeconds pWVar6;
        BattleRule this_06;
        BattlePawn this_07;
        int iVar7;
        float FLPFOMNADLJ;
        float BEJJHEMFKDB;
        Color EBABLLOEBML;

        while (true)
        {
            iVar7 = DKPPOLODFOJ;
            if ((iVar7) == (2))
            {
                DKPPOLODFOJ = -(1);
                this_03 = UIManager.Instance;
                this_03.CreateSubUI(UIManager.eSUB_UI.UI_Battle_Boss_Direction_Skip);
            }
            else
            {
                this_06 = this;
                if ((iVar7) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    this_06.NotifyAppearSkip_EnemyBoss();
                }
                else if (iVar7 == 0)
                {
                    DKPPOLODFOJ = -(1);
                    this_06.ANIGHMANPJN = false;
                    this_00 = Stage.Instance;
                    bVar1 = this_00.IsFirstDungeonEnter();
                    if (bVar1)
                    {
                        this_01 = UI_Battle.Instance;
                        pBVar4 = BattleCamera.Instance;
                        FLPFOMNADLJ = pBVar4.DungeonIntroFirstFade_Alpha;
                        pBVar4 = BattleCamera.Instance;
                        BEJJHEMFKDB = pBVar4.DungeonIntroSecondFade_Time;
                        EBABLLOEBML = Color.black;
                        this_01.SetScreenFlash(FLPFOMNADLJ, 0.0f, BEJJHEMFKDB, EBABLLOEBML, string.Empty);
                    }
                    pBVar5 = BattlePartyManager.Instance;
                    this_02 = pBVar5.GetCurrentRoundAllPawnList(false);
                    iVar7 = 0;
                    do
                    {
                        iVar3 = this_02.Count;
                        if ((iVar3) <= (iVar7))
                        {
                            this_07 = null;
                            bVar1 = this_07 != null;
                            if (bVar1)
                            {
                                bVar1 = this_07.IsFixedMoveType();
                                if (bVar1)
                                {
                                    pBVar5 = BattlePartyManager.Instance;
                                    iVar3 = this_07.GetUID();
                                    pBVar5.SetCurrentTurnActionPawnUID(iVar3);
                                }
                            }
                            this_05 = GameInfo.Instance;
                            if ((this_05) != (null))
                            {
                                bVar1 = this_05.IsBossDirection;
                                if (!(bVar1))
                                {
                                    HNDLHAEMIJF = null;
                                    DKPPOLODFOJ = 1;
                                    yield return HNDLHAEMIJF; break;
                                }
                                if ((this_06) != (null))
                                {
                                    pWVar6 = this_06.BMAIPMFIKGB;
                                    DKPPOLODFOJ = 2;
                                    HNDLHAEMIJF = pWVar6;
                                    yield return HNDLHAEMIJF; break;
                                }
                            }
                        }
                        this_07 = this_02[iVar7];
                        GVar2 = this_07.GetPartyType();
                        if (GVar2 == EPARTY_TYPE.NEUTRAL || GVar2 == EPARTY_TYPE.ENEMY || GVar2 == EPARTY_TYPE.ENEMY_FRIEND)
                        {
                            bVar1 = this_07.GetIsBoss();
                            if (bVar1)
                            {
                                this_07.SetActive(true);
                                this_07.GotoState_Default(GameDefine.EBATTLE_PAWN_STATE.APPEAR);
                                pBVar5 = BattlePartyManager.Instance;
                                this_04 = UPResourceManager.Instance;
                                GAKPIMLGPOI = this_04.transform;
                                OMDFKCNBFPL = this_07.GetSpecialSkillAnimator();
                                pBVar5.SetSpeicalCamera(GAKPIMLGPOI, OMDFKCNBFPL);
                                pBVar5 = BattlePartyManager.Instance;
                                pBVar5.PlaySpecialCameraAnimation(this_07, GameDefine.EPAWN_ANIMATION_TYPE.APPEAR, false);
                                bVar1 = this_07 != null;
                                if (bVar1)
                                {
                                    bVar1 = this_07.IsFixedMoveType();
                                    if (bVar1)
                                    {
                                        pBVar5 = BattlePartyManager.Instance;
                                        iVar3 = this_07.GetUID();
                                        pBVar5.SetCurrentTurnActionPawnUID(iVar3);
                                    }
                                }
                                this_05 = GameInfo.Instance;
                                if ((this_05) != (null))
                                {
                                    bVar1 = this_05.IsBossDirection;
                                    if (!(bVar1))
                                    {
                                        HNDLHAEMIJF = null;
                                        DKPPOLODFOJ = 1;
                                        yield return HNDLHAEMIJF; break;
                                    }
                                    if ((this_06) != (null))
                                    {
                                        pWVar6 = this_06.BMAIPMFIKGB;
                                        DKPPOLODFOJ = 2;
                                        HNDLHAEMIJF = pWVar6;
                                        yield return HNDLHAEMIJF; break;
                                    }
                                }
                            }
                        }
                        iVar7 = (iVar7) + (1);
                    } while (true);
                    continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator AppearUser()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2;
        bool uVar5;
        Pawn this_00;
        BattlePawn pBVar7;
        Stage this_01;
        BattleCamera pBVar8;
        BattlePartyManager this_02;
        BattleParty this_03;
        List<BattlePawn> pLVar9;
        UI_Battle pUVar10;
        int iVar11;
        WaitForSeconds pWVar12;
        BattleRule this_05;
        int iVar13;
        float FLPFOMNADLJ;
        float BEJJHEMFKDB;
        Color EBABLLOEBML;

        List<BattlePawn> IPIPEFDNAPO = null;
        int CFHJHJJKFOO = 0;
        int EDLAHANBHJC = 0;

        while (true)
        {
            if ((DKPPOLODFOJ) < (4))
            {
                this_05 = this;
                switch (DKPPOLODFOJ)
                {
                    case 0:
                        DKPPOLODFOJ = -(1);
                        this_01 = Stage.Instance;
                        bVar1 = this_01.IsFirstDungeonEnter();
                        if (bVar1)
                        {
                            pUVar10 = UI_Battle.Instance;
                            pBVar8 = BattleCamera.Instance;
                            FLPFOMNADLJ = pBVar8.DungeonIntroFirstFade_Alpha;
                            pBVar8 = BattleCamera.Instance;
                            BEJJHEMFKDB = pBVar8.DungeonIntroSecondFade_Time;
                            EBABLLOEBML = Color.black;
                            pUVar10.SetScreenFlash(FLPFOMNADLJ, 0.0f, BEJJHEMFKDB, EBABLLOEBML, string.Empty);
                        }
                        this_05.OBGJNEOBFIA = 0;
                        this_02 = BattlePartyManager.Instance;
                        this_03 = this_02.GetUserParty();
                        pLVar9 = new();
                        IPIPEFDNAPO = pLVar9;
                        CFHJHJJKFOO = 0;
                        iVar2 = this_03.GetMemberCount(false, true);
                        pLVar9 = IPIPEFDNAPO;
                        EDLAHANBHJC = iVar2;
                        if ((0) < (iVar2))
                        {
                            iVar13 = 0;
                            do
                            {
                                pBVar7 = this_03.GetMemberByIndex(iVar13, false, true);
                                pLVar9.Add(pBVar7);
                                pLVar9 = IPIPEFDNAPO;
                                iVar13 = (iVar13) + (1);
                            } while ((iVar13) < (EDLAHANBHJC));
                        }
                        if ((pLVar9) != (null))
                        {
                            pLVar9.Sort(BattleUtility.ComparePawnSlotLow);
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 1;
                            yield return HNDLHAEMIJF; continue;
                        }
                        break;
                    case 1:
                        DKPPOLODFOJ = -(1);
                        bVar1 = this_05.IsStartTurn_Enemy();
                        if (!(bVar1))
                        {
                            pUVar10 = UI_Battle.Instance;
                            pUVar10.ReadyPortraitsEffect();
                        }
                        break;
                    default:
                        DKPPOLODFOJ = -(1);
                        break;
                }
                uVar5 = this_05.AGIGKBCNFEH.Equals(EBATTLE_RULE_STATE.AppearUser);
                if (uVar5)
                {
                    iVar13 = CFHJHJJKFOO;
                    iVar11 = EDLAHANBHJC;
                    if ((iVar13) < (iVar11))
                    {
                        this_00 = IPIPEFDNAPO[iVar13];
                        this_00.SetActive(true);
                        pBVar7 = IPIPEFDNAPO[CFHJHJJKFOO];
                        pBVar7.GotoState_Default(GameDefine.EBATTLE_PAWN_STATE.APPEAR);
                        iVar11 = EDLAHANBHJC;
                        iVar13 = (CFHJHJJKFOO) + (1);
                        CFHJHJJKFOO = iVar13;
                    }
                    if ((iVar13) < (iVar11))
                    {
                        pWVar12 = this_05.GLFJMAKKJLH;
                        DKPPOLODFOJ = 2;
                        HNDLHAEMIJF = pWVar12;
                    }
                    else
                    {
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 3;
                    }
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator ApplyKeepDamage()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar2;
        BattleRule this_00;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            this_00 = this;

            if (iVar1 == 2 || iVar1 == 3)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.ApplyKeepDamage)
                {
                    iVar2 = 3;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else
            {
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    this_00.StartKeepDamage();
                    HNDLHAEMIJF = null;
                    iVar2 = 2;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
                if ((iVar1) == (0))
                {
                    DKPPOLODFOJ = -(1);
                    if ((this_00) != (null))
                    {
                        this_00.CheckKeepDamagePawn();
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }

    public IEnumerator ApplyKeepHeal()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar2;
        BattleRule this_00;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            this_00 = this;

            if (iVar1 == 2 || iVar1 == 3)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.ApplyKeepHeal)
                {
                    iVar2 = 3;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else
            {
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    this_00.StartKeepHeal();
                    HNDLHAEMIJF = null;
                    iVar2 = 2;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
                if ((iVar1) == (0))
                {
                    DKPPOLODFOJ = -(1);
                    if ((this_00) != (null))
                    {
                        this_00.CheckKeepHealPawn();
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }

    public IEnumerator ApplyPassive_DamagedTargetParty()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.ApplyPassive_DamagedTargetParty)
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
                    this_00.CheckDamagedTargetPartyPassive();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator ApplyPassive_ReachDestination()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.ApplyPassive_ReachDestination)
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
                    this_00.StartPassive_ReachedDestination();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator AttackerAction()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar2;
        int iVar3;
        EPARTY_TYPE GVar4;
        GameDefine.EDIRECTION KDKICOPMFKN;
        int iVar6;
        BattlePartyManager pBVar7;
        BattlePawn pBVar8;
        BattleParty pBVar9;
        BattlePawn this_00;
        List<Vector2> this_01;
        List<BattlePawn> pLVar10;
        List<Vector2> this_02;
        List<BattlePawn> this_03;
        BattlePawn pDVar11;
        Stage pSVar12;
        Pawn pPVar13;
        BattleRule this_04;
        Dictionary<int, int> this_05;
        int iVar14;
        float fVar15;
        float fVar16;
        Vector2 VVar17;
        BattlePawnSkillStr GStack_118;

        this_04 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_04.AGIGKBCNFEH) != EBATTLE_RULE_STATE.AttackerAction)
                {
                    yield break;
                }
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 2;
                yield return HNDLHAEMIJF; continue;
            }
            if ((DKPPOLODFOJ) != (0))
            {
                yield break;
            }
            DKPPOLODFOJ = -(1);
            pBVar7 = BattlePartyManager.Instance;
            pBVar7.ResetPawnInfoForAttack();
            this_04.LIMCOEJMNKO.Clear();
            this_04.FMDCMNLKNGL.Clear();
            this_04.DIJDNAHFGBP.Clear();
            this_04.GFKPHNPCPDG = false;
            this_04.MNDJGBPONAG.Clear();
            this_04.MIMMJFJDLGJ.Clear();
            this_04.DENCPFEPDIA.Clear();
            this_04.mLastCoopAttackerUID = 0;
            this_04.mCoopOverlapDamageValue = 0;
            this_04.mCoopOverlapShareDamageValue = 0;
            this_04.DoCoopAttack();
            pBVar7 = BattlePartyManager.Instance;
            pBVar8 = pBVar7.GetPawnByUID(this_04.LHCDPIOFCHH, false);
            pBVar7 = BattlePartyManager.Instance;
            iVar3 = pBVar8.GetPartyUID();
            pBVar9 = pBVar7.GetPartyByUID(iVar3);
            iVar3 = this_04.LHCDPIOFCHH;
            bVar2 = pBVar8.IsActiveWaitingCoolSkill();
            pBVar9.SetDidActionPawn(iVar3, bVar2);
            pBVar9.SetShowTurnEndButton(true);
            if (((0) < (this_04.BKMHMGGJMHI)) || (((0.0f) <= (this_04.JBMHLKKICAG.x)) && ((0.0f) <= (this_04.JBMHLKKICAG.y))))
            {
                pBVar7 = BattlePartyManager.Instance;
                iVar3 = this_04.ECHLHPKPELI.GetCurrentTurnPartyUID();
                pBVar9 = pBVar7.GetPartyByUID(iVar3);
                iVar3 = this_04.LHCDPIOFCHH;
                iVar6 = this_04.BKMHMGGJMHI;
                fVar15 = this_04.JBMHLKKICAG.x;
                fVar16 = this_04.JBMHLKKICAG.y;
            }
            else
            {
                bVar2 = this_04.LCKBFMIHMMP.ContainsKey(this_04.LHCDPIOFCHH);
                if (bVar2)
                {
                    pBVar7 = BattlePartyManager.Instance;
                    iVar3 = this_04.LCKBFMIHMMP[this_04.LHCDPIOFCHH];
                    this_00 = pBVar7.GetPawnByUID(iVar3, false);
                }
                else
                {
                    this_00 = null;
                }
                bVar2 = this_00 == null;
                if (bVar2)
                {
                    this_04.GotoState(BattleRule.EBATTLE_RULE_STATE.MissionCheck_2);
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
                bVar2 = this_00.IsDead();
                if (bVar2 || this_00.GetPartyType_Origin() != this_00.GetPartyType())
                {
                    iVar3 = pBVar8.GetCurrentActiveSkillIndex();
                    GStack_118 = pBVar8.GetNormalSkill(iVar3, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                    this_01 = new();
                    pLVar10 = new();
                    pLVar10 = new();
                    VVar17 = pBVar8.GetStandTile();
                    KDKICOPMFKN = pBVar8.GetCurrentDirection();
                    GVar4 = pBVar8.GetPartyType();
                    iVar3 = pBVar8.GetAttackRangeTableID();
                    if ((GStack_118.mTargetTypeEnum) == ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE)
                    {
                        this_02 = BattleUtility.GetAttackRangeTileList(VVar17, KDKICOPMFKN, GVar4, iVar3, false, GStack_118.mRangeTypeEnum, GameDefine.ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE, false, true);
                        //Vector2.zero;
                        iVar14 = 0;
                        while (true)
                        {
                            iVar3 = this_02.Count;
                            if ((iVar3) <= (iVar14))
                            {
                                break;
                            }
                            VVar17 = this_02[iVar14];
                            pSVar12 = Stage.Instance;
                            iVar3 = pSVar12.GetCurrentMapTile(VVar17);
                            if ((iVar3) < (1))
                            {
                                bVar2 = this_01.Contains<Vector2>(VVar17, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    this_01.Add(VVar17);
                                }
                            }
                            iVar14 = (iVar14) + (1);
                        }
                    }
                    else
                    {
                        this_03 = BattleUtility.GetTargetListInRange(VVar17, KDKICOPMFKN, GVar4, iVar3, false, GStack_118.mRangeTypeEnum, GStack_118.mTargetTypeEnum);
                        iVar14 = 0;
                        while (true)
                        {
                            iVar3 = this_03.Count;
                            if ((iVar3) <= (iVar14))
                            {
                                break;
                            }
                            pBVar8 = this_03[iVar14];
                            bVar2 = pBVar8.IsDead();
                            if (!(bVar2))
                            {
                                pPVar13 = this_03[iVar14];
                                iVar3 = pPVar13.GetUID();
                                if ((iVar3) != (this_04.BKMHMGGJMHI))
                                {
                                    pDVar11 = this_03[iVar14];
                                    bVar2 = pLVar10.Contains(pDVar11);
                                    if (!(bVar2))
                                    {
                                        pDVar11 = this_03[iVar14];
                                        pLVar10.Add(pDVar11);
                                    }
                                }
                            }
                            iVar14 = (iVar14) + (1);
                        }
                    }
                    if ((GStack_118.mTargetTypeEnum) == ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE)
                    {
                        if (((0.0) <= (this_04.JBMHLKKICAG.x)) || ((0.0) <= (this_04.JBMHLKKICAG.y)))
                        {
                            pSVar12 = Stage.Instance;
                            iVar3 = pSVar12.GetCurrentMapTile(this_04.JBMHLKKICAG);
                            if ((iVar3) < (1))
                            {
                                pBVar7 = BattlePartyManager.Instance;
                                iVar3 = this_04.ECHLHPKPELI.GetCurrentTurnPartyUID();
                                pBVar9 = pBVar7.GetPartyByUID(iVar3);
                                iVar3 = this_04.LHCDPIOFCHH;
                                iVar6 = this_04.LCKBFMIHMMP[iVar3];
                                fVar15 = this_04.JBMHLKKICAG.x;
                                fVar16 = this_04.JBMHLKKICAG.y;
                                VVar17.y = fVar16;
                                VVar17.x = fVar15;
                                pBVar9.GotoState_StartActiveSkill(iVar3, iVar6, VVar17);
                                HNDLHAEMIJF = null;
                                DKPPOLODFOJ = 1;
                                yield return HNDLHAEMIJF; continue;
                            }
                        }
                        VVar17 = this_01[0];
                        this_04.JBMHLKKICAG.x = VVar17.x;
                        this_04.JBMHLKKICAG.y = VVar17.y;
                    }
                    else
                    {
                        iVar3 = pLVar10.Count;
                        if ((0) < (iVar3))
                        {
                            pPVar13 = pLVar10[0];
                            bVar2 = this_04.LCKBFMIHMMP.ContainsKey(this_04.LHCDPIOFCHH);
                            this_05 = this_04.LCKBFMIHMMP;
                            iVar3 = this_04.LHCDPIOFCHH;
                            iVar6 = pPVar13.GetUID();
                            if (bVar2)
                            {
                                this_05[iVar3] = iVar6;
                            }
                            else
                            {
                                this_05.Add(iVar3, iVar6);
                            }
                        }
                    }
                }
                pBVar7 = BattlePartyManager.Instance;
                iVar3 = this_04.ECHLHPKPELI.GetCurrentTurnPartyUID();
                pBVar9 = pBVar7.GetPartyByUID(iVar3);
                iVar3 = this_04.LHCDPIOFCHH;
                iVar6 = this_04.LCKBFMIHMMP[iVar3];
                fVar15 = this_04.JBMHLKKICAG.x;
                fVar16 = this_04.JBMHLKKICAG.y;
            }
            VVar17.y = fVar16;
            VVar17.x = fVar15;
            pBVar9.GotoState_StartActiveSkill(iVar3, iVar6, VVar17);
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public IEnumerator Check_BonusTurn()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        EBATTLE_RULE_STATE BJEPGOLHPMH;
        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Check_BonusTurn)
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
                    bVar1 = this_00.IsBonusTurn();
                    if (bVar1)
                    {
                        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.EnableTurn;
                    }
                    else
                    {
                        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.EndTurn;
                    }
                    this_00.GotoState(BJEPGOLHPMH);
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator Check_Continue()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                this_00.CheckContinue();
            }
            if ((this_00.AGIGKBCNFEH) != EBATTLE_RULE_STATE.Check_Continue)
            {
                yield break;
            }
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public IEnumerator Check_EndRound()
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
                DKPPOLODFOJ = -(1);
                this.CheckRoundEnd();
                iVar2 = 1;
                bVar1 = true;
                HNDLHAEMIJF = null;
            }
            DKPPOLODFOJ = iVar2;
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public IEnumerator Check_PrepareWaitingCoolSkill()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int AGPPIFAPBJM;
        ECHARACTER_TYPE GVar2;
        BattlePartyManager pBVar3;
        BattleParty this_00;
        BattlePawn this_01;
        BattleRule this_02;

        while (true)
        {
            this_02 = this;
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_02.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Check_PrepareWaitingCoolSkill)
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                bVar1 = this_02.IsPassState_WaitingCoolSkill();
                if (bVar1)
                {
                    pBVar3 = BattlePartyManager.Instance;
                    AGPPIFAPBJM = this_02.ECHLHPKPELI.GetCurrentTurnPartyUID();
                    this_00 = pBVar3.GetPartyByUID(AGPPIFAPBJM);
                    this_00.GotoState_Prepare_PatternAttack(this_02.LHCDPIOFCHH);
                    pBVar3 = BattlePartyManager.Instance;
                    this_01 = pBVar3.GetPawnByUID(this_02.LHCDPIOFCHH, false);
                    this_01.TryTwoBossCoopAnimationPlay(true);
                    this_01.ShowWaitingCoolSkillCancelInfo();
                    bVar1 = this_01.IsExist_PreparePatternAttackAnimation();
                    if (!(bVar1))
                    {
                        bVar1 = this_01.IsExistSkillPattern();
                        if (bVar1)
                        {
                            GVar2 = this_01.GetCharacterTypeEnum();
                            if (GVar2 != (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                            {
                                HNDLHAEMIJF = null;
                                DKPPOLODFOJ = 1;
                                yield return HNDLHAEMIJF; continue;
                            }
                        }
                        this_02.NotifyEnd_PrepareWaitingCoolSkillAnimation(this_02.LHCDPIOFCHH);
                    }
                }
                else
                {
                    this_02.GotoState(BattleRule.EBATTLE_RULE_STATE.AttackerAction);
                }
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public IEnumerator Check_RemainAP()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2;
        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 2 || DKPPOLODFOJ == 3)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) != EBATTLE_RULE_STATE.Check_RemainAP)
                {
                    yield break;
                }
                iVar2 = 3;
                HNDLHAEMIJF = null;
            }
            else
            {
                if ((1) < (DKPPOLODFOJ))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                bVar1 = this_00.IsAble_CheckRemainAP_To_NextState();
                if (!(bVar1))
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
                this_00.CheckRemainAP();
                HNDLHAEMIJF = null;
                iVar2 = 2;
            }
            DKPPOLODFOJ = iVar2;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public IEnumerator Check_SkillReAct()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Check_SkillReAct)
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
                    this_00.InnerCheck_SkillReAct();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator Continue_Prepare_WaitingCollSkill()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Continue_Prepare_WaitingCollSkill)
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
                    this_00.Check_Continue_Prepare_WaitingCoolSkill();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator Decide()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2;
        int iVar3;
        BattlePartyManager pBVar4;
        BattleParty pBVar5;
        BattleRule this_00;

        while (true)
        {
            this_00 = this;
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2 || DKPPOLODFOJ == 3 || DKPPOLODFOJ == 4)
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                bVar1 = this_00.InnerCheck_WaitingCoolSkill();
                if (bVar1)
                {
                    yield break;
                }
                if ((this_00.DOFFJJFNMBE) == (false))
                {
                    if (((this_00.BKAFKPIDALF) != (false)) || ((this_00.IMAEGAIDDAA) != (false)))
                    {
                        this_00.GotoState(BattleRule.EBATTLE_RULE_STATE.Check_EndRound);
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                    bVar1 = this_00.IsAllMemberNotAction();
                    if (bVar1)
                    {
                        this_00.GotoState(BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd1);
                        HNDLHAEMIJF = null;
                        iVar2 = 2;
                    }
                    else
                    {
                        pBVar4 = BattlePartyManager.Instance;
                        iVar2 = this_00.ECHLHPKPELI.GetCurrentTurnPartyUID();
                        pBVar4.EnableController(iVar2);
                        HNDLHAEMIJF = null;
                        iVar2 = 3;
                    }
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Decide)
            {
                if ((this_00.PEJNOEKIKNE) == (0))
                {
                    iVar2 = 4;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
                if ((this_00.NMIEKBKDHMP) != (false))
                {
                    iVar2 = this_00.ECHLHPKPELI.GetCurrentTurnPartyUID();
                    pBVar4 = BattlePartyManager.Instance;
                    pBVar5 = pBVar4.GetUserParty();
                    iVar3 = pBVar5.GetUID();
                    if ((iVar2) == (iVar3))
                    {
                        this_00.NMIEKBKDHMP = false;
                    }
                }
                this_00.GotoState(BattleRule.EBATTLE_RULE_STATE.Check_EndRound);
            }
            else
            {
                pBVar4 = BattlePartyManager.Instance;
                iVar2 = this_00.ECHLHPKPELI.GetCurrentTurnPartyUID();
                pBVar4.DisableController(iVar2);
                if ((this_00.NMIEKBKDHMP) != (false))
                {
                    iVar2 = this_00.ECHLHPKPELI.GetCurrentTurnPartyUID();
                    pBVar4 = BattlePartyManager.Instance;
                    pBVar5 = pBVar4.GetUserParty();
                    iVar3 = pBVar5.GetUID();
                    if ((iVar2) == (iVar3))
                    {
                        this_00.NMIEKBKDHMP = false;
                        yield break;
                    }
                }
            }
            yield break;
        }
    }

    public IEnumerator EnableTurn()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        BattlePartyManager pBVar4;
        List<BattlePawn> this_00;
        BattlePawn pBVar5;
        UI_Battle this_01;
        GameInfo this_02;
        RealTimePvPManager this_03;
        Coroutine pCVar6 = null;
        IEnumerator routine;
        BattleRule this_04;
        TurnManager pTVar7;
        int index;

        while (true)
        {
            bVar1 = false;
            if ((3) < (DKPPOLODFOJ))
            {
                yield break;
            }
            this_04 = this;
            iVar2 = -(1);
            switch (DKPPOLODFOJ)
            {
                case 0:
                    DKPPOLODFOJ = -(1);
                    pBVar4 = BattlePartyManager.Instance;
                    this_00 = pBVar4.GetCurrentRoundAllPawnList(false);
                    index = 0;
                    while (true)
                    {
                        iVar2 = this_00.Count;
                        if ((iVar2) <= (index))
                        {
                            break;
                        }
                        pBVar5 = this_00[index];
                        pBVar5.Reset_DamageInfo();
                        pBVar5 = this_00[index];
                        pBVar5.Reset_AttackInfo();
                        index = (index) + (1);
                    }
                    this_01 = UI_Battle.Instance;
                    this_01.NotifyEnableTurn();
                    this_04.ResetByEnableTurn();
                    pTVar7 = this_04.ECHLHPKPELI;
                    pTVar7.DecideTurn(false, (this_04.PHIPMAIELLC) != (false), false);
                    pBVar4 = BattlePartyManager.Instance;
                    pTVar7 = this_04.ECHLHPKPELI;
                    iVar2 = pTVar7.GetCurrentTurnPartyUID();
                    pBVar4.SetEnableTurnForward(iVar2);
                    this_04.CheckSuddenCheck();
                    routine = this_04.RemoveSpellByEnableTurn();
                    pCVar6 = this_04.StartCoroutine(routine);
                    iVar2 = 1;
                    break;
                case 1:
                    pCVar6 = null;
                    DKPPOLODFOJ = -(1);
                    iVar2 = 2;
                    break;
                case 2:
                    DKPPOLODFOJ = -(1);
                    this_02 = GameInfo.Instance;
                    GVar3 = this_02.GetStageType();
                    if (GVar3 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
                    {
                        this_03 = RealTimePvPManager.Instance;
                        this_03.EnableTurnBattleRule();
                    }
                    this_04.GotoState(BattleRule.EBATTLE_RULE_STATE.ApplyKeepDamage);
                    pCVar6 = null;
                    iVar2 = 3;
                    break;
                case 3:
                    DKPPOLODFOJ = iVar2;
                    if (bVar1)
                    {
                        yield return HNDLHAEMIJF;
                        continue;
                    }
                    else
                    {
                        yield break;
                    }
            }
            HNDLHAEMIJF = pCVar6;
            bVar1 = true;
            DKPPOLODFOJ = iVar2;
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public IEnumerator EndTurn()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        GameDefine.ESTAGE_TYPE GVar1;
        int iVar2;
        EPARTY_TYPE GVar3;
        GameInfo pGVar4;
        RealTimePvPManager this_00;
        BattlePartyManager pBVar5;
        BattleParty pBVar6;
        UI_Battle pUVar7;
        BattleRule this_01;

        while (true)
        {
            this_01 = this;
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_01.AGIGKBCNFEH) != EBATTLE_RULE_STATE.EndTurn)
                {
                    yield break;
                }
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 2;
                yield return HNDLHAEMIJF; continue;
            }
            if ((DKPPOLODFOJ) != (0))
            {
                yield break;
            }
            DKPPOLODFOJ = -(1);
            pGVar4 = GameInfo.Instance;
            GVar1 = pGVar4.GetStageType();
            if (GVar1 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
            {
                this_00 = RealTimePvPManager.Instance;
                this_00.EndTurnBattleRule();
            }
            else
            {
                pGVar4 = GameInfo.Instance;
                GVar1 = pGVar4.GetStageType();
                if (GVar1 == ESTAGE_TYPE.WORLD_BOSS)
                {
                    pBVar5 = BattlePartyManager.Instance;
                    iVar2 = this_01.ECHLHPKPELI.GetCurrentTurnPartyUID();
                    pBVar6 = pBVar5.GetPartyByUID(iVar2);
                    GVar3 = pBVar6.GetPartyType();
                    if (GVar3 == (GameDefine.EPARTY_TYPE.USER))
                    {
                        pUVar7 = UI_Battle.Instance;
                        pUVar7.SendTurnWorldBoss();
                    }
                    this_01.InnerEndTurn();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
                pGVar4 = GameInfo.Instance;
                GVar1 = pGVar4.GetStageType();
                if (GVar1 == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
                {
                    pBVar5 = BattlePartyManager.Instance;
                    iVar2 = this_01.ECHLHPKPELI.GetCurrentTurnPartyUID();
                    pBVar6 = pBVar5.GetPartyByUID(iVar2);
                    GVar3 = pBVar6.GetPartyType();
                    if (GVar3 == (GameDefine.EPARTY_TYPE.USER))
                    {
                        pUVar7 = UI_Battle.Instance;
                        pUVar7.SendTurnWorldBossAttack();
                    }
                    this_01.InnerEndTurn();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            this_01.InnerEndTurn();
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public IEnumerator GameEnd()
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
                DKPPOLODFOJ = -(1);
                this.StartGameEnd();
                iVar2 = 1;
                bVar1 = true;
                HNDLHAEMIJF = null;
            }
            DKPPOLODFOJ = iVar2;
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public IEnumerator MissionCheck_1()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.MissionCheck_1)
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
                    this_00.RemoveDeadPrefab();
                    this_00.CheckMission1_Story();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator MissionCheck_2()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattlePartyManager this_00;
        BattleRule this_01;

        while (true)
        {
            this_01 = this;
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_01.AGIGKBCNFEH) == EBATTLE_RULE_STATE.MissionCheck_2)
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = BattlePartyManager.Instance;
                if ((this_00) != (null))
                {
                    this_00.ResetValue_ByCoopAttackBonus();
                    if ((this_01) != (null))
                    {
                        this_01.RemoveDeadPrefab();
                        this_01.CheckMission2_Story();
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }

    public IEnumerator MissionCheck_3()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.MissionCheck_3)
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
                    this_00.RemoveDeadPrefab();
                    this_00.CheckMission3_Story();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator MissionCheck_4()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar2;
        BattleRule this_00;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            this_00 = this;

            if (iVar1 == 2 || iVar1 == 3)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.MissionCheck_4)
                {
                    iVar2 = 3;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else
            {
                if ((iVar1) == (1))
                {
                    HNDLHAEMIJF = null;
                    iVar2 = 2;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
                if ((iVar1) == (0))
                {
                    DKPPOLODFOJ = -(1);
                    if ((this_00) != (null))
                    {
                        this_00.CheckMission4_Story();
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }

    public IEnumerator MoveToTile()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.MoveToTile)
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
                    this_00.StartMoveToTile();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator Next_Round()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UI_Battle this_00;
        BattleRule this_01;

        while (true)
        {
            this_01 = this;
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_01.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Next_Round)
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_01.StartReduceSkillCoolTime();
                this_00 = UI_Battle.Instance;
                if ((this_00) != (null))
                {
                    this_00.DoStrike(false, false);
                    if ((this_01) != (null))
                    {
                        this_01.StartNextRound();
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }

    public IEnumerator None()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool uVar4;

        while (true)
        {
            if ((DKPPOLODFOJ) < (2))
            {
                DKPPOLODFOJ = -(1);
                uVar4 = this.AGIGKBCNFEH.Equals(EBATTLE_RULE_STATE.None);
                if (uVar4)
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator Reduce_SkillCoolTime()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Reduce_SkillCoolTime)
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
                    this_00.StartReduceSkillCoolTime();
                    this_00.GotoState(BattleRule.EBATTLE_RULE_STATE.Reduce_TurnCount);
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator Reduce_SpellKeepTurn()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        BattlePartyManager this_00;
        int iVar2 = 0;
        BattleRule this_01;

        while (true)
        {
            if ((DKPPOLODFOJ) < (5))
            {
                this_01 = this;
                switch (DKPPOLODFOJ)
                {
                    case 0:
                        DKPPOLODFOJ = -(1);
                        this_00 = BattlePartyManager.Instance;
                        if ((this_00) != (null))
                        {
                            this_00.ResetPawnInfoForAttack();
                            if ((this_01) != (null))
                            {
                                this_01.HidePawnSelectMark_EnableTurn();
                                HNDLHAEMIJF = null;
                                DKPPOLODFOJ = 1;
                                yield return HNDLHAEMIJF; continue;
                            }
                        }
                        break;
                    case 1:
                        DKPPOLODFOJ = -(1);
                        this_01.StartReduceSpellKeepTurn();
                        HNDLHAEMIJF = null;
                        iVar2 = 2;
                        break;
                    case 2:
                        DKPPOLODFOJ = -(1);
                        this_01.ResetMutationAllPawnInCurrentRound();
                        HNDLHAEMIJF = null;
                        iVar2 = 3;
                        break;
                    default:
                        DKPPOLODFOJ = -(1);
                        this_01.CheckActionEndPawnList_ReduceSpellKeepTurn();
                        if ((this_01.AGIGKBCNFEH) != EBATTLE_RULE_STATE.Reduce_SpellKeepTurn)
                        {
                            yield break;
                        }
                        iVar2 = 4;
                        HNDLHAEMIJF = null;
                        break;
                }
                bVar1 = true;
                DKPPOLODFOJ = iVar2;
            }
            else
            {
                bVar1 = false;
            }
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public IEnumerator Reduce_TurnCount()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2;
        EPARTY_TYPE KJOBEDEELDL;
        UI_Battle this_00;
        BattlePartyManager this_01;
        DungeonRankMissionManager this_02;
        BattleRule this_03;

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
                this_03 = this;
                DKPPOLODFOJ = -(1);
                this_03.ECHLHPKPELI.AddUserSpendTurnCount(false);
                this_00 = UI_Battle.Instance;
                this_00.SetTrun();
                this_01 = BattlePartyManager.Instance;
                iVar2 = this_03.ECHLHPKPELI.GetCurrentTurnPartyUID();
                KJOBEDEELDL = this_01.GetPartyType(iVar2);
                this_02 = DungeonRankMissionManager.Instance;
                this_02.NotifyEnableTurn(KJOBEDEELDL);
                this_03.GotoState(BattleRule.EBATTLE_RULE_STATE.MissionCheck_4);
                iVar2 = 1;
                bVar1 = true;
                HNDLHAEMIJF = null;
            }
            DKPPOLODFOJ = iVar2;
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public IEnumerator Remain_MoveToPos()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                this_00.CheckMoveToPosPawn();
            }
            if ((this_00.AGIGKBCNFEH) != EBATTLE_RULE_STATE.Remain_MoveToPos)
            {
                yield break;
            }
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public IEnumerator SetInfo_SkillReAct()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.SetInfo_SkillReAct)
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
                    this_00.SetSkillReAct();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator SetNextRound()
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
                DKPPOLODFOJ = -(1);
                this.GotoState(BattleRule.EBATTLE_RULE_STATE.Show_EndRound_Direction);
                iVar2 = 1;
                bVar1 = true;
                HNDLHAEMIJF = null;
            }
            DKPPOLODFOJ = iVar2;
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public IEnumerator Show_BattleResult()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Show_BattleResult)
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
                    this_00.StartBattleResult();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator Show_EndRound_Direction()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Show_EndRound_Direction)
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
                    this_00.CheckTurnOver();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator ShowUI()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        GameDefine.ESTAGE_TYPE GVar2;
        int iVar3;
        RealTimePvPManager.ETURN_ORDER RVar4;
        bool uVar7;
        UI_Battle pUVar9;
        GameInfo pGVar10;
        BattlePartyManager pBVar11;
        TableManager this_00;
        RealTimePvPManager this_01;
        BattleParty this_02;
        TimeController this_03;
        BattleRule this_04;

        while (true)
        {
            this_04 = this;
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                uVar7 = this_04.AGIGKBCNFEH.Equals(EBATTLE_RULE_STATE.ShowUI);
                if (uVar7)
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                pUVar9 = UI_Battle.Instance;
                pUVar9.ShowIngameUI(true);
                pGVar10 = GameInfo.Instance;
                bVar1 = pGVar10.IsAutoBattle;
                if (bVar1)
                {
                    pUVar9 = UI_Battle.Instance;
                    pUVar9.ShowAp(false);
                }
                pBVar11 = BattlePartyManager.Instance;
                if ((pBVar11) != (null))
                {
                    pBVar11.ResetActionPoint();
                    this_00 = TableManager.Instance;
                    bVar1 = this_00.IsBlockedFunctionControl("201_7_3");
                    if (!(bVar1))
                    {
                        pGVar10 = GameInfo.Instance;
                        GVar2 = pGVar10.GetStageType();
                        if (GVar2 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
                        {
                            iVar3 = this_04.GetUserCurrentSpendTurnCount();
                            if ((iVar3) == (0))
                            {
                                this_01 = RealTimePvPManager.Instance;
                                RVar4 = this_01.GetTurnOrder();
                                if ((RVar4) == (RealTimePvPManager.ETURN_ORDER.SECOND))
                                {
                                    pBVar11 = BattlePartyManager.Instance;
                                    this_02 = pBVar11.GetUserParty();
                                    this_02.ResetActionPoint();
                                }
                            }
                        }
                    }
                    this_03 = TimeController.Instance;
                    if ((this_03) != (null))
                    {
                        this_03.Init();
                        if ((this_04) != (null))
                        {
                            this_04.NotifyShowUIEnd();
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 1;
                            yield return HNDLHAEMIJF; continue;
                        }
                    }
                }
            }
            yield break;
        }
    }

    public IEnumerator StartTurn()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        SuddenDeathStr pBVar1;
        int iVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        BattlePartyManager pBVar4;
        GameInfo pGVar5;
        Stage this_00;
        TableManager pTVar6;
        RealTimePvPManager this_01;
        bool bVar7;
        BattleRule this_02;
        TurnManager this_03;
        GameDefine.SuddenDeathStr GVar8;
        StageStr GStack_148;


        while (true)
        {
            bVar7 = false;

            if ((DKPPOLODFOJ) == (1))
            {
                iVar2 = -(1);
                DKPPOLODFOJ = iVar2;
                if (bVar7)
                {
                    yield return HNDLHAEMIJF;
                    continue;
                }
                else
                {
                    yield break;
                }
            }
            if ((DKPPOLODFOJ) != (0))
            {
                yield break;
            }
            this_02 = this;
            DKPPOLODFOJ = -(1);
            Flag.IsBattleStartTurn = true;
            pBVar4 = BattlePartyManager.Instance;
            pBVar4.ResetPawnInfoForAttack();
            pGVar5 = GameInfo.Instance;
            GStack_148 = pGVar5.CurrentStage;
            if ((GStack_148.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
            {
                this_00 = Stage.Instance;
                iVar2 = this_00.CurrentWaveIndex;
                if ((iVar2) < (1))
                {
                    this_03 = this_02.ECHLHPKPELI;
                    bVar7 = false;
                }
                else
                {
                    this_03 = this_02.ECHLHPKPELI;
                    bVar7 = true;
                }
            }
            else
            {
                this_03 = this_02.ECHLHPKPELI;
                bVar7 = false;
            }
            this_03.DecideTurn(true, false, bVar7);
            pBVar4 = BattlePartyManager.Instance;
            iVar2 = this_02.ECHLHPKPELI.GetCurrentTurnPartyUID();
            pBVar4.SetEnableTurnForward(iVar2);
            pGVar5 = GameInfo.Instance;
            GStack_148 = pGVar5.CurrentStage;
            if ((GStack_148.mBattle_mode) == ESTAGE_BATTLE_TYPE.SUDDEN_ATTACK)
            {
                pTVar6 = TableManager.Instance;
                GVar8 = pTVar6.GetSuddenDeath(1);
                pBVar1 = this_02.PMLCNDOBEOO;
                this_02.PMLCNDOBEOO.mIncreaseDamageRate = 0;
                this_02.CGOGJEPDEKF = GVar8.mActivate_timing;
                pBVar1.mStartActivateTurn = 0;
                pBVar1.mAccumulateInterval = 0;
                pTVar6 = TableManager.Instance;
                GVar8 = pTVar6.GetSuddenDeath(1);
                pBVar1.mStartActivateTurn = GVar8.mActivate_timing;
                pTVar6 = TableManager.Instance;
                GVar8 = pTVar6.GetSuddenDeath(1);
                this_02.PMLCNDOBEOO.mAccumulateInterval = GVar8.mAccumulate_interval;
                pTVar6 = TableManager.Instance;
                GVar8 = pTVar6.GetSuddenDeath(1);
                this_02.PMLCNDOBEOO.mIncreaseDamageRate = GVar8.mIncrease_damage_rate;
            }
            pGVar5 = GameInfo.Instance;
            GVar3 = pGVar5.GetStageType();
            if (GVar3 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
            {
                this_01 = RealTimePvPManager.Instance;
                this_01.StartTurnBattleRule();
            }
            this_02.GotoState(BattleRule.EBATTLE_RULE_STATE.ApplyKeepDamage);
            iVar2 = 1;
            bVar7 = true;
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = iVar2;
            if (bVar7)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public IEnumerator Story_Intro()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2;
        MainType OMFLOJFMKNO;
        bool uVar5;
        Stage pSVar7;
        BattleRule this_01;

        while (true)
        {
            this_01 = this;
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                uVar5 = this_01.AGIGKBCNFEH.Equals(EBATTLE_RULE_STATE.Story_Intro);
                if (!uVar5)
                {
                    yield break;
                }
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 2;
                yield return HNDLHAEMIJF; continue;
            }
            if ((DKPPOLODFOJ) != (0))
            {
                yield break;
            }
            DKPPOLODFOJ = -(1);
            pSVar7 = Stage.Instance;
            bVar1 = pSVar7.IsFirstDungeonEnter();
            if (bVar1)
            {
                OMFLOJFMKNO = Story.Enum.MainType.GameEnter;
            }
            else
            {
                pSVar7 = Stage.Instance;
                iVar2 = pSVar7.CurrentRoundIndex;
                if ((iVar2) == (1))
                {
                    OMFLOJFMKNO = Story.Enum.MainType.Round2_Enter;
                }
                else
                {
                    pSVar7 = Stage.Instance;
                    iVar2 = pSVar7.CurrentRoundIndex;
                    if ((iVar2) != (2))
                    {
                        this_01.OnRoundStartStoryEnd();
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                    OMFLOJFMKNO = Story.Enum.MainType.Round3_Enter;
                }
            }
            Story.Manager.Check(OMFLOJFMKNO, OnRoundStartStoryEnd);
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public IEnumerator StoryCheck_1()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar2;
        BattleRule this_00;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            this_00 = this;

            if (iVar1 == 2 || iVar1 == 3)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.StoryCheck_1)
                {
                    iVar2 = 3;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else
            {
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    this_00.Start_Story1();
                    HNDLHAEMIJF = null;
                    iVar2 = 2;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
                if ((iVar1) == (0))
                {
                    DKPPOLODFOJ = -(1);
                    if ((this_00) != (null))
                    {
                        this_00.CheckBattleEnd_Story1();
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }

    public IEnumerator StoryCheck_2()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar2;
        BattleRule this_00;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            this_00 = this;

            if (iVar1 == 2 || iVar1 == 3)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.StoryCheck_2)
                {
                    iVar2 = 3;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else
            {
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    this_00.Start_Story2();
                    HNDLHAEMIJF = null;
                    iVar2 = 2;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
                if ((iVar1) == (0))
                {
                    DKPPOLODFOJ = -(1);
                    if ((this_00) != (null))
                    {
                        this_00.CheckBattleEnd_Story2();
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }

    public IEnumerator StoryCheck_3()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar2;
        BattleRule this_00;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            this_00 = this;

            if (iVar1 == 2 || iVar1 == 3)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.StoryCheck_3)
                {
                    iVar2 = 3;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else
            {
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    this_00.Start_Story3();
                    HNDLHAEMIJF = null;
                    iVar2 = 2;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
                if ((iVar1) == (0))
                {
                    DKPPOLODFOJ = -(1);
                    if ((this_00) != (null))
                    {
                        this_00.CheckBattleEnd_Story3();
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }

    public IEnumerator StoryCheck_PreCheckWaitingCoolSkill()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar2;
        BattleRule this_00;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            this_00 = this;

            if (iVar1 == 2 || iVar1 == 3)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.StoryCheck_PreCheckWaitingCoolSkill)
                {
                    iVar2 = 3;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else
            {
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    this_00.Start_Story_PreCheckWaitingCoolSkill();
                    HNDLHAEMIJF = null;
                    iVar2 = 2;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
                if ((iVar1) == (0))
                {
                    DKPPOLODFOJ = -(1);
                    if ((this_00) != (null))
                    {
                        this_00.CheckBattleEnd_Story_PreCheckWaitingCoolSkill();
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }

    public IEnumerator StoryCheck_RoundEnd()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        BattleRule this_00;
        this_00 = this;

        while (true)
        {
            if (DKPPOLODFOJ == 1 || DKPPOLODFOJ == 2)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.StoryCheck_RoundEnd)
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
                    this_00.StartRoundEndStory();
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public IEnumerator StoryCheck_TurnEnd3()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar2;
        BattleRule this_00;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            this_00 = this;

            if (iVar1 == 2 || iVar1 == 3)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == EBATTLE_RULE_STATE.StoryCheck_TurnEnd3)
                {
                    iVar2 = 3;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else
            {
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    this_00.Start_Story_TurnEnd3();
                    HNDLHAEMIJF = null;
                    iVar2 = 2;
                    DKPPOLODFOJ = iVar2;
                    yield return HNDLHAEMIJF; continue;
                }
                if ((iVar1) == (0))
                {
                    DKPPOLODFOJ = -(1);
                    if ((this_00) != (null))
                    {
                        this_00.CheckBattleEnd_Story_TurnEnd3();
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }

    public IEnumerator TargetAction_ActiveSkillTarget_FinalHitSkill()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        bool bVar2;
        BattlePartyManager this_00;
        int iVar3;
        BattleRule this_01;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            bVar2 = false;
            if ((iVar1) == (2))
            {
                iVar3 = -(1);
            }
            else
            {
                if ((iVar1) == (1))
                {
                    this_01 = this;
                    DKPPOLODFOJ = -(1);
                    this_01.AKDHMIHJDJI.Clear();
                    this_00 = BattlePartyManager.Instance;
                    this_00.ResetAttackerUIDList_ThisTurn();
                    this_01.ActiveTargetFinalHitSkill();
                    this_01.GotoState(BattleRule.EBATTLE_RULE_STATE.TargetAction_Waiting_CounterAttack);
                    iVar3 = 2;
                }
                else
                {
                    if ((iVar1) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    iVar3 = 1;
                }
                bVar2 = true;
                HNDLHAEMIJF = null;
            }
            DKPPOLODFOJ = iVar3;
            if (bVar2)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public IEnumerator TargetAction_CounterAttackTarget_FinalHitSkill()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2;
        BattleRule this_00;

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
                this_00 = this;
                DKPPOLODFOJ = -(1);
                this_00.StartCounterAttackTarget_FinalHitSkill();
                this_00.GotoState(BattleRule.EBATTLE_RULE_STATE.ActivePassive_PreMissionCheck_2);
                iVar2 = 1;
                bVar1 = true;
                HNDLHAEMIJF = null;
            }
            DKPPOLODFOJ = iVar2;
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public IEnumerator TargetAction_Waiting_CounterAttack()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        BattlePartyManager this_00;
        BattlePawn this_01;
        BattlePawnStatus pBVar2;
        BattleRule this_02;

        while (true)
        {
            this_02 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                if ((this_02.AGIGKBCNFEH) == EBATTLE_RULE_STATE.TargetAction_Waiting_CounterAttack)
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                this_02.InitCounterAttackInfo();
                this_00 = BattlePartyManager.Instance;
                this_01 = this_00.GetPawnByUID(this_02.LHCDPIOFCHH, true);
                pBVar2 = this_01.GetStatus();
                iVar1 = pBVar2.GetHPValue_Current();
                if ((iVar1) < (1))
                {
                    this_02.JDOAANAGMON = true;
                    this_02.AKDHMIHJDJI.Clear();
                    this_02.NCHKHFJFABF.Clear();
                }
                iVar1 = this_02.AKDHMIHJDJI.Count;
                if ((0) < (iVar1))
                {
                    pBVar2 = this_01.GetStatus();
                    iVar1 = pBVar2.GetHPValue_Current();
                    if ((0) < (iVar1))
                    {
                        this_02.StartCounterAttack();
                        if ((this_02.AGIGKBCNFEH) == EBATTLE_RULE_STATE.TargetAction_Waiting_CounterAttack)
                        {
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 1;
                            yield return HNDLHAEMIJF; continue;
                        }
                        yield break;
                    }
                }
                this_02.InitCounterAttackInfo();
                this_02.GotoState(BattleRule.EBATTLE_RULE_STATE.TargetAction_CounterAttackTarget_FinalHitSkill);
            }
            yield break;
        }
    }

    public IEnumerator Waiting_ChangeTurnDirection()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar3;
        BattlePartyManager pBVar4;
        BattleRule this_00;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            this_00 = this;
            if ((iVar1) == (2))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((iVar1) != (1))
                {
                    if ((iVar1) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    pBVar4 = BattlePartyManager.Instance;
                    iVar3 = this_00.ECHLHPKPELI.GetCurrentTurnPartyUID();
                    pBVar4.EnableTurn(iVar3, (this_00.PHIPMAIELLC) != (false));
                    this_00.PHIPMAIELLC = false;
                    pBVar4 = BattlePartyManager.Instance;
                    iVar3 = this_00.ECHLHPKPELI.GetCurrentTurnPartyUID();
                    var unaff_x21 = pBVar4.GetPartyByUID(iVar3);
                    var pGVar3 = GameInfo.Instance;
                    var bVar1 = pGVar3.IsAutoBattle;
                    if (bVar1)
                    {
                        var GVar2 = unaff_x21.GetPartyType();
                        if (GVar2 != EPARTY_TYPE.USER && GVar2 != EPARTY_TYPE.ENEMY)
                        {
                            GVar2 = unaff_x21.GetPartyType();
                            if (!bVar1 && GVar2 == EPARTY_TYPE.ENEMY)
                            {
                                var pWVar6 = FBBLEOMADCM;
                                DKPPOLODFOJ = 1;
                                HNDLHAEMIJF = pWVar6;
                                yield return HNDLHAEMIJF; continue;
                            }
                            GotoState(EBATTLE_RULE_STATE.Decide);
                            if (AGIGKBCNFEH == EBATTLE_RULE_STATE.Waiting_ChangeTurnDirection)
                            {
                                DKPPOLODFOJ = 2;
                                HNDLHAEMIJF = null;
                                yield return HNDLHAEMIJF; continue;
                            }
                            yield break;
                        }
                        var pWVar5 = FBBLEOMADCM;
                        DKPPOLODFOJ = 1;
                        HNDLHAEMIJF = pWVar5;
                        yield return HNDLHAEMIJF; continue;
                    }
                    else
                    {
                        var GVar2 = unaff_x21.GetPartyType();
                        if (!bVar1 && GVar2 == EPARTY_TYPE.ENEMY)
                        {
                            var pWVar5 = FBBLEOMADCM;
                            DKPPOLODFOJ = 1;
                            HNDLHAEMIJF = pWVar5;
                            yield return HNDLHAEMIJF; continue;
                        }
                        GotoState(EBATTLE_RULE_STATE.Decide);
                        if (AGIGKBCNFEH == EBATTLE_RULE_STATE.Waiting_ChangeTurnDirection)
                        {
                            DKPPOLODFOJ = 2;
                            HNDLHAEMIJF = null;
                            yield return HNDLHAEMIJF; continue;
                        }
                    }
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                this_00.GotoState(BattleRule.EBATTLE_RULE_STATE.Decide);
            }
            if ((this_00.AGIGKBCNFEH) != EBATTLE_RULE_STATE.Waiting_ChangeTurnDirection)
            {
                yield break;
            }
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 2;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void Check_Continue_Prepare_WaitingCoolSkill()
    {
        int IDMNGAEOCBB;
        bool bVar1;
        int iVar2;
        BattlePartyManager pBVar3;
        BattlePawn this_00;
        BattleParty this_01;
        Dictionary<int, int> pDVar4;
        BattlePawnSkillStr GStack_e8;

        pBVar3 = BattlePartyManager.Instance;
        this_00 = pBVar3.GetPawnByUID(this.LHCDPIOFCHH, false);
        bVar1 = this_00.IsExistSkillPattern();
        if (bVar1)
        {
            iVar2 = this_00.GetCurrentSkillPattern();
            IDMNGAEOCBB = (iVar2) - (1);
            GStack_e8 = this_00.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            if (((0) < (GStack_e8.mWaitingCoolTime_Origin)) && ((GStack_e8.mIsContinuePrepareWaitingCoolSkill) != (false)))
            {
                this_00.SetCurrentActiveSkillIndex(IDMNGAEOCBB, false, false);
                pBVar3 = BattlePartyManager.Instance;
                iVar2 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
                this_01 = pBVar3.GetPartyByUID(iVar2);
                this_01.GotoState_Prepare_PatternAttack(this.LHCDPIOFCHH);
                this_00.SetNextCurrentSkillPatternIndex();
                pDVar4 = this.EJAANKGCLHA;
                iVar2 = this_00.GetUID();
                bVar1 = pDVar4.ContainsKey(iVar2);
                if (bVar1)
                {
                    return;
                }
                pDVar4 = this.EJAANKGCLHA;
                if ((this_00) != (null))
                {
                    iVar2 = this_00.GetUID();
                    if ((pDVar4) != (null))
                    {
                        pDVar4.Add(iVar2, IDMNGAEOCBB);
                        return;
                    }
                }
            }
        }
        this.GotoNextState_Continue_Prepare_WaitingCoolSkill();
        return;
    }

    public void CheckMission3_Story()
    {
        UI_Battle this_00;

        this_00 = UI_Battle.Instance;
        this_00.ShowMission();
        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.MissionCheck_3)
        {
            if ((this.LKMMLKABHEH) <= (0.0f))
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.StoryCheck_3);
                return;
            }
            this.MHGKEHIOKCN = EBATTLE_RULE_STATE.StoryCheck_3;
        }
        return;
    }

    public void CheckTurnStartPassivePawn()
    {
        int iVar1;
        BattlePartyManager this_00;
        BattleParty this_01;
        BattlePawn this_02;
        int IDMNGAEOCBB;
        List<int> this_03;

        this.EMBOANCFHAL.Clear();
        this_00 = BattlePartyManager.Instance;
        iVar1 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
        this_01 = this_00.GetPartyByUID(iVar1);
        IDMNGAEOCBB = 0;
        while (true)
        {
            iVar1 = this_01.GetMemberCount(false, false);
            if ((iVar1) <= (IDMNGAEOCBB))
            {
                return;
            }
            this_03 = this.EMBOANCFHAL;
            this_02 = this_01.GetMemberByIndex(IDMNGAEOCBB, false, false);
            if ((this_02) == (null))
            {
                break;
            }
            iVar1 = this_02.GetUID();
            this_03.Add(iVar1);
            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
        }
    }

    public void NotifyShowUIEnd()
    {
        BattlePartyManager this_00;

        this_00 = BattlePartyManager.Instance;
        this_00.PlayStoryGimmickIdle();
        if ((this.LKMMLKABHEH) <= (0.0f))
        {
            this.SetState(BattleRule.EBATTLE_RULE_STATE.ActivePassive_RoundStart);
            return;
        }
        this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.ActivePassive_RoundStart;
        return;
    }

    public void SetSkillReAct()
    {
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE KJOBEDEELDL;
        int FGGGBHAEMIN;
        int iVar1;
        int iVar2;
        int JAGFKANNONE;
        BattlePartyManager pBVar3;
        BattlePawn this_00;
        List<BattlePawn> this_01;
        RandomClass this_02;
        BattleParty this_03;
        Pawn this_04;
        EBATTLE_RULE_STATE BJEPGOLHPMH;
        Vector2 VVar4;
        BattlePawnSkillStr local_118;

        pBVar3 = BattlePartyManager.Instance;
        this_00 = pBVar3.GetPawnByUID(this.FDMIJBFFOMO, true);
        local_118 = this_00.GetNormalSkill(this.ILMFGJIKHDK, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        VVar4 = this_00.GetStandTile();
        KDKICOPMFKN = this_00.GetCurrentDirection();
        KJOBEDEELDL = this_00.GetPartyType();
        FGGGBHAEMIN = this_00.GetAttackRangeTableID();
        this_01 = BattleUtility.GetTargetListInRange(VVar4, KDKICOPMFKN, KJOBEDEELDL, FGGGBHAEMIN, false, local_118.mRangeTypeEnum, local_118.mTargetTypeEnum);
        iVar1 = this_01.Count;
        if ((iVar1) < (1))
        {
            this.FDMIJBFFOMO = 0;
            this.ILMFGJIKHDK = 0;
            if ((this.IEDLEDCBPCA) == EBATTLE_RULE_STATE.ActivePassive_TurnEnd1)
            {
                if ((0.0f) < (this.LKMMLKABHEH))
                {
                    this.MHGKEHIOKCN = EBATTLE_RULE_STATE.ActivePassive_TurnEnd2;
                    return;
                }
                BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd2;
            }
            else
            {
                if ((this.IEDLEDCBPCA) != EBATTLE_RULE_STATE.Check_SkillReAct)
                {
                    return;
                }
                if ((0.0f) < (this.LKMMLKABHEH))
                {
                    this.MHGKEHIOKCN = EBATTLE_RULE_STATE.Check_RemainAP;
                    return;
                }
                BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Check_RemainAP;
            }
            this.SetState(BJEPGOLHPMH);
            return;
        }
        this_02 = RandomClass.Instance;
        iVar1 = this_01.Count;
        iVar1 = this_02.Random_BaseInt(0, iVar1, true);
        pBVar3 = BattlePartyManager.Instance;
        if ((this_00) != (null))
        {
            iVar2 = this_00.GetPartyUID();
            this_03 = pBVar3.GetPartyByUID(iVar2);
            this_00.Reset_Attack_EachTurn();
            this_03.ResetCoopInfo();
            pBVar3 = BattlePartyManager.Instance;
            if ((pBVar3) != (null))
            {
                pBVar3.SelectSkill(this_03, this.FDMIJBFFOMO, this.ILMFGJIKHDK, false, true, true);
                pBVar3 = BattlePartyManager.Instance;
                iVar2 = this.FDMIJBFFOMO;
                this_04 = this_01[iVar1];
                if ((this_04) != (null))
                {
                    JAGFKANNONE = this_04.GetUID();
                    iVar1 = this.ILMFGJIKHDK;
                    var local_118_1 = new Vector2(-1, -1);
                    if ((pBVar3) != (null))
                    {
                        pBVar3.NotifyBattleDecideEnd(this_03, iVar2, JAGFKANNONE, iVar1, local_118_1, false, true, true);
                        return;
                    }
                }
            }
        }
    }

    public void CheckBattleEnd_Story_TurnEnd3()
    {
        EBATTLE_RESULT_TYPE GVar1;
        DungeonClearMissionManager this_00;
        DungeonRankMissionManager this_01;

        this_00 = DungeonClearMissionManager.Instance;
        GVar1 = this_00.CheckClearMissions();
        this.GCHBFFMDEMN = GVar1;
        this_01 = DungeonRankMissionManager.Instance;
        this_01.CheckRankMissions();
        return;
    }

    public void CheckKeepDamagePawn()
    {
        bool bVar1;
        int iVar2;
        int item;
        BattlePartyManager this_00;
        BattleParty this_01;
        BattlePawn this_02;
        int IDMNGAEOCBB;
        List<int> this_03;

        this.DNGIEMJLEHP.Clear();
        this.PJLJPKFJCCI.Clear();
        this_00 = BattlePartyManager.Instance;
        iVar2 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
        this_01 = this_00.GetPartyByUID(iVar2);
        iVar2 = this_01.GetMemberCount(false, false);
        if ((0) < (iVar2))
        {
            IDMNGAEOCBB = 0;
            do
            {
                this_02 = this_01.GetMemberByIndex(IDMNGAEOCBB, false, false);
                bVar1 = this_02.IsAppliedSpell(GameDefine.ESPELL_TYPE.KEEP_DAMAGE, false);
                if (bVar1)
                {
                    this_03 = this.DNGIEMJLEHP;
                    item = this_02.GetUID();
                    this_03.Add(item);
                }
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            } while ((iVar2) != (IDMNGAEOCBB));
        }
        return;
    }

    public void CheckTurnOver()
    {
        bool bVar1;
        UI_Battle this_00;

        bVar1 = this.ECHLHPKPELI.IsOverTurnLimit();
        if (!(bVar1))
        {
            this.NotifyEndDirection_TurnOverUI();
            return;
        }
        this_00 = UI_Battle.Instance;
        this_00.ShowTurnOver();
        return;
    }

    public void InnerEndTurn()
    {
        int PHNKEIKDGBI;
        BattlePartyManager this_00;

        this_00 = BattlePartyManager.Instance;
        PHNKEIKDGBI = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
        this_00.NotifyEndTurn(PHNKEIKDGBI);
        this.PHIPMAIELLC = false;
        if ((this.LKMMLKABHEH) <= (0.0f))
        {
            this.SetState(BattleRule.EBATTLE_RULE_STATE.EnableTurn);
            return;
        }
        this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.EnableTurn;
        return;
    }

    public void StartPassiveSkill_PreMissionCheck_1()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        Pawn pPVar3;
        BattlePawn this_02;
        int iVar4;
        List<int> pLVar5;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetCurrentRoundAllPawnList(true);
        iVar4 = 0;
        while (true)
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (iVar4))
            {
                break;
            }
            pLVar5 = this.OOGLCKFLPAG;
            pPVar3 = this_01[iVar4];
            iVar2 = pPVar3.GetUID();
            bVar1 = pLVar5.Contains(iVar2);
            if (!(bVar1))
            {
                pLVar5 = this.OOGLCKFLPAG;
                pPVar3 = this_01[iVar4];
                iVar2 = pPVar3.GetUID();
                pLVar5.Add(iVar2);
            }
            iVar4 = (iVar4) + (1);
        }
        iVar4 = 0;
        while (true)
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (iVar4))
            {
                return;
            }
            this_02 = this_01[iVar4];
            if ((this_02) == (null))
            {
                break;
            }
            this_02.ActivatePassiveSkill_PreMissionCheck_1();
            iVar4 = (iVar4) + (1);
        }
    }

    public void StartPassiveSkill_PreMissionCheck_3()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        Pawn pPVar3;
        BattlePawn this_02;
        int iVar4;
        List<int> pLVar5;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetCurrentRoundAllPawnList(true);
        iVar4 = 0;
        while (true)
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (iVar4))
            {
                break;
            }
            pLVar5 = this.JDDEJMHAMBN;
            pPVar3 = this_01[iVar4];
            iVar2 = pPVar3.GetUID();
            bVar1 = pLVar5.Contains(iVar2);
            if (!(bVar1))
            {
                pLVar5 = this.JDDEJMHAMBN;
                pPVar3 = this_01[iVar4];
                iVar2 = pPVar3.GetUID();
                pLVar5.Add(iVar2);
            }
            iVar4 = (iVar4) + (1);
        }
        iVar4 = 0;
        while (true)
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (iVar4))
            {
                return;
            }
            this_02 = this_01[iVar4];
            if ((this_02) == (null))
            {
                break;
            }
            this_02.ActivatePassiveSkill_PreMissionCheck_3();
            iVar4 = (iVar4) + (1);
        }
    }

    public void StartPassiveSkill_TurnEnd2()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        BattlePartyManager this_00;
        BattleParty this_01;
        BattlePawn this_02;
        int IDMNGAEOCBB;
        List<int> pLVar4;

        this_00 = BattlePartyManager.Instance;
        iVar2 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
        this_01 = this_00.GetPartyByUID(iVar2);
        if ((this_01) != (null))
        {
            iVar2 = this_01.GetMemberCount(false, false);
            if ((iVar2) < (1))
            {
                iVar2 = this.JCEGFDOBAAL.Count;
                if ((iVar2) < (1))
                {
                    if ((this.LKMMLKABHEH) <= (0.0f))
                    {
                        this.SetState(BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd3);
                        return;
                    }
                    this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd3;
                }
            }
            else
            {
                IDMNGAEOCBB = 0;
                do
                {
                    this_02 = this_01.GetMemberByIndex(IDMNGAEOCBB, false, false);
                    pLVar4 = this.JCEGFDOBAAL;
                    iVar3 = this_02.GetUID();
                    bVar1 = pLVar4.Contains(iVar3);
                    if (!(bVar1))
                    {
                        pLVar4 = this.JCEGFDOBAAL;
                        iVar3 = this_02.GetUID();
                        pLVar4.Add(iVar3);
                    }
                    this_02.ActivatePassiveSkill_TurnEnd_2();
                    IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                } while ((iVar2) != (IDMNGAEOCBB));
            }
            return;
        }
    }

    public void StartPassiveSkill_TurnEnd4()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        BattlePartyManager this_00;
        BattleParty this_01;
        BattlePawn this_02;
        int IDMNGAEOCBB;
        List<int> pLVar4;

        this_00 = BattlePartyManager.Instance;
        iVar2 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
        this_01 = this_00.GetPartyByUID(iVar2);
        if ((this_01) != (null))
        {
            iVar2 = this_01.GetMemberCount(false, false);
            if ((iVar2) < (1))
            {
                iVar2 = this.JGGACKEACGB.Count;
                if ((iVar2) < (1))
                {
                    if ((this.LKMMLKABHEH) <= (0.0f))
                    {
                        this.SetState(BattleRule.EBATTLE_RULE_STATE.ActivePassive_PreMissionCheck_3);
                        return;
                    }
                    this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.ActivePassive_PreMissionCheck_3;
                }
            }
            else
            {
                IDMNGAEOCBB = 0;
                do
                {
                    this_02 = this_01.GetMemberByIndex(IDMNGAEOCBB, false, false);
                    pLVar4 = this.JGGACKEACGB;
                    iVar3 = this_02.GetUID();
                    bVar1 = pLVar4.Contains(iVar3);
                    if (!(bVar1))
                    {
                        pLVar4 = this.JGGACKEACGB;
                        iVar3 = this_02.GetUID();
                        pLVar4.Add(iVar3);
                    }
                    this_02.ActivatePassiveSkill_TurnEnd_4();
                    IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                } while ((iVar2) != (IDMNGAEOCBB));
            }
            return;
        }
    }

    public void Start_Story_TurnEnd3()
    {
        EBATTLE_RULE_STATE iVar1;
        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.StoryCheck_TurnEnd3)
        {
            if (this.GCHBFFMDEMN == EBATTLE_RESULT_TYPE.SUCCESS || this.GCHBFFMDEMN == EBATTLE_RESULT_TYPE.FAIL)
            {
                if ((this.LKMMLKABHEH) <= (0.0f))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.Check_EndRound);
                    return;
                }
                iVar1 = BattleRule.EBATTLE_RULE_STATE.Check_EndRound;
            }
            else
            {
                if ((this.LKMMLKABHEH) <= (0.0f))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.Reduce_SpellKeepTurn);
                    return;
                }
                iVar1 = BattleRule.EBATTLE_RULE_STATE.Reduce_SpellKeepTurn;
            }
            this.MHGKEHIOKCN = iVar1;
        }
        return;
    }

    public void StartPassive_ReachedDestination()
    {
        int iVar1;
        BattlePawn this_00;
        int index;

        iVar1 = this.OBKAPKOJMKJ.Count;
        if ((iVar1) < (1))
        {
            if ((this.LKMMLKABHEH) <= (0.0f))
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.Check_SkillReAct);
                return;
            }
            this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.Check_SkillReAct;
        }
        else
        {
            index = 0;
            while (true)
            {
                iVar1 = this.OBKAPKOJMKJ.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                this_00 = this.OBKAPKOJMKJ[index];
                this_00.ActivatePassiveSkill_TakeTile();
                index = (index) + (1);
            }
        }
        return;
    }

    public void CheckBattleEnd_Story2()
    {
        EBATTLE_RESULT_TYPE GVar1;
        DungeonClearMissionManager this_00;
        DungeonRankMissionManager this_01;

        this_00 = DungeonClearMissionManager.Instance;
        GVar1 = this_00.CheckClearMissions();
        this.GCHBFFMDEMN = GVar1;
        this_01 = DungeonRankMissionManager.Instance;
        this_01.CheckRankMissions();
        return;
    }

    public void StartReduceSkillCoolTime()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager this_00;
        BattleParty this_01;
        BattlePawn this_02;
        List<int> this_03;
        int IDMNGAEOCBB;
        Dictionary<int, List<int>> pDVar3;

        this_00 = BattlePartyManager.Instance;
        iVar2 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
        this_01 = this_00.GetPartyByUID(iVar2);
        IDMNGAEOCBB = 0;
        while (true)
        {
            iVar2 = this_01.GetMemberCount(false, false);
            if ((iVar2) <= (IDMNGAEOCBB))
            {
                return;
            }
            this_02 = this_01.GetMemberByIndex(IDMNGAEOCBB, false, false);
            pDVar3 = this.AJPOHJNGPPB;
            if ((this_02) == (null))
            {
                break;
            }
            iVar2 = this_02.GetUID();
            bVar1 = pDVar3.ContainsKey(iVar2);
            if (bVar1)
            {
                pDVar3 = this.AJPOHJNGPPB;
                iVar2 = this_02.GetUID();
                this_03 = pDVar3[iVar2];
            }
            else
            {
                this_03 = new();
            }
            this_02.ReduceSkillCoolTime(this_03);
            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
        }
    }

    public void CheckContinue()
    {
        EBATTLE_RESULT_TYPE iVar1;
        bool bVar3;
        TableManager this_01;
        GameInfo pGVar4;
        ReplayManager pRVar5;
        IEnumerator routine;
        UIManager this_02;
        UI_Popup_Continue this_03;
        ChapterStr GStack_1d0;
        StageStr GStack_148;

        if ((this.PEJNOEKIKNE) != EBATTLE_RESULT_TYPE.NONE)
        {
            this.GCHBFFMDEMN = this.PEJNOEKIKNE;
        }
        iVar1 = this.GCHBFFMDEMN;
        if ((iVar1) != EBATTLE_RESULT_TYPE.DRAW)
        {
            if ((iVar1) == EBATTLE_RESULT_TYPE.FAIL)
            {
                this_01 = TableManager.Instance;
                pGVar4 = GameInfo.Instance;
                GStack_148 = pGVar4.CurrentStage;
                GStack_1d0 = this_01.GetChapter_1(GStack_148.mChapter_id);
                if ((this.PEJNOEKIKNE) != EBATTLE_RESULT_TYPE.FAIL)
                {
                    pGVar4 = GameInfo.Instance;
                    var GStack_148_1 = pGVar4.CurrentChapter;
                    if ((0) < (GStack_148_1.mContinueLimitCount))
                    {
                        pGVar4 = GameInfo.Instance;
                        GStack_148_1 = pGVar4.CurrentChapter;
                        if ((this.DOHMDCDJPIH) < (GStack_148_1.mContinueLimitCount))
                        {
                            bVar3 = EditorGameOption.IsReplayMode;
                            if (!(bVar3))
                            {
                                this_02 = UIManager.Instance;
                                this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Continue) as UI_Popup_Continue;
                                // first arg binds GStack_1d0 as chapter
                                this_03.Init(() =>
                                {
                                    int iVar1;
                                    UserInfo this_00;
                                    CommonMessageBox this_01;
                                    TableManager this_02;
                                    string NIALLLEJJJA;
                                    NetworkManager this_04;
                                    HttpData_DungeonContinue BMNGCPCMGPJ;
                                    string AACDGMKJPIM;

                                    this_00 = UserInfo.Instance;
                                    iVar1 = this_00.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.ELYON);
                                    if ((GStack_1d0.mContinuePrice) <= (iVar1))
                                    {
                                        this_04 = NetworkManager.Instance;
                                        BMNGCPCMGPJ = new();
                                        this_04.SendPacket<HttpData_DungeonContinue>(BMNGCPCMGPJ, Receive_DugoneContinue, true);
                                        return;
                                    }
                                    this_01 = CommonMessageBox.Instance;
                                    this_02 = TableManager.Instance;
                                    NIALLLEJJJA = this_02.GetDescription("common_msg0054");
                                    AACDGMKJPIM = String.Empty;
                                    this_01.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (HAIGDEJKPGC) =>
                                    {
                                        if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                                        {
                                            HiveV4Info.LoadIapV4ShopInfoInHive(
                                                () =>
                                                {
                                                    UIManager this_00;
                                                    UI_Shop_EaseShop_Popup this_01;

                                                    this_00 = UIManager.Instance;
                                                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Shop_EaseShop_Popup) as UI_Shop_EaseShop_Popup;
                                                    this_01.Set(GameDefine.Shop_Tab_Tmp.Goods, onFinish_EashShop);
                                                    return;
                                                }, 
                                                () =>
                                                {
                                                    CommonMessageBox this_00;
                                                    TableManager pTVar1;
                                                    string NIALLLEJJJA;
                                                    string AHFAENKFOJE;
                                                    string AACDGMKJPIM;

                                                    this_00 = CommonMessageBox.Instance;
                                                    pTVar1 = TableManager.Instance;
                                                    NIALLLEJJJA = pTVar1.GetDescription("shop0052");
                                                    AACDGMKJPIM = String.Empty;
                                                    pTVar1 = TableManager.Instance;
                                                    AHFAENKFOJE = pTVar1.GetDescription("common0003");
                                                    this_00.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, null);
                                                    return;
                                                }
                                            );
                                            return;
                                        }
                                        return;
                                    });
                                    return;
                                }, () =>
                                {
                                    if ((this.LKMMLKABHEH) <= (0.0))
                                    {
                                        this.SetState(BattleRule.EBATTLE_RULE_STATE.StoryCheck_RoundEnd);
                                        return;
                                    }
                                    this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.StoryCheck_RoundEnd;
                                    return;
                                });
                                return;
                            }
                            pRVar5 = ReplayManager.Instance;
                            bVar3 = pRVar5.GetBattleContinue();
                            if (bVar3)
                            {
                                routine = this.ContinueOK();
                                this.StartCoroutine(routine);
                                pRVar5 = ReplayManager.Instance;
                                if ((pRVar5) != (null))
                                {
                                    pRVar5.ResetBattleContinue();
                                    return;
                                }
                            }
                        }
                    }
                }
                if ((this.LKMMLKABHEH) <= (0.0f))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.StoryCheck_RoundEnd);
                    return;
                }
                this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.StoryCheck_RoundEnd;
                return;
            }
            if ((iVar1) != EBATTLE_RESULT_TYPE.SUCCESS)
            {
                return;
            }
        }
        if ((this.LKMMLKABHEH) <= (0.0f))
        {
            this.SetState(BattleRule.EBATTLE_RULE_STATE.StoryCheck_RoundEnd);
            return;
        }
        this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.StoryCheck_RoundEnd;
        return;
    }

    private void onFinish_EashShop()
    {
        throw new NotImplementedException();
    }

    public void Receive_DugoneContinue(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar1;
        int iVar2;
        UIManager this_00;
        object value;
        IEnumerator routine;
        ReplayManager this_01;
        TCPRealTimePVPData_BattleContinue this_02;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Continue);
        if ((GDCDAPAAKAG) != (null))
        {
            bVar1 = GDCDAPAAKAG.ContainsKey("dungeon_continue_count");
            if (bVar1)
            {
                value = GDCDAPAAKAG["dungeon_continue_count"];
                iVar2 = Convert.ToInt32(value);
                this.DOHMDCDJPIH = iVar2;
                routine = this.ContinueOK();
                this.StartCoroutine(routine);
                this_01 = ReplayManager.Instance;
                this_02 = new();
                this_01.AddReplayBuffer(this_02);
                return;
            }
        }
        LogClass.DebugLogWarning("ë??ì ? ì»¨í?°ë?´ ì??ë²?ì??ì?? ë°?ì?? ê²°ê³¼ í?¨í?· ë?°ì?´í?°ê°? ì??ì??", null);
        if ((this.LKMMLKABHEH) <= (0.0f))
        {
            this.SetState(EBATTLE_RULE_STATE.StoryCheck_RoundEnd);
            return;
        }
        this.MHGKEHIOKCN = EBATTLE_RULE_STATE.StoryCheck_RoundEnd;
        return;
    }

    public void ActiveTargetFinalHitSkill()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager pBVar3;
        BattlePawn pBVar4;
        BattlePawnStatus this_00;
        int index;
        BattlePawnSkillStr GStack_108;

        pBVar3 = BattlePartyManager.Instance;
        pBVar4 = pBVar3.GetPawnByUID(this.LHCDPIOFCHH, true);
        bVar1 = this.BHNMCGHAKCF.ContainsKey(this.LHCDPIOFCHH);
        if (bVar1)
        {
            iVar2 = this.BHNMCGHAKCF[this.LHCDPIOFCHH];
        }
        else
        {
            iVar2 = this.GGEBJLBMPCG;
        }
        GStack_108 = pBVar4.GetNormalSkill(iVar2, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        index = 0;
        while (true)
        {
            iVar2 = this.LIMCOEJMNKO.Count;
            if ((iVar2) <= (index))
            {
                this.ResetChargingCanceledPawnList();
                return;
            }
            pBVar3 = BattlePartyManager.Instance;
            iVar2 = this.LIMCOEJMNKO[index];
            pBVar4 = pBVar3.GetPawnByUID(iVar2, false);
            if ((pBVar4) == (null))
            {
                break;
            }
            this_00 = pBVar4.GetStatus();
            iVar2 = this_00.GetHPValue_Current();
            if ((0) < (iVar2))
            {
                pBVar4.ActivatePassiveSkill_EachHit(true, this.LHCDPIOFCHH, this.GGEBJLBMPCG, (GStack_108.mTotalHitValue) + (-(1)), null, null);
            }
            index = (index) + (1);
        }
    }

    public void CheckActionEndPawnList_ReduceSpellKeepTurn()
    {
        int iVar1;

        iVar1 = this.JAJMEJJDNKL.Count;
        if (((iVar1) < (1)) && ((this.PPKDFNHHANK) == (false)))
        {
            if ((this.LKMMLKABHEH) <= (0.0))
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd4);
                return;
            }
            this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd4;
        }
        return;
    }

    public void CheckBattleEnd_Story_PreCheckWaitingCoolSkill()
    {
        EBATTLE_RESULT_TYPE GVar1;
        DungeonClearMissionManager this_00;
        DungeonRankMissionManager this_01;

        this_00 = DungeonClearMissionManager.Instance;
        GVar1 = this_00.CheckClearMissions();
        this.GCHBFFMDEMN = GVar1;
        this_01 = DungeonRankMissionManager.Instance;
        this_01.CheckRankMissions();
        return;
    }

    public void CheckBattleEnd_Story1()
    {
        EBATTLE_RESULT_TYPE GVar1;
        DungeonClearMissionManager this_00;
        DungeonRankMissionManager this_01;

        this_00 = DungeonClearMissionManager.Instance;
        GVar1 = this_00.CheckClearMissions();
        this.GCHBFFMDEMN = GVar1;
        this_01 = DungeonRankMissionManager.Instance;
        this_01.CheckRankMissions();
        return;
    }

    public void CheckBattleEnd_Story3()
    {
        EBATTLE_RESULT_TYPE GVar1;
        DungeonClearMissionManager this_00;
        DungeonRankMissionManager this_01;

        this_00 = DungeonClearMissionManager.Instance;
        GVar1 = this_00.CheckClearMissions();
        this.GCHBFFMDEMN = GVar1;
        this_01 = DungeonRankMissionManager.Instance;
        this_01.CheckRankMissions();
        return;
    }

    public void CheckDamagedTargetPartyPassive()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        BattlePartyManager pBVar4;
        BattlePawn pBVar5;
        BattleParty pBVar6;
        Stage this_00;
        List<int> pLVar7;
        List<BattleParty> this_01;
        List<int> this_02;
        EBATTLE_RULE_STATE BJEPGOLHPMH;
        int iVar8;
        int IDMNGAEOCBB;
        float fVar9;

        if ((this.MKPDKJCAFDK) < (1))
        {
            iVar2 = this.JOLNDLDHEEJ.Count;
            if ((0) < (iVar2))
            {
                iVar2 = this.JOLNDLDHEEJ.Count;
                if ((iVar2) < (1))
                {
                    return;
                }
                iVar8 = this.MKPDKJCAFDK;
                iVar2 = this.JOLNDLDHEEJ.Count;
                if ((iVar8) < (iVar2))
                {
                    pBVar4 = BattlePartyManager.Instance;
                    iVar2 = this.JOLNDLDHEEJ[this.MKPDKJCAFDK];
                    pBVar5 = pBVar4.GetPawnByUID(iVar2, false);
                    pBVar4 = BattlePartyManager.Instance;
                    iVar2 = pBVar5.GetPartyUID();
                    pBVar6 = pBVar4.GetPartyByUID(iVar2);
                    pBVar6.ResetCoopInfo();
                    this.MKPDKJCAFDK = (this.MKPDKJCAFDK) + (1);
                    bVar1 = pBVar5.ActivatePassiveSkill_DamagedTargetParty();
                    if (bVar1)
                    {
                        return;
                    }
                    if ((this.LKMMLKABHEH) <= (0.0))
                    {
                        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ApplyPassive_DamagedTargetParty;
                        this.SetState(BJEPGOLHPMH);
                        return;
                    }
                    iVar2 = 0x1c;
                    this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                    return;
                }
                this.MKPDKJCAFDK = 0;
                this.JOLNDLDHEEJ.Clear();
                fVar9 = this.LKMMLKABHEH;
                this.EAOKCDJLPOO = 0;
                if ((fVar9) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.StoryCheck_2;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                iVar2 = 0x1d;
                this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                return;
            }
            pBVar4 = BattlePartyManager.Instance;
            this_00 = Stage.Instance;
            iVar2 = this_00.CurrentRoundIndex;
            pLVar7 = pBVar4.GetPartyUIDListByRound(iVar2);
            this_01 = new();
            iVar8 = 0;
            while (true)
            {
                iVar2 = pLVar7.Count;
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                iVar2 = pLVar7[iVar8];
                iVar3 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
                if ((iVar2) != (iVar3))
                {
                    pBVar4 = BattlePartyManager.Instance;
                    iVar2 = pLVar7[iVar8];
                    pBVar6 = pBVar4.GetPartyByUID(iVar2);
                    this_02 = pBVar6.GetAttackToMyParty_AttackerUIDList_CurrentTurn();
                    iVar2 = this_02.Count;
                    if ((0) < (iVar2))
                    {
                        this_01.Add(pBVar6);
                    }
                }
                iVar8 = (iVar8) + (1);
            }
            iVar2 = this_01.Count;
            if ((0) < (iVar2))
            {
                iVar8 = 0;
                while (true)
                {
                    iVar2 = this_01.Count;
                    if ((iVar2) <= (iVar8))
                    {
                        break;
                    }
                    pBVar6 = this_01[iVar8];
                    iVar2 = pBVar6.GetMemberCount(false, false);
                    if ((0) < (iVar2))
                    {
                        IDMNGAEOCBB = 0;
                        do
                        {
                            pBVar6 = this_01[iVar8];
                            pBVar5 = pBVar6.GetMemberByIndex(IDMNGAEOCBB, false, false);
                            pLVar7 = this.JOLNDLDHEEJ;
                            iVar3 = pBVar5.GetUID();
                            bVar1 = pLVar7.Contains(iVar3);
                            if (!(bVar1))
                            {
                                pLVar7 = this.JOLNDLDHEEJ;
                                iVar3 = pBVar5.GetUID();
                                pLVar7.Add(iVar3);
                            }
                            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                        } while ((iVar2) != (IDMNGAEOCBB));
                    }
                    iVar8 = (iVar8) + (1);
                }
                iVar2 = this.JOLNDLDHEEJ.Count;
                if ((0) < (iVar2))
                {
                    this.EAOKCDJLPOO = EBATTLE_RULE_STATE.ApplyPassive_DamagedTargetParty;
                    iVar2 = this.JOLNDLDHEEJ.Count;
                    if ((iVar2) < (1))
                    {
                        return;
                    }
                    iVar8 = this.MKPDKJCAFDK;
                    iVar2 = this.JOLNDLDHEEJ.Count;
                    if ((iVar8) < (iVar2))
                    {
                        pBVar4 = BattlePartyManager.Instance;
                        iVar2 = this.JOLNDLDHEEJ[this.MKPDKJCAFDK];
                        pBVar5 = pBVar4.GetPawnByUID(iVar2, false);
                        pBVar4 = BattlePartyManager.Instance;
                        iVar2 = pBVar5.GetPartyUID();
                        pBVar6 = pBVar4.GetPartyByUID(iVar2);
                        pBVar6.ResetCoopInfo();
                        this.MKPDKJCAFDK = (this.MKPDKJCAFDK) + (1);
                        bVar1 = pBVar5.ActivatePassiveSkill_DamagedTargetParty();
                        if (bVar1)
                        {
                            return;
                        }
                        if ((this.LKMMLKABHEH) <= (0.0))
                        {
                            BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ApplyPassive_DamagedTargetParty;
                            this.SetState(BJEPGOLHPMH);
                            return;
                        }
                        iVar2 = 0x1c;
                        this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                        return;
                    }
                    this.MKPDKJCAFDK = 0;
                    this.JOLNDLDHEEJ.Clear();
                    fVar9 = this.LKMMLKABHEH;
                    this.EAOKCDJLPOO = 0;
                    if ((fVar9) <= (0.0))
                    {
                        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.StoryCheck_2;
                        this.SetState(BJEPGOLHPMH);
                        return;
                    }
                    iVar2 = 0x1d;
                    this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                    return;
                }
            }
            fVar9 = this.LKMMLKABHEH;
        }
        else
        {
            iVar2 = this.JOLNDLDHEEJ.Count;
            if ((iVar2) < (1))
            {
                return;
            }
            iVar8 = this.MKPDKJCAFDK;
            iVar2 = this.JOLNDLDHEEJ.Count;
            if ((iVar8) < (iVar2))
            {
                pBVar4 = BattlePartyManager.Instance;
                iVar2 = this.JOLNDLDHEEJ[this.MKPDKJCAFDK];
                pBVar5 = pBVar4.GetPawnByUID(iVar2, false);
                pBVar4 = BattlePartyManager.Instance;
                iVar2 = pBVar5.GetPartyUID();
                pBVar6 = pBVar4.GetPartyByUID(iVar2);
                pBVar6.ResetCoopInfo();
                this.MKPDKJCAFDK = (this.MKPDKJCAFDK) + (1);
                bVar1 = pBVar5.ActivatePassiveSkill_DamagedTargetParty();
                if (bVar1)
                {
                    return;
                }
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ApplyPassive_DamagedTargetParty;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                iVar2 = 0x1c;
                this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                return;
            }
            this.MKPDKJCAFDK = 0;
            this.JOLNDLDHEEJ.Clear();
            fVar9 = this.LKMMLKABHEH;
            this.EAOKCDJLPOO = 0;
        }
        if ((fVar9) <= (0.0))
        {
            BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.StoryCheck_2;
            this.SetState(BJEPGOLHPMH);
            return;
        }
        iVar2 = 0x1d;
        this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
        return;
    }

    public void CheckKeepHealPawn()
    {
        int iVar1;
        int item;
        BattlePartyManager this_00;
        BattleParty this_01;
        BattlePawn this_02;
        int IDMNGAEOCBB;
        List<int> this_03;

        this.IEIKOMEPBEG.Clear();
        this.OJJJLMKCABA.Clear();
        this_00 = BattlePartyManager.Instance;
        iVar1 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
        this_01 = this_00.GetPartyByUID(iVar1);
        iVar1 = this_01.GetMemberCount(false, false);
        if ((0) < (iVar1))
        {
            IDMNGAEOCBB = 0;
            do
            {
                this_03 = this.IEIKOMEPBEG;
                this_02 = this_01.GetMemberByIndex(IDMNGAEOCBB, false, false);
                item = this_02.GetUID();
                this_03.Add(item);
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            } while ((iVar1) != (IDMNGAEOCBB));
        }
        return;
    }

    public void CheckMission1_Story()
    {
        UI_Battle this_00;

        this_00 = UI_Battle.Instance;
        this_00.ShowMission();
        if ((this.AGIGKBCNFEH) == BattleRule.EBATTLE_RULE_STATE.MissionCheck_1)
        {
            if ((this.LKMMLKABHEH) <= (0.0))
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.StoryCheck_1);
                return;
            }
            this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.StoryCheck_1;
        }
        return;
    }

    public void CheckMission2_Story()
    {
        UI_Battle this_00;

        this_00 = UI_Battle.Instance;
        this_00.ShowMission();
        this.NotifyStoryEnd_Mission2();
        return;
    }

    public void CheckMission4_Story()
    {
        EBATTLE_RESULT_TYPE GVar1;
        DungeonClearMissionManager this_00;
        DungeonRankMissionManager this_01;
        UI_Battle this_02;

        this_00 = DungeonClearMissionManager.Instance;
        GVar1 = this_00.CheckClearMissions();
        this.GCHBFFMDEMN = GVar1;
        this_01 = DungeonRankMissionManager.Instance;
        this_01.CheckRankMissions();
        this_02 = UI_Battle.Instance;
        this_02.ShowMission();
        this.NotifyStoryEnd_Mission4();
        return;
    }

    public void CheckMoveToPosPawn()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        BattlePawnStatus this_02;
        BattlePawn pBVar3;
        Pawn this_03;
        object[] args;
        string message;
        int iVar8;
        int index;
        int iVar9;
        float uVar11;
        Vector2 VVar12;
        int local_48;
        int local_44;
        float uVar10;

        this.BGKHDLOIEOJ = false;
        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(this.LHCDPIOFCHH, false);
        this_02 = this_01.GetStatus();
        iVar2 = this_02.GetHPValue_Current();
        if ((iVar2) < (1))
        {
            this.BGKHDLOIEOJ = true;
            if ((this.JDOAANAGMON) == (false))
            {
                iVar2 = this.AKDHMIHJDJI.Count;
                iVar8 = this.PJDAGPPLHJB;
                iVar9 = (iVar8) + (-(1));
                if ((iVar9) < (iVar2))
                {
                    if ((-(1)) < (iVar9))
                    {
                        index = 0;
                        do
                        {
                            pBVar3 = this.AKDHMIHJDJI[index];
                            if ((index) == (iVar9))
                            {
                                VVar12 = this_01.GetStandTile();
                                uVar11 = VVar12.y;
                                uVar10 = (VVar12.x);
                                bVar1 = true;
                            }
                            else
                            {
                                uVar10 = 0;
                                uVar11 = 0;
                                bVar1 = false;
                            }
                            VVar12.x = uVar10;
                            VVar12.y = uVar11;
                            pBVar3.GotoState_CounterAttackRemainMove(bVar1, VVar12);
                            iVar8 = this.PJDAGPPLHJB;
                            index = (index) + (1);
                            iVar9 = (iVar8) + (-(1));
                        } while ((index) <= (iVar9));
                    }
                    while (true)
                    {
                        iVar2 = this.AKDHMIHJDJI.Count;
                        if ((iVar2) <= (iVar8))
                        {
                            return;
                        }
                        this_03 = this.AKDHMIHJDJI[iVar8];
                        if ((this_03) == (null))
                        {
                            break;
                        }
                        iVar2 = this_03.GetUID();
                        this.NotifyMoveEnd_CounterAttaker(iVar2);
                        iVar8 = (iVar8) + (1);
                    }
                }
                args = new object[4];
                args[0] = "�?격 �?��?��?� �??�?�, mCounterAttackerList.Count: ";
                if ((this.AKDHMIHJDJI) != (null))
                {
                    local_44 = this.AKDHMIHJDJI.Count;
                    args[1] = local_44;
                    args[2] = ", mCounterAttackerIndex: ";
                    local_48 = this.PJDAGPPLHJB;
                    if ((3) < (args.Length))
                    {
                        args[3] = local_48;
                        message = string.Concat(args);
                        LogClass.DebugLogError(message, null);
                        return;
                    }
                }
            }
        }
        else
        {
            iVar8 = 0;
            while (true)
            {
                iVar2 = this.AKDHMIHJDJI.Count;
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                pBVar3 = this.AKDHMIHJDJI[iVar8];
                pBVar3.GotoState_CounterAttackRemainMove(false, Vector2.zero);
                iVar8 = (iVar8) + (1);
            }
            bVar1 = this_01.IsCanAction();
            if (bVar1)
            {
                this_01.GotoState_AttackerRemainMove();
                return;
            }
            iVar2 = this_01.GetUID();
            if (((this.AGIGKBCNFEH) != (EBATTLE_RULE_STATE.Remain_MoveToPos)) || ((this.LHCDPIOFCHH) != (iVar2)))
            {
                return;
            }
            this.BGKHDLOIEOJ = true;
        }
        this.CheckMoveEnd_Remain_MoveToPos();
        return;
    }

    public void CheckRemainAP()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager pBVar3;
        BattleParty NPOJGFKGIFE;
        EBATTLE_RULE_STATE BJEPGOLHPMH;

        if ((this.PEJNOEKIKNE) == (0))
        {
            pBVar3 = BattlePartyManager.Instance;
            iVar2 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
            NPOJGFKGIFE = pBVar3.GetPartyByUID(iVar2);
            pBVar3 = BattlePartyManager.Instance;
            bVar1 = pBVar3.IsApplyActionPointParty(NPOJGFKGIFE);
            if (bVar1)
            {
                iVar2 = NPOJGFKGIFE.GetActionPoint();
                if ((0) < (iVar2))
                {
                    NPOJGFKGIFE.DoDoubleAction();
                    if ((0.0) < (this.LKMMLKABHEH))
                    {
                        iVar2 = 0x12;
                        this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                        return;
                    }
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Decide;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
            }
            if ((0.0) < (this.LKMMLKABHEH))
            {
                iVar2 = 0x23;
                this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                return;
            }
            BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd1;
        }
        else
        {
            if ((0.0) < (this.LKMMLKABHEH))
            {
                iVar2 = 0x31;
                this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                return;
            }
            BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Check_EndRound;
        }
        this.SetState(BJEPGOLHPMH);
        return;
    }

    public void CheckRoundEnd()
    {
        EBATTLE_RESULT_TYPE piVar1;
        bool bVar3;
        EPARTY_TYPE FBKBDMKMEHE;
        GameDefine.EFRIEND_FOE_TYPE GVar4;
        int iVar5;
        GameInfo pGVar6;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        BattlePawn pBVar7;
        BattlePawnStatus this_02;
        DungeonClearMissionManager pDVar8;
        DungeonRankMissionManager pDVar9;
        Stage pSVar10;
        WaveManager this_03;
        object IPJKHGDPJFJ;
        string message;
        UI_Battle pUVar13;
        EBATTLE_RULE_STATE BJEPGOLHPMH;
        TurnManager pTVar15;
        int iVar16;
        float fVar17;
        StageStr local_158;

        pGVar6 = GameInfo.Instance;
        local_158 = pGVar6.CurrentStage;
        if ((((local_158.mID) == (100)) 
            && Flag.IsOpenning 
            && (((this.IMAEGAIDDAA) != (false)) || ((this.BKAFKPIDALF) != (false)))))
        {
            this_00 = BattlePartyManager.Instance;
            this_01 = this_00.GetCurrentRoundAllPawnList(false);
            iVar16 = 0;
            while (true)
            {
                iVar5 = this_01.Count;
                if ((iVar5) <= (iVar16))
                {
                    break;
                }
                pBVar7 = this_01[iVar16];
                FBKBDMKMEHE = pBVar7.GetPartyType();
                GVar4 = BattleUtility.IsFriendOrFoe(FBKBDMKMEHE, GameDefine.EPARTY_TYPE.USER);
                if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                {
                    pBVar7 = this_01[iVar16];
                    this_02 = pBVar7.GetStatus();
                    this_02.SetHPValue_Current(0);
                }
                iVar16 = (iVar16) + (1);
            }
            if ((this.BKAFKPIDALF) == (false))
            {
                pDVar8 = DungeonClearMissionManager.Instance;
                pDVar8.SetSuccessClearGoalsForCheatMode(false);
                this.ECHLHPKPELI.SetCurrentUserSpendTurnCountForCheatMode();
            }
            else
            {
                pDVar8 = DungeonClearMissionManager.Instance;
                pDVar8.SetSuccessClearGoalsForCheatMode(true);
                pDVar9 = DungeonRankMissionManager.Instance;
                pDVar9.SetAllRankMissionSuccessForCheat();
                this.ECHLHPKPELI.SetCurrentUserSpendTurnCountForCheatMode();
                pGVar6 = GameInfo.Instance;
                local_158 = pGVar6.CurrentStage;
                if ((local_158.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
                {
                    pSVar10 = Stage.Instance;
                    this_03 = WaveManager.Instance;
                    iVar5 = this_03.GetTotalWaveCount();
                    pSVar10.CurrentWaveIndex = (iVar5) + (-(1));
                }
            }
            this.GCHBFFMDEMN = EBATTLE_RESULT_TYPE.SUCCESS;
        }
        piVar1 = this.GCHBFFMDEMN;
        if ((this.PEJNOEKIKNE) == (0))
        {
            if ((piVar1) != (0))
            {
                Flag.IsBattleStartTurn = false;
                pDVar8 = DungeonClearMissionManager.Instance;
                pDVar8.CheckClearMissions();
                pDVar9 = DungeonRankMissionManager.Instance;
                pDVar9.CheckRankMissions();
            }
        }
        else
        {
            piVar1 = this.PEJNOEKIKNE;
            Flag.IsBattleStartTurn = false;
            pDVar8 = DungeonClearMissionManager.Instance;
            pDVar8.CheckClearMissions();
            pDVar9 = DungeonRankMissionManager.Instance;
            pDVar9.CheckRankMissions();
        }
        IPJKHGDPJFJ = piVar1.ToString();
        message = UtilityClass.StrFormat("End Battle! result_type:{0}", IPJKHGDPJFJ);
        LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        if ((piVar1) == EBATTLE_RESULT_TYPE.DRAW)
        {
            fVar17 = this.LKMMLKABHEH;
        }
        else
        {
            if ((piVar1) == EBATTLE_RESULT_TYPE.FAIL)
            {
                pUVar13 = UI_Battle.Instance;
                pUVar13.ShowMultiActionMode(GameDefine.EPARTY_TYPE.USER, false);
                pUVar13 = UI_Battle.Instance;
                pUVar13.ShowMultiActionMode(GameDefine.EPARTY_TYPE.ENEMY, false);
                pTVar15 = this.ECHLHPKPELI;
                iVar5 = this.GetCurrentTurnPartyUID();
                pTVar15.SetLastTurnParty(iVar5);
                fVar17 = this.LKMMLKABHEH;
            }
            else
            {
                if ((piVar1) != EBATTLE_RESULT_TYPE.SUCCESS)
                {
                    return;
                }
                pTVar15 = this.ECHLHPKPELI;
                iVar5 = this.GetCurrentTurnPartyUID();
                pTVar15.SetLastTurnParty(iVar5);
                pUVar13 = UI_Battle.Instance;
                pUVar13.ShowTurnEndButton(false);
                pUVar13 = UI_Battle.Instance;
                pUVar13.ShowMultiActionMode(GameDefine.EPARTY_TYPE.USER, false);
                pUVar13 = UI_Battle.Instance;
                pUVar13.ShowMultiActionMode(GameDefine.EPARTY_TYPE.ENEMY, false);
                pSVar10 = Stage.Instance;
                bVar3 = pSVar10.IsEndRoundClear();
                fVar17 = this.LKMMLKABHEH;
                if (!(bVar3))
                {
                    if ((0.0) < (fVar17))
                    {
                        this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.SetNextRound;
                        return;
                    }
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.SetNextRound;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
            }
        }
        if ((0.0f) < (fVar17))
        {
            this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.Show_EndRound_Direction;
            return;
        }
        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Show_EndRound_Direction;
        this.SetState(BJEPGOLHPMH);
        return;
    }

    public void CheckRoundStartPassivePawn()
    {
        int iVar1;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        Pawn this_02;
        int index;
        List<int> this_03;
        
        this.MIABLBBPFOC.Clear();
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
            this_03 = this.MIABLBBPFOC;
            this_02 = this_01[index];
            if ((this_02) == (null))
            {
                break;
            }
            iVar1 = this_02.GetUID();
            this_03.Add(iVar1);
            index = (index) + (1);
        }
    }

    public void CheckSuddenCheck()
    {
        int iVar1;
        GameDefine.ETURN_START_TYPE GVar2;
        GameInfo this_00;
        BattlePartyManager this_01;
        BattleParty this_02;
        StageStr GStack_128;

        this_00 = GameInfo.Instance;
        GStack_128 = this_00.CurrentStage;
        if ((GStack_128.mBattle_mode) == ESTAGE_BATTLE_TYPE.SUDDEN_ATTACK)
        {
            this_01 = BattlePartyManager.Instance;
            iVar1 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
            this_02 = this_01.GetPartyByUID(iVar1);
            GVar2 = this_02.GetTurnStartTypeEnum();
            if ((GVar2) == (GameDefine.ETURN_START_TYPE.LATER_TURN))
            {
                if ((this.GBCHOHKHIIF) == (false))
                {
                    iVar1 = this.ECHLHPKPELI.GetLaterTurnPartyTurnSpendCountForSuddenDeath();
                    if ((iVar1) == (this.CGOGJEPDEKF))
                    {
                        this.GBCHOHKHIIF = true;
                    }
                    else if (this.GBCHOHKHIIF == false)
                    {
                        return;
                    }
                }
                iVar1 = this.ECHLHPKPELI.GetLaterTurnPartyTurnSpendCountForSuddenDeath();
                this.NotifySuddenDeathAttackUp(iVar1);
            }
        }
        return;
    }

    public void CheckTurnEnd3Passive()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager pBVar3;
        BattleParty pBVar4;
        BattlePawn pBVar5;
        EBATTLE_RULE_STATE BJEPGOLHPMH;
        int iVar6;
        List<int> this_00;
        float fVar7;

        if ((this.MKPDKJCAFDK) < (1))
        {
            iVar2 = this.JOLNDLDHEEJ.Count;
            if ((0) < (iVar2))
            {
                iVar2 = this.JOLNDLDHEEJ.Count;
                if ((iVar2) < (1))
                {
                    return;
                }
                iVar6 = this.MKPDKJCAFDK;
                iVar2 = this.JOLNDLDHEEJ.Count;
                if ((iVar6) < (iVar2))
                {
                    pBVar3 = BattlePartyManager.Instance;
                    iVar2 = this.JOLNDLDHEEJ[this.MKPDKJCAFDK];
                    pBVar5 = pBVar3.GetPawnByUID(iVar2, false);
                    pBVar3 = BattlePartyManager.Instance;
                    iVar2 = pBVar5.GetPartyUID();
                    pBVar4 = pBVar3.GetPartyByUID(iVar2);
                    pBVar4.ResetCoopInfo();
                    this.MKPDKJCAFDK = (this.MKPDKJCAFDK) + (1);
                    bVar1 = pBVar5.ActivatePassiveSkill_TurnEnd3();
                    if (bVar1)
                    {
                        return;
                    }
                    if ((this.LKMMLKABHEH) <= (0.0))
                    {
                        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd3;
                        this.SetState(BJEPGOLHPMH);
                        return;
                    }
                    iVar2 = 0x25;
                    this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                    return;
                }
                this.MKPDKJCAFDK = 0;
                this.JOLNDLDHEEJ.Clear();
                fVar7 = this.LKMMLKABHEH;
                this.EAOKCDJLPOO = 0;
                if ((fVar7) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.StoryCheck_TurnEnd3;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                iVar2 = 0x26;
                this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                return;
            }
            pBVar3 = BattlePartyManager.Instance;
            iVar2 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
            pBVar4 = pBVar3.GetPartyByUID(iVar2);
            iVar6 = 0;
            while (true)
            {
                iVar2 = pBVar4.GetMemberCount(false, false);
                this_00 = this.JOLNDLDHEEJ;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                pBVar5 = pBVar4.GetMemberByIndex(iVar6, false, false);
                iVar2 = pBVar5.GetUID();
                this_00.Add(iVar2);
                iVar6 = (iVar6) + (1);
            }
            iVar2 = this_00.Count;
            if ((0) < (iVar2))
            {
                this.EAOKCDJLPOO = EBATTLE_RULE_STATE.ActivePassive_TurnEnd3;
                iVar2 = this.JOLNDLDHEEJ.Count;
                if ((iVar2) < (1))
                {
                    return;
                }
                iVar6 = this.MKPDKJCAFDK;
                iVar2 = this.JOLNDLDHEEJ.Count;
                if ((iVar6) < (iVar2))
                {
                    pBVar3 = BattlePartyManager.Instance;
                    iVar2 = this.JOLNDLDHEEJ[this.MKPDKJCAFDK];
                    pBVar5 = pBVar3.GetPawnByUID(iVar2, false);
                    pBVar3 = BattlePartyManager.Instance;
                    iVar2 = pBVar5.GetPartyUID();
                    pBVar4 = pBVar3.GetPartyByUID(iVar2);
                    pBVar4.ResetCoopInfo();
                    this.MKPDKJCAFDK = (this.MKPDKJCAFDK) + (1);
                    bVar1 = pBVar5.ActivatePassiveSkill_TurnEnd3();
                    if (bVar1)
                    {
                        return;
                    }
                    if ((this.LKMMLKABHEH) <= (0.0))
                    {
                        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd3;
                        this.SetState(BJEPGOLHPMH);
                        return;
                    }
                    iVar2 = 0x25;
                    this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                    return;
                }
                this.MKPDKJCAFDK = 0;
                this.JOLNDLDHEEJ.Clear();
                fVar7 = this.LKMMLKABHEH;
                this.EAOKCDJLPOO = 0;
                if ((fVar7) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.StoryCheck_TurnEnd3;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                iVar2 = 0x26;
                this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                return;
            }
            fVar7 = this.LKMMLKABHEH;
        }
        else
        {
            iVar2 = this.JOLNDLDHEEJ.Count;
            if ((iVar2) < (1))
            {
                return;
            }
            iVar6 = this.MKPDKJCAFDK;
            iVar2 = this.JOLNDLDHEEJ.Count;
            if ((iVar6) < (iVar2))
            {
                pBVar3 = BattlePartyManager.Instance;
                iVar2 = this.JOLNDLDHEEJ[this.MKPDKJCAFDK];
                pBVar5 = pBVar3.GetPawnByUID(iVar2, false);
                pBVar3 = BattlePartyManager.Instance;
                iVar2 = pBVar5.GetPartyUID();
                pBVar4 = pBVar3.GetPartyByUID(iVar2);
                pBVar4.ResetCoopInfo();
                this.MKPDKJCAFDK = (this.MKPDKJCAFDK) + (1);
                bVar1 = pBVar5.ActivatePassiveSkill_TurnEnd3();
                if (bVar1)
                {
                    return;
                }
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd3;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                iVar2 = 0x25;
                this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                return;
            }
            this.MKPDKJCAFDK = 0;
            this.JOLNDLDHEEJ.Clear();
            fVar7 = this.LKMMLKABHEH;
            this.EAOKCDJLPOO = 0;
        }
        if ((fVar7) <= (0.0))
        {
            BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.StoryCheck_TurnEnd3;
            this.SetState(BJEPGOLHPMH);
            return;
        }
        iVar2 = 0x26;
        this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
        return;
    }

    public void CheckTurnStart1Passive()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager pBVar3;
        BattleParty pBVar4;
        BattlePawn pBVar5;
        EBATTLE_RULE_STATE BJEPGOLHPMH;
        int iVar6;
        List<int> this_00;
        float fVar7;

        if ((this.MKPDKJCAFDK) < (1))
        {
            iVar2 = this.JOLNDLDHEEJ.Count;
            if ((0) < (iVar2))
            {
                iVar2 = this.JOLNDLDHEEJ.Count;
                if ((iVar2) < (1))
                {
                    return;
                }
                iVar6 = this.MKPDKJCAFDK;
                iVar2 = this.JOLNDLDHEEJ.Count;
                if ((iVar6) < (iVar2))
                {
                    pBVar3 = BattlePartyManager.Instance;
                    iVar2 = this.JOLNDLDHEEJ[this.MKPDKJCAFDK];
                    pBVar5 = pBVar3.GetPawnByUID(iVar2, true);
                    pBVar3 = BattlePartyManager.Instance;
                    iVar2 = pBVar5.GetPartyUID();
                    pBVar4 = pBVar3.GetPartyByUID(iVar2);
                    pBVar4.ResetCoopInfo();
                    this.MKPDKJCAFDK = (this.MKPDKJCAFDK) + (1);
                    bVar1 = pBVar5.ActivatePassiveSkill_TurnStart1();
                    if (bVar1)
                    {
                        return;
                    }
                    if ((this.LKMMLKABHEH) <= (0.0))
                    {
                        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnStart1;
                        this.SetState(BJEPGOLHPMH);
                        return;
                    }
                    iVar2 = 0xf;
                    this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                    return;
                }
                this.MKPDKJCAFDK = 0;
                this.JOLNDLDHEEJ.Clear();
                fVar7 = this.LKMMLKABHEH;
                this.EAOKCDJLPOO = 0;
                if ((fVar7) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.StoryCheck_PreCheckWaitingCoolSkill;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                iVar2 = 0x10;
                this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                return;
            }
            pBVar3 = BattlePartyManager.Instance;
            iVar2 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
            pBVar4 = pBVar3.GetPartyByUID(iVar2);
            iVar6 = 0;
            while (true)
            {
                iVar2 = pBVar4.GetMemberCount(false, false);
                this_00 = this.JOLNDLDHEEJ;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                pBVar5 = pBVar4.GetMemberByIndex(iVar6, false, false);
                iVar2 = pBVar5.GetUID();
                this_00.Add(iVar2);
                iVar6 = (iVar6) + (1);
            }
            iVar2 = this_00.Count;
            if ((0) < (iVar2))
            {
                this.EAOKCDJLPOO = EBATTLE_RULE_STATE.ActivePassive_TurnStart1;
                iVar2 = this.JOLNDLDHEEJ.Count;
                if ((iVar2) < (1))
                {
                    return;
                }
                iVar6 = this.MKPDKJCAFDK;
                iVar2 = this.JOLNDLDHEEJ.Count;
                if ((iVar6) < (iVar2))
                {
                    pBVar3 = BattlePartyManager.Instance;
                    iVar2 = this.JOLNDLDHEEJ[this.MKPDKJCAFDK];
                    pBVar5 = pBVar3.GetPawnByUID(iVar2, true);
                    pBVar3 = BattlePartyManager.Instance;
                    iVar2 = pBVar5.GetPartyUID();
                    pBVar4 = pBVar3.GetPartyByUID(iVar2);
                    pBVar4.ResetCoopInfo();
                    this.MKPDKJCAFDK = (this.MKPDKJCAFDK) + (1);
                    bVar1 = pBVar5.ActivatePassiveSkill_TurnStart1();
                    if (bVar1)
                    {
                        return;
                    }
                    if ((this.LKMMLKABHEH) <= (0.0))
                    {
                        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnStart1;
                        this.SetState(BJEPGOLHPMH);
                        return;
                    }
                    iVar2 = 0xf;
                    this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                    return;
                }
                this.MKPDKJCAFDK = 0;
                this.JOLNDLDHEEJ.Clear();
                fVar7 = this.LKMMLKABHEH;
                this.EAOKCDJLPOO = 0;
                if ((fVar7) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.StoryCheck_PreCheckWaitingCoolSkill;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                iVar2 = 0x10;
                this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                return;
            }
            fVar7 = this.LKMMLKABHEH;
        }
        else
        {
            iVar2 = this.JOLNDLDHEEJ.Count;
            if ((iVar2) < (1))
            {
                return;
            }
            iVar6 = this.MKPDKJCAFDK;
            iVar2 = this.JOLNDLDHEEJ.Count;
            if ((iVar6) < (iVar2))
            {
                pBVar3 = BattlePartyManager.Instance;
                iVar2 = this.JOLNDLDHEEJ[this.MKPDKJCAFDK];
                pBVar5 = pBVar3.GetPawnByUID(iVar2, true);
                pBVar3 = BattlePartyManager.Instance;
                iVar2 = pBVar5.GetPartyUID();
                pBVar4 = pBVar3.GetPartyByUID(iVar2);
                pBVar4.ResetCoopInfo();
                this.MKPDKJCAFDK = (this.MKPDKJCAFDK) + (1);
                bVar1 = pBVar5.ActivatePassiveSkill_TurnStart1();
                if (bVar1)
                {
                    return;
                }
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnStart1;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                iVar2 = 0xf;
                this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                return;
            }
            this.MKPDKJCAFDK = 0;
            this.JOLNDLDHEEJ.Clear();
            fVar7 = this.LKMMLKABHEH;
            this.EAOKCDJLPOO = 0;
        }
        if ((fVar7) <= (0.0))
        {
            BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.StoryCheck_PreCheckWaitingCoolSkill;
            this.SetState(BJEPGOLHPMH);
            return;
        }
        iVar2 = 0x10;
        this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
        return;
    }

    public void DoCoopAttack()
    {
        bool bVar1;
        int iVar2;
        EPARTY_TYPE GVar3;
        BattlePartyManager pBVar4;
        BattlePawn this_00;
        BattleParty this_01;
        BattlePawnSkillStr GStack_e8;

        pBVar4 = BattlePartyManager.Instance;
        this_00 = pBVar4.GetPawnByUID(this.LHCDPIOFCHH, false);
        iVar2 = this_00.GetCurrentActiveSkillIndex();
        GStack_e8 = this_00.GetNormalSkill(iVar2, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        if ((GStack_e8.mTypeEnum) == ESKILL_TYPE.DAMAGE)
        {
            pBVar4 = BattlePartyManager.Instance;
            iVar2 = this_00.GetPartyUID();
            this_01 = pBVar4.GetPartyByUID(iVar2);
            bVar1 = this_01.GotoState_StartCoopAttack(this.LHCDPIOFCHH, this.BKMHMGGJMHI);
            if (bVar1)
            {
                GVar3 = this_01.GetPartyType();
                if (GVar3 == (GameDefine.EPARTY_TYPE.USER))
                {
                    Quest.Manager.Counting(Quest.Enum.HighCond._110, 1);
                    this.CheckPromote_UserPartyCoopAttack();
                }
            }
        }
        return;
    }

    public void EndPassiveSkill_PreMissionCheck_2()
    {
        ECHARACTER_TYPE GVar1;
        int iVar2;
        EBATTLE_RESULT_TYPE GVar3;
        BattlePartyManager pBVar4;
        List<int> this_00;
        BattlePawn this_01;
        BattlePawnStatus this_02;
        GameInfo this_03;
        DungeonClearMissionManager this_04;
        DungeonRankMissionManager this_05;
        EBATTLE_RULE_STATE BJEPGOLHPMH;
        int index;
        StageStr GStack_158;

        pBVar4 = BattlePartyManager.Instance;
        this_00 = pBVar4.GetCurrentRoundFoeAllPawnUIDList(GameDefine.EPARTY_TYPE.USER, true);
        index = 0;
        while (true)
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            pBVar4 = BattlePartyManager.Instance;
            iVar2 = this_00[index];
            this_01 = pBVar4.GetPawnByUID(iVar2, true);
            GVar1 = this_01.GetCharacterTypeEnum();
            if (GVar1 == (GameDefine.ECHARACTER_TYPE.BOSS))
            {
                this_02 = this_01.GetStatus();
                iVar2 = this_02.GetHPValue_Current();
                if ((iVar2) < (1))
                {
                    if ((this.LKMMLKABHEH) <= (0.0))
                    {
                        this.SetState(BattleRule.EBATTLE_RULE_STATE.MissionCheck_2);
                        return;
                    }
                    this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.MissionCheck_2;
                    return;
                }
            }
            index = (index) + (1);
        }
        this_03 = GameInfo.Instance;
        GStack_158 = this_03.CurrentStage;
        if ((GStack_158.mBattle_mode) != ESTAGE_BATTLE_TYPE.WAVE)
        {
            this_04 = DungeonClearMissionManager.Instance;
            GVar3 = this_04.CheckClearMissions();
            this_05 = DungeonRankMissionManager.Instance;
            this_05.CheckRankMissions();
            if ((GVar3) != (GameDefine.EBATTLE_RESULT_TYPE.NONE))
            {
                if ((0.0) < (this.LKMMLKABHEH))
                {
                    this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.MissionCheck_2;
                    return;
                }
                BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.MissionCheck_2;
                this.SetState(BJEPGOLHPMH);
                return;
            }
        }
        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Remain_MoveToPos;
        this.SetState(BJEPGOLHPMH);
        return;
    }

    public void GotoNextStateByErrorPause()
    {
        int piVar1;
        bool bVar2;
        UPCrashReport this_00;
        object pOVar4;
        string pSVar6;
        EBATTLE_RULE_STATE BJEPGOLHPMH;
        int iVar7 = 0;
        float fVar8;

        this_00 = UPCrashReport.Instance;
        piVar1 = (int)this.AGIGKBCNFEH;
        pOVar4 = AGIGKBCNFEH.ToString();
        pSVar6 = UtilityClass.StrFormat("BattleRule �?�? �?�??: {0}", pOVar4);
        //this_00.RequestCrashReport(pSVar6);
        pOVar4 = AGIGKBCNFEH.ToString();
        pSVar6 = UtilityClass.StrFormat("BattleRule �?�? �?�??: {0}", pOVar4);
        LogClass.DebugLogWarning(pSVar6, null);
        switch (piVar1)
        {
            case 6:
                if ((this.LKMMLKABHEH) <= (0.0f))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.StartTurn;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 7;
                break;
            case 7:
            case 8:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ApplyKeepDamage;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 9;
                break;
            case 9:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_PreMissionCheck_1;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 10;
                break;
            case 10:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.MissionCheck_1;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0xb;
                break;
            case 0xb:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.StoryCheck_1;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0xc;
                break;
            case 0xc:
                this.NotifyStoryEnd_Story1();
                return;
            case 0xd:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnStart;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0xe;
                break;
            case 0xe:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnStart1;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0xf;
                break;
            case 0xf:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.StoryCheck_PreCheckWaitingCoolSkill;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x10;
                break;
            case 0x10:
                this.NotifyStoryEnd_Story_PreCheckWaitingCoolSkill();
                return;
            case 0x11:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Decide;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x12;
                break;
            default:
                return;
            case 0x13:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.AttackerAction;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x15;
                break;
            case 0x14:
                if ((this.IEDLEDCBPCA) == EBATTLE_RULE_STATE.ActivePassive_TurnEnd1)
                {
                    if ((this.LKMMLKABHEH) <= (0.0))
                    {
                        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd2;
                        this.SetState(BJEPGOLHPMH); return;
                    }
                    iVar7 = 0x24;
                }
                else
                {
                    if ((this.IEDLEDCBPCA) != EBATTLE_RULE_STATE.Check_SkillReAct)
                    {
                        return;
                    }
                    if ((this.LKMMLKABHEH) <= (0.0))
                    {
                        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Check_RemainAP;
                        this.SetState(BJEPGOLHPMH); return;
                    }
                    iVar7 = 0x22;
                }
                break;
            case 0x15:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.TargetAction_ActiveSkillTarget_FinalHitSkill;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x16;
                break;
            case 0x16:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.TargetAction_Waiting_CounterAttack;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x17;
                break;
            case 0x17:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.TargetAction_CounterAttackTarget_FinalHitSkill;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x18;
                break;
            case 0x18:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_PreMissionCheck_2;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x1a;
                break;
            case 0x19:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.MissionCheck_2;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x1b;
                break;
            case 0x1a:
                this.EndPassiveSkill_PreMissionCheck_2();
                return;
            case 0x1b:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ApplyPassive_DamagedTargetParty;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x1c;
                break;
            case 0x1c:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.StoryCheck_2;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x1d;
                break;
            case 0x1d:
                this.NotifyStoryEnd_Story2();
                return;
            case 0x1e:
                this.GotoNextState_Continue_Prepare_WaitingCoolSkill();
                return;
            case 0x1f:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ApplyPassive_ReachDestination;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x20;
                break;
            case 0x20:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Check_SkillReAct;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x21;
                break;
            case 0x21:
                this.InnerCheck_SkillReAct();
                return;
            case 0x22:
                this.CheckRemainAP();
                return;
            case 0x23:
                this.InnerCheck_ActivePassive_TurnEnd1();
                return;
            case 0x24:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd3;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x25;
                break;
            case 0x25:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.StoryCheck_TurnEnd3;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x26;
                break;
            case 0x26:
                this.NotifyStoryEnd_Story_TurnEnd3();
                return;
            case 0x27:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd4;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x28;
                break;
            case 0x28:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_PreMissionCheck_3;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x29;
                break;
            case 0x29:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.MissionCheck_3;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x2a;
                break;
            case 0x2a:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.StoryCheck_3;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x2b;
                break;
            case 0x2b:
                this.NotifyStoryEnd_Story3();
                return;
            case 0x2c:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Reduce_TurnCount;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x2d;
                break;
            case 0x2d:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.MissionCheck_4;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x2e;
                break;
            case 0x2e:
                this.NotifyStoryEnd_Mission4();
                return;
            case 0x2f:
                bVar2 = this.IsBonusTurn();
                fVar8 = this.LKMMLKABHEH;
                if (bVar2)
                {
                    if ((fVar8) <= (0.0))
                    {
                        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.EnableTurn;
                        this.SetState(BJEPGOLHPMH); return;
                    }
                    iVar7 = 8;
                    break;
                }
                if ((fVar8) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.EndTurn;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x30;
                break;
            case 0x30:
                fVar8 = this.LKMMLKABHEH;
                if ((fVar8) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.EnableTurn;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 8;
                break;
            case 0x31:
                this.CheckRoundEnd();
                return;
            case 0x32:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Show_EndRound_Direction;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x33;
                break;
            case 0x33:
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Check_Continue;
                    this.SetState(BJEPGOLHPMH); return;
                }
                iVar7 = 0x35;
                break;
            case 0x34:
                this.NotifyEnd_RoundEndStory();
                return;
        }
        this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar7;
        return;
    }

    public void HidePawnSelectMark_EnableTurn()
    {
        int AGPPIFAPBJM;
        BattlePartyManager this_00;
        BattleParty this_01;

        this_00 = BattlePartyManager.Instance;
        AGPPIFAPBJM = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
        this_01 = this_00.GetPartyByUID(AGPPIFAPBJM);
        this_01.HideAllSelectMark();
        return;
    }

    public void InnerCheck_ActivePassive_TurnEnd1()
    {
        int iVar1;
        int iVar2;
        EBATTLE_RULE_STATE BJEPGOLHPMH;

        iVar2 = this.FLCJADDDCIE.Count;
        if ((iVar2) < (1))
        {
            Inlined.FUN_020f2cdc(this);
            return;
        }
        iVar2 = this.FLCJADDDCIE.Count;
        if ((0) < (iVar2))
        {
            iVar1 = this.PELCFJHFEDC;
            iVar2 = this.FLCJADDDCIE.Count;
            if ((iVar1) < (iVar2))
            {
                iVar2 = this.FLCJADDDCIE[this.PELCFJHFEDC];
                this.FDMIJBFFOMO = iVar2;
                this.PELCFJHFEDC = (this.PELCFJHFEDC) + (1);
                this.IEDLEDCBPCA = EBATTLE_RULE_STATE.ActivePassive_TurnEnd1;
                if ((0.0) < (this.LKMMLKABHEH))
                {
                    iVar2 = 0x14;
                    this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                    return;
                }
                BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.SetInfo_SkillReAct;
                this.SetState(BJEPGOLHPMH);
                return;
            }
        }
        if ((0.0) < (this.LKMMLKABHEH))
        {
            iVar2 = 0x24;
            this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
            return;
        }
        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd2;
        this.SetState(BJEPGOLHPMH);
        return;
    }

    public void InnerCheck_SkillReAct()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager this_00;
        BattlePawn this_01;
        RandomClass this_02;
        EBATTLE_RULE_STATE BJEPGOLHPMH;
        BattlePawnSkillStr GStack_d8;

        if ((0) < (this.LHCDPIOFCHH))
        {
            this_00 = BattlePartyManager.Instance;
            this_01 = this_00.GetPawnByUID(this.LHCDPIOFCHH, true);
            bVar1 = this_01.IsDead();
            if (!(bVar1))
            {
                iVar2 = this_01.GetCurrentActiveSkillIndex();
                if ((-(1)) < (iVar2))
                {
                    iVar2 = this_01.GetCurrentActiveSkillIndex();
                    GStack_d8 = this_01.GetNormalSkill(iVar2, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                    if (((GStack_d8.mReActTermsTypeEnum) == ESKILL_REACT_TERMS_TYPE.KILL_ENEMY) && ((0) < (GStack_d8.mReActRate)))
                    {
                        iVar2 = this_01.GetKillTargetCount();
                        if ((0) < (iVar2))
                        {
                            this_02 = RandomClass.Instance;
                            iVar2 = this_02.Random_BaseInt(0, 100, true);
                            if ((iVar2) <= (GStack_d8.mReActRate))
                            {
                                this.IEDLEDCBPCA = EBATTLE_RULE_STATE.Check_SkillReAct;
                                this.FDMIJBFFOMO = this.LHCDPIOFCHH;
                                iVar2 = this_01.GetCurrentActiveSkillIndex();
                                this.ILMFGJIKHDK = iVar2;
                                if ((0.0) < (this.LKMMLKABHEH))
                                {
                                    iVar2 = 0x14;
                                    this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                                    return;
                                }
                                BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.SetInfo_SkillReAct;
                                this.SetState(BJEPGOLHPMH);
                                return;
                            }
                        }
                    }
                }
            }
        }
        if ((0.0) < (this.LKMMLKABHEH))
        {
            iVar2 = 0x22;
            this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
            return;
        }
        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Check_RemainAP;
        this.SetState(BJEPGOLHPMH);
        return;
    }

    public bool InnerCheck_WaitingCoolSkill()
    {
        bool bVar2;
        int iVar3;
        int iVar4;
        GameDefine.EDIRECTION GVar5;
        EPARTY_TYPE GVar6;
        int FGGGBHAEMIN;
        BattlePartyManager pBVar7;
        BattleParty this_00;
        BattlePawn pBVar8;
        List<Vector2> this_01;
        List<Vector2> this_02;
        Stage this_03;
        RandomClass pRVar9;
        Pawn pPVar10;
        List<BattlePawn> this_04;
        List<BattlePawn> this_05;
        int iVar11;
        Dictionary<int, int> pDVar12;
        Vector2 VVar13;
        List<BattlePawn> pLStack_120;
        BattlePawnSkillStr GStack_118;
        
        pBVar7 = BattlePartyManager.Instance;
        iVar3 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
        this_00 = pBVar7.GetPartyByUID(iVar3);
        iVar11 = 0;
        do
        {
            iVar3 = this_00.GetMemberCount(false, false);
            if ((iVar3) <= (iVar11))
            {
                return false;
            }
            pBVar8 = this_00.GetMemberByIndex(iVar11, false, false);
            bVar2 = pBVar8.IsActiveWaitingCoolSkill();
            if (bVar2)
            {
                iVar3 = pBVar8.GetWaitingCoolTime();
                if ((iVar3) < (1))
                {
                    iVar3 = pBVar8.GetUID();
                    bVar2 = this_00.IsContains_DidActionPawnUIDList(iVar3);
                    if (!(bVar2))
                    {
                        iVar3 = pBVar8.GetUID();
                        this.LHCDPIOFCHH = iVar3;
                        pBVar7 = BattlePartyManager.Instance;
                        pBVar8 = pBVar7.GetPawnByUID(this.LHCDPIOFCHH, false);
                        bVar2 = this.BHNMCGHAKCF.ContainsKey(this.LHCDPIOFCHH);
                        pDVar12 = this.BHNMCGHAKCF;
                        iVar3 = this.LHCDPIOFCHH;
                        iVar4 = pBVar8.GetCurrentActiveSkillIndex();
                        if (bVar2)
                        {
                            pDVar12[iVar3] = iVar4;
                        }
                        else
                        {
                            pDVar12.Add(iVar3, iVar4);
                        }
                        iVar3 = pBVar8.GetCurrentActiveSkillIndex();
                        this.GGEBJLBMPCG = iVar3;
                        bVar2 = this.EJAANKGCLHA.ContainsKey(this.LHCDPIOFCHH);
                        if (!(bVar2))
                        {
                            if ((0.0) < (this.LKMMLKABHEH))
                            {
                                this.MHGKEHIOKCN = EBATTLE_RULE_STATE.AttackerAction;
                            }
                            else
                            {
                                this.SetState(BattleRule.EBATTLE_RULE_STATE.AttackerAction);
                            }
                            return true;
                        }
                        iVar3 = this.EJAANKGCLHA[this.LHCDPIOFCHH];
                        GStack_118 = pBVar8.GetNormalSkill(iVar3, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                        this_01 = new();
                        pLStack_120 = new();
                        VVar13 = pBVar8.GetStandTile();
                        GVar5 = pBVar8.GetCurrentDirection();
                        GVar6 = pBVar8.GetPartyType();
                        FGGGBHAEMIN = pBVar8.GetAttackRangeTableID();
                        if ((GStack_118.mTargetTypeEnum) != (GameDefine.ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE))
                        {
                            pLStack_120 = BattleUtility.GetTargetListInRange(VVar13, GVar5, GVar6, FGGGBHAEMIN, false, GStack_118.mRangeTypeEnum, GStack_118.mTargetTypeEnum);
                            bVar2 = this.LCKBFMIHMMP.ContainsKey(this.LHCDPIOFCHH);
                            if (!(bVar2))
                            {
                                iVar3 = pLStack_120.Count;
                                if ((iVar3) < (1))
                                {
                                    VVar13 = pBVar8.GetStandTile();
                                    GVar5 = pBVar8.GetCurrentDirection();
                                    GVar6 = pBVar8.GetPartyType();
                                    iVar3 = pBVar8.GetAttackRangeTableID();
                                    this_04 = BattleUtility.GetTargetListInRange(VVar13, GVar5, GVar6, iVar3, false, GameDefine.ESKILL_RANGE_TYPE.ALL, GStack_118.mTargetTypeEnum);
                                    this_05 = new();
                                    iVar11 = 0;
                                    while (true)
                                    {
                                        iVar3 = this_04.Count;
                                        if ((iVar3) <= (iVar11))
                                        {
                                            break;
                                        }
                                        pBVar7 = BattlePartyManager.Instance;
                                        pPVar10 = this_04[iVar11];
                                        iVar3 = pPVar10.GetUID();
                                        pBVar8 = pBVar7.GetPawnByUID(iVar3, false);
                                        bVar2 = pBVar8.IsDead();
                                        if (!(bVar2))
                                        {
                                            bVar2 = this_05.Contains(pBVar8);
                                            if (!(bVar2))
                                            {
                                                this_05.Add(pBVar8);
                                            }
                                        }
                                        iVar11 = (iVar11) + (1);
                                    }
                                    iVar3 = this_05.Count;
                                    if ((iVar3) < (1))
                                    {
                                        pDVar12 = this.LCKBFMIHMMP;
                                        iVar3 = this.LHCDPIOFCHH;
                                        iVar4 = 0;
                                    }
                                    else
                                    {
                                        pRVar9 = RandomClass.Instance;
                                        iVar3 = this_05.Count;
                                        iVar4 = pRVar9.Random_BaseInt(0, iVar3, true);
                                        pDVar12 = this.LCKBFMIHMMP;
                                        iVar3 = this.LHCDPIOFCHH;
                                        pPVar10 = this_05[iVar4];
                                        iVar4 = pPVar10.GetUID();
                                    }
                                }
                                else
                                {
                                    pRVar9 = RandomClass.Instance;
                                    iVar3 = pLStack_120.Count;
                                    iVar3 = pRVar9.Random_BaseInt(0, iVar3, true);
                                    pPVar10 = pLStack_120[iVar3];
                                    pDVar12 = this.LCKBFMIHMMP;
                                    iVar3 = this.LHCDPIOFCHH;
                                    iVar4 = pPVar10.GetUID();
                                }
                                pDVar12.Add(iVar3, iVar4);
                                this.EJAANKGCLHA.Remove(this.LHCDPIOFCHH);
                            }
                            if ((0.0) < (this.LKMMLKABHEH))
                            {
                                this.MHGKEHIOKCN = EBATTLE_RULE_STATE.AttackerAction;
                            }
                            else
                            {
                                this.SetState(BattleRule.EBATTLE_RULE_STATE.AttackerAction);
                            }
                            return true;
                        }
                        this_02 = BattleUtility.GetAttackRangeTileList(VVar13, GVar5, GVar6, FGGGBHAEMIN, false, GStack_118.mRangeTypeEnum, GameDefine.ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE, false, true);
                        //Vector2.zero;
                        iVar11 = 0;
                        while (true)
                        {
                            iVar3 = this_02.Count;
                            if ((iVar3) <= (iVar11))
                            {
                                break;
                            }
                            VVar13 = this_02[iVar11];
                            this_03 = Stage.Instance;
                            iVar3 = this_03.GetCurrentMapTile(VVar13);
                            if ((iVar3) < (1))
                            {
                                bVar2 = this_01.Contains<Vector2>(VVar13, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    this_01.Add(VVar13);
                                }
                            }
                            iVar11 = (iVar11) + (1);
                        }
                        if ((GStack_118.mTargetTypeEnum) == ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE)
                        {
                            if (((this.JBMHLKKICAG.x) < (0.0)) && ((this.JBMHLKKICAG.y) < (0.0)))
                            {
                                pRVar9 = RandomClass.Instance;
                                iVar3 = this_01.Count;
                                iVar3 = pRVar9.Random_BaseInt(0, iVar3, true);
                                VVar13 = this_01[iVar3];
                                this.JBMHLKKICAG = VVar13;
                            }
                        }
                        else
                        {
                            bVar2 = this.LCKBFMIHMMP.ContainsKey(this.LHCDPIOFCHH);
                            if (!(bVar2))
                            {
                                iVar3 = pLStack_120.Count;
                                if ((iVar3) < (1))
                                {
                                    VVar13 = pBVar8.GetStandTile();
                                    GVar5 = pBVar8.GetCurrentDirection();
                                    GVar6 = pBVar8.GetPartyType();
                                    iVar3 = pBVar8.GetAttackRangeTableID();
                                    this_04 = BattleUtility.GetTargetListInRange(VVar13, GVar5, GVar6, iVar3, false, GameDefine.ESKILL_RANGE_TYPE.ALL, GStack_118.mTargetTypeEnum);
                                    this_05 = new();
                                    iVar11 = 0;
                                    while (true)
                                    {
                                        iVar3 = this_04.Count;
                                        if ((iVar3) <= (iVar11))
                                        {
                                            break;
                                        }
                                        pBVar7 = BattlePartyManager.Instance;
                                        pPVar10 = this_04[iVar11];
                                        iVar3 = pPVar10.GetUID();
                                        pBVar8 = pBVar7.GetPawnByUID(iVar3, false);
                                        bVar2 = pBVar8.IsDead();
                                        if (!(bVar2))
                                        {
                                            bVar2 = this_05.Contains(pBVar8);
                                            if (!(bVar2))
                                            {
                                                this_05.Add(pBVar8);
                                            }
                                        }
                                        iVar11 = (iVar11) + (1);
                                    }
                                    iVar3 = this_05.Count;
                                    if ((iVar3) < (1))
                                    {
                                        pDVar12 = this.LCKBFMIHMMP;
                                        iVar3 = this.LHCDPIOFCHH;
                                        iVar4 = 0;
                                    }
                                    else
                                    {
                                        pRVar9 = RandomClass.Instance;
                                        iVar3 = this_05.Count;
                                        iVar4 = pRVar9.Random_BaseInt(0, iVar3, true);
                                        pDVar12 = this.LCKBFMIHMMP;
                                        iVar3 = this.LHCDPIOFCHH;
                                        pPVar10 = this_05[iVar4];
                                        iVar4 = pPVar10.GetUID();
                                    }
                                }
                                else
                                {
                                    pRVar9 = RandomClass.Instance;
                                    iVar3 = pLStack_120.Count;
                                    iVar3 = pRVar9.Random_BaseInt(0, iVar3, true);
                                    pPVar10 = pLStack_120[iVar3];
                                    pDVar12 = this.LCKBFMIHMMP;
                                    iVar3 = this.LHCDPIOFCHH;
                                    iVar4 = pPVar10.GetUID();
                                }
                                pDVar12.Add(iVar3, iVar4);
                                this.EJAANKGCLHA.Remove(this.LHCDPIOFCHH);
                            }
                        }
                        if ((0.0) < (this.LKMMLKABHEH))
                        {
                            this.MHGKEHIOKCN = EBATTLE_RULE_STATE.AttackerAction;
                        }
                        else
                        {
                            this.SetState(BattleRule.EBATTLE_RULE_STATE.AttackerAction);
                        }
                        return true;
                    }
                }
            }
            iVar11 = (iVar11) + (1);
        } while (true);
    }

    public bool IsPassState_WaitingCoolSkill()
    {
        int IDMNGAEOCBB;
        BattlePartyManager this_00;
        BattlePawn this_01;
        BattlePawnSkillStr GStack_c8;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(this.LHCDPIOFCHH, false);
        if ((this_01) != (null))
        {
            IDMNGAEOCBB = this_01.GetCurrentActiveSkillIndex();
            GStack_c8 = this_01.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            return (0) < (GStack_c8.mWaitingCoolTime_Origin);
        }
        return false;
    }

    public bool IsBonusTurn()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager this_00;
        BattleParty this_01;

        this_00 = BattlePartyManager.Instance;
        iVar2 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
        this_01 = this_00.GetPartyByUID(iVar2);
        if ((this_01) != (null))
        {
            bVar1 = this_01.IsActionGaugeFull();
            if (bVar1)
            {
                iVar2 = this_01.GetMemberCount(false, false);
                if ((iVar2) < (2))
                {
                    return false;
                }
                bVar1 = EditorGameOption.IsBattleToolMode;
                if (!(bVar1))
                {
                    this.PHIPMAIELLC = true;
                    return true;
                }
            }
            return false;
        }
        return false;
    }

    public bool IsAble_CheckRemainAP_To_NextState()
    {
        bool bVar1;
        int iVar2;
        EPARTY_TYPE ALPCFOBOJJK;
        BattlePartyManager pBVar3;
        BattleParty this_00;
        List<int> this_01;
        BattlePawn this_02;
        int index;

        pBVar3 = BattlePartyManager.Instance;
        iVar2 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
        this_00 = pBVar3.GetPartyByUID(iVar2);
        pBVar3 = BattlePartyManager.Instance;
        if ((this_00) != (null))
        {
            ALPCFOBOJJK = this_00.GetPartyType();
            this_01 = pBVar3.GetCurrentRoundFoeAllPawnUIDList(ALPCFOBOJJK, true);
            index = 0;
            while (true)
            {
                iVar2 = this_01.Count;
                if ((iVar2) <= (index))
                {
                    return true;
                }
                pBVar3 = BattlePartyManager.Instance;
                iVar2 = this_01[index];
                this_02 = pBVar3.GetPawnByUID(iVar2, false);
                if ((this_02) == (null))
                {
                    break;
                }
                bVar1 = this_02.IsDieState();
                if (bVar1)
                {
                    bVar1 = this_02.IsDieStateEnd();
                    if (!(bVar1))
                    {
                        return false;
                    }
                }
                index = (index) + (1);
            }
        }
        return false;
    }

    public void NotifyAppearSkip_EnemyBoss()
    {
        bool bVar1;
        EPARTY_TYPE OICJEJNOPHB;
        GameDefine.EFRIEND_FOE_TYPE GVar2;
        int iVar3;
        ScreenDirectionManager pSVar4;
        UI_Battle this_00;
        BattlePartyManager pBVar5;
        UIManager this_01;
        List<BattlePawn> this_02;
        UPSceneManager this_03;
        BattlePawn this_05;
        int index;

        this.ANIGHMANPJN = true;
        this.KABENNIEHOG = true;
        if ((this.DBDKMMGIBPH) == (false))
        {
            this.NotifyRoundStartUIEnd();
        }
        pSVar4 = ScreenDirectionManager.Instance;
        pSVar4.EndScreenDirection(GameDefine.ESCREEN_DIRECTION_TYPE.DIMMED);
        this_00 = UI_Battle.Instance;
        this_00.HideStartBoss();
        pBVar5 = BattlePartyManager.Instance;
        pBVar5.ResetSpecialCameraParent();
        pSVar4 = ScreenDirectionManager.Instance;
        pSVar4.EndScreenDirection(GameDefine.ESCREEN_DIRECTION_TYPE.HIDE);
        pSVar4 = ScreenDirectionManager.Instance;
        pSVar4.EndScreenDirection(GameDefine.ESCREEN_DIRECTION_TYPE.DIMMED);
        this_01 = UIManager.Instance;
        this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Battle_Boss_Direction_Skip);
        pBVar5 = BattlePartyManager.Instance;
        this_02 = pBVar5.GetCurrentRoundAllPawnList(false);
        index = 0;
        do
        {
            iVar3 = this_02.Count;
            if ((iVar3) <= (index))
            {
                this_05 = null;
                bVar1 = this_05 != null;
                if (bVar1)
                {
                    bVar1 = this_05.IsFixedMoveType();
                    if (bVar1)
                    {
                        pBVar5 = BattlePartyManager.Instance;
                        iVar3 = this_05.GetUID();
                        pBVar5.SetCurrentTurnActionPawnUID(iVar3);
                    }
                }
                this_03 = UPSceneManager.Instance;
                this_03.BeginFade(() =>
                {
                    UPSceneManager this_00;

                    this_00 = UPSceneManager.Instance;
                    this_00.EndFade(() =>
                    {
                        if ((this.LKMMLKABHEH) <= (0.0f))
                        {
                            this.SetState(BattleRule.EBATTLE_RULE_STATE.AppearEnemy);
                            return;
                        }
                        this.MHGKEHIOKCN = EBATTLE_RULE_STATE.AppearEnemy;
                        return;
                    }, 1.0f);
                    return;
                }, 0.0f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                return;
            }
            this_05 = this_02[index];
            OICJEJNOPHB = this_05.GetPartyType();
            GVar2 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, OICJEJNOPHB);
            if (GVar2 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
            {
                bVar1 = this_05.GetIsBoss();
                if (bVar1)
                {
                    this_05.StopAllPlayEffectData();
                    this_05.GotoState_Stand(false);
                    bVar1 = this_05 != null;
                    if (bVar1)
                    {
                        bVar1 = this_05.IsFixedMoveType();
                        if (bVar1)
                        {
                            pBVar5 = BattlePartyManager.Instance;
                            iVar3 = this_05.GetUID();
                            pBVar5.SetCurrentTurnActionPawnUID(iVar3);
                        }
                    }
                    this_03 = UPSceneManager.Instance;
                    this_03.BeginFade(() =>
                    {
                        UPSceneManager this_00;

                        this_00 = UPSceneManager.Instance;
                        this_00.EndFade(() =>
                        {
                            if ((this.LKMMLKABHEH) <= (0.0f))
                            {
                                this.SetState(BattleRule.EBATTLE_RULE_STATE.AppearEnemy);
                                return;
                            }
                            this.MHGKEHIOKCN = EBATTLE_RULE_STATE.AppearEnemy;
                            return;
                        }, 1.0f);
                        return;
                    }, 0.0f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                    return;
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public void OnRoundStartStoryEnd()
    {
        bool bVar1;
        int iVar2;
        Stage pSVar3;
        EBATTLE_RULE_STATE BJEPGOLHPMH;

        pSVar3 = Stage.Instance;
        iVar2 = pSVar3.CurrentWaveIndex;
        if ((iVar2) < (1))
        {
            pSVar3 = Stage.Instance;
            bVar1 = pSVar3.IsBossAppearDirection();
            if (!(bVar1))
            {
                if ((0.0) < (this.LKMMLKABHEH))
                {
                    iVar2 = 4;
                    this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                    return;
                }
                BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.AppearUser;
                this.SetState(BJEPGOLHPMH);
                return;
            }
        }
        if ((0.0) < (this.LKMMLKABHEH))
        {
            iVar2 = 5;
            this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
            return;
        }
        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ShowUI;
        this.SetState(BJEPGOLHPMH);
        return;
    }

    public void RemoveDeadPrefab()
    {
        bool bVar1;
        EPAWN_ANIMATION_TYPE GVar2;
        int iVar3;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        BattlePawn this_02;
        GameObject this_03;
        int index;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetCurrentRoundAllPawnList(true);
        index = 0;
        while (true)
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (index))
            {
                return;
            }
            this_02 = this_01[index];
            if ((this_02) == (null))
            {
                break;
            }
            bVar1 = this_02.IsDead();
            if (bVar1)
            {
                this_03 = this_02.gameObject;
                bVar1 = this_03.activeSelf;
                if (bVar1)
                {
                    GVar2 = this_02.GetCurrentPlayAnimationTypeEnum();
                    if (GVar2 != EPAWN_ANIMATION_TYPE.FAIL)
                    {
                        GVar2 = this_02.GetCurrentPlayAnimationTypeEnum();
                        if (GVar2 != EPAWN_ANIMATION_TYPE.NONE)
                        {
                            this_02.GotoState_Default(GameDefine.EBATTLE_PAWN_STATE.DIE);
                        }
                    }
                }
            }
            index = (index) + (1);
        }
    }

    public void ResetByEnableTurn()
    {
        List<int> this_00;
        Vector2 VVar1;
        Vector2 VStack_38;

        this.LHCDPIOFCHH = 0;
        this.BKMHMGGJMHI = 0;
        VStack_38 = new(-1, -1);
        this_00 = this.LIMCOEJMNKO;
        this.JBMHLKKICAG = VStack_38;
        this_00.Clear();
        this.GGEBJLBMPCG = -(1);
        VVar1 = Vector2.zero;
        this.OHGNJPIAOCK = VVar1;
        this.FDMIJBFFOMO = 0;
        this.ILMFGJIKHDK = -(1);
        this.JDOAANAGMON = false;
        this.EAOKCDJLPOO = 0;
        this.JOLNDLDHEEJ.Clear();
        this.MKPDKJCAFDK = 0;
        this.Inner_ResetByEnableTurn_ActivePassive_RoundStart();
        this.Inner_ResetByEnableTurn_ActivePassive_TurnStart();
        this.Inner_ResetByEnableTurn_ApplyKeepDamage();
        this.Inner_ResetByEnableTurn_ApplyKeepHeal();
        this.Inner_ResetByEnableTurn_AttackerAction();
        this.Inner_ResetByEnableTurn_TargetAction_ActiveSkillTarget_FinalHitSkill();
        this.Inner_ResetByEnableTurn_TargetAction_Waiting_CounterAttack();
        this.Inner_ResetByEnableTurn_Remain_MoveToPos();
        this.Inner_ResetByEnableTurn_ApplyPassive_ReachDestination();
        this.Inner_ResetByEnableTurn_Reduce_SpellKeepTurn();
        this.Inner_ResetByEnableTurn_ApplyPassive_PreMissionCheck_1();
        this.Inner_ResetByEnableTurn_ApplyPassive_PreMissionCheck_3();
        this.ResetUsedActiveSkillInfo();
        this.Inner_ResetByEnableTurn_ActivePassive_TurnEnd1();
        this.Inner_ResetByEnableTurn_ActivePassive_TurnEnd2();
        this.Inner_ResetByEnableTurn_ActivePassive_TurnEnd4();
        return;
    }

    public void Start_Story_PreCheckWaitingCoolSkill()
    {
        int iVar1;
        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.StoryCheck_PreCheckWaitingCoolSkill)
        {
            if (GCHBFFMDEMN == EBATTLE_RESULT_TYPE.SUCCESS || GCHBFFMDEMN == EBATTLE_RESULT_TYPE.FAIL)
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.Check_EndRound);
                    return;
                }
                iVar1 = 0x31;
            }
            else
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.Waiting_ChangeTurnDirection);
                    return;
                }
                iVar1 = 0x11;
            }
            this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar1;
        }
        return;
    }

    public void Start_Story1()
    {
        int iVar1;
        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.StoryCheck_1)
        {
            if (GCHBFFMDEMN == EBATTLE_RESULT_TYPE.SUCCESS || GCHBFFMDEMN == EBATTLE_RESULT_TYPE.FAIL)
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.Check_EndRound);
                    return;
                }
                iVar1 = 0x31;
            }
            else
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.ApplyKeepHeal);
                    return;
                }
                iVar1 = 0xd;
            }
            this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar1;
        }
        return;
    }

    public void Start_Story2()
    {
        EBATTLE_RULE_STATE BJEPGOLHPMH;
        int iVar1;

        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.StoryCheck_2)
        {
            this.ResetMutationAllPawnInCurrentRound();
            if (GCHBFFMDEMN == EBATTLE_RESULT_TYPE.SUCCESS || GCHBFFMDEMN == EBATTLE_RESULT_TYPE.FAIL)
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Check_EndRound;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                iVar1 = 0x31;
            }
            else
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Continue_Prepare_WaitingCollSkill;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                iVar1 = 0x1e;
            }
            this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar1;
        }
        return;
    }

    public void Start_Story3()
    {
        int iVar1;
        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.StoryCheck_3)
        {
            if (GCHBFFMDEMN == EBATTLE_RESULT_TYPE.SUCCESS || GCHBFFMDEMN == EBATTLE_RESULT_TYPE.FAIL)
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.Check_EndRound);
                    return;
                }
                iVar1 = 0x31;
            }
            else
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.Reduce_SkillCoolTime);
                    return;
                }
                iVar1 = 0x2c;
            }
            this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar1;
        }
        return;
    }

    public void StartBattleResult()
    {
        bool bVar1;
        UI_Battle this_00;
        GameInfo pGVar2;
        StageStr local_128;

        bVar1 = EditorGameOption.IsReplayMode;
        if (bVar1)
        {
            if ((this.LKMMLKABHEH) <= (0.0))
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.GameEnd);
                return;
            }
            this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.GameEnd;
        }
        else
        {
            bVar1 = EditorGameOption.IsBattleToolMode;
            if (!(bVar1))
            {
                pGVar2 = GameInfo.Instance;
                pGVar2.RollbackScreenSleepTime();
                this_00 = UI_Battle.Instance;
                this_00.ShowResult();
                return;
            }
            if ((0.0) < (this.LKMMLKABHEH))
            {
                this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.GameEnd;
            }
            else
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.GameEnd);
            }
            pGVar2 = GameInfo.Instance;
            local_128 = pGVar2.CurrentStage;
            Goto.ToMove.Excute(Goto.Type.StageReady, false, local_128.mID, 0);
        }
        return;
    }

    public void StartCounterAttackTarget_FinalHitSkill()
    {
        int iVar1;
        BattlePartyManager this_00;
        BattlePawn this_01;
        BattlePawnStatus this_02;

        iVar1 = this.AKDHMIHJDJI.Count;
        if ((0) < (iVar1))
        {
            this_00 = BattlePartyManager.Instance;
            this_01 = this_00.GetPawnByUID(this.LHCDPIOFCHH, true);
            this_02 = this_01.GetStatus();
            iVar1 = this_02.GetHPValue_Current();
            if ((0) < (iVar1))
            {
                this_01.ActivatePassiveSkill_EachHit(true, this.LHCDPIOFCHH, this.GGEBJLBMPCG, -(1), null, null);
                return;
            }
        }
        return;
    }

    public void StartGameEnd()
    {
        EBATTLE_RESULT_TYPE NLJDAHGDMBH;
        Stage this_00;

        NLJDAHGDMBH = this.GCHBFFMDEMN;
        if (NLJDAHGDMBH > EBATTLE_RESULT_TYPE.DRAW)
        {
            NLJDAHGDMBH = GameDefine.EBATTLE_RESULT_TYPE.NONE;
        }
        this_00 = Stage.Instance;
        this_00.StartGameEnd(NLJDAHGDMBH);
        return;
    }

    public void StartKeepDamage()
    {
        int iVar1;
        BattlePartyManager this_00;
        BattlePawn this_01;
        int index;

        iVar1 = this.DNGIEMJLEHP.Count;
        if ((iVar1) < (1))
        {
            if ((this.LKMMLKABHEH) <= (0.0))
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.ActivePassive_PreMissionCheck_1);
                return;
            }
            this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.ActivePassive_PreMissionCheck_1;
        }
        else
        {
            index = 0;
            while (true)
            {
                iVar1 = this.DNGIEMJLEHP.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                this_00 = BattlePartyManager.Instance;
                iVar1 = this.DNGIEMJLEHP[index];
                this_01 = this_00.GetPawnByUID(iVar1, false);
                this_01.ApplyKeepDamage();
                index = (index) + (1);
            }
        }
        return;
    }

    public void StartKeepHeal()
    {
        int iVar1;
        BattlePartyManager this_00;
        BattlePawn this_01;
        int index;

        iVar1 = this.IEIKOMEPBEG.Count;
        if ((iVar1) < (1))
        {
            if ((this.LKMMLKABHEH) <= (0.0))
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnStart);
                return;
            }
            this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnStart;
        }
        else
        {
            index = 0;
            while (true)
            {
                iVar1 = this.IEIKOMEPBEG.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                this_00 = BattlePartyManager.Instance;
                iVar1 = this.IEIKOMEPBEG[index];
                this_01 = this_00.GetPawnByUID(iVar1, false);
                this_01.ApplyKeepHeal(false);
                index = (index) + (1);
            }
        }
        return;
    }

    public void StartMoveToTile()
    {
        BattlePartyManager this_00;
        BattlePawn this_01;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(this.LHCDPIOFCHH, false);
        this_01.GotoState_MoveToTile(this.OHGNJPIAOCK);
        return;
    }

    public void StartNextRound()
    {
        Stage this_00;

        this_00 = Stage.Instance;
        this_00.StartRoundEnd();
        return;
    }

    public void StartPassiveSkill_PreMissionCheck_2()
    {
        BattlePartyManager this_00;

        this_00 = BattlePartyManager.Instance;
        var param_1 = this_00.GetCurrentRoundAllPawnList(true);
        Inlined.FUN_020f2cd4(param_1);
        return;
    }

    public void StartPreRoundStartPassive()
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
            this_02.ActivatePassiveSkill_PreRoundStart();
            index = (index) + (1);
        }
    }

    public void StartRoundEndStory()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager pBVar3;
        BattleParty pBVar4;
        Stage this_00;
        EBATTLE_RULE_STATE BJEPGOLHPMH;

        if ((this.AGIGKBCNFEH) != EBATTLE_RULE_STATE.StoryCheck_RoundEnd)
        {
            return;
        }
        pBVar3 = BattlePartyManager.Instance;
        pBVar4 = pBVar3.GetUserParty();
        iVar2 = pBVar4.GetTotalDamage_Stage();
        Quest.Manager.Counting(Quest.Enum.HighCond._145, iVar2);
        if ((this.GCHBFFMDEMN) == EBATTLE_RESULT_TYPE.SUCCESS)
        {
            this_00 = Stage.Instance;
            bVar1 = this_00.IsEndRoundClear();
            if (!(bVar1))
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Next_Round;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                iVar2 = 0x37;
                this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                return;
            }
            this.CheckPromoteGuide_Type3();
            this.CheckPromote_Type6();
            pBVar3 = BattlePartyManager.Instance;
            pBVar4 = pBVar3.GetUserParty();
            iVar2 = pBVar4.GetDeadMemberCount(true);
            if ((iVar2) == (0))
            {
                Quest.Manager.Counting(Quest.Enum.HighCond._124, 1);
            }
            bVar1 = this.AJAMBLKHKND.Contains(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_1);
            if (bVar1)
            {
                Quest.Manager.Counting(Quest.Enum.HighCond._200, 1);
            }
            bVar1 = this.AJAMBLKHKND.Contains(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_2);
            if (bVar1)
            {
                Quest.Manager.Counting(Quest.Enum.HighCond._201, 1);
            }
            bVar1 = this.AJAMBLKHKND.Contains(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_3);
            if (bVar1)
            {
                Quest.Manager.Counting(Quest.Enum.HighCond._202, 1);
            }
            bVar1 = this.AJAMBLKHKND.Contains(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_4);
            if (bVar1)
            {
                Quest.Manager.Counting(Quest.Enum.HighCond._203, 1);
            }
            iVar2 = this.GIEFJAMDEBD;
            if ((0) < (iVar2))
            {
                Quest.Manager.Counting(Quest.Enum.HighCond._187, iVar2);
            }
            bVar1 = this.AJAMBLKHKND.Contains(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_6);
            if (bVar1)
            {
                Quest.Manager.Counting(Quest.Enum.HighCond._188, 1);
            }
            bVar1 = this.AJAMBLKHKND.Contains(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_7);
            if (bVar1)
            {
                Quest.Manager.Counting(Quest.Enum.HighCond._207, 1);
            }
        }
        else if (this.GCHBFFMDEMN != EBATTLE_RESULT_TYPE.FAIL && this.GCHBFFMDEMN != EBATTLE_RESULT_TYPE.DRAW)
        {
            return;
        }
        if ((this.LKMMLKABHEH) <= (0.0))
        {
            BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Show_BattleResult;
            this.SetState(BJEPGOLHPMH);
            return;
        }
        iVar2 = 0x36;
        this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
        return;
    }

    public void StartReduceSpellKeepTurn()
    {
        bool bVar2;
        int iVar3;
        EPARTY_TYPE GVar4;
        int iVar5;
        BattlePartyManager pBVar6;
        BattleParty this_00;
        TableManager this_01;
        List<int> this_02;
        List<BattlePawn> pLVar7;
        List<BattlePawn> pLVar8;
        BattlePawn pDVar9;
        UI_Battle pUVar10;
        BattlePawn pBVar11;
        Stage pSVar12;
        int iVar13;

        pBVar6 = BattlePartyManager.Instance;
        iVar3 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
        this_00 = pBVar6.GetPartyByUID(iVar3);
        this_01 = TableManager.Instance;
        bVar2 = this_01.IsBlockedFunctionControl("reduce_keepturn");
        if (bVar2)
        {
            this_02 = new();
            pLVar7 = new();
            GVar4 = this_00.GetPartyType();
            if (GVar4 == (GameDefine.EPARTY_TYPE.USER))
            {
                pBVar6 = BattlePartyManager.Instance;
                this_02 = pBVar6.GetCurrentRoundFriendAllPawnUIDList(GameDefine.EPARTY_TYPE.USER, false);
            }
            else
            {
                GVar4 = this_00.GetPartyType();
                if (GVar4 == (GameDefine.EPARTY_TYPE.ENEMY))
                {
                    pBVar6 = BattlePartyManager.Instance;
                    this_02 = pBVar6.GetCurrentRoundFoeAllPawnUIDList(GameDefine.EPARTY_TYPE.USER, false);
                }
            }
            iVar13 = 0;
            while (true)
            {
                iVar3 = this_02.Count;
                if ((iVar3) <= (iVar13))
                {
                    break;
                }
                pBVar6 = BattlePartyManager.Instance;
                iVar3 = this_02[iVar13];
                pBVar11 = pBVar6.GetPawnByUID(iVar3, false);
                bVar2 = pLVar7.Contains(pBVar11);
                if (!(bVar2))
                {
                    pLVar7.Add(pBVar11);
                    pBVar11.ReduceSpellKeepTurn();
                }
                iVar13 = (iVar13) + (1);
            }
            pBVar6 = BattlePartyManager.Instance;
            pLVar8 = pBVar6.GetCurrentRoundAllPawnList(false);
            iVar3 = pLVar7.Count;
            if ((0) < (iVar3))
            {
                iVar13 = 0;
                while (true)
                {
                    iVar3 = pLVar8.Count;
                    if ((iVar3) <= (iVar13))
                    {
                        break;
                    }
                    pDVar9 = pLVar8[iVar13];
                    bVar2 = pLVar7.Contains(pDVar9);
                    if (!(bVar2))
                    {
                        pUVar10 = UI_Battle.Instance;
                        pBVar11 = pLVar8[iVar13];
                        pUVar10.SetHpBarSpellIcon(pBVar11, false);
                    }
                    iVar13 = (iVar13) + (1);
                }
            }
            iVar3 = this_00.GetMemberCount(false, false);
            pLVar7 = new();
            if ((0) < (iVar3))
            {
                iVar13 = 0;
                do
                {
                    pBVar11 = this_00.GetMemberByIndex(iVar13, false, false);
                    if ((this.LLHFKBLOJPI) == (false))
                    {
                        pBVar11.ResetDimmed();
                    }
                    else
                    {
                        pSVar12 = Stage.Instance;
                        iVar5 = pSVar12.CurrentRoundIndex;
                        if ((iVar5) != (0))
                        {
                            pBVar11.ResetDimmed();
                        } 
                        else
                        {
                            iVar5 = pBVar11.GetUID();
                            bVar2 = this_00.IsContains_DidActionPawnUIDList(iVar5);
                            if (!(bVar2))
                            {
                                pBVar11.ResetDimmed();
                            }
                        }
                    }
                    iVar13 = (iVar13) + (1);
                } while ((iVar3) != (iVar13));
            }
        }
        else
        {
            iVar3 = this_00.GetMemberCount(false, false);
            pLVar7 = new();
            if ((0) < (iVar3))
            {
                iVar13 = 0;
                do
                {
                    pBVar11 = this_00.GetMemberByIndex(iVar13, false, false);
                    pLVar7.Add(pBVar11);
                    iVar13 = (iVar13) + (1);
                } while ((iVar3) != (iVar13));
                if ((0) < (iVar3))
                {
                    iVar13 = 0;
                    do
                    {
                        pBVar11 = pLVar7[iVar13];
                        pBVar11.ReduceSpellKeepTurn();
                        if ((this.LLHFKBLOJPI) == (false))
                        {
                            pBVar11.ResetDimmed();
                        }
                        else
                        {
                            pSVar12 = Stage.Instance;
                            iVar5 = pSVar12.CurrentRoundIndex;
                            if ((iVar5) != (0))
                            {
                                pBVar11.ResetDimmed();
                            }
                            else
                            {
                                iVar5 = pBVar11.GetUID();
                                bVar2 = this_00.IsContains_DidActionPawnUIDList(iVar5);
                                if (!(bVar2))
                                {
                                    pBVar11.ResetDimmed();
                                }
                            }
                        }
                        iVar13 = (iVar13) + (1);
                    } while ((iVar3) != (iVar13));
                }
            }
            pBVar6 = BattlePartyManager.Instance;
            pLVar8 = pBVar6.GetCurrentRoundAllPawnList(false);
            iVar13 = 0;
            while (true)
            {
                iVar3 = pLVar8.Count;
                if ((iVar3) <= (iVar13))
                {
                    break;
                }
                pDVar9 = pLVar8[iVar13];
                bVar2 = pLVar7.Contains(pDVar9);
                if (!(bVar2))
                {
                    pUVar10 = UI_Battle.Instance;
                    pBVar11 = pLVar8[iVar13];
                    pUVar10.SetHpBarSpellIcon(pBVar11, false);
                }
                iVar13 = (iVar13) + (1);
            }
        }
        return;
    }

    public void StartRoundStartPassive()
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
            this_02.ActivatePassiveSkill_RoundStart();
            index = (index) + (1);
        }
    }

    public void StartTurnStartPassive()
    {
        int iVar1;
        BattlePartyManager this_00;
        BattleParty this_01;
        BattlePawn this_02;
        int IDMNGAEOCBB;

        iVar1 = this.EMBOANCFHAL.Count;
        if ((iVar1) < (1))
        {
            if ((this.LKMMLKABHEH) <= (0.0))
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnStart1);
                return;
            }
            this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnStart1;
        }
        else
        {
            this_00 = BattlePartyManager.Instance;
            iVar1 = this.ECHLHPKPELI.GetCurrentTurnPartyUID();
            this_01 = this_00.GetPartyByUID(iVar1);
            IDMNGAEOCBB = 0;
            while (true)
            {
                iVar1 = this_01.GetMemberCount(false, false);
                if ((iVar1) <= (IDMNGAEOCBB))
                {
                    break;
                }
                this_02 = this_01.GetMemberByIndex(IDMNGAEOCBB, false, false);
                this_02.ActivatePassiveSkill_TurnStart();
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            }
        }
        return;
    }

    public void CheckPromote_Type6()
    {
        bool bVar1;
        bool bVar2;
        bool bVar3;
        int iVar4;
        int LAGADCPBHJG;
        ECHARACTER_TYPE GVar5;
        TableManager this_00;
        GameInfo this_01;
        Stage this_02;
        BattlePartyManager pBVar6;
        List<int> this_03;
        BattlePawn this_04;
        int index;
        StageStr GStack_158;

        this_00 = TableManager.Instance;
        bVar3 = this_00.GetTrainingMissionIsComplete(Quest.Enum.HighCond._188);
        if (!(bVar3))
        {
            this_01 = GameInfo.Instance;
            GStack_158 = this_01.CurrentStage;
            this_02 = Stage.Instance;
            iVar4 = this_02.CurrentRoundIndex;
            iVar4 = GStack_158.mRoundTableIDList[iVar4];
            if ((iVar4) == (0x546))
            {
                pBVar6 = BattlePartyManager.Instance;
                this_03 = pBVar6.GetCurrentRoundFoeAllPawnUIDList(GameDefine.EPARTY_TYPE.USER, true);
                iVar4 = this_03.Count;
                if ((0) < (iVar4))
                {
                    bVar2 = false;
                    bVar1 = false;
                    index = 0;
                    do
                    {
                        pBVar6 = BattlePartyManager.Instance;
                        LAGADCPBHJG = this_03[index];
                        this_04 = pBVar6.GetPawnByUID(LAGADCPBHJG, false);
                        bVar3 = this_04.IsDead();
                        if (bVar3)
                        {
                            GVar5 = this_04.GetCharacterTypeEnum();
                            bVar2 = (bVar2) || (GVar5 == (GameDefine.ECHARACTER_TYPE.BOSS));
                            GVar5 = this_04.GetCharacterTypeEnum();
                            if (GVar5 != (GameDefine.ECHARACTER_TYPE.CHARACTER))
                            {
                                GVar5 = this_04.GetCharacterTypeEnum();
                                if (GVar5 != (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                                {
                                    index = (index) + (1);
                                    continue;
                                }
                            }
                            bVar1 = true;
                        }
                        index = (index) + (1);
                    } while ((iVar4) != (index));
                    if ((bVar2) & !bVar1)
                    {
                        bVar3 = this.AJAMBLKHKND.Contains(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_6);
                        if (!(bVar3))
                        {
                            this.AJAMBLKHKND.Add(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_6);
                        }
                    }
                }
            }
        }
        return;
    }

    public void CheckPromote_UserPartyCoopAttack()
    {
        bool bVar2;
        TableManager this_00;

        this_00 = TableManager.Instance;
        bVar2 = this_00.GetTrainingMissionIsComplete(Quest.Enum.HighCond._207);
        if ((!(bVar2)) && 1 < ++DFGEHKAIEPI)
        {
            this.DFGEHKAIEPI = 2;
            bVar2 = this.AJAMBLKHKND.Contains(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_7);
            if (!(bVar2))
            {
                this.AJAMBLKHKND.Add(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_7);
                return;
            }
        }
        return;
    }

    public void CheckPromoteGuide_Type3()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        TableManager this_00;
        GameInfo this_01;
        Stage this_02;
        BattlePartyManager pBVar4;
        List<int> this_03;
        BattlePawn this_04;
        int iVar5;
        int index;
        StageStr GStack_158;

        this_00 = TableManager.Instance;
        bVar1 = this_00.GetTrainingMissionIsComplete(Quest.Enum.HighCond._202);
        if (!(bVar1))
        {
            this_01 = GameInfo.Instance;
            GStack_158 = this_01.CurrentStage;
            this_02 = Stage.Instance;
            iVar2 = this_02.CurrentRoundIndex;
            iVar2 = GStack_158.mRoundTableIDList[iVar2];
            if (new int[] { 0, 10, 20, 30, 40, 51, 61 }.Contains(iVar2 - 5112) 
                || new int[] { 0, 10, 20 }.Contains(iVar2 - 5183))
            {
                pBVar4 = BattlePartyManager.Instance;
                this_03 = pBVar4.GetCurrentRoundFoeAllPawnUIDList(GameDefine.EPARTY_TYPE.USER, true);
                iVar2 = this_03.Count;
                if ((0) < (iVar2))
                {
                    index = 0;
                    do
                    {
                        pBVar4 = BattlePartyManager.Instance;
                        iVar3 = this_03[index];
                        this_04 = pBVar4.GetPawnByUID(iVar3, false);
                        iVar3 = this_04.GetCharacterTableID();
                        bVar1 = this_04.IsDead();
                        if (!(bVar1))
                        {
                            if ((iVar3) < (0x38ed2))
                            {
                                if (new int[] {0, 10, 20, 30, 40, 50}.Contains(iVar3 - 233010))
                                {
                                    return;
                                }
                                iVar5 = 0x38ec8;
                            }
                            else if (iVar3 < 0x67110)
                            {
                                if (new int[] {0, 10, 20, 30}.Contains(iVar3 - 422030))
                                {
                                    return;
                                }
                                iVar5 = 0x38ed2;
                            }
                            else
                            {
                                if ((iVar3) == (0x67110))
                                {
                                    return;
                                }
                                iVar5 = 0x6711a;
                            }
                            if ((iVar3) == (iVar5))
                            {
                                return;
                            }
                        }
                        index = (index) + (1);
                    } while ((index) < (iVar2));
                }
                bVar1 = this.AJAMBLKHKND.Contains(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_3);
                if (!(bVar1))
                {
                    this.AJAMBLKHKND.Add(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_3);
                }
            }
        }
        return;
    }

    public void Inner_ResetByEnableTurn_ActivePassive_RoundStart()
    {
        this.MIABLBBPFOC.Clear();
        return;
    }

    public void Inner_ResetByEnableTurn_ActivePassive_TurnEnd1()
    {
        this.FLCJADDDCIE.Clear();
        this.PELCFJHFEDC = 0;
        return;
    }

    public void Inner_ResetByEnableTurn_ActivePassive_TurnEnd2()
    {
        this.JCEGFDOBAAL.Clear();
        return;
    }

    public void Inner_ResetByEnableTurn_ActivePassive_TurnEnd4()
    {
        this.JGGACKEACGB.Clear();
        return;
    }

    public void Inner_ResetByEnableTurn_ActivePassive_TurnStart()
    {
        this.EMBOANCFHAL.Clear();
        return;
    }

    public void Inner_ResetByEnableTurn_ApplyKeepDamage()
    {
        this.DNGIEMJLEHP.Clear();
        this.PJLJPKFJCCI.Clear();
        return;
    }

    public void Inner_ResetByEnableTurn_ApplyKeepHeal()
    {
        this.IEIKOMEPBEG.Clear();
        this.OJJJLMKCABA.Clear();
        return;
    }

    public void Inner_ResetByEnableTurn_ApplyPassive_PreMissionCheck_1()
    {
        this.OOGLCKFLPAG.Clear();
        return;
    }

    public void Inner_ResetByEnableTurn_ApplyPassive_PreMissionCheck_3()
    {
        this.JDDEJMHAMBN.Clear();
        return;
    }

    public void Inner_ResetByEnableTurn_ApplyPassive_ReachDestination()
    {
        this.OBKAPKOJMKJ.Clear();
        return;
    }

    public void Inner_ResetByEnableTurn_AttackerAction()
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

    public void Inner_ResetByEnableTurn_Reduce_SpellKeepTurn()
    {
        this.JAJMEJJDNKL.Clear();
        this.NAJLILDIHHB = 0;
        return;
    }

    public void Inner_ResetByEnableTurn_Remain_MoveToPos()
    {
        this.BGKHDLOIEOJ = false;
        this.FNFFEJODFAA.Clear();
        return;
    }

    public void Inner_ResetByEnableTurn_TargetAction_ActiveSkillTarget_FinalHitSkill()
    {
        this.AKDHMIHJDJI.Clear();
        return;
    }

    public void Inner_ResetByEnableTurn_TargetAction_Waiting_CounterAttack()
    {
        this.InitCounterAttackInfo();
        this.AKDHMIHJDJI.Clear();
        this.NCHKHFJFABF.Clear();
        return;
    }

    public void NotifyEnd_RoundEndStory()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager pBVar3;
        BattleParty pBVar4;
        Stage this_00;
        EBATTLE_RULE_STATE BJEPGOLHPMH;

        if ((this.AGIGKBCNFEH) != EBATTLE_RULE_STATE.StoryCheck_RoundEnd)
        {
            return;
        }
        pBVar3 = BattlePartyManager.Instance;
        pBVar4 = pBVar3.GetUserParty();
        iVar2 = pBVar4.GetTotalDamage_Stage();
        Quest.Manager.Counting(Quest.Enum.HighCond._145, iVar2);
        if ((this.GCHBFFMDEMN) == EBATTLE_RESULT_TYPE.SUCCESS)
        {
            this_00 = Stage.Instance;
            bVar1 = this_00.IsEndRoundClear();
            if (!(bVar1))
            {
                if ((this.LKMMLKABHEH) <= (0.0f))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Next_Round;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                iVar2 = 0x37;
                this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                return;
            }
            this.CheckPromoteGuide_Type3();
            this.CheckPromote_Type6();
            pBVar3 = BattlePartyManager.Instance;
            pBVar4 = pBVar3.GetUserParty();
            iVar2 = pBVar4.GetDeadMemberCount(true);
            if ((iVar2) == (0))
            {
                Quest.Manager.Counting(Quest.Enum.HighCond._124, 1);
            }
            bVar1 = this.AJAMBLKHKND.Contains(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_1);
            if (bVar1)
            {
                Quest.Manager.Counting(Quest.Enum.HighCond._200, 1);
            }
            bVar1 = this.AJAMBLKHKND.Contains(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_2);
            if (bVar1)
            {
                Quest.Manager.Counting(Quest.Enum.HighCond._201, 1);
            }
            bVar1 = this.AJAMBLKHKND.Contains(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_3);
            if (bVar1)
            {
                Quest.Manager.Counting(Quest.Enum.HighCond._202, 1);
            }
            bVar1 = this.AJAMBLKHKND.Contains(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_4);
            if (bVar1)
            {
                Quest.Manager.Counting(Quest.Enum.HighCond._203, 1);
            }
            iVar2 = this.GIEFJAMDEBD;
            if ((0) < (iVar2))
            {
                Quest.Manager.Counting(Quest.Enum.HighCond._187, iVar2);
            }
            bVar1 = this.AJAMBLKHKND.Contains(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_6);
            if (bVar1)
            {
                Quest.Manager.Counting(Quest.Enum.HighCond._188, 1);
            }
            bVar1 = this.AJAMBLKHKND.Contains(EPROMOTE_GUIDE_BATTLE_CHECK_TYPE.TYPE_7);
            if (bVar1)
            {
                Quest.Manager.Counting(Quest.Enum.HighCond._207, 1);
            }
        }
        else if ((GCHBFFMDEMN) != EBATTLE_RESULT_TYPE.FAIL && (GCHBFFMDEMN) != EBATTLE_RESULT_TYPE.DRAW)
        {
            return;
        }
        if ((this.LKMMLKABHEH) <= (0.0))
        {
            BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Show_BattleResult;
            this.SetState(BJEPGOLHPMH);
            return;
        }
        iVar2 = 0x36;
        this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
        return;
    }

    public void NotifyEndDirection_TurnOverUI()
    {
        bool bVar1;
        BattlePartyManager pBVar2;
        BattlePartyManager pBVar3;

        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Show_EndRound_Direction)
        {
            pBVar2 = BattlePartyManager.Instance;
            pBVar2.HideAllAttackGuide(0);
            pBVar2 = BattlePartyManager.Instance;
            pBVar2.HideAllShareDamageLine();
            pBVar2 = BattlePartyManager.Instance;
            pBVar2.ResetTargetMark();
            pBVar3 = BattlePartyManager.Instance;
            pBVar3.HideAllSelectMark();
            DoGameEnd();
            var pBVar3_1 = UI_Battle.Instance;
            pBVar3_1.ShowIngameUI(false);
            NotifyEndDirection_RoundPawns();
            bVar1 = Flag.IsOpenning;
            if (!(bVar1))
            {
                this.CheckEndRoundPawn();
                return;
            }
            if ((this.LKMMLKABHEH) <= (0.0f))
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.Check_Continue);
                return;
            }
            this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.Check_Continue;
        }
        return;
    }

    public void NotifyRoundStartUIEnd()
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
    }

    public void NotifyStoryEnd_Mission2()
    {
        EBATTLE_RULE_STATE iVar1;
        int iVar2;
        EBATTLE_RULE_STATE BJEPGOLHPMH;
        float fVar3;

        if ((this.AGIGKBCNFEH) != EBATTLE_RULE_STATE.MissionCheck_2)
        {
            return;
        }
        if ((this.MKPDKJCAFDK) == (0))
        {
            iVar2 = this.JOLNDLDHEEJ.Count;
            if ((0) < (iVar2))
            {
                iVar1 = this.EAOKCDJLPOO;
                if ((iVar1) == EBATTLE_RULE_STATE.ActivePassive_TurnEnd3)
                {
                    this.OBKAPKOJMKJ.Clear();
                    if ((0.0) < (this.LKMMLKABHEH))
                    {
                        iVar2 = 0x25;
                        this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                        return;
                    }
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd3;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                if ((iVar1) != EBATTLE_RULE_STATE.ApplyPassive_DamagedTargetParty)
                {
                    if ((iVar1) != EBATTLE_RULE_STATE.ActivePassive_TurnStart1)
                    {
                        return;
                    }
                    this.OBKAPKOJMKJ.Clear();
                    if ((this.LKMMLKABHEH) <= (0.0f))
                    {
                        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnStart1;
                        this.SetState(BJEPGOLHPMH);
                        return;
                    }
                    iVar2 = 0xf;
                    this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                    return;
                }
                this.OBKAPKOJMKJ.Clear();
                fVar3 = this.LKMMLKABHEH;
            }
            else
            {
                fVar3 = this.LKMMLKABHEH;
                this.EAOKCDJLPOO = 0;
            }
        }
        else
        {
            iVar1 = this.EAOKCDJLPOO;
            if ((iVar1) == EBATTLE_RULE_STATE.ActivePassive_TurnEnd3)
            {
                this.OBKAPKOJMKJ.Clear();
                if ((0.0) < (this.LKMMLKABHEH))
                {
                    iVar2 = 0x25;
                    this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                    return;
                }
                BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd3;
                this.SetState(BJEPGOLHPMH);
                return;
            }
            if ((iVar1) != EBATTLE_RULE_STATE.ApplyPassive_DamagedTargetParty)
            {
                if ((iVar1) != EBATTLE_RULE_STATE.ActivePassive_TurnStart1)
                {
                    return;
                }
                this.OBKAPKOJMKJ.Clear();
                if ((this.LKMMLKABHEH) <= (0.0f))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnStart1;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                iVar2 = 0xf;
                this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                return;
            }
            this.OBKAPKOJMKJ.Clear();
            fVar3 = this.LKMMLKABHEH;
        }
        if ((0.0f) < (fVar3))
        {
            iVar2 = 0x1c;
            this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
            return;
        }
        BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.ApplyPassive_DamagedTargetParty;
        this.SetState(BJEPGOLHPMH);
        return;
    }

    public void NotifyStoryEnd_Mission4()
    {
        int iVar1;
        if ((this.AGIGKBCNFEH) == (EBATTLE_RULE_STATE.MissionCheck_4))
        {
            if (GCHBFFMDEMN == EBATTLE_RESULT_TYPE.SUCCESS || GCHBFFMDEMN == EBATTLE_RESULT_TYPE.FAIL || GCHBFFMDEMN == EBATTLE_RESULT_TYPE.DRAW)
            {
                if ((this.LKMMLKABHEH) <= (0.0f))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.Check_EndRound);
                    return;
                }
                iVar1 = 0x31;
            }
            else
            {
                if ((this.LKMMLKABHEH) <= (0.0f))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.Check_BonusTurn);
                    return;
                }
                iVar1 = 0x2f;
            }
            this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar1;
        }
        return;
    }

    public void NotifyStoryEnd_Story_PreCheckWaitingCoolSkill()
    {
        int iVar1;
        if ((this.AGIGKBCNFEH) == (EBATTLE_RULE_STATE.StoryCheck_PreCheckWaitingCoolSkill))
        {
            if (GCHBFFMDEMN == EBATTLE_RESULT_TYPE.SUCCESS || GCHBFFMDEMN == EBATTLE_RESULT_TYPE.FAIL)
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.Check_EndRound);
                    return;
                }
                iVar1 = 0x31;
            }
            else
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.Waiting_ChangeTurnDirection);
                    return;
                }
                iVar1 = 0x11;
            }
            this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar1;
        }
        return;
    }

    public void NotifyStoryEnd_Story_TurnEnd3()
    {
        int iVar1;
        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.StoryCheck_TurnEnd3)
        {
            if (GCHBFFMDEMN == EBATTLE_RESULT_TYPE.SUCCESS || GCHBFFMDEMN == EBATTLE_RESULT_TYPE.FAIL)
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.Check_EndRound);
                    return;
                }
                iVar1 = 0x31;
            }
            else
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.Reduce_SpellKeepTurn);
                    return;
                }
                iVar1 = 0x27;
            }
            this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar1;
        }
        return;
    }

    public void NotifyStoryEnd_Story1()
    {
        int iVar1;
        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.StoryCheck_1)
        {
            if (GCHBFFMDEMN == EBATTLE_RESULT_TYPE.SUCCESS || GCHBFFMDEMN == EBATTLE_RESULT_TYPE.FAIL)
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.Check_EndRound);
                    return;
                }
                iVar1 = 0x31;
            }
            else
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.ApplyKeepHeal);
                    return;
                }
                iVar1 = 0xd;
            }
            this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar1;
        }
        return;
    }

    public void NotifyStoryEnd_Story2()
    {
        EBATTLE_RULE_STATE BJEPGOLHPMH;
        int iVar1;

        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.StoryCheck_2)
        {
            this.ResetMutationAllPawnInCurrentRound();
            if (GCHBFFMDEMN == EBATTLE_RESULT_TYPE.SUCCESS || GCHBFFMDEMN == EBATTLE_RESULT_TYPE.FAIL)
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Check_EndRound;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                iVar1 = 0x31;
            }
            else
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Continue_Prepare_WaitingCollSkill;
                    this.SetState(BJEPGOLHPMH);
                    return;
                }
                iVar1 = 0x1e;
            }
            this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar1;
        }
        return;
    }

    public void NotifyStoryEnd_Story3()
    {
        int iVar1;
        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.StoryCheck_3)
        {
            if (GCHBFFMDEMN == EBATTLE_RESULT_TYPE.SUCCESS || GCHBFFMDEMN == EBATTLE_RESULT_TYPE.FAIL)
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.Check_EndRound);
                    return;
                }
                iVar1 = 0x31;
            }
            else
            {
                if ((this.LKMMLKABHEH) <= (0.0))
                {
                    this.SetState(BattleRule.EBATTLE_RULE_STATE.Reduce_SkillCoolTime);
                    return;
                }
                iVar1 = 0x2c;
            }
            this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar1;
        }
        return;
    }

    public void NotifySuddenDeathAttackUp(int KAJGDNIOENI)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        UI_Battle this_00;
        BattlePartyManager this_01;
        List<BattlePawn> this_02;
        BattlePawn this_03;
        int iVar4;

        if (((this.GBCHOHKHIIF) != (false)))
        {
            iVar4 = (this.PMLCNDOBEOO).mStartActivateTurn;
            if (iVar4 < KAJGDNIOENI)
            {
                iVar1 = this.PMLCNDOBEOO.mAccumulateInterval;
                iVar2 = 0;
                if ((iVar1) != (0))
                {
                    iVar2 = ((KAJGDNIOENI) - (iVar4)) / (iVar1);
                }
                iVar4 = ((iVar2) + (1)) * (this.PMLCNDOBEOO.mIncreaseDamageRate);
                if ((this.ANIOFNGELKE) != (iVar4))
                {
                    this.ANIOFNGELKE = iVar4;
                    this_00 = UI_Battle.Instance;
                    this_00.ShowSuddenDeath();
                    this_01 = BattlePartyManager.Instance;
                    this_02 = this_01.GetCurrentRoundAllPawnList(true);
                    iVar4 = 0;
                    while (true)
                    {
                        iVar3 = this_02.Count;
                        if ((iVar3) <= (iVar4))
                        {
                            break;
                        }
                        this_03 = this_02[iVar4];
                        this_03.NotifySuddenDeathStatChange(this.PMLCNDOBEOO.mIncreaseDamageRate);
                        iVar4 = (iVar4) + (1);
                    }
                }
            }
        }
        return;
    }

    public void ResetChargingCanceledPawnList()
    {
        this.OACPDGLECJL.Clear();
        return;
    }

    public void AddCheckActionEndPawnList_ReduceSpellKeepTurn(BattlePawn AJJEPFPPHON)
    {
        bool bVar1;
        int iVar2;
        BattlePawnStatus this_00;

        if ((this.AGIGKBCNFEH) == (EBATTLE_RULE_STATE.Reduce_SpellKeepTurn))
        {
            bVar1 = this.JAJMEJJDNKL.Contains(AJJEPFPPHON);
            if (!(bVar1))
            {
                this_00 = AJJEPFPPHON.GetStatus();
                iVar2 = this_00.GetHPValue_Current();
                if ((iVar2) < (1))
                {
                    this.NAJLILDIHHB = (this.NAJLILDIHHB) + (1);
                }
                this.JAJMEJJDNKL.Add(AJJEPFPPHON);
                return;
            }
        }
        return;
    }

    public void AddCoopAttacker(List<int> PGGBBDACNLM)
    {
        bool bVar1;
        int iVar2;
        int index;
        List<int> pLVar3;
        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.AttackerAction)
        {
            index = 0;
            while (true)
            {
                iVar2 = PGGBBDACNLM.Count;
                pLVar3 = this.DENCPFEPDIA;
                if ((iVar2) <= (index))
                {
                    break;
                }
                iVar2 = PGGBBDACNLM[index];
                bVar1 = pLVar3.Contains(iVar2);
                if (!(bVar1))
                {
                    pLVar3 = this.DENCPFEPDIA;
                    iVar2 = PGGBBDACNLM[index];
                    pLVar3.Add(iVar2);
                }
                index = (index) + (1);
            }
            iVar2 = pLVar3.Count;
            iVar2 = pLVar3[(iVar2) + (-(1))];
            this.mLastCoopAttackerUID = iVar2;
        }
        return;
    }

    public void CheckEndRoundPawn()
    {
        bool bVar1;
        int iVar2;
        ECHARACTER_TYPE GVar3;
        int iVar4;
        ScreenDirectionManager this_00;
        BattlePartyManager pBVar5;
        BattleParty pBVar6;
        BattlePawn pBVar7;
        GameInfo this_01;
        int iVar8;
        int iVar9;
        List<int> pLVar10;
        StageStr GStack_158;

        this_00 = ScreenDirectionManager.Instance;
        this_00.EndScreenDirectionAll();
        this.BDKLJGFFIGE.Clear();
        if ((this.GCHBFFMDEMN) == EBATTLE_RESULT_TYPE.FAIL)
        {
            pBVar5 = BattlePartyManager.Instance;
            pBVar6 = pBVar5.GetUserParty();
            iVar8 = 0;
            while (true)
            {
                iVar2 = pBVar6.GetMemberCount(true, true);
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                pBVar7 = pBVar6.GetMemberByIndex(iVar8, true, true);
                bVar1 = pBVar7.IsDead();
                if (!(bVar1))
                {
                    bVar1 = pBVar7.IsGotoDieState();
                    if (!(bVar1))
                    {
                        pLVar10 = this.BDKLJGFFIGE;
                        iVar2 = pBVar7.GetUID();
                        pLVar10.Add(iVar2);
                        pBVar7.GotoState_Lose();
                    }
                }
                iVar8 = (iVar8) + (1);
            }
            pBVar5 = BattlePartyManager.Instance;
            pBVar6 = pBVar5.GetEnemyParty();
            iVar8 = 0;
            while (true)
            {
                iVar2 = pBVar6.GetMemberCount(true, true);
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                pBVar7 = pBVar6.GetMemberByIndex(iVar8, true, true);
                bVar1 = pBVar7.IsCanAction();
                if (bVar1)
                {
                    bVar1 = pBVar7.IsGotoDieState();
                    if (!(bVar1))
                    {
                        pLVar10 = this.BDKLJGFFIGE;
                        iVar2 = pBVar7.GetUID();
                        pLVar10.Add(iVar2);
                        pBVar7.GotoState_Success();
                    }
                }
                iVar8 = (iVar8) + (1);
            }
            pBVar5 = BattlePartyManager.Instance;
            iVar2 = pBVar5.GetEnemyFriendPartyCount();
            if ((0) < (iVar2))
            {
                iVar8 = 0;
                do
                {
                    pBVar5 = BattlePartyManager.Instance;
                    pBVar6 = pBVar5.GetEnemyFriendPartyByIndex(iVar8);
                    iVar9 = 0;
                    while (true)
                    {
                        iVar4 = pBVar6.GetMemberCount(true, true);
                        if ((iVar4) <= (iVar9))
                        {
                            break;
                        }
                        pBVar7 = pBVar6.GetMemberByIndex(iVar9, true, true);
                        GVar3 = pBVar7.GetCharacterTypeEnum();
                        if (GVar3 != (GameDefine.ECHARACTER_TYPE.GIMMICK_TOWER))
                        {
                            bVar1 = pBVar7.IsCanAction();
                            if (bVar1)
                            {
                                bVar1 = pBVar7.IsGotoDieState();
                                if (!(bVar1))
                                {
                                    bVar1 = pBVar7.IsSummonPawn();
                                    if (bVar1)
                                    {
                                        bVar1 = pBVar7.IsSummoned();
                                        if (!(bVar1))
                                        {
                                            iVar9 = (iVar9) + (1);
                                            continue;
                                        }
                                    }
                                    pLVar10 = this.BDKLJGFFIGE;
                                    iVar4 = pBVar7.GetUID();
                                    pLVar10.Add(iVar4);
                                    pBVar7.GotoState_Success();
                                }
                            }
                        }
                        iVar9 = (iVar9) + (1);
                    }
                    iVar8 = (iVar8) + (1);
                } while ((iVar8) != (iVar2));
            }
            iVar2 = this.BDKLJGFFIGE.Count;
            if ((0) < (iVar2))
            {
                return;
            }
        }
        else if (this.GCHBFFMDEMN == EBATTLE_RESULT_TYPE.SUCCESS)
        {
            pBVar5 = BattlePartyManager.Instance;
            pBVar6 = pBVar5.GetUserParty();
            iVar8 = 0;
            while (true)
            {
                iVar2 = pBVar6.GetMemberCount(true, true);
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                pBVar7 = pBVar6.GetMemberByIndex(iVar8, true, true);
                bVar1 = pBVar7.IsCanAction();
                if (bVar1)
                {
                    bVar1 = pBVar7.IsGotoDieState();
                    if (!(bVar1))
                    {
                        pLVar10 = this.BDKLJGFFIGE;
                        iVar2 = pBVar7.GetUID();
                        pLVar10.Add(iVar2);
                        pBVar7.GotoState_Success();
                    }
                }
                iVar8 = (iVar8) + (1);
            }
            pBVar5 = BattlePartyManager.Instance;
            pBVar6 = pBVar5.GetEnemyParty();
            iVar8 = 0;
            while (true)
            {
                iVar2 = pBVar6.GetMemberCount(true, true);
                if ((iVar2) <= (iVar8))
                {
                    break;
                }
                pBVar7 = pBVar6.GetMemberByIndex(iVar8, true, true);
                bVar1 = pBVar7.IsDead();
                if (!(bVar1))
                {
                    bVar1 = pBVar7.IsGotoDieState();
                    if (!(bVar1))
                    {
                        pLVar10 = this.BDKLJGFFIGE;
                        iVar2 = pBVar7.GetUID();
                        pLVar10.Add(iVar2);
                        pBVar7.GotoState_Lose();
                    }
                }
                iVar8 = (iVar8) + (1);
            }
            pBVar5 = BattlePartyManager.Instance;
            iVar2 = pBVar5.GetEnemyFriendPartyCount();
            if ((0) < (iVar2))
            {
                iVar8 = 0;
                do
                {
                    pBVar5 = BattlePartyManager.Instance;
                    pBVar6 = pBVar5.GetEnemyFriendPartyByIndex(iVar8);
                    iVar9 = 0;
                    while (true)
                    {
                        iVar4 = pBVar6.GetMemberCount(true, true);
                        if ((iVar4) <= (iVar9))
                        {
                            break;
                        }
                        pBVar7 = pBVar6.GetMemberByIndex(iVar9, true, true);
                        GVar3 = pBVar7.GetCharacterTypeEnum();
                        if (GVar3 == (GameDefine.ECHARACTER_TYPE.CHARACTER))
                        {
                            bVar1 = pBVar7.IsDead();
                            if (!(bVar1))
                            {
                                bVar1 = pBVar7.IsGotoDieState();
                                if (!(bVar1))
                                {
                                    bVar1 = pBVar7.IsSummonPawn();
                                    if (bVar1)
                                    {
                                        bVar1 = pBVar7.IsSummoned();
                                        if (!(bVar1))
                                        {
                                            iVar9 = (iVar9) + (1);
                                            continue;
                                        }
                                    }
                                    pLVar10 = this.BDKLJGFFIGE;
                                    iVar4 = pBVar7.GetUID();
                                    pLVar10.Add(iVar4);
                                    pBVar7.GotoState_Lose();
                                }
                            }
                        }
                        iVar9 = (iVar9) + (1);
                    }
                    iVar8 = (iVar8) + (1);
                } while ((iVar8) != (iVar2));
            }
            this_01 = GameInfo.Instance;
            if ((this_01) != (null))
            {
                GStack_158 = this_01.CurrentStage;
                if ((GStack_158.mBattle_mode) != ESTAGE_BATTLE_TYPE.WAVE)
                {
                    return;
                }
                SoundHelper.Play("se_mon_com_win_01", 0.0f);
                return;
            }
        }
        if ((0.0) < (this.LKMMLKABHEH))
        {
            this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.Check_Continue;
            return;
        }
        this.SetState(BattleRule.EBATTLE_RULE_STATE.Check_Continue);
        return;
    }

    public void CheckPromote_Type5(EPARTY_TYPE ALPCFOBOJJK, int IGCLANKCNHG)
    {
        bool bVar1;
        TableManager this_00;

        this_00 = TableManager.Instance;
        bVar1 = this_00.GetTrainingMissionIsComplete(Quest.Enum.HighCond._187);
        if ((((4) < (IGCLANKCNHG)) && (ALPCFOBOJJK == (GameDefine.EPARTY_TYPE.USER))) && (!(bVar1)))
        {
            this.GIEFJAMDEBD = (this.GIEFJAMDEBD) + (1);
        }
        return;
    }

    public bool IsOverTurnLimitInRound()
    {
        bool bVar1;
        bVar1 = this.ECHLHPKPELI.IsOverTurnLimit();
        return bVar1;
    }

    public bool IsStageClearForCheat()
    {
        bool bVar1;
        GameInfo this_00;
        StageStr local_128;

        this_00 = GameInfo.Instance;
        local_128 = this_00.CurrentStage;
        if (((local_128.mID) == (100)) && Flag.IsOpenning)
        {
            bVar1 = (this.BKAFKPIDALF) != (false);
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public void NotifyPassiveSkillEnd_PreMissionCheck_1(int LAGADCPBHJG)
    {
        bool bVar1;
        int iVar2;

        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.ActivePassive_PreMissionCheck_1)
        {
            bVar1 = this.OOGLCKFLPAG.Contains(LAGADCPBHJG);
            if (bVar1)
            {
                this.OOGLCKFLPAG.Remove(LAGADCPBHJG);
                iVar2 = this.OOGLCKFLPAG.Count;
                if ((iVar2) < (1))
                {
                    if ((this.LKMMLKABHEH) <= (0.0))
                    {
                        this.SetState(BattleRule.EBATTLE_RULE_STATE.MissionCheck_1);
                        return;
                    }
                    this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.MissionCheck_1;
                }
            }
        }
        return;
    }

    public void NotifyPassiveSkillEnd_PreMissionCheck_3(int LAGADCPBHJG)
    {
        bool bVar1;
        int iVar2;

        if ((this.AGIGKBCNFEH) == (EBATTLE_RULE_STATE.ActivePassive_PreMissionCheck_3))
        {
            bVar1 = this.JDDEJMHAMBN.Contains(LAGADCPBHJG);
            if (bVar1)
            {
                this.JDDEJMHAMBN.Remove(LAGADCPBHJG);
                iVar2 = this.JDDEJMHAMBN.Count;
                if ((iVar2) < (1))
                {
                    if ((this.LKMMLKABHEH) <= (0.0))
                    {
                        this.SetState(BattleRule.EBATTLE_RULE_STATE.MissionCheck_3);
                        return;
                    }
                    this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.MissionCheck_3;
                }
            }
        }
        return;
    }

    public void NotifyPassiveSkillEnd_TakeTile(BattlePawn AJJEPFPPHON)
    {
        bool bVar1;
        int iVar2;

        if ((this.AGIGKBCNFEH) == (EBATTLE_RULE_STATE.ApplyPassive_ReachDestination))
        {
            bVar1 = this.OBKAPKOJMKJ.Contains(AJJEPFPPHON);
            if (bVar1)
            {
                this.OBKAPKOJMKJ.Remove(AJJEPFPPHON);
                iVar2 = this.OBKAPKOJMKJ.Count;
                if ((iVar2) < (1))
                {
                    if ((this.LKMMLKABHEH) <= (0.0))
                    {
                        this.SetState(BattleRule.EBATTLE_RULE_STATE.Check_SkillReAct);
                        return;
                    }
                    this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.Check_SkillReAct;
                }
            }
        }
        return;
    }

    public void NotifyPassiveSkillEnd_TurnEnd2(int LAGADCPBHJG)
    {
        bool bVar1;
        int iVar2;

        if ((this.AGIGKBCNFEH) == (EBATTLE_RULE_STATE.ActivePassive_TurnEnd2))
        {
            bVar1 = this.JCEGFDOBAAL.Contains(LAGADCPBHJG);
            if (bVar1)
            {
                this.JCEGFDOBAAL.Remove(LAGADCPBHJG);
                iVar2 = this.JCEGFDOBAAL.Count;
                if ((iVar2) < (1))
                {
                    if ((this.LKMMLKABHEH) <= (0.0))
                    {
                        this.SetState(BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd3);
                        return;
                    }
                    this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnEnd3;
                }
            }
        }
        return;
    }

    public void NotifyPassiveSkillEnd_TurnEnd4(int LAGADCPBHJG)
    {
        bool bVar1;
        int iVar2;

        if ((this.AGIGKBCNFEH) == (EBATTLE_RULE_STATE.ActivePassive_TurnEnd4))
        {
            bVar1 = this.JGGACKEACGB.Contains(LAGADCPBHJG);
            if (bVar1)
            {
                this.JGGACKEACGB.Remove(LAGADCPBHJG);
                iVar2 = this.JGGACKEACGB.Count;
                if ((iVar2) < (1))
                {
                    if ((this.LKMMLKABHEH) <= (0.0))
                    {
                        this.SetState(BattleRule.EBATTLE_RULE_STATE.ActivePassive_PreMissionCheck_3);
                        return;
                    }
                    this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.ActivePassive_PreMissionCheck_3;
                }
            }
        }
        return;
    }

    public void NotifyRoundStartPassiveEnd(int LAGADCPBHJG)
    {
        int iVar1;

        this.MIABLBBPFOC.Remove(LAGADCPBHJG);
        iVar1 = this.MIABLBBPFOC.Count;
        if ((iVar1) < (1))
        {
            if ((this.LKMMLKABHEH) <= (0.0))
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.StartTurn);
                return;
            }
            this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.StartTurn;
        }
        return;
    }

    public void NotifyTurnStartPassiveEnd(int LAGADCPBHJG)
    {
        int iVar1;

        this.EMBOANCFHAL.Remove(LAGADCPBHJG);
        iVar1 = this.EMBOANCFHAL.Count;
        if ((iVar1) < (1))
        {
            if ((this.LKMMLKABHEH) <= (0.0))
            {
                this.SetState(BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnStart1);
                return;
            }
            this.MHGKEHIOKCN = BattleRule.EBATTLE_RULE_STATE.ActivePassive_TurnStart1;
        }
        return;
    }

    public void ReachedDestinationPawnUID_ThisTurn(BattlePawn AJJEPFPPHON)
    {
        bool bVar1;
        bVar1 = this.OBKAPKOJMKJ.Contains(AJJEPFPPHON);
        if (bVar1)
        {
            return;
        }
        this.OBKAPKOJMKJ.Add(AJJEPFPPHON);
        return;
    }

    public void ReduceCurrentRoundLimitTurnCount(int BFIPFFPCNML)
    {
        this.ECHLHPKPELI.ReduceCurrentRoundLimitTurnCount(BFIPFFPCNML);
        return;
    }

    public int GetSuddenDeathValue()
    {
        return this.ANIOFNGELKE;
    }

    public IEnumerator RemoveSpellByEnableTurn()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2;
        BattlePartyManager this_00;
        BattleParty this_01;
        BattlePawn pBVar3;
        int IDMNGAEOCBB;
        int iVar4;
        BattleRule pBVar5;
        TurnManager this_02;

        BattleParty LBEHPCKFCGG = null;
        int MGNKOEPJMPK = 0;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                iVar4 = MGNKOEPJMPK;
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                pBVar5 = this;
                this_00 = BattlePartyManager.Instance;
                this_02 = pBVar5.ECHLHPKPELI;
                iVar2 = this_02.GetCurrentTurnPartyUID();
                this_01 = this_00.GetPartyByUID(iVar2);
                LBEHPCKFCGG = this_01;
                iVar2 = this_01.GetMemberCount(false, false);
                MGNKOEPJMPK = iVar2;
                if ((iVar2) < (1))
                {
                    yield break;
                }
                IDMNGAEOCBB = 0;
                do
                {
                    pBVar3 = LBEHPCKFCGG.GetMemberByIndex(IDMNGAEOCBB, false, false);
                    pBVar3.RemoveAppliedSpell_EnableTurn();
                    iVar4 = MGNKOEPJMPK;
                    IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                } while ((IDMNGAEOCBB) < (iVar4));
            }
            if ((0) < (iVar4))
            {
                iVar4 = 0;
                do
                {
                    pBVar3 = LBEHPCKFCGG.GetMemberByIndex(iVar4, false, false);
                    bVar1 = pBVar3.IsDamageAction_ForceMove();
                    if (bVar1)
                    {
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                    bVar1 = pBVar3.IsAttackAction_ForceMove();
                    if (bVar1)
                    {
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                    iVar4 = (iVar4) + (1);
                } while ((iVar4) < (MGNKOEPJMPK));
            }
            yield break;
        }
    }

    public void DoGameEnd()
    {
        TimeController this_00;
        BattlePartyManager this_01;
        BattleParty this_02;

        this_00 = TimeController.Instance;
        this_00.NotifyGamePause(false);
        this_01 = BattlePartyManager.Instance;
        this_02 = this_01.GetUserParty();
        this_02.DisActiveControllerForGameEnd();
        return;
    }

    public IEnumerator ContinueOK()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        ushort uVar1;
        bool bVar2;
        EPARTY_TYPE GVar3;
        int iVar4;
        UI_Battle pUVar5;
        BattlePartyManager pBVar6;
        BattlePawn pBVar7;
        BattleParty pBVar8;
        List<int> this_00;
        BattlePawnStatus this_01;
        WaitForSeconds pWVar9;
        BattleRule this_02;
        int iVar10;
        Vector2 VVar11;

        int ONEKJAAPBJB = 0;
        AppliedSpellStr EDEHOFANJPK = new();

        while (true)
        {
            this_02 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                iVar10 = (ONEKJAAPBJB) + (1);
                ONEKJAAPBJB = iVar10;
                goto LAB_0173dda4;
            }
            if ((DKPPOLODFOJ) != (0))
            {
                yield break;
            }
            DKPPOLODFOJ = -(1);
            this_02.ECHLHPKPELI.SetContinueInfo();
            pUVar5 = UI_Battle.Instance;
            pUVar5.ShowIngameUI(true);
            pUVar5 = UI_Battle.Instance;
            pUVar5.ClickAuto(false);
            pBVar6 = BattlePartyManager.Instance;
            pBVar7 = pBVar6.GetPawnByUID(this_02.LHCDPIOFCHH, false);
            bVar2 = pBVar7 != null;
            if (bVar2)
            {
                GVar3 = pBVar7.GetPartyType();
                if (GVar3 != (GameDefine.EPARTY_TYPE.ENEMY))
                {
                    GVar3 = pBVar7.GetPartyType();
                    if (GVar3 != (GameDefine.EPARTY_TYPE.ENEMY_FRIEND))
                    {
                        goto LAB_0173dd8c;
                    }
                }
                bVar2 = pBVar7.IsFixedMoveType();
                if (!(bVar2))
                {
                    bVar2 = pBVar7.IsAppliedSpell_NotMove();
                    if (!(bVar2))
                    {
                        bVar2 = pBVar7.IsMoveLock();
                        if (!(bVar2))
                        {
                            VVar11 = pBVar7.GetStandTile();
                            pBVar7.GotoState_MoveToTile(VVar11);
                        }
                    }
                }
            }
        LAB_0173dd8c:
            EDEHOFANJPK = new();
            iVar10 = 0;
        LAB_0173dda4:
            pBVar6 = BattlePartyManager.Instance;
            pBVar8 = pBVar6.GetUserParty();
            iVar4 = pBVar8.GetMemberCount(true, true);
            if ((iVar4) <= (iVar10))
            {
                pBVar6 = BattlePartyManager.Instance;
                this_00 = pBVar6.GetCurrentRoundFoeAllPawnUIDList(GameDefine.EPARTY_TYPE.USER, false);
                iVar10 = 0;
                while (true)
                {
                    iVar4 = this_00.Count;
                    if ((iVar4) <= (iVar10))
                    {
                        break;
                    }
                    pBVar6 = BattlePartyManager.Instance;
                    iVar4 = this_00[iVar10];
                    pBVar7 = pBVar6.GetPawnByUID(iVar4, true);
                    pBVar7.ResetWaitingCoolTime_DungeonContinue();
                    iVar10 = (iVar10) + (1);
                }
                this_02.BHNMCGHAKCF.Clear();
                this_02.LCKBFMIHMMP.Clear();
                if ((this_02.EJAANKGCLHA) != (null))
                {
                    this_02.EJAANKGCLHA.Clear();
                    this_02.GotoState(BattleRule.EBATTLE_RULE_STATE.EndTurn);
                    yield break;
                }
            }
            pBVar6 = BattlePartyManager.Instance;
            pBVar8 = pBVar6.GetUserParty();
            pBVar7 = pBVar8.GetMemberByIndex(ONEKJAAPBJB, true, true);
            iVar4 = pBVar7.GetUID();
            EDEHOFANJPK.mSourcePawnUID = iVar4;
            pBVar7.SetShouldResetMutation(true);
            pBVar7.ResetMutation();
            pBVar6 = BattlePartyManager.Instance;
            pBVar8 = pBVar6.GetUserParty();
            pBVar7 = pBVar8.GetMemberByIndex(ONEKJAAPBJB, true, true);
            this_01 = pBVar7.GetStatus();
            iVar4 = this_01.GetHPValue_Origin();
            pBVar7.GotoState_Revival(ref EDEHOFANJPK, iVar4, 100, true);
            pWVar9 = this_02.GLFJMAKKJLH;
            DKPPOLODFOJ = 1;
            HNDLHAEMIJF = pWVar9;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void NotifyEndDirection_RoundPawns()
    {
        int iVar2;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        Pawn this_02;
        BattlePawn this_03;
        Stage pSVar3;
        int index;

        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetCurrentRoundAllPawnList(false);
        index = 0;
        while (true)
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (index))
            {
                pSVar3 = Stage.Instance;
                pSVar3.HideAttackRange(true);
                pSVar3 = Stage.Instance;
                pSVar3.HideAttackRange(false);
                return;
            }
            pSVar3 = Stage.Instance;
            this_02 = this_01[index];
            iVar2 = this_02.GetUID();
            if ((pSVar3) == (null))
            {
                break;
            }
            pSVar3.HideWarningTileEffect(iVar2);
            this_03 = this_01[index];
            this_03.ResetDimmed();
            index = (index) + (1);
        }
    }

    public void StartSuccessRoundForTutorial()
    {
        this.IMAEGAIDDAA = false;
        this.BKAFKPIDALF = true;
        if ((this.AGIGKBCNFEH) == EBATTLE_RULE_STATE.Decide)
        {
            this.CheckRoundEnd();
            return;
        }
        return;
    }

    public void NotifyBattleDecideEnd(int GAOMHIDIAED, int JAGFKANNONE, int OPDMOBPPOEK, Vector2 ODLFELLHJPK)
    {
        bool bVar1;
        EPARTY_TYPE ALPCFOBOJJK;
        int iVar2;
        int uVar3;
        BattlePartyManager pBVar4;
        BattlePawn this_00;
        List<int> this_01;
        UPTutorialManager this_02;
        RandomClass this_03;
        EBATTLE_RULE_STATE BJEPGOLHPMH;
        Dictionary<int, int> this_04;
        BattlePawnSkillStr GStack_118;

        int pMVar5 = JAGFKANNONE;
        this.BKMHMGGJMHI = JAGFKANNONE;
        this.LHCDPIOFCHH = GAOMHIDIAED;
        this.GGEBJLBMPCG = OPDMOBPPOEK;
        this.JBMHLKKICAG.x = ODLFELLHJPK.x;
        this.JBMHLKKICAG.y = ODLFELLHJPK.y;
        pBVar4 = BattlePartyManager.Instance;
        this_00 = pBVar4.GetPawnByUID(GAOMHIDIAED, true);
        GStack_118 = this_00.GetNormalSkill(OPDMOBPPOEK, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        if ((GStack_118.mTargetTypeEnum) == ESKILL_TARGET_TYPE.RANDOM_FOE)
        {
            pBVar4 = BattlePartyManager.Instance;
            ALPCFOBOJJK = this_00.GetPartyType();
            this_01 = pBVar4.GetCurrentRoundFoeAllPawnUIDList(ALPCFOBOJJK, false);
            iVar2 = this_01.Count;
            if ((0) < (iVar2))
            {
                this_02 = UPTutorialManager.Instance;
                bVar1 = this_02.IsRunning;
                if (bVar1)
                {
                    iVar2 = 0;
                }
                else
                {
                    this_03 = RandomClass.Instance;
                    iVar2 = this_01.Count;
                    iVar2 = this_03.Random_BaseInt(0, iVar2, true);
                }
                uVar3 = this_01[iVar2];
                pMVar5 = uVar3;
                this.BKMHMGGJMHI = uVar3;
            }
        }
        if ((0) < (GStack_118.mWaitingCoolTime_Origin))
        {
            bVar1 = this.LCKBFMIHMMP.ContainsKey(GAOMHIDIAED);
            this_04 = this.LCKBFMIHMMP;
            if (bVar1)
            {
                this_04[GAOMHIDIAED] = pMVar5;
            }
            else
            {
                this_04.Add(GAOMHIDIAED, pMVar5);
            }
        }
        if (((this.FDMIJBFFOMO) < (1)) || ((this.ILMFGJIKHDK) < (0)))
        {
            if ((0.0) < (this.LKMMLKABHEH))
            {
                iVar2 = 0x13;
                this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                return;
            }
            BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.Check_PrepareWaitingCoolSkill;
        }
        else
        {
            if ((0.0) < (this.LKMMLKABHEH))
            {
                iVar2 = 0x15;
                this.MHGKEHIOKCN = (EBATTLE_RULE_STATE)iVar2;
                return;
            }
            BJEPGOLHPMH = BattleRule.EBATTLE_RULE_STATE.AttackerAction;
        }
        this.SetState(BJEPGOLHPMH);
        return;
    }
}