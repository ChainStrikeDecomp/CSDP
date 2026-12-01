using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;
using static UI_Sort;

public class UI_WorldBoss_RankPopup_Tab2 : MonoBehaviour
{
    private Dictionary<int, Data> PMJEKHBNAJB;
    private UI_UPGridReuse KNLGJKILICE;
    private int BMDMKICPCOE;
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
                pSVar7 = pTVar6.GetDescription("worldboss018");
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
            iVar1 = EFJNFCBLEFK.best_damage;
            iVar2 = EFJNFCBLEFK.rank;
            this.JNGNLKAOGGM.userID = EFJNFCBLEFK.userID;
            this.JNGNLKAOGGM.best_damage = iVar1;
            this.JNGNLKAOGGM.rank = iVar2;
            this.JNGNLKAOGGM.guild_name = pSVar4;
            this.JNGNLKAOGGM.nickname = pSVar3;
            UStack_40.userID = EFJNFCBLEFK.userID;
            UStack_40.best_damage = EFJNFCBLEFK.best_damage;
            UStack_40.rank = EFJNFCBLEFK.rank;
            UStack_40.guild_name = EFJNFCBLEFK.guild_name;
            UStack_40.nickname = EFJNFCBLEFK.nickname;
            this.SetRank(UStack_40);
            UStack_60.userID = EFJNFCBLEFK.userID;
            UStack_60.best_damage = EFJNFCBLEFK.best_damage;
            UStack_60.rank = EFJNFCBLEFK.rank;
            UStack_60.guild_name = EFJNFCBLEFK.guild_name;
            UStack_60.nickname = EFJNFCBLEFK.nickname;
            this.SetGrade(UStack_60);
            UStack_80.userID = EFJNFCBLEFK.userID;
            UStack_80.best_damage = EFJNFCBLEFK.best_damage;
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
            iVar1 = EFJNFCBLEFK.best_damage;
            UIUtilityClass.SetWorldBossGrade_Boss(AFGHGGHIJIN, EPJCBLKHBGN, iVar1);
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
            pSVar2 = Inlined.FUN_024e6208(EFJNFCBLEFK.best_damage, "N0");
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
        public int boss_id;
        public My_Info my_info;
        public List<Rank> rank_list;

        public struct My_Info
        {
            public int best_damage;
            public int rank;
        }

