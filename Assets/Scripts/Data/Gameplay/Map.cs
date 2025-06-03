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
}