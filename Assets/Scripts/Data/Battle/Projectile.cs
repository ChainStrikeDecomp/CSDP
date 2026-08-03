using System.Collections.Generic;
using System;
using UnityEngine;
using System.Linq;
using System.Collections;
using static GameDefine;

public class Projectile : MonoBehaviour
{
    private EProjectileState AGIGKBCNFEH;
    public GameObject mPrefab;
    public string mStartBoneName;
    public Vector3 mStartOffset;
    public GameDefine.EPROJECTILE_DEST_TYPE mDestinationTypeEnum;
    public GameDefine.EPROJECTILE_MOVING_TYPE mMovingTypeEnum;
    public string mHitCameraAnimEventName;
    public string mHitSoundTableID;
    public GameObject mHitPrefab;
    public Vector3 mHitPrefabOffect;
    public bool mIgnoreDistanceTime;
    public float mSpeed;
    public float mCurveScale;
    private int PDEPCOFLGNK;
    private bool ADIBBEIKLJC;
    private bool PJJFIMEAJMI;
    private Action KFNKCOBGPJE;
    public ProjectileSetting[] mArrProjectile;
    private int LHCDPIOFCHH;
    private int KAMNGIFFIAF;
    private int BCBOKLOEEOD;
    private int JELFAOMPFFM;
    private int PLBNBOAOLCE;
    private bool IBBIFKACJDO;
    private bool OCAHLKDCOPK;
    private Vector3 MMOPFNDCFEL;
    private Vector3 FLMOMBNOFBN;
    private Transform EOKFAOPJIBH;
    private WeakReference BHPPNFIDFFP;
    private float EKGCJEHIGLL;
    private float CMGIGEGJDDM;
    private Quaternion CFCDOKELAHA;
    private List<ProjectileData> FLDNIHADFGP;

    public enum EProjectileState
    {
        None = 0,
        Fire = 1,
        Move = 2,
        Hit = 3
    }

    [Serializable]
    public class ProjectileSetting
    {
        public AnimationCurve mAcceleration;
        public AnimationCurve mCurveX;
        public AnimationCurve mCurveY;
        public AnimationCurve mCurveZ;
        public Vector3 mShakeRange;
        public Vector3 mShakeCount;
        public bool mCopyXaxis;
        public bool mLookAt;

        public ProjectileSetting() {  }
    }

    public class ProjectileData
    {
        public ProjectileSetting mProjectileSetting;
        public Transform mTransformCurveDummy;
        public MonoBehaviourEffect mMonoBehaviourEffect;
        public EffectData mEffectData;
        public EffectData mEffectDataHit;
        public bool mIsDuplicateXaxis;
        public bool mIsLookAt;
        public AnimationCurve[] mArrShakeCurve;

        public ProjectileData() 
        {
            var pAVar1 = new AnimationCurve[3];

            var pKVar2 = new Keyframe[2];
            pKVar2[0] = new Keyframe(0, 0, 0, 0);
            pKVar2[1] = new Keyframe(1, 0, 0, 0);

            var pAVar4 = new AnimationCurve(pKVar2);
            pAVar1[0] = pAVar4;

            pKVar2 = new Keyframe[2];
            pKVar2[0] = new Keyframe(0, 0, 0, 0);
            pKVar2[1] = new Keyframe(1, 0, 0, 0);

            pAVar4 = new AnimationCurve(pKVar2);
            pAVar1[1] = pAVar4;

            pKVar2 = new Keyframe[2];
            pKVar2[0] = new Keyframe(0, 0, 0, 0);
            pKVar2[1] = new Keyframe(1, 0, 0, 0);

            pAVar4 = new AnimationCurve(pKVar2);
            pAVar1[2] = pAVar4;
            mArrShakeCurve = pAVar1;
        }
    }

    public class MonoBehaviourEffect : MonoBehaviour
    {
    }

    public void Awake()
    {
        List<ProjectileData> this_00;
        WeakReference this_01;
        Quaternion QVar1;

        this.BCBOKLOEEOD = 0;
        this.IBBIFKACJDO = false;
        this.OCAHLKDCOPK = false;
        this.EKGCJEHIGLL = 0.0f;
        this.CMGIGEGJDDM = 0.0f;
        this.LHCDPIOFCHH = 0;
        this.KAMNGIFFIAF = -(1);
        QVar1 = Quaternion.identity;
        this.CFCDOKELAHA = QVar1;
        this_00 = new();
        this.FLDNIHADFGP = this_00;
        this.ADIBBEIKLJC = false;
        this.PJJFIMEAJMI = false;
        this.KFNKCOBGPJE = null;
        this_01 = new(this);
        this.BHPPNFIDFFP = this_01;
        return;
    }

    public void Start()
    {
        GameObject this_00;
        Transform pTVar1;
        IEnumerator routine;
        float uVar3;
        float uVar4;
        float uVar5;
        Vector3 VVar6;
        Quaternion value;

        this_00 = this.gameObject;
        pTVar1 = this_00.transform;
        this.EOKFAOPJIBH = pTVar1;
        VVar6 = Vector3.zero;
        pTVar1.position = VVar6;
        pTVar1 = this.EOKFAOPJIBH;
        value = Quaternion.identity;
        uVar5 = value.z;
        uVar4 = value.y;
        uVar3 = value.x;
        pTVar1.localRotation = value;
        pTVar1 = this.EOKFAOPJIBH;
        VVar6 = Vector3.one;
        VVar6.x = uVar3;
        VVar6.y = uVar4;
        VVar6.z = uVar5;
        pTVar1.localScale = VVar6;
        this.AGIGKBCNFEH = 0;
        this.ADIBBEIKLJC = false;
        this.PJJFIMEAJMI = false;
        this.KFNKCOBGPJE = null;
        this.CreateProjectile();
        routine = this.FSM();
        this.StartCoroutine(routine);
        return;
    }

