using System;
using static EventDelegate;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;
using System.Linq;

[CanBack]
public class UI_Char_Enchant_List_Char : BaseSubUI
{
    private UI_UPGridReuse OKANNJAGFLH;
    private UILabel GFMDDLDONNG;
    private GameDefine.CharacterObj[] LENJKMBMMPE;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private UI_Char_Enchant_MatSlot[] BKMNMLCLMEJ;
    private Action LDNHBHEAMBK;
    private Action<int> JMHFMNDHFDI;

    public override void CustomBackFunction()
    {
        bool bVar1;
        UIManager this_00;
        BaseSubUI x;

        this_00 = UIManager.Instance;
        x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Block) as UI_Block;
        bVar1 = x == null;
        if (bVar1)
        {
            this.Hide();
            return;
        }
        return;
    }

    public void Init(UI_Char_Enchant_MatSlot[] DMIDJLJMOJJ, Action JGJDDGFFKHN, Action<int> AFAKHILBODN)
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager this_00;
        string LNENGBAHBKI;
        UI_UPGridReuse pUVar3;
        GameObject pGVar4;
        UI_CommonSort_Character this_02;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Info_UserCharList/Scroll View/Grid/Slot/Skill");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Info_UserCharList/Scroll View/Grid/Slot/New");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        this.BKMNMLCLMEJ = DMIDJLJMOJJ;
        this.LDNHBHEAMBK = JGJDDGFFKHN;
        this.JMHFMNDHFDI = AFAKHILBODN;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Info_UserCharList/Label_title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        LNENGBAHBKI = this_00.GetDescription("guardianmanage_0090");
        pUVar2.text = LNENGBAHBKI;
        pTVar1 = this.LOOBBJGDEEF.Find("List/Info_UserCharList/Label_title/Count/Label_Count");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.GFMDDLDONNG = pUVar2;
        pTVar1 = this.LOOBBJGDEEF.Find("List/Info_UserCharList/Scroll View/Grid");
        pUVar3 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar3;
        pUVar3.InitSlots<UI_CharSlot>(InitSlot);
        pTVar1 = this.LOOBBJGDEEF.Find("List/Info_UserCharList/Button_Sort@Old01");
        pGVar4 = pTVar1.gameObject;
        pGVar4.SetActive(false);
        pTVar1 = this.LOOBBJGDEEF.Find("List/Info_UserCharList/Button_Sort");
        pGVar4 = pTVar1.gameObject;
        this_02 = pGVar4.AddComponent<UI_CommonSort_Character>();
        this_02.Init(RefreshChars, GameDefine.ECHARACTER_MATERIAL_TYPE.MATERIAL, string.Empty);
        pGVar4 = this_02.gameObject;
        pGVar4.SetActive(true);
        pTVar1 = this.LOOBBJGDEEF.Find("List/Btn_x");
        var pUVar3_bt = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar3_bt.onClick, Close);
        return;
    }

    public void Hide()
    {
        bool bVar2;
        GameObject pGVar3;
        UIManager this_00;
        UI_Char_Enchant this_01;

        pGVar3 = this.gameObject;
        bVar2 = pGVar3.activeSelf;
        if (!(bVar2))
        {
            return;
        }
        pGVar3 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        this_00 = UIManager.Instance;
        if ((this_00) != (null))
        {
            this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Enchant) as UI_Char_Enchant;
            this_01.OffSlotActivation();
            return;
        }
    }

    public void Close() => Hide();

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        CharacterObj pGVar1;
        bool bVar2;
        int iVar3;
        UI_CharSlot this_00;
        TableManager pTVar5;
        bool uVar8;
        CharacterObj[] pGVar11;
        CharacterObj GStack_7d0;
        CharacterTableStr auStack_710;
        CharacterObj GStack_650;
        CharacterTableStr auStack_590;
        CharacterTableStr GStack_4d0;
        CharacterObj GStack_418;
        CharacterObj GStack_358;
        CharacterObj GStack_298;
        CharacterObj auStack_1d8;

        this_00 = KPABBBGBLAP.GetComponent<UI_CharSlot>();
        pGVar11 = this.LENJKMBMMPE;
        auStack_1d8 = pGVar11[FGNBLEPEEJI];
        GStack_298 = auStack_1d8;
        this_00.SetData(GStack_298, ClickMatInList, ShowPlayerInfo);
        pGVar11 = this.LENJKMBMMPE;
        GStack_358 = pGVar11[FGNBLEPEEJI];
        bVar2 = this.IsSelected(GStack_358);
        if (bVar2)
        {
            this_00.SetSelecting(true);
            bVar2 = false;
        }
        else
        {
            pGVar11 = this.LENJKMBMMPE;
            GStack_418 = pGVar11[FGNBLEPEEJI];
            bVar2 = this.IsBlock(GStack_418);
            this_00.SetSelecting(false);
            if (!(bVar2))
            {
                bVar2 = false;
            } else
            {
                bVar2 = true;
            }
        }
        this_00.SetDimmed(bVar2);
        pTVar5 = TableManager.Instance;
        var auStack_1d8_ct = pTVar5.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar5 = TableManager.Instance;
        pGVar11 = this.LENJKMBMMPE;
        GStack_4d0 = pTVar5.GetCharacterTable(pGVar11[FGNBLEPEEJI].mID);
        pGVar11 = this.LENJKMBMMPE;
        if ((pGVar11[FGNBLEPEEJI].mUltimate_transcendence_level) < (1))
        {
            pGVar1 = this.FHKHNNOKAMK;
            if ((auStack_1d8_ct.mLegendType) == ELEGEND_CHAR_TYPE.NONE)
            {
                pGVar11 = this.LENJKMBMMPE;
                auStack_1d8 = pGVar11[FGNBLEPEEJI];
                uVar8 = pGVar1.Equals(auStack_1d8);
                if (uVar8)
                {
                    goto LAB_00ef2f20;
                }
                auStack_590 = auStack_1d8_ct;
                iVar3 = this.GetNeedSkillLevel(auStack_590);
                if ((iVar3) < (1))
                {
                    goto LAB_00ef2f20;
                }
                pGVar11 = this.LENJKMBMMPE;
                GStack_650 = pGVar11[FGNBLEPEEJI];
                bVar2 = this.IsEqualGroup(GStack_650);
                if (((!(bVar2)) && ((GStack_4d0.mMaterial_type) != EMATERIAL_TYPE.SKILL_4)) && ((GStack_4d0.mMaterial_type) != EMATERIAL_TYPE.SKILL))
                {
                    goto LAB_00ef2f20;
                }
                bVar2 = true;
                this_00.SetSkillUp(bVar2);
                return;
            }
        LAB_00ef2f20:
            pGVar11 = this.LENJKMBMMPE;
            auStack_1d8 = pGVar11[FGNBLEPEEJI];
            uVar8 = pGVar1.Equals(auStack_1d8);
            if (!uVar8)
            {
                auStack_710 = auStack_1d8_ct;
                iVar3 = this.GetNeedSkillLevel(auStack_710);
                if ((0) < (iVar3))
                {
                    pGVar11 = this.LENJKMBMMPE;
                    GStack_7d0 = pGVar11[FGNBLEPEEJI];
                    bVar2 = this.IsEqualGroup(GStack_7d0);
                    if (((GStack_4d0.mMaterial_type) == EMATERIAL_TYPE.LEGEND_SKILL) || (bVar2))
                    {
                        bVar2 = true;
                        this_00.SetSkillUp(bVar2);
                        return;
                    }
                }
            }
        }
        bVar2 = false;
        this_00.SetSkillUp(bVar2);
        return;
    }

    public bool IsSelected(CharacterObj MIPMEAGFBOG)
    {
        bool uVar4;
        UI_Char_Enchant_MatSlot[] pUVar6;
        int uVar7;

        uVar7 = 0;
        do
        {
            if ((this.BKMNMLCLMEJ.Length) <= (uVar7))
            {
                return false;
            }
            pUVar6 = this.BKMNMLCLMEJ;
            var auStack_110 = pUVar6[uVar7]._HJFDJPOFPHH_k__BackingField;
            var auStack_1d0 = MIPMEAGFBOG;
            uVar4 = auStack_110.Equals(auStack_1d0);
            uVar7 = (uVar7) + (1);
        } while (!uVar4);
        return true;
    }

    public bool IsBlock(CharacterObj FPGCAADGMOH)
    {
        CharacterObj pGVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        bool uVar7;
        UserInfo this_00;
        TableManager pTVar9;
        CharacterObj GStack_4e0;
        CharacterTableStr GStack_368;
        CharacterObj GStack_2b0;

        pGVar1 = this.FHKHNNOKAMK;
        var auStack_1f0 = FPGCAADGMOH;
        uVar7 = pGVar1.Equals(auStack_1f0);
        if (!uVar7)
        {
            iVar2 = FPGCAADGMOH.mUID;
            this_00 = UserInfo.Instance;
            var auStack_1f0_00 = this_00.UserInfoObj;
            if ((((((iVar2) != (auStack_1f0_00.mRepresentative)) && ((FPGCAADGMOH.mIs_lock) == (false))) && ((FPGCAADGMOH.mLobbyCharNum) < (1))) && (((FPGCAADGMOH.mBattle_deck) == (false)) && ((FPGCAADGMOH.mGuild_battle_deck) == (false)))) && (((FPGCAADGMOH.mUltimate_transcendence_level) < (1)) && ((FPGCAADGMOH.mExpeditionState) == (0))))
            {
                var local_68 = 0;
                var local_68_4 = 0;
                GStack_2b0 = pGVar1;
                this.GetNextEnchant_RemainExp(GStack_2b0, ref local_68_4, ref local_68);
                pTVar9 = TableManager.Instance;
                var auStack_1f0_01 = pTVar9.GetCharacterTable(this.FHKHNNOKAMK.mID);
                var local_90 = auStack_1f0_01;
                pTVar9 = TableManager.Instance;
                GStack_368 = pTVar9.GetCharacterTable(FPGCAADGMOH.mID);
                iVar2 = local_68_4;
                if ((((GStack_368.mMaterial_type == EMATERIAL_TYPE.SKILL || GStack_368.mMaterial_type == EMATERIAL_TYPE.SKILL_4 || GStack_368.mMaterial_type == EMATERIAL_TYPE.LEGEND_SKILL) || ((auStack_1f0_01.mCharacterGroupUID) == (GStack_368.mCharacterGroupUID))) || ((local_68_4) != (5))) && ((((auStack_1f0_01.mLegendType) == (GStack_368.mLegendType)) || ((local_68_4) != (5))) || ((auStack_1f0_01.mCharacterGroupUID) != (GStack_368.mCharacterGroupUID))))
                {
                    var auStack_420 = local_90;
                    iVar3 = this.GetNeedSkillLevel(auStack_420);
                    GStack_4e0 = pGVar1;
                    iVar4 = this.GetEqualGroupNumber(GStack_4e0);
                    var uVar11 = GStack_368.mMaterial_type;
                    if (((((iVar4) < (iVar3)) || ((iVar2) != (5))) && (((GStack_368.mLegendType) == (0)) || (((auStack_1f0_01.mLegendType) == (GStack_368.mLegendType)) || ((auStack_1f0_01.mCharacterGroupUID) != (GStack_368.mCharacterGroupUID))))) && ((uVar11 != EMATERIAL_TYPE.SKILL && uVar11 != EMATERIAL_TYPE.SKILL_4 && uVar11 != EMATERIAL_TYPE.LEGEND_SKILL) || iVar4 < iVar3))
                    { 
                        return ((uVar11) != EMATERIAL_TYPE.LEGEND_SKILL) && (((GStack_368.mLegendType) != (0)) && ((auStack_1f0_01.mCharacterGroupUID) != (GStack_368.mCharacterGroupUID)));
                    }
                }
            }
        }
        return true;
    }

    public bool IsEqualGroup(CharacterObj FPGCAADGMOH)
    {
        bool bVar1;
        TableManager pTVar2;
        CharacterTableStr GStack_1b0;
        CharacterTableStr GStack_f8;
        pTVar2 = TableManager.Instance;
        GStack_f8 = pTVar2.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar2 = TableManager.Instance;
        GStack_1b0 = pTVar2.GetCharacterTable(FPGCAADGMOH.mID);
        if ((((GStack_f8.mLegendType) == (0)) && ((GStack_1b0.mMaterial_type) == EMATERIAL_TYPE.SKILL)) || GStack_1b0.mMaterial_type == EMATERIAL_TYPE.SKILL_4 || GStack_1b0.mMaterial_type == EMATERIAL_TYPE.LEGEND_SKILL)
        {
            bVar1 = true;
        }
        else
        {
            bVar1 = ((GStack_f8.mCharacterGroupUID) == (GStack_1b0.mCharacterGroupUID)) && ((GStack_f8.mLegendType) == (GStack_1b0.mLegendType));
        }
        return bVar1;
    }

    public int GetNeedSkillLevel(CharacterTableStr HPFPEOIINDC)
    {
        int iVar2;
        int piVar4;
        int index;
        int iVar5;
        int[] pIVar6;
        SkillInfoInCharacterTableStr GVar7;

        index = 0;
        iVar5 = 0;
        do
        {
            iVar2 = HPFPEOIINDC.mSkillInfoList.Count;
            if ((iVar2) <= (index))
            {
                return iVar5;
            }
            GVar7 = HPFPEOIINDC.mSkillInfoList[index];
            var uVar1 = GVar7.mNaturalTypeEnum;
            piVar4 = this.FHKHNNOKAMK.mSkill_leader_level;
            if ((uVar1) == ESKILL_NATURAL_TYPE.LEADER_SKILL)
            {
                iVar5 = ((iVar5) + (GVar7.mSkillMaxLevel)) - (piVar4);
            }
            else if (uVar1 == ESKILL_NATURAL_TYPE.NORMAL_SKILL)
            {
                pIVar6 = this.FHKHNNOKAMK.mSkillLevels;
                piVar4 = pIVar6[index];
                iVar5 = ((iVar5) + (GVar7.mSkillMaxLevel)) - (piVar4);
            }
            index = (index) + (1);
        } while (true);
    }

    public void ClickMatInList(CharacterObj EANLOPNHBIE)
    {
        short iVar1;
        bool bVar2;
        ELEGEND_CHAR_TYPE iVar3;
        TableManager pTVar4;
        bool uVar8;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UI_Char_Enchant_MatSlot[] pUVar11;
        int uVar12;
        UI_Char_Enchant_MatSlot this_02;
        CharacterObj GStack_650;
        CharacterTableStr auStack_590;
        CharacterObj GStack_4d0;
        CharacterTableStr auStack_410;
        CharacterObj GStack_358;
        CharacterObj GStack_298;
        CharacterObj GStack_1d8;

        pTVar4 = TableManager.Instance;
        auStack_590 = pTVar4.GetCharacterTable(this.FHKHNNOKAMK.mID);
        iVar1 = auStack_590.mCharacterGroupUID;
        iVar3 = auStack_590.mLegendType;
        GStack_1d8 = EANLOPNHBIE;
        bVar2 = this.IsSelected(GStack_1d8);
        if (bVar2)
        {
            uVar12 = 0;
            while (true)
            {
                if ((this.BKMNMLCLMEJ.Length) <= (uVar12))
                {
                    if ((this.LDNHBHEAMBK) != (null))
                    {
                        this.LDNHBHEAMBK.Invoke();
                    }
                    return;
                }
                pUVar11 = this.BKMNMLCLMEJ;
                var auStack_590_co = pUVar11[uVar12]._HJFDJPOFPHH_k__BackingField;
                uVar8 = EANLOPNHBIE.Equals(auStack_590_co);
                if (uVar8)
                {
                    break;
                }
                uVar12 = (uVar12) + (1);
            }
            pUVar11 = this.BKMNMLCLMEJ;
            pUVar11[uVar12].Clear();
        }
        else
        {
            GStack_298 = EANLOPNHBIE;
            bVar2 = this.IsBlock(GStack_298);
            if (bVar2)
            {
                pTVar4 = TableManager.Instance;
                auStack_590 = pTVar4.GetCharacterTable(EANLOPNHBIE.mID);
                if (((auStack_590.mLegendType) != (0)) && ((((auStack_590.mMaterial_type) != EMATERIAL_TYPE.LEGEND_SKILL) && ((iVar1) != (auStack_590.mCharacterGroupUID))) || (((iVar3) != (auStack_590.mLegendType)) && ((iVar1) == (auStack_590.mCharacterGroupUID)))))
                {
                    this_00 = CommonMessageBox.Instance;
                    pTVar4 = TableManager.Instance;
                    NIALLLEJJJA = pTVar4.GetDescription("dimensionshift_0028");
                    this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                }
            }
            else
            {
                uVar12 = 0;
                while (true)
                {
                    if ((this.BKMNMLCLMEJ.Length) <= (uVar12))
                    {
                        if ((this.LDNHBHEAMBK) != (null))
                        {
                            this.LDNHBHEAMBK.Invoke();
                        }
                        return;
                    }
                    pUVar11 = this.BKMNMLCLMEJ;
                    GStack_358 = pUVar11[uVar12]._HJFDJPOFPHH_k__BackingField;
                    bVar2 = IsEmptyCharObj(GStack_358);
                    if (bVar2)
                    {
                        break;
                    }
                    uVar12 = (uVar12) + (1);
                }
                auStack_410 = auStack_590;
                var iVar3_i = this.GetNeedSkillLevel(auStack_410);
                if ((iVar3_i) < (1))
                {
                    bVar2 = false;
                }
                else
                {
                    GStack_4d0 = EANLOPNHBIE;
                    bVar2 = this.IsEqualGroup(GStack_4d0);
                }
                pUVar11 = this.BKMNMLCLMEJ;
                this_02 = pUVar11[uVar12];
                var auStack_590_ct = EANLOPNHBIE;
                GStack_650 = auStack_590_ct;
                this_02.SetData(GStack_650, bVar2);
                if ((this.JMHFMNDHFDI) != (null))
                {
                    this.JMHFMNDHFDI.Invoke(uVar12);
                }
            }
        }
        if ((this.LDNHBHEAMBK) != (null))
        {
            this.LDNHBHEAMBK.Invoke();
        }
        return;
    }

    public bool IsEmptyCharObj(CharacterObj EANLOPNHBIE)
    {
        var bVar1 = EANLOPNHBIE.Equals(new CharacterObj());
        return bVar1;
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

    public void RefreshChars(GameDefine.ESORT_ORDER LGEMNOIOBAB, GameDefine.ESORT_DIRECTION NJCBOPDJKFA)
    {
        CharacterObj[] pGVar1;
        pGVar1 = this.GetMats(LGEMNOIOBAB, NJCBOPDJKFA);
        this.LENJKMBMMPE = pGVar1;
        if ((this.OKANNJAGFLH) != (null))
        {
            this.OKANNJAGFLH.UpdateSlotDatas(pGVar1.Length);
            return;
        }
    }

    public CharacterObj[] GetMats(GameDefine.ESORT_ORDER LGEMNOIOBAB, GameDefine.ESORT_DIRECTION NJCBOPDJKFA)
    {
        byte uVar1;
        bool uVar4;
        UserInfo this_01;
        CharacterObj[] pGVar6;
        List<CharacterObj> this_02;
        TableManager pTVar7;
        EMATERIAL_TYPE uVar9;
        ELEGEND_CHAR_TYPE INNLCCEGGAC;
        uint uVar10;
        CharacterObj auStack_1e0;
        CharacterObj auStack_120;

        auStack_120 = new();
        uVar4 = FHKHNNOKAMK.Equals(auStack_120);
        if (!uVar4)
        {
            pTVar7 = TableManager.Instance;
            var auStack_120_ct = pTVar7.GetCharacterTable(this.FHKHNNOKAMK.mID);
            INNLCCEGGAC = auStack_120_ct.mLegendType;
            uVar1 = auStack_120_ct.mBorn_grade;
        }
        else
        {
            INNLCCEGGAC = GameDefine.ELEGEND_CHAR_TYPE.NONE;
            uVar1 = 0;
        }
        this_01 = UserInfo.Instance;
        uVar4 = Inlined.FUN_024e61bc(this.FHKHNNOKAMK.mEnchant_level, 5);
        if (!uVar4)
        {
            pGVar6 = this_01.GetSortedChars(LGEMNOIOBAB, NJCBOPDJKFA, true, false, null, INNLCCEGGAC);
        } else
        {
            pGVar6 = this_01.GetSortedChars(LGEMNOIOBAB, NJCBOPDJKFA, true, false, (LGMPNDOONNL, OAFDACCHLCL) =>
            {
                CharacterObj pGVar1;
                int uVar2;
                bool bVar3;
                int iVar4;
                TableManager pTVar5;
                bool uVar7;
                CharacterObj GStack_7c8;
                CharacterObj GStack_708;
                CharacterObj GStack_648;
                CharacterObj GStack_588;
                CharacterObj GStack_4c8;
                CharacterObj GStack_408;
                CharacterObj GStack_348;
                CharacterObj GStack_288;
                CharacterTableStr GStack_1c8;
                CharacterTableStr GStack_110;
                bool auStack_54;

                int[] UNK_0320e8d0 = new int[] { 1, 0, 1, 0, 1 };

                auStack_54 = false;
                pTVar5 = TableManager.Instance;
                GStack_110 = pTVar5.GetCharacterTable(LGMPNDOONNL.mID);
                pTVar5 = TableManager.Instance;
                GStack_1c8 = pTVar5.GetCharacterTable(OAFDACCHLCL.mID);
                pGVar1 = this.FHKHNNOKAMK;
                GStack_288 = pGVar1;
                GStack_348 = LGMPNDOONNL;
                auStack_54 = IsEqualGroup_1(GStack_288, GStack_348);
                GStack_408 = pGVar1;
                GStack_4c8 = OAFDACCHLCL;
                bVar3 = IsEqualGroup_1(GStack_408, GStack_4c8);
                uVar7 = Inlined.FUN_012402dc(auStack_54, bVar3);
                if (!uVar7)
                {
                    GStack_588 = pGVar1;
                    GStack_648 = LGMPNDOONNL;
                    bVar3 = IsEqualGroup_1(GStack_588, GStack_648);
                    if (!(bVar3))
                    {
                        GStack_708 = pGVar1;
                        GStack_7c8 = OAFDACCHLCL;
                        bVar3 = IsEqualGroup_1(GStack_708, GStack_7c8);
                        if (bVar3)
                        {
                            return 1;
                        }
                        if (GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL
                        || GStack_110.mMaterial_type == EMATERIAL_TYPE.AWAKEN_FLORA
                        || GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL_4
                        || GStack_110.mMaterial_type == EMATERIAL_TYPE.LEGEND_AWAKEN
                        || GStack_110.mMaterial_type == EMATERIAL_TYPE.LEGEND_SKILL)
                        {
                            auStack_54 = GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL || GStack_110.mMaterial_type == EMATERIAL_TYPE.AWAKEN_FLORA;
                        }
                        else
                        {
                            auStack_54 = false;
                        }
                        uVar7 = Inlined.FUN_012402dc(auStack_54, GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL || GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL_4 || GStack_110.mMaterial_type == EMATERIAL_TYPE.LEGEND_SKILL);
                        if (!uVar7)
                        {
                            if (GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL || GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL_4 || GStack_110.mMaterial_type == EMATERIAL_TYPE.LEGEND_SKILL)
                            {
                                iVar4 = -(1);
                                return iVar4;
                            }
                            if (GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL
                                || GStack_110.mMaterial_type == EMATERIAL_TYPE.AWAKEN_FLORA
                                || GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL_4
                                || GStack_110.mMaterial_type == EMATERIAL_TYPE.LEGEND_AWAKEN
                                || GStack_110.mMaterial_type == EMATERIAL_TYPE.LEGEND_SKILL)
                            {
                                uVar2 = ((int)GStack_110.mMaterial_type) - 3;
                                return UNK_0320e8d0[uVar2];
                            }
                        }
                        iVar4 = 0;
                        return iVar4;
                    }
                    iVar4 = -(1);
                }
                else
                {
                    if (GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL 
                        || GStack_110.mMaterial_type == EMATERIAL_TYPE.AWAKEN_FLORA 
                        || GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL_4
                        || GStack_110.mMaterial_type == EMATERIAL_TYPE.LEGEND_AWAKEN
                        || GStack_110.mMaterial_type == EMATERIAL_TYPE.LEGEND_SKILL)
                    {
                        auStack_54 = GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL || GStack_110.mMaterial_type == EMATERIAL_TYPE.AWAKEN_FLORA;
                    }
                    else
                    {
                        auStack_54 = false;
                    }
                    uVar7 = Inlined.FUN_012402dc(auStack_54, GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL || GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL_4 || GStack_110.mMaterial_type == EMATERIAL_TYPE.LEGEND_SKILL);
                    if (!uVar7)
                    {
                        if (GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL || GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL_4 || GStack_110.mMaterial_type == EMATERIAL_TYPE.LEGEND_SKILL)
                        {
                            iVar4 = -(1);
                            return iVar4;
                        }
                        if (GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL
                            || GStack_110.mMaterial_type == EMATERIAL_TYPE.AWAKEN_FLORA
                            || GStack_110.mMaterial_type == EMATERIAL_TYPE.SKILL_4
                            || GStack_110.mMaterial_type == EMATERIAL_TYPE.LEGEND_AWAKEN
                            || GStack_110.mMaterial_type == EMATERIAL_TYPE.LEGEND_SKILL)
                        {
                            uVar2 = ((int)GStack_110.mMaterial_type) - 3;
                            return UNK_0320e8d0[uVar2];
                        }
                    }
                    iVar4 = 0;
                }
                return iVar4;
            }, INNLCCEGGAC);
        }
        this_02 = new();
        uVar10 = 0;
        do
        {
            if ((pGVar6.Length) <= (uVar10))
            {
                if ((this_02) != (null))
                {
                    pGVar6 = this_02.ToArray();
                    return pGVar6;
                }
            }
            pTVar7 = TableManager.Instance;
            var auStack_120_ct = pTVar7.GetCharacterTable(pGVar6[uVar10].mID);
            uVar9 = auStack_120_ct.mMaterial_type;
            if ((INNLCCEGGAC) == (GameDefine.ELEGEND_CHAR_TYPE.NONE))
            {
                if ((((uVar9) < EMATERIAL_TYPE.SKILL_4) && ((uVar9) != EMATERIAL_TYPE.AWAKEN)) || (((uVar1) == 4) && ((uVar9) == EMATERIAL_TYPE.SKILL_4)))
                {
                    auStack_1e0 = pGVar6[uVar10];
                    auStack_120 = auStack_1e0;
                    this_02.Add(auStack_120);
                }
            }
            else if ((auStack_120_ct.mMaterial_type == EMATERIAL_TYPE.NORMAL || auStack_120_ct.mMaterial_type == EMATERIAL_TYPE.ENCHANT || auStack_120_ct.mMaterial_type == EMATERIAL_TYPE.AWAKEN_FLORA || auStack_120_ct.mMaterial_type == EMATERIAL_TYPE.LEGEND_SKILL))
            {
                auStack_1e0 = pGVar6[uVar10];
                auStack_120 = auStack_1e0;
                this_02.Add(auStack_120);
            }
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public bool IsEqualGroup_1(CharacterObj CJNDLCGGEPE, CharacterObj CCEGKKJNEMB)
    {
        bool bVar1;
        TableManager pTVar2;
        CharacterTableStr GStack_1c0;
        CharacterTableStr GStack_108;
        pTVar2 = TableManager.Instance;
        GStack_108 = pTVar2.GetCharacterTable(CJNDLCGGEPE.mID);
        pTVar2 = TableManager.Instance;
        GStack_1c0 = pTVar2.GetCharacterTable(CCEGKKJNEMB.mID);
        bVar1 = false;
        if (((GStack_108.mCharacterGroupUID) == (GStack_1c0.mCharacterGroupUID)) && ((CJNDLCGGEPE.mUID) != (CCEGKKJNEMB.mUID)))
        {
            bVar1 = (GStack_108.mLegendType) == (GStack_1c0.mLegendType);
        }
        return bVar1;
    }

    public void GetNextEnchant_RemainExp(CharacterObj EANLOPNHBIE, ref int BKAEDABANFG, ref int FILNDOEFHBM)
    {
        bool bVar2;
        int iVar3;
        TableManager pTVar4;
        int NIFONIMPPDO;
        int iVar6;
        int iVar7;
        int uVar8;
        UI_Char_Enchant_MatSlot[] pUVar10;
        GameTableDataStr GVar11;
        CharacterObj GStack_1d8;
        CharacterTableStr GStack_118;

        pTVar4 = TableManager.Instance;
        GStack_118 = pTVar4.GetCharacterTable(EANLOPNHBIE.mID);
        uVar8 = 0;
        iVar7 = 0;
        NIFONIMPPDO = GStack_118.mGrade;
        while (true)
        {
            if ((this.BKMNMLCLMEJ.Length) <= (uVar8))
            {
                BKAEDABANFG = EANLOPNHBIE.mEnchant_level;
                FILNDOEFHBM = (EANLOPNHBIE.mEnchant_exp) + (iVar7);
                pTVar4 = TableManager.Instance;
                if ((pTVar4) != (null))
                {
                    var GStack_118_1 = pTVar4.GetCharGradeTable(GStack_118.mBorn_grade, NIFONIMPPDO, GStack_118.mAttackRangeTableID, GStack_118.mLegendType);
                    iVar7 = BKAEDABANFG;
                    if ((iVar7) != (5))
                    {
                        iVar6 = FILNDOEFHBM;
                        do
                        {
                            if ((iVar6) < (GStack_118_1.mEnchant_total_exp))
                            {
                                return;
                            }
                            BKAEDABANFG = (iVar7) + (1);
                            iVar6 = (FILNDOEFHBM) - (GStack_118_1.mEnchant_total_exp);
                            FILNDOEFHBM = iVar6;
                            iVar7 = BKAEDABANFG;
                        } while ((iVar7) != (5));
                    }
                    FILNDOEFHBM = 0;
                    return;
                }
            }
            pUVar10 = this.BKMNMLCLMEJ;
            if ((pUVar10.Length) <= (uVar8))
            {
                break;
            }
            GStack_1d8 = pUVar10[uVar8]._HJFDJPOFPHH_k__BackingField;
            bVar2 = this.IsEmptyCharObj(GStack_1d8);
            if (!(bVar2))
            {
                pTVar4 = TableManager.Instance;
                pUVar10 = this.BKMNMLCLMEJ;
                var GStack_118_00 = pTVar4.GetCharacterTable(pUVar10[uVar8]._HJFDJPOFPHH_k__BackingField.mID);
                var bVar1 = GStack_118_00.mGrade;
                var uVar9 = GStack_118_00.mMaterial_type;
                if (uVar9 != EMATERIAL_TYPE.SKILL && uVar9 != EMATERIAL_TYPE.SKILL_4 && uVar9 != EMATERIAL_TYPE.LEGEND_SKILL)
                {
                    pTVar4 = TableManager.Instance;
                    iVar3 = pTVar4.GetCharEnchantExp(GStack_118.mBorn_grade, NIFONIMPPDO, GStack_118.mAttackRangeTableID, bVar1, GStack_118.mLegendType);
                    if ((uVar9) == EMATERIAL_TYPE.AWAKEN_FLORA)
                    {
                        pTVar4 = TableManager.Instance;
                        GVar11 = pTVar4.GetGameInfo(0x495d5, 0);
                        iVar3 = (iVar3) * (GVar11.mValue01);
                    }
                    iVar7 = (iVar3) + (iVar7);
                }
            }
            uVar8 = (uVar8) + (1);
        }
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

        pUVar1 = UserInfo.Instance;
        LGEMNOIOBAB = pUVar1.LoadSortOrder(GameDefine.ECHARACTER_MATERIAL_TYPE.MATERIAL);
        pUVar1 = UserInfo.Instance;
        NJCBOPDJKFA = pUVar1.LoadSortDirection(GameDefine.ECHARACTER_MATERIAL_TYPE.MATERIAL);
        this.RefreshChars(LGEMNOIOBAB, NJCBOPDJKFA);
        this_00 = this.GFMDDLDONNG;
        pUVar1 = UserInfo.Instance;
        GStack_110 = pUVar1.UserInfoObj;
        local_114 = GStack_110.mCharSlotNum;
        LNENGBAHBKI = UtilityClass.StrFormat_1("{0}/{1}", this.LENJKMBMMPE.Length, local_114);
        this_00.text = LNENGBAHBKI;
        return;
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

    public void SetData(CharacterObj IHMIKDGIEAD)
    {
        this.FHKHNNOKAMK = IHMIKDGIEAD;
        return;
    }

    public int GetEqualGroupNumber(CharacterObj DBKHNMDCHLO)
    {
        bool bVar1;
        bool uVar2;
        TableManager pTVar3;
        int iVar5;
        UI_Char_Enchant_MatSlot[] pUVar6;
        int uVar7;
        CharacterObj GStack_290;
        CharacterTableStr GStack_1d0;

        pTVar3 = TableManager.Instance;
        GStack_1d0 = pTVar3.GetCharacterTable(DBKHNMDCHLO.mID);
        uVar7 = 0;
        iVar5 = 0;
        do
        {
            if ((this.BKMNMLCLMEJ.Length) <= (uVar7))
            {
                return iVar5;
            }
            pUVar6 = this.BKMNMLCLMEJ;
            GStack_290 = pUVar6[uVar7]._HJFDJPOFPHH_k__BackingField;
            bVar1 = this.IsEmptyCharObj(GStack_290);
            if (!(bVar1))
            {
                pTVar3 = TableManager.Instance;
                pUVar6 = this.BKMNMLCLMEJ;
                // note: this previously assigned GStack_1d0 then assigned that to auStack_118
                // this is likely nonsense from Ghidra!
                var auStack_118 = pTVar3.GetCharacterTable(pUVar6[uVar7]._HJFDJPOFPHH_k__BackingField.mID);
                uVar2 = Inlined.FUN_024e5400(auStack_118.mCharacterGroupUID, GStack_1d0.mCharacterGroupUID);
                if ((GStack_1d0.mLegendType) == (0))
                {
                    if (!uVar2)
                    {
                        if ((auStack_118.mMaterial_type != EMATERIAL_TYPE.SKILL_4) && (auStack_118.mMaterial_type != EMATERIAL_TYPE.SKILL))
                        {
                            uVar7 = (uVar7) + (1);
                            continue;
                        }
                    }
                    iVar5 = (iVar5) + (1);
                }
                else
                {
                    iVar5 = (iVar5) + ((uVar2 || auStack_118.mMaterial_type == EMATERIAL_TYPE.LEGEND_SKILL) ? 1 : 0);
                }
            }
            uVar7 = (uVar7) + (1);
        } while (true);
    }
}