using UnityEngine;

public class UI_Popup_Relic_Open : BaseSubUI
{
    public void Init(GameDefine.ERELIC_SLOT PNDOLNDIGDD)
    {
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        string ppSVar6;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label-Name");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("guardianmanage_0227");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label-Location");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("guardianmanage_0228");
        pUVar3.text = pSVar5;
        if (PNDOLNDIGDD == GameDefine.ERELIC_SLOT._2)
        {
            pTVar4 = TableManager.Instance;
            ppSVar6 = "guardianmanage_0229";
        }
        else
        {
            pTVar4 = TableManager.Instance;
            ppSVar6 = "guardianmanage_0230";
        }
        pSVar5 = pTVar4.GetDescription(ppSVar6);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Description");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pUVar3.text = pSVar5;
        return;
    }
}