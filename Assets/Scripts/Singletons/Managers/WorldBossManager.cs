using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;
using static WorldBossManager.WorldBossMain.My_Info;
using static WorldBossManager.WorldBossMain.Season_Result;

public class WorldBossManager : MonoSingletonT<WorldBossManager>
{
    private WorldBossMain _JDFAPLAJGEA_k__BackingField;
    public string mDungeon_unique_key;
    public int mBoss_best_damage;
    public Dictionary<string, object> mDicWorldBossMainRecv;
    public bool mVisit;

    public WorldBossMain mWorldBossMain { get => _JDFAPLAJGEA_k__BackingField; }

    public enum eSTATE
    {
        CLOSING = -1,
        SEASON_PRE = 0,
        SEASON = 1,
        SEASON_POST = 2
    }

    public struct WorldBossMain
    {
        public Season_Info mSeason_info;
        public My_Info mMy_info;
        public int mRank_id;
        public Season_Result mSeason_result;

        public struct Season_Info
        {
            public int mSeason;
            public int mStart_time;
            public int mEnd_time;
            public List<int> mBoss_id;
            public int mOpen_day;
            public eSTATE mCurrent_step;
            public int mNext_step_time;
        }

        public struct My_Info
        {
            public int mEnergy_of_dimension;
            public Season_Record mSeason_record;
            public List<Boss_Record> mBoss_record;

            public struct Season_Record
            {
                public long mSeason_damage;
                public int mRank;
            }

            public struct Boss_Record
            {
                public int mBoss_id;
                public long mBest_damage;
                public int mRank;
            }
        }

        public struct Season_Result
        {
            public List<GameDefine.RewardItemObj> mTotal_reward;
            public Season_Reward mSeason_reward;
            public Season_Rank mSeason_rank;
            public List<Boss_Rank> mBoss_rank_list;

            public struct Season_Reward
            {
                public List<GameDefine.RewardItemObj> mRank;
                public List<GameDefine.RewardItemObj> mGrade;
            }

            public struct Season_Rank
            {
                public int mSeason;
                public int mUser_id;
                public int mSeason_damage;
                public int mRank;
            }

            public struct Boss_Rank
            {
                public int mSeason;
                public int mBoss_id;
                public int mUser_id;
                public int mBest_damage;
                public int mRank;
                public int mCalculate_damage;
                public int mCalculate_rank;
            }
        }
    }

    public void Awake()
    {
        GameObject target;
        target = this.gameObject;
        DontDestroyOnLoad(target);
        return;
    }

    public bool IsWorldBossChapter()
    {
        GameInfo this_00;
        ChapterStr GStack_a8;

        this_00 = GameInfo.Instance;
        GStack_a8 = this_00.CurrentChapter;
        return (GStack_a8.mType) == ChapterType.World_Boss;
    }


    public void SetSlotImage(Vector2 AOBHAHKJLNJ, UISprite DPFHDENNANA, UISprite LANCPEDDNNO, UISprite LHJCGIFPEEC)
    {
        ECHAR_ATTACK_RANGE_TYPE GVar2;
        UPResourceManager pUVar3;
        UIAtlas pUVar4;
        UISprite this_00;
        string ppSVar6;

        pUVar3 = UPResourceManager.Instance;
        pUVar4 = pUVar3.LoadComponentLimit<UIAtlas>("UI/Atlas/atlas_battleready_02_A", 1, null);
        DPFHDENNANA.atlas = pUVar4;
        pUVar3 = UPResourceManager.Instance;
        pUVar4 = pUVar3.LoadComponentLimit<UIAtlas>("UI/Atlas/atlas_battleready_02_A", 1, null);
        this_00 = LANCPEDDNNO;
        LANCPEDDNNO.atlas = pUVar4;
        GVar2 = this.GetRangeType(AOBHAHKJLNJ);
        switch (GVar2)
        {
            case ECHAR_ATTACK_RANGE_TYPE.ROOK:
                DPFHDENNANA.spriteName = "ui_re_portrait_empty_rook";
                LANCPEDDNNO.spriteName = "ui_re_portrait_empty_rook";
                ppSVar6 = "ui_re_settingpoint_rook";
                break;
            case ECHAR_ATTACK_RANGE_TYPE.BISHOP:
                DPFHDENNANA.spriteName = "ui_re_portrait_empty_bishop";
                LANCPEDDNNO.spriteName = "ui_re_portrait_empty_bishop";
                ppSVar6 = "ui_re_settingpoint_bishop";
                break;
            case ECHAR_ATTACK_RANGE_TYPE.KING:
                DPFHDENNANA.spriteName = "ui_re_portrait_empty_king";
                LANCPEDDNNO.spriteName = "ui_re_portrait_empty_king";
                ppSVar6 = "ui_re_settingpoint_king";
                break;
            case ECHAR_ATTACK_RANGE_TYPE.KNIGHT:
                DPFHDENNANA.spriteName = "ui_re_portrait_empty_knight";
                LANCPEDDNNO.spriteName = "ui_re_portrait_empty_knight";
                ppSVar6 = "ui_re_settingpoint_knight";
                break;
            case ECHAR_ATTACK_RANGE_TYPE.QUEEN:
                DPFHDENNANA.spriteName = "ui_re_portrait_empty_queen";
                LANCPEDDNNO.spriteName = "ui_re_portrait_empty_queen";
                ppSVar6 = "ui_re_settingpoint_queen";
                break;
            default:
                return;
        }
        LHJCGIFPEEC.spriteName = ppSVar6;
        return;
    }


