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

    private AddEffect InitAddGold()
    {
        throw new NotImplementedException();
    }

    private Info InitOtherType()
    {
        throw new NotImplementedException();
    }

    private Info InitLobbyType()
    {
        throw new NotImplementedException();
    }

    public void GotoShop(UI_Shop.TabType JAGNGAEKOCK)
    {
        throw new NotImplementedException();
    }

    private void SetGoodsData(eINFO FHNLPFPNEGF)
    {
        throw new NotImplementedException();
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

    internal void ShowLobbyType()
    {
        throw new NotImplementedException();
    }
}