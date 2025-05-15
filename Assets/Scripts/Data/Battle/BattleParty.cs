using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleParty
{
    private const int IABMINHBDFM = 2;
    private GameDefine.EPARTY_TYPE BHJLJAGLKLO;
    private GameDefine.EPARTY_TYPE LOHAAKJEKDK;
    private BattleController OLLHKJLKODJ;
    private WeakReference LLENMADDOLI;
    private int FAAMEPPGLAJ;
    private bool DNIKGCOGGJD;
    private int NGIGBBMBJFB;
    private int EGCLGMGOJHH;
    private GameDefine.BattlePawnStatStr PFILMOFNBNE;
    private List<int> DGMCDKPANPE;
    private List<int> LGABNHJKCEG;
    private List<int> PDPINFFHALN;
    private List<int> OGHFENEDLJG;
    private bool HMJJCCNAMAO;
    private bool LGMJPBGNDOB;
    private bool AEIJALINIAJ;
    private bool JPJEGFMPCKA;
    private int DEFDPFEDBGL;
    private int MFPECPMJAEF;
    private int DJNAHDGNPGK;
    private int KFIHJBINFON;
    private int OHJCGBDFCJO;
    private GameDefine.ETURN_START_TYPE LJBJLCNOLLK;
    private bool KEGCPGBKMAD;
    private bool FCFJANJDLCN;
    private bool NLHDENBIAKF;
    private GameDefine.ObjectBuffInfoStr FLHEBFNEFHG;
    private GameDefine.ObjectBuffInfoStr GDIBNNELOEC;
    private int PDPODKMDLOD;
    private int NBHFPHBGCBC;
    private List<int> IEHGODOGFPJ;
    private WaitForSeconds KGEOFMGCKGM;
    private int OLEMIJPGFBC;
    private int LGMKAEKPHOI;
    private int DGCAJDFNEIH;
    private int CFBHHFIMKAF;
    private List<int> GOPPHBPBLCK;
    private bool GKPGLEMPEIG;
    private bool OGDMHOCDAPG;
    private int GCHKLJCILNK;
    private bool HCHPDHCCKBN;
    private int HBCEKNIMMEA;
    private float HOKJFJGNJHI;
    private EffectData OBMIMKKGFKO;
    private EffectData MCNEOIBBMAK;
    private EffectData NLJIICHJONN;
    public GameObject[] mShareDamageObjectArray;
    public SkinnedMeshRenderer[] mShareDamageLineSkinnedMeshRendererArray;
    public Transform[] mShareDamageLineTransformArray;
    public int mShareDamageLineIndex;

    public void OnDestroy()
    {
        BattleController obj;
        List<int> pLVar1;

        obj = this.OLLHKJLKODJ;
        this.LLENMADDOLI = null;
        this.NGIGBBMBJFB = 0;
        this.EGCLGMGOJHH = 0;
        this.PDPODKMDLOD = 0;
        if ((obj) != (null))
        {
            UnityEngine.Object.Destroy(obj);
            this.OLLHKJLKODJ = null;
        }
        this.LGABNHJKCEG.Clear();
        this.LGABNHJKCEG = null;
        this.DGMCDKPANPE.Clear();
        this.DGMCDKPANPE = null;
        this.PDPINFFHALN.Clear();
        this.PDPINFFHALN = null;
        this.OGHFENEDLJG.Clear();
        pLVar1 = this.FLHEBFNEFHG.mSkillLevelList;
        this.OGHFENEDLJG = null;
        pLVar1.Clear();
        pLVar1 = this.FLHEBFNEFHG.mSkillTableIDList;
        pLVar1.Clear();
        pLVar1 = this.GDIBNNELOEC.mSkillLevelList;
        pLVar1.Clear();
        pLVar1 = this.GDIBNNELOEC.mSkillTableIDList;
        pLVar1.Clear();
        this.IEHGODOGFPJ.Clear();
        return;
    }

    public void OnUpdate()
    {
        throw new NotImplementedException();
    }

    public BattleParty()
    {
        WaitForSeconds this_00;
        GameObject[] pGVar1;
        SkinnedMeshRenderer[] pSVar2;
        Transform[] pTVar3;
        List<int> pLVar4;
        WeakReference this_01;

        this_00 = new(0.4f);
        this.KGEOFMGCKGM = this_00;
        pGVar1 = new GameObject[10];
        this.mShareDamageObjectArray = pGVar1;
        pSVar2 = new SkinnedMeshRenderer[10];
        this.mShareDamageLineSkinnedMeshRendererArray = pSVar2;
        pTVar3 = new Transform[10];
        this.mShareDamageLineTransformArray = pTVar3;
        this.FAAMEPPGLAJ = 0;
        pLVar4 = new();
        this.LGABNHJKCEG = pLVar4;
        pLVar4 = new();
        this.DGMCDKPANPE = pLVar4;
        this.BHJLJAGLKLO = 0;
        this.LOHAAKJEKDK = 0;
        this.OLLHKJLKODJ = null;
        this_01 = new(this);
        this.LLENMADDOLI = this_01;
        this.DNIKGCOGGJD = false;
        this.PDPODKMDLOD = 0;
        pLVar4 = new();
        this.IEHGODOGFPJ = pLVar4;
        this.OGDMHOCDAPG = false;
        this.HCHPDHCCKBN = false;
        this.HBCEKNIMMEA = 0;
        this.HOKJFJGNJHI = 0.0f;
        this.DEFDPFEDBGL = 0;
        this.MFPECPMJAEF = 0;
        this.DJNAHDGNPGK = 0;
        this.NBHFPHBGCBC = 0;
        this.OLEMIJPGFBC = 0;
        this.LGMKAEKPHOI = 0;
        pLVar4 = new();
        this.PDPINFFHALN = pLVar4;
        pLVar4 = new();
        this.OGHFENEDLJG = pLVar4;
        this.mShareDamageLineIndex = 0;
        this.DGCAJDFNEIH = 0;
        this.CFBHHFIMKAF = 0;
        this.FLHEBFNEFHG.mSkillTableIDList = null;
        this.FLHEBFNEFHG.mSkillLevelList = null;
        this.HMJJCCNAMAO = false;
        this.LGMJPBGNDOB = false;
        this.AEIJALINIAJ = false;
        this.JPJEGFMPCKA = false;
        this.NLHDENBIAKF = false;
        this.KEGCPGBKMAD = false;
        this.FCFJANJDLCN = false;
        this.LJBJLCNOLLK = 0;
        pLVar4 = new();
        this.FLHEBFNEFHG.mSkillLevelList = pLVar4;
        pLVar4 = new();
        this.FLHEBFNEFHG.mSkillTableIDList = pLVar4;
        this.GDIBNNELOEC.mSkillTableIDList = null;
        this.GDIBNNELOEC.mSkillLevelList = null;
        pLVar4 = new();
        this.GDIBNNELOEC.mSkillLevelList = pLVar4;
        pLVar4 = new();
        this.GDIBNNELOEC.mSkillTableIDList = pLVar4;
        pLVar4 = new();
        this.GOPPHBPBLCK = pLVar4;
        this.GKPGLEMPEIG = true;
        return;
    }
}
