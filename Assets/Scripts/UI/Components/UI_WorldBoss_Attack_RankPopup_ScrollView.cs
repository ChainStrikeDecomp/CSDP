using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;

public class UI_WorldBoss_Attack_RankPopup_ScrollView : MonoBehaviour
{
    private Data FNEDCPPCJAL;
    private UI_UPGridReuse KNLGJKILICE;
    private Slot EGACLIHAPHO;
    private HttpData_GetWorldBossAttackRanking.eRANKING_TYPE CONAEDDDBOI;

    public class Slot : MonoBehaviour
    {
        private UISprite MGHIAHPGFPB;
        private UILabel PCEANLHIDFD;
        private UILabel LJGPIBIDCMC;
        private UILabel DBFEOLNAMEC;
        private UILabel BOMLNIHGMIG;
        private UILabel HHMAEFONJGD;
        private GameObject DAADAPAKGPI;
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
            GameObject pGVar6;
            UIButton this_00;
            TableManager this_02;
            string LNENGBAHBKI;
            List<EventDelegate> GKMEFHBPPKM;

            pTVar2 = this.transform;
            pTVar3 = pTVar2.Find("Group_Info/Group_Rank/Icon_Rank");
            pUVar4 = pTVar3.GetComponent<UISprite>();
            this.MGHIAHPGFPB = pUVar4;
            pTVar3 = pTVar2.Find("Group_Info/Group_Rank/Label_Rank");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.PCEANLHIDFD = pUVar5;
            pTVar3 = pTVar2.Find("Group_Info/Group_Name/Label_Name");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.LJGPIBIDCMC = pUVar5;
            pTVar3 = pTVar2.Find("Group_Info/Group_Name/Label_Guild");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.DBFEOLNAMEC = pUVar5;
            pTVar3 = pTVar2.Find("Group_Info/Label_Num");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.BOMLNIHGMIG = pUVar5;
            pTVar3 = pTVar2.Find("Group_Info/Label_Point");
            pUVar5 = pTVar3.GetComponent<UILabel>();
            this.HHMAEFONJGD = pUVar5;
            pTVar3 = pTVar2.Find("Group_Info/Group_Name/Icon");
            bVar1 = pTVar3 != null;
            if (bVar1)
            {
                pTVar3 = pTVar2.Find("Group_Info/Group_Name/Icon");
                pGVar6 = pTVar3.gameObject;
                this.DAADAPAKGPI = pGVar6;
            }
            pTVar3 = pTVar2.Find("UI_WorldBoss_Attack_RankPopup_Btn_Visit");
            bVar1 = pTVar3 != null;
            if (bVar1)
            {
                pTVar3 = pTVar2.Find("UI_WorldBoss_Attack_RankPopup_Btn_Visit");
                this_00 = pTVar3.GetComponent<UIButton>();
                this.FPDGPNENFOL = this_00;
                pGVar6 = this_00.gameObject;
                pGVar6.SetActive(true);
                GKMEFHBPPKM = this.FPDGPNENFOL.onClick;
                EventDelegate.Set(GKMEFHBPPKM, this.ClickVisit);
                pTVar3 = this.FPDGPNENFOL.transform;
                pTVar3 = pTVar3.Find("Label");
                pUVar5 = pTVar3.GetComponent<UILabel>();
                this_02 = TableManager.Instance;
                LNENGBAHBKI = this_02.GetDescription("friend_default_007");
                pUVar5.text = LNENGBAHBKI;
            }
            pTVar2 = pTVar2.Find("Me");
            this.LOOBBJGDEEF = pTVar2;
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
            Inlined.FUN_01c238e4(ref TStack_30, Goto.Type.WORLD_BOSS_ATTACK, 1, 0);
            LNENGBAHBKI.mValue2 = TStack_30.mValue2;
            LNENGBAHBKI.mType = TStack_30.mType;
            LNENGBAHBKI.mValue1 = TStack_30.mValue1;
            this_00.VisitFromWhere = LNENGBAHBKI;
            HBKDNMBEJPE = this.JNGNLKAOGGM.mUserID;
            MALGFADEIPN = this.JNGNLKAOGGM.mNickName;
            UIUtilityClass.VisitAction(HBKDNMBEJPE, MALGFADEIPN, true);
            return;
        }

