using Goto;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tutorial;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class Base_UI_Ready : BaseSubUI
{
    protected UI_UPGridReuse OKANNJAGFLH;
    protected GameDefine.CharacterObj[] FKMGCHPHCGI;
    protected UI_Ready_LeaderSlot HAJCHLCHPKB;
    protected UI_Ready_LeaderSlot CCKAMELLDDF;
    protected UILabel LBPNDNABHID;
    protected UILabel GADFFFOFAKA;
    protected bool CEJDHGKAMBK;
    protected UILabel KCEEOHCFJBA;
    protected UISprite GEEGEJJPFEB;
    protected GameDefine.CharacterObj FNFGNLGLPEC;
    protected UISprite ELOEDJOJBCH;
    protected UIToggle GPOHJPHOOCH;
    protected UIToggle ANMNHMMGMOJ;
    private WaitForSeconds NMCHHCHCDLJ;
    private Coroutine LKNPJICBPJF;
    private GameDefine.CharacterObj _HNBGDMOLAPN_k__BackingField;
    private GameDefine.CharacterObj _JLMABHJKALN_k__BackingField;

    public CharacterObj mLeader0 { get => _HNBGDMOLAPN_k__BackingField; }

    public enum eTEAM
    {
        _1 = 0,
        _2 = 1
    }

    public void Start()
    {
        GameInfo pGVar1;
        ChapterStr GStack_1b0;
        ChapterStr GStack_128_1;
        StageStr GStack_128;

        pGVar1 = GameInfo.Instance;
        GStack_128 = pGVar1.CurrentStage;
        SoundHelper.Play(GStack_128.mSoundBattleReady, 0.0f);
        pGVar1 = GameInfo.Instance;
        GStack_1b0 = pGVar1.CurrentChapter;
        if ((GStack_1b0.mType) != ChapterType.Cronous)
        {
            pGVar1 = GameInfo.Instance;
            GStack_128_1 = pGVar1.CurrentChapter;
            if ((GStack_128_1.mType) != ChapterType.PVP)
            {
                pGVar1 = GameInfo.Instance;
                pGVar1.InitRepeatBattle();
            }
        }
        return;
    }

    public Base_UI_Ready()
    {
        WaitForSeconds this_00;

        this_00 = new(1.0f);
        this.NMCHHCHCDLJ = this_00;
    }

    public virtual void SetLeader(GameDefine.CharacterObj EANLOPNHBIE)
    {
        throw new NotImplementedException();
    }

    public virtual void SetLeader(GameDefine.CharacterObj EANLOPNHBIE, eTEAM FDIGAHNJJNK)
    {
        throw new NotImplementedException();
    }

    public virtual UI_Ready_Arrangement_Slot_MyCharacter GetArrangedSlot(GameDefine.CharacterObj EANLOPNHBIE)
    {
        throw new NotImplementedException();
    }

    public virtual void ClearSeletedChar()
    {
        bool bVar1;
        UI_Ready_LeaderSlot pUVar2;

        this.FNFGNLGLPEC = new();
        pUVar2 = this.HAJCHLCHPKB;
        bVar1 = pUVar2 != null;
        if (bVar1)
        {
            this.HAJCHLCHPKB.SetEffect(false);
        }
        pUVar2 = this.CCKAMELLDDF;
        bVar1 = pUVar2 != null;
        if (bVar1)
        {
            this.CCKAMELLDDF.SetEffect(false);
            return;
        }
        return;
    }


    public virtual void SetCharList(GameDefine.ESORT_ORDER LGEMNOIOBAB, GameDefine.ESORT_DIRECTION NJCBOPDJKFA)
    {
        bool bVar1;
        UserInfo pUVar2;
        CharacterObj[] pGVar3;
        UI_UPGridReuse x;

        x = this.OKANNJAGFLH;
        bVar1 = x != null;
        if (!(bVar1))
        {
            return;
        }
        pUVar2 = UserInfo.Instance;
        pUVar2.SaveSortOrder(LGEMNOIOBAB, GameDefine.ECHARACTER_MATERIAL_TYPE.NONE);
        pUVar2 = UserInfo.Instance;
        pGVar3 = pUVar2.GetSortedChars(LGEMNOIOBAB, NJCBOPDJKFA, true, false, null, GameDefine.ELEGEND_CHAR_TYPE.NORMAL);
        pGVar3 = this.GetVaildCharObjs(pGVar3);
        this.FKMGCHPHCGI = pGVar3;
        if ((pGVar3) != (null))
        {
            if ((this.OKANNJAGFLH) != (null))
            {
                this.OKANNJAGFLH.UpdateSlotDatas(pGVar3.Length);
                return;
            }
        }
    }

    public CharacterObj[] GetVaildCharObjs(CharacterObj[] NIIMJDNEMFN)
    {
        List<CharacterObj> this_00;
        TableManager this_01;
        CharacterObj[] pGVar2;
        int uVar3;

        this_00 = new();
        uVar3 = 0;
        do
        {
            if ((NIIMJDNEMFN.Length) <= (uVar3))
            {
                pGVar2 = this_00.ToArray();
                return pGVar2;
            }
            this_01 = TableManager.Instance;
            var auStack_120 = this_01.GetCharacterTable(NIIMJDNEMFN[uVar3].mID);
            if ((auStack_120.mMaterial_type) == (0))
            {
                var auStack_1e0 = NIIMJDNEMFN[uVar3];
                var auStack_120_1 = auStack_1e0;
                this_00.Add(auStack_120_1);
            }
            uVar3 = (uVar3) + (1);
        } while (true);
    }

    public virtual void ShowPlayerInfo(CharacterObj EANLOPNHBIE)
    {
        UIManager this_00;
        UI_Popup_PlayerInfo_Detail this_01;
        UserInfo pUVar2;
        List<EquipmentObj> JKPIFMEIOFG;
        CharEquipmentObj GStack_220;
        CharacterObj GStack_1f8;
        CharEquipmentObj GStack_138;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo_Detail) as UI_Popup_PlayerInfo_Detail;
        var auStack_110 = EANLOPNHBIE;
        pUVar2 = UserInfo.Instance;
        JKPIFMEIOFG = pUVar2.GetInstalledEquips(EANLOPNHBIE.mUID);
        pUVar2 = UserInfo.Instance;
        GStack_138 = pUVar2.GetCharEquipObj(EANLOPNHBIE.mUID);
        GStack_1f8 = auStack_110;
        GStack_220 = GStack_138;
        this_01.Init(GStack_1f8, JKPIFMEIOFG, GStack_220);
        this.OKANNJAGFLH.StopDrag();
        return;
    }


    public virtual bool IsValidStart(List<CharacterObj> IAJBENMNGCK, bool JLKOEHCCOLN)
    {
        bool bVar1;
        int iVar2;
        UserInfo pUVar3;
        CharacterObj[] pGVar4;
        EquipmentObj[] pGVar5;
        CommonMessageBox pCVar6;
        TableManager pTVar7;
        string pSVar8;
        string AACDGMKJPIM;
        UserInfoObj GStack_118;

        iVar2 = IAJBENMNGCK.Count;
        if ((iVar2) == (0))
        {
            pTVar7 = TableManager.Instance;
            pSVar8 = pTVar7.GetDescription("battleready0004");
            pCVar6 = CommonMessageBox.Instance;
            pCVar6.ShowOk(pSVar8, string.Empty, string.Empty, null);
        }
        else
        {
            bVar1 = UIUtilityClass.IsEnoughTicket();
            if ((!(bVar1)) && (JLKOEHCCOLN))
            {
                UIUtilityClass.ShowNotEnoughTicket(() =>
                {
                    bool bVar1;
                    TableManager pTVar2;
                    GameInfo this_00;
                    IEnumerator routine;
                    Coroutine pCVar3;
                    UILabel x;
                    UISprite x_00;
                    CommonRscStr GStack_1a0;
                    GoodsStr GStack_180;
                    StageStr GStack_138;

                    x = this.KCEEOHCFJBA;
                    bVar1 = x != null;
                    if (bVar1)
                    {
                        x_00 = this.GEEGEJJPFEB;
                        bVar1 = x_00 != null;
                        if (bVar1)
                        {
                            pTVar2 = TableManager.Instance;
                            this_00 = GameInfo.Instance;
                            GStack_138 = this_00.CurrentStage;
                            GStack_180 = pTVar2.GetGoodsTable(GStack_138.mTicket_type);
                            pTVar2 = TableManager.Instance;
                            GStack_1a0 = pTVar2.GetCommonRscInfo(GStack_180.mReward_ResourceId);
                            this.GEEGEJJPFEB.spriteName = GStack_1a0.mRsc1_Sprite;
                            if ((this.LKNPJICBPJF) == (null))
                            {
                                routine = this.StartSetTicket();
                                pCVar3 = this.StartCoroutine(routine);
                                this.LKNPJICBPJF = pCVar3;
                            }
                        }
                    }
                    return;
                });
                return false;
            }
            pUVar3 = UserInfo.Instance;
            GStack_118 = pUVar3.UserInfoObj;
            pUVar3 = UserInfo.Instance;
            pGVar4 = pUVar3.GetCharObjs();
            if ((pGVar4.Length) < (GStack_118.mCharSlotNum))
            {
                pUVar3 = UserInfo.Instance;
                iVar2 = pUVar3.GetMaxEquipCount();
                pUVar3 = UserInfo.Instance;
                pGVar5 = pUVar3.GetUnInstalledEquips_1(GameDefine.EQUIPMENT_TYPE.EQUIP);
                if ((pGVar5.Length) < (iVar2))
                {
                    pUVar3 = UserInfo.Instance;
                    iVar2 = pUVar3.GetMaxRelicCount();
                    pUVar3 = UserInfo.Instance;
                    pGVar5 = pUVar3.GetUnInstalledEquips_1(GameDefine.EQUIPMENT_TYPE.RELIC);
                    if ((pGVar5.Length) < (iVar2))
                    {
                        bVar1 = this.IsAllFriendChars(IAJBENMNGCK);
                        if (!(bVar1))
                        {
                            return true;
                        }
                        pCVar6 = CommonMessageBox.Instance;
                        pTVar7 = TableManager.Instance;
                        pSVar8 = pTVar7.GetDescription("battleready0045");
                        pCVar6.ShowOk(pSVar8, string.Empty, string.Empty, null);
                        return false;
                    }
                    pTVar7 = TableManager.Instance;
                    pSVar8 = pTVar7.GetDescription("common_msg0049");
                    pCVar6 = CommonMessageBox.Instance;
                    AACDGMKJPIM = String.Empty;
                    pCVar6.ShowYesNo(pSVar8, AACDGMKJPIM, AACDGMKJPIM, (HAIGDEJKPGC) =>
                    {
                        bool bVar1;
                        TableManager this_00;
                        ToReverse pTVar2;
                        GameInfo this_01;
                        int GJFGDJHLAGM;
                        StageStr GStack_128;
                        int iStack_24;

                        if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                        {
                            this_00 = TableManager.Instance;
                            bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                            pTVar2 = ToReverse.Begin(Goto.Type.StageNotReady);
                            if (!(bVar1))
                            {
                                GJFGDJHLAGM = 2;
                            }
                            else
                            {
                                GJFGDJHLAGM = 0;
                            }
                            pTVar2 = pTVar2.GotoType(Goto.Type.Char, GJFGDJHLAGM, !(bVar1) ? 1 : 0);
                            this_01 = GameInfo.Instance;
                            GStack_128 = this_01.CurrentStage;
                            iStack_24 = GStack_128.mID;
                            pTVar2 = pTVar2.Parameter(iStack_24, null, true);
                            pTVar2.End();
                        }
                        return;
                    });
                }
                else
                {
                    pTVar7 = TableManager.Instance;
                    pSVar8 = pTVar7.GetDescription("common_msg0014");
                    pCVar6 = CommonMessageBox.Instance;
                    AACDGMKJPIM = String.Empty;
                    pCVar6.ShowYesNo(pSVar8, AACDGMKJPIM, AACDGMKJPIM, (HAIGDEJKPGC) =>
                    {
                        bool bVar1;
                        TableManager this_00;
                        ToReverse pTVar2;
                        GameInfo this_01;
                        int GJFGDJHLAGM;
                        StageStr GStack_128;
                        int iStack_24;
                        if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                        {
                            this_00 = TableManager.Instance;
                            bVar1 = this_00.IsBlockedFunctionControl("135_7_3");
                            pTVar2 = ToReverse.Begin(Goto.Type.StageNotReady);
                            if (bVar1)
                            {
                                GJFGDJHLAGM = 0;
                            }
                            else
                            {
                                GJFGDJHLAGM = 2;
                            }
                            pTVar2 = pTVar2.GotoType(Goto.Type.Char, GJFGDJHLAGM, 0);
                            this_01 = GameInfo.Instance;
                            GStack_128 = this_01.CurrentStage;
                            iStack_24 = GStack_128.mID;
                            pTVar2 = pTVar2.Parameter(iStack_24, null, true);
                            pTVar2.End();
                        }
                        return;
                    });
                }
            }
            else
            {
                pTVar7 = TableManager.Instance;
                pSVar8 = pTVar7.GetDescription("common_msg0013");
                pCVar6 = CommonMessageBox.Instance;
                AACDGMKJPIM = String.Empty;
                pCVar6.ShowYesNo(pSVar8, AACDGMKJPIM, AACDGMKJPIM, (HAIGDEJKPGC) =>
                {
                    ToReverse pTVar1;
                    GameInfo this_00;
                    StageStr GStack_128;
                    int iStack_24;
                    if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                    {
                        pTVar1 = ToReverse.Begin(Goto.Type.StageNotReady);
                        pTVar1 = pTVar1.GotoType(Goto.Type.Char, 0, 0);
                        this_00 = GameInfo.Instance;
                        GStack_128 = this_00.CurrentStage;
                        iStack_24 = GStack_128.mID;
                        pTVar1 = pTVar1.Parameter(iStack_24, null, true);
                        pTVar1.End();
                    }
                    return;
                });
            }
        }
        return false;
    }


    protected virtual bool GuildWarIsValidStart(List<GameDefine.CharacterObj> IAJBENMNGCK)
    {
        throw new NotImplementedException();
    }

    public virtual void ClickListSlot(GameDefine.CharacterObj EANLOPNHBIE)
    {
        throw new NotImplementedException();
    }

    protected virtual void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        throw new NotImplementedException();
    }

    public void SetTooltip(UIEventTrigger AEGAPEGBCOF, UIEventTrigger BFCDEHKAPIJ, GameObject PLNBELDLLCG, UILabel DAJOCFCBFNM)
    {
        bool bVar1;

        PLNBELDLLCG.SetActive(false);
        bVar1 = AEGAPEGBCOF != null;
        if (bVar1)
        {
            EventDelegate.Set(AEGAPEGBCOF.onPress, () =>
            {
                TableManager this_00;
                string LNENGBAHBKI;
                UILabel this_01;

                this_01 = DAJOCFCBFNM;
                this_00 = TableManager.Instance;
                LNENGBAHBKI = this_00.GetDescription("battleready0051");
                this_01.text = LNENGBAHBKI;
                PLNBELDLLCG.SetActive(true);
                return;
            });
            EventDelegate.Set(AEGAPEGBCOF.onRelease, () =>
            {
                PLNBELDLLCG.SetActive(false);
                return;
            });
        }
        bVar1 = BFCDEHKAPIJ != null;
        if (bVar1)
        {
            EventDelegate.Set(BFCDEHKAPIJ.onPress, () =>
            {
                TableManager this_00;
                string LNENGBAHBKI;
                UILabel this_01;

                this_01 = DAJOCFCBFNM;
                this_00 = TableManager.Instance;
                LNENGBAHBKI = this_00.GetDescription("battleready0052");
                this_01.text = LNENGBAHBKI;
                PLNBELDLLCG.SetActive(true);
                return;
            });
            EventDelegate.Set(BFCDEHKAPIJ.onRelease, () =>
            {
                PLNBELDLLCG.SetActive(false);
                return;
            });
            return;
        }
        return;
    }

    public void InitCharList(string IKJABLBJKOG)
    {
        Transform pTVar1;
        UI_UPGridReuse this_00;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find(IKJABLBJKOG);
        this_00 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = this_00;
        this_00.InitSlots<UI_Ready_Slot>(InitSlot);
        return;
    }

    public void InitRageButton()
    {
        Transform pTVar2;
        GameObject pGVar3;
        UIEventTrigger this_00;
        UILabel this_01;
        UIEventTrigger this_02;
        UILabel this_03;
        GameObject BGPFPBHEKJL;
        UIEventTrigger this_04;
        UILabel this_05;
        UIEventTrigger this_06;
        UILabel pUVar4;
        GameInfo pGVar5;
        TableManager pTVar8;
        string pSVar9 = string.Empty;
        GameTableDataStr GVar13;
        StageStr GStack_158;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Player/UI_Ready_Group_Rage");
        pGVar3 = pTVar2.gameObject;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Player/UI_Ready_Group_Rage/On");
        this_00 = pTVar2.GetComponent<UIEventTrigger>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Player/UI_Ready_Group_Rage/On/Label_Rage_Mode_On");
        this_01 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Player/UI_Ready_Group_Rage/Disable");
        this_02 = pTVar2.GetComponent<UIEventTrigger>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Player/UI_Ready_Group_Rage/Disable/Label_Rage_Mode_Disable");
        this_03 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Enemy/UI_Ready_Group_Rage");
        BGPFPBHEKJL = pTVar2.gameObject;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Enemy/UI_Ready_Group_Rage/On");
        this_04 = pTVar2.GetComponent<UIEventTrigger>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Enemy/UI_Ready_Group_Rage/On/Label_Rage_Mode_On");
        this_05 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Enemy/UI_Ready_Group_Rage/Disable");
        this_06 = pTVar2.GetComponent<UIEventTrigger>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Info/Enemy/UI_Ready_Group_Rage/Disable/Label_Rage_Mode_Disable");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        UtilityClass.SetActiveSafe(pGVar3, true);
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        pGVar5 = GameInfo.Instance;
        GStack_158 = pGVar5.CurrentStage;
        switch (GStack_158.mRageModeDefaultType)
        {
            case EDEFAULT_RAGE_MODE_TYPE.NONE:
                pGVar5 = GameInfo.Instance;
                GStack_158 = pGVar5.CurrentStage;
                pGVar3 = this_00.gameObject;
                if ((GStack_158.mBattle_mode) == ESTAGE_BATTLE_TYPE.RAGE_MODE)
                {
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this_04.gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    pGVar3 = this_02.gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, false);
                    pGVar3 = this_06.gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, false);
                    pTVar8 = TableManager.Instance;
                    GVar13 = pTVar8.GetGameInfo(0x61c10, 0);
                    pSVar9 = UIUtilityClass.GetFormatDescription("battleready0069", GVar13.mValue01.ToString());
                    this_01.text = pSVar9;
                    pTVar8 = TableManager.Instance;
                    GVar13 = pTVar8.GetGameInfo(0x61c10, 0);
                    pSVar9 = UIUtilityClass.GetFormatDescription("battleready0069", GVar13.mValue01.ToString());
                    this_05.text = pSVar9;
                    break;
                }
                UtilityClass.SetActiveSafe(pGVar3, false);
                pGVar3 = this_04.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                pGVar3 = this_02.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                pGVar3 = this_06.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("battleready0070");
                this_03.text = pSVar9;
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("battleready0070");
                this_05 = pUVar4;
                this_05.text = pSVar9;
                break;
            case EDEFAULT_RAGE_MODE_TYPE.ALL:
                pGVar3 = this_00.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                pGVar3 = this_04.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                pGVar3 = this_02.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                pGVar3 = this_06.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("battleready0068");
                this_01.text = pSVar9;
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("battleready0068");
                this_05.text = pSVar9;
                break;
            case EDEFAULT_RAGE_MODE_TYPE.FRIEND:
                pGVar3 = this_00.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                pGVar3 = this_04.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                pGVar3 = this_02.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                pGVar3 = this_06.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("battleready0068");
                this_01.text = pSVar9;
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("battleready0070");
                this_05 = pUVar4;
                this_05.text = pSVar9;
                break;
            case EDEFAULT_RAGE_MODE_TYPE.FOE:
                pGVar3 = this_00.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                pGVar3 = this_04.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                pGVar3 = this_02.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                pGVar3 = this_06.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, false);
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("battleready0070");
                this_03.text = pSVar9;
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("battleready0068");
                this_05.text = pSVar9;
                break;
            default:
                break;
        }

        EventDelegate.Set(this_04.onPress, () =>
        {
            UIManager this_00;
            BaseSubUI this_01;
            Transform pTVar3;
            Transform pTVar4;
            Vector3 value;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Rage);
            pTVar3 = this_01.transform;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Background/Info/Enemy/UI_Ready_Group_Rage/Tooltip_Position");
            pTVar4 = pTVar4.transform;
            pTVar3.parent = pTVar4;
            pTVar3 = this_01.transform;
            value = Vector3.zero;
            if ((pTVar3) != (null))
            {
                pTVar3.localPosition = value;
                return;
            }
        });
        EventDelegate.Set(this_04.onRelease, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Rage);
            return;
        });
        EventDelegate.Set(this_06.onPress, () =>
        {
            UIManager this_00;
            BaseSubUI this_01;
            Transform pTVar3;
            Transform pTVar4;
            Vector3 value;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Rage);
            pTVar3 = this_01.transform;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Background/Info/Enemy/UI_Ready_Group_Rage/Tooltip_Position");
            pTVar4 = pTVar4.transform;
            pTVar3.parent = pTVar4;
            pTVar3 = this_01.transform;
            value = Vector3.zero;
            if ((pTVar3) != (null))
            {
                pTVar3.localPosition = value;
                return;
            }
        });
        EventDelegate.Set(this_06.onRelease, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Rage);
            return;
        });
        EventDelegate.Set(this_00.onPress, () =>
        {
            UIManager this_00;
            BaseSubUI this_01;
            Transform pTVar3;
            Transform pTVar4;
            Vector3 value;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Rage);
            pTVar3 = this_01.transform;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Background/Info/Player/UI_Ready_Group_Rage/Tooltip_Position");
            pTVar4 = pTVar4.transform;
            pTVar3.parent = pTVar4;
            pTVar3 = this_01.transform;
            value = Vector3.zero;
            if ((pTVar3) != (null))
            {
                pTVar3.localPosition = value;
                return;
            }
        });
        EventDelegate.Set(this_00.onRelease, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Rage);
            return;
        });
        EventDelegate.Set(this_02.onPress, () =>
        {
            UIManager this_00;
            BaseSubUI this_01;
            Transform pTVar3;
            Transform pTVar4;
            Vector3 value;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Rage);
            pTVar3 = this_01.transform;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Background/Info/Player/UI_Ready_Group_Rage/Tooltip_Position");
            pTVar4 = pTVar4.transform;
            pTVar3.parent = pTVar4;
            pTVar3 = this_01.transform;
            value = Vector3.zero;
            if ((pTVar3) != (null))
            {
                pTVar3.localPosition = value;
                return;
            }
        });
        EventDelegate.Set(this_02.onRelease, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Goal_Ready_Rage);
            return;
        });
        return;
    }

    public void SetCurTicket()
    {
        bool bVar1;
        TableManager pTVar2;
        GameInfo this_00;
        IEnumerator routine;
        Coroutine pCVar3;
        UILabel x;
        UISprite x_00;
        CommonRscStr GStack_1a0;
        GoodsStr GStack_180;
        StageStr GStack_138;

        x = this.KCEEOHCFJBA;
        bVar1 = x != null;
        if (bVar1)
        {
            x_00 = this.GEEGEJJPFEB;
            bVar1 = x_00 != null;
            if (bVar1)
            {
                pTVar2 = TableManager.Instance;
                this_00 = GameInfo.Instance;
                GStack_138 = this_00.CurrentStage;
                GStack_180 = pTVar2.GetGoodsTable(GStack_138.mTicket_type);
                pTVar2 = TableManager.Instance;
                GStack_1a0 = pTVar2.GetCommonRscInfo(GStack_180.mReward_ResourceId);
                this.GEEGEJJPFEB.spriteName = GStack_1a0.mRsc1_Sprite;
                if ((this.LKNPJICBPJF) == (null))
                {
                    routine = this.StartSetTicket();
                    pCVar3 = this.StartCoroutine(routine);
                    this.LKNPJICBPJF = pCVar3;
                }
            }
        }
        return;
    }

    public void DisableBlock()
    {
        Transform pTVar1;
        GameObject this_00;

        pTVar1 = this.ELOEDJOJBCH.transform;
        pTVar1 = pTVar1.parent;
        this_00 = pTVar1.gameObject;
        this_00.SetActive(false);
        return;
    }

    public void InitRepeatBattle(UIButton FAMJCIPKINI)
    {
        bool bVar1;
        UIToggle this_00;
        GameInfo pGVar2;
        Transform pTVar3;
        UILabel this_01;
        TableManager this_02;
        string pSVar4;
        GameObject this_04;
        StageStr GStack_158;
        int iStack_54;

        this_00 = FAMJCIPKINI.GetComponent<UIToggle>();
        this.GPOHJPHOOCH = this_00;
        bVar1 = LocalPlayerData.GetBool(LocalPlayerData.Type.REPEAT_BATTLE);
        if (bVar1)
        {
            bVar1 = UIUtilityClass.IsValidRepeatStage();
        }
        else
        {
            bVar1 = false;
        }
        this_00.value = bVar1;
        pGVar2 = GameInfo.Instance;
        var GStack_158_ch = pGVar2.CurrentChapter;
        pTVar3 = FAMJCIPKINI.transform;
        if ((pTVar3) != (null))
        {
            pTVar3 = pTVar3.Find("Label");
            this_01 = pTVar3.GetComponent<UILabel>();
            this_02 = TableManager.Instance;
            if ((this_02) != (null))
            {
                pSVar4 = this_02.GetDescription("battleready0064");
                iStack_54 = GStack_158_ch.mBattle_repeat;
                pSVar4 = UtilityClass.StrFormat(pSVar4, iStack_54.ToString());
                if ((this_01) != (null))
                {
                    this_01.text = pSVar4;
                    EventDelegate.Set(FAMJCIPKINI.onClick, () =>
                    {
                        bool bVar2;
                        UIManager this_00;
                        UI_Result_Repeat_Option this_01;
                        CommonMessageBox this_03;
                        TableManager pTVar3;
                        string NIALLLEJJJA;
                        string AACDGMKJPIM;

                        bVar2 = this.GPOHJPHOOCH.value;
                        if (!(bVar2))
                        {
                            return;
                        }
                        bVar2 = UIUtilityClass.IsValidRepeatStage();
                        if (bVar2)
                        {
                            this_00 = UIManager.Instance;
                            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Result_Repeat_Option) as UI_Result_Repeat_Option;
                            this_01.Init(() =>
                            {
                                GPOHJPHOOCH.value = false;
                            });
                            return;
                        }
                        this_03 = CommonMessageBox.Instance;
                        pTVar3 = TableManager.Instance;
                        NIALLLEJJJA = pTVar3.GetDescription("battleready0058");
                        pTVar3 = TableManager.Instance;
                        AACDGMKJPIM = pTVar3.GetDescription("battleready0059");
                        this_03.ShowOk(NIALLLEJJJA, AACDGMKJPIM, string.Empty, (IHDIMAPMCNH) =>
                        {
                            GPOHJPHOOCH.value = false;
                        });
                        return;
                    });
                    this_04 = FAMJCIPKINI.gameObject;
                    if ((GStack_158_ch.mBattle_repeat) < (1))
                    {
                        bVar1 = false;
                    }
                    else
                    {
                        pGVar2 = GameInfo.Instance;
                        GStack_158 = pGVar2.CurrentStage;
                        bVar1 = (GStack_158.mTicket_type) == EGAME_GOODS_TYPE.PVE_TICKET;
                    }
                    this_04.SetActive(bVar1);
                    return;
                }
            }
        }
    }

    public void InitAutoBattle(UIButton FAMJCIPKINI)
    {
        bool LNENGBAHBKI;
        UIToggle this_00;
        GameInfo pGVar1;
        Transform pTVar2;
        UILabel this_02;
        TableManager this_03;
        string LNENGBAHBKI_00;
        GameObject pGVar3;
        Vector3 VVar4;
        StageStr GStack_148;

        this_00 = FAMJCIPKINI.GetComponent<UIToggle>();
        this.ANMNHMMGMOJ = this_00;
        pGVar1 = GameInfo.Instance;
        LNENGBAHBKI = pGVar1.GetAutoBattleLocal();
        this_00.value = LNENGBAHBKI;
        EventDelegate.Set(FAMJCIPKINI.onClick, () =>
        {
            bool LONICKFDBFN;
            GameInfo this_00;

            this_00 = GameInfo.Instance;
            LONICKFDBFN = this.ANMNHMMGMOJ.value;
            this_00.SetAutoBattleLocal(LONICKFDBFN);
            return;
        });
        pTVar2 = FAMJCIPKINI.transform;
        pTVar2 = pTVar2.Find("Label");
        this_02 = pTVar2.GetComponent<UILabel>();
        this_03 = TableManager.Instance;
        LNENGBAHBKI_00 = this_03.GetDescription("battleready0080");
        this_02.text = LNENGBAHBKI_00;
        pGVar3 = FAMJCIPKINI.gameObject;
        pGVar3.SetActive(true);
        pGVar1 = GameInfo.Instance;
        GStack_148 = pGVar1.CurrentStage;
        if ((GStack_148.mTicket_type) == EGAME_GOODS_TYPE.EQUIP_CHALLENGE_TICKET)
        {
            pGVar3 = FAMJCIPKINI.gameObject;
            pTVar2 = pGVar3.transform;
            VVar4 = pTVar2.localPosition;
            pGVar3 = FAMJCIPKINI.gameObject;
            pTVar2 = pGVar3.transform;
            VVar4.x = -(56.0f);
            pTVar2.localPosition = VVar4;
        }
        return;
    }

    public bool IsOverlap(CharacterObj PFNNHDEAADG, List<CharacterObj> PLMKCJHJENF, bool MKFCAKIMCJO)
    {
        int iVar1;
        bool uVar4;
        GameInfo this_00;
        TableManager pTVar6;
        int index;
        int iVar7;
        CharacterTableStr GStack_298;
        CharacterObj auStack_1e0;
        CharacterObj auStack_120;

        auStack_1e0 = new();
        uVar4 = PFNNHDEAADG.Equals(auStack_1e0);
        if (!uVar4)
        {
            this_00 = GameInfo.Instance;
            var auStack_1e0_ch = this_00.CurrentChapter;
            if (auStack_1e0_ch.mAdmission_char != (0))
            {
                pTVar6 = TableManager.Instance;
                var auStack_1e0_ct = pTVar6.GetCharacterTable(PFNNHDEAADG.mID);
                index = 0;
                iVar7 = 0;
                do
                {
                    iVar1 = PLMKCJHJENF.Count;
                    if ((iVar1) <= (index))
                    {
                        return auStack_1e0_ct.mCoopAttackSkill.mSkillMaxLevel <= (iVar7);
                    }
                    if (MKFCAKIMCJO)
                    {
                        pTVar6 = TableManager.Instance;
                        auStack_1e0 = PLMKCJHJENF[index];
                        GStack_298 = pTVar6.GetCharacterTable(auStack_1e0.mID);
                        if ((auStack_1e0_ct.mCharacterGroupUID) == (GStack_298.mCharacterGroupUID))
                        {
                            iVar7 = (iVar7) + (1);
                        }
                    }
                    else
                    {
                        auStack_1e0 = PLMKCJHJENF[index];
                        auStack_120 = auStack_1e0;
                        uVar4 = auStack_120.mUID == PFNNHDEAADG.mUID;
                        if (!uVar4)
                        {
                            pTVar6 = TableManager.Instance;
                            auStack_1e0 = PLMKCJHJENF[index];
                            GStack_298 = pTVar6.GetCharacterTable(auStack_1e0.mID);
                            if ((auStack_1e0_ct.mCharacterGroupUID) == (GStack_298.mCharacterGroupUID))
                            {
                                iVar7 = (iVar7) + (1);
                            }
                        }
                    }
                    index = (index) + (1);
                } while (true);
            }
        }
        return false;
    }

    public List<CharacterObj> GetSortedCharObjs(List<CharacterObj> IAJBENMNGCK)
    {
        int ODIBFCIBNMM;
        int NIJBKGIKGEP;
        int iVar2;
        int EEIGDBEGHGG;
        List<CharacterObj> this_01;
        TableManager this_02;
        UserInfo this_03;
        List<EquipmentObj> HCHCKCGKCCE;
        int iVar4;
        CharacterObj GStack_720;
        CharacterObj GStack_660;
        CharacterObj GStack_5a0;
        CharacterObj GStack_4e0;
        CharacterObj GStack_420;
        CharacterObj GStack_360;
        CharacterObj GStack_2a0;
        CharacterObj auStack_1e0;
        CharacterObj GStack_120;
        Dictionary<CharacterObj, int> pOVar3;

        this_01 = new();
        iVar4 = 0;
        while (true)
        {
            iVar2 = IAJBENMNGCK.Count;
            if ((iVar2) <= (iVar4))
            {
                break;
            }
            this_02 = TableManager.Instance;
            GStack_120 = IAJBENMNGCK[iVar4];
            var auStack_1e0_ct = this_02.GetCharacterTable(GStack_120.mID);
            if ((auStack_1e0_ct.mMaterial_type) == EMATERIAL_TYPE.NORMAL)
            {
                auStack_1e0 = IAJBENMNGCK[iVar4];
                GStack_120 = auStack_1e0;
                this_01.Add(GStack_120);
            }
            iVar4 = (iVar4) + (1);
        }
        pOVar3 = new();
        iVar4 = 0;
        while (true)
        {
            iVar2 = IAJBENMNGCK.Count;
            if ((iVar2) <= (iVar4))
            {
                this_01.Sort((LDJAPMDAOBE, CJNDLCGGEPE) =>
                {
                    int iVar2;
                    bool uVar3;
                    Dictionary<CharacterObj, int> pDVar4;
                    CharacterObj auStack_290;
                    CharacterObj auStack_1d0;
                    CharacterObj GStack_110;
                    int iStack_44;

                    pDVar4 = pOVar3;
                    auStack_1d0 = LDJAPMDAOBE;
                    GStack_110 = auStack_1d0;
                    iVar2 = pDVar4[GStack_110];
                    pDVar4 = pOVar3;
                    auStack_290 = CJNDLCGGEPE;
                    GStack_110 = auStack_290;
                    iStack_44 = pDVar4[GStack_110];
                    uVar3 = iStack_44 == iVar2;
                    var iVar_cmp = LDJAPMDAOBE.mUID;
                    if (!uVar3)
                    {
                        iVar_cmp = iStack_44;
                    }
                    else
                    {
                        iVar2 = CJNDLCGGEPE.mUID;
                    }

                    if (iVar_cmp < iVar2) iVar2 = -1;
                    else if (iVar_cmp == iVar2) iVar2 = 0;
                    else iVar2 = 1;

                    return iVar2;
                });
                return this_01;
            }
            auStack_1e0 = IAJBENMNGCK[iVar4];
            GStack_2a0 = IAJBENMNGCK[iVar4];
            iVar2 = GStack_2a0.mID;
            GStack_360 = IAJBENMNGCK[iVar4];
            NIJBKGIKGEP = GStack_360.mLevel;
            GStack_420 = IAJBENMNGCK[iVar4];
            ODIBFCIBNMM = GStack_420.mEnchant_level;
            this_03 = UserInfo.Instance;
            GStack_4e0 = IAJBENMNGCK[iVar4];
            HCHCKCGKCCE = this_03.GetInstalledEquips(GStack_4e0.mUID);
            if ((IAJBENMNGCK) == (null))
            {
                break;
            }
            GStack_5a0 = IAJBENMNGCK[iVar4];
            GStack_660 = GStack_5a0;
            EEIGDBEGHGG = UIUtilityClass.GetTotalNormalSKillLv(GStack_660);
            GStack_720 = IAJBENMNGCK[iVar4];
            iVar2 = UIUtilityClass.GetCombatPower(iVar2, NIJBKGIKGEP, ODIBFCIBNMM, HCHCKCGKCCE, EEIGDBEGHGG, GStack_720.mUltimate_transcendence_level);
            GStack_120 = auStack_1e0;
            pOVar3.Add(GStack_120, iVar2);
            iVar4 = (iVar4) + (1);
        }
        return new();
    }

    public IEnumerator StartSetTicket()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        UserInfo pUVar2;
        UserGoodsObj this_00;
        GameInfo this_01;
        string LNENGBAHBKI;
        WaitForSeconds pWVar3;
        UILabel this_02;
        Base_UI_Ready pBVar4;
        StageStr GStack_140;
        int iStack_44;

        while (true)
        {
            bVar1 = false;
            if ((DKPPOLODFOJ) < (2))
            {
                DKPPOLODFOJ = -(1);
                pBVar4 = this;
                pUVar2 = UserInfo.Instance;
                this_00 = pUVar2.Goods;
                this_00.UpdateTickets();
                this_02 = pBVar4.KCEEOHCFJBA;
                pUVar2 = UserInfo.Instance;
                this_01 = GameInfo.Instance;
                GStack_140 = this_01.CurrentStage;
                iStack_44 = pUVar2.GetGoodsCount(GStack_140.mTicket_type);
                LNENGBAHBKI = iStack_44.ToString();
                this_02.text = LNENGBAHBKI;
                pWVar3 = pBVar4.NMCHHCHCDLJ;
                bVar1 = true;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar3;
            }
            if (bVar1)
            {
                yield return HNDLHAEMIJF;
                continue;
            } else
            {
                yield break;
            }
        }
    }

    public CharacterObj GetCharObj_Leader(List<CharacterObj> IAJBENMNGCK)
    {
        List<SkillHitInfoStr> pLVar1;
        ESPELL_TYPE sVar2;
        int iVar3;
        int CKNCLBKBLOG;
        int iVar4;
        List<CharacterObj> this_00;
        TableManager pTVar5;
        SkillHitInfoStr GVar6;
        int iVar8;
        int index;
        int local_514;
        int local_510;
        SpellTableStr GStack_508;
        SkillTableLevelDataStr GStack_4c0;
        SkillTableStr GStack_438;
        SpellTableStr GStack_3d0;
        SkillTableLevelDataStr GStack_388;
        SkillTableStr GStack_300;
        CharacterObj GStack_298;

        this_00 = new();
        iVar8 = 0;
        while (true)
        {
            iVar4 = IAJBENMNGCK.Count;
            if ((iVar4) <= (iVar8))
            {
                break;
            }
            GStack_298 = IAJBENMNGCK[iVar8];
            var local_120_1 = GStack_298;
            this_00.Add(local_120_1);
            iVar8 = (iVar8) + (1);
        }
        this_00.Sort((CharacterObj LDJAPMDAOBE, CharacterObj CJNDLCGGEPE) =>
        {
            int iVar1;
            int iVar2;
            int iVar3;
            int EEIGDBEGHGG;
            int iVar4;
            TableManager pTVar5;
            bool uVar6;
            UserInfo pUVar7;
            List<EquipmentObj> pLVar8;
            CharacterObj GStack_4c8;
            CharacterTableStr GStack_348;
            CharacterTableStr GStack_288;

            pTVar5 = TableManager.Instance;
            GStack_348 = pTVar5.GetCharacterTable(LDJAPMDAOBE.mID);
            var auStack_118 = GStack_348;
            pTVar5 = TableManager.Instance;
            GStack_288 = pTVar5.GetCharacterTable(CJNDLCGGEPE.mID);
            var auStack_1d0 = GStack_288;
            uVar6 = Inlined.FUN_01241938(auStack_118.mBorn_grade, auStack_1d0.mBorn_grade);
            if (!uVar6)
            {
                iVar4 = Inlined.FUN_012418a4(auStack_1d0.mBorn_grade, auStack_118.mBorn_grade);
            }
            else
            {
                iVar4 = LDJAPMDAOBE.mID;
                iVar1 = LDJAPMDAOBE.mLevel;
                iVar2 = LDJAPMDAOBE.mEnchant_level;
                pUVar7 = UserInfo.Instance;
                pLVar8 = pUVar7.GetInstalledEquips(LDJAPMDAOBE.mUID);
                var GStack_348_1 = LDJAPMDAOBE;
                var GStack_408 = GStack_348_1;
                iVar3 = UIUtilityClass.GetTotalNormalSKillLv(GStack_408);
                iVar3 = UIUtilityClass.GetCombatPower(iVar4, iVar1, iVar2, pLVar8, iVar3, LDJAPMDAOBE.mUltimate_transcendence_level);
                iVar4 = CJNDLCGGEPE.mID;
                iVar1 = CJNDLCGGEPE.mLevel;
                iVar2 = CJNDLCGGEPE.mEnchant_level;
                pUVar7 = UserInfo.Instance;
                pLVar8 = pUVar7.GetInstalledEquips(CJNDLCGGEPE.mUID);
                GStack_4c8 = CJNDLCGGEPE;
                EEIGDBEGHGG = UIUtilityClass.GetTotalNormalSKillLv(GStack_4c8);
                var iStack_54 = UIUtilityClass.GetCombatPower(iVar4, iVar1, iVar2, pLVar8, EEIGDBEGHGG, LDJAPMDAOBE.mUltimate_transcendence_level);
                iVar4 = Inlined.FUN_024e6118(iStack_54, iVar3);
            }
            return iVar4;
        });
        var local_120 = this_00[0];
        iVar4 = local_120.mID;
        local_514 = local_120.mUID;
        local_510 = local_120.mID;
        pTVar5 = TableManager.Instance;
        var GStack_298_1 = pTVar5.GetCharacterTable(iVar4);
        iVar8 = GStack_298_1.mLeaderSkillTableID;
        CharacterObj selection = local_120;
        if ((GStack_298_1.mLeaderSkillTableID) != (0))
        {
            index = 1;
            while (true)
            {
                iVar4 = this_00.Count;
                if ((iVar4) <= (index))
                {
                    break;
                }
                pTVar5 = TableManager.Instance;
                local_120 = this_00[index];
                GStack_298_1 = pTVar5.GetCharacterTable(local_120.mID);
                CKNCLBKBLOG = GStack_298_1.mLeaderSkillTableID;
                if ((GStack_298_1.mLeaderSkillTableID) != (0))
                {
                    pTVar5 = TableManager.Instance;
                    GStack_300 = pTVar5.GetSkillTable(iVar8);
                    iVar4 = GStack_300.mTableID;
                    pTVar5 = TableManager.Instance;
                    local_120 = this_00[index];
                    GStack_388 = pTVar5.GetSkillTableLevelData(iVar4, local_120.mSkill_leader_level);
                    pLVar1 = GStack_388.mHitInfoList;
                    pTVar5 = TableManager.Instance;
                    GVar6 = pLVar1[0];
                    iVar4 = GVar6.mSpellTableIDList[0];
                    GStack_3d0 = pTVar5.GetSpellTable(iVar4);
                    iVar3 = GStack_3d0.mChangeValue01;
                    sVar2 = GStack_3d0.mTypeEnum;
                    pTVar5 = TableManager.Instance;
                    GStack_438 = pTVar5.GetSkillTable(CKNCLBKBLOG);
                    iVar4 = GStack_438.mTableID;
                    pTVar5 = TableManager.Instance;
                    GStack_298 = this_00[index];
                    GStack_4c0 = pTVar5.GetSkillTableLevelData(iVar4, GStack_298.mSkill_leader_level);
                    pLVar1 = GStack_4c0.mHitInfoList;
                    pTVar5 = TableManager.Instance;
                    GVar6 = pLVar1[0];
                    iVar4 = GVar6.mSpellTableIDList[0];
                    GStack_508 = pTVar5.GetSpellTable(iVar4);
                    if (((sVar2) == (GStack_508.mTypeEnum)) && ((iVar3) < (GStack_508.mChangeValue01)))
                    {
                        local_120 = this_00[index];
                        local_514 = local_120.mUID;
                        local_510 = local_120.mID;
                        selection = local_120;
                    }
                }
                index = (index) + (1);
            }
        }
        return selection;
    }

    public bool IsSatisfiedLeaderSkill(List<CharacterObj> IAJBENMNGCK)
    {
        int iVar2;
        TableManager pTVar3;
        GameInfo pGVar4;
        int index;
        SkillTableStr GStack_188;

        if ((this._HNBGDMOLAPN_k__BackingField.mSkill_leader) != (0))
        {
            pTVar3 = TableManager.Instance;
            var auStack_210 = pTVar3.GetSkillTable(this._HNBGDMOLAPN_k__BackingField.mSkill_leader);
            pGVar4 = GameInfo.Instance;
            var auStack_120 = pGVar4.CurrentChapter;
            if ((auStack_210.mLeaderSkillActiveChapterTypeEnum) == (0))
            {
                return true;
            }
            if ((auStack_120.mLeaderSkillChapterTypeEnum) == (auStack_210.mLeaderSkillActiveChapterTypeEnum))
            {
                return true;
            }
        }
        index = 0;
        do
        {
            iVar2 = IAJBENMNGCK.Count;
            if ((iVar2) <= (index))
            {
                return true;
            }
            var auStack_120 = IAJBENMNGCK[index];
            if ((auStack_120.mSkill_leader) != (0))
            {
                pTVar3 = TableManager.Instance;
                auStack_120 = IAJBENMNGCK[index];
                GStack_188 = pTVar3.GetSkillTable(auStack_120.mSkill_leader);
                var uVar1 = GStack_188.mLeaderSkillActiveChapterTypeEnum;
                pGVar4 = GameInfo.Instance;
                var auStack_210_1 = pGVar4.CurrentChapter;
                if ((uVar1) == (0))
                {
                    return false;
                }
                if ((auStack_210_1.mLeaderSkillChapterTypeEnum) == (uVar1))
                {
                    return false;
                }
            }
            index = (index) + (1);
        } while (true);
    }

    public void SetLeaderSlot(UI_Ready_LeaderSlot GHPNMNPENMN, UILabel JJDACFGKCKA, CharacterObj EANLOPNHBIE)
    {
        bool bVar2;
        TableManager pTVar4;
        string LNENGBAHBKI;
        UI_Ready_LeaderSlot y;
        Color CVar6;
        CharacterObj GStack_318;
        SkillTableStr GStack_258;
        CharacterObj GStack_1f0;
        CharacterTableStr GStack_130;

        this.CEJDHGKAMBK = false;
        GHPNMNPENMN.SetEffect(false);
        y = this.HAJCHLCHPKB;
        bVar2 = GHPNMNPENMN == y;
        if (bVar2)
        {
            this._HNBGDMOLAPN_k__BackingField = EANLOPNHBIE;
        }
        else
        {
            this._JLMABHJKALN_k__BackingField = EANLOPNHBIE;
        }
        var GStack_130_1 = EANLOPNHBIE;
        GStack_1f0 = GStack_130_1;
        GHPNMNPENMN.SetLeader(GStack_1f0, GameDefine.EPARTY_TYPE.USER);
        if ((EANLOPNHBIE.mSkill_leader) == (0))
        {
            pTVar4 = TableManager.Instance;
            LNENGBAHBKI = pTVar4.GetDescription("battleready0036");
            JJDACFGKCKA.text = LNENGBAHBKI;
        }
        else
        {
            pTVar4 = TableManager.Instance;
            GStack_258 = pTVar4.GetSkillTable(EANLOPNHBIE.mSkill_leader);
            pTVar4 = TableManager.Instance;
            GStack_130 = pTVar4.GetCharacterTable(EANLOPNHBIE.mID);
            var descStr = string.Empty;
            if (((GStack_258.mCharNeedGrade) == (1)) || ((GStack_130.mGrade) < (GStack_258.mCharNeedGrade)))
            {
                descStr = GStack_258.mLevelDataList[(EANLOPNHBIE.mSkill_leader_level) + (-(1))].mDescriptionStr;
            }
            else
            {
                descStr = GStack_258.mLevelDataList[(EANLOPNHBIE.mSkill_leader_level) + (-(1))].mEvoDescriptionStr;
            }
            JJDACFGKCKA.text = descStr;
            Flag.IsActiveLeaderskill = true;
        }
        GStack_318 = EANLOPNHBIE;
        CVar6 = this.GetLeaderSkillColor(GStack_318);
        JJDACFGKCKA.color = CVar6;
        return;
    }

    public void ShowOverlapPopup_1(UI_Ready_Overlap.eMessageType OMFLOJFMKNO)
    {
        UIManager this_00;
        UI_Ready_Overlap this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Overlap) as UI_Ready_Overlap;
        this_01.Init(OMFLOJFMKNO, string.Empty);
    }

    public void EnableBlock(bool HCNNAGOMHNB)
    {
        float uVar1;
        Transform pTVar2;
        GameObject this_00;
        UISprite pUVar3;

        pUVar3 = this.ELOEDJOJBCH;
        uVar1 = 1;
        if (!(HCNNAGOMHNB))
        {
            uVar1 = 0.003f;
        }
        pUVar3.alpha = uVar1;
        pTVar2 = this.ELOEDJOJBCH.transform;
        pTVar2 = pTVar2.parent;
        this_00 = pTVar2.gameObject;
        this_00.SetActive(true);
        return;
    }

    public Color GetLeaderSkillColor(CharacterObj EANLOPNHBIE)
    {
        TableManager this_00;
        GameInfo this_01;
        ChapterStr GStack_140;
        SkillTableStr GStack_b8;

        var pvStack_40 = new Color(0.9137255f, 0.6862745f, 0.2901961f);
        var local_50 = new Color(0.3764706f, 0.3764706f, 0.3764706f);
        if ((EANLOPNHBIE.mSkill_leader) != (0))
        {
            this_00 = TableManager.Instance;
            GStack_b8 = this_00.GetSkillTable(EANLOPNHBIE.mSkill_leader);
            this_01 = GameInfo.Instance;
            GStack_140 = this_01.CurrentChapter;
            var local_c4 = GStack_140.mLeaderSkillChapterTypeEnum;
            var local_w20 = GStack_b8.mLeaderSkillActiveChapterTypeEnum;
            if (local_w20 != local_c4 && local_w20 != ESKILL_CHATER_TYPE.NONE)
            {
                pvStack_40 = local_50;
            }
        }
        return pvStack_40;
    }

    public void SetChainSkillState(UI_Ready_Arrangement_Slot_MyCharacter[,] OGGLFALAAMO, UI_Ready_Arrangement_Slot_Enemy[,] IMOGAOCKBHD)
    {
        CharacterPlacementTableStr pGVar1;
        List<int> pLVar4;
        bool bVar5;
        bool bVar6;
        int iVar7;
        int uVar8;
        List<ChainSkillCheckData> this_01;
        List<UI_Ready_Arrangement_Slot_MyCharacter> this_02;
        bool uVar12;
        List<ChainSkillCheckData> this_03;
        List<UI_Ready_Arrangement_Slot_Enemy> this_04;
        List<ChainSkillDetail> this_05;
        List<ChainSkillDetail> pLVar14;
        List<ChainSkillCheckData> pLVar15;
        List<ChainSkillCheckData> pLVar16;
        List<ChainSkillDetail> this_06;
        Dictionary<ChainSkillDetail, bool> pDVar17;
        bool this_07;
        int uVar19;
        long lVar20;
        int iVar22;
        UI_Ready_Arrangement_Slot_MyCharacter pUVar23;
        UI_Ready_Arrangement_Slot_Enemy pUVar24;
        ChainSkillCheckData GStack_1510;
        ChainSkillCheckData GStack_12b8;
        ChainSkillCheckData GStack_df8;
        ChainSkillCheckData GStack_bb8;
        CharacterObj GStack_978;
        CharacterObj GStack_8b8;

        this_01 = new();
        this_02 = new();
        if (((OGGLFALAAMO) != (null)) && 0 < OGGLFALAAMO.GetLength(0))
        {
            uVar8 = 0;
            do
            {
                iVar7 = OGGLFALAAMO.GetLength(1);
                if ((0) < (iVar7))
                {
                    uVar19 = 0;
                    do
                    {
                        lVar20 = OGGLFALAAMO.GetLength(1);
                        pUVar23 = OGGLFALAAMO[uVar8, uVar19];
                        bVar5 = pUVar23 != null;
                        if (bVar5)
                        {
                            var local_1068 = pUVar23.mCharObj;
                            var auStack_120 = local_1068;
                            uVar12 = auStack_120.Equals(new CharacterObj());
                            if (!uVar12)
                            {
                                GStack_8b8 = pUVar23.mCharObj;
                                iVar7 = GStack_8b8.mID;
                                GStack_978 = pUVar23.mCharObj;
                                var auStack_1e0 = GStack_978;
                                var local_1068_1 = new ChainSkillCheckData();
                                local_1068_1.mCharId = iVar7;
                                local_1068_1.mCharObj = auStack_1e0;
                                local_1068_1.mPlacementTable = new();
                                this_01.Add(local_1068_1);
                                this_02.Add(pUVar23);
                                pUVar23.SetChainEnable(false);
                                pUVar23.SetChainDisable(false);
                            }
                        }
                        uVar19 = (uVar19) + (1);
                        iVar7 = OGGLFALAAMO.GetLength(1);
                    } while ((uVar19) < (iVar7));
                }
                uVar8 = (uVar8) + (1);
                iVar7 = OGGLFALAAMO.GetLength(0);
            } while ((uVar8) < (iVar7));
        }
        this_03 = new();
        this_04 = new();
        if (((IMOGAOCKBHD) != (null)) && 0 < IMOGAOCKBHD.GetLength(0))
        {
            uVar8 = 0;
            do
            {
                iVar7 = IMOGAOCKBHD.GetLength(1);
                if ((0) < (iVar7))
                {
                    uVar19 = 0;
                    do
                    {
                        lVar20 = IMOGAOCKBHD.GetLength(1);
                        pUVar24 = IMOGAOCKBHD[uVar8, uVar19];
                        bVar5 = pUVar24 != null;
                        if (bVar5)
                        {
                            pGVar1 = pUVar24.EnemyTable;
                            uVar12 = pGVar1.Equals(new CharacterPlacementTableStr());
                            if (!uVar12)
                            {
                                iVar7 = pUVar24.EnemyTable.mCharacterTableID;
                                var local_1068_1 = new ChainSkillCheckData();
                                local_1068_1.mCharId = iVar7;
                                local_1068_1.mCharObj = new();
                                local_1068_1.mPlacementTable = pUVar24.EnemyTable;
                                this_03.Add(local_1068_1);
                                this_04.Add(pUVar24);
                                pUVar24.SetChainEnable(false);
                                pUVar24.SetChainDisable(false);
                            }
                        }
                        uVar19 = (uVar19) + (1);
                        iVar7 = IMOGAOCKBHD.GetLength(1);
                    } while ((uVar19) < (iVar7));
                }
                uVar8 = (uVar8) + (1);
                iVar7 = IMOGAOCKBHD.GetLength(0);
            } while ((uVar8) < (iVar7));
        }
        this_05 = new();
        iVar22 = 0;
        while (true)
        {
            iVar7 = this_03.Count;
            if ((iVar7) <= (iVar22))
            {
                break;
            }
            var local_1068 = this_03[iVar22];
            if ((0) < (local_1068.mPlacementTable.mUltimate_Transcendence_Level))
            {
                local_1068 = this_03[iVar22];
                GStack_1510 = this_03[iVar22];
                iVar7 = GStack_1510.mPlacementTable.mUltimate_Transcendence_Level;
                GStack_12b8 = this_03[iVar22];
                pLVar4 = GStack_12b8.mPlacementTable.mChainSkillLevelList;
                pLVar15 = new();
                pLVar15.AddRange(this_03);
                pLVar15.RemoveAt(iVar22);
                var in_x4 = new List<ChainSkillCheckData>();
                in_x4.AddRange(this_01);
                pLVar16 = new();
                pLVar16.AddRange(this_03);
                GStack_bb8 = local_1068;
                pLVar14 = UIUtilityClass.GetChainSkillDetail(GStack_bb8, iVar7, pLVar4, pLVar15, in_x4, pLVar16);
                if (((pLVar14) != (null)) && 0 < pLVar14.Count)
                {
                    this_05.AddRange(pLVar14);
                }
            }
            iVar22 = (iVar22) + (1);
        }
        pLVar14 = new();
        iVar22 = 0;
        while (true)
        {
            uVar8 = this_01.Count;
            if ((uVar8) <= (iVar22))
            {
                break;
            }
            var local_1068 = this_01[iVar22];
            if ((0) < (local_1068.mCharObj.mUltimate_transcendence_level))
            {
                local_1068 = this_01[iVar22];
                GStack_1510 = this_01[iVar22];
                iVar7 = GStack_1510.mCharObj.mUltimate_transcendence_level;
                GStack_12b8 = this_01[iVar22];
                pLVar4 = GStack_12b8.mCharObj.mChain_skill_level_list;
                pLVar15 = new();
                pLVar15.AddRange(this_01);
                pLVar15.RemoveAt(iVar22);
                var in_x4 = new List<ChainSkillCheckData>();
                in_x4.AddRange(this_03);
                pLVar16 = new();
                pLVar16.AddRange(this_01);
                GStack_df8 = local_1068;
                this_06 = UIUtilityClass.GetChainSkillDetail(GStack_df8, iVar7, pLVar4, pLVar15, in_x4, pLVar16);
                if (((this_06) != (null)) && 0 < this_06.Count)
                {
                    pLVar14.AddRange(this_06);
                }
            }
            iVar22 = (iVar22) + (1);
        }
        pDVar17 = this.GetChainSkillState(pLVar14, this_03, true);
        var local_1068_2 = pDVar17.GetEnumerator();
        var pOVar2 = local_1068_2;
        var e_my = pOVar2;
        while (true)
        {
            this_07 = pOVar2.MoveNext();
            if (!this_07)
            {
                break;
            }
            pUVar23 = this_02.Find((LGMPNDOONNL) =>
            {
                bool bVar1;
                CharacterObj GStack_408;

                GStack_408 = LGMPNDOONNL.mCharObj;
                var auStack_f0 = GStack_408;
                var auStack_660 = e_my.Current;
                var auStack_348 = auStack_660;
                var auStack_8b0 = auStack_348.Key;
                var auStack_af0 = auStack_8b0;
                var auStack_bb0 = auStack_af0.mCasterCharObj.mCharObj;
                bVar1 = auStack_f0.Equals(auStack_bb0);
                return bVar1;
            });
            bVar5 = pUVar23 != null;
            if (bVar5)
            {

                var local_1068_3 = pOVar2.Current;
                var auStack_7f8 = local_1068_3;
                var GStack_12b8_1 = auStack_7f8.Key;
                var charGroupId = GStack_12b8_1.mCharGroupId;
                bVar5 = this_02.Exists((LGMPNDOONNL) =>
                {
                    TableManager this_00;
                    CharacterTableStr GStack_1a8;
                    CharacterObj GStack_f0;

                    this_00 = TableManager.Instance;
                    GStack_f0 = LGMPNDOONNL.mCharObj;
                    GStack_1a8 = this_00.GetCharacterTable(GStack_f0.mID);
                    return (charGroupId) == (GStack_1a8.mCharacterGroupUID);
                });
                var GStack_1510_1 = pOVar2.Current;
                auStack_7f8 = GStack_1510_1;
                bVar6 = auStack_7f8.Value;
                pUVar23.SetChainEnable((bVar5) && (bVar6));
                local_1068_3 = pOVar2.Current;
                auStack_7f8 = local_1068_3;
                bVar6 = auStack_7f8.Value;
                pUVar23.SetChainDisable(!bVar6);
            }
        }
        pDVar17 = this.GetChainSkillState(this_05, this_01, false);
        local_1068_2 = pDVar17.GetEnumerator();
        pOVar2 = local_1068_2;
        var e_enemy = pOVar2;
        while (true)
        {
            do
            {
                uVar12 = pOVar2.MoveNext();
                if (!uVar12)
                {
                    return;
                }
                pUVar24 = this_04.Find((LGMPNDOONNL) =>
                {
                    bool bVar1;

                    var GStack_408 = LGMPNDOONNL.EnemyTable;
                    var auStack_f0 = GStack_408;
                    var auStack_660 = e_enemy.Current;
                    var auStack_348 = auStack_660;
                    var auStack_8b0 = auStack_348.Key;
                    var auStack_af0 = auStack_8b0;
                    var auStack_bb0 = auStack_af0.mCasterCharObj.mPlacementTable;
                    bVar1 = auStack_f0.Equals(auStack_bb0);
                    return bVar1;
                });
                bVar5 = pUVar24 != null;
            } while (!(bVar5));
            var local_1068_4 = pOVar2.Current;
            var auStack_7f8 = local_1068_4;
            var GStack_12b8_2 = auStack_7f8.Key;
            var charGroupId = GStack_12b8_2.mCharGroupId;
            bVar5 = this_04.Exists((LGMPNDOONNL) =>
            {
                TableManager this_00;
                CharacterTableStr GStack_e8;

                this_00 = TableManager.Instance;
                GStack_e8 = this_00.GetCharacterTable(LGMPNDOONNL.EnemyTable.mCharacterTableID);
                return (charGroupId) == (GStack_e8.mCharacterGroupUID);
            });
            var GStack_1510_2 = pOVar2.Current;
            auStack_7f8 = GStack_1510_2;
            bVar6 = auStack_7f8.Value;
            pUVar24.SetChainEnable((bVar5) && (bVar6));
            local_1068_4 = pOVar2.Current;
            auStack_7f8 = local_1068_4;
            bVar6 = auStack_7f8.Value;
            pUVar24.SetChainDisable(!bVar6);
        }
    }

    public Dictionary<ChainSkillDetail, bool> GetChainSkillState(List<ChainSkillDetail> EEOFFOBMNHM, List<ChainSkillCheckData> KJAPFKOGDJK, bool IMEFLDHKHPN)
    {
        short sVar1;
        int iVar2;
        bool bVar3;
        int iVar4;
        Dictionary<ChainSkillDetail, bool> this_00;
        TableManager pTVar5;
        List<int> INHKDHCDKFK;
        List<ChainSkillCheckData> KNGAFILMFOC;
        List<ChainSkillCheckData> JNIOIHKOCCN;
        int index;
        ChainSkillDetail GStack_2b0;

        this_00 = new();
        index = 0;
        while (true)
        {
            iVar4 = EEOFFOBMNHM.Count;
            if ((iVar4) <= (index))
            {
                return this_00;
            }
            if (IMEFLDHKHPN)
            {
                GStack_2b0 = EEOFFOBMNHM[index];
                INHKDHCDKFK = GStack_2b0.mCasterCharObj.mCharObj.mChain_skill_level_list;
                iVar4 = GStack_2b0.mCasterCharObj.mCharObj.mUltimate_transcendence_level;
                iVar2 = GStack_2b0.mCasterCharObj.mCharObj.mID;
                pTVar5 = TableManager.Instance;
                var auStack_500 = pTVar5.GetCharacterTable(iVar2);
                sVar1 = auStack_500.mCharacterGroupUID;
                KNGAFILMFOC = KJAPFKOGDJK;
                JNIOIHKOCCN = null;
            }
            else
            {
                GStack_2b0 = EEOFFOBMNHM[index];
                INHKDHCDKFK = GStack_2b0.mCasterCharObj.mPlacementTable.mChainSkillLevelList;
                iVar4 = GStack_2b0.mCasterCharObj.mPlacementTable.mUltimate_Transcendence_Level;
                iVar2 = GStack_2b0.mCasterCharObj.mPlacementTable.mCharacterTableID;
                pTVar5 = TableManager.Instance;
                var auStack_500 = pTVar5.GetCharacterTable(iVar2);
                sVar1 = auStack_500.mCharacterGroupUID;
                KNGAFILMFOC = null;
                JNIOIHKOCCN = KJAPFKOGDJK;
            }
            bVar3 = UIUtilityClass.IsIgnoreChainSkill(sVar1, iVar4, INHKDHCDKFK, KNGAFILMFOC, JNIOIHKOCCN);
            var auStack_500_1 = EEOFFOBMNHM[index];
            if ((this_00) == (null))
            {
                break;
            }
            GStack_2b0 = auStack_500_1;
            this_00.Add(GStack_2b0, !(bVar3));
            index = (index) + (1);
        }
        return new();
    }

    public void ShowOverlapPopup()
    {
        UIManager this_00;
        UI_Ready_Overlap this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Overlap) as UI_Ready_Overlap;
        this_01.Init(UI_Ready_Overlap.eMessageType.OVERLAP_CHAR, string.Empty);
        return;
    }

    public bool IsOverlapDirection(CharacterObj PFNNHDEAADG, List<CharacterObj> PLMKCJHJENF)
    {
        int iVar1;
        bool uVar4;
        GameInfo this_00;
        TableManager pTVar6;
        int index;
        CharacterTableStr GStack_2d8;

        uVar4 = PFNNHDEAADG.Equals(new CharacterObj());
        if (!uVar4)
        {
            this_00 = GameInfo.Instance;
            var auStack_218 = this_00.CurrentStage;
            if ((auStack_218.mRangeCharacterRestriction) != (0))
            {
                pTVar6 = TableManager.Instance;
                var auStack_218_1 = pTVar6.GetCharacterTable(PFNNHDEAADG.mID);
                index = 0;
                var iVar7 = 0;
                while (true)
                {
                    iVar1 = PLMKCJHJENF.Count;
                    if ((iVar1) <= (index))
                    {
                        break;
                    }
                    var auStack_120 = PLMKCJHJENF[index];
                    var GStack_2d8_1 = PFNNHDEAADG;
                    uVar4 = auStack_120.Equals(GStack_2d8_1);
                    if (!uVar4)
                    {
                        pTVar6 = TableManager.Instance;
                        var auStack_218_2 = PLMKCJHJENF[index];
                        GStack_2d8 = pTVar6.GetCharacterTable(auStack_218_2.mID);
                        if (((auStack_218_1.mAttackRangeTableID) == (GStack_2d8.mAttackRangeTableID)) && auStack_218.mRangeCharacterRestriction <= ++iVar7)
                        {
                            return true;
                        }
                    }
                    index = (index) + (1);
                }
            }
        }
        return false;
    }

    public List<ArrangedChar> GetArrangedInfo(UI_Ready_Arrangement_Slot_MyCharacter[,] NHEKCHJJJHP, CharacterObj OOFMJCEDAIO)
    {
        bool bVar2;
        bool bVar3;
        int iVar4;
        List<ArrangedChar> this_00;
        bool uVar8;
        UserInfo pUVar10;
        int lVar11;
        int uVar12;
        UI_Ready_Arrangement_Slot_MyCharacter x;
        int uVar14;
        CharacterObj GStack_850;

        this_00 = new();
        uVar14 = 0;
        do
        {
            iVar4 = NHEKCHJJJHP.GetLength(0);
            if ((iVar4) <= (uVar14))
            {
                return this_00;
            }
            uVar12 = 0;
            lVar11 = uVar14;
            while (true)
            {
                iVar4 = NHEKCHJJJHP.GetLength(1);
                if ((iVar4) <= (uVar12))
                {
                    break;
                }
                x = NHEKCHJJJHP[lVar11, uVar12];
                bVar2 = x != null;
                if (bVar2)
                {
                    var auStack_168 = NHEKCHJJJHP[lVar11, uVar12].mCharObj;
                    var auStack_228 = auStack_168;
                    uVar8 = auStack_228.Equals(new CharacterObj());
                    if (!uVar8)
                    {
                        auStack_168 = NHEKCHJJJHP[lVar11, uVar12].mCharObj;
                        if ((auStack_168.mChar_type) == (0))
                        {
                            GStack_850 = NHEKCHJJJHP[lVar11, uVar12].mCharObj;
                            iVar4 = GStack_850.mUID;
                            var auStack_4e0 = NHEKCHJJJHP[lVar11, uVar12].mCharObj;
                            auStack_228 = auStack_4e0;
                            var aGStack_5a0 = OOFMJCEDAIO;
                            bVar3 = auStack_228.Equals(aGStack_5a0);
                            var auStack_660 = NHEKCHJJJHP[lVar11, uVar12].mCharObj;
                            var auStack_168_1 = new ArrangedChar()
                            {
                                mX = uVar14,
                                mY = uVar12,
                                mCharUid = iVar4,
                                mCharObj = GStack_850,
                                mNexusObj = new(),
                                mIsFriend = auStack_660.mIsFriendChar,
                                mPartyTypeForBattleTool = 0,
                                mIsLeader = bVar3,
                                mIsNexus = false
                            };
                            auStack_168_1.mCharObj.mUID = iVar4;
                            this_00.Add(auStack_168_1);
                        }
                        else
                        {
                            auStack_168 = NHEKCHJJJHP[lVar11, uVar12].mCharObj;
                            if ((auStack_168.mChar_type) == EPvPCharacterType.NEXUS)
                            {
                                pUVar10 = UserInfo.Instance;
                                var aGStack_5a0 = pUVar10.mNexusObj;
                                iVar4 = aGStack_5a0.mUid;
                                var auStack_168_1 = new ArrangedChar()
                                {
                                    mX = uVar14,
                                    mY = uVar12,
                                    mCharUid = iVar4,
                                    mCharObj = new(),
                                    mNexusObj = aGStack_5a0,
                                    mIsFriend = false,
                                    mPartyTypeForBattleTool = 0,
                                    mIsLeader = false,
                                    mIsNexus = true
                                };
                                this_00.Add(auStack_168_1);
                            }
                        }
                    }
                }
                uVar12 = (uVar12) + (1);
            }
            uVar14 = (uVar14) + (1);
        } while (true);
    }

    public bool IsAllFriendChars(List<CharacterObj> IAJBENMNGCK)
    {
        int iVar1;
        int index;
        CharacterObj GStack_f0;
        index = 0;
        do
        {
            iVar1 = IAJBENMNGCK.Count;
            if ((iVar1) <= (index))
            {
                return true;
            }
            GStack_f0 = IAJBENMNGCK[index];
            index = (index) + (1);
        } while ((GStack_f0.mIsFriendChar) != (false));
        return false;
    }


}