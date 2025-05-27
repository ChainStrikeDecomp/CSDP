using System;
using UnityEngine;

public class BattlePawnBattleToolScript : MonoBehaviour
{
    private BattlePawn mOwnerPawn;
    public BattleToolSkillInfo Skill1;
    public BattleToolSkillInfo Skill2;
    public BattleToolSkillInfo Skill3;
    public BattleToolSkillInfo Skill4;
    public BattleToolSkillInfo Skill5;
    public SkillAttackEffectScriptableObjectData CoopAttack1;
    public sbyte AnimationType;
    private sbyte PrevAnimationType;
    public bool AnimationLoop;
    public bool AnimationPlayButton;
    private bool PrevAnimationPlayButton;
    public int AnimationFrameMax;
    public int AnimationFrame;
    private int PrevAnimationFrame;
    public bool AnimationFramePrevButton;
    private bool PrevAnimationFramePrevButton;
    public bool AnimationFrameNextButton;
    private bool PrevAnimationFrameNextButton;

    public struct BattleToolSkillInfo
    {
        public SkillAttackEffectScriptableObjectData AttackEffect;
        public SkillDamageEffectScriptableObjectData HitEffect1;
        public SkillDamageEffectScriptableObjectData HitEffect2;
        public SkillDamageEffectScriptableObjectData HitEffect3;
        public SkillDamageEffectScriptableObjectData HitEffect4;
        public SkillDamageEffectScriptableObjectData HitEffect5;
        public Projectile HitProjectile1;
        public Projectile HitProjectile2;
        public Projectile HitProjectile3;
        public Projectile HitProjectile4;
        public Projectile HitProjectile5;
    }

    public void OnApplicationFocus()
    {
        BattlePawnResource this_00;

        this_00 = this.mOwnerPawn.GetResourceInfo();
        this_00.Reload_SetResourceID_AllResource_ForBattleTool();
        return;
    }

    private void Update()
    {
        throw new NotImplementedException();
    }

    public BattlePawnBattleToolScript()
    {
        this.AnimationType = 7;
        this.PrevAnimationType = 7;
    }
}