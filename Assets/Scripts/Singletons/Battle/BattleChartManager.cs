using System.Collections.Generic;
using System.Linq;
using static GameDefine;

public class BattleChartManager : MonoSingletonT<BattleChartManager>
{
    private Dictionary<int, GameDefine.BattleChartStr> DPIBMGHGFBN;
    private Dictionary<int, GameDefine.BattleChartStr> CHBPLMFIMBE;

    public new void OnDestroy()
    {
        if ((this.DPIBMGHGFBN) != (null))
        {
            this.DPIBMGHGFBN.Clear();
            this.DPIBMGHGFBN = null;
        }
        if ((this.CHBPLMFIMBE) != (null))
        {
            this.CHBPLMFIMBE.Clear();
            this.CHBPLMFIMBE = null;
        }
        return;
    }

    public void Init()
    {
        int iVar1;
        int key;
        BattlePartyManager pAVar2;
        BattlePawn this_00;
        BattleParty this_01;
        int IDMNGAEOCBB;
        Dictionary<int, BattleChartStr> this_02;
        GameDefine.BattleChartStr GStack_80;

        pAVar2 = BattlePartyManager.Instance;
        this_01 = pAVar2.HJLFDPCPHNE;
        iVar1 = this_01.GetMemberCount(true, true);
        if ((0) < (iVar1))
        {
            IDMNGAEOCBB = 0;
            do
            {
                this_00 = this_01.GetMemberByIndex(IDMNGAEOCBB, true, true);
                this_02 = this.DPIBMGHGFBN;
                key = this_00.GetUID();
                GStack_80 = new();
                this_02.Add(key, GStack_80);
                IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
            } while ((iVar1) != (IDMNGAEOCBB));
        }
        return;
    }

    public BattleChartManager()
    {
        Dictionary<int, BattleChartStr> pDVar1;

        pDVar1 = new();
        this.DPIBMGHGFBN = pDVar1;
        pDVar1 = new();
        this.CHBPLMFIMBE = pDVar1;
        return;
    }

    public BattleChartStr GetBattleChartEnemyStr(int BHKMHKJDJBJ)
    {
        bool bVar1;
        bVar1 = this.CHBPLMFIMBE.ContainsKey(BHKMHKJDJBJ);
        if (!(bVar1))
        {
            return new();
        }
        return this.CHBPLMFIMBE[BHKMHKJDJBJ];
    }

}