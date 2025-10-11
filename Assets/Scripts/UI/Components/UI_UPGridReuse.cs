using System;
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

    public GameObject[] Slots { get => _MMFJPGOGPLK_k__BackingField; }

    public void Update()
    {
        UI_UPScrollViewReuse.Movement iVar1;
        int iVar1_1;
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
        if ((iVar1) == (0))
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
            iVar1_1 = this.EKDPHJPGOBO;
            if ((this.IHNKHGMGELB.disableDragIfFits) == (false))
            {
                iVar7 = this.HFHJEAOLPEI;
                fVar10 = fVar9;
                if ((iVar1_1) < ((iVar7) * (this.OLIDKNFHOHB)))
                {
                    pTVar5 = this.IHNKHGMGELB.transform;
                    if ((pTVar5) != (null))
                    {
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
                if ((pTVar5) != (null))
                {
                    VVar12 = pTVar5.localPosition;
                    this.CJJIENBHICE = VVar12.y;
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

    public void Start()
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

    public void OnEnable()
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

    public void UpdateListVertical(bool EAKNDHIKDOK, bool BDMCBKEFLGF)
    {
        throw new NotImplementedException();
    }

    public void UpdateListHorizontal(bool EAKNDHIKDOK, bool BDMCBKEFLGF)
    {
        throw new NotImplementedException();
    }

    public void InitSlots<T>(Action<GameObject, int> IOGGIKOFMFE)
    {
        bool bVar1;
        int iVar2;
        GameObject[] pGVar3;
        GameObject KPABBBGBLAP;
        UIPanel this_00;
        Transform pTVar4;
        UI_UPScrollViewReuse pUVar6;
        float fVar7;
        float uVar8;
        float uVar9;
        Vector3 VVar10;

        pGVar3 = this.Slots;
        if ((pGVar3) == (null))
        {
            uVar9 = 1.0f;
            this.PKINHMNHLFO = IOGGIKOFMFE;
            fVar7 = (this.mSlotHeight) * (0.5f);
            uVar8 = fVar7;
            this.NBPEGKOMMNJ = fVar7;
            pUVar6 = this.IHNKHGMGELB;
            bVar1 = pUVar6 == null;
            if (bVar1)
            {
                KPABBBGBLAP = this.gameObject;
                pUVar6 = NGUITools.FindInParents<UI_UPScrollViewReuse>(KPABBBGBLAP);
                this.IHNKHGMGELB = pUVar6;
            }
            else
            {
                pUVar6 = this.IHNKHGMGELB;
            }
            this_00 = pUVar6.panel;
            this_00.ResetAndUpdateAnchors();
            pTVar4 = this.transform;
            VVar10 = this.InitPosition();
            VVar10.x = uVar8;
            VVar10.y = uVar9;
            VVar10.z = 0;
            pTVar4.localPosition = VVar10;
            iVar2 = this.GetColumn();
            this.HFHJEAOLPEI = iVar2;
            this.Repostion();
            this.CreateSlots<T>();
            this.SetCenter();
            pTVar4 = this.IHNKHGMGELB.transform;
            VVar10 = pTVar4.localPosition;
            this.DKEMBINCAOI.x = VVar10.x;
            this.DKEMBINCAOI.y = VVar10.y;
            this.DKEMBINCAOI.z = VVar10.z;
        }
        return;
    }

    private Vector3 InitPosition()
    {
        throw new NotImplementedException();
    }

    private int GetColumn()
    {
        throw new NotImplementedException();
    }

    private void SetCenter()
    {
        throw new NotImplementedException();
    }

    private void CreateSlots<T>()
    {
        throw new NotImplementedException();
    }

    private void Repostion()
    {
        throw new NotImplementedException();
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

    private void UpdateBounds(int IKNPJEDDCOB)
    {
        throw new NotImplementedException();
    }

    public bool IsDragging()
    {
        bool bVar1;
        bVar1 = this.IHNKHGMGELB.isDragging;
        return bVar1;
    }

    public void StopDrag()
    {
        this.IHNKHGMGELB.StopScroll();
        return;
    }

}