using static GameDefine;
using System.Collections.Generic;
using System;
using UnityEngine;
using System.IO;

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
        bool bVar1;
        byte[] src;
        bVar1 = EditorGameOption.IsReplayMode;
        if (!(bVar1))
        {
            src = EHHJDBDGCDJ.GetSendData(null, true);
            Buffer.BlockCopy(src, 0, this.NPCKOKDABMB, this.FBOLKABCJGF, src.Length);
            this.FBOLKABCJGF = (this.FBOLKABCJGF) + (src.Length);
        }
        return;
    }

    internal byte[] GetReplayData()
    {
        byte[] dst;
        dst = new byte[FBOLKABCJGF];
        Buffer.BlockCopy(NPCKOKDABMB, 0, dst, 0, dst.Length);
        return dst;
    }

    public void InitReplay()
    {
        bool bVar1;
        GameDefine.ESTAGE_TYPE GVar2;
        int iVar3;
        TCPRealTimePVPData this_00;
        GameInfo this_01;
        ReplayManager pRVar4;
        RandomClass pPVar5;
        TCPRealTimePVPData pTVar6;
        RealTimePvPManager pAVar7;
        System.Random plVar8;
        RandomClass this_02;
        bool uVar9;
        Dictionary<int, List<JoinBattleCharacterStr>> pDVar11;
        List<JoinBattleCharacterStr> pLVar12;

        bVar1 = EditorGameOption.IsReplayMode;
        if (bVar1)
        {
            return;
        }
        this.FBOLKABCJGF = 0;
        this_00 = new TCPRealTimePVPData_Stage();
        this.AddReplayBuffer(this_00);
        this_01 = GameInfo.Instance;
        GVar2 = this_01.GetStageType();
        if (GVar2 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
        {
            pRVar4 = ReplayManager.Instance;
            pPVar5 = RandomClass.Instance;
            iVar3 = pPVar5.INJKMNLFELG;
            pTVar6 = new TCPRealTimePVPData_RandomSeed(iVar3);
            pRVar4.AddReplayBuffer(pTVar6);
            pAVar7 = RealTimePvPManager.Instance;
            if ((pAVar7.POLIMJIFNIF) != RealTimePvPManager.ETURN_ORDER.FIRST)
            {
                goto LAB_017f2598;
            }
            pRVar4 = ReplayManager.Instance;
            pTVar6 = new TCPRealTimePVPData_SetFirstTurn();
        }
        else
        {
            pPVar5 = RandomClass.Instance;
            plVar8 = pPVar5.EKPHGOBFGHH;
            iVar3 = plVar8.Next(0, 0x7fffffff);
            this_02 = RandomClass.Instance;
            this_02.SetRandomSeed_Battle(iVar3);
            pRVar4 = ReplayManager.Instance;
            pTVar6 = new TCPRealTimePVPData_RandomSeed(iVar3);
        }
        pRVar4.AddReplayBuffer(pTVar6);
    LAB_017f2598:
        var auStack_138 = this.FIAHDCHDHKO.GetEnumerator();
        var pDStack_90 = auStack_138;
        uVar9 = pDStack_90.MoveNext();
        while (uVar9)
        {
            var auVar14 = pDStack_90.Current;
            var auStack_d0 = auVar14;
            var pDVar10 = auStack_d0.Value;
            var auStack_138_1 = pDVar10.GetEnumerator();
            var pDStack_c0 = auStack_138_1;
            while (true)
            {
                uVar9 = pDStack_c0.MoveNext();
                if (!uVar9)
                {
                    break;
                }
                var auVar14_1 = pDStack_c0.Current;
                var auStack_e0 = auVar14_1;
                pLVar12 = auStack_e0.Value;
                pLVar12.Clear();
            }
            auVar14 = pDStack_90.Current;
            auStack_d0 = auVar14;
            pDVar11 = auStack_d0.Value;
            pDVar11.Clear();
            uVar9 = pDStack_90.MoveNext();
        }
        this.FIAHDCHDHKO.Clear();
        auStack_138 = this.BJNEEKCNFGB.GetEnumerator();
        pDStack_90 = auStack_138;
        uVar9 = pDStack_90.MoveNext();
        while (uVar9)
        {
            var auVar14 = pDStack_90.Current;
            var auStack_d0 = auVar14;
            var pDVar10 = auStack_d0.Value;
            var auStack_138_1 = pDVar10.GetEnumerator();
            var pDStack_110 = auStack_138_1;
            while (true)
            {
                uVar9 = pDStack_110.MoveNext();
                if (!uVar9)
                {
                    break;
                }
                var auVar14_1 = pDStack_110.Current;
                var auStack_e0 = auVar14_1;
                pLVar12 = auStack_e0.Value;
                pLVar12.Clear();
            }
            auVar14 = pDStack_90.Current;
            auStack_d0 = auVar14;
            pDVar11 = auStack_d0.Value;
            pDVar11.Clear();
            uVar9 = pDStack_90.MoveNext();
        }
        if ((this.BJNEEKCNFGB) != (null))
        {
            this.BJNEEKCNFGB.Clear();
            return;
        }
    }

    internal Dictionary<int, List<JoinBattleCharacterStr>> GetBattleJoinCharacterInfo(bool EDKAPBPKMJD, int NMAOPELFPDP)
    {
        throw new NotImplementedException();
    }

    public bool GetBattleContinue()
    {
        return this.CPGCGFDPFIL;
    }

    public void ResetBattleContinue()
    {
        this.CPGCGFDPFIL = false;
        return;
    }

    public void StartReplayMode()
    {
        bool bVar1;
        string pSVar2;
        UnityEngine.Object this_00;
        string message;
        RealTimePvPManager this_01;
        byte[] DJAGLOHJFKI;

        pSVar2 = Application.dataPath;
        this_00 = EditorGameOption.ReplayFile;
        pSVar2 = UtilityClass.StrFormat("{0}/Replay/{1}.txt", pSVar2, this_00.name);
        bVar1 = File.Exists(pSVar2);
        if (!(bVar1))
        {
            message = UtilityClass.StrFormat("í?´ë?¹ ê²½ë¡?ì?? ë¦¬í??ë ?ì?´ í??ì?¼ì?´ ì??ì?µë??ë?¤.({0})", pSVar2);
            LogClass.DebugLogError(message, null);
        }
        this_01 = RealTimePvPManager.Instance;
        DJAGLOHJFKI = File.ReadAllBytes(pSVar2);
        this_01.DebugReplayRealTimePvP(DJAGLOHJFKI);
        return;
    }
}