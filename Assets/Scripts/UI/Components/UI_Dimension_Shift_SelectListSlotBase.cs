using System;
using System.Collections.Generic;
using UnityEngine;

public class UI_Dimension_Shift_SelectListSlotBase : MonoBehaviour
{
    public UISprite[] mSpGrades;
    protected UISprite CFKLGCLNNGO;
    public GameObject mGobjNew;
    public Action<GameDefine.DimensionShiftTableDataStr> mCallback_click;
    protected GameObject MEALKGLPBFJ;

    public virtual void Awake()
    {
        int iVar1;
        Transform pTVar2;
        UISprite pUVar3;
        UISprite[] pUVar4;
        object IPJKHGDPJFJ;
        string n;
        UIButton pUVar7;
        GameObject pGVar8;
        List<EventDelegate> GKMEFHBPPKM;
        uint uVar9;
        uint uStack_54;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Portrait");
        pUVar3 = pTVar2.GetComponent<UISprite>();
        this.CFKLGCLNNGO = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("GradeGroup");
        iVar1 = pTVar2.childCount;
        pUVar4 = new UISprite[iVar1];
        this.mSpGrades = pUVar4;
        uVar9 = 0;
        while (true)
        {
            if ((pUVar4.Length) <= (uVar9))
            {
                break;
            }
            pUVar4 = this.mSpGrades;
            pTVar2 = this.transform;
            uStack_54 = uVar9;
            IPJKHGDPJFJ = new int[uStack_54];
            n = UtilityClass.StrFormat("GradeGroup/Grade{0}", IPJKHGDPJFJ);
            pTVar2 = pTVar2.Find(n);
            pUVar3 = pTVar2.GetComponent<UISprite>();
            pUVar4[uVar9] = pUVar3;
            pUVar4 = this.mSpGrades;
            uVar9 = (uVar9) + (1);
        }
        pUVar7 = this.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar7.onClick;
        EventDelegate.Set(GKMEFHBPPKM, DoClick);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Frame_Legend");
        pGVar8 = pTVar2.gameObject;
        this.MEALKGLPBFJ = pGVar8;
        if ((pGVar8) != (null))
        {
            pGVar8.SetActive(false);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("New");
            if ((pTVar2) != (null))
            {
                pGVar8 = pTVar2.gameObject;
                this.mGobjNew = pGVar8;
                return;
            }
        }
    }

    protected virtual void DoClick()
    {
        throw new NotImplementedException();
    }
}