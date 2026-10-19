using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;

public class UI_Pvp_Rank_Grade : MonoBehaviour
{
    private List<Data> FLLIHNPKMPI;
    private UI_UPGridReuse OKANNJAGFLH;

    public class Slot : MonoBehaviour
    {
        private GameObject EACDLNDPJAP;
        private UILabel PCEANLHIDFD;
        private GameObject DPKMLBPBCOF;
        private GameObject AAIHLICMNGN;
        private GameObject MMNDBLAOHFJ;
        private UILabel LJGPIBIDCMC;
        private UILabel OEEBKFALDBH;
        private UILabel CNDHNOFDMGP;
        private UILabel CPEHKBJNIEP;
        private UILabel DBFEOLNAMEC;
        private UISprite BCFDPMANNMI;
        private UIButton FPDGPNENFOL;
        private UISprite BDLPKGHLGEP;
        private GameObject BELCOHBOAAI;
        private UISprite BCOELJHJLHC;
        private UILabel KHFLALBJNGK;
        private GameObject NBPMOPBKNCF;
        private Data FNEDCPPCJAL;

        public void Awake()
        {
            Transform pTVar1;
            GameObject pGVar2;
            UILabel pUVar3;
            UISprite pUVar4;
            TableManager pTVar5;
            string pSVar6;
            UIButton pUVar7;
            List<EventDelegate> GKMEFHBPPKM;

            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Bar00");
            pGVar2 = pTVar1.gameObject;
            this.EACDLNDPJAP = pGVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Bar00/Group_Rank/Label_Rank");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.PCEANLHIDFD = pUVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Bar00/Group_Rank/Icon1");
            pGVar2 = pTVar1.gameObject;
            this.DPKMLBPBCOF = pGVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Bar00/Group_Rank/Icon2");
            pGVar2 = pTVar1.gameObject;
            this.AAIHLICMNGN = pGVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Bar00/Group_Rank/Icon3");
            pGVar2 = pTVar1.gameObject;
            this.MMNDBLAOHFJ = pGVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Bar00/Label_Name");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.LJGPIBIDCMC = pUVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Bar00/Group_Info/Label_Point-data");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.OEEBKFALDBH = pUVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Bar00/Group_Grade/Box/Label_Point");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.CNDHNOFDMGP = pUVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Bar00/Label_GuildName_Empty");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.CPEHKBJNIEP = pUVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Bar00/Label_GuildName");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.DBFEOLNAMEC = pUVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Bar00/Group_Grade/Icon");
            pUVar4 = pTVar1.GetComponent<UISprite>();
            this.BCFDPMANNMI = pUVar4;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Bar00/Me");
            pUVar4 = pTVar1.GetComponent<UISprite>();
            this.BDLPKGHLGEP = pUVar4;
            pTVar1 = pUVar4.transform;
            pTVar1 = pTVar1.Find("Tag/Label");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("rankgame_0025");
            pUVar3.text = pSVar6;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Bar00/Group_Info/Label_Point");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("rankgame_winpoint");
            pUVar3.text = pSVar6;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Grade00");
            pGVar2 = pTVar1.gameObject;
            this.BELCOHBOAAI = pGVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Grade00/Icon");
            pUVar4 = pTVar1.GetComponent<UISprite>();
            this.BCOELJHJLHC = pUVar4;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Grade00/Icon/Label_Grade");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.KHFLALBJNGK = pUVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Empty00");
            pGVar2 = pTVar1.gameObject;
            this.NBPMOPBKNCF = pGVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Empty00/Label_Notice");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("rankgame_0034");
            pUVar3.text = pSVar6;
            this.CPEHKBJNIEP.text = string.Empty;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Bar00/Group_Btn/Btn_Visit");
            pUVar7 = pTVar1.GetComponent<UIButton>();
            this.FPDGPNENFOL = pUVar7;
            GKMEFHBPPKM = pUVar7.onClick;
            EventDelegate.Set(GKMEFHBPPKM, this.ClickVisit);
            pTVar1 = this.FPDGPNENFOL.transform;
            pTVar1 = pTVar1.Find("Label_Visit");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("friend_default_007");
            pUVar3.text = pSVar6;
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
            iVar1 = this.FNEDCPPCJAL.mRankObj.mUser_id;
            MALGFADEIPN = this.FNEDCPPCJAL.mRankObj.mGameNickname;
            UIUtilityClass.VisitAction(iVar1, MALGFADEIPN, true);
            return;
        }

        public void SetData(Data HHHAAPFAKPI)
        {
            int piVar1;
            int iVar3;
            int iVar4;
            int iVar6;
            int iVar7;
            int iVar9;
            int iVar10;
            bool bVar11;
            string pSVar12;
            TableManager pTVar13;
            TableManager pTVar14;
            UserInfo this_00;
            GameObject pGVar15;
            UILabel pUVar16;
            UISprite pUVar17;

            this.FNEDCPPCJAL = HHHAAPFAKPI;
            if ((HHHAAPFAKPI.mType) == Data.eSTATE.SLOT)
            {
                pGVar15 = this.BELCOHBOAAI;
                UtilityClass.SetActiveSafe(pGVar15, false);
                UtilityClass.SetActiveSafe(this.EACDLNDPJAP, true);
                UtilityClass.SetActiveSafe(this.NBPMOPBKNCF, false);
                pUVar16 = this.PCEANLHIDFD;
                pSVar12 = Inlined.FUN_024e61d4(HHHAAPFAKPI.mRankObj.mRank);
                pUVar16.text = pSVar12;
                pGVar15 = this.PCEANLHIDFD.gameObject;
                UtilityClass.SetActiveSafe(pGVar15, (3) < (HHHAAPFAKPI.mRankObj.mRank));
                UtilityClass.SetActiveSafe(this.DPKMLBPBCOF, (HHHAAPFAKPI.mRankObj.mRank) == (1));
                UtilityClass.SetActiveSafe(this.AAIHLICMNGN, (HHHAAPFAKPI.mRankObj.mRank) == (2));
                UtilityClass.SetActiveSafe(this.MMNDBLAOHFJ, (HHHAAPFAKPI.mRankObj.mRank) == (3));
                pSVar12 = HHHAAPFAKPI.mRankObj.mGameNickname;
                pUVar16 = this.LJGPIBIDCMC;
                piVar1 = HHHAAPFAKPI.mRankObj.mScore;
                pSVar12 = pSVar12.ToString();
                pUVar16.text = pSVar12;
                pUVar16 = this.OEEBKFALDBH;
                pSVar12 = Inlined.FUN_024e6208(piVar1, "N0");
                pUVar16.text = pSVar12;
                pUVar16 = this.CNDHNOFDMGP;
                pTVar13 = TableManager.Instance;
                pTVar14 = TableManager.Instance;
                var auStack_150 = pTVar14.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, piVar1);
                pSVar12 = pTVar13.GetDescription(auStack_150.mDescription);
                pUVar16.text = pSVar12;
                pUVar17 = this.BCFDPMANNMI;
                pTVar13 = TableManager.Instance;
                var GStack_88 = pTVar13.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, piVar1);
                pSVar12 = UIUtilityClass.GetSpriteName_PvpGrade(GStack_88.mPvp_grade);
                pUVar17.spriteName = pSVar12;
                pGVar15 = this.DBFEOLNAMEC.gameObject;
                pGVar15.SetActive(false);
                pGVar15 = this.CPEHKBJNIEP.gameObject;
                pGVar15.SetActive(false);
                bVar11 = string.IsNullOrEmpty(HHHAAPFAKPI.mRankObj.mGuild_name);
                if (bVar11)
                {
                    pUVar16 = this.CPEHKBJNIEP;
                }
                else
                {
                    this.DBFEOLNAMEC.text = HHHAAPFAKPI.mRankObj.mGuild_name;
                    pUVar16 = this.DBFEOLNAMEC;
                }
                pGVar15 = pUVar16.gameObject;
                pGVar15.SetActive(true);
            }
            else
            {
                pGVar15 = this.BELCOHBOAAI;
                if ((HHHAAPFAKPI.mType) == Data.eSTATE.GRADE)
                {
                    UtilityClass.SetActiveSafe(pGVar15, true);
                    UtilityClass.SetActiveSafe(this.EACDLNDPJAP, false);
                    UtilityClass.SetActiveSafe(this.NBPMOPBKNCF, false);
                    pUVar16 = this.KHFLALBJNGK;
                    pTVar13 = TableManager.Instance;
                    pTVar14 = TableManager.Instance;
                    var auStack_150 = pTVar14.GetPvpGradeByGrade(PVP_GRADE_TYPE.PVP, HHHAAPFAKPI.mGrade);
                    pSVar12 = pTVar13.GetDescription(auStack_150.mDescription);
                    pUVar16.text = pSVar12;
                    pUVar17 = this.BCOELJHJLHC;
                    pTVar13 = TableManager.Instance;
                    var GStack_88 = pTVar13.GetPvpGradeByGrade(PVP_GRADE_TYPE.PVP, HHHAAPFAKPI.mGrade);
                    pSVar12 = UIUtilityClass.GetSpriteName_PvpGrade(GStack_88.mPvp_grade);
                    pUVar17.spriteName = pSVar12;
                }
                else
                {
                    UtilityClass.SetActiveSafe(pGVar15, false);
                    UtilityClass.SetActiveSafe(this.EACDLNDPJAP, false);
                    UtilityClass.SetActiveSafe(this.NBPMOPBKNCF, true);
                }
            }
            this_00 = UserInfo.Instance;
            var auStack_150_00 = this_00.UserInfoObj;
            iVar3 = this.FNEDCPPCJAL.mRankObj.mUser_id;
            pGVar15 = this.FPDGPNENFOL.gameObject;
            if ((auStack_150_00.mUserId) == (iVar3))
            {
                UtilityClass.SetActiveSafe(pGVar15, false);
                pGVar15 = this.BDLPKGHLGEP.gameObject;
                bVar11 = true;
            }
            else
            {
                UtilityClass.SetActiveSafe(pGVar15, true);
                pGVar15 = this.BDLPKGHLGEP.gameObject;
                bVar11 = false;
            }
            UtilityClass.SetActiveSafe(pGVar15, bVar11);
            return;
        }
    }

    public struct Data
    {
        public eSTATE mType;
        public int mGrade;
        public GameDefine.BattleRankObj mRankObj;

        public enum eSTATE
        {
            GRADE = 0,
            SLOT = 1,
            EMPTY = 2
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

    public UI_Pvp_Rank_Grade()
    {
        List<Data> this_00;

        this_00 = new();
        this.FLLIHNPKMPI = this_00;
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        Slot this_00;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        var auStack_60 = this.FLLIHNPKMPI[FGNBLEPEEJI];
        var auStack_90 = auStack_60;
        this_00.SetData(auStack_90);
        return;
    }

    public void SetData()
    {
        int NFCBLLCLGHM;
        PvPManager this_00;
        List<Data> this_01;
        UI_UPGridReuse this_02;
        BattleRankInfo GStack_50;

        this_00 = PvPManager.Instance;
        GStack_50 = this_00.mBattleRankInfo;
        this_01 = this.GetDatas(GStack_50.mGradeRanks);
        this_02 = this.OKANNJAGFLH;
        this.FLLIHNPKMPI = this_01;
        NFCBLLCLGHM = this_01.Count;
        this_02.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    public List<Data> GetDatas(Dictionary<int, List<BattleRankObj>> GIBOGHNLDMP)
    {
        bool bVar2;
        int iVar3;
        List<Data> this_00;
        List<BattleRankObj> pLVar4;
        int key;
        int index;

        this_00 = new();
        if ((GIBOGHNLDMP) != (null))
        {
            key = 1;
            do
            {
                this_00.Add(new() { mGrade = key, mRankObj = new(), mType = Data.eSTATE.GRADE });
                bVar2 = GIBOGHNLDMP.ContainsKey(key);
                if (bVar2)
                {
                    index = 0;
                    while (true)
                    {
                        pLVar4 = GIBOGHNLDMP[key];
                        iVar3 = pLVar4.Count;
                        if ((iVar3) <= (index))
                        {
                            break;
                        }
                        pLVar4 = GIBOGHNLDMP[key];
                        var GStack_e8 = pLVar4[index];
                        var auStack_90 = new Data()
                        {
                            mType = Data.eSTATE.SLOT,
                            mGrade = key,
                            mRankObj = GStack_e8
                        };
                        this_00.Add(auStack_90);
                        index = (index) + (1);
                    }
                }
                else
                {
                    var auStack_90 = new Data()
                    {
                        mType = Data.eSTATE.EMPTY,
                        mGrade = key,
                        mRankObj = new()
                    };
                    this_00.Add(auStack_90);
                }
                key = (key) + (1);
            } while ((key) != (0xb));
        }
        return this_00;
    }
}