using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Trans_List : BaseSubUI
{
    private TweenScale GCHPHOBBNKI;
    private UI_UPGridReuse OKANNJAGFLH;
    private UILabel GFMDDLDONNG;
    private GameDefine.CharacterObj[] LENJKMBMMPE;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private UI_Char_Enchant_MatSlot BIEPMBNKOLB;
    private Action LDNHBHEAMBK;
    private bool BBBIJEGKGIE;
    private UILabel KNGIIOGDCIF;
    private eTYPE IJJNPDEFMJL;

    public enum eTYPE
    {
        NOMAL = 0,
        LEGEND = 1,
        ULTIMATE = 2
    }

    public override void CustomBackFunction() => Hide();
    public void Close() => Hide();

    public void Hide()
    {
        eTYPE iVar1;
        GameObject BGPFPBHEKJL;
        UIManager pUVar3;
        UI_Char_Trans this_00;
        UI_Char_Trans_Ultimate this_01;
        UI_Char_Trans_Legend this_02;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        iVar1 = this.IJJNPDEFMJL;
        if ((iVar1) == eTYPE.ULTIMATE)
        {
            pUVar3 = UIManager.Instance;
            this_01 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Char_Trans_Ultimate) as UI_Char_Trans_Ultimate;
            this_01.OffSlotActivation();
            return;
        }
        if ((iVar1) == eTYPE.LEGEND)
        {
            pUVar3 = UIManager.Instance;
            this_02 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Char_Trans_Legend) as UI_Char_Trans_Legend;
            this_02.OffSlotActivation();
            return;
        }
        if ((iVar1) != eTYPE.NOMAL)
        {
            return;
        }
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Char_Trans) as UI_Char_Trans;
        this_00.OffSlotActivation();
        return;
    }

    public void Init(UI_Char_Enchant_MatSlot AFNMBPJGGIE, Action JGJDDGFFKHN, UI_Char_Trans_List.eTYPE EODEHPPLFGM)
    {
        eTYPE iVar1;
        Transform pTVar2;
        TweenScale this_00;
        GameObject pGVar3;
        UILabel pUVar4;
        UI_UPGridReuse pUVar5;
        UI_CommonSort_Character this_02;
        TableManager pTVar6;
        string pSVar7;
        string ppSVar8;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/Info_UserCharList/Scroll View/Grid/Slot/Skill");
        UIUtilityClass.SetTextImageSprite(pTVar2);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/Info_UserCharList/Scroll View/Grid/Slot/New");
        UIUtilityClass.SetTextImageSprite(pTVar2);
        this.BIEPMBNKOLB = AFNMBPJGGIE;
        this.LDNHBHEAMBK = JGJDDGFFKHN;
        this.IJJNPDEFMJL = EODEHPPLFGM;
        pTVar2 = this.LOOBBJGDEEF.Find("List");
        this_00 = pTVar2.GetComponent<TweenScale>();
        this.GCHPHOBBNKI = this_00;
        pGVar3 = this_00.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, true);
        pTVar2 = this.LOOBBJGDEEF.Find("List/Info_UserCharList/Label_title/Count/Label_Count");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.GFMDDLDONNG = pUVar4;
        pTVar2 = this.LOOBBJGDEEF.Find("List/Info_UserCharList/Scroll View/Grid");
        pUVar5 = pTVar2.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar5;
        pUVar5.InitSlots<UI_CharSlot>(InitSlot);
        pTVar2 = this.LOOBBJGDEEF.Find("List/Info_UserCharList/Button_Sort@Old01");
        pGVar3 = pTVar2.gameObject;
        pGVar3.SetActive(false);
        pTVar2 = this.LOOBBJGDEEF.Find("List/Info_UserCharList/Button_Sort");
        pGVar3 = pTVar2.gameObject;
        this_02 = pGVar3.AddComponent<UI_CommonSort_Character>();
        this_02.Init(RefreshChars, GameDefine.ECHARACTER_MATERIAL_TYPE.MATERIAL, string.Empty);
        pGVar3 = this_02.gameObject;
        pGVar3.SetActive(true);
        pTVar2 = this.LOOBBJGDEEF.Find("List/Btn_x");
        var pUVar5_bt = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5_bt.onClick, Close);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/Info_UserCharList/Label_title");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("guardianmanage_0090");
        pUVar4.text = pSVar7;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/Info_UserCharList/Label_Notice");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        iVar1 = this.IJJNPDEFMJL;
        this.KNGIIOGDCIF = pUVar4;
        if (((iVar1) == eTYPE.ULTIMATE) || ((iVar1) == eTYPE.LEGEND))
        {
            pTVar6 = TableManager.Instance;
            ppSVar8 = "dimensionshift_0027";
        }
        else
        {
            if ((iVar1) != (0))
            {
                return;
            }
            pTVar6 = TableManager.Instance;
            ppSVar8 = "guardianmanage_0260";
        }
        pSVar7 = pTVar6.GetDescription(ppSVar8);
        pUVar4.text = pSVar7;
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        bool bVar1;
        UI_CharSlot this_00;
        CharacterObj[] pGVar4;
        CharacterObj GStack_4d0;
        CharacterObj GStack_410;
        CharacterObj GStack_350;
        CharacterObj GStack_290;
        CharacterObj GStack_1d0;
        CharacterObj auStack_110;

        this_00 = KPABBBGBLAP.GetComponent<UI_CharSlot>();
        pGVar4 = this.LENJKMBMMPE;
        auStack_110 = pGVar4[FGNBLEPEEJI];
        GStack_1d0 = auStack_110;
        this_00.SetData(GStack_1d0, ClickMatInList, ShowPlayerInfo);
        pGVar4 = this.LENJKMBMMPE;
        GStack_290 = pGVar4[FGNBLEPEEJI];
        bVar1 = this.IsSelected(GStack_290);
        this_00.SetSelecting(bVar1);
        pGVar4 = this.LENJKMBMMPE;
        GStack_350 = pGVar4[FGNBLEPEEJI];
        bVar1 = this.IsBlock(GStack_350);
        this_00.SetDimmed(bVar1);
        if ((this.IJJNPDEFMJL) != eTYPE.ULTIMATE)
        {
            auStack_110 = this.FHKHNNOKAMK;
            pGVar4 = this.LENJKMBMMPE;
            GStack_4d0 = pGVar4[FGNBLEPEEJI];
            GStack_410 = auStack_110;
            bVar1 = this.CanLvUp(GStack_410, GStack_4d0);
            this_00.SetSkillUp(bVar1);
        }
        return;
    }

    public void ShowPlayerInfo(CharacterObj EANLOPNHBIE)
    {
        bool bVar2;
        UIManager this_00;
        UI_Popup_PlayerInfo_Detail this_01;
        UserInfo pUVar3;
        List<EquipmentObj> JKPIFMEIOFG;
        CharEquipmentObj GStack_220;
        CharacterObj GStack_1f8;
        CharEquipmentObj GStack_138;
        CharacterObj auStack_110;

        bVar2 = this.OKANNJAGFLH.IsDragging();
        if (!(bVar2))
        {
            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo_Detail) as UI_Popup_PlayerInfo_Detail;
            auStack_110 = EANLOPNHBIE;
            pUVar3 = UserInfo.Instance;
            JKPIFMEIOFG = pUVar3.GetInstalledEquips(EANLOPNHBIE.mUID);
            pUVar3 = UserInfo.Instance;
            GStack_138 = pUVar3.GetCharEquipObj(EANLOPNHBIE.mUID);
            GStack_1f8 = auStack_110;
            GStack_220 = GStack_138;
            this_01.Init(GStack_1f8, JKPIFMEIOFG, GStack_220);
            this.OKANNJAGFLH.StopDrag();
        }
        return;
    }


    public void ClickMatInList(CharacterObj EANLOPNHBIE)
    {
        bool bVar1;
        UI_Char_Enchant_MatSlot this_00;
        CharacterObj GStack_4b0;
        CharacterObj GStack_3f0;
        CharacterObj GStack_330;
        CharacterObj auStack_270;
        CharacterObj GStack_1b0;
        CharacterObj GStack_f0;

        GStack_f0 = EANLOPNHBIE;
        bVar1 = this.IsSelected(GStack_f0);
        if (bVar1)
        {
            this.BIEPMBNKOLB.Clear();
        }
        else
        {
            GStack_1b0 = EANLOPNHBIE;
            bVar1 = this.IsBlock(GStack_1b0);
            if (!(bVar1))
            {
                this_00 = this.BIEPMBNKOLB;
                auStack_270 = EANLOPNHBIE;
                GStack_330 = this.FHKHNNOKAMK;
                GStack_3f0 = EANLOPNHBIE;
                bVar1 = this.CanLvUp(GStack_330, GStack_3f0);
                GStack_4b0 = auStack_270;
                this_00.SetData(GStack_4b0, bVar1);
            }
        }
        if ((this.LDNHBHEAMBK) != (null))
        {
            this.LDNHBHEAMBK.Invoke();
        }
        return;
    }

    public bool IsSelected(CharacterObj MIPMEAGFBOG)
    {
        bool bVar1;
        CharacterObj aEStack_270;
        CharacterObj GStack_1b0;
        CharacterObj aEStack_f0;

        aEStack_f0 = new();
        GStack_1b0 = this.BIEPMBNKOLB.mCharObj;
        aEStack_f0 = GStack_1b0;
        aEStack_270 = MIPMEAGFBOG;
        bVar1 = aEStack_f0.Equals(aEStack_270);
        return bVar1;
    }

    public bool IsBlock(CharacterObj FPGCAADGMOH)
    {
        int iVar1;
        bool uVar4;
        UserInfo this_00;
        UserInfoObj GStack_108;

        var GStack_108_co = FPGCAADGMOH;
        uVar4 = FHKHNNOKAMK.Equals(GStack_108_co);
        if (!uVar4)
        {
            iVar1 = FPGCAADGMOH.mUID;
            this_00 = UserInfo.Instance;
            GStack_108 = this_00.UserInfoObj;
            if (((((iVar1) != (GStack_108.mRepresentative)) && ((FPGCAADGMOH.mIs_lock) == (false))) && ((FPGCAADGMOH.mLobbyCharNum) < (1))) && ((((FPGCAADGMOH.mBattle_deck) == (false)) && ((FPGCAADGMOH.mGuild_battle_deck) == (false))) && ((FPGCAADGMOH.mUltimate_transcendence_level) < (1))))
            {
                return (FPGCAADGMOH.mExpeditionState) != (0);
            }
        }
        return true;
    }

    public bool CanLvUp(CharacterObj PCOGMLAAHIG, CharacterObj MNBGPAMDOLF)
    {
        bool bVar1;
        bool uVar4;
        CharacterObj GStack_1c0;
        CharacterObj aEStack_100;

        aEStack_100 = MNBGPAMDOLF;
        uVar4 = PCOGMLAAHIG.Equals(aEStack_100);
        if (!uVar4)
        {
            GStack_1c0 = MNBGPAMDOLF;
            bVar1 = this.IsEqualGroup(GStack_1c0);
            if (((bVar1) && ((this.BBBIJEGKGIE) == (false))) && ((MNBGPAMDOLF.mUltimate_transcendence_level) == (0)))
            {
                return true;
            }
        }
        return false;
    }

    public bool IsEqualGroup(CharacterObj FPGCAADGMOH)
    {
        TableManager pTVar1;
        CharacterTableStr GStack_1b0;
        CharacterTableStr GStack_f8;

        pTVar1 = TableManager.Instance;
        GStack_f8 = pTVar1.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar1 = TableManager.Instance;
        GStack_1b0 = pTVar1.GetCharacterTable(FPGCAADGMOH.mID);
        return (GStack_f8.mCharacterGroupUID) == (GStack_1b0.mCharacterGroupUID);
    }

    public void RefreshChars(GameDefine.ESORT_ORDER LGEMNOIOBAB, GameDefine.ESORT_DIRECTION NJCBOPDJKFA)
    {
        CharacterObj[] pGVar1;
        GameObject this_00;
        pGVar1 = this.GetCharObjs(LGEMNOIOBAB, NJCBOPDJKFA);
        this.LENJKMBMMPE = pGVar1;
        this.OKANNJAGFLH.UpdateSlotDatas(pGVar1.Length);
        this_00 = this.KNGIIOGDCIF.gameObject;
        if ((this.LENJKMBMMPE) != (null))
        {
            if ((this_00) != (null))
            {
                this_00.SetActive((this.LENJKMBMMPE.Length) == (0));
                return;
            }
        }
    }

    public CharacterObj[] GetCharObjs(GameDefine.ESORT_ORDER LGEMNOIOBAB, GameDefine.ESORT_DIRECTION NJCBOPDJKFA)
    {
        ELEGEND_CHAR_TYPE iVar1;
        short sVar2;
        TableManager pTVar3;
        UserInfo this_00;
        CharacterObj[] pGVar4;
        List<CharacterObj> this_01;
        bool uVar8;
        int uVar10;

        pTVar3 = TableManager.Instance;
        var auStack_120 = pTVar3.GetCharacterTable(this.FHKHNNOKAMK.mID);
        sVar2 = auStack_120.mCharacterGroupUID;
        iVar1 = auStack_120.mLegendType;
        this_00 = UserInfo.Instance;
        pGVar4 = this_00.GetSortedChars(LGEMNOIOBAB, NJCBOPDJKFA, true, false, null, GameDefine.ELEGEND_CHAR_TYPE.NORMAL);
        this_01 = new();
        uVar10 = 0;
        do
        {
            if ((pGVar4.Length) <= (uVar10))
            {
                if ((this_01) != (null))
                {
                    pGVar4 = this_01.ToArray();
                    return pGVar4;
                }
            }
            var auStack_120_00 = pGVar4[uVar10];
            uVar8 = this.FHKHNNOKAMK.Equals(auStack_120_00);
            if (uVar8)
            {
                uVar10 = (uVar10) + (1);
                continue;
            }
            pTVar3 = TableManager.Instance;
            auStack_120 = pTVar3.GetCharacterTable(pGVar4[uVar10].mID);
            if (((((auStack_120.mLegendType) == (iVar1)) && (auStack_120.mGrade == (6))) && ((auStack_120.mMaterial_type) == (0))) && ((auStack_120.mCharacterGroupUID) == (sVar2)))
            {
                var auStack_1e0 = pGVar4[uVar10];
                auStack_120_00 = auStack_1e0;
                this_01.Add(auStack_120_00);
            }
            else if (auStack_120.mMaterial_type == EMATERIAL_TYPE.LEGEND_AWAKEN)
            {
                if ((iVar1) != (0))
                {
                    var auStack_1e0 = pGVar4[uVar10];
                    auStack_120_00 = auStack_1e0;
                    this_01.Add(auStack_120_00);
                }
            }
            else if ((auStack_120.mMaterial_type == EMATERIAL_TYPE.AWAKEN) && (iVar1 == 0))
            {
                var auStack_1e0 = pGVar4[uVar10];
                auStack_120_00 = auStack_1e0;
                this_01.Add(auStack_120_00);
            }
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public bool Show()
    {
        bool bVar1;
        GameObject pGVar2;
        pGVar2 = this.gameObject;
        bVar1 = pGVar2.activeSelf;
        if (bVar1)
        {
            bVar1 = false;
        }
        else
        {
            pGVar2 = this.gameObject;
            bVar1 = true;
            UtilityClass.SetActiveSafe(pGVar2, true);
        }
        return bVar1;
    }

    public void UpdateContents()
    {
        GameDefine.ESORT_ORDER LGEMNOIOBAB;
        GameDefine.ESORT_DIRECTION NJCBOPDJKFA;
        UserInfo pUVar1;
        string LNENGBAHBKI;
        UILabel this_00;
        int local_114;
        UserInfoObj GStack_110;
        int local_44;

        pUVar1 = UserInfo.Instance;
        LGEMNOIOBAB = pUVar1.LoadSortOrder(GameDefine.ECHARACTER_MATERIAL_TYPE.MATERIAL);
        pUVar1 = UserInfo.Instance;
        NJCBOPDJKFA = pUVar1.LoadSortDirection(GameDefine.ECHARACTER_MATERIAL_TYPE.MATERIAL);
        this.RefreshChars(LGEMNOIOBAB, NJCBOPDJKFA);
        this_00 = this.GFMDDLDONNG;
        local_44 = this.LENJKMBMMPE.Length;
        pUVar1 = UserInfo.Instance;
        GStack_110 = pUVar1.UserInfoObj;
        local_114 = GStack_110.mCharSlotNum;
        LNENGBAHBKI = UtilityClass.StrFormat("{0}/{1}", local_44.ToString(), local_114.ToString());
        this_00.text = LNENGBAHBKI;
        return;
    }

    public void SetData(CharacterObj IHMIKDGIEAD)
    {
        bool bVar1;
        CharacterObj GStack_1b0;

        this.FHKHNNOKAMK = IHMIKDGIEAD;
        var auStack_f0 = this.FHKHNNOKAMK;
        GStack_1b0 = auStack_f0;
        bVar1 = UIUtilityClass.IsMaxSkillLv(GStack_1b0);
        this.BBBIJEGKGIE = bVar1;
        this.UpdateContents();
        return;
    }
}