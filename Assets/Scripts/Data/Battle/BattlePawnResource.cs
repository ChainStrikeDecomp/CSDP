using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;
using static GameDefine;
using static UPSceneManager;

public class BattlePawnResource : PawnResource
{
    public static readonly string RESOURCE_NAME_FOOT;
    private Dictionary<int, PawnSkillResourceStr> ODMLOHAHPMI;
    private Dictionary<int, List<SpellResourceStr>> HDNKLENGNAN;
    private PawnResourceStr MIJHJOGNFMD;
    private BattlePawn DFCHAKNAAID;
    private EffectData OIEMGIJDJJI;
    private GameDefine.DamageScreenFlashStr DADODJNMGBE;
    private GameDefine.DamageScreenFlashStr MLCCDGHJDGC;
    private GameObject KCKJNCNJJLC;
    private Transform IEAAMEHGJLF;
    private List<CustomSpellResourceStr> JJIBKEJDINO;

    internal void Reload_SetResourceID_AllResource_ForBattleTool()
    {
        throw new NotImplementedException();
    }

    public enum ESpellEffectTimingType
    {
        Once = 0,
        Keep = 1,
        Destroy = 2,
        Damage = 3
    }

    public enum ESkillResourceLoadType
    {
        Base = 0,
        Coop = 1,
        Equipment = 2
    }

    private struct PawnResourceStr
    {
        public RuntimeAnimatorController mController;
        public RuntimeAnimatorController mSkillController;
        public EffectData mAppear;
        public EffectData mDie;
        public EffectData mTurnEnable;
        public EffectData mBeTargetedDebuff_GroundEffect;
        public EffectData mBeTargetedDebuff_GroundEffect_All;
        public EffectData mBeTargetedBuff_GroundEffect;
        public EffectData mBeTargetedBuff_GroundEffect_All;
        public EffectData mKnockBack;
        public EffectData mRevival;
        public int mDamageIndex;
        public EffectData[] mDamages;
        public int mFootStepIndex;
        public EffectData[,] mFootSteps;
        public int mFootStepCount_First;
        public int mFootStepCount_Second;
        public EffectData mSummonGimmickChangePositionEffect;
    }

    private struct SpellResourceStr
    {
        public EffectData mOnce;
        public EffectData mKeep;
        public EffectData mDestroy;
        public EffectData mDamage;
    }

    private struct CustomSpellResourceStr
    {
        public GameDefine.ESPELL_TYPE mSpellType;
        public SpellResourceStr mSpellResource;
    }

    private struct DamageEffectInfoStr
    {
        public GameDefine.DamageDirectionInfoStr mDamageDirection;
        public GameDefine.EffectResourceInfoStr[] mEffectDatas;
        public GameDefine.DamageScreenFlashStr mDamageScreenFlashStr;
        public string mHitCameraAnimEventName;
        public int useIndex;
    }

    private struct ScreenEffectInfoStr
    {
        public bool mIsSetData;
        public Color mBackColor;
        public GameDefine.ESCREEN_DIRECTION_TYPE mDirectionType;
    }

    private struct SequenceInfoStr
    {
        public int mResID_EffectData;
        public string mAnimationEventName;
    }

    private struct PawnSkillResourceStr
    {
        public int mSkillIndex;
        public string mAttackEffectResName;
        public GameDefine.AttackEffectInfoStr[] mAttackEffectInfo;
        public DamageEffectInfoStr[] mDamageEffectInfo;
        public Projectile[,] mProjectile;
        public int mProjectileArrayCount_First;
        public int mProjectileArrayCount_Second;
        public int mProjectileIndex;
        public ScreenEffectInfoStr mScreenEffectInfo;
    }

    public BattlePawnResource(Pawn JOLNENHDAAN, ref GameDefine.JoinBattleCharacterStr GBOKKMKAPFM, GameDefine.EPARTY_TYPE ALPCFOBOJJK) : base(JOLNENHDAAN, ref GBOKKMKAPFM, ALPCFOBOJJK)
    {
        Dictionary<int, PawnSkillResourceStr> this_00;
        Dictionary<int, List<SpellResourceStr>> this_01;
        List<CustomSpellResourceStr> this_02;
        LoadingTimeProfiler pLVar2;
        object[] pGVar3;
        string pSVar4;

        this_00 = new();
        this.ODMLOHAHPMI = this_00;
        this_01 = new();
        this.HDNKLENGNAN = this_01;
        this_02 = new();
        this.JJIBKEJDINO = this_02;
        this.PODKGCPKEGF = JOLNENHDAAN;
        this.DFCHAKNAAID = JOLNENHDAAN as BattlePawn;
        this.SetResourceID_CommonResource(ALPCFOBOJJK, ref GBOKKMKAPFM);
        pLVar2 = LoadingTimeProfiler.Instance;
        pGVar3 = Array.Empty<object>();
        pSVar4 = UtilityClass.StrFormat("Pawn Skill", pGVar3);
        if ((pLVar2) != (null))
        {
            pLVar2.ProfilingLoad(pSVar4);
            this.SetResourceID_SkillResource(BattlePawnResource.ESkillResourceLoadType.Base, ref GBOKKMKAPFM);
            this.SetResourceID_SkillResource(BattlePawnResource.ESkillResourceLoadType.Coop, ref GBOKKMKAPFM);
            this.SetResourceID_SkillResource(BattlePawnResource.ESkillResourceLoadType.Equipment, ref GBOKKMKAPFM);
            this.MakeCustomSpellEffect();
            pLVar2 = LoadingTimeProfiler.Instance;
            pGVar3 = Array.Empty<object>();
            pSVar4 = UtilityClass.StrFormat("Pawn Skill", pGVar3);
            if ((pLVar2) != (null))
            {
                pLVar2.ProfilingLoad(pSVar4);
                return;
            }
        }
    }

    public void MakeCustomSpellEffect()
    {
        bool bVar1;
        int iVar2;
        CharacterDataExtend x;
        CustomSpellResourceData pDVar3;
        UPResourceManager pUVar4;
        EffectData pOVar5;
        GameObject pOVar5_go;
        GameObject pAVar6;
        BattlePawn x_00;
        int index;
        List<CustomSpellResourceStr> this_00;
        string pSVar7;
        EffectData pEVar8;
        EffectData pEVar9;
        EffectData pEVar10;
        EffectData pEVar11;
        int iVar12;
        CustomSpellResourceStr local_88;

        x_00 = this.DFCHAKNAAID;
        bVar1 = x_00 == null;
        if (!(bVar1))
        {
            x = this.DFCHAKNAAID.GetCharacterExtendData();
            bVar1 = x == null;
            if (!(bVar1))
            {
                index = 0;
                while (true)
                {
                    iVar2 = x.customSpellResDataList.Count;
                    if ((iVar2) <= (index))
                    {
                        break;
                    }
                    pDVar3 = x.customSpellResDataList[index];
                    if (pDVar3.mSpellTypeValue == (0))
                    {
                        iVar12 = (int)pDVar3.mSpellType;
                    }
                    else
                    {
                        iVar12 = pDVar3.mSpellTypeValue;
                    }
                    bVar1 = pDVar3.mOnce != null;
                    pEVar8 = null;
                    if (bVar1)
                    {
                        pUVar4 = UPResourceManager.Instance;
                        pSVar7 = pDVar3.mOnce.name;
                        pOVar5_go = pDVar3.mOnce.gameObject;
                        pAVar6 = pUVar4.LoadResourceLimit<GameObject>(pSVar7, pOVar5_go, 5, null);
                        pEVar8 = pAVar6.GetComponent<EffectData>();
                    }
                    pOVar5 = pDVar3.mKeep;
                    bVar1 = pOVar5 != null;
                    pEVar9 = null;
                    if (bVar1)
                    {
                        pUVar4 = UPResourceManager.Instance;
                        pSVar7 = pDVar3.mKeep.name;
                        pOVar5_go = pDVar3.mKeep.gameObject;
                        pAVar6 = pUVar4.LoadResourceLimit<GameObject>(pSVar7, pOVar5_go, 5, null);
                        pEVar9 = pAVar6.GetComponent<EffectData>();
                    }
                    var x_01 = pDVar3.mDestroy;
                    bVar1 = x_01 != null;
                    pEVar10 = null;
                    if (bVar1)
                    {
                        pUVar4 = UPResourceManager.Instance;
                        pSVar7 = pDVar3.mDestroy.name;
                        pOVar5_go = pDVar3.mDestroy.gameObject;
                        pAVar6 = pUVar4.LoadResourceLimit<GameObject>(pSVar7, pOVar5_go, 5, null);
                        pEVar10 = pAVar6.GetComponent<EffectData>();
                    }
                    pOVar5 = pDVar3.mDamage;
                    bVar1 = pOVar5 != null;
                    pEVar11 = null;
                    if (bVar1)
                    {
                        pUVar4 = UPResourceManager.Instance;
                        pSVar7 = pDVar3.mDamage.name;
                        pOVar5_go = pDVar3.mDamage.gameObject;
                        pAVar6 = pUVar4.LoadResourceLimit<GameObject>(pSVar7, pOVar5_go, 5, null);
                        pEVar11 = pAVar6.GetComponent<EffectData>();
                    }
                    this_00 = this.JJIBKEJDINO;
                    local_88.mSpellType = (GameDefine.ESPELL_TYPE)iVar12;
                    local_88.mSpellResource.mOnce = pEVar8;
                    local_88.mSpellResource.mKeep = pEVar9;
                    local_88.mSpellResource.mDestroy = pEVar10;
                    local_88.mSpellResource.mDamage = pEVar11;
                    this_00.Add(local_88);
                    index = (index) + (1);
                }
            }
        }
        return;
    }