        public void ActiveGoldBox(bool ALFACNADOGJ)
        {
            bool bVar1;
            GameObject this_00;
            GameObject x;

            x = this.DAADAPAKGPI;
            bVar1 = x != null;
            if (!(bVar1))
            {
                return;
            }
            this_00 = this.DAADAPAKGPI.gameObject;
            this_00.SetActive(ALFACNADOGJ);
            return;
        }

        public void SetData(Data.Rank EFJNFCBLEFK, HttpData_GetWorldBossAttackRanking.eRANKING_TYPE EODEHPPLFGM)
        {
            TableManager this_00;
            string pSVar2;
            string ppSVar3;
            UILabel this_01;
            long iVar4;
            long iVar5;
            string pSVar6;
            Data.Rank UStack_90;
            Data.Rank UStack_60;

            pSVar6 = EFJNFCBLEFK.mNickName;
            iVar5 = EFJNFCBLEFK.mUserID;
            iVar4 = EFJNFCBLEFK.mScore;
            pSVar2 = EFJNFCBLEFK.mGuildName;
            this.JNGNLKAOGGM.mIndex = EFJNFCBLEFK.mIndex;
            this.JNGNLKAOGGM.mScore = iVar4;
            this.JNGNLKAOGGM.mGuildName = pSVar2;
            this.JNGNLKAOGGM.mNickName = pSVar6;
            this.JNGNLKAOGGM.mUserID = iVar5;
            UStack_60.mIndex = EFJNFCBLEFK.mIndex;
            UStack_60.mScore = EFJNFCBLEFK.mScore;
            UStack_60.mGuildName = EFJNFCBLEFK.mGuildName;
            UStack_60.mNickName = EFJNFCBLEFK.mNickName;
            UStack_60.mUserID = EFJNFCBLEFK.mUserID;
            this.SetRank(UStack_60);
            UStack_90.mIndex = EFJNFCBLEFK.mIndex;
            UStack_90.mScore = EFJNFCBLEFK.mScore;
            UStack_90.mGuildName = EFJNFCBLEFK.mGuildName;
            UStack_90.mNickName = EFJNFCBLEFK.mNickName;
            UStack_90.mUserID = EFJNFCBLEFK.mUserID;
            this.SetInfo(UStack_90);
            if ((EODEHPPLFGM) == (HttpData_GetWorldBossAttackRanking.eRANKING_TYPE.JOIN_RANKING))
            {
                this_01 = this.HHMAEFONJGD;
                this_00 = TableManager.Instance;
                ppSVar3 = "worldboss_attack_0004";
            }
            else
            {
                if ((EODEHPPLFGM) != (HttpData_GetWorldBossAttackRanking.eRANKING_TYPE.DAMAGE_RANKING))
                {
                    return;
                }
                this_01 = this.HHMAEFONJGD;
                this_00 = TableManager.Instance;
                ppSVar3 = "worldboss_attack_0010";
            }
            pSVar2 = this_00.GetDescription(ppSVar3);
            if ((this_01) != (null))
            {
                this_01.text = pSVar2;
                return;
            }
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

            this.LJGPIBIDCMC.text = EFJNFCBLEFK.mNickName;
            this.DBFEOLNAMEC.text = EFJNFCBLEFK.mGuildName;
            this_01 = this.BOMLNIHGMIG;
            pSVar2 = Inlined.FUN_024e6d34(EFJNFCBLEFK.mScore, "N0");
            this_01.text = pSVar2;
            pSVar2 = EFJNFCBLEFK.mNickName;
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
            switch (EFJNFCBLEFK.mIndex)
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
                    LNENGBAHBKI = Inlined.FUN_024e6208(EFJNFCBLEFK.mIndex, "N0");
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
            public int mIndex;
            public long mScore;
        }

