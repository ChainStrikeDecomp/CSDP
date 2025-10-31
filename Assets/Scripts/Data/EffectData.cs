using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;
using static UPSceneManager;

public class EffectData : MonoBehaviour
{
    public GameDefine.EFFECT_FOLLOW_TYPE PositionFollowType;
    public GameDefine.EFFECT_FOLLOW_TYPE RotationFollowType;
    public bool IsFollowOnPlaying;
    public bool AutoChangePos_MeshEffect;
    private Vector3 KPJMPKCIFPB;
    private List<Vector3> PGBCMBFNAML;
    public bool AutoChangePos_ParticleSystem;
    private List<Vector3> PKENIFEJBBF;
    public List<Transform> InstancingMetrialMeshList;
    public bool ManualLoopSet;
    public bool InactiveShow_DuringLifeTime;
    public HideObjectByGraphicQuality_Effect HideObject_GraphicQualityOption;
    public string SoundTableID;
    public float SoundDelay;
    public bool CameraBillboard_GuildWarBossMap;
    private List<Animator> OEBKLGOOHHK;
    private MeshRenderer[] NPGDGLJNFNA;
    private Transform HFPOFOKKJBH;
    private Transform OEOJJLABFMK;
    private Transform LBGLNKLKCMK;
    private MonoBehaviour OKJLCCNJICF;
    private bool ENHNOMCPAAA;
    private bool BOALAIMHCMA;
    private bool OCGMFMKLJPJ;
    private bool OCJEIKECMBI;
    private Vector3 BFDBJKDFKDH;
    private bool FECHFGBOJHG;
    private Vector3 ICLGAGJDJOI;
    private Vector3 BHKJKGBALII;
    private WeakReference IPCPAFJJBBH;
    private List<ParticleInfoStr> FIEKEHJBGIE;
    private List<TrailInfoStr> FCMKDMPJCOF;
    private List<Coroutine> GLGEFMHPMKC;
    private List<CallbackInfoStr> EPEJCKHHLJP;
    private List<bool> JJAMICKJEKJ;

    public struct ParticleInfoStr
    {
        public ParticleSystem ParticleInfo;
        public Renderer Renderer;
        public bool IsRendererEnable;
        public Transform ParentTransformBackup;
        public Vector3 LocalPositionBackup;
        public Vector3 LocalScaleBackup;
        public Quaternion LocalRotationBackup;
        public float StartSize_Origin;
        public float StartSpeed_Origin;
        public float StartDelayBackup;
    }

    public struct TrailInfoStr
    {
        public TrailRenderer trailRenderer;
        public Transform ParentTransformBackup;
        public Vector3 LocalPositionBackup;
        public Quaternion LocalRotationBackup;
    }

    private struct CallbackInfoStr
    {
        public float timer;
        public MonoBehaviour cbTarget;
        public string cbMethodName;
    }

    private void Start()
    {
        this.Init();
    }

    private void Awake()
    {
        WeakReference this_00;

        this.InstancingMetrialMeshList = null;
        this_00 = new(this);
        this.IPCPAFJJBBH = this_00;
        return;
    }

    public void LateUpdate()
    {
        bool bVar1;
        SceneType UVar2;
        UPSceneManager this_00;
        BattleCamera pBVar3;
        Transform pTVar4;
        Transform target;

        if ((this.CameraBillboard_GuildWarBossMap) != (false))
        {
            this_00 = UPSceneManager.Instance;
            UVar2 = this_00.CurrentSceneType;
            if ((UVar2) == (SceneType.Battle))
            {
                pBVar3 = BattleCamera.Instance;
                pTVar4 = pBVar3.GetTransform();
                bVar1 = pTVar4 != null;
                if (bVar1)
                {
                    pTVar4 = this.transform;
                    pBVar3 = BattleCamera.Instance;
                    target = pBVar3.GetTransform();
                    pTVar4.LookAt(target);
                    return;
                }
            }
        }
        return;
    }

    private void OnDestroy()
    {
        string value;
        bool bVar1;
        int iVar2;
        Type this_00;
        System.Reflection.MethodInfo this_01;
        EffectData pEVar3;
        EffectDataManager this_02;
        int index;
        Transform pTVar6;
        UnityEngine.Object pOVar7;
        CallbackInfoStr EStack_78;

        this.ResetActiveLifeTimeChild();
        index = 0;
        while (true)
        {
            iVar2 = this.EPEJCKHHLJP.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            EStack_78 = this.EPEJCKHHLJP[index];
            value = EStack_78.cbMethodName;
            pOVar7 = EStack_78.cbTarget;
            bVar1 = pOVar7 != null;
            if ((bVar1) && !string.IsNullOrEmpty(value))
            {
                this_00 = pOVar7.GetType();
                this_01 = this_00.GetMethod(value);
                pEVar3 = this.GetReference();
                this_01.Invoke(pOVar7, new object[] { pEVar3 });
            }
            index = (index) + (1);
        }
        pTVar6 = this.OEOJJLABFMK;
        bVar1 = pTVar6 != null;
        if (bVar1)
        {
            this.OEOJJLABFMK = null;
        }
        pTVar6 = this.LBGLNKLKCMK;
        bVar1 = pTVar6 != null;
        if (bVar1)
        {
            this.LBGLNKLKCMK = null;
        }
        pOVar7 = this.OKJLCCNJICF;
        bVar1 = pOVar7 != null;
        if (bVar1)
        {
            this.OKJLCCNJICF = null;
        }
        this.FIEKEHJBGIE.Clear();
        this.FCMKDMPJCOF.Clear();
        this.OEBKLGOOHHK.Clear();
        this.HideObject_GraphicQualityOption.OnDestroy();
        this.PGBCMBFNAML.Clear();
        this.PKENIFEJBBF.Clear();
        if ((this.InstancingMetrialMeshList) != (null))
        {
            this.InstancingMetrialMeshList.Clear();
        }
        if ((this.JJAMICKJEKJ) != (null))
        {
            this.JJAMICKJEKJ.Clear();
        }
        this_02 = EffectDataManager.Instance;
        if ((this_02) != (null))
        {
            this_02.DeleteEffectData(this);
            return;
        }
    }

