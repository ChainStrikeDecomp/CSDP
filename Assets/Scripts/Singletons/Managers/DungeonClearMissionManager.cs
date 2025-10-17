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
}