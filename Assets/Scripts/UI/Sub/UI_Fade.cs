using System;
using static EventDelegate;
using System.Collections.Generic;
using UnityEngine;

public class UI_Fade : BaseSubUI
{
    private float MGBPIPEGMPL;
    private float JCHCNJPAFHM;
    private float BDLGBABJCJI;
    private TweenScale[,] MMMKBEJLINN;
    private Action MLGGBJFANOP; 
    private TweenScale HIBPHJBPDIL;
    private bool MJHHPABCDME;

    public UI_Fade() : base()
    {
        this.MGBPIPEGMPL = 80.0f;
        this.JCHCNJPAFHM = 0.04f;
        this.BDLGBABJCJI = 0.3f;
    }

    public void Init()
    {
        int a;
        int iVar1;
        int iVar2;
        UIRoot this_00;
        Transform pTVar3;
        TweenScale pTVar4;
        GameObject BGPFPBHEKJL;
        Camera ANKFNLANJCP;
        Vector3[] pVVar5;
        TweenScale[,] pTVar7;
        TweenScale this_01;
        Transform value;
        int uVar8;
        float uVar9;
        int uVar10;
        float uVar11;
        int uVar13;
        float fVar18;
        float fVar19;
        float fVar20;
        Vector3 VVar21;
        Vector3 VVar22;
        int lStack_b0;
        int lStack_a8;
        Vector3 VStack_a0;

        this_00 = this.GetComponentInParent<UIRoot>();
        fVar18 = this.MGBPIPEGMPL;
        pTVar3 = this_00.transform;
        VVar21 = pTVar3.localScale;
        fVar20 = this.MGBPIPEGMPL;
        pTVar3 = this_00.transform;
        VVar22 = pTVar3.localScale;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Piece");
        pTVar4 = pTVar3.GetComponent<TweenScale>();
        this.HIBPHJBPDIL = pTVar4;
        BGPFPBHEKJL = pTVar4.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        ANKFNLANJCP = UICamera.mainCamera;
        pVVar5 = NGUITools.GetSides(ANKFNLANJCP);
        uVar8 = pVVar5.Length;
        uVar11 = (((pVVar5[1].y) - (pVVar5[3].y)) / ((fVar20) * (VVar22.y))) + (2.0f);
        lStack_b0 = (int)uVar11;
        uVar9 = (((pVVar5[2].x) - (pVVar5[0].x)) / ((fVar18) * (VVar21.x))) + (2.0f);
        lStack_a8 = (int)uVar9;
        pTVar7 = new TweenScale[lStack_b0, lStack_a8];
        this.MMMKBEJLINN = pTVar7;
        uVar8 = pVVar5.Length;
        fVar18 = pVVar5[0].x;
        VVar21.y = pVVar5[1].y;
        VVar21.x = fVar18;
        VVar21.z = -(0.78f);
        VStack_a0 = new(VVar21.x, VVar21.y, VVar21.z);
        if ((0) < (uVar11))
        {
            uVar13 = 0;
            do
            {
                VStack_a0.x = fVar18;
                if ((0) < (lStack_a8))
                {
                    uVar10 = 0;
                    do
                    {
                        pTVar7 = this.MMMKBEJLINN;
                        pTVar4 = this.HIBPHJBPDIL;
                        this_01 = Instantiate<TweenScale>(pTVar4);
                        pTVar4 = this_01.GetComponent<TweenScale>();
                        pTVar7[uVar13, uVar10] = pTVar4;
                        pTVar7 = this.MMMKBEJLINN;
                        pTVar7[uVar13, uVar10].enabled = false;
                        pTVar7 = this.MMMKBEJLINN;
                        pTVar3 = pTVar7[uVar13, uVar10].transform;
                        value = this.transform;
                        pTVar3.parent = value;
                        pTVar7 = this.MMMKBEJLINN;
                        pTVar3 = pTVar7[uVar13, uVar10].transform;
                        VVar22.y = VStack_a0.y;
                        VVar22.x = VStack_a0.x;
                        VVar22.z = VStack_a0.z;
                        pTVar3.position = VVar22;
                        pTVar7 = this.MMMKBEJLINN;
                        pTVar4 = pTVar7[uVar13, uVar10];
                        iVar1 = Screen.width;
                        iVar2 = Screen.height;
                        a = 0;
                        if ((iVar2) != (0))
                        {
                            a = ((iVar1) * (uVar13)) / (iVar2);
                        }
                        iVar1 = Mathf.Max(a, uVar10);
                        fVar20 = VStack_a0.x;
                        pTVar4.delay = (this.JCHCNJPAFHM) * (iVar1);
                        fVar19 = this.MGBPIPEGMPL;
                        pTVar3 = this_00.transform;
                        VVar21 = pTVar3.localScale;
                        uVar10 = (uVar10) + (1);
                        VStack_a0.x = (fVar20) + ((fVar19) * (VVar21.x));
                    } while ((lStack_a8) != (uVar10));
                }
                fVar20 = VStack_a0.y;
                fVar19 = this.MGBPIPEGMPL;
                pTVar3 = this_00.transform;
                VVar21 = pTVar3.localScale;
                uVar13 = (uVar13) + (1);
                VStack_a0.y = (fVar20) - ((fVar19) * (VVar21.y));
            } while ((uVar13) != (lStack_b0));
        }
        pTVar7 = this.MMMKBEJLINN;
        EventDelegate.Set(pTVar7[(int)lStack_b0 - 1, (int)lStack_a8 - 1].onFinished, () =>
        {
            UIManager this_00;

            if ((this.MLGGBJFANOP) != (null))
            {
                this.MLGGBJFANOP.Invoke();
            }
            if ((this.MJHHPABCDME) == (false))
            {
                return;
            }
            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            return;
        });
        return;
    }

