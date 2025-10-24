using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

public class BattlePawnState_PatternAttack_Hackle : BattlePawnState_PatternAttack
{
    private Vector3 FLMOMBNOFBN;
    private float CLJGOFKEGAL;
    private List<BattlePawn> MCDKHFOCACB;
    private bool JMCJGKCBPME;
    private List<Vector2> MDBKDJDEPCF;
    private int JCLBAEFJBBM;
    private AudioSource HDAILNKNJMG;
    private EHACKLE_STEP_TYPE BAMNDIODGMM;

    public enum EHACKLE_STEP_TYPE
    {
        NONE = 0,
        ANIM_START = 1,
        MOVE = 2,
        ANIM_END = 3
    }

    public BattlePawnState_PatternAttack_Hackle(BattlePawn JCPEGJAEJDM) : base(JCPEGJAEJDM)
    {
        List<BattlePawn> this_00;
        List<Vector2> this_01;

        this.HBHJAOIMNMP = GameDefine.EBATTLE_PAWN_STATE.PATTERN_ATTACK;
        this_00 = new();
        this.MCDKHFOCACB = this_00;
        this.JMCJGKCBPME = false;
        this_01 = new();
        this.MDBKDJDEPCF = this_01;
        this.BAMNDIODGMM = 0;
        return;
    }

