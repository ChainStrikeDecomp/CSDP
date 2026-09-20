using System;
using UnityEngine;
using static GameDefine;

public class UI_Char_Trans_Complete : BaseSubUI
{
    private UISprite ADPGKHJFOIO;
    private UILabel JIMGMADDNNG;
    private GameObject BOJEDACNLGE;
    private UILabel HGCFHCLGHAM;

    public override void Awake()
    {
        Transform pTVar1;
        UISprite pUVar2;
        UILabel pUVar3;
        TableManager this_00;
        string LNENGBAHBKI;
        GameObject BGPFPBHEKJL;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Slot_Trans/Common_CharacterInfo/Portrait");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Slot_Trans/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("guardianmanage_0259_enter");
        pUVar3.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Complete/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.HGCFHCLGHAM = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Slot_Trans/Label_Level");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.JIMGMADDNNG = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Slot_Trans/Common_CharacterInfo/Frame_Legend");
        BGPFPBHEKJL = pTVar1.gameObject;
        this.BOJEDACNLGE = BGPFPBHEKJL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        TableManager pTVar2;
        string pSVar3;
        string ppSVar4;
        UILabel pUVar5;
        GameObject BGPFPBHEKJL;
        UISprite AFGHGGHIJIN;
        CharacterObj GStack_360;
        CharacterTableStr GStack_1c0;
        CharacterTableStr GStack_108;
        int local_44;
        CharRscTableStr auStack_270;

        pTVar2 = TableManager.Instance;
        GStack_1c0 = pTVar2.GetCharacterTable(EANLOPNHBIE.mID);
        GStack_108 = GStack_1c0;
        var local_1e8 = Inlined.FUN_01a25344(EANLOPNHBIE);
        var local_2a0 = local_1e8;
        auStack_270 = new();
        Inlined.FUN_01a25648(ref auStack_270, GStack_108, local_2a0);
        AFGHGGHIJIN = this.ADPGKHJFOIO;
        UIUtilityClass.SetSprite(auStack_270.mPortraitSprite, AFGHGGHIJIN);
        pUVar5 = this.JIMGMADDNNG;
        GStack_360 = EANLOPNHBIE;
        local_44 = UIUtilityClass.GetCharMaxLv(GStack_360);
        pSVar3 = Inlined.FUN_024e61d4(local_44);
        pUVar5.text = pSVar3;
        BGPFPBHEKJL = this.BOJEDACNLGE;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (GStack_108.mLegendType) == ELEGEND_CHAR_TYPE.BIRTH);
        pUVar5 = this.HGCFHCLGHAM;
        if ((EANLOPNHBIE.mUltimate_transcendence_level) < (1))
        {
            pTVar2 = TableManager.Instance;
            ppSVar4 = "guardianmanage_0258";
        }
        else
        {
            pTVar2 = TableManager.Instance;
            ppSVar4 = "guardianmanage_0258_1";
        }
        pSVar3 = pTVar2.GetDescription(ppSVar4);
        pUVar5.text = pSVar3;
        return;
    }
}