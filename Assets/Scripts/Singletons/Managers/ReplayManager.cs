using static GameDefine;
using System.Collections.Generic;
using System;

public class ReplayManager : SingletonT<ReplayManager>
{
    protected byte[] NPCKOKDABMB;
    protected int FBOLKABCJGF;
    private Dictionary<int, Dictionary<int, List<GameDefine.JoinBattleCharacterStr>>> FIAHDCHDHKO;
    private Dictionary<int, Dictionary<int, List<GameDefine.JoinBattleCharacterStr>>> BJNEEKCNFGB;
    private bool CPGCGFDPFIL;

    public ReplayManager()
    {
        byte[] pBVar1;
        Dictionary<int, Dictionary<int, List<JoinBattleCharacterStr>>> pDVar2;
        pBVar1 = new byte[0x400000];
        this.NPCKOKDABMB = pBVar1;
        pDVar2 = new();
        this.FIAHDCHDHKO = pDVar2;
        pDVar2 = new();
        this.BJNEEKCNFGB = pDVar2;
        return;
    }

    internal void AddReplayBuffer(TCPRealTimePVPData EHHJDBDGCDJ)
    {
        throw new NotImplementedException();
    }

    internal byte[] GetReplayData()
    {
        byte[] dst;
        dst = new byte[FBOLKABCJGF];
        Buffer.BlockCopy(NPCKOKDABMB, 0, dst, 0, dst.Length);
        return dst;
    }
}