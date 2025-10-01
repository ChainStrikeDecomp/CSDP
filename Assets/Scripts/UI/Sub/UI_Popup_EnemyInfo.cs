using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Popup_EnemyInfo : BaseSubUI
{
    private GameDefine.CharacterPlacementTableStr FNEDCPPCJAL;
    private Transform CJLBMPLCAEL;

    public void Init(CharacterPlacementTableStr IKCKKINPFMC, bool OAEBEAEAGNJ)
    {
        TableManager pTVar1;
        Transform pTVar2;
        UIButton pUVar3;
        UILabel this_01;
        string LNENGBAHBKI;
        CharacterPlacementTableStr GStack_620;
        CharacterTableStr GStack_4a8;
        CharacterPlacementTableStr GStack_3f0;
        CharacterTableStr GStack_278;
        CharacterTableStr GStack_1c0;
        CharacterTableStr auStack_108;

        auStack_108 = new();
        pTVar1 = TableManager.Instance;
        GStack_1c0 = pTVar1.GetCharacterTable(IKCKKINPFMC.mCharacterTableID);
        auStack_108 = GStack_1c0;
        GStack_278 = GStack_1c0;
        GStack_3f0 = IKCKKINPFMC;
        this.Refresh(GStack_278, GStack_3f0, OAEBEAEAGNJ, false);
        GStack_4a8 = auStack_108;
        GStack_620 = IKCKKINPFMC;
        this.SetWidesprea(GStack_4a8, GStack_620, OAEBEAEAGNJ);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Exit");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, OnClickClose);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Title");
        this_01 = pTVar2.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        LNENGBAHBKI = pTVar1.GetDescription("battleready0011");
        this_01.text = LNENGBAHBKI;
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.OnClickClose();
        return;
    }

    private void OnClickClose()
    {
        throw new NotImplementedException();
    }

    private void SetWidesprea(GameDefine.CharacterTableStr HPFPEOIINDC, GameDefine.CharacterPlacementTableStr IKCKKINPFMC, bool OAEBEAEAGNJ)
    {
        throw new NotImplementedException();
    }

    private void Refresh(GameDefine.CharacterTableStr HPFPEOIINDC, GameDefine.CharacterPlacementTableStr IKCKKINPFMC, bool OAEBEAEAGNJ, bool KGLIHKFOEGA)
    {
        throw new NotImplementedException();
    }
}