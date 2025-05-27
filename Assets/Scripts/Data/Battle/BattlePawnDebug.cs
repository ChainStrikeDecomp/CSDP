using System.Collections.Generic;
using System;
using UnityEngine;
using System.Linq;

public class BattlePawnDebug : MonoBehaviour
{
    public BattlePawn mOwner;
    public List<PawnStateInfo> mStateList;
    public GameDefine.EBATTLE_PAWN_STATE mCurState;
    public bool mLog;
    public GameDefine.EBATTLE_PAWN_STATE mBreakState;
    public GameDefine.EBATTLE_PAWN_STATE mBreakPrevState;
    public bool breakAllState;
    public int logDamage;

    [Serializable]
    public struct PawnStateInfo
    {
        public GameDefine.EBATTLE_PAWN_STATE state;
        public int frame;
    }

    public BattlePawnDebug()
    {
        List<PawnStateInfo> this_00;

        this_00 = new();
        this.mStateList = this_00;
    }
}