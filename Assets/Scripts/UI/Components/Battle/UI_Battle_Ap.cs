using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;
using static UIRect;

public class UI_Battle_Ap : MonoBehaviour
{
    private UI_Battle_Ap_Data[] JEIGCGHHBJH;
    private UILabel HPFBPNJLPEH;
    private UILabel NOCAPFKJKOD;
    private TweenPosition IINLFHHJDEC;
    private int KNFBBOIKHLF;
    private GameObject FMHBBJHJIKB;
    private UILabel MMJBKLEKGON;
    private UILabel FCEMBOIGLLD;
    private UI_Battle_Ap_Data.Effect OBGOLKHEINB;
    private GameObject GCOOLHBFNKK;
    private GameObject PLCLOIJKDPG;
    private UIWidget GBIFMPCAFEG;
    private int DGDNEGNBAMM;
    private int IMECJFFMFMN;

    public void Hide(bool OGDGFADEHLE)
    {
        AnchorPoint pUVar1;
        pUVar1 = this.GBIFMPCAFEG.leftAnchor;
        if (OGDGFADEHLE)
        {
            pUVar1.absolute = (this.DGDNEGNBAMM) + (-(10000));
            pUVar1 = this.GBIFMPCAFEG.rightAnchor;
            pUVar1.absolute = (this.IMECJFFMFMN) + (-(10000));
        }
        else
        {
            pUVar1.absolute = this.DGDNEGNBAMM;
            pUVar1 = this.GBIFMPCAFEG.rightAnchor;
            pUVar1.absolute = this.IMECJFFMFMN;
        }
        this.GBIFMPCAFEG.ResetAndUpdateAnchors();
        return;
    }

