using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Equip_InstalledSlot : MonoBehaviour
{
    private GameDefine.EquipmentObj _HOEOAKPIIHJ_k__BackingField;
    private GameDefine.ERELIC_SLOT _DPBPNEOILHG_k__BackingField;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private GameDefine.EEQUIPMENT_SLOT MNJPEEJCNNJ;
    private UI_PortraitInfo_Equip BEENBJPPBFD;
    private UI_PortraitInfo_Relic ALGDNGBBEHN;
    private GameObject FGONILJPICI;
    private Transform BMKFAAKBNII;
    private Transform MGFFOECPGKJ;
    private GameObject EMHDINBOGAH;
    private Action<UI_Char_Equip_InstalledSlot> FBBJKAEHJDF;

    public EquipmentObj mEquipObj { get => _HOEOAKPIIHJ_k__BackingField; set => _HOEOAKPIIHJ_k__BackingField = value; }
    public ERELIC_SLOT mRelicSlot { get => _DPBPNEOILHG_k__BackingField; set => _DPBPNEOILHG_k__BackingField = value; }

    public enum eTYPE
    {
        NONE = 0,
        SHOW_INFO = 1,
        CHANGE = 2
    }

    public void Init(EEQUIPMENT_SLOT PNDOLNDIGDD, UI_Char_Equip_InstalledSlot.eTYPE EODEHPPLFGM, GameDefine.ERELIC_SLOT MKGNKPBIJKC)
    {
        bool bVar1;
        UIButton pUVar2;
        Transform pTVar4;
        GameObject pGVar5;
        UI_PortraitInfo_Equip this_01;
        UI_PortraitInfo_Relic this_02;
        UIButton pUVar6;

        this.MNJPEEJCNNJ = PNDOLNDIGDD;
        this._DPBPNEOILHG_k__BackingField = MKGNKPBIJKC;
        pUVar2 = this.GetComponent<UIButton>();
        // EODEHPPLFGM
        EventDelegate.Set(pUVar2.onClick, () =>
        {
            ClickThis(EODEHPPLFGM);
            return;
        });
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Item");
        bVar1 = pTVar4 != null;
        if (bVar1)
        {
            pGVar5 = pTVar4.gameObject;
            this_01 = pGVar5.AddComponent<UI_PortraitInfo_Equip>();
            this.BEENBJPPBFD = this_01;
            this_01.Init();
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Relic");
        bVar1 = pTVar4 != null;
        if (bVar1)
        {
            pGVar5 = pTVar4.gameObject;
            this_02 = pGVar5.AddComponent<UI_PortraitInfo_Relic>();
            this.ALGDNGBBEHN = this_02;
            this_02.Init();
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Selecting");
        bVar1 = pTVar4 != null;
        if (bVar1)
        {
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Selecting");
            pGVar5 = pTVar4.gameObject;
            this.FGONILJPICI = pGVar5;
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Lock");
        this.BMKFAAKBNII = pTVar4;
        bVar1 = pTVar4 != null;
        if (bVar1)
        {
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Lock");
            var pUVar2_et = pTVar4.GetComponent<UIEventTrigger>();
            bVar1 = pUVar2_et != null;
            if (bVar1)
            {

                EventDelegate.Set(pUVar2_et.onPress, () =>
                {
                    UIManager this_00;
                    UI_Popup_Relic_Open this_01;
                    Transform pTVar3;
                    Vector3 value;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Relic_Open) as UI_Popup_Relic_Open;
                    pTVar3 = this_01.transform;
                    if ((pTVar3) != (null))
                    {
                        pTVar3.parent = this.MGFFOECPGKJ;
                        pTVar3 = this_01.transform;
                        value = Vector3.zero;
                        if ((pTVar3) != (null))
                        {
                            pTVar3.localPosition = value;
                            this_01.Init(this._DPBPNEOILHG_k__BackingField);
                            return;
                        }
                    }
                });

                EventDelegate.Set(pUVar2_et.onRelease, () =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Relic_Open);
                    return;
                });
            }
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_SetFx");
        bVar1 = pTVar4 != null;
        if (bVar1)
        {
            pGVar5 = pTVar4.gameObject;
            this.EMHDINBOGAH = pGVar5;
            pUVar6 = pGVar5.GetComponent<UIButton>();
            EventDelegate.Set(pUVar6.onClick, () =>
            {
                if ((this.FBBJKAEHJDF) == (null))
                {
                    return;
                }
                FBBJKAEHJDF.Invoke(this);
                return;
            });
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("TooltipPos");
        this.MGFFOECPGKJ = pTVar4;
        return;
    }

    public void ClickThis(UI_Char_Equip_InstalledSlot.eTYPE EODEHPPLFGM)
    {
        EquipmentObj pGVar1;
        bool bVar5;
        bool uVar8;
        UIManager pUVar10;
        UserInfo pUVar13;
        UI_Goodwill_Char_Equip this_00;
        UI_Char_Equip this_01;
        UI_Char_Equip_List_Relic this_02;
        UI_Goodwill_Char_Equip_Popup_Relic_Installed this_03;
        UI_Goodwill_Char_Equip_Popup_Equip_Installed this_04;
        UI_Char_Equip_List_Equip this_05;
        UI_Char_Equip_Popup_Relic_Installed this_06;
        UI_Char_Equip_Popup_Equip_Installed this_07;
        Action this_08;
        UIManager.eSUB_UI GMMBKHGAHLI;

        if ((EODEHPPLFGM) == (eTYPE.CHANGE))
        {
            pUVar13 = UserInfo.Instance;
            bVar5 = pUVar13.IsDoingVisit();
            if (bVar5)
            {
                pUVar10 = UIManager.Instance;
                this_00 = pUVar10.GetSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Equip) as UI_Goodwill_Char_Equip;
                this_00.SetNonSelecting();
                pUVar10 = UIManager.Instance;
                pUVar10.DeleteSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Equip_Popup_Equip_Installed);
                pUVar10 = UIManager.Instance;
                GMMBKHGAHLI = UIManager.eSUB_UI.UI_Goodwill_Char_Equip_Popup_Relic_Installed;
            }
            else
            {
                pUVar10 = UIManager.Instance;
                this_01 = pUVar10.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip) as UI_Char_Equip;
                this_01.SetNonSelecting();
                pUVar10 = UIManager.Instance;
                pUVar10.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Installed);
                pUVar10 = UIManager.Instance;
                GMMBKHGAHLI = UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Installed;
            }
            pUVar10.DeleteSubUI(GMMBKHGAHLI);
            pGVar1 = this._HOEOAKPIIHJ_k__BackingField;
            var auStack_98 = pGVar1;
            uVar8 = auStack_98.Equals(new EquipmentObj());
            if (!uVar8)
            {
                if ((this._HOEOAKPIIHJ_k__BackingField.mSlot) == EEQUIPMENT_SLOT.SET_STONE)
                {
                    pUVar13 = UserInfo.Instance;
                    bVar5 = pUVar13.IsDoingVisit();
                    if (bVar5)
                    {
                        pUVar10 = UIManager.Instance;
                        this_03 = pUVar10.CreateSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Equip_Popup_Relic_Installed) as UI_Goodwill_Char_Equip_Popup_Relic_Installed;
                        var auStack_278 = this.FHKHNNOKAMK;
                        var auStack_440 = pGVar1;
                        var bVar2 = this._DPBPNEOILHG_k__BackingField;
                        var auStack_548 = auStack_440;
                        this_03.SetData(auStack_278, auStack_548, bVar2);
                    }
                    else
                    {
                        pUVar10 = UIManager.Instance;
                        this_06 = pUVar10.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Installed) as UI_Char_Equip_Popup_Relic_Installed;
                        var auStack_608 = this.FHKHNNOKAMK;
                        var auStack_650 = pGVar1;
                        var bVar2 = this._DPBPNEOILHG_k__BackingField;
                        var auStack_758 = auStack_650;
                        this_06.SetData(auStack_608, auStack_758, bVar2);
                    }
                }
                else
                {
                    pUVar13 = UserInfo.Instance;
                    bVar5 = pUVar13.IsDoingVisit();
                    if (bVar5)
                    {
                        pUVar10 = UIManager.Instance;
                        this_04 = pUVar10.CreateSubUI(UIManager.eSUB_UI.UI_Goodwill_Char_Equip_Popup_Equip_Installed) as UI_Goodwill_Char_Equip_Popup_Equip_Installed;
                        var auStack_818 = this.FHKHNNOKAMK;
                        var auStack_860 = pGVar1;
                        var auStack_968 = auStack_860;
                        this_04.SetData(auStack_818, auStack_968);
                    }
                    else
                    {
                        pUVar10 = UIManager.Instance;
                        this_07 = pUVar10.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Installed) as UI_Char_Equip_Popup_Equip_Installed;
                        var auStack_a28 = this.FHKHNNOKAMK;
                        var auStack_a70 = pGVar1;
                        var auStack_b78 = auStack_a70;
                        this_07.SetData(auStack_a28, auStack_b78, this.SetItemLock);
                    }
                }
                this.SetSelecting(true);
            }
            else
            {
                pUVar13 = UserInfo.Instance;
                bVar5 = pUVar13.IsDoingVisit();
                if (!(bVar5))
                {
                    if ((this.MNJPEEJCNNJ) == EEQUIPMENT_SLOT.SET_STONE)
                    {
                        pUVar10 = UIManager.Instance;
                        pUVar10.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Equip);
                        pUVar10 = UIManager.Instance;
                        this_02 = pUVar10.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Relic) as UI_Char_Equip_List_Relic;
                        bVar5 = this_02 == null;
                        if (bVar5)
                        {
                            pUVar10 = UIManager.Instance;
                            this_02 = pUVar10.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Relic) as UI_Char_Equip_List_Relic;
                        }
                        var GStack_338 = this.FHKHNNOKAMK;
                        this_02.SetData(GStack_338);
                    }
                    else
                    {
                        pUVar10 = UIManager.Instance;
                        pUVar10.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Relic);
                        pUVar10 = UIManager.Instance;
                        this_05 = pUVar10.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Equip) as UI_Char_Equip_List_Equip;
                        bVar5 = this_05 == null;
                        if (bVar5)
                        {
                            pUVar10 = UIManager.Instance;
                            this_05 = pUVar10.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_List_Equip) as UI_Char_Equip_List_Equip;
                        }
                        var auStack_278 = this.FHKHNNOKAMK;
                        var bVar2 = this.MNJPEEJCNNJ;
                        var GStack_3f8 = auStack_278;
                        this_05.SetData(GStack_3f8, bVar2);
                    }
                }
            }
        }
        else if (EODEHPPLFGM == eTYPE.SHOW_INFO)
        {
            pGVar1 = this._HOEOAKPIIHJ_k__BackingField;
            var auStack_98 = pGVar1;
            uVar8 = pGVar1.Equals(new EquipmentObj());
            if (!uVar8)
            {
                if ((this._HOEOAKPIIHJ_k__BackingField.mSlot) == EEQUIPMENT_SLOT.SET_STONE)
                {
                    pUVar10 = UIManager.Instance;
                    var pBVar11 = pUVar10.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Relic) as UI_Popup_Relic;
                    var auStack_e0 = pGVar1;
                    var GStack_128 = auStack_e0;
                    pBVar11.Init(GStack_128);
                }
                else
                {
                    pUVar10 = UIManager.Instance;
                    var pBVar11 = pUVar10.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Equip) as UI_Popup_Equip;
                    var auStack_170 = pGVar1;
                    var GStack_1b8 = auStack_170;
                    pBVar11.Init(GStack_1b8);
                }
            }
        }
        return;
    }

    public void SetInsertFx(bool ONABENKMFJP, Action<UI_Char_Equip_InstalledSlot> ABPNELFPGCD)
    {
        bool bVar1;
        GameObject x;
        GameObject BGPFPBHEKJL;
        x = this.EMHDINBOGAH;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.EMHDINBOGAH;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, ONABENKMFJP);
            this.FBBJKAEHJDF = ABPNELFPGCD;
        }
        return;
    }

    public void SetSelecting(bool POCNBNHDDBG)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        GameObject x;

        x = this.FGONILJPICI;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.FGONILJPICI;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, POCNBNHDDBG);
            return;
        }
        return;
    }

    public void SetItemLock()
    {
        UserInfo this_00;
        UI_PortraitInfo_Equip this_01;
        EquipmentObj GStack_78;

        this_01 = this.BEENBJPPBFD;
        this_00 = UserInfo.Instance;
        GStack_78 = this_00.GetEquip(this._HOEOAKPIIHJ_k__BackingField.mUID);
        this_01.LockItem((GStack_78.mIsLock) == (1));
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE, EquipmentObj DKEENLDPPDI)
    {
        bool bVar1;
        bool uVar4;
        GameObject pGVar6;
        UI_PortraitInfo_Equip pUVar7;
        UI_PortraitInfo_Relic pUVar8;
        EquipmentObj GStack_160;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        this._HOEOAKPIIHJ_k__BackingField = DKEENLDPPDI;
        this.SetInsertFx(false, null);
        var auStack_88 = this._HOEOAKPIIHJ_k__BackingField;
        uVar4 = auStack_88.Equals(new EquipmentObj());
        if (!uVar4)
        {
            if ((DKEENLDPPDI.mSlot) == EEQUIPMENT_SLOT.SET_STONE)
            {
                pGVar6 = this.ALGDNGBBEHN.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, true);
                pUVar8 = this.ALGDNGBBEHN;
                GStack_160 = DKEENLDPPDI;
                pUVar8.SetData(GStack_160, false);
            }
            else
            {
                pGVar6 = this.BEENBJPPBFD.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, true);
                pUVar7 = this.BEENBJPPBFD;
                var auStack_118 = DKEENLDPPDI;
                pUVar7.SetData(auStack_118, false);
                this.SetItemLock();
            }
        }
        else
        {
            pUVar7 = this.BEENBJPPBFD;
            bVar1 = pUVar7 != null;
            if (bVar1)
            {
                pGVar6 = this.BEENBJPPBFD.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, false);
            }
            pUVar8 = this.ALGDNGBBEHN;
            bVar1 = pUVar8 != null;
            if (bVar1)
            {
                pGVar6 = this.ALGDNGBBEHN.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, false);
            }
        }
        return;
    }

    public void SetLock(bool GNBOKKOFMPI)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        Transform x;
        x = this.BMKFAAKBNII;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.BMKFAAKBNII.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, GNBOKKOFMPI);
            return;
        }
        return;
    }


}