    public override void InnerBeginState()
    {
        int iVar1;
        int index;
        List<Vector2> this_00;
        List<int> this_01;
        BattlePartyManager this_02;
        BattlePawn pBVar2;
        int iVar3;
        List<BattlePawn> this_03;
        float fVar4;
        Vector3 VVar5;
        Vector2 VVar6;
        Vector2 VVar7;
        BattlePawnSkillStr GStack_128;
        Vector2 VStack_78;

        VVar5 = this.PODKGCPKEGF.GetDestination();
        pBVar2 = this.PODKGCPKEGF;
        this.FLMOMBNOFBN = VVar5;
        fVar4 = pBVar2.GetPatternJumpRunSpeed();
        this.CLJGOFKEGAL = fVar4;
        this_00 = this.PODKGCPKEGF.GetWarningTileList();
        this.MDBKDJDEPCF.Clear();
        iVar3 = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (iVar3))
            {
                break;
            }
            VVar7 = this_00[iVar3];
            VVar6 = this_00[iVar3];
            VStack_78 = new((VVar7.x) + (0.5f), (VVar6.y) + (0.5f));
            this.MDBKDJDEPCF.Add(VStack_78);
            iVar3 = (iVar3) + (1);
        }
        index = this.MDBKDJDEPCF.Count;
        do
        {
            do
            {
                index = (index) - (1);
                if ((index) < (0))
                {
                    goto LAB_01e0949c;
                }
                VVar7 = this.MDBKDJDEPCF[index];
            } while ((VVar7.x) != (this.FLMOMBNOFBN.x));
            VVar7 = this.MDBKDJDEPCF[index];
        } while ((VVar7.y) != (this.FLMOMBNOFBN.z));
        this.MDBKDJDEPCF.RemoveAt(index);
    LAB_01e0949c:
        this.JCLBAEFJBBM = 0;
        this.PODKGCPKEGF.mIsEnd_Pattern_Hackle = false;
        this.BAMNDIODGMM = EHACKLE_STEP_TYPE.ANIM_START;
        this.InnerBeginState();
        this.MCDKHFOCACB.Clear();
        pBVar2 = this.PODKGCPKEGF;
        iVar1 = pBVar2.GetCurrentActiveSkillIndex();
        GStack_128 = pBVar2.GetNormalSkill(iVar1, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        if ((GStack_128.mDamageApplyTypeEnum) == ESKILL_DAMAGE_TYPE.STRAIGHT_MOVE)
        {
            this_01 = this.PODKGCPKEGF.GetTargetListInWarningTile();
            iVar3 = 0;
            while (true)
            {
                iVar1 = this_01.Count;
                if ((iVar1) <= (iVar3))
                {
                    break;
                }
                this_03 = this.MCDKHFOCACB;
                this_02 = BattlePartyManager.Instance;
                iVar1 = this_01[iVar3];
                pBVar2 = this_02.GetPawnByUID(iVar1, false);
                this_03.Add(pBVar2);
                iVar3 = (iVar3) + (1);
            }
        }
        if ((this.MCDKHFOCACB) != (null))
        {
            iVar1 = this.MCDKHFOCACB.Count;
            this.JMCJGKCBPME = (iVar1) < (1);
            return;
        }
    }

    public override void InnerDestroyState()
    {
        this.MCDKHFOCACB.Clear();
        this.MCDKHFOCACB = null;
        this.MDBKDJDEPCF.Clear();
        return;
    }

    public override void InnerTickState()
    {
        EHACKLE_STEP_TYPE iVar1;
        bool bVar2;
        int iVar3;
        bool uVar4;
        TableManager pTVar5;
        AudioSource pAVar6;
        BattleRule this_00;
        BattlePawn pBVar8;
        float fVar9;
        float fVar10;
        Vector3 VVar11;
        Vector3 current;
        Vector2 VVar12;
        SkillResourceTableStr GStack_268;
        Vector2 VStack_1f8;
        Vector2 VStack_190;
        BattlePawnSkillStr VStack_190_skill;
        SkillTableStr GStack_e8;

        GStack_e8 = new();
        iVar1 = this.BAMNDIODGMM;
        if ((iVar1) == EHACKLE_STEP_TYPE.ANIM_END)
        {
            pBVar8 = this.PODKGCPKEGF;
            uVar4 = pBVar8.IsEndPlayAnimation(EPAWN_ANIMATION_TYPE.ENDRUNWITHPATTERN);
            if (!uVar4)
            {
                return;
            }
            this.PODKGCPKEGF.mIsEnd_Pattern_Hackle = true;
            this.NotifyEndState(this.HBHJAOIMNMP);
            if ((this.JMCJGKCBPME) == (false))
            {
                this.MCDKHFOCACB.Clear();
            }
            this.PODKGCPKEGF.SetCurrentPosition(this.FLMOMBNOFBN);
            this.PODKGCPKEGF.SetStandPosition(this.FLMOMBNOFBN);
            pBVar8 = this.PODKGCPKEGF;
            VVar12 = pBVar8.GetDestTile();
            pBVar8.ChangeMyStandTile(VVar12);
            this.PODKGCPKEGF.NotifyEnd_AttackAction_Attack();
            this_00 = BattleRule.Instance;
            if ((this_00) != (null))
            {
                this_00.NotifyWaitingActiveSkillActionEnd();
                if ((this.PODKGCPKEGF) != (null))
                {
                    this.PODKGCPKEGF.GotoState_Stand(false);
                    this.BAMNDIODGMM = 0;
                    return;
                }
            }
        }
        if ((iVar1) == EHACKLE_STEP_TYPE.MOVE)
        {
            if ((this.KCNOBJFIHCL) != (false))
            {
                return;
            }
            this.ApplyDamage();
            this.ShowTileEffect();
            VVar11 = this.PODKGCPKEGF.GetCurrentPosition();
            VStack_190 = new(VVar11.x, VVar11.z);
            VStack_1f8 = new(this.FLMOMBNOFBN.x, this.FLMOMBNOFBN.z);
            fVar9 = Vector2.Distance(VStack_190, VStack_1f8);
            if ((0.2) < (fVar9))
            {
                this.PODKGCPKEGF.LookAtPosition(this.FLMOMBNOFBN, false);
                if ((this.PODKGCPKEGF) != (null))
                {
                    current = this.PODKGCPKEGF.GetCurrentPosition();
                    VVar11 = this.FLMOMBNOFBN;
                    fVar10 = this.CLJGOFKEGAL;
                    fVar9 = Time.deltaTime;
                    VVar11 = Vector3.MoveTowards(current, VVar11, (fVar10) * (fVar9));
                    if ((this.PODKGCPKEGF) != (null))
                    {
                        this.PODKGCPKEGF.SetCurrentPosition(VVar11);
                        return;
                    }
                }
            }
            this.KCNOBJFIHCL = true;
            this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.ENDRUNWITHPATTERN, false, 0, 0.0f);
            this.BAMNDIODGMM = EHACKLE_STEP_TYPE.ANIM_END;
            this.PODKGCPKEGF.SetCurrentPosition(this.FLMOMBNOFBN);
            this.PODKGCPKEGF.ProcessDestinationCharacter();
            pAVar6 = this.HDAILNKNJMG;
            bVar2 = pAVar6 != null;
            if (!(bVar2))
            {
                return;
            }
            this.HDAILNKNJMG.Stop();
        }
        else
        {
            if ((iVar1) != EHACKLE_STEP_TYPE.ANIM_START)
            {
                return;
            }
            pBVar8 = this.PODKGCPKEGF;
            uVar4 = pBVar8.IsEndPlayAnimation(EPAWN_ANIMATION_TYPE.STARTWITHPATTERN);
            if (!uVar4)
            {
                return;
            }
            this.EEEFMCKIKPA = true;
            this.PODKGCPKEGF.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.RUNWITHPATTERN, false, 0, 0.0f);
            pBVar8 = this.PODKGCPKEGF;
            this.BAMNDIODGMM = EHACKLE_STEP_TYPE.MOVE;
            iVar3 = pBVar8.GetCurrentActiveSkillIndex();
            VStack_190_skill = pBVar8.GetNormalSkill(iVar3, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
            pTVar5 = TableManager.Instance;
            var VStack_1f8_skill = pTVar5.GetSkillTable(VStack_190_skill.mTableID);
            GStack_e8 = VStack_1f8_skill;
            pTVar5 = TableManager.Instance;
            EquipmentCostumeStr uStack_220 = new();
            iVar3 = Inlined.FUN_01b2897c(GStack_e8, uStack_220);
            GStack_268 = pTVar5.GetSkillResourceTable(iVar3);
            bVar2 = string.IsNullOrEmpty(GStack_268.mBossSkillSound);
            if (!(bVar2))
            {
                pAVar6 = SoundHelper.Play(GStack_268.mBossSkillSound, 0.0f);
                this.HDAILNKNJMG = pAVar6;
                return;
            }
        }
        this.HDAILNKNJMG = null;
        return;
    }

    public void ShowTileEffect()
    {
        int iVar1;
        int iVar2;
        BattlePawn pBVar3;
        float fVar4;
        Vector2 a;
        Vector2 b;
        Vector3 IIPMGNBFIEK;
        Vector3 VVar5;
        Vector3 other;
        Vector3 VStack_70;

        iVar1 = this.MDBKDJDEPCF.Count;
        if ((0) < (iVar1))
        {
            a = this.PODKGCPKEGF.GetCurrent2DPosition();
            iVar2 = this.MDBKDJDEPCF.Count;
            do
            {
                iVar2 = (iVar2) + (-(1));
                if ((iVar2) < (0))
                {
                    return;
                }
                b = this.MDBKDJDEPCF[iVar2];
                other.x = b.x;
                fVar4 = Vector2.Distance(a, b);
            } while ((0.8) < (fVar4));
            IIPMGNBFIEK = this.PODKGCPKEGF.GetCurrentPosition();
            pBVar3 = this.PODKGCPKEGF;
            VVar5 = pBVar3.GetCurrentPosition();
            other.y = VVar5.y;
            other.z = b.y;
            VStack_70 = other;
            VVar5 = VStack_70;
            pBVar3.SetCurrentPosition(VVar5);
            pBVar3 = this.PODKGCPKEGF;
            pBVar3.PlayAnimationEffectByEvent(GameDefine.ANIM_EVENT_HACKLE_TILE, this.JCLBAEFJBBM);
            this.MDBKDJDEPCF.RemoveAt(iVar2);
            this.PODKGCPKEGF.SetCurrentPosition(IIPMGNBFIEK);
            iVar2 = (this.JCLBAEFJBBM) + (1);
            this.JCLBAEFJBBM = iVar2;
            if ((4) < (iVar2))
            {
                this.JCLBAEFJBBM = 0;
            }
        }
        return;
    }

    public void ApplyDamage()
    {
        int iVar1;
        List<BattlePawn> this_00;
        Pawn pPVar2;
        BattlePawn pDVar3;
        int iVar4;
        BattlePawn this_01;
        List<BattlePawn> this_02;
        float fVar5;
        Vector2 a;
        Vector2 b;

        iVar1 = this.MCDKHFOCACB.Count;
        if ((0) < (iVar1))
        {
            a = this.PODKGCPKEGF.GetCurrent2DPosition();
            this_00 = new();
            iVar4 = 0;
            while (true)
            {
                iVar1 = this.MCDKHFOCACB.Count;
                if ((iVar1) <= (iVar4))
                {
                    break;
                }
                pPVar2 = this.MCDKHFOCACB[iVar4];
                b = pPVar2.GetCurrent2DPosition();
                fVar5 = Vector2.Distance(a, b);
                if ((fVar5) <= (1.3))
                {
                    pDVar3 = this.MCDKHFOCACB[iVar4];
                    this_00.Add(pDVar3);
                }
                iVar4 = (iVar4) + (1);
            }
            iVar4 = 0;
            while (true)
            {
                iVar1 = this_00.Count;
                if ((iVar1) <= (iVar4))
                {
                    break;
                }
                this_01 = this.PODKGCPKEGF;
                pPVar2 = this_00[iVar4];
                iVar1 = pPVar2.GetUID();
                this_01.ApplyDamageEvent(true, iVar1, 0);
                iVar4 = (iVar4) + (1);
            }
            iVar4 = 0;
            while (true)
            {
                iVar1 = this_00.Count;
                if ((iVar1) <= (iVar4))
                {
                    break;
                }
                this_02 = this.MCDKHFOCACB;
                pDVar3 = this_00[iVar4];
                this_02.Remove(pDVar3);
                iVar4 = (iVar4) + (1);
            }
        }
        return;
    }
}