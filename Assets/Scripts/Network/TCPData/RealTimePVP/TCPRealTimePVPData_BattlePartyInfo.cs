using System.Collections.Generic;
using static UPResourceManager;
using System.Linq;
using static GameDefine;
using UnityEngine;

public class TCPRealTimePVPData_BattlePartyInfo : TCPRealTimePVPData
{
    public TCPRealTimePVPData_BattlePartyInfo(Dictionary<int, List<GameDefine.JoinBattleCharacterStr>> AALPLANCKGO, bool EDKAPBPKMJD, int NMAOPELFPDP) : base()
    {
        string key;
        List<object> pUVar1;
        bool uVar2;
        Dictionary<string, object> this_00;
        object pUVar3;
        Dictionary<string, object> pDVar4;
        JoinBattleCharacterListForReplayStr local_a8;

        this.KPHMNHJPJKM = 200;
        pDVar4 = this.KNEBDOMGANF;
        pDVar4["type"] = TCPRealTimePVPClient.BattlePartyInfo;
        key = "isUser";
        pDVar4 = this.KNEBDOMGANF;
        pDVar4[key] = EDKAPBPKMJD;
        pDVar4 = this.KNEBDOMGANF;
        pDVar4["round"] = NMAOPELFPDP;
        pUVar1 = new();
        var local_88 = AALPLANCKGO.GetEnumerator();
        uVar2 = local_88.MoveNext();
        while (true)
        {
            if (!uVar2)
            {
                this.KNEBDOMGANF["deck_info"] = pUVar1;
                return;
            }
            this_00 = new();
            var auVar5 = local_88.Current;
            var local_98 = auVar5;
            var uVar2_i = local_98.Value;
            auVar5 = local_88.Current;
            local_98 = auVar5;
            var local_9c = local_98.Key;
            this_00.Add("key", local_9c);
            local_a8.mJoinBattleCharacterList = uVar2_i;
            pUVar3 = JsonUtility.ToJson(local_a8);
            if ((this_00) == (null))
            {
                break;
            }
            this_00.Add("value", pUVar3);
            pUVar1.Add(this_00);
            uVar2 = local_88.MoveNext();
        }
    }
}