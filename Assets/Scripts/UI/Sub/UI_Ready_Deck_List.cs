using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Ready_Deck_List : BaseSubUI
{
    private eLINE _NMMHNBOEJIO_k__BackingField;
    private UI_UPGridReuse KNLGJKILICE;
    private UI_UPScrollViewReuse IHNKHGMGELB;
    private eDECK_TYPE KGHHIFABKDJ;
    private List<List<GameDefine.BattleDeckObj>> ICDHCEAEDNN;

    public eLINE mLine { get => _NMMHNBOEJIO_k__BackingField; set => _NMMHNBOEJIO_k__BackingField = value; }

    public enum eDECK_TYPE
    {
        NONE = 0,
        GUILD_WAR_GOD = 1,
        PVP = 2,
        WORLD_BOSS = 3,
        WORLD_BOSS_ATTACK = 4
    }

    public enum eLINE
    {
        _2 = 2,
        _3 = 3
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        UIButton pUVar2;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Title");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("battleready0060");
        this_00.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Guild_Battle_God_Deck_Setting_Popup_Btn_Exit");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.OnClickClose);
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.OnClickClose();
        return;
    }

    public void CreateDeckList(UI_Ready_Deck_List.eDECK_TYPE JMGNAOJMGAJ, List<List<BattleDeckObj>> HFINEAOMDHN, UI_Ready_Deck_List.eLINE KEAKEJFJFBL)
    {
        int iVar1;
        int NFCBLLCLGHM;
        TableManager this_00;
        UI_UPGridReuse this_01;
        int iVar2;
        GameTableDataStr GVar3;

        this.KGHHIFABKDJ = JMGNAOJMGAJ;
        this.ICDHCEAEDNN = HFINEAOMDHN;
        this._NMMHNBOEJIO_k__BackingField = KEAKEJFJFBL;
        switch (JMGNAOJMGAJ)
        {
            case eDECK_TYPE.GUILD_WAR_GOD:
                this_00 = TableManager.Instance;
                iVar1 = 0x61a88;
                break;
            case eDECK_TYPE.PVP:
                this_00 = TableManager.Instance;
                iVar1 = 0x927f1;
                break;
            case eDECK_TYPE.WORLD_BOSS:
            case eDECK_TYPE.WORLD_BOSS_ATTACK:
                this_00 = TableManager.Instance;
                iVar1 = 0x7a186;
                break;
            default:
                iVar2 = 6;
                goto LAB_01bc5f8c;
        }
        GVar3 = this_00.GetGameInfo(iVar1, 0);
        iVar2 = GVar3.mValue01;
    LAB_01bc5f8c:
        this.InitScrollView(KEAKEJFJFBL);
        iVar1 = this.ICDHCEAEDNN.Count;
        this_01 = this.KNLGJKILICE;
        NFCBLLCLGHM = this.ICDHCEAEDNN.Count;
        if ((iVar1) < (iVar2))
        {
            NFCBLLCLGHM = (NFCBLLCLGHM) + (1);
        }
        this_01.UpdateSlotDatas(NFCBLLCLGHM);
        return;
    }

    public void OnClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Deck_List);
        return;
    }

    public void InitScrollView(UI_Ready_Deck_List.eLINE KEAKEJFJFBL)
    {
        Transform pTVar1;
        UI_UPScrollViewReuse pUVar2;
        UI_UPGridReuse pUVar3;
        GameObject this_00;
        string ppSVar5;

        if ((KEAKEJFJFBL) == (eLINE._3))
        {
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_List/Scroll View_Line3");
            pUVar2 = pTVar1.GetComponent<UI_UPScrollViewReuse>();
            this.IHNKHGMGELB = pUVar2;
            pTVar1 = pUVar2.transform;
            pTVar1 = pTVar1.Find("Grid");
            pUVar3 = pTVar1.GetComponent<UI_UPGridReuse>();
            this.KNLGJKILICE = pUVar3;
            pUVar3.InitSlots<UI_DeckSettingGroupSlot>(this.InitSlot);
            pTVar1 = this.transform;
            ppSVar5 = "Group_List/Scroll View_Line2";
        }
        else
        {
            if ((KEAKEJFJFBL) != (eLINE._2))
            {
                return;
            }
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_List/Scroll View_Line2");
            pUVar2 = pTVar1.GetComponent<UI_UPScrollViewReuse>();
            this.IHNKHGMGELB = pUVar2;
            pTVar1 = pUVar2.transform;
            pTVar1 = pTVar1.Find("Grid");
            pUVar3 = pTVar1.GetComponent<UI_UPGridReuse>();
            this.KNLGJKILICE = pUVar3;
            pUVar3.InitSlots<UI_DeckSettingGroupSlot>(this.InitSlot);
            pTVar1 = this.transform;
            ppSVar5 = "Group_List/Scroll View_Line3";
        }
        pTVar1 = pTVar1.Find(ppSVar5);
        this_00 = pTVar1.gameObject;
        this_00.SetActive(false);
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        int iVar1;
        UI_DeckSettingGroupSlot this_00;
        List<BattleDeckObj> this_01;
        bool KNHNIAOPELG;
        eDECK_TYPE KGHHIFABKDJ;

        this_00 = KPABBBGBLAP.GetComponent<UI_DeckSettingGroupSlot>();
        iVar1 = this.ICDHCEAEDNN.Count;
        if ((FGNBLEPEEJI) < (iVar1))
        {
            this_01 = this.ICDHCEAEDNN[FGNBLEPEEJI];
            KGHHIFABKDJ = this.KGHHIFABKDJ;
            KNHNIAOPELG = false;
            this_00.SetDeck(KNHNIAOPELG, FGNBLEPEEJI, this_01, KGHHIFABKDJ, this.OnClickDeckAdd, this.OnClickDeckLoad, this.OnClickDeckSetting, this.OnClickDeckDelete);
        }
        else
        {
            this_01 = new();
            KNHNIAOPELG = true;
            KGHHIFABKDJ = eDECK_TYPE.NONE;
            this_00.SetDeck(KNHNIAOPELG, FGNBLEPEEJI, this_01, KGHHIFABKDJ, this.OnClickDeckAdd, null, null, null);
        }
        return;
    }

    public void OnClickDeckAdd(int FGNBLEPEEJI)
    {
        UIManager this_00;
        UI_Ready_Deck_SettingPopup this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Deck_SettingPopup) as UI_Ready_Deck_SettingPopup;
        this_01.LoadDeckSetting(this.KGHHIFABKDJ, FGNBLEPEEJI, this._NMMHNBOEJIO_k__BackingField, null);
        this_01.OnClickClose();
        return;
    }

    public void OnClickDeckLoad(int FGNBLEPEEJI)
    {
        eDECK_TYPE iVar1;
        UIManager pUVar3;

        iVar1 = this.KGHHIFABKDJ;
        if (iVar1 == eDECK_TYPE.WORLD_BOSS || iVar1 == eDECK_TYPE.WORLD_BOSS_ATTACK)
        {
            pUVar3 = UIManager.Instance;
            var this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Ready_WorldBoss) as UI_Ready_WorldBoss;
            var method_00 = this.ICDHCEAEDNN[FGNBLEPEEJI];
            this_00.LoadDeckSetting(method_00);
        }
        else if (iVar1 == eDECK_TYPE.PVP)
        {
            pUVar3 = UIManager.Instance;
            var this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Ready_Pvp) as UI_Ready_Pvp;
            var method_00 = this.ICDHCEAEDNN[FGNBLEPEEJI];
            this_00.LoadDeckSetting(method_00);
        }
        else if (iVar1 == eDECK_TYPE.GUILD_WAR_GOD)
        {
            pUVar3 = UIManager.Instance;
            var this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Ready_Guild_Battle_God) as UI_Ready_Guild_Battle_God;
            var method_00 = this.ICDHCEAEDNN[FGNBLEPEEJI];
            this_00.LoadDeckSetting(method_00);
        }
        this.OnClickClose();
        return;
    }

    public void OnClickDeckSetting(int FGNBLEPEEJI)
    {
        eDECK_TYPE EOEOFIBDCOI;
        eLINE KEAKEJFJFBL;
        UIManager this_00;
        UI_Ready_Deck_SettingPopup this_01;
        List<BattleDeckObj> HFINEAOMDHN;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Deck_SettingPopup) as UI_Ready_Deck_SettingPopup;
        EOEOFIBDCOI = this.KGHHIFABKDJ;
        KEAKEJFJFBL = this._NMMHNBOEJIO_k__BackingField;
        HFINEAOMDHN = this.ICDHCEAEDNN[FGNBLEPEEJI];
        this_01.LoadDeckSetting(EOEOFIBDCOI, FGNBLEPEEJI, KEAKEJFJFBL, HFINEAOMDHN);
        this_01.OnClickClose();
        return;
    }

    public void OnClickDeckDelete(int FGNBLEPEEJI)
    {
        bool bVar1;
        UserInfo pUVar2;
        NetworkManager this_00;
        GameInfo this_01;
        List<List<BattleDeckObj>> HBDFEHNOJCF;
        HttpData_SetManagedDeck this_02;
        StageStr GStack_138;

        pUVar2 = UserInfo.Instance;
        bVar1 = pUVar2.DeckDelete(FGNBLEPEEJI);
        if (bVar1)
        {
            this_00 = NetworkManager.Instance;
            this_01 = GameInfo.Instance;
            GStack_138 = this_01.CurrentStage;
            pUVar2 = UserInfo.Instance;
            HBDFEHNOJCF = pUVar2.mDeckGroupList;
            this_02 = new(GStack_138.mChapter_id, HBDFEHNOJCF);
            this_00.SendPacket<HttpData_SetManagedDeck>(this_02, (Dictionary<string, object> IHDIMAPMCNH) =>
            {
                int iVar1;
                UI_UPGridReuse this_00;

                this_00 = this.KNLGJKILICE;
                iVar1 = this.ICDHCEAEDNN.Count;
                this_00.UpdateSlotDatas((iVar1) + (1));
                return;
            }, true);
        }
        return;
    }

}