    public WorldBossManager()
    {
        this.mDungeon_unique_key = "";
    }

    public void ParseWorldBossMain(Dictionary<string, object> KPKFOPLHEJN)
    {
        bool bVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        Dictionary<string, object> pDVar11;
        object pUVar12;
        List<object> pLVar13;
        List<int> this_00;
        List<Boss_Record> this_01;
        List<Boss_Rank> this_03;
        Dictionary<string, object> pDVar14;
        long iVar15;
        List<object> pLVar16;
        int iVar18;
        long iStack_d0;
        int iStack_d4;

        List<RewardItemObj> grade = null;
        List<RewardItemObj> rank = null;
        List<RewardItemObj> total = null;
        Season_Rank seasonRank = new();

        this_03 = null;
        pDVar11 = KPKFOPLHEJN["season_info"] as Dictionary<string, object>;
        pUVar12 = pDVar11["season"];
        iVar3 = Convert.ToInt32(pUVar12);
        pUVar12 = pDVar11["start_time"];
        iVar4 = Convert.ToInt32(pUVar12);
        pUVar12 = pDVar11["end_time"];
        iVar5 = Convert.ToInt32(pUVar12);
        pLVar13 = pDVar11["boss_id"] as List<object>;
        this_00 = new();
        iVar18 = 0;
        while (true)
        {
            iVar6 = pLVar13.Count;
            if ((iVar6) <= (iVar18))
            {
                break;
            }
            var value = pLVar13[iVar18];
            iVar6 = Convert.ToInt32(value);
            this_00.Add(iVar6);
            iVar18 = (iVar18) + (1);
        }
        this_00.Sort((int LGMPNDOONNL, int OAFDACCHLCL) =>
        {
            int iVar1;
            int iStack_14;

            iStack_14 = LGMPNDOONNL;
            iVar1 = Inlined.FUN_024e6118(iStack_14, OAFDACCHLCL);
            return iVar1;
        });
        pUVar12 = pDVar11["open_day"];
        iVar6 = Convert.ToInt32(pUVar12);
        pUVar12 = pDVar11["current_step"];
        iVar7 = Convert.ToInt32(pUVar12);
        pUVar12 = pDVar11["next_step_time"];
        iVar8 = Convert.ToInt32(pUVar12);
        pDVar11 = KPKFOPLHEJN["my_info"] as Dictionary<string, object>;
        this_01 = new();
        iStack_d0 = 0;
        iStack_d4 = 0;
        if ((pDVar11) != (null))
        {
            pDVar14 = pDVar11["season_record"] as Dictionary<string, object>;
            pUVar12 = pDVar14["season_damage"];
            iStack_d0 = Convert.ToInt64(pUVar12);
            pUVar12 = pDVar14["rank"];
            iStack_d4 = Convert.ToInt32(pUVar12);
            pLVar13 = pDVar11["boss_record"] as List<object>;
            iVar18 = 0;
            while (true)
            {
                iVar10 = pLVar13.Count;
                if ((iVar10) <= (iVar18))
                {
                    break;
                }
                pDVar11 = pLVar13[iVar18] as Dictionary<string, object>;
                pUVar12 = pDVar11["boss_id"];
                iVar10 = Convert.ToInt32(pUVar12);
                pUVar12 = pDVar11["best_damage"];
                iVar15 = Convert.ToInt64(pUVar12);
                pUVar12 = pDVar11["rank"];
                iVar9 = Convert.ToInt32(pUVar12);
                var auStack_80 = new Boss_Record()
                {
                    mBest_damage = iVar15,
                    mBoss_id = iVar10,
                    mRank = iVar9
                };
                this_01.Add(auStack_80);
                iVar18 = (iVar18) + (1);
            }
        }
        pUVar12 = KPKFOPLHEJN["rank_id"];
        iVar10 = Convert.ToInt32(pUVar12);
        bVar2 = KPKFOPLHEJN.ContainsKey("season_result");
        if (bVar2)
        {
            pUVar12 = KPKFOPLHEJN["season_result"];
            if ((pUVar12) != (null))
            {
                pDVar11 = KPKFOPLHEJN["season_result"] as Dictionary<string, object>;
                if ((pDVar11) != (null))
                {
                    pLVar16 = pDVar11["total_reward"] as List<object>;
                    total = ServerObjectParser.ParseRewardItemObjList(pLVar16);
                    pDVar14 = pDVar11["season_reward"] as Dictionary<string, object>;
                    if ((pDVar14) != (null))
                    {
                        pLVar16 = pDVar14["rank"] as List<object>;
                        rank = ServerObjectParser.ParseRewardItemObjList(pLVar16);
                        pLVar16 = pDVar14["grade"] as List<object>;
                        grade = ServerObjectParser.ParseRewardItemObjList(pLVar16);
                        pDVar14 = pDVar11["season_rank"] as Dictionary<string, object>;
                        if ((pDVar14) != (null))
                        {
                            pUVar12 = pDVar14["season"];
                            seasonRank.mSeason = Convert.ToInt32(pUVar12);
                            pUVar12 = pDVar14["user_id"];
                            seasonRank.mUser_id = Convert.ToInt32(pUVar12);
                            pUVar12 = pDVar14["season_damage"];
                            seasonRank.mSeason_damage = Convert.ToInt32(pUVar12);
                            pUVar12 = pDVar14["rank"];
                            seasonRank.mRank = Convert.ToInt32(pUVar12);
                            var unaff_x20 = pDVar11["boss_rank_list"] as List<object>;

                            var this_02 = new List<Boss_Rank>();
                            var index = 0;
                            while (true)
                            {
                                var iVar8_00 = unaff_x20.Count;
                                if (iVar8_00 <= index)
                                {
                                    this_03 = this_02;
                                    break;
                                }
                                var this_04 = unaff_x20[index] as Dictionary<string, object>;
                                iVar8_00 = Convert.ToInt32(this_04["season"]);
                                var iVar2 = Convert.ToInt32(this_04["boss_id"]);
                                var iVar3_00 = Convert.ToInt32(this_04["user_id"]);
                                var iVar4_00 = Convert.ToInt32(this_04["best_damage"]);
                                var iVar5_00 = Convert.ToInt32(this_04["rank"]);
                                var iVar6_00 = Convert.ToInt32(this_04["calculate_damage"]);
                                var iVar7_00 = Convert.ToInt32(this_04["calculate_rank"]);

                                this_02.Add(new()
                                {
                                    mSeason = iVar8_00,
                                    mBoss_id = iVar2,
                                    mUser_id = iVar3_00,
                                    mBest_damage = iVar4_00,
                                    mRank = iVar5_00,
                                    mCalculate_damage = iVar6_00,
                                    mCalculate_rank = iVar7_00
                                });
                                index = index + 1;
                            }
                        }
                    }
                }
            }
        }
        this._JDFAPLAJGEA_k__BackingField = new();
        this._JDFAPLAJGEA_k__BackingField.mSeason_info = new();
        this._JDFAPLAJGEA_k__BackingField.mMy_info = new();
        this._JDFAPLAJGEA_k__BackingField.mMy_info.mSeason_record = new();
        this._JDFAPLAJGEA_k__BackingField.mSeason_result = new();
        this._JDFAPLAJGEA_k__BackingField.mSeason_result.mSeason_reward = new();
        this._JDFAPLAJGEA_k__BackingField.mSeason_result.mSeason_rank = new();

        this._JDFAPLAJGEA_k__BackingField.mSeason_info.mSeason = iVar3;
        this._JDFAPLAJGEA_k__BackingField.mSeason_info.mStart_time = iVar4;
        this._JDFAPLAJGEA_k__BackingField.mSeason_info.mEnd_time = iVar5;
        this._JDFAPLAJGEA_k__BackingField.mSeason_info.mBoss_id = this_00;
        this._JDFAPLAJGEA_k__BackingField.mSeason_info.mOpen_day = iVar6;
        this._JDFAPLAJGEA_k__BackingField.mSeason_info.mCurrent_step = (eSTATE)iVar7;
        this._JDFAPLAJGEA_k__BackingField.mSeason_info.mNext_step_time = iVar8;
        this._JDFAPLAJGEA_k__BackingField.mMy_info.mSeason_record.mSeason_damage = iStack_d0;
        this._JDFAPLAJGEA_k__BackingField.mMy_info.mSeason_record.mRank = iStack_d4;
        this._JDFAPLAJGEA_k__BackingField.mMy_info.mBoss_record = this_01;
        this._JDFAPLAJGEA_k__BackingField.mRank_id = iVar10;
        this._JDFAPLAJGEA_k__BackingField.mSeason_result.mTotal_reward = total;
        this._JDFAPLAJGEA_k__BackingField.mSeason_result.mSeason_reward.mRank = rank;
        this._JDFAPLAJGEA_k__BackingField.mSeason_result.mSeason_reward.mGrade = grade;
        this._JDFAPLAJGEA_k__BackingField.mSeason_result.mSeason_rank = seasonRank;
        this._JDFAPLAJGEA_k__BackingField.mSeason_result.mBoss_rank_list = this_03;
        return;
    }

