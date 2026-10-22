using Story;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Tutorial;
using UnityEngine;
using static GameDefine;
using static Tutorial.Classes;
using static UPResourceManager;
using Enum = Tutorial.Enum;

public class UPTutorialManager : MonoSingletonT<UPTutorialManager>
{
    private SortedDictionary<int, Classes.Pack> FNEDCPPCJAL;
    private UI_Tutorial AAJDGFMBEOC;
    private List<GameDefine.ArrangedChar> BPJDHEGGLDH;
    private int PCMNECMKENM;
    private static int _DMJJDNOFCDN_k__BackingField;
    private int _JOPDAGONPBP_k__BackingField;
    private int _PLLHELAKEAM_k__BackingField;

    public static int SystemDelayValue { get => _DMJJDNOFCDN_k__BackingField; set => _DMJJDNOFCDN_k__BackingField = value; }
    public bool HasTarget
    {
        get
        {
            if (!IsRunning) return false;
            return AAJDGFMBEOC.HasTarget;
        }
    }

    public bool IsRunning
    {
        get => IsReady && AAJDGFMBEOC.IsActive;
    }

    public bool IsReady
    {
        get => AAJDGFMBEOC != null;
    }

    public int CurrentID
    {
        get => PCMNECMKENM;
    }

    public void SetBlock(bool ADKDOLJJAHD)
    {
        bool bVar1;
        bVar1 = this.IsReady;
        if (!(bVar1))
        {
            return;
        }
        this.AAJDGFMBEOC.SetBlock(ADKDOLJJAHD);
        return;
    }

    private void Update()
    {
        Check();
    }

