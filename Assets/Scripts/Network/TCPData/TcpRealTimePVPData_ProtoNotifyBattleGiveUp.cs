using System.Text;

public class TcpRealTimePVPData_ProtoNotifyBattleGiveUp : TCPRealTimePVPData
{
    public TcpRealTimePVPData_ProtoNotifyBattleGiveUp(string FHMEMCJALAA)
    {
        ProtoNotifyBattleGiveUpReq this_00;
        Encoding pEVar1;
        byte[] pBVar4;

        this.HNILEMAKEEI = true;
        this_00 = new();
        this_00.GlobalId = FHMEMCJALAA;
        pEVar1 = Encoding.UTF8;
        pBVar4 = pEVar1.GetBytes(this_00.ToString());
        this.DCGFODHMECI.mName = pBVar4;
        pBVar4 = MessageExtensions.ToByteArray(this_00);
        this.DCGFODHMECI.mData = pBVar4;
        return;
    }
}