    public bool IsValidPos(CharacterObj EANLOPNHBIE, Vector2 POPOPJDMDDO)
    {
        ECHAR_ATTACK_RANGE_TYPE GVar1;
        TableManager pTVar2;
        CharacterAttackRangeTableStr GStack_128;
        CharacterTableStr GStack_f8;

        pTVar2 = TableManager.Instance;
        GStack_f8 = pTVar2.GetCharacterTable(EANLOPNHBIE.mID);
        pTVar2 = TableManager.Instance;
        GStack_128 = pTVar2.GetAttackRangeTable(GStack_f8.mAttackRangeTableID);
        GVar1 = this.GetRangeType(POPOPJDMDDO);
        return GStack_128.mAttackRangeTypeEnum == GVar1;
    }

    public GameDefine.ECHAR_ATTACK_RANGE_TYPE GetRangeType(Vector2 AOBHAHKJLNJ)
    {
        bool bVar1;
        ECHAR_ATTACK_RANGE_TYPE GVar2;
        Vector2 VStack_18;

        VStack_18 = new(2.0f, 0.0f);
        bVar1 = AOBHAHKJLNJ == VStack_18;
        if (bVar1)
        {
            GVar2 = ECHAR_ATTACK_RANGE_TYPE.ROOK;
        }
        else
        {
            VStack_18 = new(0.0f, 2.0f);
            bVar1 = AOBHAHKJLNJ == VStack_18;
            if (bVar1)
            {
                GVar2 = ECHAR_ATTACK_RANGE_TYPE.BISHOP;
            }
            else
            {
                VStack_18 = new(4.0f, 2.0f);
                bVar1 = AOBHAHKJLNJ == VStack_18;
                if (bVar1)
                {
                    GVar2 = ECHAR_ATTACK_RANGE_TYPE.KING;
                }
                else
                {
                    VStack_18 = new(3.0f, 1.0f);
                    bVar1 = AOBHAHKJLNJ == VStack_18;
                    if (bVar1)
                    {
                        GVar2 = ECHAR_ATTACK_RANGE_TYPE.KNIGHT;
                    }
                    else
                    {
                        VStack_18 = new(1.0f, 1.0f);
                        bVar1 = AOBHAHKJLNJ == VStack_18;
                        GVar2 = ECHAR_ATTACK_RANGE_TYPE.QUEEN;
                        if (!(bVar1))
                        {
                            GVar2 = ECHAR_ATTACK_RANGE_TYPE.NONE;
                        }
                    }
                }
            }
        }
        return GVar2;
    }

