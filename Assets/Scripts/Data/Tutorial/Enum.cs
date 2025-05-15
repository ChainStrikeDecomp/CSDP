namespace Tutorial
{
    public class Enum
    {
        public enum InputType
        {
            None = 0,
            Click = 1,
            LongTouch = 2,
            Release = 3,
            FlickDown = 4,
            FlickUp = 5,
            NoMessage = 6
        }

        public enum UIFocusType
        {
            None = 0,
            Area = 1,
            Brim = 2,
            Tile = 3,
            MultiBrim = 4,
            ObjAtoZBrim = 5,
            ObjAtoZBrimOverSize = 6
        }

        public enum IndicatorType
        {
            None = 0,
            Touch = 1,
            LongTouch = 2
        }

        public enum Condtion
        {
            title_scene = 0,
            battle_scene_value = 1,
            lobby_scene = 2,
            guild_lobby_scene = 3,
            login_success = 4,
            battle_start = 5,
            battle_result_value = 6,
            ui_open_reward_value = 7,
            ui_open_enchant_value = 8,
            return_my_turn = 9,
            ui_open_summon = 10,
            summon_success = 11,
            ui_open_stageselect = 12,
            ui_open_battleready = 13,
            ui_open_guild_battleready_value = 14,
            ui_open_guildwar_battle_ready_value = 15,
            ui_open_equipment = 16,
            chapter_id_value = 17,
            stage_id_value = 18,
            after_stage_value = 19,
            move_anim_end = 20,
            ui_open_guardian = 21,
            ui_open_equipment_enchant = 22,
            ui_open_guardian_enchant = 23,
            ui_open_guardian_enchant_list = 24,
            ui_open_guardian_evolution = 25,
            ui_open_guardian_awaken = 26,
            ui_open_challenge_value = 27,
            round_start_value = 28,
            char_damaged = 29,
            char_arrive_value = 30,
            char_coopattack = 31,
            char_kill = 32,
            return_enemy_turn = 33,
            enemy_alone = 34,
            char_boss = 35,
            char_injured_value = 36,
            have_leader_char = 37,
            active_leaderskill = 38,
            end_powerup = 39,
            end_evolution = 40,
            ui_open_guardian_transcend = 41,
            ready_transcend = 42,
            end_relics_open_event = 43,
            lobby_page_value = 44,
            is_clear_tutorial_id_value = 45,
            is_auto_active_value = 46,
            ui_open_achevement = 47,
            ui_open_quest = 48,
            ui_open_training_mission = 49,
            ui_open_combination = 50,
            ui_open_nexus_popup = 51,
            ui_open_menu = 52,
            ui_open_book = 53,
            ui_open_book_info_popup = 54,
            is_clear_stage_id_value = 55,
            is_join_guild = 56,
            ui_open_guild_reservation_ready = 57,
            ui_close_guildwar_season_fin = 58,
            ui_open_guildwar_defense = 59,
            ui_open_guildwar_offense = 60,
            is_target_stage_in_battle_value = 61,
            ui_open_main = 62,
            ui_open_sub = 63,
            ui_not_open_sub = 64,
            is_open_contents = 65,
            is_active_object = 66,
            ui_tab_type = 67
        }

        public enum Action
        {
            openning_battle_value = 0,
            set_valid_tile_value = 1,
            set_enchant_value = 2,
            set_equipment_value = 3,
            do_clear_reward = 4,
            do_clear_value = 5,
            set_delay_value = 6,
            reward = 7,
            battle_option_ui_value = 8,
            remove_user_placement_character = 9,
            set_pause_value = 10,
            defeatguide_ui_value = 11,
            failed_step_value = 12,
            next_tutorial_value = 13,
            lobby_goto_contents = 14,
            lobby_move_page_value = 15,
            set_speech_delay_value = 16,
            goal_marker_value = 17,
            char_lock_value = 18,
            goto_stage_value = 19,
            auto_battle_off = 20,
            repeat_tutorial_value = 21,
            set_battle_stop = 22,
            set_battle_resume = 23,
            show_vfx_value = 24,
            show_ui_vfx_value = 25,
            select_representative = 26,
            init_value = 27
        }
    }
}