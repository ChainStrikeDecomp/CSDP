using static EventDelegate;
using System.Collections.Generic;
using UnityEngine;
using System;
using static GameDefine;

public class UI_Char_Grow : BaseSubUI
{
    private eSTATE _NKHBHBLILCE_k__BackingField;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private bool HCDHMPIPBEL;

    public eSTATE mCurState
    {
        get => _NKHBHBLILCE_k__BackingField;
        set => _NKHBHBLILCE_k__BackingField = value;
    }

    public enum eSTATE
    {
        ENCHANT = 0,
        EVOLUTION = 1,
        EVOLUTION_COMPLETE = 2,
        AWAKEN = 3,
        AWAKEN_COMPLETE = 4,
        TRANS = 5,
        TRANS_COMPLETE = 6,
        ULTIMATE = 7
    }

    public override void Awake()
    {
        base.Awake();
        this.InitTabs();
        this._NKHBHBLILCE_k__BackingField = 0;
        return;
    }

    public void InitTabs()
    {
        Transform pTVar1;
        UIToggle pOVar2;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        UIToggle pUVar7;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Tab/Btn_Tab_1");
        pOVar2 = pTVar1.GetComponent<UIToggle>();
        var tgEnchant = pOVar2;
        EventDelegate.Set(pOVar2.onChange, () =>
        {
            bool bVar1;

            bVar1 = tgEnchant.value;
            if (bVar1)
            {
                this.SetState(UI_Char_Grow.eSTATE.ENCHANT);
                return;
            }
            return;
        });
        pTVar1 = pOVar2.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("equipment03");
        pUVar4.text = pSVar6;
        pTVar1 = pOVar2.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("equipment03");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Tab/Btn_Tab_2");
        pOVar2 = pTVar1.GetComponent<UIToggle>();
        // pOVar2
        var tgEvolution = pOVar2;
        EventDelegate.Set(pOVar2.onChange, () =>
        {
            bool bVar1;

            bVar1 = tgEvolution.value;
            if (bVar1)
            {
                this.SetState(UI_Char_Grow.eSTATE.EVOLUTION);
                return;
            }
            return;
        });
        pTVar1 = pOVar2.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("equipment04");
        pUVar4.text = pSVar6;
        pTVar1 = pOVar2.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("equipment04");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Tab/Btn_Tab_3");
        pUVar7 = pTVar1.GetComponent<UIToggle>();
        // pUVar7
        var tgAwaken = pUVar7;
        EventDelegate.Set(pUVar7.onChange, () =>
        {
            bool bVar1;

            bVar1 = tgAwaken.value;
            if (bVar1)
            {
                this.SetState(UI_Char_Grow.eSTATE.AWAKEN);
                return;
            }
            return;
        });
        pTVar1 = pUVar7.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0008");
        pUVar4.text = pSVar6;
        pTVar1 = pUVar7.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0008");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Tab/Btn_Tab_4");
        pOVar2 = pTVar1.GetComponent<UIToggle>();
        // pOVar2
        var tgTranscend = pOVar2;
        EventDelegate.Set(pOVar2.onChange, () =>
        {
            bool bVar1;

            bVar1 = tgTranscend.value;
            if (bVar1)
            {
                this.SetState(UI_Char_Grow.eSTATE.TRANS);
                return;
            }
            return;
        });
        tgEnchant.value = true;
        return;
    }

    public void SetState(UI_Char_Grow.eSTATE DJGCFHHJPLL)
    {
        int iVar1;
        bool bVar5;
        TableManager pTVar6;
        UIManager pUVar7;
        UI_Char_Awaken_Complete this_00;
        Transform pTVar9;
        Transform pTVar10;
        UI_Char_Evolution_Complete this_01;
        GameObject this_02;
        BaseSubUI pBVar11;
        UI_Char_Awaken_Flora this_03;
        UI_Char_Trans_Legend this_04;
        UI_Char_Enchant this_05;
        UI_Char_Trans_Ultimate this_06;
        UI_Char_Evolution this_07;
        UI_Char_Awaken_Legend this_08;
        UI_Char_Trans_Complete this_09;
        UI_Char_Trans this_10;
        UI_Char_Awaken this_11;
        CharacterObj pGVar12;
        GameTableDataStr GVar17;
        CharacterObj GStack_ae0;
        CharacterObj GStack_a20;
        CharacterObj GStack_960;
        CharacterObj GStack_8a0;
        CharacterObj GStack_7e0;
        CharacterObj GStack_720;
        CharacterObj GStack_660;
        CharacterObj GStack_5a0;
        CharacterObj GStack_4e0;
        CharacterObj GStack_420;
        CharacterObj GStack_360;
        CharacterObj GStack_2a0;
        CharacterObj GStack_1e0;
        CharacterTableStr local_120;

        this.SetTabName();
        pTVar6 = TableManager.Instance;
        pGVar12 = this.FHKHNNOKAMK;
        local_120 = pTVar6.GetCharacterTable(this.FHKHNNOKAMK.mID);
        var uVar4 = local_120.mGrade;
        bVar5 = local_120.mIsAwaken;
        iVar1 = local_120.mTranscendence;
        if ((local_120.mMaterial_type) != (0))
        {
            if ((local_120.mMaterial_type) != EMATERIAL_TYPE.ENCHANT)
            {
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Enchant);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Evolution);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Evolution_Complete);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Legend);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Complete);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Legend);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Complete);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Flora);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Ultimate);
                pUVar7 = UIManager.Instance;
                pBVar11 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Char_Grow_Not);
                this_02 = pBVar11.gameObject;
                pTVar9 = this_02.transform;
                pTVar10 = this.transform;
                pTVar9.parent = pTVar10;
                this._NKHBHBLILCE_k__BackingField = DJGCFHHJPLL;
                return;
            }
            pUVar7 = UIManager.Instance;
            pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Grow_Not);
            if ((bVar5) == (false))
            {
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Complete);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Legend);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Ultimate);
                pUVar7 = UIManager.Instance;
                pBVar11 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Flora);
                bVar5 = pBVar11 == null;
                if (bVar5)
                {
                    pUVar7 = UIManager.Instance;
                    this_03 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Flora) as UI_Char_Awaken_Flora;
                    pTVar9 = this_03.transform;
                    pTVar10 = this.transform;
                    pTVar9.parent = pTVar10;
                    GStack_ae0 = pGVar12;
                    this_03.SetData(GStack_ae0);
                }
                this._NKHBHBLILCE_k__BackingField = DJGCFHHJPLL;
                return;
            }
            pUVar7 = UIManager.Instance;
            pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Legend);
            pUVar7 = UIManager.Instance;
            pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken);
            pUVar7 = UIManager.Instance;
            this_00 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Complete) as UI_Char_Awaken_Complete;
            bVar5 = this_00 == null;
            if (bVar5)
            {
                pUVar7 = UIManager.Instance;
                this_00 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Complete) as UI_Char_Awaken_Complete;
                pTVar9 = this_00.transform;
                pTVar10 = this.transform;
                pTVar9.parent = pTVar10;
            }
            GStack_a20 = pGVar12;
            pGVar12 = GStack_a20;
            this_00.SetData(pGVar12);
            this._NKHBHBLILCE_k__BackingField = DJGCFHHJPLL;
            return;
        }
        if ((DJGCFHHJPLL) == (eSTATE.ENCHANT))
        {
            pUVar7 = UIManager.Instance;
            pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Evolution);
            pUVar7 = UIManager.Instance;
            pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Evolution_Complete);
            if ((DJGCFHHJPLL) != (eSTATE.AWAKEN))
            {
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Legend);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Complete);
                if ((DJGCFHHJPLL) != (eSTATE.TRANS))
                {
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans);
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Legend);
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Complete);
                    if ((DJGCFHHJPLL) != (eSTATE.ULTIMATE))
                    {
                        pUVar7 = UIManager.Instance;
                        pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Ultimate);
                    }
                }
                else
                {
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Ultimate);
                }
            }
            else
            {
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Legend);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Complete);
                if ((DJGCFHHJPLL) != (eSTATE.ULTIMATE))
                {
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Ultimate);
                }
            }
        }
        else
        {
            pUVar7 = UIManager.Instance;
            pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Enchant);
            if ((DJGCFHHJPLL) != (eSTATE.EVOLUTION))
            {
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Evolution);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Evolution_Complete);
                if ((DJGCFHHJPLL) != (eSTATE.AWAKEN))
                {
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Legend);
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken);
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Complete);
                    if ((DJGCFHHJPLL) != (eSTATE.TRANS))
                    {
                        pUVar7 = UIManager.Instance;
                        pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans);
                        pUVar7 = UIManager.Instance;
                        pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Legend);
                        pUVar7 = UIManager.Instance;
                        pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Complete);
                        if ((DJGCFHHJPLL) != (eSTATE.ULTIMATE))
                        {
                            pUVar7 = UIManager.Instance;
                            pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Ultimate);
                        }
                    }
                    else
                    {
                        pUVar7 = UIManager.Instance;
                        pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Ultimate);
                    }
                }
                else
                {
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans);
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Legend);
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Complete);
                    if ((DJGCFHHJPLL) != (eSTATE.ULTIMATE))
                    {
                        pUVar7 = UIManager.Instance;
                        pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Ultimate);
                    }
                }
            }
            else
            {
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Legend);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Complete);
                if ((DJGCFHHJPLL) != (eSTATE.TRANS))
                {
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans);
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Legend);
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Complete);
                    if ((DJGCFHHJPLL) != (eSTATE.ULTIMATE))
                    {
                        pUVar7 = UIManager.Instance;
                        pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Ultimate);
                    }
                }
                else
                {
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Ultimate);
                }
            }
        }
        pUVar7 = UIManager.Instance;
        pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Flora);
        pUVar7 = UIManager.Instance;
        pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Grow_Not);
        switch (DJGCFHHJPLL)
        {
            case eSTATE.ENCHANT:
                pUVar7 = UIManager.Instance;
                this_05 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Char_Enchant) as UI_Char_Enchant;
                bVar5 = this_05 == null;
                if (bVar5)
                {
                    pUVar7 = UIManager.Instance;
                    this_05 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Char_Enchant) as UI_Char_Enchant;
                    pTVar9 = this_05.transform;
                    pTVar10 = this.transform;
                    pTVar9.parent = pTVar10;
                }
                GStack_1e0 = pGVar12;
                this_05.SetData(GStack_1e0);
                break;
            case eSTATE.EVOLUTION:
            case eSTATE.EVOLUTION_COMPLETE:
                if ((uVar4) == (6))
                {
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Evolution);
                    pUVar7 = UIManager.Instance;
                    this_01 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Char_Evolution_Complete) as UI_Char_Evolution_Complete;
                    bVar5 = this_01 == null;
                    if (bVar5)
                    {
                        pUVar7 = UIManager.Instance;
                        this_01 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Char_Evolution_Complete) as UI_Char_Evolution_Complete;
                        pTVar9 = this_01.transform;
                        pTVar10 = this.transform;
                        pTVar9.parent = pTVar10;
                    }
                    GStack_2a0 = pGVar12;
                    this_01.SetData(GStack_2a0);
                }
                else
                {
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Evolution_Complete);
                    pUVar7 = UIManager.Instance;
                    this_07 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Char_Evolution) as UI_Char_Evolution;
                    bVar5 = this_07 == null;
                    if (bVar5)
                    {
                        pUVar7 = UIManager.Instance;
                        this_07 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Char_Evolution) as UI_Char_Evolution;
                        pTVar9 = this_07.transform;
                        pTVar10 = this.transform;
                        pTVar9.parent = pTVar10;
                    }
                    GStack_360 = pGVar12;
                    this_07.SetData(GStack_360);
                }
                break;
            case eSTATE.AWAKEN:
            case eSTATE.AWAKEN_COMPLETE:
                if ((bVar5) == (false))
                {
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Complete);
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken);
                    if ((local_120.mLegendType) == (0))
                    {
                        pUVar7 = UIManager.Instance;
                        pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Legend);
                        pUVar7 = UIManager.Instance;
                        this_11 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Char_Awaken) as UI_Char_Awaken;
                        bVar5 = this_11 == null;
                        if (bVar5)
                        {
                            pUVar7 = UIManager.Instance;
                            this_11 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Char_Awaken) as UI_Char_Awaken;
                            pTVar9 = this_11.transform;
                            pTVar10 = this.transform;
                            pTVar9.parent = pTVar10;
                        }
                        GStack_4e0 = pGVar12;
                        this_11.SetData(GStack_4e0);
                    }
                    else
                    {
                        pUVar7 = UIManager.Instance;
                        this_08 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Legend) as UI_Char_Awaken_Legend;
                        bVar5 = this_08 == null;
                        if (bVar5)
                        {
                            pUVar7 = UIManager.Instance;
                            this_08 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Legend) as UI_Char_Awaken_Legend;
                            pTVar9 = this_08.transform;
                            pTVar10 = this.transform;
                            pTVar9.parent = pTVar10;
                        }
                        GStack_5a0 = pGVar12;
                        this_08.SetData(GStack_5a0);
                    }
                    break;
                }
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Legend);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Flora);
                pUVar7 = UIManager.Instance;
                this_00 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Complete) as UI_Char_Awaken_Complete;
                bVar5 = this_00 == null;
                if (bVar5)
                {
                    pUVar7 = UIManager.Instance;
                    this_00 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Complete) as UI_Char_Awaken_Complete;
                    pTVar9 = this_00.transform;
                    pTVar10 = this.transform;
                    pTVar9.parent = pTVar10;
                }
                GStack_420 = pGVar12;
                pGVar12 = GStack_420;
                this_00.SetData(pGVar12);
                this._NKHBHBLILCE_k__BackingField = DJGCFHHJPLL;
                return;
            case eSTATE.TRANS:
            case eSTATE.TRANS_COMPLETE:
                pTVar6 = TableManager.Instance;
                GVar17 = pTVar6.GetGameInfo(0x4963b, 0);
                if ((iVar1) != (GVar17.mValue01))
                {
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Complete);
                    if ((local_120.mLegendType) == (0))
                    {
                        pUVar7 = UIManager.Instance;
                        pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Legend);
                        pUVar7 = UIManager.Instance;
                        this_10 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Char_Trans) as UI_Char_Trans;
                        bVar5 = this_10 == null;
                        if (bVar5)
                        {
                            pUVar7 = UIManager.Instance;
                            this_10 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Char_Trans) as UI_Char_Trans;
                            pTVar9 = this_10.transform;
                            pTVar10 = this.transform;
                            pTVar9.parent = pTVar10;
                        }
                        GStack_720 = pGVar12;
                        this_10.SetData(GStack_720);
                    }
                    else
                    {
                        pUVar7 = UIManager.Instance;
                        pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans);
                        pUVar7 = UIManager.Instance;
                        this_04 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Char_Trans_Legend) as UI_Char_Trans_Legend;
                        bVar5 = this_04 == null;
                        if (bVar5)
                        {
                            pUVar7 = UIManager.Instance;
                            this_04 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Char_Trans_Legend) as UI_Char_Trans_Legend;
                            pTVar9 = this_04.transform;
                            pTVar10 = this.transform;
                            pTVar9.parent = pTVar10;
                        }
                        GStack_7e0 = pGVar12;
                        this_04.SetData(GStack_7e0);
                    }
                    break;
                }
                bVar5 = this.IsValidUltimate();
                if (bVar5)
                {
                    this.SetState(eSTATE.ULTIMATE);
                    break;
                }
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans);
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Legend);
                pUVar7 = UIManager.Instance;
                this_09 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Char_Trans_Complete) as UI_Char_Trans_Complete;
                bVar5 = this_09 == null;
                if (bVar5)
                {
                    pUVar7 = UIManager.Instance;
                    this_09 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Char_Trans_Complete) as UI_Char_Trans_Complete;
                    pTVar9 = this_09.transform;
                    pTVar10 = this.transform;
                    pTVar9.parent = pTVar10;
                }
                GStack_660 = pGVar12;
                pGVar12 = GStack_660;
                this_09.SetData(pGVar12);
                break;
            case eSTATE.ULTIMATE:
                iVar1 = this.FHKHNNOKAMK.mUltimate_transcendence_level;
                pTVar6 = TableManager.Instance;
                GVar17 = pTVar6.GetGameInfo(0x4963d, 0);
                if ((iVar1) < (GVar17.mValue01))
                {
                    pUVar7 = UIManager.Instance;
                    pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Complete);
                    pUVar7 = UIManager.Instance;
                    this_06 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Char_Trans_Ultimate) as UI_Char_Trans_Ultimate;
                    bVar5 = this_06 == null;
                    if (bVar5)
                    {
                        pUVar7 = UIManager.Instance;
                        this_06 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Char_Trans_Ultimate) as UI_Char_Trans_Ultimate;
                        pTVar9 = this_06.transform;
                        pTVar10 = this.transform;
                        pTVar9.parent = pTVar10;
                    }
                    GStack_8a0 = pGVar12;
                    this_06.SetData(GStack_8a0);
                    break;
                }
                pUVar7 = UIManager.Instance;
                pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Ultimate);
                pUVar7 = UIManager.Instance;
                this_09 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Char_Trans_Complete) as UI_Char_Trans_Complete;
                bVar5 = this_09 == null;
                if (bVar5)
                {
                    pUVar7 = UIManager.Instance;
                    this_09 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Char_Trans_Complete) as UI_Char_Trans_Complete;
                    pTVar9 = this_09.transform;
                    pTVar10 = this.transform;
                    pTVar9.parent = pTVar10;
                }
                GStack_960 = pGVar12;
                pGVar12 = GStack_960;
                this_09.SetData(pGVar12);
                break;
        }
        this._NKHBHBLILCE_k__BackingField = DJGCFHHJPLL;
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        this.FHKHNNOKAMK = EANLOPNHBIE;
        if ((this.HCDHMPIPBEL) != (false))
        {
            this.SetState(this._NKHBHBLILCE_k__BackingField);
            return;
        }
        this.HCDHMPIPBEL = true;
        return;
    }

    public bool GetIsValidUltimate()
    {
        bool bVar1;
        TableManager this_00;
        CharacterTableStr GStack_e8;

        this_00 = TableManager.Instance;
        GStack_e8 = this_00.GetCharacterTable(this.FHKHNNOKAMK.mID);
        if (GStack_e8.mLegendType == ELEGEND_CHAR_TYPE.NORMAL || GStack_e8.mLegendType == ELEGEND_CHAR_TYPE.BIRTH)
        {
            bVar1 = ((0x2c) < (this.FHKHNNOKAMK.mLevel)) && ((GStack_e8.mTranscendence) == (2));
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public void SetTabName()
    {
        bool bVar2;
        Transform pTVar3;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        string ppSVar7;

        bVar2 = this.IsValidUltimate();
        pTVar3 = this.LOOBBJGDEEF.Find("Base/Group_Tab/Btn_Tab_4/Background/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        if (bVar2)
        {
            pTVar5 = TableManager.Instance;
            ppSVar7 = "guardianmanage_0202_1";
        }
        else
        {
            pTVar5 = TableManager.Instance;
            ppSVar7 = "guardianmanage_0202";
        }
        pSVar6 = pTVar5.GetDescription(ppSVar7);
        pUVar4.text = pSVar6;
        pTVar3 = this.LOOBBJGDEEF.Find("Base/Group_Tab/Btn_Tab_4/Checkmark/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription(ppSVar7);
        pUVar4.text = pSVar6;
        return;
    }

    public bool IsValidUltimate()
    {
        bool bVar1;
        TableManager this_00;
        CharacterTableStr local_e8;

        this_00 = TableManager.Instance;
        local_e8 = this_00.GetCharacterTable(this.FHKHNNOKAMK.mID);
        if (local_e8.mLegendType == ELEGEND_CHAR_TYPE.NORMAL || local_e8.mLegendType == ELEGEND_CHAR_TYPE.BIRTH)
        {
            bVar1 = ((0x2c) < (this.FHKHNNOKAMK.mLevel)) && ((local_e8.mTranscendence) == (2));
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }
}