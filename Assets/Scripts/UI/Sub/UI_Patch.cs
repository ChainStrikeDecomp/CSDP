using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Patch : BaseSubUI
{
    private UILabel AMLNJNJBMGM;
    private UIProgressBar CLIBKHGEDFC;
    private UIProgressBar KFPHCGPNNOK;
    private UILabel DLCACHCBMLI;
    private UILabel OKECODHKCIO;
    private UISprite BIFBPKFIGOL;
    private int LAKCHBIFDOA;
    private Coroutine NPAGBJJHPPA;
    private List<UIToggle> PFENGCLAGCC;
    private List<GameDefine.ContentsDownloadRsc> CJHKPCBDEJI;
    private WaitForSeconds HJAKENPLOGO;
    private UISprite OHEFADAIDCL;
    private UILabel[] HAMKBPFANHC;

    public override void Awake()
    {
        int NPKGEJBHFOE;
        TableManager pTVar1;
        List<ContentsDownloadRsc> pLVar2;
        Transform pTVar3;
        UILabel pUVar4;
        UIProgressBar pUVar5;
        string pSVar6;
        UISprite pUVar7;
        List<UIToggle> pLVar8;
        GameObject pGVar9;
        UILabel[] pUVar10;
        UIToggle pDVar13;
        int uVar14;
        int iStack_64;

        pTVar1 = TableManager.Instance;
        pLVar2 = pTVar1.GetContentsDownloadRscTables();
        this.CJHKPCBDEJI = pLVar2;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("progressbar_Sub/Label_Per");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.AMLNJNJBMGM = pUVar4;
        pUVar4.text = string.Empty;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("progressbar_Sub/progressbar");
        pUVar5 = pTVar3.GetComponent<UIProgressBar>();
        this.CLIBKHGEDFC = pUVar5;
        pUVar5.value = 0.0f;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("progressbar_Base/progressbar");
        pUVar5 = pTVar3.GetComponent<UIProgressBar>();
        this.KFPHCGPNNOK = pUVar5;
        pUVar5.value = 0.0f;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("progressbar_Sub/Label_Desc");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.DLCACHCBMLI = pUVar4;
        pTVar1 = TableManager.Instance;
        pSVar6 = pTVar1.GetDescription("server_msg0005");
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Image");
        pUVar7 = pTVar3.GetComponent<UISprite>();
        this.BIFBPKFIGOL = pUVar7;
        this.InitButtons();
        NPKGEJBHFOE = this.CJHKPCBDEJI.Count;
        pLVar8 = this.InitToggles(NPKGEJBHFOE);
        this.PFENGCLAGCC = pLVar8;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Title/Label_Title");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.OKECODHKCIO = pUVar4;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("background/NetworkState");
        pUVar7 = pTVar3.GetComponent<UISprite>();
        this.OHEFADAIDCL = pUVar7;
        pGVar9 = pUVar7.gameObject;
        UtilityClass.SetActiveSafe(pGVar9, false);
        pUVar10 = new UILabel[5];
        this.HAMKBPFANHC = pUVar10;
        uVar14 = 0;
        while (true)
        {
            if ((pUVar10.Length) <= (uVar14))
            {
                break;
            }
            pTVar3 = this.transform;
            iStack_64 = (uVar14) + (1);
            pSVar6 = UtilityClass.StrFormat("Image/Label_Type{0}", iStack_64.ToString());
            pTVar3 = pTVar3.Find(pSVar6);
            pUVar4 = pTVar3.GetComponent<UILabel>();
            pUVar10[uVar14] = pUVar4;
            pUVar10 = this.HAMKBPFANHC;
            pGVar9 = pUVar10[uVar14].gameObject;
            pGVar9.SetActive(false);
            pUVar10 = this.HAMKBPFANHC;
            uVar14 = (uVar14) + (1);
        }
        pUVar4 = pUVar10[0];
        pTVar1 = TableManager.Instance;
        pSVar6 = pTVar1.GetDescription("common0052");
        pUVar4.text = pSVar6;
        pUVar10 = this.HAMKBPFANHC;
        pUVar4 = pUVar10[1];
        pTVar1 = TableManager.Instance;
        pSVar6 = pTVar1.GetDescription("common0053");
        pUVar4.text = pSVar6;
        pUVar10 = this.HAMKBPFANHC;
        pUVar4 = pUVar10[2];
        pTVar1 = TableManager.Instance;
        pSVar6 = pTVar1.GetDescription("common0055");
        pUVar4.text = pSVar6;
        pUVar10 = this.HAMKBPFANHC;
        if ((pUVar10) != (null))
        {
            pUVar4 = pUVar10[3];
            pTVar1 = TableManager.Instance;
            pSVar6 = pTVar1.GetDescription("common0054");
            pUVar4.text = pSVar6;
            pUVar10 = this.HAMKBPFANHC;
            pUVar4 = pUVar10[4];
            pTVar1 = TableManager.Instance;
            pSVar6 = pTVar1.GetDescription("common0056");
            pUVar4.text = pSVar6;
            if ((this.PFENGCLAGCC) != (null))
            {
                pDVar13 = this.PFENGCLAGCC[0];
                if ((pDVar13) != (null))
                {
                    pDVar13.startsActive = true;
                    base.Awake();
                    return;
                }
            }
        }
    }

    public void InitButtons()
    {
        int iVar1;
        List<UIButton> this_00;
        Transform pTVar2;
        UIButton pUVar3;
        UIButton pDVar4;
        int index;
        uint uVar10;

        this_00 = new();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Arrow1");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this_00.Add(pUVar3);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Arrow2");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        this_00.Add(pUVar3);
        pDVar4 = this_00[0];
        EventDelegate.Set(pDVar4.onClick, ClickRight);
        pDVar4 = this_00[1];
        EventDelegate.Set(pDVar4.onClick, ClickLeft);
        index = 0;
        do
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            pDVar4 = this_00[index];
            var pUVar6_tw = pDVar4.GetComponentsInChildren<UITweener>();
            uVar10 = 0;
            while (true)
            {
                if ((pUVar6_tw.Length) <= (uVar10))
                {
                    break;
                }
                var pUVar9_tw = pUVar6_tw[uVar10];
                pUVar9_tw.ResetToBeginning();
                pUVar9_tw = pUVar6_tw[uVar10];
                pUVar9_tw.enabled = false;
                uVar10 = (uVar10) + (1);
            }
            index = (index) + (1);
        } while (true);
    }

    public List<UIToggle> InitToggles(int NPKGEJBHFOE)
    {
        Transform pTVar1;
        UIGrid this_01;
        UIToggle original;
        UIToggle item;
        Transform value;
        UIToggle pDVar2;
        GameObject BGPFPBHEKJL;
        List<UIToggle> pLVar3;
        int index;
        Vector3 value_00;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_NavigationMap");
        this_01 = pTVar1.GetComponent<UIGrid>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_NavigationMap/Toggle");
        original = pTVar1.GetComponent<UIToggle>();
        var this_02 = new List<UIToggle>();
        if ((0) < (NPKGEJBHFOE))
        {
            index = 0;
            do
            {
                item = Instantiate<UIToggle>(original);
                pTVar1 = item.transform;
                value = this_01.transform;
                pTVar1.parent = value;
                pTVar1 = item.transform;
                value_00 = Vector3.one;
                pTVar1.localScale = value_00;
                pLVar3 = this_02;
                pLVar3.Add(item);
                pLVar3 = this_02;
                pDVar2 = pLVar3[index];
                // binds this_02, index
                EventDelegate.Add(pDVar2.onChange, () =>
                {
                    bool bVar1;
                    UIToggle this_00;
                    List<UIToggle> this_01;

                    this_01 = this_02;
                    this_00 = this_01[index];
                    bVar1 = this_00.value;
                    if (!(bVar1))
                    {
                        return;
                    }
                    SetState(index);
                    return;
                });
                index = (index) + (1);
            } while ((NPKGEJBHFOE) != (index));
        }
        BGPFPBHEKJL = original.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this_01.Reposition();
        return this_02;
    }

    public void ClickRight()
    {
        int iVar1;
        int FGNBLEPEEJI;

        this.LAKCHBIFDOA = (this.LAKCHBIFDOA) + (1);
        iVar1 = this.CJHKPCBDEJI.Count;
        FGNBLEPEEJI = this.LAKCHBIFDOA;
        if ((iVar1) <= (FGNBLEPEEJI))
        {
            iVar1 = this.CJHKPCBDEJI.Count;
            FGNBLEPEEJI = (FGNBLEPEEJI) - (iVar1);
            this.LAKCHBIFDOA = FGNBLEPEEJI;
        }
        this.SetState(FGNBLEPEEJI);
        return;
    }

    public void ClickLeft()
    {
        int iVar1;
        int FGNBLEPEEJI;

        FGNBLEPEEJI = (this.LAKCHBIFDOA) + (-(1));
        this.LAKCHBIFDOA = FGNBLEPEEJI;
        if ((FGNBLEPEEJI) < (0))
        {
            iVar1 = this.CJHKPCBDEJI.Count;
            FGNBLEPEEJI = (iVar1) + (FGNBLEPEEJI);
            this.LAKCHBIFDOA = FGNBLEPEEJI;
        }
        this.SetState(FGNBLEPEEJI);
        return;
    }

    public void SetState(int FGNBLEPEEJI)
    {
        SystemLanguage iVar1;
        bool value;
        UIToggle this_00;
        GameInfo this_01;
        string pSVar2;
        object pOVar3;
        long plVar5;
        char[] separator;
        string[] pSVar7;
        UPResourceManager this_02;
        UIAtlas LNENGBAHBKI;
        GameObject this_03;
        TableManager this_04;
        IEnumerator routine;
        Coroutine pCVar8;
        UILabel this_05;
        UILabel[] pUVar9;
        uint uVar10;
        UISprite this_06;
        ContentsDownloadRsc GStack_a8;

        this.LAKCHBIFDOA = FGNBLEPEEJI;
        this_00 = this.PFENGCLAGCC[FGNBLEPEEJI];
        this_00.value = true;
        this_01 = GameInfo.Instance;
        pSVar2 = this_01.CurrentLanguage;
        pOVar3 = Enum.Parse<SystemLanguage>(pSVar2);
        iVar1 = (SystemLanguage) pOVar3;
        if ((iVar1) < SystemLanguage.Latvian)
        {
            if ((iVar1) < SystemLanguage.German)
            {
                if ((iVar1) == SystemLanguage.English)
                {
                    GStack_a8 = this.CJHKPCBDEJI[FGNBLEPEEJI];
                }
                else
                {
                    if ((iVar1) != SystemLanguage.French)
                    {
                        this_05 = this.OKECODHKCIO;
                        this_04 = TableManager.Instance;
                        GStack_a8 = this.CJHKPCBDEJI[FGNBLEPEEJI];
                        pSVar2 = this_04.GetDescription(GStack_a8.mGuide_txt);
                        this_05.text = pSVar2;
                        if ((this.NPAGBJJHPPA) != (null))
                        {
                            this.StopCoroutine(this.NPAGBJJHPPA);
                        }
                        routine = this.GoNextPage();
                        pCVar8 = this.StartCoroutine(routine);
                        this.NPAGBJJHPPA = pCVar8;
                        return;
                    }
                    GStack_a8 = this.CJHKPCBDEJI[FGNBLEPEEJI];
                    GStack_a8.mEng = GStack_a8.mFrn;
                }
            }
            else if (iVar1 == SystemLanguage.German)
            {
                GStack_a8 = this.CJHKPCBDEJI[FGNBLEPEEJI];
                GStack_a8.mEng = GStack_a8.mGer;
            }
            else if (iVar1 == SystemLanguage.Japanese)
            {
                GStack_a8 = this.CJHKPCBDEJI[FGNBLEPEEJI];
                GStack_a8.mEng = GStack_a8.mJpn;
            }
            else
            {
                if ((iVar1) != SystemLanguage.Korean)
                {
                    this_05 = this.OKECODHKCIO;
                    this_04 = TableManager.Instance;
                    GStack_a8 = this.CJHKPCBDEJI[FGNBLEPEEJI];
                    pSVar2 = this_04.GetDescription(GStack_a8.mGuide_txt);
                    this_05.text = pSVar2;
                    if ((this.NPAGBJJHPPA) != (null))
                    {
                        this.StopCoroutine(this.NPAGBJJHPPA);
                    }
                    routine = this.GoNextPage();
                    pCVar8 = this.StartCoroutine(routine);
                    this.NPAGBJJHPPA = pCVar8;
                    return;
                }
                GStack_a8 = this.CJHKPCBDEJI[FGNBLEPEEJI];
                GStack_a8.mEng = GStack_a8.mGuide_rsc;
            }
        }
        else if (iVar1 < SystemLanguage.Swedish)
        {
            if ((iVar1) == SystemLanguage.Portuguese)
            {
                GStack_a8 = this.CJHKPCBDEJI[FGNBLEPEEJI];
                GStack_a8.mEng = GStack_a8.mPrt;
            }
            else if (iVar1 == SystemLanguage.Russian)
            {
                GStack_a8 = this.CJHKPCBDEJI[FGNBLEPEEJI];
                GStack_a8.mEng = GStack_a8.mRus;
            }
            else
            {
                if ((iVar1) != SystemLanguage.Spanish)
                {
                    this_05 = this.OKECODHKCIO;
                    this_04 = TableManager.Instance;
                    GStack_a8 = this.CJHKPCBDEJI[FGNBLEPEEJI];
                    pSVar2 = this_04.GetDescription(GStack_a8.mGuide_txt);
                    this_05.text = pSVar2;
                    if ((this.NPAGBJJHPPA) != (null))
                    {
                        this.StopCoroutine(this.NPAGBJJHPPA);
                    }
                    routine = this.GoNextPage();
                    pCVar8 = this.StartCoroutine(routine);
                    this.NPAGBJJHPPA = pCVar8;
                    return;
                }
                GStack_a8 = this.CJHKPCBDEJI[FGNBLEPEEJI];
                GStack_a8.mEng = GStack_a8.mEsp;
            }
        }
        else if (iVar1 == SystemLanguage.Thai)
        {
            GStack_a8 = this.CJHKPCBDEJI[FGNBLEPEEJI];
            GStack_a8.mEng = GStack_a8.mTha;
        }
        else if (iVar1 == SystemLanguage.ChineseSimplified)
        {
            GStack_a8 = this.CJHKPCBDEJI[FGNBLEPEEJI];
            GStack_a8.mEng = GStack_a8.mZhcn;
        }
        else
        {
            if ((iVar1) != SystemLanguage.ChineseTraditional)
            {
                this_05 = this.OKECODHKCIO;
                this_04 = TableManager.Instance;
                GStack_a8 = this.CJHKPCBDEJI[FGNBLEPEEJI];
                pSVar2 = this_04.GetDescription(GStack_a8.mGuide_txt);
                this_05.text = pSVar2;
                if ((this.NPAGBJJHPPA) != (null))
                {
                    this.StopCoroutine(this.NPAGBJJHPPA);
                }
                routine = this.GoNextPage();
                pCVar8 = this.StartCoroutine(routine);
                this.NPAGBJJHPPA = pCVar8;
                return;
            }
            GStack_a8 = this.CJHKPCBDEJI[FGNBLEPEEJI];
            GStack_a8.mEng = GStack_a8.mZhtw;
        }
        separator = new char[1];
        separator[0] = '#';
        pSVar7 = GStack_a8.mEng.Split(separator);
        if (((pSVar7) != (null)) && ((1) < (pSVar7.Length)))
        {
            pSVar2 = pSVar7[0];
            pSVar2 = UtilityClass.StrFormat("Remain/{0}", pSVar2);
            this_06 = this.BIFBPKFIGOL;
            this_02 = UPResourceManager.Instance;
            LNENGBAHBKI = this_02.LoadComponent<UIAtlas>(pSVar2, -(1), null);
            this_06.atlas = LNENGBAHBKI;
            this.BIFBPKFIGOL.spriteName = pSVar7[1];
            value = pSVar2.Contains("atlas_patch_image01_A");
            uVar10 = 0;
            while (true)
            {
                if ((this.HAMKBPFANHC.Length) <= (uVar10))
                {
                    break;
                }
                pUVar9 = this.HAMKBPFANHC;
                this_03 = pUVar9[uVar10].gameObject;
                this_03.SetActive(value);
                uVar10 = (uVar10) + (1);
            }
        }
        this_05 = this.OKECODHKCIO;
        this_04 = TableManager.Instance;
        GStack_a8 = this.CJHKPCBDEJI[FGNBLEPEEJI];
        pSVar2 = this_04.GetDescription(GStack_a8.mGuide_txt);
        this_05.text = pSVar2;
        if ((this.NPAGBJJHPPA) != (null))
        {
            this.StopCoroutine(this.NPAGBJJHPPA);
        }
        routine = this.GoNextPage();
        pCVar8 = this.StartCoroutine(routine);
        this.NPAGBJJHPPA = pCVar8;
        return;
    }

    public IEnumerator GoNextPage()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds pWVar1;
        UI_Patch this_00;
        this_00 = this;
        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00.ClickRight();
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00) != (null))
                {
                    pWVar1 = this_00.HJAKENPLOGO;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void UpdateData(int OKOKNBHEDAN, int CEHKNNDHKHG, long LCAHIEFHJIE, long PCGKHLBDEGM)
    {
        string LNENGBAHBKI;
        UILabel this_00;
        float fVar1;
        int iStack_64;
        int iStack_58;
        float fStack_54;

        if ((CEHKNNDHKHG) == (0))
        {
            fVar1 = 0.0f;
        }
        else
        {
            fVar1 = (OKOKNBHEDAN) / (CEHKNNDHKHG);
        }
        this.KFPHCGPNNOK.value = fVar1;
        this_00 = this.AMLNJNJBMGM;
        fStack_54 = this.KFPHCGPNNOK.value;
        fStack_54 = (fStack_54) * (100.0f);
        iStack_58 = OKOKNBHEDAN;
        iStack_64 = CEHKNNDHKHG;
        LNENGBAHBKI = string.Format("{0:F1}% ({1}/{2})", fStack_54, iStack_58, iStack_64);
        if ((this_00) != (null))
        {
            this_00.text = LNENGBAHBKI;
            if ((LCAHIEFHJIE) == (0))
            {
                fVar1 = 0.0f;
            }
            else
            {
                fVar1 = (LCAHIEFHJIE) / (PCGKHLBDEGM);
            }
            this.CLIBKHGEDFC.value = fVar1;
            return;
        }
    }

}