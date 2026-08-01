using System;
using UnityEngine;

public class InputAction
{
    protected bool MOEOIJJBKLF;
    protected BattleParty NJOPLFPJECE;
    protected bool PAJNMPMGOBP;
    protected BattleController OLLHKJLKODJ;
    protected SelectPawn PLDPPIGJODA;
    protected SelectTile NJMGCBOLEBG;
    protected SelectSkill JGJJIKHGANO;
    protected ResetSelectPawn MIDBBBBGGGH;

    public delegate void SelectPawn(int LAGADCPBHJG);
    public delegate void SelectTile(Vector2 IMPDMNPAFLN);
    public delegate bool SelectSkill(int CGJMPPHBDIJ, bool HNNIELBALEA);
    public delegate void ResetSelectPawn();

    public InputAction(SelectPawn EEJBECMIJMG, SelectTile FKEOMPIALEC, SelectSkill KFLOCGBEAAP, ResetSelectPawn EJHEMOBEMIP, BattleParty CHOMGPMDJAN, BattleController OEDLHPAFDHG)
    {
        this.MOEOIJJBKLF = false;
        this.PAJNMPMGOBP = false;
        this.NJOPLFPJECE = CHOMGPMDJAN;
        this.OLLHKJLKODJ = OEDLHPAFDHG;
        this.PLDPPIGJODA = EEJBECMIJMG;
        this.NJMGCBOLEBG = FKEOMPIALEC;
        this.JGJJIKHGANO = KFLOCGBEAAP;
        this.MIDBBBBGGGH = EJHEMOBEMIP;
    }

    public void EnableInput(bool ODOJNLPPDAK)
    {
        this.PAJNMPMGOBP = true;
        this.InnerEnableInput(ODOJNLPPDAK);
        return;
    }

    public void TickActionUnConditional()
    {
        this.InnerTickActionUnConditional();
        return;
    }

    public void TickAction()
    {
        if ((this.MOEOIJJBKLF) != (false))
        {
            this.InnerTickAction();
            return;
        }
        return;
    }

    public virtual void InnerEnableInput(bool ODOJNLPPDAK)
    {
        return;
    }

    public virtual void InnerBeginAction()
    {
        return;
    }

    public virtual void InnerEndAction()
    {
        return;
    }

    public virtual void InnerTickAction()
    {
        return;
    }

    public virtual void InnerTickActionUnConditional()
    {
        return;
    }

    public virtual void InnerDisableInput()
    {
        return;
    }

    public virtual void InnerNotifyPrepareRound()
    {
        return;
    }

    public virtual void InnerSetForceClickTilePosForTutorial(Vector2 ILFONPCPNGD)
    {
        return;
    }

    public virtual void SetPriorityTargetAuto_ByTargetAIOption()
    {
        throw new NotImplementedException();
    }

    public void SetForceClickTilePosForTutorial(Vector2 ILFONPCPNGD)
    {
        this.InnerSetForceClickTilePosForTutorial(ILFONPCPNGD);
        return;
    }

    public void NotifyPrepareRound()
    {
        this.InnerNotifyPrepareRound();
        return;
    }

    public void DisableInput()
    {
        this.PAJNMPMGOBP = false;
        this.InnerDisableInput();
        return;
    }

    public void BeginAction()
    {
        this.MOEOIJJBKLF = true;
        this.InnerBeginAction();
        return;
    }

    public void EndAction()
    {
        MOEOIJJBKLF = false;
        InnerEndAction();
    }

    public void SetActive(bool KFANMCOGEGM)
    {
        this.MOEOIJJBKLF = KFANMCOGEGM;
        return;
    }
}