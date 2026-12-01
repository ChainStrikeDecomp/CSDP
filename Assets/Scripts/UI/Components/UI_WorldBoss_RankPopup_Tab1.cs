using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;
using static UPResourceManager;

public class UI_WorldBoss_RankPopup_Tab1 : MonoBehaviour
{
    private Data FNEDCPPCJAL;
    private UI_UPGridReuse KNLGJKILICE;
    private Slot EGACLIHAPHO;

    public class Slot : MonoBehaviour
    {
        private UISprite MGHIAHPGFPB;
        private UILabel PCEANLHIDFD;
        private UISprite BCOELJHJLHC;
        private UILabel KHFLALBJNGK;
        private UILabel LJGPIBIDCMC;
        private UILabel DBFEOLNAMEC;
        private UILabel MGAMMOBCNBC;
        private Transform LOOBBJGDEEF;
        private Data.Rank JNGNLKAOGGM;
        private UIButton FPDGPNENFOL;

        public void Awake()
        {
            bool bVar1;
            Transform pTVar2;
            Transform pTVar3;
            UISprite pUVar4;
            UILabel pUVar5;
            TableManager pTVar6;
            string pSVar7;
            UIButton this_00;
            GameObject this_01;
            List<EventDelegate> GKMEFHBPPKM;

            pTVar2 = this.transform;
            pTVar3 = pTVar2.Find("Item/Icon_Num");
            pUVar4 = pTVar3.GetComponent<UISprite>();
            this.MGHIAHPGFPB = pUVar4;
            pTVar3 = pTVar2.Find("Item/Label_Num");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.PCEANLHIDFD = pUVar5;
            pTVar3 = pTVar2.Find("League_Grade/Icon_Rank");
            pUVar4 = pTVar3.GetComponent<UISprite>();
            this.BCOELJHJLHC = pUVar4;
            pTVar3 = pTVar2.Find("League_Grade/Label_Class");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.KHFLALBJNGK = pUVar5;
            pTVar3 = pTVar2.Find("Item/Group_Name/Label_Name");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.LJGPIBIDCMC = pUVar5;
            pTVar3 = pTVar2.Find("Item/Group_Name/Label_Guild");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.DBFEOLNAMEC = pUVar5;
            pTVar3 = pTVar2.Find("Item/Label_Damage");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.MGAMMOBCNBC = pUVar5;
            if ((pTVar2) != (null))
            {
                pTVar3 = pTVar2.Find("Me");
                this.LOOBBJGDEEF = pTVar3;
                pTVar3 = pTVar2.Find("Item/Label_Score");
                pUVar5 = pTVar3.GetComponent<UILabel>();
                pTVar6 = TableManager.Instance;
                pSVar7 = pTVar6.GetDescription("worldboss004");
                pUVar5.text = pSVar7;
                pTVar3 = pTVar2.Find("UI_WorldBoss_RankPopup_Btn_Visit");
                bVar1 = pTVar3 != null;
                if (!(bVar1))
                {
                    return;
                }
                pTVar2 = pTVar2.Find("UI_WorldBoss_RankPopup_Btn_Visit");
                this_00 = pTVar2.GetComponent<UIButton>();
                this.FPDGPNENFOL = this_00;
                this_01 = this_00.gameObject;
                this_01.SetActive(true);
                GKMEFHBPPKM = this.FPDGPNENFOL.onClick;
                EventDelegate.Set(GKMEFHBPPKM, this.ClickVisit);
                pTVar2 = this.FPDGPNENFOL.transform;
                pTVar2 = pTVar2.Find("Label");
                pUVar5 = pTVar2.GetComponent<UILabel>();
                pTVar6 = TableManager.Instance;
                pSVar7 = pTVar6.GetDescription("friend_default_007");
                pUVar5.text = pSVar7;
                return;
            }
        }

