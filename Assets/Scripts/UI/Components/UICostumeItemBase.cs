using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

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

    public void SetData(EquipmentCostumeStr CDFDNGMFLDD)
    {
        TableManager pTVar1;
        UIAtlas LNENGBAHBKI;
        string LNENGBAHBKI_00;
        List<CharacterTableStr> this_00;
        GameObject pGVar2;
        UISprite pUVar3;
        EquipmentCostumeStr GStack_2f0;
        CharacterTableStr GStack_240;
        CommonRscStr GStack_188;
        EquipmentCostumeTableStr GStack_168;
        CharacterTableStr GStack_118;

        GStack_118 = new();
        pTVar1 = TableManager.Instance;
        GStack_168 = pTVar1.GetEquipmentCostumeTable(CDFDNGMFLDD.mTableID);
        pTVar1 = TableManager.Instance;
        GStack_188 = pTVar1.GetCommonRscInfoByKeyWithLanguage(GStack_168.mIcon);
        pUVar3 = this.MPJDPCIEBOM;
        LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_188.mRsc1);
        pUVar3.atlas = LNENGBAHBKI;
        this.MPJDPCIEBOM.spriteName = GStack_188.mRsc1_Sprite;
        pUVar3 = this.NKJACCKKMPO;
        LNENGBAHBKI_00 = UIUtilityClass.GetSpriteName_EquipBackground((GStack_168.mGrade) + (-(1)));
        pUVar3.spriteName = LNENGBAHBKI_00;
        pTVar1 = TableManager.Instance;
        this_00 = pTVar1.GetCharacterTableListByGroupId(GStack_168.mCharGroup);
        GStack_240 = this_00[0];
        GStack_118 = GStack_240;
        GStack_2f0 = CDFDNGMFLDD;
        CharRscTableStr auStack_2c8 = new();
        Inlined.FUN_01a25648(ref auStack_2c8, GStack_118, GStack_2f0);
        UIUtilityClass.SetSprite(auStack_2c8.mPortraitSprite, this.IJGPBHMDKNN);
        pGVar2 = this.GNJOBNCFIIJ.gameObject;
        pGVar2.SetActive((CDFDNGMFLDD.mLock) != (false));
        pGVar2 = this.gameObject;
        pGVar2.SetActive(true);
        return;
    }

    public void Empty()
    {
        GameObject this_00;
        this_00 = this.gameObject;
        this_00.SetActive(false);
        return;
    }

}