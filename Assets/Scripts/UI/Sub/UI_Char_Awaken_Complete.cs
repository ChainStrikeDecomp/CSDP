using UnityEngine;
using static GameDefine;

public class UI_Char_Awaken_Complete : BaseSubUI
{
    private UISprite OOIGMKMHPMG;
    private UISprite IKBAMBBJFNJ;
    private GameObject LIANCJJIJPH;
    private GameObject BOJEDACNLGE;

    public override  void Awake()
    {
        Transform pTVar1;
        UISprite pUVar2;
        GameObject pGVar3;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Slot_Awaken/Common_CharacterInfo/Portrait");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.OOIGMKMHPMG = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Slot_Awaken_Legend/Common_CharacterInfo/Portrait");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.IKBAMBBJFNJ = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Slot_Awaken");
        pGVar3 = pTVar1.gameObject;
        this.LIANCJJIJPH = pGVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Slot_Awaken_Legend");
        pGVar3 = pTVar1.gameObject;
        this.BOJEDACNLGE = pGVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Complete/Label");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("guardianmanage_0059");
        this_00.text = LNENGBAHBKI;
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        int iVar3;
        TableManager pTVar4;
        bool uVar7;
        string message;
        GameObject BGPFPBHEKJL;
        UISprite AFGHGGHIJIN;
        CharacterTableStr GStack_108;
        CharRscTableStr local_1c0;

        pTVar4 = TableManager.Instance;
        var local_1c0_00 = pTVar4.GetCharacterTable(EANLOPNHBIE.mID);
        GStack_108 = local_1c0_00;
        uVar7 = GStack_108.Equals(new CharacterTableStr());
        if (!uVar7)
        {
            if ((GStack_108.mLegendType) == (0))
            {
                pTVar4 = TableManager.Instance;
                iVar3 = Inlined.FUN_01a25718(GStack_108);
                local_1c0 = pTVar4.GetCharResourceTable(iVar3);
                AFGHGGHIJIN = this.OOIGMKMHPMG;
            }
            else
            {
                pTVar4 = TableManager.Instance;
                iVar3 = Inlined.FUN_01a25718(GStack_108);
                local_1c0 = pTVar4.GetCharResourceTable(iVar3);
                AFGHGGHIJIN = this.IKBAMBBJFNJ;
            }
            UIUtilityClass.SetSprite(local_1c0.mPortraitSprite, AFGHGGHIJIN);
            BGPFPBHEKJL = this.LIANCJJIJPH;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (GStack_108.mLegendType) == (0));
            UtilityClass.SetActiveSafe(this.BOJEDACNLGE, (GStack_108.mLegendType) != (0));
        }
        else
        {
            message = UtilityClass.StrFormat("Character table was null when setting data : {0}", EANLOPNHBIE.mID);
            LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        }
        return;
    }
}