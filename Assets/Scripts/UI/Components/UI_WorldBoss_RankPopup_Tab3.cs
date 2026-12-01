using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;
using static UI_Sort;
using static UPResourceManager;

public class UI_WorldBoss_RankPopup_Tab3 : MonoBehaviour
{
    private Dictionary<int, Data> PMJEKHBNAJB;
    private UI_UPGridReuse KNLGJKILICE;
    private int LAKCHBIFDOA;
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
        private UILabel GNJINHONFGN;
        private Transform LOOBBJGDEEF;
        private Rank JNGNLKAOGGM;
        private UIButton FPDGPNENFOL;

        public void Awake()
        {
            bool bVar1;
            Transform pTVar2;
            Transform pTVar3;
            UISprite pUVar4;
            UILabel pUVar5;
            UIButton this_00;
            GameObject this_01;
            TableManager this_03;
            string LNENGBAHBKI;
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
            pTVar3 = pTVar2.Find("Item/Label_Score");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.GNJINHONFGN = pUVar5;
            pTVar3 = pTVar2.Find("Me");
            this.LOOBBJGDEEF = pTVar3;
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
            this_03 = TableManager.Instance;
            LNENGBAHBKI = this_03.GetDescription("friend_default_007");
            pUVar5.text = LNENGBAHBKI;
            return;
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

        public void SetData(int IDMNGAEOCBB, Rank EFJNFCBLEFK, bool HJBLBFKJBLC)
        {
            Rank EFJNFCBLEFK_00;
            Rank UStack_90;
            Rank UStack_70;
            Rank UStack_50;

            UStack_50 = EFJNFCBLEFK;
            EFJNFCBLEFK_00 = UStack_50;
            this.SetRank(EFJNFCBLEFK_00);
            UStack_70 = EFJNFCBLEFK;
            this.SetGrade(0, UStack_70, HJBLBFKJBLC);
            UStack_90 = EFJNFCBLEFK;
            this.SetInfo(IDMNGAEOCBB, UStack_90);
            return;
        }

        public void SetGrade(int IDMNGAEOCBB, Rank EFJNFCBLEFK, bool HJBLBFKJBLC)
        {
            int iVar2;
            UILabel EPJCBLKHBGN;
            UISprite AFGHGGHIJIN;

            AFGHGGHIJIN = this.BCOELJHJLHC;
            EPJCBLKHBGN = this.KHFLALBJNGK;
            iVar2 = EFJNFCBLEFK.best_damage;
            if (HJBLBFKJBLC)
            {
                UIUtilityClass.SetWorldBossGrade_Season(AFGHGGHIJIN, EPJCBLKHBGN, iVar2);
                return;
            }
            UIUtilityClass.SetWorldBossGrade_Boss(AFGHGGHIJIN, EPJCBLKHBGN, iVar2);
            return;
        }

        public void SetInfo(int IDMNGAEOCBB, Rank EFJNFCBLEFK)
        {
            bool value;
            bool bVar2;
            string pSVar3;
            UserInfo this_00;
            GameObject pGVar4;
            TableManager this_01;
            string ppSVar5;
            UIButton x;
            Transform x_00;
            UILabel pUVar6;
            UserInfoObj GStack_118;

            this.LJGPIBIDCMC.text = EFJNFCBLEFK.nickname;
            this.DBFEOLNAMEC.text = EFJNFCBLEFK.guild_name;
            pUVar6 = this.MGAMMOBCNBC;
            pSVar3 = Inlined.FUN_024e6208(EFJNFCBLEFK.best_damage, "N0");
            pUVar6.text = pSVar3;
            pSVar3 = EFJNFCBLEFK.nickname;
            this_00 = UserInfo.Instance;
            GStack_118 = this_00.UserInfoObj;
            value = pSVar3.Equals(GStack_118.mGameNickName);
            x = this.FPDGPNENFOL;
            bVar2 = x != null;
            if (bVar2)
            {
                pGVar4 = this.FPDGPNENFOL.gameObject;
                pGVar4.SetActive(!value);
            }
            x_00 = this.LOOBBJGDEEF;
            bVar2 = x_00 != null;
            if (bVar2)
            {
                pGVar4 = this.LOOBBJGDEEF.gameObject;
                pGVar4.SetActive(value);
            }
            pUVar6 = this.GNJINHONFGN;
            if ((IDMNGAEOCBB) == (0))
            {
                this_01 = TableManager.Instance;
                ppSVar5 = "worldboss004";
            }
            else
            {
                this_01 = TableManager.Instance;
                ppSVar5 = "worldboss018";
            }
            pSVar3 = this_01.GetDescription(ppSVar5);
            pUVar6.text = pSVar3;
            return;
        }

        public void SetRank(Rank EFJNFCBLEFK)
        {
            int iVar1;
            int iVar2;
            GameObject pGVar3;
            string pSVar4;
            string ppSVar5;
            UISprite pUVar6;
            UILabel pUVar7;
            long iVar8;

            pSVar4 = EFJNFCBLEFK.nickname;
            iVar8 = EFJNFCBLEFK.userID;
            iVar1 = EFJNFCBLEFK.best_damage;
            iVar2 = EFJNFCBLEFK.rank;
            pUVar6 = this.MGHIAHPGFPB;
            this.JNGNLKAOGGM.guild_name = EFJNFCBLEFK.guild_name;
            this.JNGNLKAOGGM.nickname = pSVar4;
            this.JNGNLKAOGGM.userID = iVar8;
            this.JNGNLKAOGGM.best_damage = iVar1;
            this.JNGNLKAOGGM.rank = iVar2;
            pGVar3 = pUVar6.gameObject;
            pGVar3.SetActive(false);
            pGVar3 = this.PCEANLHIDFD.gameObject;
            pGVar3.SetActive(false);
            switch (EFJNFCBLEFK.rank)
            {
                case 0:
                    pUVar7 = this.PCEANLHIDFD;
                    pSVar4 = "-";
                    pUVar7.text = pSVar4;
                    pUVar7 = this.PCEANLHIDFD;
                    pGVar3 = pUVar7.gameObject;
                    pGVar3.SetActive(true);
                    return;
                case 1:
                    pUVar6 = this.MGHIAHPGFPB;
                    ppSVar5 = "ui_guild_rank_icon01";
                    break;
                case 2:
                    pUVar6 = this.MGHIAHPGFPB;
                    ppSVar5 = "ui_guild_rank_icon02";
                    break;
                case 3:
                    pUVar6 = this.MGHIAHPGFPB;
                    ppSVar5 = "ui_guild_rank_icon03";
                    break;
                default:
                    pUVar7 = this.PCEANLHIDFD;
                    pSVar4 = Inlined.FUN_024e6208(EFJNFCBLEFK.rank, "N0");
                    pUVar7.text = pSVar4;
                    pUVar7 = this.PCEANLHIDFD;
                    pGVar3 = pUVar7.gameObject;
                    pGVar3.SetActive(true);
                    return;
            }
            pUVar6.spriteName = ppSVar5;
            pGVar3 = this.MGHIAHPGFPB.gameObject;
            pGVar3.SetActive(true);
            return;
        }
    }