    public void DoFadeIn(Action CLMJEMIFADL)
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.MLGGBJFANOP = CLMJEMIFADL;
        this.DoFade(this.HIBPHJBPDIL.to, false);
        return;
    }

    public void DoFadeOut(Action CLMJEMIFADL)
    {
        byte bVar1;
        bool bVar2;
        UIManager pUVar3;
        UI_Block x;
        GameObject BGPFPBHEKJL;

        this.MJHHPABCDME = false;
        pUVar3 = UIManager.Instance;
        x = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Block) as UI_Block;
        bVar2 = x == null;
        if (bVar2)
        {
            pUVar3 = UIManager.Instance;
            pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Block);
            this.MJHHPABCDME = true;
        }
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.MLGGBJFANOP = CLMJEMIFADL;
        if ((this.HIBPHJBPDIL) != (null))
        {
            this.DoFade(this.HIBPHJBPDIL.from, true);
            return;
        }
    }

    public void DoFade(Vector3 JMJJIKEFOCK, bool HMCDJALFCIN)
    {
        int iVar1;
        GameObject BGPFPBHEKJL;
        Transform this_00;
        TweenScale[,] pTVar3;
        TweenScale this_01;
        uint uVar4;
        uint uVar5;
        long lVar6;

        uVar4 = 0;
        do
        {
            iVar1 = this.MMMKBEJLINN.GetLength(0);
            if ((iVar1) <= (uVar4))
            {
                return;
            }
            uVar5 = 0;
            lVar6 = uVar4;
            while (true)
            {
                iVar1 = this.MMMKBEJLINN.GetLength(1);
                if ((iVar1) <= (uVar5))
                {
                    break;
                }
                pTVar3 = this.MMMKBEJLINN;
                BGPFPBHEKJL = pTVar3[lVar6, uVar5].gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                pTVar3 = this.MMMKBEJLINN;
                this_00 = pTVar3[lVar6, uVar5].transform;
                this_00.localScale = JMJJIKEFOCK;
                pTVar3 = this.MMMKBEJLINN;
                pTVar3[lVar6, uVar5].duration = this.BDLGBABJCJI;
                pTVar3 = this.MMMKBEJLINN;
                this_01 = pTVar3[lVar6, uVar5];
                if (HMCDJALFCIN)
                {
                    this_01.PlayForward();
                }
                else
                {
                    this_01.PlayReverse();
                }
                uVar5 = (uVar5) + (1);
            }
            uVar4 = (uVar4) + (1);
        } while (true);
    }
}