    public void Check()
    {
        bool bVar1;
        int iVar2;
        UPSceneManager pAVar4;
        UPSceneManager pAVar5;
        UPSceneManager pAVar6;
        Classes.Pack pCVar4;
        UPSceneManager pAVar7;
        BattlePartyManager pBVar5;
        bool uVar6;
        Classes.Pack lVar7;
        int iVar3;
        UPSceneManager pAVar8;
        SortedDictionary<int, Classes.Pack> pSVar8;
        UI_Tutorial pUVar9;
        KeyValuePair<int, Classes.Pack> auVar11;
        KeyValuePair<int, Classes.Pack> KVar11;
        KeyValuePair<int, Classes.Pack> KVar10;
        int auVar12;
        int auVar13;
        SortedDictionary<int, Classes.Pack>.Enumerator auStack_c0;
        KeyValuePair<int, Classes.Pack> auStack_90;
        SortedDictionary<int, Classes.Pack>.Enumerator pSStack_80;

        bVar1 = this.IsReady;
        if (!(bVar1))
        {
            return;
        }
        bVar1 = this.AAJDGFMBEOC.IsActive;
        if (bVar1)
        {
            return;
        }
        bVar1 = Manager.IsPlay;
        if (bVar1)
        {
            return;
        }
        pAVar4 = UPSceneManager.Instance;
        if ((pAVar4._HHHPCDLDNOP_k__BackingField) != UPSceneManager.SceneType.Title)
        {
            pAVar5 = UPSceneManager.Instance;
            if ((pAVar5._HHHPCDLDNOP_k__BackingField) != UPSceneManager.SceneType.Lobby)
            {
                pAVar6 = UPSceneManager.Instance;
                if ((pAVar6._HHHPCDLDNOP_k__BackingField) != UPSceneManager.SceneType.Battle)
                {
                    return;
                }
            }
        }
        iVar2 = Flag.NextTutorialID;
        pSVar8 = this.FNEDCPPCJAL;
        if ((iVar2) != (0))
        {
            iVar2 = Flag.NextTutorialID;
            bVar1 = pSVar8.ContainsKey(iVar2);
            if (bVar1)
            {
                pSVar8 = this.FNEDCPPCJAL;
                iVar2 = Flag.NextTutorialID;
                pCVar4 = pSVar8[iVar2];
                bVar1 = pCVar4.IsMatch();
                if (!(bVar1))
                {
                    return;
                }
                pAVar7 = UPSceneManager.Instance;
                if ((pAVar7._HHHPCDLDNOP_k__BackingField) == UPSceneManager.SceneType.Battle)
                {
                    pBVar5 = BattlePartyManager.Instance;
                    pBVar5.SetForcePlayerInputOffForTutorial(true);
                }
                iVar2 = Flag.NextTutorialID;
                pSVar8 = this.FNEDCPPCJAL;
                pUVar9 = this.AAJDGFMBEOC;
                this.PCMNECMKENM = iVar2;
                iVar2 = Flag.NextTutorialID;
                pCVar4 = pSVar8[iVar2];
                pUVar9.Run(pCVar4);
            }
            Flag.NextTutorialID = (0);
            return;
        }
        auStack_c0 = pSVar8.GetEnumerator();
        pSStack_80 = auStack_c0;
        do
        {
            do
            {
                do
                {
                    uVar6 = pSStack_80.MoveNext();
                    if (!uVar6)
                    {
                        pSStack_80.Dispose();
                        return;
                    }
                    auVar11 = pSStack_80.Current;
                    auStack_90 = auVar11;
                    lVar7 = auStack_90.Value;
                } while ((lVar7) == null);
                KVar11 = pSStack_80.Current;
                auStack_90 = KVar11;
                iVar3 = auStack_90.Key;
            } while ((iVar3) == (this.PCMNECMKENM));
            KVar10 = pSStack_80.Current;
            auStack_90 = KVar10;
            pCVar4 = auStack_90.Value;
            bVar1 = pCVar4.IsMatch();
        } while (!(bVar1));
        KVar10 = pSStack_80.Current;
        auStack_90 = KVar10;
        pCVar4 = auStack_90.Value;
        bVar1 = pCVar4.IsRepeat;
        if (!(bVar1))
        {
            KVar10 = pSStack_80.Current;
            auStack_90 = KVar10;
            pCVar4 = auStack_90.Value;
            pCVar4.IsClosed = (true);
        }
        KVar10 = pSStack_80.Current;
        auStack_90 = KVar10;
        iVar2 = auStack_90.Key;
        this.PCMNECMKENM = iVar2;
        pAVar8 = UPSceneManager.Instance;
        if ((pAVar8._HHHPCDLDNOP_k__BackingField) == UPSceneManager.SceneType.Battle)
        {
            pBVar5 = BattlePartyManager.Instance;
            pBVar5.SetForcePlayerInputOffForTutorial(true);
        }
        KVar10 = pSStack_80.Current;
        auStack_90 = KVar10;
        auVar12 = auStack_90.Key;
        if ((auVar12) != (100))
        {
            KVar10 = pSStack_80.Current;
            auStack_90 = KVar10;
            auVar12 = auStack_90.Key;
            if ((auVar12) != (0x6e))
            {
                KVar10 = pSStack_80.Current;
                auStack_90 = KVar10;
                auVar13 = auStack_90.Key;
                if ((auVar13) != (0xa0))
                {
                    KVar10 = pSStack_80.Current;
                    auStack_90 = KVar10;
                    auVar13 = auStack_90.Key;
                    if ((auVar13) != (0xa5))
                    {
                        pUVar9 = this.AAJDGFMBEOC;
                        KVar10 = pSStack_80.Current;
                        auStack_90 = KVar10;
                        pCVar4 = auStack_90.Value;
                        pUVar9.Run(pCVar4);
                        pSStack_80.Dispose();
                        return;
                    }
                }
                SettingPresetBatchDataForStage112();
                pUVar9 = this.AAJDGFMBEOC;
                KVar10 = pSStack_80.Current;
                auStack_90 = KVar10;
                pCVar4 = auStack_90.Value;
                pUVar9.Run(pCVar4);
                pSStack_80.Dispose();
                return;
            }
        }
        SettingPresetBatchDataForStage111();
        pUVar9 = this.AAJDGFMBEOC;
        KVar10 = pSStack_80.Current;
        auStack_90 = KVar10;
        pCVar4 = auStack_90.Value;
        pUVar9.Run(pCVar4);
        pSStack_80.Dispose();
        return;
    }

