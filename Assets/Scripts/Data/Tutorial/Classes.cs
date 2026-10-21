using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using static GameDefine;
using static MediaPlayerCtrl;
using static UIManager;
using static UPSceneManager;

namespace Tutorial
{
    public class Classes
    {
        public class TuAction
        {
            protected object LNENGBAHBKI;

            public virtual void Execute() { }

            public string[] ParseValueToStringArray(int IKNPJEDDCOB)
            {
                string pSVar1;
                char[] separator;
                string[] pSVar3;
                object value;
                int iStack_24;

                value = this.LNENGBAHBKI;
                pSVar1 = Convert.ToString(value);
                separator = new char[1];
                separator[0] = ';';
                pSVar3 = pSVar1.Split(separator);
                if ((pSVar3.Length) != (IKNPJEDDCOB))
                {
                    iStack_24 = IKNPJEDDCOB;
                    pSVar1 = UtilityClass.StrFormat("condition value wrong! origin-text({0}) / express-count({1})", pSVar1, iStack_24.ToString());
                    LogClass.DebugLogWarning(pSVar1, null);
                    pSVar3 = null;
                }
                return pSVar3;
            }

            public bool IsBattleInGame()
            {
                SceneType UVar1;
                UPSceneManager this_00;

                this_00 = UPSceneManager.Instance;
                UVar1 = this_00.CurrentSceneType;
                return (UVar1) == (UPSceneManager.SceneType.Battle);
            }
        }

        public class TuCondition
        {
            protected object LNENGBAHBKI;

            public virtual bool IsMatch() => true;

            public bool IsBattleInGame()
            {
                SceneType UVar1;
                UPSceneManager this_00;

                this_00 = UPSceneManager.Instance;
                UVar1 = this_00.CurrentSceneType;
                return (UVar1) == (UPSceneManager.SceneType.Battle);
            }

            public string[] ParseValueToStringArray(int IKNPJEDDCOB)
            {
                string pSVar1;
                char[] separator;
                string[] pSVar3;
                object value;
                int iStack_24;

                value = this.LNENGBAHBKI;
                pSVar1 = Convert.ToString(value);
                separator = new char[1];
                separator[0] = ';';
                pSVar3 = pSVar1.Split(separator);
                if ((IKNPJEDDCOB) != (-(1)))
                {
                    if ((pSVar3.Length) != (IKNPJEDDCOB))
                    {
                        iStack_24 = IKNPJEDDCOB;
                        pSVar1 = UtilityClass.StrFormat("condition value wrong! origin-text({0}) / express-count({1})", pSVar1, iStack_24.ToString());
                        LogClass.DebugLogWarning(pSVar1, null);
                        pSVar3 = null;
                    }
                }
                return pSVar3;
            }

            public bool IsValueZeroOrEmpty()
            {
                bool bVar1;
                string value;

                value = this.LNENGBAHBKI as string;
                bVar1 = string.IsNullOrEmpty(value);
                return bVar1;
            }
        }

