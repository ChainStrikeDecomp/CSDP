using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Goodwill_Char_Equip : BaseSubUI
{
    private UI_Char_Equip_InstalledSlot _KFAIONCMMFC_k__BackingField;
    private UI_Char_Equip_InstalledSlot _KIMPKLNEFAA_k__BackingField;
    private GameObject MPFDAMDOACI;
    private Dictionary<GameDefine.EEQUIPMENT_SLOT, UI_Char_Equip_InstalledSlot> MJGCMPCHLCF;
    private SetEffect[] GNGPHOAEPFH;
    private UIGrid MACMCMBKPAE;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private UIToggle AAFFCJKKKNM;
    private UIToggle KDNEOECEMHK;
    private GameObject LGGCMOFNFBO;
    private GameObject DNDCIGMHKFI;

    public struct SetEffect
    {
        public GameObject mGo;
        public UISprite mSpIcon;
        public UILabel mLbValue;
    }

    public override void Awake()
    {
        Dictionary<EEQUIPMENT_SLOT, UI_Char_Equip_InstalledSlot> pDVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UI_Char_Equip_InstalledSlot pUVar4;
        UIButton pUVar5;
        SetEffect[] pUVar7;
        UIToggle pUVar9;
        UILabel pUVar10;
        TableManager pTVar11;
        string pSVar12;
        List<EventDelegate> pLVar13;

        base.Awake();
        pDVar1 = this.InitInstalledSlots();
        this.MJGCMPCHLCF = pDVar1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_EquipSlot/RelicSlots/Btn_Slot7");
        pGVar3 = pTVar2.gameObject;
        pUVar4 = pGVar3.AddComponent<UI_Char_Equip_InstalledSlot>();
        this._KFAIONCMMFC_k__BackingField = pUVar4;
        pUVar4.Init(EEQUIPMENT_SLOT.SET_STONE, UI_Char_Equip_InstalledSlot.eTYPE.CHANGE, ERELIC_SLOT._1);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_EquipSlot/RelicSlots/Btn_Slot8");
        pGVar3 = pTVar2.gameObject;
        pUVar4 = pGVar3.AddComponent<UI_Char_Equip_InstalledSlot>();
        this._KIMPKLNEFAA_k__BackingField = pUVar4;
        pUVar4.Init(EEQUIPMENT_SLOT.SET_STONE, UI_Char_Equip_InstalledSlot.eTYPE.CHANGE, ERELIC_SLOT._2);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_EquipSlot/RelicSlots/Dimmed");
        pGVar3 = pTVar2.gameObject;
        this.MPFDAMDOACI = pGVar3;
        pUVar5 = pGVar3.GetComponent<UIButton>();
        var GKMEFHBPPKM = pUVar5.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.MPFDAMDOACI;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            this._KFAIONCMMFC_k__BackingField.SetInsertFx(false, null);
            this._KIMPKLNEFAA_k__BackingField.SetInsertFx(false, null);
            return;
        });
        pUVar7 = this.InitSetEffects();
        this.GNGPHOAEPFH = pUVar7;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_SetEffect/Group_Grid");
        var pUVar8_00 = pTVar2.GetComponent<UIGrid>();
        this.MACMCMBKPAE = pUVar8_00;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Equipment");
        pUVar9 = pTVar2.GetComponent<UIToggle>();
        this.AAFFCJKKKNM = pUVar9;
        pUVar9.value = false;
        pLVar13 = this.AAFFCJKKKNM.onChange;
        EventDelegate.Set(pLVar13, () =>
        {
            bool ONABENKMFJP;

            ONABENKMFJP = this.AAFFCJKKKNM.value;
            this.ClickShowEquip(ONABENKMFJP);
            return;
        });
        pTVar2 = this.AAFFCJKKKNM.transform;
        pTVar2 = pTVar2.Find("Label_Equip");
        pUVar10 = pTVar2.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("equipment00");
        pUVar10.text = pSVar12;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Relic");
        pUVar9 = pTVar2.GetComponent<UIToggle>();
        this.KDNEOECEMHK = pUVar9;
        pUVar9.value = false;
        pLVar13 = this.KDNEOECEMHK.onChange;
        EventDelegate.Set(pLVar13, () =>
        {
            bool ONABENKMFJP;

            ONABENKMFJP = this.KDNEOECEMHK.value;
            this.ClickShowRelic(ONABENKMFJP);
            return;
        });
        pTVar2 = this.KDNEOECEMHK.transform;
        pTVar2 = pTVar2.Find("Label_Arti");
        pUVar10 = pTVar2.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("equipment05");
        pUVar10.text = pSVar12;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Equipment/Background_on");
        pGVar3 = pTVar2.gameObject;
        this.LGGCMOFNFBO = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Relic/Background_on");
        pGVar3 = pTVar2.gameObject;
        this.DNDCIGMHKFI = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        return;
    }

    public void OnDisable()
    {
        UIManager pUVar1;
        
        this.CloseSubUi();
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Equip);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Relic);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Costume_List_Costume);
        return;
    }

    public void CloseSubUi()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Equip_Popup_Equip_Installed);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Equip_Popup_Relic_Installed);
        return;
    }

    public Dictionary<EEQUIPMENT_SLOT, UI_Char_Equip_InstalledSlot> InitInstalledSlots()
    {
        Dictionary<EEQUIPMENT_SLOT, UI_Char_Equip_InstalledSlot> this_00;
        Transform pTVar1;
        string n;
        GameObject this_01;
        UI_Char_Equip_InstalledSlot this_02;
        int uVar2;
        int iStack_64;

        this_00 = new();
        uVar2 = 2;
        var key = EEQUIPMENT_SLOT.WEAPON;
        while (true)
        {
            pTVar1 = this.transform;
            iStack_64 = (uVar2) - (1);
            n = UtilityClass.StrFormat("Group_EquipSlot/Btn_Slot{0}", iStack_64);
            pTVar1 = pTVar1.Find(n);
            this_01 = pTVar1.gameObject;
            if ((this_01) == (null))
            {
                break;
            }
            this_02 = this_01.AddComponent<UI_Char_Equip_InstalledSlot>();
            this_02.Init(key, UI_Char_Equip_InstalledSlot.eTYPE.CHANGE, ERELIC_SLOT.NONE);
            this_00.Add(key, this_02);
            key = (key) + (1);
            uVar2 = (int)(key);
            if ((7) < (uVar2))
            {
                return this_00;
            }
        }
        return new();
    }

    public SetEffect[] InitSetEffects()
    {
        int iVar1;
        SetEffect[] pUVar2;
        GameObject pGVar3;
        Transform this_00;
        UISprite pUVar5;
        Transform pTVar6;
        UILabel pUVar7;
        TableManager this_01;
        string pSVar8;
        int uVar9;
        int iStack_64;

        pUVar2 = new SetEffect[4];
        uVar9 = 0;
        while (true)
        {
            iVar1 = pUVar2.Length;
            pTVar6 = this.transform;
            if ((iVar1) <= (uVar9))
            {
                pTVar6 = pTVar6.Find("Group_SetEffect/Label_Set");
                pUVar7 = pTVar6.GetComponent<UILabel>();
                this_01 = TableManager.Instance;
                pSVar8 = this_01.GetDescription("guardianmanage_0065");
                pUVar7.text = pSVar8;
                return pUVar2;
            }
            iStack_64 = (uVar9) + (1);
            pSVar8 = UtilityClass.StrFormat("Group_SetEffect/Group_Grid/Set{0}", iStack_64);
            pTVar6 = pTVar6.Find(pSVar8);
            pGVar3 = pTVar6.gameObject;
            if ((pUVar2.Length) <= (uVar9))
            {
                break;
            }
            pUVar2[uVar9].mGo = pGVar3;
            this_00 = pTVar6.Find("Icon");
            pUVar5 = this_00.GetComponent<UISprite>();
            pUVar2[uVar9].mSpIcon = pUVar5;
            pTVar6 = pTVar6.Find("Label_Effect");
            pUVar7 = pTVar6.GetComponent<UILabel>();
            pUVar2[uVar9].mLbValue = pUVar7;
            uVar9 = (uVar9) + (1);
        }
        return null;
    }

    public void SetNonSelecting()
    {
        bool uVar1;
        UI_Char_Equip_InstalledSlot this_00;

        var local_68 = this.MJGCMPCHLCF.GetEnumerator();
        uVar1 = local_68.MoveNext();
        while (uVar1)
        {
            var auVar2 = local_68.Current;
            var local_78 = auVar2;
            this_00 = local_78.Value;
            this_00.SetSelecting(false);
            uVar1 = local_68.MoveNext();
        }
        this._KFAIONCMMFC_k__BackingField.SetSelecting(false);
        this._KIMPKLNEFAA_k__BackingField.SetSelecting(false);
        return;
    }

    public void ClickShowEquip(bool ONABENKMFJP)
    {
        UIManager pUVar3;
        UI_Char_Equip_List_Equip this_00;
        CharacterObj GStack_1b8;

        if (!(ONABENKMFJP))
        {
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Equip);
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Equip_Popup_Equip_Installed);
            return;
        }
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Relic);
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Equip) as UI_Char_Equip_List_Equip;
        var auStack_f8 = this.FHKHNNOKAMK;
        GStack_1b8 = auStack_f8;
        this_00.SetData(GStack_1b8, EEQUIPMENT_SLOT.NONE);
        return;
    }

    public void ClickShowRelic(bool ONABENKMFJP)
    {
        bool bVar3;
        UIManager pUVar4;
        UI_Char_Equip_List_Relic this_00;
        CharacterObj GStack_1c0;

        if (!(ONABENKMFJP))
        {
            pUVar4 = UIManager.Instance;
            pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Relic);
            pUVar4 = UIManager.Instance;
            pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Equip_Popup_Relic_Installed);
            return;
        }
        pUVar4 = UIManager.Instance;
        pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Equip);
        pUVar4 = UIManager.Instance;
        this_00 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Relic) as UI_Char_Equip_List_Relic;
        bVar3 = this_00 == null;
        if (bVar3)
        {
            pUVar4 = UIManager.Instance;
            this_00 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Relic) as UI_Char_Equip_List_Relic;
        }
        GStack_1c0 = this.FHKHNNOKAMK;
        this_00.SetData(GStack_1c0);
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        CharacterObj pGVar1;
        bool bVar3;
        UIManager pUVar4;
        UI_Char_Equip_List_Equip this_00;
        UI_Char_Equip_List_Relic this_01;
        CharacterObj EANLOPNHBIE_00;
        CharacterObj GStack_410;
        CharacterObj GStack_350;
        CharacterObj GStack_1d0;
        CharacterObj GStack_110;

        pGVar1 = this.FHKHNNOKAMK;
        pGVar1 = EANLOPNHBIE;
        GStack_110 = EANLOPNHBIE;
        EANLOPNHBIE_00 = GStack_110;
        this.SetSlots(EANLOPNHBIE_00);
        this.SetNonSelecting();
        GStack_1d0 = EANLOPNHBIE;
        this.SetSetEffects(GStack_1d0);
        pUVar4 = UIManager.Instance;
        this_00 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Equip) as UI_Char_Equip_List_Equip;
        bVar3 = this_00 != null;
        if (bVar3)
        {
            var auStack_290 = pGVar1;
            var bVar2 = this_00.mCurSlot;
            GStack_350 = auStack_290;
            this_00.SetData(GStack_350, bVar2);
        }
        pUVar4 = UIManager.Instance;
        this_01 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Relic) as UI_Char_Equip_List_Relic;
        bVar3 = this_01 != null;
        if (bVar3)
        {
            var auStack_290 = pGVar1;
            GStack_410 = auStack_290;
            this_01.SetData(GStack_410);
        }
        UtilityClass.SetActiveSafe(this.MPFDAMDOACI, false);
        this.CloseSubUi();
        return;
    }

    public void SetSetEffects(CharacterObj EANLOPNHBIE)
    {
        int iVar2;
        UserInfo this_00;
        List<EquipmentObj> ODLIMNHCPFK;
        List<SetInfo> this_01;
        string LNENGBAHBKI;
        UIGrid pUVar4;
        int index;
        int uVar5;
        SetEffect[] pUVar6;
        GameObject pGVar7;
        UISprite DECODEPLDBM;
        UILabel this_02;
        int iVar8;
        int iStack_c4;
        SetInfo GStack_c0;
        SetInfo GStack_90;

        this_00 = UserInfo.Instance;
        ODLIMNHCPFK = this_00.GetInstalledEquips(EANLOPNHBIE.mUID);
        this_01 = UtilityClass.GetSetEffectInfos(ODLIMNHCPFK);
        uVar5 = 0;
        while (true)
        {
            if ((this.GNGPHOAEPFH.Length) <= (uVar5))
            {
                break;
            }
            pUVar6 = this.GNGPHOAEPFH;
            pGVar7 = pUVar6[uVar5].mGo;
            UtilityClass.SetActiveSafe(pGVar7, false);
            uVar5 = (uVar5) + (1);
        }
        iStack_c4 = 0;
        index = 0;
        do
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (index))
            {
                pUVar4 = this.MACMCMBKPAE;
                pUVar4.Reposition();
                return;
            }
            iVar8 = 0;
            while (true)
            {
                GStack_90 = this_01[index];
                if ((GStack_90.mEffectNum) <= (iVar8))
                {
                    break;
                }
                pUVar6 = this.GNGPHOAEPFH;
                uVar5 = (iStack_c4) + (iVar8);
                pGVar7 = pUVar6[uVar5].mGo;
                UtilityClass.SetActiveSafe(pGVar7, true);
                pUVar6 = this.GNGPHOAEPFH;
                DECODEPLDBM = pUVar6[uVar5].mSpIcon;
                GStack_90 = this_01[index];
                var bVar1 = GStack_90.mEquipmentSet.mId;
                UIUtilityClass.SetSprite_EquipSetOption(DECODEPLDBM, bVar1);
                pUVar6 = this.GNGPHOAEPFH;
                this_02 = pUVar6[uVar5].mLbValue;
                GStack_c0 = this_01[index];
                LNENGBAHBKI = UIUtilityClass.GetSetName(GStack_c0.mEquipmentSet.mId);
                this_02.text = LNENGBAHBKI;
                iVar8 = (iVar8) + (1);
            }
            index = (index) + (1);
            iStack_c4 = (iStack_c4) + (iVar8);
        } while (true);
    }

    public void SetSlots(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        bool uVar2;
        UI_Char_Equip_InstalledSlot pUVar3;
        UserInfo pUVar4;
        List<EquipmentObj> this_00;
        TableManager this_01;
        CharacterObj EANLOPNHBIE_00;
        EquipmentObj DKEENLDPPDI;
        int iVar5;
        bool GNBOKKOFMPI;
        Dictionary<EEQUIPMENT_SLOT, UI_Char_Equip_InstalledSlot> this_02;

        var auStack_160 = this.MJGCMPCHLCF.GetEnumerator();
        var uStack_90 = auStack_160;
        uVar2 = uStack_90.MoveNext();
        while (uVar2)
        {
            var auStack_a0 = uStack_90.Current;
            pUVar3 = auStack_a0.Value;
            var GStack_220 = EANLOPNHBIE;
            pUVar3.SetData(GStack_220, new());
            uVar2 = uStack_90.MoveNext();
        }
        pUVar4 = UserInfo.Instance;
        this_00 = pUVar4.GetInstalledEquips(EANLOPNHBIE.mUID);
        iVar5 = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (iVar5))
            {
                break;
            }
            var auStack_160_00 = this_00[iVar5];
            if ((auStack_160_00.mSlot) != EEQUIPMENT_SLOT.SET_STONE)
            {
                this_02 = this.MJGCMPCHLCF;
                var GStack_470_00 = this_00[iVar5];
                pUVar3 = this_02[GStack_470_00.mSlot];
                var GStack_2b0_00 = this_00[iVar5];
                var GStack_370 = EANLOPNHBIE;
                var GStack_3b8 = GStack_2b0_00;
                pUVar3.SetData(GStack_370, GStack_3b8);
            }
            iVar5 = (iVar5) + (1);
        }
        this_01 = TableManager.Instance;
        var GStack_470 = this_01.GetCharacterTable(EANLOPNHBIE.mID);
        pUVar3 = this._KFAIONCMMFC_k__BackingField;
        var GStack_530 = EANLOPNHBIE;
        pUVar3.SetData(GStack_530, new());
        if ((GStack_470.mGrade) < (6))
        {
            GNBOKKOFMPI = true;
        }
        else
        {
            GNBOKKOFMPI = (EANLOPNHBIE.mEnchant_level) < (5);
        }
        this._KFAIONCMMFC_k__BackingField.SetLock(GNBOKKOFMPI);
        pUVar3 = this._KIMPKLNEFAA_k__BackingField;
        var GStack_638 = EANLOPNHBIE;
        pUVar3.SetData(GStack_638, new());
        this._KIMPKLNEFAA_k__BackingField.SetLock((GStack_470.mTranscendence) == (0));
        pUVar4 = UserInfo.Instance;
        var GStack_2b0 = pUVar4.GetCharEquipObj(EANLOPNHBIE.mUID);
        iVar5 = 0;
        do
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (iVar5))
            {
                return;
            }
            var auStack_160_00 = this_00[iVar5];
            if ((GStack_2b0.mEquipmentAwaken_1) == (auStack_160_00.mUID))
            {
                pUVar3 = this._KFAIONCMMFC_k__BackingField;
                var GStack_470_00 = this_00[iVar5];
                var GStack_740 = EANLOPNHBIE;
                var GStack_788 = GStack_470_00;
                EANLOPNHBIE_00 = GStack_740;
                DKEENLDPPDI = GStack_788;
                pUVar3.SetData(EANLOPNHBIE_00, DKEENLDPPDI);
            }
            else
            {
                auStack_160_00 = this_00[iVar5];
                if ((GStack_2b0.mEquipmentAwaken_2) == (auStack_160_00.mUID))
                {
                    pUVar3 = this._KIMPKLNEFAA_k__BackingField;
                    var GStack_470_00 = this_00[iVar5];
                    var GStack_848 = EANLOPNHBIE;
                    var GStack_890 = GStack_470_00;
                    EANLOPNHBIE_00 = GStack_848;
                    DKEENLDPPDI = GStack_890;
                    pUVar3.SetData(EANLOPNHBIE_00, DKEENLDPPDI);
                }
            }
            iVar5 = (iVar5) + (1);
        } while (true);
    }
}