    public void SettingPresetBatchDataForStage112()
    {
        int iVar1;
        List<ArrangedChar> this_00;
        TableManager pTVar2;
        UserInfo pUVar3;
        bool uVar4;
        GameInfo pGVar5;
        string MOBPMGIGFHI;
        GameTableDataStr GVar10;
        GameTableDataStr GVar11;

        this_00 = new();
        pTVar2 = TableManager.Instance;
        GVar10 = pTVar2.GetGameInfo(0x186a3, 0);
        pUVar3 = UserInfo.Instance;
        // note: in the source game each player has their own character UIDs (so each player's UIDs start at 1, 2, etc)
        // in CSPS character UIDs are GLOBALLY unique, and this check below does NOT work.
        // so it's been replaced with an alternate way to get the character.
        // (same process below as well)
        //var auStack_168 = pUVar3.GetCharObj(GVar10.mValue01);
        var auStack_168 = pUVar3.GetCharObjs().First(x => x.mID == 159044);
        var GStack_228 = auStack_168;
        uVar4 = Inlined.FUN_01a25264(GStack_228);
        iVar1 = GStack_228.mID;
        if (uVar4)
        {
            pTVar2 = TableManager.Instance;
            GVar11 = pTVar2.GetGameInfo(0x186a4, 0);
            if (((GStack_228.mID) == (0x26d3a)) || ((iVar1) == (GVar11.mValue02)))
            {
                var auStack_168_arr = new ArrangedChar();
                auStack_168_arr.mX = GVar10.mValue02;
                auStack_168_arr.mCharUid = GStack_228.mUID;
                auStack_168_arr.mY = GVar10.mValue03;
                auStack_168_arr.mCharObj = GStack_228;
                auStack_168_arr.mNexusObj = new();
                auStack_168_arr.mIsNexus = false;
                auStack_168_arr.mIsLeader = true;
                auStack_168_arr.mIsFriend = false;
                auStack_168_arr.mPartyTypeForBattleTool = EPARTY_TYPE.NEUTRAL;
                this_00.Add(auStack_168_arr);
            }
        }
        pUVar3 = UserInfo.Instance;
        //auStack_168 = pUVar3.GetCharObj(1);
        auStack_168 = pUVar3.GetCharObjs().First(x => x.mID == 158043);
        var GStack_328 = auStack_168;
        uVar4 = Inlined.FUN_01a25264(GStack_328);
        iVar1 = GStack_328.mID;
        if (uVar4)
        {
            pTVar2 = TableManager.Instance;
            GVar10 = pTVar2.GetGameInfo(0x186a4, 0);
            if (((GStack_328.mID) == (0x26951)) || ((iVar1) == (GVar10.mValue01)))
            {
                var auStack_168_arr = new ArrangedChar();
                auStack_168_arr.mX = 1;
                auStack_168_arr.mCharUid = GStack_328.mUID;
                auStack_168_arr.mY = 1;
                auStack_168_arr.mCharObj = GStack_328;
                auStack_168_arr.mNexusObj = new();
                auStack_168_arr.mIsNexus = false;
                auStack_168_arr.mIsLeader = false;
                auStack_168_arr.mIsFriend = false;
                auStack_168_arr.mPartyTypeForBattleTool = EPARTY_TYPE.NEUTRAL;
                this_00.Add(auStack_168_arr);
                LogClass.DebugLog("Set Preset Batch Data For Stage 1-2", LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
            }
        }
        LocalPlayerData.Clear(LocalPlayerData.Type.SLOT_BATCH_NORMAL);
        pGVar5 = GameInfo.Instance;
        var auStack_168_1 = pGVar5.CurrentStage;
        var auStack_420 = auStack_168_1;
        uVar4 = auStack_420.Equals(new StageStr());
        if (!uVar4)
        {
            pUVar3 = UserInfo.Instance;
            pUVar3.SaveArrangedChar(this_00);
        }
        else
        {
            pGVar5 = GameInfo.Instance;
            pTVar2 = TableManager.Instance;
            auStack_168_1 = pTVar2.GetStage_1(0x70);
            var GStack_658 = auStack_168_1;
            pGVar5.CurrentStage = GStack_658;
            pUVar3 = UserInfo.Instance;
            pUVar3.SaveArrangedChar(this_00);
            pGVar5 = GameInfo.Instance;
            pGVar5.CurrentStage = new();
        }
        var iStack_424 = this_00.Count;
        MOBPMGIGFHI = Inlined.FUN_024e61d4(iStack_424);
        UtilityClass.DeviceTestLogger("Configured preload data for stage 1-2 with {0} characters", MOBPMGIGFHI);
        return;
    }

    public void SettingPresetBatchDataForStage111()
    {
        bool bVar1;
        List<ArrangedChar> this_00;
        TableManager pTVar2;
        UserInfo pUVar4;
        string pSVar6;
        bool uVar7;
        GameInfo pGVar8;
        string ppSVar11;
        int LCGDOCKGKMG;
        GameTableDataStr GVar12;
        StageStr GStack_648;
        StageStr GStack_550;
        CharacterObj iStack_228;
        CharacterObj auStack_168;
        int aiStack_458;
        StageStr auStack_320;
        int iStack_324;

        iStack_228 = new();
        this_00 = new();
        pTVar2 = TableManager.Instance;
        GVar12 = pTVar2.GetGameInfo(0x186a4, 0);
        LCGDOCKGKMG = GVar12.mValue02;
        aiStack_458 = LCGDOCKGKMG;
        pUVar4 = UserInfo.Instance;
        bVar1 = pUVar4.HasCheckChar(LCGDOCKGKMG);
        pSVar6 = UtilityClass.StrFormat("charID({0}), hasChar({1})", aiStack_458, bVar1);
        UtilityClass.DeviceTestLogger("fetch preset batch data for 111", pSVar6);
        pTVar2 = TableManager.Instance;
        GVar12 = pTVar2.GetGameInfo(0x186a3, 0);
        pUVar4 = UserInfo.Instance;
        // note: in the source game each player has their own character UIDs (so each player's UIDs start at 1, 2, etc)
        // in CSPS character UIDs are GLOBALLY unique, and this check below does NOT work.
        // so it's been replaced with an alternate way to get the character.
        //auStack_168 = pUVar4.GetCharObj(GVar12.mValue01);
        auStack_168 = pUVar4.GetCharObjs().First(x => x.mID == aiStack_458);
        iStack_228 = auStack_168;
        uVar7 = Inlined.FUN_01a25264(iStack_228);
        if (uVar7 && (((iStack_228.mID) == (LCGDOCKGKMG)) || ((iStack_228.mID) == (0x26d3a))))
        {
            var auStack_168_arr = new ArrangedChar();
            auStack_168_arr.mX = GVar12.mValue02;
            auStack_168_arr.mCharUid = iStack_228.mUID;
            auStack_168_arr.mY = GVar12.mValue03;
            auStack_168_arr.mCharObj = iStack_228;
            auStack_168_arr.mNexusObj = new();
            auStack_168_arr.mIsNexus = false;
            auStack_168_arr.mIsLeader = true;
            auStack_168_arr.mIsFriend = false;
            auStack_168_arr.mPartyTypeForBattleTool = EPARTY_TYPE.NEUTRAL;
            this_00.Add(auStack_168_arr);
            LogClass.DebugLog("Set Preset Batch Data For Stage 1-1", LogClass.EDEBUG_CATEGORY.DEBUG_TUTORIAL, 0, null);
        }
        LocalPlayerData.Clear(LocalPlayerData.Type.SLOT_BATCH_NORMAL);
        pGVar8 = GameInfo.Instance;
        var auStack_168_stg = pGVar8.CurrentStage;
        auStack_320 = auStack_168_stg;
        uVar7 = auStack_320.Equals(new StageStr());
        if (!uVar7)
        {
            pUVar4 = UserInfo.Instance;
            pUVar4.SaveArrangedChar(this_00);
            iStack_324 = this_00.Count;
            pSVar6 = Inlined.FUN_024e61d4(iStack_324);
            ppSVar11 = "(Overlap) preload stage data overlaps with CurrentStage";
        }
        else
        {
            pGVar8 = GameInfo.Instance;
            pTVar2 = TableManager.Instance;
            auStack_168_stg = pTVar2.GetStage_1(0x6f);
            GStack_550 = auStack_168_stg;
            pGVar8.CurrentStage = GStack_550;
            pUVar4 = UserInfo.Instance;
            pUVar4.SaveArrangedChar(this_00);
            pGVar8 = GameInfo.Instance;
            auStack_320 = new();
            GStack_648 = new();
            pGVar8.CurrentStage = GStack_648;
            iStack_324 = this_00.Count;
            pSVar6 = Inlined.FUN_024e61d4(iStack_324);
            ppSVar11 = "(New) preload stage data applied to CurrentStage";
        }
        UtilityClass.DeviceTestLogger(ppSVar11, pSVar6);
        return;
    }


    private new void OnDestroy()
    {
        Release();
    }

    public void Release()
    {
        bool bVar1;
        UIManager this_00;
        bool uVar2;
        Pack this_01;
        UI_Tutorial x;
        KeyValuePair<int, Classes.Pack> auVar3;
        KeyValuePair<int, Classes.Pack> local_80;
        SortedDictionary<int, Classes.Pack>.Enumerator local_70;

        x = this.AAJDGFMBEOC;
        bVar1 = x != null;
        if (bVar1)
        {
            this.AAJDGFMBEOC.Clear();
            this.AAJDGFMBEOC = null;
            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Tutorial);
        }
        local_70 = this.FNEDCPPCJAL.GetEnumerator();
        uVar2 = local_70.MoveNext();
        while (uVar2)
        {
            auVar3 = local_70.Current;
            local_80 = auVar3;
            this_01 = local_80.Value;
            this_01.Release();
            uVar2 = local_70.MoveNext();
        }
        this.FNEDCPPCJAL.Clear();
        this.PCMNECMKENM = 0;
        return;
    }


