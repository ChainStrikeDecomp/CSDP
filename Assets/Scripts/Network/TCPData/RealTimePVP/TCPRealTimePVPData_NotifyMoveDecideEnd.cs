using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class TCPRealTimePVPData_NotifyMoveDecideEnd : TCPRealTimePVPData
{
    public TCPRealTimePVPData_NotifyMoveDecideEnd(int BFPEBJEGJGM, int GIEFNOMKNBA, Vector2 ADHOAFACOOF) : base()
    {
        EPARTY_TYPE GVar1;
        RealTimePvPManager this_00;
        BattlePartyManager this_01;
        BattleParty this_02;
        TableManager this_03;
        Dictionary<string, object> pDVar4;
        float fVar5;
        float fVar6;
        MapTableStr GStack_f0;
        MapTableStr local_a8;

        fVar6 = ADHOAFACOOF.y;
        fVar5 = ADHOAFACOOF.x;
        this.KPHMNHJPJKM = 200;
        pDVar4 = this.KNEBDOMGANF;
        pDVar4["type"] = TCPRealTimePVPClient.NotifyMoveDecideEnd;
        pDVar4 = this.KNEBDOMGANF;
        this_00 = RealTimePvPManager.Instance;
        pDVar4["BC"] = this_00.GetBattleCommandIndex();
        pDVar4 = this.KNEBDOMGANF;
        pDVar4["PTU"] = BFPEBJEGJGM;
        pDVar4 = this.KNEBDOMGANF;
        pDVar4["PNU"] = GIEFNOMKNBA;
        this_01 = BattlePartyManager.Instance;
        this_02 = this_01.GetPartyByUID(BFPEBJEGJGM);
        GVar1 = this_02.GetPartyType();
        if (GVar1 != (GameDefine.EPARTY_TYPE.USER))
        {
            GVar1 = this_02.GetPartyType();
            if ((((0.0f) <= (fVar6)) && ((0.0f) <= (fVar5))) && (GVar1 != (GameDefine.EPARTY_TYPE.USER_FRIEND)))
            {
                this_03 = TableManager.Instance;
                local_a8 = this_03.GetMapTableByRound(0);
                GStack_f0 = local_a8;
                // TODO: this is WRONG, it returns a vector
                BattleUtility.GetReversePosition(ADHOAFACOOF, GStack_f0);
            }
        }
        pDVar4 = this.KNEBDOMGANF;
        pDVar4["tileX"] = (int) fVar5;
        pDVar4 = this.KNEBDOMGANF;
        pDVar4["tileY"] = (int) fVar6;
        return;
    }
}