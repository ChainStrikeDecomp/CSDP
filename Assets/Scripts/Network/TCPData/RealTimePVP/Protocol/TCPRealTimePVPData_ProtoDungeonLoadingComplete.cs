using Google.Protobuf;
using System.Text;

public class TCPRealTimePVPData_ProtoDungeonLoadingComplete : TCPRealTimePVPData
{
    public TCPRealTimePVPData_ProtoDungeonLoadingComplete() : base()
    {
        ProtoDungeonLoadingCompleteReq this_00;
        Encoding pEVar1;
        byte[] pBVar4;

        this_00 = new();
        pEVar1 = Encoding.UTF8;
        pBVar4 = pEVar1.GetBytes(this_00.GetType().Name);
        this.DCGFODHMECI.mName = pBVar4;
        pBVar4 = this_00.ToByteArray();
        this.DCGFODHMECI.mData = pBVar4;
        return;
    }
}