    public UPTutorialManager()
    {
        SortedDictionary<int, Classes.Pack> this_00;
        List<ArrangedChar> this_01;

        this_00 = new();
        this.FNEDCPPCJAL = this_00;
        this_01 = new();
        this.BPJDHEGGLDH = this_01;
        return;
    }

    public void ShowSkipButtonPrequel(bool PDGPAHHFJCA)
    {
        UI_Tutorial exists;
        if ((!(PDGPAHHFJCA)) || Flag.IsOpenning)
        {
            exists = this.AAJDGFMBEOC;
            if (exists)
            {
                this.AAJDGFMBEOC.ShowButtonPrequelSkip(PDGPAHHFJCA);
                return;
            }
        }
        return;
    }

    public bool IsInputType(Tutorial.Enum.InputType IINBFAGPPKF, string IDOAPEIBAAG)
    {
        bool bVar1;
        bVar1 = this.IsRunning;
        if (!(bVar1))
        {
            return true;
        }
        bVar1 = this.AAJDGFMBEOC.IsInputType(IINBFAGPPKF, IDOAPEIBAAG);
        return bVar1;
    }

    public bool CheckToInput(Tutorial.Enum.InputType IINBFAGPPKF)
    {
        bool bVar1;
        bVar1 = this.IsRunning;
        if (!(bVar1))
        {
            return true;
        }
        bVar1 = this.AAJDGFMBEOC.DoInput(IINBFAGPPKF);
        return bVar1;
    }

