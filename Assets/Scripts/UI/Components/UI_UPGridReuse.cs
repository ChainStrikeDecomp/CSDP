using System;
using Unity.VisualScripting;
using UnityEngine;

public class UI_UPGridReuse : UIWidgetContainer
{
    private GameObject[] _MMFJPGOGPLK_k__BackingField;
    private int _MIIEGNKFAPI_k__BackingField;
    [SerializeField]
    private GameObject mGoSlotOriginal;
    [SerializeField]
    private int mSlotWidth;
    [SerializeField]
    private int mSlotHeight;
    private int HFHJEAOLPEI;
    private float NBPEGKOMMNJ;
    private int OLIDKNFHOHB;
    private UI_UPScrollViewReuse IHNKHGMGELB;
    private float CJJIENBHICE;
    private Vector3 DKEMBINCAOI;
    private Vector3 EMHADDECMOP;
    private int EKDPHJPGOBO;
    private Action<GameObject, int> PKINHMNHLFO;
    private bool JOCCANJCNON;

    public GameObject[] Slots
    {
        get
        {
            return this._MMFJPGOGPLK_k__BackingField;
        }

        set
        {
            this._MMFJPGOGPLK_k__BackingField = value;
        }
    }

    public int SlotHeight
    {
        get
        {
            return this.mSlotHeight;
        }

    }

    public int mShowItem
    {
        get
        {
            return this._MIIEGNKFAPI_k__BackingField;
        }

        set
        {
            this._MIIEGNKFAPI_k__BackingField = value;
        }
    }

    public void UpdateSlotDatas(int NFCBLLCLGHM)
    {
        int iVar1;
        int IKNPJEDDCOB;

        iVar1 = this.HFHJEAOLPEI;
        this.EKDPHJPGOBO = NFCBLLCLGHM;
        IKNPJEDDCOB = 0;
        if ((iVar1) != (0))
        {
            IKNPJEDDCOB = (NFCBLLCLGHM) / (iVar1);
        }
        if ((NFCBLLCLGHM) != ((IKNPJEDDCOB) * (iVar1)))
        {
            IKNPJEDDCOB = (IKNPJEDDCOB) + (1);
        }
        this.UpdateBounds(IKNPJEDDCOB);
        this.Repostion();
        this.Validate(false, true);
        return;
    }


