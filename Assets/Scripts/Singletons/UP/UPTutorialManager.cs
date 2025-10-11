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

    public bool IsRunning
    {
        get => IsReady && AAJDGFMBEOC.IsActive;
    }

    public bool IsReady
    {
        get => AAJDGFMBEOC != null;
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
        throw new NotImplementedException();
    }

    public void SettingPresetBatchDataForStage111()
    {
        throw new NotImplementedException();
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

    internal void CheckToInput(Tutorial.Enum.InputType IINBFAGPPKF)
    {
        throw new NotImplementedException();
    }

    internal void PressCancel()
    {
        throw new NotImplementedException();
    }

    internal void PressStart()
    {
        throw new NotImplementedException();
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
            if ((iVar3) < (1))
            {
                key = this_01.ToString();
                puVar7 = 1;
            }
            else
            {
                pTVar4 = TableManager.Instance;
                // note: this is probably not right.
                uVar2 = pTVar4.GetSkillTable(iVar3).mLevelDataList[iVar1].mLevel;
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

}