    public EffectData GetReference()
    {
        EffectData pEVar2;
        WeakReference pWVar3;

        pWVar3 = this.IPCPAFJJBBH;
        if ((pWVar3) != (null))
        {
            pEVar2 = pWVar3.Target as EffectData;
            return pEVar2;
        }
        return null;
    }


    public EffectData()
    {
        List<Vector3> pLVar1;
        List<Animator> pLVar2;
        List<Coroutine> pLVar3;
        List<ParticleInfoStr> this_00;
        List<TrailInfoStr> this_01;
        List<CallbackInfoStr> this_02;
        List<bool> this_03;

        this.IsFollowOnPlaying = true;
        pLVar1 = new();
        this.PGBCMBFNAML = pLVar1;
        pLVar1 = new();
        this.PKENIFEJBBF = pLVar1;
        this.InactiveShow_DuringLifeTime = true;
        pLVar2 = new();
        this.OEBKLGOOHHK = pLVar2;
        this.ICLGAGJDJOI = Vector3.zero;
        this.BHKJKGBALII = Vector3.zero;
        this_00 = new();
        this.FIEKEHJBGIE = this_00;
        this_01 = new();
        this.FCMKDMPJCOF = this_01;
        pLVar3 = new();
        this.GLGEFMHPMKC = pLVar3;
        this_02 = new();
        this.EPEJCKHHLJP = this_02;
        this_03 = new();
        this.JJAMICKJEKJ = this_03;
        return;
    }

    public void AddChildActiveListRecursive(Transform PNCGDCPMCDN)
    {
        bool item;
        int iVar1;
        GameObject this_00;
        Transform PNCGDCPMCDN_00;
        int index;
        List<bool> this_01;

        this_01 = this.JJAMICKJEKJ;
        this_00 = PNCGDCPMCDN.gameObject;
        item = this_00.activeSelf;
        this_01.Add(item);
        index = 0;
        while (true)
        {
            iVar1 = PNCGDCPMCDN.childCount;
            if ((iVar1) <= (index))
            {
                break;
            }
            PNCGDCPMCDN_00 = PNCGDCPMCDN.GetChild(index);
            this.AddChildActiveListRecursive(PNCGDCPMCDN_00);
            index = (index) + (1);
        }
        return;
    }

    public void Stop(bool BDLGEHGJDAO)
    {
        ParticleSystem pPVar1;
        int iVar2;
        GameObject this_00;
        Transform this_01;
        UPResourceManager pAVar3;
        IEnumerator pIVar4;
        Animator pDVar5;
        Coroutine pDVar5_1;
        int iVar7;
        List<Coroutine> pLVar8;
        ParticleInfoStr EStack_1e0;
        ParticleInfoStr local_188;
        ParticleInfoStr local_130;
        ParticleInfoStr local_d8;
        ParticleSystem.EmissionModule local_78;

        this.BOALAIMHCMA = false;
        iVar7 = 0;
        while (true)
        {
            iVar2 = this.OEBKLGOOHHK.Count;
            if ((iVar2) <= (iVar7))
            {
                break;
            }
            pDVar5 = this.OEBKLGOOHHK[iVar7];
            pDVar5.StopPlayback();
            iVar7 = (iVar7) + (1);
        }
        this_00 = this.gameObject;
        this_01 = this_00.transform;
        this_01.localScale = Vector3.one;
        iVar7 = 0;
        while (true)
        {
            iVar2 = this.FIEKEHJBGIE.Count;
            if ((iVar2) <= (iVar7))
            {
                if ((BDLGEHGJDAO) || ((this.InactiveShow_DuringLifeTime) == (false)))
                {
                    iVar7 = 0;
                    while (true)
                    {
                        iVar2 = this.FIEKEHJBGIE.Count;
                        if ((iVar2) <= (iVar7))
                        {
                            break;
                        }
                        local_d8 = this.FIEKEHJBGIE[iVar7];
                        pPVar1 = local_d8.ParticleInfo;
                        local_130 = this.FIEKEHJBGIE[iVar7];
                        pPVar1.startSize = local_130.StartSize_Origin;
                        local_188 = this.FIEKEHJBGIE[iVar7];
                        pPVar1 = local_188.ParticleInfo;
                        EStack_1e0 = this.FIEKEHJBGIE[iVar7];
                        pPVar1.startSpeed = EStack_1e0.StartSpeed_Origin;
                        iVar7 = (iVar7) + (1);
                    }
                }
                else
                {
                    iVar7 = 0;
                    while (true)
                    {
                        iVar2 = this.FIEKEHJBGIE.Count;
                        if ((iVar2) <= (iVar7))
                        {
                            break;
                        }
                        pLVar8 = this.GLGEFMHPMKC;
                        pAVar3 = UPResourceManager.Instance;
                        pIVar4 = this.InactiveParticleLifeTime(iVar7);
                        pDVar5_1 = pAVar3.StartCoroutine(pIVar4);
                        pLVar8.Add(pDVar5_1);
                        iVar7 = (iVar7) + (1);
                    }
                    iVar7 = 0;
                    while (true)
                    {
                        iVar2 = this.FCMKDMPJCOF.Count;
                        if ((iVar2) <= (iVar7))
                        {
                            break;
                        }
                        pLVar8 = this.GLGEFMHPMKC;
                        pAVar3 = UPResourceManager.Instance;
                        pIVar4 = this.InactiveTrailLifeTime(iVar7);
                        pDVar5_1 = pAVar3.StartCoroutine(pIVar4);
                        pLVar8.Add(pDVar5_1);
                        iVar7 = (iVar7) + (1);
                    }
                }
                this.Hide();
                return;
            }
            local_d8 = this.FIEKEHJBGIE[iVar7];
            local_d8.ParticleInfo.Stop();
            local_130 = this.FIEKEHJBGIE[iVar7];
            if ((local_130.ParticleInfo) == (null))
            {
                break;
            }
            local_78 = local_130.ParticleInfo.emission;
            local_78.enabled = false;
            iVar7 = (iVar7) + (1);
        }
    }

