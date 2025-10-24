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
                this_02.ChangeVisible(1);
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

}