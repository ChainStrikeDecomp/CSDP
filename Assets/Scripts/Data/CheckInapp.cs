using System;

public class CheckInapp : ICheckValidInAppPurchase
{
    public bool CheckValidInAppPurchase()
    {
        bool bVar1;
        CommonMessageBox this_00;
        TableManager pTVar2;
        string NIALLLEJJJA;
        string AHFAENKFOJE;
        string AACDGMKJPIM;

        bVar1 = this.IsPossiblePurchase();
        if (!(bVar1))
        {
            this_00 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("shop0052");
            AACDGMKJPIM = String.Empty;
            pTVar2 = TableManager.Instance;
            AHFAENKFOJE = pTVar2.GetDescription("common0003");
            this_00.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, null);
        }
        return bVar1;
    }

    public bool IsPossiblePurchase()
    {
        // disabled
        return false;
    }

    public void PopupCheckValidInAppPurchase()
    {
        bool bVar1;
        CommonMessageBox this_00;
        TableManager pTVar2;
        string NIALLLEJJJA;
        string AHFAENKFOJE;
        string AACDGMKJPIM;

        bVar1 = this.IsPossiblePurchase();
        if (bVar1)
        {
            return;
        }
        this_00 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        NIALLLEJJJA = pTVar2.GetDescription("shop0052");
        AACDGMKJPIM = String.Empty;
        pTVar2 = TableManager.Instance;
        AHFAENKFOJE = pTVar2.GetDescription("common0003");
        this_00.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, null);
        return;
    }

}