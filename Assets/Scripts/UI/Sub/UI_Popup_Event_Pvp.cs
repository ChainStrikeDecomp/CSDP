using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Popup_Event_Pvp : BaseSubUI
{
    private bool _KPHJKHODALF_k__BackingField;

    public bool IsOpen { get => _KPHJKHODALF_k__BackingField; }

    public class Slot : MonoBehaviour
    {
        public enum eSTATE
        {
            NONE = 0,
            CAN = 1,
            TAKEN = 2
        }

        public void Init(int IOFGEHJELCJ)
        {
            TableManager this_01;
            List<SpecialMissionStr> this_02;
            Transform pTVar2;
            UILabel ICFBHCDJFFF;
            UILabel KKEHLJHDFBD;
            UserInfo pPVar3;
            eSTATE DJGCFHHJPLL;
            SpecialMissionLogObj BGHMHEHBLMN;
            SpecialMissionStr GStack_128;
            SpecialMissionStr GStack_e0;
            SpecialMissionStr GStack_98;

            this_01 = TableManager.Instance;
            this_02 = this_01.GetSpecialMissionTable(IOFGEHJELCJ);
            GStack_98 = this_02[0];
            var specialMission = GStack_98;
            var pOVar1 = GStack_98;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_Info/Label_Num");
            ICFBHCDJFFF = pTVar2.GetComponent<UILabel>();
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_Info/Label_Num_Finish");
            KKEHLJHDFBD = pTVar2.GetComponent<UILabel>();
            pPVar3 = UserInfo.Instance;
            var this_04 = pPVar3.mSpecialMissionObjList;
            BGHMHEHBLMN = this_04.Find((SpecialMissionLogObj LGMPNDOONNL) =>
            {
                return (specialMission.mId) == (LGMPNDOONNL.mId);
            });
            if ((BGHMHEHBLMN.mRewardId) < (1))
            {
                DJGCFHHJPLL = specialMission.mClearValue <= (BGHMHEHBLMN.mClearValue) ? eSTATE.CAN : eSTATE.NONE;
            }
            else
            {
                DJGCFHHJPLL = eSTATE.TAKEN;
            }
            GStack_e0 = pOVar1;
            this.SetInfo(ICFBHCDJFFF, KKEHLJHDFBD, GStack_e0, BGHMHEHBLMN, DJGCFHHJPLL);
            GStack_128 = pOVar1;
            this.SetReward(ICFBHCDJFFF, KKEHLJHDFBD, GStack_128, BGHMHEHBLMN, DJGCFHHJPLL);
            return;
        }

        public void SetInfo(UILabel ICFBHCDJFFF, UILabel KKEHLJHDFBD, SpecialMissionStr LDMCABCFPEJ, SpecialMissionLogObj BGHMHEHBLMN, eSTATE DJGCFHHJPLL)
        {
            bool bVar1;
            PvPManager this_00;
            Transform pTVar2;
            UILabel this_01;
            TableManager pTVar3;
            string pSVar4;
            GameObject pGVar5;
            int iVar6;
            int iStack_58;
            int iStack_54;

            iVar6 = BGHMHEHBLMN.mClearValue;
            if (((DJGCFHHJPLL) == (eSTATE.NONE)) && ((BGHMHEHBLMN.mId) == (0x3f3)))
            {
                this_00 = PvPManager.Instance;
                bVar1 = this_00.IsSeason();
                if (!(bVar1))
                {
                    iVar6 = 0;
                }
            }
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_Info/Label_Mission");
            this_01 = pTVar2.GetComponent<UILabel>();
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription(LDMCABCFPEJ.mConditionDescId);
            this_01.text = pSVar4;
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("common0066");
            iStack_54 = iVar6;
            iStack_58 = LDMCABCFPEJ.mClearValue;
            pSVar4 = UtilityClass.StrFormat_1(pSVar4, iStack_54, iStack_58);
            ICFBHCDJFFF.text = pSVar4;
            KKEHLJHDFBD.text = pSVar4;
            if ((ICFBHCDJFFF) != (null))
            {
                pGVar5 = ICFBHCDJFFF.gameObject;
                pGVar5.SetActive((DJGCFHHJPLL) != (eSTATE.TAKEN));
                if ((KKEHLJHDFBD) != (null))
                {
                    pGVar5 = KKEHLJHDFBD.gameObject;
                    if ((pGVar5) != (null))
                    {
                        pGVar5.SetActive((DJGCFHHJPLL) == (eSTATE.TAKEN));
                        return;
                    }
                }
            }
        }

        public void SetReward(UILabel ICFBHCDJFFF, UILabel KKEHLJHDFBD, SpecialMissionStr LDMCABCFPEJ, SpecialMissionLogObj BGHMHEHBLMN, eSTATE DJGCFHHJPLL)
        {
            TableManager pTVar1;
            List<RewardTableStr> this_01;
            Transform pTVar2;
            UILabel this_02;
            string IPJKHGDPJFJ;
            string pSVar3;
            UISprite this_03;
            UIAtlas LNENGBAHBKI;
            GameObject pGVar5;
            CommonRscStr GStack_178;

            var auStack_d8 = LDMCABCFPEJ;
            var specialMission = auStack_d8;
            var lbCount_dim = KKEHLJHDFBD;
            var lbCount = ICFBHCDJFFF;
            pTVar1 = TableManager.Instance;
            this_01 = pTVar1.GetRewardTable(specialMission.mRewardId);
            var auStack_100 = this_01[0];
            pSVar3 = "{0}\nx {1}";
            var uStack_70 = auStack_100;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Label_Item");
            this_02 = pTVar2.GetComponent<UILabel>();
            var uStack_110 = uStack_70;
            var auStack_158 = uStack_110;
            IPJKHGDPJFJ = UIUtilityClass.GetRewardName(auStack_158);
            pSVar3 = UtilityClass.StrFormat_1(pSVar3, IPJKHGDPJFJ, auStack_100.mReward_value);
            this_02.text = pSVar3;
            pTVar1 = TableManager.Instance;
            GStack_178 = pTVar1.GetCommonRscInfoByKey(specialMission.mIconRes);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_Reward/Item");
            this_03 = pTVar2.GetComponent<UISprite>();
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_178.mRsc1);
            this_03.atlas = LNENGBAHBKI;
            this_03.spriteName = GStack_178.mRsc1_Sprite;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_Reward/Group_GetFx");
            var pOVar4 = pTVar2.gameObject;
            var goCan = pOVar4;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_Reward/Img_Check_Get");
            pGVar5 = pTVar2.gameObject;
            pOVar4 = goCan;
            var goTaken = pGVar5;
            pOVar4.SetActive((DJGCFHHJPLL) == (eSTATE.CAN));
            goTaken.SetActive((DJGCFHHJPLL) == (eSTATE.TAKEN));
            var pUVar6_00 = goCan.GetComponent<UIButton>();
            var GKMEFHBPPKM = pUVar6_00.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                int GMNPHEEIOKJ;
                int JLCOIJBJMIH;
                NetworkManager this_00;
                HttpData_GetSpecialMissionReward this_01;

                this_00 = NetworkManager.Instance;
                GMNPHEEIOKJ = specialMission.mId;
                JLCOIJBJMIH = specialMission.mClearValue;
                this_01 = new(GMNPHEEIOKJ, JLCOIJBJMIH);
                this_00.SendPacket<HttpData_GetSpecialMissionReward>(this_01, (Dictionary<string, object> KPKFOPLHEJN) =>
                {
                    bool bVar3;
                    int iVar4;
                    List<object> this_00;
                    List<RewardItemObj> this_01;
                    UIManager this_02;
                    UI_Popup_Reward this_03;
                    TableManager pTVar5;
                    string pSVar6;
                    List<RewardTableStr> this_04;
                    string pSVar7;
                    Dictionary<string, object> pDVar8;
                    UserInfo pPVar9;
                    GameObject pGVar10;
                    int index;
                    RewardItemObj GVar11;
                    SpecialMissionLogObj GVar12;

                    bVar3 = KPKFOPLHEJN.ContainsKey("reward_item_list");
                    if (bVar3)
                    {
                        this_00 = KPKFOPLHEJN["reward_item_list"] as List<object>;
                        this_01 = new();
                        index = 0;
                        while (true)
                        {
                            iVar4 = this_00.Count;
                            if ((iVar4) <= (index))
                            {
                                break;
                            }
                            pDVar8 = this_00[index] as Dictionary<string, object>;
                            GVar11 = ServerObjectParser.ParseRewardItemObj(pDVar8, false);
                            this_01.Add(GVar11);
                            UIUtilityClass.InsertToInven(GVar11);
                            index = (index) + (1);
                        }
                        iVar4 = this_01.Count;
                        if ((iVar4) == (1))
                        {
                            this_02 = UIManager.Instance;
                            this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                            pTVar5 = TableManager.Instance;
                            pSVar6 = pTVar5.GetDescription("letter_present_accept_01");
                            pTVar5 = TableManager.Instance;
                            this_04 = pTVar5.GetRewardTable(specialMission.mRewardId);
                            var auStack_88 = this_04[0];
                            var auStack_b0 = auStack_88;
                            pSVar7 = UIUtilityClass.GetRewardName(auStack_b0);
                            pSVar6 = UtilityClass.StrFormat(pSVar6, pSVar7);
                            pTVar5 = TableManager.Instance;
                            pSVar7 = pTVar5.GetDescription("letter_sys_007");
                            GVar11 = this_01[0];
                            this_03.Init(pSVar7, pSVar6, GVar11, null, 0, string.Empty);
                        }
                    }
                    bVar3 = KPKFOPLHEJN.ContainsKey("special_mission_log_obj");
                    if (bVar3)
                    {
                        pDVar8 = KPKFOPLHEJN["special_mission_log_obj"] as Dictionary<string, object>;
                        GVar12 = ServerObjectParser.ParseSpecialMissionLogObj(pDVar8);
                        var specialMission = GVar12;
                        pPVar9 = UserInfo.Instance;
                        var this_07 = pPVar9.mSpecialMissionObjList;
                        iVar4 = this_07.FindIndex((LGMPNDOONNL) => specialMission.mId == LGMPNDOONNL.mId);
                        if ((iVar4) < (0))
                        {
                            pPVar9 = UserInfo.Instance;
                            pPVar9.mSpecialMissionObjList.Add(specialMission);
                        }
                        else
                        {
                            pPVar9 = UserInfo.Instance;
                            pPVar9.mSpecialMissionObjList[iVar4] = specialMission;
                        }
                    }
                    goTaken.SetActive(true);
                    goCan.SetActive(false);
                    pGVar10 = lbCount_dim.gameObject;
                    pGVar10.SetActive(true);
                    pGVar10 = lbCount.gameObject;
                    if ((pGVar10) != (null))
                    {
                        pGVar10.SetActive(false);
                        return;
                    }
                }, true);
                return;
            });
            return;
        }
    }

    public override void Awake()
    {
        bool bVar1;
        bool bVar2;
        Transform pTVar3;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        List<Slot> this_00;
        GameObject pGVar7;
        Slot pDVar8;
        GameInfo this_01;
        int iVar10;
        int iStack_64;

        base.Awake();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Background/Group_Top/Label_Title_Info");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("special_mission_05");
        pUVar4.text = pSVar6;
        this_00 = new();
        iVar10 = 1;
        do
        {
            pTVar3 = this.transform;
            iStack_64 = iVar10;
            pSVar6 = UtilityClass.StrFormat("Background/Group_Contents/Slot0{0}", iStack_64);
            pTVar3 = pTVar3.Find(pSVar6);
            pGVar7 = pTVar3.gameObject;
            pDVar8 = pGVar7.AddComponent<Slot>();
            this_00.Add(pDVar8);
            iVar10 = (iVar10) + (1);
        } while ((iVar10) != (6));
        pDVar8 = this_00[0];
        pDVar8.Init(0x3ef);
        pDVar8 = this_00[1];
        pDVar8.Init(0x3f0);
        pDVar8 = this_00[2];
        pDVar8.Init(0x3f1);
        pDVar8 = this_00[3];
        pDVar8.Init(0x3f2);
        pDVar8 = this_00[4];
        pDVar8.Init(0x3f3);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Background/Group_Lock/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("selectstage_0202");
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Background/Group_Lock");
        pGVar7 = pTVar3.gameObject;
        this_01 = GameInfo.Instance;
        bVar1 = this_01.IsClearedStage(0x79, false);
        if (bVar1)
        {
            bVar2 = LocalPlayerData.GetBool(LocalPlayerData.Type.SPECIAL_MISSION_PVP_OPENED);
            if (!(bVar2))
            {
                this._KPHJKHODALF_k__BackingField = true;
                LocalPlayerData.SetData_1(LocalPlayerData.Type.SPECIAL_MISSION_PVP_OPENED, true);
            }
        }
        pGVar7.SetActive(!bVar1);
        return;
    }

    public int GetClearCount()
    {
        bool uVar2;
        int iVar3;
        int iVar4;
        TableManager pTVar5;
        List<SpecialMissionStr> pLVar6;
        UserInfo pPVar7;
        int uVar9;
        SpecialMissionLogObj GVar11;
        SpecialMissionLogObj GVar12;
        SpecialMissionStr GStack_a8;

        pTVar5 = TableManager.Instance;
        pLVar6 = pTVar5.GetSpecialMissionTable(0x3ef);
        GStack_a8 = pLVar6[0];
        var missionStr = GStack_a8;
        pPVar7 = UserInfo.Instance;
        var pPVar10 = pPVar7.mSpecialMissionObjList;
        GVar11 = pPVar10.Find((SpecialMissionLogObj LGMPNDOONNL) =>
        {
            return (missionStr.mId) == (LGMPNDOONNL.mId);
        });
        iVar3 = missionStr.mClearValue;
        pTVar5 = TableManager.Instance;
        pLVar6 = pTVar5.GetSpecialMissionTable(0x3f0);
        GStack_a8 = pLVar6[0];
        missionStr = GStack_a8;
        pPVar7 = UserInfo.Instance;
        pPVar10 = pPVar7.mSpecialMissionObjList;
        uVar2 = ((GVar11.mRewardId) == (0)) && ((iVar3) <= (GVar11.mClearValue));
        GVar11 = pPVar10.Find((SpecialMissionLogObj LGMPNDOONNL) =>
        {
            return (missionStr.mId) == (LGMPNDOONNL.mId);
        });
        uVar9 = 1;
        if (uVar2)
        {
            uVar9 = 2;
        }
        if (((GVar11.mClearValue) < (missionStr.mClearValue)) || ((GVar11.mRewardId) != (0)))
        {
            uVar9 = uVar2 ? 1 : 0;
        }
        pTVar5 = TableManager.Instance;
        pLVar6 = pTVar5.GetSpecialMissionTable(0x3f1);
        GStack_a8 = pLVar6[0];
        missionStr = GStack_a8;
        pPVar7 = UserInfo.Instance;
        pPVar10 = pPVar7.mSpecialMissionObjList;
        GVar11 = pPVar10.Find((SpecialMissionLogObj LGMPNDOONNL) =>
        {
            return (missionStr.mId) == (LGMPNDOONNL.mId);
        });
        iVar3 = missionStr.mClearValue;
        pTVar5 = TableManager.Instance;
        pLVar6 = pTVar5.GetSpecialMissionTable(0x3f2);
        GStack_a8 = pLVar6[0];
        missionStr = GStack_a8;
        pPVar7 = UserInfo.Instance;
        pPVar10 = pPVar7.mSpecialMissionObjList;
        GVar12 = pPVar10.Find((SpecialMissionLogObj LGMPNDOONNL) =>
        {
            return (missionStr.mId) == (LGMPNDOONNL.mId);
        });
        iVar4 = missionStr.mClearValue;
        pTVar5 = TableManager.Instance;
        pLVar6 = pTVar5.GetSpecialMissionTable(0x3f3);
        GStack_a8 = pLVar6[0];
        missionStr = GStack_a8;
        pPVar7 = UserInfo.Instance;
        pPVar10 = pPVar7.mSpecialMissionObjList;
        iVar3 = (uVar9) + ((((GVar11.mRewardId) == (0)) && ((iVar3) <= (GVar11.mClearValue)) ? 1 : 0) + (((GVar12.mRewardId) == (0)) && ((iVar4) <= (GVar12.mClearValue)) ? 1 : 0));
        GVar11 = pPVar10.Find((SpecialMissionLogObj LGMPNDOONNL) =>
        {
            return (missionStr.mId) == (LGMPNDOONNL.mId);
        });
        if (((missionStr.mClearValue) <= (GVar11.mClearValue)) && ((GVar11.mRewardId) == (0)))
        {
            iVar3 = (iVar3) + (1);
        }
        return iVar3;
    }
}