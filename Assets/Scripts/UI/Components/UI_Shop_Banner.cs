using System.Collections.Generic;
using System;
using UnityEngine;
using System.Collections;
using System.Linq;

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
    private Action DBNLIMDEJFC;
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
}