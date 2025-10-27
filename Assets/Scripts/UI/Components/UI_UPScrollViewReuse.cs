using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_UPScrollViewReuse : MonoBehaviour
{
    public Movement movement;
    public DragEffect dragEffect;
    public bool restrictWithinPanel;
    public bool disableDragIfFits;
    public bool smoothDragStart;
    public bool iOSDragEmulation;
    public float scrollWheelFactor;
    public float momentumAmount;
    public UIScrollBar horizontalScrollBar;
    public UIScrollBar verticalScrollBar;
    public ShowCondition showScrollBars;
    public Vector2 customMovement;
    public Vector2 relativePositionOnReset;
    public OnDragFinished onDragFinished;
    [HideInInspector]
    [SerializeField]
    private Vector3 scale;
    protected Transform LCCDGAHOAKI;
    protected UIPanel DIPAEFNKOJG;
    protected Plane ENNJDDJPFFC;
    protected Vector3 CJJIENBHICE;
    protected bool HLIBEJKOICI;
    protected Vector3 PECLHOCNPGF;
    protected float LAGJNKBEMFJ;
    protected Bounds IHAELPJIHFN;
    protected bool OCGMMNLEKLN;
    protected bool ODONIECGEFK;
    protected int PNHJHDMNCNM;
    protected Vector2 FOCNFKNGGIG;
    protected bool KILMCNLKPDL;
    private ESPRING_DIRECTION DMAPNNJMKEC;

    public bool isDragging
    {
        get
        {
            if (HLIBEJKOICI) return KILMCNLKPDL;
            return false;
        }
    }

    public enum Movement
    {
        Horizontal = 0,
        Vertical = 1,
        Unrestricted = 2,
        Custom = 3
    }

    public enum DragEffect
    {
        None = 0,
        Momentum = 1,
        MomentumAndSpring = 2
    }

    public enum ShowCondition
    {
        Always = 0,
        OnlyIfNeeded = 1,
        WhenDragging = 2
    }

    public delegate void OnDragFinished();

    public enum ESPRING_DIRECTION
    {
        None = 0,
        Left = 1,
        Right = 2
    }

    public UIPanel panel
    {
        get
        {
            UIPanel pUVar2;

            pUVar2 = DIPAEFNKOJG;
            if (pUVar2 == null)
            {
                pUVar2 = GetComponent<UIPanel>();
                DIPAEFNKOJG = pUVar2;
            }
            return pUVar2;
        }
    }

    public bool shouldMoveHorizontally
    {
        get
        {
            UIDrawCall.Clipping UVar1;
            float fVar2;
            Vector3 VVar3;
            Vector2 VVar5;
            Vector2 VVar4;
            Bounds uStack_50;

            uStack_50 = this.IHAELPJIHFN;
            VVar3 = Inlined.FUN_01526914(uStack_50);
            VVar5.y = VVar3.x;
            UVar1 = this.DIPAEFNKOJG.clipping;
            if ((UVar1) == (UIDrawCall.Clipping.SoftClip))
            {
                VVar4 = this.DIPAEFNKOJG.clipSoftness;
                VVar5.y = (VVar5.y) + ((VVar4.y) + (VVar4.y));
            }
            fVar2 = this.DIPAEFNKOJG.width;
            return (fVar2) < (VVar5.y);
        }
    }

    public bool shouldMoveVertically
    {
        get
        {
            UIDrawCall.Clipping UVar1;
            float fVar2;
            float fVar3;
            Vector3 VVar4;
            Vector2 VVar5;
            Bounds BStack_50;

            BStack_50 = this.IHAELPJIHFN;
            VVar4 = Inlined.FUN_01526914(BStack_50);
            fVar3 = VVar4.y;
            UVar1 = this.DIPAEFNKOJG.clipping;
            if ((UVar1) == (UIDrawCall.Clipping.SoftClip))
            {
                VVar5 = this.DIPAEFNKOJG.clipSoftness;
                fVar3 = (fVar3) + ((VVar5.x) + (VVar5.x));
            }
            fVar2 = this.DIPAEFNKOJG.height;
            return (fVar2) < (fVar3);
        }
    }

    public void Awake()
    {
        UIDrawCall.Clipping UVar1;
        Transform pTVar2;
        UIPanel this_00;
        float fVar3;
        float fVar4;
        Vector3 VVar5;

        pTVar2 = this.transform;
        this.LCCDGAHOAKI = pTVar2;
        this_00 = this.GetComponent<UIPanel>();
        this.DIPAEFNKOJG = this_00;
        UVar1 = this_00.clipping;
        if ((UVar1) == (UIDrawCall.Clipping.None))
        {
            this.DIPAEFNKOJG.clipping = UIDrawCall.Clipping.ConstrainButDontClip;
        }
        if ((this.movement) == Movement.Custom)
        {
            return;
        }
        fVar3 = scale.sqrMagnitude;
        if ((fVar3) <= (0.001))
        {
            return;
        }
        fVar3 = this.scale.x;
        if (((fVar3) == (1.0)) && ((this.scale.y) == (0.0)))
        {
            this.movement = Movement.Horizontal;
        }
        else if ((fVar3 == 0.0) && ((this.scale).y == 1.0))
        {
            this.movement = Movement.Vertical;
        }
        else
        {
            if ((fVar3) == (1.0))
            {
                fVar4 = this.scale.y;
                if ((fVar4) == (1.0))
                {
                    this.movement = Movement.Unrestricted;
                    VVar5 = Vector3.zero;
                    this.scale.x = VVar5.x;
                    this.scale.y = VVar5.y;
                    this.scale.z = VVar5.z;
                    return;
                }
            }
            else
            {
                fVar4 = this.scale.y;
            }
            this.customMovement.x = fVar3;
            this.movement = Movement.Custom;
            this.customMovement.y = fVar4;
        }
        VVar5 = Vector3.zero;
        this.scale.x = VVar5.x;
        this.scale.y = VVar5.y;
        this.scale.z = VVar5.z;
        return;
    }

    public void Start()
    {
        bool bVar1;
        bool uVar3;
        UIScrollBar pUVar4;
        List<EventDelegate> pLVar5;
        float fVar6;

        bVar1 = Application.isPlaying;
        if (!(bVar1))
        {
            return;
        }
        this.UpdateScrollbars(true);
        pUVar4 = this.horizontalScrollBar;
        bVar1 = pUVar4 != null;
        if (bVar1)
        {
            pLVar5 = this.horizontalScrollBar.onChange;
            EventDelegate.Add(pLVar5, OnHorizontalBar);
            pUVar4 = this.horizontalScrollBar;
            if ((this.showScrollBars) == (0))
            {
                fVar6 = 1.0f;
            }
            else
            {
                uVar3 = this.shouldMoveHorizontally;
                fVar6 = 0.0f;
                if (uVar3)
                {
                    fVar6 = 1.0f;
                }
            }
            pUVar4.alpha = fVar6;
        }
        pUVar4 = this.verticalScrollBar;
        bVar1 = pUVar4 != null;
        if (!(bVar1))
        {
            return;
        }
        pLVar5 = this.verticalScrollBar.onChange;
        EventDelegate.Add(pLVar5, OnVerticalBar);
        pUVar4 = this.verticalScrollBar;
        if ((this.showScrollBars) != (0))
        {
            uVar3 = this.shouldMoveVertically;
            fVar6 = 0.0f;
            if (!uVar3)
            {
                if ((pUVar4) != (null))
                {
                    pUVar4.alpha = fVar6;
                    return;
                }
            }
        }
        fVar6 = 1.0f;
        if ((pUVar4) != (null))
        {
            pUVar4.alpha = fVar6;
            return;
        }
    }

    public void LateUpdate()
    {
        throw new NotImplementedException();
    }

    public UI_UPScrollViewReuse()
    {
        Vector3 VVar1;
        Vector2 VVar2;
        Vector3 VStack_38;
        Vector2 VStack_28;

        this.movement = Movement.Vertical;
        this.dragEffect = DragEffect.MomentumAndSpring;
        this.restrictWithinPanel = true;
        this.smoothDragStart = true;
        this.iOSDragEmulation = true;
        this.scrollWheelFactor = 0.25f;
        this.momentumAmount = 35.0f;
        this.showScrollBars = ShowCondition.OnlyIfNeeded;
        VStack_28 = new(1.0f, 0.0f);
        this.customMovement.x = VStack_28.x;
        this.customMovement.y = VStack_28.y;
        VVar2 = Vector2.zero;
        this.relativePositionOnReset = VVar2;
        VStack_38 = new();
        this.scale.x = VStack_38.x;
        this.scale.y = VStack_38.y;
        this.scale.z = VStack_38.z;
        VVar1 = Vector3.zero;
        this.PECLHOCNPGF.x = VVar1.x;
        this.PECLHOCNPGF.y = VVar1.y;
        this.PECLHOCNPGF.z = VVar1.z;
        this.PNHJHDMNCNM = -(10);
        VVar2 = Vector2.zero;
        this.FOCNFKNGGIG = VVar2;
    }

    public void OnVerticalBar()
    {
        throw new NotImplementedException();
    }

    public void OnHorizontalBar()
    {
        throw new NotImplementedException();
    }

    public virtual void SetDragAmount(float LGMPNDOONNL, float OAFDACCHLCL, bool FFKGDECGMEO, bool MKJKDBIOMDG = false)
    {
        throw new NotImplementedException();
    }

    public virtual void UpdateScrollbars(bool PDLDAMCLDOM)
    {
        throw new NotImplementedException();
    }

    public void StopScroll()
    {
        this.OCGMMNLEKLN = false;
        this.DisableSpring();
        return;
    }

    public void DisableSpring()
    {
        bool bVar1;
        SpringPanel x;

        x = this.GetComponent<SpringPanel>();
        bVar1 = x != null;
        if (bVar1)
        {
            x.enabled = false;
        }
        this.DMAPNNJMKEC = 0;
        return;
    }

}