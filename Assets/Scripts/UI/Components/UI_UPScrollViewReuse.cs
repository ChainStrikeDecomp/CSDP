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

    public Bounds bounds
    {
        set
        {
            IHAELPJIHFN = value;
        }
    }

    public ESPRING_DIRECTION SpringDirection
    {
        get => DMAPNNJMKEC;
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

    public bool shouldMove
    {
        get
        {
            bool bVar1;
            int iVar2;
            int iVar3;
            UIPanel pUVar4;
            float fVar5;
            float fVar6;
            Vector3 VVar7;
            Vector4 VVar8;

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
                var auStack_60 = this.IHAELPJIHFN;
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
                iVar3 = (int)this.movement;
                if (((iVar3) == (0)) || ((iVar3) == (2)))
                {
                    VVar7 = Inlined.FUN_01526a48(auStack_60);
                    if (((VVar7.x) < ((VVar8.x) - (fVar6))) || VVar8.x + fVar6 < Inlined.FUN_01526b40(auStack_60).x)
                    {
                        return true;
                    }
                    iVar3 = (int)this.movement;
                    if (((iVar3) - (1U)) < (2))
                    {
                        VVar7 = Inlined.FUN_01526a48(auStack_60);
                        if (((VVar7.y) < ((VVar8.y) - (fVar5))) || VVar8.y + fVar5 < Inlined.FUN_01526b40(auStack_60).y)
                        {
                            return true;
                        }
                    }
                    if ((iVar3) == (3))
                    {
                        if ((this.customMovement.y) != (0.0f))
                        {
                            VVar7 = Inlined.FUN_01526a48(auStack_60);
                            if (((VVar7.y) < ((VVar8.y) - (fVar5))) || VVar8.y + fVar5 < Inlined.FUN_01526b40(auStack_60).y)
                            {
                                return true;
                            }
                        }
                    }
                    return false;
                }
                else
                {
                    if ((iVar3) != (3))
                    {
                        if (((iVar3) - (1U)) < (2))
                        {
                            VVar7 = Inlined.FUN_01526a48(auStack_60);
                            if (((VVar7.y) < ((VVar8.y) - (fVar5))) || VVar8.y + fVar5 < Inlined.FUN_01526b40(auStack_60).y)
                            {
                                return true;
                            }
                        }
                        if ((iVar3) == (3))
                        {
                            if ((this.customMovement.y) != (0.0f))
                            {
                                VVar7 = Inlined.FUN_01526a48(auStack_60);
                                if (((VVar7.y) < ((VVar8.y) - (fVar5))) || VVar8.y + fVar5 < Inlined.FUN_01526b40(auStack_60).y)
                                {
                                    return true;
                                }
                            }
                        }
                        return false;
                    }
                    if ((this.customMovement.x) != (0.0f))
                    {
                        VVar7 = Inlined.FUN_01526a48(auStack_60);
                        if (((VVar7.x) < ((VVar8.x) - (fVar6))) || VVar8.x + fVar6 < Inlined.FUN_01526b40(auStack_60).x)
                        {
                            return true;
                        }
                        iVar3 = (int)this.movement;
                        if (((iVar3) - (1U)) < (2))
                        {
                            VVar7 = Inlined.FUN_01526a48(auStack_60);
                            if (((VVar7.y) < ((VVar8.y) - (fVar5))) || VVar8.y + fVar5 < Inlined.FUN_01526b40(auStack_60).y)
                            {
                                return true;
                            }
                        }
                        if ((iVar3) == (3))
                        {
                            if ((this.customMovement.y) != (0.0f))
                            {
                                VVar7 = Inlined.FUN_01526a48(auStack_60);
                                if (((VVar7.y) < ((VVar8.y) - (fVar5))) || VVar8.y + fVar5 < Inlined.FUN_01526b40(auStack_60).y)
                                {
                                    return true;
                                }
                            }
                        }
                        return false;
                    }
                    if ((this.customMovement.y) != (0.0f))
                    {
                        VVar7 = Inlined.FUN_01526a48(auStack_60);
                        if (((VVar7.y) < ((VVar8.y) - (fVar5))) || VVar8.y + fVar5 < Inlined.FUN_01526b40(auStack_60).y)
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
        Vector3 JPAKNBMCIMI;
        int iVar1;
        Vector3 direction;
        bool LHNLFKGFIGG;
        bool bVar2;
        UIDrawCall.Clipping UVar3;
        bool uVar4;
        bool uVar5;
        Transform this_00;
        float pfVar7;
        UIScrollBar pUVar8;
        float fVar9;
        float fVar10;
        float fVar11;
        float fVar12;
        ulong uVar15;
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
        if ((this.showScrollBars) != (0))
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
        if (this.movement == Movement.Unrestricted || this.movement == Movement.Custom)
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
        pfVar7 = this.LAGJNKBEMFJ;
        VVar19.y = fVar10;
        VVar19.x = fVar12;
        VStack_80 = new(VVar19.x, VVar19.y, 0);
        direction.y = VStack_80.y;
        direction.x = VStack_80.x;
        direction.z = VStack_80.z;
        VVar19 = this_00.TransformDirection(direction);
        a.y = fVar17;
        a.x = fVar18;
        a.z = fVar11;
        b = VStack_80;
        VVar19 = a - b;
        JPAKNBMCIMI = this.PECLHOCNPGF;
        this.PECLHOCNPGF.x = VVar19.x;
        this.PECLHOCNPGF.y = VVar19.y;
        this.PECLHOCNPGF.z = VVar19.z;
        fVar10 = JPAKNBMCIMI.magnitude;
        if ((fVar10) <= (0.0001f))
        {
            pfVar7 = 0.0f;
            VVar19 = Vector3.zero;
            this.PECLHOCNPGF.x = VVar19.x;
            this.PECLHOCNPGF.y = VVar19.y;
            this.PECLHOCNPGF.z = VVar19.z;
            NGUIMath.SpringDampen(ref this.PECLHOCNPGF, 9.0f, fVar9);
            return;
        }
        fVar10 = NGUIMath.SpringLerp(pfVar7, 0.0f, 20.0f, fVar9);
        pfVar7 = fVar10;
        VVar19 = NGUIMath.SpringDampen(ref JPAKNBMCIMI, 9.0f, fVar9);
        // warning, not sure about fVar9 here.
        LFEIHHANEIF = new(9, fVar9, 20);
        this.MoveAbsolute(LFEIHHANEIF);
        if ((this.restrictWithinPanel) == (false))
        {
            fVar9 = JPAKNBMCIMI.magnitude;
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
            fVar9 = JPAKNBMCIMI.magnitude;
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
        iVar1 = (int)this.movement;
        bVar2 = true;
        if (((iVar1) == (0)) || ((iVar1) == (2)))
        {
            LHNLFKGFIGG = ((iVar1) - (1U)) < (2);
        }
        else
        {
            if ((iVar1) != (3))
            {
                bVar2 = false;
                LHNLFKGFIGG = ((iVar1) - (1U)) < (2);
            } 
            else
            {
                bVar2 = (this.customMovement.x) != (0.0);
                LHNLFKGFIGG = (this.customMovement.y) != (0.0);
            }
            
        }
        this.RestrictWithinBounds_1(false, bVar2, LHNLFKGFIGG);
        fVar9 = JPAKNBMCIMI.magnitude;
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

    public virtual void SetDragAmount(float LGMPNDOONNL, float OAFDACCHLCL, bool FFKGDECGMEO, bool MKJKDBIOMDG)
    {
        int iVar1;
        float fVar2;
        UIDrawCall.Clipping UVar3;
        Transform pTVar4;
        UIPanel this_00;
        double dVar5;
        float uVar7;
        float fVar9;
        float fVar13;
        float fVar14;
        float fVar15;
        float fVar16;
        float fVar17;
        Vector3 VVar18;
        Vector3 VVar19;
        Vector3 VVar20;
        Vector3 VVar21;
        Vector4 VVar22;
        Vector2 VVar23;
        Vector2 VVar24;
        Vector2 VVar25;
        Bounds BStack_90;
        Vector4 VVar21_00;
        Vector2 VVStack_78;

        this.DisableSpring();
        BStack_90 = this.IHAELPJIHFN;
        if (!(MKJKDBIOMDG))
        {
            VVar18 = Inlined.FUN_01526a48(BStack_90);
            VVar19 = Inlined.FUN_01526b40(BStack_90);
            if ((VVar18.x) == (VVar19.x))
            {
                return;
            }
            VVar18 = Inlined.FUN_01526a48(BStack_90);
            VVar19 = Inlined.FUN_01526b40(BStack_90);
            if ((VVar18.y) == (VVar19.y))
            {
                return;
            }
        }
        VVar22 = this.DIPAEFNKOJG.finalClipRegion;
        fVar15 = VVar22.w;
        fVar14 = VVar22.z;
        fVar9 = VVar22.y;
        fVar13 = VVar22.x;
        dVar5 = Inlined.FUN_00c00df0(fVar13, out var VStack_78);
        if ((0.0) <= (fVar13))
        {
            if ((dVar5) == (0.5))
            {
                fVar13 = 1.0f;
                fVar16 = VStack_78;
                if (((VStack_78) & (1U)) != (0))
                {
                    fVar16 = (VStack_78) + (fVar13);
                }
            }
            else
            {
                fVar16 = (fVar13) + (0.5f);
            }
        }
        else if (dVar5 == -0.5)
        {
            fVar13 = -(1.0f);
            fVar16 = VStack_78;
            if (((VStack_78) & (1U)) != (0))
            {
                fVar16 = (VStack_78) + (fVar13);
            }
        }
        else
        {
            fVar16 = (fVar13) + (-(0.5f));
        }
        dVar5 = Inlined.FUN_00c00df0(fVar9, out VStack_78);
        if ((0.0) <= (fVar9))
        {
            if ((dVar5) == (0.5))
            {
                fVar13 = 1.0f;
                fVar9 = VStack_78;
                if (((VStack_78) & (1U)) != (0))
                {
                    fVar9 = (VStack_78) + (fVar13);
                }
            }
            else
            {
                fVar9 = (fVar9) + (0.5f);
            }
        }
        else if (dVar5 == -0.5)
        {
            fVar13 = -(1.0f);
            fVar9 = VStack_78;
            if (((VStack_78) & (1U)) != (0))
            {
                fVar9 = (VStack_78) + (fVar13);
            }
        }
        else
        {
            fVar9 = (fVar9) + (-(0.5f));
        }
        dVar5 = Inlined.FUN_00c00df0(fVar14, out VStack_78);
        if ((0.0) <= (fVar14))
        {
            if ((dVar5) == (0.5))
            {
                fVar13 = 1.0f;
                fVar14 = VStack_78;
                if (((VStack_78) & (1U)) != (0))
                {
                    fVar14 = (VStack_78) + (fVar13);
                }
            }
            else
            {
                fVar14 = (fVar14) + (0.5f);
            }
        }
        else if (dVar5 == -0.5)
        {
            fVar13 = -(1.0f);
            fVar14 = VStack_78;
            if (((VStack_78) & (1U)) != (0))
            {
                fVar14 = (VStack_78) + (fVar13);
            }
        }
        else
        {
            fVar14 = (fVar14) + (-(0.5f));
        }
        dVar5 = Inlined.FUN_00c00df0(fVar15, out VStack_78);
        if ((0.0) <= (fVar15))
        {
            if ((dVar5) == (0.5))
            {
                fVar13 = 1.0f;
                fVar15 = VStack_78;
                if (((VStack_78) & (1U)) != (0))
                {
                    fVar15 = (VStack_78) + (fVar13);
                }
                uVar7 = fVar15;
            }
            else
            {
                uVar7 = (fVar15) + (0.5f);
            }
        }
        else if (dVar5 == -0.5)
        {
            fVar13 = -(1.0f);
            fVar15 = VStack_78;
            if (((VStack_78) & (1U)) != (0))
            {
                fVar15 = (VStack_78) + (fVar13);
            }
            uVar7 = fVar15;
        }
        else
        {
            uVar7 = (fVar15) + (-(0.5f));
        }
        fVar13 = (uVar7) * (0.5f);
        VVar18 = Inlined.FUN_01526a48(BStack_90);
        VVar19 = Inlined.FUN_01526b40(BStack_90);
        VVar20 = Inlined.FUN_01526a48(BStack_90);
        VVar21 = Inlined.FUN_01526b40(BStack_90);
        fVar17 = ((fVar14) * (0.5f)) + (VVar18.x);
        fVar15 = (VVar19.x) - ((fVar14) * (0.5f));
        fVar14 = (fVar13) + (VVar20.y);
        fVar13 = (VVar21.y) - (fVar13);
        UVar3 = this.DIPAEFNKOJG.clipping;
        if ((UVar3) == (UIDrawCall.Clipping.SoftClip))
        {
            VVar23 = this.DIPAEFNKOJG.clipSoftness;
            VVar24 = this.DIPAEFNKOJG.clipSoftness;
            VVar25 = this.DIPAEFNKOJG.clipSoftness;
            fVar17 = (fVar17) - (VVar23.y);
            fVar15 = (fVar15) + (VVar24.y);
            fVar14 = (fVar14) - (VVar25.x);
            VVar23 = this.DIPAEFNKOJG.clipSoftness;
            fVar13 = (fVar13) + (VVar23.x);
        }
        fVar15 = Mathf.Lerp(fVar17, fVar15, LGMPNDOONNL);
        fVar13 = Mathf.Lerp(fVar13, fVar14, OAFDACCHLCL);
        dVar5 = Inlined.FUN_00c00df0(fVar15, out VStack_78);
        if ((0.0) <= (fVar15))
        {
            if ((dVar5) == (0.5))
            {
                fVar14 = 1.0f;
                fVar15 = VStack_78;
                if (((VStack_78) & (1U)) != (0))
                {
                    fVar15 = (VStack_78) + (fVar14);
                }
            }
            else
            {
                fVar15 = (fVar15) + (0.5f);
            }
        }
        else if (dVar5 == -0.5)
        {
            fVar14 = -(1.0f);
            fVar15 = VStack_78;
            if (((VStack_78) & (1U)) != (0))
            {
                fVar15 = (VStack_78) + (fVar14);
            }
        }
        else
        {
            fVar15 = (fVar15) + (-(0.5f));
        }
        dVar5 = Inlined.FUN_00c00df0(fVar13, out VStack_78);
        if ((0.0) <= (fVar13))
        {
            fVar14 = 0.0f;
            if ((dVar5) == (0.5))
            {
                fVar14 = 1.0f;
                fVar13 = VStack_78;
                fVar14 = (fVar13) + (fVar14);
                fVar17 = fVar13;
                if (((VStack_78) & (1U)) != (0))
                {
                    fVar17 = fVar14;
                }
            }
            else
            {
                fVar13 = (fVar13) + (0.5f);
                fVar17 = fVar13;
            }
        }
        else
        {
            fVar14 = 0.0f;
            if ((dVar5) == (-(0.5)))
            {
                fVar14 = -(1.0f);
                fVar13 = VStack_78;
                fVar14 = (fVar13) + (fVar14);
                fVar17 = fVar13;
                if (((VStack_78) & (1U)) != (0))
                {
                    fVar17 = fVar14;
                }
            }
            else
            {
                fVar13 = (fVar13) + (-(0.5f));
                fVar17 = fVar13;
            }
        }
        if (!(FFKGDECGMEO))
        {
            pTVar4 = this.transform;
            VVar18 = pTVar4.localPosition;
            fVar14 = VVar18.y;
            fVar13 = VVar18.x;
            iVar1 = (int)this.movement;
            if (((iVar1) == (0)) || ((iVar1) == (2)))
            {
                fVar13 = ((fVar16) - (fVar15)) + (fVar13);
                if (((iVar1) - (1U)) < (2))
                {
                    fVar14 = ((fVar9) - (fVar17)) + (fVar14);
                }
                else if ((iVar1) == (3))
                {
                    if ((this.customMovement.y) != (0.0))
                    {
                        fVar14 = ((fVar9) - (fVar17)) + (fVar14);
                    }
                }
            }
            else
            {
                if ((iVar1) != (3))
                {
                    if (((iVar1) - (1U)) < (2))
                    {
                        fVar14 = ((fVar9) - (fVar17)) + (fVar14);
                    }
                    else if ((iVar1) == (3))
                    {
                        if ((this.customMovement.y) != (0.0))
                        {
                            fVar14 = ((fVar9) - (fVar17)) + (fVar14);
                        }
                    }
                }
                else
                {
                    if ((this.customMovement.x) != (0.0))
                    {
                        fVar13 = ((fVar16) - (fVar15)) + (fVar13);
                        if (((iVar1) - (1U)) < (2))
                        {
                            fVar14 = ((fVar9) - (fVar17)) + (fVar14);
                        }
                        else if ((iVar1) == (3))
                        {
                            if ((this.customMovement.y) != (0.0))
                            {
                                fVar14 = ((fVar9) - (fVar17)) + (fVar14);
                            }
                        }
                    }
                    else if ((this.customMovement.y) != (0.0))
                    {
                        fVar14 = ((fVar9) - (fVar17)) + (fVar14);
                    }
                }
            }
            pTVar4 = this.transform;
            VVar18.y = fVar14;
            VVar18.x = fVar13;
            pTVar4.localPosition = VVar18;
        }
        iVar1 = (int)this.movement;
        fVar2 = fVar15;
        if (((((iVar1) == (0)) || ((iVar1) == (2)))))
        {
            fVar16 = fVar2;
            if ((1) < ((iVar1) - (1U)))
            {
                if ((iVar1) != (3))
                {
                    VVar21_00 = this.DIPAEFNKOJG.baseClipRegion;
                    this_00 = this.DIPAEFNKOJG;
                    VVStack_78 = new Vector2((fVar16) - (VVar21_00.x), (fVar9) - (VVar21_00.y));
                    if ((this_00) != (null))
                    {
                        this_00.clipOffset = VVStack_78;
                        if (FFKGDECGMEO)
                        {
                            this.UpdateScrollbars(false);
                        }
                        return;
                    }
                    return;
                }
                fVar13 = this.customMovement.y;
                if ((fVar13) == (0.0))
                {
                    VVar21_00 = this.DIPAEFNKOJG.baseClipRegion;
                    this_00 = this.DIPAEFNKOJG;
                    VVStack_78 = new Vector2((fVar16) - (VVar21_00.x), (fVar9) - (VVar21_00.y));
                    if ((this_00) != (null))
                    {
                        this_00.clipOffset = VVStack_78;
                        if (FFKGDECGMEO)
                        {
                            this.UpdateScrollbars(false);
                        }
                        return;
                    }
                    return;
                }
            }
        }
        else if (iVar1 != 3)
        {
            fVar2 = fVar16;
            fVar16 = fVar2;
            if ((1) < ((iVar1) - (1U)))
            {
                if ((iVar1) != (3))
                {
                    VVar21_00 = this.DIPAEFNKOJG.baseClipRegion;
                    this_00 = this.DIPAEFNKOJG;
                    VVStack_78 = new Vector2((fVar16) - (VVar21_00.x), (fVar9) - (VVar21_00.y));
                    if ((this_00) != (null))
                    {
                        this_00.clipOffset = VVStack_78;
                        if (FFKGDECGMEO)
                        {
                            this.UpdateScrollbars(false);
                        }
                        return;
                    }
                    return;
                }
                fVar13 = this.customMovement.y;
                if ((fVar13) == (0.0))
                {
                    VVar21_00 = this.DIPAEFNKOJG.baseClipRegion;
                    this_00 = this.DIPAEFNKOJG;
                    VVStack_78 = new Vector2((fVar16) - (VVar21_00.x), (fVar9) - (VVar21_00.y));
                    if ((this_00) != (null))
                    {
                        this_00.clipOffset = VVStack_78;
                        if (FFKGDECGMEO)
                        {
                            this.UpdateScrollbars(false);
                        }
                        return;
                    }
                    return;
                }
            }
        }
        else if (this.customMovement.x != 0)
        {
            fVar13 = this.customMovement.x;
            fVar2 = fVar15;
            fVar16 = fVar2;
            if ((1) < ((iVar1) - (1U)))
            {
                if ((iVar1) != (3))
                {
                    VVar21_00 = this.DIPAEFNKOJG.baseClipRegion;
                    this_00 = this.DIPAEFNKOJG;
                    VVStack_78 = new Vector2((fVar16) - (VVar21_00.x), (fVar9) - (VVar21_00.y));
                    if ((this_00) != (null))
                    {
                        this_00.clipOffset = VVStack_78;
                        if (FFKGDECGMEO)
                        {
                            this.UpdateScrollbars(false);
                        }
                        return;
                    }
                    return;
                }
                fVar13 = this.customMovement.y;
                if ((fVar13) == (0.0))
                {
                    VVar21_00 = this.DIPAEFNKOJG.baseClipRegion;
                    this_00 = this.DIPAEFNKOJG;
                    VVStack_78 = new Vector2((fVar16) - (VVar21_00.x), (fVar9) - (VVar21_00.y));
                    if ((this_00) != (null))
                    {
                        this_00.clipOffset = VVStack_78;
                        if (FFKGDECGMEO)
                        {
                            this.UpdateScrollbars(false);
                        }
                        return;
                    }
                    return;
                }
            }
        }
        else
        {
            fVar13 = this.customMovement.y;
            if ((fVar13) == (0.0))
            {
                VVar21_00 = this.DIPAEFNKOJG.baseClipRegion;
                this_00 = this.DIPAEFNKOJG;
                VVStack_78 = new Vector2((fVar16) - (VVar21_00.x), (fVar9) - (VVar21_00.y));
                if ((this_00) != (null))
                {
                    this_00.clipOffset = VVStack_78;
                    if (FFKGDECGMEO)
                    {
                        this.UpdateScrollbars(false);
                    }
                    return;
                }
                return;
            }
        }
        fVar9 = fVar17;
        VVar21_00 = this.DIPAEFNKOJG.baseClipRegion;
        this_00 = this.DIPAEFNKOJG;
        VVStack_78 = new Vector2((fVar16) - (VVar21_00.x), (fVar9) - (VVar21_00.y));
        if ((this_00) != (null))
        {
            this_00.clipOffset = VVStack_78;
            if (FFKGDECGMEO)
            {
                this.UpdateScrollbars(false);
            }
            return;
        }
        return;
    }


    public void UpdateScrollbars(bool PDLDAMCLDOM)
    {
        bool bVar1;
        bool bVar2;
        UIDrawCall.Clipping UVar3;
        UIPanel x;
        UIScrollBar pUVar4;
        float fVar5;
        float fVar6;
        float fVar7;
        float fVar8;
        float fVar10;
        float fVar11;
        Vector4 VVar12;
        Vector3 v;
        Vector3 v_00;
        Vector2 VVar13;
        Vector2 VVar14;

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
                bVar2 = this.shouldMove;
                this.OCGMMNLEKLN = bVar2;
            }
            var uStack_90 = this.IHAELPJIHFN;
            v = Inlined.FUN_01526a48(uStack_90);
            VVar13 = new(v.x, v.y);
            fVar8 = VVar13.y;
            v_00 = Inlined.FUN_01526b40(uStack_90);
            VVar14 = new(v_00.x, v_00.y);
            fVar10 = VVar14.y;
            fVar11 = VVar14.x;
            pUVar4 = this.horizontalScrollBar;
            bVar1 = pUVar4 != null;
            fVar6 = VVar14.y;
            fVar5 = VVar14.x;
            if (((VVar13.x) < (fVar11)) && (bVar1))
            {
                VVar12 = this.DIPAEFNKOJG.finalClipRegion;
                v_00.z = (v_00.z) * (0.5f);
                UVar3 = this.DIPAEFNKOJG.clipping;
                if ((UVar3) == (UIDrawCall.Clipping.SoftClip))
                {
                    VVar14 = this.DIPAEFNKOJG.clipSoftness;
                    v_00.z = (v_00.z) - (VVar14.x);
                }
                fVar6 = Inlined.FUN_01526a48(uStack_90).x;
                fVar7 = Inlined.FUN_01526b40(uStack_90).x;
                fVar11 = (fVar11) - (VVar13.x);
                fVar6 = Mathf.Clamp01((((fVar5) - (v_00.z)) - (fVar6)) / (fVar11));
                fVar11 = Mathf.Clamp01((((fVar7) - (v_00.z)) - (fVar5)) / (fVar11));
                fVar11 = (fVar6) + (fVar11);
                this.ODONIECGEFK = true;
                this.horizontalScrollBar.barSize = (1.0f) - (fVar11);
                fVar6 = (fVar6) / (fVar11);
                v_00.z = fVar6;
                if ((fVar11) <= (0.001f))
                {
                    v_00.z = 0.0f;
                }
                this.horizontalScrollBar.value = v_00.z;
                this.ODONIECGEFK = false;
            }
            pUVar4 = this.verticalScrollBar;
            bVar1 = pUVar4 != null;
            if (((fVar8) < (fVar10)) && (bVar1))
            {
                VVar12 = this.DIPAEFNKOJG.finalClipRegion;
                var fVar13 = (VVar12.w) * (0.5f);
                UVar3 = this.DIPAEFNKOJG.clipping;
                if ((UVar3) == (UIDrawCall.Clipping.SoftClip))
                {
                    VVar14 = this.DIPAEFNKOJG.clipSoftness;
                    fVar13 = (fVar13) - (VVar14.y);
                }
                fVar11 = Mathf.Clamp01((((fVar6) - (fVar13)) - (fVar8)) / ((fVar10) - (fVar8)));
                fVar8 = Mathf.Clamp01((((fVar10) - (fVar13)) - (fVar6)) / ((fVar10) - (fVar8)));
                fVar8 = (fVar11) + (fVar8);
                this.ODONIECGEFK = true;
                this.verticalScrollBar.barSize = (1.0f) - (fVar8);
                fVar10 = 0.0f;
                if ((0.001) < (fVar8))
                {
                    fVar10 = (1.0f) - ((fVar11) / (fVar8));
                }
                this.verticalScrollBar.value = fVar10;
                this.ODONIECGEFK = false;
            }
        }
        return;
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

    public void MoveAbsolute(Vector3 LFEIHHANEIF)
    {
        Transform this_00;
        Vector3 VVar10;

        VVar10 = this.LCCDGAHOAKI.InverseTransformPoint(LFEIHHANEIF);
        this_00 = this.LCCDGAHOAKI;
        var VVar5 = Vector3.zero;
        VVar5 = this_00.InverseTransformPoint(VVar5);
        VVar10 = VVar10 - VVar5;
        this.MoveRelative(VVar10);
        return;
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

        var local_90 = this.IHAELPJIHFN;
        pUVar1 = this.DIPAEFNKOJG;
        VVar12 = Inlined.FUN_01526a48(local_90);
        VVar14 = VVar12;
        VVar12 = Inlined.FUN_01526b40(local_90);
        Vector2 VVar14_0 = VVar12;
        local_a0 = pUVar1.CalculateConstrainOffset(VVar14, VVar14_0);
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
        dVar5 = Inlined.FUN_00c00df0(fVar2, out var local_78);
        if ((0.0) <= (fVar2))
        {
            if ((dVar5) == (0.5f))
            {
                fVar2 = (local_78) + (1.0f);
                fVar11 = local_78;
                if (((local_78) & (1U)) != (0))
                {
                    fVar11 = fVar2;
                }
            }
            else
            {
                fVar11 = (fVar2) + (0.5f);
            }
        }
        else if (dVar5 == -0.5f)
        {
            fVar2 = (local_78) + (-(1.0f));
            fVar11 = local_78;
            if (((local_78) & (1U)) != (0))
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
            if ((dVar5) != (0.5f))
            {
                fVar6 = (fVar6) + (0.5f);
                if ((this.DIPAEFNKOJG) != (null))
                {
                    KPABBBGBLAP = this.DIPAEFNKOJG.gameObject;
                    VVar13.y = fVar6;
                    VVar13.x = fVar11;
                    SpringPanel.Begin(KPABBBGBLAP, VVar13, 13.0f);
                    return true;
                }
                return false;
            }
            fVar2 = (local_78) + (1.0f);
        }
        else
        {
            if ((dVar5) != (-(0.5)))
            {
                fVar6 = (fVar6) + (-(0.5f));
                if ((this.DIPAEFNKOJG) != (null))
                {
                    KPABBBGBLAP = this.DIPAEFNKOJG.gameObject;
                    VVar13.y = fVar6;
                    VVar13.x = fVar11;
                    SpringPanel.Begin(KPABBBGBLAP, VVar13, 13.0f);
                    return true;
                }
                return false;
            }
            fVar2 = (local_78) + (-(1.0f));
        }
        fVar6 = local_78;
        if (((local_78) & (1U)) != (0))
        {
            fVar6 = fVar2;
        }
        if ((this.DIPAEFNKOJG) != (null))
        {
            KPABBBGBLAP = this.DIPAEFNKOJG.gameObject;
            VVar13.y = fVar6;
            VVar13.x = fVar11;
            SpringPanel.Begin(KPABBBGBLAP, VVar13, 13.0f);
            return true;
        }
        return false;
    }

    public void MoveRelative(Vector3 FKBKDOOOEKO)
    {
        bool bVar1;
        Transform pTVar2;
        Vector3 VVar5;
        Vector2 LNENGBAHBKI;

        pTVar2 = this.LCCDGAHOAKI;
        bVar1 = pTVar2 == null;
        if (bVar1)
        {
            return;
        }
        pTVar2 = this.LCCDGAHOAKI;
        VVar5 = pTVar2.localPosition;
        VVar5 = VVar5 + FKBKDOOOEKO;
        pTVar2.localPosition = VVar5;
        var VVar4 = this.DIPAEFNKOJG.clipOffset;
        LNENGBAHBKI.y = (VVar4.y) - (FKBKDOOOEKO.y);
        LNENGBAHBKI.x = (VVar4.x) - (FKBKDOOOEKO.x);
        this.DIPAEFNKOJG.clipOffset = LNENGBAHBKI;
        this.UpdateScrollbars(false);
        return;
    }

    public bool RestrictWithinBounds(bool JLMMMHHICGJ)
    {
        bool bVar1;
        bVar1 = this.RestrictWithinBounds_1(JLMMMHHICGJ, true, true);
        return bVar1;
    }
}