    public struct Data_Season
    {
        public My_Info my_info;
        public List<Rank> rank_list;
    }

    public struct Data_Boss
    {
        public int boss_id;
        public My_Info my_info;
        public List<Rank> rank_list;
    }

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

    public struct Data
    {
        public Data_Season mSeason;
        public Data_Boss mBoss;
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
        string pSVar7;
        UILabel this_06;
        int uVar9;

        pTVar1 = this.transform;
        pTVar2 = TableManager.Instance;
        pGVar3 = pTVar2.GetChapters(ChapterType.World_Boss);
        var stages = new StageStr[pGVar3.Length];
        if ((0) < (pGVar3.Length))
        {
            uVar9 = 0;
            while (true)
            {
                pTVar2 = TableManager.Instance;
                this_01 = pTVar2.GetStageList(pGVar3[uVar9].mID);
                var auStack_158_00 = this_01[0];
                var auStack_250 = auStack_158_00;
                stages[uVar9] = auStack_250;
                uVar9 = (uVar9) + (1);
                if ((pGVar3.Length) <= (uVar9))
                {
                    break;
                }
            }
        }
        pTVar6 = pTVar1.Find("Group_Top_Info/Btn_DropList");
        this_02 = pTVar6.gameObject;
        this_03 = this_02.AddComponent<UI_Sort>();
        EEMFCPFOACA = new MenuData[4];
        pTVar2 = TableManager.Instance;
        pSVar7 = pTVar2.GetDescription("worldboss014");
        var auStack_158 = new MenuData();
        Inlined.FUN_01db5c10(ref auStack_158, pSVar7, () =>
        {
            this.SetState(0);
            return;
        });
        EEMFCPFOACA[0] = auStack_158;
        auStack_158 = new();
        Inlined.FUN_01db5c10(ref auStack_158, stages[0].mStage_NameStr, () =>
        {
            StageStr[] pGVar2;
            pGVar2 = stages;
            this.SetState(pGVar2[0].mID);
            return;
        });
        EEMFCPFOACA[1] = auStack_158;
        auStack_158 = new();
        Inlined.FUN_01db5c10(ref auStack_158, stages[1].mStage_NameStr, () =>
        {
            StageStr[] pGVar2;
            pGVar2 = stages;
            this.SetState(pGVar2[1].mID);
            return;
        });
        EEMFCPFOACA[2] = auStack_158;
        auStack_158 = new();
        Inlined.FUN_01db5c10(ref auStack_158, stages[2].mStage_NameStr, () =>
        {
            StageStr[] pGVar2;
            pGVar2 = stages;
            this.SetState(pGVar2[2].mID);
            return;
        });
        EEMFCPFOACA[3] = auStack_158;
        auStack_158 = new();
        this_03.Init(EEMFCPFOACA);
        pTVar6 = pTVar1.Find("Group_List/Scroll View/Grid");
        var this_04 = pTVar6.GetComponent<UI_UPGridReuse>();
        this.KNLGJKILICE = this_04;
        this_04.InitSlots<Slot>(this.InitSlot);
        this.SetSlot_Me();
        this.SetState(0);
        pTVar1 = pTVar1.Find("Group_Text_Info/Text01");
        this_06 = pTVar1.GetComponent<UILabel>();
        pTVar2 = TableManager.Instance;
        pSVar7 = pTVar2.GetDescription("arena_0006");
        this_06.text = pSVar7;
        return;
    }

