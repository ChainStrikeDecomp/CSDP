using System;
using System.Threading;

public class LockedBuffer
{
    private readonly object KOBFLENCOMD;
    protected byte[] LKFJPOGCILE;
    protected int EEMPANPDDMP;
    protected int IKGFHDLFDGK;

    public LockedBuffer(int FLFBNIHPCHF = 4194304)
    {
        object this_00;
        byte[] pBVar1;
        this_00 = new();
        this.KOBFLENCOMD = this_00;
        pBVar1 = new byte[0x400000];
        this.LKFJPOGCILE = pBVar1;
        this.Init(FLFBNIHPCHF);
    }

    public int Init(int FLFBNIHPCHF)
    {
        int iVar1;
        byte[] pBVar2;
        object obj;
        bool local_34;

        obj = this.KOBFLENCOMD;
        local_34 = false;
        Monitor.Enter(obj, ref local_34);
        this.IKGFHDLFDGK = FLFBNIHPCHF;
        pBVar2 = new byte[FLFBNIHPCHF];
        iVar1 = this.IKGFHDLFDGK;
        this.LKFJPOGCILE = pBVar2;
        if ((local_34) != (false))
        {
            Monitor.Exit(obj);
        }
        return iVar1;
    }

    public void Clear()
    {
        bool abStack_24 = false;
        Monitor.Enter(KOBFLENCOMD, ref abStack_24);
        EEMPANPDDMP = 0;
        if (abStack_24)
        {
            Monitor.Exit(KOBFLENCOMD);
        }
    }

}