    public override void SetResourceID_CommonResource(EPARTY_TYPE ALPCFOBOJJK, ref JoinBattleCharacterStr GBOKKMKAPFM)
    {
        int iVar3;
        bool bVar4;
        int iVar5;
        int uVar6;
        int CKNCLBKBLOG;
        GameObject this_00;
        Animator this_01;
        RuntimeAnimatorController pOVar7;
        GameObject pOVar7_go;
        string pSVar8;
        StringBuilder this_02;
        StringBuilder this_03;
        object pOVar9;
        UPResourceManager pUVar10;
        RuntimeAnimatorController pAVar11;
        TableManager pTVar12;
        EffectData pEVar13;
        EffectData[] pEVar14;
        Stage pSVar17;
        EffectData[,] pEVar18;
        int uVar19;
        EPAWN_ANIMATION_TYPE CKPLHNKMJAN;
        string pSVar20;
        string ppSVar21;
        int iVar22;
        CommonRscEnumData.Data pCVar23;
        EPAWN_ANIMATION_TYPE cVar24;
        Pawn pPVar25;
        int uVar27;
        ulong uVar28;
        CharacterAttackRangeTableStr GStack_280;
        CharRscTableStr auStack_250;
        CommonRscStr GStack_198;
        CommonRscStr GStack_178;
        CommonRscStr GStack_158;
        CommonRscStr GStack_138;
        CharacterTableStr GStack_118;

        GStack_118 = new();
        auStack_250 = new();
        Inlined.FUN_01b271f0(ref auStack_250, GBOKKMKAPFM);
        pSVar20 = auStack_250.mSkillAnimatorControllerNameStr;
        bVar4 = this.DFCHAKNAAID.IsBattleToolSceneCharacter();
        pSVar8 = auStack_250.mAnimatorControllerNameStr;
        if (bVar4)
        {
            this_00 = this.DFCHAKNAAID.gameObject;
            this_01 = this_00.GetComponentInChildren<Animator>();
            pOVar7 = this_01.runtimeAnimatorController;
            pSVar8 = pOVar7.name;
            this_02 = new(pSVar8);
            this_02.Replace("_lobby", string.Empty);
            this_02.Replace("(Clone)", string.Empty);
            this_03 = new();
            pOVar9 = this_02.ToString();
            this_03.AppendFormat("Char/Animation/Controller/{0}", pOVar9);
            pSVar8 = this_03.ToString();
        }
        pUVar10 = UPResourceManager.Instance;
        pAVar11 = pUVar10.LoadResourceLimit<RuntimeAnimatorController>(pSVar8, null, 5, null);
        this.MIJHJOGNFMD.mController = pAVar11;
        iVar5 = pSVar20.Length;
        pAVar11 = null;
        if ((1) < (iVar5))
        {
            pUVar10 = UPResourceManager.Instance;
            pAVar11 = pUVar10.LoadResourceLimit<RuntimeAnimatorController>(pSVar20, null, 5, null);
        }
        this.MIJHJOGNFMD.mSkillController = pAVar11;
        pUVar10 = UPResourceManager.Instance;
        pTVar12 = TableManager.Instance;
        pCVar23 = CommonRscEnumData.mResourceName_Appear;
        var auStack_250_rsc = pTVar12.GetCommonRscInfo(pCVar23.mId);
        pEVar13 = pUVar10.LoadComponentLimit<EffectData>(auStack_250_rsc.mRsc1, 5, "mResourceName_Appear");
        this.MIJHJOGNFMD.mAppear = pEVar13;
        pUVar10 = UPResourceManager.Instance;
        pTVar12 = TableManager.Instance;
        pCVar23 = CommonRscEnumData.mResourceName_TargetMark_Friend;
        var GStack_280_rsc = pTVar12.GetCommonRscInfo(pCVar23.mId);
        pEVar13 = pUVar10.LoadComponentLimit<EffectData>(GStack_280_rsc.mRsc1, 0x10, "mResourceName_TargetMark_Friend");
        this.MIJHJOGNFMD.mBeTargetedBuff_GroundEffect = pEVar13;
        pUVar10 = UPResourceManager.Instance;
        pTVar12 = TableManager.Instance;
        pCVar23 = CommonRscEnumData.mResourceName_TargetMark_All_Friend;
        GStack_138 = pTVar12.GetCommonRscInfo(pCVar23.mId);
        pEVar13 = pUVar10.LoadComponentLimit<EffectData>(GStack_138.mRsc1, 0x10, "mResourceName_TargetMark_All_Friend");
        this.MIJHJOGNFMD.mBeTargetedBuff_GroundEffect_All = pEVar13;
        pUVar10 = UPResourceManager.Instance;
        pTVar12 = TableManager.Instance;
        pCVar23 = CommonRscEnumData.mResourceName_TargetMark_Enemy;
        GStack_158 = pTVar12.GetCommonRscInfo(pCVar23.mId);
        pEVar13 = pUVar10.LoadComponentLimit<EffectData>(GStack_158.mRsc1, 0x10, "mResourceName_TargetMark_Enemy");
        this.MIJHJOGNFMD.mBeTargetedDebuff_GroundEffect = pEVar13;
        pUVar10 = UPResourceManager.Instance;
        pTVar12 = TableManager.Instance;
        pCVar23 = CommonRscEnumData.mResourceName_TargetMark_All_Enemy;
        GStack_178 = pTVar12.GetCommonRscInfo(pCVar23.mId);
        pEVar13 = pUVar10.LoadComponentLimit<EffectData>(GStack_178.mRsc1, 0x10, "mResourceName_TargetMark_All_Enemy");
        this.MIJHJOGNFMD.mBeTargetedDebuff_GroundEffect_All = pEVar13;
        pUVar10 = UPResourceManager.Instance;
        pTVar12 = TableManager.Instance;
        pCVar23 = CommonRscEnumData.mResourceName_KnockBack;
        GStack_198 = pTVar12.GetCommonRscInfo(pCVar23.mId);
        pEVar13 = pUVar10.LoadComponentLimit<EffectData>(GStack_198.mRsc1, 7, "mResourceName_KnockBack");
        this.MIJHJOGNFMD.mKnockBack = pEVar13;
        pEVar14 = new EffectData[3];
        this.MIJHJOGNFMD.mDamages = pEVar14;
        uVar28 = 0;
        while (true)
        {
            pUVar10 = UPResourceManager.Instance;
            pTVar12 = TableManager.Instance;
            pCVar23 = CommonRscEnumData.mResourceName_Common_Damage;
            auStack_250_rsc = pTVar12.GetCommonRscInfo(pCVar23.mId);
            pEVar13 = pUVar10.LoadComponentLimit<EffectData>(auStack_250_rsc.mRsc1, 7, "mResourceName_Common_Damage");
            pEVar14[uVar28] = pEVar13;
            if ((uVar28) == (2))
            {
                break;
            }
            pEVar14 = this.MIJHJOGNFMD.mDamages;
            uVar28 = (uVar28) + (1);
        }
        pSVar17 = Stage.Instance;
        iVar5 = pSVar17.TotalRoundCount;
        this.MIJHJOGNFMD.mFootStepCount_First = iVar5;
        this.MIJHJOGNFMD.mFootStepCount_Second = 5;
        pEVar18 = new EffectData[iVar5, 5];
        uVar6 = 0;
        this.MIJHJOGNFMD.mFootSteps = pEVar18;
        while (true)
        {
            pSVar17 = Stage.Instance;
            iVar5 = pSVar17.TotalRoundCount;
            if ((iVar5) <= (uVar6))
            {
                break;
            }
            pTVar12 = TableManager.Instance;
            var auStack_250_map = pTVar12.GetMapTableByRound(uVar6);
            pSVar20 = auStack_250_map.mFootStepEffectNameStr;
            uVar28 = 0;
            do
            {
                pEVar18 = this.MIJHJOGNFMD.mFootSteps;
                pUVar10 = UPResourceManager.Instance;
                pEVar13 = pUVar10.LoadComponentLimit<EffectData>(pSVar20, 5, null);
                pEVar18[uVar6, uVar28] = pEVar13;
                uVar28 = (uVar28) + (1);
            } while ((uVar28) != (5));
            uVar6 = (uVar6) + (1);
        }
        pTVar12 = TableManager.Instance;
        var auStack_250_character = pTVar12.GetCharacterTable(GBOKKMKAPFM.mCharacterTableID);
        GStack_118 = auStack_250_character;
        if (ALPCFOBOJJK == (EPARTY_TYPE.ENEMY))
        {
            if ((GStack_118.mCharacterTypeEnum) == ECHARACTER_TYPE.BOSS)
            {
                pUVar10 = UPResourceManager.Instance;
                pTVar12 = TableManager.Instance;
                pCVar23 = CommonRscEnumData.mResourceName_TurnEnable_Boss;
                auStack_250_rsc = pTVar12.GetCommonRscInfo(pCVar23.mId);
                iVar5 = 1;
                pSVar20 = null;
                goto LAB_01dfef14;
            }
            pUVar10 = UPResourceManager.Instance;
            pTVar12 = TableManager.Instance;
            pCVar23 = CommonRscEnumData.mResourceName_TurnEnable_Enemy;
            auStack_250_rsc = pTVar12.GetCommonRscInfo(pCVar23.mId);
            ppSVar21 = "mResourceName_TurnEnable_Enemy";
        }
        else
        {
            if (ALPCFOBOJJK != (EPARTY_TYPE.USER))
            {
                pUVar10 = UPResourceManager.Instance;
                pTVar12 = TableManager.Instance;
                pCVar23 = CommonRscEnumData.mResourceName_TurnEnable_Enemy;
                auStack_250_rsc = pTVar12.GetCommonRscInfo(pCVar23.mId);
                ppSVar21 = "mResourceName_TurnEnable_Enemy";
            } else
            {
                pUVar10 = UPResourceManager.Instance;
                pTVar12 = TableManager.Instance;
                pCVar23 = CommonRscEnumData.mResourceName_TurnEnable_Player;
                auStack_250_rsc = pTVar12.GetCommonRscInfo(pCVar23.mId);
                ppSVar21 = "mResourceName_TurnEnable_Player";
            }
        }
        pSVar20 = ppSVar21;
        iVar5 = 5;
    LAB_01dfef14:
        pEVar13 = pUVar10.LoadComponentLimit<EffectData>(auStack_250_rsc.mRsc1, iVar5, pSVar20);
        this.MIJHJOGNFMD.mTurnEnable = pEVar13;
        uVar6 = Inlined.FUN_01a258dc(GStack_118);
        if ((0) < (uVar6))
        {
            iVar22 = 0;
            uVar27 = 0;
            do
            {
                uVar19 = uVar27;
                CKNCLBKBLOG = Inlined.FUN_01a259a0(GStack_118, uVar27, out uVar19);
                iVar3 = iVar22;
                // it's not 100% clear what is happening here, but i have reason to believe there's an extra output from FUN_01a259a0
                // which Ghidra is not capturing.
                if (((uVar19) & (0xff)) == (1))
                {
                    pTVar12 = TableManager.Instance;
                    var auStack_250_skill = pTVar12.GetSkillTableLevelData(CKNCLBKBLOG, 1);
                    if ((0) < (auStack_250_skill.mAdditionalCoolTime))
                    {
                        pTVar12 = TableManager.Instance;
                        auStack_250_skill = pTVar12.GetSkillTableLevelData(CKNCLBKBLOG, 1);
                        iVar5 = (int)auStack_250_skill.mRangeTypeEnum;
                        pTVar12 = TableManager.Instance;
                        GStack_280 = pTVar12.GetAttackRangeTable(iVar5);
                        iVar3 = GStack_280.mMaxTileCount;
                        if ((GStack_280.mMaxTileCount) <= (iVar22))
                        {
                            iVar3 = iVar22;
                        }
                    }
                }
                iVar22 = iVar3;
                uVar27 = (uVar27) + (1);
            } while ((uVar6) != (uVar27));
            if ((0) < (iVar22))
            {
                pSVar17 = Stage.Instance;
                pSVar17.CreateWarningTileEffect();
            }
        }
        pPVar25 = this.PODKGCPKEGF;
        pOVar7_go = pPVar25.GetSummonGimmickChangePositionEffect();
        bVar4 = pOVar7_go != null;
        if (bVar4)
        {
            pPVar25 = this.PODKGCPKEGF;
            pOVar7_go = pPVar25.GetSummonGimmickChangePositionEffect();
            pUVar10 = UPResourceManager.Instance;
            pSVar20 = pOVar7_go.name;
            pEVar13 = pUVar10.LoadComponentLimit<EffectData>(pSVar20, pOVar7_go, 1, null);
            this.MIJHJOGNFMD.mSummonGimmickChangePositionEffect = pEVar13;
        }
        cVar24 = EPAWN_ANIMATION_TYPE.APPEAR;
        CKPLHNKMJAN = EPAWN_ANIMATION_TYPE.APPEAR;
        do
        {
            if (CKPLHNKMJAN != EPAWN_ANIMATION_TYPE.IDLE_LOBBY)
            {
                this.LoadAnimationEffectData(CKPLHNKMJAN);
            }
            cVar24 = cVar24 + 1;
            CKPLHNKMJAN = cVar24;
        } while ((CKPLHNKMJAN) < EPAWN_ANIMATION_TYPE.MAX);
        bVar4 = string.IsNullOrEmpty(auStack_250.mScreenEffectAppear);
        if (!(bVar4))
        {
            pUVar10 = UPResourceManager.Instance;
            var pAVar11_scr = pUVar10.LoadResourceLimit<ScreenFlashEffectScriptableObjectData>(auStack_250.mScreenEffectAppear, null, 1, null);
            bVar4 = pAVar11 != null;
            if (bVar4)
            {
                bVar4 = pAVar11_scr.mSkillDamageScreenFlash.IsActive();
                if (bVar4)
                {
                    this.MLCCDGHJDGC.mInTime = pAVar11_scr.mSkillDamageScreenFlash.mInTime;
                    this.MLCCDGHJDGC.mKeepTime = pAVar11_scr.mSkillDamageScreenFlash.mKeepTime;
                    this.MLCCDGHJDGC.mOutTime = pAVar11_scr.mSkillDamageScreenFlash.mOutTime;
                    this.MLCCDGHJDGC.mColor = pAVar11_scr.mSkillDamageScreenFlash.mColor;
                    this.MLCCDGHJDGC.mSpriteName = pAVar11_scr.mSkillDamageScreenFlash.mSpriteName;
                }
            }
        }
        return;
    }

