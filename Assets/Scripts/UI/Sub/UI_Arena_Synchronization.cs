using UnityEngine;

public class UI_Arena_Synchronization : BaseSubUI
{
    private UISprite HHHMIGOAJPE;
    private UILabel HMGCLOLDDJD;

    public override void Awake()
    {
        Transform pTVar1;
        UISprite pUVar2;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;

        this.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Dimmed");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.HHHMIGOAJPE = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Text");
        this_00 = pTVar1.GetComponent<UILabel>();
        this.HMGCLOLDDJD = this_00;
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("arena_0077");
        this_00.text = LNENGBAHBKI;
        return;
    }

    public void SetDimmed(float EFOGKJAKHFH)
    {
        Color LNENGBAHBKI;
        UISprite this_00;
        Color CStack_30;

        this_00 = this.HHHMIGOAJPE;
        CStack_30 = new(0, 0, 0, EFOGKJAKHFH);
        LNENGBAHBKI = CStack_30;
        this_00.color = LNENGBAHBKI;
        return;
    }
}