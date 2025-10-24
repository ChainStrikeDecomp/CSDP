using System;
using System.Collections.Generic;
using UnityEngine;

public static class BaseUtil
{
    public static ComparerVector2 comparerVector2;

    static BaseUtil()
    {
        comparerVector2 = new();
    }

    public class ComparerVector2 : IEqualityComparer<Vector2>
    {
        public bool Equals(Vector2 LGMPNDOONNL, Vector2 OAFDACCHLCL)
        {
            if (Inlined.CompareFloat(LGMPNDOONNL.x, OAFDACCHLCL.x))
            {
                return Inlined.CompareFloat(LGMPNDOONNL.y, OAFDACCHLCL.y);
            }
            return false;
        }

        public int GetHashCode(Vector2 obj)
        {
            var uVar1 = Inlined.FUN_012083ac(obj.x);
            var iVar2 = Inlined.FUN_012083ac(obj.y);

            return uVar1 ^ iVar2 << 2;
        }
    }
}