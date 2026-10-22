using System;
using System.ComponentModel;
using UnityEngine;

public class UI_Lobby_BackGroundCameraScroll : MonoBehaviour
{
    public const float MAGIC_NUMBER = -999f;
    private static Vector3 HGPMCBFANHG;
    public DragEffect mDragEffect;
    public float mScrollRate;
    public float mMomentumRate;
    public float maxPosY;
    public float mContentScrollRate;
    private UI_Lobby JJHHHBGJMKH;
    private TweenPosition IFLJDLBEDIM;
    private Vector3 EKJHABHFJLN;
    private Transform JPFDKGINIJN;
    private UI_Lobby_BackGroundCamera FFPPNIJMMIB;
    private XMomentumVector3 MKDIDEDABEH;
    private float FGKLLPAKHIJ;

    public enum DragEffect
    {
        None = 0,
        Offset = 1,
        Momentum = 2,
        MomentumAndOffset = 3
    }

    public float CurrentViewPositionRate
    {
        get
        {
            var this_00 = transform;
            var VVar1 = this_00.localPosition;
            return VVar1.y / this.maxPosY;
        }
    }

    public void Update()
    {
        bool bVar1;

        this.UpdateScroll();
        bVar1 = this.IFLJDLBEDIM.enabled;
        if (bVar1)
        {
            this.UpdateGroupContents();
            return;
        }
        return;
    }

    public void UpdateScroll()
    {
        bool bVar3;
        int iVar4;
        Vector3 VVar5;

        bVar3 = UtilityClass.GetMouseButtonDown();
        if (bVar3)
        {
            bVar3 = this.IsAbleScroll();
            if (bVar3)
            {
                VVar5 = UtilityClass.GetMousePosition();
                this.EKJHABHFJLN.x = 0.0f;
                this.EKJHABHFJLN.y = VVar5.y;
                this.EKJHABHFJLN.z = -(999.0f);
            }
            if (this.mDragEffect == DragEffect.Momentum || this.mDragEffect == DragEffect.MomentumAndOffset)
            {
                this.MKDIDEDABEH.Reset();
            }
        }
        iVar4 = Input.touchCount;
        if ((iVar4) < (1) && !Input.GetMouseButton(0))
        {
            this.EKJHABHFJLN.z = 0.0f;
            bVar3 = this.IsAbleScroll();
            if ((bVar3) && (this.mDragEffect == DragEffect.Momentum || this.mDragEffect == DragEffect.MomentumAndOffset))
            {
                this.TickMomentum_Off();
                return;
            }
        }
        else
        {
            bVar3 = this.IsAbleScroll();
            if (bVar3)
            {
                VVar5 = UtilityClass.GetMousePosition();
                if ((this.mDragEffect) == DragEffect.Offset)
                {
                    var auVar1 = new Vector3(0, VVar5.y, -999);
                    this.OnLeftMouse(auVar1);
                    return;
                }
                var auVar2 = new Vector3(0, VVar5.y, -999);
                this.TickMomentum_On(auVar2);
                return;
            }
        }
        return;
    }

    public void UpdateGroupContents()
    {
        Transform pTVar1;
        float fVar5;
        Vector3 VVar6;
        Vector3 VVar7;

        VVar6 = this.JPFDKGINIJN.localPosition;
        pTVar1 = this.transform;
        VVar7 = pTVar1.localPosition;
        fVar5 = this.mContentScrollRate;
        pTVar1 = this.JPFDKGINIJN.transform;
        VVar7.z = (VVar7.y) * (fVar5);
        VVar7.x = VVar6.x;
        VVar7.y = (VVar6.y);
        pTVar1.localPosition = VVar7;
        return;
    }


