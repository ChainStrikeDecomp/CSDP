using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;
using static UPResourceManager;

public class UI_MailboxSlot : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private GameObject AOLNFIBCENL;
    private GameObject CBCKNIIAEMG;
    private UILabel MKLOPPKJOPM;
    private UISprite NJHPCANBICL;
    private GameObject GPGBJOABDAH;
    private UISprite JBFJCHLNKBD;
    private UISprite[] KNCCHFDLCFG;
    private UISprite HPFILEGLBOF;
    private GameObject PEMIFMANBPP;
    private UISprite[] EPANCGMMFBD;
    private UISprite KAOHPOHIDGL;
    private UISprite HIFAJHOGBOI;
    private UISprite IMEFBGACNFI;
    private GameObject HPJOAFFJANN;
    private UISprite PMMKEBLHHKF;
    private GameObject HDHKNNAIHBP;
    private UILabel OLFKONOCDCO;
    private GameObject KANGPBBCPOB;
    private UILabel BGGKHINFCHJ;
    private UILabel JOHBLLDMNCJ;
    private UILabel INEJCLDLMMF;
    private UIButton GALKCHPIKJA;
    private UISprite MPJDPCIEBOM;
    private GameObject FCHPBGMDCPM;
    private GameDefine.MailBoxObj CGGGCFPHIPA;
    private Action ALENGOLELHN;
    private UI_Mailbox KPOHJPCKGGA;

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UILabel pUVar3;
        UISprite pUVar4;
        UISprite[] pUVar5;
        UIButton pUVar8;
        TableManager this_00;

        string LNENGBAHBKI;
        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pTVar1 = pTVar1.Find("Reward");
        pGVar2 = pTVar1.gameObject;
        this.AOLNFIBCENL = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Item");
        pGVar2 = pTVar1.gameObject;
        this.CBCKNIIAEMG = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Item/Label_Info");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.MKLOPPKJOPM = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Item/Item");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        this.NJHPCANBICL = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Item/Portrait_Char");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        this.MPJDPCIEBOM = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char");
        pGVar2 = pTVar1.gameObject;
        this.GPGBJOABDAH = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char/Moverange");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        this.JBFJCHLNKBD = pUVar4;
        pUVar5 =  new UISprite[6];
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char/GradeGroup/Grade0");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[0] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char/GradeGroup/Grade1");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[1] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char/GradeGroup/Grade2");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[2] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char/GradeGroup/Grade3");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[3] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char/GradeGroup/Grade4");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[4] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char/GradeGroup/Grade5");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[5] = pUVar4;
        this.KNCCHFDLCFG = pUVar5;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Char/Portrait");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        this.HPFILEGLBOF = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip");
        pGVar2 = pTVar1.gameObject;
        this.PEMIFMANBPP = pGVar2;
        pUVar5 = new UISprite[6];
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/GradeGroup/Grade0");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[0] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/GradeGroup/Grade1");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[1] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/GradeGroup/Grade2");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[2] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/GradeGroup/Grade3");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[3] = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/GradeGroup/Grade4");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        pUVar5[4] = pUVar4;
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/GradeGroup/Grade5");
            pUVar4 = pTVar1.GetComponent<UISprite>();
            pUVar5[5] = pUVar4;
            this.EPANCGMMFBD = pUVar5;
            pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/SetIcon");
            pUVar4 = pTVar1.GetComponent<UISprite>();
            this.KAOHPOHIDGL = pUVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/Portrait");
            pUVar4 = pTVar1.GetComponent<UISprite>();
            this.HIFAJHOGBOI = pUVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("Reward/Equip/Portrait/Back");
            pUVar4 = pTVar1.GetComponent<UISprite>();
            this.IMEFBGACNFI = pUVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("Profile");
            pGVar2 = pTVar1.gameObject;
            this.HPJOAFFJANN = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Profile/Texture");
            pUVar4 = pTVar1.GetComponent<UISprite>();
            this.PMMKEBLHHKF = pUVar4;
            pTVar1 = this.JJMOAMBLDHO.Find("NormalText");
            pGVar2 = pTVar1.gameObject;
            this.HDHKNNAIHBP = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("NormalText/Label_Name");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.OLFKONOCDCO = pUVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("FriendPointText");
            pGVar2 = pTVar1.gameObject;
            this.KANGPBBCPOB = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("FriendPointText/Label_Name");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.BGGKHINFCHJ = pUVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("FriendPointText/Label_Friendship_Num");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.JOHBLLDMNCJ = pUVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("Time/Icon/Label_Day");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.INEJCLDLMMF = pUVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("Btn_Get/Background");
            pUVar8 = pTVar1.GetComponent<UIButton>();
            this.GALKCHPIKJA = pUVar8;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Fx");
            pGVar2 = pTVar1.gameObject;
            this.FCHPBGMDCPM = pGVar2;
            UtilityClass.SetActiveSafe(pGVar2, false);
            pTVar1 = this.JJMOAMBLDHO.Find("Btn_Get/Background/Label_Visit");
            pUVar3 = pTVar1.GetComponentInChildren<UILabel>();
            this_00 = TableManager.Instance;
            if ((this_00) != (null))
            {
                LNENGBAHBKI = this_00.GetDescription("letter_sys_007");
                if ((pUVar3) != (null))
                {
                    pUVar3.text = LNENGBAHBKI;
                    return;
                }
            }
        }
    }

    public void SetData(MailBoxObj BGPFPBHEKJL, Action BODIMOANDDD)
    {
        EGAME_GOODS_TYPE uVar2;
        bool bVar3;
        UIManager this_00;
        UI_Mailbox pUVar4;
        UI_MailboxSlot pUVar5;
        string LNENGBAHBKI;
        GameObject pGVar7;
        UILabel this_02;

        this_00 = UIManager.Instance;
        pUVar4 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Mailbox) as UI_Mailbox;
        this.CGGGCFPHIPA = BGPFPBHEKJL;
        this.KPOHJPCKGGA = pUVar4;
        this.ALENGOLELHN = BODIMOANDDD;
        pGVar7 = this.AOLNFIBCENL;
        uVar2 = this.CGGGCFPHIPA.mGoodsType;
        UtilityClass.SetActiveSafe(pGVar7, (uVar2) != EGAME_GOODS_TYPE.FRIENDSHIP_POINT);
        UtilityClass.SetActiveSafe(this.HDHKNNAIHBP, (this.CGGGCFPHIPA.mGoodsType) != EGAME_GOODS_TYPE.FRIENDSHIP_POINT);
        UtilityClass.SetActiveSafe(this.HPJOAFFJANN, (this.CGGGCFPHIPA.mGoodsType) == EGAME_GOODS_TYPE.FRIENDSHIP_POINT);
        bVar3 = (this.CGGGCFPHIPA.mGoodsType) == EGAME_GOODS_TYPE.FRIENDSHIP_POINT;
        UtilityClass.SetActiveSafe(this.KANGPBBCPOB, bVar3);
        pGVar7 = this.FCHPBGMDCPM;
        bVar3 = this.IsRandomBoxEquipChoose();
        UtilityClass.SetActiveSafe(pGVar7, bVar3);
        pUVar5 = this;
        if ((this.CGGGCFPHIPA.mGoodsType) == EGAME_GOODS_TYPE.FRIENDSHIP_POINT)
        {
            this.SetFriendUI();
        }
        else
        {
            this.SetNormalUI();
        }
        this_02 = this.INEJCLDLMMF;
        LNENGBAHBKI = pUVar5.GetTimeString(this.CGGGCFPHIPA.mLimitTime);
        if ((this_02) != (null))
        {
            this_02.text = LNENGBAHBKI;
            if ((this.GALKCHPIKJA) != (null))
            {
                EventDelegate.Set(this.GALKCHPIKJA.onClick, ClickGet);
                return;
            }
        }
    }

    public void ClickGet()
    {
        int MEOPKJCPHEK;
        Vector3 AOBHAHKJLNJ;
        bool bVar5;
        int iVar6;
        UPSceneManager this_00;
        List<int> pLVar7;
        TableManager pTVar8;
        List<RewardTableStr> pLVar9;
        CommonMessageBox pCVar10;
        string pSVar11;
        string AHFAENKFOJE;
        UIManager this_03;
        UI_Popup_Reward_Equip this_04;
        NetworkManager this_06;
        HttpData_GetMailBoxItemReward this_07;
        string pSVar13;
        string ppSVar14;
        int iVar16;
        int index;
        UI_MessageBox pUVar19;
        int piVar20;
        PackageStr GVar21;
        Action pAVar17;

        if ((this.KPOHJPCKGGA.DOPLMABDCBJ) != (false))
        {
            return;
        }
        var uVar1 = this.CGGGCFPHIPA.mGoodsType;
        switch (uVar1)
        {
            case EGAME_GOODS_TYPE.CHAR:
                iVar6 = this.CGGGCFPHIPA.mItemCount;
                bVar5 = UIUtilityClass.IsEnoughSlot(iVar6);
                if (!(bVar5))
                {
                    pCVar10 = CommonMessageBox.Instance;
                    pTVar8 = TableManager.Instance;
                    pSVar11 = pTVar8.GetDescription("letter_sys_009");
                    pSVar13 = string.Empty;
                    this_00 = UPSceneManager.Instance;
                    this_00.EndFade(null, 0.5f);
                    pCVar10.LoadResource();
                    pCVar10.Hide();
                    pCVar10.PFKJHHNKLDD = 0;
                    pUVar19 = pCVar10.EDFGNHCDMDO;
                    bVar5 = pUVar19 != null;
                    if (bVar5)
                    {
                        pCVar10.EDFGNHCDMDO.SetIcon(GameDefine.EGAME_GOODS_TYPE.NONE);
                        pCVar10.EDFGNHCDMDO.Show_YesNo(pSVar13, pSVar11, pSVar13, pCVar10.MJHCDKEAFDE, pCVar10.GJCMKLHPBAD, (JPJMAICOPIE) =>
                        {
                            UIManager this_00;
                            if ((JPJMAICOPIE) != (UI_MessageBox.Action.Yes))
                            {
                                return;
                            }
                            this_00 = UIManager.Instance;
                            this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                            return;
                        });
                        pUVar19 = pCVar10.EDFGNHCDMDO;
                        AOBHAHKJLNJ = new(0, 30, 0);
                        pUVar19.SetBodyPos(AOBHAHKJLNJ);
                    }
                    pCVar10.DefaultText_YesNo();
                    return;
                }
                break;
            case EGAME_GOODS_TYPE.ITEM:
                bVar5 = this.PackageRandomBoxCheck(this.CGGGCFPHIPA.mItemId);
                if (bVar5)
                {
                    return;
                }
                break;
            case EGAME_GOODS_TYPE.EQUIPMENT:
                pTVar8 = TableManager.Instance;
                var auStack_c8 = pTVar8.GetEquipmentMainTable(this.CGGGCFPHIPA.mItemId);
                if ((auStack_c8.mEquipmentType) != (EQUIPMENT_TYPE.RELIC))
                {
                    if ((auStack_c8.mEquipmentType) == (EQUIPMENT_TYPE.EQUIP))
                    {
                        iVar6 = this.CGGGCFPHIPA.mItemCount;
                        bVar5 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.EQUIP, iVar6);
                        if (!(bVar5))
                        {
                            pCVar10 = CommonMessageBox.Instance;
                            pTVar8 = TableManager.Instance;
                            pSVar11 = pTVar8.GetDescription("letter_sys_008");
                            pSVar13 = string.Empty;
                            AHFAENKFOJE = pSVar13;
                            pCVar10.ShowYesNo(pSVar11, pSVar13, AHFAENKFOJE, (JPJMAICOPIE) =>
                            {
                                ActionPack HOEKIKJFBFP;
                                bool bVar1;
                                TableManager this_00;
                                UIManager this_01;
                                ActionPack uStack_30;

                                if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                                {
                                    this_00 = TableManager.Instance;
                                    bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                                    if (bVar1)
                                    {
                                        this_01 = UIManager.Instance;
                                        this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                                        return;
                                    }
                                    uStack_30 = new();
                                    Inlined.FUN_01c238e4(ref uStack_30, Goto.Type.Char, 2, 0);
                                    HOEKIKJFBFP = uStack_30;
                                    UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                                }
                                return;
                            });
                            return;
                        }
                    }
                    break;
                }
                iVar6 = this.CGGGCFPHIPA.mItemCount;
                bVar5 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.RELIC, iVar6);
                if (bVar5)
                {
                    break;
                }
                pCVar10 = CommonMessageBox.Instance;
                pTVar8 = TableManager.Instance;
                pSVar11 = pTVar8.GetDescription("letter_sys_011");
                pSVar13 = string.Empty;
                AHFAENKFOJE = pSVar13;
                pCVar10.ShowYesNo(pSVar11, pSVar13, AHFAENKFOJE, (JPJMAICOPIE) =>
                {
                    ActionPack HOEKIKJFBFP;
                    bool bVar1;
                    TableManager this_00;
                    UIManager this_01;
                    ActionPack uStack_30;

                    if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                    {
                        this_00 = TableManager.Instance;
                        bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                        if (bVar1)
                        {
                            this_01 = UIManager.Instance;
                            this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                            return;
                        }
                        uStack_30 = new();
                        Inlined.FUN_01c238e4(ref uStack_30, Goto.Type.Char, 2, 1);
                        HOEKIKJFBFP = uStack_30;
                        UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                    }
                    return;
                });
                return;
            case EGAME_GOODS_TYPE.COSTUME:
                iVar6 = this.CGGGCFPHIPA.mItemCount;
                bVar5 = UIUtilityClass.IsEnoughCostumeSlot(iVar6);
                if (!(bVar5))
                {
                    pCVar10 = CommonMessageBox.Instance;
                    pTVar8 = TableManager.Instance;
                    pSVar11 = pTVar8.GetDescription("shop0084");
                    pSVar13 = string.Empty;
                    this_00 = UPSceneManager.Instance;
                    this_00.EndFade(null, 0.5f);
                    pCVar10.LoadResource();
                    pCVar10.Hide();
                    pCVar10.PFKJHHNKLDD = 0;
                    pUVar19 = pCVar10.EDFGNHCDMDO;
                    bVar5 = pUVar19 != null;
                    if (bVar5)
                    {
                        pCVar10.EDFGNHCDMDO.SetIcon(GameDefine.EGAME_GOODS_TYPE.NONE);
                        pCVar10.EDFGNHCDMDO.Show_YesNo(pSVar13, pSVar11, pSVar13, pCVar10.MJHCDKEAFDE, pCVar10.GJCMKLHPBAD, (JPJMAICOPIE) =>
                        {
                            ActionPack HOEKIKJFBFP;
                            bool bVar1;
                            TableManager this_00;
                            UIManager this_01;

                            if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                            {
                                this_00 = TableManager.Instance;
                                bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                                if (bVar1)
                                {
                                    this_01 = UIManager.Instance;
                                    this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                                    return;
                                }
                                var uStack_30 = new ActionPack();
                                Inlined.FUN_01c238e4(ref uStack_30, Goto.Type.Char, 2, 2);
                                HOEKIKJFBFP = uStack_30;
                                UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                            }
                            return;
                        });
                        pUVar19 = pCVar10.EDFGNHCDMDO;
                        AOBHAHKJLNJ = new(0, 30, 0);
                        pUVar19.SetBodyPos(AOBHAHKJLNJ);
                    }
                    pCVar10.DefaultText_YesNo();
                    return;
                }
                break;
            default:
                if ((uVar1) == EGAME_GOODS_TYPE.FRIENDSHIP_POINT)
                {
                    var pGVar6 = UserInfo.Instance.Goods;
                    var iVar18 = pGVar6.mFriendshipPoint;
                    var iVar15 = CGGGCFPHIPA.mItemCount;
                    var stack48 = TableManager.Instance.GetFriendshipTable(0x67);
                    if (stack48.mValue < iVar15 + iVar18)
                    {
                        CommonMessageBox.Instance.ShowOk(TableManager.Instance.GetDescription("letter_present_max_01"), "", "", null);
                        return;
                    }
                }
                break;
        }
        pLVar7 = new();
        var idxList = pLVar7;
        pLVar7.Add(this.CGGGCFPHIPA.mId);
        this.KPOHJPCKGGA.DOPLMABDCBJ = true;
        if ((this.CGGGCFPHIPA.mGoodsType) == EGAME_GOODS_TYPE.ITEM)
        {
            pTVar8 = TableManager.Instance;
            var auStack_c8 = pTVar8.GetItemInfo(this.CGGGCFPHIPA.mItemId);
            bVar5 = (auStack_c8.mType) == EITEM_TYPE.randombox_mail;
        }
        else
        {
            bVar5 = false;
        }
        var isRandomBox = bVar5;
        pTVar8 = TableManager.Instance;
        bVar5 = pTVar8.IsBlockedFunctionControl("activate_new_randombox_mail");
        var isNewRoutine = bVar5;
        if (isRandomBox != false)
        {
            pTVar8 = TableManager.Instance;
            var auStack_c8 = pTVar8.GetItemInfo(this.CGGGCFPHIPA.mItemId);
            pTVar8 = TableManager.Instance;
            GVar21 = pTVar8.GetPackageTable(auStack_c8.mPackageId);
            var GStack_f0 = GVar21.mRewards[0];
            if (isNewRoutine != false)
            {
                pTVar8 = TableManager.Instance;
                pLVar9 = pTVar8.GetRewardTable(GStack_f0.mRewardTableID);
                var uStack_f8 = 0;
                var uStack_f8_4 = 0;
                index = 0;
                iVar16 = 0;
                while (true)
                {
                    iVar6 = pLVar9.Count;
                    if ((iVar6) <= (index))
                    {
                        break;
                    }
                    var auStack_c8_1 = pLVar9[index];
                    if ((auStack_c8_1.mType) == EGAME_GOODS_TYPE.CHAR)
                    {
                        auStack_c8_1 = pLVar9[index];
                        if ((auStack_c8_1.mReward_value) <= (iVar16))
                        {
                            auStack_c8_1 = pLVar9[index];
                            if ((auStack_c8_1.mType) == EGAME_GOODS_TYPE.EQUIPMENT)
                            {
                                pTVar8 = TableManager.Instance;
                                var GStack_f0_1 = pLVar9[index];
                                var auStack_c8_2 = pTVar8.GetEquipmentMainTable(GStack_f0_1.mRewardID);
                                if ((auStack_c8_2.mEquipmentType) == (EQUIPMENT_TYPE.RELIC))
                                {
                                    auStack_c8_1 = pLVar9[index];
                                    if ((uStack_f8) < (auStack_c8_1.mReward_value))
                                    {
                                        auStack_c8_1 = pLVar9[index];
                                        uStack_f8 = auStack_c8_1.mReward_value;
                                    }
                                }
                                else if (auStack_c8_2.mEquipmentType == EQUIPMENT_TYPE.EQUIP)
                                {
                                    auStack_c8_1 = pLVar9[index];
                                    if ((uStack_f8_4) < (auStack_c8_1.mReward_value))
                                    {
                                        auStack_c8_1 = pLVar9[index];
                                        uStack_f8_4 = auStack_c8_1.mReward_value;
                                    }
                                }
                            }
                        }
                        else
                        {
                            auStack_c8_1 = pLVar9[index];
                            iVar16 = auStack_c8_1.mReward_value;
                        }
                    }
                    else
                    {
                        auStack_c8_1 = pLVar9[index];
                        if ((auStack_c8_1.mType) == EGAME_GOODS_TYPE.EQUIPMENT)
                        {
                            pTVar8 = TableManager.Instance;
                            var GStack_f0_1 = pLVar9[index];
                            var auStack_c8_2 = pTVar8.GetEquipmentMainTable(GStack_f0_1.mRewardID);
                            if ((auStack_c8_2.mEquipmentType) == (EQUIPMENT_TYPE.RELIC))
                            {
                                auStack_c8_1 = pLVar9[index];
                                if ((uStack_f8) < (auStack_c8_1.mReward_value))
                                {
                                    auStack_c8_1 = pLVar9[index];
                                    uStack_f8 = auStack_c8_1.mReward_value;
                                }
                            }
                            else if (auStack_c8_2.mEquipmentType == EQUIPMENT_TYPE.EQUIP)
                            {
                                auStack_c8_1 = pLVar9[index];
                                if ((uStack_f8_4) < (auStack_c8_1.mReward_value))
                                {
                                    auStack_c8_1 = pLVar9[index];
                                    uStack_f8_4 = auStack_c8_1.mReward_value;
                                }
                            }
                        }
                    }
                    index = (index) + (1);
                }
                bVar5 = UIUtilityClass.IsEnoughSlot((iVar16) * (GStack_f0.mRewardValue));
                if (bVar5)
                {
                    bVar5 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.EQUIP, (uStack_f8_4) * (GStack_f0.mRewardValue));
                    if (bVar5)
                    {
                        bVar5 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.RELIC, uStack_f8);
                        if (bVar5)
                        {
                            piVar20 = this.CGGGCFPHIPA.mItemId;
                            if ((piVar20) != (800))
                            {
                                bVar5 = this.IsRandomBoxEquipChoose();
                                if (!(bVar5))
                                {
                                    this_06 = NetworkManager.Instance;
                                    this_07 = new(idxList, null);
                                    if ((this_06) != (null))
                                    {
                                        this_06.SendPacket<HttpData_GetMailBoxItemReward>(this_07, (b) => UI_MailboxSlot_c_DisplayClass33_0__ClickGet_b__2(b, isRandomBox, isNewRoutine), false);
                                        return;
                                    }
                                }
                                this_03 = UIManager.Instance;
                                if ((this_03) != (null))
                                {
                                    this_04 = this_03.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Equip) as UI_Popup_Reward_Equip;
                                    iVar6 = piVar20;
                                    MEOPKJCPHEK = this.CGGGCFPHIPA.mId;
                                    this_04.InitSelectEquipPackage(iVar6, MEOPKJCPHEK, GameDefine.EEQUIPMENT_SET_TYPE.NONE, () =>
                                    {
                                        Action this_00;
                                        UI_Mailbox pUVar1;

                                        pUVar1 = this.KPOHJPCKGGA;
                                        pUVar1.DOPLMABDCBJ = false;
                                        if ((this.ALENGOLELHN) != (null))
                                        {
                                            this_00 = this.ALENGOLELHN;
                                            this_00.Invoke();
                                            return;
                                        }
                                        return;
                                    });
                                    return;
                                }
                            }
                            pCVar10 = CommonMessageBox.Instance;
                            pTVar8 = TableManager.Instance;
                            pSVar11 = pTVar8.GetDescription("exp_boost_03");
                            pTVar8 = TableManager.Instance;
                            AHFAENKFOJE = pTVar8.GetDescription("common0003");
                            pSVar13 = string.Empty;
                            pCVar10.ShowYesNo(pSVar11, pSVar13, AHFAENKFOJE, (JPJMAICOPIE) =>
                            {
                                NetworkManager this_00;
                                HttpData_GetMailBoxItemReward this_01;
                                UI_Mailbox pUVar1;
                                List<int> CPMFBCJPMFF;

                                if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                                {
                                    this_00 = NetworkManager.Instance;
                                    CPMFBCJPMFF = idxList;
                                    this_01 = new(CPMFBCJPMFF, null);
                                    this_00.SendPacket<HttpData_GetMailBoxItemReward>(this_01, (HGHKHGHPLOG) =>
                                    {
                                        bool bVar2;
                                        UserInfo pUVar3;
                                        List<object> LCGELDNLNJM;
                                        Action this_00;

                                        bVar2 = HGHKHGHPLOG.ContainsKey("mail_box_list");
                                        if (bVar2)
                                        {
                                            pUVar3 = UserInfo.Instance;
                                            LCGELDNLNJM = HGHKHGHPLOG["mail_box_list"] as List<object>;
                                            pUVar3.UpdateMailBoxList(LCGELDNLNJM);
                                        }
                                        bVar2 = HGHKHGHPLOG.ContainsKey("booster_list");
                                        if (bVar2)
                                        {
                                            pUVar3 = UserInfo.Instance;
                                            pUVar3.SetUserBoosterObj(HGHKHGHPLOG);
                                        }
                                        if ((this.ALENGOLELHN) == (null))
                                        {
                                            return;
                                        }
                                        this_00 = this.ALENGOLELHN;
                                        if ((this_00) != (null))
                                        {
                                            this_00.Invoke();
                                            return;
                                        }
                                    }, true);
                                }
                                pUVar1 = this.KPOHJPCKGGA;
                                pUVar1.DOPLMABDCBJ = false;
                                return;
                            });
                            return;
                        }
                        pCVar10 = CommonMessageBox.Instance;
                        pTVar8 = TableManager.Instance;
                        pSVar11 = pTVar8.GetDescription("letter_sys_011");
                        pSVar13 = string.Empty;
                        AHFAENKFOJE = pSVar13;
                        pCVar10.ShowYesNo(pSVar11, pSVar13, AHFAENKFOJE, (JPJMAICOPIE) =>
                        {
                            ActionPack HOEKIKJFBFP;
                            bool bVar1;
                            TableManager this_00;
                            UIManager this_01;

                            if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                            {
                                this_00 = TableManager.Instance;
                                bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                                if (bVar1)
                                {
                                    this_01 = UIManager.Instance;
                                    this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                                    return;
                                }
                                var uStack_30 = new ActionPack();
                                Inlined.FUN_01c238e4(ref uStack_30, Goto.Type.Char, 2, 1);
                                HOEKIKJFBFP = uStack_30;
                                UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                            }
                            return;
                        });
                        return;
                    }
                    else
                    {
                        pCVar10 = CommonMessageBox.Instance;
                        pTVar8 = TableManager.Instance;
                        pSVar11 = pTVar8.GetDescription("letter_sys_008");
                        pSVar13 = string.Empty;
                        AHFAENKFOJE = pSVar13;
                        pCVar10.ShowYesNo(pSVar11, pSVar13, AHFAENKFOJE, (JPJMAICOPIE) =>
                        {
                            ActionPack HOEKIKJFBFP;
                            bool bVar1;
                            TableManager this_00;
                            UIManager this_01;

                            if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                            {
                                this_00 = TableManager.Instance;
                                bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                                if (bVar1)
                                {
                                    this_01 = UIManager.Instance;
                                    this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                                    return;
                                }
                                var uStack_30 = new ActionPack();
                                Inlined.FUN_01c238e4(ref uStack_30, Goto.Type.Char, 2, 0);
                                HOEKIKJFBFP = uStack_30;
                                UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                            }
                            return;
                        });
                        return;
                    }
                }
                else
                {
                    pCVar10 = CommonMessageBox.Instance;
                    pTVar8 = TableManager.Instance;
                    pSVar11 = pTVar8.GetDescription("letter_sys_009");
                    pSVar13 = string.Empty;
                    AHFAENKFOJE = pSVar13;
                    pCVar10.ShowYesNo(pSVar11, pSVar13, AHFAENKFOJE, (LABJNIFOOAE) =>
                    {
                        UIManager this_00;
                        if ((LABJNIFOOAE) != (UI_MessageBox.Action.Yes))
                        {
                            return;
                        }
                        this_00 = UIManager.Instance;
                        this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                        return;
                    });
                    return;
                }
            }
            pTVar8 = TableManager.Instance;
            pLVar9 = pTVar8.GetRewardTable(GStack_f0.mRewardTableID);
            pTVar8 = TableManager.Instance;
            var GStack_f0_2 = pLVar9[0];
            var auStack_c8_3 = pTVar8.GetEquipmentMainTable(GStack_f0_2.mRewardID);
            // TODO: 1 is probably wrong here.
            bVar5 = UIUtilityClass.IsEnoughEquipSlot(auStack_c8_3.mEquipmentType, 1);
            if (!(bVar5))
            {
                if ((auStack_c8_3.mEquipmentType) == (EQUIPMENT_TYPE.RELIC))
                {
                    pTVar8 = TableManager.Instance;
                    bVar5 = pTVar8.IsBlockedFunctionControl("135_7_3");
                    if (!(bVar5))
                    {
                        pCVar10 = CommonMessageBox.Instance;
                        pTVar8 = TableManager.Instance;
                        pSVar11 = pTVar8.GetDescription("letter_sys_011");
                        pSVar13 = string.Empty;
                        pCVar10.ShowYesNo(pSVar11, pSVar13, pSVar13, (JPJMAICOPIE) =>
                        {
                            ActionPack HOEKIKJFBFP;
                            ActionPack uStack_30;

                            if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                            {
                                uStack_30 = new();
                                Inlined.FUN_01c238e4(ref uStack_30, Goto.Type.Char, 2, 1);
                                HOEKIKJFBFP = uStack_30;
                                UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                            }
                            return;
                        });
                        this.KPOHJPCKGGA.DOPLMABDCBJ = false;
                        return;
                    }
                    pCVar10 = CommonMessageBox.Instance;
                    pTVar8 = TableManager.Instance;
                    ppSVar14 = "guardianmanage_0261";
                }
                else
                {
                    if ((auStack_c8_3.mEquipmentType) != (EQUIPMENT_TYPE.EQUIP))
                    {
                        this.KPOHJPCKGGA.DOPLMABDCBJ = false;
                        return;
                    }
                    pTVar8 = TableManager.Instance;
                    bVar5 = pTVar8.IsBlockedFunctionControl("135_7_3");
                    if (!(bVar5))
                    {
                        pCVar10 = CommonMessageBox.Instance;
                        pTVar8 = TableManager.Instance;
                        pSVar11 = pTVar8.GetDescription("letter_sys_008");
                        pSVar13 = string.Empty;
                        pCVar10.ShowYesNo(pSVar11, pSVar13, pSVar13, (JPJMAICOPIE) =>
                        {
                            ActionPack HOEKIKJFBFP;
                            ActionPack uStack_30;

                            if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                            {
                                uStack_30 = new();
                                Inlined.FUN_01c238e4(ref uStack_30, Goto.Type.Char, 2, 0);
                                HOEKIKJFBFP = uStack_30;
                                UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                            }
                            return;
                        });
                        this.KPOHJPCKGGA.DOPLMABDCBJ = false;
                        return;
                    }
                    pCVar10 = CommonMessageBox.Instance;
                    pTVar8 = TableManager.Instance;
                    ppSVar14 = "guardianmanage_0209";
                }
                pSVar11 = pTVar8.GetDescription(ppSVar14);
                pCVar10.ShowOk(pSVar11, string.Empty, string.Empty, null);
                this.KPOHJPCKGGA.DOPLMABDCBJ = false;
                return;
            }
        }
        piVar20 = this.CGGGCFPHIPA.mItemId;
        if ((piVar20) != (800))
        {
            bVar5 = this.IsRandomBoxEquipChoose();
            if (!(bVar5))
            {
                this_06 = NetworkManager.Instance;
                this_07 = new(idxList, null);
                if ((this_06) != (null))
                {
                    this_06.SendPacket<HttpData_GetMailBoxItemReward>(this_07, (b) => UI_MailboxSlot_c_DisplayClass33_0__ClickGet_b__2(b, isRandomBox, isNewRoutine), false);
                    return;
                }
            }
            this_03 = UIManager.Instance;
            if ((this_03) != (null))
            {
                this_04 = this_03.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Equip) as UI_Popup_Reward_Equip;
                iVar6 = piVar20;
                MEOPKJCPHEK = this.CGGGCFPHIPA.mId;
                this_04.InitSelectEquipPackage(iVar6, MEOPKJCPHEK, GameDefine.EEQUIPMENT_SET_TYPE.NONE, () =>
                {
                    Action this_00;
                    UI_Mailbox pUVar1;

                    pUVar1 = this.KPOHJPCKGGA;
                    pUVar1.DOPLMABDCBJ = false;
                    if ((this.ALENGOLELHN) != (null))
                    {
                        this_00 = this.ALENGOLELHN;
                        this_00.Invoke();
                        return;
                    }
                    return;
                });
                return;
            }
        }
        pCVar10 = CommonMessageBox.Instance;
        pTVar8 = TableManager.Instance;
        pSVar11 = pTVar8.GetDescription("exp_boost_03");
        pTVar8 = TableManager.Instance;
        AHFAENKFOJE = pTVar8.GetDescription("common0003");
        pSVar13 = string.Empty;
        pCVar10.ShowYesNo(pSVar11, pSVar13, AHFAENKFOJE, (JPJMAICOPIE) =>
        {
            NetworkManager this_00;
            HttpData_GetMailBoxItemReward this_01;
            UI_Mailbox pUVar1;
            List<int> CPMFBCJPMFF;

            if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
            {
                this_00 = NetworkManager.Instance;
                CPMFBCJPMFF = idxList;
                this_01 = new(CPMFBCJPMFF, null);
                this_00.SendPacket<HttpData_GetMailBoxItemReward>(this_01, (HGHKHGHPLOG) =>
                {
                    bool bVar2;
                    UserInfo pUVar3;
                    List<object> LCGELDNLNJM;
                    Action this_00;

                    bVar2 = HGHKHGHPLOG.ContainsKey("mail_box_list");
                    if (bVar2)
                    {
                        pUVar3 = UserInfo.Instance;
                        LCGELDNLNJM = HGHKHGHPLOG["mail_box_list"] as List<object>;
                        pUVar3.UpdateMailBoxList(LCGELDNLNJM);
                    }
                    bVar2 = HGHKHGHPLOG.ContainsKey("booster_list");
                    if (bVar2)
                    {
                        pUVar3 = UserInfo.Instance;
                        pUVar3.SetUserBoosterObj(HGHKHGHPLOG);
                    }
                    if ((this.ALENGOLELHN) == (null))
                    {
                        return;
                    }
                    this_00 = this.ALENGOLELHN;
                    if ((this_00) != (null))
                    {
                        this_00.Invoke();
                        return;
                    }
                }, true);
            }
            pUVar1 = this.KPOHJPCKGGA;
            pUVar1.DOPLMABDCBJ = false;
            return;
        });
        return;
    }

    private void UI_MailboxSlot_c_DisplayClass33_0__ClickGet_b__2(Dictionary<string, object> HGHKHGHPLOG, bool isRandomBox, bool isNewRoutine)
    {
        bool bVar5;
        int iVar6;
        int iVar7;
        UserInfo pUVar8;
        List<object> this_00;
        List<EquipmentObj> this_01;
        List<RewardItemObj> this_02;
        List<RewardItemObj> this_03;
        Dictionary<string, object> pDVar9;
        List<RewardItemObj> this_04;
        List<object> pLVar10;
        Action pAVar11;
        TableManager pTVar12;
        string pSVar13;
        UIManager pUVar14;
        UI_Popup_Reward_Simple pUVar15;
        UI_Popup_Reward_Equip this_05;
        List<CharacterTableStr> this_06;
        object[] args;
        string pSVar16;
        object value;
        List<RewardItemObj.Item> pLVar17;
        UI_Popup_Reward this_07;
        UI_Mailbox pUVar20;
        int index;
        EGAME_GOODS_TYPE MONLJJHCJDM;
        int index_00;
        RewardItemObj GVar23;
        
        pUVar8 = UserInfo.Instance;
        pUVar8.SetCollectionStoryRewardCount(HGHKHGHPLOG);
        bVar5 = HGHKHGHPLOG.ContainsKey("reward_item_list");
        if (bVar5)
        {
            this_00 = HGHKHGHPLOG["reward_item_list"] as List<object>;
        }
        else
        {
            this_00 = new();
        }
        if ((isRandomBox) == (false))
        {
            if (((this_00) != (null)) && 0 < this_00.Count)
            {
                pDVar9 = this_00[0] as Dictionary<string, object>;
                GVar23 = ServerObjectParser.ParseRewardItemObj(pDVar9, false);
                pLVar17 = GVar23.mReward_item_obj_list;
                MONLJJHCJDM = GVar23.mItemType;
                if (((MONLJJHCJDM)) == EGAME_GOODS_TYPE.FRIENDSHIP_POINT)
                {
                    var auStack_198 = pLVar17[0];
                    pTVar12 = TableManager.Instance;
                    var auStack_198_1 = pTVar12.GetGoodsTable(MONLJJHCJDM);
                    pSVar16 = auStack_198_1.mNameDesStr;
                    pTVar12 = TableManager.Instance;
                    pSVar13 = pTVar12.GetDescription("letter_present_accept_01");
                    UtilityClass.StrFormat(pSVar13, pSVar16);
                    pUVar14 = UIManager.Instance;
                    pUVar15 = pUVar14.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Simple) as UI_Popup_Reward_Simple;
                    pUVar15.Init(GVar23, false, 0, null);
                }
                else
                {
                    this.InsertToInven(GVar23);
                    switch (MONLJJHCJDM)
                    {
                        case EGAME_GOODS_TYPE.CHAR:
                            pTVar12 = TableManager.Instance;
                            var auStack_198 = pLVar17[0];
                            var auStack_330 = pTVar12.GetCharacterTable(auStack_198.mCharObj.mID);
                            if ((auStack_330.mMaterial_type) != (0))
                            {
                                pUVar14 = UIManager.Instance;
                                pUVar15 = pUVar14.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Simple) as UI_Popup_Reward_Simple;
                                pUVar15.Init(GVar23, false, 0, null);
                            }
                            else
                            {
                                pUVar14 = UIManager.Instance;
                                this_07 = pUVar14.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                                pTVar12 = TableManager.Instance;
                                pSVar16 = pTVar12.GetDescription("letter_present_accept_01");
                                pSVar16 = UtilityClass.StrFormat(pSVar16, auStack_330.mCharNameStr);
                                pTVar12 = TableManager.Instance;
                                pSVar13 = pTVar12.GetDescription("letter_sys_007");
                                this_07.Init(pSVar13, pSVar16, GVar23, null, 0, string.Empty);
                                this_07.Show(true, null);
                            }
                            break;
                        case EGAME_GOODS_TYPE.ITEM:
                            pTVar12 = TableManager.Instance;
                            auStack_198 = pLVar17[0];
                            var auStack_330_1 = pTVar12.GetItemInfo(auStack_198.mItemObj.mId);
                            pSVar16 = auStack_330_1.mNameStr;
                            pTVar12 = TableManager.Instance;
                            pSVar13 = pTVar12.GetDescription("letter_present_accept_01");
                            UtilityClass.StrFormat(pSVar13, pSVar16);
                            pUVar14 = UIManager.Instance;
                            pUVar15 = pUVar14.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Simple) as UI_Popup_Reward_Simple;
                            pUVar15.Init(GVar23, false, 0, null);
                            break;
                        case EGAME_GOODS_TYPE.EQUIPMENT:
                            pUVar14 = UIManager.Instance;
                            this_05 = pUVar14.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Equip) as UI_Popup_Reward_Equip;
                            auStack_198 = pLVar17[0];
                            var auStack_330_2 = auStack_198.mEquipObj;
                            var GStack_228 = auStack_330_2;
                            this_05.Init(GStack_228, null);
                            break;
                        case EGAME_GOODS_TYPE.COSTUME:
                            pTVar12 = TableManager.Instance;
                            var auStack_330_3 = pTVar12.GetEquipmentCostumeTable(this.CGGGCFPHIPA.mItemId);
                            pTVar12 = TableManager.Instance;
                            pSVar16 = pTVar12.GetDescription("letter_present_accept_01");
                            pTVar12 = TableManager.Instance;
                            this_06 = pTVar12.GetCharacterTableListByGroupId(auStack_330_3.mCharGroup);
                            var auStack_198_3 = this_06[0];
                            pTVar12 = TableManager.Instance;
                            pSVar13 = pTVar12.GetDescription(auStack_330_3.mDescTitle);
                            pSVar13 = UtilityClass.StrFormat("{0} {1}", auStack_198_3.mCharNameStr, pSVar13);
                            UtilityClass.StrFormat(pSVar16, pSVar13);
                            pUVar14 = UIManager.Instance;
                            pUVar15 = pUVar14.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Simple) as UI_Popup_Reward_Simple;
                            pUVar15.Init(GVar23, false, 0, null);
                            break;
                        default:
                            pTVar12 = TableManager.Instance;
                            var auStack_198_1 = pTVar12.GetGoodsTable(MONLJJHCJDM);
                            pSVar16 = auStack_198_1.mNameDesStr;
                            pTVar12 = TableManager.Instance;
                            pSVar13 = pTVar12.GetDescription("letter_present_accept_01");
                            UtilityClass.StrFormat(pSVar13, pSVar16);
                            pUVar14 = UIManager.Instance;
                            pUVar15 = pUVar14.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Simple) as UI_Popup_Reward_Simple;
                            pUVar15.Init(GVar23, false, 0, null);
                            break;
                    }
                }
                pSVar13 = this.CGGGCFPHIPA.mDescId;
                args = Array.Empty<object>();
                pSVar16 = string.Format("letter_dailypack_reward_028", args);
                bVar5 = pSVar13 == pSVar16;
                if (bVar5)
                {
                    pUVar20 = this.KPOHJPCKGGA;
                    bVar5 = pUVar20 != null;
                    if (bVar5)
                    {
                        pUVar20 = this.KPOHJPCKGGA;
                        pUVar20.CNAMJNBMBAC = () =>
                        {
                            GameInfo this_00;

                            this_00 = GameInfo.Instance;
                            this_00.CheckLimitedGoodsDaily();
                            return;
                        };
                    }
                }
            }
            bVar5 = HGHKHGHPLOG.ContainsKey("mail_box_list");
            if (bVar5)
            {
                pUVar8 = UserInfo.Instance;
                pLVar10 = HGHKHGHPLOG["mail_box_list"] as List<object>;
                pUVar8.UpdateMailBoxList(pLVar10);
            }
            bVar5 = HGHKHGHPLOG.ContainsKey("total_char_slot_cnt");
            if (bVar5)
            {
                value = HGHKHGHPLOG["total_char_slot_cnt"];
                iVar6 = Convert.ToInt32(value);
            }
            else
            {
                iVar6 = 0;
            }
            pUVar8 = UserInfo.Instance;
            var auStack_198_2 = pUVar8.UserInfoObj;
            if ((auStack_198_2.mCharSlotNum) < (iVar6))
            {
                pUVar8 = UserInfo.Instance;
                pUVar8.SetCharMaxNum(iVar6);
                pLVar17 = new();
                pLVar17.Add(new()
                {
                    mItemObj = new()
                    {
                        mId = 4002,
                        mCount = 1
                    }
                });
                pUVar14 = UIManager.Instance;
                pUVar15 = pUVar14.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Simple) as UI_Popup_Reward_Simple;
                GVar23.mReward_item_obj_list = pLVar17;
                GVar23.mItemType = EGAME_GOODS_TYPE.ITEM;
                pUVar15.Init(GVar23, false, 0, null);
            }
            if ((this.ALENGOLELHN) != (null))
            {
                pAVar11 = this.ALENGOLELHN;
                pAVar11.Invoke();
            }
            pUVar20 = this.KPOHJPCKGGA;
            if ((pUVar20) != (null))
            {
                pUVar20.DOPLMABDCBJ = false;
                return;
            }
            return;
        }
        this_01 = new();
        this_02 = new();
        this_03 = new();
        index_00 = 0;
        while (true)
        {
            iVar6 = this_00.Count;
            if ((iVar6) <= (index_00))
            {
                break;
            }
            pDVar9 = this_00[index_00] as Dictionary<string, object>;
            GVar23 = ServerObjectParser.ParseRewardItemObj(pDVar9, false);
            pLVar17 = GVar23.mReward_item_obj_list;
            this.InsertToInven(GVar23);
            if ((isNewRoutine) == (false))
            {
                index = 0;
                while (true)
                {
                    iVar6 = pLVar17.Count;
                    if ((iVar6) <= (index))
                    {
                        break;
                    }
                    var uVar1 = GVar23.mItemType;
                    if ((uVar1) == EGAME_GOODS_TYPE.ITEM)
                    {
                        this_04 = this_02;
                        this_04.Add(GVar23);
                    }
                    else
                    {
                        if ((uVar1) != EGAME_GOODS_TYPE.EQUIPMENT)
                        {
                            this_04 = this_03;
                            this_04.Add(GVar23);
                        }
                        else
                        {
                            var auStack_198 = pLVar17[index];
                            var uStack_1e0 = auStack_198.mEquipObj;
                            var auStack_330 = uStack_1e0;
                            this_01.Add(auStack_330);
                        }
                    }
                    index = (index) + (1);
                }
            }
            else
            {
                this_02.Add(GVar23);
            }
            index_00 = (index_00) + (1);
        }
        bVar5 = HGHKHGHPLOG.ContainsKey("mail_box_list");
        if (bVar5)
        {
            pUVar8 = UserInfo.Instance;
            pLVar10 = HGHKHGHPLOG["mail_box_list"] as List<object>;
            pUVar8.UpdateMailBoxList(pLVar10);
        }
        if ((isNewRoutine) == (false))
        {
            iVar6 = this_01.Count;
            if ((iVar6) < (1))
            {
                iVar6 = this_02.Count;
                if ((iVar6) < (1))
                {
                    iVar6 = this_03.Count;
                    if ((iVar6) < (1))
                    {
                        if ((this.ALENGOLELHN) != (null))
                        {
                            pAVar11 = this.ALENGOLELHN;
                            pAVar11.Invoke();
                        }
                        pUVar20 = this.KPOHJPCKGGA;
                        if ((pUVar20) != (null))
                        {
                            pUVar20.DOPLMABDCBJ = false;
                            return;
                        }
                        return;
                    }
                    iVar6 = this_03.Count;
                    pAVar11 = this.OpenRandomBox_Item(this_03, (iVar6) + (-(1)));
                }
                else
                {
                    iVar6 = this_02.Count;
                    iVar7 = this_02.Count;
                    pAVar11 = this.OpenRandomBox_ItemSimple(this_02, (iVar6) + (-(1)), (1) < (iVar7));
                }
            }
            else
            {
                iVar6 = this_01.Count;
                pAVar11 = this.OpenRandomBox_Equip(this_01, (iVar6) + (-(1)));
            }
        }
        else
        {
            iVar6 = this_02.Count;
            if ((iVar6) < (1))
            {
                if ((this.ALENGOLELHN) != (null))
                {
                    pAVar11 = this.ALENGOLELHN;
                    pAVar11.Invoke();
                }
                pUVar20 = this.KPOHJPCKGGA;
                if ((pUVar20) != (null))
                {
                    pUVar20.DOPLMABDCBJ = false;
                    return;
                }
                return;
            }
            iVar6 = this_02.Count;
            iVar7 = this_02.Count;
            pAVar11 = this.OpenRandomBox(this_02, (iVar6) + (-(1)), (1) < (iVar7));
        }
        pAVar11.Invoke();
        if ((this.ALENGOLELHN) != (null))
        {
            pAVar11 = this.ALENGOLELHN;
            pAVar11.Invoke();
        }
        pUVar20 = this.KPOHJPCKGGA;
        if ((pUVar20) != (null))
        {
            pUVar20.DOPLMABDCBJ = false;
            return;
        }
        return;
    }

    public string GetTimeString(long JJNPIIGKIGM)
    {
        int iVar1;
        TableManager this_00;
        string pSVar2;
        string ppSVar3;
        TimeSpan TStack_28;
        int IPJKHGDPJFJ;

        TStack_28 = ServerTimeInfo.TempGetRemainTimeSpan(JJNPIIGKIGM);
        iVar1 = Inlined.FUN_00fafb4c(TStack_28);
        if ((iVar1) < (1))
        {
            iVar1 = Inlined.FUN_00fafb78(TStack_28);
            if ((iVar1) < (1))
            {
                var uStack_2c = Inlined.FUN_00fafbc0(TStack_28);
                IPJKHGDPJFJ = uStack_2c;
                this_00 = TableManager.Instance;
                ppSVar3 = "common0045";
            }
            else
            {
                var uStack_2c = Inlined.FUN_00fafb78(TStack_28);
                IPJKHGDPJFJ = uStack_2c;
                this_00 = TableManager.Instance;
                ppSVar3 = "common0044";
            }
        }
        else
        {
            var uStack_2c = Inlined.FUN_00fafb4c(TStack_28);
            IPJKHGDPJFJ = uStack_2c;
            this_00 = TableManager.Instance;
            ppSVar3 = "common0043";
        }
        pSVar2 = this_00.GetDescription(ppSVar3);
        pSVar2 = UtilityClass.StrFormat("{0}{1}", IPJKHGDPJFJ, pSVar2);
        return pSVar2;
    }

    public bool IsRandomBoxEquipChoose()
    {
        bool bVar1;
        TableManager pTVar2;
        ItemTableStr GStack_90;

        if ((this.CGGGCFPHIPA.mGoodsType) == EGAME_GOODS_TYPE.ITEM)
        {
            pTVar2 = TableManager.Instance;
            GStack_90 = pTVar2.GetItemInfo(this.CGGGCFPHIPA.mItemId);
            if ((GStack_90.mType) == EITEM_TYPE.select_equip_box_mail_1)
            {
                bVar1 = true;
            }
            else
            {
                pTVar2 = TableManager.Instance;
                GStack_90 = pTVar2.GetItemInfo(this.CGGGCFPHIPA.mItemId);
                bVar1 = (GStack_90.mType) == EITEM_TYPE.select_equip_box_mail_2;
            }
        }
        else
        {
            bVar1 = false;
        }
        return bVar1;
    }

    public void SetFriendUI()
    {
        int DHNFBELIMPJ;
        bool bVar1;
        TableManager pTVar2;
        object[] BHHJNHCDMPF;
        int AKHHOHBLDIO;
        UILabel pUVar3;
        UISprite AFGHGGHIJIN;
        string pSVar4;
        string IPJKHGDPJFJ_00;
        int iStack_44;

        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("201_7_7");
        DHNFBELIMPJ = this.CGGGCFPHIPA.mRepresentativeCharId;
        AFGHGGHIJIN = this.PMMKEBLHHKF;
        if (bVar1)
        {
            AKHHOHBLDIO = 0;
        }
        else
        {
            AKHHOHBLDIO = this.CGGGCFPHIPA.mRepresentativeCostumeId;
        }
        UIUtilityClass.SetSprite_RepresentativeCharacter(DHNFBELIMPJ, AFGHGGHIJIN, AKHHOHBLDIO);
        if ((this.BGGKHINFCHJ) != (null))
        {
            this.BGGKHINFCHJ.text = String.Empty;
            pTVar2 = TableManager.Instance;
            pSVar4 = this.CGGGCFPHIPA.mDescId;
            BHHJNHCDMPF = Array.Empty<object>();
            pSVar4 = UtilityClass.StrFormat(pSVar4, BHHJNHCDMPF);
            pSVar4 = pTVar2.GetDescription(pSVar4);
            bVar1 = string.IsNullOrEmpty(pSVar4);
            if (!(bVar1))
            {
                pUVar3 = this.BGGKHINFCHJ;
                IPJKHGDPJFJ_00 = this.CGGGCFPHIPA.mSenderNickname;
                pSVar4 = UtilityClass.StrFormat(pSVar4, IPJKHGDPJFJ_00);
                pSVar4 = UtilityClass.ChangeText(pSVar4);
                pUVar3.text = pSVar4;
            }
            pUVar3 = this.JOHBLLDMNCJ;
            iStack_44 = this.CGGGCFPHIPA.mItemCount;
            pSVar4 = UtilityClass.StrFormat("x {0}", iStack_44.ToString());
            if ((pUVar3) != (null))
            {
                pUVar3.text = pSVar4;
                return;
            }
        }
    }

    public void SetNormalUI()
    {
        int iVar1;
        EGAME_GOODS_TYPE uVar2;
        bool cVar3;
        byte bVar4;
        bool bVar5;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        int iVar6;
        TableManager pTVar7;
        UIAtlas pUVar8;
        string pSVar9;
        Dictionary<EEQUIPMENT_STAT_TYPE, EquipmentOptionStr> this_00;
        List<CharacterTableStr> this_01;
        object[] BHHJNHCDMPF;
        int pGVar11;
        string ppSVar12;
        GameObject pGVar13;
        UILabel pUVar14;
        UISprite pUVar15;
        uint uVar16;
        UISprite[] pUVar17;
        int uVar18;
        CommonRscStr GStack_3e8;
        CharRscTableStr GStack_378;

        pGVar13 = this.GPGBJOABDAH;
        uVar2 = this.CGGGCFPHIPA.mGoodsType;
        UtilityClass.SetActiveSafe(pGVar13, (uVar2) == EGAME_GOODS_TYPE.CHAR);
        UtilityClass.SetActiveSafe(this.PEMIFMANBPP, (this.CGGGCFPHIPA.mGoodsType) == EGAME_GOODS_TYPE.EQUIPMENT);
        uVar2 = this.CGGGCFPHIPA.mGoodsType;
        pGVar13 = this.CBCKNIIAEMG;
        UtilityClass.SetActiveSafe(pGVar13, ((uVar2) == EGAME_GOODS_TYPE.ITEM) || ((uVar2) == EGAME_GOODS_TYPE.COSTUME));
        pGVar13 = this.MPJDPCIEBOM.gameObject;
        UtilityClass.SetActiveSafe(pGVar13, (this.CGGGCFPHIPA.mGoodsType) == EGAME_GOODS_TYPE.COSTUME);
        pGVar13 = this.IMEFBGACNFI.gameObject;
        UtilityClass.SetActiveSafe(pGVar13, (this.CGGGCFPHIPA.mGoodsType) == EGAME_GOODS_TYPE.EQUIPMENT);
        switch ((this.CGGGCFPHIPA).mGoodsType)
        {
            case EGAME_GOODS_TYPE.CHAR:
                pTVar7 = TableManager.Instance;
                var auStack_2f0_ct = pTVar7.GetCharacterTable(this.CGGGCFPHIPA.mItemId);
                pTVar7 = TableManager.Instance;
                iVar6 = auStack_2f0_ct._mResourceTableID_k__BackingField;
                GStack_378 = pTVar7.GetCharResourceTable(iVar6);
                pUVar15 = this.HPFILEGLBOF;
                UIUtilityClass.SetSprite(GStack_378.mPortraitSprite, pUVar15);
                pTVar7 = TableManager.Instance;
                OMFLOJFMKNO = pTVar7.GetAttackRangeType(auStack_2f0_ct.mAttackRangeTableID);
                pSVar9 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, GameDefine.EPARTY_TYPE.USER, false);
                uVar16 = ((uint)this.CGGGCFPHIPA.mShopID) - 10047U;
                if ((uVar16) < (6))
                {
                    pGVar13 = this.JBFJCHLNKBD.gameObject;
                    bVar5 = false;
                }
                else
                {
                    pGVar13 = this.JBFJCHLNKBD.gameObject;
                    bVar5 = pSVar9.Equals(String.Empty);
                    bVar5 = !bVar5;
                }
                UtilityClass.SetActiveSafe(pGVar13, bVar5);
                this.JBFJCHLNKBD.spriteName = pSVar9;
                uVar16 = 0;
                while (true)
                {
                    cVar3 = auStack_2f0_ct.mIsAwaken;
                    if ((this.KNCCHFDLCFG.Length) <= (uVar16))
                    {
                        break;
                    }
                    pUVar17 = this.KNCCHFDLCFG;
                    pUVar15 = pUVar17[uVar16];
                    pSVar9 = UIUtilityClass.GetSpriteName_Grade((cVar3) != false);
                    pUVar15.spriteName = pSVar9;
                    pUVar17 = this.KNCCHFDLCFG;
                    pGVar13 = pUVar17[uVar16].gameObject;
                    bVar4 = auStack_2f0_ct.mGrade;
                    UtilityClass.SetActiveSafe(pGVar13, (uVar16) < (bVar4));
                    uVar16 = (uVar16) + (1);
                }
                break;
            case EGAME_GOODS_TYPE.ITEM:
                pTVar7 = TableManager.Instance;
                var auStack_2f0_it = pTVar7.GetItemInfo(this.CGGGCFPHIPA.mItemId);
                iVar1 = auStack_2f0_it.mCommonRscTableId;
                if ((this.CGGGCFPHIPA.mItemId) == (800))
                {
                    pSVar9 = auStack_2f0_it.mCommonRscTableIDStr;
                    pTVar7 = TableManager.Instance;
                    var auStack_2f0_rsc = pTVar7.GetCommonRscInfoByKeyWithLanguage(pSVar9);
                    pUVar15 = this.NJHPCANBICL;
                    pUVar8 = UIUtilityClass.LoadAtlas(auStack_2f0_rsc.mRsc1);
                    pUVar15.atlas = pUVar8;
                    this.NJHPCANBICL.spriteName = auStack_2f0_rsc.mRsc1_Sprite;
                }
                else
                {
                    if ((auStack_2f0_it.mCommonRscTableId) < (1))
                    {
                        break;
                    }
                    pTVar7 = TableManager.Instance;
                    var auStack_2f0_rsc = pTVar7.GetCommonRscInfo(iVar1);
                    pUVar15 = this.NJHPCANBICL;
                    pUVar8 = UIUtilityClass.LoadAtlas(auStack_2f0_rsc.mRsc1);
                    pUVar15.atlas = pUVar8;
                    this.NJHPCANBICL.spriteName = auStack_2f0_rsc.mRsc1_Sprite;
                    if ((0x13) < (int)auStack_2f0_it.mType)
                    {
                        pUVar14 = this.MKLOPPKJOPM;
                        pGVar11 = this.CGGGCFPHIPA.mItemCount;
                        pSVar9 = UtilityClass.StrFormat("x{0}", pGVar11.ToString());
                        pUVar14.text = pSVar9;
                        break;
                    }
                }
                pUVar14 = this.MKLOPPKJOPM;
                pSVar9 = string.Empty;
                pUVar14.text = pSVar9;
                break;
            case EGAME_GOODS_TYPE.EQUIPMENT:
                pTVar7 = TableManager.Instance;
                var auStack_2f0_eq = pTVar7.GetEquipmentMainTable(this.CGGGCFPHIPA.mItemId);
                uVar16 = 0;
                while (true)
                {
                    if ((this.EPANCGMMFBD.Length) <= (uVar16))
                    {
                        break;
                    }
                    pUVar17 = this.EPANCGMMFBD;
                    pGVar13 = pUVar17[uVar16].gameObject;
                    UtilityClass.SetActiveSafe(pGVar13, false);
                    uVar16 = (uVar16) + (1);
                }
                if ((auStack_2f0_eq.mSlot != EEQUIPMENT_SLOT.SET_STONE) && ((0) < (auStack_2f0_eq.mGrade)))
                {
                    uVar18 = 0;
                    do
                    {
                        if ((uVar18) < (this.EPANCGMMFBD.Length))
                        {
                            pUVar17 = this.EPANCGMMFBD;
                            pGVar13 = pUVar17[uVar18].gameObject;
                            UtilityClass.SetActiveSafe(pGVar13, true);
                            pUVar17 = this.EPANCGMMFBD;
                            pUVar15 = pUVar17[uVar18];
                            pSVar9 = UIUtilityClass.GetSpriteName_Grade(auStack_2f0_eq.mEnchant_count == 16);
                            pUVar15.spriteName = pSVar9;
                        }
                        uVar18 = (uVar18) + (1);
                    } while (auStack_2f0_eq.mGrade != (uVar18));
                }
                pUVar15 = this.KAOHPOHIDGL;
                UIUtilityClass.SetSprite_EquipSetOption(pUVar15, auStack_2f0_eq.mSetType);
                pTVar7 = TableManager.Instance;
                auStack_2f0_eq = pTVar7.GetEquipmentMainTable(this.CGGGCFPHIPA.mItemId);
                pTVar7 = TableManager.Instance;
                this_00 = pTVar7.GetOptionAll(auStack_2f0_eq.mOptionId);
                iVar6 = this_00.Count;
                pUVar15 = this.IMEFBGACNFI;
                pSVar9 = UIUtilityClass.GetSpriteName_EquipBackground(iVar6);
                pUVar15.spriteName = pSVar9;
                UIUtilityClass.SetCommonRsc(this.HIFAJHOGBOI, auStack_2f0_eq.mResource);
                break;
            case EGAME_GOODS_TYPE.COSTUME:
                pTVar7 = TableManager.Instance;
                var auStack_3c8 = pTVar7.GetEquipmentCostumeTable(this.CGGGCFPHIPA.mItemId);
                pUVar15 = this.IMEFBGACNFI;
                pSVar9 = UIUtilityClass.GetSpriteName_EquipBackground(auStack_3c8.mGrade - 1);
                pUVar15.spriteName = pSVar9;
                pTVar7 = TableManager.Instance;
                GStack_3e8 = pTVar7.GetCommonRscInfoByKeyWithLanguage(auStack_3c8.mIcon);
                pUVar15 = this.NJHPCANBICL;
                pUVar8 = UIUtilityClass.LoadAtlas(GStack_3e8.mRsc1);
                pUVar15.atlas = pUVar8;
                this.NJHPCANBICL.spriteName = GStack_3e8.mRsc1_Sprite;
                this.MKLOPPKJOPM.text = string.Empty;
                var auStack_498 = auStack_3c8;
                var auStack_448 = UtilityClass.ChangeToInitEquipmentCostumeStr(auStack_498);
                pTVar7 = TableManager.Instance;
                this_01 = pTVar7.GetCharacterTableListByGroupId(auStack_3c8.mCharGroup);
                var auStack_2f0_ch = this_01[0];
                var auStack_238 = auStack_2f0_ch;
                var BNIBFABJFMI = 0;
                if (auStack_448.mTableID < 1 || auStack_448.mVisibleType == 0)
                {
                    BNIBFABJFMI = auStack_238._mResourceTableID_k__BackingField;
                } else
                {
                    BNIBFABJFMI = pTVar7.GetEquipmentCostumeTable(auStack_448.mTableID).mCharRsc;
                }
                GStack_378 = pTVar7.GetCharResourceTable(BNIBFABJFMI);
                UIUtilityClass.SetSprite(GStack_378.mPortraitSprite, this.MPJDPCIEBOM);
                break;
            case EGAME_GOODS_TYPE.LOBBY_BG:
                break;
            default:
                pGVar13 = this.CBCKNIIAEMG;
                UtilityClass.SetActiveSafe(pGVar13, true);
                pTVar7 = TableManager.Instance;
                var auStack_2f0_g = pTVar7.GetGoodsTable(this.CGGGCFPHIPA.mGoodsType);
                if ((0) < auStack_2f0_g.mReward_ResourceId)
                {
                    pTVar7 = TableManager.Instance;
                    var auStack_2f0_c = pTVar7.GetCommonRscInfo(auStack_2f0_g.mReward_ResourceId);
                    pUVar15 = this.NJHPCANBICL;
                    pUVar8 = UIUtilityClass.LoadAtlas(auStack_2f0_c.mRsc1);
                    pUVar15.atlas = pUVar8;
                    this.NJHPCANBICL.spriteName = auStack_2f0_c.mRsc1_Sprite;
                    pUVar14 = this.MKLOPPKJOPM;
                    pGVar11 = this.CGGGCFPHIPA.mItemCount;
                    pSVar9 = UtilityClass.StrFormat("x{0}", pGVar11.ToString());
                    pUVar14.text = pSVar9;
                    break;
                }
                break;
        }
        this.OLFKONOCDCO.text = String.Empty;
        if ((this.CGGGCFPHIPA.mMailType) == MAIL_TYPE.GMS_CUSTOM_MSG)
        {
            pSVar9 = this.CGGGCFPHIPA.mMsg;
        }
        else
        {
            pTVar7 = TableManager.Instance;
            pSVar9 = this.CGGGCFPHIPA.mDescId;
            BHHJNHCDMPF = Array.Empty<object>();
            pSVar9 = UtilityClass.StrFormat(pSVar9, BHHJNHCDMPF);
            pSVar9 = pTVar7.GetDescription(pSVar9);
        }
        bVar5 = string.IsNullOrEmpty(pSVar9);
        if (bVar5)
        {
            return;
        }
        iVar1 = this.CGGGCFPHIPA.mItemId;
        if ((iVar1) == (0x2ee1))
        {
            pUVar14 = this.OLFKONOCDCO;
            pTVar7 = TableManager.Instance;
            ppSVar12 = "letter_package_008_1";
        }
        else
        {
            pUVar14 = this.OLFKONOCDCO;
            if ((iVar1) != (0x2ee2))
            {
                if ((pUVar14) != (null))
                {
                    pUVar14.text = pSVar9;
                    return;
                }
            }
            pTVar7 = TableManager.Instance;
            ppSVar12 = "letter_package_008_2";
        }
        pSVar9 = pTVar7.GetDescription(ppSVar12);
        if ((pUVar14) != (null))
        {
            pUVar14.text = pSVar9;
            return;
        }
    }

    public void InsertToInven(RewardItemObj EOLKNNEFNDK)
    {
        int iVar1;
        UserInfo pUVar2;
        List<RewardItemObj.Item> this_00;
        int index;
        EquipmentObj GStack_368;
        CharacterObj GStack_320;

        this_00 = EOLKNNEFNDK.mReward_item_obj_list;
        index = 0;
        while (true)
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            switch (EOLKNNEFNDK.mItemType)
            {
                case EGAME_GOODS_TYPE.CHAR:
                    pUVar2 = UserInfo.Instance;
                    var auStack_198 = this_00[index];
                    var auStack_260 = auStack_198;
                    GStack_320 = auStack_260.mCharObj;
                    pUVar2.AddNewChar(GStack_320);
                    break;
                case EGAME_GOODS_TYPE.ITEM:
                    pUVar2 = UserInfo.Instance;
                    auStack_198 = this_00[index];
                    pUVar2.AddItemObj(auStack_198.mItemObj);
                    break;
                case EGAME_GOODS_TYPE.EQUIPMENT:
                    pUVar2 = UserInfo.Instance;
                    auStack_198 = this_00[index];
                    var auStack_260_1 = auStack_198.mEquipObj;
                    GStack_368 = auStack_260_1;
                    pUVar2.AddNewEquip(GStack_368);
                    break;
                case EGAME_GOODS_TYPE.COSTUME:
                    pUVar2 = UserInfo.Instance;
                    auStack_198 = this_00[index];
                    pUVar2.AddNewCostume(auStack_198.mCostumeObj);
                    break;
            }
            index = (index) + (1);
        }
        return;
    }

    public Action OpenRandomBox_Equip(List<EquipmentObj> CBGBLKOFLDJ, int IDMNGAEOCBB)
    {
        var equipList = CBGBLKOFLDJ;
        var index = IDMNGAEOCBB;
        Action action = null;
        if ((0) < (IDMNGAEOCBB))
        {
            var pOVar1 = this.OpenRandomBox_Equip(equipList, (IDMNGAEOCBB) + (-(1)));
            action = pOVar1;
        }
        return () =>
        {
            int iVar3;
            UIManager this_00;
            UI_Popup_Reward_Equip this_01;
            List<EquipmentObj> this_02;
            EquipmentObj GStack_d0;
            EquipmentObj GStack_88;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Equip) as UI_Popup_Reward_Equip;
            if ((action) == (null))
            {
                action = () =>
                {
                    Action this_00;
                    if ((this.ALENGOLELHN) == (null))
                    {
                        return;
                    }
                    this_00 = this.ALENGOLELHN;
                    this_00.Invoke();
                    return;
                };
            }
            this_02 = equipList;
            iVar3 = this_02.Count;
            GStack_88 = this_02[((iVar3) + (-(1))) - (index)];
            GStack_d0 = GStack_88;
            this_01.Init(GStack_d0, action);
            return;
        };
    }

    public Action OpenRandomBox_Item(List<RewardItemObj> MBMBBFNCLJO, int IDMNGAEOCBB)
    {
        var rewardList = MBMBBFNCLJO;
        var index = IDMNGAEOCBB;
        Action action = null;
        if ((0) < (IDMNGAEOCBB))
        {
            var pOVar1 = this.OpenRandomBox_Item(rewardList, (IDMNGAEOCBB) + (-(1)));
            action = pOVar1;
        }
        return () =>
        {
            UI_Popup_Reward pUVar1;
            int iVar3;
            UIManager this_00;
            UI_Popup_Reward this_01;
            TableManager pTVar4;
            string pSVar5;
            string GAFAKDPMIEG;
            List<RewardItemObj> this_03;
            RewardItemObj LDINNJBBFJJ;
            ItemTableStr GStack_1d8;
            RewardItemObj.Item GStack_188;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
            if ((action) == (null))
            {
                action = () =>
                {
                    Action this_00;
                    if ((this.ALENGOLELHN) == (null))
                    {
                        return;
                    }
                    this_00 = this.ALENGOLELHN;
                    this_00.Invoke();
                    return;
                };
            }
            this_03 = rewardList;
            iVar3 = this_03.Count;
            LDINNJBBFJJ = this_03[((iVar3) + (-(1))) - (index)];
            pTVar4 = TableManager.Instance;
            GStack_188 = LDINNJBBFJJ.mReward_item_obj_list[0];
            GStack_1d8 = pTVar4.GetItemInfo(GStack_188.mItemObj.mId);
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("letter_present_accept_01");
            pSVar5 = UtilityClass.StrFormat(pSVar5, GStack_1d8.mNameStr);
            pTVar4 = TableManager.Instance;
            GAFAKDPMIEG = pTVar4.GetDescription("letter_sys_007");
            this_01.Init(GAFAKDPMIEG, pSVar5, LDINNJBBFJJ, action, 0, string.Empty);
            return;
        };
    }

    public Action OpenRandomBox_ItemSimple(List<RewardItemObj> MBMBBFNCLJO, int IDMNGAEOCBB, bool JPINJGPMFGE)
    {
        var rewardList = MBMBBFNCLJO;
        var index = IDMNGAEOCBB;
        var fast = JPINJGPMFGE;
        Action action = null;
        if ((0) < (IDMNGAEOCBB))
        {
            var pOVar1 = this.OpenRandomBox_ItemSimple(rewardList, (IDMNGAEOCBB) + (-(1)), fast);
            action = pOVar1;
        }
        return () =>
        {
            int iVar2;
            UIManager this_00;
            UI_Popup_Reward_Simple this_01;
            List<RewardItemObj> this_02;
            RewardItemObj LDINNJBBFJJ;

            this_02 = rewardList;
            iVar2 = this_02.Count;
            LDINNJBBFJJ = this_02[((iVar2) + (-(1))) - (index)];
            this_00 = UIManager.Instance;
            if ((this_00) != (null))
            {
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Simple) as UI_Popup_Reward_Simple;
                this_01.Init(LDINNJBBFJJ, (fast) != (false), 0, action);
                return;
            }
        };
    }

    public Action OpenRandomBox(List<RewardItemObj> MBMBBFNCLJO, int IDMNGAEOCBB, bool JPINJGPMFGE)
    {
        var rewardList = MBMBBFNCLJO;
        var index = IDMNGAEOCBB;
        var fast = JPINJGPMFGE;
        Action action = null;
        if ((0) < (IDMNGAEOCBB))
        {
            var pOVar1 = this.OpenRandomBox(rewardList, (IDMNGAEOCBB) + (-(1)), fast);
            action = pOVar1;
        }
        return () =>
        {
            int iVar5;
            UIManager pUVar6;
            UI_Popup_Reward_Equip this_00;
            TableManager pTVar7;
            UI_Popup_Reward_Simple pUVar8;
            UI_Popup_Reward this_01;
            string pSVar9;
            string GAFAKDPMIEG;
            List<RewardItemObj.Item> this_02;
            List<RewardItemObj> this_03;
            RewardItemObj LDINNJBBFJJ;
            CharacterTableStr GStack_288;
            EquipmentObj GStack_1d0;

            this_03 = rewardList;
            iVar5 = this_03.Count;
            LDINNJBBFJJ = this_03[((iVar5) + (-(1))) - (index)];
            this_02 = LDINNJBBFJJ.mReward_item_obj_list;
            var uVar1 = LDINNJBBFJJ.mItemType;
            if ((uVar1) == EGAME_GOODS_TYPE.CHAR)
            {
                if ((action) == (null))
                {
                    action = () =>
                    {
                        Action this_00;
                        if ((this.ALENGOLELHN) == (null))
                        {
                            return;
                        }
                        this_00 = this.ALENGOLELHN;
                        this_00.Invoke();
                        return;
                    };
                }
                pTVar7 = TableManager.Instance;
                var auStack_188 = this_02[0];
                GStack_288 = pTVar7.GetCharacterTable(auStack_188.mCharObj.mID);
                if ((GStack_288.mMaterial_type) == (0))
                {
                    pUVar6 = UIManager.Instance;
                    this_01 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                    pTVar7 = TableManager.Instance;
                    if ((pTVar7) != (null))
                    {
                        pSVar9 = pTVar7.GetDescription("letter_present_accept_01");
                        pSVar9 = UtilityClass.StrFormat(pSVar9, GStack_288.mCharNameStr);
                        pTVar7 = TableManager.Instance;
                        GAFAKDPMIEG = pTVar7.GetDescription("letter_sys_007");
                        this_01.Init(GAFAKDPMIEG, pSVar9, LDINNJBBFJJ, action, 0, string.Empty);
                        return;
                    }
                }
                pUVar6 = UIManager.Instance;
                pUVar8 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Simple) as UI_Popup_Reward_Simple;
                pUVar8.Init(LDINNJBBFJJ, (fast) != (false), 0, action);
                return;
            }
            if ((uVar1) == EGAME_GOODS_TYPE.ITEM)
            {
                pUVar6 = UIManager.Instance;
                pUVar8 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Simple) as UI_Popup_Reward_Simple;
                pUVar8.Init(LDINNJBBFJJ, (fast) != (false), 0, action);
                return;
            }
            if ((uVar1) != EGAME_GOODS_TYPE.EQUIPMENT)
            {
                return;
            }
            pUVar6 = UIManager.Instance;
            this_00 = pUVar6.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward_Equip) as UI_Popup_Reward_Equip;
            if ((action) == (null))
            {
                action = () =>
                {
                    Action this_00;
                    if ((this.ALENGOLELHN) == (null))
                    {
                        return;
                    }
                    this_00 = this.ALENGOLELHN;
                    this_00.Invoke();
                    return;
                };
            }
            var auStack_188_1 = this_02[0];
            var GStack_288_1 = auStack_188_1.mEquipObj;
            GStack_1d0 = GStack_288_1;
            this_00.Init(GStack_1d0, action);
            return;
        };
    }

    public bool PackageRandomBoxCheck(int IFBHGDMGBEM)
    {
        string AACDGMKJPIM;
        bool bVar1;
        int iVar2;
        TableManager pTVar3;
        TableManager pTVar4;
        bool uVar7;
        List<RewardTableStr> this_00;
        TableManager this_01;
        CommonMessageBox this_02;
        string NIALLLEJJJA;
        int ICCHFBBAFKP;
        int ICCHFBBAFKP_00;
        int index;
        PackageStr GVar11;

        int uStack_108;
        int uStack_108_4;

        pTVar3 = TableManager.Instance;
        pTVar4 = TableManager.Instance;
        var auStack_100 = pTVar4.GetItemInfo(IFBHGDMGBEM);
        var GStack_70 = pTVar3.GetPackageTable(auStack_100.mPackageId);
        uVar7 = GStack_70.Equals(new PackageStr());
        if (!uVar7)
        {
            pTVar3 = TableManager.Instance;
            pTVar4 = TableManager.Instance;
            this_01 = TableManager.Instance;
            auStack_100 = this_01.GetItemInfo(IFBHGDMGBEM);
            GVar11 = pTVar4.GetPackageTable(auStack_100.mPackageId);
            var auStack_98 = GVar11.mRewards[0];
            this_00 = pTVar3.GetRewardTable(auStack_98.mRewardTableID);
            if ((this_00) == (null))
            {
                return false;
            }
            iVar2 = this_00.Count;
            if ((iVar2) < (1))
            {
                ICCHFBBAFKP = 0;
                uStack_108 = 0;
                uStack_108_4 = 0;
                ICCHFBBAFKP_00 = 0;
            }
            else
            {
                uStack_108 = 0;
                uStack_108_4 = 0;
                ICCHFBBAFKP_00 = 0;
                ICCHFBBAFKP = 0;
                index = 0;
                do
                {
                    var auStack_100_1 = this_00[index];
                    if ((auStack_100_1.mType) == EGAME_GOODS_TYPE.CHAR)
                    {
                        auStack_100_1 = this_00[index];
                        if ((ICCHFBBAFKP_00) < (auStack_100_1.mReward_value))
                        {
                            auStack_100_1 = this_00[index];
                            ICCHFBBAFKP_00 = auStack_100_1.mReward_value;
                        }
                    }
                    else if (auStack_100_1.mType == EGAME_GOODS_TYPE.EQUIPMENT)
                    {
                        pTVar3 = TableManager.Instance;
                        var auStack_98_1 = this_00[index];
                        var auStack_100_2 = pTVar3.GetEquipmentMainTable(auStack_98_1.mRewardID);
                        if ((auStack_100_2.mEquipmentType) == EQUIPMENT_TYPE.EQUIP)
                        {
                            auStack_100_1 = this_00[index];
                            if ((uStack_108_4) < (auStack_100_1.mReward_value))
                            {
                                auStack_100_1 = this_00[index];
                                uStack_108_4 = auStack_100_1.mReward_value;
                            }
                        }
                        else
                        {
                            auStack_100_1 = this_00[index];
                            if ((uStack_108) < (auStack_100_1.mReward_value))
                            {
                                auStack_100_1 = this_00[index];
                                uStack_108 = auStack_100_1.mReward_value;
                            }
                        }
                    }
                    else if (auStack_100_1.mType == EGAME_GOODS_TYPE.COSTUME && ICCHFBBAFKP < auStack_100_1.mReward_value)
                    {
                        auStack_100_1 = this_00[index];
                        ICCHFBBAFKP = auStack_100_1.mReward_value;
                    }
                    index = (index) + (1);
                    iVar2 = this_00.Count;
                } while ((index) < (iVar2));
            }
            bVar1 = UIUtilityClass.IsEnoughSlot(ICCHFBBAFKP_00);
            if (bVar1)
            {
                bVar1 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.EQUIP, uStack_108_4);
                if (bVar1)
                {
                    bVar1 = UIUtilityClass.IsEnoughEquipSlot(EQUIPMENT_TYPE.RELIC, uStack_108);
                    if (bVar1)
                    {
                        bVar1 = UIUtilityClass.IsEnoughCostumeSlot(ICCHFBBAFKP);
                        if (bVar1)
                        {
                            return false;
                        }
                        this_02 = CommonMessageBox.Instance;
                        pTVar3 = TableManager.Instance;
                        NIALLLEJJJA = pTVar3.GetDescription("shop0084");
                        AACDGMKJPIM = string.Empty;
                        this_02.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (JPJMAICOPIE) =>
                        {
                            ActionPack HOEKIKJFBFP;
                            bool bVar1;
                            TableManager this_00;
                            UIManager this_01;
                            ActionPack uStack_30;

                            if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                            {
                                this_00 = TableManager.Instance;
                                bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                                if (bVar1)
                                {
                                    this_01 = UIManager.Instance;
                                    this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                                    return;
                                }
                                uStack_30 = new();
                                Inlined.FUN_01c238e4(ref uStack_30, Goto.Type.Char, 2, 2);
                                HOEKIKJFBFP = uStack_30;
                                UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                            }
                            return;
                        });
                        return true;
                    }
                    else
                    {
                        this_02 = CommonMessageBox.Instance;
                        pTVar3 = TableManager.Instance;
                        NIALLLEJJJA = pTVar3.GetDescription("letter_sys_011");
                        AACDGMKJPIM = string.Empty;
                        this_02.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (JPJMAICOPIE) =>
                        {
                            ActionPack HOEKIKJFBFP;
                            bool bVar1;
                            TableManager this_00;
                            UIManager this_01;
                            ActionPack uStack_30;

                            if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                            {
                                this_00 = TableManager.Instance;
                                bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                                if (bVar1)
                                {
                                    this_01 = UIManager.Instance;
                                    this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                                    return;
                                }
                                uStack_30 = new();
                                Inlined.FUN_01c238e4(ref uStack_30, Goto.Type.Char, 2, 1);
                                HOEKIKJFBFP = uStack_30;
                                UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                            }
                            return;
                        });
                        return true;
                    }
                }
                else
                {
                    this_02 = CommonMessageBox.Instance;
                    pTVar3 = TableManager.Instance;
                    NIALLLEJJJA = pTVar3.GetDescription("letter_sys_008");
                    AACDGMKJPIM = string.Empty;
                    this_02.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (JPJMAICOPIE) =>
                    {
                        ActionPack HOEKIKJFBFP;
                        bool bVar1;
                        TableManager this_00;
                        UIManager this_01;
                        ActionPack uStack_30;

                        if ((JPJMAICOPIE) == (UI_MessageBox.Action.Yes))
                        {
                            this_00 = TableManager.Instance;
                            bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                            if (bVar1)
                            {
                                this_01 = UIManager.Instance;
                                this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                                return;
                            }
                            uStack_30 = new();
                            Inlined.FUN_01c238e4(ref uStack_30, Goto.Type.Char, 2, 0);
                            HOEKIKJFBFP = uStack_30;
                            UIUtilityClass.GotoScene(HOEKIKJFBFP, false, true, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                        }
                        return;
                    });
                    return true;
                }
            }
            else
            {
                this_02 = CommonMessageBox.Instance;
                pTVar3 = TableManager.Instance;
                NIALLLEJJJA = pTVar3.GetDescription("shop0011");
                AACDGMKJPIM = string.Empty;
                this_02.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (JPJMAICOPIE) =>
                {
                    UIManager this_00;
                    if ((JPJMAICOPIE) != (UI_MessageBox.Action.Yes))
                    {
                        return;
                    }
                    this_00 = UIManager.Instance;
                    this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Char);
                    return;
                });
                return true;
            }
        }
        else
        {
            return false;
        }
    }


}