        public class ConditionCreator
        {
            public static TuCondition Create(string LIAADGEJKJJ, object LNENGBAHBKI)
            {
                TuCondition result = null;

                var pSVar3 = LIAADGEJKJJ.ToLower();
                if (System.Enum.TryParse<Tutorial.Enum.Condtion>(pSVar3, false, out var pEVar4))
                {
                    switch(pEVar4)
                    {
                        case Enum.Condtion.title_scene:
                            result = new TuCondition_TitleScene(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.battle_scene_value:
                            result = new TuCondition_BattleScene_Value(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.lobby_scene:
                            result = new TuCondition_LobbyScene(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.guild_lobby_scene:
                            result = new TuCondition_GuildLobbyScene(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.login_success:
                            result = new TuCondition_Login_Successed(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.battle_start:
                            result = new TuCondition_Battle_Start(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.battle_result_value:
                            result = new TuCondition_Battle_Result_Value(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_reward_value:
                            result = new TuCondition_UI_Open_Reward_Value(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_enchant_value:
                            result = new TuCondition_UI_Open_Enchant_Value(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.return_my_turn:
                            result = new TuCondition_Return_My_Turn(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_summon:
                            result = new TuCondition_UI_Open_Summon(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.summon_success:
                            result = new TuCondition_Summon_Success(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_stageselect:
                            result = new TuCondition_UI_Open_Stage_Select(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_battleready:
                            result = new TuCondition_UI_Open_Battle_Ready(LNENGBAHBKI);
                            break;
                        //case Enum.Condtion.ui_open_guild_battleready_value:
                        //    result = new TuCondition_UI_Open_Guild_Battle_Ready_Value(LNENGBAHBKI);
                        //    break;
                        case Enum.Condtion.ui_open_guildwar_battle_ready_value:
                            result = new TuCondition_UI_Open_Guildwar_Battle_Ready_Value(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_equipment:
                            result = new TuCondition_UI_Open_Equipment(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.chapter_id_value:
                            result = new TuCondition_Chapter_Id_Value(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.stage_id_value:
                            result = new TuCondition_Stage_Id_Value(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.after_stage_value:
                            result = new TuCondition_After_Stage_Value(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.move_anim_end:
                            result = new TuCondition_Move_Anim_End(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_guardian:
                            result = new TuCondition_UI_Open_Guardian(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_equipment_enchant:
                            result = new TuCondition_UI_Open_Equipment_Enchant(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_guardian_enchant:
                            result = new TuCondition_UI_Open_Guardian_Enchant(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_guardian_enchant_list:
                            result = new TuCondition_UI_Open_Guardian_Enchant_List(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_guardian_evolution:
                            result = new TuCondition_UI_Open_Guardian_Evolution(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_guardian_awaken:
                            result = new TuCondition_UI_Open_Guardian_Awaken(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_challenge_value:
                            result = new TuCondition_UI_Open_Challenge_Value(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.round_start_value:
                            result = new TuCondition_Round_Start_Value(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.char_damaged:
                            result = new TuCondition_Char_Damaged(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.char_arrive_value:
                            result = new TuCondition_Char_Arrive_Value(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.char_coopattack:
                            result = new TuCondition_Char_Coopattack(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.char_kill:
                            result = new TuCondition_Char_Kill(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.return_enemy_turn:
                            result = new TuCondition_Return_Enemy_Turn(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.enemy_alone:
                            result = new TuCondition_Enemy_Alone(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.char_boss:
                            result = new TuCondition_Char_Boss(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.char_injured_value:
                            result = new TuCondition_Char_Injured_Value(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.have_leader_char:
                            result = new TuCondition_Have_Leader_Char(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.active_leaderskill:
                            result = new TuCondition_Active_Leaderskill(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.end_powerup:
                            result = new TuCondition_End_Powerup(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.end_evolution:
                            result = new TuCondition_End_Evolution(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_guardian_transcend:
                            result = new TuCondition_UI_Open_Guardian_Transcend(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ready_transcend:
                            result = new TuCondition_Ready_Transcend(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.end_relics_open_event:
                            result = new TuCondition_End_Relics_Open_Event(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.lobby_page_value:
                            result = new TuCondition_Lobby_Page_Value(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.is_clear_tutorial_id_value:
                            result = new TuCondition_Is_Clear_Tutorial_Id_Value(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.is_auto_active_value:
                            result = new TuCondition_Is_Auto_Active_Value(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_achevement:
                            result = new TuCondition_UI_Open_Achevement(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_quest:
                            result = new TuCondition_UI_Open_Quest(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_training_mission:
                            result = new TuCondition_UI_Open_Training_Mission(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_combination:
                            result = new TuCondition_UI_Open_Combination(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_nexus_popup:
                            result = new TuCondition_UI_Open_Nexus_Popup(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_menu:
                            result = new TuCondition_UI_Open_Menu(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_book:
                            result = new TuCondition_UI_Open_Book(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_book_info_popup:
                            result = new TuCondition_UI_Open_Book_Info_Popup(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.is_clear_stage_id_value:
                            result = new TuCondition_Is_Clear_Stage_ID_Value(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.is_join_guild:
                            result = new TuCondition_Is_Join_Guild(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_guild_reservation_ready:
                            result = new TuCondition_UI_Open_Guild_Reservation_Ready(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_close_guildwar_season_fin:
                            result = new TuCondition_UI_Close_Guildwar_Season_Fin(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_guildwar_defense:
                            result = new TuCondition_UI_Open_Guildwar_Defense(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_guildwar_offense:
                            result = new TuCondition_UI_Open_Guildwar_Offense(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.is_target_stage_in_battle_value:
                            result = new TuCondition_Is_Target_Stage_In_Battle_Value(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_main:
                            result = new TuCondition_Ui_Open_Main(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_open_sub:
                            result = new TuCondition_Ui_Open_Sub(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_not_open_sub:
                            result = new TuCondition_Ui_NotOpen_Sub(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.is_open_contents:
                            result = new TuCondition_Is_Open_Contents(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.is_active_object:
                            result = new TuCondition_Is_Active_Object(LNENGBAHBKI);
                            break;
                        case Enum.Condtion.ui_tab_type:
                            result = new TuCondition_UI_TabType(LNENGBAHBKI);
                            break;
                        default:
                            LogClass.DebugLogWarning("Invalid condition type for TuCondition", null);
                            break;
                    }
                } else
                {
                    if (!string.IsNullOrEmpty(pSVar3))
                    {
                        LogClass.DebugLogWarning($"Couldn't parse {pSVar3} to TuCondition type", null);
                    }
                }
                return result;
            }

            class TuCondition_TitleScene : TuCondition
            {
                public TuCondition_TitleScene(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    SceneType UVar1;
                    UPSceneManager this_00;

                    this_00 = UPSceneManager.Instance;
                    UVar1 = this_00.CurrentSceneType;
                    return (UVar1) == (UPSceneManager.SceneType.Title);
                }
            }
            class TuCondition_BattleScene_Value : TuCondition
            {
                public TuCondition_BattleScene_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    int iVar2;
                    string value;
                    GameInfo this_00;
                    object pOVar3;
                    StageStr GStack_128;

                    bVar1 = IsBattleInGame();
                    if (bVar1)
                    {
                        pOVar3 = this.LNENGBAHBKI;
                        value = pOVar3.ToString();
                        bVar1 = string.IsNullOrEmpty(value);
                        if (!(bVar1))
                        {
                            pOVar3 = this.LNENGBAHBKI;
                            iVar2 = Convert.ToInt32(pOVar3);
                            if ((iVar2) != (0))
                            {
                                this_00 = GameInfo.Instance;
                                if ((this_00) != (null))
                                {
                                    GStack_128 = this_00.CurrentStage;
                                    return (GStack_128.mID) == (iVar2);
                                }
                            }
                        }
                        bVar1 = true;
                    }
                    else
                    {
                        bVar1 = false;
                    }
                    return bVar1;
                }
            }
            class TuCondition_Is_Target_Stage_In_Battle_Value : TuCondition
            {
                public TuCondition_Is_Target_Stage_In_Battle_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    int iVar2;
                    string[] pSVar3;
                    GameInfo pGVar5;
                    string strB;
                    TableManager this_00;
                    uint uVar7;
                    string this_01;
                    StageStr GStack_240;
                    StageStr auStack_148;

                    bVar1 = IsBattleInGame();
                    pSVar3 = null;
                    if (bVar1)
                    {
                        bVar1 = this.IsValueZeroOrEmpty();
                        if (!(bVar1))
                        {
                            pSVar3 = this.ParseValueToStringArray(-(1));
                            if ((pSVar3) == (null))
                            {
                                return false;
                            }
                            var iVar6 = pSVar3.Length;
                            if ((0) < (iVar6))
                            {
                                uVar7 = 0;
                                do
                                {
                                    this_01 = pSVar3[uVar7];
                                    pGVar5 = GameInfo.Instance;
                                    GStack_240 = pGVar5.CurrentStage;
                                    auStack_148 = GStack_240;
                                    strB = auStack_148.mID.ToString();
                                    iVar2 = this_01.CompareTo(strB);
                                    if ((iVar2) == (0))
                                    {
                                        this_00 = TableManager.Instance;
                                        bVar1 = this_00.IsBlockedFunctionControl("9001");
                                        if (bVar1)
                                        {
                                            pGVar5 = GameInfo.Instance;
                                            GStack_240 = pGVar5.CurrentStage;
                                            if ((GStack_240.mID) == (0x1f4a))
                                            {
                                                break;
                                            }
                                            pGVar5 = GameInfo.Instance;
                                            GStack_240 = pGVar5.CurrentStage;
                                            if ((GStack_240.mID) == (0x1f54))
                                            {
                                                break;
                                            }
                                            pGVar5 = GameInfo.Instance;
                                            GStack_240 = pGVar5.CurrentStage;
                                            if ((GStack_240.mID) == (0x1f5e))
                                            {
                                                break;
                                            }
                                            pGVar5 = GameInfo.Instance;
                                            GStack_240 = pGVar5.CurrentStage;
                                            if ((GStack_240.mID) == (0x1f68))
                                            {
                                                break;
                                            }
                                            pGVar5 = GameInfo.Instance;
                                            GStack_240 = pGVar5.CurrentStage;
                                            if ((GStack_240.mID) == (0x1f72))
                                            {
                                                break;
                                            }
                                        }
                                        return true;
                                    }
                                    iVar6 = pSVar3.Length;
                                    uVar7 = (uVar7) + (1);
                                } while ((uVar7) < (iVar6));
                            }
                        }
                        return false;
                    }
                    return false;
                }
            }
            class TuCondition_LobbyScene : TuCondition
            {
                public TuCondition_LobbyScene(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    SceneType UVar1;
                    UPSceneManager this_00;

                    this_00 = UPSceneManager.Instance;
                    UVar1 = this_00.CurrentSceneType;
                    return (UVar1) == (UPSceneManager.SceneType.Lobby);
                }
            }
            class TuCondition_GuildLobbyScene : TuCondition
            {
                public TuCondition_GuildLobbyScene(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar2;
                    UIManager this_00;
                    BaseMainUI x;
                    GameObject this_01;

                    this_00 = UIManager.Instance;
                    x = this_00.GetCurrentMainUI() as UI_Guild_Battle;
                    bVar2 = x != null;
                    if (!(bVar2))
                    {
                        return false;
                    }
                    this_01 = x.gameObject;
                    if ((this_01) != (null))
                    {
                        bVar2 = this_01.activeSelf;
                        return bVar2;
                    }
                    return false;
                }
            }
            class TuCondition_Login_Successed : TuCondition
            {
                public TuCondition_Login_Successed(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    SceneType UVar2;
                    UPSceneManager this_00;

                    this_00 = UPSceneManager.Instance;
                    UVar2 = this_00.CurrentSceneType;
                    if ((UVar2) == (UPSceneManager.SceneType.Title))
                    {
                        bVar1 = (Flag._JEPAPJDNPFN_k__BackingField) != (false);
                    }
                    else
                    {
                        bVar1 = false;
                    }
                    return bVar1;
                }
            }
            class TuCondition_Battle_Start : TuCondition
            {
                public TuCondition_Battle_Start(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    bVar1 = this.IsBattleInGame();
                    if (bVar1)
                    {
                        bVar1 = (Flag._BKAPCNDHCLF_k__BackingField) != (false);
                    }
                    else
                    {
                        bVar1 = false;
                    }
                    return bVar1;
                }
            }
            class TuCondition_Battle_Result_Value : TuCondition
            {
                public TuCondition_Battle_Result_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    int iVar2;
                    string this_00;
                    UIManager this_01;
                    BaseSubUI x;
                    object value;
                    EBATTLE_RESULT_TYPE iVar3;

                    bVar1 = IsBattleInGame();
                    if (bVar1)
                    {
                        value = this.LNENGBAHBKI;
                        this_00 = Convert.ToString(value);
                        iVar2 = this_00.CompareTo("win");
                        if ((iVar2) == (0))
                        {
                            iVar3 = EBATTLE_RESULT_TYPE.SUCCESS;
                        }
                        else
                        {
                            iVar2 = this_00.CompareTo("lose");
                            if ((iVar2) != (0))
                            {
                                return false;
                            }
                            iVar3 = EBATTLE_RESULT_TYPE.FAIL;
                        }
                        this_01 = UIManager.Instance;
                        x = this_01.GetSubUI(UIManager.eSUB_UI.UI_Popup_Reward);
                        if ((Flag._OHCDLDJMDFL_k__BackingField) == iVar3)
                        {
                            bVar1 = x == null;
                            return bVar1;
                        }
                    }
                    return false;
                }
            }
            class TuCondition_UI_Open_Reward_Value : TuCondition
            {
                public TuCondition_UI_Open_Reward_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    int iVar1;
                    string this_00;
                    object value;

                    value = this.LNENGBAHBKI;
                    this_00 = Convert.ToString(value);
                    iVar1 = this_00.CompareTo("open");
                    return ((iVar1) != (0)) != ((Flag._BGIEKKHOBEF_k__BackingField) != (false));
                }
            }
            class TuCondition_UI_Open_Enchant_Value : TuCondition
            {
                public TuCondition_UI_Open_Enchant_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    ushort uVar1;
                    bool bVar2;
                    int iVar3;
                    string this_00;
                    UIManager this_01;
                    BaseSubUI x;
                    GameObject this_02;
                    object value;

                    value = this.LNENGBAHBKI;
                    this_00 = Convert.ToString(value);
                    iVar3 = this_00.CompareTo("open");
                    this_01 = UIManager.Instance;
                    x = this_01.GetSubUI(UIManager.eSUB_UI.UI_Char_Enchant);
                    if ((iVar3) != (0))
                    {
                        bVar2 = x == null;
                        return bVar2;
                    }
                    bVar2 = x != null;
                    if (bVar2)
                    {
                        this_02 = x.gameObject;
                        bVar2 = this_02.activeSelf;
                        return bVar2;
                    }
                    return false;
                }
            }
            class TuCondition_Return_My_Turn : TuCondition
            {
                public TuCondition_Return_My_Turn(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    bVar1 = this.IsBattleInGame();
                    if (bVar1)
                    {
                        bVar1 = (Flag._LEHCAACJOFG_k__BackingField) != (false);
                    }
                    else
                    {
                        bVar1 = false;
                    }
                    return bVar1;
                }
            }
            class TuCondition_UI_Open_Summon : TuCondition
            {
                public TuCondition_UI_Open_Summon(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar2;
                    UIManager this_00;
                    BaseMainUI x;
                    GameObject this_01;

                    this_00 = UIManager.Instance;
                    x = this_00.GetCurrentMainUI() as UI_Summon;
                    bVar2 = x != null;
                    if (!(bVar2))
                    {
                        return false;
                    }
                    this_01 = x.gameObject;
                    if ((this_01) != (null))
                    {
                        bVar2 = this_01.activeSelf;
                        return bVar2;
                    }
                    return false;
                }
            }
            class TuCondition_Summon_Success : TuCondition
            {
                public TuCondition_Summon_Success(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    return Flag._HGLBDMNPKPO_k__BackingField;
                }
            }
            class TuCondition_UI_Open_Stage_Select : TuCondition
            {
                public TuCondition_UI_Open_Stage_Select(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar2;
                    UIManager this_00;
                    UI_WorldMap x;
                    GameObject this_01;

                    this_00 = UIManager.Instance;
                    x = this_00.GetCurrentMainUI() as UI_WorldMap;
                    bVar2 = x != null;
                    if (!(bVar2))
                    {
                        return false;
                    }
                    this_01 = x.gameObject;
                    if ((this_01) != (null))
                    {
                        bVar2 = this_01.activeSelf;
                        return bVar2;
                    }
                    return false;
                }
            }
            class TuCondition_UI_Open_Battle_Ready : TuCondition
            {
                public TuCondition_UI_Open_Battle_Ready(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    UIManager this_00;
                    BaseSubUI x;
                    GameObject this_01;

                    this_00 = UIManager.Instance;
                    x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Ready) as UI_Ready;
                    bVar1 = x != null;
                    if (!(bVar1))
                    {
                        return false;
                    }
                    this_01 = x.gameObject;
                    bVar1 = this_01.activeSelf;
                    return bVar1;
                }
            }
            class TuCondition_UI_Open_Guildwar_Battle_Ready_Value : TuCondition
            {
                public TuCondition_UI_Open_Guildwar_Battle_Ready_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    throw new NotImplementedException();
                }
            }
            class TuCondition_UI_Open_Equipment : TuCondition
            {
                public TuCondition_UI_Open_Equipment(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    UIManager this_00;
                    BaseSubUI x;
                    GameObject this_01;

                    this_00 = UIManager.Instance;
                    x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip);
                    bVar1 = x != null;
                    if (!(bVar1))
                    {
                        return false;
                    }
                    this_01 = x.gameObject;
                    bVar1 = this_01.activeSelf;
                    return bVar1;
                }
            }
            class TuCondition_Chapter_Id_Value : TuCondition
            {
                public TuCondition_Chapter_Id_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    int iVar1;
                    GameInfo this_00;
                    object value;
                    ChapterStr GStack_a8;

                    value = this.LNENGBAHBKI;
                    iVar1 = Convert.ToInt32(value);
                    this_00 = GameInfo.Instance;
                    GStack_a8 = this_00.CurrentChapter;
                    return (GStack_a8.mID) == (iVar1);
                }
            }
            class TuCondition_Stage_Id_Value : TuCondition
            {
                public TuCondition_Stage_Id_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    int iVar1;
                    GameInfo this_00;
                    object value;
                    StageStr GStack_128;

                    value = this.LNENGBAHBKI;
                    iVar1 = Convert.ToInt32(value);
                    this_00 = GameInfo.Instance;
                    GStack_128 = this_00.CurrentStage;
                    return (GStack_128.mID) == (iVar1);
                }
            }
            class TuCondition_After_Stage_Value : TuCondition
            {
                public TuCondition_After_Stage_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    int iVar1;
                    GameInfo this_00;
                    object value;
                    StageStr GStack_128;

                    value = this.LNENGBAHBKI;
                    iVar1 = Convert.ToInt32(value);
                    this_00 = GameInfo.Instance;
                    GStack_128 = this_00.CurrentStage;
                    return (iVar1) <= (GStack_128.mID);
                }
            }
            class TuCondition_Move_Anim_End : TuCondition
            {
                public TuCondition_Move_Anim_End(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    bVar1 = this.IsBattleInGame();
                    if (bVar1)
                    {
                        bVar1 = (Flag._AFGDBEOOIAF_k__BackingField) != (false);
                    }
                    else
                    {
                        bVar1 = false;
                    }
                    return bVar1;
                }
            }
            class TuCondition_UI_Open_Guardian : TuCondition
            {
                public TuCondition_UI_Open_Guardian(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    UIManager this_00;
                    BaseSubUI x;
                    GameObject this_01;

                    this_00 = UIManager.Instance;
                    x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Info);
                    bVar1 = x != null;
                    if (!(bVar1))
                    {
                        return false;
                    }
                    this_01 = x.gameObject;
                    bVar1 = this_01.activeSelf;
                    return bVar1;
                }
            }
            class TuCondition_UI_Open_Equipment_Enchant : TuCondition
            {
                public TuCondition_UI_Open_Equipment_Enchant(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    UIManager this_00;
                    BaseSubUI x;
                    GameObject this_01;

                    this_00 = UIManager.Instance;
                    x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip_Enchant);
                    bVar1 = x != null;
                    if (!(bVar1))
                    {
                        return false;
                    }
                    this_01 = x.gameObject;
                    bVar1 = this_01.activeSelf;
                    return bVar1;
                }
            }
            class TuCondition_UI_Open_Guardian_Enchant : TuCondition
            {
                public TuCondition_UI_Open_Guardian_Enchant(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar2;
                    UI_Char_Grow.eSTATE UVar3;
                    UIManager pUVar4;
                    UI_Char_Grow this_00;

                    pUVar4 = UIManager.Instance;
                    this_00 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Char_Grow) as UI_Char_Grow;
                    bVar2 = this_00 == null;
                    if (!(bVar2))
                    {
                        UVar3 = this_00.mCurState;
                        if ((UVar3) == (UI_Char_Grow.eSTATE.ENCHANT))
                        {
                            pUVar4 = UIManager.Instance;
                            if ((pUVar4) != (null))
                            {
                                bVar2 = pUVar4.IsExistSubUI(UIManager.eSUB_UI.UI_Char_Levelup);
                                return !(bVar2);
                            }
                        }
                    }
                    return false;
                }
            }
            class TuCondition_UI_Open_Guardian_Enchant_List : TuCondition
            {
                public TuCondition_UI_Open_Guardian_Enchant_List(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar2;
                    UIManager this_00;
                    BaseSubUI x;
                    GameObject this_01;

                    this_00 = UIManager.Instance;
                    x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Enchant_List_Char) as UI_Char_Enchant_List_Char;
                    bVar2 = x != null;
                    if (!(bVar2))
                    {
                        return false;
                    }
                    this_01 = x.gameObject;
                    if ((this_01) != (null))
                    {
                        bVar2 = this_01.activeSelf;
                        return bVar2;
                    }
                    return false;
                }
            }
            class TuCondition_UI_Open_Guardian_Evolution : TuCondition
            {
                public TuCondition_UI_Open_Guardian_Evolution(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1 = false;
                    bool bVar2;
                    UI_Char_Grow.eSTATE UVar3;
                    UIManager this_00;
                    UI_Char_Grow this_01;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Grow) as UI_Char_Grow;
                    bVar2 = this_01 == null;
                    if (bVar2)
                    {
                        bVar1 = false;
                    }
                    else
                    {
                        UVar3 = this_01.mCurState;
                        if ((UVar3) != (UI_Char_Grow.eSTATE.EVOLUTION))
                        {
                            UVar3 = this_01.mCurState;
                            bVar1 = (UVar3) == (UI_Char_Grow.eSTATE.EVOLUTION_COMPLETE);
                        } else
                        {
                            bVar1 = true;
                        }
                    }
                    return bVar1;
                }
            }
            class TuCondition_UI_Open_Guardian_Awaken : TuCondition
            {
                public TuCondition_UI_Open_Guardian_Awaken(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    byte bVar1;
                    bool bVar2;
                    UI_Char_Grow.eSTATE UVar3;
                    UIManager this_00;
                    UI_Char_Grow this_01;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Grow) as UI_Char_Grow;
                    bVar2 = this_01 == null;
                    if (bVar2)
                    {
                        bVar2 = false;
                    }
                    else
                    {
                        UVar3 = this_01.mCurState;
                        if ((UVar3) == (UI_Char_Grow.eSTATE.AWAKEN))
                        {
                            bVar2 = true;
                        }
                        else
                        {
                            UVar3 = this_01.mCurState;
                            bVar2 = (UVar3) == (UI_Char_Grow.eSTATE.AWAKEN_COMPLETE);
                        }
                    }
                    return bVar2;
                }
            }
            class TuCondition_UI_Open_Challenge_Value : TuCondition
            {
                public TuCondition_UI_Open_Challenge_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    int iVar1;
                    object value;

                    value = this.LNENGBAHBKI;
                    iVar1 = Convert.ToInt32(value);
                    return ((int)Flag._JHIMBBJNAKN_k__BackingField) == (iVar1);
                }
            }
            class TuCondition_Round_Start_Value : TuCondition
            {
                public TuCondition_Round_Start_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    int iVar2;
                    int iVar3;
                    Stage this_00;
                    object value;

                    bVar1 = IsBattleInGame();
                    if (bVar1)
                    {
                        value = this.LNENGBAHBKI;
                        iVar2 = Convert.ToInt32(value);
                        this_00 = Stage.Instance;
                        iVar3 = this_00.CurrentRoundIndex;
                        bVar1 = ((iVar3) + (1)) == (iVar2);
                    }
                    else
                    {
                        bVar1 = false;
                    }
                    return bVar1;
                }
            }
            class TuCondition_Char_Damaged : TuCondition
            {
                public TuCondition_Char_Damaged(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    bVar1 = this.IsBattleInGame();
                    if (bVar1)
                    {
                        bVar1 = (Flag._GDFILIPCOFJ_k__BackingField) != (false);
                    }
                    else
                    {
                        bVar1 = false;
                    }
                    return bVar1;
                }
            }
            class TuCondition_Char_Arrive_Value : TuCondition
            {
                public TuCondition_Char_Arrive_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    int iVar2;
                    int iVar3;
                    int iVar4;
                    string[] pSVar5;
                    BattleRule this_00;
                    List<int> this_01;
                    BattlePartyManager this_02;
                    BattlePawn this_03;
                    int index;
                    Vector2 VVar8;
                    bool result = false;

                    bVar1 = IsBattleInGame();
                    if (bVar1)
                    {
                        pSVar5 = this.ParseValueToStringArray(2);
                        if ((pSVar5) != (null))
                        {
                            iVar2 = int.Parse(pSVar5[0]);
                            iVar3 = int.Parse(pSVar5[1]);
                            this_00 = BattleRule.Instance;
                            this_01 = this_00.GetTutorialUserPartyDidActionPawnUIDList();
                            index = 0;
                            do
                            {
                                iVar4 = this_01.Count;
                                if ((iVar4) <= (index))
                                {
                                    return false;
                                }
                                this_02 = BattlePartyManager.Instance;
                                iVar4 = this_01[index];
                                this_03 = this_02.GetPawnByUID(iVar4, false);
                                VVar8 = this_03.GetStandTile();
                                index = (index) + (1);
                            } while (((VVar8.x) != (iVar2)) || ((VVar8.y) != (iVar3)));
                            result = true;
                        }
                    }
                    else
                    {
                        result = false;
                    }
                    return result;
                }
            }
            class TuCondition_Char_Coopattack : TuCondition
            {
                public TuCondition_Char_Coopattack(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    bVar1 = this.IsBattleInGame();
                    if (bVar1)
                    {
                        bVar1 = (Flag._CIBKHPKMKJI_k__BackingField) != (false);
                    }
                    else
                    {
                        bVar1 = false;
                    }
                    return bVar1;
                }
            }
            class TuCondition_Char_Kill : TuCondition
            {
                public TuCondition_Char_Kill(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    bVar1 = this.IsBattleInGame();
                    if (bVar1)
                    {
                        bVar1 = (Flag._ONHJBFHPGBH_k__BackingField) != (false);
                    }
                    else
                    {
                        bVar1 = false;
                    }
                    return bVar1;
                }
            }
            class TuCondition_Return_Enemy_Turn : TuCondition
            {
                public TuCondition_Return_Enemy_Turn(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    bVar1 = this.IsBattleInGame();
                    if (bVar1)
                    {
                        bVar1 = (Flag._KJEEILMGLGL_k__BackingField) != (false);
                    }
                    else
                    {
                        bVar1 = false;
                    }
                    return bVar1;
                }
            }
            class TuCondition_Enemy_Alone : TuCondition
            {
                public TuCondition_Enemy_Alone(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    int iVar2;
                    BattlePartyManager this_00;
                    BattleParty this_01;

                    bVar1 = IsBattleInGame();
                    if (bVar1)
                    {
                        this_00 = BattlePartyManager.Instance;
                        this_01 = this_00.GetEnemyParty();
                        if ((Flag._KJEEILMGLGL_k__BackingField) != (false))
                        {
                            if ((this_01) != (null))
                            {
                                iVar2 = this_01.GetMemberCount(false, false);
                                return (iVar2) == (1);
                            }
                        }
                    }
                    return false;
                }
            }
            class TuCondition_Char_Boss : TuCondition
            {
                public TuCondition_Char_Boss(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    BattleRule this_00;

                    bVar1 = IsBattleInGame();
                    if (bVar1)
                    {
                        if ((Flag._LEHCAACJOFG_k__BackingField) != (false))
                        {
                            this_00 = BattleRule.Instance;
                            bVar1 = this_00.IsExistBossInUserPartyForTutorial();
                            return bVar1;
                        }
                    }
                    return false;
                }
            }
            class TuCondition_Char_Injured_Value : TuCondition
            {
                public TuCondition_Char_Injured_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    int JGFEFMGJIAI;
                    BattleRule this_00;
                    object value;

                    bVar1 = IsBattleInGame();
                    if (bVar1)
                    {
                        value = this.LNENGBAHBKI;
                        JGFEFMGJIAI = Convert.ToInt32(value);
                        if ((Flag._LEHCAACJOFG_k__BackingField) != (false))
                        {
                            this_00 = BattleRule.Instance;
                            bVar1 = this_00.IsMinHPMemberInUserPartyForTutorial(JGFEFMGJIAI);
                            return bVar1;
                        }
                    }
                    return false;
                }
            }
            class TuCondition_Have_Leader_Char : TuCondition
            {
                public TuCondition_Have_Leader_Char(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    return false;
                }
            }
            class TuCondition_Active_Leaderskill : TuCondition
            {
                public TuCondition_Active_Leaderskill(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    return Flag._AENGGCBGEOD_k__BackingField;
                }
            }
            class TuCondition_End_Powerup : TuCondition
            {
                public TuCondition_End_Powerup(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    return Flag._KOICNFONOCC_k__BackingField;
                }
            }
            class TuCondition_End_Evolution : TuCondition
            {
                public TuCondition_End_Evolution(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    UIManager this_00;
                    BaseSubUI x;
                    GameObject this_01;
                    bool bVar2;

                    this_00 = UIManager.Instance;
                    x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Popup_Reward);
                    bVar2 = Flag._MGGKGBMBEBJ_k__BackingField;
                    if ((bVar2) != (false))
                    {
                        bVar1 = x != null;
                        if (bVar1)
                        {
                            this_01 = x.gameObject;
                            bVar1 = this_01.activeSelf;
                            bVar2 = !(bVar1);
                        }
                        else
                        {
                            bVar2 = true;
                        }
                    }
                    return bVar2;
                }
            }
            class TuCondition_UI_Open_Guardian_Transcend : TuCondition
            {
                public TuCondition_UI_Open_Guardian_Transcend(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    byte bVar1;
                    bool bVar2;
                    UI_Char_Grow.eSTATE UVar3;
                    UIManager this_00;
                    UI_Char_Grow this_01;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Grow) as UI_Char_Grow;
                    bVar2 = this_01 == null;
                    if (bVar2)
                    {
                        bVar2 = false;
                    }
                    else
                    {
                        UVar3 = this_01.mCurState;
                        if ((UVar3) == (UI_Char_Grow.eSTATE.TRANS))
                        {
                            bVar2 = true;
                        }
                        else
                        {
                            UVar3 = this_01.mCurState;
                            bVar2 = (UVar3) == (UI_Char_Grow.eSTATE.TRANS_COMPLETE);
                        }
                    }
                    return bVar2;
                }
            }
            class TuCondition_Ready_Transcend : TuCondition
            {
                public TuCondition_Ready_Transcend(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    byte bVar1;
                    bool bVar2;
                    UIManager this_00;
                    BaseSubUI x;
                    GameObject this_01;
                    UserInfo this_02;
                    CharacterObj[] pGVar3;
                    TableManager this_03;
                    int piVar5;
                    uint uVar6;
                    CharacterTableStr GStack_118;

                    this_00 = UIManager.Instance;
                    x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Trans) as UI_Char_Trans;
                    bVar2 = x != null;
                    if (bVar2)
                    {
                        this_01 = x.gameObject;
                        bVar2 = this_01.activeSelf;
                        if (bVar2)
                        {
                            this_02 = UserInfo.Instance;
                            pGVar3 = this_02.GetCharObjs();
                            uVar6 = 0;
                            while (true)
                            {
                                if ((pGVar3.Length) <= (uVar6))
                                {
                                    break;
                                }
                                piVar5 = pGVar3[uVar6].mID;
                                if ((piVar5) != (0))
                                {
                                    this_03 = TableManager.Instance;
                                    GStack_118 = this_03.GetCharacterTable(piVar5);
                                    if ((GStack_118.mIsAwaken) != (false))
                                    {
                                        if ((4) < (pGVar3[uVar6].mEnchant_level))
                                        {
                                            return true;
                                        }
                                    }
                                }
                                uVar6 = (uVar6) + (1);
                            }
                        }
                    }
                    return false;
                }
            }
            class TuCondition_End_Relics_Open_Event : TuCondition
            {
                public TuCondition_End_Relics_Open_Event(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    return Flag._AMFMMBNKAPB_k__BackingField;
                }
            }
            class TuCondition_Lobby_Page_Value : TuCondition
            {
                public TuCondition_Lobby_Page_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar2;
                    SceneType UVar3;
                    int uVar4;
                    int uVar5;
                    UPSceneManager this_00;
                    UIManager this_01;
                    UI_Lobby this_02;
                    object value;

                    bool bVar5 = false;

                    this_00 = UPSceneManager.Instance;
                    UVar3 = this_00.CurrentSceneType;
                    if ((UVar3) == (UPSceneManager.SceneType.Lobby))
                    {
                        this_01 = UIManager.Instance;
                        this_02 = this_01.GetCurrentMainUI() as UI_Lobby;
                        bVar2 = this_02 == null;
                        if (!(bVar2))
                        {
                            value = this.LNENGBAHBKI;
                            uVar4 = Convert.ToInt32(value);
                            uVar5 = uVar4;
                            if ((uVar4) != (0))
                            {
                                uVar5 = this_02.PageIndex;
                                if ((uVar5) != (0))
                                {
                                    uVar5 = this_02.PageIndex;
                                    bVar5 = (uVar5) == (uVar4);
                                }
                            }
                            return bVar5;
                        }
                    }
                    bVar5 = false;
                    return bVar5;
                }
            }
            class TuCondition_Is_Clear_Tutorial_Id_Value : TuCondition
            {
                public TuCondition_Is_Clear_Tutorial_Id_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    int DACPJPKFMAG;
                    UPTutorialManager this_00;
                    object value;

                    value = this.LNENGBAHBKI;
                    DACPJPKFMAG = Convert.ToInt32(value);
                    this_00 = UPTutorialManager.Instance;
                    bVar1 = this_00.IsCleared(DACPJPKFMAG);
                    return bVar1;
                }
            }
            class TuCondition_Is_Auto_Active_Value : TuCondition
            {
                public TuCondition_Is_Auto_Active_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    int iVar2;
                    GameInfo pGVar3;
                    bool bVar4;
                    object value;
                    ChapterStr GStack_b8;

                    bVar1 = IsBattleInGame();
                    if (bVar1)
                    {
                        pGVar3 = GameInfo.Instance;
                        GStack_b8 = pGVar3.CurrentChapter;
                        if ((GStack_b8.mType) == ChapterType.NormalBattle)
                        {
                            value = this.LNENGBAHBKI;
                            iVar2 = Convert.ToInt32(value);
                            bVar4 = Flag._PMHDFJMAKCL_k__BackingField;
                            if ((bVar4) != (false))
                            {
                                pGVar3 = GameInfo.Instance;
                                bVar1 = pGVar3.IsAutoBattle;
                                bVar4 = ((iVar2) == (1)) == (bVar1);
                            }
                            return bVar4;
                        }
                    }
                    bVar4 = false;
                    return bVar4;
                }
            }
            class TuCondition_UI_Open_Achevement : TuCondition
            {
                public TuCondition_UI_Open_Achevement(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    UIManager this_00;
                    BaseSubUI x;
                    GameObject this_01;

                    bVar1 = IsBattleInGame();
                    if (!(bVar1))
                    {
                        this_00 = UIManager.Instance;
                        x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Achievement);
                        bVar1 = x != null;
                        if (bVar1)
                        {
                            this_01 = x.gameObject;
                            bVar1 = this_01.activeSelf;
                            return bVar1;
                        }
                    }
                    return false;
                }
            }
            class TuCondition_UI_Open_Quest : TuCondition
            {
                public TuCondition_UI_Open_Quest(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    UIManager this_00;
                    BaseSubUI x;
                    GameObject this_01;

                    this_00 = UIManager.Instance;
                    x = this_00.GetSubUI(UIManager.eSUB_UI.UI_MainQuest);
                    bVar1 = x != null;
                    if (!(bVar1))
                    {
                        return false;
                    }
                    this_01 = x.gameObject;
                    bVar1 = this_01.activeSelf;
                    return bVar1;
                }
            }
            class TuCondition_UI_Open_Training_Mission : TuCondition
            {
                public TuCondition_UI_Open_Training_Mission(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    this.IsBattleInGame();
                    return false;
                }
            }
            class TuCondition_UI_Open_Combination : TuCondition
            {
                public TuCondition_UI_Open_Combination(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar2;
                    UIManager this_00;
                    BaseMainUI x;
                    GameObject this_01;

                    bVar2 = this.IsBattleInGame();
                    if (bVar2)
                    {
                        return false;
                    }
                    this_00 = UIManager.Instance;
                    x = this_00.GetCurrentMainUI() as UI_Combination;
                    bVar2 = x != null;
                    if (!(bVar2))
                    {
                        return false;
                    }
                    this_01 = x.gameObject;
                    bVar2 = this_01.activeSelf;
                    return bVar2;
                }
            }
            class TuCondition_UI_Open_Nexus_Popup : TuCondition
            {
                public TuCondition_UI_Open_Nexus_Popup(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    UIManager this_00;
                    BaseSubUI x;
                    GameObject this_01;

                    bVar1 = IsBattleInGame();
                    if (!(bVar1))
                    {
                        this_00 = UIManager.Instance;
                        x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Nexus_Setting);
                        bVar1 = x != null;
                        if (bVar1)
                        {
                            this_01 = x.gameObject;
                            bVar1 = this_01.activeSelf;
                            return bVar1;
                        }
                    }
                    return false;
                }
            }
            class TuCondition_UI_Open_Menu : TuCondition
            {
                public TuCondition_UI_Open_Menu(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar2;
                    UIManager this_00;
                    UI_Lobby this_01;
                    GameObject this_02;

                    bVar2 = IsBattleInGame();
                    if (bVar2)
                    {
                        return false;
                    }
                    this_00 = UIManager.Instance;
                    this_01 = this_00.GetCurrentMainUI() as UI_Lobby;
                    bVar2 = this_01 != null;
                    if (bVar2)
                    {
                        this_02 = this_01.gameObject;
                        bVar2 = this_02.activeSelf;
                        if (bVar2)
                        {
                            bVar2 = this_01.IsOpenedBottomMenu();
                            return bVar2;
                        }
                    }
                    return false;
                }
            }
            class TuCondition_UI_Open_Book : TuCondition
            {
                public TuCondition_UI_Open_Book(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar2;
                    UIManager this_00;
                    BaseMainUI x;
                    GameObject this_01;

                    bVar2 = IsBattleInGame();
                    if (bVar2)
                    {
                        return false;
                    }
                    this_00 = UIManager.Instance;
                    x = this_00.GetCurrentMainUI() as UI_Collection;
                    bVar2 = x != null;
                    if (!(bVar2))
                    {
                        return false;
                    }
                    this_01 = x.gameObject;
                    bVar2 = this_01.activeSelf;
                    return bVar2;
                }
            }
            class TuCondition_UI_Open_Book_Info_Popup : TuCondition
            {
                public TuCondition_UI_Open_Book_Info_Popup(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    byte bVar1;
                    bool bVar2;
                    UIManager this_00;
                    BaseSubUI x;
                    GameObject this_01;

                    bVar2 = IsBattleInGame();
                    if (bVar2)
                    {
                        return false;
                    }
                    this_00 = UIManager.Instance;
                    x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup) as UI_Collection_Info_Popup;
                    bVar2 = x != null;
                    if (!(bVar2))
                    {
                        return false;
                    }
                    this_01 = x.gameObject;
                    bVar2 = this_01.activeSelf;
                    return bVar2;
                }
            }
            class TuCondition_Is_Clear_Stage_ID_Value : TuCondition
            {
                public TuCondition_Is_Clear_Stage_ID_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    int DKFIDMMMPEN;
                    GameInfo this_00;
                    object value;

                    value = this.LNENGBAHBKI;
                    DKFIDMMMPEN = Convert.ToInt32(value);
                    this_00 = GameInfo.Instance;
                    bVar1 = this_00.IsClearedStage(DKFIDMMMPEN, false);
                    return bVar1;
                }
            }
            class TuCondition_Is_Join_Guild : TuCondition
            {
                public TuCondition_Is_Join_Guild(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    TableManager this_00;
                    UIManager this_01;
                    BaseSubUI x;
                    UserInfo this_02;
                    GuildUserObj GStack_98;

                    this_00 = TableManager.Instance;
                    bVar1 = this_00.IsBlockedFunctionControl("9001");
                    if (!(bVar1))
                    {
                        this_01 = UIManager.Instance;
                        x = this_01.GetSubUI(UIManager.eSUB_UI.UI_Community);
                        this_02 = UserInfo.Instance;
                        GStack_98 = this_02.mGuildUserInfo;
                        if ((GStack_98.mGuildUID) != (0))
                        {
                            bVar1 = x == null;
                            return bVar1;
                        }
                    }
                    return false;
                }
            }
            class TuCondition_UI_Open_Guild_Reservation_Ready : TuCondition
            {
                public TuCondition_UI_Open_Guild_Reservation_Ready(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    UIManager this_00;
                    UI_Guild_Battle_Ready x;
                    GameObject this_01;
                    GuildWarManager pAVar2;

                    this_00 = UIManager.Instance;
                    x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Guild_Battle_Ready) as UI_Guild_Battle_Ready;
                    bVar1 = x != null;
                    if (bVar1)
                    {
                        this_01 = x.gameObject;
                        bVar1 = this_01.activeSelf;
                        if (bVar1)
                        {
                            pAVar2 = GuildWarManager.Instance;
                            if ((pAVar2.mScreenType) == GuildWarManager.eSCREEN_TYPE.RESERVATION_READY)
                            {
                                return true;
                            }
                            pAVar2 = GuildWarManager.Instance;
                            if ((pAVar2) != (null))
                            {
                                return (pAVar2.mScreenType) == GuildWarManager.eSCREEN_TYPE.RESERVATION_WAIT;
                            }
                        }
                    }
                    return false;
                }
            }
            class TuCondition_UI_Close_Guildwar_Season_Fin : TuCondition
            {
                public TuCondition_UI_Close_Guildwar_Season_Fin(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar1;
                    TableManager this_00;
                    UIManager pUVar2;
                    BaseSubUI x;
                    BaseSubUI x_00;
                    GameObject pGVar3;

                    bVar1 = IsBattleInGame();
                    if (!(bVar1))
                    {
                        this_00 = TableManager.Instance;
                        bVar1 = this_00.IsBlockedFunctionControl("9001");
                        if (!(bVar1))
                        {
                            pUVar2 = UIManager.Instance;
                            x = pUVar2.GetSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Guild_Battle_Finish);
                            pUVar2 = UIManager.Instance;
                            x_00 = pUVar2.GetSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Guild_Battle_Season_End_New1);
                            bVar1 = x != null;
                            if (bVar1)
                            {
                                pGVar3 = x.gameObject;
                                bVar1 = pGVar3.activeSelf;
                                if (bVar1)
                                {
                                    return false;
                                }
                            }
                            bVar1 = x_00 != null;
                            if (!(bVar1))
                            {
                                return true;
                            }
                            pGVar3 = x_00.gameObject;
                            bVar1 = pGVar3.activeSelf;
                            return !(bVar1);
                        }
                    }
                    return false;
                }
            }
            class TuCondition_UI_Open_Guildwar_Defense : TuCondition
            {
                public TuCondition_UI_Open_Guildwar_Defense(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar2;
                    UIManager pUVar3;
                    UI_Guild_Battle x;
                    BaseSubUI x_00;
                    BaseSubUI x_01;
                    BaseSubUI x_02;
                    BaseSubUI x_03;
                    BaseSubUI x_04;
                    BaseSubUI x_05;
                    BaseSubUI x_06;
                    GameObject pGVar4;
                    GuildWarManager pAVar5;

                    bVar2 = IsBattleInGame();
                    if (bVar2)
                    {
                        return false;
                    }
                    pUVar3 = UIManager.Instance;
                    x = pUVar3.GetCurrentMainUI() as UI_Guild_Battle;
                    pUVar3 = UIManager.Instance;
                    x_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Settings_Help);
                    pUVar3 = UIManager.Instance;
                    x_01 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat);
                    pUVar3 = UIManager.Instance;
                    x_02 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Guild_Battle_Popup_Member);
                    pUVar3 = UIManager.Instance;
                    x_03 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Guild_Battle_Popup_GuildBattle_Info);
                    pUVar3 = UIManager.Instance;
                    x_04 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Shop_Guild_Battle);
                    pUVar3 = UIManager.Instance;
                    x_05 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Guild_Battle_Defense);
                    pUVar3 = UIManager.Instance;
                    x_06 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Guild_Battle_Popup_GuildStone_Status);
                    bVar2 = x != null;
                    if (bVar2)
                    {
                        bVar2 = x_00 == null;
                        if (!(bVar2))
                        {
                            pGVar4 = x_00.gameObject;
                            bVar2 = pGVar4.activeSelf;
                            if (bVar2)
                            {
                                return false;
                            }
                        }
                        bVar2 = x_01 == null;
                        if (!(bVar2))
                        {
                            pGVar4 = x_01.gameObject;
                            bVar2 = pGVar4.activeSelf;
                            if (bVar2)
                            {
                                return false;
                            }
                        }
                        bVar2 = x_02 == null;
                        if (!(bVar2))
                        {
                            pGVar4 = x_02.gameObject;
                            bVar2 = pGVar4.activeSelf;
                            if (bVar2)
                            {
                                return false;
                            }
                        }
                        bVar2 = x_03 == null;
                        if (!(bVar2))
                        {
                            pGVar4 = x_03.gameObject;
                            bVar2 = pGVar4.activeSelf;
                            if (bVar2)
                            {
                                return false;
                            }
                        }
                        bVar2 = x_04 == null;
                        if (!(bVar2))
                        {
                            pGVar4 = x_04.gameObject;
                            bVar2 = pGVar4.activeSelf;
                            if (bVar2)
                            {
                                return false;
                            }
                        }
                        bVar2 = x_05 == null;
                        if (!(bVar2))
                        {
                            pGVar4 = x_05.gameObject;
                            bVar2 = pGVar4.activeSelf;
                            if (bVar2)
                            {
                                return false;
                            }
                        }
                        bVar2 = x_06 == null;
                        if (!(bVar2))
                        {
                            pGVar4 = x_06.gameObject;
                            bVar2 = pGVar4.activeSelf;
                            if (bVar2)
                            {
                                return false;
                            }
                        }
                        pGVar4 = x.gameObject;
                        bVar2 = pGVar4.activeSelf;
                        if (bVar2)
                        {
                            pAVar5 = GuildWarManager.Instance;
                            return (pAVar5.mScreenType) == GuildWarManager.eSCREEN_TYPE.BATTLE_READY;
                        }
                    }
                    return false;
                }
            }
            class TuCondition_UI_Open_Guildwar_Offense : TuCondition
            {
                public TuCondition_UI_Open_Guildwar_Offense(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    bool bVar2;
                    UIManager pUVar3;
                    UI_Guild_Battle x;
                    BaseSubUI x_00;
                    BaseSubUI x_01;
                    GameObject pGVar4;
                    GuildWarManager pAVar5;

                    bVar2 = IsBattleInGame();
                    if (bVar2)
                    {
                        return false;
                    }
                    pUVar3 = UIManager.Instance;
                    x = pUVar3.GetCurrentMainUI() as UI_Guild_Battle;
                    pUVar3 = UIManager.Instance;
                    x_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Settings_Help);
                    pUVar3 = UIManager.Instance;
                    x_01 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Community_Chat);
                    bVar2 = x != null;
                    if (bVar2)
                    {
                        bVar2 = x_00 == null;
                        if (!(bVar2))
                        {
                            pGVar4 = x_00.gameObject;
                            bVar2 = pGVar4.activeSelf;
                            if (bVar2)
                            {
                                return false;
                            }
                        }
                        bVar2 = x_01 == null;
                        if (!(bVar2))
                        {
                            pGVar4 = x_01.gameObject;
                            bVar2 = pGVar4.activeSelf;
                            if (bVar2)
                            {
                                return false;
                            }
                        }
                        pGVar4 = x.gameObject;
                        bVar2 = pGVar4.activeSelf;
                        if (bVar2)
                        {
                            pAVar5 = GuildWarManager.Instance;
                            return (pAVar5.mScreenType) == GuildWarManager.eSCREEN_TYPE.BATTLE;
                        }
                    }
                    return false;
                }
            }
            class TuCondition_Ui_Open_Main : TuCondition
            {
                public TuCondition_Ui_Open_Main(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    eMAIN_UI UVar1;
                    eMAIN_UI UVar2;
                    string value;
                    UIManager this_00;
                    object pOVar4;

                    pOVar4 = this.LNENGBAHBKI;
                    value = pOVar4.ToString();
                    UVar1 = System.Enum.Parse<eMAIN_UI>(value);
                    this_00 = UIManager.Instance;
                    UVar2 = this_00.GetCurrentMainUiType();
                    return (UVar2) == (UVar1);
                }
            }
            class TuCondition_Is_Open_Contents : TuCondition
            {
                public TuCondition_Is_Open_Contents(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    int uVar2;
                    string s;
                    CheckContentsOpen this_00;
                    object pOVar8;

                    pOVar8 = this.LNENGBAHBKI;
                    s = pOVar8.ToString();
                    uVar2 = int.Parse(s);
                    this_00 = new();
                    return this_00.IsOpenContents((ECONTENTS_TYPE) uVar2);
                }
            }
            class TuCondition_Ui_Open_Sub : TuCondition
            {
                public TuCondition_Ui_Open_Sub(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    eSUB_UI GMMBKHGAHLI;
                    bool bVar1;
                    string[] pSVar2;
                    eSUB_UI pOVar4;
                    UIManager this_00;
                    string value;
                    uint uVar6;

                    pSVar2 = this.ParseValueToStringArray(-(1));
                    uVar6 = 0;
                    while (true)
                    {
                        if ((pSVar2.Length) <= (uVar6))
                        {
                            return (uVar6) == (pSVar2.Length);
                        }
                        value = pSVar2[uVar6];
                        pOVar4 = System.Enum.Parse<eSUB_UI>(value);
                        GMMBKHGAHLI = pOVar4;
                        this_00 = UIManager.Instance;
                        if ((this_00) == (null))
                        {
                            break;
                        }
                        bVar1 = this_00.IsExistSubUI(GMMBKHGAHLI);
                        if (!(bVar1))
                        {
                            return false;
                        }
                        uVar6 = (uVar6) + (1);
                    }

                    return false;
                }
            }
            class TuCondition_Ui_NotOpen_Sub : TuCondition
            {
                public TuCondition_Ui_NotOpen_Sub(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    eSUB_UI GMMBKHGAHLI;
                    bool bVar1;
                    string[] pSVar2;
                    eSUB_UI pOVar4;
                    UIManager this_00;
                    string value;
                    uint uVar6;

                    pSVar2 = this.ParseValueToStringArray(-(1));
                    uVar6 = 0;
                    while (true)
                    {
                        if ((pSVar2.Length) <= (uVar6))
                        {
                            return true;
                        }
                        value = pSVar2[uVar6];
                        pOVar4 = System.Enum.Parse<eSUB_UI>(value);
                        GMMBKHGAHLI = pOVar4;
                        this_00 = UIManager.Instance;
                        if ((this_00) == (null))
                        {
                            break;
                        }
                        bVar1 = this_00.IsExistSubUI(GMMBKHGAHLI);
                        uVar6 = (uVar6) + (1);
                        if (bVar1)
                        {
                            return false;
                        }
                    }

                    return false;
                }
            }
            class TuCondition_Is_Active_Object : TuCondition
            {
                public TuCondition_Is_Active_Object(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    eMAIN_UI JJLNFJCBJMO;
                    bool bVar1;
                    int uVar2;
                    string[] pSVar3;
                    eMAIN_UI pOVar5;
                    UIManager pUVar7;
                    Transform pTVar8;
                    GameObject this_00;
                    int uVar9;
                    BaseMainUI x;
                    string value;
                    int uVar10;

                    pSVar3 = this.ParseValueToStringArray(-(1));
                    value = pSVar3[0];
                    pOVar5 = System.Enum.Parse<eMAIN_UI>(value);
                    JJLNFJCBJMO = pOVar5;
                    pUVar7 = UIManager.Instance;
                    bVar1 = pUVar7.IsExistMainUI(JJLNFJCBJMO);
                    x = null;
                    if (bVar1)
                    {
                        pUVar7 = UIManager.Instance;
                        x = pUVar7.GetCurrentMainUI();
                    }
                    bVar1 = x != null;
                    uVar2 = bVar1 ? 1 : 0;
                    uVar9 = pSVar3.Length;
                    if ((1) < (uVar9))
                    {
                        uVar10 = 1;
                        do
                        {
                            bVar1 = x != null;
                            if (bVar1)
                            {
                                pTVar8 = x.transform;
                                pTVar8 = pTVar8.Find(pSVar3[uVar10]);
                                bVar1 = pTVar8 != null;
                                if (bVar1)
                                {
                                    pTVar8 = x.transform;
                                    pTVar8 = pTVar8.Find(pSVar3[uVar10]);
                                    this_00 = pTVar8.gameObject;
                                    bVar1 = this_00.activeSelf;
                                    uVar2 = (uVar2) + (bVar1 ? 1 : 0);
                                }
                            }
                            uVar9 = pSVar3.Length;
                            uVar10 = (uVar10) + (1);
                        } while ((uVar10) < (uVar9));
                    }
                    return (uVar2) == (uVar9);
                }
            }
            class TuCondition_UI_TabType : TuCondition
            {
                public TuCondition_UI_TabType(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override bool IsMatch()
                {
                    eMAIN_UI JJLNFJCBJMO;
                    bool bVar1;
                    int iVar2;
                    int iVar3;
                    string pSVar4;
                    char[] separator;
                    string[] pSVar6;
                    object pOVar9;
                    BaseMainUI x;

                    pOVar9 = this.LNENGBAHBKI;
                    pSVar4 = Convert.ToString(pOVar9);
                    separator = new char[1];
                    separator[0] = ';';
                    pSVar6 = pSVar4.Split(separator);
                    pSVar4 = pSVar6[0];
                    JJLNFJCBJMO = System.Enum.Parse<eMAIN_UI>(pSVar4);
                    var pUVar8 = UIManager.Instance;
                    if ((pUVar8) != (null))
                    {
                        bVar1 = pUVar8.IsExistMainUI(JJLNFJCBJMO);
                        x = null;
                        if (bVar1)
                        {
                            pUVar8 = UIManager.Instance;
                            x = pUVar8.GetCurrentMainUI();
                        }
                        bVar1 = x != null;
                        if (bVar1)
                        {
                            iVar2 = x.GetTabType();
                            if ((iVar2) != (-(100)))
                            {
                                if ((1) < (pSVar6.Length))
                                {
                                    iVar3 = int.Parse(pSVar6[1]);
                                    iVar2 = x.GetTabType();
                                    return (iVar2) == (iVar3);
                                }
                            }
                        }
                        return false;
                    }

                    return false;
                }
            }
        }

        public class ActionCreator
        {
            public static TuAction Create(string LIAADGEJKJJ, object LNENGBAHBKI)
            {
                TuAction result = null;

                var pSVar3 = LIAADGEJKJJ.ToLower();
                if (System.Enum.TryParse<Tutorial.Enum.Action>(pSVar3, false, out var pEVar4))
                {
                    switch(pEVar4)
                    {
                        case Enum.Action.openning_battle_value:
                            result = new TuAction_Openning_Battle_Value(LNENGBAHBKI);
                            break;
                        case Enum.Action.set_valid_tile_value:
                            result = new TuAction_Set_Valid_Tile_Value(LNENGBAHBKI);
                            break;
                        //case Enum.Action.set_enchant_value:
                        //    result = new TuAction_Set_Enchant_Value(LNENGBAHBKI);
                        //    break;
                        //case Enum.Action.set_equipment_value:
                        //    result = new TuAction_Set_Equipment_Value(LNENGBAHBKI);
                        //    break;
                        case Enum.Action.do_clear_reward:
                            result = new TuAction_DoClear_Reward(LNENGBAHBKI);
                            break;
                        case Enum.Action.do_clear_value:
                            result = new TuAction_DoClear_Value(LNENGBAHBKI);
                            break;
                        case Enum.Action.set_delay_value:
                            result = new TuAction_Set_Delay_Value(LNENGBAHBKI);
                            break;
                        //case Enum.Action.reward:
                        //    result = new TuAction_Reward(LNENGBAHBKI);
                        //    break;
                        case Enum.Action.battle_option_ui_value:
                            result = new TuAction_Battle_Option_Ui_Value(LNENGBAHBKI);
                            break;
                        case Enum.Action.remove_user_placement_character:
                            result = new TuAction_Remove_User_Placement_Character(LNENGBAHBKI);
                            break;
                        case Enum.Action.set_pause_value:
                            result = new TuAction_Set_Pause_Value(LNENGBAHBKI);
                            break;
                        //case Enum.Action.defeatguide_ui_value:
                        //    result = new TuAction_Defeatguide_Ui_Value(LNENGBAHBKI);
                        //    break;
                        case Enum.Action.failed_step_value:
                            result = new TuAction_Failed_Step_Value(LNENGBAHBKI);
                            break;
                        case Enum.Action.next_tutorial_value:
                            result = new TuAction_Next_Tutorial_Value(LNENGBAHBKI);
                            break;
                        case Enum.Action.lobby_goto_contents:
                            result = new TuAction_Lobby_Goto_Contents(LNENGBAHBKI);
                            break;
                        case Enum.Action.lobby_move_page_value:
                            result = new TuAction_Lobby_Move_Page_Value(LNENGBAHBKI);
                            break;
                        case Enum.Action.set_speech_delay_value:
                            result = new TuAction_Set_Speech_Delay_Value(LNENGBAHBKI);
                            break;
                        case Enum.Action.goal_marker_value:
                            result = new TuAction_Goal_Marker_Value(LNENGBAHBKI);
                            break;
                        case Enum.Action.char_lock_value:
                            result = new TuAction_Char_Lock_Value(LNENGBAHBKI);
                            break;
                        case Enum.Action.goto_stage_value:
                            result = new TuAction_Goto_Stage_Value(LNENGBAHBKI);
                            break;
                        case Enum.Action.auto_battle_off:
                            result = new TuAction_Auto_Battle_Off(LNENGBAHBKI);
                            break;
                        case Enum.Action.repeat_tutorial_value:
                            result = new TuAction_Repeat_Tutorial_Value(LNENGBAHBKI);
                            break;
                        case Enum.Action.set_battle_stop:
                            result = new TuAction_Set_Battle_Stop(LNENGBAHBKI);
                            break;
                        case Enum.Action.set_battle_resume:
                            result = new TuAction_Set_Battle_Resume(LNENGBAHBKI);
                            break;
                        case Enum.Action.show_vfx_value:
                            result = new TuAction_Set_Vfx_Value(LNENGBAHBKI);
                            break;
                        case Enum.Action.show_ui_vfx_value:
                            result = new TuAction_Set_UI_Vfx_Value(LNENGBAHBKI);
                            break;
                        case Enum.Action.select_representative:
                            result = new TuAction_Select_Representative(LNENGBAHBKI);
                            break;
                        case Enum.Action.init_value:
                            result = new TuAction_Init_Value(LNENGBAHBKI);
                            break;
                        default:
                            LogClass.DebugLogWarning("Invalid action type for TuAction", null);
                            break;
                    }
                }
                else
                {
                    if (!string.IsNullOrEmpty(pSVar3))
                    {
                        LogClass.DebugLogWarning($"Couldn't parse {pSVar3} to TuAction type", null);
                    }
                }

                return result;
            }

            class TuAction_Openning_Battle_Value : TuAction
            {
                public TuAction_Openning_Battle_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    string NODFIHIECAB;
                    string AIAGJMGMGMO;
                    int iVar12;
                    GameInfo pGVar13;
                    TableManager pTVar14;
                    GameInfo this_00;
                    List<ArrangedChar> this_01;
                    UPTutorialManager pUVar15;
                    TimeController this_02;
                    UIManager pUVar16;
                    UI_Video this_03;
                    int OMFLOJFMKNO;
                    object value;
                    GameTableDataStr GVar23;
                    ChapterStr GStack_4e8;
                    ChapterStr GStack_428;
                    CharacterObj GStack_3a0;
                    StageStr GStack_2a8;
                    ArrangedChar auStack_178;

                    MarketAnalytics.SendEvent(MarketAnalytics.Event.Additional_Download);
                    Flag._EFNADKFDPBN_k__BackingField = true;
                    pGVar13 = GameInfo.Instance;
                    pGVar13.RemoveMyPartyMemberAll();
                    pGVar13 = GameInfo.Instance;
                    pGVar13.DeleteMyPartySlotPos();
                    pGVar13 = GameInfo.Instance;
                    pGVar13.CurrentComplex = GameDefine.ComplexType.NONE;
                    pGVar13 = GameInfo.Instance;
                    pTVar14 = TableManager.Instance;
                    value = this.LNENGBAHBKI;
                    iVar12 = Convert.ToInt32(value);
                    var auStack_178_stg = pTVar14.GetStage_1(iVar12);
                    GStack_2a8 = auStack_178_stg;
                    pGVar13.CurrentStage = GStack_2a8;
                    pGVar13 = GameInfo.Instance;
                    pTVar14 = TableManager.Instance;
                    this_00 = GameInfo.Instance;
                    var GStack_3a0_stg = this_00.CurrentStage;
                    GStack_4e8 = pTVar14.GetChapter_1(GStack_3a0_stg.mChapter_id);
                    GStack_428 = GStack_4e8;
                    pGVar13.CurrentChapter = GStack_428;
                    LocalPlayerData.ResetLocalDataByAccount();
                    this_01 = new();
                    OMFLOJFMKNO = 1;
                    do
                    {
                        pTVar14 = TableManager.Instance;
                        GVar23 = pTVar14.GetGameInfo(0x186a2, OMFLOJFMKNO);
                        pUVar15 = UPTutorialManager.Instance;
                        GStack_3a0 = pUVar15.MakeVirtualCharacterForTutorial(GVar23.mValue01);
                        iVar12 = GStack_3a0.mUID;
                        auStack_178.mX = GVar23.mValue02;
                        auStack_178.mCharUid = iVar12;
                        auStack_178.mY = GVar23.mValue03;
                        auStack_178.mCharObj = GStack_3a0;
                        auStack_178.mIsNexus = false;
                        auStack_178.mNexusObj = new();
                        auStack_178.mIsFriend = false;
                        auStack_178.mPartyTypeForBattleTool = EPARTY_TYPE.USER;
                        auStack_178.mIsLeader = (OMFLOJFMKNO) == (1);
                        this_01.Add(auStack_178);
                        OMFLOJFMKNO = (OMFLOJFMKNO) + (1);
                    } while ((OMFLOJFMKNO) != (5));
                    pUVar15 = UPTutorialManager.Instance;
                    pUVar15.SaveArrangedChar(this_01);
                    this_02 = TimeController.Instance;
                    this_02.NotifyChangeGameSpeedFromUI(GameDefine.EGAME_SPEED.GAME_SPEED_NORMAL);
                    pUVar16 = UIManager.Instance;
                    var VVar22 = pUVar16.GetFullScreenSize();
                    pUVar16 = UIManager.Instance;
                    this_03 = pUVar16.CreateSubUI(UIManager.eSUB_UI.UI_Video) as UI_Video;
                    AIAGJMGMGMO = "intro_1";
                    NODFIHIECAB = "intro_1.mp4";
                    this_03.PlayVideo(NODFIHIECAB, AIAGJMGMGMO, true, (int)VVar22.x, (int)VVar22.y, () =>
                    {
                        UIManager this_00;
                        TimeController this_01;
                        UPSceneManager this_02;

                        Story.Manager.Preload(0x70);
                        this_00 = UIManager.Instance;
                        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Video);
                        this_01 = TimeController.Instance;
                        this_01.NotifyChangeGameSpeedFromUI(GameDefine.EGAME_SPEED.GAME_SPEED_FAST);
                        this_02 = UPSceneManager.Instance;
                        this_02.ChangeScene(UPSceneManager.SceneType.BattleLoading, false, null);
                        return;
                    });
                    pUVar15 = UPTutorialManager.Instance;
                    pUVar15.SettingPresetBatchDataForStage111();
                    return;
                }
            }
            class TuAction_Set_Valid_Tile_Value : TuAction
            {
                public TuAction_Set_Valid_Tile_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    SceneType UVar1;
                    int iVar2;
                    int iVar3;
                    UPSceneManager this_00;
                    string this_01;
                    char[] separator;
                    string[] pSVar5;
                    BattlePartyManager this_02;
                    object value;
                    Vector2 VStack_38;

                    this_00 = UPSceneManager.Instance;
                    UVar1 = this_00.CurrentSceneType;
                    if ((UVar1) == (UPSceneManager.SceneType.Battle))
                    {
                        value = this.LNENGBAHBKI;
                        this_01 = Convert.ToString(value);
                        separator = new char[1];
                        separator[0] = ';';
                        pSVar5 = this_01.Split(separator);
                        if ((1) < (pSVar5.Length))
                        {
                            iVar2 = int.Parse(pSVar5[0]);
                            iVar3 = int.Parse(pSVar5[1]);
                            VStack_38 = new(iVar2, iVar3);
                            this_02 = BattlePartyManager.Instance;
                            this_02.SetForceClickTilePosForTutorial(VStack_38);
                        }
                    }
                    return;
                }
            }
            class TuAction_DoClear_Reward : TuAction
            {
                public TuAction_DoClear_Reward(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    bool bVar2;
                    UIManager this_00;
                    UI_Tutorial this_01;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Tutorial) as UI_Tutorial;
                    bVar2 = this_01 != null;
                    if (!(bVar2))
                    {
                        return;
                    }
                    if ((this_01) != (null))
                    {
                        this_01.UpdateToServer();
                        return;
                    }
                }
            }
            class TuAction_Set_Delay_Value : TuAction
            {
                public TuAction_Set_Delay_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    int LNENGBAHBKI;
                    object value;

                    value = this.LNENGBAHBKI;
                    LNENGBAHBKI = Convert.ToInt32(value);
                    UPTutorialManager.SystemDelayValue = LNENGBAHBKI;
                    return;
                }
            }
            class TuAction_DoClear_Value : TuAction
            {
                public TuAction_DoClear_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    int item;
                    string pSVar1;
                    char[] separator;
                    string[] pSVar3;
                    NetworkManager this_01;
                    UserInfo this_02;
                    HttpData_SetTutorial this_03;
                    object value;
                    uint uVar5;
                    UserInfoObj GStack_118;

                    value = this.LNENGBAHBKI;
                    pSVar1 = Convert.ToString(value);
                    separator = new char[1];
                    separator[0] = ';';
                    pSVar3 = pSVar1.Split(separator);
                    var pOVar4 = new List<int>();
                    uVar5 = 0;
                    while (true)
                    {
                        if ((pSVar3.Length) <= (uVar5))
                        {
                            this_01 = NetworkManager.Instance;
                            this_02 = UserInfo.Instance;
                            GStack_118 = this_02.UserInfoObj;
                            this_03 = new(GStack_118.mUserId, pOVar4, 0);
                            // pOVar4
                            this_01.SendPacket<HttpData_SetTutorial>(this_03, (IHDIMAPMCNH) =>
                            {
                                bool bVar1;
                                int iVar2;
                                UPTutorialManager this_00;
                                int index;
                                index = 0;
                                while (true)
                                {
                                    iVar2 = pOVar4.Count;
                                    if ((iVar2) <= (index))
                                    {
                                        return;
                                    }
                                    bVar1 = EditorGameOption.IsValid_HiveModule;
                                    if (bVar1)
                                    {
                                        iVar2 = pOVar4[index];
                                        if ((iVar2) == (0x8c))
                                        {
                                            MarketAnalytics.SendEvent(MarketAnalytics.Event.Tutorial_Complete_1);
                                        }
                                        iVar2 = pOVar4[index];
                                        if ((iVar2) == (0xaa))
                                        {
                                            MarketAnalytics.SendEvent(MarketAnalytics.Event.Tutorial_Complete_2);
                                        }
                                        iVar2 = pOVar4[index];
                                        if ((iVar2) == (0xbe))
                                        {
                                            MarketAnalytics.SendEvent(MarketAnalytics.Event.Tutorial_Complete_3);
                                        }
                                    }
                                    this_00 = UPTutorialManager.Instance;
                                    iVar2 = pOVar4[index];
                                    this_00.SetClear(iVar2, true);
                                    if ((pOVar4) == (null))
                                    {
                                        break;
                                    }
                                    iVar2 = pOVar4[index];
                                    if ((iVar2) == (99))
                                    {
                                        Flag._HDNPFBPHOII_k__BackingField = true;
                                    }
                                    index = (index) + (1);
                                }
                            }, false);
                            return;
                        }
                        pSVar1 = pSVar3[uVar5];
                        item = Convert.ToInt32(pSVar1);
                        if ((pOVar4) == (null))
                        {
                            break;
                        }
                        pOVar4.Add(item);
                        uVar5 = (uVar5) + (1);
                    }
                }
            }
            class TuAction_Battle_Option_Ui_Value : TuAction
            {
                public TuAction_Battle_Option_Ui_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    bool bVar2;
                    SceneType UVar3;
                    int iVar4;
                    UPSceneManager this_00;
                    string this_01;
                    UIManager this_02;
                    UI_Battle this_03;
                    object value;

                    this_00 = UPSceneManager.Instance;
                    UVar3 = this_00.CurrentSceneType;
                    if ((UVar3) != (UPSceneManager.SceneType.Battle))
                    {
                        return;
                    }
                    value = this.LNENGBAHBKI;
                    this_01 = Convert.ToString(value);
                    iVar4 = this_01.CompareTo("on");
                    this_02 = UIManager.Instance;
                    this_03 = this_02.GetCurrentMainUI() as UI_Battle;
                    bVar2 = this_03 != null;
                    if (!(bVar2))
                    {
                        return;
                    }
                    this_03.SetVisible_UI_ForTutorial((iVar4) == (0));
                    return;
                }
            }
            class TuAction_Remove_User_Placement_Character : TuAction
            {
                public TuAction_Remove_User_Placement_Character(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    byte bVar1;
                    bool bVar2;
                    int LNNEJFGDNIM;
                    UIManager this_00;
                    UI_Ready this_01;
                    object value;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Ready) as UI_Ready;
                    bVar2 = this_01 != null;
                    if (!(bVar2))
                    {
                        return;
                    }
                    value = this.LNENGBAHBKI;
                    LNNEJFGDNIM = Convert.ToInt32(value);
                    if ((this_01) != (null))
                    {
                        this_01.RemoveCharForTutorial(LNNEJFGDNIM);
                        return;
                    }
                }
            }
            class TuAction_Set_Pause_Value : TuAction
            {
                public TuAction_Set_Pause_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    int iVar1;
                    string this_00;
                    object value;
                    float value_00;

                    value = this.LNENGBAHBKI;
                    this_00 = Convert.ToString(value);
                    iVar1 = this_00.CompareTo("on");
                    value_00 = 0.0f;
                    if ((iVar1) != (0))
                    {
                        value_00 = 1.0f;
                    }
                    Time.timeScale = value_00;
                    return;
                }
            }
            class TuAction_Failed_Step_Value : TuAction
            {
                public TuAction_Failed_Step_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    int IDMNGAEOCBB;
                    UPTutorialManager this_00;
                    object value;

                    if ((Flag._BKMCLHGGIBM_k__BackingField) != (false))
                    {
                        return;
                    }
                    value = this.LNENGBAHBKI;
                    IDMNGAEOCBB = Convert.ToInt32(value);
                    this_00 = UPTutorialManager.Instance;
                    this_00.SetOrder(IDMNGAEOCBB);
                    return;
                }
            }
            class TuAction_Next_Tutorial_Value : TuAction
            {
                public TuAction_Next_Tutorial_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    int iVar1;
                    bool bVar2;
                    int DACPJPKFMAG;
                    UPTutorialManager pUVar3;
                    object value;

                    value = this.LNENGBAHBKI;
                    DACPJPKFMAG = Convert.ToInt32(value);
                    pUVar3 = UPTutorialManager.Instance;
                    bVar2 = pUVar3.IsCleared(DACPJPKFMAG);
                    if (bVar2)
                    {
                        LogClass.DebugLogError("[Next_Tutorial_Value] tutorial is already completed.", null);
                        return;
                    }
                    Flag._CJBAGJNPJBO_k__BackingField = DACPJPKFMAG;
                    if ((Flag._CJBAGJNPJBO_k__BackingField) == (0x6e))
                    {
                        pUVar3 = UPTutorialManager.Instance;
                        pUVar3.SettingPresetBatchDataForStage111();
                    }
                    iVar1 = Flag._CJBAGJNPJBO_k__BackingField;
                    if (((iVar1) != (0xa5)) && ((iVar1) != (0xa0)))
                    {
                        return;
                    }
                    pUVar3 = UPTutorialManager.Instance;
                    pUVar3.SettingPresetBatchDataForStage112();
                    return;
                }
            }
            class TuAction_Lobby_Goto_Contents : TuAction
            {
                public TuAction_Lobby_Goto_Contents(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    bool bVar2;
                    UIManager this_00;
                    UI_Lobby this_01;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Lobby) as UI_Lobby;
                    bVar2 = this_01 != null;
                    if (!(bVar2))
                    {
                        return;
                    }
                    if ((this_01) != (null))
                    {
                        this_01.SetCameraStateContents();
                        return;
                    }
                }
            }
            class TuAction_Lobby_Move_Page_Value : TuAction
            {
                public TuAction_Lobby_Move_Page_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    bool bVar2;
                    int iVar3;
                    string value;
                    UIManager this_00;
                    UI_Lobby this_01;
                    object value_00;

                    bVar2 = IsBattleInGame();
                    if (bVar2)
                    {
                        return;
                    }
                    value = this.LNENGBAHBKI as string;
                    bVar2 = string.IsNullOrEmpty(value);
                    if (bVar2)
                    {
                        return;
                    }
                    value_00 = this.LNENGBAHBKI;
                    iVar3 = Convert.ToInt32(value_00);
                    this_00 = UIManager.Instance;
                    this_01 = this_00.GetCurrentMainUI() as UI_Lobby;
                    bVar2 = this_01 != null;
                    if (bVar2)
                    {
                        this_01.ChangeCameraStateToContents((iVar3) == (1));
                    }
                    return;
                }
            }
            class TuAction_Set_Speech_Delay_Value : TuAction
            {
                public TuAction_Set_Speech_Delay_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    byte bVar1;
                    bool bVar2;
                    int NELNOEAKPOH;
                    UIManager this_00;
                    UI_Tutorial this_01;
                    object value;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Tutorial) as UI_Tutorial;
                    bVar2 = this_01 != null;
                    if (!(bVar2))
                    {
                        return;
                    }
                    value = this.LNENGBAHBKI;
                    NELNOEAKPOH = Convert.ToInt32(value);
                    if ((this_01) != (null))
                    {
                        this_01.ShowDescription(NELNOEAKPOH);
                        return;
                    }
                }
            }
            class TuAction_Goal_Marker_Value : TuAction
            {
                public TuAction_Goal_Marker_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    int iVar1;
                    bool bVar2;
                    int iVar3;
                    int iVar4;
                    int iVar5;
                    int iVar6;
                    string[] pSVar7;
                    Stage this_00;
                    int iVar9;
                    int iVar10;
                    Vector2 VStack_68;

                    bVar2 = IsBattleInGame();
                    if (bVar2)
                    {
                        pSVar7 = this.ParseValueToStringArray(4);
                        if (pSVar7 != null)
                        {
                            iVar3 = int.Parse(pSVar7[0]);
                            iVar4 = int.Parse(pSVar7[1]);
                            iVar5 = int.Parse(pSVar7[2]);
                            iVar6 = int.Parse(pSVar7[3]);
                            iVar1 = (iVar6) + (iVar4);
                            if ((iVar4) < (iVar1))
                            {
                                do
                                {
                                    if ((iVar3) < ((iVar5) + (iVar3)))
                                    {
                                        iVar9 = iVar5;
                                        iVar10 = iVar3;
                                        do
                                        {
                                            this_00 = Stage.Instance;
                                            VStack_68 = new(iVar10, iVar4);
                                            this_00.ShowTileMarkForTutorial(VStack_68);
                                            iVar9 = (iVar9) + (-(1));
                                            iVar10 = (iVar10) + (1);
                                        } while ((iVar9) != (0));
                                    }
                                    iVar4 = (iVar4) + (1);
                                } while ((iVar4) != (iVar1));
                            }
                        }
                    }
                    return;
                }
            }
            class TuAction_Char_Lock_Value : TuAction
            {
                public TuAction_Char_Lock_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    int iVar1;
                    bool bVar2;
                    int iVar3;
                    int iVar4;
                    string[] pSVar5;
                    Stage this_00;
                    Vector2 VStack_38;

                    bVar2 = IsBattleInGame();
                    if (bVar2)
                    {
                        pSVar5 = ParseValueToStringArray(2);
                        if (pSVar5 != null)
                        {
                            iVar3 = int.Parse(pSVar5[0]);
                            iVar4 = int.Parse(pSVar5[1]);
                            iVar1 = Flag._AOPABBLKOOF_k__BackingField;
                            Flag._AOPABBLKOOF_k__BackingField = (iVar1) + (1);
                            this_00 = Stage.Instance;
                            VStack_38 = new(iVar3, iVar4);
                            this_00.HideTileMarkForTutorial(VStack_38);
                        }
                    }
                    return;
                }
            }
            class TuAction_Goto_Stage_Value : TuAction
            {
                public TuAction_Goto_Stage_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    IsBattleInGame();
                }
            }
            class TuAction_Auto_Battle_Off : TuAction
            {
                public TuAction_Auto_Battle_Off(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    bool bVar2;
                    UIManager this_00;
                    UI_Battle this_01;

                    bVar2 = IsBattleInGame();
                    if (!(bVar2))
                    {
                        return;
                    }
                    this_00 = UIManager.Instance;
                    this_01 = this_00.GetCurrentMainUI() as UI_Battle;
                    bVar2 = this_01 != null;
                    if (!(bVar2))
                    {
                        return;
                    }
                    this_01.ClickAuto(false);
                    return;
                }
            }
            class TuAction_Repeat_Tutorial_Value : TuAction
            {
                public TuAction_Repeat_Tutorial_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    int DACPJPKFMAG;
                    UPTutorialManager this_00;
                    object value;

                    value = this.LNENGBAHBKI;
                    DACPJPKFMAG = Convert.ToInt32(value);
                    Flag._CJBAGJNPJBO_k__BackingField = DACPJPKFMAG;
                    this_00 = UPTutorialManager.Instance;
                    this_00.SetClear(DACPJPKFMAG, false);
                    return;
                }
            }
            class TuAction_Set_Battle_Stop : TuAction
            {
                public TuAction_Set_Battle_Stop(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    bool bVar1;
                    BattleRule this_00;

                    bVar1 = IsBattleInGame();
                    if (!(bVar1))
                    {
                        return;
                    }
                    this_00 = BattleRule.Instance;
                    this_00.SetWaitingDecideForTutorial();
                    return;
                }
            }
            class TuAction_Set_Battle_Resume : TuAction
            {
                public TuAction_Set_Battle_Resume(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    bool bVar1;
                    BattleRule this_00;

                    bVar1 = IsBattleInGame();
                    if (!(bVar1))
                    {
                        return;
                    }
                    this_00 = BattleRule.Instance;
                    this_00.RunDecideForTutorial();
                    return;
                }
            }
            class TuAction_Set_Vfx_Value : TuAction
            {
                public TuAction_Set_Vfx_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    bool bVar1;
                    int iVar2;
                    string value;
                    BattlePartyManager pBVar3;
                    EPARTY_TYPE KJOBEDEELDL;
                    object value_00;

                    bVar1 = IsBattleInGame();
                    if (!(bVar1))
                    {
                        return;
                    }
                    value_00 = this.LNENGBAHBKI;
                    value = Convert.ToString(value_00);
                    bVar1 = string.IsNullOrEmpty(value);
                    if (!(bVar1))
                    {
                        iVar2 = Convert.ToInt32(value);
                        if ((iVar2) == (2))
                        {
                            pBVar3 = BattlePartyManager.Instance;
                            KJOBEDEELDL = GameDefine.EPARTY_TYPE.ENEMY;
                            bVar1 = false;
                        }
                        else
                        {
                            if ((iVar2) != (1))
                            {
                                pBVar3 = BattlePartyManager.Instance;
                                pBVar3.HideAllPriorityMarkForTutorial(GameDefine.EPARTY_TYPE.USER);
                                pBVar3 = BattlePartyManager.Instance;
                                pBVar3.HideAllPriorityMarkForTutorial(GameDefine.EPARTY_TYPE.ENEMY);
                                return;
                            }
                            pBVar3 = BattlePartyManager.Instance;
                            KJOBEDEELDL = GameDefine.EPARTY_TYPE.USER;
                            bVar1 = true;
                        }
                        pBVar3.ShowAllPriorityMarkForTutorial(KJOBEDEELDL, bVar1, true);
                        return;
                    }
                    pBVar3 = BattlePartyManager.Instance;
                    pBVar3.HideAllPriorityMarkForTutorial(GameDefine.EPARTY_TYPE.USER);
                    pBVar3 = BattlePartyManager.Instance;
                    pBVar3.HideAllPriorityMarkForTutorial(GameDefine.EPARTY_TYPE.ENEMY);
                    return;
                }
            }
            class TuAction_Set_UI_Vfx_Value : TuAction
            {
                public TuAction_Set_UI_Vfx_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    bool bVar3;
                    int iVar4;
                    string pSVar8;
                    UIManager pUVar9;
                    UI_Combination this_00;
                    UI_Combination pBVar10;
                    UI_Nexus_Setting this_01;
                    UI_Lobby this_02;
                    UI_Guild_Battle_Background this_03;
                    UI_Guild_Battle_Ready_Defence this_04;
                    UI_Lobby x;
                    UI_Nexus_Setting pBVar11;
                    object value;

                    bVar3 = this.IsBattleInGame();
                    if (bVar3)
                    {
                        return;
                    }
                    value = this.LNENGBAHBKI;
                    pSVar8 = Convert.ToString(value);
                    bVar3 = string.IsNullOrEmpty(pSVar8);
                    if (!(bVar3))
                    {
                        iVar4 = Convert.ToInt32(pSVar8);
                        switch (iVar4)
                        {
                            case 1:
                                pUVar9 = UIManager.Instance;
                                pBVar10 = pUVar9.GetCurrentMainUI() as UI_Combination;
                                bVar3 = pBVar10 != null;
                                if (!(bVar3))
                                {
                                    return;
                                }
                                pBVar10.PlayVFXTutorial(true);
                                return;
                            case 2:
                                pUVar9 = UIManager.Instance;
                                pBVar11 = pUVar9.GetSubUI(UIManager.eSUB_UI.UI_Nexus_Setting) as UI_Nexus_Setting;
                                bVar3 = pBVar11 != null;
                                if (!(bVar3))
                                {
                                    return;
                                }
                                pBVar11.PlayVFXTutorial(true);
                                return;
                            case 3:
                                pUVar9 = UIManager.Instance;
                                x = pUVar9.GetCurrentMainUI() as UI_Lobby;
                                bVar3 = x != null;
                                if (!(bVar3))
                                {
                                    return;
                                }
                                x.PlayVFXTutorial(true);
                                return;
                            case 4:
                                pUVar9 = UIManager.Instance;
                                var pBVar11_00 = pUVar9.GetSubUI(UIManager.eSUB_UI.UI_Guild_Battle_Background) as UI_Guild_Battle_Background;
                                bVar3 = pBVar11_00 != null;
                                if (!(bVar3))
                                {
                                    return;
                                }
                                pBVar11_00.PlayVFXTutorial(true);
                                return;
                            case 5:
                                pUVar9 = UIManager.Instance;
                                this_04 = pUVar9.GetSubUI(UIManager.eSUB_UI.UI_Guild_Battle_Ready_Defence) as UI_Guild_Battle_Ready_Defence;
                                bVar3 = this_04 != null;
                                if (!(bVar3))
                                {
                                    return;
                                }
                                bVar3 = true;
                                this_04.PlayVFXTutorial(bVar3);
                                return;
                        }
                    }
                    pUVar9 = UIManager.Instance;
                    this_00 = pUVar9.GetCurrentMainUI() as UI_Combination;
                    bVar3 = this_00 != null;
                    if (bVar3)
                    {
                        this_00.PlayVFXTutorial(false);
                    }
                    pUVar9 = UIManager.Instance;
                    this_01 = pUVar9.GetSubUI(UIManager.eSUB_UI.UI_Nexus_Setting) as UI_Nexus_Setting;
                    bVar3 = this_01 != null;
                    if (bVar3)
                    {
                        this_01.PlayVFXTutorial(false);
                    }
                    pUVar9 = UIManager.Instance;
                    this_02 = pUVar9.GetCurrentMainUI() as UI_Lobby;
                    bVar3 = this_02 != null;
                    if (bVar3)
                    {
                        this_02.PlayVFXTutorial(false);
                    }
                    pUVar9 = UIManager.Instance;
                    this_03 = pUVar9.GetSubUI(UIManager.eSUB_UI.UI_Guild_Battle_Background) as UI_Guild_Battle_Background;
                    bVar3 = this_03 != null;
                    if (bVar3)
                    {
                        this_03.PlayVFXTutorial(false);
                    }
                    pUVar9 = UIManager.Instance;
                    this_04 = pUVar9.GetSubUI(UIManager.eSUB_UI.UI_Guild_Battle_Ready_Defence) as UI_Guild_Battle_Ready_Defence;
                    bVar3 = this_04 != null;
                    if (!(bVar3))
                    {
                        return;
                    }
                    bVar3 = false;
                    this_04.PlayVFXTutorial(bVar3);
                    return;
                }
            }
            class TuAction_Select_Representative : TuAction
            {
                public TuAction_Select_Representative(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    bool bVar2;
                    UIManager this_00;
                    UI_Char this_01;

                    bVar2 = IsBattleInGame();
                    if (bVar2)
                    {
                        return;
                    }
                    this_00 = UIManager.Instance;
                    this_01 = this_00.GetCurrentMainUI() as UI_Char;
                    bVar2 = this_01 != null;
                    if (!(bVar2))
                    {
                        return;
                    }
                    this_01.SelectRepresentativeChar();
                    return;
                }

            }
            class TuAction_Init_Value : TuAction
            {
                public TuAction_Init_Value(object IHDIMAPMCNH)
                {
                    this.LNENGBAHBKI = IHDIMAPMCNH;
                }

                public override void Execute()
                {
                    int iVar2;
                    eMAIN_UI UVar3;
                    string s;
                    UIManager pUVar4;
                    UI_Dungeon_Evolution this_00;
                    object value;

                    value = this.LNENGBAHBKI;
                    s = Convert.ToString(value);
                    iVar2 = int.Parse(s);
                    if ((iVar2) == (1))
                    {
                        pUVar4 = UIManager.Instance;
                        UVar3 = pUVar4.GetCurrentMainUiType();
                        if ((UVar3) == (UIManager.eMAIN_UI.UI_Dungeon_Evolution))
                        {
                            pUVar4 = UIManager.Instance;
                            this_00 = pUVar4.GetCurrentMainUI() as UI_Dungeon_Evolution;
                            this_00.CloseAllChapter();
                            return;
                        }
                    }
                    return;
                }
            }
        }

