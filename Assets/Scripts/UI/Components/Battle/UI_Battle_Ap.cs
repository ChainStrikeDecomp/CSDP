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

    public void SetRenderQueue(GameObject KPABBBGBLAP, int OAGAEPOCKLE)
    {
        Transform this_00;
        ParticleSystemRenderer[] pSVar1;
        Material this_01;
        int uVar3;

        this_00 = KPABBBGBLAP.transform;
        pSVar1 = this_00.GetComponentsInChildren<ParticleSystemRenderer>(true);
        uVar3 = 0;
        while (true)
        {
            if ((pSVar1.Length) <= (uVar3))
            {
                return;
            }
            if ((pSVar1[uVar3]) == (null))
            {
                break;
            }
            this_01 = pSVar1[uVar3].material;
            this_01.renderQueue = OAGAEPOCKLE;
            uVar3 = (uVar3) + (1);
        }
    }


    public void SetAp(EPARTY_TYPE EODEHPPLFGM, int GJFGDJHLAGM, bool LKHEJIEOAHH)
    {
        bool bVar1;
        int iVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        BattlePartyManager pBVar4;
        BattleParty pBVar5;
        TableManager this_00;
        GameInfo this_01;
        GameObject pGVar6;
        int piVar7;
        string pSVar8;
        ParticleSystem[] pPVar11;
        UI_Battle_Ap_Data pUVar12;
        uint uVar13;
        UILabel pUVar14;
        UI_Battle_Ap_Data pUVar14_ap = null;
        UI_Battle_Ap_Data[] pUVar15;
        int local_6c;
        int local_68;
        int local_64;
        UI_Battle_Ap_Data.Effect local_60;

        local_64 = GJFGDJHLAGM;
        local_6c = 0;
        local_68 = 0;
        if (EODEHPPLFGM == (GameDefine.EPARTY_TYPE.ENEMY))
        {
            pUVar14 = this.FCEMBOIGLLD;
            pBVar4 = BattlePartyManager.Instance;
            pBVar5 = pBVar4.GetEnemyParty();
            local_6c = pBVar5.GetActionPointDefault();
            pSVar8 = Inlined.FUN_024e61d4(local_6c);
            pUVar14.text = pSVar8;
            pUVar14 = this.MMJBKLEKGON;
            pSVar8 = Inlined.FUN_024e61d4(local_64);
            pUVar14.text = pSVar8;
            if (LKHEJIEOAHH)
            {
                pGVar6 = this.OBGOLKHEINB.mGo;
                UtilityClass.SetActiveSafe(pGVar6, true);
                uVar13 = 0;
                while (true)
                {
                    pPVar11 = this.OBGOLKHEINB.mPss;
                    if ((pPVar11.Length) <= (uVar13))
                    {
                        break;
                    }
                    pPVar11 = this.OBGOLKHEINB.mPss;
                    pPVar11[uVar13].Play(false);
                    uVar13 = (uVar13) + (1);
                }
            }
        }
        else if (EODEHPPLFGM == GameDefine.EPARTY_TYPE.USER)
        {
            pBVar4 = BattlePartyManager.Instance;
            pBVar5 = pBVar4.GetUserParty();
            iVar2 = pBVar5.GetActionPointDefault();
            local_68 = iVar2;
            this_00 = TableManager.Instance;
            bVar1 = this_00.IsBlockedFunctionControl("201_7_3");
            if (bVar1)
            {
                pUVar14 = this.NOCAPFKJKOD;
                pBVar4 = BattlePartyManager.Instance;
                pBVar5 = pBVar4.GetUserParty();
                local_6c = pBVar5.GetActionPointDefault();
                piVar7 = local_6c;
            }
            else
            {
                this_01 = GameInfo.Instance;
                GVar3 = this_01.GetStageType();
                if (GVar3 == ESTAGE_TYPE.REALTIME_PVP_STAGE)
                {
                    uVar13 = 0;
                    while (true)
                    {
                        if ((this.JEIGCGHHBJH.Length) <= (uVar13))
                        {
                            break;
                        }
                        pUVar15 = this.JEIGCGHHBJH;
                        pGVar6 = pUVar15[uVar13].gameObject;
                        pGVar6.SetActive((uVar13) < (iVar2));
                        uVar13 = (uVar13) + (1);
                    }
                }
                pUVar14 = this.NOCAPFKJKOD;
                piVar7 = local_68;
            }
            pSVar8 = Inlined.FUN_024e61d4(piVar7);
            pUVar14.text = pSVar8;
            pUVar14 = this.HPFBPNJLPEH;
            var pMVar9 = Inlined.FUN_024e61d4(local_64);
            pUVar14.text = pMVar9;
            if ((this.KNFBBOIKHLF) < (local_64))
            {
                SoundHelper.Play("se_mon_com_appoint", 0.0f);
                if ((0) < (local_64))
                {
                    uVar13 = 0;
                    do
                    {
                        if ((uVar13) < (this.JEIGCGHHBJH.Length))
                        {
                            pUVar15 = this.JEIGCGHHBJH;
                            pUVar14_ap = pUVar15[uVar13];
                            pUVar14_ap.SetTurnOnEffect();
                        }
                        uVar13 = (uVar13) + (1);
                    } while ((uVar13) < (local_64));
                }
            }
            else
            {
                uVar13 = 0;
                while (true)
                {
                    if ((this.JEIGCGHHBJH.Length) <= (uVar13))
                    {
                        break;
                    }
                    if ((local_64) <= (uVar13))
                    {
                        pUVar15 = this.JEIGCGHHBJH;
                        pUVar14_ap = pUVar15[uVar13];
                        pUVar14_ap.SetOffEffect();
                    }
                    uVar13 = (uVar13) + (1);
                }
            }
            if (LKHEJIEOAHH)
            {
                pUVar15 = this.JEIGCGHHBJH;
                pUVar12 = pUVar15[local_64];
                local_60 = pUVar12.BLMOEJGGPNP;
                pUVar14_ap.PlayEffect(local_60);
            }
            this.KNFBBOIKHLF = local_64;
        }
        return;
    }

    public Vector3 GetChangeApPosition(bool CDHFBDMINMA)
    {
        int iVar1;
        int uVar2;
        BattlePartyManager this_00;
        BattleParty this_01;
        Transform this_02;
        UI_Battle_Ap_Data[] pUVar4;
        Vector3 VVar5;

        if (CDHFBDMINMA)
        {
            this_00 = BattlePartyManager.Instance;
            this_01 = this_00.GetUserParty();
            iVar1 = this_01.GetActionPoint();
            uVar2 = Mathf.Max(0, (iVar1) + (-(1)));
            pUVar4 = this.JEIGCGHHBJH;
            this_02 = pUVar4[uVar2].transform;
        }
        else
        {
            this_02 = this.FMHBBJHJIKB.transform;
        }
        VVar5 = this_02.position;
        return VVar5;
    }

    public void ReadyEffect_Player()
    {
        this.IINLFHHJDEC.PlayForward();
        return;
    }

    public void ShowMultiActionMode(EPARTY_TYPE EODEHPPLFGM, bool ONABENKMFJP)
    {
        GameObject pGVar1;
        switch (EODEHPPLFGM)
        {
            case GameDefine.EPARTY_TYPE.USER:
            case GameDefine.EPARTY_TYPE.USER_FRIEND:
                pGVar1 = this.GCOOLHBFNKK;
                UtilityClass.SetActiveSafe(pGVar1, ONABENKMFJP);
                if (ONABENKMFJP)
                {
                    SoundHelper.Play("se_battle_rage", 0.0f);
                    return;
                }
                break;
            case GameDefine.EPARTY_TYPE.ENEMY:
            case GameDefine.EPARTY_TYPE.ENEMY_FRIEND:
                pGVar1 = this.PLCLOIJKDPG;
                UtilityClass.SetActiveSafe(pGVar1, ONABENKMFJP);
                return;
        }
        return;
    }

}