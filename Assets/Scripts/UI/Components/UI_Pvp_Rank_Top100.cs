using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;

public class UI_Pvp_Rank_Top100 : MonoBehaviour
{
    public List<GameDefine.BattleRankObj> CFMPGJDHJFO;
    public UI_UPGridReuse OKANNJAGFLH;

    public class Slot : MonoBehaviour
    {
        private UILabel PCEANLHIDFD;
        private GameObject DPKMLBPBCOF;
        private GameObject AAIHLICMNGN;
        private GameObject MMNDBLAOHFJ;
        private UILabel LJGPIBIDCMC;
        private UILabel OEEBKFALDBH;
        private UILabel KHFLALBJNGK;
        private UILabel CPEHKBJNIEP;
        private UILabel DBFEOLNAMEC;
        private UISprite BCOELJHJLHC;
        private UIButton FPDGPNENFOL;
        private UISprite BDLPKGHLGEP;
        private GameDefine.BattleRankObj GGJBPPFAAML;

        public void Awake()
        {
            Transform pTVar1;
            UILabel pUVar2;
            GameObject pGVar3;
            UISprite pUVar4;
            TableManager pTVar5;
            string pSVar6;
            UIButton pUVar7;
            List<EventDelegate> GKMEFHBPPKM;

            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Rank/Label_Rank");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.PCEANLHIDFD = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Rank/Icon1");
            pGVar3 = pTVar1.gameObject;
            this.DPKMLBPBCOF = pGVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Rank/Icon2");
            pGVar3 = pTVar1.gameObject;
            this.AAIHLICMNGN = pGVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Rank/Icon3");
            pGVar3 = pTVar1.gameObject;
            this.MMNDBLAOHFJ = pGVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Label_Name");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.LJGPIBIDCMC = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Info/Label_Point-data");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.OEEBKFALDBH = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Grade/Box/Label_Point");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.KHFLALBJNGK = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Label_GuildName_Empty");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.CPEHKBJNIEP = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Label_GuildName");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.DBFEOLNAMEC = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Grade/Icon");
            pUVar4 = pTVar1.GetComponent<UISprite>();
            this.BCOELJHJLHC = pUVar4;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Me");
            pUVar4 = pTVar1.GetComponent<UISprite>();
            this.BDLPKGHLGEP = pUVar4;
            pTVar1 = pUVar4.transform;
            pTVar1 = pTVar1.Find("Tag/Label");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("rankgame_0025");
            pUVar2.text = pSVar6;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Info/Label_Point");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("rankgame_winpoint");
            pUVar2.text = pSVar6;
            this.CPEHKBJNIEP.text = string.Empty;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Btn/Btn_Visit");
            pUVar7 = pTVar1.GetComponent<UIButton>();
            this.FPDGPNENFOL = pUVar7;
            GKMEFHBPPKM = pUVar7.onClick;
            EventDelegate.Set(GKMEFHBPPKM, this.ClickVisit);
            pTVar1 = this.FPDGPNENFOL.transform;
            pTVar1 = pTVar1.Find("Label_Visit");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("friend_default_007");
            pUVar2.text = pSVar6;
            return;
        }

        public void ClickVisit()
        {
            int iVar1;
            ActionPack LNENGBAHBKI;
            GameInfo this_00;
            string MALGFADEIPN;
            ActionPack TStack_30;

            this_00 = GameInfo.Instance;
            TStack_30 = new();
            Inlined.FUN_01c238e4(ref TStack_30, Goto.Type.UI_PVP, 0, 2);
            LNENGBAHBKI.mValue2 = TStack_30.mValue2;
            LNENGBAHBKI.mType = TStack_30.mType;
            LNENGBAHBKI.mValue1 = TStack_30.mValue1;
            this_00.VisitFromWhere = LNENGBAHBKI;
            iVar1 = this.GGJBPPFAAML.mUser_id;
            MALGFADEIPN = this.GGJBPPFAAML.mGameNickname;
            UIUtilityClass.VisitAction(iVar1, MALGFADEIPN, true);
            return;
        }

        public void SetData(BattleRankObj OFCMCDBKDMO)
        {
            int piVar1;
            int iVar2;
            int iVar4;
            int iVar6;
            int iVar7;
            int iVar8;
            bool bVar10;
            string pSVar11;
            GameObject pGVar12;
            TableManager pTVar13;
            TableManager this_00;
            UserInfo this_01;
            UILabel pUVar14;
            UISprite this_02;
            PvpGrade GStack_88;

            pUVar14 = this.PCEANLHIDFD;
            this.GGJBPPFAAML = OFCMCDBKDMO;
            pSVar11 = Inlined.FUN_024e61d4(OFCMCDBKDMO.mRank);
            pUVar14.text = pSVar11;
            pGVar12 = this.PCEANLHIDFD.gameObject;
            iVar2 = OFCMCDBKDMO.mRank;
            UtilityClass.SetActiveSafe(pGVar12, (3) < (iVar2));
            UtilityClass.SetActiveSafe(this.DPKMLBPBCOF, (OFCMCDBKDMO.mRank) == (1));
            UtilityClass.SetActiveSafe(this.AAIHLICMNGN, (OFCMCDBKDMO.mRank) == (2));
            UtilityClass.SetActiveSafe(this.MMNDBLAOHFJ, (OFCMCDBKDMO.mRank) == (3));
            pSVar11 = OFCMCDBKDMO.mGameNickname;
            pUVar14 = this.LJGPIBIDCMC;
            piVar1 = OFCMCDBKDMO.mScore;
            pSVar11 = pSVar11.ToString();
            pUVar14.text = pSVar11;
            pUVar14 = this.OEEBKFALDBH;
            pSVar11 = Inlined.FUN_024e6208(piVar1, "N0");
            pUVar14.text = pSVar11;
            pUVar14 = this.KHFLALBJNGK;
            pTVar13 = TableManager.Instance;
            this_00 = TableManager.Instance;
            var auStack_150 = this_00.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, piVar1);
            pSVar11 = pTVar13.GetDescription(auStack_150.mDescription);
            pUVar14.text = pSVar11;
            this_02 = this.BCOELJHJLHC;
            pTVar13 = TableManager.Instance;
            GStack_88 = pTVar13.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, piVar1);
            pSVar11 = UIUtilityClass.GetSpriteName_PvpGrade(GStack_88.mPvp_grade);
            this_02.spriteName = pSVar11;
            pGVar12 = this.DBFEOLNAMEC.gameObject;
            pGVar12.SetActive(false);
            pGVar12 = this.CPEHKBJNIEP.gameObject;
            pGVar12.SetActive(false);
            bVar10 = string.IsNullOrEmpty(OFCMCDBKDMO.mGuild_name);
            if (bVar10)
            {
                pUVar14 = this.CPEHKBJNIEP;
            }
            else
            {
                this.DBFEOLNAMEC.text = OFCMCDBKDMO.mGuild_name;
                pUVar14 = this.DBFEOLNAMEC;
            }
            pGVar12 = pUVar14.gameObject;
            pGVar12.SetActive(true);
            this_01 = UserInfo.Instance;
            var auStack_150_00 = this_01.UserInfoObj;
            iVar2 = this.GGJBPPFAAML.mUser_id;
            pGVar12 = this.FPDGPNENFOL.gameObject;
            if ((auStack_150_00.mUserId) == (iVar2))
            {
                UtilityClass.SetActiveSafe(pGVar12, false);
                pGVar12 = this.BDLPKGHLGEP.gameObject;
                bVar10 = true;
            }
            else
            {
                UtilityClass.SetActiveSafe(pGVar12, true);
                pGVar12 = this.BDLPKGHLGEP.gameObject;
                bVar10 = false;
            }
            UtilityClass.SetActiveSafe(pGVar12, bVar10);
            return;
        }
    }

    public void Init()
    {
        Transform pTVar1;
        UI_UPGridReuse this_00;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Scroll View/Grid");
        this_00 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = this_00;
        this_00.InitSlots<Slot>(this.InitSlot);
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        Slot this_00;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        var auStack_58 = this.CFMPGJDHJFO[FGNBLEPEEJI];
        var auStack_80 = auStack_58;
        this_00.SetData(auStack_80);
        return;
    }

    public void SetData()
    {
        int NFCBLLCLGHM;
        PvPManager this_00;
        List<BattleRankObj> this_01;
        UI_UPGridReuse this_02;
        BattleRankInfo GStack_50;

        this_00 = PvPManager.Instance;
        GStack_50 = this_00.mBattleRankInfo;
        this.CFMPGJDHJFO = GStack_50.mTopRanks;
        if ((GStack_50.mTopRanks) == (null))
        {
            this_01 = new();
            this_02 = this.OKANNJAGFLH;
            this.CFMPGJDHJFO = this_01;
        }
        else
        {
            this_02 = this.OKANNJAGFLH;
            this_01 = GStack_50.mTopRanks;
        }
        NFCBLLCLGHM = this_01.Count;
        this_02.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }
}