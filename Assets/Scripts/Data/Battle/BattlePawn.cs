using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Tutorial;
using UnityEngine;
using static BattleRule;
using static GameDefine;
using static hive.ResultAPI;
using static UI_Battle_Timebar;

public class BattlePawn : Pawn
{
    private IDictionary<int, GameDefine.AppliedSpellStr> JJOEMLCGIMD;
    private int GJKDCMJNDBP;
    private List<int> KKEMOBHOFIG;
    private Attack_EachHitStr HBMPLFNKPJN;
    private Attack_EachTurnStr NNAHCJADDMG;
    private int FEHBLIEOIKF;
    private BattleParty NANFFHOGDFA;
    private BattleParty NJOPLFPJECE;
    private Vector3 FNDIKFBAFNO;
    private Vector3 FLMOMBNOFBN;
    private Vector2 OHGNJPIAOCK;
    private float CLJGOFKEGAL;
    private float FGMNIPGGIJI;
    private float JOOOHBOHIBF;
    private float BHGLJKNLACG;
    private int BKMHMGGJMHI;
    private Vector2 JBMHLKKICAG;
    private List<int> DMLNBJEIOFG;
    private List<int> ANIANKGAHCO;
    protected Vector2 IJGKBPCGLHE;
    protected Vector2 LGJNABFPJOO;
    protected GameDefine.EDIRECTION IMFFGKBLLPE;
    protected GameDefine.EDIRECTION PBNDPBLIHGB;
    private Dictionary<GameDefine.ECHAR_ATTACK_RANGE_TYPE, RuntimeAnimatorController> EBFOKDEMEME;
    private BattlePawnStatus MMPFLGMBAPB;
    private WeakReference NONNBLMABGL;
    private WeakReference GAJMFDHFLNB;
    private int JCCLLCJGJPK;
    private Color DLPFNIMBOGH;
    private Color FFFFIDGOGJH;
    private Color FNHFNDHFHGO;
    private float KLNPKIPNDLH;
    private float IFLCDFNCKLP;
    private float CGMIPHHPJBF;
    private float BKAFIKJKGBB;
    private int KEFKGKBLMMM;
    public bool mIsCharming;
    public bool mIsEnd_Pattern_Hackle;
    private int KOIBBIEFNBK;
    private List<int> LGCDFPOECPD;
    private bool GANCMFAKGLK;
    private bool JPJEGFMPCKA;
    private int CHFBJOODFDA;
    private bool JKKLPKDBPGB;
    private bool OKGAJHKLCFI;
    private BattlePawnBattleToolScript KJNHGFKHHNH;
    private bool DJFLPOHGHPB;
    private bool DCDHLGMLPGF;
    private bool NODDHCDNGOB;
    private int LKDCBGNAKFA;
    private bool HNPPEIEFIBP;
    public BattlePawnDebug mPawnDebug;
    private Damage_EachHitStr MNAMJEADIGA;
    private Damage_EachTurnStr HGFMODNPJIB;
    private GameDefine.DamageStr CEAFDPFOPLJ;
    private List<AttackSkillEffectByDistanceStr> HKDHALCIFLM;
    private bool KIOKJOCPCDD;
    private int ICNMLCPMIOL;
    protected CharacterDataExtend OMBLHLAIHNM;
    protected List<ShaderEffect> BDLEMGECBOO;
    private int LDGHLMLGEDA;
    private int EOHNANGOKMH;
    private GameDefine.ECHARACTER_TYPE CNAHPPGCNJK;
    private GameDefine.ECHAR_ATTACK_RANGE_TYPE GDOBJHAKGOO;
    private GameDefine.ECHAR_ATTACK_RANGE_TYPE NGKBPOHCEEK;
    private GameDefine.EMOVE_TYPE AHNIGPPJMFD;
    private bool DEGAJBKMGBJ;
    private int DEPLMIPMEHL;
    private int HHGNCMGPENA;
    private List<Vector2> HDGPMPMHMDM;
    private bool PKOPBFLHNKH;
    private int KNGCPLMDPHP;
    private int KGIDGKBLEBK;
    private int EBCMEJLEDOD;
    private string IICCPJNFLGF;
    private string HCODINIGNBJ;
    private string LKKFHMNGMGG;
    private bool FHIFAHKKLOB;
    private int NOLBLLLMFOP;
    private bool NHKOIDDFDIO;
    private bool AOMKIANLPOL;
    private bool CJIENGEGLPA;
    private bool EMMBLDAMCAD;
    private bool HPKHNKBGPMK;
    private Transform ODOBJCMIOMG;
    private Vector3 LEIHBCALGMG;
    private List<Vector2> MMIABAIGEOA;
    private Vector3 MKDMDIENKFG;
    private bool GBJHNKMFHOE;
    private bool KGHDLGJPMPD;
    private bool LAPHLPPJJAC;
    private bool IGFKHOJFBHF;
    private bool PKHJEFKNLML;
    private bool PEFNAJAEHKP;
    private bool NMBBDDEMAEI;
    private bool BOHHNKHIOPB;
    private bool LEKIMCPDPCN;
    private bool LHFIODPLBDK;
    private int BGECPCPDJOO;
    private List<GameDefine.EquipmentObj> PKOOCEEBHMC;
    private int BMBCDADEEHF;
    private int HHIGPAHGHJK;
    private int DFGDJIDEKCK;
    private GameDefine.EMultiHPType JPMNCCHDPCE;
    private bool MMGJMHPIODN;
    private int LKCDLGDIHND;
    public List<GameDefine.BattlePawnSkillStr> mNormalSkillList;
    public List<GameDefine.BattlePawnSkillStr> mEquipmentSkillList;
    public GameDefine.BattlePawnSkillStr mCoopAttackSkill;
    public List<GameDefine.BattlePawnSkillStr> mNormalSkillListBackUpForWave;
    protected int MGJLADPGLFP;
    private bool NMINJKNFJOH;
    private int ALFLBKBBMEO;
    private bool MGMFIFBCCOB;
    private List<int> CCAEJDGMNNK;
    private int CCOOCIOIOFN;
    private int DLJNFEBAMNC;
    private int INLCPNGDENN;
    private int EKDEBKFFKGF;
    private int CNFKNGGHJAB;
    private int KPBAOMJDLFL;
    private int OLOKMNNEMML;
    private int LJNCOFKGPEM;
    private int FDAKPCLMKNE;
    private int FGOKDDEMIJL;
    private int AIKKLPEMENL;
    private int KOOPGLEAAPO;
    private int BDBJJHJCDCF;
    private int EPFIGILHDNA;
    private List<BlankTileInfo> GAAKJNLIGHF;
    private EffectData[] AJEMMEHIELC;
    private EffectData[] OMJMKIBGEIF;
    private const int KILPHJAOKPE = 5;
    private const int HGNDJJGDMPD = 10;
    private BattlePawn JMMIEJEANBO;
    private Coroutine KIAPJCNAGBN;
    private GameDefine.EBATTLE_PAWN_STATE AGIGKBCNFEH;
    private Dictionary<GameDefine.EBATTLE_PAWN_STATE, BattlePawnState> IDPBNPEDBKM;
    private GameDefine.DamageStr FEGDGIOCCEK;
    private Coroutine IHHIDEFPDJB;
    private bool KDCGDDPHEHG;
    private bool NGNCHKBNHMA;
    private bool IKPECOHMICK;
    private int KPADMFEBCLK;

    private static ETILE_SHOW_COLOR_TYPE[] DAT_03569560 = 
    {
        ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_SKILL_ENEMY, ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_SKILL_FRIEND,
        ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_SKILL_ENEMY, ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_SKILL_FRIEND
    };

    public Damage_EachTurnStr DamageEachTurn
    {
        get => HGFMODNPJIB;
    }

    public enum ESPELL_APPLY_RESULT_TYPE
    {
        NONE = 0,
        SUCCESS = 1,
        FAIL = 2
    }

    public struct Attack_EachHitStr
    {
        public bool mIsDamageHit;
        public bool mIsCriticalDamageHit;
        public bool mTargetDead;
        public List<int> mTargetUIDList;
        public List<GameDefine.EEQUIPMENT_SKILLTYPE> mEquipmentSkillTypeList;
        public List<int> mCurrentHitSpellTargetUIDListForChangeAction;
        public Dictionary<int, int> mTotalDamageDictionary;
        public List<GameDefine.ESPELL_TYPE> mAddSpellTableTypeList;
    }

    public struct Attack_EachTurnStr
    {
        public List<int> mDamagedTargetUIDList;
        public List<int> mCoopJoinTargetUIDList;
        public List<int> mDieTargetUIDList;
        public bool mIsForceMove;
        public bool mIsDoingAttack;
        public bool mIsDoingDelayDamage;
        public int mAverageHpRate;
        public List<Projectile> mFireProjectileList;
        public bool mIsActivePowerHit;
        public int mTotalDamage;
        public int mTotalDamageInOneSkill;
        public bool mIsUseDamageSkill;
        public bool mIsHide;
    }

    public struct Damage_EachHitStr
    {
        public bool mIsDamaged;
        public bool mIsCriticalDamaged;
        public bool mIsReflectDamaged;
        public List<GameDefine.AppliedSpellStr> mAppliedSpellList;
        public bool mIsFinalDamage;
        public List<GameDefine.ESPELL_TYPE> mAddSpellTypeList;
        public int mDamageValue;
        public int mAttackerPawnUID;
        public int mDamageSkillAttackerUID;
        public int mShareDamageValue;
        public GameDefine.AppliedSpellStr mBloodSuckSpell;
        public int mBloodSuckValue;
        public bool mIsFreeze;
        public bool mIsStun;
        public bool mIsStone;
    }

    public struct Damage_EachTurnStr
    {
        public bool mIsDamaged;
        public bool mIsCriticalDamaged;
        public int mDamageSkillAttackerUID;
        public bool mIsKeepDamage;
        public bool mIsBombDamage;
        public bool mIsDamageAction;
        public bool mIsForceMove;
        public bool mIsDie;
        public int mFreezeCount;
        public int mStunCount;
        public int mStoneCount;
    }

    private struct AttackSkillEffectByDistanceStr
    {
        public string mEventName;
        public bool mIsActive;
        public float mStartTime;
        public int mPlayIndex;
        public int mPlayMaxCount;
        public List<List<Vector2>> mPlayTileList;
        public List<List<EffectData>> mEffectList;
    }

    public enum EPRESPELL_APPLIED_TYPE
    {
        NONE = 0,
        SUCCESS = 1,
        FAIL = 2
    }

    public struct BlankTileInfo
    {
        public int nEffectIndex;
        public Vector2 mVecBlankTile;
    }

    public BattlePawnStatus GetStatus()
    {
        WeakReference pWVar2;
        BattlePawnStatus pBVar3;

        pWVar2 = this.NONNBLMABGL;
        if ((pWVar2) == (null))
        {
            LogClass.DebugLogError("GetStatus reference was null", null);
        }
        else
        {
            pBVar3 = pWVar2.Target as BattlePawnStatus;
            return pBVar3;
        }
        return null;
    }

    internal void PreLoadResource(int LGHLBLDKGKP)
    {
        throw new NotImplementedException();
    }

    public BattlePawn()
    {
        this.BDLEMGECBOO = new();
    }

    public BattlePawnResource GetResourceInfo()
    {
        BattlePawnResource pBVar2;
        WeakReference pWVar3;

        pWVar3 = this.GAJMFDHFLNB;
        if ((pWVar3) != (null))
        {
            pBVar2 = pWVar3.Target as BattlePawnResource;
            return pBVar2;
        }
        return null;
    }

    public bool IsDead()
    {
        int iVar1;
        BattlePawnStatus this_00;
        this_00 = this.GetStatus();
        iVar1 = this_00.GetHPValue_Current();
        return (iVar1) < (1);
    }

    public GameDefine.ECHARACTER_TYPE GetCharacterTypeEnum()
    {
        return this.CNAHPPGCNJK;
    }

    public bool IsFixedMoveType()
    {
        if ((this.AHNIGPPJMFD) == GameDefine.EMOVE_TYPE.FIXED)
        {
            return true;
        }
        return (this.AHNIGPPJMFD) == GameDefine.EMOVE_TYPE.FIXED_GIMMICK;
    }

    public GameDefine.EPARTY_TYPE GetPartyType()
    {
        EPARTY_TYPE GVar1;
        GVar1 = this.NJOPLFPJECE.GetPartyType();
        return GVar1;
    }

    public GameDefine.EPARTY_TYPE GetPartyType_Origin()
    {
        int AGPPIFAPBJM;
        EPARTY_TYPE GVar1;
        BattlePartyManager this_00;

        this_00 = BattlePartyManager.Instance;
        AGPPIFAPBJM = this.GetPartyUID_Origin();
        GVar1 = this_00.GetPartyType(AGPPIFAPBJM);
        return GVar1;
    }

    public int GetPartyUID_Origin()
    {
        int iVar1;
        iVar1 = this.NANFFHOGDFA.GetUID();
        return iVar1;
    }

    public GameDefine.EMOVE_TYPE GetMoveTypeEnum()
    {
        return this.AHNIGPPJMFD;
    }

    public bool IsSummoned()
    {
        return this.JPJEGFMPCKA;
    }

    public bool IsSummonPawn()
    {
        return this.GANCMFAKGLK;
    }

    public Vector2 GetBossTargetMarkUIOffset()
    {
        Vector2 VVar1;
        VVar1 = this.EHOLBFPCOKE.GetBossTargetMarkUIOffset();
        return VVar1;
    }

    public int GetMultiHPCount_Current()
    {
        return this.DFGDJIDEKCK;
    }

    public int GetCurrentLevel()
    {
        return this.HHGNCMGPENA;
    }
    public int GetPartyUID()
    {
        int iVar1;
        iVar1 = this.NJOPLFPJECE.GetUID();
        return iVar1;
    }
    public GameDefine.EMultiHPType GetMultiHPType()
    {
        return this.JPMNCCHDPCE;
    }

    public AppliedSpellStr GetAppliedSpellBySpellType(ESPELL_TYPE CHIBKDCMKAF)
    {
        bool uVar6;
        IDictionary<int, AppliedSpellStr> pIVar10;
        AppliedSpellStr auStack_588;
        KeyValuePair<int, AppliedSpellStr> auStack_3d0;
        KeyValuePair<int, AppliedSpellStr> auStack_210;

        auStack_210 = new();
        pIVar10 = this.JJOEMLCGIMD;
        if ((pIVar10) == (null))
        {
            return new();
        }

        var plVar2 = pIVar10.GetEnumerator();
        do
        {
            uVar6 = plVar2.MoveNext();
            if (uVar6 == false)
            {
                return new();
            }
            auStack_3d0 = plVar2.Current;
            auStack_210 = auStack_3d0;
            auStack_588 = auStack_210.Value;
        } while ((auStack_588.mSpellInfo.mTypeEnum) != (CHIBKDCMKAF));
        auStack_3d0 = plVar2.Current;
        auStack_210 = auStack_3d0;
        auStack_588 = auStack_210.Value;
        return auStack_210.Value;
    }

    public GameDefine.ECHAR_ATTACK_RANGE_TYPE GetAttackRangeTypeEnum()
    {
        return this.GDOBJHAKGOO;
    }

    public BattlePawnSkillStr GetNormalSkill(int IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE KDIONFLLCFM)
    {
        int iVar1;
        List<int> this_00;
        object[] pOVar2;
        string pSVar5;
        List<BattlePawnSkillStr> this_01;
        int iVar7;
        string ppSVar8;
        int local_110;
        int local_10c;
        BattlePawnSkillStr local_108;

        this_00 = new();
        if ((KDIONFLLCFM) == (GameDefine.ESKILL_DIVIDE_TYPE.ALL))
        {
            if ((-(1)) < (IDMNGAEOCBB))
            {
                iVar1 = this.mNormalSkillList.Count;
                if ((IDMNGAEOCBB) < (iVar1))
                {
                    this_01 = this.mNormalSkillList;
                    return this_01[IDMNGAEOCBB];
                }
                pOVar2 = new object[8];
                pOVar2[0] = "BattlePawn GetNormalSkill unk message 3 (actualIndex) : ";
                pSVar5 = this.name;
                pOVar2[1] = pSVar5;
                pOVar2[2] = ", actualIndex = ";
                pOVar2[3] = IDMNGAEOCBB.ToString();
                pOVar2[4] = ", skillIndexList Count = ";
                local_10c = this_00.Count;
                pOVar2[5] = local_10c.ToString();
                pOVar2[6] = ", NormalSkillList Count = ";
                local_110 = this.mNormalSkillList.Count;
                pOVar2[7] = local_110.ToString();
                pSVar5 = string.Concat(pOVar2);
                LogClass.DebugLogWarning(pSVar5, null);
                this_01 = this.mNormalSkillList;
                IDMNGAEOCBB = 0;
                return this_01[IDMNGAEOCBB];
            }
        }
        else
        {
            if ((KDIONFLLCFM) == (GameDefine.ESKILL_DIVIDE_TYPE.PASSIVE))
            {
                iVar7 = 0;
                while (true)
                {
                    iVar1 = this.mNormalSkillList.Count;
                    if ((iVar1) <= (iVar7))
                    {
                        break;
                    }
                    local_108 = this.mNormalSkillList[iVar7];
                    if ((local_108.mIsPassive) != (false))
                    {
                        this_00.Add(iVar7);
                    }
                    iVar7 = (iVar7) + (1);
                }
                if ((IDMNGAEOCBB) < (0))
                {
                    pOVar2 = new object[8];
                    ppSVar8 = "BattlePawn GetNormalSkill unk message 1 (PASSIVE) : ";
                    pOVar2[0] = ppSVar8;
                    pSVar5 = this.name;
                    pOVar2[1] = pSVar5;
                    pOVar2[2] = ", index = ";
                    pOVar2[3] = IDMNGAEOCBB.ToString();
                    pOVar2[4] = ", skillIndexList Count = ";
                    local_10c = this_00.Count;
                    pOVar2[5] = local_10c.ToString();
                    pOVar2[6] = ", NormalSkillList Count = ";
                    local_110 = this.mNormalSkillList.Count;
                    pOVar2[7] = local_110.ToString();
                    pSVar5 = string.Concat(pOVar2);
                    LogClass.DebugLogError(pSVar5, null);
                    IDMNGAEOCBB = this_00[IDMNGAEOCBB];
                    if ((-(1)) < (IDMNGAEOCBB))
                    {
                        iVar1 = this.mNormalSkillList.Count;
                        if ((IDMNGAEOCBB) < (iVar1))
                        {
                            this_01 = this.mNormalSkillList;
                            return this_01[IDMNGAEOCBB];
                        }
                        pOVar2 = new object[8];
                        pOVar2[0] = "BattlePawn GetNormalSkill unk message 3 (actualIndex) : ";
                        pSVar5 = this.name;
                        pOVar2[1] = pSVar5;
                        pOVar2[2] = ", actualIndex = ";
                        pOVar2[3] = IDMNGAEOCBB.ToString();
                        pOVar2[4] = ", skillIndexList Count = ";
                        local_10c = this_00.Count;
                        pOVar2[5] = local_10c.ToString();
                        pOVar2[6] = ", NormalSkillList Count = ";
                        local_110 = this.mNormalSkillList.Count;
                        pOVar2[7] = local_110.ToString();
                        pSVar5 = string.Concat(pOVar2);
                        LogClass.DebugLogWarning(pSVar5, null);
                        this_01 = this.mNormalSkillList;
                        IDMNGAEOCBB = 0;
                        return this_01[IDMNGAEOCBB];
                    }
                    pOVar2 = new object[8];
                    pOVar2[0] = "BattlePawn GetNormalSkill unk message 3 (actualIndex) : ";
                    pSVar5 = this.name;
                    pOVar2[1] = pSVar5;
                    pOVar2[2] = ", actualIndex = ";
                    pOVar2[3] = IDMNGAEOCBB.ToString();
                    pOVar2[4] = ", skillIndexList Count = ";
                    local_10c = this_00.Count;
                    pOVar2[5] = local_10c.ToString();
                    pOVar2[6] = ", NormalSkillList Count = ";
                    local_110 = this.mNormalSkillList.Count;
                    pOVar2[7] = local_110.ToString();
                    pSVar5 = string.Concat(pOVar2);
                    LogClass.DebugLogWarning(pSVar5, null);
                    this_01 = this.mNormalSkillList;
                    IDMNGAEOCBB = 0;
                    return this_01[IDMNGAEOCBB];
                }
                iVar1 = this_00.Count;
                if ((iVar1) <= (IDMNGAEOCBB))
                {
                    pOVar2 = new object[8];
                    ppSVar8 = "BattlePawn GetNormalSkill unk message 1 (PASSIVE) : ";
                    pOVar2[0] = ppSVar8;
                    pSVar5 = this.name;
                    pOVar2[1] = pSVar5;
                    pOVar2[2] = ", index = ";
                    pOVar2[3] = IDMNGAEOCBB.ToString();
                    pOVar2[4] = ", skillIndexList Count = ";
                    local_10c = this_00.Count;
                    pOVar2[5] = local_10c.ToString();
                    pOVar2[6] = ", NormalSkillList Count = ";
                    local_110 = this.mNormalSkillList.Count;
                    pOVar2[7] = local_110.ToString();
                    pSVar5 = string.Concat(pOVar2);
                    LogClass.DebugLogError(pSVar5, null);
                    IDMNGAEOCBB = this_00[IDMNGAEOCBB];
                    if ((-(1)) < (IDMNGAEOCBB))
                    {
                        iVar1 = this.mNormalSkillList.Count;
                        if ((IDMNGAEOCBB) < (iVar1))
                        {
                            this_01 = this.mNormalSkillList;
                            return this_01[IDMNGAEOCBB];
                        }
                        pOVar2 = new object[8];
                        pOVar2[0] = "BattlePawn GetNormalSkill unk message 3 (actualIndex) : ";
                        pSVar5 = this.name;
                        pOVar2[1] = pSVar5;
                        pOVar2[2] = ", actualIndex = ";
                        pOVar2[3] = IDMNGAEOCBB.ToString();
                        pOVar2[4] = ", skillIndexList Count = ";
                        local_10c = this_00.Count;
                        pOVar2[5] = local_10c.ToString();
                        pOVar2[6] = ", NormalSkillList Count = ";
                        local_110 = this.mNormalSkillList.Count;
                        pOVar2[7] = local_110.ToString();
                        pSVar5 = string.Concat(pOVar2);
                        LogClass.DebugLogWarning(pSVar5, null);
                        this_01 = this.mNormalSkillList;
                        IDMNGAEOCBB = 0;
                        return this_01[IDMNGAEOCBB];
                    }
                    pOVar2 = new object[8];
                    pOVar2[0] = "BattlePawn GetNormalSkill unk message 3 (actualIndex) : ";
                    pSVar5 = this.name;
                    pOVar2[1] = pSVar5;
                    pOVar2[2] = ", actualIndex = ";
                    pOVar2[3] = IDMNGAEOCBB.ToString();
                    pOVar2[4] = ", skillIndexList Count = ";
                    local_10c = this_00.Count;
                    pOVar2[5] = local_10c.ToString();
                    pOVar2[6] = ", NormalSkillList Count = ";
                    local_110 = this.mNormalSkillList.Count;
                    pOVar2[7] = local_110.ToString();
                    pSVar5 = string.Concat(pOVar2);
                    LogClass.DebugLogWarning(pSVar5, null);
                    this_01 = this.mNormalSkillList;
                    IDMNGAEOCBB = 0;
                    return this_01[IDMNGAEOCBB];
                }
                IDMNGAEOCBB = this_00[IDMNGAEOCBB];
                if ((-(1)) < (IDMNGAEOCBB))
                {
                    iVar1 = this.mNormalSkillList.Count;
                    if ((IDMNGAEOCBB) < (iVar1))
                    {
                        this_01 = this.mNormalSkillList;
                        return this_01[IDMNGAEOCBB];
                    }
                    pOVar2 = new object[8];
                    pOVar2[0] = "BattlePawn GetNormalSkill unk message 3 (actualIndex) : ";
                    pSVar5 = this.name;
                    pOVar2[1] = pSVar5;
                    pOVar2[2] = ", actualIndex = ";
                    pOVar2[3] = IDMNGAEOCBB.ToString();
                    pOVar2[4] = ", skillIndexList Count = ";
                    local_10c = this_00.Count;
                    pOVar2[5] = local_10c.ToString();
                    pOVar2[6] = ", NormalSkillList Count = ";
                    local_110 = this.mNormalSkillList.Count;
                    pOVar2[7] = local_110.ToString();
                    pSVar5 = string.Concat(pOVar2);
                    LogClass.DebugLogWarning(pSVar5, null);
                    this_01 = this.mNormalSkillList;
                    IDMNGAEOCBB = 0;
                    return this_01[IDMNGAEOCBB];
                }
                pOVar2 = new object[8];
                pOVar2[0] = "BattlePawn GetNormalSkill unk message 3 (actualIndex) : ";
                pSVar5 = this.name;
                pOVar2[1] = pSVar5;
                pOVar2[2] = ", actualIndex = ";
                pOVar2[3] = IDMNGAEOCBB.ToString();
                pOVar2[4] = ", skillIndexList Count = ";
                local_10c = this_00.Count;
                pOVar2[5] = local_10c.ToString();
                pOVar2[6] = ", NormalSkillList Count = ";
                local_110 = this.mNormalSkillList.Count;
                pOVar2[7] = local_110.ToString();
                pSVar5 = string.Concat(pOVar2);
                LogClass.DebugLogWarning(pSVar5, null);
                this_01 = this.mNormalSkillList;
                IDMNGAEOCBB = 0;
                return this_01[IDMNGAEOCBB];
            }
            if ((KDIONFLLCFM) == (GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE))
            {
                iVar7 = 0;
                while (true)
                {
                    iVar1 = this.mNormalSkillList.Count;
                    if ((iVar1) <= (iVar7))
                    {
                        break;
                    }
                    local_108 = this.mNormalSkillList[iVar7];
                    if ((local_108.mIsPassive) == (false))
                    {
                        this_00.Add(iVar7);
                    }
                    iVar7 = (iVar7) + (1);
                }
                if ((-(1)) < (IDMNGAEOCBB))
                {
                    iVar1 = this_00.Count;
                    if ((IDMNGAEOCBB) < (iVar1))
                    {
                        IDMNGAEOCBB = this_00[IDMNGAEOCBB];
                        if ((-(1)) < (IDMNGAEOCBB))
                        {
                            iVar1 = this.mNormalSkillList.Count;
                            if ((IDMNGAEOCBB) < (iVar1))
                            {
                                this_01 = this.mNormalSkillList;
                                return this_01[IDMNGAEOCBB];
                            }
                            pOVar2 = new object[8];
                            pOVar2[0] = "BattlePawn GetNormalSkill unk message 3 (actualIndex) : ";
                            pSVar5 = this.name;
                            pOVar2[1] = pSVar5;
                            pOVar2[2] = ", actualIndex = ";
                            pOVar2[3] = IDMNGAEOCBB.ToString();
                            pOVar2[4] = ", skillIndexList Count = ";
                            local_10c = this_00.Count;
                            pOVar2[5] = local_10c.ToString();
                            pOVar2[6] = ", NormalSkillList Count = ";
                            local_110 = this.mNormalSkillList.Count;
                            pOVar2[7] = local_110.ToString();
                            pSVar5 = string.Concat(pOVar2);
                            LogClass.DebugLogWarning(pSVar5, null);
                            this_01 = this.mNormalSkillList;
                            IDMNGAEOCBB = 0;
                            return this_01[IDMNGAEOCBB];
                        }
                        pOVar2 = new object[8];
                        pOVar2[0] = "BattlePawn GetNormalSkill unk message 3 (actualIndex) : ";
                        pSVar5 = this.name;
                        pOVar2[1] = pSVar5;
                        pOVar2[2] = ", actualIndex = ";
                        pOVar2[3] = IDMNGAEOCBB.ToString();
                        pOVar2[4] = ", skillIndexList Count = ";
                        local_10c = this_00.Count;
                        pOVar2[5] = local_10c.ToString();
                        pOVar2[6] = ", NormalSkillList Count = ";
                        local_110 = this.mNormalSkillList.Count;
                        pOVar2[7] = local_110.ToString();
                        pSVar5 = string.Concat(pOVar2);
                        LogClass.DebugLogWarning(pSVar5, null);
                        this_01 = this.mNormalSkillList;
                        IDMNGAEOCBB = 0;
                        return this_01[IDMNGAEOCBB];
                    }
                }
                pOVar2 = new object[8];
                ppSVar8 = "BattlePawn GetNormalSkill unk message 2 (ACTIVE) : ";
                pOVar2[0] = ppSVar8;
                pSVar5 = this.name;
                pOVar2[1] = pSVar5;
                pOVar2[2] = ", index = ";
                pOVar2[3] = IDMNGAEOCBB.ToString();
                pOVar2[4] = ", skillIndexList Count = ";
                local_10c = this_00.Count;
                pOVar2[5] = local_10c.ToString();
                pOVar2[6] = ", NormalSkillList Count = ";
                local_110 = this.mNormalSkillList.Count;
                pOVar2[7] = local_110.ToString();
                pSVar5 = string.Concat(pOVar2);
                LogClass.DebugLogError(pSVar5, null);
                IDMNGAEOCBB = this_00[IDMNGAEOCBB];
                if ((-(1)) < (IDMNGAEOCBB))
                {
                    iVar1 = this.mNormalSkillList.Count;
                    if ((IDMNGAEOCBB) < (iVar1))
                    {
                        this_01 = this.mNormalSkillList;
                        return this_01[IDMNGAEOCBB];
                    }
                    pOVar2 = new object[8];
                    pOVar2[0] = "BattlePawn GetNormalSkill unk message 3 (actualIndex) : ";
                    pSVar5 = this.name;
                    pOVar2[1] = pSVar5;
                    pOVar2[2] = ", actualIndex = ";
                    pOVar2[3] = IDMNGAEOCBB.ToString();
                    pOVar2[4] = ", skillIndexList Count = ";
                    local_10c = this_00.Count;
                    pOVar2[5] = local_10c.ToString();
                    pOVar2[6] = ", NormalSkillList Count = ";
                    local_110 = this.mNormalSkillList.Count;
                    pOVar2[7] = local_110.ToString();
                    pSVar5 = string.Concat(pOVar2);
                    LogClass.DebugLogWarning(pSVar5, null);
                    this_01 = this.mNormalSkillList;
                    IDMNGAEOCBB = 0;
                    return this_01[IDMNGAEOCBB];
                }
                pOVar2 = new object[8];
                pOVar2[0] = "BattlePawn GetNormalSkill unk message 3 (actualIndex) : ";
                pSVar5 = this.name;
                pOVar2[1] = pSVar5;
                pOVar2[2] = ", actualIndex = ";
                pOVar2[3] = IDMNGAEOCBB.ToString();
                pOVar2[4] = ", skillIndexList Count = ";
                local_10c = this_00.Count;
                pOVar2[5] = local_10c.ToString();
                pOVar2[6] = ", NormalSkillList Count = ";
                local_110 = this.mNormalSkillList.Count;
                pOVar2[7] = local_110.ToString();
                pSVar5 = string.Concat(pOVar2);
                LogClass.DebugLogWarning(pSVar5, null);
                this_01 = this.mNormalSkillList;
                IDMNGAEOCBB = 0;
                return this_01[IDMNGAEOCBB];
            }
            IDMNGAEOCBB = 0;
            iVar1 = this.mNormalSkillList.Count;
            if ((IDMNGAEOCBB) < (iVar1))
            {
                this_01 = this.mNormalSkillList;
                return this_01[IDMNGAEOCBB];
            }
        }
        pOVar2 = new object[8];
        pOVar2[0] = "BattlePawn GetNormalSkill unk message 3 (actualIndex) : ";
        pSVar5 = this.name;
        pOVar2[1] = pSVar5;
        pOVar2[2] = ", actualIndex = ";
        pOVar2[3] = IDMNGAEOCBB.ToString();
        pOVar2[4] = ", skillIndexList Count = ";
        local_10c = this_00.Count;
        pOVar2[5] = local_10c.ToString();
        pOVar2[6] = ", NormalSkillList Count = ";
        local_110 = this.mNormalSkillList.Count;
        pOVar2[7] = local_110.ToString();
        pSVar5 = string.Concat(pOVar2);
        LogClass.DebugLogWarning(pSVar5, null);
        this_01 = this.mNormalSkillList;
        IDMNGAEOCBB = 0;
        return this_01[IDMNGAEOCBB];
    }

    public bool IsExistSkillPattern()
    {
        int iVar1;

        iVar1 = this.CCAEJDGMNNK.Count;
        return (0) < (iVar1);
    }

    public AppliedSpellStr GetAppliedSpell(int IDMNGAEOCBB)
    {
        IDictionary<int, AppliedSpellStr> pIVar11;
        bool bVar1;

        pIVar11 = this.JJOEMLCGIMD;
        var pLVar3 = pIVar11.GetEnumerator();
        var iVar10 = 0;
        do
        {
            var uVar6 = pLVar3.MoveNext();
            if (!uVar6)
            {
                return new();
            }
            bVar1 = iVar10 != IDMNGAEOCBB;
            iVar10 = iVar10 + 1;
        } while (bVar1);
        return pLVar3.Current.Value;
    }

    public int GetAppliedSpellCount()
    {
        return this.JJOEMLCGIMD.Count;
    }

    public int GetCharRscId()
    {
        return this.DEPLMIPMEHL;
    }

    public int GetGrade()
    {
        return this.NOLBLLLMFOP;
    }

    public String GetName()
    {
        return this.IICCPJNFLGF;
    }

    public int GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE KDIONFLLCFM)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        BattlePawnSkillStr GStack_e8;

        if ((KDIONFLLCFM) == (GameDefine.ESKILL_DIVIDE_TYPE.ALL))
        {
            if ((this.mNormalSkillList) != (null))
            {
                iVar1 = this.mNormalSkillList.Count;
                return iVar1;
            }
        }
        if ((KDIONFLLCFM) == (GameDefine.ESKILL_DIVIDE_TYPE.PASSIVE))
        {
            iVar3 = 0;
            iVar2 = 0;
            while (true)
            {
                iVar1 = this.mNormalSkillList.Count;
                if ((iVar1) <= (iVar3))
                {
                    break;
                }
                GStack_e8 = this.mNormalSkillList[iVar3];
                iVar3 = (iVar3) + (1);
                iVar2 = (iVar2) + (GStack_e8.mIsPassive ? 1 : 0);
            }
        }
        else if (KDIONFLLCFM == GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE)
        {
            iVar3 = 0;
            iVar2 = 0;
            while (true)
            {
                iVar1 = this.mNormalSkillList.Count;
                if ((iVar1) <= (iVar3))
                {
                    break;
                }
                GStack_e8 = this.mNormalSkillList[iVar3];
                iVar3 = (iVar3) + (1);
                iVar2 = (iVar2) + (GStack_e8.mIsPassive ? 0 : 1);
            }
        }
        else
        {
            iVar2 = 0;
        }
        return iVar2;
    }

    public int GetVisibleNormalSkillCount()
    {
        int iVar1;
        int iVar2;
        int index;
        BattlePawnSkillStr GStack_e8;

        if ((this.mNormalSkillList) != (null))
        {
            iVar1 = this.mNormalSkillList.Count;
            if ((iVar1) < (1))
            {
                iVar2 = 0;
            }
            else
            {
                iVar2 = 0;
                index = 0;
                do
                {
                    GStack_e8 = this.mNormalSkillList[index];
                    index = (index) + (1);
                    iVar2 = (iVar2) + (GStack_e8.mIsHideSkill ? 0 : 1);
                } while ((iVar1) != (index));
            }
            return iVar2;
        }
        return 0;
    }

    public bool IsAwaken()
    {
        return this.FHIFAHKKLOB;
    }

    public bool IsMoveLock()
    {
        return this.DEGAJBKMGBJ;
    }

    public bool IsAppliedSpell(ESPELL_TYPE IEGGLGCEPOI, bool GDIBEPEMODM)
    {
        IEnumerator<KeyValuePair<int, AppliedSpellStr>> plVar2;
        bool uVar6;
        IDictionary<int, AppliedSpellStr> pIVar10;
        AppliedSpellStr auStack_578;
        KeyValuePair<int, AppliedSpellStr> auStack_3c0;
        KeyValuePair<int, AppliedSpellStr> auStack_200;

        pIVar10 = this.JJOEMLCGIMD;
        plVar2 = pIVar10.GetEnumerator();
        if (GDIBEPEMODM)
        {
            do
            {
                do
                {
                    uVar6 = plVar2.MoveNext();
                    if (!uVar6)
                    {
                        return false;
                    }
                    auStack_3c0 = plVar2.Current;
                    auStack_200 = auStack_3c0;
                    auStack_578 = auStack_200.Value;
                } while ((99) < auStack_578.mSpellInfo.mKeepTurn);
                auStack_3c0 = plVar2.Current;
                auStack_200 = auStack_3c0;
                auStack_578 = auStack_200.Value;
            } while (auStack_578.mSpellInfo.mTypeEnum != IEGGLGCEPOI);
        }
        else
        {
            do
            {
                uVar6 = plVar2.MoveNext();
                if (!uVar6)
                {
                    return false;
                }
                auStack_3c0 = plVar2.Current;
                auStack_200 = auStack_3c0;
                auStack_578 = auStack_200.Value;
            } while (auStack_578.mSpellInfo.mTypeEnum != IEGGLGCEPOI);
        }
        return true;
    }

    public bool IsCanAction()
    {
        bool bVar1;

        bVar1 = this.IsAppliedSpell_NotAction();
        if (bVar1)
        {
            bVar1 = false;
        }
        else
        {
            bVar1 = this.IsDead();
            bVar1 = !bVar1;
        }
        return bVar1;
    }

    public bool GetPlayingEffect_Selectable()
    {
        bool bVar1;
        EffectData this_00;
        PawnResource pPVar2;

        pPVar2 = this.HPOFEHFBNFI;
        this_00 = pPVar2.GetCommonEffect(PawnResource.EEffectType.TurnEnable, 0);
        bVar1 = this_00.GetIsPlaying();
        return bVar1;
    }

    public void SetVisibleEffect_Selectable(bool ENHNOMCPAAA)
    {
        bool bVar2;
        BattleController.EControlType BVar3;
        EPARTY_TYPE FBKBDMKMEHE;
        GameDefine.EFRIEND_FOE_TYPE GVar4;
        EffectData this_00;
        BattlePawn OEOJJLABFMK;
        BattlePawn LBGLNKLKCMK;
        string ppSVar6;
        PawnResource pPVar7;
        string ENJMEJBJNEL;
        float APOEDBONDJF;
        EffectData auVar11;
        Vector3 VVar12;

        pPVar7 = this.HPOFEHFBNFI;
        auVar11 = pPVar7.GetCommonEffect(PawnResource.EEffectType.TurnEnable, 0);
        this_00 = auVar11;
        if (!(ENHNOMCPAAA))
        {
            this_00.Stop(false);
            return;
        }
        bVar2 = this.IsDead();
        if ((!(bVar2)) && GetVisible())
        {
            BVar3 = this.NJOPLFPJECE.GetControllerType();
            if ((BVar3) == (BattleController.EControlType.PLAYER))
            {
                FBKBDMKMEHE = this.GetPartyType();
                GVar4 = BattleUtility.IsFriendOrFoe(FBKBDMKMEHE, GameDefine.EPARTY_TYPE.USER);
                ENJMEJBJNEL = String.Empty;
                if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                {
                    VVar12 = Vector3.zero;
                    OEOJJLABFMK = this.GetBattlePawnReference();
                    LBGLNKLKCMK = this.GetBattlePawnReference();
                    APOEDBONDJF = this.GetEffectScale();
                    ppSVar6 = "player_start";
                }
                else
                {
                    VVar12 = Vector3.zero;
                    OEOJJLABFMK = this.GetBattlePawnReference();
                    LBGLNKLKCMK = this.GetBattlePawnReference();
                    APOEDBONDJF = this.GetEffectScale();
                    ppSVar6 = "target_start";
                }
                this_00.Play_2(null, ENJMEJBJNEL, VVar12, OEOJJLABFMK, LBGLNKLKCMK, APOEDBONDJF, new(), false, ppSVar6);
                return;
            }
        }
        return;
    }

    private float GetEffectScale()
    {
        throw new NotImplementedException();
    }

    public BattlePawn GetBattlePawnReference()
    {
        throw new NotImplementedException();
    }

    public bool IsCanUseSkill(bool OKDDNONEIPK, bool CAMEPKAMOFH)
    {
        bool bVar1;
        int iVar2;

        bVar1 = this.IsAppliedSpell_NotAction();
        if ((bVar1) || (((!(OKDDNONEIPK)) && (IsDead() || IsAppliedSpell_NotSkill()))))
        {
            bVar1 = false;
        }
        else
        {
            iVar2 = this.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            bVar1 = (0) < (iVar2);
        }
        return bVar1;
    }

    public bool IsCanMove()
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager this_00;
        BattleParty this_01;

        bVar1 = this.IsAppliedSpell_NotAction();
        if (((!(bVar1)) && !IsAppliedSpell_NotMove() && !IsDead()))
        {
            this_00 = BattlePartyManager.Instance;
            iVar2 = this.GetPartyUID();
            this_01 = this_00.GetPartyByUID(iVar2);
            iVar2 = this_01.GetActionPoint();
            if (((0) < (iVar2)) && ((this.DEGAJBKMGBJ) == (false)))
            {
                return (this.DCDHLGMLPGF) == (false);
            }
        }
        return false;
    }

    public bool GetDidMoveForMultiActionModeInCurrentTurn()
    {
        return this.DCDHLGMLPGF;
    }

    public int GetAttackRangeTableID()
    {
        return this.LDGHLMLGEDA;
    }

    public int GetCurrentActiveSkillIndex()
    {
        return this.MGJLADPGLFP;
    }

    public bool IsAppliedSpell_NotAction()
    {
        IEnumerator<KeyValuePair<int, AppliedSpellStr>> plVar2;
        bool uVar6;
        IDictionary<int, AppliedSpellStr> pIVar10;
        AppliedSpellStr auStack_578;
        KeyValuePair<int, AppliedSpellStr> auStack_3c0;
        KeyValuePair<int, AppliedSpellStr> auStack_200;

        pIVar10 = this.JJOEMLCGIMD;
        plVar2 = pIVar10.GetEnumerator();
        do
        {
            uVar6 = plVar2.MoveNext();
            if (!uVar6)
            {
                return false;
            }
            auStack_3c0 = plVar2.Current;
            auStack_200 = auStack_3c0;
            auStack_578 = auStack_200.Value;
            if ((auStack_578.mSpellInfo.mFunctionTypeEnum) == ESPELL_FUNCTION_TYPE.FUNCTION_11)
            {
                return true;
            }
        } while (true);
    }

    public bool IsAppliedSpell_NotSkill()
    {
        IEnumerator<KeyValuePair<int, AppliedSpellStr>> plVar2;
        bool uVar6;
        IDictionary<int, AppliedSpellStr> pIVar10;
        AppliedSpellStr auStack_578;
        KeyValuePair<int, AppliedSpellStr> auStack_3c0;
        KeyValuePair<int, AppliedSpellStr> auStack_200;

        pIVar10 = this.JJOEMLCGIMD;
        plVar2 = pIVar10.GetEnumerator();
        do
        {
            uVar6 = plVar2.MoveNext();
            if (!uVar6)
            {
                return false;
            }
            auStack_3c0 = plVar2.Current;
            auStack_200 = auStack_3c0;
            auStack_578 = auStack_200.Value;
            if ((auStack_578.mSpellInfo.mFunctionTypeEnum) == ESPELL_FUNCTION_TYPE.FUNCTION_12)
            {
                return true;
            }
        } while (true);
    }

    internal bool CheckProvocation(int BKLKAICPMMM)
    {
        throw new NotImplementedException();
    }

    internal EDIRECTION GetCurrentDirection()
    {
        throw new NotImplementedException();
    }

    internal Vector2 GetStandTile()
    {
        throw new NotImplementedException();
    }

    internal void HideTargetMarkAll()
    {
        throw new NotImplementedException();
    }

    internal bool IsAppliedSpell_NotMove()
    {
        throw new NotImplementedException();
    }

    internal bool IsAvailableActiveSkillTargetForInput(BattlePawn AJJEPFPPHON)
    {
        throw new NotImplementedException();
    }

    internal bool IsDoingPassiveActiveSkill()
    {
        throw new NotImplementedException();
    }

    internal void SetSelect(bool HPEJCKPDIBM)
    {
        throw new NotImplementedException();
    }

    internal void ShowSelectMark(bool ENHNOMCPAAA)
    {
        throw new NotImplementedException();
    }

    public void ResetTargetRimColorValue()
    {
        this.JKKLPKDBPGB = false;
        this.SetRimColorValue_Base();
        return;
    }

    public void SetRimColorValue_Base()
    {
        int iVar1;
        SkinnedMeshRenderer pDVar2;
        Material pMVar3;
        int iVar4;

        iVar4 = 0;
        while (true)
        {
            iVar1 = this.LHFOMFAIACE.Count;
            if ((iVar1) <= (iVar4))
            {
                iVar4 = 0;
                while (true)
                {
                    iVar1 = this.HCFKIGPIGOO.Count;
                    if ((iVar1) <= (iVar4))
                    {
                        this.SetCharacterShadowShaderValueFromMap();
                        return;
                    }
                    pDVar2 = this.HCFKIGPIGOO[iVar4];
                    if ((pDVar2) == (null))
                    {
                        break;
                    }
                    pMVar3 = pDVar2.material;
                    pMVar3.SetColor(CommonRscEnumData.mID_CharacterRimColorName, this.DLPFNIMBOGH);
                    pDVar2 = this.HCFKIGPIGOO[iVar4];
                    pMVar3 = pDVar2.material;
                    pMVar3.SetColor(CommonRscEnumData.mID_CharacterOutRimColorName, this.FFFFIDGOGJH);
                    iVar4 = (iVar4) + (1);
                }
            }
            pDVar2 = this.LHFOMFAIACE[iVar4];
            pMVar3 = pDVar2.material;
            pMVar3.SetColor(CommonRscEnumData.mID_CharacterRimColorName, this.DLPFNIMBOGH);
            pDVar2 = this.LHFOMFAIACE[iVar4];
            if ((pDVar2) == (null))
            {
                break;
            }
            pMVar3 = pDVar2.material;
            pMVar3.SetColor(CommonRscEnumData.mID_CharacterOutRimColorName, this.FFFFIDGOGJH);
            iVar4 = (iVar4) + (1);
        }
    }

    public void SetCharacterShadowShaderValueFromMap()
    {
        int iVar1;
        SkinnedMeshRenderer pDVar2;
        Material pMVar3;
        int iVar4;
        iVar4 = 0;
        while (true)
        {
            iVar1 = this.LHFOMFAIACE.Count;
            if ((iVar1) <= (iVar4))
            {
                iVar4 = 0;
                while (true)
                {
                    iVar1 = this.HCFKIGPIGOO.Count;
                    if ((iVar1) <= (iVar4))
                    {
                        return;
                    }
                    pDVar2 = this.HCFKIGPIGOO[iVar4];
                    pMVar3 = pDVar2.material;
                    pMVar3.SetFloat(CommonRscEnumData.mID_CharacterShadowPowerName, this.IFLCDFNCKLP);
                    pDVar2 = this.HCFKIGPIGOO[iVar4];
                    pMVar3 = pDVar2.material;
                    pMVar3.SetFloat(CommonRscEnumData.mID_CharacterShadowLengthXName, this.CGMIPHHPJBF);
                    pDVar2 = this.HCFKIGPIGOO[iVar4];
                    pMVar3 = pDVar2.material;
                    if ((pMVar3) == (null))
                    {
                        break;
                    }
                    pMVar3.SetFloat(CommonRscEnumData.mID_CharacterShadowLengthYName, this.BKAFIKJKGBB);
                    pDVar2 = this.HCFKIGPIGOO[iVar4];
                    pMVar3 = pDVar2.material;
                    pMVar3.SetColor(CommonRscEnumData.mID_CharacterOutRimColorName, this.FFFFIDGOGJH);
                    pDVar2 = this.HCFKIGPIGOO[iVar4];
                    pMVar3 = pDVar2.material;
                    pMVar3.SetFloat(CommonRscEnumData.mID_CharacterLightProbePowerName, this.KLNPKIPNDLH);
                    iVar4 = (iVar4) + (1);
                }
            }
            pDVar2 = this.LHFOMFAIACE[iVar4];
            pMVar3 = pDVar2.material;
            pMVar3.SetFloat(CommonRscEnumData.mID_CharacterShadowPowerName, this.IFLCDFNCKLP);
            pDVar2 = this.LHFOMFAIACE[iVar4];
            pMVar3 = pDVar2.material;
            pMVar3.SetFloat(CommonRscEnumData.mID_CharacterShadowLengthXName, this.CGMIPHHPJBF);
            pDVar2 = this.LHFOMFAIACE[iVar4];
            pMVar3 = pDVar2.material;
            if ((pMVar3) == (null))
            {
                break;
            }
            pMVar3.SetFloat(CommonRscEnumData.mID_CharacterShadowLengthYName, this.BKAFIKJKGBB);
            pDVar2 = this.LHFOMFAIACE[iVar4];
            pMVar3 = pDVar2.material;
            pMVar3.SetColor(CommonRscEnumData.mID_CharacterOutRimColorName, this.FFFFIDGOGJH);
            pDVar2 = this.LHFOMFAIACE[iVar4];
            pMVar3 = pDVar2.material;
            pMVar3.SetFloat(CommonRscEnumData.mID_CharacterLightProbePowerName, this.KLNPKIPNDLH);
            iVar4 = (iVar4) + (1);
        }
    }

    public void SetTargetMark(bool ENHNOMCPAAA, bool ACLGINEJHLO, bool JCJBCADKMFE)
    {
        Vector3 value;
        Vector3 value_00;
        bool bVar2;
        EPARTY_TYPE GVar3;
        EffectData this_00;
        EffectData this_01;
        TableManager this_02;
        GameObject pGVar4;
        Transform pTVar5;
        Transform pTVar6;
        UI_Battle this_03;
        UI_Battle_Target_Boss.eCOLOR NHIGPGMIFJA;
        PawnResource pPVar10;
        string pSVar11;
        float fVar12;
        Vector3 VVar18;
        Vector3 other;
        Vector3 VVar19;
        Vector3 local_108;
        CharRscTableStr local_f8;
        PawnResource.EEffectType uVar7;

        pPVar10 = this.HPOFEHFBNFI;
        if (ACLGINEJHLO)
        {
            this_00 = pPVar10.GetCommonEffect(PawnResource.EEffectType.BeTargeted_Buff_Ground, 0);
            pPVar10 = this.HPOFEHFBNFI;
            uVar7 = PawnResource.EEffectType.BeTargeted_Buff_Ground_All;
        }
        else
        {
            this_00 = pPVar10.GetCommonEffect(PawnResource.EEffectType.BeTargeted_Debuff_Ground, 0);
            pPVar10 = this.HPOFEHFBNFI;
            uVar7 = PawnResource.EEffectType.BeTargeted_Debuff_Ground_All;
        }
        this_01 = pPVar10.GetCommonEffect(uVar7);
        this.SetRimColorValue_Targeted(ACLGINEJHLO);
        if (!(ENHNOMCPAAA))
        {
            bVar2 = this_00 != null;
            if (bVar2)
            {
                this_00.Stop(false);
            }
            bVar2 = this_01 != null;
            if (bVar2)
            {
                this_01.Stop(false);
            }
            this.ResetRimColorValue_Targeted();
            return;
        }
        this_02 = TableManager.Instance;
        local_f8 = this_02.GetCharResourceTable(this.DEPLMIPMEHL);
        if ((1) < (local_f8.mScale_type))
        {
            goto LAB_016ea688;
        }
        if (JCJBCADKMFE)
        {
            bVar2 = this_01 != null;
            if (!(bVar2))
            {
                goto LAB_016ea688;
            }
            bVar2 = this.IsAppliedSpell(GameDefine.ESPELL_TYPE.HIDE, false);
            if (bVar2)
            {
                goto LAB_016ea688;
            }
            this_01.Stop(false);
            VVar18 = this.FNDIKFBAFNO;
            pSVar11 = String.Empty;
            fVar12 = this.GetEffectScale();
            this_01.Play_1(null, pSVar11, VVar18, fVar12, Vector3.zero, false);
            fVar12 = this.GetEffectScale();
            if ((fVar12) != (3.0))
            {
                goto LAB_016ea688;
            }
            pGVar4 = this_01.gameObject;
            pTVar5 = pGVar4.transform;
            pGVar4 = this_01.gameObject;
            pTVar6 = pGVar4.transform;
            VVar18 = pTVar6.localPosition;
            other.x = VVar18.x;
            pGVar4 = this_01.gameObject;
            pTVar6 = pGVar4.transform;
            VVar18 = pTVar6.localPosition;
            other.y = VVar18.y;
            pGVar4 = this_01.gameObject;
            pTVar6 = pGVar4.transform;
            VVar18 = pTVar6.localPosition;
            other.z = (VVar18.z) - 0.5f;
            var local_f8_v = other;
            value_00 = local_f8_v;
            pTVar5.localPosition = value_00;
        }
        else
        {
            bVar2 = this_00 != null;
            if (!(bVar2))
            {
                goto LAB_016ea688;
            }
            bVar2 = this.IsAppliedSpell(GameDefine.ESPELL_TYPE.HIDE, false);
            if (bVar2)
            {
                goto LAB_016ea688;
            }
            this_00.Stop(false);
            VVar18 = this.FNDIKFBAFNO;
            pSVar11 = String.Empty;
            fVar12 = this.GetEffectScale();
            this_00.Play_1(null, pSVar11, VVar18, fVar12, Vector3.zero, false);
            fVar12 = this.GetEffectScale();
            if ((fVar12) != (3.0))
            {
                goto LAB_016ea688;
            }
            pGVar4 = this_00.gameObject;
            pTVar5 = pGVar4.transform;
            pGVar4 = this_00.gameObject;
            pTVar6 = pGVar4.transform;
            VVar18 = pTVar6.localPosition;
            pGVar4 = this_00.gameObject;
            pTVar6 = pGVar4.transform;
            VVar19 = pTVar6.localPosition;
            VVar18.y = VVar19.y;
            pGVar4 = this_00.gameObject;
            pTVar6 = pGVar4.transform;
            VVar19 = pTVar6.localPosition;
            VVar18.z = (VVar19.z) - 0.5f;
            var local_f8_v = VVar18;
            VVar19 = local_f8_v;
            pTVar5.localPosition = VVar19;
            this_01 = this_00;
        }
        pGVar4 = this_01.gameObject;
        pTVar5 = pGVar4.transform;
        local_108 = new(3, 3, 2);
        value = local_108;
        pTVar5.localScale = value;
    LAB_016ea688:
        GVar3 = this.GetPartyType();
        if ((GVar3 == (GameDefine.EPARTY_TYPE.ENEMY)) || (GVar3 == (GameDefine.EPARTY_TYPE.ENEMY_FRIEND)))
        {
            this_03 = UI_Battle.Instance;
            NHIGPGMIFJA = UI_Battle_Target_Boss.eCOLOR.GREEN;
        }
        else
        {
            this_03 = UI_Battle.Instance;
            NHIGPGMIFJA = UI_Battle_Target_Boss.eCOLOR.RED;
        }
        this_03.ShowTargetMark(this, NHIGPGMIFJA);
        return;
    }

    public void ResetRimColorValue_Targeted()
    {
        int iVar1;
        SkinnedMeshRenderer pDVar2;
        Material pMVar3;
        int iVar4;
        Color CVar5;
        iVar4 = 0;
        while (true)
        {
            iVar1 = this.LHFOMFAIACE.Count;
            if ((iVar1) <= (iVar4))
            {
                break;
            }
            pDVar2 = this.LHFOMFAIACE[iVar4];
            pMVar3 = pDVar2.material;
            iVar1 = CommonRscEnumData.mID_CharacterDamageRimColorName;
            CVar5 = Color.black;
            pMVar3.SetColor(iVar1, CVar5);
            iVar4 = (iVar4) + (1);
        }
        iVar4 = 0;
        while (true)
        {
            iVar1 = this.HCFKIGPIGOO.Count;
            if ((iVar1) <= (iVar4))
            {
                this.SetCharacterShadowShaderValueFromMap();
                return;
            }
            pDVar2 = this.HCFKIGPIGOO[iVar4];
            if ((pDVar2) == (null))
            {
                break;
            }
            pMVar3 = pDVar2.material;
            iVar1 = CommonRscEnumData.mID_CharacterDamageRimColorName;
            CVar5 = Color.black;
            pMVar3.SetColor(iVar1, CVar5);
            iVar4 = (iVar4) + (1);
        }
    }

    public void SetRimColorValue_Targeted(bool ACLGINEJHLO)
    {
        Color value;
        Color value_00;
        Color value_01;
        Color value_02;
        int iVar1;
        SkinnedMeshRenderer pDVar2;
        Material pMVar3;
        int iVar4;

        if (ACLGINEJHLO)
        {
            iVar4 = 0;
            while (true)
            {
                iVar1 = this.LHFOMFAIACE.Count;
                if ((iVar1) <= (iVar4))
                {
                    break;
                }
                pDVar2 = this.LHFOMFAIACE[iVar4];
                pMVar3 = pDVar2.material;
                iVar1 = CommonRscEnumData.mID_CharacterDamageRimColorName;
                value = new(0, 0.45f, 1, 1);
                pMVar3.SetColor(iVar1, value);
                iVar4 = (iVar4) + (1);
            }
            iVar4 = 0;
            while (true)
            {
                iVar1 = this.HCFKIGPIGOO.Count;
                if ((iVar1) <= (iVar4))
                {
                    break;
                }
                pDVar2 = this.HCFKIGPIGOO[iVar4];
                pMVar3 = pDVar2.material;
                iVar1 = CommonRscEnumData.mID_CharacterDamageRimColorName;
                value_00 = new(0, 0.45f, 1, 1);
                pMVar3.SetColor(iVar1, value_00);
                iVar4 = (iVar4) + (1);
            }
        }
        else
        {
            iVar4 = 0;
            while (true)
            {
                iVar1 = this.LHFOMFAIACE.Count;
                if ((iVar1) <= (iVar4))
                {
                    break;
                }
                pDVar2 = this.LHFOMFAIACE[iVar4];
                pMVar3 = pDVar2.material;
                iVar1 = CommonRscEnumData.mID_CharacterDamageRimColorName;
                value_01 = new(1, 0, 0, 1);
                pMVar3.SetColor(iVar1, value_01);
                iVar4 = (iVar4) + (1);
            }
            iVar4 = 0;
            while (true)
            {
                iVar1 = this.HCFKIGPIGOO.Count;
                if ((iVar1) <= (iVar4))
                {
                    break;
                }
                pDVar2 = this.HCFKIGPIGOO[iVar4];
                pMVar3 = pDVar2.material;
                iVar1 = CommonRscEnumData.mID_CharacterDamageRimColorName;
                value_02 = new(1, 0, 0, 1);
                pMVar3.SetColor(iVar1, value_02);
                iVar4 = (iVar4) + (1);
            }
        }
        this.SetCharacterShadowShaderValueFromMap();
        return;
    }

    public void SetTargetRimColorValue()
    {
        this.JKKLPKDBPGB = true;
        return;
    }

    public bool GetIsBoss()
    {
        return this.NHKOIDDFDIO;
    }

    public int GetMinimumNeedAP_UsableSkill()
    {
        int iVar1;
        TableManager this_00;
        int uVar2;
        int uVar3;
        int IDMNGAEOCBB;
        SkillTableStr GStack_170;
        BattlePawnSkillStr GStack_108;

        iVar1 = this.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        if ((iVar1) < (1))
        {
            uVar3 = 3;
        }
        else
        {
            IDMNGAEOCBB = 0;
            uVar2 = 3;
            do
            {
                this_00 = TableManager.Instance;
                GStack_108 = this.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                GStack_170 = this_00.GetSkillTable(GStack_108.mTableID);
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                uVar3 = GStack_170.mUseAP;
                if ((uVar2) <= (GStack_170.mUseAP))
                {
                    uVar3 = uVar2;
                }
                uVar2 = uVar3;
            } while ((iVar1) != (IDMNGAEOCBB));
        }
        return uVar3;
    }

    public bool IsActiveSkillCoolTimeZero()
    {
        int iVar1;
        int IDMNGAEOCBB;
        BattlePawnSkillStr GStack_d8;

        iVar1 = this.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        if ((0) < (iVar1))
        {
            IDMNGAEOCBB = 0;
            do
            {
                GStack_d8 = this.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                if (((GStack_d8.mIsHideSkill) == (false)) && GStack_d8.mCoolTime_Current < 1)
                {
                    return true;
                }
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            } while ((IDMNGAEOCBB) < (iVar1));
        }
        return false;
    }

    public bool IsActiveWaitingCoolSkill()
    {
        return this.NMINJKNFJOH;
    }

    public bool IsActive_CoopWaitingCoolSkill()
    {
        return this.MGMFIFBCCOB;
    }

    public bool IsExistMoveTileInRange()
    {
        GameDefine.EDIRECTION KDKICOPMFKN;
        Vector2 KOMIJCMCGKM;
        EPARTY_TYPE KJOBEDEELDL;
        int iVar2;
        List<Vector2> pLVar3;

        pLVar3 = new();
        KOMIJCMCGKM = this.LGJNABFPJOO;
        KDKICOPMFKN = this.PBNDPBLIHGB;
        KJOBEDEELDL = this.GetPartyType();
        iVar2 = this.LDGHLMLGEDA;
        pLVar3 = BattleUtility.GetAttackRangeTileList(KOMIJCMCGKM, KDKICOPMFKN, KJOBEDEELDL, iVar2, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.NONE, false, true);
        iVar2 = pLVar3.Count;
        return (0) < (iVar2);
    }

    public bool IsExistTargetActiveSkill()
    {
        GameDefine.EDIRECTION GVar1;
        Vector2 VVar2;
        GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO;
        ESKILL_TARGET_TYPE uVar3;
        int iVar4;
        EPARTY_TYPE GVar5;
        int iVar6;
        GameDefine.EFRIEND_FOE_TYPE GVar7;
        int iVar8;
        List<Vector2> this_00;
        BattlePartyManager pBVar9;
        BattleParty this_01;
        List<BattlePawn> this_02;
        int IDMNGAEOCBB;
        BattlePawnSkillStr GStack_118;

        iVar4 = this.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        if ((0) < (iVar4))
        {
            IDMNGAEOCBB = 0;
            do
            {
                GStack_118 = this.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                uVar3 = GStack_118.mTargetTypeEnum;
                DMAOBFPEHBO = GStack_118.mRangeTypeEnum;
                if ((GStack_118.mCoolTime_Current) < (1))
                {
                    if ((GStack_118.mTargetTypeEnum) == ESKILL_TARGET_TYPE.MY_FRIEND_USER_ENEMY_PARTY_DEAD_MEMBER)
                    {
                        GVar5 = this.GetPartyType();
                        GVar7 = BattleUtility.IsFriendOrFoe(GVar5, GameDefine.EPARTY_TYPE.USER);
                        if (GVar7 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                        {
                            pBVar9 = BattlePartyManager.Instance;
                            this_01 = pBVar9.GetEnemyParty();
                        }
                        else
                        {
                            if (GVar7 != (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                            {
                                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                                continue;
                            }
                            pBVar9 = BattlePartyManager.Instance;
                            this_01 = pBVar9.GetUserParty();
                        }
                        iVar8 = this_01.GetDeadMemberCount(false);
                    }
                    else
                    {
                        if ((GStack_118.mTargetTypeEnum) == ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE)
                        {
                            VVar2 = this.LGJNABFPJOO;
                            GVar1 = this.PBNDPBLIHGB;
                            GVar5 = this.GetPartyType();
                            iVar6 = this.LDGHLMLGEDA;
                            this_00 = BattleUtility.GetAttackRangeTileList(VVar2, GVar1, GVar5, iVar6, false, DMAOBFPEHBO, GameDefine.ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE, false, true);
                            iVar6 = this_00.Count;
                            if ((iVar6) != (0))
                            {
                                return true;
                            }
                            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                            continue;
                        }
                        VVar2 = this.LGJNABFPJOO;
                        GVar1 = this.PBNDPBLIHGB;
                        GVar5 = this.GetPartyType();
                        iVar6 = this.LDGHLMLGEDA;
                        this_02 = BattleUtility.GetTargetListInRange(VVar2, GVar1, GVar5, iVar6, false, DMAOBFPEHBO, uVar3);
                        iVar8 = this_02.Count;
                    }
                    if ((0) < (iVar8))
                    {
                        return true;
                    }
                }
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            } while ((IDMNGAEOCBB) < (iVar4));
        }
        return false;
    }

    public void AddSummonGimmickUID(int EDHMFKDKGFA)
    {
        List<int> this_00;

        this_00 = this.LGCDFPOECPD;
        if ((this_00) == (null))
        {
            this_00 = new();
            this.LGCDFPOECPD = this_00;
        }
        this_00.Add(EDHMFKDKGFA);
        return;
    }

    public void CopyStatusByRate(BattlePawn AJJEPFPPHON, int JAJNOPCBFDC, bool ODDAFOIAPCC)
    {
        BattlePawnStatus this_00;
        BattlePawnStatus NMEMAMKOHOK;

        this_00 = this.GetStatus();
        NMEMAMKOHOK = AJJEPFPPHON.GetStatus();
        this_00.CopyStatusByRate(NMEMAMKOHOK, JAJNOPCBFDC, ODDAFOIAPCC);
        return;
    }

    public void Create(int CNAIDFPLCIP, ref JoinBattleCharacterStr OCIMCLKAHPF, BattleParty NPOJGFKGIFE, ref BattlePawnStatStr MEENPNKFCJG, int CAPEEJKGNKM, ref ObjectBuffInfoStr EMIPIOCDLDA, ref ObjectBuffInfoStr FDPMMOGAEEH)
    {
        int iVar1;
        ECHARACTER_TYPE uVar2;
        bool bVar3;
        ECHAR_ATTACK_RANGE_TYPE GVar4;
        EPARTY_TYPE ALPCFOBOJJK;
        int iVar5;
        GameObject pOVar7;
        string pSVar8;
        GameObject pGVar9;
        TableManager pTVar10;
        BattlePawn pBVar11;
        BattlePawnStatus this_00;
        WeakReference pWVar12;
        GameInfo this_01;
        StringBuilder pSVar13;
        BoxCollider pMVar14;
        Transform pTVar15;
        BattlePawnResource this_02;
        JoinBattleCharacterStr method_00;
        CharacterData this_03;
        int iVar17;
        int index;
        List<Vector2> this_04;
        float fVar18;
        float fVar19;
        Vector3 VVar27;
        Vector3 VVar28;
        Vector3 VVar29;
        Vector3 VVar30;
        Vector3 VVar31;
        Vector3 VVar32;
        Vector3 VVar33;
        Vector3 VVar34;
        Vector3 VVar35;
        Vector3 VVar36;
        Vector3 VVar37;
        Vector3 VVar38;
        Vector2 local_2c0;
        Vector3 local_2b8;
        CharacterTableStr GStack_158;
        EquipmentCostumeStr local_180;
        CharacterTableStr local_2a8;
        EquipmentCostumeStr local_1b0;

        this.CNAIDFPLCIP = CNAIDFPLCIP;
        this.NJOPLFPJECE = NPOJGFKGIFE;
        this.NANFFHOGDFA = NPOJGFKGIFE;
        local_180 = OCIMCLKAHPF.mCostumeInfo;
        this.SetCostume(local_180);
        this.LKCDLGDIHND = OCIMCLKAHPF.mUltimate_Transcendence_Level;
        this.InitExtend();
        pOVar7 = this.gameObject;
        pSVar8 = pOVar7.name;
        pSVar8 = UtilityClass.StrFormat("[{0}] Pawn '{1}'", CNAIDFPLCIP.ToString(), pSVar8);
        pGVar9 = this.gameObject;
        LogClass.DebugLog(pSVar8, LogClass.EDEBUG_CATEGORY.DEBUG_PAWN, 1, pGVar9);
        pTVar10 = TableManager.Instance;
        local_2a8 = pTVar10.GetCharacterTable(OCIMCLKAHPF.mCharacterTableID);
        GStack_158 = local_2a8;
        this.SetCharacterTable(OCIMCLKAHPF.mCharacterTableID, false);
        this.LDGHLMLGEDA = GStack_158.mAttackRangeTableID;
        this.EOHNANGOKMH = GStack_158.mAttackRangeTableID;
        this.CNAHPPGCNJK = GStack_158.mCharacterTypeEnum;
        pTVar10 = TableManager.Instance;
        GVar4 = pTVar10.GetAttackRangeType(this.LDGHLMLGEDA);
        this.GDOBJHAKGOO = GVar4;
        this.NGKBPOHCEEK = GVar4;
        iVar17 = OCIMCLKAHPF.mMultiHPCount;
        iVar5 = 1;
        if ((999) < (iVar17))
        {
            iVar5 = 2;
        }
        this.HHIGPAHGHJK = iVar17;
        this.DFGDJIDEKCK = iVar17;
        iVar1 = 0;
        if ((1) < (iVar17))
        {
            iVar1 = iVar5;
        }
        this.JPMNCCHDPCE = (EMultiHPType)iVar1;
        pBVar11 = this.GetBattlePawnReference();
        this_00 = new(ref OCIMCLKAHPF, ref MEENPNKFCJG, pBVar11, ref EMIPIOCDLDA, ref FDPMMOGAEEH);
        this.MMPFLGMBAPB = this_00;
        pWVar12 = new(this_00);
        this.NONNBLMABGL = pWVar12;
        local_1b0 = OCIMCLKAHPF.mCostumeInfo;
        iVar5 = Inlined.FUN_01a25488(GStack_158, local_1b0);
        this.DEPLMIPMEHL = iVar5;
        this.AHNIGPPJMFD = GStack_158.mMoveTypeEnum;
        this.DEGAJBKMGBJ = (GStack_158.mMoveLock) != (false);
        if ((GStack_158.mMoveLock) == (false))
        {
            this_01 = GameInfo.Instance;
            var local_2a8_stg = this_01.CurrentStage;
            this.DEGAJBKMGBJ = local_2a8_stg.mIsMoveLock;
        }
        this.HHGNCMGPENA = OCIMCLKAHPF.mCharacterLevel;
        pTVar10 = TableManager.Instance;
        var local_2a8_rsc = pTVar10.GetCharResourceTable(this.DEPLMIPMEHL);
        iVar17 = 0;
        while (true)
        {
            iVar5 = local_2a8_rsc.mShapeXList.Count;
            if ((iVar5) <= (iVar17))
            {
                break;
            }
            this_04 = this.HDGPMPMHMDM;
            fVar18 = local_2a8_rsc.mShapeXList[iVar17];
            fVar19 = local_2a8_rsc.mShapeYList[iVar17];
            var local_2a8_vec = new Vector2(fVar18, fVar19);
            this_04.Add(local_2a8_vec);
            iVar17 = (iVar17) + (1);
        }
        index = 0;
        iVar17 = 0;
        while (true)
        {
            iVar5 = this.HDGPMPMHMDM.Count;
            if ((iVar5) <= (index))
            {
                break;
            }
            VVar31 = this.HDGPMPMHMDM[index];
            if ((VVar31.x) != (100.0f))
            {
                VVar31 = this.HDGPMPMHMDM[index];
                if ((VVar31.y) != (100.0f))
                {
                    iVar17 = (iVar17) + (1);
                }
            }
            index = (index) + (1);
        }
        this.KOIBBIEFNBK = local_2a8_rsc.mScale_type;
        this.PKOPBFLHNKH = (1) < (iVar17);
        this.KNGCPLMDPHP = OCIMCLKAHPF.mPlacementTableID;
        this.EBCMEJLEDOD = OCIMCLKAHPF.mSlotNumber;
        pSVar13 = new();
        pSVar13 = pSVar13.AppendFormat("{0}{1}", KNGCPLMDPHP.ToString(), EBCMEJLEDOD.ToString());
        pSVar8 = pSVar13.ToString();
        iVar5 = Convert.ToInt32(pSVar8);
        this.KGIDGKBLEBK = iVar5;
        this.IICCPJNFLGF = GStack_158.mCharNameStr;
        this.HCODINIGNBJ = GStack_158.mCharSubTitleStr;
        this.LKKFHMNGMGG = GStack_158.mCharInfoStr;
        this.FHIFAHKKLOB = (GStack_158.mIsAwaken) != (false);
        this.NOLBLLLMFOP = GStack_158.mGrade;
        this.LHFIODPLBDK = OCIMCLKAHPF.mIsFriend;
        this.GPCFMINAABB = GStack_158.mLegendType;
        pGVar9 = this.gameObject;
        pMVar14 = pGVar9.GetComponentInChildren<BoxCollider>();
        uVar2 = this.CNAHPPGCNJK;
        this.CCLLAOJHONO = pMVar14;
        if ((uVar2) == ECHARACTER_TYPE.BOSS)
        {
            this.NHKOIDDFDIO = true;
            pGVar9 = this.gameObject;
            pTVar15 = pGVar9.transform;
            // completely unknown: what are these used for?
            // i am guessing they are defaults for the calculation below.
            // i do not know what the Vector3.zero is for.
            VVar29 = pTVar15.localScale;
            VVar32 = Vector3.zero;
            var pOVar7_box = this.CCLLAOJHONO;
            bVar3 = pOVar7_box != null;
            if (bVar3)
            {
                // ???
                VVar27 = this.CCLLAOJHONO.center;
            }
            pGVar9 = this.gameObject;
            pTVar15 = pGVar9.transform;
            VVar32 = this.EHOLBFPCOKE.GetScale_Big();
            pTVar15.localScale = VVar32;
            pOVar7_box = this.CCLLAOJHONO;
            bVar3 = pOVar7_box != null;
            if (bVar3)
            {
                VVar27 = this.CCLLAOJHONO.size;
                VVar28 = this.EHOLBFPCOKE.GetScale_Big();
                VVar29 = this.CCLLAOJHONO.size;
                VVar30 = this.EHOLBFPCOKE.GetScale_Big();
                VVar31 = this.CCLLAOJHONO.size;
                VVar32 = this.EHOLBFPCOKE.GetScale_Big();
                VVar33 = this.CCLLAOJHONO.center;
                VVar34 = this.EHOLBFPCOKE.GetScale_Big();
                VVar35 = this.CCLLAOJHONO.center;
                VVar36 = this.EHOLBFPCOKE.GetScale_Big();
                VVar37 = this.CCLLAOJHONO.center;
                VVar38 = this.EHOLBFPCOKE.GetScale_Big();

                VVar29.y = (VVar29.y) * ((1.0f) / (VVar30.y));
                VVar29.x = (VVar27.x) * ((1.0f) / (VVar28.x));
                VVar29.z = (VVar31.z) * ((1.0f) / (VVar32.z));
                this.CCLLAOJHONO.size = VVar29;
                VVar27.y = (VVar35.y) * ((1.0f) / (VVar36.y));
                VVar27.x = (VVar33.x) * ((1.0f) / (VVar34.x));
                VVar27.z = (VVar37.z) * ((1.0f) / (VVar38.z));
                this.CCLLAOJHONO.center = VVar27;
            }
            uVar2 = this.CNAHPPGCNJK;
        }
        if ((uVar2) == ECHARACTER_TYPE.GIMMICK_TOWER)
        {
            this.AOMKIANLPOL = true;
        }
        this.EHOLBFPCOKE.InitAnimationEffectData((this.NHKOIDDFDIO) != (false));
        this.CCOOCIOIOFN = 0;
        this.CCAEJDGMNNK = GStack_158.mSkillPatternIndexList;
        method_00 = OCIMCLKAHPF;
        this.CreateSkill(OCIMCLKAHPF);
        pBVar11 = this.GetBattlePawnReference();
        ALPCFOBOJJK = this.NJOPLFPJECE.GetPartyType();
        this_02 = new(pBVar11, ref OCIMCLKAHPF, ALPCFOBOJJK);
        this.HPOFEHFBNFI = this_02;
        pWVar12 = new(this_02);
        this.GAJMFDHFLNB = pWVar12;
        pTVar15 = this.HFPOFOKKJBH;
        VVar35.x = (OCIMCLKAHPF.mStartPositionX) + (0.5f);
        VVar35.z = (OCIMCLKAHPF.mStartPositionY) + (0.5f);
        local_2b8 = new(VVar35.x, 0, VVar35.z);
        VVar36 = local_2b8;
        pTVar15.position = VVar36;
        this.PBNDPBLIHGB = OCIMCLKAHPF.mStartRotationEnum;
        local_2c0 = new(OCIMCLKAHPF.mStartPositionX, OCIMCLKAHPF.mStartPositionY);
        pTVar15 = this.HFPOFOKKJBH;
        this.IJGKBPCGLHE = local_2c0;
        this.LGJNABFPJOO = local_2c0;
        this.OHGNJPIAOCK = local_2c0;
        VVar32 = pTVar15.position;
        this.FNDIKFBAFNO = VVar32;
        this.FLMOMBNOFBN = VVar32;
        this.JCCLLCJGJPK = CAPEEJKGNKM;
        this.KGHDLGJPMPD = OCIMCLKAHPF.mIsNexus;
        this.BGECPCPDJOO = OCIMCLKAHPF.mEnchantLevel;
        this.PKOOCEEBHMC = OCIMCLKAHPF.mEquipmentList;
        this.LoadResources();
        fVar19 = this.EHOLBFPCOKE.GetRunSpeed();
        this.CLJGOFKEGAL = fVar19;
        this.FGMNIPGGIJI = (fVar19) * (1.5f);
        fVar19 = this.EHOLBFPCOKE.GetEffectScale();
        this.HNCFEPOAJJP = fVar19;
        bVar3 = this.EHOLBFPCOKE.GetIsTransparentForOverlap();
        this_03 = this.EHOLBFPCOKE;
        this.HPKHNKBGPMK = bVar3;
        this.ODOBJCMIOMG = this_03.ControlRotationBoneTransform;
        VVar32 = this_03.GetAttackGuideOffset();
        this.LEIHBCALGMG = VVar32;
        this.MKDMDIENKFG = VVar32;
        pTVar10 = TableManager.Instance;
        local_2a8_rsc = pTVar10.GetCharRscTable(this.PPBLMDNHDHG);
        this.IGFKHOJFBHF = local_2a8_rsc.mIsExist_PreparePatternAttackAnimation;
        this.InitStates();
        return;
    }

    public void LoadResources()
    {
        PawnResource pPVar1;

        pPVar1 = this.HPOFEHFBNFI;
        pPVar1.SetAnimatorController(this.OLJJMNCCJCD);
        this.SetAnimationID();
        this.LoadResource_AnimationEventKeySound();
        return;
    }

    public void LoadResource_AnimationEventKeySound()
    {
        int uVar1;
        bool bVar2;
        string pSVar3;
        TableManager this_00;
        object[] args;
        object pOVar5;
        AnimationEvent[] pAVar7;
        RuntimeAnimatorController pRVar8;
        AnimationClip[] pAVar9;
        AnimationClip pAVar10;
        int uVar11;
        int iVar12;
        int local_64;

        local_64 = 0;
        uVar11 = 0;
        do
        {
            pRVar8 = this.OLJJMNCCJCD.runtimeAnimatorController;
            pAVar9 = pRVar8.animationClips;
            if ((pAVar9.Length) <= (uVar11))
            {
                return;
            }
            iVar12 = 1;
            while (true)
            {
                pRVar8 = this.OLJJMNCCJCD.runtimeAnimatorController;
                pAVar9 = pRVar8.animationClips;
                uVar1 = (iVar12) - (1);
                pAVar7 = pAVar9[uVar11].events;
                if ((pAVar7.Length) <= (uVar1))
                {
                    break;
                }
                pRVar8 = this.OLJJMNCCJCD.runtimeAnimatorController;
                pAVar9 = pRVar8.animationClips;
                pAVar7 = pAVar9[uVar11].events;
                pSVar3 = pAVar7[uVar1].functionName;
                bVar2 = string.Equals("PlaySound", pSVar3);
                if (bVar2)
                {
                    pRVar8 = this.OLJJMNCCJCD.runtimeAnimatorController;
                    pAVar9 = pRVar8.animationClips;
                    pAVar7 = pAVar9[uVar11].events;
                    pSVar3 = pAVar7[uVar1].stringParameter;
                    bVar2 = SoundHelper.PreLoadingResource(pSVar3);
                    if (!(bVar2))
                    {
                        this_00 = TableManager.Instance;
                        bVar2 = this_00.IsBlockedFunctionControl("sound");
                        if (!(bVar2))
                        {
                            args = new object[7];
                            args[0] = "Failed to preload sound for pawn: ";
                            pSVar3 = this.OLJJMNCCJCD.name;
                            args[1] = pSVar3;
                            args[2] = ", ";
                            pRVar8 = this.OLJJMNCCJCD.runtimeAnimatorController;
                            pAVar9 = pRVar8.animationClips;
                            pAVar10 = pAVar9[uVar11];
                            args[3] = pAVar10;
                            args[4] = ", ";
                            local_64 = iVar12;
                            pOVar5 = Inlined.FUN_024e61d4(local_64);
                            args[5] = pOVar5;
                            args[6] = "ë²?ì§¸ ì?´ë²¤í?¸";
                            pSVar3 = string.Concat(args);
                            LogClass.DebugLogWarning(pSVar3, null);
                        }
                    }
                }
                iVar12 = (iVar12) + (1);
            }
            uVar11 = (uVar11) + (1);
        } while (true);
    }


    public void InitStates()
    {
        Dictionary<EBATTLE_PAWN_STATE, BattlePawnState> pDVar1;
        BattlePawn pBVar2;
        BattlePawnState_None this_00;
        BattlePawnState_Appear this_01;
        BattlePawnState_Stand this_02;
        BattlePawnState_Select this_03;
        BattlePawnState_MoveRun_ToTile this_04;
        BattlePawnState_StartCoop this_05;
        BattlePawnState_MoveRun_ToTarget this_06;
        BattlePawnState_MoveFly_ToTarget this_07;
        BattlePawnState_Prepare_UseSkill this_08;
        BattlePawnState_UseSkill this_09;
        BattlePawnState_UseSkill_LinkedEndSkill this_10;
        BattlePawnState_AttackCoop this_11;
        BattlePawnState_TakeTargetPos this_12;
        BattlePawnState_ReturnToPos this_13;
        BattlePawnState_Lose this_14;
        BattlePawnState_Success this_15;
        BattlePawnState_Disappear this_16;
        BattlePawnState_Damage this_17;
        BattlePawnState_DamageNotAnimationGotoDie this_18;
        BattlePawnState_Freeze this_19;
        BattlePawnState_Stun this_20;
        BattlePawnState_Stone this_21;
        BattlePawnState_FreezeDamage this_22;
        BattlePawnState_StunDamage this_23;
        BattlePawnState_StoneDamage this_24;
        BattlePawnState_Die this_25;
        BattlePawnState_Revival this_26;
        BattlePawnState_RevivalInstant this_27;
        BattlePawnState_Prepare_PatternAttack this_28;
        BattlePawnState_MoveFly_ChangePosition this_29;
        BattlePawnState_Prepare_WaitSkill this_30;
        BattlePawnState_Prepare_CoopWaitSkill this_31;
        BattlePawnState_CoopWaitSkill this_32;
        BattlePawnState_Adjust this_33;
        BattlePawnState_PatternAttack_Hackle this_34;
        BattlePawnState_SummonedByGimmick this_35;

        pDVar1 = new();
        this.IDPBNPEDBKM = pDVar1;
        this.AGIGKBCNFEH = 0;
        pBVar2 = this.GetBattlePawnReference();
        this_00 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.NONE, this_00);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_01 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.APPEAR, this_01);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_02 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.STAND, this_02);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_03 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.SELECT, this_03);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_04 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.MOVE_RUN_TO_TILE, this_04);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_05 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.START_COOP, this_05);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_06 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.MOVE_RUN_TO_TARGET, this_06);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_07 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.MOVE_FLY_TO_TARGET, this_07);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_08 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.PREPARE_USE_SKILL, this_08);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_09 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.USE_SKILL, this_09);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_10 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.USE_SKILL_LINKED_END_SKILL, this_10);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_11 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.ATTACK_COOP, this_11);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_12 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.TAKE_TARGET_POS, this_12);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_13 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.RETURN_TO_POS, this_13);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_14 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.LOSE, this_14);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_15 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.SUCCESS, this_15);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_16 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.DISAPPEAR, this_16);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_17 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.DAMAGE, this_17);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_18 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.DAMAGE_NOT_ANIMATION_TO_DIE, this_18);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_19 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.FREEZE, this_19);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_20 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.STUN, this_20);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_21 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.STONE, this_21);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_22 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.FREEZE_DAMAGE, this_22);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_23 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.STUN_DAMAGE, this_23);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_24 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.STONE_DAMAGE, this_24);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_25 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.DIE, this_25);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_26 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.REVIVAL, this_26);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_27 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.REVIVAL_INSTANT, this_27);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_28 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.PREPARE_PATTERN_ATTACK, this_28);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_29 = new(pBVar2);
        pDVar1.Add(EBATTLE_PAWN_STATE.MOVE_FLY_CHANGE_POSTION, this_29);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_30 = new(pBVar2);
        if ((pDVar1) != (null))
        {
            pDVar1.Add(EBATTLE_PAWN_STATE.PREPARE_WAIT_SKILL, this_30);
            pDVar1 = this.IDPBNPEDBKM;
            pBVar2 = this.GetBattlePawnReference();
            this_31 = new(pBVar2);
            pDVar1.Add(EBATTLE_PAWN_STATE.PREPARE_COOP_WAIT_SKILL, this_31);
            pDVar1 = this.IDPBNPEDBKM;
            pBVar2 = this.GetBattlePawnReference();
            this_32 = new(pBVar2);
            pDVar1.Add(EBATTLE_PAWN_STATE.COOP_WAIT_SKILL, this_32);
            pDVar1 = this.IDPBNPEDBKM;
            pBVar2 = this.GetBattlePawnReference();
            this_33 = new(pBVar2);
            pDVar1.Add(EBATTLE_PAWN_STATE.ADJUST, this_33);
            if ((this.AHNIGPPJMFD) == EMOVE_TYPE.USE_NORMAL_SKILL_PATTERN)
            {
                pDVar1 = this.IDPBNPEDBKM;
                pBVar2 = this.GetBattlePawnReference();
                this_34 = new(pBVar2);
            }
            else if (this.AHNIGPPJMFD == EMOVE_TYPE.MIXED_NORMAL_AND_PATTERN_JUMP)
            {
                pDVar1 = this.IDPBNPEDBKM;
                pBVar2 = this.GetBattlePawnReference();
                this_34 = new(pBVar2);
            }
            else
            {
                pDVar1 = this.IDPBNPEDBKM;
                pBVar2 = this.GetBattlePawnReference();
                this_34 = new(pBVar2);
            }
            if ((pDVar1) != (null))
            {
                pDVar1.Add(EBATTLE_PAWN_STATE.PATTERN_ATTACK, this_34);
                if ((this.CNAHPPGCNJK) != ECHARACTER_TYPE.GIMMICK_TOWER)
                {
                    return;
                }
                pDVar1 = this.IDPBNPEDBKM;
                pBVar2 = this.GetBattlePawnReference();
                this_35 = new(pBVar2);
                pDVar1.Add(EBATTLE_PAWN_STATE.SUMMONED_BY_GIMMICK, this_35);
                return;
            }
        }
    }


    public void InitExtend()
    {
        CharacterDataExtend pUVar1;

        pUVar1 = this.GetComponent<CharacterDataExtend>();
        this.OMBLHLAIHNM = pUVar1;
        return;
    }

    public void CreateSkill(JoinBattleCharacterStr OCIMCLKAHPF)
    {
        // fyi: i am almost certain there are bugs in this, the struct copies are a fucking mess
        int iVar9;
        int iVar20;
        List<List<BattlePawnSpellStr>> this_00;
        bool bVar41;
        int iVar42;
        int iVar43;
        int iVar44;
        int iVar45;
        int iVar46;
        TableManager pTVar47;
        List<BattlePawnSpellStr> pLVar48;
        BattlePartyManager this_01;
        List<SetInfo> this_02;
        string pSVar49;
        string message;
        List<int> this_03;
        int iVar52;
        List<EquipmentObj> ODLIMNHCPFK;
        int iVar53;
        List<BattlePawnSkillStr> pLVar54;
        Char_Chainskill GVar59;
        GameTableDataStr GVar60;
        BattlePawnSpellStr local_b00;
        BattlePawnSpellStr local_ab0;
        BattlePawnSpellStr local_a40;
        BattlePawnSpellStr GStack_990;
        EquipmentCostumeStr local_870;
        EquipmentCostumeStr local_840;
        BattlePawnSpellStr local_818;
        BattlePawnSkillStr local_818_skill;
        BattlePawnSkillStr GStack_990_skill;
        EquipmentCostumeStr local_770;
        BattlePawnSkillStr local_740;
        SetInfo local_740_set;
        BattlePawnSpellStr local_740_spell;
        CharacterTableStr local_740_ct;
        BattlePawnSkillStr auStack_460;
        BattlePawnSkillStr auStack_3b8;
        BattlePawnSkillStr auStack_268;
        BattlePawnSkillStr auStack_1c0;
        CharacterTableStr GStack_118;
        BattlePawnSkillStr auStack_310;
        EquipmentCostumeStr local_898;
        EquipmentCostumeStr local_8c0;
        EquipmentObj local_818_equip;
        EquipmentMainStr local_740_equipmain;
        EquipmentObj local_740_equip;
        EquipmentCostumeStr local_8e8;

        auStack_1c0 = new();
        auStack_268 = new();
        auStack_310 = new();
        auStack_3b8 = new();
        auStack_460 = new();
        pTVar47 = TableManager.Instance;
        iVar42 = this.GetCharacterTableID();
        local_740_ct = pTVar47.GetCharacterTable(iVar42);
        GStack_118 = local_740_ct;
        iVar43 = Inlined.FUN_01a258dc(GStack_118);
        if ((0) < (iVar43))
        {
            iVar43 = 0;
            do
            {
                iVar44 = Inlined.FUN_01a259a0(GStack_118, iVar43);
                iVar42 = OCIMCLKAHPF.mNormalSkillLevelList[iVar43];
                iVar45 = this.GetUID();
                local_770 = OCIMCLKAHPF.mCostumeInfo;
                Inlined.FUN_01a241ac(ref auStack_1c0, iVar44, iVar42, ESKILL_NATURAL_TYPE.NORMAL_SKILL, iVar45, GStack_118.mGrade, local_770);
                if ((0) < (auStack_1c0.mWaitingCoolTime_Origin))
                {
                    this.ALFLBKBBMEO = iVar43;
                }
                pLVar54 = this.mNormalSkillList;
                local_818_skill = auStack_1c0;
                local_740 = local_818_skill;
                pLVar54.Add(local_740);
                if ((0) < (auStack_1c0.mTotalHitValue))
                {
                    iVar44 = 0;
                    do
                    {
                        pLVar48 = auStack_1c0.mSpellList[iVar44];
                        iVar42 = pLVar48.Count;
                        if ((0) < (iVar42))
                        {
                            var iVar56 = 0;
                            do
                            {
                                pLVar48 = auStack_1c0.mSpellList[iVar44];
                                local_740_spell = pLVar48[iVar56];
                                if ((local_740_spell.mTypeEnum) == ESPELL_TYPE.MUTATION)
                                {
                                    this_01 = BattlePartyManager.Instance;
                                    pTVar47 = TableManager.Instance;
                                    GVar60 = pTVar47.GetGameInfo(0x927c8, 0);
                                    this_01.AddMutationTableID(GVar60.mValue01);
                                }
                                iVar56 = (iVar56) + (1);
                            } while ((iVar42) != (iVar56));
                        }
                        iVar44 = (iVar44) + (1);
                    } while ((iVar44) < (auStack_1c0.mTotalHitValue));
                }
                this.BMBCDADEEHF = (auStack_1c0.mLevel) + (this.BMBCDADEEHF);
                iVar43 = (iVar43) + (1);
                iVar44 = Inlined.FUN_01a258dc(GStack_118);
            } while ((iVar43) < (iVar44));
        }
        pTVar47 = TableManager.Instance;
        GVar59 = pTVar47.GetChainSkillTable(GStack_118.mCharacterGroupUID);
        this_03 = GVar59.mListChainSkill;
        if (((GVar59.mId) == (GStack_118.mCharacterGroupUID)) && ((this_03) != (null)))
        {
            iVar43 = 0;
            while (true)
            {
                iVar42 = OCIMCLKAHPF.mChainSkillLevelList.Count;
                if ((iVar42) <= (iVar43))
                {
                    break;
                }
                iVar42 = this_03.Count;
                if ((iVar43) < (iVar42))
                {
                    iVar42 = this_03[iVar43];
                    iVar45 = OCIMCLKAHPF.mChainSkillLevelList[iVar43];
                    iVar46 = this.GetUID();
                    local_840 = OCIMCLKAHPF.mCostumeInfo;
                    Inlined.FUN_01a241ac(ref auStack_268, iVar42, iVar45, ESKILL_NATURAL_TYPE.NORMAL_SKILL, iVar46, GStack_118.mGrade, local_840);
                    pLVar54 = this.mNormalSkillList;
                    local_818_skill = auStack_268;
                    local_740 = local_818_skill;
                    pLVar54.Add(local_740);
                }
                iVar43 = (iVar43) + (1);
            }
        }
        iVar42 = OCIMCLKAHPF.mNormalSkillLevelList.Count;
        if ((iVar42) < (1))
        {
            iVar42 = 1;
        }
        else
        {
            iVar42 = OCIMCLKAHPF.mNormalSkillLevelList[0];
        }
        if ((0) < (GStack_118.mCoopAttackSkill.mSkillTableID))
        {
            iVar45 = this.GetUID();
            var uVar36 = GStack_118.mGrade;
            local_870 = OCIMCLKAHPF.mCostumeInfo;
            local_740 = new();
            Inlined.FUN_01a241ac(ref local_740, GStack_118.mCoopAttackSkill.mSkillTableID, iVar42, ESKILL_NATURAL_TYPE.NORMAL_SKILL, iVar45, uVar36, local_870);
            this.mCoopAttackSkill = local_740;
        }
        ODLIMNHCPFK = OCIMCLKAHPF.mEquipmentList;
        if ((ODLIMNHCPFK) == (null))
        {
            return;
        }
        this_02 = UtilityClass.GetSetEffectInfos(ODLIMNHCPFK);
        iVar43 = 0;
        while (true)
        {
            iVar42 = this_02.Count;
            if ((iVar42) <= (iVar43))
            {
                break;
            }
            local_740_set = this_02[iVar43];
            var uVar1 = local_740_set.mEquipmentSet.mSkilId;
            if ((local_740_set.mEquipmentSet.mSkilId) != (0))
            {
                iVar42 = this.GetUID();
                local_898 = new();
                Inlined.FUN_01a241ac(ref auStack_310, uVar1, 1, ESKILL_NATURAL_TYPE.EQUIPMENTSET_SKILL, iVar42, GStack_118.mGrade, local_898);
                auStack_310.mActiveRate_Current = auStack_310.mActiveRate_Origin;
                pLVar54 = this.mEquipmentSkillList;
                local_818_skill = auStack_310;
                local_740 = local_818_skill;
                pLVar54.Add(local_740);
            }
            iVar43 = (iVar43) + (1);
        }
        iVar43 = 0;
        while (true)
        {
            iVar42 = OCIMCLKAHPF.mAddSkillTableIDList.Count;
            if ((iVar42) <= (iVar43))
            {
                break;
            }
            iVar42 = OCIMCLKAHPF.mAddSkillTableIDList[iVar43];
            if ((0) < (iVar42))
            {
                iVar42 = OCIMCLKAHPF.mAddSkillTableIDList[iVar43];
                iVar45 = this.GetUID();
                local_8c0 = new();
                Inlined.FUN_01a241ac(ref auStack_3b8, iVar42, 1, ESKILL_NATURAL_TYPE.EQUIPMENTSET_SKILL, iVar45, GStack_118.mGrade, local_8c0);
                pLVar54 = this.mEquipmentSkillList;
                local_818_skill = auStack_3b8;
                local_740 = local_818_skill;
                pLVar54.Add(local_740);
            }
            iVar43 = (iVar43) + (1);
        }
        iVar43 = 0;
        while (true)
        {
            iVar42 = OCIMCLKAHPF.mEquipmentList.Count;
            if ((iVar42) <= (iVar43))
            {
                break;
            }
            pTVar47 = TableManager.Instance;
            local_818_equip = OCIMCLKAHPF.mEquipmentList[iVar43];
            local_740_equipmain = pTVar47.GetEquipmentMainTable(local_818_equip.mID);
            if ((local_740_equipmain.mSlot) == EEQUIPMENT_SLOT.SET_STONE)
            {
                local_740_equip = OCIMCLKAHPF.mEquipmentList[iVar43];
                if ((local_740_equip.mEnchantLevel) == (3))
                {
                    iVar42 = this.GetUID();
                    local_8e8 = new();
                    Inlined.FUN_01a241ac(ref auStack_460, local_740_equipmain.mSkill_id, 1, ESKILL_NATURAL_TYPE.EQUIPMENTSET_SKILL, iVar42, GStack_118.mGrade, local_8e8);
                    pLVar54 = this.mEquipmentSkillList;
                    local_818_skill = auStack_460;
                    local_740 = local_818_skill;
                    pLVar54.Add(local_740);
                }
            }
            iVar43 = (iVar43) + (1);
        }
        iVar43 = 0;
        do
        {
            iVar42 = this.mEquipmentSkillList.Count;
            if ((iVar42) <= (iVar43))
            {
                iVar43 = 0;
                do
                {
                    iVar42 = this.mEquipmentSkillList.Count;
                    if ((iVar42) <= (iVar43))
                    {
                        pTVar47 = TableManager.Instance;
                        bVar41 = pTVar47.IsBlockedFunctionControl("135_3_1");
                        if (!(bVar41))
                        {
                            return;
                        }
                        var local_bac = 0;
                        do
                        {
                            iVar42 = this.mNormalSkillList.Count;
                            if ((iVar42) <= (local_bac))
                            {
                                return;
                            }
                            local_740 = this.mNormalSkillList[local_bac];
                            var local_740_top = local_740;
                            var iVar45_s = local_740_top.mActiveRate_Origin;
                            var local_bb0 = local_740_top.mActiveRate_Current;
                            this_00 = local_740_top.mSpellList;
                            iVar44 = this.mEquipmentSkillList.Count;
                        joined_r0x016dc92c:
                            iVar44 = (iVar44) + (-(1));
                            if ((-(1)) < (iVar44))
                            {
                                local_740 = this.mEquipmentSkillList[iVar44];
                                if (((bVar41) != (false)) == ((local_740.mIsPassive) != (false)))
                                {
                                    local_740 = this.mEquipmentSkillList[iVar44];
                                    if (((local_740_top.mTimingTypeEnum) == (local_740.mTimingTypeEnum)) && ((0) < (iVar42)))
                                    {
                                        var iVar56 = 0;
                                        do
                                        {
                                            pLVar48 = this_00[iVar56];
                                            iVar45 = pLVar48.Count;
                                            if ((0) < (iVar45))
                                            {
                                                var iVar55 = 0;
                                                do
                                                {
                                                    pLVar48 = this_00[iVar56];
                                                    local_818 = pLVar48[iVar55];
                                                    var local_818_top = local_818;
                                                    iVar53 = local_818_top.mChangeValue01;
                                                    iVar52 = local_818_top.mActiveRate;
                                                    local_740 = this.mEquipmentSkillList[iVar44];
                                                    pLVar48 = local_740.mSpellList[0];
                                                    GStack_990 = pLVar48[0];
                                                    if ((local_818_top.mTypeEnum) == (GStack_990.mTypeEnum))
                                                    {
                                                        var uVar57 = local_818_top.mTypeEnum;
                                                        if ((uVar57) < ESPELL_TYPE.PIERCING)
                                                        {
                                                            if ((local_818_top.mTypeEnum) == ESPELL_TYPE.BLOOD_SUCK)
                                                            {
                                                                local_740 = this.mEquipmentSkillList[iVar44];
                                                                pLVar48 = local_740.mSpellList[0];
                                                                GStack_990 = pLVar48[0];
                                                                iVar53 = (GStack_990.mChangeValue01) + (iVar53);
                                                                pLVar48 = this_00[iVar56];
                                                                local_818 = local_818_top;
                                                                local_818.mActiveRate = iVar52;
                                                                local_818.mChangeValue01 = iVar53;
                                                                pLVar48[iVar55] = local_818;
                                                            }
                                                            else if ((local_818_top.mTypeEnum) == ESPELL_TYPE.SWOON)
                                                            {
                                                                local_740 = this.mEquipmentSkillList[iVar44];
                                                                pLVar48 = local_740.mSpellList[0];
                                                                GStack_990 = pLVar48[0];
                                                                iVar52 = (GStack_990.mActiveRate) + iVar52;
                                                                pLVar48 = this_00[iVar56];
                                                                local_818 = local_818_top;
                                                                local_818.mActiveRate = iVar52;
                                                                local_818.mChangeValue01 = iVar53;
                                                                pLVar48[iVar55] = local_818;
                                                            }
                                                            else if ((local_818_top.mTypeEnum) == ESPELL_TYPE.COUNTER_ATTACK)
                                                            {
                                                                local_818_skill = this.mEquipmentSkillList[iVar44];
                                                                iVar45_s = local_818_skill.mActiveRate_Origin + iVar45_s;
                                                                GStack_990_skill = this.mEquipmentSkillList[iVar44];
                                                                local_740 = local_740_top;
                                                                local_bb0 = GStack_990_skill.mActiveRate_Origin + local_bb0;
                                                                local_740.mActiveRate_Origin = iVar45_s;
                                                                local_740.mActiveRate_Current = local_bb0;
                                                                local_740.mSpellList = this_00;
                                                                this.mNormalSkillList[local_bac] = local_740;
                                                            }
                                                            else
                                                            {
                                                                local_740 = this.mEquipmentSkillList[iVar44];
                                                                message = UtilityClass.StrFormat("Did not recognize spell type for equipment table: {0}", local_740.mTableID);
                                                                Debug.LogError(message);
                                                            }
                                                        }
                                                        else
                                                        {
                                                            if ((uVar57 < ESPELL_TYPE.MINUS_ORIGIN_HP || uVar57 > ESPELL_TYPE.SOURCE_DAMAGE_UP_2)
                                                                || uVar57 == ESPELL_TYPE.MINUS_ORIGIN_HP
                                                                || uVar57 == ESPELL_TYPE.SOURCE_DAMAGE_UP
                                                                || uVar57 == ESPELL_TYPE.SOURCE_DAMAGE_UP_BOSS
                                                                || uVar57 == ESPELL_TYPE.SOURCE_DAMAGE_UP_2)
                                                            {
                                                                if ((uVar57) == ESPELL_TYPE.PIERCING)
                                                                {
                                                                    local_740 = this.mEquipmentSkillList[iVar44];
                                                                    pLVar48 = local_740.mSpellList[0];
                                                                    GStack_990 = pLVar48[0];
                                                                    iVar52 = (GStack_990.mActiveRate) + iVar52;
                                                                    pLVar48 = this_00[iVar56];
                                                                    local_818 = local_818_top;
                                                                    local_818.mActiveRate = iVar52;
                                                                    local_818.mChangeValue01 = iVar53;
                                                                    pLVar48[iVar55] = local_818;
                                                                } 
                                                                else if ((uVar57) != ESPELL_TYPE.TARGET_DAMAGE_DOWN)
                                                                {
                                                                    local_740 = this.mEquipmentSkillList[iVar44];
                                                                    message = UtilityClass.StrFormat("Did not recognize spell type for equipment table: {0}", local_740.mTableID);
                                                                    Debug.LogError(message);
                                                                }
                                                            } else
                                                            {
                                                                local_740 = this.mEquipmentSkillList[iVar44];
                                                                pLVar48 = local_740.mSpellList[0];
                                                                GStack_990 = pLVar48[0];
                                                                iVar53 = (GStack_990.mChangeValue01) + (iVar53);
                                                                pLVar48 = this_00[iVar56];
                                                                local_818 = local_818_top;
                                                                local_818.mActiveRate = iVar52;
                                                                local_818.mChangeValue01 = iVar53;
                                                                pLVar48[iVar55] = local_818;
                                                            }
                                                        }
                                                        this.mEquipmentSkillList.RemoveAt(iVar44);
                                                        goto joined_r0x016dc92c;
                                                    }
                                                    iVar55 = (iVar55) + (1);
                                                } while ((iVar55) < (iVar45));
                                            }
                                            iVar56 = (iVar56) + (1);
                                        } while ((iVar56) < (iVar42));
                                    }
                                }
                                goto joined_r0x016dc92c;
                            }
                            local_bac = (local_bac) + (1);
                        } while (true);
                    }
                    iVar42 = this.mEquipmentSkillList.Count;
                    if (((-(1)) < ((iVar42) + (-(1)))) && ((iVar43) < ((iVar42) + (-(1)))))
                    {
                        iVar44 = (iVar42) + (-(2));
                        do
                        {
                            var iVar56 = (iVar44) + (1);
                            local_740 = this.mEquipmentSkillList[iVar43];
                            bVar41 = (local_740.mIsPassive) != (false);
                            local_818_skill = this.mEquipmentSkillList[iVar56];
                            if ((bVar41) == ((local_818_skill.mIsPassive) != false))
                            {
                                local_740 = this.mEquipmentSkillList[iVar43];
                                var uVar36 = local_740.mTimingTypeEnum;
                                local_818_skill = this.mEquipmentSkillList[iVar56];
                                if ((uVar36) == (local_818_skill.mTimingTypeEnum))
                                {
                                    local_740 = this.mEquipmentSkillList[iVar43];
                                    pLVar48 = local_740.mSpellList[0];
                                    GStack_990 = pLVar48[0];
                                    var iVar21 = GStack_990.mTypeEnum;
                                    local_818_skill = this.mEquipmentSkillList[iVar56];
                                    pLVar48 = local_818_skill.mSpellList[0];
                                    local_a40 = pLVar48[0];
                                    if ((iVar21) == (local_a40.mTypeEnum))
                                    {
                                        local_740 = this.mEquipmentSkillList[iVar43];
                                        pLVar48 = local_740.mSpellList[0];
                                        local_818 = pLVar48[0];
                                        pLVar54 = this.mEquipmentSkillList;
                                        if (local_818.mTypeEnum == ESPELL_TYPE.COUNTER_ATTACK)
                                        {
                                            local_818_skill = pLVar54[iVar43];
                                            var local_4a0 = local_818_skill;
                                            GStack_990_skill = this.mEquipmentSkillList[iVar56];
                                            var iVar55 = (GStack_990_skill.mActiveRate_Origin) + (local_818_skill.mActiveRate_Origin);
                                            var local_a40_spell = this.mEquipmentSkillList[iVar56];
                                            pLVar54 = this.mEquipmentSkillList;
                                            iVar53 = (local_a40_spell.mActiveRate_Origin) + (local_818_skill.mActiveRate_Current);
                                            local_740 = local_818_skill;
                                            local_740.mTableID = local_4a0.mTableID;
                                            local_740.mLevel = local_4a0.mLevel;
                                            local_740.mActiveRate_Origin = iVar55;
                                            local_740.mActiveRate_Current = iVar53;
                                            pLVar54[iVar43] = local_740;
                                        }
                                        else
                                        {
                                            local_740 = pLVar54[iVar43];
                                            pLVar48 = local_740.mSpellList[0];
                                            local_818 = pLVar48[0];
                                            if (local_818.mTypeEnum != ESPELL_TYPE.SWOON)
                                            {
                                                local_740 = this.mEquipmentSkillList[iVar43];
                                                pLVar48 = local_740.mSpellList[0];
                                                local_818 = pLVar48[0];
                                                if (local_818.mTypeEnum != ESPELL_TYPE.PIERCING)
                                                {
                                                    local_740 = this.mEquipmentSkillList[iVar43];
                                                    pLVar48 = local_740.mSpellList[0];
                                                    local_818 = pLVar48[0];
                                                    if (local_818.mTypeEnum != ESPELL_TYPE.BLOOD_SUCK)
                                                    {
                                                        local_740 = this.mEquipmentSkillList[iVar43];
                                                        pLVar48 = local_740.mSpellList[0];
                                                        local_818 = pLVar48[0];
                                                        if (local_818.mTypeEnum != ESPELL_TYPE.MINUS_ORIGIN_HP)
                                                        {
                                                            local_740 = this.mEquipmentSkillList[iVar43];
                                                            pLVar48 = local_740.mSpellList[0];
                                                            local_818 = pLVar48[0];
                                                            if (local_818.mTypeEnum != ESPELL_TYPE.SOURCE_DAMAGE_UP)
                                                            {
                                                                local_740 = this.mEquipmentSkillList[iVar43];
                                                                pLVar48 = local_740.mSpellList[0];
                                                                local_818 = pLVar48[0];
                                                                if (local_818.mTypeEnum != ESPELL_TYPE.SOURCE_DAMAGE_UP_2)
                                                                {
                                                                    local_740 = this.mEquipmentSkillList[iVar43];
                                                                    pLVar48 = local_740.mSpellList[0];
                                                                    local_818 = pLVar48[0];
                                                                    if (local_818.mTypeEnum != ESPELL_TYPE.SOURCE_DAMAGE_UP_BOSS)
                                                                    {
                                                                        local_740 = this.mEquipmentSkillList[iVar43];
                                                                        pLVar48 = local_740.mSpellList[0];
                                                                        local_818 = pLVar48[0];
                                                                        if (local_818.mTypeEnum != ESPELL_TYPE.TARGET_DAMAGE_DOWN)
                                                                        {
                                                                            local_740 = this.mEquipmentSkillList[iVar43];
                                                                            pSVar49 = UtilityClass.StrFormat("Wrong skill effect applied to equip skill ID: {0}", local_740.mTableID);
                                                                            Debug.LogError(pSVar49);
                                                                            goto LAB_016dc754;
                                                                        }
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                    local_740 = this.mEquipmentSkillList[iVar43];
                                                    pLVar48 = local_740.mSpellList[0];
                                                    local_ab0 = pLVar48[0];
                                                    var local_ab0_top = local_ab0;
                                                    iVar20 = local_ab0.mSourcePawnUID;
                                                    iVar46 = local_ab0.mChangeValue01;
                                                    iVar45 = local_ab0.mKeepTurn;
                                                    iVar42 = local_ab0.mResistancePriority;
                                                    var uVar2 = local_ab0.mResistancePriority;
                                                    local_818_skill = this.mEquipmentSkillList[iVar56];
                                                    pLVar48 = local_818_skill.mSpellList[0];
                                                    local_b00 = pLVar48[0];
                                                    iVar9 = local_b00.mChangeValue01;
                                                    GStack_990_skill = this.mEquipmentSkillList[iVar43];
                                                    pLVar48 = GStack_990_skill.mSpellList[0];
                                                    local_ab0.mTypeEnum = local_ab0_top.mTypeEnum;
                                                    local_ab0.mTermsEnum = local_ab0_top.mTermsEnum;
                                                    local_ab0.mTermsValue = local_ab0_top.mTermsValue;
                                                    local_ab0.mTableID = local_ab0_top.mTableID;
                                                    local_ab0.mActiveRate = local_ab0_top.mActiveRate;
                                                    local_ab0.mTargetGroupEnum = local_ab0_top.mTargetGroupEnum;
                                                    local_ab0.mTargetEnum = local_ab0_top.mTargetEnum;
                                                    local_ab0.mTargetCount = local_ab0_top.mTargetCount;
                                                    local_ab0.mEquipmentSkillTypeEnum = local_ab0_top.mEquipmentSkillTypeEnum;
                                                    local_ab0.mIsPassiveSkill = local_ab0_top.mIsPassiveSkill;
                                                    local_a40.mEquipmentSkillTypeEnum = local_ab0.mEquipmentSkillTypeEnum;
                                                    local_a40.mIsPassiveSkill = local_ab0.mIsPassiveSkill;
                                                    local_a40.mTargetGroupEnum = local_ab0.mTargetGroupEnum;
                                                    local_a40.mTargetEnum = local_ab0.mTargetEnum;
                                                    local_a40.mTargetCount = local_ab0.mTargetCount;
                                                    local_a40.mKeepTurn = iVar45;
                                                    local_a40.mResistancePriority = iVar42;
                                                    local_a40.mTypeEnum = local_ab0.mTypeEnum;
                                                    local_a40.mTermsEnum = local_ab0.mTermsEnum;
                                                    local_a40.mTermsValue = local_ab0.mTermsValue;
                                                    local_a40.mTableID = local_ab0.mTableID;
                                                    local_a40.mActiveRate = local_ab0.mActiveRate;
                                                    local_a40.mSourcePawnUID = iVar20;
                                                    local_a40.mTextShowTypeEnum_WhenApplySpell = local_ab0.mTextShowTypeEnum_WhenApplySpell;
                                                    local_a40.mTextShowTypeEnum_WhenDamageState = local_ab0.mTextShowTypeEnum_WhenDamageState;
                                                    local_a40.mIsOverlapApply = local_ab0.mIsOverlapApply;
                                                    local_a40.mApplyLimitGroup = local_ab0.mApplyLimitGroup;
                                                    local_a40.mCheckSpellValue = local_ab0_top.mCheckSpellValue;
                                                    local_a40.mChangeValue01 = (iVar9) + (iVar46);
                                                    pLVar48[0] = local_a40;
                                                    goto LAB_016dc754;
                                                }
                                            }
                                            local_740 = this.mEquipmentSkillList[iVar43];
                                            pLVar48 = local_740.mSpellList[0];
                                            local_ab0 = pLVar48[0];
                                            iVar42 = local_ab0.mTableID;
                                            iVar45 = local_ab0.mActiveRate;
                                            local_818_skill = this.mEquipmentSkillList[iVar56];
                                            pLVar48 = local_818_skill.mSpellList[0];
                                            local_b00 = pLVar48[0];
                                            iVar46 = local_b00.mActiveRate;
                                            GStack_990_skill = this.mEquipmentSkillList[iVar43];
                                            pLVar48 = GStack_990_skill.mSpellList[0];
                                            local_a40 = local_ab0;
                                            local_a40.mActiveRate = (iVar46) + (iVar45);
                                            local_a40.mTableID = iVar42;
                                            pLVar48[0] = local_a40;
                                        }
                                    LAB_016dc754:
                                        this.mEquipmentSkillList.RemoveAt(iVar56);
                                    }
                                }
                            }
                        } while (((-(1)) < (iVar44)) && iVar43 < iVar44--);
                    }
                    iVar43 = (iVar43) + (1);
                } while (true);
            }
            local_740 = this.mEquipmentSkillList[iVar43];
            iVar42 = local_740.mSpellList.Count;
            if ((iVar42) == (1))
            {
                local_740 = this.mEquipmentSkillList[iVar43];
                pLVar48 = local_740.mSpellList[0];
                iVar42 = pLVar48.Count;
                if ((iVar42) != (1))
                {
                    local_740 = this.mEquipmentSkillList[iVar43];
                    pSVar49 = UtilityClass.StrFormat("No spells in equipment skill table. tableID: {0}", local_740.mTableID);
                    Debug.LogError(pSVar49);
                }
            }
            else
            {
                local_740 = this.mEquipmentSkillList[iVar43];
                pSVar49 = UtilityClass.StrFormat("No spells in equipment skill table. tableID: {0}", local_740.mTableID);
                Debug.LogError(pSVar49);
            }
            iVar43 = (iVar43) + (1);
        } while (true);
    }

    public int GetPlacementSlotID()
    {
        return this.EBCMEJLEDOD;
    }

    public int GetPlacementTableID()
    {
        return this.KNGCPLMDPHP;
    }

    public int GetServerUID()
    {
        return this.JCCLLCJGJPK;
    }

    public void SetGrade(int IHPAGGKEFLD)
    {
        this.NOLBLLLMFOP = IHPAGGKEFLD;
        return;
    }

    public void SetGuildBossPhaseChanged(bool LHBIJLKDPEM)
    {
        this.MMGJMHPIODN = LHBIJLKDPEM;
        return;
    }

    public void SetSummonPawn(bool KELKOICNAKJ)
    {
        this.GANCMFAKGLK = KELKOICNAKJ;
        return;
    }

    public CharacterDataExtend GetCharacterExtendData()
    {
        return this.OMBLHLAIHNM;
    }

    public bool IsBattleToolSceneCharacter()
    {
        return this.DJFLPOHGHPB;
    }

    public BattlePawnBattleToolScript GetBattleToolScript()
    {
        bool bVar1;
        BattlePawnBattleToolScript pBVar2;

        bVar1 = EditorGameOption.IsBattleToolMode;
        pBVar2 = null;
        if (bVar1)
        {
            pBVar2 = this.KJNHGFKHHNH;
        }
        return pBVar2;
    }

    public BattlePawnSkillStr GetCoopAttackSkill()
    {
        return this.mCoopAttackSkill;
    }

    public int GetEquipmentSkillCount()
    {
        int iVar1;

        iVar1 = this.mEquipmentSkillList.Count;
        return iVar1;
    }

    public BattlePawnSkillStr GetEquipmentSkill(int IDMNGAEOCBB)
    {
        return this.mEquipmentSkillList[IDMNGAEOCBB];
    }

    public void MakeBlankTileResource()
    {
        EffectData[] pEVar1;
        UPResourceManager this_00;
        TableManager this_01;
        EffectData pEVar2;
        string value;
        CommonRscEnumData.Data pCVar5;
        uint uVar6;
        uint uStack_84;
        CommonRscStr GStack_80;

        if ((this.AJEMMEHIELC) == (null))
        {
            pEVar1 = new EffectData[5];
            this.AJEMMEHIELC = pEVar1;
            pEVar1 = new EffectData[5];
            this.OMJMKIBGEIF = pEVar1;
            if ((0) < (this.AJEMMEHIELC.Length))
            {
                uVar6 = 0;
                while (true)
                {
                    if ((this.AJEMMEHIELC.Length) <= (uVar6))
                    {
                        break;
                    }
                    pEVar1 = this.AJEMMEHIELC;
                    this_00 = UPResourceManager.Instance;
                    this_01 = TableManager.Instance;
                    pCVar5 = CommonRscEnumData.mResourceName_MakeBlankTile_Start;
                    GStack_80 = this_01.GetCommonRscInfo(pCVar5.mId);
                    pEVar2 = this_00.LoadComponentLimit<EffectData>(GStack_80.mRsc1, 10, "mResourceName_MakeBlankTile_End");
                    pEVar1[uVar6] = pEVar2;
                    pEVar1 = this.AJEMMEHIELC;
                    pEVar2 = pEVar1[uVar6];
                    uStack_84 = uVar6;
                    value = UtilityClass.StrFormat("Blank_Start_{0:00}", uStack_84);
                    pEVar2.name = value;
                    uVar6 = (uVar6) + (1);
                }
            }
            uVar6 = 0;
            while (true)
            {
                if ((this.OMJMKIBGEIF.Length) <= (uVar6))
                {
                    break;
                }
                pEVar1 = this.OMJMKIBGEIF;
                this_00 = UPResourceManager.Instance;
                this_01 = TableManager.Instance;
                pCVar5 = CommonRscEnumData.mResourceName_MakeBlankTile_End;
                GStack_80 = this_01.GetCommonRscInfo(pCVar5.mId);
                pEVar2 = this_00.LoadComponentLimit<EffectData>(GStack_80.mRsc1, 10, "mResourceName_MakeBlankTile_End");
                pEVar1[uVar6] = pEVar2;
                pEVar1 = this.OMJMKIBGEIF;
                pEVar2 = pEVar1[uVar6];
                uStack_84 = uVar6;
                value = UtilityClass.StrFormat("Blank_End_{0:00}", uStack_84);
                pEVar2.name = value;
                uVar6 = (uVar6) + (1);
            }
        }
        return;
    }

    public override GameObject GetSummonGimmickChangePositionEffect()
    {
        GameObject pGVar1;
        pGVar1 = this.EHOLBFPCOKE.GetSummonGimmickChangePositionEffect();
        return pGVar1;
    }

    public void NotifyClearRound()
    {
        GameInfo this_00;
        StageStr GStack_128;

        this_00 = GameInfo.Instance;
        GStack_128 = this_00.CurrentStage;
        if (((GStack_128.mBattle_mode) != ESTAGE_BATTLE_TYPE.WAVE) || (GetPartyType() != EPARTY_TYPE.USER && GetPartyType() != EPARTY_TYPE.USER_FRIEND))
        {
            this.ChangeVisible(false);
            this.SetActive(false);
            this.JPJEGFMPCKA = false;
            this.LAPHLPPJJAC = false;
        }
        this.DMLNBJEIOFG.Clear();
        this.RemoveBlankTile(100);
        return;
    }

    public void ChangeVisible(bool FMJMPNAMHEN)
    {
        bool bVar1;
        UIManager this_00;
        BaseSubUI x;
        UI_Battle this_01;
        BattlePawn AJJEPFPPHON;

        this.ChangeVisible(FMJMPNAMHEN);
        this_00 = UIManager.Instance;
        x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Battle_Boss_Direction_Skip);
        bVar1 = x == null;
        if (bVar1)
        {
            this_01 = UI_Battle.Instance;
            AJJEPFPPHON = this.GetBattlePawnReference();
            this_01.ShowHpBar(AJJEPFPPHON, FMJMPNAMHEN);
            return;
        }
        return;
    }

    public void RemoveBlankTile(int IKNPJEDDCOB)
    {
        int iVar1;
        int iVar2;
        List<Vector2> this_00;
        Stage pSVar3;
        int index;
        EffectData[] pEVar6;
        Vector2 item;
        BlankTileInfo BVar7;

        this_00 = new();
        item = Vector2.zero;
        this_00.Add(item);
        iVar1 = this.GAAKJNLIGHF.Count;
        iVar2 = Mathf.Min(iVar1, IKNPJEDDCOB);
        if ((0) < (iVar2))
        {
            index = 0;
            do
            {
                pSVar3 = Stage.Instance;
                BVar7 = this.GAAKJNLIGHF[index];
                iVar1 = pSVar3.GetCurrentMapTile(BVar7.mVecBlankTile);
                if ((iVar1) == (10000))
                {
                    pSVar3 = Stage.Instance;
                    BVar7 = this.GAAKJNLIGHF[index];
                    pSVar3.SetCurrentMapTile(BVar7.mVecBlankTile, this_00, 0);
                }
                index = (index) + (1);
            } while ((iVar2) != (index));
            do
            {
                pEVar6 = this.AJEMMEHIELC;
                BVar7 = this.GAAKJNLIGHF[0];
                pEVar6[BVar7.nEffectIndex].Stop(false);
                pEVar6 = this.OMJMKIBGEIF;
                BVar7 = this.GAAKJNLIGHF[0];
                pEVar6[BVar7.nEffectIndex].Play(1.0f, Vector3.zero, false, null);
                this.GAAKJNLIGHF.RemoveAt(0);
                iVar2 = (iVar2) + (-(1));
            } while ((iVar2) != (0));
        }
        return;
    }

    public void ChangeMyStandTile(Vector2 FHMIJAOPFBK)
    {
        int iVar1;
        int iVar2;
        Stage pSVar3;
        List<Vector2> MBABIMEILAI;

        if (((FHMIJAOPFBK.x) < (0.0)) || ((FHMIJAOPFBK.y) < (0.0)))
        {
            return;
        }
        if (((0.0) <= (this.LGJNABFPJOO.x)) && ((0.0) <= (this.LGJNABFPJOO.y)))
        {
            pSVar3 = Stage.Instance;
            iVar1 = pSVar3.GetCurrentMapTile(this.LGJNABFPJOO);
            iVar2 = this.GetUID();
            if ((iVar1) == (iVar2))
            {
                pSVar3 = Stage.Instance;
                pSVar3.SetCurrentMapTile(this.LGJNABFPJOO, this.HDGPMPMHMDM, 0);
            }
        }
        this.LGJNABFPJOO.x = FHMIJAOPFBK.x;
        this.LGJNABFPJOO.y = FHMIJAOPFBK.y;
        pSVar3 = Stage.Instance;
        MBABIMEILAI = this.HDGPMPMHMDM;
        iVar1 = this.GetUID();
        pSVar3.SetCurrentMapTile(FHMIJAOPFBK, MBABIMEILAI, iVar1);
        return;
    }

    public Vector2 GetDestTile()
    {
        return this.OHGNJPIAOCK;
    }

    public Vector2 GetSelectTile()
    {
        return this.JBMHLKKICAG;
    }

    public bool GetBigBossShape()
    {
        return this.PKOPBFLHNKH;
    }

    public IEnumerator GotoState(EBATTLE_PAWN_STATE newStateEnum, DamageStr damage)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int GJFGDJHLAGM;
        EBATTLE_PAWN_STATE bVar1;
        TableManager this_00;
        UI_Battle this_01;
        BattlePawnState pOVar2;
        BattlePawnState this_02;
        BattlePawn AJJEPFPPHON;
        EBATTLE_PAWN_STATE key;
        DamageStr GStack_260;
        DamageStr GStack_218;
        SpellTableStr auStack_1d0;
        DamageStr auStack_188;
        SpellTableStr auStack_e8;

        AJJEPFPPHON = this;
        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                if ((AJJEPFPPHON.AGIGKBCNFEH) == EBATTLE_PAWN_STATE.DIE)
                {
                    key = EBATTLE_PAWN_STATE.DIE;
                }
                else
                {
                    key = newStateEnum;
                    AJJEPFPPHON.AGIGKBCNFEH = newStateEnum;
                }
                this_02 = AJJEPFPPHON.IDPBNPEDBKM[key];
                GStack_260 = damage;
                this_02.BeginState(GStack_260);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                if ((AJJEPFPPHON.AGIGKBCNFEH) != EBATTLE_PAWN_STATE.DIE)
                {
                    pOVar2 = AJJEPFPPHON.IDPBNPEDBKM[AJJEPFPPHON.AGIGKBCNFEH];
                    bVar1 = newStateEnum;
                    if ((pOVar2) != (null))
                    {
                        pOVar2.MOEOIJJBKLF = false;
                        pOVar2.InnerEndState(bVar1);
                        if ((AJJEPFPPHON.AGIGKBCNFEH) == EBATTLE_PAWN_STATE.DIE)
                        {
                            AJJEPFPPHON.AGIGKBCNFEH = newStateEnum;
                        }
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
                if ((newStateEnum == EBATTLE_PAWN_STATE.DAMAGE || newStateEnum == EBATTLE_PAWN_STATE.DAMAGE_NOT_ANIMATION_TO_DIE) && ((0) < (damage.mSpellTableID)))
                {
                    this_00 = TableManager.Instance;
                    auStack_e8 = this_00.GetSpellTable(damage.mSpellTableID);
                    this_01 = UI_Battle.Instance;
                    GJFGDJHLAGM = damage.mDamageValue;
                    auStack_188 = damage;
                    auStack_1d0 = auStack_e8;
                    GStack_218 = auStack_188;
                    this_01.ShowSpellTextByShowType(auStack_e8.mTextShowTypeEnum_WhenDamageState, AJJEPFPPHON, auStack_1d0, GJFGDJHLAGM, GStack_218);
                }
            }
            yield break;
        }
    }

    public void GotoState_Stand(bool MDDBAJEJDCF)
    {
        bool bVar1;
        IEnumerator pIVar2;
        TableManager this_00;
        GameObject this_01;
        EBATTLE_PAWN_STATE BJEPGOLHPMH;
        DamageStr OHHLEPDKMCN;
        DamageStr GStack_108;
        DamageStr GStack_c0;
        DamageStr GStack_78;

        OHHLEPDKMCN = new();
        if ((this.mIsEnd_Pattern_Hackle) != (false))
        {
            this.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STAND, false, 0, 0.0f);
            GStack_78 = new();
            pIVar2 = this.GotoState(GameDefine.EBATTLE_PAWN_STATE.STAND, GStack_78);
            this.StartCoroutine(pIVar2);
            this.mIsEnd_Pattern_Hackle = false;
            return;
        }
        if (((this.NMINJKNFJOH) == (false)) || IsExistSkillPattern())
        {
            if ((this.IKPECOHMICK) != (false))
            {
                return;
            }
            this.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STAND, MDDBAJEJDCF, 0, 0.0f);
            this_00 = TableManager.Instance;
            bVar1 = this_00.IsBlockedFunctionControl("203003");
            if (bVar1)
            {
                BJEPGOLHPMH = GameDefine.EBATTLE_PAWN_STATE.STAND;
            }
            else
            {
                this_01 = this.gameObject;
                bVar1 = this_01.activeSelf;
                if (!(bVar1))
                {
                    return;
                }
                GStack_108 = new();
                BJEPGOLHPMH = GameDefine.EBATTLE_PAWN_STATE.STAND;
                OHHLEPDKMCN = GStack_108;
            }
        }
        else
        {
            GStack_c0 = new();
            BJEPGOLHPMH = GameDefine.EBATTLE_PAWN_STATE.PREPARE_PATTERN_ATTACK;
            OHHLEPDKMCN = GStack_c0;
        }
        pIVar2 = this.GotoState(BJEPGOLHPMH, OHHLEPDKMCN);
        this.StartCoroutine(pIVar2);
        return;
    }

    public void NotifyPrepareRound(bool AGPNFNBNJDI, Vector2 OIMNJGAIEPN)
    {
        Vector3 value;
        Vector3 euler;
        bool bVar3;
        EPARTY_TYPE GVar4;
        int iVar5;
        GameDefine.EDIRECTION PHHIJFEBPCL;
        Stage pSVar6;
        TableManager this_00;
        GameInfo this_01;
        BattlePawnStatus this_02;
        UI_Battle this_03;
        Transform pTVar8;
        float fVar9;
        Vector3 VVar10;
        Quaternion value_00;
        Color CVar11;
        StageStr local_158;
        Vector3 local_158_vec;

        this.ResetDimmed();
        this.KDCGDDPHEHG = false;
        this.NGNCHKBNHMA = false;
        if (((0.0) <= (OIMNJGAIEPN.x)) && ((0.0) <= (OIMNJGAIEPN.y)))
        {
            this.IJGKBPCGLHE.x = OIMNJGAIEPN.x;
            this.IJGKBPCGLHE.y = OIMNJGAIEPN.y;
        }
        this.LAPHLPPJJAC = false;
        this.SetEmptyMyStandTile();
        this.GBJHNKMFHOE = false;
        this.PKHJEFKNLML = false;
        this.mIsCharming = false;
        this.mIsEnd_Pattern_Hackle = false;
        this.LGJNABFPJOO = this.IJGKBPCGLHE;
        this.OHGNJPIAOCK = this.IJGKBPCGLHE;
        this.IKPECOHMICK = false;
        GVar4 = this.GetPartyType();
        if (GVar4 == (GameDefine.EPARTY_TYPE.USER))
        {
            pSVar6 = Stage.Instance;
            iVar5 = pSVar6.CurrentRoundIndex;
            if ((0) < (iVar5))
            {
                this.ChangeVisible(false);
            }
        }
        pTVar8 = this.HFPOFOKKJBH;
        VVar10.x = (this.IJGKBPCGLHE.x) + (0.5f);
        VVar10.y = 0;
        VVar10.z = (this.IJGKBPCGLHE.y) + (0.5f);
        local_158_vec = new(VVar10.x, 0, VVar10.z);
        value = local_158_vec;
        pTVar8.position = value;
        VVar10 = this.HFPOFOKKJBH.position;
        this.FNDIKFBAFNO = VVar10;
        this.FLMOMBNOFBN = VVar10;
        this.CCOOCIOIOFN = 0;
        if (AGPNFNBNJDI)
        {
            if ((this.CNAHPPGCNJK) == ECHARACTER_TYPE.GIMMICK_TOWER)
            {
                PHHIJFEBPCL = GameDefine.EDIRECTION.DIRECTION_DOWN;
            }
            else
            {
                GVar4 = this.GetPartyType();
                if (GVar4 == (GameDefine.EPARTY_TYPE.USER))
                {
                    this_00 = TableManager.Instance;
                    this_01 = GameInfo.Instance;
                    local_158 = this_01.CurrentStage;
                    PHHIJFEBPCL = this_00.GetStageUserInitRotation(local_158.mUserPlacementTableID, this.IJGKBPCGLHE);
                    this.PBNDPBLIHGB = PHHIJFEBPCL;
                }
                else
                {
                    PHHIJFEBPCL = this.PBNDPBLIHGB;
                }
            }
            pTVar8 = this.HFPOFOKKJBH;
            local_158_vec = new(0, (int) PHHIJFEBPCL, 0);
            euler = local_158_vec;
            value_00 = Quaternion.Euler(euler);
            pTVar8.rotation = value_00;
            this.SetCurrentDirectionAndRotation(PHHIJFEBPCL);
            this.JPJEGFMPCKA = false;
        }
        pSVar6 = Stage.Instance;
        fVar9 = pSVar6.GetCurrentMap_ShadowPower();
        this.IFLCDFNCKLP = fVar9;
        pSVar6 = Stage.Instance;
        fVar9 = pSVar6.GetCurrentMap_ShadowLengthX();
        this.CGMIPHHPJBF = fVar9;
        pSVar6 = Stage.Instance;
        fVar9 = pSVar6.GetCurrentMap_ShadowLengthY();
        this.BKAFIKJKGBB = fVar9;
        pSVar6 = Stage.Instance;
        CVar11 = pSVar6.GetCurrentMap_GetCharacterOutRimColor();
        this.FFFFIDGOGJH = CVar11;
        pSVar6 = Stage.Instance;
        fVar9 = pSVar6.GetCurrentMap_GetCharacterLightProbeSetValue();
        this.KLNPKIPNDLH = fVar9;
        this.Inner_NotifyPrepareRound_Skill();
        this.Inner_NotifyPrepareRound_Damage();
        this.Inner_NotifyPrepareRound_Attack();
        this.RemoveBlankTile(100);
        this.ICNMLCPMIOL = 0;
        this.KIOKJOCPCDD = false;
        var pMVar7 = this.PlayAllAttackRangeEffectByDistance();
        this.StopCoroutine(pMVar7);
        this.Inner_NotifyPrepareRound_Info();
        if (AGPNFNBNJDI)
        {
            this.Inner_NotifyPrepareRound_AppliedSpell();
        }
        this.MMIABAIGEOA.Clear();
        this_02 = this.GetStatus();
        pMVar7 = null;
        iVar5 = this_02.GetHPValue_Current();
        if ((0) < (iVar5))
        {
            this.ChangeMyStandTile(this.LGJNABFPJOO);
        }
        pSVar6 = Stage.Instance;
        if ((pSVar6) != (null))
        {
            pMVar7 = null;
            bVar3 = pSVar6.IsFirstDungeonEnter();
            if ((bVar3) && ((this.GANCMFAKGLK) != (false)))
            {
                this.SetEmptyMyStandTile();
                local_158.mID = 0;
                local_158.mChapter_id = 0;
                local_158_vec = new(-1, -1);
                this.LGJNABFPJOO = local_158_vec;
            }
            this.SetEnableCollider(true);
            if ((this.NHKOIDDFDIO) != (false))
            {
                this_03 = UI_Battle.Instance;
                this_03.NotifyBossPawn(this);
            }
            return;
        }
    }

    public void Inner_NotifyPrepareRound_AppliedSpell()
    {
        this.GJKDCMJNDBP = 0;
        this.RemoveSpellAll(false, GameDefine.ESPELL_TYPE.NONE);
        this.KKEMOBHOFIG.Clear();
        return;
    }

    public void Inner_NotifyPrepareRound_Attack()
    {
        Inlined.FUN_01df8d68(ref this.HBMPLFNKPJN);
        Inlined.FUN_01df8e60(ref this.NNAHCJADDMG);
        Inlined.FUN_01df8d68(ref this.HBMPLFNKPJN);
        this.FEHBLIEOIKF = -(1);
        return;
    }

    public void Inner_NotifyPrepareRound_Damage()
    {
        Inlined.FUN_01df8f40(ref this.MNAMJEADIGA);
        Inlined.FUN_01df8fe4(ref this.HGFMODNPJIB);
        Inlined.FUN_01a25f10(ref this.CEAFDPFOPLJ);
        return;
    }

    public void Inner_NotifyPrepareRound_Info()
    {
        EPARTY_TYPE GVar1;
        int iVar2;
        Stage pSVar3;

        this.NMBBDDEMAEI = false;
        GVar1 = this.GetPartyType_Origin();
        if (GVar1 == (GameDefine.EPARTY_TYPE.USER))
        {
            pSVar3 = Stage.Instance;
            iVar2 = pSVar3.CurrentWaveIndex;
            if ((iVar2) < (1))
            {
                pSVar3 = Stage.Instance;
                iVar2 = pSVar3.CurrentRoundIndex;
                if ((iVar2) < (1))
                {
                    this.BOHHNKHIOPB = false;
                }
            }
        }
        this.LEKIMCPDPCN = false;
        return;
    }

    public void Inner_NotifyPrepareRound_Skill()
    {
        int iVar1;
        int iVar2;
        BattlePawnSkillStr GStack_190;

        this.NMINJKNFJOH = false;
        this.MGMFIFBCCOB = false;
        this.ALFLBKBBMEO = -(1);
        this.EKDEBKFFKGF = 0;
        this.CNFKNGGHJAB = 0;
        this.DLJNFEBAMNC = 0;
        this.INLCPNGDENN = 0;
        iVar2 = 0;
        while (true)
        {
            iVar1 = this.mNormalSkillList.Count;
            if ((iVar1) <= (iVar2))
            {
                break;
            }
            GStack_190 = this.mNormalSkillList[iVar2];
            Inlined.FUN_01a249d4(ref GStack_190);
            this.mNormalSkillList[iVar2] = GStack_190;
            iVar2 = (iVar2) + (1);
        }
        iVar2 = 0;
        while (true)
        {
            iVar1 = this.mEquipmentSkillList.Count;
            if ((iVar1) <= (iVar2))
            {
                break;
            }
            GStack_190 = this.mEquipmentSkillList[iVar2];
            Inlined.FUN_01a249d4(ref GStack_190);
            this.mEquipmentSkillList[iVar2] = GStack_190;
            iVar2 = (iVar2) + (1);
        }
        Inlined.FUN_01a249d4(ref this.mCoopAttackSkill);
        return;
    }

    public IEnumerator PlayAllAttackRangeEffectByDistance()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar2;
        List<EffectData> this_00;
        EffectData this_01;
        BattleRule this_02;
        List<Vector2> pLVar3;
        BattlePawn this_03;
        int index;
        int index_00;
        int index_01;
        float fVar4;
        float fVar5;
        Vector2 IMPDMNPAFLN;
        Vector3 ELKGHHPHIHC;
        BattlePawnSkillStr auStack_138;
        AttackSkillEffectByDistanceStr auStack_138_dist;
        float NABJMLFEDAJ = 0;
        float pfStack_160;

        this_03 = this;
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
                iVar2 = this_03.GetCurrentActiveSkillIndex();
                auStack_138 = this_03.GetNormalSkill(iVar2, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                NABJMLFEDAJ = auStack_138.mDamageApplyDelay;
            }
            pfStack_160 = NABJMLFEDAJ;
            index = 0;
            do
            {
                iVar2 = this_03.HKDHALCIFLM.Count;
                if ((iVar2) <= (index))
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
                auStack_138_dist = this_03.HKDHALCIFLM[index];
                index_00 = auStack_138_dist.mPlayIndex;
                fVar5 = auStack_138_dist.mStartTime;
                if ((auStack_138_dist.mIsActive != (false)) && (auStack_138_dist.mPlayIndex < auStack_138_dist.mPlayMaxCount))
                {
                    fVar4 = Time.time;
                    if ((fVar5) <= (fVar4))
                    {
                        index_01 = 0;
                        while (true)
                        {
                            pLVar3 = auStack_138_dist.mPlayTileList[index_00];
                            iVar2 = pLVar3.Count;
                            if ((iVar2) <= (index_01))
                            {
                                break;
                            }
                            pLVar3 = auStack_138_dist.mPlayTileList[index_00];
                            IMPDMNPAFLN = pLVar3[index_01];
                            ELKGHHPHIHC = BattleUtility.ConvertTileToWorldPos(IMPDMNPAFLN);
                            this_00 = auStack_138_dist.mEffectList[index_00];
                            this_01 = this_00[index_01];
                            this_01.Play_1(null, string.Empty, ELKGHHPHIHC, 1.0f, Vector3.zero, false);
                            iVar1 = (this_03.ICNMLCPMIOL) + (-(1));
                            this_03.ICNMLCPMIOL = iVar1;
                            if ((iVar1) < (1))
                            {
                                this_02 = BattleRule.Instance;
                                this_02.NotifyActiveSkillAttackerEffectByDirection();
                            }
                            index_01 = (index_01) + (1);
                        }
                        index_00 = (index_00) + (1);
                        fVar5 = (fVar4) + (pfStack_160);
                    }
                    auStack_138_dist.mStartTime = fVar5;
                    auStack_138_dist.mPlayIndex = index_00;
                    this_03.HKDHALCIFLM[index] = auStack_138_dist;
                }
                index = (index) + (1);
            } while (true);
        }
    }

    public void PlayLegendLoopEffect()
    {
        bool bVar1;
        BattlePawn OEOJJLABFMK;
        BattlePawn LBGLNKLKCMK;
        EffectData pEVar2;
        string ENJMEJBJNEL;
        float APOEDBONDJF;
        Vector3 KPJMPKCIFPB;

        pEVar2 = this.BLEGCNLMCKN;
        bVar1 = pEVar2 != null;
        if (bVar1)
        {
            bVar1 = this.BLEGCNLMCKN.GetIsPlaying();
            if (!(bVar1))
            {
                pEVar2 = this.BLEGCNLMCKN;
                ENJMEJBJNEL = String.Empty;
                KPJMPKCIFPB = Vector3.zero;
                OEOJJLABFMK = this.GetBattlePawnReference();
                LBGLNKLKCMK = this.GetBattlePawnReference();
                APOEDBONDJF = this.GetEffectScale();
                pEVar2.Play_2(null, ENJMEJBJNEL, KPJMPKCIFPB, OEOJJLABFMK, LBGLNKLKCMK, APOEDBONDJF, Vector3.zero, false, null);
                return;
            }
        }
        return;
    }

    public void RemoveSpellAll(bool GDIBEPEMODM, ESPELL_TYPE EDPEGBDNMFK)
    {
        int iVar1;
        List<int> this_00;
        int iVar3;
        AppliedSpellStr local_218;

        this_00 = new();
        iVar1 = this.GetAppliedSpellCount();
        if (GDIBEPEMODM)
        {
            if ((0) < (iVar1))
            {
                iVar3 = 0;
                do
                {
                    local_218 = this.GetAppliedSpell(iVar3);
                    if (((local_218.mKeepTurn_Origin) < (100)) && ((EDPEGBDNMFK == ESPELL_TYPE.NONE) || ((local_218.mSpellInfo.mTypeEnum) != EDPEGBDNMFK)))
                    {
                        this_00.Add(local_218.mUID);
                    }
                    iVar3 = (iVar3) + (1);
                } while ((iVar1) != (iVar3));
            }
        }
        else if (0 < iVar1)
        {
            iVar3 = 0;
            do
            {
                local_218 = this.GetAppliedSpell(iVar3);
                if ((EDPEGBDNMFK == ESPELL_TYPE.NONE) || ((local_218.mSpellInfo.mTypeEnum) != EDPEGBDNMFK))
                {
                    this_00.Add(local_218.mUID);
                }
                iVar3 = (iVar3) + (1);
            } while ((iVar1) != (iVar3));
        }
        iVar3 = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (iVar3))
            {
                break;
            }
            iVar1 = this_00[iVar3];
            this.RemoveAppliedSpellByUID(iVar1);
            iVar3 = (iVar3) + (1);
        }
        return;
    }

    public void RemoveAppliedSpellByUID(int CBDDLPOPHEP)
    {
        object[] args;
        string pSVar4;
        int uVar6;
        AppliedSpellStr JKAPBKMDFHI;
        bool uVar8;
        IDictionary<int, AppliedSpellStr> pIVar11;
        AppliedSpellStr local_3b0;
        AppliedSpellStr GStack_1f8;

        uVar6 = CBDDLPOPHEP;
        GStack_1f8 = new();
        pIVar11 = this.JJOEMLCGIMD;
        uVar8 = pIVar11.ContainsKey(uVar6);
        if (!uVar8)
        {
            args = new object[4];
            args[0] = "RemoveAppliedSpellByUID() can not find uid : ";
            pSVar4 = this.name;
            args[1] = pSVar4;
            args[2] = ", ";
            args[3] = CBDDLPOPHEP;
            pSVar4 = string.Concat(args);
            LogClass.DebugLogWarning(pSVar4, null);
        }
        else
        {
            pIVar11 = this.JJOEMLCGIMD;
            local_3b0 = pIVar11[uVar6];
            GStack_1f8 = local_3b0;
            pIVar11 = this.JJOEMLCGIMD;
            pIVar11.Remove(uVar6);
            this.InnerRemoveSpell(GStack_1f8);
            JKAPBKMDFHI = GStack_1f8;
            this.InnerRemoveSpell_EffectAndUI(JKAPBKMDFHI);
            if ((GStack_1f8.mSpellInfo.mFunctionTypeEnum) == ESPELL_FUNCTION_TYPE.FUNCTION_11)
            {
                this.ReleaseNotActionState();
            }
        }
        return;
    }

    public void InnerRemoveSpell(AppliedSpellStr JKAPBKMDFHI)
    {
        ESPELL_FUNCTION_TYPE bVar1;
        ESPELL_FUNCTION_TYPE uVar2;

        bVar1 = JKAPBKMDFHI.mSpellInfo.mFunctionTypeEnum;
        uVar2 = bVar1;
        if ((bVar1) < ESPELL_FUNCTION_TYPE.FUNCTION_5)
        {
            if ((uVar2) == ESPELL_FUNCTION_TYPE.NONE)
            {
                this.InnerRemoveSpellFunction_0(JKAPBKMDFHI);
                return;
            }
            if (uVar2 == ESPELL_FUNCTION_TYPE.FUNCTION_1 || uVar2 == ESPELL_FUNCTION_TYPE.FUNCTION_2 || uVar2 == ESPELL_FUNCTION_TYPE.FUNCTION_3 || uVar2 == ESPELL_FUNCTION_TYPE.FUNCTION_4 || uVar2 == ESPELL_FUNCTION_TYPE.FUNCTION_15)
            {
                this.InnerRemoveSpell_RollbackValue(JKAPBKMDFHI);
                return;
            }
        }
        return;
    }

    public void InnerRemoveSpellFunction_0(AppliedSpellStr JKAPBKMDFHI)
    {
        ESPELL_TYPE sVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        BattlePartyManager pBVar5;
        BattlePawn pBVar6;
        BattlePawnStatus pBVar7;
        GameObject BGPFPBHEKJL;
        BattleParty this_00;
        BattlePawnResource this_01;
        EffectData this_02;
        BattlePawn OEOJJLABFMK;
        AppliedSpellStr pGVar9;
        PawnResource pPVar10;
        string ENJMEJBJNEL;
        Vector3 KPJMPKCIFPB;
        Vector2 local_58;
        Vector2 local_48;

        pGVar9 = JKAPBKMDFHI;
        sVar1 = JKAPBKMDFHI.mSpellInfo.mTypeEnum;
        if ((sVar1) < ESPELL_TYPE.HIDE)
        {
            if ((sVar1) < ESPELL_TYPE.PULL)
            {
                if ((sVar1) == ESPELL_TYPE.SHIELD)
                {
                    this.DestroyShield();
                }
                else if (sVar1 == ESPELL_TYPE.SHARE_DAMAGE)
                {
                    this.NJOPLFPJECE.SetShareDamagePawnUID(0);
                }
                else if (sVar1 == ESPELL_TYPE.MUTATION)
                {
                    this.PEFNAJAEHKP = true;
                }
            }
            else
            {
                if ((sVar1) != ESPELL_TYPE.REDUCE_ATTACK_RANGE)
                {
                    if ((sVar1) == ESPELL_TYPE.CHARM)
                    {
                        pBVar7 = this.GetStatus();
                        iVar3 = pBVar7.GetHPValue_Current();
                        if ((0) < (iVar3))
                        {
                            pBVar5 = BattlePartyManager.Instance;
                            iVar3 = this.GetUID();
                            if ((pBVar5) != (null))
                            {
                                pBVar5.ResetChangeParty(iVar3);
                                return;
                            }
                        }
                        this.mIsCharming = true;
                        return;
                    }
                    if ((sVar1) != ESPELL_TYPE.EXPAND_ATTACK_RANGE)
                    {
                        return;
                    }
                }
                this.LDGHLMLGEDA = this.EOHNANGOKMH;
                this.GDOBJHAKGOO = this.NGKBPOHCEEK;
            }
        }
        else if (sVar1 < ESPELL_TYPE.BLOCK_BY_ATTACK_ORDER)
        {
            if ((sVar1) == ESPELL_TYPE.HIDE)
            {
                this.StopShader_Transparent();
            }
            else if (sVar1 == ESPELL_TYPE.CHARACTER_LOCK)
            {
                pBVar5 = BattlePartyManager.Instance;
                iVar3 = this.GetPartyUID();
                this_00 = pBVar5.GetPartyByUID(iVar3);
                this_00.ResetCharacterLock(this);
            }
            else if ((sVar1 == ESPELL_TYPE.PROVOCATION) && (this.KIAPJCNAGBN != null))
            {
                this.StopCoroutine(this.KIAPJCNAGBN);
                this.KIAPJCNAGBN = null;
                pPVar10 = this.JMMIEJEANBO.HPOFEHFBNFI;
                BGPFPBHEKJL = pPVar10.GetGameobjectProvation();
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                this.JMMIEJEANBO = null;
            }
        }
        else if (sVar1 < ESPELL_TYPE.ADDITIONAL_DAMAGE_BY_SPELL_TYPE)
        {
            if ((sVar1) == ESPELL_TYPE.SPELL_VALUE_DOWN)
            {
                this.AddAppliedSpellValue01((ESPELL_TYPE) JKAPBKMDFHI.mSpellInfo.mChangeValue02, JKAPBKMDFHI.mSpellInfo.mChangeValue01);
            }
            else if (sVar1 == ESPELL_TYPE.ORIGIN_CURRENT_HP_UP)
            {
                this.InnerRemoveSpell_RollbackValue(JKAPBKMDFHI);
                iVar3 = this.GetBaseValue(JKAPBKMDFHI, JKAPBKMDFHI.mSpellInfo.mBaseValue01Enum, 1, true);
                iVar4 = this.GetBaseValue(JKAPBKMDFHI, JKAPBKMDFHI.mSpellInfo.mBaseValue02Enum, 1, true);
                if ((iVar3) < (iVar4))
                {
                    this.InnerApplySpell_SetValue(JKAPBKMDFHI, JKAPBKMDFHI.mSpellInfo.mBaseValue02Enum, iVar3, false);
                }
            }
        }
        else if ((sVar1 == ESPELL_TYPE.CHANGE_POSITION_RETURN) || (sVar1 == ESPELL_TYPE.CHANGE_POSITION_RETURN_DIRECTION))
        {
            local_48 = new(-1, -1);
            local_58 = new(-1, -1);
            pBVar5 = BattlePartyManager.Instance;
            pBVar6 = pBVar5.GetPawnByUID(JKAPBKMDFHI.mSourcePawnUID, false);
            local_48 = pBVar6.LGJNABFPJOO;
            local_58 = this.LGJNABFPJOO;
            pBVar7 = pBVar6.GetStatus();
            iVar3 = pBVar7.GetHPValue_Current();
            if ((0) < (iVar3))
            {
                pBVar7 = this.GetStatus();
                iVar3 = pBVar7.GetHPValue_Current();
                if ((0) < (iVar3))
                {
                    pBVar6.SetEmptyMyStandTile();
                    this.SetEmptyMyStandTile();
                    pBVar6.ChangeMyStandTile(local_58);
                    this.ChangeMyStandTile(local_48);
                    pBVar6.GotoState_ChangePosition(local_58, JKAPBKMDFHI, false);
                    pGVar9 = JKAPBKMDFHI;
                    this.GotoState_ChangePosition(local_48, JKAPBKMDFHI, false);
                    this_01 = pBVar6.GetResourceInfo();
                    this_02 = this_01.GetSpellEffect(JKAPBKMDFHI.mSpellInfo.mTableID, BattlePawnResource.ESpellEffectTimingType.Destroy);
                    bVar2 = this_02 != null;
                    if (bVar2)
                    {
                        ENJMEJBJNEL = String.Empty;
                        KPJMPKCIFPB = Vector3.zero;
                        OEOJJLABFMK = pBVar6.GetBattlePawnReference();
                        pBVar6 = pBVar6.GetBattlePawnReference();
                        this_02.Play_2(null, ENJMEJBJNEL, KPJMPKCIFPB, OEOJJLABFMK, pBVar6, 1.0f, Vector3.zero, false, null);
                    }
                }
            }
        }
        return;
    }

    public void AddAppliedSpellValue01(ESPELL_TYPE BCOMEAPPIDP, int HIEFNAKNKJF)
    {
        int uVar1;
        StringBuilder this_00;
        IEnumerator<KeyValuePair<int, AppliedSpellStr>> plVar3;
        bool uVar8;
        IDictionary<int, AppliedSpellStr> pIVar13;
        AppliedSpellStr auStack_910;
        AppliedSpellStr auStack_758;
        KeyValuePair<int, AppliedSpellStr> auStack_5a0;
        AppliedSpellStr auStack_5a0_spell;
        KeyValuePair<int, AppliedSpellStr> auStack_3e0;
        AppliedSpellStr local_220;
        StringBuilder local_68;
        StringBuilder in_x4;

        local_220 = new();
        auStack_3e0 = new();
        this_00 = new();
        pIVar13 = this.JJOEMLCGIMD;
        local_68 = this_00;

        plVar3 = pIVar13.GetEnumerator();
        do
        {
            do
            {
                uVar8 = plVar3.MoveNext();
                if (!uVar8)
                {
                    return;
                }
                auStack_5a0 = plVar3.Current;
                auStack_3e0 = auStack_5a0;
                auStack_758 = auStack_3e0.Value;
                local_220 = auStack_758;
            } while ((local_220.mSpellInfo.mTypeEnum) != BCOMEAPPIDP);
            if (local_220.mSpellInfo.mFunctionTypeEnum == ESPELL_FUNCTION_TYPE.FUNCTION_1
                || local_220.mSpellInfo.mFunctionTypeEnum == ESPELL_FUNCTION_TYPE.FUNCTION_2
                || local_220.mSpellInfo.mFunctionTypeEnum == ESPELL_FUNCTION_TYPE.FUNCTION_3
                || local_220.mSpellInfo.mFunctionTypeEnum == ESPELL_FUNCTION_TYPE.FUNCTION_4)
            {
                uVar1 = (local_220.mSpellInfo.mChangeValue01) + (HIEFNAKNKJF);
                in_x4 = local_68;
                switch (local_220.mSpellInfo.mFunctionTypeEnum)
                {
                    case ESPELL_FUNCTION_TYPE.FUNCTION_1:
                        this.InnerRemoveSpell(local_220);
                        local_220.mSpellInfo.mChangeValue01 = uVar1;
                        this.InnerApplySpell_Function_1(local_220, 0, false, in_x4);
                        break;
                    case ESPELL_FUNCTION_TYPE.FUNCTION_2:
                        this.InnerRemoveSpell(local_220);
                        local_220.mSpellInfo.mChangeValue01 = uVar1;
                        this.InnerApplySpell_Function_2(local_220, 0, in_x4);
                        break;
                    case ESPELL_FUNCTION_TYPE.FUNCTION_3:
                        this.InnerRemoveSpell(local_220);
                        local_220.mSpellInfo.mChangeValue01 = uVar1;
                        this.InnerApplySpell_Function_3(local_220, 0, in_x4);
                        break;
                    case ESPELL_FUNCTION_TYPE.FUNCTION_4:
                        this.InnerRemoveSpell(local_220);
                        local_220.mSpellInfo.mChangeValue01 = uVar1;
                        this.InnerApplySpell_Function_4(local_220, 0, in_x4);
                        break;
                }
            }
            uVar1 = local_220.mUID;
            pIVar13 = this.JJOEMLCGIMD;
            auStack_758 = local_220;
            auStack_910 = auStack_758;
            auStack_5a0_spell = auStack_910;
            pIVar13[uVar1] = auStack_5a0_spell;
        } while (true);
    }

    public void DestroyShield()
    {
        UI_Battle this_00;
        BattlePawn AJJEPFPPHON;

        this.FDAKPCLMKNE = 0;
        this_00 = UI_Battle.Instance;
        AJJEPFPPHON = this.GetBattlePawnReference();
        this_00.SetShield(AJJEPFPPHON, this.FDAKPCLMKNE, true);
        return;
    }

    public int GetBaseValue(AppliedSpellStr JKAPBKMDFHI, GameDefine.ESPELL_BASE_VALUE_TYPE IFCMDENMMML, int MGAIOOEAMNK, bool OHPKIKCKIGA)
    {
        Vector2 IMPDMNPAFLN;
        bool bVar1;
        int AGPPIFAPBJM;
        int iVar2;
        EPARTY_TYPE GVar3;
        GameDefine.EFRIEND_FOE_TYPE GVar4;
        GameDefine.EFRIEND_FOE_TYPE GVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        BattlePartyManager pBVar10;
        BattlePawn this_00;
        BattleParty pBVar11;
        BattleParty this_01;
        BattlePawnStatus pBVar12;
        GameDefine.ESPELL_CATEGORY_TYPE_01 KGKJADFKFNI;
        ESPELL_TYPE CHIBKDCMKAF;
        float f;
        Vector3 VVar17;
        Vector3 b;
        AppliedSpellStr GStack_248;

        pBVar10 = BattlePartyManager.Instance;
        this_00 = pBVar10.GetPawnByUID(JKAPBKMDFHI.mSourcePawnUID, OHPKIKCKIGA);
        pBVar10 = BattlePartyManager.Instance;
        AGPPIFAPBJM = this_00.GetPartyUID();
        pBVar11 = pBVar10.GetPartyByUID(AGPPIFAPBJM);
        pBVar10 = BattlePartyManager.Instance;
        iVar2 = this.GetPartyUID();
        this_01 = pBVar10.GetPartyByUID(iVar2);
        GVar3 = pBVar11.GetPartyType();
        GVar4 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, GVar3);
        GVar3 = this_01.GetPartyType();
        GVar5 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, GVar3);
        iVar7 = 1;
        switch (IFCMDENMMML)
        {
            case GameDefine.ESPELL_BASE_VALUE_TYPE.ONE:
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.SOURCE_CURRENT_ATTACK_VALUE:
                pBVar12 = this_00.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetAttackValue_Current();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.SOURCE_CURRENT_DEFENSE_VALUE:
                pBVar12 = this_00.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetDefenseValue_Current();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_BUFF_NOT_100_SPELL_COUNT:
                KGKJADFKFNI = GameDefine.ESPELL_CATEGORY_TYPE_01.BUFF;
                iVar2 = this.GetAppliedSpellCountByCategory1(KGKJADFKFNI, true);
                return iVar2;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_DEBUFF_NOT_100_SPELL_COUNT:
                KGKJADFKFNI = GameDefine.ESPELL_CATEGORY_TYPE_01.DEBUFF;
                iVar2 = this.GetAppliedSpellCountByCategory1(KGKJADFKFNI, true);
                return iVar2;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.ACTUAL_SKILL_TARGET:
                iVar7 = MGAIOOEAMNK;
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.SOURCE_CURRENT_HP:
                pBVar12 = this_00.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetHPValue_Current();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.SOURCE_ORIGIN_HP:
                pBVar12 = this_00.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetHPValue_Origin();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_HP:
                this_00 = this;
                pBVar12 = this_00.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetHPValue_Current();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_ORIGIN_HP:
                this_00 = this;
                pBVar12 = this_00.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetHPValue_Origin();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.SOURCE_SPEND_HP_RATE:
                pBVar12 = this_00.GetStatus();
                iVar8 = pBVar12.GetHPValue_Origin();
                pBVar12 = this_00.GetStatus();
                iVar9 = pBVar12.GetHPValue_Current();
                pBVar12 = this_00.GetStatus();
                iVar2 = pBVar12.GetHPValue_Origin();
                iVar6 = (iVar8) - (iVar9);
                iVar7 = 0;
                if ((iVar2) != (0))
                {
                    iVar7 = ((iVar6) * (100)) / (iVar2);
                }
                iVar2 = 1;
                iVar2 = Mathf.Max(iVar7, iVar2);
                return iVar2;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.SOURCE_CURRENT_HP_RATE:
                pBVar12 = this_00.GetStatus();
                iVar6 = pBVar12.GetHPValue_Current();
                pBVar12 = this_00.GetStatus();
                iVar2 = pBVar12.GetHPValue_Origin();
                iVar7 = 0;
                if ((iVar2) != (0))
                {
                    iVar7 = ((iVar6) * (100)) / (iVar2);
                }
                iVar2 = 1;
                iVar2 = Mathf.Max(iVar7, iVar2);
                return iVar2;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_ORIGIN_ATTACK_VALUE:
                pBVar12 = this.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetAttackValue_Origin();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_ORIGIN_DEFENSE_VALUE:
                pBVar12 = this.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetDefenseValue_Origin();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_ORIGIN_CRITICAL_RATE:
                pBVar12 = this.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetCriticalRate_Origin();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_ORIGIN_SPELL_RESISTANCE_RATE:
                pBVar12 = this.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetSpellResistanceRate_Origin();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_ORIGIN_COOP_ATTACK:
                pBVar12 = this.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetCoopAttackValue_Origin();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_ORIGIN_CRITICAL_DAMAGE_RATE:
                pBVar12 = this.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetCriticalDamageRate_Origin();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_ORIGIN_SPELL_HIT_RATE:
                pBVar12 = this.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetSpellHitRate_Origin();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_ATTACK_VALUE:
                this_00 = this;
                pBVar12 = this_00.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetAttackValue_Current();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_DEFENSE_VALUE:
                this_00 = this;
                pBVar12 = this_00.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetDefenseValue_Current();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_CRITICAL_RATE:
                pBVar12 = this.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetCriticalRate_Current();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_SPELL_RESISTANCE_RATE:
                pBVar12 = this.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetSpellResistanceRate_Current();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_COOP_ATTACK:
                this_00 = this;
                pBVar12 = this_00.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetCoopAttackValue_Current();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_CRITICAL_DAMAGE_RATE:
                pBVar12 = this.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetCriticalDamageRate_Current();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_SPELL_HIT_RATE:
                pBVar12 = this.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetSpellHitRate_Current();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.DIE_TARGET_COUNT:
                if ((this_00) != (null))
                {
                    iVar2 = this_00.GetKillTargetCount();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.SOURCE_CURRENT_ACTION_POINT:
                if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                {
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar11 = pBVar10.GetEnemyParty();
                    if ((pBVar11) != (null))
                    {
                        iVar2 = pBVar11.GetActionPoint();
                        return iVar2;
                    }
                }
                if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                {
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar11 = pBVar10.GetUserParty();
                    if ((pBVar11) != (null))
                    {
                        iVar2 = pBVar11.GetActionPoint();
                        return iVar2;
                    }
                }
                iVar7 = 0;
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.SOURCE_MAX_ACTION_POINT:
                if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                {
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar11 = pBVar10.GetEnemyParty();
                    if ((pBVar11) != (null))
                    {
                        iVar2 = pBVar11.GetActionPointDefault();
                        return iVar2;
                    }
                }
                if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                {
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar11 = pBVar10.GetUserParty();
                    if ((pBVar11) != (null))
                    {
                        iVar2 = pBVar11.GetActionPointDefault();
                        return iVar2;
                    }
                }
                iVar7 = 0;
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_ACTION_POINT:
                GVar4 = GVar5;
                if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                {
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar11 = pBVar10.GetEnemyParty();
                    if ((pBVar11) != (null))
                    {
                        iVar2 = pBVar11.GetActionPoint();
                        return iVar2;
                    }
                }
                if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                {
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar11 = pBVar10.GetUserParty();
                    if ((pBVar11) != (null))
                    {
                        iVar2 = pBVar11.GetActionPoint();
                        return iVar2;
                    }
                }
                iVar7 = 0;
                break;
            default:
                iVar7 = 0;
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_MAX_ACTION_POINT:
                GVar4 = GVar5;
                if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                {
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar11 = pBVar10.GetEnemyParty();
                    if ((pBVar11) != (null))
                    {
                        iVar2 = pBVar11.GetActionPointDefault();
                        return iVar2;
                    }
                }
                if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                {
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar11 = pBVar10.GetUserParty();
                    if ((pBVar11) != (null))
                    {
                        iVar2 = pBVar11.GetActionPointDefault();
                        return iVar2;
                    }
                }
                iVar7 = 0;
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_CRITICAL_DEFENSE_RATE:
                pBVar12 = this.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetCriticalDefenseRate_Current();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_CRITICAL_DAMAGE_DECREASE_RATE:
                pBVar12 = this.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetCriticalDamageDecreaseRate_Current();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.SOURCE_CURRENT_COOP_ATTACK_VALUE:
                pBVar12 = this_00.GetStatus();
                if ((pBVar12) != (null))
                {
                    iVar2 = pBVar12.GetCoopAttackValue_Current();
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_HP_RATE:
                pBVar12 = this.GetStatus();
                iVar2 = pBVar12.GetHPValue_Current();
                pBVar12 = this.GetStatus();
                iVar8 = pBVar12.GetHPValue_Origin();
                iVar7 = 0;
                if ((iVar8) != (0))
                {
                    iVar7 = (iVar2) / (iVar8);
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.CURRENT_DIED_USER_PARTY_CHARACTER_COUNT:
                GVar3 = this.GetPartyType();
                if ((GVar3 == (GameDefine.EPARTY_TYPE.USER)) || (GVar3 == (GameDefine.EPARTY_TYPE.USER_FRIEND)))
                {
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar11 = pBVar10.GetUserParty();
                    if ((pBVar11) != (null))
                    {
                        iVar2 = pBVar11.GetDeadMemberCount(true);
                        return iVar2;
                    }
                    break;
                }
                pBVar10 = BattlePartyManager.Instance;
                pBVar11 = pBVar10.GetEnemyParty();
                if ((pBVar11) != (null))
                {
                    iVar2 = pBVar11.GetDeadMemberCount(true);
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.CURRENT_DIED_USER_FRIDND_PARTY_CHARACTER_COUNT:
                GVar3 = this.GetPartyType();
                if ((GVar3 == (GameDefine.EPARTY_TYPE.USER)) || (GVar3 == (GameDefine.EPARTY_TYPE.USER_FRIEND)))
                {
                    pBVar10 = BattlePartyManager.Instance;
                    iVar2 = pBVar10.GetUserFriendPartyCount();
                    if ((0) < (iVar2))
                    {
                        iVar6 = 0;
                        iVar7 = 0;
                        do
                        {
                            pBVar10 = BattlePartyManager.Instance;
                            pBVar11 = pBVar10.GetUserFriendPartyByIndex(iVar7);
                            iVar8 = pBVar11.GetDeadMemberCount(true);
                            iVar7 = (iVar7) + (1);
                            iVar6 = (iVar8) + (iVar6);
                        } while ((iVar2) != (iVar7));
                        return iVar6;
                    }
                }
                else
                {
                    pBVar10 = BattlePartyManager.Instance;
                    iVar2 = pBVar10.GetEnemyFriendPartyCount();
                    if ((0) < (iVar2))
                    {
                        iVar6 = 0;
                        iVar7 = 0;
                        do
                        {
                            pBVar10 = BattlePartyManager.Instance;
                            pBVar11 = pBVar10.GetEnemyFriendPartyByIndex(iVar7);
                            iVar8 = pBVar11.GetDeadMemberCount(true);
                            iVar7 = (iVar7) + (1);
                            iVar6 = (iVar8) + (iVar6);
                        } while ((iVar2) != (iVar7));
                        return iVar6;
                    }
                }
                iVar7 = 0;
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.CURRENT_DIED_USER_PARTY_CHARACTER_COUNT_ALL:
                GVar3 = this.GetPartyType();
                if ((GVar3 == (GameDefine.EPARTY_TYPE.USER)) || (GVar3 == (GameDefine.EPARTY_TYPE.USER_FRIEND)))
                {
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar11 = pBVar10.GetUserParty();
                    iVar7 = pBVar11.GetDeadMemberCount(true);
                    pBVar10 = BattlePartyManager.Instance;
                    iVar2 = pBVar10.GetUserFriendPartyCount();
                    if ((0) < (iVar2))
                    {
                        iVar6 = 0;
                        do
                        {
                            pBVar10 = BattlePartyManager.Instance;
                            pBVar11 = pBVar10.GetUserFriendPartyByIndex(iVar6);
                            iVar8 = pBVar11.GetDeadMemberCount(true);
                            iVar6 = (iVar6) + (1);
                            iVar7 = (iVar8) + (iVar7);
                        } while ((iVar2) != (iVar6));
                    }
                }
                else
                {
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar11 = pBVar10.GetEnemyParty();
                    iVar7 = pBVar11.GetDeadMemberCount(true);
                    pBVar10 = BattlePartyManager.Instance;
                    iVar2 = pBVar10.GetEnemyFriendPartyCount();
                    if ((0) < (iVar2))
                    {
                        iVar6 = 0;
                        do
                        {
                            pBVar10 = BattlePartyManager.Instance;
                            pBVar11 = pBVar10.GetEnemyFriendPartyByIndex(iVar6);
                            iVar8 = pBVar11.GetDeadMemberCount(true);
                            iVar6 = (iVar6) + (1);
                            iVar7 = (iVar8) + (iVar7);
                        } while ((iVar2) != (iVar6));
                    }
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.CURRENT_DIED_ENEMY_PARTY_CHARACTER_COUNT:
                GVar3 = this.GetPartyType();
                if ((GVar3 == (GameDefine.EPARTY_TYPE.ENEMY)) || (GVar3 == (GameDefine.EPARTY_TYPE.ENEMY_FRIEND)))
                {
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar11 = pBVar10.GetUserParty();
                    if ((pBVar11) != (null))
                    {
                        iVar2 = pBVar11.GetDeadMemberCount(true);
                        return iVar2;
                    }
                    break;
                }
                pBVar10 = BattlePartyManager.Instance;
                pBVar11 = pBVar10.GetEnemyParty();
                if ((pBVar11) != (null))
                {
                    iVar2 = pBVar11.GetDeadMemberCount(true);
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.CURRENT_DIED_ENEMY_FRIDND_PARTY_CHARACTER_COUNT:
                GVar3 = this.GetPartyType();
                if ((GVar3 == (GameDefine.EPARTY_TYPE.ENEMY)) || (GVar3 == (GameDefine.EPARTY_TYPE.ENEMY_FRIEND)))
                {
                    pBVar10 = BattlePartyManager.Instance;
                    iVar2 = pBVar10.GetUserFriendPartyCount();
                    if ((0) < (iVar2))
                    {
                        iVar6 = 0;
                        iVar7 = 0;
                        do
                        {
                            pBVar10 = BattlePartyManager.Instance;
                            pBVar11 = pBVar10.GetUserFriendPartyByIndex(iVar7);
                            iVar8 = pBVar11.GetDeadMemberCount(true);
                            iVar7 = (iVar7) + (1);
                            iVar6 = (iVar8) + (iVar6);
                        } while ((iVar2) != (iVar7));
                        return iVar6;
                    }
                }
                else
                {
                    pBVar10 = BattlePartyManager.Instance;
                    iVar2 = pBVar10.GetEnemyFriendPartyCount();
                    if ((0) < (iVar2))
                    {
                        iVar6 = 0;
                        iVar7 = 0;
                        do
                        {
                            pBVar10 = BattlePartyManager.Instance;
                            pBVar11 = pBVar10.GetEnemyFriendPartyByIndex(iVar7);
                            iVar8 = pBVar11.GetDeadMemberCount(true);
                            iVar7 = (iVar7) + (1);
                            iVar6 = (iVar8) + (iVar6);
                        } while ((iVar2) != (iVar7));
                        return iVar6;
                    }
                }
                iVar7 = 0;
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.CURRENT_DIED_ENEMY_PARTY_CHARACTER_COUNT_ALL:
                GVar3 = this.GetPartyType();
                if ((GVar3 == (GameDefine.EPARTY_TYPE.ENEMY)) || (GVar3 == (GameDefine.EPARTY_TYPE.ENEMY_FRIEND)))
                {
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar11 = pBVar10.GetUserParty();
                    iVar7 = pBVar11.GetDeadMemberCount(true);
                    pBVar10 = BattlePartyManager.Instance;
                    iVar2 = pBVar10.GetUserFriendPartyCount();
                    if ((0) < (iVar2))
                    {
                        iVar6 = 0;
                        do
                        {
                            pBVar10 = BattlePartyManager.Instance;
                            pBVar11 = pBVar10.GetUserFriendPartyByIndex(iVar6);
                            iVar8 = pBVar11.GetDeadMemberCount(true);
                            iVar6 = (iVar6) + (1);
                            iVar7 = (iVar8) + (iVar7);
                        } while ((iVar2) != (iVar6));
                    }
                }
                else
                {
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar11 = pBVar10.GetEnemyParty();
                    iVar7 = pBVar11.GetDeadMemberCount(true);
                    pBVar10 = BattlePartyManager.Instance;
                    iVar2 = pBVar10.GetEnemyFriendPartyCount();
                    if ((0) < (iVar2))
                    {
                        iVar6 = 0;
                        do
                        {
                            pBVar10 = BattlePartyManager.Instance;
                            pBVar11 = pBVar10.GetEnemyFriendPartyByIndex(iVar6);
                            iVar8 = pBVar11.GetDeadMemberCount(true);
                            iVar6 = (iVar6) + (1);
                            iVar7 = (iVar8) + (iVar7);
                        } while ((iVar2) != (iVar6));
                    }
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.MY_PARTY_MEMBER_COUNT:
                pBVar11 = this.NJOPLFPJECE;
                if ((pBVar11) != (null))
                {
                    iVar2 = pBVar11.GetMemberCount(false, false);
                    return iVar2;
                }
                pBVar11 = null;
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.ENEMY_PARTY_MEMBER_COUNT:
                GVar3 = this.NJOPLFPJECE.GetPartyType();
                GVar4 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, GVar3);
                if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                {
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar11 = pBVar10.GetEnemyParty();
                }
                else
                {
                    GVar3 = this.NJOPLFPJECE.GetPartyType();
                    GVar4 = BattleUtility.IsFriendOrFoe(GameDefine.EPARTY_TYPE.USER, GVar3);
                    if (GVar4 != (GameDefine.EFRIEND_FOE_TYPE.FOE))
                    {
                        iVar7 = 0;
                        break;
                    }
                    pBVar10 = BattlePartyManager.Instance;
                    pBVar11 = pBVar10.GetUserParty();
                }
                if ((pBVar11) != (null))
                {
                    iVar2 = pBVar11.GetMemberCount(false, false);
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.DISTANCE_SOURCE_TARGET:
                if ((this_00) != (null))
                {
                    IMPDMNPAFLN = this_00.LGJNABFPJOO;
                    VVar17 = BattleUtility.ConvertTileToWorldPos(IMPDMNPAFLN);
                    b = BattleUtility.ConvertTileToWorldPos(this.LGJNABFPJOO);
                    VVar17 -= b;
                    f = Vector3.Magnitude(VVar17);
                    iVar2 = Mathf.FloorToInt(f);
                    return iVar2;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_SHIELD_VALUE:
                iVar7 = this.FDAKPCLMKNE;
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TOTAL_DAMAGE_OF_ONE_SKILL_ATTACKER:
                iVar7 = this.NNAHCJADDMG.mTotalDamageInOneSkill;
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.SOURCE_BUFF_NOT_100_SPELL_COUNT:
                KGKJADFKFNI = GameDefine.ESPELL_CATEGORY_TYPE_01.BUFF;
                iVar2 = this_00.GetAppliedSpellCountByCategory1(KGKJADFKFNI, true);
                return iVar2;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.SOURCE_DEBUFF_NOT_100_SPELL_COUNT:
                KGKJADFKFNI = GameDefine.ESPELL_CATEGORY_TYPE_01.DEBUFF;
                iVar2 = this_00.GetAppliedSpellCountByCategory1(KGKJADFKFNI, true);
                return iVar2;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TOTAL_SOURCE_COUNT_INCLUDE_COOP:
                iVar2 = pBVar11.GetCoopJoinPawnCount();
                iVar7 = (iVar2) + (1);
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_DAMAGE_OF_ONE_HIT:
                iVar7 = this.MNAMJEADIGA.mDamageValue;
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.SOURCE_SHIELD_VALUE:
                iVar7 = this_00.FDAKPCLMKNE;
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TOTAL_DAMAGE_OF_ONE_SKILL_TARGET:
                iVar7 = this_00.NNAHCJADDMG.mTotalDamageInOneSkill;
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_HAVE_STAMP_DEBUFF:
                CHIBKDCMKAF = GameDefine.ESPELL_TYPE.STAMP_DEBUFF;
                iVar2 = this.GetAppliedSpellCountBySpellType(CHIBKDCMKAF, true);
                return iVar2;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.TARGET_HAVE_KEEP_DAMAGE_NOT_100:
                CHIBKDCMKAF = GameDefine.ESPELL_TYPE.KEEP_DAMAGE;
                iVar2 = this.GetAppliedSpellCountBySpellType(CHIBKDCMKAF, true);
                return iVar2;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.SOURCE_REDUCE_HP:
                pBVar12 = this_00.GetStatus();
                iVar2 = pBVar12.GetHPValue_Origin();
                pBVar12 = this_00.GetStatus();
                iVar8 = pBVar12.GetHPValue_Current();
                iVar7 = (iVar2) - (iVar8);
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.SOURCE_OVERLAP_STAMP_COUNT:
                bVar1 = this_00.IsAppliedSpell(GameDefine.ESPELL_TYPE.OVERLAP_STAMP, false);
                iVar7 = 0;
                if (bVar1)
                {
                    GStack_248 = this_00.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.OVERLAP_STAMP);
                    iVar7 = GStack_248.mSpellInfo.mChangeValue01;
                }
                break;
            case GameDefine.ESPELL_BASE_VALUE_TYPE.SOURCE_SPEND_HP_RATE2:
                pBVar12 = this_00.GetStatus();
                iVar2 = pBVar12.GetHPValue_Origin();
                pBVar12 = this_00.GetStatus();
                iVar8 = pBVar12.GetHPValue_Current();
                pBVar12 = this_00.GetStatus();
                iVar9 = pBVar12.GetHPValue_Origin();
                iVar7 = 0;
                if ((iVar9) != (0))
                {
                    iVar7 = (((iVar2) - (iVar8)) * (100)) / (iVar9);
                }
                iVar2 = 0;
                iVar2 = Mathf.Max(iVar7, iVar2);
                return iVar2;
        }
        return iVar7;
    }

    public void GotoState_ChangePosition(Vector2 ADHOAFACOOF, AppliedSpellStr GMADCNIBMPC, bool EBDENIPCMJE)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        bool bVar5;
        bool bVar6;
        ESPELL_TYPE iVar7;
        ESPELL_CATEGORY_TYPE_02 iVar8;
        int iVar9;
        Dictionary<int, int> this_00;
        IEnumerator routine;
        Vector3 VVar10;
        DamageStr local_138 = new();
        DamageStr local_f0 = new();

        bVar5 = GMADCNIBMPC.mIsPassiveSkill;
        iVar1 = GMADCNIBMPC.mSourcePawnUID;
        iVar2 = GMADCNIBMPC.mActiveSkillPawnUID;
        iVar3 = GMADCNIBMPC.mActiveSkillIndex;
        iVar4 = GMADCNIBMPC.mActiveSkillHitIndex;
        bVar6 = GMADCNIBMPC.mIsFinalHit;
        iVar7 = GMADCNIBMPC.mSpellInfo.mTypeEnum;
        iVar8 = GMADCNIBMPC.mSpellInfo.mCategoryTypeEnum02;
        this_00 = new();
        this.OHGNJPIAOCK = ADHOAFACOOF;
        VVar10 = BattleUtility.ConvertTileToWorldPos(ADHOAFACOOF);
        this.FLMOMBNOFBN = VVar10;
        iVar9 = this.GetUID();
        if ((iVar1) == (iVar9))
        {
            this.NNAHCJADDMG.mIsForceMove = true;
        }
        else
        {
            this.HGFMODNPJIB.mIsForceMove = true;
        }
        if (EBDENIPCMJE)
        {
            local_f0.mIsDestroyShield = false;
            local_f0.mIsCritical = false;
            local_f0.mSpellTableID = 0;
            local_f0.mDamageValue = 0;
            local_f0.mBossShieldDamageValue = 0;
            local_f0.mIsReflectDamage = false;
            local_f0.mIsShareDamage = false;
            local_f0.mTile = new(0, 0);
            local_f0.mSkillTypeEnum = 0;
            local_f0.mIsCoopAttack = false;
            local_f0.mIsRealCoopAttack = false;
            local_f0.mIgnoreDamageEffect = false;
            local_f0.mSourcePawnUID = iVar1;
            local_f0.mIsFinalHit = bVar6;
            local_f0.mHitIndex = iVar4;
            local_f0.mSkillPawnUID = iVar2;
            local_f0.mSkillIndex = iVar3;
            local_f0.mSpellTypeEnum = iVar7;
            local_f0.mSpellCategoryType02Enum = iVar8;
            local_f0.mIsPassiveSkill = bVar5;
            local_f0.mShowSpellTextDictionary = this_00;
            routine = this.ChangePositionDirection(local_f0);
        }
        else
        {
            local_138.mIsCritical = false;
            local_138.mSpellTableID = 0;
            local_138.mDamageValue = 0;
            local_138.mBossShieldDamageValue = 0;
            local_138.mIsDestroyShield = false;
            local_138.mIsReflectDamage = false;
            local_138.mIsShareDamage = false;
            local_138.mTile = new(0, 0);
            local_138.mSkillTypeEnum = 0;
            local_138.mIsCoopAttack = false;
            local_138.mIsRealCoopAttack = false;
            local_138.mIgnoreDamageEffect = false;
            local_138.mSourcePawnUID = iVar1;
            local_138.mIsFinalHit = bVar6;
            local_138.mHitIndex = iVar4;
            local_138.mSkillPawnUID = iVar2;
            local_138.mSkillIndex = iVar3;
            local_138.mSpellTypeEnum = iVar7;
            local_138.mSpellCategoryType02Enum = iVar8;
            local_138.mIsPassiveSkill = bVar5;
            local_138.mShowSpellTextDictionary = this_00;
            routine = this.ChangePosition(local_138);
        }
        this.StartCoroutine(routine);
        return;
    }

    public void InnerApplySpell_SetValue(AppliedSpellStr JKAPBKMDFHI, GameDefine.ESPELL_BASE_VALUE_TYPE DODFIJNAKEF, int LEAMPJFHAOA, bool PLJHNAPAMOI)
    {
        ESPELL_BASE_VALUE_TYPE uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        BattlePawnStatus pBVar5;
        BattlePartyManager this_00;
        ObscuredInt OVar7;

        uVar1 = DODFIJNAKEF;
        if ((uVar1) < ESPELL_BASE_VALUE_TYPE.SOURCE_SPEND_HP_RATE)
        {
            if ((uVar1) == ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_HP)
            {
                pBVar5 = this.GetStatus();
                iVar2 = pBVar5.GetHPValue_Current();
                pBVar5 = this.GetStatus();
                pBVar5.SetHPValue_Current(LEAMPJFHAOA);
                pBVar5 = this.GetStatus();
                iVar3 = pBVar5.GetHPValue_Current();
                iVar4 = (iVar3) - (iVar2);
                if (PLJHNAPAMOI)
                {
                    OVar7 = JKAPBKMDFHI.mStat_Delta.mHPValue_Current;
                    iVar2 = OVar7;
                    iVar4 = (iVar2) + (iVar4);
                }
                OVar7 = iVar4;
                JKAPBKMDFHI.mStat_Delta.mHPValue_Current = OVar7;
            }
            else if (uVar1 == ESPELL_BASE_VALUE_TYPE.TARGET_ORIGIN_HP)
            {
                pBVar5 = this.GetStatus();
                iVar2 = pBVar5.GetHPValue_Origin();
                pBVar5 = this.GetStatus();
                pBVar5.SetHPValue_Origin(LEAMPJFHAOA);
                pBVar5 = this.GetStatus();
                iVar3 = pBVar5.GetHPValue_Origin();
                iVar4 = (iVar3) - (iVar2);
                if (PLJHNAPAMOI)
                {
                    OVar7 = JKAPBKMDFHI.mStat_Delta.mHPValue_Origin;
                    iVar2 = OVar7;
                    iVar4 = (iVar2) + (iVar4);
                }
                OVar7 = iVar4;
                JKAPBKMDFHI.mStat_Delta.mHPValue_Origin = OVar7;
            }
        }
        else
        {
            switch (uVar1)
            {
                case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_ATTACK_VALUE:
                    pBVar5 = this.GetStatus();
                    iVar2 = pBVar5.GetAttackValue_Current();
                    pBVar5 = this.GetStatus();
                    pBVar5.SetAttackValue_Current(LEAMPJFHAOA);
                    pBVar5 = this.GetStatus();
                    iVar3 = pBVar5.GetAttackValue_Current();
                    iVar4 = (iVar3) - (iVar2);
                    if (PLJHNAPAMOI)
                    {
                        OVar7 = JKAPBKMDFHI.mStat_Delta.mAttackValue;
                        iVar2 = OVar7;
                        iVar4 = (iVar2) + (iVar4);
                    }
                    OVar7 = iVar4;
                    JKAPBKMDFHI.mStat_Delta.mAttackValue = OVar7;
                    break;
                case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_DEFENSE_VALUE:
                    pBVar5 = this.GetStatus();
                    iVar2 = pBVar5.GetDefenseValue_Current();
                    pBVar5 = this.GetStatus();
                    pBVar5.SetDefenseValue_Current(LEAMPJFHAOA);
                    pBVar5 = this.GetStatus();
                    iVar3 = pBVar5.GetDefenseValue_Current();
                    iVar4 = (iVar3) - (iVar2);
                    if (PLJHNAPAMOI)
                    {
                        OVar7 = JKAPBKMDFHI.mStat_Delta.mDefenseValue;
                        iVar2 = OVar7;
                        OVar7 = (iVar2) + (iVar4);
                        JKAPBKMDFHI.mStat_Delta.mDefenseValue = OVar7;
                        if ((0) < (iVar4))
                        {
                            this.FGOKDDEMIJL = (this.FGOKDDEMIJL) + (iVar4);
                        }
                    }
                    else
                    {
                        OVar7 = iVar4;
                        JKAPBKMDFHI.mStat_Delta.mDefenseValue = OVar7;
                        if ((0) < (iVar4))
                        {
                            this.FGOKDDEMIJL = iVar4;
                        }
                    }
                    break;
                case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_CRITICAL_RATE:
                    pBVar5 = this.GetStatus();
                    iVar2 = pBVar5.GetCriticalRate_Current();
                    pBVar5 = this.GetStatus();
                    pBVar5.SetCriticalRate_Current(LEAMPJFHAOA);
                    pBVar5 = this.GetStatus();
                    iVar3 = pBVar5.GetCriticalRate_Current();
                    iVar4 = (iVar3) - (iVar2);
                    if (PLJHNAPAMOI)
                    {
                        OVar7 = JKAPBKMDFHI.mStat_Delta.mCriticalRate;
                        iVar2 = OVar7;
                        iVar4 = (iVar2) + (iVar4);
                    }
                    OVar7 = iVar4;
                    JKAPBKMDFHI.mStat_Delta.mCriticalRate = OVar7;
                    break;
                case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_SPELL_RESISTANCE_RATE:
                    pBVar5 = this.GetStatus();
                    iVar2 = pBVar5.GetSpellResistanceRate_Current();
                    pBVar5 = this.GetStatus();
                    pBVar5.SetSpellResistanceRate_Current(LEAMPJFHAOA);
                    pBVar5 = this.GetStatus();
                    iVar3 = pBVar5.GetSpellResistanceRate_Current();
                    iVar4 = (iVar3) - (iVar2);
                    if (PLJHNAPAMOI)
                    {
                        OVar7 = JKAPBKMDFHI.mStat_Delta.mSpellResistanceRate;
                        iVar2 = OVar7;
                        iVar4 = (iVar2) + (iVar4);
                    }
                    OVar7 = iVar4;
                    JKAPBKMDFHI.mStat_Delta.mSpellResistanceRate = OVar7;
                    break;
                case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_COOP_ATTACK:
                    pBVar5 = this.GetStatus();
                    iVar2 = pBVar5.GetCoopAttackValue_Current();
                    pBVar5 = this.GetStatus();
                    pBVar5.SetCoopAttackValue_Current(LEAMPJFHAOA);
                    pBVar5 = this.GetStatus();
                    iVar3 = pBVar5.GetCoopAttackValue_Current();
                    iVar4 = (iVar3) - (iVar2);
                    if (PLJHNAPAMOI)
                    {
                        OVar7 = JKAPBKMDFHI.mStat_Delta.mCoopAttackValue;
                        iVar2 = OVar7;
                        iVar4 = (iVar2) + (iVar4);
                    }
                    OVar7 = iVar4;
                    JKAPBKMDFHI.mStat_Delta.mCoopAttackValue = OVar7;
                    break;
                case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_CRITICAL_DAMAGE_RATE:
                    pBVar5 = this.GetStatus();
                    iVar2 = pBVar5.GetCriticalDamageRate_Current();
                    pBVar5 = this.GetStatus();
                    pBVar5.SetCriticalDamageRate_Current(LEAMPJFHAOA);
                    pBVar5 = this.GetStatus();
                    iVar3 = pBVar5.GetCriticalDamageRate_Current();
                    iVar4 = (iVar3) - (iVar2);
                    if (PLJHNAPAMOI)
                    {
                        OVar7 = JKAPBKMDFHI.mStat_Delta.mCriticalDamageRate;
                        iVar2 = OVar7;
                        iVar4 = (iVar2) + (iVar4);
                    }
                    OVar7 = iVar4;
                    JKAPBKMDFHI.mStat_Delta.mCriticalDamageRate = OVar7;
                    break;
                case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_SPELL_HIT_RATE:
                    pBVar5 = this.GetStatus();
                    iVar2 = pBVar5.GetSpellHitRate_Current();
                    pBVar5 = this.GetStatus();
                    pBVar5.SetSpellHitRate_Current(LEAMPJFHAOA);
                    pBVar5 = this.GetStatus();
                    iVar3 = pBVar5.GetSpellHitRate_Current();
                    iVar4 = (iVar3) - (iVar2);
                    if (PLJHNAPAMOI)
                    {
                        OVar7 = JKAPBKMDFHI.mStat_Delta.mSpellHitRate;
                        iVar2 = OVar7;
                        iVar4 = (iVar2) + (iVar4);
                    }
                    OVar7 = iVar4;
                    JKAPBKMDFHI.mStat_Delta.mSpellHitRate = OVar7;
                    break;
                case ESPELL_BASE_VALUE_TYPE.DIE_TARGET_COUNT:
                case ESPELL_BASE_VALUE_TYPE.SOURCE_CURRENT_ACTION_POINT:
                case ESPELL_BASE_VALUE_TYPE.SOURCE_MAX_ACTION_POINT:
                case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_ACTION_POINT:
                case ESPELL_BASE_VALUE_TYPE.TARGET_MAX_ACTION_POINT:
                    break;
                case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_CRITICAL_DEFENSE_RATE:
                    pBVar5 = this.GetStatus();
                    iVar2 = pBVar5.GetCriticalDefenseRate_Current();
                    pBVar5 = this.GetStatus();
                    pBVar5.SetCriticalDefenseRate_Current(LEAMPJFHAOA);
                    pBVar5 = this.GetStatus();
                    iVar3 = pBVar5.GetCriticalDefenseRate_Current();
                    iVar4 = (iVar3) - (iVar2);
                    if (PLJHNAPAMOI)
                    {
                        OVar7 = JKAPBKMDFHI.mStat_Delta.mCriticalDefenseRate;
                        iVar2 = OVar7;
                        OVar7 = (iVar2) + (iVar4);
                        JKAPBKMDFHI.mStat_Delta.mCriticalDefenseRate = OVar7;
                        if ((0) < (iVar4))
                        {
                            this.AIKKLPEMENL = (this.AIKKLPEMENL) + (iVar4);
                        }
                    }
                    else
                    {
                        OVar7 = iVar4;
                        JKAPBKMDFHI.mStat_Delta.mCriticalDefenseRate = OVar7;
                        if ((0) < (iVar4))
                        {
                            this.AIKKLPEMENL = iVar4;
                        }
                    }
                    break;
                case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_CRITICAL_DAMAGE_DECREASE_RATE:
                    pBVar5 = this.GetStatus();
                    iVar2 = pBVar5.GetCriticalDamageDecreaseRate_Current();
                    pBVar5 = this.GetStatus();
                    pBVar5.SetCriticalDamageDecreaseRate_Current(LEAMPJFHAOA);
                    pBVar5 = this.GetStatus();
                    iVar3 = pBVar5.GetCriticalDamageDecreaseRate_Current();
                    iVar4 = (iVar3) - (iVar2);
                    if (PLJHNAPAMOI)
                    {
                        OVar7 = JKAPBKMDFHI.mStat_Delta.mCriticalDamageDecreaseRate;
                        iVar2 = OVar7;
                        OVar7 = (iVar2) + (iVar4);
                        JKAPBKMDFHI.mStat_Delta.mCriticalDamageDecreaseRate = OVar7;
                        if ((0) < (iVar4))
                        {
                            this.KOOPGLEAAPO = (this.KOOPGLEAAPO) + (iVar4);
                        }
                    }
                    else
                    {
                        OVar7 = iVar4;
                        JKAPBKMDFHI.mStat_Delta.mCriticalDamageDecreaseRate = OVar7;
                        if ((0) < (iVar4))
                        {
                            this.KOOPGLEAAPO = iVar4;
                        }
                    }
                    break;
                default:
                    var this_01 = this;
                    if ((uVar1) != ESPELL_BASE_VALUE_TYPE.TARGET_SHIELD_VALUE)
                    {
                        if ((uVar1) != ESPELL_BASE_VALUE_TYPE.SOURCE_SHIELD_VALUE)
                        {
                            return;
                        }
                        this_00 = BattlePartyManager.Instance;
                        this_01 = this_00.GetPawnByUID(JKAPBKMDFHI.mSourcePawnUID, true);
                    }
                    this_01.SetShieldHPValue(LEAMPJFHAOA);
                    return;
            }
        }
        return;
    }

    public void InnerRemoveSpell_EffectAndUI(AppliedSpellStr JKAPBKMDFHI)
    {
        bool bVar1;
        int iVar2;
        GameInfo this_00;
        UI_Battle pUVar3;
        BattlePartyManager this_01;
        BattlePawn pBVar4;
        BattlePawnStatus pBVar5;
        BattlePawnResource this_02;
        BattlePawn LBGLNKLKCMK;
        EffectData pEVar7;
        string ENJMEJBJNEL;
        Vector3 KPJMPKCIFPB;

        this_00 = GameInfo.Instance;
        bVar1 = this_00.IsAutoBattle;
        if (bVar1)
        {
            pUVar3 = UI_Battle.Instance;
            pUVar3.ShowPortraits(true);
        }
        this_01 = BattlePartyManager.Instance;
        pBVar4 = this_01.GetPawnByUID(JKAPBKMDFHI.mSourcePawnUID, true);
        bVar1 = pBVar4 == null;
        if (bVar1)
        {
            return;
        }
        pEVar7 = JKAPBKMDFHI.mKeepEffect;
        bVar1 = pEVar7 != null;
        if (bVar1)
        {
            JKAPBKMDFHI.mKeepEffect.Stop(false);
            JKAPBKMDFHI.mKeepEffect = null;
        }
        pEVar7 = JKAPBKMDFHI.mDamageEffect;
        bVar1 = pEVar7 != null;
        if (bVar1)
        {
            JKAPBKMDFHI.mDamageEffect = null;
        }
        if ((JKAPBKMDFHI.mSpellInfo.mTypeEnum) == ESPELL_TYPE.MUTATION)
        {
            pBVar5 = this.GetStatus();
            iVar2 = pBVar5.GetHPValue_Current();
            if ((iVar2) < (1))
            {
                pUVar3 = UI_Battle.Instance;
                pBVar4 = this.GetBattlePawnReference();
                pUVar3.SetHpBarSpellIcon(pBVar4, true);
                this.InnerRemoveSpell_CustomSpellEffect(JKAPBKMDFHI);
                this.PlaySpellShaderEffect(JKAPBKMDFHI, GameDefine.ESpellTimingForShaderEffect.Remove);
                return;
            }
        }
        pBVar5 = this.GetStatus();
        iVar2 = pBVar5.GetHPValue_Current();
        if ((iVar2) < (1))
        {
            bVar1 = this.KKEMOBHOFIG.Contains(JKAPBKMDFHI.mUID);
            if (bVar1)
            {
                pUVar3 = UI_Battle.Instance;
                pBVar4 = this.GetBattlePawnReference();
                pUVar3.SetHpBarSpellIcon(pBVar4, true);
                this.InnerRemoveSpell_CustomSpellEffect(JKAPBKMDFHI);
                this.PlaySpellShaderEffect(JKAPBKMDFHI, GameDefine.ESpellTimingForShaderEffect.Remove);
                return;
            }
        }
        this_02 = pBVar4.GetResourceInfo();
        pEVar7 = this_02.GetSpellEffect(JKAPBKMDFHI.mSpellInfo.mTableID, BattlePawnResource.ESpellEffectTimingType.Destroy);
        bVar1 = pEVar7 != null;
        if (bVar1)
        {
            ENJMEJBJNEL = String.Empty;
            KPJMPKCIFPB = Vector3.zero;
            pBVar4 = this.GetBattlePawnReference();
            LBGLNKLKCMK = this.GetBattlePawnReference();
            pEVar7.Play_2(null, ENJMEJBJNEL, KPJMPKCIFPB, pBVar4, LBGLNKLKCMK, 1.0f, Vector3.zero, false, null);
        }
        pUVar3 = UI_Battle.Instance;
        pBVar4 = this.GetBattlePawnReference();
        pUVar3.SetHpBarSpellIcon(pBVar4, true);
        this.InnerRemoveSpell_CustomSpellEffect(JKAPBKMDFHI);
        this.PlaySpellShaderEffect(JKAPBKMDFHI, GameDefine.ESpellTimingForShaderEffect.Remove);
        return;
    }

    public void InnerRemoveSpell_RollbackValue(AppliedSpellStr JKAPBKMDFHI)
    {
        ObscuredInt OVar1;
        int iVar2;
        int iVar3;
        BattlePawnStatus pBVar4;

        switch (JKAPBKMDFHI.mSpellInfo.mBaseValue01Enum)
        {
            case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_HP:
                OVar1 = JKAPBKMDFHI.mStat_Delta.mHPValue_Current;
                iVar2 = (OVar1);
                pBVar4 = this.GetStatus();
                iVar3 = pBVar4.GetHPValue_Current();
                pBVar4 = this.GetStatus();
                pBVar4.SetHPValue_Current((iVar3) - (iVar2));
                return;
            case ESPELL_BASE_VALUE_TYPE.TARGET_ORIGIN_HP:
                OVar1 = JKAPBKMDFHI.mStat_Delta.mHPValue_Origin;
                iVar2 = (OVar1);
                pBVar4 = this.GetStatus();
                iVar3 = pBVar4.GetHPValue_Origin();
                pBVar4 = this.GetStatus();
                pBVar4.SetHPValue_Origin((iVar3) - (iVar2));
                return;
            case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_ATTACK_VALUE:
                OVar1 = JKAPBKMDFHI.mStat_Delta.mAttackValue;
                iVar2 = (OVar1);
                pBVar4 = this.GetStatus();
                iVar3 = pBVar4.GetAttackValue_Current();
                pBVar4 = this.GetStatus();
                pBVar4.SetAttackValue_Current((iVar3) - (iVar2));
                return;
            case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_DEFENSE_VALUE:
                OVar1 = JKAPBKMDFHI.mStat_Delta.mDefenseValue;
                iVar2 = (OVar1);
                pBVar4 = this.GetStatus();
                iVar3 = pBVar4.GetDefenseValue_Current();
                pBVar4 = this.GetStatus();
                pBVar4.SetDefenseValue_Current((iVar3) - (iVar2));
                if ((0) < (iVar2))
                {
                    this.FGOKDDEMIJL = (this.FGOKDDEMIJL) - (iVar2);
                }
                break;
            case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_CRITICAL_RATE:
                OVar1 = JKAPBKMDFHI.mStat_Delta.mCriticalRate;
                iVar2 = (OVar1);
                pBVar4 = this.GetStatus();
                iVar3 = pBVar4.GetCriticalRate_Current();
                pBVar4 = this.GetStatus();
                pBVar4.SetCriticalRate_Current((iVar3) - (iVar2));
                return;
            case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_SPELL_RESISTANCE_RATE:
                OVar1 = JKAPBKMDFHI.mStat_Delta.mSpellResistanceRate;
                iVar2 = (OVar1);
                pBVar4 = this.GetStatus();
                iVar3 = pBVar4.GetSpellResistanceRate_Current();
                pBVar4 = this.GetStatus();
                pBVar4.SetSpellResistanceRate_Current((iVar3) - (iVar2));
                return;
            case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_COOP_ATTACK:
                OVar1 = JKAPBKMDFHI.mStat_Delta.mCoopAttackValue;
                iVar2 = (OVar1);
                pBVar4 = this.GetStatus();
                iVar3 = pBVar4.GetCoopAttackValue_Current();
                pBVar4 = this.GetStatus();
                pBVar4.SetCoopAttackValue_Current((iVar3) - (iVar2));
                return;
            case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_CRITICAL_DAMAGE_RATE:
                OVar1 = JKAPBKMDFHI.mStat_Delta.mCriticalDamageRate;
                iVar2 = (OVar1);
                pBVar4 = this.GetStatus();
                iVar3 = pBVar4.GetCriticalDamageRate_Current();
                pBVar4 = this.GetStatus();
                pBVar4.SetCriticalDamageRate_Current((iVar3) - (iVar2));
                return;
            case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_SPELL_HIT_RATE:
                OVar1 = JKAPBKMDFHI.mStat_Delta.mSpellHitRate;
                iVar2 = (OVar1);
                pBVar4 = this.GetStatus();
                iVar3 = pBVar4.GetSpellHitRate_Current();
                pBVar4 = this.GetStatus();
                pBVar4.SetSpellHitRate_Current((iVar3) - (iVar2));
                return;
            case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_CRITICAL_DEFENSE_RATE:
                OVar1 = JKAPBKMDFHI.mStat_Delta.mCriticalDefenseRate;
                iVar2 = (OVar1);
                pBVar4 = this.GetStatus();
                iVar3 = pBVar4.GetCriticalDefenseRate_Current();
                pBVar4 = this.GetStatus();
                pBVar4.SetCriticalDefenseRate_Current((iVar3) - (iVar2));
                return;
            case ESPELL_BASE_VALUE_TYPE.TARGET_CURRENT_CRITICAL_DAMAGE_DECREASE_RATE:
                OVar1 = JKAPBKMDFHI.mStat_Delta.mCriticalDamageDecreaseRate;
                iVar2 = (OVar1);
                pBVar4 = this.GetStatus();
                iVar3 = pBVar4.GetCriticalDamageDecreaseRate_Current();
                pBVar4 = this.GetStatus();
                pBVar4.SetCriticalDamageDecreaseRate_Current((iVar3) - (iVar2));
                if ((0) < (iVar2))
                {
                    this.KOOPGLEAAPO = (this.KOOPGLEAAPO) - (iVar2);
                }
                break;
        }
        return;
    }

    public void ReleaseNotActionState()
    {
        bool bVar1;
        int iVar2;
        BattlePawnStatus this_00;

        this_00 = this.GetStatus();
        iVar2 = this_00.GetHPValue_Current();
        if ((0) < (iVar2))
        {
            bVar1 = this.IsAppliedSpell_NotAction();
            if (!(bVar1))
            {
                if ((this.PKOPBFLHNKH) == (false))
                {
                    this.GotoState_Stand(false);
                }
                else
                {
                    this.GotoState_Adjust();
                }
                this.PlayShader_Base();
                return;
            }
            bVar1 = this.IsAppliedSpellAnimationType(GameDefine.ESPELL_ANIMATION_TYPE.FREEZE_ANIMATION);
            if (bVar1)
            {
                this.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.FREEZE, false, 0, 0.0f);
                bVar1 = this.IsAppliedSpell(GameDefine.ESPELL_TYPE.FREEZE, false);
                if (bVar1)
                {
                    this.PlayShader_Freeze();
                    return;
                }
                bVar1 = this.IsAppliedSpell(GameDefine.ESPELL_TYPE.STONE, false);
                if (bVar1)
                {
                    this.PlayShader_Stone();
                    return;
                }
            }
            else
            {
                bVar1 = this.IsAppliedSpellAnimationType(GameDefine.ESPELL_ANIMATION_TYPE.STUN_ANIMTION);
                if (bVar1)
                {
                    this.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STUN, false, 0, 0.0f);
                    return;
                }
            }
        }
        return;
    }

    public void ResetChangeParty()
    {
        this.NJOPLFPJECE = this.NANFFHOGDFA;
        return;
    }

    public void ResetDimmed()
    {
        bool bVar1;
        int iVar2;
        Material this_00;
        SkinnedMeshRenderer pDVar3;
        int iVar4;
        EffectData x;

        bVar1 = this.IsAppliedSpell(GameDefine.ESPELL_TYPE.CHARACTER_LOCK, false);
        if (!(bVar1))
        {
            iVar4 = 0;
            while (true)
            {
                iVar2 = this.LHFOMFAIACE.Count;
                if ((iVar2) <= (iVar4))
                {
                    break;
                }
                pDVar3 = this.LHFOMFAIACE[iVar4];
                this_00 = pDVar3.material;
                this_00.SetFloat(CommonRscEnumData.mID_DimmedShaderVariableName, 1.0f);
                iVar4 = (iVar4) + (1);
            }
            iVar4 = 0;
            while (true)
            {
                iVar2 = this.HCFKIGPIGOO.Count;
                if ((iVar2) <= (iVar4))
                {
                    break;
                }
                pDVar3 = this.HCFKIGPIGOO[iVar4];
                pDVar3.SetPropertyBlock(null);
                iVar4 = (iVar4) + (1);
            }
            this.SetCharacterShadowShaderValueFromMap();
            x = this.BLEGCNLMCKN;
            bVar1 = x != null;
            if (bVar1)
            {
                this.BLEGCNLMCKN.ResetDimmed();
                return;
            }
        }
        return;
    }

    public void SetCurrentDirectionAndRotation(GameDefine.EDIRECTION PHHIJFEBPCL)
    {
        Vector3 euler;
        Transform this_00;
        Quaternion value;
        Vector3 local_60;

        this.PBNDPBLIHGB = PHHIJFEBPCL;
        this_00 = this.HFPOFOKKJBH;
        local_60 = new(0, (int) PHHIJFEBPCL, 0);
        euler = local_60;
        value = Quaternion.Euler(euler);
        this_00.rotation = value;
        return;
    }

    public void SetEmptyMyStandTile()
    {
        int iVar1;
        int iVar2;
        Stage pSVar3;

        if (((0.0f) <= (this.LGJNABFPJOO.x)) && ((0.0f) <= (this.LGJNABFPJOO.y)))
        {
            pSVar3 = Stage.Instance;
            iVar1 = pSVar3.GetCurrentMapTile(this.LGJNABFPJOO);
            iVar2 = this.GetUID();
            if ((iVar1) == (iVar2))
            {
                pSVar3 = Stage.Instance;
                pSVar3.SetCurrentMapTile(this.LGJNABFPJOO, this.HDGPMPMHMDM, 0);
                return;
            }
        }
        return;
    }

    public void SetEnableCollider(bool HBNJHJGDBHA)
    {
        bool bVar1;
        BoxCollider x;

        x = this.CCLLAOJHONO;
        bVar1 = x != null;
        if (bVar1)
        {
            this.CCLLAOJHONO.enabled = HBNJHJGDBHA;
            return;
        }
        return;
    }

    public void SetStandPosition(Vector3 MBKMAFKBCDJ)
    {
        this.FNDIKFBAFNO = MBKMAFKBCDJ;
        return;
    }

    public void StopShader_Transparent()
    {
        bool bVar1;

        bVar1 = this.IsAppliedSpell_NotAction();
        if (!(bVar1))
        {
            this.PlayShader_Base();
            return;
        }
        bVar1 = this.IsAppliedSpellAnimationType(GameDefine.ESPELL_ANIMATION_TYPE.FREEZE_ANIMATION);
        if (bVar1)
        {
            bVar1 = this.IsAppliedSpell(GameDefine.ESPELL_TYPE.FREEZE, false);
            if (bVar1)
            {
                this.PlayShader_Freeze();
                return;
            }
            bVar1 = this.IsAppliedSpell(GameDefine.ESPELL_TYPE.STONE, false);
            if (bVar1)
            {
                this.PlayShader_Stone();
                return;
            }
        }
        return;
    }

    public void ChangeBrightness()
    {
        this.CancelInvoke("ResetBrightness");
        this.SetRimColorValue_Damage();
        this.Invoke("ResetBrightness", 0.2f);
        return;
    }

    public int GetAppliedSpellCountByCategory1(GameDefine.ESPELL_CATEGORY_TYPE_01 KGKJADFKFNI, bool GDIBEPEMODM)
    {
        int uVar4;
        bool uVar7;
        int iVar11;
        IDictionary<int, AppliedSpellStr> pIVar12;
        AppliedSpellStr auStack_588;

        pIVar12 = this.JJOEMLCGIMD;
        var plVar2 = pIVar12.GetEnumerator();
        iVar11 = 0;
        do
        {
            do
            {
                uVar7 = plVar2.MoveNext();
                if (!uVar7)
                {
                    return iVar11;
                }
                var auStack_3d0 = plVar2.Current;
                var auStack_210 = auStack_3d0;
                auStack_588 = auStack_210.Value;
            } while (auStack_588.mSpellInfo.mCategoryTypeEnum01 != KGKJADFKFNI);
            if (GDIBEPEMODM)
            {
                var auStack_3d0 = plVar2.Current;
                var auStack_210 = auStack_3d0;
                auStack_588 = auStack_210.Value;
                uVar4 = auStack_588.mSpellInfo.mKeepTurn < (100) ? 1 : 0;
            }
            else
            {
                uVar4 = 1;
            }
            iVar11 = (iVar11) + (uVar4);
        } while (true);
    }

    public Vector3 GetDestination()
    {
        return this.FLMOMBNOFBN;
    }

    public float GetRunSpeed()
    {
        return this.CLJGOFKEGAL;
    }

    public int GetSelectTargetUID()
    {
        return this.BKMHMGGJMHI;
    }

    public Vector3 GetStandPosition()
    {
        return this.FNDIKFBAFNO;
    }

    public override void PlayShader_Base()
    {
        bool bVar1;
        GameDefine.ESCREEN_DIRECTION_TYPE GVar2;
        ScreenDirectionManager this_00;

        bVar1 = this.IsAppliedSpell(GameDefine.ESPELL_TYPE.HIDE, false);
        if (!(bVar1))
        {
            base.PlayShader_Base();
            return;
        }
        this_00 = ScreenDirectionManager.Instance;
        GVar2 = this_00.GetCurrentDirectionType();
        if (GVar2 == (GameDefine.ESCREEN_DIRECTION_TYPE.HIDE))
        {
            return;
        }
        this.SetVisibleFX(true, GameDefine.EBATTLE_PAWN_STATE.NONE);
        return;
    }

    public void PlayShader_Die()
    {
        Shader pOVar1;
        bool bVar2;
        int iVar3;
        SkinnedMeshRenderer pDVar4;
        Material pMVar5;
        int iVar6;
        Shader pOVar7;
        PawnShaderInfoStr GStack_80;

        iVar6 = 0;
        while (true)
        {
            iVar3 = this.LHFOMFAIACE.Count;
            if ((iVar3) <= (iVar6))
            {
                break;
            }
            pOVar7 = this.JICEAJHPAKN.mDieShader;
            if ((this.BFNNNHOODEO) != (null))
            {
                GStack_80 = this.BFNNNHOODEO[iVar6];
                pOVar1 = GStack_80.mDieShader;
                bVar2 = pOVar1 != null;
                if (bVar2)
                {
                    GStack_80 = this.BFNNNHOODEO[iVar6];
                    pOVar7 = GStack_80.mDieShader;
                }
            }
            bVar2 = pOVar7 != null;
            if (bVar2)
            {
                pDVar4 = this.LHFOMFAIACE[iVar6];
                pMVar5 = pDVar4.material;
                pMVar5.shader = pOVar7;
            }
            iVar6 = (iVar6) + (1);
        }
        iVar6 = 0;
        do
        {
            iVar3 = this.HCFKIGPIGOO.Count;
            if ((iVar3) <= (iVar6))
            {
                this.SetRimLineColorValue_Die();
                this.SetCharacterShadowShaderValueFromMap();
                this.SetVisibleFX(false, GameDefine.EBATTLE_PAWN_STATE.DIE);
                return;
            }
            pOVar7 = this.GCPJBDHNMLL.mDieShader;
            if ((this.GOKCONGOAIH) != (null))
            {
                GStack_80 = this.GOKCONGOAIH[iVar6];
                pOVar1 = GStack_80.mDieShader;
                bVar2 = pOVar1 != null;
                if (bVar2)
                {
                    GStack_80 = this.GOKCONGOAIH[iVar6];
                    pOVar7 = GStack_80.mDieShader;
                }
            }
            bVar2 = pOVar7 != null;
            if (bVar2)
            {
                pDVar4 = this.HCFKIGPIGOO[iVar6];
                pMVar5 = pDVar4.material;
                pMVar5.shader = pOVar7;
            }
            iVar6 = (iVar6) + (1);
        } while (true);
    }

    public void PlayShader_Freeze()
    {
        Shader pOVar1;
        bool bVar2;
        int iVar3;
        SkinnedMeshRenderer pDVar4;
        Material pMVar5;
        int iVar6;
        Shader pOVar7;
        PawnShaderInfoStr GStack_90;

        iVar6 = 0;
        while (true)
        {
            iVar3 = this.LHFOMFAIACE.Count;
            if ((iVar3) <= (iVar6))
            {
                break;
            }
            pOVar7 = this.JICEAJHPAKN.mFreezeShader;
            if ((this.BFNNNHOODEO) != (null))
            {
                GStack_90 = this.BFNNNHOODEO[iVar6];
                pOVar1 = GStack_90.mFreezeShader;
                bVar2 = pOVar1 != null;
                if (bVar2)
                {
                    GStack_90 = this.BFNNNHOODEO[iVar6];
                    pOVar7 = GStack_90.mFreezeShader;
                }
            }
            bVar2 = pOVar7 != null;
            if (bVar2)
            {
                pDVar4 = this.LHFOMFAIACE[iVar6];
                pMVar5 = pDVar4.material;
                pMVar5.shader = pOVar7;
                pDVar4 = this.LHFOMFAIACE[iVar6];
                pMVar5 = pDVar4.material;
                pMVar5.SetTexture("_StateTex", this.HJPKPMPIGAA.mFreezeStateTexture);
                pDVar4 = this.LHFOMFAIACE[iVar6];
                pMVar5 = pDVar4.material;
                pMVar5.SetTexture("_BumpMap", this.HJPKPMPIGAA.mFreezeBumpMap);
            }
            iVar6 = (iVar6) + (1);
        }
        iVar6 = 0;
        do
        {
            iVar3 = this.HCFKIGPIGOO.Count;
            if ((iVar3) <= (iVar6))
            {
                this.SetCharacterShadowShaderValueFromMap();
                this.SetVisibleFX(false, GameDefine.EBATTLE_PAWN_STATE.FREEZE);
                return;
            }
            pOVar7 = this.GCPJBDHNMLL.mFreezeShader;
            if ((this.GOKCONGOAIH) != (null))
            {
                GStack_90 = this.GOKCONGOAIH[iVar6];
                pOVar1 = GStack_90.mFreezeShader;
                bVar2 = pOVar1 != null;
                if (bVar2)
                {
                    GStack_90 = this.GOKCONGOAIH[iVar6];
                    pOVar7 = GStack_90.mFreezeShader;
                }
            }
            bVar2 = pOVar7 != null;
            if (bVar2)
            {
                pDVar4 = this.HCFKIGPIGOO[iVar6];
                pMVar5 = pDVar4.material;
                pMVar5.shader = pOVar7;
                pDVar4 = this.HCFKIGPIGOO[iVar6];
                pMVar5 = pDVar4.material;
                pMVar5.SetTexture("_StateTex", this.HJPKPMPIGAA.mFreezeStateTexture);
                pDVar4 = this.HCFKIGPIGOO[iVar6];
                pMVar5 = pDVar4.material;
                pMVar5.SetTexture("_BumpMap", this.HJPKPMPIGAA.mFreezeBumpMap);
            }
            iVar6 = (iVar6) + (1);
        } while (true);
    }

    public void PlayShader_Stone()
    {
        Shader pOVar1;
        bool bVar2;
        int iVar3;
        SkinnedMeshRenderer pDVar4;
        Material pMVar5;
        int iVar6;
        Shader pOVar7;
        PawnShaderInfoStr GStack_90;

        iVar6 = 0;
        while (true)
        {
            iVar3 = this.LHFOMFAIACE.Count;
            if ((iVar3) <= (iVar6))
            {
                break;
            }
            pOVar7 = this.JICEAJHPAKN.mStoneShader;
            if ((this.BFNNNHOODEO) != (null))
            {
                GStack_90 = this.BFNNNHOODEO[iVar6];
                pOVar1 = GStack_90.mStoneShader;
                bVar2 = pOVar1 != null;
                if (bVar2)
                {
                    GStack_90 = this.BFNNNHOODEO[iVar6];
                    pOVar7 = GStack_90.mStoneShader;
                }
            }
            bVar2 = pOVar7 != null;
            if (bVar2)
            {
                pDVar4 = this.LHFOMFAIACE[iVar6];
                pMVar5 = pDVar4.material;
                pMVar5.shader = pOVar7;
                pDVar4 = this.LHFOMFAIACE[iVar6];
                pMVar5 = pDVar4.material;
                pMVar5.SetTexture("_StateTex", this.HJPKPMPIGAA.mStoneStateTexture);
                pDVar4 = this.LHFOMFAIACE[iVar6];
                pMVar5 = pDVar4.material;
                pMVar5.SetTexture("_BumpMap", this.HJPKPMPIGAA.mStoneBumpMap);
            }
            iVar6 = (iVar6) + (1);
        }
        iVar6 = 0;
        do
        {
            iVar3 = this.HCFKIGPIGOO.Count;
            if ((iVar3) <= (iVar6))
            {
                this.SetCharacterShadowShaderValueFromMap();
                this.SetVisibleFX(false, GameDefine.EBATTLE_PAWN_STATE.STONE);
                return;
            }
            pOVar7 = this.GCPJBDHNMLL.mStoneShader;
            if ((this.GOKCONGOAIH) != (null))
            {
                GStack_90 = this.GOKCONGOAIH[iVar6];
                pOVar1 = GStack_90.mStoneShader;
                bVar2 = pOVar1 != null;
                if (bVar2)
                {
                    GStack_90 = this.GOKCONGOAIH[iVar6];
                    pOVar7 = GStack_90.mStoneShader;
                }
            }
            bVar2 = pOVar7 != null;
            if (bVar2)
            {
                pDVar4 = this.HCFKIGPIGOO[iVar6];
                pMVar5 = pDVar4.material;
                pMVar5.shader = pOVar7;
                pDVar4 = this.HCFKIGPIGOO[iVar6];
                pMVar5 = pDVar4.material;
                pMVar5.SetTexture("_StateTex", this.HJPKPMPIGAA.mStoneStateTexture);
                pDVar4 = this.HCFKIGPIGOO[iVar6];
                pMVar5 = pDVar4.material;
                pMVar5.SetTexture("_BumpMap", this.HJPKPMPIGAA.mStoneBumpMap);
            }
            iVar6 = (iVar6) + (1);
        } while (true);
    }

    public void SetDoingPrepareWaitingCoolSkill(bool OLHMIBNGNFL)
    {
        this.LAPHLPPJJAC = OLHMIBNGNFL;
        return;
    }

    public RuntimeAnimatorController GetSpecialSkillAnimator()
    {
        RuntimeAnimatorController pRVar1;
        PawnResource pPVar2;
        pPVar2 = this.HPOFEHFBNFI;
        pRVar1 = pPVar2.GetSkillAnimator();
        return pRVar1;
    }

    public bool GetIsDoingBossPhaseChange()
    {
        return this.OKGAJHKLCFI;
    }

    public void GotoState_Adjust()
    {
        BattleRule this_00;
        IEnumerator routine;
        DamageStr GStack_68;

        this_00 = BattleRule.Instance;
        this_00.NotifyReduceSpellKeepTurnAdjustAni(true);
        GStack_68 = new();
        routine = this.GotoState(GameDefine.EBATTLE_PAWN_STATE.ADJUST, GStack_68);
        this.StartCoroutine(routine);
        return;
    }

    public bool IsReturnToPosForCoopAttack()
    {
        return this.KDCGDDPHEHG;
    }

    public bool IsSkillEnd_ByAniEvent()
    {
        return this.HNPPEIEFIBP;
    }

    public void NotifyEnd_AttackAction_ForceMove()
    {
        if ((this.NNAHCJADDMG.mIsForceMove) != (false))
        {
            this.NNAHCJADDMG.mIsForceMove = false;
            this.NotifyAttackActionAllEnd();
            return;
        }
        return;
    }

    public void ResetRimColorValue_Damage()
    {
        int iVar1;
        SkinnedMeshRenderer pDVar2;
        Material pMVar3;
        int iVar4;
        Color CVar5;

        iVar4 = 0;
        while (true)
        {
            iVar1 = this.LHFOMFAIACE.Count;
            if ((iVar1) <= (iVar4))
            {
                break;
            }
            pDVar2 = this.LHFOMFAIACE[iVar4];
            pMVar3 = pDVar2.material;
            iVar1 = CommonRscEnumData.mID_CharacterDamageRimColorName;
            CVar5 = Color.black;
            pMVar3.SetColor(iVar1, CVar5);
            iVar4 = (iVar4) + (1);
        }
        iVar4 = 0;
        while (true)
        {
            iVar1 = this.HCFKIGPIGOO.Count;
            if ((iVar1) <= (iVar4))
            {
                this.SetCharacterShadowShaderValueFromMap();
                return;
            }
            pDVar2 = this.HCFKIGPIGOO[iVar4];
            if ((pDVar2) == (null))
            {
                break;
            }
            pMVar3 = pDVar2.material;
            iVar1 = CommonRscEnumData.mID_CharacterDamageRimColorName;
            CVar5 = Color.black;
            pMVar3.SetColor(iVar1, CVar5);
            iVar4 = (iVar4) + (1);
        }
    }

    public void SetReturnToPosForCoopAttackRunSound(bool NNFDNHNGELP)
    {
        this.NGNCHKBNHMA = NNFDNHNGELP;
        return;
    }

    public void SetShieldHPValue(int LEAMPJFHAOA)
    {
        int EJMHNPHBIGB;
        int iVar1;

        this.FDAKPCLMKNE = LEAMPJFHAOA;
        EJMHNPHBIGB = this.MMPFLGMBAPB.GetHPValue_Origin();
        iVar1 = this.FDAKPCLMKNE;
        iVar1 = BattleUtility.ClampShieldHP(EJMHNPHBIGB, iVar1);
        this.FDAKPCLMKNE = iVar1;
        return;
    }

    public int GetTargetUIDCount()
    {
        int iVar1;

        iVar1 = this.DMLNBJEIOFG.Count;
        return iVar1;
    }

    public void NotifyEnd_AttackAction_Attack()
    {
        if ((this.NNAHCJADDMG.mIsDoingAttack) != (false))
        {
            this.NNAHCJADDMG.mTotalDamageInOneSkill = 0;
            this.NNAHCJADDMG.mIsDoingAttack = false;
            this.NotifyAttackActionAllEnd();
            return;
        }
        return;
    }

    public void NotifyEnd_DamageAction_Freeze(bool EDIFHAKIJBE)
    {
        int iVar1;
        int iVar2;

        iVar1 = this.HGFMODNPJIB.mFreezeCount;
        this.MNAMJEADIGA.mIsFreeze = false;
        iVar2 = (iVar1) + (-(1));
        if ((0) < (iVar1))
        {
            HGFMODNPJIB.mFreezeCount = iVar2;
            if (iVar2 < 1)
            {
                this.HGFMODNPJIB.mFreezeCount = 0;
                this.NotifyDamageActionAllEnd(EDIFHAKIJBE, false, true);
                return;
            }
        }
        return;
    }

    public bool IsDamageDirection()
    {
        return this.GBJHNKMFHOE;
    }

    public void SetRimColorValue_Damage()
    {
        int iVar1;
        SkinnedMeshRenderer pDVar2;
        Material pMVar3;
        int iVar4;
        Color CVar5;

        iVar4 = 0;
        while (true)
        {
            iVar1 = this.LHFOMFAIACE.Count;
            if ((iVar1) <= (iVar4))
            {
                break;
            }
            pDVar2 = this.LHFOMFAIACE[iVar4];
            pMVar3 = pDVar2.material;
            iVar1 = CommonRscEnumData.mID_CharacterDamageRimColorName;
            CVar5 = Color.white;
            pMVar3.SetColor(iVar1, CVar5);
            iVar4 = (iVar4) + (1);
        }
        iVar4 = 0;
        while (true)
        {
            iVar1 = this.HCFKIGPIGOO.Count;
            if ((iVar1) <= (iVar4))
            {
                this.SetCharacterShadowShaderValueFromMap();
                return;
            }
            pDVar2 = this.HCFKIGPIGOO[iVar4];
            if ((pDVar2) == (null))
            {
                break;
            }
            pMVar3 = pDVar2.material;
            iVar1 = CommonRscEnumData.mID_CharacterDamageRimColorName;
            CVar5 = Color.white;
            pMVar3.SetColor(iVar1, CVar5);
            iVar4 = (iVar4) + (1);
        }
    }

    public void GotoState_UseSkill_LinkedEndSkill()
    {
        IEnumerator routine;
        DamageStr GStack_68;

        GStack_68 = new();
        routine = this.GotoState(GameDefine.EBATTLE_PAWN_STATE.USE_SKILL_LINKED_END_SKILL, GStack_68);
        this.StartCoroutine(routine);
        return;
    }

    public int GetTargetUID(int IDMNGAEOCBB)
    {
        int iVar1;
        iVar1 = this.DMLNBJEIOFG[IDMNGAEOCBB];
        return iVar1;
    }

    public void ResetDieActionEachTurn()
    {
        this.HGFMODNPJIB.mIsDie = false;
        return;
    }

    public void ResetWaveBattlePawn(WaveTableStr LFFIFAEIBNB)
    {
        BattlePawnState_Die this_00;
        UI_Battle this_01;

        this.BOHHNKHIOPB = false;
        this.PKHJEFKNLML = false;
        this.IKPECOHMICK = false;
        this.OJELNAJCAIK = 0;
        this.DGIAMMEIALM = EPAWN_ANIMATION_TYPE.NONE;
        this.GMEKPJMJDBJ = EPAWN_ANIMATION_TYPE.NONE;
        this.AGIGKBCNFEH = 0;
        this_00 = this.IDPBNPEDBKM[EBATTLE_PAWN_STATE.DIE] as BattlePawnState_Die;
        this_00.ResetEnd();
        if ((this.MMPFLGMBAPB) != (null))
        {
            this.MMPFLGMBAPB.ResetWaveBattlePawnStatus(this.PPBLMDNHDHG, LFFIFAEIBNB, this.HHGNCMGPENA);
            this_01 = UI_Battle.Instance;
            if ((this_01) != (null))
            {
                this_01.SetLevel(this);
                return;
            }
        }
    }

    public int GetKillTargetCount()
    {
        int iVar1;
        List<int> this_00;

        this_00 = this.NNAHCJADDMG.mDieTargetUIDList;
        iVar1 = this_00.Count;
        return iVar1;
    }

    public void GotoState_UseSkill()
    {
        IEnumerator routine;
        DamageStr GStack_68;

        this.TryTwoBossCoopAnimationPlay(false);
        this.HideWaitingCoolSkillCancelInfo(false);
        GStack_68 = new();
        routine = this.GotoState(GameDefine.EBATTLE_PAWN_STATE.USE_SKILL, GStack_68);
        this.StartCoroutine(routine);
        return;
    }

    public void InnerGotoState_StartActiveSkill()
    {
        bool bVar1;
        IEnumerator routine;
        BattlePawnSkillStr GStack_c8;

        this.FEHBLIEOIKF = -(1);
        GStack_c8 = this.GetNormalSkill(this.MGJLADPGLFP, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        bVar1 = this.IsNeedMoveForActiveSkill(GStack_c8.mReachTypeEnum);
        if (bVar1)
        {
            var GStack_c8_dmg = new DamageStr();
            routine = this.GotoState(GameDefine.EBATTLE_PAWN_STATE.MOVE_RUN_TO_TARGET, GStack_c8_dmg);
            this.StartCoroutine(routine);
        }
        else
        {
            this.GotoState_Prepare_UseSkill();
        }
        return;
    }

    public bool IsActivePowerHit_EachTurn()
    {
        return this.NNAHCJADDMG.mIsActivePowerHit;
    }

    public bool IsTargetBigBoss()
    {
        int iVar1;
        BattlePartyManager pBVar2;
        BattlePawn pBVar3;
        int index;
        BattlePawnSkillStr GStack_108;

        if ((this.DMLNBJEIOFG) != (null))
        {
            GStack_108 = this.GetNormalSkill(this.MGJLADPGLFP, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            if ((GStack_108.mTargetCount) != (1))
            {
                index = 0;
                while (true)
                {
                    iVar1 = this.DMLNBJEIOFG.Count;
                    if ((iVar1) <= (index))
                    {
                        return false;
                    }
                    pBVar2 = BattlePartyManager.Instance;
                    iVar1 = this.DMLNBJEIOFG[index];
                    pBVar3 = pBVar2.GetPawnByUID(iVar1, true);
                    if ((pBVar3) == (null))
                    {
                        break;
                    }
                    index = (index) + (1);
                    if ((pBVar3.PKOPBFLHNKH) != (false))
                    {
                        return true;
                    }
                }
            }
            if ((0) < (this.BKMHMGGJMHI))
            {
                pBVar2 = BattlePartyManager.Instance;
                pBVar3 = pBVar2.GetPawnByUID(this.BKMHMGGJMHI, true);
                if ((pBVar3.PKOPBFLHNKH) != (false))
                {
                    return true;
                }
            }
        }
        return false;
    }

    public IEnumerator ChangePosition(DamageStr damage)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar2;
        BattlePawn this_00;
        float fVar3;
        float EIAOEEFNIFK = 0.0f;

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
                fVar3 = Time.time;
                EIAOEEFNIFK = fVar3;
            }
            fVar3 = Time.time;
            if (((fVar3) - (EIAOEEFNIFK)) <= (0.1f))
            {
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            this_00.SetStandPosition(this_00.FLMOMBNOFBN);
            this_00.SetCurrentPosition(this_00.FLMOMBNOFBN);
            if ((this_00) != (null))
            {
                this_00.ChangeMyStandTile(this_00.OHGNJPIAOCK);
                iVar1 = damage.mSourcePawnUID;
                iVar2 = this_00.GetUID();
                if ((iVar1) == (iVar2))
                {
                    this_00.NotifyEnd_AttackAction_ForceMove();
                }
                else
                {
                    this_00.NotifyEnd_DamageAction_ForceMove((damage.mIsFinalHit) != (false));
                }
                if ((this_00) != (null))
                {
                    this_00.StopCoroutine("ChangePosition");
                    yield break;
                }
            }
        }
    }

    public void CheckHPSharePawn(int LNENGBAHBKI)
    {
        BattlePartyManager this_00;
        BattlePawn this_01;
        BattlePawnStatus this_02;

        if ((this.LKDCBGNAKFA) == (0))
        {
            return;
        }
        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetPawnByUID(this.LKDCBGNAKFA, false);
        this_02 = this_01.GetStatus();
        this_02.SetHPValue_Share(LNENGBAHBKI);
        return;
    }

    public void EndDieAnimation()
    {
        Vector3 IIPMGNBFIEK;
        Vector3 VStack_30;
        if (((this.NHKOIDDFDIO) == (false)) || (this.AHNIGPPJMFD != EMOVE_TYPE.FIXED && this.AHNIGPPJMFD != EMOVE_TYPE.FIXED_GIMMICK))
        {
            this.SetActive(false);
            this.SetEmptyMyStandTile();
            VStack_30 = new(-1000, -1000, -1000);
            IIPMGNBFIEK = VStack_30;
            this.SetCurrentPosition(IIPMGNBFIEK);
        }
        return;
    }

    public int GetAppliedSpellCountBySpellType(ESPELL_TYPE CHIBKDCMKAF, bool GDIBEPEMODM)
    {
        IEnumerator<KeyValuePair<int, AppliedSpellStr>> plVar2;
        int uVar4;
        bool uVar7;
        int iVar11;
        IDictionary<int, AppliedSpellStr> pIVar12;
        KeyValuePair<int, AppliedSpellStr> auStack_3d0;
        KeyValuePair<int, AppliedSpellStr> auStack_210;
        AppliedSpellStr auStack_588;

        pIVar12 = this.JJOEMLCGIMD;
        plVar2 = pIVar12.GetEnumerator();
        iVar11 = 0;
        do
        {
            do
            {
                uVar7 = plVar2.MoveNext();
                if (!uVar7)
                {
                    return iVar11;
                }
                auStack_3d0 = plVar2.Current;
                auStack_210 = auStack_3d0;
                auStack_588 = auStack_210.Value;
            } while ((auStack_588.mSpellInfo.mTypeEnum) != CHIBKDCMKAF);
            if (GDIBEPEMODM)
            {
                auStack_3d0 = plVar2.Current;
                auStack_210 = auStack_3d0;
                auStack_588 = auStack_210.Value;
                uVar4 = (auStack_588.mSpellInfo.mKeepTurn) < (100) ? 1 : 0;
            }
            else
            {
                uVar4 = 1;
            }
            iVar11 = (iVar11) + (uVar4);
        } while (true);
    }

    public int GetCurrentActiveSkillIndexInAllSkill()
    {
        int iVar1;
        List<int> this_00;
        object[] args;
        string pSVar4;
        int iVar6;
        BattlePawnSkillStr local_f8;

        this_00 = new();
        iVar6 = 0;
        while (true)
        {
            iVar1 = this.mNormalSkillList.Count;
            if ((iVar1) <= (iVar6))
            {
                break;
            }
            local_f8 = this.mNormalSkillList[iVar6];
            if ((local_f8.mIsPassive) == (false))
            {
                this_00.Add(iVar6);
            }
            iVar6 = (iVar6) + (1);
        }
        iVar6 = this.MGJLADPGLFP;
        if ((-(1)) < (iVar6))
        {
            iVar1 = this_00.Count;
            if ((iVar6) < (iVar1))
            {
                iVar1 = this_00[this.MGJLADPGLFP];
                return iVar1;
            }
        }
        args = new object[8];
        args[0] = "Couldn't find skill for BattlePawn with name : ";
        pSVar4 = this.name;
        args[1] = pSVar4;
        args[2] = ", skill count : ";
        args[3] = this.mNormalSkillList.Count;
        args[4] = ", normal skill count : ";
        args[5] = this_00.Count;
        args[6] = ", active skill index : ";
        args[7] = this.MGJLADPGLFP;
        pSVar4 = string.Concat(args);
        LogClass.DebugLogError(pSVar4, null);
        iVar1 = this_00[this.MGJLADPGLFP];
        return iVar1;
    }

    public DamageStr GetDieDamage()
    {
        return this.CEAFDPFOPLJ;
    }

    public bool GetGuildBossPhaseChanged()
    {
        return this.MMGJMHPIODN;
    }

    public int GetHPSharePawnUID()
    {
        return this.LKDCBGNAKFA;
    }

    public bool GetIsAppearEffectPlay()
    {
        bool bVar1;
        bVar1 = this.EHOLBFPCOKE.GetIsAppearEffectPlay();
        return bVar1;
    }

    public bool GetIsPlayDamageAni()
    {
        bool bVar1;
        bVar1 = this.EHOLBFPCOKE.GetIsPlayDamageAni();
        return bVar1;
    }

    public AnimationCurve GetPatternJumpCurve()
    {
        AnimationCurve pAVar1;
        pAVar1 = this.EHOLBFPCOKE.GetPatternJumpCurve();
        return pAVar1;
    }

    public float GetPatternJumpRunSpeed()
    {
        float fVar1;
        fVar1 = this.EHOLBFPCOKE.GetPatternJumpRunSpeed();
        return fVar1;
    }

    public int GetRevivalInstantHP()
    {
        return this.KPADMFEBCLK;
    }

    public float GetRunSpeed_ReturnToPos()
    {
        return this.FGMNIPGGIJI;
    }

    public List<Vector2> GetShape()
    {
        return this.HDGPMPMHMDM;
    }

    public List<int> GetTargetListInWarningTile()
    {
        bool bVar1;
        int iVar2;
        List<int> this_00;
        Stage this_01;
        BattlePartyManager this_02;
        BattlePawn this_03;
        int index;
        Vector2 CGBNABAHNKJ;

        this_00 = new();
        index = 0;
        while (true)
        {
            iVar2 = this.MMIABAIGEOA.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            this_01 = Stage.Instance;
            CGBNABAHNKJ = this.MMIABAIGEOA[index];
            iVar2 = this_01.GetCurrentMapTile(CGBNABAHNKJ);
            if (((0) < (iVar2)) && ((iVar2) != (10000)))
            {
                this_02 = BattlePartyManager.Instance;
                this_03 = this_02.GetPawnByUID(iVar2, false);
                bVar1 = this_03 == null;
                if (!(bVar1))
                {
                    if ((this_03.BOHHNKHIOPB) == (false))
                    {
                        iVar2 = this_03.GetUID();
                        bVar1 = this_00.Contains(iVar2);
                        if (!(bVar1))
                        {
                            iVar2 = this_03.GetUID();
                            this_00.Add(iVar2);
                        }
                    }
                }
            }
            index = (index) + (1);
        }
        return this_00;
    }

    public List<Vector2> GetWarningTileList()
    {
        return this.MMIABAIGEOA;
    }

    public void GotoState_AttackCoop()
    {
        IEnumerator routine;
        DamageStr GStack_68;

        GStack_68 = new();
        routine = this.GotoState(GameDefine.EBATTLE_PAWN_STATE.ATTACK_COOP, GStack_68);
        this.StartCoroutine(routine);
        return;
    }

    public void GotoState_Prepare_UseSkill()
    {
        bool bVar1;
        GameInfo this_00;
        UI_Battle this_01;
        IEnumerator routine;
        DamageStr GStack_68;

        if ((this.NNAHCJADDMG.mIsActivePowerHit) != (false))
        {
            this_00 = GameInfo.Instance;
            bVar1 = this_00.IsSkillDirection;
            if (bVar1)
            {
                this_01 = UI_Battle.Instance;
                this_01.ShowIngameUI(false);
                GStack_68 = new();
                routine = this.GotoState(GameDefine.EBATTLE_PAWN_STATE.PREPARE_USE_SKILL, GStack_68);
                this.StartCoroutine(routine);
                return;
            }
        }
        this.GotoState_UseSkill();
        return;
    }

    public void GotoState_ReturnToPos(bool GKMFEGNBPBF)
    {
        float fVar1;
        float fVar2;
        float fVar3;
        Vector3 BBDGAEMODGM;
        bool bVar4;
        int uVar5;
        int iVar6;
        IEnumerator pIVar7;
        BattleRule pBVar8;
        BattlePartyManager this_00;
        DamageStr GStack_128;
        DamageStr GStack_e0;
        DamageStr auStack_98;

        fVar1 = this.FNDIKFBAFNO.x;
        fVar2 = this.FNDIKFBAFNO.y;
        fVar3 = this.FNDIKFBAFNO.z;
        BBDGAEMODGM = this.FNDIKFBAFNO;
        this.KDCGDDPHEHG = GKMFEGNBPBF;
        this.FLMOMBNOFBN.x = fVar1;
        this.FLMOMBNOFBN.y = fVar2;
        this.FLMOMBNOFBN.z = fVar3;
        this.NGNCHKBNHMA = GKMFEGNBPBF;
        bVar4 = this.IsNeedMoveForReturnToPos(BBDGAEMODGM, GKMFEGNBPBF);
        auStack_98 = new();
        if (bVar4)
        {
            GStack_e0 = auStack_98;
            pIVar7 = this.GotoState(GameDefine.EBATTLE_PAWN_STATE.RETURN_TO_POS, GStack_e0);
            this.StartCoroutine(pIVar7);
            if (GKMFEGNBPBF)
            {
                this.CJIENGEGLPA = false;
            }
        }
        else
        {
            GStack_128 = auStack_98;
            pIVar7 = this.GotoState(GameDefine.EBATTLE_PAWN_STATE.STAND, GStack_128);
            this.StartCoroutine(pIVar7);
            this.SetCurrentPosition(this.FNDIKFBAFNO);
            pBVar8 = BattleRule.Instance;
            uVar5 = this.GetUID();
            pBVar8.NotifyMoveEnd_SourcePawn(uVar5);
            if (GKMFEGNBPBF)
            {
                this.CJIENGEGLPA = false;
                pBVar8 = BattleRule.Instance;
                uVar5 = this.GetUID();
                pBVar8.NotifyActiveSkillAttackerActionEnd(uVar5);
            }
            this_00 = BattlePartyManager.Instance;
            iVar6 = this.GetPartyUID();
            bVar4 = this_00.IsEnableTurnParty(iVar6);
            if (!(bVar4))
            {
                pBVar8 = BattleRule.Instance;
                iVar6 = this.GetUID();
                pBVar8.NotifyActiveSkillAttackerActionEnd(iVar6);
                pBVar8 = BattleRule.Instance;
                iVar6 = this.GetUID();
                pBVar8.NotifyMoveEnd_CounterAttaker(iVar6);
            }
        }
        return;
    }

    public void InnerApplySpell_Function_1(AppliedSpellStr JKAPBKMDFHI, int MGAIOOEAMNK, bool MFFPPHEPMCK, StringBuilder KDPKPPOJMPD)
    {
        int a;
        int iVar1;
        ESPELL_BASE_VALUE_TYPE bVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        StringBuilder this_00;
        object[] pOVar6;
        string pSVar10;
        bool PLJHNAPAMOI;
        StringBuilder pSVar11;
        int iVar12;
        int local_70;
        int local_6c;
        int local_68;
        int local_64;

        this_00 = new();
        if (MFFPPHEPMCK)
        {
            iVar3 = this.GetBaseValue(JKAPBKMDFHI, JKAPBKMDFHI.mSpellInfo.mBaseValue01Enum, 0, false);
            iVar4 = this.GetBaseValue(JKAPBKMDFHI, JKAPBKMDFHI.mSpellInfo.mBaseValue02Enum, 0, false);
            iVar1 = JKAPBKMDFHI.mSpellInfo.mChangeValue01;
            JKAPBKMDFHI.mOverlapValue01 = iVar1;
            iVar5 = Mathf.FloorToInt(10.0f);
            iVar5 = Mathf.FloorToInt(((iVar1) * ((iVar4) * (iVar5))) * (0.001f));
            iVar12 = (iVar5) + (iVar3);
            pOVar6 = new object[4];
            local_64 = iVar12;
            pOVar6[0] = local_64;
            local_68 = iVar3;
            pOVar6[1] = local_68;
            local_6c = iVar4;
            pOVar6[2] = local_6c;
            local_70 = JKAPBKMDFHI.mOverlapValue01;
            pOVar6[3] = local_70;
            this_00.AppendFormat("SpellFuction_1, {0}={1}+({2}*{3}/100)", pOVar6);
            pSVar11 = KDPKPPOJMPD;
            pSVar10 = this_00.ToString();
            pSVar11.Append(pSVar10);
            bVar2 = JKAPBKMDFHI.mSpellInfo.mBaseValue01Enum;
            PLJHNAPAMOI = true;
        }
        else
        {
            if ((JKAPBKMDFHI.mSpellInfo.mIsOverlapApply) != (false))
            {
                return;
            }
            iVar3 = this.GetBaseValue(JKAPBKMDFHI, JKAPBKMDFHI.mSpellInfo.mBaseValue01Enum, MGAIOOEAMNK, false);
            iVar4 = this.GetBaseValue(JKAPBKMDFHI, JKAPBKMDFHI.mSpellInfo.mBaseValue02Enum, MGAIOOEAMNK, false);
            iVar1 = JKAPBKMDFHI.mSpellInfo.mChangeValue01;
            iVar5 = Mathf.FloorToInt(10.0f);
            iVar12 = (iVar1) * ((iVar4) * (iVar5));
            if ((JKAPBKMDFHI.mSpellInfo.mTypeEnum) == ESPELL_TYPE.OVERLAP_STAT_BY_SPELL_OVERLAP)
            {
                iVar5 = JKAPBKMDFHI.mSpellInfo.mChangeValue02;
                a = (JKAPBKMDFHI.mOverlapValue01) + (1);
                JKAPBKMDFHI.mOverlapValue01 = a;
                iVar5 = Mathf.Min(a, iVar5);
                iVar12 = (iVar5) * (iVar12);
            }
            iVar5 = Mathf.FloorToInt((iVar12) * (0.001f));
            iVar12 = (iVar5) + (iVar3);
            pOVar6 = new object[4];
            local_64 = iVar12;
            pOVar6[0] = local_64;
            local_68 = iVar3;
            pOVar6[1] = local_68;
            local_6c = iVar4;
            pOVar6[2] = local_6c;
            local_70 = iVar1;
            pOVar6[3] = local_70;
            this_00.AppendFormat("SpellFuction_1, {0}={1}+({2}*{3}/100)", pOVar6);
            pSVar11 = KDPKPPOJMPD;
            pSVar10 = this_00.ToString();
            pSVar11.Append(pSVar10);
            bVar2 = JKAPBKMDFHI.mSpellInfo.mBaseValue01Enum;
            PLJHNAPAMOI = false;
        }
        this.InnerApplySpell_SetValue(JKAPBKMDFHI, bVar2, iVar12, PLJHNAPAMOI);
        return;
    }

    public void InnerApplySpell_Function_2(AppliedSpellStr JKAPBKMDFHI, int MGAIOOEAMNK, StringBuilder KDPKPPOJMPD)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;

        iVar2 = this.GetBaseValue(JKAPBKMDFHI, JKAPBKMDFHI.mSpellInfo.mBaseValue01Enum, MGAIOOEAMNK, false);
        iVar3 = this.GetBaseValue(JKAPBKMDFHI, JKAPBKMDFHI.mSpellInfo.mBaseValue02Enum, MGAIOOEAMNK, false);
        iVar1 = JKAPBKMDFHI.mSpellInfo.mChangeValue01;
        iVar4 = Mathf.FloorToInt(10.0f);
        iVar3 = Mathf.FloorToInt(((iVar1) * ((iVar3) * (iVar4))) * (0.001f));
        this.InnerApplySpell_SetValue(JKAPBKMDFHI, JKAPBKMDFHI.mSpellInfo.mBaseValue01Enum, (iVar2) - (iVar3), false);
        return;
    }

    public void InnerApplySpell_Function_3(AppliedSpellStr JKAPBKMDFHI, int MGAIOOEAMNK, StringBuilder KDPKPPOJMPD)
    {
        int iVar1;

        iVar1 = this.GetBaseValue(JKAPBKMDFHI, JKAPBKMDFHI.mSpellInfo.mBaseValue01Enum, MGAIOOEAMNK, true);
        this.InnerApplySpell_SetValue(JKAPBKMDFHI, JKAPBKMDFHI.mSpellInfo.mBaseValue01Enum, (JKAPBKMDFHI.mSpellInfo.mChangeValue01) + (iVar1), false);
        return;
    }

    public void InnerApplySpell_Function_4(AppliedSpellStr JKAPBKMDFHI, int MGAIOOEAMNK, StringBuilder KDPKPPOJMPD)
    {
        int iVar1;

        iVar1 = this.GetBaseValue(JKAPBKMDFHI, JKAPBKMDFHI.mSpellInfo.mBaseValue01Enum, MGAIOOEAMNK, true);
        this.InnerApplySpell_SetValue(JKAPBKMDFHI, JKAPBKMDFHI.mSpellInfo.mBaseValue01Enum, (iVar1) - (JKAPBKMDFHI.mSpellInfo.mChangeValue01), false);
        return;
    }

    public void InnerRemoveSpell_CustomSpellEffect(AppliedSpellStr JKAPBKMDFHI)
    {
        bool bVar1;
        int iVar2;
        BattlePawnStatus this_00;
        BattlePawnResource this_01;
        EffectData this_02;
        BattlePawn OEOJJLABFMK;
        BattlePawn LBGLNKLKCMK;
        CharacterDataExtend x;
        string ENJMEJBJNEL;
        Vector3 KPJMPKCIFPB;

        x = this.OMBLHLAIHNM;
        bVar1 = x == null;
        if (!(bVar1))
        {
            this_00 = this.GetStatus();
            iVar2 = this_00.GetHPValue_Current();
            if ((0) < (iVar2))
            {
                this_01 = this.GetResourceInfo();
                this_02 = this_01.GetCustomSpellEffect(JKAPBKMDFHI.mSpellInfo.mTypeEnum, BattlePawnResource.ESpellEffectTimingType.Destroy);
                bVar1 = this_02 != null;
                if (bVar1)
                {
                    ENJMEJBJNEL = String.Empty;
                    KPJMPKCIFPB = Vector3.zero;
                    OEOJJLABFMK = this.GetBattlePawnReference();
                    LBGLNKLKCMK = this.GetBattlePawnReference();
                    this_02.Play_2(null, ENJMEJBJNEL, KPJMPKCIFPB, OEOJJLABFMK, LBGLNKLKCMK, 1.0f, Vector3.zero, false, null);
                    return;
                }
            }
        }
        return;
    }

    public bool IsCurrentActiveSkillFinalHit()
    {
        int iVar1;

        BattlePawnSkillStr GStack_c8;
        iVar1 = this.FEHBLIEOIKF;
        GStack_c8 = this.GetNormalSkill(this.MGJLADPGLFP, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        return (GStack_c8.mTotalHitValue) <= ((iVar1) + (1));
    }

    public bool IsNormalMoveAttackType()
    {
        return (this.AHNIGPPJMFD) == (0);
    }

    public void LookAtPosition(Vector3 OPJNNAHODAA, bool MMMKHCBNLLH)
    {
        int uVar1;
        Vector3[] lVar2;
        EDIRECTION iVar4;
        int uVar5;
        int uVar6;
        float fVar13;
        float fVar14;
        Vector3 VVar15;
        Vector3 VVar16;
        Quaternion rotation;
        Vector3 local_c0;
        Vector3 local_b0;
        Vector3 local_a0;
        Vector3 local_90;

        VVar16.z = OPJNNAHODAA.z;
        VVar16.x = OPJNNAHODAA.x;
        if (this.AHNIGPPJMFD != EMOVE_TYPE.FIXED_GIMMICK && this.AHNIGPPJMFD != EMOVE_TYPE.FIXED)
        {
            VVar15 = this.HFPOFOKKJBH.position;
            VVar16.y = VVar15.y;
            this.HFPOFOKKJBH.LookAt(VVar16);
            if (MMMKHCBNLLH)
            {
                lVar2 = new Vector3[4];
                local_90 = new(-1, 0, 0);
                lVar2[0] = local_90;
                local_a0 = new(1, 0, 0);
                lVar2[1] = local_a0;
                local_b0 = new(0, 0, 1);
                lVar2[2] = local_b0;
                local_c0 = new(0, 0, -1);
                lVar2[3] = local_c0;
                rotation = this.HFPOFOKKJBH.rotation;
                VVar16 = Vector3.forward;
                VVar16 = rotation * VVar16;
                fVar14 = 500.0f;
                uVar5 = 0;
                uVar6 = -1;
                do
                {
                    VVar15.y = lVar2[uVar5].y;
                    VVar15.x = lVar2[uVar5].x;
                    fVar13 = lVar2[uVar5].z;
                    VVar15.z = fVar13;
                    fVar13 = Vector3.Angle(VVar16, VVar15);
                    fVar13 = Mathf.Abs(fVar13);
                    uVar1 = uVar5;
                    if ((fVar14) <= (fVar13))
                    {
                        uVar1 = uVar6;
                    }
                    uVar5 = (uVar5) + (1);
                    if ((fVar14) <= (fVar13))
                    {
                        fVar13 = fVar14;
                    }
                    fVar14 = fVar13;
                    uVar6 = uVar1;
                } while ((uVar5) != (4));
                fVar14 = lVar2[uVar1].z;
                if ((fVar14) <= (0.5f))
                {
                    if ((-0.5f) <= (fVar14))
                    {
                        fVar14 = lVar2[uVar1].x;
                        if ((fVar14) <= (0.5))
                        {
                            if ((-(0.5)) <= (fVar14))
                            {
                                return;
                            }
                            iVar4 = EDIRECTION.DIRECTION_LEFT;
                        }
                        else
                        {
                            iVar4 = EDIRECTION.DIRECTION_RIGHT;
                        }
                    }
                    else
                    {
                        iVar4 = EDIRECTION.DIRECTION_DOWN;
                    }
                    this.PBNDPBLIHGB = iVar4;
                }
                else
                {
                    this.PBNDPBLIHGB = EDIRECTION.DIRECTION_UP;
                }
            }
        }
        return;
    }

    public void NormalSkillListBackUpForWave()
    {
        int iVar1;
        int index;
        List<BattlePawnSkillStr> this_00;
        BattlePawnSkillStr GStack_1a0;
        BattlePawnSkillStr GStack_f8;

        this.mNormalSkillListBackUpForWave.Clear();
        index = 0;
        while (true)
        {
            iVar1 = this.mNormalSkillList.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            this_00 = this.mNormalSkillListBackUpForWave;
            GStack_1a0 = this.mNormalSkillList[index];
            if ((this_00) == (null))
            {
                break;
            }
            GStack_f8 = GStack_1a0;
            this_00.Add(GStack_f8);
            index = (index) + (1);
        }
    }

    public void NotifyDieToParty()
    {
        int LAGADCPBHJG;
        Stage this_00;
        BattleParty this_01;

        if ((this.NHKOIDDFDIO) != (false))
        {
            this_00 = Stage.Instance;
            this_00.StartMapAnimation_End();
        }
        this_01 = this.NJOPLFPJECE;
        LAGADCPBHJG = this.GetUID();
        this_01.NotifyDie(LAGADCPBHJG);
        return;
    }

    public void NotifyEnd_DamageAction_Damage(bool EDIFHAKIJBE, bool KHMDKDOIOIG)
    {
        this.HGFMODNPJIB.mIsDamageAction = false;
        this.NotifyDamageActionAllEnd(EDIFHAKIJBE, KHMDKDOIOIG, true);
        return;
    }

    public void NotifyEnd_DamageAction_Die(bool EDIFHAKIJBE)
    {
        this.HGFMODNPJIB.mIsDie = false;
        this.HGFMODNPJIB.mIsDamageAction = false;
        this.NotifyDamageActionAllEnd(EDIFHAKIJBE, false, true);
        return;
    }

    public void NotifyEnd_DamageAction_Stone(bool EDIFHAKIJBE)
    {
        int iVar1;
        int iVar2;
        iVar1 = this.HGFMODNPJIB.mStoneCount;
        this.MNAMJEADIGA.mIsStone = false;
        iVar2 = (iVar1) + (-(1));
        if (((0) < (iVar1)) && this.HGFMODNPJIB.mStoneCount < 1)
        {
            this.HGFMODNPJIB.mStoneCount = 0;
            this.NotifyDamageActionAllEnd(EDIFHAKIJBE, false, true);
            return;
        }
        return;
    }

    public void NotifyEnd_DamageAction_Stun(bool EDIFHAKIJBE)
    {
        int iVar1;
        int iVar2;

        iVar1 = this.HGFMODNPJIB.mStunCount;
        this.MNAMJEADIGA.mIsStun = false;
        iVar2 = (iVar1) + (-(1));
        if (((0) < (iVar1)) && this.HGFMODNPJIB.mStunCount < 1)
        {
            this.HGFMODNPJIB.mStunCount = 0;
            this.NotifyDamageActionAllEnd(EDIFHAKIJBE, false, true);
            return;
        }
        return;
    }

    public void NotifyIdleAnimEnd()
    {
        this.NJOPLFPJECE.NotifyIdleAnimEnd();
        return;
    }

    public void PlayDamageEffect(DamageStr OHHLEPDKMCN)
    {
        bool bVar2;
        int iVar3;
        BattlePawnResource pBVar4;
        BattlePartyManager this_00;
        BattlePawn LBGLNKLKCMK;
        RandomClass this_01;
        TableManager this_02;
        TableManager this_03;
        ScreenFlashManager this_04;
        BattlePawn pBVar5;
        BattlePawn pBVar6;
        int IDMNGAEOCBB;
        string pSVar8;
        EffectData pEVar9;
        Vector3 KPJMPKCIFPB;
        Vector3 VVar10;
        CharRscTableStr GStack_3b0;
        Vector3 local_90;
        CharacterTableStr local_328;
        AppliedSpellStr local_328_spell;
        CharacterTableStr local_170_28;
        DamageScreenFlashStr local_328_flash;
        DamageScreenFlashStr local_170;

        if ((this.FDAKPCLMKNE) < (1))
        {
            this_00 = BattlePartyManager.Instance;
            pBVar6 = this_00.GetPawnByUID(OHHLEPDKMCN.mSkillPawnUID, true);
            VVar10 = Vector3.zero;
            local_90 = VVar10;
            pEVar9 = null;
            if ((OHHLEPDKMCN.mIsReflectDamage) == (false))
            {
                if ((((OHHLEPDKMCN.mIsCoopAttack) == (false)) && ((OHHLEPDKMCN.mIsRealCoopAttack) == (false))) && ((OHHLEPDKMCN.mIgnoreDamageEffect) == (false)))
                {
                    pBVar4 = pBVar6.GetResourceInfo();
                    pBVar5 = pBVar6;
                    pEVar9 = pBVar4.GetCurrent_SpecialDamage(pBVar6, OHHLEPDKMCN.mSkillIndex, OHHLEPDKMCN.mHitIndex, local_90);
                }
                else
                {
                    pEVar9 = null;
                }
            }
            pBVar4 = this.GetResourceInfo();
            pBVar4.SetResourceSpecialDamage(pEVar9);
            pBVar4 = this.GetResourceInfo();
            pEVar9 = pBVar4.GetCommonEffect(PawnResource.EEffectType.Damage, 0);
            bVar2 = pEVar9 != null;
            if (bVar2)
            {
                pSVar8 = String.Empty;
                KPJMPKCIFPB = Vector3.zero;
                pBVar5 = this.GetBattlePawnReference();
                LBGLNKLKCMK = this.GetBattlePawnReference();
                VVar10 = local_90;
                pEVar9.Play_2(null, pSVar8, KPJMPKCIFPB, pBVar5, LBGLNKLKCMK, 1.0f, VVar10, false, null);
            }
            if ((OHHLEPDKMCN.mIsCritical) != (false))
            {
                this_01 = RandomClass.Instance;
                iVar3 = this_01.Random_BaseInt(0, 100, false);
                if ((iVar3) < (0x28))
                {
                    this_02 = TableManager.Instance;
                    this_03 = TableManager.Instance;
                    iVar3 = this.GetCharacterTableID();
                    local_328 = this_03.GetCharacterTable(iVar3);
                    local_170_28 = local_328;
                    iVar3 = Inlined.FUN_01a25718(local_170_28);
                    GStack_3b0 = this_02.GetCharResourceTable(iVar3);
                    SoundHelper.Play(GStack_3b0.mSoundHitVoice, 0.0f);
                }
            }
            if ((OHHLEPDKMCN.mSkillIndex) < (0))
            {
                return;
            }
            if ((OHHLEPDKMCN.mIgnoreDamageEffect) != (false))
            {
                return;
            }
            if ((OHHLEPDKMCN.mIsReflectDamage) != (false))
            {
                return;
            }
            pBVar4 = pBVar6.GetResourceInfo();
            local_328_flash = pBVar4.GetDamageScreenFlash(pBVar6, OHHLEPDKMCN.mSkillIndex, OHHLEPDKMCN.mHitIndex);
            local_170 = local_328_flash;
            this_04 = ScreenFlashManager.Instance;
            if ((this_04) != (null))
            {
                this_04.PlayScreenFlash(local_170);
                pBVar4 = pBVar6.GetResourceInfo();
                pSVar8 = pBVar4.GetDamageCameraAnim(pBVar6, OHHLEPDKMCN.mSkillIndex, OHHLEPDKMCN.mHitIndex);
                bVar2 = string.IsNullOrEmpty(pSVar8);
                if (bVar2)
                {
                    return;
                }
                if ((pSVar8) != (null))
                {
                    iVar3 = pSVar8.Length;
                    if ((iVar3) < (2))
                    {
                        return;
                    }
                    if ((pBVar6) != (null))
                    {
                        pBVar6.OnReceiveAnimEvent(pSVar8);
                        return;
                    }
                }
            }
        }
        if ((OHHLEPDKMCN.mIsDestroyShield) == (false))
        {
            iVar3 = this.GetAppliedSpellCount();
            pEVar9 = null;
            if ((0) < (iVar3))
            {
                IDMNGAEOCBB = 0;
                do
                {
                    local_328_spell = this.GetAppliedSpell(IDMNGAEOCBB);
                    if (local_328_spell.mSpellInfo.mTypeEnum == ESPELL_TYPE.SHIELD)
                    {
                        local_328_spell = this.GetAppliedSpell(IDMNGAEOCBB);
                        pEVar9 = local_328_spell.mDamageEffect;
                        break;
                    }
                    IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                    iVar3 = this.GetAppliedSpellCount();
                } while ((IDMNGAEOCBB) < (iVar3));
            }
        }
        else
        {
            pBVar4 = this.GetResourceInfo();
            pEVar9 = pBVar4.GetSpellEffect(OHHLEPDKMCN.mSpellTableID, BattlePawnResource.ESpellEffectTimingType.Destroy);
        }
        bVar2 = pEVar9 != null;
        if (bVar2)
        {
            pSVar8 = String.Empty;
            VVar10 = Vector3.zero;
            pBVar5 = this.GetBattlePawnReference();
            pBVar6 = this.GetBattlePawnReference();
            pEVar9.Play_2(null, pSVar8, VVar10, pBVar5, pBVar6, 1.0f, Vector3.zero, false, null);
        }
        return;
    }

    public void PlaySpellShaderEffect(AppliedSpellStr JKAPBKMDFHI, GameDefine.ESpellTimingForShaderEffect MOKODHJDIMO)
    {
        EBATTLE_RULE_STATE BVar1;
        bool bVar2;
        EBATTLE_RULE_STATE BVar3;
        SpellShaderEffect pGVar4;
        BattleRule this_00;
        ShaderEffect this_01;
        CharacterDataExtend x;

        x = this.OMBLHLAIHNM;
        bVar2 = x == null;
        if (!(bVar2))
        {
            pGVar4 = this.OMBLHLAIHNM.GetSpellShaderEffect(JKAPBKMDFHI.mSpellInfo.mTypeEnum, MOKODHJDIMO);
            if (((pGVar4) != (null)) && pGVar4.mShaderEffect != null)
            {
                this_01 = pGVar4.mShaderEffect;
                BVar1 = pGVar4.mIgnoreBattleRuleState;
                if ((BVar1) != (BattleRule.EBATTLE_RULE_STATE.None))
                {
                    this_00 = BattleRule.Instance;
                    BVar3 = this_00.CurrentState;
                    if ((BVar1) == (BVar3))
                    {
                        return;
                    }
                    this_01 = pGVar4.mShaderEffect;
                }
                this_01.Init(this);
                this_01.Play();
                bVar2 = this.BDLEMGECBOO.Contains(this_01);
                if (!(bVar2))
                {
                    if ((this.BDLEMGECBOO) != (null))
                    {
                        this.BDLEMGECBOO.Add(this_01);
                        return;
                    }
                }
            }
        }
        return;
    }

    public void ProcessDestinationCharacter()
    {
        ECHARACTER_TYPE cVar1;
        bool bVar2;
        int iVar3;
        BattlePartyManager this_00;
        List<BattlePawn> this_01;
        BattlePawn pDVar4;
        BattlePawn pBVar5;
        BattlePawnStatus this_02;
        AppliedSpellStr JKAPBKMDFHI;
        int uVar7;
        float fVar9;
        Vector2 IMPDMNPAFLN;
        Vector3 IIPMGNBFIEK;
        AppliedSpellStr GStack_238;

        GStack_238 = new();
        this_00 = BattlePartyManager.Instance;
        this_01 = this_00.GetCurrentRoundAllPawnList(false);
        uVar7 = 0;
        while (true)
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (uVar7))
            {
                break;
            }
            pBVar5 = this_01[uVar7];
            pBVar5.RemoveBlankTilePos(this.OHGNJPIAOCK);
            uVar7 = (uVar7) + (1);
        }
        uVar7 = 0;
        do
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (uVar7))
            {
                return;
            }
            pDVar4 = this_01[uVar7];
            bVar2 = this != pDVar4;
            if (bVar2)
            {
                pDVar4 = this_01[uVar7];
                fVar9 = this.OHGNJPIAOCK.y;
                bVar2 = Inlined.FUN_031e904c(pDVar4.LGJNABFPJOO, this.OHGNJPIAOCK);
                if (bVar2)
                {
                    pDVar4 = this_01[uVar7];
                    cVar1 = pDVar4.CNAHPPGCNJK;
                    pBVar5 = this_01[uVar7];
                    if ((cVar1) != ECHARACTER_TYPE.GIMMICK_TOWER)
                    {
                        GStack_238 = new();
                        GStack_238.mSourcePawnUID = pBVar5.GetUID();
                        JKAPBKMDFHI = GStack_238;
                        IMPDMNPAFLN = pBVar5.GetRevivalPosition(JKAPBKMDFHI, false);
                        if (((0.0) <= (IMPDMNPAFLN.x)) && ((0.0) <= (IMPDMNPAFLN.y)))
                        {
                            IIPMGNBFIEK = BattleUtility.ConvertTileToWorldPos(IMPDMNPAFLN);
                            if ((pBVar5) != (null))
                            {
                                pBVar5.OHGNJPIAOCK = IMPDMNPAFLN;
                                pBVar5.ChangeMyStandTile(IMPDMNPAFLN);
                                pBVar5.FNDIKFBAFNO = IIPMGNBFIEK;
                                if ((pBVar5) != (null))
                                {
                                    pBVar5.SetCurrentPosition(IIPMGNBFIEK);
                                    return;
                                }
                            }
                        }
                        pBVar5 = this_01[uVar7];
                    }
                    this_02 = pBVar5.GetStatus();
                    this_02.SetHPValue_Current(0);
                    if ((this_01) != (null))
                    {
                        pBVar5 = this_01[uVar7];
                        if ((pBVar5) != (null))
                        {
                            pBVar5.GotoState_Die();
                            return;
                        }
                    }
                }
            }
            uVar7 = (uVar7) + (1);
        } while (true);
    }

    public int RemoveAppliedSpellBySpellType(ESPELL_TYPE CHIBKDCMKAF, int IKNPJEDDCOB, bool MKFDCBAECDH)
    {
        int iVar1;
        List<int> this_00;
        int index;

        this_00 = this.GetAppliedSpellListBySpellType(CHIBKDCMKAF, IKNPJEDDCOB, MKFDCBAECDH);
        index = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            iVar1 = this_00[index];
            this.RemoveAppliedSpellByUID(iVar1);
            index = (index) + (1);
        }
        iVar1 = this_00.Count;
        return iVar1;
    }

    public void ResetAnimationState()
    {
        this.OJELNAJCAIK = 0;
        this.DGIAMMEIALM = EPAWN_ANIMATION_TYPE.NONE;
        this.GMEKPJMJDBJ = EPAWN_ANIMATION_TYPE.NONE;
        this.AGIGKBCNFEH = 0;
        return;
    }

    public void ResetDamageActionEachTurn()
    {
        this.HGFMODNPJIB.mIsDamageAction = false;
        return;
    }

    public void ResetReserveDamageState()
    {
        this.IKPECOHMICK = false;
        return;
    }

    public void ResetRimLineColor_Die()
    {
        int iVar1;
        SkinnedMeshRenderer pDVar2;
        Material pMVar3;
        int iVar4;
        iVar4 = 0;
        while (true)
        {
            iVar1 = this.LHFOMFAIACE.Count;
            if ((iVar1) <= (iVar4))
            {
                break;
            }
            pDVar2 = this.LHFOMFAIACE[iVar4];
            pMVar3 = pDVar2.material;
            pMVar3.SetColor(CommonRscEnumData.mID_CharacterRimLineColorName, this.FNHFNDHFHGO);
            iVar4 = (iVar4) + (1);
        }
        iVar4 = 0;
        while (true)
        {
            iVar1 = this.HCFKIGPIGOO.Count;
            if ((iVar1) <= (iVar4))
            {
                this.SetCharacterShadowShaderValueFromMap();
                return;
            }
            pDVar2 = this.HCFKIGPIGOO[iVar4];
            if ((pDVar2) == (null))
            {
                break;
            }
            pMVar3 = pDVar2.material;
            pMVar3.SetColor(CommonRscEnumData.mID_CharacterRimLineColorName, this.FNHFNDHFHGO);
            iVar4 = (iVar4) + (1);
        }
    }

    public void SetDieThisTurn(bool CDFGDPCIDAK)
    {
        this.PKHJEFKNLML = CDFGDPCIDAK;
        return;
    }

    public void SetDoingPassiveActiveSkill(bool KOCHDOHCGLO)
    {
        this.LEKIMCPDPCN = KOCHDOHCGLO;
        return;
    }

    public void SetHideFlag()
    {
        this.NNAHCJADDMG.mIsHide = true;
        return;
    }

    public void SetIsDoingBossPhaseChange(bool KOCHDOHCGLO)
    {
        this.OKGAJHKLCFI = KOCHDOHCGLO;
        return;
    }

    public void SetRimLineColorValue_Die()
    {
        Color value;
        Color value_00;
        int iVar1;
        SkinnedMeshRenderer pDVar2;
        Material pMVar3;
        int iVar4;
        Color local_60;

        iVar4 = 0;
        while (true)
        {
            iVar1 = this.LHFOMFAIACE.Count;
            if ((iVar1) <= (iVar4))
            {
                break;
            }
            pDVar2 = this.LHFOMFAIACE[iVar4];
            pMVar3 = pDVar2.material;
            iVar1 = CommonRscEnumData.mID_CharacterRimLineColorName;
            local_60 = new(1, 1, 1);
            value = local_60;
            pMVar3.SetColor(iVar1, value);
            iVar4 = (iVar4) + (1);
        }
        iVar4 = 0;
        while (true)
        {
            iVar1 = this.HCFKIGPIGOO.Count;
            if ((iVar1) <= (iVar4))
            {
                this.SetCharacterShadowShaderValueFromMap();
                return;
            }
            pDVar2 = this.HCFKIGPIGOO[iVar4];
            if ((pDVar2) == (null))
            {
                break;
            }
            pMVar3 = pDVar2.material;
            iVar1 = CommonRscEnumData.mID_CharacterRimLineColorName;
            local_60 = new(1, 1, 1);
            value_00 = local_60;
            pMVar3.SetColor(iVar1, value_00);
            iVar4 = (iVar4) + (1);
        }
    }

    public void SetSummoned(bool CDMDOIMIJAG)
    {
        this.JPJEGFMPCKA = CDMDOIMIJAG;
        return;
    }

    public void ShowProvocationInfo(int CGJMPPHBDIJ, int GIKPAEAMKNG, bool KDODIOJICAM)
    {
        ESPELL_TEXT_SHOW_TYPE bVar1;
        int iVar2;
        BattlePartyManager pBVar3;
        BattleParty pBVar4;
        BattlePawn pBVar5;
        BattleRule pBVar6;
        UI_Battle pUVar7;
        BattlePawn pBVar9;
        int iVar10;
        DamageStr GStack_598;
        DamageStr GStack_508;
        DamageStr local_168;
        DamageStr local_a8;
        AppliedSpellStr local_398;

        pBVar3 = BattlePartyManager.Instance;
        pBVar4 = pBVar3.GetUserParty();
        iVar2 = pBVar4.GetMemberCount(true, false);
        if ((0) < (iVar2))
        {
            iVar10 = 0;
            do
            {
                pBVar5 = pBVar4.GetMemberByIndex(iVar10, true, false);
                if ((0) < (pBVar5.MNAMJEADIGA.mShareDamageValue))
                {
                    local_a8 = new();
                    local_a8.mSourcePawnUID = this.GetUID();
                    local_a8.mSkillPawnUID = this.GetUID();
                    local_a8.mHitIndex = GIKPAEAMKNG;
                    local_a8.mSkillIndex = CGJMPPHBDIJ;
                    local_a8.mIsCoopAttack = KDODIOJICAM;
                    if (KDODIOJICAM)
                    {
                        pBVar6 = BattleRule.Instance;
                        iVar2 = pBVar6.GetCoopOverlapDamage();
                    }
                    else
                    {
                        iVar2 = pBVar5.MNAMJEADIGA.mShareDamageValue;
                    }
                    local_a8.mDamageValue = iVar2;
                    local_398 = pBVar5.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.SHARE_DAMAGE);
                    bVar1 = local_398.mSpellInfo.mTextShowTypeEnum_WhenDamageState;
                    var local_f0 = local_398;
                    pUVar7 = UI_Battle.Instance;
                    var local_3e0 = local_f0;
                    var auStack_4c0 = local_3e0.mSpellInfo;
                    var auStack_478 = local_a8;
                    GStack_508 = auStack_478;
                    pBVar9 = pBVar5;
                    pUVar7.ShowSpellTextByShowType(bVar1, pBVar5, auStack_4c0, iVar2, GStack_508);
                    pBVar5.ChangeBrightness();
                    pBVar5.PlayDamageEffect(local_a8);
                    break;
                }
                iVar10 = (iVar10) + (1);
            } while ((iVar10) < (iVar2));
        }
        pBVar3 = BattlePartyManager.Instance;
        pBVar4 = pBVar3.GetEnemyParty();
        iVar2 = pBVar4.GetMemberCount(true, false);
        if ((0) < (iVar2))
        {
            iVar10 = 0;
            do
            {
                pBVar5 = pBVar4.GetMemberByIndex(iVar10, true, false);
                if ((0) < (pBVar5.MNAMJEADIGA.mShareDamageValue))
                {
                    local_168 = new();
                    local_168.mSourcePawnUID = this.GetUID();
                    local_168.mSkillPawnUID = this.GetUID();
                    local_168.mHitIndex = GIKPAEAMKNG;
                    local_168.mSkillIndex = CGJMPPHBDIJ;
                    local_168.mIsCoopAttack = KDODIOJICAM;
                    if (KDODIOJICAM)
                    {
                        pBVar6 = BattleRule.Instance;
                        iVar2 = pBVar6.GetCoopOverlapDamage();
                    }
                    else
                    {
                        iVar2 = pBVar5.MNAMJEADIGA.mShareDamageValue;
                    }
                    local_168.mDamageValue = iVar2;
                    local_398 = pBVar5.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.SHARE_DAMAGE);
                    var local_1b0 = local_398;
                    var local_35e = local_398.mSpellInfo.mTextShowTypeEnum_WhenDamageState;
                    pUVar7 = UI_Battle.Instance;
                    var local_3e0 = local_1b0;
                    var auStack_550 = local_3e0.mSpellInfo;
                    var auStack_478 = local_168;
                    GStack_598 = auStack_478;
                    pBVar9 = pBVar5;
                    pUVar7.ShowSpellTextByShowType(local_35e, pBVar5, auStack_550, iVar2, GStack_598);
                    pBVar5.ChangeBrightness();
                    pBVar5.PlayDamageEffect(local_168);
                    break;
                }
                iVar10 = (iVar10) + (1);
            } while ((iVar10) < (iVar2));
        }
        pBVar3 = BattlePartyManager.Instance;
        if ((pBVar3) != (null))
        {
            pBVar3.HideAllShareDamageLine();
            return;
        }
    }

    public IEnumerator ChangePositionDirection(DamageStr damage)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        BattlePawn KJAFIIFBGBB = null;

        int iVar1;
        EPAWN_ANIMATION_TYPE GVar2;
        int iVar3;
        BattlePartyManager this_00;
        BattlePawn this_01;
        IEnumerator routine;
        BattlePawn this_02;
        DamageStr GStack_e0;
        DamageStr auStack_98;

        while (true)
        {
            this_02 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                this_01 = KJAFIIFBGBB;
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                this_00 = BattlePartyManager.Instance;
                this_01 = this_00.GetPawnByUID(damage.mSourcePawnUID, true);
                KJAFIIFBGBB = this_01;
            }
            GVar2 = this_01.GetCurrentPlayAnimationTypeEnum();
            if (GVar2 != EPAWN_ANIMATION_TYPE.STAND)
            {
                if ((KJAFIIFBGBB.AGIGKBCNFEH) != EBATTLE_PAWN_STATE.MOVE_FLY_CHANGE_POSTION)
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            iVar1 = damage.mSourcePawnUID;
            iVar3 = this_02.GetUID();
            if ((iVar1) == (iVar3))
            {
                auStack_98 = damage;
                GStack_e0 = auStack_98;
                routine = this_02.GotoState(GameDefine.EBATTLE_PAWN_STATE.MOVE_FLY_CHANGE_POSTION, GStack_e0);
                this_02.StartCoroutine(routine);
            }
            else
            {
                this_02.SetStandPosition(this_02.FLMOMBNOFBN);
                this_02.SetCurrentPosition(this_02.FLMOMBNOFBN);
                this_02.ChangeMyStandTile(this_02.OHGNJPIAOCK);
                this_02.NotifyEnd_DamageAction_ForceMove((damage.mIsFinalHit) != (false));
            }
            if ((this_02) != (null))
            {
                this_02.StopCoroutine("ChangePositionDirection");
                yield break;
            }
        }
    }

    public void DoAnimEvent_HideEnd()
    {
        ScreenDirectionManager this_00;

        this_00 = ScreenDirectionManager.Instance;
        this_00.EndHideSkillTargets();
        return;
    }

    public void DoAnimEvent_HideStart()
    {
        bool bVar1;
        int iVar2;
        List<int> this_00;
        ScreenDirectionManager this_01;
        int index;
        BattlePawnSkillStr GStack_108;

        GStack_108 = this.GetNormalSkill(this.MGJLADPGLFP, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        this_00 = new();
        if ((GStack_108.mWaitingCoolTime_Origin) < (1))
        {
            this_00.Add(this.BKMHMGGJMHI);
            if ((1) < (GStack_108.mTargetCount))
            {
                index = 0;
                while (true)
                {
                    iVar2 = this.DMLNBJEIOFG.Count;
                    if ((iVar2) <= (index))
                    {
                        break;
                    }
                    iVar2 = this.DMLNBJEIOFG[index];
                    bVar1 = this_00.Contains(iVar2);
                    if (!(bVar1))
                    {
                        iVar2 = this.DMLNBJEIOFG[index];
                        this_00.Add(iVar2);
                    }
                    index = (index) + (1);
                }
            }
        }
        else
        {
            this_00 = this.GetTargetListInWarningTile();
        }
        this_01 = ScreenDirectionManager.Instance;
        iVar2 = this.GetUID();
        this_01.StartScreenDirection(iVar2, this_00, this.DMLNBJEIOFG, GameDefine.ESCREEN_DIRECTION_TYPE.HIDE);
        return;
    }

    public int GetAllAttackRangeEffectCountByDistance()
    {
        return this.ICNMLCPMIOL;
    }

    public List<int> GetAppliedSpellListBySpellType(ESPELL_TYPE CHIBKDCMKAF, int IKNPJEDDCOB, bool MKFDCBAECDH)
    {
        int uVar2;
        int uVar3;
        int iVar4;
        List<int> this_00;
        List<int> this_01;
        int[] lVar10;
        IDictionary<int, AppliedSpellStr> pIVar18;
        int index;
        AppliedSpellStr auStack_218;

        this_00 = new();
        pIVar18 = this.JJOEMLCGIMD;
        var plVar6 = pIVar18.Keys;
        uVar2 = plVar6.Count;
        lVar10 = new int[uVar2];
        pIVar18 = this.JJOEMLCGIMD;
        plVar6 = pIVar18.Keys;
        plVar6.CopyTo(lVar10, 0);
        this_01 = new();
        uVar3 = 0;
        while (true)
        {
            if ((lVar10.Length) <= (uVar3))
            {
                break;
            }
            this_01.Add(lVar10[uVar3]);
            uVar3 = (uVar3) + (1);
        }
        if (MKFDCBAECDH)
        {
            this_01.Sort((OAOFHECPFFP, MMPNOKBLHED) =>
            {
                int iVar1;
                int iStack_14;
                iStack_14 = MMPNOKBLHED;
                iVar1 = Inlined.FUN_024e6118(iStack_14, OAOFHECPFFP);
                return iVar1;
            });
        }
        else
        {
            this_01.Sort((OAOFHECPFFP, MMPNOKBLHED) =>
            {
                int iVar1;
                int iStack_14;
                iStack_14 = OAOFHECPFFP;
                iVar1 = Inlined.FUN_024e6118(iStack_14, MMPNOKBLHED);
                return iVar1;
            });
        }
        
        index = 0;
        do
        {
            iVar4 = this_01.Count;
            if ((iVar4) <= (index))
            {
                return this_00;
            }
            iVar4 = this_00.Count;
            if ((IKNPJEDDCOB) <= (iVar4))
            {
                return this_00;
            }
            pIVar18 = this.JJOEMLCGIMD;
            uVar3 = this_01[index];
            auStack_218 = pIVar18[uVar3];
            if ((auStack_218.mSpellInfo.mKeepTurn) < (100))
            {
                pIVar18 = this.JJOEMLCGIMD;
                uVar3 = this_01[index];
                auStack_218 = pIVar18[uVar3];
                if ((auStack_218.mSpellInfo.mTypeEnum) == (CHIBKDCMKAF))
                {
                    iVar4 = this_01[index];
                    this_00.Add(iVar4);
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public List<int> GetDamagedTargetUID_EachTurn()
    {
        return this.NNAHCJADDMG.mDamagedTargetUIDList;
    }

    public int GetTotalDamage_CurrentTurn()
    {
        return this.NNAHCJADDMG.mTotalDamage;
    }

    public void GotoState_CoopReturnToPosImmediately()
    {
        int iVar1;
        IEnumerator routine;
        BattleRule pBVar2;
        DamageStr GStack_78;

        GStack_78 = new();
        routine = this.GotoState(GameDefine.EBATTLE_PAWN_STATE.STAND, GStack_78);
        this.StartCoroutine(routine);
        this.SetCurrentPosition(this.FNDIKFBAFNO);
        pBVar2 = BattleRule.Instance;
        iVar1 = this.GetUID();
        pBVar2.NotifyMoveEnd_SourcePawn(iVar1);
        this.CJIENGEGLPA = false;
        pBVar2 = BattleRule.Instance;
        iVar1 = this.GetUID();
        pBVar2.NotifyActiveSkillAttackerActionEnd(iVar1);
        return;
    }

    public Vector2 GetRevivalPosition(AppliedSpellStr JKAPBKMDFHI, bool GAMBFDGEBBO)
    {
        GameDefine.ESTAGE_TYPE GVar2;
        GameInfo pGVar3;
        GameInfo this_00;
        AppliedSpellStr pGVar4;
        Vector2 VVar5;
        StageStr GStack_148;

        pGVar3 = GameInfo.Instance;
        pGVar4 = new();
        GVar2 = pGVar3.GetStageType();
        if (GVar2 == ESTAGE_TYPE.GUILD_WAR_BOSS)
        {
            VVar5 = this.GetRevivalPosition_GuildWarBoss(pGVar4, false);
            return VVar5;
        }
        pGVar3 = GameInfo.Instance;
        GVar2 = pGVar3.GetStageType();
        if (GVar2 == ESTAGE_TYPE.WORLD_BOSS)
        {
            this_00 = GameInfo.Instance;
            GStack_148 = this_00.CurrentStage;
            if ((GStack_148.mIsMoveLock) != (false))
            {
                VVar5 = this.GetRevivalPosition_WorldBoss(pGVar4, false);
                return VVar5;
            }
        }
        else
        {
            pGVar3 = GameInfo.Instance;
            GVar2 = pGVar3.GetStageType();
            if (GVar2 != ESTAGE_TYPE.WORLD_BOSS_ATTACK)
            {
                VVar5 = GetRevivalPosition_Default(JKAPBKMDFHI, GAMBFDGEBBO);
                return VVar5;
            }
            this_00 = GameInfo.Instance;
            GStack_148 = this_00.CurrentStage;
            if ((GStack_148.mIsMoveLock) != (false))
            {
                VVar5 = this.GetRevivalPosition_WorldBossAttack(pGVar4, false);
                return VVar5;
            }
        }
        VVar5 = GetRevivalPosition_Default(JKAPBKMDFHI, GAMBFDGEBBO);
        return VVar5;
    }

    public void GotoState_Die()
    {
        int LAGADCPBHJG;
        UI_Battle this_00;
        BattlePartyManager this_01;
        IEnumerator routine;
        BattlePawn method_00;
        BattleParty this_02;
        DamageStr GStack_78;

        if ((this.BOHHNKHIOPB) != (false))
        {
            return;
        }
        if ((this.NNAHCJADDMG.mIsActivePowerHit) != (false))
        {
            this_00 = UI_Battle.Instance;
            this_00.DoStrike(false, false);
        }
        this_02 = this.NANFFHOGDFA;
        this.ALFLBKBBMEO = -(1);
        this.NMINJKNFJOH = false;
        this.BOHHNKHIOPB = true;
        LAGADCPBHJG = this.GetUID();
        this_02.NotifyDieImmediate(LAGADCPBHJG);
        this_01 = BattlePartyManager.Instance;
        method_00 = this;
        this_01.IncreaseTotalEnemyKillCount(this);
        this.RemoveBlankTileAll();
        this.RemoveSpellAll(true, GameDefine.ESPELL_TYPE.CAN_NOT_REVIVAL);
        GStack_78 = new();
        routine = this.GotoState(GameDefine.EBATTLE_PAWN_STATE.DIE, GStack_78);
        this.StartCoroutine(routine);
        return;
    }

    public void GotoState_MoveRunToTarget()
    {
        IEnumerator routine;
        DamageStr GStack_68;

        GStack_68 = new();
        routine = this.GotoState(GameDefine.EBATTLE_PAWN_STATE.MOVE_RUN_TO_TARGET, GStack_68);
        this.StartCoroutine(routine);
        return;
    }

    public void HideWaitingCoolSkillCancelInfo(bool IPFFOHEHMMM)
    {
        BattleRule this_00;
        UI_Battle this_01;
        bool FPONBGBKPFM;

        if ((this.EKDEBKFFKGF) != (0))
        {
            if (IPFFOHEHMMM)
            {
                this.TryTwoBossCoopAnimationCancel();
                this.CancelWaitingCoolSkill();
                this.LAPHLPPJJAC = false;
                this_00 = BattleRule.Instance;
                this_00.AddChargingCanceledPawn(this.CNAIDFPLCIP);
                this_01 = UI_Battle.Instance;
                FPONBGBKPFM = true;
            }
            else
            {
                this_01 = UI_Battle.Instance;
                FPONBGBKPFM = false;
            }
            this_01.HideWaitingCoolSkillCancelHP(FPONBGBKPFM);
            this.INLCPNGDENN = 0;
            this.EKDEBKFFKGF = 0;
            this.CNFKNGGHJAB = 0;
        }
        return;
    }

    public bool IsAppliedSpellAnimationType(GameDefine.ESPELL_ANIMATION_TYPE HNFBMJKIFBO)
    {
        bool uVar6;
        IDictionary<int, AppliedSpellStr> pIVar10;

        pIVar10 = this.JJOEMLCGIMD;
        var plVar2 = pIVar10.GetEnumerator();
        do
        {
            uVar6 = plVar2.MoveNext();
            if (!uVar6)
            {
                return false;
            }
            var auStack_3c0 = plVar2.Current;
            var auStack_200 = auStack_3c0;
            var auStack_578 = auStack_200.Value;
            if ((auStack_578.mResourceTable.mAnimationTypeEnum) == (HNFBMJKIFBO))
            {
                return true;
            }
        } while (true);
    }

    public bool IsMutation()
    {
        int iVar1;
        TableManager this_00;
        GameTableDataStr GVar2;

        iVar1 = this.PPBLMDNHDHG;
        this_00 = TableManager.Instance;
        GVar2 = this_00.GetGameInfo(0x927c8, 0);
        return (iVar1) == (GVar2.mValue01);
    }

    public bool IsNeedMoveForActiveSkill(GameDefine.ESKILL_REACH_TYPE KAHOOEJKHGC)
    {
        Vector2 VVar1;
        bool bVar2;
        int iVar3;
        BattlePartyManager this_00;
        BattlePawn EDCIMDLOCGM;
        BattlePawn PCOADJCPOEN;
        float fVar4;
        Vector2 uVar5;
        Vector2 uVar6;
        float fVar10;
        float fVar11;
        float fVar12;
        Vector3 VVar13;
        Vector3 b;
        Vector2 local_68;
        Vector2 local_58;

        if ((this.BKMHMGGJMHI) < (1))
        {
            VVar1 = this.JBMHLKKICAG;
            local_68 = new(-1, -1);
            bVar2 = VVar1 == local_68;
            if (bVar2)
            {
                return false;
            }
            if ((this.BKMHMGGJMHI) < (1))
            {
                fVar4 = this.JBMHLKKICAG.x;
                if ((fVar4) < (0.0f))
                {
                    return false;
                }
                if (KAHOOEJKHGC != (GameDefine.ESKILL_REACH_TYPE.CLOSE))
                {
                    return false;
                }
                if ((this.JBMHLKKICAG.y) < (0.0f))
                {
                    return false;
                }
                fVar11 = this.LGJNABFPJOO.x;
                fVar10 = this.LGJNABFPJOO.y;
                if ((Mathf.Abs((fVar11) - (fVar4))) <= (1.0f))
                {
                    fVar4 = this.JBMHLKKICAG.y;
                    if ((Mathf.Abs((fVar10) - (fVar4))) <= (1.0f))
                    {
                        return false;
                    }
                }
                VVar1 = this.JBMHLKKICAG;
                VVar13 = BattleUtility.ConvertTileToWorldPos(VVar1);
                fVar4 = VVar13.z;
                uVar5 = new(VVar13.x, VVar13.y);
                VVar13 = BattleUtility.ConvertTileToWorldPos(this.LGJNABFPJOO);
                fVar10 = VVar13.z;
                uVar6 = new(VVar13.x, VVar13.y);
                VVar13.z = fVar4;
                VVar13.x = uVar5.x;
                VVar13.y = uVar5.y;
                b.z = fVar10;
                b.x = uVar6.x;
                b.y = uVar6.y;
                fVar4 = Vector3.Distance(VVar13, b);
                if ((fVar4) <= (1.2))
                {
                    return false;
                }
                return true;
            }
        }
        this_00 = BattlePartyManager.Instance;
        EDCIMDLOCGM = this_00.GetPawnByUID(this.BKMHMGGJMHI, false);
        bVar2 = EDCIMDLOCGM == null;
        if (bVar2)
        {
            return false;
        }
        if (KAHOOEJKHGC != (GameDefine.ESKILL_REACH_TYPE.CLOSE))
        {
            return false;
        }
        //Vector3.zero;
        local_58 = new(-1, -1);
        iVar3 = EDCIMDLOCGM.HDGPMPMHMDM.Count;
        if ((iVar3) < (2))
        {
            VVar13 = EDCIMDLOCGM.GetCurrentPosition();
            local_58 = BattleUtility.ConvertWorldPosToTile(VVar13);
            VVar13 = EDCIMDLOCGM.GetCurrentPosition();
            fVar4 = VVar13.z;
            uVar5 = new(VVar13.x, VVar13.y);
        }
        else
        {
            PCOADJCPOEN = this.GetBattlePawnReference();
            local_58 = BattleUtility.GetClosestTargetTile(PCOADJCPOEN, EDCIMDLOCGM);
            VVar13 = BattleUtility.ConvertTileToWorldPos(local_58);
            fVar4 = VVar13.z;
            uVar5 = new(VVar13.x, VVar13.y);
        }
        fVar12 = this.LGJNABFPJOO.x;
        fVar11 = this.LGJNABFPJOO.y;
        fVar10 = local_58.x;
        if ((Mathf.Abs((fVar12) - (fVar10))) <= (1.0f))
        {
            fVar10 = local_58.y;
            if ((Mathf.Abs((fVar11) - (fVar10))) <= (1.0f))
            {
                return false;
            }
        }
        VVar1 = this.LGJNABFPJOO;
        VVar13 = BattleUtility.ConvertTileToWorldPos(VVar1);
        fVar10 = VVar13.z;
        uVar6 = new(VVar13.x, VVar13.y);
        VVar13.z = fVar4;
        VVar13.x = uVar5.x;
        VVar13.y = uVar5.y;
        b.z = fVar10;
        b.x = uVar6.x;
        b.y = uVar6.y;
        fVar4 = Vector3.Distance(VVar13, b);
        if ((fVar4) <= (1.2f))
        {
            return false;
        }
        return true;
    }

    public bool IsNeedMoveForReturnToPos(Vector3 BBDGAEMODGM, bool GKMFEGNBPBF)
    {
        Vector3 VVar4;
        Vector3 a;
        Vector3 b;
        BattlePawnSkillStr GStack_f8;
        float fVar1;

        a.z = BBDGAEMODGM.z;
        a.x = BBDGAEMODGM.x;
        GStack_f8 = GetNormalSkill(MGJLADPGLFP, ESKILL_DIVIDE_TYPE.ACTIVE);
        if ((this.AHNIGPPJMFD != EMOVE_TYPE.FIXED_GIMMICK && this.AHNIGPPJMFD != EMOVE_TYPE.FIXED) && 
            ((GKMFEGNBPBF) || GStack_f8.mReachTypeEnum == ESKILL_REACH_TYPE.CLOSE || GStack_f8.mReachTypeEnum == ESKILL_REACH_TYPE.FA_RUN_CLOSE || GStack_f8.mReachTypeEnum == ESKILL_REACH_TYPE.FA_TELEPORT_CLOSE))
        {
            VVar4 = this.GetCurrentPosition();
            a.y = 0.0f;
            b.y = 0.0f;
            b.x = VVar4.x;
            b.z = VVar4.z;
            fVar1 = Vector3.Distance(a, b);
            if ((0.2) < (fVar1))
            {
                return true;
            }
        }
        return false;
    }

    public bool IsRealDead()
    {
        return this.BOHHNKHIOPB;
    }

    public void NotifyAttackActionAllEnd()
    {
        bool bVar1;
        int iVar2;
        EBATTLE_RULE_STATE BVar3;
        int iVar4;
        int LAGADCPBHJG;
        int CGJMPPHBDIJ;
        BattlePartyManager pBVar5;
        BattleRule pBVar6;
        List<BattlePawn> this_00;
        BattlePawn this_01;
        ScreenDirectionManager this_02;
        List<Projectile> this_03;
        int index;

        if ((this.NNAHCJADDMG.mIsDoingAttack) != (false))
        {
            return;
        }
        if ((this.NNAHCJADDMG.mIsForceMove) != (false))
        {
            return;
        }
        this_03 = this.NNAHCJADDMG.mFireProjectileList;
        iVar2 = this_03.Count;
        if ((0) < (iVar2))
        {
            return;
        }
        if ((this.NNAHCJADDMG.mIsDoingDelayDamage) != (false))
        {
            return;
        }
        pBVar5 = BattlePartyManager.Instance;
        iVar2 = this.NJOPLFPJECE.GetUID();
        bVar1 = pBVar5.IsEnableTurnParty(iVar2);
        if (bVar1)
        {
            pBVar6 = BattleRule.Instance;
            iVar2 = pBVar6.GetSourcePawnUID();
            iVar4 = this.GetUID();
            if ((iVar2) != (iVar4))
            {
                this.NMBBDDEMAEI = false;
                return;
            }
            pBVar6 = BattleRule.Instance;
            LAGADCPBHJG = this.GetUID();
            CGJMPPHBDIJ = this.GetCurrentActiveSkillIndexInAllSkill();
            pBVar6.NotifyUsedActiveSkill(LAGADCPBHJG, CGJMPPHBDIJ);
            iVar2 = this.GetCurrentActiveSkillIndexInAllSkill();
            this.ResetOriginNormalSkillCurrentCoolTime(iVar2);
            pBVar5 = BattlePartyManager.Instance;
            this_00 = pBVar5.GetCurrentRoundAllPawnList(false);
            index = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                this_01 = this_00[index];
                bVar1 = this_01 != null;
                if (bVar1)
                {
                    this_01.ApplyNormalSkillCurrentCoolTime_ByReset();
                }
                index = (index) + (1);
            }
        }
        else
        {
            pBVar6 = BattleRule.Instance;
            BVar3 = pBVar6.CurrentState;
            if ((BVar3) == (BattleRule.EBATTLE_RULE_STATE.AttackerAction))
            {
                pBVar6 = BattleRule.Instance;
                iVar2 = pBVar6.GetSourcePawnUID();
                iVar4 = this.GetUID();
                if ((iVar2) == (iVar4))
                {
                    pBVar6 = BattleRule.Instance;
                    iVar2 = pBVar6.GetSourcePawnUID();
                    iVar4 = this.GetUID();
                    if ((iVar2) != (iVar4))
                    {
                        this.NMBBDDEMAEI = false;
                        return;
                    }
                    pBVar6 = BattleRule.Instance;
                    LAGADCPBHJG = this.GetUID();
                    CGJMPPHBDIJ = this.GetCurrentActiveSkillIndexInAllSkill();
                    pBVar6.NotifyUsedActiveSkill(LAGADCPBHJG, CGJMPPHBDIJ);
                    iVar2 = this.GetCurrentActiveSkillIndexInAllSkill();
                    this.ResetOriginNormalSkillCurrentCoolTime(iVar2);
                    pBVar5 = BattlePartyManager.Instance;
                    this_00 = pBVar5.GetCurrentRoundAllPawnList(false);
                    index = 0;
                    while (true)
                    {
                        iVar2 = this_00.Count;
                        if ((iVar2) <= (index))
                        {
                            break;
                        }
                        this_01 = this_00[index];
                        bVar1 = this_01 != null;
                        if (bVar1)
                        {
                            this_01.ApplyNormalSkillCurrentCoolTime_ByReset();
                        }
                        index = (index) + (1);
                    }
                    pBVar6 = BattleRule.Instance;
                    iVar2 = this.GetUID();
                    pBVar6.NotifyActiveSkillAttackerActionEnd(iVar2);
                    this_02 = ScreenDirectionManager.Instance;
                    this_02.EndScreenDirectionAll();
                    this.NMBBDDEMAEI = false;
                    return;
                }
            }
            pBVar6 = BattleRule.Instance;
            iVar2 = this.GetUID();
            pBVar6.NotifyCounterAttackerActionEnd(iVar2);
            pBVar6 = BattleRule.Instance;
            bVar1 = pBVar6.IsDoingPassiveSkill_UseActiveSkill();
            if (!(bVar1))
            {
                this.NMBBDDEMAEI = false;
                return;
            }
        }
        pBVar6 = BattleRule.Instance;
        iVar2 = this.GetUID();
        pBVar6.NotifyActiveSkillAttackerActionEnd(iVar2);
        this_02 = ScreenDirectionManager.Instance;
        this_02.EndScreenDirectionAll();
        this.NMBBDDEMAEI = false;
        return;
    }

    public void NotifyDamageActionAllEnd(bool EDIFHAKIJBE, bool KHMDKDOIOIG, bool MGMDGFAMAKF)
    {
        bool bVar2;
        int iVar3;
        BattleRule pBVar4;
        BattlePartyManager this_00;

        if ((((EDIFHAKIJBE) && ((this.HGFMODNPJIB.mFreezeCount) < (1))) && ((this.HGFMODNPJIB.mStunCount) < (1))) && (((this.HGFMODNPJIB.mIsDamageAction) == (false)) && ((this.HGFMODNPJIB.mIsForceMove) == (false))))
        {
            if ((this.HGFMODNPJIB.mIsDie) == (false))
            {
                if ((this.HGFMODNPJIB.mIsKeepDamage) != (false))
                {
                    pBVar4 = BattleRule.Instance;
                    iVar3 = this.GetUID();
                    pBVar4.NotifyKeepDamageEnd(iVar3);
                }
                if ((this.HGFMODNPJIB.mIsBombDamage) != (false))
                {
                    pBVar4 = BattleRule.Instance;
                    pBVar4.NotifyActionEnd_ReduceSpellKeepTurn(this);
                }
                this_00 = BattlePartyManager.Instance;
                iVar3 = this.NJOPLFPJECE.GetUID();
                bVar2 = this_00.IsEnableTurnParty(iVar3);
                if (bVar2)
                {
                    pBVar4 = BattleRule.Instance;
                    iVar3 = this.GetUID();
                    pBVar4.NotifyCounterAttackTargetActionEnd(iVar3);
                    pBVar4 = BattleRule.Instance;
                    bVar2 = pBVar4.IsDoingPassiveSkill_UseActiveSkill();
                    if (!(bVar2))
                    {
                        return;
                    }
                }
                pBVar4 = BattleRule.Instance;
                iVar3 = this.GetUID();
                pBVar4.NotifyActiveSkillDamageTargetActionEnd(iVar3);
                return;
            }
            if ((!(MGMDGFAMAKF)) || (KHMDKDOIOIG))
            {
                this.GotoState_Die();
                return;
            }
        }
        return;
    }

    public void NotifyDieOtherPawn(int MMPIPPCHNLP)
    {
        bool bVar1;
        int iVar2;
        List<int> this_00;
        bool uVar8;
        int index;
        IDictionary<int, AppliedSpellStr> pIVar12;
        AppliedSpellStr auStack_598;
        KeyValuePair<int, AppliedSpellStr> auStack_3e0;
        KeyValuePair<int, AppliedSpellStr> auStack_220;

        pIVar12 = this.JJOEMLCGIMD;
        var plVar4 = pIVar12.GetEnumerator();
        this_00 = new();
    LAB_016cfb18:
        do
        {
            do
            {
                uVar8 = plVar4.MoveNext();
                if (!uVar8)
                {
                    index = 0;
                    while (true)
                    {
                        iVar2 = this_00.Count;
                        if ((iVar2) <= (index))
                        {
                            break;
                        }
                        iVar2 = this_00[index];
                        this.RemoveAppliedSpellByUID(iVar2);
                        index = (index) + (1);
                    }
                    return;
                }
                auStack_3e0 = plVar4.Current;
                auStack_220 = auStack_3e0;
                auStack_598 = auStack_220.Value;
            } while ((auStack_598.mSpellInfo.mRemoveTypeEnum) != ESPELL_REMOVE_TYPE.BASE_SOURCE_PAWN_DIE);
            auStack_3e0 = plVar4.Current;
            auStack_220 = auStack_3e0;
            auStack_598 = auStack_220.Value;
            if ((auStack_598.mSourcePawnList) == (null))
            {
                auStack_3e0 = plVar4.Current;
                auStack_220 = auStack_3e0;
                auStack_598 = auStack_220.Value;
                if ((auStack_598.mSourcePawnUID) != (MMPIPPCHNLP))
                {
                    goto LAB_016cfb18;
                }
                auStack_3e0 = plVar4.Current;
                auStack_220 = auStack_3e0;
                iVar2 = auStack_220.Key;
                this_00.Add(iVar2);
                goto LAB_016cfb18;
            }
            auStack_3e0 = plVar4.Current;
            auStack_220 = auStack_3e0;
            auStack_598 = auStack_220.Value;
            bVar1 = auStack_598.mSourcePawnList.Contains(MMPIPPCHNLP);
            if (bVar1)
            {
                auStack_3e0 = plVar4.Current;
                auStack_220 = auStack_3e0;
                auStack_598 = auStack_220.Value;
                auStack_598.mSourcePawnList.Remove(MMPIPPCHNLP);
            }
            auStack_3e0 = plVar4.Current;
            auStack_220 = auStack_3e0;
            auStack_598 = auStack_220.Value;
            iVar2 = auStack_598.mSourcePawnList.Count;
        } while ((0) < (iVar2));
        auStack_3e0 = plVar4.Current;
        auStack_220 = auStack_3e0;
        iVar2 = auStack_220.Key;
        this_00.Add(iVar2);
        goto LAB_016cfb18;
    }

    public void NotifyEnd_DamageAction_ForceMove(bool EDIFHAKIJBE)
    { 
        if ((this.HGFMODNPJIB.mIsForceMove) != (false))
        {
            this.HGFMODNPJIB.mIsForceMove = false;
            this.NotifyDamageActionAllEnd(EDIFHAKIJBE, false, false);
            return;
        }
        return;
    }

    public void OnNotifyBeginPawnState(EBATTLE_PAWN_STATE IKGONAGAGMB)
    {
        bool bVar1;
        CustomPawnStateData pGVar2;
        BattleRule this_00;
        CharacterDataExtend x;

        x = this.OMBLHLAIHNM;
        bVar1 = x == null;
        if (!(bVar1))
        {
            pGVar2 = this.OMBLHLAIHNM.GetCustomPawnStateData(IKGONAGAGMB);
            if (((pGVar2) != (null)) && ((0.0f) < (pGVar2.mBattleRuleWaitTime)))
            {
                this_00 = BattleRule.Instance;
                this_00.SetStateWaitTime(pGVar2.mBattleRuleWaitTime);
                return;
            }
        }
        return;
    }

    public void PlayStandAnimationFromDamageState()
    {
        bool bVar1;
        EPAWN_ANIMATION_TYPE JCNKPBENKJK;

        this.IKPECOHMICK = false;
        if ((this.GBJHNKMFHOE) == (false))
        {
            bVar1 = this.IsAppliedSpell_NotAction();
            if (!(bVar1))
            {
                this.GotoState_Stand(false);
                return;
            }
            bVar1 = this.IsAppliedSpellAnimationType(GameDefine.ESPELL_ANIMATION_TYPE.FREEZE_ANIMATION);
            if (bVar1)
            {
                bVar1 = this.IsPlayingAnimation(GameDefine.EPAWN_ANIMATION_TYPE.FREEZE);
                if (bVar1)
                {
                    return;
                }
                JCNKPBENKJK = GameDefine.EPAWN_ANIMATION_TYPE.FREEZE;
            }
            else
            {
                bVar1 = this.IsAppliedSpellAnimationType(GameDefine.ESPELL_ANIMATION_TYPE.STUN_ANIMTION);
                if (!(bVar1))
                {
                    return;
                }
                bVar1 = this.IsPlayingAnimation(GameDefine.EPAWN_ANIMATION_TYPE.STUN);
                if (bVar1)
                {
                    return;
                }
                JCNKPBENKJK = GameDefine.EPAWN_ANIMATION_TYPE.STUN;
            }
            bVar1 = false;
        }
        else
        {
            JCNKPBENKJK = GameDefine.EPAWN_ANIMATION_TYPE.DAMAGE_DIRECTION;
            bVar1 = true;
        }
        this.PlayAnimationByName(JCNKPBENKJK, bVar1, 0, 0.0f);
        return;
    }

    public void RemoveAppliedSpell_LimitKeepTurn(ESPELL_TYPE EDPEGBDNMFK)
    {
        int iVar1;
        List<int> this_00;
        bool uVar7;
        int index;
        IDictionary<int, AppliedSpellStr> pIVar11;

        pIVar11 = this.JJOEMLCGIMD;
        var plVar3 = pIVar11.GetEnumerator();
        this_00 = new();

        do
        {
            uVar7 = plVar3.MoveNext();
            if (!uVar7)
            {
                index = 0;
                while (true)
                {
                    iVar1 = this_00.Count;
                    if ((iVar1) <= (index))
                    {
                        break;
                    }
                    iVar1 = this_00[index];
                    this.RemoveAppliedSpellByUID(iVar1);
                    index = (index) + (1);
                }
                return;
            }
            var auStack_3e0 = plVar3.Current;
            var auStack_220 = auStack_3e0;
            var auStack_598 = auStack_220.Value;
            if (EDPEGBDNMFK != ESPELL_TYPE.NONE)
            {
                if ((auStack_598.mSpellInfo.mTypeEnum) != EDPEGBDNMFK)
                {
                    auStack_3e0 = plVar3.Current;
                    auStack_220 = auStack_3e0;
                    auStack_598 = auStack_220.Value;
                    if ((auStack_598.mSpellInfo.mKeepTurn) < (100))
                    {
                        auStack_3e0 = plVar3.Current;
                        auStack_220 = auStack_3e0;
                        iVar1 = auStack_220.Key;
                        this_00.Add(iVar1);
                    }
                }
            } 
            else
            {
                auStack_3e0 = plVar3.Current;
                auStack_220 = auStack_3e0;
                auStack_598 = auStack_220.Value;
                if ((auStack_598.mSpellInfo.mKeepTurn) < (100))
                {
                    auStack_3e0 = plVar3.Current;
                    auStack_220 = auStack_3e0;
                    iVar1 = auStack_220.Key;
                    this_00.Add(iVar1);
                }
            }
        } while (true);
    }

    public void RemoveBlankTilePos(Vector2 COCDDHKLANB)
    {
        bool bVar1;
        int iVar2;
        List<Vector2> this_00;
        Stage this_01;
        int index;
        EffectData[] pEVar5;
        BlankTileInfo BVar6;
        Vector2 item;
        BlankTileInfo local_60;

        local_60 = new();
        index = 0;
        while (true)
        {
            iVar2 = this.GAAKJNLIGHF.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            local_60 = this.GAAKJNLIGHF[index];
            bVar1 = Inlined.FUN_031e904c(local_60.mVecBlankTile, COCDDHKLANB);
            if (bVar1)
            {
                break;
            }
            index = (index) + (1);
        }
        this_00 = new();
        item = Vector2.zero;
        this_00.Add(item);
        this_01 = Stage.Instance;
        BVar6 = this.GAAKJNLIGHF[index];
        this_01.SetCurrentMapTile(BVar6.mVecBlankTile, this_00, 0);
        pEVar5 = this.AJEMMEHIELC;
        BVar6 = this.GAAKJNLIGHF[index];
        if ((BVar6.nEffectIndex) < (pEVar5.Length))
        {
            pEVar5[BVar6.nEffectIndex].Stop(false);
            pEVar5 = this.OMJMKIBGEIF;
            BVar6 = this.GAAKJNLIGHF[index];
            if ((BVar6.nEffectIndex) < (pEVar5.Length))
            {
                pEVar5[BVar6.nEffectIndex].Play(1.0f, Vector3.zero, false, null);
                if ((this.GAAKJNLIGHF) != (null))
                {
                    this.GAAKJNLIGHF.RemoveAt(index);
                    return;
                }
            }
        }
    }

    public void Reset_AttackInfo()
    {
        Inlined.FUN_01df8d68(ref this.HBMPLFNKPJN);
        Inlined.FUN_01df8e60(ref this.NNAHCJADDMG);
        return;
    }

    public void Reset_DamageInfo()
    {
        Inlined.FUN_01df8f40(ref this.MNAMJEADIGA);
        Inlined.FUN_01df8fe4(ref this.HGFMODNPJIB);
        return;
    }

    public void ResetMutation()
    {
        int LAGADCPBHJG;
        BattlePartyManager this_00;

        if ((this.PEFNAJAEHKP) == (false))
        {
            return;
        }
        this.PEFNAJAEHKP = false;
        this_00 = BattlePartyManager.Instance;
        LAGADCPBHJG = this.GetUID();
        this_00.ResetMutation(LAGADCPBHJG);
        return;
    }

    public void ResetSkillEnd_ByAniEvent()
    {
        this.HNPPEIEFIBP = false;
        return;
    }

    public void SetShouldResetMutation(bool EEJIDLNCPKM)
    {
        this.PEFNAJAEHKP = EEJIDLNCPKM;
        return;
    }

    public void TryTwoBossCoopAnimationPlay(bool DKKKOBCCBHJ)
    {
        bool bVar1;
        BattlePawn pBVar2;
        BattlePartyManager this_00;
        IEnumerator routine;
        BattlePawnSkillStr GStack_180;
        BattlePawnSkillStr GStack_d8;
        DamageStr GStack_180_dmg;

        GStack_d8 = new();
        if ((this.LKDCBGNAKFA) != (0))
        {
            GStack_180 = this.GetNormalSkill(this.MGJLADPGLFP, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            GStack_d8 = GStack_180;
            bVar1 = IsHaveSpell(GStack_d8, GameDefine.ESPELL_TYPE.TWO_BOSS_COOP_ANIMATION_PLAY);
            if (bVar1)
            {
                this_00 = BattlePartyManager.Instance;
                pBVar2 = this_00.GetPawnByUID(this.LKDCBGNAKFA, false);
                if (DKKKOBCCBHJ)
                {
                    pBVar2.MGMFIFBCCOB = true;
                    GStack_180_dmg = new();
                    routine = pBVar2.GotoState(GameDefine.EBATTLE_PAWN_STATE.PREPARE_COOP_WAIT_SKILL, GStack_180_dmg);
                    pBVar2.StartCoroutine(routine);
                }
                else
                {
                    pBVar2.GotoState_CoopWaitAttack();
                }
            }
        }
        return;
    }

    public void ApplyDamageEvent(bool FFAOHBLHMNE, int JAGFKANNONE, int JHOONLLHJBJ)
    {
        bool bVar1;
        BattlePawnResource pBVar2;
        BattlePawn pBVar3;
        BattlePartyManager pBVar4;
        int CGJMPPHBDIJ;

        if (FFAOHBLHMNE)
        {
            if ((this.CJIENGEGLPA) == (false))
            {
                pBVar2 = this.GetResourceInfo();
                pBVar3 = this.GetBattlePawnReference();
                bVar1 = pBVar2.IsAvailableProjectile(pBVar3, this.MGJLADPGLFP, (this.FEHBLIEOIKF) + (1));
                if (bVar1)
                {
                    if ((JHOONLLHJBJ) < (0))
                    {
                        JHOONLLHJBJ = (this.FEHBLIEOIKF) + (1);
                    }
                    bVar1 = true;
                    this.FEHBLIEOIKF = JHOONLLHJBJ;
                    this.PlayProjectileEffect(bVar1);
                    return;
                }
            }
            pBVar4 = BattlePartyManager.Instance;
            pBVar4.ResetTargedShaderValue();
            if ((this.CJIENGEGLPA) != (false))
            {
                this.ActivateCoopJoinSkill(this.BKMHMGGJMHI);
                return;
            }
            if ((JHOONLLHJBJ) < (0))
            {
                JHOONLLHJBJ = (this.FEHBLIEOIKF) + (1);
            }
            CGJMPPHBDIJ = this.MGJLADPGLFP;
            this.FEHBLIEOIKF = JHOONLLHJBJ;
            if ((JAGFKANNONE) < (1))
            {
                JAGFKANNONE = this.BKMHMGGJMHI;
                bVar1 = true;
            }
            else
            {
                bVar1 = true;
            }
        }
        else
        {
            if ((this.CJIENGEGLPA) == (false))
            {
                pBVar2 = this.GetResourceInfo();
                pBVar3 = this.GetBattlePawnReference();
                bVar1 = pBVar2.IsAvailableProjectile(pBVar3, this.MGJLADPGLFP, (this.FEHBLIEOIKF) + (1));
                if (bVar1)
                {
                    bVar1 = false;
                    this.FEHBLIEOIKF = (this.FEHBLIEOIKF) + (1);
                    this.PlayProjectileEffect(bVar1);
                    return;
                }
            }
            pBVar4 = BattlePartyManager.Instance;
            pBVar4.ResetTargedShaderValue();
            if ((this.CJIENGEGLPA) != (false))
            {
                this.ActivateCoopJoinSkill(this.BKMHMGGJMHI);
                return;
            }
            CGJMPPHBDIJ = this.MGJLADPGLFP;
            JHOONLLHJBJ = (this.FEHBLIEOIKF) + (1);
            this.FEHBLIEOIKF = JHOONLLHJBJ;
            if ((JAGFKANNONE) < (1))
            {
                JAGFKANNONE = this.BKMHMGGJMHI;
                bVar1 = false;
            }
            else
            {
                bVar1 = false;
            }
        }
        this.ActivateActiveSkill(CGJMPPHBDIJ, JHOONLLHJBJ, bVar1, JAGFKANNONE);
        return;
    }

    public void ApplyNormalSkillCurrentCoolTime_ByReset()
    {
        string pSVar5;
        string pSVar6;
        string pSVar7;
        int iVar8;
        int index;
        List<BattlePawnSkillStr> this_00;
        BattlePawnSkillStr auStack_108;
        BattlePawnSkillStr auStack_1b0;
        BattlePawnSkillStr auStack_230;

        index = 0;
        do
        {
            iVar8 = this.mNormalSkillList.Count;
            if ((iVar8) <= (index))
            {
                return;
            }
            auStack_108 = this.mNormalSkillList[index];
            if ((0) < (auStack_108.mCoolTimeDownByReset))
            {
                this.MinusNormalSkillCurrentCoolTime(index, auStack_108.mCoolTimeDownByReset, 1);
                auStack_1b0 = this.mNormalSkillList[index];
                this_00 = this.mNormalSkillList;
                auStack_230 = auStack_1b0;
                pSVar7 = auStack_1b0.mDescriptionStr;
                pSVar6 = auStack_1b0.mNameStr;
                pSVar5 = auStack_1b0.mIconNameStr;
                auStack_108 = auStack_230;
                auStack_108.mCoolTimeDownByReset = 0;
                this_00[index] = auStack_108;
            }
            index = (index) + (1);
        } while (true);
    }

    public void CancelWaitingCoolSkill()
    {
        int iVar1;
        Stage this_00;
        BattleRule this_01;

        if ((this.NMINJKNFJOH) == (false))
        {
            return;
        }
        this.ResetOriginNormalSkillCurrentCoolTime(this.ALFLBKBBMEO);
        this.NMINJKNFJOH = false;
        this.ALFLBKBBMEO = -(1);
        this_00 = Stage.Instance;
        iVar1 = this.GetUID();
        this_00.HideWarningTileEffect(iVar1);
        this.GotoState_Stand(false);
        this_01 = BattleRule.Instance;
        iVar1 = this.GetUID();
        this_01.NotifyCancelWaitingCoolSkill(iVar1);
        return;
    }

    public Vector2 GetRevivalPosition_GuildWarBoss(AppliedSpellStr JKAPBKMDFHI, bool GAMBFDGEBBO)
    {
        Vector2 pVVar1;
        Vector2 lhs;
        Vector2 a;
        Vector2 a_00;
        bool bVar2;
        int iVar3;
        Stage pSVar4;
        List<Vector2> this_00;
        List<Vector2> this_01;
        List<int> this_02;
        RandomClass this_03;
        int iVar5;
        float fVar9;
        float fVar10;
        Vector2 VVar12;
        Vector2 local_88;
        float uVar11;
        float uVar7;

        pVVar1 = this.LGJNABFPJOO;
        fVar9 = pVVar1.x;
        fVar10 = this.LGJNABFPJOO.y;
        a_00 = pVVar1;
        a = pVVar1;
        lhs = pVVar1;
        VVar12 = pVVar1;
        pSVar4 = Stage.Instance;
        iVar3 = pSVar4.GetCurrentMapTile(VVar12);
        if ((0) < (iVar3))
        {
            this_00 = new();
            this_01 = BattleUtility.GetTilePositionList();
            iVar5 = 0;
            while (true)
            {
                iVar3 = this_01.Count;
                if ((iVar3) <= (iVar5))
                {
                    break;
                }
                VVar12 = this_01[iVar5];
                bVar2 = lhs != VVar12;
                if (bVar2)
                {
                    pSVar4 = Stage.Instance;
                    iVar3 = pSVar4.GetCurrentMapTile(VVar12);
                    if ((iVar3) < (1))
                    {
                        this_00.Add(VVar12);
                    }
                }
                iVar5 = (iVar5) + (1);
            }
            this_02 = new();
            uVar11 = 10000;
            iVar5 = 0;
            while (true)
            {
                iVar3 = this_00.Count;
                if ((iVar3) <= (iVar5))
                {
                    break;
                }
                VVar12 = this_00[iVar5];
                if ((VVar12.y) == (fVar10))
                {
                    VVar12 = this_00[iVar5];
                    fVar9 = Vector2.Distance(a, VVar12);
                    uVar7 = fVar9;
                    if ((uVar11) <= (fVar9))
                    {
                        if ((fVar9) == (uVar11))
                        {
                            this_02.Add(iVar5);
                        }
                    }
                    else
                    {
                        this_02.Clear();
                        this_02.Add(iVar5);
                        uVar11 = uVar7;
                    }
                }
                iVar5 = (iVar5) + (1);
            }
            iVar3 = this_02.Count;
            if ((iVar3) < (1))
            {
                this_02.Clear();
                fVar9 = 10000.0f;
                iVar5 = 0;
                while (true)
                {
                    iVar3 = this_00.Count;
                    if ((iVar3) <= (iVar5))
                    {
                        break;
                    }
                    VVar12 = this_00[iVar5];
                    fVar10 = Vector2.Distance(a_00, VVar12);
                    if ((fVar9) <= (fVar10))
                    {
                        if ((fVar10) == (fVar9))
                        {
                            this_02.Add(iVar5);
                        }
                    }
                    else
                    {
                        this_02.Clear();
                        this_02.Add(iVar5);
                        fVar9 = fVar10;
                    }
                    iVar5 = (iVar5) + (1);
                }
                iVar3 = this_02.Count;
                if ((iVar3) < (1))
                {
                    local_88 = new(-1, -1);
                    fVar9 = local_88.x;
                    fVar10 = local_88.y;
                    VVar12.y = fVar10;
                    VVar12.x = fVar9;
                    return VVar12;
                }
            }
            this_03 = RandomClass.Instance;
            iVar3 = this_02.Count;
            iVar3 = this_03.Random_BaseInt(0, iVar3, true);
            iVar3 = this_02[iVar3];
            VVar12 = this_00[iVar3];
            fVar10 = VVar12.y;
            fVar9 = VVar12.x;
        }
        VVar12.y = fVar10;
        VVar12.x = fVar9;
        return VVar12;
    }

    public Vector2 GetRevivalPosition_WorldBoss(AppliedSpellStr JKAPBKMDFHI, bool GAMBFDGEBBO)
    {
        Vector2 pVVar1;
        Vector2 lhs;
        Vector2 a;
        Vector2 a_00;
        bool bVar2;
        int iVar3;
        Stage pSVar4;
        List<Vector2> this_00;
        List<Vector2> this_01;
        List<int> this_02;
        RandomClass pRVar5;
        int iVar6;
        float fVar7;
        float fVar14;
        float fVar15;
        Vector2 VVar17;
        Vector2 local_88;
        float uVar16;
        float uVar9;

        pVVar1 = this.LGJNABFPJOO;
        fVar14 = pVVar1.x;
        fVar15 = this.LGJNABFPJOO.y;
        a_00 = pVVar1;
        a = pVVar1;
        lhs = pVVar1;
        VVar17 = pVVar1;
        pSVar4 = Stage.Instance;
        iVar3 = pSVar4.GetCurrentMapTile(VVar17);
        if ((iVar3) < (1))
        {
            VVar17.y = fVar15;
            VVar17.x = fVar14;
            return VVar17;
        }
        this_00 = new();
        this_01 = BattleUtility.GetTilePositionList();
        iVar6 = 0;
        while (true)
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (iVar6))
            {
                break;
            }
            VVar17 = this_01[iVar6];
            bVar2 = lhs != VVar17;
            if (bVar2)
            {
                pSVar4 = Stage.Instance;
                iVar3 = pSVar4.GetCurrentMapTile(VVar17);
                if ((iVar3) < (1))
                {
                    this_00.Add(VVar17);
                }
            }
            iVar6 = (iVar6) + (1);
        }
        this_02 = new();
        uVar16 = 10000;
        iVar6 = 0;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (iVar6))
            {
                break;
            }
            VVar17 = this_00[iVar6];
            if ((VVar17.x) == (fVar14))
            {
                VVar17 = this_00[iVar6];
                fVar7 = Vector2.Distance(a, VVar17);
                uVar9 = fVar7;
                if ((uVar16) <= (fVar7))
                {
                    if ((fVar7) == (uVar16))
                    {
                        this_02.Add(iVar6);
                    }
                }
                else
                {
                    this_02.Clear();
                    this_02.Add(iVar6);
                    uVar16 = uVar9;
                }
            }
            iVar6 = (iVar6) + (1);
        }
        iVar3 = this_02.Count;
        if ((iVar3) < (1))
        {
            this_02.Clear();
            uVar16 = 10000;
            iVar6 = 0;
            while (true)
            {
                iVar3 = this_00.Count;
                if ((iVar3) <= (iVar6))
                {
                    break;
                }
                VVar17 = this_00[iVar6];
                if ((VVar17.y) == (fVar15))
                {
                    VVar17 = this_00[iVar6];
                    fVar14 = Vector2.Distance(a_00, VVar17);
                    uVar9 = fVar14;
                    if ((uVar16) <= (fVar14))
                    {
                        if ((fVar14) == (uVar16))
                        {
                            this_02.Add(iVar6);
                        }
                    }
                    else
                    {
                        this_02.Clear();
                        this_02.Add(iVar6);
                        uVar16 = uVar9;
                    }
                }
                iVar6 = (iVar6) + (1);
            }
            iVar3 = this_02.Count;
            if ((0) < (iVar3))
            {
                pRVar5 = RandomClass.Instance;
                iVar3 = this_02.Count;
                iVar3 = pRVar5.Random_BaseInt(0, iVar3, true);
                iVar3 = this_02[iVar3];
                VVar17 = this_00[iVar3];
                fVar15 = VVar17.y;
                fVar14 = VVar17.x;
                VVar17.y = fVar15;
                VVar17.x = fVar14;
                return VVar17;
            }
            iVar3 = this_00.Count;
            if ((iVar3) < (1))
            {
                local_88 = new(-1, -1);
                fVar14 = local_88.x;
                fVar15 = local_88.y;
                VVar17.y = fVar15;
                VVar17.x = fVar14;
                return VVar17;
            }
            pRVar5 = RandomClass.Instance;
            iVar3 = this_00.Count;
            iVar3 = pRVar5.Random_BaseInt(0, iVar3, true);
        }
        else
        {
            pRVar5 = RandomClass.Instance;
            iVar3 = this_02.Count;
            iVar3 = pRVar5.Random_BaseInt(0, iVar3, true);
            iVar3 = this_02[iVar3];
        }
        VVar17 = this_00[iVar3];
        fVar15 = VVar17.y;
        fVar14 = VVar17.x;
        VVar17.y = fVar15;
        VVar17.x = fVar14;
        return VVar17;
    }

    public Vector2 GetRevivalPosition_WorldBossAttack(AppliedSpellStr JKAPBKMDFHI, bool GAMBFDGEBBO)
    {
        Vector2 pVVar1;
        Vector2 lhs;
        Vector2 a;
        Vector2 a_00;
        bool bVar2;
        int iVar3;
        Stage pSVar4;
        List<Vector2> this_00;
        List<Vector2> this_01;
        List<int> this_02;
        RandomClass pRVar5;
        int iVar6;
        float fVar7;
        float fVar14;
        float fVar15;
        Vector2 VVar17;
        Vector2 local_88;
        float uVar16;
        float uVar9;

        pVVar1 = this.LGJNABFPJOO;
        fVar14 = pVVar1.x;
        fVar15 = this.LGJNABFPJOO.y;
        a_00 = pVVar1;
        a = pVVar1;
        lhs = pVVar1;
        VVar17 = pVVar1;
        pSVar4 = Stage.Instance;
        iVar3 = pSVar4.GetCurrentMapTile(VVar17);
        if ((iVar3) < (1))
        {
            VVar17.y = fVar15;
            VVar17.x = fVar14;
            return VVar17;
        }
        this_00 = new();
        this_01 = BattleUtility.GetTilePositionList();
        iVar6 = 0;
        while (true)
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (iVar6))
            {
                break;
            }
            VVar17 = this_01[iVar6];
            bVar2 = lhs != VVar17;
            if (bVar2)
            {
                pSVar4 = Stage.Instance;
                iVar3 = pSVar4.GetCurrentMapTile(VVar17);
                if ((iVar3) < (1))
                {
                    this_00.Add(VVar17);
                }
            }
            iVar6 = (iVar6) + (1);
        }
        this_02 = new();
        uVar16 = 10000;
        iVar6 = 0;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (iVar6))
            {
                break;
            }
            VVar17 = this_00[iVar6];
            if ((VVar17.x) == (fVar14))
            {
                VVar17 = this_00[iVar6];
                fVar7 = Vector2.Distance(a, VVar17);
                uVar9 = fVar7;
                if ((uVar16) <= (fVar7))
                {
                    if ((fVar7) == (uVar16))
                    {
                        this_02.Add(iVar6);
                    }
                }
                else
                {
                    this_02.Clear();
                    this_02.Add(iVar6);
                    uVar16 = uVar9;
                }
            }
            iVar6 = (iVar6) + (1);
        }
        iVar3 = this_02.Count;
        if ((iVar3) < (1))
        {
            this_02.Clear();
            uVar16 = 0x461c4000;
            iVar6 = 0;
            while (true)
            {
                iVar3 = this_00.Count;
                if ((iVar3) <= (iVar6))
                {
                    break;
                }
                VVar17 = this_00[iVar6];
                if ((VVar17.y) == (fVar15))
                {
                    VVar17 = this_00[iVar6];
                    fVar14 = Vector2.Distance(a_00, VVar17);
                    uVar9 = fVar14;
                    if ((uVar16) <= (fVar14))
                    {
                        if ((fVar14) == (uVar16))
                        {
                            this_02.Add(iVar6);
                        }
                    }
                    else
                    {
                        this_02.Clear();
                        this_02.Add(iVar6);
                        uVar16 = uVar9;
                    }
                }
                iVar6 = (iVar6) + (1);
            }
            iVar3 = this_02.Count;
            if ((0) < (iVar3))
            {
                pRVar5 = RandomClass.Instance;
                iVar3 = this_02.Count;
                iVar3 = pRVar5.Random_BaseInt(0, iVar3, true);
                iVar3 = this_02[iVar3];
                VVar17 = this_00[iVar3];
                fVar15 = VVar17.y;
                fVar14 = VVar17.x;
                VVar17.y = fVar15;
                VVar17.x = fVar14;
                return VVar17;
            }
            iVar3 = this_00.Count;
            if ((iVar3) < (1))
            {
                local_88 = new(-1, -1);
                fVar14 = local_88.x;
                fVar15 = local_88.y;
                VVar17.y = fVar15;
                VVar17.x = fVar14;
                return VVar17;
            }
            pRVar5 = RandomClass.Instance;
            iVar3 = this_00.Count;
            iVar3 = pRVar5.Random_BaseInt(0, iVar3, true);
        }
        else
        {
            pRVar5 = RandomClass.Instance;
            iVar3 = this_02.Count;
            iVar3 = pRVar5.Random_BaseInt(0, iVar3, true);
            iVar3 = this_02[iVar3];
        }
        VVar17 = this_00[iVar3];
        fVar15 = VVar17.y;
        fVar14 = VVar17.x;
        VVar17.y = fVar15;
        VVar17.x = fVar14;
        return VVar17;
    }

    public void GotoState_CoopWaitAttack()
    {
        int iVar1;
        BattlePartyManager this_00;
        BattleParty this_01;
        IEnumerator routine;
        DamageStr GStack_78;

        this_00 = BattlePartyManager.Instance;
        iVar1 = this.GetPartyUID();
        this_01 = this_00.GetPartyByUID(iVar1);
        iVar1 = this.GetUID();
        this_01.SetDidActionPawn(iVar1, false);
        this.MGMFIFBCCOB = false;
        GStack_78 = new();
        routine = this.GotoState(GameDefine.EBATTLE_PAWN_STATE.COOP_WAIT_SKILL, GStack_78);
        this.StartCoroutine(routine);
        return;
    }

    public void RemoveBlankTileAll()
    {
        int iVar1;

        iVar1 = this.GAAKJNLIGHF.Count;
        if ((iVar1) < (1))
        {
            return;
        }
        iVar1 = this.GAAKJNLIGHF.Count;
        this.RemoveBlankTile(iVar1);
        return;
    }

    public void RemoveSpellByRemoveType(GameDefine.ESPELL_REMOVE_TYPE JCPPHGLEIDA)
    {
        ESPELL_TYPE iVar1;
        int iVar2;
        List<int> this_00;
        bool uVar8;
        IDictionary<int, AppliedSpellStr> pIVar12;
        int iVar13;
        List<AppliedSpellStr> pLVar14;
        AppliedSpellStr auStack_598;
        AppliedSpellStr GStack_3e0_sp;
        KeyValuePair<int, AppliedSpellStr> GStack_3e0;
        KeyValuePair<int, AppliedSpellStr> auStack_220;

        pIVar12 = this.JJOEMLCGIMD;
        var plVar4 = pIVar12.GetEnumerator();
        this_00 = new();
        do
        {
            do
            {
                uVar8 = plVar4.MoveNext();
                if (!uVar8)
                {
                    iVar13 = 0;
                    while (true)
                    {
                        iVar2 = this_00.Count;
                        if ((iVar2) <= (iVar13))
                        {
                            break;
                        }
                        iVar2 = this_00[iVar13];
                        this.RemoveAppliedSpellByUID(iVar2);
                        iVar13 = (iVar13) + (1);
                    }
                    return;
                }
                GStack_3e0 = plVar4.Current;
                auStack_220 = GStack_3e0;
                auStack_598 = auStack_220.Value;
            } while ((auStack_598.mSpellInfo.mRemoveTypeEnum) != (JCPPHGLEIDA));
            iVar13 = 0;
            while (true)
            {
                pLVar14 = this.MNAMJEADIGA.mAppliedSpellList;
                iVar2 = pLVar14.Count;
                if ((iVar2) <= (iVar13))
                {
                    break;
                }
                pLVar14 = this.MNAMJEADIGA.mAppliedSpellList;
                GStack_3e0_sp = pLVar14[iVar13];
                iVar1 = (ESPELL_TYPE) GStack_3e0_sp.mSpellInfo.mChangeValue01;
                if ((GStack_3e0_sp.mSpellInfo.mTypeEnum) == ESPELL_TYPE.DONT_REMOVE_SPELL_TYPE)
                {
                    GStack_3e0 = plVar4.Current;
                    auStack_220 = GStack_3e0;
                    auStack_598 = auStack_220.Value;
                    if ((iVar1) == (auStack_598.mSpellInfo.mTypeEnum))
                    {
                        if ((this_00) != (null))
                        {
                            this_00.Clear();
                            return;
                        }
                    }
                }
                iVar13 = (iVar13) + (1);
            }
            GStack_3e0 = plVar4.Current;
            auStack_220 = GStack_3e0;
            auStack_598 = auStack_220.Value;
            iVar2 = auStack_220.Key;
            this_00.Add(iVar2);
        } while (true);
    }

    public void ResetOriginNormalSkillCurrentCoolTime(int IDMNGAEOCBB)
    {
        UI_Battle this_00;
        BattlePawn AJJEPFPPHON;
        List<BattlePawnSkillStr> this_01;
        BattlePawnSkillStr GStack_238;
        BattlePawnSkillStr GStack_190;
        BattlePawnSkillStr GStack_e8;

        GStack_190 = new();
        GStack_238 = this.mNormalSkillList[IDMNGAEOCBB];
        GStack_190 = GStack_238;
        this.GetPartyType();
        GStack_190.mCoolTime_Current = Inlined.FUN_01a249cc(GStack_190);
        GStack_190.mWaitingCoolTime_Current = GStack_190.mWaitingCoolTime_Origin;
        this_01 = this.mNormalSkillList;
        var auStack_2e0 = GStack_190;
        GStack_e8 = auStack_2e0;
        this_01[IDMNGAEOCBB] = GStack_e8;
        this_00 = UI_Battle.Instance;
        AJJEPFPPHON = this.GetBattlePawnReference();
        this_00.SetCoolTime(AJJEPFPPHON);
        return;
    }

    public void TryTwoBossCoopAnimationCancel()
    {
        bool bVar1;
        BattlePawn pBVar2;
        BattlePartyManager this_00;
        BattlePawnSkillStr GStack_180;
        BattlePawnSkillStr GStack_d8;
        GStack_d8 = new();
        if ((this.LKDCBGNAKFA) != (0))
        {
            GStack_180 = this.GetNormalSkill(this.MGJLADPGLFP, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            GStack_d8 = GStack_180;
            bVar1 = IsHaveSpell(GStack_d8, GameDefine.ESPELL_TYPE.TWO_BOSS_COOP_ANIMATION_PLAY);
            if (bVar1)
            {
                this_00 = BattlePartyManager.Instance;
                pBVar2 = this_00.GetPawnByUID(this.LKDCBGNAKFA, false);
                pBVar2.MGMFIFBCCOB = false;
                pBVar2.GotoState_Stand(false);
            }
        }
        return;
    }

    public void ActivateCoopJoinSkill(int NOEMIBLBOMB)
    {
        ESPELL_TEXT_SHOW_TYPE bVar1;
        bool bVar2;
        int iVar3;
        EPARTY_TYPE FBKBDMKMEHE;
        EPARTY_TYPE OICJEJNOPHB;
        GameDefine.EFRIEND_FOE_TYPE GVar4;
        int uVar5;
        List<int> this_00;
        BattlePartyManager pBVar6;
        List<BattlePawn> pLVar7;
        BattlePawn pDVar8;
        Pawn pPVar9;
        BattleChartManager this_02;
        UI_Battle this_03;
        BattlePawn pBVar10;
        BattlePawnStatus this_04;
        int iVar12;
        DamageStr GStack_228;
        SpellTableStr GStack_1e0;
        BattlePawnSkillStr GStack_108;
        List<int> this_01;

        GStack_108 = this.mCoopAttackSkill;
        this_00 = new();
        this_01 = new();
        pBVar6 = BattlePartyManager.Instance;
        pLVar7 = pBVar6.GetCurrentRoundAllPawnList(false);
        iVar12 = 0;
        while (true)
        {
            iVar3 = pLVar7.Count;
            if ((iVar3) <= (iVar12))
            {
                break;
            }
            pDVar8 = pLVar7[iVar12];
            if (pDVar8.BOHHNKHIOPB == false)
            {
                pPVar9 = pLVar7[iVar12];
                iVar3 = pPVar9.GetUID();
                bVar2 = this_00.Contains(iVar3);
                if (!(bVar2))
                {
                    pPVar9 = pLVar7[iVar12];
                    iVar3 = pPVar9.GetUID();
                    this_00.Add(iVar3);
                }
            }
            iVar12 = (iVar12) + (1);
        }
        this_01.Add(NOEMIBLBOMB);
        iVar3 = this.GetUID();
        this.InnerActivatePassiveSkill(GameDefine.ESKILL_TIMING_TYPE.DAMAGE_EVENT_BEFORE, false, iVar3, 0, 0, this_00, this_01, true);
        iVar3 = this.GetUID();
        this.InnerActivateSkill(GStack_108, this_00, this_01, 0, true, iVar3, -(1), -(1), true, true);
        this_02 = BattleChartManager.Instance;
        iVar3 = this.GetUID();
        this_02.NotifyJoinCoop(iVar3);
        iVar3 = this.GetUID();
        this.InnerActivatePassiveSkill(GameDefine.ESKILL_TIMING_TYPE.DAMAGE_EVENT, false, iVar3, 0, 0, this_00, this_01, true);
        iVar3 = this.GetUID();
        this.ActivatePassiveSkill_EachHit(true, iVar3, 0, 0, this_00, this_01);
        pBVar6 = BattlePartyManager.Instance;
        pLVar7 = pBVar6.GetCurrentRoundAllPawnList(false);
        iVar12 = 0;
        while (true)
        {
            iVar3 = pLVar7.Count;
            if ((iVar3) <= (iVar12))
            {
                break;
            }
            pBVar10 = pLVar7[iVar12];
            bVar2 = pBVar10 != null;
            if (bVar2)
            {
                pBVar10.ApplyNormalSkillCurrentCoolTime_ByReset();
            }
            iVar12 = (iVar12) + (1);
        }
        if ((0) < (this.MNAMJEADIGA.mBloodSuckValue))
        {
            this_03 = UI_Battle.Instance;
            bVar1 = this.MNAMJEADIGA.mBloodSuckSpell.mSpellInfo.mTextShowTypeEnum_WhenDamageState;
            pBVar10 = this.GetBattlePawnReference();
            var auStack_150 = this.MNAMJEADIGA.mBloodSuckSpell.mSpellInfo;
            iVar3 = this.MNAMJEADIGA.mBloodSuckValue;
            var auStack_198 = new DamageStr();
            GStack_1e0 = auStack_150;
            GStack_228 = auStack_198;
            this_03.ShowSpellTextByShowType(bVar1, pBVar10, GStack_1e0, iVar3, GStack_228);
            this.MNAMJEADIGA.mBloodSuckValue = 0;
        }
        iVar12 = 0;
        while (true)
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (iVar12))
            {
                iVar12 = 0;
                while (true)
                {
                    iVar3 = this_01.Count;
                    if ((iVar3) <= (iVar12))
                    {
                        iVar12 = 0;
                        while (true)
                        {
                            iVar3 = this_01.Count;
                            if ((iVar3) <= (iVar12))
                            {
                                return;
                            }
                            pBVar6 = BattlePartyManager.Instance;
                            uVar5 = this_01[iVar12];
                            pBVar10 = pBVar6.GetPawnByUID(uVar5, false);
                            if ((pBVar10) == (null))
                            {
                                break;
                            }
                            this_04 = pBVar10.GetStatus();
                            iVar3 = this_04.GetHPValue_Current();
                            if ((0) < (iVar3))
                            {
                                iVar3 = this.GetUID();
                                pBVar10.InnerActivatePassiveSkill(GameDefine.ESKILL_TIMING_TYPE.DAMAGE_EVENT, false, iVar3, 0, 0, null, null, true);
                            }
                            iVar12 = (iVar12) + (1);
                        }
                    }
                    pBVar6 = BattlePartyManager.Instance;
                    uVar5 = this_01[iVar12];
                    pBVar10 = pBVar6.GetPawnByUID(uVar5, false);
                    FBKBDMKMEHE = this.GetPartyType();
                    if ((pBVar10) == (null))
                    {
                        break;
                    }
                    OICJEJNOPHB = pBVar10.GetPartyType();
                    GVar4 = BattleUtility.IsFriendOrFoe(FBKBDMKMEHE, OICJEJNOPHB);
                    if (GVar4 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                    {
                        iVar3 = this.GetUID();
                        pBVar10.InnerActivatePassiveSkill(GameDefine.ESKILL_TIMING_TYPE.REFLECT, false, iVar3, 0, 0, null, null, true);
                    }
                    iVar12 = (iVar12) + (1);
                }
            }
            pBVar6 = BattlePartyManager.Instance;
            iVar3 = this_01[iVar12];
            pBVar10 = pBVar6.GetPawnByUID(iVar3, false);
            iVar3 = this.GetUID();
            if ((pBVar10) == (null))
            {
                break;
            }
            pBVar10.SetAttackerPawnUID_EachHit(iVar3, (GStack_108.mTypeEnum) == ESKILL_TYPE.DAMAGE);
            iVar12 = (iVar12) + (1);
        }
    }

    public void ActivateActiveSkill(int CGJMPPHBDIJ, int GIKPAEAMKNG, bool EDIFHAKIJBE, int JAGFKANNONE)
    {
        ESPELL_TEXT_SHOW_TYPE bVar1;
        Vector3 GHAOEPKGFLJ;
        bool bVar3;
        int iVar4;
        EPARTY_TYPE FBKBDMKMEHE;
        EPARTY_TYPE OICJEJNOPHB;
        GameDefine.EFRIEND_FOE_TYPE GVar5;
        int uVar7;
        BattlePartyManager pBVar8;
        List<int> this_03;
        List<BattlePawn> this_04;
        BattlePawn pDVar9;
        Pawn pPVar9;
        List<int> this_02;
        UI_Battle this_05;
        BattlePawn pBVar10;
        BattleRule this_06;
        BattlePawnResource pBVar12;
        BattlePawnStatus pBVar13;
        EffectData this_07;
        BattlePawn pBVar14;
        BattlePawn LBGLNKLKCMK;
        string str3;
        ScreenFlashManager this_08;
        int index;
        int iVar17;
        List<int> this_09;
        string pSVar18;
        Vector3 VVar19;
        DamageDirectionInfoStr local_400;
        DamageStr GStack_3d0;
        DamageStr GStack_388;
        SpellTableStr GStack_340;
        DamageStr auStack_2f8;
        DamageScreenFlashStr local_2b0;
        DamageScreenFlashStr local_1c0;
        DamageDirectionInfoStr plStack_190;
        Vector3 local_158;
        BattlePawnSkillStr GStack_148;
        DamageScreenFlashStr pMVar17;

        bVar3 = this.IsCanUseSkill(false, false);
        if (bVar3)
        {
            var local_2b0_sk = this.GetNormalSkill(CGJMPPHBDIJ, ESKILL_DIVIDE_TYPE.ACTIVE);
            GStack_148 = local_2b0_sk;
            if (((this.NMBBDDEMAEI) != (false)) || ((GStack_148.mCoolTime_Current) < (1)))
            {
                pBVar8 = BattlePartyManager.Instance;
                pBVar8.ResetEachHitAllPawnsInCurrentRound();
                this_03 = new();
                pBVar8 = BattlePartyManager.Instance;
                this_04 = pBVar8.GetCurrentRoundAllPawnList(false);
                iVar17 = 0;
                do
                {
                    iVar4 = this_04.Count;
                    if ((iVar4) <= (iVar17))
                    {
                        this_02 = new();
                        if ((GStack_148.mDamageApplyTypeEnum) == (0))
                        {
                            if ((0) < (JAGFKANNONE))
                            {
                                if ((GStack_148.mTargetCount) == (1))
                                {
                                    this_02.Add(JAGFKANNONE);
                                }
                                else
                                {
                                    if ((this.CJIENGEGLPA) == (false))
                                    {
                                        pBVar12 = this.GetResourceInfo();
                                        pBVar10 = this.GetBattlePawnReference();
                                        bVar3 = pBVar12.IsAvailableProjectile(pBVar10, CGJMPPHBDIJ, GIKPAEAMKNG);
                                        if (bVar3)
                                        {
                                            this_02.Add(JAGFKANNONE);
                                        } 
                                        else
                                        {
                                            this_02 = this.DMLNBJEIOFG;
                                        }
                                    }
                                    else
                                    {
                                        this_02 = this.DMLNBJEIOFG;
                                    }
                                    
                                }
                            }
                            if ((0) < (GStack_148.mWaitingCoolTime_Origin))
                            {
                                this_02.Clear();
                                this_02 = this.GetTargetListInWarningTile();
                            }
                        }
                        else
                        {
                            this_02.Add(JAGFKANNONE);
                        }
                        iVar17 = 0;
                        while (true)
                        {
                            iVar4 = this_02.Count;
                            if ((iVar4) <= (iVar17))
                            {
                                break;
                            }
                            this_09 = this.HBMPLFNKPJN.mTargetUIDList;
                            iVar4 = this_02[iVar17];
                            this_09.Add(iVar4);
                            iVar17 = (iVar17) + (1);
                        }
                        iVar4 = this.GetUID();
                        this.InnerActivatePassiveSkill(ESKILL_TIMING_TYPE.DAMAGE_EVENT_BEFORE, false, iVar4, CGJMPPHBDIJ, GIKPAEAMKNG, this_03, this_02, true);
                        iVar4 = this.GetUID();
                        this.InnerActivateSkill(GStack_148, this_03, this_02, GIKPAEAMKNG, EDIFHAKIJBE, iVar4, CGJMPPHBDIJ, GIKPAEAMKNG, false, true);
                        if (EDIFHAKIJBE)
                        {
                            pBVar8 = BattlePartyManager.Instance;
                            iVar4 = this.GetUID();
                            pBVar8.NotifyFinalHitAttack(iVar4);
                        }
                        iVar4 = this.GetUID();
                        this.InnerActivatePassiveSkill(ESKILL_TIMING_TYPE.DAMAGE_EVENT, false, iVar4, CGJMPPHBDIJ, GIKPAEAMKNG, this_03, this_02, true);
                        if ((0) < (this.MNAMJEADIGA.mBloodSuckValue))
                        {
                            this_05 = UI_Battle.Instance;
                            bVar1 = this.MNAMJEADIGA.mBloodSuckSpell.mSpellInfo.mTextShowTypeEnum_WhenDamageState;
                            pBVar10 = this.GetBattlePawnReference();
                            var local_2b0_sp = this.MNAMJEADIGA.mBloodSuckSpell.mSpellInfo;
                            uVar7 = this.MNAMJEADIGA.mBloodSuckValue;
                            auStack_2f8 = new();
                            GStack_340 = local_2b0_sp;
                            GStack_388 = auStack_2f8;
                            this_05.ShowSpellTextByShowType(bVar1, pBVar10, GStack_340, uVar7, GStack_388);
                            this.MNAMJEADIGA.mBloodSuckValue = 0;
                        }
                        iVar17 = 0;
                        while (true)
                        {
                            iVar4 = this_02.Count;
                            if ((iVar4) <= (iVar17))
                            {
                                break;
                            }
                            pBVar8 = BattlePartyManager.Instance;
                            iVar4 = this_02[iVar17];
                            pBVar10 = pBVar8.GetPawnByUID(iVar4, false);
                            iVar4 = this.GetUID();
                            pBVar10.SetAttackerPawnUID_EachHit(iVar4, (GStack_148.mTypeEnum) == ESKILL_TYPE.DAMAGE);
                            iVar17 = (iVar17) + (1);
                        }
                        iVar17 = 0;
                        while (true)
                        {
                            iVar4 = this_02.Count;
                            if ((iVar4) <= (iVar17))
                            {
                                break;
                            }
                            pBVar8 = BattlePartyManager.Instance;
                            uVar7 = this_02[iVar17];
                            pBVar10 = pBVar8.GetPawnByUID(uVar7, false);
                            FBKBDMKMEHE = this.GetPartyType();
                            OICJEJNOPHB = pBVar10.GetPartyType();
                            GVar5 = BattleUtility.IsFriendOrFoe(FBKBDMKMEHE, OICJEJNOPHB);
                            if (GVar5 == (EFRIEND_FOE_TYPE.FOE))
                            {
                                iVar4 = this.GetUID();
                                pBVar10.InnerActivatePassiveSkill(ESKILL_TIMING_TYPE.REFLECT, false, iVar4, CGJMPPHBDIJ, GIKPAEAMKNG, null, null, true);
                            }
                            iVar17 = (iVar17) + (1);
                        }
                        iVar17 = 0;
                        while (true)
                        {
                            iVar4 = this_02.Count;
                            if ((iVar4) <= (iVar17))
                            {
                                break;
                            }
                            pBVar8 = BattlePartyManager.Instance;
                            uVar7 = this_02[iVar17];
                            pBVar10 = pBVar8.GetPawnByUID(uVar7, false);
                            pBVar13 = pBVar10.GetStatus();
                            iVar4 = pBVar13.GetHPValue_Current();
                            if ((0) < (iVar4))
                            {
                                iVar4 = this.GetUID();
                                pBVar10.InnerActivatePassiveSkill(ESKILL_TIMING_TYPE.DAMAGE_EVENT, false, iVar4, CGJMPPHBDIJ, GIKPAEAMKNG, null, null, true);
                            }
                            iVar17 = (iVar17) + (1);
                        }
                        this.ShowProvocationInfo(CGJMPPHBDIJ, GIKPAEAMKNG, false);
                        if (EDIFHAKIJBE)
                        {
                            iVar4 = this.GetUID();
                            this.ActivatePassiveSkill_EachHit(true, iVar4, CGJMPPHBDIJ, GIKPAEAMKNG, this_03, this_02);
                            this_06 = BattleRule.Instance;
                            this_06.SetTargetList_ThisTurn(this_02);
                        }
                        var pLVar15 = this.HBMPLFNKPJN.mAddSpellTableTypeList;
                        iVar4 = pLVar15.Count;
                        if ((0) < (iVar4))
                        {
                            iVar17 = 0;
                            while (true)
                            {
                                pLVar15 = this.HBMPLFNKPJN.mAddSpellTableTypeList;
                                iVar4 = pLVar15.Count;
                                if ((iVar4) <= (iVar17))
                                {
                                    break;
                                }
                                pLVar15 = this.HBMPLFNKPJN.mAddSpellTableTypeList;
                                var IVar6 = pLVar15[iVar17];
                                pSVar18 = string.Concat("spell type in ActivateActiveSkill addspelltabletypelist : ", IVar6.ToString());
                                LogClass.DebugLog(pSVar18, LogClass.EDEBUG_CATEGORY.DEBUG_SPELL, 0, null);
                                iVar17 = (iVar17) + (1);
                            }
                        }
                        iVar4 = this_02.Count;
                        if ((0) < (iVar4))
                        {
                            iVar17 = 0;
                            while (true)
                            {
                                iVar4 = this_02.Count;
                                if ((iVar4) <= (iVar17))
                                {
                                    break;
                                }
                                pBVar8 = BattlePartyManager.Instance;
                                iVar4 = this_02[iVar17];
                                pBVar10 = pBVar8.GetPawnByUID(iVar4, false);
                                pLVar15 = pBVar10.MNAMJEADIGA.mAddSpellTypeList;
                                iVar4 = pLVar15.Count;
                                if ((0) < (iVar4))
                                {
                                    index = 0;
                                    while (true)
                                    {
                                        pLVar15 = pBVar10.MNAMJEADIGA.mAddSpellTypeList;
                                        iVar4 = pLVar15.Count;
                                        if ((iVar4) <= (index))
                                        {
                                            break;
                                        }
                                        pLVar15 = pBVar10.MNAMJEADIGA.mAddSpellTypeList;
                                        var IVar6 = pLVar15[index];
                                        pSVar18 = string.Concat("spell type in ActivateActiveSkill pLVar15 : ", IVar6.ToString());
                                        LogClass.DebugLog(pSVar18, LogClass.EDEBUG_CATEGORY.DEBUG_SPELL, 0, null);
                                        index = (index) + (1);
                                    }
                                }
                                iVar17 = (iVar17) + (1);
                            }
                        }
                        if ((GStack_148.mTypeEnum) == ESKILL_TYPE.DAMAGE)
                        {
                            return;
                        }
                        pBVar12 = this.GetResourceInfo();
                        bVar3 = pBVar12.GetHaveDamageResource(this, CGJMPPHBDIJ, GIKPAEAMKNG);
                        if (!(bVar3))
                        {
                            return;
                        }
                        iVar17 = 0;
                        do
                        {
                            iVar4 = this_02.Count;
                            if ((iVar4) <= (iVar17))
                            {
                                return;
                            }
                            pBVar8 = BattlePartyManager.Instance;
                            uVar7 = this_02[iVar17];
                            pBVar10 = pBVar8.GetPawnByUID(uVar7, false);
                            pBVar13 = pBVar10.GetStatus();
                            iVar4 = pBVar13.GetHPValue_Current();
                            if ((0) < (iVar4))
                            {
                                VVar19 = Vector3.zero;
                                local_158 = VVar19;
                                pBVar12 = this.GetResourceInfo();
                                this_07 = pBVar12.GetCurrent_SpecialDamage(this, CGJMPPHBDIJ, GIKPAEAMKNG, local_158);
                                bVar3 = this_07 != null;
                                if (bVar3)
                                {
                                    pSVar18 = String.Empty;
                                    VVar19 = Vector3.zero;
                                    pBVar14 = pBVar10.GetBattlePawnReference();
                                    LBGLNKLKCMK = pBVar10.GetBattlePawnReference();
                                    GHAOEPKGFLJ = local_158;
                                    this_07.Play_2(null, pSVar18, VVar19, pBVar14, LBGLNKLKCMK, 1.0f, GHAOEPKGFLJ, false, null);
                                }
                                pBVar12 = this.GetResourceInfo();
                                pBVar14 = this;
                                var local_2b0_dd = pBVar12.GetDamageDirection(this, CGJMPPHBDIJ, GIKPAEAMKNG);
                                plStack_190 = local_2b0_dd;
                                bVar3 = (plStack_190.mIsActive) != (false);
                                if (bVar3)
                                {
                                    if ((pBVar10.AHNIGPPJMFD != EMOVE_TYPE.FIXED_GIMMICK && pBVar10.AHNIGPPJMFD != EMOVE_TYPE.FIXED) || ((pBVar10.CNAHPPGCNJK) != ECHARACTER_TYPE.BOSS))
                                    {
                                        bVar3 = (plStack_190.mIsApplyMe) == (false);
                                        if (!bVar3 || this != pBVar10)
                                        {
                                            pBVar14 = pBVar10;
                                            var auStack_208 = new DamageStr();
                                            pBVar10.GBJHNKMFHOE = true;
                                            pSVar18 = this.name;
                                            str3 = Inlined.FUN_01240194(plStack_190.mIsActive);
                                            pSVar18 = string.Concat("GotoState_Damage DamageDirection : ", pSVar18, ", ", str3);
                                            LogClass.DebugLog(pSVar18, LogClass.EDEBUG_CATEGORY.DEBUG_BATTLE, 0, null);
                                            GStack_3d0 = auStack_208;
                                            local_400 = plStack_190;
                                            pBVar10.GotoState_DamageDirection(GStack_3d0, local_400, false);
                                            bVar3 = this == pBVar10;
                                            pBVar14 = pBVar10;
                                            if ((bVar3) && ((this.NNAHCJADDMG.mIsDoingAttack) != (false)))
                                            {
                                                this.NNAHCJADDMG.mTotalDamageInOneSkill = 0;
                                                this.NNAHCJADDMG.mIsDoingAttack = false;
                                                this.NotifyAttackActionAllEnd();
                                                pBVar14 = pBVar10;
                                            }
                                        }
                                    }
                                }
                                pBVar12 = this.GetResourceInfo();
                                local_2b0 = pBVar12.GetDamageScreenFlash(this, CGJMPPHBDIJ, GIKPAEAMKNG);
                                local_1c0 = local_2b0;
                                this_08 = ScreenFlashManager.Instance;
                                pMVar17 = local_1c0;
                                this_08.PlayScreenFlash(pMVar17);
                                pBVar12 = this.GetResourceInfo();
                                pSVar18 = pBVar12.GetDamageCameraAnim(this, CGJMPPHBDIJ, GIKPAEAMKNG);
                                bVar3 = string.IsNullOrEmpty(pSVar18);
                                if (!(bVar3))
                                {
                                    iVar4 = pSVar18.Length;
                                    if ((1) < (iVar4))
                                    {
                                        this.OnReceiveAnimEvent(pSVar18);
                                    }
                                }
                            }
                            iVar17 = (iVar17) + (1);
                        } while (true);
                    }
                    if (GStack_148.mTypeEnum == ESKILL_TYPE.REVIVAL || GStack_148.mTypeEnum == ESKILL_TYPE.REVIVAL_ALL)
                    {
                        pPVar9 = this_04[iVar17];
                        iVar4 = pPVar9.GetUID();
                        bVar3 = this_03.Contains(iVar4);
                        if (!(bVar3))
                        {
                            pPVar9 = this_04[iVar17];
                            iVar4 = pPVar9.GetUID();
                            this_03.Add(iVar4);
                        }
                    }
                    else
                    {
                        pDVar9 = this_04[iVar17];
                        if ((pDVar9.BOHHNKHIOPB) == (false))
                        {
                            pPVar9 = this_04[iVar17];
                            iVar4 = pPVar9.GetUID();
                            bVar3 = this_03.Contains(iVar4);
                            if (!(bVar3))
                            {
                                pPVar9 = this_04[iVar17];
                                iVar4 = pPVar9.GetUID();
                                this_03.Add(iVar4);
                            }
                        }
                    }
                    iVar17 = (iVar17) + (1);
                } while (true);
            }
        }
        return;
    }

    public void CopyPawnStatForMutation(BattlePawn AJJEPFPPHON, bool IINFILAAHMA)
    {
        BattlePawnStatus this_00;
        BattlePawnStatus NMEMAMKOHOK;
        BattlePawn method_00;

        method_00 = AJJEPFPPHON;
        this_00 = this.GetStatus();
        NMEMAMKOHOK = AJJEPFPPHON.GetStatus();
        this_00.CopyStatusForMutation(NMEMAMKOHOK, IINFILAAHMA);
        if ((AJJEPFPPHON) != (null))
        {
            this.LDGHLMLGEDA = AJJEPFPPHON.LDGHLMLGEDA;
            this.GDOBJHAKGOO = AJJEPFPPHON.GDOBJHAKGOO;
            this.CopyAppliedSpell(AJJEPFPPHON);
            return;
        }
    }

    public void MinusNormalSkillCurrentCoolTime(int IDMNGAEOCBB, int BEMLEKIHGED, int ADLCCAABGIB)
    {
        int uVar1;
        UI_Battle this_00;
        BattlePawn AJJEPFPPHON;
        List<BattlePawnSkillStr> this_01;

        var local_100 = this.mNormalSkillList[IDMNGAEOCBB];
        uVar1 = (local_100.mCoolTime_Current) - ((ADLCCAABGIB) * (BEMLEKIHGED));
        this_01 = this.mNormalSkillList;
        var local_1d0 = local_100;
        local_100 = local_1d0;
        local_100.mCoolTime_Current = uVar1;
        this_01[IDMNGAEOCBB] = local_100;
        this_00 = UI_Battle.Instance;
        AJJEPFPPHON = this.GetBattlePawnReference();
        this_00.SetCoolTime(AJJEPFPPHON);
        return;
    }

    public void PlayProjectileEffect(bool FFAOHBLHMNE)
    {
        int CGJMPPHBDIJ;
        bool bVar1;
        Vector2 MACPLHLJBKI;
        int iVar2;
        int iVar3;
        int NOEMIBLBOMB;
        int JBKFDPICLOB;
        BattlePawnResource pBVar4;
        BattlePawn pBVar5;
        Projectile pPVar6;
        int iVar8;
        List<int> this_00;
        List<Projectile> pLVar9;
        BattlePawnSkillStr GStack_118;

        GStack_118 = this.GetNormalSkill(this.MGJLADPGLFP, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        pBVar4 = this.GetResourceInfo();
        pBVar5 = this.GetBattlePawnReference();
        pPVar6 = pBVar4.GetProjectile(pBVar5, this.MGJLADPGLFP, this.FEHBLIEOIKF);
        if (((GStack_118.mWaitingCoolTime_Origin) < (1)) && ((GStack_118.mTargetCount) != (1)))
        {
            if ((pPVar6.mMovingTypeEnum) == EPROJECTILE_MOVING_TYPE.CHAIN_LIGHTNING)
            {
                this.ANIANKGAHCO.Clear();
                this.ANIANKGAHCO.Add(this.BKMHMGGJMHI);
                while (true)
                {
                    iVar3 = this.DMLNBJEIOFG.Count;
                    iVar2 = this.ANIANKGAHCO.Count;
                    this_00 = this.ANIANKGAHCO;
                    if ((iVar3) == (iVar2))
                    {
                        break;
                    }
                    iVar3 = this_00.Count;
                    iVar3 = this_00[(iVar3) + (-(1))];
                    this.AddChainLightningTargetDistance(iVar3);
                }
                pLVar9 = this.NNAHCJADDMG.mFireProjectileList;
                this.DMLNBJEIOFG = this_00;
                pLVar9.Add(pPVar6);
                iVar3 = this.GetUID();
                iVar2 = this.DMLNBJEIOFG[0];
                pPVar6.Play(iVar3, iVar2, this.JBMHLKKICAG, this.FEHBLIEOIKF, this.MGJLADPGLFP, FFAOHBLHMNE, (this.CJIENGEGLPA) != (false), 0);
                iVar8 = 1;
                while (true)
                {
                    iVar3 = this.DMLNBJEIOFG.Count;
                    if ((iVar3) <= (iVar8))
                    {
                        break;
                    }
                    pBVar4 = this.GetResourceInfo();
                    pBVar5 = this.GetBattlePawnReference();
                    pPVar6 = pBVar4.GetProjectile(pBVar5, this.MGJLADPGLFP, this.FEHBLIEOIKF);
                    pLVar9 = this.NNAHCJADDMG.mFireProjectileList;
                    pLVar9.Add(pPVar6);
                    iVar3 = this.GetUID();
                    NOEMIBLBOMB = this.DMLNBJEIOFG[iVar8];
                    MACPLHLJBKI = this.JBMHLKKICAG;
                    iVar2 = this.FEHBLIEOIKF;
                    CGJMPPHBDIJ = this.MGJLADPGLFP;
                    bVar1 = this.CJIENGEGLPA;
                    JBKFDPICLOB = this.DMLNBJEIOFG[(iVar8) + (-(1))];
                    pPVar6.Play(iVar3, NOEMIBLBOMB, MACPLHLJBKI, iVar2, CGJMPPHBDIJ, FFAOHBLHMNE, (bVar1) != (false), JBKFDPICLOB);
                    iVar8 = (iVar8) + (1);
                }
            }
            else if (pPVar6.mMovingTypeEnum == EPROJECTILE_MOVING_TYPE.NONE)
            {
                iVar8 = 0;
                while (true)
                {
                    iVar3 = this.DMLNBJEIOFG.Count;
                    if ((iVar3) <= (iVar8))
                    {
                        break;
                    }
                    pBVar4 = this.GetResourceInfo();
                    pBVar5 = this.GetBattlePawnReference();
                    pPVar6 = pBVar4.GetProjectile(pBVar5, this.MGJLADPGLFP, this.FEHBLIEOIKF);
                    pLVar9 = this.NNAHCJADDMG.mFireProjectileList;
                    pLVar9.Add(pPVar6);
                    iVar3 = this.GetUID();
                    iVar2 = this.DMLNBJEIOFG[iVar8];
                    pPVar6.Play(iVar3, iVar2, this.JBMHLKKICAG, this.FEHBLIEOIKF, this.MGJLADPGLFP, FFAOHBLHMNE, (this.CJIENGEGLPA) != (false), 0);
                    iVar8 = (iVar8) + (1);
                }
            }
        }
        else
        {
            pLVar9 = this.NNAHCJADDMG.mFireProjectileList;
            pLVar9.Add(pPVar6);
            iVar3 = this.GetUID();
            pPVar6.Play(iVar3, this.BKMHMGGJMHI, this.JBMHLKKICAG, this.FEHBLIEOIKF, this.MGJLADPGLFP, FFAOHBLHMNE, (this.CJIENGEGLPA) != (false), 0);
        }
        return;
    }

    public void PlaySpellEffectsForMutation()
    {
        bool bVar2;
        bool bVar3;
        bool bVar4;
        ESPELL_TYPE sVar5;
        EREMAIN_EFFECT_ATTACH_TYPE iVar6;
        ESPELL_ANIMATION_TYPE uVar7;
        EffectData this_00;
        bool bVar8;
        int iVar9;
        BattlePawn OEOJJLABFMK;
        BattlePawn LBGLNKLKCMK;
        int IDMNGAEOCBB;
        float fVar11;
        float fVar14;
        float fVar15;
        float fVar16;
        Vector3 VVar17;
        Vector3 GHAOEPKGFLJ;
        AppliedSpellStr GStack_258;
        float fVar12;
        float fVar13;

        iVar9 = this.GetAppliedSpellCount();
        if ((iVar9) < (1))
        {
            bVar2 = false;
            bVar4 = false;
            bVar3 = false;
        }
        else
        {
            bVar3 = false;
            bVar4 = false;
            bVar2 = false;
            IDMNGAEOCBB = 0;
            do
            {
                GStack_258 = this.GetAppliedSpell(IDMNGAEOCBB);
                this_00 = GStack_258.mKeepEffect;
                uVar7 = GStack_258.mResourceTable.mAnimationTypeEnum;
                iVar6 = GStack_258.mResourceTable.mKeepEffectAttachTypeEnum;
                sVar5 = GStack_258.mSpellInfo.mTypeEnum;
                bVar8 = this_00 != null;
                if (bVar8)
                {
                    bVar8 = this_00.GetIsPlaying();
                    if (!(bVar8))
                    {
                        if ((iVar6) == EREMAIN_EFFECT_ATTACH_TYPE.DEFAULT)
                        {
                            VVar17 = Vector3.zero;
                            fVar13 = VVar17.z;
                            fVar12 = VVar17.y;
                            fVar11 = VVar17.x;
                            OEOJJLABFMK = this.GetBattlePawnReference();
                            LBGLNKLKCMK = this.GetBattlePawnReference();
                            fVar14 = this.MKDMDIENKFG.x;
                            fVar15 = this.MKDMDIENKFG.y;
                            fVar16 = this.MKDMDIENKFG.z;
                        }
                        else
                        {
                            VVar17 = Vector3.zero;
                            fVar13 = VVar17.z;
                            fVar12 = VVar17.y;
                            fVar11 = VVar17.x;
                            OEOJJLABFMK = this.GetBattlePawnReference();
                            LBGLNKLKCMK = this.GetBattlePawnReference();
                            fVar14 = 0.0f;
                            fVar15 = 0.0f;
                            fVar16 = 0.0f;
                        }
                        VVar17.y = fVar12;
                        VVar17.x = fVar11;
                        VVar17.z = fVar13;
                        GHAOEPKGFLJ.y = fVar15;
                        GHAOEPKGFLJ.x = fVar14;
                        GHAOEPKGFLJ.z = fVar16;
                        this_00.Play_2(null, string.Empty, VVar17, OEOJJLABFMK, LBGLNKLKCMK, 1.0f, GHAOEPKGFLJ, false, null);
                    }
                }
                if ((uVar7) == ESPELL_ANIMATION_TYPE.FREEZE_ANIMATION)
                {
                    if ((sVar5) == ESPELL_TYPE.FREEZE)
                    {
                        bVar3 = true;
                    }
                    else
                    {
                        bVar4 = (bVar4) || ((sVar5) == ESPELL_TYPE.STONE);
                    }
                }
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                bVar2 = (bVar2) || ((uVar7) == ESPELL_ANIMATION_TYPE.STUN_ANIMTION);
            } while ((iVar9) != (IDMNGAEOCBB));
        }
        if ((bVar4) || (bVar3))
        {
            this.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.FREEZE, false, 0, 0.0f);
            if (bVar3)
            {
                this.PlayShader_Freeze();
            }
            else if (bVar4)
            {
                this.PlayShader_Stone();
            }
        }
        else if (bVar2)
        {
            this.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STUN, false, 0, 0.0f);
        }
        return;
    }

    public void SetScreenEffect(GameDefine.ESCREEN_DIRECTION_TYPE GFDCMHJJHFD)
    {
        GameDefine.ESCREEN_DIRECTION_TYPE GVar1;
        bool bVar2;
        Color fVar4;
        Color MHKJKPCCFEC;

        bVar2 = this.IsDead();
        if (!(bVar2))
        {
            GVar1 = GFDCMHJJHFD;
            if ((GVar1) == (GameDefine.ESCREEN_DIRECTION_TYPE.HIDE))
            {
                this.SetVisible(false);
                return;
            }
            if ((GVar1) == (GameDefine.ESCREEN_DIRECTION_TYPE.DIMMED))
            {
                fVar4 = GameDefine.BRIGHTNESS_HALF;
            }
            else
            {
                if ((GVar1) != (GameDefine.ESCREEN_DIRECTION_TYPE.NONE))
                {
                    return;
                }
                this.SetVisible(true);
                fVar4 = GameDefine.BRIGHTNESS_NORMAL;
            }
            MHKJKPCCFEC = fVar4;
            this.ChangeVertexColor(MHKJKPCCFEC);
            return;
        }
        return;
    }

    public void SetSelectTargetUID(int OHELABPBHEN)
    {
        this.BKMHMGGJMHI = OHELABPBHEN;
        return;
    }

    public void StopSpellEffectsForMutation()
    {
        EffectData this_00;
        bool bVar1;
        int iVar2;
        Stage this_01;
        int IDMNGAEOCBB;
        AppliedSpellStr GStack_1f8;

        iVar2 = this.GetAppliedSpellCount();
        if ((0) < (iVar2))
        {
            IDMNGAEOCBB = 0;
            do
            {
                GStack_1f8 = this.GetAppliedSpell(IDMNGAEOCBB);
                this_00 = GStack_1f8.mKeepEffect;
                bVar1 = this_00 != null;
                if (bVar1)
                {
                    this_00.Stop(false);
                }
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            } while ((iVar2) != (IDMNGAEOCBB));
        }
        this.SetRimColorValue_Base();
        this.HideTargetMarkAll();
        this_01 = Stage.Instance;
        this_01.HideTileTargetMarkAll();
        this.SetVisibleEffect_Selectable(false);
        return;
    }

    public void ActivatePassiveSkill_EachHit(bool EDIFHAKIJBE, int PGEGPHLCPMC, int OPDMOBPPOEK, int GNAKMFPEHFP, List<int> JDKIJCPHLCC, List<int> BJKDLHDBFCJ)
    {
        GameDefine.ESKILL_TIMING_TYPE LKFKPBKBGJL;

        if (!(EDIFHAKIJBE))
        {
            LKFKPBKBGJL = GameDefine.ESKILL_TIMING_TYPE.DAMAGE_EVENT;
        }
        else
        {
            this.InnerActivatePassiveSkill(GameDefine.ESKILL_TIMING_TYPE.FINAL_DAMAGE_EVENT, true, PGEGPHLCPMC, OPDMOBPPOEK, GNAKMFPEHFP, JDKIJCPHLCC, BJKDLHDBFCJ, true);
            LKFKPBKBGJL = GameDefine.ESKILL_TIMING_TYPE.FINAL_ALL_DAMAGE_EVENT;
        }
        this.InnerActivatePassiveSkill(LKFKPBKBGJL, EDIFHAKIJBE, PGEGPHLCPMC, OPDMOBPPOEK, GNAKMFPEHFP, JDKIJCPHLCC, BJKDLHDBFCJ, true);
        return;
    }

    public void AddChainLightningTargetDistance(int GGGHHCKPINN)
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager pBVar3;
        BattlePawn pBVar4;
        int index;
        List<int> this_00;
        List<int> this_01;
        float CHKDNOKBDLG;
        float PFKIODBENCG;
        float JKLEDIJFONH;
        Vector2 b;
        Vector2 VVar5;
        Vector2 VVar6;
        Vector2 a;
        Vector2 HEAMAJMIFME;
        Vector2 KOEPMBFIDDO;
        int local_94;

        local_94 = 0;
        PFKIODBENCG = int.MaxValue;
        index = 0;
        CHKDNOKBDLG = PFKIODBENCG;
        JKLEDIJFONH = PFKIODBENCG;
        do
        {
            iVar2 = this.DMLNBJEIOFG.Count;
            this_01 = this.DMLNBJEIOFG;
            this_00 = this.ANIANKGAHCO;
            if ((iVar2) <= (index))
            {
                iVar2 = this_01[local_94];
                this_00.Add(iVar2);
                return;
            }
            iVar2 = this_01[index];
            bVar1 = this_00.Contains(iVar2);
            if (!(bVar1))
            {
                pBVar3 = BattlePartyManager.Instance;
                pBVar4 = pBVar3.GetPawnByUID(GGGHHCKPINN, true);
                VVar5 = pBVar4.GetCurrent2DPosition();
                pBVar3 = BattlePartyManager.Instance;
                iVar2 = this.DMLNBJEIOFG[index];
                pBVar4 = pBVar3.GetPawnByUID(iVar2, false);
                VVar6 = pBVar4.GetCurrent2DPosition();
                HEAMAJMIFME = VVar5;
                KOEPMBFIDDO = VVar6;
                bVar1 = pBVar4.IsNearChainLightningDistance(CHKDNOKBDLG, JKLEDIJFONH, PFKIODBENCG, HEAMAJMIFME, KOEPMBFIDDO);
                if (bVar1)
                {
                    b = KOEPMBFIDDO;
                    a = HEAMAJMIFME;
                    CHKDNOKBDLG = Vector2.Distance(a, b);
                    JKLEDIJFONH = (KOEPMBFIDDO.x) - (HEAMAJMIFME.x);
                    PFKIODBENCG = (VVar6.y) - (VVar5.y);
                    local_94 = index;
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public void ChangeVertexColor(Color MHKJKPCCFEC)
    {
        int iVar1;
        SkinnedMeshRenderer pDVar2;
        Mesh pMVar3;
        Color[] pCVar4;
        int iVar6;
        int uVar7;

        iVar6 = 0;
        while (true)
        {
            iVar1 = this.LHFOMFAIACE.Count;
            if ((iVar1) <= (iVar6))
            {
                break;
            }
            pDVar2 = this.LHFOMFAIACE[iVar6];
            pMVar3 = pDVar2.sharedMesh;
            iVar1 = pMVar3.vertexCount;
            pCVar4 = new Color[iVar1];
            uVar7 = 0;
            while (true)
            {
                iVar1 = pMVar3.vertexCount;
                if ((iVar1) <= (uVar7))
                {
                    break;
                }
                pCVar4[uVar7] = MHKJKPCCFEC;
                uVar7 = (uVar7) + (1);
            }
            pMVar3.colors = pCVar4;
            iVar6 = (iVar6) + (1);
        }
        iVar6 = 0;
        while (true)
        {
            iVar1 = this.HCFKIGPIGOO.Count;
            if ((iVar1) <= (iVar6))
            {
                return;
            }
            pDVar2 = this.HCFKIGPIGOO[iVar6];
            if ((pDVar2) == (null))
            {
                break;
            }
            pMVar3 = pDVar2.sharedMesh;
            iVar1 = pMVar3.vertexCount;
            pCVar4 = new Color[iVar1];
            uVar7 = 0;
            while (true)
            {
                iVar1 = pMVar3.vertexCount;
                if ((iVar1) <= (uVar7))
                {
                    break;
                }
                pCVar4[uVar7] = MHKJKPCCFEC;
                uVar7 = (uVar7) + (1);
            }
            pMVar3.colors = pCVar4;
            iVar6 = (iVar6) + (1);
        }
    }

    public void CopyAppliedSpell(BattlePawn AJJEPFPPHON)
    {
        int uVar1;
        int iVar2;
        StringBuilder this_00;
        IDictionary<int, AppliedSpellStr> pIVar9;
        int IDMNGAEOCBB;
        AppliedSpellStr GStack_590;
        AppliedSpellStr local_3d8;
        StringBuilder local_220;

        local_220 = null;
        local_3d8 = new();
        pIVar9 = this.JJOEMLCGIMD;
        pIVar9.Clear();
        iVar2 = AJJEPFPPHON.GetAppliedSpellCount();
        this_00 = new();
        IDMNGAEOCBB = 0;
        local_220 = this_00;
        do
        {
            if ((iVar2) <= (IDMNGAEOCBB))
            {
                this.GJKDCMJNDBP = AJJEPFPPHON.GJKDCMJNDBP;
                return;
            }
            GStack_590 = AJJEPFPPHON.GetAppliedSpell(IDMNGAEOCBB);
            local_3d8 = GStack_590;
            this.InnerApplySpell(local_3d8, local_3d8.mSkillTargetCount, local_220, (local_3d8.mIsCoopAttack) != (false));
            uVar1 = local_3d8.mUID;
            pIVar9 = this.JJOEMLCGIMD;
            var auStack_748 = local_3d8;
            var auStack_900 = auStack_748;
            pIVar9.Add(uVar1, auStack_900);
            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
        } while (true);
    }

    public Vector2 GetRevivalPosition_Default(AppliedSpellStr JKAPBKMDFHI, bool GAMBFDGEBBO)
    {
        Vector2 pVVar1;
        Vector2 lhs;
        Vector2 a;
        Vector2 a_00;
        Vector2 VVar2;
        int iVar3;
        bool bVar4;
        int iVar5;
        BattlePartyManager this_00;
        BattlePawn pBVar6;
        Stage pSVar7;
        List<Vector2> this_01;
        List<Vector2> pLVar8;
        RandomClass this_02;
        int iVar9;
        int iVar10;
        float fVar11;
        float fVar12;
        Vector2 VVar13;
        Vector2 local_88;

        this_00 = BattlePartyManager.Instance;
        pBVar6 = this_00.GetPawnByUID(JKAPBKMDFHI.mSourcePawnUID, false);
        pVVar1 = pBVar6.LGJNABFPJOO;
        VVar2 = pVVar1;
        a_00 = pVVar1;
        a = pVVar1;
        lhs = pVVar1;
        VVar13 = pVVar1;
        if (GAMBFDGEBBO)
        {
            pSVar7 = Stage.Instance;
            iVar5 = pSVar7.GetCurrentMapTile(VVar13);
            if ((iVar5) < (1))
            {
                return VVar2;
            }
        }
        this_01 = new();
        pLVar8 = BattleUtility.GetTilePositionList();
        iVar9 = 0;
        while (true)
        {
            iVar5 = pLVar8.Count;
            if ((iVar5) <= (iVar9))
            {
                break;
            }
            VVar13 = pLVar8[iVar9];
            bVar4 = lhs != VVar13;
            if (bVar4)
            {
                pSVar7 = Stage.Instance;
                iVar5 = pSVar7.GetCurrentMapTile(VVar13);
                if ((iVar5) < (1))
                {
                    this_01.Add(VVar13);
                }
            }
            iVar9 = (iVar9) + (1);
        }
        fVar12 = 10000.0f;
        iVar9 = 0;
        iVar10 = -(1);
        while (true)
        {
            iVar5 = this_01.Count;
            if ((iVar5) <= (iVar9))
            {
                break;
            }
            VVar13 = this_01[iVar9];
            fVar11 = Vector2.Distance(a, VVar13);
            iVar3 = iVar9;
            if ((fVar12) <= (fVar11))
            {
                fVar11 = fVar12;
                iVar3 = iVar10;
            }
            iVar10 = iVar3;
            fVar12 = fVar11;
            iVar9 = (iVar9) + (1);
        }
        if ((-(1)) < (iVar10))
        {
            pLVar8 = new();
            iVar9 = 0;
            while (true)
            {
                iVar5 = this_01.Count;
                if ((iVar5) <= (iVar9))
                {
                    break;
                }
                VVar13 = this_01[iVar9];
                fVar11 = Vector2.Distance(a_00, VVar13);
                if ((fVar11) == (fVar12))
                {
                    VVar13 = this_01[iVar9];
                    pLVar8.Add(VVar13);
                }
                iVar9 = (iVar9) + (1);
            }
            iVar5 = pLVar8.Count;
            if ((iVar5) != (0))
            {
                this_02 = RandomClass.Instance;
                iVar5 = pLVar8.Count;
                iVar5 = this_02.Random_BaseInt(0, iVar5, true);
                if ((pLVar8) != (null))
                {
                    VVar13 = pLVar8[iVar5];
                    return VVar13;
                }
            }
        }
        local_88 = new(-1, -1);
        return local_88;
    }

    public void GotoState_DamageDirection(DamageStr OHHLEPDKMCN, DamageDirectionInfoStr ANPCCBNNFFI, bool EDIFHAKIJBE)
    {
        ESPELL_TEXT_SHOW_TYPE bVar1;
        bool bVar2;
        int iVar3;
        int CKNCLBKBLOG;
        BattlePartyManager this_00;
        TableManager pTVar4;
        UI_Battle pUVar5;
        BattlePawn pBVar6;
        bool uVar7;
        string pSVar8;
        IEnumerator routine;
        Coroutine pCVar9;
        DamageDirectionInfoStr local_3a0;
        DamageStr GStack_370;
        DamageStr GStack_328;

        this_00 = BattlePartyManager.Instance;
        iVar3 = this.GetPartyUID();
        bVar2 = this_00.IsEnableTurnParty(iVar3);
        if (bVar2)
        {
            this.NNAHCJADDMG.mIsForceMove = true;
        }
        else
        {
            this.HGFMODNPJIB.mIsForceMove = true;
        }
        if (((0) < (OHHLEPDKMCN.mDamageValue)) && ((0) < (OHHLEPDKMCN.mSpellTableID)))
        {
            this.PlayDamageEffect(OHHLEPDKMCN);
            pTVar4 = TableManager.Instance;
            var auStack_170 = pTVar4.GetSpellTable(OHHLEPDKMCN.mSpellTableID);
            bVar1 = auStack_170.mTextShowTypeEnum_WhenDamageState;
            var local_80 = auStack_170;
            pUVar5 = UI_Battle.Instance;
            pBVar6 = this.GetBattlePawnReference();
            var pDStack_190 = local_80;
            iVar3 = OHHLEPDKMCN.mDamageValue;
            var auStack_208 = OHHLEPDKMCN;
            var pDStack_250 = pDStack_190;
            var GStack_298 = auStack_208;
            pUVar5.ShowSpellTextByShowType(bVar1, pBVar6, pDStack_250, iVar3, GStack_298);
        }
        if ((OHHLEPDKMCN.mShowSpellTextDictionary) != (null))
        {
            var auStack_170 = OHHLEPDKMCN.mShowSpellTextDictionary.GetEnumerator();
            var local_d0 = auStack_170;
            uVar7 = local_d0.MoveNext();
            while (uVar7)
            {
                pTVar4 = TableManager.Instance;
                var local_128 = local_d0.Current;
                CKNCLBKBLOG = local_128.Key;
                var auStack_170_sp = pTVar4.GetSpellTable(CKNCLBKBLOG);
                bVar1 = auStack_170_sp.mTextShowTypeEnum_WhenDamageState;
                var local_f0 = auStack_170_sp;
                pUVar5 = UI_Battle.Instance;
                pBVar6 = this.GetBattlePawnReference();
                var pDStack_190 = local_f0;
                iVar3 = OHHLEPDKMCN.mDamageValue;
                var auStack_208 = OHHLEPDKMCN;
                var pDStack_2e0 = pDStack_190;
                GStack_328 = auStack_208;
                pUVar5.ShowSpellTextByShowType(bVar1, pBVar6, pDStack_2e0, iVar3, GStack_328);
                uVar7 = local_d0.MoveNext();
            }
        }
        this.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.DAMAGE_DIRECTION, true, 0, 0.0f);
        pSVar8 = this.name;
        pSVar8 = string.Concat("StartCoroutine DamageDirection 1: ", pSVar8);
        LogClass.DebugLog(pSVar8, LogClass.EDEBUG_CATEGORY.DEBUG_BATTLE, 0, null);
        if ((this.IHHIDEFPDJB) != (null))
        {
            this.StopCoroutine(this.IHHIDEFPDJB);
        }
        GStack_370 = OHHLEPDKMCN;
        local_3a0 = ANPCCBNNFFI;
        routine = this.DamageDirection(GStack_370, local_3a0);
        pCVar9 = this.StartCoroutine(routine);
        this.IHHIDEFPDJB = pCVar9;
        return;
    }

    public void GotoState_StartCounterAttack(int JAGFKANNONE)
    {
        int LAGADCPBHJG;
        BattlePartyManager this_00;
        List<int> this_01;
        Vector2 local_38;

        this_00 = BattlePartyManager.Instance;
        LAGADCPBHJG = this.GetUID();
        this_00.AddAttackerUIDList_ThisTurn(LAGADCPBHJG);
        this.SetCurrentActiveSkillIndex(0, true, false);
        this_01 = this.DMLNBJEIOFG;
        this.EMMBLDAMCAD = true;
        this.FEHBLIEOIKF = -(1);
        this.NNAHCJADDMG.mIsDoingAttack = true;
        this_01.Clear();
        this.DMLNBJEIOFG.Add(JAGFKANNONE);
        local_38 = new(-1, -1);
        this.GotoState_StartActiveSkill(JAGFKANNONE, false, local_38);
        Inlined.FUN_01df8fe4(ref this.HGFMODNPJIB);
        return;
    }

    public bool InnerActivatePassiveSkill(GameDefine.ESKILL_TIMING_TYPE LKFKPBKBGJL, bool EDIFHAKIJBE, int PGEGPHLCPMC, int OPDMOBPPOEK, int GNAKMFPEHFP, List<int> JDKIJCPHLCC, List<int> BJKDLHDBFCJ, bool HPKHCPOACJM)
    {
        List<SkillHitInfoStr> this_00;
        bool bVar1;
        int iVar2;
        int iVar3;
        int uVar4;
        EPARTY_TYPE ALPCFOBOJJK;
        int uVar5;
        int uVar6;
        TableManager pTVar7;
        SkillHitInfoStr this_01;
        BattlePartyManager pBVar8;
        BattlePawn pBVar9;
        List<int> this_02;
        RandomClass this_03;
        BattlePawnSkillStr pGVar10;
        int index;
        BattleParty NPOJGFKGIFE;
        int local_374;
        int local_360;
        bool local_35c = false;
        SpellTableStr GStack_358;
        List<SkillHitInfoStr> local_2f0;
        BattlePawnSkillStr local_268;
        BattlePawnSkillStr local_1c0;
        BattlePawnSkillStr local_118;
        List<int> local_70;
        List<int> local_68;
        BattlePawnSkillStr local_310;
        SkillTableLevelDataStr local_310_tb;
        SkillTableStr local_310_sk;

        var pMVar13 = PGEGPHLCPMC;
        local_70 = BJKDLHDBFCJ;
        local_68 = JDKIJCPHLCC;
        local_118 = new();
        local_1c0 = new();
        local_268 = new();
        if (((ESKILL_TIMING_TYPE.DOING_APPLY_DAMAGE) >= LKFKPBKBGJL))
        {
            local_35c = true;
        }
        if (
            ((ESKILL_TIMING_TYPE.DOING_APPLY_DAMAGE) < LKFKPBKBGJL) 
            || (LKFKPBKBGJL == ESKILL_TIMING_TYPE.PRE_MISSION_CHECK) 
            || (LKFKPBKBGJL == ESKILL_TIMING_TYPE.REFLECT) 
            || (LKFKPBKBGJL == ESKILL_TIMING_TYPE.DOING_APPLY_DAMAGE)
        )
        {
            bVar1 = this.IsDead();
            local_35c = false;
            if (bVar1)
            {
                return false;
            }
        }
        var local_380 = new List<int>();
        iVar2 = this.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ALL);
        local_360 = OPDMOBPPOEK;
        if ((0) < (iVar2))
        {
            uVar5 = 0;
            do
            {
                local_310 = this.GetNormalSkill(uVar5, GameDefine.ESKILL_DIVIDE_TYPE.ALL);
                local_118 = local_310;
                if (((local_118.mIsPassive) != (false)) && ((local_118.mCoolTime_Current) < (1)))
                {
                    pGVar10 = local_118;
                    bVar1 = this.CheckSkill_Terms(pGVar10, LKFKPBKBGJL);
                    if ((bVar1) && (((local_118.mUseLimitCount) < (1)) || ((local_118.mAppliedCount) < (local_118.mUseLimitCount))))
                    {
                        pGVar10 = local_118;
                        bVar1 = this.CheckChainSkill(pGVar10);
                        if (bVar1)
                        {
                            pGVar10 = local_118;
                            bVar1 = this.CheckSkill_Rate(pGVar10);
                            if (bVar1)
                            {
                                bVar1 = this.IsCanUseSkill(local_35c, false);
                                if (!(bVar1))
                                {
                                    pTVar7 = TableManager.Instance;
                                    local_310_sk = pTVar7.GetSkillTable(local_118.mTableID);
                                    if ((local_310_sk.mIsUsingBlockedMez) != (false))
                                    {
                                        uVar5 = (uVar5) + (1);
                                        continue;
                                    }
                                }
                                if ((((local_118.mTargetTypeEnum) != ESKILL_TARGET_TYPE.CURRENT_TURN_CHAR_USE_ATTACK_SKILL_TARGET) || ((local_68) == (null))) || ((BJKDLHDBFCJ) == (null)))
                                {
                                    this.CheckSkill_Target(local_118, local_68, local_70);
                                    BJKDLHDBFCJ = local_70;
                                }
                                iVar3 = BJKDLHDBFCJ.Count;
                                if ((0) < (iVar3))
                                {
                                    if ((LKFKPBKBGJL == ESKILL_TIMING_TYPE.TURN_START_1 || LKFKPBKBGJL == ESKILL_TIMING_TYPE.TURN_END_3 || LKFKPBKBGJL == ESKILL_TIMING_TYPE.DAMAGED_TARGET_PARTY) 
                                        && ((local_118.mTypeEnum) == ESKILL_TYPE.PASSIVE_USE_NORMAL_SKILL))
                                    {
                                        pTVar7 = TableManager.Instance;
                                        local_310_tb = pTVar7.GetSkillTableLevelData(local_118.mTableID, local_118.mLevel);
                                        this_00 = local_310_tb.mHitInfoList;
                                        pTVar7 = TableManager.Instance;
                                        this_01 = this_00[0];
                                        uVar4 = this_01.mSpellTableIDList[0];
                                        GStack_358 = pTVar7.GetSpellTable(uVar4);
                                        switch (GStack_358.mTypeEnum)
                                        {
                                            case ESPELL_TYPE.PASSIVE_USE_ACTIVE_SKILL_1:
                                                local_374 = 0;
                                                local_380 = BJKDLHDBFCJ;
                                                goto LAB_016f7a44;
                                            case ESPELL_TYPE.PASSIVE_USE_ACTIVE_SKILL_2:
                                                local_374 = 1;
                                                local_380 = BJKDLHDBFCJ;
                                                goto LAB_016f7a44;
                                            case ESPELL_TYPE.PASSIVE_USE_ACTIVE_SKILL_3:
                                                local_374 = 2;
                                                local_380 = BJKDLHDBFCJ;
                                                goto LAB_016f7a44;
                                            case ESPELL_TYPE.PASSIVE_USE_ACTIVE_SKILL_4:
                                                local_374 = 3;
                                                local_380 = BJKDLHDBFCJ;
                                                goto LAB_016f7a44;
                                            case ESPELL_TYPE.PASSIVE_USE_ACTIVE_SKILL_5:
                                                local_374 = 4;
                                                local_380 = BJKDLHDBFCJ;
                                                goto LAB_016f7a44;
                                        }
                                    }
                                    if (((pMVar13) | (local_360)) < (0))
                                    {
                                        uVar4 = this.GetUID();
                                        pMVar13 = uVar4;
                                        local_360 = uVar5;
                                    }
                                    this.InnerActivateSkill(local_118, local_68, BJKDLHDBFCJ, 0, EDIFHAKIJBE, pMVar13, local_360, GNAKMFPEHFP, false, HPKHCPOACJM);
                                    this.AddAppliedCount_NormalSkill(uVar5);
                                    this.ResetOriginNormalSkillCurrentCoolTime(uVar5);
                                }
                            }
                        }
                    }
                }
                uVar5 = (uVar5) + (1);
            } while ((uVar5) < (iVar2));
        }
        local_374 = -(1);
    LAB_016f7a44:
        iVar2 = this.GetEquipmentSkillCount();
        if ((0) < (iVar2))
        {
            uVar5 = 0;
            do
            {
                local_310 = this.GetEquipmentSkill(uVar5);
                local_1c0 = local_310;
                if ((local_1c0.mIsPassive) != (false))
                {
                    pGVar10 = local_1c0;
                    bVar1 = this.CheckSkill_Terms(pGVar10, LKFKPBKBGJL);
                    if ((bVar1) && (((local_1c0.mUseLimitCount) < (1)) || ((local_1c0.mAppliedCount) < (local_1c0.mUseLimitCount))))
                    {
                        pGVar10 = local_1c0;
                        bVar1 = this.CheckChainSkill(pGVar10);
                        if (bVar1)
                        {
                            pGVar10 = local_1c0;
                            bVar1 = this.CheckSkill_Rate(pGVar10);
                            if (bVar1)
                            {
                                bVar1 = this.IsCanUseSkill(local_35c, false);
                                if (!(bVar1))
                                {
                                    pTVar7 = TableManager.Instance;
                                    local_310_sk = pTVar7.GetSkillTable(local_1c0.mTableID);
                                    if ((local_310_sk.mIsUsingBlockedMez) != (false))
                                    {
                                        uVar5 = (uVar5) + (1);
                                        iVar2 = this.GetEquipmentSkillCount();
                                        continue;
                                    }
                                }
                                if ((((local_1c0.mTargetTypeEnum) != ESKILL_TARGET_TYPE.CURRENT_TURN_CHAR_USE_ATTACK_SKILL_TARGET) || ((local_68) == (null))) || ((BJKDLHDBFCJ) == (null)))
                                {
                                    this.CheckSkill_Target(local_1c0, local_68, local_70);
                                    BJKDLHDBFCJ = local_70;
                                }
                                iVar2 = BJKDLHDBFCJ.Count;
                                if ((0) < (iVar2))
                                {
                                    if (((pMVar13) | (local_360)) < (0))
                                    {
                                        uVar4 = this.GetUID();
                                        pMVar13 = uVar4;
                                        local_360 = uVar5;
                                    }
                                    this.InnerActivateSkill(local_1c0, local_68, BJKDLHDBFCJ, 0, EDIFHAKIJBE, pMVar13, local_360, GNAKMFPEHFP, false, true);
                                    this.AddAppliedCount_EquipmentSkill(uVar5);
                                    this.ResetOriginEquipmentSkillCurrentCoolTime(uVar5);
                                }
                            }
                        }
                    }
                }
                uVar5 = (uVar5) + (1);
                iVar2 = this.GetEquipmentSkillCount();
            } while ((uVar5) < (iVar2));
        }
        if ((pMVar13) != (0))
        {
            pBVar8 = BattlePartyManager.Instance;
            pBVar9 = pBVar8.GetPawnByUID(pMVar13, false);
            if (LKFKPBKBGJL == ESKILL_TIMING_TYPE.FINAL_DAMAGE_EVENT)
            {
                iVar2 = this.GetUID();
                if (((iVar2) == (pBVar9.BKMHMGGJMHI)) && !IsDead())
                {
                    pBVar8 = BattlePartyManager.Instance;
                    ALPCFOBOJJK = this.GetPartyType();
                    this_02 = pBVar8.GetCurrentRoundFriendAllPawnUIDList(ALPCFOBOJJK, false);
                    index = 0;
                    while (true)
                    {
                        iVar2 = this_02.Count;
                        if ((iVar2) <= (index))
                        {
                            break;
                        }
                        pBVar8 = BattlePartyManager.Instance;
                        iVar2 = this_02[index];
                        pBVar9 = pBVar8.GetPawnByUID(iVar2, false);
                        bVar1 = pBVar9 == null;
                        if (!(bVar1))
                        {
                            bVar1 = this == pBVar9;
                            if (!(bVar1))
                            {
                                uVar5 = pBVar9.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ALL);
                                if ((0) < (uVar5))
                                {
                                    uVar4 = 0;
                                    do
                                    {
                                        local_310 = pBVar9.GetNormalSkill(uVar4, GameDefine.ESKILL_DIVIDE_TYPE.ALL);
                                        local_268 = local_310;
                                        if ((((local_268.mCoolTime_Current) < (1)) && ((local_268.mIsPassive) != (false))) && ((local_268.mTermsEnum) == ESKILL_TERMS_TYPE.MY_MEMBER_DAMAGED_IN_CURRENT_TURN))
                                        {
                                            if (((local_268.mUseLimitCount) < (1)) || ((local_268.mAppliedCount) < (local_268.mUseLimitCount)))
                                            {
                                                if ((local_268.mChainSkillType) == ECHAIN_SKILL_TYPE.NORMAL)
                                                {
                                                    bVar1 = pBVar9.IsAppliedSpell(GameDefine.ESPELL_TYPE.IGNORE_CHAIN_SKILL, false);
                                                    if (bVar1)
                                                    {
                                                        uVar4 = (uVar4) + (1);
                                                        continue;
                                                    }
                                                }
                                                bVar1 = pBVar9.CheckChainSkill(local_268);
                                                if (bVar1)
                                                {
                                                    bVar1 = pBVar9.IsCanUseSkill(local_35c, false);
                                                    if (!(bVar1))
                                                    {
                                                        pTVar7 = TableManager.Instance;
                                                        local_310_sk = pTVar7.GetSkillTable(local_268.mTableID);
                                                        if (local_310_sk.mIsUsingBlockedMez != (false))
                                                        {
                                                            uVar4 = (uVar4) + (1);
                                                            continue;
                                                        }
                                                    }
                                                    if ((((local_268.mTargetTypeEnum) != ESKILL_TARGET_TYPE.CURRENT_TURN_CHAR_USE_ATTACK_SKILL_TARGET) || ((local_68) == (null))) || ((BJKDLHDBFCJ) == (null)))
                                                    {
                                                        pBVar9.CheckSkill_Target(local_268, local_68, local_70);
                                                        BJKDLHDBFCJ = local_70;
                                                    }
                                                    iVar2 = BJKDLHDBFCJ.Count;
                                                    if ((0) < (iVar2))
                                                    {
                                                        iVar2 = this.GetUID();
                                                        pBVar9.EPFIGILHDNA = iVar2;
                                                        if (((pMVar13) | (local_360)) < (0))
                                                        {
                                                            uVar6 = this.GetUID();
                                                            pMVar13 = uVar6;
                                                            local_360 = uVar4;
                                                        }
                                                        pBVar9.InnerActivateSkill(local_268, local_68, BJKDLHDBFCJ, 0, EDIFHAKIJBE, pMVar13, local_360, GNAKMFPEHFP, false, true);
                                                        pBVar9.AddAppliedCount_NormalSkill(uVar4);
                                                        pBVar9.ResetOriginNormalSkillCurrentCoolTime(uVar4);
                                                    }
                                                }
                                            }
                                        }
                                    } while ((uVar5) != (uVar4));
                                }
                            }
                        }
                        index = (index) + (1);
                    }
                }
            }
        }
        if ((local_374) < (0))
        {
            bVar1 = false;
        }
        else
        {
            this_03 = RandomClass.Instance;
            iVar2 = local_380.Count;
            iVar2 = this_03.Random_BaseInt(0, iVar2, true);
            this.SetCurrentActiveSkillIndex(local_374, false, true);
            this.LEKIMCPDPCN = true;
            pBVar8 = BattlePartyManager.Instance;
            NPOJGFKGIFE = this.NJOPLFPJECE;
            iVar3 = this.GetUID();
            iVar2 = local_380[iVar2];
            var local_310_vec = new Vector2(-1, -1);
            bVar1 = true;
            pBVar8.NotifyBattleDecideEnd(NPOJGFKGIFE, iVar3, iVar2, local_374, local_310_vec, false, true, false);
        }
        return bVar1;
    }

    public void InnerActivateSkill(BattlePawnSkillStr JLAEHBJFNMH, List<int> JDKIJCPHLCC, List<int> BJKDLHDBFCJ, int KLFCMDMDJDE, bool EDIFHAKIJBE, int PGEGPHLCPMC, int OPDMOBPPOEK, int GNAKMFPEHFP, bool KDODIOJICAM, bool HPKHCPOACJM)
    {
        bool bVar1;
        int iVar2;
        int uVar3;
        string pSVar4;
        List<BattlePawnSpellStr> this_00;
        List<BattlePawn> this_01;
        BattlePartyManager pBVar5;
        List<BattlePawn> this_02;
        BattleParty this_03;
        BattlePawn pBVar6;
        BattlePawnStatus this_04;
        BattlePawn.EPRESPELL_APPLIED_TYPE AGNALDKKOLE;
        List<int> pLVar8;
        List<int> ppLVar10;
        int iVar11;
        BattlePawnSpellStr local_108;
        int local_b8;
        int local_b4;
        BattlePawnSpellStr MStack_b0;
        BattlePawnSpellStr pMVar7;

        if ((KLFCMDMDJDE) < (0))
        {
            pSVar4 = this.name;
            var local_108_i = JLAEHBJFNMH.mTableID;
            local_b4 = KLFCMDMDJDE;
            local_b8 = JLAEHBJFNMH.mSpellList.Count;
            pSVar4 = UtilityClass.StrFormat("Error in InnerActivateSkill: {0}, SkillID: {1}, skillHitIndex: {2}, skill.mSpellList.Count: {3}", pSVar4, local_108_i, local_b4, local_b8);
            LogClass.DebugLogError(pSVar4, null);
        }
        else
        {
            iVar2 = JLAEHBJFNMH.mSpellList.Count;
            if ((iVar2) <= (KLFCMDMDJDE))
            {
                pSVar4 = this.name;
                var local_108_i = JLAEHBJFNMH.mTableID;
                local_b4 = KLFCMDMDJDE;
                local_b8 = JLAEHBJFNMH.mSpellList.Count;
                pSVar4 = UtilityClass.StrFormat("Error in InnerActivateSkill: {0}, SkillID: {1}, skillHitIndex: {2}, skill.mSpellList.Count: {3}", pSVar4, local_108_i, local_b4, local_b8);
                LogClass.DebugLogError(pSVar4, null);
            }
            iVar2 = JLAEHBJFNMH.mSpellList.Count;
            if ((iVar2) == (0))
            {
                pSVar4 = this.name;
                var local_108_i = JLAEHBJFNMH.mTableID;
                local_b4 = KLFCMDMDJDE;
                local_b8 = JLAEHBJFNMH.mSpellList.Count;
                pSVar4 = UtilityClass.StrFormat("Error in InnerActivateSkill: {0}, SkillID: {1}, skillHitIndex: {2}, skill.mSpellList.Count: {3}", pSVar4, local_108_i, local_b4, local_b8);
                LogClass.DebugLogError(pSVar4, null);
            }
        }
        this_00 = JLAEHBJFNMH.mSpellList[KLFCMDMDJDE];
        iVar11 = 0;
        AGNALDKKOLE = BattlePawn.EPRESPELL_APPLIED_TYPE.NONE;
        while (true)
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (iVar11))
            {
                break;
            }
            local_108 = this_00[iVar11];
            MStack_b0 = local_108;
            pMVar7 = MStack_b0;
            bVar1 = this.InnerActivateSpell(JLAEHBJFNMH, pMVar7, JDKIJCPHLCC, BJKDLHDBFCJ, EDIFHAKIJBE, PGEGPHLCPMC, OPDMOBPPOEK, GNAKMFPEHFP, AGNALDKKOLE, KDODIOJICAM, iVar11);
            AGNALDKKOLE = BattlePawn.EPRESPELL_APPLIED_TYPE.SUCCESS;
            if (!(bVar1))
            {
                AGNALDKKOLE = BattlePawn.EPRESPELL_APPLIED_TYPE.FAIL;
            }
            iVar11 = (iVar11) + (1);
        }
        if ((JLAEHBJFNMH.mIsPassive) == (false))
        {
            ppLVar10 = this.HBMPLFNKPJN.mCurrentHitSpellTargetUIDListForChangeAction;
            iVar2 = ppLVar10.Count;
            if ((iVar2) < (1))
            {
                pLVar8 = this.HBMPLFNKPJN.mTargetUIDList;
                iVar2 = pLVar8.Count;
                if ((0) < (iVar2))
                {
                    iVar11 = 0;
                    while (true)
                    {
                        pLVar8 = this.HBMPLFNKPJN.mTargetUIDList;
                        iVar2 = pLVar8.Count;
                        if ((iVar2) <= (iVar11))
                        {
                            break;
                        }
                        pBVar5 = BattlePartyManager.Instance;
                        pLVar8 = this.HBMPLFNKPJN.mTargetUIDList;
                        uVar3 = pLVar8[iVar11];
                        pBVar6 = pBVar5.GetPawnByUID(uVar3, false);
                        if (HPKHCPOACJM)
                        {
                            pBVar6.GotoState_Damage_FinalSpell();
                        }
                        iVar11 = (iVar11) + (1);
                    }
                }
            }
            else
            {
                iVar11 = 0;
                while (true)
                {
                    iVar2 = ppLVar10.Count;
                    if ((iVar2) <= (iVar11))
                    {
                        break;
                    }
                    pBVar5 = BattlePartyManager.Instance;
                    uVar3 = ppLVar10[iVar11];
                    pBVar6 = pBVar5.GetPawnByUID(uVar3, false);
                    if (HPKHCPOACJM)
                    {
                        pBVar6.GotoState_Damage_FinalSpell();
                    }
                    iVar11 = (iVar11) + (1);
                }
            }
        }
        else
        {
            pLVar8 = this.HBMPLFNKPJN.mTargetUIDList;
            uVar3 = this.GetUID();
            bVar1 = pLVar8.Contains(uVar3);
            if (!(bVar1) && !this.HBMPLFNKPJN.mCurrentHitSpellTargetUIDListForChangeAction.Contains(this.GetUID()))
            {
                pLVar8 = this.HBMPLFNKPJN.mCurrentHitSpellTargetUIDListForChangeAction;
                uVar3 = this.GetUID();
                ppLVar10 = this.HBMPLFNKPJN.mCurrentHitSpellTargetUIDListForChangeAction;
                iVar2 = ppLVar10.Count;
                if ((iVar2) < (1))
                {
                    pLVar8 = this.HBMPLFNKPJN.mTargetUIDList;
                    iVar2 = pLVar8.Count;
                    if ((0) < (iVar2))
                    {
                        iVar11 = 0;
                        while (true)
                        {
                            pLVar8 = this.HBMPLFNKPJN.mTargetUIDList;
                            iVar2 = pLVar8.Count;
                            if ((iVar2) <= (iVar11))
                            {
                                break;
                            }
                            pBVar5 = BattlePartyManager.Instance;
                            pLVar8 = this.HBMPLFNKPJN.mTargetUIDList;
                            uVar3 = pLVar8[iVar11];
                            pBVar6 = pBVar5.GetPawnByUID(uVar3, false);
                            if (HPKHCPOACJM)
                            {
                                pBVar6.GotoState_Damage_FinalSpell();
                            }
                            iVar11 = (iVar11) + (1);
                        }
                    }
                }
                else
                {
                    iVar11 = 0;
                    while (true)
                    {
                        iVar2 = ppLVar10.Count;
                        if ((iVar2) <= (iVar11))
                        {
                            break;
                        }
                        pBVar5 = BattlePartyManager.Instance;
                        uVar3 = ppLVar10[iVar11];
                        pBVar6 = pBVar5.GetPawnByUID(uVar3, false);
                        if (HPKHCPOACJM)
                        {
                            pBVar6.GotoState_Damage_FinalSpell();
                        }
                        iVar11 = (iVar11) + (1);
                    }
                }
            } else
            {
                if (((this.NHKOIDDFDIO) != (false)) &&
                ((((JLAEHBJFNMH.mTermsEnum) == ESKILL_TERMS_TYPE.MY_CHARGING_CANCELED_BY_DAMAGE)
                || ((((JLAEHBJFNMH.mTimingTypeEnum) == ESKILL_TIMING_TYPE.FINAL_ALL_DAMAGE_EVENT)
                || ((JLAEHBJFNMH.mTimingTypeEnum) == ESKILL_TIMING_TYPE.FINAL_DAMAGE_EVENT))
                && ((JLAEHBJFNMH.mTermsEnum) == ESKILL_TERMS_TYPE.DAMAGED_IN_CURRENT_TURN))) && (HPKHCPOACJM)))
                {
                    this.GotoState_Damage_FinalSpell();
                }
            }
        }
        if (((EDIFHAKIJBE) && (!(KDODIOJICAM))) && ((JLAEHBJFNMH.mTypeEnum) == ESKILL_TYPE.DAMAGE))
        {
            pLVar8 = new();
            this_01 = new();
            pBVar5 = BattlePartyManager.Instance;
            this_02 = pBVar5.GetCurrentRoundAllPawnList(true);
            uVar3 = 0;
            while (true)
            {
                iVar2 = this_02.Count;
                if ((iVar2) <= (uVar3))
                {
                    break;
                }
                pBVar5 = BattlePartyManager.Instance;
                pBVar6 = this_02[uVar3];
                iVar2 = pBVar6.GetPartyUID();
                this_03 = pBVar5.GetPartyByUID(iVar2);
                iVar2 = this_03.GetShareDamagePawnUID();
                if ((0) < (iVar2))
                {
                    iVar2 = this_03.GetShareDamagePawnUID();
                    bVar1 = pLVar8.Contains(iVar2);
                    if (!(bVar1))
                    {
                        iVar2 = this_03.GetShareDamagePawnUID();
                        pLVar8.Add(iVar2);
                    }
                }
                uVar3 = (uVar3) + (1);
            }
            iVar11 = 0;
            while (true)
            {
                iVar2 = pLVar8.Count;
                if ((iVar2) <= (iVar11))
                {
                    break;
                }
                pBVar5 = BattlePartyManager.Instance;
                uVar3 = pLVar8[iVar11];
                pBVar6 = pBVar5.GetPawnByUID(uVar3, false);
                this_04 = pBVar6.GetStatus();
                iVar2 = this_04.GetHPValue_Current();
                if ((iVar2) < (1))
                {
                    pBVar6.GotoState_Die();
                }
                iVar11 = (iVar11) + (1);
            }
            if ((JLAEHBJFNMH.mTypeEnum) == ESKILL_TYPE.DAMAGE)
            {
                this.RemoveSpellByRemoveType(GameDefine.ESPELL_REMOVE_TYPE.BASE_USE_DAMAGE_SKILL);
                this.RemoveSpellByRemoveType(GameDefine.ESPELL_REMOVE_TYPE.BASE_FINALDAMAGED_OR_USE_DAMAGE_SKILL);
            }
        }
        if (KDODIOJICAM)
        {
            this.RemoveSpellByRemoveType(GameDefine.ESPELL_REMOVE_TYPE.BASE_USE_COOP_SKILL);
        }
        return;
    }

    public bool IsDieState()
    {
        return (this.AGIGKBCNFEH) == EBATTLE_PAWN_STATE.DIE;
    }

    public void Reset_EachHit()
    {
        Inlined.FUN_01df8f40(ref this.MNAMJEADIGA);
        Inlined.FUN_01df8d68(ref this.HBMPLFNKPJN);
        return;
    }

    public void SetAttackerPawnUID_EachHit(int LAGADCPBHJG, bool FGHPMEELGOL)
    {
        int AGPPIFAPBJM;
        BattlePartyManager this_00;
        BattleParty this_01;

        this.MNAMJEADIGA.mAttackerPawnUID = LAGADCPBHJG;
        if (!(FGHPMEELGOL))
        {
            return;
        }
        this_00 = BattlePartyManager.Instance;
        AGPPIFAPBJM = this.GetPartyUID();
        this_01 = this_00.GetPartyByUID(AGPPIFAPBJM);
        this_01.AddAttackToMyParty_AttackerUID_CurrentTurn(LAGADCPBHJG);
        return;
    }

    public void SetDimmed()
    {
        bool bVar1;
        int iVar2;
        Material this_00;
        MaterialPropertyBlock this_01;
        SkinnedMeshRenderer pDVar3;
        int iVar4;
        EffectData x;

        iVar4 = 0;
        while (true)
        {
            iVar2 = this.LHFOMFAIACE.Count;
            if ((iVar2) <= (iVar4))
            {
                break;
            }
            pDVar3 = this.LHFOMFAIACE[iVar4];
            this_00 = pDVar3.material;
            this_00.SetFloat(CommonRscEnumData.mID_DimmedShaderVariableName, 0.3f);
            iVar4 = (iVar4) + (1);
        }
        iVar4 = 0;
        while (true)
        {
            iVar2 = this.HCFKIGPIGOO.Count;
            if ((iVar2) <= (iVar4))
            {
                this.SetCharacterShadowShaderValueFromMap();
                x = this.BLEGCNLMCKN;
                bVar1 = x != null;
                if (bVar1)
                {
                    this.BLEGCNLMCKN.SetDimmed();
                    return;
                }
                return;
            }
            this_01 = new();
            this_01.SetFloat(CommonRscEnumData.mID_DimmedShaderVariableName, 0.3f);
            pDVar3 = this.HCFKIGPIGOO[iVar4];
            if ((pDVar3) == (null))
            {
                break;
            }
            pDVar3.SetPropertyBlock(this_01);
            iVar4 = (iVar4) + (1);
        }
    }

    public bool IsHaveSpell(BattlePawnSkillStr JLAEHBJFNMH, ESPELL_TYPE BCOMEAPPIDP)
    {
        int iVar1;
        List<BattlePawnSpellStr> pLVar2;
        int index;
        int index_00;
        BattlePawnSpellStr GStack_b0;

        if ((0) < (JLAEHBJFNMH.mTotalHitValue))
        {
            index = 0;
            do
            {
                iVar1 = JLAEHBJFNMH.mSpellList.Count;
                if ((index) < (iVar1))
                {
                    index_00 = 0;
                    while (true)
                    {
                        pLVar2 = JLAEHBJFNMH.mSpellList[index];
                        iVar1 = pLVar2.Count;
                        if ((iVar1) <= (index_00))
                        {
                            break;
                        }
                        pLVar2 = JLAEHBJFNMH.mSpellList[index];
                        GStack_b0 = pLVar2[index_00];
                        index_00 = (index_00) + (1);
                        if ((GStack_b0.mTypeEnum) == (BCOMEAPPIDP))
                        {
                            return true;
                        }
                    }
                }
                index = (index) + (1);
            } while ((index) < (JLAEHBJFNMH.mTotalHitValue));
        }
        return false;
    }
    public void AddAppliedCount_EquipmentSkill(int IDMNGAEOCBB)
    {
        List<BattlePawnSkillStr> this_00;

        var auStack_1a0 = this.mEquipmentSkillList[IDMNGAEOCBB];
        this_00 = this.mEquipmentSkillList;
        var auStack_218 = auStack_1a0;
        var auStack_f8 = auStack_218;
        auStack_f8.mAppliedCount = (auStack_1a0.mAppliedCount) + (1);
        this_00[IDMNGAEOCBB] = auStack_f8;
        return;
    }

    public void AddAppliedCount_NormalSkill(int IDMNGAEOCBB)
    {
        List<BattlePawnSkillStr> this_00;

        var auStack_1a0 = this.mNormalSkillList[IDMNGAEOCBB];
        this_00 = this.mNormalSkillList;
        var auStack_218 = auStack_1a0;
        var auStack_f8 = auStack_218;
        auStack_f8.mAppliedCount = (auStack_1a0.mAppliedCount) + (1);
        this_00[IDMNGAEOCBB] = auStack_f8;
        return;
    }

    public bool CheckChainSkill(BattlePawnSkillStr JLAEHBJFNMH)
    {
        bool bVar1;
        BattlePartyManager this_00;
        BattlePawn x;
        AppliedSpellStr GStack_1e8;

        if ((JLAEHBJFNMH.mChainSkillType) == ECHAIN_SKILL_TYPE.NORMAL)
        {
            GStack_1e8 = GetAppliedSpellBySpellType(ESPELL_TYPE.IGNORE_CHAIN_SKILL);
            bVar1 = this.IsAppliedSpell(GameDefine.ESPELL_TYPE.IGNORE_CHAIN_SKILL, false);
            if ((bVar1) && 0 < GStack_1e8.mSourcePawnUID)
            {
                this_00 = BattlePartyManager.Instance;
                x = this_00.GetPawnByUID(GStack_1e8.mSourcePawnUID, true);
                bVar1 = x == null;
                if (!(bVar1))
                {
                    if ((x) != (null))
                    {
                        return (x.LKCDLGDIHND) < (this.LKCDLGDIHND);
                    }
                }
            }
        }
        return true;
    }

    public void CheckSkill_Target(BattlePawnSkillStr JLAEHBJFNMH, List<int> JDKIJCPHLCC, List<int> BJKDLHDBFCJ)
    {
        GameDefine.EDIRECTION KDKICOPMFKN;
        int FGGGBHAEMIN;
        GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO;
        ESKILL_TARGET_TYPE uVar1;
        Vector2 KOMIJCMCGKM;
        EPARTY_TYPE KJOBEDEELDL;
        List<Vector2> DJHCONBPJNP;

        KOMIJCMCGKM = this.LGJNABFPJOO;
        KDKICOPMFKN = this.PBNDPBLIHGB;
        KJOBEDEELDL = this.GetPartyType();
        FGGGBHAEMIN = this.LDGHLMLGEDA;
        DMAOBFPEHBO = JLAEHBJFNMH.mRangeTypeEnum;
        uVar1 = JLAEHBJFNMH.mTargetTypeEnum;
        DJHCONBPJNP = BattleUtility.GetAttackRangeTileList(KOMIJCMCGKM, KDKICOPMFKN, KJOBEDEELDL, FGGGBHAEMIN, false, DMAOBFPEHBO, uVar1, false, true);
        this.GetSkillTarget(JLAEHBJFNMH, DJHCONBPJNP, JDKIJCPHLCC, BJKDLHDBFCJ);
        return;
    }

    public bool CheckSkill_Terms(BattlePawnSkillStr JLAEHBJFNMH, GameDefine.ESKILL_TIMING_TYPE LKFKPBKBGJL)
    {
        ESKILL_TERMS_TYPE bVar1;
        bool bVar2;
        bool cVar3;

        if ((JLAEHBJFNMH.mTimingTypeEnum) == (LKFKPBKBGJL))
        {
            bVar2 = true;
            switch (LKFKPBKBGJL)
            {
                case GameDefine.ESKILL_TIMING_TYPE.TURN_START:
                    bVar2 = this.InnerCheckTerms_TurnStart(JLAEHBJFNMH.mTermsEnum);
                    return bVar2;
                case GameDefine.ESKILL_TIMING_TYPE.DAMAGE_EVENT:
                    bVar1 = JLAEHBJFNMH.mTermsEnum;
                    if ((bVar1) < ESKILL_TERMS_TYPE.DAMAGED_IN_CURRENT_TURN)
                    {
                        if ((bVar1) != ESKILL_TERMS_TYPE.DAMAGED_IN_DAMAGE_EVENT)
                        {
                            if ((bVar1) == ESKILL_TERMS_TYPE.CRITICAL_DAMAGED_IN_DAMAGE_EVENT)
                            {
                                cVar3 = this.MNAMJEADIGA.mIsCriticalDamaged;
                                break;
                            }
                            return false;
                        }
                        cVar3 = this.MNAMJEADIGA.mIsDamaged;
                    }
                    else if (bVar1 == ESKILL_TERMS_TYPE.ATTACK_IN_DAMAGE_EVENT)
                    {
                        cVar3 = this.HBMPLFNKPJN.mIsDamageHit;
                    }
                    else
                    {
                        if ((bVar1) != ESKILL_TERMS_TYPE.CRITICAL_ATTACK_IN_DAMAGE_EVENT)
                        {
                            return false;
                        }
                        cVar3 = this.HBMPLFNKPJN.mIsCriticalDamageHit;
                    }
                    break;
                case GameDefine.ESKILL_TIMING_TYPE.FINAL_DAMAGE_EVENT:
                case GameDefine.ESKILL_TIMING_TYPE.FINAL_ALL_DAMAGE_EVENT:
                    bVar2 = this.InnerCheckTerms_FinalDamageEvent(JLAEHBJFNMH.mTermsEnum);
                    return bVar2;
                default:
                    return bVar2;
                case GameDefine.ESKILL_TIMING_TYPE.PRE_MISSION_CHECK:
                    bVar2 = this.InnerCheckTerms_PreMissionCheck(JLAEHBJFNMH.mTermsEnum);
                    return bVar2;
                case GameDefine.ESKILL_TIMING_TYPE.REFLECT:
                    if (JLAEHBJFNMH.mTermsEnum == ESKILL_TERMS_TYPE.DAMAGED_IN_DAMAGE_EVENT || JLAEHBJFNMH.mTermsEnum == ESKILL_TERMS_TYPE.CRITICAL_DAMAGED_IN_DAMAGE_EVENT)
                    {
                        if (((this.MNAMJEADIGA.mIsDamaged) == (false)) && ((this.MNAMJEADIGA.mIsCriticalDamaged) == (false)))
                        {
                            return false;
                        }
                        return true;
                    }
                    return false;
                case GameDefine.ESKILL_TIMING_TYPE.TURN_START_1:
                    bVar2 = this.InnerCheckTerms_TurnStart1(JLAEHBJFNMH.mTermsEnum);
                    return bVar2;
                case GameDefine.ESKILL_TIMING_TYPE.TURN_END_3:
                    bVar2 = this.InnerCheckTerms_TurnEnd3(JLAEHBJFNMH.mTermsEnum);
                    return bVar2;
                case GameDefine.ESKILL_TIMING_TYPE.DAMAGED_TARGET_PARTY:
                    bVar2 = this.InnerCheckTerms_DamagedTargetParty(JLAEHBJFNMH.mTermsEnum);
                    return bVar2;
                case GameDefine.ESKILL_TIMING_TYPE.DOING_APPLY_DAMAGE:
                    if ((JLAEHBJFNMH.mTermsEnum) != ESKILL_TERMS_TYPE.CRITICAL_DAMAGED_IN_DAMAGE_EVENT)
                    {
                        if ((JLAEHBJFNMH.mTermsEnum) == ESKILL_TERMS_TYPE.DAMAGED_IN_DAMAGE_EVENT)
                        {
                            cVar3 = this.MNAMJEADIGA.mIsDamaged;
                            break;
                        }
                        return false;
                    }
                    cVar3 = this.MNAMJEADIGA.mIsCriticalDamaged;
                    break;
                case GameDefine.ESKILL_TIMING_TYPE.PRE_ROUND_START:
                    return (JLAEHBJFNMH.mChainSkillType) == ECHAIN_SKILL_TYPE.IGNORE;
            }
            bVar2 = (cVar3) != false;
        }
        else
        {
            bVar2 = false;
        }
        return bVar2;
    }

    public IEnumerator DamageDirection(DamageStr damage, DamageDirectionInfoStr damageDirection)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        int iVar2;
        BattlePawn OEOJJLABFMK;
        BattlePawn LBGLNKLKCMK;
        BattlePartyManager this_00;
        BattlePawnStatus this_01;
        BattlePawn this_02;
        int iVar3;
        AnimationCurve pAVar4;
        List<EffectResourceInfoStr> pLVar5;
        EffectData pEVar6;
        float uVar7;
        float fVar10;
        float fVar11;
        Vector3 VVar12;
        Vector3 IIPMGNBFIEK;
        Vector3 IIPMGNBFIEK_00;
        Vector3 GHAOEPKGFLJ;
        Vector2 VVar13;
        EffectResourceInfoStr GStack_b0;
        EffectResourceInfoStr GStack_98;

        int EJGJDKBDBNL = 0;
        float ALLFHANJNEG = 0;
        Vector3 IDCNHHBKICD = Vector3.zero;
        float LEDOGKGDAAC = 0;
        Vector3 JCPOBNFNIFM = Vector3.zero;

        this_02 = this;
        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                iVar3 = EJGJDKBDBNL;
                if ((iVar3) == (2))
                {
                    fVar10 = ALLFHANJNEG;
                    IIPMGNBFIEK.z = Time.deltaTime;
                    ALLFHANJNEG = (fVar10) - ((IIPMGNBFIEK.z) * (damageDirection.mVelocity_Down));
                    VVar12 = this_02.GetCurrentPosition();
                    uVar7 = VVar12.x;
                    pAVar4 = damageDirection.mMoveCurve;
                    fVar10 = pAVar4.Evaluate(ALLFHANJNEG);
                    fVar10 = (fVar10) * (damageDirection.mMaxHeight);
                    VVar12.y = fVar10;
                    this_02.SetCurrentPosition(VVar12);
                    fVar11 = IDCNHHBKICD.y;
                    IIPMGNBFIEK.z = VVar12.z;
                    if ((Mathf.Abs((fVar10) - (fVar11))) <= (0.01f))
                    {
                        this_02.SetCurrentPosition(IDCNHHBKICD);
                        if ((damageDirection.mLandingEffectList) != (null))
                        {
                            VVar12 = Vector3.zero;
                            iVar3 = 0;
                            while (true)
                            {
                                pLVar5 = damageDirection.mLandingEffectList;
                                iVar2 = pLVar5.Count;
                                if ((iVar2) <= (iVar3))
                                {
                                    break;
                                }
                                pLVar5 = damageDirection.mLandingEffectList;
                                GStack_98 = pLVar5[iVar3];
                                pEVar6 = GStack_98.mEffectRes;
                                bVar1 = pEVar6 != null;
                                if (bVar1)
                                {
                                    pLVar5 = damageDirection.mLandingEffectList;
                                    GStack_98 = pLVar5[iVar3];
                                    bVar1 = GStack_98.mEffectRes.GetIsPlaying();
                                    if (!(bVar1))
                                    {
                                        pLVar5 = damageDirection.mLandingEffectList;
                                        GStack_98 = pLVar5[iVar3];
                                        pLVar5 = damageDirection.mLandingEffectList;
                                        GStack_b0 = pLVar5[iVar3];
                                        pEVar6 = GStack_98.mEffectRes;
                                        IIPMGNBFIEK.z = GStack_b0.mOffset.x;
                                        fVar10 = GStack_b0.mOffset.y;
                                        fVar11 = GStack_b0.mOffset.z;
                                        goto LAB_01df6a70;
                                    }
                                }
                                iVar3 = (iVar3) + (1);
                            }
                            pEVar6 = null;
                            IIPMGNBFIEK.z = VVar12.x;
                            fVar10 = VVar12.y;
                            fVar11 = VVar12.z;
                        LAB_01df6a70:
                            bVar1 = pEVar6 != null;
                            if (bVar1)
                            {
                                VVar12 = Vector3.zero;
                                OEOJJLABFMK = this_02.GetBattlePawnReference();
                                LBGLNKLKCMK = this_02.GetBattlePawnReference();
                                GHAOEPKGFLJ.y = fVar10;
                                GHAOEPKGFLJ.x = IIPMGNBFIEK.z;
                                GHAOEPKGFLJ.z = fVar11;
                                pEVar6.Play_2(null, string.Empty, VVar12, OEOJJLABFMK, LBGLNKLKCMK, 1.0f, GHAOEPKGFLJ, false, null);
                            }
                        }
                        bVar1 = string.IsNullOrEmpty(damageDirection.mLandingCameraAnimEventName);
                        if (!(bVar1))
                        {
                            this_02.OnReceiveAnimEvent(damageDirection.mLandingCameraAnimEventName);
                        }
                        this_00 = BattlePartyManager.Instance;
                        iVar2 = this_02.GetPartyUID();
                        bVar1 = this_00.IsEnableTurnParty(iVar2);
                        if (bVar1)
                        {
                            this_02.NotifyEnd_AttackAction_ForceMove();
                        }
                        else
                        {
                            this_02.NotifyEnd_DamageAction_ForceMove((damage.mIsFinalHit) != (false));
                        }
                        this_02.NotifyEnd_DamageAction_Damage(true, true);
                        this_02.GBJHNKMFHOE = false;
                        this_01 = this_02.GetStatus();
                        iVar2 = this_01.GetHPValue_Current();
                        if ((0) < (iVar2))
                        {
                            this_02.PlayStandAnimationFromDamageState();
                        }
                        this_02.StopCoroutine("DamageDirection");
                        yield break;
                    }
                    IIPMGNBFIEK_00.x = uVar7;
                    IIPMGNBFIEK_00.y = fVar10;
                    IIPMGNBFIEK_00.z = IIPMGNBFIEK.z;
                    this_02.SetCurrentPosition(IIPMGNBFIEK_00);
                }
                else if (iVar3 == 1)
                {
                    IIPMGNBFIEK.z = Time.time;
                    if ((damageDirection.mDurationOfFlight) <= ((IIPMGNBFIEK.z) - (LEDOGKGDAAC)))
                    {
                        EJGJDKBDBNL = 2;
                        ALLFHANJNEG = 1.0f;
                    }
                }
                else if (iVar3 == 0)
                {
                    fVar10 = ALLFHANJNEG;
                    IIPMGNBFIEK.z = Time.deltaTime;
                    ALLFHANJNEG = (fVar10) + ((IIPMGNBFIEK.z) * (damageDirection.mVelocity_Up));
                    VVar12 = this_02.GetCurrentPosition();
                    IIPMGNBFIEK.z = VVar12.z;
                    IIPMGNBFIEK.x = VVar12.x;
                    uVar7 = IIPMGNBFIEK.x;
                    pAVar4 = damageDirection.mMoveCurve;
                    fVar10 = pAVar4.Evaluate(ALLFHANJNEG);
                    fVar10 = (fVar10) * (damageDirection.mMaxHeight);
                    IIPMGNBFIEK.y = fVar10;
                    this_02.SetCurrentPosition(IIPMGNBFIEK);
                    fVar11 = JCPOBNFNIFM.y;
                    if ((Mathf.Abs((fVar10) - (fVar11))) <= (0.01f))
                    {
                        uVar7 = JCPOBNFNIFM.x;
                        fVar10 = JCPOBNFNIFM.y;
                        IIPMGNBFIEK.z = JCPOBNFNIFM.z;
                        if ((damageDirection.mDurationOfFlight) <= (0.0f))
                        {
                            EJGJDKBDBNL = 2;
                        }
                        else
                        {
                            EJGJDKBDBNL = 1;
                            fVar11 = Time.time;
                            LEDOGKGDAAC = fVar11;
                        }
                    }
                    IIPMGNBFIEK_00.x = uVar7;
                    IIPMGNBFIEK_00.y = fVar10;
                    IIPMGNBFIEK_00.z = IIPMGNBFIEK.z;
                    this_02.SetCurrentPosition(IIPMGNBFIEK_00);
                }
                bVar1 = true;
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
            }
            else
            {
                if ((DKPPOLODFOJ) == (0))
                {
                    EJGJDKBDBNL = 0;
                    DKPPOLODFOJ = -(1);
                    VVar13 = this_02.GetStandTile();
                    VVar12 = BattleUtility.ConvertTileToWorldPos(VVar13);
                    IDCNHHBKICD = VVar12;
                    VVar13 = this_02.GetStandTile();
                    VVar12 = BattleUtility.ConvertTileToWorldPos(VVar13);
                    IIPMGNBFIEK.z = damageDirection.mMaxHeight;
                    JCPOBNFNIFM.x = VVar12.x;
                    JCPOBNFNIFM.z = VVar12.z;
                    JCPOBNFNIFM.y = IIPMGNBFIEK.z;
                    //Vector3.zero;
                    LEDOGKGDAAC = 0.0f;
                    ALLFHANJNEG = 0.0f;
                    DKPPOLODFOJ = 1;
                    continue;
                }
                bVar1 = false;
            }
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

    public void GotoState_Damage_FinalSpell()
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        GameObject this_00;
        BattlePawnState pBVar3;
        Dictionary<EBATTLE_PAWN_STATE, BattlePawnState> this_01;
        DamageStr GStack_3f8;
        DamageStr GStack_3b0;
        DamageStr GStack_368;
        DamageStr GStack_320;

        this_00 = this.gameObject;
        bVar1 = this_00.activeSelf;
        if (bVar1)
        {
            if ((this.MNAMJEADIGA.mIsDamaged) == (false))
            {
                if ((this.MNAMJEADIGA.mIsFreeze) == (false))
                {
                    if ((this.MNAMJEADIGA.mIsStun) == (false))
                    {
                        if ((this.MNAMJEADIGA.mIsStone) != (false))
                        {
                            pBVar3 = this.IDPBNPEDBKM[EBATTLE_PAWN_STATE.STONE];
                            var local_98 = pBVar3.GetDamage();
                            GStack_3f8 = local_98;
                            this.GotoState_Stone(GStack_3f8);
                        }
                    }
                    else
                    {
                        pBVar3 = this.IDPBNPEDBKM[EBATTLE_PAWN_STATE.STUN];
                        var local_98 = pBVar3.GetDamage();
                        GStack_3b0 = local_98;
                        this.GotoState_Stun(GStack_3b0);
                    }
                }
                else
                {
                    pBVar3 = this.IDPBNPEDBKM[EBATTLE_PAWN_STATE.FREEZE];
                    var local_98 = pBVar3.GetDamage();
                    GStack_368 = local_98;
                    this.GotoState_Freeze(GStack_368);
                }
            }
            else
            {
                GVar2 = this.GetPartyType();
                if (GVar2 == (GameDefine.EPARTY_TYPE.USER))
                {
                    Flag.IsUserDamaged = true;
                }
                bVar1 = this.MNAMJEADIGA.mIsFreeze;
                this.HGFMODNPJIB.mIsDamageAction = true;
                if ((bVar1) == (false))
                {
                    if ((this.MNAMJEADIGA.mIsStun) == (false))
                    {
                        this_01 = this.IDPBNPEDBKM;
                        if ((this.MNAMJEADIGA.mIsStone) == (false))
                        {
                            pBVar3 = this_01[EBATTLE_PAWN_STATE.DAMAGE];
                            var local_98 = pBVar3.GetDamage();
                            var local_2d8 = local_98;
                            local_2d8.mIsCritical = this.MNAMJEADIGA.mIsCriticalDamaged;
                            this.SetDamageInfo(GameDefine.EBATTLE_PAWN_STATE.DAMAGE, local_2d8);
                            pBVar3 = this.IDPBNPEDBKM[EBATTLE_PAWN_STATE.DAMAGE];
                            var GStack_128 = pBVar3.GetDamage();
                            GStack_320 = GStack_128;
                            this.GotoState_Damage(GStack_320);
                        }
                        else
                        {
                            pBVar3 = this_01[EBATTLE_PAWN_STATE.STONE];
                            var local_98 = pBVar3.GetDamage();
                            var local_248 = local_98;
                            local_248.mDamageValue = this.MNAMJEADIGA.mDamageValue;
                            local_248.mIsCritical = this.MNAMJEADIGA.mIsCriticalDamaged;
                            local_248.mIsReflectDamage = this.MNAMJEADIGA.mIsReflectDamaged;
                            this.SetDamageInfo(GameDefine.EBATTLE_PAWN_STATE.STONE_DAMAGE, local_248);
                            pBVar3 = this.IDPBNPEDBKM[EBATTLE_PAWN_STATE.STONE_DAMAGE];
                            var GStack_128 = pBVar3.GetDamage();
                            var GStack_290 = GStack_128;
                            this.GotoState_StoneDamage(GStack_290);
                        }
                    }
                    else
                    {
                        pBVar3 = this.IDPBNPEDBKM[EBATTLE_PAWN_STATE.STUN];
                        var local_98 = pBVar3.GetDamage();
                        var local_1b8 = local_98;
                        local_1b8.mDamageValue = this.MNAMJEADIGA.mDamageValue;
                        local_1b8.mIsCritical = this.MNAMJEADIGA.mIsCriticalDamaged;
                        local_1b8.mIsReflectDamage = this.MNAMJEADIGA.mIsReflectDamaged;
                        this.SetDamageInfo(GameDefine.EBATTLE_PAWN_STATE.STUN_DAMAGE, local_1b8);
                        pBVar3 = this.IDPBNPEDBKM[GameDefine.EBATTLE_PAWN_STATE.STUN_DAMAGE];
                        var GStack_128 = pBVar3.GetDamage();
                        var GStack_200 = GStack_128;
                        this.GotoState_StunDamage(GStack_200);
                    }
                }
                else
                {
                    pBVar3 = this.IDPBNPEDBKM[EBATTLE_PAWN_STATE.FREEZE];
                    var local_98 = pBVar3.GetDamage();
                    var local_e0 = local_98;
                    local_e0.mDamageValue = this.MNAMJEADIGA.mDamageValue;
                    local_e0.mIsCritical = this.MNAMJEADIGA.mIsCriticalDamaged;
                    local_e0.mIsReflectDamage = this.MNAMJEADIGA.mIsReflectDamaged;
                    this.SetDamageInfo(GameDefine.EBATTLE_PAWN_STATE.FREEZE_DAMAGE, local_e0);
                    pBVar3 = this.IDPBNPEDBKM[GameDefine.EBATTLE_PAWN_STATE.FREEZE_DAMAGE];
                    var GStack_128 = pBVar3.GetDamage();
                    var GStack_170 = GStack_128;
                    this.GotoState_FreezeDamage(GStack_170);
                }
            }
        }
        return;
    }

    public void GotoState_StartActiveSkill(int JAGFKANNONE, bool IMKMDDPMLBO, Vector2 ODLFELLHJPK)
    {
        bool bVar1;
        int iVar2;
        BattlePartyManager pBVar3;
        BattlePawn this_00;
        int index;
        float fVar6;
        float fVar7;
        float fVar8;
        Vector2 ODLFELLHJPK_00;
        BattlePawnSkillStr GStack_118;

        fVar7 = ODLFELLHJPK.y;
        fVar6 = ODLFELLHJPK.x;
        fVar8 = fVar7;
        pBVar3 = BattlePartyManager.Instance;
        iVar2 = this.GetUID();
        pBVar3.AddAttackerUIDList_ThisTurn(iVar2);
        bVar1 = this.NMINJKNFJOH;
        this.NNAHCJADDMG.mIsDoingAttack = true;
        if ((bVar1) != (false))
        {
            GStack_118 = this.GetNormalSkill(this.ALFLBKBBMEO, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            if (((((GStack_118.mWaitingCoolTime_Current) < (1)) 
                && ((this.CNAHPPGCNJK) != ECHARACTER_TYPE.GIMMICK_TOWER)) 
                && (((this.CNAHPPGCNJK) != ECHARACTER_TYPE.BOSS) || ((this.AHNIGPPJMFD != EMOVE_TYPE.FIXED_GIMMICK && this.AHNIGPPJMFD != EMOVE_TYPE.FIXED))))
                && !IsExistSkillPattern())
            {
                this.GotoState_PatternAttack();
                return;
            }
        }
        pBVar3 = BattlePartyManager.Instance;
        iVar2 = this.GetUID();
        if ((pBVar3) != (null))
        {
            pBVar3.SetCurrentTurnActionPawnUID(iVar2);
            GStack_118 = this.GetNormalSkill(this.MGJLADPGLFP, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            this.SetAttackRangeEffectByDistance();
            if ((GStack_118.mTargetCount) == (1))
            {
                pBVar3 = BattlePartyManager.Instance;
                pBVar3.SetTargetMarkOffNotTarget(JAGFKANNONE, null);
                index = 0;
                while (true)
                {
                    iVar2 = this.DMLNBJEIOFG.Count;
                    if ((iVar2) <= (index))
                    {
                        break;
                    }
                    iVar2 = this.DMLNBJEIOFG[index];
                    if ((iVar2) != (JAGFKANNONE))
                    {
                        pBVar3 = BattlePartyManager.Instance;
                        iVar2 = this.DMLNBJEIOFG[index];
                        this_00 = pBVar3.GetPawnByUID(iVar2, false);
                        bVar1 = this_00 != null;
                        if (bVar1)
                        {
                            this_00.HideTargetMarkAll();
                        }
                    }
                    index = (index) + (1);
                }
            }
            if (IMKMDDPMLBO)
            {
                this.GotoState_StartActiveSkillWithCoop(JAGFKANNONE);
            }
            else
            {
                this.JBMHLKKICAG.x = ODLFELLHJPK.x;
                this.JBMHLKKICAG.y = fVar7;
                ODLFELLHJPK_00.y = fVar8;
                ODLFELLHJPK_00.x = fVar6;
                this.GotoState_StartActiveSkillWithoutCoop(JAGFKANNONE, ODLFELLHJPK_00);
            }
            return;
        }
    }

    public bool InnerActivateSpell(BattlePawnSkillStr JLAEHBJFNMH, BattlePawnSpellStr JKAPBKMDFHI, List<int> JDKIJCPHLCC, List<int> BJKDLHDBFCJ, bool EDIFHAKIJBE, int PGEGPHLCPMC, int OPDMOBPPOEK, int GNAKMFPEHFP, BattlePawn.EPRESPELL_APPLIED_TYPE AGNALDKKOLE, bool KDODIOJICAM, int PEEIFKBPDGP)
    {
        float iVar1;
        bool bVar2;
        bool bVar3;
        int iVar4;
        int iVar5;
        int uVar6;
        StringBuilder this_00;
        UI_Battle this_01;
        List<int> pLVar7;
        TableManager this_02;
        BattleRule this_03;
        BattlePawn pBVar8;
        BattlePartyManager pBVar9;
        BattlePawnStatus pBVar10;
        int DFJNGGIOHHO;
        BattlePawnSkillStr JLAEHBJFNMH_00;
        int iVar12;
        List<int> this_05;
        int iVar13;
        SpellTableStr GStack_b8;
        StringBuilder pSStack_68;

        JLAEHBJFNMH_00 = JLAEHBJFNMH;
        pSStack_68 = null;
        bVar2 = this.CheckCounterAttack(JLAEHBJFNMH_00, JKAPBKMDFHI);
        if ((bVar2) && this.CheckSpell_Terms(JLAEHBJFNMH_00, JKAPBKMDFHI, AGNALDKKOLE, BJKDLHDBFCJ))
        {
            this_00 = new();
            pSStack_68 = this_00;
            bVar2 = this.CheckSpell_Rate(JKAPBKMDFHI, KDODIOJICAM, 0, 0);
            if (bVar2)
            {
                DFJNGGIOHHO = JKAPBKMDFHI.mApplyLimitGroup;
                bVar2 = this.NJOPLFPJECE.IsApplySpellCheckByGroupValue(DFJNGGIOHHO);
                if (bVar2)
                {
                    if ((JLAEHBJFNMH.mTargetTypeEnum) == ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE)
                    {
                        this.NNAHCJADDMG.mAverageHpRate = 0;
                        // TODO: DFJNGGIOHHO might be wrong here.
                        bVar2 = this.NotifyApplySpell(DFJNGGIOHHO, JKAPBKMDFHI, 0, EDIFHAKIJBE, PGEGPHLCPMC, OPDMOBPPOEK, GNAKMFPEHFP, JLAEHBJFNMH.mTableID, KDODIOJICAM, pSStack_68);
                        return bVar2;
                    }
                    pLVar7 = this.CheckSpell_Target(JKAPBKMDFHI, JDKIJCPHLCC, BJKDLHDBFCJ);
                    iVar4 = pLVar7.Count;
                    if ((iVar4) < (2))
                    {
                        iVar4 = 0;
                    }
                    else
                    {
                        iVar12 = 0;
                        iVar13 = 0;
                        while (true)
                        {
                            iVar4 = pLVar7.Count;
                            if ((iVar4) <= (iVar12))
                            {
                                break;
                            }
                            pBVar9 = BattlePartyManager.Instance;
                            uVar6 = pLVar7[iVar12];
                            pBVar8 = pBVar9.GetPawnByUID(uVar6, false);
                            pBVar10 = pBVar8.GetStatus();
                            iVar4 = pBVar10.GetHPValue_Origin();
                            if ((0) < (iVar4))
                            {
                                pBVar10 = pBVar8.GetStatus();
                                iVar4 = pBVar10.GetHPValue_Current();
                                pBVar10 = pBVar8.GetStatus();
                                iVar5 = pBVar10.GetHPValue_Origin();
                                iVar1 = 0;
                                if ((iVar5) != (0))
                                {
                                    iVar1 = ((iVar4) * (100.0f)) / (iVar5);
                                }
                                iVar4 = Mathf.FloorToInt(iVar1);
                                iVar13 = (iVar4) + (iVar13);
                            }
                            iVar12 = (iVar12) + (1);
                        }
                        iVar4 = pLVar7.Count;
                        iVar12 = 0;
                        if ((iVar4) != (0))
                        {
                            iVar12 = (iVar13) / (iVar4);
                        }
                        iVar4 = Mathf.FloorToInt(iVar12);
                    }
                    this.NNAHCJADDMG.mAverageHpRate = iVar4;
                    this_02 = TableManager.Instance;
                    GStack_b8 = this_02.GetSpellTable(JKAPBKMDFHI.mTableID);
                    this_03 = BattleRule.Instance;
                    pBVar8 = this.GetBattlePawnReference();
                    this_03.CheckPromoteGuide_UseSkill(GStack_b8.mTypeEnum, pBVar8, pLVar7);
                    iVar12 = 0;
                    bVar2 = false;
                    do
                    {
                        iVar4 = pLVar7.Count;
                        if ((iVar4) <= (iVar12))
                        {
                            iVar4 = pLVar7.Count;
                            if ((iVar4) < (1))
                            {
                                return bVar2;
                            }
                            if ((JKAPBKMDFHI.mEquipmentSkillTypeEnum) == (0))
                            {
                                return bVar2;
                            }
                            var this_04 = this.HBMPLFNKPJN.mEquipmentSkillTypeList;
                            this_04.Add(JKAPBKMDFHI.mEquipmentSkillTypeEnum);
                            return bVar2;
                        }
                        pBVar9 = BattlePartyManager.Instance;
                        uVar6 = pLVar7[iVar12];
                        pBVar8 = pBVar9.GetPawnByUID(uVar6, false);
                        if ((JKAPBKMDFHI.mCategory02Enum) == ESPELL_CATEGORY_TYPE_02.FORCE_MOVE)
                        {
                            pBVar10 = pBVar8.GetStatus();
                            iVar4 = pBVar10.GetHPValue_Current();
                            if ((0) < (iVar4))
                            {
                                this_05 = this.HBMPLFNKPJN.mCurrentHitSpellTargetUIDListForChangeAction;
                                iVar4 = pLVar7[iVar12];
                                bVar3 = this_05.Contains(iVar4);
                                if (!(bVar3))
                                {
                                    iVar4 = pLVar7[iVar12];
                                    this.AddCurrentHitSpellTargetUIDListForChangeAction(iVar4);
                                }
                                if (((JKAPBKMDFHI.mTypeEnum) != ESPELL_TYPE.DIVIDE_DAMAGE_BATTLE_LINE) || ((bVar2) != (true)))
                                {
                                    iVar4 = BJKDLHDBFCJ.Count;
                                    // TODO: JLAEHBJFNMH.mTargetTypeEnum is almost certainly wrong here.
                                    bVar3 = pBVar8.NotifyApplySpell(JLAEHBJFNMH.mTargetTypeEnum, JKAPBKMDFHI, iVar4, EDIFHAKIJBE, PGEGPHLCPMC, OPDMOBPPOEK, GNAKMFPEHFP, JLAEHBJFNMH.mTableID, KDODIOJICAM, pSStack_68);
                                    bVar2 = (bVar2) || (bVar3);
                                }
                            }
                        }
                        else
                        {
                            this_05 = this.HBMPLFNKPJN.mCurrentHitSpellTargetUIDListForChangeAction;
                            iVar4 = pLVar7[iVar12];
                            bVar3 = this_05.Contains(iVar4);
                            if (!(bVar3))
                            {
                                iVar4 = pLVar7[iVar12];
                                this.AddCurrentHitSpellTargetUIDListForChangeAction(iVar4);
                            }
                            if (((JKAPBKMDFHI.mTypeEnum) != ESPELL_TYPE.DIVIDE_DAMAGE_BATTLE_LINE) || ((bVar2) != (true)))
                            {
                                iVar4 = BJKDLHDBFCJ.Count;
                                // TODO: JLAEHBJFNMH.mTargetTypeEnum is almost certainly wrong here.
                                bVar3 = pBVar8.NotifyApplySpell(JLAEHBJFNMH.mTargetTypeEnum, JKAPBKMDFHI, iVar4, EDIFHAKIJBE, PGEGPHLCPMC, OPDMOBPPOEK, GNAKMFPEHFP, JLAEHBJFNMH.mTableID, KDODIOJICAM, pSStack_68);
                                bVar2 = (bVar2) || (bVar3);
                            }
                        }
                        iVar12 = (iVar12) + (1);
                    } while (true);
                }
            }
            else if (JLAEHBJFNMH.mIsPassive == false)
            {
                if ((PEEIFKBPDGP) != (0))
                {
                    return false;
                }
                if ((JLAEHBJFNMH.mTypeEnum) == ESKILL_TYPE.DAMAGE)
                {
                    return false;
                }
                pLVar7 = this.CheckSpell_Target(JKAPBKMDFHI, JDKIJCPHLCC, BJKDLHDBFCJ);
                iVar12 = 0;
                while (true)
                {
                    iVar4 = pLVar7.Count;
                    if ((iVar4) <= (iVar12))
                    {
                        break;
                    }
                    pBVar9 = BattlePartyManager.Instance;
                    iVar4 = pLVar7[iVar12];
                    pBVar8 = pBVar9.GetPawnByUID(iVar4, false);
                    this_01 = UI_Battle.Instance;
                    this_01.ShowMiss(pBVar8);
                    iVar12 = (iVar12) + (1);
                }
            }
        }
        return false;
    }

    public bool InnerApplySpell(AppliedSpellStr JKAPBKMDFHI, int MGAIOOEAMNK, StringBuilder KDPKPPOJMPD, bool KDODIOJICAM)
    {
        int uVar1;
        GameDefine.ESPELL_CATEGORY_TYPE_01 LIMBKLLADJK;
        int iVar2;
        ESPELL_BASE_VALUE_TYPE bVar3;
        bool bVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        StringBuilder this_00;
        ESPELL_TYPE CHIBKDCMKAF;
        ESPELL_TYPE iVar9;

        iVar5 = this.GetSpellUpDownValue01(JKAPBKMDFHI.mSpellInfo.mTypeEnum);
        if ((iVar5) != (0))
        {
            uVar1 = (JKAPBKMDFHI.mSpellInfo.mChangeValue01) + (iVar5);
            JKAPBKMDFHI.mSpellInfo.mChangeValue01 = uVar1;
        }
        this_00 = new();
        bVar4 = true;
        switch ((JKAPBKMDFHI.mSpellInfo).mFunctionTypeEnum)
        {
            case ESPELL_FUNCTION_TYPE.NONE:
                bVar4 = this.InnerApplySpellFunction_0(JKAPBKMDFHI, MGAIOOEAMNK, KDPKPPOJMPD, KDODIOJICAM);
                iVar9 = JKAPBKMDFHI.mSpellInfo.mTypeEnum;
                if ((iVar9) == ESPELL_TYPE.KEEP_HEAL)
                {
                    this.ApplyKeepHeal(true);
                }
                return bVar4;
            case ESPELL_FUNCTION_TYPE.FUNCTION_1:
                this.InnerApplySpell_Function_1(JKAPBKMDFHI, MGAIOOEAMNK, false, KDPKPPOJMPD);
                break;
            case ESPELL_FUNCTION_TYPE.FUNCTION_2:
                this.InnerApplySpell_Function_2(JKAPBKMDFHI, MGAIOOEAMNK, KDPKPPOJMPD);
                break;
            case ESPELL_FUNCTION_TYPE.FUNCTION_3:
                this.InnerApplySpell_Function_3(JKAPBKMDFHI, MGAIOOEAMNK, KDPKPPOJMPD);
                break;
            case ESPELL_FUNCTION_TYPE.FUNCTION_4:
                this.InnerApplySpell_Function_4(JKAPBKMDFHI, MGAIOOEAMNK, KDPKPPOJMPD);
                break;
            case ESPELL_FUNCTION_TYPE.FUNCTION_5:
                CHIBKDCMKAF = (ESPELL_TYPE)JKAPBKMDFHI.mSpellInfo.mChangeValue01;
                this.RemoveAppliedSpellBySpellType(CHIBKDCMKAF, JKAPBKMDFHI.mSpellInfo.mChangeValue02, false);
                break;
            case ESPELL_FUNCTION_TYPE.FUNCTION_6:
                LIMBKLLADJK = (ESPELL_CATEGORY_TYPE_01)JKAPBKMDFHI.mSpellInfo.mChangeValue01;
                uVar1 = JKAPBKMDFHI.mSpellInfo.mChangeValue02;
                this.RemoveAppliedSpellByCategoryType01(LIMBKLLADJK, uVar1);
                this.RemoveAppliedSpellByCategoryType02(LIMBKLLADJK, uVar1);
                break;
            case ESPELL_FUNCTION_TYPE.FUNCTION_7:
                CHIBKDCMKAF = (ESPELL_TYPE)JKAPBKMDFHI.mSpellInfo.mChangeValue01;
                this.RemoveAppliedSpellBySpellType(CHIBKDCMKAF, 1000, false);
                break;
            default:
                iVar9 = JKAPBKMDFHI.mSpellInfo.mTypeEnum;
                if ((iVar9) == ESPELL_TYPE.KEEP_HEAL)
                {
                    this.ApplyKeepHeal(true);
                }
                return bVar4;
            case ESPELL_FUNCTION_TYPE.FUNCTION_11:
                iVar9 = JKAPBKMDFHI.mSpellInfo.mTypeEnum;
                if ((iVar9) == ESPELL_TYPE.FREEZE)
                {
                    this.CancelWaitingCoolSkill();
                    this.MNAMJEADIGA.mIsFreeze = true;
                    this.SetDamage_Freeze(JKAPBKMDFHI);
                    this.RemoveSpellByRemoveType(GameDefine.ESPELL_REMOVE_TYPE.APPLYED_SPELL_FREEZE);
                    iVar9 = JKAPBKMDFHI.mSpellInfo.mTypeEnum;
                }
                if ((iVar9) == ESPELL_TYPE.SILENT_GUILD_BOSS)
                {
                    this.CancelWaitingCoolSkill();
                    this.MNAMJEADIGA.mIsStun = true;
                    this.SetDamage_Stun(JKAPBKMDFHI);
                    iVar9 = JKAPBKMDFHI.mSpellInfo.mTypeEnum;
                }
                if ((iVar9) == ESPELL_TYPE.SLEEP)
                {
                    this.CancelWaitingCoolSkill();
                    this.MNAMJEADIGA.mIsStun = true;
                    this.SetDamage_Stun(JKAPBKMDFHI);
                    this.RemoveSpellByRemoveType(GameDefine.ESPELL_REMOVE_TYPE.APPLYED_SPELL_SLEEP);
                    iVar9 = JKAPBKMDFHI.mSpellInfo.mTypeEnum;
                }
                if ((iVar9) == ESPELL_TYPE.SWOON)
                {
                    this.CancelWaitingCoolSkill();
                    this.MNAMJEADIGA.mIsStun = true;
                    this.SetDamage_Stun(JKAPBKMDFHI);
                    this.RemoveSpellByRemoveType(GameDefine.ESPELL_REMOVE_TYPE.APPLYED_SPELL_SWOON);
                    iVar9 = JKAPBKMDFHI.mSpellInfo.mTypeEnum;
                }
                bVar4 = true;
                if ((iVar9) != ESPELL_TYPE.STONE)
                {
                    if ((iVar9) == ESPELL_TYPE.KEEP_HEAL)
                    {
                        this.ApplyKeepHeal(true);
                    }
                    return bVar4;
                }
                this.CancelWaitingCoolSkill();
                this.MNAMJEADIGA.mIsStone = true;
                this.SetDamage_Stone(JKAPBKMDFHI);
                this.RemoveSpellByRemoveType(GameDefine.ESPELL_REMOVE_TYPE.APPLYED_SPELL_STONE);
                iVar9 = JKAPBKMDFHI.mSpellInfo.mTypeEnum;
                if ((iVar9) == ESPELL_TYPE.KEEP_HEAL)
                {
                    this.ApplyKeepHeal(true);
                }
                return bVar4;
            case ESPELL_FUNCTION_TYPE.FUNCTION_12:
                this.CancelWaitingCoolSkill();
                iVar9 = JKAPBKMDFHI.mSpellInfo.mTypeEnum;
                if ((iVar9) != ESPELL_TYPE.SILENT)
                {
                    bVar4 = true;
                    if ((iVar9) == ESPELL_TYPE.KEEP_HEAL)
                    {
                        this.ApplyKeepHeal(true);
                    }
                    return bVar4;
                }
                this.RemoveSpellByRemoveType(GameDefine.ESPELL_REMOVE_TYPE.APPLYED_SPELL_SILENT);
                break;
            case ESPELL_FUNCTION_TYPE.FUNCTION_15:
                iVar5 = this.GetBaseValue(JKAPBKMDFHI, JKAPBKMDFHI.mSpellInfo.mBaseValue01Enum, MGAIOOEAMNK, true);
                iVar6 = this.GetBaseValue(JKAPBKMDFHI, JKAPBKMDFHI.mSpellInfo.mBaseValue02Enum, MGAIOOEAMNK, true);
                JKAPBKMDFHI.mBaseValue02 = iVar6;
                iVar2 = JKAPBKMDFHI.mSpellInfo.mChangeValue01;
                iVar7 = Mathf.FloorToInt(10.0f);
                iVar6 = Mathf.FloorToInt(((iVar6) * ((iVar5) * ((iVar2) * (iVar7)))) * (0.001f));
                bVar3 = JKAPBKMDFHI.mSpellInfo.mBaseValue01Enum;
                this.InnerApplySpell_SetValue(JKAPBKMDFHI, bVar3, (iVar6) + (iVar5), false);
                break;
        }
        bVar4 = true;
        iVar9 = JKAPBKMDFHI.mSpellInfo.mTypeEnum;
        if ((iVar9) == ESPELL_TYPE.KEEP_HEAL)
        {
            this.ApplyKeepHeal(true);
        }
        return bVar4;
    }

    public bool IsNearChainLightningDistance(float CHKDNOKBDLG, float JKLEDIJFONH, float PFKIODBENCG, Vector2 HEAMAJMIFME, Vector2 KOEPMBFIDDO)
    {
        GameDefine.ESTAGE_TYPE GVar1;
        RealTimePvPManager.ETURN_ORDER RVar2;
        GameInfo this_00;
        RealTimePvPManager this_01;
        float fVar3;
        float fVar4;
        float fVar5;

        fVar3 = Vector2.Distance(HEAMAJMIFME, KOEPMBFIDDO);
        if ((fVar3) < (CHKDNOKBDLG))
        {
            return true;
        }
        if (((fVar3) != (CHKDNOKBDLG)) && ((fVar3) >= (CHKDNOKBDLG)))
        {
            return false;
        }
        this_00 = GameInfo.Instance;
        fVar5 = (KOEPMBFIDDO.x) - (HEAMAJMIFME.x);
        fVar3 = (KOEPMBFIDDO.y) - (HEAMAJMIFME.y);
        GVar1 = this_00.GetStageType();
        if (GVar1 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            this_01 = RealTimePvPManager.Instance;
            RVar2 = this_01.GetTurnOrder();
            if ((RVar2) != (RealTimePvPManager.ETURN_ORDER.SECOND))
            {
                if (((JKLEDIJFONH) < (0.0)) || ((PFKIODBENCG) < (0.0)))
                {
                    if (((JKLEDIJFONH) < (0.0)) || ((0.0) < (PFKIODBENCG)))
                    {
                        if (((0.0) < (JKLEDIJFONH)) || ((0.0) < (PFKIODBENCG)))
                        {
                            fVar4 = 10000.0f;
                        }
                        else
                        {
                            fVar4 = 1000.0f;
                        }
                        fVar4 = (PFKIODBENCG) + (fVar4);
                    }
                    else
                    {
                        fVar4 = (100.0f) - (PFKIODBENCG);
                    }
                }
                else
                {
                    fVar4 = (10.0f) - (PFKIODBENCG);
                }
                if (((0.0) <= (fVar5)) && ((0.0) <= (fVar3)))
                {
                    fVar3 = (10.0f) - (fVar3);
                    return (fVar3) < (fVar4);
                }
                if (((fVar5) < (0.0)) || ((0.0) < (fVar3)))
                {
                    if (((fVar5) <= (0.0)) && ((fVar3) <= (0.0)))
                    {
                        fVar5 = 1000.0f;
                        fVar3 = (fVar3) + (fVar5);
                        return (fVar3) < (fVar4);
                    }
                    fVar5 = 10000.0f;
                    fVar3 = (fVar3) + (fVar5);
                    return (fVar3) < (fVar4);
                }
                fVar3 = (100.0f) - (fVar3);
                return (fVar3) < (fVar4);
            }
            if (((0.0) < (JKLEDIJFONH)) || ((0.0) < (PFKIODBENCG)))
            {
                if (((0.0) < (JKLEDIJFONH)) || ((PFKIODBENCG) < (0.0)))
                {
                    if (((JKLEDIJFONH) < (0.0)) || ((PFKIODBENCG) < (0.0)))
                    {
                        fVar4 = 10000.0f;
                    }
                    else
                    {
                        fVar4 = 1000.0f;
                    }
                    fVar4 = (PFKIODBENCG) + (fVar4);
                }
                else
                {
                    fVar4 = (100.0f) - (PFKIODBENCG);
                }
            }
            else
            {
                fVar4 = (10.0f) - (PFKIODBENCG);
            }
            if (((fVar5) <= (0.0)) && ((fVar3) <= (0.0)))
            {
                fVar3 = (10.0f) - (fVar3);
                return (fVar3) < (fVar4);
            }
            if (((0.0) < (fVar5)) || ((fVar3) < (0.0)))
            {
                if (((fVar5) < (0.0)) || ((fVar3) < (0.0)))
                {
                    fVar5 = 10000.0f;
                    fVar3 = (fVar3) + (fVar5);
                    return (fVar3) < (fVar4);
                }
                fVar5 = 1000.0f;
                fVar3 = (fVar3) + (fVar5);
                return (fVar3) < (fVar4);
            }
        }
        else
        {
            if (((JKLEDIJFONH) < (0.0)) || ((PFKIODBENCG) < (0.0)))
            {
                if (((JKLEDIJFONH) < (0.0)) || ((0.0) < (PFKIODBENCG)))
                {
                    if (((0.0) < (JKLEDIJFONH)) || ((0.0) < (PFKIODBENCG)))
                    {
                        fVar4 = 10000.0f;
                    }
                    else
                    {
                        fVar4 = 1000.0f;
                    }
                    fVar4 = (PFKIODBENCG) + (fVar4);
                }
                else
                {
                    fVar4 = (100.0f) - (PFKIODBENCG);
                }
            }
            else
            {
                fVar4 = (10.0f) - (PFKIODBENCG);
            }
            if (((0.0) <= (fVar5)) && ((0.0) <= (fVar3)))
            {
                fVar3 = (10.0f) - (fVar3);
                return (fVar3) < (fVar4);
            }
            if (((fVar5) < (0.0)) || ((0.0) < (fVar3)))
            {
                if (((fVar5) <= (0.0)) && ((fVar3) <= (0.0)))
                {
                    fVar5 = 1000.0f;
                    fVar3 = (fVar3) + (fVar5);
                    return (fVar3) < (fVar4);
                }
                fVar5 = 10000.0f;
                fVar3 = (fVar3) + (fVar5);
                return (fVar3) < (fVar4);
            }
        }
        fVar3 = (100.0f) - (fVar3);
        return (fVar3) < (fVar4);
    }

    public void ResetOriginEquipmentSkillCurrentCoolTime(int IDMNGAEOCBB)
    {
        UI_Battle this_00;
        BattlePawn AJJEPFPPHON;
        List<BattlePawnSkillStr> this_01;
        BattlePawnSkillStr GStack_238;
        BattlePawnSkillStr GStack_190;
        BattlePawnSkillStr GStack_e8;

        GStack_190 = new();
        GStack_238 = this.mEquipmentSkillList[IDMNGAEOCBB];
        GStack_190 = GStack_238;
        this.GetPartyType();
        GStack_190.mCoolTime_Current = Inlined.FUN_01a249cc(GStack_190);
        this_01 = this.mEquipmentSkillList;
        var auStack_2e0 = GStack_190;
        GStack_e8 = auStack_2e0;
        this_01[IDMNGAEOCBB] = GStack_e8;
        this_00 = UI_Battle.Instance;
        AJJEPFPPHON = this.GetBattlePawnReference();
        this_00.SetCoolTime(AJJEPFPPHON);
        return;
    }

    public void SetCurrentActiveSkillIndex(int CGJMPPHBDIJ, bool PCGGALKFFBF, bool LKAKPABGANC)
    {
        GameDefine.EDIRECTION GVar1;
        bool bVar2;
        int iVar3;
        EPARTY_TYPE GVar4;
        BattleController.EControlType BVar5;
        int BKLKAICPMMM;
        EPARTY_TYPE OICJEJNOPHB;
        int iVar6;
        GameDefine.EFRIEND_FOE_TYPE GVar7;
        GameDefine.ESTAGE_TYPE GVar8;
        List<BattlePawn> pLVar9;
        List<int> pLVar10;
        List<Vector2> this_00;
        List<Vector2> pLVar11;
        List<Vector2> this_01;
        Stage pSVar12;
        TableManager this_02;
        BattlePawn pDVar13;
        BattlePawn pBVar14;
        Pawn pPVar15;
        GameInfo this_03;
        GameDefine.ETILE_SHOW_COLOR_TYPE MNHMJBLHNJF;
        int iVar17;
        int index;
        int iVar18;
        Vector2 VVar20;
        BattlePawnSkillStr local_1a0;
        SkillTableStr local_1a0_sk;

        if (((-(1)) < (CGJMPPHBDIJ)) && (CGJMPPHBDIJ < GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE)))
        {
            local_1a0 = this.GetNormalSkill(CGJMPPHBDIJ, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            iVar17 = local_1a0.mWaitingCoolTime_Origin;
            if (((local_1a0.mCoolTime_Current) < (1)) || (LKAKPABGANC))
            {
                VVar20 = this.LGJNABFPJOO;
                GVar1 = this.PBNDPBLIHGB;
                this.MGJLADPGLFP = CGJMPPHBDIJ;
                GVar4 = this.GetPartyType();
                iVar3 = this.LDGHLMLGEDA;
                pLVar9 = BattleUtility.GetTargetListInRange(VVar20, GVar1, GVar4, iVar3, false, local_1a0.mRangeTypeEnum, local_1a0.mTargetTypeEnum);
                pLVar10 = new();
                bVar2 = this.IsCanAction();
                if ((!(bVar2)) || (!IsCanUseSkill(false, false)))
                {
                    pLVar9.Clear();
                }
                iVar18 = 0;
                while (true)
                {
                    iVar3 = pLVar9.Count;
                    if ((iVar3) <= (iVar18))
                    {
                        break;
                    }
                    pPVar15 = pLVar9[iVar18];
                    iVar3 = pPVar15.GetUID();
                    bVar2 = pLVar10.Contains(iVar3);
                    if (!(bVar2))
                    {
                        pPVar15 = pLVar9[iVar18];
                        iVar3 = pPVar15.GetUID();
                        pLVar10.Add(iVar3);
                    }
                    iVar18 = (iVar18) + (1);
                }
                if (!(PCGGALKFFBF))
                {
                    VVar20 = this.LGJNABFPJOO;
                    GVar1 = this.PBNDPBLIHGB;
                    GVar4 = this.GetPartyType();
                    iVar3 = this.LDGHLMLGEDA;
                    this_00 = BattleUtility.GetAttackRangeTileList(VVar20, GVar1, GVar4, iVar3, false, local_1a0.mRangeTypeEnum, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, true);
                    VVar20 = this.LGJNABFPJOO;
                    GVar1 = this.PBNDPBLIHGB;
                    GVar4 = this.GetPartyType();
                    pLVar11 = BattleUtility.GetAttackRangeTileList(VVar20, GVar1, GVar4, this.LDGHLMLGEDA, false, local_1a0.mRangeTypeEnum, GameDefine.ESKILL_TARGET_TYPE.ENEMY, false, false);
                    iVar18 = 0;
                    while (true)
                    {
                        iVar3 = pLVar9.Count;
                        if ((iVar3) <= (iVar18))
                        {
                            break;
                        }
                        pDVar13 = pLVar9[iVar18];
                        bVar2 = this_00.Contains(pDVar13.LGJNABFPJOO);
                        if (!(bVar2))
                        {
                            pDVar13 = pLVar9[iVar18];
                            this_00.Add(pDVar13.LGJNABFPJOO);
                        }
                        pDVar13 = pLVar9[iVar18];
                        bVar2 = pLVar11.Contains(pDVar13.LGJNABFPJOO);
                        if (!(bVar2))
                        {
                            pDVar13 = pLVar9[iVar18];
                            pLVar11.Add(pDVar13.LGJNABFPJOO);
                        }
                        iVar18 = (iVar18) + (1);
                    }
                    bVar2 = this.IsCanAction();
                    if (!(bVar2))
                    {
                        this_00.Clear();
                        pLVar11.Clear();
                    }
                    bVar2 = this.IsCanUseSkill(false, false);
                    if (!(bVar2))
                    {
                        this_01 = new();
                        iVar18 = 0;
                        while (true)
                        {
                            iVar3 = this_00.Count;
                            if ((iVar3) <= (iVar18))
                            {
                                break;
                            }
                            pSVar12 = Stage.Instance;
                            VVar20 = this_00[iVar18];
                            iVar3 = pSVar12.GetCurrentMapTile(VVar20);
                            if ((0) < (iVar3))
                            {
                                VVar20 = this_00[iVar18];
                                bVar2 = this_01.Contains(VVar20, BaseUtil.comparerVector2);
                                if (!(bVar2))
                                {
                                    VVar20 = this_00[iVar18];
                                    this_01.Add(VVar20);
                                }
                            }
                            iVar18 = (iVar18) + (1);
                        }
                        iVar18 = 0;
                        while (true)
                        {
                            iVar3 = this_01.Count;
                            if ((iVar3) <= (iVar18))
                            {
                                break;
                            }
                            VVar20 = this_01[iVar18];
                            this_00.Remove(VVar20);
                            iVar18 = (iVar18) + (1);
                        }
                    }
                    bVar2 = this_00.Contains(this.LGJNABFPJOO);
                    if (!(bVar2))
                    {
                        this_00.Add(this.LGJNABFPJOO);
                    }
                    pSVar12 = Stage.Instance;
                    pSVar12.HideAttackRange(true);
                    BVar5 = this.NJOPLFPJECE.GetControllerType();
                    if ((BVar5) == (BattleController.EControlType.PLAYER))
                    {
                        bVar2 = this.IsCanAction();
                        if (bVar2)
                        {
                            iVar3 = Mathf.FloorToInt(((int)local_1a0.mTargetTypeEnum) * (0.1f));
                            if (iVar3 > 0 && iVar3 < 5)
                            {
                                MNHMJBLHNJF = DAT_03569560[iVar3 - 1];
                            }
                            else
                            {
                                MNHMJBLHNJF = GameDefine.ETILE_SHOW_COLOR_TYPE.NONE;
                            }
                        }
                        else
                        {
                            MNHMJBLHNJF = GameDefine.ETILE_SHOW_COLOR_TYPE.MY_MEMBER_CAN_NOT_ANYTHING;
                        }
                        pSVar12 = Stage.Instance;
                        var local_258 = local_1a0;
                        local_258.mWaitingCoolTime_Origin = iVar17;
                        pSVar12.ShowAttackRange(true, pLVar11, MNHMJBLHNJF, this, local_258);
                    }
                    this_02 = TableManager.Instance;
                    local_1a0_sk = this_02.GetSkillTable(local_1a0.mTableID);
                    iVar3 = this.NJOPLFPJECE.GetActionPoint();
                    if ((local_1a0_sk.mUseAP) <= (iVar3))
                    {
                        if (local_1a0.mTargetTypeEnum == ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE)
                        {
                            pLVar11 = new();
                            iVar17 = 0;
                            while (true)
                            {
                                iVar3 = this_00.Count;
                                if ((iVar3) <= (iVar17))
                                {
                                    break;
                                }
                                pSVar12 = Stage.Instance;
                                VVar20 = this_00[iVar17];
                                iVar3 = pSVar12.GetCurrentMapTile(VVar20);
                                if ((iVar3) < (1))
                                {
                                    VVar20 = this_00[iVar17];
                                    bVar2 = pLVar11.Contains(VVar20, BaseUtil.comparerVector2);
                                    if (!(bVar2))
                                    {
                                        VVar20 = this_00[iVar17];
                                        pLVar11.Add(VVar20);
                                    }
                                }
                                iVar17 = (iVar17) + (1);
                            }
                            iVar17 = 0;
                            while (true)
                            {
                                iVar3 = pLVar11.Count;
                                if ((iVar3) <= (iVar17))
                                {
                                    break;
                                }
                                pSVar12 = Stage.Instance;
                                VVar20 = pLVar11[iVar17];
                                pSVar12.ShowTileTargetMark(VVar20);
                                iVar17 = (iVar17) + (1);
                            }
                        }
                        else if ((iVar17 < 1) && (local_1a0.mTypeEnum != ESKILL_TYPE.NON_TARGET_MARK))
                        {
                            index = 0;
                            while (true)
                            {
                                iVar3 = pLVar9.Count;
                                if ((iVar3) <= (index))
                                {
                                    break;
                                }
                                if ((local_1a0.mTargetTypeEnum) == ESKILL_TARGET_TYPE.MY_FRIEND_EXCEPT_GIMMICK)
                                {
                                    pDVar13 = pLVar9[index];
                                    if ((pDVar13.CNAHPPGCNJK) != ECHARACTER_TYPE.GIMMICK_TOWER)
                                    {
                                        pPVar15 = pLVar9[index];
                                        BKLKAICPMMM = pPVar15.GetUID();
                                        bVar2 = this.CheckProvocation(BKLKAICPMMM);
                                        if (bVar2)
                                        {
                                            GVar4 = this.GetPartyType();
                                            pBVar14 = pLVar9[index];
                                            OICJEJNOPHB = pBVar14.GetPartyType();
                                            GVar7 = BattleUtility.IsFriendOrFoe(GVar4, OICJEJNOPHB);
                                            pBVar14 = pLVar9[index];
                                            bVar2 = GVar7 != (GameDefine.EFRIEND_FOE_TYPE.FOE);
                                            pBVar14.SetTargetMark(true, bVar2, (local_1a0.mTargetCount) == (100));
                                        }
                                    }
                                }
                                else if ((local_1a0.mTargetTypeEnum) == ESKILL_TARGET_TYPE.MY_FRIEND_SIDE_EXCEPT_ME_AND_GIMMICK)
                                {
                                    pDVar13 = pLVar9[index];
                                    if ((pDVar13.CNAHPPGCNJK) != ECHARACTER_TYPE.GIMMICK_TOWER)
                                    {
                                        iVar3 = this.GetUID();
                                        pPVar15 = pLVar9[index];
                                        iVar6 = pPVar15.GetUID();
                                        if ((iVar3) != (iVar6))
                                        {
                                            pPVar15 = pLVar9[index];
                                            BKLKAICPMMM = pPVar15.GetUID();
                                            bVar2 = this.CheckProvocation(BKLKAICPMMM);
                                            if (bVar2)
                                            {
                                                GVar4 = this.GetPartyType();
                                                pBVar14 = pLVar9[index];
                                                OICJEJNOPHB = pBVar14.GetPartyType();
                                                GVar7 = BattleUtility.IsFriendOrFoe(GVar4, OICJEJNOPHB);
                                                pBVar14 = pLVar9[index];
                                                bVar2 = GVar7 != (GameDefine.EFRIEND_FOE_TYPE.FOE);
                                                pBVar14.SetTargetMark(true, bVar2, (local_1a0.mTargetCount) == (100));
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    if ((local_1a0.mTargetTypeEnum) == ESKILL_TARGET_TYPE.ENEMY_SIDE_EXCEPT_GIMMICK)
                                    {
                                        pDVar13 = pLVar9[index];
                                        if ((pDVar13.CNAHPPGCNJK) == ECHARACTER_TYPE.GIMMICK_TOWER)
                                        {
                                            index = (index) + (1);
                                            continue;
                                        }
                                    }
                                    pPVar15 = pLVar9[index];
                                    BKLKAICPMMM = pPVar15.GetUID();
                                    bVar2 = this.CheckProvocation(BKLKAICPMMM);
                                    if (bVar2)
                                    {
                                        GVar4 = this.GetPartyType();
                                        pBVar14 = pLVar9[index];
                                        OICJEJNOPHB = pBVar14.GetPartyType();
                                        GVar7 = BattleUtility.IsFriendOrFoe(GVar4, OICJEJNOPHB);
                                        pBVar14 = pLVar9[index];
                                        bVar2 = GVar7 != (GameDefine.EFRIEND_FOE_TYPE.FOE);
                                        pBVar14.SetTargetMark(true, bVar2, (local_1a0.mTargetCount) == (100));
                                    }
                                }
                                index = (index) + (1);
                            }
                        }
                    }
                    if ((local_1a0.mTargetTypeEnum) != ESKILL_TARGET_TYPE.MY_FRIEND)
                    {
                        this.SetEnableCollider(false);
                    }
                    this.DMLNBJEIOFG.Clear();
                    this.DMLNBJEIOFG = pLVar10;
                    if ((local_1a0.mTypeEnum) == (ESKILL_TYPE.REVIVAL_ALL))
                    {
                        iVar3 = pLVar10.Count;
                        if ((iVar3) < (1))
                        {
                            GVar4 = this.GetPartyType();
                            GVar7 = BattleUtility.IsFriendOrFoe(GVar4, GameDefine.EPARTY_TYPE.USER);
                            pLVar9 = BattleUtility.GetDeadPawnList(GVar7);
                            iVar17 = 0;
                            while (true)
                            {
                                iVar3 = pLVar9.Count;
                                if ((iVar3) <= (iVar17))
                                {
                                    break;
                                }
                                pLVar10 = this.DMLNBJEIOFG;
                                pPVar15 = pLVar9[iVar17];
                                iVar3 = pPVar15.GetUID();
                                pLVar10.Add(iVar3);
                                iVar17 = (iVar17) + (1);
                            }
                        }
                    }
                    this_03 = GameInfo.Instance;
                    GVar8 = this_03.GetStageType();
                    if (GVar8 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
                    {
                        this.DMLNBJEIOFG.Sort();
                    }
                }
            }
        }
        return;
    }

    public void AddCurrentHitSpellTargetUIDListForChangeAction(int LAGADCPBHJG)
    {
        bool bVar1;
        List<int> pLVar2;

        pLVar2 = this.HBMPLFNKPJN.mCurrentHitSpellTargetUIDListForChangeAction;
        bVar1 = pLVar2.Contains(LAGADCPBHJG);
        if (bVar1)
        {
            return;
        }
        pLVar2 = this.HBMPLFNKPJN.mCurrentHitSpellTargetUIDListForChangeAction;
        pLVar2.Add(LAGADCPBHJG);
        return;
    }

    public bool InnerCheckTerms_TurnStart1(GameDefine.ESKILL_TERMS_TYPE GGEMJCIGPAO)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        EPARTY_TYPE GVar4;
        int iVar5;
        BattlePartyManager pBVar6;
        BattleParty this_00;

        bVar2 = true;
        switch (GGEMJCIGPAO)
        {
            case GameDefine.ESKILL_TERMS_TYPE.IMMEDIATELY:
                break;
            default:
                bVar2 = false;
                break;
            case GameDefine.ESKILL_TERMS_TYPE.DIE_MYMEMBER_EXCEPT_ME:
                this_00 = this.NJOPLFPJECE;
                iVar5 = this_00.GetDeadMemberCount(true);
                bVar2 = (0) < (iVar5);
                break;
            case GameDefine.ESKILL_TERMS_TYPE.CHANGE_CURRENT_MY_HP_FROM_OVER50_TO_UNDER_50:
                iVar5 = this.MMPFLGMBAPB.GetHPValue_Current();
                iVar3 = this.MMPFLGMBAPB.GetHPValue_Origin();
                iVar1 = 0;
                if ((iVar3) != (0))
                {
                    iVar1 = ((iVar5) * (100)) / (iVar3);
                }
                iVar5 = Mathf.FloorToInt(iVar1);
                bVar2 = (iVar5) < (51);
                break;
            case GameDefine.ESKILL_TERMS_TYPE.CHANGE_CURRENT_MY_HP_FROM_OVER30_TO_UNDER_30:
                iVar5 = this.MMPFLGMBAPB.GetHPValue_Current();
                iVar3 = this.MMPFLGMBAPB.GetHPValue_Origin();
                iVar1 = 0;
                if ((iVar3) != (0))
                {
                    iVar1 = ((iVar5) * (100)) / (iVar3);
                }
                iVar5 = Mathf.FloorToInt(iVar1);
                bVar2 = (iVar5) < (31);
                break;
            case GameDefine.ESKILL_TERMS_TYPE.CHANGE_CURRENT_MY_HP_FROM_OVER10_TO_UNDER_10:
                iVar5 = this.MMPFLGMBAPB.GetHPValue_Current();
                iVar3 = this.MMPFLGMBAPB.GetHPValue_Origin();
                iVar1 = 0;
                if ((iVar3) != (0))
                {
                    iVar1 = ((iVar5) * (100)) / (iVar3);
                }
                iVar5 = Mathf.FloorToInt(iVar1);
                bVar2 = (iVar5) < (11);
                break;
            case GameDefine.ESKILL_TERMS_TYPE.DIE_ENEMY_MEMBER:
                GVar4 = this.GetPartyType();
                if ((GVar4 == (GameDefine.EPARTY_TYPE.USER)) || (GVar4 == (GameDefine.EPARTY_TYPE.USER_FRIEND)))
                {
                    pBVar6 = BattlePartyManager.Instance;
                    this_00 = pBVar6.GetEnemyParty();
                }
                else
                {
                    pBVar6 = BattlePartyManager.Instance;
                    this_00 = pBVar6.GetUserParty();
                }
                iVar5 = this_00.GetDeadMemberCount(true);
                bVar2 = (0) < (iVar5);
                break;
        }
        return bVar2;
    }

    public int RemoveAppliedSpellByCategoryType01(GameDefine.ESPELL_CATEGORY_TYPE_01 LIMBKLLADJK, int IKNPJEDDCOB)
    {
        int iVar1;
        IEnumerator<KeyValuePair<int, AppliedSpellStr>> plVar3;
        List<int> this_00;
        bool uVar7;
        int index;
        IDictionary<int, AppliedSpellStr> pIVar11;

        pIVar11 = this.JJOEMLCGIMD;
        plVar3 = pIVar11.GetEnumerator();
        this_00 = new();
        do
        {
            uVar7 = plVar3.MoveNext();
            if (!uVar7)
            {
                index = 0;
                while (true)
                {
                    iVar1 = this_00.Count;
                    if ((iVar1) <= (index))
                    {
                        break;
                    }
                    iVar1 = this_00[index];
                    this.RemoveAppliedSpellByUID(iVar1);
                    index = (index) + (1);
                }
                iVar1 = this_00.Count;
                return iVar1;
            }
            iVar1 = this_00.Count;
            if ((IKNPJEDDCOB) <= (iVar1))
            {
                index = 0;
                while (true)
                {
                    iVar1 = this_00.Count;
                    if ((iVar1) <= (index))
                    {
                        break;
                    }
                    iVar1 = this_00[index];
                    this.RemoveAppliedSpellByUID(iVar1);
                    index = (index) + (1);
                }
                iVar1 = this_00.Count;
                return iVar1;
            }
            var auStack_3e0 = plVar3.Current;
            var auStack_220 = auStack_3e0;
            var auStack_598 = auStack_220.Value;
            if ((auStack_598.mSpellInfo.mKeepTurn) < (100))
            {
                auStack_3e0 = plVar3.Current;
                auStack_220 = auStack_3e0;
                auStack_598 = auStack_220.Value;
                if ((auStack_598.mSpellInfo.mCategoryTypeEnum01) == (LIMBKLLADJK))
                {
                    auStack_3e0 = plVar3.Current;
                    auStack_220 = auStack_3e0;
                    iVar1 = auStack_220.Key;
                    this_00.Add(iVar1);
                }
            }
        } while (true);
    }

    public int RemoveAppliedSpellByCategoryType02(GameDefine.ESPELL_CATEGORY_TYPE_02 PCAFCIFKAOK, int IKNPJEDDCOB)
    {
        int iVar1;
        IEnumerator<KeyValuePair<int, AppliedSpellStr>> plVar3;
        List<int> this_00;
        bool uVar7;
        int index;
        IDictionary<int, AppliedSpellStr> pIVar11;

        pIVar11 = this.JJOEMLCGIMD;
        plVar3 = pIVar11.GetEnumerator();
        this_00 = new();
        do
        {
            uVar7 = plVar3.MoveNext();
            if (!uVar7)
            {
                index = 0;
                while (true)
                {
                    iVar1 = this_00.Count;
                    if ((iVar1) <= (index))
                    {
                        break;
                    }
                    iVar1 = this_00[index];
                    this.RemoveAppliedSpellByUID(iVar1);
                    index = (index) + (1);
                }
                iVar1 = this_00.Count;
                return iVar1;
            }
            iVar1 = this_00.Count;
            if ((IKNPJEDDCOB) <= (iVar1))
            {
                index = 0;
                while (true)
                {
                    iVar1 = this_00.Count;
                    if ((iVar1) <= (index))
                    {
                        break;
                    }
                    iVar1 = this_00[index];
                    this.RemoveAppliedSpellByUID(iVar1);
                    index = (index) + (1);
                }
                iVar1 = this_00.Count;
                return iVar1;
            }
            var auStack_3e0 = plVar3.Current;
            var auStack_220 = auStack_3e0;
            var auStack_598 = auStack_220.Value;
            if ((auStack_598.mSpellInfo.mKeepTurn) < (100))
            {
                auStack_3e0 = plVar3.Current;
                auStack_220 = auStack_3e0;
                auStack_598 = auStack_220.Value;
                if ((auStack_598.mSpellInfo.mCategoryTypeEnum02) == (PCAFCIFKAOK))
                {
                    auStack_3e0 = plVar3.Current;
                    auStack_220 = auStack_3e0;
                    iVar1 = auStack_220.Key;
                    this_00.Add(iVar1);
                }
            }
        } while (true);
    }

    public void ApplyKeepHeal(bool IMJIOFNFLHO)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        IEnumerator<KeyValuePair<int, AppliedSpellStr>> plVar5;
        BattlePawnStatus this_00;
        StringBuilder this_01;
        UI_Battle this_02;
        BattlePawn AJJEPFPPHON;
        BattleRule this_03;
        bool uVar9;
        IDictionary<int, AppliedSpellStr> pIVar13;
        int iVar14;
        int iVar15;
        DamageStr GStack_a48;
        AppliedSpellStr GStack_218;
        KeyValuePair<int, AppliedSpellStr> local_610;
        AppliedSpellStr local_610_spell;
        KeyValuePair<int, AppliedSpellStr> auStack_3d8;
        AppliedSpellStr local_7d0;
        AppliedSpellStr local_990;

        pIVar13 = this.JJOEMLCGIMD;
        plVar5 = pIVar13.GetEnumerator();
        uVar1 = 0;
        iVar14 = 0;
        iVar15 = 0;
        do
        {
            uVar9 = plVar5.MoveNext();
            if (!uVar9)
            {
                if ((iVar14) < (1))
                {
                    if (IMJIOFNFLHO)
                    {
                        return;
                    }
                    this_03 = BattleRule.Instance;
                    iVar2 = this.GetUID();
                    this_03.NotifyKeepHealEnd(iVar2);
                    return;
                }
                pIVar13 = this.JJOEMLCGIMD;
                break;
            }
            local_610 = plVar5.Current;
            auStack_3d8 = local_610;
            local_7d0 = auStack_3d8.Value;
            if ((local_7d0.mSpellInfo.mTypeEnum) == (ESPELL_TYPE.KEEP_HEAL))
            {
                local_610 = plVar5.Current;
                auStack_3d8 = local_610;
                uVar1 = auStack_3d8.Key;
                local_610 = plVar5.Current;
                auStack_3d8 = local_610;
                local_990 = auStack_3d8.Value;
                iVar14 = (iVar14) + (1);
                iVar15 = local_990.mSpellInfo.mChangeValue01;
            }
        } while (true);
        local_610_spell = pIVar13[uVar1];
        GStack_218 = local_610_spell;
        iVar2 = this.GetAppliedSpellCount();
        if ((iVar2) < (1))
        {
            this_00 = this.GetStatus();
            iVar2 = this_00.GetHPValue_Origin();
            iVar3 = Mathf.FloorToInt(10.0f);
            iVar2 = Mathf.FloorToInt(((iVar15) * ((iVar14) * ((iVar2) * (iVar3)))) * (0.001f));
            this_01 = new();
            this.ApplyHeal(GStack_218, iVar2, this_01, true, 0);
            if (!(IMJIOFNFLHO))
            {
                this_03 = BattleRule.Instance;
                iVar2 = this.GetUID();
                this_03.NotifyKeepHealEnd(iVar2);
            }
            return;
        }
        uVar1 = 0;
    LAB_01705d88:
        local_610_spell = this.GetAppliedSpell(uVar1);
        var local_420 = local_610_spell;
        if ((local_610_spell.mSpellInfo.mTypeEnum) != ESPELL_TYPE.CAN_NOT_HEAL)
        {
            uVar1 = (uVar1) + (1);
            iVar2 = this.GetAppliedSpellCount();
            if ((iVar2) <= (uVar1))
            {
                this_00 = this.GetStatus();
                iVar2 = this_00.GetHPValue_Origin();
                iVar3 = Mathf.FloorToInt(10.0f);
                iVar2 = Mathf.FloorToInt(((iVar15) * ((iVar14) * ((iVar2) * (iVar3)))) * (0.001f));
                this_01 = new();
                this.ApplyHeal(GStack_218, iVar2, this_01, true, 0);
                if (!(IMJIOFNFLHO))
                {
                    this_03 = BattleRule.Instance;
                    iVar2 = this.GetUID();
                    this_03.NotifyKeepHealEnd(iVar2);
                }
                return;
            }
            goto LAB_01705d88;
        }
        this_02 = UI_Battle.Instance;
        AJJEPFPPHON = this.GetBattlePawnReference();
        local_7d0 = local_610_spell;
        var local_9b0 = local_610_spell.mSpellInfo;
        var auStack_a00 = local_9b0;
        auStack_a00.mTypeEnum = ESPELL_TYPE.CAN_NOT_HEAL;
        GStack_a48 = new(); ;
        this_02.ShowSpellTextByShowType(GameDefine.ESPELL_TEXT_SHOW_TYPE.SHOW_SPELL_TEXT, AJJEPFPPHON, auStack_a00, 0, GStack_a48);
        if (IMJIOFNFLHO)
        {
            return;
        }
        this_03 = BattleRule.Instance;
        iVar2 = this.GetUID();
        this_03.NotifyKeepHealEnd(iVar2);
        return;
    }

    public bool CheckCounterAttack(BattlePawnSkillStr JLAEHBJFNMH, BattlePawnSpellStr JKAPBKMDFHI)
    {
        bool bVar1;
        BattlePartyManager this_00;
        BattlePawn pBVar2;

        this_00 = BattlePartyManager.Instance;
        pBVar2 = this_00.GetPawnByUID(JKAPBKMDFHI.mSourcePawnUID, false);
        if (((pBVar2.EMMBLDAMCAD) == (false)) || ((JKAPBKMDFHI.mFunctionEnum) != ESPELL_FUNCTION_TYPE.FUNCTION_11))
        {
            bVar1 = true;
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public bool CheckSkill_Rate(BattlePawnSkillStr JLAEHBJFNMH)
    {
        int iVar1;
        RandomClass this_00;
        this_00 = RandomClass.Instance;
        iVar1 = this_00.Random_BaseInt(0, 100, true);
        return (iVar1) <= (JLAEHBJFNMH.mActiveRate_Current);
    }

    public bool CheckSpell_Rate(BattlePawnSpellStr JKAPBKMDFHI, bool KDODIOJICAM, int DDHHMBJILBJ, int AJHBPPENFGO)
    {
        int iVar1;
        BattlePartyManager this_00;
        BattleParty this_01;
        RandomClass this_02;
        int iVar2;

        iVar2 = JKAPBKMDFHI.mActiveRate;
        this_00 = BattlePartyManager.Instance;
        iVar1 = this.GetPartyUID();
        this_01 = this_00.GetPartyByUID(iVar1);
        iVar1 = this_01.GetCoopJoinPawnCount();
        if (((1) < (iVar1)) && (KDODIOJICAM))
        {
            iVar2 = (iVar1) + ((-(1)) + (iVar2));
            this.NJOPLFPJECE.SetAddSpellActiveRate_ByCoopAttackBonus((iVar1) + (-(1)));
        }
        AJHBPPENFGO = iVar2;
        this_02 = RandomClass.Instance;
        iVar1 = this_02.Random_BaseInt(0, 100, true);
        DDHHMBJILBJ = iVar1;
        return (iVar1) <= (iVar2);
    }

    public bool CheckSpell_Terms(BattlePawnSkillStr JLAEHBJFNMH, BattlePawnSpellStr JKAPBKMDFHI, BattlePawn.EPRESPELL_APPLIED_TYPE AGNALDKKOLE, List<int> BJKDLHDBFCJ)
    {
        GameDefine.EDIRECTION GVar1;
        Vector2 VVar2;
        bool bVar3;
        EPARTY_TYPE GVar5;
        EPARTY_TYPE GVar6;
        GameDefine.EFRIEND_FOE_TYPE GVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        List<BattlePawn> this_00;
        List<BattlePawn> this_01;
        BattlePartyManager pBVar11;
        List<BattlePawn> pLVar12;
        BattlePawn pBVar13;
        BattlePawn item;
        List<BattlePawn> this_02;
        Pawn pPVar14;
        List<int> this_03;
        BattleParty pBVar15;
        BattlePawnStatus pBVar16;
        int uVar19;
        bool cVar18;
        AppliedSpellStr auStack_240;
        BattlePawnSkillStr auStack_240_skill;

        iVar10 = JKAPBKMDFHI.mTermsValue;
        if ((99999) < (iVar10))
        {
            this_00 = new();
            this_01 = new();
            pBVar11 = BattlePartyManager.Instance;
            pLVar12 = pBVar11.GetCurrentRoundAllPawnList(true);
            uVar19 = 0;
            while (true)
            {
                iVar8 = pLVar12.Count;
                if ((iVar8) <= (uVar19))
                {
                    break;
                }
                GVar5 = this.GetPartyType();
                pBVar13 = pLVar12[uVar19];
                GVar6 = pBVar13.GetPartyType();
                GVar7 = BattleUtility.IsFriendOrFoe(GVar5, GVar6);
                if (GVar7 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                {
                    item = pLVar12[uVar19];
                    this_02 = this_00;
                    this_02.Add(item);
                }
                else
                {
                    GVar5 = this.GetPartyType();
                    pBVar13 = pLVar12[uVar19];
                    GVar6 = pBVar13.GetPartyType();
                    GVar7 = BattleUtility.IsFriendOrFoe(GVar5, GVar6);
                    if (GVar7 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                    {
                        item = pLVar12[uVar19];
                        this_02 = this_01;
                        this_02.Add(item);
                    }
                }
                uVar19 = (uVar19) + (1);
            }
            bVar3 = BattleUtility.GetChainSkillTersmCharGroup(iVar10, out EFRIEND_FOE_TYPE local_84, out int local_88);
            if (!(bVar3))
            {
                bVar3 = false;
                return bVar3;
            }
            if ((local_84) == EFRIEND_FOE_TYPE.FRIEND)
            {
                iVar10 = 0;
                do
                {
                    iVar8 = this_00.Count;
                    if ((iVar8) <= (iVar10))
                    {
                        bVar3 = false;
                        return bVar3;
                    }
                    pPVar14 = this_00[iVar10];
                    iVar8 = pPVar14.GetCharacterGroupUID();
                    iVar10 = (iVar10) + (1);
                } while ((iVar8) != (local_88));
            }
            else
            {
                if ((local_84) != EFRIEND_FOE_TYPE.FOE)
                {
                    bVar3 = false;
                    return bVar3;
                }
                iVar10 = 0;
                do
                {
                    iVar8 = this_01.Count;
                    if ((iVar8) <= (iVar10))
                    {
                        bVar3 = false;
                        return bVar3;
                    }
                    pPVar14 = this_01[iVar10];
                    iVar8 = pPVar14.GetCharacterGroupUID();
                    iVar10 = (iVar10) + (1);
                } while ((iVar8) != (local_88));
            }
            bVar3 = true;
            return bVar3;
        }
        bVar3 = true;
        switch (JKAPBKMDFHI.mTermsEnum)
        {
            case ESPELL_TERMS_TYPE.CRITICAL_ATTACK_IN_DAMAGE_EVENT:
                cVar18 = this.HBMPLFNKPJN.mIsCriticalDamageHit;
                bVar3 = (cVar18) != false;
                break;
            case ESPELL_TERMS_TYPE.ATTACK_TARGET_DIED_IN_DAMAGE_EVENT:
                cVar18 = this.HBMPLFNKPJN.mTargetDead;
                bVar3 = (cVar18) != false;
                break;
            case ESPELL_TERMS_TYPE.ENEMY_IN_MY_RANGE:
                iVar10 = this.HGFMODNPJIB.mDamageSkillAttackerUID;
                pBVar11 = BattlePartyManager.Instance;
                uVar19 = this.HGFMODNPJIB.mDamageSkillAttackerUID;
                pBVar13 = pBVar11.GetPawnByUID(uVar19, false);
                VVar2 = this.LGJNABFPJOO;
                GVar1 = this.PBNDPBLIHGB;
                GVar5 = this.GetPartyType();
                iVar8 = this.LDGHLMLGEDA;
                pLVar12 = BattleUtility.GetTargetListInRange(VVar2, GVar1, GVar5, iVar8, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY);
                bVar3 = pLVar12.Contains(pBVar13);
                bVar3 = ((0) < (iVar10)) && (bVar3);
                break;
            case ESPELL_TERMS_TYPE.POWER_HIT:
                cVar18 = this.NNAHCJADDMG.mIsActivePowerHit;
                bVar3 = (cVar18) != false;
                break;
            case ESPELL_TERMS_TYPE.APPLY_SPELL_WHEN_SPELL_SUCCESS_IN_CURRENT_HIT:
                bVar3 = (AGNALDKKOLE) == (BattlePawn.EPRESPELL_APPLIED_TYPE.SUCCESS);
                break;
            case ESPELL_TERMS_TYPE.APPLY_SPELL_WHEN_SPELL_FAIL_IN_CURRENT_HIT:
                bVar3 = (AGNALDKKOLE) == (BattlePawn.EPRESPELL_APPLIED_TYPE.FAIL);
                break;
            case ESPELL_TERMS_TYPE.TARGET_HP_UNDER_MY_HP:
                if ((0) < (this.BKMHMGGJMHI))
                {
                    pBVar11 = BattlePartyManager.Instance;
                    pBVar13 = pBVar11.GetPawnByUID(this.BKMHMGGJMHI, false);
                    pBVar16 = pBVar13.GetStatus();
                    iVar8 = pBVar16.GetHPValue_Current();
                    pBVar16 = this.GetStatus();
                    iVar10 = pBVar16.GetHPValue_Current();
                    return (iVar8) < (iVar10);
                }
                bVar3 = true;
                break;
            case ESPELL_TERMS_TYPE.TARGET_HP_OVER_MY_HP:
                if ((0) < (this.BKMHMGGJMHI))
                {
                    pBVar11 = BattlePartyManager.Instance;
                    pBVar13 = pBVar11.GetPawnByUID(this.BKMHMGGJMHI, false);
                    pBVar16 = pBVar13.GetStatus();
                    iVar8 = pBVar16.GetHPValue_Current();
                    pBVar16 = this.GetStatus();
                    iVar10 = pBVar16.GetHPValue_Current();
                    return (iVar10) < (iVar8);
                }
                bVar3 = true;
                break;
            case ESPELL_TERMS_TYPE.TARGET_DEFENSE_UNDER_MY_DEFENSE_50:
                if ((0) < (this.BKMHMGGJMHI))
                {
                    pBVar11 = BattlePartyManager.Instance;
                    pBVar13 = pBVar11.GetPawnByUID(this.BKMHMGGJMHI, false);
                    pBVar16 = pBVar13.GetStatus();
                    if ((pBVar16) != (null))
                    {
                        iVar8 = pBVar16.GetDefenseValue_Current();
                        pBVar16 = this.GetStatus();
                        if ((pBVar16) != (null))
                        {
                            iVar9 = pBVar16.GetDefenseValue_Current();
                            iVar9 = Mathf.FloorToInt((iVar9) * (0.5f));
                            return (iVar8) <= (iVar9);
                        }
                    }
                }
                bVar3 = true;
                break;
            case ESPELL_TERMS_TYPE.ACTION_NOT_YET:
                this_03 = this.NJOPLFPJECE.GetDidActionPawnUIDList();
                iVar8 = this.GetUID();
                bVar3 = this_03.Contains(iVar8);
                bVar3 = !(bVar3);
                break;
            case ESPELL_TERMS_TYPE.GIMMICK_TOWER_IN_CLOSE:
                pBVar11 = BattlePartyManager.Instance;
                if ((this.NJOPLFPJECE) != (null))
                {
                    GVar5 = this.NJOPLFPJECE.GetPartyType();
                    if ((pBVar11) != (null))
                    {
                        var list = pBVar11.GetCurrentRoundFoeAllPawnUIDList(GVar5, false);
                        var uVar4 = Inlined.FUN_01712008(list);
                        return uVar4;
                    }
                }
                break;
            case ESPELL_TERMS_TYPE.ONLY_ONE_IN_PARTY:
                iVar10 = this.NJOPLFPJECE.GetMemberCount(false, false);
                bVar3 = (iVar10) < (2);
                break;
            case ESPELL_TERMS_TYPE.NOT_ONLY_ONE_IN_PARTY:
                iVar10 = this.NJOPLFPJECE.GetMemberCount(false, false);
                bVar3 = (1) < (iVar10);
                break;
            case ESPELL_TERMS_TYPE.MY_PARTY_MEMBER_LESS_THAN_ENEMY_PARTY_MEMBER:
                if ((0) < (this.BKMHMGGJMHI))
                {
                    pBVar11 = BattlePartyManager.Instance;
                    pBVar13 = pBVar11.GetPawnByUID(this.BKMHMGGJMHI, false);
                    pBVar11 = BattlePartyManager.Instance;
                    iVar8 = pBVar13.GetPartyUID();
                    pBVar15 = pBVar11.GetPartyByUID(iVar8);
                    iVar8 = this.NJOPLFPJECE.GetMemberCount(false, false);
                    iVar10 = pBVar15.GetMemberCount(false, false);
                    return (iVar8) < (iVar10);
                }
                bVar3 = true;
                break;
            case ESPELL_TERMS_TYPE.SOURCE_HP_FULL:
                pBVar16 = this.GetStatus();
                iVar8 = pBVar16.GetHPValue_Current();
                pBVar16 = this.GetStatus();
                iVar9 = pBVar16.GetHPValue_Origin();
                bVar3 = (iVar9) <= (iVar8);
                break;
            case ESPELL_TERMS_TYPE.SOURCE_APPLIED_SPELL_SHIELD:
                auStack_240 = this.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.SHIELD);
                if ((auStack_240.mSpellInfo.mTableID) < (1))
                {
                    auStack_240 = this.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.COUNT_SHIELD);
                    if ((auStack_240.mSpellInfo.mTableID) < (1))
                    {
                        bVar3 = false;
                        return bVar3;
                    }
                }
                bVar3 = true;
                break;
            case ESPELL_TERMS_TYPE.SOURCE_APPLIED_SPELL_INVINCIBLE:
                auStack_240 = this.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.INVINCIBLE);
                bVar3 = (0) < (auStack_240.mSpellInfo.mTableID);
                break;
            case ESPELL_TERMS_TYPE.ATTACKER_COUNT_OVER_TWO:
                pBVar11 = BattlePartyManager.Instance;
                iVar8 = this.GetPartyUID();
                pBVar15 = pBVar11.GetPartyByUID(iVar8);
                iVar10 = pBVar15.GetCoopJoinPawnCount();
                bVar3 = (0) < (iVar10);
                break;
            case ESPELL_TERMS_TYPE.ATTACKER_COUNT_OVER_THREE:
                pBVar11 = BattlePartyManager.Instance;
                iVar8 = this.GetPartyUID();
                pBVar15 = pBVar11.GetPartyByUID(iVar8);
                iVar10 = pBVar15.GetCoopJoinPawnCount();
                bVar3 = (1) < (iVar10);
                break;
            case ESPELL_TERMS_TYPE.ATTACKER_COUNT_OVER_FOUR:
                pBVar11 = BattlePartyManager.Instance;
                iVar8 = this.GetPartyUID();
                pBVar15 = pBVar11.GetPartyByUID(iVar8);
                iVar10 = pBVar15.GetCoopJoinPawnCount();
                bVar3 = (2) < (iVar10);
                break;
            case ESPELL_TERMS_TYPE.SPELL_TARGET_COUNT_OVER_THREE:
                iVar10 = BJKDLHDBFCJ.Count;
                bVar3 = (2) < (iVar10);
                break;
            case ESPELL_TERMS_TYPE.SPELL_TARGET_COUNT_OVER_FOUR:
                iVar8 = BJKDLHDBFCJ.Count;
                bVar3 = (3) < (iVar8);
                break;
            case ESPELL_TERMS_TYPE.SPELL_TARGET_HP_OVER_50:
                pBVar16 = this.GetStatus();
                iVar8 = pBVar16.GetHPValue_Current();
                pBVar16 = this.GetStatus();
                iVar9 = pBVar16.GetHPValue_Origin();
                iVar10 = 0;
                if ((iVar9) != (0))
                {
                    iVar10 = (iVar8) / (iVar9);
                }
                bVar3 = (0x31) < ((iVar10) * (100));
                break;
            case ESPELL_TERMS_TYPE.SPELL_TARGET_HP_UNDER_50:
                pBVar16 = this.GetStatus();
                iVar8 = pBVar16.GetHPValue_Current();
                pBVar16 = this.GetStatus();
                iVar9 = pBVar16.GetHPValue_Origin();
                iVar10 = 0;
                if ((iVar9) != (0))
                {
                    iVar10 = (iVar8) / (iVar9);
                }
                bVar3 = ((iVar10) * (100)) < (0x32);
                break;
            case ESPELL_TERMS_TYPE.COOLTIME_NOT_ZERO_ACTIVE_SKILL2:
                iVar8 = 1;
                auStack_240_skill = this.GetNormalSkill(iVar8, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                bVar3 = (0) < (auStack_240_skill.mCoolTime_Current);
                break;
            case ESPELL_TERMS_TYPE.COOLTIME_NOT_ZERO_ACTIVE_SKILL3:
                iVar8 = 2;
                auStack_240_skill = this.GetNormalSkill(iVar8, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                bVar3 = (0) < (auStack_240_skill.mCoolTime_Current);
                break;
            case ESPELL_TERMS_TYPE.TARGET_ATTACK_UNDER_MY_ATTACK:
                if ((0) < (this.BKMHMGGJMHI))
                {
                    pBVar11 = BattlePartyManager.Instance;
                    pBVar13 = pBVar11.GetPawnByUID(this.BKMHMGGJMHI, false);
                    pBVar16 = pBVar13.GetStatus();
                    iVar8 = pBVar16.GetAttackValue_Current();
                    pBVar16 = this.GetStatus();
                    iVar10 = pBVar16.GetAttackValue_Current();
                    return (iVar8) < (iVar10);
                }
                bVar3 = true;
                break;
            case ESPELL_TERMS_TYPE.TARGET_ATTACK_OVER_MY_ATTACK:
                if ((0) < (this.BKMHMGGJMHI))
                {
                    pBVar11 = BattlePartyManager.Instance;
                    pBVar13 = pBVar11.GetPawnByUID(this.BKMHMGGJMHI, false);
                    pBVar16 = pBVar13.GetStatus();
                    iVar8 = pBVar16.GetAttackValue_Current();
                    pBVar16 = this.GetStatus();
                    iVar10 = pBVar16.GetAttackValue_Current();
                    return (iVar10) < (iVar8);
                }
                bVar3 = true;
                break;
            case ESPELL_TERMS_TYPE.TARGET_IN_MY_RANGE:
                if ((0) < (this.BKMHMGGJMHI))
                {
                    pBVar11 = BattlePartyManager.Instance;
                    if ((pBVar11) != (null))
                    {
                        pBVar13 = pBVar11.GetPawnByUID(this.BKMHMGGJMHI, false);
                        VVar2 = this.LGJNABFPJOO;
                        GVar1 = this.PBNDPBLIHGB;
                        GVar5 = this.GetPartyType();
                        iVar8 = this.LDGHLMLGEDA;
                        bVar3 = BattleUtility.IsTargetInRange(VVar2, GVar1, GVar5, iVar8, true, GameDefine.ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE, GameDefine.ESKILL_TARGET_TYPE.ENEMY, pBVar13);
                        return bVar3;
                    }
                }
                bVar3 = true;
                break;
            case ESPELL_TERMS_TYPE.TARGET_STAMP_DEBUFF_FROST_HAVE_OVER_ONE:
                iVar10 = this.GetAppliedSpellCountBySpellType(GameDefine.ESPELL_TYPE.STAMP_DEBUFF_FROST, false);
                bVar3 = (0) < (iVar10);
                break;
            case ESPELL_TERMS_TYPE.SOURCE_HIDE:
                auStack_240 = this.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.HIDE);
                if ((0) < (auStack_240.mSpellInfo.mTableID))
                {
                    bVar3 = true;
                    break;
                }
                cVar18 = this.NNAHCJADDMG.mIsHide;
                bVar3 = (cVar18) != false;
                break;
            case ESPELL_TERMS_TYPE.SOURCE_NOT_APPLIED_BOSSSHIELD_AND_WEAKNAKEDNESS:
                auStack_240 = this.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.BOSS_SHIELD);
                var auStack_240_1 = this.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.WEAK_NAKEDNESS);
                if (((0) < (auStack_240.mSpellInfo.mTableID)) || 0 < auStack_240_1.mSpellInfo.mTableID)
                {
                    bVar3 = false;
                    return bVar3;
                }
                bVar3 = true;
                break;
            case ESPELL_TERMS_TYPE.SOURCE_NOT_APPLIED_BOSSSHIELD:
                auStack_240 = this.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.BOSS_SHIELD);
                bVar3 = (auStack_240.mSpellInfo.mTableID) < (1);
                break;
            case ESPELL_TERMS_TYPE.SOURCE_APPLIED_OVERLAPSTAMP_5:
                auStack_240 = this.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.OVERLAP_STAMP);
                bVar3 = (4) < (auStack_240.mSpellInfo.mChangeValue01);
                break;
            case ESPELL_TERMS_TYPE.SOURCE_APPLIED_OVERLAPSTAMP_10:
                auStack_240 = this.GetAppliedSpellBySpellType(GameDefine.ESPELL_TYPE.OVERLAP_STAMP);
                bVar3 = (9) < (auStack_240.mSpellInfo.mChangeValue01);
                break;
            case ESPELL_TERMS_TYPE.TARGET_COUNT_ONE_BELOW:
                iVar10 = BJKDLHDBFCJ.Count;
                bVar3 = (iVar10) < (2);
                break;
            case ESPELL_TERMS_TYPE.TARGET_COUNT_TWO_BELOW:
                iVar8 = BJKDLHDBFCJ.Count;
                bVar3 = (iVar8) < (3);
                break;
            case ESPELL_TERMS_TYPE.TARGET_APPLIED_OVER_KEEPDAMAGE_5:
                pBVar11 = BattlePartyManager.Instance;
                pBVar13 = pBVar11.GetPawnByUID(this.BKMHMGGJMHI, false);
                bVar3 = pBVar13 == null;
                if (!(bVar3))
                {
                    iVar8 = pBVar13.GetAppliedSpellCountBySpellType(GameDefine.ESPELL_TYPE.KEEP_DAMAGE, false);
                    if ((4) < (iVar8))
                    {
                        bVar3 = true;
                        break;
                    }
                }
                bVar3 = false;
                break;
        }
        return bVar3;
    }

    public List<int> CheckSpell_Target(BattlePawnSpellStr JKAPBKMDFHI, List<int> JDKIJCPHLCC, List<int> CGAJFIPPALH)
    {
        int iVar1;
        int uVar3;
        bool bVar4;
        int iVar5;
        EPARTY_TYPE GVar6;
        EPARTY_TYPE GVar7;
        GameDefine.EFRIEND_FOE_TYPE GVar8;
        int iVar9;
        int iVar10;
        int uVar11;
        int iVar12;
        List<int> pLVar13;
        BattlePartyManager pBVar14;
        BattlePawn pBVar15;
        List<int> this_00;
        List<BattlePawn> this_01;
        TableManager pTVar16;
        BattlePawnStatus pBVar17;
        List<int> pLVar18;
        RandomClass pRVar19;
        int index;
        CharacterTableStr GStack_128;
        ESPELL_TARGET_GROUP_TYPE uVar2;

        pLVar13 = new();
        uVar2 = JKAPBKMDFHI.mTargetGroupEnum;
        pLVar18 = CGAJFIPPALH;
        if (uVar2 != ESPELL_TARGET_GROUP_TYPE.IN_SKILL_TARGET)
        {
            pLVar18 = JDKIJCPHLCC;
        }
        if (uVar2 != ESPELL_TARGET_GROUP_TYPE.IN_SKILL_TARGET && uVar2 != ESPELL_TARGET_GROUP_TYPE.ALL_SKILL_TARGET)
        {
            pLVar18 = pLVar13;
        }
        if (uVar2 == ESPELL_TARGET_GROUP_TYPE.OUT_SKILL_TARGET)
        {
            iVar10 = 0;
            while (true)
            {
                iVar5 = JDKIJCPHLCC.Count;
                if ((iVar5) <= (iVar10))
                {
                    break;
                }
                iVar5 = JDKIJCPHLCC[iVar10];
                bVar4 = CGAJFIPPALH.Contains(iVar5);
                if (!(bVar4))
                {
                    iVar5 = JDKIJCPHLCC[iVar10];
                    pLVar13.Add(iVar5);
                }
                iVar10 = (iVar10) + (1);
            }
        }
        pBVar14 = BattlePartyManager.Instance;
        pBVar15 = pBVar14.GetPawnByUID(JKAPBKMDFHI.mSourcePawnUID, false);
        this_00 = new();
        this_01 = new();
        pLVar13 = pLVar18;
        switch (JKAPBKMDFHI.mTargetEnum)
        {
            case ESPELL_TARGET_TYPE.ME:
                iVar5 = this.GetUID();
                this_00.Add(iVar5);
                pLVar13 = this_00;
                break;
            case ESPELL_TARGET_TYPE.FREEZED:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    bVar4 = pBVar15.IsAppliedSpell(GameDefine.ESPELL_TYPE.FREEZE, false);
                    if (bVar4)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.NOT_ACTION:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    uVar11 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(uVar11, false);
                    bVar4 = pBVar15.IsAppliedSpell_NotAction();
                    if (bVar4)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.SELECT_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        goto switchD_01712e14_caseD_1;
                    }
                    iVar1 = this.BKMHMGGJMHI;
                    iVar5 = pLVar18[iVar10];
                    if ((iVar1) == (iVar5))
                    {
                        break;
                    }
                    iVar10 = (iVar10) + (1);
                }
                iVar5 = pLVar18[iVar10];
                this_00.Add(iVar5);
                pLVar13 = this_00;
                break;
            case ESPELL_TARGET_TYPE.NOT_SELECT_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    iVar1 = this.BKMHMGGJMHI;
                    iVar5 = pLVar18[iVar10];
                    if ((iVar1) != (iVar5))
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.SWOON_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    bVar4 = pBVar15.IsAppliedSpell(GameDefine.ESPELL_TYPE.SWOON, false);
                    if (bVar4)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.SLEEP_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    bVar4 = pBVar15.IsAppliedSpell(GameDefine.ESPELL_TYPE.SLEEP, false);
                    if (bVar4)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.MY_PARTY:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    uVar11 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(uVar11, false);
                    GVar6 = this.GetPartyType();
                    GVar7 = pBVar15.GetPartyType();
                    GVar8 = BattleUtility.IsFriendOrFoe(GVar6, GVar7);
                    if (GVar8 == (GameDefine.EFRIEND_FOE_TYPE.FRIEND))
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.ENEMY_PARTY:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    uVar11 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(uVar11, false);
                    GVar6 = this.GetPartyType();
                    GVar7 = pBVar15.GetPartyType();
                    GVar8 = BattleUtility.IsFriendOrFoe(GVar6, GVar7);
                    if (GVar8 == (GameDefine.EFRIEND_FOE_TYPE.FOE))
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.SKILL_TARGET_ALL_EXCEPT_ME:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    iVar5 = pLVar18[iVar10];
                    iVar12 = pBVar15.GetUID();
                    if ((iVar5) != (iVar12))
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.STONED:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    bVar4 = pBVar15.IsAppliedSpell(GameDefine.ESPELL_TYPE.STONE, false);
                    if (bVar4)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.SILENTED:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    bVar4 = pBVar15.IsAppliedSpell(GameDefine.ESPELL_TYPE.SILENT, false);
                    if (bVar4)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.MUTATIONED:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    bVar4 = pBVar15.IsAppliedSpell(GameDefine.ESPELL_TYPE.MUTATION, false);
                    if (bVar4)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.SKILL_TARGET_ALL_EXCEPT_NEXUS:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    if ((pBVar15.KGHDLGJPMPD) == (false))
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.BOSS:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    if ((pBVar15.CNAHPPGCNJK) == ECHARACTER_TYPE.BOSS)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.GIMMICK_TOWER:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    if ((pBVar15.CNAHPPGCNJK) == ECHARACTER_TYPE.GIMMICK_TOWER)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.HP_PERCENT_LOWEST_IN_SOURCE_PARTY:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    uVar11 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(uVar11, false);
                    iVar5 = this.GetPartyUID();
                    iVar12 = pBVar15.GetPartyUID();
                    if ((iVar5) == (iVar12))
                    {
                        this_01.Add(pBVar15);
                    }
                    iVar10 = (iVar10) + (1);
                }
                uVar11 = 0;
                index = -1;
                iVar10 = 9999999;
                while (true)
                {
                    iVar5 = this_01.Count;
                    if ((iVar5) <= (uVar11))
                    {
                        break;
                    }
                    pBVar15 = this_01[uVar11];
                    pBVar17 = pBVar15.GetStatus();
                    iVar5 = pBVar17.GetHPValue_Current();
                    pBVar15 = this_01[uVar11];
                    pBVar17 = pBVar15.GetStatus();
                    iVar12 = pBVar17.GetHPValue_Origin();
                    iVar1 = 0;
                    if ((iVar12) != (0))
                    {
                        iVar1 = ((iVar5) * (100)) / (iVar12);
                    }
                    iVar5 = Mathf.FloorToInt((iVar1) * (1000.0f));
                    iVar5 = Mathf.FloorToInt((iVar5) * (0.001f));
                    uVar3 = uVar11;
                    if ((iVar10) <= (iVar5))
                    {
                        iVar5 = iVar10;
                        uVar3 = index;
                    }
                    index = uVar3;
                    uVar11 = (uVar11) + (1);
                    iVar10 = iVar5;
                }
                pLVar13 = this_00;
                if ((-(1)) < (index))
                {
                    iVar5 = this_01[index].GetUID();
                    this_00.Add(iVar5);
                    pLVar13 = this_00;
                }
                break;
            case ESPELL_TARGET_TYPE.CURRENT_ATTACK_VALUE_HIGHEST_IN_SOURCE_PARTY:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    uVar11 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(uVar11, false);
                    iVar5 = this.GetPartyUID();
                    iVar12 = pBVar15.GetPartyUID();
                    if ((iVar5) == (iVar12))
                    {
                        this_01.Add(pBVar15);
                    }
                    iVar10 = (iVar10) + (1);
                }
                uVar11 = 0;
                iVar5 = 0;
                index = -1;
                while (true)
                {
                    iVar12 = this_01.Count;
                    if ((iVar12) <= (uVar11))
                    {
                        break;
                    }
                    pBVar15 = this_01[uVar11];
                    pBVar17 = pBVar15.GetStatus();
                    iVar12 = pBVar17.GetHPValue_Current();
                    pBVar15 = this_01[uVar11];
                    pBVar17 = pBVar15.GetStatus();
                    iVar9 = pBVar17.GetHPValue_Origin();
                    iVar10 = 0;
                    if ((iVar9) != (0))
                    {
                        iVar10 = ((iVar12) * (100)) / (iVar9);
                    }
                    iVar12 = Mathf.FloorToInt((iVar10) * (1000.0f));
                    Mathf.FloorToInt((iVar12) * (0.001f));
                    pBVar15 = this_01[uVar11];
                    pBVar17 = pBVar15.GetStatus();
                    iVar12 = pBVar17.GetAttackValue_Current();
                    if ((iVar5) < (iVar12))
                    {
                        pBVar15 = this_01[uVar11];
                        pBVar17 = pBVar15.GetStatus();
                        iVar5 = pBVar17.GetAttackValue_Current();
                        index = uVar11;
                    }
                    uVar11 = (uVar11) + (1);
                }
                pLVar13 = this_00;
                if ((index) < (0))
                {
                    break;
                }
                iVar5 = this_01[index].GetUID();
                this_00.Add(iVar5);
                pLVar13 = this_00;
                break;
            case ESPELL_TARGET_TYPE.RANDOM_IN_SOURCE_PARTY:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    uVar11 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(uVar11, false);
                    iVar5 = this.GetPartyUID();
                    iVar12 = pBVar15.GetPartyUID();
                    if ((iVar5) == (iVar12))
                    {
                        this_01.Add(pBVar15);
                    }
                    iVar10 = (iVar10) + (1);
                }
                iVar10 = this_01.Count;
                pLVar13 = this_00;
                if ((iVar10) < (1))
                {
                    break;
                }
                pRVar19 = RandomClass.Instance;
                iVar5 = this_01.Count;
                iVar5 = pRVar19.Random_BaseInt(0, iVar5, true);
                iVar5 = this_01[iVar5].GetUID();
                this_00.Add(iVar5);
                pLVar13 = this_00;
                break;
            case ESPELL_TARGET_TYPE.HP_PERCENT_LOWEST:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    this_01.Add(pBVar15);
                    iVar10 = (iVar10) + (1);
                }
                uVar11 = 0;
                index = -1;
                iVar10 = 9999999;
                while (true)
                {
                    iVar5 = this_01.Count;
                    if ((iVar5) <= (uVar11))
                    {
                        break;
                    }
                    pBVar15 = this_01[uVar11];
                    pBVar17 = pBVar15.GetStatus();
                    iVar5 = pBVar17.GetHPValue_Current();
                    pBVar15 = this_01[uVar11];
                    pBVar17 = pBVar15.GetStatus();
                    iVar12 = pBVar17.GetHPValue_Origin();
                    iVar1 = 0;
                    if ((iVar12) != (0))
                    {
                        iVar1 = ((iVar5) * (100)) / (iVar12);
                    }
                    iVar5 = Mathf.FloorToInt((iVar1) * (1000.0f));
                    iVar5 = Mathf.FloorToInt((iVar5) * (0.001f));
                    uVar3 = uVar11;
                    if ((iVar10) <= (iVar5))
                    {
                        iVar5 = iVar10;
                        uVar3 = index;
                    }
                    index = uVar3;
                    uVar11 = (uVar11) + (1);
                    iVar10 = iVar5;
                }
                pLVar13 = this_00;
                if ((-(1)) < (index))
                {
                    iVar5 = this_01[index].GetUID();
                    this_00.Add(iVar5);
                    pLVar13 = this_00;
                }
                break;
            case ESPELL_TARGET_TYPE.ATTACK_VALUE_HIGHEST:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    this_01.Add(pBVar15);
                    iVar10 = (iVar10) + (1);
                }
                uVar11 = 0;
                iVar5 = 0;
                index = -1;
                while (true)
                {
                    iVar12 = this_01.Count;
                    if ((iVar12) <= (uVar11))
                    {
                        break;
                    }
                    pBVar15 = this_01[uVar11];
                    pBVar17 = pBVar15.GetStatus();
                    iVar12 = pBVar17.GetHPValue_Current();
                    pBVar15 = this_01[uVar11];
                    pBVar17 = pBVar15.GetStatus();
                    iVar9 = pBVar17.GetHPValue_Origin();
                    iVar10 = 0;
                    if ((iVar9) != (0))
                    {
                        iVar10 = ((iVar12) * (100)) / (iVar9);
                    }
                    iVar12 = Mathf.FloorToInt((iVar10) * (1000.0f));
                    Mathf.FloorToInt((iVar12) * (0.001f));
                    pBVar15 = this_01[uVar11];
                    pBVar17 = pBVar15.GetStatus();
                    iVar12 = pBVar17.GetAttackValue_Current();
                    if ((iVar5) < (iVar12))
                    {
                        pBVar15 = this_01[uVar11];
                        pBVar17 = pBVar15.GetStatus();
                        iVar5 = pBVar17.GetAttackValue_Current();
                        index = uVar11;
                    }
                    uVar11 = (uVar11) + (1);
                }
                pLVar13 = this_00;
                if ((index) < (0))
                {
                    break;
                }
                iVar5 = this_01[index].GetUID();
                this_00.Add(iVar5);
                pLVar13 = this_00;
                break;
            case ESPELL_TARGET_TYPE.RANDOM:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    this_01.Add(pBVar15);
                    iVar10 = (iVar10) + (1);
                }
                iVar10 = this_01.Count;
                pLVar13 = this_00;
                if ((iVar10) < (1))
                {
                    break;
                }
                pRVar19 = RandomClass.Instance;
                iVar5 = this_01.Count;
                iVar5 = pRVar19.Random_BaseInt(0, iVar5, true);
                iVar5 = this_01[iVar5].GetUID();
                this_00.Add(iVar5);
                pLVar13 = this_00;
                break;
            case ESPELL_TARGET_TYPE.ME_AND_TARGET:
                iVar5 = this.GetUID();
                this_00.Add(iVar5);
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        goto switchD_01712e14_caseD_1;
                    }
                    iVar1 = this.BKMHMGGJMHI;
                    iVar5 = pLVar18[iVar10];
                    if ((iVar1) == (iVar5))
                    {
                        break;
                    }
                    iVar10 = (iVar10) + (1);
                }
                iVar5 = pLVar18[iVar10];
                this_00.Add(iVar5);
                pLVar13 = this_00;
                break;
            case ESPELL_TARGET_TYPE.ATTACK_RANGE_ROOK_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    if ((pBVar15.GDOBJHAKGOO) == ECHAR_ATTACK_RANGE_TYPE.ROOK)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.ATTACK_RANGE_BISHOP_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    if ((pBVar15.GDOBJHAKGOO) == ECHAR_ATTACK_RANGE_TYPE.BISHOP)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.ATTACK_RANGE_KING_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    if ((pBVar15.GDOBJHAKGOO) == ECHAR_ATTACK_RANGE_TYPE.KING)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.ATTACK_RANGE_KNIGHT_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    if ((pBVar15.GDOBJHAKGOO) == ECHAR_ATTACK_RANGE_TYPE.KNIGHT)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.ATTACK_RANGE_QUEEN_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    if ((pBVar15.GDOBJHAKGOO) == ECHAR_ATTACK_RANGE_TYPE.QUEEN)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.CHARACTER_STAT_TYPE_HP_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    pTVar16 = TableManager.Instance;
                    iVar5 = pBVar15.GetCharacterTableID();
                    GStack_128 = pTVar16.GetCharacterTable(iVar5);
                    if ((GStack_128.mCharacterStatType) == ECHARACTER_STAT_TYPE.HP)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.CHARACTER_STAT_TYPE_ATTACK_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    pTVar16 = TableManager.Instance;
                    iVar5 = pBVar15.GetCharacterTableID();
                    GStack_128 = pTVar16.GetCharacterTable(iVar5);
                    if ((GStack_128.mCharacterStatType) == ECHARACTER_STAT_TYPE.ATTACK)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.CHARACTER_STAT_TYPE_DEFENSE_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    pTVar16 = TableManager.Instance;
                    iVar5 = pBVar15.GetCharacterTableID();
                    GStack_128 = pTVar16.GetCharacterTable(iVar5);
                    if ((GStack_128.mCharacterStatType) == ECHARACTER_STAT_TYPE.DEFENSE)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.CHARACTER_STAT_TYPE_SUPPORT_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    pTVar16 = TableManager.Instance;
                    iVar5 = pBVar15.GetCharacterTableID();
                    GStack_128 = pTVar16.GetCharacterTable(iVar5);
                    if ((GStack_128.mCharacterStatType) == ECHARACTER_STAT_TYPE.SUPPORT)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.REDUCE_ATTACK_RANGE_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    bVar4 = pBVar15.IsAppliedSpell(GameDefine.ESPELL_TYPE.REDUCE_ATTACK_RANGE, false);
                    if (bVar4)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.SHIELD_APPLIED_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    bVar4 = pBVar15.IsAppliedSpell(GameDefine.ESPELL_TYPE.SHIELD, false);
                    if (bVar4)
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.STAMP_FIVE_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    iVar5 = pBVar15.GetAppliedSpellCountBySpellType(GameDefine.ESPELL_TYPE.STAMP_DEBUFF, true);
                    if ((4) < (iVar5))
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.STAMP_ONE_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    iVar5 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(iVar5, false);
                    iVar5 = pBVar15.GetAppliedSpellCountBySpellType(GameDefine.ESPELL_TYPE.STAMP_DEBUFF, true);
                    if ((0) < (iVar5))
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.CURRENT_HP_OVER_50_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    uVar11 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(uVar11, false);
                    pBVar17 = pBVar15.GetStatus();
                    iVar5 = pBVar17.GetHPValue_Current();
                    pBVar17 = pBVar15.GetStatus();
                    iVar12 = pBVar17.GetHPValue_Origin();
                    iVar12 = Mathf.FloorToInt((iVar12) * (0.5f));
                    if ((iVar12) <= (iVar5))
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
            case ESPELL_TARGET_TYPE.CURRENT_HP_BELOW_50_TARGET:
                iVar10 = 0;
                while (true)
                {
                    iVar5 = pLVar18.Count;
                    pLVar13 = this_00;
                    if ((iVar5) <= (iVar10))
                    {
                        break;
                    }
                    pBVar14 = BattlePartyManager.Instance;
                    uVar11 = pLVar18[iVar10];
                    pBVar15 = pBVar14.GetPawnByUID(uVar11, false);
                    pBVar17 = pBVar15.GetStatus();
                    iVar5 = pBVar17.GetHPValue_Current();
                    pBVar17 = pBVar15.GetStatus();
                    iVar12 = pBVar17.GetHPValue_Origin();
                    iVar12 = Mathf.FloorToInt((iVar12) * (0.5f));
                    if ((iVar5) < (iVar12))
                    {
                        iVar5 = pLVar18[iVar10];
                        this_00.Add(iVar5);
                    }
                    iVar10 = (iVar10) + (1);
                }
                break;
        }
    switchD_01712e14_caseD_1:
        pLVar18 = new();
        iVar10 = 0;
        if ((JKAPBKMDFHI.mTargetCount) != (1))
        {
            iVar10 = 0x10b;
        }
        if ((iVar10) == (0))
        {
            iVar5 = pLVar13.Count;
            if ((0) < (iVar5))
            {
                pRVar19 = RandomClass.Instance;
                iVar5 = pLVar13.Count;
                iVar5 = pRVar19.Random_BaseInt(0, iVar5, true);
                iVar5 = pLVar13[iVar5];
                pLVar18.Add(iVar5);
            }
        }
        else if (iVar10 == 0x10b)
        {
            iVar10 = 0;
            while (true)
            {
                iVar5 = pLVar13.Count;
                if ((iVar5) <= (iVar10))
                {
                    break;
                }
                iVar5 = pLVar13[iVar10];
                pLVar18.Add(iVar5);
                iVar10 = (iVar10) + (1);
            }
        }
        return pLVar18;
    }
}