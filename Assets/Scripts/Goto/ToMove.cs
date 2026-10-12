using System;
using Tutorial;
using UnityEngine;
using static GameDefine;
using static UIManager;
using static UPSceneManager;

namespace Goto
{
    public class ToMove : SingletonT<ToMove>
    {
        private ActionPack HAJFLIPGIGM;
        private static bool _KJGFPCJKOAM_k__BackingField;
        private static bool _FCJPNGBHKLG_k__BackingField;
        private static bool _MGABOHBFIAK_k__BackingField;
        private static bool _HDPHDCOGCID_k__BackingField;

        public struct ActionPack
        {
            public Type mType;
            public int mValue1;
            public int mValue2;
        }

        public static bool IsOpenPVPShop { get => _FCJPNGBHKLG_k__BackingField; set => _FCJPNGBHKLG_k__BackingField = value; }
        public static bool IsOpenCronousShop { get => _MGABOHBFIAK_k__BackingField; set => _MGABOHBFIAK_k__BackingField = value; }
        public static bool IsRunning { get => _KJGFPCJKOAM_k__BackingField; }
        public static bool HasGotoInfo { 
            get
            {
                bool bVar2;
                ToMove pPVar4;

                pPVar4 = ToMove.Instance;
                if ((pPVar4.HAJFLIPGIGM.mType) < Type.StageReady)
                {
                    bVar2 = false;
                }
                else
                {
                    bVar2 = (pPVar4.HAJFLIPGIGM.mType) < Type.MAX;
                }
                return bVar2;
            } 
        }

        public static void Clear()
        {
            ToMove pPVar1;
            pPVar1 = ToMove.Instance;
            pPVar1.HAJFLIPGIGM.mValue2 = 0;
            pPVar1.HAJFLIPGIGM.mType = 0;
            pPVar1.HAJFLIPGIGM.mValue1 = 0;
            ToMove._MGABOHBFIAK_k__BackingField = false;
            ToMove._FCJPNGBHKLG_k__BackingField = false;
            return;
        }

        public static ActionPack GetData()
        {
            ToMove pPVar2;
            ActionPack pIVar3;

            if ((ToMove._HDPHDCOGCID_k__BackingField) == (false))
            {
                pPVar2 = ToMove.Instance;
                pIVar3 = pPVar2.HAJFLIPGIGM;
            }
            else
            {
                pPVar2 = ToMove.Instance;
                pIVar3 = pPVar2.HAJFLIPGIGM;
                ToMove.Clear();
            }
            return pIVar3;
        }

