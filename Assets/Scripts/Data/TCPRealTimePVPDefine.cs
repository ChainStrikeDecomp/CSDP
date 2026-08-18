public static class TCPRealTimePVPDefine
{
    public const float HEART_BEAT_TIME = 5f;

    public enum EREALTIME_PVP_HEADER_TYPE
    {
        NONE = -1,
        CONNECT_SESSION = 1,
        CHECK_DATA = 4,
        MONITORING_USER = 5,
        BATTLE_START = 6,
        MATCHMAKER_LOGON = 8,
        MATCHMAKER_LOGOFF = 9,
        MATCHMAKER_FRIENDLYMATCH = 10,
        CONNECT_FRIENDLY_SESSION = 11,
        DISCONNECT_USER = 100,
        CHECK_DATA_ERROR = 101,
        GAME_START = 102,
        TURN_START = 103,
        RECONNECT_DATA_END = 104,
        MATCHMAKER_LOGON_ACK = 108,
        MATCHMAKER_SEARCH_ACK = 109,
        MATCHMAKER_LOGOFF_ACK = 110,
        ERROR_RESPONSE_NORESTART = 198,
        ERROR_RESPONSE = 199,
        BROAD_CAST = 200,
        END_GAME = 201,
        RECONNECT_USER = 202,
        CHARACTER_INFO = 203,
        GAME_BROADCAST = 301,
        ANOTHER_USER = 302,
        HEART_BEAT = 999
    }

    public enum ECONNECT_STATE
    {
        CONNECT_TRY = 0,
        CONNECT_COMPLETE = 1,
        CONNECT_SUCCESS = 2,
        DISCONNECT = 3,
        FAIL = 500,
        CONNECT_FAIL = 501,
        NETWORK_FAIL = 502,
        BATTLE_FAIL = 503,
        CHAR_FAIL = 504,
        BATTLE_DATA_FAIL = 505,
        MOVE_DATA_FAIL = 506,
        TURNEND_DATA_FAIL = 507
    }

    public enum EFRIEND_SHIP_REALTIME_PVP_TYPE
    {
        NONE = -1,
        BATTLE_REQUEST = 0,
        BATTLE_REQUEST_CANCEL = 1,
        BATTLE_RESPONSE_OK = 2,
        BATTLE_RESPONSE_CANCEL = 3,
        BATTLE_RESPONSE_FAIL = 4
    }
}