    public void SetResourceID_SkillResource(BattlePawnResource.ESkillResourceLoadType OAHNMHADEGA, ref JoinBattleCharacterStr GBOKKMKAPFM)
    {
        float fVar1;
        float fVar2;
        float fVar3;
        List<string> this_00;
        bool bVar7;
        int iVar9;
        int uVar15;
        int iVar16;
        ESKILL_RANGE_TYPE iVar16_e;
        ESKILL_NATURAL_TYPE uVar17;
        bool bVar8;
        int uVar10;
        int iVar11;
        int JAGEBEIHFIP;
        TableManager pTVar18;
        string pSVar19;
        SkillAttackEffectData pDVar21;
        SkillAttackEffectData pDVar22;
        SkillAttackEffectData pDVar26;
        SkillAttackEffectData pDVar27;
        SkillAttackEffectData pDVar28;
        SkillAttackEffectData pDVar29;
        EffectData pEVar20;
        SkillAttackEffectData pDVar30;
        SkillAttackEffectData pDVar31;
        EffectData pUVar40;
        SkillAttackEffectData pDVar32;
        int JNKMCIBLHJE;
        SkillAttackEffectData pDVar33;
        SkillAttackEffectData pDVar34;
        GameObject pAVar22_go;
        SkillAttackEffectData pDVar35;
        SkillAttackEffectData pDVar24;
        Transform pTVar23;
        SkillAttackEffectData pDVar25;
        SkillAttackEffectData pDVar24_00;
        SkillAttackEffectData pDVar24_01;
        SkillAttackEffectData pDVar24_02;
        int uVar12;
        DamageEffectInfoStr[] lVar23;
        BattlePawnBattleToolScript pBVar24;
        string pDVar24_03_str;
        string pSVar25;
        SkillDamageEffectScriptableObjectData pAVar39;
        int iVar13;
        ESKILL_RANGE_TYPE iVar13_e;
        int iVar14;
        List<EffectResourceInfoStr> pLVar27;
        GameInfo pGVar28;
        EffectData pUVar29;
        EffectResourceInfoStr[] pGVar30;
        Projectile[,] lVar30;
        SkillAttackEffectData pDVar36;
        string pDVar36_s;
        Projectile pPVar37;
        UPResourceManager pUVar38;
        ScreenFlashEffectScriptableObjectData pAVar40_scr;
        SkillAttackEffectScriptableObjectData pAVar40_attackeff;
        Dictionary<int, PawnSkillResourceStr>.KeyCollection this_02;
        List<SkillHitInfoStr> this_03;
        SkillHitInfoStr GVar41;
        Stage this_04;
        AttackEffectInfoStr pGVar42;
        long lVar44;
        int uVar45;
        BattlePawn x;
        AttackEffectInfoStr[] lVar39;
        GameObject pOVar47;
        SkillDamageScreenFlash pGVar49;
        int uVar50;
        SkillDamageDirectionData pGVar51;
        int iVar54;
        int iVar55;
        SkillDamageEffectData pGVar56;
        int uVar58;
        List<EffectResourceInfoStr> ppLVar60;
        EffectResourceInfoStr[] ppGVar61;
        EquipmentCostumeStr local_310;
        BattlePawnSkillStr local_2e0;
        PawnSkillResourceStr local_2e0_skillrsc;
        EffectResourceInfoStr local_2e0_effrsc;
        SkillTableStr auStack_180;
        CharacterTableStr GStack_118;
        int pMVar57;
        SkillInfoInCharacterTableStr auVar63;
        List<string> this_01;
        string uVar26;
        string local_3a8;
        string in_x4;
        SkillTableLevelDataStr local_2e0_skilldata;
        GameObject pAVar40_go;
        SkillResourceTableStr local_2e0_rsc;

        x = this.DFCHAKNAAID;
        bVar7 = x == null;
        if (bVar7)
        {
            return;
        }
        if ((OAHNMHADEGA) == (BattlePawnResource.ESkillResourceLoadType.Coop))
        {
            local_2e0 = this.DFCHAKNAAID.GetCoopAttackSkill();
            if ((local_2e0.mTableID) < (1))
            {
                return;
            }
            bVar7 = false;
        }
        else if (OAHNMHADEGA == BattlePawnResource.ESkillResourceLoadType.Equipment)
        {
            iVar9 = this.DFCHAKNAAID.GetEquipmentSkillCount();
            if ((iVar9) < (1))
            {
                return;
            }
            bVar7 = true;
        } else
        {
            bVar7 = false;
        }
        pTVar18 = TableManager.Instance;
        var local_2e0_chara = pTVar18.GetCharacterTable(GBOKKMKAPFM.mCharacterTableID);
        GStack_118 = local_2e0_chara;
        if ((OAHNMHADEGA) == (BattlePawnResource.ESkillResourceLoadType.Base))
        {
            uVar10 = Inlined.FUN_01a25aac(GStack_118);
        }
        else
        {
            uVar10 = (OAHNMHADEGA) == (BattlePawnResource.ESkillResourceLoadType.Coop) ? 1 : 0;
            if (((OAHNMHADEGA) != (BattlePawnResource.ESkillResourceLoadType.Coop)) && (bVar7))
            {
                uVar10 = this.DFCHAKNAAID.GetEquipmentSkillCount();
            }
        }
        if ((0) < (uVar10))
        {
            int local_364 = 0;
            uVar45 = 10;
            if ((OAHNMHADEGA) != (BattlePawnResource.ESkillResourceLoadType.Coop))
            {
                uVar45 = 1;
            }
            do
            {
                if ((OAHNMHADEGA) == (BattlePawnResource.ESkillResourceLoadType.Base))
                {
                    auVar63 = Inlined.FUN_01a25b0c(GStack_118, local_364);
                    uVar17 = auVar63.mNaturalTypeEnum;
                    auVar63 = Inlined.FUN_01a25b0c(GStack_118, local_364);
                    pMVar57 = auVar63.mSkillTableID;
                }
                else if (OAHNMHADEGA == BattlePawnResource.ESkillResourceLoadType.Coop)
                {
                    pMVar57 = GStack_118.mCoopAttackSkill.mSkillTableID;
                    uVar17 = GStack_118.mCoopAttackSkill.mNaturalTypeEnum;
                }
                else if (bVar7)
                {
                    local_2e0 = this.DFCHAKNAAID.GetEquipmentSkill(local_364);
                    pMVar57 = local_2e0.mTableID;
                    uVar17 = ESKILL_NATURAL_TYPE.EQUIPMENTSET_SKILL;
                }
                else
                {
                    pMVar57 = 0;
                    uVar17 = ESKILL_NATURAL_TYPE.NONE;
                }
                pTVar18 = TableManager.Instance;
                iVar9 = pMVar57;
                var local_2e0_skill = pTVar18.GetSkillTable(iVar9);
                auStack_180 = local_2e0_skill;
                local_310 = GBOKKMKAPFM.mCostumeInfo;
                iVar11 = Inlined.FUN_01b2897c(auStack_180, local_310);
                if ((uVar17 != ESKILL_NATURAL_TYPE.LEADER_SKILL) && ((iVar11) != (0)))
                {
                    pTVar18 = TableManager.Instance;
                    local_2e0_rsc = pTVar18.GetSkillResourceTable(iVar11);
                    this_01 = local_2e0_rsc.mHitDamageDataNameStrList;
                    uVar26 = local_2e0_rsc.mScreenEffectDataNameStr;
                    pSVar25 = local_2e0_rsc.mAttackEffectDataNameStr;
                    this_00 = local_2e0_rsc.mProjectileDataNameStrList;
                    if ((OAHNMHADEGA) == (BattlePawnResource.ESkillResourceLoadType.Base))
                    {
                        if (uVar17 == ESKILL_NATURAL_TYPE.NORMAL_SKILL)
                        {
                            JAGEBEIHFIP = GBOKKMKAPFM.mNormalSkillLevelList[local_364];
                        }
                        else
                        {
                            JAGEBEIHFIP = 0;
                        }
                        pBVar24 = this.DFCHAKNAAID.GetBattleToolScript();
                        bVar8 = pBVar24 != null;
                        if (bVar8)
                        {
                            pBVar24 = this.DFCHAKNAAID.GetBattleToolScript();
                            pSVar19 = pBVar24.GetSkillAttackEffectDataName(local_364);
                            bVar8 = string.IsNullOrEmpty(pSVar19);
                            if (!(bVar8))
                            {
                                pBVar24 = this.DFCHAKNAAID.GetBattleToolScript();
                                pSVar25 = pBVar24.GetSkillAttackEffectDataName(local_364);
                            }
                        }
                    }
                    else
                    {
                        if ((OAHNMHADEGA) != (BattlePawnResource.ESkillResourceLoadType.Coop))
                        {
                            if (!(bVar7))
                            {
                                JAGEBEIHFIP = 0;
                                pBVar24 = this.DFCHAKNAAID.GetBattleToolScript();
                                bVar8 = pBVar24 != null;
                                if (bVar8)
                                {
                                    pBVar24 = this.DFCHAKNAAID.GetBattleToolScript();
                                    pSVar19 = pBVar24.GetSkillAttackEffectDataName(local_364);
                                    bVar8 = string.IsNullOrEmpty(pSVar19);
                                    if (!(bVar8))
                                    {
                                        pBVar24 = this.DFCHAKNAAID.GetBattleToolScript();
                                        pSVar25 = pBVar24.GetSkillAttackEffectDataName(local_364);
                                    }
                                }
                            }
                            else
                            {
                                local_2e0 = this.DFCHAKNAAID.GetEquipmentSkill(local_364);
                                JAGEBEIHFIP = local_2e0.mLevel;
                                pBVar24 = this.DFCHAKNAAID.GetBattleToolScript();
                                bVar8 = pBVar24 != null;
                                if (bVar8)
                                {
                                    pBVar24 = this.DFCHAKNAAID.GetBattleToolScript();
                                    pSVar19 = pBVar24.GetSkillAttackEffectDataName(local_364);
                                    bVar8 = string.IsNullOrEmpty(pSVar19);
                                    if (!(bVar8))
                                    {
                                        pBVar24 = this.DFCHAKNAAID.GetBattleToolScript();
                                        pSVar25 = pBVar24.GetSkillAttackEffectDataName(local_364);
                                    }
                                }
                            }
                        } else
                        {
                            JAGEBEIHFIP = GBOKKMKAPFM.mNormalSkillLevelList[0];
                            pSVar25 = string.Empty;
                        }
                    }
                    bVar8 = string.IsNullOrEmpty(pSVar25);
                    if (bVar8)
                    {
                        local_3a8 = null;
                        lVar39 = null;
                    }
                    else
                    {
                        pUVar38 = UPResourceManager.Instance;
                        pAVar40_attackeff = pUVar38.LoadResourceLimit<SkillAttackEffectScriptableObjectData>(pSVar25, null, 5, null);
                        bVar8 = pAVar40_attackeff == null;
                        if (bVar8)
                        {
                            local_364 = (local_364) + (1);
                            continue;
                        }
                        uVar12 = pAVar40_attackeff.mAttackEffectDataList.Count;
                        local_3a8 = pAVar40_attackeff.name;
                        lVar39 = new AttackEffectInfoStr[uVar12];
                        if ((0) < (uVar12))
                        {
                            uVar58 = 0;
                            do
                            {
                                iVar16 = uVar58;
                                pDVar21 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                pOVar47 = pDVar21.mPrefabObject;
                                bVar8 = pOVar47 == null;
                                if (bVar8)
                                {
                                    lVar39[uVar58].effectDatas = null;
                                    uVar58 = (uVar58) + (1);
                                    continue;
                                }
                                pGVar42 = lVar39[uVar58];
                                lVar39[uVar58].mAnimationEventName = null;
                                pGVar42.effectDatas = null;
                                lVar39[uVar58].mOffsetPosition = Vector3.zero;
                                lVar39[uVar58].mBasePositionTypeEnum = 0;
                                lVar39[uVar58].mBaseTransform = null;
                                pDVar22 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                
                                switch (pDVar22.mBasePositionTypeEnum)
                                {
                                    case ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE.ATTACKER:
                                        pGVar30 = new EffectResourceInfoStr[1];
                                        pGVar42.effectDatas = pGVar30;
                                        pUVar38 = UPResourceManager.Instance;
                                        pDVar26 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                        pSVar25 = pDVar26.mPrefabObject.name;
                                        pDVar27 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                        pOVar47 = pDVar27.mPrefabObject;
                                        in_x4 = UtilityClass.StrFormat("ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE.ATTACKER_{0}", iVar16);
                                        pAVar22_go = pUVar38.LoadResourceLimit<GameObject>(pSVar25, pOVar47, uVar45, in_x4);
                                        pEVar20 = pAVar22_go.GetComponent<EffectData>();
                                        pDVar30 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                        fVar2 = pDVar30.mOffsetPosition.x;
                                        fVar1 = pDVar30.mOffsetPosition.y;
                                        fVar3 = pDVar30.mOffsetPosition.z;
                                        pGVar30 = pGVar42.effectDatas;
                                        pGVar30[0].mEffectRes = pEVar20;
                                        pGVar30[0].mOffset.x = fVar2;
                                        pGVar30[0].mOffset.y = fVar1;
                                        pGVar30[0].mOffset.z = fVar3;
                                        pGVar30[0].mIsFollowOffsetByRotation = false;
                                        break;
                                    case ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE.SELECT_TARGET:
                                        pGVar30 = new EffectResourceInfoStr[1];
                                        pGVar42.effectDatas = pGVar30;
                                        pUVar38 = UPResourceManager.Instance;
                                        pDVar28 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                        pSVar25 = pDVar28.mPrefabObject.name;
                                        pDVar29 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                        pOVar47 = pDVar29.mPrefabObject;
                                        in_x4 = UtilityClass.StrFormat("ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE.SELECT_TARGET_{0}", iVar16);
                                        pAVar22_go = pUVar38.LoadResourceLimit<GameObject>(pSVar25, pOVar47, 1, in_x4);
                                        pEVar20 = pAVar22_go.GetComponent<EffectData>();
                                        pDVar30 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                        fVar2 = pDVar30.mOffsetPosition.x;
                                        fVar1 = pDVar30.mOffsetPosition.y;
                                        fVar3 = pDVar30.mOffsetPosition.z;
                                        pGVar30 = pGVar42.effectDatas;
                                        pGVar30[0].mEffectRes = pEVar20;
                                        pGVar30[0].mOffset.x = fVar2;
                                        pGVar30[0].mOffset.y = fVar1;
                                        pGVar30[0].mOffset.z = fVar3;
                                        pGVar30[0].mIsFollowOffsetByRotation = false;
                                        break;
                                    case ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE.ALL_TARGET:
                                        uVar15 = this.GetAllPartyMaxCharacterCount();
                                        pGVar30 = new EffectResourceInfoStr[uVar15];
                                        pGVar42.effectDatas = pGVar30;
                                        if ((0) < (uVar15))
                                        {
                                            lVar44 = 0;
                                            do
                                            {
                                                pUVar38 = UPResourceManager.Instance;
                                                pDVar31 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                                pSVar25 = pDVar31.mPrefabObject.name;
                                                pDVar36 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                                var pSVar19_go = pDVar36.mPrefabObject;
                                                in_x4 = UtilityClass.StrFormat("ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE.ALL_TARGET_{0}", iVar16);
                                                pAVar22_go = pUVar38.LoadResourceLimit<GameObject>(pSVar25, pSVar19_go, uVar15, in_x4);
                                                pUVar40 = pAVar22_go.GetComponent<EffectData>();
                                                pDVar32 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                                pGVar30 = pGVar42.effectDatas;
                                                pGVar30[lVar44].mEffectRes = pUVar40;
                                                pGVar30[lVar44].mOffset = pDVar32.mOffsetPosition;
                                                pGVar30[lVar44].mIsFollowOffsetByRotation = false;
                                                lVar44 = (lVar44) + 1;
                                            } while (uVar15 != lVar44);
                                        }
                                        break;
                                    case ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE.ALL_ATTACK_RANGE:
                                        pTVar18 = TableManager.Instance;
                                        local_2e0_skilldata = pTVar18.GetSkillTableLevelData(iVar9, JAGEBEIHFIP);
                                        iVar13_e = local_2e0_skilldata.mRangeTypeEnum;
                                        iVar14 = this.DFCHAKNAAID.GetAttackRangeTableID();
                                        pGVar28 = GameInfo.Instance;
                                        JNKMCIBLHJE = pGVar28.MaxTileCountOfAllRound();
                                        uVar15 = BattleUtility.CalculateAttackRangeTotalCount(iVar14, iVar13_e, JNKMCIBLHJE);
                                        pGVar30 = new EffectResourceInfoStr[uVar15];
                                        pGVar42.effectDatas = pGVar30;
                                        if ((0) < (uVar15))
                                        {
                                            lVar44 = 0;
                                            do
                                            {
                                                pUVar38 = UPResourceManager.Instance;
                                                pDVar33 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                                pSVar25 = pDVar33.mPrefabObject.name;
                                                pDVar34 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                                pOVar47 = pDVar34.mPrefabObject;
                                                in_x4 = UtilityClass.StrFormat("ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE.ALL_ATTACK_RANGE_{0}", iVar16);
                                                pAVar22_go = pUVar38.LoadResourceLimit<GameObject>(pSVar25, pOVar47, uVar15, in_x4);
                                                pUVar29 = pAVar22_go.GetComponent<EffectData>();
                                                pDVar35 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                                pGVar30 = pGVar42.effectDatas;
                                                pGVar30[lVar44].mEffectRes = pUVar29;
                                                pGVar30[lVar44].mOffset = pDVar35.mOffsetPosition;
                                                pGVar30[lVar44].mIsFollowOffsetByRotation = false;
                                                lVar44 = (lVar44) + (1);
                                            } while (lVar44 != uVar15);
                                        }
                                        break;
                                }
                                pDVar24 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                bVar8 = string.IsNullOrEmpty(pDVar24.mBaseTransformPath);
                                if (!(bVar8))
                                {
                                    pTVar23 = this.PODKGCPKEGF.GetTransform();
                                    pDVar25 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                    pTVar23 = pTVar23.Find(pDVar25.mBaseTransformPath);
                                    lVar39[uVar58].mBaseTransform = pTVar23;
                                }
                                pDVar24_00 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                lVar39[uVar58].mOffsetPosition = pDVar24_00.mOffsetPosition;
                                pDVar24_01 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                lVar39[uVar58].mAnimationEventName = pDVar24_01.mEventName;
                                pDVar24_02 = pAVar40_attackeff.mAttackEffectDataList[iVar16];
                                lVar39[uVar58].mBasePositionTypeEnum = pDVar24_02.mBasePositionTypeEnum;
                                lVar39[uVar58].effectDatas = pGVar42.effectDatas;
                                uVar58 = (uVar58) + (1);
                            } while ((uVar58) != (uVar12));
                        }
                    }
                    uVar12 = this_01.Count;
                    lVar23 = new DamageEffectInfoStr[uVar12];
                    if ((0) < (uVar12))
                    {
                        int local_338 = 0;
                        do
                        {
                            iVar16 = local_338;
                            pDVar24_03_str = this_01[iVar16];
                            pBVar24 = this.DFCHAKNAAID.GetBattleToolScript();
                            bVar8 = pBVar24 != null;
                            if (bVar8)
                            {
                                pBVar24 = this.DFCHAKNAAID.GetBattleToolScript();
                                pSVar25 = pBVar24.GetSkillDamageEffectDataName(local_364, iVar16);
                                bVar8 = string.IsNullOrEmpty(pSVar25);
                                if (!(bVar8))
                                {
                                    pBVar24 = this.DFCHAKNAAID.GetBattleToolScript();
                                    pDVar24_03_str = pBVar24.GetSkillDamageEffectDataName(local_364, iVar16);
                                }
                            }
                            bVar8 = string.IsNullOrEmpty(pDVar24_03_str);
                            if (bVar8)
                            {
                                uVar15 = lVar23.Length;
                                lVar23[local_338].mEffectDatas = null;
                                lVar23[local_338].mDamageDirection = new();
                                lVar23[local_338].mDamageDirection.mIsActive = false;
                                lVar23[local_338].mDamageDirection.mIsApplyMe = false;
                                lVar23[local_338].mDamageDirection.mMoveCurve = null;
                                lVar23[local_338].mDamageDirection.mLandingCameraAnimEventName = null;
                                lVar23[local_338].mDamageDirection.mDurationOfFlight = 0.0f;
                                lVar23[local_338].mDamageDirection.mVelocity_Down = 0.0f;
                                lVar23[local_338].mDamageDirection.mVelocity_Up = 0.0f;
                                lVar23[local_338].mDamageDirection.mMaxHeight = 0.0f;
                                lVar23[local_338].mDamageScreenFlashStr = new();
                                lVar23[local_338].mDamageScreenFlashStr.mSpriteName = null;
                                lVar23[local_338].mDamageScreenFlashStr.mColor = new(0, 0, 0, 0);
                                lVar23[local_338].mDamageScreenFlashStr.mOutTime = 0.0f;
                                lVar23[local_338].mDamageScreenFlashStr.mInTime = 0.0f;
                                lVar23[local_338].mDamageScreenFlashStr.mKeepTime = 0.0f;
                            }
                            else
                            {
                                pUVar38 = UPResourceManager.Instance;
                                pAVar39 = pUVar38.LoadResourceLimit<SkillDamageEffectScriptableObjectData>(pDVar24_03_str, null, 5, null);
                                lVar23[local_338].mDamageDirection.mDurationOfFlight = 0.0f;
                                lVar23[local_338].mDamageDirection.mVelocity_Down = 0.0f;
                                lVar23[local_338].mDamageDirection.mVelocity_Up = 0.0f;
                                lVar23[local_338].mDamageDirection.mMaxHeight = 0.0f;
                                lVar23[local_338].mDamageDirection.mLandingEffectList = null;
                                lVar23[local_338].mDamageDirection.mIsActive = false;
                                lVar23[local_338].mDamageDirection.mIsApplyMe = false;
                                lVar23[local_338].mDamageDirection.mMoveCurve = null;
                                lVar23[local_338].mDamageDirection.mLandingCameraAnimEventName = null;
                                lVar23[local_338].mDamageDirection.mVelocity_Up = pAVar39.mDamageDirectionData.mVelocity_Up;
                                lVar23[local_338].mDamageDirection.mMaxHeight = pAVar39.mDamageDirectionData.mMaxHeight;
                                lVar23[local_338].mDamageDirection.mDurationOfFlight = pAVar39.mDamageDirectionData.mDurationOfFlight;
                                lVar23[local_338].mDamageDirection.mVelocity_Down = pAVar39.mDamageDirectionData.mVelocity_Down;
                                lVar23[local_338].mDamageDirection.mIsActive = pAVar39.mDamageDirectionData.mIsActive;
                                lVar23[local_338].mDamageDirection.mIsApplyMe = pAVar39.mDamageDirectionData.mIsApplyMe;
                                lVar23[local_338].mDamageDirection.mLandingCameraAnimEventName = pAVar39.mDamageDirectionData.mLandingCameraAnimEventName;
                                lVar23[local_338].mDamageDirection.mMoveCurve = pAVar39.mDamageDirectionData.mMoveCurve;
                                pOVar47 = pAVar39.mDamageDirectionData.mLandingEffectPrefab;
                                bVar8 = pOVar47 != null;
                                if (bVar8)
                                {
                                    pTVar18 = TableManager.Instance;
                                    local_2e0_skilldata = pTVar18.GetSkillTableLevelData(iVar9, JAGEBEIHFIP);
                                    iVar16_e = local_2e0_skilldata.mRangeTypeEnum;
                                    iVar13 = local_2e0_skilldata.mTargetCount;
                                    pLVar27 = new();
                                    lVar23[local_338].mDamageDirection.mLandingEffectList = pLVar27;
                                    ppLVar60 = lVar23[local_338].mDamageDirection.mLandingEffectList;
                                    int pMVar43;
                                    if ((iVar13) == (1))
                                    {
                                        pMVar43 = 1;
                                    }
                                    else
                                    {
                                        iVar13 = this.DFCHAKNAAID.GetAttackRangeTableID();
                                        pGVar28 = GameInfo.Instance;
                                        iVar14 = pGVar28.MaxTileCountOfAllRound();
                                        uVar15 = BattleUtility.CalculateAttackRangeTotalCount(iVar13, iVar16_e, iVar14);
                                        pMVar43 = uVar15;
                                        if ((uVar15) < (1))
                                        {
                                            goto LAB_01dfc630;
                                        }
                                    }
                                    do
                                    {
                                        pUVar38 = UPResourceManager.Instance;
                                        pOVar47 = pAVar39.mDamageDirectionData.mLandingEffectPrefab;
                                        pSVar25 = pOVar47.name;
                                        pAVar40_go = pUVar38.LoadResourceLimit<GameObject>(pSVar25, pAVar39.mDamageDirectionData.mLandingEffectPrefab, pMVar43, null);
                                        pUVar29 = pAVar40_go.GetComponent<EffectData>();
                                        pGVar51 = pAVar39.mDamageDirectionData;
                                        pLVar27 = ppLVar60;
                                        local_2e0_effrsc = new();
                                        local_2e0_effrsc.mOffset = pGVar51.mLandingEffectOffset;
                                        local_2e0_effrsc.mEffectRes = pUVar29;
                                        local_2e0_effrsc.mIsFollowOffsetByRotation = false;
                                        pLVar27.Add(local_2e0_effrsc);
                                        uVar15 = pMVar43 - (1);
                                        pMVar43 = uVar15;
                                    } while ((uVar15) != (0));
                                }
                            LAB_01dfc630:
                                bVar8 = pAVar39.mSkillDamageScreenFlash.IsActive();
                                if (bVar8)
                                {
                                    lVar23[local_338].mDamageScreenFlashStr = new();
                                    lVar23[local_338].mDamageScreenFlashStr.mInTime = pAVar39.mSkillDamageScreenFlash.mInTime;
                                    lVar23[local_338].mDamageScreenFlashStr.mKeepTime = pAVar39.mSkillDamageScreenFlash.mKeepTime;
                                    lVar23[local_338].mDamageScreenFlashStr.mOutTime = pAVar39.mSkillDamageScreenFlash.mOutTime;
                                    pGVar49 = pAVar39.mSkillDamageScreenFlash;
                                    lVar23[local_338].mDamageScreenFlashStr.mColor = pGVar49.mColor;
                                    lVar23[local_338].mDamageScreenFlashStr.mSpriteName = pAVar39.mSkillDamageScreenFlash.mSpriteName;
                                }
                                bVar8 = string.IsNullOrEmpty(pAVar39.mHitCameraAnimEventName);
                                if (!(bVar8))
                                {
                                    iVar16 = pAVar39.mHitCameraAnimEventName.Length;
                                    if ((1) < (iVar16))
                                    {
                                        lVar23[local_338].mHitCameraAnimEventName = pAVar39.mHitCameraAnimEventName;
                                    }
                                }
                                pOVar47 = pAVar39.mDamageEffectData.mPrefabObject;
                                bVar8 = pOVar47 == null;
                                if (bVar8)
                                {
                                    lVar23[local_338].mEffectDatas = null;
                                }
                                else
                                {
                                    pTVar18 = TableManager.Instance;
                                    int pMVar43 = pMVar57;
                                    local_2e0_skilldata = pTVar18.GetSkillTableLevelData(iVar9, JAGEBEIHFIP);
                                    if ((local_2e0_skilldata.mTargetCount) == (1))
                                    {
                                        pMVar43 = 2;
                                    }
                                    else
                                    {
                                        iVar16 = this.GetEnemyPartyMaxCharacterCount();
                                        pMVar43 = (iVar16) + (1);
                                    }
                                    pGVar30 = new EffectResourceInfoStr[pMVar43];
                                    lVar23[local_338].mEffectDatas = pGVar30;
                                    ppGVar61 = lVar23[local_338].mEffectDatas;
                                    if ((0) < (pMVar43))
                                    {
                                        lVar44 = 0;
                                        do
                                        {
                                            pUVar38 = UPResourceManager.Instance;
                                            pOVar47 = pAVar39.mDamageEffectData.mPrefabObject;
                                            pSVar25 = pOVar47.name;
                                            pAVar40_go = pUVar38.LoadResourceLimit<GameObject>(pSVar25, pAVar39.mDamageEffectData.mPrefabObject, pMVar43, null);
                                            pUVar29 = pAVar40_go.GetComponent<EffectData>();
                                            pGVar56 = pAVar39.mDamageEffectData;
                                            pGVar30 = ppGVar61;
                                            pGVar30[lVar44].mEffectRes = pUVar29;
                                            pGVar30[lVar44].mOffset = pGVar56.mOffsetPosition;
                                            pGVar30[lVar44].mIsFollowOffsetByRotation = false;
                                            lVar44 = (lVar44) + 1;
                                        } while ((pMVar43) != (lVar44));
                                    }
                                }
                            }
                            local_338 = (local_338) + (1);
                        } while ((local_338) != (uVar12));
                    }
                    if (uVar17 == ESKILL_NATURAL_TYPE.NORMAL_SKILL)
                    {
                        pTVar18 = TableManager.Instance;
                        local_2e0_skilldata = pTVar18.GetSkillTableLevelData(iVar9, JAGEBEIHFIP);
                        uVar58 = 0x10;
                        if ((local_2e0_skilldata.mTargetCount) == (1))
                        {
                            uVar58 = 1;
                        }
                        lVar30 = new Projectile[uVar12, uVar58];
                        if ((0) < (uVar12))
                        {
                            int uVar62 = 0;
                            do
                            {
                                iVar16 = uVar62;
                                pDVar36_s = this_00[iVar16];
                                pBVar24 = this.DFCHAKNAAID.GetBattleToolScript();
                                bVar8 = pBVar24 != null;
                                if (bVar8)
                                {
                                    pBVar24 = this.DFCHAKNAAID.GetBattleToolScript();
                                    pSVar25 = pBVar24.GetSkillDamageProjectileDataName(local_364, iVar16);
                                    bVar8 = string.IsNullOrEmpty(pSVar25);
                                    if (!(bVar8))
                                    {
                                        pBVar24 = this.DFCHAKNAAID.GetBattleToolScript();
                                        pDVar36_s = pBVar24.GetSkillDamageProjectileDataName(local_364, iVar16);
                                    }
                                }
                                bVar8 = string.IsNullOrEmpty(pDVar36_s);
                                uVar50 = 0;
                                if (bVar8)
                                {
                                    do
                                    {
                                        lVar30[uVar62, uVar50] = null;
                                        uVar50 = (uVar50) + (1);
                                    } while ((uVar50) < (uVar58));
                                }
                                else
                                {
                                    do
                                    {
                                        pUVar38 = UPResourceManager.Instance;
                                        pMVar57 = uVar50;
                                        pAVar40_go = pUVar38.LoadResourceLimit<GameObject>(pDVar36_s, null, uVar50, null);
                                        pPVar37 = pAVar40_go.GetComponent<Projectile>();
                                        lVar30[uVar62, uVar50] = pPVar37;
                                        pPVar37 = pAVar40_go.GetComponent<Projectile>();
                                        pPVar37.SetLoadResourceCountMax(uVar58);
                                        uVar50 = (uVar50) + (1);
                                    } while ((uVar50) < (uVar58));
                                }
                                uVar62 = (uVar62) + (1);
                            } while ((uVar62) != (uVar12));
                        }
                    }
                    else
                    {
                        lVar30 = null;
                        uVar12 = 0;
                        uVar58 = 0;
                    }
                    bVar8 = string.IsNullOrEmpty(uVar26);
                    if (!(bVar8))
                    {
                        pUVar38 = UPResourceManager.Instance;
                        in_x4 = null;
                        pAVar40_scr = pUVar38.LoadResourceLimit<ScreenFlashEffectScriptableObjectData>(uVar26, null, 1, null);
                        bVar8 = pAVar40_scr != null;
                        if (bVar8)
                        {
                            bVar8 = pAVar40_scr.mSkillDamageScreenFlash.IsActive();
                            if (bVar8)
                            {
                                this.DADODJNMGBE.mInTime = pAVar40_scr.mSkillDamageScreenFlash.mInTime;
                                this.DADODJNMGBE.mKeepTime = pAVar40_scr.mSkillDamageScreenFlash.mKeepTime;
                                this.DADODJNMGBE.mOutTime = pAVar40_scr.mSkillDamageScreenFlash.mOutTime;
                                this.DADODJNMGBE.mColor = pAVar40_scr.mSkillDamageScreenFlash.mColor;
                                this.DADODJNMGBE.mSpriteName = pAVar40_scr.mSkillDamageScreenFlash.mSpriteName;
                            }
                        }
                    }
                    uVar15 = local_364;
                    if (((int)OAHNMHADEGA - 1) < (2))
                    {
                        this_02 = this.ODMLOHAHPMI.Keys;
                        uVar15 = this_02.Count;
                    }
                    local_2e0_skillrsc = new();
                    local_2e0_skillrsc.mProjectileArrayCount_First = uVar12;
                    local_2e0_skillrsc.mProjectileArrayCount_Second = uVar58;
                    local_2e0_skillrsc.mProjectile = lVar30;
                    local_2e0_skillrsc.mProjectileIndex = 0;
                    local_2e0_skillrsc.mDamageEffectInfo = lVar23;
                    local_2e0_skillrsc.mAttackEffectInfo = lVar39;
                    local_2e0_skillrsc.mAttackEffectResName = local_3a8;
                    local_2e0_skillrsc.mSkillIndex = local_364;
                    local_2e0_skillrsc.mScreenEffectInfo = new();
                    this.ODMLOHAHPMI.Add(uVar15, local_2e0_skillrsc);
                    if ((0) < (JAGEBEIHFIP))
                    {
                        pTVar18 = TableManager.Instance;
                        local_2e0_skilldata = pTVar18.GetSkillTableLevelData(iVar9, JAGEBEIHFIP);
                        var auStack_228 = local_2e0_skilldata;
                        iVar16 = this.DFCHAKNAAID.GetGrade();
                        if (((iVar16) < (auStack_180.mCharNeedGrade)) || ((auStack_180.mCharNeedGrade) == (1)))
                        {
                            iVar54 = 0;
                            while (true)
                            {
                                iVar16 = auStack_228.mHitInfoList.Count;
                                if ((iVar16) <= (iVar54))
                                {
                                    break;
                                }
                                GVar41 = auStack_228.mHitInfoList[iVar54];
                                iVar55 = 0;
                                while (true)
                                {
                                    iVar16 = GVar41.mSpellTableIDList.Count;
                                    if ((iVar16) <= (iVar55))
                                    {
                                        break;
                                    }
                                    var iVar17 = GVar41.mSpellTableIDList[iVar55];
                                    this.SetResourceID_SpellResource(iVar9, JAGEBEIHFIP, iVar17);
                                    iVar55 = (iVar55) + (1);
                                }
                                iVar54 = (iVar54) + (1);
                            }
                        }
                        else
                        {
                            this_03 = Inlined.FUN_01b285f8(auStack_228);
                            iVar54 = 0;
                            while (true)
                            {
                                iVar16 = this_03.Count;
                                if ((iVar16) <= (iVar54))
                                {
                                    break;
                                }
                                GVar41 = this_03[iVar54];
                                iVar55 = 0;
                                while (true)
                                {
                                    iVar16 = GVar41.mSpellTableIDList.Count;
                                    if ((iVar16) <= (iVar55))
                                    {
                                        break;
                                    }
                                    var iVar17 = GVar41.mSpellTableIDList[iVar55];
                                    this.SetResourceID_SpellResource(iVar9, JAGEBEIHFIP, iVar17);
                                    iVar55 = (iVar55) + (1);
                                }
                                iVar54 = (iVar54) + (1);
                            }
                        }
                    }
                    pTVar18 = TableManager.Instance;
                    local_2e0_rsc = pTVar18.GetSkillResourceTable(iVar11);
                    SoundHelper.PreLoadingResource(local_2e0_rsc.mBossSkillSound);
                }
                local_364 = (local_364) + (1);
            } while ((local_364) != (uVar10));
        }
        if ((OAHNMHADEGA) == (BattlePawnResource.ESkillResourceLoadType.Base))
        {
            uVar10 = this.DFCHAKNAAID.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        }
        else
        {
            uVar10 = (OAHNMHADEGA) == (BattlePawnResource.ESkillResourceLoadType.Coop) ? 1 : 0;
            if (((OAHNMHADEGA) != (BattlePawnResource.ESkillResourceLoadType.Coop)) && (bVar7))
            {
                uVar10 = this.DFCHAKNAAID.GetEquipmentSkillCount();
            }
        }
        if ((0) < (uVar10))
        {
            iVar11 = 0;
            do
            {
                if ((OAHNMHADEGA) == (BattlePawnResource.ESkillResourceLoadType.Base))
                {
                    local_2e0 = this.DFCHAKNAAID.GetNormalSkill(iVar11, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                    if ((local_2e0.mTargetTypeEnum) == ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE)
                    {
                        this_04 = Stage.Instance;
                        if ((this_04) != (null))
                        {
                            this_04.CreateTileTargetMarkEffect();
                            return;
                        }
                    }
                }
                else
                {
                    if ((OAHNMHADEGA) == (BattlePawnResource.ESkillResourceLoadType.Coop))
                    {
                        local_2e0 = this.DFCHAKNAAID.GetCoopAttackSkill();
                        if ((local_2e0.mTargetTypeEnum) == ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE)
                        {
                            this_04 = Stage.Instance;
                            if ((this_04) != (null))
                            {
                                this_04.CreateTileTargetMarkEffect();
                                return;
                            }
                        }
                    }
                    else if (bVar7)
                    {
                        local_2e0 = this.DFCHAKNAAID.GetEquipmentSkill(iVar11);
                        if ((local_2e0.mTargetTypeEnum) == ESKILL_TARGET_TYPE.EMPTY_TILE_IN_ATTACK_RANGE)
                        {
                            this_04 = Stage.Instance;
                            if ((this_04) != (null))
                            {
                                this_04.CreateTileTargetMarkEffect();
                                return;
                            }
                        }
                    }
                }
                iVar11 = (iVar11) + (1);
            } while ((iVar11) < (uVar10));
        }
        return;
    }

    public int GetAllPartyMaxCharacterCount()
    {
        bool bVar1;
        SceneType UVar2;
        int iVar3;
        int iVar4;
        UPSceneManager pUVar5;
        BattlePawn x;

        pUVar5 = UPSceneManager.Instance;
        UVar2 = pUVar5.CurrentSceneType;
        if ((UVar2) != (UPSceneManager.SceneType.Battle))
        {
            pUVar5 = UPSceneManager.Instance;
            UVar2 = pUVar5.CurrentSceneType;
            if ((UVar2) != (UPSceneManager.SceneType.BattleLoading))
            {
                return 1;
            }
        }
        x = this.DFCHAKNAAID;
        bVar1 = x == null;
        if (bVar1)
        {
            return 1;
        }
        iVar3 = this.Inner_GetMyPartyMaxCharacterCount();
        iVar4 = this.Inner_GetEnemyPartyMaxCharacterCount();
        return (iVar4) + (iVar3);
    }

    public int GetEnemyPartyMaxCharacterCount()
    {
        bool bVar1;
        SceneType UVar2;
        EPARTY_TYPE GVar3;
        int iVar4;
        UPSceneManager pUVar5;
        BattlePawn x;

        pUVar5 = UPSceneManager.Instance;
        UVar2 = pUVar5.CurrentSceneType;
        if ((UVar2) != (UPSceneManager.SceneType.Battle))
        {
            pUVar5 = UPSceneManager.Instance;
            UVar2 = pUVar5.CurrentSceneType;
            if ((UVar2) != (UPSceneManager.SceneType.BattleLoading))
            {
                return 1;
            }
        }
        x = this.DFCHAKNAAID;
        bVar1 = x == null;
        if (bVar1)
        {
            return 1;
        }
        GVar3 = this.DFCHAKNAAID.GetPartyType();
        if (GVar3 != (GameDefine.EPARTY_TYPE.USER))
        {
            GVar3 = this.DFCHAKNAAID.GetPartyType();
            if (GVar3 != (GameDefine.EPARTY_TYPE.USER_FRIEND))
            {
                iVar4 = this.Inner_GetMyPartyMaxCharacterCount();
                return iVar4;
            }
        }
        iVar4 = this.Inner_GetEnemyPartyMaxCharacterCount();
        return iVar4;
    }

    public int Inner_GetEnemyPartyMaxCharacterCount()
    {
        bool bVar1;
        SceneType UVar2;
        int iVar3;
        int iVar4;
        UPSceneManager pUVar5;
        TableManager this_00;
        bool uVar6;
        GameInfo pGVar7;
        int iVar8;
        BattlePawn x;
        int NIAOLDPKEHA;
        StageStr GStack_260;
        StageStr GStack_168;
        PlacementTableStr local_70;

        pUVar5 = UPSceneManager.Instance;
        UVar2 = pUVar5.CurrentSceneType;
        if ((UVar2) != (UPSceneManager.SceneType.Battle))
        {
            pUVar5 = UPSceneManager.Instance;
            UVar2 = pUVar5.CurrentSceneType;
            if ((UVar2) != (UPSceneManager.SceneType.BattleLoading))
            {
                return 1;
            }
        }
        x = this.DFCHAKNAAID;
        bVar1 = x == null;
        if (bVar1)
        {
            return 1;
        }
        NIAOLDPKEHA = 0;
        iVar8 = 0;
        while (true)
        {
            pGVar7 = GameInfo.Instance;
            iVar4 = pGVar7.TotalRoundCount;
            if ((iVar4) <= (NIAOLDPKEHA))
            {
                return iVar8;
            }
            this_00 = TableManager.Instance;
            pGVar7 = GameInfo.Instance;
            if ((pGVar7) == (null))
            {
                break;
            }
            GStack_168 = pGVar7.CurrentStage;
            GStack_260 = GStack_168;
            local_70 = this_00.GetPlacementTable(GStack_260, NIAOLDPKEHA);
            uVar6 = Inlined.FUN_01b27a88(local_70);
            iVar3 = iVar8;
            if (uVar6)
            {
                iVar3 = local_70.mCharacterPlacementList.Count;
                if ((iVar3) <= (iVar8))
                {
                    iVar3 = iVar8;
                }
            }
            iVar8 = iVar3;
            NIAOLDPKEHA = (NIAOLDPKEHA) + (1);
        }
        return 0;
    }

    public int Inner_GetMyPartyMaxCharacterCount()
    {
        int iVar1;
        bool bVar2;
        SceneType UVar3;
        int iVar4;
        GameDefine.ESTAGE_TYPE GVar5;
        UPSceneManager pUVar6;
        UserInfo this_00;
        List<ArrangedChar> this_01;
        GameInfo this_02;
        BattlePawn x;

        pUVar6 = UPSceneManager.Instance;
        UVar3 = pUVar6.CurrentSceneType;
        if ((UVar3) != (UPSceneManager.SceneType.Battle))
        {
            pUVar6 = UPSceneManager.Instance;
            UVar3 = pUVar6.CurrentSceneType;
            if ((UVar3) != (UPSceneManager.SceneType.BattleLoading))
            {
                return 1;
            }
        }
        x = this.DFCHAKNAAID;
        bVar2 = x == null;
        if (bVar2)
        {
            return 1;
        }
        this_00 = UserInfo.Instance;
        this_01 = this_00.LoadArrangedChars(false);
        iVar4 = this_01.Count;
        iVar1 = 5;
        if ((iVar4) != (0))
        {
            iVar1 = iVar4;
        }
        this_02 = GameInfo.Instance;
        GVar5 = this_02.GetStageType();
        if (GVar5 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            return (iVar1) + (1);
        }
        return iVar1;
    }

    public void SetResourceID_SpellResource(int JLOFOOFNILA, int INFBGBKDHFE, int GIPOKAFEPMB)
    {
        int MCEKLEHKBAF;
        int iVar2;
        string pSVar1;
        string value;
        string value_00;
        string value_01;
        bool bVar3;
        int iVar4;
        TableManager pTVar5;
        GameObject this_00;
        Transform pTVar6;
        UPResourceManager pUVar7;
        List<SpellResourceStr> pLVar8;
        CommonRscEnumData.Data pCVar9;
        EffectData pUVar10;
        Dictionary<int, List<SpellResourceStr>> this_01;
        EffectData pUVar11;
        EffectData pUVar12;
        EffectData pUVar13;
        int iVar14;
        SpellTableStr GStack_130;
        SkillTableLevelDataStr local_e8;
        CommonRscStr local_e8_rsc;
        SpellResourceTableStr local_e8_spell;
        SpellResourceStr local_e8_spellrsc;

        pTVar5 = TableManager.Instance;
        local_e8 = pTVar5.GetSkillTableLevelData(JLOFOOFNILA, INFBGBKDHFE);
        pTVar5 = TableManager.Instance;
        GStack_130 = pTVar5.GetSpellTable(GIPOKAFEPMB);
        iVar2 = local_e8.mTargetCount;
        if ((GStack_130.mTypeEnum) == ESPELL_TYPE.PROVOCATION)
        {
            pTVar5 = TableManager.Instance;
            pCVar9 = CommonRscEnumData.mResourceName_ProvocationGuide;
            local_e8_rsc = pTVar5.GetCommonRscInfo(pCVar9.mId);
            pUVar7 = UPResourceManager.Instance;
            this_00 = pUVar7.LoadResource<GameObject>(local_e8_rsc.mRsc1, null, -(1), null, UPSoundManager.Type.None);
            this.KCKJNCNJJLC = this_00;
            pTVar6 = this_00.transform;
            pTVar6 = UtilityClass.FindRecursiveChildTransform(pTVar6, "bone_point");
            this.IEAAMEHGJLF = pTVar6;
            UtilityClass.SetActiveSafe(this.KCKJNCNJJLC, false);
        }
        else if (GStack_130.mTypeEnum == ESPELL_TYPE.MAKE_BLANK_TILE)
        {
            this.DFCHAKNAAID.MakeBlankTileResource();
        }
        if (((GStack_130.mTargetGroupEnum) == ESPELL_TARGET_GROUP_TYPE.IN_SKILL_TARGET) && ((iVar2) == (1)))
        {
            iVar4 = 1;
        } else
        {
            iVar4 = 1;
            switch (GStack_130.mTargetTypeEnum)
            {
                case ESPELL_TARGET_TYPE.ME:
                case ESPELL_TARGET_TYPE.SELECT_TARGET:
                case ESPELL_TARGET_TYPE.BOSS:
                case ESPELL_TARGET_TYPE.HP_PERCENT_LOWEST_IN_SOURCE_PARTY:
                case ESPELL_TARGET_TYPE.CURRENT_ATTACK_VALUE_HIGHEST_IN_SOURCE_PARTY:
                case ESPELL_TARGET_TYPE.RANDOM_IN_SOURCE_PARTY:
                case ESPELL_TARGET_TYPE.HP_PERCENT_LOWEST:
                case ESPELL_TARGET_TYPE.ATTACK_VALUE_HIGHEST:
                case ESPELL_TARGET_TYPE.RANDOM:
                    break;
                default:
                    iVar4 = this.GetAllPartyMaxCharacterCount();
                    iVar4 = (iVar4) + (1);
                    break;
                case ESPELL_TARGET_TYPE.MY_PARTY:
                    iVar4 = this.GetMyPartyMaxCharacterCount();
                    iVar4 = (iVar4) + (1);
                    break;
                case ESPELL_TARGET_TYPE.ENEMY_PARTY:
                    iVar4 = this.GetEnemyPartyMaxCharacterCount();
                    iVar4 = (iVar4) + (1);
                    break;
                case ESPELL_TARGET_TYPE.ME_AND_TARGET:
                    iVar4 = 2;
                    break;
            }
        }
        if (iVar4 == 0)
        {
            iVar4 = 1;
        }
        if (GStack_130.mTypeEnum == ESPELL_TYPE.CHANGE_POSITION
            || GStack_130.mTypeEnum == ESPELL_TYPE.CHANGE_POSITION_RETURN
            || GStack_130.mTypeEnum == ESPELL_TYPE.CHANGE_POSITION_DIRECTION
            || GStack_130.mTypeEnum == ESPELL_TYPE.CHANGE_POSITION_RETURN_DIRECTION)
        {
            iVar4 = (iVar4) + (1);
        }
        if ((0) < (iVar4))
        {
            iVar14 = 0;
            MCEKLEHKBAF = (iVar4) + (1);
            do
            {
                pTVar5 = TableManager.Instance;
                local_e8_spell = pTVar5.GetSpellResourceTableBySpellTableID(GIPOKAFEPMB);
                value_01 = local_e8_spell.mDamageEffectStr;
                value_00 = local_e8_spell.mDestroyEffectStr;
                value = local_e8_spell.mKeepEffectStr;
                pSVar1 = local_e8_spell.mOnceEffectStr;
                bVar3 = string.IsNullOrEmpty(local_e8_spell.mOnceEffectStr);
                pUVar10 = null;
                if (!(bVar3))
                {
                    pUVar7 = UPResourceManager.Instance;
                    pUVar10 = pUVar7.LoadComponentLimit<EffectData>(pSVar1, MCEKLEHKBAF, "mOnceEffectStr");
                }
                bVar3 = string.IsNullOrEmpty(value);
                pUVar11 = null;
                if (!(bVar3))
                {
                    pUVar7 = UPResourceManager.Instance;
                    pUVar11 = pUVar7.LoadComponentLimit<EffectData>(value, MCEKLEHKBAF, "mKeepEffectStr");
                }
                bVar3 = string.IsNullOrEmpty(value_00);
                pUVar13 = null;
                if (!(bVar3))
                {
                    pUVar7 = UPResourceManager.Instance;
                    pUVar13 = pUVar7.LoadComponentLimit<EffectData>(value_00, MCEKLEHKBAF, "mDestroyEffectStr");
                }
                bVar3 = string.IsNullOrEmpty(value_01);
                pUVar12 = null;
                if (!(bVar3))
                {
                    pUVar7 = UPResourceManager.Instance;
                    pUVar12 = pUVar7.LoadComponentLimit<EffectData>(value_01, MCEKLEHKBAF, "mDamageEffectStr");
                }
                bVar3 = this.HDNKLENGNAN.ContainsKey(GIPOKAFEPMB);
                if (!(bVar3))
                {
                    this_01 = this.HDNKLENGNAN;
                    pLVar8 = new();
                    this_01.Add(GIPOKAFEPMB, pLVar8);
                }
                pLVar8 = this.HDNKLENGNAN[GIPOKAFEPMB];
                local_e8_spellrsc = new();
                local_e8_spellrsc.mOnce = pUVar10;
                local_e8_spellrsc.mKeep = pUVar11;
                local_e8_spellrsc.mDamage = pUVar12;
                local_e8_spellrsc.mDestroy = pUVar13;
                pLVar8.Add(local_e8_spellrsc);
                iVar14 = (iVar14) + (1);
            } while ((iVar14) < (iVar4));
        }
        return;
    }

    public int GetMyPartyMaxCharacterCount()
    {
        bool bVar1;
        SceneType UVar2;
        EPARTY_TYPE GVar3;
        int iVar4;
        UPSceneManager pUVar5;
        BattlePawn x;

        pUVar5 = UPSceneManager.Instance;
        UVar2 = pUVar5.CurrentSceneType;
        if ((UVar2) != (UPSceneManager.SceneType.Battle))
        {
            pUVar5 = UPSceneManager.Instance;
            UVar2 = pUVar5.CurrentSceneType;
            if ((UVar2) != (UPSceneManager.SceneType.BattleLoading))
            {
                return 1;
            }
        }
        x = this.DFCHAKNAAID;
        bVar1 = x == null;
        if (bVar1)
        {
            return 1;
        }
        GVar3 = this.DFCHAKNAAID.GetPartyType();
        if (GVar3 != (GameDefine.EPARTY_TYPE.USER))
        {
            GVar3 = this.DFCHAKNAAID.GetPartyType();
            if (GVar3 != (GameDefine.EPARTY_TYPE.USER_FRIEND))
            {
                iVar4 = this.Inner_GetEnemyPartyMaxCharacterCount();
                return iVar4;
            }
        }
        iVar4 = this.Inner_GetMyPartyMaxCharacterCount();
        return iVar4;
    }

    public EffectData GetSpellEffect(int GIPOKAFEPMB, BattlePawnResource.ESpellEffectTimingType MOKODHJDIMO)
    {
        bool bVar1;
        int iVar2;
        List<SpellResourceStr> pLVar3;
        int index;
        EffectData this_00;
        SpellResourceStr local_80;

        bVar1 = this.HDNKLENGNAN.ContainsKey(GIPOKAFEPMB);
        if (bVar1)
        {
            index = 0;
            while (true)
            {
                pLVar3 = this.HDNKLENGNAN[GIPOKAFEPMB];
                iVar2 = pLVar3.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                switch (MOKODHJDIMO)
                {
                    case BattlePawnResource.ESpellEffectTimingType.Once:
                        pLVar3 = this.HDNKLENGNAN[GIPOKAFEPMB];
                        local_80 = pLVar3[index];
                        this_00 = local_80.mOnce;
                        break;
                    case BattlePawnResource.ESpellEffectTimingType.Keep:
                        pLVar3 = this.HDNKLENGNAN[GIPOKAFEPMB];
                        local_80 = pLVar3[index];
                        this_00 = local_80.mKeep;
                        break;
                    case BattlePawnResource.ESpellEffectTimingType.Destroy:
                        pLVar3 = this.HDNKLENGNAN[GIPOKAFEPMB];
                        local_80 = pLVar3[index];
                        this_00 = local_80.mDestroy;
                        break;
                    case BattlePawnResource.ESpellEffectTimingType.Damage:
                        pLVar3 = this.HDNKLENGNAN[GIPOKAFEPMB];
                        local_80 = pLVar3[index];
                        this_00 = local_80.mDamage;
                        break;
                    default:
                        this_00 = null;
                        break;
                }
                bVar1 = this_00 == null;
                if (!(bVar1))
                {
                    bVar1 = this_00.GetIsPlaying();
                    if (!(bVar1))
                    {
                        return this_00;
                    }
                }
                index = (index) + (1);
            }
        }
        return null;
    }

    public void PlayScreenEffect(BattlePawn MBNAGAINMGP, int CGJMPPHBDIJ)
    {
        bool bVar1;
        int iVar2;
        int item;
        BattleCamera this_00;
        List<int> this_01;
        BattlePartyManager this_02;
        Stage this_03;
        int IDMNGAEOCBB;
        PawnSkillResourceStr BStack_c0;

        bVar1 = this.ODMLOHAHPMI.ContainsKey(CGJMPPHBDIJ);
        if (bVar1)
        {
            BStack_c0 = this.ODMLOHAHPMI[CGJMPPHBDIJ];
            if ((BStack_c0.mScreenEffectInfo.mIsSetData) != (false))
            {
                BStack_c0 = this.ODMLOHAHPMI[CGJMPPHBDIJ];
                this_00 = BattleCamera.Instance;
                this_00.SetScreenEffect(BStack_c0.mScreenEffectInfo.mBackColor);
                this_01 = new();
                iVar2 = MBNAGAINMGP.GetUID();
                this_01.Add(iVar2);
                iVar2 = MBNAGAINMGP.GetTargetUIDCount();
                IDMNGAEOCBB = 0;
                while (true)
                {
                    if ((iVar2) <= (IDMNGAEOCBB))
                    {
                        break;
                    }
                    item = MBNAGAINMGP.GetTargetUID(IDMNGAEOCBB);
                    this_01.Add(item);
                    IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
                }
                iVar2 = MBNAGAINMGP.GetUID();
                bVar1 = this_01.Contains(iVar2);
                if (!(bVar1))
                {
                    iVar2 = MBNAGAINMGP.GetUID();
                    this_01.Add(iVar2);
                }
                this_02 = BattlePartyManager.Instance;
                this_02.SetScreenEffect(BStack_c0.mScreenEffectInfo.mDirectionType, this_01);
                this_03 = Stage.Instance;
                this_03.SetScreenEffect(BStack_c0.mScreenEffectInfo.mDirectionType);
            }
        }
        return;
    }

    public EffectData GetCurrent_SpecialDamage(BattlePawn FMDACMJKPGK, int CGJMPPHBDIJ, int BPBEAEPEJDM, out Vector3 LOAFJAFLDFN)
    {
        int uVar1;
        int iVar2;
        bool bVar3;
        int iVar4;
        List<int> this_00;
        EffectResourceInfoStr[] pGVar6;
        int iVar7;
        Vector3 VVar8;
        PawnSkillResourceStr BStack_158;
        BattlePawnSkillStr auStack_108;
        PawnSkillResourceStr auStack_108_rsc;

        VVar8 = Vector3.zero;
        LOAFJAFLDFN = VVar8;
        this_00 = new();
        iVar7 = 0;
        while (true)
        {
            iVar4 = FMDACMJKPGK.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ALL);
            if ((iVar4) <= (iVar7))
            {
                break;
            }
            auStack_108 = FMDACMJKPGK.GetNormalSkill(iVar7, GameDefine.ESKILL_DIVIDE_TYPE.ALL);
            if (auStack_108.mIsPassive == (false))
            {
                this_00.Add(iVar7);
            }
            iVar7 = (iVar7) + (1);
        }
        iVar4 = this_00[CGJMPPHBDIJ];
        bVar3 = this.ODMLOHAHPMI.ContainsKey(iVar4);
        if (bVar3)
        {
            auStack_108_rsc = this.ODMLOHAHPMI[iVar4];
            if ((BPBEAEPEJDM) < (0))
            {
                return null;
            }
            if (auStack_108_rsc.mDamageEffectInfo.Length <= (BPBEAEPEJDM))
            {
                return null;
            }
            auStack_108_rsc = this.ODMLOHAHPMI[iVar4];
            uVar1 = auStack_108_rsc.mDamageEffectInfo[BPBEAEPEJDM].useIndex;
            BStack_158 = this.ODMLOHAHPMI[iVar4];
            if ((BStack_158.mDamageEffectInfo[BPBEAEPEJDM].mEffectDatas) == (null))
            {
                iVar7 = 1;
            }
            else
            {
                auStack_108_rsc = this.ODMLOHAHPMI[iVar4];
                pGVar6 = auStack_108_rsc.mDamageEffectInfo[BPBEAEPEJDM].mEffectDatas;
                iVar7 = pGVar6.Length;
            }
            auStack_108_rsc = this.ODMLOHAHPMI[iVar4];
            iVar2 = 0;
            if ((iVar7) != (0))
            {
                iVar2 = ((uVar1) + (1)) / (iVar7);
            }
            auStack_108_rsc.mDamageEffectInfo[BPBEAEPEJDM].useIndex = ((uVar1) + (1)) - ((iVar2) * (iVar7));
            BStack_158 = this.ODMLOHAHPMI[iVar4];
            if ((BStack_158.mDamageEffectInfo[BPBEAEPEJDM].mEffectDatas) != (null))
            {
                auStack_108_rsc = this.ODMLOHAHPMI[iVar4];
                pGVar6 = auStack_108_rsc.mDamageEffectInfo[BPBEAEPEJDM].mEffectDatas;
                if ((pGVar6) != (null))
                {
                    if ((uVar1) < (pGVar6.Length))
                    {
                        return pGVar6[uVar1].mEffectRes;
                    }
                }
            }
        }
        return null;
    }

