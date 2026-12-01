using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class BattlePawnState
{
    public bool MOEOIJJBKLF;
    protected BattlePawn PODKGCPKEGF;
    protected float NIGCBKHOECC;
    protected GameDefine.EBATTLE_PAWN_STATE HBHJAOIMNMP;
    protected GameDefine.DamageStr ECJODJCOKML;

    public BattlePawnState(BattlePawn JCPEGJAEJDM)
    {
        Dictionary<int, int> this_00;

        this.PODKGCPKEGF = JCPEGJAEJDM;
        this.MOEOIJJBKLF = false;
        this.ECJODJCOKML = new();
        this_00 = new();
        this.ECJODJCOKML.mShowSpellTextDictionary = this_00;
    }

    public virtual void NotifyStartIdle() { }
    public virtual void NotifyEndIdle() { }
    public virtual void NotifyIgnoreDamageAni() { }
    public virtual void InnerBeginState() { }
    public virtual void InnerEndState(GameDefine.EBATTLE_PAWN_STATE CDMMFOPLFOB) { }
    public virtual void InnerTickState() { }
    public virtual void InnerLateTickState() { }
    public virtual void InnerDestroyState() { }

    public void LateTickState()
    {
        if ((this.MOEOIJJBKLF) != (false))
        {
            this.InnerLateTickState();
            return;
        }
        return;
    }

    public void TickState()
    {
        if ((this.MOEOIJJBKLF) != (false))
        {
            this.InnerTickState();
            return;
        }
        return;
    }

    public void NotifyEndState(EBATTLE_PAWN_STATE MBAEJBLKIEF)
    {
        bool bVar1;
        EPARTY_TYPE GVar2;
        Stage pSVar3;
        BattleRule pBVar4;
        string message;

#if UNITY_EDITOR
        LogClass.DebugLog($"Pawn {this.PODKGCPKEGF.name} exited state {MBAEJBLKIEF}", LogClass.EDEBUG_CATEGORY.DEBUG_PAWN, 0, null);
#endif

        if (MBAEJBLKIEF == EBATTLE_PAWN_STATE.PATTERN_ATTACK)
        {
            bVar1 = this.PODKGCPKEGF.GetIsBoss();
            if (bVar1)
            {
                pSVar3 = Stage.Instance;
                if ((pSVar3) != (null))
                {
                    pSVar3.StartMapAnimation_End();
                    return;
                }
            }
        }
        else if (MBAEJBLKIEF == EBATTLE_PAWN_STATE.APPEAR)
        {
            GVar2 = this.PODKGCPKEGF.GetPartyType();
            if (GVar2 != (GameDefine.EPARTY_TYPE.ENEMY))
            {
                GVar2 = this.PODKGCPKEGF.GetPartyType();
                if (GVar2 != (GameDefine.EPARTY_TYPE.ENEMY_FRIEND))
                {
                    GVar2 = this.PODKGCPKEGF.GetPartyType();
                    if (GVar2 != (GameDefine.EPARTY_TYPE.USER))
                    {
                        if ((this.PODKGCPKEGF) != (null))
                        {
                            GVar2 = this.PODKGCPKEGF.GetPartyType();
                            message = string.Concat("Appear BattlePawnState has wrong party type : ", GVar2);
                            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                            return;
                        }
                    }
                    pBVar4 = BattleRule.Instance;
                    if ((pBVar4) != (null))
                    {
                        pBVar4.NotifyAppearEnd_User();
                        return;
                    }
                }
            }
            pSVar3 = Stage.Instance;
            bVar1 = pSVar3.IsBossAppearDirection();
            if (bVar1)
            {
                bVar1 = this.PODKGCPKEGF.GetIsBoss();
                if (bVar1)
                {
                    bVar1 = this.PODKGCPKEGF.GetGuildBossPhaseChanged();
                    if (bVar1)
                    {
                        return;
                    }
                    pBVar4 = BattleRule.Instance;
                    if ((pBVar4) != (null))
                    {
                        pBVar4.NotifyAppearEnd_EnemyBoss();
                        return;
                    }
                }
            }
            pBVar4 = BattleRule.Instance;
            if ((pBVar4) != (null))
            {
                pBVar4.NotifyAppearEnd_Enemy();
                return;
            }
        }
        return;
    }

    public void BeginState(DamageStr OHHLEPDKMCN)
    {
        float fVar1;

        this.MOEOIJJBKLF = true;
        fVar1 = Time.time;
        this.NIGCBKHOECC = fVar1;
        Inlined.FUN_01a25f10(ref this.ECJODJCOKML);
        this.ECJODJCOKML = OHHLEPDKMCN;
        this.PODKGCPKEGF.OnNotifyBeginPawnState(this.HBHJAOIMNMP);
        this.InnerBeginState();
        return;
    }

    public DamageStr GetDamage()
    {
        return this.ECJODJCOKML;
    }

    public void SetDamage(DamageStr OHHLEPDKMCN)
    {
        this.ECJODJCOKML = OHHLEPDKMCN;
        return;
    }

}