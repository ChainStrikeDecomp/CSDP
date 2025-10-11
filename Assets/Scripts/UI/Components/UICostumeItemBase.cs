using System;
using UnityEngine;

public class UICostumeItemBase : MonoBehaviour
{
    private UISprite IJGPBHMDKNN;
    private UISprite MPJDPCIEBOM;
    private UISprite NKJACCKKMPO;
    private GameObject GNJOBNCFIIJ;

    public void Awake()
    {
        Transform pTVar1;
        UISprite pUVar2;
        GameObject pGVar3;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Portrait_Char");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.IJGPBHMDKNN = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Portrait");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.MPJDPCIEBOM = pUVar2;
        pTVar1 = pUVar2.transform;
        pTVar1 = pTVar1.Find("Back");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.NKJACCKKMPO = pUVar2;
        pTVar1 = this.MPJDPCIEBOM.transform;
        pTVar1 = pTVar1.Find("Item_Lock");
        pGVar3 = pTVar1.gameObject;
        this.GNJOBNCFIIJ = pGVar3;
        return;
    }

    public void SetLock(bool GNBOKKOFMPI)
    {
        GameObject this_00;
        this_00 = this.GNJOBNCFIIJ.gameObject;
        this_00.SetActive(GNBOKKOFMPI);
        return;
    }

    internal void SetData(GameDefine.EquipmentCostumeStr CDFDNGMFLDD)
    {
        throw new NotImplementedException();
    }
}