        public class Step
        {
            public int mID;
            public int mOrder;
            public int mRewardID;
            public bool mIsRepeat;
            public Enum.InputType mInputState;
            public Enum.UIFocusType mFocusType;
            public List<TuCondition> mConditions;
            public List<TuAction> mEnterActions;
            public List<TuAction> mPostActions;
            public string mPortraitSpriteName;
            public string mDialogueTextID;
            public string mPopupImage;
            public string mTargetObjectName;
            public int mIndicatorType;
            public float mDialogueYOffset;
            public string mVoiceSoundTableID;

            public bool IsWait
            {
                get => mInputState != Enum.InputType.None && mInputState != Enum.InputType.NoMessage;
            }

            public bool IsShow_UI
            {
                get => mInputState != Enum.InputType.None && mInputState != Enum.InputType.NoMessage;
            }

            public void ExecuteEnterActions()
            {
                int iVar1;
                TuAction pDVar2;
                string message;
                TuAction pDVar3;
                int index;

                index = 0;
                while (true)
                {
                    iVar1 = this.mEnterActions.Count;
                    if ((iVar1) <= (index))
                    {
                        return;
                    }
                    pDVar2 = this.mEnterActions[index];
                    message = UtilityClass.StrFormat("[EnterAction] {0}", pDVar2);
                    LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
                    if ((this.mEnterActions) == (null))
                    {
                        break;
                    }
                    pDVar3 = this.mEnterActions[index];
                    pDVar3.Execute();
                    index = (index) + (1);
                }
            }

