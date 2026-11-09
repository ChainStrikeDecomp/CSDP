using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class LocalPlayerData
{
    private static Dictionary<Type, string> FNEDCPPCJAL;
    public static bool mSeason2;

    public enum Type
    {
        GAME_SPEED_TYPE = 0,
        GAME_AUTO_PLAY_LIST = 1,
        SLOT_BATCH_NORMAL = 2,
        SLOT_BATCH_CHAR_PRELOADING = 3,
        SORT_DIRECTION_CHAR = 4,
        SORT_ORDER_CHAR = 5,
        SORT_DIRECTION_MAT = 6,
        SORT_ORDER_MAT = 7,
        SORT_ORDER_EXPEDITION_ONLY = 8,
        EQUIP_SORT_TYPE = 9,
        GAME_TOP_VIEW = 10,
        NEW_CHAR = 11,
        NEW_EQUIP = 12,
        GRAPHIC_QUALITY = 13,
        DEFEAT_STAGE = 14,
        HIDE_DEFEAT_GUIDE = 15,
        ID = 16,
        CUSTOMIZE_AI_TARGET_LIST = 17,
        GAME_SERVER = 18,
        LANGUAGE = 19,
        HDR_MODE = 20,
        HIGH_MODE = 21,
        HIGH_MODE_ONCE_OFF = 22,
        SAVING_MODE = 23,
        VIBRATE = 24,
        VOLUME_BG = 25,
        VOLUME_FX = 26,
        RECEIVE_PVP_ALL = 27,
        RECEIVE_PVP_FRIEND = 28,
        RECEIVE_PVP_GUILD = 29,
        RECEIVE_PVP_NORMAL = 30,
        SKILL_DIRECTION = 31,
        SHOP_NEW_BADGE_LIST = 32,
        KEEP_AUTO = 33,
        QA_TEST_REPLAY_EMAIL = 34,
        GRAPHIC_RESOLUTION = 35,
        WORLDMAP_REPEAT_STORY = 36,
        CRONUS_GRADE = 37,
        DOWNLOAD_VOICE = 38,
        LIMITEDGOODS_OPEN_ID = 39,
        LIMITEDGOODS_DAILY_OPEN_ID = 40,
        LAST_PVP_SEASON = 41,
        BESTGOODS_HIDE_INFO = 42,
        BLOCK_CREATE_GUSET = 43,
        EXPLICIT_LOGIN = 44,
        LAST_WORLD_MAP_COMPLEX = 45,
        LAST_WORLD_MAP_CHAPTER = 46,
        ENABLED_REVIEW = 47,
        REPEAT_BATTLE = 48,
        REPEAT_BATTLE_OPTION = 49,
        REPEAT_BATTLE_OPTION_EQUIP_SELL = 50,
        REPEAT_BATTLE_OPTION_EQUIP_DISMANTLE = 51,
        COMBINATION_SELECT_INDEX = 52,
        COMBINATION_NEW_TABLE_LIST = 53,
        WEEK_DUNGEOON_LAST_DAY = 54,
        SPECIAL_MISSION_PVP_OPENED = 55,
        GUARDIAN_MISSION_SET_ID = 56,
        BESTGOODS_SHOW_ORDER = 57,
        LOBBY_SHOP_POPUP_ORDER = 58,
        LOBBY_SHOP_CHECK_ID_LIST = 59,
        LAST_GUILD_BATTLE_SEASON = 60,
        LAST_GUILD_PAGE = 61,
        LAST_GUILD_BATTLE_DAY = 62,
        EXPIRED_SHOP_NEW_ID = 63,
        SELL_CHOSEN_EQUIP = 64,
        DISMANTLE_CHOSEN_EQUIP = 65,
        GUILD_WAR_GOD_ALARM = 66,
        GUILD_WAR_FX_START = 67,
        GUILD_WAR_WINPOINT_RESET = 68,
        GUILD_WAR_DESTROYED_STONE = 69,
        LOBBY_EVENT_BANNER_BADGE = 70,
        CRONUS_SERIES_BATTLE = 71,
        PVP_SERIES_BATTLE = 72,
        PVP_AUTO_REARRANGE = 73,
        QUEST_BAR_STATE = 74,
        UPDATE_IDX = 75,
        BUNDLE_ENCHANT = 76,
        SELL_CHOSEN_RELIC = 77,
        DISMANTLE_CHOSEN_RELIC = 78,
        CONVERSION_GUARDIANS = 79,
        DIMENSION_SHIFT_TAB_INDEX = 80,
        DIMENSION_SHIFT_NORMAL_INDEX = 81,
        DIMENSION_SHIFT_MATERIAL_INDEX = 82,
        DIMENSION_SHIFT_BORN_NEW_LIST = 83,
        DIMENSION_SHIFT_NORMAL_NEW_LIST = 84,
        DIMENSION_SHIFT_MATERIAL_NEW_LIST = 85,
        COSTUME_SORT_TYPE = 86,
        NEW_COSTUME = 87,
        MAIL_OPTION = 88,
        EVENT_SHOP_BADGE = 89,
        GRAPHIC_QUALITY_EFFECT = 90,
        GRAPHIC_OPTION = 91,
        EVOLUTION_DUNGEON_BASIC_TYPE = 92,
        BOSS_DIRECTION = 93,
        DIMENSION_SHIFT_RESULT_CHARACTER_ID = 94,
        AUTO_LOGIN_TYPE = 95,
        MAX = 96
    }

    public static void SetData_1(Type OMFLOJFMKNO, bool HHHAAPFAKPI)
    {
        string key;
        string value;
        string value_00;
        Dictionary<Type, string> dict;

        key = OMFLOJFMKNO.ToString();
        value = HHHAAPFAKPI ? "True" : "False";
        ObscuredPrefs.SetString(key, value);
        dict = LocalPlayerData.FNEDCPPCJAL;
        value_00 = HHHAAPFAKPI ? "True" : "False";
        dict[OMFLOJFMKNO] = value_00;
        return;
    }

    public static void SetData_3(Type OMFLOJFMKNO, int HHHAAPFAKPI)
    {
        string key;
        string value;
        string value_00;
        Dictionary<Type, string> dict;

        key = OMFLOJFMKNO.ToString();
        value = HHHAAPFAKPI.ToString();
        ObscuredPrefs.SetString(key, value);
        dict = LocalPlayerData.FNEDCPPCJAL;
        value_00 = HHHAAPFAKPI.ToString();
        dict[OMFLOJFMKNO] = value_00;
        return;
    }


    public static void SetData_2(Type OMFLOJFMKNO, string HHHAAPFAKPI)
    {
        string key;
        string value;
        string value_00;
        Dictionary<Type, string> dict;

        if ((HHHAAPFAKPI) == (null))
        {
            LogClass.DebugLogError("input string to LocalPlayerData.SetData was null!", null);
            HHHAAPFAKPI = null;
        }
        key = OMFLOJFMKNO.ToString();
        value = HHHAAPFAKPI.ToString();
        ObscuredPrefs.SetString(key, value);
        dict = LocalPlayerData.FNEDCPPCJAL;
        value_00 = HHHAAPFAKPI.ToString();
        dict[OMFLOJFMKNO] = value_00;
        return;
    }


    public static void SetData_4(Type OMFLOJFMKNO, float HHHAAPFAKPI)
    {
        string key;
        string value;
        string value_00;
        Dictionary<Type, string> dict;
        float local_24;

        local_24 = HHHAAPFAKPI;
        key = OMFLOJFMKNO.ToString();
        value = HHHAAPFAKPI.ToString();
        ObscuredPrefs.SetString(key, value);
        dict = LocalPlayerData.FNEDCPPCJAL;
        value_00 = HHHAAPFAKPI.ToString();
        dict[OMFLOJFMKNO] = value_00;
        return;
    }


    public static void Init()
    {
        bool bVar1;
        string pSVar2;
        SystemOption sysopt;
        UPSoundManager this_00;
        Type key;
        Dictionary<Type, string> this_01;

        key = 0;
        do
        {
            pSVar2 = Load(key);
            bVar1 = string.IsNullOrEmpty(pSVar2);
            if (bVar1)
            {
                pSVar2 = LocalPlayerData.GetInitValue(key);
            }
            this_01 = LocalPlayerData.FNEDCPPCJAL;
            this_01[key] = pSVar2;
            key = (key) + (1);
        } while ((key) != (Type.MAX));

        pSVar2 = UI_Lobby_QuestBar.eSTATE.OPEN.ToString();
        pSVar2 = pSVar2.ToLower();
        SetData_2(LocalPlayerData.Type.QUEST_BAR_STATE, pSVar2);
        sysopt = SystemOption.Instance;
        sysopt.Init();
        this_00 = UPSoundManager.Instance;
        this_00.Init();
        return;
    }

    public static String Load(Type OMFLOJFMKNO)
    {
        bool bVar1;
        string pSVar3;
        string defaultValue;

        pSVar3 = OMFLOJFMKNO.ToString();
        bVar1 = ObscuredPrefs.HasKey(pSVar3);
        if (bVar1)
        {
            pSVar3 = OMFLOJFMKNO.ToString();
            defaultValue = String.Empty;
            pSVar3 = ObscuredPrefs.GetString_1(pSVar3, defaultValue);
        }
        else
        {
            pSVar3 = String.Empty;
        }
        return pSVar3;
    }

    public static void Clear(Type DGKNEMILOIE)
    {
        Type key;
        string pSVar2;
        Dictionary<Type, string> pDVar4;
        Type local_24;

        pSVar2 = DGKNEMILOIE.ToString();
        local_24 = DGKNEMILOIE;
        ObscuredPrefs.DeleteKey(pSVar2);
        pDVar4 = LocalPlayerData.FNEDCPPCJAL;
        pDVar4.Remove(local_24);
        key = local_24;
        pDVar4 = LocalPlayerData.FNEDCPPCJAL;
        pSVar2 = LocalPlayerData.GetInitValue(local_24);
        pDVar4[key] = pSVar2;
        return;
    }


    public static void ResetLocalDataByAccount()
    {
        LocalPlayerData.Clear(LocalPlayerData.Type.GAME_TOP_VIEW);
        LocalPlayerData.Clear(LocalPlayerData.Type.GAME_AUTO_PLAY_LIST);
        LocalPlayerData.Clear(LocalPlayerData.Type.SLOT_BATCH_CHAR_PRELOADING);
        LocalPlayerData.Clear(LocalPlayerData.Type.NEW_CHAR);
        LocalPlayerData.Clear(LocalPlayerData.Type.NEW_EQUIP);
        LocalPlayerData.Clear(LocalPlayerData.Type.DEFEAT_STAGE);
        LocalPlayerData.Clear(LocalPlayerData.Type.HIDE_DEFEAT_GUIDE);
        LocalPlayerData.Clear(LocalPlayerData.Type.KEEP_AUTO);
        LocalPlayerData.Clear(LocalPlayerData.Type.GAME_SPEED_TYPE);
        LocalPlayerData.Clear(LocalPlayerData.Type.SORT_DIRECTION_CHAR);
        LocalPlayerData.Clear(LocalPlayerData.Type.SORT_ORDER_CHAR);
        LocalPlayerData.Clear(LocalPlayerData.Type.EQUIP_SORT_TYPE);
        LocalPlayerData.Clear(LocalPlayerData.Type.SORT_ORDER_EXPEDITION_ONLY);
        LocalPlayerData.Clear(LocalPlayerData.Type.WORLDMAP_REPEAT_STORY);
        LocalPlayerData.Clear(LocalPlayerData.Type.CRONUS_GRADE);
        LocalPlayerData.Clear(LocalPlayerData.Type.SHOP_NEW_BADGE_LIST);
        LocalPlayerData.Clear(LocalPlayerData.Type.LIMITEDGOODS_OPEN_ID);
        LocalPlayerData.Clear(LocalPlayerData.Type.LIMITEDGOODS_DAILY_OPEN_ID);
        LocalPlayerData.Clear(LocalPlayerData.Type.BESTGOODS_HIDE_INFO);
        LocalPlayerData.Clear(LocalPlayerData.Type.LAST_WORLD_MAP_COMPLEX);
        LocalPlayerData.Clear(LocalPlayerData.Type.LAST_WORLD_MAP_CHAPTER);
        LocalPlayerData.Clear(LocalPlayerData.Type.REPEAT_BATTLE);
        LocalPlayerData.Clear(LocalPlayerData.Type.COMBINATION_SELECT_INDEX);
        LocalPlayerData.Clear(LocalPlayerData.Type.COMBINATION_NEW_TABLE_LIST);
        LocalPlayerData.Clear(LocalPlayerData.Type.WEEK_DUNGEOON_LAST_DAY);
        LocalPlayerData.Clear(LocalPlayerData.Type.GUARDIAN_MISSION_SET_ID);
        LocalPlayerData.Clear(LocalPlayerData.Type.BESTGOODS_SHOW_ORDER);
        LocalPlayerData.Clear(LocalPlayerData.Type.LOBBY_SHOP_POPUP_ORDER);
        LocalPlayerData.Clear(LocalPlayerData.Type.LOBBY_SHOP_CHECK_ID_LIST);
        LocalPlayerData.Clear(LocalPlayerData.Type.LAST_GUILD_BATTLE_DAY);
        LocalPlayerData.Clear(LocalPlayerData.Type.EXPIRED_SHOP_NEW_ID);
        LocalPlayerData.Clear(LocalPlayerData.Type.SELL_CHOSEN_EQUIP);
        LocalPlayerData.Clear(LocalPlayerData.Type.GUILD_WAR_GOD_ALARM);
        LocalPlayerData.Clear(LocalPlayerData.Type.GUILD_WAR_FX_START);
        LocalPlayerData.Clear(LocalPlayerData.Type.GUILD_WAR_WINPOINT_RESET);
        LocalPlayerData.Clear(LocalPlayerData.Type.LOBBY_EVENT_BANNER_BADGE);
        LocalPlayerData.Clear(LocalPlayerData.Type.CRONUS_SERIES_BATTLE);
        LocalPlayerData.Clear(LocalPlayerData.Type.QUEST_BAR_STATE);
        LocalPlayerData.Clear(LocalPlayerData.Type.UPDATE_IDX);
        LocalPlayerData.Clear(LocalPlayerData.Type.SELL_CHOSEN_RELIC);
        LocalPlayerData.Clear(LocalPlayerData.Type.DISMANTLE_CHOSEN_RELIC);
        LocalPlayerData.Clear(LocalPlayerData.Type.CONVERSION_GUARDIANS);
        LocalPlayerData.Clear(LocalPlayerData.Type.DIMENSION_SHIFT_TAB_INDEX);
        LocalPlayerData.Clear(LocalPlayerData.Type.DIMENSION_SHIFT_NORMAL_INDEX);
        LocalPlayerData.Clear(LocalPlayerData.Type.DIMENSION_SHIFT_MATERIAL_INDEX);
        LocalPlayerData.Clear(LocalPlayerData.Type.DIMENSION_SHIFT_BORN_NEW_LIST);
        LocalPlayerData.Clear(LocalPlayerData.Type.DIMENSION_SHIFT_NORMAL_NEW_LIST);
        LocalPlayerData.Clear(LocalPlayerData.Type.DIMENSION_SHIFT_MATERIAL_NEW_LIST);
        LocalPlayerData.Clear(LocalPlayerData.Type.COSTUME_SORT_TYPE);
        LocalPlayerData.Clear(LocalPlayerData.Type.EVENT_SHOP_BADGE);
        LocalPlayerData.Clear(LocalPlayerData.Type.EVOLUTION_DUNGEON_BASIC_TYPE);
    }

    public static string GetInitValue(LocalPlayerData.Type OMFLOJFMKNO)
    {
        GameDefine.EDevicePerformanceType GVar1 = DeviceInfo.GetDeviceMemoryType();
        switch (OMFLOJFMKNO)
        {
            case Type.DOWNLOAD_VOICE:
                return GameDefine.DOWNLOAD_VOICE.NONE.ToString();
            case Type.VOLUME_BG:
            case Type.VOLUME_FX:
                return "1.0";
            case Type.GAME_SPEED_TYPE:
                return "1";
            case Type.ENABLED_REVIEW:
            case Type.BOSS_DIRECTION:
            case Type.HIGH_MODE_ONCE_OFF:
            case Type.RECEIVE_PVP_ALL:
            case Type.RECEIVE_PVP_FRIEND:
            case Type.RECEIVE_PVP_GUILD:
            case Type.SKILL_DIRECTION:
            case Type.KEEP_AUTO:
                return "True";
            case Type.GRAPHIC_QUALITY_EFFECT:
            case Type.GRAPHIC_QUALITY:
            case Type.GRAPHIC_RESOLUTION:
                if (GVar1 > GameDefine.EDevicePerformanceType.Normal)
                {
                    return "1";
                }
                return "0";
            case Type.LANGUAGE:
                return UtilityClass.GetLanguageByDeviceLanguage();
            case Type.HIGH_MODE:
                return "False";
            case Type.GRAPHIC_OPTION:
            case Type.WORLDMAP_REPEAT_STORY:
            case Type.CRONUS_GRADE:
            case Type.LIMITEDGOODS_OPEN_ID:
            case Type.LIMITEDGOODS_DAILY_OPEN_ID:
            case Type.LAST_PVP_SEASON:
            case Type.BESTGOODS_HIDE_INFO:
            case Type.BLOCK_CREATE_GUSET:
            case Type.EXPLICIT_LOGIN:
            case Type.LAST_WORLD_MAP_COMPLEX:
            case Type.LAST_WORLD_MAP_CHAPTER:
            case Type.REPEAT_BATTLE:
            case Type.REPEAT_BATTLE_OPTION:
            case Type.REPEAT_BATTLE_OPTION_EQUIP_SELL:
            case Type.REPEAT_BATTLE_OPTION_EQUIP_DISMANTLE:
            case Type.COMBINATION_SELECT_INDEX:
            case Type.COMBINATION_NEW_TABLE_LIST:
            case Type.WEEK_DUNGEOON_LAST_DAY:
            case Type.SPECIAL_MISSION_PVP_OPENED:
            case Type.GUARDIAN_MISSION_SET_ID:
            case Type.BESTGOODS_SHOW_ORDER:
            case Type.LOBBY_SHOP_POPUP_ORDER:
            case Type.LOBBY_SHOP_CHECK_ID_LIST:
            case Type.LAST_GUILD_BATTLE_SEASON:
            case Type.LAST_GUILD_PAGE:
            case Type.LAST_GUILD_BATTLE_DAY:
            case Type.EXPIRED_SHOP_NEW_ID:
            case Type.SELL_CHOSEN_EQUIP:
            case Type.DISMANTLE_CHOSEN_EQUIP:
            case Type.GUILD_WAR_GOD_ALARM:
            case Type.GUILD_WAR_FX_START:
            case Type.GUILD_WAR_WINPOINT_RESET:
            case Type.GUILD_WAR_DESTROYED_STONE:
            case Type.LOBBY_EVENT_BANNER_BADGE:
            case Type.CRONUS_SERIES_BATTLE:
            case Type.PVP_SERIES_BATTLE:
            case Type.PVP_AUTO_REARRANGE:
            case Type.QUEST_BAR_STATE:
            case Type.UPDATE_IDX:
            case Type.BUNDLE_ENCHANT:
            case Type.SELL_CHOSEN_RELIC:
            case Type.DISMANTLE_CHOSEN_RELIC:
            case Type.CONVERSION_GUARDIANS:
            case Type.DIMENSION_SHIFT_TAB_INDEX:
            case Type.DIMENSION_SHIFT_NORMAL_INDEX:
            case Type.DIMENSION_SHIFT_MATERIAL_INDEX:
            case Type.DIMENSION_SHIFT_BORN_NEW_LIST:
            case Type.DIMENSION_SHIFT_NORMAL_NEW_LIST:
            case Type.DIMENSION_SHIFT_MATERIAL_NEW_LIST:
            case Type.COSTUME_SORT_TYPE:
            case Type.NEW_COSTUME:
            case Type.MAIL_OPTION:
            case Type.EVENT_SHOP_BADGE:
            case Type.DEFEAT_STAGE:
            case Type.HIDE_DEFEAT_GUIDE:
            case Type.ID:
            case Type.CUSTOMIZE_AI_TARGET_LIST:
            case Type.GAME_SERVER:
            case Type.HDR_MODE:
            case Type.SAVING_MODE:
            case Type.VIBRATE:
            case Type.RECEIVE_PVP_NORMAL:
            case Type.SHOP_NEW_BADGE_LIST:
            case Type.QA_TEST_REPLAY_EMAIL:
            default:
                //LogClass.DebugLog(UtilityClass.StrFormat("Local NoData Type({0})", OMFLOJFMKNO.ToString()), LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                return string.Empty;
            case Type.EVOLUTION_DUNGEON_BASIC_TYPE:
            case Type.DIMENSION_SHIFT_RESULT_CHARACTER_ID:
            case Type.AUTO_LOGIN_TYPE:
            case Type.MAX:
                return "0";
        }
    }


    public static String GetString(Type OMFLOJFMKNO)
    {
        bool bVar1;
        string pSVar2;
        Dictionary<Type, string> pDVar3;

        pDVar3 = LocalPlayerData.FNEDCPPCJAL;
        bVar1 = pDVar3.ContainsKey(OMFLOJFMKNO);
        if (bVar1)
        {
            pDVar3 = LocalPlayerData.FNEDCPPCJAL;
            pSVar2 = pDVar3[OMFLOJFMKNO];
        }
        else
        {
            pSVar2 = String.Empty;
        }
        return pSVar2;
    }


    public static bool GetBool(Type OMFLOJFMKNO)
    {
        bool bVar1;
        int iVar2;
        string value;
        string strB;
        bool local_24;

        local_24 = false;
        value = LocalPlayerData.GetString(OMFLOJFMKNO);
        bVar1 = string.IsNullOrEmpty(value);
        if (bVar1)
        {
            bVar1 = false;
        }
        else
        {
            local_24 = true;
            strB = local_24 ? "True" : "False";
            iVar2 = value.CompareTo(strB);
            bVar1 = (iVar2) == (0);
        }
        return bVar1;
    }


    public static int GetInt(Type OMFLOJFMKNO)
    {
        string s;
        int local_24;

        local_24 = 0;
        s = LocalPlayerData.GetString(OMFLOJFMKNO);
        int.TryParse(s, out local_24);
        return local_24;
    }


    public static float GetFloat(Type OMFLOJFMKNO)
    {
        string s;
        float local_24;

        local_24 = 0.0f;
        s = LocalPlayerData.GetString(OMFLOJFMKNO);
        float.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out local_24);
        return local_24;
    }

    static LocalPlayerData()
    {
        Dictionary<Type, string> dict = new();
        LocalPlayerData.FNEDCPPCJAL = dict;
        LocalPlayerData.mSeason2 = false;
        return;
    }

}
