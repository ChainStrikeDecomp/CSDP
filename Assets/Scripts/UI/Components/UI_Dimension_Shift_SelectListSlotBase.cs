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

    public virtual void DoClick()
    {
        throw new NotImplementedException();
    }

    public void ShowNew(bool POCNBNHDDBG)
    {
        bool bVar1;
        GameObject x;

        x = this.mGobjNew;
        bVar1 = x != null;
        if (bVar1)
        {
            this.mGobjNew.SetActive(POCNBNHDDBG);
            return;
        }
        return;
    }

    public void ShowCharacter(int EOFAECOMDFL)
    {
        bool bVar1;
        GameObject pGVar2;
        TableManager pTVar3;
        string LNENGBAHBKI;
        UISprite[] pUVar5;
        GameObject x;
        UISprite pUVar6;
        uint uVar7;

        pUVar6 = this.CFKLGCLNNGO;
        bVar1 = pUVar6 != null;
        if (bVar1)
        {
            pGVar2 = this.CFKLGCLNNGO.gameObject;
            if ((EOFAECOMDFL) < (1))
            {
                pGVar2.SetActive(false);
            }
            else
            {
                pGVar2.SetActive(true);
                pTVar3 = TableManager.Instance;
                var auStack_118_1 = pTVar3.GetCharRscTable(EOFAECOMDFL);
                pUVar6 = this.CFKLGCLNNGO;
                UIUtilityClass.SetSprite(auStack_118_1.mPortraitSprite, pUVar6);
            }
        }
        pTVar3 = TableManager.Instance;
        var auStack_118 = pTVar3.GetCharacterTable(EOFAECOMDFL);
        pUVar5 = this.mSpGrades;
        if ((pUVar5) != (null))
        {
            uVar7 = 0;
            while (true)
            {
                if ((pUVar5.Length) <= (uVar7))
                {
                    break;
                }
                pUVar5 = this.mSpGrades;
                pUVar6 = pUVar5[uVar7];
                LNENGBAHBKI = UIUtilityClass.GetSpriteName_GradeLegend((auStack_118.mIsAwaken) != (false));
                pUVar6.spriteName = LNENGBAHBKI;
                pUVar5 = this.mSpGrades;
                pGVar2 = pUVar5[uVar7].gameObject;
                UtilityClass.SetActiveSafe(pGVar2, (uVar7) < (auStack_118.mGrade));
                pUVar5 = this.mSpGrades;
                uVar7 = (uVar7) + (1);
            }
        }
        x = this.MEALKGLPBFJ;
        bVar1 = x != null;
        if (bVar1)
        {
            this.MEALKGLPBFJ.SetActive((auStack_118.mLegendType) != (0));
        }
        return;
    }
}