    public void PressCancel()
    {
        bool bVar1;
        bVar1 = this.IsReady;
        if (!(bVar1))
        {
            return;
        }
        //this.AAJDGFMBEOC.IsActive;
        return;
    }


    public void PressStart()
    {
        bool bVar1;
        bVar1 = this.IsReady;
        if (!(bVar1))
        {
            return;
        }
        //this.AAJDGFMBEOC.IsActive;
        return;
    }


    public void AddItem(TutorialTableStr FPFPKMALOOM)
    {
        int key;
        bool bVar1;
        Pack pCVar2;
        SortedDictionary<int, Pack> this_00;
        TutorialTableStr GStack_1c0;
        TutorialTableStr auStack_100;

        bVar1 = this.FNEDCPPCJAL.ContainsKey(FPFPKMALOOM.mID);
        if (!(bVar1))
        {
            this_00 = this.FNEDCPPCJAL;
            key = FPFPKMALOOM.mID;
            pCVar2 = new();
            this_00[key] = pCVar2;
        }
        pCVar2 = this.FNEDCPPCJAL[FPFPKMALOOM.mID];
        auStack_100 = FPFPKMALOOM;
        GStack_1c0 = auStack_100;
        pCVar2.Add(GStack_1c0);
        return;
    }

    public bool IsCleared(int DACPJPKFMAG)
    {
        bool bVar1;
        Pack this_00;

        if ((DACPJPKFMAG) == (0))
        {
            bVar1 = false;
        }
        else
        {
            bVar1 = this.FNEDCPPCJAL.ContainsKey(DACPJPKFMAG);
            if (bVar1)
            {
                this_00 = this.FNEDCPPCJAL[DACPJPKFMAG];
                bVar1 = this_00.IsClosed;
                return bVar1;
            }
            bVar1 = true;
        }
        return bVar1;
    }

