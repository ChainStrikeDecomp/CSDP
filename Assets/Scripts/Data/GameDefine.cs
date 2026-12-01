using Quest.Enum;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GameDefine
{
    public const string DEFAULT_APP_VERSION = "1.0.0";
    public const int GAMEINDEX_ANDROID = 2829;
    public const int GAMEINDEX_IOS_ENT = 2828;
    public const int GAMEINDEX_IOS_UNIVERSAL = 2827;
    public const int SERVER_SUCCESS_CODE = 200;
    public const float DEFAULT_GAME_SPEED = 1f;
    public const int TILE_ONE_SIZE = 1;
    public const int CHARACTER_SHAPE_MAX_COUNT = 11;
    public const int ONE_SHOW_DAMAGE_EFFECT_COUNT = 3;
    public const int ONE_SHOW_FOOTSTEP_EFFECT_COUNT = 5;
    public const float RETURN_TO_POS_RELATIVE_SPEED = 1.5f;
    public static Color BRIGHTNESS_NORMAL;
    public static Color BRIGHTNESS_HALF;
    public const int NICKNAME_LENGTH_MIN = 4;
    public const int NICKNAME_LENGTH_MAX = 14;
    public const int MAX_SPECIAL_DAMAGE_COUNT = 10;
    public const int MAX_ALL_TARGET_EFFECT_COUNT = 16;
    public const int ATTACK_GUIDE_MAX_COUNT = 25;
    public const int SHARE_DAMAGE_LINE_MAX_COUNT = 10;
    public const int HACKLE_TILE_EFFECT_MAX_COUNT = 5;
    public static readonly string RESOURCE_NAME_MISSION_ITEM_EFFECT1;
    public static readonly string RESOURCE_NAME_MISSION_ITEM_EFFECT2;
    public static readonly string RESOURCE_NAME_BOTTOM_SHADOW;
    public static readonly string RESOURCE_NAME_CAHNGE_AP_PROJECTILE_PLAYER;
    public static readonly string RESOURCE_NAME_CAHNGE_AP_PROJECTILE_ENEMY;
    public const int ATTACKRANGE_TYPE_ENEMY = 1;
    public const int ATTACKRANGE_TYPE_FRIEND = 2;
    public const int ATTACKRANGE_TYPE_ENEMY_FRIEND = 3;
    public const int ATTACKRANGE_TYPE_EMPTY_TILE = 4;
    public const int ATTACKRANGE_TYPE_NONE = 10;
    public const float ATTACKER_TARGET_CHECK_DISTANCE = 1.2f;
    public const float ATTACKER_TILE_CHECK_DISTANCE = 1f;
    public const int MAX_READY_CHAR_PAIRING = 10;
    public const int MAX_PVP_DEFENSEDECK_CHAR_PAIRING = 15;
    public const int READY_CHAR_SLOT_EMPTY = -1;
    public const int READY_PVP_GIMMICK_SLOT = 2;
    public const int READY_CHAR_ALL_TILE = 35;
    public const int READY_CHAR_POPUP_SKILL_MAX = 3;
    public const int CHARACTER_ACTIVE_SKILL_MAX_COUNT = 5;
    public const int BOSS_ACTIVE_SKILL_MAX_COUNT = 5;
    public const int CHARACTER_SKILL_MAX_COUNT = 7;
    public const int CHARACTER_CHAIN_SKILL_MAX_COUNT = 5;
    public const int BATTLE_UI_USER_SKILL_BUTTON_MAX_COUNT = 3;
    public const int COOP_BOUNS_JOIN_MEMBER_COUNT = 2;
    public const int MAX_GRADE_CHAR = 6;
    public const int MAX_GRADE_EQUIP = 6;
    public const int MAX_GRADE_NEXUS = 6;
    public const int MAX_CHAR_SKILL_VIEW = 4;
    public const int MAX_LEGEND_CHAR_SKILL_VIEW = 5;
    public const float DIMMED_VALUE = 0.3f;
    public const float DIMMED_DEFAULT = 1f;
    public const float DEFAULT_FADE_OUT_TIME = 0.1f;
    public const float DEFAULT_FADE_IN_TIME = 0.5f;
    public const float BEGIN_FADE_TIME_OUT = 30f;
    public const float ANIMATION_END_TIME = 0.99f;
    public const int HIDE_EFFECT_LAYER = 15;
    public const int ONE_TURN_ACTION_POINT = 3;
    public const int MOVE_SPEND_ACTION_POINT = 1;
    public const int PREPARE_WAITING_COOL_SKILL_ACTION_POINT = 1;
    public const int FREEZE_ANIMATION_SPELL_RESISTANCE_PRIORITY = 10;
    public const int AI_ACTIONID_TURN_END = 999;
    public const int AI_ACTIONID_PREPARE_WAITINGCOOLSKILL = 1000;
    public const int AI_ACTIONID_IGNORE_SAVE_WAITINGCOOLSKILL_SKILL = 7;
    public const int AI_ACTIONID_IGNORE_SAVE_WAITINGCOOLSKILL_MOVE = 8;
    public const int FRIEND_ADD_MAX_PER_DAY = 10;
    public const int FRIEND_DELETE_MAX_PER_DAY = 10;
    public const int FRIEND_MAX = 50;
    public const int MAX_ENCHANT_CHAR = 5;
    public const int MAX_ENCHANT_AWAKEN_EQUIP = 16;
    public const int MAX_ENCHANT_EQUIP = 15;
    public const int MAX_ENCHANT_RELIC = 3;
    public const int MAX_CHALLENGE_TICKET = 3;
    public const int MAX_LOBBY_CHAR_POSITION = 5;
    public const int ARENA_DAILY_MISSION = 5;
    public const int PVP_DAILY_MISSION = 5;
    public const int GUILD_INTRO_LENGTH_MAX = 400;
    public static int GUILD_EMBLEM_SYMBOL_NUMBER;
    public static int GUILD_EMBLEM_SYMBOL_COLOR_NUMBER;
    public static int GUILD_EMBLEM_FRAME_NUMBER;
    public static int GUILD_EMBLEM_FRAME_COLOR_NUMBER;
    public const int HELP_CONTENTS_MAX_COUNT = 5;
    public const int DUNGEON_ENTER_LIMIT_NONE = 10000;
    public const float LONG_TOUCH_VALID_ELAPSED_TIME = 0.3f;
    public const int SCENARIO_LAST_STAGE_BY_NORMAL = 189;
    public const int SCENARIO_LAST_STAGE_BY_HARD = 289;
    public const int CHAR_DIRECTION_COUNT = 5;
    public const int PVP_DAILY_REWARD_1ST = 3;
    public const int PVP_DAILY_REWARD_2ND = 5;
    public const int PVP_DAILY_REWARD_3RD = 10;
    public const int GUILD_BATTLE_PROGRESS = 6;
    public const int GUILD_WAR_READY_TABLE_WIDTH = 5;
    public const int GUILD_WAR_READY_TABLE_HEIGHT = 7;
    public const int GAME_GOODS_GOLD_MAX = 999999999;
    public const int DIMENSION_SHIFT_TRANSCENDENCE_LOCK = 2;
    public const int CHAIN_SPELL_TERMS_CHECK_VALUE = 100000;
    public const int CHAIN_SPELL_TERMS_FRIEND_CHECK_VALUE = 110000;
    public const int CHAIN_SPELL_TERMS_FOE_CHECK_VALUE = 120000;
    public const string ANIM_EVENT_DAMAGE = "damage";
    public const string ANIM_EVENT_FINAL_DAMAGE = "final_damage";
    public const string ANIM_EVENT_FOOTSTEP = "footstep";
    public const string ANIM_EVENT_GAME_SPEED = "gamespeed";
    public const string ANIM_EVENT_CAMERA_DEFAULT = "zoomend";
    public const string ANIM_EVENT_CAMERA_ZOOM_CENTER = "zoomstartcenter";
    public const string ANIM_EVENT_CAMERA_ZOOM_FOCUS_PAWN = "zoomstartpos";
    public const string ANIM_EVENT_CAMERA_ZOOM_TARGET_PAWN = "zoomtarget";
    public const string ANIM_EVENT_CAMERA_FOLLOW = "zoomfollow";
    public const string ANIM_EVENT_CAMERA_SHAKE = "camerashake";
    public const string ANIM_EVENT_CAMERA_DIRECTION_UP = "cameraup";
    public const string ANIM_EVENT_DIMMED_START = "dimmedstart";
    public const string ANIM_EVENT_DIMMED_END = "dimmedend";
    public const string ANIM_EVENT_CAMERA_MOVE_BY_TILE = "cameramovebytile";
    public const string ANIM_EVENT_HIDE_START = "hidestart";
    public const string ANIM_EVENT_HIDE_END = "hideend";
    public const string ANIM_EVENT_UI_HIDE_START = "uihidestart";
    public const string ANIM_EVENT_UI_HIDE_END = "uihideend";
    public const string ANIM_EVENT_TARGET_HIDE_START = "targethidestart";
    public const string ANIM_EVENT_TARGET_HIDE_STOP = "targethideend";
    public const string ANIM_EVENT_HIDE_START_OUT_EFFECT = "hidestart_outeffect";
    public const string ANIM_EVENT_HIDE_END_OUT_EFFECT = "hideend_outeffect";
    public const string ANIM_EVENT_SCREEN_EFFECT = "screen_effect";
    public const string ANIM_EVENT_SCREEN_EFFECT_APPEAR = "screen_effect_appear";
    public const string ANIM_EVENT_CAMERA_VIEW_TOP = "cameraviewtop";
    public const string ANIM_EVENT_CAMERA_VIEW_NORMAL = "cameraviewnormal";
    public static readonly string ANIM_EVENT_WP_DISSOLVE_VALUE;
    public static readonly string ANIM_EVENT_HACKLE_TILE;
    public static readonly string ANIM_EVENT_JUMP_TILE;
    public static readonly string ANIM_EVENT_JUMP_TILE_1;
    public static readonly string ANIM_EVENT_JUMP_TILE_2;
    public const string ANIM_EVENT_BOSS_UI = "bossui";
    public const string ANIM_EVENT_BOSS_CHANGE_PHASE_UI = "bossui_awake";
    public const string ACTION_CAMERA_START = "action_camera_start";
    public const string ACTION_CAMERA_END = "action_camera_end";
    public const string ANIM_EVENT_SKILL_END = "animend";
    public static readonly string MAP_EFFECT_TRANSFORM_NAME;
    public static readonly string EFFECT_CRITICAL_SCREEN_EFFECT;
    public static readonly string EFFECT_COMBINATION_SCREEN_EFFECT;
    public static readonly string TWEEN_COLOR_TINT;
    public static readonly string TEXTURE_FREEZE_STATE;
    public static readonly string TEXTURE_FREEZE_BUMPMAP;
    public static readonly string TEXTURE_STONE_STATE;
    public static readonly string TEXTURE_STONE_BUMPMAP;
    public static readonly string ADDITIONAL_EFFECT_CAMERA;
    public const float SHOW_POPUP_TIME = 0.2f;
    public const int MAX_COUNT_SLOT = 5;
    public const int PVPUI_BATTLE_CHAR_COUNT = 5;
    public const float HACKLE_DAMAGE_CHECK_LENGTH = 1.3f;
    public const int MOVE_LOCK_STAGE_NOT_APPLY_SPELL_VALUE = 5;
    public const int PARTY_MEMBER_MAX = 5;
    public const int ROUND_MAX_COUNT = 5;
    public const int WAVE_MAX_COUNT = 20;
    public const int HIT_MAX_COUNT = 5;
    public const int VALUE_MIN = 0;
    public const int VALUE_MAX = 9999999;
    public const int RATE_MIN = 0;
    public const int RATE_MAX = 100;
    public const int CRITICAL_DAMAGE_RATE_MAX = 1000;
    public const int DAMAGE_MIN = 0;
    public const int HEAL_MIN = 0;
    public const int CHANGE_SPELL_KEEP_TURN_MAX = 99;
    public const int NO_EXIST_CHARACTER = 0;
    public const int NO_EXIST_SLOTINDEX = -1;
    public const int CAN_NOT_STAND_TILE = 10000;
    public const int START_CREATE_USER_UID = 1;
    public const int START_CREATE_ENEMY_UID = 1001;
    public const int START_CREATE_FRIEND_UID = 100;
    public const int START_CREATE_SUMMON_UID = 200;
    public const int EQUIPMENT_SUB_OPTION_COUNT = 4;
    public const int EQUIPMENT_SLOT_COUNT_MAX = 7;
    public const float TOTAL_FLY_MOVE_TIME = 0.3f;
    public const float INT_ADDING = 1000f;
    public const float INT_CUTTING = 0.001f;
    public const float LOBBY_3DOBJ_SCALE_VALUE = 640f;
    public const int PATTERN_MOVE_ATTACK_STRAIGHT_CHECK_WIDTH = 3;
    public const int PATTERN_MOVE_ATTACK_STRAIGHT_DIAGONAL_CHECK_WIDTH = 1;
    public static Color TILE_COLOR_GREEN;
    public static Color TILE_COLOR_BLACK;
    public static Color TILE_COLOR_RED;
    public static Color TILE_COLOR_BLUE;
    public static Color TILE_COLOR_ORANGE;
    public static Color TILE_COLOR_SKY_BLUE;

    public static int LANLPGDOJKP { get; }

    public static int SPELL_SAVE_MAX_COUNT { get => 30; }

    public enum EGAME_SERVER : byte
    {
        NONE = 0,
        GLOBAL = 1,
        ASIA = 2,
        EUROPE = 3,
        JAPAN = 4,
        KOREA = 5,
        CHINA = 6,
        MAX = 7
    }

    public enum EGRAPHIC_QUALITY_TYPE : byte
    {
        LOW = 0,
        HIGH = 1,
        NONE = 255
    }

    public enum EGRAPHIC_OPTION : byte
    {
        CUSTOM = 0,
        LOW = 1,
        NORMAL = 2,
        HIGH = 3,
        NONE = 255
    }

    public enum EPAWN_ANIMATION_TYPE : byte
    {
        APPEAR = 0,
        STAND = 1,
        IDLE = 2,
        RUN = 3,
        JUMP = 4,
        SKILL_READY = 5,
        SKILL_READY01 = 6,
        SKILL01 = 7,
        SKILL01_READY = 8,
        SKILL01_WAIT = 9,
        SKILL01_END = 10,
        SKILL02 = 11,
        SKILL02_READY = 12,
        SKILL02_WAIT = 13,
        SKILL02_END = 14,
        SKILL03 = 15,
        SKILL03_READY = 16,
        SKILL03_WAIT = 17,
        SKILL03_END = 18,
        SKILL04 = 19,
        SKILL04_READY = 20,
        SKILL04_WAIT = 21,
        SKILL04_END = 22,
        SKILL05 = 23,
        SKILL05_READY = 24,
        SKILL05_WAIT = 25,
        SKILL05_END = 26,
        COOP = 27,
        DAMAGE = 28,
        DAMAGE_DIRECTION = 29,
        STUN = 30,
        FREEZE = 31,
        SUCCESS = 32,
        FAIL = 33,
        ADJUST = 34,
        PREPARE_START = 35,
        PREPARE_LOOP = 36,
        STARTWITHPATTERN = 37,
        RUNWITHPATTERN = 38,
        ENDRUNWITHPATTERN = 39,
        IDLE_LOBBY = 40,
        MAX = 41,
        NONE = 255
    }

    public enum EANIMATION_TYPE_EFFECT : byte
    {
        NONE = 0,
        APPEAR = 1,
        IDLE = 2,
        SUCCESS = 3,
        FAIL = 4,
        WAITSTART = 5,
        WAITLOOP = 6,
        PATTERNSTART = 7,
        PATTERNLOOP = 8,
        PATTERNEND = 9,
        IDLE_LOBBY = 10,
        ADJUST = 11
    }

    public enum EBATTLE_PAWN_STATE : byte
    {
        NONE = 0,
        APPEAR = 1,
        STAND = 2,
        SELECT = 3,
        MOVE_RUN_TO_TILE = 4,
        START_COOP = 5,
        MOVE_RUN_TO_TARGET = 6,
        MOVE_FLY_TO_TARGET = 7,
        PREPARE_USE_SKILL = 8,
        USE_SKILL = 9,
        USE_SKILL_LINKED_END_SKILL = 10,
        ATTACK_COOP = 11,
        TAKE_TARGET_POS = 12,
        RETURN_TO_POS = 13,
        LOSE = 14,
        SUCCESS = 15,
        DISAPPEAR = 16,
        DAMAGE = 17,
        DAMAGE_NOT_ANIMATION_TO_DIE = 18,
        FREEZE = 19,
        STUN = 20,
        STONE = 21,
        FREEZE_DAMAGE = 22,
        STUN_DAMAGE = 23,
        STONE_DAMAGE = 24,
        DIE = 25,
        REVIVAL = 26,
        REVIVAL_INSTANT = 27,
        PREPARE_PATTERN_ATTACK = 28,
        PATTERN_ATTACK = 29,
        SUMMONED_BY_GIMMICK = 30,
        MOVE_FLY_CHANGE_POSTION = 31,
        PREPARE_WAIT_SKILL = 32,
        PREPARE_COOP_WAIT_SKILL = 33,
        COOP_WAIT_SKILL = 34,
        ADJUST = 35
    }

    public enum EPARTY_TYPE : byte
    {
        NEUTRAL = 0,
        USER = 1,
        ENEMY = 2,
        USER_FRIEND = 3,
        ENEMY_FRIEND = 4
    }

    public enum EFRIEND_FOE_TYPE : byte
    {
        NONE = 0,
        FRIEND = 1,
        FOE = 2
    }

    public enum ESKILL_REACH_TYPE : byte
    {
        NONE = 0,
        CLOSE = 1,
        FA = 2,
        FA_RUN_CLOSE = 3,
        FA_TELEPORT_CLOSE = 4
    }

    public enum ESKILL_DAMAGE_TYPE : byte
    {
        NONE = 0,
        STRAIGHT_MOVE = 1,
        BY_DISTANCE = 2,
        BY_ANGLE = 3
    }

    public enum ESKILL_FIX_DIRECTION_TYPE : byte
    {
        NONE = 0,
        UP = 1,
        DOWN = 2,
        LEFT = 3,
        RIGHT = 4
    }

    public enum ESKILL_REACT_TERMS_TYPE : byte
    {
        NONE = 0,
        KILL_ENEMY = 1
    }

    public enum ETILE_PATTERN : byte
    {
        PATTERN_CROSS = 0,
        PATTERN_DIAGONAL = 1,
        PATTERN_KNIGHT = 2,
        PATTERN_SQUARE = 3,
        PATTERN_CROSS_DIAGONAL = 4
    }

    public enum EBONE_SOCKET_TYPE : byte
    {
        DAMAGE_SOCKET = 0,
        EFFECT_SOCKET_01 = 1,
        EFFECT_SOCKET_02 = 2,
        EFFECT_SOCKET_03 = 3,
        EFFECT_SOCKET_04 = 4,
        EFFECT_SOCKET_05 = 5,
        EFFECT_SOCKET_LEGEND = 6
    }

    public enum EDIRECTION
    {
        DIRECTION_FREE = -1,
        DIRECTION_UP = 0,
        DIRECTION_RIGHT = 90,
        DIRECTION_DOWN = 180,
        DIRECTION_LEFT = 270
    }

    public enum EGAME_SPEED : byte
    {
        GAME_SPEED_NORMAL = 0,
        GAME_SPEED_FAST = 1
    }

    public enum EFFECT_FOLLOW_TYPE
    {
        NONE = -1,
        CHARACTER_BASE = 0,
        CHARACTER_ROOTBORN = 1,
        CHARACTER_DAMAGESOCKET = 2,
        CHARACTER_MESHHEIGHT = 3,
        WORLD_ZERO = 4,
        CHARACTER_EFFECTSOCKET_01 = 5,
        CHARACTER_EFFECTSOCKET_02 = 6,
        CHARACTER_EFFECTSOCKET_03 = 7,
        CHARACTER_ATTACKER = 8,
        LOCAL_ZERO = 9,
        CHARACTER_EFFECTSOCKET_04 = 10,
        CHARACTER_EFFECTSOCKET_05 = 11,
        CHARACTER_EFFECTSOCKET_LEGEND = 12
    }

    public enum ESCREEN_DIRECTION_TYPE : byte
    {
        NONE = 0,
        DIMMED = 1,
        HIDE = 2
    }

    public enum ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE : byte
    {
        ATTACKER = 0,
        SELECT_TARGET = 1,
        ALL_TARGET = 2,
        ALL_ATTACK_RANGE = 3
    }

    public enum ESKILL_ATTACK_EFFECT_ROTATION_FOLLOW_TYPE : byte
    {
        ATTACKER = 0,
        BASE = 1
    }

    public enum ENORMAL_ATTACK_SHOW_TYPE : byte
    {
        Normal = 0,
        AttackAndMove = 1,
        AttackAndMoveAndNormal = 2
    }

    public enum ECHAR_CHOICE_ORDER : byte
    {
        NONE = 0,
        GRADE_TYPE = 1,
        LEVEL_TYPE = 2,
        USE_TYPE = 3,
        GET_TYPE = 4,
        RANGE_TYPE = 5,
        ATTACK_TYPE = 6,
        DEFENCE_TYPE = 7,
        COOP_ATTACK_TYPE = 8,
        HP_TYPE = 9
    }

    public enum ESORT_ORDER : byte
    {
        GRADE = 0,
        LEVEL = 1,
        RANGE = 2,
        ATTACK = 3,
        HP = 4,
        NAME = 5,
        COMBATPOWER = 6,
        MATERIAL = 7
    }

    public enum ESORT_DIRECTION : byte
    {
        DECREASE = 0,
        INCREASE = 1
    }

    public enum ECHAR_ORDER_COMPARE : byte
    {
        NONE = 0,
        GRADE = 1,
        GRADE_ASCENDING = 2,
        AWAKEN = 3,
        LEVEL = 4,
        ATTACK_RANGE = 5,
        CHAR_UNIQUE_ID = 6,
        ATTACK = 7,
        DEFENSE = 8,
        COOP_ATTACK = 9,
        HP = 10
    }

    public enum ECHAR_RETURN_ORDER_COMPARE : byte
    {
        NONE = 0,
        SAME = 1,
        LOWER = 2,
        HIGHER = 3
    }

    public enum EMY_PARTY_START_POSION : byte
    {
        SLOT0 = 0,
        SLOT1 = 1,
        SLOT2 = 2,
        SLOT3 = 3,
        SLOT4 = 4,
        SLOT5 = 5,
        SLOT6 = 6,
        SLOT7 = 7,
        SLOT8 = 8,
        SLOT9 = 9,
        SLOT10 = 10,
        SLOT11 = 11,
        SLOT12 = 12,
        SLOT13 = 13,
        SLOT14 = 14
    }

    public enum E_READY_MEMBER_TYPE : byte
    {
        NONE = 0,
        USER = 1,
        ENEMY = 2
    }

    public enum ECHAR_STAT_TYPE : byte
    {
        NONE = 0,
        ATTACK = 1,
        DEFENSE = 2,
        COOP_ATTACK = 3,
        HP = 4,
        CRITICAL_HIT = 5,
        CRITICAL_DAMAGE = 6,
        SPELL_HIT = 7,
        SPELL_RESISTANCE = 8,
        CRITICAL_DEFENSE_RATE = 9,
        CRITICAL_DAMAGE_DECREASE_RATE = 10
    }

    public enum EITEM_TABLE_ID : byte
    {
        MATERIAL_LEVELUP = 101,
        MATERIAL_EVOLUTION = 102,
        MATERIAL_AWAKEN_ROOK = 103,
        MATERIAL_AWAKEN_BISHOP = 104,
        MATERIAL_AWAKEN_KING = 105,
        MATERIAL_AWAKEN_KNIGHT = 106,
        MATERIAL_AWAKEN_QUEEN = 107,
        MATERIAL_AWAKEN_ALL = 108
    }

    public enum EITEM_TYPE : byte
    {
        none = 0,
        lvup_material = 1,
        set_piece = 2,
        core_stone = 3,
        evo_stone = 4,
        direction_stone = 5,
        direction_stone_piece = 6,
        awk_stone = 7,
        nickname_change = 8,
        slot_add = 9,
        randombox_immediately = 10,
        randombox_mail = 11,
        exp_boost = 12,
        event_item = 13,
        legend_stone = 14,
        legend_evo_stone = 15,
        legend_direction_stone = 16,
        legend_direction_stone_piece = 17,
        select_equip_box_mail_1 = 18,
        select_equip_box_mail_2 = 19
    }

    public enum E_PVP_CHAR_TYPE : byte
    {
        NO_CHAR = 0,
        CHAR = 1,
        GIMMICK = 2,
        CHAR_LEADER = 3
    }

    public enum E_PVPUI_ONOFF_TYPE : byte
    {
        BATTLE_LIST = 0,
        BATTLE_READY = 1,
        DEFENCE_READY = 2,
        RECORD_LIST = 3,
        RANKING_LIST = 4,
        REWARD = 5
    }

    public enum ECHARACTER_MATERIAL_TYPE : byte
    {
        NONE = 0,
        MATERIAL = 1,
        EXPEDITION = 2
    }

    public enum ESKILL_CHATER_TYPE : byte
    {
        NONE = 0,
        STORY_CHAPTER = 1,
        PVP = 2,
        GUILD_BATTLE = 3,
        SUMMON_RAID = 4
    }

    public enum ESTAGE_TYPE : byte
    {
        NONE = 0,
        STORY_STAGE = 1,
        CHALLENGE_STAGE = 2,
        PVP_STAGE = 3,
        REALTIME_PVP_STAGE = 4,
        WAVE_STAGE = 5,
        FRIENDSHIP_BATTLE = 6,
        RIVAL = 7,
        GUILD_WAR_STONE = 8,
        GUILD_WAR_BOSS = 9,
        WEEK = 10,
        ARENA = 11,
        WORLD_BOSS = 12,
        EVENT = 13,
        WORLD_BOSS_ATTACK = 14
    }

    public enum ESTAGE_BATTLE_TYPE : byte
    {
        NONE = 0,
        SUDDEN_ATTACK = 1,
        WAVE = 2,
        RAGE_MODE = 3
    }

    public enum ESTAGE_START_TURN_TYPE : byte
    {
        NONE = 0,
        USER_TURN = 1,
        ENEMY_TURN = 2,
        RANDOM = 3
    }

    public enum ECHARACTER_TYPE : byte
    {
        CHARACTER = 0,
        GIMMICK_TOWER = 1,
        BOSS = 2
    }

    public enum ECHARACTER_STAT_TYPE : byte
    {
        NONE = 0,
        HP = 1,
        ATTACK = 2,
        DEFENSE = 3,
        SUPPORT = 4,
        NEXUS = 7,
        BOSS = 8,
        GIMMICK = 9
    }

    public enum eEXPEDITION_STATE
    {
        NONE = 0,
        STAND = 1,
        ONGOING = 2,
        COMPLETE = 3
    }

    public enum EMOVE_TYPE : byte
    {
        NORMAL_MOVE = 0,
        FIXED_GIMMICK = 1,
        MIXED_NORMAL_AND_PATTERN_STRAIGHT = 2,
        FIXED = 3,
        MIXED_NORMAL_AND_PATTERN_STRAIGHT_DIAGONAL = 4,
        MIXED_NORMAL_AND_PATTERN_JUMP = 5,
        USE_NORMAL_SKILL_PATTERN = 6
    }

    public enum ECHAR_ATTACK_RANGE_TYPE : byte
    {
        NONE = 0,
        ROOK = 1,
        BISHOP = 2,
        KING = 3,
        KNIGHT = 4,
        QUEEN = 5,
        WIDE_QUEEN = 6,
        REDUCTION = 10,
        BOSS_FIXED = 100,
        BOSS_MOVE_STRAIGHTLINE = 101,
        BOSS_MOVE_DIAGONAL = 102,
        BOSS_MOVE_JUMP = 103
    }

    public enum ESKILL_NATURAL_TYPE : byte
    {
        NONE = 0,
        NORMAL_SKILL = 1,
        LEADER_SKILL = 2,
        EQUIPMENTSET_SKILL = 3,
        COOPATTACK_SKILL = 4,
        NEXUS_SKILL = 5
    }

    public enum EEQUIPMENT_SKILLTYPE : byte
    {
        NONE = 0,
        COUNTER_ATTACK = 1,
        BLOOD_SUCK = 2,
        MINUS_ORIGIN_HP = 3,
        SWOON = 4,
        SOURCE_DAMAGE_UP = 5
    }

    public enum ESKILL_TIMING_TYPE : byte
    {
        ACTIVE = 0,
        ROUND_START = 1,
        TURN_START = 2,
        DAMAGE_EVENT = 3,
        FINAL_DAMAGE_EVENT = 4,
        TAKE_TILE = 5,
        PRE_MISSION_CHECK = 6,
        TURN_END_1 = 7,
        TURN_END_2 = 8,
        REFLECT = 9,
        TURN_START_1 = 10,
        TURN_END_3 = 11,
        DAMAGED_TARGET_PARTY = 12,
        DAMAGE_EVENT_BEFORE = 13,
        DOING_APPLY_DAMAGE = 14,
        TURN_END_4 = 15,
        FINAL_ALL_DAMAGE_EVENT = 16,
        PRE_ROUND_START = 17,
        NONE = 100
    }

    public enum ESKILL_TERMS_TYPE : byte
    {
        IMMEDIATELY = 0,
        DAMAGED_IN_DAMAGE_EVENT = 1,
        CRITICAL_DAMAGED_IN_DAMAGE_EVENT = 2,
        DAMAGED_IN_CURRENT_TURN = 3,
        CRITICAL_DAMAGED_IN_CURRENT_TURN = 4,
        DIE_MYMEMBER_EXCEPT_ME = 5,
        CHANGE_CURRENT_MY_HP_FROM_OVER50_TO_UNDER_50 = 6,
        CHANGE_CURRENT_MY_HP_FROM_OVER30_TO_UNDER_30 = 7,
        CHANGE_CURRENT_MY_HP_FROM_OVER10_TO_UNDER_10 = 8,
        ATTACK_IN_DAMAGE_EVENT = 9,
        DIE_MYSELF = 10,
        TAGET_DIE = 11,
        CRITICAL_ATTACK_IN_CURRENT_TURN = 12,
        MY_HP_OVER_100 = 13,
        MY_HP_OVER_80 = 14,
        MY_HP_OVER_50 = 15,
        CRITICAL_ATTACK_IN_DAMAGE_EVENT = 16,
        DIE_ENEMY_MEMBER = 17,
        ATTACK_IN_CURRENT_TURN = 18,
        MY_MEMBER_DAMAGED_IN_CURRENT_TURN = 19,
        MY_MEMBER_DIED = 20,
        MY_CHARGING_CANCELED_BY_DAMAGE = 21
    }

    public enum ESKILL_RANGE_TYPE
    {
        NONE = 0,
        CHAR_ATTACK_RANGE = 1,
        ALL = 2
    }

    public enum ESKILL_TARGET_TYPE : short
    {
        NONE = 0,
        ENEMY = 10,
        CURRENT_TURN_USE_DAMAGE_SPELL_CHAR = 11,
        CURRENT_TURN_CHAR_USE_ATTACK_SKILL_TARGET = 12,
        ENEMY_SIDE_EXCEPT_GIMMICK = 13,
        RANDOM_FOE = 14,
        MY_FRIEND = 20,
        MY_FRIEND_EXCEPT_ME = 21,
        MY_FRIEND_SIDE_EXCEPT_ME_AND_GIMMICK = 22,
        MY_FRIEND_EXCEPT_GIMMICK = 23,
        NOT_CARE_FRIEND_OR_FOE = 30,
        EMPTY_TILE_IN_ATTACK_RANGE = 40,
        MYSELF = 100,
        MY_MEMBER_LOWEST_HP = 101,
        MY_FRIEND_USER_ENEMY_PARTY_DEAD_MEMBER = 102,
        MY_FRIEND_SIDE_CHARACTER_ALL = 1000,
        MY_FRIEND_SIDE_CHARACTER_ROOK = 1001,
        MY_FRIEND_SIDE_CHARACTER_BISHIP = 1002,
        MY_FRIEND_SIDE_CHARACTER_KING = 1003,
        MY_FRIEND_SIDE_CHARACTER_KNIGHT = 1004,
        MY_FRIEND_SIDE_CHARACTER_QUEEN = 1005,
        ENEMY_SIDE_CHARACTER_ALL = 2000,
        ENEMY_SIDE_CHARACTER_ROOK = 2001,
        ENEMY_SIDE_CHARACTER_BISHOP = 2002,
        ENEMY_SIDE_CHARACTER_KING = 2003,
        ENEMY_SIDE_CHARACTER_KNIGHT = 2004,
        ENEMY_SIDE_CHARACTER_QUEEN = 2005
    }

    public enum ESKILL_TYPE : short
    {
        NONE = 0,
        CHANGE_POSITION_FRIEND_1AP = 1,
        CHANGE_POSITION_ENEMY_1AP = 2,
        DAMAGE = 3,
        RELOCATE_FRIEND_1AP = 4,
        RELOCATE_ENEMY_1AP = 5,
        RELOCATE_ALL_1AP = 6,
        SUMMON_GIMMICK_1AP = 7,
        REMOVE_BUFF_ATTACKRANGE_1AP = 8,
        REMOVE_BUFF_ALL_1AP = 9,
        PRE_USE_DEBUFF_ATTACKRANGE_1AP = 10,
        MAKE_EMPTY_TILE = 11,
        PRE_USE_DEBUFF_ALL_1AP = 12,
        PRE_USE_BUFF_ATTACKRANGE_1AP = 13,
        PRE_USE_BUFF_ALL_1AP = 14,
        REMOVE_DEBUFF_ATTACKRANGE_1AP = 15,
        REMOVE_DEBUFF_ALL_1AP = 16,
        HEAL_ATTACKRANGE_1AP = 17,
        HEAL_ALL_1AP = 18,
        POST_USE_DEBUFF_ATTACKRANGE_1AP = 19,
        POST_USE_DEBUFF_ALL_1AP = 20,
        POST_BUFF_ATTACKRANGE_1AP = 21,
        POST_BUFF_ALL_1AP = 22,
        SUMMON_GIMMICK_0AP = 23,
        REMOVE_BUFF_ATTACKRANGE_0AP = 24,
        REMOVE_BUFF_ALL_0AP = 25,
        PRE_USE_DEBUFF_ATTACKRANGE_0AP = 26,
        PRE_USE_DEBUFF_ALL_0AP = 27,
        PRE_USE_BUFF_ATTACKRANGE_0AP = 28,
        PRE_USE_BUFF_ALL_0AP = 29,
        REMOVE_DEBUFF_ATTACKRANGE_0AP = 30,
        REMOVE_DEBUFF_ALL_0AP = 31,
        HEAL_ATTACKRANGE_0AP = 32,
        HEAL_ALL_0AP = 33,
        POST_USE_DEBUFF_ATTACKRANGE_0AP = 34,
        POST_USE_DEBUFF_ALL_0AP = 35,
        POST_USE_BUFF_ATTACKRANGE_0AP = 36,
        POST_USE_BUFF_ALL_0AP = 37,
        NON_TARGET_MARK = 38,
        PASSIVE_USE_NORMAL_SKILL = 99,
        REVIVAL = 100,
        REVIVAL_ALL = 101
    }

    public enum ESPELL_TERMS_TYPE : byte
    {
        NONE = 0,
        CRITICAL_ATTACK_IN_DAMAGE_EVENT = 1,
        ATTACK_TARGET_DIED_IN_DAMAGE_EVENT = 2,
        ENEMY_IN_MY_RANGE = 3,
        POWER_HIT = 4,
        APPLY_SPELL_WHEN_SPELL_SUCCESS_IN_CURRENT_HIT = 5,
        APPLY_SPELL_WHEN_SPELL_FAIL_IN_CURRENT_HIT = 6,
        TARGET_HP_UNDER_MY_HP = 7,
        TARGET_HP_OVER_MY_HP = 8,
        TARGET_DEFENSE_UNDER_MY_DEFENSE_50 = 9,
        ACTION_NOT_YET = 10,
        GIMMICK_TOWER_IN_CLOSE = 11,
        ONLY_ONE_IN_PARTY = 12,
        NOT_ONLY_ONE_IN_PARTY = 13,
        MY_PARTY_MEMBER_LESS_THAN_ENEMY_PARTY_MEMBER = 14,
        SOURCE_HP_FULL = 15,
        SOURCE_APPLIED_SPELL_SHIELD = 16,
        SOURCE_APPLIED_SPELL_INVINCIBLE = 17,
        ATTACKER_COUNT_OVER_TWO = 18,
        ATTACKER_COUNT_OVER_THREE = 19,
        ATTACKER_COUNT_OVER_FOUR = 20,
        SPELL_TARGET_COUNT_OVER_THREE = 21,
        SPELL_TARGET_COUNT_OVER_FOUR = 22,
        SPELL_TARGET_HP_OVER_50 = 23,
        SPELL_TARGET_HP_UNDER_50 = 24,
        COOLTIME_NOT_ZERO_ACTIVE_SKILL2 = 25,
        COOLTIME_NOT_ZERO_ACTIVE_SKILL3 = 26,
        TARGET_ATTACK_UNDER_MY_ATTACK = 27,
        TARGET_ATTACK_OVER_MY_ATTACK = 28,
        TARGET_IN_MY_RANGE = 29,
        TARGET_STAMP_DEBUFF_FROST_HAVE_OVER_ONE = 30,
        SOURCE_HIDE = 31,
        SOURCE_NOT_APPLIED_BOSSSHIELD_AND_WEAKNAKEDNESS = 32,
        SOURCE_NOT_APPLIED_BOSSSHIELD = 33,
        SOURCE_APPLIED_OVERLAPSTAMP_5 = 34,
        SOURCE_APPLIED_OVERLAPSTAMP_10 = 35,
        TARGET_COUNT_ONE_BELOW = 36,
        TARGET_COUNT_TWO_BELOW = 37,
        CHAIN_SPELL_TERMS = 38,
        TARGET_APPLIED_OVER_KEEPDAMAGE_5 = 39
    }

    public enum ESPELL_TARGET_GROUP_TYPE : byte
    {
        NONE = 0,
        IN_SKILL_TARGET = 1,
        OUT_SKILL_TARGET = 2,
        ALL_SKILL_TARGET = 3
    }

    public enum ESPELL_TARGET_TYPE : byte
    {
        NONE = 0,
        SKILL_TARGET_ALL = 1,
        ME = 2,
        FREEZED = 3,
        NOT_ACTION = 4,
        SELECT_TARGET = 5,
        NOT_SELECT_TARGET = 6,
        SWOON_TARGET = 7,
        SLEEP_TARGET = 8,
        MY_PARTY = 9,
        ENEMY_PARTY = 10,
        SKILL_TARGET_ALL_EXCEPT_ME = 11,
        STONED = 12,
        SILENTED = 13,
        MUTATIONED = 14,
        SKILL_TARGET_ALL_EXCEPT_NEXUS = 15,
        BOSS = 16,
        GIMMICK_TOWER = 17,
        HP_PERCENT_LOWEST_IN_SOURCE_PARTY = 18,
        CURRENT_ATTACK_VALUE_HIGHEST_IN_SOURCE_PARTY = 19,
        RANDOM_IN_SOURCE_PARTY = 20,
        HP_PERCENT_LOWEST = 21,
        ATTACK_VALUE_HIGHEST = 22,
        RANDOM = 23,
        ME_AND_TARGET = 24,
        ATTACK_RANGE_ROOK_TARGET = 25,
        ATTACK_RANGE_BISHOP_TARGET = 26,
        ATTACK_RANGE_KING_TARGET = 27,
        ATTACK_RANGE_KNIGHT_TARGET = 28,
        ATTACK_RANGE_QUEEN_TARGET = 29,
        CHARACTER_STAT_TYPE_HP_TARGET = 30,
        CHARACTER_STAT_TYPE_ATTACK_TARGET = 31,
        CHARACTER_STAT_TYPE_DEFENSE_TARGET = 32,
        CHARACTER_STAT_TYPE_SUPPORT_TARGET = 33,
        REDUCE_ATTACK_RANGE_TARGET = 34,
        SHIELD_APPLIED_TARGET = 35,
        STAMP_FIVE_TARGET = 36,
        STAMP_ONE_TARGET = 37,
        CURRENT_HP_OVER_50_TARGET = 38,
        CURRENT_HP_BELOW_50_TARGET = 39
    }

    public enum ESPELL_FUNCTION_TYPE : byte
    {
        NONE = 0,
        FUNCTION_1 = 1,
        FUNCTION_2 = 2,
        FUNCTION_3 = 3,
        FUNCTION_4 = 4,
        FUNCTION_5 = 5,
        FUNCTION_6 = 6,
        FUNCTION_7 = 7,
        FUNCTION_8 = 8,
        FUNCTION_9 = 9,
        FUNCTION_10 = 10,
        FUNCTION_11 = 11,
        FUNCTION_12 = 12,
        FUNCTION_13 = 13,
        FUNCTION_14 = 14,
        FUNCTION_15 = 15
    }

    public enum ESPELL_CATEGORY_TYPE_01 : short
    {
        NONE = 0,
        DEBUFF = 1000,
        BUFF = 1001
    }

    public enum ESPELL_CATEGORY_TYPE_02 : short
    {
        NONE = 0,
        ATTACK = 2000,
        HEAL = 2001,
        NOT_ACTION = 2002,
        FORCE_MOVE = 2003,
        ADJUST_DAMAGE = 2004,
        ADJUST_HEAL = 2005,
        SKIP_DAMAGE_CALCULATE_SOME = 2006
    }

    public enum ESPELL_BASE_VALUE_TYPE : byte
    {
        NONE = 0,
        ONE = 1,
        SOURCE_CURRENT_ATTACK_VALUE = 2,
        SOURCE_CURRENT_DEFENSE_VALUE = 3,
        TARGET_BUFF_NOT_100_SPELL_COUNT = 4,
        TARGET_DEBUFF_NOT_100_SPELL_COUNT = 5,
        ACTUAL_SKILL_TARGET = 6,
        SOURCE_CURRENT_HP = 7,
        SOURCE_ORIGIN_HP = 8,
        TARGET_CURRENT_HP = 9,
        TARGET_ORIGIN_HP = 10,
        SOURCE_SPEND_HP_RATE = 11,
        SOURCE_CURRENT_HP_RATE = 12,
        TARGET_ORIGIN_ATTACK_VALUE = 13,
        TARGET_ORIGIN_DEFENSE_VALUE = 14,
        TARGET_ORIGIN_CRITICAL_RATE = 15,
        TARGET_ORIGIN_SPELL_RESISTANCE_RATE = 16,
        TARGET_ORIGIN_COOP_ATTACK = 17,
        TARGET_ORIGIN_CRITICAL_DAMAGE_RATE = 18,
        TARGET_ORIGIN_SPELL_HIT_RATE = 19,
        TARGET_CURRENT_ATTACK_VALUE = 20,
        TARGET_CURRENT_DEFENSE_VALUE = 21,
        TARGET_CURRENT_CRITICAL_RATE = 22,
        TARGET_CURRENT_SPELL_RESISTANCE_RATE = 23,
        TARGET_CURRENT_COOP_ATTACK = 24,
        TARGET_CURRENT_CRITICAL_DAMAGE_RATE = 25,
        TARGET_CURRENT_SPELL_HIT_RATE = 26,
        DIE_TARGET_COUNT = 27,
        SOURCE_CURRENT_ACTION_POINT = 28,
        SOURCE_MAX_ACTION_POINT = 29,
        TARGET_CURRENT_ACTION_POINT = 30,
        TARGET_MAX_ACTION_POINT = 31,
        TARGET_CURRENT_CRITICAL_DEFENSE_RATE = 32,
        TARGET_CURRENT_CRITICAL_DAMAGE_DECREASE_RATE = 33,
        SOURCE_CURRENT_COOP_ATTACK_VALUE = 34,
        TARGET_CURRENT_HP_RATE = 35,
        CURRENT_DIED_USER_PARTY_CHARACTER_COUNT = 36,
        CURRENT_DIED_USER_FRIDND_PARTY_CHARACTER_COUNT = 37,
        CURRENT_DIED_USER_PARTY_CHARACTER_COUNT_ALL = 38,
        CURRENT_DIED_ENEMY_PARTY_CHARACTER_COUNT = 39,
        CURRENT_DIED_ENEMY_FRIDND_PARTY_CHARACTER_COUNT = 40,
        CURRENT_DIED_ENEMY_PARTY_CHARACTER_COUNT_ALL = 41,
        MY_PARTY_MEMBER_COUNT = 42,
        ENEMY_PARTY_MEMBER_COUNT = 43,
        DISTANCE_SOURCE_TARGET = 44,
        TARGET_SHIELD_VALUE = 45,
        TOTAL_DAMAGE_OF_ONE_SKILL_ATTACKER = 46,
        SOURCE_BUFF_NOT_100_SPELL_COUNT = 47,
        SOURCE_DEBUFF_NOT_100_SPELL_COUNT = 48,
        TOTAL_SOURCE_COUNT_INCLUDE_COOP = 49,
        TARGET_DAMAGE_OF_ONE_HIT = 50,
        SOURCE_SHIELD_VALUE = 51,
        TOTAL_DAMAGE_OF_ONE_SKILL_TARGET = 52,
        TARGET_HAVE_STAMP_DEBUFF = 53,
        TARGET_HAVE_KEEP_DAMAGE_NOT_100 = 54,
        SOURCE_REDUCE_HP = 55,
        SOURCE_OVERLAP_STAMP_COUNT = 56,
        SOURCE_SPEND_HP_RATE2 = 57
    }

    public enum ESPELL_REMOVE_TYPE : byte
    {
        BASE = 0,
        BASE_FINALDAMAGED = 2,
        BASE_USE_DAMAGE_SKILL = 6,
        BASE_MY_PARTY_TURN_START = 7,
        BASE_SOURCE_PAWN_DIE = 8,
        BASE_FINALDAMAGED_OR_USE_DAMAGE_SKILL = 9,
        BASE_EXPAND_ATTACK_RANGE = 10,
        BASE_REDUCE_ATTACK_RANGE = 11,
        BASE_VALUE01_ZERO = 12,
        BASE_USE_COOP_SKILL = 13,
        CHARACTER_MOVE_POSITION = 14,
        CHARACTER_FULL_HP = 15,
        CHARACTER_ACTIVE_ON = 16,
        APPLYED_SPELL_SWOON = 17,
        APPLYED_SPELL_SLEEP = 18,
        APPLYED_SPELL_STONE = 19,
        APPLYED_SPELL_FREEZE = 20,
        APPLYED_SPELL_SILENT = 21,
        CAN_NOT_KILL_EMEMY = 22,
        BASE_FINALDAMAGED_CAN_NOT_KILL_EMEMY = 23,
        BASE_NOT_REMOVE_MAX_SPELL_COUNT = 24
    }

    public enum ESPELL_TYPE : short
    {
        NONE = 0,
        GROW_ATTACK_BY_BASE_VALUE = 1,
        INVERSE_GROW_ATTACK_BY_BASE_VALUE = 2,
        HEAL = 3,
        ORIGIN_HP_UP = 4,
        BLOOD_SUCK = 5,
        KEEP_DAMAGE = 6,
        FREEZE = 7,
        SWOON = 8,
        SLEEP = 9,
        KNOCK_BACK = 10,
        IGNORE_DEBUFF = 11,
        IGNORE_KEEP_DAMAGE = 12,
        IGNORE_CANNOT_ACTION = 13,
        IGNORE_CAN_NOT_HEAL = 14,
        CAN_NOT_HEAL = 15,
        CAN_NOT_APPLY_BUFF = 16,
        CAN_NOT_COOP = 17,
        REFLECT_DAMAGE = 18,
        COUNTER_ATTACK = 19,
        ADDITIONAL_DAMAGE = 20,
        REMOVE_DEBUFF = 21,
        REMOVE_BUFF = 22,
        STEAL_BUFF = 23,
        REVIVAL = 24,
        SILENT = 25,
        MAKE_AVERAGE_HP = 26,
        INSTANT_DESPAIR = 27,
        PIERCING = 28,
        SHIELD = 29,
        PATIENCE = 30,
        SHARE_DAMAGE = 32,
        ATTACK_VALUE_UP = 33,
        DEFENSE_UP = 34,
        CRITICAL_RATE_UP = 35,
        SPELL_RESISTANCE_UP = 36,
        COOP_ATTACK_VALUE_UP = 37,
        ATTACK_VALUE_DOWN = 38,
        DEFENSE_DOWN = 39,
        CRITICAL_RATE_DOWN = 40,
        COOP_ATTACK_VALUE_DOWN = 41,
        TARGET_DAMAGE_UP = 42,
        TARGET_DAMAGE_DOWN = 43,
        HEAL_VALUE_UP = 44,
        HEAL_VALUE_DOWN = 45,
        COOL_TIME_UP = 46,
        COOL_TIME_DOWN = 47,
        HP_DOWN = 48,
        BUFF_TURN_DOWN = 49,
        DEBUFF_TURN_UP = 50,
        IGNORE_CRITICAL = 51,
        IGNORE_PIERCING = 52,
        INVINCIBLE = 53,
        REMOVE_KEEP_DAMAGE = 54,
        REMOVE_CAN_NOT_ACTION = 55,
        IGNORE_KNOCK_BACK = 56,
        IGNORE_DESPAIR = 57,
        INSTANT_DEATH = 58,
        PUSH_OUT = 59,
        KEEP_HEAL = 60,
        IGNORE_FREEZE = 61,
        IGNORE_SWOON = 62,
        IGNORE_SLEEP = 63,
        IGNORE_SILENT = 64,
        CRITICAL_DAMAGE_RATE_UP = 65,
        HIT_RATE_UP = 66,
        CRITICAL_DAMAGE_RATE_DOWN = 67,
        HIT_RATE_DOWN = 68,
        SPELL_RESISTANCE_DOWN = 69,
        BUFF_TURN_UP = 70,
        DEBUFF_TURN_DOWN = 71,
        MUTATION = 72,
        PULL = 73,
        IGNORE_MUTATION = 74,
        IGNORE_PULL = 75,
        IGNORE_PUSH_OUT = 76,
        IGNORE_FORCE_MOVE = 77,
        REDUCE_ATTACK_RANGE = 78,
        BOMB = 79,
        RELEASE_BOMB = 80,
        BURST_BOMB = 81,
        MAKE_AVERAGE_HP_02 = 83,
        ATTACK_VALUE_UP_CAN_OVERLAP = 84,
        GOTO_BACK = 85,
        MAKE_BLANK_TILE = 86,
        INSTANT_REVIVAL = 88,
        SUMMON_GIMMICK_TOWER = 89,
        CHARM = 90,
        STONE = 91,
        CURRENT_AP_UP = 92,
        DEFAULT_AP_DOWN = 93,
        CAN_DOUBLE_ACTION = 94,
        CAN_NOT_MOVE = 95,
        MINUS_ORIGIN_HP = 97,
        SOURCE_DAMAGE_UP = 98,
        SOURCE_DAMAGE_DOWN = 99,
        COOP_ATTACK = 100,
        REFLECT_DEBUFF = 101,
        CRITICAL_DEFENSE_RATE_UP = 104,
        CRITICAL_DAMAGE_DECREASE_RATE_UP = 105,
        IGNORE_STONE = 106,
        BURST_KEEP_DAMAGE = 107,
        SUMMON_GIMMICK_TOWER_MAX_5 = 111,
        CRITICAL_PIERCING = 112,
        EXPAND_ATTACK_RANGE = 113,
        HIDE = 114,
        COUNT_SHIELD = 115,
        COOL_TIME_DOWN_BY_RESET = 116,
        SHIELD_VALUE_UP = 117,
        LIMIT_MAX_DAMAGE = 118,
        IGNORE_STRONG_BUFF = 119,
        CHARACTER_LOCK = 120,
        PASSIVE_SHIELD = 121,
        AP_CONSUME_DECREASE = 122,
        PROVOCATION = 123,
        BLOCK_BY_ATTACK_ORDER = 124,
        FIXED_STAT_ATTACK = 125,
        FIXED_STAT_DEFENSE = 126,
        DONT_REMOVE_SPELL_TYPE = 127,
        MY_PARTY_COUNTER_ATTACK = 128,
        DIVIDE_DAMAGE_BATTLE_LINE = 129,
        BOSS_PHASE_CHANGE = 130,
        BLOOD_SUCK_MY_PARTY = 131,
        CURSE = 132,
        SILENT_GUILD_BOSS = 134,
        PIERCING_BUFF = 137,
        TWO_BOSS_COOP_ANIMATION_PLAY = 138,
        WATING_SKILL_CANCEL_INFO = 139,
        REFLECT_DAMAGE_IGNORE_STRONG_BUFF = 140,
        TWO_BOSS_COOP_HP_SHARE = 141,
        OVERLAP_STAT_BY_SPELL_OVERLAP = 142,
        STAMP_DEBUFF = 143,
        CAN_NOT_REVIVAL = 144,
        STAMP_DEBUFF_FROST = 145,
        BOSS_SHIELD = 146,
        WEAK_NAKEDNESS = 147,
        CAN_NOT_HIDE = 148,
        BOSS_SHIELD_ADDITIONAL_DAMAGE = 149,
        OVERLAP_STAMP = 150,
        TARGET_DAMAGE_UP_BOSS = 151,
        SOURCE_DAMAGE_UP_BOSS = 152,
        SOURCE_DAMAGE_UP_2 = 153,
        IGNORE_CHAIN_SKILL = 154,
        SPELL_VALUE_DOWN = 155,
        PIERCING_DEFENSE_PERCENT = 157,
        BLOOD_SUCK_BUFF = 158,
        ORIGIN_CURRENT_HP_UP = 159,
        ADDITIONAL_DAMAGE_BY_SPELL_TYPE = 160,
        PASSIVE_USE_ACTIVE_SKILL_1 = 200,
        PASSIVE_USE_ACTIVE_SKILL_2 = 201,
        PASSIVE_USE_ACTIVE_SKILL_3 = 202,
        PASSIVE_USE_ACTIVE_SKILL_4 = 203,
        PASSIVE_USE_ACTIVE_SKILL_5 = 204,
        CHANGE_POSITION = 501,
        CHANGE_POSITION_RETURN = 502,
        CHANGE_POSITION_DIRECTION = 503,
        CHANGE_POSITION_RETURN_DIRECTION = 504,
        RELOCATE = 505,
        TELEPORT = 506,
        IGNORE_DEFENSE_DOWN = 601,
        REMOVE_IGNORE_PIERCING = 602,
        REMOVE_OVERLAP_STAMP = 603,
        LEADER_SKILL_ORIGIN_HP_UP = 1000,
        LEADER_SKILL_ATTACK_UP = 1001,
        LEADER_SKILL_DEFENSE_UP = 1002,
        LEADER_SKILL_COOP_ATTACK_UP = 1003,
        LEADER_SKILL_CRITICAL_RATE_UP = 1004,
        LEADER_SKILL_CRITICAL_DAMAGE_RATE_UP = 1005,
        LEADER_SKILL_SPELL_HIT_UP = 1006,
        LEADER_SKILL_SPELL_RESISTANCE_UP = 1007,
        LEADER_SKILL_CRITICAL_DEFENSE_RATE_UP = 1008,
        LEADER_SKILL_CRITICAL_DAMAGE_DECREASE_RATE_UP = 1009,
        LEADER_SKILL_ORIGIN_HP_DOWN = 1010,
        LEADER_SKILL_ATTACK_DOWN = 1011,
        LEADER_SKILL_DEFENSE_DOWN = 1012,
        LEADER_SKILL_COOP_ATTACK_DOWN = 1013,
        LEADER_SKILL_CRITICAL_RATE_DOWN = 1014,
        LEADER_SKILL_CRITICAL_DAMAGE_RATE_DOWN = 1015,
        LEADER_SKILL_SPELL_HIT_DOWN = 1016,
        LEADER_SKILL_SPELL_RESISTANCE_DOWN = 1017,
        LEADER_SKILL_CRITICAL_DEFENSE_RATE_DOWN = 1018,
        LEADER_SKILL_CRITICAL_DAMAGE_DECREASE_RATE_DOWN = 1019,
        NEXUS_SKILL_ORIGIN_HP_UP = 2010,
        NEXUS_SKILL_ORIGIN_ATTACK_UP = 2011,
        NEXUS_SKILL_ORIGIN_DEFENSE_UP = 2012,
        NEXUS_SKILL_ORIGIN_COOP_ATTACK_UP = 2013,
        NEXUS_SKILL_ORIGIN_CRITICAL_DAMAGE_RATE_UP = 2014
    }

    public enum ESPELL_TEXT_COLOR : byte
    {
        NONE = 0,
        RED = 1,
        BLUE = 2,
        GREEN = 3,
        GRAY = 4
    }

    public enum ESPELL_ANIMATION_TYPE : byte
    {
        NONE = 0,
        FREEZE_ANIMATION = 1,
        STUN_ANIMTION = 2
    }

    public enum ESPELL_TEXT_SHOW_TYPE : byte
    {
        NONE = 0,
        SHOW_DAMAGE = 1,
        SHOW_DAMAGE_AND_SPELL_TEXT = 2,
        SHOW_SPELL_TEXT = 3
    }

    public enum ETURN_ACTION_TYPE : byte
    {
        NONE = 0,
        TURN_END = 1,
        MOVE_TO_TILE = 2,
        USE_SKILL = 3,
        DRAW_GAME = 4,
        PATTERN_MOVE_ATTACK_PREPARE = 5,
        PATTERN_MOVE_ATTACK_START = 6
    }

    public enum ECHARACTER_UPGRADE_TYPE : byte
    {
        NORMAL = 0,
        EVOLUTION = 1,
        AWAKEN = 2
    }

    public enum EEQUIPMENT_SLOT : byte
    {
        NONE = 0,
        SET_STONE = 1,
        WEAPON = 2,
        SHIELD = 3,
        ARMOR = 4,
        GLOVEDS = 5,
        NECTLACE = 6,
        RING = 7
    }

    public enum ERELIC_SLOT : byte
    {
        NONE = 0,
        _1 = 8,
        _2 = 9
    }

    public enum EEQUIPMENT_SET_TYPE : byte
    {
        NONE = 0,
        AWAKEN = 1,
        ATTACK_UP = 2,
        DEFENSE_UP = 3,
        COOPATTACK_UP = 4,
        HP_UP = 5,
        CRITICAL_HIT_UP = 6,
        CRITICAL_DAMAGE_UP = 7,
        SPELL_HIT_UP = 8,
        SPELL_RESISTANCE_UP = 9,
        COUNTER_ATTACK = 10,
        BLOOD_SUCK = 11,
        DESTROY = 12,
        SWOON = 13
    }

    public enum EEQUIPMENT_STAT_TYPE : byte
    {
        NONE = 0,
        ATTACK = 1,
        ATTACK_RATE = 2,
        DEFENSE = 3,
        DEFENSE_RATE = 4,
        HP = 5,
        HP_RATE = 6,
        COOPATTACK = 7,
        COOPATTACK_RATE = 8,
        CRITICAL_HIT_RATE = 9,
        CRITICAL_DAMAGE_RATE = 10,
        SPELL_HIT_RATE = 11,
        SPELL_RESISTANCE_RATE = 12
    }

    public enum EEQUIPMENT_ITEM_TYPE : byte
    {
        NONE = 0,
        ATTACK_MATERIAL = 1,
        DEFENSE_MATERIAL = 2,
        HP_MATERIAL = 3,
        COOPATTACK_MATERIAL = 4,
        CIRITICAL_MATERIAL = 5,
        SPELL_MATERIAL = 6
    }

    public enum EGAME_GOODS_TYPE : byte
    {
        NONE = 0,
        CHAR = 1,
        ITEM = 2,
        EQUIPMENT = 3,
        COSTUME = 4,
        LOBBY_BG = 5,
        GOLD = 12,
        ELYON = 13,
        PVP_TICKET = 14,
        PVE_TICKET = 15,
        NORMAL_SUMMON_TICKET = 16,
        HIGH_SUMMON_TICKET = 17,
        FRIENDSHIP_POINT = 18,
        LEGEND_SUMMON_TICKET = 19,
        CHALLENGE_TICKET = 20,
        HONOR_POINT = 21,
        ROOK_SUMMON_TICKET = 22,
        BISHOP_SUMMON_TICKET = 23,
        KING_SUMMON_TICKET = 24,
        KNIGHT_SUMMON_TICKET = 25,
        QUEEN_SUMMON_TICKET = 26,
        ANCIENT_SUMMON_TICKET = 27,
        ANCIENT_RUNE_TICKET = 28,
        FRIENDLY_MATCH_TICKET = 29,
        FOURSTAR_SUMMON_TICKET = 30,
        EQUIP_CHALLENGE_TICKET = 31,
        SEAL_OF_MOONLIGHT = 32,
        SEAL_OF_FLAME = 33,
        SEAL_OF_AQUA = 34,
        SEAL_OF_PLANT = 35,
        SEAL_OF_SUN = 36,
        GUILD_WAR_STONE_TICKET = 37,
        GUILD_WAR_GOD_TICKET = 38,
        GUILD_WAR_COIN = 39,
        MORIA_PIECE = 40,
        ARENA_TICKET = 41,
        SUMMON_RAID_TICKET = 42,
        FIVESTAR_SELECT_SUMMON_TICKET = 43,
        SOUL_STONE = 45,
        DIMENSION_ENERGY = 50,
        MOON_PIECE = 51,
        FOURSTAR_SELECT_SUMMON_TICKET = 52,
        LEGEND_SELECT_SUMMON_TICKET = 53,
        EVENT_CASH = 54,
        LEGEND_MORIA_PIECE = 55,
        KIRKE_PIECE = 56,
        DIMENSION_ENERGY_ATTACK = 57,
        ARENA_HONOR_REWARD_TICKET = 58,
        ARENA_THREE_STAR_REWARD_TICKET = 59
    }

    public enum EBATTLE_RANK_REQUEST_TYPE : byte
    {
        NORMAL = 0,
        RESET = 1,
        COMPLETE = 2
    }

    public enum EPROPERTY_TYPE : byte
    {
        NONE = 0,
        GOLD = 1
    }

    public enum EDungeonClearMissionType : byte
    {
        NONE = 0,
        KILL_ALL_ENEMY = 1,
        KILL_BOSS = 2,
        KILL_ALL_ENEMY_OR_KILL_NEXUS = 3,
        KILL_ALL_PLACEMENT_GIMMICK = 4,
        REACH_POS_FOR_TUTORIAL = 5,
        MINIMUM_BOSS_HP_FOR_TUTORIAL = 6
    }

    public enum EDungeonClearDefeatType : byte
    {
        NONE = 0,
        DIE_ALL_MY_MEMBER = 1,
        DIE_ALL_MY_MEMBER_OR_DIE_NEXUS = 2
    }

    public enum EDungeonRankMissionType : short
    {
        NONE = 0,
        USE_SKILL_TWO_IN_ONE_TURN = 1,
        KILL_ENEMIES = 2,
        KILL_ENEMIES_IN_ONE_ACTION = 3,
        USE_ALL_AP = 4,
        USE_COOP = 5,
        KILL_ENEMY_USE_COOP = 6,
        KILL_GIMMICK = 7,
        KILL_ENEMIES_FIRST_TURN = 8,
        USE_COOP_FIRST_TURN = 9,
        CLEAR_BATTLE_KEEP_ALIVE_MY_MEBERS = 100,
        CLEAR_BATTLE_RECEIVE_COOP = 101,
        CLEAR_BATTLE_KEEP_ALIVE_ENEMIES = 102,
        CLEAR_INCLUDE_MOVE_TYPE_MEMBERS = 103,
        CLEAR_NOT_INCLUDE_MOVE_TYPE_MEMBERS = 104,
        CLEAR_NOT_SAME_MOVE_TYPE_MEMBERS = 105,
        CLEAR_PARTY_MEMBERS_HP_VALUE_OVER = 106,
        CLEAR_NOT_INCLUDE_FRIEND_USER_PAWN = 107,
        CLEAR_INCLUDE_FRIEND_USER_PAWN = 108,
        CLEAR_BATTLE_SUCCESS_CLEAR_MISSION = 999
    }

    public enum EDungeonRankMissionResultType : byte
    {
        NONE = 0,
        SUCCESS = 1,
        FAIL = 2
    }

    public enum EBATTLE_RESULT_TYPE
    {
        NONE = 0,
        SUCCESS = 1,
        FAIL = 2,
        DRAW = 3
    }

    public enum EPvPCharacterType
    {
        NONE = -1,
        CHARACTER = 0,
        NEXUS = 1
    }

    public enum EPvPBattleResultType
    {
        NONE = 0,
        FAIL = 1,
        SUCCESS = 2
    }

    public enum ESKILL_DIVIDE_TYPE
    {
        ALL = 0,
        PASSIVE = 1,
        ACTIVE = 2
    }

    public enum EAI_CUSTOMIZE_TARGET_OPTION_TYPE : byte
    {
        NONE = 0,
        DEFAULT = 1,
        BOSS = 2,
        GIMMICK = 3,
        NEXUS = 4
    }

    public enum EAI_SITUATION_TYPE : byte
    {
        NONE = 0,
        CAN_COOP = 1,
        CURRENT_HP_50_LESS_IN_ALL_FRIEND = 2,
        CAN_ATTACK_MEMBER = 3,
        CAN_NOT_ATTACK_MEMBER = 4,
        ALL_MEMBER_GIMMICK = 5,
        CURRENT_HP_50_OVER_IN_MEMBER = 6,
        ONLY_ONE_MEMBER_REMAIN = 7,
        ONLY_ONE_BOSS_REMAIN = 8,
        NO_ENEMY_TARGET_EXIST = 9,
        BOSS_WAITING_COOL_SKILL_COOLTIME_ZERO = 10,
        ENEMY_EXIST_IN_BOSS_ATTACKRANGE = 11,
        ENEMY_NOT_EXIST_IN_BOSS_ATTACKRANGE = 12,
        FIRST_TURN_IN_CURRENT_ROUND = 13
    }

    public enum EAI_MOVE_CHARACTER_TYPE : byte
    {
        NONE = 0,
        FOE_IN_RANGE_MEMBER = 1,
        CURRENT_HP_30_LESS_MEMBER = 2,
        CURRENT_HP_30_OVER_MEMBER = 3,
        NOT_FOE_IN_RANGE_MEMBER = 4,
        CAN_MOVE_MEMBER = 5,
        ENEMY_IN_RANGE_MAYBE_CAN_DIE_MY_MEMBER_TARGET_EXCEPT_OBSTACLE_GIMMICK = 6,
        BOSS_CHARACTER = 7,
        MY_MEMBER_IN_WARNING_TILE = 8,
        MY_MEMBER_NOT_EXIST_PRIORITY_TARGET_IN_RANGE = 9,
        MY_MEMBER_NOT_EXIST_NEXUS_IN_RANGE = 10
    }

    public enum EAI_MOVE_POSITION_TYPE : byte
    {
        NONE = 0,
        NOT_WARNING_TILE_RANGE = 1,
        NOT_FOE_RANGE = 2,
        MANY_MEMBER_RANGE = 3,
        CURRENT_HP_30_LESS_IN_FOE_RANGE_CAN_ATTACK_NEXT_TURN = 4,
        CAN_COOP_NEXT_TURN = 5,
        CAN_ATTACK_NEXT_TURN = 6,
        IN_FOE_RANGE = 7,
        IN_MY_RANGE = 8,
        NOT_FRIEND_RANGE = 9,
        CAN_ATTACK_PRIORITY_TARGET_NEXT_TURN = 10,
        FOR_CAN_BIG_BOSS_ATTACK = 11
    }

    public enum EAI_MOVE_CHARACTER_PRIORITY_TYPE : byte
    {
        NONE = 0,
        CURRENT_HP_MIN_MEMBER = 1,
        CURRENT_HP_MAX_MEMBER = 2,
        CURRENT_ATTACK_MAX_MEMBER = 3,
        RANDOM = 4,
        USER_CUSTOM = 99
    }

    public enum EAI_MOVE_POSITION_PRIORITY_TYPE : byte
    {
        NONE = 0,
        NOT_IN_FOE_RANGE = 1,
        IN_FOE_RANGE = 2,
        CAN_ATTACK_NEXT_RANGE = 3,
        RANDOM = 4,
        CLOSE_TARGET_IN_RANGE = 5,
        MAX_Y_POSITION = 6
    }

    public enum EAI_SKILL_TARGET_PARTY_TYPE : byte
    {
        NONE = 0,
        FOE_INCLUDE_GIMMICK = 1,
        FOE_EXCLUDE_GIMMICK = 2,
        FRIEND_INCLUDE_GIMMICK = 3,
        FRIEND_EXCLUDE_GIMMICK = 4,
        FOE_FRIEND_INCLUDE_GIMMICK = 5,
        DEAD_MEMBER_FRIENDPARTY_IN_USER_ENEMY = 6,
        EMPTY_TILE = 7
    }

    public enum EAI_SKILL_TARGET_TYPE
    {
        NONE = 0,
        ALL_FILTERING_TARGET = 1,
        CAN_COOP_ATTACK_TARGET = 2,
        CURRENT_HP_50_LESS_TARGET = 3,
        CURRENT_HP_50_LESS_FRIEND_IN_RANGE_TARGET = 4,
        FRIEND_IN_RANGE_TARGET = 5,
        MAYBE_CAN_DIE_TARGET = 6,
        ENEMY_IN_RANGE_FRIEND_TARGET = 7,
        ENEMY_IN_RANGE_EMPTY_TILE = 8,
        CENTER_MAP_EMPTY_TILE = 9,
        MEMBER_RANGE_EMPTY_TILE = 10,
        ENEMY_OUT_RANGE_EMPTY_TILE = 11,
        ENEMY_IN_RANGE_MAYBE_CAN_DIE_MY_MEMBER_TARGET_EXCEPT_OBSTACLE_GIMMICK = 12,
        ATTACKRANGE_IN_FOE_TARGET = 13,
        EXIST_ENEMY_IN_ATTACKRANGE_FRIEND_TARGET = 14,
        BOSS_IN_RANGE_ENEMY_TARGET = 15,
        PRIORITY_TARGET = 16,
        GIMMICK_EXCEPT_OBSTACLE = 17,
        NEXUS = 18,
        CURRENT_HP_50_LESS_AND_ENEMY_IN_RANGE_FRIEND_TARGET = 19
    }

    public enum EAI_SKILL_TARGET_PRIORITY_TYPE
    {
        NONE = 0,
        DAMAGE_UP_SPELL_HAVE_TARGET = 1,
        DEFENSE_DOWN_SPELL_HAVE_TARGET = 2,
        CURRENT_HP_MIN_TARGET = 3,
        CURRENT_HP_MAX_TARGET = 4,
        MAX_COOP_JOIN_COUNT_TARGET = 5,
        CURRENT_ATTACK_MAX_TARGET = 6,
        RANDOM = 7,
        ENEMY_IN_RANGE_EMPTY_TILE = 8,
        CENTER_MAP_EMPTY_TILE = 9,
        FRIEND_OVERLAP_MAX_EMPTY_TILE = 10,
        ENEMY_OUT_RANGE_EMPTY_TILE = 11,
        MISSION_TARGET = 12,
        OBSTACLE_GIMMICK = 13,
        NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_ROOK = 14,
        NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_BISHOP = 15,
        NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_KING = 16,
        NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_KNIGHT = 17,
        NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_QUEEN = 18,
        NEXT_TURN_CAN_USE_SKILL_TO_ENEMY_EMPTY_TILE_FIX = 19,
        NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_ROOK = 20,
        NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_BISHOP = 21,
        NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_KING = 22,
        NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_KNIGHT = 23,
        NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_QUEEN = 24,
        NEXT_TURN_CAN_USE_SKILL_TO_FRIEND_EMPTY_TILE_FIX = 25,
        PRIORITY_TARGET = 26,
        GIMMICK_EXCEPT_OBSTACLE = 27,
        NEXUS = 28,
        ENEMY_ATTACK_RANGE_EMPTY_TILE = 29
    }

    public enum EAI_SKILL_SOURCE_EXCEPT_TYPE
    {
        NONE = 0,
        ONLY_ONE_ACTION_PAWN = 1,
        STAND_IN_WARNING_TILE = 2
    }

    public enum EAI_SKILL_SOURCE_PRIORITY_TYPE
    {
        NONE = 0,
        CURRENT_ATTACK_MAX_MEMBER = 1,
        CAN_COOP_MEMBER = 2,
        CURRENT_HP_MAX_MEMBER = 3,
        RANDOM = 4,
        BOSS_CHARACTER = 5,
        NOT_EXIST_ENEMY_IN_ATTACKRANGE = 6,
        NOT_BOSS_CHARACTER = 7,
        CURRENT_ATTACK_MIN_MEMBER = 8,
        EXIST_MANY_ENEMY_IN_ATTACKRANGE_AND_ENABLE_RANGE_ATTACK_SKILL = 9,
        CURRENT_EXPECT_DAMAGE_MAX_MEMBER = 10,
        USER_CUSTOM = 99
    }

    public enum EPROJECTILE_DEST_TYPE
    {
        STAND_POS = 0,
        DAMAGE_BONE = 1
    }

    public enum EPROJECTILE_MOVING_TYPE
    {
        NONE = 0,
        CHAIN_LIGHTNING = 1
    }

    public enum ComplexType
    {
        NONE = 0,
        NORMAL = 1,
        HARD = 2,
        HELL = 3,
        MAX = 4
    }

    public enum ChapterType
    {
        None = 0,
        NormalBattle = 1,
        Equipment = 2,
        Awaken_Material = 3,
        PVP = 4,
        All_Material = 5,
        RealTime_PVP = 6,
        Evolution_Material = 7,
        Cronous = 8,
        Rival = 9,
        Week = 10,
        GuildWarStone = 11,
        GuildWarGod = 12,
        Event = 13,
        World_Boss = 14,
        Legend_Material = 15,
        World_Boss_Attack = 16,
        Max = 17
    }

    public enum ChapterGroup
    {
        NONE = 0,
        ChapterGroup1 = 1,
        ChapterGroup2 = 2,
        MAX = 3
    }

    public enum ChapterIndex
    {
        None = 0,
        Chapter1 = 1,
        Chapter2 = 2,
        Chapter3 = 3,
        Chapter4 = 4,
        Chapter5 = 5,
        Chapter6 = 6,
        Chapter7 = 7,
        Chapter8 = 8,
        Chapter9 = 9,
        Chapter10 = 10,
        Chapter11 = 11,
        Chapter12 = 12,
        MAX = 13
    }

    public enum StageIndex
    {
        None = 0,
        Stage1 = 1,
        Stage2 = 2,
        Stage3 = 3,
        Stage4 = 4,
        Stage5 = 5,
        Stage6 = 6,
        Stage7 = 7,
        Stage8 = 8,
        Stage9 = 9,
        MAX = 10
    }

    public enum DayOfWeek
    {
        sun = 0,
        mon = 1,
        tue = 2,
        wed = 3,
        thu = 4,
        fri = 5,
        sat = 6,
        none = 99
    }

    public enum SEASON_SCHEDULE_TYPE
    {
        NONE = 0,
        WEEK = 1,
        MONTH = 2
    }

    public enum BattleExitType
    {
        None = 0,
        Retry = 1,
        NextStage = 2,
        Stage = 3,
        PrevStage = 4,
        Character = 5,
        Lobby = 6,
        Exit = 7
    }

    public enum ESHOP_TYPE
    {
        NONE = 0,
        LEGION = 1,
        MONEY = 2,
        PACKAGE = 3,
        ETC = 4,
        NORMAL_SUMMON = 5,
        SPECIAL_SUMMON = 6
    }

    public enum ESHOP_SUB_TYPE
    {
        NONE = 0,
        NORMAL = 1,
        SPECIAL = 2
    }

    public enum EDISPLAY_PRODUCT_BANNER_TYPE
    {
        Default = 0,
        FourInOne = 1,
        EquipSet = 2,
        RelicSet = 3,
        Direction = 4,
        Costume = 5,
        Char = 6,
        EquipPreview = 7
    }

    public enum EDISPLAY_PRODUCT_DISPLAY_TYPE
    {
        None = 0,
        LobbyLimited = 1,
        ShopBest = 2,
        LobbyMonth = 3,
        LoobbyWeek = 4,
        ShopSpecial = 5,
        ShopChargeCash = 6,
        ShopChargeGold = 7,
        ShopSkin = 8,
        LobbyRecommend = 20,
        LobbyRecommend2 = 21
    }

    public enum ESUMMON_TAB_TYPE
    {
        NONE = 0,
        NORMAL = 1,
        SPECIAL = 2
    }

    public enum BattleRank
    {
        None = 0,
        B = 1,
        A = 2,
        S = 3,
        MAX = 4
    }

    public enum EREMAIN_EFFECT_ATTACH_TYPE
    {
        DEFAULT = 0,
        PREFAB_POSITION = 1
    }

    public enum ETURN_START_TYPE
    {
        NONE = 0,
        FIRST_TURN = 1,
        LATER_TURN = 2
    }

    public enum ESTAGE_GOAL_TYPE
    {
        NONE = 0,
        RANK_GOAL_1 = 2,
        RANK_GOAL_2 = 3,
        RANK_GOAL_3 = 4,
        CLEAR_GOAL = 100,
        CLEAR_GOAL_1 = 101
    }

    public enum EBATTLE_CONTROLLER_SELECT_TYPE
    {
        NONE = 0,
        MOVE = 1,
        SKILL = 2
    }

    public enum ETILE_SHOW_COLOR_TYPE
    {
        NONE = 0,
        MY_MEMBER_CAN_MOVE = 1,
        MY_MEMBER_CAN_SKILL_ENEMY = 2,
        MY_MEMBER_CAN_SKILL_FRIEND = 3,
        MY_MEMBER_CAN_NOT_ANYTHING = 4,
        FOE_SIDE = 5,
        FRIEND_SIDE = 6,
        MY_MEMBER_ONLY_NOT_MOVE = 7
    }

    public enum PVP_GRADE_TYPE
    {
        PVP = 1,
        ARENA = 2,
        GUILD_WAR = 5
    }

    public enum REAL_TIME_BATTLE_STATE
    {
        WAIT = 100,
        ING = 101,
        END = 102
    }

    public enum FRIENDLY_PVP_TYPE
    {
        NONE = 0,
        NORMAL = 100,
        FRIEND = 101,
        GUILD = 102
    }

    public enum CRONUS_STAGE_STATE
    {
        LOCK = 0,
        OPEN = 1,
        CLEAR = 2
    }

    public enum CRONUS_GRADE
    {
        NORMAL = 1,
        HARD = 2
    }

    public enum ECOMBAT_POWER_LEVEL
    {
        NONE = 0,
        VERY_EASY = 1,
        EASY = 2,
        NORMAL = 3,
        HARD = 4,
        VERY_HARD = 5
    }

    public enum ELOBBY_PAGE
    {
        NONE = -1,
        PAGE_0 = 0,
        PAGE_1 = 1,
        PAGE_2 = 2
    }

    public enum EFREIND_STATE
    {
        FREE = 0,
        FRIENDSHIP = 1,
        DONT_USE = 2
    }

    public enum GUILD_GRADE
    {
        None = 0,
        Master = 1,
        Manager = 2,
        Member = 3
    }

    public enum Shop_Type
    {
        None = 0,
        Normal = 1,
        Honor = 2,
        Cronous = 3,
        Ease = 4,
        Limited = 5,
        Levelup = 6,
        Guild = 7,
        WorldBoss = 8,
        SoulStone = 9,
        Skin = 10,
        Event = 11,
        EventPermanent = 12
    }

    public enum Shop_Tab_Tmp
    {
        None = 0,
        Item = 1,
        Goods = 2,
        Special = 3,
        Support = 4,
        Magic = 5,
        Cat_Hot = 10,
        Cat_Summon = 11,
        Cat_Ticket = 12,
        Cat_Experience = 13,
        Cat_Material = 14,
        Cat_Equipment = 15,
        Skin_Package = 20,
        Skin_BG = 21,
        Skin_Costume_Cat_New = 30,
        Skin_Costume_Cat_Original = 31
    }

    public enum Shop_Product_Size
    {
        None = 0,
        Small = 1,
        Big = 2,
        SpecialBig = 3
    }

    public enum Shop_Product_Badge
    {
        None = 0,
        New = 1,
        Hot = 2,
        Sale = 3,
        NewSale = 4,
        HotSale = 5,
        Event = 6
    }

    public enum EVERICAL_ALIGN
    {
        VERICAL_TOP = 0,
        VERICAL_CENTER = 1,
        VERICAL_BOTTOM = 2
    }

    public enum EHORIZONTAL_ALIGN
    {
        HORIZONTAL_LEFT = 0,
        HORIZONTAL_CENTER = 1,
        HORIZONTAL_RIGHT = 2
    }

    public enum EMATERIAL_TYPE : byte
    {
        NORMAL = 0,
        ENCHANT = 1,
        AWAKEN = 2,
        SKILL = 3,
        AWAKEN_FLORA = 4,
        SKILL_4 = 5,
        LEGEND_AWAKEN = 6,
        LEGEND_SKILL = 7
    }

    public enum EMANUFACTURING_TYPE
    {
        EQUIP = 1,
        RELIC = 2,
        DIRECTION = 3
    }

    public enum EDevicePerformanceType
    {
        None = -1,
        Lowest = 0,
        Low = 1,
        Normal = 2,
        High = 3,
        Highest = 4,
        MAX = 5
    }

    public enum ELOGIN_STATE
    {
        ONLINE = 0,
        OFFLINE = 1,
        OTHER_SERVER = 2
    }

    public enum EPROMOTE_GUIDE_BATTLE_CHECK_TYPE : byte
    {
        TYPE_1 = 0,
        TYPE_2 = 1,
        TYPE_3 = 2,
        TYPE_4 = 3,
        TYPE_5 = 4,
        TYPE_6 = 5,
        TYPE_7 = 6
    }

    public enum EPVP_STATE
    {
        NORMAL = 0,
        FRIEND = 1,
        REVENGE = 2
    }

    public enum ELOADING_DESCRIPTION_TYPE : byte
    {
        NONE = 0,
        COLLECTION = 1,
        SUMMON = 2,
        WORLD_MAP = 3,
        NEXT_STAGE = 4,
        GUILD_WAR = 5
    }

    public enum EQUIPMENT_TYPE
    {
        NONE = 0,
        EQUIP = 1,
        RELIC = 2
    }

    public enum ELANGUAGE_TYPE
    {
        English = 0,
        Korean = 1,
        Japanese = 2,
        ChineseSimplified = 3,
        ChineseTraditional = 4,
        French = 5,
        German = 6,
        Russian = 7,
        Spanish = 8,
        Portuguese = 9,
        Thai = 10,
        MAX = 11
    }

    public enum DOWNLOAD_VOICE
    {
        NONE = 0,
        YES = 1,
        NO = 2
    }

    public enum eANCHOR_TYPE
    {
        LEFT = 0,
        RIGHT = 1,
        BOTTOM = 2,
        TOP = 3
    }

    public enum eTARGET_TYPE
    {
        LEFT = 0,
        RIGHT = 1,
        BOTTOM = 2,
        TOP = 3,
        CENTER = 4,
        CUSTOM = 5,
        SET_TO_CURRENT_POSITION = 6
    }

    public enum eDEVICE_TYPE
    {
        DEFAULT = 0,
        IPHONE_X = 1,
        UNKNOWN = 2
    }

    public enum eSEPARATE_VOICE
    {
        NONE = 0,
        USE = 1
    }

    public enum eDOWNLOAD_VOICE
    {
        NONE = 0,
        KOR = 1,
        JPN = 2
    }

    public enum EditorRuntimePlatform
    {
        Android = 0,
        IOS_ENT = 1,
        IOS_UNIVERSAL = 2
    }

    public enum eSummonWeekGoods
    {
        MOONLIGHT = 3000,
        FLAME = 3001,
        AQUA = 3002,
        PLANT = 3003,
        SUN = 3004
    }

    public enum EMultiHPType
    {
        NONE = 0,
        COUNT = 1,
        INFINITE = 2
    }

    public enum eGuardStoneState
    {
        NONE = 0,
        BATTLE = 1,
        DESTROYED = 2
    }

    public enum GUILD_WAR_TYPE
    {
        GRADE = 1,
        RANK = 2
    }

    public enum DECK_TYPE
    {
        PVP = 0,
        GUILD_BATTLE = 1
    }

    public enum OBJECT_BUFF_TYPE
    {
        NONE = 0,
        NEXUS = 1,
        GUILD = 2
    }

    public enum eBEAWAKEN_OPTION
    {
        SINGLE = 0,
        MULTI = 1
    }

    public enum EDEFAULT_RAGE_MODE_TYPE
    {
        NONE = 0,
        ALL = 1,
        FRIEND = 2,
        FOE = 3
    }

    public enum ESpellTimingForShaderEffect
    {
        Apply = 0,
        Remove = 1
    }

    public enum ESpellTypeForShaderEffect
    {
        NONE = 0,
        HEAL = 3,
        FREEZE = 7,
        SWOON = 8,
        SLEEP = 9,
        IGNORE_FREEZE = 61,
        IGNORE_SWOON = 62,
        IGNORE_SLEEP = 63,
        IGNORE_SILENT = 64,
        BOSS_SHIELD = 146,
        WEAK_NAKEDNESS = 147
    }

    public enum ELEGEND_CHAR_TYPE
    {
        NONE = 0,
        NORMAL = 1,
        BIRTH = 2
    }

    public enum ECOSTUME_VISIBLE_TYPE
    {
        NONE = 0,
        MESH = 1,
        MESH_AND_SHADER = 2
    }

    public enum eREPEAT_EQUIP
    {
        DISMANTLE = 0,
        SELL = 1
    }

    public enum COMMON_CHAT_REQ_PACKET
    {
        NONE = 0,
        REQ_WHISPER_TIMESTAMP = 1,
        REQ_WHISPER_HISTORY = 2,
        REQ_GUILD_HISTORY = 3
    }

    public enum MAIL_TYPE
    {
        NONE = 0,
        GMS_CUSTOM_MSG = 10,
        PRESENT = 21,
        ATTENDANCE = 30,
        SHOP = 10003,
        GMS = 10012,
        EVENT = 10013
    }

    public enum ECHAIN_SKILL_TYPE
    {
        NONE = 0,
        NORMAL = 1,
        IGNORE = 2,
        CHAPTER = 3
    }

    public enum ECHAIN_SKILL_APPLY_UI_SHOW_TYPE
    {
        NONE = 0,
        APPLY = 1,
        IGNORE = 2
    }

    public enum ECONTENTS_TYPE
    {
        NONE = 0,
        LEGEND_LAND = 1,
        ULTIMATE_TRENSCENDENCE = 2
    }

    public enum eWORLD_BOSS_ATTACK_DIFFICULTY_TYPE
    {
        NONE = 0,
        LOW = 1,
        MEDIUM = 2,
        HIGH = 3
    }

    public enum eWORLD_BOSS_ATTACK_TYPE
    {
        NONE = 0,
        ARIES = 90010,
        TAURUS = 90020,
        AI_TARF = 90030
    }

    [Serializable]
    public struct MapTableStr
    {
        public int mTableID;
        public string mSceneNameStr;
        public string mMapPrefabNameStr;
        public string mScreenDecoEffectNameStr;
        public string mFootStepEffectNameStr;
        public string mAdditionalEffectCamera;
        public int mWidth;
        public int mHeight;
        public List<Vector2> mBlockTileList;
        public string mSoundSuffix;
    }

    [Serializable]
    public struct CharRscTableStr
    {
        public int mTableID;
        public string mTableIDStr;
        public string mPrefabNameStr;
        public string mAnimatorControllerNameStr;
        public string mSkillAnimatorControllerNameStr;
        public string mPortraitSprite;
        public string mPortraitIngame;
        public string mPortraitDirection;
        public List<float> mShapeXList;
        public List<float> mShapeYList;
        public bool mIsExist_PreparePatternAttackAnimation;
        public string mSoundDead;
        public string mSoundHitVoice;
        public int mScale_type;
        public string mScreenEffectAppear;
        public string mPortraitCollectionCharStory;
        public string mLegendLoopEffectStr;
    }

    [Serializable]
    public struct SkillResourceTableStr
    {
        public int mTableID;
        public string mTableIDStr;
        public string mAttackEffectDataNameStr;
        public string mScreenEffectDataNameStr;
        public List<string> mHitDamageDataNameStrList;
        public List<string> mProjectileDataNameStrList;
        public EDIRECTION mFixDirectionTypeEnum;
        public ESKILL_REACH_TYPE mSkillReachTypeEnum;
        public ESKILL_DAMAGE_TYPE mDamageApplyTypeEnum;
        public float mDamageDelay;
        public string mBossSkillSound;
    }

    [Serializable]
    public class SkillAttackEffectData
    {
        [SerializeField]
        public string mEventName;
        [SerializeField]
        public GameObject mPrefabObject;
        [SerializeField]
        public string mBaseTransformPath;
        [SerializeField]
        public Vector3 mOffsetPosition;
        [SerializeField]
        public ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE mBasePositionTypeEnum;
    }

    [Serializable]
    public class SkillScreenEffectData
    {
        [SerializeField]
        public Color mBackColor;
        [SerializeField]
        public ESCREEN_DIRECTION_TYPE mScreenEffectTypeEnum;
    }

    [Serializable]
    public class SkillDamageEffectData
    {
        [SerializeField]
        public GameObject mPrefabObject;
        [SerializeField]
        public Vector3 mOffsetPosition;
    }

    [Serializable]
    public class SkillDamageScreenFlash
    {
        [SerializeField]
        public float mInTime;
        [SerializeField]
        public float mKeepTime;
        [SerializeField]
        public float mOutTime;
        [SerializeField]
        public Color mColor;
        [SerializeField]
        public string mSpriteName;

        public bool IsActive()
        {
            if (((this.mInTime) <= (0.0f)) && ((this.mKeepTime) <= (0.0f)))
            {
                return (0.0f) < (this.mOutTime);
            }
            return true;
        }
    }

    public struct AttackEffectInfoStr
    {
        public EffectResourceInfoStr[] effectDatas;
        public string mAnimationEventName;
        public Vector3 mOffsetPosition;
        public Transform mBaseTransform;
        public ESKILL_ATTACK_EFFECT_BASE_POSITION_TYPE mBasePositionTypeEnum;
    }

    [Serializable]
    public class SkillDamageDirectionData
    {
        [SerializeField]
        public float mVelocity_Up;
        [SerializeField]
        public float mMaxHeight;
        [SerializeField]
        public float mDurationOfFlight;
        [SerializeField]
        public float mVelocity_Down;
        [SerializeField]
        public bool mIsActive;
        [SerializeField]
        public bool mIsApplyMe;
        [SerializeField]
        public GameObject mLandingEffectPrefab;
        [SerializeField]
        public Vector3 mLandingEffectOffset;
        [SerializeField]
        public string mLandingCameraAnimEventName;
        [SerializeField]
        public AnimationCurve mMoveCurve;
    }

    [Serializable]
    public class AnimationEffectData
    {
        [SerializeField]
        public string mEventName;
        [SerializeField]
        public GameObject mPrefabObject;
        [SerializeField]
        public Vector3 mOffsetPosition;
        [SerializeField]
        public bool mIsFollowOffsetByRotation;
    }

    [Serializable]
    public struct PawnMeshRendererInfoStr
    {
        public SkinnedMeshRenderer mSkinnedMeshRenderer;
        public PawnShaderInfoStr mShaderInfo;
        public PawnShaderInfoStr mLegendShaderInfo;
    }

    [Serializable]
    public struct PawnFXInfo
    {
        public Transform mTransform;
        public bool mIsShowAppearAni;
        public bool mIsShowDieAni;
        public bool mIsShowFreezeAni;
        public bool mIsShowStoneAni;
        public bool mIsLegend;
    }

    [Serializable]
    public struct PawnShaderInfoStr
    {
        public Shader mBaseShader;
        public Shader mAppearShader;
        public Shader mDieShader;
        public Shader mTransparentShader;
        public Shader mFreezeShader;
        public Shader mStoneShader;
    }

    public struct PawnTextureInfoStr
    {
        public Texture mFreezeStateTexture;
        public Texture mFreezeBumpMap;
        public Texture mStoneStateTexture;
        public Texture mStoneBumpMap;
    }

    [Serializable]
    public class BoneSocketInfo
    {
        public EBONE_SOCKET_TYPE BoneSocketType;
        public Transform BaseBoneTransform;
        public Vector3 OffsetValue;
    }

    [Serializable]
    public struct PawnAnimationEffectDataInfo
    {
        public EANIMATION_TYPE_EFFECT type;
        public ScriptableObject Object;
    }

    [Serializable]
    public struct DescriptionTableStr
    {
        public string mText;
    }

    [Serializable]
    public struct DescriptionImageTableStr
    {
        public string mAtlasPath;
        public string mSpriteName;
    }

    public struct EffectResourceInfoStr
    {
        public EffectData mEffectRes;
        public Vector3 mOffset;
        public bool mIsFollowOffsetByRotation;
    }

    public struct DamageDirectionInfoStr
    {
        public float mVelocity_Up;
        public float mMaxHeight;
        public float mDurationOfFlight;
        public float mVelocity_Down;
        public bool mIsActive;
        public bool mIsApplyMe;
        public List<EffectResourceInfoStr> mLandingEffectList;
        public string mLandingCameraAnimEventName;
        public AnimationCurve mMoveCurve;
    }

    public struct DamageScreenFlashStr
    {
        public float mInTime;
        public float mKeepTime;
        public float mOutTime;
        public Color mColor;
        public string mSpriteName;
    }

    public struct DamageStr
    {
        public int mSourcePawnUID;
        public int mDamageValue;
        public int mBossShieldDamageValue;
        public bool mIsCritical;
        public int mSpellTableID;
        public bool mIsDestroyShield;
        public bool mIsFinalHit;
        public int mHitIndex;
        public int mSkillPawnUID;
        public int mSkillIndex;
        public ESPELL_TYPE mSpellTypeEnum;
        public ESPELL_CATEGORY_TYPE_02 mSpellCategoryType02Enum;
        public ESKILL_TYPE mSkillTypeEnum;
        public bool mIsCoopAttack;
        public bool mIsRealCoopAttack;
        public bool mIgnoreDamageEffect;
        public Vector2 mTile;
        public bool mIsReflectDamage;
        public bool mIsShareDamage;
        public bool mIsPassiveSkill;
        public Dictionary<int, int> mShowSpellTextDictionary;

        public int LKHEIMCLIDH { get; }
    }

    public struct MaterialRewardInfoStr
    {
        public EGAME_GOODS_TYPE mRewardTypeEnum;
        public int mTableID;
        public int mCount;
    }

    public struct ResultRewardStr
    {
        public EBATTLE_RESULT_TYPE mResultTypeEnum;
        public Dictionary<int, int> mDict_RewardExp;
        public Dictionary<int, int> mDict_CharacterPreviousLevel;
        public Dictionary<int, int> mDict_CharacterPreviousExp;
        public int mRewardGold;
        public int mRewardCash;
        public int mRewardPVETicket;
        public int mRewardPVPTicket;
        public MaterialRewardInfoStr mRewardInfo;
        public EquipmentObj mRewardEquip;
        public CharacterObj mRewardChar;
    }

    public struct CoopEnemyStr
    {
        public int UID_Target;
        public BattlePawn Coop_Source;
        public List<BattlePawn> Coop_Members;
    }

    [Serializable]
    public class CameraShakeAssetData
    {
        [SerializeField]
        public CameraShake.ShakeType shakeType;
        [SerializeField]
        public int numberOfShakes;
        [SerializeField]
        public Vector3 shakeAmount;
        [SerializeField]
        public Vector3 rotationAmount;
        [SerializeField]
        public float distance;
        [SerializeField]
        public float speed;
        [SerializeField]
        public float decay;
        [SerializeField]
        public float uiShakeModifier;
        [SerializeField]
        public bool multiplyByTimeScale;
    }

    public struct TestPvPBattleResultInfoForUIStr
    {
        public int mLevel;
        public string mName;
        public int mScore_Old;
        public int mScore_New;
        public int mScore_Gap;
        public int mGold;
    }

    public struct CharacterObj
    {
        public int mUID;
        public int mID;
        public int mGrade;
        public int mLevel;
        public int mExp;
        public int mAwaken;
        public ECHARACTER_UPGRADE_TYPE mUpgrade_state;
        public EPvPCharacterType mChar_type;
        public bool mBattle_deck;
        public bool mGuild_battle_deck;
        public int[] mSkillLevels;
        public int mSkill_leader;
        public int mSkill_leader_level;
        public bool mIs_lock;
        public int mEnchant_exp;
        public int mEnchant_level;
        public int mCronusDie;
        public int mCronusHardDie;
        public int mGuildBattleDie;
        public int mLobbyCharNum;
        public int mColor_1_type;
        public int mColor_2_type;
        public ECHARACTER_STAT_TYPE mCharacterStatType;
        public eEXPEDITION_STATE mExpeditionState;
        public List<UserCharacterSkillStr> mSkillInfoList;
        public bool mIsFriendChar;
        public List<int> mDirectionList;
        public bool mAbleToWeekDungeon;
        public EquipmentCostumeStr mEquipmentCostume;
        public int mUltimate_transcendence_level;
        public List<int> mChain_skill_level_list;
    }

    [Serializable]
    public struct AllSaveData
    {
        public List<SaveData> mUserDatas;
    }

    [Serializable]
    public struct SaveData
    {
        public long mGameUid;
        public List<SaveSlot> mSlots;
    }

    [Serializable]
    public struct SaveCustomizingData
    {
        public List<SaveCustomizingTargetData> mTargetDataList;
    }

    [Serializable]
    public struct SaveCustomizingTargetData
    {
        public int mID;
        public EAI_CUSTOMIZE_TARGET_OPTION_TYPE mTargetOptionType;
    }

    [Serializable]
    public struct SaveSlot
    {
        public int mSlotNum;
        public List<ArrangedChar> mArrangedChars;
    }

    [Serializable]
    public struct PreLoadCharData
    {
        public List<int> mPreLoadCharDatas;
    }

    [Serializable]
    public struct NewCharInfo
    {
        public long mGameUid;
        public List<int> mNewChars;
    }

    [Serializable]
    public struct NewEquipInfo
    {
        public long mGameUid;
        public List<int> mNewEquips;
    }

    [Serializable]
    public struct NewCostumeInfo
    {
        public long mGameUid;
        public List<int> mNewCostumes;
    }

    [Serializable]
    public struct ArrangedChar
    {
        public int mX;
        public int mY;
        public int mCharUid;
        public CharacterObj mCharObj;
        public NexusObj mNexusObj;
        public bool mIsNexus;
        public bool mIsLeader;
        public bool mIsFriend;
        public EPARTY_TYPE mPartyTypeForBattleTool;
    }

    public struct CharEquipmentObj
    {
        public int mUid;
        public int mEquipment1Uid;
        public int mEquipment2Uid;
        public int mEquipment3Uid;
        public int mEquipment4Uid;
        public int mEquipment5Uid;
        public int mEquipment6Uid;
        public int mEquipmentAwaken_1;
        public int mEquipmentAwaken_2;
    }

    [Serializable]
    public struct EquipmentObj
    {
        public int mID;
        public int mUID;
        public EEQUIPMENT_SLOT mSlot;
        public int mGrade;
        public int mEnchantLevel;
        public int mUse_char_uid;
        public int mIsLock;
        public EEQUIPMENT_STAT_TYPE mMain_opt_type;
        public int mMain_opt_value;
        public EEQUIPMENT_STAT_TYPE mPrefix_opt_type;
        public int mPrefix_opt_value;
        public EEQUIPMENT_STAT_TYPE[] mSub_opt_type_list;
        public int[] mSub_opt_value_list;
        public int mEnchant_correction;
    }

    [Serializable]
    public struct EquipmentMainStr
    {
        public int mID;
        public int mGrade;
        public EEQUIPMENT_SLOT mSlot;
        public string mResourceStr;
        public int mResource;
        public string mNameDesIdStr;
        public string mNameDesStr;
        public EEQUIPMENT_SET_TYPE mSetType;
        public EEQUIPMENT_STAT_TYPE mMainOptionType;
        public int mMainOptionValue;
        public int mPrefix_option_rate;
        public int mOptionCount_id;
        public int mOptionId;
        public int mEnchant_option_id;
        public int mAwaken_option_id;
        public int mSetPieceId;
        public int mSkill_id;
        public EQUIPMENT_TYPE mEquipmentType;
        public int mPackageId;
        public int mEnchant_count;
        public bool mIsWorldBoss;
    }

    [Serializable]
    public struct EquipmentRelicTable
    {
        public int mId;
        public int mBase_relic_option_count;
        public int mBase_core_id;
        public int mBase_core_count;
        public int mAdditional_item_id;
        public int mAdditional_item_count;
    }

    public struct SetInfo
    {
        public List<EquipmentObj> mEquips;
        public EquipmentSet mEquipmentSet;
        public int mEffectNum;
    }

    [Serializable]
    public struct BattlePawnStatStr
    {
        public ObscuredInt mAttackValue;
        public ObscuredInt mDefenseValue;
        public ObscuredInt mHPValue;
        public ObscuredInt mCoopAttackValue;
        public ObscuredInt mCriticalRate;
        public ObscuredInt mCriticalDamageRate;
        public ObscuredInt mCriticalDefenseRate;
        public ObscuredInt mCriticalDamageDecreaseRate;
        public ObscuredInt mSpellHitRate;
        public ObscuredInt mSpellResistanceRate;

        public static BattlePawnStatStr New()
        {
            var stat = new BattlePawnStatStr
            {
                mAttackValue = 0,
                mDefenseValue = 0,
                mHPValue = 0,
                mCoopAttackValue = 0,
                mCriticalRate = 0,
                mCriticalDamageRate = 0,
                mCriticalDefenseRate = 0,
                mCriticalDamageDecreaseRate = 0,
                mSpellHitRate = 0,
                mSpellResistanceRate = 0
            };

            return stat;
        }

        internal void Copy(BattlePawnStatStr KPKNDIJDKDH)
        {
            this.mAttackValue = KPKNDIJDKDH.mAttackValue;
            this.mDefenseValue = KPKNDIJDKDH.mDefenseValue;
            this.mHPValue = KPKNDIJDKDH.mHPValue;
            this.mCoopAttackValue = KPKNDIJDKDH.mCoopAttackValue;
            this.mCriticalRate = KPKNDIJDKDH.mCriticalRate;
            this.mCriticalDamageRate = KPKNDIJDKDH.mCriticalDamageRate;
            this.mCriticalDefenseRate = KPKNDIJDKDH.mCriticalDefenseRate;
            this.mCriticalDamageDecreaseRate = KPKNDIJDKDH.mCriticalDamageDecreaseRate;
            this.mSpellHitRate = KPKNDIJDKDH.mSpellHitRate;
            this.mSpellResistanceRate = KPKNDIJDKDH.mSpellResistanceRate;
        }

        public static BattlePawnStatStr operator +(BattlePawnStatStr a, BattlePawnStatStr b)
        {
            return new()
            {
                mAttackValue = a.mAttackValue + b.mAttackValue,
                mDefenseValue = a.mDefenseValue + b.mDefenseValue,
                mHPValue = a.mHPValue + b.mHPValue,
                mCoopAttackValue = a.mCoopAttackValue + b.mCoopAttackValue,
                mCriticalRate = a.mCriticalRate + b.mCriticalRate,
                mCriticalDamageRate = a.mCriticalDamageRate + b.mCriticalDamageRate,
                mCriticalDefenseRate = a.mCriticalDefenseRate + b.mCriticalDefenseRate,
                mCriticalDamageDecreaseRate = a.mCriticalDamageDecreaseRate + b.mCriticalDamageDecreaseRate,
                mSpellHitRate = a.mSpellHitRate + b.mSpellHitRate,
                mSpellResistanceRate = a.mSpellResistanceRate + b.mSpellResistanceRate
            };
        }
    }

    public struct BattlePawnStatDeltaStr
    {
        public ObscuredInt mAttackValue;
        public ObscuredInt mDefenseValue;
        public ObscuredInt mHPValue_Current;
        public ObscuredInt mHPValue_Origin;
        public ObscuredInt mCoopAttackValue;
        public ObscuredInt mCriticalRate;
        public ObscuredInt mCriticalDamageRate;
        public ObscuredInt mCriticalDefenseRate;
        public ObscuredInt mCriticalDamageDecreaseRate;
        public ObscuredInt mSpellHitRate;
        public ObscuredInt mSpellResistanceRate;

        public static BattlePawnStatDeltaStr New()
        {
            var stat = new BattlePawnStatDeltaStr
            {
                mAttackValue = 0,
                mDefenseValue = 0,
                mHPValue_Current = 0,
                mHPValue_Origin = 0,
                mCoopAttackValue = 0,
                mCriticalRate = 0,
                mCriticalDamageRate = 0,
                mCriticalDefenseRate = 0,
                mCriticalDamageDecreaseRate = 0,
                mSpellHitRate = 0,
                mSpellResistanceRate = 0
            };

            return stat;
        }
    }

    public struct BattlePawnSkillStr
    {
        public int mTableID;
        public int mLevel;
        public bool mIsPassive;
        public int mTotalHitValue;
        public int mCoolTime_Origin;
        public int mCoolTime_Current;
        public ESKILL_NATURAL_TYPE mNaturalTypeEnum;
        public int mWaitingCoolTime_Origin;
        public int mWaitingCoolTime_Current;
        public ESKILL_RANGE_TYPE mRangeTypeEnum;
        public ESKILL_TARGET_TYPE mTargetTypeEnum;
        public int mTargetCount;
        public ESKILL_TYPE mTypeEnum;
        public ESKILL_TERMS_TYPE mTermsEnum;
        public int mPowerHitRate;
        public ESKILL_REACH_TYPE mReachTypeEnum;
        public EEQUIPMENT_SKILLTYPE mEquipmentTypeEnum;
        public int mActiveRate_Origin;
        public int mActiveRate_Current;
        public EPAWN_ANIMATION_TYPE mAnimationTypeEnum;
        public EPAWN_ANIMATION_TYPE mPowerHitSkillReadyAnimStateTypeEnum;
        public int mUseLimitCount;
        public ESKILL_TIMING_TYPE mTimingTypeEnum;
        public ESKILL_DAMAGE_TYPE mDamageApplyTypeEnum;
        public float mDamageApplyDelay;
        public EDIRECTION mFixDirectionTypeEnum;
        public int mUseAP;
        public bool mIsCharacterUseAgain;
        public ESKILL_REACT_TERMS_TYPE mReActTermsTypeEnum;
        public int mReActRate;
        public OBJECT_BUFF_TYPE mObjectBuffType;
        public bool mIsHideSkill;
        public bool mIsContinuePrepareWaitingCoolSkill;
        public List<List<BattlePawnSpellStr>> mSpellList;
        public int mAppliedCount;
        public int mCoolTimeDownByReset;
        public bool mIsFixedCoolTime;
        public ECHAIN_SKILL_TYPE mChainSkillType;
        public ESKILL_CHATER_TYPE mChainSkillActiveChapterTypeEnum;
        public string mIconNameStr;
        public string mNameStr;
        public string mDescriptionStr;

        public BattlePawnSkillStr(int JLOFOOFNILA, int INFBGBKDHFE, ESKILL_NATURAL_TYPE EELGGEOGOAC, int GAOMHIDIAED, int KPDFEDKECAH, EquipmentCostumeStr CDFDNGMFLDD = default)
        {
            throw new NotImplementedException();
        }
    }

    public struct BattlePawnSpellStr
    {
        public int mTableID;
        public int mActiveRate;
        public ESPELL_TYPE mTypeEnum;
        public ESPELL_TERMS_TYPE mTermsEnum;
        public int mTermsValue;
        public ESPELL_TARGET_GROUP_TYPE mTargetGroupEnum;
        public ESPELL_TARGET_TYPE mTargetEnum;
        public int mTargetCount;
        public bool mIsCanResistanceBoss;
        public bool mIsCanResistanceGimmick;
        public ESPELL_CATEGORY_TYPE_01 mCategory01Enum;
        public ESPELL_CATEGORY_TYPE_02 mCategory02Enum;
        public ESPELL_FUNCTION_TYPE mFunctionEnum;
        public int mResistancePriority;
        public bool mIsCanResistance;
        public int mKeepTurn;
        public int mMaxOverlayCount;
        public EEQUIPMENT_SKILLTYPE mEquipmentSkillTypeEnum;
        public bool mIsPassiveSkill;
        public int mChangeValue01;
        public int mChangeValue02;
        public int mCheckSpellValue;
        public ESPELL_TEXT_SHOW_TYPE mTextShowTypeEnum_WhenApplySpell;
        public ESPELL_TEXT_SHOW_TYPE mTextShowTypeEnum_WhenDamageState;
        public bool mIsOverlapApply;
        public int mApplyLimitGroup;
        public int mSourcePawnUID;
    }

    public struct AppliedSpellStr
    {
        public int mUID;
        public int mKeepTurn_Current;
        public int mKeepTurn_Origin;
        public int mSourcePawnUID;
        public List<int> mSourcePawnList;
        public int mValue;
        public SpellTableStr mSpellInfo;
        public SpellResourceTableStr mResourceTable;
        public BattlePawnStatDeltaStr mStat_Delta;
        public bool mIsFinalHit;
        public bool mIsPassiveSkill;
        public bool mIsCoopAttack;
        public int mOverlapValue01;
        public int mBaseValue02;
        public EffectData mKeepEffect;
        public EffectData mDamageEffect;
        public int mActiveSkillPawnUID;
        public int mActiveSkillIndex;
        public int mActiveSkillHitIndex;
        public int mActiveSkillID;
        public int mSkillTargetCount;
    }

    public struct ContinentResourceTableStr
    {
        public int mTableID;
        public string mButtonImageResourceStr;
    }

    [Serializable]
    public struct RoundTableStr
    {
        public int mTableID;
        public int mMapTableID;
        public int mPlacementTableID;
        public int mOneTurnAP_User;
        public int mOneTurnAP_Enemy;
        public int mAITableID_EnemyParty;
        public bool mEndEffect;
        public int mUserCustomizingAITableID;
        public bool mIsAppearDirection;
        public ESTAGE_START_TURN_TYPE mStartTurnTypeEnum;
    }

    [Serializable]
    public struct WaveTableStr
    {
        public int mTableID;
        public int mMapTableID;
        public int mTotalWave;
        public int mWaveCount;
        public int mUserAP;
        public int mEnemyAP;
        public int mEnemyAI;
        public int mTurnLimit;
        public int mCharacterID;
        public bool mIsAppear;
        public int mDefaultGrade;
        public int mDefaultSkillIndex;
        public int mStartStatLevel;
        public int mLevelUp;
        public int mStatUpAttack;
        public int mStatUpDefense;
        public int mStatUpHp;
        public int mStatUpCoopAttack;
        public int mUiOrder;
    }

    [Serializable]
    public struct JoinBattleCharacterStr
    {
        public int mCharacterTableID;
        public int mCharacterLevel;
        public int mPlacementTableID;
        public int mSlotNumber;
        public EPARTY_TYPE mPartyTypeEnum;
        public float mStartPositionX;
        public float mStartPositionY;
        public EDIRECTION mStartRotationEnum;
        public bool mIsLeader;
        public int mLeaderSkillLevel;
        public int mLeaderSkillTableID;
        public List<int> mNormalSkillLevelList;
        public List<int> mChainSkillLevelList;
        public Dictionary<int, NexusBuffObj> mNexusBuffSkillDictionary;
        public List<int> mEquipmentTableIDList;
        public int mServerUID;
        public bool mIsNexus;
        public List<EquipmentObj> mEquipmentList;
        public int mEnchantLevel;
        public BattlePawnStatStr mNormalStat;
        public BattlePawnStatStr mEquipStat;
        public BattlePawnStatStr mSetStat;
        public BattlePawnStatStr mCostumeStat;
        public List<int> mAddSkillTableIDList;
        public bool mIsFriend;
        public ECHARACTER_STAT_TYPE mCollectionEffectApplyStatTypeEnum;
        public int mCollectionEffectApplyCount;
        public int mMultiHPCount;
        public EquipmentCostumeStr mCostumeInfo;
        public int mUltimate_Transcendence_Level;
    }

    [Serializable]
    public struct JoinBattleCharacterListForReplayStr
    {
        public List<JoinBattleCharacterStr> mJoinBattleCharacterList;
    }

    [Serializable]
    public struct CharacterPlacementTableStr
    {
        public int mTableID;
        public int mSlotNumber;
        public int mCharacterTableID;
        public EPARTY_TYPE mPartyTypeEnum;
        public float mStartPositionX;
        public float mStartPositionY;
        public EDIRECTION mStartRotationEnum;
        public int mLevel;
        public bool mIsActiveLeaderSkill;
        public int mLeaderSkillLevel;
        public List<int> mNormalSkillLevelList;
        public int mUltimate_Transcendence_Level;
        public List<int> mChainSkillLevelList;
        [SerializeField]
        public Dictionary<int, NexusBuffObj> mNexusBuffDictionary;
        [SerializeField]
        public List<EquipmentObj> mEquipmentList;
        public int mEnchantLevel;
        public bool mIsNexus;
        public ObscuredInt mNexusStatLevel_Attack;
        public ObscuredInt mNexusStatLevel_Defense;
        public ObscuredInt mNexusStatLevel_HP;
        public ObscuredInt mNexusStatLevel_CriticalRate;
        public ObscuredInt mNexusStatLevel_CriticalDamageRate;
        public ObscuredInt mNexusStatLevel_SpellResistanceRate;
        public ObscuredInt mAddEquipmentStat_Attack;
        public ObscuredInt mAddEquipmentStat_Defense;
        public ObscuredInt mAddEquipmentStat_HP;
        public ObscuredInt mAddEquipmentStat_CoopAttack;
        public ObscuredInt mAddEquipmentStat_CriticalRate;
        public ObscuredInt mAddEquipmentStat_CriticalDamageRate;
        public ObscuredInt mAddEquipmentStat_SpellHitRate;
        public ObscuredInt mAddEquipmentStat_SpellResistanceRate;
        public List<int> mAddEquipmentSkillTableIDList;
        public ECHARACTER_STAT_TYPE mCollectionEffectApplyStatTypeEnum;
        public int mCollectionEffectApplyCount;
        public int mMultiHPCount;
        public EquipmentCostumeStr mEquipmentCostume;
    }

    [Serializable]
    public struct PlacementTableStr
    {
        public int mTableID;
        [SerializeField]
        public List<CharacterPlacementTableStr> mCharacterPlacementList;
    }

    [Serializable]
    public struct SkillInfoInCharacterTableStr
    {
        public int mSkillTableID;
        public int mSkillMaxLevel;
        public ESKILL_NATURAL_TYPE mNaturalTypeEnum;
        public EEQUIPMENT_SKILLTYPE mEquipmentTypeEnum;
    }

    [Serializable]
    public struct CharacterTableStr
    {
        public int mTranscendence;
        public bool mIsAwaken;
        public bool mMoveLock;
        public byte mBorn_grade;
        public byte mGrade;
        public byte mMaxLevel;
        public ECHARACTER_TYPE mCharacterTypeEnum;
        public ECHARACTER_STAT_TYPE mCharacterStatType;
        public EMOVE_TYPE mMoveTypeEnum;
        public byte mCollection;
        public byte mHideColliection;
        public EMATERIAL_TYPE mMaterial_type;
        public int mKeyChar1;
        public int mKeyChar2;
        public int mKeyChar3;
        public ELEGEND_CHAR_TYPE mLegendType;
        public short mAttackRangeTableID;
        public short mCharacterGroupUID;
        public int mID;
        public int mCharacterTableID_Upgrade;
        public int _mResourceTableID_k__BackingField;
        public int mColor1Type;
        public int mColor2Type;
        public int mLeaderSkillTableID;
        public int mCoopSkillTableID;
        public string mCharNameStr;
        public string mCharSubTitleStr;
        public string mCharInfoStr;
        public string mResourceTableIDStr;
        [SerializeField]
        public SkillInfoInCharacterTableStr mCoopAttackSkill;
        public List<int> mSkillPatternIndexList;
        public List<int> mNormalSkillTableIDList;
        public List<int> mNexusSkillTableIDLIst;
        [SerializeField]
        public List<SkillInfoInCharacterTableStr> mSkillInfoList;
        [SerializeField]
        public List<SkillInfoInCharacterTableStr> mNexusSkillInfoList;
        public List<int> mKeyCharList;
        public string mCollectionCharStoryDescStr;
        public int mChangeSoulStone;
        public int mCombination;
        public int mStatTableID;

        public int mResourceTableID { get => _mResourceTableID_k__BackingField; set => _mResourceTableID_k__BackingField = value; }
    }

    [Serializable]
    public struct EquipmentOptionStr
    {
        public int mID;
        public EEQUIPMENT_STAT_TYPE mType;
        public int mValueMin;
        public int mValueMax;
    }

    [Serializable]
    public struct EquipmentOptionCountStr
    {
        public int mId;
        public int mOption_count;
        public int mOption_count_weight;
    }

    [Serializable]
    public struct CharacterStatTableStr
    {
        [SerializeField]
        public BattlePawnStatStr mStatTableInfo;
    }

    [Serializable]
    public struct StatFormual
    {
        public int mBornGrade;
        public int mGrade;
        public int mLevel;
        public int mReferenceValue;
    }

    [Serializable]
    public struct NexusStatTableStr
    {
        public int mGrade;
        public int mLevel;
        [SerializeField]
        public BattlePawnStatStr mStatTableInfo;
    }

    [Serializable]
    public struct TutorialTableStr
    {
        public int mID;
        public int mOrder;
        public int mRewardID;
        public bool mIsRepeat;
        public string mCond_1;
        public string mCond_Value_1;
        public string mCond_2;
        public string mCond_Value_2;
        public string mCond_3;
        public string mCond_Value_3;
        public string mEnter_Action;
        public string mEnter_Action_Value;
        public string mPost_Action_1;
        public string mPost_Action_Value_1;
        public string mPost_Action_2;
        public string mPost_Action_Value_2;
        public string mPost_Action_3;
        public string mPost_Action_Value_3;
        public Tutorial.Enum.InputType mInputState;
        public Tutorial.Enum.UIFocusType mFocusType;
        public int mIndicatorType;
        public string mPortraitSpriteName;
        public float mDialogueYOffset;
        public string mDialogueTextID;
        public string mPopupImage;
        public string mTargetObjectName;
        public string mVoiceSoundTableID;
    }

    [Serializable]
    public struct CharacterAttackRangeTableStr
    {
        public int mTableID;
        public int[] mCheckDirectionValue;
        public List<float> mCheckPositionXList;
        public List<float> mCheckPositionYList;
        public ECHAR_ATTACK_RANGE_TYPE mAttackRangeTypeEnum;
        public int mMaxTileCount;
        public bool mIsRotThrough;
    }

    public struct CharacterEvolutionExpTableStr
    {
        public int mTableID;
        public Dictionary<int, int> mNeedExpValueByGrade;
    }

    [Serializable]
    public struct CharacterExpTableStr
    {
        public int mTableID;
        public Dictionary<int, int> mNeedExpValueByLevel;
    }

    [Serializable]
    public struct SkillHitInfoStr
    {
        public List<int> mSpellTableIDList;
    }

    [Serializable]
    public struct SkillTableLevelDataStr
    {
        public int mLevel;
        public int mActiveRate;
        public int mPowerHitRate;
        public ESKILL_RANGE_TYPE mRangeTypeEnum;
        public ESKILL_TARGET_TYPE mTargetTypeEnum;
        public int mTargetCount;
        public ESKILL_TYPE mSkillTypeEnum;
        [SerializeField]
        public List<SkillHitInfoStr> mHitInfoList;
        [SerializeField]
        public SkillHitInfoStr mHitInfo_EvoAddSpell;
        public int mCoolTime;
        public string mDescription;
        public string mDescriptionStr;
        public string mEvoDescriptionTableID;
        public string mEvoDescriptionStr;
        public int mDesc_val01;
        public int mDesc_val02;
        public int mDesc_evo_val01;
        public int mDesc_evo_val02;
        public string mNextLevelExplanationDescriptionTableID;
        public string mNextLevelExplanationDescriptionStr;
        public int mUseLimitCount;
        public int mAdditionalCoolTime;
        public int mReActRate;
    }

    [Serializable]
    public struct SkillTableStr
    {
        public bool mIsPassive;
        public bool mIsLeaderSkill;
        public bool mIsFullCoolTime;
        public bool mIsFixedCoolTime;
        public bool mIsCharacterUseAgain;
        public OBJECT_BUFF_TYPE mObjectBuffType;
        public bool mIsHideSkill;
        public bool mIsContinuePrepareWaitingCoolSkill;
        public bool mIsUsingBlockedMez;
        public bool mIsDontMoveKillEnemy;
        public bool mIsAllPartyMemberCoop;
        public ESKILL_TIMING_TYPE mTimingTypeEnum;
        public ESKILL_TERMS_TYPE mTermsTypeEnum;
        public ESKILL_CHATER_TYPE mLeaderSkillActiveChapterTypeEnum;
        public ESKILL_CHATER_TYPE mChainSkillActiveChapterTypeEnum;
        public EEQUIPMENT_SKILLTYPE mEquimentSkillType;
        public byte mTotalHitValue;
        public int mMaxLevel;
        public byte mCharNeedGrade;
        public byte mUseAP;
        public ESKILL_REACT_TERMS_TYPE mReActTermsTypeEnum;
        public int mTableID;
        [CompilerGenerated]
        public int _mResourceTableID_k__BackingField;
        public EPAWN_ANIMATION_TYPE mActiveSkillAnimStateTypeEnum;
        public EPAWN_ANIMATION_TYPE mPowerHitSkillReadyAnimStateTypeEnum;
        public bool mIsLegend;
        public ECHAIN_SKILL_TYPE mChainSkillType;
        public string mNameStr;
        public string mEvoMessageStr;
        [CompilerGenerated]
        public string _mIconSprite_k__BackingField;
        public string mActiveSkillAnimStateStr;
        public string mPowerHitSkillReadyAnimStateStr;
        public string mResourceTableIDStr;
        [SerializeField]
        public List<SkillTableLevelDataStr> mLevelDataList;

        public int mResourceTableID { get => _mResourceTableID_k__BackingField; set { _mResourceTableID_k__BackingField = value; } }
        public string mIconSprite { get => _mIconSprite_k__BackingField; set { _mIconSprite_k__BackingField = value; } }
    }

    [Serializable]
    public struct SpellResourceTableStr
    {
        public short mTableID;
        public string mTableIDStr;
        public string mIconRsc;
        public string mSubIconRsc;
        public int mSubIconPriority;
        public string mSpecial_effect;
        public string mOnceEffectStr;
        public string mKeepEffectStr;
        public EREMAIN_EFFECT_ATTACH_TYPE mKeepEffectAttachTypeEnum;
        public string mDestroyEffectStr;
        public string mDamageEffectStr;
        public ESPELL_ANIMATION_TYPE mAnimationTypeEnum;
        public string mBuffTileEffectStr;
    }

    [Serializable]
    public struct SpellTableStr
    {
        public bool mIsCanResistance;
        public bool mIsCanResistanceBoss;
        public bool mIsCanResistanceGimmick;
        public bool mIsShowSpellText;
        public bool mIsOverlapApply;
        public ESPELL_TERMS_TYPE mTermsTypeEnum;
        public int mTermsTypeValue;
        public byte mActiveRate;
        public ESPELL_TARGET_GROUP_TYPE mTargetGroupEnum;
        public ESPELL_TARGET_TYPE mTargetTypeEnum;
        public byte mTargetCount;
        public ESPELL_FUNCTION_TYPE mFunctionTypeEnum;
        public ESPELL_BASE_VALUE_TYPE mBaseValue01Enum;
        public ESPELL_BASE_VALUE_TYPE mBaseValue02Enum;
        public ESPELL_REMOVE_TYPE mRemoveTypeEnum;
        public byte mKeepTurn;
        public EEQUIPMENT_SKILLTYPE mEquipmentSkillTypeEnum;
        public byte mResistancePriority;
        public byte mMaxOverlayCount;
        public ESPELL_TEXT_COLOR mTextColorEnum;
        public ESPELL_TEXT_SHOW_TYPE mTextShowTypeEnum_WhenApplySpell;
        public ESPELL_TEXT_SHOW_TYPE mTextShowTypeEnum_WhenDamageState;
        public ESPELL_TYPE mTypeEnum;
        public ESPELL_CATEGORY_TYPE_01 mCategoryTypeEnum01;
        public ESPELL_CATEGORY_TYPE_02 mCategoryTypeEnum02;
        public short mCheckSpellValue;
        public short mResourceTableID;
        public int mTableID;
        public int mChangeValue01;
        public int mChangeValue02;
        public string mSpellExplanationInDescriptionTableStr;
        public int mApplyLimitGroup;
    }

    [Serializable]
    public struct SpellEvolutionTableStr
    {
        public byte mActiveRate;
        public ESPELL_TARGET_TYPE mTargetTypeEnum;
        public byte mKeepTurn;
        public int mTableID;
        public int mChangeValue01;
        public int mChangeValue02;
    }

    [Serializable]
    public struct InnerNexusUpgradeLevelTableStr
    {
        public int mLevel;
        public EPROPERTY_TYPE mNeedProperty;
        public int mNeedCost;
    }

    [Serializable]
    public struct NexusUpgradeTableStr
    {
        public int mGrade;
        public int mMaxLevel;
        [SerializeField]
        public List<InnerNexusUpgradeLevelTableStr> mNexusUpgradeDataList;
    }

    public struct ObjectBuffInfoStr
    {
        public List<int> mSkillTableIDList;
        public List<int> mSkillLevelList;
    }

    [Serializable]
    public struct ObjectBuffTable
    {
        public int mId;
        public int mLevel;
        public int mMax_level;
        public int mLvup_price;
    }

    public struct InnerNexusLevelTableStr
    {
        public int mStatLevel;
        public int mAttackStat_LevelUp_Cost;
        public int mDefenseStat_LevelUp_Cost;
        public int mHPStat_LevelUp_Cost;
        public int mCriticalRateStat_LevelUp_Cost;
        public int mCriticalDamageRateStat_LevelUp_Cost;
        public int mSpellResistanceRateStat_LevelUp_Cost;
    }

    [Serializable]
    public struct NexusLevelTable
    {
        public int mId;
        public int mMin_stat_level;
        public int mMax_stat_level;
        public int mEvo_price;
        public int mStat_level;
        public ECHAR_STAT_TYPE mStat_type;
        public int mStat_lvup_price;
    }

    [Serializable]
    public struct InnerDungeonClearMissionTableStr
    {
        public EDungeonClearMissionType mClearMissionTypeEnum;
        public EDungeonClearDefeatType mDefeatMissionTypeEnum;
        public string mDescriptionTableID;
        public string mDescriptionStr;
        public bool mIsClear;
    }

    [Serializable]
    public struct DungeonClearMissionTableStr
    {
        public int mTableID;
        [SerializeField]
        public Dictionary<int, List<InnerDungeonClearMissionTableStr>> mClearMissionInfoByRoundDictionary;
    }

    [Serializable]
    public struct InnerDungeonRankMissionTableStr
    {
        public EDungeonRankMissionType mRankMissionTypeEnum;
        public int mTurnLimitCount;
        public int mValue_1;
        public int mValue_2;
        public string mDescriptionTableID;
        public string mDescricptionStr;
        public string mReadyDescriptionTableID;
        public string mReadyDescricptionStr;
        public int mCurrentValue_1;
        public int mCurrentValue_2;
        public int mCurrentTurnLimitCount;
        public EDungeonRankMissionResultType mResultTypeEnum;
    }

    [Serializable]
    public struct DungeonRankMissionTableStr
    {
        public int mTableID;
        [SerializeField]
        public List<InnerDungeonRankMissionTableStr> mRankMissionInfoList;
    }

    [Serializable]
    public struct InnerDungeonLimitTalbeStr
    {
        public int id;
        public int enterLimit;
        public int purchaseLimit;
        public int purchaseCount;
        public EGAME_GOODS_TYPE goodsType;
        public int price;
    }

    [Serializable]
    public struct DungeonLimitTalbeStr
    {
        public int id;
        [SerializeField]
        public List<InnerDungeonLimitTalbeStr> list;
    }

    [Serializable]
    public struct GameTableDataStr
    {
        public int mValue01;
        public int mValue02;
        public int mValue03;
    }

    [Serializable]
    public struct GameTableStr
    {
        public int mTableID;
        [SerializeField]
        public Dictionary<int, GameTableDataStr> mDict_DataByType;
    }

    [Serializable]
    public struct ItemTableStr
    {
        public int mTableID;
        public EITEM_TYPE mType;
        public string mCommonRscTableIDStr;
        public int mCommonRscTableId;
        public string mNameDescriptionIDStr;
        public string mNameStr;
        public string mDescriptionTableIDStr;
        public string mDescriptionStr;
        public string mDrop_infoTableIdStr;
        public string mDrop_infoStr;
        public int mPackageId;
    }

    public struct CharColorTableStar
    {
        public string mTableID;
        public int mType;
        public string mColor;
    }

    public struct EquipmentMakingTableStr
    {
        public int mTableID;
        public int mCombinationGrade;
        public int[] mCombinationMaterial;
        public Dictionary<int, int> mMakingRate;
        public int mCost;
    }

    public struct BattleDeckObj
    {
        public int mCharUID;
        public Vector2 mLocation;
        public bool mIsLeader;
        public EPvPCharacterType mType;
    }

    public struct UserBattleRankObj
    {
        public int mRank;
        public int mScore;
        public int mSuccessive;
        public long mSuccessiveTime;
        public long mBattle_list_reset_time;
        public string mGuild_name;
    }

    public struct PvPBattleCharacterInfoStr
    {
        public CharacterObj mCharObj;
        public NexusObj mNexusObj;
        public List<EquipmentObj> mEquipments;
        public BattleDeckObj mDeckLocation;
    }

    public struct PvpBattleNexusInfo
    {
        public NexusObj mNexus;
        public BattleDeckObj mDeckLocation;
    }

    public struct PvPBattleSkillInfoStr
    {
        public int mTableID;
        public int mLevel;
        public ESKILL_NATURAL_TYPE mNaturalSkillTypeEnum;
    }

    public struct BattleListData
    {
        public int mIndex;
        public long mUser_id;
        public int mRank;
        public int mScore;
        public int mLevel;
        public string mGameNickName;
        public string mGuild_name;
        public EPvPBattleResultType mBattleState;
        public List<PvPBattleCharacterInfoStr> mCharacterInfos;
        public PvpBattleNexusInfo mNexusInfo;
        public UserInfoObj mUserInfoObj;
    }

    public struct BattleDefenseLogObj
    {
        public int mIdx;
        public int mOffense_id;
        public string mOffense_nickname;
        public List<int> mOffense_char_list;
        public List<int> mOffense_char_level;
        public List<int> mOffense_costume_list;
        public int mOffense_score;
        public int mDefense_id;
        public List<int> mDefense_char_list;
        public List<int> mDefense_char_level;
        public List<int> mDefense_costume_list;
        public int mDefense_score;
        public int mWinner_id;
        public int mDefense_honor_point;
    }

    public struct RealTimeBattleRankObj
    {
        public int mRank;
        public int mScore;
        public int mSuccessive;
        public long mSuccessiveTime;
        public string mGameNickName;
        public string mUserId;
        public string mCountry;
        public int mBattleCode;
        public int mBattleIdx;
    }

    public struct FriendShipBattleInfo
    {
        public long mUserID;
        public string mUserGlobalID;
    }

    public struct TotalBattleStatsObj
    {
        public int mType;
        public int mStart_score;
        public int mWin_count;
        public int mGain_score;
        public int mLose_count;
        public int mNexus_win_count;
        public int mNexus_lose_count;
        public int mEnemy_kill_count;
        public int mArmy_kill_count;
        public int mGain_honor_point;
    }

    [Serializable]
    public struct CheatInfoStr
    {
    }

    [Serializable]
    public struct SummonInfoStr
    {
        public int mId;
        public int mType;
        public List<int> mRewardProductList;
        public int mResultEffect;
        public int mTutorialFlag;
        public int mOrder;
        public ESUMMON_TAB_TYPE mTabType;
        public EGAME_GOODS_TYPE mPriceType;
        public int mPriceValue;
        public int mGoldValue;
        public int mButtonRepeatValue;
        public int mStartDate;
        public int mEndDate;
        public string mShopRscTableIDStr;
        public int mShopRsc;
        public string mTitleDescriptionTableIDStr;
        public string mTitleStr;
        public string mHavePriceTypeTextDescriptionTableIDStr;
        public string mHavePriceTypeTextStr;
        public int mHide;
        public int mOfferwallHour;
        public int mSummonRetry;
        public string mResultRscTableIDStr;
        public string mShopDimRscTableIDStr;
        public int mShopDimRsc;
        public int mPoint;
        public string mPointTitle;
        public string mPointRsc;
    }

    [Serializable]
    public struct CommonRscStr
    {
        public string mId;
        public string mRsc1;
        public string mRsc1_Sprite;
        public string mRscInfoStr;
    }

    public struct PvPUIPartyInfoStr
    {
        public int mUserUID;
        public List<PvPUIPartyCharInfoStr> mPartyCharInfoList;
    }

    public struct PvPUIPartyCharInfoStr
    {
        public int mCharUID;
        public int mSlotPosIndex;
        public bool mIsLeader;
        public bool mIsGimmick;
        public Vector2 mStartPosition;
    }

    public struct PvPBattleMyInfoStr
    {
        public int mUserUID;
        public PvPUIBattleRecordInfoStr mPvPUIBattleRecordInfoStr;
    }

    public struct PvPUIBattleRecordInfoStr
    {
        public string mUserName;
        public int mUserLevel;
        public int mUserGrade;
        public int mGradeNow;
        public int mRankNow;
        public int mWinNow;
        public int mTopPercentNow;
        public int mWinPercentNow;
        public int mDefensePercentNow;
        public int mGradeBest;
        public int mRankBest;
        public int mWinBest;
        public int mTopPercentBest;
        public int mWinPercentBest;
        public int mDefensePercentBest;
    }

    public struct PvPUIBattleListMyInfoStr
    {
        public int mUID;
        public int mGrade;
        public int mRanking;
        public int mLevel;
        public string mNickName;
        public int mWInPoint;
        public int mWinRank;
        public int mWinningStreak;
    }

    public struct PvPUIBattleListUserInfoStr
    {
        public string userUID;
        public string userProfileImageURL;
        public int userLevel;
        public string userNickName;
        public int userGrade;
        public int userWinPoint;
        public int[] userPartyCharID;
        public int userBattleDistinction;
    }

    [Serializable]
    public struct CronustowerStr
    {
        public int mId;
        public int mSeason;
        public int mGrade;
        public int mIsHidden;
        public int mFloor;
        public int mOnceReward;
        public int[] mHiddenMissionStage;
        public int mHiddenStageId;
        public int mHiddenOpenStageId;
        public int mUIType;
    }

    public struct SeasonObj
    {
        public long mIdx;
        public int mId;
        public int mSeason;
        public long mStart_time;
        public long mEnd_time;
    }

    public struct CronusSeasonObj
    {
        public int mSeason;
        public long mStartTime;
        public long mEndTime;
    }

    public struct CronusRecordObj
    {
        public int mCurrentFloor;
        public int mGrade;
        public int mLastFloor;
        public int mBestFloor;
        public int mReviveCount;
        public long mReviveChargeTime;
    }

    public struct CronusHiddenStageObj
    {
        public int mId;
        public int mState;
        public int mWave;
        public int mRemainCount;
        public long mBestTime;
        public long mBeginTime;
        public long mEndTime;
    }

    public struct CronusSeasonHiddenObj
    {
        public int mStageId;
        public string mDiscoverNickname;
        public int mState;
    }

    public struct FriendCronusInfoObj
    {
        public long mUserId;
        public int mLevel;
        public string mHubPictureURL;
        public int mBestFloor;
        public int mRepresentCharId;
    }

    public struct CharacterRankObj
    {
        public int mId;
        public float mPercent;
        public int mStageId;
    }

    [Serializable]
    public struct UserCharacterSkillStr
    {
        [SerializeField]
        public int mLevel;
        [SerializeField]
        public ESKILL_NATURAL_TYPE mNaturalTypeEnum;
    }

    public struct UserInfoObj
    {
        public long mUserId;
        public string mUserGlobalId;
        public string mChannel;
        public int mExp;
        public string mChannel_id;
        public long mChannel_did;
        public long mChannel_vid;
        public string mGameNickName;
        public int mLevel;
        public string mLastAppVersion;
        public long mLastLoginTime;
        public string mLanguage;
        public string mOsVersion;
        public string mDeviceModel;
        public int mNetworkType;
        public string mPlatform;
        public int mGameIndex;
        public string mHubPicture;
        public int mCharSlotNum;
        public int mEquipmentSlotNum;
        public int mRelicSlotNum;
        public int mCostumeSlotNum;
        public int mUserState;
        public int mRepresentative;
        public int mRepresentativeID;
        public int mRepresentativeCostumeID;
        public int mPushState;
        public long mCreateTime;
        public string mCountry;

        public GameDefine.ELANGUAGE_TYPE GetLanguage()
        {
            bool bVar1;
            GameInfo pPVar2;
            string pSVar3;
            ELANGUAGE_TYPE GVar5;
            string this_00;
            ELANGUAGE_TYPE local_34;

            pPVar2 = GameInfo.Instance;
            this_00 = pPVar2.AHENHAPBAPI;
            local_34 = GameDefine.ELANGUAGE_TYPE.Korean;
            pSVar3 = local_34.ToString();
            bVar1 = this_00.Equals(pSVar3);
            if (bVar1)
            {
                GVar5 = GameDefine.ELANGUAGE_TYPE.Korean;
            }
            else
            {
                local_34 = GameDefine.ELANGUAGE_TYPE.Japanese;
                pSVar3 = local_34.ToString();
                bVar1 = this_00.Equals(pSVar3);
                if (bVar1)
                {
                    GVar5 = GameDefine.ELANGUAGE_TYPE.Japanese;
                }
                else
                {
                    local_34 = GameDefine.ELANGUAGE_TYPE.Thai;
                    pSVar3 = local_34.ToString();
                    bVar1 = this_00.Equals(pSVar3);
                    GVar5 = GameDefine.ELANGUAGE_TYPE.Thai;
                    if (!(bVar1))
                    {
                        local_34 = GameDefine.ELANGUAGE_TYPE.ChineseSimplified;
                        pSVar3 = local_34.ToString();
                        bVar1 = this_00.Equals(pSVar3);
                        GVar5 = GameDefine.ELANGUAGE_TYPE.ChineseSimplified;
                        if (!(bVar1))
                        {
                            local_34 = GameDefine.ELANGUAGE_TYPE.ChineseTraditional;
                            pSVar3 = local_34.ToString();
                            bVar1 = this_00.Equals(pSVar3);
                            if (bVar1)
                            {
                                GVar5 = GameDefine.ELANGUAGE_TYPE.ChineseTraditional;
                            }
                            else
                            {
                                local_34 = GameDefine.ELANGUAGE_TYPE.German;
                                pSVar3 = local_34.ToString();
                                bVar1 = this_00.Equals(pSVar3);
                                if (bVar1)
                                {
                                    GVar5 = GameDefine.ELANGUAGE_TYPE.German;
                                }
                                else
                                {
                                    local_34 = GameDefine.ELANGUAGE_TYPE.Spanish;
                                    pSVar3 = local_34.ToString();
                                    bVar1 = this_00.Equals(pSVar3);
                                    if (bVar1)
                                    {
                                        GVar5 = GameDefine.ELANGUAGE_TYPE.Spanish;
                                    }
                                    else
                                    {
                                        local_34 = GameDefine.ELANGUAGE_TYPE.French;
                                        pSVar3 = local_34.ToString();
                                        bVar1 = this_00.Equals(pSVar3);
                                        if (!(bVar1))
                                        {
                                            local_34 = GameDefine.ELANGUAGE_TYPE.Portuguese;
                                            pSVar3 = local_34.ToString();
                                            bVar1 = this_00.Equals(pSVar3);
                                            if (bVar1)
                                            {
                                                GVar5 = GameDefine.ELANGUAGE_TYPE.Portuguese;
                                            }
                                            else
                                            {
                                                local_34 = GameDefine.ELANGUAGE_TYPE.Russian;
                                                pSVar3 = local_34.ToString();
                                                bVar1 = this_00.Equals(pSVar3);
                                                if (!(bVar1))
                                                {
                                                    GVar5 = GameDefine.ELANGUAGE_TYPE.Russian;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return GVar5;
        }
    }

    public class UserGoodsObj
    {
        public int mGold;
        public int mGoldFree;
        public int mGoldTotal;
        public int mElyon;
        public int mElyonFree;
        public int mElyonTotal;
        public int mPvpTicket;
        public int mPveTicket;
        public int mEnergyOfDimension;
        public int mEnergyOfDimensionFree;
        public int mEnergyOfDimensionTotal;
        public int mEnergyOfDimensionAttack;
        public int mNormalSummonTicket;
        public int mHighSummonTicket;
        public int mFriendshipPoint;
        public int mLegendSummonTicket;
        public int mChallenge;
        public int mHonorPoint;
        public long mPvpCalculationTime;
        public long mPveCalculationTime;
        public int mRookSummonTicket;
        public int mBishopSummonTicket;
        public int mKingSummonTicket;
        public int mKnightSummonTicket;
        public int mQueenSummonTicket;
        public int mAncientSummonTicket;
        public int mFourstarSummonTicket;
        public int mFiveStarSelectSummonTicket;
        public int mFourStarSelectSummonTicket;
        public int mLegendarySelectSummonTicket;
        public int mSoulStone;
        public int mFriendlyMatchTicket;
        public int mAncientRunePoint;
        public int mEquipChallenge;
        public int mSealOfMoonlightTicket;
        public int mSealOfFlameTicket;
        public int mSealOfAquaTicket;
        public int mSealOfPlantTicket;
        public int mSealOfSunTicket;
        public int mGuildWarCoin;
        public int mMoriaPiece;
        public int mPieceOfStar;
        public int mEventCash;
        public int mLegendMoriaPiece;
        public int mKirkePiece;
        public int mBasicArenaRewardTicket;
        public int mEventArenaRewardTicket;
        public long mBasicPvpTicketTime;
        public long mEventPvpTicketTime;
        private int CIEPKGICKCE;
        private int DMPEEPJMJFE;
        private int EEGIPGELCEC;
        private int LDFIPEHDODA;
        private int OKHDADGGOPN;
        private int KEJKMBOGEKP;

        public UserGoodsObj()
        {
            var GVar2 = TableManager.Instance.GetGameInfo(0x30da7, 0);
            this.CIEPKGICKCE = GVar2.mValue01;

            GVar2 = TableManager.Instance.GetGameInfo(0x30da8, 0);
            this.DMPEEPJMJFE = GVar2.mValue01;

            GVar2 = TableManager.Instance.GetGameInfo(0x92806, 0);
            this.EEGIPGELCEC = GVar2.mValue02;

            GVar2 = TableManager.Instance.GetGameInfo(0x92808, 0);
            this.LDFIPEHDODA = GVar2.mValue02;

            GVar2 = TableManager.Instance.GetGameInfo(0x92806, 0);
            this.OKHDADGGOPN = GVar2.mValue03;

            GVar2 = TableManager.Instance.GetGameInfo(0x92808, 0);
            this.KEJKMBOGEKP = GVar2.mValue03;
        }

        public void UpdateTickets()
        {
            TableManager this_00;
            UserInfo this_01;
            UserExpStr GStack_110;
            UserInfoObj GStack_f8;

            this_00 = TableManager.Instance;
            this_01 = UserInfo.Instance;
            GStack_f8 = this_01.UserInfoObj;
            GStack_110 = this_00.GetUserLevel(GStack_f8.mLevel);
            this.CalculateTicket(ref this.mPveTicket, GStack_110.mPVE_Ticket_Max, this.DMPEEPJMJFE, ref this.mPveCalculationTime);
            this.CalculateTicket(ref this.mPvpTicket, GStack_110.mPVP_Ticket_Max, this.CIEPKGICKCE, ref this.mPvpCalculationTime);
            return;
        }

        public void CalculateTicket(ref int MKCCCBNHAGO, int DOPOKILGGOF, int OCBJHNFNHGL, ref long DBIKIEFDAMP)
        {
            long iVar1;
            double dVar2;
            TimeSpan local_38;

            if ((MKCCCBNHAGO) < (DOPOKILGGOF))
            {
                iVar1 = ServerTimeInfo.TempGetUnixTimeStamp();
                Inlined.FUN_00faf9bc(out local_38, 0, 0, ((OCBJHNFNHGL) - (iVar1)) + (DBIKIEFDAMP));
                dVar2 = local_38.Ticks;
                if ((dVar2) <= (0))
                {
                    MKCCCBNHAGO = (MKCCCBNHAGO) + (1);
                    DBIKIEFDAMP = (DBIKIEFDAMP) + (OCBJHNFNHGL);
                }
            }
            return;
        }
    }

    [Serializable]
    public struct GoodsStr
    {
        public int mID;
        public string mResourceIDStr;
        public int mResourceID;
        public string mReward_ResourceIdStr;
        public int mLimit;
        public int mReward_ResourceId;
        public string mNameDesIDStr;
        public string mNameDesStr;
        public string mDescriptionIDStr;
        public string mDescriptionStr;
    }

    [Serializable]
    public struct WaveRewardStr
    {
        public int mId;
        public int mWaveCount;
        public int mReward;
    }

    [Serializable]
    public struct AICustomizeTableStr
    {
        public int mID;
        public EAI_CUSTOMIZE_TARGET_OPTION_TYPE mTargetOptionTypeEnum;
        public int mAITableID;
        public string mDescription;
    }

    [Serializable]
    public struct AITableStr
    {
        public int mID;
        [SerializeField]
        public Dictionary<int, List<AITable_SituationStr>> mSituationInfoDictionary;
    }

    [Serializable]
    public struct AITable_SituationStr
    {
        public EAI_SITUATION_TYPE mSituationTypeEnum1;
        public EAI_SITUATION_TYPE mSituationTypeEnum2;
        public List<int> mActionIDList;
    }

    [Serializable]
    public struct AI_MoveTableStr
    {
        public int mID;
        public int mActiveRate;
        public bool mIsCheckMemberOnlyOne;
        public List<EAI_MOVE_CHARACTER_TYPE> mSelectPawnFilteringTypeList;
        public List<EAI_MOVE_CHARACTER_PRIORITY_TYPE> mSelectPawnPriorityTypeList;
        public List<EAI_MOVE_POSITION_TYPE> mDestinatonFilteringTypeList;
        public List<EAI_MOVE_POSITION_PRIORITY_TYPE> mDestintionPriorityTypeList;
    }

    [Serializable]
    public struct AI_SkillTableStr
    {
        public int mID;
        public int mActiveRate;
        public EAI_SKILL_TARGET_PARTY_TYPE mTargetFilteringType;
        public EAI_SKILL_TARGET_TYPE mTargetFilteringType_Detail;
        public List<ESPELL_TYPE> mMustHaveSpellTypeList;
        public ESPELL_CATEGORY_TYPE_01 mMustHaveSpellCategoryType01;
        public List<ESPELL_TYPE> mMustNotHaveSpellTypeList;
        public ESPELL_CATEGORY_TYPE_01 mMustNotHaveSpellCategoryType01;
        public List<EAI_SKILL_TARGET_PRIORITY_TYPE> mTargetPriorityTypeList;
        public ESKILL_TYPE mUseSkillType;
        public List<EAI_SKILL_SOURCE_EXCEPT_TYPE> mSourceExceptTypeList;
        public List<EAI_SKILL_SOURCE_PRIORITY_TYPE> mSourcePriorityTypeList;
    }

    public struct RewardItemObj
    {
        public EGAME_GOODS_TYPE mItemType;
        public List<Item> mReward_item_obj_list;

        public struct Item
        {
            public CharacterObj mCharObj;
            public EquipmentObj mEquipObj;
            public ItemObj mItemObj;
            public EquipmentCostumeStr mCostumeObj;
        }
    }

    public struct ItemObj
    {
        public int mId;
        public int mCount;
    }

    [Serializable]
    public struct ChapterStr
    {
        public int mID;
        public int mChapter_button;
        public ComplexType mGrade;
        public ChapterType mType;
        public ChapterGroup mChapterGroup;
        public string mTapNameTableIDStr;
        public string mTapNameStr;
        public string mMapResourceName;
        public string mChapter_nameTableIDStr;
        public string mChapter_NameStr;
        public int mStar_reward;
        public int mMax_s_rank;
        public int mPrev_chapter;
        public int mNext_chapter;
        public int mDungeonLimitId;
        public int mContinuePrice;
        public int mcontinueAddTurn;
        public int mRegular_schedule;
        public int mSeasonal_schedule;
        public int mAdmission_char;
        public int[] mStepGoalCounts;
        public int[] mStepRewardIDs;
        public int mSaveBattleOption;
        public ESKILL_CHATER_TYPE mLeaderSkillChapterTypeEnum;
        public int mContinueLimitCount;
        public int mBattle_repeat;

        public enum RewardRankStep
        {
            None = 0,
            Step1 = 1,
            Step2 = 2,
            Step3 = 3,
            MAX = 4
        }
    }

    [Serializable]
    public struct SeasonalScheduleTable
    {
        public int mId;
        public int mSeason;
        public SEASON_SCHEDULE_TYPE mSeason_schedule_type;
        public int mSeason_weeks;
        public System.DayOfWeek mSeason_start_day;
        public string mSeason_start_time;
        public string mSeason_start_date;
        public long mDuringtime_sec;
    }

    [Serializable]
    public struct StageStr
    {
        public int mID;
        public int mChapter_id;
        public int mSeason;
        public int mStage_button;
        public string mStage_nameTableIDStr;
        public string mStage_NameStr;
        public string[] mStage_number;
        public int mOpen_condition;
        public int mOpen_condition_level;
        public int mPrev_stage;
        public int mNext_stage;
        public ESTAGE_TYPE mStage_type;
        public ESTAGE_BATTLE_TYPE mBattle_mode;
        public int mUser_character;
        public EGAME_GOODS_TYPE mTicket_type;
        public int mTicket_value;
        public int mSave_slot;
        public List<int> mRoundTableIDList;
        public int mClearMissionTableID;
        public int mRankMissionTableID;
        public int mWaveID;
        public int mTotal_enemy;
        public int mLose_gold;
        public int mWin_gold;
        public int mWin_elyon;
        public int mLose_character_exp;
        public int mWin_character_exp;
        public int mRose_user_exp;
        public int mWin_user_exp;
        public int mWin_ticket;
        public int mAdditional_reward_1;
        public int mAdditional_reward_2;
        public int mAdditional_reward_3;
        public int mStage_s_rank_reward;
        public int mDifficulty;
        public int mWaveReward;
        public int mUserPlacementTableID;
        public int mLimitTurnCount;
        public int mUserSpendTurn_Min;
        public int mMinSpendTime;
        public int mStageSkillTableID;
        public string mSoundBattleReady;
        public string mSoundBattle;
        public string mSoundAmbient;
        public int mCompulsoryAttackRange;
        public int mRangeCharacterRestriction;
        public bool mIsBossStage;
        public short mBanAttackRangeId;
        public EDEFAULT_RAGE_MODE_TYPE mRageModeDefaultType;
        public int mEventItem;
        public bool mIsMoveLock;
        public int mExpeditionTime;
        public string mProperty_Summary;
    }

    public struct DungeonStageObj
    {
        public string mDungeonUniqueID;
        public int mChapterID;
        public int mStageId;
        public ComplexType mStageGrade;
        public int mBestTurnCount;
        public BattleRank mRank;
        public long mBestTime;
        public long mBeginTime;
        public long mEndTime;
    }

    public struct WaveStr
    {
        public int mID;
    }

    [Serializable]
    public struct RewardTableStr
    {
        public int mID;
        public EGAME_GOODS_TYPE mType;
        public int mRewardID;
        public int mReward_value;
        public float mRate;
        public string mTitle;
        public int mEvent;
    }

    [Serializable]
    public struct StoryTableStr
    {
        public int mID;
        public Story.Enum.MainType mMainType;
        public int mOrder;
        public string mText;
        public string mName;
        public string[] mValues;
        [SerializeField]
        public Narrator[] mNarrators;
        public string mAssetRsc;
        public string mBgAtalsPath;
        public string mBgSpriteName;
        public string mVoiceSoundTableID;

        [Serializable]
        public struct Narrator
        {
            public Story.Enum.NarratorState mState;
            public Story.Enum.EmotionType mEmotion;
            public string mRscName;
        }
    }

    [Serializable]
    public struct StoryRscTableStr
    {
        public const int MAX_ID_COUNT = 5;
        public string textID;
        public int[] mAwakenIDs;
        public string mNormalCharRscID;
        public string mAwakenCharRscID;
    }

    [Serializable]
    public struct UserExpStr
    {
        public int mLevel;
        public int mMax_level;
        public int mExp;
        public int mPVP_Ticket_Max;
        public int mPVE_Ticket_Max;
    }

    [Serializable]
    public struct UPVector2
    {
        public float x;
        public float y;

        public UPVector2(float x, float y)
        {
            this.x = x;
            this.y = y;
        }
    }

    [Serializable]
    public struct StageUserPlacementTableStr
    {
        public int mID;
        public Dictionary<UPVector2, EDIRECTION> mLocationInfoDictionary;
    }

    [Serializable]
    public struct DefeatValue
    {
        public int mStage;
        public int mSuccessive;
    }

    [Serializable]
    public struct EquipmentSet
    {
        public EEQUIPMENT_SET_TYPE mId;
        public int mVolume;
        public EEQUIPMENT_SET_TYPE mType;
        public int mValue;
        public int mSkilId;
        public int[] mSet_weights;
    }

    [Serializable]
    public struct DefeatedGuide
    {
        public int mId;
        public int mStage_condition;
        public int mWinnable;
        public int mExclusion;
        public int mHelp_id;
        public string mDescritionId;
        public int mExclusionValue;
        public int mGotoType;
        public int mGotoValue;
        public int mWeight;
        public string mRscID;
    }

    [Serializable]
    public struct EquipmentGradeTable
    {
        public int mId;
        public int mEnchant_level;
        public int mEnchant_price;
        public int mEnchant_max_level;
        public int mRelease_price;
        public int mRelease_price_01;
        public int mRelease_price_02;
        public int mRelease_price_03;
        public int mRelease_price_04;
        public int mSell_price;
        public int mExtract_price;
        public int mExtract_price_01;
        public int mExtract_price_02;
        public int mExtract_price_03;
        public int mExtract_price_04;
        public int mAwaken_price;
        public int mAwaken_set_piece;
    }

    [Serializable]
    public struct ItemLvUpMaterialTable
    {
        public int mID;
        public int mPrice;
        public int mExp;
    }

    [Serializable]
    public struct SuddenDeathStr
    {
        public int mID;
        public int mActivate_timing;
        public int mAccumulate_interval;
        public int mIncrease_damage_rate;
    }

    public struct BattleRankInfo
    {
        public List<BattleRankObj> mTopRanks;
        public Dictionary<int, List<BattleRankObj>> mGradeRanks;
        public List<BattleRankObj> mFriendRanks;
        public List<BattleRankObj> mGuildRanks;
    }

    public struct BattleRankObj
    {
        public int mUser_id;
        public string mGameNickname;
        public int mRank;
        public int mScore;
        public int mLevel;
        public string mGuild_name;
    }

    public struct BattleInfo
    {
        public UserBattleRankObj mMyRank;
        public List<BattleDefenseLogObj> mBattleDefenseLogObjs;
        public List<BattleListData> mBattleListDatas;
        public List<TotalBattleStatsObj> mTotalBattleStatsObjs;
        public RewardItemObj mRewardItemObj;
        public BattleDailyMissionObj mBattleDailMissionObj;
        public BattleRankStatsObj mBattleRankStatsObj;
    }

    [Serializable]
    public struct PvpGrade
    {
        public int mId;
        public int mPvp_grade;
        public int mStart_score;
        public int mMin_score;
        public int mMax_score;
        public int mHonor_point;
        public string mDescription;
        public int mReset_score;
        public int mGuild_coin;
    }

    [Serializable]
    public struct PvpReward
    {
        public int mId;
        public int mGrade;
        public int mUpper_rank;
        public int mLower_rank;
        public int mReward_1;
        public int mReward_2;
        public int mUpper_rank_percent;
        public int mLower_rank_percent;
    }

    public struct RealTimePvpRank
    {
        public RealTimeBattleRankObj mMyRealTimeBattleInfo;
        public List<RealTimeBattleRankObj> mBattleTopeRankList;
        public Dictionary<int, List<RealTimeBattleRankObj>> mBattleGradeRankList;
        public List<RealTimeBattleRankObj> mBattleFriendRankList;
        public List<RealTimeBattleRankObj> mBattleGuildRankList;
        public TotalBattleStatsObj mTotalBattleStatsObj;
        public RealTimeBattleDailyMissionObj mRealTimeBattleDailyMissionObj;
    }

    public struct RealTimeBattleDailyMissionObj
    {
        public int mBattle_win_count;
        public long mReset_time;
        public int mReward_id;
    }

    public struct BattleDailyMissionObj
    {
        public int mBattle_win_count;
        public long mReset_time;
        public int mReward_id;
    }

    public struct RealTimePvpBattleInfo
    {
        public REAL_TIME_BATTLE_STATE mBattleState;
        public string mBattleRoomName;
        public string mBattleServerIP;
        public int mBattleServerPort;
        public bool mIsFriendShipBattle;
        public string mMatchingServerIP;
        public int mMatchingServerPort;
        public string mWatchingServerIP;
        public int mWatchingServerPort;
    }

    public struct RealtimeBattleLogObj
    {
        public int mbattle_code;
        public string mBattle_user_id_1;
        public string mBattle_user_id_2;
        public string mBattle_room_name;
        public string mWin_user_id;
        public int mUser_score_1;
        public int mUser_score_2;
        public string mStart_time;
        public string mEnd_time;
        public REAL_TIME_BATTLE_STATE mState;
        public string mBattle_server_ip;
        public int mBattle_server_port;
        public List<int> mBattle_user_char_list_1;
        public List<int> mBattle_user_char_list_2;
        public List<int> mBattle_user_costume_list_1;
        public List<int> mBattle_user_costume_list_2;
    }

    public struct RealTimePvpOpenTimeInfo
    {
        public int mStartTime;
        public int mEntTime;
    }

    [Serializable]
    public struct CharGradeTable
    {
        public int mId;
        public int mChar_exp;
        public int mSell_type;
        public int mSell_value;
        public int mEvo_material_1_id;
        public int mEvo_material_1_count;
        public int mEvo_material_2_id;
        public int mEvo_material_2_count;
        public int mEvo_gold_price;
        public int mEnchant_total_exp;
        public int mEnchant_exp_gr_1;
        public int mEnchant_exp_gr_2;
        public int mEnchant_exp_gr_3;
        public int mEnchant_exp_gr_4;
        public int mEnchant_exp_gr_5;
        public int mEnchant_exp_gr_6;
        public int mEnchant_gold_price;
        public int mEnchant_big_success_rate;
        public int mEnchant_big_success_boost;
        public int mAwk_material_1_id;
        public int mAwk_material_1_count;
        public int mAwk_material_2_id;
        public int mAwk_material_2_count;
        public int mAwk_material_3_id;
        public int mAwk_material_3_count;
        public int mAwk_gold_price;
        public int mLegend_awk_soul_price;
        public int mTra_material_id;
        public int mTra_material_count;
        public int mTra_gold_price;
        public int mLegend_tra_soul_price;
        public int mCha_gold_price;
    }

    [Serializable]
    public struct RegularScheduleTable
    {
        public int mId;
        public eSCHEDULE_TYPE mScheduleType;
        public DayOfWeek mStartDay;
        public string mStartTime;
        public int mStartDate;
        public int mEndDate;
        public string mEndTime;

        public enum eSCHEDULE_TYPE
        {
            NONE = 0,
            WEEK = 1,
            MONTH = 2
        }
    }

    [Serializable]
    public struct ManufacturingTable
    {
        public int mId;
        public int mBase_material_type;
        public int mBase_material_id;
        public int mBase_material_count;
        public int mAdditional_material_type;
        public int mAdditional_material_id;
        public int mAdditional_material_count;
        public int mManufacturing_price;
        public int mResult;
        public EMANUFACTURING_TYPE mManufacturing_type;
        public string mManufacturing_title;
        public string mManufacturing_info;
        public string mManufacturing_rsc1;
        public string mManufacturing_rsc2;
        public int mManufacturing_rsc1_common;
        public int mManufacturing_rsc2_common;
    }

    [Serializable]
    public struct QuestMainStr
    {
        public int mID;
        public int mChapter;
        public int mPrev;
        public MainQuestType mType;
        public string mTitle;
        public string mDescription;
        public string mIcon_Res;
        public int mGoto_Type;
        public int mGoto_Value;
        public HighCond mCondition_Mode;
        public int mCondition_Type;
        public string mCondition_Desc;
        public int mCondition_Value;
        public int mReward_ID;
        public int mReward_Exp;
        public int mScenario_ID;
    }

    [Serializable]
    public struct QuestArchievementStr
    {
        public int mID;
        public int mSubjectID;
        public int mType;
        public int mGroupID;
        public string mTitle;
        public string mIcon_Res;
        public int mOpenValue;
        public int mGotoType;
        public int mGotoValue;
        public HighCond mCondition_Mode;
        public int mCondition_Type;
        public int mCondition_Value;
        public string mCondition_Desc;
        public int mReward_ID;
    }

    [Serializable]
    public struct QuestAchievementSubjectStr
    {
        public int mID;
        public string mSubjectTextID;
        public string mBarIconRsc;
    }

    [Serializable]
    public struct QuestLimitedStr
    {
        public int mID;
        public int mType;
        public string mTitle;
        public string mIcon_Res;
        public int mOpenCondition;
        public int mOpenValue;
        public int mGotoType;
        public int mGotoValue;
        public HighCond mCondition_Mode;
        public int mCondition_Type;
        public int mCondition_Value;
        public string mCondition_Desc;
        public int mReward_ID;
    }

    [Serializable]
    public struct CombatPowerTable
    {
        public int mId;
        public int mValue_1;
        public int mValue_2;
    }

    public struct NexusObj
    {
        public int mUid;
        public int mId;
        public int mAttack_level;
        public int mDefense_level;
        public int mHp_level;
        public int mCritical_rate_level;
        public int mCritical_damage_rate_level;
        public int mSpell_resistance_rate_level;
        public int[] mSkillLevels;
        public Dictionary<int, NexusBuffObj> mBuff_list;
    }

    [Serializable]
    public struct NexusBuffObj
    {
        public int mNexus_uid;
        public int mId;
        public int mLevel;
    }

    public struct QuestAchievementObj
    {
        public int mID;
        public HighCond mCondition_Mode;
        public int mCondition_Type;
        public int mCondition_Value;
        public WorkType mType;
        public int mReward_ID;
        public long mInsert_time;
        public int mGoalValue;
    }

    public struct MailBoxObj
    {
        public int mId;
        public string mDescId;
        public string mMsg;
        public long mUserId;
        public long mSenderId;
        public MAIL_TYPE mMailType;
        public string mSenderNickname;
        public int mShopID;
        public EGAME_GOODS_TYPE mGoodsType;
        public int mItemId;
        public int mItemCount;
        public int mState;
        public long mLimitTime;
        public int mRepresentativeCharId;
        public int mRepresentativeCostumeId;
    }

    [Serializable]
    public struct LetterCollectAllStr
    {
        public EGAME_GOODS_TYPE mType;
        public int mId;
    }

    [Serializable]
    public struct SoundStr
    {
        public string mTextID;
        public UPSoundManager.Type mType;
        public List<string> mListFileName;
        public float mDelay;
        public int mPriority;
        public bool mLoop;
        public bool mFade;
        public bool mMapProperty;
        public int mUseRandom;
        public float mLimitOverlap;
    }

    public struct FriendObj
    {
        public long mUserId;
        public string mUserGlobalId;
        public string mNickname;
        public int mLevel;
        public string mHubPicture;
        public int mScore;
        public long mLastLoginTime;
        public int message_count;
        public long mLatestWhisperTimeStamp;
        public long mLastGiftTime;
        public int mRepresentativeCharId;
        public int mRepresentativeCostumeId;
        public string mGuild_name;
    }

    public struct CollectionBoardObj
    {
        public int mIdx;
        public int mCharGroup;
        public int mAttackRange;
        public long mUserId;
        public string mNickname;
        public int mLevel;
        public int mCharUId;
        public string mComment;
        public int mLikeCount;
        public int mLikeRank;
        public int mLikeState;
        public long mInsertTime;
    }

    public struct CharCollectionStoryObj
    {
        public int mId;
        public int mState;
    }

    [Serializable]
    public struct CollectionStoryStr
    {
        public int mId;
        public string mTitle;
        public int[] mCharGroupIds;
        public int mScenarioId;
        public int mRewardId;
    }

    public struct ConvertFileInfoStr
    {
        public string mConvertFileName;
        public bool mIsShouldRemove;
    }

    public struct DungeonChapterStarRewardObj
    {
        public int mChapterID;
        public int mRankCount;
        public int mRewardPackageID;
    }

    [Serializable]
    public struct InnerPackageDataStr
    {
        public int mRewardTableID;
        public int mRewardValue;
        public int mQuantity;
        public int mButtonOrder;
        public int mFormType;
        public int mRandomBoxId;
    }

    [Serializable]
    public struct PackageStr
    {
        public int mTableID;
        [SerializeField]
        public List<InnerPackageDataStr> mRewards;
    }

    [Serializable]
    public struct PackageRscStr
    {
        public int mTableID;
        public string mRscTableID;
        public string mRscTableID_Kor;
        public string mRscTableID_Eng;
        public string mRscTableID_Frn;
        public string mRscTableID_Ger;
        public string mRscTableID_Jpn;
        public string mRscTableID_Zhcn;
        public string mRscTableID_Zhtw;
        public string mRscTableID_Rus;
        public string mRscTableID_Esp;
        public string mRscTableID_Prt;
        public string mRscTableID_Tha;
        public int mRscID;
        public int mRscID_Kor;
        public int mRscID_Eng;
        public int mRscID_Frn;
        public int mRscID_Ger;
        public int mRscID_Jpn;
        public int mRscID_Zhcn;
        public int mRscID_Zhtw;
        public int mRscID_Rus;
        public int mRscID_Esp;
        public int mRscID_Prt;
        public int mRscID_Tha;
        public string mNameDescriptionTableID;
        public string mNameDescription;
        public string mDescriptionDescriptionTableID;
        public string mDescription;
    }

    [Serializable]
    public struct DisplayProductStr
    {
        public int mId;
        public int mBannerType;
        public int mOrder;
        public int mType;
        public int mLobbyOrder;
        public int mNewIconId;
        [SerializeField]
        public List<int> mShopIdList;
    }

    [Serializable]
    public struct LevelupPackageStr
    {
        public int mShopId;
        public int mUserLevel;
        public int mPackageId;
    }

    public struct LevelupPackageObj
    {
        public int mShopId;
        public int mLevel;
    }

    public struct FriendRepresentativeObj
    {
        public long mUser_id;
        public string mNickname;
        public EFREIND_STATE mState;
        public CharacterObj mCharObj;
        public CharEquipmentObj mCharEquipObj;
        public List<EquipmentObj> mEquipObjs;
        public CharCollectionRangeObj mCharCollectionRangeObj;
    }

    public struct GuildInfoObj
    {
        public long mUid;
        public string mName;
        public GuildEmblemObj mEmblem;
        public int mMaxMember;
        public string mIntro;
        public string mNotice;
        public string mMasterName;
        public int mMemberCount;
        public UI_Community.eGUILD_JOIN_TYPE mJoinType;
    }

    public struct GuildUserObj
    {
        public long mUserId;
        public int mGrade;
        public long mLastLoginTime;
        public int mBattleScore;
        public string mNickname;
        public string mProfileURL;
        public int mLevel;
        public string mUserGlobalId;
        public long mGuildUID;
        public bool mGuildWithdrawReservation;
        public long mWithdrawTime;
        public int message_count;
        public long mLatestWhisperTimeStamp;
        public int mRepresentativeCharId;
        public int mRepresentativeCostumeId;
        public int mState;
        public int mIsBattleDeck;
    }

    public struct GuildEmblemObj
    {
        public int mSymbol;
        public int mSymbolColor;
        public int mFrame;
        public int mFrameColor;
    }

    public struct GuildAttendanceStr
    {
        public int mId;
        public int mNum;
        public string mDescriptionId;
        public string mDescription;
        public int mReward_1;
        public int mReward_2;
    }

    public struct GuildAttendanceObj
    {
        public int mYesterdayAttendCount;
        public int mTodayAttendCount;
        public bool mIsAttend;
        public bool mIsReward;
    }

    public struct SpecialAttendanceRewardObj
    {
        public int mUserType;
        public int mAttandanceDay;
        public long mAttandanceTime;
        public int mRewardId;
        public long mUpdateTime;
    }

    public struct UserBoosterObj
    {
        public eBOOST_TYPE mBoosterType;
        public DateTime mStart_time;
        public DateTime mEnd_time;

        public enum eBOOST_TYPE
        {
            NONE = 0,
            EXP = 1
        }
    }

    [Serializable]
    public struct LoginRewardStr
    {
        public int mID;
        public int mRewardID;
        public string mGoodsNameDescID;
    }

    [Serializable]
    public struct LoadingTable
    {
        public string mId;
        public int mLevel_min;
        public int mLevel_max;
        public CONDITION mCondition;
        public int mContdition_value;
        public string mDescription;

        public enum CONDITION
        {
            NONE = 0,
            CHAPTER_ID = 1,
            DUNGEON_STAGE = 2,
            ATTACK_RANGE = 3
        }
    }

    [Serializable]
    public struct Loading_rscTable
    {
        public string mId;
        public int mLevel_min;
        public int mLevel_max;
        public CONDITION mCondition;
        public int mCondition_value;
        public int mChar_id;
        public string mChar_rsc;
        public string mTitle_Desc;

        public enum CONDITION
        {
            NONE = 0,
            CHAPTER_ID = 1,
            DUNGEON_STAGE = 2,
            ATTACK_RANGE = 3
        }
    }

    [Serializable]
    public struct ShopStr
    {
        public int mId;
        public Shop_Type mShopType;
        public int mDisplayCondition;
        public long mDisplayTime;
        public int mPackageId;
        public int mDisplayOrder;
        public Shop_Product_Size mProductSize;
        public string mProductRsc;
        public string mProductTitleTableId;
        public string mProductTitle;
        public string mProductDescriptionTableId;
        public string mProductDescription;
        public string mProductDescription2TableId;
        public string mProductDescription2;
        public string mProductDescription3TableId;
        public string mProductDescription3;
        public string mPopupDescriptionTableId;
        public string mPopupDescription;
        public Shop_Product_Badge mProductBadge;
        public int mPriceId;
        public double mPriceValue;
        public int mRepeatPurchaseLimit;
        public int mRepeatPurchaseCount;
        public bool mReceiveMail;
        public int mOfferCount;
        public string mDisplayStartTime;
        public string mDisplayEndTime;
        public int mDetailPopup;
        public int mSpotScene;
        public string mPidIOS;
        public string mPidAnd;
        public int mPackageRsc;
        public int mPricePos;
        public int mDailyPackageId;
        public int mPackageRsc2;
        public int mHotItemOrder;
        public int mShopTabTmp;
        public bool mOrderFix;
        public int mCostume;
        public int mBackground;
        public string mCharacterName;
        public int mIsRePurchase;
        public int mHideGroup;
    }

    public struct ShopObj
    {
        public int mId;
        public int mPurchaseCount;
        public long mDisplayEndtime;
        public long mLastPurchaseTime;
        public long mRefreshTime;
    }

    public struct MagicShopObj
    {
        public int mOpenSlotCount;
        public long mNextRefreshTime;
    }

    public struct MagicShopSlotObj
    {
        public int mIndex;
        public int mType;
        public int mRewardId;
        public int mRewardValue;
        public int mCostType;
        public int mCostPrice;
        public EquipmentObj mEquipObj;
    }

    [Serializable]
    public struct MagicShopUnlockPriceStr
    {
        public int mId;
        public EGAME_GOODS_TYPE mPriceType;
        public int mPriceValue;
    }

    public struct DungeonEnterLimitLogObj
    {
        public int mId;
        public int mLimitCount;
        public int mPurchaseCount;
        public long mResetTime;
    }

    [Serializable]
    public struct InnerHelpStr
    {
        public string mSubTitleDescriptionIDStr;
        public string mSubTitleDescriptionStr;
        public string mDescriptionIDStr;
        public string mDescritionStr;
        public string mAtlasStr;
        public string mSpriteStr;
    }

    [Serializable]
    public struct HelpStr
    {
        public int mID;
        public string mHelpTitleDescriptionID;
        public string mHelpTitleDescription;
        public int mBattle_hide;
        [SerializeField]
        public InnerHelpStr[] mInnerDataArray;
    }

    public struct DungeonGoodsBuyLogObj
    {
        public EGAME_GOODS_TYPE mGoodsType;
        public int mTryCount;
        public long mUpdateTime;
    }

    public enum ECAPTION_STATE : byte
    {
        NONE = 0,
        PLAYING = 1,
        END = 2
    }

    [Serializable]
    public struct Caption
    {
        public string mID;
        public int mSyncStart;
        public int mSyncEnd;
        public EVERICAL_ALIGN mVerticalAlign;
        public EHORIZONTAL_ALIGN mHorizontalAlign;
        public int mSize;
        public string mDescription;
        public ECAPTION_STATE mCaptionState;
        public string mVoiceSoundTableID;
    }

    public struct ContentsDownloadRsc
    {
        public int mId;
        public string mGuide_txt;
        public string mGuide_rsc;
        public string mEng;
        public string mFrn;
        public string mGer;
        public string mZhcn;
        public string mZhtw;
        public string mJpn;
        public string mRus;
        public string mEsp;
        public string mPrt;
        public string mTha;
    }

    [Serializable]
    public struct FriendshipStr
    {
        public int mId;
        public int mValue;
        public int mMailLimitDay;
        public string mMailText;
    }

    [Serializable]
    public struct SelectedGameServer
    {
        public List<GameServerData> mDatas;
    }

    [Serializable]
    public struct GameServerData
    {
        public long mUserID;
        public string mGameServer;
    }

    [Serializable]
    public struct PvpWinningStreak
    {
        public int mId;
        public int mWinning_streak;
        public int mAdd_score;
        public int mKeep_time;
    }

    [Serializable]
    public struct SubTitle
    {
        public int mId;
        public string mDescription;
        public string mVoiceSoundTableID;
    }

    [Serializable]
    public struct TrainingMissionStr
    {
        public int mId;
        public int mGroupId;
        public string mTitle;
        public string mTitleDesc;
        public string mSubTitle;
        public string mSubTitleDesc;
        public string mIconSprite;
        public int mOpenCondition;
        public int mOpenValue;
        public int mConditionMode;
        public int mConditionType;
        public int mConditionValue;
        public int mRewardId;
    }

    public struct TrainingMissionInfo
    {
        public TrainingMissionStr mStr;
        public int mValue;
        public bool mIsComplete;
        public bool mIsGetReward;
    }

    [Serializable]
    public struct QATestReplayEmailStr
    {
        public string mHostStr;
        public int mPort;
        public string mSendEmailAddressStr;
        public string mSendEmailPasswordStr;
        public string mReceiveEmailAddressStr;
    }

    public struct QATestSelectCharacterStr
    {
        public UIToggle mToggle;
        public int mPawnUID;
    }

    public struct ArenaLoginInfo
    {
        public long mUserId;
        public string mServer;
        public ELOGIN_STATE mLoginState;
    }

    public struct CacheFont
    {
        public Font font;
        public UIFont bitmapFont;
        public int size;
        public FontStyle style;
    }

    [Serializable]
    public struct CombinationTableDataStr
    {
        public int mID;
        public int mRangeType;
        public int mCharID;
        public int mBornGradeID;
        public int mRequiredGrade;
        public int mRequiredLevel;
        public int mPrice;
        public int mRewardCharID;
    }

    [Serializable]
    public struct CombinationGradeTableDataStr
    {
        public int mID;
        public int mBornGrade;
        public int mCount;
    }

    public struct CombinationCharacterStr
    {
        public int mID;
        public List<int> mCharIDList;
        public List<int> mRequiredGradeList;
        public List<int> mRequiredLevelList;
        public int mPrice;
        public List<int> mRewardCharIDList;
        public List<int> mCreateRangeList;
    }

    public struct BattleChartStr
    {
        public int mUseSkillCount;
        public int mUseMoveCount;
        public int mJoinCoopCount;
        public int mTotalAttackValue;
        public int mMaxAttackValue;
        public int mTotalDamageValue;
        public int mTotalDefenseDamageValue;
        public float mTotalDefensePercent;
        public int mTotalHealValue;
        public int mTotalGiveHealValue;
        public int mTotalBossShieldDamageValue;
        public int mTotalAssistValue;
    }

    public struct SpecialMissionStr
    {
        public int mId;
        public int mClearValue;
        public string mConditionDescId;
        public string mCondition;
        public string mConditionDescId_1;
        public string mCondition_1;
        public string mIconRes;
        public string mIconRes_1;
        public int mRewardId;
        public int mPackageId;
        public int mSpecialType;
        public int mSpecialDay;
    }

    public struct SpecialMissionLogObj
    {
        public int mId;
        public int mClearValue;
        public int mRewardId;
    }

    public struct GmsNoticeObj
    {
        public long mStartTime;
        public long mEndtime;
        public int mRepeatType;
        public int mPlatform;
        public TCPDefine.CHAT_ACQUIRE_TYPE mNoticeType;
        public string mColor;
        public string mMessage;
        public int mStatus;
    }

    public struct VersionControlStr
    {
        public bool mControlBool;
    }

    public struct FunctionControlStr
    {
        public List<string> mListDevice;
        public List<int> mListControlInt;
        public List<string> mListControlString;
    }

    public struct CollectionEffectTableDataStr
    {
        public int mCharacterStatType;
        public int mStat;
        public int mValue1;
        public int mValue2;
        public int mValue3;
        public int mValue4;
        public int mValue5;
        public List<int> mValueList;
    }

    public struct GmsHotTimeEventObj
    {
        public long mIdx;
        public ChapterType mDungeon_chapter_type;
        public eEVENT_TYPE mEvent_type;
        public DateTime mStart_time;
        public DateTime mEnd_time;

        public enum eEVENT_TYPE
        {
            NONE = 0,
            FREE_STAMINA = 1,
            EXP = 2,
            GOLD = 3,
            EQUIP = 4
        }
    }

    public struct LobbyIconOrder
    {
        public bool mUseTime;
        public long mRemainTime;
        public int mIconType;
        public bool mUsePurchase;

        public enum eLobbyIconOrder
        {
            BTN_WORLDBOSSATTACK = 0,
            BTN_SPECIAL = 1,
            BTN_SPECIAL_LOGIN = 2,
            BTN_EVENTDUNGEON = 3,
            BTN_TRAINING = 4,
            BTN_ARENA = 101,
            BTN_EQUIP = 102,
            BTN_SHOE = 103,
            BTN_GOLD = 104,
            BTN_EXP = 105,
            BTN_EXP_BOOSTER = 106,
            BTN_CHARACTERMISSION = 107,
            BTN_CHALLENGE = 9998,
            BTN_NONE = 9999
        }
    }

    public struct BattleRankStatsObj
    {
        public int mType;
        public int mPrev_score;
        public int mPrev_rank;
        public int mTop_score;
        public int mTop_rank;
        public long mUpdate_time;
    }

    public struct CharCollectionRangeObj
    {
        public int mUserID;
        public int mCharGroupID;
        public List<int> mCollectionRangeList;
    }

    public struct VoiceControl
    {
        public SystemLanguage mLanguage;
        public eSEPARATE_VOICE mSeparate_voice;
        public eDOWNLOAD_VOICE mDownload_voice;
    }

    [Serializable]
    public struct DeviceScreenTableDataStr
    {
        public int mID;
        public string mDeviceNameList;
        public string mControlString;
        public bool mNotch;
    }

    [Serializable]
    public struct ProhibitWordStr
    {
        public string mText;
        public string mLanguage;
    }

    public struct RepeatReward
    {
        public RewardItemObj mRewardItemObj;
        public Action mOnRemove;
        public eSTATE mState;

        public enum eSTATE
        {
            NONE = 0,
            SOLD = 1,
            DISMANTLED = 2
        }
    }

    public struct Pvp_Daily_Reward
    {
        public int mId;
        public int mWin;
        public int mReward1;
        public int mReward2;
    }

    public struct GuildBattleCommonInfo
    {
        public int mSeason_id;
        public int mDay;
        public int mCurrentStep;
        public int mNextStep;
        public long mNextStepRemainSecond;
        public int mGuildGrade;
        public int mGuildWinPoint;
        public int mGuildRank;
        public long mNextWinpointResetTime;
        public int mReserveAutoFlag;
        public int mEntryUsers;
        public int mStoneTicket;
        public int mGodTicket;
        public int mIsEntryGuild;
        public string mMyGuildName;
        public GuildEmblemObj mMyGuildMark;
        public string mLatestRecords;
        public int mClearCharacter;
        public int mInFinish;
    }

    public struct GuildBattleStepReserve
    {
        public int mReserved;
        public int mEntryUsers;
        public int mEntryChanges;
        public BattleResultDaily mBattleResultDaily;
        public BattleResultSeason mBattleResultSeason;
    }

    public struct GuildBattleStepReady
    {
        public int mWinByDefault;
        public int mAdditionalWinPoint;
        public List<GuardStone> GuardStoneList;
    }

    public struct GuardStone
    {
        public int mID;
        public GuardUserInfo mGuardUserInfo;
    }

    public struct GuardUserInfo
    {
        public int mUserID;
        public int mLevel;
        public string mNickName;
        public int mChar_representative_id;
        public int mChar_costume_id;
    }

    public struct GuildBattleStepBattle
    {
        public int mGuildBattleMember;
        public int mWinByDefault;
        public int mAdditionalWinPoint;
        public TopBannerInfo mTopBannerInfo;
        public List<OpponentGuardStone> mOpponentGuardStoneList;
        public List<OpponentGuardStone> mMyGuardStoneList;
    }

    public struct TopBannerInfo
    {
        public long mMyGuildScore;
        public string mOpponentGuildName;
        public long mOpponentGuildScore;
        public GuildEmblemObj mOppenentGuildMark;
    }

    public struct OpponentGuardStone
    {
        public int mID;
        public eGuardStoneState mState;
        public int mCurrentHP;
        public int mMaxHP;
        public BattleRank mClearRank;
        public GuardUserInfo mGuardUserInfo;
    }

    public struct DestroyGuardStone
    {
        public int mID;
        public int mUserID;
    }

    public struct BattleResultDaily
    {
        public int mResult;
        public int mGuildWinPoint;
        public int mGuildScore;
        public int mMyScore;
        public int mBasicWinPoint;
        public int mAdjustedLevel;
        public int mAdjustedWinPoint;
        public int mWinPointGap;
        public int mWinningStreakBonus;
        public List<RewardItemObj> mRewardItemList;
    }

    public struct BattleResultSeason
    {
        public int mGuildGrade;
        public int mOffenseAttempt;
        public int mOffenseSuccess;
        public int mDefenseAttempt;
        public int mDefenseSuccess;
        public int mContributionRank;
        public int mContributionScore;
        public string mContributionPercent;
        public List<RewardItemObj> mSeasonRewardItemList;
        public List<RewardItemObj> mSeasonBonusRewardItemList;
        public List<RewardItemObj> mDailyRewardItemList;
        public List<RewardItemObj> mContributionRewardItemList;
    }

    public struct GuildBattleReserveLineup
    {
        public List<GuildUserObj> mMemberList;
    }

    public struct GuildBattleEntryMember
    {
        public long user_id;
        public int state;
    }

    public struct GuildBattleStart
    {
        public int mStageID;
        public string mDungeonUniqueKey;
    }

    public struct GuildBattleEnd
    {
        public List<RewardItemObj> mRewardItemList;
        public List<RewardItemObj> mAdditionalRewardList;
        public int mDungeonClearRank;
        public int mGuardStoneHPInfo1;
        public int mGuardStoneHPInfo2;
        public long mGuardianAttackScore;
        public long mGuardianTodayAttackScore;
        public long mGuardianTotalAttackScore;
        public long mGuardianGuildTotalAttackScore;
        public int mBlueSword;
        public int mRedSword;
    }

    public struct GuildBattleGuardstoneState
    {
        public long mOpponentUserID;
        public int mState;
    }

    [Serializable]
    public struct GuardianMissionStr
    {
        public int mID;
        public int mSetID;
        public int mGroupID;
        public string mTitle;
        public string mIconRes;
        public int mOpenCondition;
        public int mOpenValue;
        public int mConditionMode;
        public int mConditionType;
        public int mConditionValue;
        public int mRewardID;
        public int mPoint;
        public int mRewardIdToServer;
        public int mProgressValueToServer;
    }

    [Serializable]
    public struct GuardianMissionRewardStr
    {
        public int mID;
        public int mSetID;
        public int mGroupID;
        public string mTitle;
        public string mIconRes;
        public int mRewardID;
        public int mPoint;
    }

    public struct GuardianMissionInfo
    {
        public int mSetID;
        public int mCurrentDay;
        public int mRewardID;
        public int mCurrentPoint;
        public int mRewardPoint;
        public int mMaxPoint;
        public bool mCanReward;
        public long mRemainTime;
        public List<GuardianMissionObj> mMissions;

        public bool DEOAOHDLGNB { get; }
    }

    public struct GuardianMissionObj
    {
        public int mID;
        public int mSetID;
        public int mGroupID;
        public int mConditionValue;
        public int mRewardID;
        public int mPoint;
    }

    public struct itemBoostInfo
    {
        public int mID;
        public int mType;
        public int mHourTime;
        public long mSecTime;
    }

    public struct GuildBattleSlot
    {
        public int mId;
        public int mRange_type;
        public int mSlot;
        public int mFormation_order;
    }

    public struct GuildScoreBonus
    {
        public int mId;
        public int mBonus_value;
    }

    public struct GuildBattleTableDataStr
    {
        public int mOpenDay;
        public int mBattleScale;
        public int mStageBoss;
        public int mStageRook;
        public int mStageBishop;
        public int mStageKing;
        public int mStageKnight;
        public int mStageQueen;
    }

    public struct GuildMatchResultObj
    {
        public int mSeason_id;
        public int mDay;
        public int mOffense_guild_uid;
        public long mOffense_user_id;
        public string mOffense_nickname;
        public int mOffense_gain_guild_coin;
        public List<int> mOffense_char_list;
        public List<int> mOffense_char_level_list;
        public List<int> mOffense_char_costume_list;
        public int mDefense_guild_uid;
        public int mDefense_gain_guild_coin;
        public long mDefense_user_id;
        public List<int> mDefense_char_list;
        public List<int> mDefense_char_level_list;
        public List<int> mDefense_char_costume_list;
        public string mDefense_nickname;
        public BattleRank mClear_rank;
        public long mWinner_user_id;
        public long mInsert_time;
    }

    public struct GuildBattleGuardianMatchResultObj
    {
        public int mSeason_id;
        public int mDay;
        public int mGuild_uid;
        public int mDefense_guild_uid;
        public int mUser_id;
        public string mNickname;
        public List<int> mChar_list;
        public List<int> mChar_level_list;
        public List<int> mChar_costume_list;
        public int mStage_id;
        public int mAttack_score;
        public int mInsert_time;
    }

    [Serializable]
    public struct GuildBattleReward
    {
        public int mId;
        public int mGrade;
        public int mUpper_rank;
        public int mLower_rank;
        public int mReward_1;
        public int mReward_2;
        public int mSlotCoin;
        public int mBossCoin;
        public int mDefenceCoin;
        public int mVictiryCoin;
    }

    [Serializable]
    public struct GuildBattlePvp
    {
        public int mGuildGrade;
        public int mMinGradePercent;
        public int mMaxGradePercent;
        public int mMinusScore;
        public int mBasePoint;
        public List<int> mRevisedPointWinList;
        public List<int> mRevisedPointDefeatList;
        public int mSuccessivePoint;
    }

    public struct IntRect
    {
        public int mMinX;
        public int mMinY;
        public int mMaxX;
        public int mMaxY;
    }

    [Serializable]
    public struct SellChosen
    {
        public List<bool> mChosenDatas;
    }

    public struct MaterialPopupItem
    {
        public UISprite mSpIcon;
        public UILabel mLbName;
        public UILabel mLbMaterialText;
        public UILabel mLbMaterialCount;
    }

    public struct GuildBattleRankingObj
    {
        public int mRank;
        public int mGrade;
        public string mName;
        public int mPoint;
        public int mDelta_grade;
        public GuildEmblemObj mGuildEmblemObj;
    }

    public struct GuildBattleLogObj
    {
        public int mResult;
        public string mOpponent_guild_name;
        public GuildEmblemObj mGuildEmblemObj;
        public int mDelta_point;
        public bool mWin_by_default;
    }

    public struct GuildBattleMyLogObj
    {
        public int mSeason;
        public int mDaily_reward;
        public int mContribution_score;
        public string mContribution_percentage;
        public int mContribution_reward;
        public int mAttack_success_count;
        public int mAttack_fail_count;
        public int mDefend_success_count;
        public int mDefend_fail_count;
        public int mRank;
    }

    public struct GuildBattleMatchUserResultObj
    {
        public int mUser_id;
        public int mLevel;
        public string mNickname;
        public int mRepresentative_id;
        public BattleRank mClear_rank;
    }

    public class LowShadowInfo
    {
        public GameObject mGoBottomShadow;
        public MeshRenderer mBottomShadowMeshRenderer;
        public float mBottomShadowAlpha;
        public Transform mRootBone;

        public void Clear()
        {
            this.mRootBone = null;
            this.mGoBottomShadow = null;
            this.mBottomShadowMeshRenderer = null;
            return;
        }
    }

    public struct ObjectBuffObj
    {
        public int mId;
        public int mLevel;
    }

    public struct UpdateNoticeObj
    {
        public int mId;
        public string mAppVersion;
        public string mPatchVersion;
        public string mDescriptionID;
    }

    public struct WorldBoss
    {
        public int mId;
        public int mOpen_day;
        public string mStart_time;
        public string mEnd_time;
        public int mWorldboss;
        public bool mFever_time;
    }

    public struct WorldBoss_Grade
    {
        public int mWorldboss_grade;
        public string mGrade_desc;
        public int mGrade_score;
        public int mGrade_score_season;
        public int mGrade_reward_once;
        public int mGrade_reward_boss;
        public int mGrade_reward_season;
        public string mGrade_rsc;
    }

    public struct WorldBoss_Rank
    {
        public int mId;
        public int mMin_rank;
        public int mMax_rank;
        public int mMin_rank_percent;
        public int mMax_rank_percent;
        public int mRank_reward_boss;
        public int mRank_reward_season;
        public int mRank_reward_boss_2;
        public int mRank_reward_season_2;
    }

    [Serializable]
    public struct Deck_Info
    {
        public int char_id;
        public int to_damage;
        public int assist;
        public int heal;
        public int level;
        public int costume_id;
    }

    [Serializable]
    public class SpellShaderEffect
    {
        public ESpellTypeForShaderEffect mSpellType;
        public int mSpellTypeValue;
        public ESpellTimingForShaderEffect mTiming;
        public ShaderEffect mShaderEffect;
        public BattleRule.EBATTLE_RULE_STATE mIgnoreBattleRuleState;
    }

    [Serializable]
    public class CustomSpellResourceData
    {
        public ESpellTypeForShaderEffect mSpellType;
        public int mSpellTypeValue;
        public EffectData mOnce;
        public EffectData mKeep;
        public EffectData mDestroy;
        public EffectData mDamage;
    }

    [Serializable]
    public class CustomPawnStateData
    {
        public EBATTLE_PAWN_STATE mPawnState;
        public EBATTLE_PAWN_STATE mPawnState2;
        public float mBattleRuleWaitTime;
    }

    public struct CombinationLevelTableDataStr
    {
        public int mID;
        public int mBornGrade;
        public int mCount;
    }

    public struct DimensionShiftTableDataStr
    {
        public int mID;
        public int mType;
        public int mSlot;
        public List<int> mMaterialCharGroupID;
        public List<int> mBornGrade;
        public List<int> mRequiredGrade;
        public int mRequiredMinLevel;
        public List<int> mRequiredAwaken;
        public List<int> mRequiredTranscendence;
        public List<int> mRequiredLegend;
        public int mPriceType;
        public int mPrice;
        public int mRewardCharListID;
    }

    public struct CombinationCharListTableDataStr
    {
        public int mID;
        public int mCharID;
    }

    public struct BG_SkinStr
    {
        public int mID;
        public string mTitleStr;
        public string mTargetStr;
        public string mDetailStr;
        public string mThumbNailRscStr;
        public string mRscStr;
    }

    public struct EquipmentCostumeTableStr
    {
        public int mID;
        public int mGrade;
        public int mSlot;
        public int mCharGroup;
        public int mMainOptionType;
        public int mMainOptionValue;
        public string mDescTitle;
        public string mDescDetail;
        public string mIcon;
        public int mCharRsc;
        public string mCharIcon;
        public int mReleasePrice;
        public int mSellPrice;
        public string mCharRscStr;
    }

    public struct EquipmentCostumeSkillRscTableStr
    {
        public int mID;
        public List<RscData> mDataList;

        public class RscData
        {
            public int mSkillID;
            public int mSkillRscID;
            public string mSkillIcon;
            public string mSkillRscIDStr;
        }
    }

    public struct EquipmentCostumeStr
    {
        public int mUID;
        public int mTableID;
        public EEQUIPMENT_STAT_TYPE mMainOptionType;
        public int mOwnerCharUID;
        public int mChangeCount;
        public ECOSTUME_VISIBLE_TYPE mVisibleType;
        public bool mLock;
        public long mInsertTime;
    }

    public struct Scenario_SClass_Reward
    {
        public int mId;
        public int mDifficulty;
        public int mCount;
        public int mReward_id;
        public int mReward_value;
    }

    public struct LegendCombinationProbabilityObj
    {
        public int mGroupID;
        public int mType;
        public float mProbability;
        public UI_Dimension_Shift_SelectListSlot_Born.ePERCENT_TYPE mPercentType;
        public string mValue;
        public bool mEvent;
    }

    public struct BackgroundObj
    {
        public int mID;
        public bool mUse;
        public long mInsertTime;
    }

    [Serializable]
    public struct SaveData_RepeatOption
    {
        public List<Count> mCount;
        public bool mEquipDismantle;
        public bool mEquipSell;
        public bool mCharMaxLv;
        public bool mIgnoreDepeat;
        public bool mVibration;
        public bool mUseFriend;

        [Serializable]
        public struct Count
        {
            public ChapterType mChapterType;
            public int mValue;
        }
    }

    [Serializable]
    public struct SaveData_RepeatOption_Equip
    {
        public eREPEAT_EQUIP mState;
        public List<bool> mTypes;
        public List<bool> mGrades;
        public List<bool> mSets;
        public List<bool> mQualities;
        public List<bool> mOptions;
    }

    [Serializable]
    public struct SaveData_MailOption
    {
        public bool mPve;
        public bool mChar;
    }

    public struct DefaultLegendaryListStr
    {
        public int mCharGroup;
        public string mCharIDList;
        public int mInitialValue;
        public int mEventValue;
        public int mEventStartDate;
        public int mEventEndDate;
    }

    public struct ExpeditionObj
    {
        public long mUserID;
        public int mSlotNum;
        public int mStageID;
        public List<int> mCharUIDList;
        public int mBattleCount;
        public int mVictoryProbability;
        public eEXPEDITION_STATE mState;
        public long mStartTime;
        public long mFinishTime;
    }

    public struct DayDungeonMissionObj
    {
        public int mCount;
        public int mReward_id;
        public int mUpdate_time;
    }

    public struct Ultimate_Transcendence
    {
        public int mId;
        public List<int> mAttack_range_id_list;
        public int mLegend_ult_material_1_id;
        public int mLegend_ult_material_1_count;
        public List<int> mLegend_ult_material_2_id_list;
        public int mLegend_ult_material_2_count;
        public int mLegend_ult_gold_price;
        public int mMin_level;
        public int mMax_level;
        public int mBonus_stat;
        public int mChain_skill;
        public string mDesc_1;
        public string mDesc_2;
    }

    public struct Char_Chainskill
    {
        public int mId;
        public List<int> mListChainSkill;
    }

    public struct ChainSkillCheckData
    {
        public int mCharId;
        public CharacterObj mCharObj;
        public CharacterPlacementTableStr mPlacementTable;
    }

    public struct ChainSkillDetail
    {
        public ChainSkillCheckData mCasterCharObj;
        public List<int> mListChainSkill;
        public int mCharGroupId;
        public EFRIEND_FOE_TYPE mFoeType;
    }

    public struct WorldBossAttack
    {
        public int mID;
        public eWORLD_BOSS_ATTACK_DIFFICULTY_TYPE mDifficulty;
        public eWORLD_BOSS_ATTACK_TYPE mWorldBossType;
        public int mAttackStage;
        public int mJoinReward;
        public int mClearRewardBronze;
        public int mClearRewardSilver;
        public int mClearRewardGold;
        public int mLastAttackReward;
        public string mWorldBossIcon;
        public List<int> mClearRewardList;
    }

    public struct RandomBoxTableStr
    {
        public int mID;
        public List<RandomBoxItemInfo> mItemList;
    }

    public struct RandomBoxItemInfo
    {
        public string mTitle;
        public string mDescription;
        public string mCommonRscId;
        public int mCount;
    }

    public struct NoticeReward
    {
        public int mID;
        public EGAME_GOODS_TYPE mType;
        public int mRewardID;
        public int mRewardValue;
        public string mDescription_1;
        public string mDescription_2;
        public string mDescription_3;
    }

    public struct LegendCombinationInfoObj
    {
        public List<int> mAcquiredCharIDList;
        public int mAgainSummonCount;
        public bool mIsBornCombinationing;
    }

    static GameDefine()
    {
        string pSVar2;
        Color CStack_50;
        Color CStack_40;

        CStack_40 = new(1.0f, 1.0f, 1.0f);
        BRIGHTNESS_NORMAL = CStack_40;
        CStack_50 = new(0.5f, 0.5f, 0.5f);
        BRIGHTNESS_HALF = CStack_50;
        RESOURCE_NAME_MISSION_ITEM_EFFECT1 = "Fx/Prefab/Common/e_common_item";
        RESOURCE_NAME_MISSION_ITEM_EFFECT2 = "Fx/Prefab/Common/e_common_itemloot";
        RESOURCE_NAME_BOTTOM_SHADOW = "Fx/Prefab/Common/e_common_shadow";
        RESOURCE_NAME_CAHNGE_AP_PROJECTILE_PLAYER = "Projectile/common_skill_change_ap_player";
        RESOURCE_NAME_CAHNGE_AP_PROJECTILE_ENEMY = "Projectile/common_skill_change_ap_enemy";
        GUILD_EMBLEM_SYMBOL_NUMBER = 10;
        GUILD_EMBLEM_SYMBOL_COLOR_NUMBER = 10;
        GUILD_EMBLEM_FRAME_NUMBER = 10;
        GUILD_EMBLEM_FRAME_COLOR_NUMBER = 10;
        ANIM_EVENT_WP_DISSOLVE_VALUE = "wp_dissolve_value";
        ANIM_EVENT_HACKLE_TILE = "hackle_tile";
        ANIM_EVENT_JUMP_TILE = "jump_tile";
        ANIM_EVENT_JUMP_TILE_1 = "jump_tile1";
        ANIM_EVENT_JUMP_TILE_2 = "jump_tile2";
        MAP_EFFECT_TRANSFORM_NAME = "bg_fx";
        EFFECT_CRITICAL_SCREEN_EFFECT = "Skilldata/ScreenFlashEffect/c_s_critical_screen_effect";
        EFFECT_COMBINATION_SCREEN_EFFECT = "Skilldata/ScreenFlashEffect/c_s_combination_";
        TWEEN_COLOR_TINT = "Direction/Prefab/tween_tintcolor";
        TEXTURE_FREEZE_STATE = "Char/Texture/c_t_ice00";
        pSVar2 = "Fx/Texture/e_t_ice_normal_1";
        TEXTURE_FREEZE_BUMPMAP = "Fx/Texture/e_t_ice_normal_1";
        TEXTURE_STONE_STATE = "Char/Texture/c_t_stone00";
        TEXTURE_STONE_BUMPMAP = pSVar2;
        ADDITIONAL_EFFECT_CAMERA = "Camera/AdditionalEffectCamera";
        TILE_COLOR_GREEN = new(0.04f, 0.47f, 0.0f, 0.71f);
        TILE_COLOR_BLACK = new(0, 0, 0, 0.5f);
        TILE_COLOR_RED = new(1.0f, 0f, 0f, 1.0f);
        TILE_COLOR_BLUE = new(0, 0.2f, 1.0f, 1.0f);
        TILE_COLOR_ORANGE = new(0.96f, 0.31f, 0, 0.8f);
        TILE_COLOR_SKY_BLUE = new(0, 0.49f, 1.0f, 0.75f);
        return;
    }
}