        public static void Excute(Type OMFLOJFMKNO, bool IDKLHBJGALF, int IGAGNHKLIIK, int MCMPKOODPEA)
        {
            SceneType UVar2;
            ToMove pPVar4;
            UPSceneManager pUVar3;

            ToMove._KJGFPCJKOAM_k__BackingField = true;
            pPVar4 = ToMove.Instance;
            pPVar4.HAJFLIPGIGM.mValue2 = MCMPKOODPEA;
            pPVar4.HAJFLIPGIGM.mType = OMFLOJFMKNO;
            pPVar4.HAJFLIPGIGM.mValue1 = IGAGNHKLIIK;
            ToMove._HDPHDCOGCID_k__BackingField = IDKLHBJGALF;
            pUVar3 = UPSceneManager.Instance;
            if ((pUVar3) != (null))
            {
                UVar2 = pUVar3.CurrentSceneType;
                if ((UVar2) == (UPSceneManager.SceneType.Battle))
                {
                    pUVar3 = UPSceneManager.Instance;
                    pUVar3.ChangeScene(UPSceneManager.SceneType.Lobby, false, null);
                    return;
                }
                pUVar3 = UPSceneManager.Instance;
                if ((pUVar3) != (null))
                {
                    UVar2 = pUVar3.CurrentSceneType;
                    if ((UVar2) != (UPSceneManager.SceneType.Lobby))
                    {
                        return;
                    }
                    pUVar3 = UPSceneManager.Instance;
                    pUVar3.BeginFade(ToMove.TryExcute, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                    return;
                }
            }
        }

        public static void TryExcute()
        {
            int iVar2;
            byte bVar3;
            ushort uVar4;
            bool bVar5;
            ComplexType HHHAAPFAKPI;
            UIManager pUVar6;
            GameInfo pGVar7;
            ToMove pPVar8;
            GuildWarManager pAVar9;
            TableManager pTVar10;
            bool uVar11;
            GameInfo pGVar12;
            ChatManager this_00;
            NetworkManager this_01;
            HttpData BMNGCPCMGPJ;
            Action<Transform> this_02;
            LoadingTimeProfiler pLVar13;
            UI_Char this_03;
            UI_Lobby pUVar14;
            eMAIN_UI JJLNFJCBJMO;
            float LNENGBAHBKI;
            UPSceneManager pUVar14_1;
            ChapterStr GStack_3d0_ch;
            ChapterType tmp_ch;

            Flag.EnumBattleResult = GameDefine.EBATTLE_RESULT_TYPE.NONE;
            pUVar6 = UIManager.Instance;
            var x = pUVar6.GetCurrentMainUI();
            var ui_lobby = x as UI_Lobby;
            bVar5 = x == null;
            if (bVar5)
            {
                ToMove._KJGFPCJKOAM_k__BackingField = false;
                return;
            }
            pGVar7 = GameInfo.Instance;
            StageStr GStack_3d0 = new();
            var GStack_4c8 = GStack_3d0;
            pGVar7.CurrentStage = GStack_4c8;
            pGVar7 = GameInfo.Instance;
            pGVar7.CurrentComplex = GameDefine.ComplexType.NONE;
            pPVar8 = ToMove.Instance;
            switch (pPVar8.HAJFLIPGIGM.mType)
            {
                case Type.Lobby:
                    pAVar9 = GuildWarManager.Instance;
                    if (pAVar9.mIsGuildBattleClickBackButton == false)
                    {
                        pPVar8 = ToMove.Instance;
                        pUVar14 = ui_lobby;
                        if (pPVar8.HAJFLIPGIGM.mValue1 != (2))
                        {
                            pUVar14.SetCameraStateMain();
                            pUVar14_1 = UPSceneManager.Instance;
                            pUVar14_1.EndFade(null, 0.5f);
                            break;
                        }
                        pUVar14.SetCameraStateContents();
                        pUVar14 = ui_lobby;
                        pPVar8 = ToMove.Instance;
                        LNENGBAHBKI = pPVar8.HAJFLIPGIGM.mValue2;
                    }
                    else
                    {
                        pAVar9 = GuildWarManager.Instance;
                        pAVar9.mIsGuildBattleClickBackButton = false;
                        ui_lobby.SetCameraStateContents();
                        pUVar14 = ui_lobby;
                        LNENGBAHBKI = 1.0f;
                    }
                    pUVar14.SetPositionTopAndBottom(LNENGBAHBKI);
                    pUVar14_1 = UPSceneManager.Instance;
                    pUVar14_1.EndFade(null, 0.5f);
                    break;
                default:
                    pUVar14_1 = UPSceneManager.Instance;
                    pUVar14_1.EndFade(null, 0.5f);
                    break;
                case Type.StageReady:
                    pPVar8 = ToMove.Instance;
                    iVar2 = pPVar8.HAJFLIPGIGM.mValue1;
                    pTVar10 = TableManager.Instance;
                    GStack_3d0 = pTVar10.GetStage_1(iVar2);
                    var auStack_158 = GStack_3d0;
                    uVar11 = Inlined.FUN_01b28bac(auStack_158);
                    if (uVar11)
                    {
                        pGVar7 = GameInfo.Instance;
                        pTVar10 = TableManager.Instance;
                        var GStack_ba8_1 = pTVar10.GetChapter_1(auStack_158.mChapter_id);
                        var GStack_550 = GStack_ba8_1;
                        pGVar7.CurrentChapter = GStack_550;
                        pGVar7 = GameInfo.Instance;
                        GStack_3d0 = new();
                        var GStack_648 = GStack_3d0;
                        pGVar7.CurrentStage = GStack_648;
                        pGVar7 = GameInfo.Instance;
                        pGVar7.CurrentComplex = GameDefine.ComplexType.NONE;
                        pGVar7 = GameInfo.Instance;
                        var GStack_6d0 = pGVar7.CurrentChapter;
                        var GStack_1e0 = GStack_6d0;
                        var pUVar14_b = Inlined.FUN_01a25100(GStack_1e0);
                        if (!pUVar14_b)
                        {
                            break;
                        }
                        pGVar7 = GameInfo.Instance;
                        GStack_3d0_ch = pGVar7.CurrentChapter;
                        if ((GStack_3d0_ch.mType) != (GameDefine.ChapterType.All_Material))
                        {
                            pGVar7 = GameInfo.Instance;
                            GStack_3d0_ch = pGVar7.CurrentChapter;
                            if ((GStack_3d0_ch.mType) != (GameDefine.ChapterType.RealTime_PVP))
                            {
                                pGVar7 = GameInfo.Instance;
                                GStack_3d0 = auStack_158;
                                var GStack_7c8 = GStack_3d0;
                                pGVar7.CurrentStage = GStack_7c8;
                                pGVar7 = GameInfo.Instance;
                                GStack_ba8_1 = pGVar7.CurrentChapter;
                                if ((GStack_ba8_1.mType) == ChapterType.NormalBattle)
                                {
                                    pGVar7 = GameInfo.Instance;
                                    GStack_3d0 = auStack_158;
                                    var GStack_8c0 = GStack_3d0;
                                    pGVar7.CurrentStage = GStack_8c0;
                                    pGVar7 = GameInfo.Instance;
                                    GStack_ba8_1 = pGVar7.CurrentChapter;
                                    LocalPlayerData.SetData_3(LocalPlayerData.Type.LAST_WORLD_MAP_CHAPTER, GStack_ba8_1.mChapter_button);
                                }
                                else
                                {
                                    pGVar7 = GameInfo.Instance;
                                    GStack_3d0 = auStack_158;
                                    var GStack_9b8 = GStack_3d0;
                                    pGVar7.CurrentStage = GStack_9b8;
                                }
                            }
                        }
                        pGVar7 = GameInfo.Instance;
                        GStack_3d0_ch = pGVar7.CurrentChapter;
                        if ((GStack_3d0_ch.mType) != (GameDefine.ChapterType.NormalBattle))
                        {
                            pGVar7 = GameInfo.Instance;
                            GStack_3d0_ch = pGVar7.CurrentChapter;
                            if ((GStack_3d0_ch.mType) != (GameDefine.ChapterType.Cronous))
                            {
                                ui_lobby.SetCameraStateContents();
                                pUVar14 = ui_lobby;
                                pGVar7 = GameInfo.Instance;
                                GStack_3d0_ch = pGVar7.CurrentChapter;
                                bVar5 = true;
                                pUVar14.ClickChapter(GStack_3d0_ch.mType, bVar5, true);
                                break;
                            }
                        }
                        pGVar7 = GameInfo.Instance;
                        pGVar12 = GameInfo.Instance;
                        GStack_3d0_ch = pGVar12.CurrentChapter;
                        pGVar7.CurrentComplex = GStack_3d0_ch.mGrade;
                        pGVar7 = GameInfo.Instance;
                        GStack_ba8_1 = pGVar7.CurrentChapter;
                        if ((GStack_ba8_1.mType) == ChapterType.NormalBattle)
                        {
                            pGVar7 = GameInfo.Instance;
                            HHHAAPFAKPI = pGVar7.CurrentComplex;
                            LocalPlayerData.SetData_3(LocalPlayerData.Type.LAST_WORLD_MAP_COMPLEX, (int)HHHAAPFAKPI);
                        }
                    }
                    ui_lobby.SetCameraStateContents();
                    pUVar14 = ui_lobby;
                    pGVar7 = GameInfo.Instance;
                    GStack_3d0_ch = pGVar7.CurrentChapter;
                    bVar5 = true;
                    pUVar14.ClickChapter(GStack_3d0_ch.mType, bVar5, true);
                    break;
                case Type.Summon:
                    pUVar14 = ui_lobby;
                    pUVar14.ClickSummon();
                    break;
                case Type.Char:
                    pGVar7 = GameInfo.Instance;
                    GStack_3d0_ch = pGVar7.CurrentChapter;
                    switch (GStack_3d0_ch.mType)
                    {
                        case ChapterType.NormalBattle:
                            JJLNFJCBJMO = UIManager.eMAIN_UI.UI_WorldMap;
                            break;
                        case ChapterType.Equipment:
                            JJLNFJCBJMO = UIManager.eMAIN_UI.UI_Dungeon_Equip;
                            break;
                        case ChapterType.Awaken_Material:
                            JJLNFJCBJMO = UIManager.eMAIN_UI.UI_Dungeon_Awaken;
                            break;
                        case ChapterType.PVP:
                        case ChapterType.Rival:
                            JJLNFJCBJMO = UIManager.eMAIN_UI.UI_Pvp;
                            break;
                        default:
                            pLVar13 = LoadingTimeProfiler.Instance;
                            pLVar13.ProfilingLoad("UI_Char Create");
                            pUVar6 = UIManager.Instance;
                            this_03 = pUVar6.CreateMainUI(UIManager.eMAIN_UI.UI_Char) as UI_Char;
                            pTVar10 = TableManager.Instance;
                            bVar5 = pTVar10.IsBlockedFunctionControl("135_7_3");
                            if (!(bVar5))
                            {
                                pPVar8 = ToMove.Instance;
                                iVar2 = pPVar8.HAJFLIPGIGM.mValue1;
                                pPVar8 = ToMove.Instance;
                                this_03.GotoContent(iVar2, pPVar8.HAJFLIPGIGM.mValue2);
                            }
                            pLVar13 = LoadingTimeProfiler.Instance;
                            pLVar13.ProfilingLoad("UI_Char Create");
                            pUVar14_1 = UPSceneManager.Instance;
                            pUVar14_1.EndFade(null, 0.5f);
                            if ((ToMove._HDPHDCOGCID_k__BackingField) == (false))
                            {
                                ToMove.Clear();
                            }
                            ToMove._KJGFPCJKOAM_k__BackingField = false;
                            return;
                        case ChapterType.RealTime_PVP:
                            JJLNFJCBJMO = UIManager.eMAIN_UI.UI_Arena;
                            break;
                        case ChapterType.Evolution_Material:
                        case ChapterType.Legend_Material:
                            JJLNFJCBJMO = UIManager.eMAIN_UI.UI_Dungeon_Evolution;
                            break;
                        case ChapterType.Cronous:
                            JJLNFJCBJMO = UIManager.eMAIN_UI.UI_Cronous;
                            break;
                    }
                    pUVar6 = UIManager.Instance;
                    pUVar6.PushMainUIStack(JJLNFJCBJMO);
                    pLVar13 = LoadingTimeProfiler.Instance;
                    pLVar13.ProfilingLoad("UI_Char Create");
                    pUVar6 = UIManager.Instance;
                    this_03 = pUVar6.CreateMainUI(UIManager.eMAIN_UI.UI_Char) as UI_Char;
                    pTVar10 = TableManager.Instance;
                    bVar5 = pTVar10.IsBlockedFunctionControl("135_7_3");
                    if (!(bVar5))
                    {
                        pPVar8 = ToMove.Instance;
                        iVar2 = pPVar8.HAJFLIPGIGM.mValue1;
                        pPVar8 = ToMove.Instance;
                        this_03.GotoContent(iVar2, pPVar8.HAJFLIPGIGM.mValue2);
                    }
                    pLVar13 = LoadingTimeProfiler.Instance;
                    pLVar13.ProfilingLoad("UI_Char Create");
                    pUVar14_1 = UPSceneManager.Instance;
                    pUVar14_1.EndFade(null, 0.5f);
                    break;
                case Type.Refinery:
                    pUVar14 = ui_lobby;
                    pUVar14.ClickRefinery();
                    break;
                case Type.Community:
                    pUVar14 = ui_lobby;
                    pUVar14.ClickCommunity();
                    break;
                case Type.Collection:
                case Type.COLLECTION_FORUM:
                    pUVar14 = ui_lobby;
                    pUVar14.ClickCollection();
                    break;
                case Type.Shop_Normal:
                    pUVar14 = ui_lobby;
                    pUVar14.ClickShop(UI_Cheat.eTAB.TAB1, false, false);
                    break;
                case Type.StageNotReady:
                    pGVar7 = GameInfo.Instance;
                    GStack_3d0 = new();
                    var GStack_ab0 = GStack_3d0;
                    pGVar7.CurrentStage = GStack_ab0;
                    pTVar10 = TableManager.Instance;
                    pPVar8 = ToMove.Instance;
                    var GStack_ba8 = pTVar10.GetStage_1(pPVar8.HAJFLIPGIGM.mValue1);
                    var auStack_2d8 = GStack_ba8;
                    uVar11 = Inlined.FUN_01b28bac(auStack_2d8);
                    if (uVar11)
                    {
                        pGVar7 = GameInfo.Instance;
                        pTVar10 = TableManager.Instance;
                        GStack_3d0_ch = pTVar10.GetChapter_1(auStack_2d8.mChapter_id);
                        var GStack_c30 = GStack_3d0_ch;
                        pGVar7.CurrentChapter = GStack_c30;
                        pGVar7 = GameInfo.Instance;
                        pGVar7.CurrentComplex = GameDefine.ComplexType.NONE;
                        pGVar7 = GameInfo.Instance;
                        var GStack_ba8_ch = pGVar7.CurrentChapter;
                        if ((GStack_ba8_ch.mType) == ChapterType.NormalBattle)
                        {
                            pGVar7 = GameInfo.Instance;
                            pGVar12 = GameInfo.Instance;
                            GStack_3d0_ch = pGVar12.CurrentChapter;
                            pGVar7.CurrentComplex = GStack_3d0_ch.mGrade;
                        }
                    }
                    pGVar7 = GameInfo.Instance;
                    GStack_3d0_ch = pGVar7.CurrentChapter;
                    pUVar14 = ui_lobby;
                    if ((GStack_3d0_ch.mType) == (GameDefine.ChapterType.Event))
                    {
                        pUVar14.SetCameraStateMain();
                    }
                    else
                    {
                        pUVar14.SetCameraStateContents();
                    }
                    pUVar14 = ui_lobby;
                    pGVar7 = GameInfo.Instance;
                    GStack_3d0_ch = pGVar7.CurrentChapter;
                    bVar5 = false;
                    pUVar14.ClickChapter(GStack_3d0_ch.mType, bVar5, true);
                    break;
                case Type.Shop_Honor:
                    ui_lobby.SetCameraStateContents();
                    ToMove._FCJPNGBHKLG_k__BackingField = true;
                    pUVar14 = ui_lobby;
                    tmp_ch = GameDefine.ChapterType.PVP;
                    bVar5 = false;
                    pUVar14.ClickChapter(tmp_ch, bVar5, true);
                    break;
                case Type.Shop_Cronous:
                    ui_lobby.SetCameraStateContents();
                    ToMove._MGABOHBFIAK_k__BackingField = true;
                    pUVar14 = ui_lobby;
                    tmp_ch = GameDefine.ChapterType.Cronous;
                    bVar5 = false;
                    pUVar14.ClickChapter(tmp_ch, bVar5, true);
                    break;
                case Type.UI_Area:
                    ui_lobby.SetCameraStateContents();
                    pUVar14 = ui_lobby;
                    tmp_ch = GameDefine.ChapterType.RealTime_PVP;
                    bVar5 = false;
                    pUVar14.ClickChapter(tmp_ch, bVar5, true);
                    break;
                case Type.UI_PVP:
                    ui_lobby.SetCameraStateContents();
                    pUVar14 = ui_lobby;
                    tmp_ch = GameDefine.ChapterType.PVP;
                    bVar5 = false;
                    pUVar14.ClickChapter(tmp_ch, bVar5, true);
                    break;
                case Type.UI_LOBBYCHAT:
                    ui_lobby.SetCameraStateMain();
                    this_00 = ChatManager.Instance;
                    this_00.OpenMainUI();
                    pUVar14_1 = UPSceneManager.Instance;
                    pUVar14_1.EndFade(null, 0.5f);
                    break;
                case Type.GUILD_BATTLE:
                    pUVar14 = ui_lobby;
                    pUVar14.ClickGuildWar();
                    break;
                case Type.Shop_Event:
                    ui_lobby.SetCameraStateMain();
                    pUVar14 = ui_lobby;
                    pUVar14.ClickEventShop();
                    break;
                case Type.WORLD_BOSS:
                    this_01 = NetworkManager.Instance;
                    BMNGCPCMGPJ = new HttpData_GetWorldBossMain();
                    bVar5 = this_01.SendPacket(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
                    {
                        WorldBossManager pAVar1;

                        pAVar1 = WorldBossManager.Instance;
                        pAVar1.mDicWorldBossMainRecv = KPKFOPLHEJN;
                        pAVar1 = WorldBossManager.Instance;
                        pAVar1.mVisit = true;
                        ui_lobby.ClickChapter(GameDefine.ChapterType.World_Boss, false, true);
                        return;
                    }, true);
                    break;
                case Type.WORLD_BOSS_ATTACK:
                    this_01 = NetworkManager.Instance;
                    BMNGCPCMGPJ = new HttpData_GetWorldBossAttackMain();
                    bVar5 = this_01.SendPacket(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
                    {
                        WorldBossAttackManager pAVar1;

                        pAVar1 = WorldBossAttackManager.Instance;
                        pAVar1.mDicWorldBossAttackMainRecv = KPKFOPLHEJN;
                        pAVar1 = WorldBossAttackManager.Instance;
                        pAVar1.mVisit = true;
                        ui_lobby.ClickChapter(GameDefine.ChapterType.World_Boss_Attack, false, true);
                        return;
                    }, true);
                    break;
            }
            if ((ToMove._HDPHDCOGCID_k__BackingField) == (false))
            {
                ToMove.Clear();
            }
            ToMove._KJGFPCJKOAM_k__BackingField = false;
            return;
        }

    }
}