    public void CreateProjectile()
    {
        int iVar1;
        bool bVar2;
        bool bVar3;
        int uVar4;
        GameObject pGVar6;
        Transform pTVar7;
        GameObject pGVar8;
        MonoBehaviourEffect this_00;
        UPResourceManager pUVar9;
        string pSVar10;
        GameObject pAVar11;
        EffectData pUVar12;
        float[] lVar13;
        float[] uVar14;
        RandomClass pRVar15;
        MonoBehaviourEffect pHVar8;
        int uVar17;
        ProjectileSetting[] pPVar18;
        uint uVar19;
        long lVar20;
        UnityEngine.Object x;
        ProjectileSetting pPVar21;
        AnimationCurve[] lVar22;
        AnimationCurve pAVar23;
        float fVar24;
        float fVar25;
        float fVar26;
        float fVar27;
        float fVar27_1;
        Keyframe KStack_e0;
        Keyframe KStack_c0;
        ProjectileData auVar26;
        ProjectileData auVar28;

        uVar19 = 0;
        while (true)
        {
            if ((this.mArrProjectile.Length) <= (uVar19))
            {
                return;
            }
            pPVar18 = this.mArrProjectile;
            pPVar21 = pPVar18[uVar19];
            auVar26 = new();
            auVar26.mProjectileSetting = pPVar21;
            pGVar6 = new();
            pTVar7 = pGVar6.transform;
            auVar26.mTransformCurveDummy = pTVar7;
            pTVar7.parent = this.EOKFAOPJIBH;
            pGVar8 = new();
            this_00 = pGVar8.AddComponent<MonoBehaviourEffect>();
            auVar26.mMonoBehaviourEffect = this_00;
            pTVar7 = this_00.transform;
            pTVar7.parent = this.EOKFAOPJIBH;
            iVar1 = this.PDEPCOFLGNK;
            bVar2 = auVar26.mProjectileSetting.mCopyXaxis;
            iVar1 = iVar1 << (bVar2 ? 1 : 0);
            pUVar9 = UPResourceManager.Instance;
            pSVar10 = this.mPrefab.name;
            pAVar11 = pUVar9.LoadResourceLimit<GameObject>(pSVar10, this.mPrefab, iVar1, null);
            pUVar12 = pAVar11.GetComponent<EffectData>();
            auVar26.mEffectData = pUVar12;
            pGVar8 = pUVar12.gameObject;
            UtilityClass.SetActiveSafe(pGVar8, false);
            x = this.mHitPrefab;
            bVar3 = x != null;
            if (bVar3)
            {
                pUVar9 = UPResourceManager.Instance;
                pSVar10 = this.mHitPrefab.name;
                pAVar11 = pUVar9.LoadResourceLimit<GameObject>(pSVar10, this.mHitPrefab, iVar1, null);
                pUVar12 = pAVar11.GetComponent<EffectData>();
                auVar26.mEffectDataHit = pUVar12;
            }
            auVar26.mIsDuplicateXaxis = false;
            auVar26.mIsLookAt = auVar26.mProjectileSetting.mLookAt;
            lVar13 = new float[3];
            uVar17 = lVar13.Length;
            if ((uVar17) == (0))
            {
                break;
            }
            lVar13[0] = pPVar21.mShakeRange.x;
            lVar13[1] = pPVar21.mShakeRange.y;
            lVar13[2] = pPVar21.mShakeRange.z;
            uVar14 = new float[3];
            uVar17 = uVar14.Length;
            uVar14[0] = (pPVar21.mShakeCount.x) * (0.5f);
            uVar14[1] = (pPVar21.mShakeCount.y) * (0.5f);
            uVar17 = 0;
            uVar14[2] = (pPVar21.mShakeCount.z) * (0.5f);
            while (true)
            {
                if (((lVar13.Length) <= (uVar17)))
                {
                    break;
                }
                lVar20 = uVar17;
                if ((0.0) < (lVar13[lVar20]))
                {
                    lVar22 = auVar26.mArrShakeCurve;
                    pAVar23 = lVar22[lVar20];
                    pAVar23.RemoveKey(1);
                    lVar22 = auVar26.mArrShakeCurve;
                    pAVar23 = lVar22[lVar20];
                    pAVar23.RemoveKey(0);
                    fVar26 = uVar14[lVar20];
                    fVar26 = Mathf.Max(1.0f, fVar26);
                    fVar27 = 0.0f;
                    do
                    {
                        lVar22 = auVar26.mArrShakeCurve;
                        pAVar23 = lVar22[lVar20];
                        pRVar15 = RandomClass.Instance;
                        fVar24 = pRVar15.Random_BaseFloat(0.5f, 0.8f, false);
                        pRVar15 = RandomClass.Instance;
                        fVar25 = pRVar15.Random_BaseFloat(0.5f, 0.8f, false);
                        KStack_c0 = new(fVar27, 0.0f, fVar24, fVar25);
                        KStack_e0 = KStack_c0;
                        uVar4 = pAVar23.AddKey(KStack_e0);
                        fVar27_1 = fVar27;
                        fVar27 = 1.0f / fVar26 + fVar27;
                    } while (((fVar27_1) < (1.0)) && fVar27 < 2.0);
                }
                uVar17 = (uVar17) + (1);
            }
            this.FLDNIHADFGP.Add(auVar26);
            if (auVar26.mProjectileSetting.mCopyXaxis != false)
            {
                auVar28 = new();
                auVar28.mProjectileSetting = pPVar21;
                pTVar7 = pGVar6.transform;
                auVar28.mTransformCurveDummy = pTVar7;
                pTVar7.parent = this.EOKFAOPJIBH;
                pGVar6 = new();
                pHVar8 = pGVar6.AddComponent<MonoBehaviourEffect>();
                auVar28.mMonoBehaviourEffect = pHVar8;
                pTVar7 = pHVar8.transform;
                pTVar7.parent = this.EOKFAOPJIBH;
                pUVar9 = UPResourceManager.Instance;
                pSVar10 = this.mPrefab.name;
                pAVar11 = pUVar9.LoadResourceLimit<GameObject>(pSVar10, this.mPrefab, iVar1, null);
                pUVar12 = pAVar11.GetComponent<EffectData>();
                auVar28.mEffectData = pUVar12;
                pGVar6 = pUVar12.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, false);
                auVar28.mIsDuplicateXaxis = true;
                auVar28.mArrShakeCurve = auVar26.mArrShakeCurve;
                this.FLDNIHADFGP.Add(auVar28);
            }
            uVar19 = (uVar19) + (1);
        }
    }


    private IEnumerator FSM()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        Projectile __4__this = this;

        int iVar1;
        string methodName;
        EProjectileState piVar6;
        Coroutine pCVar7;
        int iVar8;
        Projectile this_00;

        while(true)
        {
            iVar1 = DKPPOLODFOJ;
            this_00 = __4__this;
            if ((iVar1) == (2))
            {
                DKPPOLODFOJ = -(1);
                piVar6 = this_00.AGIGKBCNFEH;
                if (AGIGKBCNFEH != EProjectileState.None)
                {
                    methodName = piVar6.ToString();
                    pCVar7 = this_00.StartCoroutine(methodName);
                    iVar8 = 1;
                    HNDLHAEMIJF = pCVar7;
                    DKPPOLODFOJ = iVar8;
                    yield return HNDLHAEMIJF;
                    continue;
                }
            }
            else
            {
                if ((iVar1) != (1))
                {
                    if ((iVar1) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    piVar6 = this_00.AGIGKBCNFEH;
                    if (AGIGKBCNFEH != EProjectileState.None)
                    {
                        methodName = piVar6.ToString();
                        pCVar7 = this_00.StartCoroutine(methodName);
                        iVar8 = 1;
                        HNDLHAEMIJF = pCVar7;
                        DKPPOLODFOJ = iVar8;
                        yield return HNDLHAEMIJF;
                        continue;
                    }
                }
                DKPPOLODFOJ = -(1);
            }
            pCVar7 = null;
            iVar8 = 2;
            HNDLHAEMIJF = pCVar7;
            DKPPOLODFOJ = iVar8;
            yield return HNDLHAEMIJF;
        }
    }

    public void SetLoadResourceCountMax(int NPKGEJBHFOE)
    {
        this.PDEPCOFLGNK = NPKGEJBHFOE;
        return;
    }

    public void Play(int GAOMHIDIAED, int NOEMIBLBOMB, Vector2 MACPLHLJBKI, int PBEINHFNOPI, int CGJMPPHBDIJ, bool KIHKGKNPMND, bool BFCBEMBLHAG, int JBKFDPICLOB)
    {
        bool bVar1;
        BattlePartyManager pBVar2;
        BattlePawn this_00;
        BattlePawn pBVar3;
        Transform pTVar4;
        BoneSocketInfo pGVar5;
        float fVar7;
        float fVar9;
        float fVar11;
        float fVar12;
        float fVar13;
        Vector3 VVar14;
        Vector3 VVar15;
        Quaternion QVar16;
        Vector3 b;
        BattlePawnSkillStr GStack_148;
        float fVar8;
        float fVar10;

        fVar9 = MACPLHLJBKI.y;
        fVar7 = fVar9;
        this.LHCDPIOFCHH = GAOMHIDIAED;
        this.KAMNGIFFIAF = CGJMPPHBDIJ;
        this.JELFAOMPFFM = JBKFDPICLOB;
        this.PLBNBOAOLCE = PBEINHFNOPI;
        this.BCBOKLOEEOD = NOEMIBLBOMB;
        this.IBBIFKACJDO = KIHKGKNPMND;
        this.OCAHLKDCOPK = BFCBEMBLHAG;
        pBVar2 = BattlePartyManager.Instance;
        this_00 = pBVar2.GetPawnByUID(GAOMHIDIAED, false);
        if ((this.JELFAOMPFFM) == (0))
        {
            bVar1 = string.IsNullOrEmpty(this.mStartBoneName);
            if (!(bVar1))
            {
                pBVar2 = BattlePartyManager.Instance;
                pBVar3 = pBVar2.GetPawnByUID(GAOMHIDIAED, false);
                pTVar4 = pBVar3.FindBone(this.mStartBoneName);
                bVar1 = pTVar4 != null;
                if (bVar1)
                {
                    VVar14 = pTVar4.position;
                    fVar10 = VVar14.z;
                    fVar8 = VVar14.y;
                    fVar7 = VVar14.x;
                    fVar13 = this.mStartOffset.x;
                    fVar11 = this.mStartOffset.y;
                    fVar12 = this.mStartOffset.z;
                    goto LAB_00fbf470;
                }
            }
            VVar14 = this_00.GetCurrentRotation();
            VVar14 = Vector3.up;
            VVar15 = VVar14;
            QVar16 = Quaternion.AngleAxis(fVar7, VVar15);
            VVar14 = QVar16 * this.mStartOffset;
            this.mStartOffset = VVar14;
            VVar14 = this_00.GetCurrentPosition();
            fVar10 = VVar14.z;
            fVar8 = VVar14.y;
            fVar7 = VVar14.x;
            fVar13 = this.mStartOffset.x;
            fVar11 = this.mStartOffset.y;
            fVar12 = this.mStartOffset.z;
        LAB_00fbf470:
            VVar14.y = fVar8;
            VVar14.x = fVar7;
            VVar14.z = fVar10;
            b.y = fVar11;
            b.x = fVar13;
            b.z = fVar12;
            VVar14 = VVar14 + b;
            fVar10 = VVar14.z;
            fVar8 = VVar14.y;
            fVar7 = VVar14.x;
            this.MMOPFNDCFEL.x = fVar7;
            this.MMOPFNDCFEL.y = fVar8;
            this.MMOPFNDCFEL.z = fVar10;
        }
        else
        {
            pBVar2 = BattlePartyManager.Instance;
            pBVar3 = pBVar2.GetPawnByUID(this.JELFAOMPFFM, false);
            if ((this.mDestinationTypeEnum) == EPROJECTILE_DEST_TYPE.DAMAGE_BONE)
            {
                pGVar5 = pBVar3.GetDamageSocketInfo();
                VVar14 = pGVar5.BaseBoneTransform.position;
                fVar10 = VVar14.z;
                fVar8 = VVar14.y;
                fVar7 = VVar14.x;
                pGVar5 = pBVar3.GetDamageSocketInfo();
                fVar13 = pGVar5.OffsetValue.x;
                fVar11 = pGVar5.OffsetValue.y;
                fVar12 = pGVar5.OffsetValue.z;
                VVar14.y = fVar8;
                VVar14.x = fVar7;
                VVar14.z = fVar10;
                b.y = fVar11;
                b.x = fVar13;
                b.z = fVar12;
                VVar14 = VVar14 + b;
                fVar10 = VVar14.z;
                fVar8 = VVar14.y;
                fVar7 = VVar14.x;
                this.MMOPFNDCFEL.x = fVar7;
                this.MMOPFNDCFEL.y = fVar8;
                this.MMOPFNDCFEL.z = fVar10;
            } 
            else if ((this.mDestinationTypeEnum) == (0))
            {
                VVar14 = pBVar3.GetStandPosition();
                fVar10 = VVar14.z;
                fVar8 = VVar14.y;
                fVar7 = VVar14.x;
                this.MMOPFNDCFEL.x = fVar7;
                this.MMOPFNDCFEL.y = fVar8;
                this.MMOPFNDCFEL.z = fVar10;
            }
        }
        pBVar2 = BattlePartyManager.Instance;
        pBVar3 = pBVar2.GetPawnByUID(this.BCBOKLOEEOD, false);
        GStack_148 = this_00.GetNormalSkill(this.KAMNGIFFIAF, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        if (((MACPLHLJBKI.x) < (0.0)) || ((fVar9) < (0.0)))
        {
            if ((GStack_148.mWaitingCoolTime_Origin) < (1))
            {
                if ((this.mDestinationTypeEnum) == EPROJECTILE_DEST_TYPE.DAMAGE_BONE)
                {
                    pGVar5 = pBVar3.GetDamageSocketInfo();
                    VVar14 = pGVar5.BaseBoneTransform.position;
                    pGVar5 = pBVar3.GetDamageSocketInfo();
                    VVar15 = pGVar5.OffsetValue;
                    VVar14 = VVar14 + VVar15;
                    fVar8 = VVar14.z;
                    fVar9 = VVar14.y;
                    fVar7 = VVar14.x;
                }
                else
                {
                    if ((this.mDestinationTypeEnum) != EPROJECTILE_DEST_TYPE.STAND_POS)
                    {
                        pTVar4 = this_00.GetTransform();
                        if ((pTVar4) != (null))
                        {
                            QVar16 = pTVar4.localRotation;
                            bVar1 = this.mIgnoreDistanceTime;
                            this.CFCDOKELAHA = QVar16;
                            this.EKGCJEHIGLL = 0.0f;
                            if ((bVar1) == (false))
                            {
                                VVar14 = this.MMOPFNDCFEL;
                                VVar15 = this.FLMOMBNOFBN;
                                fVar7 = Vector3.Distance(VVar14, VVar15);
                            }
                            else
                            {
                                fVar7 = 1.0f;
                            }
                            this.CMGIGEGJDDM = fVar7;
                            if (((this.mMovingTypeEnum) != EPROJECTILE_MOVING_TYPE.CHAIN_LIGHTNING) || ((this.JELFAOMPFFM) == (0)))
                            {
                                this.AGIGKBCNFEH = Projectile.EProjectileState.Fire;
                            }
                            return;
                        }
                    }
                    VVar14 = pBVar3.GetStandPosition();
                    fVar8 = VVar14.z;
                    fVar9 = VVar14.y;
                    fVar7 = VVar14.x;
                }
            }
            else
            {
                VVar14 = this_00.GetDestination();
                fVar8 = VVar14.z;
                fVar9 = VVar14.y;
                fVar7 = VVar14.x;
            }
        }
        else
        {
            VVar14 = BattleUtility.ConvertTileToWorldPos(MACPLHLJBKI);
            fVar8 = VVar14.z;
            fVar9 = VVar14.y;
            fVar7 = VVar14.x;
        }
        this.FLMOMBNOFBN.x = fVar7;
        this.FLMOMBNOFBN.y = fVar9;
        this.FLMOMBNOFBN.z = fVar8;
        pTVar4 = this_00.GetTransform();
        if ((pTVar4) != (null))
        {
            QVar16 = pTVar4.localRotation;
            bVar1 = this.mIgnoreDistanceTime;
            this.CFCDOKELAHA = QVar16;
            this.EKGCJEHIGLL = 0.0f;
            if ((bVar1) == (false))
            {
                VVar14 = this.MMOPFNDCFEL;
                VVar15 = this.FLMOMBNOFBN;
                fVar7 = Vector3.Distance(VVar14, VVar15);
            }
            else
            {
                fVar7 = 1.0f;
            }
            this.CMGIGEGJDDM = fVar7;
            if (((this.mMovingTypeEnum) != EPROJECTILE_MOVING_TYPE.CHAIN_LIGHTNING) || ((this.JELFAOMPFFM) == (0)))
            {
                this.AGIGKBCNFEH = Projectile.EProjectileState.Fire;
            }
            return;
        }
    }

    public void PlayChangeApEffect(bool EDKAPBPKMJD, Vector3 PLPLNBMLGPF, Action ABGKDNGIBHO)
    {
        bool bVar1;
        Vector3 a;
        UI_Battle this_00;
        float fVar3;
        float fVar4;
        float fVar5;
        Vector3 VVar6;

        this.ADIBBEIKLJC = true;
        this.PJJFIMEAJMI = EDKAPBPKMJD;
        VVar6 = this.mStartOffset;
        VVar6 = PLPLNBMLGPF + VVar6;
        fVar5 = VVar6.z;
        fVar4 = VVar6.y;
        fVar3 = VVar6.x;
        this.MMOPFNDCFEL.x = fVar3;
        this.MMOPFNDCFEL.y = fVar4;
        this.MMOPFNDCFEL.z = fVar5;
        this_00 = UI_Battle.Instance;
        VVar6 = this_00.GetApWorldPosition((this.PJJFIMEAJMI) != (false));
        bVar1 = this.mIgnoreDistanceTime;
        this.FLMOMBNOFBN.x = fVar3;
        this.FLMOMBNOFBN.y = fVar4;
        this.FLMOMBNOFBN.z = fVar5;
        this.EKGCJEHIGLL = 0.0f;
        if ((bVar1) == (false))
        {
            a = this.MMOPFNDCFEL;
            VVar6.y = fVar4;
            VVar6.x = fVar3;
            VVar6.z = fVar5;
            fVar3 = Vector3.Distance(a, VVar6);
        }
        else
        {
            fVar3 = 1.0f;
        }
        this.CMGIGEGJDDM = fVar3;
        this.KFNKCOBGPJE = ABGKDNGIBHO;
        this.AGIGKBCNFEH = Projectile.EProjectileState.Fire;
        return;
    }

    public IEnumerator Fire()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        ProjectileData pDVar2;
        GameObject BGPFPBHEKJL;
        Projectile this_00;
        int iVar3;

        while (true)
        {
            iVar3 = DKPPOLODFOJ;
            this_00 = this;
            if (iVar3 == 2 || iVar3 == 3)
            {
                DKPPOLODFOJ = -(1);
                if ((this_00.AGIGKBCNFEH) == (Projectile.EProjectileState.Fire))
                {
                    iVar1 = 3;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = iVar1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else
            {
                if ((iVar3) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    this_00.DoFire();
                    HNDLHAEMIJF = null;
                    iVar1 = 2;
                    DKPPOLODFOJ = iVar1;
                    yield return HNDLHAEMIJF; continue;
                }
                if ((iVar3) == (0))
                {
                    DKPPOLODFOJ = -(1);
                    iVar3 = 0;
                    while (true)
                    {
                        iVar1 = this_00.FLDNIHADFGP.Count;
                        if ((iVar1) <= (iVar3))
                        {
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 1;
                            yield return HNDLHAEMIJF; break;
                        }
                        if ((this_00.FLDNIHADFGP) == (null))
                        {
                            break;
                        }
                        pDVar2 = this_00.FLDNIHADFGP[iVar3];
                        BGPFPBHEKJL = pDVar2.mEffectData.gameObject;
                        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                        iVar3 = (iVar3) + (1);
                    }
                    if ((this_00.FLDNIHADFGP) != (null))
                        continue;
                }
            }
            yield break;
        }
    }

    public void DoFire()
    {
        int iVar1;
        ProjectileData pDVar2;
        Transform pTVar3;
        BattlePartyManager this_00;
        BattlePawn this_01;
        int index;
        EffectData this_02;
        Quaternion value;
        Vector3 VVar8;

        index = 0;
        do
        {
            iVar1 = this.FLDNIHADFGP.Count;
            if ((iVar1) <= (index))
            {
                this.AGIGKBCNFEH = Projectile.EProjectileState.Move;
                return;
            }
            pDVar2 = this.FLDNIHADFGP[index];
            if ((pDVar2) != (null))
            {
                pTVar3 = pDVar2.mMonoBehaviourEffect.transform;
                pTVar3.position = this.MMOPFNDCFEL;
                if ((0) < (this.LHCDPIOFCHH))
                {
                    this_00 = BattlePartyManager.Instance;
                    this_01 = this_00.GetPawnByUID(this.LHCDPIOFCHH, false);
                    pTVar3 = pDVar2.mMonoBehaviourEffect.transform;
                    VVar8 = this_01.GetCurrentRotation();
                    value = Quaternion.Euler(VVar8);
                    pTVar3.rotation = value;
                }
                this_02 = pDVar2.mEffectData;
                VVar8 = Vector3.zero;
                this_02.Play_2(null, string.Empty, VVar8, pDVar2.mMonoBehaviourEffect, pDVar2.mMonoBehaviourEffect, 1.0f, Vector3.zero, false, null);
            }
            index = (index) + (1);
        } while (true);
    }

    public IEnumerator Move()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        Projectile this_00;

        while(true)
        {
            if ((DKPPOLODFOJ) < (2))
            {
                this_00 = this;
                DKPPOLODFOJ = -(1);
                this_00.DoMove();
                if ((this_00.AGIGKBCNFEH) == (Projectile.EProjectileState.Move))
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void DoMove()
    {
        Vector3 value;
        Vector3 a;
        bool bVar1;
        int iVar2;
        UI_Battle this_00;
        ProjectileData pDVar3;
        BattlePartyManager pBVar4;
        BattlePawn pBVar5;
        int iVar6;
        int index;
        AnimationCurve[] pAVar7;
        Transform pTVar8;
        ProjectileSetting pPVar9;
        float fVar10;
        float fVar11;
        float fVar12;
        float fVar13;
        float fVar14;
        float fVar18;
        float fVar19;
        Quaternion QVar20;
        Vector3 VVar21;
        Vector3 VVar22;
        Vector3 VVar23;
        Vector3 other;
        float fStack_dc;
        Vector3 VStack_d0;
        Vector3 VStack_c0;
        Vector3 VStack_b0;

        if ((this.ADIBBEIKLJC) != (false))
        {
            this_00 = UI_Battle.Instance;
            this.FLMOMBNOFBN = this_00.GetApWorldPosition((this.PJJFIMEAJMI) != (false));
        }
        fVar18 = this.EKGCJEHIGLL;
        fVar10 = Time.deltaTime;
        fVar18 = (fVar18) + ((fVar10) * (this.mSpeed));
        this.EKGCJEHIGLL = fVar18;
        fVar10 = this.CMGIGEGJDDM;
        fVar10 = Mathf.Min(1.0f, (fVar18) / (fVar10));
        fStack_dc = 180.0f;
        index = 0;
        do
        {
            iVar2 = this.FLDNIHADFGP.Count;
            if ((iVar2) <= (index))
            {
                if ((this.CMGIGEGJDDM) <= (this.EKGCJEHIGLL))
                {
                    this.AGIGKBCNFEH = Projectile.EProjectileState.Hit;
                }
                return;
            }
            pDVar3 = this.FLDNIHADFGP[index];
            if (((pDVar3) != (null)) && pDVar3.mProjectileSetting != null)
            {
                pPVar9 = pDVar3.mProjectileSetting;
                fVar18 = pPVar9.mAcceleration.Evaluate(fVar10);
                VVar21.x = pPVar9.mCurveX.Evaluate(fVar10);
                fVar11 = pPVar9.mCurveY.Evaluate(fVar10);
                fVar12 = pPVar9.mCurveZ.Evaluate(fVar10);
                VVar21.y = fVar11;
                VVar21.z = fVar12;
                VStack_b0 = new(VVar21.x, VVar21.y, VVar21.z);
                pAVar7 = pDVar3.mArrShakeCurve;
                fVar11 = pAVar7[0].Evaluate(fVar10);
                pAVar7 = pDVar3.mArrShakeCurve;
                fVar12 = pPVar9.mShakeRange.x;
                fVar13 = pAVar7[1].Evaluate(fVar10);
                pAVar7 = pDVar3.mArrShakeCurve;
                fVar19 = pPVar9.mShakeRange.y;
                fVar14 = pAVar7[2].Evaluate(fVar10);
                VVar22.y = (fVar13) * ((fVar19) * (15.0f));
                VVar22.z = (fVar14) * ((pPVar9.mShakeRange.z) * (15.0f));
                VVar22.x = (fVar11) * ((fVar12) * (15.0f));
                VStack_c0 = new(VVar22.x, VVar22.y, VVar22.z);
                VVar21 = this.MMOPFNDCFEL;
                VVar22 = this.FLMOMBNOFBN;
                VVar21 = Vector3.Lerp(VVar21, VVar22, fVar18);
                fVar12 = VVar21.z;
                fVar11 = VVar21.y;
                fVar18 = VVar21.x;
                pTVar8 = pDVar3.mTransformCurveDummy;
                bVar1 = pTVar8 != null;
                if (bVar1)
                {
                    pTVar8 = pDVar3.mTransformCurveDummy;
                    a.z = VStack_b0.z;
                    a.x = VStack_b0.x;
                    a.y = VStack_b0.y;
                    VVar23.z = VStack_c0.z;
                    VVar23.x = VStack_c0.x;
                    VVar23.y = VStack_c0.y;
                    VVar22 = a + VVar23;
                    VVar22 = VVar22 * this.mCurveScale;
                    fVar12 = VVar22.z;
                    fVar11 = VVar22.y;
                    fVar18 = VVar22.x;
                    pTVar8.localPosition = VVar22;
                    if ((pDVar3.mIsDuplicateXaxis) != (false))
                    {
                        pTVar8 = pDVar3.mTransformCurveDummy;
                        VVar22 = pTVar8.localPosition;
                        VVar23 = pDVar3.mTransformCurveDummy.localPosition;
                        other.y = VVar23.y;
                        VVar23 = pDVar3.mTransformCurveDummy.localPosition;
                        other.z = VVar23.z;
                        other.x = -(VVar22.x);
                        VStack_d0 = new(other.x, other.y, other.z);
                        value.y = VStack_d0.y;
                        value.x = VStack_d0.x;
                        value.z = VStack_d0.z;
                        fVar18 = VStack_d0.x;
                        fVar11 = VStack_d0.y;
                        fVar12 = VStack_d0.z;
                        pTVar8.localPosition = value;
                        iVar6 = this.LHCDPIOFCHH;
                        if ((pDVar3.mIsDuplicateXaxis) == (false))
                        {
                            if ((iVar6) < (1))
                            {
                                pTVar8 = pDVar3.mMonoBehaviourEffect.transform;
                                fVar18 = 0.0f;
                                fVar11 = 0.0f;
                                fVar12 = 0.0f;
                            }
                            else
                            {
                                pBVar4 = BattlePartyManager.Instance;
                                pBVar5 = pBVar4.GetPawnByUID(this.LHCDPIOFCHH, false);
                                pTVar8 = pDVar3.mMonoBehaviourEffect.transform;
                                VVar22 = pBVar5.GetCurrentRotation();
                                fVar18 = VVar22.x;
                                fVar11 = VVar22.y;
                                fVar12 = VVar22.z;
                            }
                        }
                        else
                        {
                            if ((iVar6) < (1))
                            {
                                pTVar8 = pDVar3.mMonoBehaviourEffect.transform;
                                fVar18 = 0.0f;
                                fVar12 = 0.0f;
                                fVar11 = fStack_dc;
                            }
                            else
                            {
                                pBVar4 = BattlePartyManager.Instance;
                                pBVar5 = pBVar4.GetPawnByUID(this.LHCDPIOFCHH, false);
                                pTVar8 = pDVar3.mMonoBehaviourEffect.transform;
                                VVar22 = pBVar5.GetCurrentRotation();
                                fVar18 = VVar22.x;
                                fVar11 = VVar22.y;
                                fVar12 = VVar22.z;
                                fVar11 = (fVar11) + (180.0f);
                            }
                        }
                    }
                    else
                    {
                        iVar6 = this.LHCDPIOFCHH;
                        if ((iVar6) < (1))
                        {
                            pTVar8 = pDVar3.mMonoBehaviourEffect.transform;
                            fVar18 = 0.0f;
                            fVar11 = 0.0f;
                            fVar12 = 0.0f;
                        }
                        else
                        {
                            pBVar4 = BattlePartyManager.Instance;
                            pBVar5 = pBVar4.GetPawnByUID(this.LHCDPIOFCHH, false);
                            pTVar8 = pDVar3.mMonoBehaviourEffect.transform;
                            VVar22 = pBVar5.GetCurrentRotation();
                            fVar18 = VVar22.x;
                            fVar11 = VVar22.y;
                            fVar12 = VVar22.z;
                        }
                    }
                }
                else
                {
                    iVar6 = this.LHCDPIOFCHH;
                    if ((pDVar3.mIsDuplicateXaxis) == (false))
                    {
                        if ((iVar6) < (1))
                        {
                            pTVar8 = pDVar3.mMonoBehaviourEffect.transform;
                            fVar18 = 0.0f;
                            fVar11 = 0.0f;
                            fVar12 = 0.0f;
                        }
                        else
                        {
                            pBVar4 = BattlePartyManager.Instance;
                            pBVar5 = pBVar4.GetPawnByUID(this.LHCDPIOFCHH, false);
                            pTVar8 = pDVar3.mMonoBehaviourEffect.transform;
                            VVar22 = pBVar5.GetCurrentRotation();
                            fVar18 = VVar22.x;
                            fVar11 = VVar22.y;
                            fVar12 = VVar22.z;
                        }
                    } 
                    else
                    {
                        if ((iVar6) < (1))
                        {
                            pTVar8 = pDVar3.mMonoBehaviourEffect.transform;
                            fVar18 = 0.0f;
                            fVar12 = 0.0f;
                            fVar11 = fStack_dc;
                        }
                        else
                        {
                            pBVar4 = BattlePartyManager.Instance;
                            pBVar5 = pBVar4.GetPawnByUID(this.LHCDPIOFCHH, false);
                            pTVar8 = pDVar3.mMonoBehaviourEffect.transform;
                            VVar22 = pBVar5.GetCurrentRotation();
                            fVar18 = VVar22.x;
                            fVar11 = VVar22.y;
                            fVar12 = VVar22.z;
                            fVar11 = (fVar11) + (180.0f);
                        }
                    }
                }
                QVar20 = Quaternion.Euler(fVar18, fVar11, fVar12);
                pTVar8.localRotation = QVar20;
                pTVar8 = this.EOKFAOPJIBH;
                bVar1 = pTVar8 != null;
                if (bVar1)
                {
                    this.EOKFAOPJIBH.localRotation = this.CFCDOKELAHA;
                }
                VVar22 = pDVar3.mTransformCurveDummy.position;
                VVar21 = VVar21 + VVar22;
                pTVar8 = this.EOKFAOPJIBH;
                QVar20 = Quaternion.identity;
                pTVar8.localRotation = QVar20;
                if ((pDVar3.mIsLookAt) != (false))
                {
                    pTVar8 = pDVar3.mMonoBehaviourEffect.transform;
                    pTVar8.LookAt(VVar21);
                }
                pTVar8 = pDVar3.mMonoBehaviourEffect.transform;
                pTVar8.position = VVar21;
            }
            index = (index) + (1);
        } while (true);
    }

    public IEnumerator Hit()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        Projectile this_00;
        while (true)
        {
            this_00 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                this_00.DoHit();
            }
            if ((this_00.AGIGKBCNFEH) != (Projectile.EProjectileState.Hit))
            {
                yield break;
            }
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void DoHit()
    {
        int GIKPAEAMKNG;
        bool bVar1;
        int iVar2;
        ProjectileData pDVar3;
        int JAGFKANNONE;
        BattlePartyManager pBVar3;
        BattlePawn pBVar4;
        List<int> pLVar5;
        ProjectileData pDVar6;
        ProjectileData pDVar7;
        BattlePawn OEOJJLABFMK;
        BattlePawn LBGLNKLKCMK;
        int iVar6;
        EffectData pEVar7;
        string ENJMEJBJNEL;
        Vector3 KPJMPKCIFPB;
        BattlePawnSkillStr GStack_148;

        iVar6 = 0;
        while (true)
        {
            iVar2 = this.FLDNIHADFGP.Count;
            if ((iVar2) <= (iVar6))
            {
                break;
            }
            pDVar3 = this.FLDNIHADFGP[iVar6];
            pDVar3.mEffectData.Stop(false);
            bVar1 = string.IsNullOrEmpty(this.mHitSoundTableID);
            if (!(bVar1))
            {
                SoundHelper.Play(this.mHitSoundTableID, 0.0f);
            }
            iVar6 = (iVar6) + (1);
        }
        if ((this.KFNKCOBGPJE) != (null))
        {
            this.KFNKCOBGPJE.Invoke();
        }
        if ((this.LHCDPIOFCHH) < (1))
        {
            pBVar3 = BattlePartyManager.Instance;
            pBVar4 = pBVar3.GetPawnByUID(this.BCBOKLOEEOD, false);
            bVar1 = pBVar4 != null;
            if (bVar1)
            {
                iVar6 = 0;
                while (true)
                {
                    iVar2 = this.FLDNIHADFGP.Count;
                    if ((iVar2) <= (iVar6))
                    {
                        break;
                    }
                    pDVar6 = this.FLDNIHADFGP[iVar6];
                    pEVar7 = pDVar6.mEffectDataHit;
                    bVar1 = pEVar7 != null;
                    if (bVar1)
                    {
                        pDVar7 = this.FLDNIHADFGP[iVar6];
                        pEVar7 = pDVar7.mEffectDataHit;
                        ENJMEJBJNEL = String.Empty;
                        KPJMPKCIFPB = Vector3.zero;
                        OEOJJLABFMK = pBVar4.GetBattlePawnReference();
                        LBGLNKLKCMK = pBVar4.GetBattlePawnReference();
                        pEVar7.Play_2(null, ENJMEJBJNEL, KPJMPKCIFPB, OEOJJLABFMK, LBGLNKLKCMK, 1.0f, this.mHitPrefabOffect, false, null);
                    }
                    iVar6 = (iVar6) + (1);
                }
            }
            this.AGIGKBCNFEH = Projectile.EProjectileState.None;
            return;
        }
        pBVar3 = BattlePartyManager.Instance;
        pBVar4 = pBVar3.GetPawnByUID(this.LHCDPIOFCHH, false);
        bVar1 = string.IsNullOrEmpty(this.mHitCameraAnimEventName);
        if (bVar1)
        {
            iVar2 = this.KAMNGIFFIAF;
            bVar1 = false;
        }
        else
        {
            iVar2 = this.mHitCameraAnimEventName.Length;
            if ((iVar2) < (2))
            {
                iVar2 = this.KAMNGIFFIAF;
                bVar1 = false;
            }
            else
            {
                pBVar4.OnReceiveAnimEvent(this.mHitCameraAnimEventName);
                iVar2 = this.KAMNGIFFIAF;
                bVar1 = (pBVar4) == (null);
            }
        }
        GStack_148 = pBVar4.GetNormalSkill(iVar2, GameDefine.ESKILL_DIVIDE_TYPE.ACTIVE);
        if ((GStack_148.mWaitingCoolTime_Origin) < (1))
        {
            pBVar4.ActivateActiveSkill(this.KAMNGIFFIAF, this.PLBNBOAOLCE, (this.IBBIFKACJDO) != (false), this.BCBOKLOEEOD);
        }
        else
        {
            pLVar5 = new();
            pLVar5.Clear();
            pLVar5 = pBVar4.GetTargetListInWarningTile();
            iVar6 = 0;
            while (true)
            {
                iVar2 = pLVar5.Count;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                iVar2 = this.KAMNGIFFIAF;
                GIKPAEAMKNG = this.PLBNBOAOLCE;
                bVar1 = this.IBBIFKACJDO;
                JAGFKANNONE = pLVar5[iVar6];
                pBVar4.ActivateActiveSkill(iVar2, GIKPAEAMKNG, (bVar1) != (false), JAGFKANNONE);
                iVar6 = (iVar6) + (1);
            }
        }
        pBVar4.NotifyEnd_AttackAction_Projectile();
        pBVar3 = BattlePartyManager.Instance;
        pBVar4 = pBVar3.GetPawnByUID(this.BCBOKLOEEOD, false);
        bVar1 = pBVar4 != null;
        if (bVar1)
        {
            iVar6 = 0;
            while (true)
            {
                iVar2 = this.FLDNIHADFGP.Count;
                if ((iVar2) <= (iVar6))
                {
                    break;
                }
                pDVar6 = this.FLDNIHADFGP[iVar6];
                pEVar7 = pDVar6.mEffectDataHit;
                bVar1 = pEVar7 != null;
                if (bVar1)
                {
                    pDVar7 = this.FLDNIHADFGP[iVar6];
                    pEVar7 = pDVar7.mEffectDataHit;
                    ENJMEJBJNEL = String.Empty;
                    KPJMPKCIFPB = Vector3.zero;
                    OEOJJLABFMK = pBVar4.GetBattlePawnReference();
                    LBGLNKLKCMK = pBVar4.GetBattlePawnReference();
                    pEVar7.Play_2(null, ENJMEJBJNEL, KPJMPKCIFPB, OEOJJLABFMK, LBGLNKLKCMK, 1.0f, this.mHitPrefabOffect, false, null);
                }
                iVar6 = (iVar6) + (1);
            }
        }
        this.AGIGKBCNFEH = Projectile.EProjectileState.None;
        return;
    }

    public void GotoState(EProjectileState BJEPGOLHPMH)
    {
        this.AGIGKBCNFEH = BJEPGOLHPMH;
        return;
    }
}