        public void ClickVisit()
        {
            ActionPack LNENGBAHBKI;
            GameInfo this_00;
            string MALGFADEIPN;
            long HBKDNMBEJPE;
            ActionPack TStack_30;

            this_00 = GameInfo.Instance;
            TStack_30 = new();
            Inlined.FUN_01c238e4(ref TStack_30, Goto.Type.WORLD_BOSS, 1, 0);
            LNENGBAHBKI.mValue2 = TStack_30.mValue2;
            LNENGBAHBKI.mType = TStack_30.mType;
            LNENGBAHBKI.mValue1 = TStack_30.mValue1;
            this_00.VisitFromWhere = LNENGBAHBKI;
            HBKDNMBEJPE = this.JNGNLKAOGGM.userID;
            MALGFADEIPN = this.JNGNLKAOGGM.nickname;
            UIUtilityClass.VisitAction(HBKDNMBEJPE, MALGFADEIPN, true);
            return;
        }

        public void SetData(Data.Rank EFJNFCBLEFK)
        {
            int iVar1;
            int iVar2;
            string pSVar3;
            string pSVar4;
            Data.Rank UStack_80;
            Data.Rank UStack_60;
            Data.Rank UStack_40;

            pSVar4 = EFJNFCBLEFK.guild_name;
            pSVar3 = EFJNFCBLEFK.nickname;
            iVar1 = EFJNFCBLEFK.best_season_damage;
            iVar2 = EFJNFCBLEFK.rank;
            this.JNGNLKAOGGM.userID = EFJNFCBLEFK.userID;
            this.JNGNLKAOGGM.best_season_damage = iVar1;
            this.JNGNLKAOGGM.rank = iVar2;
            this.JNGNLKAOGGM.guild_name = pSVar4;
            this.JNGNLKAOGGM.nickname = pSVar3;
            UStack_40.userID = EFJNFCBLEFK.userID;
            UStack_40.best_season_damage = EFJNFCBLEFK.best_season_damage;
            UStack_40.rank = EFJNFCBLEFK.rank;
            UStack_40.guild_name = EFJNFCBLEFK.guild_name;
            UStack_40.nickname = EFJNFCBLEFK.nickname;
            this.SetRank(UStack_40);
            UStack_60.userID = EFJNFCBLEFK.userID;
            UStack_60.best_season_damage = EFJNFCBLEFK.best_season_damage;
            UStack_60.rank = EFJNFCBLEFK.rank;
            UStack_60.guild_name = EFJNFCBLEFK.guild_name;
            UStack_60.nickname = EFJNFCBLEFK.nickname;
            this.SetGrade(UStack_60);
            UStack_80.userID = EFJNFCBLEFK.userID;
            UStack_80.best_season_damage = EFJNFCBLEFK.best_season_damage;
            UStack_80.rank = EFJNFCBLEFK.rank;
            UStack_80.guild_name = EFJNFCBLEFK.guild_name;
            UStack_80.nickname = EFJNFCBLEFK.nickname;
            this.SetInfo(UStack_80);
            return;
        }

        public void SetGrade(Data.Rank EFJNFCBLEFK)
        {
            int iVar1;
            UILabel EPJCBLKHBGN;
            UISprite AFGHGGHIJIN;

            AFGHGGHIJIN = this.BCOELJHJLHC;
            EPJCBLKHBGN = this.KHFLALBJNGK;
            iVar1 = EFJNFCBLEFK.best_season_damage;
            UIUtilityClass.SetWorldBossGrade_Season(AFGHGGHIJIN, EPJCBLKHBGN, iVar1);
            return;
        }

        public void SetInfo(Data.Rank EFJNFCBLEFK)
        {
            bool value;
            bool bVar1;
            string pSVar2;
            UserInfo this_00;
            GameObject pGVar3;
            UIButton x;
            Transform x_00;
            UILabel this_01;
            UserInfoObj GStack_108;

            this.LJGPIBIDCMC.text = EFJNFCBLEFK.nickname;
            this.DBFEOLNAMEC.text = EFJNFCBLEFK.guild_name;
            this_01 = this.MGAMMOBCNBC;
            pSVar2 = Inlined.FUN_024e6208(EFJNFCBLEFK.best_season_damage, "N0");
            this_01.text = pSVar2;
            pSVar2 = EFJNFCBLEFK.nickname;
            this_00 = UserInfo.Instance;
            GStack_108 = this_00.UserInfoObj;
            value = pSVar2.Equals(GStack_108.mGameNickName);
            x = this.FPDGPNENFOL;
            bVar1 = x != null;
            if (bVar1)
            {
                pGVar3 = this.FPDGPNENFOL.gameObject;
                pGVar3.SetActive(!value);
            }
            x_00 = this.LOOBBJGDEEF;
            bVar1 = x_00 != null;
            if (bVar1)
            {
                pGVar3 = this.LOOBBJGDEEF.gameObject;
                pGVar3.SetActive(value);
            }
            return;
        }

