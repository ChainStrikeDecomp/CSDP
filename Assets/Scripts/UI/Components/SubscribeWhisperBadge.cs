using UnityEngine;

public class SubscribeWhisperBadge : IWhisperBadge
{
    private GameObject ENEKFMAFFDB;

    public SubscribeWhisperBadge(GameObject DFHNONAEDNG)
    {
        this.ENEKFMAFFDB = DFHNONAEDNG;
        this.Subscribe();
    }

    public void Subscribe()
    {
        ChatManager this_00;

        this_00 = ChatManager.Instance;
        this_00.SubscribeWhisper(this.ENEKFMAFFDB);
        return;
    }

    public void Unsubscribe()
    {
        ChatManager this_00;

        this_00 = ChatManager.Instance;
        this_00.UnSubscribeWhisper(this.ENEKFMAFFDB);
        return;
    }
}