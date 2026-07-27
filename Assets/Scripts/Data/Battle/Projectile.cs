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

}