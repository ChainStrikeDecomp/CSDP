using UnityEngine;

public class UI_CronousHiddenSlot : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private UISprite KBPPGBIHCAJ;
    private UISprite JHPIJHKNGJM;
    private UISprite DIDOKPLOGAH;
    private GameObject[] AGJAMCJIPHL;
    private UILabel[] HMGMLAPEKHK;
    private UILabel[] GHHJPMPJMOD;
    private GameObject INCGCOFHDMM;
    private UIEventTrigger FNMCEJAGEGL;
    private GameDefine.StageStr IDOCHKLCDJG;
    private GameDefine.CronusHiddenStageObj PKFBGNNFAGE;

    public void Awake()
    {
        Transform pTVar1;
        UIEventTrigger pUVar2;
        GameObject[] pGVar3;
        GameObject pGVar4;
        UILabel[] pUVar7;
        UILabel pUVar8;
        UISprite pUVar9;

        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pUVar2 = pTVar1.GetComponent<UIEventTrigger>();
        this.FNMCEJAGEGL = pUVar2;
        pGVar3 = new GameObject[3];
        pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Closed");
        pGVar4 = pTVar1.gameObject;
        pGVar3[0] = pGVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Open");
        pGVar4 = pTVar1.gameObject;
        pGVar3[1] = pGVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Clear");
        pGVar4 = pTVar1.gameObject;
        pGVar3[2] = pGVar4;
        this.AGJAMCJIPHL = pGVar3;
        pUVar7 = new UILabel[3];
        pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Closed/Label_Secret");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pUVar7[0] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Open/Label_Secret");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pUVar7[1] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Clear/Label_Secret");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pUVar7[2] = pUVar8;
        this.HMGMLAPEKHK = pUVar7;
        pUVar7 = new UILabel[3];
        pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Closed/Label_Num");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pUVar7[0] = pUVar8;
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Open/Label_Num");
            pUVar8 = pTVar1.GetComponent<UILabel>();
            pUVar7[1] = pUVar8;
            pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Clear/Label_Num");
            pUVar8 = pTVar1.GetComponent<UILabel>();
            pUVar7[2] = pUVar8;
            this.GHHJPMPJMOD = pUVar7;
            if ((this.JJMOAMBLDHO) != (null))
            {
                pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Open/fx");
                pGVar4 = pTVar1.gameObject;
                this.INCGCOFHDMM = pGVar4;
                pTVar1 = this.JJMOAMBLDHO.Find("Bg");
                pUVar9 = pTVar1.GetComponent<UISprite>();
                this.JHPIJHKNGJM = pUVar9;
                if ((this.JJMOAMBLDHO) != (null))
                {
                    pTVar1 = this.JJMOAMBLDHO.Find("Bg_High");
                    pUVar9 = pTVar1.GetComponent<UISprite>();
                    this.DIDOKPLOGAH = pUVar9;
                    if ((this.JJMOAMBLDHO) != (null))
                    {
                        pTVar1 = this.JJMOAMBLDHO.Find("Secret_Floor_Closed/Img_Door");
                        if ((pTVar1) != (null))
                        {
                            pUVar9 = pTVar1.GetComponent<UISprite>();
                            this.KBPPGBIHCAJ = pUVar9;
                            return;
                        }
                    }
                }
            }
        }
    }

    public void SetAniActive(bool HMJKFJGNEOP)
    {
        GameObject BGPFPBHEKJL;

        if ((this.PKFBGNNFAGE.mState) == (1))
        {
            BGPFPBHEKJL = this.INCGCOFHDMM;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, HMJKFJGNEOP);
            return;
        }
        return;
    }
}