        public void SetRank(Data.Rank EFJNFCBLEFK)
        {
            GameObject pGVar1;
            string LNENGBAHBKI;
            string ppSVar2;
            UISprite this_00;
            UILabel pUVar3;

            pGVar1 = this.MGHIAHPGFPB.gameObject;
            pGVar1.SetActive(false);
            pGVar1 = this.PCEANLHIDFD.gameObject;
            pGVar1.SetActive(false);
            switch (EFJNFCBLEFK.rank)
            {
                case 0:
                    pUVar3 = this.PCEANLHIDFD;
                    LNENGBAHBKI = "-";
                    pUVar3.text = LNENGBAHBKI;
                    pUVar3 = this.PCEANLHIDFD;
                    pGVar1 = pUVar3.gameObject;
                    pGVar1.SetActive(true);
                    return;
                case 1:
                    this_00 = this.MGHIAHPGFPB;
                    ppSVar2 = "ui_guild_rank_icon01";
                    break;
                case 2:
                    this_00 = this.MGHIAHPGFPB;
                    ppSVar2 = "ui_guild_rank_icon02";
                    break;
                case 3:
                    this_00 = this.MGHIAHPGFPB;
                    ppSVar2 = "ui_guild_rank_icon03";
                    break;
                default:
                    pUVar3 = this.PCEANLHIDFD;
                    LNENGBAHBKI = Inlined.FUN_024e6208(EFJNFCBLEFK.rank, "N0");
                    pUVar3.text = LNENGBAHBKI;
                    pUVar3 = this.PCEANLHIDFD;
                    pGVar1 = pUVar3.gameObject;
                    pGVar1.SetActive(true);
                    return;
            }
            this_00.spriteName = ppSVar2;
            pGVar1 = this.MGHIAHPGFPB.gameObject;
            pGVar1.SetActive(true);
            return;
        }
    }

    public struct Data
    {
        public My_Info my_info;
        public List<Rank> rank_list;

        public struct My_Info
        {
            public int best_season_damage;
            public int rank;
        }

        public struct Rank
        {
            public string nickname;
            public string guild_name;
            public int best_season_damage;
            public int rank;
            public long userID;
        }
    }

