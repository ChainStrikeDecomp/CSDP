using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_CollectionStorySlot : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private UILabel HMGMLAPEKHK;
    private GameObject OAPCGHNCEBJ;
    private CharPortrait[] GJIMFJJDMGE;
    private UISprite BCLALINODKO;
    private UILabel IHEBNLFCBGK;
    private GameObject CDGNLNPENGI;
    private UIButton KIOJCFGNONG;
    private UIButton MLIAOKKNBIG;
    private int LAKCHBIFDOA;
    private GameObject LFEOMOLLPPE;
    private GameDefine.CollectionStoryStr KEJOBOIHDOJ;
    private GameDefine.CharCollectionStoryObj KBIKKAHPMCF;

    private class CharPortrait : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private GameObject OAPCGHNCEBJ;
        private GameObject[] PMOLNNEONDE;
        private GameObject[] DFNLIHPOEKD;
        private UISprite ADPGKHJFOIO;
        private GameObject LPMAADBCPKP;

        public void Awake()
        {
            int uVar1;
            Transform pTVar2;
            GameObject pGVar3;
            object pOVar4;
            string pSVar5;
            UISprite pUVar8;
            int uVar9;
            GameObject[] pGVar10;
            int uStack_58;
            int uStack_54;

            pTVar2 = this.transform;
            this.JJMOAMBLDHO = pTVar2;
            pTVar2 = pTVar2.Find("Portrait_Finish");
            pGVar3 = pTVar2.gameObject;
            this.OAPCGHNCEBJ = pGVar3;
            uVar9 = 0;
            do
            {
                pGVar10 = this.PMOLNNEONDE;
                pTVar2 = this.JJMOAMBLDHO;
                uStack_54 = uVar9;
                pOVar4 = uStack_54.ToString();
                pSVar5 = UtilityClass.StrFormat("Portrait_Bg/GradeGroup_Birth/Grade{0}", pOVar4);
                pTVar2 = pTVar2.Find(pSVar5);
                pGVar3 = pTVar2.gameObject;
                pGVar10[uVar9] = pGVar3;
                pGVar10 = this.DFNLIHPOEKD;
                pTVar2 = this.JJMOAMBLDHO;
                uStack_58 = uVar9;
                pOVar4 = uStack_58.ToString();
                pSVar5 = UtilityClass.StrFormat("Portrait_Bg/GradeGroup_Awaken/Grade{0}", pOVar4);
                pTVar2 = pTVar2.Find(pSVar5);
                pGVar3 = pTVar2.gameObject;
                uVar1 = (uVar9) + (1);
                pGVar10[uVar9] = pGVar3;
                uVar9 = uVar1;
            } while ((uVar1) != (6));
            pTVar2 = this.JJMOAMBLDHO.Find("Portrait_Bg/Cha");
            pUVar8 = pTVar2.GetComponent<UISprite>();
            this.ADPGKHJFOIO = pUVar8;
            pTVar2 = this.JJMOAMBLDHO.Find("Portrait_Bg/Dim");
            if ((pTVar2) != (null))
            {
                pGVar3 = pTVar2.gameObject;
                this.LPMAADBCPKP = pGVar3;
                return;
            }
        }

        public CharPortrait()
        {
            GameObject[] pGVar1;
            pGVar1 = new GameObject[6];
            this.PMOLNNEONDE = pGVar1;
            pGVar1 = new GameObject[6];
            this.DFNLIHPOEKD = pGVar1;
        }

        public void SetData(int KKANDMEGDON, CharCollectionStoryObj MCFMLKDLNLF)
        {
            bool bVar2;
            int BNIBFABJFMI;
            UserInfo this_00;
            List<int> this_01;
            TableManager pTVar3;
            List<CharacterTableStr> this_02;
            GameObject[] pGVar6;
            uint uVar7;
            GameObject pGVar8;
            UISprite AFGHGGHIJIN;
            CharacterTableStr GStack_118;

            this_00 = UserInfo.Instance;
            this_01 = this_00.GetCollectionGroupList();
            bVar2 = this_01.Contains(KKANDMEGDON);
            pTVar3 = TableManager.Instance;
            this_02 = pTVar3.GetCharacterTableListByGroupId(KKANDMEGDON);
            var auStack_1d0 = this_02.Find((CharacterTableStr LGMPNDOONNL) =>
            {
                if ((LGMPNDOONNL.mBorn_grade) == (LGMPNDOONNL.mGrade))
                {
                    return (LGMPNDOONNL.mIsAwaken) == (false);
                }
                return false;
            });
            GStack_118 = auStack_1d0;
            pGVar8 = this.OAPCGHNCEBJ;
            UtilityClass.SetActiveSafe(pGVar8, (MCFMLKDLNLF.mState == (1)) && (bVar2));
            uVar7 = 0;
            while (true)
            {
                var bVar1 = GStack_118.mGrade;
                if ((this.PMOLNNEONDE.Length) <= (uVar7))
                {
                    pTVar3 = TableManager.Instance;
                    BNIBFABJFMI = Inlined.FUN_01a25718(GStack_118);
                    var auStack_1d0_00 = pTVar3.GetCharResourceTable(BNIBFABJFMI);
                    AFGHGGHIJIN = this.ADPGKHJFOIO;
                    UIUtilityClass.SetSprite(auStack_1d0_00.mPortraitSprite, AFGHGGHIJIN);
                    pGVar8 = this.LPMAADBCPKP;
                    UtilityClass.SetActiveSafe(pGVar8, !bVar2);
                    return;
                }
                pGVar6 = this.PMOLNNEONDE;
                if ((pGVar6.Length) <= (uVar7))
                {
                    break;
                }
                pGVar8 = pGVar6[uVar7];
                UtilityClass.SetActiveSafe(pGVar8, (uVar7) < (bVar1));
                pGVar6 = this.DFNLIHPOEKD;
                UtilityClass.SetActiveSafe(pGVar6[uVar7], false);
                uVar7 = (uVar7) + (1);
            }
        }
    }

    public void Awake()
    {
        bool bVar2;
        Transform pTVar3;
        UILabel pUVar4;
        GameObject pGVar5;
        CharPortrait[] pUVar6;
        CharPortrait pUVar7;
        UISprite pUVar10;
        UIButton pUVar11;
        UIManager this_00;
        UI_Collection x;
        TableManager pTVar13;
        string pSVar14;
        List<EventDelegate> pLVar15;

        pTVar3 = this.transform;
        this.JJMOAMBLDHO = pTVar3;
        pTVar3 = pTVar3.Find("Acc_Icon/Label_Tit");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar4;
        pTVar3 = this.JJMOAMBLDHO.Find("Acc_Icon/Label_Tit/Finish");
        pGVar5 = pTVar3.gameObject;
        this.OAPCGHNCEBJ = pGVar5;
        pUVar6 = new CharPortrait[4];
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Cha1");
        pGVar5 = pTVar3.gameObject;
        pUVar7 = pGVar5.AddComponent<CharPortrait>();
        pUVar6[0] = pUVar7;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Cha2");
        pGVar5 = pTVar3.gameObject;
        pUVar7 = pGVar5.AddComponent<CharPortrait>();
        pUVar6[1] = pUVar7;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Cha3");
        pGVar5 = pTVar3.gameObject;
        pUVar7 = pGVar5.AddComponent<CharPortrait>();
        pUVar6[2] = pUVar7;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Cha4");
        pGVar5 = pTVar3.gameObject;
        pUVar7 = pGVar5.AddComponent<CharPortrait>();
        pUVar6[3] = pUVar7;
        this.GJIMFJJDMGE = pUVar6;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Reward/Label_Item/Icon");
        pUVar10 = pTVar3.GetComponent<UISprite>();
        this.BCLALINODKO = pUVar10;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Reward/Label_Item");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.IHEBNLFCBGK = pUVar4;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Reward/Label_Ing");
        pGVar5 = pTVar3.gameObject;
        this.CDGNLNPENGI = pGVar5;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Reward/Btn_Clear");
        pUVar11 = pTVar3.GetComponent<UIButton>();
        this.KIOJCFGNONG = pUVar11;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Reward/Btn_Story");
        pUVar11 = pTVar3.GetComponent<UIButton>();
        this.MLIAOKKNBIG = pUVar11;
        pLVar15 = this.KIOJCFGNONG.onClick;
        EventDelegate.Set(pLVar15, ClearAction);
        pLVar15 = this.MLIAOKKNBIG.onClick;
        EventDelegate.Set(pLVar15, StoryAction);
        this_00 = UIManager.Instance;
        x = this_00.GetCurrentMainUI() as UI_Collection;
        bVar2 = x != null;
        if (bVar2)
        {
            this.LFEOMOLLPPE = x.mGoStoryBg;
        }
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Reward/Label_Ing");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("achievement_btn_0004");
        pUVar4.text = pSVar14;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Reward/Btn_Clear/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        if ((pTVar13) != (null))
        {
            pSVar14 = pTVar13.GetDescription("selectstage_0016");
            pUVar4.text = pSVar14;
            pTVar3 = this.JJMOAMBLDHO.Find("Group_Reward/Btn_Story/Background/Label");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            pTVar13 = TableManager.Instance;
            if ((pTVar13) != (null))
            {
                pSVar14 = pTVar13.GetDescription("collection_btn_0008");
                if ((pUVar4) != (null))
                {
                    pUVar4.text = pSVar14;
                    return;
                }
            }
        }
    }

    public void ClearAction()
    {
        int LHBAHINPNEM;
        CommonMessageBox this_00;
        NetworkManager this_01;
        HttpData_CollectionStoryReward BMNGCPCMGPJ;

        if (((this.KBIKKAHPMCF.mId) == (this.KEJOBOIHDOJ.mId)) && ((this.KBIKKAHPMCF.mState) == (0)))
        {
            this_01 = NetworkManager.Instance;
            LHBAHINPNEM = this.KBIKKAHPMCF.mId;
            BMNGCPCMGPJ = new(LHBAHINPNEM);
            this_01.SendPacket<HttpData_CollectionStoryReward>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
            {
                bool bVar3;
                UserInfo pUVar4;
                Dictionary<string, object> GDCDAPAAKAG;
                UIManager pUVar5;
                UI_Popup_Reward this_00;
                TableManager this_01;
                string GAFAKDPMIEG;
                UI_Collection this_02;
                RewardItemObj EOLKNNEFNDK;

                pUVar4 = UserInfo.Instance;
                pUVar4.SetCollectionStory(KPKFOPLHEJN);
                GDCDAPAAKAG = KPKFOPLHEJN["reward_item"] as Dictionary<string, object>;
                EOLKNNEFNDK = ServerObjectParser.ParseRewardItemObj(GDCDAPAAKAG, false);
                this.InsertToInven(EOLKNNEFNDK);
                pUVar4 = UserInfo.Instance;
                pUVar4.ReceiveCollectionStoryReward();
                pUVar5 = UIManager.Instance;
                this_00 = pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                this_01 = TableManager.Instance;
                GAFAKDPMIEG = this_01.GetDescription("quest_btn_0003");
                this_00.Init(GAFAKDPMIEG, string.Empty, EOLKNNEFNDK, () => { }, 0, string.Empty);
                this.SetData(this.LAKCHBIFDOA);
                pUVar5 = UIManager.Instance;
                this_02 = pUVar5.GetCurrentMainUI() as UI_Collection;
                bVar3 = this_02 != null;
                if (!(bVar3))
                {
                    return;
                }
                if ((this_02) != (null))
                {
                    this_02.SetBadge();
                    return;
                }
            }, true);
            return;
        }
        this_00 = CommonMessageBox.Instance;
        this_00.ShowDebug("ë³´ì??ì?? ë°?ì?? ì?? ì??ì?µë??ë?¤", string.Empty);
        return;
    }

    public void StoryAction()
    {
        int ONFEJCNFMCD;
        bool bVar1;
        CommonMessageBox this_01;
        GameObject x;
        GameObject BGPFPBHEKJL;

        if (((this.KBIKKAHPMCF.mId) == (this.KEJOBOIHDOJ.mId)) && ((this.KBIKKAHPMCF.mState) == (1)))
        {
            x = this.LFEOMOLLPPE;
            bVar1 = x != null;
            if (bVar1)
            {
                BGPFPBHEKJL = this.LFEOMOLLPPE;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            }
            ONFEJCNFMCD = this.KEJOBOIHDOJ.mScenarioId;
            Story.Manager.ShowDirect(ONFEJCNFMCD, Story.Enum.MainType.Book, () =>
            {
                bool bVar1;
                GameObject BGPFPBHEKJL;
                GameObject x;

                x = this.LFEOMOLLPPE;
                bVar1 = x != null;
                if (bVar1)
                {
                    BGPFPBHEKJL = this.LFEOMOLLPPE;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                    return;
                }
                return;
            });
            return;
        }
        this_01 = CommonMessageBox.Instance;
        this_01.ShowDebug("ì?´ì?¼ê¸°ë¥¼ ì?´ ì?? ì??ì?µë??ë?¤", string.Empty);
        return;
    }

    public void SetData(int FGNBLEPEEJI)
    {
        int iVar1;
        int iVar2;
        bool bVar3;
        TableManager pTVar4;
        List<CollectionStoryStr> this_00;
        UserInfo this_01;
        List<CharCollectionStoryObj> this_02;
        CharCollectionStoryObj GVar5;
        string pSVar6;
        List<RewardTableStr> this_04;
        UILabel this_05;
        GameObject pGVar9;
        CharPortrait[] pUVar10;
        int[] pIVar11;
        int uVar12;

        this.LAKCHBIFDOA = FGNBLEPEEJI;
        pTVar4 = TableManager.Instance;
        this_00 = pTVar4.GetCollectionStoryList();
        var auStack_78 = this_00[this.LAKCHBIFDOA];
        this.KEJOBOIHDOJ = auStack_78;
        this_01 = UserInfo.Instance;
        this_02 = this_01.GetCharCollectionStoryList();
        GVar5 = this_02.Find((CharCollectionStoryObj LGMPNDOONNL) =>
        {
            return (this.KEJOBOIHDOJ.mId) == (LGMPNDOONNL.mId);
        });
        this.KBIKKAHPMCF = GVar5;
        this_05 = this.HMGMLAPEKHK;
        pTVar4 = TableManager.Instance;
        pSVar6 = pTVar4.GetDescription(this.KEJOBOIHDOJ.mTitle);
        pSVar6 = UtilityClass.StrFormat("{0}", pSVar6);
        this_05.text = pSVar6;
        pGVar9 = this.OAPCGHNCEBJ;
        if ((this.KBIKKAHPMCF.mId) == (this.KEJOBOIHDOJ.mId))
        {
            bVar3 = (this.KBIKKAHPMCF.mState) == (1);
        }
        else
        {
            bVar3 = false;
        }
        UtilityClass.SetActiveSafe(pGVar9, bVar3);
        uVar12 = 0;
        while (true)
        {
            if ((this.GJIMFJJDMGE.Length) <= (uVar12))
            {
                pTVar4 = TableManager.Instance;
                this_04 = pTVar4.GetRewardTable(this.KEJOBOIHDOJ.mRewardId);
                var auStack_78_00 = this_04[0];
                var auStack_a0 = auStack_78_00;
                this.SetRewardIcon(auStack_a0);
                pGVar9 = this.CDGNLNPENGI;
                iVar1 = this.KBIKKAHPMCF.mId;
                iVar2 = this.KEJOBOIHDOJ.mId;
                UtilityClass.SetActiveSafe(pGVar9, (iVar1) != (iVar2));
                pGVar9 = this.KIOJCFGNONG.gameObject;
                if ((this.KBIKKAHPMCF.mId) == (this.KEJOBOIHDOJ.mId))
                {
                    bVar3 = (this.KBIKKAHPMCF.mState) == (0);
                }
                else
                {
                    bVar3 = false;
                }
                UtilityClass.SetActiveSafe(pGVar9, bVar3);
                pGVar9 = this.MLIAOKKNBIG.gameObject;
                if ((this.KBIKKAHPMCF.mId) == (this.KEJOBOIHDOJ.mId))
                {
                    bVar3 = (this.KBIKKAHPMCF.mState) == (1);
                }
                else
                {
                    bVar3 = false;
                }
                UtilityClass.SetActiveSafe(pGVar9, bVar3);
                return;
            }
            pUVar10 = this.GJIMFJJDMGE;
            pGVar9 = pUVar10[uVar12].gameObject;
            pIVar11 = this.KEJOBOIHDOJ.mCharGroupIds;
            if ((pIVar11) == (null))
            {
                break;
            }
            iVar1 = pIVar11[uVar12];
            UtilityClass.SetActiveSafe(pGVar9, (iVar1) != (0));
            pIVar11 = this.KEJOBOIHDOJ.mCharGroupIds;
            if ((pIVar11[uVar12]) != (0))
            {
                pUVar10 = this.GJIMFJJDMGE;
                pIVar11 = this.KEJOBOIHDOJ.mCharGroupIds;
                pUVar10[uVar12].SetData(pIVar11[uVar12], this.KBIKKAHPMCF);
            }
            uVar12 = (uVar12) + (1);
        }
    }

    public void InsertToInven(RewardItemObj EOLKNNEFNDK)
    {
        EGAME_GOODS_TYPE uVar1;
        UserInfo pUVar2;
        List<RewardItemObj.Item> this_00;
        EquipmentObj GStack_330;
        CharacterObj GStack_2e8;

        this_00 = EOLKNNEFNDK.mReward_item_obj_list;
        uVar1 = EOLKNNEFNDK.mItemType;
        if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
        {
            pUVar2 = UserInfo.Instance;
            var auStack_168 = this_00[0];
            GStack_330 = auStack_168.mEquipObj;
            pUVar2.AddNewEquip(GStack_330);
        }
        else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
        {
            pUVar2 = UserInfo.Instance;
            var auStack_168 = this_00[0];
            pUVar2.AddItemObj(auStack_168.mItemObj);
        }
        else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
        {
            pUVar2 = UserInfo.Instance;
            var auStack_168 = this_00[0];
            var auStack_228 = auStack_168;
            GStack_2e8 = auStack_228.mCharObj;
            pUVar2.AddNewChar(GStack_2e8);
        }
        return;
    }

    public void SetRewardIcon(RewardTableStr IKBOLEAJEND)
    {
        int BNIBFABJFMI;
        TableManager pTVar2;
        UIAtlas LNENGBAHBKI;
        string LNENGBAHBKI_00;
        UILabel this_00;
        UISprite pUVar3;
        CharRscTableStr GStack_238;
        CharacterTableStr GStack_1b0;
        CharacterTableStr GStack_f8;

        var rsc = 0;

        var uVar1 = IKBOLEAJEND.mType;
        if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
        {
            pTVar2 = TableManager.Instance;
            var GStack_1b0_00 = pTVar2.GetEquipmentMainTable(IKBOLEAJEND.mRewardID);
            pUVar3 = this.BCLALINODKO;
            UIUtilityClass.SetCommonRsc(pUVar3, GStack_1b0_00.mResource);
        }
        else
        {
            if ((uVar1) == EGAME_GOODS_TYPE.ITEM)
            {
                pTVar2 = TableManager.Instance;
                var GStack_1b0_00 = pTVar2.GetItemInfo(IKBOLEAJEND.mRewardID);
                rsc = GStack_1b0_00.mCommonRscTableId;
            }
            else
            {
                if ((uVar1) == EGAME_GOODS_TYPE.CHAR)
                {
                    pTVar2 = TableManager.Instance;
                    GStack_1b0 = pTVar2.GetCharacterTable(IKBOLEAJEND.mRewardID);
                    GStack_f8 = GStack_1b0;
                    pTVar2 = TableManager.Instance;
                    BNIBFABJFMI = Inlined.FUN_01a25718(GStack_f8);
                    GStack_238 = pTVar2.GetCharResourceTable(BNIBFABJFMI);
                    pUVar3 = this.BCLALINODKO;
                    UIUtilityClass.SetSprite(GStack_238.mPortraitSprite, pUVar3);
                    this_00 = this.IHEBNLFCBGK;
                    LNENGBAHBKI_00 = UtilityClass.StrFormat("x {0}", IKBOLEAJEND.mReward_value);
                    this_00.text = LNENGBAHBKI_00;
                    return;
                }
                pTVar2 = TableManager.Instance;
                var GStack_1b0_00 = pTVar2.GetGoodsTable(IKBOLEAJEND.mType);
                rsc = GStack_1b0_00.mReward_ResourceId;
            }
            pTVar2 = TableManager.Instance;
            var GStack_238_00 = pTVar2.GetCommonRscInfo(rsc);
            pUVar3 = this.BCLALINODKO;
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_238_00.mRsc1);
            pUVar3.atlas = LNENGBAHBKI;
            this.BCLALINODKO.spriteName = GStack_238_00.mRsc1_Sprite;
        }
        this_00 = this.IHEBNLFCBGK;
        LNENGBAHBKI_00 = UtilityClass.StrFormat("x {0}", IKBOLEAJEND.mReward_value);
        this_00.text = LNENGBAHBKI_00;
        return;
    }
}