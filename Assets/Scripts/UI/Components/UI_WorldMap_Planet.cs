using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TerrainUtils;
using static GameDefine;

public class UI_WorldMap_Planet : MonoBehaviour
{
    private GameDefine.ChapterStr[] FGDEHJDFLPB;
    private GameDefine.ChapterIndex LEBLAOKLPNN;
    private Dictionary<int, BoxCollider> BJDIJACMBII;
    private Dictionary<int, MeshRenderer> LGFCCOFMCME;
    private Texture[] CFMPGJDHJFO;
    private Camera NPOOICPFOPE;
    private Animator FPJOMGKPJAG;
    private GameObject BBMIHHJDODE;
    private UILabel GPLABCMGGFP;
    private float IGFMHEPCMHC;
    private WaitForSeconds KDMFJOENAKA;
    private WaitForEndOfFrame JPOMJDABIJM;
    public UI_WorldMap_Parameter mParameter;

    public void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UILabel pUVar4;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Lock");
        bVar1 = pTVar2 != null;
        if (!(bVar1))
        {
            return;
        }
        pGVar3 = pTVar2.gameObject;
        this.BBMIHHJDODE = pGVar3;
        pUVar4 = pGVar3.GetComponentInChildren<UILabel>(true);
        this.GPLABCMGGFP = pUVar4;
        pGVar3 = this.BBMIHHJDODE;
        UtilityClass.SetActiveSafe(pGVar3, false);
        return;
    }

    public void OnDestroy()
    {
        this.StopAllCoroutines();
        return;
    }

    public UI_WorldMap_Planet()
    {
        ChapterStr[] pGVar1;
        Dictionary<int, BoxCollider> pDVar2;
        Dictionary<int, MeshRenderer> pDVar3;
        Texture[] pTVar3;
        WaitForEndOfFrame this_00;

        pGVar1 = new ChapterStr[4];
        this.FGDEHJDFLPB = pGVar1;
        pDVar2 = new();
        this.BJDIJACMBII = pDVar2;
        pDVar3 = new();
        this.LGFCCOFMCME = pDVar3;
        pTVar3 = new Texture[4];
        this.CFMPGJDHJFO = pTVar3;
        this.IGFMHEPCMHC = 1.16f;
        this_00 = new();
        this.JPOMJDABIJM = this_00;
        return;
    }

    public Vector3[] GetUIPositions()
    {
        int iVar1;
        UIManager this_00;
        UICamera this_01;
        Camera this_02;
        List<Vector3> this_03;
        BoxCollider this_04;
        Transform this_05;
        Vector3[] pVVar2;
        int key;
        Camera this_06;
        Vector3 VVar3;

        this_00 = UIManager.Instance;
        this_01 = this_00.mUiCamera;
        this_02 = this_01.GetComponent<Camera>();
        this_03 = new();
        key = 1;
        while (true)
        {
            iVar1 = this.BJDIJACMBII.Count;
            if ((iVar1) < (key))
            {
                pVVar2 = this_03.ToArray();
                return pVVar2;
            }
            this_06 = this.NPOOICPFOPE;
            this_04 = this.BJDIJACMBII[key];
            this_05 = this_04.transform;
            VVar3 = this_05.position;
            VVar3 = this_06.WorldToScreenPoint(VVar3);
            VVar3 = this_02.ScreenToWorldPoint(VVar3);
            if ((this_03) == (null))
            {
                break;
            }
            this_03.Add(VVar3);
            key = (key) + (1);
        }
        return new Vector3[] { };
    }

    public void HitResult(int AGIPMJPHLMJ)
    {
        bool bVar2;
        TableManager pTVar3;
        GameInfo pGVar4;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        bool uVar5;
        UPTutorialManager pUVar6;
        UIManager this_02;
        UI_Ready this_03;
        StageStr GStack_3c0;
        StageStr GStack_2c8;
        ChapterStr GStack_1d0;
        StageStr GStack_148;

        GStack_148 = new();
        pTVar3 = TableManager.Instance;
        pGVar4 = GameInfo.Instance;
        GStack_1d0 = pGVar4.CurrentChapter;
        GStack_2c8 = pTVar3.GetStage(GStack_1d0.mID, (StageIndex)AGIPMJPHLMJ);
        GStack_148 = GStack_2c8;
        pTVar3 = TableManager.Instance;
        bVar2 = pTVar3.IsBlockedFunctionControlInt("NormalBattleDetail", GStack_148.mID);
        if (bVar2)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            NIALLLEJJJA = pTVar3.GetDescription("common_msg0052");
        }
        else
        {
            uVar5 = Inlined.FUN_01b28bac(GStack_148);
            if (uVar5)
            {
                pGVar4 = GameInfo.Instance;
                bVar2 = pGVar4.IsClearedStage(GStack_148.mOpen_condition, true);
                if (bVar2)
                {
                    SoundHelper.Play("se_ui_button_ok", 0.0f);
                    pGVar4 = GameInfo.Instance;
                    GStack_2c8 = GStack_148;
                    GStack_3c0 = GStack_2c8;
                    pGVar4.CurrentStage = GStack_3c0;
                    pUVar6 = UPTutorialManager.Instance;
                    bVar2 = pUVar6.IsRunning;
                    if (bVar2)
                    {
                        if ((GStack_148.mID) == (0x6f))
                        {
                            pUVar6 = UPTutorialManager.Instance;
                            pUVar6.SettingPresetBatchDataForStage111();
                        }
                        if ((GStack_148.mID) == (0x70))
                        {
                            pUVar6 = UPTutorialManager.Instance;
                            pUVar6.SettingPresetBatchDataForStage112();
                        }
                    }
                    this_02 = UIManager.Instance;
                    if ((this_02) != (null))
                    {
                        this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Ready) as UI_Ready;
                        var uiReady = this_03;
                        this_03.Init();
                        uiReady.EnableBlock(false);
                        Story.Manager.Check(Story.Enum.MainType.Prologue, () =>
                        {
                            Story.Manager.Check(Story.Enum.MainType.Dialogue, () =>
                            {
                                UPTutorialManager this_00;

                                uiReady.DisableBlock();
                                this_00 = UPTutorialManager.Instance;
                                this_00.Check();
                                return;
                            });
                            return;
                        });
                        pUVar6 = UPTutorialManager.Instance;
                        bVar2 = pUVar6.IsRunning;
                        if (!(bVar2))
                        {
                            return;
                        }
                        pUVar6 = UPTutorialManager.Instance;
                        if ((pUVar6) != (null))
                        {
                            pUVar6.SetBlock(true);
                            return;
                        }
                    }
                }
            }
            pTVar3 = TableManager.Instance;
            NIALLLEJJJA = pTVar3.GetDescription("selectstage_0009");
            this_00 = CommonMessageBox.Instance;
        }
        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void OnEventHandler(UI_WorldMap.EventType OMFLOJFMKNO, int LNENGBAHBKI, int GLENGJKOJPD, Action EGKMHCDECKE)
    {
        ChapterIndex GVar1;
        bool bVar2;
        bool bVar3;
        bool bVar4;
        ComplexType GVar5;
        GameInfo pGVar6;
        GameInfo pGVar7;
        TableManager pTVar8;
        string pSVar9;
        string pSVar10;
        string pSVar11;
        UILabel pUVar13;
        UnityEngine.Object pOVar14;
        GameObject pGVar15;
        float LNENGBAHBKI_00;
        int iStack_54;

        if ((OMFLOJFMKNO) == (UI_WorldMap.EventType.MapFx_Change_Complex))
        {
            pOVar14 = this.BBMIHHJDODE;
            bVar2 = pOVar14 != null;
            if (bVar2)
            {
                pGVar15 = this.BBMIHHJDODE;
                UtilityClass.SetActiveSafe(pGVar15, false);
                iStack_54 = LNENGBAHBKI;
                bVar4 = Inlined.FUN_024e61bc(iStack_54, (int)this.LEBLAOKLPNN);
                this.ChangeFx(bVar4, GLENGJKOJPD, EGKMHCDECKE);
            }
        }
        else
        {
            if ((OMFLOJFMKNO) == (UI_WorldMap.EventType.Update))
            {
                this.UpdateStages((ChapterIndex)LNENGBAHBKI);
                this.StopCoroutine("StartDimMotion");
                pGVar6 = GameInfo.Instance;
                GVar1 = this.LEBLAOKLPNN;
                pGVar7 = GameInfo.Instance;
                GVar5 = pGVar7.CurrentComplex;
                bVar2 = pGVar6.IsValidChapter(GVar1, GVar5);
                pOVar14 = this.BBMIHHJDODE;
                bVar3 = pOVar14 != null;
                if (bVar3)
                {
                    pGVar15 = this.BBMIHHJDODE;
                    UtilityClass.SetActiveSafe(pGVar15, !bVar2);
                    bVar3 = this.BBMIHHJDODE.activeSelf;
                    if (bVar3)
                    {
                        pUVar13 = this.GPLABCMGGFP;
                        pTVar8 = TableManager.Instance;
                        pSVar9 = pTVar8.GetDescription("selectstage_0019");
                        pTVar8 = TableManager.Instance;
                        pSVar10 = pTVar8.GetDescription("common0060");
                        pGVar6 = GameInfo.Instance;
                        GVar1 = this.LEBLAOKLPNN;
                        pGVar7 = GameInfo.Instance;
                        GVar5 = pGVar7.CurrentComplex;
                        pSVar11 = pGVar6.GetDungeonOpenConditionString(GVar1, GVar5);
                        pSVar10 = UtilityClass.StrFormat(pSVar10, pSVar11, string.Empty);
                        pUVar13.text = UtilityClass.StrFormat("{0}\n{1}", pSVar9, pSVar10);
                    }
                }
                LNENGBAHBKI_00 = 1.0f;
                if (!(bVar2))
                {
                    LNENGBAHBKI_00 = 0.3f;
                }
                this.SetDimmed(LNENGBAHBKI_00);
                return;
            }
            if ((OMFLOJFMKNO) == (UI_WorldMap.EventType.Update_Previous))
            {
                pGVar6 = GameInfo.Instance;
                GVar1 = this.LEBLAOKLPNN;
                pGVar7 = GameInfo.Instance;
                GVar5 = pGVar7.CurrentComplex;
                bVar2 = pGVar6.IsValidChapter(GVar1, GVar5);
                pOVar14 = this.BBMIHHJDODE;
                bVar3 = pOVar14 != null;
                if (bVar3)
                {
                    pGVar15 = this.BBMIHHJDODE;
                    UtilityClass.SetActiveSafe(pGVar15, !bVar2);
                    bVar2 = this.BBMIHHJDODE.activeSelf;
                    if (bVar2)
                    {
                        pUVar13 = this.GPLABCMGGFP;
                        pTVar8 = TableManager.Instance;
                        pSVar9 = pTVar8.GetDescription("selectstage_0019");
                        pTVar8 = TableManager.Instance;
                        pSVar10 = pTVar8.GetDescription("common0060");
                        pGVar6 = GameInfo.Instance;
                        GVar1 = this.LEBLAOKLPNN;
                        pGVar7 = GameInfo.Instance;
                        GVar5 = pGVar7.CurrentComplex;
                        pSVar11 = pGVar6.GetDungeonOpenConditionString(GVar1, GVar5);
                        pSVar10 = UtilityClass.StrFormat(pSVar10, pSVar11, string.Empty);
                        pSVar9 = UtilityClass.StrFormat("{0}\n{1}", pSVar9, pSVar10);
                        pUVar13.text = pSVar9;
                        return;
                    }
                }
            }
        }
        return;
    }

    public void SetData(ChapterIndex IDMNGAEOCBB, Camera GBDGOGGDKNP, UI_WorldMap_Parameter JPJMAICOPIE)
    {
        bool bVar1;
        int iVar2;
        Animator this_00;
        RuntimeAnimatorController pOVar3;
        AnimationClip[] pAVar4;
        WaitForSeconds pWVar5;
        UPResourceManager pUVar6;
        Texture pTVar7;
        TableManager pTVar10;
        Transform pTVar11;
        BoxCollider[] pUVar12;
        string pSVar13;
        string this_01;
        BoxCollider this_02;
        Transform value;
        MeshRenderer value_00;
        Texture[] pTVar14;
        ChapterStr[] pGVar15;
        BoxCollider ppUVar16;
        Dictionary<int, MeshRenderer> this_03;
        int uVar17;
        float fVar18;
        float fVar19;
        Vector3 VVar20;
        Quaternion value_01;

        this.LEBLAOKLPNN = IDMNGAEOCBB;
        this.NPOOICPFOPE = GBDGOGGDKNP;
        this_00 = this.GetComponent<Animator>();
        this.FPJOMGKPJAG = this_00;
        this.mParameter = JPJMAICOPIE;
        pOVar3 = this_00.runtimeAnimatorController;
        bVar1 = pOVar3 != null;
        if (bVar1)
        {
            uVar17 = 0;
            while (true)
            {
                pAVar4 = pOVar3.animationClips;
                if ((pAVar4.Length) <= (uVar17))
                {
                    break;
                }
                fVar19 = this.IGFMHEPCMHC;
                pAVar4 = pOVar3.animationClips;
                fVar18 = pAVar4[uVar17].length;
                if ((fVar19) < (fVar18))
                {
                    pAVar4 = pOVar3.animationClips;
                    fVar19 = pAVar4[uVar17].length;
                    this.IGFMHEPCMHC = fVar19;
                    pWVar5 = new(fVar19);
                    this.KDMFJOENAKA = pWVar5;
                }
                uVar17 = (uVar17) + (1);
            }
        }
        else
        {
            LogClass.DebugLogWarning("Not set animation component contorller!", null);
        }
        if ((this.KDMFJOENAKA) == (null))
        {
            fVar19 = this.IGFMHEPCMHC;
            pWVar5 = new(fVar19);
            this.KDMFJOENAKA = pWVar5;
        }
        pTVar14 = this.CFMPGJDHJFO;
        pUVar6 = UPResourceManager.Instance;
        pTVar7 = pUVar6.LoadResource<Texture>("UI/Texture/rank_a", null, -(1), null, UPSoundManager.Type.None);
        pTVar14[2] = pTVar7;
        pTVar14 = this.CFMPGJDHJFO;
        pUVar6 = UPResourceManager.Instance;
        pTVar7 = pUVar6.LoadResource<Texture>("UI/Texture/rank_b", null, -(1), null, UPSoundManager.Type.None);
        pTVar14[1] = pTVar7;
        pTVar14 = this.CFMPGJDHJFO;
        pUVar6 = UPResourceManager.Instance;
        pTVar7 = pUVar6.LoadResource<Texture>("UI/Texture/rank_s", null, -(1), null, UPSoundManager.Type.None);
        pTVar14[3] = pTVar7;
        pGVar15 = this.FGDEHJDFLPB;
        pTVar10 = TableManager.Instance;
        var GStack_110 = pTVar10.GetChapter(GameDefine.ChapterType.NormalBattle, IDMNGAEOCBB, GameDefine.ComplexType.NORMAL);
        var auStack_198 = GStack_110;
        pGVar15[1] = auStack_198;
        pGVar15 = this.FGDEHJDFLPB;
        pTVar10 = TableManager.Instance;
        var GStack_220 = pTVar10.GetChapter(GameDefine.ChapterType.NormalBattle, IDMNGAEOCBB, GameDefine.ComplexType.HARD);
        var auStack_2a8 = GStack_220;
        pGVar15[2] = auStack_2a8;
        pGVar15 = this.FGDEHJDFLPB;
        pTVar10 = TableManager.Instance;
        var GStack_330 = pTVar10.GetChapter(GameDefine.ChapterType.NormalBattle, IDMNGAEOCBB, GameDefine.ComplexType.HELL);
        var auStack_3b8 = GStack_330;
        pGVar15[3] = auStack_3b8;
        pTVar11 = this.transform;
        pUVar12 = pTVar11.GetComponentsInChildren<BoxCollider>();
        uVar17 = 0;
        do
        {
            if ((pUVar12.Length) <= (uVar17))
            {
                return;
            }
            ppUVar16 = pUVar12[uVar17];
            pSVar13 = ppUVar16.name;
            this_01 = ppUVar16.name;
            iVar2 = this_01.Length;
            pSVar13 = pSVar13.Substring((iVar2) + (-(2)), 2);
            bVar1 = int.TryParse(pSVar13, out var iStack_84);
            if (bVar1)
            {
                this.BJDIJACMBII[iStack_84] = ppUVar16;
                pUVar6 = UPResourceManager.Instance;
                var pOVar3_1 = pUVar6.LoadResource<GameObject>("BG/Prefab/bg_stage/Map_Stage_Rank", null, -(1), null, UPSoundManager.Type.None);
                bVar1 = pOVar3_1 != null;
                if (bVar1)
                {
                    pTVar11 = pOVar3_1.transform;
                    this_02 = this.BJDIJACMBII[iStack_84];
                    value = this_02.transform;
                    pTVar11.parent = value;
                    pTVar11 = pOVar3_1.transform;
                    VVar20 = Vector3.zero;
                    pTVar11.localPosition = VVar20;
                    pTVar11 = pOVar3_1.transform;
                    value_01 = Quaternion.identity;
                    pTVar11.localRotation = value_01;
                    pTVar11 = pOVar3_1.transform;
                    VVar20 = Vector3.one;
                    pTVar11.localScale = VVar20;
                    iVar2 = iStack_84;
                    this_03 = this.LGFCCOFMCME;
                    value_00 = pOVar3_1.GetComponent<MeshRenderer>();
                    this_03[iVar2] = value_00;
                }
            }
            else
            {
                pSVar13 = ppUVar16.name;
                pSVar13 = string.Concat("wrong map data : ", pSVar13);
                LogClass.DebugLogWarning(pSVar13, null);
            }
            uVar17 = (uVar17) + (1);
        } while (true);
    }

    public void ChangeFx(bool IKEGBPOKMDH, int OMFLOJFMKNO, Action EGKMHCDECKE)
    {
        ChapterIndex GKMBPABFCML;
        bool bVar1;
        ComplexType GVar2;
        int iVar3;
        MeshRenderer pTVar4;
        GameObject BGPFPBHEKJL;
        GameInfo pGVar5;
        IEnumerator pIVar6;
        GameInfo this_00;
        string ppSVar7;
        string ppSVar8;
        float fVar9;
        float LHIFPOKMMIM;

        if (IKEGBPOKMDH)
        {
            iVar3 = 1;
            do
            {
                pTVar4 = this.LGFCCOFMCME[iVar3];
                bVar1 = pTVar4 != null;
                if (bVar1)
                {
                    pTVar4 = this.LGFCCOFMCME[iVar3];
                    BGPFPBHEKJL = pTVar4.gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                }
                iVar3 = (iVar3) + (1);
            } while ((iVar3) != (10));
        }
        if ((OMFLOJFMKNO) == (3))
        {
            pGVar5 = GameInfo.Instance;
            GVar2 = pGVar5.CurrentComplex;
            if ((GVar2) == (GameDefine.ComplexType.NORMAL))
            {
                ppSVar8 = "easy_to_hard";
                goto LAB_0169f51c;
            }
            pGVar5 = GameInfo.Instance;
            GVar2 = pGVar5.CurrentComplex;
            ppSVar7 = "hard_stand";
            ppSVar8 = "hard_start";
            bVar1 = (GVar2) == (GameDefine.ComplexType.HARD);
        }
        else
        {
            if ((OMFLOJFMKNO) != (2))
            {
                if ((OMFLOJFMKNO) != (1))
                {
                    ppSVar8 = String.Empty;
                    goto LAB_0169f51c;
                }
                pGVar5 = GameInfo.Instance;
                GVar2 = pGVar5.CurrentComplex;
                if ((GVar2) == (GameDefine.ComplexType.HELL))
                {
                    ppSVar8 = "hard_to_easy";
                    goto LAB_0169f51c;
                }
                pGVar5 = GameInfo.Instance;
                GVar2 = pGVar5.CurrentComplex;
                ppSVar7 = "easy_stand";
                ppSVar8 = "normal_reverse";
                bVar1 = (GVar2) == (GameDefine.ComplexType.HARD);
                if (!(bVar1))
                {
                    ppSVar8 = ppSVar7;
                }
                goto LAB_0169f51c;
            }
            pGVar5 = GameInfo.Instance;
            GVar2 = pGVar5.CurrentComplex;
            if ((GVar2) == (GameDefine.ComplexType.HELL))
            {
                ppSVar8 = "hard_reverse";
                goto LAB_0169f51c;
            }
            pGVar5 = GameInfo.Instance;
            GVar2 = pGVar5.CurrentComplex;
            ppSVar7 = "normal_stand";
            ppSVar8 = "normal_start";
            bVar1 = (GVar2) == (GameDefine.ComplexType.NORMAL);
        }
        if (!(bVar1))
        {
            ppSVar8 = ppSVar7;
        }
    LAB_0169f51c:
        LHIFPOKMMIM = 1.0f;
        fVar9 = 0.0f;
        if (!(IKEGBPOKMDH))
        {
            fVar9 = LHIFPOKMMIM;
        }
        this.FPJOMGKPJAG.Play(ppSVar8, -(1), fVar9);
        if (IKEGBPOKMDH)
        {
            pIVar6 = this.WaitFx(EGKMHCDECKE);
            this.StartCoroutine(pIVar6);
            pGVar5 = GameInfo.Instance;
            GKMBPABFCML = this.LEBLAOKLPNN;
            this_00 = GameInfo.Instance;
            GVar2 = this_00.CurrentComplex;
            var auStack_54 = pGVar5.IsValidChapter(GKMBPABFCML, GVar2);
            pGVar5 = GameInfo.Instance;
            bVar1 = pGVar5.IsValidChapter(this.LEBLAOKLPNN, (ComplexType)OMFLOJFMKNO);
            iVar3 = Inlined.FUN_012403e4(auStack_54, bVar1);
            if ((iVar3) < (1))
            {
                if ((iVar3) == (0))
                {
                    return;
                }
                LHIFPOKMMIM = 0.3f;
                fVar9 = 1.0f;
            }
            else
            {
                fVar9 = 0.3f;
            }
            pIVar6 = this.StartDimMotion(LHIFPOKMMIM, fVar9);
            this.StartCoroutine(pIVar6);
        }
        return;
    }

    public void SetDimmed(float LNENGBAHBKI)
    {
        Transform pTVar1;
        MeshRenderer[] pSVar2;
        Material[] pMVar4;
        Renderer pRVar6;
        uint uVar7;
        uint uVar8;

        pTVar1 = this.transform;
        pSVar2 = pTVar1.GetComponentsInChildren<MeshRenderer>(true);
        uVar7 = 0;
        while (true)
        {
            var iVar5 = pSVar2.Length;
            if ((iVar5) <= (uVar7))
            {
                break;
            }
            uVar8 = 0;
            while (true)
            {
                pRVar6 = pSVar2[uVar7];
                pMVar4 = pRVar6.materials;
                if ((pMVar4.Length) <= (uVar8))
                {
                    break;
                }
                pRVar6 = pSVar2[uVar7];
                pMVar4 = pRVar6.materials;
                pMVar4[uVar8].SetFloat("_Dimmed", LNENGBAHBKI);
                iVar5 = pSVar2.Length;
                uVar8 = (uVar8) + (1);
            }
            uVar7 = (uVar7) + (1);
        }
        pTVar1 = this.transform;
        var pSVar2_1 = pTVar1.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        uVar7 = 0;
        do
        {
            var iVar5 = pSVar2_1.Length;
            if ((iVar5) <= (uVar7))
            {
                return;
            }
            uVar8 = 0;
            while (true)
            {
                pRVar6 = pSVar2_1[uVar7];
                pMVar4 = pRVar6.materials;
                if ((pMVar4.Length) <= (uVar8))
                {
                    break;
                }
                pRVar6 = pSVar2_1[uVar7];
                pMVar4 = pRVar6.materials;
                pMVar4[uVar8].SetFloat("_Dimmed", LNENGBAHBKI);
                iVar5 = pSVar2_1.Length;
                uVar8 = (uVar8) + (1);
            }
            uVar7 = (uVar7) + (1);
        } while (true);
    }

    public void UpdateStages(ChapterIndex AHFBAFAKGAG)
    {
        int iVar1;
        ComplexType OMFLOJFMKNO;
        GameObject BGPFPBHEKJL;
        GameInfo this_00;
        StageIndex AGIPMJPHLMJ;

        iVar1 = (int) this.LEBLAOKLPNN;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, ((iVar1) <= ((int)AHFBAFAKGAG) + 1) && ((int)AHFBAFAKGAG - 1) <= (iVar1));
        if ((((int)AHFBAFAKGAG) + 1) < (iVar1) || ((iVar1) < ((int)AHFBAFAKGAG - 1)))
        {
            return;
        }
        AGIPMJPHLMJ = GameDefine.StageIndex.Stage1;
        do
        {
            this.UpdateStage(AGIPMJPHLMJ);
            AGIPMJPHLMJ = (AGIPMJPHLMJ) + 1;
        } while ((AGIPMJPHLMJ) != (GameDefine.StageIndex.MAX));
        this_00 = GameInfo.Instance;
        OMFLOJFMKNO = this_00.CurrentComplex;
        this.ChangeFx(false, (int)OMFLOJFMKNO, null);
        return;
    }

    public IEnumerator StartDimMotion(float start_value, float end_value)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UI_WorldMap_Planet this_00;
        float fVar1;
        float fVar2;
        float b;
        float a;

        float MCNNLLAFLNI = 0;
        float GFHDBENMJJL = 0;

        while (true)
        {
            this_00 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                if ((1.0) <= (MCNNLLAFLNI))
                {
                    yield break;
                }
                if ((MCNNLLAFLNI) <= (0.3))
                {
                    yield break;
                }
                fVar2 = GFHDBENMJJL;
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                fVar2 = 0.0f;
                GFHDBENMJJL = 0.0f;
                DKPPOLODFOJ = -(1);
            }
            fVar1 = Time.deltaTime;
            GFHDBENMJJL = (fVar2) + (fVar1);
            a = start_value;
            b = end_value;
            fVar2 = Mathf.Lerp(a, b, (fVar2) + (fVar1));
            MCNNLLAFLNI = fVar2;
            fVar2 = Mathf.Min(1.0f, fVar2);
            MCNNLLAFLNI = fVar2;
            fVar2 = Mathf.Max(0.3f, fVar2);
            MCNNLLAFLNI = fVar2;
            if ((this_00) != (null))
            {
                this_00.SetDimmed(fVar2);
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
        }
    }

    public void UpdateStage(StageIndex AGIPMJPHLMJ)
    {
        int BIAOMOGDAED;
        bool bVar1;
        ComplexType GVar2;
        GameInfo pGVar3;
        TableManager this_00;
        bool uVar5;
        MeshRenderer x;
        Material this_01;
        GameObject BGPFPBHEKJL;
        Texture[] pTVar6;
        ChapterStr[] pGVar7;

        pGVar7 = this.FGDEHJDFLPB;
        pGVar3 = GameInfo.Instance;
        GVar2 = pGVar3.CurrentComplex;
        BIAOMOGDAED = pGVar7[(int)GVar2].mID;
        this_00 = TableManager.Instance;
        var GStack_278 = this_00.GetStage(BIAOMOGDAED, AGIPMJPHLMJ);
        var GStack_148 = GStack_278;
        uVar5 = Inlined.FUN_01b28bac(GStack_148);
        if (uVar5 && ((this.LGFCCOFMCME) != (null)) && LGFCCOFMCME.ContainsKey((int)AGIPMJPHLMJ))
        {
            x = this.LGFCCOFMCME[(int)AGIPMJPHLMJ];
            bVar1 = x == null;
            if (!(bVar1))
            {
                pGVar3 = GameInfo.Instance;
                var GStack_278_1 = pGVar3.GetStageInProgress(GStack_148.mID);
                var pSStack_180 = GStack_278_1;
                uVar5 = Inlined.FUN_01a269d0(pSStack_180);
                if (!uVar5 || pSStack_180.mRank == BattleRank.None)
                {
                    bVar1 = false;
                }
                else
                {
                    this_01 = x.material;
                    pTVar6 = this.CFMPGJDHJFO;
                    this_01.mainTexture = pTVar6[(int)pSStack_180.mRank];
                    bVar1 = true;
                }
                BGPFPBHEKJL = x.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar1);
            }
        }
        return;
    }

    public IEnumerator WaitFx(Action action)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        Action this_00;
        UI_WorldMap_Planet pUVar3;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            if ((iVar1) == (2))
            {
                this_00 = action;
                DKPPOLODFOJ = -(1);
                if ((this_00) == (null))
                {
                    yield break;
                }
                this_00.Invoke();
                yield break;
            }
            else
            {
                pUVar3 = this;
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    HNDLHAEMIJF = pUVar3.KDMFJOENAKA;
                    DKPPOLODFOJ = 2;
                }
                else
                {
                    if ((iVar1) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    HNDLHAEMIJF = pUVar3.JPOMJDABIJM;
                    DKPPOLODFOJ = 1;
                }
                yield return HNDLHAEMIJF;
                continue;
            }
        }
    }
}