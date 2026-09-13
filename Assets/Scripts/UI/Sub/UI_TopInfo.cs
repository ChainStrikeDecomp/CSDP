using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UIManager;

public class UI_TopInfo : BaseSubUI
{
    private Info KDECHOPEEIC;
    private Info INFPOAKAOCB;
    private eINFO IJJNPDEFMJL;
    private int POLCPOEAFAO;
    private int PHMPFMMPPFL;
    private int CIEPKGICKCE;
    private int DMPEEPJMJFE;
    private TweenPosition CMNJNAKDDFL;
    private AddEffect MAEGMEIGLLB;

    public enum eINFO
    {
        NONE = 0,
        LOBBY = 1,
        OTHER = 2
    }

    public enum eGOODS
    {
        GOLD = 0,
        CASH = 1,
        PVE = 2,
        PVP = 3,
        TICKET_NORMAL = 4,
        TICKET_SPECIAL = 5,
        TICKET_LEGEND = 6,
        CHALLENGE = 7,
        HONOR = 8,
        ANCIENT_RUNE = 9,
        EQUIP_CHALLENGE = 10,
        GUILD_COIN = 11,
        DIMENSION_ENERGY = 12,
        PIECE_OF_STAR = 13,
        SOUL_STONE = 14,
        DIMENSION_ENERGY_ATTACK = 15,
        EVENT_CASH = 16
    }

    public struct Info
    {
        public GameObject mGoThis;
        public UIGrid mGrid;
        public Goods mGold;
        public Goods mCash;
        public Goods mPve;
        public Goods mPvp;
        public Goods mTicket_normal;
        public Goods mTicket_special;
        public Goods mTicket_legend;
        public Goods mChallenge;
        public Goods mHonor;
        public Goods mAncientRune;
        public Goods mEquipChallenge;
        public Goods mGuildCoin;
        public Goods mDimensionEnergy;
        public Goods mPieceOfStar;
        public Goods mSoulStone;
        public Goods mEventCash;
        public Goods mDimensionEnergyAttack;
    }

    public struct Goods
    {
        public GameObject mGo;
        public UILabel mLbValue;
        public UILabel mLbRemainTime;
    }

    public struct AddEffect
    {
        public UIPlayTween mPt;
        public UILabel mLbVal;
    }

    public void Update()
    {
        this.SetGoodsData(this.IJJNPDEFMJL);
        return;
    }

    public void Start()
    {
        eMAIN_UI UVar1;
        UIManager pUVar2;
        Transform pTVar3;
        UIButton pUVar4;
        UIButton pUVar5;
        UIButton pUVar6;
        UIButton pUVar7;
        List<EventDelegate> pLVar9;

        pUVar2 = UIManager.Instance;
        UVar1 = pUVar2.GetCurrentMainUiType();
        if ((UVar1) != (UIManager.eMAIN_UI.UI_Lobby))
        {
            return;
        }
        pUVar2 = UIManager.Instance;
        pUVar2.GetCurrentMainUI();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Lobby/Gold_12");
        pUVar4 = pTVar3.GetComponent<UIButton>();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Lobby/Cash_13");
        pUVar5 = pTVar3.GetComponent<UIButton>();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Lobby/PVE_15");
        pUVar6 = pTVar3.GetComponent<UIButton>();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Lobby/PVP_14");
        pUVar7 = pTVar3.GetComponent<UIButton>();
        pLVar9 = pUVar4.onClick;
        EventDelegate.Set(pLVar9, () => GotoShop(UI_Shop.TabType.ChargeGoods));
        pLVar9 = pUVar5.onClick;
        EventDelegate.Set(pLVar9, () => GotoShop(UI_Shop.TabType.ChargeGoods));
        pLVar9 = pUVar6.onClick;
        EventDelegate.Set(pLVar9, () => GotoShop(UI_Shop.TabType.ItemShop));
        pLVar9 = pUVar7.onClick;
        EventDelegate.Set(pLVar9, () => GotoShop(UI_Shop.TabType.ItemShop));
        return;
    }

    public override void Awake()
    {
        TableManager pTVar1;
        UserInfo this_00;
        Transform this_01;
        TweenPosition pTVar2;
        UI_TopInfo.AddEffect UVar4;
        GameDefine.GameTableDataStr GVar5;
        UI_TopInfo.Info UStack_470;
        UI_TopInfo.Info UStack_2c8;
        GameDefine.UserExpStr GStack_120;
        UserInfoObj GStack_108;

        base.Awake();
        pTVar1 = TableManager.Instance;
        this_00 = UserInfo.Instance;
        GStack_108 = this_00.UserInfoObj;
        GStack_120 = pTVar1.GetUserLevel(GStack_108.mLevel);
        this.POLCPOEAFAO = GStack_120.mPVP_Ticket_Max;
        this.PHMPFMMPPFL = GStack_120.mPVE_Ticket_Max;
        pTVar1 = TableManager.Instance;
        GVar5 = pTVar1.GetGameInfo(0x30da7, 0);
        this.CIEPKGICKCE = GVar5.mValue01;
        pTVar1 = TableManager.Instance;
        GVar5 = pTVar1.GetGameInfo(0x30da8, 0);
        this.DMPEEPJMJFE = GVar5.mValue01;
        this_01 = this.transform;
        pTVar2 = this_01.GetComponent<TweenPosition>();
        this.CMNJNAKDDFL = pTVar2;
        UStack_2c8 = this.InitLobbyType();
        this.KDECHOPEEIC = UStack_2c8;
        UStack_470 = this.InitOtherType();
        this.INFPOAKAOCB = UStack_470;
        this.SetGoodsData(UI_TopInfo.eINFO.LOBBY);
        this.SetGoodsData(UI_TopInfo.eINFO.OTHER);
        UVar4 = this.InitAddGold();
        this.MAEGMEIGLLB = UVar4;
        return;
    }

