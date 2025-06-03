using System.Collections;
using System;
using System.Collections.Generic;
using UnityEngine;

public class UI_Lobby_Event_Banner : MonoBehaviour
{
    private const int KLGHDNBNLEO = 2;
    private List<HiveV4Info.BandBanner> IOMABNNEMMN;
    private int MFLECCKFAAK;
    private GameObject LIMLDLCKINB;
    private GameObject AOLBIDOEIIH;

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base");
        pGVar2 = pTVar1.gameObject;
        this.LIMLDLCKINB = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Scrollview");
        pGVar2 = pTVar1.gameObject;
        this.AOLBIDOEIIH = pGVar2;
        this.LIMLDLCKINB.SetActive(false);
        this.AOLBIDOEIIH.SetActive(false);
        return;
    }

    public void OnEnable()
    {
        int iVar1;
        IEnumerator routine;

        if ((this.IOMABNNEMMN) != (null))
        {
            iVar1 = this.IOMABNNEMMN.Count;
            if ((iVar1) != (0))
            {
                this.CreateBannerList();
                return;
            }
        }
        routine = this.LoadBannerInfo();
        this.StartCoroutine(routine);
        return;
    }

    private void CreateBannerList()
    {
        throw new NotImplementedException();
    }

    private IEnumerator LoadBannerInfo()
    {
        throw new NotImplementedException();
    }
}