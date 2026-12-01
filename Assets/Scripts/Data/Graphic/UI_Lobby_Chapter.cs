using System;
using System.Collections.Generic;
using Tutorial;
using static GameDefine;

public class UI_Lobby_Chapter
{
    public bool IsOpen_Contents(ChapterStr PGMCCKBHNJN)
    {
        bool bVar1;
        ChapterStr GStack_240;
        ChapterStr GStack_1b8;
        ChapterStr GStack_130;
        ChapterStr GStack_a8;

        GStack_a8 = PGMCCKBHNJN;
        bVar1 = this.IsOpen_Condition(GStack_a8);
        if (bVar1)
        {
            GStack_130 = PGMCCKBHNJN;
            bVar1 = this.IsOpen_Level(GStack_130);
            if (bVar1)
            {
                GStack_1b8 = PGMCCKBHNJN;
                bVar1 = this.IsOpen_AwakenDungeon(GStack_1b8);
                if (bVar1)
                {
                    GStack_240 = PGMCCKBHNJN;
                    bVar1 = this.IsOpen_GuildWar(GStack_240);
                    return bVar1;
                }
            }
        }
        return false;
    }

    public bool IsOpen_Condition(ChapterStr PGMCCKBHNJN)
    {
        bool bVar1;
        int iVar2;
        TableManager this_00;
        List<StageStr> this_01;
        GameInfo this_02;
        StageStr GStack_128;

        this_00 = TableManager.Instance;
        this_01 = this_00.GetStageList(PGMCCKBHNJN.mID);
        if ((this_01) != (null))
        {
            iVar2 = this_01.Count;
            if ((iVar2) < (1))
            {
                return false;
            }
            else
            {
                GStack_128 = this_01[0];
                this_02 = GameInfo.Instance;
                bVar1 = this_02.IsClearedStage(GStack_128.mOpen_condition, true);
                return bVar1;
            }
        }
        return false;
    }

    public void SelectChapter(ChapterType EODEHPPLFGM, bool CAAEMJPJKCJ, bool NEGGNPDOLKN)
    {
        switch (EODEHPPLFGM)
        {
            case ChapterType.NormalBattle:
                this.Goto_NormalBattle(CAAEMJPJKCJ, NEGGNPDOLKN);
                break;
            case ChapterType.Equipment:
                this.Goto_Equipment(false, NEGGNPDOLKN);
                break;
            case ChapterType.Awaken_Material:
                this.Goto_Awaken_Material(CAAEMJPJKCJ, NEGGNPDOLKN);
                break;
            case ChapterType.PVP:
            case ChapterType.Rival:
                this.Goto_Pvp(CAAEMJPJKCJ, NEGGNPDOLKN);
                break;
            case ChapterType.RealTime_PVP:
                this.Goto_RealTime_PVP(false, NEGGNPDOLKN);
                break;
            case ChapterType.Evolution_Material:
            case ChapterType.Legend_Material:
                this.Goto_Evolution_Material(false, NEGGNPDOLKN);
                break;
            case ChapterType.Cronous:
                this.Goto_Cronous(CAAEMJPJKCJ, NEGGNPDOLKN);
                break;
            case ChapterType.Week:
                this.Goto_Weekly(CAAEMJPJKCJ, NEGGNPDOLKN);
                break;
            case ChapterType.GuildWarStone:
                this.Goto_GuildWar(CAAEMJPJKCJ, NEGGNPDOLKN);
                break;
            case ChapterType.Event:
                this.Goto_Event(CAAEMJPJKCJ, NEGGNPDOLKN);
                break;
            case ChapterType.World_Boss:
                this.Goto_WorldBoss(CAAEMJPJKCJ, NEGGNPDOLKN);
                break;
            case ChapterType.World_Boss_Attack:
                this.Goto_WorldBossAttack(CAAEMJPJKCJ, NEGGNPDOLKN);
                break;
        }
        Flag.CurrentChapterType = EODEHPPLFGM;
        return;
    }

