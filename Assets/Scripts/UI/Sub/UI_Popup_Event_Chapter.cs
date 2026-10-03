using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;

public class UI_Popup_Event_Chapter : BaseSubUI
{
    private readonly int KINJMJAOIOH;
    private Transform JJMOAMBLDHO;
    private List<Chapter> ACJNPBDAKLH;

    private class Chapter : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private UILabel JEPCPIGHKLI;
        private RewardGroup DLLJGFHIDJB;
        private RewardGroup ALNNDLPKIEM;

        public void Awake()
        {
            Transform pTVar1;
            UILabel pUVar2;
            GameObject pGVar3;
            RewardGroup pUVar4;

            pTVar1 = this.transform;
            this.JJMOAMBLDHO = pTVar1;
            pTVar1 = pTVar1.Find("Label_Chapter");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.JEPCPIGHKLI = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Reward_Left");
            pGVar3 = pTVar1.gameObject;
            pUVar4 = pGVar3.AddComponent<RewardGroup>();
            this.DLLJGFHIDJB = pUVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Reward_Right");
            pGVar3 = pTVar1.gameObject;
            pUVar4 = pGVar3.AddComponent<RewardGroup>();
            this.ALNNDLPKIEM = pUVar4;
            return;
        }

        public void Set(int IDMNGAEOCBB, SpecialMissionStr HLNPOOBBBCO, SpecialMissionLogObj ACECAKNAMNO, SpecialMissionStr ANAFPLCMJIB, SpecialMissionLogObj PGIAIIAJAPD)
        {
            bool bVar1;
            int iVar2;
            Transform x;
            RewardGroup pUVar3;
            SpecialMissionStr GStack_180;
            SpecialMissionStr GStack_f0;

            iVar2 = ACECAKNAMNO.mRewardId;
            x = this.JJMOAMBLDHO;
            bVar1 = x == null;
            if (bVar1)
            {
                this.Awake();
            }
            this.JEPCPIGHKLI.text = HLNPOOBBBCO.mCondition;
            pUVar3 = this.DLLJGFHIDJB;
            var auStack_a8 = HLNPOOBBBCO;
            GStack_f0 = auStack_a8;
            pUVar3.Set(GStack_f0, ACECAKNAMNO);
            pUVar3 = this.ALNNDLPKIEM;
            var auStack_138 = ANAFPLCMJIB;
            GStack_180 = auStack_138;
            pUVar3.Set(GStack_180, PGIAIIAJAPD);
            return;
        }
    }

    private class RewardGroup : MonoBehaviour
    {
        private GameDefine.SpecialMissionStr ODAMIKCNFEE;
        private GameDefine.SpecialMissionLogObj CGGGCFPHIPA;
        private Transform JJMOAMBLDHO;
        private UILabel PFFGLABNHGO;
        private UILabel IHEBNLFCBGK;
        private UISprite GLHMIFJLEDJ;
        private GameObject LLAKNFLMDGF;
        private UIButton PLMGLMGOCNB;
        private GameObject BKIMOJFMIOM;

        public void Awake()
        {
            Transform pTVar1;
            UILabel pUVar2;
            UISprite pUVar3;
            GameObject pGVar4;
            UIButton pUVar5;

            pTVar1 = this.transform;
            this.JJMOAMBLDHO = pTVar1;
            pTVar1 = pTVar1.Find("Label_Stage");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.PFFGLABNHGO = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Label_Item");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.IHEBNLFCBGK = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Item_Slot/Item");
            pUVar3 = pTVar1.GetComponent<UISprite>();
            this.GLHMIFJLEDJ = pUVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("Item_Slot/Group_GetFx");
            pGVar4 = pTVar1.gameObject;
            this.LLAKNFLMDGF = pGVar4;
            pUVar5 = pGVar4.GetComponent<UIButton>();
            this.PLMGLMGOCNB = pUVar5;
            pTVar1 = this.JJMOAMBLDHO.Find("Item_Slot/Img_Check_Get");
            pGVar4 = pTVar1.gameObject;
            this.BKIMOJFMIOM = pGVar4;
            return;
        }

        public void Set(SpecialMissionStr PGOLDJJCLBL, SpecialMissionLogObj BGPFPBHEKJL)
        {
            bool bVar1;
            TableManager this_00;
            List<RewardTableStr> this_01;
            string pSVar2;
            GameInfo pGVar3;
            int iVar5;
            List<EventDelegate> GKMEFHBPPKM;
            Transform x;
            UILabel this_03;
            UILabel this_04;
            GameObject pGVar6;

            iVar5 = BGPFPBHEKJL.mRewardId;
            x = this.JJMOAMBLDHO;
            bVar1 = x == null;
            if (bVar1)
            {
                this.Awake();
            }
            this.ODAMIKCNFEE = PGOLDJJCLBL;
            this.CGGGCFPHIPA = BGPFPBHEKJL;
            this_00 = TableManager.Instance;
            this_01 = this_00.GetRewardTable(this.ODAMIKCNFEE.mRewardId);
            var auStack_d8 = this_01[0];
            this_03 = this.PFFGLABNHGO;
            this_03.text = this.ODAMIKCNFEE.mCondition_1;
            this_04 = this.IHEBNLFCBGK;
            var auStack_98 = auStack_d8;
            pSVar2 = this.GetRewardName(auStack_98);
            var iStack_9c = auStack_d8.mReward_value;
            pSVar2 = UtilityClass.StrFormat_1("{0}X{1}", pSVar2, iStack_9c);
            this_04.text = pSVar2;
            pGVar6 = this.LLAKNFLMDGF;
            if ((iVar5) == (0))
            {
                pGVar3 = GameInfo.Instance;
                var auStack_d8_00 = pGVar3.GetStageInProgress(this.ODAMIKCNFEE.mClearValue);
                bVar1 = (auStack_d8_00.mRank) != (0);
            }
            else
            {
                bVar1 = false;
            }
            UtilityClass.SetActiveSafe(pGVar6, bVar1);
            pGVar6 = this.BKIMOJFMIOM;
            if ((iVar5) < (1))
            {
                bVar1 = false;
            }
            else
            {
                pGVar3 = GameInfo.Instance;
                var auStack_d8_00 = pGVar3.GetStageInProgress(this.ODAMIKCNFEE.mClearValue);
                bVar1 = (auStack_d8_00.mRank) != (0);
            }
            UtilityClass.SetActiveSafe(pGVar6, bVar1);
            bVar1 = this.LLAKNFLMDGF.activeSelf;
            if (bVar1)
            {
                GKMEFHBPPKM = this.PLMGLMGOCNB.onClick;
                EventDelegate.Set(GKMEFHBPPKM, this.ClickGet);
            }
            UIUtilityClass.LoadUISpriteInfomationToReward(auStack_d8.mType, auStack_d8.mRewardID, this.GLHMIFJLEDJ);
            return;
        }

        public void ClickGet()
        {
            int GMNPHEEIOKJ;
            int JLCOIJBJMIH;
            string AACDGMKJPIM;
            bool bVar1;
            GameInfo this_00;
            NetworkManager this_01;
            HttpData_GetSpecialMissionReward this_02;
            CommonMessageBox this_04;
            TableManager this_05;
            string NIALLLEJJJA;
            DungeonStageObj GStack_78;

            if ((this.CGGGCFPHIPA.mRewardId) < (1))
            {
                this_00 = GameInfo.Instance;
                GStack_78 = this_00.GetStageInProgress(this.ODAMIKCNFEE.mClearValue);
                if ((GStack_78.mRank) != (0))
                {
                    if ((0) < (this.ODAMIKCNFEE.mPackageId))
                    {
                        bVar1 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.EQUIP, 2);
                        if (!(bVar1))
                        {
                            this_04 = CommonMessageBox.Instance;
                            this_05 = TableManager.Instance;
                            if ((this_05) != (null))
                            {
                                NIALLLEJJJA = this_05.GetDescription("letter_sys_008");
                                AACDGMKJPIM = string.Empty;
                                if ((this_04) != (null))
                                {
                                    this_04.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (UI_MessageBox.Action JPJMAICOPIE) =>
                                    {
                                        ActionPack HOEKIKJFBFP;
                                        bool bVar1;
                                        TableManager this_00;
                                        UIManager this_01;
                                        ActionPack TStack_30;

                                        if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                                        {
                                            this_00 = TableManager.Instance;
                                            bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                                            if (bVar1)
                                            {
                                                this_01 = UIManager.Instance;
                                                this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                                                return;
                                            }
                                            TStack_30 = new();
                                            Inlined.FUN_01c238e4(ref TStack_30, Goto.Type.Char, 2, 0);
                                            HOEKIKJFBFP = TStack_30;
                                            UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, ELOADING_DESCRIPTION_TYPE.NONE);
                                        }
                                        return;
                                    });
                                    return;
                                }
                            }
                        }
                    }
                    this_01 = NetworkManager.Instance;
                    GMNPHEEIOKJ = this.ODAMIKCNFEE.mId;
                    JLCOIJBJMIH = this.ODAMIKCNFEE.mClearValue;
                    this_02 = new(GMNPHEEIOKJ, JLCOIJBJMIH);
                    this_01.SendPacket<HttpData_GetSpecialMissionReward>(this_02, (Dictionary<string, object> KPKFOPLHEJN) =>
                    {
                        bool bVar2;
                        int iVar3;
                        List<object> this_00;
                        List<RewardItemObj> this_01;
                        UIManager pUVar4;
                        UI_Popup_Reward this_02;
                        TableManager pTVar5;
                        string pSVar6;
                        string pSVar8;
                        Dictionary<string, object> pDVar9;
                        UserInfo pPVar10;
                        UI_Popup_Event_Chapter this_03;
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
                                pDVar9 = this_00[index] as Dictionary<string, object>;
                                GVar11 = ServerObjectParser.ParseRewardItemObj(pDVar9, false);
                                this_01.Add(GVar11);
                                this.InsertToInven(GVar11);
                                index = (index) + (1);
                            }
                            iVar3 = this_01.Count;
                            if ((iVar3) == (1))
                            {
                                pUVar4 = UIManager.Instance;
                                this_02 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                                pTVar5 = TableManager.Instance;
                                pSVar6 = pTVar5.GetDescription("letter_present_accept_01");
                                pTVar5 = TableManager.Instance;
                                var pUVar7 = pTVar5.GetRewardTable(this.ODAMIKCNFEE.mRewardId);
                                var auStack_88 = pUVar7[0];
                                var auStack_b0 = auStack_88;
                                pSVar8 = this.GetRewardName(auStack_b0);
                                pSVar6 = UtilityClass.StrFormat(pSVar6, pSVar8);
                                pTVar5 = TableManager.Instance;
                                pSVar8 = pTVar5.GetDescription("letter_sys_007");
                                GVar11 = this_01[0];
                                this_02.Init(pSVar8, pSVar6, GVar11, null, 0, string.Empty);
                            }
                            else
                            {
                                this.ShowRandomBoxPopup(this_01, 0);
                            }
                        }
                        bVar2 = KPKFOPLHEJN.ContainsKey("special_mission_log_obj");
                        if (bVar2)
                        {
                            pDVar9 = KPKFOPLHEJN["special_mission_log_obj"] as Dictionary<string, object>;
                            item = ServerObjectParser.ParseSpecialMissionLogObj(pDVar9);
                            pPVar10 = UserInfo.Instance;
                            pPVar10.mSpecialMissionObjList.Add(item);
                        }
                        pUVar4 = UIManager.Instance;
                        this_03 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Popup_Event_Chapter) as UI_Popup_Event_Chapter;
                        this_03.InitChapters();
                        return;
                    }, true);
                }
            }
            return;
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

        public void ShowRandomBoxPopup(List<RewardItemObj> DOKENLMDLFF, int FGNBLEPEEJI)
        {
            int iVar2;
            UIManager this_01;
            UI_Popup_Reward_Equip this_02;
            List<RewardItemObj> this_04;
            RewardItemObj GVar3;
            EquipmentObj GStack_208;

            var nIndex = FGNBLEPEEJI;
            var rewardItemObjs = DOKENLMDLFF;
            iVar2 = DOKENLMDLFF.Count;
            if ((FGNBLEPEEJI) < (iVar2))
            {
                this_01 = UIManager.Instance;
                this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Equip) as UI_Popup_Reward_Equip;
                this_04 = rewardItemObjs;
                GVar3 = this_04[nIndex];
                var auStack_178 = GVar3.mReward_item_obj_list[0];
                var auStack_1c0 = auStack_178.mEquipObj;
                GStack_208 = auStack_1c0;
                this_02.Init(GStack_208, () =>
                {
                    this.ShowRandomBoxPopup(rewardItemObjs, (nIndex) + (1));
                    return;
                });
            }
            return;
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
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager this_01;
        string pSVar2;
        GameObject this_02;
        List<Chapter> this_03;
        int iVar3;
        int iStack_64;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background");
        this.JJMOAMBLDHO = pTVar1;
        pTVar1 = pTVar1.Find("Group_Top/Label_Title_Info");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        pSVar2 = this_01.GetDescription("event_chapterclear_02");
        this_00.text = pSVar2;
        this.ACJNPBDAKLH.Clear();
        if ((0) < (this.KINJMJAOIOH))
        {
            iVar3 = 0;
            do
            {
                pTVar1 = this.JJMOAMBLDHO;
                this_03 = this.ACJNPBDAKLH;
                iVar3 = (iVar3) + (1);
                iStack_64 = iVar3;
                pSVar2 = UtilityClass.StrFormat("Group_Chapter/Chapter{0:00}", iStack_64);
                pTVar1 = pTVar1.Find(pSVar2);
                this_02 = pTVar1.gameObject;
                var method_00 = this_02.AddComponent<Chapter>();
                this_03.Add(method_00);
            } while ((iVar3) < (this.KINJMJAOIOH));
        }
        this.InitChapters();
        return;
    }

    public UI_Popup_Event_Chapter()
    {
        List<Chapter> this_00;

        this.KINJMJAOIOH = 5;
        this_00 = new();
        this.ACJNPBDAKLH = this_00;
        return;
    }

    public int GetClearCount()
    {
        TableManager this_01;
        List<SpecialMissionStr> pLVar1;
        UserInfo pPVar2;
        GameInfo pGVar4;
        bool uVar5;
        int iVar7;
        bool uVar9;
        int iVar10;
        int iVar11;
        SpecialMissionLogObj GVar12;
        DungeonStageObj GStack_e0;
        SpecialMissionStr GStack_a8;

        this_01 = TableManager.Instance;
        pLVar1 = this_01.GetSpecialMissionTable(0x3e9);
        var table = pLVar1;
        if ((this.KINJMJAOIOH) < (1))
        {
            iVar7 = 0;
        }
        else
        {
            iVar10 = 0;
            iVar7 = 0;
            iVar11 = 0;
            do
            {
                var index = iVar10;
                pPVar2 = UserInfo.Instance;
                var pPVar8 = pPVar2.mSpecialMissionObjList;
                GVar12 = pPVar8.Find((SpecialMissionLogObj LGMPNDOONNL) =>
                {
                    bool bVar1;
                    List<SpecialMissionStr> this_00;
                    SpecialMissionStr GStack_78;

                    if ((LGMPNDOONNL.mId) == (0x3e9))
                    {
                        this_00 = table;
                        GStack_78 = this_00[index];
                        bVar1 = (GStack_78.mClearValue) == (LGMPNDOONNL.mClearValue);
                    }
                    else
                    {
                        bVar1 = false;
                    }
                    return bVar1;
                });
                if ((GVar12.mRewardId) == (0))
                {
                    pGVar4 = GameInfo.Instance;
                    pLVar1 = table;
                    GStack_a8 = pLVar1[index];
                    GStack_e0 = pGVar4.GetStageInProgress(GStack_a8.mClearValue);
                    uVar9 = (GStack_e0.mRank) != (0);
                }
                else
                {
                    uVar9 = false;
                }
                pPVar2 = UserInfo.Instance;
                pPVar8 = pPVar2.mSpecialMissionObjList;
                GVar12 = pPVar8.Find((SpecialMissionLogObj LGMPNDOONNL) =>
                {
                    bool bVar1;
                    List<SpecialMissionStr> this_00;
                    SpecialMissionStr GStack_78;

                    if ((LGMPNDOONNL.mId) == (0x3e9))
                    {
                        this_00 = table;
                        GStack_78 = this_00[(index) + (1)];
                        bVar1 = (GStack_78.mClearValue) == (LGMPNDOONNL.mClearValue);
                    }
                    else
                    {
                        bVar1 = false;
                    }
                    return bVar1;
                });
                if ((GVar12.mRewardId) == (0))
                {
                    pGVar4 = GameInfo.Instance;
                    pLVar1 = table;
                    GStack_a8 = pLVar1[(index) + (1)];
                    GStack_e0 = pGVar4.GetStageInProgress(GStack_a8.mClearValue);
                    uVar5 = (GStack_e0.mRank) != (0);
                }
                else
                {
                    uVar5 = false;
                }
                iVar11 = (iVar11) + (1);
                iVar7 = ((uVar5) || (uVar9) ? 1 : 0) + (iVar7);
                iVar10 = (iVar10) + (2);
            } while ((iVar11) < (this.KINJMJAOIOH));
        }
        return iVar7;
    }

    public void InitChapters()
    {
        TableManager this_01;
        List<SpecialMissionStr> pLVar1;
        UserInfo pPVar2;

        this_01 = TableManager.Instance;
        pLVar1 = this_01.GetSpecialMissionTable(0x3e9);
        var table = pLVar1;
        if ((this.KINJMJAOIOH) < (1))
        {
            return;
        }
        var index = 0;
        pPVar2 = UserInfo.Instance;
        var this_04 = pPVar2.mSpecialMissionObjList;
        var chIndex = 0;
        while(true)
        {
            var GVar3 = this_04.Find((SpecialMissionLogObj LGMPNDOONNL) =>
            {
                bool bVar1;
                List<SpecialMissionStr> this_00;
                SpecialMissionStr GStack_78;
                if ((LGMPNDOONNL.mId) == (0x3e9))
                {
                    this_00 = table;
                    GStack_78 = this_00[index];
                    bVar1 = (GStack_78.mClearValue) == (LGMPNDOONNL.mClearValue);
                }
                else
                {
                    bVar1 = false;
                }
                return bVar1;
            });
            var PGIAIIAJAPD = this_04.Find((SpecialMissionLogObj LGMPNDOONNL) =>
            {
                bool bVar1;
                List<SpecialMissionStr> this_00;
                SpecialMissionStr GStack_78;

                if ((LGMPNDOONNL.mId) == (0x3e9))
                {
                    this_00 = table;
                    GStack_78 = this_00[(index) + (1)];
                    bVar1 = (GStack_78.mClearValue) == (LGMPNDOONNL.mClearValue);
                }
                else
                {
                    bVar1 = false;
                }
                return bVar1;
            });
            var this_05 = ACJNPBDAKLH[chIndex];
            var pLVar3 = table;
            var x29_98 = pLVar3[index];
            var stackd0 = pLVar3[index + 1];
            var stack88 = x29_98;
            var stack40 = stackd0;
            this_05.Set(chIndex, stack88, GVar3, stack40, PGIAIIAJAPD);
            if (ACJNPBDAKLH.Count <= chIndex + 1)
            {
                return;
            }
            index = index + 2;
            chIndex = chIndex + 1;
        }
    }
}