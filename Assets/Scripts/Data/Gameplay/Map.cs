using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class Map : UnityEngine.Object
{

    private GameObject[] GKBBEBFIMKI;
    private MeshRenderer[] CFGOEFILLOG;
    private GameObject[] CAHFKLLIIGJ;
    private MeshRenderer[] PJNPCCHFAIH;
    private GameObject FKDEHPCOFPC;
    private MapData FBOEEPOKGLK;
    private MapData_Extend ACKAFMACNJB;
    private MeshRenderer ABLFIKDPHPO;
    private BackImage HMDDIDAANFA;
    private EffectData[] BIOMMDAMBGL;
    private EffectData[] ICIHDDICGAC;
    private WarningTileInfo[] IJKCBJOLJEB;
    private int HOEBGKOHCJD;
    private int GPALPMBAOHK;
    private GameDefine.IntRect BGCNKKNPJMA;
    private List<Animator> HGCMEFPEDDD;
    private List<EffectData> BBPJEICENJD;
    private List<GameObject> MDGMKJFHNJH;
    private MapAnimation IOAOBINFGJN;
    private GameObject KPEELIOAEIA;
    private BattlePawn JGIJGBGEHPJ;
    private int IHNKPIAAMAO;

    public struct WarningTileInfo
    {

        public EffectData mWarningTileEffect;
        public List<int> mListPawnUID;
        public bool mIsScreenDirectionHide;
    }

    public Map(string KMLDOHHALMP, int GNGIKHOCIPA, int CGLMKHKNBPA, string ONGEHIIKOBB, int NIAOLDPKEHA)
    {
        int iVar1;
        bool bVar2;
        UPResourceManager pUVar3;
        GameObject pOVar4;
        RuntimeAnimatorController pOVar5;
        string pSVar5;
        List<GameObject> pLVar6;
        List<Animator> pLVar7;
        List<EffectData> this_00;
        GameObject[] pGVar7;
        MeshRenderer[] pMVar8;
        GameObject this_01;
        Animator this_02;
        GameObject pGVar9;

        pUVar3 = UPResourceManager.Instance;
        pOVar4 = pUVar3.LoadResource<GameObject>(KMLDOHHALMP, null, -(1), null, UPSoundManager.Type.None);
        this.FKDEHPCOFPC = pOVar4;
        bVar2 = pOVar4 == null;
        if (bVar2)
        {
            pSVar5 = string.Concat("failed instance map: ", KMLDOHHALMP);
            LogClass.DebugLogError(pSVar5, null);
            return;
        }
        pGVar9 = this.FKDEHPCOFPC;
        UtilityClass.SetActiveSafe(pGVar9, false);
        this.HOEBGKOHCJD = GNGIKHOCIPA;
        this.GPALPMBAOHK = CGLMKHKNBPA;
        pLVar7 = new();
        this.HGCMEFPEDDD = pLVar7;
        this_00 = new();
        this.BBPJEICENJD = this_00;
        pLVar6 = new();
        this.MDGMKJFHNJH = pLVar6;
        iVar1 = (this.GPALPMBAOHK) * (this.HOEBGKOHCJD);
        pGVar7 = new GameObject[iVar1];
        this.GKBBEBFIMKI = pGVar7;
        pMVar8 = new MeshRenderer[iVar1];
        this.CFGOEFILLOG = pMVar8;
        pGVar7 = new GameObject[iVar1];
        this.CAHFKLLIIGJ = pGVar7;
        pMVar8 = new MeshRenderer[iVar1];
        this.PJNPCCHFAIH = pMVar8;
        this.IOAOBINFGJN = null;
        this.JGIJGBGEHPJ = null;
        this.IHNKPIAAMAO = 5;
        bVar2 = string.IsNullOrEmpty(ONGEHIIKOBB);
        if (!(bVar2))
        {
            pUVar3 = UPResourceManager.Instance;
            this_01 = pUVar3.LoadResource<GameObject>(GameDefine.ADDITIONAL_EFFECT_CAMERA, null, -(1), null, UPSoundManager.Type.None);
            this.KPEELIOAEIA = this_01;
            this_02 = this_01.GetComponentInChildren<Animator>();
            pUVar3 = UPResourceManager.Instance;
            pOVar5 = pUVar3.LoadResource<RuntimeAnimatorController>(ONGEHIIKOBB, null, -(1), null, UPSoundManager.Type.None);
            bVar2 = pOVar5 == null;
            if (bVar2)
            {
                pSVar5 = UtilityClass.StrFormat("AdditionalEffectCamera Controller Null: {0}", ONGEHIIKOBB);
                LogClass.DebugLogError(pSVar5, null);
            }
            this_02.runtimeAnimatorController = pOVar5;
            pGVar9 = this.KPEELIOAEIA;
            UtilityClass.SetActiveSafe(pGVar9, false);
        }
        this.SetTransform();
    }

    private void SetTransform()
    {
        throw new NotImplementedException();
    }

    public void HideAttackRange(bool PLANKJMLMDI)
    {
        if (PLANKJMLMDI)
        {
            this.HideAttackRange_SelectPawn();
            return;
        }
        this.HideAttackRange_UnSelectPawn();
        return;
    }

    public void HideAttackRange_SelectPawn()
    {
        bool bVar1;
        UI_Battle this_00;
        BattlePawn x;
        GameObject[] pGVar3;
        GameObject BGPFPBHEKJL;
        uint uVar4;
        uVar4 = 0;
        while (true)
        {
            if ((this.GKBBEBFIMKI.Length) <= (uVar4))
            {
                break;
            }
            pGVar3 = this.GKBBEBFIMKI;
            BGPFPBHEKJL = pGVar3[uVar4];
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            uVar4 = (uVar4) + (1);
        }
        x = this.JGIJGBGEHPJ;
        bVar1 = x != null;
        if (!(bVar1))
        {
            return;
        }
        this_00 = UI_Battle.Instance;
        this_00.OffTargetMark();
        return;
    }

    public void HideAttackRange_UnSelectPawn()
    {
        GameObject[] pGVar2;
        GameObject BGPFPBHEKJL;
        uint uVar3;
        uVar3 = 0;
        while (true)
        {
            if ((this.CAHFKLLIIGJ.Length) <= (uVar3))
            {
                return;
            }
            pGVar2 = this.CAHFKLLIIGJ;
            if ((pGVar2.Length) <= (uVar3))
            {
                break;
            }
            BGPFPBHEKJL = pGVar2[uVar3];
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            uVar3 = (uVar3) + (1);
        }
    }

    internal void ShowAttackRange(bool PLANKJMLMDI, List<Vector2> LEFFDGDJLMK, GameDefine.ETILE_SHOW_COLOR_TYPE MNHMJBLHNJF, BattlePawn IGBLBAECHJP = null, GameDefine.BattlePawnSkillStr NMFCICMOPHD = default)
    {
        throw new NotImplementedException();
    }

    public void HideTileMarkForTutorial(Vector2 ILFONPCPNGD)
    {
        int uVar1;
        EffectData[] pEVar3;

        if ((this.ICIHDDICGAC) != (null))
        {
            uVar1 = this.GetIndex(ILFONPCPNGD);
            if ((-(1)) < (uVar1))
            {
                pEVar3 = this.ICIHDDICGAC;
                pEVar3[uVar1].Stop(false);
                return;
            }
        }
        return;
    }

    public int GetIndex(Vector2 IMPDMNPAFLN)
    {
        int iVar1;
        int iVar2;
        int iVar3;

        iVar1 = Mathf.FloorToInt(IMPDMNPAFLN.x);
        iVar2 = Mathf.FloorToInt(IMPDMNPAFLN.y);
        iVar3 = -(1);
        if (((-(1)) < (iVar1)) && ((iVar1) < (this.HOEBGKOHCJD)))
        {
            iVar3 = -1;
            if (-1 < iVar2 && iVar2 < GPALPMBAOHK)
            {
                iVar3 = (iVar1) + ((this.HOEBGKOHCJD) * (iVar2));
            }
        }
        return iVar3;
    }

    public void ShowTileMarkForTutorial(Vector2 ILFONPCPNGD)
    {
        int IDMNGAEOCBB;
        EffectData[] pEVar3;
        EffectData this_00;
        Vector3 VVar6;

        if ((this.ICIHDDICGAC) != (null))
        {
            IDMNGAEOCBB = this.GetIndex(ILFONPCPNGD);
            if ((-(1)) < (IDMNGAEOCBB))
            {
                pEVar3 = this.ICIHDDICGAC;
                this_00 = pEVar3[IDMNGAEOCBB];
                VVar6 = this.GetTilePosition(IDMNGAEOCBB);
                this_00.Play_1(null, string.Empty, VVar6, 1.0f, Vector3.zero, false);
                return;
            }
        }
        return;
    }

    public Vector3 GetTilePosition(int IDMNGAEOCBB)
    {
        int iVar1;
        int iVar2;
        Vector3 VVar3;
        Vector3 other;
        Vector3 local_20;

        iVar1 = this.HOEBGKOHCJD;
        iVar2 = 0;
        if ((iVar1) != (0))
        {
            iVar2 = (IDMNGAEOCBB) / (iVar1);
        }
        other.x = ((IDMNGAEOCBB) - ((iVar2) * (iVar1))) + (0.5f);
        other.z = (iVar2) + (0.5f);
        other.y = 0.01f;
        local_20 = other;
        VVar3 = local_20;
        return VVar3;
    }

}