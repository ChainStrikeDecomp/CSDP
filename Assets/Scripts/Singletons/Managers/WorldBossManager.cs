using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class WorldBossManager : MonoSingletonT<WorldBossManager>
{
    private WorldBossMain _JDFAPLAJGEA_k__BackingField;
    public string mDungeon_unique_key;
    public int mBoss_best_damage;
    public Dictionary<string, object> mDicWorldBossMainRecv;
    public bool mVisit;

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


    internal void SetSlotImage(Vector2 AOBHAHKJLNJ, UISprite DPFHDENNANA, UISprite LANCPEDDNNO, UISprite LHJCGIFPEEC)
    {
        throw new NotImplementedException();
    }

    public WorldBossManager()
    {
        this.mDungeon_unique_key = "";
    }
}