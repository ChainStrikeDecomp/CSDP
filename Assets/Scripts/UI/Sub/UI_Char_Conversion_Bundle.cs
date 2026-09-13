using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Conversion_Bundle : BaseSubUI
{
    private Dictionary<int, UIToggle> CHBCLNIDENB;
    private UILabel OIKMHECMEOL;
    private UILabel ICOLIIPFKGN;
    private UILabel HALMDLIPFPN;
    private GameObject ELNAPIGGEGM;
    private List<GameDefine.CharacterObj> NCBPLGFHOJA;

    public enum eSTATE
    {
        POSSIBLE = 0,
        HAS_LOCKED_EQUIP = 1,
        CANNOT = 2
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;
        GameObject pGVar7;
        int key;
        List<EventDelegate> pLVar8;
        int iStack_64;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Base/Title/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0279");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        key = 0;
        do
        {
            iStack_64 = key;
            pSVar4 = UtilityClass.StrFormat("Group_Tween/Group_Check_List/Group_List/Toggle{0:D2}", iStack_64);
            pTVar1 = pTVar1.Find(pSVar4);
            var pUVar5_1 = pTVar1.GetComponent<UIToggle>();
            this.CHBCLNIDENB.Add(key, pUVar5_1);
            pLVar8 = pUVar5_1.onChange;
            EventDelegate.Set(pLVar8, this.SearchGuardians);
            key = (key) + (1);
            pTVar1 = this.transform;
        } while ((key) != (6));
        pTVar1 = pTVar1.Find("Group_Tween/Group_Check_List/Group_List/Toggle03/Background/Label_Num");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0282");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Check_List/Group_List/Toggle04/Background/Label_Num");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0270");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Check_List/Group_List/Toggle05/Background/Label_Num");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0271");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Total/Label_Text01");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0272");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Total/Label_Text02");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0283");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Total/Label_Text03");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("refinery_0021");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Total/Label_Text01/Label_Num");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.OIKMHECMEOL = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Total/Label_Text02/Label_Num");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.ICOLIIPFKGN = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Group_Total/Label_Text03/Label_Num");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.HALMDLIPFPN = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/UI_Char_Enchant_Bundle_Button_Enchant/Label_Sell");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0280");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/UI_Char_Enchant_Bundle_Button_Enchant");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar8 = pUVar5.onClick;
        EventDelegate.Set(pLVar8, this.OpenPopupList);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/Base/Btn_x");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar8 = pUVar5.onClick;
        EventDelegate.Set(pLVar8, this.CustomBackFunction);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Tween/UI_Char_Enchant_Bundle_Button_Enchant/Dim");
        pGVar7 = pTVar1.gameObject;
        this.ELNAPIGGEGM = pGVar7;
        this.Load();
        this.SearchGuardians();
        return;
    }


    public override void CustomBackFunction()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Bundle);
        return;
    }


    public UI_Char_Conversion_Bundle()
    {
        CHBCLNIDENB = new();
        NCBPLGFHOJA = new();
        return;
    }

    public void Load()
    {
        bool bVar1;
        int iVar2;
        string value;
        UIToggle pUVar3;
        SellChosen this_00;
        int iVar4;

        value = LocalPlayerData.GetString(LocalPlayerData.Type.CONVERSION_GUARDIANS);
        bVar1 = string.IsNullOrEmpty(value);
        if (!(bVar1))
        {
            iVar2 = value.Length;
            if ((6) < (iVar2))
            {
                this_00 = JsonUtility.FromJson<SellChosen>(value);
                iVar4 = 0;
                while (true)
                {
                    iVar2 = this_00.mChosenDatas.Count;
                    if ((iVar2) <= (iVar4))
                    {
                        return;
                    }
                    pUVar3 = this.CHBCLNIDENB[iVar4];
                    if ((this_00.mChosenDatas) == (null))
                    {
                        break;
                    }
                    bVar1 = this_00.mChosenDatas[iVar4];
                    pUVar3.value = bVar1;
                    iVar4 = (iVar4) + (1);
                }
            }
        }
        iVar4 = 0;
        while (true)
        {
            pUVar3 = this.CHBCLNIDENB[iVar4];
            if ((pUVar3) == (null))
            {
                break;
            }
            pUVar3.value = (iVar4) == (0);
            iVar4 = (iVar4) + (1);
            if ((iVar4) == (6))
            {
                return;
            }
        }
    }

    public void OpenPopupList()
    {
        string AACDGMKJPIM;
        int iVar2;
        UserInfo this_00;
        CommonMessageBox this_01;
        TableManager this_02;
        string NIALLLEJJJA;
        UIManager this_03;
        UI_Char_Conversion_Bundle_List this_04;
        int index;
        List<CharacterObj> this_07;
        int iVar5;
        List<CharacterObj> pLVar6;
        CharacterObj GStack_110;

        index = 0;
        iVar5 = 0;
        while (true)
        {
            iVar2 = this.NCBPLGFHOJA.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            this_07 = this.NCBPLGFHOJA;
            GStack_110 = this_07[index];
            iVar2 = this.GetCalculateNeedGold(GStack_110.mUID);
            iVar5 = (iVar2) + (iVar5);
            index = (index) + (1);
        }
        this_00 = UserInfo.Instance;
        iVar2 = this_00.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.GOLD);
        if ((iVar5) <= (iVar2))
        {
            this_03 = UIManager.Instance;
            if ((this_03) != (null))
            {
                this_04 = this_03.CreateSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Bundle_List) as UI_Char_Conversion_Bundle_List;
                pLVar6 = this.NCBPLGFHOJA;
                this_04.FKMGCHPHCGI = pLVar6;
                this_04.MLGGBJFANOP = this.SearchGuardians;
                this_04.HGIINHOMBEM = this.SearchGuardians;
                this_04.InitButtons();
                this_04.InitScrollView();
                return;
            }
        }
        this_01 = CommonMessageBox.Instance;
        this_02 = TableManager.Instance;
        if ((this_02) != (null))
        {
            NIALLLEJJJA = this_02.GetDescription("common_msg0009");
            AACDGMKJPIM = string.Empty;
            if ((this_01) != (null))
            {
                this_01.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (HAIGDEJKPGC) =>
                {
                    UIManager this_00;
                    UI_Shop this_01;
                    if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                    {
                        this_00 = UIManager.Instance;
                        this_01 = this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Shop) as UI_Shop;
                        this_01.Init(UI_Shop.TabType.ChargeGoods, false);
                        this_01.SetFocus(1.0f);
                        return;
                    }
                    return;
                });
                return;
            }
        }
    }

    public void SearchGuardians()
    {
        bool bVar2;
        UI_Char_Conversion_Bundle.eSTATE UVar3;
        int iVar4;
        UserInfo pUVar5;
        CharacterObj[] collection;
        UIToggle pUVar6;
        List<EquipmentObj> this_00;
        string pSVar8;
        TableManager pTVar9;
        GameObject BGPFPBHEKJL;
        int iVar12;
        int iVar13;
        List<CharacterObj> pLVar14;
        UILabel pUVar15;
        int iVar17;
        CharacterObj GStack_298;
        CharacterTableStr GStack_1d8;
        CharacterObj GStack_120;

        this.Save();
        this.NCBPLGFHOJA.Clear();
        pLVar14 = this.NCBPLGFHOJA;
        pUVar5 = UserInfo.Instance;
        collection = pUVar5.GetCharObjs();
        pLVar14.AddRange(collection);
        iVar12 = 0;
        do
        {
            iVar4 = this.NCBPLGFHOJA.Count;
            if ((iVar4) <= (iVar12))
            {
                pLVar14 = this.NCBPLGFHOJA;
                pLVar14.Sort((CharacterObj NNBNKELCMMO, CharacterObj JPALGLKAIBG) =>
                {
                    int iVar1;
                    TableManager pTVar2;
                    bool uVar5;
                    int piVar7;

                    pTVar2 = TableManager.Instance;
                    var GStack_278 = pTVar2.GetCharacterTable(NNBNKELCMMO.mID);
                    var auStack_108 = GStack_278;
                    pTVar2 = TableManager.Instance;
                    var GStack_330 = pTVar2.GetCharacterTable(JPALGLKAIBG.mID);
                    var auStack_1c0 = GStack_330;
                    uVar5 = auStack_108.mLegendType.Equals(auStack_1c0.mLegendType);
                    if (!uVar5)
                    {
                        iVar1 = auStack_108.mLegendType.CompareTo(auStack_1c0.mLegendType);
                    }
                    else
                    {
                        uVar5 = Inlined.FUN_012402dc(auStack_108.mIsAwaken, auStack_1c0.mIsAwaken);
                        if (!uVar5)
                        {
                            iVar1 = Inlined.FUN_012403e4(auStack_108.mIsAwaken, auStack_1c0.mIsAwaken);
                        }
                        else
                        {
                            uVar5 = Inlined.FUN_01241938(auStack_108.mGrade, auStack_1c0.mGrade);
                            if (!uVar5)
                            {
                                iVar1 = Inlined.FUN_012418a4(auStack_108.mGrade, auStack_1c0.mGrade);
                            }
                            else
                            {
                                piVar7 = JPALGLKAIBG.mLevel;
                                uVar5 = Inlined.FUN_024e61bc(NNBNKELCMMO.mLevel, piVar7);
                                if (!uVar5)
                                {
                                    iVar1 = NNBNKELCMMO.mLevel;
                                }
                                else
                                {
                                    piVar7 = JPALGLKAIBG.mEnchant_level;
                                    uVar5 = Inlined.FUN_024e61bc(NNBNKELCMMO.mEnchant_level, piVar7);
                                    if (uVar5)
                                    {
                                        return 0;
                                    }
                                    iVar1 = NNBNKELCMMO.mEnchant_level;
                                }
                                iVar1 = Inlined.FUN_024e6118(piVar7, iVar1);
                            }
                        }
                    }
                    return iVar1;
                });
                pUVar15 = this.OIKMHECMEOL;
                pSVar8 = UtilityClass.StrFormat("{0:N0}", this.NCBPLGFHOJA.Count);
                pUVar15.text = pSVar8;
                iVar12 = 0;
                iVar17 = 0;
                iVar13 = 0;
                while (true)
                {
                    iVar4 = this.NCBPLGFHOJA.Count;
                    if ((iVar4) <= (iVar12))
                    {
                        pUVar15 = this.HALMDLIPFPN;
                        pSVar8 = string.Format("{0:N0}", iVar13);
                        pUVar15.text = pSVar8;
                        pUVar15 = this.ICOLIIPFKGN;
                        pSVar8 = string.Format("{0:N0}", iVar17);
                        pUVar15.text = pSVar8;
                        BGPFPBHEKJL = this.ELNAPIGGEGM;
                        iVar4 = this.NCBPLGFHOJA.Count;
                        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar4) == (0));
                        return;
                    }
                    var pUVar16_1 = this.NCBPLGFHOJA;
                    GStack_120 = pUVar16_1[iVar12];
                    iVar4 = this.GetCalculateNeedGold(GStack_120.mUID);
                    pTVar9 = TableManager.Instance;
                    if ((this.NCBPLGFHOJA) == (null))
                    {
                        break;
                    }
                    iVar13 = (iVar4) + (iVar13);
                    GStack_298 = this.NCBPLGFHOJA[iVar12];
                    GStack_1d8 = pTVar9.GetCharacterTable(GStack_298.mID);
                    iVar12 = (iVar12) + (1);
                    iVar17 = (GStack_1d8.mChangeSoulStone) + (iVar17);
                }
            }
            pTVar9 = TableManager.Instance;
            GStack_120 = this.NCBPLGFHOJA[iVar12];
            GStack_1d8 = pTVar9.GetCharacterTable(GStack_120.mID);
            var uVar1 = GStack_1d8.mGrade;
            var pUVar16 = this.NCBPLGFHOJA;
            GStack_298 = pUVar16[iVar12];
            UVar3 = this.IsAbleToConversion(GStack_298.mUID);
            if (((uVar1) == (6)) || ((UVar3) != (eSTATE.POSSIBLE)))
            {
                iVar13 = (iVar12) + (-(1));
                this.NCBPLGFHOJA.RemoveAt(iVar12);
            }
            else
            {
                pUVar6 = this.CHBCLNIDENB[0];
                bVar2 = pUVar6.value;
                if (((uVar1) == (3)) && (!(bVar2)))
                {
                    iVar13 = (iVar12) + (-(1));
                    this.NCBPLGFHOJA.RemoveAt(iVar12);
                    iVar12 = (iVar13) + (1);
                    continue;
                }
                pUVar6 = this.CHBCLNIDENB[1];
                bVar2 = pUVar6.value;
                if (((uVar1) == (4)) && (!(bVar2)))
                {
                    iVar13 = (iVar12) + (-(1));
                    this.NCBPLGFHOJA.RemoveAt(iVar12);
                    iVar12 = (iVar13) + (1);
                    continue;
                }
                pUVar6 = this.CHBCLNIDENB[2];
                bVar2 = pUVar6.value;
                if (((uVar1) == (5)) && (!(bVar2)))
                {
                    iVar13 = (iVar12) + (-(1));
                    this.NCBPLGFHOJA.RemoveAt(iVar12);
                    iVar12 = (iVar13) + (1);
                    continue;
                }
                pUVar6 = this.CHBCLNIDENB[3];
                bVar2 = pUVar6.value;
                if (!(bVar2))
                {
                    GStack_120 = this.NCBPLGFHOJA[iVar12];
                    if ((0) < (GStack_120.mEnchant_level))
                    {
                        iVar13 = (iVar12) + (-(1));
                        this.NCBPLGFHOJA.RemoveAt(iVar12);
                        iVar12 = (iVar13) + (1);
                        continue;
                    }
                }
                pUVar6 = this.CHBCLNIDENB[4];
                bVar2 = pUVar6.value;
                if (!(bVar2))
                {
                    GStack_120 = this.NCBPLGFHOJA[iVar12];
                    if ((1) < (GStack_120.mLevel))
                    {
                        iVar13 = (iVar12) + (-(1));
                        this.NCBPLGFHOJA.RemoveAt(iVar12);
                        iVar12 = (iVar13) + (1);
                        continue;
                    }
                }
                pUVar6 = this.CHBCLNIDENB[5];
                bVar2 = pUVar6.value;
                iVar13 = iVar12;
                if (!(bVar2))
                {
                    pUVar5 = UserInfo.Instance;
                    GStack_120 = this.NCBPLGFHOJA[iVar12];
                    this_00 = pUVar5.GetInstalledEquips(GStack_120.mUID);
                    iVar4 = this_00.Count;
                    if ((iVar4) < (1))
                    {
                        pUVar5 = UserInfo.Instance;
                        GStack_120 = this.NCBPLGFHOJA[iVar12];
                        var GStack_298_1 = pUVar5.GetEquipCostumeStr(GStack_120.mUID);
                        if ((GStack_298_1.mTableID) < (1))
                        {
                            iVar12 = (iVar13) + (1);
                            continue;
                        }
                    }
                    iVar13 = (iVar12) + (-(1));
                    this.NCBPLGFHOJA.RemoveAt(iVar12);
                    iVar12 = (iVar13) + (1);
                    continue;
                }
            }
            iVar12 = (iVar13) + (1);
        } while (true);
    }

    public int GetCalculateNeedGold(int BPEEGAMCDDK)
    {
        UserInfo this_00;
        TableManager pTVar1;
        CharGradeTable GStack_238;
        CharacterTableStr GStack_1b8;
        CharacterObj GStack_100;

        this_00 = UserInfo.Instance;
        GStack_100 = this_00.GetCharObj(BPEEGAMCDDK);
        pTVar1 = TableManager.Instance;
        GStack_1b8 = pTVar1.GetCharacterTable(GStack_100.mID);
        pTVar1 = TableManager.Instance;
        GStack_238 = pTVar1.GetCharGradeTable(GStack_1b8.mBorn_grade, GStack_1b8.mGrade, GStack_1b8.mAttackRangeTableID, GStack_1b8.mLegendType);
        return GStack_238.mCha_gold_price;
    }

    public eSTATE IsAbleToConversion(int BPEEGAMCDDK)
    {
        bool uVar1;
        UI_Char_Conversion_Bundle.eSTATE UVar2;
        int iVar3;
        UserInfo pUVar4;
        TableManager this_00;
        List<EquipmentObj> this_01;
        int index;
        UserInfoObj GStack_360;
        CharacterTableStr GStack_1d8;

        pUVar4 = UserInfo.Instance;
        var iStack_120 = pUVar4.GetCharObj(BPEEGAMCDDK);
        this_00 = TableManager.Instance;
        if ((this_00) != (null))
        {
            GStack_1d8 = this_00.GetCharacterTable(iStack_120.mID);
            uVar1 = iStack_120.Equals(new CharacterObj());
            UVar2 = eSTATE.CANNOT;
            if ((((2) < (GStack_1d8.mBorn_grade)) && ((GStack_1d8.mMaterial_type) == (0))) && ((!uVar1) != false))
            {
                pUVar4 = UserInfo.Instance;
                GStack_360 = pUVar4.UserInfoObj;
                if ((((GStack_360.mRepresentative) == (iStack_120.mUID)) || ((iStack_120.mIs_lock) != false)) || (((iStack_120.mExpeditionState) != (0)) || (((iStack_120.mBattle_deck) != false) || ((iStack_120.mGuild_battle_deck) != false))))
                {
                    UVar2 = eSTATE.CANNOT;
                }
                else
                {
                    UVar2 = eSTATE.CANNOT;
                    if (((GStack_1d8.mCombination) != (1)) && ((GStack_1d8.mLegendType) == (0)) && iStack_120.mLobbyCharNum == 0)
                    {
                        pUVar4 = UserInfo.Instance;
                        this_01 = pUVar4.GetInstalledEquips(BPEEGAMCDDK);
                        index = 0;
                        EquipmentObj GStack_360_2 = new();
                        do
                        {
                            iVar3 = this_01.Count;
                            if ((iVar3) <= (index))
                            {
                                return eSTATE.POSSIBLE;
                            }
                            GStack_360_2 = this_01[index];
                            index = (index) + (1);
                            UVar2 = eSTATE.HAS_LOCKED_EQUIP;
                        } while ((GStack_360_2.mIsLock) != (1));
                    }
                }
            }
            return UVar2;
        }
        return eSTATE.CANNOT;
    }

    public void Save()
    {
        bool item;
        List<bool> this_00;
        bool uVar1;
        UIToggle this_01;
        string HHHAAPFAKPI;

        this_00 = new();
        if ((this.CHBCLNIDENB) != (null))
        {
            var auStack_68 = this.CHBCLNIDENB.GetEnumerator();
            uVar1 = auStack_68.MoveNext();
            while (true)
            {
                if (!uVar1)
                {
                    var pLStack_80 = new SellChosen() { mChosenDatas = this_00 };
                    HHHAAPFAKPI = JsonUtility.ToJson(pLStack_80);
                    LocalPlayerData.SetData_2(LocalPlayerData.Type.CONVERSION_GUARDIANS, HHHAAPFAKPI);
                    return;
                }
                var auStack_78 = auStack_68.Current;
                this_01 = auStack_78.Value;
                if ((this_01) == (null))
                {
                    break;
                }
                item = this_01.value;
                this_00.Add(item);
                uVar1 = auStack_68.MoveNext();
            }
        }
    }
}