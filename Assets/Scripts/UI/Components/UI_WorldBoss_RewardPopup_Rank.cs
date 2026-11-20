using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_WorldBoss_RewardPopup_Rank : MonoBehaviour
{
    private List<GameDefine.WorldBoss_Rank> HHKMPDFEDAG;
    private UI_UPGridReuse EHDAIDIPFEG;
    private UI_UPGridReuse ELNGPPKHMEE;

    public class Slot : MonoBehaviour
    {
        private UISprite KHMNBGHIMDF;
        private GameObject DBELBNOOMHL;
        private GameObject NCPPLFLOLCD;
        private GameObject JBJKADDMJNB;
        private UILabel DNFOBNHAIMN;
        private UILabel IGIEEGGEKKC;
        private GameObject MIOIHHNIKGN;
        private UILabel OMOINFKGDDP;
        private UILabel JEGCECCLMCP;
        private UITable PJGPGKGANJO;
        private Reward[] HHKMPDFEDAG;
        private GameObject FOMKINBGLEA;

        public struct Reward
        {
            public GameObject mGoThis;
            public UI_PortraitInfo_Item mReward_item;
        }

        public void Awake()
        {
            UISprite pUVar1;
            Transform pTVar2;
            UILabel pUVar3;
            GameObject pGVar4;
            string n;
            UI_PortraitInfo_Item pUVar7;
            int uVar8;
            Reward[] pUVar9;
            int uStack_64;

            pUVar1 = this.GetComponent<UISprite>();
            this.KHMNBGHIMDF = pUVar1;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Grade/Group_Rank/Label_No_L");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.DNFOBNHAIMN = pUVar3;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Grade/Group_Rank/Label_Rank_L");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.IGIEEGGEKKC = pUVar3;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Grade/Group_Rank/~");
            pGVar4 = pTVar2.gameObject;
            this.MIOIHHNIKGN = pGVar4;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Grade/Group_Rank/Label_No_R");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.OMOINFKGDDP = pUVar3;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Grade/Group_Rank/Label_Rank_R");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.JEGCECCLMCP = pUVar3;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Grade/Group_Rank");
            var pUVar5 = pTVar2.GetComponent<UITable>();
            this.PJGPGKGANJO = pUVar5;
            uVar8 = 0;
            while (true)
            {
                if ((this.HHKMPDFEDAG.Length) <= (uVar8))
                {
                    pTVar2 = this.transform;
                    pTVar2 = pTVar2.Find("Grade/Icon1");
                    pGVar4 = pTVar2.gameObject;
                    this.DBELBNOOMHL = pGVar4;
                    UtilityClass.SetActiveSafe(pGVar4, false);
                    pTVar2 = this.transform;
                    pTVar2 = pTVar2.Find("Grade/Icon2");
                    pGVar4 = pTVar2.gameObject;
                    this.NCPPLFLOLCD = pGVar4;
                    UtilityClass.SetActiveSafe(pGVar4, false);
                    pTVar2 = this.transform;
                    pTVar2 = pTVar2.Find("Grade/Icon3");
                    pGVar4 = pTVar2.gameObject;
                    this.JBJKADDMJNB = pGVar4;
                    UtilityClass.SetActiveSafe(pGVar4, false);
                    pTVar2 = this.transform;
                    pTVar2 = pTVar2.Find("Me");
                    pGVar4 = pTVar2.gameObject;
                    this.FOMKINBGLEA = pGVar4;
                    return;
                }
                pUVar9 = this.HHKMPDFEDAG;
                pTVar2 = this.transform;
                uStack_64 = uVar8;
                n = UtilityClass.StrFormat("Group_Reward/Reward{0}", uStack_64);
                pTVar2 = pTVar2.Find(n);
                pGVar4 = pTVar2.gameObject;
                pUVar9[uVar8].mGoThis = pGVar4;
                pUVar9 = this.HHKMPDFEDAG;
                pGVar4 = pUVar9[uVar8].mGoThis;
                pTVar2 = pGVar4.transform;
                if ((pTVar2) == (null))
                {
                    break;
                }
                pTVar2 = pTVar2.Find("Item");
                pGVar4 = pTVar2.gameObject;
                pUVar7 = pGVar4.AddComponent<UI_PortraitInfo_Item>();
                pUVar9[uVar8].mReward_item = pUVar7;
                pUVar9 = this.HHKMPDFEDAG;
                pUVar7 = pUVar9[uVar8].mReward_item;
                pUVar7.Init();
                uVar8 = (uVar8) + (1);
            }
        }

        public Slot()
        {
            Reward[] pUVar1;

            pUVar1 = new Reward[2];
            this.HHKMPDFEDAG = pUVar1;
            return;
        }

        public void SetData(WorldBoss_Rank IOKMIBCLKEP, bool FKMFLMJOHCF, int HOONNELGBPK, int PACMOKCCOLI)
        {
            string ppSVar1;
            int iVar2;
            GameObject BGPFPBHEKJL;
            UI_PortraitInfo_Item this_00;
            Reward[] pUVar4;
            int uVar5;
            UISprite this_02;
            WorldBoss_Rank GStack_b0;
            WorldBoss_Rank GStack_80;

            this_02 = this.KHMNBGHIMDF;
            iVar2 = IOKMIBCLKEP.mMin_rank;
            ppSVar1 = "ui_pvp_reward_bar03";
            if ((iVar2) != (1))
            {
                ppSVar1 = "ui_list_box_01";
            }
            this_02.spriteName = ppSVar1;
            GStack_80.mRank_reward_season_2 = IOKMIBCLKEP.mRank_reward_season_2;
            GStack_80.mRank_reward_season = IOKMIBCLKEP.mRank_reward_season;
            GStack_80.mRank_reward_boss_2 = IOKMIBCLKEP.mRank_reward_boss_2;
            GStack_80.mMax_rank_percent = IOKMIBCLKEP.mMax_rank_percent;
            GStack_80.mRank_reward_boss = IOKMIBCLKEP.mRank_reward_boss;
            GStack_80.mMax_rank = IOKMIBCLKEP.mMax_rank;
            GStack_80.mMin_rank_percent = IOKMIBCLKEP.mMin_rank_percent;
            GStack_80.mId = IOKMIBCLKEP.mId;
            GStack_80.mMin_rank = IOKMIBCLKEP.mMin_rank;
            this.SetGradeIcon(GStack_80);
            GStack_b0.mRank_reward_season_2 = IOKMIBCLKEP.mRank_reward_season_2;
            GStack_b0.mRank_reward_season = IOKMIBCLKEP.mRank_reward_season;
            GStack_b0.mRank_reward_boss_2 = IOKMIBCLKEP.mRank_reward_boss_2;
            GStack_b0.mMax_rank_percent = IOKMIBCLKEP.mMax_rank_percent;
            GStack_b0.mRank_reward_boss = IOKMIBCLKEP.mRank_reward_boss;
            GStack_b0.mMax_rank = IOKMIBCLKEP.mMax_rank;
            GStack_b0.mMin_rank_percent = IOKMIBCLKEP.mMin_rank_percent;
            GStack_b0.mId = IOKMIBCLKEP.mId;
            GStack_b0.mMin_rank = IOKMIBCLKEP.mMin_rank;
            this.SetRank(GStack_b0);
            var this_01 = this.FOMKINBGLEA;
            UtilityClass.SetActiveSafe(this_01, FKMFLMJOHCF);
            uVar5 = 0;
            while (true)
            {
                pUVar4 = this.HHKMPDFEDAG;
                if ((pUVar4.Length) <= (uVar5))
                {
                    this.SetReward(HOONNELGBPK, pUVar4[0]);
                    pUVar4 = this.HHKMPDFEDAG;
                    this.SetReward(PACMOKCCOLI, pUVar4[1]);
                    return;
                }
                BGPFPBHEKJL = pUVar4[uVar5].mGoThis;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                pUVar4 = this.HHKMPDFEDAG;
                this_00 = pUVar4[uVar5].mReward_item;
                if ((this_00) == (null))
                {
                    break;
                }
                this_01 = this_00.gameObject;
                UtilityClass.SetActiveSafe(this_01, false);
                uVar5 = (uVar5) + (1);
            }
        }

        public void SetGradeIcon(WorldBoss_Rank ACALMAAJPFH)
        {
            int iVar1;
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.DBELBNOOMHL;
            iVar1 = ACALMAAJPFH.mMin_rank;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) == (1));
            UtilityClass.SetActiveSafe(this.NCPPLFLOLCD, (ACALMAAJPFH.mMin_rank) == (2));
            UtilityClass.SetActiveSafe(this.JBJKADDMJNB, (ACALMAAJPFH.mMin_rank) == (3));
            return;
        }

        public void SetRank(WorldBoss_Rank PGOLDJJCLBL)
        {
            int iVar1;
            int iVar2;
            GameObject pGVar4;
            TableManager pTVar5;
            string pSVar6;
            UITable pUVar8;
            int piVar9;
            UILabel pUVar10;
            int iStack_48;
            int iStack_44;

            piVar9 = PGOLDJJCLBL.mMin_rank;
            iVar2 = piVar9;
            if ((iVar2) < (1))
            {
                if (((iVar2) != (0)) || ((PGOLDJJCLBL.mMax_rank) != (0)))
                {
                    pUVar8 = this.PJGPGKGANJO;
                    pUVar8.Reposition();
                    return;
                }
                pGVar4 = this.IGIEEGGEKKC.gameObject;
                pGVar4.SetActive(true);
                pGVar4 = this.DNFOBNHAIMN.gameObject;
                pGVar4.SetActive(true);
                this.MIOIHHNIKGN.SetActive(false);
                pGVar4 = this.JEGCECCLMCP.gameObject;
                pGVar4.SetActive(false);
                pGVar4 = this.OMOINFKGDDP.gameObject;
                pGVar4.SetActive(false);
                pUVar10 = this.IGIEEGGEKKC;
                pTVar5 = TableManager.Instance;
                pSVar6 = pTVar5.GetDescription("worldboss030");
                pUVar10.text = pSVar6;
                pUVar10 = this.DNFOBNHAIMN;
                pTVar5 = TableManager.Instance;
                pSVar6 = pTVar5.GetDescription("worldboss032");
                iStack_44 = PGOLDJJCLBL.mMin_rank_percent;
                iStack_48 = PGOLDJJCLBL.mMax_rank_percent;
                pSVar6 = UtilityClass.StrFormat_1(pSVar6, iStack_44, iStack_48);
            }
            else
            {
                iVar1 = PGOLDJJCLBL.mMax_rank;
                if ((iVar1) < (1))
                {
                    if ((PGOLDJJCLBL.mMax_rank) != (0))
                    {
                        pUVar8 = this.PJGPGKGANJO;
                        pUVar8.Reposition();
                        return;
                    }
                    pGVar4 = this.IGIEEGGEKKC.gameObject;
                    pGVar4.SetActive(true);
                    pGVar4 = this.DNFOBNHAIMN.gameObject;
                    pGVar4.SetActive(true);
                    this.MIOIHHNIKGN.SetActive(true);
                    pGVar4 = this.JEGCECCLMCP.gameObject;
                    pGVar4.SetActive(true);
                    pGVar4 = this.OMOINFKGDDP.gameObject;
                    pGVar4.SetActive(true);
                    pUVar10 = this.IGIEEGGEKKC;
                    pTVar5 = TableManager.Instance;
                    pSVar6 = pTVar5.GetDescription("rankgame_0051");
                    pUVar10.text = pSVar6;
                    pUVar10 = this.DNFOBNHAIMN;
                    pSVar6 = Inlined.FUN_024e61d4(piVar9);
                    pUVar10.text = pSVar6;
                    pUVar10 = this.JEGCECCLMCP;
                    pTVar5 = TableManager.Instance;
                    pSVar6 = pTVar5.GetDescription("worldboss030");
                    pUVar10.text = pSVar6;
                    pUVar10 = this.OMOINFKGDDP;
                    pTVar5 = TableManager.Instance;
                    pSVar6 = pTVar5.GetDescription("worldboss031");
                    iStack_44 = PGOLDJJCLBL.mMax_rank_percent;
                    pSVar6 = UtilityClass.StrFormat(pSVar6, iStack_44);
                }
                else
                {
                    pGVar4 = this.IGIEEGGEKKC.gameObject;
                    pGVar4.SetActive(true);
                    pGVar4 = this.DNFOBNHAIMN.gameObject;
                    pGVar4.SetActive(true);
                    this.MIOIHHNIKGN.SetActive(false);
                    pGVar4 = this.JEGCECCLMCP.gameObject;
                    pGVar4.SetActive(false);
                    pGVar4 = this.OMOINFKGDDP.gameObject;
                    pGVar4.SetActive(false);
                    pUVar10 = this.IGIEEGGEKKC;
                    if ((iVar2) != (iVar1))
                    {
                        pTVar5 = TableManager.Instance;
                        pSVar6 = pTVar5.GetDescription("rankgame_0051");
                        pUVar10.text = pSVar6;
                        pUVar10 = this.DNFOBNHAIMN;
                        iStack_44 = PGOLDJJCLBL.mMin_rank;
                        iStack_48 = PGOLDJJCLBL.mMax_rank;
                        pSVar6 = "{0} ~ {1}";
                        pSVar6 = UtilityClass.StrFormat_1(pSVar6, iStack_44, iStack_48);
                    }
                    pTVar5 = TableManager.Instance;
                    pSVar6 = pTVar5.GetDescription("rankgame_0051");
                    pUVar10.text = pSVar6;
                    pUVar10 = this.DNFOBNHAIMN;
                    pSVar6 = Inlined.FUN_024e61d4(piVar9);
                }
            }
            pUVar10.text = pSVar6;
            pUVar8 = this.PJGPGKGANJO;
            pUVar8.Reposition();
            return;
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
                        var GStack_c8_01 = pTVar3.GetItemInfo(GStack_78.mRewardID);
                        var aGStack_118_00 = GStack_c8_01;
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

    public struct Rank
    {
        public int mMin;
        public int mMax;
    }

    public void Init()
    {
        List<WorldBoss_Rank> pLVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;

        pLVar1 = this.GetDatas();
        this.HHKMPDFEDAG = pLVar1;
        this.InitSV();
        this.InitTabs();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Text_Info/Text01");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("worldboss036");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Text_Info/Text02");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("dungeon_popup_txt_09");
        pUVar3.text = pSVar5;
        return;
    }

    public List<WorldBoss_Rank> GetDatas()
    {
        TableManager this_00;
        List<WorldBoss_Rank> this_01;

        this_00 = TableManager.Instance;
        this_01 = this_00.GetWorldBoss_Rank();
        this_01.Sort((WorldBoss_Rank LGEHBDIOBEC, WorldBoss_Rank GNLEADMOMJK) =>
        {
            int iVar1;
            iVar1 = Inlined.FUN_024e6118(LGEHBDIOBEC.mId, GNLEADMOMJK.mId);
            return iVar1;
        });
        return this_01;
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
        iVar1 = this.HHKMPDFEDAG.Count;
        pUVar5.UpdateSlotDatas(iVar1);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scroll View2/Grid");
        pUVar3 = pTVar2.GetComponent<UI_UPGridReuse>();
        this.ELNGPPKHMEE = pUVar3;
        pUVar3.InitSlots<Slot>(this.InitSlot_Boss);
        pUVar5 = this.ELNGPPKHMEE;
        iVar1 = this.HHKMPDFEDAG.Count;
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
        pTVar2 = pTVar1.Find("Group_Tab/UI_WorldBoss_RewardPopup_Btn_Tab6");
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
        pTVar1 = pTVar1.Find("Group_Tab/UI_WorldBoss_RewardPopup_Btn_Tab7");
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
        bool FKMFLMJOHCF;
        Slot this_00;
        WorldBoss_Rank GStack_150;
        WorldBoss_Rank GStack_120;
        WorldBoss_Rank GStack_f8;
        WorldBoss_Rank GStack_d0;
        WorldBoss_Rank GStack_a0;
        WorldBoss_Rank GStack_78;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        GStack_78 = this.HHKMPDFEDAG[FGNBLEPEEJI];
        var this_01 = this.HHKMPDFEDAG;
        GStack_a0 = this_01[FGNBLEPEEJI];
        GStack_d0.mRank_reward_season_2 = GStack_a0.mRank_reward_season_2;
        GStack_d0.mMax_rank = GStack_a0.mMax_rank;
        GStack_d0.mMin_rank_percent = GStack_a0.mMin_rank_percent;
        GStack_d0.mId = GStack_a0.mId;
        GStack_d0.mMin_rank = GStack_a0.mMin_rank;
        GStack_d0.mRank_reward_season = GStack_a0.mRank_reward_season;
        GStack_d0.mRank_reward_boss_2 = GStack_a0.mRank_reward_boss_2;
        GStack_d0.mMax_rank_percent = GStack_a0.mMax_rank_percent;
        GStack_d0.mRank_reward_boss = GStack_a0.mRank_reward_boss;
        FKMFLMJOHCF = this.IsMyPosition_Boss(GStack_d0);
        GStack_f8 = this.HHKMPDFEDAG[FGNBLEPEEJI];
        GStack_120 = this.HHKMPDFEDAG[FGNBLEPEEJI];
        GStack_150.mRank_reward_season_2 = GStack_78.mRank_reward_season_2;
        GStack_150.mMax_rank = GStack_78.mMax_rank;
        GStack_150.mMin_rank_percent = GStack_78.mMin_rank_percent;
        GStack_150.mId = GStack_78.mId;
        GStack_150.mMin_rank = GStack_78.mMin_rank;
        GStack_150.mRank_reward_season = GStack_78.mRank_reward_season;
        GStack_150.mRank_reward_boss_2 = GStack_78.mRank_reward_boss_2;
        GStack_150.mMax_rank_percent = GStack_78.mMax_rank_percent;
        GStack_150.mRank_reward_boss = GStack_78.mRank_reward_boss;
        this_00.SetData(GStack_150, FKMFLMJOHCF, GStack_f8.mRank_reward_boss_2, GStack_120.mRank_reward_boss);
        return;
    }

    public void InitSlot_Season(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        bool FKMFLMJOHCF;
        Slot this_00;
        WorldBoss_Rank GStack_150;
        WorldBoss_Rank GStack_120;
        WorldBoss_Rank GStack_f8;
        WorldBoss_Rank GStack_d0;
        WorldBoss_Rank GStack_a0;
        WorldBoss_Rank GStack_78;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        GStack_78 = this.HHKMPDFEDAG[FGNBLEPEEJI];
        var this_01 = this.HHKMPDFEDAG;
        GStack_a0 = this_01[FGNBLEPEEJI];
        GStack_d0.mRank_reward_season_2 = GStack_a0.mRank_reward_season_2;
        GStack_d0.mMax_rank = GStack_a0.mMax_rank;
        GStack_d0.mMin_rank_percent = GStack_a0.mMin_rank_percent;
        GStack_d0.mId = GStack_a0.mId;
        GStack_d0.mMin_rank = GStack_a0.mMin_rank;
        GStack_d0.mRank_reward_season = GStack_a0.mRank_reward_season;
        GStack_d0.mRank_reward_boss_2 = GStack_a0.mRank_reward_boss_2;
        GStack_d0.mMax_rank_percent = GStack_a0.mMax_rank_percent;
        GStack_d0.mRank_reward_boss = GStack_a0.mRank_reward_boss;
        FKMFLMJOHCF = this.IsMyPosition_Season(GStack_d0);
        GStack_f8 = this.HHKMPDFEDAG[FGNBLEPEEJI];
        GStack_120 = this.HHKMPDFEDAG[FGNBLEPEEJI];
        GStack_150.mRank_reward_season_2 = GStack_78.mRank_reward_season_2;
        GStack_150.mMax_rank = GStack_78.mMax_rank;
        GStack_150.mMin_rank_percent = GStack_78.mMin_rank_percent;
        GStack_150.mId = GStack_78.mId;
        GStack_150.mMin_rank = GStack_78.mMin_rank;
        GStack_150.mRank_reward_season = GStack_78.mRank_reward_season;
        GStack_150.mRank_reward_boss_2 = GStack_78.mRank_reward_boss_2;
        GStack_150.mMax_rank_percent = GStack_78.mMax_rank_percent;
        GStack_150.mRank_reward_boss = GStack_78.mRank_reward_boss;
        this_00.SetData(GStack_150, FKMFLMJOHCF, GStack_f8.mRank_reward_season_2, GStack_120.mRank_reward_season);
        return;
    }

    public bool IsMyPosition_Boss(WorldBoss_Rank IOKMIBCLKEP)
    {
        int iVar1;
        WorldBossManager pWVar2;
        WorldBossManager.WorldBossMain WStack_b0;

        pWVar2 = WorldBossManager.Instance;
        if ((pWVar2) != (null))
        {
            WStack_b0 = pWVar2.mWorldBossMain;
            if ((WStack_b0.mSeason_info.mOpen_day) < (7))
            {
                iVar1 = IOKMIBCLKEP.mId;
                pWVar2 = WorldBossManager.Instance;
                WStack_b0 = pWVar2.mWorldBossMain;
                if ((iVar1) == (WStack_b0.mRank_id))
                {
                    return true;
                }
            }
        }
        return false;
    }

    public bool IsMyPosition_Season(WorldBoss_Rank IOKMIBCLKEP)
    {
        int iVar1;
        WorldBossManager pWVar2;
        WorldBossManager.WorldBossMain WStack_b0;

        pWVar2 = WorldBossManager.Instance;
        if ((pWVar2) != (null))
        {
            WStack_b0 = pWVar2.mWorldBossMain;
            if ((WStack_b0.mSeason_info.mOpen_day) == (7))
            {
                iVar1 = IOKMIBCLKEP.mId;
                pWVar2 = WorldBossManager.Instance;
                WStack_b0 = pWVar2.mWorldBossMain;
                if ((iVar1) == (WStack_b0.mRank_id))
                {
                    return true;
                }
            }
        }
        return false;
    }
}