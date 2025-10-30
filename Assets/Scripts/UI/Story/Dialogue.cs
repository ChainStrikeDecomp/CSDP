using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;
using static GameDefine.StoryTableStr;
using static Story.Enum;

public class Dialogue : BaseStoryUI
{
    private Transform[] JFNBBFPCEBK;
    private GameObject MKPKAOEMMGK;
    private UIButton JKEIBKOIJJM;
    private UILabel DDNLDGNMECP;
    private UILabel LJGPIBIDCMC;
    private UISprite KHMNBGHIMDF;
    private string KCABINHHMNH;
    private UI_Fade GBEFGIJFAAM;
    private Dictionary<Story.Enum.Position, Element> GEFJLKCFBBA;

    private class Element
    {
        private GameObject BGPFPBHEKJL;
        private string IBNNNEKJJJF;
        private Head[] GEOBJEJLLKO;

        public class Head
        {
            public Texture2D tex;
            public Texture2D tex_alpha;
        }

        public Element()
        {
            Head[] pDVar1;
            this.IBNNNEKJJJF = String.Empty;
            pDVar1 = new Head[5];
            this.GEOBJEJLLKO = pDVar1;
            return;
        }

        public void Clear()
        {
            bool bVar1;
            GameObject x;
            GameObject BGPFPBHEKJL;

            x = this.BGPFPBHEKJL;
            bVar1 = x != null;
            if (bVar1)
            {
                BGPFPBHEKJL = this.BGPFPBHEKJL;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                this.BGPFPBHEKJL = null;
            }
            this.IBNNNEKJJJF = String.Empty;
            return;
        }

        public bool IsSame(GameObject BGPFPBHEKJL)
        {
            int iVar1;
            string strB;
            string this_00;

            this_00 = this.IBNNNEKJJJF;
            strB = BGPFPBHEKJL.name;
            iVar1 = this_00.CompareTo(strB);
            return (iVar1) == (0);
        }

        public void Set(GameObject BGPFPBHEKJL, Story.Enum.NarratorState IINBFAGPPKF, EmotionType MHFJHKMNLNN)
        {
            bool bVar1;
            string pSVar2;
            Transform this_00;
            SkinnedMeshRenderer[] pUVar3;
            Material this_01;
            GameObject BGPFPBHEKJL_00;
            Head[] pDVar5;
            int uVar6;
            Head pDVar7;
            float fVar8;
            Vector3 VVar11;
            Vector3 VStack_90;
            float fVar9;
            float fVar10;

            pSVar2 = BGPFPBHEKJL.name;
            this.BGPFPBHEKJL = BGPFPBHEKJL;
            this.IBNNNEKJJJF = pSVar2;
            this_00 = BGPFPBHEKJL.transform;
            if ((IINBFAGPPKF) == (Story.Enum.NarratorState.Dark))
            {
                VVar11 = Vector3.zero;
                fVar10 = VVar11.z;
                fVar9 = VVar11.y;
                fVar8 = VVar11.x;
            }
            else
            {
                VStack_90 = new(0, 0, 10);
                fVar8 = VStack_90.x;
                fVar9 = VStack_90.y;
                fVar10 = VStack_90.z;
            }
            VVar11.y = fVar9;
            VVar11.x = fVar8;
            VVar11.z = fVar10;
            this_00.localPosition = VVar11;
            BGPFPBHEKJL_00 = this.BGPFPBHEKJL;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL_00, true);
            pUVar3 = this.BGPFPBHEKJL.GetComponentsInChildren<SkinnedMeshRenderer>();
            uVar6 = 0;
            fVar8 = 0.5f;
            if ((IINBFAGPPKF) != (Story.Enum.NarratorState.Dark))
            {
                fVar8 = 1.0f;
            }
            while (true)
            {
                if ((pUVar3.Length) <= (uVar6))
                {
                    return;
                }
                this_01 = pUVar3[uVar6].material;
                this_01.SetFloat("_Brightness", fVar8);
                pDVar5 = this.GEOBJEJLLKO;
                pDVar7 = pDVar5[(int)MHFJHKMNLNN];
                if ((pDVar7) == (null))
                {
                    pDVar5 = this.GEOBJEJLLKO;
                    pDVar7 = pDVar5[1];
                }
                pSVar2 = this_01.name;
                if ((pSVar2) == (null))
                {
                    break;
                }
                bVar1 = pSVar2.Contains("head");
                if (((pDVar7) != (null)) && (bVar1))
                {
                    this_01.SetTexture("_MainTex", pDVar7.tex);
                    this_01.SetTexture("_MaskTex", pDVar7.tex_alpha);
                }
                uVar6 = (uVar6) + (1);
            }
        }

