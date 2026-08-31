using System;
using System.Collections.Generic;
using System.Threading;

public class LockedQueue<T>
{
    private readonly object KOBFLENCOMD;
    protected List<T> OLKGDAOENPE;

    public LockedQueue()
    {
        object this_00;
        List<T> pLVar1;

        this_00 = new();
        KOBFLENCOMD = this_00;
        pLVar1 = new();
        OLKGDAOENPE = pLVar1;
    }

    internal void Add(T FPFPKMALOOM)
    {
        var local_34 = false;
        var obj = KOBFLENCOMD;
        Monitor.Enter(obj, ref local_34);
        if (OLKGDAOENPE != null)
        {
            OLKGDAOENPE.Add(FPFPKMALOOM);
            if (local_34) Monitor.Exit(obj);
        }
    }

    internal void Clear()
    {
        var local_34 = false;
        var obj = KOBFLENCOMD;
        Monitor.Enter(obj, ref local_34);
        if (OLKGDAOENPE != null)
        {
            OLKGDAOENPE.Clear();
            if (local_34) Monitor.Exit(obj);
        }
    }

    internal T[] Splice()
    {
        var local_34 = false;
        var obj = KOBFLENCOMD;
        Monitor.Enter(obj, ref local_34);
        var uVar1 = OLKGDAOENPE.Count;
        var pOVar2 = new T[uVar1];
        OLKGDAOENPE.CopyTo(pOVar2);
        OLKGDAOENPE.Clear();
        if (local_34) Monitor.Exit(obj);

        return pOVar2;
    }
}