    public void Update()
    {
        UI_UPScrollViewReuse.Movement iVar1;
        int iVar2;
        int iVar3;
        bool bVar4;
        Transform pTVar5;
        UI_UPScrollViewReuse pUVar6;
        int iVar7;
        float fVar8;
        float fVar9;
        float fVar10;
        float fVar11;
        Vector3 VVar12;

        pUVar6 = this.IHNKHGMGELB;
        bVar4 = pUVar6 == null;
        if (bVar4)
        {
            return;
        }
        iVar1 = this.IHNKHGMGELB.movement;
        if ((iVar1) == UI_UPScrollViewReuse.Movement.Horizontal)
        {
            pTVar5 = this.IHNKHGMGELB.transform;
            VVar12 = pTVar5.localPosition;
            fVar9 = VVar12.x;
            fVar8 = this.CJJIENBHICE;
            if ((fVar9) != (fVar8))
            {
                if (((this.IHNKHGMGELB.disableDragIfFits) == (false)) && ((this.EKDPHJPGOBO) < (this.OLIDKNFHOHB)))
                {
                    pTVar5 = this.IHNKHGMGELB.transform;
                    if ((pTVar5) != (null))
                    {
                        VVar12 = pTVar5.localPosition;
                        this.CJJIENBHICE = VVar12.x;
                        return;
                    }
                }
                fVar11 = this.CJJIENBHICE;
                fVar8 = fVar11;
                if ((fVar11) <= (fVar9))
                {
                    fVar8 = fVar9;
                    fVar9 = fVar11;
                }
                this.Validate(true, (this.mSlotWidth) < ((fVar8) - (fVar9)));
                pTVar5 = this.IHNKHGMGELB.transform;
                VVar12 = pTVar5.localPosition;
                this.CJJIENBHICE = VVar12.x;
            }
        }
        else
        {
            if ((iVar1) != UI_UPScrollViewReuse.Movement.Vertical)
            {
                if ((this.JOCCANJCNON) == (false))
                {
                    pUVar6 = this.IHNKHGMGELB;
                    bVar4 = pUVar6 != null;
                    if (bVar4)
                    {
                        pUVar6 = this.IHNKHGMGELB;
                        pUVar6.SetDragAmount(0, 0, false, false);
                        this.JOCCANJCNON = true;
                    }
                }
                return;
            }
            pTVar5 = this.IHNKHGMGELB.transform;
            VVar12 = pTVar5.localPosition;
            fVar11 = VVar12.z;
            fVar9 = VVar12.y;
            fVar8 = this.CJJIENBHICE;
            if ((fVar9) == (fVar8))
            {
                if ((this.JOCCANJCNON) == (false))
                {
                    pUVar6 = this.IHNKHGMGELB;
                    bVar4 = pUVar6 != null;
                    if (bVar4)
                    {
                        pUVar6 = this.IHNKHGMGELB;
                        pUVar6.SetDragAmount(0, 0, false, false);
                        this.JOCCANJCNON = true;
                    }
                }
                return;
            }
            var iVar1_1 = this.EKDPHJPGOBO;
            if ((this.IHNKHGMGELB.disableDragIfFits) == (false))
            {
                iVar7 = this.HFHJEAOLPEI;
                fVar10 = fVar9;
                if ((iVar1_1) < ((iVar7) * (this.OLIDKNFHOHB)))
                {
                    pTVar5 = this.IHNKHGMGELB.transform;
                    VVar12 = pTVar5.localPosition;
                    this.CJJIENBHICE = VVar12.y;
                    return;
                }
            }
            else
            {
                iVar7 = this.HFHJEAOLPEI;
            }
            iVar2 = this.mSlotHeight;
            pTVar5 = this.IHNKHGMGELB.transform;
            VVar12 = pTVar5.localPosition;
            iVar3 = 0;
            if ((iVar7) != (0))
            {
                iVar3 = (iVar1_1) / (iVar7);
            }
            fVar11 = (iVar3) * (iVar2);
            fVar8 = (VVar12.y) - (this.DKEMBINCAOI.y);
            fVar10 = VVar12.y;
            if ((fVar11) < (fVar8))
            {
                pTVar5 = this.IHNKHGMGELB.transform;
                VVar12 = pTVar5.localPosition;
                this.CJJIENBHICE = VVar12.y;
                return;
            }
            fVar11 = this.CJJIENBHICE;
            fVar8 = fVar11;
            if ((fVar11) <= (fVar9))
            {
                fVar8 = fVar9;
                fVar9 = fVar11;
            }
            this.Validate(true, (this.mSlotHeight) < ((fVar8) - (fVar9)));
            pTVar5 = this.IHNKHGMGELB.transform;
            VVar12 = pTVar5.localPosition;
            this.CJJIENBHICE = VVar12.y;
        }
        if ((this.JOCCANJCNON) == (false))
        {
            pUVar6 = this.IHNKHGMGELB;
            bVar4 = pUVar6 != null;
            if (bVar4)
            {
                pUVar6 = this.IHNKHGMGELB;
                pUVar6.SetDragAmount(0, 0, false, false);
                this.JOCCANJCNON = true;
            }
        }
        return;
    }

    public void Validate(bool EAKNDHIKDOK, bool BDMCBKEFLGF)
    {
        if ((this.IHNKHGMGELB.movement) == UI_UPScrollViewReuse.Movement.Vertical)
        {
            this.UpdateListVertical(EAKNDHIKDOK, BDMCBKEFLGF);
            return;
        }
        this.UpdateListHorizontal(EAKNDHIKDOK, BDMCBKEFLGF);
        return;
    }

    public void Start() => SetFirstPosition();

    public void SetFirstPosition()
    {
        bool bVar1;
        UI_UPScrollViewReuse pUVar2;

        if ((this.JOCCANJCNON) == (false))
        {
            pUVar2 = this.IHNKHGMGELB;
            bVar1 = pUVar2 != null;
            if (bVar1)
            {
                pUVar2 = this.IHNKHGMGELB;
                pUVar2.SetDragAmount(0, 0, false, false);
                this.JOCCANJCNON = true;
            }
        }
        return;
    }

    public void OnEnable() => SetFirstPosition();