            public Step(TutorialTableStr FPFPKMALOOM)
            {
                int iVar1;
                List<TuCondition> pLVar2;
                List<TuAction> pLVar3;
                List<TuAction> pLVar4;
                TuCondition pDVar3;
                TuAction pDVar4;
                object IPJKHGDPJFJ;
                object IBCMBJBAJOD;
                string message;
                int local_38;
                int local_34;

                pLVar2 = new();
                this.mConditions = pLVar2;
                pLVar3 = new();
                this.mEnterActions = pLVar3;
                pLVar4 = new();
                this.mPostActions = pLVar4;
                this.mID = FPFPKMALOOM.mID;
                this.mOrder = FPFPKMALOOM.mOrder;
                this.mRewardID = FPFPKMALOOM.mRewardID;
                this.mInputState = FPFPKMALOOM.mInputState;
                this.mFocusType = FPFPKMALOOM.mFocusType;
                this.mIsRepeat = (FPFPKMALOOM.mIsRepeat) != (false);
                this.mIndicatorType = FPFPKMALOOM.mIndicatorType;
                this.mPortraitSpriteName = FPFPKMALOOM.mPortraitSpriteName;
                this.mDialogueTextID = FPFPKMALOOM.mDialogueTextID;
                this.mDialogueYOffset = FPFPKMALOOM.mDialogueYOffset;
                this.mPopupImage = FPFPKMALOOM.mPopupImage;
                this.mTargetObjectName = FPFPKMALOOM.mTargetObjectName;
                this.mVoiceSoundTableID = FPFPKMALOOM.mVoiceSoundTableID;
                pDVar3 = ConditionCreator.Create(FPFPKMALOOM.mCond_1, FPFPKMALOOM.mCond_Value_1);
                if ((pDVar3) != (null))
                {
                    this.mConditions.Add(pDVar3);
                }
                pDVar3 = ConditionCreator.Create(FPFPKMALOOM.mCond_2, FPFPKMALOOM.mCond_Value_2);
                if ((pDVar3) != (null))
                {
                    this.mConditions.Add(pDVar3);
                }
                pDVar3 = ConditionCreator.Create(FPFPKMALOOM.mCond_3, FPFPKMALOOM.mCond_Value_3);
                if ((pDVar3) != (null))
                {
                    this.mConditions.Add(pDVar3);
                }
                iVar1 = this.mConditions.Count;
                if ((iVar1) == (0))
                {
                    local_34 = this.mID;
                    IPJKHGDPJFJ = local_34.ToString();
                    local_38 = this.mOrder;
                    IBCMBJBAJOD = local_38.ToString();
                    message = UtilityClass.StrFormat("No conditions were created during step creation. id({0}) order({1})", IPJKHGDPJFJ, IBCMBJBAJOD);
                    LogClass.DebugLogError(message, null);
                }
                pDVar4 = ActionCreator.Create(FPFPKMALOOM.mEnter_Action, FPFPKMALOOM.mEnter_Action_Value);
                if ((pDVar4) != (null))
                {
                    this.mEnterActions.Add(pDVar4);
                }
                pDVar4 = ActionCreator.Create(FPFPKMALOOM.mPost_Action_1, FPFPKMALOOM.mPost_Action_Value_1);
                if ((pDVar4) != (null))
                {
                    this.mPostActions.Add(pDVar4);
                }
                pDVar4 = ActionCreator.Create(FPFPKMALOOM.mPost_Action_2, FPFPKMALOOM.mPost_Action_Value_2);
                if ((pDVar4) != (null))
                {
                    this.mPostActions.Add(pDVar4);
                }
                pDVar4 = ActionCreator.Create(FPFPKMALOOM.mPost_Action_3, FPFPKMALOOM.mPost_Action_Value_3);
                if ((pDVar4) != (null))
                {
                    this.mPostActions.Add(pDVar4);
                }
                return;
            }

