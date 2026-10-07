using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UI_CronousSlot : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private UIEventTrigger FNMCEJAGEGL;
    private GameObject IMMHFAELCHB;
    private GameObject JNIPBHLBGAK;
    private GameObject[] HBDFHMFGPLC;
    private UISprite[] JHPIJHKNGJM;
    private UISprite HEAGOLPDKCO;
    private UISprite JKHHDMIOJFJ;
    private GameObject JFLCICMCBEH;
    private UILabel[] BINDOJPHKEA;
    private GameObject DKBHDDNKCJO;
    private GameObject EGDEDJMMHJD;
    private GameObject[] KMDGOOMMAML;
    private GameObject[] EINDFIHDPEK;
    private GameObject[] BBFODFPPLNG;
    private bool MCEJPGOALEN;
    private bool DDHCJNPJFMF;
    private GameObject[] OGEMKBMMIOP;
    private GameObject[] ILBBCEJOBIC;
    private UI_CronousHiddenSlot ABAOHNGMPPE;
    private ClearReward CJJMCEOMJIC;
    private UI_CronousFriendScroll BAJIKGDJLMJ;
    private GameDefine.StageStr IDOCHKLCDJG;
    private Animator MDBHEJDOKFK;
    private Dictionary<EANI_STATE, int> IOPNOHMAOJC;

    public enum EANI_STATE
    {
        NORMAL = 0,
        HARD = 1,
        NORMALTOHARD = 2,
        HARDTONORMAL = 3
    }

    private struct ClearReward
    {
        public GameObject mGo;
        public UILabel mLbDesc;
        public UILabel mLbCount;
        public UISprite mSpItem;
        public GameObject mGoDim;
    }

    public void Awake()
    {
        bool bVar1;
        int iVar2;
        Transform pTVar3;
        UIEventTrigger pUVar4;
        Animator pUVar5;
        Dictionary<EANI_STATE, int> pDVar6;
        GameObject pGVar7;
        GameObject[] pGVar8;
        UISprite[] pUVar11;
        UISprite pUVar12;
        UILabel[] pUVar13;
        UILabel pUVar14;
        UI_CronousHiddenSlot pUVar15;
        UILabel pUVar16;
        GameObject BGPFPBHEKJL;
        UI_CronousFriendScroll pUVar17;

        pTVar3 = this.transform;
        this.JJMOAMBLDHO = pTVar3;
        pUVar4 = pTVar3.GetComponent<UIEventTrigger>();
        this.FNMCEJAGEGL = pUVar4;
        pUVar5 = this.JJMOAMBLDHO.GetComponent<Animator>();
        this.MDBHEJDOKFK = pUVar5;
        pDVar6 = new();
        this.IOPNOHMAOJC = pDVar6;
        iVar2 = Animator.StringToHash("Base Layer.normal");
        pDVar6.Add(EANI_STATE.NORMAL, iVar2);
        pDVar6 = this.IOPNOHMAOJC;
        iVar2 = Animator.StringToHash("Base Layer.hard");
        pDVar6.Add(EANI_STATE.HARD, iVar2);
        pDVar6 = this.IOPNOHMAOJC;
        iVar2 = Animator.StringToHash("Base Layer.normal_hard");
        pDVar6.Add(EANI_STATE.NORMALTOHARD, iVar2);
        pDVar6 = this.IOPNOHMAOJC;
        iVar2 = Animator.StringToHash("Base Layer.hard_normal");
        pDVar6.Add(EANI_STATE.HARDTONORMAL, iVar2);
        pTVar3 = this.JJMOAMBLDHO.Find("Top_Bg");
        pGVar7 = pTVar3.gameObject;
        this.IMMHFAELCHB = pGVar7;
        pTVar3 = this.JJMOAMBLDHO.Find("Top_Bg/Top/fx");
        pGVar7 = pTVar3.gameObject;
        this.JNIPBHLBGAK = pGVar7;
        pGVar8 = new GameObject[3];
        pTVar3 = this.JJMOAMBLDHO.Find("Bottom_Floor");
        pGVar7 = pTVar3.gameObject;
        pGVar8[0] = pGVar7;
        pTVar3 = this.JJMOAMBLDHO.Find("Normal_Floor");
        pGVar7 = pTVar3.gameObject;
        pGVar8[1] = pGVar7;
        pTVar3 = this.JJMOAMBLDHO.Find("10th_Floor");
        pGVar7 = pTVar3.gameObject;
        pGVar8[2] = pGVar7;
        this.HBDFHMFGPLC = pGVar8;
        pUVar11 = new UISprite[5];
        pTVar3 = this.JJMOAMBLDHO.Find("Bottom_Floor/Floor");
        pUVar12 = pTVar3.GetComponent<UISprite>();
        pUVar11[0] = pUVar12;
        pTVar3 = this.JJMOAMBLDHO.Find("Normal_Floor/Floor");
        pUVar12 = pTVar3.GetComponent<UISprite>();
        pUVar11[1] = pUVar12;
        pTVar3 = this.JJMOAMBLDHO.Find("10th_Floor/Floor");
        pUVar12 = pTVar3.GetComponent<UISprite>();
        pUVar11[2] = pUVar12;
        pTVar3 = this.JJMOAMBLDHO.Find("Normal_Floor/Floor_High");
        pUVar12 = pTVar3.GetComponent<UISprite>();
        pUVar11[3] = pUVar12;
        pTVar3 = this.JJMOAMBLDHO.Find("10th_Floor/Floor_High");
        pUVar12 = pTVar3.GetComponent<UISprite>();
        pUVar11[4] = pUVar12;
        this.JHPIJHKNGJM = pUVar11;
        pTVar3 = this.JJMOAMBLDHO.Find("Door/Lock");
        pUVar12 = pTVar3.GetComponent<UISprite>();
        this.HEAGOLPDKCO = pUVar12;
        pTVar3 = this.JJMOAMBLDHO.Find("Top_Bg/Top");
        pUVar12 = pTVar3.GetComponent<UISprite>();
        this.JKHHDMIOJFJ = pUVar12;
        pTVar3 = this.JJMOAMBLDHO.Find("Text");
        pGVar7 = pTVar3.gameObject;
        this.JFLCICMCBEH = pGVar7;
        pUVar13 = new UILabel[2];
        pTVar3 = this.JJMOAMBLDHO.Find("Text/Label_Num");
        pUVar14 = pTVar3.GetComponent<UILabel>();
        pUVar13[0] = pUVar14;
        pTVar3 = this.JJMOAMBLDHO.Find("Text/Lock/Label_Num");
        pUVar14 = pTVar3.GetComponent<UILabel>();
        pUVar13[1] = pUVar14;
        this.BINDOJPHKEA = pUVar13;
        pTVar3 = this.JJMOAMBLDHO.Find("Text/Lock");
        pGVar7 = pTVar3.gameObject;
        this.DKBHDDNKCJO = pGVar7;
        pTVar3 = this.JJMOAMBLDHO.Find("Door");
        pGVar7 = pTVar3.gameObject;
        this.EGDEDJMMHJD = pGVar7;
        pGVar8 = new GameObject[5];
        pTVar3 = this.JJMOAMBLDHO.Find("Door/Portal_Boss_Ani");
        pGVar7 = pTVar3.gameObject;
        pGVar8[0] = pGVar7;
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar3 = this.JJMOAMBLDHO.Find("Door/Portal_Boss");
            pGVar7 = pTVar3.gameObject;
            pGVar8[1] = pGVar7;
            pTVar3 = this.JJMOAMBLDHO.Find("Door/Portal_Ani");
            pGVar7 = pTVar3.gameObject;
            pGVar8[2] = pGVar7;
            pTVar3 = this.JJMOAMBLDHO.Find("Door/Portal");
            pGVar7 = pTVar3.gameObject;
            pGVar8[3] = pGVar7;
            pTVar3 = this.JJMOAMBLDHO.Find("Door/Lock");
            pGVar7 = pTVar3.gameObject;
            pGVar8[4] = pGVar7;
            this.KMDGOOMMAML = pGVar8;
            pGVar8 = new GameObject[2];
            pTVar3 = this.JJMOAMBLDHO.Find("Boss_Icon/Lock");
            pGVar7 = pTVar3.gameObject;
            pGVar8[0] = pGVar7;
            pTVar3 = this.JJMOAMBLDHO.Find("Boss_Icon/Normal");
            pGVar7 = pTVar3.gameObject;
            pGVar8[1] = pGVar7;
            this.EINDFIHDPEK = pGVar8;
            pGVar8 = new GameObject[2];
            pTVar3 = this.JJMOAMBLDHO.Find("Door/Portal_Boss_Ani/Particle System");
            pGVar7 = pTVar3.gameObject;
            pGVar8[0] = pGVar7;
            pTVar3 = this.JJMOAMBLDHO.Find("Door/Portal_Ani/Particle System");
            pGVar7 = pTVar3.gameObject;
            pGVar8[1] = pGVar7;
            this.BBFODFPPLNG = pGVar8;
            if ((this.JJMOAMBLDHO) != (null))
            {
                pTVar3 = this.JJMOAMBLDHO.Find("Floor_Secret");
                pUVar15 = pTVar3.GetComponent<UI_CronousHiddenSlot>();
                this.ABAOHNGMPPE = pUVar15;
                bVar1 = pUVar15 == null;
                if (bVar1)
                {
                    pGVar7 = pTVar3.gameObject;
                    pUVar15 = pGVar7.AddComponent<UI_CronousHiddenSlot>();
                    this.ABAOHNGMPPE = pUVar15;
                }
                pTVar3 = this.JJMOAMBLDHO.Find("Clear_Reward");
                pGVar7 = pTVar3.gameObject;
                pTVar3 = this.JJMOAMBLDHO.Find("Clear_Reward/Reward/Label");
                pUVar14 = pTVar3.GetComponent<UILabel>();
                pTVar3 = this.JJMOAMBLDHO.Find("Clear_Reward/Reward/Label_Num");
                pUVar16 = pTVar3.GetComponent<UILabel>();
                pTVar3 = this.JJMOAMBLDHO.Find("Clear_Reward/Reward/Item");
                pUVar12 = pTVar3.GetComponent<UISprite>();
                pTVar3 = this.JJMOAMBLDHO.Find("Clear_Reward/Reward/Dim");
                BGPFPBHEKJL = pTVar3.gameObject;
                this.CJJMCEOMJIC.mGo = pGVar7;
                this.CJJMCEOMJIC.mLbDesc = pUVar14;
                this.CJJMCEOMJIC.mLbCount = pUVar16;
                this.CJJMCEOMJIC.mSpItem = pUVar12;
                this.CJJMCEOMJIC.mGoDim = BGPFPBHEKJL;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                pGVar8 = new GameObject[2];
                pTVar3 = this.JJMOAMBLDHO.Find("Normal_Floor/screen_effect_1");
                pGVar7 = pTVar3.gameObject;
                pGVar8[0] = pGVar7;
                pTVar3 = this.JJMOAMBLDHO.Find("Normal_Floor/screen_effect_2");
                pGVar7 = pTVar3.gameObject;
                pGVar8[1] = pGVar7;
                this.OGEMKBMMIOP = pGVar8;
                pGVar8 = new GameObject[2];
                if ((this.JJMOAMBLDHO) != (null))
                {
                    pTVar3 = this.JJMOAMBLDHO.Find("10th_Floor/screen_effect_1");
                    pGVar7 = pTVar3.gameObject;
                    pGVar8[0] = pGVar7;
                    pTVar3 = this.JJMOAMBLDHO.Find("10th_Floor/screen_effect_2");
                    pGVar7 = pTVar3.gameObject;
                    pGVar8[1] = pGVar7;
                    this.ILBBCEJOBIC = pGVar8;
                    if ((this.JJMOAMBLDHO) != (null))
                    {
                        pTVar3 = this.JJMOAMBLDHO.Find("Friend");
                        pGVar7 = pTVar3.gameObject;
                        if ((pGVar7) != (null))
                        {
                            pUVar17 = pGVar7.AddComponent<UI_CronousFriendScroll>();
                            this.BAJIKGDJLMJ = pUVar17;
                            this.MCEJPGOALEN = true;
                            return;
                        }
                    }
                }
            }
        }
    }

    public UI_CronousSlot()
    {
        this.MCEJPGOALEN = true;
        return;
    }

    public void SetAniActive(bool HMJKFJGNEOP)
    {
        bool bVar1;
        GameObject[] pGVar4;
        GameObject pGVar5;
        bool cVar3;

        pGVar4 = this.KMDGOOMMAML;
        this.MCEJPGOALEN = HMJKFJGNEOP;
        if ((pGVar4) == (null))
        {
            return;
        }
        bVar1 = pGVar4[0].activeSelf;
        if (bVar1)
        {
            pGVar4 = this.BBFODFPPLNG;
            pGVar5 = pGVar4[0];
        }
        else
        {
            pGVar4 = this.KMDGOOMMAML;
            bVar1 = pGVar4[2].activeSelf;
            if (!(bVar1))
            {
                this.ABAOHNGMPPE.SetAniActive(HMJKFJGNEOP);
                pGVar5 = this.JNIPBHLBGAK;
                if (HMJKFJGNEOP)
                {
                    cVar3 = this.DDHCJNPJFMF;
                }
                else
                {
                    cVar3 = false;
                }
                UtilityClass.SetActiveSafe(pGVar5, (cVar3) != false);
                return;
            }
            pGVar4 = this.BBFODFPPLNG;
            pGVar5 = pGVar4[1];
        }
        UtilityClass.SetActiveSafe(pGVar5, HMJKFJGNEOP);
        this.ABAOHNGMPPE.SetAniActive(HMJKFJGNEOP);
        pGVar5 = this.JNIPBHLBGAK;
        if (HMJKFJGNEOP)
        {
            cVar3 = this.DDHCJNPJFMF;
        }
        else
        {
            cVar3 = false;
        }
        UtilityClass.SetActiveSafe(pGVar5, (cVar3) != false);
        return;
    }
}