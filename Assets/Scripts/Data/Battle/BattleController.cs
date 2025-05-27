using System.Collections.Generic;
using System;

public class BattleController : UnityEngine.Object
{
    private bool MOEOIJJBKLF;
    private BattleParty NJOPLFPJECE;
    private int MJEODAJLKPB;
    private EControlType HFHOBOHMKPC;
    private EControlType BHFAOMOJMAL;
    private bool OFPKHAJNOEC;
    private WeakReference BHPPNFIDFFP;
    private bool HEGHLEEMPPK;
    private Dictionary<EControlType, InputAction> JNOFPEBKJHB;
    private GameDefine.EBATTLE_CONTROLLER_SELECT_TYPE DPCAGCLAIDP;

    public enum EControlType
    {
        NONE = 0,
        PLAYER = 1,
        AI = 2,
        NETWORK = 3
    }

    public BattleController(BattleParty CHOMGPMDJAN)
    {
        WeakReference this_00;
        this.MOEOIJJBKLF = false;
        this.DPCAGCLAIDP = 0;
        this.HEGHLEEMPPK = false;
        (this.HFHOBOHMKPC) = EControlType.NONE;
        this.NJOPLFPJECE = CHOMGPMDJAN;
        this.MJEODAJLKPB = 0;
        this.HFHOBOHMKPC = 0;
        this_00 = new(this);
        this.BHPPNFIDFFP = this_00;
        this.CreateControlAction();
    }

    private void CreateControlAction()
    {
        throw new NotImplementedException();
    }
}