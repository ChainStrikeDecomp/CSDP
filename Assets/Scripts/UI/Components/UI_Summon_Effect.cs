using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UI_Summon_Effect : MonoBehaviour
{
    private UI_Summon CAGAMGOHHOE;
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

    private void UpdateShaderDimmed()
    {
        throw new NotImplementedException();
    }

    private void UpdateCameraAnimation()
    {
        throw new NotImplementedException();
    }
}