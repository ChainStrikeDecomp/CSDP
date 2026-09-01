using System.Collections.Generic;
using static GameDefine;
using System.Linq;
using UnityEngine;

public class WaveManager : SingletonT<WaveManager>
{
    private List<int> GDGMOGGEAOJ;
    private List<WaveEnemyInfo> DFOPKINBCBK;
    private List<GameDefine.WaveTableStr> LJCPOOIKIJP;
    private int EPOAGGCEHHO;
    private int NPDAOHMAILO;
    private int HANOJGKIIBD;
    private const int MDIPJBHFFHP = 100;

    public class WaveEnemyInfo
    {
        public int mUID;
        public bool mIsSelected;
    }

    public void Init()
    {
        int iVar1;
        int iVar2;
        TableManager pTVar3;
        GameInfo pGVar4;
        List<WaveEnemyInfo> this_00;
        List<WaveTableStr> this_01;
        int index;
        WaveTableStr GStack_290;
        StageStr GStack_240;
        StageStr auStack_148;

        pTVar3 = TableManager.Instance;
        pGVar4 = GameInfo.Instance;
        auStack_148 = pGVar4.CurrentStage;
        GStack_240 = auStack_148;
        pTVar3.SetPlacementTableForWave(GStack_240);
        if ((this.DFOPKINBCBK) == (null))
        {
            this_00 = new();
            this.DFOPKINBCBK = this_00;
        }
        this.GDGMOGGEAOJ.Clear();
        this.DFOPKINBCBK.Clear();
        pTVar3 = TableManager.Instance;
        pGVar4 = GameInfo.Instance;
        auStack_148 = pGVar4.CurrentStage;
        this_01 = pTVar3.GetWaveTable(auStack_148.mWaveID);
        this.LJCPOOIKIJP = this_01;
        GStack_290 = this_01[0];
        this.NPDAOHMAILO = 0;
        this.HANOJGKIIBD = 0;
        index = 0;
        this.EPOAGGCEHHO = GStack_290.mTotalWave;
        while (true)
        {
            iVar2 = this.LJCPOOIKIJP.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            iVar1 = this.NPDAOHMAILO;
            var auStack_148_wv = this.LJCPOOIKIJP[index];
            if ((iVar1) < (auStack_148_wv.mWaveCount))
            {
                auStack_148_wv = this.LJCPOOIKIJP[index];
                this.NPDAOHMAILO = auStack_148_wv.mWaveCount;
            }
            if ((this.LJCPOOIKIJP) == (null))
            {
                break;
            }
            auStack_148_wv = this.LJCPOOIKIJP[index];
            if ((auStack_148_wv.mWaveCount) == (1))
            {
                auStack_148_wv = this.LJCPOOIKIJP[index];
                if ((auStack_148_wv.mIsAppear) != (false))
                {
                    this.HANOJGKIIBD = (this.HANOJGKIIBD) + (1);
                }
            }
            index = (index) + (1);
        }
    }

    public WaveManager()
    {
        List<int> this_00;
        List<WaveEnemyInfo> this_01;

        this_00 = new();
        this.GDGMOGGEAOJ = this_00;
        this_01 = new();
        this.DFOPKINBCBK = this_01;
        return;
    }

    public void NotifyPrepareRound(BattleParty GPHGFFEOMMD)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        Stage pSVar4;
        BattlePartyManager pBVar5;
        BattleParty this_00;
        List<int> pLVar6;
        RandomClass this_01;
        WaveEnemyInfo pDVar7;
        BattlePawn pBVar8;
        List<WaveEnemyInfo> this_02;
        int iVar9;
        int iVar10;
        int iVar11;
        List<WaveEnemyInfo> this_03;
        List<WaveTableStr> this_04;
        List<WaveEnemyInfo> ppLVar12;
        WaveTableStr GStack_100;
        WaveTableStr GStack_b0;

