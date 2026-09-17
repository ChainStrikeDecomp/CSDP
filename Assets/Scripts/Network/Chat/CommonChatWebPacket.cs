using System;
using System.Collections.Generic;

public class CommonChatWebPacket : ICommonChatWebPacket
{
    private Action<Dictionary<string, object>> CHNPCNHPMMO;
    private string KNEBDOMGANF;
    private string GALGBLKOJMB;
    private const float HBMAKIAJBPK = 10f;

    public CommonChatWebPacket(string GFFOFIPDOKN, string NEDBIDMHJIO, Action<Dictionary<string, object>> GFEOKDPFANN) : base()
    {
        this.CHNPCNHPMMO = GFEOKDPFANN;
        this.KNEBDOMGANF = GFFOFIPDOKN;
        this.GALGBLKOJMB = NEDBIDMHJIO;
        return;
    }

    public void OnRecvPacket(Dictionary<string, object> JBMDFANLJNF)
    {
        if ((this.CHNPCNHPMMO) != (null))
        {
            this.CHNPCNHPMMO.Invoke(JBMDFANLJNF);
            return;
        }
        return;
    }

    public String GetUrl()
    {
        return this.GALGBLKOJMB;
    }

    public float GetSecondTimeOut()
    {
        return 10.0f;
    }

    public String GetJsonData()
    {
        return this.KNEBDOMGANF;
    }
}