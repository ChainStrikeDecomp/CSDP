using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

public static class TCPDefine
{
    public const float CHAT_LOGINKEY_EXPIRED_TIME = 1800f;
    public const float CHAT_PING_TERM = 10f;
    public const int PINT_NUM_DUMMY = 239898743;

    public enum PACKET_ID
    {
        ERROR = 200,
        LOGIN_REQ = 1001,
        LOGIN_RES = 1002,
        PING_REQ = 1003,
        PING_RES = 1004,
        GROUP_CHANGE_REQ = 1005,
        GROUP_CHANGE_RES = 1006,
        USER_CHAT_REQ = 1007,
        USER_CHAT_RES = 1008,
        USER_CHAT_NOTIFY = 1010,
        SERVER_CHAT_NOTIFY = 1012,
        USER_CHAT_USER_LIST_REQ = 1015,
        USER_CHAT_USER_LIST_RES = 1016,
        LOGIN_V2_REQ = 1017,
        LOGIN_V2_RES = 1018,
        LANG_CODE_CHANGE_REQ = 1019,
        LANG_CODE_CHANGE_RES = 1020,
        GUILD_NUM_CHANGE_REQ = 1021,
        GUILD_NUM_CHANGE_RES = 1022,
        USER_GUILD_CHAT_REQ = 1023,
        USER_GUILD_CHAT_RES = 1024,
        USER_GUILD_CHAT_NOTIFY = 1026,
        USER_INFO_LIST_REQ = 1027,
        USER_INFO_LIST_RES = 1028,
        USER_DATA_USER_LIST_REQ = 1029,
        USER_DATA_USER_LIST_RES = 1030,
        USER_DATA_NOTIFY = 1032,
        USER_WHISPER_REQ = 1033,
        USER_WHISPER_RES = 1034,
        USER_WHISPER_NOTIFY = 1036,
        USER_GUILD_CHAT_V2_REQ = 1039
    }

    public enum CHAT_ID_ERROR
    {
        ERROR_SAME_USER_CONNECT = 201,
        ERROR_INVALID_USER = 202,
        ERROR_INVALID_SERVER_ID = 203,
        ERROR_MAX_USER = 204,
        ERROR_MANY_CHAT_MSG = 205
    }

    public enum CHAT_TYPE
    {
        NORMAL = 1,
        MINE = 2,
        WHISPHER = 10,
        GUILD = 50,
        GUILD_ALARM_NOTICE = 51,
        GUILD_ALARM_JOIN = 52,
        GUILD_ALARM_WITHDRAW = 53,
        GUILD_ALARM_MASTER = 54,
        GUILD_ALARM_SUBMASTER = 55,
        NOTICE_NORMAL = 100,
        NOTICE_GUILD = 101,
        NOTICE_WHISPER = 102,
        ALARM = 130,
        ACQUIRE = 160,
        ACQUIRE_GUILD = 161,
        DEBUG_LOG_DAMAGE = 500,
        DEBUG_LOG_AI = 501,
        DEBUG_LOG_SPELL = 502,
        GUILD_BATTLE_DAY_START = 706,
        GUILD_BATTLE_DAT_WIN = 707,
        GUILD_BATTLE_DAY_LOSE = 708,
        GUILD_BATTLE_GUARDSTONE_START = 709,
        GUILD_BATTLE_GUARDSTONE_WIN = 710,
        GUILD_BATTLE_GUARDSTONE_LOSE = 711,
        GUILD_BATTLE_GUARDIAN_START = 712,
        GUILD_BATTLE_GUARDIAN_END = 713,
        DEBUG = 999
    }

    public enum CHAT_ACQUIRE_TYPE
    {
        None = 0,
        CharSummon = 100,
        CharEvolution = 101,
        CharAwaken = 102,
        CharTranscend = 103,
        CharTranscendTwo = 104,
        CharCombination = 105,
        CharDimensionShift = 106,
        charUltimateTranscendence = 107,
        EquipMaking = 300,
        RelicMaking = 301,
        EquipEnchant = 302,
        EquipAwaken = 303,
        RelicTranscend = 304,
        FindCronus = 500,
        NoticeChat = 600,
        NoticeChatFix = 601,
        NoticeDisplay = 602,
        GuildBatleSeasonResultNotice = 714,
        GuildAlarmWithdrawReserve = 715,
        PVP_Number_One = 800,
        WorldBoss_Start = 900,
        WorldBoss_Each_No1 = 901,
        WorldBoss_Total_No1 = 902,
        WorldBoss_Attack_Start = 911,
        WorldBoss_Attack_Reward_Kill = 912,
        WorldBoss_Attack_Reward_Join = 913,
        WorldBoss_Attack_LastAttack = 914,
        WorldBoss_Attack_Fail = 915
    }

    public struct Pack_User_Info_List
    {
        public int result;
        private List<UserChatInfo> _DPHCNNHKEIF_k__BackingField;
    }

    public struct Pack_Result
    {
        public int value;
    }

    public struct Pack_Value
    {
        public int result;
        public int value;
    }

    public struct Pack_V2_Login
    {
        public long mUserSeq;
        public int mChannel;
        public int mLangCode;
        public int mGuildIndex;
    }

    public struct Pack_Message
    {
        public byte[] mBuffer;
    }

    public struct Pack_Message_Whisper
    {
        public long mSend_channel_user_id;
        public long mRecv_channel_user_id;
        public long mTimestamp;
        public byte[] mBuffer;
    }

    public struct ChatServerInfoStr
    {
        public int mResult;
        public string mMessage;
        public string mServerIP;
        public string mServerDNS;
        public int mPort;
        public int mGameServerID;
        public string mLoginKey;
        public int mWaitSeconds;
        public string mGameServerName;
    }

    public struct UserChatInfo
    {
        public long channel_user_id;
        public int user_group_num;
    }
}