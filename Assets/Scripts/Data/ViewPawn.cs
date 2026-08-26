using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class ViewPawn : Pawn
{
    private float AHBAMLIJAGJ;
    private float EFCACOCMNDN;
    private Vector3 HGKDDHIFKHD;
    private Vector3 JFKIEJHKLBF;
    private Vector3 NMEFCDEENDL;
    private Vector3 AJOPDNMHOFG;
    private Transform EBDCBDCBDPH;
    private bool KLMICOIBCJD;
    private bool AOLLELKGANP;
    private WeakReference GAIJGKHCPLG;
    private float JCALKBOOKJN;
    private bool ENKNAGMOFHO;

    private enum EEYESTATE
    {
        NONE = 0,
        CLOSE = 1,
        OPEN = 2
    }

    private struct CallbackInfoStr
    {
        public MonoBehaviour cbTarget;
        public string cbMethodName;
    }

    public ViewPawn()
    {
        this.ENKNAGMOFHO = true;
    }

    public override void Inner_Awake()
    {
        bool bVar1;
        WeakReference this_00;
        TableManager this_01;
        CharacterData this_02;
        CommonRscEnumData.Data pCVar3;
        Transform pTVar4;
        float fVar5;
        float fVar6;
        float fVar7;
        Vector3 VVar8;
        Quaternion QVar9;
        CommonRscStr GStack_60;
        Quaternion QStack_40;

        base.Inner_Awake();
        this_00 = new(this);
        this.GAIJGKHCPLG = this_00;
        fVar5 = this.EHOLBFPCOKE.GetKeepTime_CloseEye();
        this.AHBAMLIJAGJ = fVar5;
        fVar5 = this.EHOLBFPCOKE.GetKeepTime_OpenEye();
        this.EFCACOCMNDN = fVar5;
        this_01 = TableManager.Instance;
        pCVar3 = CommonRscEnumData.mStr_CharacterEyeBoneName;
        GStack_60 = this_01.GetCommonRscInfo(pCVar3.mId);
        pTVar4 = this.HFPOFOKKJBH;
        pTVar4 = UtilityClass.FindRecursiveChildTransform(pTVar4, GStack_60.mRscInfoStr);
        this.EBDCBDCBDPH = pTVar4;
        bVar1 = pTVar4 != null;
        if (bVar1)
        {
            VVar8 = this.EBDCBDCBDPH.localPosition;
            fVar7 = VVar8.z;
            fVar6 = VVar8.y;
            fVar5 = VVar8.x;
            this_02 = this.EHOLBFPCOKE;
            this.HGKDDHIFKHD.x = fVar5;
            this.HGKDDHIFKHD.y = fVar6;
            this.HGKDDHIFKHD.z = fVar7;
            this.NMEFCDEENDL.x = fVar5;
            this.NMEFCDEENDL.y = fVar6;
            this.NMEFCDEENDL.z = fVar7;
            VVar8 = this_02.GetCloseEyePosition();
            fVar7 = VVar8.z;
            fVar6 = VVar8.y;
            fVar5 = VVar8.x;
            pTVar4 = this.EBDCBDCBDPH;
            this.JFKIEJHKLBF.x = fVar5;
            this.JFKIEJHKLBF.y = fVar6;
            this.JFKIEJHKLBF.z = fVar7;
            QVar9 = pTVar4.localRotation;
            QStack_40 = QVar9;
            VVar8 = QStack_40.eulerAngles;
            this.AJOPDNMHOFG.x = VVar8.x;
            this.AJOPDNMHOFG.y = VVar8.y;
            this.AJOPDNMHOFG.z = VVar8.z;
        }
        this.AELEKEIHNMD = 0.5f;
        this.KLMICOIBCJD = false;
        this.AOLLELKGANP = false;
        this.JCALKBOOKJN = 1.0f;
        this.EHOLBFPCOKE.InitAnimationEffectData(false);
        this.SetAnimationID();
        return;
    }

    public override void Inner_Enable()
    {
        float fVar1;
        Vector3 euler;
        float fVar2;
        bool bVar3;
        Transform pTVar4;
        Quaternion value;

        base.Inner_Enable();
        this.KLMICOIBCJD = false;
        pTVar4 = this.EBDCBDCBDPH;
        bVar3 = pTVar4 != null;
        if (!(bVar3))
        {
            return;
        }
        this.EBDCBDCBDPH.localPosition = this.HGKDDHIFKHD;
        fVar2 = this.HGKDDHIFKHD.y;
        fVar1 = this.HGKDDHIFKHD.z;
        this.NMEFCDEENDL.x = this.HGKDDHIFKHD.x;
        this.NMEFCDEENDL.y = fVar2;
        this.NMEFCDEENDL.z = fVar1;
        pTVar4 = this.EBDCBDCBDPH;
        euler = this.AJOPDNMHOFG;
        value = Quaternion.Euler(euler);
        pTVar4.localRotation = value;
        return;
    }

    public override void SetAnimationID()
    {
        int iVar1;
        Dictionary<EPAWN_ANIMATION_TYPE, int> pDVar2;

        base.SetAnimationID();
        pDVar2 = this.BAEAFMCBAOD;
        iVar1 = Animator.StringToHash("Base Layer.stand");
        pDVar2.Add(EPAWN_ANIMATION_TYPE.STAND, iVar1);
        pDVar2 = this.BAEAFMCBAOD;
        iVar1 = Animator.StringToHash("Base Layer.idle");
        pDVar2.Add(EPAWN_ANIMATION_TYPE.IDLE_LOBBY, iVar1);
        return;
    }

    public override void Inner_Start()
    {
        bool bVar1;
        ViewPawn JOLNENHDAAN;
        PawnResource this_00;
        JoinBattleCharacterStr GStack_360;

        base.Inner_Start();
        GStack_360 = new();
        Inlined.FUN_01b270e0(ref GStack_360);
        JOLNENHDAAN = this.GetViewPawnReference();
        this_00 = new(JOLNENHDAAN, ref GStack_360, GameDefine.EPARTY_TYPE.USER);
        this.HPOFEHFBNFI = this_00;
        this_00.LoadAnimationEffectData(GameDefine.EPAWN_ANIMATION_TYPE.IDLE_LOBBY);
        bVar1 = this.EHOLBFPCOKE.IsIdleBlend_Lobby();
        if (bVar1)
        {
            this.JCALKBOOKJN = 0.9f;
        }
        if ((this.ENKNAGMOFHO) != (false))
        {
            this.SetEnableAllCloths(true);
        }
        return;
    }

    public override void Inner_Destroy()
    {
        base.Inner_Destroy();
        if ((this.HPOFEHFBNFI) != (null))
        {
            this.HPOFEHFBNFI.UnLoad();
            this.HPOFEHFBNFI = null;
        }
        return;
    }

    public override void Inner_Update()
    {
        bool bVar1;
        int iVar2;
        RandomClass this_00;
        IEnumerator routine;
        Transform x;

        if (((this.AOLLELKGANP) != (false)) && ((this.KLMICOIBCJD) == (false)))
        {
            x = this.EBDCBDCBDPH;
            bVar1 = x != null;
            if ((bVar1) && ((0.0) < (this.AHBAMLIJAGJ)))
            {
                this_00 = RandomClass.Instance;
                iVar2 = this_00.Random_BaseInt(0, 100, false);
                if ((iVar2) < (0x1e))
                {
                    routine = this.BlinkEye();
                    this.StartCoroutine(routine);
                    return;
                }
            }
        }
        return;
    }

    public override void OnReceiveAnimEvent(string DOHKEPLHLIO)
    {
        int iVar1;
        bool bVar2;
        char[] separator;
        string[] pSVar4;
        IEnumerator routine;
        int iStack_34;

        iStack_34 = 0;
        bVar2 = DOHKEPLHLIO.Contains(GameDefine.ANIM_EVENT_WP_DISSOLVE_VALUE);
        if (bVar2)
        {
            this.SetWeaponShader_Appear();
            separator = new char[1];
            separator[0] = ',';
            pSVar4 = DOHKEPLHLIO.Split(separator);
            iStack_34 = 0;
            bVar2 = int.TryParse(pSVar4[1], out iStack_34);
            iVar1 = iStack_34;
            if (bVar2)
            {
                bVar2 = pSVar4[2].Equals("up");
                if (bVar2)
                {
                    bVar2 = true;
                }
                else
                {
                    bVar2 = pSVar4[2].Equals("down");
                    if (!(bVar2))
                    {
                        return;
                    }
                    bVar2 = false;
                }
                routine = this.StartDissolveAni((iVar1) * (0.03333f), bVar2);
                this.StartCoroutine(routine);
            }
        }
        else
        {
            this.PlayAnimationEffectByEvent(DOHKEPLHLIO, 0);
        }
        return;
    }

    public override bool IsEndPlayAnimation(GameDefine.EPAWN_ANIMATION_TYPE DKCINHCHMBM)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        string message;
        GameObject context;
        UnityEngine.Object x;
        float fVar4;
        AnimatorStateInfo AStack_88;
        AnimatorStateInfo AStack_60;

        x = this.OLJJMNCCJCD;
        bVar1 = x == null;
        if (!(bVar1))
        {
            bVar1 = this.BAEAFMCBAOD.ContainsKey(DKCINHCHMBM);
            if (!(bVar1))
            {
                message = UtilityClass.StrFormat("No Exist Animation [{0}]", DKCINHCHMBM);
                context = this.gameObject;
                LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_PAWN, 0, context);
                return true;
            }
            AStack_88 = this.OLJJMNCCJCD.GetCurrentAnimatorStateInfo(0);
            AStack_60 = AStack_88;
            iVar2 = Inlined.FUN_0160dca8(AStack_60);
            iVar3 = this.BAEAFMCBAOD[DKCINHCHMBM];
            if ((iVar2) == (iVar3))
            {
                AStack_88 = this.OLJJMNCCJCD.GetCurrentAnimatorStateInfo(0);
                AStack_60 = AStack_88;
                fVar4 = Inlined.FUN_0160dcb0(AStack_60);
                if ((this.JCALKBOOKJN) <= (fVar4))
                {
                    return true;
                }
            }
        }
        return false;
    }

    public override bool IsCrossFade()
    {
        EPAWN_ANIMATION_TYPE bVar1;
        EPAWN_ANIMATION_TYPE bVar2;
        bool bVar3;

        bVar3 = this.EHOLBFPCOKE.IsIdleBlend_Lobby();
        if (bVar3)
        {
            bVar3 = this.EHOLBFPCOKE.IsForceDisable_AniBlend();
            if (!(bVar3))
            {
                bVar1 = this.DGIAMMEIALM;
                bVar2 = this.GMEKPJMJDBJ;
                if ((bVar1) != (bVar2))
                {
                    if ((bVar1) == EPAWN_ANIMATION_TYPE.STAND)
                    {
                        if (EPAWN_ANIMATION_TYPE.IDLE_LOBBY < (bVar2))
                        {
                            return false;
                        }
                        if (bVar2 == EPAWN_ANIMATION_TYPE.RUN || bVar2 == EPAWN_ANIMATION_TYPE.JUMP || bVar2 == EPAWN_ANIMATION_TYPE.SUCCESS || bVar2 == EPAWN_ANIMATION_TYPE.IDLE_LOBBY)
                        {
                            return true;
                        }
                        if ((bVar2) != EPAWN_ANIMATION_TYPE.STAND)
                        {
                            return false;
                        }
                    }
                    else if (bVar2 != EPAWN_ANIMATION_TYPE.STAND)
                    {
                        return false;
                    }
                    if (bVar2 >= EPAWN_ANIMATION_TYPE.IDLE)
                    {
                        return bVar2 == EPAWN_ANIMATION_TYPE.RUN || bVar2 == EPAWN_ANIMATION_TYPE.IDLE || bVar2 == EPAWN_ANIMATION_TYPE.SUCCESS || bVar2 == EPAWN_ANIMATION_TYPE.IDLE_LOBBY;
                    }
                }
            }
        }
        return false;
    }

    public override void Inner_LateUpdate()
    {
        Vector3 euler;
        bool bVar1;
        Transform pTVar2;
        Quaternion value;

        base.Inner_LateUpdate();
        pTVar2 = this.EBDCBDCBDPH;
        bVar1 = pTVar2 != null;
        if ((bVar1) && ((this.KLMICOIBCJD) != (false)))
        {
            this.EBDCBDCBDPH.localPosition = this.NMEFCDEENDL;
        }
        pTVar2 = this.EBDCBDCBDPH;
        bVar1 = pTVar2 != null;
        if ((bVar1) && ((this.GMEKPJMJDBJ) == EPAWN_ANIMATION_TYPE.STAND))
        {
            pTVar2 = this.EBDCBDCBDPH;
            euler = this.AJOPDNMHOFG;
            value = Quaternion.Euler(euler);
            pTVar2.localRotation = value;
            return;
        }
        return;
    }

    public void StartAnimation_Idle()
    {
        float fVar1;
        float fVar2;
        float fVar3;
        bool bVar4;
        IEnumerator routine;
        Transform x;

        this.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.IDLE_LOBBY, false, 0, 0.0f);
        this.AOLLELKGANP = false;
        routine = this.BlinkEye();
        this.StopCoroutine(routine);
        fVar2 = this.HGKDDHIFKHD.x;
        fVar3 = this.HGKDDHIFKHD.y;
        fVar1 = this.HGKDDHIFKHD.z;
        this.KLMICOIBCJD = false;
        this.NMEFCDEENDL.x = fVar2;
        this.NMEFCDEENDL.y = fVar3;
        this.NMEFCDEENDL.z = fVar1;
        x = this.EBDCBDCBDPH;
        bVar4 = x != null;
        if (bVar4)
        {
            this.EBDCBDCBDPH.localPosition = this.NMEFCDEENDL;
            return;
        }
        return;
    }

    public bool IsAnimationTransition()
    {
        bool bVar1;
        bVar1 = this.OLJJMNCCJCD.IsInTransition(0);
        return bVar1;
    }

    public void StartAnimation_Stand()
    {
        this.PlayAnimationByName(GameDefine.EPAWN_ANIMATION_TYPE.STAND, false, 0, 0.0f);
        this.AOLLELKGANP = true;
        return;
    }

    public void DisableCanUseCloth()
    {
        this.ENKNAGMOFHO = false;
        return;
    }

    public void SetUID(int FCPIJADDPDE)
    {
        this.CNAIDFPLCIP = FCPIJADDPDE;
        return;
    }

    public IEnumerator BlinkEye()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        float fVar2;
        float fVar3;
        IEnumerator pIVar4;
        Coroutine pCVar5;
        ViewPawn this_00;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            this_00 = this;
            if ((iVar1) == (2))
            {
                DKPPOLODFOJ = -(1);
                this_00.KLMICOIBCJD = false;
                pIVar4 = this_00.BlinkEye();
                this_00.StopCoroutine(pIVar4);
            }
            else
            {
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    if ((this_00) != (null))
                    {
                        pIVar4 = this_00.Keep_OpenEye();
                        pCVar5 = this_00.StartCoroutine(pIVar4);
                        HNDLHAEMIJF = pCVar5;
                        DKPPOLODFOJ = 2;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
                if ((iVar1) == (0))
                {
                    DKPPOLODFOJ = -(1);
                    if ((this_00) != (null))
                    {
                        this_00.KLMICOIBCJD = true;
                        fVar3 = this_00.JFKIEJHKLBF.y;
                        fVar2 = this_00.JFKIEJHKLBF.z;
                        this_00.NMEFCDEENDL.x = this_00.JFKIEJHKLBF.x;
                        this_00.NMEFCDEENDL.y = fVar3;
                        this_00.NMEFCDEENDL.z = fVar2;
                        pIVar4 = this_00.Keep_CloseEye();
                        pCVar5 = this_00.StartCoroutine(pIVar4);
                        HNDLHAEMIJF = pCVar5;
                        DKPPOLODFOJ = 1;
                        yield return HNDLHAEMIJF; continue;
                    }
                }
            }
            yield break;
        }
    }

    public IEnumerator Keep_CloseEye()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        ViewPawn pVVar1;
        float fVar2;

        float LGNBEJCGHON = 0;

        while (true)
        {
            pVVar1 = this;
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
                fVar2 = Time.time;
                LGNBEJCGHON = fVar2;
            }
            fVar2 = Time.time;
            if ((pVVar1) != (null))
            {
                if ((pVVar1.AHBAMLIJAGJ) < ((fVar2) - (LGNBEJCGHON)))
                {
                    yield break;
                }
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
        }
    }

    public IEnumerator Keep_OpenEye()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        float fVar1;
        ViewPawn pVVar2;
        float fVar3;

        float LGNBEJCGHON = 0;

        while (true)
        {
            pVVar2 = this;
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
                fVar3 = Time.time;
                LGNBEJCGHON = fVar3;
            }
            fVar3 = pVVar2.HGKDDHIFKHD.y;
            fVar1 = pVVar2.HGKDDHIFKHD.z;
            pVVar2.NMEFCDEENDL.x = pVVar2.HGKDDHIFKHD.x;
            pVVar2.NMEFCDEENDL.y = fVar3;
            pVVar2.NMEFCDEENDL.z = fVar1;
            fVar3 = Time.time;
            if ((pVVar2.EFCACOCMNDN) < ((fVar3) - (LGNBEJCGHON)))
            {
                yield break;
            }
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public IEnumerator StartDissolveAni(float fTime, bool bIsUp)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        float fVar1;
        bool bVar2;
        ViewPawn this_00;
        float fVar3;
        float fVar4;
        float fVar5;

        float BCLFKKDDFOJ = 0;

        this_00 = this;
        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                fVar4 = BCLFKKDDFOJ;
                DKPPOLODFOJ = -(1);
                if ((bIsUp) == (false))
                {
                    bVar2 = false;
                    if ((fVar4) <= (0.0))
                    {
                        yield break;
                    }
                }
                else
                {
                    if ((1.0) <= (fVar4))
                    {
                        yield break;
                    }
                    fVar4 = BCLFKKDDFOJ;
                    bVar2 = true;
                }
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                bVar2 = (bIsUp) != (false);
                fVar4 = 0.0f;
                if (!(bVar2))
                {
                    fVar4 = 1.0f;
                }
                DKPPOLODFOJ = -(1);
                BCLFKKDDFOJ = fVar4;
            }
            fVar5 = fTime;
            fVar3 = Time.deltaTime;
            fVar5 = (1.0f) / (fVar5);
            fVar1 = (fVar5) * (fVar3);
            if (!(bVar2))
            {
                fVar1 = -((fVar5) * (fVar3));
            }
            BCLFKKDDFOJ = (fVar4) + (fVar1);
            this_00.SetShaderValue_Dissolve_Wp((fVar4) + (fVar1));
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 1;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public ViewPawn GetViewPawnReference()
    {
        ViewPawn pVVar2 = null;
        WeakReference pWVar3;

        pWVar3 = this.GAIJGKHCPLG;
        if ((pWVar3) != (null))
        {
            pVVar2 = pWVar3.Target as ViewPawn;
        }
        return pVVar2;
    }
}