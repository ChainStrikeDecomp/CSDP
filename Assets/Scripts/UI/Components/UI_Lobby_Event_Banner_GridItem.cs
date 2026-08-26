using UnityEngine;

public class UI_Lobby_Event_Banner_GridItem : MonoBehaviour
{
    public HiveV4Info.BandBanner LJDKHLPGINF;
    private UITexture NOMJNAINGHP;
    private DownloadTexture FLBDBFAINFC;
    private bool JKLGLBMNOAG;
    private bool IFCFFPAFEGJ;
    public GameObject ENEKFMAFFDB;

    public void Awake()
    {
        Transform pTVar1;
        UITexture pUVar2;
        DownloadTexture pUVar3;
        GameObject pGVar4;

        pTVar1 = this.transform;
        pUVar2 = pTVar1.GetComponent<UITexture>();
        this.NOMJNAINGHP = pUVar2;
        pTVar1 = this.transform;
        pUVar3 = pTVar1.GetComponent<DownloadTexture>();
        this.FLBDBFAINFC = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Badge");
        pGVar4 = pTVar1.gameObject;
        this.ENEKFMAFFDB = pGVar4;
        return;
    }


    public void Update()
    {
        bool bVar1;
        Object x;
        UITexture pUVar2;

        if (((this.IFCFFPAFEGJ) != (false)) && ((this.JKLGLBMNOAG) != (false)))
        {
            pUVar2 = this.NOMJNAINGHP;
            x = pUVar2.mainTexture;
            bVar1 = x == null;
            if (bVar1)
            {
                this.IFCFFPAFEGJ = false;
                this.StartCoroutine("GroupBtnGoodsPosition");
                return;
            }
            this.JKLGLBMNOAG = false;
        }
        return;
    }


    public UI_Lobby_Event_Banner_GridItem()
    {
        this.JKLGLBMNOAG = true;
        this.IFCFFPAFEGJ = true;
        return;
    }

    public void ShowBadge(bool APCCPJCFCNA)
    {
        this.ENEKFMAFFDB.SetActive(APCCPJCFCNA);
        return;
    }
}