    public UI_WorldBoss_RankPopup_Tab3()
    {
        Dictionary<int, Data> this_00;

        this_00 = new();
        this.PMJEKHBNAJB = this_00;
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        Slot this_00;
        int key;
        Rank EFJNFCBLEFK;
        bool HJBLBFKJBLC;
        Dictionary<int, Data> this_01;
        Rank UStack_c0;
        Rank UStack_a0;
        Rank UStack_78;
        Data UStack_58;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        this_01 = this.PMJEKHBNAJB;
        key = this.LAKCHBIFDOA;
        if ((key) == (0))
        {
            UStack_58 = this_01[0];
            UStack_78 = UStack_58.mSeason.rank_list[FGNBLEPEEJI];
            HJBLBFKJBLC = true;
            UStack_a0.guild_name = UStack_78.guild_name;
            UStack_a0.nickname = UStack_78.nickname;
            UStack_a0.userID = UStack_78.userID;
            UStack_a0.best_damage = UStack_78.best_damage;
            UStack_a0.rank = UStack_78.rank;
            key = 0;
            EFJNFCBLEFK = UStack_a0;
        }
        else
        {
            UStack_58 = this_01[key];
            UStack_78 = UStack_58.mBoss.rank_list[FGNBLEPEEJI];
            HJBLBFKJBLC = false;
            UStack_c0.guild_name = UStack_78.guild_name;
            UStack_c0.nickname = UStack_78.nickname;
            UStack_c0.userID = UStack_78.userID;
            UStack_c0.best_damage = UStack_78.best_damage;
            UStack_c0.rank = UStack_78.rank;
            EFJNFCBLEFK = UStack_c0;
        }
        this_00.SetData(key, EFJNFCBLEFK, HJBLBFKJBLC);
        return;
    }

    public void SetSlot_Me()
    {
        Transform pTVar1;
        GameObject this_00;
        Slot pUVar2;
        UserInfo this_01;
        Rank UStack_118;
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
        this.EGACLIHAPHO.SetData(this.LAKCHBIFDOA, UStack_118, false);
        return;
    }

