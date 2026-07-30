using System.Collections.Generic;
using static GameDefine;
using System.Linq;

public class DungeonClearMissionManager : MonoSingletonT<DungeonClearMissionManager>
{
    private GameDefine.DungeonClearMissionTableStr AIJOMDMLLJG;
    private List<GameDefine.InnerDungeonClearMissionTableStr> BDCIKPJIBDN;

    private enum EDUNGEON_CLEAR_RESULT_TYPE
    {
        NONE = 0,
        SUCCESS = 1,
        FAIL = 2
    }

    public void Init()
    {
        Dictionary<int, List<InnerDungeonClearMissionTableStr>> this_00;
        TableManager this_01;
        GameInfo this_02;
        DungeonClearMissionTableStr GVar1;
        StageStr GStack_128;

        this.AIJOMDMLLJG = new();
        this.AIJOMDMLLJG.mClearMissionInfoByRoundDictionary = null;
        this_00 = new();
        this.AIJOMDMLLJG.mClearMissionInfoByRoundDictionary = this_00;
        this_01 = TableManager.Instance;
        this_02 = GameInfo.Instance;
        GStack_128 = this_02.CurrentStage;
        GVar1 = this_01.GetDungeonClearMissionTable(GStack_128.mClearMissionTableID);
        Inlined.FUN_01a261bc(ref AIJOMDMLLJG, GVar1.mTableID, GVar1.mClearMissionInfoByRoundDictionary);
        return;
    }

    public new void OnDestroy()
    {
        Dictionary<int, List<InnerDungeonClearMissionTableStr>> pDVar1;
        bool uVar2;
        List<InnerDungeonClearMissionTableStr> this_00;

        pDVar1 = this.AIJOMDMLLJG.mClearMissionInfoByRoundDictionary;
        if ((pDVar1) != (null))
        {
            var auStack_68 = pDVar1.GetEnumerator();
            uVar2 = auStack_68.MoveNext();
            while (uVar2)
            {
                var auVar3 = auStack_68.Current;
                var auStack_78 = auVar3;
                this_00 = auStack_78.Value;
                this_00.Clear();
                uVar2 = auStack_68.MoveNext();
            }
            pDVar1 = this.AIJOMDMLLJG.mClearMissionInfoByRoundDictionary;
            pDVar1.Clear();
        }
        return;
    }

    public void NotifyPrepareRound(int NIAOLDPKEHA)
    {
        int iVar1;
        List<InnerDungeonClearMissionTableStr> pLVar2;
        GameInfo this_00;
        int index;
        Dictionary<int, List<InnerDungeonClearMissionTableStr>> this_01;
        InnerDungeonClearMissionTableStr local_180;
        InnerDungeonClearMissionTableStr local_160;
        StageStr local_160_stage;

        this_01 = this.AIJOMDMLLJG.mClearMissionInfoByRoundDictionary;
        pLVar2 = this_01[(NIAOLDPKEHA) + (1)];
        this.BDCIKPJIBDN = pLVar2;
        this_00 = GameInfo.Instance;
        local_160_stage = this_00.CurrentStage;
        if (local_160_stage.mBattle_mode == ESTAGE_BATTLE_TYPE.WAVE)
        {
            index = 0;
            while (true)
            {
                iVar1 = this.BDCIKPJIBDN.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                local_180 = this.BDCIKPJIBDN[index];
                local_160 = local_180;
                local_160.mIsClear = false;
                this.BDCIKPJIBDN[index] = local_160;
                index = (index) + (1);
            }
        }
        return;
    }

}