    public bool IsOpen_AwakenDungeon(ChapterStr PGMCCKBHNJN)
    {
        bool bVar1;
        GameInfo pPVar2;

        if ((PGMCCKBHNJN.mType) == ChapterType.Awaken_Material)
        {
            pPVar2 = GameInfo.Instance;
            bVar1 = (pPVar2.mIsOpenAwakenDungeon) != (false);
        }
        else
        {
            bVar1 = true;
        }
        return bVar1;
    }

    public bool IsOpen_GuildWar(ChapterStr PGMCCKBHNJN)
    {
        bool bVar1;
        UserInfo this_00;
        GuildUserObj GStack_98;

        if (PGMCCKBHNJN.mType == ChapterType.GuildWarStone || PGMCCKBHNJN.mType == ChapterType.GuildWarGod)
        {
            this_00 = UserInfo.Instance;
            GStack_98 = this_00.mGuildUserInfo;
            bVar1 = (GStack_98.mGuildUID) != (0);
        }
        else
        {
            bVar1 = true;
        }
        return bVar1;
    }

    public bool IsOpen_Level(ChapterStr PGMCCKBHNJN)
    {
        int iVar1;
        TableManager this_00;
        List<StageStr> this_01;
        UserInfo this_02;
        UserInfoObj GStack_1f0;
        StageStr GStack_128;

        this_00 = TableManager.Instance;
        this_01 = this_00.GetStageList(PGMCCKBHNJN.mID);
        if ((this_01) != (null))
        {
            iVar1 = this_01.Count;
            if ((iVar1) < (1))
            {
                return false;
            }
            else
            {
                GStack_128 = this_01[0];
                this_02 = UserInfo.Instance;
                GStack_1f0 = this_02.UserInfoObj;
                return (GStack_128.mOpen_condition_level) <= (GStack_1f0.mLevel);
            }
        }
        return false;
    }

    public void Goto_Awaken_Material(bool CAAEMJPJKCJ, bool NEGGNPDOLKN)
    {
        bool bVar1;
        TableManager pTVar2;
        GameInfo this_01;
        string NIALLLEJJJA;
        CommonMessageBox this_02;
        UPSceneManager this_03;
        ChapterStr PGMCCKBHNJN;
        ChapterStr GStack_160;

        pTVar2 = TableManager.Instance;
        GStack_160 = pTVar2.GetChapter(GameDefine.ChapterType.Awaken_Material, GameDefine.ChapterIndex.None, GameDefine.ComplexType.NONE);
        var auStack_d8 = GStack_160;
        var GStack_1e8 = GStack_160;
        bVar1 = this.IsOpen_Condition(GStack_1e8);
        if (bVar1)
        {
            var GStack_270 = auStack_d8;
            PGMCCKBHNJN = GStack_270;
            bVar1 = this.IsOpen_Level(PGMCCKBHNJN);
            if (bVar1)
            {
                this_01 = GameInfo.Instance;
                if ((this_01.mIsOpenAwakenDungeon) == (false))
                {
                    this.ShowNotValidGrade();
                }
                else
                {
                    if (NEGGNPDOLKN)
                    {
                        this_03 = UPSceneManager.Instance;
                        // binds CAAEMJPJKCJ, UI_Lobby_Chapter_c__Goto_Awaken_Material_b__11_0
                        this_03.BeginFade(() =>
                        {
                            UI_Lobby_Chapter_c__Goto_Awaken_Material_b__11_0(CAAEMJPJKCJ);
                        }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                    }
                    else
                    {
                        UI_Lobby_Chapter_c__Goto_Awaken_Material_b__11_0(CAAEMJPJKCJ);
                    }
                }
            }
            else
            {
                this.ShowNotEnoughLevel(auStack_d8);
            }
        }
        else
        {
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("selectstage_0203");
            this_02 = CommonMessageBox.Instance;
            this_02.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        }
        return;
    }

    private void UI_Lobby_Chapter_c__Goto_Awaken_Material_b__11_0(bool MOAOLPHMFKG)
    {
        UIManager this_00;
        this_00 = UIManager.Instance;
        this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Dungeon_Awaken);
        SoundHelper.Play("bg_adventure", 0.0f);
        return;
    }

