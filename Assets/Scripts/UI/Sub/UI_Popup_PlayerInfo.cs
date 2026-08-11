using System;
using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Popup_PlayerInfo : BaseSubUI
{
    private Transform CJLBMPLCAEL;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private GameDefine.CharacterTableStr NGGAIBLPEGG;
    private int EPBJHNPBKAB;

    public void Init(int EEMBMICGNJJ, int OMAHPJCPLCM, bool JCKAKNACCCE, CharacterObj EANLOPNHBIE)
    {
        int ODIBFCIBNMM;
        int KDOKMHPKKFB;
        TableManager pTVar1;
        Transform pTVar2;
        UILabel this_00;
        CharacterTableStr GStack_3e0;
        BattlePawnStatStr GStack_328;
        BattlePawnStatStr GStack_288;
        CharacterTableStr GStack_1c0;
        CharacterTableStr GStack_108;

        pTVar1 = TableManager.Instance;
        GStack_108 = pTVar1.GetCharacterTable(EEMBMICGNJJ);
        this.NGGAIBLPEGG = GStack_108;
        this.FHKHNNOKAMK = EANLOPNHBIE;
        GStack_1c0 = GStack_108;
        this.InitCharacterInfo(GStack_1c0, OMAHPJCPLCM, JCKAKNACCCE, new());
        ODIBFCIBNMM = this.FHKHNNOKAMK.mEnchant_level;
        KDOKMHPKKFB = this.FHKHNNOKAMK.mUltimate_transcendence_level;
        GStack_288 = UtilityClass.GetStat_Normal(EEMBMICGNJJ, OMAHPJCPLCM, ODIBFCIBNMM, KDOKMHPKKFB);
        GStack_328 = GStack_288;
        this.InitStat(GStack_328);
        GStack_3e0 = this.NGGAIBLPEGG;
        this.InitSkill(GStack_3e0, new());
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Title");
        this_00 = pTVar2.GetComponent<UILabel>();
        pTVar1 = TableManager.Instance;
        this_00.text = pTVar1.GetDescription("battleready0020");
        this.InitCommon();
        return;
    }

    public void Start()
    {
        Vector3 value;
        bool bVar1;
        TableManager this_00;
        ChatManager this_01;
        Transform pTVar2;
        Vector3 VStack_30;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("chat_auto_close_disable");
        if (bVar1)
        {
            this_01 = ChatManager.Instance;
            bVar1 = this_01.IsActive();
            if (bVar1)
            {
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Background");
                VStack_30 = new(0, 0, -2);
                value.z = VStack_30.z;
                value.x = VStack_30.x;
                value.y = VStack_30.y;
                pTVar2.localPosition = value;
            }
        }
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.OnClickClose();
        return;
    }
}