            public void ExecutePostActions()
            {
                int iVar1;
                TuAction pDVar2;
                string message;
                TuAction pDVar3;
                int index;

                index = 0;
                while (true)
                {
                    iVar1 = this.mPostActions.Count;
                    if ((iVar1) <= (index))
                    {
                        return;
                    }
                    pDVar2 = this.mPostActions[index];
                    message = UtilityClass.StrFormat("[PostAction] {0}", pDVar2);
                    LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
                    if ((this.mPostActions) == (null))
                    {
                        break;
                    }
                    pDVar3 = this.mPostActions[index];
                    pDVar3.Execute();
                    index = (index) + (1);
                }
            }


            public bool IsMatchs()
            {
                int iVar1;
                TuCondition pDVar2;
                bool uVar3;
                object IPJKHGDPJFJ;
                object IBCMBJBAJOD;
                string message;
                int index;
                int iStack_38;
                int iStack_34;

                if (((this.mConditions) == (null)) || mConditions.Count == 0)
                {
                    iStack_34 = this.mID;
                    IPJKHGDPJFJ = iStack_34.ToString();
                    iStack_38 = this.mOrder;
                    IBCMBJBAJOD = iStack_38.ToString();
                    message = UtilityClass.StrFormat("Tutorial Invalid Data ID({0}), Order({1})! conditions container is null or zero-count", IPJKHGDPJFJ, IBCMBJBAJOD);
                    LogClass.DebugLogWarning(message, null);
                }
                else
                {
                    index = 0;
                    do
                    {
                        iVar1 = this.mConditions.Count;
                        if ((iVar1) <= (index))
                        {
                            return true;
                        }
                        pDVar2 = this.mConditions[index];
                        uVar3 = pDVar2.IsMatch();
                        index = (index) + (1);
                    } while (uVar3);
                }
                return false;
            }

        }

