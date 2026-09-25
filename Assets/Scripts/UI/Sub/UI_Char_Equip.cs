using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UIManager;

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

    public UI_Char_Equip_InstalledSlot mSlotRelic1 { get => _KFAIONCMMFC_k__BackingField; set => _KFAIONCMMFC_k__BackingField = value; }
    public UI_Char_Equip_InstalledSlot mSlotRelic2 { get => _KIMPKLNEFAA_k__BackingField; set => _KIMPKLNEFAA_k__BackingField = value; }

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

        public void SetCostume(EquipmentCostumeStr NAJMBBMFFAI)
        {
            TableManager pTVar10;
            List<CharacterTableStr> this_00;
            string pSVar11;
            GameObject this_01;
            UILabel this_02;
            UICostumeItemBase this_03;
            EquipmentCostumeTableStr GStack_110;
            EquipmentCostumeStr local_c0;
            
            var bVar6 = NAJMBBMFFAI.Equals(new EquipmentCostumeStr());
            this_03 = this.mItem;
            if (!bVar6)
            {
                local_c0 = NAJMBBMFFAI;
                this_03.SetData(local_c0);
                pTVar10 = TableManager.Instance;
                GStack_110 = pTVar10.GetEquipmentCostumeTable(NAJMBBMFFAI.mTableID);
                this_02 = this.mLbCostumeName;
                pTVar10 = TableManager.Instance;
                this_00 = pTVar10.GetCharacterTableListByGroupId(GStack_110.mCharGroup);
                var local_1c8 = this_00[0];
                pTVar10 = TableManager.Instance;
                pSVar11 = pTVar10.GetDescription(GStack_110.mDescTitle);
                pSVar11 = UtilityClass.StrFormat_1("{0} {1}", local_1c8.mCharNameStr, pSVar11);
                this_02.text = pSVar11;
            }
            else
            {
                this_03.Empty();
            }
            this_01 = this.mLbCostumeName.gameObject;
            this_01.SetActive(!bVar6);
            this.mGobjEmpty.SetActive(bVar6);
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

    public void CostumeView(bool HJMJEOJDGGM)
    {
        UserInfo this_00;
        TableManager this_01;
        EquipmentCostumeStr local_68;
        ECOSTUME_VISIBLE_TYPE uVar2 = ECOSTUME_VISIBLE_TYPE.NONE;

        this_00 = UserInfo.Instance;
        local_68 = this_00.GetEquipCostumeStr(this.FHKHNNOKAMK.mUID);
        if (HJMJEOJDGGM)
        {
            this_01 = TableManager.Instance;
            var bVar1 = this_01.IsBlockedFunctionControl("133_7_1");
            uVar2 = ECOSTUME_VISIBLE_TYPE.MESH;
            if (!bVar1)
            {
                uVar2 = ECOSTUME_VISIBLE_TYPE.MESH_AND_SHADER;
            }
        }
        NetworkManager.Instance.SendPacket(new HttpData_SetCostumeVisible(local_68.mUID, uVar2), this.RecvSetCostumeVisible, true);
        return;
    }

    public void CostumeShader(bool HJMJEOJDGGM)
    {
        UserInfo this_00;
        NetworkManager this_01;
        HttpData_SetCostumeVisible this_02;
        GameDefine.ECOSTUME_VISIBLE_TYPE NLFKJJCINNA;
        EquipmentCostumeStr local_68;

        this_00 = UserInfo.Instance;
        local_68 = this_00.GetEquipCostumeStr(this.FHKHNNOKAMK.mUID);
        NLFKJJCINNA = ECOSTUME_VISIBLE_TYPE.MESH;
        if (HJMJEOJDGGM)
        {
            NLFKJJCINNA = ECOSTUME_VISIBLE_TYPE.MESH_AND_SHADER;
        }
        this_01 = NetworkManager.Instance;
        this_02 = new(local_68.mUID, NLFKJJCINNA);
        this_01.SendPacket<HttpData_SetCostumeVisible>(this_02, this.RecvSetCostumeVisible, true);
        return;
    }


    public void CostumeToggle(bool KFMOGKHCJPP)
    {
        int iVar1;
        GameObject pDVar2;
        UIManager pUVar3;
        GameObject pGVar4;
        eSUB_UI GMMBKHGAHLI;
        int iVar5;

        iVar5 = 0;
        while (true)
        {
            iVar1 = this.POFDOJKJNMM.Count;
            if ((iVar1) <= (iVar5))
            {
                break;
            }
            pDVar2 = this.POFDOJKJNMM[iVar5];
            pDVar2.SetActive(KFMOGKHCJPP);
            iVar5 = (iVar5) + (1);
        }
        iVar5 = 0;
        while (true)
        {
            iVar1 = this.NIAICNOFAIM.Count;
            if ((iVar1) <= (iVar5))
            {
                break;
            }
            pDVar2 = this.NIAICNOFAIM[iVar5];
            pDVar2.SetActive(!(KFMOGKHCJPP));
            iVar5 = (iVar5) + (1);
        }
        if (KFMOGKHCJPP)
        {
            this.SetCostume();
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Relic);
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Equip);
            this.AAFFCJKKKNM.value = false;
            this.KDNEOECEMHK.value = false;
            pGVar4 = this.LGGCMOFNFBO.gameObject;
            pGVar4.SetActive(false);
            pGVar4 = this.DNDCIGMHKFI.gameObject;
            pGVar4.SetActive(false);
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Installed);
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Uninstalled);
            pUVar3 = UIManager.Instance;
            GMMBKHGAHLI = UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Installed;
        }
        else
        {
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Costume_List_Costume);
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup_Select);
            pUVar3 = UIManager.Instance;
            GMMBKHGAHLI = UIManager.eSUB_UI.UI_Costume_Char_Popup_Use;
        }
        pUVar3.DeleteSubUI(GMMBKHGAHLI);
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
            pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Installed);
            pUVar4 = UIManager.Instance;
            pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Uninstalled);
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

    public void ClickShowEquip(bool ONABENKMFJP)
    {
        bool bVar3;
        UIManager pUVar4;
        UI_Char_Equip_List_Equip this_00;
        CharacterObj GStack_1c0;

        if (!(ONABENKMFJP))
        {
            pUVar4 = UIManager.Instance;
            pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Equip);
            pUVar4 = UIManager.Instance;
            pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Installed);
            pUVar4 = UIManager.Instance;
            pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
            return;
        }
        pUVar4 = UIManager.Instance;
        pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Relic);
        pUVar4 = UIManager.Instance;
        this_00 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Equip) as UI_Char_Equip_List_Equip;
        bVar3 = this_00 == null;
        if (bVar3)
        {
            pUVar4 = UIManager.Instance;
            this_00 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Equip) as UI_Char_Equip_List_Equip;
        }
        GStack_1c0 = this.FHKHNNOKAMK;
        this_00.SetData(GStack_1c0, GameDefine.EEQUIPMENT_SLOT.NONE);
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

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        CharacterObj pGVar1;
        bool bVar3;
        UIManager pUVar4;
        UI_Char_Equip_List_Equip this_00;
        UI_Char_Equip_List_Relic this_01;
        CharacterObj EANLOPNHBIE_00;
        GameObject BGPFPBHEKJL;
        CharacterObj GStack_410;
        CharacterObj GStack_350;
        CharacterObj GStack_1d0;
        CharacterObj GStack_110;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        pGVar1 = EANLOPNHBIE;
        GStack_110 = EANLOPNHBIE;
        EANLOPNHBIE_00 = GStack_110;
        this.SetSlots(EANLOPNHBIE_00);
        this.SetNonSelecting();
        this.SetNonSelectingCostume();
        GStack_1d0 = EANLOPNHBIE;
        this.SetSetEffects(GStack_1d0);
        pUVar4 = UIManager.Instance;
        this_00 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Equip) as UI_Char_Equip_List_Equip;
        bVar3 = this_00 != null;
        if (bVar3)
        {
            var local_290 = pGVar1;
            var bVar2 = this_00.mCurSlot;
            GStack_350 = local_290;
            this_00.SetData(GStack_350, bVar2);
        }
        pUVar4 = UIManager.Instance;
        this_01 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Relic) as UI_Char_Equip_List_Relic;
        bVar3 = this_01 != null;
        if (bVar3)
        {
            var local_290 = pGVar1;
            GStack_410 = local_290;
            this_01.SetData(GStack_410);
        }
        BGPFPBHEKJL = this.MPFDAMDOACI;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        this.SetCostume();
        this.CloseSubUi();
        return;
    }

    public void SetNonSelectingCostume()
    {
        GameObject pGVar1;
        pGVar1 = this.JAKKCPAEBKB.mGobjSelect;
        pGVar1 = pGVar1.gameObject;
        pGVar1.SetActive(false);
        return;
    }

    public void ShowCostumeList()
    {
        bool KFMOGKHCJPP;
        Transform pTVar1;
        UIToggle this_00;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Char_Equip_Btn_Costume_Equip");
        this_00 = pTVar1.GetComponent<UIToggle>();
        this_00.value = false;
        this.NLNKEKPIKPM.value = true;
        KFMOGKHCJPP = this.NLNKEKPIKPM.value;
        this.CostumeToggle(KFMOGKHCJPP);
        this.ClickCostumeInventory();
        return;
    }

    public void ShowRelicList(bool ONABENKMFJP)
    {
        this.KDNEOECEMHK.Set(ONABENKMFJP, false);
        this.ClickShowRelic(ONABENKMFJP);
        return;
    }

    public void ShowEquipList(bool ONABENKMFJP)
    {
        this.AAFFCJKKKNM.Set(ONABENKMFJP, false);
        this.ClickShowEquip(ONABENKMFJP);
        return;
    }

    public void SetSetEffects(CharacterObj EANLOPNHBIE)
    {
        UserInfo this_00;
        List<EquipmentObj> ODLIMNHCPFK;
        List<SetInfo> pLVar1;
        SetEffect[] pUVar3;
        GameObject BGPFPBHEKJL;
        int uVar4;

        this_00 = UserInfo.Instance;
        ODLIMNHCPFK = this_00.GetInstalledEquips(EANLOPNHBIE.mUID);
        pLVar1 = UtilityClass.GetSetEffectInfos(ODLIMNHCPFK);
        uVar4 = 0;
        while (true)
        {
            if ((this.GNGPHOAEPFH.Length) <= (uVar4))
            {
                int unaff_w21 = 0;
                while (true)
                {
                    var iVar4 = pLVar1.Count;
                    if (iVar4 <= unaff_w21)
                    {
                        if (0 < pLVar1.Count && EditorGameOption.IsValid_HiveModule)
                        {
                            MarketAnalytics.SendEvent(MarketAnalytics.Event.First_Set_Effect);
                        }
                        var pUVar6 = MACMCMBKPAE;
                        pUVar6.Reposition();
                        return;
                    }
                    var iVar8 = 0;
                    while (true)
                    {
                        var stack40 = pLVar1[unaff_w21];
                        if (stack40.mEffectNum <= iVar8)
                        {
                            unaff_w21++;
                            break;
                        }
                        var pUVar7 = GNGPHOAEPFH;
                        var BGPFPBHEKJL_00 = pUVar7[iVar8].mGo;
                        UtilityClass.SetActiveSafe(BGPFPBHEKJL_00, true);
                        var DECODEPLDBM = pUVar7[iVar8].mSpIcon;
                        stack40 = pLVar1[unaff_w21];
                        UIUtilityClass.SetSprite_EquipSetOption(DECODEPLDBM, stack40.mEquipmentSet.mId);
                        pUVar7 = GNGPHOAEPFH;
                        var this_01 = pUVar7[iVar8].mLbValue;
                        var stack10 = pLVar1[unaff_w21];
                        this_01.text = UIUtilityClass.GetSetName(stack10.mEquipmentSet.mId);
                        iVar8 += 1;
                    }
                }
            }
            pUVar3 = this.GNGPHOAEPFH;
            if ((pUVar3.Length) <= (uVar4))
            {
                break;
            }
            BGPFPBHEKJL = pUVar3[uVar4].mGo;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            uVar4 = (uVar4) + (1);
        }
    }

    public void RecvSetCostumeVisible(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        UserInfo this_00;
        UIManager this_01;
        UI_Char this_02;

        bVar2 = GDCDAPAAKAG.ContainsKey("costume_obj");
        if (!(bVar2))
        {
            return;
        }
        this_00 = UserInfo.Instance;
        var method_00 = GDCDAPAAKAG["costume_obj"] as Dictionary<string, object>;
        this_00.UpdateCostume(method_00, true);
        this.SetCostume();
        this_01 = UIManager.Instance;
        this_02 = this_01.GetCurrentMainUI() as UI_Char;
        this_02.RefreshCostume(true);
        return;
    }

    public void SetCostume()
    {
        int iVar1;
        bool bVar3;
        UserInfo this_00;
        GameObject pGVar8;
        TableManager pTVar9;
        string pSVar10;
        Transform pTVar11;
        UILabel pUVar12;
        EquipmentCostumeTableStr local_190;

        bVar3 = this.NLNKEKPIKPM.value;
        if (bVar3)
        {
            this_00 = UserInfo.Instance;
            var local_140 = this_00.GetEquipCostumeStr(this.FHKHNNOKAMK.mUID);
            var local_80 = local_140;
            var bVar4 = local_80.Equals(new EquipmentCostumeStr());
            if (!bVar4)
            {
                pTVar9 = TableManager.Instance;
                var local_140_00 = pTVar9.GetCharacterTable(this.FHKHNNOKAMK.mID);
                pTVar9 = TableManager.Instance;
                local_190 = pTVar9.GetEquipmentCostumeTable(local_80.mTableID);
                iVar1 = local_190.mMainOptionValue;
                this.JHBEKHFCOKE.value = local_80.mVisibleType != ECOSTUME_VISIBLE_TYPE.NONE;
                pGVar8 = this.JHBEKHFCOKE.gameObject;
                pGVar8.SetActive(true);
                pTVar9 = TableManager.Instance;
                bVar3 = pTVar9.IsBlockedFunctionControl("133_7_1");
                if (bVar3)
                {
                    this.DGFMOICAHCH.value = local_80.mVisibleType == ECOSTUME_VISIBLE_TYPE.MESH_AND_SHADER;
                    pGVar8 = this.DGFMOICAHCH.gameObject;
                    pGVar8.SetActive(local_140_00.mLegendType == ELEGEND_CHAR_TYPE.NORMAL);
                }
                pUVar12 = this.ECDBCLBJBAM;
                var bVar2 = local_80.mMainOptionType;
                pSVar10 = UIUtilityClass.GetDescription_StatName(bVar2);
                pUVar12.text = pSVar10;
                pUVar12 = this.EBOGEOFFNKC;
                pSVar10 = UtilityClass.StrFormat("{0}%", iVar1);
                pUVar12.text = pSVar10;
            }
            else
            {
                pGVar8 = this.JHBEKHFCOKE.gameObject;
                pGVar8.SetActive(false);
                pTVar9 = TableManager.Instance;
                bVar3 = pTVar9.IsBlockedFunctionControl("133_7_1");
                if (bVar3)
                {
                    pGVar8 = this.DGFMOICAHCH.gameObject;
                    pGVar8.SetActive(false);
                }
            }
            var local_1c0 = local_80;
            this.JAKKCPAEBKB.SetCostume(local_1c0);
            pTVar11 = this.ECDBCLBJBAM.transform;
            pTVar11 = pTVar11.parent;
            pGVar8 = pTVar11.gameObject;
            pGVar8.SetActive(!bVar4);
        }
        return;
    }

    public void SetNonSelecting()
    {
        bool uVar1;
        UI_Char_Equip_InstalledSlot this_00;

        var local_68 = this.MJGCMPCHLCF.GetEnumerator();
        uVar1 = local_68.MoveNext();
        while (uVar1)
        {
            var local_78 = local_68.Current;
            this_00 = local_78.Value;
            this_00.SetSelecting(false);
            uVar1 = local_68.MoveNext();
        }
        this._KFAIONCMMFC_k__BackingField.SetSelecting(false);
        this._KIMPKLNEFAA_k__BackingField.SetSelecting(false);
        return;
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
        int iVar6;
        bool GNBOKKOFMPI;
        Dictionary<EEQUIPMENT_SLOT, UI_Char_Equip_InstalledSlot> this_02;

        var local_160 = this.MJGCMPCHLCF.GetEnumerator();
        var local_90 = local_160;
        uVar2 = local_90.MoveNext();
        while (uVar2)
        {
            var local_a0 = local_90.Current;
            pUVar3 = local_a0.Value;
            var local_160_00 = EANLOPNHBIE;
            var GStack_220 = local_160_00;
            pUVar3.SetData(GStack_220, new());
            uVar2 = local_90.MoveNext();
        }
        pUVar4 = UserInfo.Instance;
        this_00 = pUVar4.GetInstalledEquips(EANLOPNHBIE.mUID);
        iVar6 = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (iVar6))
            {
                break;
            }
            var local_160_00 = this_00[iVar6];
            if (local_160_00.mSlot != EEQUIPMENT_SLOT.SET_STONE)
            {
                this_02 = this.MJGCMPCHLCF;
                var local_470 = this_00[iVar6];
                pUVar3 = this_02[local_470.mSlot];
                var local_160_01 = EANLOPNHBIE;
                var GStack_2b0 = this_00[iVar6];
                var GStack_370 = local_160_01;
                var GStack_3b8 = GStack_2b0;
                pUVar3.SetData(GStack_370, GStack_3b8);
            }
            iVar6 = (iVar6) + (1);
        }
        this_01 = TableManager.Instance;
        var local_470_00 = this_01.GetCharacterTable(EANLOPNHBIE.mID);
        pUVar3 = this._KFAIONCMMFC_k__BackingField;
        var local_160_02 = EANLOPNHBIE;
        pUVar3.SetData(local_160_02, new());
        if ((local_470_00.mGrade) < (6))
        {
            GNBOKKOFMPI = true;
        }
        else
        {
            GNBOKKOFMPI = (EANLOPNHBIE.mEnchant_level) < (5);
        }
        this._KFAIONCMMFC_k__BackingField.SetLock(GNBOKKOFMPI);
        pUVar3 = this._KIMPKLNEFAA_k__BackingField;
        local_160_02 = EANLOPNHBIE;
        pUVar3.SetData(local_160_02, new());
        this._KIMPKLNEFAA_k__BackingField.SetLock((local_470_00.mTranscendence) == (0));
        pUVar4 = UserInfo.Instance;
        var GStack_2b0_00 = pUVar4.GetCharEquipObj(EANLOPNHBIE.mUID);
        iVar6 = 0;
        do
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (iVar6))
            {
                return;
            }
            var local_160_03 = this_00[iVar6];
            if ((GStack_2b0_00.mEquipmentAwaken_1) == (local_160_03.mUID))
            {
                pUVar3 = this._KFAIONCMMFC_k__BackingField;
                local_160_02 = EANLOPNHBIE;
                var local_470_02 = this_00[iVar6];
                var GStack_740 = local_160_02;
                var GStack_788 = local_470_02;
                EANLOPNHBIE_00 = GStack_740;
                DKEENLDPPDI = GStack_788;
                pUVar3.SetData(EANLOPNHBIE_00, DKEENLDPPDI);
            }
            else
            {
                local_160_03 = this_00[iVar6];
                if ((GStack_2b0_00.mEquipmentAwaken_2) == (local_160_03.mUID))
                {
                    pUVar3 = this._KIMPKLNEFAA_k__BackingField;
                    local_160_02 = EANLOPNHBIE;
                    var local_470_02 = this_00[iVar6];
                    var GStack_848 = local_160_02;
                    var GStack_890 = local_470_02;
                    EANLOPNHBIE_00 = GStack_848;
                    DKEENLDPPDI = GStack_890;
                    pUVar3.SetData(EANLOPNHBIE_00, DKEENLDPPDI);
                }
            }
            iVar6 = (iVar6) + (1);
        } while (true);
    }

    public void TurnOn_EquipEffect(bool GLMCOGBPLFK)
    {
        GameObject pGVar1;
        pGVar1 = this.LGGCMOFNFBO;
        UtilityClass.SetActiveSafe(pGVar1, GLMCOGBPLFK);
        if (GLMCOGBPLFK)
        {
            pGVar1 = this.DNDCIGMHKFI;
            UtilityClass.SetActiveSafe(pGVar1, false);
            return;
        }
        return;
    }

    public void TurnOn_RelicEffect(bool GLMCOGBPLFK)
    {
        GameObject pGVar1;
        pGVar1 = this.DNDCIGMHKFI;
        UtilityClass.SetActiveSafe(pGVar1, GLMCOGBPLFK);
        if (GLMCOGBPLFK)
        {
            pGVar1 = this.LGGCMOFNFBO;
            UtilityClass.SetActiveSafe(pGVar1, false);
            return;
        }
        return;
    }

    public void SetDimmed(bool POCNBNHDDBG)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.MPFDAMDOACI;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
        return;
    }
}