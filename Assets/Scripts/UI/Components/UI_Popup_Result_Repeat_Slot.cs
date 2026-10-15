using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Popup_Result_Repeat_Slot : MonoBehaviour
{
    private UI_Result_Sub_Reward.Reward KHPHNMJNDJK;
    private GameObject KPFHEEEBINB;

    public void Awake()
    {
        GameObject pGVar1;
        Transform pTVar2;
        UI_PortraitInfo pUVar3;
        UIEventTrigger pUVar4;
        UI_PortraitInfo_Equip pUVar5;
        UISprite pUVar6;
        UILabel pUVar7;

        pGVar1 = this.gameObject;
        this.KHPHNMJNDJK.mGoThis = pGVar1;
        pTVar2 = pGVar1.transform;
        pTVar2 = pTVar2.Find("Char");
        pGVar1 = pTVar2.gameObject;
        pUVar3 = pGVar1.AddComponent<UI_PortraitInfo>();
        this.KHPHNMJNDJK.mChar = pUVar3;
        pUVar3.Init();
        pUVar3 = this.KHPHNMJNDJK.mChar;
        pGVar1 = pUVar3.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pUVar3 = this.KHPHNMJNDJK.mChar;
        pUVar4 = pUVar3.GetComponent<UIEventTrigger>();
        pGVar1 = this.KHPHNMJNDJK.mGoThis;
        this.KHPHNMJNDJK.mEtChar = pUVar4;
        pTVar2 = pGVar1.transform;
        pTVar2 = pTVar2.Find("Equip");
        pGVar1 = pTVar2.gameObject;
        pUVar5 = pGVar1.AddComponent<UI_PortraitInfo_Equip>();
        this.KHPHNMJNDJK.mEquip = pUVar5;
        pUVar5.Init();
        pUVar5 = this.KHPHNMJNDJK.mEquip;
        pGVar1 = pUVar5.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pUVar5 = this.KHPHNMJNDJK.mEquip;
        pUVar4 = pUVar5.GetComponent<UIEventTrigger>();
        pGVar1 = this.KHPHNMJNDJK.mGoThis;
        this.KHPHNMJNDJK.mEtEquip = pUVar4;
        pTVar2 = pGVar1.transform;
        pTVar2 = pTVar2.Find("Item/Item");
        pUVar6 = pTVar2.GetComponent<UISprite>();
        pGVar1 = this.KHPHNMJNDJK.mGoThis;
        this.KHPHNMJNDJK.mSpItem = pUVar6;
        pTVar2 = pGVar1.transform;
        pTVar2 = pTVar2.Find("Item/Label_Info");
        pGVar1 = pTVar2.gameObject;
        pUVar7 = pGVar1.GetComponent<UILabel>();
        pUVar6 = this.KHPHNMJNDJK.mSpItem;
        this.KHPHNMJNDJK.mLbNum = pUVar7;
        pTVar2 = pUVar6.transform;
        pTVar2 = pTVar2.parent;
        pGVar1 = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pUVar6 = this.KHPHNMJNDJK.mSpItem;
        pTVar2 = pUVar6.transform;
        pTVar2 = pTVar2.parent;
        pUVar4 = pTVar2.GetComponent<UIEventTrigger>();
        this.KHPHNMJNDJK.mEtItem = pUVar4;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Selecting");
        pGVar1 = pTVar2.gameObject;
        this.KPFHEEEBINB = pGVar1;
        return;
    }

    public void SetData(UI_Popup_Result_Repeat.eSTATE IINBFAGPPKF, List<RepeatReward> IIPKCEKBPLB, RepeatReward EILCMKIKNMM, Action<RepeatReward> AAJMMPLFGAJ, Action NEAFEDEKFJK, Action CPJFANCMHEJ)
    {
        bool bVar3;
        int iVar4;
        GameObject pGVar6;
        Transform pTVar7;
        TableManager pTVar8;
        UserInfo pPVar9;
        string pSVar11;
        UserInfo this_02;
        UIAtlas pUVar12;
        UIEventTrigger pUVar15;
        List<EventDelegate> GKMEFHBPPKM;
        UILabel pUVar16;
        List<RewardItemObj.Item> pLVar17;
        UI_PortraitInfo pUVar18;
        UI_PortraitInfo_Equip pUVar19;
        UISprite pUVar20;
        List<RepeatReward> this_04;

        var local_2f0 = EILCMKIKNMM;
        var state  = IINBFAGPPKF;
        var onRemoveAndUpdate = AAJMMPLFGAJ;
        var selectedEquips = IIPKCEKBPLB;
        var onSetSell = NEAFEDEKFJK;
        var onSetDismantle = CPJFANCMHEJ;
        var repeatReward = local_2f0;
        pLVar17 = repeatReward.mRewardItemObj.mReward_item_obj_list;
        var local_198 = pLVar17[0];
        var rewardItem = local_198;
        pUVar18 = this.KHPHNMJNDJK.mChar;
        pGVar6 = pUVar18.gameObject;
        pGVar6.SetActive(false);
        pUVar19 = this.KHPHNMJNDJK.mEquip;
        pGVar6 = pUVar19.gameObject;
        pGVar6.SetActive(false);
        pUVar20 = this.KHPHNMJNDJK.mSpItem;
        pTVar7 = pUVar20.transform;
        pTVar7 = pTVar7.parent;
        pGVar6 = pTVar7.gameObject;
        pGVar6.SetActive(false);
        pGVar6 = this.KPFHEEEBINB;
        bVar3 = false;
        this_04 = selectedEquips;
        if ((state == UI_Popup_Result_Repeat.eSTATE.SELECT) && this_04 != null)
        {
            bVar3 = this_04.Exists((RepeatReward LGMPNDOONNL) =>
            {
                var uStack_50 = repeatReward;
                var bVar1 = LGMPNDOONNL.Equals(uStack_50);
                return bVar1;
            });
        }
        pGVar6.SetActive(bVar3);
        switch (repeatReward.mRewardItemObj.mItemType)
        {
            case EGAME_GOODS_TYPE.NONE:
                return;
            case EGAME_GOODS_TYPE.CHAR:
                pUVar18 = this.KHPHNMJNDJK.mChar;
                local_198 = rewardItem;
                var GStack_258 = local_198;
                pUVar18.SetData(GStack_258.mCharObj, EPARTY_TYPE.USER, null);
                pUVar18 = this.KHPHNMJNDJK.mChar;
                pGVar6 = pUVar18.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, true);
                pUVar15 = this.KHPHNMJNDJK.mEtChar;
                GKMEFHBPPKM = pUVar15.onClick;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    int EEMBMICGNJJ;
                    int OMAHPJCPLCM;
                    UIManager this_00;
                    UI_Popup_PlayerInfo this_01;
                    CharacterObj GStack_1c0;

                    if ((state) == UI_Popup_Result_Repeat.eSTATE.ALL)
                    {
                        this_00 = UIManager.Instance;
                        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo) as UI_Popup_PlayerInfo;
                        EEMBMICGNJJ = rewardItem.mCharObj.mID;
                        OMAHPJCPLCM = rewardItem.mCharObj.mLevel;
                        var auStack_100 = rewardItem;
                        GStack_1c0 = auStack_100.mCharObj;
                        this_01.Init(EEMBMICGNJJ, OMAHPJCPLCM, false, GStack_1c0);
                    }
                    return;
                });
                break;
            case EGAME_GOODS_TYPE.ITEM:
                pTVar8 = TableManager.Instance;
                var local_198_00 = pTVar8.GetItemInfo(rewardItem.mItemObj.mId);
                var item = local_198_00;
                pTVar8 = TableManager.Instance;
                var local_2f0_00 = pTVar8.GetCommonRscInfo(item.mCommonRscTableId);
                pUVar20 = this.KHPHNMJNDJK.mSpItem;
                pUVar12 = UIUtilityClass.LoadAtlas(local_2f0_00.mRsc1);
                pUVar20.atlas = pUVar12;
                pUVar20 = this.KHPHNMJNDJK.mSpItem;
                pUVar20.spriteName = local_2f0_00.mRsc1_Sprite;
                pUVar16 = this.KHPHNMJNDJK.mLbNum;
                var local_2f4 = rewardItem.mItemObj.mCount;
                pSVar11 = UtilityClass.StrFormat("x{0}", local_2f4);
                pUVar16.text = pSVar11;
                pUVar20 = this.KHPHNMJNDJK.mSpItem;
                pTVar7 = pUVar20.transform;
                pTVar7 = pTVar7.parent;
                pGVar6 = pTVar7.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, true);
                pUVar15 = this.KHPHNMJNDJK.mEtItem;
                GKMEFHBPPKM = pUVar15.onClick;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    UIManager this_00;
                    UI_Common_MaterialTooltip this_01;
                    ItemTableStr GStack_c8;

                    if ((state) == UI_Popup_Result_Repeat.eSTATE.ALL)
                    {
                        this_00 = UIManager.Instance;
                        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
                        var auStack_78 = item;
                        GStack_c8 = auStack_78;
                        this_01.SetData(GStack_c8);
                    }
                    return;
                });
                break;
            case EGAME_GOODS_TYPE.EQUIPMENT:
                pUVar19 = this.KHPHNMJNDJK.mEquip;
                var local_198_01 = rewardItem.mEquipObj;
                var GStack_2a0 = local_198_01;
                pUVar19.SetData(GStack_2a0, false);
                pUVar19 = this.KHPHNMJNDJK.mEquip;
                this_02 = UserInfo.Instance;
                var local_2f0_01 = this_02.GetEquip(rewardItem.mEquipObj.mUID);
                pUVar19.LockItem((local_2f0_01.mIsLock) == (1));
                pUVar19 = this.KHPHNMJNDJK.mEquip;
                pUVar19.SetDismantled(repeatReward.mState == RepeatReward.eSTATE.DISMANTLED);
                pUVar19 = this.KHPHNMJNDJK.mEquip;
                pUVar19.SetSold(repeatReward.mState == RepeatReward.eSTATE.SOLD);
                pUVar19 = this.KHPHNMJNDJK.mEquip;
                pGVar6 = pUVar19.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, true);
                pUVar15 = this.KHPHNMJNDJK.mEtEquip;
                GKMEFHBPPKM = pUVar15.onClick;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    bool bVar2;
                    TableManager this_00;
                    UIManager pUVar3;
                    UI_Popup_Equip_Result this_01;
                    UI_Popup_Relic_Result this_02;
                    UserInfo this_03;
                    GameObject this_04;
                    List<RepeatReward> this_05;
                    EquipmentObj pGVar8;

                    if (repeatReward.mState == RepeatReward.eSTATE.SOLD || repeatReward.mState == RepeatReward.eSTATE.DISMANTLED)
                    {
                        return;
                    }
                    this_00 = TableManager.Instance;
                    pGVar8 = rewardItem.mEquipObj;
                    var auStack_1d0 = this_00.GetEquipmentMainTable(pGVar8.mID);
                    if ((auStack_1d0.mEquipmentType) != EQUIPMENT_TYPE.RELIC)
                    {
                        if ((auStack_1d0.mEquipmentType) != EQUIPMENT_TYPE.EQUIP)
                        {
                            return;
                        }
                        if ((state) == UI_Popup_Result_Repeat.eSTATE.SELECT)
                        {
                            this_05 = selectedEquips;
                            bVar2 = this_05.Exists((RepeatReward LGMPNDOONNL) =>
                            {
                                var uStack_50 = repeatReward;
                                var bVar1 = LGMPNDOONNL.Equals(uStack_50);
                                return bVar1;
                            });
                            if (bVar2)
                            {
                                var uStack_260_00 = repeatReward;
                                var auStack_1d0_01 = uStack_260_00;
                                selectedEquips.Remove(auStack_1d0_01);
                                if ((onSetSell) != (null))
                                {
                                    onSetSell.Invoke();
                                }
                                if ((onSetDismantle) != (null))
                                {
                                    onSetDismantle.Invoke();
                                }
                                this_04 = this.KPFHEEEBINB;
                                bVar2 = false;
                            }
                            else
                            {
                                this_03 = UserInfo.Instance;
                                var auStack_1d0_01 = this_03.GetEquip(rewardItem.mEquipObj.mUID);
                                if ((auStack_1d0_01.mIsLock) != (0))
                                {
                                    return;
                                }
                                var uStack_260_00 = repeatReward;
                                var auStack_1d0_02 = uStack_260_00;
                                selectedEquips.Add(auStack_1d0_02);
                                if ((onSetSell) != (null))
                                {
                                    onSetSell.Invoke();
                                }
                                if ((onSetDismantle) != (null))
                                {
                                    onSetDismantle.Invoke();
                                }
                                this_04 = this.KPFHEEEBINB;
                                bVar2 = true;
                            }
                            this_04.SetActive(bVar2);
                            return;
                        }
                        if ((state) != UI_Popup_Result_Repeat.eSTATE.ALL)
                        {
                            return;
                        }
                        pUVar3 = UIManager.Instance;
                        this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Equip_Result) as UI_Popup_Equip_Result;
                        var auStack_1d0_00 = pGVar8;
                        var auStack_d0 = pGVar8;
                        var auStack_88 = auStack_d0;
                        var GStack_218 = auStack_88;
                        this_01.Init(GStack_218, () =>
                        {
                            RepeatReward GStack_40;
                            if ((onRemoveAndUpdate) != (null))
                            {
                                GStack_40 = repeatReward;
                                onRemoveAndUpdate.Invoke(GStack_40);
                            }
                            return;
                        }, 0, null, true);
                        return;
                    }
                    if ((state) == UI_Popup_Result_Repeat.eSTATE.SELECT)
                    {
                        this_05 = selectedEquips;
                        bVar2 = this_05.Exists((RepeatReward LGMPNDOONNL) =>
                        {
                            var uStack_50 = repeatReward;
                            var bVar1 = LGMPNDOONNL.Equals(uStack_50);
                            return bVar1;
                        });
                        if (bVar2)
                        {
                            var uStack_260_00 = repeatReward;
                            var auStack_1d0_01 = uStack_260_00;
                            selectedEquips.Remove(auStack_1d0_01);
                            if ((onSetSell) != (null))
                            {
                                onSetSell.Invoke();
                            }
                            if ((onSetDismantle) != (null))
                            {
                                onSetDismantle.Invoke();
                            }
                            this_04 = this.KPFHEEEBINB;
                            bVar2 = false;
                        }
                        else
                        {
                            this_03 = UserInfo.Instance;
                            var auStack_1d0_01 = this_03.GetEquip(rewardItem.mEquipObj.mUID);
                            if ((auStack_1d0_01.mIsLock) != (0))
                            {
                                return;
                            }
                            var uStack_260_00 = repeatReward;
                            var auStack_1d0_02 = uStack_260_00;
                            selectedEquips.Add(auStack_1d0_02);
                            if ((onSetSell) != (null))
                            {
                                onSetSell.Invoke();
                            }
                            if ((onSetDismantle) != (null))
                            {
                                onSetDismantle.Invoke();
                            }
                            this_04 = this.KPFHEEEBINB;
                            bVar2 = true;
                        }
                        this_04.SetActive(bVar2);
                        return;
                    }
                    if ((state) != UI_Popup_Result_Repeat.eSTATE.ALL)
                    {
                        return;
                    }
                    pUVar3 = UIManager.Instance;
                    this_02 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Relic_Result) as UI_Popup_Relic_Result;
                    var uStack_260 = pGVar8;
                    var auStack_160 = pGVar8;
                    var auStack_118 = auStack_160;
                    var GStack_2a8 = auStack_118;
                    this_02.Init(GStack_2a8, () =>
                    {
                        RepeatReward GStack_40;

                        if ((onRemoveAndUpdate) != (null))
                        {
                            GStack_40 = repeatReward;
                            onRemoveAndUpdate.Invoke(GStack_40);
                        }
                        return;
                    });
                    return;
                });
                break;
            default:
                pTVar8 = TableManager.Instance;
                var local_198_02 = pTVar8.GetGoodsTable(repeatReward.mRewardItemObj.mItemType);
                var goodsTable = local_198_02;
                if (repeatReward.mRewardItemObj.mItemType == EGAME_GOODS_TYPE.EVENT_CASH)
                {
                    pTVar8 = TableManager.Instance;
                    pPVar9 = UserInfo.Instance;
                    pSVar11 = string.Format("event_item_{0:D2}", pPVar9.mEventGoodsType);
                    iVar4 = pTVar8.GetCommonRscUID(pSVar11);
                    pTVar8 = TableManager.Instance;
                    pPVar9 = UserInfo.Instance;
                    local_2f4 = pPVar9.mEventGoodsType;
                    pSVar11 = string.Format("event_item_{0:D2}", local_2f4);
                    var pOVar5 = pTVar8.GetDescription(pSVar11);
                    goodsTable.mNameDesStr = pOVar5;
                    pTVar8 = TableManager.Instance;
                    pPVar9 = UserInfo.Instance;
                    var local_2f8 = pPVar9.mEventGoodsType;
                    pSVar11 = string.Format("event_item_description_{0:D2}", local_2f8);
                    pOVar5 = pTVar8.GetDescription(pSVar11);
                    goodsTable.mDescriptionStr = pOVar5;
                    goodsTable.mResourceID = iVar4;
                }
                pTVar8 = TableManager.Instance;
                var local_198_03 = pTVar8.GetCommonRscInfo(goodsTable.mResourceID);
                pUVar20 = this.KHPHNMJNDJK.mSpItem;
                pUVar12 = UIUtilityClass.LoadAtlas(local_198_03.mRsc1);
                pUVar20.atlas = pUVar12;
                pUVar20 = this.KHPHNMJNDJK.mSpItem;
                pUVar20.spriteName = local_198_03.mRsc1_Sprite;
                pUVar16 = this.KHPHNMJNDJK.mLbNum;
                pSVar11 = UtilityClass.StrFormat("x{0}", rewardItem.mItemObj.mCount);
                pUVar16.text = pSVar11;
                pUVar20 = this.KHPHNMJNDJK.mSpItem;
                pTVar7 = pUVar20.transform;
                pTVar7 = pTVar7.parent;
                pGVar6 = pTVar7.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, true);
                pUVar15 = this.KHPHNMJNDJK.mEtItem;
                GKMEFHBPPKM = pUVar15.onPress;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    UIManager this_00;
                    UI_Common_MaterialTooltip this_01;
                    GoodsStr GStack_b8;

                    if ((state) == UI_Popup_Result_Repeat.eSTATE.ALL)
                    {
                        this_00 = UIManager.Instance;
                        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
                        var auStack_70 = goodsTable;
                        GStack_b8 = auStack_70;
                        this_01.SetData_1(GStack_b8);
                    }
                    return;
                });
                break;
        }
        return;
    }
}