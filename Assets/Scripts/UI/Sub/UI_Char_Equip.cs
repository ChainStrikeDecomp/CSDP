using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Equip : BaseSubUI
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
    private List<GameObject> POFDOJKJNMM;
    private List<GameObject> NIAICNOFAIM;
    private UILabel ECDBCLBJBAM;
    private UILabel EBOGEOFFNKC;
    private CostumeSlot JAKKCPAEBKB;
    private UIButton DNEBGALENNB;
    private UIButton PLMNODDDCCL;
    private UIToggle JHBEKHFCOKE;
    private UIToggle DGFMOICAHCH;
    private UIToggle NLNKEKPIKPM;

    public struct SetEffect
    {
        public GameObject mGo;
        public UISprite mSpIcon;
        public UILabel mLbValue;
    }

    public class CostumeSlot : MonoBehaviour
    {
        public GameObject mGobjSelect;
        public UILabel mLbCostumeName;
        public GameObject mGobjEmpty;
        public UICostumeItemBase mItem;
        public UIButton mBtnSlot;

        public void Awake()
        {
            Transform pTVar1;
            UIButton this_00;
            GameObject pGVar2;
            UILabel pUVar3;
            TableManager this_01;
            string LNENGBAHBKI;
            UICostumeItemBase pUVar4;

            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Btn_Slot");
            this_00 = pTVar1.GetComponent<UIButton>();
            this.mBtnSlot = this_00;
            pTVar1 = this_00.transform;
            pTVar1 = pTVar1.Find("Selecting");
            pGVar2 = pTVar1.gameObject;
            this.mGobjSelect = pGVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Label_Name");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.mLbCostumeName = pUVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Label_Empty");
            pGVar2 = pTVar1.gameObject;
            this.mGobjEmpty = pGVar2;
            pUVar3 = pGVar2.GetComponent<UILabel>();
            this_01 = TableManager.Instance;
            LNENGBAHBKI = this_01.GetDescription("guardianmanage_0602");
            pUVar3.text = LNENGBAHBKI;
            pTVar1 = this.mBtnSlot.transform;
            pTVar1 = pTVar1.Find("Item");
            pGVar2 = pTVar1.gameObject;
            pUVar4 = pGVar2.AddComponent<UICostumeItemBase>();
            this.mItem = pUVar4;
            return;
        }

        public void SetLock(int FCPIJADDPDE)
        {
            UserInfo this_00;
            UICostumeItemBase this_01;
            EquipmentCostumeStr GStack_58;

            this_01 = this.mItem;
            this_00 = UserInfo.Instance;
            GStack_58 = this_00.GetCostumeStr(FCPIJADDPDE);
            this_01.SetLock((GStack_58.mLock) != (false));
            return;
        }

    }

    public override void Awake()
    {
        bool bVar1;
        int iVar2;
        Dictionary<EEQUIPMENT_SLOT, UI_Char_Equip_InstalledSlot> pDVar3;
        Transform pTVar4;
        GameObject pGVar5;
        UI_Char_Equip_InstalledSlot pUVar6;
        UIButton pUVar7;
        SetEffect[] pUVar9;
        UIGrid pUVar10;
        UIToggle pUVar11;
        UILabel pUVar12;
        TableManager pTVar13;
        string pSVar14;
        Transform pTVar15;
        CostumeSlot pUVar16;
        UIButton pUVar17;
        List<GameObject> pLVar18;
        GameObject pDVar19;
        int index;

        base.Awake();
        pDVar3 = this.InitInstalledSlots();
        this.MJGCMPCHLCF = pDVar3;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_EquipSlot/RelicSlots/Btn_Slot7");
        pGVar5 = pTVar4.gameObject;
        pUVar6 = pGVar5.AddComponent<UI_Char_Equip_InstalledSlot>();
        this._KFAIONCMMFC_k__BackingField = pUVar6;
        pUVar6.Init(GameDefine.EEQUIPMENT_SLOT.SET_STONE, UI_Char_Equip_InstalledSlot.eTYPE.CHANGE, GameDefine.ERELIC_SLOT._1);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_EquipSlot/RelicSlots/Btn_Slot8");
        pGVar5 = pTVar4.gameObject;
        pUVar6 = pGVar5.AddComponent<UI_Char_Equip_InstalledSlot>();
        this._KIMPKLNEFAA_k__BackingField = pUVar6;
        pUVar6.Init(GameDefine.EEQUIPMENT_SLOT.SET_STONE, UI_Char_Equip_InstalledSlot.eTYPE.CHANGE, GameDefine.ERELIC_SLOT._2);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_EquipSlot/RelicSlots/Dimmed");
        pGVar5 = pTVar4.gameObject;
        this.MPFDAMDOACI = pGVar5;
        pUVar7 = pGVar5.GetComponent<UIButton>();
        EventDelegate.Set(pUVar7.onClick, () =>
        {
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.MPFDAMDOACI;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            this._KFAIONCMMFC_k__BackingField.SetInsertFx(false, null);
            this._KIMPKLNEFAA_k__BackingField.SetInsertFx(false, null);
            return;
        });
        pUVar9 = this.InitSetEffects();
        this.GNGPHOAEPFH = pUVar9;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_SetEffect/Group_Grid");
        pUVar10 = pTVar4.GetComponent<UIGrid>();
        this.MACMCMBKPAE = pUVar10;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Equipment");
        pUVar11 = pTVar4.GetComponent<UIToggle>();
        this.AAFFCJKKKNM = pUVar11;
        pUVar11.value = false;
        EventDelegate.Set(this.AAFFCJKKKNM.onChange, () =>
        {
            bool ONABENKMFJP;

            ONABENKMFJP = this.AAFFCJKKKNM.value;
            this.ClickShowEquip(ONABENKMFJP);
            return;
        });
        pTVar4 = this.AAFFCJKKKNM.transform;
        pTVar4 = pTVar4.Find("Label_Equip");
        pUVar12 = pTVar4.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("equipment00");
        pUVar12.text = pSVar14;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Relic");
        pUVar11 = pTVar4.GetComponent<UIToggle>();
        this.KDNEOECEMHK = pUVar11;
        pUVar11.value = false;
        EventDelegate.Set(this.KDNEOECEMHK.onChange, () =>
        {
            bool ONABENKMFJP;
            ONABENKMFJP = this.KDNEOECEMHK.value;
            this.ClickShowRelic(ONABENKMFJP);
            return;
        });
        pTVar4 = this.KDNEOECEMHK.transform;
        pTVar4 = pTVar4.Find("Label_Arti");
        pUVar12 = pTVar4.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("equipment05");
        pUVar12.text = pSVar14;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Equipment/Background_on");
        pGVar5 = pTVar4.gameObject;
        this.LGGCMOFNFBO = pGVar5;
        UtilityClass.SetActiveSafe(pGVar5, false);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Relic/Background_on");
        pGVar5 = pTVar4.gameObject;
        this.DNDCIGMHKFI = pGVar5;
        UtilityClass.SetActiveSafe(pGVar5, false);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_SetEffect_Costume");
        pTVar15 = pTVar4.Find("Label_Set");
        pUVar12 = pTVar15.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("guardianmanage_0603");
        pUVar12.text = pSVar14;
        pTVar15 = pTVar4.Find("Set1/Label_Ability");
        pUVar12 = pTVar15.GetComponent<UILabel>();
        this.ECDBCLBJBAM = pUVar12;
        pTVar4 = pTVar4.Find("Set1/Label_Num");
        pUVar12 = pTVar4.GetComponent<UILabel>();
        this.EBOGEOFFNKC = pUVar12;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_CostumeSlot");
        pGVar5 = pTVar4.gameObject;
        pUVar16 = pGVar5.AddComponent<CostumeSlot>();
        this.JAKKCPAEBKB = pUVar16;
        EventDelegate.Set(pUVar16.mBtnSlot.onClick, ClickSlot);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Char_Equip_Btn_Costume_View");
        pUVar11 = pTVar4.GetComponent<UIToggle>();
        this.JHBEKHFCOKE = pUVar11;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Char_Equip_Btn_Costume_View");
        pUVar17 = pTVar4.GetComponent<UIButton>();
        this.DNEBGALENNB = pUVar17;
        EventDelegate.Set(pUVar17.onClick, () =>
        {
            bool HJMJEOJDGGM;
            HJMJEOJDGGM = this.JHBEKHFCOKE.value;
            this.CostumeView(HJMJEOJDGGM);
            return;
        });
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Char_Equip_Btn_Costume_Shader");
        pUVar11 = pTVar4.GetComponent<UIToggle>();
        this.DGFMOICAHCH = pUVar11;
        pTVar13 = TableManager.Instance;
        bVar1 = pTVar13.IsBlockedFunctionControl("133_7_1");
        if (bVar1)
        {
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("UI_Char_Equip_Btn_Costume_Shader");
            pUVar17 = pTVar4.GetComponent<UIButton>();
            this.PLMNODDDCCL = pUVar17;
            EventDelegate.Set(pUVar17.onClick, () =>
            {
                bool HJMJEOJDGGM;
                HJMJEOJDGGM = this.DGFMOICAHCH.value;
                this.CostumeShader(HJMJEOJDGGM);
                return;
            });
        }
        else
        {
            pGVar5 = this.DGFMOICAHCH.gameObject;
            pGVar5.SetActive(false);
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Char_Equip_Btn_Costume");
        var pUVar10_bt = pTVar4.GetComponent<UIButton>();
        EventDelegate.Set(pUVar10_bt.onClick, ClickCostumeInventory);
        pTVar4 = pUVar10_bt.transform;
        pTVar4 = pTVar4.Find("Label_Arti");
        pUVar12 = pTVar4.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("guardianmanage_0601");
        pUVar12.text = pSVar14;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Char_Equip_Btn_Help");
        pUVar10_bt = pTVar4.GetComponent<UIButton>();
        EventDelegate.Set(pUVar10_bt.onClick, ClickHelp);
        pLVar18 = new();
        this.POFDOJKJNMM = pLVar18;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_SetEffect_Costume");
        pDVar19 = pTVar4.gameObject;
        pLVar18.Add(pDVar19);
        pLVar18 = this.POFDOJKJNMM;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_CostumeSlot");
        pDVar19 = pTVar4.gameObject;
        pLVar18.Add(pDVar19);
        pLVar18 = this.POFDOJKJNMM;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Char_Equip_Btn_Costume_View");
        pDVar19 = pTVar4.gameObject;
        pLVar18.Add(pDVar19);
        pTVar13 = TableManager.Instance;
        bVar1 = pTVar13.IsBlockedFunctionControl("133_7_1");
        if (bVar1)
        {
            pLVar18 = this.POFDOJKJNMM;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("UI_Char_Equip_Btn_Costume_Shader");
            pDVar19 = pTVar4.gameObject;
            pLVar18.Add(pDVar19);
        }
        pLVar18 = this.POFDOJKJNMM;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Char_Equip_Btn_Costume");
        pDVar19 = pTVar4.gameObject;
        pLVar18.Add(pDVar19);
        pLVar18 = this.POFDOJKJNMM;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Char_Equip_Btn_Help");
        pDVar19 = pTVar4.gameObject;
        pLVar18.Add(pDVar19);
        index = 0;
        while (true)
        {
            iVar2 = this.POFDOJKJNMM.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            pDVar19 = this.POFDOJKJNMM[index];
            pDVar19.SetActive(false);
            index = (index) + (1);
        }
        pLVar18 = new();
        this.NIAICNOFAIM = pLVar18;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Equipment");
        pDVar19 = pTVar4.gameObject;
        pLVar18.Add(pDVar19);
        pLVar18 = this.NIAICNOFAIM;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Relic");
        pDVar19 = pTVar4.gameObject;
        pLVar18.Add(pDVar19);
        pLVar18 = this.NIAICNOFAIM;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_SetEffect");
        pDVar19 = pTVar4.gameObject;
        pLVar18.Add(pDVar19);
        pLVar18 = this.NIAICNOFAIM;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_EquipSlot");
        pDVar19 = pTVar4.gameObject;
        pLVar18.Add(pDVar19);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Char_Equip_Btn_Costume_Clothes");
        pUVar11 = pTVar4.GetComponent<UIToggle>();
        this.NLNKEKPIKPM = pUVar11;
        EventDelegate.Add(pUVar11.onChange, () =>
        {
            bool KFMOGKHCJPP;
            KFMOGKHCJPP = this.NLNKEKPIKPM.value;
            this.CostumeToggle(KFMOGKHCJPP);
            return;
        });
        return;
    }

    private void CostumeView(bool HJMJEOJDGGM)
    {
        throw new NotImplementedException();
    }

    private void CostumeShader(bool HJMJEOJDGGM)
    {
        throw new NotImplementedException();
    }

    private void CostumeToggle(bool KFMOGKHCJPP)
    {
        throw new NotImplementedException();
    }

    private void ClickShowRelic(bool ONABENKMFJP)
    {
        throw new NotImplementedException();
    }

    private void ClickShowEquip(bool ONABENKMFJP)
    {
        throw new NotImplementedException();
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
        EEQUIPMENT_SLOT key;

        this_00 = new();
        uVar2 = 2;
        key = EEQUIPMENT_SLOT.WEAPON;
        while (true)
        {
            pTVar1 = this.transform;
            iStack_64 = (uVar2) - (1);
            n = UtilityClass.StrFormat("Group_EquipSlot/Btn_Slot{0}", iStack_64.ToString());
            pTVar1 = pTVar1.Find(n);
            this_01 = pTVar1.gameObject;
            if ((this_01) == (null))
            {
                break;
            }
            this_02 = this_01.AddComponent<UI_Char_Equip_InstalledSlot>();
            this_02.Init(key, UI_Char_Equip_InstalledSlot.eTYPE.CHANGE, GameDefine.ERELIC_SLOT.NONE);
            this_00.Add(key, this_02);
            key = key + 1;
            uVar2 = (int) key;
            if ((7) < (uVar2))
            {
                return this_00;
            }
        }

        return new();
    }

    public void CloseSubUi()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Installed);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Installed);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Use);
        return;
    }


    public void OnDisable()
    {
        UIManager pUVar1;

        CloseSubUi();
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Costume_List_Costume);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Equip);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Relic);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Installed);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Installed);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Uninstalled);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Use);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Select);
        return;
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
            pSVar8 = UtilityClass.StrFormat("Group_SetEffect/Group_Grid/Set{0}", iStack_64.ToString());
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
        return pUVar2;
    }

    public void ClickCostumeInventory()
    {
        bool bVar2;
        UIManager this_00;
        UI_Char_Costume_List_Costume this_01;
        CharacterObj GStack_1b0;
        CharacterObj local_f0;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Char_Costume_List_Costume) as UI_Char_Costume_List_Costume;
        bVar2 = this_01 != null;
        if (bVar2)
        {
            local_f0 = this.FHKHNNOKAMK;
            GStack_1b0 = local_f0;
            this_01.SetData(GStack_1b0);
        }
        return;
    }

    public void ClickHelp()
    {
        UIManager this_00;
        UI_Settings_Help this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
        this_01.Init(0x29040, false, null);
    }

    public void ClickSlot()
    {
        UserInfo this_00;
        UIManager this_01;
        UI_Costume_Char_Popup_Use pBVar12;
        GameObject pGVar15;
        CostumeSlot object_00;
        EquipmentCostumeStr uStack_220;
        EquipmentCostumeStr uStack_160;
        EquipmentCostumeStr auStack_100;

        this_00 = UserInfo.Instance;
        auStack_100 = this_00.GetEquipCostumeStr(this.FHKHNNOKAMK.mUID);
        uStack_220 = new();
        uStack_160 = auStack_100;
        var auVar17 = uStack_160.Equals(uStack_220);
        if (!auVar17)
        {
            pGVar15 = this.JAKKCPAEBKB.mGobjSelect;
            pGVar15 = pGVar15.gameObject;
            pGVar15.SetActive(true);
            this_01 = UIManager.Instance;
            pBVar12 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Use) as UI_Costume_Char_Popup_Use;
            var uStack_220_co = this.FHKHNNOKAMK;
            object_00 = this.JAKKCPAEBKB;
            var auStack_100_co = uStack_220_co;
            pBVar12.SetData(auStack_100_co, uStack_160, true, SetNonSelectingCostume, object_00.SetLock);
        }
        else
        {
            this.ClickCostumeInventory();
        }
        return;
    }

    internal void SetData(CharacterObj EANLOPNHBIE)
    {
        throw new NotImplementedException();
    }

    public void SetNonSelectingCostume()
    {
        GameObject pGVar1;
        pGVar1 = this.JAKKCPAEBKB.mGobjSelect;
        pGVar1 = pGVar1.gameObject;
        pGVar1.SetActive(false);
        return;
    }

    internal void ShowCostumeList()
    {
        throw new NotImplementedException();
    }

    internal void ShowRelicList(bool v)
    {
        throw new NotImplementedException();
    }

    internal void ShowEquipList(bool v)
    {
        throw new NotImplementedException();
    }
}