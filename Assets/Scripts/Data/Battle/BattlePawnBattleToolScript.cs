using System;
using System.Text;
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

    public String GetSkillAttackEffectDataName(int BNMGOCPIEMM)
    {
        bool bVar1;
        StringBuilder pSVar2;
        string pSVar3;
        SkillAttackEffectScriptableObjectData x;

        switch (BNMGOCPIEMM)
        {
            case 0:
                x = this.Skill1.AttackEffect;
                break;
            case 1:
                x = this.Skill2.AttackEffect;
                break;
            case 2:
                x = this.Skill3.AttackEffect;
                break;
            case 3:
                x = this.Skill4.AttackEffect;
                break;
            case 4:
                x = this.Skill5.AttackEffect;
                break;
            default:
                x = null;
                break;
        }
        bVar1 = x != null;
        if (!(bVar1))
        {
            return null;
        }
        pSVar2 = new();
        pSVar3 = x.name;
        if ((pSVar2) != (null))
        {
            pSVar2 = pSVar2.AppendFormat("SkillData/{0}", pSVar3);
            if ((pSVar2) != (null))
            {
                pSVar3 = pSVar2.ToString();
                return pSVar3;
            }
        }
        return string.Empty;
    }

    public String GetSkillDamageEffectDataName(int BNMGOCPIEMM, int BOEBLEMCAMJ)
    {
        bool bVar1;
        StringBuilder pSVar2;
        string pSVar3;
        SkillDamageEffectScriptableObjectData pSVar4;
        SkillDamageEffectScriptableObjectData pSVar5;
        SkillDamageEffectScriptableObjectData pSVar6;
        SkillDamageEffectScriptableObjectData pSVar7;
        SkillDamageEffectScriptableObjectData x;

        switch (BNMGOCPIEMM)
        {
            case 0:
                x = this.Skill1.HitEffect1;
                pSVar4 = this.Skill1.HitEffect2;
                pSVar5 = this.Skill1.HitEffect3;
                pSVar6 = this.Skill1.HitEffect4;
                pSVar7 = this.Skill1.HitEffect5;
                break;
            case 1:
                x = this.Skill2.HitEffect1;
                pSVar4 = this.Skill2.HitEffect2;
                pSVar5 = this.Skill2.HitEffect3;
                pSVar6 = this.Skill2.HitEffect4;
                pSVar7 = this.Skill2.HitEffect5;
                break;
            case 2:
                x = this.Skill3.HitEffect1;
                pSVar4 = this.Skill3.HitEffect2;
                pSVar5 = this.Skill3.HitEffect3;
                pSVar6 = this.Skill3.HitEffect4;
                pSVar7 = this.Skill3.HitEffect5;
                break;
            case 3:
                x = this.Skill4.HitEffect1;
                pSVar4 = this.Skill4.HitEffect2;
                pSVar5 = this.Skill4.HitEffect3;
                pSVar6 = this.Skill4.HitEffect4;
                pSVar7 = this.Skill4.HitEffect5;
                break;
            case 4:
                x = this.Skill5.HitEffect1;
                pSVar4 = this.Skill5.HitEffect2;
                pSVar5 = this.Skill5.HitEffect3;
                pSVar6 = this.Skill5.HitEffect4;
                pSVar7 = this.Skill5.HitEffect5;
                break;
            default:
                x = null;
                pSVar4 = null;
                pSVar5 = null;
                pSVar6 = null;
                pSVar7 = null;
                break;
        }
        switch (BOEBLEMCAMJ)
        {
            case 0:
                break;
            case 1:
                x = pSVar4;
                break;
            case 2:
                x = pSVar5;
                break;
            case 3:
                x = pSVar6;
                break;
            case 4:
                x = pSVar7;
                break;
            default:
                x = null;
                break;
        }
        bVar1 = x != null;
        if (!(bVar1))
        {
            return null;
        }
        pSVar2 = new();
        pSVar3 = x.name;
        if ((pSVar2) != (null))
        {
            pSVar2 = pSVar2.AppendFormat("SkillData/{0}", pSVar3);
            if ((pSVar2) != (null))
            {
                pSVar3 = pSVar2.ToString();
                return pSVar3;
            }
        }
        return string.Empty;
    }

    public String GetSkillDamageProjectileDataName(int BNMGOCPIEMM, int BOEBLEMCAMJ)
    {
        bool bVar1;
        StringBuilder pSVar2;
        string pSVar3;
        Projectile pPVar4;
        Projectile pPVar5;
        Projectile pPVar6;
        Projectile pPVar7;
        Projectile x;

        switch (BNMGOCPIEMM)
        {
            case 0:
                x = this.Skill1.HitProjectile1;
                pPVar4 = this.Skill1.HitProjectile2;
                pPVar5 = this.Skill1.HitProjectile3;
                pPVar6 = this.Skill1.HitProjectile4;
                pPVar7 = this.Skill1.HitProjectile5;
                break;
            case 1:
                x = this.Skill2.HitProjectile1;
                pPVar4 = this.Skill2.HitProjectile2;
                pPVar5 = this.Skill2.HitProjectile3;
                pPVar6 = this.Skill2.HitProjectile4;
                pPVar7 = this.Skill2.HitProjectile5;
                break;
            case 2:
                x = this.Skill3.HitProjectile1;
                pPVar4 = this.Skill3.HitProjectile2;
                pPVar5 = this.Skill3.HitProjectile3;
                pPVar6 = this.Skill3.HitProjectile4;
                pPVar7 = this.Skill3.HitProjectile5;
                break;
            case 3:
                x = this.Skill4.HitProjectile1;
                pPVar4 = this.Skill4.HitProjectile2;
                pPVar5 = this.Skill4.HitProjectile3;
                pPVar6 = this.Skill4.HitProjectile4;
                pPVar7 = this.Skill4.HitProjectile5;
                break;
            case 4:
                x = this.Skill5.HitProjectile1;
                pPVar4 = this.Skill5.HitProjectile2;
                pPVar5 = this.Skill5.HitProjectile3;
                pPVar6 = this.Skill5.HitProjectile4;
                pPVar7 = this.Skill5.HitProjectile5;
                break;
            default:
                x = null;
                pPVar4 = null;
                pPVar5 = null;
                pPVar6 = null;
                pPVar7 = null;
                break;
        }
        switch (BOEBLEMCAMJ)
        {
            case 0:
                break;
            case 1:
                x = pPVar4;
                break;
            case 2:
                x = pPVar5;
                break;
            case 3:
                x = pPVar6;
                break;
            case 4:
                x = pPVar7;
                break;
            default:
                x = null;
                break;
        }
        bVar1 = x != null;
        if (!(bVar1))
        {
            return null;
        }
        pSVar2 = new();
        pSVar3 = x.name;
        if ((pSVar2) != (null))
        {
            pSVar2 = pSVar2.AppendFormat("Projectile/{0}", pSVar3);
            if ((pSVar2) != (null))
            {
                pSVar3 = pSVar2.ToString();
                return pSVar3;
            }
        }
        return string.Empty;
    }

    public void Init(BattlePawn IGBLBAECHJP)
    {
        this.mOwnerPawn = IGBLBAECHJP;
        return;
    }
}