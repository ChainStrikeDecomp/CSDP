using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

public class UI_Pvp_Popup_Reward_Rank : MonoBehaviour
{
    private List<GameDefine.PvpReward> HHKMPDFEDAG;
    private UI_UPGridReuse OKANNJAGFLH;

    public class Slot : MonoBehaviour
    {
        private UISprite KHMNBGHIMDF;
        private GameObject DBELBNOOMHL;
        private GameObject NCPPLFLOLCD;
        private GameObject JBJKADDMJNB;
        private UILabel DNFOBNHAIMN;
        private UILabel IGIEEGGEKKC;
        private GameObject MIOIHHNIKGN;
        private UILabel OMOINFKGDDP;
        private UILabel JEGCECCLMCP;
        private UITable PJGPGKGANJO;
        private Reward[] HHKMPDFEDAG;
        private GameObject FOMKINBGLEA;

        public struct Reward
        {
            public GameObject mGoThis;
            public UI_PortraitInfo mReward_char;
            public UI_PortraitInfo_Equip mReward_equip;
            public UI_PortraitInfo_Item mReward_item;
        }

        public void Awake()
        {
            UISprite pUVar1;
            Transform pTVar2;
            UILabel pUVar3;
            GameObject pGVar4;
            UITable pUVar5;
            string n;
            UI_PortraitInfo pUVar7;
            UI_PortraitInfo_Equip pUVar8;
            UI_PortraitInfo_Item pUVar9;
            int uVar10;
            Reward[] pUVar11;
            int uStack_64;

            pUVar1 = this.GetComponent<UISprite>();
            this.KHMNBGHIMDF = pUVar1;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Grade/Group_Rank/Label_No_L");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.DNFOBNHAIMN = pUVar3;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Grade/Group_Rank/Label_Rank_L");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.IGIEEGGEKKC = pUVar3;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Grade/Group_Rank/~");
            pGVar4 = pTVar2.gameObject;
            this.MIOIHHNIKGN = pGVar4;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Grade/Group_Rank/Label_No_R");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.OMOINFKGDDP = pUVar3;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Grade/Group_Rank/Label_Rank_R");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.JEGCECCLMCP = pUVar3;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Grade/Group_Rank");
            pUVar5 = pTVar2.GetComponent<UITable>();
            this.PJGPGKGANJO = pUVar5;
            uVar10 = 0;
            while (true)
            {
                if ((this.HHKMPDFEDAG.Length) <= (uVar10))
                {
                    pTVar2 = this.transform;
                    pTVar2 = pTVar2.Find("Grade/Icon1");
                    pGVar4 = pTVar2.gameObject;
                    this.DBELBNOOMHL = pGVar4;
                    UtilityClass.SetActiveSafe(pGVar4, false);
                    pTVar2 = this.transform;
                    pTVar2 = pTVar2.Find("Grade/Icon2");
                    pGVar4 = pTVar2.gameObject;
                    this.NCPPLFLOLCD = pGVar4;
                    UtilityClass.SetActiveSafe(pGVar4, false);
                    pTVar2 = this.transform;
                    pTVar2 = pTVar2.Find("Grade/Icon3");
                    pGVar4 = pTVar2.gameObject;
                    this.JBJKADDMJNB = pGVar4;
                    UtilityClass.SetActiveSafe(pGVar4, false);
                    pTVar2 = this.transform;
                    pTVar2 = pTVar2.Find("Me");
                    pGVar4 = pTVar2.gameObject;
                    this.FOMKINBGLEA = pGVar4;
                    return;
                }
                pUVar11 = this.HHKMPDFEDAG;
                pTVar2 = this.transform;
                uStack_64 = uVar10;
                n = UtilityClass.StrFormat("Group_Reward/Reward{0}", uStack_64);
                pTVar2 = pTVar2.Find(n);
                pGVar4 = pTVar2.gameObject;
                pUVar11[uVar10].mGoThis = pGVar4;
                pUVar11 = this.HHKMPDFEDAG;
                pGVar4 = pUVar11[uVar10].mGoThis;
                pTVar2 = pGVar4.transform;
                pTVar2 = pTVar2.Find("Char");
                pGVar4 = pTVar2.gameObject;
                pUVar7 = pGVar4.AddComponent<UI_PortraitInfo>();
                pUVar11[uVar10].mReward_char = pUVar7;
                pUVar11 = this.HHKMPDFEDAG;
                pUVar7 = pUVar11[uVar10].mReward_char;
                pUVar7.Init();
                pUVar11 = this.HHKMPDFEDAG;
                pGVar4 = pUVar11[uVar10].mGoThis;
                pTVar2 = pGVar4.transform;
                pTVar2 = pTVar2.Find("Equip");
                pGVar4 = pTVar2.gameObject;
                pUVar8 = pGVar4.AddComponent<UI_PortraitInfo_Equip>();
                pUVar11[uVar10].mReward_equip = pUVar8;
                pUVar11 = this.HHKMPDFEDAG;
                pUVar8 = pUVar11[uVar10].mReward_equip;
                if ((pUVar8) == (null))
                {
                    break;
                }
                pUVar8.Init();
                pUVar11 = this.HHKMPDFEDAG;
                pGVar4 = pUVar11[uVar10].mGoThis;
                pTVar2 = pGVar4.transform;
                pTVar2 = pTVar2.Find("Item");
                pGVar4 = pTVar2.gameObject;
                pUVar9 = pGVar4.AddComponent<UI_PortraitInfo_Item>();
                pUVar11[uVar10].mReward_item = pUVar9;
                pUVar11 = this.HHKMPDFEDAG;
                pUVar9 = pUVar11[uVar10].mReward_item;
                pUVar9.Init();
                uVar10 = (uVar10) + (1);
            }
        }

        public Slot()
        {
            Reward[] pUVar1;

            pUVar1 = new Reward[2];
            this.HHKMPDFEDAG = pUVar1;
            return;
        }

        public void SetData(PvpReward LOIJGCBKBFK, bool FKMFLMJOHCF)
        {
            string ppSVar1;
            int iVar2;
            GameObject pGVar4;
            UI_PortraitInfo this_00;
            UI_PortraitInfo_Equip this_01;
            UI_PortraitInfo_Item this_02;
            int uVar5;
            UISprite this_03;
            Reward[] pUVar6;
            Reward UStack_c0;
            Reward UStack_a0;
            PvpReward GStack_80;
            PvpReward GStack_60;

            this_03 = this.KHMNBGHIMDF;
            iVar2 = LOIJGCBKBFK.mUpper_rank;
            ppSVar1 = "ui_pvp_reward_bar03";
            if ((iVar2) != (1))
            {
                ppSVar1 = "ui_pvp_reward_bar02";
            }
            this_03.spriteName = ppSVar1;
            GStack_60.mUpper_rank_percent = LOIJGCBKBFK.mUpper_rank_percent;
            GStack_60.mLower_rank_percent = LOIJGCBKBFK.mLower_rank_percent;
            GStack_60.mReward_1 = LOIJGCBKBFK.mReward_1;
            GStack_60.mReward_2 = LOIJGCBKBFK.mReward_2;
            GStack_60.mUpper_rank = LOIJGCBKBFK.mUpper_rank;
            GStack_60.mLower_rank = LOIJGCBKBFK.mLower_rank;
            GStack_60.mId = LOIJGCBKBFK.mId;
            GStack_60.mGrade = LOIJGCBKBFK.mGrade;
            this.SetGradeIcon(GStack_60);
            GStack_80.mUpper_rank_percent = LOIJGCBKBFK.mUpper_rank_percent;
            GStack_80.mLower_rank_percent = LOIJGCBKBFK.mLower_rank_percent;
            GStack_80.mReward_1 = LOIJGCBKBFK.mReward_1;
            GStack_80.mReward_2 = LOIJGCBKBFK.mReward_2;
            GStack_80.mUpper_rank = LOIJGCBKBFK.mUpper_rank;
            GStack_80.mLower_rank = LOIJGCBKBFK.mLower_rank;
            GStack_80.mId = LOIJGCBKBFK.mId;
            GStack_80.mGrade = LOIJGCBKBFK.mGrade;
            this.SetRank(GStack_80);
            var this_04 = this.FOMKINBGLEA;
            UtilityClass.SetActiveSafe(this_04, FKMFLMJOHCF);
            uVar5 = 0;
            while (true)
            {
                if ((this.HHKMPDFEDAG.Length) <= (uVar5))
                {
                    pUVar6 = this.HHKMPDFEDAG;
                    UStack_a0.mReward_item = pUVar6[0].mReward_item;
                    UStack_a0.mReward_equip = pUVar6[0].mReward_equip;
                    UStack_a0.mReward_char = pUVar6[0].mReward_char;
                    UStack_a0.mGoThis = pUVar6[0].mGoThis;
                    this.SetReward(LOIJGCBKBFK.mReward_1, UStack_a0);
                    pUVar6 = this.HHKMPDFEDAG;
                    UStack_c0.mReward_item = pUVar6[1].mReward_item;
                    UStack_c0.mReward_equip = pUVar6[1].mReward_equip;
                    UStack_c0.mReward_char = pUVar6[1].mReward_char;
                    UStack_c0.mGoThis = pUVar6[1].mGoThis;
                    this.SetReward(LOIJGCBKBFK.mReward_2, UStack_c0);
                    return;
                }
                pUVar6 = this.HHKMPDFEDAG;
                pGVar4 = pUVar6[uVar5].mGoThis;
                UtilityClass.SetActiveSafe(pGVar4, false);
                pUVar6 = this.HHKMPDFEDAG;
                this_00 = pUVar6[uVar5].mReward_char;
                pGVar4 = this_00.gameObject;
                UtilityClass.SetActiveSafe(pGVar4, false);
                pUVar6 = this.HHKMPDFEDAG;
                this_01 = pUVar6[uVar5].mReward_equip;
                pGVar4 = this_01.gameObject;
                UtilityClass.SetActiveSafe(pGVar4, false);
                pUVar6 = this.HHKMPDFEDAG;
                if ((pUVar6) == (null))
                {
                    break;
                }
                this_02 = pUVar6[uVar5].mReward_item;
                this_04 = this_02.gameObject;
                UtilityClass.SetActiveSafe(this_04, false);
                uVar5 = (uVar5) + (1);
            }
        }

        public void SetGradeIcon(PvpReward LOIJGCBKBFK)
        {
            int iVar1;
            GameObject BGPFPBHEKJL;
            BGPFPBHEKJL = this.DBELBNOOMHL;
            iVar1 = LOIJGCBKBFK.mUpper_rank;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) == (1));
            UtilityClass.SetActiveSafe(this.NCPPLFLOLCD, (LOIJGCBKBFK.mUpper_rank) == (2));
            UtilityClass.SetActiveSafe(this.JBJKADDMJNB, (LOIJGCBKBFK.mUpper_rank) == (3));
            return;
        }

        public void SetRank(PvpReward LOIJGCBKBFK)
        {
            int iVar1;
            int iVar2;
            GameObject pGVar4;
            TableManager pTVar5;
            string pSVar6;
            UITable pUVar8;
            int piVar9;
            UILabel pUVar10;
            int iStack_48;
            int iStack_44;

            piVar9 = LOIJGCBKBFK.mUpper_rank;
            iVar2 = piVar9;
            if ((iVar2) < (1))
            {
                if (((iVar2) != (0)) || ((LOIJGCBKBFK.mLower_rank) != (0)))
                {
                    pUVar8 = this.PJGPGKGANJO;
                    pUVar8.Reposition();
                    return;
                }
                pGVar4 = this.IGIEEGGEKKC.gameObject;
                pGVar4.SetActive(true);
                pGVar4 = this.DNFOBNHAIMN.gameObject;
                pGVar4.SetActive(true);
                this.MIOIHHNIKGN.SetActive(false);
                pGVar4 = this.JEGCECCLMCP.gameObject;
                pGVar4.SetActive(false);
                pGVar4 = this.OMOINFKGDDP.gameObject;
                pGVar4.SetActive(false);
                pUVar10 = this.IGIEEGGEKKC;
                pTVar5 = TableManager.Instance;
                pSVar6 = pTVar5.GetDescription("worldboss030");
                pUVar10.text = pSVar6;
                pUVar10 = this.DNFOBNHAIMN;
                pTVar5 = TableManager.Instance;
                pSVar6 = pTVar5.GetDescription("worldboss032");
                iStack_44 = LOIJGCBKBFK.mUpper_rank_percent;
                iStack_48 = LOIJGCBKBFK.mLower_rank_percent;
                pSVar6 = UtilityClass.StrFormat_1(pSVar6, iStack_44, iStack_48);
            }
            else
            {
                iVar1 = LOIJGCBKBFK.mLower_rank;
                if ((iVar1) < (1))
                {
                    if ((LOIJGCBKBFK.mLower_rank) != (0))
                    {
                        pUVar8 = this.PJGPGKGANJO;
                        pUVar8.Reposition();
                        return;
                    }
                    pGVar4 = this.IGIEEGGEKKC.gameObject;
                    pGVar4.SetActive(true);
                    pGVar4 = this.DNFOBNHAIMN.gameObject;
                    pGVar4.SetActive(true);
                    this.MIOIHHNIKGN.SetActive(true);
                    pGVar4 = this.JEGCECCLMCP.gameObject;
                    pGVar4.SetActive(true);
                    pGVar4 = this.OMOINFKGDDP.gameObject;
                    pGVar4.SetActive(true);
                    pUVar10 = this.IGIEEGGEKKC;
                    pTVar5 = TableManager.Instance;
                    pSVar6 = pTVar5.GetDescription("rankgame_0051");
                    pUVar10.text = pSVar6;
                    pUVar10 = this.DNFOBNHAIMN;
                    pSVar6 = Inlined.FUN_024e61d4(piVar9);
                    pUVar10.text = pSVar6;
                    pUVar10 = this.JEGCECCLMCP;
                    pTVar5 = TableManager.Instance;
                    pSVar6 = pTVar5.GetDescription("worldboss030");
                    pUVar10.text = pSVar6;
                    pUVar10 = this.OMOINFKGDDP;
                    pTVar5 = TableManager.Instance;
                    pSVar6 = pTVar5.GetDescription("worldboss031");
                    iStack_44 = LOIJGCBKBFK.mLower_rank_percent;
                    pSVar6 = UtilityClass.StrFormat(pSVar6, iStack_44);
                }
                else
                {
                    pGVar4 = this.IGIEEGGEKKC.gameObject;
                    pGVar4.SetActive(true);
                    pGVar4 = this.DNFOBNHAIMN.gameObject;
                    pGVar4.SetActive(true);
                    this.MIOIHHNIKGN.SetActive(false);
                    pGVar4 = this.JEGCECCLMCP.gameObject;
                    pGVar4.SetActive(false);
                    pGVar4 = this.OMOINFKGDDP.gameObject;
                    pGVar4.SetActive(false);
                    pUVar10 = this.IGIEEGGEKKC;
                    if ((iVar2) != (iVar1))
                    {
                        pTVar5 = TableManager.Instance;
                        pSVar6 = pTVar5.GetDescription("rankgame_0051");
                        pUVar10.text = pSVar6;
                        pUVar10 = this.DNFOBNHAIMN;
                        iStack_44 = LOIJGCBKBFK.mUpper_rank;
                        iStack_48 = LOIJGCBKBFK.mLower_rank;
                        pSVar6 = "{0} ~ {1}";
                        pSVar6 = UtilityClass.StrFormat_1(pSVar6, iStack_44, iStack_48);
                    }
                    else
                    {
                        pTVar5 = TableManager.Instance;
                        pSVar6 = pTVar5.GetDescription("rankgame_0051");
                        pUVar10.text = pSVar6;
                        pUVar10 = this.DNFOBNHAIMN;
                        pSVar6 = Inlined.FUN_024e61d4(piVar9);
                    }
                }
            }
            pUVar10.text = pSVar6;
            pUVar8 = this.PJGPGKGANJO;
            pUVar8.Reposition();
            return;
        }

        public void SetReward(int KICKAJGPILD, Reward FGIDDIALBHN)
        {
            int iVar1;
            TableManager pTVar2;
            List<RewardTableStr> this_00;
            UI_PortraitInfo this_01;
            UI_PortraitInfo_Equip this_02;
            UI_PortraitInfo_Item pUVar3;
            GameObject pGVar4;
            GoodsStr GStack_388;
            ItemTableStr GStack_340;
            RewardTableStr GStack_2f0;
            RewardTableStr aGStack_2c8;
            EquipmentMainStr GStack_278;

            pGVar4 = FGIDDIALBHN.mGoThis;
            UtilityClass.SetActiveSafe(pGVar4, false);
            pGVar4 = FGIDDIALBHN.mReward_char.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            pGVar4 = FGIDDIALBHN.mReward_equip.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            pGVar4 = FGIDDIALBHN.mReward_item.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            if ((KICKAJGPILD) != (0))
            {
                pGVar4 = FGIDDIALBHN.mGoThis;
                UtilityClass.SetActiveSafe(pGVar4, true);
                pTVar2 = TableManager.Instance;
                this_00 = pTVar2.GetRewardTable(KICKAJGPILD);
                iVar1 = this_00.Count;
                if ((0) < (iVar1))
                {
                    var GStack_108 = this_00[0];
                    if ((GStack_108.mType) == EGAME_GOODS_TYPE.EQUIPMENT)
                    {
                        pGVar4 = FGIDDIALBHN.mReward_equip.gameObject;
                        UtilityClass.SetActiveSafe(pGVar4, true);
                        this_02 = FGIDDIALBHN.mReward_equip;
                        pTVar2 = TableManager.Instance;
                        aGStack_2c8 = this_00[0];
                        var GStack_108_00 = pTVar2.GetEquipmentMainTable(aGStack_2c8.mRewardID);
                        GStack_278 = GStack_108_00;
                        this_02.SetData_1(GStack_278, false);
                    }
                    else if (GStack_108.mType == EGAME_GOODS_TYPE.ITEM)
                    {
                        pGVar4 = FGIDDIALBHN.mReward_item.gameObject;
                        UtilityClass.SetActiveSafe(pGVar4, true);
                        pTVar2 = TableManager.Instance;
                        var auStack_130 = this_00[0];
                        var GStack_108_00 = pTVar2.GetItemInfo(auStack_130.mRewardID);
                        pUVar3 = FGIDDIALBHN.mReward_item;
                        var aGStack_2c8_00 = GStack_108_00;
                        GStack_2f0 = this_00[0];
                        GStack_340 = aGStack_2c8_00;
                        pUVar3.SetData(GStack_340, GStack_2f0.mReward_value);
                    }
                    else if (GStack_108.mType == EGAME_GOODS_TYPE.CHAR)
                    {
                        pGVar4 = FGIDDIALBHN.mReward_char.gameObject;
                        UtilityClass.SetActiveSafe(pGVar4, true);
                        this_01 = FGIDDIALBHN.mReward_char;
                        pTVar2 = TableManager.Instance;
                        aGStack_2c8 = this_00[0];
                        var GStack_108_00 = pTVar2.GetCharacterTable(aGStack_2c8.mRewardID);
                        var GStack_1e8 = GStack_108_00;
                        this_01.SetData_1(GStack_1e8, EPARTY_TYPE.USER, 1, new());
                    }
                    else
                    {
                        pGVar4 = FGIDDIALBHN.mReward_item.gameObject;
                        UtilityClass.SetActiveSafe(pGVar4, true);
                        pUVar3 = FGIDDIALBHN.mReward_item;
                        pTVar2 = TableManager.Instance;
                        aGStack_2c8 = this_00[0];
                        var GStack_108_00 = pTVar2.GetGoodsTable(aGStack_2c8.mType);
                        var auStack_130 = this_00[0];
                        GStack_388 = GStack_108_00;
                        pUVar3.SetData_1(GStack_388, auStack_130.mReward_value);
                    }
                }
            }
            return;
        }
    }

    public struct Rank
    {
        public int mMin;
        public int mMax;
    }

    public void Init()
    {
        int NFCBLLCLGHM;
        List<PvpReward> pLVar1;
        Transform pTVar2;
        UI_UPGridReuse this_00;
        UI_UPGridReuse this_02;

        pLVar1 = this.GetDatas();
        this.HHKMPDFEDAG = pLVar1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scroll View/Grid");
        this_00 = pTVar2.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = this_00;
        this_00.InitSlots<Slot>(this.InitSlot);
        this_02 = this.OKANNJAGFLH;
        NFCBLLCLGHM = this.HHKMPDFEDAG.Count;
        this_02.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    public void Start()
    {
        int iVar1;
        PvPManager this_00;
        int index;
        BattleInfo GStack_f8;
        PvpReward GStack_70;

        index = 0;
        while (true)
        {
            iVar1 = this.HHKMPDFEDAG.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            GStack_70 = this.HHKMPDFEDAG[index];
            this_00 = PvPManager.Instance;
            if ((this_00) == (null))
            {
                break;
            }
            GStack_f8 = this_00.mBattleInfo;
            if (((GStack_70.mUpper_rank) <= (GStack_f8.mMyRank.mRank)) && ((GStack_f8.mMyRank.mRank) <= (GStack_70.mLower_rank)))
            {
                if ((this.OKANNJAGFLH) != (null))
                {
                    this.OKANNJAGFLH.SetPosition(index, true);
                    return;
                }
            }
            index = (index) + (1);
        }
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        Slot this_00;
        PvPManager this_01;
        PvpReward GStack_130;
        BattleInfo GStack_108;
        PvpReward GStack_80;
        PvpReward GStack_60;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        GStack_60 = this.HHKMPDFEDAG[FGNBLEPEEJI];
        GStack_80 = this.HHKMPDFEDAG[FGNBLEPEEJI];
        this_01 = PvPManager.Instance;
        GStack_108 = this_01.mBattleInfo;
        GStack_130 = GStack_60;
        this_00.SetData(GStack_130, ((GStack_80.mUpper_rank) <= (GStack_108.mMyRank.mRank)) && ((GStack_108.mMyRank.mRank) <= (GStack_80.mLower_rank)));
        return;
    }

    public List<PvpReward> GetDatas()
    {
        var this_00 = TableManager.Instance.GetPvpReward(PVP_GRADE_TYPE.PVP);
        var this_01 = new List<PvpReward>();
        var index = 0;
        do
        {
            var iVar1 = this_00.Count;
            if (iVar1 <= index) return this_01;
            var stack20 = this_00[index];
            if (stack20.mUpper_rank < 1)
            {
                if (0 < stack20.mUpper_rank_percent)
                {
                    this_01.Add(stack20);
                }
            }
            else
            {
                this_01.Add(stack20);
            }
            index = index + 1;
        } while (true);
    }
}