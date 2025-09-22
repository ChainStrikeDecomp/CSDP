using System.Collections.Generic;
using System;

public class BattleController : UnityEngine.Object
{
    private bool MOEOIJJBKLF;
    private BattleParty NJOPLFPJECE;
    private int MJEODAJLKPB;
    public EControlType HFHOBOHMKPC;
    private EControlType BHFAOMOJMAL;
    private bool OFPKHAJNOEC;
    private WeakReference BHPPNFIDFFP;
    private bool HEGHLEEMPPK;
    private Dictionary<EControlType, InputAction> JNOFPEBKJHB;
    public GameDefine.EBATTLE_CONTROLLER_SELECT_TYPE DPCAGCLAIDP;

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

    public void HideNotUserPawnInfo()
    {
        bool bVar1;
        Stage this_00;
        GameInfo this_01;
        UI_Battle pUVar2;

        this_00 = Stage.Instance;
        this_00.HideAttackRange(false);
        this_01 = GameInfo.Instance;
        bVar1 = this_01.IsAutoBattle;
        if (bVar1)
        {
            return;
        }
        pUVar2 = UI_Battle.Instance;
        pUVar2.OffEnemyInfo();
        pUVar2 = UI_Battle.Instance;
        pUVar2.OffPlayerInfo();
        return;
    }

}