    public CharacterObj MakeVirtualCharacterForTutorial(int MHCDMLGHPCA)
    {
        int iVar1;
        int uVar2;
        int length;
        int iVar3;
        TableManager pTVar4;
        Dictionary<string, object> this_00;
        StringBuilder this_01;
        string key;
        bool uVar6;
        int puVar7;
        uint uStack_1dc;
        CharacterTableStr GStack_1d4;
        CharacterTableStr GStack_118;

        GStack_118 = new();
        pTVar4 = TableManager.Instance;
        GStack_1d4 = pTVar4.GetCharacterTable(MHCDMLGHPCA);
        GStack_118 = GStack_1d4;
        this_00 = new();
        this_00.Add("uid", GStack_118.mID);
        this_00.Add("id", GStack_118.mID);
        uStack_1dc = GStack_118.mMaxLevel;
        this_00.Add("level", uStack_1dc);
        var uStack_1e0 = 0;
        this_00.Add("char_type", uStack_1e0);
        this_00.Add("awaken", GStack_118.mIsAwaken);
        this_00.Add("exp", 0);
        this_00.Add("upgrade_state", 2);
        this_00.Add("name", GStack_118.mCharNameStr);
        this_00.Add("battle_deck", false);
        this_01 = new();
        iVar3 = 0;
        do
        {
            length = this_01.Length;
            this_01.Remove(0, length);
            iVar1 = (iVar3) + (1);
            this_01.AppendFormat("skill_{0}_level", iVar1.ToString());
            var iVar3_check = Inlined.FUN_01a259a0(GStack_118, iVar3, out var _);
            if ((iVar3_check) < (1))
            {
                key = this_01.ToString();
                puVar7 = 1;
            }
            else
            {
                pTVar4 = TableManager.Instance;
                // note: this is probably not right.
                uVar2 = pTVar4.GetSkillTable(iVar3_check).mMaxLevel;
                key = this_01.ToString();
                puVar7 = uVar2;
            }
            this_00.Add(key, puVar7);
            iVar3 = iVar1;
        } while ((iVar1) != (7));

        uVar6 = Inlined.FUN_01a25728(GStack_118);
        if (!uVar6)
        {
            this_00.Add("skill_leader", 0);
            this_00.Add("skill_leader_level", 0);
        }
        else
        {
            var ls = Inlined.FUN_01a257f8(GStack_118);
            this_00.Add("skill_leader", ls);
            this_00.Add("skill_leader_level", 1);
        }
        this_00.Add("is_lock", false);
        this_00.Add("enchant_exp", 0);
        this_00.Add("enchant_level", 0);
        this_00.Add("cronus_die", 0);
        this_00.Add("cronus_hard_die", 0);
        this_00.Add("lobby_char_num", 0);
        return ServerObjectParser.ParseCharacterObj(this_00, null);
    }

    public void SaveArrangedChar(List<ArrangedChar> AOKBDPHONBO)
    {
        this.BPJDHEGGLDH.Clear();
        this.BPJDHEGGLDH.AddRange(AOKBDPHONBO);
        return;
    }

    public void SetClear(int DACPJPKFMAG, bool NKFNKIKBGDO)
    {
        bool bVar1;
        Pack this_00;

        bVar1 = this.FNEDCPPCJAL.ContainsKey(DACPJPKFMAG);
        if (!(bVar1))
        {
            return;
        }
        this_00 = this.FNEDCPPCJAL[DACPJPKFMAG];
        this_00.IsClosed = NKFNKIKBGDO;
        return;
    }

    public void SetOrder(int IDMNGAEOCBB)
    {
        bool bVar1;

        bVar1 = this.IsRunning;
        if (!(bVar1))
        {
            return;
        }
        this.AAJDGFMBEOC.SetOrder(IDMNGAEOCBB);
        return;
    }

