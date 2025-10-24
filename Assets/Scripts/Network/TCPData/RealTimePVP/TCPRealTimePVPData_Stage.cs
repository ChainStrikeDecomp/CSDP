using static GameDefine;
using System.Collections.Generic;

public class TCPRealTimePVPData_Stage : TCPRealTimePVPData
{
    public TCPRealTimePVPData_Stage() : base() 
    {
        GameInfo pGVar1;
        Dictionary<string, object> pDVar3;
        StageStr GStack_1d0;
        ChapterStr GStack_d8;
        int iStack_48;
        int iStack_44;

        this.KPHMNHJPJKM = 200;
        pDVar3 = this.KNEBDOMGANF;
        pDVar3["type"] = TCPRealTimePVPClient.Stage;
        pDVar3 = this.KNEBDOMGANF;
        pGVar1 = GameInfo.Instance;
        GStack_d8 = pGVar1.CurrentChapter;
        iStack_44 = GStack_d8.mID;
        pDVar3["chapterID"] = iStack_44;
        pDVar3 = this.KNEBDOMGANF;
        pGVar1 = GameInfo.Instance;
        GStack_1d0 = pGVar1.CurrentStage;
        iStack_48 = GStack_1d0.mID;
        pDVar3["stageID"] = iStack_48;
        return;
    }
}