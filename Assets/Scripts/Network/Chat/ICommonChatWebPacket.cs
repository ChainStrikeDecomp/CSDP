using System.Collections.Generic;

public interface ICommonChatWebPacket
{
    void OnRecvPacket(Dictionary<string, object> JBMDFANLJNF);
    string GetUrl();
    string GetJsonData();
    float GetSecondTimeOut();
}