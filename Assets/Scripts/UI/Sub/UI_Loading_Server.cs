using UnityEngine;

public class UI_Loading_Server : BaseSubUI
{
    public override void Awake()
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Background/Label_Contents");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("server_msg0034");
        this_00.text = LNENGBAHBKI;
        return;
    }
}