    public void Init(UI_Lobby DKELMICGHPC)
    {
        bool bVar2;
        int iVar3;
        UI_Lobby_BackGroundCamera pUVar4;
        GameObject pGVar5;
        Transform pTVar6;
        UIManager this_00;
        TweenPosition pTVar7;
        Camera pCVar8;
        float fVar9;
        float fVar10;

        this.JJHHHBGJMKH = DKELMICGHPC;
        pUVar4 = this.GetComponent<UI_Lobby_BackGroundCamera>();
        this.FFPPNIJMMIB = pUVar4;
        if ((pUVar4.mCameraDragEffect) != (0))
        {
            this.mDragEffect = this.FFPPNIJMMIB.mCameraDragEffect;
        }
        if ((this.FFPPNIJMMIB.mCameraScrollRate) != (0.0))
        {
            this.mScrollRate = this.FFPPNIJMMIB.mCameraScrollRate;
        }
        if ((this.FFPPNIJMMIB.mCameraMomentumRate) != (0.0))
        {
            this.mMomentumRate = this.FFPPNIJMMIB.mCameraMomentumRate;
        }
        pTVar7 = this.IFLJDLBEDIM;
        bVar2 = pTVar7 == null;
        if (bVar2)
        {
            pGVar5 = this.gameObject;
            pTVar7 = pGVar5.GetComponent<TweenPosition>();
            this.IFLJDLBEDIM = pTVar7;
        }
        iVar3 = Screen.height;
        this.FGKLLPAKHIJ = (1280.0f) / (iVar3);
        pGVar5 = this.JJHHHBGJMKH.Get3DResObj();
        pTVar6 = pGVar5.transform;
        pTVar6 = pTVar6.Find("lobby_3d_contents/group_3d_contents");
        this.JPFDKGINIJN = pTVar6;
        this_00 = UIManager.Instance;
        this_00.SetFovForMoreRatio(this.FFPPNIJMMIB.camera_3d);
        pCVar8 = this.FFPPNIJMMIB.copy_camera;
        fVar9 = pCVar8.fieldOfView;
        pCVar8 = this.FFPPNIJMMIB.camera_3d;
        fVar10 = pCVar8.fieldOfView;
        this.maxPosY = ((fVar9) / (fVar10)) * ((this.maxPosY) * ((fVar9) / (fVar10)));
        return;
    }

    public UI_Lobby_BackGroundCameraScroll()
    {
        XMomentumVector3 this_00;

        this.mDragEffect = DragEffect.MomentumAndOffset;
        this.maxPosY = 5.0f;
        this.mContentScrollRate = -(0.09f);
        this.mScrollRate = -(0.01f);
        this.mMomentumRate = -(2.0f);
        this_00 = new();
        this.MKDIDEDABEH = this_00;
        this.FGKLLPAKHIJ = 1.0f;
    }

    static UI_Lobby_BackGroundCameraScroll()
    {
        Vector3 VVar2;
        VVar2 = Vector3.zero;
        HGPMCBFANHG = VVar2;
    }

    public void UpdateScrollPosition(float IPPGFNMFNIL)
    {
        Transform pTVar1;
        float fVar3;
        float fVar4;
        float max;
        Vector3 VVar5;

        pTVar1 = this.transform;
        VVar5 = pTVar1.localPosition;
        fVar3 = this.mScrollRate;
        fVar4 = this.FGKLLPAKHIJ;
        max = this.maxPosY;
        fVar3 = Mathf.Clamp((VVar5.y) + ((fVar3) * ((IPPGFNMFNIL) * (fVar4))), 0.0f, max);
        pTVar1 = this.transform;
        VVar5.y = fVar3;
        pTVar1.localPosition = VVar5;
        HGPMCBFANHG.x = VVar5.x;
        HGPMCBFANHG.y = fVar3;
        HGPMCBFANHG.z = VVar5.z;
        this.UpdateGroupContents();
        return;
    }

    public static void ResetCachedScrollPos()
    {
        Vector3 VVar2;
        VVar2 = Vector3.zero;
        HGPMCBFANHG.x = VVar2.x;
        HGPMCBFANHG.y = VVar2.y;
        HGPMCBFANHG.z = VVar2.z;
        return;
    }

    public void SetPositionTopAndBottom(float LNENGBAHBKI)
    {
        Transform pTVar1;
        float fVar3;
        Vector3 VVar4;

        fVar3 = Mathf.Clamp(LNENGBAHBKI, 0.0f, 1.0f);
        pTVar1 = this.transform;
        VVar4 = pTVar1.localPosition;
        fVar3 = Mathf.Clamp((VVar4.y) + ((fVar3) * (this.maxPosY)), 0.0f, this.maxPosY);
        pTVar1 = this.transform;
        VVar4.y = fVar3;
        pTVar1.localPosition = VVar4;
        HGPMCBFANHG.x = VVar4.x;
        HGPMCBFANHG.y = fVar3;
        HGPMCBFANHG.z = VVar4.z;
        this.UpdateGroupContents();
        return;
    }

