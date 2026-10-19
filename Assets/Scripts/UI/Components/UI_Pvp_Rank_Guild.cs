using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;

public class UI_Pvp_Rank_Guild : MonoBehaviour
{
    private List<GameDefine.BattleRankObj> CFMPGJDHJFO;
    private UI_UPGridReuse OKANNJAGFLH;
    private UILabel KHHIHBKEFNE;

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
        private UIButton KELLKDEIFPK;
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
            List<EventDelegate> pLVar9;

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
            pTVar1 = pTVar1.Find("Group_Btn/Btn_Visit");
            pUVar7 = pTVar1.GetComponent<UIButton>();
            this.FPDGPNENFOL = pUVar7;
            pLVar9 = pUVar7.onClick;
            EventDelegate.Set(pLVar9, this.ClickVisit);
            pTVar1 = this.FPDGPNENFOL.transform;
            pTVar1 = pTVar1.Find("Label_Visit");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("friend_default_007");
            pUVar2.text = pSVar6;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Btn/Btn_Fight");
            pUVar7 = pTVar1.GetComponent<UIButton>();
            this.KELLKDEIFPK = pUVar7;
            pLVar9 = pUVar7.onClick;
            EventDelegate.Set(pLVar9, this.ClickBattle);
            pTVar1 = this.KELLKDEIFPK.transform;
            pTVar1 = pTVar1.Find("Label_Fight");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("rankgame_battle");
            pUVar2.text = pSVar6;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Info/Label_Point");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("rankgame_winpoint");
            pUVar2.text = pSVar6;
            this.CPEHKBJNIEP.text = string.Empty;
            return;
        }

        public void ClickBattle()
        {
            int BBCJJLPGJBM;
            NetworkManager this_00;
            HttpData_GetBattleUserInfo BMNGCPCMGPJ;

            this_00 = NetworkManager.Instance;
            BBCJJLPGJBM = this.GGJBPPFAAML.mUser_id;
            BMNGCPCMGPJ = new(BBCJJLPGJBM);
            this_00.SendPacket<HttpData_GetBattleUserInfo>(BMNGCPCMGPJ, (Dictionary<string, object> GDCDAPAAKAG) =>
            {
                PvPManager pPVar1;
                UIManager this_00;
                BattleListData GStack_580;
                BattleListData GStack_2e0;

                pPVar1 = PvPManager.Instance;
                pPVar1.mPvpState = EPVP_STATE.FRIEND;
                pPVar1 = PvPManager.Instance;
                GStack_2e0 = pPVar1.GetBattleListData(GDCDAPAAKAG, this.GGJBPPFAAML.mGameNickname, this.GGJBPPFAAML.mLevel);
                var auStack_190 = GStack_2e0;
                pPVar1 = PvPManager.Instance;
                var auStack_430 = auStack_190;
                GStack_580 = auStack_430;
                pPVar1.SetPvpInfo(GStack_580, 0);
                this_00 = UIManager.Instance;
                this_00.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Pvp);
                return;
            }, true);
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
            Inlined.FUN_01c238e4(ref TStack_30, Goto.Type.UI_PVP, 0, 0);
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
            int iVar8;
            int iVar9;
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
                pGVar12 = this.KELLKDEIFPK.gameObject;
                UtilityClass.SetActiveSafe(pGVar12, false);
                pGVar12 = this.BDLPKGHLGEP.gameObject;
                bVar10 = true;
            }
            else
            {
                UtilityClass.SetActiveSafe(pGVar12, true);
                pGVar12 = this.KELLKDEIFPK.gameObject;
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
        Transform pTVar2;
        UI_UPGridReuse this_00;
        UILabel pUVar3;
        UserInfo this_02;
        TableManager this_03;
        string LNENGBAHBKI;
        string ppSVar4;
        GuildUserObj GStack_a8;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scroll View/Grid");
        this_00 = pTVar2.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = this_00;
        this_00.InitSlots<Slot>(this.InitSlot);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Notice/Label_Notice");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.KHHIHBKEFNE = pUVar3;
        this_02 = UserInfo.Instance;
        GStack_a8 = this_02.mGuildUserInfo;
        pUVar3 = this.KHHIHBKEFNE;
        if ((GStack_a8.mGuildUID) == (0))
        {
            this_03 = TableManager.Instance;
            ppSVar4 = "rankgame_0022";
        }
        else
        {
            this_03 = TableManager.Instance;
            ppSVar4 = "rankgame_0014";
        }
        LNENGBAHBKI = this_03.GetDescription(ppSVar4);
        pUVar3.text = LNENGBAHBKI;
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
        int iVar1;
        PvPManager this_00;
        List<BattleRankObj> this_01;
        Transform pTVar2;
        GameObject BGPFPBHEKJL;
        UI_UPGridReuse this_02;
        BattleRankInfo GStack_60;

        this_00 = PvPManager.Instance;
        GStack_60 = this_00.mBattleRankInfo;
        this.CFMPGJDHJFO = GStack_60.mGuildRanks;
        this_01 = GStack_60.mGuildRanks;
        if ((GStack_60.mGuildRanks) == (null))
        {
            this_01 = new();
            this.CFMPGJDHJFO = this_01;
        }
        this_01.Sort((BattleRankObj LGMPNDOONNL, BattleRankObj OAFDACCHLCL) =>
        {
            int iVar1;
            int iVar2;
            int iVar3;

            iVar2 = LGMPNDOONNL.mRank;
            iVar1 = OAFDACCHLCL.mRank;
            if ((iVar2) == (iVar1))
            {
                return 0;
            }
            if ((iVar2) != (0))
            {
                if ((iVar1) != (0))
                {
                    iVar3 = Inlined.FUN_024e6118(LGMPNDOONNL.mRank, iVar1);
                    return iVar3;
                }
                return -(1);
            }
            return 1;
        });
        this_02 = this.OKANNJAGFLH;
        iVar1 = this.CFMPGJDHJFO.Count;
        this_02.UpdateSlotDatas(iVar1);
        pTVar2 = this.KHHIHBKEFNE.transform;
        pTVar2 = pTVar2.parent;
        BGPFPBHEKJL = pTVar2.gameObject;
        iVar1 = this.CFMPGJDHJFO.Count;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) == (0));
        return;
    }
}