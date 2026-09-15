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

    public bool canMoveHorizontally
    {
        get
        {
            Movement iVar1;
            bool bVar2;

            iVar1 = this.movement;
            bVar2 = true;
            if (((iVar1) != Movement.Horizontal) && ((iVar1) != Movement.Unrestricted))
            {
                if ((iVar1) == Movement.Custom)
                {
                    return (this.customMovement.x) != (0.0f);
                }
                bVar2 = false;
            }
            return bVar2;
        }
    }

    public bool canMoveVertically
    {
        get
        {
            if (this.movement == Movement.Vertical || this.movement == Movement.Unrestricted)
            {
                return true;
            }
            if ((this.movement) == Movement.Custom)
            {
                return (this.customMovement.y) != (0.0f);
            }
            return false;
        }
    }

    public bool shouldMoveHorizontally
    {
        get
        {
            UIDrawCall.Clipping UVar1;
            float fVar2;
            Vector3 VVar3;
            Vector2 VVar4;
            Vector2 VVar5;
            Bounds uStack_50;

            uStack_50 = this.IHAELPJIHFN;
            VVar3 = Inlined.FUN_01526914(uStack_50);
            VVar5.y = VVar3.x;
            UVar1 = this.DIPAEFNKOJG.clipping;
            if ((UVar1) == (UIDrawCall.Clipping.SoftClip))
            {
                VVar4 = this.DIPAEFNKOJG.clipSoftness;
                VVar5.y = (VVar5.y) + ((VVar4.x) + (VVar4.x));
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
                fVar3 = (fVar3) + ((VVar5.y) + (VVar5.y));
            }
            fVar2 = this.DIPAEFNKOJG.height;
            return (fVar2) < (fVar3);
        }
    }

    public bool shouldMove
    {
        get
        {
            bool bVar1;
            int iVar2;
            Movement iVar3;
            UIPanel pUVar4;
            float fVar5;
            float fVar6;
            Vector3 VVar7;
            Vector4 VVar8;
            Bounds BStack_60;

            if ((this.disableDragIfFits) == (false))
            {
                bVar1 = true;
            }
            else
            {
                pUVar4 = this.DIPAEFNKOJG;
                bVar1 = pUVar4 == null;
                if (bVar1)
                {
                    pUVar4 = this.GetComponent<UIPanel>();
                    this.DIPAEFNKOJG = pUVar4;
                }
                else
                {
                    pUVar4 = this.DIPAEFNKOJG;
                }
                VVar8 = pUVar4.finalClipRegion;
                BStack_60 = this.IHAELPJIHFN;
                if ((VVar8.z) == (0.0))
                {
                    iVar2 = Screen.width;
                    fVar6 = iVar2;
                }
                else
                {
                    fVar6 = (VVar8.z) * (0.5f);
                }
                if ((VVar8.w) == (0.0))
                {
                    iVar2 = Screen.height;
                    fVar5 = iVar2;
                }
                else
                {
                    fVar5 = (VVar8.w) * (0.5f);
                }
                iVar3 = this.movement;
                if (((iVar3) == Movement.Horizontal) || ((iVar3) == Movement.Unrestricted))
                {
                    VVar7 = Inlined.FUN_01526a48(BStack_60);
                    if (((VVar7.x) < ((VVar8.x) - (fVar6))))
	                {
                        return true;
                    }
                    VVar7 = Inlined.FUN_01526b40(BStack_60);
                    if (VVar8.x + fVar6 < VVar7.x)
                    {
                        return true;
                    }
                    iVar3 = this.movement;
                    if (iVar3 == Movement.Vertical || iVar3 == Movement.Unrestricted)
                    {
                        VVar7 = Inlined.FUN_01526a48(BStack_60);
                        if (((VVar7.y) < ((VVar8.y) - (fVar5))))
                        {
                            return true;
                        }
                        VVar7 = Inlined.FUN_01526b40(BStack_60);
                        if (VVar8.y + fVar5 < VVar7.y)
                        {
                            return true;
                        }
                        return false;
                    }
                    if ((iVar3) == Movement.Custom)
                    {
                        if ((this.customMovement.y) != (0.0f))
                        {
                            VVar7 = Inlined.FUN_01526a48(BStack_60);
                            if (((VVar7.y) < ((VVar8.y) - (fVar5))))
                            {
                                return true;
                            }
                            VVar7 = Inlined.FUN_01526b40(BStack_60);
                            if (VVar8.y + fVar5 < VVar7.y)
                            {
                                return true;
                            }
                        }
                        return false;
                    }
                }
                else
                {
                    if ((iVar3) != Movement.Custom)
                    {
                        if (iVar3 == Movement.Vertical || iVar3 == Movement.Unrestricted)
                        {
                            VVar7 = Inlined.FUN_01526a48(BStack_60);
                            if (((VVar7.y) < ((VVar8.y) - (fVar5))))
                            {
                                return true;
                            }
                            VVar7 = Inlined.FUN_01526b40(BStack_60);
                            if (VVar8.y + fVar5 < VVar7.y)
                            {
                                return true;
                            }
                            return false;
                        }
                        if ((iVar3) == Movement.Custom)
                        {
                            if ((this.customMovement.y) != (0.0f))
                            {
                                VVar7 = Inlined.FUN_01526a48(BStack_60);
                                if (((VVar7.y) < ((VVar8.y) - (fVar5))))
                                {
                                    return true;
                                }
                                VVar7 = Inlined.FUN_01526b40(BStack_60);
                                if (VVar8.y + fVar5 < VVar7.y)
                                {
                                    return true;
                                }
                            }
                            return false;
                        }
                        return false;
                    }
                    if ((this.customMovement.x) != (0.0f))
                    {
                        VVar7 = Inlined.FUN_01526a48(BStack_60);
                        if (((VVar7.x) < ((VVar8.x) - (fVar6))))
                        {
                            return true;
                        }
                        VVar7 = Inlined.FUN_01526b40(BStack_60);
                        if (VVar8.x + fVar6 < VVar7.x)
                        {
                            return true;
                        }
                        iVar3 = this.movement;
                        if (iVar3 == Movement.Vertical || iVar3 == Movement.Unrestricted)
                        {
                            VVar7 = Inlined.FUN_01526a48(BStack_60);
                            if (((VVar7.y) < ((VVar8.y) - (fVar5))))
                            {
                                return true;
                            }
                            VVar7 = Inlined.FUN_01526b40(BStack_60);
                            if (VVar8.y + fVar5 < VVar7.y)
                            {
                                return true;
                            }
                            return false;
                        }
                        if ((iVar3) == Movement.Custom)
                        {
                            if ((this.customMovement.y) != (0.0f))
                            {
                                VVar7 = Inlined.FUN_01526a48(BStack_60);
                                if (((VVar7.y) < ((VVar8.y) - (fVar5))))
                                {
                                    return true;
                                }
                                VVar7 = Inlined.FUN_01526b40(BStack_60);
                                if (VVar8.y + fVar5 < VVar7.y)
                                {
                                    return true;
                                }
                            }
                            return false;
                        }
                        return false;
                    }
                    if ((this.customMovement.y) != (0.0f))
                    {
                        VVar7 = Inlined.FUN_01526a48(BStack_60);
                        if (((VVar7.y) < ((VVar8.y) - (fVar5))))
	                    {
                            return true;
                        }
                        VVar7 = Inlined.FUN_01526b40(BStack_60);
                        if (VVar8.y + fVar5 < VVar7.y)
                        {
                            return true;
                        }
                    }
                }
                bVar1 = false;
            }
            return bVar1;
        }
    }

    public Vector3 currentMomentum
    {
        get
        {
            return PECLHOCNPGF;
        }

        set
        {
            this.PECLHOCNPGF = value;
            this.OCGMMNLEKLN = true;
        }
    }

    public ESPRING_DIRECTION SpringDirection
    {
        get
        {
            return this.DMAPNNJMKEC;
        }
    }

    public UIPanel panel
    {
        get
        {
            bool bVar1;
            UIPanel pUVar2;

            pUVar2 = this.DIPAEFNKOJG;
            bVar1 = pUVar2 == null;
            if (bVar1)
            {
                pUVar2 = this.GetComponent<UIPanel>();
                this.DIPAEFNKOJG = pUVar2;
            }
            else
            {
                pUVar2 = this.DIPAEFNKOJG;
            }
            return pUVar2;
        }
    }

    public bool isDragging
    {
        get
        {
            if ((this.HLIBEJKOICI) != (false))
            {
                return (this.KILMCNLKPDL) != (false);
            }
            return false;
        }
    }

    public Bounds bounds
    {
        get
        {
            return this.IHAELPJIHFN;
        }

        set
        {
            this.IHAELPJIHFN = value;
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
        fVar3 = this.scale.sqrMagnitude;
        if ((fVar3) <= (0.001f))
        {
            return;
        }
        fVar3 = this.scale.x;
        if (((fVar3) == (1.0f)) && ((this.scale.y) == (0.0f)))
        {
            this.movement = Movement.Horizontal;
        }
        else if ((fVar3 == 0.0f) && ((this.scale).y == 1.0f))
        {
            this.movement = Movement.Vertical;
        }
        else
        {
            if ((fVar3) == (1.0f))
            {
                fVar4 = this.scale.y;
                if ((fVar4) == (1.0f))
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

    public void OnPanelChange()
    {
        this.UpdateScrollbars(true);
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
            EventDelegate.Add(pLVar5, this.OnHorizontalBar);
            pUVar4 = this.horizontalScrollBar;
            if ((this.showScrollBars) == ShowCondition.Always)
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
        EventDelegate.Add(pLVar5, this.OnVerticalBar);
        pUVar4 = this.verticalScrollBar;
        if ((this.showScrollBars) != (0))
        {
            uVar3 = this.shouldMoveVertically;
            fVar6 = 0.0f;
            if (!uVar3)
            {
                pUVar4.alpha = fVar6;
                return;
            }
        }
        fVar6 = 1.0f;
        pUVar4.alpha = fVar6;
        return;
    }

    public bool RestrictWithinBounds(bool JLMMMHHICGJ)
    {
        bool bVar1;

        bVar1 = this.RestrictWithinBounds_1(JLMMMHHICGJ, true, true);
        return bVar1;
    }

    public bool RestrictWithinBounds_1(bool JLMMMHHICGJ, bool JFCBHJBGCPO, bool LHNLFKGFIGG)
    {
        GameObject KPABBBGBLAP;
        UIPanel pUVar1;
        float fVar2;
        double dVar5;
        float fVar6;
        float fVar11;
        Vector3 VVar12;
        Vector3 VVar13;
        Vector2 VVar14;
        Vector3 local_a0;
        Bounds local_90;
        int local_78;

        local_90 = this.IHAELPJIHFN;
        pUVar1 = this.DIPAEFNKOJG;
        VVar12 = Inlined.FUN_01526a48(local_90);
        var VVar14_00 = VVar12;
        VVar12 = Inlined.FUN_01526b40(local_90);
        VVar14 = VVar12;
        local_a0 = pUVar1.CalculateConstrainOffset(VVar14_00, VVar14);
        if (!(JFCBHJBGCPO))
        {
            local_a0.x = 0.0f;
        }
        if (!(LHNLFKGFIGG))
        {
            local_a0.y = 0.0f;
        }
        fVar2 = local_a0.magnitude;
        if ((fVar2) <= (1.0f))
        {
            return false;
        }
        if ((JLMMMHHICGJ) || ((this.dragEffect) != DragEffect.MomentumAndSpring))
        {
            this.MoveRelative(local_a0);
            VVar12 = Vector3.zero;
            this.PECLHOCNPGF.x = VVar12.x;
            this.PECLHOCNPGF.y = VVar12.y;
            this.PECLHOCNPGF.z = VVar12.z;
            this.LAGJNKBEMFJ = 0.0f;
            return true;
        }
        VVar13 = this.LCCDGAHOAKI.localPosition;
        VVar12.y = local_a0.y;
        VVar12.x = local_a0.x;
        VVar12.z = local_a0.z;
        VVar12 = VVar13 + VVar12;
        VVar13.z = VVar12.z;
        fVar6 = VVar12.y;
        fVar2 = VVar12.x;
        /*
        dVar5 = Inlined.FUN_00c00df0(fVar2, out local_78);
        if ((0.0) <= (fVar2))
        {
            if ((dVar5) == (0.5))
            {
                fVar2 = (local_78) + (1.0f);
                fVar11 = local_78;
                if (((local_78)& 1) != (0))
                {
                    fVar11 = fVar2;
                }
            }
            else
            {
                fVar11 = (fVar2) + (0.5f);
            }
        }
        else if (dVar5 == -0.5)
        {
            fVar2 = (local_78) + (-(1.0f));
            fVar11 = local_78;
            if (((local_78)& 1) != (0))
            {
                fVar11 = fVar2;
            }
        }
        else
        {
            fVar11 = (fVar2) + (-(0.5f));
        }
        dVar5 = Inlined.FUN_00c00df0(fVar6, out local_78);
        if ((0.0) <= (fVar6))
        {
            if ((dVar5) != (0.5))
            {
                fVar6 = (fVar6) + (0.5f);
                KPABBBGBLAP = this.DIPAEFNKOJG.gameObject;
                VVar13.y = fVar6;
                VVar13.x = fVar11;
                SpringPanel.Begin(KPABBBGBLAP, VVar13, 13.0f);
                return true;
            }
            fVar2 = (local_78) + (1.0f);
        }
        else
        {
            if ((dVar5) != (-(0.5)))
            {
                fVar6 = (fVar6) + (-(0.5f));
                KPABBBGBLAP = this.DIPAEFNKOJG.gameObject;
                VVar13.y = fVar6;
                VVar13.x = fVar11;
                SpringPanel.Begin(KPABBBGBLAP, VVar13, 13.0f);
                return true;
            }
            fVar2 = (local_78) + (-(1.0f));
        }
        fVar6 = local_78;
        if (((local_78) & (1)) != (0))
        {
            fVar6 = fVar2;
        }
        */
        KPABBBGBLAP = this.DIPAEFNKOJG.gameObject;
        VVar13.y = Mathf.Round(fVar6);
        VVar13.x = Mathf.Round(fVar2);
        SpringPanel.Begin(KPABBBGBLAP, VVar13, 13.0f);
        return true;
    }

    public void CheckSpringDirection()
    {
        ESPRING_DIRECTION iVar1;
        UIPanel pUVar2;
        Vector3 uVar3;
        float fVar4;
        Vector3 VVar11;
        Vector2 VVar12;
        Vector3 VStack_70;
        Bounds BStack_60;

        BStack_60 = this.IHAELPJIHFN;
        pUVar2 = this.DIPAEFNKOJG;
        VVar11 = Inlined.FUN_01526a48(BStack_60);
        var VVar12_00 = VVar11;
        VVar11 = Inlined.FUN_01526b40(BStack_60);
        VVar12 = VVar11;
        if ((pUVar2) != (null))
        {
            uVar3 = pUVar2.CalculateConstrainOffset(VVar12_00, VVar12);
            VStack_70 = uVar3;
            fVar4 = VStack_70.magnitude;
            if ((fVar4) <= (1.0))
            {
                this.DMAPNNJMKEC = 0;
            }
            else
            {
                if ((0.0) <= (VStack_70.x))
                {
                    if ((this.DMAPNNJMKEC) != (0))
                    {
                        return;
                    }
                    iVar1 = ESPRING_DIRECTION.Right;
                }
                else
                {
                    if ((this.DMAPNNJMKEC) != (0))
                    {
                        return;
                    }
                    iVar1 = ESPRING_DIRECTION.Left;
                }
                this.DMAPNNJMKEC = iVar1;
            }
            return;
        }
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
        this.DMAPNNJMKEC = ESPRING_DIRECTION.None;
        return;
    }

    public float GetScrollNormalizedValue()
    {
        UIDrawCall.Clipping UVar1;
        float fVar2;
        float fVar3;
        float fVar6;
        float fVar7;
        Vector3 VVar8;
        Vector3 VVar9;
        Vector2 VVar10;
        Vector2 VVar11;
        Vector2 VVar12;
        Vector4 VVar13;
        Bounds BStack_80;

        BStack_80 = this.IHAELPJIHFN;
        VVar8 = Inlined.FUN_01526a48(BStack_80);
        VVar10 = VVar8;
        VVar8 = Inlined.FUN_01526b40(BStack_80);
        VVar11 = VVar8;
        VVar13 = this.DIPAEFNKOJG.finalClipRegion;
        if ((this.movement) == Movement.Vertical)
        {
            fVar6 = (VVar13.w) * (0.5f);
            UVar1 = this.DIPAEFNKOJG.clipping;
            if ((UVar1) == (UIDrawCall.Clipping.SoftClip))
            {
                VVar12 = this.DIPAEFNKOJG.clipSoftness;
                fVar6 = (fVar6) - (VVar12.y);
            }
            fVar7 = (VVar11.y) - (VVar10.y);
            fVar2 = Mathf.Clamp01((((VVar13.y) - (fVar6)) - (VVar10.y)) / (fVar7));
            fVar6 = Mathf.Clamp01((((VVar11.y) - (fVar6)) - (VVar13.y)) / (fVar7));
            fVar3 = 0.0f;
            if ((0.001) < ((fVar2) + (fVar6)))
            {
                fVar3 = (1.0f) - ((fVar2) / ((fVar2) + (fVar6)));
            }
        }
        else
        {
            fVar6 = (VVar13.z) * (0.5f);
            UVar1 = this.DIPAEFNKOJG.clipping;
            if ((UVar1) == (UIDrawCall.Clipping.SoftClip))
            {
                VVar12 = this.DIPAEFNKOJG.clipSoftness;
                fVar6 = (fVar6) - (VVar12.x);
            }
            VVar8 = Inlined.FUN_01526a48(BStack_80);
            VVar9 = Inlined.FUN_01526b40(BStack_80);
            fVar7 = (VVar9.x) - (fVar6);
            fVar3 = (VVar11.x) - (VVar10.x);
            fVar6 = Mathf.Clamp01((((VVar13.x) - (fVar6)) - (VVar8.x)) / (fVar3));
            fVar7 = Mathf.Clamp01(((fVar7) - (VVar13.x)) / (fVar3));
            fVar3 = 0.0f;
            if ((0.001) < ((fVar6) + (fVar7)))
            {
                fVar3 = (fVar6) / ((fVar6) + (fVar7));
            }
        }
        return fVar3;
    }

    public void UpdateScrollbars(bool PDLDAMCLDOM)
    {
        bool bVar1;
        UIDrawCall.Clipping UVar3;
        UIPanel x;
        UIScrollBar pUVar4;
        float fVar5;
        float fVar6;
        float fVar8;
        float fVar11;
        float fVar12;
        float fVar13;
        Vector3 VVar14;
        Vector3 VVar15;
        Vector2 VVar16;
        Vector2 VVar17;
        Vector2 VVar18;
        Vector4 VVar19;
        Bounds uStack_90;

        x = this.DIPAEFNKOJG;
        bVar1 = x == null;
        if (!(bVar1))
        {
            pUVar4 = this.horizontalScrollBar;
            bVar1 = pUVar4 != null;
            if (!(bVar1))
            {
                pUVar4 = this.verticalScrollBar;
                bVar1 = pUVar4 != null;
                if (!(bVar1))
                {
                    return;
                }
            }
            if (PDLDAMCLDOM)
            {
                var bVar2 = this.shouldMove;
                this.OCGMMNLEKLN = bVar2;
            }
            uStack_90 = this.IHAELPJIHFN;
            VVar14 = Inlined.FUN_01526a48(uStack_90);
            VVar16 = VVar14;
            fVar11 = VVar16.y;
            VVar14 = Inlined.FUN_01526b40(uStack_90);
            VVar17 = VVar14;
            fVar8 = VVar17.y;
            pUVar4 = this.horizontalScrollBar;
            bVar1 = pUVar4 != null;
            if (((VVar16.x) < (VVar17.x)) && (bVar1))
            {
                VVar19 = this.DIPAEFNKOJG.finalClipRegion;
                fVar6 = VVar19.x;
                fVar13 = (VVar19.z) * (0.5f);
                UVar3 = this.DIPAEFNKOJG.clipping;
                if ((UVar3) == (UIDrawCall.Clipping.SoftClip))
                {
                    VVar18 = this.DIPAEFNKOJG.clipSoftness;
                    fVar13 = (fVar13) - (VVar18.x);
                }
                VVar14 = Inlined.FUN_01526a48(uStack_90);
                VVar15 = Inlined.FUN_01526b40(uStack_90);
                fVar5 = (VVar15.x) - (fVar13);
                fVar12 = (VVar17.x) - (VVar16.x);
                fVar13 = Mathf.Clamp01((((fVar6) - (fVar13)) - (VVar14.x)) / (fVar12));
                fVar6 = Mathf.Clamp01(((fVar5) - (fVar6)) / (fVar12));
                fVar6 = (fVar13) + (fVar6);
                this.ODONIECGEFK = true;
                this.horizontalScrollBar.barSize = (1.0f) - (fVar6);
                fVar5 = (fVar13) / (fVar6);
                if ((fVar6) <= (0.001))
                {
                    fVar5 = 0.0f;
                }
                fVar13 = 0.0f;
                this.horizontalScrollBar.value = fVar5;
                this.ODONIECGEFK = false;
            }
            pUVar4 = this.verticalScrollBar;
            bVar1 = pUVar4 != null;
            if (((fVar11) < (fVar8)) && (bVar1))
            {
                VVar19 = this.DIPAEFNKOJG.finalClipRegion;
                fVar6 = VVar19.y;
                fVar13 = (VVar19.w) * (0.5f);
                UVar3 = this.DIPAEFNKOJG.clipping;
                if ((UVar3) == (UIDrawCall.Clipping.SoftClip))
                {
                    VVar16 = this.DIPAEFNKOJG.clipSoftness;
                    fVar13 = (fVar13) - (VVar16.y);
                }
                fVar5 = Mathf.Clamp01((((fVar6) - (fVar13)) - (fVar11)) / ((fVar8) - (fVar11)));
                fVar13 = Mathf.Clamp01((((fVar8) - (fVar13)) - (fVar6)) / ((fVar8) - (fVar11)));
                fVar13 = (fVar5) + (fVar13);
                this.ODONIECGEFK = true;
                this.verticalScrollBar.barSize = (1.0f) - (fVar13);
                fVar11 = 0.0f;
                if ((0.001) < (fVar13))
                {
                    fVar11 = (1.0f) - ((fVar5) / (fVar13));
                }
                this.verticalScrollBar.value = fVar11;
                this.ODONIECGEFK = false;
            }
        }
        return;
    }

    public void SetDragAmount(float LGMPNDOONNL, float OAFDACCHLCL, bool FFKGDECGMEO, bool MKJKDBIOMDG)
    {
        Movement iVar1;
        UIDrawCall.Clipping UVar2;
        Transform pTVar3;
        UIPanel this_00;
        double dVar4;
        float uVar6;
        float fVar8;
        float fVar12;
        float fVar13;
        float fVar14;
        float fVar15;
        float fVar16;
        Vector3 VVar17;
        Vector3 VVar18;
        Vector3 VVar19;
        Vector3 VVar20;
        Vector2 VVar21;
        Vector2 VVar22;
        Vector2 VVar23;
        Vector4 VVar24;
        Bounds BStack_90;
        int VStack_78;
        Vector2 VStack_78_00;

        this.DisableSpring();
        BStack_90 = this.IHAELPJIHFN;
        if (!(MKJKDBIOMDG))
        {
            VVar17 = Inlined.FUN_01526a48(BStack_90);
            VVar18 = Inlined.FUN_01526b40(BStack_90);
            if ((VVar17.x) == (VVar18.x))
            {
                return;
            }
            VVar17 = Inlined.FUN_01526a48(BStack_90);
            VVar18 = Inlined.FUN_01526b40(BStack_90);
            if ((VVar17.y) == (VVar18.y))
            {
                return;
            }
        }
        VVar24 = this.DIPAEFNKOJG.finalClipRegion;
        fVar14 = VVar24.w;
        fVar13 = VVar24.z;
        fVar8 = VVar24.y;
        fVar12 = VVar24.x;

        uVar6 = Mathf.Round(fVar14);
        fVar13 = Mathf.Round(fVar13);
        fVar8 = Mathf.Round(fVar8);
        fVar15 = Mathf.Round(fVar12);
        /*
        dVar4 = Inlined.FUN_00c00df0(fVar12, out VStack_78);
        if ((0.0) <= (fVar12))
        {
            if ((dVar4) == (0.5))
            {
                fVar12 = 1.0f;
                fVar15 = VStack_78;
                if (((VStack_78) & 1) != (0))
                {
                    fVar15 = (VStack_78) + (fVar12);
                }
            }
            else
            {
                fVar15 = (fVar12) + (0.5f);
            }
        }
        else if (dVar4 == -0.5)
        {
            fVar12 = -(1.0f);
            fVar15 = VStack_78;
            if (((VStack_78)& 1) != (0))
            {
                fVar15 = (VStack_78) + (fVar12);
            }
        }
        else
        {
            fVar15 = (fVar12) + (-(0.5f));
        }
        dVar4 = Inlined.FUN_00c00df0(fVar8, out VStack_78);
        if ((0.0) <= (fVar8))
        {
            if ((dVar4) == (0.5))
            {
                fVar12 = 1.0f;
                fVar8 = VStack_78;
                if (((VStack_78) & 1) != (0))
                {
                    fVar8 = (VStack_78) + (fVar12);
                }
            }
            else
            {
                fVar8 = (fVar8) + (0.5f);
            }
        }
        else if (dVar4 == -0.5)
        {
            fVar12 = -(1.0f);
            fVar8 = VStack_78;
            if (((VStack_78)& 1) != (0))
            {
                fVar8 = (VStack_78) + (fVar12);
            }
        }
        else
        {
            fVar8 = (fVar8) + (-(0.5f));
        }
        dVar4 = Inlined.FUN_00c00df0(fVar13, out VStack_78);
        if ((0.0) <= (fVar13))
        {
            if ((dVar4) == (0.5))
            {
                fVar12 = 1.0f;
                fVar13 = VStack_78;
                if (((VStack_78) & 1) != (0))
                {
                    fVar13 = (VStack_78) + (fVar12);
                }
            }
            else
            {
                fVar13 = (fVar13) + (0.5f);
            }
        }
        else if (dVar4 == -0.5)
        {
            fVar12 = -(1.0f);
            fVar13 = VStack_78;
            if (((VStack_78)& 1) != (0))
            {
                fVar13 = (VStack_78) + (fVar12);
            }
        }
        else
        {
            fVar13 = (fVar13) + (-(0.5f));
        }
        dVar4 = Inlined.FUN_00c00df0(fVar14, out VStack_78);
        if ((0.0) <= (fVar14))
        {
            if ((dVar4) == (0.5))
            {
                fVar12 = 1.0f;
                fVar14 = VStack_78;
                if (((VStack_78) & 1) != (0))
                {
                    fVar14 = (VStack_78) + (fVar12);
                }
                uVar6 = fVar14;
            }
            else
            {
                uVar6 = (fVar14) + (0.5f);
            }
        }
        else if (dVar4 == -0.5)
        {
            fVar12 = -(1.0f);
            fVar14 = VStack_78;
            if (((VStack_78)& 1) != (0))
            {
                fVar14 = (VStack_78) + (fVar12);
            }
            uVar6 = fVar14;
        }
        else
        {
            uVar6 = (fVar14) + (-(0.5f));
        }
        */
        fVar12 = (uVar6) * (0.5f);
        VVar17 = Inlined.FUN_01526a48(BStack_90);
        VVar18 = Inlined.FUN_01526b40(BStack_90);
        VVar19 = Inlined.FUN_01526a48(BStack_90);
        VVar20 = Inlined.FUN_01526b40(BStack_90);
        fVar16 = ((fVar13) * (0.5f)) + (VVar17.x);
        fVar14 = (VVar18.x) - ((fVar13) * (0.5f));
        fVar13 = (fVar12) + (VVar19.y);
        fVar12 = (VVar20.y) - (fVar12);
        UVar2 = this.DIPAEFNKOJG.clipping;
        if ((UVar2) == (UIDrawCall.Clipping.SoftClip))
        {
            VVar21 = this.DIPAEFNKOJG.clipSoftness;
            VVar22 = this.DIPAEFNKOJG.clipSoftness;
            VVar23 = this.DIPAEFNKOJG.clipSoftness;
            fVar16 = (fVar16) - (VVar21.x);
            fVar14 = (fVar14) + (VVar22.x);
            fVar13 = (fVar13) - (VVar23.y);
            VVar21 = this.DIPAEFNKOJG.clipSoftness;
            fVar12 = (fVar12) + (VVar21.y);
        }
        fVar14 = Mathf.Lerp(fVar16, fVar14, LGMPNDOONNL);
        fVar12 = Mathf.Lerp(fVar12, fVar13, OAFDACCHLCL);
        fVar14 = Mathf.Round(fVar14);
        fVar13 = Mathf.Round(fVar12);
        /*
        dVar4 = Inlined.FUN_00c00df0(fVar14, out VStack_78);
        if ((0.0) <= (fVar14))
        {
            if ((dVar4) == (0.5))
            {
                fVar13 = 1.0f;
                fVar14 = VStack_78;
                if (((VStack_78) & 1) != (0))
                {
                    fVar14 = (VStack_78) + (fVar13);
                }
            }
            else
            {
                fVar14 = (fVar14) + (0.5f);
            }
        }
        else if (dVar4 == -0.5)
        {
            fVar13 = -(1.0f);
            fVar14 = VStack_78;
            if (((VStack_78)& 1) != (0))
            {
                fVar14 = (VStack_78) + (fVar13);
            }
        }
        else
        {
            fVar14 = (fVar14) + (-(0.5f));
        }
        dVar4 = Inlined.FUN_00c00df0(fVar12, out VStack_78);
        if ((0.0) <= (fVar12))
        {
            if ((dVar4) == (0.5))
            {
                fVar12 = 1.0f;
                fVar13 = VStack_78;
                if (((VStack_78) & 1) != (0))
                {
                    fVar13 = (VStack_78) + (fVar12);
                }
            }
            else
            {
                fVar13 = (fVar12) + (0.5f);
            }
        }
        else if (dVar4 == -0.5)
        {
            fVar12 = -(1.0f);
            fVar13 = VStack_78;
            if (((VStack_78)& 1) != (0))
            {
                fVar13 = (VStack_78) + (fVar12);
            }
        }
        else
        {
            fVar13 = (fVar12) + (-(0.5f));
        }
        */
        if (!(FFKGDECGMEO))
        {
            pTVar3 = this.transform;
            VVar17 = pTVar3.localPosition;
            fVar16 = VVar17.y;
            fVar12 = VVar17.x;
            iVar1 = this.movement;
            if (((iVar1) == Movement.Horizontal) || ((iVar1) == Movement.Unrestricted))
            {
                fVar12 = ((fVar15) - (fVar14)) + (fVar12);
                if (iVar1 == Movement.Vertical || iVar1 == Movement.Unrestricted)
                {
                    fVar16 = ((fVar8) - (fVar13)) + (fVar16);
                }
                else if ((iVar1) == Movement.Custom)
                {
                    if ((this.customMovement.y) != (0.0))
                    {
                        fVar16 = ((fVar8) - (fVar13)) + (fVar16);
                    }
                }
            }
            else
            {
                if ((iVar1) != Movement.Custom)
                {
                    if (iVar1 == Movement.Vertical || iVar1 == Movement.Unrestricted)
                    {
                        fVar16 = ((fVar8) - (fVar13)) + (fVar16);
                    }
                    else if ((iVar1) == Movement.Custom)
                    {
                        if ((this.customMovement.y) != (0.0))
                        {
                            fVar16 = ((fVar8) - (fVar13)) + (fVar16);
                        }
                    }
                }
                else
                {
                    if ((this.customMovement.x) != (0.0))
                    {
                        fVar12 = ((fVar15) - (fVar14)) + (fVar12);
                        if (iVar1 == Movement.Vertical || iVar1 == Movement.Unrestricted)
                        {
                            fVar16 = ((fVar8) - (fVar13)) + (fVar16);
                        }
                        else if ((iVar1) == Movement.Custom)
                        {
                            if ((this.customMovement.y) != (0.0))
                            {
                                fVar16 = ((fVar8) - (fVar13)) + (fVar16);
                            }
                        }
                    }
                    else if ((this.customMovement.y) != (0.0))
                    {
                        fVar16 = ((fVar8) - (fVar13)) + (fVar16);
                    }
                }
            }
            pTVar3 = this.transform;
            VVar17.y = fVar16;
            VVar17.x = fVar12;
            pTVar3.localPosition = VVar17;
        }
        iVar1 = this.movement;
        fVar12 = fVar14;
        if (((((iVar1) == Movement.Horizontal) || ((iVar1) == Movement.Unrestricted))))
        {
            fVar15 = fVar12;
            if (iVar1 == Movement.Horizontal || iVar1 == Movement.Custom)
            {
                if ((iVar1) != Movement.Custom)
                {
                    VVar24 = this.DIPAEFNKOJG.baseClipRegion;
                    this_00 = this.DIPAEFNKOJG;
                    VStack_78_00 = new((fVar15) - (VVar24.x), (fVar8) - (VVar24.y));
                    this_00.clipOffset = VStack_78_00;
                    if (FFKGDECGMEO)
                    {
                        this.UpdateScrollbars(false);
                    }
                    return;
                }
                if ((this.customMovement.y) == (0.0))
                {
                    VVar24 = this.DIPAEFNKOJG.baseClipRegion;
                    this_00 = this.DIPAEFNKOJG;
                    VStack_78_00 = new((fVar15) - (VVar24.x), (fVar8) - (VVar24.y));
                    this_00.clipOffset = VStack_78_00;
                    if (FFKGDECGMEO)
                    {
                        this.UpdateScrollbars(false);
                    }
                    return;
                }
            }
        }
        else
        {
            fVar12 = fVar15;
            if (iVar1 != Movement.Custom)
            {
                fVar15 = fVar12;
                if (iVar1 == Movement.Horizontal || iVar1 == Movement.Custom)
                {
                    if ((iVar1) != Movement.Custom)
                    {
                        VVar24 = this.DIPAEFNKOJG.baseClipRegion;
                        this_00 = this.DIPAEFNKOJG;
                        VStack_78_00 = new((fVar15) - (VVar24.x), (fVar8) - (VVar24.y));
                        this_00.clipOffset = VStack_78_00;
                        if (FFKGDECGMEO)
                        {
                            this.UpdateScrollbars(false);
                        }
                        return;
                    }
                    if ((this.customMovement.y) == (0.0))
                    {
                        VVar24 = this.DIPAEFNKOJG.baseClipRegion;
                        this_00 = this.DIPAEFNKOJG;
                        VStack_78_00 = new((fVar15) - (VVar24.x), (fVar8) - (VVar24.y));
                        this_00.clipOffset = VStack_78_00;
                        if (FFKGDECGMEO)
                        {
                            this.UpdateScrollbars(false);
                        }
                        return;
                    }
                }
            }
            else
            {
                fVar12 = fVar14;
                if (customMovement.x != 0)
                {
                    fVar15 = fVar12;
                    if (iVar1 == Movement.Horizontal || iVar1 == Movement.Custom)
                    {
                        if ((iVar1) != Movement.Custom)
                        {
                            VVar24 = this.DIPAEFNKOJG.baseClipRegion;
                            this_00 = this.DIPAEFNKOJG;
                            VStack_78_00 = new((fVar15) - (VVar24.x), (fVar8) - (VVar24.y));
                            this_00.clipOffset = VStack_78_00;
                            if (FFKGDECGMEO)
                            {
                                this.UpdateScrollbars(false);
                            }
                            return;
                        }
                        if ((this.customMovement.y) == (0.0))
                        {
                            VVar24 = this.DIPAEFNKOJG.baseClipRegion;
                            this_00 = this.DIPAEFNKOJG;
                            VStack_78_00 = new((fVar15) - (VVar24.x), (fVar8) - (VVar24.y));
                            this_00.clipOffset = VStack_78_00;
                            if (FFKGDECGMEO)
                            {
                                this.UpdateScrollbars(false);
                            }
                            return;
                        }
                    }
                }
                else
                {
                    if ((this.customMovement.y) == (0.0))
                    {
                        VVar24 = this.DIPAEFNKOJG.baseClipRegion;
                        this_00 = this.DIPAEFNKOJG;
                        VStack_78_00 = new((fVar15) - (VVar24.x), (fVar8) - (VVar24.y));
                        this_00.clipOffset = VStack_78_00;
                        if (FFKGDECGMEO)
                        {
                            this.UpdateScrollbars(false);
                        }
                        return;
                    }
                }
            }
        }
        fVar8 = fVar13;
        VVar24 = this.DIPAEFNKOJG.baseClipRegion;
        this_00 = this.DIPAEFNKOJG;
        VStack_78_00 = new((fVar15) - (VVar24.x), (fVar8) - (VVar24.y));
        this_00.clipOffset = VStack_78_00;
        if (FFKGDECGMEO)
        {
            this.UpdateScrollbars(false);
        }
        return;
    }

    public void ResetPosition()
    {
        bool bVar1;

        bVar1 = NGUITools.GetActive(this);
        if (bVar1)
        {
            this.SetDragAmount(this.relativePositionOnReset.x, this.relativePositionOnReset.y, false, false);
            this.SetDragAmount(this.relativePositionOnReset.x, this.relativePositionOnReset.y, true, false);
            return;
        }
        return;
    }

    public void OnHorizontalBar()
    {
        bool bVar1;
        UIScrollBar pUVar2;
        float fVar3;
        float uVar4;
        float uVar5;

        if ((this.ODONIECGEFK) != (false))
        {
            return;
        }
        pUVar2 = this.horizontalScrollBar;
        bVar1 = pUVar2 != null;
        uVar4 = 0;
        if (bVar1)
        {
            fVar3 = this.horizontalScrollBar.value;
            uVar4 = fVar3;
        }
        pUVar2 = this.verticalScrollBar;
        bVar1 = pUVar2 != null;
        uVar5 = 0;
        if (bVar1)
        {
            fVar3 = this.verticalScrollBar.value;
            uVar5 = fVar3;
        }
        this.SetDragAmount(uVar4, uVar5, false, false);
        return;
    }

    public void OnVerticalBar()
    {
        bool bVar1;
        UIScrollBar pUVar2;
        float fVar3;
        float uVar4;
        float uVar5;

        if ((this.ODONIECGEFK) != (false))
        {
            return;
        }
        pUVar2 = this.horizontalScrollBar;
        bVar1 = pUVar2 != null;
        uVar4 = 0;
        if (bVar1)
        {
            fVar3 = this.horizontalScrollBar.value;
            uVar4 = fVar3;
        }
        pUVar2 = this.verticalScrollBar;
        bVar1 = pUVar2 != null;
        uVar5 = 0;
        if (bVar1)
        {
            fVar3 = this.verticalScrollBar.value;
            uVar5 = fVar3;
        }
        this.SetDragAmount(uVar4, uVar5, false, false);
        return;
    }

    public void MoveRelative(Vector3 FKBKDOOOEKO)
    {
        bool bVar1;
        Transform pTVar2;
        Vector3 VVar3;
        Vector2 VVar4;
        Vector2 LNENGBAHBKI;

        pTVar2 = this.LCCDGAHOAKI;
        bVar1 = pTVar2 == null;
        if (bVar1)
        {
            return;
        }
        pTVar2 = this.LCCDGAHOAKI;
        VVar3 = pTVar2.localPosition;
        VVar3 = VVar3 + FKBKDOOOEKO;
        pTVar2.localPosition = VVar3;
        VVar4 = this.DIPAEFNKOJG.clipOffset;
        LNENGBAHBKI.y = (VVar4.y) - (FKBKDOOOEKO.y);
        LNENGBAHBKI.x = (VVar4.x) - (FKBKDOOOEKO.x);
        this.DIPAEFNKOJG.clipOffset = LNENGBAHBKI;
        this.UpdateScrollbars(false);
        return;
    }

    public void MoveAbsolute(Vector3 LFEIHHANEIF)
    {
        Transform this_00;
        Vector3 VVar4;
        Vector3 VVar5;

        VVar4 = this.LCCDGAHOAKI.InverseTransformPoint(LFEIHHANEIF);
        this_00 = this.LCCDGAHOAKI;
        VVar5 = Vector3.zero;
        VVar5 = this_00.InverseTransformPoint(VVar5);
        VVar4 = VVar4 - VVar5;
        this.MoveRelative(VVar4);
        return;
    }

    public void Press(bool FEGBMANHPHM)
    {
        Movement iVar1;
        bool LHNLFKGFIGG;
        bool bVar2;
        UIDrawCall.Clipping UVar4;
        GameObject KPABBBGBLAP;
        Transform this_00;
        UIPanel this_01;
        float fVar6;
        double dVar7;
        float fVar8;
        float fVar9;
        Vector3 VVar10;
        Vector3 value;
        Vector2 VVar11;
        Quaternion rotation;
        Vector3 VVar12;
        Plane PStack_80;
        int dStack_68;

        if (((this.smoothDragStart) != (false)) && (FEGBMANHPHM))
        {
            this.KILMCNLKPDL = false;
            VVar11 = Vector2.zero;
            this.FOCNFKNGGIG.x = VVar11.x;
            this.FOCNFKNGGIG.y = VVar11.y;
        }
        bVar2 = this.enabled;
        if (!(bVar2))
        {
            return;
        }
        KPABBBGBLAP = this.gameObject;
        bVar2 = NGUITools.GetActive(KPABBBGBLAP);
        if (!(bVar2))
        {
            return;
        }
        if (!(FEGBMANHPHM))
        {
            var iVar1_00 = this.PNHJHDMNCNM;
            if ((iVar1_00) == (UICamera.currentTouchID))
            {
                this.PNHJHDMNCNM = -(10);
            }
        }
        var bVar3 = this.shouldMove;
        this.OCGMMNLEKLN = bVar3;
        if (!bVar3)
        {
            return;
        }
        this.HLIBEJKOICI = FEGBMANHPHM;
        if (FEGBMANHPHM)
        {
            VVar10 = Vector3.zero;
            fVar9 = VVar10.z;
            fVar8 = VVar10.y;
            this.PECLHOCNPGF.x = VVar10.x;
            this.PECLHOCNPGF.y = fVar8;
            this.PECLHOCNPGF.z = fVar9;
            this.LAGJNKBEMFJ = 0.0f;
            this.DisableSpring();
            var fVar6_00 = Inlined.FUN_0161eeb4(UICamera.lastHit);
            this_00 = this.LCCDGAHOAKI;
            this.CJJIENBHICE = fVar6_00;
            rotation = this_00.rotation;
            VVar10 = Vector3.back;
            VVar10 = rotation * VVar10;
            VVar12.x = VVar10.x;
            VVar12.y = VVar10.y;
            VVar12.z = VVar10.z;
            VVar10.z = this.CJJIENBHICE.z;
            VVar10.y = this.CJJIENBHICE.y;
            VVar10.x = this.CJJIENBHICE.x;
            PStack_80 = new();
            Inlined.FUN_02662728(VVar12, VVar10, ref PStack_80);
            this_01 = this.DIPAEFNKOJG;
            this.ENNJDDJPFFC = PStack_80;
            VVar11 = this_01.clipOffset;
            fVar9 = VVar11.y;
            fVar8 = VVar11.x;
            /*
            dVar7 = Inlined.FUN_00c00df0(fVar8, out dStack_68);
            if ((0.0) <= (fVar8))
            {
                if ((dVar7) == (0.5))
                {
                    fVar8 = 1.0f;
                    fVar6 = dStack_68;
                    if (((dStack_68) & 1) != (0))
                    {
                        fVar6 = (dStack_68) + (fVar8);
                    }
                }
                else
                {
                    fVar6 = (fVar8) + (0.5f);
                }
            }
            else if (dVar7 == -0.5)
            {
                fVar8 = -(1.0f);
                fVar6 = dStack_68;
                if (((dStack_68)& 1) != (0))
                {
                    fVar6 = (dStack_68) + (fVar8);
                }
            }
            else
            {
                fVar6 = (fVar8) + (-(0.5f));
            }
            dVar7 = Inlined.FUN_00c00df0(fVar9, out dStack_68);
            if ((0.0) <= (fVar9))
            {
                if ((dVar7) == (0.5))
                {
                    fVar8 = 1.0f;
                    fVar9 = dStack_68;
                    if (((dStack_68) & 1) != (0))
                    {
                        fVar9 = (dStack_68) + (fVar8);
                    }
                }
                else
                {
                    fVar9 = (fVar9) + (0.5f);
                }
            }
            else if (dVar7 == -0.5)
            {
                fVar8 = -(1.0f);
                fVar9 = dStack_68;
                if (((dStack_68)& 1) != (0))
                {
                    fVar9 = (dStack_68) + (fVar8);
                }
            }
            else
            {
                fVar9 = (fVar9) + (-(0.5f));
            }
            */
            VVar11.y = Mathf.Round(fVar9);
            VVar11.x = Mathf.Round(fVar8);
            this.DIPAEFNKOJG.clipOffset = VVar11;
            VVar10 = this.LCCDGAHOAKI.localPosition;
            value.z = VVar10.z;
            fVar9 = VVar10.y;
            fVar8 = VVar10.x;
            /*
            dVar7 = Inlined.FUN_00c00df0(fVar8, out dStack_68);
            if ((0.0) <= (fVar8))
            {
                if ((dVar7) == (0.5))
                {
                    fVar8 = 1.0f;
                    fVar6 = dStack_68;
                    if (((dStack_68) & 1) != (0))
                    {
                        fVar6 = (dStack_68) + (fVar8);
                    }
                }
                else
                {
                    fVar6 = (fVar8) + (0.5f);
                }
            }
            else if (dVar7 == -0.5)
            {
                fVar8 = -(1.0f);
                fVar6 = dStack_68;
                if (((dStack_68)& 1) != (0))
                {
                    fVar6 = (dStack_68) + (fVar8);
                }
            }
            else
            {
                fVar6 = (fVar8) + (-(0.5f));
            }
            dVar7 = Inlined.FUN_00c00df0(fVar9, out dStack_68);
            if ((0.0) <= (fVar9))
            {
                if ((dVar7) != (0.5))
                {
                    fVar9 = (fVar9) + (0.5f);
                    value.y = fVar9;
                    value.x = fVar6;
                    this.LCCDGAHOAKI.localPosition = value;
                    return;
                }
                fVar8 = 1.0f;
            }
            else
            {
                if ((dVar7) != (-(0.5)))
                {
                    fVar9 = (fVar9) + (-(0.5f));
                    value.y = fVar9;
                    value.x = fVar6;
                    this.LCCDGAHOAKI.localPosition = value;
                    return;
                }
                fVar8 = -(1.0f);
            }
            fVar9 = dStack_68;
            if (((dStack_68) & 1) != (0))
            {
                fVar9 = (dStack_68) + (fVar8);
            }
            */
            value.y = Mathf.Round(fVar9);
            value.x = Mathf.Round(fVar8);
            this.LCCDGAHOAKI.localPosition = value;
            return;
        }
        if ((this.restrictWithinPanel) == (false))
        {
            if ((((this.smoothDragStart) == (false)) || ((this.KILMCNLKPDL) != (false))) && ((this.onDragFinished) != (null)))
            {
                this.onDragFinished.Invoke();
                return;
            }
            return;
        }
        UVar4 = this.DIPAEFNKOJG.clipping;
        if (((UVar4) == (UIDrawCall.Clipping.None)) || ((this.dragEffect) != (DragEffect.MomentumAndSpring)))
        {
            if ((((this.smoothDragStart) == (false)) || ((this.KILMCNLKPDL) != (false))) && ((this.onDragFinished) != (null)))
            {
                this.onDragFinished.Invoke();
                return;
            }
            return;
        }
        iVar1 = this.movement;
        bVar2 = true;
        if (((iVar1) == Movement.Horizontal) || ((iVar1) == Movement.Unrestricted))
        {
            LHNLFKGFIGG = iVar1 == Movement.Vertical || iVar1 == Movement.Unrestricted;
        }
        else
        {
            if ((iVar1) != Movement.Custom)
            {
                bVar2 = false;
                LHNLFKGFIGG = iVar1 == Movement.Vertical || iVar1 == Movement.Unrestricted;
            }
            else
            {
                bVar2 = (this.customMovement.x) != (0.0);
                LHNLFKGFIGG = (this.customMovement.y) != (0.0);
            }
        }
        this.RestrictWithinBounds_1(false, bVar2, LHNLFKGFIGG);
        if ((((this.smoothDragStart) == (false)) || ((this.KILMCNLKPDL) != (false))) && ((this.onDragFinished) != (null)))
        {
            this.onDragFinished.Invoke();
            return;
        }
        return;
    }

    public void Drag()
    {
        Movement iVar1;
        bool LHNLFKGFIGG;
        bool bVar3;
        UIDrawCall.Clipping UVar4;
        GameObject KPABBBGBLAP;
        Camera this_00;
        UIPanel pUVar7;
        UICamera.MouseOrTouch pUVar8;
        float uVar10;
        float uVar16;
        float fVar17;
        Vector3 VVar18;
        Vector3 VVar19;
        Vector3 VVar20;
        Vector3 LFEIHHANEIF;
        Vector2 VVar21;
        Vector2 VVar22;
        Ray RStack_120;
        Ray RStack_108;
        Ray uStack_f0;
        Bounds BStack_d0;
        Vector3 VStack_b0;
        Vector3 fStack_a0;
        float fStack_94;
        Ray RStack_90;
        float uVar9;
        float fVar13;

        bVar3 = this.enabled;
        if (!(bVar3))
        {
            return;
        }
        KPABBBGBLAP = this.gameObject;
        bVar3 = NGUITools.GetActive(KPABBBGBLAP);
        if (!(bVar3))
        {
            return;
        }
        if ((this.OCGMMNLEKLN) == (false))
        {
            return;
        }
        if ((this.PNHJHDMNCNM) == (-(10)))
        {
            this.PNHJHDMNCNM = UICamera.currentTouchID;
        }
        pUVar8 = UICamera.currentTouch;
        pUVar8.clickNotification = UICamera.ClickNotification.BasedOnDelta;
        if ((this.smoothDragStart) == (false))
        {
            pUVar8 = UICamera.currentTouch;
            this_00 = UICamera.currentCamera;
            uVar9 = pUVar8.pos.x;
            uVar10 = pUVar8.pos.y;
        }
        else
        {
            if ((this.KILMCNLKPDL) == (false))
            {
                this.KILMCNLKPDL = true;
                pUVar8 = UICamera.currentTouch;
                fVar17 = pUVar8.totalDelta.y;
                this.FOCNFKNGGIG.x = pUVar8.totalDelta.x;
                this.FOCNFKNGGIG.y = fVar17;
                if ((this.smoothDragStart) == (false))
                {
                    pUVar8 = UICamera.currentTouch;
                    this_00 = UICamera.currentCamera;
                    uVar9 = pUVar8.pos.x;
                    uVar10 = pUVar8.pos.y;
                }
                else
                {
                    pUVar8 = UICamera.currentTouch;
                    this_00 = UICamera.currentCamera;
                    VVar21 = pUVar8.pos;
                    VVar22 = this.FOCNFKNGGIG;
                    VVar21 = VVar21 - VVar22;
                    uVar10 = VVar21.y;
                    uVar9 = VVar21.x;
                }
            }
            else
            {
                pUVar8 = UICamera.currentTouch;
                this_00 = UICamera.currentCamera;
                VVar21 = pUVar8.pos;
                VVar22 = this.FOCNFKNGGIG;
                VVar21 = VVar21 - VVar22;
                uVar10 = VVar21.y;
                uVar9 = VVar21.x;
            }
        }
        VVar21.x = uVar9;
        VVar21.y = uVar10;
        VVar18 = VVar21;
        RStack_108 = this_00.ScreenPointToRay(VVar18);
        uStack_f0 = RStack_108;
        RStack_90 = RStack_108;
        RStack_120 = RStack_108;
        bVar3 = Inlined.FUN_026629dc(this.ENNJDDJPFFC, RStack_120, out fStack_94);
        if (!(bVar3))
        {
            return;
        }
        VVar19 = Inlined.FUN_026674bc(fStack_94, RStack_90);
        VVar18 = this.CJJIENBHICE;
        VVar18 = VVar19 - VVar18;
        fStack_a0.z = VVar18.z;
        fStack_a0.y = VVar18.y;
        fStack_a0.x = VVar18.x;
        this.CJJIENBHICE.x = VVar19.x;
        this.CJJIENBHICE.y = VVar19.y;
        this.CJJIENBHICE.z = VVar19.z;
        if (((fStack_a0.x) != (0.0)) || ((fStack_a0.y) != (0.0)))
        {
            VVar18 = this.LCCDGAHOAKI.InverseTransformDirection(VVar18);
            fStack_a0.z = VVar18.z;
            fStack_a0.y = VVar18.y;
            fStack_a0.x = VVar18.x;
            iVar1 = this.movement;
            if ((iVar1) == Movement.Unrestricted)
            {
                fStack_a0.z = 0.0f;
            }
            else if (iVar1 == Movement.Vertical)
            {
                fStack_a0.x = 0.0f;
                fStack_a0.z = 0.0f;
            }
            else if (iVar1 == Movement.Horizontal)
            {
                fStack_a0.y = 0.0f;
                fStack_a0.z = 0.0f;
            }
            else
            {
                VVar21 = this.customMovement;
                VVar18 = VVar21;
                Inlined.FUN_031e9980(VVar18.x, VVar18.y, VVar18.z, ref fStack_a0);
            }
            VVar18 = fStack_a0;
            VVar18 = this.LCCDGAHOAKI.TransformDirection(VVar18);
            fStack_a0 = VVar18;
        }
        VVar19 = this.PECLHOCNPGF;
        VVar18 = this.PECLHOCNPGF;
        fVar17 = this.momentumAmount;
        VVar20 = fStack_a0;
        VVar20 = VVar20 * (fVar17) * (0.01f);
        VVar18 = VVar18 + VVar20;
        VVar18 = Vector3.Lerp(VVar19, VVar18, 0.67f);
        bVar3 = this.iOSDragEmulation;
        this.PECLHOCNPGF.x = VVar18.x;
        this.PECLHOCNPGF.y = VVar18.y;
        this.PECLHOCNPGF.z = VVar18.z;
        if ((bVar3) != (false))
        {
            BStack_d0 = this.IHAELPJIHFN;
            pUVar7 = this.DIPAEFNKOJG;
            VVar18 = Inlined.FUN_01526a48(BStack_d0);
            VVar21 = VVar18;
            BStack_d0 = this.IHAELPJIHFN;
            VVar18 = Inlined.FUN_01526b40(BStack_d0);
            VVar22 = VVar18;
            VStack_b0 = pUVar7.CalculateConstrainOffset(VVar21, VVar22);
            fVar17 = VStack_b0.magnitude;
            VVar19.y = fStack_a0.y;
            VVar19.x = fStack_a0.x;
            VVar19.z = fStack_a0.z;
            if ((1.0) < (fVar17))
            {
                VVar18 = VVar19 * 0.5f;
                this.MoveAbsolute(VVar18);
                VVar18 = this.PECLHOCNPGF * 0.5f;
                this.PECLHOCNPGF.x = VVar18.x;
                this.PECLHOCNPGF.y = VVar18.y;
                this.PECLHOCNPGF.z = VVar18.z;
                goto LAB_01cd6004;
            }
        }
        LFEIHHANEIF.y = fStack_a0.y;
        LFEIHHANEIF.x = fStack_a0.x;
        LFEIHHANEIF.z = fStack_a0.z;
        this.MoveAbsolute(LFEIHHANEIF);
    LAB_01cd6004:
        if ((this.restrictWithinPanel) != (false))
        {
            UVar4 = this.DIPAEFNKOJG.clipping;
            if ((UVar4) != (UIDrawCall.Clipping.None))
            {
                iVar1 = this.movement;
                bVar3 = true;
                if (((iVar1) != Movement.Horizontal) && ((iVar1) != Movement.Unrestricted))
                {
                    if ((iVar1) == Movement.Custom)
                    {
                        bVar3 = (this.customMovement.x) != (0.0);
                    }
                    else
                    {
                        bVar3 = false;
                    }
                }
                if ((this.dragEffect) == DragEffect.MomentumAndSpring)
                {
                    if (bVar3)
                    {
                        this.CheckSpringDirection();
                    }
                }
                else
                {
                    if (iVar1 == Movement.Vertical || iVar1 == Movement.Unrestricted)
                    {
                        LHNLFKGFIGG = true;
                    }
                    else if (iVar1 == Movement.Custom)
                    {
                        LHNLFKGFIGG = (this.customMovement.y) != (0.0);
                    }
                    else
                    {
                        LHNLFKGFIGG = false;
                    }
                    this.RestrictWithinBounds_1(true, bVar3, LHNLFKGFIGG);
                }
            }
        }
        return;
    }

    public void Scroll(float PKHIOAGJNOA)
    {
        bool bVar1;
        bool bVar2;
        GameObject KPABBBGBLAP;
        float fVar3;
        float fVar4;

        bVar1 = this.enabled;
        if (bVar1)
        {
            KPABBBGBLAP = this.gameObject;
            bVar1 = NGUITools.GetActive(KPABBBGBLAP);
            if ((bVar1) && ((this.scrollWheelFactor) != (0.0)))
            {
                this.DisableSpring();
                bVar2 = this.shouldMove;
                this.OCGMMNLEKLN = bVar2;
                fVar4 = this.LAGJNKBEMFJ;
                fVar4 = Mathf.Sign(fVar4);
                fVar3 = Mathf.Sign(PKHIOAGJNOA);
                if ((fVar4) == (fVar3))
                {
                    fVar4 = this.LAGJNKBEMFJ;
                }
                else
                {
                    fVar4 = 0.0f;
                    this.LAGJNKBEMFJ = 0.0f;
                }
                this.LAGJNKBEMFJ = (fVar4) + ((this.scrollWheelFactor) * (PKHIOAGJNOA));
            }
        }
        return;
    }

    public void LateUpdate()
    {
        Movement iVar1;
        bool LHNLFKGFIGG;
        bool bVar2;
        UIDrawCall.Clipping UVar3;
        bool uVar4;
        bool uVar5;
        Transform this_00;
        UIScrollBar pUVar8;
        float fVar9;
        float fVar10;
        float fVar11;
        float fVar12;
        float fVar17;
        float fVar18;
        Vector3 VVar19;
        Vector3 a;
        Vector3 LFEIHHANEIF;
        Vector3 b;
        Vector3 VStack_80;

        bVar2 = Application.isPlaying;
        if (!(bVar2))
        {
            return;
        }
        fVar9 = RealTime.deltaTime;
        if ((this.showScrollBars) != ShowCondition.Always)
        {
            if ((((this.showScrollBars) != ShowCondition.WhenDragging) || ((this.PNHJHDMNCNM) != (-(10)))) || 0.01f < PECLHOCNPGF.magnitude)
            {
                uVar4 = this.shouldMoveVertically;
                uVar5 = this.shouldMoveHorizontally;
            }
            else
            {
                uVar5 = false;
                uVar4 = false;
            }
            pUVar8 = this.verticalScrollBar;
            bVar2 = pUVar8 != null;
            if (bVar2)
            {
                fVar10 = this.verticalScrollBar.alpha;
                fVar11 = 6.0f;
                if (!uVar4)
                {
                    fVar11 = -(3.0f);
                }
                fVar10 = Mathf.Clamp01(((fVar9) * (fVar11)) + (fVar10));
                fVar11 = this.verticalScrollBar.alpha;
                if ((fVar11) != (fVar10))
                {
                    this.verticalScrollBar.alpha = fVar10;
                }
            }
            pUVar8 = this.horizontalScrollBar;
            bVar2 = pUVar8 != null;
            if (bVar2)
            {
                fVar10 = this.horizontalScrollBar.alpha;
                fVar11 = 6.0f;
                if (!uVar5)
                {
                    fVar11 = -(3.0f);
                }
                fVar10 = Mathf.Clamp01(((fVar9) * (fVar11)) + (fVar10));
                fVar11 = this.horizontalScrollBar.alpha;
                if ((fVar11) != (fVar10))
                {
                    this.horizontalScrollBar.alpha = fVar10;
                }
            }
        }
        if (((this.OCGMMNLEKLN) == (false)) || ((this.HLIBEJKOICI) != (false)))
        {
            this.LAGJNKBEMFJ = 0.0f;
            NGUIMath.SpringDampen(ref this.PECLHOCNPGF, 9.0f, fVar9);
            return;
        }
        if (this.movement == Movement.Horizontal || this.movement == Movement.Unrestricted)
        {
            fVar18 = this.PECLHOCNPGF.x;
            fVar17 = this.PECLHOCNPGF.y;
            fVar11 = this.PECLHOCNPGF.z;
            this_00 = this.LCCDGAHOAKI;
            fVar12 = (this.LAGJNKBEMFJ) * (0.05f);
            fVar10 = 0.0f;
        }
        else
        {
            fVar10 = this.LAGJNKBEMFJ;
            fVar18 = this.PECLHOCNPGF.x;
            fVar17 = this.PECLHOCNPGF.y;
            fVar11 = this.PECLHOCNPGF.z;
            this_00 = this.LCCDGAHOAKI;
            if ((this.movement) == Movement.Vertical)
            {
                fVar10 = (fVar10) * (0.05f);
                fVar12 = 0.0f;
            }
            else
            {
                fVar12 = (fVar10) * ((this.customMovement.x) * (0.05f));
                fVar10 = (fVar10) * ((this.customMovement.y) * (0.05f));
            }
        }
        VStack_80 = new(fVar12, fVar10, 0.0f);
        VVar19.y = VStack_80.y;
        VVar19.x = VStack_80.x;
        VVar19.z = VStack_80.z;
        VVar19 = this_00.TransformDirection(VVar19);
        a.y = fVar17;
        a.x = fVar18;
        a.z = fVar11;
        b = VVar19;
        VVar19 = a - b;
        this.PECLHOCNPGF.x = VVar19.x;
        this.PECLHOCNPGF.y = VVar19.y;
        this.PECLHOCNPGF.z = VVar19.z;
        fVar10 = this.PECLHOCNPGF.magnitude;
        if ((fVar10) <= (0.0001f))
        {
            this.LAGJNKBEMFJ = 0.0f;
            VVar19 = Vector3.zero;
            this.PECLHOCNPGF.x = VVar19.x;
            this.PECLHOCNPGF.y = VVar19.y;
            this.PECLHOCNPGF.z = VVar19.z;
            NGUIMath.SpringDampen(ref this.PECLHOCNPGF, 9.0f, fVar9);
            return;
        }
        fVar10 = NGUIMath.SpringLerp(this.LAGJNKBEMFJ, 0.0f, 20.0f, fVar9);
        this.LAGJNKBEMFJ = fVar10;
        VVar19 = NGUIMath.SpringDampen(ref this.PECLHOCNPGF, 9.0f, fVar9);
        LFEIHHANEIF = VVar19;
        this.MoveAbsolute(LFEIHHANEIF);
        if ((this.restrictWithinPanel) == (false))
        {
            fVar9 = this.PECLHOCNPGF.magnitude;
            if ((0.0001f) <= (fVar9))
            {
                return;
            }
            if ((this.onDragFinished) == (null))
            {
                return;
            }
            this.onDragFinished.Invoke();
            return;
        }
        UVar3 = this.DIPAEFNKOJG.clipping;
        if ((UVar3) == (UIDrawCall.Clipping.None))
        {
            fVar9 = this.PECLHOCNPGF.magnitude;
            if ((0.0001f) <= (fVar9))
            {
                return;
            }
            if ((this.onDragFinished) == (null))
            {
                return;
            }
            this.onDragFinished.Invoke();
            return;
        }
        iVar1 = this.movement;
        bVar2 = true;
        if (((iVar1) == Movement.Horizontal) || ((iVar1) == Movement.Unrestricted))
        {
            LHNLFKGFIGG = iVar1 == Movement.Vertical || iVar1 == Movement.Unrestricted;
        }
        else
        {
            if ((iVar1) != Movement.Custom)
            {
                bVar2 = false;
                LHNLFKGFIGG = iVar1 == Movement.Vertical || iVar1 == Movement.Unrestricted;
            }
            else
            {
                bVar2 = (this.customMovement.x) != (0.0);
                LHNLFKGFIGG = (this.customMovement.y) != (0.0);
            }
        }
        this.RestrictWithinBounds_1(false, bVar2, LHNLFKGFIGG);
        fVar9 = this.PECLHOCNPGF.magnitude;
        if ((0.0001f) <= (fVar9))
        {
            return;
        }
        if ((this.onDragFinished) == (null))
        {
            return;
        }
        this.onDragFinished.Invoke();
        return;
    }

    public void StopScroll()
    {
        this.OCGMMNLEKLN = false;
        this.DisableSpring();
        return;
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
        VStack_38 = new(0.0f, 0.0f, 0.0f);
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
        return;
    }
}