    public void Init(List<int> MGFHPNCJCOC, int NHLPEMOMMLI, int MJPJNPPHDMD)
    {
        bool bVar2;
        int iVar3;
        GameObject target;
        Pack this_00;
        UIManager this_01;
        UI_Tutorial this_02;
        int index;

        target = this.gameObject;
        GameObject.DontDestroyOnLoad(target);
        index = 0;
        while (true)
        {
            iVar3 = MGFHPNCJCOC.Count;
            if ((iVar3) <= (index))
            {
                break;
            }
            iVar3 = MGFHPNCJCOC[index];
            bVar2 = this.FNEDCPPCJAL.ContainsKey(iVar3);
            if (bVar2)
            {
                this_00 = this.FNEDCPPCJAL[iVar3];
                this_00.Release();
                this.FNEDCPPCJAL.Remove(iVar3);
            }
            index = (index) + (1);
        }
        bVar2 = this.IsReady;
        if (bVar2)
        {
            this_02 = this.AAJDGFMBEOC;
            this_02.Init();
            UPTutorialManager._DMJJDNOFCDN_k__BackingField = 0;
            this._JOPDAGONPBP_k__BackingField = NHLPEMOMMLI;
            this._PLLHELAKEAM_k__BackingField = MJPJNPPHDMD;
            Flag.IsOpenning = false;
            Flag.EnumBattleResult = GameDefine.EBATTLE_RESULT_TYPE.NONE;
            this.Check();
            return;
        }
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Tutorial) as UI_Tutorial;
        this.AAJDGFMBEOC = this_02;
        this_02.Init();
        UPTutorialManager._DMJJDNOFCDN_k__BackingField = 0;
        this._JOPDAGONPBP_k__BackingField = NHLPEMOMMLI;
        this._PLLHELAKEAM_k__BackingField = MJPJNPPHDMD;
        Flag.IsOpenning = false;
        Flag.EnumBattleResult = GameDefine.EBATTLE_RESULT_TYPE.NONE;
        this.Check();
        return;
    }

    public List<ArrangedChar> LoadArrangedChars()
    {
        return this.BPJDHEGGLDH;
    }

    public bool IsInputTypeForBattle(Enum.InputType IINBFAGPPKF)
    {
        bool bVar1;

        bVar1 = this.IsRunning;
        if (bVar1)
        {
            bVar1 = this.AAJDGFMBEOC.IsInputType(IINBFAGPPKF, string.Empty);
            return bVar1;
        }
        return true;
    }

    public bool CheckToInputForBattle(Enum.InputType IINBFAGPPKF)
    {
        bool bVar1;

        bVar1 = this.IsRunning;
        if (!(bVar1))
        {
            return true;
        }
        bVar1 = this.AAJDGFMBEOC.DoInput(IINBFAGPPKF);
        return bVar1;
    }

    public void Skip()
    {
        bool bVar1;
        UI_Tutorial x;

        UtilityClass.DeviceTestLogger("Tutorial Skip", string.Empty);
        x = this.AAJDGFMBEOC;
        bVar1 = x != null;
        if (bVar1)
        {
            this.AAJDGFMBEOC.Clear();
            return;
        }
        return;
    }

    public void CheckRefill()
    {
        int iVar1;
        bool bVar2;
        bool bVar3;
        UserInfo pPVar4;
        TableManager this_00;
        GameInfo pGVar5;
        NetworkManager this_01;
        HttpData_SetTutorialPveTicket BMNGCPCMGPJ;
        UserExpStr GStack_58;

        bVar2 = this.IsReady;
        if (bVar2)
        {
            pPVar4 = UserInfo.Instance;
            iVar1 = pPVar4._JDNDEJEMJON_k__BackingField.mPveTicket;
            this_00 = TableManager.Instance;
            pPVar4 = UserInfo.Instance;
            GStack_58 = this_00.GetUserLevel(pPVar4.ALLJPPADCJC.mLevel);
            if ((iVar1) < (GStack_58.mPVE_Ticket_Max))
            {
                pGVar5 = GameInfo.Instance;
                bVar2 = pGVar5.IsClearedStage(0x6f, true);
                if (bVar2)
                {
                    bVar2 = false;
                }
                else
                {
                    bVar2 = this.IsCleared(0x78);
                    bVar2 = !(bVar2);
                }
                pGVar5 = GameInfo.Instance;
                bVar3 = pGVar5.IsClearedStage(0x70, true);
                if (!(bVar3))
                {
                    bVar3 = this.IsCleared(0xa9);
                    bVar2 = (bVar2) || !bVar3;
                }
                if ((bVar2) != (false))
                {
                    UtilityClass.DeviceTestLogger("ì? ë°? ì¶©ì ? í?¨í?· ì ?ì?¡", "1-2 ì?¤í??ì?´ì§?ë¥¼ í?´ë¦¬ì?´í??ë??ë?° ì?´ í?¨í?·ì?? ë³´ë?´ë©´ ì ?ë?? ì??ë?¨");
                    this_01 = NetworkManager.Instance;
                    BMNGCPCMGPJ = new();
                    this_01.SendPacket<HttpData_SetTutorialPveTicket>(BMNGCPCMGPJ, null, false);
                }
            }
        }
        return;
    }
}