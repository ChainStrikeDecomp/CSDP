using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Levelup : BaseSubUI
{
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private UILabel JNOCGLGJCKH;
    private UIProgressBar CMAHBDOBENA;
    private UIProgressBar FBLEIJEBEGF;
    private UILabel BCNEHLGKABM;
    private readonly int[] DLLLLLCEMLM;
    private Effect MOLCDOICJMO;
    private List<UI_Char_Levelup_Slot> IGBLIAPOKPH;
    private int ALFLONEHFLJ;
    private UILabel PMMGHCAMOFN;

    public struct Effect
    {
        public ParticleSystem[] mPss;
        public UIPlayTween mPt;
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIProgressBar pUVar5;
        List<UI_Char_Levelup_Slot> pLVar7;
        List<EventDelegate> pLVar8;
        Effect UVar9;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Title/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0184");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Label_Level");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0125");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_x");
        var pUVar5_1 = pTVar1.GetComponent<UIButton>();
        pLVar8 = pUVar5_1.onClick;
        EventDelegate.Set(pLVar8, this.ClickClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Label_Level/Label_data");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Exp/Gauge");
        pUVar5 = pTVar1.GetComponent<UIProgressBar>();
        this.CMAHBDOBENA = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Exp/Gauge_Add");
        pUVar5 = pTVar1.GetComponent<UIProgressBar>();
        this.FBLEIJEBEGF = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Exp/Label_per");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.BCNEHLGKABM = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Exp/Btn_Use");
        pUVar5_1 = pTVar1.GetComponent<UIButton>();
        pLVar8 = pUVar5_1.onClick;
        EventDelegate.Set(pLVar8, this.ClickLvUp);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Exp/Btn_Use/Label_Cost");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.PMMGHCAMOFN = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Exp/Btn_Use/Label_Use");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pUVar2.text = pTVar3.GetDescription("guardianmanage_0189");
        pLVar7 = this.InitSlots();
        this.IGBLIAPOKPH = pLVar7;
        UVar9 = this.InitEffect();
        this.MOLCDOICJMO = UVar9;
        return;
    }

    public UI_Char_Levelup()
    {
        int[] array;

        array = new int[4] { 101, 102, 103, 104 };
        this.DLLLLLCEMLM = array;
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Levelup);
        return;
    }

    public void ClickLvUp()
    {
        bool bVar1;
        int iVar2;
        TableManager pTVar3;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        List<ItemTableStr> this_01;
        UI_Char_Levelup_Slot pDVar4;
        NetworkManager this_02;
        HttpData_SetCharLevelUp this_03;
        int index;
        int iVar6;

        pTVar3 = TableManager.Instance;
        var GStack_120 = pTVar3.GetCharacterTable(this.FHKHNNOKAMK.mID);
        var GStack_1e0 = this.FHKHNNOKAMK;
        iVar2 = UIUtilityClass.GetCharMaxLv(GStack_1e0);
        if ((iVar2) == (this.FHKHNNOKAMK.mLevel))
        {
            this_00 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            NIALLLEJJJA = pTVar3.GetDescription("guardianmanage_0221");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        }
        else
        {
            iVar2 = this.GetPrice();
            bVar1 = UIUtilityClass.IsEnoughGoods(GameDefine.EGAME_GOODS_TYPE.GOLD, iVar2);
            if (bVar1)
            {
                this_01 = new();
                index = 0;
                while (true)
                {
                    iVar2 = this.IGBLIAPOKPH.Count;
                    if ((iVar2) <= (index))
                    {
                        break;
                    }
                    iVar6 = 0;
                    while (true)
                    {
                        pDVar4 = this.IGBLIAPOKPH[index];
                        if ((pDVar4.LKEGIGEKDKI) <= (iVar6))
                        {
                            break;
                        }
                        pDVar4 = this.IGBLIAPOKPH[index];
                        var auStack_230 = pDVar4.MPKOBKDEJJH;
                        var GStack_120_1 = auStack_230;
                        this_01.Add(GStack_120_1);
                        iVar6 = (iVar6) + (1);
                    }
                    index = (index) + (1);
                }
                iVar2 = this_01.Count;
                if ((0) < (iVar2))
                {
                    this_02 = NetworkManager.Instance;
                    iVar2 = this.FHKHNNOKAMK.mUID;
                    this_03 = new(iVar2, this_01);
                    this_02.SendPacket<HttpData_SetCharLevelUp>(this_03, this.ReceiveLevelUp, true);
                }
            }
            else
            {
                UIUtilityClass.ShowNotEnoughGoodsPopup(GameDefine.EGAME_GOODS_TYPE.GOLD, null, null);
            }
        }
        return;
    }

    public Effect InitEffect()
    {
        Transform pTVar1;
        UIPlayTween this_00;
        GameObject BGPFPBHEKJL;
        Effect UVar2;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Gauge Fx");
        this_00 = pTVar1.GetComponent<UIPlayTween>();
        UVar2.mPss = this_00.GetComponentsInChildren<ParticleSystem>();
        BGPFPBHEKJL = this_00.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        UVar2.mPt = this_00;
        return UVar2;
    }

    public List<UI_Char_Levelup_Slot> InitSlots()
    {
        List<UI_Char_Levelup_Slot> this_00;
        Transform pTVar1;
        string n;
        GameObject this_01;
        UI_Char_Levelup_Slot item;
        int iVar2;
        int iStack_64;

        this_00 = new();
        iVar2 = 1;
        while (true)
        {
            if ((this.DLLLLLCEMLM.Length) <= ((iVar2) + (-(1))))
            {
                return this_00;
            }
            pTVar1 = this.transform;
            iStack_64 = iVar2;
            n = UtilityClass.StrFormat("Base/Bar_{0}", iStack_64);
            pTVar1 = pTVar1.Find(n);
            this_01 = pTVar1.gameObject;
            if ((this_01) == (null))
            {
                break;
            }
            item = this_01.AddComponent<UI_Char_Levelup_Slot>();
            this_00.Add(item);
            iVar2 = (iVar2) + (1);
        }
        return this_00;
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        int iVar2;
        TableManager pTVar3;
        string LNENGBAHBKI;
        UI_Char_Levelup_Slot this_00;
        int index;
        UILabel this_02;
        int[] pIVar5;
        float LNENGBAHBKI_00;
        ItemTableStr GStack_1d0;
        ItemTableStr local_180;
        CharacterObj GStack_130;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        this.ALFLONEHFLJ = EANLOPNHBIE.mLevel;
        GStack_130 = EANLOPNHBIE;
        this.SetLv(GStack_130, EANLOPNHBIE.mLevel);
        pTVar3 = TableManager.Instance;
        iVar2 = pTVar3.GetNeedExp(EANLOPNHBIE.mID, EANLOPNHBIE.mLevel);
        iVar1 = EANLOPNHBIE.mExp;
        LNENGBAHBKI_00 = UIUtilityClass.CalcUserLevelPercent(iVar1, iVar2, false);
        this.CMAHBDOBENA.value = LNENGBAHBKI_00;
        this_02 = this.BCNEHLGKABM;
        var local_180_1 = Mathf.Max(0.0f, ((LNENGBAHBKI_00) * (100.0f)) + (-(0.05f)));
        LNENGBAHBKI = UtilityClass.StrFormat("{0:F1}%", local_180_1);
        this_02.text = LNENGBAHBKI;
        this.FBLEIJEBEGF.value = 0.0f;
        index = 0;
        while (true)
        {
            iVar2 = this.IGBLIAPOKPH.Count;
            if ((iVar2) <= (index))
            {
                this.SetPrice();
                return;
            }
            this_00 = this.IGBLIAPOKPH[index];
            pTVar3 = TableManager.Instance;
            pIVar5 = this.DLLLLLCEMLM;
            if ((pIVar5) == (null))
            {
                break;
            }
            local_180 = pTVar3.GetItemInfo(pIVar5[index]);
            GStack_1d0 = local_180;
            this_00.Init(this, GStack_1d0, this.UpdateNextInfo);
            index = (index) + (1);
        }
    }

    public void SetPrice()
    {
        string LNENGBAHBKI;
        UILabel this_00;
        int local_24;

        this_00 = this.PMMGHCAMOFN;
        local_24 = this.GetPrice();
        LNENGBAHBKI = Inlined.FUN_024e6208(local_24, "N0");
        this_00.text = LNENGBAHBKI;
        return;
    }

    public int GetPrice()
    {
        int iVar1;
        UI_Char_Levelup_Slot this_00;
        int iVar2;
        int index;

        index = 0;
        iVar2 = 0;
        while (true)
        {
            iVar1 = this.IGBLIAPOKPH.Count;
            if ((iVar1) <= (index))
            {
                return iVar2;
            }
            this_00 = this.IGBLIAPOKPH[index];
            if ((this_00) == (null))
            {
                break;
            }
            iVar1 = this_00.GetPrice();
            iVar2 = (iVar1) + (iVar2);
            index = (index) + (1);
        }
        return 0;
    }

    public void UpdateNextInfo()
    {
        CharacterObj pGVar1;
        float LNENGBAHBKI;
        int iVar2;
        int iVar3;
        TableManager pTVar4;
        string LNENGBAHBKI_00;
        UI_Char_Levelup_Slot pUVar5;
        int uVar7;
        int OMAHPJCPLCM;
        UILabel this_00;
        int iVar8;
        float fVar9;
        CharacterObj GStack_430;
        CharacterObj GStack_370;
        CharacterObj GStack_2b0;
        CharacterObj GStack_1f0;
        CharacterTableStr GStack_130;

        uVar7 = 0;
        iVar8 = 0;
        while (true)
        {
            iVar2 = this.IGBLIAPOKPH.Count;
            if ((iVar2) <= (uVar7))
            {
                break;
            }
            pUVar5 = this.IGBLIAPOKPH[uVar7];
            iVar2 = pUVar5.GetAddedExp();
            iVar8 = (iVar2) + (iVar8);
            uVar7 = (uVar7) + (1);
        }
        OMAHPJCPLCM = this.FHKHNNOKAMK.mLevel;
        iVar3 = this.FHKHNNOKAMK.mExp;
        pGVar1 = this.FHKHNNOKAMK;
        pTVar4 = TableManager.Instance;
        GStack_130 = pTVar4.GetCharacterTable(this.FHKHNNOKAMK.mID);
        iVar8 = (iVar3) + (iVar8);
        while (true)
        {
            GStack_2b0 = pGVar1;
            iVar2 = UIUtilityClass.GetCharMaxLv(GStack_2b0);
            if ((iVar2) <= (OMAHPJCPLCM))
            {
                break;
            }
            pTVar4 = TableManager.Instance;
            iVar2 = pTVar4.GetNeedExp(this.FHKHNNOKAMK.mID, OMAHPJCPLCM);
            iVar3 = (iVar8) - (iVar2);
            if ((iVar8) < (iVar2))
            {
                break;
            }
            OMAHPJCPLCM = (OMAHPJCPLCM) + (1);
            GStack_1f0 = pGVar1;
            iVar2 = UIUtilityClass.GetCharMaxLv(GStack_1f0);
            iVar8 = 0;
            if ((OMAHPJCPLCM) != (iVar2))
            {
                iVar8 = iVar3;
            }
        }
        this.ALFLONEHFLJ = OMAHPJCPLCM;
        GStack_370 = pGVar1;
        this.SetLv(GStack_370, OMAHPJCPLCM);
        pTVar4 = TableManager.Instance;
        iVar2 = pTVar4.GetNeedExp(this.FHKHNNOKAMK.mID, OMAHPJCPLCM);
        GStack_430 = pGVar1;
        iVar3 = UIUtilityClass.GetCharMaxLv(GStack_430);
        fVar9 = 1.0f;
        if ((iVar3) != (this.FHKHNNOKAMK.mLevel))
        {
            iVar2 = Mathf.Max(1, iVar2);
            iVar3 = this.FHKHNNOKAMK.mLevel;
            fVar9 = ((iVar8) / ((float)iVar2)) + ((OMAHPJCPLCM) - (iVar3));
        }
        LNENGBAHBKI = 1.0f;
        if ((OMAHPJCPLCM) <= (iVar3))
        {
            LNENGBAHBKI = fVar9;
        }
        if ((this.FBLEIJEBEGF) != (null))
        {
            this.FBLEIJEBEGF.value = LNENGBAHBKI;
            this_00 = this.BCNEHLGKABM;
            LNENGBAHBKI_00 = UtilityClass.StrFormat("{0:F1}%", Mathf.Max(0.0f, ((fVar9) * (100.0f)) + (-(0.05f))));
            this_00.text = LNENGBAHBKI_00;
            uVar7 = 0;
            while (true)
            {
                iVar2 = this.IGBLIAPOKPH.Count;
                if ((iVar2) <= (uVar7))
                {
                    this.SetPrice();
                    return;
                }
                pUVar5 = this.IGBLIAPOKPH[uVar7];
                if ((pUVar5) == (null))
                {
                    break;
                }
                pUVar5.SetBlock();
                uVar7 = (uVar7) + (1);
            }
        }
    }

    public void ReceiveLevelUp(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        UserInfo pUVar4;
        Dictionary<string, object> DGHADNOFDPD;
        List<int> this_00;
        UI_Char_Levelup_Slot pDVar5;
        IEnumerator routine;
        int index;
        int iVar6;
        CharacterObj GStack_360;
        CharacterObj GStack_2a0;
        CharacterObj GStack_1e0;

        bVar2 = GDCDAPAAKAG.ContainsKey("char");
        if (!(bVar2))
        {
            return;
        }
        pUVar4 = UserInfo.Instance;
        DGHADNOFDPD = GDCDAPAAKAG["char"] as Dictionary<string, object>;
        GStack_1e0 = pUVar4.UpdateCharacter(DGHADNOFDPD);
        var auStack_120 = GStack_1e0;
        this_00 = new();
        index = 0;
        do
        {
            iVar3 = this.IGBLIAPOKPH.Count;
            if ((iVar3) <= (index))
            {
                pUVar4 = UserInfo.Instance;
                if ((pUVar4) != (null))
                {
                    pUVar4.RemoveItems(this_00);
                    if ((this.FBLEIJEBEGF) != (null))
                    {
                        this.FBLEIJEBEGF.value = 0.0f;
                        GStack_2a0 = this.FHKHNNOKAMK;
                        GStack_360 = auStack_120;
                        routine = this.StartEffect(GStack_2a0, GStack_360);
                        this.StartCoroutine(routine);
                        bVar2 = EditorGameOption.IsValid_HiveModule;
                        if (bVar2)
                        {
                            MarketAnalytics.SendEvent(MarketAnalytics.Event.First_Exp_Potion);
                        }
                        return;
                    }
                }
            }
            iVar6 = 0;
            while (true)
            {
                pDVar5 = this.IGBLIAPOKPH[index];
                if ((pDVar5.LKEGIGEKDKI) <= (iVar6))
                {
                    break;
                }
                pDVar5 = this.IGBLIAPOKPH[index];
                this_00.Add(pDVar5.MPKOBKDEJJH.mTableID);
                iVar6 = (iVar6) + (1);
            }
            index = (index) + (1);
        } while (true);
    }

    public void SetLv(CharacterObj EANLOPNHBIE, int NIJBKGIKGEP)
    {
        TableManager this_00;
        string LNENGBAHBKI;
        UILabel this_01;
        UILabel this_02;
        Color CVar2;
        CharacterObj GStack_1f0;
        CharacterTableStr GStack_130;
        int local_48;
        int local_44;

        this_00 = TableManager.Instance;
        GStack_130 = this_00.GetCharacterTable(EANLOPNHBIE.mID);
        this_02 = this.JNOCGLGJCKH;
        local_44 = NIJBKGIKGEP;
        GStack_1f0 = EANLOPNHBIE;
        local_48 = UIUtilityClass.GetCharMaxLv(GStack_1f0);
        LNENGBAHBKI = UtilityClass.StrFormat_1("{0}/{1}", local_44, local_48);
        this_02.text = LNENGBAHBKI;
        this_01 = this.JNOCGLGJCKH;
        CVar2 = this.GetColor((EANLOPNHBIE.mLevel) != (NIJBKGIKGEP));
        this_01.color = CVar2;
        return;
    }

    public Color GetColor(bool BGICNLIHNAB)
    {
        Color CVar3;
        Color local_20;

        if (BGICNLIHNAB)
        {
            local_20 = new(0.6156863f, 0.9647059f, 0.1176471f);
        }
        else
        {
            local_20 = Color.white;
        }
        CVar3 = local_20;
        return CVar3;
    }

    public IEnumerator StartEffect(CharacterObj curCharObj, CharacterObj nextCharObj)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        int iVar2 = 0;
        bool bVar4;
        int iVar5;
        UIManager pUVar6;
        TableManager pTVar7;
        string pSVar9;
        GameObject BGPFPBHEKJL;
        UI_Char this_00;
        UI_Char_Levelup this_01;
        UIProgressBar this_02;
        UILabel pUVar12;
        UIPlayTween pUVar13;
        ParticleSystem[] pPVar14;
        int uVar15;
        float fVar16;
        float fVar17;
        CharacterObj GStack_128_2;
        CharacterObj GStack_2a8;
        CharacterObj aiStack_368;
        CharacterObj GStack_428;
        CharacterTableStr GStack_128;

        int FCMOIGKAKBJ = 0;
        int CGJOJMAFMHB = 0;
        int HDPKILILAME = 0;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            this_01 = this;
            if ((iVar1) == (1) || (iVar1) == (2))
            {
                // this is mangled, to allow step 2 of the coroutine to skip into the middle of the nested loop
                // it's a ridiculous requirement!!
                var skipForward = false;
                DKPPOLODFOJ = -(1);
                if ((iVar1) == (1))
                {
                    pUVar6 = UIManager.Instance;
                    pUVar6.DontBack = true;
                    iVar5 = nextCharObj.mExp;
                    FCMOIGKAKBJ = curCharObj.mLevel;
                    CGJOJMAFMHB = iVar5;
                    pTVar7 = TableManager.Instance;
                    GStack_128 = pTVar7.GetCharacterTable(curCharObj.mID);
                }
                else
                {
                    skipForward = true;
                }
            //LAB_01edde1c:
                do
                {
                    if (!skipForward)
                    {
                        pTVar7 = TableManager.Instance;
                        iVar5 = pTVar7.GetNeedExp(curCharObj.mID, FCMOIGKAKBJ);
                        HDPKILILAME = iVar5;
                        if ((iVar5) == (0))
                        {
                            GStack_128_2 = nextCharObj;
                            GStack_2a8 = GStack_128_2;
                            this_01.SetData(GStack_2a8);
                            pUVar6 = UIManager.Instance;
                            this_00 = pUVar6.GetCurrentMainUI() as UI_Char;
                            aiStack_368 = nextCharObj;
                            GStack_428 = aiStack_368;
                            this_00.Refresh(GStack_428, false);
                            pUVar6 = UIManager.Instance;
                            pUVar6.DontBack = false;
                            bVar4 = false;
                            goto _continue;
                        }
                        SoundHelper.Play("se_ui_reinforce_gauge", 0.0f);
                    }
                    skipForward = false;
                    if ((FCMOIGKAKBJ) == (nextCharObj.mLevel))
                    {
                        iVar1 = CGJOJMAFMHB;
                        fVar17 = HDPKILILAME;
                        fVar16 = this_01.CMAHBDOBENA.value;
                        fVar17 = Mathf.Min(((iVar1) / (fVar17)) - (fVar16), 0.05f);
                    }
                    else
                    {
                        fVar17 = 0.05f;
                    }
                    this_02 = this_01.CMAHBDOBENA;
                    fVar16 = this_02.value;
                    this_02.value = (fVar17) + (fVar16);
                    pUVar12 = this_01.BCNEHLGKABM;
                    fVar17 = this_01.CMAHBDOBENA.value;
                    pSVar9 = UtilityClass.StrFormat("{0:F1}%", Mathf.Max(0.0f, ((fVar17) * (100.0f)) + (-(0.05f))));
                    pUVar12.text = pSVar9;
                    bVar4 = UtilityClass.GetMouseButtonDown();
                    if (bVar4)
                    {
                        FCMOIGKAKBJ = nextCharObj.mLevel;
                        this_01.CMAHBDOBENA.value = (CGJOJMAFMHB) / ((float)CGJOJMAFMHB);
                    }
                    else
                    {
                        fVar17 = this_01.CMAHBDOBENA.value;
                        if ((fVar17) < (1.0))
                        {
                            if ((FCMOIGKAKBJ) != (nextCharObj.mLevel))
                            {
                                HNDLHAEMIJF = null;
                                DKPPOLODFOJ = 2;
                                bVar4 = true;
                                goto _continue;
                            }
                            var fStack_64 = (CGJOJMAFMHB) / (HDPKILILAME);
                            fVar17 = this_01.CMAHBDOBENA.value;
                            bVar4 = Inlined.CompareFloat(fStack_64, fVar17);
                            if (!(bVar4))
                            {
                                HNDLHAEMIJF = null;
                                DKPPOLODFOJ = 2;
                                bVar4 = true;
                                goto _continue;
                            }
                        }
                        else
                        {
                            pUVar13 = this_01.MOLCDOICJMO.mPt;
                            BGPFPBHEKJL = pUVar13.gameObject;
                            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                            pUVar13 = this_01.MOLCDOICJMO.mPt;
                            pUVar13.Play(true);
                            uVar15 = 0;
                            while (true)
                            {
                                pPVar14 = this_01.MOLCDOICJMO.mPss;
                                if ((pPVar14.Length) <= (uVar15))
                                {
                                    break;
                                }
                                pPVar14 = this_01.MOLCDOICJMO.mPss;
                                pPVar14[uVar15].Play();
                                uVar15 = (uVar15) + (1);
                            }
                            SoundHelper.Play("se_ui_reinforce", 0.0f);
                        }
                    }
                    iVar1 = FCMOIGKAKBJ;
                    iVar2 = nextCharObj.mLevel;
                    if ((iVar1) < (iVar2))
                    {
                        FCMOIGKAKBJ = (iVar1) + (1);
                        pUVar12 = this_01.JNOCGLGJCKH;
                        var GStack_128_1 = curCharObj;
                        var GStack_1e8 = GStack_128_1;
                        var iStack_48 = UIUtilityClass.GetCharMaxLv(GStack_1e8);
                        pSVar9 = UtilityClass.StrFormat_1("{0}/{1}", (iVar1) + (1), iStack_48);
                        pUVar12.text = pSVar9;
                        this_01.CMAHBDOBENA.value = 0.0f;
                        // i'm leaving this commented here to be cautious, but i am pretty sure the if conditional means this will always return to the `do` anyway.
                        //goto LAB_01edde1c;
                    }
                } while ((iVar2) != (iVar1));
                GStack_128_2 = nextCharObj;
                GStack_2a8 = GStack_128_2;
                this_01.SetData(GStack_2a8);
                pUVar6 = UIManager.Instance;
                this_00 = pUVar6.GetCurrentMainUI() as UI_Char;
                aiStack_368 = nextCharObj;
                GStack_428 = aiStack_368;
                this_00.Refresh(GStack_428, false);
                pUVar6 = UIManager.Instance;
                pUVar6.DontBack = false;
                bVar4 = false;
            }
            else
            {
                bVar4 = false;
                if ((iVar1) == (0))
                {
                    bVar4 = true;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                }
            }
        _continue:
            if (bVar4)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public long GetNeedExp()
    {
        int iVar1;
        TableManager pTVar2;
        UI_Char_Levelup_Slot this_00;
        int index;
        int OMAHPJCPLCM;
        long lVar3;
        CharacterObj GStack_1e0;
        CharacterTableStr GStack_120;

        pTVar2 = TableManager.Instance;
        GStack_120 = pTVar2.GetCharacterTable(this.FHKHNNOKAMK.mID);
        OMAHPJCPLCM = this.FHKHNNOKAMK.mLevel;
        lVar3 = 0;
        while (true)
        {
            var GStack_120_1 = this.FHKHNNOKAMK;
            GStack_1e0 = GStack_120_1;
            iVar1 = UIUtilityClass.GetCharMaxLv(GStack_1e0);
            if ((iVar1) <= (OMAHPJCPLCM))
            {
                break;
            }
            pTVar2 = TableManager.Instance;
            iVar1 = pTVar2.GetNeedExp(this.FHKHNNOKAMK.mID, OMAHPJCPLCM);
            lVar3 = (lVar3) + (iVar1);
            OMAHPJCPLCM = (OMAHPJCPLCM) + (1);
        }
        index = 0;
        lVar3 = (lVar3) - (this.FHKHNNOKAMK.mExp);
        while (true)
        {
            iVar1 = this.IGBLIAPOKPH.Count;
            if ((iVar1) <= (index))
            {
                return lVar3;
            }
            this_00 = this.IGBLIAPOKPH[index];
            if ((this_00) == (null))
            {
                break;
            }
            iVar1 = this_00.GetAddedExp();
            lVar3 = (lVar3) - (iVar1);
            index = (index) + (1);
        }
        return 0;
    }

    public bool IsMaxLv()
    {
        int iVar1;
        int iVar2;
        CharacterObj GStack_1b0;

        iVar1 = this.ALFLONEHFLJ;
        var auStack_f0 = this.FHKHNNOKAMK;
        GStack_1b0 = auStack_f0;
        iVar2 = UIUtilityClass.GetCharMaxLv(GStack_1b0);
        return (iVar1) == (iVar2);
    }
}