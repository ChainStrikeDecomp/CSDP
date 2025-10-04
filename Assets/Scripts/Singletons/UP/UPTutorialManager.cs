using Story;
using System;
using System.Collections.Generic;
using System.Linq;
using Tutorial;
using static GameDefine;
using static Tutorial.Classes;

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

    private void SettingPresetBatchDataForStage112()
    {
        throw new NotImplementedException();
    }

    private void SettingPresetBatchDataForStage111()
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

}