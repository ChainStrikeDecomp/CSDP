using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;
using static WorldBossManager.WorldBossMain.My_Info;

public class UI_WorldBoss_RewardPopup_Grade : MonoBehaviour
{
    private List<Data> FLLIHNPKMPI;
    private UI_UPGridReuse EHDAIDIPFEG;
    private UI_UPGridReuse ELNGPPKHMEE;
    private int HJIEFKOBAIM;
    private int IMKGEELPHOM;

    public class Slot : MonoBehaviour
    {
        private UILabel KHFLALBJNGK;
        private UILabel OEEBKFALDBH;
        private UISprite BCOELJHJLHC;
        private Reward[] HHKMPDFEDAG;
        private GameObject FOMKINBGLEA;

        public struct Reward
        {
            public GameObject mGoThis;
            public UI_PortraitInfo_Item mReward_item;
        }

        public void Awake()
        {
            Transform pTVar1;
            UILabel pUVar2;
            UISprite pUVar3;
            UI_PortraitInfo_Item pUVar5;
            GameObject pGVar6;
            TableManager this_00;
            string pSVar7;
            Reward[] pUVar8;
            int uVar9;
            int uStack_64;

            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Info/Label_Grade");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.KHFLALBJNGK = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Info/Label_Point");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.OEEBKFALDBH = pUVar2;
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
                    pGVar6 = pTVar1.gameObject;
                    this.FOMKINBGLEA = pGVar6;
                    pTVar1 = this.transform;
                    pTVar1 = pTVar1.Find("Group_Info/Label_Point");
                    pUVar2 = pTVar1.GetComponent<UILabel>();
                    this_00 = TableManager.Instance;
                    pSVar7 = this_00.GetDescription("rankgame_winpoint");
                    pUVar2.text = pSVar7;
                    return;
                }
                pUVar8 = this.HHKMPDFEDAG;
                pTVar1 = this.transform;
                uStack_64 = uVar9;
                pSVar7 = UtilityClass.StrFormat("Group_Reward/Reward{0}", uStack_64);
                pTVar1 = pTVar1.Find(pSVar7);
                pGVar6 = pTVar1.gameObject;
                pUVar8[uVar9].mGoThis = pGVar6;
                pUVar8 = this.HHKMPDFEDAG;
                pGVar6 = pUVar8[uVar9].mGoThis;
                pTVar1 = pGVar6.transform;
                if ((pTVar1) == (null))
                {
                    break;
                }
                pTVar1 = pTVar1.Find("Item");
                pGVar6 = pTVar1.gameObject;
                pUVar5 = pGVar6.AddComponent<UI_PortraitInfo_Item>();
                pUVar8[uVar9].mReward_item = pUVar5;
                pUVar8 = this.HHKMPDFEDAG;
                pUVar5 = pUVar8[uVar9].mReward_item;
                pUVar5.Init();
                uVar9 = (uVar9) + (1);
            }
        }

        public Slot()
        {
            Reward[] pUVar1;

            pUVar1 = new Reward[1];
            this.HHKMPDFEDAG = pUVar1;
            return;
        }

        public void SetData(Data HHHAAPFAKPI, int GAKNNNIAMLB, int HPDNMJNJLKA, bool IOBNKBIHHAE, bool AGBEBCFMALL)
        {
            TableManager pTVar2;
            string pSVar3;
            string ppSVar5;
            GameObject BGPFPBHEKJL;
            UI_PortraitInfo_Item this_01;
            Reward[] pUVar6;
            int uVar7;
            UISprite AFGHGGHIJIN;
            UILabel pUVar8;
            int uStack_64;

            uStack_64 = GAKNNNIAMLB;
            pUVar8 = this.KHFLALBJNGK;
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetDescription(HHHAAPFAKPI.mWorldBoss_Grade.mGrade_desc);
            pUVar8.text = pSVar3;
            if ((9999) < (GAKNNNIAMLB))
            {
                uStack_64 = (GAKNNNIAMLB) / (10000);
            }
            if (IOBNKBIHHAE)
            {
                pTVar2 = TableManager.Instance;
                ppSVar5 = "worldboss035";
            }
            else
            {
                pTVar2 = TableManager.Instance;
                ppSVar5 = "worldboss033";
            }
            pSVar3 = pTVar2.GetDescription(ppSVar5);
            pUVar8 = this.OEEBKFALDBH;
            var IPJKHGDPJFJ = Inlined.FUN_024e6208(uStack_64, "N0");
            pSVar3 = UtilityClass.StrFormat(pSVar3, IPJKHGDPJFJ);
            pUVar8.text = pSVar3;
            var this_00 = HHHAAPFAKPI.mWorldBoss_Grade.mGrade_rsc;
            AFGHGGHIJIN = this.BCOELJHJLHC;
            UIUtilityClass.SetSprite(this_00, AFGHGGHIJIN);
            uVar7 = 0;
            while (true)
            {
                pUVar6 = this.HHKMPDFEDAG;
                if ((pUVar6.Length) <= (uVar7))
                {
                    this.SetReward(HPDNMJNJLKA, pUVar6[0]);
                    this.FOMKINBGLEA.SetActive(AGBEBCFMALL);
                    return;
                }
                BGPFPBHEKJL = pUVar6[uVar7].mGoThis;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                pUVar6 = this.HHKMPDFEDAG;
                this_01 = pUVar6[uVar7].mReward_item;
                if ((this_01) == (null))
                {
                    break;
                }
                UtilityClass.SetActiveSafe(this_01.gameObject, false);
                uVar7 = (uVar7) + (1);
            }
        }

        public void SetReward(int KICKAJGPILD, Reward FGIDDIALBHN)
        {
            int iVar1;
            GameObject pGVar2;
            TableManager pTVar3;
            List<RewardTableStr> this_00;
            UI_PortraitInfo_Item this_01;
            GoodsStr GStack_1d8;
            ItemTableStr GStack_190;
            RewardTableStr GStack_140;
            RewardTableStr aGStack_118;
            ItemTableStr GStack_c8;
            RewardTableStr GStack_78;

            this_01 = FGIDDIALBHN.mReward_item;
            UtilityClass.SetActiveSafe(FGIDDIALBHN.mGoThis, false);
            pGVar2 = this_01.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            if ((KICKAJGPILD) != (0))
            {
                UtilityClass.SetActiveSafe(FGIDDIALBHN.mGoThis, true);
                pTVar3 = TableManager.Instance;
                this_00 = pTVar3.GetRewardTable(KICKAJGPILD);
                iVar1 = this_00.Count;
                if ((0) < (iVar1))
                {
                    var GStack_c8_00 = this_00[0];
                    if ((GStack_c8_00.mType) == EGAME_GOODS_TYPE.ITEM)
                    {
                        pGVar2 = this_01.gameObject;
                        UtilityClass.SetActiveSafe(pGVar2, true);
                        pTVar3 = TableManager.Instance;
                        GStack_78 = this_00[0];
                        GStack_c8 = pTVar3.GetItemInfo(GStack_78.mRewardID);
                        var aGStack_118_00 = GStack_c8;
                        GStack_140 = this_00[0];
                        GStack_190 = aGStack_118_00;
                        this_01.SetData(GStack_190, GStack_140.mReward_value);
                    }
                    else
                    {
                        pGVar2 = this_01.gameObject;
                        UtilityClass.SetActiveSafe(pGVar2, true);
                        pTVar3 = TableManager.Instance;
                        aGStack_118 = this_00[0];
                        var GStack_c8_01 = pTVar3.GetGoodsTable(aGStack_118.mType);
                        GStack_78 = this_00[0];
                        GStack_1d8 = GStack_c8_01;
                        this_01.SetData_1(GStack_1d8, GStack_78.mReward_value);
                    }
                }
            }
            return;
        }
    }

    public struct Data
    {
        public GameDefine.WorldBoss_Grade mWorldBoss_Grade;
        public bool mMyPosition;
    }

    public void Init()
    {
        int iVar1;
        List<Data> pLVar2;
        Transform pTVar3;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;

        pLVar2 = this.GetDatas();
        this.FLLIHNPKMPI = pLVar2;
        this.InitSV();
        this.InitTabs();
        iVar1 = this.GetMyPosId_Season();
        this.HJIEFKOBAIM = iVar1;
        iVar1 = this.GetMyPosId_Boss();
        this.IMKGEELPHOM = iVar1;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Text_Info/Text01");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("worldboss036");
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Text_Info/Text02");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("dungeon_popup_txt_09");
        pUVar4.text = pSVar6;
        return;
    }

    public List<Data> GetDatas()
    {
        int iVar1;
        TableManager this_00;
        List<WorldBoss_Grade> this_01;
        List<Data> this_02;
        int index;

        this_00 = TableManager.Instance;
        this_01 = this_00.GetWorldBoss_Grade();
        this_01.Sort((WorldBoss_Grade LGEHBDIOBEC, WorldBoss_Grade GNLEADMOMJK) =>
        {
            int iVar1;
            iVar1 = Inlined.FUN_024e6118(LGEHBDIOBEC.mWorldboss_grade, GNLEADMOMJK.mWorldboss_grade);
            return iVar1;
        });
        this_02 = new();
        index = 0;
        while (true)
        {
            iVar1 = this_01.Count;
            if ((iVar1) <= (index))
            {
                return this_02;
            }
            var auStack_100 = this_01[index];
            if ((this_02) == (null))
            {
                break;
            }
            var auStack_90 = auStack_100;
            this_02.Add(new()
            {
                mWorldBoss_Grade = auStack_90,
                mMyPosition = false
            });
            index = (index) + (1);
        }
        return this_02;
    }

    public int GetMyPosId_Boss()
    {
        int iVar1;
        WorldBossManager pWVar2;
        List<Data> this_00;
        int index;

        pWVar2 = WorldBossManager.Instance;
        var auStack_c0 = pWVar2.mWorldBossMain;
        if ((auStack_c0.mSeason_info.mOpen_day) < (7))
        {
            pWVar2 = WorldBossManager.Instance;
            auStack_c0 = pWVar2.mWorldBossMain;
            var auStack_c0_00 = auStack_c0.mMy_info.mBoss_record.Find((Boss_Record LGMPNDOONNL) =>
            {
                int iVar1;
                GameInfo this_00;
                StageStr GStack_128;

                iVar1 = LGMPNDOONNL.mBoss_id;
                this_00 = GameInfo.Instance;
                GStack_128 = this_00.CurrentStage;
                return (iVar1) == (GStack_128.mID);
            });
            index = 0;
            while (true)
            {
                iVar1 = this.FLLIHNPKMPI.Count;
                if (((iVar1) + (-(1))) <= (index))
                {
                    break;
                }
                var auStack_c0_01 = this.FLLIHNPKMPI[index];
                if ((auStack_c0_01.mWorldBoss_Grade.mGrade_score) <= (auStack_c0_00.mBest_damage))
                {
                    this_00 = this.FLLIHNPKMPI;
                    auStack_c0_01 = this_00[index];
                    return auStack_c0_01.mWorldBoss_Grade.mWorldboss_grade;
                }
                index = (index) + (1);
            }
            if ((0) < (auStack_c0_00.mBest_damage))
            {
                this_00 = this.FLLIHNPKMPI;
                iVar1 = this_00.Count;
                index = (iVar1) + (-(1));
                var auStack_c0_01 = this_00[index];
                return auStack_c0_01.mWorldBoss_Grade.mWorldboss_grade;
            }
        }
        return -(1);
    }

    public int GetMyPosId_Season()
    {
        int iVar1;
        WorldBossManager pWVar2;
        List<Data> this_00;
        int index;

        pWVar2 = WorldBossManager.Instance;
        var auStack_c0 = pWVar2.mWorldBossMain;
        if ((auStack_c0.mSeason_info.mOpen_day) == (7))
        {
            pWVar2 = WorldBossManager.Instance;
            auStack_c0 = pWVar2.mWorldBossMain;
            index = 0;
            while (true)
            {
                iVar1 = this.FLLIHNPKMPI.Count;
                if (((iVar1) + (-(1))) <= (index))
                {
                    break;
                }
                var auStack_c0_00 = this.FLLIHNPKMPI[index];
                if ((auStack_c0_00.mWorldBoss_Grade.mGrade_score_season) <= (auStack_c0.mMy_info.mSeason_record.mSeason_damage))
                {
                    this_00 = this.FLLIHNPKMPI;
                    var auStack_c0_01 = this_00[index];
                    return auStack_c0_01.mWorldBoss_Grade.mWorldboss_grade;
                }
                index = (index) + (1);
            }
            if ((0) < (auStack_c0.mMy_info.mSeason_record.mSeason_damage))
            {
                this_00 = this.FLLIHNPKMPI;
                iVar1 = this_00.Count;
                index = (iVar1) + (-(1));
                var auStack_c0_01 = this_00[index];
                return auStack_c0_01.mWorldBoss_Grade.mWorldboss_grade;
            }
        }
        return -(1);
    }

    public void InitSV()
    {
        int iVar1;
        Transform pTVar2;
        UI_UPGridReuse pUVar5;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scroll View1/Grid");
        var pUVar3 = pTVar2.GetComponent<UI_UPGridReuse>();
        this.EHDAIDIPFEG = pUVar3;
        pUVar3.InitSlots<Slot>(this.InitSlot_Season);
        pUVar5 = this.EHDAIDIPFEG;
        iVar1 = this.FLLIHNPKMPI.Count;
        pUVar5.UpdateSlotDatas(iVar1);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scroll View2/Grid");
        pUVar3 = pTVar2.GetComponent<UI_UPGridReuse>();
        this.ELNGPPKHMEE = pUVar3;
        pUVar3.InitSlots<Slot>(this.InitSlot_Boss);
        pUVar5 = this.ELNGPPKHMEE;
        iVar1 = this.FLLIHNPKMPI.Count;
        pUVar5.UpdateSlotDatas(iVar1);
        return;
    }

    public void InitTabs()
    {
        Transform pTVar1;
        Transform pTVar2;
        TableManager pTVar4;
        string pSVar5;
        UILabel pUVar6;

        pTVar1 = this.transform;
        pTVar2 = pTVar1.Find("Group_Tab/UI_WorldBoss_RewardPopup_Btn_Tab4");
        var pUVar3 = pTVar2.GetComponent<UIToggle>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("worldboss011");
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Checkmark/Label");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pUVar6.text = pSVar5;
        pTVar2 = pUVar3.transform;
        pTVar2 = pTVar2.Find("Background/Label");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pUVar6.text = pSVar5;
        pTVar1 = pTVar1.Find("Group_Tab/UI_WorldBoss_RewardPopup_Btn_Tab5");
        pUVar3 = pTVar1.GetComponent<UIToggle>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("worldboss012");
        pTVar1 = pUVar3.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pUVar6.text = pSVar5;
        pTVar1 = pUVar3.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pUVar6.text = pSVar5;
        return;
    }

    public void InitSlot_Boss(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        int iVar1;
        Slot this_00;
        int index;
        List<Data> this_01 = null;

        iVar1 = this.FLLIHNPKMPI.Count;
        if (((iVar1) == ((FGNBLEPEEJI) + (1))))
        {
            index = FGNBLEPEEJI - 1;
            if (-1 < index)
            {
                this_01 = this.FLLIHNPKMPI;
            }
        }
        else
        {
            this_01 = this.FLLIHNPKMPI;
            index = FGNBLEPEEJI;
        }
        var auStack_98_00 = this_01[index];
        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        var auStack_98 = this.FLLIHNPKMPI[FGNBLEPEEJI];
        var UStack_d0 = this.FLLIHNPKMPI[FGNBLEPEEJI];
        var UStack_108 = this.FLLIHNPKMPI[FGNBLEPEEJI];
        if ((this_00) != (null))
        {
            var auStack_140 = auStack_98;
            this_00.SetData(auStack_140, auStack_98_00.mWorldBoss_Grade.mGrade_score, UStack_d0.mWorldBoss_Grade.mGrade_reward_boss, (iVar1) == ((FGNBLEPEEJI) + (1)), (UStack_108.mWorldBoss_Grade.mWorldboss_grade) == (this.IMKGEELPHOM));
            return;
        }
    }

    public void InitSlot_Season(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        int iVar1;
        Slot this_00;
        int index;
        List<Data> this_01 = null;

        iVar1 = this.FLLIHNPKMPI.Count;
        if (((iVar1) == ((FGNBLEPEEJI) + (1))))
        {
            index = FGNBLEPEEJI - 1;
            if (-1 < index)
            {
                this_01 = this.FLLIHNPKMPI;
            }
        }
        else
        {
            this_01 = this.FLLIHNPKMPI;
            index = FGNBLEPEEJI;
        }
        var auStack_98_00 = this_01[index];
        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        var auStack_98 = this.FLLIHNPKMPI[FGNBLEPEEJI];
        var UStack_d0 = this.FLLIHNPKMPI[FGNBLEPEEJI];
        var UStack_108 = this.FLLIHNPKMPI[FGNBLEPEEJI];
        this_00.SetData(auStack_98, auStack_98_00.mWorldBoss_Grade.mGrade_score_season, UStack_d0.mWorldBoss_Grade.mGrade_reward_season, (iVar1) == ((FGNBLEPEEJI) + (1)), (UStack_108.mWorldBoss_Grade.mWorldboss_grade) == (this.HJIEFKOBAIM));
        return;
    }
}