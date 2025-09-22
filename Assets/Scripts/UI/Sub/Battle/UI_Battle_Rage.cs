using UnityEngine;

public class UI_Battle_Rage : BaseSubUI
{
    private UIPlayTween FFONEEEFPJM;
    private UIPlayTween BFEDHGCFPBE;
    private UILabel DGDFOMDANNG;
    private UILabel ONPJBMLJKKC;

    public void Init()
    {
        Transform pTVar1;
        UIPlayTween pUVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/Chain_Bonus/Bonus Turn");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy/Chain_Bonus/Bonus Turn");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/Chain_Bonus/Bonus Turn/Bonus Turn (2)");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/Chain_Bonus/Bonus Turn (1)");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/Chain_Bonus/Bonus Turn (2)");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/Chain_Bonus/Light_4");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy/Chain_Bonus/Bonus Turn/Bonus Turn (2)");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy/Chain_Bonus/Bonus Turn (1)");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy/Chain_Bonus/Bonus Turn (2)");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy/Chain_Bonus/Light_4");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.FFONEEEFPJM = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/TextBox/Label_Stage");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.DGDFOMDANNG = pUVar3;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battle0062");
        pUVar3.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.BFEDHGCFPBE = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy/TextBox/Label_Stage");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.ONPJBMLJKKC = pUVar3;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battle0061");
        pUVar3.text = pSVar5;
        return;
    }

}