    public void Hide()
    {
        GameObject BGPFPBHEKJL;
        this.ENHNOMCPAAA = false;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    private IEnumerator InactiveTrailLifeTime(int FGNBLEPEEJI)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        Transform pTVar4;
        UPResourceManager this_00;
        Transform value;
        WaitForSeconds this_01;
        EffectData pEVar5;
        float seconds;
        TrailInfoStr EStack_190;
        TrailInfoStr EStack_160;
        TrailInfoStr EStack_130;
        TrailInfoStr EStack_100;
        TrailInfoStr EStack_d0;
        TrailInfoStr EStack_a0;

        pEVar5 = this;
        EStack_a0 = pEVar5.FCMKDMPJCOF[FGNBLEPEEJI];
        pTVar4 = EStack_a0.trailRenderer.transform;
        this_00 = UPResourceManager.Instance;
        if ((this_00) != (null))
        {
            value = this_00.transform;
            pTVar4.parent = value;
            if ((pEVar5.FCMKDMPJCOF) != (null))
            {
                EStack_d0 = pEVar5.FCMKDMPJCOF[FGNBLEPEEJI];
                if ((EStack_d0.trailRenderer) != (null))
                {
                    seconds = EStack_d0.trailRenderer.time;
                    this_01 = new(seconds);
                    yield return this_01;
                }
            }
        }

        iVar1 = FGNBLEPEEJI;
        iVar3 = pEVar5.FCMKDMPJCOF.Count;
        if ((iVar1) < (iVar3))
        {
            EStack_a0 = pEVar5.FCMKDMPJCOF[FGNBLEPEEJI];
            pTVar4 = EStack_a0.trailRenderer.transform;
            bVar2 = pTVar4 == null;
            if (!(bVar2))
            {
                EStack_a0 = pEVar5.FCMKDMPJCOF[FGNBLEPEEJI];
                pTVar4 = EStack_a0.trailRenderer.transform;
                EStack_d0 = pEVar5.FCMKDMPJCOF[FGNBLEPEEJI];
                pTVar4.parent = (EStack_d0.ParentTransformBackup);
                EStack_100 = pEVar5.FCMKDMPJCOF[FGNBLEPEEJI];
                pTVar4 = EStack_100.trailRenderer.transform;
                EStack_130 = pEVar5.FCMKDMPJCOF[FGNBLEPEEJI];
                pTVar4.localPosition = (EStack_130.LocalPositionBackup);
                EStack_160 = pEVar5.FCMKDMPJCOF[FGNBLEPEEJI];
                pTVar4 = EStack_160.trailRenderer.transform;
                EStack_190 = pEVar5.FCMKDMPJCOF[FGNBLEPEEJI];
                pTVar4.localRotation = (EStack_190.LocalRotationBackup);
            }
        }
    }

    private IEnumerator InactiveParticleLifeTime(int FGNBLEPEEJI)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        Transform pTVar4;
        UPResourceManager this_00;
        Transform value;
        WaitForSeconds this_01;
        float seconds;
        ParticleInfoStr EStack_490;
        ParticleInfoStr EStack_438;
        ParticleInfoStr EStack_3e0;
        ParticleInfoStr EStack_388;
        ParticleInfoStr EStack_330;
        ParticleInfoStr EStack_2d8;
        ParticleInfoStr EStack_280;
        ParticleInfoStr EStack_228;
        ParticleInfoStr EStack_1d0;
        ParticleInfoStr EStack_178;
        ParticleInfoStr EStack_120;
        ParticleInfoStr EStack_c8;

        EStack_c8 = this.FIEKEHJBGIE[FGNBLEPEEJI];
        pTVar4 = EStack_c8.ParticleInfo.transform;
        this_00 = UPResourceManager.Instance;
        if ((this_00) != (null))
        {
            value = this_00.transform;
            pTVar4.parent = value;
            if ((this.FIEKEHJBGIE) != (null))
            {
                EStack_120 = this.FIEKEHJBGIE[FGNBLEPEEJI];
                if ((EStack_120.ParticleInfo) != (null))
                {
                    seconds = EStack_120.ParticleInfo.duration;
                    this_01 = new(seconds);
                    yield return this_01;
                }
            }
        }

