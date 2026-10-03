using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Popup_Event_Levelup : BaseSubUI
{
    private List<Slot> IGBLIAPOKPH;

    public class Slot : MonoBehaviour
    {
        public void Init(SpecialMissionStr LDMCABCFPEJ, SpecialMissionLogObj CLMIMLDKJJH)
        {
            int iVar1;
            Transform pTVar2;
            UILabel pUVar3;
            TableManager pTVar4;
            string pSVar5;
            UserInfo this_01;
            UISprite this_02;
            UIAtlas LNENGBAHBKI;
            GameObject pGVar6;
            string ppSVar8;
            bool value;
            List<EventDelegate> GKMEFHBPPKM;
            UserInfoObj GStack_1b8;
            SpecialMissionStr GStack_f0;

            var auStack_a8 = LDMCABCFPEJ;
            var specialMission = auStack_a8;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Lv/Label");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription(specialMission.mConditionDescId);
            pUVar3.text = pSVar5;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Label_Num");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            GStack_f0 = specialMission;
            pSVar5 = this.GetRewardWithCount(GStack_f0);
            pUVar3.text = pSVar5;
            this_01 = UserInfo.Instance;
            GStack_1b8 = this_01.UserInfoObj;
            iVar1 = specialMission.mClearValue;
            var missionGoalLevel = iVar1;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Lv/Label_Num");
            if ((pTVar2) != (null))
            {
                pUVar3 = pTVar2.GetComponent<UILabel>();
                var i1 = 0;
                var i2 = 0;
                if ((GStack_1b8.mLevel) < (iVar1))
                {
                    i1 = GStack_1b8.mLevel;
                    i2 = missionGoalLevel;
                    ppSVar8 = "({0}/{1})";
                }
                else
                {
                    i1 = missionGoalLevel;
                    i2 = missionGoalLevel;
                    ppSVar8 = "[A6A6A6FF]({0}/{1})[-]";
                }
                pSVar5 = UtilityClass.StrFormat_1(ppSVar8, i1, i2);
                pUVar3.text = pSVar5;
                pTVar4 = TableManager.Instance;
                var GStack_1b8_00 = pTVar4.GetCommonRscInfoByKey(specialMission.mIconRes);
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Img");
                this_02 = pTVar2.GetComponent<UISprite>();
                LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_1b8_00.mRsc1);
                this_02.atlas = LNENGBAHBKI;
                this_02.spriteName = GStack_1b8_00.mRsc1_Sprite;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Check");
                if ((pTVar2) != (null))
                {
                    pGVar6 = pTVar2.gameObject;
                    var goCheck = pGVar6;
                    pGVar6.SetActive((0) < (CLMIMLDKJJH.mId));
                    pTVar2 = this.transform;
                    pTVar2 = pTVar2.Find("Group_GetFx");
                    var pOVar7 = pTVar2.GetComponent<UIButton>();
                    var btGet = pOVar7;
                    if ((pOVar7) != (null))
                    {
                        GKMEFHBPPKM = pOVar7.onClick;
                        EventDelegate.Set(GKMEFHBPPKM, () =>
                        {
                            int GMNPHEEIOKJ;
                            int JLCOIJBJMIH;
                            NetworkManager this_00;
                            HttpData_GetSpecialMissionReward this_01;

                            this_00 = NetworkManager.Instance;
                            GMNPHEEIOKJ = specialMission.mId;
                            JLCOIJBJMIH = missionGoalLevel;
                            this_01 = new(GMNPHEEIOKJ, JLCOIJBJMIH);
                            this_00.SendPacket<HttpData_GetSpecialMissionReward>(this_01, (Dictionary<string, object> KPKFOPLHEJN) =>
                            {
                                bool bVar2;
                                int iVar3;
                                List<object> this_00;
                                List<RewardItemObj> this_01;
                                List<RewardItemObj> this_02;
                                UIManager this_03;
                                UI_Popup_Reward this_04;
                                TableManager pTVar4;
                                string pSVar5;
                                List<RewardTableStr> this_05;
                                string pSVar6;
                                Dictionary<string, object> pDVar7;
                                UserInfo pPVar8;
                                GameObject this_06;
                                int index;
                                RewardItemObj GVar11;
                                SpecialMissionLogObj item;

                                bVar2 = KPKFOPLHEJN.ContainsKey("reward_item_list");
                                if (bVar2)
                                {
                                    this_00 = KPKFOPLHEJN["reward_item_list"] as List<object>;
                                    this_01 = new();
                                    index = 0;
                                    while (true)
                                    {
                                        iVar3 = this_00.Count;
                                        if ((iVar3) <= (index))
                                        {
                                            break;
                                        }
                                        pDVar7 = this_00[index] as Dictionary<string, object>;
                                        GVar11 = ServerObjectParser.ParseRewardItemObj(pDVar7, false);
                                        this_02 = this_01;
                                        this_01.Add(GVar11);
                                        this.InsertToInven(GVar11);
                                        index = (index) + (1);
                                    }
                                    iVar3 = this_01.Count;
                                    if ((iVar3) == (1))
                                    {
                                        this_03 = UIManager.Instance;
                                        this_04 = this_03.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                                        pTVar4 = TableManager.Instance;
                                        pSVar5 = pTVar4.GetDescription("letter_present_accept_01");
                                        pTVar4 = TableManager.Instance;
                                        this_05 = pTVar4.GetRewardTable(specialMission.mRewardId);
                                        var auStack_88 = this_05[0];
                                        var auStack_b0 = auStack_88;
                                        pSVar6 = this.GetRewardName(auStack_b0);
                                        pSVar5 = UtilityClass.StrFormat(pSVar5, pSVar6);
                                        pTVar4 = TableManager.Instance;
                                        pSVar6 = pTVar4.GetDescription("letter_sys_007");
                                        GVar11 = this_01[0];
                                        this_04.Init(pSVar6, pSVar5, GVar11, null, 0, string.Empty);
                                    }
                                }
                                bVar2 = KPKFOPLHEJN.ContainsKey("special_mission_log_obj");
                                if (bVar2)
                                {
                                    pDVar7 = KPKFOPLHEJN["special_mission_log_obj"] as Dictionary<string, object>;
                                    item = ServerObjectParser.ParseSpecialMissionLogObj(pDVar7);
                                    pPVar8 = UserInfo.Instance;
                                    pPVar8.mSpecialMissionObjList.Add(item);
                                }
                                goCheck.SetActive(true);
                                if ((btGet) != (null))
                                {
                                    this_06 = btGet.gameObject;
                                    if ((this_06) != (null))
                                    {
                                        this_06.SetActive(false);
                                        return;
                                    }
                                }
                            }, true);
                            return;
                        });
                        if (btGet != (null))
                        {
                            pGVar6 = btGet.gameObject;
                            if ((CLMIMLDKJJH.mId) == (0))
                            {
                                value = (missionGoalLevel) <= (GStack_1b8.mLevel);
                            }
                            else
                            {
                                value = false;
                            }
                            pGVar6.SetActive(value);
                            return;
                        }
                    }
                }
            }
        }

        public string GetRewardWithCount(SpecialMissionStr LDMCABCFPEJ)
        {
            TableManager this_00;
            List<RewardTableStr> this_01;
            string pSVar1;

            this_00 = TableManager.Instance;
            this_01 = this_00.GetRewardTable(LDMCABCFPEJ.mRewardId);
            var auStack_48 = this_01[0];
            var auStack_70 = auStack_48;
            pSVar1 = this.GetRewardName(auStack_70);
            pSVar1 = UtilityClass.StrFormat_1("{0}\nx {1}", pSVar1, auStack_48.mReward_value);
            return pSVar1;
        }

        public string GetRewardName(RewardTableStr FHPCICGCMNM)
        {
            TableManager pTVar2;
            string pSStack_98;

            var uVar1 = FHPCICGCMNM.mType;
            if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
            {
                pTVar2 = TableManager.Instance;
                var auStack_d8 = pTVar2.GetEquipmentMainTable(FHPCICGCMNM.mRewardID);
                pSStack_98 = auStack_d8.mNameDesStr;
            }
            else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
            {
                pTVar2 = TableManager.Instance;
                var auStack_d8 = pTVar2.GetItemInfo(FHPCICGCMNM.mRewardID);
                pSStack_98 = auStack_d8.mNameStr;
            }
            else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
            {
                pTVar2 = TableManager.Instance;
                var auStack_d8 = pTVar2.GetCharacterTable(FHPCICGCMNM.mRewardID);
                pSStack_98 = auStack_d8.mCharNameStr;
            }
            else
            {
                pTVar2 = TableManager.Instance;
                var auStack_d8 = pTVar2.GetGoodsTable(FHPCICGCMNM.mType);
                pSStack_98 = auStack_d8.mNameDesStr;
            }
            return pSStack_98;
        }

        public void InsertToInven(RewardItemObj EOLKNNEFNDK)
        {
            EGAME_GOODS_TYPE uVar1;
            int iVar2;
            UserInfo pUVar3;
            List<RewardItemObj.Item> this_00;
            int index;
            EquipmentObj GStack_360;
            CharacterObj GStack_318;
            ItemObj GStack_90;

            this_00 = EOLKNNEFNDK.mReward_item_obj_list;
            index = 0;
            uVar1 = EOLKNNEFNDK.mItemType;
            while (true)
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
                {
                    pUVar3 = UserInfo.Instance;
                    var auStack_198 = this_00[index];
                    GStack_360 = auStack_198.mEquipObj;
                    pUVar3.AddNewEquip(GStack_360);
                }
                else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
                {
                    pUVar3 = UserInfo.Instance;
                    var auStack_198 = this_00[index];
                    pUVar3.AddItemObj(auStack_198.mItemObj);
                }
                else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
                {
                    pUVar3 = UserInfo.Instance;
                    var auStack_198 = this_00[index];
                    var auStack_258 = auStack_198;
                    GStack_318 = auStack_258.mCharObj;
                    pUVar3.AddNewChar(GStack_318);
                }
                index = (index) + (1);
            }
            return;
        }
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        UISprite AFGHGGHIJIN;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Group_Top/Label_Title_Info");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("event_level_02");
        this_00.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Group_Top/Bg/Img_Tit_Eng");
        AFGHGGHIJIN = pTVar1.GetComponent<UISprite>();
        UIUtilityClass.SetTextImageSprite(AFGHGGHIJIN);
        AFGHGGHIJIN.MakePixelPerfect();
        this.InitSlots();
        return;
    }

    public UI_Popup_Event_Levelup()
    {
        List<Slot> this_00;

        this_00 = new();
        this.IGBLIAPOKPH = this_00;
        return;
    }

    public int GetClearCount()
    {
        int iVar1;
        TableManager this_01;
        UserInfo pPVar3;
        UserInfo this_04;
        int iVar4;
        SpecialMissionLogObj GVar6;
        UserInfoObj GStack_170;
        SpecialMissionStr GStack_a8;

        this_01 = TableManager.Instance;
        var pOVar2 = this_01.GetSpecialMissionTable(0x3ea);
        var specialMissions = pOVar2;
        var i = 0;
        iVar4 = 0;
        do
        {
            pPVar3 = UserInfo.Instance;
            var this_05 = pPVar3.mSpecialMissionObjList;
            GVar6 = this_05.Find((SpecialMissionLogObj LGMPNDOONNL) =>
            {
                bool bVar1;
                List<SpecialMissionStr> this_00;
                SpecialMissionStr GStack_78;

                if ((LGMPNDOONNL.mId) == (0x3ea))
                {
                    this_00 = specialMissions;
                    GStack_78 = this_00[i];
                    bVar1 = (GStack_78.mClearValue) == (LGMPNDOONNL.mClearValue);
                }
                else
                {
                    bVar1 = false;
                }
                return bVar1;
            });
            if ((GVar6.mId) == (0))
            {
                GStack_a8 = specialMissions[i];
                iVar1 = GStack_a8.mClearValue;
                this_04 = UserInfo.Instance;
                GStack_170 = this_04.UserInfoObj;
                if ((iVar1) <= (GStack_170.mLevel))
                {
                    iVar4 = (iVar4) + (1);
                }
            }
            iVar1 = i + (1);
            i = iVar1;
            if ((3) < (iVar1))
            {
                return iVar4;
            }
        } while (true);
    }

    public void InitSlots()
    {
        int iVar1;
        TableManager this_01;
        Transform pTVar3;
        string n;
        GameObject this_03;
        Slot item;
        UserInfo pPVar4;
        SpecialMissionLogObj CLMIMLDKJJH;
        SpecialMissionStr GStack_f8;
        SpecialMissionStr GStack_b0;

        this_01 = TableManager.Instance;
        var pOVar2 = this_01.GetSpecialMissionTable(0x3ea);
        var specialMissions = pOVar2;
        var i = 0;
        while (true)
        {
            pTVar3 = this.transform;
            n = UtilityClass.StrFormat("Background/Group_Contents/Slot{0}", i);
            pTVar3 = pTVar3.Find(n);
            this_03 = pTVar3.gameObject;
            item = this_03.AddComponent<Slot>();
            pPVar4 = UserInfo.Instance;
            var this_05 = pPVar4.mSpecialMissionObjList;
            CLMIMLDKJJH = this_05.Find((SpecialMissionLogObj LGMPNDOONNL) =>
            {
                bool bVar1;
                List<SpecialMissionStr> this_00;
                SpecialMissionStr GStack_78;

                if ((LGMPNDOONNL.mId) == (0x3ea))
                {
                    this_00 = specialMissions;
                    GStack_78 = this_00[i];
                    bVar1 = (GStack_78.mClearValue) == (LGMPNDOONNL.mClearValue);
                }
                else
                {
                    bVar1 = false;
                }
                return bVar1;
            });
            GStack_b0 = specialMissions[i];
            GStack_f8 = GStack_b0;
            item.Init(GStack_f8, CLMIMLDKJJH);
            this.IGBLIAPOKPH.Add(item);
            iVar1 = i + (1);
            i = iVar1;
            if ((3) < (iVar1))
            {
                return;
            }
        }
    }
}