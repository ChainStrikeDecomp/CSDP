using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_TrainingMissionSlot : MonoBehaviour
{
    private const float ICEPPBNHEPG = 0.85f;
    private Transform JJMOAMBLDHO;
    private GameObject[] FAJGKLFJAJG;
    private GameObject IODMNFKKKOA;
    private GameObject ALELGHCPNDK;
    private UISprite BOFIIONMADP;
    private GameObject JJHHAOHHDGH;
    private UISprite CNBHHMBNBEI;
    private UISprite[] HIGCGIBOONJ;
    private UISprite NHBMBBHEGJB;
    private UILabel IOKICOGLBEI;
    private UISprite BEHAJPBFNOJ;
    private UISprite JJGGFDCJBLC;
    private UILabel LKMFMANCHEM;
    private GameObject HOJCNILPFNP;
    private UILabel OLMBLJBLFMB;
    private UILabel AIDHFGDGCFK;
    private GameObject HMAOCDGNEBF;
    private UISprite HJHECPGFAPK;
    private GameObject HMANGFGCBGM;
    private UISprite BKEPIIAKCJM;
    private UISprite[] OFEHPHJBMIJ;
    private UISprite PCCDDJCPFOC;
    private UILabel GPALIIHGNAH;
    private UISprite FHNMDKJFFMN;
    private UILabel LODOKKEJMJI;
    private UILabel DBBFBDBGKMB;
    private UILabel NMFDIFDPNDO;
    private GameDefine.TrainingMissionInfo JHKHEGDLCAG;

    private enum State : byte
    {
        ENABLE = 0,
        COMPLETE = 1,
        STATE_MAX = 2
    }

    public void Awake()
    {
        Transform pTVar1;
        GameObject[] pGVar2;
        GameObject pGVar3;
        UISprite pUVar6;
        UILabel pUVar7;
        UIButton pUVar9;
        TableManager this_01;
        string pSVar10;
        int uVar11;
        UISprite[] pUVar12;
        int uStack_68;
        int uStack_64;

        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pGVar2 = new GameObject[2];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Enable");
        pGVar3 = pTVar1.gameObject;
        pGVar2[0] = pGVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Complete");
        pGVar3 = pTVar1.gameObject;
        pGVar2[1] = pGVar3;
        this.FAJGKLFJAJG = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Enable/Group_Reward/Btn");
        pGVar3 = pTVar1.gameObject;
        this.IODMNFKKKOA = pGVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Enable/Group_Reward/Reward/Item");
        pGVar3 = pTVar1.gameObject;
        this.ALELGHCPNDK = pGVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Enable/Group_Reward/Reward/Item/Item");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.BOFIIONMADP = pUVar6;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Enable/Group_Reward/Reward/Char");
        pGVar3 = pTVar1.gameObject;
        this.JJHHAOHHDGH = pGVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Enable/Group_Reward/Reward/Char/Portrait");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.CNBHHMBNBEI = pUVar6;
        uVar11 = 0;
        while (true)
        {
            if ((this.HIGCGIBOONJ.Length) <= (uVar11))
            {
                break;
            }
            pUVar12 = this.HIGCGIBOONJ;
            pTVar1 = this.JJMOAMBLDHO;
            uStack_64 = uVar11;
            pSVar10 = UtilityClass.StrFormat("Group_Enable/Group_Reward/Reward/Char/GradeGroup/Grade{0}", uStack_64);
            pTVar1 = pTVar1.Find(pSVar10);
            pUVar6 = pTVar1.GetComponent<UISprite>();
            var lVar5 = uVar11;
            uVar11 = (uVar11) + (1);
            pUVar12[lVar5] = pUVar6;
        }
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Enable/Group_Reward/Reward/Char/Moverange");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.NHBMBBHEGJB = pUVar6;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Enable/Group_Reward/Label_Item");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        this.IOKICOGLBEI = pUVar7;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Enable/Group_Gauge/Gauge");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.BEHAJPBFNOJ = pUVar6;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Enable/Group_Gauge/Icon");
        pUVar6 = pTVar1.GetComponent<UISprite>();
        this.JJGGFDCJBLC = pUVar6;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Enable/Group_Gauge/Count/Label");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        this.LKMFMANCHEM = pUVar7;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Enable/Group_Gauge/Gauge_Full");
        if ((pTVar1) != (null))
        {
            pGVar3 = pTVar1.gameObject;
            this.HOJCNILPFNP = pGVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Enable/NormalText/Label_Tit");
            pUVar7 = pTVar1.GetComponent<UILabel>();
            this.OLMBLJBLFMB = pUVar7;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Enable/NormalText/Label_Sub");
            pUVar7 = pTVar1.GetComponent<UILabel>();
            this.AIDHFGDGCFK = pUVar7;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Complete/Group_Reward/Reward/Item");
            pGVar3 = pTVar1.gameObject;
            this.HMAOCDGNEBF = pGVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Complete/Group_Reward/Reward/Item/Item");
            pUVar6 = pTVar1.GetComponent<UISprite>();
            this.HJHECPGFAPK = pUVar6;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Complete/Group_Reward/Reward/Char");
            pGVar3 = pTVar1.gameObject;
            this.HMANGFGCBGM = pGVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Complete/Group_Reward/Reward/Char/Portrait");
            pUVar6 = pTVar1.GetComponent<UISprite>();
            this.BKEPIIAKCJM = pUVar6;
            uVar11 = 0;
            while (true)
            {
                if ((this.OFEHPHJBMIJ.Length) <= (uVar11))
                {
                    break;
                }
                pUVar12 = this.OFEHPHJBMIJ;
                pTVar1 = this.JJMOAMBLDHO;
                uStack_68 = uVar11;
                pSVar10 = UtilityClass.StrFormat("Group_Complete/Group_Reward/Reward/Char/GradeGroup/Grade{0}", uStack_68);
                pTVar1 = pTVar1.Find(pSVar10);
                pUVar6 = pTVar1.GetComponent<UISprite>();
                var lVar5 = uVar11;
                uVar11 = (uVar11) + (1);
                pUVar12[lVar5] = pUVar6;
            }
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Complete/Group_Reward/Reward/Char/Moverange");
            pUVar6 = pTVar1.GetComponent<UISprite>();
            this.PCCDDJCPFOC = pUVar6;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Complete/Group_Reward/Label_Item");
            if ((pTVar1) != (null))
            {
                pUVar7 = pTVar1.GetComponent<UILabel>();
                this.GPALIIHGNAH = pUVar7;
                pTVar1 = this.JJMOAMBLDHO.Find("Group_Complete/Group_Gauge/Icon");
                pUVar6 = pTVar1.GetComponent<UISprite>();
                this.FHNMDKJFFMN = pUVar6;
                pTVar1 = this.JJMOAMBLDHO.Find("Group_Complete/Group_Gauge/Count/Label");
                pUVar7 = pTVar1.GetComponent<UILabel>();
                this.LODOKKEJMJI = pUVar7;
                pTVar1 = this.JJMOAMBLDHO.Find("Group_Complete/NormalText/Label_Tit");
                pUVar7 = pTVar1.GetComponent<UILabel>();
                this.DBBFBDBGKMB = pUVar7;
                pTVar1 = this.JJMOAMBLDHO.Find("Group_Complete/NormalText/Label_Sub");
                if ((pTVar1) != (null))
                {
                    pUVar7 = pTVar1.GetComponent<UILabel>();
                    this.NMFDIFDPNDO = pUVar7;
                    pUVar9 = this.IODMNFKKKOA.GetComponent<UIButton>();
                    var GKMEFHBPPKM = pUVar9.onClick;
                    EventDelegate.Set(GKMEFHBPPKM, this.ClickGet);
                    pTVar1 = this.JJMOAMBLDHO.Find("Group_Complete/Group_Reward/Clear/Label_Clear");
                    pUVar7 = pTVar1.GetComponent<UILabel>();
                    this_01 = TableManager.Instance;
                    if ((this_01) != (null))
                    {
                        pSVar10 = this_01.GetDescription("training_mission_0008");
                        if ((pUVar7) != (null))
                        {
                            pUVar7.text = pSVar10;
                            return;
                        }
                    }
                }
            }
        }
    }

    public UI_TrainingMissionSlot()
    {
        UISprite[] pUVar1;

        pUVar1 = new UISprite[6];
        this.HIGCGIBOONJ = pUVar1;
        pUVar1 = new UISprite[6];
        this.OFEHPHJBMIJ = pUVar1;
        return;
    }

    public void ClickGet()
    {
        int iVar1;
        int DACPJPKFMAG;
        UserInfo this_00;
        CommonMessageBox this_01;
        TableManager this_02;
        string NIALLLEJJJA;
        string ppSVar2;
        UserInfoObj GStack_f8;

        iVar1 = this.JHKHEGDLCAG.mStr.mOpenValue;
        this_00 = UserInfo.Instance;
        GStack_f8 = this_00.UserInfoObj;
        if ((GStack_f8.mLevel) < (iVar1))
        {
            this_01 = CommonMessageBox.Instance;
            this_02 = TableManager.Instance;
            ppSVar2 = "training_mission_0009";
        }
        else if ((this.JHKHEGDLCAG).mIsComplete == false)
        {
            this_01 = CommonMessageBox.Instance;
            this_02 = TableManager.Instance;
            ppSVar2 = "training_mission_0003";
        }
        else
        {
            if ((this.JHKHEGDLCAG.mIsGetReward) == (false))
            {
                DACPJPKFMAG = this.JHKHEGDLCAG.mStr.mId;
                Quest.Manager.ReqReward(DACPJPKFMAG, string.Empty);
                return;
            }
            this_01 = CommonMessageBox.Instance;
            this_02 = TableManager.Instance;
            ppSVar2 = "training_mission_0004";
        }
        NIALLLEJJJA = this_02.GetDescription(ppSVar2);
        if ((this_01) != (null))
        {
            this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        }
    }

    public void Set(TrainingMissionInfo PHCIOFDAIAM)
    {
        bool bVar1;
        GameObject[] pGVar3;
        GameObject pGVar4;
        bool cVar5;

        this.JHKHEGDLCAG = PHCIOFDAIAM;
        pGVar3 = this.FAJGKLFJAJG;
        pGVar4 = pGVar3[0];
        bVar1 = this.JHKHEGDLCAG.mIsGetReward;
        UtilityClass.SetActiveSafe(pGVar4, (bVar1) == (false));
        pGVar3 = this.FAJGKLFJAJG;
        UtilityClass.SetActiveSafe(pGVar3[1], this.JHKHEGDLCAG.mIsGetReward);
        pGVar4 = this.IODMNFKKKOA;
        if ((this.JHKHEGDLCAG.mIsGetReward) == (false))
        {
            cVar5 = this.JHKHEGDLCAG.mIsComplete;
        }
        else
        {
            cVar5 = false;
        }
        UtilityClass.SetActiveSafe(pGVar4, (cVar5) != false);
        if ((this.JHKHEGDLCAG.mIsGetReward) != (false))
        {
            this.SetComplete();
            return;
        }
        this.SetEnable();
        return;
    }

    public void SetComplete()
    {
        bool bVar3;
        int BNIBFABJFMI;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        TableManager pTVar4;
        List<RewardTableStr> this_00;
        string pSVar5;
        UIAtlas LNENGBAHBKI;
        UISprite[] pUVar8;
        UILabel pUVar9;
        UISprite pUVar10;
        int uVar11;
        GameObject pGVar12;
        CharRscTableStr GStack_258;
        CharacterTableStr GStack_1d0;
        CharacterTableStr GStack_118;

        pTVar4 = TableManager.Instance;
        this_00 = pTVar4.GetRewardTable(this.JHKHEGDLCAG.mStr.mRewardId);
        var GStack_1d0_00 = this_00[0];
        pGVar12 = this.HMAOCDGNEBF;
        UtilityClass.SetActiveSafe(pGVar12, GStack_1d0_00.mType != EGAME_GOODS_TYPE.CHAR);
        UtilityClass.SetActiveSafe(this.HMANGFGCBGM, GStack_1d0_00.mType == EGAME_GOODS_TYPE.CHAR);
        if (GStack_1d0_00.mType == EGAME_GOODS_TYPE.CHAR)
        {
            pTVar4 = TableManager.Instance;
            GStack_1d0 = pTVar4.GetCharacterTable(GStack_1d0_00.mRewardID);
            GStack_118 = GStack_1d0;
            pTVar4 = TableManager.Instance;
            BNIBFABJFMI = Inlined.FUN_01a25718(GStack_118);
            GStack_258 = pTVar4.GetCharResourceTable(BNIBFABJFMI);
            pUVar10 = this.BKEPIIAKCJM;
            UIUtilityClass.SetSprite(GStack_258.mPortraitSprite, pUVar10);
            pTVar4 = TableManager.Instance;
            OMFLOJFMKNO = pTVar4.GetAttackRangeType(GStack_118.mAttackRangeTableID);
            pSVar5 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, EPARTY_TYPE.USER, false);
            pGVar12 = this.PCCDDJCPFOC.gameObject;
            bVar3 = pSVar5.Equals(string.Empty);
            UtilityClass.SetActiveSafe(pGVar12, !bVar3);
            this.PCCDDJCPFOC.spriteName = pSVar5;
            uVar11 = 0;
            while (true)
            {
                bVar3 = GStack_118.mIsAwaken;
                if ((this.OFEHPHJBMIJ.Length) <= (uVar11))
                {
                    break;
                }
                pUVar8 = this.OFEHPHJBMIJ;
                pUVar10 = pUVar8[uVar11];
                pSVar5 = UIUtilityClass.GetSpriteName_Grade((bVar3) != (false));
                pUVar10.spriteName = pSVar5;
                pUVar8 = this.OFEHPHJBMIJ;
                pGVar12 = pUVar8[uVar11].gameObject;
                var bVar2 = GStack_118.mGrade;
                UtilityClass.SetActiveSafe(pGVar12, (uVar11) < (bVar2));
                uVar11 = (uVar11) + (1);
            }
        }
        else
        {
            var rsc = 0;
            if ((GStack_1d0_00.mType) == (EGAME_GOODS_TYPE.ITEM))
            {
                pTVar4 = TableManager.Instance;
                var GStack_1d0_01 = pTVar4.GetItemInfo(GStack_1d0_00.mRewardID);
                rsc = GStack_1d0_01.mCommonRscTableId;
            }
            else
            {
                pTVar4 = TableManager.Instance;
                var GStack_1d0_01 = pTVar4.GetGoodsTable(GStack_1d0_00.mType);
                rsc = GStack_1d0_01.mReward_ResourceId;
            }
            pTVar4 = TableManager.Instance;
            var GStack_258_00 = pTVar4.GetCommonRscInfo(rsc);
            pUVar10 = this.HJHECPGFAPK;
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_258_00.mRsc1);
            pUVar10.atlas = LNENGBAHBKI;
            this.HJHECPGFAPK.spriteName = GStack_258_00.mRsc1_Sprite;
        }
        pUVar9 = this.GPALIIHGNAH;
        pSVar5 = UtilityClass.StrFormat("x{0}", GStack_1d0_00.mReward_value);
        pUVar9.text = pSVar5;
        this.FHNMDKJFFMN.spriteName = this.JHKHEGDLCAG.mStr.mIconSprite;
        pUVar9 = this.LODOKKEJMJI;
        pSVar5 = UtilityClass.StrFormat("{0}/{0}", this.JHKHEGDLCAG.mStr.mConditionValue);
        if ((pUVar9) != (null))
        {
            pUVar9.text = pSVar5;
            this.DBBFBDBGKMB.text = this.JHKHEGDLCAG.mStr.mTitleDesc;
            if ((this.NMFDIFDPNDO) != (null))
            {
                this.NMFDIFDPNDO.text = this.JHKHEGDLCAG.mStr.mSubTitleDesc;
                return;
            }
        }
    }

    public void SetEnable()
    {
        int piVar1;
        int iVar2;
        int iVar3;
        bool bVar6;
        int BNIBFABJFMI;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        TableManager pTVar7;
        List<RewardTableStr> this_00;
        string pSVar8;
        UIAtlas LNENGBAHBKI;
        UISprite[] pUVar11;
        UILabel pUVar12;
        UISprite pUVar13;
        int uVar14;
        GameObject pGVar15;
        float fVar16;
        CharRscTableStr GStack_268;
        RewardTableStr GStack_1e0;
        CharacterTableStr GStack_128;

        pTVar7 = TableManager.Instance;
        this_00 = pTVar7.GetRewardTable(this.JHKHEGDLCAG.mStr.mRewardId);
        GStack_1e0 = this_00[0];
        iVar2 = this.JHKHEGDLCAG.mValue;
        if ((iVar2) < (1))
        {
            fVar16 = iVar2;
        }
        else
        {
            iVar3 = this.JHKHEGDLCAG.mStr.mConditionValue;
            fVar16 = Mathf.Min((iVar2) / (iVar3), 1.0f);
        }
        pGVar15 = this.ALELGHCPNDK;
        UtilityClass.SetActiveSafe(pGVar15, (GStack_1e0.mType) != EGAME_GOODS_TYPE.CHAR);
        UtilityClass.SetActiveSafe(this.JJHHAOHHDGH, (GStack_1e0.mType) == EGAME_GOODS_TYPE.CHAR);
        if ((GStack_1e0.mType) == (EGAME_GOODS_TYPE.CHAR))
        {
            pTVar7 = TableManager.Instance;
            var GStack_1e0_00 = pTVar7.GetCharacterTable(GStack_1e0.mRewardID);
            GStack_128 = GStack_1e0_00;
            pTVar7 = TableManager.Instance;
            BNIBFABJFMI = Inlined.FUN_01a25718(GStack_128);
            GStack_268 = pTVar7.GetCharResourceTable(BNIBFABJFMI);
            pUVar13 = this.CNBHHMBNBEI;
            UIUtilityClass.SetSprite(GStack_268.mPortraitSprite, pUVar13);
            pTVar7 = TableManager.Instance;
            OMFLOJFMKNO = pTVar7.GetAttackRangeType(GStack_128.mAttackRangeTableID);
            pSVar8 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, EPARTY_TYPE.USER, false);
            pGVar15 = this.NHBMBBHEGJB.gameObject;
            bVar6 = pSVar8.Equals(string.Empty);
            UtilityClass.SetActiveSafe(pGVar15, !bVar6);
            this.NHBMBBHEGJB.spriteName = pSVar8;
            uVar14 = 0;
            while (true)
            {
                bVar6 = GStack_128.mIsAwaken;
                if ((this.HIGCGIBOONJ.Length) <= (uVar14))
                {
                    break;
                }
                pUVar11 = this.HIGCGIBOONJ;
                pUVar13 = pUVar11[uVar14];
                pSVar8 = UIUtilityClass.GetSpriteName_Grade((bVar6) != (false));
                pUVar13.spriteName = pSVar8;
                pUVar11 = this.HIGCGIBOONJ;
                pGVar15 = pUVar11[uVar14].gameObject;
                var bVar5 = GStack_128.mGrade;
                UtilityClass.SetActiveSafe(pGVar15, (uVar14) < (bVar5));
                uVar14 = (uVar14) + (1);
            }
        }
        else
        {
            var rsc = 0;
            if ((GStack_1e0.mType) == (EGAME_GOODS_TYPE.ITEM))
            {
                pTVar7 = TableManager.Instance;
                var GStack_1e0_00 = pTVar7.GetItemInfo(GStack_1e0.mRewardID);
                rsc = GStack_1e0_00.mCommonRscTableId;
            }
            else
            {
                pTVar7 = TableManager.Instance;
                var GStack_1e0_00 = pTVar7.GetGoodsTable(GStack_1e0.mType);
                rsc = GStack_1e0_00.mReward_ResourceId;
            }
            pTVar7 = TableManager.Instance;
            var GStack_268_00 = pTVar7.GetCommonRscInfo(rsc);
            pUVar13 = this.BOFIIONMADP;
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_268_00.mRsc1);
            pUVar13.atlas = LNENGBAHBKI;
            this.BOFIIONMADP.spriteName = GStack_268_00.mRsc1_Sprite;
        }
        pUVar12 = this.IOKICOGLBEI;
        pSVar8 = UtilityClass.StrFormat("X {0}", GStack_1e0.mReward_value);
        pUVar12.text = pSVar8;
        this.BEHAJPBFNOJ.fillAmount = (fVar16) * (0.85f);
        this.JJGGFDCJBLC.spriteName = this.JHKHEGDLCAG.mStr.mIconSprite;
        pUVar13 = this.JJGGFDCJBLC;
        UIUtilityClass.SetTextImageSprite(pUVar13);
        pSVar8 = "{0}/{1}";
        pUVar12 = this.LKMFMANCHEM;
        piVar1 = this.JHKHEGDLCAG.mStr.mConditionValue;
        if ((this.JHKHEGDLCAG.mValue) <= (this.JHKHEGDLCAG.mStr.mConditionValue))
        {
            piVar1 = this.JHKHEGDLCAG.mValue;
        }
        pSVar8 = UtilityClass.StrFormat_1(pSVar8, piVar1, this.JHKHEGDLCAG.mStr.mConditionValue);
        pUVar12.text = pSVar8;
        UtilityClass.SetActiveSafe(this.HOJCNILPFNP, this.JHKHEGDLCAG.mIsComplete);
        this.OLMBLJBLFMB.text = this.JHKHEGDLCAG.mStr.mTitleDesc;
        if ((this.AIDHFGDGCFK) != (null))
        {
            this.AIDHFGDGCFK.text = this.JHKHEGDLCAG.mStr.mSubTitleDesc;
            return;
        }
    }
}