        iVar1 = FGNBLEPEEJI;
        iVar3 = this.FIEKEHJBGIE.Count;
        if ((iVar1) < (iVar3))
        {
            EStack_c8 = this.FIEKEHJBGIE[FGNBLEPEEJI];
            pTVar4 = EStack_c8.ParticleInfo.transform;
            bVar2 = pTVar4 == null;
            if (!(bVar2))
            {
                EStack_c8 = this.FIEKEHJBGIE[FGNBLEPEEJI];
                pTVar4 = EStack_c8.ParticleInfo.transform;
                EStack_120 = this.FIEKEHJBGIE[FGNBLEPEEJI];
                pTVar4.parent = (EStack_120.ParentTransformBackup);
                EStack_178 = this.FIEKEHJBGIE[FGNBLEPEEJI];
                pTVar4 = EStack_178.ParticleInfo.transform;
                EStack_1d0 = this.FIEKEHJBGIE[FGNBLEPEEJI];
                pTVar4.localPosition = (EStack_1d0.LocalPositionBackup);
                EStack_228 = this.FIEKEHJBGIE[FGNBLEPEEJI];
                pTVar4 = EStack_228.ParticleInfo.transform;
                EStack_280 = this.FIEKEHJBGIE[FGNBLEPEEJI];
                pTVar4.localRotation = (EStack_280.LocalRotationBackup);
                EStack_2d8 = this.FIEKEHJBGIE[FGNBLEPEEJI];
                pTVar4 = EStack_2d8.ParticleInfo.transform;
                EStack_330 = this.FIEKEHJBGIE[FGNBLEPEEJI];
                pTVar4.localScale = (EStack_330.LocalScaleBackup);
                EStack_3e0 = this.FIEKEHJBGIE[FGNBLEPEEJI];
                EStack_388 = this.FIEKEHJBGIE[FGNBLEPEEJI];
                EStack_388.ParticleInfo.startSize = (EStack_3e0.StartSize_Origin);
                EStack_490 = this.FIEKEHJBGIE[FGNBLEPEEJI];
                EStack_438 = this.FIEKEHJBGIE[FGNBLEPEEJI];
                EStack_438.ParticleInfo.startSpeed = (EStack_490.StartSpeed_Origin);
            }
        }
    }

    public void ResetActiveLifeTimeChild()
    {
        ParticleSystem pPVar1;
        int iVar2;
        UPResourceManager this_00;
        Coroutine routine;
        Transform pTVar3;
        int iVar4;
        ParticleInfoStr EStack_4a0;
        ParticleInfoStr local_448;
        ParticleInfoStr EStack_3f0;
        ParticleInfoStr local_398;
        ParticleInfoStr EStack_340;
        ParticleInfoStr local_2e8;
        TrailInfoStr auStack_290;
        TrailInfoStr local_238;
        TrailInfoStr auStack_1e0;
        TrailInfoStr local_188;
        TrailInfoStr EStack_130;
        TrailInfoStr local_d8;

        ParticleInfoStr auStack_290_1;
        ParticleInfoStr local_238_1;
        ParticleInfoStr auStack_1e0_1;
        ParticleInfoStr local_188_1;
        ParticleInfoStr EStack_130_1;
        ParticleInfoStr local_d8_1;

        iVar4 = 0;
        while (true)
        {
            iVar2 = this.GLGEFMHPMKC.Count;
            if ((iVar2) <= (iVar4))
            {
                break;
            }
            this_00 = UPResourceManager.Instance;
            routine = this.GLGEFMHPMKC[iVar4];
            this_00.StopCoroutine(routine);
            iVar4 = (iVar4) + (1);
        }
        this.GLGEFMHPMKC.Clear();
        iVar4 = 0;
        while (true)
        {
            iVar2 = this.FIEKEHJBGIE.Count;
            if ((iVar2) <= (iVar4))
            {
                iVar4 = 0;
                while (true)
                {
                    iVar2 = this.FCMKDMPJCOF.Count;
                    if ((iVar2) <= (iVar4))
                    {
                        return;
                    }
                    local_d8 = this.FCMKDMPJCOF[iVar4];
                    pTVar3 = local_d8.trailRenderer.transform;
                    EStack_130 = this.FCMKDMPJCOF[iVar4];
                    pTVar3.parent = EStack_130.ParentTransformBackup;
                    local_188 = this.FCMKDMPJCOF[iVar4];
                    if ((local_188.trailRenderer) == (null))
                    {
                        break;
                    }
                    pTVar3 = local_188.trailRenderer.transform;
                    auStack_1e0 = this.FCMKDMPJCOF[iVar4];
                    pTVar3.localPosition = auStack_1e0.LocalPositionBackup;
                    local_238 = this.FCMKDMPJCOF[iVar4];
                    pTVar3 = local_238.trailRenderer.transform;
                    auStack_290 = this.FCMKDMPJCOF[iVar4];
                    pTVar3.localRotation = auStack_290.LocalRotationBackup;
                    iVar4 = (iVar4) + (1);
                }
            }
            local_d8_1 = this.FIEKEHJBGIE[iVar4];
            pTVar3 = local_d8_1.ParticleInfo.transform;
            EStack_130_1 = this.FIEKEHJBGIE[iVar4];
            pTVar3.parent = EStack_130_1.ParentTransformBackup;
            local_188_1 = this.FIEKEHJBGIE[iVar4];
            pTVar3 = local_188_1.ParticleInfo.transform;
            auStack_1e0_1 = this.FIEKEHJBGIE[iVar4];
            if ((pTVar3) == (null))
            {
                break;
            }
            pTVar3.localPosition = auStack_1e0_1.LocalPositionBackup;
            local_238_1 = this.FIEKEHJBGIE[iVar4];
            pTVar3 = local_238_1.ParticleInfo.transform;
            auStack_290_1 = this.FIEKEHJBGIE[iVar4];
            pTVar3.localRotation = auStack_290_1.LocalRotationBackup;
            local_2e8 = this.FIEKEHJBGIE[iVar4];
            pTVar3 = local_2e8.ParticleInfo.transform;
            EStack_340 = this.FIEKEHJBGIE[iVar4];
            pTVar3.localScale = EStack_340.LocalScaleBackup;
            local_398 = this.FIEKEHJBGIE[iVar4];
            pPVar1 = local_398.ParticleInfo;
            EStack_3f0 = this.FIEKEHJBGIE[iVar4];
            pPVar1.startSize = EStack_3f0.StartSize_Origin;
            local_448 = this.FIEKEHJBGIE[iVar4];
            pPVar1 = local_448.ParticleInfo;
            EStack_4a0 = this.FIEKEHJBGIE[iVar4];
            pPVar1.startSpeed = EStack_4a0.StartSpeed_Origin;
            iVar4 = (iVar4) + (1);
        }
    }

    public void Init(float APOEDBONDJF = 1f)
    {
        bool bVar1;
        int iVar2;
        List<Transform> this_00;
        Transform pDVar8;
        MeshRenderer pUVar3;
        Material source;
        Material this_07;
        Transform pDVar7;
        MeshRenderer this_02;
        GameObject pGVar3;
        MeshRenderer[] pUVar4;
        ParticleSystem[] pUVar5;
        Renderer this_04;
        TrailRenderer[] pUVar6;
        Transform pTVar4;
        Animator[] pUVar7;
        Animator pDVar5;
        Animator this_06;
        Transform pTVar5;
        EffectDataManager this_08;
        int index;
        MeshRenderer[] pMVar9;
        ParticleSystem pUVar16;
        ParticleSystem pPVar10;
        HideObjectByGraphicQuality_Effect this_09;
        List<Vector3> pLVar11;
        TrailRenderer this_10;
        Animator this_11;
        int uVar12;
        float fVar16;
        float fVar17;
        float fVar18;
        Vector3 VVar28;
        Vector3 VVar28_1;
        AnimatorStateInfo local_f8_2;
        ParticleInfoStr local_f8;
        TrailInfoStr local_f8_1;

        if ((this.OCJEIKECMBI) == (false))
        {
            this.OCJEIKECMBI = true;
            this.OCGMFMKLJPJ = this.ManualLoopSet;
            this_00 = this.InstancingMetrialMeshList;
            this.BFDBJKDFKDH = Vector3.zero;
            this.FECHFGBOJHG = false;
            if ((this_00) != (null))
            {
                iVar2 = this_00.Count;
                if ((0) < (iVar2))
                {
                    index = 0;
                    while (true)
                    {
                        iVar2 = this.InstancingMetrialMeshList.Count;
                        if ((iVar2) <= (index))
                        {
                            break;
                        }
                        pDVar8 = this.InstancingMetrialMeshList[index];
                        pGVar3 = pDVar8.gameObject;
                        pUVar3 = pGVar3.GetComponent<MeshRenderer>();
                        source = pUVar3.material;
                        this_07 = new(source);
                        pDVar7 = this.InstancingMetrialMeshList[index];
                        pGVar3 = pDVar7.gameObject;
                        this_02 = pGVar3.GetComponent<MeshRenderer>();
                        this_02.sharedMaterial = this_07;
                        index = (index) + (1);
                    }
                }
            }
            pGVar3 = this.gameObject;
            pUVar4 = pGVar3.GetComponentsInChildren<MeshRenderer>();
            this.NPGDGLJNFNA = pUVar4;
            pGVar3 = this.gameObject;
            pUVar5 = pGVar3.GetComponentsInChildren<ParticleSystem>();
            uVar12 = 0;
            while (true)
            {
                if ((pUVar5.Length) <= (uVar12))
                {
                    break;
                }
                pUVar16 = pUVar5[uVar12];
                this_04 = pUVar16.GetComponent<Renderer>();
                bVar1 = this_04.enabled;
                pTVar5 = pUVar16.transform;
                pTVar5 = pTVar5.parent;
                pTVar4 = pUVar16.transform;
                fVar16 = pUVar16.startSize;
                fVar17 = pUVar16.startSpeed;
                fVar18 = pUVar16.startDelay;
                local_f8 = new()
                {
                    Renderer = this_04,
                    IsRendererEnable = bVar1,
                    LocalScaleBackup = pTVar4.localScale,
                    LocalPositionBackup = pTVar4.localPosition,
                    LocalRotationBackup = pTVar4.localRotation,
                    ParticleInfo = pUVar16,
                    StartSize_Origin = fVar16,
                    StartSpeed_Origin = fVar17,
                    StartDelayBackup = fVar18,
                    ParentTransformBackup = pTVar5
                };
                this.FIEKEHJBGIE.Add(local_f8);
                pPVar10 = pUVar5[uVar12];
                bVar1 = pPVar10.loop;
                if (bVar1)
                {
                    this.OCGMFMKLJPJ = true;
                }
                uVar12 = (uVar12) + (1);
            }
            pGVar3 = this.gameObject;
            pUVar6 = pGVar3.GetComponentsInChildren<TrailRenderer>();
            uVar12 = 0;
            while (true)
            {
                if ((pUVar6.Length) <= (uVar12))
                {
                    break;
                }
                this_10 = pUVar6[uVar12];
                pTVar5 = this_10.transform;
                pTVar5 = pTVar5.parent;
                pTVar4 = this_10.transform;
                local_f8_1 = new()
                {
                    ParentTransformBackup = pTVar5,
                    LocalPositionBackup = pTVar4.localPosition,
                    LocalRotationBackup = pTVar4.localRotation,
                    trailRenderer = this_10
                };
                this.FCMKDMPJCOF.Add(local_f8_1);
                uVar12 = (uVar12) + (1);
            }
            pGVar3 = this.gameObject;
            pUVar7 = pGVar3.GetComponentsInChildren<Animator>();
            uVar12 = 0;
            while (true)
            {
                if ((pUVar7.Length) <= (uVar12))
                {
                    break;
                }
                this.OEBKLGOOHHK.Add(pUVar7[uVar12]);
                pDVar5 = this.OEBKLGOOHHK[uVar12];
                pDVar5.enabled = true;
                this_11 = pUVar7[uVar12];
                local_f8_2 = this_11.GetCurrentAnimatorStateInfo(0);
                if (local_f8_2.loop)
                {
                    this.OCGMFMKLJPJ = true;
                }
                this_06 = this.OEBKLGOOHHK[uVar12];
                this_06.StopPlayback();
                uVar12 = (uVar12) + (1);
            }
            pTVar5 = this.transform;
            this.AddChildActiveListRecursive(pTVar5);
            this_09 = this.HideObject_GraphicQualityOption;
            pGVar3 = this.gameObject;
            pTVar5 = pGVar3.transform;
            this_09.Init(pTVar5);
            this.ICLGAGJDJOI = Vector3.zero;
            pTVar5 = this.transform;
            this.HFPOFOKKJBH = pTVar5;
            uVar12 = 0;
            while (true)
            {
                if ((this.NPGDGLJNFNA.Length) <= (uVar12))
                {
                    break;
                }
                pMVar9 = this.NPGDGLJNFNA;
                pTVar5 = pMVar9[uVar12].transform;
                VVar28 = pTVar5.localPosition;
                pTVar5 = this.HFPOFOKKJBH.Find("Root");
                bVar1 = pTVar5 == null;
                if (bVar1)
                {
                    pTVar5 = this.HFPOFOKKJBH.Find("root");
                }
                VVar28_1 = Vector3.zero;
                bVar1 = pTVar5 != null;
                if (bVar1)
                {
                    pGVar3 = pTVar5.gameObject;
                    pTVar5 = pGVar3.transform;
                    VVar28_1 = pTVar5.localPosition;
                }
                pLVar11 = this.PGBCMBFNAML;
                VVar28 = VVar28 + VVar28_1;
                pLVar11.Add(VVar28);
                uVar12 = (uVar12) + (1);
            }
            uVar12 = 0;
            while (true)
            {
                if ((pUVar5.Length) <= (uVar12))
                {
                    break;
                }
                pTVar5 = pUVar5[uVar12].transform;
                VVar28 = pTVar5.localPosition;
                pTVar5 = this.HFPOFOKKJBH.Find("Root");
                bVar1 = pTVar5 == null;
                if (bVar1)
                {
                    pTVar5 = this.HFPOFOKKJBH.Find("root");
                }
                VVar28_1 = Vector3.zero;
                bVar1 = pTVar5 != null;
                if (bVar1)
                {
                    pGVar3 = pTVar5.gameObject;
                    pTVar5 = pGVar3.transform;
                    VVar28_1 = pTVar5.localPosition;
                }
                pLVar11 = this.PKENIFEJBBF;
                VVar28 = VVar28 + VVar28_1;
                pLVar11.Add(VVar28);
                uVar12 = (uVar12) + (1);
            }
            if (((this.PositionFollowType) != (GameDefine.EFFECT_FOLLOW_TYPE.WORLD_ZERO)) && ((this.PositionFollowType) != (GameDefine.EFFECT_FOLLOW_TYPE.LOCAL_ZERO)))
            {
                pTVar5 = this.HFPOFOKKJBH;
                pTVar5.position = new(-1000, -1000, -1000);
            }
            this.HideObject_GraphicQualityOption.ResetChildObjectActiveByGraphicQualityOption(GameDefine.EGRAPHIC_QUALITY_TYPE.NONE);
            this.Stop(true);
            pGVar3 = this.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            this_08 = EffectDataManager.Instance;
            this_08.AddEffectData(this);
        }
        return;
    }

    internal bool GetIsPlaying()
    {
        throw new NotImplementedException();
    }

    public void Play(float APOEDBONDJF = 1f, Vector3 GHAOEPKGFLJ = default, bool IKIAJKBLMEA = false, string LFMBEOFLOJM = null)
    {
        throw new NotImplementedException();
    }

    internal void Play_2(MonoBehaviour CJLGMOCBDOH, string ENJMEJBJNEL, Vector3 KPJMPKCIFPB, MonoBehaviour OEOJJLABFMK = null, MonoBehaviour LBGLNKLKCMK = null, float APOEDBONDJF = 1f, Vector3 GHAOEPKGFLJ = default, bool IKIAJKBLMEA = false, string LFMBEOFLOJM = null)
    {
        throw new NotImplementedException();
    }

    public void Play_1(MonoBehaviour CJLGMOCBDOH, string ENJMEJBJNEL, Vector3 ELKGHHPHIHC, float APOEDBONDJF, Vector3 GHAOEPKGFLJ, bool IKIAJKBLMEA)
    {
        bool bVar1;
        Transform x;
        CallbackInfoStr local_88;
        MonoBehaviour pMStack_80;
        string local_78;

        local_88 = new()
        {
            timer = 0,
            cbTarget = CJLGMOCBDOH,
            cbMethodName = ENJMEJBJNEL
        };
        pMStack_80 = CJLGMOCBDOH;
        local_78 = ENJMEJBJNEL;
        this.EPEJCKHHLJP.Add(local_88);
        this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, null);
        x = this.HFPOFOKKJBH;
        bVar1 = x != null;
        if (bVar1)
        {
            this.HFPOFOKKJBH.position = ELKGHHPHIHC;
        }
        return;
    }

    public void PreLoadingEffect_InDungeon()
    {
        bool bVar1;
        int iVar2;
        Transform PNCGDCPMCDN;
        Animator this_00;
        Animator this_01;
        int iVar3;
        ParticleInfoStr EStack_188;
        ParticleInfoStr EStack_130;
        AnimatorStateInfo auStack_d8;
        ParticleInfoStr auStack_d8_ptc;

        this.Init(0.0f);
        this.Show();
        PNCGDCPMCDN = this.transform;
        this.ShowChildActiveRecursive(PNCGDCPMCDN);
        iVar3 = 0;
        while (true)
        {
            iVar2 = this.FIEKEHJBGIE.Count;
            if ((iVar2) <= (iVar3))
            {
                iVar3 = 0;
                while (true)
                {
                    iVar2 = this.OEBKLGOOHHK.Count;
                    if ((iVar2) <= (iVar3))
                    {
                        bVar1 = string.IsNullOrEmpty(this.SoundTableID);
                        if (!(bVar1))
                        {
                            SoundHelper.PreLoadingResource(this.SoundTableID);
                        }
                        return;
                    }
                    this_00 = this.OEBKLGOOHHK[iVar3];
                    if ((this.OEBKLGOOHHK) == (null))
                    {
                        break;
                    }
                    this_01 = this.OEBKLGOOHHK[iVar3];
                    auStack_d8 = this_01.GetCurrentAnimatorStateInfo(0);
                    var uStack_80 = auStack_d8;
                    iVar2 = Inlined.FUN_0160dca8(uStack_80);
                    this_00.Play(iVar2, 0, 0.0f);
                    iVar3 = (iVar3) + (1);
                }
            }
            auStack_d8_ptc = this.FIEKEHJBGIE[iVar3];
            auStack_d8_ptc.ParticleInfo.startDelay = 0.0f;
            EStack_130 = this.FIEKEHJBGIE[iVar3];
            if ((EStack_130.ParticleInfo) == (null))
            {
                break;
            }
            var PStack_58 = EStack_130.ParticleInfo.emission;
            Inlined.FUN_0161fc44(ref PStack_58, true);
            EStack_188 = this.FIEKEHJBGIE[iVar3];
            EStack_188.ParticleInfo.Play();
            iVar3 = (iVar3) + (1);
        }
    }

    public void PreLoadingEffect_InDungeonEnd()
    {
        ParticleSystem this_00;
        int iVar1;
        Transform PNCGDCPMCDN;
        GameObject BGPFPBHEKJL;
        int index;
        ParticleInfoStr EStack_108;
        ParticleInfoStr EStack_b0;
        int iStack_54;

        this.Stop(true);
        iStack_54 = 0;
        PNCGDCPMCDN = this.transform;
        this.ResetChildActiveListRecursive(PNCGDCPMCDN, ref iStack_54);
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        index = 0;
        while (true)
        {
            iVar1 = this.FIEKEHJBGIE.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            EStack_b0 = this.FIEKEHJBGIE[index];
            this_00 = EStack_b0.ParticleInfo;
            if ((this.FIEKEHJBGIE) == (null))
            {
                break;
            }
            EStack_108 = this.FIEKEHJBGIE[index];
            this_00.startDelay = EStack_108.StartDelayBackup;
            index = (index) + (1);
        }
    }

    public void ResetChildActiveListRecursive(Transform PNCGDCPMCDN, ref int GBMCLLKIKIM)
    {
        bool LNENGBAHBKI;
        int iVar1;
        GameObject BGPFPBHEKJL;
        Transform PNCGDCPMCDN_00;
        int index;

        BGPFPBHEKJL = PNCGDCPMCDN.gameObject;
        LNENGBAHBKI = this.JJAMICKJEKJ[GBMCLLKIKIM];
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, LNENGBAHBKI);
        index = 0;
        while (true)
        {
            iVar1 = PNCGDCPMCDN.childCount;
            if ((iVar1) <= (index))
            {
                break;
            }
            GBMCLLKIKIM = (GBMCLLKIKIM) + (1);
            PNCGDCPMCDN_00 = PNCGDCPMCDN.GetChild(index);
            this.ResetChildActiveListRecursive(PNCGDCPMCDN_00, ref GBMCLLKIKIM);
            index = (index) + (1);
        }
        return;
    }

    public void Show()
    {
        GameObject BGPFPBHEKJL;
        this.ENHNOMCPAAA = true;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        return;
    }

    public void ShowChildActiveRecursive(Transform PNCGDCPMCDN)
    {
        int iVar1;
        GameObject BGPFPBHEKJL;
        Transform PNCGDCPMCDN_00;
        int index;

        BGPFPBHEKJL = PNCGDCPMCDN.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        index = 0;
        while (true)
        {
            iVar1 = PNCGDCPMCDN.childCount;
            if ((iVar1) <= (index))
            {
                break;
            }
            PNCGDCPMCDN_00 = PNCGDCPMCDN.GetChild(index);
            this.ShowChildActiveRecursive(PNCGDCPMCDN_00);
            index = (index) + (1);
        }
        return;
    }

    public void ResetShowHide()
    {
        int iVar1;
        int index;
        MeshRenderer[] pMVar3;
        uint uVar4;
        ParticleInfoStr EStack_98;

        if ((this.ENHNOMCPAAA) != (false))
        {
            uVar4 = 0;
            while (true)
            {
                if ((this.NPGDGLJNFNA.Length) <= (uVar4))
                {
                    break;
                }
                pMVar3 = this.NPGDGLJNFNA;
                pMVar3[uVar4].enabled = true;
                uVar4 = (uVar4) + (1);
            }
            index = 0;
            while (true)
            {
                iVar1 = this.FIEKEHJBGIE.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                EStack_98 = this.FIEKEHJBGIE[index];
                if ((EStack_98.IsRendererEnable) != (false))
                {
                    EStack_98 = this.FIEKEHJBGIE[index];
                    EStack_98.Renderer.enabled = true;
                }
                index = (index) + (1);
            }
        }
        return;
    }

    public void ShowHide()
    {
        int iVar1;
        int index;
        MeshRenderer[] pMVar3;
        uint uVar4;
        ParticleInfoStr EStack_98;

        uVar4 = 0;
        while (true)
        {
            if ((this.NPGDGLJNFNA.Length) <= (uVar4))
            {
                break;
            }
            pMVar3 = this.NPGDGLJNFNA;
            pMVar3[uVar4].enabled = false;
            uVar4 = (uVar4) + (1);
        }
        index = 0;
        do
        {
            iVar1 = this.FIEKEHJBGIE.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            EStack_98 = this.FIEKEHJBGIE[index];
            if ((EStack_98.IsRendererEnable) != (false))
            {
                EStack_98 = this.FIEKEHJBGIE[index];
                EStack_98.Renderer.enabled = false;
            }
            index = (index) + (1);
        } while (true);
    }

    public bool GetIsLooping()
    {
        return this.OCGMFMKLJPJ;
    }

    public void ResetDimmed()
    {
        int iVar1;
        Material pMVar3;
        int index;
        MeshRenderer[] pMVar4;
        uint uVar5;
        ParticleInfoStr EStack_a8;

        uVar5 = 0;
        while (true)
        {
            if ((this.NPGDGLJNFNA.Length) <= (uVar5))
            {
                index = 0;
                do
                {
                    iVar1 = this.FIEKEHJBGIE.Count;
                    if ((iVar1) <= (index))
                    {
                        return;
                    }
                    EStack_a8 = this.FIEKEHJBGIE[index];
                    if ((EStack_a8.IsRendererEnable) != (false))
                    {
                        EStack_a8 = this.FIEKEHJBGIE[index];
                        pMVar3 = EStack_a8.Renderer.material;
                        pMVar3.SetFloat(CommonRscEnumData.mID_DimmedShaderVariableName, 1.0f);
                    }
                    index = (index) + (1);
                } while (true);
            }
            pMVar4 = this.NPGDGLJNFNA;
            pMVar3 = pMVar4[uVar5].material;
            if ((pMVar3) == (null))
            {
                break;
            }
            pMVar3.SetFloat(CommonRscEnumData.mID_DimmedShaderVariableName, 1.0f);
            uVar5 = (uVar5) + (1);
        }
    }

    public MonoBehaviour GetParentObject()
    {
        return this.OKJLCCNJICF;
    }

    public void SetDimmed()
    {
        int iVar1;
        Material pMVar3;
        int index;
        MeshRenderer[] pMVar4;
        int uVar5;
        ParticleInfoStr EStack_a8;

        uVar5 = 0;
        while (true)
        {
            if ((this.NPGDGLJNFNA.Length) <= (uVar5))
            {
                index = 0;
                do
                {
                    iVar1 = this.FIEKEHJBGIE.Count;
                    if ((iVar1) <= (index))
                    {
                        return;
                    }
                    EStack_a8 = this.FIEKEHJBGIE[index];
                    if ((EStack_a8.IsRendererEnable) != (false))
                    {
                        EStack_a8 = this.FIEKEHJBGIE[index];
                        pMVar3 = EStack_a8.Renderer.material;
                        pMVar3.SetFloat(CommonRscEnumData.mID_DimmedShaderVariableName, 0.3f);
                    }
                    index = (index) + (1);
                } while (true);
            }
            pMVar4 = this.NPGDGLJNFNA;
            pMVar3 = pMVar4[uVar5].material;
            if ((pMVar3) == (null))
            {
                break;
            }
            pMVar3.SetFloat(CommonRscEnumData.mID_DimmedShaderVariableName, 0.3f);
            uVar5 = (uVar5) + (1);
        }
    }

    public Animator GetAnimator(int FGNBLEPEEJI)
    {
        Animator pDVar1;
        pDVar1 = this.OEBKLGOOHHK[FGNBLEPEEJI];
        return pDVar1;
    }
}