    public EffectData GetCustomSpellEffect(ESPELL_TYPE BCOMEAPPIDP, BattlePawnResource.ESpellEffectTimingType MOKODHJDIMO)
    {
        int iVar1;
        int index;
        CustomSpellResourceStr local_78;

        index = 0;
        while (true)
        {
            iVar1 = this.JJIBKEJDINO.Count;
            if ((iVar1) <= (index))
            {
                return null;
            }
            local_78 = this.JJIBKEJDINO[index];
            if ((local_78.mSpellType) == BCOMEAPPIDP)
            {
                break;
            }
            index = (index) + (1);
        }
        switch (MOKODHJDIMO)
        {
            case BattlePawnResource.ESpellEffectTimingType.Once:
                break;
            case BattlePawnResource.ESpellEffectTimingType.Keep:
                if ((this.JJIBKEJDINO) != (null))
                {
                    local_78 = this.JJIBKEJDINO[index];
                    return local_78.mSpellResource.mKeep;
                }
                break;
            case BattlePawnResource.ESpellEffectTimingType.Destroy:
                if ((this.JJIBKEJDINO) != (null))
                {
                    local_78 = this.JJIBKEJDINO[index];
                    return local_78.mSpellResource.mDestroy;
                }
                break;
            case BattlePawnResource.ESpellEffectTimingType.Damage:
                if ((this.JJIBKEJDINO) != (null))
                {
                    local_78 = this.JJIBKEJDINO[index];
                    return local_78.mSpellResource.mDamage;
                }
                break;
            default:
                return null;
        }
        if ((this.JJIBKEJDINO) != (null))
        {
            local_78 = this.JJIBKEJDINO[index];
            return local_78.mSpellResource.mOnce;
        }
        return null;
    }

