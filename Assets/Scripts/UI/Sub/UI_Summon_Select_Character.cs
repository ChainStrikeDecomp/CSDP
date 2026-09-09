using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UIManager;

[CanBack]
public class UI_Summon_Select_Character : BaseSubUI
{
    private UI_UPGridReuse OKANNJAGFLH;
    private GameDefine.SummonInfoStr PMKAFBJIKHL;
    private UI_Summon CAGAMGOHHOE;
    private Dictionary<int, int> GINCDKKCOAG;
    private List<GameDefine.CharacterTableStr> GJIMFJJDMGE;
    private readonly int LCLBNBPHENA;
    private readonly int MHIICBLPDCH;

    public void Init(SummonInfoStr KDKDABOMHEC, UI_Summon LLHGOKOKLFA)
    {
        int iVar2;
        bool bVar3;
        int iVar4;
        Transform pTVar5;
        UILabel pUVar6;
        TableManager pTVar7;
        List<RewardTableStr> this_00;
        UI_UPGridReuse this_01;
        int index;
        List<int> pLVar8;
        int index_00;
        int key;
        List<CharacterTableStr> this_02;
        Dictionary<int, int> this_03;

        this.PMKAFBJIKHL = KDKDABOMHEC;
        this.CAGAMGOHHOE = LLHGOKOKLFA;
        this.GINCDKKCOAG.Clear();
        this.GJIMFJJDMGE.Clear();
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Base/Title/Label");
        pUVar6 = pTVar5.GetComponent<UILabel>();
        pUVar6.text = this.PMKAFBJIKHL.mHavePriceTypeTextStr;
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Info/Label_Info");
        pUVar6 = pTVar5.GetComponent<UILabel>();
        pUVar6.text = this.PMKAFBJIKHL.mTitleStr;
        index = 0;
        while (true)
        {
            pLVar8 = this.PMKAFBJIKHL.mRewardProductList;
            iVar4 = pLVar8.Count;
            if ((iVar4) <= (index))
            {
                break;
            }
            pTVar7 = TableManager.Instance;
            pLVar8 = this.PMKAFBJIKHL.mRewardProductList;
            iVar4 = pLVar8[index];
            this_00 = pTVar7.GetRewardTable(iVar4);
            index_00 = 0;
            while (true)
            {
                iVar4 = this_00.Count;
                if ((iVar4) <= (index_00))
                {
                    break;
                }
                pTVar7 = TableManager.Instance;
                var aGStack_2a0 = this_00[index_00];
                var auStack_120 = pTVar7.GetCharacterTable(aGStack_2a0.mRewardID);
                iVar2 = auStack_120.mID;
                key = auStack_120.mCharacterGroupUID;
                if ((0) < (iVar2))
                {
                    bVar3 = this.GINCDKKCOAG.ContainsKey(key);
                    if (!(bVar3))
                    {
                        this_02 = this.GJIMFJJDMGE;
                        this_02.Add(auStack_120);
                        this_03 = this.GINCDKKCOAG;
                        iVar4 = this.GJIMFJJDMGE.Count;
                        this_03.Add(key, (iVar4) + (-(1)));
                    }
                }
                index_00 = (index_00) + (1);
            }
            index = (index) + (1);
        }
        this_01 = this.OKANNJAGFLH;
        iVar4 = this.GJIMFJJDMGE.Count;
        this_01.UpdateSlotDatas(iVar4);
        return;
    }


    public override void Awake()
    {
        Transform pTVar1;
        UIButton pUVar2;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Close");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.OnButtonClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Scroll View/Grid");
        var pUVar2_1 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar2_1;
        pUVar2_1.InitSlots<UI_Summon_Select_Character_Slot>(this.InitCharacterSlot);
        return;
    }


    public void Show(bool MMPNOKBLHED)
    {
        GameObject this_00;
        this_00 = this.gameObject;
        this_00.SetActive(MMPNOKBLHED);
        return;
    }


    public UI_Summon_Select_Character()
    {
        Dictionary<int, int> this_00;
        List<CharacterTableStr> this_01;

        this_00 = new();
        this.GINCDKKCOAG = this_00;
        this_01 = new();
        this.GJIMFJJDMGE = this_01;
        this.LCLBNBPHENA = 0x3f5;
        this.MHIICBLPDCH = 6;
        return;
    }

    public void InitCharacterSlot(GameObject KPABBBGBLAP, int IDMNGAEOCBB)
    {
        int iVar1;
        UI_Summon_Select_Character_Slot this_00;
        CharacterTableStr GStack_1b0;
        CharacterTableStr GStack_f8;

        this_00 = KPABBBGBLAP.GetComponent<UI_Summon_Select_Character_Slot>();
        iVar1 = this.GJIMFJJDMGE.Count;
        if ((IDMNGAEOCBB) < (iVar1))
        {
            GStack_f8 = this.GJIMFJJDMGE[IDMNGAEOCBB];
            GStack_1b0 = GStack_f8;
            this_00.SetData(GStack_1b0, this.OnSelectCharacter);
        }
        return;
    }

    public void OnButtonClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Summon_Select_Character);
        return;
    }

    public void OnSelectCharacter(CharacterTableStr OAPADMMDIGJ)
    {
        short sVar3;
        eMAIN_UI UVar4;
        UIManager pUVar5;
        NetworkManager this_01;
        HttpData_SetRealTimeBanSystem this_02;
        TableManager pTVar6;
        List<CharacterTableStr> IHIGGLEEMHF;
        UI_Summon_Select_CharacterDirection this_04;
        UI_Summon LLHGOKOKLFA;
        SummonInfoStr GStack_1b0;

        var auStack_110 = OAPADMMDIGJ;
        var charInfo = auStack_110;
        pUVar5 = UIManager.Instance;
        UVar4 = pUVar5.GetCurrentMainUiType();
        if ((UVar4) == (UIManager.eMAIN_UI.UI_Arena))
        {
            this_01 = NetworkManager.Instance;
            sVar3 = charInfo.mCharacterGroupUID;
            this_02 = new(sVar3);
            this_01.SendPacket<HttpData_SetRealTimeBanSystem>(this_02, (LNENGBAHBKI) =>
            {
                RealTimePvPManager this_00;
                int MONJFKNKBEP;

                this_00 = RealTimePvPManager.Instance;
                MONJFKNKBEP = charInfo.mCharacterGroupUID;
                this_00.SetCharBanMy(MONJFKNKBEP);
                this.OnButtonClose();
                return;
            }, true);
            return;
        }
        if ((this.PMKAFBJIKHL.mId) == (this.LCLBNBPHENA))
        {
            pTVar6 = TableManager.Instance;
            IHIGGLEEMHF = pTVar6.GetLegendCharacterTableListByGroupId(charInfo.mCharacterGroupUID, this.MHIICBLPDCH, true);
        }
        else
        {
            pTVar6 = TableManager.Instance;
            IHIGGLEEMHF = pTVar6.GetCharacterTableListByGroupId(charInfo.mCharacterGroupUID);
        }
        pUVar5 = UIManager.Instance;
        this_04 = pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_Summon_Select_CharacterDirection) as UI_Summon_Select_CharacterDirection;
        var auStack_110_1 = this.PMKAFBJIKHL;
        LLHGOKOKLFA = this.CAGAMGOHHOE;
        GStack_1b0 = auStack_110_1;
        this_04.Init(GStack_1b0, IHIGGLEEMHF, LLHGOKOKLFA, this);
        return;
    }
}