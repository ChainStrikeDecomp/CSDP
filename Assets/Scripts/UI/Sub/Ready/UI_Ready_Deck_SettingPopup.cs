using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Ready_Deck_SettingPopup : Base_UI_Ready
{
    private const int AOJBFLLJCDJ = 5;
    private const int PLFKIOMIGFG = 7;
    private GameObject[,] GJGLNHFEMCC;
    private UI_Ready_Arrangement_Slot_MyCharacter[,] MHDLOBAJGLM;
    private UI_Ready_Arrangement_Slot_Enemy[,] JMNKMOMEJIJ;
    private UILabel AMMEJJHOBBK;
    private UILabel EGIGBKBLNJF;
    private GameObject PDLFFHLFJDH;
    private Coroutine CELHOLKNMOJ;
    private int PNEMAOGMCHC;
    private readonly Vector2 CIOAEABELPA;
    private WaitForSeconds PIKLMHLNAIN;
    private int LAKCHBIFDOA;
    private UI_Ready_Deck_List.eDECK_TYPE KGHHIFABKDJ;
    private UI_Ready_Deck_List.eLINE DIDGOEELKFJ;

    public override void Awake()
    {
        Transform pTVar2;
        GameInfo this_00;
        WaveManager this_01;
        UIManager this_02;
        UI_Ready_Mouse this_03;
        UIButton pUVar4;
        UILabel pUVar6;
        TableManager pTVar7;
        string pSVar8;
        GameObject pGVar10;
        UI_CommonSort_Character this_04;
        UISprite pUVar11;
        List<EventDelegate> pLVar13;
        StageStr GStack_158;

        base.Awake();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info_Arrange/Enemy_Original/Boss");
        UIUtilityClass.SetTextImageSprite_1(pTVar2);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info_Arrange/MyCharacter_Original/Leader");
        UIUtilityClass.SetTextImageSprite_1(pTVar2);
        this_00 = GameInfo.Instance;
        GStack_158 = this_00.CurrentStage;
        if ((GStack_158.mBattle_mode) == ESTAGE_BATTLE_TYPE.WAVE)
        {
            this_01 = WaveManager.Instance;
            this_01.Init();
        }
        this_02 = UIManager.Instance;
        this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Mouse) as UI_Ready_Mouse;
        this_03.Init(this, false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Ready_Guild_Battle_God_Deck_Popup_Btn_Cancel");
        pUVar4 = pTVar2.GetComponent<UIButton>();
        pLVar13 = pUVar4.onClick;
        EventDelegate.Set(pLVar13, this.ClickCancel);
        pTVar2 = pUVar4.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("common0008");
        pUVar6.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Ready_Guild_Battle_God_Deck_Popup_Btn_Save");
        pUVar4 = pTVar2.GetComponent<UIButton>();
        pLVar13 = pUVar4.onClick;
        EventDelegate.Set(pLVar13, this.ClickSave);
        pTVar2 = pUVar4.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("guardianmanage_0112");
        pUVar6.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Dimmed");
        pUVar4 = pTVar2.GetComponent<UIButton>();
        pLVar13 = pUVar4.onClick;
        EventDelegate.Set(pLVar13, this.ClickThis);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Title/Label");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pUVar6.text = pTVar7.GetDescription("battleready0063");
        this.InitLeader();
        this.InitCharList("List/Info_UserCharList/Scroll View/Grid");
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/UI_Ready_Guild_Battle_Button_tab-myteam/Label");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        pTVar7 = TableManager.Instance;
        pSVar8 = pTVar7.GetDescription("battleready0005");
        pUVar6.text = pSVar8;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("List/UI_Ready_Guild_Battle_Button_Sort");
        pGVar10 = pTVar2.gameObject;
        this_04 = pGVar10.AddComponent<UI_CommonSort_Character>();
        this_04.Init(base.SetCharList, ECHARACTER_MATERIAL_TYPE.NONE, "UI_Ready_Guild_Battle_God_Btn_Arrow");
        pGVar10 = this_04.gameObject;
        pGVar10.SetActive(true);
        this.InitRange();
        this.InitArrangedSlots();
        this.InitLeftInfo();
        this.InitEnemies();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Black/Sprite");
        pUVar11 = pTVar2.GetComponent<UISprite>();
        this.ELOEDJOJBCH = pUVar11;
        this.DisableBlock();
        this.ClearSeletedChar();
        return;
    }

    public override void CustomBackFunction() => ClickCancel();


    public UI_Ready_Deck_SettingPopup()
    {
        GameObject[,] pGVar1;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar2;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar3;
        WaitForSeconds this_00;
        Vector2 VStack_28;

        pGVar1 = new GameObject[5, 7];
        this.GJGLNHFEMCC = pGVar1;
        pUVar2 = new UI_Ready_Arrangement_Slot_MyCharacter[5, 7];
        this.MHDLOBAJGLM = pUVar2;
        pUVar3 = new UI_Ready_Arrangement_Slot_Enemy[5, 7];
        this.JMNKMOMEJIJ = pUVar3;
        VStack_28 = new(2.0f, 0.0f);
        this.CIOAEABELPA.x = VStack_28.x;
        this.CIOAEABELPA.y = VStack_28.y;
        this_00 = new(2.0f);
        this.PIKLMHLNAIN = this_00;
        this.DIDGOEELKFJ = UI_Ready_Deck_List.eLINE._2;
        return;
    }

    public override void ClearSeletedChar()
    {
        base.ClearSeletedChar();
        this.SetNormalState();
        this.TurnOffRange();
        this.CEJDHGKAMBK = false;
        this.HAJCHLCHPKB.SetEffect(false);
        return;
    }

    public override void ClickListSlot(CharacterObj EANLOPNHBIE)
    {
        CharacterObj pGVar1;
        bool bVar2;
        TableManager this_00;
        TableManager this_01;
        CharacterObj GStack_350;
        CharacterTableStr GStack_110;

        if ((EANLOPNHBIE.mChar_type) != (0))
        {
            return;
        }
        pGVar1 = this.FNFGNLGLPEC;
        var uVar5 = pGVar1.Equals(EANLOPNHBIE);
        if (!uVar5)
        {
            if ((EANLOPNHBIE.mID) != (0))
            {
                this_00 = TableManager.Instance;
                this_01 = TableManager.Instance;
                GStack_110 = this_01.GetCharacterTable(EANLOPNHBIE.mID);
                bVar2 = this_00.IsBlockedFunctionControlInt("char_batch_dimmed", GStack_110.mCharacterGroupUID);
                if (bVar2)
                {
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
            }
            if ((this.CEJDHGKAMBK) != (false))
            {
                var auStack_1d0 = EANLOPNHBIE;
                var GStack_110_00 = auStack_1d0;
                var x = this.GetArrangedSlot(GStack_110_00);
                bVar2 = x != null;
                if (bVar2)
                {
                    var auStack_290 = EANLOPNHBIE;
                    GStack_110_00 = auStack_290;
                    this.SetLeader(GStack_110_00);
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
            }
            this.TurnOffRange();
            this.SetNormalState();
            this.FNFGNLGLPEC = EANLOPNHBIE;
            GStack_350 = EANLOPNHBIE;
            this.SetArrangementState(GStack_350);
            this.CEJDHGKAMBK = false;
        }
        else
        {
            this.ClearSeletedChar();
        }
        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
        return;
    }

    public void ClickThis()
    {
        this.ClearSeletedChar();
        return;
    }

    public void ClosePopup()
    {
        UI_Ready_Deck_List.eDECK_TYPE JMGNAOJMGAJ;
        UIManager pUVar2;
        UI_Ready_Deck_List this_00;
        UserInfo this_01;
        List<List<BattleDeckObj>> HFINEAOMDHN;

        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Deck_SettingPopup);
        pUVar2 = UIManager.Instance;
        pUVar2.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Mouse);
        pUVar2 = UIManager.Instance;
        this_00 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Deck_List) as UI_Ready_Deck_List;
        JMGNAOJMGAJ = this.KGHHIFABKDJ;
        this_01 = UserInfo.Instance;
        HFINEAOMDHN = this_01.mDeckGroupList;
        this_00.CreateDeckList(JMGNAOJMGAJ, HFINEAOMDHN, this.DIDGOEELKFJ);
        SoundHelper.StopAll();
        SoundHelper.Play("bgm_guildbattle", 0.0f);
        return;
    }

    public override UI_Ready_Arrangement_Slot_MyCharacter GetArrangedSlot(CharacterObj EANLOPNHBIE)
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar11;
        int uVar12;

        uVar11 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar11))
            {
                return null;
            }
            uVar12 = 0;
            var lVar10 = uVar11;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar12))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                x = pUVar8[lVar10, uVar12];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    var auStack_120 = pUVar8[lVar10, uVar12]._HJFDJPOFPHH_k__BackingField;
                    var auStack_1e0 = EANLOPNHBIE;
                    var uVar6 = auStack_120.Equals(auStack_1e0);
                    if (uVar6)
                    {
                        pUVar8 = this.MHDLOBAJGLM;
                        return pUVar8[lVar10, uVar12];
                    }
                }
                uVar12 = (uVar12) + (1);
            }
            uVar11 = (uVar11) + (1);
        } while (true);
    }

    public void InitArrangedSlots()
    {
        bool bVar1;
        int iVar2;
        TableManager this_00;
        GameInfo this_01;
        Transform pTVar3;
        GameObject original;
        GameObject this_02;
        UI_Ready_Arrangement_Slot_MyCharacter this_03;
        Transform pTVar5;
        GameObject BGPFPBHEKJL;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar6;
        GameObject[,] pGVar7;
        int uVar9;
        int uVar10;
        StageUserPlacementTableStr GVar11;
        Vector3 VVar12;

        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        var GStack_188_00 = this_01.CurrentStage;
        GVar11 = this_00.GetStageUserPlacementTable(GStack_188_00.mUserPlacementTableID);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Background/Info_Arrange/MyCharacter_Original");
        original = pTVar3.gameObject;
        UtilityClass.SetActiveSafe(original, false);
        uVar10 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar10))
            {
                return;
            }
            uVar9 = 0;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar9))
                {
                    break;
                }
                var GStack_188_01 = new UPVector2();
                Inlined.FUN_01b28c18(uVar10, uVar9, ref GStack_188_01);
                bVar1 = GVar11.mLocationInfoDictionary.ContainsKey(GStack_188_01);
                if (bVar1)
                {
                    this_02 = GameObject.Instantiate<GameObject>(original);
                    this_03 = this_02.AddComponent<UI_Ready_Arrangement_Slot_MyCharacter>();
                    pTVar3 = this_03.transform;
                    pGVar7 = this.GJGLNHFEMCC;
                    pTVar5 = pGVar7[uVar10, uVar9].transform;
                    pTVar5 = pTVar5.parent;
                    pTVar3.parent = pTVar5;
                    pTVar3 = this_03.transform;
                    VVar12 = Vector3.zero;
                    pTVar3.localPosition = VVar12;
                    pTVar3 = this_03.transform;
                    VVar12 = Vector3.one;
                    pTVar3.localScale = VVar12;
                    var GStack_188_02 = new Vector2(uVar10, uVar9);
                    this_03.Init(this, GStack_188_02, this.ClickArrangedSlot, this.TurnOnRange, this.TurnOffRange, "Member/Selecting/UI_Ready_Guild_Battle_God_Btn_Clear");
                    BGPFPBHEKJL = this_03.gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    pUVar6 = this.MHDLOBAJGLM;
                    pUVar6[uVar10, uVar9] = this_03;
                }
                uVar9 = (uVar9) + (1);
            }
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public void InitEnemies()
    {
        int iVar1;
        Transform pTVar2;
        GameObject original;
        GameObject this_00;
        UI_Ready_Arrangement_Slot_Enemy this_01;
        Transform pTVar4;
        GameObject BGPFPBHEKJL;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar5;
        GameObject[,] pGVar6;
        int uVar8;
        int uVar9;
        Vector3 VVar10;
        Vector2 VStack_88;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info_Arrange/Enemy_Original");
        original = pTVar2.gameObject;
        UtilityClass.SetActiveSafe(original, false);
        uVar8 = 0;
        do
        {
            iVar1 = this.JMNKMOMEJIJ.GetLength(0);
            if ((iVar1) <= (uVar8))
            {
                return;
            }
            uVar9 = 0;
            while (true)
            {
                iVar1 = this.JMNKMOMEJIJ.GetLength(1);
                if ((iVar1) <= (uVar9))
                {
                    break;
                }
                this_00 = Instantiate<GameObject>(original);
                this_01 = this_00.AddComponent<UI_Ready_Arrangement_Slot_Enemy>();
                VStack_88 = new(uVar8, uVar9);
                this_01.InitGuildWarGod(VStack_88);
                pTVar2 = this_01.transform;
                pGVar6 = this.GJGLNHFEMCC;
                pTVar4 = pGVar6[uVar8, uVar9].transform;
                pTVar4 = pTVar4.parent;
                pTVar2.parent = pTVar4;
                pTVar2 = this_01.transform;
                VVar10 = Vector3.zero;
                pTVar2.localPosition = VVar10;
                pTVar2 = this_01.transform;
                VVar10 = Vector3.one;
                pTVar2.localScale = VVar10;
                pUVar5 = this.JMNKMOMEJIJ;
                pUVar5[uVar8, uVar9] = this_01;
                BGPFPBHEKJL = this_01.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                uVar9 = (uVar9) + (1);
            }
            uVar8 = (uVar8) + (1);
        } while (true);
    }

    public void InitLeader()
    {
        Transform pTVar1;
        GameObject this_00;
        UI_Ready_LeaderSlot pUVar2;
        UILabel JJDACFGKCKA;
        CharacterObj GStack_f0;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("LeaderSlot");
        this_00 = pTVar1.gameObject;
        pUVar2 = this_00.AddComponent<UI_Ready_LeaderSlot>();
        this.HAJCHLCHPKB = pUVar2;
        pUVar2.Init(eTEAM._1, this.ClickLeaderSlot);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Leader_Info/Label_description");
        JJDACFGKCKA = pTVar1.GetComponent<UILabel>();
        pUVar2 = this.HAJCHLCHPKB;
        this.LBPNDNABHID = JJDACFGKCKA;
        GStack_f0 = new();
        this.SetLeaderSlot(pUVar2, JJDACFGKCKA, GStack_f0);
        return;
    }

    public void ClickCancel()
    {
        int FGNBLEPEEJI;
        bool bVar1;
        UserInfo this_00;
        List<ArrangedChar> EIDECJEIJMO;
        CommonMessageBox this_01;
        TableManager this_02;
        string NIALLLEJJJA;
        string AACDGMKJPIM;
        UI_Ready_Arrangement_Slot_MyCharacter[,] NHEKCHJJJHP;
        CharacterObj GStack_1c0;
        CharacterObj GStack_100;

        this_00 = UserInfo.Instance;
        FGNBLEPEEJI = this.LAKCHBIFDOA;
        NHEKCHJJJHP = this.MHDLOBAJGLM;
        GStack_100 = this.mLeader0;
        GStack_1c0 = GStack_100;
        EIDECJEIJMO = this.GetArrangedInfo(NHEKCHJJJHP, GStack_1c0);
        bVar1 = this_00.DeckEqualCheck(FGNBLEPEEJI, EIDECJEIJMO);
        if (bVar1)
        {
            this.ClosePopup();
        }
        else
        {
            this_01 = CommonMessageBox.Instance;
            this_02 = TableManager.Instance;
            NIALLLEJJJA = this_02.GetDescription("guardianmanage_0240");
            AACDGMKJPIM = String.Empty;
            this_01.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (UI_MessageBox.Action HAIGDEJKPGC) =>
            {
                if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                {
                    this.ClosePopup();
                    return;
                }
                return;
            });
        }
        return;
    }

    public void ClickSave()
    {
        int iVar1;
        List<ArrangedChar> pLVar2;
        UserInfo pUVar3;
        NetworkManager this_00;
        GameInfo this_01;
        List<List<BattleDeckObj>> HBDFEHNOJCF;
        HttpData_SetManagedDeck this_02;
        CommonMessageBox this_04;
        TableManager this_05;
        string NIALLLEJJJA;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar4;
        StageStr GStack_378;
        CharacterObj GStack_280;
        CharacterObj GStack_1c0;
        CharacterObj GStack_100;

        pUVar4 = this.MHDLOBAJGLM;
        GStack_100 = this.mLeader0;
        pLVar2 = this.GetArrangedInfo(pUVar4, GStack_100);
        iVar1 = pLVar2.Count;
        if ((iVar1) < (1))
        {
            this_04 = CommonMessageBox.Instance;
            this_05 = TableManager.Instance;
            NIALLLEJJJA = this_05.GetDescription("rankgame_def00");
            this_04.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        }
        else
        {
            pUVar3 = UserInfo.Instance;
            iVar1 = this.LAKCHBIFDOA;
            pUVar4 = this.MHDLOBAJGLM;
            GStack_1c0 = this.mLeader0;
            GStack_280 = GStack_1c0;
            pLVar2 = this.GetArrangedInfo(pUVar4, GStack_280);
            pUVar3.DeckSave(iVar1, pLVar2);
            this_00 = NetworkManager.Instance;
            this_01 = GameInfo.Instance;
            GStack_378 = this_01.CurrentStage;
            pUVar3 = UserInfo.Instance;
            HBDFEHNOJCF = pUVar3.mDeckGroupList;
            this_02 = new(GStack_378.mChapter_id, HBDFEHNOJCF);
            this_00.SendPacket<HttpData_SetManagedDeck>(this_02, (_) => this.ClosePopup(), true);
        }
        return;
    }

    public void InitLeftInfo()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        GameInfo this_00;
        GameObject pGVar5;
        int iStack_13c;
        StageStr GStack_138;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info/Enemy/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battle0040");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info/Enemy/Count");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.AMMEJJHOBBK = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info/Player/Total");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this_00 = GameInfo.Instance;
        GStack_138 = this_00.CurrentStage;
        iStack_13c = GStack_138.mUser_character;
        pSVar4 = UtilityClass.StrFormat("/{0}", iStack_13c);
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info/Player/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battle0041");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info/Player/Count");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.EGIGBKBLNJF = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Info/Player/Effect");
        pGVar5 = pTVar1.gameObject;
        this.PDLFFHLFJDH = pGVar5;
        this.SetCharacterNumber();
        return;
    }

    public void InitRange()
    {
        int iVar1;
        string n;
        Transform pTVar2;
        GameObject pGVar3;
        int uVar6;
        int uVar8;
        GameObject[,] pGVar9;
        int iStack_68;
        int uStack_64;

        uVar6 = 0;
        do
        {
            iVar1 = this.GJGLNHFEMCC.GetLength(0);
            if ((iVar1) <= (uVar6))
            {
                this.TurnOffRange();
                return;
            }
            uVar8 = 0;
            while (true)
            {
                iVar1 = this.GJGLNHFEMCC.GetLength(1);
                if ((iVar1) <= (uVar8))
                {
                    break;
                }
                uStack_64 = uVar8;
                iVar1 = this.GJGLNHFEMCC.GetLength(0);
                iStack_68 = (uVar6) + ((iVar1) * (uVar8));
                n = UtilityClass.StrFormat_1("Background/Info_Arrange/Slots/Slots{0}/Slot_{1}/Range", uStack_64, iStack_68);
                pGVar9 = this.GJGLNHFEMCC;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find(n);
                pGVar3 = pTVar2.gameObject;
                var lVar7 = uVar8;
                uVar8 = (uVar8) + (1);
                pGVar9[uVar6, lVar7] = pGVar3;
            }
            uVar6 = (uVar6) + (1);
        } while (true);
    }

    protected override void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        CharacterObj pGVar1;
        bool bVar2;
        UI_Ready_Slot this_00;
        TableManager this_02;
        TableManager this_03;
        CharacterObj[] pGVar9;

        this_00 = KPABBBGBLAP.GetComponent<UI_Ready_Slot>();
        pGVar9 = this.FKMGCHPHCGI;
        var GStack_110 = pGVar9[FGNBLEPEEJI];
        var GStack_290 = GStack_110;
        this_00.SetData(GStack_290, this.ClickListSlot, null);
        var auStack_350 = this_00.mCharObj;
        var auStack_1d0 = auStack_350;
        var uVar6 = auStack_1d0.Equals(new CharacterObj());
        if (uVar6)
        {
            return;
        }
        pGVar1 = this.FNFGNLGLPEC;
        uVar6 = pGVar1.Equals(new CharacterObj());
        if (!uVar6)
        {
            GStack_110 = this_00.mCharObj;
            auStack_350 = GStack_110;
            uVar6 = pGVar1.Equals(auStack_350);
            this_00.SetBan(false);
            if (uVar6)
            {
                this_00.SetDimmed(false);
                bVar2 = true;
                goto LAB_01bcc86c;
            }
            this_00.SetDimmed(true);
        }
        else
        {
            this_00.SetBan(false);
            this_00.SetDimmed(false);
        }
        bVar2 = false;
    LAB_01bcc86c:
        this_00.SetSelecting(bVar2);
        GStack_110 = this_00.mCharObj;
        if ((GStack_110.mID) != (0))
        {
            this_02 = TableManager.Instance;
            this_03 = TableManager.Instance;
            GStack_110 = this_00.mCharObj;
            var auStack_350_00 = this_03.GetCharacterTable(GStack_110.mID);
            bVar2 = this_02.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_350_00.mCharacterGroupUID);
            if (bVar2)
            {
                this_00.SetBan(false);
                this_00.SetDimmed(true);
                this_00.SetSelecting(false);
            }
        }
        auStack_350 = this_00.mCharObj;
        var auStack_4d0 = auStack_350;
        GStack_110 = auStack_4d0;
        var x = this.GetArrangedSlot(GStack_110);
        bVar2 = x != null;
        if ((this_00) != (null))
        {
            this_00.SetSelection(bVar2);
            return;
        }
    }

    public void LoadDeckSetting(UI_Ready_Deck_List.eDECK_TYPE EOEOFIBDCOI, int FGNBLEPEEJI, UI_Ready_Deck_List.eLINE KEAKEJFJFBL, List<BattleDeckObj> HFINEAOMDHN)
    {
        int KLNBJIGCNCJ;
        float fVar1;
        bool bVar2;
        int iVar3;
        UserInfo this_00;
        TableManager this_01;
        TableManager this_02;
        int index;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter this_03;

        this.KGHHIFABKDJ = EOEOFIBDCOI;
        this.LAKCHBIFDOA = FGNBLEPEEJI;
        this.DIDGOEELKFJ = KEAKEJFJFBL;
        this.SetEnemysByRound(0);
        if ((HFINEAOMDHN) != (null))
        {
            iVar3 = HFINEAOMDHN.Count;
            if ((0) < (iVar3))
            {
                index = 0;
                do
                {
                    var auStack_130 = HFINEAOMDHN[index];
                    if ((auStack_130.mType) != EPvPCharacterType.NEXUS)
                    {
                        this_00 = UserInfo.Instance;
                        var GStack_200 = HFINEAOMDHN[index];
                        var auStack_130_00 = this_00.GetCharObj(GStack_200.mCharUID);
                        KLNBJIGCNCJ = auStack_130_00.mID;
                        iVar3 = auStack_130_00.mUID;
                        if ((KLNBJIGCNCJ) != (0))
                        {
                            this_01 = TableManager.Instance;
                            this_02 = TableManager.Instance;
                            var auStack_130_01 = this_02.GetCharacterTable(KLNBJIGCNCJ);
                            bVar2 = this_01.IsBlockedFunctionControlInt("char_batch_dimmed", auStack_130_01.mCharacterGroupUID);
                            if (!(bVar2))
                            {
                                pUVar8 = this.MHDLOBAJGLM;
                                auStack_130 = HFINEAOMDHN[index];
                                fVar1 = auStack_130.mLocation.x;
                                GStack_200 = HFINEAOMDHN[index];
                                this_03 = pUVar8[(int)fVar1, (int)GStack_200.mLocation.y];
                                bVar2 = this_03 != null;
                                if (bVar2)
                                {
                                    var auStack_2c0 = auStack_130_00;
                                    this_03.SetCharacter(auStack_2c0);
                                    GStack_200 = HFINEAOMDHN[index];
                                    this_03.SetLeader((GStack_200.mIsLeader) != (false));
                                    var GStack_2d8 = HFINEAOMDHN[index];
                                    if ((GStack_2d8.mIsLeader) != (false))
                                    {
                                        this.SetLeader(auStack_130_00);
                                    }
                                }
                            }
                        }
                    }
                    index = (index) + (1);
                    iVar3 = HFINEAOMDHN.Count;
                } while ((index) < (iVar3));
            }
        }
        if ((this.KGHHIFABKDJ) == UI_Ready_Deck_List.eDECK_TYPE.PVP)
        {
            this.InitNexus();
        }
        this.SetNormalState();
        return;
    }

    public override void SetLeader(CharacterObj EANLOPNHBIE)
    {
        UI_Ready_LeaderSlot GHPNMNPENMN;
        UILabel JJDACFGKCKA;
        CharacterObj GStack_f0;

        this.ClearSeletedChar();
        GHPNMNPENMN = this.HAJCHLCHPKB;
        JJDACFGKCKA = this.LBPNDNABHID;
        GStack_f0 = EANLOPNHBIE;
        this.SetLeaderSlot(GHPNMNPENMN, JJDACFGKCKA, GStack_f0);
        this.UpdateArrangedLeader();
        return;
    }

    public void InitNexus()
    {
        UserInfo this_00;
        CharacterObj method_00;
        int uVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar3;
        UI_Ready_Arrangement_Slot_MyCharacter this_01;
        int uVar4;
        CharacterObj GStack_230;
        NexusObj GStack_170;
        CharacterObj GStack_140;
        NexusObj GStack_80;

        pUVar3 = this.MHDLOBAJGLM;
        uVar4 = (int)this.CIOAEABELPA.x;
        uVar2 = (int)this.CIOAEABELPA.y;
        this_01 = pUVar3[uVar4, uVar2];
        this_00 = UserInfo.Instance;
        GStack_80 = this_00.GetNexusObj();
        GStack_170.mCritical_damage_rate_level = GStack_80.mCritical_damage_rate_level;
        GStack_170.mSpell_resistance_rate_level = GStack_80.mSpell_resistance_rate_level;
        GStack_170.mHp_level = GStack_80.mHp_level;
        GStack_170.mCritical_rate_level = GStack_80.mCritical_rate_level;
        GStack_170.mBuff_list = GStack_80.mBuff_list;
        GStack_170.mSkillLevels = GStack_80.mSkillLevels;
        GStack_170.mAttack_level = GStack_80.mAttack_level;
        GStack_170.mDefense_level = GStack_80.mDefense_level;
        GStack_170.mUid = GStack_80.mUid;
        GStack_170.mId = GStack_80.mId;
        GStack_140 = UtilityClass.ChangeToCharObj(GStack_170);
        GStack_230 = GStack_140;
        this_01.SetCharacter(GStack_230);
        this.SetCharacterNumber();
        return;
    }

    public void SetEnemysByRound(int JALOEOJMAMF)
    {
        float fVar1;
        int iVar2;
        int iVar3;
        TableManager pTVar4;
        GameInfo pGVar5;
        GameObject BGPFPBHEKJL;
        WaveManager this_00;
        List<CharacterPlacementTableStr> this_02;
        UILabel this_03;
        int uVar8;
        int iVar9;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar10;
        UI_Ready_Arrangement_Slot_Enemy this_04;
        int uVar11;
        PlacementTableStr GVar13;
        CharacterPlacementTableStr GStack_808;
        CharacterPlacementTableStr GStack_690;
        CharacterPlacementTableStr GStack_518;
        StageStr GStack_228;
        CharacterTableStr GStack_130;
        int iStack_74;

        iStack_74 = 0;
        this.PNEMAOGMCHC = JALOEOJMAMF;
        pTVar4 = TableManager.Instance;
        pGVar5 = GameInfo.Instance;
        var auStack_3a0 = pGVar5.CurrentStage;
        GStack_228 = auStack_3a0;
        GVar13 = pTVar4.GetPlacementTable(GStack_228, JALOEOJMAMF);
        this_02 = GVar13.mCharacterPlacementList;
        if ((this_02) != (null))
        {
            uVar8 = 0;
            while (true)
            {
                iVar2 = this.JMNKMOMEJIJ.GetLength(0);
                if ((iVar2) <= (uVar8))
                {
                    break;
                }
                uVar11 = 0;
                while (true)
                {
                    iVar2 = this.JMNKMOMEJIJ.GetLength(1);
                    if ((iVar2) <= (uVar11))
                    {
                        break;
                    }
                    pUVar10 = this.JMNKMOMEJIJ;
                    BGPFPBHEKJL = pUVar10[uVar8, uVar11].gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                    uVar11 = (uVar11) + (1);
                }
                uVar8 = (uVar8) + (1);
            }
            iVar3 = this_02.Count;
            iStack_74 = 0;
            if ((this.KGHHIFABKDJ) != UI_Ready_Deck_List.eDECK_TYPE.PVP)
            {
                pGVar5 = GameInfo.Instance;
                auStack_3a0 = pGVar5.CurrentStage;
                if (auStack_3a0.mBattle_mode == ESTAGE_BATTLE_TYPE.WAVE)
                {
                    this_00 = WaveManager.Instance;
                    iVar3 = this_00.GetAppearBattlePawnCount();
                }
                //Vector2.zero;
                if ((0) < (iVar3))
                {
                    iVar9 = 0;
                    do
                    {
                        var auStack_3a0_00 = this_02[iVar9];
                        fVar1 = auStack_3a0_00.mStartPositionX;
                        GStack_518 = this_02[iVar9];
                        pUVar10 = this.JMNKMOMEJIJ;
                        this_04 = pUVar10[(int)fVar1, (int)GStack_518.mStartPositionY];
                        GStack_690 = this_02[iVar9];
                        GStack_808 = GStack_690;
                        this_04.SetDataGuildWarBoss(GStack_808, this.TurnOnRange, true, false);
                        iVar9 = (iVar9) + (1);
                    } while ((iVar3) != (iVar9));
                    if ((0) < (iVar3))
                    {
                        iVar9 = 0;
                        do
                        {
                            pTVar4 = TableManager.Instance;
                            var auStack_3a0_00 = this_02[iVar9];
                            var GStack_518_00 = pTVar4.GetCharacterTable(auStack_3a0_00.mCharacterTableID);
                            GStack_130 = GStack_518_00;
                            var uVar7 = Inlined.FUN_01a25b94(GStack_130);
                            if (!uVar7)
                            {
                                iStack_74 = (iStack_74) + (1);
                            }
                            iVar9 = (iVar9) + (1);
                        } while ((iVar3) != (iVar9));
                    }
                }
            }
            this_03 = this.AMMEJJHOBBK;
            var method_00 = Inlined.FUN_024e61d4(iStack_74);
            this_03.text = method_00;
            this.CheckAttackRange();
            this.TurnOffRange();
        }
        return;
    }

    public void SetArrangementState(CharacterObj EANLOPNHBIE)
    {
        CharacterObj pGVar1;
        bool bVar3;
        bool bVar4;
        int iVar5;
        int iVar6;
        List<CharacterObj> pLVar7;
        GameInfo this_00;
        WorldBossAttackManager this_01;
        TableManager pTVar13;
        WorldBossManager pWVar14;
        UI_Ready_Arrangement_Slot_MyCharacter.eSTATE DJGCFHHJPLL;
        int uVar15;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar16;
        UI_Ready_Arrangement_Slot_MyCharacter this_02;
        int uVar20;
        CharacterObj GStack_468;
        CharacterObj GStack_3a8;
        Vector2 VStack_2e8;

        pLVar7 = this.GetArrangedChars_WithOutNexus();
        iVar5 = pLVar7.Count;
        this_00 = GameInfo.Instance;
        var auStack_228 = this_00.CurrentStage;
        var VStack_2e8_00 = EANLOPNHBIE;
        pLVar7 = this.GetArrangedChars_WithOutNexus();
        GStack_3a8 = VStack_2e8_00;
        bVar3 = this.IsOverlap(GStack_3a8, pLVar7, false);
        uVar20 = 0;
        do
        {
            iVar6 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar6) <= (uVar20))
            {
                return;
            }
            uVar15 = 0;
            while (true)
            {
                iVar6 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar6) <= (uVar15))
                {
                    break;
                }
                pUVar16 = this.MHDLOBAJGLM;
                this_02 = pUVar16[uVar20, uVar15];
                bVar4 = this_02 != null;
                if (bVar4)
                {
                    if ((this_02._HJFDJPOFPHH_k__BackingField.mChar_type) == (0))
                    {
                        pGVar1 = this_02._HJFDJPOFPHH_k__BackingField;
                        this_01 = WorldBossAttackManager.Instance;
                        bVar4 = this_01.IsWorldBossAttackChapter();
                        if (bVar4)
                        {
                            if (bVar3)
                            {
                                var auStack_130 = pGVar1;
                                var uVar11 = auStack_130.Equals(new CharacterObj());
                                if (!uVar11)
                                {
                                    pTVar13 = TableManager.Instance;
                                    var auStack_228_00 = pTVar13.GetCharacterTable(EANLOPNHBIE.mID);
                                    var sVar2 = auStack_228_00.mCharacterGroupUID;
                                    pTVar13 = TableManager.Instance;
                                    var VStack_2e8_01 = pTVar13.GetCharacterTable(this_02._HJFDJPOFPHH_k__BackingField.mID);
                                    if ((sVar2) == (VStack_2e8_01.mCharacterGroupUID))
                                    {
                                        DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE;
                                        this_02.SetState(DJGCFHHJPLL);
                                        uVar15 = (uVar15) + (1);
                                        continue;
                                    }
                                }
                                DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX;
                            }
                            else
                            {
                                var auStack_130 = pGVar1;
                                var uVar11 = auStack_130.Equals(EANLOPNHBIE);
                                if (!uVar11)
                                {
                                    auStack_130 = pGVar1;
                                    uVar11 = auStack_130.Equals(new CharacterObj());
                                    if (!uVar11)
                                    {
                                        DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE;
                                        this_02.SetState(DJGCFHHJPLL);
                                        uVar15 = (uVar15) + (1);
                                        continue;
                                    }
                                    DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.PLACE;
                                }
                                else
                                {
                                    DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.SELECTED;
                                }
                            }
                        }
                        else
                        {
                            pWVar14 = WorldBossManager.Instance;
                            bVar4 = pWVar14.IsWorldBossChapter();
                            if (bVar4)
                            {
                                pWVar14 = WorldBossManager.Instance;
                                VStack_2e8 = new(uVar20, uVar15);
                                GStack_468 = EANLOPNHBIE;
                                bVar4 = pWVar14.IsValidPos(GStack_468, VStack_2e8);
                                if (bVar4)
                                {
                                    var auStack_130 = pGVar1;
                                    var uVar11 = auStack_130.Equals(EANLOPNHBIE);
                                    if (!uVar11)
                                    {
                                        auStack_130 = pGVar1;
                                        uVar11 = auStack_130.Equals(new CharacterObj());
                                        if (!uVar11)
                                        {
                                            DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE;
                                            this_02.SetState(DJGCFHHJPLL);
                                            uVar15 = (uVar15) + (1);
                                            continue;
                                        }
                                        DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.PLACE;
                                    }
                                    else
                                    {
                                        DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.SELECTED;
                                    }
                                    this_02.SetState(DJGCFHHJPLL);
                                    uVar15 = (uVar15) + (1);
                                    continue;
                                }
                                DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX;
                                this_02.SetState(DJGCFHHJPLL);
                                uVar15 = (uVar15) + (1);
                                continue;
                            }
                            if (!(bVar3))
                            {
                                var auStack_130 = pGVar1;
                                var uVar11 = auStack_130.Equals(EANLOPNHBIE);
                                if (!uVar11)
                                {
                                    auStack_130 = pGVar1;
                                    uVar11 = auStack_130.Equals(new CharacterObj());
                                    if (!uVar11)
                                    {
                                        DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE;
                                        this_02.SetState(DJGCFHHJPLL);
                                        uVar15 = (uVar15) + (1);
                                        continue;
                                    }
                                    if ((iVar5) == (auStack_228.mUser_character))
                                    {
                                        var auStack_528 = EANLOPNHBIE;
                                        var x = this.GetArrangedSlot(auStack_528);
                                        bVar4 = x != null;
                                        if (!(bVar4))
                                        {
                                            uVar15 = (uVar15) + (1);
                                            continue;
                                        }
                                    }
                                    DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.PLACE;
                                    this_02.SetState(DJGCFHHJPLL);
                                    uVar15 = (uVar15) + (1);
                                    continue;
                                }
                                DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.SELECTED;
                                this_02.SetState(DJGCFHHJPLL);
                                uVar15 = (uVar15) + (1);
                                continue;
                            }
                            pTVar13 = TableManager.Instance;
                            var VStack_2e8_02 = pTVar13.GetCharacterTable(EANLOPNHBIE.mID);
                            var sVar2 = VStack_2e8_02.mCharacterGroupUID;
                            var auStack_130_03 = pGVar1;
                            var uVar11_00 = auStack_130_03.Equals(new CharacterObj());
                            if (uVar11_00)
                            {
                                DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX;
                                this_02.SetState(DJGCFHHJPLL);
                                uVar15 = (uVar15) + (1);
                                continue;
                            }
                            pTVar13 = TableManager.Instance;
                            var auStack_228_02 = pTVar13.GetCharacterTable(this_02._HJFDJPOFPHH_k__BackingField.mID);
                            if ((sVar2) != (auStack_228_02.mCharacterGroupUID))
                            {
                                uVar15 = (uVar15) + (1);
                                continue;
                            }
                            DJGCFHHJPLL = UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE;
                        }
                        this_02.SetState(DJGCFHHJPLL);
                    }
                }
                uVar15 = (uVar15) + (1);
            }
            uVar20 = (uVar20) + (1);
        } while (true);
    }

    public void ClickLeaderSlot()
    {
        CharacterObj pGVar1;
        bool bVar2;
        int iVar3;
        List<CharacterObj> this_00;
        UI_Ready_LeaderSlot this_01;

        pGVar1 = this.FNFGNLGLPEC;
        var uVar6 = pGVar1.Equals(new CharacterObj());
        if (!uVar6)
        {
            var auStack_1c0 = pGVar1;
            var auStack_100 = auStack_1c0;
            var x = this.GetArrangedSlot(auStack_100);
            bVar2 = x != null;
            if (bVar2)
            {
                var auStack_280 = pGVar1;
                auStack_100 = auStack_280;
                this.SetLeader(auStack_100);
            }
        }
        else
        {
            this_00 = this.GetArrangedChars_WithOutNexus();
            iVar3 = this_00.Count;
            if ((0) < (iVar3))
            {
                bVar2 = this.CEJDHGKAMBK;
                this.CEJDHGKAMBK = !bVar2;
                if ((bVar2) == (false))
                {
                    this.ClearSeletedChar();
                    this.SetSelectLeaderState();
                    this_01 = this.HAJCHLCHPKB;
                    bVar2 = true;
                }
                else
                {
                    this.SetNormalState();
                    this_01 = this.HAJCHLCHPKB;
                    bVar2 = false;
                }
                this_01.SetEffect(bVar2);
            }
        }
        return;
    }

    public void SetCharacterNumber()
    {
        int iVar1;
        List<CharacterObj> this_00;
        string LNENGBAHBKI;
        GameInfo this_01;
        GameObject BGPFPBHEKJL;
        UILabel this_02;
        StageStr GStack_130;
        int iStack_34;

        iStack_34 = 0;
        this_00 = this.GetArrangedChars_WithOutNexus();
        iStack_34 = this_00.Count;
        this_02 = this.EGIGBKBLNJF;
        LNENGBAHBKI = Inlined.FUN_024e61d4(iStack_34);
        this_02.text = LNENGBAHBKI;
        iVar1 = iStack_34;
        BGPFPBHEKJL = this.PDLFFHLFJDH;
        this_01 = GameInfo.Instance;
        GStack_130 = this_01.CurrentStage;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) == (GStack_130.mUser_character));
        return;
    }

    public void SetNormalState()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        List<CharacterObj> this_00;
        GameInfo this_01;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar6;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar7;
        int uVar8;
        StageStr GStack_158;

        this_00 = this.GetArrangedChars_WithOutNexus();
        iVar2 = this_00.Count;
        this_01 = GameInfo.Instance;
        GStack_158 = this_01.CurrentStage;
        uVar7 = 0;
        do
        {
            iVar3 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar3) <= (uVar7))
            {
                this.SetCharacterNumber();
                this.CheckAttackRange();
                if ((this.FKMGCHPHCGI) != (null))
                {
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                }
                this.SetChainSkillState(this.MHDLOBAJGLM, this.JMNKMOMEJIJ);
                return;
            }
            uVar8 = 0;
            while (true)
            {
                iVar3 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar3) <= (uVar8))
                {
                    break;
                }
                pUVar6 = this.MHDLOBAJGLM;
                x = pUVar6[uVar7, uVar8];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar6 = this.MHDLOBAJGLM;
                    pUVar6[uVar7, uVar8].SetState((iVar2) == (GStack_158.mUser_character) ? UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX : UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL);
                }
                uVar8 = (uVar8) + (1);
            }
            uVar7 = (uVar7) + (1);
        } while (true);
    }

    public void TurnOffRange()
    {
        int iVar1;
        GameObject[,] pGVar3;
        GameObject BGPFPBHEKJL;
        int uVar4;
        int uVar5;

        uVar4 = 0;
        do
        {
            iVar1 = this.GJGLNHFEMCC.GetLength(0);
            if ((iVar1) <= (uVar4))
            {
                return;
            }
            uVar5 = 0;
            while (true)
            {
                iVar1 = this.GJGLNHFEMCC.GetLength(1);
                if ((iVar1) <= (uVar5))
                {
                    break;
                }
                pGVar3 = this.GJGLNHFEMCC;
                BGPFPBHEKJL = pGVar3[uVar4, uVar5];
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                uVar5 = (uVar5) + (1);
            }
            uVar4 = (uVar4) + (1);
        } while (true);
    }

    public void TurnOnRange(int ALDBJDMLJFN, Vector2 POPOPJDMDDO, GameDefine.EDIRECTION NJCBOPDJKFA)
    {
        IEnumerator routine;
        Coroutine pCVar1;
        Vector2 POPOPJDMDDO_00;

        if ((this.CELHOLKNMOJ) != (null))
        {
            this.StopCoroutine(this.CELHOLKNMOJ);
        }
        POPOPJDMDDO_00 = POPOPJDMDDO;
        routine = this.StartTurnOnRange(ALDBJDMLJFN, POPOPJDMDDO_00, NJCBOPDJKFA);
        pCVar1 = this.StartCoroutine(routine);
        this.CELHOLKNMOJ = pCVar1;
        return;
    }

    public void UpdateArrangedLeader()
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar9;
        int uVar11;
        int uVar12;
        CharacterObj GStack_1e0;

        uVar11 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar11))
            {
                return;
            }
            uVar12 = 0;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar12))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                pUVar9 = pUVar8[uVar11, uVar12];
                bVar1 = pUVar9 != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    pUVar9 = pUVar8[uVar11, uVar12];
                    var auStack_120 = pUVar9._HJFDJPOFPHH_k__BackingField;
                    GStack_1e0 = this.mLeader0;
                    var auStack_2a0 = GStack_1e0;
                    var uVar6 = auStack_120.Equals(auStack_2a0);
                    if (!uVar6)
                    {
                        bVar1 = false;
                    }
                    else
                    {
                        auStack_120 = pUVar9._HJFDJPOFPHH_k__BackingField;
                        uVar6 = auStack_120.Equals(new CharacterObj());
                        if (uVar6)
                        {
                            bVar1 = false;
                        }
                        else
                        {
                            bVar1 = true;
                        }
                    }
                    pUVar9.SetLeader(bVar1);
                }
                uVar12 = (uVar12) + (1);
            }
            uVar11 = (uVar11) + (1);
        } while (true);
    }

    public void CheckAttackRange()
    {
        float fVar1;
        float fVar2;
        bool bVar3;
        int iVar4;
        TableManager this_00;
        GameInfo this_01;
        List<Vector2> pLVar5;
        List<UI_Ready_Arrangement_Slot_MyCharacter> this_02;
        List<CharacterPlacementTableStr> this_03;
        int uVar14;
        int uVar15;
        int iVar16;
        int iVar17;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar18;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar19;
        UI_Ready_Arrangement_Slot_Enemy[,] pUVar20;
        UI_Ready_Arrangement_Slot_Enemy this_04;
        PlacementTableStr GVar23;
        Vector2 VVar24;
        Vector2 VVar25;
        CharacterPlacementTableStr GStack_690;
        CharacterPlacementTableStr GStack_518;
        CharacterPlacementTableStr GStack_3a0;
        StageStr GStack_228;

        uVar14 = 0;
        while (true)
        {
            iVar4 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar4) <= (uVar14))
            {
                break;
            }
            uVar15 = 0;
            while (true)
            {
                iVar4 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar4) <= (uVar15))
                {
                    break;
                }
                pUVar18 = this.MHDLOBAJGLM;
                pUVar19 = pUVar18[uVar14, uVar15];
                bVar3 = pUVar19 != null;
                if (bVar3)
                {
                    pUVar18 = this.MHDLOBAJGLM;
                    pUVar18[uVar14, uVar15].SetInAttackRange(false);
                }
                uVar15 = (uVar15) + (1);
            }
            uVar14 = (uVar14) + (1);
        }
        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        var GStack_3a0_00 = this_01.CurrentStage;
        iVar4 = this.PNEMAOGMCHC;
        GStack_228 = GStack_3a0_00;
        GVar23 = this_00.GetPlacementTable(GStack_228, iVar4);
        this_03 = GVar23.mCharacterPlacementList;
        if ((this_03) != (null))
        {
            //Vector2.zero;
            iVar4 = this_03.Count;
            if ((0) < (iVar4))
            {
                iVar16 = 0;
                do
                {
                    GStack_3a0 = this_03[iVar16];
                    fVar2 = GStack_3a0.mStartPositionX;
                    GStack_518 = this_03[iVar16];
                    fVar1 = GStack_518.mStartPositionY;
                    GStack_690 = this_03[iVar16];
                    VVar24.y = fVar1;
                    VVar24.x = fVar2;
                    pLVar5 = this.GetAttackRanges(GStack_690.mCharacterTableID, VVar24, EDIRECTION.DIRECTION_DOWN);
                    iVar17 = 0;
                    while (true)
                    {
                        iVar4 = pLVar5.Count;
                        if ((iVar4) <= (iVar17))
                        {
                            break;
                        }
                        pUVar18 = this.MHDLOBAJGLM;
                        VVar24 = pLVar5[iVar17];
                        VVar25 = pLVar5[iVar17];
                        pUVar19 = pUVar18[(int)VVar24.x, (int)VVar25.y];
                        bVar3 = pUVar19 != null;
                        if (bVar3)
                        {
                            var auStack_130 = pUVar19._HJFDJPOFPHH_k__BackingField;
                            var uVar10 = auStack_130.Equals(new CharacterObj());
                            if (!uVar10)
                            {
                                pUVar19.SetInAttackRange(true);
                            }
                        }
                        iVar17 = (iVar17) + (1);
                    }
                    iVar16 = (iVar16) + (1);
                    iVar4 = this_03.Count;
                } while ((iVar16) < (iVar4));
            }
            uVar14 = 0;
            while (true)
            {
                iVar4 = this.JMNKMOMEJIJ.GetLength(0);
                if ((iVar4) <= (uVar14))
                {
                    break;
                }
                uVar15 = 0;
                while (true)
                {
                    iVar4 = this.JMNKMOMEJIJ.GetLength(1);
                    if ((iVar4) <= (uVar15))
                    {
                        break;
                    }
                    pUVar20 = this.JMNKMOMEJIJ;
                    pUVar20[uVar14, uVar15].SetInAttackRange(false);
                    uVar15 = (uVar15) + (1);
                }
                uVar14 = (uVar14) + (1);
            }
            this_02 = this.GetValidCharSlots();
            iVar16 = 0;
            while (true)
            {
                iVar4 = this_02.Count;
                if ((iVar4) <= (iVar16))
                {
                    break;
                }
                var pDVar6 = this_02[iVar16];
                iVar4 = pDVar6._HJFDJPOFPHH_k__BackingField.mID;
                pDVar6 = this_02[iVar16];
                pLVar5 = this.GetAttackRanges(iVar4, pDVar6._LDFJLLMAGKE_k__BackingField, EDIRECTION.DIRECTION_UP);
                iVar17 = 0;
                while (true)
                {
                    iVar4 = pLVar5.Count;
                    if ((iVar4) <= (iVar17))
                    {
                        break;
                    }
                    pUVar20 = this.JMNKMOMEJIJ;
                    VVar24 = pLVar5[iVar17];
                    VVar25 = pLVar5[iVar17];
                    this_04 = pUVar20[(int)VVar24.x, (int)VVar25.y];
                    var uVar10 = this_04.EnemyTable.Equals(new CharacterPlacementTableStr());
                    if (!uVar10)
                    {
                        this_04.SetInAttackRange(true);
                    }
                    iVar17 = (iVar17) + (1);
                }
                iVar16 = (iVar16) + (1);
            }
        }
        return;
    }

    public List<CharacterObj> GetArrangedChars_WithOutNexus()
    {
        bool bVar1;
        int iVar2;
        List<CharacterObj> this_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar10;
        int uVar11;
        CharacterObj GStack_120;

        this_00 = new();
        uVar10 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar10))
            {
                return this_00;
            }
            uVar11 = 0;
            var lVar12 = uVar10;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar11))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                x = pUVar8[lVar12, uVar11];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    var auStack_1e0 = pUVar8[lVar12, uVar11]._HJFDJPOFPHH_k__BackingField;
                    var uVar6 = auStack_1e0.Equals(new CharacterObj());
                    if (!uVar6)
                    {
                        pUVar8 = this.MHDLOBAJGLM;
                        if ((pUVar8[lVar12, uVar11]._HJFDJPOFPHH_k__BackingField.mChar_type) == (0))
                        {
                            pUVar8 = this.MHDLOBAJGLM;
                            var auStack_2a0 = pUVar8[lVar12, uVar11]._HJFDJPOFPHH_k__BackingField;
                            GStack_120 = auStack_2a0;
                            this_00.Add(GStack_120);
                        }
                    }
                }
                uVar11 = (uVar11) + (1);
            }
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public void SetSelectLeaderState()
    {
        bool bVar1;
        int iVar2;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar4;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar5;
        int uVar6;

        uVar5 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar5))
            {
                return;
            }
            uVar6 = 0;
            var lVar7 = uVar5;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar6))
                {
                    break;
                }
                pUVar4 = this.MHDLOBAJGLM;
                x = pUVar4[lVar7, uVar6];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar4 = this.MHDLOBAJGLM;
                    if ((pUVar4[lVar7, uVar6]._HJFDJPOFPHH_k__BackingField.mChar_type) == (0))
                    {
                        pUVar4 = this.MHDLOBAJGLM;
                        pUVar4[lVar7, uVar6].SetState(UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.WAIT_LEADER);
                    }
                }
                uVar6 = (uVar6) + (1);
            }
            uVar5 = (uVar5) + (1);
        } while (true);
    }

    public IEnumerator StartTurnOnRange(int ALDBJDMLJFN, Vector2 POPOPJDMDDO, EDIRECTION NJCBOPDJKFA)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;
        EDIRECTION eDirection = NJCBOPDJKFA;
        Vector2 v2Position = POPOPJDMDDO;
        int nID = ALDBJDMLJFN;

        int uVar1;
        int uVar2;
        int iVar3;
        List<Vector2> this_00;
        GameObject[,] pGVar5;
        UI_Ready_Deck_SettingPopup this_01;
        int index;
        GameObject BGPFPBHEKJL;
        Vector2 VVar10;

        while (true)
        {
            this_01 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_01.TurnOffRange();
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_01.TurnOffRange();
                this_00 = this_01.GetAttackRanges(nID, v2Position, eDirection);
                index = 0;
                while (true)
                {
                    iVar3 = this_00.Count;
                    if ((iVar3) <= (index))
                    {
                        HNDLHAEMIJF = this_01.PIKLMHLNAIN;
                        DKPPOLODFOJ = 1;
                        goto _continue;
                    }
                    pGVar5 = this_01.GJGLNHFEMCC;
                    if ((this_00) == (null))
                    {
                        break;
                    }
                    VVar10 = this_00[index];
                    uVar1 = Mathf.FloorToInt(VVar10.x);
                    VVar10 = this_00[index];
                    uVar2 = Mathf.FloorToInt(VVar10.y);
                    BGPFPBHEKJL = pGVar5[uVar1, uVar2];
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    index = (index) + (1);
                }
            }
            yield break;
        _continue:
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void ClickArrangedSlot(UI_Ready_Arrangement_Slot_MyCharacter.eSTATE DJGCFHHJPLL, CharacterObj EANLOPNHBIE, Vector2 POPOPJDMDDO)
    {
        bool bVar2;
        int iVar3;
        ECHAR_ATTACK_RANGE_TYPE EODEHPPLFGM;
        WorldBossManager pWVar4;
        WorldBossAttackManager pWVar5;
        UI_Ready_Arrangement_Slot_MyCharacter this_00;
        List<CharacterObj> pLVar10;
        TableManager pTVar11;
        UIManager pUVar13;
        UI_Ready_Overlap this_01;
        WorldBossManager this_02;
        CharacterObj pGVar15;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar20;
        CharacterObj GStack_eb0;
        CharacterObj GStack_df0;
        CharacterObj GStack_c70;
        CharacterObj GStack_bb0;
        CharacterObj GStack_af0;
        CharacterObj GStack_a30;
        CharacterObj GStack_970;
        CharacterObj GStack_8b0;
        CharacterObj GStack_7f0;
        CharacterObj GStack_730;
        CharacterObj GStack_670;
        CharacterObj GStack_5b0;
        CharacterObj GStack_4f0;
        CharacterObj GStack_430;
        CharacterObj GStack_370;
        CharacterObj GStack_2b0;
        CharacterObj GStack_1f0;
        CharacterObj GStack_130;
        bool uVar8;

        if ((EANLOPNHBIE.mChar_type) != (0))
        {
            return;
        }
        switch (DJGCFHHJPLL)
        {
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL:
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.NORMAL_MAX:
                pWVar5 = WorldBossAttackManager.Instance;
                bVar2 = pWVar5.IsWorldBossAttackChapter();
                pGVar15 = this.FNFGNLGLPEC;
                if (bVar2)
                {
                    GStack_1f0 = pGVar15;
                    pLVar10 = this.GetArrangedChars_WithOutNexus();
                    bVar2 = this.IsOverlap(GStack_1f0, pLVar10, false);
                    if (bVar2)
                    {
                        break;
                    }
                    pGVar15 = EANLOPNHBIE;
                    uVar8 = pGVar15.Equals(new CharacterObj());
                    if (uVar8)
                    {
                        this.ClearSeletedChar();
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    GStack_2b0 = EANLOPNHBIE;
                    pGVar15 = GStack_2b0;
                }
                else
                {
                    GStack_370 = pGVar15;
                    pLVar10 = this.GetArrangedChars_WithOutNexus();
                    bVar2 = this.IsOverlap(GStack_370, pLVar10, false);
                    if (bVar2)
                    {
                        break;
                    }
                    pWVar4 = WorldBossManager.Instance;
                    bVar2 = pWVar4.IsWorldBossChapter();
                    if (bVar2)
                    {
                        GStack_130 = new();
                        uVar8 = pGVar15.Equals(new CharacterObj());
                        if (!uVar8)
                        {
                            pWVar4 = WorldBossManager.Instance;
                            GStack_130 = pGVar15;
                            GStack_430 = GStack_130;
                            bVar2 = pWVar4.IsValidPos(GStack_430, POPOPJDMDDO);
                            if (!(bVar2))
                            {
                                pWVar4 = WorldBossManager.Instance;
                                this_02 = WorldBossManager.Instance;
                                EODEHPPLFGM = this_02.GetRangeType(POPOPJDMDDO);
                                pWVar4.ShowNonvalidPos(EODEHPPLFGM);
                                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                                return;
                            }
                        }
                    }
                    pGVar15 = EANLOPNHBIE;
                    uVar8 = pGVar15.Equals(new CharacterObj());
                    if (uVar8)
                    {
                        this.ClearSeletedChar();
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    GStack_4f0 = EANLOPNHBIE;
                    pGVar15 = GStack_4f0;
                }
                this.SetArrangementState(pGVar15);
                this.TurnOnRange(EANLOPNHBIE.mID, POPOPJDMDDO, EDIRECTION.DIRECTION_UP);
                this.HAJCHLCHPKB.SetEffect(true);
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.PLACE:
                pWVar5 = WorldBossAttackManager.Instance;
                bVar2 = pWVar5.IsWorldBossAttackChapter();
                pGVar15 = this.FNFGNLGLPEC;
                if (bVar2)
                {
                    GStack_5b0 = pGVar15;
                    pLVar10 = this.GetArrangedChars_WithOutNexus();
                    bVar2 = this.IsOverlap(GStack_5b0, pLVar10, false);
                    if (!(bVar2))
                    {
                        GStack_670 = pGVar15;
                        pGVar15 = GStack_670;
                        this.ArrangeCharacter(pGVar15, POPOPJDMDDO);
                        this.ClearSeletedChar();
                        SoundHelper.Play("se_ui_dungeon 02_install", 0.0f);
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                }
                else
                {
                    GStack_730 = pGVar15;
                    pLVar10 = this.GetArrangedChars_WithOutNexus();
                    bVar2 = this.IsOverlap(GStack_730, pLVar10, false);
                    if (!(bVar2))
                    {
                        GStack_130 = pGVar15;
                        pLVar10 = this.GetArrangedChars_WithOutNexus();
                        GStack_7f0 = GStack_130;
                        bVar2 = this.IsOverlapDirection(GStack_7f0, pLVar10);
                        if (bVar2)
                        {
                            pUVar13 = UIManager.Instance;
                            this_01 = pUVar13.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Overlap) as UI_Ready_Overlap;
                            this_01.Init(UI_Ready_Overlap.eMessageType.OVERLAP_DIRECTION, string.Empty);
                            this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                            return;
                        }
                        GStack_8b0 = pGVar15;
                        pGVar15 = GStack_8b0;
                        this.ArrangeCharacter(pGVar15, POPOPJDMDDO);
                        this.ClearSeletedChar();
                        SoundHelper.Play("se_ui_dungeon 02_install", 0.0f);
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                }
                break;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.CHANGE:
                pWVar5 = WorldBossAttackManager.Instance;
                bVar2 = pWVar5.IsWorldBossAttackChapter();
                pGVar15 = this.FNFGNLGLPEC;
                if (bVar2)
                {
                    GStack_970 = pGVar15;
                    pLVar10 = this.GetArrangedChars_WithOutNexus();
                    bVar2 = this.IsOverlap(GStack_970, pLVar10, false);
                    if (!(bVar2))
                    {
                        GStack_a30 = pGVar15;
                        pGVar15 = GStack_a30;
                        this.ArrangeCharacter(pGVar15, POPOPJDMDDO);
                        this.ClearSeletedChar();
                        SoundHelper.Play("se_ui_dungeon 02_install", 0.0f);
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                }
                else
                {
                    GStack_af0 = pGVar15;
                    pLVar10 = this.GetArrangedChars_WithOutNexus();
                    bVar2 = this.IsOverlap(GStack_af0, pLVar10, false);
                    if (!(bVar2))
                    {
                        pTVar11 = TableManager.Instance;
                        pUVar20 = this.MHDLOBAJGLM;
                        var GStack_130_00 = pTVar11.GetCharacterTable(pUVar20[(int)POPOPJDMDDO.x, (int)POPOPJDMDDO.y]._HJFDJPOFPHH_k__BackingField.mID);
                        pTVar11 = TableManager.Instance;
                        var GStack_eb0_00 = pTVar11.GetCharacterTable(this.FNFGNLGLPEC.mID);
                        if ((GStack_130_00.mAttackRangeTableID) != (GStack_eb0_00.mAttackRangeTableID))
                        {
                            GStack_130 = pGVar15;
                            pLVar10 = this.GetArrangedChars_WithOutNexus();
                            GStack_bb0 = GStack_130;
                            bVar2 = this.IsOverlapDirection(GStack_bb0, pLVar10);
                            if (bVar2)
                            {
                                pUVar13 = UIManager.Instance;
                                this_01 = pUVar13.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Overlap) as UI_Ready_Overlap;
                                this_01.Init(UI_Ready_Overlap.eMessageType.OVERLAP_DIRECTION, string.Empty);
                                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                                return;
                            }
                        }
                        GStack_c70 = pGVar15;
                        pGVar15 = GStack_c70;
                        this.ArrangeCharacter(pGVar15, POPOPJDMDDO);
                        this.ClearSeletedChar();
                        SoundHelper.Play("se_ui_dungeon 02_install", 0.0f);
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                }
                break;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.SELECTED:
                var auStack_d30 = EANLOPNHBIE;
                GStack_130 = auStack_d30;
                this_00 = this.GetArrangedSlot(GStack_130);
                GStack_130 = new();
                GStack_df0 = GStack_130;
                this_00.SetCharacter(GStack_df0);
                this.ClearSeletedChar();
                pLVar10 = this.GetArrangedChars_WithOutNexus();
                iVar3 = pLVar10.Count;
                if ((0) < (iVar3))
                {
                    GStack_130 = this.mLeader0;
                    GStack_eb0 = GStack_130;
                    uVar8 = EANLOPNHBIE.Equals(GStack_eb0);
                    if (!uVar8)
                    {
                        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                        return;
                    }
                    pLVar10 = this.GetArrangedChars_WithOutNexus();
                    pLVar10 = this.GetSortedCharObjs(pLVar10);
                    GStack_eb0 = pLVar10[0];
                    var auStack_f70 = GStack_eb0;
                    GStack_130 = auStack_f70;
                    this.SetLeader(GStack_130);
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
                this.SetLeader(new());
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
            case UI_Ready_Arrangement_Slot_MyCharacter.eSTATE.WAIT_LEADER:
                uVar8 = EANLOPNHBIE.Equals(new CharacterObj());
                if (uVar8)
                {
                    this.ClearSeletedChar();
                    this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                    return;
                }
                var auStack_1030 = EANLOPNHBIE;
                GStack_130 = auStack_1030;
                this.SetLeader(GStack_130);
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
            default:
                this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
                return;
        }
        this.ShowOverlapPopup();
        this.OKANNJAGFLH.UpdateSlotDatas(this.FKMGCHPHCGI.Length);
        return;
    }

    public void ArrangeCharacter(CharacterObj AOAMHCAMHJI, Vector2 POPOPJDMDDO)
    {
        bool bVar1;
        UI_Ready_Arrangement_Slot_MyCharacter this_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar9;
        UI_Ready_Arrangement_Slot_MyCharacter this_01;
        CharacterObj GStack_5a0;
        CharacterObj GStack_360;
        CharacterObj GStack_120;

        var auStack_2a0 = AOAMHCAMHJI;
        GStack_120 = auStack_2a0;
        this_00 = this.GetArrangedSlot(GStack_120);
        pUVar9 = this.MHDLOBAJGLM;
        this_01 = pUVar9[(int)POPOPJDMDDO.x, (int)POPOPJDMDDO.y];
        bVar1 = this_00 != null;
        if (bVar1)
        {
            GStack_120 = this_01._HJFDJPOFPHH_k__BackingField;
            GStack_360 = GStack_120;
            this_00.SetCharacter(GStack_360);
        }
        else
        {
            var auStack_1e0_00 = this_01._HJFDJPOFPHH_k__BackingField;
            GStack_120 = this.mLeader0;
            var auStack_420 = GStack_120;
            var uVar5_00 = auStack_1e0_00.Equals(auStack_420);
            if (uVar5_00)
            {
                var auStack_4e0 = AOAMHCAMHJI;
                GStack_120 = auStack_4e0;
                this.SetLeader(GStack_120);
            }
        }
        GStack_5a0 = AOAMHCAMHJI;
        this_01.SetCharacter(GStack_5a0);
        GStack_120 = this.mLeader0;
        var auStack_1e0 = GStack_120;
        var uVar5 = auStack_1e0.Equals(new CharacterObj());
        if (uVar5)
        {
            var auStack_660 = AOAMHCAMHJI;
            GStack_120 = auStack_660;
            this.SetLeader(GStack_120);
        }
        this.UpdateArrangedLeader();
        this.CheckAttackRange();
        return;
    }

    public List<Vector2> GetAttackRanges(int ALDBJDMLJFN, Vector2 POPOPJDMDDO, GameDefine.EDIRECTION NJCBOPDJKFA)
    {
        int LILCPCEJMAP;
        TableManager this_00;
        GameInfo this_01;
        List<Vector2> pLVar1;
        Vector2 VStack_270;
        StageStr GStack_268;
        RoundTableStr GStack_170;
        StageStr GStack_148;

        this_00 = TableManager.Instance;
        this_01 = GameInfo.Instance;
        GStack_148 = this_01.CurrentStage;
        LILCPCEJMAP = this.PNEMAOGMCHC;
        GStack_268 = GStack_148;
        GStack_170 = this_00.GetRoundTable(GStack_268, LILCPCEJMAP);
        VStack_270 = new(POPOPJDMDDO.x, POPOPJDMDDO.y);
        pLVar1 = this.GetEnemyPos(NJCBOPDJKFA);
        pLVar1 = UIUtilityClass.CalculateMoveRange(ALDBJDMLJFN, VStack_270, NJCBOPDJKFA, GStack_170.mMapTableID, pLVar1);
        return pLVar1;
    }

    public List<UI_Ready_Arrangement_Slot_MyCharacter> GetValidCharSlots()
    {
        bool bVar1;
        int iVar2;
        List<UI_Ready_Arrangement_Slot_MyCharacter> this_00;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar8;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar10;
        int uVar11;

        this_00 = new();
        uVar10 = 0;
        do
        {
            iVar2 = this.MHDLOBAJGLM.GetLength(0);
            if ((iVar2) <= (uVar10))
            {
                return this_00;
            }
            uVar11 = 0;
            var lVar12 = uVar10;
            while (true)
            {
                iVar2 = this.MHDLOBAJGLM.GetLength(1);
                if ((iVar2) <= (uVar11))
                {
                    break;
                }
                pUVar8 = this.MHDLOBAJGLM;
                x = pUVar8[lVar12, uVar11];
                bVar1 = x != null;
                if (bVar1)
                {
                    pUVar8 = this.MHDLOBAJGLM;
                    var auStack_120 = pUVar8[lVar12, uVar11]._HJFDJPOFPHH_k__BackingField;
                    var uVar6 = auStack_120.Equals(new CharacterObj());
                    if (!uVar6)
                    {
                        pUVar8 = this.MHDLOBAJGLM;
                        this_00.Add(pUVar8[lVar12, uVar11]);
                    }
                }
                uVar11 = (uVar11) + (1);
            }
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public List<Vector2> GetEnemyPos(GameDefine.EDIRECTION NJCBOPDJKFA)
    {
        float fVar1;
        bool bVar2;
        int iVar3;
        List<Vector2> this_00;
        TableManager this_01;
        GameInfo this_02;
        List<CharacterPlacementTableStr> this_03;
        int index;
        UI_Ready_Arrangement_Slot_MyCharacter[,] pUVar9;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar11;
        int uVar12;
        PlacementTableStr GVar14;
        Vector2 item;
        CharacterPlacementTableStr GStack_518;
        CharacterPlacementTableStr GStack_3a0;
        StageStr GStack_228;

        this_00 = new();
        if ((NJCBOPDJKFA) == (EDIRECTION.DIRECTION_UP))
        {
            this_01 = TableManager.Instance;
            this_02 = GameInfo.Instance;
            var GStack_3a0_00 = this_02.CurrentStage;
            iVar3 = this.PNEMAOGMCHC;
            GStack_228 = GStack_3a0_00;
            GVar14 = this_01.GetPlacementTable(GStack_228, iVar3);
            this_03 = GVar14.mCharacterPlacementList;
            //Vector2.zero;
            index = 0;
            while (true)
            {
                iVar3 = this_03.Count;
                if ((iVar3) <= (index))
                {
                    break;
                }
                GStack_3a0 = this_03[index];
                fVar1 = GStack_3a0.mStartPositionX;
                GStack_518 = this_03[index];
                item.y = GStack_518.mStartPositionY;
                item.x = fVar1;
                this_00.Add(item);
                index = (index) + (1);
            }
        }
        else
        {
            uVar11 = 0;
            while (true)
            {
                iVar3 = this.MHDLOBAJGLM.GetLength(0);
                if ((iVar3) <= (uVar11))
                {
                    break;
                }
                uVar12 = 0;
                var lVar13 = uVar11;
                while (true)
                {
                    iVar3 = this.MHDLOBAJGLM.GetLength(1);
                    if ((iVar3) <= (uVar12))
                    {
                        break;
                    }
                    pUVar9 = this.MHDLOBAJGLM;
                    x = pUVar9[lVar13, uVar12];
                    bVar2 = x != null;
                    if (bVar2)
                    {
                        pUVar9 = this.MHDLOBAJGLM;
                        var auStack_130 = pUVar9[lVar13, uVar12]._HJFDJPOFPHH_k__BackingField;
                        var uVar7 = auStack_130.Equals(new CharacterObj());
                        if (!uVar7)
                        {
                            pUVar9 = this.MHDLOBAJGLM;
                            this_00.Add(pUVar9[lVar13, uVar12]._LDFJLLMAGKE_k__BackingField);
                        }
                    }
                    uVar12 = (uVar12) + (1);
                }
                uVar11 = (uVar11) + (1);
            }
        }
        return this_00;
    }
}