    public void SetState(int IDMNGAEOCBB)
    {
        int iVar1;
        bool bVar2;
        NetworkManager this_01;
        HttpData_GetWorldBossCommunityRanking BMNGCPCMGPJ;
        Dictionary<int, Data> pDVar3;
        
        var stageID = IDMNGAEOCBB;
        pDVar3 = this.PMJEKHBNAJB;
        this.LAKCHBIFDOA = IDMNGAEOCBB;
        bVar2 = pDVar3.ContainsKey(stageID);
        if (bVar2)
        {
            iVar1 = this.LAKCHBIFDOA;
            pDVar3 = this.PMJEKHBNAJB;
            var auStack_78 = pDVar3[stageID];
            var auStack_a0 = auStack_78;
            this.SetState_1(iVar1, auStack_a0);
            return;
        }
        this_01 = NetworkManager.Instance;
        iVar1 = stageID;
        BMNGCPCMGPJ = new(iVar1);
        this_01.SendPacket<HttpData_GetWorldBossCommunityRanking>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            Dictionary<int, Data> this_00;

            var auStack_88 = this.ParseData(KPKFOPLHEJN);
            this_00 = this.PMJEKHBNAJB;
            this_00.Add(stageID, auStack_88);
            this.SetState_1(this.LAKCHBIFDOA, auStack_88);
            return;
        }, true);
        return;
    }

    public void SetState_1(int IDMNGAEOCBB, Data HHHAAPFAKPI)
    {
        int NFCBLLCLGHM;
        UserInfo pUVar2;
        UI_UPGridReuse this_00;
        List<Rank> this_01;
        Rank UStack_158;
        Rank UStack_138;
        UserInfoObj GStack_118;

        if ((IDMNGAEOCBB) == (0))
        {
            pUVar2 = UserInfo.Instance;
            GStack_118 = pUVar2.UserInfoObj;
            UStack_138.best_damage = HHHAAPFAKPI.mSeason.my_info.best_damage;
            UStack_138.rank = HHHAAPFAKPI.mSeason.my_info.rank;
            UStack_138.nickname = GStack_118.mGameNickName;
            UStack_138.guild_name = null;
            UStack_138.userID = 0;
            this.EGACLIHAPHO.SetData(0, UStack_138, true);
            this_01 = HHHAAPFAKPI.mSeason.rank_list;
        }
        else
        {
            pUVar2 = UserInfo.Instance;
            GStack_118 = pUVar2.UserInfoObj;
            UStack_158.best_damage = HHHAAPFAKPI.mBoss.my_info.best_damage;
            UStack_158.rank = HHHAAPFAKPI.mBoss.my_info.rank;
            UStack_158.nickname = GStack_118.mGameNickName;
            UStack_158.guild_name = null;
            UStack_158.userID = 0;
            this.EGACLIHAPHO.SetData(IDMNGAEOCBB, UStack_158, false);
            this_01 = HHHAAPFAKPI.mBoss.rank_list;
        }
        this_00 = this.KNLGJKILICE;
        NFCBLLCLGHM = this_01.Count;
        this_00.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    public Data ParseData(Dictionary<string, object> KPKFOPLHEJN)
    {
        My_Info UVar1;
        bool bVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        Dictionary<string, object> pDVar10;
        Dictionary<string, object> pDVar11;
        object pUVar12;
        List<object> pLVar13;
        List<Rank> this_00;
        List<Rank> this_01;
        string pSVar14;
        string pSVar15;
        long iVar16;
        int iVar20;
        Rank UStack_80;

        Data __return_storage_ptr__ = new();

        pDVar10 = KPKFOPLHEJN["season_info"] as Dictionary<string, object>;
        pDVar11 = pDVar10["my_info"] as Dictionary<string, object>;
        pUVar12 = pDVar11["best_season_damage"];
        iVar5 = Convert.ToInt32(pUVar12);
        pUVar12 = pDVar11["rank"];
        iVar6 = Convert.ToInt32(pUVar12);
        pLVar13 = pDVar10["rank_list"] as List<object>;
        this_00 = new();
        iVar20 = 0;
        while (true)
        {
            iVar7 = pLVar13.Count;
            if ((iVar7) <= (iVar20))
            {
                break;
            }
            pDVar10 = pLVar13[iVar20] as Dictionary<string, object>;
            pUVar12 = pDVar10["nickname"];
            pSVar14 = Convert.ToString(pUVar12);
            pUVar12 = pDVar10["guild_name"];
            pSVar15 = Convert.ToString(pUVar12);
            pUVar12 = pDVar10["best_season_damage"];
            iVar7 = Convert.ToInt32(pUVar12);
            pUVar12 = pDVar10["rank"];
            iVar9 = Convert.ToInt32(pUVar12);
            bVar4 = pDVar10.ContainsKey("user_id");
            if (bVar4)
            {
                pUVar12 = pDVar10["user_id"];
                iVar16 = Convert.ToInt64(pUVar12);
            }
            else
            {
                iVar16 = 0;
            }
            UStack_80.userID = iVar16;
            UStack_80.nickname = pSVar14;
            UStack_80.guild_name = pSVar15;
            UStack_80.best_damage = iVar7;
            UStack_80.rank = iVar9;
            this_00.Add(UStack_80);
            iVar20 = (iVar20) + (1);
        }
        this_00.Sort((Rank LGMPNDOONNL, Rank OAFDACCHLCL) =>
        {
            int iVar1;
            int iVar2;
            int iVar3;

            iVar2 = LGMPNDOONNL.rank;
            iVar1 = OAFDACCHLCL.rank;
            if ((iVar2) == (iVar1))
            {
                return 0;
            }
            if ((iVar2) != (0))
            {
                if ((iVar1) != (0))
                {
                    iVar3 = Inlined.FUN_024e6118(LGMPNDOONNL.rank, iVar1);
                    return iVar3;
                }
                return -(1);
            }
            return 1;
        });
        pLVar13 = KPKFOPLHEJN["boss_list"] as List<object>;
        UVar1.rank = iVar6;
        UVar1.best_damage = iVar5;
        iVar5 = pLVar13.Count;
        if ((iVar5) < (1))
        {
            iVar5 = 0;
            iVar6 = 0;
            iVar7 = 0;
            this_01 = null;
            __return_storage_ptr__.mSeason.my_info = UVar1;
            __return_storage_ptr__.mSeason.rank_list = this_00;
            __return_storage_ptr__.mBoss.boss_id = iVar5;
            __return_storage_ptr__.mBoss.my_info.best_damage = iVar6;
            __return_storage_ptr__.mBoss.my_info.rank = iVar7;
            __return_storage_ptr__.mBoss.rank_list = this_01;
            return __return_storage_ptr__;
        }
        pDVar10 = pLVar13[0] as Dictionary<string, object>;
        pUVar12 = pDVar10["boss_id"];
        iVar5 = Convert.ToInt32(pUVar12);
        pDVar11 = pDVar10["my_info"] as Dictionary<string, object>;
        pUVar12 = pDVar11["best_damage"];
        iVar6 = Convert.ToInt32(pUVar12);
        pUVar12 = pDVar11["rank"];
        iVar7 = Convert.ToInt32(pUVar12);
        pLVar13 = pDVar10["rank_list"] as List<object>;
        this_01 = new();
        iVar20 = 0;
        while (true)
        {
            iVar9 = pLVar13.Count;
            if ((iVar9) <= (iVar20))
            {
                break;
            }
            pDVar10 = pLVar13[iVar20] as Dictionary<string, object>;
            pUVar12 = pDVar10["nickname"];
            pSVar14 = Convert.ToString(pUVar12);
            pUVar12 = pDVar10["guild_name"];
            pSVar15 = Convert.ToString(pUVar12);
            pUVar12 = pDVar10["best_damage"];
            iVar9 = Convert.ToInt32(pUVar12);
            pUVar12 = pDVar10["rank"];
            iVar8 = Convert.ToInt32(pUVar12);
            bVar4 = pDVar10.ContainsKey("user_id");
            if (bVar4)
            {
                pUVar12 = pDVar10["user_id"];
                iVar16 = Convert.ToInt64(pUVar12);
            }
            else
            {
                iVar16 = 0;
            }
            UStack_80.userID = iVar16;
            UStack_80.nickname = pSVar14;
            UStack_80.guild_name = pSVar15;
            UStack_80.best_damage = iVar9;
            UStack_80.rank = iVar8;
            this_01.Add(UStack_80);
            iVar20 = (iVar20) + (1);
        }
        this_01.Sort((Rank LGMPNDOONNL, Rank OAFDACCHLCL) =>
        {
            int iVar1;
            int iVar2;
            int iVar3;

            iVar2 = LGMPNDOONNL.rank;
            iVar1 = OAFDACCHLCL.rank;
            if ((iVar2) == (iVar1))
            {
                return 0;
            }
            if ((iVar2) != (0))
            {
                if ((iVar1) != (0))
                {
                    iVar3 = Inlined.FUN_024e6118(LGMPNDOONNL.rank, iVar1);
                    return iVar3;
                }
                return -(1);
            }
            return 1;
        });
        __return_storage_ptr__.mSeason.my_info = UVar1;
        __return_storage_ptr__.mSeason.rank_list = this_00;
        __return_storage_ptr__.mBoss.boss_id = iVar5;
        __return_storage_ptr__.mBoss.my_info.best_damage = iVar6;
        __return_storage_ptr__.mBoss.my_info.rank = iVar7;
        __return_storage_ptr__.mBoss.rank_list = this_01;
        return __return_storage_ptr__;
    }
}