using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Summon_Effect : MonoBehaviour
{
    public UI_Summon CAGAMGOHHOE;
    private ECAMERA_STATE FCKJPOKDPIN;
    private Animator KEHELJDFEPA;
    private Animator CEPLLJLCNPA;
    private Dictionary<ECAMERA_STATE, int> EHDOPGELKAO;
    private Dictionary<ETOWER_STATE, int> NCKIBEKBFOL;
    private GameObject KAJAKODPNIH;
    private MonoBehaviour JIGNEDFAMNJ;
    private MeshRenderer GPPKAACMHFE;
    private MeshRenderer OGDPADGCPPG;
    private EffectData ELFOPGAEMPC;
    private List<SummonEffectInfo> EEDKMEAIAKK;
    private List<UI_Video> DBHGLKDEEDL;
    private List<Material> JJJBDICPPML;
    private bool BGKEAMMPHAH;
    private Coroutine LMDDDCLMALB;
    private int MPGGNEFALPA;
    private const float NKKJEJPOPLK = 0.02f;
    private WaitForSeconds GEPBAKMPIHE;
    private WaitForSeconds HPMJOEJILHO;
    private WaitForSeconds CGIIGGNIOBA;
    public float mShaderDimmed;
    private float IIMHELDGMCO;
    private List<MeshRenderer> GAGCKIAGDDJ;

    public struct SummonEffectInfo
    {
        public EffectData mEffStart;
        public EffectData mEffReStart;
        public EffectData mEffPlay;
        public EffectData mEffEnd;
        public EffectData mEffScreen;
    }

    public enum ECAMERA_STATE
    {
        STAND = 0,
        START = 1,
        PLAY_0 = 2,
        PLAY_1 = 3,
        PLAY_2 = 4,
        RESTART = 5,
        RESTART_1 = 6,
        END = 7,
        READY = 8
    }

    public enum ETOWER_STATE
    {
        STAND = 0,
        RESTART = 1,
        START = 2,
        PLAY_0 = 3,
        PLAY_1 = 4,
        PLAY_2 = 5
    }

    public void Awake()
    {
        bool bVar1;
        int iVar2;
        Transform pTVar3;
        Dictionary<ECAMERA_STATE, int> pDVar4;
        Dictionary<ETOWER_STATE, int> pDVar5;
        Animator pUVar6;
        MeshRenderer pUVar6_1;
        Transform pTVar7;
        EffectData pEVar8;
        List<SummonEffectInfo> this_00;
        EffectData pEVar9;
        EffectData pEVar10;
        EffectData pEVar11;
        EffectData pEVar12;
        GameObject this_01;
        MonoBehaviour pUVar13;
        List<Material> pLVar14;
        List<MeshRenderer> pLVar14_1;
        UPResourceManager pUVar15;
        Material pDVar16;
        int index;
        Renderer pRVar17;
        SummonEffectInfo UStack_88;

        pTVar3 = this.transform;
        this.MPGGNEFALPA = 0;
        pDVar4 = new();
        this.EHDOPGELKAO = pDVar4;
        iVar2 = Animator.StringToHash("Base Layer.stand");
        pDVar4.Add(ECAMERA_STATE.STAND, iVar2);
        pDVar4 = this.EHDOPGELKAO;
        iVar2 = Animator.StringToHash("Base Layer.start");
        pDVar4.Add(ECAMERA_STATE.START, iVar2);
        pDVar4 = this.EHDOPGELKAO;
        iVar2 = Animator.StringToHash("Base Layer.play_0");
        pDVar4.Add(ECAMERA_STATE.PLAY_0, iVar2);
        pDVar4 = this.EHDOPGELKAO;
        iVar2 = Animator.StringToHash("Base Layer.play_1");
        pDVar4.Add(ECAMERA_STATE.PLAY_1, iVar2);
        pDVar4 = this.EHDOPGELKAO;
        iVar2 = Animator.StringToHash("Base Layer.play_2");
        pDVar4.Add(ECAMERA_STATE.PLAY_2, iVar2);
        pDVar4 = this.EHDOPGELKAO;
        iVar2 = Animator.StringToHash("Base Layer.restart");
        pDVar4.Add(ECAMERA_STATE.RESTART, iVar2);
        pDVar4 = this.EHDOPGELKAO;
        iVar2 = Animator.StringToHash("Base Layer.restart_1");
        pDVar4.Add(ECAMERA_STATE.RESTART_1, iVar2);
        pDVar4 = this.EHDOPGELKAO;
        iVar2 = Animator.StringToHash("Base Layer.end");
        pDVar4.Add(ECAMERA_STATE.END, iVar2);
        pDVar4 = this.EHDOPGELKAO;
        iVar2 = Animator.StringToHash("Base Layer.ready");
        pDVar4.Add(ECAMERA_STATE.READY, iVar2);
        pDVar5 = new();
        this.NCKIBEKBFOL = pDVar5;
        iVar2 = Animator.StringToHash("Base Layer.stand");
        pDVar5.Add(ETOWER_STATE.STAND, iVar2);
        pDVar5 = this.NCKIBEKBFOL;
        iVar2 = Animator.StringToHash("Base Layer.start");
        pDVar5.Add(ETOWER_STATE.START, iVar2);
        pDVar5 = this.NCKIBEKBFOL;
        iVar2 = Animator.StringToHash("Base Layer.restart");
        pDVar5.Add(ETOWER_STATE.RESTART, iVar2);
        pDVar5 = this.NCKIBEKBFOL;
        iVar2 = Animator.StringToHash("Base Layer.play_0");
        pDVar5.Add(ETOWER_STATE.PLAY_0, iVar2);
        pDVar5 = this.NCKIBEKBFOL;
        iVar2 = Animator.StringToHash("Base Layer.play_1");
        pDVar5.Add(ETOWER_STATE.PLAY_1, iVar2);
        pDVar5 = this.NCKIBEKBFOL;
        iVar2 = Animator.StringToHash("Base Layer.play_2");
        pDVar5.Add(ETOWER_STATE.PLAY_2, iVar2);
        this.FCKJPOKDPIN = 0;
        pUVar6 = pTVar3.GetComponent<Animator>();
        this.KEHELJDFEPA = pUVar6;
        pTVar7 = pTVar3.Find("model_root/summon_tower/summon_mesh");
        pUVar6 = pTVar7.GetComponent<Animator>();
        this.CEPLLJLCNPA = pUVar6;
        pTVar7 = pTVar3.Find("effect_root/crystal_idle");
        pEVar8 = pTVar7.GetComponent<EffectData>();
        this.ELFOPGAEMPC = pEVar8;
        this_00 = new();
        this.EEDKMEAIAKK = this_00;
        pTVar7 = pTVar3.Find("effect_root/crystal_start_0");
        pEVar8 = pTVar7.GetComponent<EffectData>();
        pTVar7 = pTVar3.Find("effect_root/crystal_restart_0");
        pEVar9 = pTVar7.GetComponent<EffectData>();
        pTVar7 = pTVar3.Find("effect_root/crystal_play_0");
        pEVar10 = pTVar7.GetComponent<EffectData>();
        pTVar7 = pTVar3.Find("effect_root/crystal_end_0");
        pEVar11 = pTVar7.GetComponent<EffectData>();
        pTVar7 = pTVar3.Find("effect_root/summon_screen_0");
        UStack_88.mEffScreen = pTVar7.GetComponent<EffectData>();
        UStack_88.mEffStart = pEVar8;
        UStack_88.mEffReStart = pEVar9;
        UStack_88.mEffPlay = pEVar10;
        UStack_88.mEffEnd = pEVar11;
        this.EEDKMEAIAKK.Add(UStack_88);
        pTVar7 = pTVar3.Find("effect_root/crystal_start_1");
        pEVar8 = pTVar7.GetComponent<EffectData>();
        pTVar7 = pTVar3.Find("effect_root/crystal_restart_1");
        pEVar9 = pTVar7.GetComponent<EffectData>();
        pTVar7 = pTVar3.Find("effect_root/crystal_play_1");
        pEVar10 = pTVar7.GetComponent<EffectData>();
        pTVar7 = pTVar3.Find("effect_root/crystal_end_1");
        pEVar11 = pTVar7.GetComponent<EffectData>();
        pTVar7 = pTVar3.Find("effect_root/summon_screen_1");
        pEVar12 = pTVar7.GetComponent<EffectData>();
        UStack_88.mEffStart = pEVar8;
        UStack_88.mEffReStart = pEVar9;
        UStack_88.mEffPlay = pEVar10;
        UStack_88.mEffEnd = pEVar11;
        UStack_88.mEffScreen = pEVar12;
        this.EEDKMEAIAKK.Add(UStack_88);
        pTVar7 = pTVar3.Find("effect_root/crystal_start_1");
        pEVar8 = pTVar7.GetComponent<EffectData>();
        pTVar7 = pTVar3.Find("effect_root/crystal_restart_1");
        pEVar9 = pTVar7.GetComponent<EffectData>();
        pTVar7 = pTVar3.Find("effect_root/crystal_play_2");
        pEVar10 = pTVar7.GetComponent<EffectData>();
        pTVar7 = pTVar3.Find("effect_root/crystal_end_1");
        pEVar11 = pTVar7.GetComponent<EffectData>();
        pTVar7 = pTVar3.Find("effect_root/summon_screen_2");
        pEVar12 = pTVar7.GetComponent<EffectData>();
        UStack_88.mEffStart = pEVar8;
        UStack_88.mEffReStart = pEVar9;
        UStack_88.mEffPlay = pEVar10;
        UStack_88.mEffEnd = pEVar11;
        UStack_88.mEffScreen = pEVar12;
        this.EEDKMEAIAKK.Add(UStack_88);
        pTVar7 = pTVar3.Find("model_root/summon_tower/summon_mesh/root/crystal_point/o_m_summons_crystal");
        this_01 = pTVar7.gameObject;
        this.KAJAKODPNIH = this_01;
        pUVar13 = this_01.GetComponent<MonoBehaviour>();
        this.JIGNEDFAMNJ = pUVar13;
        pTVar7 = pTVar3.Find("model_root/summon_tower/summon_mesh/root/crystal_point/o_m_summons_crystal/summons_crystal00");
        pUVar6_1 = pTVar7.GetComponent<MeshRenderer>();
        this.GPPKAACMHFE = pUVar6_1;
        pTVar7 = pTVar3.Find("model_root/summon_tower/summon_mesh/root/crystal_point/o_m_summons_crystal/summons_crystal01");
        pUVar6_1 = pTVar7.GetComponent<MeshRenderer>();
        this.OGDPADGCPPG = pUVar6_1;
        pLVar14 = new();
        this.JJJBDICPPML = pLVar14;
        pUVar15 = UPResourceManager.Instance;
        pDVar16 = pUVar15.LoadResource<Material>("Object/Material/m_o_summons_crystal_white00", null, -(1), null, UPSoundManager.Type.None);
        this.JJJBDICPPML.Add(pDVar16);
        pUVar15 = UPResourceManager.Instance;
        pDVar16 = pUVar15.LoadResource<Material>("Object/Material/m_o_summons_crystal_white01", null, -(1), null, UPSoundManager.Type.None);
        this.JJJBDICPPML.Add(pDVar16);
        pUVar15 = UPResourceManager.Instance;
        pDVar16 = pUVar15.LoadResource<Material>("Object/Material/m_o_summons_crystal_green00", null, -(1), null, UPSoundManager.Type.None);
        this.JJJBDICPPML.Add(pDVar16);
        pUVar15 = UPResourceManager.Instance;
        pDVar16 = pUVar15.LoadResource<Material>("Object/Material/m_o_summons_crystal_green01", null, -(1), null, UPSoundManager.Type.None);
        this.JJJBDICPPML.Add(pDVar16);
        pUVar15 = UPResourceManager.Instance;
        pDVar16 = pUVar15.LoadResource<Material>("Object/Material/m_o_summons_crystal_gold00", null, -(1), null, UPSoundManager.Type.None);
        this.JJJBDICPPML.Add(pDVar16);
        pUVar15 = UPResourceManager.Instance;
        pDVar16 = pUVar15.LoadResource<Material>("Object/Material/m_o_summons_crystal_gold01", null, -(1), null, UPSoundManager.Type.None);
        this.JJJBDICPPML.Add(pDVar16);
        pRVar17 = this.GPPKAACMHFE;
        pDVar16 = this.JJJBDICPPML[0];
        pRVar17.material = pDVar16;
        pRVar17 = this.OGDPADGCPPG;
        pDVar16 = this.JJJBDICPPML[1];
        pRVar17.material = pDVar16;
        this.IIMHELDGMCO = this.mShaderDimmed;
        pLVar14_1 = new();
        this.GAGCKIAGDDJ = pLVar14_1;
        pTVar3 = pTVar3.Find("model_root/bg_summons_01");
        index = 0;
        while (true)
        {
            iVar2 = pTVar3.childCount;
            if ((iVar2) <= (index))
            {
                return;
            }
            pTVar7 = pTVar3.GetChild(index);
            if ((pTVar7) == (null))
            {
                break;
            }
            pUVar6_1 = pTVar7.GetComponent<MeshRenderer>();
            bVar1 = pUVar6_1 != null;
            if (bVar1)
            {
                this.GAGCKIAGDDJ.Add(pUVar6_1);
            }
            index = (index) + (1);
        }
    }

    public void Start()
    {
        List<UI_Video> this_00;
        Transform pTVar1;
        Transform pTVar2;
        UI_Video pUVar3;

        this_00 = new();
        this.DBHGLKDEEDL = this_00;
        pTVar1 = this.transform;
        pTVar2 = pTVar1.Find("video_root/video_01");
        pUVar3 = pTVar2.GetComponent<UI_Video>();
        this.DBHGLKDEEDL.Add(pUVar3);
        pTVar2 = pTVar1.Find("video_root/video_02");
        pUVar3 = pTVar2.GetComponent<UI_Video>();
        this.DBHGLKDEEDL.Add(pUVar3);
        pTVar1 = pTVar1.Find("video_root/video_03");
        pUVar3 = pTVar1.GetComponent<UI_Video>();
        this.DBHGLKDEEDL.Add(pUVar3);
        return;
    }

    public void Update()
    {
        this.UpdateCameraAnimation();
        this.UpdateShaderDimmed();
        return;
    }

    public UI_Summon_Effect()
    {
        WaitForSeconds pWVar1;

        pWVar1 = new(2.5f);
        this.GEPBAKMPIHE = pWVar1;
        pWVar1 = new(2.0f);
        this.HPMJOEJILHO = pWVar1;
        pWVar1 = new(4.4f);
        this.CGIIGGNIOBA = pWVar1;
        this.mShaderDimmed = 1.0f;
        this.IIMHELDGMCO = 1.0f;
    }

    public void UpdateShaderDimmed()
    {
        int iVar1;
        MeshRenderer this_00;
        Material this_01;
        int index;

        if ((this.mShaderDimmed) != (this.IIMHELDGMCO))
        {
            this.IIMHELDGMCO = this.mShaderDimmed;
            index = 0;
            while (true)
            {
                iVar1 = this.GAGCKIAGDDJ.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                this_00 = this.GAGCKIAGDDJ[index];
                this_01 = this_00.material;
                this_01.SetFloat("_Dimmed", this.mShaderDimmed);
                index = (index) + (1);
            }
        }
        return;
    }

    public void UpdateCameraAnimation()
    {
        int iVar3;
        int iVar4;
        UI_Summon_Effect.ECAMERA_STATE DJGCFHHJPLL;
        float fVar5;
        AnimatorStateInfo AStack_88;
        AnimatorStateInfo AStack_60;

        if (((this.FCKJPOKDPIN) != (0)) && ((this.FCKJPOKDPIN) != ECAMERA_STATE.END))
        {
            AStack_88 = this.KEHELJDFEPA.GetCurrentAnimatorStateInfo(0);
            AStack_60 = AStack_88;
            iVar3 = Inlined.FUN_0160dca8(AStack_60);
            iVar4 = this.EHDOPGELKAO[this.FCKJPOKDPIN];
            if ((iVar3) == (iVar4))
            {
                AStack_88 = this.KEHELJDFEPA.GetCurrentAnimatorStateInfo(0);
                AStack_60 = AStack_88;
                fVar5 = Inlined.FUN_0160dcb0(AStack_60);
                if ((1.0f) <= (fVar5))
                {
                    var uVar1 = FCKJPOKDPIN;
                    if (uVar1 != ECAMERA_STATE.START && uVar1 != ECAMERA_STATE.RESTART && uVar1 != ECAMERA_STATE.RESTART_1)
                    {
                        if (uVar1 != ECAMERA_STATE.PLAY_0 && uVar1 != ECAMERA_STATE.PLAY_1 && uVar1 != ECAMERA_STATE.PLAY_2)
                        {
                            if ((uVar1) != ECAMERA_STATE.READY)
                            {
                                return;
                            }
                            DJGCFHHJPLL = ECAMERA_STATE.STAND;
                        }
                        else
                        {
                            DJGCFHHJPLL = ECAMERA_STATE.END;
                        }
                    }
                    else
                    {
                        iVar3 = this.MPGGNEFALPA;
                        if ((iVar3) == (2))
                        {
                            DJGCFHHJPLL = ECAMERA_STATE.PLAY_2;
                        }
                        else if (iVar3 == 1)
                        {
                            DJGCFHHJPLL = ECAMERA_STATE.PLAY_1;
                        }
                        else
                        {
                            if ((iVar3) != (0))
                            {
                                return;
                            }
                            DJGCFHHJPLL = ECAMERA_STATE.PLAY_0;
                        }
                    }
                    this.PlayAnimationCamera(DJGCFHHJPLL);
                }
            }
        }
        return;
    }

    public void PlayAnimationCamera(UI_Summon_Effect.ECAMERA_STATE DJGCFHHJPLL)
    {
        string ppSVar1;
        string ppSVar2;
        bool bVar3;
        int stateHashName;
        UIManager this_01;
        UI_Video this_02;
        Material value;
        IEnumerator routine;
        GameObject x;
        GameObject pGVar4;
        Renderer pRVar5;
        UI_Summon this_04;
        string NODFIHIECAB;
        Animator this_05;
        Vector3 VVar7;
        Vector2 VVar8;
        SummonEffectInfo UStack_78;

        this.FCKJPOKDPIN = DJGCFHHJPLL;
        if (DJGCFHHJPLL == ECAMERA_STATE.PLAY_0 || DJGCFHHJPLL == ECAMERA_STATE.PLAY_1 || DJGCFHHJPLL == ECAMERA_STATE.PLAY_2)
        {
            UStack_78 = this.EEDKMEAIAKK[this.MPGGNEFALPA];
            VVar7 = Vector3.zero;
            UStack_78.mEffPlay.Play_2(null, string.Empty, VVar7, this.JIGNEDFAMNJ, this.JIGNEDFAMNJ, 1.0f, new(), false, null);
            ppSVar1 = "summon_2.mp4";
            if ((this.MPGGNEFALPA) != (1))
            {
                ppSVar1 = "summon_3.mp4";
            }
            ppSVar2 = "summon_1.mp4";
            if ((this.MPGGNEFALPA) != (0))
            {
                ppSVar2 = ppSVar1;
            }
            NODFIHIECAB = ppSVar2;
            this_01 = UIManager.Instance;
            VVar8 = this_01.GetFullScreenSize();
            this.BGKEAMMPHAH = false;
            this_02 = this.DBHGLKDEEDL[this.MPGGNEFALPA];
            // VVar8
            var vecScreenSize = VVar8;
            this_02.PlaySummonVideo(NODFIHIECAB, () =>
            {
                int stateHashName;
                UI_Video this_00;
                IEnumerator routine;
                Coroutine pCVar1;
                UI_Summon_Effect.ETOWER_STATE DJGCFHHJPLL;
                int OEFDDLGOHAN;
                Animator this_01;

                if ((this.BGKEAMMPHAH) == (false))
                {
                    this.BGKEAMMPHAH = true;
                    if ((this.MPGGNEFALPA) == (0))
                    {
                        DJGCFHHJPLL = ETOWER_STATE.PLAY_0;
                    }
                    else
                    {
                        if ((this.MPGGNEFALPA) == (1))
                        {
                            DJGCFHHJPLL = ETOWER_STATE.PLAY_1;
                        }
                        else
                        {
                            DJGCFHHJPLL = ETOWER_STATE.PLAY_2;
                        }
                    }
                    this.PlayAnimationTower(DJGCFHHJPLL);
                    this_01 = this.KEHELJDFEPA;
                    stateHashName = this.EHDOPGELKAO[this.FCKJPOKDPIN];
                    this_01.CrossFade(stateHashName, 0.02f);
                    this_00 = this.DBHGLKDEEDL[this.MPGGNEFALPA];
                    OEFDDLGOHAN = (int)vecScreenSize.x;
                    this_00.OnSummonVideoPlay(OEFDDLGOHAN, (int)vecScreenSize.y);
                    routine = this.CoroutinePlayScreenEffect();
                    pCVar1 = this.StartCoroutine(routine);
                    this.LMDDDCLMALB = pCVar1;
                }
                return;
            });
        }
        else
        {
            bVar3 = this.EHDOPGELKAO.ContainsKey(DJGCFHHJPLL);
            if (bVar3)
            {
                this_05 = this.KEHELJDFEPA;
                stateHashName = this.EHDOPGELKAO[DJGCFHHJPLL];
                if ((DJGCFHHJPLL) == (ECAMERA_STATE.END))
                {
                    this_05.Play(stateHashName);
                    this.PlayAnimationTower(ETOWER_STATE.STAND);
                    pGVar4 = this.KAJAKODPNIH;
                    UtilityClass.SetActiveSafe(pGVar4, false);
                    pRVar5 = this.GPPKAACMHFE;
                    value = this.JJJBDICPPML[0];
                    pRVar5.material = value;
                    pRVar5 = this.OGDPADGCPPG;
                    var pMVar6 = this.JJJBDICPPML[1];
                    pRVar5.material = pMVar6;
                    this.ResetSummonEffectInfo();
                    this.ResetSummonVideo();
                    this_04 = this.CAGAMGOHHOE;
                    if ((this_04) != (null))
                    {
                        if ((this_04._BBCOFHDGEGI_k__BackingField) == (false))
                        {
                            this_04.EndSummon();
                        }
                        else
                        {
                            this_04.EndSummonTuto();
                        }
                        routine = this.CoroutinePlayEndEffect();
                        this.StartCoroutine(routine);
                        return;
                    }
                    return;
                }
                this_05.CrossFade(stateHashName, 0.02f);
            }
            switch (DJGCFHHJPLL)
            {
                case ECAMERA_STATE.START:
                case ECAMERA_STATE.RESTART:
                case ECAMERA_STATE.RESTART_1:
                    this.CrystalMeshChange();
                    this.ResetSummonEffectInfo();
                    if ((DJGCFHHJPLL) == (ECAMERA_STATE.START))
                    {
                        this.PlayAnimationTower(ETOWER_STATE.START);
                        UStack_78 = this.EEDKMEAIAKK[this.MPGGNEFALPA];
                        VVar7 = Vector3.zero;
                        UStack_78.mEffStart.Play_2(null, string.Empty, VVar7, this.JIGNEDFAMNJ, this.JIGNEDFAMNJ, 1.0f, new(), false, null);
                    }
                    else
                    {
                        this.PlayAnimationTower(ETOWER_STATE.RESTART);
                        UStack_78 = this.EEDKMEAIAKK[this.MPGGNEFALPA];
                        VVar7 = Vector3.zero;
                        UStack_78.mEffReStart.Play_2(null, string.Empty, VVar7, this.JIGNEDFAMNJ, this.JIGNEDFAMNJ, 1.0f, new(), false, null);
                        pGVar4 = this.KAJAKODPNIH;
                        UtilityClass.SetActiveSafe(pGVar4, true);
                    }
                    break;
                case ECAMERA_STATE.END:
                    this.PlayAnimationTower(ETOWER_STATE.STAND);
                    pGVar4 = this.KAJAKODPNIH;
                    UtilityClass.SetActiveSafe(pGVar4, false);
                    pRVar5 = this.GPPKAACMHFE;
                    value = this.JJJBDICPPML[0];
                    pRVar5.material = value;
                    pRVar5 = this.OGDPADGCPPG;
                    var pMVar6 = this.JJJBDICPPML[1];
                    pRVar5.material = pMVar6;
                    this.ResetSummonEffectInfo();
                    this.ResetSummonVideo();
                    this_04 = this.CAGAMGOHHOE;
                    if ((this_04) != (null))
                    {
                        if ((this_04._BBCOFHDGEGI_k__BackingField) == (false))
                        {
                            this_04.EndSummon();
                        }
                        else
                        {
                            this_04.EndSummonTuto();
                        }
                        routine = this.CoroutinePlayEndEffect();
                        this.StartCoroutine(routine);
                        return;
                    }
                    return;
                case ECAMERA_STATE.READY:
                    x = this.KAJAKODPNIH;
                    bVar3 = x != null;
                    if (bVar3)
                    {
                        bVar3 = x.activeSelf;
                        if (!(bVar3))
                        {
                            x.SetActive(true);
                            return;
                        }
                    }
                    return;
            }
        }
        return;
    }

    public IEnumerator CoroutinePlayEndEffect()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        Pawn OEOJJLABFMK;
        Pawn LBGLNKLKCMK;
        List<SummonEffectInfo> pLVar2;
        string ENJMEJBJNEL;
        UI_Summon_Result pUVar3;
        ViewPawn pVVar4;
        UI_Summon_Effect pUVar5;
        Vector3 KPJMPKCIFPB;
        SummonEffectInfo UStack_b0;
        SummonEffectInfo UStack_88;

        while (true)
        {
            pUVar5 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pLVar2 = pUVar5.EEDKMEAIAKK;
                UStack_88 = pLVar2[pUVar5.MPGGNEFALPA];
                UStack_88.mEffEnd.ProcessingTransform();
                pLVar2 = pUVar5.EEDKMEAIAKK;
                UStack_b0 = pLVar2[pUVar5.MPGGNEFALPA];
                bVar1 = false;
                UStack_b0.mEffEnd.IsFollowOnPlaying = false;
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                pLVar2 = pUVar5.EEDKMEAIAKK;
                UStack_88 = pLVar2[pUVar5.MPGGNEFALPA];
                UStack_88.mEffEnd.IsFollowOnPlaying = true;
                pLVar2 = pUVar5.EEDKMEAIAKK;
                UStack_b0 = pLVar2[pUVar5.MPGGNEFALPA];
                ENJMEJBJNEL = String.Empty;
                KPJMPKCIFPB = Vector3.zero;
                pUVar3 = pUVar5.CAGAMGOHHOE.BFKKEOBPMAG;
                pVVar4 = pUVar3.NIJLCLJGDBC;
                OEOJJLABFMK = pVVar4.GetPawnReference();
                pUVar3 = pUVar5.CAGAMGOHHOE.BFKKEOBPMAG;
                pVVar4 = pUVar3.NIJLCLJGDBC;
                LBGLNKLKCMK = pVVar4.GetPawnReference();
                UStack_b0.mEffEnd.Play_2(null, ENJMEJBJNEL, KPJMPKCIFPB, OEOJJLABFMK, LBGLNKLKCMK, 1.0f, new(), false, null);
                bVar1 = true;
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
            }
            else
            {
                bVar1 = false;
            }
            if (bVar1)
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

    public void CrystalMeshChange()
    {
        TableManager this_00;
        Material pDVar1;
        int iVar2;
        Renderer pRVar3;
        List<Material> pLVar4;
        CharacterTableStr GStack_1b8;
        CharacterObj GStack_100;

        GStack_100 = this.CAGAMGOHHOE.GetCurCharacterObj();
        this_00 = TableManager.Instance;
        GStack_1b8 = this_00.GetCharacterTable(GStack_100.mID);
        if ((GStack_1b8.mGrade) < (4))
        {
            pRVar3 = this.GPPKAACMHFE;
            this.MPGGNEFALPA = 0;
            pDVar1 = this.JJJBDICPPML[2];
            pRVar3.material = pDVar1;
            pLVar4 = this.JJJBDICPPML;
            pRVar3 = this.OGDPADGCPPG;
            iVar2 = 3;
        }
        else
        {
            if ((GStack_1b8.mGrade) == (4))
            {
                pLVar4 = this.JJJBDICPPML;
                pRVar3 = this.GPPKAACMHFE;
                iVar2 = 1;
            }
            else
            {
                pLVar4 = this.JJJBDICPPML;
                pRVar3 = this.GPPKAACMHFE;
                iVar2 = 2;
            }
            this.MPGGNEFALPA = iVar2;
            pDVar1 = pLVar4[4];
            pRVar3.material = pDVar1;
            pLVar4 = this.JJJBDICPPML;
            pRVar3 = this.OGDPADGCPPG;
            iVar2 = 5;
        }
        pDVar1 = pLVar4[iVar2];
        pRVar3.material = pDVar1;
        return;
    }

    public void PlayAnimationTower(UI_Summon_Effect.ETOWER_STATE DJGCFHHJPLL)
    {
        int stateHashName;
        Animator this_00;
        this_00 = this.CEPLLJLCNPA;
        stateHashName = this.NCKIBEKBFOL[DJGCFHHJPLL];
        this_00.CrossFade(stateHashName, 0.02f);
        return;
    }

    public void ResetSummonEffectInfo()
    {
        int iVar1;
        int index;
        SummonEffectInfo UStack_1d0;
        SummonEffectInfo UStack_1a8;
        SummonEffectInfo UStack_180;
        SummonEffectInfo UStack_158;
        SummonEffectInfo UStack_130;
        SummonEffectInfo UStack_108;
        SummonEffectInfo UStack_e0;
        SummonEffectInfo UStack_b8;
        SummonEffectInfo UStack_90;
        SummonEffectInfo UStack_68;

        this.ELFOPGAEMPC.InactiveShow_DuringLifeTime = false;
        this.ELFOPGAEMPC.Stop(false);
        index = 0;
        while (true)
        {
            iVar1 = this.EEDKMEAIAKK.Count;
            if ((iVar1) <= (index))
            {
                if ((this.LMDDDCLMALB) != (null))
                {
                    this.StopCoroutine(this.LMDDDCLMALB);
                }
                return;
            }
            UStack_68 = this.EEDKMEAIAKK[index];
            UStack_68.mEffStart.InactiveShow_DuringLifeTime = false;
            UStack_90 = this.EEDKMEAIAKK[index];
            UStack_90.mEffReStart.InactiveShow_DuringLifeTime = false;
            UStack_b8 = this.EEDKMEAIAKK[index];
            UStack_b8.mEffPlay.InactiveShow_DuringLifeTime = false;
            UStack_e0 = this.EEDKMEAIAKK[index];
            UStack_e0.mEffEnd.InactiveShow_DuringLifeTime = false;
            UStack_108 = this.EEDKMEAIAKK[index];
            UStack_108.mEffScreen.InactiveShow_DuringLifeTime = false;
            UStack_130 = this.EEDKMEAIAKK[index];
            UStack_130.mEffStart.Stop(false);
            UStack_158 = this.EEDKMEAIAKK[index];
            if ((UStack_158.mEffReStart) == (null))
            {
                break;
            }
            UStack_158.mEffReStart.Stop(false);
            UStack_180 = this.EEDKMEAIAKK[index];
            UStack_180.mEffPlay.Stop(false);
            UStack_1a8 = this.EEDKMEAIAKK[index];
            UStack_1a8.mEffEnd.Stop(false);
            UStack_1d0 = this.EEDKMEAIAKK[index];
            UStack_1d0.mEffScreen.Stop(false);
            index = (index) + (1);
        }
    }

    public void ResetSummonVideo()
    {
        int iVar1;
        UI_Video this_00;
        int iVar2;
        iVar2 = 0;
        while (true)
        {
            iVar1 = this.DBHGLKDEEDL.Count;
            if ((iVar1) <= (iVar2))
            {
                return;
            }
            this_00 = this.DBHGLKDEEDL[this.MPGGNEFALPA];
            if ((this_00) == (null))
            {
                break;
            }
            this_00.OnSummonVideoEnd(null);
            iVar2 = (iVar2) + (1);
        }
    }

    public void ShowCrystalIdleEffect(bool ONABENKMFJP)
    {
        EffectData this_00;
        Vector3 KPJMPKCIFPB;
        this_00 = this.ELFOPGAEMPC;
        if (!(ONABENKMFJP))
        {
            this_00.Stop(false);
            return;
        }
        KPJMPKCIFPB = Vector3.zero;
        this_00.Play_2(null, string.Empty, KPJMPKCIFPB, this.JIGNEDFAMNJ, this.JIGNEDFAMNJ, 1.0f, new(), false, null);
        SoundHelper.Play("se_ui_smon_select", 0.0f);
        return;
    }

    public IEnumerator CoroutinePlayScreenEffect()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds pWVar1;
        int iVar2;
        UI_Summon_Effect pUVar3;
        Vector3 KPJMPKCIFPB;
        SummonEffectInfo UStack_68;

        while (true)
        {
            pUVar3 = this;
            if (((DKPPOLODFOJ) - (1U)) < (3))
            {
                DKPPOLODFOJ = -(1);
                UStack_68 = pUVar3.EEDKMEAIAKK[pUVar3.MPGGNEFALPA];
                KPJMPKCIFPB = Vector3.zero;
                UStack_68.mEffScreen.Play_2(null, string.Empty, KPJMPKCIFPB, pUVar3.JIGNEDFAMNJ, pUVar3.JIGNEDFAMNJ, 1.0f, new(), false, null);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((pUVar3.MPGGNEFALPA) != (0))
                {
                    if ((pUVar3.MPGGNEFALPA) == (1))
                    {
                        pWVar1 = pUVar3.HPMJOEJILHO;
                        iVar2 = 2;
                    }
                    else
                    {
                        pWVar1 = pUVar3.CGIIGGNIOBA;
                        iVar2 = 3;
                    }
                    DKPPOLODFOJ = iVar2;
                    HNDLHAEMIJF = pWVar1;
                    yield return HNDLHAEMIJF; continue;
                }
                pWVar1 = pUVar3.GEPBAKMPIHE;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public void StartSummonEffect()
    {
        UI_Summon_Effect.ECAMERA_STATE DJGCFHHJPLL;

        this.ResetSummonEffectInfo();
        if ((this.CAGAMGOHHOE.CCBIOOCMKIA) == (false))
        {
            DJGCFHHJPLL = ECAMERA_STATE.START;
        }
        else
        {
            DJGCFHHJPLL = ECAMERA_STATE.RESTART_1;
        }
        this.PlayAnimationCamera(DJGCFHHJPLL);
        return;
    }
}