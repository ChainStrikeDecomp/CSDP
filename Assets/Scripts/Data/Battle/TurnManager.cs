using System;
using System.Collections.Generic;
using System.Linq;

public class TurnManager
{
    private List<int> BDMNOLPKPHA;
    private int NBLLHOJGJND;
    private int KFCKIPINCKF;
    private int FIPLPPFNDNF;
    private int AKMJAOJPLIJ;
    private int DAKPBILBPCK;
    private bool ONLDEGNJKFE;
    private bool MKIBPKEFEPK;
    private int GPKFDKBKMOD;
    private GameDefine.EFRIEND_FOE_TYPE IHONCMNPKAG;

    public TurnManager()
    {
        int iVar1;
        List<int> this_00;
        Stage this_01;

        this.DAKPBILBPCK = 0;
        this.NBLLHOJGJND = 0;
        this.KFCKIPINCKF = 0;
        this.FIPLPPFNDNF = 0;
        this.AKMJAOJPLIJ = 0;
        this_00 = new();
        this.BDMNOLPKPHA = this_00;
        this.IHONCMNPKAG = 0;
        this_01 = Stage.Instance;
        iVar1 = this_01.GetCurrentStageLimitTurnCount();
        this.GPKFDKBKMOD = iVar1;
    }

    public void OnDestroy()
    {
        this.BDMNOLPKPHA.Clear();
        this.BDMNOLPKPHA = null;
        return;
    }

    public int GetCurrentRoundLimitTurnCount()
    {
        return this.GPKFDKBKMOD;
    }

    public int GetCurrentTurnPartyUID()
    {
        return this.NBLLHOJGJND;
    }

    public int GetUserCurrentSpendTurnCount()
    {
        return this.FIPLPPFNDNF;
    }

}