        public struct Rank
        {
            public long mUserID;
            public string mNickName;
            public string mGuildName;
            public long mScore;
            public int mIndex;
        }
    }

    public void Awake()
    {
        Transform pTVar1;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Scroll View/Grid");
        var this_00 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.KNLGJKILICE = this_00;
        this_00.InitSlots<Slot>(this.InitSlot);
        this.SetSlot_Me();
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        Slot this_00;
        List<Data.Rank> this_01;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        this_00.ActiveGoldBox((FGNBLEPEEJI) == (0));
        this_01 = this.FNEDCPPCJAL.rank_list;
        var auStack_58 = this_01[FGNBLEPEEJI];
        var auStack_80 = auStack_58;
        this_00.SetData(auStack_80, this.CONAEDDDBOI);
        return;
    }

    public void SetSlot_Me()
    {
        Transform pTVar1;
        GameObject this_00;
        Slot pUVar2;
        UserInfo this_01;
        UserInfoObj GStack_f8;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.parent;
        pTVar1 = pTVar1.Find("Group_My");
        this_00 = pTVar1.gameObject;
        pUVar2 = this_00.AddComponent<Slot>();
        this.EGACLIHAPHO = pUVar2;
        this_01 = UserInfo.Instance;
        GStack_f8 = this_01.UserInfoObj;
        var auStack_120 = new Data.Rank()
        {
            mNickName = GStack_f8.mGameNickName
        };
        this.EGACLIHAPHO.SetData(auStack_120, this.CONAEDDDBOI);
        return;
    }

    public void SetState(HttpData_GetWorldBossAttackRanking.eRANKING_TYPE EODEHPPLFGM, Dictionary<string, object> KPKFOPLHEJN)
    {
        this.CONAEDDDBOI = EODEHPPLFGM;
        Data auStack_68 = this.ParseData(KPKFOPLHEJN);
        this.FNEDCPPCJAL = auStack_68;

        var stack30 = UserInfo.Instance.UserInfoObj;
        EGACLIHAPHO.SetData(new()
        {
            mUserID = 0,
            mNickName = stack30.mGameNickName,
            mScore = FNEDCPPCJAL.my_info.mScore,
            mIndex = FNEDCPPCJAL.my_info.mIndex
        }, CONAEDDDBOI);

        var this_01 = FNEDCPPCJAL.rank_list;
        var this_00 = KNLGJKILICE;
        var NFCBLLCLGHM = this_01.Count;
        this_00.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    public Data ParseData(Dictionary<string, object> KPKFOPLHEJN)
    {
        int iVar2;
        int iVar3;
        Dictionary<string, object> pDVar4;
        object pUVar5;
        long iVar6;
        List<object> this_00;
        List<Data.Rank> this_01;
        long iVar7;
        string pSVar8;
        string pSVar9;
        long iVar10;
        int index;

        Data __return_storage_ptr__ = new();

        pDVar4 = KPKFOPLHEJN["user_rank"] as Dictionary<string, object>;
        pUVar5 = pDVar4["score"];
        iVar6 = Convert.ToInt64(pUVar5);
        pUVar5 = pDVar4["index"];
        iVar2 = Convert.ToInt32(pUVar5);
        this_00 = KPKFOPLHEJN["rank_list"] as List<object>;
        this_01 = new();
        index = 0;
        while (true)
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (index))
            {
                __return_storage_ptr__.my_info.mIndex = iVar2;
                __return_storage_ptr__.my_info.mScore = iVar6;
                __return_storage_ptr__.rank_list = this_01;
                return __return_storage_ptr__;
            }
            pDVar4 = this_00[index] as Dictionary<string, object>;
            if ((pDVar4) == (null))
            {
                break;
            }
            pUVar5 = pDVar4["user_id"];
            iVar7 = Convert.ToInt64(pUVar5);
            pUVar5 = pDVar4["nickname"];
            pSVar8 = Convert.ToString(pUVar5);
            pUVar5 = pDVar4["guild_name"];
            pSVar9 = Convert.ToString(pUVar5);
            pUVar5 = pDVar4["score"];
            iVar10 = Convert.ToInt64(pUVar5);
            pUVar5 = pDVar4["index"];
            iVar3 = Convert.ToInt32(pUVar5);
            this_01.Add(new()
            {
                mUserID = iVar7,
                mNickName = pSVar8,
                mGuildName = pSVar9,
                mScore = iVar10,
                mIndex = iVar3
            });
            index = (index) + (1);
        }
        return new();
    }
}