    public void UpdateBounds(int IKNPJEDDCOB)
    {
        UI_UPScrollViewReuse.Movement iVar1;
        int iVar2;
        bool bVar3;
        GameObject KPABBBGBLAP;
        Transform pTVar4;
        Bounds LNENGBAHBKI;
        UI_UPScrollViewReuse pUVar5;
        float fVar8;
        Vector3 VVar9;
        Vector3 VVar10;
        Vector3 VVar11;
        Vector3 VVar12;
        Bounds local_100;
        Bounds local_e0;
        Bounds local_c0;
        Vector3 local_a0;
        Bounds local_90;
        Bounds local_78;

        local_78 = new();
        local_90 = new();
        pUVar5 = this.IHNKHGMGELB;
        bVar3 = pUVar5 == null;
        if (bVar3)
        {
            KPABBBGBLAP = this.gameObject;
            pUVar5 = NGUITools.FindInParents<UI_UPScrollViewReuse>(KPABBBGBLAP);
            this.IHNKHGMGELB = pUVar5;
        }
        else
        {
            pUVar5 = this.IHNKHGMGELB;
        }
        bVar3 = pUVar5 != null;
        if (bVar3)
        {
            pTVar4 = this.transform;
            bVar3 = pTVar4 != null;
            if (bVar3)
            {
                iVar1 = this.IHNKHGMGELB.movement;
                pTVar4 = this.transform;
                VVar9 = pTVar4.localPosition;
                iVar2 = this.mSlotWidth;
                if ((iVar1) == UI_UPScrollViewReuse.Movement.Vertical)
                {
                    pTVar4 = this.transform;
                    VVar10 = pTVar4.localPosition;
                    fVar8 = this.NBPEGKOMMNJ;
                    pTVar4 = this.transform;
                    VVar11 = pTVar4.localPosition;
                    VVar12 = Vector3.zero;
                    Inlined.FUN_015266ac((VVar9.x) + ((iVar2) * (-(0.5f))), (VVar10.y) + (fVar8), VVar11.z, VVar12.x, VVar12.y, VVar12.z, ref local_78);
                    pTVar4 = this.transform;
                    VVar10 = pTVar4.localPosition;
                    local_a0 = new(((this.HFHJEAOLPEI) * (this.mSlotWidth)) + ((this.mSlotWidth) * (-(0.5f))), (this.NBPEGKOMMNJ) + (-((IKNPJEDDCOB) * (this.mSlotHeight))), 0.0f);
                    VVar9.z = local_a0.z;
                    VVar9.x = local_a0.x;
                    VVar9.y = local_a0.y;
                    VVar9 = VVar10 + VVar9;
                    Inlined.FUN_01526e80(VVar9.x, VVar9.y, VVar9.z, ref local_78);
                    pUVar5 = this.IHNKHGMGELB;
                    local_c0 = local_78;
                    local_e0 = local_78;
                    LNENGBAHBKI = local_e0;
                }
                else
                {
                    pTVar4 = this.transform;
                    VVar10 = pTVar4.localPosition;
                    pTVar4 = this.transform;
                    VVar11 = pTVar4.localPosition;
                    VVar12 = Vector3.one;
                    Inlined.FUN_015266ac((VVar9.x) + ((iVar2) * (IKNPJEDDCOB)), -(VVar10.y), VVar11.z, VVar12.x, VVar12.y, VVar12.z, ref local_90);
                    pTVar4 = this.transform;
                    VVar9 = pTVar4.localPosition;
                    Inlined.FUN_01526e80(VVar9.x, VVar9.y, VVar9.z, ref local_90);
                    pUVar5 = this.IHNKHGMGELB;
                    local_c0 = local_90;
                    local_100 = local_90;
                    LNENGBAHBKI = local_100;
                }
                pUVar5.bounds = LNENGBAHBKI;
                pUVar5 = this.IHNKHGMGELB;
                pUVar5.UpdateScrollbars(true);
                this.IHNKHGMGELB.RestrictWithinBounds(true);
            }
        }
        return;
    }

    public void Repostion()
    {
        UI_UPScrollViewReuse.Movement iVar1;
        int iVar2;
        Transform this_00;
        UIPanel pUVar3;
        UI_UPScrollViewReuse pUVar4;
        float fVar5;
        Vector3 VVar6;

        pUVar4 = this.IHNKHGMGELB;
        iVar1 = pUVar4.movement;
        this_00 = pUVar4.transform;
        VVar6 = this_00.localPosition;
        this.EMHADDECMOP.x = VVar6.x;
        this.EMHADDECMOP.y = VVar6.y;
        this.EMHADDECMOP.z = VVar6.z;
        if ((iVar1) == UI_UPScrollViewReuse.Movement.Vertical)
        {
            pUVar4 = this.IHNKHGMGELB;
            this.EMHADDECMOP.y = (VVar6.y) - (this.mSlotHeight);
            pUVar3 = pUVar4.panel;
            fVar5 = pUVar3.height;
            iVar2 = this.mSlotHeight;
        }
        else
        {
            pUVar4 = this.IHNKHGMGELB;
            this.EMHADDECMOP.x = (VVar6.x) + (this.mSlotWidth);
            pUVar3 = pUVar4.panel;
            fVar5 = pUVar3.width;
            iVar2 = this.mSlotWidth;
        }
        iVar2 = Mathf.CeilToInt((fVar5) / ((float)iVar2));
        this._MIIEGNKFAPI_k__BackingField = iVar2;
        this.OLIDKNFHOHB = (iVar2) + (2);
        return;
    }

