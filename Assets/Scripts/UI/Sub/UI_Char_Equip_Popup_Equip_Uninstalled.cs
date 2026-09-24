using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Equip_Popup_Equip_Uninstalled : BaseSubUI
{
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private GameDefine.EquipmentObj IADMJNAMAEE;
    private GameDefine.EquipmentObj IMHDJGOMHKJ;
    private UILabel LJGPIBIDCMC;
    private UILabel JNOCGLGJCKH;
    private UISprite[] MCAHEPGLOOO;
    private Stat OAPEAJOILNP;
    private Stat JOFOCJNDPNI;
    private Stat[] OGELHBGPHBJ;
    private UILabel DFFDBODADIH;
    private UISprite ADPGKHJFOIO;
    private UISprite NMFAEEKEJML;
    private UISprite ELBIEHFFNCN;
    private Transform BMKFAAKBNII;
    private bool NHOIOIPDFKI;
    private UIToggle AFDDHFDAKBF;
    private UIButton KKDAMIHBJKI;
    private UIButton PBDKICCAIKE;
    private UIButton GKMOCADMDEJ;
    private UIButton KMFMFLHLGIE;
    private UIButton EKEOEHEBONF;
    private UIButton BIPCOGONBLJ;
    private Action ICEOKCMKBKM;
    private Action DOOJBFIENFG;
    private Action MFACDLMNKAF;
    private GameObject DGIPCMMONPC;
    private WaitForSeconds KGOLNKHFKEM;
    private GameObject FGJMAIIAEPM;

    public struct Stat
    {
        public UILabel mLbName;
        public UILabel mLbValue;
    }

    public override void Awake()
    {
        bool bVar2;
        UIManager this_00;
        Transform pTVar3;
        UIButton pUVar4;
        UIButton pUVar6;
        UILabel pUVar7;
        TableManager pTVar8;
        string pSVar9;
        GameObject pGVar10;
        UISprite[] pUVar11;
        Stat[] pUVar13;
        UISprite pUVar16;
        UIToggle this_01;
        WaitForSeconds this_02;
        List<EventDelegate> pLVar18;
        int uVar19;
        GameTableDataStr GVar20;
        int iStack_68;
        int uStack_64;

        base.Awake();
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Relic_Uninstalled);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Btn_x");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        pLVar18 = pUVar4.onClick;
        EventDelegate.Set(pLVar18, this.ClickClose);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Btn_Enchant");
        pUVar6 = pTVar3.GetComponent<UIButton>();
        this.KKDAMIHBJKI = pUVar6;
        pLVar18 = pUVar6.onClick;
        EventDelegate.Set(pLVar18, this.ClickEnchant);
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
        pLVar18 = pUVar6.onClick;
        EventDelegate.Set(pLVar18, this.ClickAwaken);
        pTVar3 = this.PBDKICCAIKE.transform;
        pTVar3 = pTVar3.Find("Label");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0140");
        pUVar7.text = pSVar9;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Btn_Sell");
        pUVar6 = pTVar3.GetComponent<UIButton>();
        this.GKMOCADMDEJ = pUVar6;
        pLVar18 = pUVar6.onClick;
        EventDelegate.Set(pLVar18, this.ClickSell);
        pTVar3 = this.GKMOCADMDEJ.transform;
        pTVar3 = pTVar3.Find("Label");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("common0016");
        pUVar7.text = pSVar9;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Btn_Install");
        pUVar6 = pTVar3.GetComponent<UIButton>();
        this.KMFMFLHLGIE = pUVar6;
        pLVar18 = pUVar6.onClick;
        EventDelegate.Set(pLVar18, this.ClickInstall);
        pTVar3 = this.KMFMFLHLGIE.transform;
        pTVar3 = pTVar3.Find("Label");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0071");
        pUVar7.text = pSVar9;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/UI_Char_Equip_Popup_Equip_Uninstalled_Btn_Dismantle");
        pUVar6 = pTVar3.GetComponent<UIButton>();
        this.BIPCOGONBLJ = pUVar6;
        pLVar18 = pUVar6.onClick;
        EventDelegate.Set(pLVar18, this.ClickDismantle);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Title/Label");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar7;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Title/Label_Enchant");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar7;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Title/Icon_WorldBoss");
        pGVar10 = pTVar3.gameObject;
        this.FGJMAIIAEPM = pGVar10;
        pGVar10.SetActive(false);
        pUVar11 = new UISprite[6];
        this.MCAHEPGLOOO = pUVar11;
        uVar19 = 0;
        while (true)
        {
            if ((pUVar11.Length) <= (uVar19))
            {
                break;
            }
            pUVar11 = this.MCAHEPGLOOO;
            pTVar3 = this.transform;
            uStack_64 = uVar19;
            pSVar9 = UtilityClass.StrFormat("Base/Group_Data/GradeGroup/Grade{0}", uStack_64);
            pTVar3 = pTVar3.Find(pSVar9);
            pUVar16 = pTVar3.GetComponent<UISprite>();
            pUVar11[uVar19] = pUVar16;
            pUVar11 = this.MCAHEPGLOOO;
            uVar19 = (uVar19) + (1);
        }
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Group_Data/Group_stat_Main/Label_stat1");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        this.OAPEAJOILNP.mLbName = pUVar7;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Group_Data/Group_stat_Main/Label_stat1/Label_data");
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
        uVar19 = 0;
        while (true)
        {
            if ((pUVar13.Length) <= (uVar19))
            {
                break;
            }
            pUVar13 = this.OGELHBGPHBJ;
            pTVar3 = this.transform;
            iStack_68 = (uVar19) + (1);
            pSVar9 = UtilityClass.StrFormat("Base/Group_Data/Group_stat_Sub/Label_stat{0}", iStack_68);
            pTVar3 = pTVar3.Find(pSVar9);
            pUVar7 = pTVar3.GetComponent<UILabel>();
            pUVar13[uVar19].mLbName = pUVar7;
            pUVar13 = this.OGELHBGPHBJ;
            pUVar7 = pUVar13[uVar19].mLbName;
            pTVar3 = pUVar7.transform;
            pTVar3 = pTVar3.Find("Label_data");
            pUVar7 = pTVar3.GetComponent<UILabel>();
            pUVar13[uVar19].mLbValue = pUVar7;
            pUVar13 = this.OGELHBGPHBJ;
            uVar19 = (uVar19) + (1);
        }
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Group_Data/Set Effect/Label_Set");
        pUVar7 = pTVar3.GetComponent<UILabel>();
        this.DFFDBODADIH = pUVar7;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Item/Item");
        pUVar16 = pTVar3.GetComponent<UISprite>();
        this.ADPGKHJFOIO = pUVar16;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Item/Background");
        pUVar16 = pTVar3.GetComponent<UISprite>();
        this.NMFAEEKEJML = pUVar16;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Item/SetIcon");
        pUVar16 = pTVar3.GetComponent<UISprite>();
        this.ELBIEHFFNCN = pUVar16;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Sprite");
        pGVar10 = pTVar3.gameObject;
        this.DGIPCMMONPC = pGVar10;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Item/Item_Lock");
        this.BMKFAAKBNII = pTVar3;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Group_Data/UI_Char_Equip_Popup_Equip_Uninstalled_Btn_Lock");
        this_01 = pTVar3.GetComponent<UIToggle>();
        this.AFDDHFDAKBF = this_01;
        pGVar10 = this_01.gameObject;
        pUVar6 = pGVar10.GetComponent<UIButton>();
        this.EKEOEHEBONF = pUVar6;
        if ((this.AFDDHFDAKBF) != (null))
        {
            pGVar10 = this.AFDDHFDAKBF.gameObject;
            UtilityClass.SetActiveSafe(pGVar10, true);
            pLVar18 = this.EKEOEHEBONF.onClick;
            EventDelegate.Set(pLVar18, () =>
            {
                int BPEEGAMCDDK;
                UIManager this_00;
                IEnumerator routine;
                NetworkManager this_01;
                HttpData_SetEquipmentLock BMNGCPCMGPJ;

                this_00 = UIManager.Instance;
                this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
                routine = this.EnableRefreshCoroutine();
                this.StartCoroutine(routine);
                this_01 = NetworkManager.Instance;
                BPEEGAMCDDK = this.IADMJNAMAEE.mUID;
                BMNGCPCMGPJ = new(BPEEGAMCDDK);
                this_01.SendPacket<HttpData_SetEquipmentLock>(BMNGCPCMGPJ, (GDCDAPAAKAG) =>
                {
                    bool bVar2;
                    UserInfo pUVar3;
                    Dictionary<string, object> MGNOGPGEAGL;
                    TableManager this_00;
                    GameObject BGPFPBHEKJL;
                    UIManager this_01;
                    EquipmentObj GStack_88;

                    bVar2 = GDCDAPAAKAG.ContainsKey("equipment");
                    if (!(bVar2))
                    {
                        return;
                    }
                    pUVar3 = UserInfo.Instance;
                    MGNOGPGEAGL = GDCDAPAAKAG["equipment"] as Dictionary<string, object>;
                    GStack_88 = pUVar3.UpdateEquipment(MGNOGPGEAGL);
                    if ((this.DOOJBFIENFG) != (null))
                    {
                        this.DOOJBFIENFG.Invoke();
                    }
                    if ((this.MFACDLMNKAF) != (null))
                    {
                        this.MFACDLMNKAF.Invoke();
                    }
                    this.MFACDLMNKAF = null;
                    pUVar3 = UserInfo.Instance;
                    GStack_88 = pUVar3.GetEquip(this.IADMJNAMAEE.mUID);
                    this.NHOIOIPDFKI = (GStack_88.mIsLock) == (1);
                    this.AFDDHFDAKBF.value = (GStack_88.mIsLock) == (1);
                    this_00 = TableManager.Instance;
                    if ((this_00) != (null))
                    {
                        bVar2 = this_00.IsBlockedFunctionControl("309006");
                        BGPFPBHEKJL = this.BMKFAAKBNII.gameObject;
                        if (bVar2)
                        {
                            bVar2 = false;
                        }
                        else
                        {
                            bVar2 = this.NHOIOIPDFKI;
                            bVar2 = (bVar2) != (false);
                        }
                        UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar2);
                        this_01 = UIManager.Instance;
                        if ((this_01) != (null))
                        {
                            this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                            return;
                        }
                    }
                }, true);
                return;
            });
            pTVar8 = TableManager.Instance;
            if ((pTVar8) != (null))
            {
                bVar2 = pTVar8.IsBlockedFunctionControl("309006");
                pGVar10 = this.EKEOEHEBONF.gameObject;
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
                    GVar20 = pTVar8.GetGameInfo(0x4963c, 0);
                    this_02 = new((GVar20.mValue01) / (1000f));
                    this.KGOLNKHFKEM = this_02;
                    return;
                }
            }
        }
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickClose();
        return;
    }

    public void ClickAwaken()
    {
        UIManager pUVar2;
        UI_Char_Equip_Awaken this_00;
        EquipmentObj GStack_c0;

        pUVar2 = UIManager.Instance;
        this_00 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Awaken) as UI_Char_Equip_Awaken;
        var auStack_78 = this.IADMJNAMAEE;
        GStack_c0 = auStack_78;
        this_00.SetData(GStack_c0);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
        return;
    }

    public void ClickClose()
    {
        UIManager pUVar1;
        MethodInfo extraout_x1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Installed);
        if ((this.ICEOKCMKBKM) != (null))
        {
            this.ICEOKCMKBKM.Invoke();
            return;
        }
        return;
    }

    public void ClickDismantle()
    {
        bool bVar1;
        int iVar2;
        UserInfo this_01;
        CommonMessageBox pCVar3;
        TableManager pTVar4;
        string pSVar5;
        string pSVar8;
        EquipmentObj GStack_118;
        EquipmentObj GStack_d0;

        var auStack_88 = this.IADMJNAMAEE;
        GStack_d0 = auStack_88;
        iVar2 = UIUtilityClass.GetEquipDismantlePrice(GStack_d0);
        var price = iVar2;
        this_01 = UserInfo.Instance;
        GStack_118 = this_01.GetEquip(this.IADMJNAMAEE.mUID);
        if ((GStack_118.mIsLock) == (1))
        {
            pCVar3 = CommonMessageBox.Instance;
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("equip_lock_01");
            pSVar5 = UtilityClass.StrFormat("{0}", pSVar5);
            pSVar8 = String.Empty;
            pCVar3.ShowYesNo(pSVar5, pSVar8, pSVar8, (HPKAGJKGDMC) =>
            {
                if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
                {
                    return;
                }
                this.ClickLock();
                return;
            });
        }
        else
        {
            iVar2 = price;
            bVar1 = UIUtilityClass.IsEnoughGoods(EGAME_GOODS_TYPE.GOLD, iVar2);
            if (bVar1)
            {
                pTVar4 = TableManager.Instance;
                pSVar5 = pTVar4.GetDescription("guardianmanage_0149");
                pTVar4 = TableManager.Instance;
                pSVar8 = pTVar4.GetDescription("guardianmanage_0137");
                pSVar5 = UtilityClass.StrFormat(pSVar5, 1);
                pSVar8 = UtilityClass.StrFormat_1("{0} {1}", price, pSVar8);
                pCVar3 = CommonMessageBox.Instance;
                pCVar3.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, pSVar5, pSVar8, string.Empty, (HPKAGJKGDMC) =>
                {
                    int iVar1;
                    UserInfo this_00;
                    List<int> this_01;
                    NetworkManager this_02;
                    HttpData_SetEquipmentDisassemble BMNGCPCMGPJ;

                    if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
                    {
                        return;
                    }
                    this_00 = UserInfo.Instance;
                    iVar1 = this_00.GetGoodsCount(EGAME_GOODS_TYPE.GOLD);
                    if ((iVar1) < (price))
                    {
                        UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, null);
                        return;
                    }
                    this_01 = new();
                    this_01.Add(this.IADMJNAMAEE.mUID);
                    this_02 = NetworkManager.Instance;
                    BMNGCPCMGPJ = new(this_01);
                    this_02.SendPacket<HttpData_SetEquipmentDisassemble>(BMNGCPCMGPJ, this.ReciveDismantle, true);
                    return;
                });
            }
            else
            {
                UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, null);
            }
        }
        return;
    }

    public void ClickEnchant()
    {
        bool bVar2;
        TableManager pTVar3;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIManager pUVar4;
        UI_Char_Equip_Enchant this_01;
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
        pUVar4 = UIManager.Instance;
        this_01 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Char_Equip_Enchant) as UI_Char_Equip_Enchant;
        var auStack_80 = this.IADMJNAMAEE;
        GStack_c8 = auStack_80;
        this_01.SetData(GStack_c8);
        pUVar4 = UIManager.Instance;
        pUVar4.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
        return;
    }

    public void ClickInstall()
    {
        EquipmentObj pGVar1;
        bool bVar3;
        int iVar4;
        TableManager pTVar5;
        CommonMessageBox pCVar6;
        string pSVar7;
        UserInfo pUVar8;
        List<EquipmentObj> this_00;
        string AACDGMKJPIM;
        int index;

        pTVar5 = TableManager.Instance;
        bVar3 = pTVar5.IsBlockedFunctionControl("CharEquipInstall");
        if (bVar3)
        {
            pCVar6 = CommonMessageBox.Instance;
            pTVar5 = TableManager.Instance;
            pSVar7 = pTVar5.GetDescription("common_msg0052");
            pCVar6.ShowOk(pSVar7, string.Empty, string.Empty, null);
        }
        else
        {
            pUVar8 = UserInfo.Instance;
            this_00 = pUVar8.GetInstalledEquips(this.FHKHNNOKAMK.mUID);
            pGVar1 = this.IMHDJGOMHKJ;
            pGVar1 = new();
            index = 0;
            while (true)
            {
                iVar4 = this_00.Count;
                if ((iVar4) <= (index))
                {
                    break;
                }
                var uVar2 = this.IADMJNAMAEE.mSlot;
                var GStack_c8 = this_00[index];
                if ((uVar2) == (GStack_c8.mSlot))
                {
                    GStack_c8 = this_00[index];
                    pGVar1 = GStack_c8;
                    break;
                }
                index = (index) + (1);
            }
            var uVar11 = pGVar1.Equals(new EquipmentObj());
            if (!uVar11)
            {
                pTVar5 = TableManager.Instance;
                pSVar7 = pTVar5.GetDescription("guardianmanage_0205");
                pTVar5 = TableManager.Instance;
                var GStack_c8 = pTVar5.GetEquipmentGrade(this.IMHDJGOMHKJ.mGrade, this.IMHDJGOMHKJ.mEnchantLevel);
                var nPrice = GStack_c8.mRelease_price;
                pUVar8 = UserInfo.Instance;
                var GStack_e8 = pUVar8.GetGmsHotTimeEvent(ChapterType.None, GmsHotTimeEventObj.eEVENT_TYPE.EQUIP);
                var lStack_80 = GStack_e8;
                uVar11 = lStack_80.Equals(new GmsHotTimeEventObj());
                if (!uVar11)
                {
                    nPrice = 0;
                }
                pCVar6 = CommonMessageBox.Instance;
                AACDGMKJPIM = Inlined.FUN_024e6208(nPrice, "N0");
                pCVar6.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, pSVar7, AACDGMKJPIM, string.Empty, (KMMBCADGIMN) =>
                {
                    int DCAOJEOGECJ;
                    int JDAGFGDFBDM;
                    bool bVar2;
                    int iVar3;
                    UserInfo pUVar4;
                    EquipmentObj[] pGVar5;
                    NetworkManager this_00;
                    CommonMessageBox pCVar6;
                    TableManager pTVar7;
                    string pSVar8;
                    HttpData_SetEquipmentReplace this_02;
                    string AACDGMKJPIM;
                    EquipmentObj GStack_88;

                    if ((KMMBCADGIMN) != (UI_MessageBox.Action.Yes))
                    {
                        pUVar4 = UserInfo.Instance;
                        GStack_88 = pUVar4.GetEquip(this.IMHDJGOMHKJ.mUID);
                        if ((GStack_88.mIsLock) == (1))
                        {
                            pTVar7 = TableManager.Instance;
                            bVar2 = pTVar7.IsBlockedFunctionControl("309006");
                            if (!(bVar2))
                            {
                                pCVar6 = CommonMessageBox.Instance;
                                pTVar7 = TableManager.Instance;
                                if ((pTVar7) != (null))
                                {
                                    pSVar8 = pTVar7.GetDescription("equip_lock_02");
                                    AACDGMKJPIM = String.Empty;
                                    if ((pCVar6) != (null))
                                    {
                                        pCVar6.ShowOk(pSVar8, AACDGMKJPIM, AACDGMKJPIM, null);
                                        return;
                                    }
                                }
                            }
                        }
                        pCVar6 = CommonMessageBox.Instance;
                        pTVar7 = TableManager.Instance;
                        if ((pTVar7) != (null))
                        {
                            pSVar8 = pTVar7.GetDescription("guardianmanage_0206");
                            if ((pCVar6) != (null))
                            {
                                pCVar6.ShowYesNo(pSVar8, string.Empty, string.Empty, (EEODNPGKBDI) =>
                                {
                                    int LHKPECKFEBM;
                                    int DAHNNHKLOEJ;
                                    NetworkManager this_00;
                                    HttpData_SetCharEquipmentInstall this_01;

                                    if ((EEODNPGKBDI) != (UI_MessageBox.Action.Yes))
                                    {
                                        return;
                                    }
                                    this_00 = NetworkManager.Instance;
                                    LHKPECKFEBM = this.FHKHNNOKAMK.mUID;
                                    DAHNNHKLOEJ = this.IADMJNAMAEE.mUID;
                                    this_01 = new(LHKPECKFEBM, DAHNNHKLOEJ, ERELIC_SLOT.NONE);
                                    this_00.SendPacket<HttpData_SetCharEquipmentInstall>(this_01, this.RecieveInstall, true);
                                    return;
                                });
                                return;
                            }
                        }
                    }
                    pUVar4 = UserInfo.Instance;
                    iVar3 = pUVar4.GetMaxEquipCount();
                    pUVar4 = UserInfo.Instance;
                    pGVar5 = pUVar4.GetUnInstalledEquips_1(EQUIPMENT_TYPE.EQUIP);
                    if ((pGVar5) != (null))
                    {
                        if ((iVar3) <= (pGVar5.Length))
                        {
                            pCVar6 = CommonMessageBox.Instance;
                            pTVar7 = TableManager.Instance;
                            if ((pTVar7) != (null))
                            {
                                pSVar8 = pTVar7.GetDescription("equip_full_03");
                                if ((pCVar6) != (null))
                                {
                                    pCVar6.ShowOk(pSVar8, string.Empty, string.Empty, null);
                                    return;
                                }
                            }
                        }
                        iVar3 = nPrice;
                        bVar2 = UIUtilityClass.IsEnoughGoods(EGAME_GOODS_TYPE.GOLD, iVar3);
                        if (!(bVar2))
                        {
                            UIUtilityClass.ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE.GOLD, null, null);
                            return;
                        }
                        this_00 = NetworkManager.Instance;
                        iVar3 = this.FHKHNNOKAMK.mUID;
                        DCAOJEOGECJ = this.IADMJNAMAEE.mUID;
                        JDAGFGDFBDM = this.IMHDJGOMHKJ.mUID;
                        this_02 = new(iVar3, DCAOJEOGECJ, JDAGFGDFBDM);
                        if ((this_00) != (null))
                        {
                            this_00.SendPacket<HttpData_SetEquipmentReplace>(this_02, this.RecieveReplace, true);
                            return;
                        }
                    }
                });
            }
            else
            {
                pCVar6 = CommonMessageBox.Instance;
                pTVar5 = TableManager.Instance;
                pSVar7 = pTVar5.GetDescription("guardianmanage_0236");
                pCVar6.ShowYesNo(pSVar7, string.Empty, string.Empty, (IHDIMAPMCNH) =>
                {
                    int LHKPECKFEBM;
                    int DAHNNHKLOEJ;
                    NetworkManager this_00;
                    HttpData_SetCharEquipmentInstall this_01;

                    if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
                    {
                        return;
                    }
                    this_00 = NetworkManager.Instance;
                    LHKPECKFEBM = this.FHKHNNOKAMK.mUID;
                    DAHNNHKLOEJ = this.IADMJNAMAEE.mUID;
                    this_01 = new(LHKPECKFEBM, DAHNNHKLOEJ, ERELIC_SLOT.NONE);
                    this_00.SendPacket<HttpData_SetCharEquipmentInstall>(this_01, this.RecieveInstall, true);
                    return;
                });
            }
        }
        return;
    }

    public void ClickSell()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox pCVar3;
        string pSVar4;
        UserInfo this_01;
        string AACDGMKJPIM;
        EquipmentObj GStack_88;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("CharEquipSell");
        if (bVar1)
        {
            pCVar3 = CommonMessageBox.Instance;
            pTVar2 = TableManager.Instance;
            if ((pTVar2) != (null))
            {
                pSVar4 = pTVar2.GetDescription("common_msg0052");
                if ((pCVar3) != (null))
                {
                    pCVar3.ShowOk(pSVar4, string.Empty, string.Empty, null);
                    return;
                }
            }
        }
        this.MFACDLMNKAF = () =>
        {
            TableManager pTVar2;
            string NIALLLEJJJA;
            string pSVar3;
            CommonMessageBox this_00;
            UIButton pUVar4;
            EquipmentObj GStack_d0;
            int iStack_34;

            pUVar4 = this.EKEOEHEBONF;
            var uVar1 = pUVar4.isEnabled;
            if ((uVar1) && !this.NHOIOIPDFKI)
            {
                pTVar2 = TableManager.Instance;
                NIALLLEJJJA = pTVar2.GetDescription("guardianmanage_0074");
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("guardianmanage_0075");
                this_00 = CommonMessageBox.Instance;
                var auStack_88 = this.IADMJNAMAEE;
                GStack_d0 = auStack_88;
                iStack_34 = UIUtilityClass.GetEquipPrice(GStack_d0);
                pSVar3 = UtilityClass.StrFormat_1("{0} {1}", pSVar3, iStack_34);
                this_00.ShowYesNo_UseIcon(EGAME_GOODS_TYPE.GOLD, NIALLLEJJJA, pSVar3, string.Empty, (HPKAGJKGDMC) =>
                {
                    NetworkManager this_00;
                    List<int> this_01;
                    HttpData_SellEquipment BMNGCPCMGPJ;

                    if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
                    {
                        return;
                    }
                    this_00 = NetworkManager.Instance;
                    this_01 = new();
                    this_01.Add(this.IADMJNAMAEE.mUID);
                    BMNGCPCMGPJ = new(this_01);
                    this_00.SendPacket<HttpData_SellEquipment>(BMNGCPCMGPJ, this.ReceiveSell, true);
                    return;
                });
            }
            return;
        };
        this_01 = UserInfo.Instance;
        GStack_88 = this_01.GetEquip(this.IADMJNAMAEE.mUID);
        if ((GStack_88.mIsLock) == (1))
        {
            pTVar2 = TableManager.Instance;
            bVar1 = pTVar2.IsBlockedFunctionControl("309006");
            if (!(bVar1))
            {
                pCVar3 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                pSVar4 = pTVar2.GetDescription("equip_lock_01");
                pSVar4 = UtilityClass.StrFormat("{0}", pSVar4);
                AACDGMKJPIM = String.Empty;
                if ((pCVar3) != (null))
                {
                    pCVar3.ShowYesNo(pSVar4, AACDGMKJPIM, AACDGMKJPIM, (HPKAGJKGDMC) =>
                    {
                        if ((HPKAGJKGDMC) == (UI_MessageBox.Action.Yes))
                        {
                            this.ClickLock();
                            return;
                        }
                        this.MFACDLMNKAF = null;
                        return;
                    });
                    return;
                }
            }
        }
        if ((this.MFACDLMNKAF) != (null))
        {
            this.MFACDLMNKAF.Invoke();
        }
        this.MFACDLMNKAF = null;
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE, EquipmentObj DKEENLDPPDI, bool BPIMEACFGNG, bool ENMHEPLHCFC, bool BBCDIBOLEHG, Action PJHADGLDCNE, Action MNENCCOOJKB)
    {
        int iVar1;
        GameObject pGVar2;
        Transform this_00;
        UIWidget pUVar3;
        bool LNENGBAHBKI;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        this.IADMJNAMAEE = DKEENLDPPDI;
        this.ICEOKCMKBKM = PJHADGLDCNE;
        this.SetIcon();
        this.SetName();
        this.SetInfo();
        pGVar2 = this.PBDKICCAIKE.gameObject;
        if (BPIMEACFGNG)
        {
            UtilityClass.SetActiveSafe(pGVar2, false);
            pGVar2 = this.KKDAMIHBJKI.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pGVar2 = this.KMFMFLHLGIE.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pGVar2 = this.GKMOCADMDEJ.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pGVar2 = this.BIPCOGONBLJ.gameObject;
            LNENGBAHBKI = false;
        }
        else
        {
            iVar1 = DKEENLDPPDI.mEnchantLevel;
            UtilityClass.SetActiveSafe(pGVar2, (iVar1) == (0xf));
            pGVar2 = this.KKDAMIHBJKI.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, (DKEENLDPPDI.mEnchantLevel) < (0xf));
            pGVar2 = this.KMFMFLHLGIE.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            pGVar2 = this.GKMOCADMDEJ.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            pGVar2 = this.BIPCOGONBLJ.gameObject;
            LNENGBAHBKI = true;
        }
        UtilityClass.SetActiveSafe(pGVar2, LNENGBAHBKI);
        this.DGIPCMMONPC.SetActive(!ENMHEPLHCFC);
        if (BBCDIBOLEHG)
        {
            this_00 = this.LOOBBJGDEEF.Find("Base");
            pUVar3 = this_00.GetComponent<UIWidget>();
            pUVar3.bottomAnchor.target = null;
            pUVar3.topAnchor.target = null;
        }
        this.DOOJBFIENFG = MNENCCOOJKB;
        return;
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
        UI_Char_Equip_Popup_Equip_Uninstalled pUVar6;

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
                    pUVar5 = pUVar6.EKEOEHEBONF;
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
                    pUVar5 = pUVar6.EKEOEHEBONF;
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

    public void SetIcon()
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
        BGPFPBHEKJL = this.BMKFAAKBNII.gameObject;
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
        var uVar15 = 0;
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

    public void SetName()
    {
        EquipmentObj pGVar1;
        string pSVar2;
        string IBCMBJBAJOD;
        UILabel pUVar3;
        EquipmentObj GStack_160;
        EquipmentObj GStack_118;
        EquipmentObj GStack_d0;

        pUVar3 = this.JNOCGLGJCKH;
        pGVar1 = this.IADMJNAMAEE;
        if ((this.IADMJNAMAEE.mEnchantLevel) == (0))
        {
            pSVar2 = string.Empty;
        }
        else
        {
            var auStack_88_00 = pGVar1;
            GStack_d0 = auStack_88_00;
            var iStack_34 = UIUtilityClass.GetEquipEnchant(GStack_d0);
            pSVar2 = UtilityClass.StrFormat("+{0}", iStack_34);
        }
        pUVar3.text = pSVar2;
        pUVar3 = this.LJGPIBIDCMC;
        var auStack_88 = pGVar1;
        GStack_118 = auStack_88;
        pSVar2 = UIUtilityClass.GetEquipName(GStack_118);
        if ((pUVar3) != (null))
        {
            pUVar3.text = pSVar2;
            pUVar3 = this.LJGPIBIDCMC;
            pSVar2 = pUVar3.text;
            GStack_160 = pGVar1;
            IBCMBJBAJOD = UIUtilityClass.GetEquipQuality(GStack_160);
            pSVar2 = UtilityClass.StrFormat_1("{0}-{1}", pSVar2, IBCMBJBAJOD);
            if ((pUVar3) != (null))
            {
                pUVar3.text = pSVar2;
                return;
            }
        }
    }

    public void ClickLock()
    {
        int BPEEGAMCDDK;
        UIManager this_00;
        IEnumerator routine;
        NetworkManager this_01;
        HttpData_SetEquipmentLock BMNGCPCMGPJ;

        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        routine = this.EnableRefreshCoroutine();
        this.StartCoroutine(routine);
        this_01 = NetworkManager.Instance;
        BPEEGAMCDDK = this.IADMJNAMAEE.mUID;
        BMNGCPCMGPJ = new(BPEEGAMCDDK);
        this_01.SendPacket<HttpData_SetEquipmentLock>(BMNGCPCMGPJ, (GDCDAPAAKAG) =>
        {
            bool bVar2;
            UserInfo pUVar3;
            Dictionary<string, object> MGNOGPGEAGL;
            TableManager this_00;
            GameObject BGPFPBHEKJL;
            UIManager this_01;
            EquipmentObj GStack_88;

            bVar2 = GDCDAPAAKAG.ContainsKey("equipment");
            if (!(bVar2))
            {
                return;
            }
            pUVar3 = UserInfo.Instance;
            MGNOGPGEAGL = GDCDAPAAKAG["equipment"] as Dictionary<string, object>;
            GStack_88 = pUVar3.UpdateEquipment(MGNOGPGEAGL);
            if ((this.DOOJBFIENFG) != (null))
            {
                this.DOOJBFIENFG.Invoke();
            }
            if ((this.MFACDLMNKAF) != (null))
            {
                this.MFACDLMNKAF.Invoke();
            }
            this.MFACDLMNKAF = null;
            pUVar3 = UserInfo.Instance;
            GStack_88 = pUVar3.GetEquip(this.IADMJNAMAEE.mUID);
            this.NHOIOIPDFKI = (GStack_88.mIsLock) == (1);
            this.AFDDHFDAKBF.value = (GStack_88.mIsLock) == (1);
            this_00 = TableManager.Instance;
            if ((this_00) != (null))
            {
                bVar2 = this_00.IsBlockedFunctionControl("309006");
                BGPFPBHEKJL = this.BMKFAAKBNII.gameObject;
                if (bVar2)
                {
                    bVar2 = false;
                }
                else
                {
                    bVar2 = this.NHOIOIPDFKI;
                    bVar2 = (bVar2) != (false);
                }
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar2);
                this_01 = UIManager.Instance;
                if ((this_01) != (null))
                {
                    this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
                    return;
                }
            }
        }, true);
        return;
    }

    public void RecieveInstall(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool uVar4;
        UserInfo pUVar6;
        UIManager pUVar7;
        UI_Char this_00;

        uVar4 = this.IMHDJGOMHKJ.Equals(new EquipmentObj());
        if (!uVar4)
        {
            pUVar6 = UserInfo.Instance;
            pUVar6.RemoveEquip(this.IMHDJGOMHKJ.mUID);
        }
        pUVar6 = UserInfo.Instance;
        pUVar6.ParseCharEquipment(GDCDAPAAKAG);
        pUVar7 = UIManager.Instance;
        this_00 = pUVar7.GetCurrentMainUI() as UI_Char;
        this_00.Refresh_1();
        pUVar7 = UIManager.Instance;
        pUVar7.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
        Achievement.Clear(10);
        return;
    }

    public void RecieveReplace(Dictionary<string, object> GDCDAPAAKAG)
    {
        UserInfo pUVar2;
        UIManager pUVar3;
        UI_Char this_00;
        EquipmentObj GStack_c8;

        pUVar2 = UserInfo.Instance;
        pUVar2.ParseCharEquipment(GDCDAPAAKAG);
        this.IMHDJGOMHKJ.mUse_char_uid = 0;
        pUVar2 = UserInfo.Instance;
        var auStack_80 = this.IMHDJGOMHKJ;
        GStack_c8 = auStack_80;
        pUVar2.UpdateEquipment_1(GStack_c8);
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetCurrentMainUI() as UI_Char;
        this_00.Refresh_1();
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
        return;
    }

    public void ReciveDismantle(Dictionary<string, object> KPKFOPLHEJN)
    {
        bool bVar2;
        int iVar3;
        List<ItemObj> this_00;
        List<ItemObj> this_01;
        List<object> this_02;
        Dictionary<string, object> GDCDAPAAKAG;
        ItemObj item;
        UserInfo pUVar4;
        ItemObj item_00;
        UIManager pUVar5;
        UI_Refinery_Dismantle_Result this_03;
        List<object> MGJDLBKDBCA;
        UI_Char this_04;
        int index;

        this_00 = new();
        this_01 = new();
        bVar2 = KPKFOPLHEJN.ContainsKey("reward_item");
        if (bVar2)
        {
            this_02 = KPKFOPLHEJN["reward_item"] as List<object>;
            if (0 < this_02.Count)
            {
                index = 0;
                do
                {
                    GDCDAPAAKAG = this_02[index] as Dictionary<string, object>;
                    item = ServerObjectParser.ParseItemObj(GDCDAPAAKAG);
                    this_00.Add(item);
                    pUVar4 = UserInfo.Instance;
                    item_00 = pUVar4.GetItemObj(item.mId);
                    this_01.Add(item_00);
                    pUVar4 = UserInfo.Instance;
                    pUVar4.UpdateItem(item);
                    index = (index) + (1);
                    iVar3 = this_02.Count;
                } while ((index) < (iVar3));
            }
        }
        pUVar5 = UIManager.Instance;
        this_03 = pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_Refinery_Dismantle_Result) as UI_Refinery_Dismantle_Result;
        this_03.SetData(this_01, this_00);
        bVar2 = KPKFOPLHEJN.ContainsKey("equipment_list");
        if (bVar2)
        {
            MGJDLBKDBCA = KPKFOPLHEJN["equipment_list"] as List<object>;
            pUVar4 = UserInfo.Instance;
            pUVar4.UpdateEquipmentList(MGJDLBKDBCA);
        }
        pUVar5 = UIManager.Instance;
        this_04 = pUVar5.GetCurrentMainUI() as UI_Char;
        this_04.Refresh_1();
        pUVar5 = UIManager.Instance;
        if ((pUVar5) != (null))
        {
            pUVar5.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
            return;
        }
    }

    public void ReceiveSell(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        UIManager pUVar3;
        List<object> MGJDLBKDBCA;
        UserInfo this_00;
        UI_Char this_01;

        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Equip_Popup_Equip_Uninstalled);
        bVar2 = GDCDAPAAKAG.ContainsKey("equipment_list");
        if (bVar2)
        {
            MGJDLBKDBCA = GDCDAPAAKAG["equipment_list"] as List<object>;
            this_00 = UserInfo.Instance;
            this_00.UpdateEquipmentList(MGJDLBKDBCA);
        }
        pUVar3 = UIManager.Instance;
        this_01 = pUVar3.GetCurrentMainUI() as UI_Char;
        this_01.Refresh_1();
        return;
    }

    public void UpdateAnchor()
    {
        Transform this_00;
        UIRect this_01;

        this_00 = this.LOOBBJGDEEF.Find("Base");
        this_01 = this_00.GetComponent<UIWidget>();
        this_01.ResetAndUpdateAnchors();
        return;
    }

    public void LockTimer()
    {
        IEnumerator routine;
        routine = this.EnableRefreshCoroutine();
        this.StartCoroutine(routine);
        return;
    }
}