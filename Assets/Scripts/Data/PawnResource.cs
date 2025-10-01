using System;
using System.Collections.Generic;

public class PawnResource
{
    protected Dictionary<GameDefine.EPAWN_ANIMATION_TYPE, AnimationEffectInfoStr> GICCBCDCELH;
    protected Pawn PODKGCPKEGF;

    internal EffectData GetCommonEffect(EEffectType OMFLOJFMKNO, int GABHDKJMKBL = 0)
    {
        throw new NotImplementedException();
    }

    internal void Inner_Destroy()
    {
        throw new NotImplementedException();
    }

    public enum EEffectType
    {
        Appear = 0,
        FootStep = 1,
        Damage = 2,
        Die = 3,
        TurnEnable = 4,
        Select = 5,
        BeTargeted_Debuff_Ground = 6,
        BeTargeted_Debuff_Ground_All = 7,
        BeTargeted_Buff_Ground = 8,
        BeTargeted_Buff_Ground_All = 9,
        KnockBack = 10,
        Revival = 11,
        SummonGimmickTowerChangePosition = 12
    }

    public struct AnimationEffectInfoStr
    {
        // Fields
        public AnimationEffectScriptableObjectData mData;
        public List<GameDefine.EffectResourceInfoStr> mEffectData;
        public Dictionary<int, List<EffectData>> mDictAddEffectData;
    }
}