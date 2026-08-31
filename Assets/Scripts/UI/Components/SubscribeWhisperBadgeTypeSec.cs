using UnityEngine;

public class SubscribeWhisperBadgeTypeSec : IWhisperBadge
{
    private GameObject LDFJIONBAEE;
    private GameObject BBJPDLDPMNC;

    public void Subscribe()
    {
        ChatManager pCVar1;

        pCVar1 = ChatManager.Instance;
        pCVar1.SubscribeWhisper(this.LDFJIONBAEE);
        pCVar1 = ChatManager.Instance;
        pCVar1.SubscribeWhisper(this.BBJPDLDPMNC);
        return;
    }

    public void Unsubscribe()
    {
        ChatManager pCVar1;

        pCVar1 = ChatManager.Instance;
        pCVar1.UnSubscribeWhisper(this.LDFJIONBAEE);
        pCVar1 = ChatManager.Instance;
        pCVar1.UnSubscribeWhisper(this.BBJPDLDPMNC);
        return;
    }

    public SubscribeWhisperBadgeTypeSec(GameObject DFHNONAEDNG, GameObject FJPKOIIGKJP)
    {
        this.LDFJIONBAEE = DFHNONAEDNG;
        this.BBJPDLDPMNC = FJPKOIIGKJP;
        this.Subscribe();
    }
}