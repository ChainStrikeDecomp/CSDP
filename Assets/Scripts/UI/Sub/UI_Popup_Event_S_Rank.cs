using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Popup_Event_S_Rank : BaseSubUI
{
    public class Slot : MonoBehaviour
    {
        public enum eSTATE
        {
            NONE = 0,
            CAN = 1,
            TAKEN = 2
        }

        public void Init(ComplexType GEEGHNBBNDO, int IOFGEHJELCJ)
        {
            eSTATE DJGCFHHJPLL;
            int INIIGMNFBFL;
            TableManager this_01;
            List<SpecialMissionStr> this_02;
            UserInfo pPVar1;
            Transform pTVar3;
            UILabel ICFBHCDJFFF;
            UILabel KKEHLJHDFBD;
            eSTATE UVar4;
            SpecialMissionLogObj BGHMHEHBLMN;
            SpecialMissionStr GStack_248;
            SpecialMissionStr GStack_200;
            SpecialMissionStr GStack_1b8;
            
            var tableId = IOFGEHJELCJ;
            this_01 = TableManager.Instance;
            this_02 = this_01.GetSpecialMissionTable(tableId);
            var GStack_e8 = this_02[0];
            var GStack_130 = GStack_e8;
            this.SetItem(GStack_130);
            GStack_1b8 = GStack_e8;
            INIIGMNFBFL = UIUtilityClass.GetCurSRanks(GEEGHNBBNDO, GStack_1b8);
            pPVar1 = UserInfo.Instance;
            var this_04 = pPVar1.mSpecialMissionObjList;
            BGHMHEHBLMN = this_04.Find((SpecialMissionLogObj LGMPNDOONNL) =>
            {
                return (tableId) == (LGMPNDOONNL.mId);
            });
            UVar4 = eSTATE.CAN;
            if ((0) < (BGHMHEHBLMN.mRewardId))
            {
                UVar4 = eSTATE.TAKEN;
            }
            DJGCFHHJPLL = eSTATE.NONE;
            if ((GStack_e8.mClearValue) <= (INIIGMNFBFL))
            {
                DJGCFHHJPLL = UVar4;
            }
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Progress/Label_Num");
            ICFBHCDJFFF = pTVar3.GetComponent<UILabel>();
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Progress/Label_Num_Dim");
            KKEHLJHDFBD = pTVar3.GetComponent<UILabel>();
            GStack_200 = GStack_e8;
            this.SetProgress(ICFBHCDJFFF, KKEHLJHDFBD, INIIGMNFBFL, GStack_200, BGHMHEHBLMN, DJGCFHHJPLL);
            GStack_248 = GStack_e8;
            this.SetState(ICFBHCDJFFF, KKEHLJHDFBD, DJGCFHHJPLL, GStack_248);
            return;
        }

        public void SetItem(SpecialMissionStr LDMCABCFPEJ)
        {
            Transform pTVar1;
            UILabel pUVar2;
            TableManager pTVar3;
            string pSVar4;
            UISprite this_00;
            UIAtlas LNENGBAHBKI;
            List<RewardTableStr> this_01;
            string IPJKHGDPJFJ;

            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Class/Label");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription(LDMCABCFPEJ.mConditionDescId);
            pUVar2.text = pSVar4;
            pTVar3 = TableManager.Instance;
            var GStack_b0 = pTVar3.GetCommonRscInfoByKey(LDMCABCFPEJ.mIconRes);
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Img");
            this_00 = pTVar1.GetComponent<UISprite>();
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_b0.mRsc1);
            this_00.atlas = LNENGBAHBKI;
            this_00.spriteName = GStack_b0.mRsc1_Sprite;
            pTVar3 = TableManager.Instance;
            this_01 = pTVar3.GetRewardTable(LDMCABCFPEJ.mRewardId);
            var auStack_d8 = this_01[0];
            pSVar4 = "{0}\nx {1}";
            var uStack_70 = auStack_d8;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Label_Item");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            var auStack_100 = uStack_70;
            IPJKHGDPJFJ = UIUtilityClass.GetRewardName(auStack_100);
            pSVar4 = UtilityClass.StrFormat_1(pSVar4, IPJKHGDPJFJ, auStack_d8.mReward_value);
            pUVar2.text = pSVar4;
            return;
        }

        public void SetProgress(UILabel ICFBHCDJFFF, UILabel KKEHLJHDFBD, int INIIGMNFBFL, SpecialMissionStr LDMCABCFPEJ, SpecialMissionLogObj BGHMHEHBLMN, eSTATE DJGCFHHJPLL)
        {
            TableManager this_00;
            string pSVar1;
            GameObject pGVar2;
            Transform pTVar3;
            UIProgressBar this_01;
            int iStack_58;
            int iStack_54;

            this_00 = TableManager.Instance;
            pSVar1 = this_00.GetDescription("common0066");
            iStack_54 = INIIGMNFBFL;
            iStack_58 = LDMCABCFPEJ.mClearValue;
            pSVar1 = UtilityClass.StrFormat_1(pSVar1, iStack_54, iStack_58);
            ICFBHCDJFFF.text = pSVar1;
            KKEHLJHDFBD.text = pSVar1;
            pGVar2 = ICFBHCDJFFF.gameObject;
            pGVar2.SetActive((DJGCFHHJPLL) != (eSTATE.TAKEN));
            pGVar2 = KKEHLJHDFBD.gameObject;
            pGVar2.SetActive((DJGCFHHJPLL) == (eSTATE.TAKEN));
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Progress/Progress_Color");
            this_01 = pTVar3.GetComponent<UIProgressBar>();
            this_01.value = (INIIGMNFBFL) / ((float)LDMCABCFPEJ.mClearValue);
            return;
        }

        public void SetState(UILabel ICFBHCDJFFF, UILabel KKEHLJHDFBD, eSTATE DJGCFHHJPLL, SpecialMissionStr LDMCABCFPEJ)
        {
            Transform pTVar1;
            GameObject pGVar3;
            UIButton pUVar4;
            bool bVar5;

            var auStack_88 = LDMCABCFPEJ;
            var specialMission = auStack_88;
            var lbCount_dim = KKEHLJHDFBD;
            var lbCount = ICFBHCDJFFF;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_GetFx");
            var pOVar2 = pTVar1.gameObject;
            var goCan = pOVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Check");
            pGVar3 = pTVar1.gameObject;
            var goTaken = pGVar3;
            if ((DJGCFHHJPLL) == (eSTATE.NONE))
            {
                pOVar2 = goCan;
                bVar5 = false;
                pOVar2.SetActive(bVar5);
                pGVar3 = goTaken;
                bVar5 = false;
            }
            else
            {
                if ((DJGCFHHJPLL) == (eSTATE.CAN))
                {
                    pOVar2 = goCan;
                    bVar5 = true;
                    pOVar2.SetActive(bVar5);
                    pGVar3 = goTaken;
                    bVar5 = false;
                }
                else
                {
                    if ((DJGCFHHJPLL) != (eSTATE.TAKEN))
                    {
                        goto LAB_01d644ac;
                    }
                    goCan.SetActive(false);
                    pGVar3 = goTaken;
                    bVar5 = true;
                }
            }
            pGVar3.SetActive(bVar5);
        LAB_01d644ac:
            pUVar4 = goCan.GetComponent<UIButton>();
            var GKMEFHBPPKM = pUVar4.onClick;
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
                    bool bVar2;
                    int iVar3;
                    List<object> this_00;
                    List<RewardItemObj> this_01;
                    UIManager this_02;
                    UI_Popup_Reward this_03;
                    TableManager pTVar4;
                    string pSVar5;
                    List<RewardTableStr> this_04;
                    string pSVar6;
                    Dictionary<string, object> pDVar7;
                    UserInfo pPVar8;
                    GameObject pGVar9;
                    int index;
                    RewardItemObj GVar10;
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
                            GVar10 = ServerObjectParser.ParseRewardItemObj(pDVar7, false);
                            this_01.Add(GVar10);
                            UIUtilityClass.InsertToInven(GVar10);
                            index = (index) + (1);
                        }
                        iVar3 = this_01.Count;
                        if ((iVar3) == (1))
                        {
                            this_02 = UIManager.Instance;
                            this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                            pTVar4 = TableManager.Instance;
                            pSVar5 = pTVar4.GetDescription("letter_present_accept_01");
                            pTVar4 = TableManager.Instance;
                            this_04 = pTVar4.GetRewardTable(specialMission.mRewardId);
                            var auStack_88 = this_04[0];
                            var auStack_b0 = auStack_88;
                            pSVar6 = UIUtilityClass.GetRewardName(auStack_b0);
                            pSVar5 = UtilityClass.StrFormat(pSVar5, pSVar6);
                            pTVar4 = TableManager.Instance;
                            pSVar6 = pTVar4.GetDescription("letter_sys_007");
                            GVar10 = this_01[0];
                            this_03.Init(pSVar6, pSVar5, GVar10, null, 0, string.Empty);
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
                    goTaken.SetActive(true);
                    goCan.SetActive(false);
                    pGVar9 = lbCount_dim.gameObject;
                    pGVar9.SetActive(true);
                    pGVar9 = lbCount.gameObject;
                    if ((pGVar9) != (null))
                    {
                        pGVar9.SetActive(false);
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
        Transform pTVar1;
        UILabel this_00;
        TableManager this_01;
        string pSVar2;
        List<Slot> this_02;
        GameObject this_03;
        Slot pDVar3;
        int iVar4;
        int iStack_64;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Background/Group_Top/Label_Title_Info");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        pSVar2 = this_01.GetDescription("special_mission_02");
        this_00.text = pSVar2;
        this_02 = new();
        iVar4 = 1;
        do
        {
            iStack_64 = iVar4;
            pSVar2 = UtilityClass.StrFormat("Background/Group_Contents/Slot{0:D2}", iStack_64);
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find(pSVar2);
            this_03 = pTVar1.gameObject;
            pDVar3 = this_03.AddComponent<Slot>();
            this_02.Add(pDVar3);
            iVar4 = (iVar4) + (1);
        } while ((iVar4) != (5));
        pDVar3 = this_02[0];
        pDVar3.Init(ComplexType.NORMAL, 0x3eb);
        pDVar3 = this_02[1];
        pDVar3.Init(ComplexType.HARD, 0x3ec);
        pDVar3 = this_02[2];
        pDVar3.Init(ComplexType.HELL, 0x3ed);
        pDVar3 = this_02[3];
        pDVar3.Init(ComplexType.MAX, 0x3ee);
        return;
    }

    public int GetClearCount()
    {
        int uVar1;
        int iVar2;
        bool bVar3;
        int iVar4;
        int iVar5;
        TableManager pTVar6;
        List<SpecialMissionStr> pLVar7;
        UserInfo pPVar8;
        int uVar9;
        int iVar13;
        SpecialMissionLogObj GVar15;
        SpecialMissionStr GStack_210;
        SpecialMissionStr GStack_1c8;
        SpecialMissionStr GStack_180;
        SpecialMissionStr GStack_138;

        pTVar6 = TableManager.Instance;
        pLVar7 = pTVar6.GetSpecialMissionTable(0x3eb);
        var GStack_a8 = pLVar7[0];
        iVar13 = GStack_a8.mClearValue;
        GStack_138 = GStack_a8;
        iVar4 = UIUtilityClass.GetCurSRanks(ComplexType.NORMAL, GStack_138);
        pPVar8 = UserInfo.Instance;
        var pPVar11 = pPVar8.mSpecialMissionObjList;
        GVar15 = pPVar11.Find((SpecialMissionLogObj LGMPNDOONNL) =>
        {
            return (LGMPNDOONNL.mId) == (0x3eb);
        });
        pTVar6 = TableManager.Instance;
        pLVar7 = pTVar6.GetSpecialMissionTable(0x3ec);
        GStack_a8 = pLVar7[0];
        iVar2 = GStack_a8.mClearValue;
        GStack_180 = GStack_a8;
        iVar5 = UIUtilityClass.GetCurSRanks(ComplexType.HARD, GStack_180);
        pPVar8 = UserInfo.Instance;
        pPVar11 = pPVar8.mSpecialMissionObjList;
        uVar1 = ((iVar13) <= (iVar4)) && ((GVar15.mRewardId) < (1)) ? 1 : 0;
        GVar15 = pPVar11.Find((SpecialMissionLogObj LGMPNDOONNL) =>
        {
            return (LGMPNDOONNL.mId) == (0x3ec);
        });
        uVar9 = 1;
        if (uVar1 != 0)
        {
            uVar9 = 2;
        }
        bVar3 = true;
        if ((GVar15.mRewardId) < (1))
        {
            bVar3 = ((iVar5) - (iVar2)) < (0);
        }
        if ((bVar3) == (((GVar15.mRewardId) < (1)) && (iVar5 >= iVar2)))
        {
            uVar1 = uVar9;
        }
        pTVar6 = TableManager.Instance;
        pLVar7 = pTVar6.GetSpecialMissionTable(0x3ed);
        GStack_a8 = pLVar7[0];
        iVar13 = GStack_a8.mClearValue;
        GStack_1c8 = GStack_a8;
        iVar4 = UIUtilityClass.GetCurSRanks(ComplexType.HELL, GStack_1c8);
        pPVar8 = UserInfo.Instance;
        pPVar11 = pPVar8.mSpecialMissionObjList;
        GVar15 = pPVar11.Find((SpecialMissionLogObj LGMPNDOONNL) =>
        {
            return (LGMPNDOONNL.mId) == (0x3ed);
        });
        pTVar6 = TableManager.Instance;
        pLVar7 = pTVar6.GetSpecialMissionTable(0x3ee);
        GStack_a8 = pLVar7[0];
        GStack_210 = GStack_a8;
        iVar5 = UIUtilityClass.GetCurSRanks(ComplexType.MAX, GStack_210);
        pPVar8 = UserInfo.Instance;
        pPVar11 = pPVar8.mSpecialMissionObjList;
        iVar13 = uVar1 + ((((iVar13) <= (iVar4)) && ((GVar15.mRewardId) < (1))) ? 1 : 0);
        GVar15 = pPVar11.Find((SpecialMissionLogObj LGMPNDOONNL) =>
        {
            return (LGMPNDOONNL.mId) == (0x3ee);
        });
        if (((GStack_a8.mClearValue) <= (iVar5)) && ((GVar15.mRewardId) < (1)))
        {
            iVar13 = (iVar13) + (1);
        }
        return iVar13;
    }
}