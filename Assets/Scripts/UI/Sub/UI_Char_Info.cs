using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Info : BaseSubUI
{
    private UILabel GNJINHONFGN;
    private UILabel JNOCGLGJCKH;
    private UIProgressBar CMAHBDOBENA;
    private UILabel BCNEHLGKABM;
    private Dictionary<GameDefine.ECHAR_STAT_TYPE, Stat> HHDPGKGNDNH;
    private GameObject KNGPIPNDMKL;
    private GameObject BBMIHHJDODE;
    private GameObject NEFBLEOKKNM;
    private GameObject NFCAALGCAMN;
    private GameObject BDPEBNBKDPO;
    private GameObject PNDMPBHPCMJ;
    private UILabel GFGAADFGLEE;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private bool DKDAOMKNAOF;
    private UI_Char_Info_Btn_Collection_Effect JHLLCPPOHNF;

    public struct Stat
    {
        public UILabel mLbValue;
        public UILabel mLbPlus;
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;
        Dictionary<ECHAR_STAT_TYPE, Stat> pDVar6;
        GameObject pGVar8;
        UI_Char_Info_Btn_Collection_Effect pUVar9;
        UIButton pUVar11;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Exp/Btn_Exp/Plus");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Level/Label_Class");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.GNJINHONFGN = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Level/Label_data");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Level");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0125");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Exp/Gauge");
        var pUVar5_pb = pTVar1.GetComponent<UIProgressBar>();
        this.CMAHBDOBENA = pUVar5_pb;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Exp/Label_per");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.BCNEHLGKABM = pUVar2;
        pDVar6 = this.InitStats();
        this.HHDPGKGNDNH = pDVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Exp/Btn_Exp");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, ClickExp);
        pTVar1 = pUVar5.transform;
        pTVar1 = pTVar1.Find("Badge");
        pGVar8 = pTVar1.gameObject;
        this.BDPEBNBKDPO = pGVar8;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_setting/Btn_set");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, ClickSetting);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Skill");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, ClickSkill);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_User");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        EventDelegate.Set(pUVar5.onClick, ClickUser);
        this.InitStateIcon();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Skill/Label_skill");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0048");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Char_Info_Btn_Collection_Effect");
        pGVar8 = pTVar1.gameObject;
        pUVar9 = pGVar8.AddComponent<UI_Char_Info_Btn_Collection_Effect>();
        this.JHLLCPPOHNF = pUVar9;
        pUVar9.mEvent = CharCollectionEffectClick;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Char_Info_Btn_Conversion");
        pGVar8 = pTVar1.gameObject;
        this.PNDMPBHPCMJ = pGVar8;
        pUVar11 = pGVar8.GetComponent<UIButton>();
        EventDelegate.Set(pUVar11.onClick, ClickConversion);
        this.DKDAOMKNAOF = false;
        return;
    }

    public void InitStateIcon()
    {
        Transform pTVar1;
        UILabel this_00;
        GameObject pGVar2;
        UIEventTrigger pUVar3;
        Callback pEVar4;
        List<EventDelegate> pLVar5;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_setting/Tooltip/Label_data");
        this_00 = pTVar1.GetComponent<UILabel>();
        this.GFGAADFGLEE = this_00;
        pTVar1 = this_00.transform;
        pTVar1 = pTVar1.parent;
        pGVar2 = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_setting/Icon_Leader/On");
        pGVar2 = pTVar1.gameObject;
        this.KNGPIPNDMKL = pGVar2;
        pTVar1 = pGVar2.transform;
        pTVar1 = pTVar1.parent;
        pUVar3 = pTVar1.GetComponent<UIEventTrigger>();
        pLVar5 = pUVar3.onPress;
        EventDelegate.Set(pLVar5, () =>
        {
            TableManager this_00;
            string BGJPPJGAGKJ;

            this_00 = TableManager.Instance;
            BGJPPJGAGKJ = this_00.GetDescription("guardianmanage_0231");
            this.ShowTooltip(BGJPPJGAGKJ);
            return;
        });
        pLVar5 = pUVar3.onRelease;
        EventDelegate.Set(pLVar5, this.OffTooltip);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_setting/Icon_Lock/On");
        pGVar2 = pTVar1.gameObject;
        this.BBMIHHJDODE = pGVar2;
        pTVar1 = pGVar2.transform;
        pTVar1 = pTVar1.parent;
        pUVar3 = pTVar1.GetComponent<UIEventTrigger>();
        pLVar5 = pUVar3.onPress;
        EventDelegate.Set(pLVar5, () =>
        {
            TableManager this_00;
            string BGJPPJGAGKJ;

            this_00 = TableManager.Instance;
            BGJPPJGAGKJ = this_00.GetDescription("guardianmanage_0232");
            this.ShowTooltip(BGJPPJGAGKJ);
            return;
        });
        pLVar5 = pUVar3.onRelease;
        EventDelegate.Set(pLVar5, this.OffTooltip);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_setting/Icon_Defence/On");
        pGVar2 = pTVar1.gameObject;
        this.NEFBLEOKKNM = pGVar2;
        pTVar1 = pGVar2.transform;
        pTVar1 = pTVar1.parent;
        pUVar3 = pTVar1.GetComponent<UIEventTrigger>();
        pLVar5 = pUVar3.onPress;
        EventDelegate.Set(pLVar5, () =>
        {
            TableManager this_00;
            string BGJPPJGAGKJ;

            this_00 = TableManager.Instance;
            BGJPPJGAGKJ = this_00.GetDescription("guardianmanage_0233");
            this.ShowTooltip(BGJPPJGAGKJ);
            return;
        });
        pLVar5 = pUVar3.onRelease;
        EventDelegate.Set(pLVar5, this.OffTooltip);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_setting/Icon_Lobby/On");
        pGVar2 = pTVar1.gameObject;
        this.NFCAALGCAMN = pGVar2;
        pTVar1 = pGVar2.transform;
        pTVar1 = pTVar1.parent;
        pUVar3 = pTVar1.GetComponent<UIEventTrigger>();
        if ((pUVar3) != (null))
        {
            pLVar5 = pUVar3.onPress;
            EventDelegate.Set(pLVar5, () =>
            {
                TableManager this_00;
                string BGJPPJGAGKJ;

                this_00 = TableManager.Instance;
                BGJPPJGAGKJ = this_00.GetDescription("guardianmanage_0234");
                this.ShowTooltip(BGJPPJGAGKJ);
                return;
            });
            pLVar5 = pUVar3.onRelease;
            EventDelegate.Set(pLVar5, this.OffTooltip);
            return;
        }
    }

    public void CharCollectionEffectClick()
    {
        UIManager this_00;
        UI_Collection_Effect_Popup_Cha this_01;
        GameObject pGVar3;
        Transform pTVar4;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Effect_Popup_Cha) as UI_Collection_Effect_Popup_Cha;
        var auStack_1d0 = this.FHKHNNOKAMK;
        var auStack_110 = auStack_1d0;
        this_01.CollectionEffectSetting(auStack_110);
        pGVar3 = this_01.gameObject;
        pGVar3.SetActive(false);
        if ((this.JHLLCPPOHNF) != (null))
        {
            pTVar4 = this.JHLLCPPOHNF.transform;
            if ((pTVar4) != (null))
            {
                pTVar4 = pTVar4.Find("Popup_Position");
                this_01.PositionSetting(pTVar4);
                pGVar3 = this_01.gameObject;
                this.StartCoroutine("PopupActive", pGVar3);
                return;
            }
        }
    }

    public void ClickConversion()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Char_Conversion_Popup);
        return;
    }

    public void ClickExp()
    {
        bool bVar2;
        TableManager pTVar3;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIManager this_01;
        UI_Char_Levelup this_02;
        CharacterObj GStack_1c0;

        pTVar3 = TableManager.Instance;
        bVar2 = pTVar3.IsBlockedFunctionControl("CharExp");
        if (bVar2)
        {
            this_00 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            NIALLLEJJJA = pTVar3.GetDescription("common_msg0052");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        }
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Char_Levelup) as UI_Char_Levelup;
        var auStack_100 = this.FHKHNNOKAMK;
        GStack_1c0 = auStack_100;
        this_02.SetData(GStack_1c0);
        return;
    }

    public void ClickSetting()
    {
        UIManager this_00;
        UI_Char_SettingPopup this_01;
        CharacterObj GStack_1b0;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Char_SettingPopup) as UI_Char_SettingPopup;
        var auStack_f0 = this.FHKHNNOKAMK;
        GStack_1b0 = auStack_f0;
        this_01.SetData(GStack_1b0);
        return;
    }

    public void ClickSkill()
    {
        UIManager this_00;
        UI_Char_Skill this_01;
        CharacterObj GStack_1b0;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Char_Skill) as UI_Char_Skill;
        var auStack_f0 = this.FHKHNNOKAMK;
        GStack_1b0 = auStack_f0;
        this_01.SetData(GStack_1b0);
        return;
    }

    public void ClickUser()
    {
        TableManager this_00;
        UIManager this_01;
        UI_Collection_Forum_Popup this_02;
        CharacterTableStr GStack_318;

        if ((this.DKDAOMKNAOF) == (false))
        {
            this.DKDAOMKNAOF = true;
            this_00 = TableManager.Instance;
            var GStack_1a8 = this_00.GetCharacterTable(this.FHKHNNOKAMK.mID);
            var auStack_f0 = GStack_1a8;
            this_01 = UIManager.Instance;
            this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Forum_Popup) as UI_Collection_Forum_Popup;
            var auStack_260 = auStack_f0;
            GStack_318 = auStack_260;
            this_02.Set(GStack_318, () => this.DKDAOMKNAOF = false);
        }
        return;
    }

    public Dictionary<ECHAR_STAT_TYPE, Stat> InitStats()
    {
        Dictionary<ECHAR_STAT_TYPE, Stat> this_00;
        Transform pTVar1;
        string pSVar3;
        UILabel pUVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        int uVar7;
        Stat UVar8;
        int uStack_68;
        int uStack_64;

        this_00 = new();
        uVar7 = 1;
        var key = ECHAR_STAT_TYPE.ATTACK;
        do
        {
            pTVar1 = this.transform;
            uStack_64 = uVar7;
            pSVar3 = UtilityClass.StrFormat("Group_Stat/Group_stat/Label_stat{0}/Label_data", uStack_64);
            pTVar1 = pTVar1.Find(pSVar3);
            pUVar4 = pTVar1.GetComponent<UILabel>();
            pTVar1 = this.transform;
            uStack_68 = uVar7;
            pSVar3 = UtilityClass.StrFormat("Group_Stat/Group_stat/Label_stat{0}/Label_plus", uStack_68);
            pTVar1 = pTVar1.Find(pSVar3);
            pUVar5 = pTVar1.GetComponent<UILabel>();
            UVar8.mLbPlus = pUVar5;
            UVar8.mLbValue = pUVar4;
            this_00.Add(key, UVar8);
            key = (key) + (1);
            uVar7 = (int)key;
        } while ((uVar7) < (9));
        UVar8 = this_00[ECHAR_STAT_TYPE.ATTACK];
        pTVar1 = UVar8.mLbValue.transform;
        pTVar1 = pTVar1.parent;
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar3 = pTVar6.GetDescription("common1001");
        pUVar4.text = pSVar3;
        UVar8 = this_00[ECHAR_STAT_TYPE.DEFENSE];
        pTVar1 = UVar8.mLbValue.transform;
        pTVar1 = pTVar1.parent;
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar3 = pTVar6.GetDescription("common1002");
        pUVar4.text = pSVar3;
        UVar8 = this_00[ECHAR_STAT_TYPE.COOP_ATTACK];
        pTVar1 = UVar8.mLbValue.transform;
        pTVar1 = pTVar1.parent;
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar3 = pTVar6.GetDescription("common1003");
        pUVar4.text = pSVar3;
        UVar8 = this_00[ECHAR_STAT_TYPE.HP];
        pTVar1 = UVar8.mLbValue.transform;
        pTVar1 = pTVar1.parent;
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar3 = pTVar6.GetDescription("common1004");
        pUVar4.text = pSVar3;
        UVar8 = this_00[ECHAR_STAT_TYPE.CRITICAL_HIT];
        pTVar1 = UVar8.mLbValue.transform;
        pTVar1 = pTVar1.parent;
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar3 = pTVar6.GetDescription("common1005");
        pUVar4.text = pSVar3;
        UVar8 = this_00[ECHAR_STAT_TYPE.CRITICAL_DAMAGE];
        pTVar1 = UVar8.mLbValue.transform;
        pTVar1 = pTVar1.parent;
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar3 = pTVar6.GetDescription("common1006");
        pUVar4.text = pSVar3;
        UVar8 = this_00[ECHAR_STAT_TYPE.SPELL_HIT];
        pTVar1 = UVar8.mLbValue.transform;
        pTVar1 = pTVar1.parent;
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar3 = pTVar6.GetDescription("common1007");
        pUVar4.text = pSVar3;
        UVar8 = this_00[ECHAR_STAT_TYPE.SPELL_RESISTANCE];
        pTVar1 = UVar8.mLbValue.transform;
        pTVar1 = pTVar1.parent;
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar3 = pTVar6.GetDescription("common1008");
        pUVar4.text = pSVar3;
        return this_00;
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        byte bVar2;
        bool bVar3;
        int iVar4;
        TableManager pTVar5;
        string pSVar7;
        UserInfo this_00;
        UIManager pUVar8;
        UI_Char_Skill this_01;
        UI_Char_Levelup this_02;
        UIProgressBar this_03;
        GameObject pGVar13;
        UI_Char_Info_Btn_Collection_Effect this_04;
        UILabel pUVar14;
        float LNENGBAHBKI;
        CharacterObj GStack_5b0;
        CharacterObj GStack_4f0;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        pTVar5 = TableManager.Instance;
        var GStack_128 = pTVar5.GetCharacterTable(EANLOPNHBIE.mID);
        pUVar14 = this.JNOCGLGJCKH;
        var local_430 = EANLOPNHBIE;
        var GStack_1e8 = local_430;
        var local_68 = UIUtilityClass.GetCharMaxLv(GStack_1e8);
        pSVar7 = UtilityClass.StrFormat_1("{0}/{1}", EANLOPNHBIE.mLevel, local_68);
        pUVar14.text = pSVar7;
        pUVar14 = this.GNJINHONFGN;
        pSVar7 = UIUtilityClass.GetCharStatType(GStack_128.mCharacterStatType);
        pUVar14.text = pSVar7;
        iVar1 = EANLOPNHBIE.mLevel;
        var GStack_2a8 = EANLOPNHBIE;
        iVar4 = UIUtilityClass.GetCharMaxLv(GStack_2a8);
        if ((iVar1) == (iVar4))
        {
            this.BCNEHLGKABM.text = "100%";
            this_03 = this.CMAHBDOBENA;
            LNENGBAHBKI = 1.0f;
        }
        else
        {
            pTVar5 = TableManager.Instance;
            iVar4 = pTVar5.GetNeedExp(EANLOPNHBIE.mID, EANLOPNHBIE.mLevel);
            if ((iVar4) == (0))
            {
                LNENGBAHBKI = 1.0f;
            }
            else
            {
                LNENGBAHBKI = (EANLOPNHBIE.mExp) / ((float)iVar4);
            }
            pUVar14 = this.BCNEHLGKABM;
            var local_430_4 = Mathf.Max(0.0f, ((LNENGBAHBKI) * (100.0f)) + (-(0.05f)));
            pSVar7 = UtilityClass.StrFormat("{0:F1}%", local_430_4);
            pUVar14.text = pSVar7;
            this_03 = this.CMAHBDOBENA;
        }
        this_03.value = LNENGBAHBKI;
        iVar4 = this.GetLvUpItemCount();
        pGVar13 = this.BDPEBNBKDPO;
        UtilityClass.SetActiveSafe(pGVar13, (0) < (iVar4));
        var GStack_368 = EANLOPNHBIE;
        this.SetStats(GStack_368);
        pGVar13 = this.KNGPIPNDMKL;
        iVar1 = EANLOPNHBIE.mUID;
        this_00 = UserInfo.Instance;
        var local_430_1 = this_00.UserInfoObj;
        UtilityClass.SetActiveSafe(pGVar13, (iVar1) == (local_430_1.mRepresentative));
        UtilityClass.SetActiveSafe(this.BBMIHHJDODE, (EANLOPNHBIE.mIs_lock) != (false));
        pGVar13 = this.NEFBLEOKKNM;
        if ((EANLOPNHBIE.mBattle_deck) == (false))
        {
            bVar3 = (EANLOPNHBIE.mGuild_battle_deck) != (false);
        }
        else
        {
            bVar3 = true;
        }
        UtilityClass.SetActiveSafe(pGVar13, bVar3);
        pGVar13 = this.NFCAALGCAMN;
        iVar1 = EANLOPNHBIE.mLobbyCharNum;
        UtilityClass.SetActiveSafe(pGVar13, (0) < (iVar1));
        pUVar8 = UIManager.Instance;
        this_01 = pUVar8.GetSubUI(UIManager.eSUB_UI.UI_Char_Skill) as UI_Char_Skill;
        bVar3 = this_01 != null;
        if (bVar3)
        {
            local_430 = EANLOPNHBIE;
            GStack_4f0 = local_430;
            this_01.SetData(GStack_4f0);
        }
        pUVar8 = UIManager.Instance;
        if ((pUVar8) != (null))
        {
            this_02 = pUVar8.GetSubUI(UIManager.eSUB_UI.UI_Char_Levelup) as UI_Char_Levelup;
            bVar3 = this_02 != null;
            if (bVar3)
            {
                local_430 = EANLOPNHBIE;
                GStack_5b0 = local_430;
                this_02.SetData(GStack_5b0);
            }
            this_04 = this.JHLLCPPOHNF;
            if ((GStack_128.mMaterial_type) == (0))
            {
                iVar4 = EANLOPNHBIE.mDirectionList.Count;
                this_04.MedalShow(iVar4);
                pGVar13 = this.JHLLCPPOHNF.gameObject;
                bVar3 = true;
            }
            else
            {
                pGVar13 = this_04.gameObject;
                bVar3 = false;
            }
            pGVar13.SetActive(bVar3);
            pGVar13 = this.PNDMPBHPCMJ;
            UtilityClass.SetActiveSafe(pGVar13, ((GStack_128.mCombination) != (1)) && ((GStack_128.mMaterial_type == 0 && GStack_128.mLegendType == 0) && ((2) < (GStack_128.mBorn_grade))));
            return;
        }
    }

    public IEnumerator PopupActive(GameObject gobjPopup)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        WaitForSeconds this_00;
        GameObject this_01;
        GameObject x;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                x = gobjPopup;
                bVar1 = x != null;
                if (bVar1)
                {
                    this_01 = gobjPopup.gameObject;
                    this_01.SetActive(true);
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = new(0.2f);
                HNDLHAEMIJF = this_00;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public int GetLvUpItemCount()
    {
        int[] array;
        UserInfo this_00;
        ItemObj GVar2;
        int iVar3;
        int uVar4;

        array = new int[4] { 101, 102, 103, 104 };
        uVar4 = 0;
        iVar3 = 0;
        while (true)
        {
            if ((array.Length) <= (uVar4))
            {
                break;
            }
            this_00 = UserInfo.Instance;
            GVar2 = this_00.GetItemObj(array[uVar4]);
            iVar3 = (iVar3) + (GVar2.mCount);
            uVar4 = (uVar4) + (1);
        }
        return iVar3;
    }

    public void OffTooltip()
    {
        Transform pTVar1;
        GameObject BGPFPBHEKJL;

        pTVar1 = this.GFGAADFGLEE.transform;
        pTVar1 = pTVar1.parent;
        BGPFPBHEKJL = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void SetStats(CharacterObj EANLOPNHBIE)
    {
        ECHARACTER_STAT_TYPE FMDDJCAMENP;
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        UserInfo pUVar6;
        List<EquipmentObj> pLVar7;

        iVar2 = EANLOPNHBIE.mID;
        iVar3 = EANLOPNHBIE.mLevel;
        iVar4 = EANLOPNHBIE.mEnchant_level;
        iVar1 = EANLOPNHBIE.mUltimate_transcendence_level;
        var local_100 = UtilityClass.GetStat_Normal(iVar2, iVar3, iVar4, iVar1);
        iVar2 = EANLOPNHBIE.mID;
        iVar3 = EANLOPNHBIE.mLevel;
        iVar4 = EANLOPNHBIE.mEnchant_level;
        pUVar6 = UserInfo.Instance;
        pLVar7 = pUVar6.GetInstalledEquips(EANLOPNHBIE.mUID);
        var local_1a0 = UtilityClass.GetStat_Equip(iVar2, iVar3, iVar4, pLVar7, EANLOPNHBIE.mUltimate_transcendence_level);
        iVar2 = EANLOPNHBIE.mID;
        iVar3 = EANLOPNHBIE.mLevel;
        iVar4 = EANLOPNHBIE.mEnchant_level;
        pUVar6 = UserInfo.Instance;
        pLVar7 = pUVar6.GetInstalledEquips(EANLOPNHBIE.mUID);
        var local_240 = UtilityClass.GetStat_Set(iVar2, iVar3, iVar4, pLVar7, EANLOPNHBIE.mUltimate_transcendence_level);
        iVar2 = EANLOPNHBIE.mID;
        iVar3 = EANLOPNHBIE.mLevel;
        iVar4 = EANLOPNHBIE.mEnchant_level;
        pUVar6 = UserInfo.Instance;
        var auStack_300 = EANLOPNHBIE;
        var GStack_3c0 = auStack_300;
        FMDDJCAMENP = pUVar6.GetCollectionEffectStat(GStack_3c0);
        iVar1 = EANLOPNHBIE.mDirectionList.Count;
        var local_460 = UtilityClass.GetStat_Collection(iVar2, iVar3, iVar4, FMDDJCAMENP, iVar1, EANLOPNHBIE.mUltimate_transcendence_level);
        iVar2 = EANLOPNHBIE.mID;
        iVar3 = EANLOPNHBIE.mLevel;
        iVar4 = EANLOPNHBIE.mEnchant_level;
        var local_488 = Inlined.FUN_01a25344(EANLOPNHBIE);
        var local_550 = local_488;
        var local_528 = UtilityClass.GetStat_Costume(iVar2, iVar3, iVar4, local_550, EANLOPNHBIE.mUltimate_transcendence_level);
        var value_00 = local_100.mAttackValue;
        iVar2 = (value_00);
        var value_01 = local_1a0.mAttackValue;
        iVar3 = (value_01);
        var value_02 = local_240.mAttackValue;
        iVar4 = (value_02);
        iVar1 = (local_460.mAttackValue);
        iVar5 = (local_528.mAttackValue);
        this.SetStat(ECHAR_STAT_TYPE.ATTACK, iVar2, (iVar4) + ((iVar3) + ((iVar1) + (iVar5))));
        value_00 = local_100.mDefenseValue;
        iVar2 = (value_00);
        value_01 = local_1a0.mDefenseValue;
        iVar3 = (value_01);
        value_02 = local_240.mDefenseValue;
        iVar4 = (value_02);
        iVar1 = (local_460.mDefenseValue);
        iVar5 = (local_528.mDefenseValue);
        this.SetStat(ECHAR_STAT_TYPE.DEFENSE, iVar2, (iVar4) + ((iVar3) + ((iVar1) + (iVar5))));
        value_00 = local_100.mHPValue;
        iVar2 = (value_00);
        value_01 = local_1a0.mHPValue;
        iVar3 = (value_01);
        value_02 = local_240.mHPValue;
        iVar4 = (value_02);
        iVar1 = (local_460.mHPValue);
        iVar5 = (local_528.mHPValue);
        this.SetStat(ECHAR_STAT_TYPE.HP, iVar2, (iVar4) + ((iVar3) + ((iVar1) + (iVar5))));
        value_00 = local_100.mCoopAttackValue;
        iVar2 = (value_00);
        value_01 = local_1a0.mCoopAttackValue;
        iVar3 = (value_01);
        value_02 = local_240.mCoopAttackValue;
        iVar4 = (value_02);
        iVar1 = (local_460.mCoopAttackValue);
        iVar5 = (local_528.mCoopAttackValue);
        this.SetStat(ECHAR_STAT_TYPE.COOP_ATTACK, iVar2, (iVar4) + ((iVar3) + ((iVar1) + (iVar5))));
        value_00 = local_100.mCriticalRate;
        iVar2 = (value_00);
        value_01 = local_1a0.mCriticalRate;
        iVar3 = (value_01);
        value_02 = local_240.mCriticalRate;
        iVar4 = (value_02);
        iVar1 = (local_460.mCriticalRate);
        iVar5 = (local_528.mCriticalRate);
        this.SetStat(ECHAR_STAT_TYPE.CRITICAL_HIT, iVar2, (iVar4) + ((iVar3) + ((iVar1) + (iVar5))));
        value_00 = local_100.mCriticalDamageRate;
        iVar2 = (value_00);
        value_01 = local_1a0.mCriticalDamageRate;
        iVar3 = (value_01);
        value_02 = local_240.mCriticalDamageRate;
        iVar4 = (value_02);
        iVar1 = (local_460.mCriticalDamageRate);
        iVar5 = (local_528.mCriticalDamageRate);
        this.SetStat(ECHAR_STAT_TYPE.CRITICAL_DAMAGE, iVar2, (iVar4) + ((iVar3) + ((iVar1) + (iVar5))));
        value_00 = local_100.mSpellHitRate;
        iVar2 = (value_00);
        value_01 = local_1a0.mSpellHitRate;
        iVar3 = (value_01);
        value_02 = local_240.mSpellHitRate;
        iVar4 = (value_02);
        iVar1 = (local_460.mSpellHitRate);
        iVar5 = (local_528.mSpellHitRate);
        this.SetStat(ECHAR_STAT_TYPE.SPELL_HIT, iVar2, (iVar4) + ((iVar3) + ((iVar1) + (iVar5))));
        value_00 = local_100.mSpellResistanceRate;
        iVar2 = (value_00);
        value_01 = local_1a0.mSpellResistanceRate;
        iVar3 = (value_01);
        value_02 = local_240.mSpellResistanceRate;
        iVar4 = (value_02);
        iVar1 = (local_460.mSpellResistanceRate);
        iVar5 = (local_528.mSpellResistanceRate);
        this.SetStat(ECHAR_STAT_TYPE.SPELL_RESISTANCE, iVar2, (iVar4) + ((iVar3) + ((iVar1) + (iVar5))));
        return;
    }

    public void SetStat(GameDefine.ECHAR_STAT_TYPE HFGKJGGEGHD, int GJFGDJHLAGM, int KPHHHLLIGFF)
    {
        Color LNENGBAHBKI;
        string pSVar1;
        UILabel this_00;
        Stat UVar2;
        Color local_80;

        UVar2 = this.HHDPGKGNDNH[HFGKJGGEGHD];
        pSVar1 = UIUtilityClass.GetDescription_StatValue(HFGKJGGEGHD, GJFGDJHLAGM);
        if ((UVar2.mLbValue) != (null))
        {
            UVar2.mLbValue.text = pSVar1;
            if ((KPHHHLLIGFF) == (0))
            {
                UVar2 = this.HHDPGKGNDNH[HFGKJGGEGHD];
                this_00 = UVar2.mLbPlus;
                pSVar1 = string.Empty;
            }
            else
            {
                if ((HFGKJGGEGHD == ECHAR_STAT_TYPE.CRITICAL_HIT) && ((99) < ((KPHHHLLIGFF) + (GJFGDJHLAGM))))
                {
                    local_80 = new(1.0f, 0.7254902f, 0.0f);
                    KPHHHLLIGFF = (100) - (GJFGDJHLAGM);
                }
                else
                {
                    local_80 = new(0.6235294f, 0.9490196f, 0.0f);
                }
                UVar2 = this.HHDPGKGNDNH[HFGKJGGEGHD];
                LNENGBAHBKI.b = local_80.b;
                LNENGBAHBKI.a = local_80.a;
                LNENGBAHBKI.r = local_80.r;
                LNENGBAHBKI.g = local_80.g;
                UVar2.mLbPlus.color = LNENGBAHBKI;
                UVar2 = this.HHDPGKGNDNH[HFGKJGGEGHD];
                this_00 = UVar2.mLbPlus;
                pSVar1 = UIUtilityClass.GetDescription_StatValue(HFGKJGGEGHD, KPHHHLLIGFF);
                pSVar1 = UtilityClass.StrFormat("+{0}  ", pSVar1);
            }
            this_00.text = pSVar1;
            return;
        }
    }

    public void ShowTooltip(string BGJPPJGAGKJ)
    {
        Transform pTVar1;
        GameObject BGPFPBHEKJL;
        pTVar1 = this.GFGAADFGLEE.transform;
        pTVar1 = pTVar1.parent;
        BGPFPBHEKJL = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this.GFGAADFGLEE.text = BGJPPJGAGKJ;
        return;
    }
}