        public class Pack
        {
            public List<Step> mSteps;
            private bool _ICAGEGJGKPO_k__BackingField;

            public Step CheckHeader
            {
                get
                {
                    if (mSteps.Count < 1) return null;
                    return mSteps[0];
                }
            }

            public bool IsClosed
            {
                get => this._ICAGEGJGKPO_k__BackingField;
                set => this._ICAGEGJGKPO_k__BackingField = value;
            }

            public bool IsRepeat
            {
                get
                {
                    Step pCVar1;
                    bool pCVar2 = false;
                    pCVar1 = this.CheckHeader;
                    if ((pCVar1) != (null))
                    {
                        pCVar1 = this.CheckHeader;
                        pCVar2 = (pCVar1.mIsRepeat) != (false);
                    }
                    return pCVar2;
                }
            }

            public Pack()
            {
                this.mSteps = new();
            }

            public Step GetAt(int IDMNGAEOCBB)
            {
                int iVar1;
                Step pCVar2;
                if ((-(1)) < (IDMNGAEOCBB))
                {
                    iVar1 = this.mSteps.Count;
                    if ((IDMNGAEOCBB) < (iVar1))
                    {
                        if ((this.mSteps) != (null))
                        {
                            pCVar2 = this.mSteps[IDMNGAEOCBB];
                            return pCVar2;
                        }
                    }
                }
                return null;
            }