    public void OnPlayCameraAnimation(UI_Lobby.ECAMERA_STATE DJGCFHHJPLL)
    {
        float fVar1;
        Transform pTVar2;
        TweenPosition pTVar4;
        float fVar8;
        Vector3 VVar9;
        Vector3 VVar10;

        switch (DJGCFHHJPLL)
        {
            case UI_Lobby.ECAMERA_STATE.MAIN:
                pTVar2 = this.transform;
                if ((pTVar2) != (null))
                {
                    pTVar2.localPosition = Vector3.zero;
                    return;
                }
                break;
            case UI_Lobby.ECAMERA_STATE.MAIN_TO_CONTENTS:
                pTVar4 = this.IFLJDLBEDIM;
                VVar10 = Vector3.zero;
                pTVar4.from.x = VVar10.x;
                pTVar4.from.y = VVar10.y;
                pTVar4.from.z = VVar10.z;
                pTVar4 = this.IFLJDLBEDIM;
                fVar8 = HGPMCBFANHG.y;
                fVar1 = HGPMCBFANHG.z;
                pTVar4.to.x = HGPMCBFANHG.x;
                pTVar4.to.y = fVar8;
                pTVar4.to.z = fVar1;
                this.IFLJDLBEDIM.ResetToBeginning();
                this.IFLJDLBEDIM.PlayForward();
                break;
            case UI_Lobby.ECAMERA_STATE.CONTENTS:
                pTVar2 = this.transform;
                pTVar2.localPosition = HGPMCBFANHG;
                break;
            case UI_Lobby.ECAMERA_STATE.CONTENTS_TO_MAIN:
                pTVar4 = this.IFLJDLBEDIM;
                fVar8 = HGPMCBFANHG.y;
                fVar1 = HGPMCBFANHG.z;
                pTVar4.from.x = HGPMCBFANHG.x;
                pTVar4.from.y = fVar8;
                pTVar4.from.z = fVar1;
                pTVar4 = this.IFLJDLBEDIM;
                VVar10 = Vector3.zero;
                if ((pTVar4) != (null))
                {
                    pTVar4.to.x = VVar10.x;
                    pTVar4.to.y = VVar10.y;
                    pTVar4.to.z = VVar10.z;
                    this.IFLJDLBEDIM.ResetToBeginning();
                    pTVar4 = this.IFLJDLBEDIM;
                    if ((pTVar4) != (null))
                    {
                        pTVar4.Play(true);
                        return;
                    }
                }
                return;
            default:
                return;
        }
        VVar10 = this.JPFDKGINIJN.localPosition;
        pTVar2 = this.transform;
        VVar9 = pTVar2.localPosition;
        fVar8 = this.mContentScrollRate;
        pTVar2 = this.JPFDKGINIJN.transform;
        if ((pTVar2) != (null))
        {
            VVar9.z = (VVar9.y) * (fVar8);
            VVar9.x = VVar10.x;
            VVar9.y = VVar10.y;
            pTVar2.localPosition = VVar9;
            return;
        }
    }

    public bool IsAbleScroll()
    {
        bool bVar1;
        int iVar2;
        UserInfo this_00;
        UPTutorialManager this_01;

        this_00 = UserInfo.Instance;
        bVar1 = this_00.IsDoingVisit();
        if (!(bVar1))
        {
            this_01 = UPTutorialManager.Instance;
            bVar1 = this_01.IsRunning;
            if (!(bVar1))
            {
                bVar1 = UIUtilityClass.CheckSubUI_For_InputTouch();
                if (!(bVar1))
                {
                    if ((this.JJHHHBGJMKH) != (null))
                    {
                        iVar2 = this.JJHHHBGJMKH.PageIndex;
                        return (iVar2) == (2);
                    }
                }
            }
        }
        return false;
    }

    public void OnLeftMouse(Vector3 AOBHAHKJLNJ)
    {
        Transform pTVar3;
        float fVar5;
        float fVar6;
        float max;
        Vector3 VVar7;
        Vector3 VVar8;

        if ((this.EKJHABHFJLN.z) != (-(999.0)))
        {
            return;
        }
        VVar7.y = this.EKJHABHFJLN.y;
        VVar7.x = this.EKJHABHFJLN.x;
        VVar7.z = -(999.0f);
        VVar7 = AOBHAHKJLNJ - VVar7;
        this.EKJHABHFJLN.x = AOBHAHKJLNJ.x;
        this.EKJHABHFJLN.y = AOBHAHKJLNJ.y;
        this.EKJHABHFJLN.z = AOBHAHKJLNJ.z;
        pTVar3 = this.transform;
        VVar8 = pTVar3.localPosition;
        fVar5 = this.mScrollRate;
        fVar6 = this.FGKLLPAKHIJ;
        max = this.maxPosY;
        fVar5 = Mathf.Clamp((VVar8.y) + ((VVar7.y) * ((fVar5) * (fVar6))), 0.0f, max);
        pTVar3 = this.transform;
        VVar8.y = fVar5;
        pTVar3.localPosition = VVar8;
        HGPMCBFANHG.x = VVar8.x;
        HGPMCBFANHG.y = fVar5;
        HGPMCBFANHG.z = VVar8.z;
        this.UpdateGroupContents();
        return;
    }

