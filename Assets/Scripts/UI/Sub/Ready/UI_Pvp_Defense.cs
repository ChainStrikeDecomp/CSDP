using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Pvp_Defense : Base_UI_Ready
{
    private UI_Ready_Arrangement_Slot_MyCharacter[,] MHDLOBAJGLM;
    private UILabel AKNELOCFLFC;
    private int JJGAGLDOODN;

    public void OnDisable()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Mouse);
        return;
    }

    public void Init()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UI_CommonSort_Character this_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar3;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        UI_Ready_LeaderSlot pUVar7;
        UIButton pUVar8;
        List<EventDelegate> pLVar10;
        GameTableDataStr GVar11;
        CharacterObj GStack_120;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_ReleaseAll/Icon");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_List_Character/Scroll View/Slot/New");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Setting/Background/Info_Arrange/MyCharacter_Original/Leader");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        this.InitCharList("Group_List_Character/Scroll View/Grid");
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("TitleBar/Button_Sort@Old01");
        pGVar2 = pTVar1.gameObject;
        pGVar2.SetActive(false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("TitleBar/Button_Sort");
        pGVar2 = pTVar1.gameObject;
        this_00 = pGVar2.AddComponent<UI_CommonSort_Character>();
        this_00.Init(base.SetCharList, ECHARACTER_MATERIAL_TYPE.NONE, string.Empty);
        pGVar2 = this_00.gameObject;
        pGVar2.SetActive(true);
        pUVar3 = this.InitArrangedSlots();
        this.MHDLOBAJGLM = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Setting/Background/Info/Player/Count");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.AKNELOCFLFC = pUVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Setting/Background/Info/Player/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle0041");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Setting/Background/Info/Enemy/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle0040");
        pUVar4.text = pSVar6;
        pTVar5 = TableManager.Instance;
        GVar11 = pTVar5.GetGameInfo(500000, 0);
        this.JJGAGLDOODN = GVar11.mValue01;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Setting/Background/Info/Player/Total");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        var IPJKHGDPJFJ = Inlined.FUN_024e61d4(this.JJGAGLDOODN);
        pSVar6 = UtilityClass.StrFormat("/{0}", IPJKHGDPJFJ);
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Setting/Background/LeaderSlot");
        pGVar2 = pTVar1.gameObject;
        pUVar7 = pGVar2.AddComponent<UI_Ready_LeaderSlot>();
        this.HAJCHLCHPKB = pUVar7;
        pUVar7.Init(Base_UI_Ready.eTEAM._1, this.ClickLeaderSlot);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Setting/Background/Leader_Info/Label_description");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pUVar7 = this.HAJCHLCHPKB;
        this.LBPNDNABHID = pUVar4;
        GStack_120 = new();
        this.SetLeaderSlot(pUVar7, pUVar4, GStack_120);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Setting/Background/Btn_Auto");
        pUVar8 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar8.onClick;
        EventDelegate.Set(pLVar10, this.ClickAuto);
        pTVar1 = pUVar8.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("lobby_0016");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Setting/Background/Btn_ReleaseAll");
        pUVar8 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar8.onClick;
        EventDelegate.Set(pLVar10, this.DoReleaseAll);
        pTVar1 = pUVar8.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common0020");
        pUVar4.text = pSVar6;
        pTVar1 = pUVar8.transform;
        pTVar1 = pTVar1.Find("Icon");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Dimmed");
        pUVar8 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar8.onClick;
        EventDelegate.Set(pLVar10, this.ClickThis);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Setting/Background/Btn_Nexus");
        pUVar8 = pTVar1.GetComponent<UIButton>();
        pLVar10 = pUVar8.onClick;
        EventDelegate.Set(pLVar10, this.ClickNexus);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Setting/Background/Enemy Area/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("rankgame_0045");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("TitleBar/Label_TabTitle");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("rankgame_0018");
        pUVar4.text = pSVar6;
        return;
    }

    public override void ClearSeletedChar()
    {
        PvPManager this_00;
        List<BattleDeckObj> JAAGCAMDDFL;

        base.ClearSeletedChar();
        this.SetNormalState();
        this_00 = PvPManager.Instance;
        JAAGCAMDDFL = this.GetBattleDeckObjs();
        this_00.UpdateMyBattleDeck(JAAGCAMDDFL);
        return;
    }

    public override void ClickListSlot(CharacterObj EANLOPNHBIE)
    {
        bool bVar2;
        TableManager this_00;
        TableManager this_01;
        CharacterObj GStack_350;
        CharacterObj GStack_1d0;

        var GStack_110 = EANLOPNHBIE;
        var uVar5 = this.FNFGNLGLPEC.Equals(GStack_110);
        if (!uVar5)
        {
            if ((EANLOPNHBIE.mID) != (0))
            {
                this_00 = TableManager.Instance;
                this_01 = TableManager.Instance;
                var GStack_110_00 = this_01.GetCharacterTable(EANLOPNHBIE.mID);
                bVar2 = this_00.IsBlockedFunctionControlInt("char_batch_dimmed", GStack_110_00.mCharacterGroupUID);
                if (bVar2)
                {
                    if ((this.OKANNJAGFLH) != (null))
                    {
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    }
                    return;
                }
            }
            if ((this.CEJDHGKAMBK) != (false))
            {
                GStack_1d0 = EANLOPNHBIE;
                var EANLOPNHBIE_00 = GStack_1d0;
                bVar2 = this.IsInArrangedSlots(EANLOPNHBIE_00);
                if (bVar2)
                {
                    var auStack_290 = EANLOPNHBIE;
                    GStack_110 = auStack_290;
                    this.SetLeader(GStack_110);
                    if ((this.OKANNJAGFLH) != (null))
                    {
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    }
                    return;
                }
            }
            this.SetNormalState();
            this.FNFGNLGLPEC = EANLOPNHBIE;
            GStack_350 = EANLOPNHBIE;
            this.SetArrangementState(GStack_350);
        }
        else
        {
            this.ClearSeletedChar();
        }
        if ((this.OKANNJAGFLH) != (null))
        {
            this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
        }
        return;
    }

    public override UI_Ready_Arrangement_Slot_MyCharacter GetArrangedSlot(CharacterObj AOAMHCAMHJI)
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar5;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        CharacterObj GStack_1e0;

        var uVar7 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar7))
            {
                return null;
            }
            var uVar8 = 0;
            var lVar6 = uVar7;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar8))
                {
                    break;
                }
                pUVar5 = this.MHDLOBAJGLM;
                x = pUVar5[lVar6, uVar8];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar5 = this.MHDLOBAJGLM;
                    GStack_1e0 = pUVar5[lVar6, uVar8].mCharObj;
                    if ((GStack_1e0.mChar_type) == (AOAMHCAMHJI.mChar_type))
                    {
                        pUVar5 = this.MHDLOBAJGLM;
                        GStack_1e0 = pUVar5[lVar6, uVar8].mCharObj;
                        var auStack_120 = GStack_1e0;
                        var uVar4 = Inlined.FUN_024e61bc(auStack_120.mUID, AOAMHCAMHJI.mUID);
                        if (uVar4)
                        {
                            pUVar5 = this.MHDLOBAJGLM;
                            return pUVar5[lVar6, uVar8];
                        }
                    }
                }
                uVar8 = (uVar8) + (1);
            }
            uVar7 = (uVar7) + (1);
        } while (true);
    }

    protected override void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        CharacterObj pGVar1;
        bool bVar2;
        UI_Ready_Slot this_00;
        TableManager this_03;
        TableManager this_04;
        CharacterObj[] pGVar8;
        CharacterObj GStack_4d0;
        CharacterObj GStack_290;
        CharacterObj GStack_1d0;

        this_00 = KPABBBGBLAP.GetComponent<UI_Ready_Slot>();
        pGVar8 = this.FKMGCHPHCGI;
        GStack_1d0 = pGVar8[FGNBLEPEEJI];
        GStack_290 = GStack_1d0;
        this_00.SetData(GStack_290, this.ClickListSlot, this.ShowPlayerInfo);
        var auStack_350 = this_00.mCharObj;
        var auStack_110 = auStack_350;
        var uVar6 = auStack_110.Equals(new CharacterObj());
        if (uVar6)
        {
            return;
        }
        pGVar1 = this.FNFGNLGLPEC;
        uVar6 = pGVar1.Equals(new CharacterObj());
        if (!uVar6)
        {
            GStack_1d0 = this_00.mCharObj;
            auStack_350 = GStack_1d0;
            uVar6 = pGVar1.Equals(auStack_350);
            if (uVar6)
            {
                this_00.SetDimmed(false);
                bVar2 = true;
                goto LAB_01e188a0;
            }
            this_00.SetDimmed(true);
        }
        else
        {
            this_00.SetDimmed(false);
        }
        bVar2 = false;
    LAB_01e188a0:
        this_00.SetSelecting(bVar2);
        GStack_1d0 = this_00.mCharObj;
        if ((GStack_1d0.mID) != (0))
        {
            this_03 = TableManager.Instance;
            this_04 = TableManager.Instance;
            GStack_1d0 = this_00.mCharObj;
            var auStack_350_00 = this_04.GetCharacterTable(GStack_1d0.mID);
            bVar2 = this_03.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_350_00.mCharacterGroupUID);
            if (bVar2)
            {
                this_00.SetDimmed(true);
                this_00.SetSelecting(false);
            }
        }
        GStack_1d0 = this_00.mCharObj;
        GStack_4d0 = GStack_1d0;
        bVar2 = this.IsInArrangedSlots(GStack_4d0);
        if ((this_00) != (null))
        {
            this_00.SetSelection(bVar2);
            return;
        }
    }

    public override void SetLeader(CharacterObj EANLOPNHBIE)
    {
        PvPManager this_00;
        List<BattleDeckObj> JAAGCAMDDFL;
        UI_Ready_LeaderSlot GHPNMNPENMN;
        UILabel JJDACFGKCKA;
        CharacterObj GStack_f0;

        this.ClearSeletedChar();
        if ((EANLOPNHBIE.mChar_type) == (0))
        {
            GHPNMNPENMN = this.HAJCHLCHPKB;
            JJDACFGKCKA = this.LBPNDNABHID;
            GStack_f0 = EANLOPNHBIE;
            this.SetLeaderSlot(GHPNMNPENMN, JJDACFGKCKA, GStack_f0);
            this.UpdateArrangedLeader();
        }
        this_00 = PvPManager.Instance;
        JAAGCAMDDFL = this.GetBattleDeckObjs();
        this_00.UpdateMyBattleDeck(JAAGCAMDDFL);
        return;
    }

    public void ClickAuto()
    {
        int CKNCLBKBLOG;
        Vector2 POPOPJDMDDO;
        bool bVar1;
        int iVar2;
        int iVar3;
        UserInfo pUVar4;
        UI_Ready_Arrangement_Slot_MyCharacter this_00;
        CharacterObj[] collection;
        List<CharacterObj> pLVar5;
        List<CharacterObj> this_01;
        RandomClass pRVar6;
        TableManager pTVar12;
        int iVar16;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar17;
        CharacterObj GStack_808;
        CharacterObj GStack_748;
        CharacterObj GStack_688;
        Vector2 VStack_5c8;
        NexusObj GStack_5c0;
        CharacterObj GStack_590;
        NexusObj GStack_4d0;
        NexusObj GStack_320;
        CharacterObj GStack_2e8;
        NexusObj GStack_228;
        Vector2 VStack_1f8;

        this.DoReleaseAll();
        pUVar4 = UserInfo.Instance;
        GStack_228 = pUVar4.mNexusObj;
        GStack_320 = GStack_228;
        GStack_2e8 = UtilityClass.ChangeToCharObj(GStack_320);
        var auStack_130 = GStack_2e8;
        this_00 = this.GetArrangedSlot(auStack_130);
        this_00.SetCharacter(new());
        pUVar4 = UserInfo.Instance;
        GStack_4d0 = pUVar4.mNexusObj;
        GStack_5c0 = GStack_4d0;
        GStack_590 = UtilityClass.ChangeToCharObj(GStack_5c0);
        VStack_5c8 = new(2.0f, 0.0f);
        GStack_688 = GStack_590;
        this.ArrangeCharacter(GStack_688, VStack_5c8);
        pUVar4 = UserInfo.Instance;
        collection = pUVar4.GetCharObjs();
        pLVar5 = new(collection);
        pLVar5 = this.GetSortedCharObjs(pLVar5);
        this_01 = new();
        iVar16 = 0;
        while (true)
        {
            iVar2 = pLVar5.Count;
            if ((iVar2) <= (iVar16))
            {
                break;
            }
            iVar2 = this_01.Count;
            if ((this.JJGAGLDOODN) <= (iVar2))
            {
                break;
            }
            auStack_130 = pLVar5[iVar16];
            GStack_748 = auStack_130;
            bVar1 = this.IsOverlap(GStack_748, this_01, false);
            if (!(bVar1))
            {
                GStack_2e8 = pLVar5[iVar16];
                auStack_130 = GStack_2e8;
                this_01.Add(auStack_130);
            }
            iVar16 = (iVar16) + (1);
        }
        iVar16 = 0;
        while (true)
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (iVar16))
            {
                pLVar5 = new();
                iVar16 = 0;
                do
                {
                    iVar2 = this_01.Count;
                    if ((iVar2) <= (iVar16))
                    {
                        iVar2 = pLVar5.Count;
                        if ((iVar2) == (0))
                        {
                            GStack_2e8 = this_01[0];
                            var auStack_8c8 = GStack_2e8;
                            auStack_130 = auStack_8c8;
                        }
                        else
                        {
                            GStack_2e8 = this.GetCharObj_Leader(pLVar5);
                            var auStack_988 = GStack_2e8;
                            auStack_130 = auStack_988;
                        }
                        this.SetLeader(auStack_130);
                        this.ClearSeletedChar();
                        return;
                    }
                    pTVar12 = TableManager.Instance;
                    auStack_130 = this_01[iVar16];
                    var GStack_2e8_00 = pTVar12.GetCharacterTable(auStack_130.mID);
                    CKNCLBKBLOG = GStack_2e8_00.mLeaderSkillTableID;
                    if ((GStack_2e8_00.mLeaderSkillTableID) != (0))
                    {
                        pTVar12 = TableManager.Instance;
                        var auStack_130_00 = pTVar12.GetSkillTable(CKNCLBKBLOG);
                        if (((auStack_130_00.mIsLeaderSkill) != (false)) && (auStack_130_00.mLeaderSkillActiveChapterTypeEnum == ESKILL_CHATER_TYPE.NONE || auStack_130_00.mLeaderSkillActiveChapterTypeEnum == ESKILL_CHATER_TYPE.PVP))
                        {
                            GStack_2e8 = this_01[iVar16];
                            auStack_130 = GStack_2e8;
                            pLVar5.Add(auStack_130);
                        }
                    }
                    iVar16 = (iVar16) + (1);
                } while (true);
            }
            pRVar6 = RandomClass.Instance;
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            iVar2 = pRVar6.Random_BaseInt(0, iVar2, false);
            pRVar6 = RandomClass.Instance;
            if ((this.MHDLOBAJGLM) == (null))
            {
                break;
            }
            iVar3 = this.MHDLOBAJGLM.GetLength(1);
            iVar3 = pRVar6.Random_BaseInt(0, iVar3, false);
            VStack_1f8 = new(iVar2, iVar3);
            pUVar17 = this.MHDLOBAJGLM;
            auStack_130 = pUVar17[(int)VStack_1f8.x, (int)VStack_1f8.y].mCharObj;
            var auStack_1f0 = auStack_130;
            var uVar10 = auStack_1f0.Equals(new CharacterObj());
            if (!uVar10)
            {
                iVar16 = (iVar16) + (-(1));
            }
            else
            {
                auStack_130 = this_01[iVar16];
                POPOPJDMDDO = VStack_1f8;
                GStack_808 = auStack_130;
                this.ArrangeCharacter(GStack_808, POPOPJDMDDO);
            }
            iVar16 = (iVar16) + (1);
        }
    }

    public void ClickLeaderSlot()
    {
        CharacterObj pGVar1;
        bool bVar2;
        int iVar3;
        List<CharacterObj> this_00;
        UI_Ready_LeaderSlot this_01;
        CharacterObj GStack_1c0;

        pGVar1 = this.FNFGNLGLPEC;
        var uVar6 = pGVar1.Equals(new CharacterObj());
        if (!uVar6)
        {
            GStack_1c0 = pGVar1;
            bVar2 = this.IsInArrangedSlots(GStack_1c0);
            if (bVar2)
            {
                var auStack_280 = pGVar1;
                var auStack_100 = auStack_280;
                this.SetLeader(auStack_100);
            }
        }
        else
        {
            this_00 = this.GetArrangedChars();
            iVar3 = this_00.Count;
            if ((0) < (iVar3))
            {
                bVar2 = this.CEJDHGKAMBK;
                this.CEJDHGKAMBK = !bVar2;
                if ((bVar2) == (false))
                {
                    this.ClearSeletedChar();
                    this.SetSelectLeaderState();
                    this_01 = this.HAJCHLCHPKB;
                    bVar2 = true;
                }
                else
                {
                    this.SetNormalState();
                    this_01 = this.HAJCHLCHPKB;
                    bVar2 = false;
                }
                this_01.SetEffect(bVar2);
            }
        }
        return;
    }

    public void ClickNexus()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIManager this_01;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControlIntString("PVPDetail", "Nexus");
        if (!(bVar1))
        {
            this_01 = UIManager.Instance;
            this_01.CreateSubUI(UIManager.eSUB_UI.UI_Nexus_Setting);
            return;
        }
        this_00 = CommonMessageBox.Instance;
        pTVar2 = TableManager.Instance;
        NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
        this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void ClickThis()
    {
        this.ClearSeletedChar();
        return;
    }

    public void DoReleaseAll()
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar4;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar5;
        int uVar7;
        int uVar9;
        CharacterObj GStack_1e0;
        CharacterObj GStack_120;

        uVar7 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar7))
            {
                this.SetLeader(new());
                return;
            }
            uVar9 = 0;
            var lVar10 = uVar7;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar9))
                {
                    break;
                }
                pUVar4 = this.MHDLOBAJGLM;
                pUVar5 = pUVar4[lVar10, uVar9];
                bVar1 = pUVar5 != null;
                if (bVar1)
                {
                    pUVar4 = this.MHDLOBAJGLM;
                    GStack_120 = pUVar4[lVar10, uVar9].mCharObj;
                    if ((GStack_120.mChar_type) == (0))
                    {
                        pUVar4 = this.MHDLOBAJGLM;
                        pUVar5 = pUVar4[lVar10, uVar9];
                        GStack_120 = new();
                        GStack_1e0 = GStack_120;
                        pUVar5.SetCharacter(GStack_1e0);
                    }
                }
                uVar9 = (uVar9) + (1);
            }
            uVar7 = (uVar7) + (1);
        } while (true);
    }

    public List<BattleDeckObj> GetBattleDeckObjs()
    {
        float fVar1;
        float fVar2;
        bool bVar3;
        int iVar5;
        List<BattleDeckObj> this_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar10;
        int uVar12;
        int uVar13;
        CharacterObj GStack_5d0;
        CharacterObj GStack_450;
        CharacterObj GStack_390;
        Vector2 VStack_2d0;
        CharacterObj GStack_2c8;
        CharacterObj GStack_208;

        this_00 = new();
        uVar12 = 0;
        do
        {
            iVar5 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar5) <= (uVar12))
            {
                return this_00;
            }
            uVar13 = 0;
            var lVar14 = uVar12;
            while (true)
            {
                iVar5 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar5) <= (uVar13))
                {
                    break;
                }
                pUVar10 = this.MHDLOBAJGLM;
                GStack_208 = pUVar10[lVar14, uVar13].mCharObj;
                GStack_2c8 = GStack_208;
                bVar3 = this.IsEmptyCharObj(GStack_2c8);
                if (!(bVar3))
                {
                    pUVar10 = this.MHDLOBAJGLM;
                    GStack_208 = pUVar10[lVar14, uVar13].mCharObj;
                    iVar5 = GStack_208.mUID;
                    VStack_2d0 = new(uVar12, uVar13);
                    fVar1 = VStack_2d0.x;
                    pUVar10 = this.MHDLOBAJGLM;
                    fVar2 = VStack_2d0.y;
                    GStack_390 = pUVar10[lVar14, uVar13].mCharObj;
                    var auStack_148 = GStack_390;
                    GStack_450 = this.mLeader0;
                    var auStack_510 = GStack_450;
                    var bVar4 = auStack_148.Equals(auStack_510);
                    pUVar10 = this.MHDLOBAJGLM;
                    GStack_5d0 = pUVar10[lVar14, uVar13].mCharObj;

                    var auStack_88 = new BattleDeckObj()
                    {
                        mLocation = new(fVar1, fVar2),
                        mCharUID = iVar5,
                        mType = GStack_5d0.mChar_type,
                        mIsLeader = bVar4
                    };
                    this_00.Add(auStack_88);
                }
                uVar13 = (uVar13) + (1);
            }
            uVar12 = (uVar12) + (1);
        } while (true);
    }

    public UI_Ready_Arrangement_Slot_MyCharacter[,] InitArrangedSlots()
    {
        int iVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UI_Ready_Arrangement_Slot_MyCharacter original;
        UI_Ready_Arrangement_Slot_MyCharacter[,] this_00;
        string n;
        UI_Ready_Arrangement_Slot_MyCharacter this_01;
        Transform this_03;
        int uVar7;
        int uVar8;
        Vector3 VVar9;
        int uStack_98;
        int uStack_94;
        Vector2 VStack_90;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Setting/Background/Info_Arrange/MyCharacter_Original");
        pGVar3 = pTVar2.gameObject;
        original = pGVar3.AddComponent<UI_Ready_Arrangement_Slot_MyCharacter>();
        this_00 = new UI_Ready_Arrangement_Slot_MyCharacter[5, 5];
        uVar7 = 0;
        do
        {
            iVar1 = this_00.GetLength(0);
            if ((iVar1) <= (uVar7))
            {
                pGVar3 = original.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                return this_00;
            }
            uVar8 = 0;
            while (true)
            {
                iVar1 = this_00.GetLength(1);
                if ((iVar1) <= (uVar8))
                {
                    break;
                }
                pTVar2 = this.transform;
                uStack_94 = uVar8;
                uStack_98 = uVar7;
                n = UtilityClass.StrFormat_1("Group_Setting/Background/Info_Arrange/Slots/Slots{0}/Slot{1}", uStack_94, uStack_98);
                pTVar2 = pTVar2.Find(n);
                this_01 = UI_Ready_Arrangement_Slot_MyCharacter.Instantiate<UI_Ready_Arrangement_Slot_MyCharacter>(original);
                VStack_90 = new(uVar7, uVar8);
                this_01.Init(this, VStack_90, this.ClickArrangedSlot, null, null, string.Empty);
                this_03 = this_01.transform;
                this_03.parent = pTVar2;
                pTVar2 = this_01.transform;
                VVar9 = Vector3.zero;
                pTVar2.localPosition = VVar9;
                pTVar2 = this_01.transform;
                VVar9 = Vector3.one;
                pTVar2.localScale = VVar9;
                var lVar6 = uVar8;
                uVar8 = (uVar8) + (1);
                this_00[uVar7, lVar6] = this_01;
            }
            uVar7 = (uVar7) + (1);
        } while (true);
    }

    public bool IsInArrangedSlots(CharacterObj EANLOPNHBIE)
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar9;
        int uVar10;
        CharacterObj GStack_1e0;

        uVar9 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar9))
            {
                return false;
            }
            uVar10 = 0;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar10))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                x = pUVar8[uVar9, uVar10];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    GStack_1e0 = pUVar8[uVar9, uVar10].mCharObj;
                    var auStack_120 = GStack_1e0;
                    var auStack_2a0 = EANLOPNHBIE;
                    var uVar6 = auStack_120.Equals(auStack_2a0);
                    if (uVar6)
                    {
                        return true;
                    }
                }
                uVar10 = (uVar10) + (1);
            }
            uVar9 = (uVar9) + (1);
        } while (true);
    }

    public void SetArrangementState(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        bool bVar3;
        bool bVar4;
        int iVar5;
        int iVar6;
        List<CharacterObj> pLVar7;
        TableManager pTVar9;
        UI_Ready_Arrangement_Slot_MyCharacter.eSTATE UVar14;
        int uVar16;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar17;
        UI_Ready_Arrangement_Slot_MyCharacter this_00;
        int uVar19;
        CharacterObj GStack_598;
        CharacterObj GStack_4d8;
        CharacterTableStr GStack_418;
        CharacterObj GStack_358;
        CharacterTableStr GStack_298;
        CharacterObj GStack_1e0;

        pLVar7 = this.GetArrangedChars();
        iVar5 = pLVar7.Count;
        iVar1 = this.JJGAGLDOODN;
        GStack_1e0 = EANLOPNHBIE;
        pLVar7 = this.GetArrangedChars();
        bVar3 = this.IsOverlap(GStack_1e0, pLVar7, false);
        uVar19 = 0;
        do
        {
            iVar6 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar6) <= (uVar19))
            {
                return;
            }
            uVar16 = 0;
            while (true)
            {
                iVar6 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar6) <= (uVar16))
                {
                    break;
                }
                pUVar17 = this.MHDLOBAJGLM;
                this_00 = pUVar17[uVar19, uVar16];
                bVar4 = this_00 != null;
                if (bVar4)
                {
                    if (bVar3)
                    {
                        pTVar9 = TableManager.Instance;
                        GStack_298 = pTVar9.GetCharacterTable(EANLOPNHBIE.mID);
                        var sVar2 = GStack_298.mCharacterGroupUID;
                        GStack_358 = this_00.mCharObj;
                        var auStack_120 = GStack_358;
                        var uVar12 = auStack_120.Equals(new CharacterObj());
                        if (!uVar12)
                        {
                            pTVar9 = TableManager.Instance;
                            GStack_358 = this_00.mCharObj;
                            GStack_418 = pTVar9.GetCharacterTable(GStack_358.mID);
                            if ((sVar2) == (GStack_418.mCharacterGroupUID))
                            {
                                UVar14 = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE;
                                this_00.SetState(UVar14);
                            }
                        }
                        else
                        {
                            UVar14 = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX;
                            this_00.SetState(UVar14);
                        }
                    }
                    else
                    {
                        GStack_358 = this_00.mCharObj;
                        var auStack_120 = GStack_358;
                        var GStack_418_00 = EANLOPNHBIE;
                        var uVar12 = auStack_120.Equals(GStack_418_00);
                        if (uVar12)
                        {
                            UVar14 = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.SELECTED;
                            this_00.SetState(UVar14);
                        }
                        else
                        {
                            GStack_358 = this_00.mCharObj;
                            auStack_120 = GStack_358;
                            uVar12 = auStack_120.Equals(new CharacterObj());
                            if (!uVar12)
                            {
                                GStack_598 = EANLOPNHBIE;
                                bVar4 = this.IsInArrangedSlots(GStack_598);
                                if (!(bVar4))
                                {
                                    GStack_358 = this_00.mCharObj;
                                    if ((GStack_358.mChar_type) == EPvPCharacterType.NEXUS)
                                    {
                                        uVar16 = (uVar16) + (1);
                                        continue;
                                    }
                                }
                                UVar14 = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE;
                            }
                            else
                            {
                                if ((iVar5) != (iVar1))
                                {
                                    UVar14 = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.PLACE;
                                }
                                else
                                {
                                    GStack_4d8 = EANLOPNHBIE;
                                    bVar4 = this.IsInArrangedSlots(GStack_4d8);
                                    if (!(bVar4))
                                    {
                                        uVar16 = (uVar16) + (1);
                                        continue;
                                    }
                                    UVar14 = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.PLACE;
                                }
                            }
                            this_00.SetState(UVar14);
                        }
                    }
                }
                uVar16 = (uVar16) + (1);
            }
            uVar19 = (uVar19) + (1);
        } while (true);
    }

    public void SetData(List<BattleDeckObj> GHAIBEDAPGN)
    {
        float fVar3;
        float fVar4;
        int uVar5;
        int iVar6;
        UIManager this_00;
        UI_Ready_Mouse this_01;
        UserInfo pUVar8;
        int index;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar11;
        UI_Ready_Arrangement_Slot_MyCharacter this_02;
        UI_Ready_LeaderSlot GHPNMNPENMN;
        UILabel JJDACFGKCKA;
        CharacterObj GStack_3d0;
        CharacterObj GStack_310;
        NexusObj GStack_250;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Mouse) as UI_Ready_Mouse;
        this_01.Init(this, true);
        uVar5 = GHAIBEDAPGN.Count;
        if ((uVar5) == (0))
        {
            var auStack_160 = this.GetNexus();
            var auStack_220 = auStack_160;
            GHAIBEDAPGN.Add(auStack_220);
        }
        index = 0;
        while (true)
        {
            iVar6 = GHAIBEDAPGN.Count;
            if ((iVar6) <= (index))
            {
                this.UpdateArrangedLeader();
                this.SetCharNumber();
                this.SetNormalState();
                return;
            }
            var auStack_220_00 = GHAIBEDAPGN[index];
            fVar3 = auStack_220_00.mLocation.x;
            fVar4 = auStack_220_00.mLocation.y;
            CharacterObj auStack_220;
            if ((GHAIBEDAPGN) == (null))
            {
                break;
            }
            var auStack_160 = GHAIBEDAPGN[index];
            if ((auStack_160.mType) == EPvPCharacterType.NEXUS)
            {
                pUVar8 = UserInfo.Instance;
                var auStack_160_00 = pUVar8.mNexusObj;
                GStack_250 = auStack_160_00;
                auStack_220 = UtilityClass.ChangeToCharObj(GStack_250);
            }
            else
            {
                pUVar8 = UserInfo.Instance;
                auStack_160 = GHAIBEDAPGN[index];
                auStack_220 = pUVar8.GetCharObj(auStack_160.mCharUID);
            }
            var auStack_130 = auStack_220;
            pUVar11 = this.MHDLOBAJGLM;
            this_02 = pUVar11[(int)fVar3, (int)fVar4];
            auStack_220 = auStack_130;
            GStack_310 = auStack_220;
            this_02.SetCharacter(GStack_310);
            auStack_160 = GHAIBEDAPGN[index];
            if (auStack_160.mIsLeader != (false))
            {
                GHPNMNPENMN = this.HAJCHLCHPKB;
                JJDACFGKCKA = this.LBPNDNABHID;
                GStack_3d0 = auStack_130;
                this.SetLeaderSlot(GHPNMNPENMN, JJDACFGKCKA, GStack_3d0);
            }
            index = (index) + (1);
        }
    }

    public void SetNormalState()
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        int iVar4;
        List<CharacterObj> this_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar6;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar7;
        int uVar8;

        this_00 = this.GetArrangedChars();
        iVar3 = this_00.Count;
        iVar1 = this.JJGAGLDOODN;
        uVar7 = 0;
        do
        {
            iVar4 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar4) <= (uVar7))
            {
                this.SetCharNumber();
                this.CEJDHGKAMBK = false;
                this.HAJCHLCHPKB.SetEffect(false);
                if ((this.FKMGCHPHCGI) != (null))
                {
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                }
                this.SetChainSkillState(this.MHDLOBAJGLM, null);
                return;
            }
            uVar8 = 0;
            while (true)
            {
                iVar4 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar4) <= (uVar8))
                {
                    break;
                }
                pUVar6 = this.MHDLOBAJGLM;
                x = pUVar6[uVar7, uVar8];
                bVar2 = x != null;
                if (bVar2)
                {
                    pUVar6 = this.MHDLOBAJGLM;
                    pUVar6[uVar7, uVar8].SetState((iVar3) == (iVar1) ? UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX : UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL);
                }
                uVar8 = (uVar8) + (1);
            }
            uVar7 = (uVar7) + (1);
        } while (true);
    }

    public void UpdateArrangedLeader()
    {
        int iVar1;
        bool PFABIGAOLPM;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar7;
        UI_Ready_Arrangement_Slot_MyCharacter this_00;
        int uVar9;
        int uVar10;
        CharacterObj GStack_2a0;
        CharacterObj GStack_1e0;

        uVar9 = 0;
        do
        {
            iVar1 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar1) <= (uVar9))
            {
                return;
            }
            uVar10 = 0;
            while (true)
            {
                iVar1 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar1) <= (uVar10))
                {
                    break;
                }
                pUVar7 = this.MHDLOBAJGLM;
                this_00 = pUVar7[uVar9, uVar10];
                GStack_1e0 = this_00.mCharObj;
                var auStack_120 = GStack_1e0;
                GStack_2a0 = this.mLeader0;
                var auStack_360 = GStack_2a0;
                var uVar5 = auStack_120.Equals(auStack_360);
                if (!uVar5)
                {
                    PFABIGAOLPM = false;
                }
                else
                {
                    GStack_1e0 = this_00.mCharObj;
                    auStack_120 = GStack_1e0;
                    uVar5 = auStack_120.Equals(new CharacterObj());
                    if (uVar5)
                    {
                        PFABIGAOLPM = false;
                    }
                    else
                    {
                        GStack_1e0 = this_00.mCharObj;
                        if ((GStack_1e0.mChar_type) != (0))
                        {
                            PFABIGAOLPM = false;
                        }
                        else
                        {
                            PFABIGAOLPM = true;
                        }
                    }
                }
                this_00.SetLeader(PFABIGAOLPM);
                uVar10 = (uVar10) + (1);
            }
            uVar9 = (uVar9) + (1);
        } while (true);
    }

    public void UpdateNexus()
    {
        bool bVar1;
        int iVar2;
        UserInfo this_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar9;
        int uVar12;
        int uVar13;
        CharacterObj GStack_390;
        NexusObj GStack_2d0;
        NexusObj aGStack_2a0;
        CharacterObj GStack_1e0;

        uVar12 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar12))
            {
                return;
            }
            uVar13 = 0;
            var lVar11 = uVar12;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar13))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                pUVar9 = pUVar8[lVar11, uVar13];
                bVar1 = pUVar9 != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    GStack_1e0 = pUVar8[lVar11, uVar13].mCharObj;
                    var auStack_120 = GStack_1e0;
                    var uVar6 = auStack_120.Equals(new CharacterObj());
                    if (!uVar6)
                    {
                        pUVar8 = this.MHDLOBAJGLM;
                        GStack_1e0 = pUVar8[lVar11, uVar13].mCharObj;
                        if ((GStack_1e0.mChar_type) == EPvPCharacterType.NEXUS)
                        {
                            pUVar8 = this.MHDLOBAJGLM;
                            pUVar9 = pUVar8[lVar11, uVar13];
                            this_00 = UserInfo.Instance;
                            if ((this_00) != (null))
                            {
                                aGStack_2a0 = this_00.mNexusObj;
                                GStack_2d0 = aGStack_2a0;
                                GStack_1e0 = UtilityClass.ChangeToCharObj(GStack_2d0);
                                if ((pUVar9) != (null))
                                {
                                    GStack_390 = GStack_1e0;
                                    pUVar9.SetCharacter(GStack_390);
                                    return;
                                }
                            }
                        }
                    }
                }
                uVar13 = (uVar13) + (1);
            }
            uVar12 = (uVar12) + (1);
        } while (true);
    }

    public void ArrangeCharacter(CharacterObj AOAMHCAMHJI, Vector2 POPOPJDMDDO)
    {
        bool bVar1;
        UI_Ready_Arrangement_Slot_MyCharacter this_00;
        PvPManager this_01;
        List<BattleDeckObj> JAAGCAMDDFL;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter this_02;

        var auStack_2a0 = AOAMHCAMHJI;
        var GStack_120 = auStack_2a0;
        this_00 = this.GetArrangedSlot(GStack_120);
        pUVar8 = this.MHDLOBAJGLM;
        this_02 = pUVar8[(int)POPOPJDMDDO.x, (int)POPOPJDMDDO.y];
        bVar1 = this_00 != null;
        if (bVar1)
        {
            GStack_120 = this_02.mCharObj;
            var GStack_360 = GStack_120;
            this_00.SetCharacter(GStack_360);
        }
        else
        {
            GStack_120 = this_02.mCharObj;
            var auStack_1e0_00 = GStack_120;
            var GStack_420_00 = this.mLeader0;
            var auStack_4e0 = GStack_420_00;
            var uVar5_00 = auStack_1e0_00.Equals(auStack_4e0);
            if (uVar5_00)
            {
                var auStack_5a0 = AOAMHCAMHJI;
                GStack_120 = auStack_5a0;
                this.SetLeader(GStack_120);
            }
        }
        GStack_120 = AOAMHCAMHJI;
        var GStack_660 = GStack_120;
        this_02.SetCharacter(GStack_660);
        var GStack_420 = this.mLeader0;
        var auStack_1e0 = GStack_420;
        var uVar5 = auStack_1e0.Equals(new CharacterObj());
        if (uVar5)
        {
            var auStack_720 = AOAMHCAMHJI;
            GStack_120 = auStack_720;
            this.SetLeader(GStack_120);
        }
        this.UpdateArrangedLeader();
        this_01 = PvPManager.Instance;
        JAAGCAMDDFL = this.GetBattleDeckObjs();
        this_01.UpdateMyBattleDeck(JAAGCAMDDFL);
        return;
    }

    public void ClickArrangedSlot(UI_Ready_Arrangement_Slot_MyCharacter.eSTATE DJGCFHHJPLL, CharacterObj EANLOPNHBIE, Vector2 POPOPJDMDDO)
    {
        CharacterObj pGVar1;
        bool bVar2;
        int iVar3;
        UI_Ready_Arrangement_Slot_MyCharacter this_01;
        List<CharacterObj> pLVar4;
        UI_Ready_LeaderSlot this_02;
        CharacterObj GStack_7d0;
        CharacterObj GStack_710;
        CharacterObj GStack_590;
        CharacterObj GStack_4d0;
        CharacterObj GStack_410;
        CharacterObj GStack_350;
        CharacterObj GStack_290;
        CharacterObj GStack_1d0;
        CharacterObj GStack_110;

        switch (DJGCFHHJPLL)
        {
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL:
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX:
                pGVar1 = this.FNFGNLGLPEC;
                if ((EANLOPNHBIE.mChar_type) == EPvPCharacterType.NEXUS)
                {
                    GStack_1d0 = pGVar1;
                    bVar2 = this.IsEmptyCharObj(GStack_1d0);
                    if (bVar2)
                    {
                        this.FNFGNLGLPEC = EANLOPNHBIE;
                        pGVar1 = this.FNFGNLGLPEC;
                        GStack_290 = EANLOPNHBIE;
                        this.SetArrangementState(GStack_290);
                    }
                    else
                    {
                        this.ClearSeletedChar();
                    }
                    this_02 = this.HAJCHLCHPKB;
                    this.CEJDHGKAMBK = false;
                    bVar2 = false;
                }
                else
                {
                    GStack_350 = pGVar1;
                    pLVar4 = this.GetArrangedChars();
                    bVar2 = this.IsOverlap(GStack_350, pLVar4, false);
                    if (bVar2)
                    {
                        this.ShowOverlapPopup();
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    this.FNFGNLGLPEC = EANLOPNHBIE;
                    pGVar1 = this.FNFGNLGLPEC;
                    var uVar7 = pGVar1.Equals(new CharacterObj());
                    if (uVar7)
                    {
                        this.ClearSeletedChar();
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    GStack_410 = EANLOPNHBIE;
                    this.SetArrangementState(GStack_410);
                    this_02 = this.HAJCHLCHPKB;
                    bVar2 = true;
                }
                this_02.SetEffect(bVar2);
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.PLACE:
                GStack_4d0 = this.FNFGNLGLPEC;
                this.ArrangeCharacter(GStack_4d0, POPOPJDMDDO);
                this.ClearSeletedChar();
                Achievement.Clear(0x12);
                break;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE:
                GStack_590 = this.FNFGNLGLPEC;
                this.ArrangeCharacter(GStack_590, POPOPJDMDDO);
                this.ClearSeletedChar();
                break;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.SELECTED:
                if ((EANLOPNHBIE.mChar_type) != (0))
                {
                    this.ClearSeletedChar();
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
                var auStack_650 = EANLOPNHBIE;
                GStack_110 = auStack_650;
                this_01 = this.GetArrangedSlot(GStack_110);
                GStack_110 = new();
                GStack_710 = GStack_110;
                this_01.SetCharacter(GStack_710);
                this.ClearSeletedChar();
                pLVar4 = this.GetArrangedChars();
                iVar3 = pLVar4.Count;
                if ((0) < (iVar3))
                {
                    GStack_110 = this.mLeader0;
                    GStack_7d0 = GStack_110;
                    var uVar7 = EANLOPNHBIE.Equals(GStack_7d0);
                    if (!uVar7)
                    {
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    pLVar4 = this.GetArrangedChars();
                    pLVar4 = this.GetSortedCharObjs(pLVar4);
                    GStack_7d0 = pLVar4[0];
                    var auStack_890 = GStack_7d0;
                    GStack_110 = auStack_890;
                    this.SetLeader(GStack_110);
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
                this.SetLeader(new());
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.WAIT_LEADER:
                var auStack_950 = EANLOPNHBIE;
                GStack_110 = auStack_950;
                this.SetLeader(GStack_110);
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
            default:
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
        }
        SoundHelper.Play("se_ui_dungeon 02_install", 0.0f);
        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
        return;
    }

    public List<CharacterObj> GetArrangedChars()
    {
        bool bVar1;
        int iVar2;
        List<CharacterObj> this_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar10;
        int uVar11;
        CharacterObj GStack_2a0;
        CharacterObj GStack_120;

        this_00 = new();
        uVar10 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar10))
            {
                return this_00;
            }
            uVar11 = 0;
            var lVar12 = uVar10;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar11))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                x = pUVar8[lVar12, uVar11];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    GStack_120 = pUVar8[lVar12, uVar11].mCharObj;
                    var auStack_1e0 = GStack_120;
                    var uVar6 = auStack_1e0.Equals(new CharacterObj());
                    if (!uVar6)
                    {
                        pUVar8 = this.MHDLOBAJGLM;
                        GStack_120 = pUVar8[lVar12, uVar11].mCharObj;
                        if ((GStack_120.mChar_type) == (0))
                        {
                            pUVar8 = this.MHDLOBAJGLM;
                            GStack_2a0 = pUVar8[lVar12, uVar11].mCharObj;
                            GStack_120 = GStack_2a0;
                            this_00.Add(GStack_120);
                        }
                    }
                }
                uVar11 = (uVar11) + (1);
            }
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public BattleDeckObj GetNexus()
    {
        UserInfo this_00;
        Vector2 VStack_58;
        NexusObj GStack_50;

        this_00 = UserInfo.Instance;
        GStack_50 = this_00.mNexusObj;
        VStack_58 = new(2.0f, 0.0f);
        return new()
        {
            mIsLeader = false,
            mType = EPvPCharacterType.NEXUS,
            mCharUID = GStack_50.mUid,
            mLocation = VStack_58
        };
    }

    public bool IsEmptyCharObj(CharacterObj EANLOPNHBIE)
    {
        var bVar1 = EANLOPNHBIE.Equals(new CharacterObj());
        return bVar1;
    }

    public void SetCharNumber()
    {
        bool bVar1;
        int iVar2;
        string LNENGBAHBKI;
        UILabel this_01;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar4;
        int iVar5;
        int uVar6;
        int uVar7;
        CharacterObj GStack_1e0;
        CharacterObj GStack_120;
        int iStack_54;

        uVar6 = 0;
        iVar5 = 0;
        iStack_54 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar6))
            {
                this_01 = this.AKNELOCFLFC;
                iStack_54 = (iVar5) + (-(1));
                LNENGBAHBKI = Inlined.FUN_024e61d4(iStack_54);
                this_01.text = LNENGBAHBKI;
                return;
            }
            uVar7 = 0;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar7))
                {
                    break;
                }
                pUVar4 = this.MHDLOBAJGLM;
                GStack_120 = pUVar4[uVar6, uVar7].mCharObj;
                GStack_1e0 = GStack_120;
                bVar1 = this.IsEmptyCharObj(GStack_1e0);
                iVar5 = (iVar5) + (!bVar1 ? 1 : 0);
                uVar7 = (uVar7) + (1);
            }
            uVar6 = (uVar6) + (1);
        } while (true);
    }

    public void SetSelectLeaderState()
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar4;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar5;
        int uVar6;
        CharacterObj GStack_120;

        uVar5 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar5))
            {
                return;
            }
            uVar6 = 0;
            var lVar7 = uVar5;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar6))
                {
                    break;
                }
                pUVar4 = this.MHDLOBAJGLM;
                x = pUVar4[lVar7, uVar6];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar4 = this.MHDLOBAJGLM;
                    GStack_120 = pUVar4[lVar7, uVar6].mCharObj;
                    if ((GStack_120.mChar_type) == (0))
                    {
                        pUVar4 = this.MHDLOBAJGLM;
                        pUVar4[lVar7, uVar6].SetState(UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.WAIT_LEADER);
                    }
                }
                uVar6 = (uVar6) + (1);
            }
            uVar5 = (uVar5) + (1);
        } while (true);
    }
}