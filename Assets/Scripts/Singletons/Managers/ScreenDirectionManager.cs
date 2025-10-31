using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ScreenDirectionManager : MonoSingletonT<ScreenDirectionManager>
{
    private List<EffectData> IDOKJJMIKPF;
    private List<int> GAEDIABBLHE;
    private List<MeshRenderer> MBOOMCLIIOK;
    private List<SkinnedMeshRenderer> BEECMMMNGNJ;
    private List<Renderer> AOMJGOHKFAJ;
    private List<EffectData> LLLAHJINKEK;
    private List<EffectData> FNLHDIOCAJK;
    private List<int> EAMIDBCKJEO;
    private List<int> DIPCKCHPLMA;
    private List<MeshRenderer> AAGKLFNLJGF;
    private List<SkinnedMeshRenderer> EHMGGDKNHMA;
    private GameDefine.ESCREEN_DIRECTION_TYPE FCDIEMCKEGF;

    public void Init()
    {
        return;
    }

    public new void OnDestroy()
    {
        this.IDOKJJMIKPF.Clear();
        this.GAEDIABBLHE.Clear();
        this.MBOOMCLIIOK.Clear();
        this.BEECMMMNGNJ.Clear();
        this.AOMJGOHKFAJ.Clear();
        this.LLLAHJINKEK.Clear();
        this.FNLHDIOCAJK.Clear();
        this.EAMIDBCKJEO.Clear();
        this.DIPCKCHPLMA.Clear();
        this.AAGKLFNLJGF.Clear();
        this.EHMGGDKNHMA.Clear();
        return;
    }

    public void Awake()
    {
        List<EffectData> pLVar1;
        List<int> pLVar2;
        List<MeshRenderer> pLVar3;
        List<SkinnedMeshRenderer> pLVar4;
        List<Renderer> pLVar5;

        pLVar1 = new();
        this.IDOKJJMIKPF = pLVar1;
        pLVar2 = new();
        this.GAEDIABBLHE = pLVar2;
        pLVar3 = new();
        this.MBOOMCLIIOK = pLVar3;
        pLVar4 = new();
        this.BEECMMMNGNJ = pLVar4;
        pLVar5 = new();
        this.AOMJGOHKFAJ = pLVar5;
        pLVar1 = new();
        this.LLLAHJINKEK = pLVar1;
        pLVar1 = new();
        this.FNLHDIOCAJK = pLVar1;
        pLVar2 = new();
        this.EAMIDBCKJEO = pLVar2;
        pLVar2 = new();
        this.DIPCKCHPLMA = pLVar2;
        pLVar3 = new();
        this.AAGKLFNLJGF = pLVar3;
        pLVar4 = new();
        this.EHMGGDKNHMA = pLVar4;
        this.FCDIEMCKEGF = 0;
        return;
    }

    public void EndHideSkillTargets()
    {
        bool bVar1;
        int iVar2;
        EffectData this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        int iVar3;
        List<EffectData> this_03;

        iVar3 = 0;
        while (true)
        {
            iVar2 = this.FNLHDIOCAJK.Count;
            this_03 = this.FNLHDIOCAJK;
            if ((iVar2) <= (iVar3))
            {
                break;
            }
            this_00 = this_03[iVar3];
            this_00.ResetShowHide();
            iVar3 = (iVar3) + (1);
        }
        this_03.Clear();
        iVar3 = 0;
        while (true)
        {
            iVar2 = this.DIPCKCHPLMA.Count;
            if ((iVar2) <= (iVar3))
            {
                this.DIPCKCHPLMA.Clear();
                return;
            }
            this_01 = BattlePartyManager.Instance;
            iVar2 = this.DIPCKCHPLMA[iVar3];
            this_02 = this_01.GetPawnByUID(iVar2, false);
            if ((this_02) == (null))
            {
                break;
            }
            bVar1 = this_02.IsRealDead();
            if (!(bVar1))
            {
                this_02.ChangeVisible(true);
            }
            iVar3 = (iVar3) + (1);
        }
    }

    public void EndScreenDirection(GameDefine.ESCREEN_DIRECTION_TYPE JIFGFIEMNKP)
    {
        if (JIFGFIEMNKP == (GameDefine.ESCREEN_DIRECTION_TYPE.HIDE))
        {
            this.EndHide();
            return;
        }
        if (JIFGFIEMNKP == (GameDefine.ESCREEN_DIRECTION_TYPE.DIMMED))
        {
            this.EndDimmed();
            return;
        }
        return;
    }

    public GameDefine.ESCREEN_DIRECTION_TYPE GetCurrentDirectionType()
    {
        return this.FCDIEMCKEGF;
    }

    public void NotifyPrepareRound(int LNOKEIINEIP)
    {
        this.FCDIEMCKEGF = 0;
        this.EndDimmed();
        return;
    }

    public void EndDimmed()
    {
        bool bVar1;
        int iVar2;
        EffectData this_00;
        BattlePartyManager pBVar3;
        BattlePawn this_01;
        BattleParty this_02;
        MeshRenderer pDVar4;
        SkinnedMeshRenderer pDVar4_skin;
        Renderer pDVar4_r;
        Material pMVar5;
        int iVar6;
        List<EffectData> this_03;
        List<MeshRenderer> pLVar7;
        List<SkinnedMeshRenderer> pLVar7_skin;
        List<Renderer> pLVar7_r;

        iVar6 = 0;
        while (true)
        {
            iVar2 = this.IDOKJJMIKPF.Count;
            this_03 = this.IDOKJJMIKPF;
            if ((iVar2) <= (iVar6))
            {
                break;
            }
            this_00 = this_03[iVar6];
            this_00.ResetDimmed();
            iVar6 = (iVar6) + (1);
        }
        this_03.Clear();
        iVar6 = 0;
        while (true)
        {
            iVar2 = this.GAEDIABBLHE.Count;
            if ((iVar2) <= (iVar6))
            {
                this.GAEDIABBLHE.Clear();
                iVar6 = 0;
                while (true)
                {
                    iVar2 = this.MBOOMCLIIOK.Count;
                    pLVar7 = this.MBOOMCLIIOK;
                    if ((iVar2) <= (iVar6))
                    {
                        break;
                    }
                    pDVar4 = pLVar7[iVar6];
                    pMVar5 = pDVar4.material;
                    pMVar5.SetFloat(CommonRscEnumData.mID_DimmedShaderVariableName, 1.0f);
                    iVar6 = (iVar6) + (1);
                }
                pLVar7.Clear();
                iVar6 = 0;
                while (true)
                {
                    iVar2 = this.BEECMMMNGNJ.Count;
                    pLVar7_skin = this.BEECMMMNGNJ;
                    if ((iVar2) <= (iVar6))
                    {
                        break;
                    }
                    pDVar4_skin = pLVar7_skin[iVar6];
                    pMVar5 = pDVar4_skin.material;
                    pMVar5.SetFloat(CommonRscEnumData.mID_DimmedShaderVariableName, 1.0f);
                    iVar6 = (iVar6) + (1);
                }
                pLVar7.Clear();
                iVar6 = 0;
                while (true)
                {
                    iVar2 = this.AOMJGOHKFAJ.Count;
                    pLVar7_r = this.AOMJGOHKFAJ;
                    if ((iVar2) <= (iVar6))
                    {
                        pLVar7_r.Clear();
                        this.FCDIEMCKEGF = 0;
                        return;
                    }
                    pDVar4_r = pLVar7_r[iVar6];
                    if ((pDVar4_r) == (null))
                    {
                        break;
                    }
                    bVar1 = pDVar4_r.enabled;
                    if (bVar1)
                    {
                        pDVar4_r = this.AOMJGOHKFAJ[iVar6];
                        pMVar5 = pDVar4_r.material;
                        pMVar5.SetFloat(CommonRscEnumData.mID_DimmedShaderVariableName, 1.0f);
                    }
                    iVar6 = (iVar6) + (1);
                }
            }
            pBVar3 = BattlePartyManager.Instance;
            iVar2 = this.GAEDIABBLHE[iVar6];
            this_01 = pBVar3.GetPawnByUID(iVar2, false);
            pBVar3 = BattlePartyManager.Instance;
            if ((this_01) == (null))
            {
                break;
            }
            iVar2 = this_01.GetPartyUID();
            this_02 = pBVar3.GetPartyByUID(iVar2);
            iVar2 = this_01.GetUID();
            bVar1 = this_02.IsContains_DidActionPawnUIDList(iVar2);
            if (!(bVar1))
            {
                this_01.ResetDimmed();
            }
            iVar6 = (iVar6) + (1);
        }
    }

    public void EndHide()
    {
        bool bVar1;
        int iVar2;
        EffectData this_00;
        BattlePartyManager this_01;
        BattlePawn this_02;
        BattlePawnStatus this_03;
        Stage pSVar3;
        Transform x;
        GameObject BGPFPBHEKJL;
        int iVar4;
        List<EffectData> this_04;

        iVar4 = 0;
        while (true)
        {
            iVar2 = this.LLLAHJINKEK.Count;
            this_04 = this.LLLAHJINKEK;
            if ((iVar2) <= (iVar4))
            {
                break;
            }
            this_00 = this_04[iVar4];
            this_00.ResetShowHide();
            iVar4 = (iVar4) + (1);
        }
        this_04.Clear();
        iVar4 = 0;
        while (true)
        {
            iVar2 = this.EAMIDBCKJEO.Count;
            if ((iVar2) <= (iVar4))
            {
                break;
            }
            this_01 = BattlePartyManager.Instance;
            iVar2 = this.EAMIDBCKJEO[iVar4];
            this_02 = this_01.GetPawnByUID(iVar2, false);
            this_03 = this_02.GetStatus();
            iVar2 = this_03.GetHPValue_Current();
            if ((0) < (iVar2))
            {
                this_02.ChangeVisible(true);
            }
            iVar4 = (iVar4) + (1);
        }
        this.EAMIDBCKJEO.Clear();
        pSVar3 = Stage.Instance;
        x = pSVar3.GetCurrentMap_ResourceTransform();
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = x.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        }
        pSVar3 = Stage.Instance;
        pSVar3.ResetShowHide();
        pSVar3 = Stage.Instance;
        pSVar3.EndScreenDecoHide();
        pSVar3 = Stage.Instance;
        pSVar3.ShowWarningTileEffect_ScreenDirection(true);
        this.FCDIEMCKEGF = 0;
        return;
    }

    public void EndScreenDirectionAll()
    {
        this.EndDimmed();
        this.EndHide();
        return;
    }

    public void StartScreenDirection(int OHGHCLFLPMO, List<int> BONIGDDLPGB, List<int> CAFDMDCEKEK, GameDefine.ESCREEN_DIRECTION_TYPE JIFGFIEMNKP)
    {
        if (JIFGFIEMNKP == (GameDefine.ESCREEN_DIRECTION_TYPE.HIDE))
        {
            this.StartHide(OHGHCLFLPMO, BONIGDDLPGB, CAFDMDCEKEK);
            return;
        }
        if (JIFGFIEMNKP == (GameDefine.ESCREEN_DIRECTION_TYPE.DIMMED))
        {
            this.StartDimmed(OHGHCLFLPMO, BONIGDDLPGB, CAFDMDCEKEK);
            return;
        }
        return;
    }

    public void StartDimmed(int OHGHCLFLPMO, List<int> BONIGDDLPGB, List<int> CAFDMDCEKEK)
    {
        byte bVar1;
        bool bVar2;
        int iVar3;
        EffectData[] lVar5;
        Object x;
        Stage this_00;
        Transform x_00;
        EffectData[] pOVar4;
        MeshRenderer[] pUVar6;
        Renderer item;
        Material pMVar8;
        List<int> this_01;
        BattlePartyManager this_02;
        List<BattlePawn> this_03;
        BattlePawn pPVar9;
        BattlePawn this_04;
        uint uVar10;
        int iVar11;
        List<int> this_05;
        EffectData ppEVar12;
        MeshRenderer pUVar13;

        pOVar4 = FindObjectsOfType<EffectData>();
        lVar5 = pOVar4;
        uVar10 = 0;
        do
        {
            if (lVar5.Length <= (uVar10))
            {
                this_00 = Stage.Instance;
                x_00 = this_00.GetCurrentMap_ResourceTransform();
                bVar2 = x_00 != null;
                if (bVar2)
                {
                    pUVar6 = x_00.GetComponentsInChildren<MeshRenderer>();
                    uVar10 = 0;
                    while (true)
                    {
                        if ((pUVar6.Length) <= (uVar10))
                        {
                            break;
                        }
                        pUVar13 = pUVar6[uVar10];
                        pMVar8 = pUVar13.material;
                        pMVar8.SetFloat(CommonRscEnumData.mID_DimmedShaderVariableName, 0.3f);
                        this.MBOOMCLIIOK.Add(pUVar6[uVar10]);
                        uVar10 = (uVar10) + (1);
                    }
                    var pUVar6_sk = x_00.GetComponentsInChildren<SkinnedMeshRenderer>();
                    uVar10 = 0;
                    while (true)
                    {
                        if ((pUVar6_sk.Length) <= (uVar10))
                        {
                            break;
                        }
                        var pUVar13_sk = pUVar6_sk[uVar10];
                        pMVar8 = pUVar13_sk.material;
                        pMVar8.SetFloat(CommonRscEnumData.mID_DimmedShaderVariableName, 0.3f);
                        this.BEECMMMNGNJ.Add(pUVar6_sk[uVar10]);
                        uVar10 = (uVar10) + (1);
                    }
                    var pUVar6_ps = x_00.GetComponentsInChildren<ParticleSystem>();
                    uVar10 = 0;
                    while (true)
                    {
                        if ((pUVar6_ps.Length) <= (uVar10))
                        {
                            break;
                        }
                        item = pUVar6_ps[uVar10].GetComponent<Renderer>();
                        bVar2 = item != null;
                        if (bVar2)
                        {
                            bVar2 = item.enabled;
                            if (bVar2)
                            {
                                pMVar8 = item.material;
                                pMVar8.SetFloat(CommonRscEnumData.mID_DimmedShaderVariableName, 0.3f);
                                this.AOMJGOHKFAJ.Add(item);
                            }
                        }
                        uVar10 = (uVar10) + (1);
                    }
                }
                this_01 = new();
                this_01.Add(OHGHCLFLPMO);
                if ((((BONIGDDLPGB) != (null)) && ((CAFDMDCEKEK) != (null))) && 0 < CAFDMDCEKEK.Count)
                {
                    iVar11 = 0;
                    do
                    {
                        iVar3 = CAFDMDCEKEK[iVar11];
                        bVar2 = BONIGDDLPGB.Contains(iVar3);
                        if (bVar2)
                        {
                            iVar3 = CAFDMDCEKEK[iVar11];
                            bVar2 = this_01.Contains(iVar3);
                            if (!(bVar2))
                            {
                                iVar3 = CAFDMDCEKEK[iVar11];
                                this_01.Add(iVar3);
                            }
                        }
                        iVar11 = (iVar11) + (1);
                        iVar3 = CAFDMDCEKEK.Count;
                    } while ((iVar11) < (iVar3));
                }
                this_02 = BattlePartyManager.Instance;
                this_03 = this_02.GetCurrentRoundAllPawnList(false);
                iVar11 = 0;
                do
                {
                    iVar3 = this_03.Count;
                    if ((iVar3) <= (iVar11))
                    {
                        this.FCDIEMCKEGF = GameDefine.ESCREEN_DIRECTION_TYPE.DIMMED;
                        return;
                    }
                    pPVar9 = this_03[iVar11];
                    iVar3 = pPVar9.GetUID();
                    bVar2 = this_01.Contains(iVar3);
                    if (!(bVar2))
                    {
                        this_04 = this_03[iVar11];
                        this_04.SetDimmed();
                        this_05 = this.GAEDIABBLHE;
                        pPVar9 = this_03[iVar11];
                        iVar3 = pPVar9.GetUID();
                        this_05.Add(iVar3);
                    }
                    iVar11 = (iVar11) + (1);
                } while (true);
            }
            ppEVar12 = lVar5[uVar10];
            bVar2 = ppEVar12.GetIsLooping();
            if (bVar2)
            {
                bVar2 = ppEVar12.GetIsPlaying();
                if (bVar2)
                {
                    x = ppEVar12.GetParentObject();
                    bVar2 = x != null;
                    if (bVar2)
                    {
                        pPVar9 = ppEVar12.GetParentObject() as BattlePawn;
                        bVar2 = pPVar9 != null;
                        if (bVar2)
                        {
                            iVar3 = pPVar9.GetUID();
                            if ((iVar3) == (OHGHCLFLPMO))
                            {
                                uVar10 = (uVar10) + (1);
                                continue;
                            }
                            if ((CAFDMDCEKEK) != (null))
                            {
                                iVar3 = pPVar9.GetUID();
                                bVar2 = CAFDMDCEKEK.Contains(iVar3);
                                if (bVar2)
                                {
                                    uVar10 = (uVar10) + (1);
                                    continue;
                                }
                            }
                        }
                    }
                    ppEVar12.SetDimmed();
                    this.IDOKJJMIKPF.Add(ppEVar12);
                }
            }
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public void StartHide(int OHGHCLFLPMO, List<int> BONIGDDLPGB, List<int> CAFDMDCEKEK)
    {
        byte bVar1;
        bool bVar2;
        int iVar3;
        Stage pSVar4;
        Transform x;
        GameObject BGPFPBHEKJL;
        List<int> this_00;
        EffectData[] lVar6;
        BattlePartyManager this_01;
        List<BattlePawn> this_02;
        BattlePawn pPVar8;
        BattlePawn pDVar9;
        int iVar10;
        EffectData ppEVar11;
        List<int> this_03;
        int uVar12;

        pSVar4 = Stage.Instance;
        x = pSVar4.GetCurrentMap_ResourceTransform();
        bVar2 = x != null;
        if (bVar2)
        {
            BGPFPBHEKJL = x.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        }
        this_00 = new();
        this_00.Add(OHGHCLFLPMO);
        if ((((BONIGDDLPGB) != (null)) && ((CAFDMDCEKEK) != (null))) && 0 < CAFDMDCEKEK.Count)
        {
            iVar10 = 0;
            do
            {
                iVar3 = CAFDMDCEKEK[iVar10];
                bVar2 = BONIGDDLPGB.Contains(iVar3);
                if (bVar2)
                {
                    iVar3 = CAFDMDCEKEK[iVar10];
                    bVar2 = this_00.Contains(iVar3);
                    if (!(bVar2))
                    {
                        iVar3 = CAFDMDCEKEK[iVar10];
                        this_00.Add(iVar3);
                    }
                }
                iVar10 = (iVar10) + (1);
                iVar3 = CAFDMDCEKEK.Count;
            } while ((iVar10) < (iVar3));
        }
        var pOVar5 = Object.FindObjectsOfType<EffectData>();
        lVar6 = pOVar5;
        uVar12 = 0;
        do
        {
            if (lVar6.Length <= (uVar12))
            {
                this_01 = BattlePartyManager.Instance;
                this_02 = this_01.GetCurrentRoundAllPawnList(false);
                iVar10 = 0;
                do
                {
                    iVar3 = this_02.Count;
                    if ((iVar3) <= (iVar10))
                    {
                        pSVar4 = Stage.Instance;
                        if ((pSVar4) != (null))
                        {
                            pSVar4.StartScreenDecoHide();
                            pSVar4 = Stage.Instance;
                            if ((pSVar4) != (null))
                            {
                                pSVar4.ShowWarningTileEffect_ScreenDirection(false);
                                this.FCDIEMCKEGF = GameDefine.ESCREEN_DIRECTION_TYPE.HIDE;
                                return;
                            }
                        }
                    }
                    pPVar8 = this_02[iVar10];
                    iVar3 = pPVar8.GetUID();
                    bVar2 = this_00.Contains(iVar3);
                    if (!(bVar2))
                    {
                        pDVar9 = this_02[iVar10];
                        pDVar9.ChangeVisible(false);
                        this_03 = this.EAMIDBCKJEO;
                        pPVar8 = this_02[iVar10];
                        iVar3 = pPVar8.GetUID();
                        this_03.Add(iVar3);
                    }
                    iVar10 = (iVar10) + (1);
                } while (true);
            }
            ppEVar11 = lVar6[uVar12];
            bVar2 = ppEVar11.GetIsLooping();
            if (bVar2)
            {
                bVar2 = ppEVar11.GetIsPlaying();
                if (bVar2)
                {
                    pPVar8 = ppEVar11.GetParentObject() as BattlePawn;
                    bVar2 = pPVar8 != null;
                    if (bVar2)
                    {
                        iVar3 = pPVar8.GetUID();
                        bVar2 = this_00.Contains(iVar3);
                        if (bVar2)
                        {
                            uVar12 = (uVar12) + (1);
                            continue;
                        }
                    }
                    ppEVar11.ShowHide();
                    this.LLLAHJINKEK.Add(ppEVar11);
                }
            }
            uVar12 = (uVar12) + (1);
        } while (true);
    }

    public void StartHideSkillTargets(List<int> BONIGDDLPGB)
    {
        bool bVar2;
        int iVar3;
        EffectData[] lVar5;
        BattlePawn this_00;
        BattlePartyManager this_01;
        BattlePawn pBVar7;
        int index;
        List<int> this_02;
        EffectData ppEVar8;
        int uVar9;

        lVar5 = Object.FindObjectsOfType<EffectData>();
        uVar9 = 0;
        do
        {
            if (lVar5.Length <= (uVar9))
            {
                index = 0;
                while (true)
                {
                    iVar3 = BONIGDDLPGB.Count;
                    if ((iVar3) <= (index))
                    {
                        return;
                    }
                    this_01 = BattlePartyManager.Instance;
                    iVar3 = BONIGDDLPGB[index];
                    pBVar7 = this_01.GetPawnByUID(iVar3, false);
                    if ((pBVar7) == (null))
                    {
                        break;
                    }
                    pBVar7.ChangeVisible(false);
                    this_02 = this.DIPCKCHPLMA;
                    iVar3 = BONIGDDLPGB[index];
                    this_02.Add(iVar3);
                    index = (index) + (1);
                }
            }
            ppEVar8 = lVar5[uVar9];
            bVar2 = ppEVar8.GetIsLooping();
            if (bVar2)
            {
                bVar2 = ppEVar8.GetIsPlaying();
                if (bVar2)
                {
                    this_00 = ppEVar8.GetParentObject() as BattlePawn;
                    bVar2 = this_00 != null;
                    if (bVar2)
                    {
                        iVar3 = this_00.GetUID();
                        bVar2 = BONIGDDLPGB.Contains(iVar3);
                        if (!(bVar2))
                        {
                            uVar9 = (uVar9) + (1);
                            continue;
                        }
                    }
                    ppEVar8.ShowHide();
                    this.FNLHDIOCAJK.Add(ppEVar8);
                }
            }
            uVar9 = (uVar9) + (1);
        } while (true);
    }
}