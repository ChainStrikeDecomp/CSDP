using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Pvp_Popup_DailyVictoryReward : BaseSubUI
{
    private List<Data> FLLIHNPKMPI;
    private UI_UPGridReuse OKANNJAGFLH;

    public class Slot : MonoBehaviour
    {
        private UILabel KHFLALBJNGK;
        private UISprite BCOELJHJLHC;
        private Reward[] HHKMPDFEDAG;
        private GameObject FOMKINBGLEA;

        public struct Reward
        {
            public GameObject mGoThis;
            public UI_PortraitInfo mReward_char;
            public UI_PortraitInfo_Equip mReward_equip;
            public UI_PortraitInfo_Item mReward_item;
        }

        public void Awake()
        {
            Transform pTVar1;
            UILabel pUVar2;
            UISprite pUVar3;
            string n;
            UI_PortraitInfo pUVar5;
            UI_PortraitInfo_Equip pUVar6;
            UI_PortraitInfo_Item pUVar7;
            GameObject pGVar8;
            int uVar9;
            Reward[] pUVar10;
            int uStack_64;

            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Grade/Label_Grade");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.KHFLALBJNGK = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Grade");
            pUVar3 = pTVar1.GetComponent<UISprite>();
            this.BCOELJHJLHC = pUVar3;
            uVar9 = 0;
            while (true)
            {
                if ((this.HHKMPDFEDAG.Length) <= (uVar9))
                {
                    pTVar1 = this.transform;
                    pTVar1 = pTVar1.Find("Me");
                    pGVar8 = pTVar1.gameObject;
                    this.FOMKINBGLEA = pGVar8;
                    return;
                }
                pUVar10 = this.HHKMPDFEDAG;
                pTVar1 = this.transform;
                uStack_64 = uVar9;
                n = UtilityClass.StrFormat("Group_Reward/Reward{0}", uStack_64);
                pTVar1 = pTVar1.Find(n);
                pGVar8 = pTVar1.gameObject;
                pUVar10[uVar9].mGoThis = pGVar8;
                pUVar10 = this.HHKMPDFEDAG;
                pGVar8 = pUVar10[uVar9].mGoThis;
                pTVar1 = pGVar8.transform;
                pTVar1 = pTVar1.Find("Char");
                pGVar8 = pTVar1.gameObject;
                pUVar5 = pGVar8.AddComponent<UI_PortraitInfo>();
                pUVar10[uVar9].mReward_char = pUVar5;
                pUVar10 = this.HHKMPDFEDAG;
                pUVar5 = pUVar10[uVar9].mReward_char;
                pUVar5.Init();
                pUVar10 = this.HHKMPDFEDAG;
                pGVar8 = pUVar10[uVar9].mGoThis;
                pTVar1 = pGVar8.transform;
                pTVar1 = pTVar1.Find("Equip");
                pGVar8 = pTVar1.gameObject;
                pUVar6 = pGVar8.AddComponent<UI_PortraitInfo_Equip>();
                pUVar10[uVar9].mReward_equip = pUVar6;
                pUVar10 = this.HHKMPDFEDAG;
                pUVar6 = pUVar10[uVar9].mReward_equip;
                pUVar6.Init();
                pUVar10 = this.HHKMPDFEDAG;
                pGVar8 = pUVar10[uVar9].mGoThis;
                pTVar1 = pGVar8.transform;
                if ((pTVar1) == (null))
                {
                    break;
                }
                pTVar1 = pTVar1.Find("Item");
                pGVar8 = pTVar1.gameObject;
                pUVar7 = pGVar8.AddComponent<UI_PortraitInfo_Item>();
                pUVar10[uVar9].mReward_item = pUVar7;
                pUVar10 = this.HHKMPDFEDAG;
                pUVar7 = pUVar10[uVar9].mReward_item;
                pUVar7.Init();
                uVar9 = (uVar9) + (1);
            }
        }

        public Slot()
        {
            Reward[] pUVar1;

            pUVar1 = new Reward[4];
            this.HHKMPDFEDAG = pUVar1;
            return;
        }

        public void SetData(Data HHHAAPFAKPI)
        {
            bool bVar1;
            TableManager pTVar2;
            string pSVar3;
            GameObject BGPFPBHEKJL;
            UILabel this_00;
            UISprite this_01;
            Reward[] pUVar5;
            Pvp_Daily_Reward GVar6;
            Reward UStack_f0;
            Reward UStack_d0;
            Reward UStack_b0;
            Reward UStack_90;
            PvpGrade GStack_68;

            this_00 = this.KHFLALBJNGK;
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetDescription(HHHAAPFAKPI.mPvpGrade.mDescription);
            this_00.text = pSVar3;
            this_01 = this.BCOELJHJLHC;
            pTVar2 = TableManager.Instance;
            GStack_68 = pTVar2.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, HHHAAPFAKPI.mPvpGrade.mStart_score);
            pSVar3 = UIUtilityClass.GetSpriteName_PvpGrade(GStack_68.mPvp_grade);
            this_01.spriteName = pSVar3;
            GVar6 = HHHAAPFAKPI.mPvpDailyRewards[2];
            pUVar5 = this.HHKMPDFEDAG;
            UStack_90.mReward_item = pUVar5[0].mReward_item;
            UStack_90.mReward_equip = pUVar5[0].mReward_equip;
            UStack_90.mReward_char = pUVar5[0].mReward_char;
            UStack_90.mGoThis = pUVar5[0].mGoThis;
            this.SetReward(GVar6.mReward1, UStack_90);
            GVar6 = HHHAAPFAKPI.mPvpDailyRewards[4];
            pUVar5 = this.HHKMPDFEDAG;
            UStack_b0.mReward_item = pUVar5[1].mReward_item;
            UStack_b0.mReward_equip = pUVar5[1].mReward_equip;
            UStack_b0.mReward_char = pUVar5[1].mReward_char;
            UStack_b0.mGoThis = pUVar5[1].mGoThis;
            this.SetReward(GVar6.mReward1, UStack_b0);
            GVar6 = HHHAAPFAKPI.mPvpDailyRewards[9];
            pUVar5 = this.HHKMPDFEDAG;
            UStack_d0.mReward_item = pUVar5[2].mReward_item;
            UStack_d0.mReward_equip = pUVar5[2].mReward_equip;
            UStack_d0.mReward_char = pUVar5[2].mReward_char;
            UStack_d0.mGoThis = pUVar5[2].mGoThis;
            this.SetReward(GVar6.mReward1, UStack_d0);
            GVar6 = HHHAAPFAKPI.mPvpDailyRewards[9];
            pUVar5 = this.HHKMPDFEDAG;
            UStack_f0.mReward_item = pUVar5[3].mReward_item;
            UStack_f0.mReward_equip = pUVar5[3].mReward_equip;
            UStack_f0.mReward_char = pUVar5[3].mReward_char;
            UStack_f0.mGoThis = pUVar5[3].mGoThis;
            this.SetReward(GVar6.mReward2, UStack_f0);
            BGPFPBHEKJL = this.FOMKINBGLEA;
            bVar1 = HHHAAPFAKPI.mMyPosition;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (bVar1) != (false));
            return;
        }

        public void SetReward(int KICKAJGPILD, Reward FGIDDIALBHN)
        {
            int iVar1;
            TableManager pTVar2;
            List<RewardTableStr> this_00;
            UI_PortraitInfo this_01;
            UI_PortraitInfo_Equip this_02;
            UI_PortraitInfo_Item pUVar3;
            GameObject pGVar4;
            GoodsStr GStack_388;
            ItemTableStr GStack_340;
            RewardTableStr GStack_2f0;
            RewardTableStr aGStack_2c8;
            EquipmentMainStr GStack_278;

            pGVar4 = FGIDDIALBHN.mGoThis;
            UtilityClass.SetActiveSafe(pGVar4, false);
            pGVar4 = FGIDDIALBHN.mReward_char.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            pGVar4 = FGIDDIALBHN.mReward_equip.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            pGVar4 = FGIDDIALBHN.mReward_item.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            if ((KICKAJGPILD) != (0))
            {
                pGVar4 = FGIDDIALBHN.mGoThis;
                UtilityClass.SetActiveSafe(pGVar4, true);
                pTVar2 = TableManager.Instance;
                this_00 = pTVar2.GetRewardTable(KICKAJGPILD);
                iVar1 = this_00.Count;
                if ((0) < (iVar1))
                {
                    var GStack_108 = this_00[0];
                    if ((GStack_108.mType) == EGAME_GOODS_TYPE.EQUIPMENT)
                    {
                        pGVar4 = FGIDDIALBHN.mReward_equip.gameObject;
                        UtilityClass.SetActiveSafe(pGVar4, true);
                        this_02 = FGIDDIALBHN.mReward_equip;
                        pTVar2 = TableManager.Instance;
                        aGStack_2c8 = this_00[0];
                        var GStack_108_00 = pTVar2.GetEquipmentMainTable(aGStack_2c8.mRewardID);
                        GStack_278 = GStack_108_00;
                        this_02.SetData_1(GStack_278, false);
                    }
                    else if (GStack_108.mType == EGAME_GOODS_TYPE.ITEM)
                    {
                        pGVar4 = FGIDDIALBHN.mReward_item.gameObject;
                        UtilityClass.SetActiveSafe(pGVar4, true);
                        pTVar2 = TableManager.Instance;
                        var auStack_130 = this_00[0];
                        var GStack_108_00 = pTVar2.GetItemInfo(auStack_130.mRewardID);
                        pUVar3 = FGIDDIALBHN.mReward_item;
                        var aGStack_2c8_00 = GStack_108_00;
                        GStack_2f0 = this_00[0];
                        GStack_340 = aGStack_2c8_00;
                        pUVar3.SetData(GStack_340, GStack_2f0.mReward_value);
                    }
                    else if (GStack_108.mType == EGAME_GOODS_TYPE.CHAR)
                    {
                        pGVar4 = FGIDDIALBHN.mReward_char.gameObject;
                        UtilityClass.SetActiveSafe(pGVar4, true);
                        this_01 = FGIDDIALBHN.mReward_char;
                        pTVar2 = TableManager.Instance;
                        aGStack_2c8 = this_00[0];
                        var GStack_108_00 = pTVar2.GetCharacterTable(aGStack_2c8.mRewardID);
                        var GStack_1e8 = GStack_108_00;
                        this_01.SetData_1(GStack_1e8, EPARTY_TYPE.USER, 1, new());
                    }
                    else
                    {
                        pGVar4 = FGIDDIALBHN.mReward_item.gameObject;
                        UtilityClass.SetActiveSafe(pGVar4, true);
                        pUVar3 = FGIDDIALBHN.mReward_item;
                        pTVar2 = TableManager.Instance;
                        aGStack_2c8 = this_00[0];
                        var GStack_108_00 = pTVar2.GetGoodsTable(aGStack_2c8.mType);
                        var auStack_130 = this_00[0];
                        GStack_388 = GStack_108_00;
                        pUVar3.SetData_1(GStack_388, auStack_130.mReward_value);
                    }
                }
            }
            return;
        }
    }

    public struct Data
    {
        public List<GameDefine.Pvp_Daily_Reward> mPvpDailyRewards;
        public bool mMyPosition;
        public GameDefine.PvpGrade mPvpGrade;
    }

    public override void Awake()
    {
        int NFCBLLCLGHM;
        Transform pTVar1;
        UIButton pUVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        List<Data> pLVar7;
        UI_UPGridReuse this_01;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Pvp_Popup_DailyVictoryReward_Btn_Exit");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Pvp_Popup_DailyVictoryReward);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("selectstage_0010");
        pUVar3.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Top/Label_Grade");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("rankgame_0044");
        pUVar3.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Top/Label_1Win");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("pvp_daily_reward_01");
        pSVar5 = UtilityClass.StrFormat(pSVar5, 3);
        pUVar3.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Top/Label_3Win");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("pvp_daily_reward_01");
        pSVar5 = UtilityClass.StrFormat(pSVar5, 5);
        pUVar3.text = pSVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Top/Label_5Win");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("pvp_daily_reward_01");
        var method_00 = UtilityClass.StrFormat(pSVar5, 10);
        pUVar3.text = method_00;
        pLVar7 = this.GetDatas();
        this.FLLIHNPKMPI = pLVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_List_Point/Scroll View/Grid");
        var pUVar2_00 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar2_00;
        pUVar2_00.InitSlots<Slot>(this.InitSlot);
        this_01 = this.OKANNJAGFLH;
        NFCBLLCLGHM = this.FLLIHNPKMPI.Count;
        this_01.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    public void Start()
    {
        this.SetMyPosition(this.FLLIHNPKMPI);
        return;
    }

    public List<Data> GetDatas()
    {
        int iVar1;
        int iVar2;
        int MBIPNOLBBLM;
        TableManager pTVar3;
        PvPManager this_00;
        Dictionary<int, Dictionary<int, Pvp_Daily_Reward>> this_01;
        List<Data> this_02;
        List<Pvp_Daily_Reward> this_03;
        Dictionary<int, Pvp_Daily_Reward> this_04;
        Pvp_Daily_Reward item;

        pTVar3 = TableManager.Instance;
        this_00 = PvPManager.Instance;
        var auStack_198 = this_00.mBattleInfo;
        var auStack_1f0 = pTVar3.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, auStack_198.mMyRank.mScore);
        iVar1 = auStack_1f0.mPvp_grade;
        pTVar3 = TableManager.Instance;
        this_01 = pTVar3.GetPvpDailyRewards();
        var auStack_88 = this_01.GetEnumerator();
        this_02 = new();
        var uVar4 = auStack_88.MoveNext();
        if (uVar4)
        {
            do
            {
                var auVar6 = auStack_88.Current;
                var auStack_f0 = auVar6;
                iVar2 = auStack_f0.Key;
                this_03 = new();
                auVar6 = auStack_88.Current;
                auStack_f0 = auVar6;
                this_04 = auStack_f0.Value;
                var auStack_198_00 = this_04.GetEnumerator();
                var pDStack_e0 = auStack_198_00;
                while (pDStack_e0.MoveNext())
                {
                    var auStack_198_01 = pDStack_e0.Current;
                    item = auStack_198_01.Value;
                    this_03.Add(item);
                }
                pTVar3 = TableManager.Instance;
                auVar6 = auStack_88.Current;
                auStack_f0 = auVar6;
                MBIPNOLBBLM = auStack_f0.Key;
                var GStack_1c0 = pTVar3.GetPvpGradeByGrade(PVP_GRADE_TYPE.PVP, MBIPNOLBBLM);
                var auStack_198_02 = new Data()
                {
                    mPvpGrade = GStack_1c0,
                    mMyPosition = iVar1 == iVar2,
                    mPvpDailyRewards = this_03
                };
                this_02.Add(auStack_198_02);
                uVar4 = auStack_88.MoveNext();
            } while (uVar4);
        }
        return this_02;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        var this_00 = KPABBBGBLAP.GetComponent<Slot>();
        var auStack_68 = this.FLLIHNPKMPI[FGNBLEPEEJI];
        var auStack_a0 = auStack_68;
        this_00.SetData(auStack_a0);
        return;
    }

    public void SetMyPosition(List<Data> NPCGMCIPLPE)
    {
        int iVar1;
        int index;
        Data UStack_78;

        index = 0;
        while (true)
        {
            iVar1 = NPCGMCIPLPE.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            UStack_78 = NPCGMCIPLPE[index];
            if ((UStack_78.mMyPosition) != (false))
            {
                break;
            }
            index = (index) + (1);
        }
        if ((this.OKANNJAGFLH) != (null))
        {
            this.OKANNJAGFLH.SetPosition(index, true);
            return;
        }
    }
}