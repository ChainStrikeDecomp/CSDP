using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Equip_Popup_Equip_Installed : BaseSubUI
{
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private GameDefine.EquipmentObj IADMJNAMAEE;
    private UILabel LJGPIBIDCMC;
    private UILabel PDEIGAGHPCD;
    private UISprite[] MCAHEPGLOOO;
    private Stat OAPEAJOILNP;
    private Stat JOFOCJNDPNI;
    private Stat[] OGELHBGPHBJ;
    private UILabel DFFDBODADIH;
    private UISprite ADPGKHJFOIO;
    private UISprite NMFAEEKEJML;
    private UISprite ELBIEHFFNCN;
    private GameObject BBMIHHJDODE;
    private bool NHOIOIPDFKI;
    private UIToggle AFDDHFDAKBF;
    private Action DOOJBFIENFG;
    private UIButton KKDAMIHBJKI;
    private UIButton PBDKICCAIKE;
    private UIButton HMKHKGFBJCI;
    private WaitForSeconds KGOLNKHFKEM;
    private GameObject FGJMAIIAEPM;

    public struct Stat
    {
        public UILabel mLbName;
        public UILabel mLbValue;
    }

    public override void Awake()
    {
        Transform pTVar3;
        UIButton pUVar4;
        UIButton pUVar6;
        UILabel pUVar7;
        TableManager pTVar8;
        string pSVar9;
        GameObject pGVar10;
        UISprite[] pUVar11;
        Stat[] pUVar13;
        UIToggle pUVar16;
        UISprite pUVar17;
        WaitForSeconds this_00;
        List<EventDelegate> pLVar19;
        int uVar20;
        GameTableDataStr GVar21;
        int iStack_68;
        int uStack_64;

        base.Awake();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Btn_x");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        pLVar19 = pUVar4.onClick;
        EventDelegate.Set(pLVar19, this.ClickClose);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Btn_Enchant");
        pUVar6 = pTVar3.GetComponent<UIButton>();
        this.KKDAMIHBJKI = pUVar6;
        pLVar19 = pUVar6.onClick;
        EventDelegate.Set(pLVar19, this.ClickEnchant);
        pTVar3 = this.KKDAMIHBJKI.transform;
        pTVar3 = pTVar3.Find("Label");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0039");
        pUVar7.text = pSVar9;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Btn_Awaken");
        pUVar6 = pTVar3.GetComponent<UIButton>();
        this.PBDKICCAIKE = pUVar6;
        pLVar19 = pUVar6.onClick;
        EventDelegate.Set(pLVar19, this.ClickAwaken);
        pTVar3 = this.PBDKICCAIKE.transform;
        pTVar3 = pTVar3.Find("Label");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0140");
        pUVar7.text = pSVar9;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Btn_Clear");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        pLVar19 = pUVar4.onClick;
        EventDelegate.Set(pLVar19, this.ClickUninstall);
        pTVar3 = pUVar4.transform;
        pTVar3 = pTVar3.Find("Label");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0067");
        pUVar7.text = pSVar9;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Title/Label");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar7;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Title/Label_Enchant");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        this.PDEIGAGHPCD = pUVar7;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Title/Icon_WorldBoss");
        pGVar10 = pTVar3.gameObject;
        this.FGJMAIIAEPM = pGVar10;
        pGVar10.SetActive(false);
        pUVar11 = new UISprite[6];
        this.MCAHEPGLOOO = pUVar11;
        uVar20 = 0;
        while (true)
        {
            if ((pUVar11.Length) <= (uVar20))
            {
                break;
            }
            pUVar11 = this.MCAHEPGLOOO;
            pTVar3 = this.transform;
            uStack_64 = uVar20;
            pSVar9 = UtilityClass.StrFormat("Base/Group_Data/GradeGroup/Grade{0}", uStack_64);
            pTVar3 = pTVar3.Find(pSVar9);
            pUVar17 = pTVar3.GetComponent<UISprite>();
            pUVar11[uVar20] = pUVar17;
            pUVar11 = this.MCAHEPGLOOO;
            uVar20 = (uVar20) + (1);
        }
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Group_Data/Group_stat_Main/Label_stat1");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        this.OAPEAJOILNP.mLbName = pUVar7;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Group_Data/Group_stat_Main/Label_stat1/Label_data");
        if ((pTVar3) != (null))
        {
            pUVar7 = pTVar3.GetComponent<UILabel>();
            this.OAPEAJOILNP.mLbValue = pUVar7;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Base/Group_Data/Group_stat_Main/Label_stat2");
            pUVar7 = pTVar3.GetComponent<UILabel>();
            this.JOFOCJNDPNI.mLbName = pUVar7;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Base/Group_Data/Group_stat_Main/Label_stat2/Label_data");
            pUVar7 = pTVar3.GetComponent<UILabel>();
            this.JOFOCJNDPNI.mLbValue = pUVar7;
            pUVar13 = new Stat[4];
            this.OGELHBGPHBJ = pUVar13;
            uVar20 = 0;
            while (true)
            {
                if ((pUVar13.Length) <= (uVar20))
                {
                    break;
                }
                pUVar13 = this.OGELHBGPHBJ;
                pTVar3 = this.transform;
                iStack_68 = (uVar20) + (1);
                pSVar9 = UtilityClass.StrFormat("Base/Group_Data/Group_stat_Sub/Label_stat{0}", iStack_68);
                pTVar3 = pTVar3.Find(pSVar9);
                pUVar7 = pTVar3.GetComponent<UILabel>();
                pUVar13[uVar20].mLbName = pUVar7;
                pUVar13 = this.OGELHBGPHBJ;
                pUVar7 = pUVar13[uVar20].mLbName;
                pTVar3 = pUVar7.transform;
                pTVar3 = pTVar3.Find("Label_data");
                pUVar7 = pTVar3.GetComponent<UILabel>();
                pUVar13[uVar20].mLbValue = pUVar7;
                pUVar13 = this.OGELHBGPHBJ;
                uVar20 = (uVar20) + (1);
            }
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Base/Group_Data/Set Effect/Label_Set");
            pUVar7 = pTVar3.GetComponent<UILabel>();
            this.DFFDBODADIH = pUVar7;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Base/Group_Data/UI_Char_Equip_Popup_Equip_Installed_Btn_Lock");
            pUVar16 = pTVar3.GetComponent<UIToggle>();
            this.AFDDHFDAKBF = pUVar16;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Base/Item/Item");
            pUVar17 = pTVar3.GetComponent<UISprite>();
            this.ADPGKHJFOIO = pUVar17;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Base/Item/Background");
            pUVar17 = pTVar3.GetComponent<UISprite>();
            this.NMFAEEKEJML = pUVar17;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Base/Item/SetIcon");
            pUVar17 = pTVar3.GetComponent<UISprite>();
            this.ELBIEHFFNCN = pUVar17;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Base/Item/Item_Lock");
            pGVar10 = pTVar3.gameObject;
            this.BBMIHHJDODE = pGVar10;
            pGVar10 = this.AFDDHFDAKBF.gameObject;
            pUVar6 = pGVar10.GetComponent<UIButton>();
            this.HMKHKGFBJCI = pUVar6;
            pGVar10 = this.AFDDHFDAKBF.gameObject;
            UtilityClass.SetActiveSafe(pGVar10, true);
            if ((this.HMKHKGFBJCI) != (null))
            {
                pLVar19 = this.HMKHKGFBJCI.onClick;
                EventDelegate.Set(pLVar19, () =>
                {
                    int BPEEGAMCDDK;
                    IEnumerator routine;
                    NetworkManager this_00;
                    HttpData_SetEquipmentLock BMNGCPCMGPJ;

                    routine = this.EnableRefreshCoroutine();
                    this.StartCoroutine(routine);
                    this_00 = NetworkManager.Instance;
                    BPEEGAMCDDK = this.IADMJNAMAEE.mUID;
                    BMNGCPCMGPJ = new(BPEEGAMCDDK);
                    this_00.SendPacket<HttpData_SetEquipmentLock>(BMNGCPCMGPJ, (GDCDAPAAKAG) =>
                    {
                        bool bVar2;
                        UserInfo this_00;
                        EquipmentObj GStack_78;

                        bVar2 = GDCDAPAAKAG.ContainsKey("equipment");
                        if (!(bVar2))
                        {
                            return;
                        }
                        this_00 = UserInfo.Instance;
                        var method_00 = GDCDAPAAKAG["equipment"] as Dictionary<string, object>;
                        GStack_78 = this_00.UpdateEquipment(method_00);
                        this.SetEquipIcon();
                        if ((this.DOOJBFIENFG) != (null))
                        {
                            this.DOOJBFIENFG.Invoke();
                        }
                        return;
                    }, true);
                    return;
                });
                pTVar8 = TableManager.Instance;
                var bVar2 = pTVar8.IsBlockedFunctionControl("309006");
                pGVar10 = this.HMKHKGFBJCI.gameObject;
                if (bVar2)
                {
                    bVar2 = false;
                }
                else
                {
                    bVar2 = true;
                }
                UtilityClass.SetActiveSafe(pGVar10, bVar2);
                pTVar8 = TableManager.Instance;
                if ((pTVar8) != (null))
                {
                    GVar21 = pTVar8.GetGameInfo(0x4963c, 0);
                    this_00 = new((GVar21.mValue01) / (1000));
                    this.KGOLNKHFKEM = this_00;
                    return;
                }
            }
        }
    }

    public void OnDisable()
    {
        UIManager this_00;
        UI_Char_Equip this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Char_Equip) as UI_Char_Equip;
        this_01.SetNonSelecting();
        return;
    }

    public void ClickAwaken()
    {
        bool bVar2;
        TableManager pTVar3;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIManager this_01;
        UI_Char_Equip_Awaken this_02;
        EquipmentObj GStack_c8;

        pTVar3 = TableManager.Instance;
        bVar2 = pTVar3.IsBlockedFunctionControl("CharEquipAwaken");
        if (bVar2)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            NIALLLEJJJA = pTVar3.GetDescription("common_msg0052");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        }
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Awaken) as UI_Char_Equip_Awaken;
        var auStack_80 = this.IADMJNAMAEE;
        GStack_c8 = auStack_80;
        this_02.SetData(GStack_c8);
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Installed);
        return;
    }

    public void ClickEnchant()
    {
        bool bVar2;
        TableManager pTVar3;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIManager this_01;
        UI_Char_Equip_Enchant this_02;
        EquipmentObj GStack_c8;

        pTVar3 = TableManager.Instance;
        bVar2 = pTVar3.IsBlockedFunctionControl("CharEquipEnchant");
        if (bVar2)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            NIALLLEJJJA = pTVar3.GetDescription("common_msg0052");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        }
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Enchant) as UI_Char_Equip_Enchant;
        var auStack_80 = this.IADMJNAMAEE;
        GStack_c8 = auStack_80;
        this_02.SetData(GStack_c8);
        return;
    }

    public void ClickUninstall()
    {
        bool bVar1;
        int iVar2;
        TableManager pTVar3;
        CommonMessageBox pCVar4;
        string pSVar5;
        UserInfo pUVar6;
        EquipmentObj[] pGVar7;
        bool uVar10;
        GmsHotTimeEventObj GStack_e8;
        EquipmentGradeTable GStack_c8;

        pTVar3 = TableManager.Instance;
        bVar1 = pTVar3.IsBlockedFunctionControl("CharEquipUninstall");
        if (bVar1)
        {
            pCVar4 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            pSVar5 = pTVar3.GetDescription("common_msg0052");
        }
        else
        {
            pUVar6 = UserInfo.Instance;
            iVar2 = pUVar6.GetMaxEquipCount();
            pUVar6 = UserInfo.Instance;
            pGVar7 = pUVar6.GetUnInstalledEquips_1(EQUIPMENT_TYPE.EQUIP);
            if ((pGVar7.Length) < (iVar2))
            {
                pTVar3 = TableManager.Instance;
                pSVar5 = pTVar3.GetDescription("guardianmanage_0072");
                pTVar3 = TableManager.Instance;
                GStack_c8 = pTVar3.GetEquipmentGrade(this.IADMJNAMAEE.mGrade, this.IADMJNAMAEE.mEnchantLevel);
                var nCost = GStack_c8.mRelease_price;
                pUVar6 = UserInfo.Instance;
                if ((pUVar6) != (null))
                {
                    GStack_e8 = pUVar6.GetGmsHotTimeEvent(ChapterType.None, GmsHotTimeEventObj.eEVENT_TYPE.EQUIP);
                    var lStack_80 = GStack_e8;
                    uVar10 = lStack_80.Equals(new GmsHotTimeEventObj());
                    if (!uVar10)
                    {
                        nCost = 0;
                    }
                    pCVar4 = CommonMessageBox.Instance;
                    pSVar5 = UtilityClass.StrFormat(pSVar5, nCost);
                    if ((pCVar4) != (null))
                    {
                        pCVar4.ShowYesNo(pSVar5, string.Empty, string.Empty, (HPKAGJKGDMC) =>
                        {
                            int LHKPECKFEBM;
                            int iVar1;
                            UserInfo this_00;
                            NetworkManager this_01;
                            HttpData_SetCharEquipmentUninstall this_02;

                            if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
                            {
                                return;
                            }
                            this_00 = UserInfo.Instance;
                            iVar1 = this_00.GetGoodsCount(EGAME_GOODS_TYPE.GOLD);
                            if ((iVar1) < (nCost))
                            {
                                UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, null);
                                return;
                            }
                            this_01 = NetworkManager.Instance;
                            iVar1 = this.IADMJNAMAEE.mUID;
                            LHKPECKFEBM = this.FHKHNNOKAMK.mUID;
                            this_02 = new(LHKPECKFEBM, iVar1);
                            this_01.SendPacket<HttpData_SetCharEquipmentUninstall>(this_02, this.ReceiveUninstall, true);
                            return;
                        });
                        return;
                    }
                }
            }
            pTVar3 = TableManager.Instance;
            pSVar5 = pTVar3.GetDescription("guardianmanage_0133");
            pCVar4 = CommonMessageBox.Instance;
        }
        pCVar4.ShowOk(pSVar5, string.Empty, string.Empty, null);
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE, EquipmentObj DKEENLDPPDI, Action NPKCGFEGPMJ)
    {
        int iVar1;
        GameObject pGVar2;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        this.IADMJNAMAEE = DKEENLDPPDI;
        this.SetEquipIcon();
        this.SetName();
        this.SetInfo();
        pGVar2 = this.PBDKICCAIKE.gameObject;
        iVar1 = DKEENLDPPDI.mEnchantLevel;
        UtilityClass.SetActiveSafe(pGVar2, (iVar1) == (0xf));
        pGVar2 = this.KKDAMIHBJKI.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, (DKEENLDPPDI.mEnchantLevel) < (0xf));
        this.DOOJBFIENFG = NPKCGFEGPMJ;
        return;
    }

    public void SetEquipIcon()
    {
        bool bVar1;
        TableManager pTVar2;
        string LNENGBAHBKI;
        UserInfo this_00;
        GameObject BGPFPBHEKJL;
        UISprite pUVar3;
        int[] pIVar4;
        EquipmentObj GStack_f0;
        EquipmentMainStr GStack_a8;

        pTVar2 = TableManager.Instance;
        GStack_a8 = pTVar2.GetEquipmentMainTable(this.IADMJNAMAEE.mID);
        pUVar3 = this.ELBIEHFFNCN;
        UIUtilityClass.SetSprite_EquipSetOption(pUVar3, GStack_a8.mSetType);
        pIVar4 = this.IADMJNAMAEE.mSub_opt_value_list;
        pUVar3 = this.NMFAEEKEJML;
        LNENGBAHBKI = UIUtilityClass.GetSpriteName_EquipBackground(pIVar4.Length);
        pUVar3.spriteName = LNENGBAHBKI;
        UIUtilityClass.SetCommonRsc(this.ADPGKHJFOIO, GStack_a8.mResource);
        this_00 = UserInfo.Instance;
        GStack_f0 = this_00.GetEquip(this.IADMJNAMAEE.mUID);
        this.NHOIOIPDFKI = (GStack_f0.mIsLock) == (1);
        this.AFDDHFDAKBF.value = (GStack_f0.mIsLock) == (1);
        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("309006");
        BGPFPBHEKJL = this.BBMIHHJDODE;
        if (bVar1)
        {
            bVar1 = false;
        }
        else
        {
            bVar1 = this.NHOIOIPDFKI;
            bVar1 = (bVar1) != (false);
        }
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar1);
        this.FGJMAIIAEPM.SetActive((GStack_a8.mIsWorldBoss) != (false));
        return;
    }

    public void SetInfo()
    {
        int iVar1;
        GameObject pGVar6;
        string pSVar7;
        TableManager this_00;
        UISprite[] pUVar8;
        UISprite this_01;
        UILabel pUVar9;
        Stat[] pUVar10;
        EEQUIPMENT_STAT_TYPE[] pGVar12;
        int uVar13;
        int uVar15;
        int[] pIVar16;
        EquipmentMainStr GStack_b8;

        uVar13 = 0;
        while (true)
        {
            if ((this.MCAHEPGLOOO.Length) <= (uVar13))
            {
                break;
            }
            pUVar8 = this.MCAHEPGLOOO;
            pGVar6 = pUVar8[uVar13].gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            uVar13 = (uVar13) + (1);
        }
        if (((this.IADMJNAMAEE.mSlot) != EEQUIPMENT_SLOT.SET_STONE) && ((0) < (this.IADMJNAMAEE.mGrade)))
        {
            uVar13 = 0;
            do
            {
                if ((uVar13) < (this.MCAHEPGLOOO.Length))
                {
                    pUVar8 = this.MCAHEPGLOOO;
                    pGVar6 = pUVar8[uVar13].gameObject;
                    UtilityClass.SetActiveSafe(pGVar6, true);
                    pUVar8 = this.MCAHEPGLOOO;
                    this_01 = pUVar8[uVar13];
                    iVar1 = this.IADMJNAMAEE.mEnchantLevel;
                    pSVar7 = UIUtilityClass.GetSpriteName_Grade((iVar1) == (0x10));
                    this_01.spriteName = pSVar7;
                }
                uVar13 = (uVar13) + (1);
            } while ((uVar13) < (this.IADMJNAMAEE.mGrade));
        }
        pUVar9 = this.OAPEAJOILNP.mLbName;
        var bVar2 = this.IADMJNAMAEE.mMain_opt_type;
        pSVar7 = UIUtilityClass.GetDescription_StatName(bVar2);
        pUVar9.text = pSVar7;
        pUVar9 = this.OAPEAJOILNP.mLbValue;
        pSVar7 = UIUtilityClass.GetDescription_StatValue_1(this.IADMJNAMAEE.mMain_opt_type, this.IADMJNAMAEE.mMain_opt_value);
        pUVar9.text = pSVar7;
        pUVar9 = this.JOFOCJNDPNI.mLbName;
        var uVar3 = this.IADMJNAMAEE.mPrefix_opt_type;
        pGVar6 = pUVar9.gameObject;
        if ((uVar3) == (0))
        {
            UtilityClass.SetActiveSafe(pGVar6, false);
            pUVar9 = this.JOFOCJNDPNI.mLbValue;
            pGVar6 = pUVar9.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
        }
        else
        {
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar9 = this.JOFOCJNDPNI.mLbValue;
            pGVar6 = pUVar9.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar9 = this.JOFOCJNDPNI.mLbName;
            bVar2 = this.IADMJNAMAEE.mPrefix_opt_type;
            pSVar7 = UIUtilityClass.GetDescription_StatName(bVar2);
            pUVar9.text = pSVar7;
            pUVar9 = this.JOFOCJNDPNI.mLbValue;
            pSVar7 = UIUtilityClass.GetDescription_StatValue_1(this.IADMJNAMAEE.mPrefix_opt_type, this.IADMJNAMAEE.mPrefix_opt_value);
            pUVar9.text = pSVar7;
        }
        uVar15 = 0;
        do
        {
            pUVar10 = this.OGELHBGPHBJ;
            var pCVar11 = pUVar10[uVar15].mLbName;
            pGVar6 = pCVar11.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            pUVar10 = this.OGELHBGPHBJ;
            pCVar11 = pUVar10[uVar15].mLbValue;
            pGVar6 = pCVar11.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            uVar15 = (uVar15) + (1);
        } while ((uVar15) != (4));
        uVar13 = 0;
        while (true)
        {
            pGVar12 = this.IADMJNAMAEE.mSub_opt_type_list;
            if ((pGVar12.Length) <= (uVar13))
            {
                this_00 = TableManager.Instance;
                GStack_b8 = this_00.GetEquipmentMainTable(this.IADMJNAMAEE.mID);
                pUVar9 = this.DFFDBODADIH;
                pSVar7 = UIUtilityClass.GetDescription_EquipSetEffect_Full(GStack_b8.mSetType);
                pUVar9.text = pSVar7;
                return;
            }
            pUVar10 = this.OGELHBGPHBJ;
            var lVar14 = uVar13;
            pUVar9 = pUVar10[lVar14].mLbName;
            pGVar6 = pUVar9.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar10 = this.OGELHBGPHBJ;
            pUVar9 = pUVar10[lVar14].mLbValue;
            pGVar6 = pUVar9.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pUVar10 = this.OGELHBGPHBJ;
            pGVar12 = this.IADMJNAMAEE.mSub_opt_type_list;
            pUVar9 = pUVar10[lVar14].mLbName;
            bVar2 = pGVar12[lVar14];
            pSVar7 = UIUtilityClass.GetDescription_StatName(bVar2);
            pUVar9.text = pSVar7;
            pUVar10 = this.OGELHBGPHBJ;
            pGVar12 = this.IADMJNAMAEE.mSub_opt_type_list;
            pUVar9 = pUVar10[lVar14].mLbValue;
            pIVar16 = this.IADMJNAMAEE.mSub_opt_value_list;
            if ((pIVar16.Length) <= (uVar13))
            {
                break;
            }
            pSVar7 = UIUtilityClass.GetDescription_StatValue_1(pGVar12[lVar14], pIVar16[lVar14]);
            pUVar9.text = pSVar7;
            uVar13 = (uVar13) + (1);
        }
    }

    public IEnumerator EnableRefreshCoroutine()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        bool bVar2;
        int iVar3;
        WaitForSeconds pWVar4;
        UIButton pUVar5;
        UI_Char_Equip_Popup_Equip_Installed pUVar6;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            bVar2 = false;
            if ((iVar1) == (2))
            {
                iVar3 = -(1);
            }
            else
            {
                pUVar6 = this;
                if ((iVar1) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    pUVar5 = pUVar6.HMKHKGFBJCI;
                    pUVar5.isEnabled = true;
                    pWVar4 = null;
                    iVar3 = 2;
                }
                else
                {
                    if ((iVar1) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    pUVar5 = pUVar6.HMKHKGFBJCI;
                    pUVar5.isEnabled = false;
                    pWVar4 = pUVar6.KGOLNKHFKEM;
                    iVar3 = 1;
                }
                bVar2 = true;
                HNDLHAEMIJF = pWVar4;
            }
            DKPPOLODFOJ = iVar3;
            if (bVar2)
            {
                yield return HNDLHAEMIJF;
                continue;
            }
            else
            {
                yield break;
            }
        }
    }

    public void SetName()
    {
        string pSVar1;
        UILabel pUVar2;
        EEQUIPMENT_STAT_TYPE[] pGVar3;
        EquipmentObj GStack_118;
        EquipmentObj GStack_d0;
        int local_34;

        pUVar2 = this.PDEIGAGHPCD;
        if ((this.IADMJNAMAEE.mEnchantLevel) == (0))
        {
            pSVar1 = string.Empty;
        }
        else
        {
            var auStack_88_00 = this.IADMJNAMAEE;
            GStack_d0 = auStack_88_00;
            local_34 = UIUtilityClass.GetEquipEnchant(GStack_d0);
            pSVar1 = UtilityClass.StrFormat("+{0}", local_34);
        }
        pUVar2.text = pSVar1;
        pUVar2 = this.LJGPIBIDCMC;
        var auStack_88 = this.IADMJNAMAEE;
        GStack_118 = auStack_88;
        pSVar1 = UIUtilityClass.GetEquipName(GStack_118);
        if ((pUVar2) != (null))
        {
            pUVar2.text = pSVar1;
            pUVar2 = this.LJGPIBIDCMC;
            var this_00 = pUVar2.text;
            pGVar3 = this.IADMJNAMAEE.mSub_opt_type_list;
            if ((pGVar3) != (null))
            {
                pSVar1 = this.GetQuality(pGVar3.Length);
                pSVar1 = UtilityClass.StrFormat_1("{0}-{1}", this_00, pSVar1);
                if ((pUVar2) != (null))
                {
                    pUVar2.text = pSVar1;
                    return;
                }
            }
        }
    }

    public String GetQuality(int BONFCMBAJPH)
    {
        TableManager this_00;
        string pSVar1;
        string ppSVar2;

        switch (BONFCMBAJPH)
        {
            case 0:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_quality_0001";
                break;
            case 1:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_quality_0002";
                break;
            case 2:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_quality_0003";
                break;
            case 3:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_quality_0004";
                break;
            case 4:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_quality_0005";
                break;
            default:
                return string.Empty;
        }
        pSVar1 = this_00.GetDescription(ppSVar2);
        return pSVar1;
    }

    public void ReceiveUninstall(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar5;
        UserInfo pUVar6;
        Dictionary<string, object> GDCDAPAAKAG_00;
        UIManager pUVar7;
        UI_Char this_00;

        var uStack_70 = this.IADMJNAMAEE;
        pUVar6 = UserInfo.Instance;
        var auStack_118 = pUVar6.GetEquip(this.IADMJNAMAEE.mUID);
        pUVar6 = UserInfo.Instance;
        var auStack_1b0 = uStack_70;
        auStack_1b0.mUse_char_uid = 0;
        pUVar6.UpdateEquipment_1(auStack_1b0);
        bVar5 = GDCDAPAAKAG.ContainsKey("char_equipment");
        if (bVar5)
        {
            GDCDAPAAKAG_00 = GDCDAPAAKAG["char_equipment"] as Dictionary<string, object>;
            var auStack_118_00 = ServerObjectParser.ParseCharEquipmentObj(GDCDAPAAKAG_00);
            var uStack_d0 = auStack_118_00;
            pUVar6 = UserInfo.Instance;
            var auStack_1e0 = uStack_d0;
            pUVar6.UpdateCharEquip(auStack_1e0);
        }
        pUVar7 = UIManager.Instance;
        this_00 = pUVar7.GetCurrentMainUI() as UI_Char;
        this_00.Refresh_1();
        pUVar7 = UIManager.Instance;
        if ((pUVar7) != (null))
        {
            pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Installed);
            return;
        }
    }
}