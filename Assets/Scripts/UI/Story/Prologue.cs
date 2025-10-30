using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class Prologue : BaseStoryUI
{
    private UILabel DDNLDGNMECP;
    private Transform BGIEOFILIJE;
    private UISprite BFNGIAPMCFE;

    public override void Prepare()
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UILabel pUVar4;
        UISprite pUVar5;
        UIEventTrigger x;

        pTVar2 = this.TrRoot;
        pTVar2 = pTVar2.Find("Prologue");
        pGVar3 = pTVar2.gameObject;
        this.GoBase = pGVar3;
        pGVar3 = this.GoBase;
        pTVar2 = pGVar3.transform;
        pTVar2 = pTVar2.Find("MessageBox");
        this.BGIEOFILIJE = pTVar2;
        pGVar3 = this.GoBase;
        pTVar2 = pGVar3.transform;
        pTVar2 = pTVar2.Find("MessageBox/Text");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.DDNLDGNMECP = pUVar4;
        pUVar5 = this.BGIEOFILIJE.GetComponent<UISprite>();
        this.BFNGIAPMCFE = pUVar5;
        pGVar3 = this.GoBase;
        pTVar2 = pGVar3.transform;
        pTVar2 = pTVar2.Find("InputArea");
        pGVar3 = pTVar2.gameObject;
        x = pGVar3.GetComponent<UIEventTrigger>();
        bVar1 = x == null;
        if (bVar1)
        {
            pGVar3 = pGVar3.gameObject;
            x = pGVar3.AddComponent<UIEventTrigger>();
        }
        EventDelegate.Set(x.onClick, () =>
        {
            Next();
        });
        return;
    }

    public override void Show(StoryTableStr HHHAAPFAKPI)
    {
        int iVar1;
        bool bVar2;
        bool bVar3;
        int iVar4;
        GameObject pOVar5;
        Transform pTVar6;
        GameObject pGVar7;
        Transform pTVar8;
        string pSVar9;
        UISprite this_00;
        int index;
        float uVar11;
        Vector3 VVar12;
        Vector3 VVar13;
        Vector3 VStack_b0;
        Vector3 VVar11;

        pOVar5 = this.Load<GameObject>("Direction/Prefab/d_{0}", "introcut");
        bVar2 = pOVar5;
        if (bVar2)
        {
            pTVar6 = pOVar5.transform;
            VVar11 = pTVar6.localEulerAngles;
            VVar13 = pTVar6.localPosition;
            VVar12 = pTVar6.localScale;
            pGVar7 = this.GoBase;
            pTVar8 = pGVar7.transform;
            pTVar6.parent = pTVar8;
            pTVar6.localEulerAngles = VVar11;
            pTVar6.localPosition = VVar13;
            pTVar6.localScale = VVar12;
            index = 0;
            bVar2 = false;
            while (true)
            {
                iVar4 = pTVar6.childCount;
                if ((iVar4) <= (index))
                {
                    break;
                }
                pTVar8 = pTVar6.GetChild(index);
                pOVar5 = pTVar8.gameObject;
                bVar3 = pOVar5 != null;
                if (bVar3)
                {
                    pSVar9 = pOVar5.name;
                    pSVar9 = pSVar9.Substring(6, 2);
                    iVar4 = Convert.ToInt32(pSVar9);
                    iVar1 = HHHAAPFAKPI.mOrder;
                    UtilityClass.SetActiveSafe(pOVar5, (iVar4) == (iVar1));
                    if (!(bVar2))
                    {
                        bVar2 = (iVar4) == (HHHAAPFAKPI.mOrder);
                    }
                }
                index = (index) + (1);
            }
        }
        else
        {
            bVar2 = false;
        }
        bVar3 = string.IsNullOrEmpty(HHHAAPFAKPI.mText);
        if (!(bVar3))
        {
            this.DDNLDGNMECP.text = HHHAAPFAKPI.mText;
            this_00 = this.BFNGIAPMCFE;
            iVar4 = this.DDNLDGNMECP.height;
            this_00.height = (iVar4) + (62);
            pTVar6 = this.BGIEOFILIJE;
            if (bVar2)
            {
                uVar11 = -453;
            }
            else
            {
                uVar11 = 0;
            }
            VVar13.z = -2;
            VVar13.x = 0;
            VVar13.y = uVar11;
            VStack_b0 = new(VVar13.x, VVar13.y, VVar13.z);
            VVar12 = VStack_b0;
            pTVar6.localPosition = VVar12;
        }
        if ((this.BGIEOFILIJE) != (null))
        {
            pGVar7 = this.BGIEOFILIJE.gameObject;
            UtilityClass.SetActiveSafe(pGVar7, !(bVar3));
            return;
        }
    }
}