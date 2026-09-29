using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Lobby_Character : BaseSubUI
{
    private GameDefine.CharacterObj[] FKMGCHPHCGI;
    private UI_UPGridReuse OKANNJAGFLH;
    private List<ViewPawn> GIGPELOBEEF;
    private Transform[] AJFKKECBIFJ;
    private UIButton[] KNFNMJPEEAH;
    private GameObject[] DJIODPOMHAC;
    private bool MACDNGPDFME;

    public override void Awake()
    {
        int iVar2;
        int iVar3;
        Transform pTVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        UIButton pUVar8;
        UserInfo this_00;
        CharacterObj[] pGVar10;
        UIButton pUVar11;
        GameObject pGVar15;
        UIManager pUVar16;
        List<EventDelegate> pLVar17;
        UIButton[] pUVar18;
        Transform[] pTVar20;
        GameObject[] pGVar21;
        float fVar22;
        float fVar23;
        Rect RVar25;
        Rect RStack_a0;

        base.Awake();
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Title/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("lobby_0015");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_List/Bar/Label_title");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("lobby_0001");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Close");
        pUVar8 = pTVar4.GetComponent<UIButton>();
        pLVar17 = pUVar8.onClick;
        EventDelegate.Set(pLVar17, this.ClickClose);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Ok");
        pUVar8 = pTVar4.GetComponent<UIButton>();
        pLVar17 = pUVar8.onClick;
        EventDelegate.Set(pLVar17, this.ClickOk);
        pTVar4 = pUVar8.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("guardianmanage_0112");
        pUVar5.text = pSVar7;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Btn_Auto");
        pUVar8 = pTVar4.GetComponent<UIButton>();
        pLVar17 = pUVar8.onClick;
        EventDelegate.Set(pLVar17, this.ClickAuto);
        pTVar4 = pUVar8.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("lobby_0016");
        pUVar5.text = pSVar7;
        this_00 = UserInfo.Instance;
        pGVar10 = this_00.GetCharObjs();
        this.FKMGCHPHCGI = pGVar10;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_List/Scroll View/Grid");
        var pUVar8_00 = pTVar4.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar8_00;
        pUVar8_00.InitSlots<UI_CharSlot>(this.InitSlot);
        pUVar18 = this.KNFNMJPEEAH;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Character_Touch/Btn_Character0");
        pUVar11 = pTVar4.GetComponent<UIButton>();
        pUVar18[0] = pUVar11;
        pUVar18 = this.KNFNMJPEEAH;
        pLVar17 = pUVar18[0].onClick;
        EventDelegate.Set(pLVar17, () =>
        {
            this.DeletePawn(0);
            return;
        });
        pUVar18 = this.KNFNMJPEEAH;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Character_Touch/Btn_Character1");
        pUVar11 = pTVar4.GetComponent<UIButton>();
        pUVar18[1] = pUVar11;
        pUVar18 = this.KNFNMJPEEAH;
        pLVar17 = pUVar18[1].onClick;
        EventDelegate.Set(pLVar17, () =>
        {
            int iVar1;

            iVar1 = this.GIGPELOBEEF.Count;
            this.DeletePawn((iVar1) != (1) ? 1 : 0);
            return;
        });
        pUVar18 = this.KNFNMJPEEAH;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Character_Touch/Btn_Character2");
        pUVar11 = pTVar4.GetComponent<UIButton>();
        pUVar18[2] = pUVar11;
        pUVar18 = this.KNFNMJPEEAH;
        pLVar17 = pUVar18[2].onClick;
        EventDelegate.Set(pLVar17, () =>
        {
            this.DeletePawn(2);
            return;
        });
        pUVar18 = this.KNFNMJPEEAH;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Character_Touch/Btn_Character3");
        pUVar11 = pTVar4.GetComponent<UIButton>();
        pUVar18[3] = pUVar11;
        pUVar18 = this.KNFNMJPEEAH;
        pLVar17 = pUVar18[3].onClick;
        EventDelegate.Set(pLVar17, () =>
        {
            this.DeletePawn(0);
            return;
        });
        pUVar18 = this.KNFNMJPEEAH;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Character_Touch/Btn_Character4");
        pUVar11 = pTVar4.GetComponent<UIButton>();
        pUVar18[4] = pUVar11;
        pUVar18 = this.KNFNMJPEEAH;
        if ((pUVar18) != (null))
        {
            pLVar17 = pUVar18[4].onClick;
            EventDelegate.Set(pLVar17, () =>
            {
                this.DeletePawn(1);
                return;
            });
            var uVar19 = 0;
            var uVar1 = 0;
            do
            {
                pTVar20 = this.AJFKKECBIFJ;
                pTVar4 = this.transform;
                pSVar7 = UtilityClass.StrFormat("3DChar/Position{0}", uVar19);
                pTVar4 = pTVar4.Find(pSVar7);
                uVar1 = (uVar19) + (1);
                pTVar20[uVar19] = pTVar4;
                uVar19 = uVar1;
            } while ((uVar1) != (5));
            uVar19 = 0;
            do
            {
                pGVar21 = this.DJIODPOMHAC;
                pTVar4 = this.transform;
                uVar1 = (uVar19) + (1);
                pSVar7 = UtilityClass.StrFormat("Group_LocationMark/Group_{0}", uVar1);
                pTVar4 = pTVar4.Find(pSVar7);
                pGVar15 = pTVar4.gameObject;
                pGVar21[uVar19] = pGVar15;
                uVar19 = uVar1;
            } while ((uVar1) != (3));
            this.InitPawns();
            this.InitSort();
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("3DChar/Camera");
            var pUVar8_01 = pTVar4.GetComponent<Camera>();
            pUVar16 = UIManager.Instance;
            RVar25 = pUVar16.mViewportRect;
            pUVar8_01.rect = RVar25;
            iVar2 = Screen.height;
            iVar3 = Screen.width;
            pUVar16 = UIManager.Instance;
            if ((pUVar16) != (null))
            {
                RVar25 = pUVar16.mViewportRect;
                var uStack_90 = RVar25;
                fVar22 = Inlined.FUN_02667870(uStack_90);
                fVar22 = ((iVar2) / ((float)iVar3)) * ((0.466875f) * (fVar22));
                pUVar16 = UIManager.Instance;
                RVar25 = pUVar16.mViewportRect;
                uStack_90 = RVar25;
                fVar23 = Inlined.FUN_02667870(uStack_90);
                RStack_a0 = new();
                Inlined.FUN_026676e8(((1.0f) - (fVar22)) * (0.5f), ((1.0f) - ((fVar23) * (0.69f))) * (0.5f), fVar22, (fVar23) * (0.69f), ref RStack_a0);
                if ((pUVar8_01) != (null))
                {
                    RVar25 = RStack_a0;
                    pUVar8_01.rect = RVar25;
                    return;
                }
            }
        }
    }

    public void Update()
    {
        int iVar1;
        UI_CharSlot this_00;
        Pawn this_01;
        GameObject[] pGVar3;
        GameObject pGVar4;
        int PEPJMDGPPAM;
        int uVar6;
        CharacterObj GStack_120;

        var uVar5 = 0;
        do
        {
            pGVar3 = this.DJIODPOMHAC;
            pGVar4 = pGVar3[uVar5];
            UtilityClass.SetActiveSafe(pGVar4, false);
            uVar5 = (uVar5) + (1);
        } while ((uVar5) != (3));
        iVar1 = this.GIGPELOBEEF.Count;
        if ((0) < (iVar1))
        {
            iVar1 = this.GIGPELOBEEF.Count;
            if ((iVar1) < (4))
            {
                pGVar3 = this.DJIODPOMHAC;
                iVar1 = this.GIGPELOBEEF.Count;
                pGVar4 = pGVar3[(iVar1) - 1];
                UtilityClass.SetActiveSafe(pGVar4, true);
            }
        }
        uVar6 = 0;
        do
        {
            pGVar3 = this.OKANNJAGFLH.Slots;
            if ((pGVar3.Length) <= (uVar6))
            {
                return;
            }
            pGVar3 = this.OKANNJAGFLH.Slots;
            this_00 = pGVar3[uVar6].GetComponent<UI_CharSlot>();
            this_00.SetSelectingNumber(false, 1);
            this_00.SetSelectingNumber(false, 2);
            this_00.SetSelectingNumber(false, 3);
            PEPJMDGPPAM = 1;
            while (true)
            {
                iVar1 = this.GIGPELOBEEF.Count;
                if ((iVar1) <= ((PEPJMDGPPAM) + (-(1))))
                {
                    goto LAB_01a33ac4;
                }
                this_01 = this.GIGPELOBEEF[(PEPJMDGPPAM) + (-(1))];
                iVar1 = this_01.GetUID();
                GStack_120 = this_00.mCharObj;
                if ((iVar1) == (GStack_120.mUID))
                {
                    break;
                }
                PEPJMDGPPAM = (PEPJMDGPPAM) + (1);
            }
            this_00.SetSelectingNumber(true, PEPJMDGPPAM);
        LAB_01a33ac4:
            uVar6 = (uVar6) + (1);
        } while (true);
    }

    public UI_Lobby_Character()
    {
        List<ViewPawn> this_00;
        Transform[] pTVar1;
        UIButton[] pUVar2;
        GameObject[] pGVar3;

        this_00 = new();
        this.GIGPELOBEEF = this_00;
        pTVar1 = new Transform[5];
        this.AJFKKECBIFJ = pTVar1;
        pUVar2 = new UIButton[5];
        this.KNFNMJPEEAH = pUVar2;
        pGVar3 = new GameObject[3];
        this.DJIODPOMHAC = pGVar3;
        return;
    }

    public void ClickAuto()
    {
        int iVar1;
        UserInfo this_00;
        CharacterObj[] collection;
        List<CharacterObj> this_01;
        int index;
        CharacterObj GStack_100;

        if ((this.MACDNGPDFME) == (false))
        {
            this.ClearPawn();
            this_00 = UserInfo.Instance;
            collection = this_00.GetCharObjs();
            this_01 = new(collection);
            this_01.Sort((CharacterObj LDJAPMDAOBE, CharacterObj CJNDLCGGEPE) =>
            {
                ObscuredInt value;
                ECHARACTER_STAT_TYPE GVar1;
                int iVar2;
                int iVar3;
                int iVar4;
                int iVar5;
                int iVar6;
                int iVar7;
                UserInfo pUVar8;
                List<EquipmentObj> pLVar9;

                iVar4 = LDJAPMDAOBE.mID;
                iVar5 = LDJAPMDAOBE.mLevel;
                iVar6 = LDJAPMDAOBE.mEnchant_level;
                pUVar8 = UserInfo.Instance;
                pLVar9 = pUVar8.GetInstalledEquips(LDJAPMDAOBE.mUID);
                pUVar8 = UserInfo.Instance;
                var auStack_128 = LDJAPMDAOBE;
                var GStack_1e8 = auStack_128;
                GVar1 = pUVar8.GetCollectionEffectStat(GStack_1e8);
                iVar2 = LDJAPMDAOBE.mDirectionList.Count;
                var auStack_210 = Inlined.FUN_01a25344(LDJAPMDAOBE);
                iVar3 = LDJAPMDAOBE.mUltimate_transcendence_level;
                var auStack_2e0 = auStack_210;
                var auStack_2b0 = UtilityClass.GetStat_Total(iVar4, iVar5, iVar6, pLVar9, GVar1, iVar2, auStack_2e0, iVar3);
                iVar4 = CJNDLCGGEPE.mID;
                iVar5 = CJNDLCGGEPE.mLevel;
                iVar6 = CJNDLCGGEPE.mEnchant_level;
                pUVar8 = UserInfo.Instance;
                pLVar9 = pUVar8.GetInstalledEquips(CJNDLCGGEPE.mUID);
                pUVar8 = UserInfo.Instance;
                var auStack_3a0 = CJNDLCGGEPE;
                var GStack_460 = auStack_3a0;
                GVar1 = pUVar8.GetCollectionEffectStat(GStack_460);
                iVar3 = CJNDLCGGEPE.mDirectionList.Count;
                var auStack_488 = Inlined.FUN_01a25344(CJNDLCGGEPE);
                var auStack_550 = auStack_488;
                var GStack_528 = UtilityClass.GetStat_Total(iVar4, iVar5, iVar6, pLVar9, GVar1, iVar3, auStack_550, CJNDLCGGEPE.mUltimate_transcendence_level);
                iVar4 = auStack_2b0.mHPValue;
                iVar5 = auStack_2b0.mAttackValue;
                iVar6 = auStack_2b0.mDefenseValue;
                iVar3 = GStack_528.mHPValue;
                iVar2 = GStack_528.mAttackValue;
                iVar7 = GStack_528.mDefenseValue;
                var iStack_64 = (iVar2) + ((iVar3) + (iVar7));
                iVar4 = Inlined.FUN_024e6118(iStack_64, (iVar5) + ((iVar4) + (iVar6)));
                return iVar4;
            });
            index = 0;
            do
            {
                iVar1 = this_01.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                GStack_100 = this_01[index];
                this.AddPawn(GStack_100.mUID);
                index = (index) + (1);
            } while ((index) != (3));
            this.MACDNGPDFME = true;
        }
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this.ClearPawn();
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Lobby_Character);
        return;
    }

    public void ClickOk()
    {
        int iVar1;
        List<int> this_00;
        Pawn this_01;
        NetworkManager this_02;
        HttpData_SetLobbyChar BMNGCPCMGPJ;
        TableManager this_04;
        string NIALLLEJJJA;
        CommonMessageBox this_05;
        int index;

        iVar1 = this.GIGPELOBEEF.Count;
        if ((0) < (iVar1))
        {
            this_00 = new();
            index = 0;
            while (true)
            {
                iVar1 = this.GIGPELOBEEF.Count;
                if ((iVar1) <= (index))
                {
                    this_02 = NetworkManager.Instance;
                    BMNGCPCMGPJ = new(this_00);
                    this_02.SendPacket<HttpData_SetLobbyChar>(BMNGCPCMGPJ, this.ReceiveSetLobbyChar, true);
                    return;
                }
                this_01 = this.GIGPELOBEEF[index];
                if ((this_01) == (null))
                {
                    break;
                }
                iVar1 = this_01.GetUID();
                this_00.Add(iVar1);
                index = (index) + (1);
            }
        }
        this_04 = TableManager.Instance;
        NIALLLEJJJA = this_04.GetDescription("rankgame_def00");
        this_05 = CommonMessageBox.Instance;
        this_05.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        return;
    }

    public void InitPawns()
    {
        bool bVar1;
        int BPEEGAMCDDK;
        UserInfo pUVar2;
        int PKDMEJBCGEI;

        this.ClearPawn();
        PKDMEJBCGEI = 1;
        do
        {
            pUVar2 = UserInfo.Instance;
            BPEEGAMCDDK = pUVar2.GetLobbyCharNumGID(PKDMEJBCGEI);
            if ((BPEEGAMCDDK) != (0))
            {
                pUVar2 = UserInfo.Instance;
                bVar1 = pUVar2.HasChar(BPEEGAMCDDK);
                if (bVar1)
                {
                    this.AddPawn(BPEEGAMCDDK);
                }
            }
            PKDMEJBCGEI = (PKDMEJBCGEI) + (1);
            if ((PKDMEJBCGEI) == (4))
            {
                return;
            }
        } while (true);
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        UI_CharSlot this_00;
        CharacterObj[] pGVar2;
        CharacterObj GStack_1c0;

        this_00 = KPABBBGBLAP.GetComponent<UI_CharSlot>();
        pGVar2 = this.FKMGCHPHCGI;
        var auStack_100 = pGVar2[FGNBLEPEEJI];
        GStack_1c0 = auStack_100;
        this_00.SetData(GStack_1c0, this.ClickChar, this.PressChar);
        return;
    }

    public void InitSort()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UI_CommonSort_Character this_00;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_List/Button_Sort@Old01");
        pGVar2 = pTVar1.gameObject;
        pGVar2.SetActive(false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_List/Button_Sort");
        pGVar2 = pTVar1.gameObject;
        this_00 = pGVar2.AddComponent<UI_CommonSort_Character>();
        if ((this_00) != (null))
        {
            this_00.Init(this.RefreshChars, ECHARACTER_MATERIAL_TYPE.NONE, string.Empty);
            pGVar2 = this_00.gameObject;
            pGVar2.SetActive(true);
            return;
        }
    }

    public void AddPawn(int FCPIJADDPDE)
    {
        int iVar1;
        UserInfo this_00;
        TableManager this_01;
        UPResourceManager this_02;
        GameObject this_03;
        ViewPawn this_04;
        Transform this_05;
        Vector3 VVar2;
        CharacterTableStr GStack_350;
        CharacterObj GStack_298;
        CharacterTableStr GStack_1d8;
        CharacterObj GStack_120;

        iVar1 = this.GIGPELOBEEF.Count;
        if ((iVar1) < (3))
        {
            this_00 = UserInfo.Instance;
            GStack_298 = this_00.GetCharObj(FCPIJADDPDE);
            GStack_120 = GStack_298;
            this_01 = TableManager.Instance;
            GStack_350 = this_01.GetCharacterTable(GStack_120.mID);
            GStack_1d8 = GStack_350;
            var auStack_378 = Inlined.FUN_01a25344(GStack_120);
            var auStack_430 = auStack_378;
            CharRscTableStr auStack_400 = new();
            Inlined.FUN_01a25648(ref auStack_400, GStack_1d8, auStack_430);
            this_02 = UPResourceManager.Instance;
            this_03 = this_02.LoadResource<GameObject>(auStack_400.mPrefabNameStr, null, -(1), null, UPSoundManager.Type.None);
            this_04 = this_03.AddComponent<ViewPawn>();
            this_04.DisableCanUseCloth();
            this_04.SetUID(FCPIJADDPDE);
            this_04.SetCharacterTable(GStack_120.mID, false);
            this_05 = this_04.transform;
            VVar2 = this_05.localScale;
            VVar2 = VVar2 * 0.6f;
            this_05.localScale = VVar2;
            this_04.StartAnimation_Stand();
            this.GIGPELOBEEF.Add(this_04);
            this.RefreshPawns();
        }
        return;
    }

    public void ClearPawn()
    {
        int iVar1;
        ViewPawn this_00;
        GameObject obj;
        int index;
        List<ViewPawn> this_01;

        this.StopAllCoroutines();
        index = 0;
        while (true)
        {
            iVar1 = this.GIGPELOBEEF.Count;
            this_01 = this.GIGPELOBEEF;
            if ((iVar1) <= (index))
            {
                this_01.Clear();
                return;
            }
            this_00 = this_01[index];
            if ((this_00) == (null))
            {
                break;
            }
            obj = this_00.gameObject;
            DestroyImmediate(obj);
            index = (index) + (1);
        }
    }

    public void ClickChar(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        Pawn this_00;
        int index;

        index = 0;
        while (true)
        {
            iVar1 = this.GIGPELOBEEF.Count;
            if ((iVar1) <= (index))
            {
                this.AddPawn(EANLOPNHBIE.mUID);
                return;
            }
            this_00 = this.GIGPELOBEEF[index];
            if ((this_00) == (null))
            {
                break;
            }
            iVar1 = this_00.GetUID();
            if ((iVar1) == (EANLOPNHBIE.mUID))
            {
                this.DeletePawn(index);
                return;
            }
            index = (index) + (1);
        }
    }

    public void DeletePawn(int FGNBLEPEEJI)
    {
        int iVar1;
        ViewPawn this_00;
        GameObject obj;

        iVar1 = this.GIGPELOBEEF.Count;
        if ((iVar1) <= (FGNBLEPEEJI))
        {
            return;
        }
        this_00 = this.GIGPELOBEEF[FGNBLEPEEJI];
        obj = this_00.gameObject;
        DestroyImmediate(obj);
        this.GIGPELOBEEF.RemoveAt(FGNBLEPEEJI);
        this.RefreshPawns();
        return;
    }

    public void PressChar(CharacterObj EANLOPNHBIE)
    {
        return;
    }

    public void RefreshChars(GameDefine.ESORT_ORDER LGEMNOIOBAB, GameDefine.ESORT_DIRECTION NJCBOPDJKFA)
    {
        UserInfo this_00;
        CharacterObj[] pGVar1;

        this_00 = UserInfo.Instance;
        pGVar1 = this_00.GetSortedChars(LGEMNOIOBAB, NJCBOPDJKFA, true, false, null, ELEGEND_CHAR_TYPE.NORMAL);
        this.FKMGCHPHCGI = pGVar1;
        if ((this.OKANNJAGFLH) != (null))
        {
            this.OKANNJAGFLH.UpdateSlotDatas(pGVar1.Length);
            return;
        }
    }

    public void ReceiveSetLobbyChar(Dictionary<string, object> GDCDAPAAKAG)
    {
        bool bVar2;
        int iVar3;
        UserInfo pUVar4;
        List<object> this_00;
        object value;
        Pawn this_01;
        UIManager pUVar5;
        UI_Lobby this_02;
        int index;

        bVar2 = GDCDAPAAKAG.ContainsKey("lobby_char_uid_list");
        if (!(bVar2))
        {
            LogClass.DebugLogWarning("ë¡?ë¹? ìº?ë¦­í?° ë°°ì¹? ì??ë£? í?¨í?·ì?? ëª»ë°?ì??", null);
            return;
        }
        pUVar4 = UserInfo.Instance;
        pUVar4.ClearLobbyCharNumGID();
        this_00 = GDCDAPAAKAG["lobby_char_uid_list"] as List<object>;
        index = 0;
        while (true)
        {
            while (true)
            {
                iVar3 = this_00.Count;
                if ((iVar3) <= (index))
                {
                    pUVar5 = UIManager.Instance;
                    this_02 = pUVar5.GetCurrentMainUI() as UI_Lobby;
                    this_02.RefreshPawns();
                    this.ClearPawn();
                    pUVar5 = UIManager.Instance;
                    if ((pUVar5) != (null))
                    {
                        pUVar5.DeleteSubUI(UIManager.eSUB_UI.UI_Lobby_Character);
                        return;
                    }
                }
                value = this_00[index];
                iVar3 = Convert.ToInt32(value);
                if ((0) < (iVar3))
                {
                    break;
                }
                index = (index) + (1);
            }
            pUVar4 = UserInfo.Instance;
            this_01 = this.GIGPELOBEEF[index];
            iVar3 = this_01.GetUID();
            if ((pUVar4) == (null))
            {
                break;
            }
            index = (index) + (1);
            pUVar4.SetLobbyCharNum(iVar3, index);
        }
    }

    public void RefreshPawns()
    {
        int index;
        int iVar1;
        GameObject pGVar3;
        ViewPawn pDVar4;
        Transform pTVar5;
        UIButton[] pUVar6;
        Transform[] pTVar7;
        Transform pTVar8;
        int uVar9;
        long lVar10;
        Quaternion QVar11;
        Vector3 VVar12;

        this.MACDNGPDFME = false;
        iVar1 = this.GIGPELOBEEF.Count;
        if ((iVar1) != (1))
        {
            iVar1 = this.GIGPELOBEEF.Count;
            lVar10 = 4;
            if ((iVar1) == (2))
            {
                do
                {
                    pUVar6 = this.KNFNMJPEEAH;
                    pGVar3 = pUVar6[(lVar10) + (-(4))].gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, false);
                    pTVar7 = this.AJFKKECBIFJ;
                    pGVar3 = pTVar7[(lVar10) + (-(4))].gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, false);
                    lVar10 = (lVar10) + (1);
                } while ((lVar10) != (7));
                do
                {
                    pUVar6 = this.KNFNMJPEEAH;
                    pGVar3 = pUVar6[(lVar10) + (-(4))].gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pTVar7 = this.AJFKKECBIFJ;
                    pGVar3 = pTVar7[(lVar10) + (-(4))].gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    lVar10 = (lVar10) + (1);
                } while ((lVar10) != (9));
                uVar9 = 3;
                while (true)
                {
                    iVar1 = this.GIGPELOBEEF.Count;
                    if ((iVar1) <= ((uVar9) - (3)))
                    {
                        break;
                    }
                    pTVar7 = this.AJFKKECBIFJ;
                    pTVar8 = pTVar7[uVar9];
                    index = (uVar9) - (3);
                    pDVar4 = this.GIGPELOBEEF[index];
                    pTVar5 = pDVar4.transform;
                    pTVar5.parent = pTVar8;
                    pDVar4 = this.GIGPELOBEEF[index];
                    pTVar8 = pDVar4.transform;
                    VVar12 = Vector3.zero;
                    pTVar8.localPosition = VVar12;
                    pDVar4 = this.GIGPELOBEEF[index];
                    pTVar8 = pDVar4.transform;
                    VVar12 = Vector3.zero;
                    QVar11 = Quaternion.Euler(VVar12);
                    pTVar8.localRotation = QVar11;
                    uVar9 = (uVar9) + (1);
                }
            }
            else
            {
                do
                {
                    pUVar6 = this.KNFNMJPEEAH;
                    pGVar3 = pUVar6[(lVar10) + (-(4))].gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pTVar7 = this.AJFKKECBIFJ;
                    pGVar3 = pTVar7[(lVar10) + (-(4))].gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    lVar10 = (lVar10) + (1);
                } while ((lVar10) != (7));
                do
                {
                    pUVar6 = this.KNFNMJPEEAH;
                    pGVar3 = pUVar6[(lVar10) + (-(4))].gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, false);
                    pTVar7 = this.AJFKKECBIFJ;
                    pGVar3 = pTVar7[(lVar10) + (-(4))].gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, false);
                    lVar10 = (lVar10) + (1);
                } while ((lVar10) != (9));
                uVar9 = 0;
                while (true)
                {
                    iVar1 = this.GIGPELOBEEF.Count;
                    if ((iVar1) <= (uVar9))
                    {
                        break;
                    }
                    pTVar7 = this.AJFKKECBIFJ;
                    pTVar8 = pTVar7[uVar9];
                    pDVar4 = this.GIGPELOBEEF[uVar9];
                    pTVar5 = pDVar4.transform;
                    pTVar5.parent = pTVar8;
                    pDVar4 = this.GIGPELOBEEF[uVar9];
                    pTVar8 = pDVar4.transform;
                    VVar12 = Vector3.zero;
                    pTVar8.localPosition = VVar12;
                    pDVar4 = this.GIGPELOBEEF[uVar9];
                    pTVar8 = pDVar4.transform;
                    VVar12 = Vector3.zero;
                    QVar11 = Quaternion.Euler(VVar12);
                    pTVar8.localRotation = QVar11;
                    uVar9 = (uVar9) + (1);
                }
            }
            return;
        }
        uVar9 = 0;
        while (true)
        {
            pUVar6 = this.KNFNMJPEEAH;
            if ((4) < (uVar9))
            {
                break;
            }
            pGVar3 = pUVar6[uVar9].gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pTVar7 = this.AJFKKECBIFJ;
            pGVar3 = pTVar7[uVar9].gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
            uVar9 = (uVar9) + (1);
        }
        pGVar3 = pUVar6[1].gameObject;
        UtilityClass.SetActiveSafe(pGVar3, true);
        pTVar7 = this.AJFKKECBIFJ;
        pGVar3 = pTVar7[1].gameObject;
        UtilityClass.SetActiveSafe(pGVar3, true);
        pTVar7 = this.AJFKKECBIFJ;
        pTVar8 = pTVar7[1];
        pDVar4 = this.GIGPELOBEEF[0];
        if ((pDVar4) != (null))
        {
            pTVar5 = pDVar4.transform;
            pTVar5.parent = pTVar8;
            pDVar4 = this.GIGPELOBEEF[0];
            pTVar8 = pDVar4.transform;
            VVar12 = Vector3.zero;
            if ((pTVar8) != (null))
            {
                pTVar8.localPosition = VVar12;
                pDVar4 = this.GIGPELOBEEF[0];
                if ((pDVar4) != (null))
                {
                    pTVar8 = pDVar4.transform;
                    VVar12 = Vector3.zero;
                    QVar11 = Quaternion.Euler(VVar12);
                    if ((pTVar8) != (null))
                    {
                        pTVar8.localRotation = QVar11;
                        return;
                    }
                }
            }
        }
    }
}