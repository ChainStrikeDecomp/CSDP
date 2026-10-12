using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;
using static UIScrollView;

public class UI_Shop_Banner : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private GameObject JNBBENINIGL;
    private UIGrid KNLGJKILICE;
    private Transform BHLKLDPIONH;
    private UIScrollView IHNKHGMGELB;
    private GameObject FELACLMIEBO;
    private List<GameObject> LHPAEJGOIED;
    private SpringPanel BIEPIENJNAN;
    private int FLHFNBLFIHL;
    private int KFAECKEHIPD;
    private GameObject LJKCGPKBBLF;
    private GameObject MBCAPAJFOND;
    private Transform MDIGOBKOLLE;
    private GameObject JGCBHMIKEFE;
    private UIGrid HIOACHFLLGI;
    private List<GameObject> KMBCMCAJAJM;
    private List<GameObject> KFLFJEPMIGE;
    private List<GameObject> PNMLDGLEOKL;
    private IEnumerator OGCDCGMDGEO;
    private WaitForSeconds HAFOCFKDFFA;
    private int OEFOJNFACPL;
    private int JJLLPPBMAKL;
    private Action<int> KAFNPACJFHN;
    public Action DBNLIMDEJFC;
    private bool CNFOGIHDCKP;

    public void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UIGrid this_00;
        UIGrid pUVar4;
        UIScrollView pUVar5;
        SpringPanel pSVar6;
        pTVar2 = this.transform;
        this.JJMOAMBLDHO = pTVar2;
        pGVar3 = pTVar2.gameObject;
        this.JNBBENINIGL = pGVar3;
        this_00 = this.JJMOAMBLDHO.GetComponentInChildren<UIGrid>();
        pTVar2 = this_00.transform;
        this.BHLKLDPIONH = pTVar2;
        pUVar4 = pTVar2.GetComponent<UIGrid>();
        this.KNLGJKILICE = pUVar4;
        pUVar5 = this.JJMOAMBLDHO.GetComponent<UIScrollView>();
        this.IHNKHGMGELB = pUVar5;
        pTVar2 = this.BHLKLDPIONH.GetChild(0);
        pGVar3 = pTVar2.gameObject;
        this.FELACLMIEBO = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        this.FLHFNBLFIHL = (int) this.KNLGJKILICE.cellWidth;
        pSVar6 = this.JNBBENINIGL.GetComponent<SpringPanel>();
        this.BIEPIENJNAN = pSVar6;
        bVar1 = pSVar6 == null;
        if (bVar1)
        {
            pSVar6 = this.JNBBENINIGL.AddComponent<SpringPanel>();
            this.BIEPIENJNAN = pSVar6;
        }
        this.OEFOJNFACPL = 0;
        this.JJLLPPBMAKL = -(1);
        return;
    }

    public UI_Shop_Banner()
    {
        List<GameObject> pLVar1;
        WaitForSeconds this_00;

        pLVar1 = new();
        this.LHPAEJGOIED = pLVar1;
        pLVar1 = new();
        this.KMBCMCAJAJM = pLVar1;
        pLVar1 = new();
        this.KFLFJEPMIGE = pLVar1;
        pLVar1 = new();
        this.PNMLDGLEOKL = pLVar1;
        this_00 = new(5.0f);
        this.HAFOCFKDFFA = this_00;
        this.JJLLPPBMAKL = -(1);
    }

    public void Init_1(List<DisplayProductStr> CLPCNOCINAL, Action<UI_Shop_Banner, GameObject, DisplayProductStr, int> DJPNMFBJALH, Transform NJMMJHDKHIF, GameObject DIBKGHDNFEI, Transform FIDOMIANJPJ, Transform CEKFDJPGKGD, bool EKMJDDHKPIG, Action FAAJKIOMDPE, int JOGGNNCALBL)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        List<DisplayProductStr> this_01;
        UserInfo this_02;
        TableManager this_03;
        UIGrid pUVar4;
        GameObject pDVar5;
        IEnumerator routine;
        int iVar9;
        GameObject pGVar10;
        UIGrid pUVar11;
        UIScrollView pUVar12;
        Vector3 AOBHAHKJLNJ;
        DisplayProductStr GStack_100;
        DisplayProductStr GStack_e0;
        ShopObj GStack_c0;
        DisplayProductStr GStack_a0;
        
        var isAutoscroll = EKMJDDHKPIG;
        bVar2 = NJMMJHDKHIF == null;
        if (!(bVar2))
        {
            this_01 = new();
            iVar9 = 0;
            while (true)
            {
                iVar3 = CLPCNOCINAL.Count;
                if ((iVar3) <= (iVar9))
                {
                    break;
                }
                this_02 = UserInfo.Instance;
                GStack_a0 = CLPCNOCINAL[iVar9];
                GStack_e0 = GStack_a0;
                GStack_c0 = this_02.GetShopObj_1(GStack_e0);
                iVar1 = GStack_c0.mPurchaseCount;
                this_03 = TableManager.Instance;
                GStack_100 = CLPCNOCINAL[iVar9];
                iVar3 = GStack_100.mShopIdList[0];
                var auStack_200 = this_03.GetShopTable(iVar3);
                if ((((auStack_200.mRepeatPurchaseLimit) != (1)) || ((auStack_200.mShopType) == Shop_Type.Levelup)) || ((iVar1) < (auStack_200.mRepeatPurchaseCount)))
                {
                    GStack_a0 = CLPCNOCINAL[iVar9];
                    var auStack_200_1 = GStack_a0;
                    this_01.Add(auStack_200_1);
                }
                iVar9 = (iVar9) + (1);
            }
            this.StopAutoScroll();
            iVar3 = this_01.Count;
            this.KFAECKEHIPD = iVar3;
            this.MDIGOBKOLLE = NJMMJHDKHIF;
            this.JGCBHMIKEFE = DIBKGHDNFEI;
            bVar2 = NJMMJHDKHIF != null;
            if (bVar2)
            {
                pUVar4 = this.MDIGOBKOLLE.GetComponent<UIGrid>();
                this.HIOACHFLLGI = pUVar4;
            }
            pGVar10 = this.JGCBHMIKEFE;
            UtilityClass.SetActiveSafe(pGVar10, false);
            iVar9 = 0;
            while (true)
            {
                iVar3 = this.LHPAEJGOIED.Count;
                if ((iVar3) <= (iVar9))
                {
                    break;
                }
                pDVar5 = this.LHPAEJGOIED[iVar9];
                UtilityClass.SetActiveSafe(pDVar5, false);
                iVar9 = (iVar9) + (1);
            }
            iVar9 = 0;
            while (true)
            {
                iVar3 = this.KMBCMCAJAJM.Count;
                if ((iVar3) <= (iVar9))
                {
                    break;
                }
                pDVar5 = this.KMBCMCAJAJM[iVar9];
                UtilityClass.SetActiveSafe(pDVar5, false);
                iVar9 = (iVar9) + (1);
            }
            pGVar10 = this.JNBBENINIGL;
            if ((this_01) == (null))
            {
                bVar2 = false;
            }
            else
            {
                iVar3 = this_01.Count;
                bVar2 = (0) < (iVar3);
            }
            UtilityClass.SetActiveSafe(pGVar10, bVar2);
            bVar2 = FIDOMIANJPJ != null;
            if (bVar2)
            {
                pGVar10 = FIDOMIANJPJ.gameObject;
                this.LJKCGPKBBLF = pGVar10;
                UtilityClass.SetActiveSafe(pGVar10, false);
            }
            bVar2 = CEKFDJPGKGD != null;
            if (bVar2)
            {
                pGVar10 = CEKFDJPGKGD.gameObject;
                this.MBCAPAJFOND = pGVar10;
                UtilityClass.SetActiveSafe(pGVar10, false);
            }
            var x = this.JNBBENINIGL;
            bVar2 = x == null;
            if (!(bVar2))
            {
                bVar2 = this.JNBBENINIGL.activeSelf;
                if (bVar2)
                {
                    iVar9 = 0;
                    while (true)
                    {
                        iVar3 = this_01.Count;
                        if ((iVar3) <= (iVar9))
                        {
                            break;
                        }
                        var pMVar8 = this.AddSlot(iVar9);
                        this.AddNaviSlot(iVar9);
                        GStack_a0 = this_01[iVar9];
                        var auStack_200_2 = GStack_a0;
                        DJPNMFBJALH.Invoke(this, pMVar8, auStack_200_2, iVar9);
                        iVar9 = (iVar9) + (1);
                    }
                    pUVar11 = this.KNLGJKILICE;
                    pUVar11.Reposition();
                    pUVar11 = this.HIOACHFLLGI;
                    bVar2 = pUVar11 != null;
                    if (bVar2)
                    {
                        pUVar11 = this.HIOACHFLLGI;
                        pUVar11.Reposition();
                    }
                    pUVar12 = this.IHNKHGMGELB;
                    pUVar12.onMomentumMove = () =>
                    {
                        if ((this.KAFNPACJFHN) != (null))
                        {
                            this.KAFNPACJFHN.Invoke(this.JJLLPPBMAKL);
                        }
                        this.SetNavi(-(1));
                        if ((isAutoscroll) != (false))
                        {
                            this.StartAutoScroll();
                            return;
                        }
                        return;
                    };
                    pUVar12 = this.IHNKHGMGELB;
                    pUVar12.onStoppedMoving = () =>
                    {
                        if ((this.KAFNPACJFHN) != (null))
                        {
                            this.KAFNPACJFHN.Invoke(this.JJLLPPBMAKL);
                        }
                        this.SetNavi(-(1));
                        if ((isAutoscroll) != (false))
                        {
                            this.StartAutoScroll();
                        }
                        this.CNFOGIHDCKP = false;
                        return;
                    };
                    AOBHAHKJLNJ = Vector3.zero;
                    this.SetSpring(AOBHAHKJLNJ, 100.0f, () => this.SetNavi(-(1)));
                    if (isAutoscroll != false)
                    {
                        this.StartAutoScroll();
                    }
                    this.SetNavi(-(1));
                    iVar3 = this_01.Count;
                    iVar9 = 0;
                    if ((iVar3) != (0))
                    {
                        iVar9 = (JOGGNNCALBL) / (iVar3);
                    }
                    routine = this.MovePage((JOGGNNCALBL) - ((iVar9) * (iVar3)), isAutoscroll);
                    this.StartCoroutine(routine);
                    if ((FAAJKIOMDPE) != (null))
                    {
                        FAAJKIOMDPE.Invoke();
                    }
                }
            }
        }
        return;
    }

    public void Init(List<ShopStr> CLPCNOCINAL, Action<UI_Shop_Banner, GameObject, ShopStr> DJPNMFBJALH, Transform NJMMJHDKHIF, GameObject DIBKGHDNFEI, Transform FIDOMIANJPJ, Transform CEKFDJPGKGD, bool EKMJDDHKPIG, Action FAAJKIOMDPE, int JOGGNNCALBL)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        List<ShopStr> this_01;
        UserInfo this_02;
        UIGrid pUVar4;
        GameObject pDVar5;
        int iVar8;
        GameObject pGVar9;
        UIGrid pUVar10;
        UIScrollView pUVar11;
        Vector3 AOBHAHKJLNJ;
        ShopStr GStack_2a0;
        ShopObj GStack_1a0;
        ShopStr GStack_180;
        
        var isAutoscroll = EKMJDDHKPIG;
        this_01 = new();
        iVar8 = 0;
        while (true)
        {
            iVar3 = CLPCNOCINAL.Count;
            if ((iVar3) <= (iVar8))
            {
                break;
            }
            this_02 = UserInfo.Instance;
            GStack_180 = CLPCNOCINAL[iVar8];
            GStack_1a0 = this_02.GetShopObj(GStack_180.mId);
            iVar1 = GStack_1a0.mPurchaseCount;
            GStack_2a0 = CLPCNOCINAL[iVar8];
            if ((((GStack_2a0.mRepeatPurchaseLimit) != (1)) || ((GStack_2a0.mShopType) == Shop_Type.Levelup)) || ((iVar1) < (GStack_2a0.mRepeatPurchaseCount)))
            {
                GStack_2a0 = CLPCNOCINAL[iVar8];
                GStack_180 = GStack_2a0;
                this_01.Add(GStack_180);
            }
            iVar8 = (iVar8) + (1);
        }
        this.StopAutoScroll();
        iVar3 = this_01.Count;
        this.KFAECKEHIPD = iVar3;
        this.MDIGOBKOLLE = NJMMJHDKHIF;
        this.JGCBHMIKEFE = DIBKGHDNFEI;
        bVar2 = NJMMJHDKHIF != null;
        if (bVar2)
        {
            pUVar4 = this.MDIGOBKOLLE.GetComponent<UIGrid>();
            this.HIOACHFLLGI = pUVar4;
        }
        pGVar9 = this.JGCBHMIKEFE;
        UtilityClass.SetActiveSafe(pGVar9, false);
        iVar8 = 0;
        while (true)
        {
            iVar3 = this.LHPAEJGOIED.Count;
            if ((iVar3) <= (iVar8))
            {
                break;
            }
            pDVar5 = this.LHPAEJGOIED[iVar8];
            UtilityClass.SetActiveSafe(pDVar5, false);
            iVar8 = (iVar8) + (1);
        }
        iVar8 = 0;
        while (true)
        {
            iVar3 = this.KMBCMCAJAJM.Count;
            if ((iVar3) <= (iVar8))
            {
                break;
            }
            pDVar5 = this.KMBCMCAJAJM[iVar8];
            UtilityClass.SetActiveSafe(pDVar5, false);
            iVar8 = (iVar8) + (1);
        }
        pGVar9 = this.JNBBENINIGL;
        if ((this_01) == (null))
        {
            bVar2 = false;
        }
        else
        {
            iVar3 = this_01.Count;
            bVar2 = (0) < (iVar3);
        }
        UtilityClass.SetActiveSafe(pGVar9, bVar2);
        bVar2 = FIDOMIANJPJ != null;
        if (bVar2)
        {
            pGVar9 = FIDOMIANJPJ.gameObject;
            this.LJKCGPKBBLF = pGVar9;
            UtilityClass.SetActiveSafe(pGVar9, false);
        }
        bVar2 = CEKFDJPGKGD != null;
        if (bVar2)
        {
            pGVar9 = CEKFDJPGKGD.gameObject;
            this.MBCAPAJFOND = pGVar9;
            UtilityClass.SetActiveSafe(pGVar9, false);
        }
        var x = this.JNBBENINIGL;
        bVar2 = x == null;
        if (!(bVar2))
        {
            bVar2 = this.JNBBENINIGL.activeSelf;
            if (bVar2)
            {
                iVar8 = 0;
                while (true)
                {
                    iVar3 = this_01.Count;
                    if ((iVar3) <= (iVar8))
                    {
                        break;
                    }
                    var pMVar7 = this.AddSlot(iVar8);
                    GStack_2a0 = this_01[iVar8];
                    GStack_180 = GStack_2a0;
                    DJPNMFBJALH.Invoke(this, pMVar7, GStack_180);
                    this.AddNaviSlot(iVar8);
                    iVar8 = (iVar8) + (1);
                }
                pUVar10 = this.KNLGJKILICE;
                pUVar10.Reposition();
                pUVar10 = this.HIOACHFLLGI;
                bVar2 = pUVar10 != null;
                if (bVar2)
                {
                    pUVar10 = this.HIOACHFLLGI;
                    pUVar10.Reposition();
                }
                pUVar11 = this.IHNKHGMGELB;
                pUVar11.onMomentumMove = () =>
                {
                    if ((this.KAFNPACJFHN) != (null))
                    {
                        this.KAFNPACJFHN.Invoke(this.JJLLPPBMAKL);
                    }
                    this.SetNavi(-(1));
                    if ((isAutoscroll) != (false))
                    {
                        this.StartAutoScroll();
                        return;
                    }
                    return;
                };
                pUVar11 = this.IHNKHGMGELB;
                pUVar11.onStoppedMoving = () =>
                {
                    if ((this.KAFNPACJFHN) != (null))
                    {
                        KAFNPACJFHN.Invoke(JJLLPPBMAKL);
                    }
                    this.SetNavi(-(1));
                    if ((isAutoscroll) != (false))
                    {
                        this.StartAutoScroll();
                    }
                    this.CNFOGIHDCKP = false;
                    return;
                };
                AOBHAHKJLNJ = Vector3.zero;
                this.SetSpring(AOBHAHKJLNJ, 100.0f, () => SetNavi(-(1)));
                if (isAutoscroll != false)
                {
                    this.StartAutoScroll();
                }
                this.SetNavi(-(1));
                iVar3 = this_01.Count;
                iVar8 = 0;
                if ((iVar3) != (0))
                {
                    iVar8 = (JOGGNNCALBL) / (iVar3);
                }
                iVar8 = (JOGGNNCALBL) - ((iVar8) * (iVar3));
                if ((0) < (iVar8))
                {
                    do
                    {
                        this.Next(isAutoscroll);
                        iVar8 = (iVar8) + (-(1));
                    } while ((iVar8) != (0));
                }
                if ((FAAJKIOMDPE) != (null))
                {
                    FAAJKIOMDPE.Invoke();
                }
            }
        }
        return;
    }

    public void StopAutoScroll()
    {
        if (((this.LHPAEJGOIED) != (null)) && 1 < LHPAEJGOIED.Count)
        {
            if ((this.OGCDCGMDGEO) != (null))
            {
                this.StopAllCoroutines();
            }
            this.OGCDCGMDGEO = null;
        }
        return;
    }

    public void StartAutoScroll()
    {
        IEnumerator routine;
        if (((this.LHPAEJGOIED) != (null)) && 1 < LHPAEJGOIED.Count)
        {
            if ((this.OGCDCGMDGEO) != (null))
            {
                this.StopCoroutine(this.OGCDCGMDGEO);
            }
            routine = this.AutoScroll();
            this.OGCDCGMDGEO = routine;
            this.StartCoroutine(routine);
            return;
        }
        return;
    }

    public void SetNavi(int LIEGPKOJABD)
    {
        int iVar1;
        int iVar2;
        GameObject pDVar3;
        int index;
        GameObject BGPFPBHEKJL;
        float f;

        if ((LIEGPKOJABD) < (0))
        {
            f = this.BIEPIENJNAN.target.x;
            iVar1 = Mathf.RoundToInt(f);
            iVar2 = 0;
            if ((this.FLHFNBLFIHL) != (0))
            {
                iVar2 = (iVar1) / (this.FLHFNBLFIHL);
            }
            LIEGPKOJABD = Mathf.Abs(iVar2);
        }
        index = 0;
        do
        {
            iVar2 = this.KFLFJEPMIGE.Count;
            if ((iVar2) <= (index))
            {
                BGPFPBHEKJL = this.LJKCGPKBBLF;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, (LIEGPKOJABD) != (0));
                UtilityClass.SetActiveSafe(this.MBCAPAJFOND, (LIEGPKOJABD) != ((this.KFAECKEHIPD) + (-(1))));
                this.OEFOJNFACPL = LIEGPKOJABD;
                this.JJLLPPBMAKL = LIEGPKOJABD;
                if ((this.DBNLIMDEJFC) != (null))
                {
                    this.DBNLIMDEJFC.Invoke();
                    return;
                }
                return;
            }
            if ((index) <= (LIEGPKOJABD))
            {
                iVar2 = this.PNMLDGLEOKL.Count;
                iVar1 = this.KFLFJEPMIGE.Count;
                if ((iVar2) == (iVar1))
                {
                    pDVar3 = this.PNMLDGLEOKL[index];
                    UtilityClass.SetActiveSafe(pDVar3, false);
                }
            }
            pDVar3 = this.KFLFJEPMIGE[index];
            UtilityClass.SetActiveSafe(pDVar3, (LIEGPKOJABD) == (index));
            index = (index) + (1);
        } while (true);
    }

    public void SetSpring(Vector3 AOBHAHKJLNJ, float BBIKEJDNDIL, Action BPENLPIJFMM)
    {
        SpringPanel pSVar1;
        
        var onFinished = BPENLPIJFMM;
        pSVar1 = this.BIEPIENJNAN;
        pSVar1.target.x = AOBHAHKJLNJ.x;
        pSVar1.target.y = AOBHAHKJLNJ.y;
        pSVar1.target.z = AOBHAHKJLNJ.z;
        this.BIEPIENJNAN.strength = (BBIKEJDNDIL) + (BBIKEJDNDIL);
        pSVar1 = this.BIEPIENJNAN;
        pSVar1.onFinished = () => onFinished.Invoke();
        this.BIEPIENJNAN.enabled = true;
        return;
    }

    public void Next(bool EKMJDDHKPIG)
    {
        Vector3 AOBHAHKJLNJ;
        Vector3 AOBHAHKJLNJ_00;
        int iVar2;
        SpringPanel pSVar5;
        SpringPanel pSVar6;
        float f;
        Vector3 other;
        Vector3 VStack_60;

        this.StopAutoScroll();
        if ((EKMJDDHKPIG) && ((this.KAFNPACJFHN) != (null)))
        {
            this.KAFNPACJFHN.Invoke(this.JJLLPPBMAKL);
        }
        f = this.BIEPIENJNAN.target.x;
        iVar2 = Mathf.RoundToInt(f);
        iVar2 = Mathf.Abs(iVar2);
        pSVar5 = this.BIEPIENJNAN;
        if ((pSVar5) != (null))
        {
            if ((iVar2) < ((((this.KFAECKEHIPD) + (-(1))) * (this.FLHFNBLFIHL)) + (-(10))))
            {
                pSVar6 = this.BIEPIENJNAN;
                other.y = pSVar6.target.y;
                other.z = pSVar6.target.z;
                other.x = (pSVar5.target.x) - (this.FLHFNBLFIHL);
                VStack_60 = new(other.x, other.y, other.z);
                AOBHAHKJLNJ.z = VStack_60.z;
                AOBHAHKJLNJ.x = VStack_60.x;
                AOBHAHKJLNJ.y = VStack_60.y;
                this.SetSpring(AOBHAHKJLNJ, 8.0f, () => { });
                this.SetNaviNext();
            }
            else
            {
                VStack_60 = new(0, pSVar5.target.y, this.BIEPIENJNAN.target.z);
                AOBHAHKJLNJ_00.z = VStack_60.z;
                AOBHAHKJLNJ_00.x = VStack_60.x;
                AOBHAHKJLNJ_00.y = VStack_60.y;
                this.SetSpring(AOBHAHKJLNJ_00, 8.0f, () => { });
                this.SetNavi(0);
            }
            if (EKMJDDHKPIG)
            {
                this.StartAutoScroll();
            }
            return;
        }
    }

    public GameObject AddSlot(int IDMNGAEOCBB)
    {
        int iVar1;
        string value;
        Transform pTVar2;
        GameObject pDVar3;
        GameObject pUVar4;
        Vector3 VVar5;
        Vector3 VStack_60;
        int iStack_54;

        iVar1 = this.LHPAEJGOIED.Count;
        if ((iVar1) <= (IDMNGAEOCBB))
        {
            pUVar4 = this.FELACLMIEBO;
            pUVar4 = GameObject.Instantiate<GameObject>(pUVar4);
            iStack_54 = IDMNGAEOCBB;
            value = UtilityClass.StrFormat("Item_{0}", iStack_54);
            pUVar4.name = value;
            pTVar2 = pUVar4.transform;
            pTVar2.SetParent(this.BHLKLDPIONH);
            pTVar2 = pUVar4.transform;
            VVar5 = Vector3.one;
            pTVar2.localScale = VVar5;
            pTVar2 = pUVar4.transform;
            VStack_60 = new(0, 0, -300);
            VVar5.z = VStack_60.z;
            VVar5.x = VStack_60.x;
            VVar5.y = VStack_60.y;
            pTVar2.localPosition = VVar5;
            this.LHPAEJGOIED.Add(pUVar4);
        }
        pDVar3 = this.LHPAEJGOIED[IDMNGAEOCBB];
        UtilityClass.SetActiveSafe(pDVar3, true);
        pDVar3 = this.LHPAEJGOIED[IDMNGAEOCBB];
        return pDVar3;
    }

    public void AddNaviSlot(int IDMNGAEOCBB)
    {
        int iVar1;
        string value;
        Transform pTVar2;
        GameObject pDVar3;
        GameObject pUVar4;
        List<GameObject> pLVar5;
        Vector3 VVar6;
        Vector3 VStack_70;
        int iStack_64;

        iVar1 = this.KMBCMCAJAJM.Count;
        if ((iVar1) <= (IDMNGAEOCBB))
        {
            pUVar4 = this.JGCBHMIKEFE;
            pUVar4 = Instantiate<GameObject>(pUVar4);
            iStack_64 = IDMNGAEOCBB;
            value = UtilityClass.StrFormat("Dot_{0}", iStack_64);
            pUVar4.name = value;
            pTVar2 = pUVar4.transform;
            pTVar2.SetParent(this.MDIGOBKOLLE);
            pTVar2 = pUVar4.transform;
            VVar6 = Vector3.one;
            pTVar2.localScale = VVar6;
            pTVar2 = pUVar4.transform;
            VStack_70 = new(0, 0, -300);
            VVar6.z = VStack_70.z;
            VVar6.x = VStack_70.x;
            VVar6.y = VStack_70.y;
            pTVar2.localPosition = VVar6;
            UtilityClass.SetActiveSafe(pUVar4, true);
            this.KMBCMCAJAJM.Add(pUVar4);
            pLVar5 = this.KFLFJEPMIGE;
            pTVar2 = pUVar4.transform;
            pTVar2 = pTVar2.GetChild(0);
            pDVar3 = pTVar2.gameObject;
            pLVar5.Add(pDVar3);
            pDVar3 = this.KFLFJEPMIGE[IDMNGAEOCBB];
            UtilityClass.SetActiveSafe(pDVar3, false);
            pTVar2 = pUVar4.transform;
            iVar1 = pTVar2.childCount;
            if ((1) < (iVar1))
            {
                pLVar5 = this.PNMLDGLEOKL;
                pTVar2 = pUVar4.transform;
                pTVar2 = pTVar2.GetChild(1);
                pDVar3 = pTVar2.gameObject;
                pLVar5.Add(pDVar3);
                pDVar3 = this.PNMLDGLEOKL[IDMNGAEOCBB];
                UtilityClass.SetActiveSafe(pDVar3, false);
            }
        }
        pDVar3 = this.KMBCMCAJAJM[IDMNGAEOCBB];
        UtilityClass.SetActiveSafe(pDVar3, true);
        return;
    }

    public void InitCbDisableNewTag(Action KHEGDFADIMO)
    {
        this.DBNLIMDEJFC = KHEGDFADIMO;
        return;
    }

    public void InitFirstPage(int JOGGNNCALBL)
    {
        this.KAFNPACJFHN.Invoke(JOGGNNCALBL);
        return;
    }

    public void SetPageMoveAction(Action<int> HPKAGJKGDMC)
    {
        this.CNFOGIHDCKP = false;
        this.KAFNPACJFHN = (CJGEGNCJCGP) =>
        {
            if ((this.CNFOGIHDCKP) == (false))
            {
                HPKAGJKGDMC.Invoke(CJGEGNCJCGP);
            }
            this.CNFOGIHDCKP = true;
            return;
        };
        return;
    }

    public IEnumerator AutoScroll()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        UIManager pUVar2;
        BaseSubUI pBVar3;
        WaitForSeconds pWVar4;
        UI_Shop_Banner this_00;

        while (true)
        {
            this_00 = this;
            if ((1) < ((DKPPOLODFOJ) - (1U)))
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                if ((this_00) != (null))
                {
                    pWVar4 = this_00.HAFOCFKDFFA;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar4;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            DKPPOLODFOJ = -(1);
            pUVar2 = UIManager.Instance;
            pBVar3 = pUVar2.GetSubUI(UIManager.eSUB_UI.UI_Shop_Purchase_Popup);
            bVar1 = pBVar3 != null;
            if (!(bVar1))
            {
                pUVar2 = UIManager.Instance;
                pBVar3 = pUVar2.GetSubUI(UIManager.eSUB_UI.UI_Limitedgoods_Equip_Popup);
                bVar1 = pBVar3 != null;
                if (!(bVar1))
                {
                    pUVar2 = UIManager.Instance;
                    pBVar3 = pUVar2.GetSubUI(UIManager.eSUB_UI.UI_Limitedgoods_Relic_Popup);
                    bVar1 = pBVar3 != null;
                    if (!(bVar1))
                    {
                        pUVar2 = UIManager.Instance;
                        pBVar3 = pUVar2.GetSubUI(UIManager.eSUB_UI.UI_Limitedgoods_Direction_Popup);
                        bVar1 = pBVar3 != null;
                        if (!(bVar1))
                        {
                            bVar1 = this_00.IHNKHGMGELB.isDragging;
                            if ((!(bVar1)) && !this.IsHovered())
	                        {
                                this_00.Next(true);
                                this_00.CNFOGIHDCKP = false;
                                yield break;
                            }
                        }
                    }
                }
            }
            pWVar4 = this_00.HAFOCFKDFFA;
            DKPPOLODFOJ = 2;
            HNDLHAEMIJF = pWVar4;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public int GetCurrentPageIndex()
    {
        return this.OEFOJNFACPL;
    }

    public List<GameObject> GetScrollList(int IDMNGAEOCBB)
    {
        List<GameObject> this_00;
        GameObject item;
        int index;

        this_00 = new();
        if ((((this.LHPAEJGOIED) != (null)) && IDMNGAEOCBB < LHPAEJGOIED.Count && ((-(1)) < (IDMNGAEOCBB))))
        {
            index = 0;
            do
            {
                item = this.LHPAEJGOIED[index];
                this_00.Add(item);
                index = (index) + (1);
            } while ((index) <= (IDMNGAEOCBB));
        }
        return this_00;
    }

    public IEnumerator MovePage(int initScrollIndex, bool isAutoscroll)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForEndOfFrame this_00;
        UI_Shop_Banner this_01;
        int iVar1;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                this_01 = this;
                DKPPOLODFOJ = -(1);
                if ((0) < (initScrollIndex))
                {
                    iVar1 = 0;
                    do
                    {
                        this_01.Next((isAutoscroll) != (false));
                        iVar1 = (iVar1) + (1);
                    } while ((iVar1) < (initScrollIndex));
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = new();
                HNDLHAEMIJF = this_00;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public void SetNaviNext()
    {
        bool bVar1;
        int iVar2;
        GameObject this_00;
        int index;

        index = 0;
        while (true)
        {
            iVar2 = this.KFLFJEPMIGE.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            this_00 = this.KFLFJEPMIGE[index];
            bVar1 = this_00.activeSelf;
            if (bVar1)
            {
                this.SetNavi((index) + (1));
                return;
            }
            index = (index) + (1);
        }
        index = 0;
        this.SetNavi((index) + (1));
        return;
    }

    public bool IsHovered()
    {
        bool bVar1;
        UIButtonColor.State UVar2;
        int iVar3;
        GameObject pDVar4;
        UIButtonColor this_00;
        int index;

        index = 0;
        while (true)
        {
            iVar3 = this.LHPAEJGOIED.Count;
            if ((iVar3) <= (index))
            {
                return false;
            }
            pDVar4 = this.LHPAEJGOIED[index];
            if ((pDVar4) == (null))
            {
                break;
            }
            this_00 = pDVar4.GetComponent<UIButton>();
            pDVar4 = this.LHPAEJGOIED[index];
            bVar1 = pDVar4.activeSelf;
            if (bVar1)
            {
                bVar1 = this_00 != null;
                if (bVar1)
                {
                    UVar2 = this_00.state;
                    if ((UVar2) == (UIButtonColor.State.Pressed))
                    {
                        return true;
                    }
                }
            }
            index = (index) + (1);
        }
        return false;
    }

    public bool SetNaviNewTag(int IDMNGAEOCBB, bool HMJKFJGNEOP)
    {
        bool bVar1;
        GameObject pDVar3;

        if (((this.PNMLDGLEOKL) == (null)) || PNMLDGLEOKL.Count < IDMNGAEOCBB)
        {
            bVar1 = false;
        }
        else
        {
            pDVar3 = this.PNMLDGLEOKL[IDMNGAEOCBB];
            bVar1 = pDVar3.activeSelf;
            pDVar3 = this.PNMLDGLEOKL[IDMNGAEOCBB];
            UtilityClass.SetActiveSafe(pDVar3, HMJKFJGNEOP);
        }
        return bVar1;
    }

}