            public bool IsMatch()
            {
                Step pCVar2;

                if (this._ICAGEGJGKPO_k__BackingField == false && CheckHeader != null)
                {
                    pCVar2 = CheckHeader;
                    if (pCVar2.IsMatchs()) return true;
                }

                return false;
            }

            public void Release()
            {
                int iVar1;
                int index;
                List<Step> this_00;
                index = 0;
                while (true)
                {
                    iVar1 = this.mSteps.Count;
                    this_00 = this.mSteps;
                    if ((this_00) == (null))
                    {
                        break;
                    }
                    if ((iVar1) <= (index))
                    {
                        this_00.Clear();
                        return;
                    }
                    this_00[index] = null;
                    index = (index) + (1);
                }
            }

            public void Add(TutorialTableStr FPFPKMALOOM)
            {
                int iVar1;
                Step this_02;
                List<Step> this_03;
                List<Step> this_04;
                TutorialTableStr GStack_1c0;
                TutorialTableStr auStack_100;

                auStack_100 = FPFPKMALOOM;
                this_04 = this.mSteps;
                iVar1 = this_04.FindIndex((LBMMGPPOFME) => auStack_100.mID == LBMMGPPOFME.mID && auStack_100.mOrder == LBMMGPPOFME.mOrder);
                if ((iVar1) < (0))
                {
                    this_03 = this.mSteps;
                    GStack_1c0 = auStack_100;
                    this_02 = new(GStack_1c0);
                    this_03.Add(this_02);
                }
                return;
            }

        }
    }
}