using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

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
        byte bVar1;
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

    private void ClickGet()
    {
        throw new NotImplementedException();
    }

    public String GetTimeString(long JJNPIIGKIGM)
    {
        throw new NotImplementedException();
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


}