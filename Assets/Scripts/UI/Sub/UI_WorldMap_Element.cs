using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_WorldMap_Element : BaseSubUI
{
    private const int CJGCAIBKFEA = 99;
    private const int PEBAJJOPLFA = 110;
    private const float HMFJCGKGGGN = 0.18f;
    private const float OJLIDCIJHKO = 0.05f;
    private WaitForSeconds DDPMICDDFGM;
    private Transform NAMHNOMGBHL;
    private GameObject PKINAHBMCLA;
    private UILabel HMGMLAPEKHK;
    private UIPlayTween GOEDOAGHGEA;
    private GameDefine.ChapterIndex GCPCNILHNIM;
    private GameDefine.ChapterIndex NHNBODKBFMK;
    private GameDefine.ComplexType NLMKBIHJNNB;
    private GameDefine.ComplexType FPGFFMKJKOA;
    private bool LECAOCEBIEL;
    private int EJFOMAIPCKO;
    private WaitForSeconds[] BFIBNKOEHGA;
    private Dictionary<GameDefine.ChapterIndex, Dictionary<GameDefine.ComplexType, ChapterElement>> HOHMANIMGEB;
    private Dictionary<GameDefine.StageIndex, Transform> BJLGIFCHPNK;
    private TweenRotation[] GGLEDIOGALJ;
    private UISprite[] PKLGJMDEMJD;

    private struct ChapterElement
    {
        public GameObject mGoBoss;
        public Animator mBossAnimator;
        public Material[] mBossMaterials;
        public float mBossFxDelay;
        public float mBossFxDuration;
    }

    public override void Awake()
    {
        int uVar1;
        bool bVar2;
        Transform pTVar3;
        GameObject pGVar4;
        WaitForSeconds pWVar5;
        UIPlayTween[] pUVar7;
        string n;
        TweenRotation x;
        UISprite pUVar8;
        int uVar10;
        WaitForSeconds[] pWVar11;
        TweenRotation[] pTVar12;
        UISprite[] pUVar13;
        UIPlayTween pUVar14;
        int lVar15;
        StageIndex GStack_64;

        base.Awake();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("UIRoot/Stage9/base/Tag");
        UIUtilityClass.SetTextImageSprite_1(pTVar3);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("UIRoot");
        pGVar4 = pTVar3.gameObject;
        this.PKINAHBMCLA = pGVar4;
        pWVar11 = this.BFIBNKOEHGA;
        pWVar5 = new(5.0f);
        pWVar11[0] = pWVar5;
        pWVar11 = this.BFIBNKOEHGA;
        pWVar5 = new(6.0f);
        pWVar11[1] = pWVar5;
        pWVar11 = this.BFIBNKOEHGA;
        pWVar5 = new(7.0f);
        pWVar11[2] = pWVar5;
        pWVar11 = this.BFIBNKOEHGA;
        pWVar5 = new(8.0f);
        pWVar11[3] = pWVar5;
        pWVar11 = this.BFIBNKOEHGA;
        pWVar5 = new(9.0f);
        pWVar11[4] = pWVar5;
        pUVar7 = this.PKINAHBMCLA.GetComponentsInChildren<UIPlayTween>();
        uVar10 = 0;
        while (true)
        {
            if ((pUVar7.Length) <= (uVar10))
            {
                break;
            }
            pUVar14 = pUVar7[uVar10];
            if ((pUVar14.tweenGroup) == (99))
            {
                this.GOEDOAGHGEA = pUVar7[uVar10];
            }
            uVar10 = (uVar10) + (1);
        }
        lVar15 = 0;
        do
        {
            uVar1 = (lVar15) + (1);
            pTVar3 = this.PKINAHBMCLA.transform;
            GStack_64 = (StageIndex)uVar1;
            n = UtilityClass.StrFormat("Stage{0}", uVar1);
            pTVar3 = pTVar3.Find(n);
            bVar2 = pTVar3 == null;
            if (!(bVar2))
            {
                x = pTVar3.GetComponent<TweenRotation>();
                bVar2 = x != null;
                if (bVar2)
                {
                    pTVar12 = this.GGLEDIOGALJ;
                    pTVar12[(lVar15) + (1)] = x;
                    pTVar12 = this.GGLEDIOGALJ;
                    pTVar12[(lVar15) + (1)].duration = 0.18f;
                    pTVar12 = this.GGLEDIOGALJ;
                    pTVar12[(lVar15) + (1)].tweenGroup = 0x6e;
                    pTVar12 = this.GGLEDIOGALJ;
                    pTVar12[(lVar15) + (1)].ignoreTimeScale = false;
                    pTVar12 = this.GGLEDIOGALJ;
                    pTVar12[(lVar15) + (1)].style = 0;
                    pTVar12 = this.GGLEDIOGALJ;
                    pTVar12[(lVar15) + (1)].delay = 0.0f;
                    pTVar12 = this.GGLEDIOGALJ;
                    pUVar13 = this.PKLGJMDEMJD;
                    pUVar8 = pTVar12[(lVar15) + (1)].GetComponentInChildren<UISprite>();
                    pUVar13[(lVar15) + (1)] = pUVar8;
                    this.ChangeStageIcon(this.LECAOCEBIEL, (StageIndex)uVar1);
                }
            }
            lVar15 = (lVar15) + (1);
            if ((lVar15) == (9))
            {
                return;
            }
        } while (true);
    }

    public new void OnDestroy()
    {
        this.StopAllCoroutines();
        return;
    }

    public void Init(Action<ChapterIndex> AOJJDLLIICM)
    {
        Vector3 value;
        Vector3 value_00;
        Vector3 value_01;
        Vector3 value_02;
        List<int> pLVar2;
        bool bVar3;
        GameDefine.ChapterGroup GVar4;
        int iVar6;
        int iVar7;
        Transform pTVar8;
        GameObject BGPFPBHEKJL;
        TableManager pTVar9;
        GameInfo pGVar10;
        bool uVar11;
        UPResourceManager pUVar12;
        GameObject pOVar13;
        Transform pTVar14;
        Animator pMVar15;
        SkinnedMeshRenderer[] pUVar16;
        Material[] pMVar17;
        Material pMVar19;
        TweenScale pTVar21;
        Dictionary<ComplexType, ChapterElement> pDVar22;
        UILabel pUVar23;
        string pSVar24;
        int uVar26;
        int iVar27;
        Dictionary<ChapterIndex, Dictionary<ComplexType, ChapterElement>> pDVar28;
        ChapterIndex LEOPLJIKEPI;
        float fVar30;
        float fVar31;
        PlacementTableStr GVar32;
        Quaternion QVar33;

        pTVar8 = this.transform;
        pTVar8 = pTVar8.Find("UIRoot/Position_Light");
        this.NAMHNOMGBHL = pTVar8;
        BGPFPBHEKJL = pTVar8.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        pTVar8 = this.transform;
        pTVar8 = pTVar8.Find("UIRoot/Stage9/base");
        if ((LocalPlayerData.mSeason2) == (false))
        {
            pTVar9 = TableManager.Instance;
            bVar3 = pTVar9.IsBlockedFunctionControl("season2map");
            if (bVar3)
            {
                LEOPLJIKEPI = GameDefine.ChapterIndex.Chapter1;
                do
                {
                    var IVar29 = 1;
                    do
                    {
                        pTVar9 = TableManager.Instance;
                        var auStack_960 = pTVar9.GetChapter(GameDefine.ChapterType.NormalBattle, LEOPLJIKEPI, (ComplexType)IVar29);
                        var GStack_418 = auStack_960;
                        uVar11 = Inlined.FUN_01a25100(GStack_418);
                        if (!uVar11)
                        {
                            break;
                        }
                        pTVar9 = TableManager.Instance;
                        var auStack_600 = pTVar9.GetStage(GStack_418.mID, GameDefine.StageIndex.Stage9);
                        var auStack_468 = auStack_600;
                        pLVar2 = auStack_600.mRoundTableIDList;
                        pTVar9 = TableManager.Instance;
                        var auStack_650 = auStack_468;
                        iVar7 = pLVar2.Count;
                        var auStack_c90 = auStack_650;
                        GVar32 = pTVar9.GetPlacementTable(auStack_c90, (iVar7) + (-(1)));
                        pTVar9 = TableManager.Instance;
                        var auStack_960_3 = GVar32.mCharacterPlacementList[0];
                        var GStack_a18 = pTVar9.GetCharacterTable(auStack_960_3.mCharacterTableID);
                        iVar7 = GStack_a18.mID;
                        pTVar9 = TableManager.Instance;
                        var GStack_aa0 = pTVar9.GetCharRscTable(iVar7);
                        pSVar24 = GStack_aa0.mPortraitDirection;
                        pUVar12 = UPResourceManager.Instance;
                        pOVar13 = pUVar12.LoadResource<GameObject>(pSVar24, null, -(1), null, UPSoundManager.Type.None);
                        bVar3 = pOVar13 != null;
                        if (bVar3)
                        {
                            pTVar14 = pOVar13.transform;
                            pTVar14.parent = pTVar8;
                            pMVar15 = pOVar13.GetComponentInChildren<Animator>();
                            bVar3 = pMVar15 != null;
                            if (bVar3)
                            {
                                pUVar16 = pOVar13.GetComponentsInChildren<SkinnedMeshRenderer>();
                                if ((pUVar16) == (null))
                                {
                                    pMVar17 = null;
                                }
                                else
                                {
                                    pMVar17 = new Material[pUVar16.Length];
                                    var iVar25 = pUVar16.Length;
                                    if ((0) < (iVar25))
                                    {
                                        uVar26 = 0;
                                        do
                                        {
                                            pMVar19 = pUVar16[uVar26].material;
                                            pMVar17[uVar26] = pMVar19;
                                            iVar25 = pUVar16.Length;
                                            uVar26 = (uVar26) + (1);
                                        } while ((uVar26) < (iVar25));
                                    }
                                }
                                pTVar21 = pTVar8.GetComponentInChildren<TweenScale>();
                                fVar31 = pTVar21.duration;
                                fVar30 = pTVar21.delay;
                                pTVar14 = pOVar13.transform;
                                QVar33 = Quaternion.Euler(0.0f, 180.0f, 0.0f);
                                pTVar14.localRotation = QVar33;
                                pTVar14 = pOVar13.transform;
                                value = new(20, 20, 1);
                                pTVar14.localScale = value;
                                pTVar14 = pOVar13.transform;
                                value_01 = new(0, 0, -40);
                                pTVar14.localPosition = value_01;
                            }
                            else
                            {
                                LogClass.DebugLogError("ë³´ì?¤ í?¬í?¸ë ?ì?´í?¸ ì??ì??!", null);
                                pMVar15 = null;
                                pMVar17 = null;
                                fVar31 = 0.0f;
                                fVar30 = 0.0f;
                            }
                            UtilityClass.SetActiveSafe(pOVar13, false);
                            bVar3 = this.HOHMANIMGEB.ContainsKey(LEOPLJIKEPI);
                            if (!(bVar3))
                            {
                                pDVar28 = this.HOHMANIMGEB;
                                pDVar22 = new();
                                pDVar28[LEOPLJIKEPI] = pDVar22;
                            }
                            pDVar22 = this.HOHMANIMGEB[LEOPLJIKEPI];
                            var auStack_960_2 = new ChapterElement()
                            {
                                mGoBoss = pOVar13,
                                mBossAnimator = pMVar15,
                                mBossMaterials = pMVar17,
                                mBossFxDelay = fVar31,
                                mBossFxDuration = fVar30
                            };
                            pDVar22[(ComplexType)IVar29] = auStack_960_2;
                        }
                        IVar29 = (IVar29) + (1);
                    } while ((IVar29) != (4));
                    LEOPLJIKEPI = (LEOPLJIKEPI) + 1;
                } while ((LEOPLJIKEPI) != (GameDefine.ChapterIndex.Chapter9));
            }
            else
            {
                pTVar9 = TableManager.Instance;
                pGVar10 = GameInfo.Instance;
                GVar4 = pGVar10.CurrentChapterGroup;
                var IVar5 = pTVar9.GetStartChapterIndex(GVar4);
                pTVar9 = TableManager.Instance;
                pGVar10 = GameInfo.Instance;
                GVar4 = pGVar10.CurrentChapterGroup;
                iVar6 = pTVar9.GetChapterMaxCount(GVar4);
                if ((0) < (iVar6))
                {
                    iVar27 = 0;
                    do
                    {
                        var IVar29 = 1;
                        do
                        {
                            pTVar9 = TableManager.Instance;
                            var auStack_960 = pTVar9.GetChapter(GameDefine.ChapterType.NormalBattle, IVar5, (ComplexType)IVar29);
                            var GStack_128 = auStack_960;
                            uVar11 = Inlined.FUN_01a25100(GStack_128);
                            if (!uVar11)
                            {
                                break;
                            }
                            pTVar9 = TableManager.Instance;
                            var auStack_600 = pTVar9.GetStage(GStack_128.mID, GameDefine.StageIndex.Stage9);
                            var auStack_178 = auStack_600;
                            pLVar2 = auStack_600.mRoundTableIDList;
                            pTVar9 = TableManager.Instance;
                            var auStack_650 = auStack_178;
                            iVar7 = pLVar2.Count;
                            var auStack_7e8 = auStack_650;
                            GVar32 = pTVar9.GetPlacementTable(auStack_7e8, (iVar7) + (-(1)));
                            pTVar9 = TableManager.Instance;
                            var auStack_960_1 = GVar32.mCharacterPlacementList[0];
                            var GStack_a18 = pTVar9.GetCharacterTable(auStack_960_1.mCharacterTableID);
                            iVar7 = GStack_a18.mID;
                            pTVar9 = TableManager.Instance;
                            var GStack_aa0 = pTVar9.GetCharRscTable(iVar7);
                            pSVar24 = GStack_aa0.mPortraitDirection;
                            pUVar12 = UPResourceManager.Instance;
                            pOVar13 = pUVar12.LoadResource<GameObject>(pSVar24, null, -(1), null, UPSoundManager.Type.None);
                            bVar3 = pOVar13 != null;
                            if (bVar3)
                            {
                                pTVar14 = pOVar13.transform;
                                pTVar14.parent = pTVar8;
                                pMVar15 = pOVar13.GetComponentInChildren<Animator>();
                                bVar3 = pMVar15 != null;
                                if (bVar3)
                                {
                                    pUVar16 = pOVar13.GetComponentsInChildren<SkinnedMeshRenderer>();
                                    if ((pUVar16) == (null))
                                    {
                                        pMVar17 = null;
                                    }
                                    else
                                    {
                                        pMVar17 = new Material[pUVar16.Length];
                                        var iVar25 = pUVar16.Length;
                                        if ((0) < (iVar25))
                                        {
                                            uVar26 = 0;
                                            do
                                            {
                                                pMVar19 = pUVar16[uVar26].material;
                                                pMVar17[uVar26] = pMVar19;
                                                iVar25 = pUVar16.Length;
                                                uVar26 = (uVar26) + (1);
                                            } while ((uVar26) < (iVar25));
                                        }
                                    }
                                    pTVar21 = pTVar8.GetComponentInChildren<TweenScale>();
                                    fVar30 = pTVar21.duration;
                                    fVar31 = pTVar21.delay;
                                    pTVar14 = pOVar13.transform;
                                    QVar33 = Quaternion.Euler(0.0f, 180.0f, 0.0f);
                                    pTVar14.localRotation = QVar33;
                                    pTVar14 = pOVar13.transform;
                                    value_00 = new(20, 20, 1);
                                    pTVar14.localScale = value_00;
                                    pTVar14 = pOVar13.transform;
                                    value_02 = new(0, 0, -30);
                                    pTVar14.localPosition = value_02;
                                }
                                else
                                {
                                    LogClass.DebugLogError("ë³´ì?¤ í?¬í?¸ë ?ì?´í?¸ ì??ì??!", null);
                                    pMVar15 = null;
                                    pMVar17 = null;
                                    fVar30 = 0.0f;
                                    fVar31 = 0.0f;
                                }
                                UtilityClass.SetActiveSafe(pOVar13, false);
                                bVar3 = this.HOHMANIMGEB.ContainsKey(IVar5);
                                if (!(bVar3))
                                {
                                    pDVar28 = this.HOHMANIMGEB;
                                    pDVar22 = new();
                                    pDVar28[IVar5] = pDVar22;
                                }
                                pDVar22 = this.HOHMANIMGEB[IVar5];
                                var auStack_960_2 = new ChapterElement()
                                {
                                    mGoBoss = pOVar13,
                                    mBossAnimator = pMVar15,
                                    mBossMaterials = pMVar17,
                                    mBossFxDelay = fVar30,
                                    mBossFxDuration = fVar31
                                };
                                pDVar22[(ComplexType)IVar29] = auStack_960_2;
                            }
                            IVar29 = (IVar29) + (1);
                        } while ((IVar29) != (4));
                        IVar5 = (IVar5) + (1);
                        iVar27 = (iVar27) + (1);
                    } while ((iVar27) != (iVar6));
                }
            }
        }
        else
        {
            pTVar9 = TableManager.Instance;
            pGVar10 = GameInfo.Instance;
            GVar4 = pGVar10.CurrentChapterGroup;
            var IVar5 = pTVar9.GetStartChapterIndex(GVar4);
            pTVar9 = TableManager.Instance;
            pGVar10 = GameInfo.Instance;
            GVar4 = pGVar10.CurrentChapterGroup;
            iVar6 = pTVar9.GetChapterMaxCount(GVar4);
            if ((0) < (iVar6))
            {
                iVar27 = 0;
                do
                {
                    var IVar29 = 1;
                    do
                    {
                        pTVar9 = TableManager.Instance;
                        var auStack_960 = pTVar9.GetChapter(GameDefine.ChapterType.NormalBattle, IVar5, (ComplexType)IVar29);
                        var GStack_418 = auStack_960;
                        uVar11 = Inlined.FUN_01a25100(GStack_418);
                        if (!uVar11)
                        {
                            break;
                        }
                        pTVar9 = TableManager.Instance;
                        var auStack_600 = pTVar9.GetStage(GStack_418.mID, GameDefine.StageIndex.Stage9);
                        var auStack_468 = auStack_600;
                        pLVar2 = auStack_600.mRoundTableIDList;
                        pTVar9 = TableManager.Instance;
                        var auStack_650 = auStack_468;
                        iVar7 = pLVar2.Count;
                        var auStack_c90 = auStack_650;
                        GVar32 = pTVar9.GetPlacementTable(auStack_c90, (iVar7) + (-(1)));
                        pTVar9 = TableManager.Instance;
                        var auStack_960_3 = GVar32.mCharacterPlacementList[0];
                        var GStack_a18 = pTVar9.GetCharacterTable(auStack_960_3.mCharacterTableID);
                        iVar7 = GStack_a18.mID;
                        pTVar9 = TableManager.Instance;
                        var GStack_aa0 = pTVar9.GetCharRscTable(iVar7);
                        pSVar24 = GStack_aa0.mPortraitDirection;
                        pUVar12 = UPResourceManager.Instance;
                        pOVar13 = pUVar12.LoadResource<GameObject>(pSVar24, null, -(1), null, UPSoundManager.Type.None);
                        bVar3 = pOVar13 != null;
                        if (bVar3)
                        {
                            pTVar14 = pOVar13.transform;
                            pTVar14.parent = pTVar8;
                            pMVar15 = pOVar13.GetComponentInChildren<Animator>();
                            bVar3 = pMVar15 != null;
                            if (bVar3)
                            {
                                pUVar16 = pOVar13.GetComponentsInChildren<SkinnedMeshRenderer>();
                                if ((pUVar16) == (null))
                                {
                                    pMVar17 = null;
                                }
                                else
                                {
                                    pMVar17 = new Material[pUVar16.Length];
                                    var iVar25 = pUVar16.Length;
                                    if ((0) < (iVar25))
                                    {
                                        uVar26 = 0;
                                        do
                                        {
                                            pMVar19 = pUVar16[uVar26].material;
                                            pMVar17[uVar26] = pMVar19;
                                            iVar25 = pUVar16.Length;
                                            uVar26 = (uVar26) + (1);
                                        } while ((uVar26) < (iVar25));
                                    }
                                }
                                pTVar21 = pTVar8.GetComponentInChildren<TweenScale>();
                                fVar31 = pTVar21.duration;
                                fVar30 = pTVar21.delay;
                                pTVar14 = pOVar13.transform;
                                QVar33 = Quaternion.Euler(0.0f, 180.0f, 0.0f);
                                pTVar14.localRotation = QVar33;
                                pTVar14 = pOVar13.transform;
                                value = new(20, 20, 1);
                                pTVar14.localScale = value;
                                pTVar14 = pOVar13.transform;
                                value_01 = new(0, 0, -40);
                                pTVar14.localPosition = value_01;
                            }
                            else
                            {
                                LogClass.DebugLogError("ë³´ì?¤ í?¬í?¸ë ?ì?´í?¸ ì??ì??!", null);
                                pMVar15 = null;
                                pMVar17 = null;
                                fVar31 = 0.0f;
                                fVar30 = 0.0f;
                            }
                            UtilityClass.SetActiveSafe(pOVar13, false);
                            bVar3 = this.HOHMANIMGEB.ContainsKey(IVar5);
                            if (!(bVar3))
                            {
                                pDVar28 = this.HOHMANIMGEB;
                                pDVar22 = new();
                                pDVar28[IVar5] = pDVar22;
                            }
                            pDVar22 = this.HOHMANIMGEB[IVar5];
                            var auStack_960_2 = new ChapterElement()
                            {
                                mGoBoss = pOVar13,
                                mBossAnimator = pMVar15,
                                mBossMaterials = pMVar17,
                                mBossFxDelay = fVar31,
                                mBossFxDuration = fVar30
                            };
                            pDVar22[(ComplexType)IVar29] = auStack_960_2;
                        }
                        IVar29 = (IVar29) + (1);
                    } while ((IVar29) != (4));
                    IVar5 = (IVar5) + (1);
                    iVar27 = (iVar27) + (1);
                } while ((iVar27) != (iVar6));
            }
        }
        pTVar8 = this.transform;
        pTVar8 = pTVar8.Find("UIRoot/Chapter_Title/Label_Title");
        if ((pTVar8) != (null))
        {
            pUVar23 = pTVar8.GetComponent<UILabel>();
            this.HMGMLAPEKHK = pUVar23;
            var IVar5_1 = 1;
            do
            {
                pSVar24 = UtilityClass.StrFormat("UIRoot/Stage{0}", IVar5_1);
                pTVar8 = this.transform;
                pTVar8 = pTVar8.Find(pSVar24);
                bVar3 = pTVar8 != null;
                if (bVar3)
                {
                    this.BJLGIFCHPNK[(StageIndex)IVar5_1] = pTVar8;
                }
                IVar5_1 = (IVar5_1) + (1);
            } while ((IVar5_1) != (10));
            return;
        }
    }


    public void Show()
    {
        int DKFIDMMMPEN;
        bool bVar2;
        bool bVar3;
        GameInfo pGVar4;
        UnityEngine.Component pCVar5;
        Transform pTVar7;
        Dictionary<ComplexType, ChapterElement> pDVar8;
        IEnumerator pIVar9;
        TableManager pTVar10;
        Transform this_00;
        TweenPosition[] pSVar11;
        GameObject pGVar14;
        int uVar15;
        TweenPosition this_01;
        int uVar16;
        TweenRotation[] pTVar17;
        TweenRotation x;
        TweenPosition pSVar18;
        int iVar19;
        int lVar20;
        Vector3 VVar21;
        Vector3 VVar22;
        Quaternion value;
        ChapterElement GStack_188;

        pGVar14 = this.PKINAHBMCLA;
        UtilityClass.SetActiveSafe(pGVar14, true);
        this.LECAOCEBIEL = true;
        pGVar4 = GameInfo.Instance;
        bVar2 = pGVar4.IsValidChapter(this.GCPCNILHNIM, this.NLMKBIHJNNB);
        lVar20 = 5;
        do
        {
            uVar15 = (lVar20 - 4);
            pCVar5 = this.BJLGIFCHPNK[(StageIndex)uVar15];
            pGVar14 = pCVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar14, bVar2);
            pTVar17 = this.GGLEDIOGALJ;
            x = pTVar17[lVar20 - 4];
            bVar3 = x != null;
            if (bVar3)
            {
                pTVar17 = this.GGLEDIOGALJ;
                pTVar7 = pTVar17[lVar20 - 4].transform;
                VVar21 = Vector3.zero;
                value = Quaternion.Euler(VVar21);
                pTVar7.localRotation = value;
                pTVar17 = this.GGLEDIOGALJ;
                pTVar17[lVar20 - 4].enabled = false;
            }
            this.ChangeStageIcon(this.LECAOCEBIEL, (StageIndex)uVar15);
            lVar20 = (lVar20) + (1);
        } while ((lVar20) != 14);
        this.GOEDOAGHGEA.Play(true);
        pGVar14 = this.NAMHNOMGBHL.gameObject;
        UtilityClass.SetActiveSafe(pGVar14, false);
        pDVar8 = this.HOHMANIMGEB[this.NHNBODKBFMK];
        GStack_188 = pDVar8[this.FPGFFMKJKOA];
        UtilityClass.SetActiveSafe(GStack_188.mGoBoss, false);
        if (bVar2)
        {
            pDVar8 = this.HOHMANIMGEB[this.GCPCNILHNIM];
            GStack_188 = pDVar8[this.NLMKBIHJNNB];
            pGVar14 = GStack_188.mGoBoss;
            var IVar13 = 1;
            UtilityClass.SetActiveSafe(pGVar14, true);
            pIVar9 = this.TransBossFx(true);
            this.StartCoroutine(pIVar9);
            do
            {
                pTVar7 = this.BJLGIFCHPNK[(StageIndex)IVar13];
                pTVar7 = pTVar7.Find("base/Light");
                bVar2 = pTVar7 != null;
                if (bVar2)
                {
                    pGVar14 = pTVar7.gameObject;
                    UtilityClass.SetActiveSafe(pGVar14, false);
                }
                IVar13 = (IVar13) + (1);
            } while ((IVar13) != (10));
            pTVar10 = TableManager.Instance;
            var GStack_188_1 = pTVar10.GetChapter(GameDefine.ChapterType.NormalBattle, this.GCPCNILHNIM, this.NLMKBIHJNNB);
            uVar16 = GStack_188_1.mID;
            iVar19 = -9;
            do
            {
                pTVar10 = TableManager.Instance;
                var GStack_188_2 = pTVar10.GetStage(uVar16, (StageIndex)(iVar19 + 10));
                DKFIDMMMPEN = GStack_188_2.mID;
                pGVar4 = GameInfo.Instance;
                bVar2 = pGVar4.IsClearedStage(DKFIDMMMPEN, true);
                if (!(bVar2))
                {
                    IVar13 = (iVar19) + (10);
                    pTVar7 = this.BJLGIFCHPNK[(StageIndex)IVar13];
                    pTVar7 = pTVar7.Find("base/Light");
                    bVar2 = pTVar7 != null;
                    if (bVar2)
                    {
                        pGVar14 = pTVar7.gameObject;
                        UtilityClass.SetActiveSafe(pGVar14, true);
                    }
                    pGVar14 = this.NAMHNOMGBHL.gameObject;
                    UtilityClass.SetActiveSafe(pGVar14, true);
                    pTVar7 = this.NAMHNOMGBHL;
                    this_00 = this.BJLGIFCHPNK[(StageIndex)IVar13];
                    VVar22 = this_00.position;
                    var auVar1 = iVar19 == -1 ? 0.15f : 0.115f;
                    VVar21 = new(0, auVar1, 0);
                    VVar21 = VVar22 - VVar21;
                    VVar22 = new(0, 0.01f, 0);
                    VVar21 = VVar21 + VVar22;
                    pTVar7.position = VVar21;
                    if ((iVar19) != -1)
                    {
                        pCVar5 = this.BJLGIFCHPNK[(StageIndex)IVar13];
                        pSVar11 = pCVar5.GetComponentsInChildren<TweenPosition>(true);
                        uVar16 = 0;
                        while (true)
                        {
                            if ((pSVar11.Length) <= (uVar16))
                            {
                                this_01 = null;
                                bVar2 = this_01 == null;
                                if (bVar2)
                                {
                                    pTVar7 = this.BJLGIFCHPNK[(StageIndex)IVar13];
                                    pTVar7 = pTVar7.Find("base");
                                    pGVar14 = pTVar7.gameObject;
                                    this_01 = pGVar14.AddComponent<TweenPosition>();
                                    this_01.from = new(0, 30, 0);
                                    this_01.to = new(0, 5, 0);
                                    this_01.duration = 0.7f;
                                    this_01.method = UITweener.Method.EaseIn;
                                    this_01.style = UITweener.Style.PingPong;
                                    this_01.tweenGroup = 0x4d;
                                    this_01.enabled = true;
                                }
                                this_01.PlayForward();
                                pIVar9 = this.StartRollingStageMark();
                                this.StartCoroutine(pIVar9);
                                return;
                            }
                            pSVar18 = pSVar11[uVar16];
                            if ((pSVar18.tweenGroup) == (0x4d))
                            {
                                this_01 = pSVar11[uVar16];
                                bVar2 = this_01 == null;
                                if (bVar2)
                                {
                                    pTVar7 = this.BJLGIFCHPNK[(StageIndex)IVar13];
                                    pTVar7 = pTVar7.Find("base");
                                    pGVar14 = pTVar7.gameObject;
                                    this_01 = pGVar14.AddComponent<TweenPosition>();
                                    this_01.from = new(0, 30, 0);
                                    this_01.to = new(0, 5, 0);
                                    this_01.duration = 0.7f;
                                    this_01.method = UITweener.Method.EaseIn;
                                    this_01.style = UITweener.Style.PingPong;
                                    this_01.tweenGroup = 0x4d;
                                    this_01.enabled = true;
                                }
                                this_01.PlayForward();
                                pIVar9 = this.StartRollingStageMark();
                                this.StartCoroutine(pIVar9);
                                return;
                            }
                            uVar16 = (uVar16) + (1);
                        }
                    }
                    break;
                }
                iVar19 = (iVar19) + (1);
            } while ((iVar19) != (0));
        }
        pIVar9 = this.StartRollingStageMark();
        this.StartCoroutine(pIVar9);
        return;
    }


    public UI_WorldMap_Element()
    {
        WaitForSeconds this_00;
        WaitForSeconds[] pWVar1;
        Dictionary<ChapterIndex, Dictionary<ComplexType, ChapterElement>> this_01;
        Dictionary<StageIndex, Transform> this_02;
        TweenRotation[] pTVar2;
        UISprite[] pUVar3;

        this_00 = new(4.9f);
        this.DDPMICDDFGM = this_00;
        pWVar1 = new WaitForSeconds[5];
        this.BFIBNKOEHGA = pWVar1;
        this_01 = new();
        this.HOHMANIMGEB = this_01;
        this_02 = new();
        this.BJLGIFCHPNK = this_02;
        pTVar2 = new TweenRotation[10];
        this.GGLEDIOGALJ = pTVar2;
        pUVar3 = new UISprite[10];
        this.PKLGJMDEMJD = pUVar3;
        return;
    }

    public void BatchMarks(Vector3[] ALDEEDKDKOK)
    {
        ulong uVar1;
        Vector3 value;
        Vector3 value_00;
        bool bVar5;
        Transform pTVar7;
        Transform pTVar8;
        IEnumerator routine;
        ulong uVar9;
        Vector3 pfVar10;
        float fVar14;
        Vector3 VVar15;
        Vector3 other_00;
        Vector3 VStack_b0;
        Vector3 VStack_a0;
        Vector3 a;

        if (((ALDEEDKDKOK) != (null)) && ((ALDEEDKDKOK.Length) != (0)))
        {
            pfVar10 = ALDEEDKDKOK[0];
            uVar9 = 0;
            do
            {
                pfVar10 = ALDEEDKDKOK[uVar9];
                uVar1 = (uVar9) + (1);
                var key = (StageIndex)uVar1;
                bVar5 = this.BJLGIFCHPNK.ContainsKey(key);
                if (bVar5)
                {
                    a.y = (pfVar10).y;
                    a.x = (pfVar10).x;
                    fVar14 = pfVar10.z;
                    var auVar4 = (uVar9) == (8) ? 0.15f : 0.115f;
                    VStack_a0 = new(0, auVar4, 0);
                    VVar15 = VStack_a0;
                    a.z = fVar14;
                    VVar15 = a + VVar15;
                    pTVar7 = this.BJLGIFCHPNK[key];
                    VStack_a0 = new(VVar15.x, VVar15.y, 0);
                    value_00 = VStack_a0;
                    pTVar7.position = value_00;
                    pTVar7 = this.BJLGIFCHPNK[key];
                    pTVar8 = this.BJLGIFCHPNK[key];
                    VVar15 = pTVar8.localPosition;
                    other_00.x = VVar15.x;
                    pTVar8 = this.BJLGIFCHPNK[key];
                    VVar15 = pTVar8.localPosition;
                    other_00.y = VVar15.y;
                    VStack_b0 = new(other_00.x, other_00.y, 0);
                    value = VStack_b0;
                    pTVar7.localPosition = value;
                }
                uVar9 = uVar1;
            } while ((uVar1) != (9));
            this.StopAllCoroutines();
            routine = this.BossIdle();
            this.StartCoroutine(routine);
        }
        return;
    }

    public void ChangeStageIcon(bool NMLNACMDLHB, StageIndex IDMNGAEOCBB)
    {
        bool bVar1;
        int IPJKHGDPJFJ;
        string LNENGBAHBKI;
        string ppSVar3;
        UISprite[] pUVar4;
        UISprite pUVar5;
        StageIndex GStack_38;
        StageIndex GStack_34;

        pUVar4 = this.PKLGJMDEMJD;
        pUVar5 = pUVar4[(int)IDMNGAEOCBB];
        bVar1 = pUVar5 == null;
        if (!(bVar1))
        {
            pUVar4 = this.PKLGJMDEMJD;
            pUVar5 = pUVar4[(int)IDMNGAEOCBB];
            if (NMLNACMDLHB)
            {
                GStack_34 = IDMNGAEOCBB;
                IPJKHGDPJFJ = (int)GStack_34;
                ppSVar3 = "ui_stage_tile_{0}";
            }
            else
            {
                GStack_38 = IDMNGAEOCBB;
                IPJKHGDPJFJ = (int)GStack_38;
                ppSVar3 = "ui_stage_tile_{0}_i";
            }
            LNENGBAHBKI = UtilityClass.StrFormat(ppSVar3, IPJKHGDPJFJ);
            pUVar5.spriteName = LNENGBAHBKI;
        }
        return;
    }

    public void Hide(bool LKDBCIIJLKM)
    {
        GameObject pGVar1;
        Transform this_00;
        TweenPosition[] pSVar2;
        IEnumerator routine;
        Behaviour this_01;
        int uVar4;
        TweenPosition pSVar5;

        this.StopAllCoroutines();
        pGVar1 = this.NAMHNOMGBHL.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        this_00 = this.transform;
        pSVar2 = this_00.GetComponentsInChildren<TweenPosition>(true);
        uVar4 = 0;
        while (true)
        {
            if ((pSVar2.Length) <= (uVar4))
            {
                break;
            }
            pSVar5 = pSVar2[uVar4];
            if ((pSVar5.tweenGroup) == (0x4d))
            {
                this_01 = pSVar2[uVar4];
                this_01.enabled = false;
            }
            uVar4 = (uVar4) + (1);
        }
        if (!(LKDBCIIJLKM))
        {
            pGVar1 = this.PKINAHBMCLA;
            UtilityClass.SetActiveSafe(pGVar1, false);
            return;
        }
        this.GOEDOAGHGEA.Play(false);
        routine = this.TransBossFx(false);
        this.StartCoroutine(routine);
        return;
    }

    public void OnEventHandler(UI_WorldMap.EventType OMFLOJFMKNO, int LNENGBAHBKI, int GLENGJKOJPD, Action EGKMHCDECKE)
    {
        int iVar1;
        int iVar2;

        if ((OMFLOJFMKNO) == (UI_WorldMap.EventType.Update))
        {
            iVar1 = (int)this.GCPCNILHNIM;
            iVar2 = (int)this.NLMKBIHJNNB;
            this.GCPCNILHNIM = (ChapterIndex)LNENGBAHBKI;
            this.NHNBODKBFMK = (ChapterIndex)iVar1;
            this.NLMKBIHJNNB = (ComplexType)GLENGJKOJPD;
            this.FPGFFMKJKOA = (ComplexType)iVar2;
            if ((iVar1) == (0))
            {
                this.NHNBODKBFMK = (ChapterIndex)LNENGBAHBKI;
            }
            if ((iVar2) == (0))
            {
                this.FPGFFMKJKOA = (ComplexType)GLENGJKOJPD;
                return;
            }
        }
        return;
    }

    public void SetTitle(string EAIBJKNEMJL, ComplexType LNIJFEPBLEF)
    {
        TableManager this_00;
        string pSVar1;
        string ppSVar2;
        UILabel this_01;

        if ((LNIJFEPBLEF) == (GameDefine.ComplexType.HELL))
        {
            this_00 = TableManager.Instance;
            ppSVar2 = "selectstage_0003";
        }
        else if (LNIJFEPBLEF == GameDefine.ComplexType.HARD)
        {
            this_00 = TableManager.Instance;
            ppSVar2 = "selectstage_0002";
        }
        else
        {
            pSVar1 = string.Empty;
            if ((LNIJFEPBLEF) != (GameDefine.ComplexType.NORMAL))
            {
                this_01 = this.HMGMLAPEKHK;
                pSVar1 = UtilityClass.StrFormat("{0}({1})", EAIBJKNEMJL, pSVar1);
                if ((this_01) != (null))
                {
                    this_01.text = pSVar1;
                    return;
                }
                return;
            }
            this_00 = TableManager.Instance;
            ppSVar2 = "selectstage_0001";
        }
        pSVar1 = this_00.GetDescription(ppSVar2);
        this_01 = this.HMGMLAPEKHK;
        pSVar1 = UtilityClass.StrFormat("{0}({1})", EAIBJKNEMJL, pSVar1);
        if ((this_01) != (null))
        {
            this_01.text = pSVar1;
            return;
        }
    }

    public IEnumerator TransBossFx(bool isForward)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        string name;
        Dictionary<ComplexType, ChapterElement> pDVar3;
        GameInfo this_00;
        WaitForSecondsRealtime this_01;
        Dictionary<ChapterIndex, Dictionary<ComplexType, ChapterElement>> this_02;
        Material this_03;
        Material[] pMVar5;
        UI_WorldMap_Element pUVar6;
        uint uVar7;
        Dictionary<ChapterIndex, Dictionary<ComplexType, ChapterElement>> ppDVar8;
        float fVar9;
        float a;
        float fVar10;
        ChapterElement UStack_158;
        ChapterStr GStack_138;
        ChapterElement UStack_b0;
        ChapterElement UStack_90;

        float FLMHEDDIKDE = 0;
        Material[] HHJALJNPJNJ = null;
        float POJJKHOHLKI = 0;
        float CNIGMMOMIAC = 0;

        while (true) 
        { 
            iVar1 = DKPPOLODFOJ;
            if ((iVar1) == (2))
            {
                fVar10 = FLMHEDDIKDE;
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((iVar1) != (1))
                {
                    if ((iVar1) != (0))
                    {
                        yield break;
                    }
                    pUVar6 = this;
                    DKPPOLODFOJ = -(1);
                    ppDVar8 = pUVar6.HOHMANIMGEB;
                    pDVar3 = ppDVar8[pUVar6.GCPCNILHNIM];
                    UStack_90 = pDVar3[pUVar6.NLMKBIHJNNB];
                    HHJALJNPJNJ = UStack_90.mBossMaterials;
                    pDVar3 = ppDVar8[pUVar6.GCPCNILHNIM];
                    UStack_b0 = pDVar3[pUVar6.NLMKBIHJNNB];
                    this_02 = ppDVar8;
                    this_00 = GameInfo.Instance;
                    GStack_138 = this_00.CurrentChapter;
                    pDVar3 = this_02[(ChapterIndex)GStack_138.mChapter_button];
                    if ((pDVar3) != (null))
                    {
                        UStack_158 = pDVar3[pUVar6.NLMKBIHJNNB];
                        POJJKHOHLKI = UStack_158.mBossFxDuration;
                        this_01 = new(UStack_b0.mBossFxDelay);
                        pMVar5 = HHJALJNPJNJ;
                        if ((pMVar5) == (null))
                        {
                            yield break;
                        }
                        uVar7 = 0;
                        while (true)
                        {
                            if ((pMVar5.Length) <= (uVar7))
                            {
                                HNDLHAEMIJF = this_01;
                                DKPPOLODFOJ = 1;
                                goto _continue;
                            }
                            pMVar5 = HHJALJNPJNJ;
                            if ((pMVar5.Length) <= (uVar7))
                            {
                                break;
                            }
                            fVar10 = 0.0f;
                            if ((isForward) == (false))
                            {
                                fVar10 = 1.0f;
                            }
                            pMVar5[uVar7].SetFloat("_AplhaBlend", fVar10);
                            pMVar5 = HHJALJNPJNJ;
                            uVar7 = (uVar7) + (1);
                        }
                    }
                }
                FLMHEDDIKDE = 0.0f;
                fVar10 = 0.0f;
                DKPPOLODFOJ = -(1);
                CNIGMMOMIAC = (1.0f) / (POJJKHOHLKI);
            }
            fVar9 = Time.deltaTime;
            uVar7 = 0;
            FLMHEDDIKDE = (fVar10) + ((fVar9) * (CNIGMMOMIAC));
            while (true)
            {
                name = "_AplhaBlend";
                if ((HHJALJNPJNJ.Length) <= (uVar7))
                {
                    if ((1.0f) <= (FLMHEDDIKDE))
                    {
                        yield break;
                    }
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 2;
                    goto _continue;
                }
                pMVar5 = HHJALJNPJNJ;
                if ((pMVar5.Length) <= (uVar7))
                {
                    break;
                }
                this_03 = pMVar5[uVar7];
                fVar10 = FLMHEDDIKDE;
                if ((isForward) == (false))
                {
                    fVar9 = 0.0f;
                    a = 1.0f;
                }
                else
                {
                    a = 0.0f;
                    fVar9 = 1.0f;
                }
                fVar10 = Mathf.Lerp(a, fVar9, fVar10);
                this_03.SetFloat(name, fVar10);
                uVar7 = (uVar7) + (1);
            }
        _continue:
            yield return HNDLHAEMIJF; continue;
        }
    }

    public IEnumerator BossIdle()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar2;
        int uVar3;
        GameInfo pGVar4;
        Dictionary<ComplexType, ChapterElement> this_00;
        RandomClass this_01;
        WaitForSeconds pWVar6;
        Dictionary<ChapterIndex, Dictionary<ComplexType, ChapterElement>> this_02;
        WaitForSeconds[] pWVar7;
        UI_WorldMap_Element pUVar8;
        ChapterElement UStack_e8;
        ChapterStr GStack_c8;

        Animator LBLNIIHGENG = null;

        while (true)
        {
            pUVar8 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                LBLNIIHGENG.Play("idle", -(1), 0.0f);
                pWVar7 = pUVar8.BFIBNKOEHGA;
                this_01 = RandomClass.Instance;
                uVar3 = this_01.Random_BaseInt(0, 5, false);
                pWVar6 = pWVar7[uVar3];
                bVar2 = true;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar6;
            }
            else
            {
                if ((DKPPOLODFOJ) == (0))
                {
                    DKPPOLODFOJ = -(1);
                    this_02 = pUVar8.HOHMANIMGEB;
                    pGVar4 = GameInfo.Instance;
                    GStack_c8 = pGVar4.CurrentChapter;
                    this_00 = this_02[(ChapterIndex)GStack_c8.mChapter_button];
                    pGVar4 = GameInfo.Instance;
                    var key = pGVar4.CurrentComplex;
                    UStack_e8 = this_00[key];
                    LBLNIIHGENG = UStack_e8.mBossAnimator;
                    bVar2 = UStack_e8.mBossAnimator == null;
                    if (!(bVar2))
                    {
                        pWVar7 = pUVar8.BFIBNKOEHGA;
                        this_01 = RandomClass.Instance;
                        uVar3 = this_01.Random_BaseInt(0, 5, false);
                        pWVar6 = pWVar7[uVar3];
                        bVar2 = true;
                        DKPPOLODFOJ = 1;
                        HNDLHAEMIJF = pWVar6;
                        yield return HNDLHAEMIJF;
                        continue;
                    }
                }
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

    public IEnumerator StartRollingStageMark()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds pWVar1;
        UI_WorldMap_Element this_00;
        this_00 = this;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00.Forward();
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00) != (null))
                {
                    pWVar1 = this_00.DDPMICDDFGM;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void Forward()
    {
        int uVar1;
        bool bVar2;
        TweenRotation[] pTVar4;
        TweenRotation pTVar5;
        List<EventDelegate> GKMEFHBPPKM;
        int lVar6;
        Vector3 VStack_90;
        Vector3 VStack_80;

        this.EJFOMAIPCKO = 0;
        this.LECAOCEBIEL = !this.LECAOCEBIEL;
        lVar6 = 0;
        do
        {
            pTVar4 = this.GGLEDIOGALJ;
            uVar1 = (lVar6) + (1);
            pTVar5 = pTVar4[(lVar6) + (1)];
            bVar2 = pTVar5 != null;
            if (bVar2)
            {
                pTVar4 = this.GGLEDIOGALJ;
                pTVar5 = pTVar4[(lVar6) + (1)];
                VStack_80 = Vector3.zero;
                pTVar5.from.x = VStack_80.x;
                pTVar5.from.y = VStack_80.y;
                pTVar5.from.z = VStack_80.z;
                pTVar4 = this.GGLEDIOGALJ;
                pTVar5 = pTVar4[(lVar6) + (1)];
                VStack_90 = new(0, 90, 0);
                pTVar5.to.x = VStack_90.x;
                pTVar5.to.y = VStack_90.y;
                pTVar5.to.z = VStack_90.z;
                pTVar4 = this.GGLEDIOGALJ;
                pTVar4[(lVar6) + (1)].delay = (lVar6) * (0.05f);
                var index = (lVar6) + (1);
                pTVar4 = this.GGLEDIOGALJ;
                GKMEFHBPPKM = pTVar4[(lVar6) + (1)].onFinished;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    var this_00 = gameObject;
                    var iStack24 = index;
                    this_00.SendMessage("TweenReverse", iStack24, SendMessageOptions.DontRequireReceiver);
                });
                pTVar4 = this.GGLEDIOGALJ;
                pTVar4[(lVar6) + (1)].ResetToBeginning();
                pTVar4 = this.GGLEDIOGALJ;
                pTVar4[(lVar6) + (1)].PlayForward();
                this.EJFOMAIPCKO = (this.EJFOMAIPCKO) + (1);
            }
            lVar6 = (lVar6) + (1);
            if ((lVar6) == (9))
            {
                return;
            }
        } while (true);
    }
}