    public void TickMomentum_Off()
    {
        bool bVar1;
        float AKCJKKAIMDF;

        AKCJKKAIMDF = Time.smoothDeltaTime;
        bVar1 = this.MKDIDEDABEH.Tick_Off(AKCJKKAIMDF);
        if (bVar1)
        {
            this.UpdatePosByMomentum(AKCJKKAIMDF);
            return;
        }
        return;
    }

    public void TickMomentum_On(Vector3 AOBHAHKJLNJ)
    {
        XMomentumVector3 this_00;
        float AKCJKKAIMDF;
        Vector3 VVar2;
        if ((this.EKJHABHFJLN.z) == (-(999.0f)))
        {
            AKCJKKAIMDF = Time.smoothDeltaTime;
            if ((this.mDragEffect) == DragEffect.MomentumAndOffset)
            {
                VVar2 = this.EKJHABHFJLN;
                VVar2 = AOBHAHKJLNJ - VVar2;
                VVar2 = VVar2 * this.FGKLLPAKHIJ;
                this.MKDIDEDABEH.Tick_On(AKCJKKAIMDF, VVar2);
                this.OnLeftMouse(AOBHAHKJLNJ);
                return;
            }
            if ((this.mDragEffect) == DragEffect.Momentum)
            {
                VVar2 = this.EKJHABHFJLN;
                VVar2 = AOBHAHKJLNJ - VVar2;
                VVar2 = VVar2 * this.FGKLLPAKHIJ;
                this_00 = this.MKDIDEDABEH;
                this.EKJHABHFJLN.x = AOBHAHKJLNJ.x;
                this.EKJHABHFJLN.y = AOBHAHKJLNJ.y;
                this.EKJHABHFJLN.z = AOBHAHKJLNJ.z;
                this_00.Tick_On(AKCJKKAIMDF, VVar2);
                this.UpdatePosByMomentum(AKCJKKAIMDF);
                return;
            }
        }
        return;
    }

    public bool IsAbleFlick()
    {
        bool bVar1;
        Transform this_00;
        Vector3 VVar2;

        bVar1 = this.IsAbleScroll();
        if (bVar1)
        {
            this_00 = this.transform;
            VVar2 = this_00.localPosition;
            bVar1 = (VVar2.y) <= (0.1f);
        }
        else
        {
            bVar1 = true;
        }
        return bVar1;
    }

    public void UpdatePosByMomentum(float CKFEIBPGKEP)
    {
        Transform pTVar1;
        float fVar3;
        float max;
        Vector3 VVar4;
        Vector3 VVar5;

        VVar4 = this.MKDIDEDABEH.velocity;
        VVar4 = VVar4 * CKFEIBPGKEP;
        pTVar1 = this.transform;
        VVar5 = pTVar1.localPosition;
        fVar3 = this.mMomentumRate;
        max = this.maxPosY;
        fVar3 = Mathf.Clamp((VVar5.y) + ((VVar4.y) * (fVar3)), 0.0f, max);
        pTVar1 = this.transform;
        VVar5.y = fVar3;
        pTVar1.localPosition = VVar5;
        HGPMCBFANHG.x = VVar5.x;
        HGPMCBFANHG.y = fVar3;
        HGPMCBFANHG.z = VVar5.z;
        this.UpdateGroupContents();
        return;
    }

    public bool GetMouseButton()
    {
        int iVar1;
        iVar1 = Input.touchCount;
        return (0) < (iVar1);
    }

    public void OnLeftMouseDown(Vector3 AOBHAHKJLNJ)
    {
        this.EKJHABHFJLN.x = AOBHAHKJLNJ.x;
        this.EKJHABHFJLN.y = AOBHAHKJLNJ.y;
        this.EKJHABHFJLN.z = AOBHAHKJLNJ.z;
        return;
    }
}