    public void Goto_Equipment(bool CAAEMJPJKCJ, bool NEGGNPDOLKN)
    {
        bool bVar1;
        TableManager pTVar2;
        UPSceneManager this_00;
        string NIALLLEJJJA;
        CommonMessageBox this_01;
        ChapterStr GStack_2e8;
        ChapterStr GStack_260;
        ChapterStr GStack_1d8;
        ChapterStr GStack_150;

        pTVar2 = TableManager.Instance;
        GStack_150 = pTVar2.GetChapter(ChapterType.Equipment, ChapterIndex.Chapter1, ComplexType.NONE);
        var auStack_c8 = GStack_150;
        GStack_1d8 = GStack_150;
        bVar1 = this.IsOpen_Condition(GStack_1d8);
        if (bVar1)
        {
            GStack_260 = auStack_c8;
            bVar1 = this.IsOpen_Level(GStack_260);
            if (bVar1)
            {
                if (NEGGNPDOLKN)
                {
                    this_00 = UPSceneManager.Instance;
                    this_00.BeginFade(() =>
                    {
                        UIManager this_00;

                        this_00 = UIManager.Instance;
                        this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Dungeon_Equip);
                        SoundHelper.Play("bg_adventure", 0.0f);
                        return;
                    }, 0.1f, false, ELOADING_DESCRIPTION_TYPE.NONE);
                }
                else
                {
                    var this_02 = UIManager.Instance;
                    this_02.CreateMainUI(UIManager.eMAIN_UI.UI_Dungeon_Equip);
                    SoundHelper.Play("bg_adventure", 0.0f);
                }
            }
            else
            {
                GStack_2e8 = auStack_c8;
                this.ShowNotEnoughLevel(GStack_2e8);
            }
        }
        else
        {
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("selectstage_0205");
            this_01 = CommonMessageBox.Instance;
            this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        }
        return;
    }

    public void Goto_Cronous(bool CAAEMJPJKCJ, bool NEGGNPDOLKN)
    {
        bool bVar1;
        TableManager pTVar2;
        UPSceneManager this_02;
        string NIALLLEJJJA;
        CommonMessageBox this_03;
        ChapterStr GStack_2e8;
        ChapterStr GStack_260;
        ChapterStr GStack_1d8;
        ChapterStr GStack_150;
        
        var isReady = CAAEMJPJKCJ;
        pTVar2 = TableManager.Instance;
        GStack_150 = pTVar2.GetChapter(ChapterType.Cronous, ChapterIndex.None, ComplexType.NORMAL);
        var auStack_c8 = GStack_150;
        GStack_1d8 = GStack_150;
        bVar1 = this.IsOpen_Condition(GStack_1d8);
        if (bVar1)
        {
            GStack_260 = auStack_c8;
            bVar1 = this.IsOpen_Level(GStack_260);
            if (bVar1)
            {
                if (NEGGNPDOLKN)
                {
                    this_02 = UPSceneManager.Instance;
                    this_02.BeginFade(() =>
                    {
                        bool bVar2;
                        UIManager this_00;
                        UI_Cronous this_01;

                        this_00 = UIManager.Instance;
                        this_01 = this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Cronous) as UI_Cronous;
                        bVar2 = this_01 != null;
                        if ((bVar2) && ((isReady) != (false)))
                        {
                            this_01.SetReady();
                        }
                        SoundHelper.Play("bg_adventure", 0.0f);
                        return;
                    }, 0.1f, false, ELOADING_DESCRIPTION_TYPE.NONE);
                }
                else
                {
                    bool bVar2;
                    UIManager this_00;
                    UI_Cronous this_01;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Cronous) as UI_Cronous;
                    bVar2 = this_01 != null;
                    if ((bVar2) && ((isReady) != (false)))
                    {
                        this_01.SetReady();
                    }
                    SoundHelper.Play("bg_adventure", 0.0f);
                    return;
                }
            }
            else
            {
                GStack_2e8 = auStack_c8;
                this.ShowNotEnoughLevel(GStack_2e8);
            }
        }
        else
        {
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("selectstage_0207");
            this_03 = CommonMessageBox.Instance;
            this_03.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        }
        return;
    }

    public void Goto_Evolution_Material(bool CAAEMJPJKCJ, bool NEGGNPDOLKN)
    {
        bool bVar1;
        TableManager pTVar2;
        UPSceneManager this_00;
        string NIALLLEJJJA;
        CommonMessageBox this_01;
        ChapterStr GStack_2e8;
        ChapterStr GStack_260;
        ChapterStr GStack_1d8;
        ChapterStr GStack_150;

        pTVar2 = TableManager.Instance;
        GStack_150 = pTVar2.GetChapter(ChapterType.Evolution_Material, ChapterIndex.None, ComplexType.NONE);
        var auStack_c8 = GStack_150;
        GStack_1d8 = GStack_150;
        bVar1 = this.IsOpen_Condition(GStack_1d8);
        if (bVar1)
        {
            GStack_260 = auStack_c8;
            bVar1 = this.IsOpen_Level(GStack_260);
            if (bVar1)
            {
                if (NEGGNPDOLKN)
                {
                    this_00 = UPSceneManager.Instance;
                    this_00.BeginFade(() =>
                    {
                        UIManager this_00;

                        this_00 = UIManager.Instance;
                        this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Dungeon_Evolution);
                        SoundHelper.Play("bg_adventure", 0.0f);
                        return;
                    }, 0.1f, false, ELOADING_DESCRIPTION_TYPE.NONE);
                }
                else
                {
                    var this_02 = UIManager.Instance;
                    this_02.CreateMainUI(UIManager.eMAIN_UI.UI_Dungeon_Evolution);
                    SoundHelper.Play("bg_adventure", 0.0f);
                    return;
                }
            }
            else
            {
                GStack_2e8 = auStack_c8;
                this.ShowNotEnoughLevel(GStack_2e8);
            }
        }
        else
        {
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("selectstage_0201");
            this_01 = CommonMessageBox.Instance;
            this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        }
        return;
    }

    public void Goto_GuildWar(bool CAAEMJPJKCJ, bool NEGGNPDOLKN)
    {
        throw new NotImplementedException();
    }

    public void Goto_Event(bool CAAEMJPJKCJ, bool NEGGNPDOLKN)
    {
        UPSceneManager this_02;
        
        var isReady = CAAEMJPJKCJ;
        if (!(NEGGNPDOLKN))
        {
            GameInfo this_00;
            UIManager this_01;

            this_00 = GameInfo.Instance;
            this_00.NeedOpenReady = (isReady) != (false);
            this_01 = UIManager.Instance;
            this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Dungeon_Event);
            SoundHelper.Play("bg_adventure", 0.0f);
            return;
        }
        this_02 = UPSceneManager.Instance;
        this_02.BeginFade(() =>
        {
            GameInfo this_00;
            UIManager this_01;

            this_00 = GameInfo.Instance;
            this_00.NeedOpenReady = (isReady) != (false);
            this_01 = UIManager.Instance;
            this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Dungeon_Event);
            SoundHelper.Play("bg_adventure", 0.0f);
            return;
        }, 0.1f, false, ELOADING_DESCRIPTION_TYPE.NONE);
        return;
    }

    public void Goto_Pvp(bool CAAEMJPJKCJ, bool NEGGNPDOLKN)
    {
        bool bVar1;
        TableManager pTVar2;
        UPSceneManager this_02;
        string NIALLLEJJJA;
        CommonMessageBox this_03;
        ChapterStr GStack_2e8;
        ChapterStr GStack_260;
        ChapterStr GStack_1d8;
        ChapterStr GStack_150;
        
        var isReady = CAAEMJPJKCJ;
        pTVar2 = TableManager.Instance;
        GStack_150 = pTVar2.GetChapter(ChapterType.PVP, ChapterIndex.None, ComplexType.NONE);
        var auStack_c8 = GStack_150;
        GStack_1d8 = GStack_150;
        bVar1 = this.IsOpen_Condition(GStack_1d8);
        if (bVar1)
        {
            GStack_260 = auStack_c8;
            bVar1 = this.IsOpen_Level(GStack_260);
            if (bVar1)
            {
                if (NEGGNPDOLKN)
                {
                    this_02 = UPSceneManager.Instance;
                    this_02.BeginFade(() =>
                    {
                        PvPManager this_00;

                        this_00 = PvPManager.Instance;
                        this_00.ShowPvpUI((isReady) != (false));
                        return;
                    }, 0.1f, false, ELOADING_DESCRIPTION_TYPE.NONE);
                }
                else
                {
                    PvPManager this_00;

                    this_00 = PvPManager.Instance;
                    this_00.ShowPvpUI((isReady) != (false));
                    return;
                }
            }
            else
            {
                GStack_2e8 = auStack_c8;
                this.ShowNotEnoughLevel(GStack_2e8);
            }
        }
        else
        {
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("selectstage_0202");
            this_03 = CommonMessageBox.Instance;
            this_03.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        }
        return;
    }

    public void Goto_RealTime_PVP(bool CAAEMJPJKCJ, bool NEGGNPDOLKN)
    {
        throw new NotImplementedException();
    }

    public void Goto_Weekly(bool CAAEMJPJKCJ, bool NEGGNPDOLKN)
    {
        bool bVar1;
        TableManager pTVar2;
        UPSceneManager this_02;
        string NIALLLEJJJA;
        CommonMessageBox this_03;
        ChapterStr GStack_2e8;
        ChapterStr GStack_260;
        ChapterStr GStack_1d8;
        ChapterStr GStack_150;

        var isReady = CAAEMJPJKCJ;
        pTVar2 = TableManager.Instance;
        GStack_150 = pTVar2.GetChapter(ChapterType.Week, ChapterIndex.None, ComplexType.NONE);
        var auStack_c8 = GStack_150;
        GStack_1d8 = GStack_150;
        bVar1 = this.IsOpen_Condition(GStack_1d8);
        if (bVar1)
        {
            GStack_260 = auStack_c8;
            bVar1 = this.IsOpen_Level(GStack_260);
            if (bVar1)
            {
                if (NEGGNPDOLKN)
                {
                    this_02 = UPSceneManager.Instance;
                    this_02.BeginFade(() =>
                    {
                        GameInfo this_00;
                        UIManager this_01;

                        this_00 = GameInfo.Instance;
                        this_00.NeedOpenReady = (isReady) != (false);
                        this_01 = UIManager.Instance;
                        this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Dungeon_Week);
                        SoundHelper.Play("bg_adventure", 0.0f);
                        return;
                    }, 0.1f, false, ELOADING_DESCRIPTION_TYPE.NONE);
                }
                else
                {
                    GameInfo this_00;
                    UIManager this_01;

                    this_00 = GameInfo.Instance;
                    this_00.NeedOpenReady = (isReady) != (false);
                    this_01 = UIManager.Instance;
                    this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Dungeon_Week);
                    SoundHelper.Play("bg_adventure", 0.0f);
                    return;
                }
            }
            else
            {
                GStack_2e8 = auStack_c8;
                this.ShowNotEnoughLevel(GStack_2e8);
            }
        }
        else
        {
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("selectstage_0203");
            this_03 = CommonMessageBox.Instance;
            this_03.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        }
        return;
    }

    public void Goto_WorldBoss(bool CAAEMJPJKCJ, bool NEGGNPDOLKN)
    {
        bool bVar1;
        TableManager pTVar2;
        UPSceneManager this_03;
        string NIALLLEJJJA;
        CommonMessageBox this_04;
        ChapterStr GStack_150;
        ChapterStr GStack_c8;

        var isReady = CAAEMJPJKCJ;
        pTVar2 = TableManager.Instance;
        GStack_c8 = pTVar2.GetChapter(ChapterType.World_Boss, ChapterIndex.None, ComplexType.NONE);
        GStack_150 = GStack_c8;
        bVar1 = this.IsOpen_Condition(GStack_150);
        if (bVar1)
        {
            if (NEGGNPDOLKN)
            {
                this_03 = UPSceneManager.Instance;
                this_03.BeginFade(() =>
                {
                    GameInfo this_00;
                    UIManager this_01;
                    UI_WorldBoss this_02;
                    WorldBossManager pAVar2;

                    this_00 = GameInfo.Instance;
                    this_00.NeedOpenReady = (isReady) != (false);
                    this_01 = UIManager.Instance;
                    this_02 = this_01.CreateMainUI(UIManager.eMAIN_UI.UI_WorldBoss) as UI_WorldBoss;
                    pAVar2 = WorldBossManager.Instance;
                    this_02.Init(pAVar2.mDicWorldBossMainRecv);
                    return;
                }, 0.1f, false, ELOADING_DESCRIPTION_TYPE.NONE);
            }
            else
            {
                GameInfo this_00;
                UIManager this_01;
                UI_WorldBoss this_02;
                WorldBossManager pAVar2;

                this_00 = GameInfo.Instance;
                this_00.NeedOpenReady = (isReady) != (false);
                this_01 = UIManager.Instance;
                this_02 = this_01.CreateMainUI(UIManager.eMAIN_UI.UI_WorldBoss) as UI_WorldBoss;
                pAVar2 = WorldBossManager.Instance;
                this_02.Init(pAVar2.mDicWorldBossMainRecv);
                return;
            }
        }
        else
        {
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("selectstage_0211");
            this_04 = CommonMessageBox.Instance;
            this_04.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        }
        return;
    }

    public void Goto_WorldBossAttack(bool CAAEMJPJKCJ, bool NEGGNPDOLKN)
    {
        bool bVar1;
        TableManager pTVar2;
        UPSceneManager this_03;
        string NIALLLEJJJA;
        CommonMessageBox this_04;
        ChapterStr GStack_150;
        ChapterStr GStack_c8;
        
        var isReady = CAAEMJPJKCJ;
        pTVar2 = TableManager.Instance;
        GStack_c8 = pTVar2.GetChapter(ChapterType.World_Boss, ChapterIndex.None, ComplexType.NONE);
        GStack_150 = GStack_c8;
        bVar1 = this.IsOpen_Condition(GStack_150);
        if (bVar1)
        {
            if (NEGGNPDOLKN)
            {
                this_03 = UPSceneManager.Instance;
                this_03.BeginFade(() =>
                {
                    GameInfo this_00;
                    UIManager this_01;
                    UI_WorldBoss_Attack this_02;
                    WorldBossAttackManager pAVar2;

                    this_00 = GameInfo.Instance;
                    this_00.NeedOpenReady = (isReady) != (false);
                    this_01 = UIManager.Instance;
                    this_02 = this_01.CreateMainUI(UIManager.eMAIN_UI.UI_WorldBoss_Attack) as UI_WorldBoss_Attack;
                    pAVar2 = WorldBossAttackManager.Instance;
                    this_02.Init(pAVar2.mDicWorldBossAttackMainRecv);
                    return;
                }, 0.1f, false, ELOADING_DESCRIPTION_TYPE.NONE);
            }
            else
            {
                GameInfo this_00;
                UIManager this_01;
                UI_WorldBoss_Attack this_02;
                WorldBossAttackManager pAVar2;

                this_00 = GameInfo.Instance;
                this_00.NeedOpenReady = (isReady) != (false);
                this_01 = UIManager.Instance;
                this_02 = this_01.CreateMainUI(UIManager.eMAIN_UI.UI_WorldBoss_Attack) as UI_WorldBoss_Attack;
                pAVar2 = WorldBossAttackManager.Instance;
                this_02.Init(pAVar2.mDicWorldBossAttackMainRecv);
                return;
            }
        }
        else
        {
            pTVar2 = TableManager.Instance;
            NIALLLEJJJA = pTVar2.GetDescription("selectstage_0211");
            this_04 = CommonMessageBox.Instance;
            this_04.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        }
        return;
    }

    public void Goto_NormalBattle(bool CAAEMJPJKCJ, bool NEGGNPDOLKN)
    {
        UPSceneManager this_02;

        if (!(NEGGNPDOLKN))
        {
            this._Goto_NormalBattle_b__0(CAAEMJPJKCJ);
            return;
        }
        this_02 = UPSceneManager.Instance;
        // binds CAAEMJPJKCJ
        this_02.BeginFade(() => _Goto_NormalBattle_b__0(CAAEMJPJKCJ), 0.1f, true, GameDefine.ELOADING_DESCRIPTION_TYPE.WORLD_MAP);
        return;
    }

    public void _Goto_NormalBattle_b__0(bool isReady)
    {
        bool bVar3;
        ComplexType LNIJFEPBLEF;
        TableManager this_00;
        GameInfo pGVar4;
        UIManager this_01;
        UI_WorldMap this_02;
        GameDefine.ChapterGroup LNENGBAHBKI;
        StageStr GStack_330;
        ChapterStr GStack_238;
        StageStr GStack_1b0;
        ChapterStr GStack_b8;

        if ((LocalPlayerData.mSeason2) == (false))
        {
            this_00 = TableManager.Instance;
            bVar3 = this_00.IsBlockedFunctionControl("season2map");
            if (!(bVar3))
            {
                bVar3 = EditorGameOption.IsSeason2Story;
                if (bVar3)
                {
                    pGVar4 = GameInfo.Instance;
                    LNENGBAHBKI = GameDefine.ChapterGroup.ChapterGroup2;
                }
                else
                {
                    pGVar4 = GameInfo.Instance;
                    LNENGBAHBKI = GameDefine.ChapterGroup.ChapterGroup1;
                }
                pGVar4.CurrentChapterGroup = LNENGBAHBKI;
            }
        }
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateMainUI(UIManager.eMAIN_UI.UI_WorldMap) as UI_WorldMap;
        bVar3 = this_02 != null;
        if ((bVar3) && ((isReady) != (false)))
        {
            pGVar4 = GameInfo.Instance;
            GStack_b8 = pGVar4.CurrentChapter;
            pGVar4 = GameInfo.Instance;
            GStack_1b0 = pGVar4.CurrentStage;
            pGVar4 = GameInfo.Instance;
            LNIJFEPBLEF = pGVar4.CurrentComplex;
            GStack_238 = GStack_b8;
            GStack_330 = GStack_1b0;
            this_02.SelectStage(GStack_238, GStack_330, LNIJFEPBLEF);
        }
        SoundHelper.Play("bg_adventure", 0.0f);
        return;
    }

    public void ShowNotEnoughLevel(ChapterStr PGMCCKBHNJN)
    {
        TableManager pTVar2;
        List<StageStr> this_00;
        CommonMessageBox this_01;
        string pSVar3;
        int local_13c;
        StageStr GStack_138;

        pTVar2 = TableManager.Instance;
        this_00 = pTVar2.GetStageList(PGMCCKBHNJN.mID);
        if (((this_00) != (null)) && 0 < this_00.Count)
        {
            GStack_138 = this_00[0];
            this_01 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetDescription("lack_level_dungeon_enter");
            local_13c = GStack_138.mOpen_condition_level;
            pSVar3 = UtilityClass.StrFormat(pSVar3, local_13c);
            this_01.ShowOk(pSVar3, string.Empty, string.Empty, null);
        }
        return;
    }

    public void ShowNotValidGrade()
    {
        CommonMessageBox this_00;
        TableManager this_01;
        string NIALLLEJJJA;

        this_00 = CommonMessageBox.Instance;
        this_01 = TableManager.Instance;
        NIALLLEJJJA = this_01.GetDescription("lack_grade_dungeon_enter");
        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }
}