    public void ShowEnemyAp(bool ONABENKMFJP)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.FMHBBJHJIKB;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, ONABENKMFJP);
        return;
    }

    public void Init()
    {
        Vector3 b;
        int iVar1;
        TableManager this_00;
        GameInfo this_01;
        Transform pTVar2;
        GameObject original;
        List<GameObject> this_02;
        GameObject this_03;
        Transform pTVar3;
        GameObject pDVar4;
        UI_Battle_Ap_Data[] pUVar5;
        UI_Battle_Ap_Data pUVar6;
        UIWidget pUVar9;
        UILabel pUVar10;
        string pSVar11;
        TweenPosition this_04;
        GameObject pGVar12;
        ParticleSystem[] pUVar14;
        AnchorPoint pUVar15;
        int index;
        int iVar16;
        int iVar17;
        Vector3 VVar21;
        StageStr GStack_298;
        GameDefine.RoundTableStr GStack_1a0;
        StageStr GStack_178;
        int iStack_74;

        iStack_74 = 0;
        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        GStack_178 = this_01.CurrentStage;
        GStack_298 = GStack_178;
        GStack_1a0 = this_00.GetRoundTable(GStack_298, 0);
        iStack_74 = GStack_1a0.mOneTurnAP_User;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_AP_Player/Stone");
        original = pTVar2.gameObject;
        this_02 = new();
        this_02.Add(original);
        if ((1) < (iStack_74))
        {
            iVar16 = 1;
            iVar17 = 0x40;
            do
            {
                this_03 = GameObject.Instantiate<GameObject>(original);
                pTVar2 = this_03.transform;
                pTVar3 = original.transform;
                pTVar3 = pTVar3.parent;
                pTVar2.parent = pTVar3;
                pTVar3 = original.transform;
                VVar21 = pTVar3.localScale;
                pTVar2.localScale = VVar21;
                pTVar3 = original.transform;
                VVar21 = pTVar3.localPosition;
                var GStack_178_vec = new Vector3(iVar17, 0, 0);
                b = GStack_178_vec;
                VVar21 -= b;
                pTVar2.localPosition = VVar21;
                pDVar4 = pTVar2.gameObject;
                this_02.Add(pDVar4);
                iVar16 = (iVar16) + (1);
                iVar17 = (iVar17) + (0x40);
            } while ((iVar16) < (iStack_74));
        }
        pUVar5 = new UI_Battle_Ap_Data[iStack_74];
        this.JEIGCGHHBJH = pUVar5;
        index = 0;
        while (true)
        {
            iVar1 = this_02.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            pUVar5 = this.JEIGCGHHBJH;
            pDVar4 = this_02[index];
            pUVar6 = pDVar4.AddComponent<UI_Battle_Ap_Data>();
            pUVar5[index] = pUVar6;
            pUVar5 = this.JEIGCGHHBJH;
            pUVar5[index].Init(index);
            index = (index) + (1);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_AP_Player/Bar");
        pUVar9 = pTVar2.GetComponent<UISprite>();
        pUVar9.width = ((this.JEIGCGHHBJH.Length) * (0x40)) + (100);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_AP_Player/Bar/Label_Count");
        pUVar10 = pTVar2.GetComponent<UILabel>();
        this.HPFBPNJLPEH = pUVar10;
        pSVar11 = iStack_74.ToString();
        pUVar10.text = pSVar11;
        pTVar2 = this.HPFBPNJLPEH.transform;
        pTVar2 = pTVar2.Find("Label_Max");
        pUVar10 = pTVar2.GetComponent<UILabel>();
        this.NOCAPFKJKOD = pUVar10;
        pSVar11 = iStack_74.ToString();
        pUVar10.text = pSVar11;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_AP_Player/Bar");
        this_04 = pTVar2.GetComponent<TweenPosition>();
        this.IINLFHHJDEC = this_04;
        this_04.enabled = false;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_AP_Enemy");
        if ((pTVar2) != (null))
        {
            pGVar12 = pTVar2.gameObject;
            this.FMHBBJHJIKB = pGVar12;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_AP_Enemy/Label_Count");
            pUVar10 = pTVar2.GetComponent<UILabel>();
            this.MMJBKLEKGON = pUVar10;
            pTVar2 = pUVar10.transform;
            pTVar2 = pTVar2.Find("Label_Max");
            pUVar10 = pTVar2.GetComponent<UILabel>();
            this.FCEMBOIGLLD = pUVar10;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_AP_Player/Burning");
            var pUVar13_go = pTVar2.gameObject;
            this.GCOOLHBFNKK = pUVar13_go;
            UtilityClass.SetActiveSafe(pUVar13_go, false);
            SetRenderQueue(this.GCOOLHBFNKK, 0xa28);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_AP_Enemy/Burning");
            pUVar13_go = pTVar2.gameObject;
            this.PLCLOIJKDPG = pUVar13_go;
            UtilityClass.SetActiveSafe(pUVar13_go, false);
            SetRenderQueue(this.PLCLOIJKDPG, 0xa28);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_AP_Enemy/Group_Break");
            pGVar12 = pTVar2.gameObject;
            this.OBGOLKHEINB.mGo = pGVar12;
            pUVar14 = pGVar12.GetComponentsInChildren<ParticleSystem>(true);
            this.OBGOLKHEINB.mPss = pUVar14;
            UtilityClass.SetActiveSafe(this.OBGOLKHEINB.mGo, false);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_AP_Player");
            pUVar9 = pTVar2.GetComponent<UIWidget>();
            this.GBIFMPCAFEG = pUVar9;
            if ((pUVar9.leftAnchor) != (null))
            {
                this.DGDNEGNBAMM = pUVar9.leftAnchor.absolute;
                pUVar15 = this.GBIFMPCAFEG.rightAnchor;
                if ((pUVar15) != (null))
                {
                    this.IMECJFFMFMN = pUVar15.absolute;
                    return;
                }
            }
        }
    }

    private void SetRenderQueue(GameObject KPABBBGBLAP, int OAGAEPOCKLE)
    {
        throw new NotImplementedException();
    }
}