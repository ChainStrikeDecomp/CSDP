using System.Collections.Generic;
using static GameDefine;
using System.Linq;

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
}