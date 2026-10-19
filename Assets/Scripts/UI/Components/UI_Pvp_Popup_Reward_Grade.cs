using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

public class UI_Pvp_Popup_Reward_Grade : MonoBehaviour
{
    private List<Data> FLLIHNPKMPI;
    private UI_UPGridReuse OKANNJAGFLH;

    public class Slot : MonoBehaviour
    {
        private UILabel KHFLALBJNGK;
        private UILabel OEEBKFALDBH;
        private UISprite BCOELJHJLHC;
        private Reward[] HHKMPDFEDAG;
        private GameObject FOMKINBGLEA;
        private GameObject NKCPPEJAJLC;
        private GameObject AGFCNPDHOOA;

        public struct Reward
        {
            public GameObject mGoThis;
            public UI_PortraitInfo mReward_char;
            public UI_PortraitInfo_Equip mReward_equip;
            public UI_PortraitInfo_Item mReward_item;
        }

        public void Awake()
        {
            Transform pTVar1;
            UILabel pUVar2;
            UISprite pUVar3;
            UI_PortraitInfo pUVar5;
            UI_PortraitInfo_Equip pUVar6;
            UI_PortraitInfo_Item pUVar7;
            GameObject pGVar8;
            TableManager this_00;
            string pSVar9;
            int uVar10;
            Reward[] pUVar11;
            int uStack_64;

            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Grade/Label_Grade");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.KHFLALBJNGK = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Box/Label_data");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.OEEBKFALDBH = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Grade");
            pUVar3 = pTVar1.GetComponent<UISprite>();
            this.BCOELJHJLHC = pUVar3;
            uVar10 = 0;
            while (true)
            {
                if ((this.HHKMPDFEDAG.Length) <= (uVar10))
                {
                    pTVar1 = this.transform;
                    pTVar1 = pTVar1.Find("Me");
                    pGVar8 = pTVar1.gameObject;
                    this.FOMKINBGLEA = pGVar8;
                    pTVar1 = this.transform;
                    pTVar1 = pTVar1.Find("Box/Label_Point");
                    pUVar2 = pTVar1.GetComponent<UILabel>();
                    this_00 = TableManager.Instance;
                    pSVar9 = this_00.GetDescription("rankgame_winpoint");
                    pUVar2.text = pSVar9;
                    pTVar1 = this.transform;
                    pTVar1 = pTVar1.Find("Box/Icon");
                    pGVar8 = pTVar1.gameObject;
                    this.NKCPPEJAJLC = pGVar8;
                    pTVar1 = this.transform;
                    pTVar1 = pTVar1.Find("Box/Icon02");
                    pGVar8 = pTVar1.gameObject;
                    this.AGFCNPDHOOA = pGVar8;
                    return;
                }
                pUVar11 = this.HHKMPDFEDAG;
                pTVar1 = this.transform;
                uStack_64 = uVar10;
                pSVar9 = UtilityClass.StrFormat("Group_Reward/Reward{0}", uStack_64);
                pTVar1 = pTVar1.Find(pSVar9);
                pGVar8 = pTVar1.gameObject;
                pUVar11[uVar10].mGoThis = pGVar8;
                pUVar11 = this.HHKMPDFEDAG;
                pGVar8 = pUVar11[uVar10].mGoThis;
                pTVar1 = pGVar8.transform;
                pTVar1 = pTVar1.Find("Char");
                pGVar8 = pTVar1.gameObject;
                pUVar5 = pGVar8.AddComponent<UI_PortraitInfo>();
                pUVar11[uVar10].mReward_char = pUVar5;
                pUVar11 = this.HHKMPDFEDAG;
                pUVar5 = pUVar11[uVar10].mReward_char;
                pUVar5.Init();
                pUVar11 = this.HHKMPDFEDAG;
                pGVar8 = pUVar11[uVar10].mGoThis;
                pTVar1 = pGVar8.transform;
                pTVar1 = pTVar1.Find("Equip");
                pGVar8 = pTVar1.gameObject;
                pUVar6 = pGVar8.AddComponent<UI_PortraitInfo_Equip>();
                pUVar11[uVar10].mReward_equip = pUVar6;
                pUVar11 = this.HHKMPDFEDAG;
                pUVar6 = pUVar11[uVar10].mReward_equip;
                if ((pUVar6) == (null))
                {
                    break;
                }
                pUVar6.Init();
                pUVar11 = this.HHKMPDFEDAG;
                pGVar8 = pUVar11[uVar10].mGoThis;
                pTVar1 = pGVar8.transform;
                pTVar1 = pTVar1.Find("Item");
                pGVar8 = pTVar1.gameObject;
                pUVar7 = pGVar8.AddComponent<UI_PortraitInfo_Item>();
                pUVar11[uVar10].mReward_item = pUVar7;
                pUVar11 = this.HHKMPDFEDAG;
                pUVar7 = pUVar11[uVar10].mReward_item;
                pUVar7.Init();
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

        public void SetData(Data HHHAAPFAKPI, bool IOBNKBIHHAE)
        {
            int piVar1;
            bool bVar2;
            TableManager pTVar3;
            string pSVar4;
            UILabel pUVar6;
            UISprite this_00;
            UI_PortraitInfo this_01;
            UI_PortraitInfo_Equip this_02;
            UI_PortraitInfo_Item this_03;
            GameObject pGVar7;
            int uVar8;
            Reward[] pUVar9;
            Reward UStack_c0;
            Reward UStack_a0;
            PvpGrade GStack_78;

            pUVar6 = this.KHFLALBJNGK;
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription(HHHAAPFAKPI.mPvpGrade.mDescription);
            pUVar6.text = pSVar4;
            pUVar6 = this.OEEBKFALDBH;
            piVar1 = HHHAAPFAKPI.mPvpGrade.mStart_score;
            pSVar4 = Inlined.FUN_024e6208(piVar1, "N0");
            pUVar6.text = pSVar4;
            this_00 = this.BCOELJHJLHC;
            pTVar3 = TableManager.Instance;
            GStack_78 = pTVar3.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, piVar1);
            pSVar4 = UIUtilityClass.GetSpriteName_PvpGrade(GStack_78.mPvp_grade);
            this_00.spriteName = pSVar4;
            uVar8 = 0;
            while (true)
            {
                if ((this.HHKMPDFEDAG.Length) <= (uVar8))
                {
                    pUVar9 = this.HHKMPDFEDAG;
                    UStack_a0.mReward_item = pUVar9[0].mReward_item;
                    UStack_a0.mReward_equip = pUVar9[0].mReward_equip;
                    UStack_a0.mReward_char = pUVar9[0].mReward_char;
                    UStack_a0.mGoThis = pUVar9[0].mGoThis;
                    this.SetReward(HHHAAPFAKPI.mPvpReward.mReward_1, UStack_a0);
                    pUVar9 = this.HHKMPDFEDAG;
                    UStack_c0.mReward_item = pUVar9[1].mReward_item;
                    UStack_c0.mReward_equip = pUVar9[1].mReward_equip;
                    UStack_c0.mReward_char = pUVar9[1].mReward_char;
                    UStack_c0.mGoThis = pUVar9[1].mGoThis;
                    this.SetReward(HHHAAPFAKPI.mPvpReward.mReward_2, UStack_c0);
                    pGVar7 = this.FOMKINBGLEA;
                    bVar2 = HHHAAPFAKPI.mMyPosition;
                    UtilityClass.SetActiveSafe(pGVar7, (bVar2) != (false));
                    this.NKCPPEJAJLC.SetActive(!IOBNKBIHHAE);
                    this.AGFCNPDHOOA.SetActive(IOBNKBIHHAE);
                    return;
                }
                pUVar9 = this.HHKMPDFEDAG;
                pGVar7 = pUVar9[uVar8].mGoThis;
                UtilityClass.SetActiveSafe(pGVar7, false);
                pUVar9 = this.HHKMPDFEDAG;
                this_01 = pUVar9[uVar8].mReward_char;
                pGVar7 = this_01.gameObject;
                UtilityClass.SetActiveSafe(pGVar7, false);
                pUVar9 = this.HHKMPDFEDAG;
                this_02 = pUVar9[uVar8].mReward_equip;
                pGVar7 = this_02.gameObject;
                UtilityClass.SetActiveSafe(pGVar7, false);
                pUVar9 = this.HHKMPDFEDAG;
                if ((pUVar9) == (null))
                {
                    break;
                }
                this_03 = pUVar9[uVar8].mReward_item;
                var this_00_00 = this_03.gameObject;
                UtilityClass.SetActiveSafe(this_00_00, false);
                uVar8 = (uVar8) + (1);
            }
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

    public struct Data
    {
        public GameDefine.PvpReward mPvpReward;
        public GameDefine.PvpGrade mPvpGrade;
        public bool mMyPosition;
    }

    public void Init()
    {
        int NFCBLLCLGHM;
        List<Data> pLVar1;
        Transform pTVar2;
        UI_UPGridReuse this_00;
        UI_UPGridReuse this_02;

        pLVar1 = this.GetDatas();
        this.FLLIHNPKMPI = pLVar1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scroll View/Grid");
        this_00 = pTVar2.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = this_00;
        this_00.InitSlots<Slot>(this.InitSlot);
        this_02 = this.OKANNJAGFLH;
        NFCBLLCLGHM = this.FLLIHNPKMPI.Count;
        this_02.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    public void Start()
    {
        this.SetMyPosition(this.FLLIHNPKMPI);
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        int iVar1;
        Slot this_00;
        Data UStack_d0;
        Data UStack_80;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        UStack_80 = this.FLLIHNPKMPI[FGNBLEPEEJI];
        iVar1 = this.FLLIHNPKMPI.Count;
        UStack_d0 = UStack_80;
        this_00.SetData(UStack_d0, (iVar1) == ((FGNBLEPEEJI) + (1)));
        return;
    }

    public List<Data> GetDatas()
    {
        int iVar1;
        int iVar2;
        TableManager pTVar3;
        List<PvpReward> this_00;
        List<PvpReward> this_01;
        List<Data> this_02;
        PvPManager this_03;
        int iVar5;

        Data UStack_b0 = new();

        pTVar3 = TableManager.Instance;
        this_00 = pTVar3.GetPvpReward(PVP_GRADE_TYPE.PVP);
        this_01 = new();
        iVar5 = 0;
        while (true)
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (iVar5))
            {
                break;
            }
            var auStack_1e0 = this_00[iVar5];
            if ((auStack_1e0.mGrade) != (0))
            {
                UStack_b0.mPvpReward = this_00[iVar5];
                auStack_1e0 = UStack_b0.mPvpReward;
                this_01.Add(auStack_1e0);
            }
            iVar5 = (iVar5) + (1);
        }
        this_01.Sort((PvpReward LGEHBDIOBEC, PvpReward GNLEADMOMJK) =>
        {
            int iVar1;
            iVar1 = Inlined.FUN_024e6118(LGEHBDIOBEC.mGrade, GNLEADMOMJK.mGrade);
            return iVar1;
        });
        this_02 = new();
        iVar5 = 0;
        while (true)
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (iVar5))
            {
                return this_02;
            }
            var GStack_110 = this_01[iVar5];
            var uStack_d0 = GStack_110;
            pTVar3 = TableManager.Instance;
            var GStack_130 = this_01[iVar5];
            var GStack_158 = pTVar3.GetPvpGradeByGrade(PVP_GRADE_TYPE.PVP, GStack_130.mGrade);
            iVar1 = GStack_158.mPvp_grade;
            iVar2 = GStack_158.mId;
            var uStack_f0 = GStack_158;
            pTVar3 = TableManager.Instance;
            this_03 = PvPManager.Instance;
            var auStack_1e0 = this_03.mBattleInfo;
            var GStack_208 = pTVar3.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, auStack_1e0.mMyRank.mScore);
            if ((this_02) == (null))
            {
                break;
            }
            UStack_b0.mPvpReward = uStack_d0;
            UStack_b0.mPvpGrade = uStack_f0;
            UStack_b0.mMyPosition = (iVar1) == (GStack_208.mPvp_grade);
            this_02.Add(UStack_b0);
            iVar5 = (iVar5) + (1);
        }
        return null;
    }

    public void SetMyPosition(List<Data> NPCGMCIPLPE)
    {
        int iVar1;
        int index;
        Data UStack_90;

        index = 0;
        while (true)
        {
            iVar1 = NPCGMCIPLPE.Count;
            if ((iVar1) <= (index))
            {
                return;
            }
            UStack_90 = NPCGMCIPLPE[index];
            if ((UStack_90.mMyPosition) != (false))
            {
                break;
            }
            index = (index) + (1);
        }
        if ((this.OKANNJAGFLH) != (null))
        {
            this.OKANNJAGFLH.SetPosition(index, true);
            return;
        }
    }

}