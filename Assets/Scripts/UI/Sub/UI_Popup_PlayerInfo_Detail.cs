using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Popup_PlayerInfo_Detail : BaseSubUI
{
    private Transform CJLBMPLCAEL;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private GameDefine.CharacterTableStr NGGAIBLPEGG;
    private readonly int IPDBPLBPLCO;

    public UI_Popup_PlayerInfo_Detail()
    {
        IPDBPLBPLCO = 1;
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

    public void Init(CharacterObj EANLOPNHBIE, List<EquipmentObj> JKPIFMEIOFG, CharEquipmentObj HFIKGAKHIAM)
    {
        TableManager pTVar1;
        Transform pTVar2;
        UIButton pUVar3;
        UILabel this_01;
        string LNENGBAHBKI;
        int iVar4;
        CharEquipmentObj GStack_4e0;
        EquipmentCostumeStr pIStack_3c8;
        CharacterObj GStack_3a0;
        EquipmentCostumeStr pIStack_1f8;
        CharacterTableStr auStack_1d0;
        CharacterTableStr GStack_118;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        iVar4 = this.FHKHNNOKAMK.mID;
        pTVar1 = TableManager.Instance;
        GStack_118 = pTVar1.GetCharacterTable(iVar4);
        this.NGGAIBLPEGG = GStack_118;
        iVar4 = this.FHKHNNOKAMK.mLevel;
        auStack_1d0 = GStack_118;
        pIStack_1f8 = Inlined.FUN_01a25344(EANLOPNHBIE);
        this.InitCharacterInfo(auStack_1d0, iVar4, pIStack_1f8);
        GStack_3a0 = this.FHKHNNOKAMK;
        this.InitStat(GStack_3a0, JKPIFMEIOFG);
        iVar4 = 0xb8;
        pIStack_3c8 = Inlined.FUN_01a25344(EANLOPNHBIE);
        this.InitSkill(this.NGGAIBLPEGG, iVar4, pIStack_3c8);
        GStack_4e0 = HFIKGAKHIAM;
        this.InitInstalledSlots(JKPIFMEIOFG, GStack_4e0);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Exit");
        pUVar3 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3.onClick, () =>
        {
            UIManager pUVar1;

            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo_Detail);
            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
            return;
        });
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Title");
        this_01 = pTVar2.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        LNENGBAHBKI = pTVar1.GetDescription("collection_txt_0003");
        this_01.text = LNENGBAHBKI;
        return;
    }

    private void InitInstalledSlots(List<GameDefine.EquipmentObj> JKPIFMEIOFG, GameDefine.CharEquipmentObj HFIKGAKHIAM)
    {
        throw new NotImplementedException();
    }

    private void InitSkill(GameDefine.CharacterTableStr HPFPEOIINDC, int LHKPECKFEBM, GameDefine.EquipmentCostumeStr CDFDNGMFLDD)
    {
        throw new NotImplementedException();
    }

    private void InitStat(GameDefine.CharacterObj EANLOPNHBIE, List<GameDefine.EquipmentObj> JKPIFMEIOFG)
    {
        throw new NotImplementedException();
    }

    private void InitCharacterInfo(GameDefine.CharacterTableStr HPFPEOIINDC, int IJFCHKBNFIN, GameDefine.EquipmentCostumeStr CDFDNGMFLDD)
    {
        throw new NotImplementedException();
    }
}