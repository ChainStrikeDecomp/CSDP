using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Pvp_Rival : BaseSubUI
{
    private UI_UPGridReuse OKANNJAGFLH;
    private List<GameDefine.StageStr> BJDIJACMBII;

    public override void Awake()
    {
        int NFCBLLCLGHM;
        Transform pTVar1;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        List<StageStr> pLVar2;
        UI_UPGridReuse this_02;
        UI_UPGridReuse this_04;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("TitleBar/Label_TabTitle");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("rankgame_riv02");
        this_00.text = LNENGBAHBKI;
        pLVar2 = UIUtilityClass.GetRivalStages();
        this.BJDIJACMBII = pLVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Scroll View/Grid");
        this_02 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = this_02;
        this_02.InitSlots<UI_Pvp_Rival_Slot>(this.InitSlot);
        this_04 = this.OKANNJAGFLH;
        NFCBLLCLGHM = this.BJDIJACMBII.Count;
        this_04.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        UI_Pvp_Rival_Slot this_00;
        StageStr GStack_230;
        StageStr GStack_138;

        this_00 = KPABBBGBLAP.GetComponent<UI_Pvp_Rival_Slot>();
        GStack_138 = this.BJDIJACMBII[FGNBLEPEEJI];
        GStack_230 = GStack_138;
        this_00.SetData(GStack_230);
        return;
    }
}