    public AddEffect InitAddGold()
    {
        Transform pTVar1;
        UILabel CAEALONCJBN;
        UPResourceManager this_00;
        GameObject BGPFPBHEKJL;
        AddEffect UVar2;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("AddEffect/Gold");
        UVar2.mPt = pTVar1.GetComponent<UIPlayTween>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("AddEffect/Gold/Label");
        CAEALONCJBN = pTVar1.GetComponent<UILabel>();
        this_00 = UPResourceManager.Instance;
        this_00.AddRebuildFont(CAEALONCJBN);
        BGPFPBHEKJL = UVar2.mPt.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        UVar2.mLbVal = CAEALONCJBN;
        return UVar2;
    }


    public Info InitOtherType()
    {
        int JCCKOJJLIHL;
        Transform pTVar1;
        GameObject pGVar2;
        UIGrid pUVar3;
        GameObject this_00;
        UILabel pUVar4;
        GameObject this_01;
        UILabel pUVar5;
        GameObject this_02;
        UILabel pUVar6;
        UILabel pUVar7;
        GameObject this_03;
        UILabel pUVar8;
        UILabel pUVar9;
        GameObject this_04;
        UILabel pUVar10;
        GameObject this_05;
        UILabel pUVar11;
        GameObject this_06;
        UILabel pUVar12;
        GameObject this_07;
        UILabel pUVar13;
        GameObject this_08;
        UILabel pUVar14;
        GameObject this_09;
        UILabel pUVar15;
        GameObject this_10;
        UILabel pUVar16;
        UIButton pUVar17;
        GameObject this_11;
        UILabel pUVar18;
        GameObject this_12;
        UILabel pUVar19;
        GameObject this_13;
        UILabel pUVar20;
        GameObject this_14;
        UILabel pUVar21;
        GameObject this_15;
        UILabel pUVar22;
        UISprite this_16;
        TableManager pTVar23;
        UserInfo pPVar24;
        string LHMIFGOPIPP;
        UIAtlas LNENGBAHBKI;
        GameObject this_17;
        UILabel pUVar25;
        List<EventDelegate> GKMEFHBPPKM;
        Vector3 VVar27;
        CommonRscStr GStack_a0;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other");
        pGVar2 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other");
        pUVar3 = pTVar1.GetComponent<UIGrid>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Gold_12");
        this_00 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Gold_12/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this_00.transform;
        VVar27 = Vector3.zero;
        pTVar1.localPosition = VVar27;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Cash_13");
        this_01 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Cash_13/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this_01.transform;
        VVar27 = Vector3.zero;
        pTVar1.localPosition = VVar27;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/PVE_15");
        this_02 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/PVE_15/Label");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/PVE_15/Label_time");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this_02.transform;
        VVar27 = Vector3.zero;
        pTVar1.localPosition = VVar27;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/PVP_14");
        this_03 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/PVP_14/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/PVP_14/Label_time");
        pUVar9 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this_03.transform;
        VVar27 = Vector3.zero;
        pTVar1.localPosition = VVar27;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Ticket_Normal_16");
        this_04 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Ticket_Normal_16/Label");
        pUVar10 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this_04.transform;
        VVar27 = Vector3.zero;
        pTVar1.localPosition = VVar27;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Ticket_Special_17");
        this_05 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Ticket_Special_17/Label");
        pUVar11 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this_05.transform;
        VVar27 = Vector3.zero;
        pTVar1.localPosition = VVar27;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Ticket_Legend_19");
        this_06 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Ticket_Legend_19/Label");
        pUVar12 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this_06.transform;
        VVar27 = Vector3.zero;
        pTVar1.localPosition = VVar27;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Challenge_20");
        this_07 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Challenge_20/Label");
        pUVar13 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this_07.transform;
        VVar27 = Vector3.zero;
        pTVar1.localPosition = VVar27;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Honor_21");
        this_08 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Honor_21/Label");
        pUVar14 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this_08.transform;
        VVar27 = Vector3.zero;
        pTVar1.localPosition = VVar27;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Cronos_Rune_41");
        this_09 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Cronos_Rune_41/Label");
        pUVar15 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this_09.transform;
        VVar27 = Vector3.zero;
        pTVar1.localPosition = VVar27;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/EquipChallenge_31");
        this_10 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/EquipChallenge_31/Label");
        pUVar16 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this_10.transform;
        VVar27 = Vector3.zero;
        pTVar1.localPosition = VVar27;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/EquipChallenge_31");
        pUVar17 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar17.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;
            UI_Common_MaterialTooltip this_01;
            TableManager this_02;
            GoodsStr GStack_b8;
            GoodsStr GStack_70;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Common_MaterialTooltip) as UI_Common_MaterialTooltip;
            this_02 = TableManager.Instance;
            GStack_70 = this_02.GetGoodsTable(GameDefine.EGAME_GOODS_TYPE.EQUIP_CHALLENGE_TICKET);
            GStack_b8 = GStack_70;
            this_01.SetData_1(GStack_b8);
            return;
        });
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Guild_Coin_39");
        this_11 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/Guild_Coin_39/Label");
        pUVar18 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this_11.transform;
        VVar27 = Vector3.zero;
        pTVar1.localPosition = VVar27;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/WorldBoss_50");
        this_12 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/WorldBoss_50/Label");
        pUVar19 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this_12.transform;
        VVar27 = Vector3.zero;
        pTVar1.localPosition = VVar27;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/PieceOfStar_51");
        this_13 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/PieceOfStar_51/Label");
        pUVar20 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this_13.transform;
        VVar27 = Vector3.zero;
        pTVar1.localPosition = VVar27;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/SoulStone_45");
        this_14 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/SoulStone_45/Label");
        pUVar21 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this_14.transform;
        VVar27 = Vector3.zero;
        pTVar1.localPosition = VVar27;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/EventItem_9001");
        this_15 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/EventItem_9001/Label");
        pUVar22 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this_15.transform;
        pTVar1 = pTVar1.Find("Icon");
        this_16 = pTVar1.GetComponent<UISprite>();
        pTVar23 = TableManager.Instance;
        pPVar24 = UserInfo.Instance;
        var uStack_74 = pPVar24.mEventGoodsType;
        LHMIFGOPIPP = string.Format("small_event_item_{0:D2}", uStack_74);
        JCCKOJJLIHL = pTVar23.GetCommonRscUID(LHMIFGOPIPP);
        pTVar23 = TableManager.Instance;
        GStack_a0 = pTVar23.GetCommonRscInfo(JCCKOJJLIHL);
        LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_a0.mRsc1);
        this_16.atlas = LNENGBAHBKI;
        this_16.spriteName = GStack_a0.mRsc1_Sprite;
        pTVar1 = this_15.transform;
        VVar27 = Vector3.zero;
        pTVar1.localPosition = VVar27;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/WorldBoss_57");
        this_17 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Other/WorldBoss_57/Label");
        pUVar25 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this_17.transform;
        VVar27 = Vector3.zero;
        pTVar1.localPosition = VVar27;
        var __return_storage_ptr__ = new Info();
        __return_storage_ptr__.mGold.mLbRemainTime = null;
        __return_storage_ptr__.mCash.mGo = this_01;
        __return_storage_ptr__.mCash.mLbRemainTime = null;
        __return_storage_ptr__.mDimensionEnergy.mGo = this_12;
        __return_storage_ptr__.mGoThis = pGVar2;
        __return_storage_ptr__.mPieceOfStar.mGo = this_13;
        __return_storage_ptr__.mSoulStone.mGo = this_14;
        __return_storage_ptr__.mEventCash.mGo = this_15;
        __return_storage_ptr__.mGrid = pUVar3;
        __return_storage_ptr__.mGold.mGo = this_00;
        __return_storage_ptr__.mDimensionEnergyAttack.mGo = this_17;
        __return_storage_ptr__.mDimensionEnergyAttack.mLbValue = pUVar25;
        __return_storage_ptr__.mDimensionEnergyAttack.mLbRemainTime = null;
        __return_storage_ptr__.mGold.mLbValue = pUVar4;
        __return_storage_ptr__.mCash.mLbValue = pUVar5;
        __return_storage_ptr__.mPve.mGo = this_02;
        __return_storage_ptr__.mPve.mLbValue = pUVar6;
        __return_storage_ptr__.mPve.mLbRemainTime = pUVar7;
        __return_storage_ptr__.mPvp.mGo = this_03;
        __return_storage_ptr__.mPvp.mLbValue = pUVar8;
        __return_storage_ptr__.mPvp.mLbRemainTime = pUVar9;
        __return_storage_ptr__.mTicket_normal.mGo = this_04;
        __return_storage_ptr__.mTicket_normal.mLbValue = pUVar10;
        __return_storage_ptr__.mTicket_normal.mLbRemainTime = null;
        __return_storage_ptr__.mTicket_special.mGo = this_05;
        __return_storage_ptr__.mTicket_special.mLbValue = pUVar11;
        __return_storage_ptr__.mTicket_special.mLbRemainTime = null;
        __return_storage_ptr__.mTicket_legend.mGo = this_06;
        __return_storage_ptr__.mTicket_legend.mLbValue = pUVar12;
        __return_storage_ptr__.mTicket_legend.mLbRemainTime = null;
        __return_storage_ptr__.mChallenge.mGo = this_07;
        __return_storage_ptr__.mChallenge.mLbValue = pUVar13;
        __return_storage_ptr__.mChallenge.mLbRemainTime = null;
        __return_storage_ptr__.mHonor.mGo = this_08;
        __return_storage_ptr__.mHonor.mLbValue = pUVar14;
        __return_storage_ptr__.mHonor.mLbRemainTime = null;
        __return_storage_ptr__.mAncientRune.mGo = this_09;
        __return_storage_ptr__.mAncientRune.mLbValue = pUVar15;
        __return_storage_ptr__.mAncientRune.mLbRemainTime = null;
        __return_storage_ptr__.mEquipChallenge.mGo = this_10;
        __return_storage_ptr__.mEquipChallenge.mLbValue = pUVar16;
        __return_storage_ptr__.mEquipChallenge.mLbRemainTime = null;
        __return_storage_ptr__.mGuildCoin.mGo = this_11;
        __return_storage_ptr__.mGuildCoin.mLbValue = pUVar18;
        __return_storage_ptr__.mGuildCoin.mLbRemainTime = null;
        __return_storage_ptr__.mDimensionEnergy.mLbValue = pUVar19;
        __return_storage_ptr__.mDimensionEnergy.mLbRemainTime = null;
        __return_storage_ptr__.mPieceOfStar.mLbValue = pUVar20;
        __return_storage_ptr__.mPieceOfStar.mLbRemainTime = null;
        __return_storage_ptr__.mSoulStone.mLbValue = pUVar21;
        __return_storage_ptr__.mSoulStone.mLbRemainTime = null;
        __return_storage_ptr__.mEventCash.mLbValue = pUVar22;
        __return_storage_ptr__.mEventCash.mLbRemainTime = null;
        return __return_storage_ptr__;
    }

    public Info InitLobbyType()
    {
        Transform pTVar1;
        GameObject pGVar2;
        GameObject this_00;
        UILabel pUVar3;
        UISprite pUVar4;
        GameObject this_01;
        UILabel pUVar5;
        GameObject this_02;
        UILabel pUVar6;
        UILabel pUVar7;
        GameObject this_03;
        UILabel pUVar8;
        UILabel pUVar9;
        UIGrid pUVar10;
        UIManager this_04;
        float fVar12;
        Vector2 VVar13;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Lobby");
        pGVar2 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Lobby/Gold_12");
        this_00 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Lobby/Gold_12/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar4 = this_00.GetComponent<UISprite>();
        this.SetResolution(pUVar4);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Lobby/Cash_13");
        this_01 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Lobby/Cash_13/Label");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        pUVar4 = this_01.GetComponent<UISprite>();
        this.SetResolution(pUVar4);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Lobby/PVE_15");
        this_02 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Lobby/PVE_15/Label");
        pUVar6 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Lobby/PVE_15/Label_time");
        pUVar7 = pTVar1.GetComponent<UILabel>();
        pUVar4 = this_02.GetComponent<UISprite>();
        this.SetResolution(pUVar4);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Lobby/PVP_14");
        this_03 = pTVar1.gameObject;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Lobby/PVP_14/Label");
        pUVar8 = pTVar1.GetComponent<UILabel>();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Lobby/PVP_14/Label_time");
        pUVar9 = pTVar1.GetComponent<UILabel>();
        pUVar4 = this_03.GetComponent<UISprite>();
        this.SetResolution(pUVar4);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Lobby");
        pUVar10 = pTVar1.GetComponent<UIGrid>();
        fVar12 = pUVar10.cellWidth;
        this_04 = UIManager.Instance;
        VVar13 = this_04.GetFullScreenSize();
        pUVar10.cellWidth = (fVar12) * ((VVar13.x) / (720.0f));
        var __return_storage_ptr__ = new Info();
        __return_storage_ptr__.mGold.mGo = this_00;
        __return_storage_ptr__.mCash.mGo = this_01;
        __return_storage_ptr__.mPve.mGo = this_02;
        __return_storage_ptr__.mGoThis = pGVar2;
        __return_storage_ptr__.mGrid = null;
        __return_storage_ptr__.mPvp.mLbValue = pUVar8;
        __return_storage_ptr__.mPvp.mLbRemainTime = pUVar9;
        __return_storage_ptr__.mGold.mLbValue = pUVar3;
        __return_storage_ptr__.mGold.mLbRemainTime = null;
        __return_storage_ptr__.mCash.mLbValue = pUVar5;
        __return_storage_ptr__.mCash.mLbRemainTime = null;
        __return_storage_ptr__.mPve.mLbValue = pUVar6;
        __return_storage_ptr__.mPve.mLbRemainTime = pUVar7;
        __return_storage_ptr__.mPvp.mGo = this_03;
        return __return_storage_ptr__;
    }


    public void GotoShop(UI_Shop.TabType JAGNGAEKOCK)
    {
        UIManager this_01;
        UPSceneManager this_02;
        
        var tabType = JAGNGAEKOCK;
        this_01 = UIManager.Instance;
        this_01.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        this_02 = UPSceneManager.Instance;
        this_02.BeginFade(() =>
        {
            UIManager pUVar2;
            UI_Shop this_00;

            pUVar2 = UIManager.Instance;
            pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
            pUVar2 = UIManager.Instance;
            this_00 = pUVar2.CreateMainUI(UIManager.eMAIN_UI.UI_Shop) as UI_Shop;
            this_00.Init(tabType, false);
            return;
        }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
        return;
    }

    public void SetGoodsData(UI_TopInfo.eINFO FHNLPFPNEGF)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        UserInfo pUVar4;
        UserGoodsObj pGVar5;
        TableManager pTVar6;
        string pSVar7;
        UserGoodsObj pUVar10;
        object pOVar11;
        UILabel pUVar13;
        DungeonLimitTalbeStr GVar14;
        GameTableDataStr GVar15;
        int iStack_324;
        InnerDungeonLimitTalbeStr GStack_320;
        int iStack_304;
        Goods UStack_300;
        int iStack_2dc;
        UserExpStr GStack_2d8;
        Goods UStack_2c0;
        Goods UStack_2a0;
        GameObject pGStack_280;
        UILabel pUStack_278;
        UILabel pUStack_270;
        int iStack_25c;
        UserExpStr GStack_258;
        UserInfoObj GStack_240;
        int iStack_174;
        Goods UStack_170;
        GameObject pGStack_150;
        UILabel pUStack_148;
        UILabel pUStack_140;
        int iStack_134;
        UserInfoObj GStack_130;

        pUVar4 = UserInfo.Instance;
        pGVar5 = pUVar4.Goods;
        if ((pGVar5) != (null))
        {
            pUVar4 = UserInfo.Instance;
            pGVar5 = pUVar4.Goods;
            pGVar5.UpdateTickets();
            if ((FHNLPFPNEGF) == (eINFO.OTHER))
            {
                pUVar4 = UserInfo.Instance;
                iVar3 = pUVar4.GetGoodsCount(EGAME_GOODS_TYPE.GOLD);
                var uStack_68 = iVar3;
                pUVar13 = this.INFPOAKAOCB.mGold.mLbValue;
                pTVar6 = TableManager.Instance;
                GVar15 = pTVar6.GetGameInfo(0x186a6, 0);
                if ((GVar15.mValue01) < (iVar3))
                {
                    pSVar7 = UtilityClass.ChangeNumber(iVar3);
                }
                else
                {
                    pSVar7 = Inlined.FUN_024e6208(uStack_68, "N0");
                }
                pUVar13.text = pSVar7;
                pUVar4 = UserInfo.Instance;
                iVar3 = pUVar4.GetGoodsCount(EGAME_GOODS_TYPE.ELYON);
                uStack_68 = iVar3;
                pUVar13 = this.INFPOAKAOCB.mCash.mLbValue;
                pTVar6 = TableManager.Instance;
                GVar15 = pTVar6.GetGameInfo(0x186a6, 0);
                if ((GVar15.mValue01) < (iVar3))
                {
                    iVar3 = uStack_68;
                    pSVar7 = UtilityClass.ChangeNumber(iVar3);
                }
                else
                {
                    pSVar7 = Inlined.FUN_024e6208(uStack_68, "N0");
                }
                pUVar13.text = pSVar7;
                pUVar13 = this.INFPOAKAOCB.mPve.mLbValue;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iStack_134 = pGVar5.mPveTicket;
                pTVar6 = TableManager.Instance;
                pUVar4 = UserInfo.Instance;
                GStack_130 = pUVar4.UserInfoObj;
                GStack_258 = pTVar6.GetUserLevel(GStack_130.mLevel);
                iStack_174 = GStack_258.mPVE_Ticket_Max;
                pSVar7 = UtilityClass.StrFormat("{0:N0}/{1:N0}", iStack_134, iStack_174);
                pUVar13.text = pSVar7;
                pUStack_140 = this.INFPOAKAOCB.mPve.mLbRemainTime;
                pUStack_148 = this.INFPOAKAOCB.mPve.mLbValue;
                pGStack_150 = this.INFPOAKAOCB.mPve.mGo;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mPveTicket;
                iVar1 = this.PHMPFMMPPFL;
                iVar2 = this.DMPEEPJMJFE;
                pUVar4 = UserInfo.Instance;
                pUVar10 = pUVar4.Goods;
                UStack_2c0.mLbRemainTime = pUStack_140;
                UStack_2c0.mLbValue = pUStack_148;
                UStack_2c0.mGo = pGStack_150;
                this.SetRemainTime(UStack_2c0, iVar3, iVar1, iVar2, pUVar10.mPveCalculationTime);
                pUVar13 = this.INFPOAKAOCB.mPvp.mLbValue;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iStack_25c = pGVar5.mPvpTicket;
                pTVar6 = TableManager.Instance;
                pUVar4 = UserInfo.Instance;
                GStack_240 = pUVar4.UserInfoObj;
                GStack_2d8 = pTVar6.GetUserLevel(GStack_240.mLevel);
                iStack_2dc = GStack_2d8.mPVP_Ticket_Max;
                pSVar7 = UtilityClass.StrFormat("{0:N0}/{1:N0}", iStack_25c, iStack_2dc);
                pUVar13.text = pSVar7;
                pUStack_270 = this.INFPOAKAOCB.mPvp.mLbRemainTime;
                pUStack_278 = this.INFPOAKAOCB.mPvp.mLbValue;
                pGStack_280 = this.INFPOAKAOCB.mPvp.mGo;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mPvpTicket;
                iVar1 = this.POLCPOEAFAO;
                iVar2 = this.CIEPKGICKCE;
                pUVar4 = UserInfo.Instance;
                pUVar10 = pUVar4.Goods;
                UStack_300.mLbRemainTime = pUStack_270;
                UStack_300.mLbValue = pUStack_278;
                UStack_300.mGo = pGStack_280;
                this.SetRemainTime(UStack_300, iVar3, iVar1, iVar2, pUVar10.mPvpCalculationTime);
                pUVar13 = this.INFPOAKAOCB.mTicket_normal.mLbValue;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                pSVar7 = Inlined.FUN_024e6208(pGVar5.mNormalSummonTicket, "N0");
                pUVar13.text = pSVar7;
                pUVar13 = this.INFPOAKAOCB.mTicket_special.mLbValue;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                pSVar7 = Inlined.FUN_024e6208(pGVar5.mHighSummonTicket, "N0");
                pUVar13.text = pSVar7;
                pUVar13 = this.INFPOAKAOCB.mTicket_legend.mLbValue;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                pSVar7 = Inlined.FUN_024e6208(pGVar5.mLegendSummonTicket, "N0");
                pUVar13.text = pSVar7;
                pUVar13 = this.INFPOAKAOCB.mChallenge.mLbValue;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                pOVar11 = Inlined.FUN_024e6208(pGVar5.mChallenge, "N0");
                pTVar6 = TableManager.Instance;
                GVar15 = pTVar6.GetGameInfo(0x927e4, 0);
                iStack_304 = GVar15.mValue01;
                pSVar7 = UtilityClass.StrFormat("{0} / {1}", pOVar11, iStack_304);
                pUVar13.text = pSVar7;
                pUVar13 = this.INFPOAKAOCB.mHonor.mLbValue;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                pSVar7 = Inlined.FUN_024e6208(pGVar5.mHonorPoint, "N0");
                pUVar13.text = pSVar7;
                pUVar13 = this.INFPOAKAOCB.mAncientRune.mLbValue;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                pSVar7 = Inlined.FUN_024e6208(pGVar5.mAncientRunePoint, "N0");
                pUVar13.text = pSVar7;
                pUVar13 = this.INFPOAKAOCB.mEquipChallenge.mLbValue;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                pOVar11 = Inlined.FUN_024e6208(pGVar5.mEquipChallenge, "N0");
                pTVar6 = TableManager.Instance;
                GVar14 = pTVar6.GetDungeonLimitTable(21000);
                GStack_320 = GVar14.list[0];
                iStack_324 = GStack_320.enterLimit;
                pSVar7 = UtilityClass.StrFormat("{0} / {1}", pOVar11, iStack_324);
                pUVar13.text = pSVar7;
                pUVar13 = this.INFPOAKAOCB.mGuildCoin.mLbValue;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                pSVar7 = Inlined.FUN_024e6208(pGVar5.mGuildWarCoin, "N0");
                pUVar13.text = pSVar7;
                pUVar13 = this.INFPOAKAOCB.mDimensionEnergy.mLbValue;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                pSVar7 = Inlined.FUN_024e6208(pGVar5.mEnergyOfDimensionTotal, "N0");
                pUVar13.text = pSVar7;
                pUVar13 = this.INFPOAKAOCB.mPieceOfStar.mLbValue;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                pSVar7 = Inlined.FUN_024e6208(pGVar5.mPieceOfStar, "N0");
                pUVar13.text = pSVar7;
                pUVar13 = this.INFPOAKAOCB.mSoulStone.mLbValue;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                pSVar7 = Inlined.FUN_024e6208(pGVar5.mSoulStone, "N0");
                pUVar13.text = pSVar7;
                pUVar13 = this.INFPOAKAOCB.mEventCash.mLbValue;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                pSVar7 = Inlined.FUN_024e6208(pGVar5.mEventCash, "N0");
                pUVar13.text = pSVar7;
                pUVar13 = this.INFPOAKAOCB.mDimensionEnergyAttack.mLbValue;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                pSVar7 = Inlined.FUN_024e6208(pGVar5.mEnergyOfDimensionAttack, "N0");
                pUVar13.text = pSVar7;
            }
            else if (FHNLPFPNEGF == eINFO.LOBBY)
            {
                pUVar4 = UserInfo.Instance;
                iVar3 = pUVar4.GetGoodsCount(EGAME_GOODS_TYPE.GOLD);
                pUVar13 = this.KDECHOPEEIC.mGold.mLbValue;
                pTVar6 = TableManager.Instance;
                GVar15 = pTVar6.GetGameInfo(0x186a6, 0);
                if ((GVar15.mValue01) < (iVar3))
                {
                    pSVar7 = UtilityClass.ChangeNumber(iVar3);
                }
                else
                {
                    pSVar7 = Inlined.FUN_024e6208(iVar3, "N0");
                }
                pUVar13.text = pSVar7;
                pUVar4 = UserInfo.Instance;
                iVar3 = pUVar4.GetGoodsCount(EGAME_GOODS_TYPE.ELYON);
                pUVar13 = this.KDECHOPEEIC.mCash.mLbValue;
                pTVar6 = TableManager.Instance;
                GVar15 = pTVar6.GetGameInfo(0x186a6, 0);
                iVar1 = iVar3;
                if ((GVar15.mValue01) < (iVar3))
                {
                    pSVar7 = UtilityClass.ChangeNumber(iVar1);
                }
                else
                {
                    pSVar7 = Inlined.FUN_024e6208(iVar3, "N0");
                }
                pUVar13.text = pSVar7;
                pUVar13 = this.KDECHOPEEIC.mPve.mLbValue;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                pTVar6 = TableManager.Instance;
                pUVar4 = UserInfo.Instance;
                GStack_130 = pUVar4.UserInfoObj;
                var GStack_320_1 = pTVar6.GetUserLevel(GStack_130.mLevel);
                iStack_134 = GStack_320_1.mPVE_Ticket_Max;
                pSVar7 = UtilityClass.StrFormat("{0:N0}/{1:N0}", pGVar5.mPveTicket, iStack_134);
                pUVar13.text = pSVar7;
                pUStack_140 = this.KDECHOPEEIC.mPve.mLbRemainTime;
                pUStack_148 = this.KDECHOPEEIC.mPve.mLbValue;
                pGStack_150 = this.KDECHOPEEIC.mPve.mGo;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mPveTicket;
                iVar1 = this.PHMPFMMPPFL;
                iVar2 = this.DMPEEPJMJFE;
                pUVar4 = UserInfo.Instance;
                pUVar10 = pUVar4.Goods;
                UStack_170.mLbRemainTime = pUStack_140;
                UStack_170.mLbValue = pUStack_148;
                UStack_170.mGo = pGStack_150;
                this.SetRemainTime(UStack_170, iVar3, iVar1, iVar2, pUVar10.mPveCalculationTime);
                pUVar13 = this.KDECHOPEEIC.mPvp.mLbValue;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iStack_174 = pGVar5.mPvpTicket;
                pTVar6 = TableManager.Instance;
                pUVar4 = UserInfo.Instance;
                GStack_240 = pUVar4.UserInfoObj;
                GStack_258 = pTVar6.GetUserLevel(GStack_240.mLevel);
                iStack_25c = GStack_258.mPVP_Ticket_Max;
                pSVar7 = UtilityClass.StrFormat("{0:N0}/{1:N0}", iStack_174, iStack_25c);
                pUVar13.text = pSVar7;
                pUStack_270 = this.KDECHOPEEIC.mPvp.mLbRemainTime;
                pUStack_278 = this.KDECHOPEEIC.mPvp.mLbValue;
                pGStack_280 = this.KDECHOPEEIC.mPvp.mGo;
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mPvpTicket;
                iVar1 = this.POLCPOEAFAO;
                iVar2 = this.CIEPKGICKCE;
                pUVar4 = UserInfo.Instance;
                pUVar10 = pUVar4.Goods;
                UStack_2a0.mLbRemainTime = pUStack_270;
                UStack_2a0.mLbValue = pUStack_278;
                UStack_2a0.mGo = pGStack_280;
                this.SetRemainTime(UStack_2a0, iVar3, iVar1, iVar2, pUVar10.mPvpCalculationTime);
            }
        }
        return;
    }

    public void ShowOtherType(eGOODS[] MKIHBKGJBNC)
    {
        Vector3 b;
        Transform this_00;
        UIGrid pUVar2;
        GameObject pGVar3;
        uint uVar4;
        float uVar5;
        float uVar6;
        float uVar7;
        Vector3 VVar8;
        Vector3 local_70;

        this.IJJNPDEFMJL = eINFO.OTHER;
        pGVar3 = this.KDECHOPEEIC.mGoThis;
        UtilityClass.SetActiveSafe(pGVar3, false);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mGoThis, true);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mGold.mGo, false);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mCash.mGo, false);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mPve.mGo, false);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mPvp.mGo, false);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mTicket_normal.mGo, false);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mTicket_special.mGo, false);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mTicket_legend.mGo, false);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mChallenge.mGo, false);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mHonor.mGo, false);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mAncientRune.mGo, false);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mEquipChallenge.mGo, false);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mGuildCoin.mGo, false);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mDimensionEnergy.mGo, false);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mPieceOfStar.mGo, false);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mSoulStone.mGo, false);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mEventCash.mGo, false);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mDimensionEnergyAttack.mGo, false);
        uVar4 = 0;
        do
        {
            if ((MKIHBKGJBNC.Length) <= (uVar4))
            {
                pUVar2 = this.INFPOAKAOCB.mGrid;
                if ((pUVar2) != (null))
                {
                    pUVar2.Reposition();
                    return;
                }
            }
            switch (MKIHBKGJBNC[(int)uVar4])
            {
                case UI_TopInfo.eGOODS.GOLD:
                    pGVar3 = this.INFPOAKAOCB.mGold.mGo;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this.INFPOAKAOCB.mGold.mGo;
                    break;
                case UI_TopInfo.eGOODS.CASH:
                    pGVar3 = this.INFPOAKAOCB.mCash.mGo;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this.INFPOAKAOCB.mCash.mGo;
                    break;
                case UI_TopInfo.eGOODS.PVE:
                    pGVar3 = this.INFPOAKAOCB.mPve.mGo;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this.INFPOAKAOCB.mPve.mGo;
                    break;
                case UI_TopInfo.eGOODS.PVP:
                    pGVar3 = this.INFPOAKAOCB.mPvp.mGo;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this.INFPOAKAOCB.mPvp.mGo;
                    break;
                case UI_TopInfo.eGOODS.TICKET_NORMAL:
                    pGVar3 = this.INFPOAKAOCB.mTicket_normal.mGo;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this.INFPOAKAOCB.mTicket_normal.mGo;
                    break;
                case UI_TopInfo.eGOODS.TICKET_SPECIAL:
                    pGVar3 = this.INFPOAKAOCB.mTicket_special.mGo;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this.INFPOAKAOCB.mTicket_special.mGo;
                    break;
                case UI_TopInfo.eGOODS.TICKET_LEGEND:
                    pGVar3 = this.INFPOAKAOCB.mTicket_legend.mGo;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this.INFPOAKAOCB.mTicket_legend.mGo;
                    break;
                case UI_TopInfo.eGOODS.CHALLENGE:
                    pGVar3 = this.INFPOAKAOCB.mChallenge.mGo;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this.INFPOAKAOCB.mChallenge.mGo;
                    break;
                case UI_TopInfo.eGOODS.HONOR:
                    pGVar3 = this.INFPOAKAOCB.mHonor.mGo;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this.INFPOAKAOCB.mHonor.mGo;
                    break;
                case UI_TopInfo.eGOODS.ANCIENT_RUNE:
                    pGVar3 = this.INFPOAKAOCB.mAncientRune.mGo;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this.INFPOAKAOCB.mAncientRune.mGo;
                    break;
                case UI_TopInfo.eGOODS.EQUIP_CHALLENGE:
                    pGVar3 = this.INFPOAKAOCB.mEquipChallenge.mGo;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this.INFPOAKAOCB.mEquipChallenge.mGo;
                    break;
                case UI_TopInfo.eGOODS.GUILD_COIN:
                    pGVar3 = this.INFPOAKAOCB.mGuildCoin.mGo;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this.INFPOAKAOCB.mGuildCoin.mGo;
                    break;
                case UI_TopInfo.eGOODS.DIMENSION_ENERGY:
                    pGVar3 = this.INFPOAKAOCB.mDimensionEnergy.mGo;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this.INFPOAKAOCB.mDimensionEnergy.mGo;
                    break;
                case UI_TopInfo.eGOODS.PIECE_OF_STAR:
                    pGVar3 = this.INFPOAKAOCB.mPieceOfStar.mGo;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this.INFPOAKAOCB.mPieceOfStar.mGo;
                    break;
                case UI_TopInfo.eGOODS.SOUL_STONE:
                    pGVar3 = this.INFPOAKAOCB.mSoulStone.mGo;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this.INFPOAKAOCB.mSoulStone.mGo;
                    break;
                case UI_TopInfo.eGOODS.DIMENSION_ENERGY_ATTACK:
                    pGVar3 = this.INFPOAKAOCB.mDimensionEnergyAttack.mGo;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this.INFPOAKAOCB.mDimensionEnergyAttack.mGo;
                    break;
                case UI_TopInfo.eGOODS.EVENT_CASH:
                    pGVar3 = this.INFPOAKAOCB.mEventCash.mGo;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this.INFPOAKAOCB.mEventCash.mGo;
                    break;
                default:
                    uVar4 = (uVar4) + (1);
                    continue;
            }
            this_00 = pGVar3.transform;
            VVar8 = this_00.localPosition;
            local_70 = new(uVar4, 0, 0);
            b = local_70;
            uVar7 = VVar8.z;
            uVar6 = VVar8.y;
            uVar5 = VVar8.x;
            VVar8 += b;
            VVar8.x = uVar5;
            VVar8.y = uVar6;
            VVar8.z = uVar7;
            this_00.localPosition = VVar8;
            uVar4 = (uVar4) + (1);
        } while (true);
    }

    public void ShowLobbyType()
    {
        GameObject BGPFPBHEKJL;

        this.IJJNPDEFMJL = eINFO.LOBBY;
        BGPFPBHEKJL = this.KDECHOPEEIC.mGoThis;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        UtilityClass.SetActiveSafe(this.INFPOAKAOCB.mGoThis, false);
        return;
    }

    public void SetRemainTime(Goods JDDLFBIPNEG, int MFJNPCKFOLD, int EBEICBOOICO, int PIICFMNJHKA, long KKIFHMCPABM)
    {
        GameObject pGVar1;
        long iVar2;
        object IPJKHGDPJFJ;
        object IBCMBJBAJOD;
        string LNENGBAHBKI;
        UILabel pUVar3;

        pUVar3 = JDDLFBIPNEG.mLbRemainTime;
        if ((MFJNPCKFOLD) < (EBEICBOOICO))
        {
            pGVar1 = pUVar3.gameObject;
            UtilityClass.SetActiveSafe(pGVar1, true);
            iVar2 = ServerTimeInfo.TempGetUnixTimeStamp();
            Inlined.FUN_00faf9bc(out var uStack_48, 0, 0, ((PIICFMNJHKA) + (KKIFHMCPABM)) - (iVar2));
            pUVar3 = JDDLFBIPNEG.mLbRemainTime;
            var uStack_4c = Inlined.FUN_00fafbc0(uStack_48);
            IPJKHGDPJFJ = Inlined.FUN_024e6208(uStack_4c, "D2");
            uStack_4c = Inlined.FUN_00fafc08(uStack_48);
            IBCMBJBAJOD = Inlined.FUN_024e6208(uStack_4c, "D2");
            LNENGBAHBKI = UtilityClass.StrFormat("{0}:{1}", IPJKHGDPJFJ, IBCMBJBAJOD);
            pUVar3.text = LNENGBAHBKI;
        }
        else
        {
            pGVar1 = pUVar3.gameObject;
            UtilityClass.SetActiveSafe(pGVar1, false);
        }
        return;
    }

    public void SetResolution(UISprite AFGHGGHIJIN)
    {
        int iVar1;
        UIManager this_00;
        Vector2 VVar2;
        this_00 = UIManager.Instance;
        VVar2 = this_00.GetFullScreenSize();
        if ((AFGHGGHIJIN) != (null))
        {
            iVar1 = AFGHGGHIJIN.width;
            AFGHGGHIJIN.width = Mathf.FloorToInt(((VVar2.x) / (720.0f)) * (iVar1));
            return;
        }
    }

    public void ShowTweenPosition(bool ONABENKMFJP, float BEJJHEMFKDB)
    {
        TweenPosition this_00;
        this.CMNJNAKDDFL.duration = BEJJHEMFKDB;
        this_00 = this.CMNJNAKDDFL;
        if ((this_00) != (null))
        {
            if (ONABENKMFJP)
            {
                this_00.PlayReverse();
                return;
            }
            this_00.PlayForward();
            return;
        }
    }

    public void ShowAddGold(int NPGGCICBHIF)
    {
        GameObject BGPFPBHEKJL;
        string IPJKHGDPJFJ;
        string LNENGBAHBKI;
        UILabel this_00;
        UIPlayTween pUVar1;
        int iStack_24;

        iStack_24 = NPGGCICBHIF;
        pUVar1 = this.MAEGMEIGLLB.mPt;
        BGPFPBHEKJL = pUVar1.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        pUVar1 = this.MAEGMEIGLLB.mPt;
        pUVar1.Play(true);
        this_00 = this.MAEGMEIGLLB.mLbVal;
        IPJKHGDPJFJ = Inlined.FUN_024e6208(iStack_24, "N0");
        LNENGBAHBKI = UtilityClass.StrFormat("+{0}", IPJKHGDPJFJ);
        this_00.text = LNENGBAHBKI;
        return;
    }
}