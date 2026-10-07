using System;
using UnityEngine;

public class EnterCount : MonoBehaviour
{
    public GameObject mGo;
    public UILabel mLbEnter;
    public UILabel mLbNum;
    public UIButton mBtAdd;
    public GameObject mGoDim;
    public UIButtonScale mButtonScale;

    public virtual void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        Transform pTVar3;
        UILabel pUVar4;
        UIButton pUVar5;
        UIButtonScale pUVar6;
        TableManager this_00;
        string LNENGBAHBKI;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enter_Count_Bg");
        pGVar2 = this.gameObject;
        this.mGo = pGVar2;
        pTVar3 = pTVar1.Find("Label_Enter");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.mLbEnter = pUVar4;
        pTVar3 = pTVar1.Find("Label_Num");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.mLbNum = pUVar4;
        pTVar3 = pTVar1.Find("Btn_Add");
        pUVar5 = pTVar3.GetComponent<UIButton>();
        this.mBtAdd = pUVar5;
        pTVar1 = pTVar1.Find("Btn_Add/Dim");
        pGVar2 = pTVar1.gameObject;
        this.mGoDim = pGVar2;
        pUVar6 = this.mBtAdd.GetComponent<UIButtonScale>();
        this.mButtonScale = pUVar6;
        pUVar4 = this.mLbEnter;
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("awaken_dungeon_txt_04");
        pUVar4.text = LNENGBAHBKI;
        return;
    }

    public void Set(int HFLBOOGDAIF, int HNBCIIJEDDE, Action KECDAHMHGMD)
    {
        var buyAction = KECDAHMHGMD;
        this.Set_1(HFLBOOGDAIF, HNBCIIJEDDE);
        EventDelegate.Set(mBtAdd.onClick, () => buyAction.Invoke());
        return;
    }

    public void Set_1(int HFLBOOGDAIF, int HNBCIIJEDDE)
    {
        bool bVar1;
        string LNENGBAHBKI;
        UILabel this_00;
        int iStack_48;
        int iStack_44;

        var x = this.mGo;
        bVar1 = x == null;
        if (bVar1)
        {
            this.Awake();
        }
        this_00 = this.mLbNum;
        iStack_44 = HFLBOOGDAIF;
        iStack_48 = HNBCIIJEDDE;
        LNENGBAHBKI = UtilityClass.StrFormat_1("{0:N0}/{1:N0}", iStack_44, iStack_48);
        this_00.text = LNENGBAHBKI;
        this.mBtAdd.enabled = (HFLBOOGDAIF) == (0);
        this.mButtonScale.enabled = (HFLBOOGDAIF) == (0);
        UtilityClass.SetActiveSafe(this.mGoDim, (HFLBOOGDAIF) != (0));
        UtilityClass.SetActiveSafe(this.mGo, true);
        return;
    }
}