        public struct Rank
        {
            public string nickname;
            public string guild_name;
            public int best_damage;
            public int rank;
            public long userID;
        }
    }

    public void Start()
    {
        Transform pTVar1;
        TableManager pTVar2;
        ChapterStr[] pGVar3;
        List<StageStr> this_01;
        Transform pTVar6;
        GameObject this_02;
        UI_Sort this_03;
        MenuData[] EEMFCPFOACA;
        UILabel this_06;
        string LNENGBAHBKI;
        int uVar8;

        pTVar1 = this.transform;
        pTVar2 = TableManager.Instance;
        pGVar3 = pTVar2.GetChapters(ChapterType.World_Boss);
        var stages = new StageStr[pGVar3.Length];
        if ((0) < (pGVar3.Length))
        {
            uVar8 = 0;
            while (true)
            {
                pTVar2 = TableManager.Instance;
                this_01 = pTVar2.GetStageList(pGVar3[uVar8].mID);
                var auStack_158_00 = this_01[0];
                var auStack_250 = auStack_158_00;
                stages[uVar8] = auStack_250;
                uVar8 = (uVar8) + (1);
                if ((pGVar3.Length) <= (uVar8))
                {
                    break;
                }
            }
        }
        pTVar6 = pTVar1.Find("Group_Top_Info/Btn_DropList");
        this_02 = pTVar6.gameObject;
        this_03 = this_02.AddComponent<UI_Sort>();
        EEMFCPFOACA = new MenuData[3];
        var auStack_158 = new MenuData();
        Inlined.FUN_01db5c10(ref auStack_158, stages[0].mStage_NameStr, () =>
        {
            StageStr[] pGVar2;
            pGVar2 = stages;
            this.SetState(pGVar2[0].mID);
            return;
        });
        EEMFCPFOACA[0] = auStack_158;
        auStack_158 = new();
        Inlined.FUN_01db5c10(ref auStack_158, stages[1].mStage_NameStr, () =>
        {
            StageStr[] pGVar2;
            pGVar2 = stages;
            this.SetState(pGVar2[1].mID);
            return;
        });
        EEMFCPFOACA[1] = auStack_158;
        auStack_158 = new();
        Inlined.FUN_01db5c10(ref auStack_158, stages[2].mStage_NameStr, () =>
        {
            StageStr[] pGVar2;
            pGVar2 = stages;
            this.SetState(pGVar2[2].mID);
            return;
        });
        EEMFCPFOACA[2] = auStack_158;
        this_03.Init(EEMFCPFOACA);
        pTVar6 = pTVar1.Find("Group_List/Scroll View/Grid");
        var this_04 = pTVar6.GetComponent<UI_UPGridReuse>();
        this.KNLGJKILICE = this_04;
        this_04.InitSlots<Slot>(this.InitSlot);
        this.SetSlot_Me();
        this.SetState(stages[0].mID);
        pTVar1 = pTVar1.Find("Group_Text_Info/Text01");
        this_06 = pTVar1.GetComponent<UILabel>();
        pTVar2 = TableManager.Instance;
        LNENGBAHBKI = pTVar2.GetDescription("arena_0006");
        this_06.text = LNENGBAHBKI;
        return;
    }

    public UI_WorldBoss_RankPopup_Tab2()
    {
        Dictionary<int, Data> this_00;

        this_00 = new();
        this.PMJEKHBNAJB = this_00;
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        Slot this_00;
        Data.Rank UStack_90;
        Data.Rank UStack_68;
        Data UStack_48;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        UStack_48 = this.PMJEKHBNAJB[this.BMDMKICPCOE];
        UStack_68 = UStack_48.rank_list[FGNBLEPEEJI];
        UStack_90.guild_name = UStack_68.guild_name;
        UStack_90.nickname = UStack_68.nickname;
        UStack_90.userID = UStack_68.userID;
        UStack_90.best_damage = UStack_68.best_damage;
        UStack_90.rank = UStack_68.rank;
        this_00.SetData(UStack_90);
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
        UStack_118.best_damage = 0;
        UStack_118.rank = 0;
        UStack_118.userID = 0;
        this.EGACLIHAPHO.SetData(UStack_118);
        return;
    }

    public void SetState(int BOPIODIANLI)
    {
        int KNDBPBKEGJA;
        bool bVar1;
        NetworkManager this_01;
        HttpData_GetWorldBossBossRanking BMNGCPCMGPJ;
        Dictionary<int, Data> pDVar2;

        var stageId = BOPIODIANLI;
        pDVar2 = this.PMJEKHBNAJB;
        this.BMDMKICPCOE = BOPIODIANLI;
        bVar1 = pDVar2.ContainsKey(stageId);
        if (bVar1)
        {
            pDVar2 = this.PMJEKHBNAJB;
            var auStack_58 = pDVar2[stageId];
            var auStack_70 = auStack_58;
            this.SetState_1(auStack_70);
            return;
        }
        this_01 = NetworkManager.Instance;
        KNDBPBKEGJA = stageId;
        BMNGCPCMGPJ = new(KNDBPBKEGJA);
        this_01.SendPacket<HttpData_GetWorldBossBossRanking>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            Dictionary<int, Data> this_01;

            var pIStack_68 = this.ParseData(KPKFOPLHEJN);
            this_01 = this.PMJEKHBNAJB;
            this_01.Add(stageId, pIStack_68);
            this.SetState_1(pIStack_68);
            return;
        }, true);
        return;
    }

    public void SetState_1(Data HHHAAPFAKPI)
    {
        int NFCBLLCLGHM;
        UserInfo this_00;
        UI_UPGridReuse this_01;
        Data.Rank UStack_138;
        UserInfoObj GStack_118;

        this_00 = UserInfo.Instance;
        GStack_118 = this_00.UserInfoObj;
        UStack_138.best_damage = HHHAAPFAKPI.my_info.best_damage;
        UStack_138.rank = HHHAAPFAKPI.my_info.rank;
        UStack_138.nickname = GStack_118.mGameNickName;
        UStack_138.guild_name = null;
        UStack_138.userID = 0;
        this.EGACLIHAPHO.SetData(UStack_138);
        this_01 = this.KNLGJKILICE;
        NFCBLLCLGHM = HHHAAPFAKPI.rank_list.Count;
        this_01.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    public Data ParseData(Dictionary<string, object> KPKFOPLHEJN)
    {
        long iVar2;
        bool bVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        List<object> pLVar9;
        Dictionary<string, object> pDVar10;
        object pUVar11;
        Dictionary<string, object> this_00;
        List<Data.Rank> this_01;
        string pSVar12;
        string pSVar13;
        long iVar14;
        int index;
        Data.Rank UStack_80;
        Data __return_storage_ptr__ = new();

        pLVar9 = KPKFOPLHEJN["boss_list"] as List<object>;
        iVar4 = pLVar9.Count;
        if ((iVar4) < (1))
        {
            iVar4 = 0;
            iVar5 = 0;
            iVar6 = 0;
            this_01 = null;
            __return_storage_ptr__.boss_id = iVar4;
            __return_storage_ptr__.my_info.best_damage = iVar5;
            __return_storage_ptr__.my_info.rank = iVar6;
            __return_storage_ptr__.rank_list = this_01;
            return __return_storage_ptr__;
        }
        pDVar10 = pLVar9[0] as Dictionary<string, object>;
        pUVar11 = pDVar10["boss_id"];
        iVar4 = Convert.ToInt32(pUVar11);
        this_00 = pDVar10["my_info"] as Dictionary<string, object>;
        pUVar11 = this_00["best_damage"];
        iVar5 = Convert.ToInt32(pUVar11);
        pUVar11 = this_00["rank"];
        iVar6 = Convert.ToInt32(pUVar11);
        pLVar9 = pDVar10["rank_list"] as List<object>;
        this_01 = new();
        index = 0;
        while (true)
        {
            iVar8 = pLVar9.Count;
            if ((iVar8) <= (index))
            {
                break;
            }
            pDVar10 = pLVar9[index] as Dictionary<string, object>;
            pUVar11 = pDVar10["nickname"];
            pSVar12 = Convert.ToString(pUVar11);
            pUVar11 = pDVar10["guild_name"];
            pSVar13 = Convert.ToString(pUVar11);
            pUVar11 = pDVar10["best_damage"];
            iVar8 = Convert.ToInt32(pUVar11);
            pUVar11 = pDVar10["rank"];
            iVar7 = Convert.ToInt32(pUVar11);
            bVar3 = pDVar10.ContainsKey("user_id");
            if (bVar3)
            {
                pUVar11 = pDVar10["user_id"];
                iVar14 = Convert.ToInt64(pUVar11);
            }
            else
            {
                iVar14 = 0;
            }
            UStack_80.userID = iVar14;
            UStack_80.nickname = pSVar12;
            UStack_80.guild_name = pSVar13;
            UStack_80.best_damage = iVar8;
            UStack_80.rank = iVar7;
            this_01.Add(UStack_80);
            index = (index) + (1);
        }
        __return_storage_ptr__.boss_id = iVar4;
        __return_storage_ptr__.my_info.best_damage = iVar5;
        __return_storage_ptr__.my_info.rank = iVar6;
        __return_storage_ptr__.rank_list = this_01;
        return __return_storage_ptr__;
    }
}