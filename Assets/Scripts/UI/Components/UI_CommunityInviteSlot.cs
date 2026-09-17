using hive;
using UnityEngine;

public class UI_CommunityInviteSlot : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private GameObject[] DJJECHBHIDC;
    private UILabel NBLLOIGKBBF;
    private GameObject OAPCGHNCEBJ;
    private UILabel HMGMLAPEKHK;
    private UILabel GFMJDJDJKMC;
    private DownloadTexture EABJJKIKDEK;

    public void Awake()
    {
        Transform pTVar1;
        GameObject[] pGVar2;
        GameObject pGVar3;
        UILabel pUVar6;
        DownloadTexture pUVar7;
        TableManager this_00;
        string LNENGBAHBKI;

        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pGVar2 = new GameObject[5];
        pTVar1 = this.JJMOAMBLDHO.Find("Item/Icon/Num1");
        pGVar3 = pTVar1.gameObject;
        pGVar2[0] = pGVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Item/Icon/Num2");
        pGVar3 = pTVar1.gameObject;
        pGVar2[1] = pGVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Item/Icon/Num3");
        pGVar3 = pTVar1.gameObject;
        pGVar2[2] = pGVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Item/Icon/Num4");
        pGVar3 = pTVar1.gameObject;
        pGVar2[3] = pGVar3;
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar1 = this.JJMOAMBLDHO.Find("Item/Icon/Num5");
            pGVar3 = pTVar1.gameObject;
            pGVar2[4] = pGVar3;
            this.DJJECHBHIDC = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Item/Icon/Num_bg/Label_Num");
            pUVar6 = pTVar1.GetComponent<UILabel>();
            this.NBLLOIGKBBF = pUVar6;
            pTVar1 = this.JJMOAMBLDHO.Find("Item/Reward/Label_Finish");
            pGVar3 = pTVar1.gameObject;
            this.OAPCGHNCEBJ = pGVar3;
            if ((this.JJMOAMBLDHO) != (null))
            {
                pTVar1 = this.JJMOAMBLDHO.Find("Item/Acc/Label_Tit");
                pUVar6 = pTVar1.GetComponent<UILabel>();
                this.HMGMLAPEKHK = pUVar6;
                pTVar1 = this.JJMOAMBLDHO.Find("Item/Acc/Label_Sub");
                pUVar6 = pTVar1.GetComponent<UILabel>();
                this.GFMJDJDJKMC = pUVar6;
                if ((this.JJMOAMBLDHO) != (null))
                {
                    pTVar1 = this.JJMOAMBLDHO.Find("Item/Reward/Item");
                    pUVar7 = pTVar1.GetComponent<DownloadTexture>();
                    this.EABJJKIKDEK = pUVar7;
                    if ((this.OAPCGHNCEBJ) != (null))
                    {
                        pUVar6 = this.OAPCGHNCEBJ.GetComponent<UILabel>();
                        this_00 = TableManager.Instance;
                        if ((this_00) != (null))
                        {
                            LNENGBAHBKI = this_00.GetDescription("cronous_tower_txt_15");
                            if ((pUVar6) != (null))
                            {
                                pUVar6.text = LNENGBAHBKI;
                                return;
                            }
                        }
                    }
                }
            }
        }
    }

    public void Set(int IDMNGAEOCBB, AppInvitationCampaign DLLKILIBEGH)
    {
        string pSVar2;
        UILabel this_00;
        GameObject[] pGVar3;
        GameObject BGPFPBHEKJL;
        uint uVar4;
        int iStack_48;
        int iStack_44;

        if ((DLLKILIBEGH) != (null))
        {
            uVar4 = 0;
            while (true)
            {
                pSVar2 = "{0}/{1}";
                if ((this.DJJECHBHIDC.Length) <= (uVar4))
                {
                    break;
                }
                pGVar3 = this.DJJECHBHIDC;
                BGPFPBHEKJL = pGVar3[uVar4];
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, (IDMNGAEOCBB) == (uVar4));
                uVar4 = (uVar4) + (1);
            }
            this_00 = this.NBLLOIGKBBF;
            iStack_44 = DLLKILIBEGH.limit;
            if ((DLLKILIBEGH.count) <= (DLLKILIBEGH.limit))
            {
                iStack_44 = DLLKILIBEGH.count;
            }
            iStack_48 = DLLKILIBEGH.limit;
            pSVar2 = UtilityClass.StrFormat_1(pSVar2, iStack_44, iStack_48);
            this_00.text = pSVar2;
            UtilityClass.SetActiveSafe(this.OAPCGHNCEBJ, (DLLKILIBEGH.limit) <= (DLLKILIBEGH.count));
            this.HMGMLAPEKHK.text = DLLKILIBEGH.title;
            this.GFMJDJDJKMC.text = DLLKILIBEGH.description;
            this.EABJJKIKDEK.Load(DLLKILIBEGH.imageUrl);
        }
        return;
    }
}