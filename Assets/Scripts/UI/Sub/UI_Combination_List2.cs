using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Combination_List2 : BaseSubUI
{
    private UI_UPGridReuse OKANNJAGFLH;
    private GameDefine.CharacterObj[] LENJKMBMMPE;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private UI_Char_Combination_MatSlot[] BKMNMLCLMEJ;
    private Action LDNHBHEAMBK;
    public int BFCFBIAOKGD;
    public int BLJAJHKEEPJ;
    public int LCANCCCLPOD;
    public int IGPNMMKCEJE;
    public UILabel mLbEmptyMessage;

    public bool Show()
    {
        bool bVar1;
        GameObject pGVar2;
        pGVar2 = this.gameObject;
        bVar1 = pGVar2.activeSelf;
        if (bVar1)
        {
            bVar1 = true;
        }
        else
        {
            pGVar2 = this.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            bVar1 = false;
        }
        return bVar1;
    }

    public void Init(UI_Char_Combination_MatSlot[] DMIDJLJMOJJ, Action JGJDDGFFKHN)
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UI_UPGridReuse pUVar5;
        GameObject pGVar6;
        UI_CommonSort_Character this_01;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Info_UserCharList/Scroll View/Grid/Slot/Skill");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Info_UserCharList/Scroll View/Grid/Slot/New");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        this.BKMNMLCLMEJ = DMIDJLJMOJJ;
        this.LDNHBHEAMBK = JGJDDGFFKHN;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Info_UserCharList/Label_title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0090");
        pUVar2.text = pSVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("List/Info_UserCharList/Scroll View/Grid");
        pUVar5 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar5;
        pUVar5.InitSlots<UI_CharSlot>(this.InitSlot);
        pTVar1 = this.LOOBBJGDEEF.Find("List/Info_UserCharList/Button_Sort@Old01");
        pGVar6 = pTVar1.gameObject;
        pGVar6.SetActive(false);
        pTVar1 = this.LOOBBJGDEEF.Find("List/Info_UserCharList/Button_Sort");
        pGVar6 = pTVar1.gameObject;
        this_01 = pGVar6.AddComponent<UI_CommonSort_Character>();
        this_01.Init(this.RefreshChars, GameDefine.ECHARACTER_MATERIAL_TYPE.MATERIAL, string.Empty);
        pGVar6 = this_01.gameObject;
        pGVar6.SetActive(true);
        pTVar1 = this.LOOBBJGDEEF.Find("List/Btn_x");
        var pUVar5_1 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar5_1.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.Close);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("List/Info_UserCharList/Label_EmptyMessage");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.mLbEmptyMessage = pUVar2;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("combination_010");
        pUVar2.text = pSVar4;
        pGVar6 = this.mLbEmptyMessage.gameObject;
        pGVar6.SetActive(false);
        return;
    }

    public override void CustomBackFunction()
    {
        bool bVar1;
        UIManager this_00;
        BaseSubUI x;

        this_00 = UIManager.Instance;
        x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Block);
        bVar1 = x == null;
        if (bVar1)
        {
            this.Hide();
            return;
        }
        return;
    }

    public void Close()
    {
        GameObject this_00;
        this_00 = this.gameObject;
        this_00.SetActive(false);
        return;
    }

    public void Hide()
    {
        GameObject this_00;
        this_00 = this.gameObject;
        this_00.SetActive(false);
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        bool bVar1;
        UI_CharSlot this_00;
        CharacterObj[] pGVar4;
        CharacterObj GStack_350;
        CharacterObj GStack_290;
        CharacterObj GStack_1d0;

        this_00 = KPABBBGBLAP.GetComponent<UI_CharSlot>();
        pGVar4 = this.LENJKMBMMPE;
        var auStack_110 = pGVar4[FGNBLEPEEJI];
        GStack_1d0 = auStack_110;
        this_00.SetData(GStack_1d0, this.ClickMatInList, this.ShowPlayerInfo);
        pGVar4 = this.LENJKMBMMPE;
        GStack_290 = pGVar4[FGNBLEPEEJI];
        bVar1 = this.IsSelected(GStack_290);
        if (bVar1)
        {
            this_00.SetSelecting(true);
        }
        else
        {
            pGVar4 = this.LENJKMBMMPE;
            GStack_350 = pGVar4[FGNBLEPEEJI];
            bVar1 = this.IsBlock(GStack_350);
            this_00.SetSelecting(false);
            if (bVar1)
            {
                bVar1 = true;
                this_00.SetDimmed(bVar1);
                return;
            }
        }
        bVar1 = false;
        this_00.SetDimmed(bVar1);
        return;
    }

    public void RefreshChars(GameDefine.ESORT_ORDER LGEMNOIOBAB, GameDefine.ESORT_DIRECTION NJCBOPDJKFA)
    {
        CharacterObj[] pGVar1;
        GameObject this_00;
        int lVar2;

        pGVar1 = this.GetMats(LGEMNOIOBAB, NJCBOPDJKFA);
        this.LENJKMBMMPE = pGVar1;
        this.OKANNJAGFLH.UpdateSlotDatas(pGVar1.Length);
        lVar2 = this.LENJKMBMMPE.Length;
        this_00 = this.mLbEmptyMessage.gameObject;
        if ((this_00) != (null))
        {
            this_00.SetActive((lVar2) == (0));
            return;
        }
    }

    public void ClickMatInList(CharacterObj EANLOPNHBIE)
    {
        bool bVar1;
        TableManager this_00;
        bool uVar5;
        CharacterObj FPGCAADGMOH;
        UI_Char_Combination_MatSlot[] pUVar8;
        UI_Char_Combination_MatSlot this_01;
        int uVar9;

        this_00 = TableManager.Instance;
        var GStack_350 = this_00.GetCharacterTable(EANLOPNHBIE.mID);
        var GStack_1d0 = EANLOPNHBIE;
        bVar1 = this.IsSelected(GStack_1d0);
        if (bVar1)
        {
            var GStack_4d0 = EANLOPNHBIE;
            FPGCAADGMOH = GStack_4d0;
            bVar1 = this.IsSelected(FPGCAADGMOH);
            if (bVar1)
            {
                uVar9 = 0;
                while (true)
                {
                    if ((this.BKMNMLCLMEJ.Length) <= (uVar9))
                    {
                        break;
                    }
                    pUVar8 = this.BKMNMLCLMEJ;
                    var GStack_350_1 = pUVar8[uVar9].mCharObj;
                    var auStack_110 = GStack_350_1;
                    var auStack_590 = EANLOPNHBIE;
                    uVar5 = auStack_590.Equals(auStack_110);
                    if (uVar5)
                    {
                        pUVar8 = this.BKMNMLCLMEJ;
                        GStack_350_1 = pUVar8[uVar9].mCharObj;
                        if ((GStack_350_1.mUID) == (EANLOPNHBIE.mUID))
                        {
                            pUVar8 = this.BKMNMLCLMEJ;
                            pUVar8[uVar9].Clear();
                        }
                    }
                    uVar9 = (uVar9) + (1);
                }
            }
        }
        else
        {
            var GStack_290 = EANLOPNHBIE;
            FPGCAADGMOH = GStack_290;
            bVar1 = this.IsBlock(FPGCAADGMOH);
            if (!(bVar1))
            {
                pUVar8 = this.BKMNMLCLMEJ;
                this_01 = pUVar8[this.LCANCCCLPOD];
                var GStack_350_1 = EANLOPNHBIE;
                var GStack_410 = GStack_350_1;
                FPGCAADGMOH = GStack_410;
                this_01.SetData(FPGCAADGMOH);
            }
        }
        this.UpdateContents();
        if ((this.LDNHBHEAMBK) != (null))
        {
            this.LDNHBHEAMBK.Invoke();
        }
        this.Hide();
        return;
    }

    public CharacterObj[] GetMats(GameDefine.ESORT_ORDER LGEMNOIOBAB, GameDefine.ESORT_DIRECTION NJCBOPDJKFA)
    {
        UserInfo this_00;
        CharacterObj[] pGVar1;
        List<CharacterObj> this_01;
        TableManager this_02;
        int uVar3;

        this_00 = UserInfo.Instance;
        pGVar1 = this_00.GetSortedChars(LGEMNOIOBAB, NJCBOPDJKFA, false, false, null, GameDefine.ELEGEND_CHAR_TYPE.NORMAL);
        this_01 = new();
        uVar3 = 0;
        do
        {
            if ((pGVar1.Length) <= (uVar3))
            {
                pGVar1 = this_01.ToArray();
                return pGVar1;
            }
            this_02 = TableManager.Instance;
            var auStack_120 = this_02.GetCharacterTable(pGVar1[uVar3].mID);
            if ((((auStack_120.mLegendType) == (0)) && ((auStack_120.mCombination) != (1))) && ((this.BFCFBIAOKGD) <= (auStack_120.mGrade)))
            {
                if (((this.BLJAJHKEEPJ) <= (pGVar1[uVar3].mLevel)) && (((this.IGPNMMKCEJE) == (0)) || ((this.IGPNMMKCEJE) == (auStack_120.mID))))
                {
                    var auStack_1e0 = pGVar1[uVar3];
                    var auStack_120_1 = auStack_1e0;
                    this_01.Add(auStack_120_1);
                }
            }
            uVar3 = (uVar3) + (1);
        } while (true);
    }

    public bool IsBlock(CharacterObj FPGCAADGMOH)
    {
        CharacterObj pGVar1;
        bool uVar4;
        UserInfo this_00;
        int iVar6;
        UserInfoObj GStack_108;

        pGVar1 = this.FHKHNNOKAMK;
        var GStack_108_1 = FPGCAADGMOH;
        uVar4 = pGVar1.Equals(GStack_108_1);
        if (!uVar4)
        {
            iVar6 = FPGCAADGMOH.mUID;
        }
        else
        {
            iVar6 = FPGCAADGMOH.mUID;
            if ((pGVar1.mUID) == (iVar6))
            {
                return true;
            }
        }
        this_00 = UserInfo.Instance;
        if ((this_00) != (null))
        {
            GStack_108 = this_00.UserInfoObj;
            if (((((iVar6) != (GStack_108.mRepresentative)) && ((FPGCAADGMOH.mIs_lock) == (false))) && ((FPGCAADGMOH.mLobbyCharNum) < (1))) && (((FPGCAADGMOH.mBattle_deck) == (false)) && ((FPGCAADGMOH.mGuild_battle_deck) == (false))))
            {
                return (FPGCAADGMOH.mExpeditionState) != (0);
            }
            return true;
        }
        return false;
    }

    public bool IsSelected(CharacterObj MIPMEAGFBOG)
    {
        bool uVar4;
        UI_Char_Combination_MatSlot[] pUVar6;
        int uVar7;

        uVar7 = 0;
        do
        {
            if ((this.BKMNMLCLMEJ.Length) <= (uVar7))
            {
                return false;
            }
            pUVar6 = this.BKMNMLCLMEJ;
            var GStack_1d0 = pUVar6[uVar7].mCharObj;
            var auStack_110 = GStack_1d0;
            var auStack_290 = MIPMEAGFBOG;
            uVar4 = auStack_110.Equals(auStack_290);
            if (uVar4)
            {
                pUVar6 = this.BKMNMLCLMEJ;
                GStack_1d0 = pUVar6[uVar7].mCharObj;
                if ((GStack_1d0.mUID) == (MIPMEAGFBOG.mUID))
                {
                    return true;
                }
            }
            uVar7 = (uVar7) + (1);
        } while (true);
    }

    public void ShowPlayerInfo(CharacterObj EANLOPNHBIE)
    {
        bool bVar2;
        UIManager this_00;
        UI_Popup_PlayerInfo_Detail this_01;
        UserInfo pUVar3;
        List<EquipmentObj> JKPIFMEIOFG;

        bVar2 = this.OKANNJAGFLH.IsDragging();
        if (!(bVar2))
        {
            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo_Detail) as UI_Popup_PlayerInfo_Detail;
            var auStack_110 = EANLOPNHBIE;
            pUVar3 = UserInfo.Instance;
            JKPIFMEIOFG = pUVar3.GetInstalledEquips(EANLOPNHBIE.mUID);
            pUVar3 = UserInfo.Instance;
            var GStack_138 = pUVar3.GetCharEquipObj(EANLOPNHBIE.mUID);
            var GStack_1f8 = auStack_110;
            var GStack_220 = GStack_138;
            this_01.Init(GStack_1f8, JKPIFMEIOFG, GStack_220);
            this.OKANNJAGFLH.StopDrag();
        }
        return;
    }

    public void UpdateContents()
    {
        GameDefine.ESORT_ORDER LGEMNOIOBAB;
        GameDefine.ESORT_DIRECTION NJCBOPDJKFA;
        UserInfo pUVar1;

        pUVar1 = UserInfo.Instance;
        LGEMNOIOBAB = pUVar1.LoadSortOrder(GameDefine.ECHARACTER_MATERIAL_TYPE.MATERIAL);
        pUVar1 = UserInfo.Instance;
        NJCBOPDJKFA = pUVar1.LoadSortDirection(GameDefine.ECHARACTER_MATERIAL_TYPE.MATERIAL);
        this.RefreshChars(LGEMNOIOBAB, NJCBOPDJKFA);
        return;
    }
}