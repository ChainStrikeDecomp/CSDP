using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;
using static hive.ResultAPI;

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

    private BattlePawn GetBattlePawnReference()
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
}
