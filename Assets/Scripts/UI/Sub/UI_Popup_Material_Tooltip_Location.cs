using UnityEngine;

public class UI_Popup_Material_Tooltip_Location : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private UILabel LJGPIBIDCMC;
    private UILabel OKECODHKCIO;

    public override void Awake()
    {
        UILabel pUVar1;
        TableManager this_00;
        string LNENGBAHBKI;
        Transform pTVar2;

        base.Awake();
        pTVar2 = this.LOOBBJGDEEF;
        this.JJMOAMBLDHO = pTVar2;
        pTVar2 = pTVar2.Find("Label-Name");
        pUVar1 = pTVar2.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar1;
        pTVar2 = this.JJMOAMBLDHO.Find("Description");
        pUVar1 = pTVar2.GetComponent<UILabel>();
        this.OKECODHKCIO = pUVar1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label-Location");
        pUVar1 = pTVar2.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("common0049");
        pUVar1.text = LNENGBAHBKI;
        return;
    }

    public override void UpdateTarget()
    {
        GameObject this_00;
        this_00 = this.gameObject;
        this_00.SetActive(false);
        return;
    }

    public void Set_1(Transform DMPCKJLPPBC, string IBNNNEKJJJF, string MJIIKLLPGPJ)
    {
        Transform pTVar1;
        Vector3 VVar2;

        this.JJMOAMBLDHO.parent = DMPCKJLPPBC;
        pTVar1 = this.JJMOAMBLDHO;
        VVar2 = Vector3.one;
        pTVar1.localScale = VVar2;
        pTVar1 = this.JJMOAMBLDHO;
        VVar2 = Vector3.zero;
        pTVar1.localPosition = VVar2;
        this.LJGPIBIDCMC.text = IBNNNEKJJJF;
        this.OKECODHKCIO.text = MJIIKLLPGPJ;
        return;
    }
}