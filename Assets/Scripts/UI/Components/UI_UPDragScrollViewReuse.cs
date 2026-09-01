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

    public void Start()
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
}