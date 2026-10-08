using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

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

    public void PlayAnimation(EANI_STATE DJGCFHHJPLL)
    {
        int stateNameHash;
        Animator this_00;

        if ((this.IOPNOHMAOJC) != (null))
        {
            this_00 = this.MDBHEJDOKFK;
            stateNameHash = this.IOPNOHMAOJC[DJGCFHHJPLL];
            this_00.Play(stateNameHash);
            return;
        }
        return;
    }

    public bool IsEndPlayAnimation(UI_CronousSlot.EANI_STATE DJGCFHHJPLL)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        float fVar4;
        AnimatorStateInfo AStack_88;
        AnimatorStateInfo AStack_60;

        var x = this.MDBHEJDOKFK;
        bVar1 = x != null;
        if ((bVar1) && ((this.IOPNOHMAOJC) != (null)))
        {
            AStack_88 = this.MDBHEJDOKFK.GetCurrentAnimatorStateInfo(0);
            AStack_60 = AStack_88;
            iVar2 = Inlined.FUN_0160dca8(AStack_60);
            iVar3 = this.IOPNOHMAOJC[DJGCFHHJPLL];
            if ((iVar2) == (iVar3))
            {
                AStack_88 = this.MDBHEJDOKFK.GetCurrentAnimatorStateInfo(0);
                AStack_60 = AStack_88;
                fVar4 = Inlined.FUN_0160dcb0(AStack_60);
                if ((1.0) <= (fVar4))
                {
                    return true;
                }
            }
        }
        return false;
    }

    public void SetEmpty()
    {
        GameObject pGVar2;
        GameObject[] pGVar3;
        int uVar4;

        pGVar2 = this.IMMHFAELCHB;
        UtilityClass.SetActiveSafe(pGVar2, false);
        uVar4 = 0;
        while (true)
        {
            if ((this.HBDFHMFGPLC.Length) <= (uVar4))
            {
                break;
            }
            pGVar3 = this.HBDFHMFGPLC;
            pGVar2 = pGVar3[uVar4];
            UtilityClass.SetActiveSafe(pGVar2, false);
            uVar4 = (uVar4) + (1);
        }
        pGVar2 = this.JFLCICMCBEH;
        UtilityClass.SetActiveSafe(pGVar2, false);
        UtilityClass.SetActiveSafe(this.EGDEDJMMHJD, false);
        uVar4 = 0;
        while (true)
        {
            if ((this.KMDGOOMMAML.Length) <= (uVar4))
            {
                break;
            }
            pGVar3 = this.KMDGOOMMAML;
            pGVar2 = pGVar3[uVar4];
            UtilityClass.SetActiveSafe(pGVar2, false);
            uVar4 = (uVar4) + (1);
        }
        uVar4 = 0;
        while (true)
        {
            if ((this.EINDFIHDPEK.Length) <= (uVar4))
            {
                break;
            }
            pGVar3 = this.EINDFIHDPEK;
            pGVar2 = pGVar3[uVar4];
            UtilityClass.SetActiveSafe(pGVar2, false);
            uVar4 = (uVar4) + (1);
        }
        this.ABAOHNGMPPE.CloseHiddenStage();
        pGVar2 = this.CJJMCEOMJIC.mGo;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pGVar2 = this.BAJIKGDJLMJ.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        return;
    }

    public void SetData(int IDMNGAEOCBB, GameDefine.CRONUS_STAGE_STATE IINBFAGPPKF, StageStr NHAEODCLFJH, List<StageStr> BDAKDJECMAC, int HPLFPNOPEEO)
    {
        StageStr pGVar1;
        CronustowerStr pGVar2;
        int iVar3;
        bool bVar5;
        bool bVar6;
        int iVar7;
        TableManager pTVar8;
        List<StageStr> this_01;
        string pSVar9;
        GameInfo pGVar12;
        List<RewardTableStr> this_02;
        int uVar15;
        GameObject[] pGVar16;
        UISprite[] pUVar17;
        int piVar18;
        List<EventDelegate> pLVar19;
        UI_CronousHiddenSlot this_04;
        UILabel this_05;
        GameObject pGVar20;
        UISprite this_06;
        UILabel[] pUVar21;
        StageStr GStack_298;
        StageStr GStack_1a0;

        pGVar1 = this.IDOCHKLCDJG;
        pGVar1 = NHAEODCLFJH;
        pTVar8 = TableManager.Instance;
        var GStack_1a0_00 = pTVar8.GetCronustowerInfo(pGVar1.mID);
        var cronusInfo = GStack_1a0_00;
        pGVar2 = cronusInfo;
        pTVar8 = TableManager.Instance;
        this_01 = pTVar8.GetCronousNormalStageList(cronusInfo.mSeason, HPLFPNOPEEO);
        iVar7 = this_01.Count;
        bVar6 = this.IDOCHKLCDJG.mIsBossStage;
        pGVar20 = this.JFLCICMCBEH;
        UtilityClass.SetActiveSafe(pGVar20, true);
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("cronous_tower_txt_03");
        var iStack_64 = cronusInfo.mFloor;
        pSVar9 = UtilityClass.StrFormat(pSVar9, iStack_64);
        uVar15 = 0;
        while (true)
        {
            if ((this.BINDOJPHKEA.Length) <= (uVar15))
            {
                break;
            }
            pUVar21 = this.BINDOJPHKEA;
            pUVar21[uVar15].text = pSVar9;
            uVar15 = (uVar15) + (1);
        }
        pGVar20 = this.DKBHDDNKCJO;
        UtilityClass.SetActiveSafe(pGVar20, (IINBFAGPPKF) == (CRONUS_STAGE_STATE.LOCK));
        this.DDHCJNPJFMF = (cronusInfo.mFloor) == (iVar7);
        UtilityClass.SetActiveSafe(this.IMMHFAELCHB, (cronusInfo.mFloor) == (iVar7));
        pGVar16 = this.HBDFHMFGPLC;
        UtilityClass.SetActiveSafe(pGVar16[0], (cronusInfo.mFloor) == (1));
        pGVar16 = this.HBDFHMFGPLC;
        iVar3 = cronusInfo.mFloor;
        pGVar20 = pGVar16[1];
        if ((iVar3) == (1))
        {
            bVar5 = false;
        }
        else
        {
            bVar5 = ((iVar3) % (10)) != (0);
        }
        UtilityClass.SetActiveSafe(pGVar20, bVar5);
        pGVar16 = this.HBDFHMFGPLC;
        iVar3 = cronusInfo.mFloor;
        pGVar20 = pGVar16[2];
        if ((iVar3) == (1))
        {
            bVar5 = false;
        }
        else
        {
            bVar5 = ((iVar3) % (10)) == (0);
        }
        UtilityClass.SetActiveSafe(pGVar20, bVar5);
        pGVar16 = this.HBDFHMFGPLC;
        bVar5 = pGVar16[0].activeSelf;
        if (bVar5)
        {
            pUVar17 = this.JHPIJHKNGJM;
            this_06 = pUVar17[0];
            this_06.depth = ((2) - (IDMNGAEOCBB)) + (iVar7);
        }
        else
        {
            pGVar16 = this.HBDFHMFGPLC;
            bVar5 = pGVar16[1].activeSelf;
            if (bVar5)
            {
                pTVar8 = TableManager.Instance;
                bVar5 = pTVar8.IsBlockedFunctionControl("Cronous_High_Stage");
                pUVar17 = this.JHPIJHKNGJM;
                pGVar20 = pUVar17[1].gameObject;
                if (bVar5)
                {
                    UtilityClass.SetActiveSafe(pGVar20, true);
                    pUVar17 = this.JHPIJHKNGJM;
                    pGVar20 = pUVar17[3].gameObject;
                    UtilityClass.SetActiveSafe(pGVar20, false);
                }
                else
                {
                    piVar18 = cronusInfo.mUIType;
                    iVar3 = piVar18;
                    UtilityClass.SetActiveSafe(pGVar20, (iVar3) == (0));
                    pUVar17 = this.JHPIJHKNGJM;
                    pGVar20 = pUVar17[3].gameObject;
                    UtilityClass.SetActiveSafe(pGVar20, (piVar18) == (1));
                }
                pUVar17 = this.JHPIJHKNGJM;
                if ((cronusInfo.mUIType) == (0))
                {
                    this_06 = pUVar17[1];
                }
                else
                {
                    this_06 = pUVar17[3];
                }
                this_06.depth = ((2) - (IDMNGAEOCBB)) + (iVar7);
            }
            else
            {
                pGVar16 = this.HBDFHMFGPLC;
                bVar5 = pGVar16[2].activeSelf;
                if (bVar5)
                {
                    pTVar8 = TableManager.Instance;
                    bVar5 = pTVar8.IsBlockedFunctionControl("Block_Cronous_High_Stage");
                    pUVar17 = this.JHPIJHKNGJM;
                    pGVar20 = pUVar17[2].gameObject;
                    if (bVar5)
                    {
                        UtilityClass.SetActiveSafe(pGVar20, true);
                        pUVar17 = this.JHPIJHKNGJM;
                        pGVar20 = pUVar17[4].gameObject;
                        UtilityClass.SetActiveSafe(pGVar20, false);
                    }
                    else
                    {
                        piVar18 = cronusInfo.mUIType;
                        iVar3 = piVar18;
                        UtilityClass.SetActiveSafe(pGVar20, (iVar3) == (0));
                        pUVar17 = this.JHPIJHKNGJM;
                        pGVar20 = pUVar17[4].gameObject;
                        UtilityClass.SetActiveSafe(pGVar20, (piVar18) == (1));
                    }
                    pUVar17 = this.JHPIJHKNGJM;
                    if ((cronusInfo.mUIType) == (0))
                    {
                        this_06 = pUVar17[2];
                    }
                    else
                    {
                        this_06 = pUVar17[4];
                    }
                    this_06.depth = ((2) - (IDMNGAEOCBB)) + (iVar7);
                }
            }
        }
        pGVar16 = this.OGEMKBMMIOP;
        pGVar20 = pGVar16[0];
        if (((HPLFPNOPEEO) == (2)) && ((cronusInfo.mUIType) == (0)))
        {
            bVar5 = ((cronusInfo.mFloor) % (10)) != (0);
        }
        else
        {
            bVar5 = false;
        }
        UtilityClass.SetActiveSafe(pGVar20, bVar5);
        pGVar16 = this.OGEMKBMMIOP;
        pGVar20 = pGVar16[1];
        if (((HPLFPNOPEEO) == (2)) && ((cronusInfo.mUIType) == (1)))
        {
            bVar5 = ((cronusInfo.mFloor) % (10)) != (0);
        }
        else
        {
            bVar5 = false;
        }
        UtilityClass.SetActiveSafe(pGVar20, bVar5);
        pGVar16 = this.ILBBCEJOBIC;
        pGVar20 = pGVar16[0];
        if (((HPLFPNOPEEO) == (2)) && ((cronusInfo.mUIType) == (0)))
        {
            bVar5 = ((cronusInfo.mFloor) % (10)) == (0);
        }
        else
        {
            bVar5 = false;
        }
        UtilityClass.SetActiveSafe(pGVar20, bVar5);
        pGVar16 = this.ILBBCEJOBIC;
        pGVar20 = pGVar16[1];
        if (((HPLFPNOPEEO) == (2)) && ((cronusInfo.mUIType) == (1)))
        {
            bVar5 = ((cronusInfo.mFloor) % (10)) == (0);
        }
        else
        {
            bVar5 = false;
        }
        UtilityClass.SetActiveSafe(pGVar20, bVar5);
        pGVar16 = this.EINDFIHDPEK;
        pGVar20 = pGVar16[0];
        UtilityClass.SetActiveSafe(pGVar20, ((IINBFAGPPKF) == (CRONUS_STAGE_STATE.LOCK)) && ((bVar6) != (false)));
        pGVar16 = this.EINDFIHDPEK;
        pGVar20 = pGVar16[1];
        UtilityClass.SetActiveSafe(pGVar20, ((IINBFAGPPKF) != (CRONUS_STAGE_STATE.LOCK)) && ((bVar6) != (false)));
        UtilityClass.SetActiveSafe(this.EGDEDJMMHJD, true);
        pGVar16 = this.KMDGOOMMAML;
        pGVar20 = pGVar16[0];
        UtilityClass.SetActiveSafe(pGVar20, ((IINBFAGPPKF) == (CRONUS_STAGE_STATE.OPEN)) && ((bVar6) != (false)));
        pGVar16 = this.KMDGOOMMAML;
        pGVar20 = pGVar16[1];
        UtilityClass.SetActiveSafe(pGVar20, ((IINBFAGPPKF) == (CRONUS_STAGE_STATE.CLEAR)) && ((bVar6) != (false)));
        pGVar16 = this.KMDGOOMMAML;
        pGVar20 = pGVar16[2];
        UtilityClass.SetActiveSafe(pGVar20, ((IINBFAGPPKF) == (CRONUS_STAGE_STATE.OPEN)) && ((bVar6) == (false)));
        pGVar16 = this.KMDGOOMMAML;
        pGVar20 = pGVar16[3];
        UtilityClass.SetActiveSafe(pGVar20, ((IINBFAGPPKF) == (CRONUS_STAGE_STATE.CLEAR)) && ((bVar6) == (false)));
        pGVar16 = this.KMDGOOMMAML;
        UtilityClass.SetActiveSafe(pGVar16[4], (IINBFAGPPKF) == (CRONUS_STAGE_STATE.LOCK));
        var uVar11 = Inlined.FUN_01b28bac(pGVar1);
        if ((((IINBFAGPPKF) == (CRONUS_STAGE_STATE.CLEAR)) || ((bVar6) == (false))) || !uVar11)
        {
            pGVar20 = this.CJJMCEOMJIC.mGo;
            UtilityClass.SetActiveSafe(pGVar20, false);
        }
        else
        {
            pGVar12 = GameInfo.Instance;
            var GStack_1a0_01 = pGVar12.GetCronusRecordData(HPLFPNOPEEO);
            if ((GStack_1a0_01.mBestFloor) < (IDMNGAEOCBB))
            {
                pTVar8 = TableManager.Instance;
                iVar7 = cronusInfo.mOnceReward;
            }
            else
            {
                pTVar8 = TableManager.Instance;
                iVar7 = this.IDOCHKLCDJG.mAdditional_reward_1;
            }
            this_02 = pTVar8.GetRewardTable(iVar7);
            this_05 = this.CJJMCEOMJIC.mLbDesc;
            this_05.text = string.Empty;
            pGVar20 = this.CJJMCEOMJIC.mGo;
            iVar7 = this_02.Count;
            UtilityClass.SetActiveSafe(pGVar20, (0) < (iVar7));
            pGVar20 = this.CJJMCEOMJIC.mGo;
            bVar6 = pGVar20.activeSelf;
            if (bVar6)
            {
                this.SetRewardIcon(this_02);
            }
        }
        this.BAJIKGDJLMJ.Init(cronusInfo.mFloor);
        if ((this.MCEJPGOALEN) == (false))
        {
            pGVar16 = this.KMDGOOMMAML;
            bVar6 = pGVar16[0].activeSelf;
            if (bVar6)
            {
                pGVar16 = this.BBFODFPPLNG;
                pGVar20 = pGVar16[0];
            }
            else
            {
                pGVar16 = this.KMDGOOMMAML;
                bVar6 = pGVar16[2].activeSelf;
                if (!(bVar6))
                {
                    goto LAB_01deb624;
                }
                pGVar16 = this.BBFODFPPLNG;
                pGVar20 = pGVar16[1];
            }
            bVar6 = this.MCEJPGOALEN;
            UtilityClass.SetActiveSafe(pGVar20, (bVar6) != (false));
        }
    LAB_01deb624:
        if ((IINBFAGPPKF) == (CRONUS_STAGE_STATE.LOCK))
        {
            pLVar19 = this.FNMCEJAGEGL.onClick;
            EventDelegate.Remove(pLVar19, this.DoClick);
        }
        else if (IINBFAGPPKF == CRONUS_STAGE_STATE.OPEN || IINBFAGPPKF == CRONUS_STAGE_STATE.CLEAR)
        {
            pLVar19 = this.FNMCEJAGEGL.onClick;
            EventDelegate.Set(pLVar19, this.DoClick);
        }
        pTVar8 = TableManager.Instance;
        bVar6 = pTVar8.IsBlockedFunctionControl("Block_Cronous_High_Stage");
        if (!(bVar6))
        {
            pGVar12 = GameInfo.Instance;
            GStack_1a0_00 = cronusInfo;
            var auStack_a0 = GStack_1a0_00;
            var method_00 = pGVar12.GetCronusAtlas(auStack_a0);
            this.HEAGOLPDKCO.atlas = method_00;
            this.JKHHDMIOJFJ.atlas = method_00;
        }
        this_04 = this.ABAOHNGMPPE;
        if ((cronusInfo.mHiddenOpenStageId) == (pGVar2.mId))
        {
            GStack_1a0 = BDAKDJECMAC.Find((StageStr LGMPNDOONNL) =>
            {
                return (LGMPNDOONNL.mID) == (cronusInfo.mHiddenStageId);
            });
            GStack_298 = GStack_1a0;
            this_04.SetHiddenStage(GStack_298);
            if ((this.MCEJPGOALEN) == (false))
            {
                this.ABAOHNGMPPE.SetAniActive(false);
            }
        }
        else
        {
            this_04.CloseHiddenStage();
        }
        return;
    }

    public void DoClick()
    {
        bool bVar2;
        TableManager pTVar3;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIManager pUVar4;
        UI_Cronous this_01;
        GameInfo pGVar5;
        GameInfo pGVar6;
        UI_Ready_Cronous this_02;
        ChapterStr GStack_4e0;
        ChapterStr GStack_458;
        ChapterStr GStack_3d0;
        StageStr GStack_348;
        StageStr GStack_250;

        pTVar3 = TableManager.Instance;
        bVar2 = pTVar3.IsBlockedFunctionControlInt("CronousDetail", this.IDOCHKLCDJG.mID);
        if (bVar2)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            if ((pTVar3) != (null))
            {
                NIALLLEJJJA = pTVar3.GetDescription("common_msg0052");
                if ((this_00) != (null))
                {
                    this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                    return;
                }
            }
        }
        pUVar4 = UIManager.Instance;
        this_01 = pUVar4.GetCurrentMainUI() as UI_Cronous;
        bVar2 = this_01 != null;
        if (bVar2)
        {
            this_01.SetParticleObjects(false);
        }
        pGVar5 = GameInfo.Instance;
        var auStack_158 = this.IDOCHKLCDJG;
        GStack_250 = auStack_158;
        pGVar5.CurrentStage = GStack_250;
        pGVar5 = GameInfo.Instance;
        pTVar3 = TableManager.Instance;
        pGVar6 = GameInfo.Instance;
        GStack_348 = pGVar6.CurrentStage;
        GStack_3d0 = pTVar3.GetChapter_1(GStack_348.mChapter_id);
        GStack_458 = GStack_3d0;
        pGVar5.CurrentChapter = GStack_458;
        pGVar5 = GameInfo.Instance;
        pGVar6 = GameInfo.Instance;
        GStack_4e0 = pGVar6.CurrentChapter;
        pGVar5.CurrentComplex = GStack_4e0.mGrade;
        pUVar4 = UIManager.Instance;
        this_02 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Cronous) as UI_Ready_Cronous;
        this_02.Init();
        return;
    }

    public void SetRewardIcon(List<RewardTableStr> GKMEFHBPPKM)
    {
        int BNIBFABJFMI;
        TableManager pTVar1;
        UIAtlas LNENGBAHBKI;
        string LNENGBAHBKI_00;
        UILabel this_00;
        UISprite pUVar2;
        CharacterTableStr GStack_108;

        var auStack_210 = GKMEFHBPPKM[0];
        if (auStack_210.mType == EGAME_GOODS_TYPE.EQUIPMENT)
        {
            pTVar1 = TableManager.Instance;
            var auStack_298 = GKMEFHBPPKM[0];
            var auStack_210_00 = pTVar1.GetEquipmentMainTable(auStack_298.mRewardID);
            pUVar2 = this.CJJMCEOMJIC.mSpItem;
            UIUtilityClass.SetCommonRsc(pUVar2, auStack_210_00.mResource);
        }
        else
        {
            var rsc = 0;
            if (auStack_210.mType == EGAME_GOODS_TYPE.ITEM)
            {
                pTVar1 = TableManager.Instance;
                var auStack_298 = GKMEFHBPPKM[0];
                var auStack_210_00 = pTVar1.GetItemInfo(auStack_298.mRewardID);
                rsc = auStack_210_00.mCommonRscTableId;
            }
            else
            {
                if (auStack_210.mType == EGAME_GOODS_TYPE.CHAR)
                {
                    pTVar1 = TableManager.Instance;
                    var auStack_158 = GKMEFHBPPKM[0];
                    var auStack_210_01 = pTVar1.GetCharacterTable(auStack_158.mRewardID);
                    GStack_108 = auStack_210_01;
                    pTVar1 = TableManager.Instance;
                    BNIBFABJFMI = Inlined.FUN_01a25718(GStack_108);
                    var auStack_298_00 = pTVar1.GetCharResourceTable(BNIBFABJFMI);
                    pUVar2 = this.CJJMCEOMJIC.mSpItem;
                    UIUtilityClass.SetSprite(auStack_298_00.mPortraitSprite, pUVar2);
                    this_00 = this.CJJMCEOMJIC.mLbCount;
                    auStack_210 = GKMEFHBPPKM[0];
                    LNENGBAHBKI_00 = Inlined.FUN_024e61d4(auStack_210.mReward_value);
                    this_00.text = LNENGBAHBKI_00;
                    return;
                }
                pTVar1 = TableManager.Instance;
                var auStack_298 = GKMEFHBPPKM[0];
                var auStack_210_00 = pTVar1.GetGoodsTable(auStack_298.mType);
                rsc = auStack_210_00.mResourceID;
            }
            pTVar1 = TableManager.Instance;
            var auStack_158_00 = pTVar1.GetCommonRscInfo(rsc);
            pUVar2 = this.CJJMCEOMJIC.mSpItem;
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(auStack_158_00.mRsc1);
            pUVar2.atlas = LNENGBAHBKI;
            pUVar2 = this.CJJMCEOMJIC.mSpItem;
            pUVar2.spriteName = auStack_158_00.mRsc1_Sprite;
        }
        this_00 = this.CJJMCEOMJIC.mLbCount;
        auStack_210 = GKMEFHBPPKM[0];
        LNENGBAHBKI_00 = Inlined.FUN_024e61d4(auStack_210.mReward_value);
        this_00.text = LNENGBAHBKI_00;
        return;
    }
}