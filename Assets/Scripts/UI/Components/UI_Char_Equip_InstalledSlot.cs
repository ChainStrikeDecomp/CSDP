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
            bVar1 = pUVar2 != null;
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

    private void ClickThis(eTYPE EODEHPPLFGM)
    {
        throw new NotImplementedException();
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

}