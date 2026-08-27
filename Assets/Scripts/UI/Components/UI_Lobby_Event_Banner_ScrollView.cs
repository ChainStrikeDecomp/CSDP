using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static HiveV4Info;

public class UI_Lobby_Event_Banner_ScrollView : MonoBehaviour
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
    private IEnumerator OGCDCGMDGEO;
    private WaitForSeconds HAFOCFKDFFA;
    private int JJLLPPBMAKL;
    private Action<int> KAFNPACJFHN;

    public void Init(List<BandBanner> NHMKJALDAOK, Action<GameObject, BandBanner> DJPNMFBJALH, bool EKMJDDHKPIG, Action FAAJKIOMDPE, int JOGGNNCALBL)
    {
        bool bVar1;
        int iVar2;
        GameObject BGPFPBHEKJL;
        IEnumerator routine;
        UIScrollView pUVar5;
        UIGrid pUVar6;
        int iVar7;
        GameObject pGVar8;
        UnityEngine.Object x;
        Vector3 AOBHAHKJLNJ;

        var isAutoscroll = EKMJDDHKPIG;
        this.StopAutoScroll();
        iVar2 = NHMKJALDAOK.Count;
        this.KFAECKEHIPD = iVar2;
        iVar7 = 0;
        while (true)
        {
            iVar2 = this.LHPAEJGOIED.Count;
            if ((iVar2) <= (iVar7))
            {
                break;
            }
            BGPFPBHEKJL = this.LHPAEJGOIED[iVar7];
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            iVar7 = (iVar7) + (1);
        }
        pGVar8 = this.JNBBENINIGL;
        if ((NHMKJALDAOK) == (null))
        {
            bVar1 = false;
        }
        else
        {
            iVar2 = NHMKJALDAOK.Count;
            bVar1 = (0) < (iVar2);
        }
        UtilityClass.SetActiveSafe(pGVar8, bVar1);
        x = this.JNBBENINIGL;
        bVar1 = x == null;
        if (!(bVar1))
        {
            bVar1 = this.JNBBENINIGL.activeSelf;
            if (bVar1)
            {
                iVar7 = 0;
                while (true)
                {
                    iVar2 = NHMKJALDAOK.Count;
                    if ((iVar2) <= (iVar7))
                    {
                        break;
                    }
                    pGVar8 = this.AddSlot(iVar7);
                    var pIStack_f8 = NHMKJALDAOK[iVar7];
                    DJPNMFBJALH.Invoke(pGVar8, pIStack_f8);
                    iVar7 = (iVar7) + (1);
                }
                pUVar6 = this.KNLGJKILICE;
                pUVar6.Reposition();
                pUVar5 = this.IHNKHGMGELB;
                pUVar5.onMomentumMove = () =>
                {
                    if ((this.KAFNPACJFHN) != (null))
                    {
                        this.KAFNPACJFHN.Invoke(this.JJLLPPBMAKL);
                    }
                    if ((isAutoscroll) == (false))
                    {
                        return;
                    }
                    this.StartAutoScroll();
                    return;
                };
                pUVar5 = this.IHNKHGMGELB;
                pUVar5.onStoppedMoving = () =>
                {
                    if ((this.KAFNPACJFHN) != (null))
                    {
                        this.KAFNPACJFHN.Invoke(this.JJLLPPBMAKL);
                    }
                    if ((isAutoscroll) == (false))
                    {
                        return;
                    }
                    this.StartAutoScroll();
                    return;
                };
                AOBHAHKJLNJ = Vector3.zero;
                this.SetSpring(AOBHAHKJLNJ, 100.0f, () =>
                {
                    this.SetNavi(-(1));
                    return;
                });
                if (isAutoscroll != false)
                {
                    this.StartAutoScroll();
                }
                iVar2 = NHMKJALDAOK.Count;
                iVar7 = 0;
                if ((iVar2) != (0))
                {
                    iVar7 = (JOGGNNCALBL) / (iVar2);
                }
                routine = this.MovePage((JOGGNNCALBL) - ((iVar7) * (iVar2)), isAutoscroll);
                this.StartCoroutine(routine);
                if ((FAAJKIOMDPE) != (null))
                {
                    FAAJKIOMDPE.Invoke();
                }
            }
        }
        return;
    }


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
        pTVar2 = this.JJMOAMBLDHO.Find("Slot");
        pGVar3 = pTVar2.gameObject;
        this.FELACLMIEBO = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        this.FLHFNBLFIHL = (int)this.KNLGJKILICE.cellWidth;
        pSVar6 = this.JNBBENINIGL.GetComponent<SpringPanel>();
        this.BIEPIENJNAN = pSVar6;
        bVar1 = pSVar6 == null;
        if (bVar1)
        {
            pSVar6 = this.JNBBENINIGL.AddComponent<SpringPanel>();
            this.BIEPIENJNAN = pSVar6;
        }
        this.JJLLPPBMAKL = -(1);
        return;
    }


    public UI_Lobby_Event_Banner_ScrollView()
    {
        List<GameObject> this_00;
        WaitForSeconds this_01;

        this_00 = new();
        this.LHPAEJGOIED = this_00;
        this_01 = new(5.0f);
        this.HAFOCFKDFFA = this_01;
        this.JJLLPPBMAKL = -(1);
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
            VStack_60 = Vector3.zero;
            VVar5.z = VStack_60.z;
            VVar5.x = VStack_60.x;
            VVar5.y = VStack_60.y;
            pTVar2.localPosition = VVar5;
            pUVar4.AddComponent<UI_Lobby_Event_Banner_GridItem>();
            this.LHPAEJGOIED.Add(pUVar4);
        }
        pDVar3 = this.LHPAEJGOIED[IDMNGAEOCBB];
        UtilityClass.SetActiveSafe(pDVar3, true);
        pDVar3 = this.LHPAEJGOIED[IDMNGAEOCBB];
        return pDVar3;
    }

    public void SetSpring(Vector3 AOBHAHKJLNJ, float BBIKEJDNDIL, Action BPENLPIJFMM)
    {
        SpringPanel pSVar1;

        pSVar1 = this.BIEPIENJNAN;
        pSVar1.target.x = AOBHAHKJLNJ.x;
        pSVar1.target.y = AOBHAHKJLNJ.y;
        pSVar1.target.z = AOBHAHKJLNJ.z;
        this.BIEPIENJNAN.strength = (BBIKEJDNDIL) + (BBIKEJDNDIL);
        pSVar1 = this.BIEPIENJNAN;
        pSVar1.onFinished = () => BPENLPIJFMM.Invoke();
        this.BIEPIENJNAN.enabled = true;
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

    public IEnumerator AutoScroll()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        UIManager pUVar2;
        BaseSubUI pBVar3;
        WaitForSeconds pWVar4;
        UI_Lobby_Event_Banner_ScrollView this_00;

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
                pWVar4 = this_00.HAFOCFKDFFA;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar4;
                yield return HNDLHAEMIJF; continue;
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
                            if ((!(bVar1)) && this.IsHovered())
	                        {
                                this_00.Next(true);
                                yield break;
                            }
                            pWVar4 = this_00.HAFOCFKDFFA;
                            DKPPOLODFOJ = 2;
                            HNDLHAEMIJF = pWVar4;
                            yield return HNDLHAEMIJF; continue;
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

    public void Next(bool EKMJDDHKPIG)
    {
        Vector3 AOBHAHKJLNJ;
        Vector3 AOBHAHKJLNJ_00;
        int iVar2;
        SpringPanel pSVar4;
        SpringPanel pSVar5;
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
        pSVar4 = this.BIEPIENJNAN;
        if ((iVar2) < ((((this.KFAECKEHIPD) + (-(1))) * (this.FLHFNBLFIHL)) + (-(10))))
        {
            pSVar5 = this.BIEPIENJNAN;
            other.y = pSVar5.target.y;
            other.z = pSVar5.target.z;
            other.x = (pSVar4.target.x) - (this.FLHFNBLFIHL);
            VStack_60 = new(other.x, other.y, other.z);
            AOBHAHKJLNJ.z = VStack_60.z;
            AOBHAHKJLNJ.x = VStack_60.x;
            AOBHAHKJLNJ.y = VStack_60.y;
            this.SetSpring(AOBHAHKJLNJ, 8.0f, () => { });
            iVar2 = 1;
        }
        else
        {
            VStack_60 = new(0, pSVar4.target.y, this.BIEPIENJNAN.target.z);
            AOBHAHKJLNJ_00.z = VStack_60.z;
            AOBHAHKJLNJ_00.x = VStack_60.x;
            AOBHAHKJLNJ_00.y = VStack_60.y;
            this.SetSpring(AOBHAHKJLNJ_00, 8.0f, () => { });
            iVar2 = 0;
        }
        this.JJLLPPBMAKL = iVar2;
        if (EKMJDDHKPIG)
        {
            this.StartAutoScroll();
        }
        return;
    }

    public void SetNavi(int LIEGPKOJABD)
    {
        int value;
        int iVar1;
        float f;

        if ((LIEGPKOJABD) < (0))
        {
            f = this.BIEPIENJNAN.target.x;
            iVar1 = Mathf.RoundToInt(f);
            value = 0;
            if ((this.FLHFNBLFIHL) != (0))
            {
                value = (int)((iVar1) / ((float)this.FLHFNBLFIHL));
            }
            LIEGPKOJABD = Mathf.Abs(value);
        }
        this.JJLLPPBMAKL = LIEGPKOJABD;
        return;
    }

    public IEnumerator MovePage(int initScrollIndex, bool isAutoscroll)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForEndOfFrame this_00;
        int iVar2;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                if ((0) < (initScrollIndex))
                {
                    iVar2 = 0;
                    do
                    {
                        this.Next((isAutoscroll) != (false));
                        iVar2 = (iVar2) + (1);
                    } while ((iVar2) < (initScrollIndex));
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
}