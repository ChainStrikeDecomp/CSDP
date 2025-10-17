using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
        pDVar1.Add(0, this_00);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_01 = new(pBVar2);
        pDVar1.Add(1, this_01);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_02 = new(pBVar2);
        pDVar1.Add(2, this_02);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_03 = new(pBVar2);
        pDVar1.Add(3, this_03);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_04 = new(pBVar2);
        pDVar1.Add(4, this_04);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_05 = new(pBVar2);
        pDVar1.Add(5, this_05);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_06 = new(pBVar2);
        pDVar1.Add(6, this_06);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_07 = new(pBVar2);
        pDVar1.Add(7, this_07);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_08 = new(pBVar2);
        pDVar1.Add(8, this_08);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_09 = new(pBVar2);
        pDVar1.Add(9, this_09);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_10 = new(pBVar2);
        pDVar1.Add(10, this_10);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_11 = new(pBVar2);
        pDVar1.Add(0xb, this_11);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_12 = new(pBVar2);
        pDVar1.Add(0xc, this_12);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_13 = new(pBVar2);
        pDVar1.Add(0xd, this_13);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_14 = new(pBVar2);
        pDVar1.Add(0xe, this_14);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_15 = new(pBVar2);
        pDVar1.Add(0xf, this_15);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_16 = new(pBVar2);
        pDVar1.Add(0x10, this_16);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_17 = new(pBVar2);
        pDVar1.Add(0x11, this_17);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_18 = new(pBVar2);
        pDVar1.Add(0x12, this_18);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_19 = new(pBVar2);
        pDVar1.Add(0x13, this_19);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_20 = new(pBVar2);
        pDVar1.Add(0x14, this_20);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_21 = new(pBVar2);
        pDVar1.Add(0x15, this_21);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_22 = new(pBVar2);
        pDVar1.Add(0x16, this_22);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_23 = new(pBVar2);
        pDVar1.Add(0x17, this_23);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_24 = new(pBVar2);
        pDVar1.Add(0x18, this_24);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_25 = new(pBVar2);
        pDVar1.Add(0x19, this_25);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_26 = new(pBVar2);
        pDVar1.Add(0x1a, this_26);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_27 = new(pBVar2);
        pDVar1.Add(0x1b, this_27);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_28 = new(pBVar2);
        pDVar1.Add(0x1c, this_28);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_29 = new(pBVar2);
        pDVar1.Add(0x1f, this_29);
        pDVar1 = this.IDPBNPEDBKM;
        pBVar2 = this.GetBattlePawnReference();
        this_30 = new(pBVar2);
        if ((pDVar1) != (null))
        {
            pDVar1.Add(0x20, this_30);
            pDVar1 = this.IDPBNPEDBKM;
            pBVar2 = this.GetBattlePawnReference();
            this_31 = new(pBVar2);
            pDVar1.Add(0x21, this_31);
            pDVar1 = this.IDPBNPEDBKM;
            pBVar2 = this.GetBattlePawnReference();
            this_32 = new(pBVar2);
            pDVar1.Add(0x22, this_32);
            pDVar1 = this.IDPBNPEDBKM;
            pBVar2 = this.GetBattlePawnReference();
            this_33 = new(pBVar2);
            pDVar1.Add(0x23, this_33);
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
                pDVar1.Add(0x1d, this_34);
                if ((this.CNAHPPGCNJK) != ECHARACTER_TYPE.GIMMICK_TOWER)
                {
                    return;
                }
                pDVar1 = this.IDPBNPEDBKM;
                pBVar2 = this.GetBattlePawnReference();
                this_35 = new(pBVar2);
                pDVar1.Add(0x1e, this_35);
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
                auStack_1c0 = Inlined.FUN_01a241ac(iVar44, iVar42, 1, iVar45, GStack_118.mGrade, local_770, 0);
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
                    auStack_268 = Inlined.FUN_01a241ac(iVar42, iVar45, 1, iVar46, GStack_118.mGrade, local_840, 0);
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
            local_740 = Inlined.FUN_01a241ac(GStack_118.mCoopAttackSkill.mSkillTableID, iVar42, 1, iVar45, uVar36, local_870);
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
            var uVar1 = local_740_set.mEquipmentSet.mSet_weights;
            if ((local_740_set.mEquipmentSet.mSkilId) != (0))
            {
                iVar42 = this.GetUID();
                local_898 = new();
                auStack_310 = Inlined.FUN_01a241ac(uVar1, 1, 3, iVar42, GStack_118.mGrade, local_898);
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
                auStack_3b8 = Inlined.FUN_01a241ac(iVar42, 1, 3, iVar45, GStack_118.mGrade, local_8c0);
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
                    auStack_460 = Inlined.FUN_01a241ac(local_740_equipmain.mSkill_id, 1, 3, iVar42, GStack_118.mGrade, local_8e8, 0);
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
}
