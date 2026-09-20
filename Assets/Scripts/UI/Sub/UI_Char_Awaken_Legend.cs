using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Awaken_Legend : BaseSubUI
{
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private UISprite HEKPEDKFAFI;
    private UISprite PGOJJPHFMNI;
    private UILabel PMMGHCAMOFN;
    private UILabel KHHIHBKEFNE;
    private GameObject[] FLEBOGLGJOF;
    private GameObject[] NAMNOFNBBDD;
    private Material GGNOOIAMCLA;
    private Material NLPOBBCNCJI;
    private Material BDOCCMGLEFP;
    private GameObject DNFLBBJKEIA;
    private GameObject GPCMLNIMOJG;

    public enum eSTATE
    {
        NOT_ENOUGH_GRADE = 0,
        NOT_ENOUGH_MATERIAL = 1,
        NOT_ENOUGH_SOUL_STONE = 2,
        ENOUGH = 3
    }

    public struct Material
    {
        public UISprite mSpIcon;
        public UILabel mLbNeedNum;
        public UILabel mLbCurNum_enough;
        public UILabel mLbCurNum_notEnough;
        public UILabel mLbName;
        public Transform mTrPos;
    }

    public override void Awake()
    {
        int uVar1;
        Transform pTVar2;
        UISprite pUVar3;
        GameObject pGVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        UIButton pUVar11;
        List<EventDelegate> pLVar14;
        GameObject[] pGVar15;
        int uVar16;
        
        base.Awake();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Awaken/Slot/Common_CharacterInfo/Portrait");
        pUVar3 = pTVar2.GetComponent<UISprite>();
        this.HEKPEDKFAFI = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Awaken/Slot_Awaken/Common_CharacterInfo/Portrait");
        pUVar3 = pTVar2.GetComponent<UISprite>();
        this.PGOJJPHFMNI = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Awaken/Slot/Frame_Legend");
        pGVar4 = pTVar2.gameObject;
        this.GPCMLNIMOJG = pGVar4;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Awaken/Label_Description");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        this.KHHIHBKEFNE = pUVar5;
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("guardianmanage_0235");
        pUVar5.text = pSVar7;
        uVar16 = 0;
        do
        {
            pGVar15 = this.FLEBOGLGJOF;
            pTVar2 = this.transform;
            pSVar7 = UtilityClass.StrFormat("Group_Awaken/Slot/Common_CharacterInfo/GradeGroup/Grade{0}", uVar16);
            pTVar2 = pTVar2.Find(pSVar7);
            pGVar4 = pTVar2.gameObject;
            pGVar15[uVar16] = pGVar4;
            pGVar15 = this.NAMNOFNBBDD;
            pTVar2 = this.transform;
            pSVar7 = UtilityClass.StrFormat("Group_Awaken/Slot_Awaken/Common_CharacterInfo/GradeGroup/Grade{0}", uVar16);
            pTVar2 = pTVar2.Find(pSVar7);
            pGVar4 = pTVar2.gameObject;
            uVar1 = (uVar16) + (1);
            pGVar15[uVar16] = pGVar4;
            uVar16 = uVar1;
        } while ((uVar1) != (6));
        this.InitMats();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Cost/Label_Cost");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        this.PMMGHCAMOFN = pUVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Cost/Btn_Evolution");
        pUVar11 = pTVar2.GetComponent<UIButton>();
        pLVar14 = pUVar11.onClick;
        EventDelegate.Set(pLVar14, this.ClickAwaken);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Cost/Btn_Evolution/Label_Evolution");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        if ((pTVar6) != (null))
        {
            pSVar7 = pTVar6.GetDescription("guardianmanage_0142");
            pUVar5.text = pSVar7;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_Cost/Btn_Evolution/Dimd");
            pGVar4 = pTVar2.gameObject;
            this.DNFLBBJKEIA = pGVar4;
            pTVar2 = this.transform;
            if ((pTVar2) != (null))
            {
                pTVar2 = pTVar2.Find("Btn_guide");
                pUVar11 = pTVar2.GetComponent<UIButton>();
                if ((pUVar11) != (null))
                {
                    pLVar14 = pUVar11.onClick;
                    EventDelegate.Set(pLVar14, () =>
                    {
                        UIManager this_00;
                        UI_Settings_Help this_01;

                        this_00 = UIManager.Instance;
                        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
                        this_01.Init(0x271c8, false, null);
                        return;
                    });
                    return;
                }
            }
        }
    }

    public UI_Char_Awaken_Legend()
    {
        GameObject[] pGVar1;

        pGVar1 = new GameObject[6];
        this.FLEBOGLGJOF = pGVar1;
        pGVar1 = new GameObject[6];
        this.NAMNOFNBBDD = pGVar1;
        return;
    }

    public void ClickAwaken()
    {
        bool bVar1;
        UI_Char_Awaken_Legend.eSTATE UVar2;
        TableManager pTVar3;
        CommonMessageBox pCVar4;
        string pSVar5;
        string ppSVar6;

        pTVar3 = TableManager.Instance;
        bVar1 = pTVar3.IsBlockedFunctionControl("CharAwakenLegend");
        if (bVar1)
        {
            pCVar4 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            pSVar5 = pTVar3.GetDescription("common_msg0052");
        }
        else
        {
            UVar2 = this.GetState();
            switch (UVar2)
            {
                case eSTATE.NOT_ENOUGH_GRADE:
                    pTVar3 = TableManager.Instance;
                    ppSVar6 = "guardianmanage_0060";
                    break;
                case eSTATE.NOT_ENOUGH_MATERIAL:
                    pTVar3 = TableManager.Instance;
                    ppSVar6 = "guardianmanage_0291";
                    break;
                case eSTATE.NOT_ENOUGH_SOUL_STONE:
                    pTVar3 = TableManager.Instance;
                    ppSVar6 = "guardianmanage_0293";
                    break;
                case eSTATE.ENOUGH:
                    pTVar3 = TableManager.Instance;
                    pSVar5 = pTVar3.GetDescription("guardianmanage_0062");
                    pCVar4 = CommonMessageBox.Instance;
                    pCVar4.ShowYesNo(pSVar5, string.Empty, string.Empty, (HPKAGJKGDMC) =>
                    {
                        int LHKPECKFEBM;
                        NetworkManager this_00;
                        HttpData_SetCharAwaken BMNGCPCMGPJ;

                        if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
                        {
                            return;
                        }
                        this_00 = NetworkManager.Instance;
                        LHKPECKFEBM = this.FHKHNNOKAMK.mUID;
                        BMNGCPCMGPJ = new(LHKPECKFEBM);
                        this_00.SendPacket<HttpData_SetCharAwaken>(BMNGCPCMGPJ, this.ReceiveAwaken, true);
                        return;
                    });
                    return;
                default:
                    return;
            }
            pSVar5 = pTVar3.GetDescription(ppSVar6);
            pCVar4 = CommonMessageBox.Instance;
        }
        pCVar4.ShowOk(pSVar5, string.Empty, string.Empty, null);
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        TableManager pTVar2;
        GameObject BGPFPBHEKJL;
        UISprite pUVar3;
        CharRscTableStr GStack_430;
        CharRscTableStr GStack_3a8;
        CharacterTableStr GStack_320;
        CharacterTableStr GStack_268;
        CharacterTableStr GStack_1b0;
        CharacterTableStr GStack_f8;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        pTVar2 = TableManager.Instance;
        GStack_268 = pTVar2.GetCharacterTable(EANLOPNHBIE.mID);
        GStack_f8 = GStack_268;
        GStack_320 = GStack_268;
        GStack_1b0 = this.GetAwakenTable(GStack_320);
        BGPFPBHEKJL = this.GPCMLNIMOJG;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (GStack_f8.mLegendType) != (0));
        pTVar2 = TableManager.Instance;
        iVar1 = Inlined.FUN_01a25718(GStack_f8);
        GStack_3a8 = pTVar2.GetCharResourceTable(iVar1);
        pUVar3 = this.HEKPEDKFAFI;
        UIUtilityClass.SetSprite(GStack_3a8.mPortraitSprite, pUVar3);
        pTVar2 = TableManager.Instance;
        iVar1 = Inlined.FUN_01a25718(GStack_1b0);
        GStack_430 = pTVar2.GetCharResourceTable(iVar1);
        pUVar3 = this.PGOJJPHFMNI;
        UIUtilityClass.SetSprite(GStack_430.mPortraitSprite, pUVar3);
        if ((GStack_f8.mMaterial_type) == EMATERIAL_TYPE.ENCHANT)
        {
            this.SetMaterial_AwakenFlora();
        }
        else
        {
            this.SetMaterial();
        }
        this.SetPrice();
        this.SetButtonDimmed();
        return;
    }

    public void InitMats()
    {
        Transform pTVar1;
        UISprite pUVar2;
        UILabel pUVar3;
        UIEventTrigger pUVar4;
        List<EventDelegate> pLVar7;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot1/Item");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.GGNOOIAMCLA.mSpIcon = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot1/Label_data");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbNeedNum = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot1/Label_data/Label_data2");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbCurNum_enough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot1/Label_data/Label_data3");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbCurNum_notEnough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot1/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.GGNOOIAMCLA.mLbName = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot1/Tooltip_Position");
        this.GGNOOIAMCLA.mTrPos = pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot1");
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        pLVar7 = pUVar4.onPress;
        EventDelegate.Set(pLVar7, () =>
        {
            TableManager pTVar1;
            Transform OHJPMCMDAFE;
            ItemTableStr GStack_228;
            ItemTableStr GStack_1d8;
            CharGradeTable GStack_188;
            CharacterTableStr GStack_108;

            pTVar1 = TableManager.Instance;
            GStack_108 = pTVar1.GetCharacterTable(this.FHKHNNOKAMK.mID);
            pTVar1 = TableManager.Instance;
            GStack_188 = pTVar1.GetCharGradeTable(GStack_108.mBorn_grade, GStack_108.mGrade, GStack_108.mAttackRangeTableID, GStack_108.mLegendType);
            pTVar1 = TableManager.Instance;
            GStack_1d8 = pTVar1.GetItemInfo(GStack_188.mAwk_material_1_id);
            OHJPMCMDAFE = this.GGNOOIAMCLA.mTrPos;
            GStack_228 = GStack_1d8;
            this.ShowTooltip(OHJPMCMDAFE, GStack_228);
            return;
        });
        pLVar7 = pUVar4.onRelease;
        EventDelegate.Set(pLVar7, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Item");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.NLPOBBCNCJI.mSpIcon = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Label_data");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.NLPOBBCNCJI.mLbNeedNum = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Label_data/Label_data2");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.NLPOBBCNCJI.mLbCurNum_enough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Label_data/Label_data3");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.NLPOBBCNCJI.mLbCurNum_notEnough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.NLPOBBCNCJI.mLbName = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2/Tooltip_Position");
        this.NLPOBBCNCJI.mTrPos = pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot2");
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        pLVar7 = pUVar4.onPress;
        EventDelegate.Set(pLVar7, () =>
        {
            TableManager pTVar1;
            Transform OHJPMCMDAFE;
            ItemTableStr GStack_228;
            ItemTableStr GStack_1d8;
            CharGradeTable GStack_188;
            CharacterTableStr GStack_108;

            pTVar1 = TableManager.Instance;
            GStack_108 = pTVar1.GetCharacterTable(this.FHKHNNOKAMK.mID);
            pTVar1 = TableManager.Instance;
            GStack_188 = pTVar1.GetCharGradeTable(GStack_108.mBorn_grade, GStack_108.mGrade, GStack_108.mAttackRangeTableID, GStack_108.mLegendType);
            pTVar1 = TableManager.Instance;
            GStack_1d8 = pTVar1.GetItemInfo(GStack_188.mAwk_material_2_id);
            OHJPMCMDAFE = this.NLPOBBCNCJI.mTrPos;
            GStack_228 = GStack_1d8;
            this.ShowTooltip(OHJPMCMDAFE, GStack_228);
            return;
        });
        pLVar7 = pUVar4.onRelease;
        EventDelegate.Set(pLVar7, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot3/Item");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.BDOCCMGLEFP.mSpIcon = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot3/Label_data");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.BDOCCMGLEFP.mLbNeedNum = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot3/Label_data/Label_data2");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.BDOCCMGLEFP.mLbCurNum_enough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot3/Label_data/Label_data3");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.BDOCCMGLEFP.mLbCurNum_notEnough = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot3/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.BDOCCMGLEFP.mLbName = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot3/Tooltip_Position");
        this.BDOCCMGLEFP.mTrPos = pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_material/Slot3");
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        if ((pUVar4) != (null))
        {
            pLVar7 = pUVar4.onPress;
            EventDelegate.Set(pLVar7, () =>
            {
                TableManager pTVar1;
                Transform OHJPMCMDAFE;
                ItemTableStr GStack_228;
                ItemTableStr GStack_1d8;
                CharGradeTable GStack_188;
                CharacterTableStr GStack_108;

                pTVar1 = TableManager.Instance;
                GStack_108 = pTVar1.GetCharacterTable(this.FHKHNNOKAMK.mID);
                pTVar1 = TableManager.Instance;
                GStack_188 = pTVar1.GetCharGradeTable(GStack_108.mBorn_grade, GStack_108.mGrade, GStack_108.mAttackRangeTableID, GStack_108.mLegendType);
                pTVar1 = TableManager.Instance;
                GStack_1d8 = pTVar1.GetItemInfo(GStack_188.mAwk_material_3_id);
                OHJPMCMDAFE = this.BDOCCMGLEFP.mTrPos;
                GStack_228 = GStack_1d8;
                this.ShowTooltip(OHJPMCMDAFE, GStack_228);
                return;
            });
            pLVar7 = pUVar4.onRelease;
            EventDelegate.Set(pLVar7, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location);
                return;
            });
            return;
        }
    }

    public CharacterTableStr GetAwakenTable(CharacterTableStr HPFPEOIINDC)
    {
        bool bVar2;
        TableManager this_00;
        int KLNBJIGCNCJ;

        KLNBJIGCNCJ = HPFPEOIINDC.mCharacterTableID_Upgrade;
        while (true)
        {
            this_00 = TableManager.Instance;
            if ((this_00) == (null))
            {
                break;
            }
            var local_1d8 = this_00.GetCharacterTable(KLNBJIGCNCJ);
            KLNBJIGCNCJ = local_1d8.mCharacterTableID_Upgrade;
            bVar2 = local_1d8.mIsAwaken;
            if ((bVar2) != (false))
            {
                return local_1d8;
            }
        }

        return new();
    }

    public eSTATE GetState()
    {
        bool bVar1;
        int iVar2;
        TableManager pTVar3;
        UserInfo pUVar4;
        ItemObj GVar5;
        CharGradeTable GStack_198;
        CharacterTableStr local_118;

        pTVar3 = TableManager.Instance;
        local_118 = pTVar3.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar3 = TableManager.Instance;
        GStack_198 = pTVar3.GetCharGradeTable(local_118.mBorn_grade, local_118.mGrade, local_118.mAttackRangeTableID, local_118.mLegendType);
        if (((local_118.mGrade) != (6)) && ((local_118.mMaterial_type) != EMATERIAL_TYPE.ENCHANT))
        {
            return eSTATE.NOT_ENOUGH_GRADE;
        }
        iVar2 = this.GetPrice();
        bVar1 = UIUtilityClass.IsEnoughGoods(EGAME_GOODS_TYPE.SOUL_STONE, iVar2);
        if (!(bVar1))
        {
            return eSTATE.NOT_ENOUGH_SOUL_STONE;
        }
        pTVar3 = TableManager.Instance;
        var local_118_00 = pTVar3.GetItemInfo(GStack_198.mAwk_material_1_id);
        iVar2 = local_118_00.mTableID;
        pUVar4 = UserInfo.Instance;
        GVar5 = pUVar4.GetItemObj(iVar2);
        if ((GStack_198.mAwk_material_1_count) <= (GVar5.mCount))
        {
            if ((local_118.mMaterial_type) == EMATERIAL_TYPE.ENCHANT)
            {
                return eSTATE.ENOUGH;
            }
            pTVar3 = TableManager.Instance;
            local_118_00 = pTVar3.GetItemInfo(GStack_198.mAwk_material_2_id);
            iVar2 = local_118_00.mTableID;
            pUVar4 = UserInfo.Instance;
            GVar5 = pUVar4.GetItemObj(iVar2);
            if ((GStack_198.mAwk_material_2_count) <= (GVar5.mCount))
            {
                pTVar3 = TableManager.Instance;
                local_118_00 = pTVar3.GetItemInfo(GStack_198.mAwk_material_3_id);
                pUVar4 = UserInfo.Instance;
                GVar5 = pUVar4.GetItemObj(local_118_00.mTableID);
                if ((GStack_198.mAwk_material_3_count) <= (GVar5.mCount))
                {
                    return eSTATE.ENOUGH;
                }
            }
        }
        return eSTATE.NOT_ENOUGH_MATERIAL;
    }

    public void SetButtonDimmed()
    {
        UI_Char_Awaken_Legend.eSTATE UVar1;
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.DNFLBBJKEIA;
        UVar1 = this.GetState();
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (UVar1) == (UI_Char_Awaken_Legend.eSTATE.NOT_ENOUGH_GRADE));
        return;
    }

    public void SetMaterial_AwakenFlora()
    {
        UIManager pUVar1;
        TableManager pTVar2;
        string pSVar3;
        UserInfo this_00;
        ItemObj GVar4;
        GameObject pGVar5;
        Transform pTVar6;
        GameObject[] pGVar8;
        UILabel pUVar9;
        int lVar10;
        int uVar11;
        ItemTableStr local_1f8;
        int local_1a4;
        CharGradeTable GStack_1a0;
        CharacterTableStr GStack_120;
        int local_64;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Enchant);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Evolution);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Evolution_Complete);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Complete);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Legend);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Trans_Complete);
        pTVar2 = TableManager.Instance;
        GStack_120 = pTVar2.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar2 = TableManager.Instance;
        GStack_1a0 = pTVar2.GetCharGradeTable(GStack_120.mBorn_grade, GStack_120.mGrade, GStack_120.mAttackRangeTableID, GStack_120.mLegendType);
        pUVar9 = this.GGNOOIAMCLA.mLbNeedNum;
        local_1a4 = GStack_1a0.mAwk_material_1_count;
        pSVar3 = UtilityClass.StrFormat("/{0}", local_1a4);
        pUVar9.text = pSVar3;
        pTVar2 = TableManager.Instance;
        local_1f8 = pTVar2.GetItemInfo(GStack_1a0.mAwk_material_1_id);
        pUVar9 = this.GGNOOIAMCLA.mLbName;
        pTVar2 = TableManager.Instance;
        pSVar3 = UtilityClass.StrFormat("{0}_enter", local_1f8.mNameDescriptionIDStr);
        pSVar3 = pTVar2.GetDescription(pSVar3);
        pUVar9.text = pSVar3;
        this_00 = UserInfo.Instance;
        GVar4 = this_00.GetItemObj(local_1f8.mTableID);
        local_64 = GVar4.mCount;
        pUVar9 = this.GGNOOIAMCLA.mLbCurNum_enough;
        pSVar3 = Inlined.FUN_024e61d4(local_64);
        pUVar9.text = pSVar3;
        pUVar9 = this.GGNOOIAMCLA.mLbCurNum_notEnough;
        pSVar3 = Inlined.FUN_024e61d4(local_64);
        pUVar9.text = pSVar3;
        pUVar9 = this.GGNOOIAMCLA.mLbCurNum_enough;
        pGVar5 = pUVar9.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, (GStack_1a0.mAwk_material_1_count) <= (local_64));
        pUVar9 = this.GGNOOIAMCLA.mLbCurNum_notEnough;
        pGVar5 = pUVar9.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, (local_64) < (GStack_1a0.mAwk_material_1_count));
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Group_material/Slot2");
        pGVar5 = pTVar6.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, false);
        pTVar6 = this.transform;
        pTVar6 = pTVar6.Find("Group_material/Plus");
        pGVar5 = pTVar6.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, false);
        pUVar9 = this.KHHIHBKEFNE;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("guardianmanage_0235_f");
        pUVar9.text = pSVar3;
        lVar10 = 4;
        do
        {
            pGVar8 = this.FLEBOGLGJOF;
            uVar11 = (lVar10) - (4);
            pGVar5 = pGVar8[(lVar10) + (-(4))];
            UtilityClass.SetActiveSafe(pGVar5, (uVar11) < (GStack_120.mGrade));
            pGVar8 = this.NAMNOFNBBDD;
            UtilityClass.SetActiveSafe(pGVar8[(lVar10) + (-(4))], (uVar11) < (GStack_120.mGrade));
            lVar10 = (lVar10) + (1);
        } while ((lVar10) != (10));
        return;
    }

    public void SetMaterial()
    {
        ELEGEND_CHAR_TYPE FAPCMDDKEON;
        TableManager pTVar1;
        string pSVar3;
        UserInfo pUVar4;
        ItemObj GVar5;
        GameObject pGVar6;
        Transform pTVar7;
        long lVar9;
        GameObject[] pGVar10;
        UILabel pUVar11;
        UISprite pUVar12;
        CommonRscStr GStack_278;
        ItemTableStr local_258;
        int local_204;
        ItemTableStr local_200;

        pTVar1 = TableManager.Instance;
        var local_128 = pTVar1.GetCharacterTable(this.FHKHNNOKAMK.mID);
        FAPCMDDKEON = local_128.mLegendType;
        pTVar1 = TableManager.Instance;
        var auStack_1a8 = pTVar1.GetCharGradeTable(local_128.mBorn_grade, local_128.mGrade, local_128.mAttackRangeTableID, FAPCMDDKEON);
        pUVar11 = this.GGNOOIAMCLA.mLbNeedNum;
        var local_1ac = auStack_1a8.mAwk_material_1_count;
        pSVar3 = UtilityClass.StrFormat("/{0}", local_1ac);
        pUVar11.text = pSVar3;
        pTVar1 = TableManager.Instance;
        local_200 = pTVar1.GetItemInfo(auStack_1a8.mAwk_material_1_id);
        pUVar11 = this.GGNOOIAMCLA.mLbName;
        pTVar1 = TableManager.Instance;
        pSVar3 = UtilityClass.StrFormat("{0}_enter", local_200.mNameDescriptionIDStr);
        pSVar3 = pTVar1.GetDescription(pSVar3);
        pUVar11.text = pSVar3;
        pUVar4 = UserInfo.Instance;
        GVar5 = pUVar4.GetItemObj(local_200.mTableID);
        pUVar11 = this.GGNOOIAMCLA.mLbCurNum_enough;
        var local_68_4 = GVar5.mCount;
        pSVar3 = Inlined.FUN_024e61d4(local_68_4);
        pUVar11.text = pSVar3;
        pUVar11 = this.GGNOOIAMCLA.mLbCurNum_notEnough;
        pSVar3 = Inlined.FUN_024e61d4(local_68_4);
        pUVar11.text = pSVar3;
        pUVar11 = this.GGNOOIAMCLA.mLbCurNum_enough;
        pGVar6 = pUVar11.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, (auStack_1a8.mAwk_material_1_count) <= (local_68_4));
        pUVar11 = this.GGNOOIAMCLA.mLbCurNum_notEnough;
        pGVar6 = pUVar11.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, (local_68_4) < (auStack_1a8.mAwk_material_1_count));
        pUVar11 = this.NLPOBBCNCJI.mLbNeedNum;
        local_204 = auStack_1a8.mAwk_material_2_count;
        pSVar3 = UtilityClass.StrFormat("/{0}", local_204);
        pUVar11.text = pSVar3;
        pTVar1 = TableManager.Instance;
        local_258 = pTVar1.GetItemInfo(auStack_1a8.mAwk_material_2_id);
        pUVar11 = this.NLPOBBCNCJI.mLbName;
        pTVar1 = TableManager.Instance;
        pSVar3 = UtilityClass.StrFormat("{0}_enter", local_258.mNameDescriptionIDStr);
        pSVar3 = pTVar1.GetDescription(pSVar3);
        pUVar11.text = pSVar3;
        pUVar12 = this.NLPOBBCNCJI.mSpIcon;
        pTVar1 = TableManager.Instance;
        GStack_278 = pTVar1.GetCommonRscInfo(local_258.mCommonRscTableId);
        pUVar12.spriteName = GStack_278.mRsc1_Sprite;
        pUVar4 = UserInfo.Instance;
        GVar5 = pUVar4.GetItemObj(local_258.mTableID);
        var local_68 = GVar5.mCount;
        pUVar11 = this.NLPOBBCNCJI.mLbCurNum_enough;
        pSVar3 = Inlined.FUN_024e61d4(local_68);
        pUVar11.text = pSVar3;
        pUVar11 = this.NLPOBBCNCJI.mLbCurNum_notEnough;
        pSVar3 = Inlined.FUN_024e61d4(local_68);
        pUVar11.text = pSVar3;
        pUVar11 = this.NLPOBBCNCJI.mLbCurNum_enough;
        pGVar6 = pUVar11.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, (auStack_1a8.mAwk_material_2_count) <= (local_68));
        pUVar11 = this.NLPOBBCNCJI.mLbCurNum_notEnough;
        pGVar6 = pUVar11.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, (local_68) < (auStack_1a8.mAwk_material_2_count));
        pTVar7 = this.transform;
        pTVar7 = pTVar7.Find("Group_material/Slot2");
        pGVar6 = pTVar7.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, true);
        pTVar7 = this.transform;
        pTVar7 = pTVar7.Find("Group_material/Plus");
        pGVar6 = pTVar7.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, true);
        pUVar11 = this.KHHIHBKEFNE;
        pTVar1 = TableManager.Instance;
        pSVar3 = pTVar1.GetDescription("guardianmanage_0235");
        pUVar11.text = pSVar3;
        lVar9 = 4;
        do
        {
            pGVar10 = this.FLEBOGLGJOF;
            pGVar6 = pGVar10[(lVar9) + (-(4))];
            UtilityClass.SetActiveSafe(pGVar6, true);
            pGVar10 = this.NAMNOFNBBDD;
            UtilityClass.SetActiveSafe(pGVar10[(lVar9) + (-(4))], true);
            lVar9 = (lVar9) + (1);
        } while ((lVar9) != (10));
        pUVar11 = this.BDOCCMGLEFP.mLbNeedNum;
        pSVar3 = UtilityClass.StrFormat("/{0}", auStack_1a8.mAwk_material_3_count);
        pUVar11.text = pSVar3;
        pTVar1 = TableManager.Instance;
        var local_128_00 = pTVar1.GetItemInfo(auStack_1a8.mAwk_material_3_id);
        pUVar11 = this.BDOCCMGLEFP.mLbName;
        pTVar1 = TableManager.Instance;
        pSVar3 = UtilityClass.StrFormat("{0}_enter", local_128_00.mNameDescriptionIDStr);
        pSVar3 = pTVar1.GetDescription(pSVar3);
        pUVar11.text = pSVar3;
        pUVar12 = this.BDOCCMGLEFP.mSpIcon;
        pTVar1 = TableManager.Instance;
        var auStack_1a8_00 = pTVar1.GetCommonRscInfo(local_128_00.mCommonRscTableId);
        pUVar12.spriteName = auStack_1a8_00.mRsc1_Sprite;
        pUVar4 = UserInfo.Instance;
        GVar5 = pUVar4.GetItemObj(local_128.mTranscendence);
        var local_6c = GVar5.mCount;
        pUVar11 = this.BDOCCMGLEFP.mLbCurNum_enough;
        pSVar3 = Inlined.FUN_024e61d4(local_6c);
        pUVar11.text = pSVar3;
        pUVar11 = this.BDOCCMGLEFP.mLbCurNum_notEnough;
        pSVar3 = Inlined.FUN_024e61d4(local_6c);
        pUVar11.text = pSVar3;
        pUVar11 = this.BDOCCMGLEFP.mLbCurNum_enough;
        pGVar6 = pUVar11.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, (auStack_1a8.mAwk_material_3_count) <= (local_6c));
        pUVar11 = this.BDOCCMGLEFP.mLbCurNum_notEnough;
        pGVar6 = pUVar11.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, (local_6c) < (auStack_1a8.mAwk_material_3_count));
        return;
    }

    public void SetPrice()
    {
        int iVar2;
        int iVar3;
        UserInfo pUVar4;
        string LNENGBAHBKI;
        string ppSVar5;
        UILabel this_00;
        int local_38;
        int local_34;

        iVar2 = this.GetPrice();
        pUVar4 = UserInfo.Instance;
        iVar3 = pUVar4.GetGoodsCount(EGAME_GOODS_TYPE.SOUL_STONE);
        this_00 = this.PMMGHCAMOFN;
        local_38 = iVar2;
        if ((iVar3) < (iVar2))
        {
            pUVar4 = UserInfo.Instance;
            local_34 = pUVar4.GetGoodsCount(EGAME_GOODS_TYPE.SOUL_STONE);
            ppSVar5 = "[FF2D50FF]{0}[-]/{1}";
        }
        else
        {
            pUVar4 = UserInfo.Instance;
            local_34 = pUVar4.GetGoodsCount(EGAME_GOODS_TYPE.SOUL_STONE);
            ppSVar5 = "[9FF21EFF]{0}[-]/{1}";
        }
        LNENGBAHBKI = UtilityClass.StrFormat_1(ppSVar5, local_34, local_38);
        this_00.text = LNENGBAHBKI;
        return;
    }

    public int GetPrice()
    {
        TableManager pTVar1;
        CharGradeTable GStack_178;
        CharacterTableStr GStack_f8;

        pTVar1 = TableManager.Instance;
        GStack_f8 = pTVar1.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar1 = TableManager.Instance;
        GStack_178 = pTVar1.GetCharGradeTable(GStack_f8.mBorn_grade, GStack_f8.mGrade, GStack_f8.mAttackRangeTableID, GStack_f8.mLegendType);
        return GStack_178.mLegend_awk_soul_price;
    }

    public void ReceiveAwaken(Dictionary<string, object> LEKKKKHNMBI)
    {
        int iVar1;
        int JCCKOJJLIHL;
        bool bVar3;
        TableManager pTVar4;
        UserInfo pUVar5;
        ItemObj GVar6;
        Dictionary<string, object> pDVar7;
        UIManager this_00;
        UI_Char this_01;
        CharacterObj GStack_3b8;
        CharGradeTable GStack_2f8;
        ELEGEND_CHAR_TYPE GStack_21c;
        ItemTableStr GStack_170;

        pTVar4 = TableManager.Instance;
        var auStack_238 = pTVar4.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar4 = TableManager.Instance;
        GStack_2f8 = pTVar4.GetCharGradeTable(auStack_238.mBorn_grade, auStack_238.mGrade, auStack_238.mAttackRangeTableID, auStack_238.mLegendType);
        pTVar4 = TableManager.Instance;
        GStack_170 = pTVar4.GetItemInfo(GStack_2f8.mAwk_material_1_id);
        pUVar5 = UserInfo.Instance;
        GVar6 = pUVar5.GetItemObj(GStack_170.mTableID);
        pUVar5 = UserInfo.Instance;
        GVar6.mCount = GVar6.mCount - GStack_2f8.mAwk_material_1_count;
        pUVar5.UpdateItem(GVar6);
        if ((GStack_2f8.mAwk_material_2_id) != (0))
        {
            pTVar4 = TableManager.Instance;
            var auStack_238_00 = pTVar4.GetItemInfo(GStack_2f8.mAwk_material_2_id);
            JCCKOJJLIHL = auStack_238_00.mTableID;
            pUVar5 = UserInfo.Instance;
            GVar6 = pUVar5.GetItemObj(JCCKOJJLIHL);
            pUVar5 = UserInfo.Instance;
            GVar6.mCount = GVar6.mCount - GStack_2f8.mAwk_material_2_count;
            pUVar5.UpdateItem(GVar6);
        }
        if ((GStack_2f8.mAwk_material_3_id) != (0))
        {
            pTVar4 = TableManager.Instance;
            var auStack_238_00 = pTVar4.GetItemInfo(GStack_2f8.mAwk_material_3_id);
            pUVar5 = UserInfo.Instance;
            GVar6 = pUVar5.GetItemObj(auStack_238_00.mTableID);
            pUVar5 = UserInfo.Instance;
            GVar6.mCount = GVar6.mCount - GStack_2f8.mAwk_material_3_count;
            pUVar5.UpdateItem(GVar6);
        }
        pUVar5 = UserInfo.Instance;
        var auStack_238_01 = pUVar5.UserInfoObj;
        iVar1 = this.FHKHNNOKAMK.mUID;
        bVar3 = LEKKKKHNMBI.ContainsKey("char");
        if (!(bVar3))
        {
            Achievement.Clear(0x19);
            return;
        }
        pUVar5 = UserInfo.Instance;
        pDVar7 = LEKKKKHNMBI["char"] as Dictionary<string, object>;
        var auStack_238_02 = pUVar5.UpdateCharacter(pDVar7);
        var auStack_120 = auStack_238_02;
        this_00 = UIManager.Instance;
        this_01 = this_00.GetCurrentMainUI() as UI_Char;
        GStack_3b8 = auStack_120;
        this_01.StartAwakenEffect(GStack_3b8);
        SoundHelper.Play("se_ui_awaken01", 0.0f);
        if ((auStack_238_01.mRepresentative) != (iVar1))
        {
            Achievement.Clear(0x19);
            return;
        }
        bVar3 = LEKKKKHNMBI.ContainsKey("user_info");
        if (!(bVar3))
        {
            Achievement.Clear(0x19);
            return;
        }
        pUVar5 = UserInfo.Instance;
        pDVar7 = LEKKKKHNMBI["user_info"] as Dictionary<string, object>;
        pUVar5.UpdateUserInfo(pDVar7);
        Achievement.Clear(0x19);
        return;
    }

    public void ShowTooltip(Transform OHJPMCMDAFE, ItemTableStr IEKHCBHNJPG)
    {
        UIManager this_00;
        UI_Popup_Material_Tooltip_Location this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location) as UI_Popup_Material_Tooltip_Location;
        this_01.Set_1(OHJPMCMDAFE, IEKHCBHNJPG.mNameStr, IEKHCBHNJPG.mDrop_infoStr);
        return;
    }

}