    public String GetDamageCameraAnim(BattlePawn FMDACMJKPGK, int CGJMPPHBDIJ, int BPBEAEPEJDM)
    {
        bool bVar1;
        int iVar2;
        List<int> this_00;
        string pSVar4;
        int IDMNGAEOCBB;
        BattlePawnSkillStr auStack_108;
        PawnSkillResourceStr auStack_108_rsc;

        pSVar4 = String.Empty;
        this_00 = new();
        IDMNGAEOCBB = 0;
        while (true)
        {
            iVar2 = FMDACMJKPGK.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ALL);
            if ((iVar2) <= (IDMNGAEOCBB))
            {
                break;
            }
            auStack_108 = FMDACMJKPGK.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ALL);
            if (auStack_108.mIsPassive == (false))
            {
                this_00.Add(IDMNGAEOCBB);
            }
            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
        }
        iVar2 = this_00[CGJMPPHBDIJ];
        bVar1 = this.ODMLOHAHPMI.ContainsKey(iVar2);
        if (bVar1)
        {
            auStack_108_rsc = this.ODMLOHAHPMI[iVar2];
            if (((-(1)) < (BPBEAEPEJDM)) && ((BPBEAEPEJDM) < auStack_108_rsc.mDamageEffectInfo.Length))
            {
                auStack_108_rsc = this.ODMLOHAHPMI[iVar2];
                pSVar4 = auStack_108_rsc.mDamageEffectInfo[BPBEAEPEJDM].mHitCameraAnimEventName;
            }
        }
        return pSVar4;
    }

    public DamageScreenFlashStr GetDamageScreenFlash(BattlePawn FMDACMJKPGK, int CGJMPPHBDIJ, int BPBEAEPEJDM)
    {
        bool bVar4;
        int iVar5;
        List<int> this_00;
        int IDMNGAEOCBB;
        BattlePawnSkillStr auStack_108;
        PawnSkillResourceStr auStack_108_rsc;

        this_00 = new();
        IDMNGAEOCBB = 0;
        while (true)
        {
            iVar5 = FMDACMJKPGK.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ALL);
            if ((iVar5) <= (IDMNGAEOCBB))
            {
                break;
            }
            auStack_108 = FMDACMJKPGK.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ALL);
            if (auStack_108.mIsPassive == (false))
            {
                this_00.Add(IDMNGAEOCBB);
            }
            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
        }
        iVar5 = this_00[CGJMPPHBDIJ];
        bVar4 = this.ODMLOHAHPMI.ContainsKey(iVar5);
        if (bVar4)
        {
            auStack_108_rsc = this.ODMLOHAHPMI[iVar5];
            if (((BPBEAEPEJDM) < auStack_108_rsc.mDamageEffectInfo.Length) && ((-(1)) < (BPBEAEPEJDM)))
            {
                auStack_108_rsc = this.ODMLOHAHPMI[iVar5];
                if (auStack_108_rsc.mDamageEffectInfo != (null))
                {
                    if ((BPBEAEPEJDM) < auStack_108_rsc.mDamageEffectInfo.Length)
                    {
                        return auStack_108_rsc.mDamageEffectInfo[BPBEAEPEJDM].mDamageScreenFlashStr;
                    }
                }
            }
        }
        return new();
    }

    public void SetResourceSpecialDamage(EffectData HHHAAPFAKPI)
    {
        this.OIEMGIJDJJI = HHHAAPFAKPI;
        return;
    }

    public bool IsAvailableProjectile(BattlePawn FMDACMJKPGK, int CGJMPPHBDIJ, int BPBEAEPEJDM)
    {
        bool bVar1;
        int key;
        Projectile x;
        long lVar3;
        PawnSkillResourceStr BStack_90;

        key = FMDACMJKPGK.GetCurrentActiveSkillIndexInAllSkill();
        bVar1 = this.ODMLOHAHPMI.ContainsKey(key);
        if (bVar1)
        {
            BStack_90 = this.ODMLOHAHPMI[key];
            if (((-(1)) < (BPBEAEPEJDM)) && ((BPBEAEPEJDM) < (BStack_90.mDamageEffectInfo.Length)))
            {
                BStack_90 = this.ODMLOHAHPMI[key];
                lVar3 = BStack_90.mProjectile.GetLength(1);
                if ((lVar3) != (0))
                {
                    x = BStack_90.mProjectile[BPBEAEPEJDM, 0]; //?
                    bVar1 = x == null;
                    return !bVar1;
                }
            }
        }
        return false;
    }

    public DamageDirectionInfoStr GetDamageDirection(BattlePawn FMDACMJKPGK, int CGJMPPHBDIJ, int BPBEAEPEJDM)
    {
        bool bVar7;
        int iVar8;
        List<int> this_00;
        int IDMNGAEOCBB;
        BattlePawnSkillStr auStack_138;
        PawnSkillResourceStr auStack_138_rsc;

        this_00 = new();
        IDMNGAEOCBB = 0;
        while (true)
        {
            iVar8 = FMDACMJKPGK.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ALL);
            if ((iVar8) <= (IDMNGAEOCBB))
            {
                break;
            }
            auStack_138 = FMDACMJKPGK.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ALL);
            if ((auStack_138.mIsPassive) == (false))
            {
                this_00.Add(IDMNGAEOCBB);
            }
            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
        }
        iVar8 = this_00[CGJMPPHBDIJ];
        bVar7 = this.ODMLOHAHPMI.ContainsKey(iVar8);
        if (bVar7)
        {
            auStack_138_rsc = this.ODMLOHAHPMI[iVar8];
            if (((BPBEAEPEJDM) < (auStack_138_rsc.mDamageEffectInfo.Length) && ((-(1)) < (BPBEAEPEJDM))))
            {
                auStack_138_rsc = this.ODMLOHAHPMI[iVar8];
                if (auStack_138_rsc.mDamageEffectInfo != (null))
                {
                    if ((BPBEAEPEJDM) < (auStack_138_rsc.mDamageEffectInfo.Length))
                    {
                        return auStack_138_rsc.mDamageEffectInfo[BPBEAEPEJDM].mDamageDirection;
                    }
                }
            }
        }
        return new();
    }

    public bool GetHaveDamageResource(BattlePawn FMDACMJKPGK, int CGJMPPHBDIJ, int BPBEAEPEJDM)
    {
        bool bVar1;
        int iVar2;
        List<int> this_00;
        int IDMNGAEOCBB;
        BattlePawnSkillStr auStack_f8;
        PawnSkillResourceStr auStack_f8_rsc;

        this_00 = new();
        IDMNGAEOCBB = 0;
        while (true)
        {
            iVar2 = FMDACMJKPGK.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ALL);
            if ((iVar2) <= (IDMNGAEOCBB))
            {
                break;
            }
            auStack_f8 = FMDACMJKPGK.GetNormalSkill(IDMNGAEOCBB, GameDefine.ESKILL_DIVIDE_TYPE.ALL);
            if ((auStack_f8.mIsPassive) == (false))
            {
                this_00.Add(IDMNGAEOCBB);
            }
            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
        }
        iVar2 = this_00[CGJMPPHBDIJ];
        if ((this.ODMLOHAHPMI) != (null))
        {
            bVar1 = this.ODMLOHAHPMI.ContainsKey(iVar2);
            if (bVar1)
            {
                auStack_f8_rsc = this.ODMLOHAHPMI[iVar2];
                if ((BPBEAEPEJDM) < (auStack_f8_rsc.mDamageEffectInfo.Length))
                {
                    return BPBEAEPEJDM >= 0;
                }
            }
            return false;
        }
        return false;
    }

    public Projectile GetProjectile(BattlePawn FMDACMJKPGK, int CGJMPPHBDIJ, int BPBEAEPEJDM)
    {
        int iVar1;
        int iVar2;
        bool bVar3;
        int key;
        int iVar4;
        Projectile pPVar5;
        long lVar7;
        PawnSkillResourceStr BStack_1a0;

        key = FMDACMJKPGK.GetCurrentActiveSkillIndexInAllSkill();
        bVar3 = this.ODMLOHAHPMI.ContainsKey(key);
        if (bVar3)
        {
            var local_b0 = this.ODMLOHAHPMI[key];
            pPVar5 = null;
            if (((-(1)) < (BPBEAEPEJDM)) && ((BPBEAEPEJDM) < (local_b0.mDamageEffectInfo.Length)))
            {
                var local_150 = this.ODMLOHAHPMI[key];
                BStack_1a0 = this.ODMLOHAHPMI[key];
                iVar4 = BStack_1a0.mProjectile.Length;
                iVar2 = (iVar4) / (5);
                iVar1 = 0;
                if ((iVar2) != (0))
                {
                    iVar1 = ((local_150.mProjectileIndex) + (1)) / (iVar2);
                }
                local_b0 = local_150;
                local_b0.mProjectileIndex = ((local_150.mProjectileIndex) + (1)) - ((iVar1) * (iVar2));
                this.ODMLOHAHPMI[key] = local_b0;
                local_b0 = this.ODMLOHAHPMI[key];
                lVar7 = local_b0.mProjectile.GetLength(1);
                pPVar5 = local_b0.mProjectile[BPBEAEPEJDM, local_150.mProjectileIndex];
            }
        }
        else
        {
            pPVar5 = null;
        }
        return pPVar5;
    }

    public List<AttackEffectInfoStr> GetAllAttackRangeSkillEffectInfo(BattlePawn MBNAGAINMGP, int CGJMPPHBDIJ)
    {
        AttackEffectInfoStr[] pGVar1;
        bool bVar2;
        int key;
        List<AttackEffectInfoStr> this_00;
        int uVar5;
        PawnSkillResourceStr local_90;
        AttackEffectInfoStr local_90_eff;

        key = MBNAGAINMGP.GetCurrentActiveSkillIndexInAllSkill();
        bVar2 = this.ODMLOHAHPMI.ContainsKey(key);
        if (bVar2)
        {
            local_90 = this.ODMLOHAHPMI[CGJMPPHBDIJ];
            pGVar1 = local_90.mAttackEffectInfo;
            if ((local_90.mAttackEffectInfo) != (null))
            {
                this_00 = new();
                var iVar4 = pGVar1.Length;
                if ((iVar4) < (1))
                {
                    return this_00;
                }
                uVar5 = 0;
                do
                {
                    if ((pGVar1[uVar5].mBasePositionTypeEnum) == ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE.ALL_ATTACK_RANGE)
                    {
                        local_90_eff = pGVar1[uVar5];
                        this_00.Add(local_90_eff);
                    }
                    iVar4 = pGVar1.Length;
                    uVar5 = (uVar5) + (1);
                    if ((iVar4) <= (uVar5))
                    {
                        return this_00;
                    }
                } while (true);
            }
        }
        return null;
    }

    public override EffectData GetCommonEffect(PawnResource.EEffectType OMFLOJFMKNO, int GABHDKJMKBL)
    {
        int uVar1;
        bool bVar2;
        int uVar3;
        EffectData pEVar4;
        Stage this_00;
        int piVar6;
        EffectData[,] pEVar7;
        EffectData[] pEVar8;
        EffectData ppEVar9;

        pEVar4 = null;
        switch (OMFLOJFMKNO)
        {
            case PawnResource.EEffectType.Appear:
                pEVar4 = this.MIJHJOGNFMD.mAppear;
                break;
            case PawnResource.EEffectType.FootStep:
                pEVar7 = this.MIJHJOGNFMD.mFootSteps;
                this_00 = Stage.Instance;
                uVar3 = this_00.CurrentRoundIndex;
                uVar1 = this.MIJHJOGNFMD.mFootStepIndex;
                pEVar4 = pEVar7[uVar3, uVar1];
                this.MIJHJOGNFMD.mFootStepIndex = ((this.MIJHJOGNFMD.mFootStepIndex) + (1)) % (5);
                break;
            case PawnResource.EEffectType.Damage:
                ppEVar9 = this.OIEMGIJDJJI;
                pEVar4 = ppEVar9;
                bVar2 = pEVar4 != null;
                if (!(bVar2))
                {
                    uVar1 = this.MIJHJOGNFMD.mDamageIndex;
                    pEVar8 = this.MIJHJOGNFMD.mDamages;
                    ppEVar9 = pEVar8[uVar1];
                }
                piVar6 = this.MIJHJOGNFMD.mDamageIndex;
                pEVar4 = ppEVar9;
                piVar6 = ((piVar6) + (1)) % (3);
                break;
            case PawnResource.EEffectType.Die:
                pEVar4 = this.MIJHJOGNFMD.mDie;
                break;
            case PawnResource.EEffectType.TurnEnable:
                pEVar4 = this.MIJHJOGNFMD.mTurnEnable;
                break;
            case PawnResource.EEffectType.BeTargeted_Debuff_Ground:
                pEVar4 = this.MIJHJOGNFMD.mBeTargetedDebuff_GroundEffect;
                break;
            case PawnResource.EEffectType.BeTargeted_Debuff_Ground_All:
                pEVar4 = this.MIJHJOGNFMD.mBeTargetedDebuff_GroundEffect_All;
                break;
            case PawnResource.EEffectType.BeTargeted_Buff_Ground:
                pEVar4 = this.MIJHJOGNFMD.mBeTargetedBuff_GroundEffect;
                break;
            case PawnResource.EEffectType.BeTargeted_Buff_Ground_All:
                pEVar4 = this.MIJHJOGNFMD.mBeTargetedBuff_GroundEffect_All;
                break;
            case PawnResource.EEffectType.KnockBack:
                pEVar4 = this.MIJHJOGNFMD.mKnockBack;
                break;
            case PawnResource.EEffectType.Revival:
                pEVar4 = this.MIJHJOGNFMD.mRevival;
                break;
            case PawnResource.EEffectType.SummonGimmickTowerChangePosition:
                pEVar4 = this.MIJHJOGNFMD.mSummonGimmickChangePositionEffect;
                break;
        }
        return pEVar4;
    }

    public override void Inner_Destroy()
    {
        DamageEffectInfoStr[] pEVar2;
        Projectile[,] pEVar3;
        int iVar4;
        Dictionary<int, PawnSkillResourceStr> this_00;
        bool uVar5;
        List<SpellResourceStr> this_01;
        int iVar7;
        int uVar8;
        int uVar9;
        int uVar10;
        List<EffectResourceInfoStr> this_02;
        EffectData[] pEVar11;
        List<CustomSpellResourceStr> pLVar13;
        EffectResourceInfoStr[] lVar14;
        EffectData[,] pEVar15;
        int uVar17;
        int uVar18;
        CustomSpellResourceStr BStack_220;
        PawnSkillResourceStr BStack_220_skill;
        EffectResourceInfoStr auStack_1d0_res;

        base.Inner_Destroy();
        this_00 = this.ODMLOHAHPMI;
        this.MIJHJOGNFMD.mSkillController = null;
        if ((this_00) != (null))
        {
            var auStack_1d0 = this_00.GetEnumerator();
            var auStack_d0 = auStack_1d0;
            uVar5 = auStack_d0.MoveNext();
            while (uVar5)
            {
                var auStack_128 = auStack_d0.Current;
                BStack_220_skill = auStack_128.Value;
                uVar9 = BStack_220_skill.mProjectileArrayCount_First;
                uVar8 = BStack_220_skill.mProjectileArrayCount_Second;
                pEVar3 = BStack_220_skill.mProjectile;
                pEVar2 = BStack_220_skill.mDamageEffectInfo;
                if (((BStack_220_skill.mAttackEffectInfo) != (null)) && 0 < BStack_220_skill.mAttackEffectInfo.Length)
                {
                    uVar10 = 0;
                    while (true)
                    {
                        lVar14 = BStack_220_skill.mAttackEffectInfo[uVar10].effectDatas;
                        if ((lVar14) != null)
                        {
                            iVar7 = lVar14.Length;
                            if ((0) < (iVar7))
                            {
                                uVar18 = 0;
                                while (true)
                                {
                                    if ((iVar7 - 1) == (uVar18))
                                    {
                                        break;
                                    }
                                    uVar18 = (uVar18) + (1);
                                }
                            }
                        }
                        uVar10 = (uVar10) + (1);
                        if ((uVar10) == (BStack_220_skill.mAttackEffectInfo.Length))
                        {
                            break;
                        }
                    }
                }
                if (((BStack_220_skill.mDamageEffectInfo) != (null)) && 0 < BStack_220_skill.mDamageEffectInfo.Length)
                {
                    uVar17 = 0;
                    while (true)
                    {
                        this_02 = pEVar2[uVar17].mDamageDirection.mLandingEffectList;
                        lVar14 = pEVar2[uVar17].mEffectDatas;
                        if (this_02 == null || lVar14 == null) break;
                        if ((this_02) != (null))
                        {
                            iVar4 = this_02.Count;
                            if ((0) < (iVar4))
                            {
                                iVar7 = 0;
                                do
                                {
                                    auStack_1d0_res = this_02[iVar7];
                                    iVar7 = (iVar7) + (1);
                                } while ((iVar4) != (iVar7));
                            }
                            this_02.Clear();
                        }
                        if ((lVar14) != null)
                        {
                            iVar7 = lVar14.Length;
                            if ((0) < (iVar7))
                            {
                                uVar18 = 0;
                                while (true)
                                {
                                    if (((iVar7) - (1)) == (uVar18))
                                    {
                                        break;
                                    }
                                    uVar18 = (uVar18) + (1);
                                }
                            }
                        }
                        uVar17 = (uVar17) + (1);
                        if ((uVar17) == lVar14.Length)
                        {
                            break;
                        }
                    }
                }
                if (((pEVar3) != (null)) && ((0) < (uVar8)))
                {
                    uVar17 = 0;
                    do
                    {
                        if ((0) < (uVar9))
                        {
                            uVar10 = 0;
                            do
                            {
                                pEVar3[uVar17, uVar10] = null;
                                uVar10 = (uVar10) + (1);
                            } while ((uVar8) != (uVar10));
                        }
                        uVar17 = (uVar17) + (1);
                    } while ((uVar17) != (uVar9));
                }
                uVar5 = auStack_d0.MoveNext();
            }
            this.ODMLOHAHPMI.Clear();
        }
        this.MIJHJOGNFMD.mSummonGimmickChangePositionEffect = null;
        this.MIJHJOGNFMD.mController = null;
        this.MIJHJOGNFMD.mSkillController = null;
        this.MIJHJOGNFMD.mAppear = null;
        this.MIJHJOGNFMD.mDie = null;
        this.MIJHJOGNFMD.mTurnEnable = null;
        this.MIJHJOGNFMD.mBeTargetedDebuff_GroundEffect = null;
        this.MIJHJOGNFMD.mBeTargetedDebuff_GroundEffect_All = null;
        this.MIJHJOGNFMD.mBeTargetedBuff_GroundEffect = null;
        this.MIJHJOGNFMD.mBeTargetedBuff_GroundEffect_All = null;
        this.MIJHJOGNFMD.mKnockBack = null;
        this.MIJHJOGNFMD.mRevival = null;
        uVar8 = 0;
        while (true)
        {
            pEVar11 = this.MIJHJOGNFMD.mDamages;
            if ((pEVar11.Length) <= (uVar8))
            {
                if (((this.MIJHJOGNFMD.mFootSteps) != (null)) && 0 < this.MIJHJOGNFMD.mFootStepCount_First)
                {
                    iVar7 = this.MIJHJOGNFMD.mFootStepCount_First;
                    iVar4 = this.MIJHJOGNFMD.mFootStepCount_Second;
                    uVar8 = 0;
                    do
                    {
                        if ((0) < (iVar4))
                        {
                            uVar9 = 0;
                            do
                            {
                                pEVar15 = this.MIJHJOGNFMD.mFootSteps;
                                pEVar15[uVar8, uVar9] = null;
                                iVar4 = this.MIJHJOGNFMD.mFootStepCount_Second;
                                uVar9 = (uVar9) + (1);
                            } while ((uVar9) < (iVar4));
                            iVar7 = this.MIJHJOGNFMD.mFootStepCount_First;
                        }
                        uVar8 = (uVar8) + (1);
                    } while ((uVar8) < (iVar7));
                }
                if ((this.HDNKLENGNAN) != (null))
                {
                    var auStack_150 = this.HDNKLENGNAN.GetEnumerator();
                    uVar5 = auStack_150.MoveNext();
                    while (uVar5)
                    {
                        var auVar19 = auStack_150.Current;
                        var auStack_160 = auVar19;
                        this_01 = auStack_160.Value;
                        iVar4 = this_01.Count;
                        if ((0) < (iVar4))
                        {
                            iVar7 = 0;
                            do
                            {
                                var auStack_1d0 = this_01[iVar7];
                                iVar7 = (iVar7) + (1);
                            } while ((iVar4) != (iVar7));
                        }
                        this_01.Clear();
                        uVar5 = auStack_150.MoveNext();
                    }
                    if ((this.HDNKLENGNAN) != (null))
                    {
                        this.HDNKLENGNAN.Clear();
                        this.PODKGCPKEGF = null;
                        this.DFCHAKNAAID = null;
                        this.OIEMGIJDJJI = null;
                        iVar7 = 0;
                        while (true)
                        {
                            iVar4 = this.JJIBKEJDINO.Count;
                            pLVar13 = this.JJIBKEJDINO;
                            if ((iVar4) <= (iVar7))
                            {
                                pLVar13.Clear();
                                return;
                            }
                            BStack_220 = pLVar13[iVar7];
                            pLVar13 = this.JJIBKEJDINO;
                            if ((pLVar13) == (null))
                            {
                                break;
                            }
                            var auStack_1d0 = BStack_220;
                            auStack_1d0.mSpellType = ESPELL_TYPE.NONE;
                            auStack_1d0.mSpellResource = new();
                            pLVar13[iVar7] = auStack_1d0;
                            iVar7 = (iVar7) + (1);
                        }
                    }
                }
            }
            pEVar11 = this.MIJHJOGNFMD.mDamages;
            var uVar8_i = uVar8;
            if ((pEVar11.Length) <= (uVar8))
            {
                break;
            }
            uVar8 = (uVar8) + (1);
            pEVar11[uVar8_i] = null;
        }
    }

    public override void SetAnimatorController(Animator KCDHDCAKBKN)
    {
        RuntimeAnimatorController value;
        value = this.MIJHJOGNFMD.mController;
        if ((value) == (null))
        {
            return;
        }
        KCDHDCAKBKN.runtimeAnimatorController = value;
        return;
    }

    public override GameObject GetGameobjectProvation()
    {
        return this.KCKJNCNJJLC;
    }

    public override RuntimeAnimatorController GetSkillAnimator()
    {
        return this.MIJHJOGNFMD.mSkillController;
    }

    public override Transform GetTransformProvocationBone()
    {
        return this.IEAAMEHGJLF;
    }

    public DamageScreenFlashStr GetAnimationEventScreenEffect()
    {
        return this.DADODJNMGBE;
    }

    public DamageScreenFlashStr GetAnimationEventScreenEffectAppear()
    {
        return this.MLCCDGHJDGC;
    }

    public override string PlaySkillEffect(BattlePawn MBNAGAINMGP, string GOEICEINNHC, bool BGMBLHJGOBA, bool KPCDEDKCNNF)
    {
        AttackEffectInfoStr pGVar1;
        ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE bVar2;
        Vector3 ELKGHHPHIHC;
        ESKILL_TARGET_TYPE uVar3;
        GameDefine.ESKILL_RANGE_TYPE DMAOBFPEHBO;
        bool bVar4;
        int iVar5;
        int uVar6;
        GameDefine.EDIRECTION KDKICOPMFKN;
        EPARTY_TYPE KJOBEDEELDL;
        int iVar7;
        string pSVar8;
        BattlePartyManager pBVar10;
        BattlePawn pBVar11;
        List<Vector2> this_00;
        int uVar13;
        EffectResourceInfoStr[] pGVar14;
        int uVar15;
        EffectData x;
        string pSVar16;
        EffectData pEVar17;
        long lVar18;
        Vector2 VVar19;
        Vector2 VVar20;
        Vector3 VVar21;
        BattlePawnSkillStr GStack_208;
        PawnSkillResourceStr auStack_160;
        Vector3 local_b8;
        Vector2 local_a8;
        int iVar12;

        bVar4 = MBNAGAINMGP == null;
        pSVar8 = null;
        if (!(bVar4))
        {
            if (KPCDEDKCNNF)
            {
                iVar5 = MBNAGAINMGP.GetNormalSkillCount(GameDefine.ESKILL_DIVIDE_TYPE.ALL);
            }
            else
            {
                iVar5 = MBNAGAINMGP.GetCurrentActiveSkillIndexInAllSkill();
            }
            bVar4 = this.ODMLOHAHPMI.ContainsKey(iVar5);
            pSVar8 = String.Empty;
            if (bVar4)
            {
                auStack_160 = this.ODMLOHAHPMI[iVar5];
                if (((auStack_160.mAttackEffectInfo) != (null)) && 0 < auStack_160.mAttackEffectInfo.Length)
                {
                    iVar12 = auStack_160.mAttackEffectInfo.Length;
                    uVar13 = 0;
                    pSVar16 = pSVar8;
                    do
                    {
                        pSVar8 = auStack_160.mAttackEffectInfo[uVar13].mAnimationEventName;
                        bVar4 = pSVar8.Equals(GOEICEINNHC);
                        pSVar8 = pSVar16;
                        if (bVar4)
                        {
                            bVar2 = auStack_160.mAttackEffectInfo[uVar13].mBasePositionTypeEnum;
                            pGVar1 = auStack_160.mAttackEffectInfo[uVar13];
                            switch (bVar2)
                            {
                                case ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE.ATTACKER:
                                    if ((pGVar1.effectDatas.Length) != (0))
                                    {
                                        pGVar14 = pGVar1.effectDatas;
                                        pEVar17 = pGVar14[0].mEffectRes;
                                        bVar4 = pEVar17 != null;
                                        if (bVar4)
                                        {
                                            pGVar14 = pGVar1.effectDatas;
                                            pEVar17 = pGVar14[0].mEffectRes;
                                            pSVar16 = String.Empty;
                                            VVar21 = Vector3.zero;
                                            pGVar14 = pGVar1.effectDatas;
                                            pEVar17.Play_2(null, pSVar16, VVar21, MBNAGAINMGP, MBNAGAINMGP, 1.0f, pGVar14[0].mOffset, false, null);
                                        }
                                    }
                                    break;
                                case ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE.SELECT_TARGET:
                                    pBVar10 = BattlePartyManager.Instance;
                                    iVar5 = MBNAGAINMGP.GetSelectTargetUID();
                                    pBVar11 = pBVar10.GetPawnByUID(iVar5, false);
                                    bVar4 = pBVar11 != null;
                                    lVar18 = pGVar1.effectDatas.Length;
                                    if (bVar4)
                                    {
                                        if ((lVar18) != (0))
                                        {
                                            pGVar14 = pGVar1.effectDatas;
                                            pEVar17 = pGVar14[0].mEffectRes;
                                            bVar4 = pEVar17 != null;
                                            if (bVar4)
                                            {
                                                pGVar14 = pGVar1.effectDatas;
                                                pEVar17 = pGVar14[0].mEffectRes;
                                                pSVar16 = String.Empty;
                                                VVar21 = Vector3.zero;
                                                pGVar14 = pGVar1.effectDatas;
                                                pEVar17.Play_2(null, pSVar16, VVar21, pBVar11, pBVar11, 1.0f, pGVar14[0].mOffset, false, null);
                                            }
                                        }
                                    }
                                    else if (lVar18 != 0)
                                    {
                                        pGVar14 = pGVar1.effectDatas;
                                        pEVar17 = pGVar14[0].mEffectRes;
                                        bVar4 = pEVar17 != null;
                                        if (bVar4)
                                        {
                                            VVar19 = MBNAGAINMGP.GetSelectTile();
                                            VVar21 = BattleUtility.ConvertTileToWorldPos(VVar19);
                                            pGVar14 = pGVar1.effectDatas;
                                            pEVar17 = pGVar14[0].mEffectRes;
                                            pGVar14 = pGVar1.effectDatas;
                                            pEVar17.Play_1(null, String.Empty, VVar21, 1.0f, pGVar14[0].mOffset, false);
                                        }
                                    }
                                    break;
                                case ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE.ALL_TARGET:
                                    uVar6 = MBNAGAINMGP.GetTargetUIDCount();
                                    if ((0) < (uVar6))
                                    {
                                        lVar18 = 0;
                                        uVar15 = 0;
                                        do
                                        {
                                            if ((pGVar1.effectDatas.Length) != (0))
                                            {
                                                if ((uVar15) < (pGVar1.effectDatas.Length))
                                                {
                                                    pGVar14 = pGVar1.effectDatas;
                                                    x = pGVar14[lVar18].mEffectRes;
                                                    bVar4 = x != null;
                                                    if (bVar4)
                                                    {
                                                        pBVar10 = BattlePartyManager.Instance;
                                                        iVar5 = MBNAGAINMGP.GetTargetUID(uVar15);
                                                        pBVar11 = pBVar10.GetPawnByUID(iVar5, false);
                                                        pGVar14 = pGVar1.effectDatas;
                                                        pEVar17 = pGVar14[lVar18].mEffectRes;
                                                        pSVar16 = String.Empty;
                                                        VVar21 = Vector3.zero;
                                                        pGVar14 = pGVar1.effectDatas;
                                                        pEVar17.Play_2(null, pSVar16, VVar21, pBVar11, pBVar11, 1.0f, pGVar14[lVar18].mOffset, false, null);
                                                    }
                                                }
                                            }
                                            uVar15 = (uVar15) + (1);
                                            lVar18 = (lVar18) + (1);
                                        } while ((uVar6) != (uVar15));
                                    }
                                    break;
                                case ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE.ALL_ATTACK_RANGE:
                                    pSVar8 = GOEICEINNHC;
                                    if (BGMBLHJGOBA)
                                    {
                                        VVar19 = MBNAGAINMGP.GetStandTile();
                                        KDKICOPMFKN = MBNAGAINMGP.GetCurrentDirection();
                                        KJOBEDEELDL = MBNAGAINMGP.GetPartyType();
                                        iVar5 = MBNAGAINMGP.GetAttackRangeTableID();
                                        iVar7 = MBNAGAINMGP.GetCurrentActiveSkillIndex();
                                        var auStack_160_skill = MBNAGAINMGP.GetNormalSkill(iVar7, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                        DMAOBFPEHBO = auStack_160_skill.mRangeTypeEnum;
                                        iVar7 = MBNAGAINMGP.GetCurrentActiveSkillIndex();
                                        GStack_208 = MBNAGAINMGP.GetNormalSkill(iVar7, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
                                        uVar3 = GStack_208.mTargetTypeEnum;
                                        this_00 = BattleUtility.GetAttackRangeTileList(VVar19, KDKICOPMFKN, KJOBEDEELDL, iVar5, false, DMAOBFPEHBO, uVar3, false, true);
                                        uVar6 = 0;
                                        while (true)
                                        {
                                            iVar5 = this_00.Count;
                                            pSVar8 = pSVar16;
                                            if ((iVar5) <= (uVar6))
                                            {
                                                break;
                                            }
                                            local_a8 = this_00[uVar6];
                                            VVar19 = MBNAGAINMGP.GetStandTile();
                                            bVar4 = Inlined.FUN_031e904c(local_a8, VVar19);
                                            if (!(bVar4))
                                            {
                                                if ((pGVar1.effectDatas.Length) != (0))
                                                {
                                                    if ((uVar6) < (pGVar1.effectDatas.Length))
                                                    {
                                                        pGVar14 = pGVar1.effectDatas;
                                                        pEVar17 = pGVar14[uVar6].mEffectRes;
                                                        bVar4 = pEVar17 != null;
                                                        if (bVar4)
                                                        {
                                                            VVar19 = this_00[uVar6];
                                                            VVar20 = this_00[uVar6];
                                                            VVar21.x = (VVar19.x) + (0.5f);
                                                            VVar21.z = (VVar20.y) + (0.5f);
                                                            VVar21.y = 0.0f;
                                                            local_b8 = new(VVar21.x, VVar21.y, VVar21.z);
                                                            pGVar14 = pGVar1.effectDatas;
                                                            pEVar17 = pGVar14[uVar6].mEffectRes;
                                                            ELKGHHPHIHC.z = local_b8.z;
                                                            ELKGHHPHIHC.x = local_b8.x;
                                                            ELKGHHPHIHC.y = local_b8.y;
                                                            pGVar14 = pGVar1.effectDatas;
                                                            pEVar17.Play_1(null, String.Empty, ELKGHHPHIHC, 1.0f, pGVar14[uVar6].mOffset, false);
                                                        }
                                                    }
                                                }
                                            }
                                            uVar6 = (uVar6) + (1);
                                        }
                                    }
                                    break;
                            }
                        }
                        iVar12 = auStack_160.mAttackEffectInfo.Length;
                        uVar13 = (uVar13) + (1);
                        pSVar16 = pSVar8;
                    } while ((uVar13) < (iVar12));
                }
            }
        }
        return pSVar8;
    }

}