        GStack_b0 = new();
        pSVar4 = Stage.Instance;
        bVar1 = pSVar4.IsFirstDungeonEnter();
        if (bVar1)
        {
            this.GDGMOGGEAOJ.Clear();
            pBVar5 = BattlePartyManager.Instance;
            this_00 = pBVar5.GetUserParty();
            iVar9 = 0;
            while (true)
            {
                iVar2 = this_00.GetMemberCount(true, true);
                if ((iVar2) <= (iVar9))
                {
                    break;
                }
                pBVar8 = this_00.GetMemberByIndex(iVar9, true, true);
                pLVar6 = this.GDGMOGGEAOJ;
                iVar2 = pBVar8.GetServerUID();
                bVar1 = pLVar6.Contains(iVar2);
                if (!(bVar1))
                {
                    pLVar6 = this.GDGMOGGEAOJ;
                    iVar2 = pBVar8.GetServerUID();
                    pLVar6.Add(iVar2);
                }
                iVar9 = (iVar9) + (1);
            }
            this_02 = this.DFOPKINBCBK;
            this_02.Clear();
            iVar9 = 0;
            while (true)
            {
                iVar2 = GPHGFFEOMMD.GetMemberCount(true, true);
                if ((iVar2) <= (iVar9))
                {
                    break;
                }
                pDVar7 = new();
                pBVar8 = GPHGFFEOMMD.GetMemberByIndex(iVar9, true, true);
                iVar2 = pBVar8.GetUID();
                pDVar7.mUID = iVar2;
                pDVar7.mIsSelected = false;
                this_03 = this.DFOPKINBCBK;
                this_03.Add(pDVar7);
                pBVar5 = BattlePartyManager.Instance;
                pBVar8 = pBVar5.GetPawnByUID(pDVar7.mUID, true);
                pBVar8.NormalSkillListBackUpForWave();
                iVar9 = (iVar9) + (1);
            }
        }
        ppLVar12 = this.DFOPKINBCBK;
        iVar9 = 0;
        while (true)
        {
            iVar2 = ppLVar12.Count;
            if ((iVar2) <= (iVar9))
            {
                break;
            }
            pDVar7 = ppLVar12[iVar9];
            iVar9 = (iVar9) + (1);
            pDVar7.mIsSelected = false;
        }
        pSVar4 = Stage.Instance;
        iVar2 = pSVar4.CurrentWaveIndex;
        iVar9 = this.NPDAOHMAILO;
        iVar11 = 0;
        if ((iVar9) != (0))
        {
            iVar11 = (iVar2) / (iVar9);
        }
        pLVar6 = new();
        iVar10 = 0;
        while (true)
        {
            iVar3 = this.LJCPOOIKIJP.Count;
            if ((iVar3) <= (iVar10))
            {
                break;
            }
            GStack_100 = this.LJCPOOIKIJP[iVar10];
            if ((GStack_100.mIsAppear) != (false))
            {
                GStack_100 = this.LJCPOOIKIJP[iVar10];
                if ((GStack_100.mWaveCount) == (((iVar2) - ((iVar11) * (iVar9))) + (1)))
                {
                    pLVar6.Add(iVar10);
                }
            }
            iVar10 = (iVar10) + (1);
        }
        while (true)
        {
            iVar2 = pLVar6.Count;
            if ((iVar2) < (0x65))
            {
                break;
            }
            this_01 = RandomClass.Instance;
            iVar2 = pLVar6.Count;
            iVar2 = this_01.Random_BaseInt(0, iVar2, false);
            pLVar6.RemoveAt(iVar2);
        }
        GPHGFFEOMMD.InitMemberList();
        iVar9 = 0;
        do
        {
            iVar2 = pLVar6.Count;
            if ((iVar2) <= (iVar9))
            {
                return;
            }
            iVar11 = 0;
            do
            {
                iVar2 = ppLVar12.Count;
                if ((iVar2) <= (iVar11))
                {
                    goto LAB_018fb118;
                }
                pDVar7 = ppLVar12[iVar11];
                if (pDVar7.mIsSelected == false)
                {
                    this_04 = this.LJCPOOIKIJP;
                    iVar2 = pLVar6[iVar9];
                    GStack_100 = this_04[iVar2];
                    GStack_b0 = GStack_100;
                    pBVar5 = BattlePartyManager.Instance;
                    pBVar8 = pBVar5.GetPawnByUID(pDVar7.mUID, true);
                    iVar10 = GStack_b0.mCharacterID;
                    iVar2 = pBVar8.GetCharacterTableID();
                    if ((iVar10) == (iVar2))
                    {
                        break;
                    }
                }
                iVar11 = (iVar11) + (1);
            } while (true);
            pDVar7.mIsSelected = true;
            iVar2 = pBVar8.GetUID();
            GPHGFFEOMMD.AddMember(iVar2, true);
            pBVar8.ResetWaveBattlePawn(ref GStack_b0);
        LAB_018fb118:
            iVar9 = (iVar9) + (1);
        } while (true);
    }

    public int GetCurrentRepeatWaveCount()
    {
        int iVar1;
        int iVar2;
        int iVar3;
        Stage this_00;

        this_00 = Stage.Instance;
        iVar3 = this_00.CurrentWaveIndex;
        iVar1 = this.NPDAOHMAILO;
        iVar2 = 0;
        if ((iVar1) != (0))
        {
            iVar2 = (iVar3) / (iVar1);
        }
        iVar3 = Mathf.FloorToInt(iVar2);
        return iVar3;
    }

    public int GetTotalWaveCount()
    {
        return this.EPOAGGCEHHO;
    }

    public List<int> GetUserCharServerUIDList()
    {
        return this.GDGMOGGEAOJ;
    }

    public int GetAppearBattlePawnCount()
    {
        return this.HANOJGKIIBD;
    }
}