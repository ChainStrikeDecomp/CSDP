using System;
using UnityEngine;

public class UI_UPDragScrollViewReuse : MonoBehaviour
{
    public UI_UPScrollViewReuse scrollView;
    [HideInInspector]
    [SerializeField]
    private UI_UPScrollViewReuse draggablePanel;
    private Transform LCCDGAHOAKI;
    private UI_UPScrollViewReuse LAGJNKBEMFJ;
    private bool KDJPGHAGJDC;

    public void OnEnable()
    {
        bool bVar1;
        Transform pTVar2;
        UI_UPScrollViewReuse pUVar3;

        pTVar2 = this.transform;
        this.LCCDGAHOAKI = pTVar2;
        pUVar3 = this.scrollView;
        bVar1 = pUVar3 == null;
        if (bVar1)
        {
            pUVar3 = this.draggablePanel;
            bVar1 = pUVar3 != null;
            if (bVar1)
            {
                this.scrollView = this.draggablePanel;
                this.draggablePanel = null;
            }
        }
        this.FindScrollView();
        return;
    }

    public void FindScrollView()
    {
        bool bVar1;
        UI_UPScrollViewReuse y;
        Transform AFLMBLNFPKE;
        UI_UPScrollViewReuse pUVar2;

        AFLMBLNFPKE = this.LCCDGAHOAKI;
        y = NGUITools.FindInParents<UI_UPScrollViewReuse>(AFLMBLNFPKE);
        pUVar2 = this.scrollView;
        bVar1 = pUVar2 == null;
        if (bVar1)
        {
            this.scrollView = y;
        }
        else
        {
            pUVar2 = this.scrollView;
            bVar1 = pUVar2 == y;
            if (!(bVar1))
            {
                this.LAGJNKBEMFJ = this.scrollView;
                return;
            }
        }
        this.KDJPGHAGJDC = true;
        this.LAGJNKBEMFJ = this.scrollView;
        return;
    }

    public void Start() => FindScrollView();

    public void OnPress(bool FEGBMANHPHM)
    {
        bool bVar1;
        GameObject KPABBBGBLAP;
        Transform AFLMBLNFPKE;
        UI_UPScrollViewReuse pUVar2;
        UI_UPScrollViewReuse x;
        UI_UPScrollViewReuse ppUVar3;

        if ((this.KDJPGHAGJDC) != (false))
        {
            pUVar2 = this.scrollView;
            x = this.LAGJNKBEMFJ;
            bVar1 = x != pUVar2;
            if (bVar1)
            {
                this.KDJPGHAGJDC = false;
                this.LAGJNKBEMFJ = this.scrollView;
            }
        }
        ppUVar3 = this.scrollView;
        pUVar2 = ppUVar3;
        bVar1 = pUVar2 != null;
        if ((bVar1) && this.enabled)
        {
            KPABBBGBLAP = this.gameObject;
            bVar1 = NGUITools.GetActive(KPABBBGBLAP);
            if (bVar1)
            {
                ppUVar3.Press(FEGBMANHPHM);
                if ((!(FEGBMANHPHM)) && ((this.KDJPGHAGJDC) != (false)))
                {
                    AFLMBLNFPKE = this.LCCDGAHOAKI;
                    pUVar2 = NGUITools.FindInParents<UI_UPScrollViewReuse>(AFLMBLNFPKE);
                    ppUVar3 = pUVar2;
                    this.LAGJNKBEMFJ = pUVar2;
                }
            }
        }
        return;
    }

    public void OnDrag(Vector2 PKHIOAGJNOA)
    {
        bool bVar1;
        UI_UPScrollViewReuse exists;

        exists = this.scrollView;
        bVar1 = exists != null;
        if (bVar1)
        {
            bVar1 = NGUITools.GetActive(this);
            if (bVar1)
            {
                this.scrollView.Drag();
                return;
            }
        }
        return;
    }

    public void OnScroll(float PKHIOAGJNOA)
    {
        bool bVar1;
        UI_UPScrollViewReuse exists;

        exists = this.scrollView;
        bVar1 = exists != null;
        if (bVar1)
        {
            bVar1 = NGUITools.GetActive(this);
            if (bVar1)
            {
                this.scrollView.Scroll(PKHIOAGJNOA);
                return;
            }
        }
        return;
    }
}