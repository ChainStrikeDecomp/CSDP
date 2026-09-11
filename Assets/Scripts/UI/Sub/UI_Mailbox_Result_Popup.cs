using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Mailbox_Result_Popup : BaseSubUI
{
    private UI_UPGridReuse OKANNJAGFLH;
    private List<GameDefine.RewardItemObj> AMMLDDNHKGJ;

    public class Slot : MonoBehaviour
    {
        private UILabel LJGPIBIDCMC;
        private UILabel CLBPGHHJPOK;
        private UI_PortraitInfo BNLKLGBLHPN;
        private UIEventTrigger EMABBPKCADG;
        private UI_PortraitInfo_Equip HHDCLGBKOLN;
        private UIEventTrigger BKCEDLLMGPN;
        private UISprite MDCEIFPBLPD;
        private UIEventTrigger JOEABCEBOLH;

        public void Awake()
        {
            Transform pTVar1;
            Transform pTVar2;
            UILabel pUVar3;
            GameObject pGVar4;
            UI_PortraitInfo this_00;
            UIEventTrigger pUVar5;
            UI_PortraitInfo_Equip this_01;
            UISprite pUVar6;

            pTVar1 = this.transform;
            pTVar2 = pTVar1.Find("Label_Name");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.LJGPIBIDCMC = pUVar3;
            pTVar2 = pTVar1.Find("Label_Name/Label_Count");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.CLBPGHHJPOK = pUVar3;
            pTVar2 = pTVar1.Find("Icon/Char");
            pGVar4 = pTVar2.gameObject;
            this_00 = pGVar4.AddComponent<UI_PortraitInfo>();
            this.BNLKLGBLHPN = this_00;
            this_00.Init();
            pTVar2 = this.BNLKLGBLHPN.transform;
            pUVar5 = pTVar2.GetComponent<UIEventTrigger>();
            this.EMABBPKCADG = pUVar5;
            pTVar2 = pTVar1.Find("Icon/Equip");
            pGVar4 = pTVar2.gameObject;
            this_01 = pGVar4.AddComponent<UI_PortraitInfo_Equip>();
            this.HHDCLGBKOLN = this_01;
            this_01.Init();
            pTVar2 = this.HHDCLGBKOLN.transform;
            pUVar5 = pTVar2.GetComponent<UIEventTrigger>();
            this.BKCEDLLMGPN = pUVar5;
            pTVar2 = pTVar1.Find("Icon/Item/Item");
            pUVar6 = pTVar2.GetComponent<UISprite>();
            this.MDCEIFPBLPD = pUVar6;
            pTVar1 = pTVar1.Find("Icon/Item");
            pUVar5 = pTVar1.GetComponent<UIEventTrigger>();
            this.JOEABCEBOLH = pUVar5;
            return;
        }

        public void Set(RewardItemObj BGPFPBHEKJL)
        {
            GameObject pGVar2;
            TableManager pTVar3;
            UIAtlas pUVar5;
            string pSVar7;
            UI_PortraitInfo_Equip this_02;
            UILabel pUVar9;
            List<EventDelegate> pLVar10;
            UI_PortraitInfo this_03;
            List<RewardItemObj.Item> pLVar11;
            UISprite pUVar12;
            int iStack_554;
            EquipmentObj GStack_550;
            CharacterObj GStack_508;

            var obj = BGPFPBHEKJL;
            this.LJGPIBIDCMC.text = string.Empty;
            this.CLBPGHHJPOK.text = string.Empty;
            pGVar2 = this.BNLKLGBLHPN.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pGVar2 = this.HHDCLGBKOLN.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pGVar2 = this.MDCEIFPBLPD.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            var cVar1 = obj.mItemType;
            if ((cVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
            {
                pGVar2 = this.HHDCLGBKOLN.gameObject;
                UtilityClass.SetActiveSafe(pGVar2, true);
                pTVar3 = TableManager.Instance;
                pLVar11 = obj.mReward_item_obj_list;
                var GStack_198 = pLVar11[0];
                var auStack_448 = pTVar3.GetEquipmentMainTable(GStack_198.mEquipObj.mID);
                var tbEquip = auStack_448;
                this_02 = this.HHDCLGBKOLN;
                pLVar11 = obj.mReward_item_obj_list;
                var auStack_388 = pLVar11[0];
                var auStack_250 = auStack_388.mEquipObj;
                GStack_550 = auStack_250;
                this_02.SetData(GStack_550, false);
                this.LJGPIBIDCMC.text = tbEquip.mNameDesStr;
                pLVar10 = this.BKCEDLLMGPN.onClick;
                EventDelegate.Set(pLVar10, () =>
                {
                    UIManager pUVar3;
                    UI_Popup_Equip_Result this_00;
                    UI_Popup_Relic_Result this_01;
                    List<RewardItemObj.Item> pLVar7;

                    var iVar1 = tbEquip.mEquipmentType;
                    if ((iVar1) == EQUIPMENT_TYPE.RELIC)
                    {
                        pUVar3 = UIManager.Instance;
                        this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Relic_Result) as UI_Popup_Relic_Result;
                        pLVar7 = obj.mReward_item_obj_list;
                        var auStack_330 = pLVar7[0];
                        var GStack_3c0 = auStack_330.mEquipObj;
                        this_01.Init(GStack_3c0, null);
                    }
                    else if (iVar1 == EQUIPMENT_TYPE.EQUIP)
                    {
                        pUVar3 = UIManager.Instance;
                        this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Equip_Result) as UI_Popup_Equip_Result;
                        pLVar7 = obj.mReward_item_obj_list;
                        var auStack_330 = pLVar7[0];
                        var GStack_1f8 = auStack_330.mEquipObj;
                        this_00.Init(GStack_1f8, null, 0, null, false);
                    }
                    return;
                });
                return;
            }
            else if (cVar1 == EGAME_GOODS_TYPE.ITEM)
            {
                pGVar2 = this.MDCEIFPBLPD.gameObject;
                UtilityClass.SetActiveSafe(pGVar2, true);
                pTVar3 = TableManager.Instance;
                var GStack_198 = obj.mReward_item_obj_list[0];
                var auStack_448 = pTVar3.GetItemInfo(GStack_198.mItemObj.mId);
                var item = auStack_448;
                pTVar3 = TableManager.Instance;
                var auStack_250 = pTVar3.GetCommonRscInfo(item.mCommonRscTableId);
                pUVar12 = this.MDCEIFPBLPD;
                pUVar5 = UIUtilityClass.LoadAtlas(auStack_250.mRsc1);
                pUVar12.atlas = pUVar5;
                this.MDCEIFPBLPD.spriteName = auStack_250.mRsc1_Sprite;
                pUVar9 = this.CLBPGHHJPOK;
                var auStack_388 = obj.mReward_item_obj_list[0];
                iStack_554 = auStack_388.mItemObj.mCount;
                pSVar7 = UtilityClass.StrFormat("x{0}", iStack_554);
                pUVar9.text = pSVar7;
                this.LJGPIBIDCMC.text = item.mNameStr;
                pLVar10 = this.JOEABCEBOLH.onClick;
                EventDelegate.Set(pLVar10, () =>
                {
                    UIManager this_00;
                    UI_Common_MaterialTooltip this_01;
                    ItemTableStr GStack_c8;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
                    var auStack_78 = item;
                    GStack_c8 = auStack_78;
                    this_01.SetData(GStack_c8);
                    return;
                });
                return;
            }
            else
            {
                if ((cVar1) == EGAME_GOODS_TYPE.CHAR)
                {
                    pGVar2 = this.BNLKLGBLHPN.gameObject;
                    UtilityClass.SetActiveSafe(pGVar2, true);
                    pTVar3 = TableManager.Instance;
                    var GStack_198 = obj.mReward_item_obj_list[0];
                    var auStack_250 = pTVar3.GetCharacterTable(GStack_198.mCharObj.mID);
                    this_03 = this.BNLKLGBLHPN;
                    var auStack_388 = obj.mReward_item_obj_list[0];
                    var auStack_448 = auStack_388;
                    GStack_508 = auStack_448.mCharObj;
                    this_03.SetData(GStack_508, GameDefine.EPARTY_TYPE.USER, null);
                    this.LJGPIBIDCMC.text = auStack_250.mCharNameStr;
                    pLVar10 = this.EMABBPKCADG.onClick;
                    EventDelegate.Set(pLVar10, () =>
                    {
                        UIManager this_00;
                        UI_Popup_PlayerInfo this_01;
                        List<RewardItemObj.Item> this_02;

                        this_00 = UIManager.Instance;
                        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo) as UI_Popup_PlayerInfo;
                        this_02 = obj.mReward_item_obj_list;
                        var auStack_188 = this_02[0];
                        var auStack_2f8 = auStack_188;
                        this_01.Init(auStack_188.mCharObj.mID, auStack_188.mCharObj.mLevel, false, auStack_188.mCharObj);
                        return;
                    });
                    pLVar10 = this.EMABBPKCADG.onRelease;
                    EventDelegate.Set(pLVar10, this.StopAllCoroutines);
                    return;
                }
                else
                {
                    pGVar2 = this.MDCEIFPBLPD.gameObject;
                    UtilityClass.SetActiveSafe(pGVar2, true);
                    pTVar3 = TableManager.Instance;
                    var auStack_388_1 = pTVar3.GetGoodsTable(obj.mItemType);
                    var goodsTable = auStack_388_1;
                    pTVar3 = TableManager.Instance;
                    var auStack_448_1 = pTVar3.GetCommonRscInfo(goodsTable.mResourceID);
                    pUVar12 = this.MDCEIFPBLPD;
                    pUVar5 = UIUtilityClass.LoadAtlas(auStack_448_1.mRsc1);
                    pUVar12.atlas = pUVar5;
                    this.MDCEIFPBLPD.spriteName = auStack_448_1.mRsc1_Sprite;
                    pUVar9 = this.CLBPGHHJPOK;
                    var GStack_198_1 = obj.mReward_item_obj_list[0];
                    pSVar7 = UtilityClass.StrFormat("x{0}", GStack_198_1.mItemObj.mCount);
                    pUVar9.text = pSVar7;
                    this.LJGPIBIDCMC.text = goodsTable.mNameDesStr;
                    pLVar10 = this.JOEABCEBOLH.onClick;
                    EventDelegate.Set(pLVar10, () =>
                    {
                        UIManager this_00;
                        UI_Common_MaterialTooltip this_01;
                        GoodsStr GStack_b8;

                        this_00 = UIManager.Instance;
                        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
                        var auStack_70 = goodsTable;
                        GStack_b8 = auStack_70;
                        this_01.SetData_1(GStack_b8);
                        return;
                    });
                    return;
                }
            }
        }
    }

    public override void Awake()
    {
        Transform pTVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        UIButton pUVar6;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base");
        pTVar2 = pTVar1.Find("Title/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("letter_sys_017");
        pUVar3.text = pSVar5;
        pTVar2 = pTVar1.Find("UI_UI_Mailbox_Result_Popup_Btn_Ok/Label_Ok");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0001");
        pUVar3.text = pSVar5;
        pTVar2 = pTVar1.Find("UI_UI_Mailbox_Result_Popup_Btn_Ok");
        pUVar6 = pTVar2.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar6.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickBack);
        pTVar1 = pTVar1.Find("List/Grid");
        var pUVar6_1 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar6_1;
        pUVar6_1.InitSlots<Slot>(this.InitSlot);
        this.OKANNJAGFLH.UpdateSlotDatas(0);
        return;
    }

    public UI_Mailbox_Result_Popup()
    {
        List<RewardItemObj> this_00;

        this_00 = new();
        this.AMMLDDNHKGJ = this_00;
        return;
    }

    public void ClickBack()
    {
        bool bVar1;
        UserInfo this_00;
        CommonMessageBox this_01;
        TableManager pTVar2;
        string NIALLLEJJJA;
        string AHFAENKFOJE;
        UIManager this_02;
        string AACDGMKJPIM;

        this_00 = UserInfo.Instance;
        bVar1 = this_00.mIsGetMailBoxCharSlotOver;
        if (bVar1)
        {
            this_01 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("letter_sys_020");
            AACDGMKJPIM = String.Empty;
            pTVar2 = TableManager.Instance;
            AHFAENKFOJE = pTVar2.GetDescription("common0003");
            this_01.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AHFAENKFOJE, null);
        }
        this_02 = UIManager.Instance;
        this_02.DeleteSubUI(UIManager.eSUB_UI.UI_Mailbox_Result_Popup);
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int IDMNGAEOCBB)
    {
        Slot this_00;
        RewardItemObj BGPFPBHEKJL;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        BGPFPBHEKJL = this.AMMLDDNHKGJ[IDMNGAEOCBB];
        this_00.Set(BGPFPBHEKJL);
        return;
    }

    public void Set(List<object> GKMEFHBPPKM)
    {
        int iVar2;
        Dictionary<string, object> GDCDAPAAKAG;
        UI_UPGridReuse this_00;
        int index;
        RewardItemObj EOLKNNEFNDK;

        this.AMMLDDNHKGJ.Clear();
        index = 0;
        while (true)
        {
            iVar2 = GKMEFHBPPKM.Count;
            if ((iVar2) <= (index))
            {
                this_00 = this.OKANNJAGFLH;
                iVar2 = this.AMMLDDNHKGJ.Count;
                if ((this_00) != (null))
                {
                    this_00.UpdateSlotDatas(iVar2);
                    return;
                }
            }
            GDCDAPAAKAG = GKMEFHBPPKM[index] as Dictionary<string, object>;
            EOLKNNEFNDK = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG, false);
            UIUtilityClass.InsertToInven(EOLKNNEFNDK);
            if ((this.AMMLDDNHKGJ) == (null))
            {
                break;
            }
            this.AMMLDDNHKGJ.Add(EOLKNNEFNDK);
            index = (index) + (1);
        }
    }
}