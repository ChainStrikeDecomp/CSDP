using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UI_Char_Info_Btn_Collection_Effect;

public class UI_Goodwill_Char_Info : BaseSubUI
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
        GameObject this_00;
        UI_Char_Info_Btn_Collection_Effect pUVar8;
        List<EventDelegate> pLVar9;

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
        var pUVar5_00 = pTVar1.GetComponent<UIProgressBar>();
        this.CMAHBDOBENA = pUVar5_00;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Exp/Label_per");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.BCNEHLGKABM = pUVar2;
        pDVar6 = this.InitStats();
        this.HHDPGKGNDNH = pDVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Exp/Btn_Exp");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar5.onClick;
        EventDelegate.Set(pLVar9, this.ClickExp);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_setting/Btn_set");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar5.onClick;
        EventDelegate.Set(pLVar9, this.ClickSetting);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Skill");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar5.onClick;
        EventDelegate.Set(pLVar9, this.ClickSkill);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_User");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar5.onClick;
        EventDelegate.Set(pLVar9, this.ClickUser);
        this.InitStateIcon();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Skill/Label_skill");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0048");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Goodwill_Char_Info_Btn_Collection_Effect");
        this_00 = pTVar1.gameObject;
        pUVar8 = this_00.AddComponent<UI_Char_Info_Btn_Collection_Effect>();
        this.JHLLCPPOHNF = pUVar8;
        pUVar8.mEvent = this.CharCollectionEffectClick;
        this.DKDAOMKNAOF = false;
        return;
    }

    public void InitStateIcon()
    {
        Transform pTVar1;
        UILabel this_00;
        GameObject pGVar2;
        UIEventTrigger pUVar3;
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
        CharacterTableStr GStack_1a8;

        if ((this.DKDAOMKNAOF) == (false))
        {
            this.DKDAOMKNAOF = true;
            this_00 = TableManager.Instance;
            GStack_1a8 = this_00.GetCharacterTable(this.FHKHNNOKAMK.mID);
            var auStack_f0 = GStack_1a8;
            this_01 = UIManager.Instance;
            this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Forum_Popup) as UI_Collection_Forum_Popup;
            var auStack_260 = auStack_f0;
            GStack_318 = auStack_260;
            this_02.Set(GStack_318, () =>
            {
                this.DKDAOMKNAOF = false;
                return;
            });
        }
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        bool bVar3;
        int iVar4;
        TableManager pTVar5;
        string pSVar7;
        UserInfo this_00;
        UIManager pUVar8;
        UI_Char_Skill this_01;
        UI_Char_Levelup this_02;
        UIProgressBar this_03;
        GameObject pGVar12;
        UI_Char_Info_Btn_Collection_Effect this_04;
        UILabel pUVar13;
        float LNENGBAHBKI;
        CharacterObj GStack_5b0;
        CharacterObj GStack_4f0;
        int iStack_38c;
        CharacterObj GStack_368;
        CharacterObj GStack_2a8;
        CharacterObj GStack_1e8;
        CharacterTableStr GStack_128;
        int iStack_68;
        int iStack_64;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        pTVar5 = TableManager.Instance;
        GStack_128 = pTVar5.GetCharacterTable(EANLOPNHBIE.mID);
        pUVar13 = this.JNOCGLGJCKH;
        iStack_64 = EANLOPNHBIE.mLevel;
        GStack_1e8 = EANLOPNHBIE;
        iStack_68 = UIUtilityClass.GetCharMaxLv(GStack_1e8);
        pSVar7 = UtilityClass.StrFormat_1("{0}/{1}", iStack_64, iStack_68);
        pUVar13.text = pSVar7;
        pUVar13 = this.GNJINHONFGN;
        pSVar7 = UIUtilityClass.GetCharStatType(GStack_128.mCharacterStatType);
        pUVar13.text = pSVar7;
        iVar1 = EANLOPNHBIE.mLevel;
        GStack_2a8 = EANLOPNHBIE;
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
            pUVar13 = this.BCNEHLGKABM;
            pSVar7 = UtilityClass.StrFormat("{0:F1}%", (LNENGBAHBKI) * (100.0f));
            pUVar13.text = pSVar7;
            this_03 = this.CMAHBDOBENA;
        }
        this_03.value = LNENGBAHBKI;
        GStack_368 = EANLOPNHBIE;
        this.SetStats(GStack_368);
        pGVar12 = this.KNGPIPNDMKL;
        iVar1 = EANLOPNHBIE.mUID;
        this_00 = UserInfo.Instance;
        var auStack_430 = this_00.UserInfoObj;
        UtilityClass.SetActiveSafe(pGVar12, (iVar1) == (auStack_430.mRepresentative));
        UtilityClass.SetActiveSafe(this.BBMIHHJDODE, (EANLOPNHBIE.mIs_lock) != (false));
        pGVar12 = this.NEFBLEOKKNM;
        if ((EANLOPNHBIE.mBattle_deck) == (false))
        {
            bVar3 = (EANLOPNHBIE.mGuild_battle_deck) != (false);
        }
        else
        {
            bVar3 = true;
        }
        UtilityClass.SetActiveSafe(pGVar12, bVar3);
        pGVar12 = this.NFCAALGCAMN;
        iVar1 = EANLOPNHBIE.mLobbyCharNum;
        UtilityClass.SetActiveSafe(pGVar12, (0) < (iVar1));
        pUVar8 = UIManager.Instance;
        if ((pUVar8) != (null))
        {
            this_01 = pUVar8.GetSubUI(UIManager.eSUB_UI.UI_Char_Skill) as UI_Char_Skill;
            bVar3 = this_01 != null;
            if (bVar3)
            {
                GStack_4f0 = EANLOPNHBIE;
                this_01.SetData(GStack_4f0);
            }
            pUVar8 = UIManager.Instance;
            this_02 = pUVar8.GetSubUI(UIManager.eSUB_UI.UI_Char_Levelup) as UI_Char_Levelup;
            bVar3 = this_02 != null;
            if (bVar3)
            {
                GStack_5b0 = EANLOPNHBIE;
                this_02.SetData(GStack_5b0);
            }
            this_04 = this.JHLLCPPOHNF;
            if ((GStack_128.mMaterial_type) == (0))
            {
                iVar4 = EANLOPNHBIE.mDirectionList.Count;
                this_04.MedalShow(iVar4);
                pGVar12 = this.JHLLCPPOHNF.gameObject;
                bVar3 = true;
            }
            else
            {
                pGVar12 = this_04.gameObject;
                bVar3 = false;
            }
            pGVar12.SetActive(bVar3);
            return;
        }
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
        ECHAR_STAT_TYPE key = ECHAR_STAT_TYPE.ATTACK;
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

    public void ClickExp()
    {
        UIManager this_00;
        UI_Char_Levelup this_01;
        CharacterObj GStack_1b0;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Char_Levelup) as UI_Char_Levelup;
        var auStack_f0 = this.FHKHNNOKAMK;
        GStack_1b0 = auStack_f0;
        this_01.SetData(GStack_1b0);
        return;
    }

    public void CharCollectionEffectClick()
    {
        UIManager this_00;
        UI_Collection_Effect_Popup this_01;
        GameObject pGVar3;
        Transform pTVar4;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Effect_Popup) as UI_Collection_Effect_Popup;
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
        var auStack_100 = UtilityClass.GetStat_Normal(iVar2, iVar3, iVar4, iVar1);
        iVar2 = EANLOPNHBIE.mID;
        iVar3 = EANLOPNHBIE.mLevel;
        iVar4 = EANLOPNHBIE.mEnchant_level;
        pUVar6 = UserInfo.Instance;
        pLVar7 = pUVar6.GetInstalledEquips(EANLOPNHBIE.mUID);
        var auStack_1a0 = UtilityClass.GetStat_Equip(iVar2, iVar3, iVar4, pLVar7, EANLOPNHBIE.mUltimate_transcendence_level);
        iVar2 = EANLOPNHBIE.mID;
        iVar3 = EANLOPNHBIE.mLevel;
        iVar4 = EANLOPNHBIE.mEnchant_level;
        pUVar6 = UserInfo.Instance;
        pLVar7 = pUVar6.GetInstalledEquips(EANLOPNHBIE.mUID);
        var auStack_240 = UtilityClass.GetStat_Set(iVar2, iVar3, iVar4, pLVar7, EANLOPNHBIE.mUltimate_transcendence_level);
        iVar2 = EANLOPNHBIE.mID;
        iVar3 = EANLOPNHBIE.mLevel;
        iVar4 = EANLOPNHBIE.mEnchant_level;
        pUVar6 = UserInfo.Instance;
        var auStack_300 = EANLOPNHBIE;
        var GStack_3c0 = auStack_300;
        FMDDJCAMENP = pUVar6.GetCollectionEffectStat(GStack_3c0);
        iVar1 = EANLOPNHBIE.mDirectionList.Count;
        var auStack_460 = UtilityClass.GetStat_Collection(iVar2, iVar3, iVar4, FMDDJCAMENP, iVar1, EANLOPNHBIE.mUltimate_transcendence_level);
        iVar2 = EANLOPNHBIE.mID;
        iVar3 = EANLOPNHBIE.mLevel;
        iVar4 = EANLOPNHBIE.mEnchant_level;
        var auStack_488 = Inlined.FUN_01a25344(EANLOPNHBIE);
        var auStack_550 = auStack_488;
        var auStack_528 = UtilityClass.GetStat_Costume(iVar2, iVar3, iVar4, auStack_550, EANLOPNHBIE.mUltimate_transcendence_level);
        iVar2 = auStack_100.mAttackValue;
        iVar3 = auStack_1a0.mAttackValue;
        iVar4 = auStack_240.mAttackValue;
        iVar1 = auStack_460.mAttackValue;
        iVar5 = auStack_528.mAttackValue;
        this.SetStat(ECHAR_STAT_TYPE.ATTACK, iVar2, (iVar4) + ((iVar3) + ((iVar1) + (iVar5))));
        iVar2 = auStack_100.mDefenseValue;
        iVar3 = auStack_1a0.mDefenseValue;
        iVar4 = auStack_240.mDefenseValue;
        iVar1 = auStack_460.mDefenseValue;
        iVar5 = auStack_528.mDefenseValue;
        this.SetStat(ECHAR_STAT_TYPE.DEFENSE, iVar2, (iVar4) + ((iVar3) + ((iVar1) + (iVar5))));
        iVar2 = auStack_100.mHPValue;
        iVar3 = auStack_1a0.mHPValue;
        iVar4 = auStack_240.mHPValue;
        iVar1 = auStack_460.mHPValue;
        iVar5 = auStack_528.mHPValue;
        this.SetStat(ECHAR_STAT_TYPE.HP, iVar2, (iVar4) + ((iVar3) + ((iVar1) + (iVar5))));
        iVar2 = auStack_100.mCoopAttackValue;
        iVar3 = auStack_1a0.mCoopAttackValue;
        iVar4 = auStack_240.mCoopAttackValue;
        iVar1 = auStack_460.mCoopAttackValue;
        iVar5 = auStack_528.mCoopAttackValue;
        this.SetStat(ECHAR_STAT_TYPE.COOP_ATTACK, iVar2, (iVar4) + ((iVar3) + ((iVar1) + (iVar5))));
        iVar2 = auStack_100.mCriticalRate;
        iVar3 = auStack_1a0.mCriticalRate;
        iVar4 = auStack_240.mCriticalRate;
        iVar1 = auStack_460.mCriticalRate;
        iVar5 = auStack_528.mCriticalRate;
        this.SetStat(ECHAR_STAT_TYPE.CRITICAL_HIT, iVar2, (iVar4) + ((iVar3) + ((iVar1) + (iVar5))));
        iVar2 = auStack_100.mCriticalDamageRate;
        iVar3 = auStack_1a0.mCriticalDamageRate;
        iVar4 = auStack_240.mCriticalDamageRate;
        iVar1 = auStack_460.mCriticalDamageRate;
        iVar5 = auStack_528.mCriticalDamageRate;
        this.SetStat(ECHAR_STAT_TYPE.CRITICAL_DAMAGE, iVar2, (iVar4) + ((iVar3) + ((iVar1) + (iVar5))));
        iVar2 = auStack_100.mSpellHitRate;
        iVar3 = auStack_1a0.mSpellHitRate;
        iVar4 = auStack_240.mSpellHitRate;
        iVar1 = auStack_460.mSpellHitRate;
        iVar5 = auStack_528.mSpellHitRate;
        this.SetStat(ECHAR_STAT_TYPE.SPELL_HIT, iVar2, (iVar4) + ((iVar3) + ((iVar1) + (iVar5))));
        iVar2 = auStack_100.mSpellResistanceRate;
        iVar3 = auStack_1a0.mSpellResistanceRate;
        iVar4 = auStack_240.mSpellResistanceRate;
        iVar1 = auStack_460.mSpellResistanceRate;
        iVar5 = auStack_528.mSpellResistanceRate;
        this.SetStat(ECHAR_STAT_TYPE.SPELL_RESISTANCE, iVar2, (iVar4) + ((iVar3) + ((iVar1) + (iVar5))));
        return;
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

    public void SetStat(GameDefine.ECHAR_STAT_TYPE HFGKJGGEGHD, int GJFGDJHLAGM, int KPHHHLLIGFF)
    {
        Color LNENGBAHBKI;
        string pSVar1;
        UILabel this_00;
        Stat UVar2;
        Color CStack_80;

        UVar2 = this.HHDPGKGNDNH[HFGKJGGEGHD];
        pSVar1 = UIUtilityClass.GetDescription_StatValue(HFGKJGGEGHD, GJFGDJHLAGM);
        UVar2.mLbValue.text = pSVar1;
        if ((KPHHHLLIGFF) == (0))
        {
            UVar2 = this.HHDPGKGNDNH[HFGKJGGEGHD];
            this_00 = UVar2.mLbPlus;
            pSVar1 = string.Empty;
        }
        else
        {
            if ((HFGKJGGEGHD == ECHAR_STAT_TYPE.CRITICAL_HIT || HFGKJGGEGHD == ECHAR_STAT_TYPE.SPELL_HIT || HFGKJGGEGHD == ECHAR_STAT_TYPE.SPELL_RESISTANCE) && ((99) < ((KPHHHLLIGFF) + (GJFGDJHLAGM))))
            {
                CStack_80 = new(1.0f, 0.7254902f, 0.0f);
                KPHHHLLIGFF = (100) - (GJFGDJHLAGM);
            }
            else
            {
                CStack_80 = new(0.6235294f, 0.9490196f, 0.0f);
            }
            UVar2 = this.HHDPGKGNDNH[HFGKJGGEGHD];
            LNENGBAHBKI = CStack_80;
            UVar2.mLbPlus.color = LNENGBAHBKI;
            UVar2 = this.HHDPGKGNDNH[HFGKJGGEGHD];
            this_00 = UVar2.mLbPlus;
            pSVar1 = UIUtilityClass.GetDescription_StatValue(HFGKJGGEGHD, KPHHHLLIGFF);
            pSVar1 = UtilityClass.StrFormat("+{0}  ", pSVar1);
        }
        this_00.text = pSVar1;
        return;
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