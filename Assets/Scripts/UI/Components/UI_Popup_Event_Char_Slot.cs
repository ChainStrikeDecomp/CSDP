using Goto;
using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Popup_Event_Char_Slot : MonoBehaviour
{
    private const float BKBDGGCIMMH = 0.86f;
    private UI_PortraitInfo KJIOBLPPHHB;
    private UI_PortraitInfo GCLKEFFDPBJ;
    private GameDefine.GuardianMissionStr FNEDCPPCJAL;

    public void SetData(GuardianMissionStr HHHAAPFAKPI)
    {
        int iVar1;
        int iVar2;
        string LNENGBAHBKI;
        bool bVar4;
        Transform pTVar6;
        GameObject pGVar7;
        UILabel pUVar8;
        TableManager pTVar9;
        string pSVar10;
        UIBasicSprite this_00;
        GameObject pGVar12;
        UISprite pUVar13;
        UIButton this_01;
        UI_PortraitInfo pUVar14;
        List<RewardTableStr> pLVar15;
        UIAtlas pUVar17;
        List<EventDelegate> GKMEFHBPPKM;
        float fVar18;
        
        this.FNEDCPPCJAL = HHHAAPFAKPI;
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Group_Enable");
        pGVar7 = pTVar6.gameObject;
        pGVar7.SetActive((this.FNEDCPPCJAL.mRewardIdToServer) == (0));
        bVar4 = pGVar7.activeSelf;
        if (bVar4)
        {
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Enable/NormalText/Label_Tit");
            pUVar8 = pTVar6.GetComponent<UILabel>();
            pTVar9 = TableManager.Instance;
            pSVar10 = pTVar9.GetDescription(this.FNEDCPPCJAL.mTitle);
            pSVar10 = UtilityClass.StrFormat(pSVar10, this.FNEDCPPCJAL.mConditionValue);
            pUVar8.text = pSVar10;
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Enable/NormalText/Slot_Label_Sub");
            pUVar8 = pTVar6.GetComponent<UILabel>();
            pTVar9 = TableManager.Instance;
            pSVar10 = pTVar9.GetDescription("guardian_mission_009");
            pUVar8.text = pSVar10;
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Enable/NormalText/Slot_Label_Sub/Slot_Label_Sub_Point");
            pUVar8 = pTVar6.GetComponent<UILabel>();
            pSVar10 = UtilityClass.StrFormat("+{0}", this.FNEDCPPCJAL.mPoint);
            pUVar8.text = pSVar10;
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Enable/Group_Gauge/Gauge");
            this_00 = pTVar6.GetComponent<UISprite>();
            iVar1 = this.FNEDCPPCJAL.mProgressValueToServer;
            this_00.fillAmount = ((iVar1) / ((float)this.FNEDCPPCJAL.mConditionValue)) * (0.86f);
            fVar18 = this_00.fillAmount;
            if ((0.86f) < (fVar18))
            {
                this_00.fillAmount = 0.86f;
            }
            iVar2 = this.FNEDCPPCJAL.mConditionValue;
            if ((iVar1) <= (iVar2))
            {
                iVar2 = iVar1;
            }
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Enable/Group_Gauge/Gauge_Full");
            pGVar12 = pTVar6.gameObject;
            fVar18 = this_00.fillAmount;
            pGVar12.SetActive((0.86) <= (fVar18));
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Enable/Group_Gauge/Icon");
            pUVar13 = pTVar6.GetComponent<UISprite>();
            pUVar13.spriteName = this.FNEDCPPCJAL.mIconRes;
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Enable/Group_Gauge/Count/Label");
            pUVar8 = pTVar6.GetComponent<UILabel>();
            pSVar10 = UtilityClass.StrFormat_1("{0}/{1}", iVar2, this.FNEDCPPCJAL.mConditionValue);
            pUVar8.text = pSVar10;
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Enable/Group_Reward/Btn");
            this_01 = pTVar6.GetComponent<UIButton>();
            pGVar12 = this_01.gameObject;
            pGVar12.SetActive((this.FNEDCPPCJAL.mConditionValue) <= (iVar2));
            GKMEFHBPPKM = this_01.onClick;
            EventDelegate.Set(GKMEFHBPPKM, this.OnClickEvent_Help);
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Enable/Group_Reward/Reward/Char");
            pGVar12 = pTVar6.gameObject;
            pUVar14 = pGVar12.AddComponent<UI_PortraitInfo>();
            this.KJIOBLPPHHB = pUVar14;
            pUVar14.Init();
            pGVar12 = this.KJIOBLPPHHB.gameObject;
            UtilityClass.SetActiveSafe(pGVar12, false);
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Enable/Group_Reward/Reward/Item");
            pGVar12 = pTVar6.gameObject;
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Enable/Group_Reward/Reward/Item/Item");
            pUVar13 = pTVar6.GetComponent<UISprite>();
            pGVar12.SetActive(false);
            pTVar9 = TableManager.Instance;
            pLVar15 = pTVar9.GetRewardTable(this.FNEDCPPCJAL.mRewardID);
            if (((pLVar15) != (null)) && 0 < pLVar15.Count)
            {
                var auStack_180 = pLVar15[0];
                if (auStack_180.mType == EGAME_GOODS_TYPE.CHAR)
                {
                    pTVar9 = TableManager.Instance;
                    var auStack_c8 = pLVar15[0];
                    var auStack_180_00 = pTVar9.GetCharacterTable(auStack_c8.mRewardID);
                    pUVar14 = this.KJIOBLPPHHB;
                    var aGStack_238 = auStack_180_00;
                    var GStack_318 = aGStack_238;
                    pUVar14.SetData_1(GStack_318, EPARTY_TYPE.USER, 1, new());
                    pGVar12 = this.KJIOBLPPHHB.gameObject;
                    UtilityClass.SetActiveSafe(pGVar12, true);
                }
                else
                {
                    auStack_180 = pLVar15[0];
                    int fVar18_00 = 0;
                    if (auStack_180.mType == EGAME_GOODS_TYPE.ITEM)
                    {
                        pTVar9 = TableManager.Instance;
                        var aGStack_238 = pLVar15[0];
                        var auStack_180_01 = pTVar9.GetItemInfo(aGStack_238.mRewardID);
                        fVar18_00 = auStack_180_01.mCommonRscTableId;
                    }
                    else
                    {
                        pTVar9 = TableManager.Instance;
                        var aGStack_238 = pLVar15[0];
                        var auStack_180_01 = pTVar9.GetGoodsTable(aGStack_238.mType);
                        fVar18_00 = auStack_180_01.mResourceID;
                    }
                    pTVar9 = TableManager.Instance;
                    var auStack_c8 = pTVar9.GetCommonRscInfo(fVar18_00);
                    LNENGBAHBKI = auStack_c8.mRsc1_Sprite;
                    pUVar17 = UIUtilityClass.LoadAtlas(auStack_c8.mRsc1);
                    pUVar13.atlas = pUVar17;
                    pUVar13.spriteName = LNENGBAHBKI;
                    pGVar12.SetActive(true);
                }
                pTVar6 = this.transform;
                pTVar6 = pTVar6.Find("Group_Enable/Group_Reward/Label_Item");
                pUVar8 = pTVar6.GetComponent<UILabel>();
                auStack_180 = pLVar15[0];
                var uStack_a0 = auStack_180;
                var pOVar16 = Inlined.FUN_024e61d4(uStack_a0.mReward_value);
                pSVar10 = UtilityClass.StrFormat("x{0}", pOVar16);
                pUVar8.text = pSVar10;
            }
        }
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Group_Complete");
        pGVar12 = pTVar6.gameObject;
        bVar4 = pGVar7.activeSelf;
        pGVar12.SetActive(!bVar4);
        bVar4 = pGVar12.activeSelf;
        if (bVar4)
        {
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Complete/NormalText/Label_Tit");
            pUVar8 = pTVar6.GetComponent<UILabel>();
            pTVar9 = TableManager.Instance;
            pSVar10 = pTVar9.GetDescription(this.FNEDCPPCJAL.mTitle);
            pSVar10 = UtilityClass.StrFormat(pSVar10, this.FNEDCPPCJAL.mConditionValue);
            pUVar8.text = pSVar10;
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Complete/NormalText/Slot_Label_Sub");
            pUVar8 = pTVar6.GetComponent<UILabel>();
            pTVar9 = TableManager.Instance;
            pSVar10 = pTVar9.GetDescription("guardian_mission_009");
            pUVar8.text = pSVar10;
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Complete/NormalText/Slot_Label_Sub/Slot_Label_Sub_Point");
            pUVar8 = pTVar6.GetComponent<UILabel>();
            pSVar10 = UtilityClass.StrFormat("+{0}", this.FNEDCPPCJAL.mPoint);
            pUVar8.text = pSVar10;
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Complete/Group_Gauge/Gauge_Full");
            pGVar7 = pTVar6.gameObject;
            pGVar7.SetActive(true);
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Complete/Group_Gauge/Icon");
            pUVar13 = pTVar6.GetComponent<UISprite>();
            pUVar13.spriteName = this.FNEDCPPCJAL.mIconRes;
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Complete/Group_Gauge/Count/Label");
            pUVar8 = pTVar6.GetComponent<UILabel>();
            pTVar9 = TableManager.Instance;
            pSVar10 = pTVar9.GetDescription("common2015");
            pUVar8.text = pSVar10;
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Complete/Group_Reward/Clear/Label_Clear");
            pUVar8 = pTVar6.GetComponent<UILabel>();
            pTVar9 = TableManager.Instance;
            pSVar10 = pTVar9.GetDescription("selectstage_0017");
            pUVar8.text = pSVar10;
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Complete/Group_Reward/Reward/Char");
            pGVar7 = pTVar6.gameObject;
            pUVar14 = pGVar7.AddComponent<UI_PortraitInfo>();
            this.GCLKEFFDPBJ = pUVar14;
            pUVar14.Init();
            pGVar7 = this.GCLKEFFDPBJ.gameObject;
            UtilityClass.SetActiveSafe(pGVar7, false);
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Complete/Group_Reward/Reward/Item");
            pGVar7 = pTVar6.gameObject;
            pGVar7.SetActive(false);
            pTVar6 = this.transform;
            pTVar6 = pTVar6.Find("Group_Complete/Group_Reward/Reward/Item/Item");
            pUVar13 = pTVar6.GetComponent<UISprite>();
            pTVar9 = TableManager.Instance;
            pLVar15 = pTVar9.GetRewardTable(this.FNEDCPPCJAL.mRewardID);
            if (((pLVar15) != (null)) && 0 < pLVar15.Count)
            {
                var auStack_180 = pLVar15[0];
                if (auStack_180.mType == EGAME_GOODS_TYPE.CHAR)
                {
                    pTVar9 = TableManager.Instance;
                    var auStack_c8 = pLVar15[0];
                    var auStack_180_00 = pTVar9.GetCharacterTable(auStack_c8.mRewardID);
                    pUVar14 = this.GCLKEFFDPBJ;
                    var aGStack_238 = auStack_180_00;
                    var GStack_3f8 = aGStack_238;
                    pUVar14.SetData_1(GStack_3f8, EPARTY_TYPE.USER, 1, new());
                    pGVar7 = this.GCLKEFFDPBJ.gameObject;
                    UtilityClass.SetActiveSafe(pGVar7, true);
                }
                else
                {
                    auStack_180 = pLVar15[0];
                    var fStack_170 = 0;
                    if (auStack_180.mType == EGAME_GOODS_TYPE.ITEM)
                    {
                        pTVar9 = TableManager.Instance;
                        var aGStack_238 = pLVar15[0];
                        var auStack_180_00 = pTVar9.GetItemInfo(aGStack_238.mRewardID);
                        fStack_170 = auStack_180_00.mCommonRscTableId;
                    }
                    else
                    {
                        pTVar9 = TableManager.Instance;
                        var aGStack_238 = pLVar15[0];
                        var auStack_180_00 = pTVar9.GetGoodsTable(aGStack_238.mType);
                        fStack_170 = auStack_180_00.mResourceID;
                    }
                    pTVar9 = TableManager.Instance;
                    var auStack_c8 = pTVar9.GetCommonRscInfo(fStack_170);
                    pUVar17 = UIUtilityClass.LoadAtlas(auStack_c8.mRsc1);
                    pUVar13.atlas = pUVar17;
                    pUVar13.spriteName = auStack_c8.mRsc1_Sprite;
                    pGVar7.SetActive(true);
                }
                pTVar6 = this.transform;
                pTVar6 = pTVar6.Find("Group_Complete/Group_Reward/Label_Item");
                pUVar8 = pTVar6.GetComponent<UILabel>();
                auStack_180 = pLVar15[0];
                var uStack_a0 = auStack_180;
                var pOVar16 = Inlined.FUN_024e61d4(uStack_a0.mReward_value);
                pSVar10 = UtilityClass.StrFormat("x{0}", pOVar16);
                pUVar8.text = pSVar10;
            }
        }
        return;
    }

    public void OnClickEvent_Help()
    {
        bool bVar1;
        int iVar2;
        TableManager pTVar3;
        List<RewardTableStr> this_00;
        NetworkManager this_01;
        HttpData_GetGuardianMissionReward this_02;
        CommonMessageBox this_03;
        string NIALLLEJJJA;
        string AACDGMKJPIM;

        pTVar3 = TableManager.Instance;
        this_00 = pTVar3.GetRewardTable(this.FNEDCPPCJAL.mRewardID);
        if ((((this_00) != (null)) && 0 < this_00.Count && this_00[0].mType == EGAME_GOODS_TYPE.CHAR))
        {
            bVar1 = UIUtilityClass.IsEnoughSlot(1);
            if (!(bVar1))
            {
                this_03 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                NIALLLEJJJA = pTVar3.GetDescription("common_msg0013");
                AACDGMKJPIM = string.Empty;
                if ((this_03) != (null))
                {
                    this_03.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (UI_MessageBox.Action IHDIMAPMCNH) =>
                    {
                        UPSceneManager this_00;

                        if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                        {
                            return;
                        }
                        this_00 = UPSceneManager.Instance;
                        this_00.BeginFade(() =>
                        {
                            ToMove.Excute(Goto.Type.Char, false, 0, 0);
                            return;
                        }, 0.1f, false, ELOADING_DESCRIPTION_TYPE.NONE);
                        return;
                    });
                    return;
                }
            }
        }
        this_01 = NetworkManager.Instance;
        iVar2 = this.FNEDCPPCJAL.mID;
        this_02 = new(iVar2);
        if ((this_01) != (null))
        {
            this_01.SendPacket<HttpData_GetGuardianMissionReward>(this_02, (Dictionary<string, object> GDCDAPAAKAG) =>
            {
                bool bVar4;
                int iVar5;
                Dictionary<string, object> pDVar6;
                UIManager pUVar7;
                UI_Popup_Reward pUVar8;
                UI_Popup_Reward_Simple pUVar9;
                TableManager pTVar10;
                string pSVar11;
                string pSVar12;
                UserInfo pUVar13;
                List<RewardItemObj.Item> this_00;
                RewardItemObj LDINNJBBFJJ;
                CharacterObj GStack_318;
                CharacterTableStr GStack_258;
                RewardItemObj.Item GStack_198;

                if ((GDCDAPAAKAG) == (null))
                {
                    return;
                }
                bVar4 = GDCDAPAAKAG.ContainsKey("reward_obj");
                if (!(bVar4))
                {
                    return;
                }
                pDVar6 = GDCDAPAAKAG["reward_obj"] as Dictionary<string, object>;
                LDINNJBBFJJ = ServerObjectParser.ParseRewardItemObj(pDVar6, false);
                this_00 = LDINNJBBFJJ.mReward_item_obj_list;
                if ((this_00) == (null))
                {
                    return;
                }
                iVar5 = this_00.Count;
                if ((iVar5) == (0))
                {
                    return;
                }
                var uVar1 = LDINNJBBFJJ.mItemType;
                if ((uVar1) == EGAME_GOODS_TYPE.CHAR)
                {
                    pTVar10 = TableManager.Instance;
                    GStack_198 = this_00[0];
                    GStack_258 = pTVar10.GetCharacterTable(GStack_198.mCharObj.mID);
                    if ((GStack_258.mMaterial_type) == (0))
                    {
                        pUVar7 = UIManager.Instance;
                        pUVar8 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                        bVar4 = pUVar8 != null;
                        if (bVar4)
                        {
                            pTVar10 = TableManager.Instance;
                            pSVar11 = pTVar10.GetDescription("quest_btn_0003");
                            pTVar10 = TableManager.Instance;
                            pSVar12 = pTVar10.GetDescription("quest_txt_0007");
                            pUVar8.Init(pSVar11, pSVar12, LDINNJBBFJJ, null, 0, string.Empty);
                        }
                    }
                    else
                    {
                        pUVar7 = UIManager.Instance;
                        pUVar9 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Simple) as UI_Popup_Reward_Simple;
                        pUVar9.Init(LDINNJBBFJJ, false, 0, null);
                    }
                    pUVar13 = UserInfo.Instance;
                    GStack_198 = this_00[0];
                    GStack_318 = GStack_198.mCharObj;
                    pUVar13.AddNewChar(GStack_318);
                }
                else if (uVar1 == EGAME_GOODS_TYPE.EQUIPMENT)
                {
                    pUVar7 = UIManager.Instance;
                    pUVar8 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                    bVar4 = pUVar8 != null;
                    if (bVar4)
                    {
                        pTVar10 = TableManager.Instance;
                        pSVar11 = pTVar10.GetDescription("quest_btn_0003");
                        pTVar10 = TableManager.Instance;
                        pSVar12 = pTVar10.GetDescription("quest_txt_0007");
                        pUVar8.Init(pSVar11, pSVar12, LDINNJBBFJJ, null, 0, string.Empty);
                    }
                }
                else
                {
                    pUVar7 = UIManager.Instance;
                    pUVar9 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Simple) as UI_Popup_Reward_Simple;
                    pUVar9.Init(LDINNJBBFJJ, false, 0, null);
                    uVar1 = LDINNJBBFJJ.mItemType;
                    if ((uVar1) == EGAME_GOODS_TYPE.ITEM)
                    {
                        pUVar13 = UserInfo.Instance;
                        GStack_198 = this_00[0];
                        pUVar13.AddItemObj(GStack_198.mItemObj);
                    }
                    else if ((uVar1) == EGAME_GOODS_TYPE.CHAR)
                    {
                        pUVar13 = UserInfo.Instance;
                        GStack_198 = this_00[0];
                        GStack_318 = GStack_198.mCharObj;
                        pUVar13.AddNewChar(GStack_318);
                    }
                }
                bVar4 = GDCDAPAAKAG.ContainsKey("guardian_mission_info");
                if (!(bVar4))
                {
                    return;
                }
                pUVar13 = UserInfo.Instance;
                pDVar6 = GDCDAPAAKAG["guardian_mission_info"] as Dictionary<string, object>;
                pUVar13.ParseGuardianMissionInfo(pDVar6);
                return;
            }, true);
            return;
        }
    }
}