        public void SetFaceResource(EmotionType OMFLOJFMKNO, Texture2D NABHEMOEIBJ, Texture2D EJJOPKBBPBG)
        {
            Head this_00;
            Head[] pDVar3;

            this_00 = new();
            this_00.tex = NABHEMOEIBJ;
            this_00.tex_alpha = EJJOPKBBPBG;
            pDVar3 = this.GEOBJEJLLKO;
            pDVar3[(int)OMFLOJFMKNO] = this_00;
            return;
        }

        public void Show(bool EHBAEIFKANF)
        {
            bool bVar1;
            GameObject BGPFPBHEKJL;
            GameObject x;

            x = this.BGPFPBHEKJL;
            bVar1 = x != null;
            if (bVar1)
            {
                BGPFPBHEKJL = this.BGPFPBHEKJL;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, EHBAEIFKANF);
                return;
            }
            return;
        }
    }

    public override void Prepare()
    {
        bool bVar2;
        Transform pTVar3;
        GameObject pGVar4;
        UIEventTrigger this_00;
        UILabel pUVar5;
        UPResourceManager this_01;
        UIButton pUVar7;
        TableManager this_02;
        string LNENGBAHBKI;
        UIManager this_03;
        UI_Fade x;
        UISprite pUVar8;
        Transform[] pTVar9;

        pTVar3 = this.TrRoot;
        pTVar3 = pTVar3.Find("Dialogue");
        pGVar4 = pTVar3.gameObject;
        this.GoBase = pGVar4;
        pGVar4 = this.GoBase;
        pTVar3 = pGVar4.transform;
        pTVar3 = pTVar3.Find("DialogBox");
        this_00 = pTVar3.GetComponent<UIEventTrigger>();
        pGVar4 = this.GoBase;
        pTVar3 = pGVar4.transform;
        pTVar3 = pTVar3.Find("DialogBox/Text");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        this.DDNLDGNMECP = pUVar5;
        pGVar4 = this.GoBase;
        pTVar3 = pGVar4.transform;
        pTVar3 = pTVar3.Find("DialogBox/Name");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar5;
        this_01 = UPResourceManager.Instance;
        this_01.AddRebuildFont(this.DDNLDGNMECP);
        EventDelegate.Set(this_00.onClick, () =>
        {
            Next();
        });
        pGVar4 = this_00.gameObject;
        this.MKPKAOEMMGK = pGVar4;
        UtilityClass.SetActiveSafe(pGVar4, false);
        pGVar4 = this.GoBase;
        pTVar3 = pGVar4.transform;
        pTVar3 = pTVar3.Find("Button_Skip");
        pUVar7 = pTVar3.GetComponent<UIButton>();
        this.JKEIBKOIJJM = pUVar7;
        EventDelegate.Set(pUVar7.onClick, () =>
        {
            CommonMessageBox this_00;
            TableManager this_01;
            string NIALLLEJJJA;
            string AACDGMKJPIM;

            this_00 = CommonMessageBox.Instance;
            this_01 = TableManager.Instance;
            NIALLLEJJJA = this_01.GetDescription("common_msg0026");
            AACDGMKJPIM = String.Empty;
            this_00.ShowYesNo_1(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, "common0011", "common0012", (IHDIMAPMCNH) =>
            {
                if ((IHDIMAPMCNH) == (UI_MessageBox.Action.Yes))
                {
                    this.Skip();
                    return;
                }
                return;
            });
            return;
        });
        pGVar4 = this.GoBase;
        pTVar3 = pGVar4.transform;
        pTVar3 = pTVar3.Find("Button_Skip/Label");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("common0065");
        pUVar5.text = LNENGBAHBKI;
        this_03 = UIManager.Instance;
        x = this_03.CreateSubUI(UIManager.eSUB_UI.UI_Fade) as UI_Fade;
        this.GBEFGIJFAAM = x;
        bVar2 = x != null;
        if (bVar2)
        {
            this.GBEFGIJFAAM.Init();
        }
        pGVar4 = this.GoBase;
        pTVar3 = pGVar4.transform;
        pTVar3 = pTVar3.Find("Bg");
        pUVar8 = pTVar3.GetComponent<UISprite>();
        this.KHMNBGHIMDF = pUVar8;
        pTVar9 = new Transform[3];
        this.JFNBBFPCEBK = pTVar9;
        pGVar4 = this.GoBase;
        pTVar3 = pGVar4.transform;
        pTVar3 = pTVar3.Find("Left_Character");
        pTVar3 = pTVar3.transform;
        if ((pTVar9) != (null))
        {
            pTVar9[0] = pTVar3;
            pTVar9 = this.JFNBBFPCEBK;
            pGVar4 = this.GoBase;
            pTVar3 = pGVar4.transform;
            pTVar3 = pTVar3.Find("Center_Character");
            pTVar3 = pTVar3.transform;
            pTVar9[1] = pTVar3;
            pTVar9 = this.JFNBBFPCEBK;
            pGVar4 = this.GoBase;
            pTVar3 = pGVar4.transform;
            pTVar3 = pTVar3.Find("Right_Character");
            if ((pTVar3) != (null))
            {
                pTVar3 = pTVar3.transform;
                if ((2) < (pTVar9.Length))
                {
                    pTVar9[2] = pTVar3;
                    return;
                }
            }
        }
    }

    public override void Show(StoryTableStr HHHAAPFAKPI)
    {
        IEnumerator routine;
        StoryTableStr GStack_70;

        GStack_70 = HHHAAPFAKPI;
        routine = this.ShowStep(GStack_70);
        this.StartCoroutine(routine);
        return;
    }

    public Dialogue() : base()
    {
        this.KCABINHHMNH = String.Empty;
        this.GEFJLKCFBBA = new();
    }

    public IEnumerator ShowStep(StoryTableStr data)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        float fVar3;
        float fVar4;
        float fVar5;
        bool bVar6;
        int iVar7;
        int uVar8;
        bool uVar9;
        TableManager pTVar10;
        GameObject x;
        Transform pTVar11;
        char[] separator;
        string pSVar13;
        Texture2D NABHEMOEIBJ;
        Texture2D EJJOPKBBPBG;
        UI_Fading x_00;
        string pSVar15;
        UIManager pUVar17;
        GameInfo this_00;
        LoadingTimeProfiler pLVar18;
        Element pDVar19;
        UIAtlas LNENGBAHBKI;
        IEnumerator routine;
        Coroutine pCVar20;
        string[] pSVar22;
        string ppSVar23;
        Dialogue this_01;
        Story.Enum.Position uVar25;
        GameObject pGVar26;
        long lVar27;
        UISprite this_02;
        Dictionary<Position, Element> this_03;
        long lVar28;
        bool uVar29;
        string pSVar30;
        Narrator[] pGVar31;
        Transform[] pTVar32;
        Narrator[] pGVar33;
        Vector3 VVar35;
        Vector3 value;
        Quaternion value_00;
        EmotionType EStack_94;
        StoryRscTableStr auStack_120;
        CharRscTableStr auStack_120_char;

        UI_Fading PFOIHLAGKJF = null;

        while (true)
        {
            EStack_94 = Story.Enum.EmotionType.None;
            if ((3) < (DKPPOLODFOJ))
            {
                yield break;
            }
            this_01 = this;
            switch (DKPPOLODFOJ)
            {
                case 0:
                    DKPPOLODFOJ = -(1);
                    pLVar18 = LoadingTimeProfiler.Instance;
                    pLVar18.ProfilingLoad("UI_Story::ShowStep");
                    bVar6 = string.IsNullOrEmpty(data.mBgAtalsPath);
                    if ((!(bVar6)) && !string.IsNullOrEmpty(data.mBgSpriteName))
	                {
                        pSVar22 = data.mValues;
                        bVar6 = string.IsNullOrEmpty(pSVar22[2]);
                        if (bVar6)
                        {
                            uVar29 = false;
                        }
                        else
                        {
                            pSVar22 = data.mValues;
                            pSVar15 = pSVar22[2].ToLower();
                            iVar7 = pSVar15.CompareTo("fo_fi");
                            uVar29 = (iVar7) == (0);
                        }
                        ppSVar23 = this_01.KCABINHHMNH;
                        bVar6 = string.IsNullOrEmpty(ppSVar23);
                        if (bVar6)
                        {
                            this_02 = this_01.KHMNBGHIMDF;
                            pSVar15 = data.mBgAtalsPath;
                            LNENGBAHBKI = UIUtilityClass.LoadAtlas(pSVar15);
                            this_02.atlas = LNENGBAHBKI;
                            this_01.KHMNBGHIMDF.spriteName = data.mBgSpriteName;
                            ppSVar23 = data.mAssetRsc;
                        }
                        else
                        {
                            uVar8 = ppSVar23.CompareTo(data.mAssetRsc);
                            if ((uVar8 != (0)) || uVar29)
                            {
                                routine = this_01.ChangeBackground(data.mBgAtalsPath, data.mBgSpriteName);
                                pCVar20 = this_01.StartCoroutine(routine);
                                HNDLHAEMIJF = pCVar20;
                                DKPPOLODFOJ = 1;
                                yield return HNDLHAEMIJF; continue;
                            }
                        }
                    }
                    break;
                case 1:
                    pSVar15 = data.mAssetRsc;
                    DKPPOLODFOJ = -(1);
                    this_01.KCABINHHMNH = pSVar15;
                    break;
                case 2:
                    DKPPOLODFOJ = -(1);
                    bVar6 = PFOIHLAGKJF.IsRunning;
                    if (bVar6)
                    {
                        iVar7 = 2;
                        HNDLHAEMIJF = null;
                        DKPPOLODFOJ = iVar7;
                        yield return HNDLHAEMIJF; continue;
                    }
                    pGVar26 = this_01.MKPKAOEMMGK;
                    UtilityClass.SetActiveSafe(pGVar26, true);
                    var IVar24p_ = Position.LEFT;
                    do
                    {
                        pDVar19 = this_01.GEFJLKCFBBA[IVar24p_];
                        pDVar19.Show(true);
                        IVar24p_ = (IVar24p_) + (1);
                    } while ((IVar24p_) != Position.MAX);
                    lVar27 = -(1);
                    lVar28 = 0;
                    do
                    {
                        pGVar31 = data.mNarrators;
                        if (pGVar31[lVar28].mState == NarratorState.Normal)
                        {
                            this_01.LJGPIBIDCMC.pivot = (UIWidget.Pivot)((lVar27) + 4);
                            break;
                        }
                        lVar27 = (lVar27) + (1);
                        lVar28 = (lVar28) + 1;
                    } while ((lVar27) < (2));
                    this_01.LJGPIBIDCMC.text = data.mName;
                    this_01.DDNLDGNMECP.text = data.mText;
                    pGVar26 = this_01.JKEIBKOIJJM.gameObject;
                    bVar6 = this_01.IsLastStep;
                    UtilityClass.SetActiveSafe(pGVar26, !bVar6);
                    HNDLHAEMIJF = null;
                    iVar7 = 3;
                    DKPPOLODFOJ = iVar7;
                    yield return HNDLHAEMIJF; continue;
                case 3:
                    pSVar15 = data.mVoiceSoundTableID;
                    DKPPOLODFOJ = -(1);
                    SoundHelper.Play(pSVar15, 0.0f);
                    pSVar22 = data.mValues;
                    bVar6 = string.IsNullOrEmpty(pSVar22[2]);
                    if (!(bVar6))
                    {
                        pSVar22 = data.mValues;
                        pSVar15 = pSVar22[2].ToLower();
                        iVar7 = pSVar15.CompareTo("camera_shake");
                        if ((iVar7) == (0))
                        {
                            pUVar17 = UIManager.Instance;
                            pUVar17.Shake();
                        }
                    }
                    pSVar22 = data.mValues;
                    bVar6 = string.IsNullOrEmpty(pSVar22[3]);
                    if (!(bVar6))
                    {
                        pSVar22 = data.mValues;
                        pSVar15 = pSVar22[3].ToLower();
                        iVar7 = pSVar15.CompareTo("vibrate");
                        if ((iVar7) == (0))
                        {
                            this_00 = GameInfo.Instance;
                            bVar6 = this_00.IsVibration;
                            if (bVar6)
                            {
                                Handheld.Vibrate();
                            }
                        }
                    }
                    pLVar18 = LoadingTimeProfiler.Instance;
                    if ((pLVar18) != (null))
                    {
                        pLVar18.ProfilingLoad("UI_Story::ShowStep");
                        yield break;
                    }
                    break;
            }
            uVar25 = Story.Enum.Position.LEFT;
            do
            {
                var IVar24 = uVar25;
                bVar6 = this_01.GEFJLKCFBBA.ContainsKey(IVar24);
                if (!(bVar6))
                {
                    this_03 = this_01.GEFJLKCFBBA;
                    this_03[IVar24] = new();
                }
                pGVar31 = data.mNarrators;
                uVar9 = Inlined.FUN_01b28c08(pGVar31[(int)uVar25]);
                if (!uVar9)
                {
                    pDVar19 = this_01.GEFJLKCFBBA[IVar24];
                    pDVar19.Clear();
                }
                else
                {
                    pGVar31 = data.mNarrators;
                    pSVar15 = pGVar31[(int)uVar25].mRscName;
                    bVar6 = Story.Manager.IsAwaken(pSVar15);
                    pGVar31 = data.mNarrators;
                    pSVar15 = pGVar31[(int)uVar25].mRscName;
                    if (bVar6)
                    {
                        auStack_120 = Story.Manager.GetRsc(pSVar15);
                        pSVar15 = auStack_120.mAwakenCharRscID;
                    }
                    else
                    {
                        auStack_120 = Story.Manager.GetRsc(pSVar15);
                        pSVar15 = auStack_120.mNormalCharRscID;
                    }
                    pTVar10 = TableManager.Instance;
                    iVar7 = pTVar10.GetCharacterResourceTabelID(pSVar15);
                    if ((iVar7) != (0))
                    {
                        pTVar10 = TableManager.Instance;
                        auStack_120_char = pTVar10.GetCharResourceTable(iVar7);
                        pSVar15 = auStack_120_char.mPortraitDirection;
                        x = this_01.Load<GameObject>(auStack_120_char.mPortraitDirection);
                        bVar6 = x != null;
                        if (bVar6)
                        {
                            pTVar11 = x.transform;
                            pTVar32 = this_01.JFNBBFPCEBK;
                            pTVar11.parent = pTVar32[(int)uVar25];
                            pTVar11 = x.transform;
                            VVar35 = Vector3.zero;
                            pTVar11.localPosition = VVar35;
                            pTVar11 = x.transform;
                            value_00 = Quaternion.identity;
                            pTVar11.localRotation = value_00;
                            pTVar11 = x.transform;
                            if ((uVar25) == Position.RIGHT)
                            {
                                VVar35 = new(-1, 1, 1);
                                var auStack_120_v = new Vector3(VVar35.x, VVar35.y, VVar35.z);
                                fVar3 = auStack_120_v.z;
                                fVar4 = auStack_120_v.y;
                                fVar5 = auStack_120_v.x;
                            }
                            else
                            {
                                VVar35 = Vector3.one;
                                fVar3 = VVar35.z;
                                fVar4 = VVar35.y;
                                fVar5 = VVar35.x;
                            }
                            value.y = fVar4;
                            value.x = fVar5;
                            value.z = fVar3;
                            pTVar11.localScale = value;
                            pDVar19 = this_01.GEFJLKCFBBA[IVar24];
                            bVar6 = pDVar19.IsSame(x);
                            if (!(bVar6))
                            {
                                pDVar19 = this_01.GEFJLKCFBBA[IVar24];
                                pDVar19.Clear();
                            }
                            separator = new char[1];
                            separator[0] = '/';
                            pSVar22 = pSVar15.Split(separator);
                            pSVar15 = pSVar22[pSVar22.Length - 1];
                            EStack_94 = Story.Enum.EmotionType.Normal;
                            do
                            {
                                pSVar30 = Story.Manager.CHAR_TEXTURE_HEAD_PATH_FORMAT;
                                pSVar13 = EStack_94.ToString();
                                pSVar13 = pSVar13.ToLower();
                                pSVar30 = UtilityClass.StrFormat("{0}{1}_{2}", pSVar30, pSVar15, pSVar13);
                                NABHEMOEIBJ = this_01.Load<Texture2D>(pSVar30);
                                pSVar30 = Story.Manager.CHAR_TEXTURE_HEAD_PATH_FORMAT;
                                pSVar13 = EStack_94.ToString();
                                pSVar13 = pSVar13.ToLower();
                                pSVar30 = UtilityClass.StrFormat("{0}{1}_{2}_a", pSVar30, pSVar15, pSVar13);
                                EJJOPKBBPBG = this_01.Load<Texture2D>(pSVar30);
                                pDVar19 = this_01.GEFJLKCFBBA[IVar24];
                                pDVar19.SetFaceResource(EStack_94, NABHEMOEIBJ, EJJOPKBBPBG);
                                EStack_94 = (EStack_94) + 1;
                            } while ((EStack_94) < Story.Enum.EmotionType.Max);
                            pDVar19 = this_01.GEFJLKCFBBA[IVar24];
                            pGVar31 = data.mNarrators;
                            pGVar33 = data.mNarrators;
                            pDVar19.Set(x, pGVar31[(int)uVar25].mState, pGVar33[(int)uVar25].mEmotion);
                        }
                    }
                }
                uVar25 = (uVar25) + (1);
            } while ((uVar25) != Position.MAX);
            pUVar17 = UIManager.Instance;
            x_00 = pUVar17.GetSubUI(UIManager.eSUB_UI.UI_Fading) as UI_Fading;
            PFOIHLAGKJF = x_00;
            bVar6 = x_00 != null;
            if (bVar6)
            {
                bVar6 = PFOIHLAGKJF.IsRunning;
                if (bVar6)
                {
                    iVar7 = 2;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar7;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            pGVar26 = this_01.MKPKAOEMMGK;
            UtilityClass.SetActiveSafe(pGVar26, true);
            var IVar24p = Position.LEFT;
            do
            {
                pDVar19 = this_01.GEFJLKCFBBA[IVar24p];
                pDVar19.Show(true);
                IVar24p = (IVar24p) + (1);
            } while ((IVar24p) != Position.MAX);
            lVar27 = -(1);
            lVar28 = 0;
            do
            {
                pGVar31 = data.mNarrators;
                if (pGVar31[lVar28].mState == NarratorState.Normal)
                {
                    this_01.LJGPIBIDCMC.pivot = (UIWidget.Pivot)((lVar27) + 4);
                    break;
                }
                lVar27 = (lVar27) + (1);
                lVar28 = (lVar28) + 1;
            } while ((lVar27) < (2));
            this_01.LJGPIBIDCMC.text = data.mName;
            this_01.DDNLDGNMECP.text = data.mText;
            pGVar26 = this_01.JKEIBKOIJJM.gameObject;
            bVar6 = this_01.IsLastStep;
            UtilityClass.SetActiveSafe(pGVar26, !bVar6);
            HNDLHAEMIJF = null;
            iVar7 = 3;
            DKPPOLODFOJ = iVar7;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public IEnumerator ChangeBackground(string atlas_path, string sprite_name)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar2;
        UIManager this_00;
        int iVar4;
        UI_Fade pUVar5;
        Dialogue pDVar7;

        bool finished_fx = false;

        while (true)
        {
            if ((DKPPOLODFOJ) < (4))
            {
                pDVar7 = this;
                switch (DKPPOLODFOJ)
                {
                    case 0:
                        DKPPOLODFOJ = -(1);
                        pUVar5 = pDVar7.GBEFGIJFAAM;
                        bVar2 = pUVar5 == null;
                        if (bVar2)
                        {
                            this_00 = UIManager.Instance;
                            pUVar5 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Fade) as UI_Fade;
                            pDVar7.GBEFGIJFAAM = pUVar5;
                        }
                        else
                        {
                            pUVar5 = pDVar7.GBEFGIJFAAM;
                        }
                        bVar2 = pUVar5 == null;
                        if (!(bVar2))
                        {
                            finished_fx = false;
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 1;
                            yield return HNDLHAEMIJF; continue;
                        }
                        LogClass.DebugLogError("UI_Story Dialoge failed to create UI_Fade!", null);
                        yield break;
                    case 1:
                        DKPPOLODFOJ = -(1);
                        pUVar5 = pDVar7.GBEFGIJFAAM;
                        // atlas_path, sprite_name, finished_fx
                        pUVar5.DoFadeOut(() =>
                        {
                            bool bVar1;
                            UIAtlas LNENGBAHBKI;
                            object pOVar2;
                            Element this_00;
                            UISprite pUVar3;
                            GameObject x;
                            GameObject pGVar4;
                            UIButton pUVar5;
                            string IKJABLBJKOG;
                            Dictionary<Position, Element> this_01;
                            Dialogue pDVar6;

                            pUVar3 = this.KHMNBGHIMDF;
                            bVar1 = pUVar3 != null;
                            if (bVar1)
                            {
                                pUVar3 = this.KHMNBGHIMDF;
                                IKJABLBJKOG = atlas_path;
                                LNENGBAHBKI = UIUtilityClass.LoadAtlas(IKJABLBJKOG);
                                pUVar3.atlas = LNENGBAHBKI;
                                pUVar3 = this.KHMNBGHIMDF;
                                pUVar3.spriteName = sprite_name;
                            }
                            var key = Story.Enum.Position.LEFT;
                            while (true)
                            {
                                pDVar6 = this;
                                if (Position.RIGHT < (key))
                                {
                                    break;
                                }
                                pOVar2 = pDVar6.GEFJLKCFBBA[key];
                                if ((pOVar2) != (null))
                                {
                                    this_01 = this.GEFJLKCFBBA;
                                    this_00 = this_01[key];
                                    this_00.Clear();
                                }
                                key = (key) + (1);
                            }
                            x = pDVar6.MKPKAOEMMGK;
                            bVar1 = x != null;
                            if (bVar1)
                            {
                                pGVar4 = this.MKPKAOEMMGK;
                                UtilityClass.SetActiveSafe(pGVar4, false);
                            }
                            pUVar5 = this.JKEIBKOIJJM;
                            bVar1 = pUVar5 != null;
                            if (bVar1)
                            {
                                pUVar5 = this.JKEIBKOIJJM;
                                pGVar4 = pUVar5.gameObject;
                                UtilityClass.SetActiveSafe(pGVar4, false);
                            }
                            finished_fx = true;
                            return;
                        });
                        break;
                    case 2:
                        DKPPOLODFOJ = -(1);
                        break;
                    case 3:
                        DKPPOLODFOJ = -(1);
                        if ((finished_fx) != (false))
                        {
                            yield break;
                        }
                        HNDLHAEMIJF = null;
                        iVar4 = 3;
                        DKPPOLODFOJ = iVar4;
                        yield return HNDLHAEMIJF; continue;
                }
                if ((finished_fx) == (false))
                {
                    iVar4 = 2;
                    HNDLHAEMIJF = null;
                }
                else
                {
                    finished_fx = false;
                    pUVar5 = pDVar7.GBEFGIJFAAM;
                    // atlas_path, sprite_name, finished_fx
                    pUVar5.DoFadeIn(() =>
                    {
                        finished_fx = true;
                    });
                    if ((finished_fx) != (false))
                    {
                        yield break;
                    }
                    HNDLHAEMIJF = null;
                    iVar4 = 3;
                }
                DKPPOLODFOJ = iVar4;
                bVar2 = true;
            }
            else
            {
                bVar2 = false;
            }
            if (bVar2)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }

    }
}