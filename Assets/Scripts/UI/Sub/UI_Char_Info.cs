using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Info : BaseSubUI
{
    private UILabel GNJINHONFGN;
    private UILabel JNOCGLGJCKH;
    private UIProgressBar CMAHBDOBENA;
    private UILabel BCNEHLGKABM;
    private Dictionary<GameDefine.ECHAR_STAT_TYPE, Stat> HHDPGKGNDNH;
    private GameObject KNGPIPNDMKL;
    private GameObject BBMIHHJDODE;
    private GameObject NEFBLEOKKNM;
    private GameObject NFCAALGCAMN;
    private GameObject BDPEBNBKDPO;
    private GameObject PNDMPBHPCMJ;
    private UILabel GFGAADFGLEE;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private bool DKDAOMKNAOF;
    private UI_Char_Info_Btn_Collection_Effect JHLLCPPOHNF;

    public struct Stat
    {
        public UILabel mLbValue;
        public UILabel mLbPlus;
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;
        Dictionary<ECHAR_STAT_TYPE, Stat> pDVar6;
        GameObject pGVar8;
        UI_Char_Info_Btn_Collection_Effect pUVar9;
        UIButton pUVar11;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Exp/Btn_Exp/Plus");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Level/Label_Class");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.GNJINHONFGN = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Level/Label_data");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Level");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0125");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Exp/Gauge");
        var pUVar5_pb = pTVar1.GetComponent<UIProgressBar>();
        this.CMAHBDOBENA = pUVar5_pb;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Exp/Label_per");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.BCNEHLGKABM = pUVar2;
        pDVar6 = this.InitStats();
        this.HHDPGKGNDNH = pDVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Exp/Btn_Exp");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, ClickExp);
        pTVar1 = pUVar5.transform;
        pTVar1 = pTVar1.Find("Badge");
        pGVar8 = pTVar1.gameObject;
        this.BDPEBNBKDPO = pGVar8;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_setting/Btn_set");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, ClickSetting);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Skill");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, ClickSkill);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_User");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, ClickUser);
        this.InitStateIcon();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Skill/Label_skill");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0048");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Char_Info_Btn_Collection_Effect");
        pGVar8 = pTVar1.gameObject;
        pUVar9 = pGVar8.AddComponent<UI_Char_Info_Btn_Collection_Effect>();
        this.JHLLCPPOHNF = pUVar9;
        pUVar9.mEvent = CharCollectionEffectClick;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Char_Info_Btn_Conversion");
        pGVar8 = pTVar1.gameObject;
        this.PNDMPBHPCMJ = pGVar8;
        pUVar11 = pGVar8.GetComponent<UIButton>();
        EventDelegate.Set(pUVar11.onClick, ClickConversion);
        this.DKDAOMKNAOF = false;
        return;
    }

    private void InitStateIcon()
    {
        throw new NotImplementedException();
    }

    private void CharCollectionEffectClick()
    {
        throw new NotImplementedException();
    }

    private void ClickConversion()
    {
        throw new NotImplementedException();
    }

    private void ClickExp()
    {
        throw new NotImplementedException();
    }

    private void ClickSetting()
    {
        throw new NotImplementedException();
    }

    private void ClickSkill()
    {
        throw new NotImplementedException();
    }

    private void ClickUser()
    {
        throw new NotImplementedException();
    }

    private Dictionary<ECHAR_STAT_TYPE, Stat> InitStats()
    {
        throw new NotImplementedException();
    }

    internal void SetData(CharacterObj EANLOPNHBIE)
    {
        throw new NotImplementedException();
    }
}