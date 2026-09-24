using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Equip_Popup_Relic_Uninstalled : BaseSubUI
{
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private GameDefine.EquipmentObj IADMJNAMAEE;
    private UI_Char_Equip_InstalledSlot NJBEAKIDFLB;
    private Stat[] OGELHBGPHBJ;
    private UILabel DFFDBODADIH;
    private UILabel HMGMLAPEKHK;
    private UILabel HJBHIBKKOOE;
    private GameObject OAHILCLEDDO;
    private UILabel JCJEDEBOFAH;
    private UI_PortraitInfo_Relic PGEGLPOPJAN;
    private UIButton KKDAMIHBJKI;
    private UIButton GKMOCADMDEJ;
    private UIButton KMFMFLHLGIE;
    private Action ICEOKCMKBKM;

    public struct Stat
    {
        public UILabel mLbName;
        public UILabel mLbValue;
    }

    public override void Awake()
    {
        UIManager this_00;
        Transform pTVar1;
        UIButton pUVar2;
        UIButton pUVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        Stat[] pUVar8;
        GameObject pGVar10;
        UI_PortraitInfo_Relic this_01;
        List<EventDelegate> pLVar11;
        int uVar12;
        int iStack_64;

        base.Awake();
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Btn_x");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        pLVar11 = pUVar2.onClick;
        EventDelegate.Set(pLVar11, this.ClickClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Btn_Enchant");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.KKDAMIHBJKI = pUVar4;
        pLVar11 = pUVar4.onClick;
        EventDelegate.Set(pLVar11, this.ClickEnchant);
        pTVar1 = this.KKDAMIHBJKI.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("guardianmanage_0202");
        pUVar5.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Btn_Sell");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.GKMOCADMDEJ = pUVar4;
        pLVar11 = pUVar4.onClick;
        EventDelegate.Set(pLVar11, this.ClickSell);
        pTVar1 = this.GKMOCADMDEJ.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("common0016");
        pUVar5.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Btn_Install");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.KMFMFLHLGIE = pUVar4;
        pLVar11 = pUVar4.onClick;
        EventDelegate.Set(pLVar11, this.ClickInstall);
        pTVar1 = this.KMFMFLHLGIE.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("equipment06");
        pUVar5.text = pSVar7;
        pUVar8 = new Stat[4];
        this.OGELHBGPHBJ = pUVar8;
        uVar12 = 0;
        while (true)
        {
            if ((pUVar8.Length) <= (uVar12))
            {
                break;
            }
            pUVar8 = this.OGELHBGPHBJ;
            pTVar1 = this.transform;
            iStack_64 = (uVar12) + (1);
            pSVar7 = UtilityClass.StrFormat("Base/Group_Data/Group_stat_Sub/Label_stat{0}", iStack_64);
            pTVar1 = pTVar1.Find(pSVar7);
            pUVar5 = pTVar1.GetComponent<UILabel>();
            pUVar8[uVar12].mLbName = pUVar5;
            pUVar8 = this.OGELHBGPHBJ;
            pUVar5 = pUVar8[uVar12].mLbName;
            pTVar1 = pUVar5.transform;
            pTVar1 = pTVar1.Find("Label_data");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            pUVar8[uVar12].mLbValue = pUVar5;
            pUVar8 = this.OGELHBGPHBJ;
            uVar12 = (uVar12) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Data/Set Effect/Label_Set");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.DFFDBODADIH = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Data/Group_stat_Trans/Label_data_Complete");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.HJBHIBKKOOE = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Data/Group_stat_Trans/Label_Trans");
        pGVar10 = pTVar1.gameObject;
        this.OAHILCLEDDO = pGVar10;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Data/Group_stat_Trans/Label_Trans");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("equipment07");
        pUVar5.text = pSVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Group_Data/Group_stat_Trans/Label_Trans/Label_data");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.JCJEDEBOFAH = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Item");
        pGVar10 = pTVar1.gameObject;
        this_01 = pGVar10.AddComponent<UI_PortraitInfo_Relic>();
        this.PGEGLPOPJAN = this_01;
        this_01.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Title/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar5;
        return;
    }

    public void ClickClose()
    {
        UIManager pUVar2;
        UI_Char_Equip this_00;
        UI_Char_Equip_InstalledSlot pUVar4;

        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Uninstalled);
        pUVar2 = UIManager.Instance;
        this_00 = pUVar2.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip) as UI_Char_Equip;
        if ((this_00) != (null))
        {
            this_00.SetNonSelecting();
            if ((this.ICEOKCMKBKM) != (null))
            {
                this.ICEOKCMKBKM.Invoke();
            }
            pUVar4 = this_00.mSlotRelic1;
            if ((pUVar4) != (null))
            {
                pUVar4.SetInsertFx(false, null);
                pUVar4 = this_00.mSlotRelic2;
                if ((pUVar4) != (null))
                {
                    pUVar4.SetInsertFx(false, null);
                    this_00.SetDimmed(false);
                    return;
                }
            }
        }
    }

    public void ClickEnchant()
    {
        UIManager this_00;
        UI_Char_Equip_Relic_Trans this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Relic_Trans) as UI_Char_Equip_Relic_Trans;
        this_01.SetData(this.IADMJNAMAEE);
        this.ClickClose();
        return;
    }

    public void ClickInstall()
    {
        int KLNBJIGCNCJ;
        int iVar2;
        TableManager pTVar3;
        CommonMessageBox pCVar4;
        string pSVar5;
        UIManager this_00;
        UI_Char_Equip this_01;
        UI_Char_Equip_InstalledSlot pUVar12;
        string AACDGMKJPIM;
        int iStack_54;

        iStack_54 = 0;
        pTVar3 = TableManager.Instance;
        KLNBJIGCNCJ = this.FHKHNNOKAMK.mID;
        var GStack_160 = pTVar3.GetCharacterTable(KLNBJIGCNCJ);
        iVar2 = this.GetOpenedRelicSlotNum();
        if ((iVar2) == (1))
        {
            pUVar12 = this.GetOpenedSlot();
            this.NJBEAKIDFLB = pUVar12;
            var auStack_a8 = pUVar12.mEquipObj;
            var uVar8 = auStack_a8.Equals(new EquipmentObj());
            if (!uVar8)
            {
                pTVar3 = TableManager.Instance;
                pSVar5 = pTVar3.GetDescription("guardianmanage_0207");
                var GStack_1f0 = this.NJBEAKIDFLB.mEquipObj;
                iStack_54 = UIUtilityClass.GetRelicPrice(GStack_1f0);
                pCVar4 = CommonMessageBox.Instance;
                AACDGMKJPIM = Inlined.FUN_024e6208(iStack_54, "N0");
                pCVar4.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, pSVar5, AACDGMKJPIM, string.Empty, (KMMBCADGIMN) =>
                {
                    int DCAOJEOGECJ;
                    int iVar1;
                    UserInfo pUVar2;
                    EquipmentObj[] pGVar3;
                    NetworkManager this_00;
                    HttpData_SetEquipmentReplace this_01;
                    CommonMessageBox pCVar4;
                    TableManager pTVar5;
                    string pSVar6;
                    EquipmentObj GStack_88;

                    if ((KMMBCADGIMN) != (UI_MessageBox.Action.Yes))
                    {
                        pCVar4 = CommonMessageBox.Instance;
                        pTVar5 = TableManager.Instance;
                        pSVar6 = pTVar5.GetDescription("guardianmanage_0208");
                        pCVar4.ShowYesNo(pSVar6, string.Empty, string.Empty, (EEODNPGKBDI) =>
                        {
                            int LHKPECKFEBM;
                            int DAHNNHKLOEJ;
                            GameDefine.ERELIC_SLOT MKGNKPBIJKC;
                            NetworkManager this_00;
                            HttpData_SetCharEquipmentInstall this_01;

                            if ((EEODNPGKBDI) != (UI_MessageBox.Action.Yes))
                            {
                                return;
                            }
                            this_00 = NetworkManager.Instance;
                            LHKPECKFEBM = this.FHKHNNOKAMK.mUID;
                            DAHNNHKLOEJ = this.IADMJNAMAEE.mUID;
                            MKGNKPBIJKC = this.NJBEAKIDFLB.mRelicSlot;
                            this_01 = new(LHKPECKFEBM, DAHNNHKLOEJ, MKGNKPBIJKC);
                            this_00.SendPacket<HttpData_SetCharEquipmentInstall>(this_01, this.ReceiveInstall, true);
                            return;
                        });
                        return;
                    }
                    pUVar2 = UserInfo.Instance;
                    iVar1 = pUVar2.GetMaxEquipCount();
                    pUVar2 = UserInfo.Instance;
                    pGVar3 = pUVar2.GetUnInstalledEquips_1(EQUIPMENT_TYPE.RELIC);
                    if ((pGVar3.Length) < (iVar1))
                    {
                        this_00 = NetworkManager.Instance;
                        iVar1 = this.FHKHNNOKAMK.mUID;
                        DCAOJEOGECJ = this.IADMJNAMAEE.mUID;
                        GStack_88 = this.NJBEAKIDFLB.mEquipObj;
                        this_01 = new(iVar1, DCAOJEOGECJ, GStack_88.mUID);
                        this_00.SendPacket<HttpData_SetEquipmentReplace>(this_01, this.ReceiveReplace, true);
                        return;
                    }
                    pCVar4 = CommonMessageBox.Instance;
                    pTVar5 = TableManager.Instance;
                    pSVar6 = pTVar5.GetDescription("equip_full_04");
                    pCVar4.ShowOk(pSVar6, string.Empty, string.Empty, null);
                    return;
                });
            }
            else
            {
                pCVar4 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                pSVar5 = pTVar3.GetDescription("guardianmanage_0237");
                pCVar4.ShowYesNo(pSVar5, string.Empty, string.Empty, (IHDIMAPMCNH) =>
                {
                    int LHKPECKFEBM;
                    int DAHNNHKLOEJ;
                    GameDefine.ERELIC_SLOT MKGNKPBIJKC;
                    NetworkManager this_00;
                    HttpData_SetCharEquipmentInstall this_01;

                    if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                    {
                        return;
                    }
                    this_00 = NetworkManager.Instance;
                    LHKPECKFEBM = this.FHKHNNOKAMK.mUID;
                    DAHNNHKLOEJ = this.IADMJNAMAEE.mUID;
                    MKGNKPBIJKC = this.NJBEAKIDFLB.mRelicSlot;
                    this_01 = new(LHKPECKFEBM, DAHNNHKLOEJ, MKGNKPBIJKC);
                    this_00.SendPacket<HttpData_SetCharEquipmentInstall>(this_01, this.ReceiveInstall, true);
                    return;
                });
            }
        }
        else if (iVar2 == 0)
        {
            pCVar4 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            pSVar5 = pTVar3.GetDescription("guardianmanage_0222");
            pCVar4.ShowOk(pSVar5, string.Empty, string.Empty, null);
        }
        else if (1 < iVar2)
        {
            this_00 = UIManager.Instance;
            this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip) as UI_Char_Equip;
            pUVar12 = this_01.mSlotRelic1;
            pUVar12.SetInsertFx(true, this.ClickRelicSlot);
            pUVar12 = this_01.mSlotRelic2;
            pUVar12.SetInsertFx(true, this.ClickRelicSlot);
            this_01.SetDimmed(true);
        }
        return;
    }

    public void ClickSell()
    {
        TableManager pTVar1;
        string NIALLLEJJJA;
        string pSVar2;
        CommonMessageBox this_00;
        EquipmentObj GStack_d0;
        int iStack_34;

        pTVar1 = TableManager.Instance;
        NIALLLEJJJA = pTVar1.GetDescription("guardianmanage_0245");
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription("guardianmanage_0075");
        this_00 = CommonMessageBox.Instance;
        var auStack_88 = this.IADMJNAMAEE;
        GStack_d0 = auStack_88;
        iStack_34 = UIUtilityClass.GetEquipPrice(GStack_d0);
        pSVar2 = UtilityClass.StrFormat_1("{0} {1}", pSVar2, iStack_34);
        this_00.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, NIALLLEJJJA, pSVar2, string.Empty, (HPKAGJKGDMC) =>
        {
            NetworkManager this_00;
            List<int> this_01;
            HttpData_SellEquipment BMNGCPCMGPJ;

            if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            this_00 = NetworkManager.Instance;
            this_01 = new();
            this_01.Add(this.IADMJNAMAEE.mUID);
            BMNGCPCMGPJ = new(this_01);
            this_00.SendPacket<HttpData_SellEquipment>(BMNGCPCMGPJ, this.ReceiveSell, true);
            return;
        });
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE, EquipmentObj DKEENLDPPDI, bool KCIHJIMHDDA, Action PJHADGLDCNE)
    {
        int iVar1;
        GameObject pGVar2;
        bool LNENGBAHBKI;
        EquipmentObj GStack_88;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        this.IADMJNAMAEE = DKEENLDPPDI;
        this.ICEOKCMKBKM = PJHADGLDCNE;
        GStack_88 = DKEENLDPPDI;
        this.SetStats(GStack_88);
        pGVar2 = this.KKDAMIHBJKI.gameObject;
        if (KCIHJIMHDDA)
        {
            UtilityClass.SetActiveSafe(pGVar2, false);
            pGVar2 = this.KMFMFLHLGIE.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pGVar2 = this.GKMOCADMDEJ.gameObject;
            LNENGBAHBKI = false;
        }
        else
        {
            iVar1 = DKEENLDPPDI.mEnchantLevel;
            UtilityClass.SetActiveSafe(pGVar2, (iVar1) < (3));
            pGVar2 = this.KMFMFLHLGIE.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            pGVar2 = this.GKMOCADMDEJ.gameObject;
            LNENGBAHBKI = true;
        }
        UtilityClass.SetActiveSafe(pGVar2, LNENGBAHBKI);
        return;
    }

    public void ClickRelicSlot(UI_Char_Equip_InstalledSlot OMAAIPIHBPC)
    {
        int DAHNNHKLOEJ;
        GameDefine.ERELIC_SLOT MKGNKPBIJKC;
        int iVar1;
        bool uVar4;
        NetworkManager this_00;
        HttpData_SetCharEquipmentInstall this_01;
        TableManager this_04;
        string NIALLLEJJJA;
        CommonMessageBox this_05;
        string AACDGMKJPIM;
        EquipmentObj GStack_170;

        this.NJBEAKIDFLB = OMAAIPIHBPC;
        var GStack_e0 = OMAAIPIHBPC.mEquipObj;
        var auStack_98 = GStack_e0;
        uVar4 = auStack_98.Equals(new EquipmentObj());
        if (!uVar4)
        {
            this_04 = TableManager.Instance;
            NIALLLEJJJA = this_04.GetDescription("guardianmanage_0205");
            GStack_e0 = this.NJBEAKIDFLB.mEquipObj;
            GStack_170 = GStack_e0;
            iVar1 = UIUtilityClass.GetRelicPrice(GStack_170);
            var nPrice = iVar1;
            this_05 = CommonMessageBox.Instance;
            AACDGMKJPIM = Inlined.FUN_024e6208(nPrice, "N0");
            this_05.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, NIALLLEJJJA, AACDGMKJPIM, string.Empty, (KMMBCADGIMN) =>
            {
                int iVar1;
                int DCAOJEOGECJ;
                bool bVar2;
                NetworkManager this_00;
                CommonMessageBox this_01;
                TableManager this_02;
                string NIALLLEJJJA;
                HttpData_SetEquipmentReplace this_04;
                EquipmentObj GStack_88;

                if ((KMMBCADGIMN) != (UI_MessageBox.Action.Yes))
                {
                    this_01 = CommonMessageBox.Instance;
                    this_02 = TableManager.Instance;
                    NIALLLEJJJA = this_02.GetDescription("guardianmanage_0206");
                    this_01.ShowYesNo(NIALLLEJJJA, string.Empty, string.Empty, (EEODNPGKBDI) =>
                    {
                        int LHKPECKFEBM;
                        int DAHNNHKLOEJ;
                        GameDefine.ERELIC_SLOT MKGNKPBIJKC;
                        NetworkManager this_00;
                        HttpData_SetCharEquipmentInstall this_01;

                        if ((EEODNPGKBDI) != (UI_MessageBox.Action.Yes))
                        {
                            return;
                        }
                        this_00 = NetworkManager.Instance;
                        LHKPECKFEBM = this.FHKHNNOKAMK.mUID;
                        DAHNNHKLOEJ = this.IADMJNAMAEE.mUID;
                        MKGNKPBIJKC = this.NJBEAKIDFLB.mRelicSlot;
                        this_01 = new(LHKPECKFEBM, DAHNNHKLOEJ, MKGNKPBIJKC);
                        this_00.SendPacket<HttpData_SetCharEquipmentInstall>(this_01, this.ReceiveInstall, true);
                        return;
                    });
                    return;
                }
                iVar1 = nPrice;
                bVar2 = UIUtilityClass.IsEnoughGoods(EGAME_GOODS_TYPE.GOLD, iVar1);
                if (!(bVar2))
                {
                    UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, null);
                    return;
                }
                this_00 = NetworkManager.Instance;
                iVar1 = this.FHKHNNOKAMK.mUID;
                DCAOJEOGECJ = this.IADMJNAMAEE.mUID;
                GStack_88 = this.NJBEAKIDFLB.mEquipObj;
                this_04 = new(iVar1, DCAOJEOGECJ, GStack_88.mUID);
                this_00.SendPacket<HttpData_SetEquipmentReplace>(this_04, this.ReceiveReplace, true);
                return;
            });
        }
        else
        {
            this_00 = NetworkManager.Instance;
            iVar1 = this.FHKHNNOKAMK.mUID;
            DAHNNHKLOEJ = this.IADMJNAMAEE.mUID;
            MKGNKPBIJKC = this.NJBEAKIDFLB.mRelicSlot;
            this_01 = new(iVar1, DAHNNHKLOEJ, MKGNKPBIJKC);
            this_00.SendPacket<HttpData_SetCharEquipmentInstall>(this_01, this.ReceiveInstall, true);
        }
        return;
    }

    public int GetOpenedRelicSlotNum()
    {
        TableManager this_00;
        int uVar1;
        CharacterTableStr GStack_e8;

        this_00 = TableManager.Instance;
        GStack_e8 = this_00.GetCharacterTable(this.FHKHNNOKAMK.mID);
        if ((GStack_e8.mGrade) == (6))
        {
            uVar1 = (this.FHKHNNOKAMK.mEnchant_level) == (5) ? 1 : 0;
        }
        else
        {
            uVar1 = 0;
        }
        if ((0) < (GStack_e8.mTranscendence))
        {
            uVar1 = (uVar1) + (1);
        }
        return uVar1;
    }

    public UI_Char_Equip_InstalledSlot GetOpenedSlot()
    {
        UIManager this_00;
        UI_Char_Equip this_01;
        TableManager this_02;
        UI_Char_Equip_InstalledSlot pUVar3;
        CharacterTableStr GStack_e8;

        this_00 = UIManager.Instance;
        this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip) as UI_Char_Equip;
        this_02 = TableManager.Instance;
        GStack_e8 = this_02.GetCharacterTable(this.FHKHNNOKAMK.mID);
        if (((GStack_e8.mGrade) == (6)) && ((this.FHKHNNOKAMK.mEnchant_level) == (5)))
        {
            pUVar3 = this_01.mSlotRelic1;
        }
        else
        {
            pUVar3 = this_01.mSlotRelic2;
        }
        return pUVar3;
    }

    public void SetStats(EquipmentObj DKEENLDPPDI)
    {
        int iVar1;
        TableManager pTVar3;
        string pSVar4;
        GameObject pGVar6;
        UI_PortraitInfo_Relic this_00;
        UILabel pUVar7;
        Stat[] pUVar8;
        EEQUIPMENT_STAT_TYPE[] pGVar11;
        int[] pIVar13;
        int uVar14;
        string pSStack_160;
        EquipmentMainStr GStack_118;
        EquipmentObj GStack_a8;

        this_00 = this.PGEGLPOPJAN;
        GStack_a8 = DKEENLDPPDI;
        this_00.SetData(GStack_a8, false);
        pTVar3 = TableManager.Instance;
        var auStack_1a0 = pTVar3.GetEquipmentMainTable(DKEENLDPPDI.mID);
        pUVar7 = this.HMGMLAPEKHK;
        pTVar3 = TableManager.Instance;
        var uStack_ac = auStack_1a0.mSetType;
        pSVar4 = UtilityClass.StrFormat("equipment_name_3{0:D2}00", (int)uStack_ac);
        pSVar4 = pTVar3.GetDescription(pSVar4);
        pUVar7.text = pSVar4;
        var uVar12 = 0;
        do
        {
            pUVar8 = this.OGELHBGPHBJ;
            var pCVar9 = pUVar8[uVar12].mLbName;
            pGVar6 = pCVar9.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            pUVar8 = this.OGELHBGPHBJ;
            pCVar9 = pUVar8[uVar12].mLbValue;
            pGVar6 = pCVar9.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            uVar12 = (uVar12) + (1);
        } while ((uVar12) != (4));
        uVar14 = 0;
        while (true)
        {
            if ((DKEENLDPPDI.mSub_opt_type_list.Length) <= (uVar14))
            {
                pTVar3 = TableManager.Instance;
                GStack_118 = pTVar3.GetEquipmentMainTable(DKEENLDPPDI.mID);
                pUVar7 = this.DFFDBODADIH;
                pSVar4 = UIUtilityClass.GetDescription_EquipSetEffect_Full(GStack_118.mSetType);
                pUVar7.text = pSVar4;
                pGVar6 = this.OAHILCLEDDO;
                iVar1 = DKEENLDPPDI.mEnchantLevel;
                UtilityClass.SetActiveSafe(pGVar6, (iVar1) != (3));
                pGVar6 = this.HJBHIBKKOOE.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, (DKEENLDPPDI.mEnchantLevel) == (3));
                pTVar3 = TableManager.Instance;
                var auStack_1a0_00 = pTVar3.GetSkillTableLevelData(GStack_118.mSkill_id, 1);
                this.HJBHIBKKOOE.text = auStack_1a0_00.mDescriptionStr;
                this.JCJEDEBOFAH.text = auStack_1a0_00.mDescriptionStr;
                return;
            }
            pUVar8 = this.OGELHBGPHBJ;
            var lVar10 = uVar14;
            pUVar7 = pUVar8[lVar10].mLbName;
            pGVar6 = pUVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar8 = this.OGELHBGPHBJ;
            pUVar7 = pUVar8[lVar10].mLbValue;
            pGVar6 = pUVar7.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar8 = this.OGELHBGPHBJ;
            if ((pUVar8.Length) <= (uVar14))
            {
                break;
            }
            pGVar11 = DKEENLDPPDI.mSub_opt_type_list;
            pUVar7 = pUVar8[lVar10].mLbName;
            var bVar2 = pGVar11[lVar10];
            pSVar4 = UIUtilityClass.GetDescription_StatName(bVar2);
            pUVar7.text = pSVar4;
            pUVar8 = this.OGELHBGPHBJ;
            pGVar11 = DKEENLDPPDI.mSub_opt_type_list;
            pUVar7 = pUVar8[lVar10].mLbValue;
            pIVar13 = DKEENLDPPDI.mSub_opt_value_list;
            pSVar4 = UIUtilityClass.GetDescription_StatValue_1(pGVar11[lVar10], pIVar13[lVar10]);
            pUVar7.text = pSVar4;
            uVar14 = (uVar14) + (1);
        }
    }

    public void ReceiveInstall(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool uVar4;
        UserInfo pUVar6;
        UIManager pUVar7;
        UI_Char this_00;
        EquipmentObj GStack_d0;

        GStack_d0 = this.NJBEAKIDFLB.mEquipObj;
        var auStack_88 = GStack_d0;
        uVar4 = auStack_88.Equals(new EquipmentObj());
        if (!uVar4)
        {
            pUVar6 = UserInfo.Instance;
            GStack_d0 = this.NJBEAKIDFLB.mEquipObj;
            pUVar6.RemoveEquip(GStack_d0.mUID);
        }
        pUVar6 = UserInfo.Instance;
        pUVar6.ParseCharEquipment(GDCDAPAAKAG);
        pUVar7 = UIManager.Instance;
        this_00 = pUVar7.GetCurrentMainUI() as UI_Char;
        this_00.Refresh_1();
        pUVar7 = UIManager.Instance;
        pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Uninstalled);
        return;
    }

    public void ReceiveReplace(Dictionary<string, object> GDCDAPAAKAG)
    {
        UserInfo pUVar2;
        UIManager pUVar3;
        UI_Char this_00;

        pUVar2 = UserInfo.Instance;
        pUVar2.ParseCharEquipment(GDCDAPAAKAG);
        var auStack_d8 = this.NJBEAKIDFLB.mEquipObj;
        var uStack_60 = auStack_d8;
        pUVar2 = UserInfo.Instance;
        var auStack_170 = uStack_60;
        pUVar2.UpdateEquipment_1(auStack_170);
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetCurrentMainUI() as UI_Char;
        this_00.Refresh_1();
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Uninstalled);
        return;
    }

    public void ReceiveSell(Dictionary<string, object> GDCDAPAAKAG)
    {
        UIManager pUVar2;
        List<object> MGJDLBKDBCA;
        UserInfo this_00;
        UI_Char this_01;

        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Uninstalled);
        MGJDLBKDBCA = GDCDAPAAKAG["equipment_list"] as List<object>;
        this_00 = UserInfo.Instance;
        this_00.UpdateEquipmentList(MGJDLBKDBCA);
        pUVar2 = UIManager.Instance;
        this_01 = pUVar2.GetCurrentMainUI() as UI_Char;
        this_01.Refresh_1();
        return;
    }

}