    public void SetPosition(int FGNBLEPEEJI, bool BLPHCCJFKGE)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        Vector3 value;
        bool bVar5;
        UIPanel pUVar6;
        Transform pTVar7;
        SpringPanel x;
        GameObject KPABBBGBLAP;
        UI_UPScrollViewReuse this_00;
        float fVar11;
        float fVar13;
        float fVar14;
        float fVar15;
        Vector2 VVar16;
        Vector3 VVar17;
        Vector3 VStack_70;
        Vector2 VStack_38;

        if ((this.IHNKHGMGELB.movement) == UI_UPScrollViewReuse.Movement.Vertical)
        {
            iVar1 = this.mSlotHeight;
            iVar2 = this.HFHJEAOLPEI;
            fVar13 = this.DKEMBINCAOI.y;
            iVar3 = 0;
            if ((iVar2) != (0))
            {
                iVar3 = (this.EKDPHJPGOBO) / (iVar2);
            }
            iVar3 = ((iVar3) * (iVar2)) - (((this.OLIDKNFHOHB) + (-(2))) * (iVar2));
            if ((FGNBLEPEEJI) <= (iVar3))
            {
                iVar3 = FGNBLEPEEJI;
            }
            iVar4 = 0;
            if ((iVar2) != (0))
            {
                iVar4 = (iVar3) / (iVar2);
            }
            pUVar6 = this.IHNKHGMGELB.panel;
            fVar15 = (iVar4) * (iVar1);
            VVar16 = pUVar6.clipSoftness;
            fVar11 = VVar16.y;
            fVar13 = (fVar13) + (fVar15);
            pTVar7 = this.IHNKHGMGELB.transform;
            VVar17 = pTVar7.localPosition;
            fVar14 = (fVar13) - (fVar11);
            if ((fVar14) <= (VVar17.y))
            {
                pTVar7 = this.IHNKHGMGELB.transform;
                VVar17 = pTVar7.localPosition;
                if ((VVar17.y) <= ((fVar13) + (fVar11)))
                {
                    return;
                }
                fVar15 = (fVar15) - (fVar11);
            }
            else
            {
                fVar15 = (fVar11) + (fVar15);
                fVar14 = (fVar13) + (fVar11);
            }
            this_00 = this.IHNKHGMGELB;
            if (BLPHCCJFKGE)
            {
                x = this_00.GetComponent<SpringPanel>();
                bVar5 = x == null;
                if (bVar5)
                {
                    fVar13 = 13.0f;
                }
                else
                {
                    fVar13 = x.strength;
                }
                if ((this.IHNKHGMGELB) != (null))
                {
                    KPABBBGBLAP = this.IHNKHGMGELB.gameObject;
                    VStack_70 = new(0.0f, fVar14, 0.0f);
                    VVar17.z = VStack_70.z;
                    VVar17.x = VStack_70.x;
                    VVar17.y = VStack_70.y;
                    SpringPanel.Begin(KPABBBGBLAP, VVar17, fVar13);
                    return;
                }
            }
            pUVar6 = this_00.panel;
            VStack_38 = new(0.0f, -(fVar15));
            pUVar6.clipOffset = VStack_38;
            pTVar7 = this.IHNKHGMGELB.transform;
            fVar15 = (fVar15) + (this.DKEMBINCAOI.y);
            fVar13 = 0.0f;
        }
        else
        {
            iVar1 = ((this.EKDPHJPGOBO) + (1)) - (this.OLIDKNFHOHB);
            if ((FGNBLEPEEJI) <= (iVar1))
            {
                iVar1 = FGNBLEPEEJI;
            }
            fVar13 = (iVar1) * (this.mSlotWidth);
            pUVar6 = this.IHNKHGMGELB.panel;
            VStack_38 = new(fVar13, 0.0f);
            pUVar6.clipOffset = VStack_38;
            pTVar7 = this.IHNKHGMGELB.transform;
            fVar13 = -(fVar13);
            fVar15 = 0.0f;
        }
        VStack_70 = new(fVar13, fVar15, 0.0f);
        if ((pTVar7) != (null))
        {
            value.z = VStack_70.z;
            value.x = VStack_70.x;
            value.y = VStack_70.y;
            pTVar7.localPosition = value;
            this.UpdateSlotDatas(this.EKDPHJPGOBO);
            return;
        }
    }

    public void StopDrag()
    {
        this.IHNKHGMGELB.StopScroll();
        return;
    }

    public bool IsDragging()
    {
        bool bVar1;
        bVar1 = this.IHNKHGMGELB.isDragging;
        return bVar1;
    }

    public void UpdateListVertical(bool EAKNDHIKDOK, bool BDMCBKEFLGF)
    {
        int iVar1;
        int uVar2;
        bool bVar3;
        int iVar4;
        int iVar5;
        UIPanel pUVar6;
        Vector3[] lVar7;
        Transform pTVar8;
        GameObject pGVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        GameObject[] pGVar13;
        GameObject pGVar14;
        int uVar15;
        int iVar16;
        float fVar20;
        float fVar21;
        Vector3 VVar22;
        Vector2 local_88;

        if (BDMCBKEFLGF)
        {
            uVar15 = 0;
            while (true)
            {
                if ((this._MMFJPGOGPLK_k__BackingField.Length) <= (uVar15))
                {
                    break;
                }
                pGVar13 = this._MMFJPGOGPLK_k__BackingField;
                pGVar14 = pGVar13[uVar15].gameObject;
                UtilityClass.SetActiveSafe(pGVar14, false);
                uVar15 = (uVar15) + (1);
            }
        }
        pUVar6 = this.IHNKHGMGELB.panel;
        lVar7 = pUVar6.localCorners;
        fVar20 = lVar7[2].y;
        pTVar8 = this.transform;
        VVar22 = pTVar8.localPosition;
        fVar20 = (VVar22.y) - (fVar20);
        if ((BDMCBKEFLGF) && (!(EAKNDHIKDOK)))
        {
            this.IHNKHGMGELB.StopScroll();
            if (((fVar20) != (0.0)) && ((this._MMFJPGOGPLK_k__BackingField.Length) < (this.OLIDKNFHOHB)))
            {
                pUVar6 = this.IHNKHGMGELB.panel;
                local_88 = pUVar6.clipOffset;
                fVar20 = 0.0f;
                Inlined.FUN_031e8a3c(0, 0, ref local_88);
            }
        }
        fVar20 = Mathf.Max(fVar20, 0.0f);
        iVar4 = Mathf.FloorToInt((fVar20) / ((float)this.mSlotHeight));
        iVar10 = this.HFHJEAOLPEI;
        iVar12 = this.OLIDKNFHOHB;
        iVar5 = 0;
        if ((iVar10) != (0))
        {
            iVar5 = (this.EKDPHJPGOBO) / (iVar10);
        }
        if ((this.EKDPHJPGOBO) != ((iVar5) * (iVar10)))
        {
            iVar5 = (iVar5) + (1);
        }
        iVar5 = Mathf.Min(iVar5, (iVar12) + (iVar4));
        iVar10 = this.OLIDKNFHOHB;
        iVar12 = this.mSlotHeight;
        if ((iVar10) < (0))
        {
            uVar15 = 0;
        }
        else
        {
            iVar16 = 0;
            if ((iVar10) != (0))
            {
                iVar16 = (iVar4) / (iVar10);
            }
            uVar15 = (this.HFHJEAOLPEI) * ((iVar4) - ((iVar16) * (iVar10)));
        }
        if ((iVar4) < ((iVar10) + (iVar4)))
        {
            iVar11 = this.HFHJEAOLPEI;
            fVar20 = (iVar12) - ((iVar12) * (iVar4));
            fVar21 = (fVar20) - ((iVar12) + ((iVar10) * (iVar12)));
            iVar12 = iVar4;
            do
            {
                if ((0) < (iVar11))
                {
                    iVar16 = 0;
                    do
                    {
                        iVar1 = (iVar16) + ((iVar12) * (iVar11));
                        uVar2 = uVar15;
                        if ((iVar1) < (this.EKDPHJPGOBO))
                        {
                            pGVar13 = this._MMFJPGOGPLK_k__BackingField;
                            pGVar14 = pGVar13[uVar15];
                            if ((iVar12) < (iVar5))
                            {
                                pGVar9 = pGVar14.gameObject;
                                bVar3 = pGVar9.activeSelf;
                                if (bVar3)
                                {
                                    if ((iVar12) == (iVar4))
                                    {
                                        pTVar8 = pGVar14.transform;
                                        VVar22 = pTVar8.localPosition;
                                        if ((VVar22.y) == (fVar21))
                                        {
                                            pGVar9 = pGVar14.gameObject;
                                            UtilityClass.SetActiveSafe(pGVar9, true);
                                            this.PKINHMNHLFO.Invoke(pGVar14, iVar1);
                                            goto _next;
                                        }
                                    }
                                    if ((iVar12) == ((iVar5) + (-(1))))
                                    {
                                        pTVar8 = pGVar14.transform;
                                        VVar22 = pTVar8.localPosition;
                                        if ((VVar22.y) == (fVar20))
                                        {
                                            pGVar9 = pGVar14.gameObject;
                                            UtilityClass.SetActiveSafe(pGVar9, true);
                                            this.PKINHMNHLFO.Invoke(pGVar14, iVar1);
                                            goto _next;
                                        }
                                    }
                                }
                                else
                                {
                                    pGVar9 = pGVar14.gameObject;
                                    UtilityClass.SetActiveSafe(pGVar9, true);
                                    this.PKINHMNHLFO.Invoke(pGVar14, iVar1);
                                }
                            _next:
                                pTVar8 = pGVar14.transform;
                                VVar22 = pTVar8.localPosition;
                                iVar10 = this.mSlotWidth;
                                iVar1 = this.mSlotHeight;
                                pTVar8 = pGVar14.transform;
                                VVar22.y = (iVar1) * (-(iVar12));
                                VVar22.x = (iVar10) * (iVar16);
                                pTVar8.localPosition = VVar22;
                            }
                            else
                            {
                                pTVar8 = pGVar14.transform;
                                pTVar8.localPosition = this.EMHADDECMOP;
                                if ((fVar21) <= (iVar1))
                                {
                                    pGVar9 = pGVar14.gameObject;
                                    bVar3 = pGVar9.activeSelf;
                                    if (bVar3)
                                    {
                                        pGVar14 = pGVar14.gameObject;
                                        UtilityClass.SetActiveSafe(pGVar14, false);
                                    }
                                }
                            }
                            iVar10 = this.OLIDKNFHOHB;
                            iVar11 = this.HFHJEAOLPEI;
                            uVar2 = 0;
                            if (((uVar15) + (1)) < ((iVar11) * (iVar10)))
                            {
                                uVar2 = (uVar15) + (1);
                            }
                        }
                        uVar15 = uVar2;
                        iVar16 = (iVar16) + (1);
                    } while ((iVar16) < (iVar11));
                }
                iVar12 = (iVar12) + (1);
            } while ((iVar12) < ((iVar10) + (iVar4)));
        }
        return;
    }

    public void UpdateListHorizontal(bool EAKNDHIKDOK, bool BDMCBKEFLGF)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        bool bVar5;
        UI_UPScrollViewReuse.ESPRING_DIRECTION UVar6;
        int iVar7;
        int iVar8;
        UIPanel pUVar9;
        Transform pTVar10;
        GameObject pGVar12;
        int arg2;
        int uVar13;
        GameObject[] pGVar14;
        GameObject pGVar15;
        int iVar16;
        float fVar17;
        Vector3 VVar18;
        Vector3 local_88;
        Vector2 local_78;

        if ((this.IHNKHGMGELB.dragEffect) == UI_UPScrollViewReuse.DragEffect.MomentumAndSpring)
        {
            UVar6 = this.IHNKHGMGELB.SpringDirection;
            if ((UVar6) == (UI_UPScrollViewReuse.ESPRING_DIRECTION.Left))
            {
                return;
            }
        }
        if (BDMCBKEFLGF)
        {
            uVar13 = 0;
            while (true)
            {
                if ((this._MMFJPGOGPLK_k__BackingField.Length) <= (uVar13))
                {
                    break;
                }
                pGVar14 = this._MMFJPGOGPLK_k__BackingField;
                pGVar15 = pGVar14[uVar13].gameObject;
                UtilityClass.SetActiveSafe(pGVar15, false);
                uVar13 = (uVar13) + (1);
            }
        }
        pUVar9 = this.IHNKHGMGELB.panel;
        pTVar10 = pUVar9.transform;
        VVar18 = pTVar10.localPosition;
        if ((!(EAKNDHIKDOK)) && (BDMCBKEFLGF))
        {
            this.IHNKHGMGELB.StopScroll();
            if (((VVar18.y) != (0.0)) && ((this._MMFJPGOGPLK_k__BackingField.Length) < (this.OLIDKNFHOHB)))
            {
                pUVar9 = this.IHNKHGMGELB.panel;
                local_78 = pUVar9.clipOffset;
                Inlined.FUN_031e8a3c(0, 0, ref local_78);
            }
        }
        fVar17 = Mathf.Max(Mathf.Abs(VVar18.x), 0.0f);
        iVar7 = Mathf.FloorToInt((fVar17) / ((float)this.mSlotWidth));
        iVar8 = Mathf.Min(this.EKDPHJPGOBO, (this.OLIDKNFHOHB) + (iVar7));
        iVar2 = this.OLIDKNFHOHB;
        if ((iVar7) < ((iVar2) + (iVar7)))
        {
            iVar3 = this.mSlotWidth;
            iVar4 = 0;
            if ((iVar2) != (0))
            {
                iVar4 = (iVar7) / (iVar2);
            }
            iVar16 = 0;
            uVar13 = iVar2 >= 0 ? ((iVar7) - ((iVar4) * (iVar2))) : 0;
            do
            {
                pGVar14 = this._MMFJPGOGPLK_k__BackingField;
                iVar4 = (iVar7) + (iVar16);
                if ((iVar4) < (iVar8))
                {
                    pGVar15 = pGVar14[uVar13];
                    pGVar12 = pGVar15.gameObject;
                    bVar5 = pGVar12.activeSelf;
                    if (!(bVar5))
                    {
                        pGVar12 = pGVar15.gameObject;
                        UtilityClass.SetActiveSafe(pGVar12, true);
                    }
                    if (BDMCBKEFLGF)
                    {
                        var this_00 = this.PKINHMNHLFO;
                        arg2 = iVar4;
                        this_00.Invoke(pGVar15, arg2);
                    }
                    else
                    {
                        if ((iVar16) == (0))
                        {
                            pTVar10 = pGVar15.transform;
                            VVar18 = pTVar10.localPosition;
                            if ((VVar18.x) == (((iVar3) * (iVar7)) + ((iVar2) * (iVar3))))
                            {
                                var this_00 = this.PKINHMNHLFO;
                                arg2 = iVar7;
                                this_00.Invoke(pGVar15, arg2);
                                goto _bottom;
                            }
                        }
                        if (((iVar7) + (((1) - (iVar8)) + (iVar16))) == (0))
                        {
                            pTVar10 = pGVar15.transform;
                            VVar18 = pTVar10.localPosition;
                            if ((VVar18.x) == (((iVar3) * (iVar7)) - (iVar3)))
                            {
                                var this_00 = this.PKINHMNHLFO;
                                arg2 = (iVar8) + (-(1));
                                this_00.Invoke(pGVar15, arg2);
                                goto _bottom;
                            }
                        }
                    }
                _bottom:
                    pTVar10 = pGVar15.transform;
                    local_88 = new((this.mSlotWidth) * (iVar4), 0.0f, 0.0f);
                    VVar18.z = local_88.z;
                    VVar18.x = local_88.x;
                    VVar18.y = local_88.y;
                    pTVar10.localPosition = VVar18;
                }
                iVar16 = (iVar16) + (1);
                uVar1 = 0;
                if (((uVar13) + (1)) < (this.OLIDKNFHOHB))
                {
                    uVar1 = (uVar13) + (1);
                }
                uVar13 = uVar1;
            } while (((iVar7) + (iVar16)) < ((this.OLIDKNFHOHB) + (iVar7)));
        }
        return;
    }

    public int GetColumn()
    {
        UIPanel this_00;
        int iVar1;
        Vector2 VVar2;

        this_00 = this.IHNKHGMGELB.panel;
        VVar2 = this_00.GetViewSize();
        if ((this.mSlotWidth) < (2))
        {
            iVar1 = 1;
        }
        else
        {
            iVar1 = (int)((VVar2.x) / (this.mSlotWidth));
            if ((iVar1) < (2))
            {
                iVar1 = 1;
            }
        }
        return iVar1;
    }

    public void SetCenter()
    {
        int iVar1;
        int iVar2;
        Transform pTVar3;
        UIPanel pUVar4;
        Vector2 VVar8;
        Vector2 VVar9;
        Vector3 VVar10;
        Vector4 VVar11;

        iVar1 = this.mSlotWidth;
        iVar2 = this.HFHJEAOLPEI;
        pTVar3 = this.transform;
        VVar10 = pTVar3.localPosition;
        VVar8 = VVar10;
        pUVar4 = this.IHNKHGMGELB.panel;
        VVar9 = pUVar4.clipOffset;
        pUVar4 = this.IHNKHGMGELB.panel;
        VVar11 = pUVar4.baseClipRegion;
        pTVar3 = this.transform;
        VVar8.x = ((VVar9.x) + (VVar11.x)) - ((((iVar2) * (iVar1)) - (iVar1)) * (0.5f));
        VVar10 = VVar8;
        pTVar3.localPosition = VVar10;
        return;
    }

    public Vector3 InitPosition()
    {
        UIPanel pUVar1;
        Vector3[] VVar4;

        pUVar1 = this.IHNKHGMGELB.panel;
        VVar4 = pUVar1.localCorners;
        return new(0, (this.NBPEGKOMMNJ) + ((VVar4[2].y) - (this.mSlotHeight)), 0);
    }

    public UI_UPGridReuse()
    {
        Vector3 VVar1;

        this.HFHJEAOLPEI = 1;
        this.CJJIENBHICE = -(1.0f);
        VVar1 = Vector3.zero;
        this.DKEMBINCAOI.x = VVar1.x;
        this.DKEMBINCAOI.y = VVar1.y;
        this.DKEMBINCAOI.z = VVar1.z;
        VVar1 = Vector3.zero;
        this.EMHADDECMOP.x = VVar1.x;
        this.EMHADDECMOP.y = VVar1.y;
        this.EMHADDECMOP.z = VVar1.z;
        return;
    }

    public void CreateSlots<T>()
        where T : Component
    {
        int iVar1;
        int iVar2;
        GameObject[] pGVar3;
        GameObject this_00;
        Transform pTVar4;
        Transform pTVar5;
        GameObject pGVar6;
        string pSVar7;
        int iVar10;
        GameObject pUVar11;
        int iVar11;
        int iVar12;
        int iVar13;
        Vector3 VVar14;
        int iStack_78;
        int iStack_74;

        iVar10 = this.OLIDKNFHOHB;
        if ((1) < (this.HFHJEAOLPEI))
        {
            iVar10 = (iVar10) * (this.HFHJEAOLPEI);
        }
        pGVar3 = new GameObject[iVar10];
        this.Slots = pGVar3;
        iVar10 = this.OLIDKNFHOHB;
        if ((0) < (iVar10))
        {
            iVar1 = this.HFHJEAOLPEI;
            iVar11 = 0;
            iVar12 = 0;
            do
            {
                if ((0) < (iVar1))
                {
                    iVar13 = 0;
                    do
                    {
                        pUVar11 = this.mGoSlotOriginal;
                        this_00 = Instantiate<GameObject>(pUVar11);
                        pTVar4 = this_00.transform;
                        pTVar5 = this.transform;
                        pTVar4.parent = pTVar5;
                        iVar1 = this_00.layer;
                        pGVar6 = this.gameObject;
                        iVar2 = pGVar6.layer;
                        if ((iVar1) != (iVar2))
                        {
                            pGVar6 = this.gameObject;
                            iVar1 = pGVar6.layer;
                            this_00.layer = iVar1;
                            pTVar4 = this_00.transform;
                            pGVar6 = this.gameObject;
                            iVar1 = pGVar6.layer;
                            NGUITools.SetChildLayer(pTVar4, iVar1);
                        }
                        pTVar4 = this_00.transform;
                        pTVar5 = this.mGoSlotOriginal.transform;
                        VVar14 = pTVar5.localScale;
                        pTVar4.localScale = VVar14;
                        pTVar4 = this_00.transform;
                        VVar14 = Vector3.zero;
                        pTVar4.localPosition = VVar14;
                        this_00.AddComponent<T>();
                        UtilityClass.SetActiveSafe(this_00, false);
                        pSVar7 = this_00.name;
                        iStack_74 = iVar13;
                        iStack_78 = iVar12;
                        pSVar7 = string.Format("{0}: {1}x{2}", pSVar7, iStack_74, iStack_78);
                        this_00.name = pSVar7;
                        pGVar3 = this.Slots;
                        pGVar3[(iVar11) + (iVar13)] = this_00;
                        iVar1 = this.HFHJEAOLPEI;
                        iVar13 = (iVar13) + (1);
                    } while ((iVar13) < (iVar1));
                    iVar10 = this.OLIDKNFHOHB;
                    iVar11 = (iVar11) + (iVar13);
                }
                iVar12 = (iVar12) + (1);
            } while ((iVar12) < (iVar10));
        }
        pGVar6 = this.mGoSlotOriginal;
        UtilityClass.SetActiveSafe(pGVar6, false);
        return;
    }

    public void InitSlots<T>(Action<GameObject, int> IOGGIKOFMFE)
        where T : Component
    {
        bool bVar1;
        int iVar2;
        GameObject[] pGVar3;
        GameObject KPABBBGBLAP;
        UIPanel this_00;
        Transform pTVar4;
        UI_UPScrollViewReuse pUVar5;
        Vector3 VVar6;

        pGVar3 = this.Slots;
        if ((pGVar3) == (null))
        {
            this.PKINHMNHLFO = IOGGIKOFMFE;
            this.NBPEGKOMMNJ = (this.mSlotHeight) * (0.5f);
            pUVar5 = this.IHNKHGMGELB;
            bVar1 = pUVar5 == null;
            if (bVar1)
            {
                KPABBBGBLAP = this.gameObject;
                pUVar5 = NGUITools.FindInParents<UI_UPScrollViewReuse>(KPABBBGBLAP);
                this.IHNKHGMGELB = pUVar5;
            }
            else
            {
                pUVar5 = this.IHNKHGMGELB;
            }
            this_00 = pUVar5.panel;
            this_00.ResetAndUpdateAnchors();
            pTVar4 = this.transform;
            VVar6 = this.InitPosition();
            pTVar4.localPosition = VVar6;
            iVar2 = this.GetColumn();
            this.HFHJEAOLPEI = iVar2;
            this.Repostion();
            this.CreateSlots<T>();
            this.SetCenter();
            pTVar4 = this.IHNKHGMGELB.transform;
            VVar6 = pTVar4.localPosition;
            this.DKEMBINCAOI.x = VVar6.x;
            this.DKEMBINCAOI.y = VVar6.y;
            this.DKEMBINCAOI.z = VVar6.z;
        }
        return;
    }
}