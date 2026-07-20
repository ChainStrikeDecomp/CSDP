using UnityEngine;

public class DownloadTexture : MonoBehaviour
{
    private string DMJCIPCJBGL;
    private Texture2D JDEKDICNLLM;
    private UITexture NOMJNAINGHP;

    public DownloadTexture()
    {
        this.DMJCIPCJBGL = string.Empty;
    }

    public void OnDestroy() 
    {
        bool bVar1;
        Texture2D pTVar2;

        pTVar2 = this.JDEKDICNLLM;
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pTVar2 = this.JDEKDICNLLM;
            Object.Destroy(pTVar2);
            return;
        }
        return;
    }
}