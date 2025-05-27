using System;
using System.Collections.Generic;
using UnityEngine;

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
}