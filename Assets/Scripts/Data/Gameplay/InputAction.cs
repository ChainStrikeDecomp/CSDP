using System;
using UnityEngine;

public class InputAction : UnityEngine.Object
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

    public virtual void InnerEnableInput(bool ODOJNLPPDAK)
    {
        return;
    }

    internal void SetPriorityTargetAuto_ByTargetAIOption()
    {
        throw new NotImplementedException();
    }
}