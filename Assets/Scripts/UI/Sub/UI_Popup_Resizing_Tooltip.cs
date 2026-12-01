using UnityEngine;

public class UI_Popup_Resizing_Tooltip : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private UILabel LJGPIBIDCMC;
    private UILabel OKECODHKCIO;
    private UILabel DFFBJPFIEDJ;
    private UIProgressBar BFMPPLECADN;
    private float HAPDDAKHBBE;

    public override void Awake()
    {
        UILabel pUVar1;
        Transform pTVar2;

        base.Awake();
        pTVar2 = this.LOOBBJGDEEF;
        this.JJMOAMBLDHO = pTVar2;
        pTVar2 = pTVar2.Find("Base/Label-Name");
        pUVar1 = pTVar2.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar1;
        pTVar2 = this.JJMOAMBLDHO.Find("Description");
        pUVar1 = pTVar2.GetComponent<UILabel>();
        this.OKECODHKCIO = pUVar1;
        return;
    }

    public override void UpdateTarget()
    {
        bool bVar1;
        Object x;
        GameObject this_00;

        x = this.gameObject;
        bVar1 = x != null;
        if (bVar1)
        {
            this_00 = this.gameObject;
            this_00.SetActive(false);
            return;
        }
        return;
    }

    public UI_Popup_Resizing_Tooltip()
    {
        this.HAPDDAKHBBE = 1.0f;
        return;
    }

    public void Set_2(Transform CMHFMCLGHLB, Transform DMPCKJLPPBC, string IBNNNEKJJJF, string MJIIKLLPGPJ)
    {
        Transform this_00;
        Vector3 value;

        this.Set_1(CMHFMCLGHLB, IBNNNEKJJJF, MJIIKLLPGPJ);
        this.JJMOAMBLDHO.parent = DMPCKJLPPBC;
        this_00 = this.JJMOAMBLDHO;
        value = Vector3.one;
        this_00.localScale = value;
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