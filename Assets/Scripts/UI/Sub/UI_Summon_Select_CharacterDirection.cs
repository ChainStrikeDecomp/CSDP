using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Summon_Select_CharacterDirection : BaseSubUI
{
    private UIGrid KNLGJKILICE;
    private UIButton OBAFMHOBHAD;
    private UISprite KOJMBPILJIA;
    private UI_Summon CAGAMGOHHOE;
    private UI_Summon_Select_Character ONMNEBKGIHJ;
    private List<GameDefine.CharacterTableStr> GJIMFJJDMGE;
    private GameDefine.CharacterTableStr FNFGNLGLPEC;
    private GameDefine.SummonInfoStr PMKAFBJIKHL;
    private List<UI_Summon_Select_CharacterDirection_Slot> ELMDBLACDAD;
    private UILabel OIPOKLINIBL;
    private readonly int HFNACMHIJFB;
    private readonly int LCLBNBPHENA;

    public void Init(SummonInfoStr KDKDABOMHEC, List<CharacterTableStr> IHIGGLEEMHF, UI_Summon LLHGOKOKLFA, UI_Summon_Select_Character PJPDLDOCJAO)
    {
        int iVar1;
        Transform pTVar3;
        UILabel pUVar4;
        string LNENGBAHBKI;
        TableManager this_00;
        string ppSVar5;
        CharacterTableStr GStack_108;

        this.PMKAFBJIKHL = KDKDABOMHEC;
        this.ONMNEBKGIHJ = PJPDLDOCJAO;
        this.GJIMFJJDMGE = IHIGGLEEMHF;
        this.CAGAMGOHHOE = LLHGOKOKLFA;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Title/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        GStack_108 = this.GJIMFJJDMGE[0];
        LNENGBAHBKI = UIUtilityClass.GetFormatDescription("summon_0143", GStack_108.mCharNameStr);
        pUVar4.text = LNENGBAHBKI;
        iVar1 = this.PMKAFBJIKHL.mId;
        if ((iVar1) == (0x3f3))
        {
            pUVar4 = this.OIPOKLINIBL;
            this_00 = TableManager.Instance;
            ppSVar5 = "summon_0157";
        }
        else
        {
            pUVar4 = this.OIPOKLINIBL;
            if ((iVar1) == (this.LCLBNBPHENA))
            {
                this_00 = TableManager.Instance;
                ppSVar5 = "summon_0159";
            }
            else
            {
                this_00 = TableManager.Instance;
                ppSVar5 = "summon_0144";
            }
        }
        var method_00 = this_00.GetDescription(ppSVar5);
        pUVar4.text = method_00;
        this.FNFGNLGLPEC.mID = -(999);
        this.RefreshSlot();
        this.RefreshSelected();
        return;
    }


    public override void Awake()
    {
        Transform pTVar1;
        UIButton pUVar2;
        UIButton pUVar4;
        UISprite pUVar5;
        UILabel pUVar6;
        TableManager this_00;
        string pSVar7;
        GameObject this_01;
        GameObject this_02;
        UI_Summon_Select_CharacterDirection_Slot item;
        List<EventDelegate> pLVar8;
        int iVar9;
        int iStack_64;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Close");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar8 = pUVar2.onClick;
        EventDelegate.Set(pLVar8, this.OnButtonClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Ok");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.OBAFMHOBHAD = pUVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Ok/Dimmed");
        pUVar5 = pTVar1.GetComponent<UISprite>();
        this.KOJMBPILJIA = pUVar5;
        pLVar8 = this.OBAFMHOBHAD.onClick;
        EventDelegate.Set(pLVar8, this.OnButtonOK);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Ok/Label_Ok");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        pSVar7 = this_00.GetDescription("summon_0141");
        pUVar6.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Info/Label_Info");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        this.OIPOKLINIBL = pUVar6;
        this.ELMDBLACDAD.Clear();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Grid/Sample");
        this_01 = pTVar1.gameObject;
        this_01.AddComponent<UI_Summon_Select_CharacterDirection_Slot>();
        iVar9 = 0;
        while (true)
        {
            if ((this.HFNACMHIJFB) <= (iVar9))
            {
                break;
            }
            pTVar1 = this_01.transform;
            pTVar1 = pTVar1.parent;
            this_02 = UtilityClass.Instantiate(this_01, pTVar1);
            iStack_64 = iVar9;
            pSVar7 = string.Format("slot{0}", iStack_64);
            this_02.name = pSVar7;
            item = this_02.GetComponent<UI_Summon_Select_CharacterDirection_Slot>();
            this.ELMDBLACDAD.Add(item);
            iVar9 = (iVar9) + (1);
        }
        this_01.SetActive(false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Grid");
        var pUVar2_1 = pTVar1.GetComponent<UIGrid>();
        this.KNLGJKILICE = pUVar2_1;
        pUVar2_1.Reposition();
        return;
    }


    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.OnButtonClose();
        return;
    }


    public UI_Summon_Select_CharacterDirection()
    {
        List<UI_Summon_Select_CharacterDirection_Slot> this_00;

        this_00 = new();
        this.ELMDBLACDAD = this_00;
        this.HFNACMHIJFB = 5;
        this.LCLBNBPHENA = 0x3f5;
        return;
    }

    public void OnButtonClose()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Summon_Select_CharacterDirection);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
        return;
    }

    public void OnButtonOK()
    {
        UIManager this_00;
        UI_Summon_Select_CharacterOk this_01;
        UI_Summon LLHGOKOKLFA;
        CharacterTableStr GStack_2e8;
        SummonInfoStr GStack_230;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Summon_Select_CharacterOk) as UI_Summon_Select_CharacterOk;
        var auStack_d8 = this.PMKAFBJIKHL;
        var auStack_190 = this.FNFGNLGLPEC;
        LLHGOKOKLFA = this.CAGAMGOHHOE;
        GStack_230 = auStack_d8;
        GStack_2e8 = auStack_190;
        this_01.Init(GStack_230, GStack_2e8, LLHGOKOKLFA);
        return;
    }

    public void RefreshSelected()
    {
        int iVar1;
        UI_Summon_Select_CharacterDirection_Slot this_00;
        GameObject this_01;
        bool value;
        int index;
        UIButton pUVar3;

        index = 0;
        while (true)
        {
            iVar1 = this.ELMDBLACDAD.Count;
            if ((iVar1) <= (index))
            {
                pUVar3 = this.OBAFMHOBHAD;
                if ((this.FNFGNLGLPEC.mID) < (0))
                {
                    pUVar3.isEnabled = false;
                    this_01 = this.KOJMBPILJIA.gameObject;
                    value = true;
                }
                else
                {
                    pUVar3.isEnabled = true;
                    this_01 = this.KOJMBPILJIA.gameObject;
                    value = false;
                }
                this_01.SetActive(value);
                return;
            }
            this_00 = this.ELMDBLACDAD[index];
            if ((this_00) == (null))
            {
                break;
            }
            this_00.SetSelected((this.FNFGNLGLPEC.mID) == (this_00._PBIOICCOKAP_k__BackingField.mID));
            index = (index) + (1);
        }
    }

    public void RefreshSlot()
    {
        int iVar1;
        UI_Summon_Select_CharacterDirection_Slot this_00;
        GameObject this_01;
        int index;
        CharacterTableStr GStack_1d0;
        CharacterTableStr GStack_118;

        index = 0;
        while (true)
        {
            iVar1 = this.ELMDBLACDAD.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            this_00 = this.ELMDBLACDAD[index];
            if ((this.GJIMFJJDMGE) == (null))
            {
                break;
            }
            iVar1 = this.GJIMFJJDMGE.Count;
            this_01 = this_00.gameObject;
            if ((index) < (iVar1))
            {
                this_01.SetActive(true);
                GStack_118 = this.GJIMFJJDMGE[index];
                GStack_1d0 = GStack_118;
                this_00.SetData(GStack_1d0, this.OnSelectSlot);
            }
            else
            {
                this_01.SetActive(false);
            }
            index = (index) + (1);
        }
    }

    public void OnSelectSlot(CharacterTableStr OAPADMMDIGJ)
    {
        this.FNFGNLGLPEC = OAPADMMDIGJ;
        this.RefreshSelected();
        return;
    }
}