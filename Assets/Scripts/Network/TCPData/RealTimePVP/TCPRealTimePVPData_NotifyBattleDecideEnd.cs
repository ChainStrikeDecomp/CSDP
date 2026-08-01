using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class TCPRealTimePVPData_NotifyBattleDecideEnd : TCPRealTimePVPData
{
    public TCPRealTimePVPData_NotifyBattleDecideEnd(int BFPEBJEGJGM, int GIEFNOMKNBA, int JLGJLONFMIC, int DFGIICMOMHJ, Vector2 ODLFELLHJPK, bool HNNIELBALEA = false, bool LLFDCDGLDOM = false, bool LKAKPABGANC = false) : base()
    {
        string pSVar1;
        EPARTY_TYPE GVar2;
        RealTimePvPManager this_00;
        BattlePartyManager this_01;
        BattleParty this_02;
        TableManager this_03;
        Dictionary<string, object> pDVar5;
        float fVar6;
        float fVar7;
        MapTableStr GStack_110;
        int local_c8;
        int local_80;
        int local_7c;
        int local_78;
        float local_74;

        fVar7 = ODLFELLHJPK.y;
        fVar6 = ODLFELLHJPK.x;
        this.KPHMNHJPJKM = 200;
        pDVar5 = this.KNEBDOMGANF;
        pDVar5["type"] = TCPRealTimePVPClient.NotifyBattleDecideEnd;
        pDVar5 = this.KNEBDOMGANF;
        this_00 = RealTimePvPManager.Instance;
        local_c8 = this_00.GetBattleCommandIndex();
        pDVar5["BC"] = local_c8;
        pDVar5 = this.KNEBDOMGANF;
        local_74 = BFPEBJEGJGM;
        pDVar5["PTU"] = local_74;
        pDVar5 = this.KNEBDOMGANF;
        local_78 = GIEFNOMKNBA;
        pDVar5["PNU"] = local_78;
        pDVar5 = this.KNEBDOMGANF;
        local_7c = JLGJLONFMIC;
        if ((pDVar5) != (null))
        {
            pDVar5["TU"] = local_7c;
            pDVar5 = this.KNEBDOMGANF;
            local_80 = DFGIICMOMHJ;
            pDVar5["AC"] = local_80;
            pSVar1 = "PW";
            pDVar5 = this.KNEBDOMGANF;
            local_c8 = HNNIELBALEA ? 1 : 0;
            pDVar5[pSVar1] = local_c8;
            pSVar1 = "IC";
            pDVar5 = this.KNEBDOMGANF;
            local_c8 = (LLFDCDGLDOM) ? 1 : 0;
            pDVar5[pSVar1] = local_c8;
            pSVar1 = "DR";
            pDVar5 = this.KNEBDOMGANF;
            local_c8 = (LKAKPABGANC) ? 1 : 0;
            if ((pDVar5) != (null))
            {
                pDVar5[pSVar1] = local_c8;
                this_01 = BattlePartyManager.Instance;
                this_02 = this_01.GetPartyByUID(BFPEBJEGJGM);
                GVar2 = this_02.GetPartyType();
                if (GVar2 != (GameDefine.EPARTY_TYPE.USER))
                {
                    GVar2 = this_02.GetPartyType();
                    if ((((0.0) <= (fVar7)) && ((0.0) <= (fVar6))) && (GVar2 != (GameDefine.EPARTY_TYPE.USER_FRIEND)))
                    {
                        this_03 = TableManager.Instance;
                        var local_c8_m = this_03.GetMapTableByRound(0);
                        GStack_110 = local_c8_m;
                        // TODO: this is WRONG, it returns a vector
                        BattleUtility.GetReversePosition(ODLFELLHJPK, GStack_110);
                    }
                }
                pDVar5 = this.KNEBDOMGANF;
                pDVar5["tileX"] = fVar6;
                pDVar5 = this.KNEBDOMGANF;
                if ((pDVar5) != (null))
                {
                    pDVar5["tileY"] = fVar7;
                    return;
                }
            }
        }
    }
}