    public void ShowNonvalidPos(ECHAR_ATTACK_RANGE_TYPE EODEHPPLFGM)
    {
        bool bVar2;
        TableManager this_00;
        string value;
        UIManager this_01;
        UI_Ready_Overlap this_02;
        string ppSVar3;

        value = string.Empty;
        switch (EODEHPPLFGM)
        {
            case ECHAR_ATTACK_RANGE_TYPE.ROOK:
                this_00 = TableManager.Instance;
                ppSVar3 = "worldboss_notice_03";
                break;
            case ECHAR_ATTACK_RANGE_TYPE.BISHOP:
                this_00 = TableManager.Instance;
                ppSVar3 = "worldboss_notice_01";
                break;
            case ECHAR_ATTACK_RANGE_TYPE.KING:
                this_00 = TableManager.Instance;
                ppSVar3 = "worldboss_notice_05";
                break;
            case ECHAR_ATTACK_RANGE_TYPE.KNIGHT:
                this_00 = TableManager.Instance;
                ppSVar3 = "worldboss_notice_04";
                break;
            case ECHAR_ATTACK_RANGE_TYPE.QUEEN:
                this_00 = TableManager.Instance;
                ppSVar3 = "worldboss_notice_02";
                break;
            default:
                goto LAB_01900cf0;
        }
        value = this_00.GetDescription(ppSVar3);
    LAB_01900cf0:
        bVar2 = string.IsNullOrEmpty(value);
        if (bVar2)
        {
            return;
        }
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Overlap) as UI_Ready_Overlap;
        this_02.Init(UI_Ready_Overlap.eMessageType.CUSTOM, value);
        return;
    }

    public bool IsOpened(int DAJBKOMHOFE)
    {
        int iVar1;
        bool bVar2;
        TableManager this_00;
        List<StageStr> this_01;
        DateTime d1;
        DateTime d2;
        List<int> this_02;
        double dVar3;
        StageStr local_138;
        TimeSpan local_38;

        this_02 = this._JDFAPLAJGEA_k__BackingField.mSeason_info.mBoss_id;
        this_00 = TableManager.Instance;
        this_01 = this_00.GetStageList(DAJBKOMHOFE);
        local_138 = this_01[0];
        bVar2 = this_02.Contains(local_138.mID);
        if ((bVar2) && ((this._JDFAPLAJGEA_k__BackingField.mSeason_info.mCurrent_step) == eSTATE.SEASON))
        {
            iVar1 = this._JDFAPLAJGEA_k__BackingField.mSeason_info.mNext_step_time;
            d1 = ServerTimeInfo.TempTimestampToDateTime(iVar1);
            d2 = ServerTimeInfo.GetServerCurrentTime(true);
            local_38 = d1 - d2;
            dVar3 = local_38.Ticks;
            bVar2 = (0.0) < (dVar3);
        }
        else
        {
            bVar2 = false;
        }
        return bVar2;
    }

    public bool IsEnoughGoods()
    {
        int iVar1;
        UserInfo this_00;
        UserGoodsObj pGVar2;

        iVar1 = UIUtilityClass.GetNeedTicket();
        this_00 = UserInfo.Instance;
        pGVar2 = this_00.Goods;
        return (iVar1) <= (pGVar2.mEnergyOfDimensionTotal);
    }

    public void ShowNonSeason()
    {
        CommonMessageBox this_00;
        TableManager this_01;
        string NIALLLEJJJA;

        this_00 = CommonMessageBox.Instance;
        this_01 = TableManager.Instance;
        NIALLLEJJJA = this_01.GetDescription("worldboss040");
        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void ShowNotEnoughPopup(Action NFGONMCHGAM)
    {
        TableManager pTVar1;
        string pSVar2;
        CommonMessageBox this_01;
        DungeonLimitTalbeStr GVar3;
        int iStack_94;
        InnerDungeonLimitTalbeStr GStack_90;
        GoodsStr GStack_78;
        
        var callback_ok = NFGONMCHGAM;
        pTVar1 = TableManager.Instance;
        GStack_78 = pTVar1.GetGoodsTable(EGAME_GOODS_TYPE.DIMENSION_ENERGY);
        pTVar1 = TableManager.Instance;
        GVar3 = pTVar1.GetDungeonLimitTable(140000);
        GStack_90 = GVar3.list[0];
        var price = GStack_90.price;
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription("dungeon_popup_txt_32");
        iStack_94 = GStack_78.mLimit;
        pSVar2 = UtilityClass.StrFormat_1(pSVar2, iStack_94, price);
        this_01 = CommonMessageBox.Instance;
        this_01.ShowYesNo(pSVar2, string.Empty, string.Empty, (UI_MessageBox.Action IHDIMAPMCNH) =>
        {
            int iVar1;
            UserInfo this_00;
            UserGoodsObj this_01;

            if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            iVar1 = price;
            this_00 = UserInfo.Instance;
            this_01 = this_00.Goods;
            if ((this_01.mElyonTotal) < (iVar1))
            {
                UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.ELYON, null, null);
                return;
            }
            this.SendBuyEnergyOfDimension(callback_ok);
            return;
        });
        return;
    }

    public void SendBuyEnergyOfDimension(Action CLMJEMIFADL)
    {
        NetworkManager this_01;
        GameInfo this_02;
        HttpData_BuyEnergyOfDimension this_03;
        StageStr GStack_138;
        
        var callback = CLMJEMIFADL;
        this_01 = NetworkManager.Instance;
        this_02 = GameInfo.Instance;
        GStack_138 = this_02.CurrentStage;
        this_03 = new(GStack_138.mID);
        this_01.SendPacket<HttpData_BuyEnergyOfDimension>(this_03, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            if ((callback) != (null))
            {
                callback.Invoke();
                return;
            }
            return;
        }, true);
        return;
    }

}