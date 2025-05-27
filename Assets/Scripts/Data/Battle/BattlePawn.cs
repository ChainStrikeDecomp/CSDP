using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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

}