    public void Start()
    {
        Transform pTVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        WorldBossManager this_02;
        WorldBossManager.WorldBossMain WStack_c0;
        int iStack_34;

        pTVar1 = this.transform;
        pTVar2 = pTVar1.Find("Group_List/Scroll View/Grid");
        var this_00 = pTVar2.GetComponent<UI_UPGridReuse>();
        this.KNLGJKILICE = this_00;
        this_00.InitSlots<Slot>(this.InitSlot);
        this.SetSlot_Me();
        this.SetState();
        pTVar2 = pTVar1.Find("Group_Text_Info/Text01");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("arena_0006");
        pUVar3.text = pSVar5;
        pTVar1 = pTVar1.Find("Group_Top_Info/Img_Light/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("guild_default_50");
        this_02 = WorldBossManager.Instance;
        WStack_c0 = this_02.mWorldBossMain;
        iStack_34 = (7) - (WStack_c0.mSeason_info.mOpen_day);
        pSVar5 = UtilityClass.StrFormat(pSVar5, iStack_34);
        pUVar3.text = pSVar5;
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        Slot this_00;
        List<Data.Rank> this_01;
        Data.Rank UStack_70;
        Data.Rank UStack_50;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        this_01 = this.FNEDCPPCJAL.rank_list;
        UStack_50 = this_01[FGNBLEPEEJI];
        UStack_70.guild_name = UStack_50.guild_name;
        UStack_70.nickname = UStack_50.nickname;
        UStack_70.userID = UStack_50.userID;
        UStack_70.best_season_damage = UStack_50.best_season_damage;
        UStack_70.rank = UStack_50.rank;
        this_00.SetData(UStack_70);
        return;
    }

    public void SetSlot_Me()
    {
        Transform pTVar1;
        GameObject this_00;
        Slot pUVar2;
        UserInfo this_01;
        Data.Rank UStack_118;
        UserInfoObj GStack_f8;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Top_Info/Bar00");
        this_00 = pTVar1.gameObject;
        pUVar2 = this_00.AddComponent<Slot>();
        this.EGACLIHAPHO = pUVar2;
        this_01 = UserInfo.Instance;
        GStack_f8 = this_01.UserInfoObj;
        UStack_118.nickname = GStack_f8.mGameNickName;
        UStack_118.guild_name = null;
        UStack_118.best_season_damage = 0;
        UStack_118.rank = 0;
        UStack_118.userID = 0;
        this.EGACLIHAPHO.SetData(UStack_118);
        return;
    }

    public void SetState()
    {
        NetworkManager this_00;
        HttpData_GetWorldBossTotalRanking BMNGCPCMGPJ;

        this_00 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_00.SendPacket<HttpData_GetWorldBossTotalRanking>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            int NFCBLLCLGHM;
            UserInfo this_01;
            UI_UPGridReuse this_02;
            List<Data.Rank> this_03;
            Data UVar1;
            Data.Rank UStack_128;
            UserInfoObj GStack_108;

            UVar1 = this.ParseData(KPKFOPLHEJN);
            this.FNEDCPPCJAL = UVar1;
            this_01 = UserInfo.Instance;
            GStack_108 = this_01.UserInfoObj;
            UStack_128.best_season_damage = this.FNEDCPPCJAL.my_info.best_season_damage;
            UStack_128.rank = this.FNEDCPPCJAL.my_info.rank;
            UStack_128.nickname = GStack_108.mGameNickName;
            UStack_128.guild_name = null;
            UStack_128.userID = 0;
            this.EGACLIHAPHO.SetData(UStack_128);
            this_03 = this.FNEDCPPCJAL.rank_list;
            this_02 = this.KNLGJKILICE;
            NFCBLLCLGHM = this_03.Count;
            this_02.UpdateSlotDatas(NFCBLLCLGHM);
            return;
        }, true);
        return;
    }

    public Data ParseData(Dictionary<string, object> KPKFOPLHEJN)
    {
        bool bVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        Dictionary<string, object> pDVar7;
        object pUVar8;
        List<object> this_00;
        List<Data.Rank> this_01;
        string pSVar9;
        string pSVar10;
        long iVar11;
        int index;
        Data UVar12;
        Data.Rank UStack_80;

        pDVar7 = KPKFOPLHEJN["my_info"] as Dictionary<string, object>;
        pUVar8 = pDVar7["best_season_damage"];
        UVar12.my_info.best_season_damage = Convert.ToInt32(pUVar8);
        pUVar8 = pDVar7["rank"];
        iVar4 = Convert.ToInt32(pUVar8);
        this_00 = KPKFOPLHEJN["rank_list"] as List<object>;
        this_01 = new();
        index = 0;
        while (true)
        {
            iVar6 = this_00.Count;
            if ((iVar6) <= (index))
            {
                UVar12.my_info.rank = iVar4;
                UVar12.rank_list = this_01;
                return UVar12;
            }
            pDVar7 = this_00[index] as Dictionary<string, object>;
            if ((pDVar7) == (null))
            {
                break;
            }
            pUVar8 = pDVar7["nickname"];
            pSVar9 = Convert.ToString(pUVar8);
            pUVar8 = pDVar7["guild_name"];
            pSVar10 = Convert.ToString(pUVar8);
            pUVar8 = pDVar7["best_season_damage"];
            iVar6 = Convert.ToInt32(pUVar8);
            pUVar8 = pDVar7["rank"];
            iVar5 = Convert.ToInt32(pUVar8);
            bVar3 = pDVar7.ContainsKey("user_id");
            if (bVar3)
            {
                pUVar8 = pDVar7["user_id"];
                iVar11 = Convert.ToInt64(pUVar8);
            }
            else
            {
                iVar11 = 0;
            }
            UStack_80.userID = iVar11;
            UStack_80.nickname = pSVar9;
            UStack_80.guild_name = pSVar10;
            UStack_80.best_season_damage = iVar6;
            UStack_80.rank = iVar5;
            this_01.Add(UStack_80);
            index = (index) + (1);
        }
        return new();
    }
}