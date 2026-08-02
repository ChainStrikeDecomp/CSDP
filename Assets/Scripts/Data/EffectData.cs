using Google.Protobuf.Compatibility;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;
using static GameDefine;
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

    public bool GetIsPlaying()
    {
        return this.BOALAIMHCMA;
    }

    public void Play(float APOEDBONDJF = 1f, Vector3 GHAOEPKGFLJ = default, bool IKIAJKBLMEA = false, string LFMBEOFLOJM = null)
    {
        bool bVar1;
        int iVar2;
        Animator this_00;
        Animator this_01;
        GameObject this_02;
        IEnumerator routine;
        int iVar4;
        float fVar5;
        float fVar6;
        float fVar7;
        Vector3 VVar8;
        ParticleInfoStr local_150;
        AnimatorStateInfo local_a0;
        ParticleSystem.EmissionModule local_78;

        fVar7 = GHAOEPKGFLJ.z;
        fVar6 = GHAOEPKGFLJ.y;
        fVar5 = GHAOEPKGFLJ.x;
        this.Init(0.0f);
        this.ResetActiveLifeTimeChild();
        this.Show();
        this.EPEJCKHHLJP.Add(new());
        VVar8 = Vector3.zero;
        bVar1 = object.Equals(GHAOEPKGFLJ, VVar8);
        if (bVar1)
        {
            VVar8 = Vector3.zero;
            fVar7 = VVar8.z;
            fVar6 = VVar8.y;
            fVar5 = VVar8.x;
        }
        this.BFDBJKDFKDH.x = fVar5;
        this.BFDBJKDFKDH.y = fVar6;
        this.BFDBJKDFKDH.z = fVar7;
        this.FECHFGBOJHG = IKIAJKBLMEA;
        this.BOALAIMHCMA = true;
        this.SetTransform();
        this.SetScale(APOEDBONDJF);
        iVar4 = 0;
        while (true)
        {
            iVar2 = this.FIEKEHJBGIE.Count;
            if ((iVar2) <= (iVar4))
            {
                iVar4 = 0;
                do
                {
                    iVar2 = this.OEBKLGOOHHK.Count;
                    if ((iVar2) <= (iVar4))
                    {
                        this_02 = this.gameObject;
                        bVar1 = this_02.activeInHierarchy;
                        if (bVar1)
                        {
                            routine = this.TransformManager();
                            this.StartCoroutine(routine);
                        }
                        bVar1 = string.IsNullOrEmpty(this.SoundTableID);
                        if (!(bVar1))
                        {
                            SoundHelper.Play(this.SoundTableID, this.SoundDelay);
                        }
                        return;
                    }
                    this_00 = this.OEBKLGOOHHK[iVar4];
                    if ((LFMBEOFLOJM) == (null))
                    {
                        this_01 = this.OEBKLGOOHHK[iVar4];
                        var local_f8_1 = this_01.GetCurrentAnimatorStateInfo(0);
                        local_a0 = local_f8_1;
                        iVar2 = Inlined.FUN_0160dca8(local_a0);
                        this_00.Play(iVar2, 0, 0.0f);
                    }
                    else
                    {
                        this_00.Play(LFMBEOFLOJM, 0, 0.0f);
                    }
                    iVar4 = (iVar4) + (1);
                } while (true);
            }
            var local_f8 = this.FIEKEHJBGIE[iVar4];
            local_78 = local_f8.ParticleInfo.emission;
            Inlined.FUN_0161fc44(ref local_78, true);
            local_150 = this.FIEKEHJBGIE[iVar4];
            if (local_150.ParticleInfo == (null))
            {
                break;
            }
            local_150.ParticleInfo.Play();
            iVar4 = (iVar4) + (1);
        }
    }

    internal void Play_2(MonoBehaviour CJLGMOCBDOH, string ENJMEJBJNEL, Vector3 KPJMPKCIFPB, MonoBehaviour OEOJJLABFMK = null, MonoBehaviour LBGLNKLKCMK = null, float APOEDBONDJF = 1f, Vector3 GHAOEPKGFLJ = default, bool IKIAJKBLMEA = false, string LFMBEOFLOJM = null)
    {
        bool bVar2;
        int iVar3;
        GameObject pGVar4;
        BoneSocketInfo pGVar5;
        BattlePartyManager pBVar6;
        BattlePawn pBVar7;
        Transform this_00;
        BattleRule this_01;
        BattlePawn pBVar8;
        string ppSVar9;
        Transform pTVar10;
        Transform pTVar11;
        float fVar12;
        float fVar13;
        float fVar14;
        float fVar15;
        float fVar16;
        Vector3 VVar17;
        Quaternion value;
        MonoBehaviour pMStack_a0;
        string local_98;

        fVar15 = KPJMPKCIFPB.z;
        fVar13 = KPJMPKCIFPB.y;
        fVar12 = KPJMPKCIFPB.x;
        fVar14 = fVar13;
        fVar16 = fVar15;
        pMStack_a0 = CJLGMOCBDOH;
        local_98 = ENJMEJBJNEL;
        this.EPEJCKHHLJP.Add(new());
        this.OKJLCCNJICF = OEOJJLABFMK;
        this.KPJMPKCIFPB.x = KPJMPKCIFPB.x;
        this.KPJMPKCIFPB.y = fVar13;
        this.KPJMPKCIFPB.z = fVar15;
        if ((OEOJJLABFMK) == (null))
        {
            pBVar8 = null;
        }
        else
        {
            pBVar8 = OEOJJLABFMK as BattlePawn;
        }
        switch (this.PositionFollowType)
        {
            case EFFECT_FOLLOW_TYPE.CHARACTER_BASE:
                pGVar4 = OEOJJLABFMK.gameObject;
                pTVar10 = pGVar4.transform;
                break;
            case EFFECT_FOLLOW_TYPE.CHARACTER_ROOTBORN:
                bVar2 = pBVar8 != null;
                pTVar10 = null;
                if (bVar2)
                {
                    pTVar10 = pBVar8.GetRootBoneTransform();
                    //fVar12 = extraout_s0;
                }
                break;
            case EFFECT_FOLLOW_TYPE.CHARACTER_DAMAGESOCKET:
                bVar2 = pBVar8 != null;
                pTVar10 = null;
                if (bVar2)
                {
                    pGVar5 = pBVar8.GetDamageSocketInfo();
                    pTVar10 = pGVar5.BaseBoneTransform;
                    pGVar5 = pBVar8.GetDamageSocketInfo();
                    fVar15 = pGVar5.OffsetValue.y;
                    fVar13 = pGVar5.OffsetValue.z;
                    this.ICLGAGJDJOI.x = pGVar5.OffsetValue.x;
                    this.ICLGAGJDJOI.y = fVar15;
                    this.ICLGAGJDJOI.z = fVar13;
                }
                break;
            case EFFECT_FOLLOW_TYPE.CHARACTER_MESHHEIGHT:
                bVar2 = pBVar8 != null;
                pTVar10 = null;
                if (bVar2)
                {
                    pTVar10 = pBVar8.GetTransform();
                    pBVar8.GetMeshOffsetHeight();
                    this.BHKJKGBALII.x = fVar12;
                    this.BHKJKGBALII.y = fVar14;
                    this.BHKJKGBALII.z = fVar16;
                }
                break;
            case EFFECT_FOLLOW_TYPE.WORLD_ZERO:
                pTVar10 = this.HFPOFOKKJBH;
                bVar2 = pTVar10 != null;
                pTVar10 = null;
                if (bVar2)
                {
                    pTVar10 = this.HFPOFOKKJBH;
                    VVar17 = Vector3.zero;
                    fVar16 = VVar17.z;
                    fVar14 = VVar17.y;
                    fVar12 = VVar17.x;
                    VVar17.y = fVar14;
                    VVar17.x = fVar12;
                    VVar17.z = fVar16;
                    pTVar10.position = VVar17;
                    pTVar10 = null;
                    break;
                }
                break;
            case EFFECT_FOLLOW_TYPE.CHARACTER_EFFECTSOCKET_01:
                bVar2 = pBVar8 != null;
                pTVar10 = null;
                if (bVar2)
                {
                    pGVar5 = pBVar8.GetEffectSocketInfo_01();
                    if ((pGVar5) != (null))
                    {
                        pGVar5 = pBVar8.GetEffectSocketInfo_01();
                        pTVar10 = pGVar5.BaseBoneTransform;
                        pGVar5 = pBVar8.GetEffectSocketInfo_01();
                        fVar15 = pGVar5.OffsetValue.y;
                        fVar13 = pGVar5.OffsetValue.z;
                        this.ICLGAGJDJOI.x = pGVar5.OffsetValue.x;
                        this.ICLGAGJDJOI.y = fVar15;
                        this.ICLGAGJDJOI.z = fVar13;
                        break;
                    }
                    ppSVar9 = "CharacterData�?? CHARACTER_EFFECTSOCKET_01 Bone�?� �?��?�??�? �??�??";
                    LogClass.DebugLogError(ppSVar9, null);
                    pTVar10 = null;
                    break;
                }
                break;
            case EFFECT_FOLLOW_TYPE.CHARACTER_EFFECTSOCKET_02:
                bVar2 = pBVar8 != null;
                pTVar10 = null;
                if (bVar2)
                {
                    pGVar5 = pBVar8.GetEffectSocketInfo_02();
                    if ((pGVar5) == (null))
                    {
                        ppSVar9 = "CharacterData�?? CHARACTER_EFFECTSOCKET_02 Bone�?� �?��?�??�? �??�??";
                        LogClass.DebugLogError(ppSVar9, null);
                        pTVar10 = null;
                        break;
                    }
                    pGVar5 = pBVar8.GetEffectSocketInfo_02();
                    pTVar10 = pGVar5.BaseBoneTransform;
                    pGVar5 = pBVar8.GetEffectSocketInfo_02();
                    fVar15 = pGVar5.OffsetValue.y;
                    fVar13 = pGVar5.OffsetValue.z;
                    this.ICLGAGJDJOI.x = pGVar5.OffsetValue.x;
                    this.ICLGAGJDJOI.y = fVar15;
                    this.ICLGAGJDJOI.z = fVar13;
                    break;
                }
                break;
            case EFFECT_FOLLOW_TYPE.CHARACTER_EFFECTSOCKET_03:
                bVar2 = pBVar8 != null;
                pTVar10 = null;
                if (bVar2)
                {
                    pGVar5 = pBVar8.GetEffectSocketInfo_03();
                    if ((pGVar5) == (null))
                    {
                        ppSVar9 = "CharacterData�?? CHARACTER_EFFECTSOCKET_03 Bone�?� �?��?�??�? �??�??";
                        LogClass.DebugLogError(ppSVar9, null);
                        pTVar10 = null;
                        break;
                    }
                    pGVar5 = pBVar8.GetEffectSocketInfo_03();
                    pTVar10 = pGVar5.BaseBoneTransform;
                    pGVar5 = pBVar8.GetEffectSocketInfo_03();
                    fVar15 = pGVar5.OffsetValue.y;
                    fVar13 = pGVar5.OffsetValue.z;
                    this.ICLGAGJDJOI.x = pGVar5.OffsetValue.x;
                    this.ICLGAGJDJOI.y = fVar15;
                    this.ICLGAGJDJOI.z = fVar13;
                    break;
                }
                break;
            case EFFECT_FOLLOW_TYPE.CHARACTER_ATTACKER:
                bVar2 = pBVar8 != null;
                pTVar10 = null;
                if (bVar2)
                {
                    if ((pBVar8) == (null))
                    {
                        pBVar7 = null;
                    }
                    else
                    {
                        pBVar7 = pBVar8;
                    }
                    pBVar6 = BattlePartyManager.Instance;
                    iVar3 = pBVar7.GetDamageSkillAttackerUID_EachTurn();
                    pBVar7 = pBVar6.GetPawnByUID(iVar3, false);
                    bVar2 = pBVar7 != null;
                    pTVar10 = null;
                    if (bVar2)
                    {
                        pTVar10 = pBVar7.transform;
                    }
                }
                break;
            case EFFECT_FOLLOW_TYPE.LOCAL_ZERO:
                pTVar10 = this.HFPOFOKKJBH;
                bVar2 = pTVar10 != null;
                pTVar10 = null;
                if (bVar2)
                {
                    pTVar10 = this.HFPOFOKKJBH;
                    VVar17 = Vector3.zero;
                    fVar16 = VVar17.z;
                    fVar14 = VVar17.y;
                    fVar12 = VVar17.x;
                    pTVar10.localPosition = VVar17;
                    pTVar10 = null;
                    break;
                }
                break;
            case EFFECT_FOLLOW_TYPE.CHARACTER_EFFECTSOCKET_04:
                bVar2 = pBVar8 != null;
                pTVar10 = null;
                if (bVar2)
                {
                    pGVar5 = pBVar8.GetEffectSocketInfo_04();
                    if ((pGVar5) == (null))
                    {
                        ppSVar9 = "CharacterData�?? CHARACTER_EFFECTSOCKET_04 Bone�?� �?��?�??�? �??�??";
                        LogClass.DebugLogError(ppSVar9, null);
                        pTVar10 = null;
                        break;
                    }
                    pGVar5 = pBVar8.GetEffectSocketInfo_04();
                    pTVar10 = pGVar5.BaseBoneTransform;
                    pGVar5 = pBVar8.GetEffectSocketInfo_04();
                    fVar15 = pGVar5.OffsetValue.y;
                    fVar13 = pGVar5.OffsetValue.z;
                    this.ICLGAGJDJOI.x = pGVar5.OffsetValue.x;
                    this.ICLGAGJDJOI.y = fVar15;
                    this.ICLGAGJDJOI.z = fVar13;
                    break;
                }
                break;
            case EFFECT_FOLLOW_TYPE.CHARACTER_EFFECTSOCKET_05:
                bVar2 = pBVar8 != null;
                pTVar10 = null;
                if (bVar2)
                {
                    pGVar5 = pBVar8.GetEffectSocketInfo_05();
                    if ((pGVar5) == (null))
                    {
                        ppSVar9 = "CharacterData�?? CHARACTER_EFFECTSOCKET_05 Bone�?� �?��?�??�? �??�??";
                        LogClass.DebugLogError(ppSVar9, null);
                        pTVar10 = null;
                        break;
                    }
                    pGVar5 = pBVar8.GetEffectSocketInfo_05();
                    pTVar10 = pGVar5.BaseBoneTransform;
                    pGVar5 = pBVar8.GetEffectSocketInfo_05();
                    fVar15 = pGVar5.OffsetValue.y;
                    fVar13 = pGVar5.OffsetValue.z;
                    this.ICLGAGJDJOI.x = pGVar5.OffsetValue.x;
                    this.ICLGAGJDJOI.y = fVar15;
                    this.ICLGAGJDJOI.z = fVar13;
                    break;
                }
                break;
            case EFFECT_FOLLOW_TYPE.CHARACTER_EFFECTSOCKET_LEGEND:
                bVar2 = pBVar8 != null;
                pTVar10 = null;
                if (bVar2)
                {
                    pGVar5 = pBVar8.GetEffectSocketInfo_Legend();
                    if ((pGVar5) == (null))
                    {
                        ppSVar9 = "CharacterData�?? CHARACTER_EFFECTSOCKET_LEGEND Bone�?� �?��?�??�? �??�??";
                        LogClass.DebugLogError(ppSVar9, null);
                        pTVar10 = null;
                        break;
                    }
                    pGVar5 = pBVar8.GetEffectSocketInfo_Legend();
                    pTVar10 = pGVar5.BaseBoneTransform;
                    pGVar5 = pBVar8.GetEffectSocketInfo_Legend();
                    fVar15 = pGVar5.OffsetValue.y;
                    fVar13 = pGVar5.OffsetValue.z;
                    this.ICLGAGJDJOI.x = pGVar5.OffsetValue.x;
                    this.ICLGAGJDJOI.y = fVar15;
                    this.ICLGAGJDJOI.z = fVar13;
                    break;
                }
                break;
            default:
                pTVar10 = null;
                break;
            case EFFECT_FOLLOW_TYPE.NONE:
                bVar2 = OEOJJLABFMK != null;
                pTVar10 = null;
                if (bVar2)
                {
                    pTVar10 = this.HFPOFOKKJBH;
                    bVar2 = pTVar10 != null;
                    pTVar10 = null;
                    if (bVar2)
                    {
                        pTVar10 = this.HFPOFOKKJBH;
                        pGVar4 = OEOJJLABFMK.gameObject;
                        pTVar11 = pGVar4.transform;
                        VVar17 = pTVar11.position;
                        fVar16 = VVar17.z;
                        fVar14 = VVar17.y;
                        fVar12 = VVar17.x;
                        VVar17.y = fVar14;
                        VVar17.x = fVar12;
                        VVar17.z = fVar16;
                        pTVar10.position = VVar17;
                        pTVar10 = null;
                        break;
                    }
                }
                break;
        }
        pTVar11 = null;
        switch (this.RotationFollowType)
        {
            case EFFECT_FOLLOW_TYPE.CHARACTER_BASE:
                pGVar4 = LBGLNKLKCMK.gameObject;
                pTVar11 = pGVar4.transform;
                this.SetTransformParent(pTVar10, pTVar11);
                this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                return;
            case EFFECT_FOLLOW_TYPE.CHARACTER_ROOTBORN:
                bVar2 = pBVar8 != null;
                pTVar11 = null;
                if (bVar2)
                {
                    pTVar11 = pBVar8.GetRootBoneTransform();
                }
                this.SetTransformParent(pTVar10, pTVar11);
                this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                return;
            case EFFECT_FOLLOW_TYPE.CHARACTER_DAMAGESOCKET:
                bVar2 = pBVar8 != null;
                pTVar11 = null;
                if (!(bVar2))
                {
                    this.SetTransformParent(pTVar10, pTVar11);
                    this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                    return;
                }
                pGVar5 = pBVar8.GetDamageSocketInfo();
                pTVar11 = pGVar5.BaseBoneTransform;
                pGVar5 = pBVar8.GetDamageSocketInfo();
                break;
            case EFFECT_FOLLOW_TYPE.CHARACTER_MESHHEIGHT:
                bVar2 = pBVar8 != null;
                pTVar11 = null;
                if (bVar2)
                {
                    pTVar11 = pBVar8.GetTransform();
                    pBVar8.GetMeshOffsetHeight();
                    this.BHKJKGBALII.x = fVar12;
                    this.BHKJKGBALII.y = fVar14;
                    this.BHKJKGBALII.z = fVar16;
                }
                this.SetTransformParent(pTVar10, pTVar11);
                this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                return;
            default:
                this.SetTransformParent(pTVar10, pTVar11);
                this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                return;
            case EFFECT_FOLLOW_TYPE.CHARACTER_EFFECTSOCKET_01:
                bVar2 = pBVar8 != null;
                pTVar11 = null;
                if (!(bVar2))
                {
                    this.SetTransformParent(pTVar10, pTVar11);
                    this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                    return;
                }
                pGVar5 = pBVar8.GetEffectSocketInfo_01();
                if ((pGVar5) != (null))
                {
                    pGVar5 = pBVar8.GetEffectSocketInfo_01();
                    pTVar11 = pGVar5.BaseBoneTransform;
                    pGVar5 = pBVar8.GetEffectSocketInfo_01();
                    break;
                }
                ppSVar9 = "CharacterData�?? CHARACTER_EFFECTSOCKET_01 Bone�?� �?��?�??�? �??�??";
                LogClass.DebugLogError(ppSVar9, null);
                pTVar11 = null;
                this.SetTransformParent(pTVar10, pTVar11);
                this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                return;
            case EFFECT_FOLLOW_TYPE.CHARACTER_EFFECTSOCKET_02:
                bVar2 = pBVar8 != null;
                pTVar11 = null;
                if (!(bVar2))
                {
                    this.SetTransformParent(pTVar10, pTVar11);
                    this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                    return;
                }
                pGVar5 = pBVar8.GetEffectSocketInfo_02();
                if ((pGVar5) == (null))
                {
                    ppSVar9 = "CharacterData�?? CHARACTER_EFFECTSOCKET_02 Bone�?� �?��?�??�? �??�??";
                    LogClass.DebugLogError(ppSVar9, null);
                    pTVar11 = null;
                    this.SetTransformParent(pTVar10, pTVar11);
                    this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                    return;
                }
                pGVar5 = pBVar8.GetEffectSocketInfo_02();
                pTVar11 = pGVar5.BaseBoneTransform;
                pGVar5 = pBVar8.GetEffectSocketInfo_02();
                break;
            case EFFECT_FOLLOW_TYPE.CHARACTER_EFFECTSOCKET_03:
                bVar2 = pBVar8 != null;
                pTVar11 = null;
                if (!(bVar2))
                {
                    this.SetTransformParent(pTVar10, pTVar11);
                    this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                    return;
                }
                pGVar5 = pBVar8.GetEffectSocketInfo_03();
                if ((pGVar5) == (null))
                {
                    ppSVar9 = "CharacterData�?? CHARACTER_EFFECTSOCKET_03 Bone�?� �?��?�??�? �??�??";
                    LogClass.DebugLogError(ppSVar9, null);
                    pTVar11 = null;
                    this.SetTransformParent(pTVar10, pTVar11);
                    this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                    return;
                }
                pGVar5 = pBVar8.GetEffectSocketInfo_03();
                pTVar11 = pGVar5.BaseBoneTransform;
                pGVar5 = pBVar8.GetEffectSocketInfo_03();
                break;
            case EFFECT_FOLLOW_TYPE.CHARACTER_ATTACKER:
                bVar2 = pBVar8 != null;
                pTVar11 = null;
                if (bVar2)
                {
                    pBVar6 = BattlePartyManager.Instance;
                    this_01 = BattleRule.Instance;
                    iVar3 = this_01.GetSourcePawnUID();
                    pBVar8 = pBVar6.GetPawnByUID(iVar3, false);
                    bVar2 = pBVar8 != null;
                    pTVar11 = null;
                    if (bVar2)
                    {
                        pTVar11 = pBVar8.transform;
                    }
                }
                this.SetTransformParent(pTVar10, pTVar11);
                this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                return;
            case EFFECT_FOLLOW_TYPE.CHARACTER_EFFECTSOCKET_04:
                bVar2 = pBVar8 != null;
                pTVar11 = null;
                if (!(bVar2))
                {
                    this.SetTransformParent(pTVar10, pTVar11);
                    this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                    return;
                }
                pGVar5 = pBVar8.GetEffectSocketInfo_04();
                if ((pGVar5) == (null))
                {
                    ppSVar9 = "CharacterData�?? CHARACTER_EFFECTSOCKET_04 Bone�?� �?��?�??�? �??�??";
                    LogClass.DebugLogError(ppSVar9, null);
                    pTVar11 = null;
                    this.SetTransformParent(pTVar10, pTVar11);
                    this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                    return;
                }
                pGVar5 = pBVar8.GetEffectSocketInfo_04();
                pTVar11 = pGVar5.BaseBoneTransform;
                pGVar5 = pBVar8.GetEffectSocketInfo_04();
                break;
            case EFFECT_FOLLOW_TYPE.CHARACTER_EFFECTSOCKET_05:
                bVar2 = pBVar8 != null;
                pTVar11 = null;
                if (!(bVar2))
                {
                    this.SetTransformParent(pTVar10, pTVar11);
                    this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                    return;
                }
                pGVar5 = pBVar8.GetEffectSocketInfo_05();
                if ((pGVar5) == (null))
                {
                    ppSVar9 = "CharacterData�?? CHARACTER_EFFECTSOCKET_05 Bone�?� �?��?�??�? �??�??";
                    LogClass.DebugLogError(ppSVar9, null);
                    pTVar11 = null;
                    this.SetTransformParent(pTVar10, pTVar11);
                    this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                    return;
                }
                pGVar5 = pBVar8.GetEffectSocketInfo_05();
                pTVar11 = pGVar5.BaseBoneTransform;
                pGVar5 = pBVar8.GetEffectSocketInfo_05();
                break;
            case EFFECT_FOLLOW_TYPE.CHARACTER_EFFECTSOCKET_LEGEND:
                bVar2 = pBVar8 != null;
                pTVar11 = null;
                if (!(bVar2))
                {
                    this.SetTransformParent(pTVar10, pTVar11);
                    this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                    return;
                }
                pGVar5 = pBVar8.GetEffectSocketInfo_Legend();
                if ((pGVar5) == (null))
                {
                    ppSVar9 = "CharacterData�?? CHARACTER_EFFECTSOCKET_LEGEND Bone�?� �?��?�??�? �??�??";
                    LogClass.DebugLogError(ppSVar9, null);
                    pTVar11 = null;
                    this.SetTransformParent(pTVar10, pTVar11);
                    this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                    return;
                }
                pGVar5 = pBVar8.GetEffectSocketInfo_Legend();
                pTVar11 = pGVar5.BaseBoneTransform;
                pGVar5 = pBVar8.GetEffectSocketInfo_Legend();
                break;
            case EFFECT_FOLLOW_TYPE.NONE:
                bVar2 = LBGLNKLKCMK != null;
                pTVar11 = null;
                if (!(bVar2))
                {
                    this.SetTransformParent(pTVar10, pTVar11);
                    this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                    return;
                }
                pTVar11 = this.HFPOFOKKJBH;
                bVar2 = pTVar11 != null;
                pTVar11 = null;
                if (!(bVar2))
                {
                    this.SetTransformParent(pTVar10, pTVar11);
                    this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                    return;
                }
                pTVar11 = this.HFPOFOKKJBH;
                pGVar4 = LBGLNKLKCMK.gameObject;
                this_00 = pGVar4.transform;
                value = this_00.rotation;
                pTVar11.rotation = value;
                pTVar11 = null;
                this.SetTransformParent(pTVar10, pTVar11);
                this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
                return;
        }
        fVar14 = pGVar5.OffsetValue.y;
        fVar12 = pGVar5.OffsetValue.z;
        this.ICLGAGJDJOI.x = pGVar5.OffsetValue.x;
        this.ICLGAGJDJOI.y = fVar14;
        this.ICLGAGJDJOI.z = fVar12;
        this.SetTransformParent(pTVar10, pTVar11);
        this.Play(APOEDBONDJF, GHAOEPKGFLJ, IKIAJKBLMEA, LFMBEOFLOJM);
        return;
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

    public void SetScale(float APOEDBONDJF)
    {
        ParticleSystem pPVar1;
        int iVar2;
        GameObject this_00;
        Transform this_01;
        int index;
        Vector3 VVar3;
        ParticleInfoStr EStack_1c0;
        ParticleInfoStr local_168;
        ParticleInfoStr EStack_110;
        ParticleInfoStr local_b8;

        index = 0;
        while (true)
        {
            iVar2 = this.FIEKEHJBGIE.Count;
            if ((iVar2) <= (index))
            {
                this_00 = this.gameObject;
                this_01 = this_00.transform;
                VVar3 = Vector3.one;
                VVar3 = APOEDBONDJF * VVar3;
                this_01.localScale = VVar3;
                return;
            }
            local_b8 = this.FIEKEHJBGIE[index];
            pPVar1 = local_b8.ParticleInfo;
            EStack_110 = this.FIEKEHJBGIE[index];
            pPVar1.startSize = (EStack_110.StartSize_Origin) * (APOEDBONDJF);
            if ((this.FIEKEHJBGIE) == (null))
            {
                break;
            }
            local_168 = this.FIEKEHJBGIE[index];
            pPVar1 = local_168.ParticleInfo;
            EStack_1c0 = this.FIEKEHJBGIE[index];
            pPVar1.startSpeed = (EStack_1c0.StartSpeed_Origin) * (APOEDBONDJF);
            index = (index) + (1);
        }
    }

    public void SetTransform()
    {
        EFFECT_FOLLOW_TYPE uVar1;
        bool bVar3;
        object[] pOVar4;
        string pSVar7;
        Pawn this_00;
        Transform pTVar10;
        Transform this_01;
        float fVar11;
        float in_s1;
        float fVar12;
        float fVar13;
        float fVar14;
        Vector3 VVar15;
        Vector3 VVar16;
        Quaternion QVar17;
        Quaternion rhs;
        EFFECT_FOLLOW_TYPE local_68;
        EFFECT_FOLLOW_TYPE local_64;

        uVar1 = (this.PositionFollowType);
        if (uVar1 == EFFECT_FOLLOW_TYPE.NONE || uVar1 == EFFECT_FOLLOW_TYPE.WORLD_ZERO || uVar1 == EFFECT_FOLLOW_TYPE.LOCAL_ZERO)
        {
            uVar1 = (this.RotationFollowType);
            if (uVar1 != EFFECT_FOLLOW_TYPE.NONE && uVar1 != EFFECT_FOLLOW_TYPE.WORLD_ZERO && uVar1 != EFFECT_FOLLOW_TYPE.LOCAL_ZERO)
            {
                pTVar10 = this.LBGLNKLKCMK;
                bVar3 = pTVar10 == null;
                if (bVar3)
                {
                    pOVar4 = new object[4];
                    pOVar4[0] = "PositionParent is null : ";
                    pSVar7 = this.name;
                    pOVar4[1] = pSVar7;
                    pOVar4[2] = ", ";
                    local_68 = this.RotationFollowType;
                    pOVar4[3] = local_68;
                    pSVar7 = string.Concat(pOVar4);
                    LogClass.DebugLogError(pSVar7, null);
                }
                this_01 = this.HFPOFOKKJBH;
                pTVar10 = this.LBGLNKLKCMK;
                if ((this.RotationFollowType) == EFFECT_FOLLOW_TYPE.CHARACTER_ATTACKER)
                {
                    QVar17 = pTVar10.rotation;
                    rhs = Quaternion.Euler(0.0f, 180.0f, 0.0f);
                    QVar17 = QVar17 * rhs;
                    fVar14 = QVar17.w;
                    fVar13 = QVar17.z;
                    fVar12 = QVar17.y;
                    fVar11 = QVar17.x;
                    this_01.rotation = QVar17;
                }
                else
                {
                    QVar17 = pTVar10.rotation;
                    fVar14 = QVar17.w;
                    fVar13 = QVar17.z;
                    fVar12 = QVar17.y;
                    fVar11 = QVar17.x;
                }
                QVar17.y = fVar12;
                QVar17.x = fVar11;
                QVar17.w = fVar14;
                QVar17.z = fVar13;
                this_01.rotation = QVar17;
            }
            return;
        }
        pTVar10 = this.OEOJJLABFMK;
        bVar3 = pTVar10 == null;
        if (bVar3)
        {
            pOVar4 = new object[4];
            pOVar4[0] = "PositionParent is null : ";
            pSVar7 = this.name;
            pOVar4[1] = pSVar7;
            pOVar4[2] = ", ";
            local_64 = this.PositionFollowType;
            pOVar4[3] = local_64;
            pSVar7 = string.Concat(pOVar4);
            LogClass.DebugLogError(pSVar7, null);
        }
        if ((this.FECHFGBOJHG) != (false))
        {
            this_00 = this.OKJLCCNJICF as Pawn;
            bVar3 = this_00 != null;
            if (bVar3)
            {
                var VVar17 = this_00.GetCurrentRotation();
                VVar16 = Vector3.up;
                VVar15.y = VVar16.y;
                VVar15.x = VVar16.z;
                VVar15.z = VVar16.x;
                QVar17 = Quaternion.AngleAxis(VVar17.y, VVar15);
                VVar16 = QVar17 * this.BFDBJKDFKDH;
                this.BFDBJKDFKDH.x = VVar16.x;
                this.BFDBJKDFKDH.y = VVar16.y;
                this.BFDBJKDFKDH.z = VVar16.z;
            }
        }
        pTVar10 = this.HFPOFOKKJBH;
        VVar15 = this.OEOJJLABFMK.position;
        VVar16 = this.ICLGAGJDJOI;
        VVar16 = VVar15 + VVar16;
        VVar16 = VVar16 + this.BFDBJKDFKDH;
        pTVar10.position = VVar16;
        uVar1 = (this.RotationFollowType);
        if (uVar1 != EFFECT_FOLLOW_TYPE.CHARACTER_BASE && uVar1 != EFFECT_FOLLOW_TYPE.WORLD_ZERO && uVar1 != EFFECT_FOLLOW_TYPE.LOCAL_ZERO)
        {
            pTVar10 = this.LBGLNKLKCMK;
            bVar3 = pTVar10 == null;
            if (bVar3)
            {
                pOVar4 = new object[4];
                pOVar4[0] = "PositionParent is null : ";
                pSVar7 = this.name;
                pOVar4[1] = pSVar7;
                pOVar4[2] = ", ";
                local_68 = this.RotationFollowType;
                pOVar4[3] = local_68;
                pSVar7 = string.Concat(pOVar4);
                LogClass.DebugLogError(pSVar7, null);
            }
            this_01 = this.HFPOFOKKJBH;
            pTVar10 = this.LBGLNKLKCMK;
            if ((this.RotationFollowType) == EFFECT_FOLLOW_TYPE.CHARACTER_ATTACKER)
            {
                QVar17 = pTVar10.rotation;
                rhs = Quaternion.Euler(0.0f, 180.0f, 0.0f);
                QVar17 = QVar17 * rhs;
                fVar14 = QVar17.w;
                fVar13 = QVar17.z;
                fVar12 = QVar17.y;
                fVar11 = QVar17.x;
                this_01.rotation = QVar17;
            }
            else
            {
                QVar17 = pTVar10.rotation;
                fVar14 = QVar17.w;
                fVar13 = QVar17.z;
                fVar12 = QVar17.y;
                fVar11 = QVar17.x;
            }
            QVar17.y = fVar12;
            QVar17.x = fVar11;
            QVar17.w = fVar14;
            QVar17.z = fVar13;
            this_01.rotation = QVar17;
        }
        return;
    }

    public void SetTransformParent(Transform OEOJJLABFMK, Transform LBGLNKLKCMK)
    {
        bool bVar1;
        bVar1 = OEOJJLABFMK != null;
        if (bVar1)
        {
            this.OEOJJLABFMK = OEOJJLABFMK;
        }
        bVar1 = LBGLNKLKCMK != null;
        if (bVar1)
        {
            this.LBGLNKLKCMK = LBGLNKLKCMK;
        }
        return;
    }

    public IEnumerator TransformManager()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        float fVar1;
        MonoBehaviour x;
        string value;
        bool bVar2;
        bool bVar3;
        int iVar4;
        int iVar5;
        Transform this_00;
        Animator pDVar6;
        bool uVar7;
        Type this_01;
        object[] parameters;
        EffectData pEVar8;
        EffectData this_03;
        List<CallbackInfoStr> this_04;
        int index;
        int iVar11;
        float fVar12;
        Vector3 VVar15;

        bool LEIOGFBHEON = false;
        bool EMFMNLEAPBB = false;

        while (true)
        {
            if ((3) < (DKPPOLODFOJ))
            {
                yield break;
            }
            this_03 = this;
            switch (DKPPOLODFOJ)
            {
                case 0:
                    DKPPOLODFOJ = -(1);
                    LEIOGFBHEON = false;
                    EMFMNLEAPBB = true;
                    break;
                case 1:
                    DKPPOLODFOJ = -(1);
                    goto LAB_01a1bdd0;
                case 2:
                    DKPPOLODFOJ = -(1);
                    this_00 = this_03.transform;
                    VVar15 = this_00.position;
                    this_03.ProcessingTransform();
                    if (((this_03.BOALAIMHCMA) != (false)) && ((this_03.OCGMFMKLJPJ) == (false)))
                    {
                        index = 0;
                        while (true)
                        {
                            iVar5 = this_03.EPEJCKHHLJP.Count;
                            this_04 = this_03.EPEJCKHHLJP;
                            if ((iVar5) <= (index))
                            {
                                break;
                            }
                            var local_f8 = this_04[index];
                            value = local_f8.cbMethodName;
                            x = local_f8.cbTarget;
                            fVar1 = local_f8.timer;
                            iVar11 = 0;
                            bVar3 = true;
                            while (true)
                            {
                                iVar4 = this_03.OEBKLGOOHHK.Count;
                                if ((iVar4) <= (iVar11))
                                {
                                    break;
                                }
                                pDVar6 = this_03.OEBKLGOOHHK[iVar11];
                                var local_f8_1 = pDVar6.GetCurrentAnimatorStateInfo(0);
                                var local_a0 = local_f8_1;
                                fVar12 = Inlined.FUN_0160dcb0(local_a0);
                                pDVar6 = this_03.OEBKLGOOHHK[iVar11];
                                bVar3 = (bVar3) & ((1.0f) <= (fVar12));
                                local_f8_1 = pDVar6.GetNextAnimatorStateInfo(0);
                                local_a0 = local_f8_1;
                                uVar7 = Inlined.FUN_0160dcc0(local_a0);
                                if (uVar7)
                                {
                                    this_03.OCGMFMKLJPJ = true;
                                }
                                iVar11 = (iVar11) + (1);
                            }
                            iVar11 = 0;
                            while (true)
                            {
                                iVar4 = this_03.FIEKEHJBGIE.Count;
                                if ((iVar4) <= (iVar11))
                                {
                                    break;
                                }
                                var local_f8_1 = this_03.FIEKEHJBGIE[iVar11];
                                bVar2 = local_f8_1.ParticleInfo.isPlaying;
                                bVar3 = (bVar3) & (!(bVar2));
                                iVar11 = (iVar11) + (1);
                            }
                            if (bVar3)
                            {
                                bVar3 = x != null;
                                if ((bVar3) && !string.IsNullOrEmpty(value))
                                {
                                    this_01 = x.GetType();
                                    var this_02 = this_01.GetMethod(value);
                                    parameters = new object[0];
                                    pEVar8 = this_03.GetReference();
                                    parameters[0] = pEVar8;
                                    this_02.Invoke(x, parameters);
                                }
                                this_03.EPEJCKHHLJP.RemoveAt(index);
                                index = (index) + (-(1));
                            }
                            else
                            {
                                fVar12 = Time.deltaTime;
                                local_f8.timer = (fVar1) + (fVar12);
                                local_f8.cbTarget = x;
                                local_f8.cbMethodName = value;
                                this_03.EPEJCKHHLJP[index] = local_f8;
                            }
                            index = (index) + (1);
                        }
                        iVar5 = this_04.Count;
                        if ((iVar5) == (0))
                        {
                            this_03.Stop(false);
                        }
                    }
                    iVar5 = 3;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar5;
                    yield return HNDLHAEMIJF; continue;
                case 3:
                    DKPPOLODFOJ = -(1);
                    break;
            }
            if ((this_03.ENHNOMCPAAA) == (false))
            {
                yield break;
            }
            if ((LEIOGFBHEON) == (false))
            {
                HNDLHAEMIJF = null;
                LEIOGFBHEON = true;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
        LAB_01a1bdd0:
            if ((EMFMNLEAPBB) == (false))
            {
                this_00 = this_03.transform;
                VVar15 = this_00.position;
                this_03.ProcessingTransform();
                if (((this_03.BOALAIMHCMA) != (false)) && ((this_03.OCGMFMKLJPJ) == (false)))
                {
                    index = 0;
                    while (true)
                    {
                        iVar5 = this_03.EPEJCKHHLJP.Count;
                        this_04 = this_03.EPEJCKHHLJP;
                        if ((iVar5) <= (index))
                        {
                            break;
                        }
                        var local_f8 = this_04[index];
                        value = local_f8.cbMethodName;
                        x = local_f8.cbTarget;
                        fVar1 = local_f8.timer;
                        iVar11 = 0;
                        bVar3 = true;
                        while (true)
                        {
                            iVar4 = this_03.OEBKLGOOHHK.Count;
                            if ((iVar4) <= (iVar11))
                            {
                                break;
                            }
                            pDVar6 = this_03.OEBKLGOOHHK[iVar11];
                            var local_f8_1 = pDVar6.GetCurrentAnimatorStateInfo(0);
                            var local_a0 = local_f8_1;
                            fVar12 = Inlined.FUN_0160dcb0(local_a0);
                            pDVar6 = this_03.OEBKLGOOHHK[iVar11];
                            bVar3 = (bVar3) & ((1.0f) <= (fVar12));
                            local_f8_1 = pDVar6.GetNextAnimatorStateInfo(0);
                            local_a0 = local_f8_1;
                            uVar7 = Inlined.FUN_0160dcc0(local_a0);
                            if (uVar7)
                            {
                                this_03.OCGMFMKLJPJ = true;
                            }
                            iVar11 = (iVar11) + (1);
                        }
                        iVar11 = 0;
                        while (true)
                        {
                            iVar4 = this_03.FIEKEHJBGIE.Count;
                            if ((iVar4) <= (iVar11))
                            {
                                break;
                            }
                            var local_f8_1 = this_03.FIEKEHJBGIE[iVar11];
                            bVar2 = local_f8_1.ParticleInfo.isPlaying;
                            bVar3 = (bVar3) & (!(bVar2));
                            iVar11 = (iVar11) + (1);
                        }
                        if (bVar3)
                        {
                            bVar3 = x != null;
                            if ((bVar3) && !string.IsNullOrEmpty(value))
                            {
                                this_01 = x.GetType();
                                var this_02 = this_01.GetMethod(value);
                                parameters = new object[0];
                                pEVar8 = this_03.GetReference();
                                parameters[0] = pEVar8;
                                this_02.Invoke(x, parameters);
                            }
                            this_03.EPEJCKHHLJP.RemoveAt(index);
                            index = (index) + (-(1));
                        }
                        else
                        {
                            fVar12 = Time.deltaTime;
                            local_f8.timer = (fVar1) + (fVar12);
                            local_f8.cbTarget = x;
                            local_f8.cbMethodName = value;
                            this_03.EPEJCKHHLJP[index] = local_f8;
                        }
                        index = (index) + (1);
                    }
                    iVar5 = this_04.Count;
                    if ((iVar5) == (0))
                    {
                        this_03.Stop(false);
                    }
                }
                iVar5 = 3;
                HNDLHAEMIJF = null;
            }
            else
            {
                EMFMNLEAPBB = false;
                HNDLHAEMIJF = null;
                iVar5 = 2;
            }
            DKPPOLODFOJ = iVar5;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void ProcessingTransform()
    {
        bool bVar1;
        int iVar2;
        int uVar5;
        int iVar6;
        Transform pTVar7;
        MeshRenderer[] pMVar8;
        float fVar9;
        float fVar11;
        Vector3 VVar16;
        Vector3 VVar17;
        Quaternion QVar18;
        Quaternion rhs;
        Vector3 b;
        Vector3 b_00;
        Vector3 b_01;
        ParticleInfoStr local_e8;
        float fVar13;
        float fVar15;

        var uVar5_2 = this.PositionFollowType;
        if (((this.IsFollowOnPlaying) != (false)) && (uVar5_2 != EFFECT_FOLLOW_TYPE.CHARACTER_BASE && uVar5_2 != EFFECT_FOLLOW_TYPE.WORLD_ZERO && uVar5_2 != EFFECT_FOLLOW_TYPE.LOCAL_ZERO))
        {
            pTVar7 = this.OEOJJLABFMK;
            bVar1 = pTVar7 != null;
            if (bVar1)
            {
                pTVar7 = this.HFPOFOKKJBH;
                VVar16 = this.OEOJJLABFMK.position;
                VVar17 = this.ICLGAGJDJOI;
                VVar17 = VVar16 + VVar17;
                VVar17 = VVar17 + this.BFDBJKDFKDH;
                VVar17 = VVar17 + this.BHKJKGBALII;
                pTVar7.position = VVar17;
            }
            if ((this.AutoChangePos_MeshEffect) != (false))
            {
                fVar9 = this.KPJMPKCIFPB.x;
                fVar11 = this.KPJMPKCIFPB.z;
                uVar5 = 0;
                while (true)
                {
                    if ((this.NPGDGLJNFNA.Length) <= (uVar5))
                    {
                        break;
                    }
                    pMVar8 = this.NPGDGLJNFNA;
                    pTVar7 = pMVar8[uVar5].transform;
                    VVar17 = this.HFPOFOKKJBH.position;
                    VVar16 = this.PGBCMBFNAML[uVar5];
                    VVar17 = VVar17 + VVar16;
                    b.y = 0.0f;
                    b.x = (fVar9) * (0.0f);
                    b.z = (fVar11) * (0.5f);
                    VVar17 = VVar17 - b;
                    pTVar7.position = VVar17;
                    uVar5 = (uVar5) + (1);
                }
            }
            if ((this.AutoChangePos_ParticleSystem) != (false))
            {
                fVar9 = this.KPJMPKCIFPB.x;
                fVar11 = this.KPJMPKCIFPB.z;
                iVar6 = 0;
                while (true)
                {
                    iVar2 = this.FIEKEHJBGIE.Count;
                    if ((iVar2) <= (iVar6))
                    {
                        break;
                    }
                    local_e8 = this.FIEKEHJBGIE[iVar6];
                    pTVar7 = local_e8.ParticleInfo.transform;
                    VVar17 = this.HFPOFOKKJBH.position;
                    VVar16 = this.PKENIFEJBBF[iVar6];
                    b_00 = VVar16;
                    VVar17 = VVar17 + b_00;
                    b_01.y = 0.0f;
                    b_01.x = (fVar9) * (0.0f);
                    b_01.z = (fVar11) * (0.5f);
                    VVar17 = VVar17 - b_01;
                    pTVar7.position = VVar17;
                    iVar6 = (iVar6) + (1);
                }
            }
        }
        var uVar5_1 = (this.RotationFollowType);
        if (uVar5_1 != EFFECT_FOLLOW_TYPE.CHARACTER_BASE && uVar5_1 != EFFECT_FOLLOW_TYPE.WORLD_ZERO && uVar5_1 != EFFECT_FOLLOW_TYPE.LOCAL_ZERO)
        {
            pTVar7 = this.LBGLNKLKCMK;
            bVar1 = pTVar7 != null;
            if (bVar1)
            {
                var iVar6_1 = this.RotationFollowType;
                pTVar7 = this.HFPOFOKKJBH;
                QVar18 = this.LBGLNKLKCMK.rotation;
                fVar15 = QVar18.w;
                fVar13 = QVar18.z;
                fVar11 = QVar18.y;
                fVar9 = QVar18.x;
                if ((iVar6_1) == EFFECT_FOLLOW_TYPE.CHARACTER_ATTACKER)
                {
                    rhs = Quaternion.Euler(0.0f, 180.0f, 0.0f);
                    QVar18 = QVar18 * rhs;
                    fVar15 = QVar18.w;
                    fVar13 = QVar18.z;
                    fVar11 = QVar18.y;
                    fVar9 = QVar18.x;
                }
                QVar18.y = fVar11;
                QVar18.x = fVar9;
                QVar18.w = fVar15;
                QVar18.z = fVar13;
                pTVar7.rotation = QVar18;
            }
        }
        return;
    }
}
