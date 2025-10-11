using UnityEngine;

public class UI_PortraitInfo_Relic : MonoBehaviour
{
    private UISprite ELBIEHFFNCN;
    private GameObject[] BPBCGCCPDHF;
    private UISprite ADPGKHJFOIO;
    private UISprite KHMNBGHIMDF;

    public void Init()
    {
        Transform pTVar1;
        UISprite pUVar2;
        GameObject[] pGVar3;
        string n;
        GameObject pGVar4;
        int uVar7;
        int iStack_64;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("SetIcon");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.ELBIEHFFNCN = pUVar2;
        pGVar3 = new GameObject[3];
        this.BPBCGCCPDHF = pGVar3;
        uVar7 = 0;
        while (true)
        {
            if ((pGVar3.Length) <= (uVar7))
            {
                break;
            }
            pGVar3 = this.BPBCGCCPDHF;
            pTVar1 = this.transform;
            iStack_64 = (uVar7) + (1);
            n = UtilityClass.StrFormat("Enchant/{0}", iStack_64.ToString());
            pTVar1 = pTVar1.Find(n);
            pGVar4 = pTVar1.gameObject;
            pGVar3[uVar7] = pGVar4;
            pGVar3 = this.BPBCGCCPDHF;
            uVar7 = (uVar7) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Portrait");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Portrait/Back");
        if ((pTVar1) != (null))
        {
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.KHMNBGHIMDF = pUVar2;
            return;
        }
    }
}