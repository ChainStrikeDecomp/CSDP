using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UIManager;

[CanBack]
public class UI_Costume_Char_Popup : BaseSubUI
{
    private GameDefine.EquipmentCostumeTableStr HPEFCIDBNGL;
    private GameDefine.ShopStr AGHJJONJLII;
    private ViewPawn OKFAOBPLMEH;
    private Transform CHOHEHGAEKK;
    private UILabel ENLBAILPJHC;
    private UILabel IPCDBMLNJGI;
    private UISprite OKJOJHDAHJH;
    private UIToggle FNLGIMJHHAA;
    private UILabel NLMOLIBPBDL;
    private UILabel BJKCMHODJGN;
    private UISprite OJAPPJFBEMN;
    private UISprite CGFIBDJOPEO;
    private UISprite GGDNKHGICDC;
    private UILabel CMNFNLHNELN;
    private Action BIHIAPIOELA;
    private UILabel HMGMLAPEKHK;
    private UIButton EGMCKICJMMH;
    private UIButton DKPJJKCFKLM;
    private UIButton OBAFMHOBHAD;
    private UI_CommonRolling HJNNPIKBPHB;
    private UI_Common_PlayIdle PKDJNOMFNPB;

    public override void Awake()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        Transform pTVar4;
        UILabel pUVar5;
        UIButton pUVar6;
        UIButton pUVar8;
        TableManager pTVar9;
        string pSVar10;
        GameObject pGVar11;
        UISprite pUVar12;
        UIToggle pUVar13;
        UI_Common_PlayIdle pUVar14;
        Transform pTVar15;
        UI_CommonRolling pUVar16;
        UIManager pUVar17;
        List<EventDelegate> pLVar18;
        float fVar19;
        float fVar20;
        float fVar21;
        Rect RVar22;
        Rect RStack_a0;
        Rect RStack_90;

        base.Awake();
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Base/Title/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar5;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Costume_Char_Popup_Btn_Help");
        pUVar6 = pTVar4.GetComponent<UIButton>();
        pLVar18 = pUVar6.onClick;
        EventDelegate.Set(pLVar18, this.ClickHelp);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Costume_Char_Popup_Btn_Cancel");
        pUVar8 = pTVar4.GetComponent<UIButton>();
        this.EGMCKICJMMH = pUVar8;
        pTVar4 = pUVar8.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("common0008");
        pUVar5.text = pSVar10;
        pLVar18 = this.EGMCKICJMMH.onClick;
        EventDelegate.Set(pLVar18, this.ClickClose);
        pGVar11 = this.EGMCKICJMMH.gameObject;
        pGVar11.SetActive(false);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Costume_Char_Popup_Btn_Buy");
        pUVar8 = pTVar4.GetComponent<UIButton>();
        this.DKPJJKCFKLM = pUVar8;
        pLVar18 = pUVar8.onClick;
        EventDelegate.Set(pLVar18, this.ClickBuy);
        pTVar4 = this.DKPJJKCFKLM.transform;
        pTVar4 = pTVar4.Find("Label_Ok");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("shop0046");
        pUVar5.text = pSVar10;
        pTVar4 = this.DKPJJKCFKLM.transform;
        pTVar4 = pTVar4.Find("Label_Cost");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        this.IPCDBMLNJGI = pUVar5;
        pTVar4 = this.DKPJJKCFKLM.transform;
        pTVar4 = pTVar4.Find("Icon");
        pUVar12 = pTVar4.GetComponent<UISprite>();
        this.OKJOJHDAHJH = pUVar12;
        pGVar11 = this.DKPJJKCFKLM.gameObject;
        pGVar11.SetActive(false);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Costume_Char_Popup_Btn_Ok");
        pUVar8 = pTVar4.GetComponent<UIButton>();
        this.OBAFMHOBHAD = pUVar8;
        pTVar4 = pUVar8.transform;
        pTVar4 = pTVar4.Find("Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("common0001");
        pUVar5.text = pSVar10;
        pLVar18 = this.OBAFMHOBHAD.onClick;
        EventDelegate.Set(pLVar18, this.ClickClose);
        pGVar11 = this.OBAFMHOBHAD.gameObject;
        pGVar11.SetActive(false);
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_Costume_Char_Popup_Btn_Awake");
        pUVar13 = pTVar4.GetComponent<UIToggle>();
        this.FNLGIMJHHAA = pUVar13;
        pTVar9 = TableManager.Instance;
        bVar1 = pTVar9.IsBlockedFunctionControl("133_7_1");
        pUVar13 = this.FNLGIMJHHAA;
        if (bVar1)
        {
            pLVar18 = pUVar13.onChange;
            EventDelegate.Set(pLVar18, () =>
            {
                bool KFANMCOGEGM;
                ViewPawn this_00;
                this_00 = this.OKFAOBPLMEH;
                KFANMCOGEGM = this.FNLGIMJHHAA.value;
                this_00.SetActiveLegendEffect(KFANMCOGEGM);
                return;
            });
        }
        else
        {
            pGVar11 = pUVar13.gameObject;
            pGVar11.SetActive(false);
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Character_Touch/Btn_Character");
        pGVar11 = pTVar4.gameObject;
        pUVar14 = pGVar11.AddComponent<UI_Common_PlayIdle>();
        this.PKDJNOMFNPB = pUVar14;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_List/Item");
        pTVar15 = pTVar4.Find("Label_Info");
        pUVar5 = pTVar15.GetComponent<UILabel>();
        pTVar9 = TableManager.Instance;
        pSVar10 = pTVar9.GetDescription("shop0087");
        pUVar5.text = pSVar10;
        pTVar15 = pTVar4.Find("Label_Char_Name");
        pUVar5 = pTVar15.GetComponent<UILabel>();
        this.NLMOLIBPBDL = pUVar5;
        pTVar15 = pTVar4.Find("Label_Ability01");
        pUVar5 = pTVar15.GetComponent<UILabel>();
        this.BJKCMHODJGN = pUVar5;
        pTVar15 = pTVar4.Find("Portrait_Char");
        pUVar12 = pTVar15.GetComponent<UISprite>();
        this.OJAPPJFBEMN = pUVar12;
        pTVar4 = pTVar4.Find("Portrait");
        pUVar12 = pTVar4.GetComponent<UISprite>();
        this.CGFIBDJOPEO = pUVar12;
        pTVar4 = pUVar12.transform;
        pTVar4 = pTVar4.Find("Back");
        pUVar12 = pTVar4.GetComponent<UISprite>();
        this.GGDNKHGICDC = pUVar12;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_List");
        pTVar15 = pTVar4.transform;
        pTVar15 = pTVar15.Find("Bar/Label");
        pUVar5 = pTVar15.GetComponent<UILabel>();
        this.ENLBAILPJHC = pUVar5;
        pTVar4 = pTVar4.transform;
        pTVar4 = pTVar4.Find("Scroll View/Label");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        this.CMNFNLHNELN = pUVar5;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("3DChar/Position1");
        this.CHOHEHGAEKK = pTVar4;
        pGVar11 = pTVar4.gameObject;
        pUVar16 = pGVar11.AddComponent<UI_CommonRolling>();
        this.HJNNPIKBPHB = pUVar16;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("3DChar/Camera");
        var pUVar6_00 = pTVar4.GetComponent<Camera>();
        pUVar17 = UIManager.Instance;
        RVar22 = pUVar17.mViewportRect;
        pUVar6_00.rect = RVar22;
        pUVar17 = UIManager.Instance;
        RVar22 = pUVar17.mViewportRect;
        RStack_90 = RVar22;
        fVar19 = Inlined.FUN_02667870(RStack_90);
        iVar2 = Screen.height;
        iVar3 = Screen.width;
        pUVar17 = UIManager.Instance;
        RVar22 = pUVar17.mViewportRect;
        RStack_90 = RVar22;
        fVar20 = Inlined.FUN_02667870(RStack_90);
        fVar20 = ((iVar2) / ((float)iVar3)) * ((0.430875f) * (fVar20));
        pUVar17 = UIManager.Instance;
        RVar22 = pUVar17.mViewportRect;
        RStack_90 = RVar22;
        fVar21 = Inlined.FUN_02667870(RStack_90);
        RStack_a0 = new();
        Inlined.FUN_026676e8(((1.0f) - (fVar20)) * (0.5f), ((1.0f) - ((fVar19) * (0.066f))) * (0.5f), fVar20, (fVar21) * (0.3764f), ref RStack_a0);
        RVar22 = RStack_a0;
        pUVar6_00.rect = RVar22;
        return;
    }

    public void ClickBuy()
    {
        GameInfo this_00;
        ShopStr GStack_230;

        this_00 = GameInfo.Instance;
        var auStack_130 = this.AGHJJONJLII;
        GStack_230 = auStack_130;
        this_00.SendPurchase(GStack_230, () =>
        {
            if ((this.BIHIAPIOELA) != (null))
            {
                this.BIHIAPIOELA.Invoke();
            }
            this.ClickClose();
            return;
        });
        return;
    }

    public void ClickClose()
    {
        eMAIN_UI UVar2;
        UIManager pUVar3;
        UI_Char this_00;

        pUVar3 = UIManager.Instance;
        UVar2 = pUVar3.GetCurrentMainUiType();
        if ((UVar2) == (UIManager.eMAIN_UI.UI_Char))
        {
            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.GetCurrentMainUI() as UI_Char;
            this_00.Set3DCharPositionActive(true);
        }
        this.ClearPawn();
        pUVar3 = UIManager.Instance;
        if ((pUVar3) != (null))
        {
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Costume_Char_Popup);
            return;
        }
    }

    public void ClickHelp()
    {
        UIManager this_00;
        UI_Settings_Help this_01;
        GameObject this_03;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
        this_01.Init(0x29040, false, this.CloseHelp);
        if ((this.CHOHEHGAEKK) != (null))
        {
            this_03 = this.CHOHEHGAEKK.gameObject;
            if ((this_03) != (null))
            {
                this_03.SetActive(false);
                return;
            }
        }
    }

    public void InitPawn_2(EquipmentCostumeStr KIAHLBMOBHH, Action DJGAFAIEFOB)
    {
        bool bVar1;
        TableManager pTVar2;
        UPResourceManager this_00;
        GameObject this_01;
        ViewPawn pVVar3;
        Transform this_02;
        UIManager this_03;
        List<CharacterTableStr> this_04;
        string pSVar4;
        UIAtlas LNENGBAHBKI;
        string pSVar5;
        GameObject pGVar6;
        IEnumerator routine;
        int piVar7;
        UI_CommonRolling KIKPINKHBOO;
        UILabel pUVar8;
        UISprite pUVar9;
        float fVar10;
        Rect RVar11;
        Vector3 VVar12;
        int iStack_50c;
        CommonRscStr GStack_508;
        CharacterTableStr GStack_4e8;
        EquipmentCostumeStr GStack_430;
        EquipmentCostumeTableStr GStack_318;
        CharacterTableStr GStack_250;
        EquipmentCostumeTableStr GStack_198;
        Rect RStack_148;
        CharacterTableStr GStack_138;

        this.BIHIAPIOELA = DJGAFAIEFOB;
        pTVar2 = TableManager.Instance;
        GStack_198 = pTVar2.GetEquipmentCostumeTable(KIAHLBMOBHH.mTableID);
        this.HPEFCIDBNGL = GStack_198;
        this.ClearPawn();
        pTVar2 = TableManager.Instance;
        piVar7 = this.HPEFCIDBNGL.mCharGroup;
        GStack_250 = pTVar2.GetCharacterTableByGroupId(piVar7);
        GStack_138 = GStack_250;
        var auStack_2a0 = this.HPEFCIDBNGL;
        GStack_318 = auStack_2a0;
        var auStack_2c8 = UtilityClass.ChangeToInitEquipmentCostumeStr(GStack_318);
        var auStack_3d0 = auStack_2c8;
        CharRscTableStr auStack_3a0 = new();
        Inlined.FUN_01a25648(ref auStack_3a0, GStack_138, auStack_3d0);
        this_00 = UPResourceManager.Instance;
        this_01 = this_00.LoadResource<GameObject>(auStack_3a0.mPrefabNameStr, null, -(1), null, UPSoundManager.Type.None);
        pVVar3 = this_01.AddComponent<ViewPawn>();
        GStack_430 = KIAHLBMOBHH;
        var uStack_400 = GStack_430;
        pVVar3.SetCostume(GStack_430);
        pVVar3.SetCharacterTable(GStack_138.mID, false);
        this_02 = pVVar3.transform;
        VVar12 = this_02.localScale;
        this_03 = UIManager.Instance;
        RVar11 = this_03.mViewportRect;
        RStack_148 = RVar11;
        fVar10 = Inlined.FUN_02667870(RStack_148);
        VVar12 = VVar12 * (fVar10) * (1.1f);
        this_02.localScale = VVar12;
        pVVar3.StartAnimation_Stand();
        this.OKFAOBPLMEH = pVVar3;
        this.RefreshPawn();
        pUVar8 = this.ENLBAILPJHC;
        pTVar2 = TableManager.Instance;
        this_04 = pTVar2.GetCharacterTableListByGroupId(this.HPEFCIDBNGL.mCharGroup);
        GStack_4e8 = this_04[0];
        pTVar2 = TableManager.Instance;
        pSVar4 = pTVar2.GetDescription(this.HPEFCIDBNGL.mDescTitle);
        pSVar4 = UtilityClass.StrFormat_1("{0} {1}", GStack_4e8.mCharNameStr, pSVar4);
        pUVar8.text = pSVar4;
        pUVar9 = this.OJAPPJFBEMN;
        UIUtilityClass.SetSprite(auStack_3a0.mPortraitSprite, pUVar9);
        pTVar2 = TableManager.Instance;
        GStack_508 = pTVar2.GetCommonRscInfoByKeyWithLanguage(this.HPEFCIDBNGL.mIcon);
        pUVar9 = this.CGFIBDJOPEO;
        LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_508.mRsc1);
        pUVar9.atlas = LNENGBAHBKI;
        this.CGFIBDJOPEO.spriteName = GStack_508.mRsc1_Sprite;
        pUVar9 = this.GGDNKHGICDC;
        pSVar4 = UIUtilityClass.GetSpriteName_EquipBackground((this.HPEFCIDBNGL.mGrade) + (-(1)));
        pUVar9.spriteName = pSVar4;
        pUVar8 = this.NLMOLIBPBDL;
        pTVar2 = TableManager.Instance;
        pSVar4 = pTVar2.GetDescription("guardianmanage_0610");
        pTVar2 = TableManager.Instance;
        pSVar5 = Inlined.FUN_024e61d4(piVar7);
        pSVar5 = pTVar2.GetDescription(pSVar5);
        pSVar4 = UtilityClass.StrFormat(pSVar4, pSVar5);
        pUVar8.text = pSVar4;
        pUVar8 = this.BJKCMHODJGN;
        pTVar2 = TableManager.Instance;
        pSVar4 = UtilityClass.GetStatTypeDescriptionID(GStack_138.mCharacterStatType, ECHARACTER_STAT_TYPE.HP);
        pSVar4 = pTVar2.GetDescription(pSVar4);
        iStack_50c = this.HPEFCIDBNGL.mMainOptionValue;
        pSVar4 = UtilityClass.StrFormat_1("{0} {1}%", pSVar4, iStack_50c);
        pUVar8.text = pSVar4;
        pUVar8 = this.CMNFNLHNELN;
        pTVar2 = TableManager.Instance;
        pSVar4 = pTVar2.GetDescription(this.HPEFCIDBNGL.mDescDetail);
        pUVar8.text = pSVar4;
        pTVar2 = TableManager.Instance;
        bVar1 = pTVar2.IsBlockedFunctionControl("133_7_1");
        if (bVar1)
        {
            pGVar6 = this.FNLGIMJHHAA.gameObject;
            pGVar6.SetActive((GStack_138.mLegendType) == ELEGEND_CHAR_TYPE.NORMAL);
        }
        pUVar8 = this.HMGMLAPEKHK;
        pTVar2 = TableManager.Instance;
        pSVar4 = pTVar2.GetDescription("guardianmanage_0611");
        pUVar8.text = pSVar4;
        pVVar3 = this.OKFAOBPLMEH;
        KIKPINKHBOO = this.HJNNPIKBPHB;
        routine = UIUtilityClass.SetCostumeCharPosition(pVVar3, KIKPINKHBOO, false, false);
        this.StartCoroutine(routine);
        this.PKDJNOMFNPB.SetViewPawn(this.OKFAOBPLMEH);
        pGVar6 = this.OBAFMHOBHAD.gameObject;
        pGVar6.SetActive(true);
        return;
    }

    public void ClearPawn()
    {
        bool bVar1;
        GameObject obj;
        ViewPawn x;
        this.StopAllCoroutines();
        x = this.OKFAOBPLMEH;
        bVar1 = x != null;
        if (bVar1)
        {
            obj = this.OKFAOBPLMEH.gameObject;
            DestroyImmediate(obj);
            return;
        }
        return;
    }

    public void CloseHelp()
    {
        GameObject this_00;
        this_00 = this.CHOHEHGAEKK.gameObject;
        this_00.SetActive(true);
        return;
    }

    public void RefreshPawn()
    {
        Transform this_00;
        Transform pTVar1;
        Quaternion value;
        Vector3 VVar2;

        pTVar1 = this.CHOHEHGAEKK;
        this_00 = this.OKFAOBPLMEH.transform;
        this_00.parent = pTVar1;
        pTVar1 = this.OKFAOBPLMEH.transform;
        VVar2 = Vector3.zero;
        pTVar1.localPosition = VVar2;
        pTVar1 = this.OKFAOBPLMEH.transform;
        VVar2 = Vector3.zero;
        value = Quaternion.Euler(VVar2);
        pTVar1.localRotation = value;
        return;
    }

    public void InitPawn(ShopStr IBGOEPGMGBN, Action DJGAFAIEFOB)
    {
        EquipmentCostumeTableStr pGVar1;
        bool bVar2;
        TableManager pTVar3;
        UPResourceManager this_00;
        GameObject this_01;
        ViewPawn pVVar4;
        Transform this_02;
        UIManager this_03;
        List<CharacterTableStr> this_04;
        string pSVar5;
        UIAtlas pUVar6;
        string pSVar7;
        TableManager this_05;
        GameObject pGVar8;
        IEnumerator routine;
        int piVar9;
        UI_CommonRolling KIKPINKHBOO;
        UILabel pUVar10;
        UISprite pUVar11;
        float fVar12;
        Vector3 VVar13;
        Rect RVar14;

        this.AGHJJONJLII = IBGOEPGMGBN;
        this.BIHIAPIOELA = DJGAFAIEFOB;
        pTVar3 = TableManager.Instance;
        var GStack_198 = pTVar3.GetEquipmentCostumeTable(IBGOEPGMGBN.mCostume);
        this.HPEFCIDBNGL = GStack_198;
        pGVar1 = this.HPEFCIDBNGL;
        this.ClearPawn();
        pTVar3 = TableManager.Instance;
        piVar9 = this.HPEFCIDBNGL.mCharGroup;
        var GStack_250 = pTVar3.GetCharacterTableByGroupId(piVar9);
        var GStack_138 = GStack_250;
        var auStack_2a0 = pGVar1;
        var GStack_318 = auStack_2a0;
        var auStack_2c8 = UtilityClass.ChangeToInitEquipmentCostumeStr(GStack_318);
        var auStack_3d0 = auStack_2c8;
        CharRscTableStr auStack_3a0 = new();
        Inlined.FUN_01a25648(ref auStack_3a0, GStack_138, auStack_3d0);
        this_00 = UPResourceManager.Instance;
        this_01 = this_00.LoadResource<GameObject>(auStack_3a0.mPrefabNameStr, null, -(1), null, UPSoundManager.Type.None);
        pVVar4 = this_01.AddComponent<ViewPawn>();
        var GStack_448 = pGVar1;
        var auStack_3f8 = UtilityClass.ChangeToInitEquipmentCostumeStr(GStack_448);
        var auStack_470 = auStack_3f8;
        pVVar4.SetCostume(auStack_470);
        pVVar4.SetCharacterTable(GStack_138.mID, false);
        this_02 = pVVar4.transform;
        VVar13 = this_02.localScale;
        this_03 = UIManager.Instance;
        RVar14 = this_03.mViewportRect;
        var RStack_148 = RVar14;
        fVar12 = Inlined.FUN_02667870(RStack_148);
        VVar13 = VVar13 * (fVar12) * (1.1f);
        this_02.localScale = VVar13;
        pVVar4.StartAnimation_Stand();
        this.OKFAOBPLMEH = pVVar4;
        this.RefreshPawn();
        pUVar10 = this.ENLBAILPJHC;
        pTVar3 = TableManager.Instance;
        this_04 = pTVar3.GetCharacterTableListByGroupId(this.HPEFCIDBNGL.mCharGroup);
        var GStack_528 = this_04[0];
        pTVar3 = TableManager.Instance;
        pSVar5 = pTVar3.GetDescription(this.HPEFCIDBNGL.mDescTitle);
        pSVar5 = UtilityClass.StrFormat_1("{0} {1}", GStack_528.mCharNameStr, pSVar5);
        pUVar10.text = pSVar5;
        pUVar11 = this.OJAPPJFBEMN;
        UIUtilityClass.SetSprite(auStack_3a0.mPortraitSprite, pUVar11);
        pTVar3 = TableManager.Instance;
        var GStack_548 = pTVar3.GetCommonRscInfoByKeyWithLanguage(this.HPEFCIDBNGL.mIcon);
        pUVar11 = this.CGFIBDJOPEO;
        pUVar6 = UIUtilityClass.LoadAtlas(GStack_548.mRsc1);
        pUVar11.atlas = pUVar6;
        this.CGFIBDJOPEO.spriteName = GStack_548.mRsc1_Sprite;
        pUVar11 = this.GGDNKHGICDC;
        pSVar5 = UIUtilityClass.GetSpriteName_EquipBackground((this.HPEFCIDBNGL.mGrade) + (-(1)));
        pUVar11.spriteName = pSVar5;
        pUVar10 = this.NLMOLIBPBDL;
        pTVar3 = TableManager.Instance;
        pSVar5 = pTVar3.GetDescription("guardianmanage_0610");
        pTVar3 = TableManager.Instance;
        pSVar7 = Inlined.FUN_024e61d4(piVar9);
        pSVar7 = pTVar3.GetDescription(pSVar7);
        pSVar5 = UtilityClass.StrFormat(pSVar5, pSVar7);
        pUVar10.text = pSVar5;
        pUVar10 = this.BJKCMHODJGN;
        pTVar3 = TableManager.Instance;
        pSVar5 = UtilityClass.GetStatTypeDescriptionID(GStack_138.mCharacterStatType, ECHARACTER_STAT_TYPE.HP);
        pSVar5 = pTVar3.GetDescription(pSVar5);
        var iStack_54c = this.HPEFCIDBNGL.mMainOptionValue;
        pSVar5 = UtilityClass.StrFormat_1("{0} {1}%", pSVar5, iStack_54c);
        pUVar10.text = pSVar5;
        pUVar10 = this.CMNFNLHNELN;
        pTVar3 = TableManager.Instance;
        pSVar5 = pTVar3.GetDescription(this.HPEFCIDBNGL.mDescDetail);
        pUVar10.text = pSVar5;
        pTVar3 = TableManager.Instance;
        this_05 = TableManager.Instance;
        var GStack_598 = this_05.GetGoodsTable((EGAME_GOODS_TYPE)IBGOEPGMGBN.mPriceId);
        var GStack_5b8 = pTVar3.GetCommonRscInfo(GStack_598.mReward_ResourceId);
        pUVar11 = this.OKJOJHDAHJH;
        pUVar6 = UIUtilityClass.LoadAtlas(GStack_5b8.mRsc1);
        pUVar11.atlas = pUVar6;
        this.OKJOJHDAHJH.spriteName = GStack_5b8.mRsc1_Sprite;
        pUVar10 = this.IPCDBMLNJGI;
        pSVar5 = Inlined.FUN_010493b4(IBGOEPGMGBN.mPriceValue);
        pUVar10.text = pSVar5;
        pTVar3 = TableManager.Instance;
        bVar2 = pTVar3.IsBlockedFunctionControl("133_7_1");
        if (bVar2)
        {
            pGVar8 = this.FNLGIMJHHAA.gameObject;
            pGVar8.SetActive((GStack_138.mLegendType) == ELEGEND_CHAR_TYPE.NORMAL);
        }
        pUVar10 = this.HMGMLAPEKHK;
        pTVar3 = TableManager.Instance;
        pSVar5 = pTVar3.GetDescription("shop0071");
        pUVar10.text = pSVar5;
        pVVar4 = this.OKFAOBPLMEH;
        KIKPINKHBOO = this.HJNNPIKBPHB;
        routine = UIUtilityClass.SetCostumeCharPosition(pVVar4, KIKPINKHBOO, false, false);
        this.StartCoroutine(routine);
        this.PKDJNOMFNPB.SetViewPawn(this.OKFAOBPLMEH);
        pGVar8 = this.EGMCKICJMMH.gameObject;
        pGVar8.SetActive(true);
        pGVar8 = this.DKPJJKCFKLM.gameObject;
        pGVar8.SetActive(true);
        return;
    }

    public void InitPawn_1(EquipmentCostumeTableStr LMEHBNOGEKN, Action DJGAFAIEFOB)
    {
        EquipmentCostumeTableStr pGVar1;
        bool bVar2;
        TableManager pTVar3;
        UPResourceManager this_00;
        GameObject this_01;
        ViewPawn pVVar4;
        Transform this_02;
        UIManager this_03;
        List<CharacterTableStr> this_04;
        string pSVar5;
        UIAtlas LNENGBAHBKI;
        string pSVar6;
        GameObject pGVar7;
        IEnumerator routine;
        int piVar8;
        UI_CommonRolling KIKPINKHBOO;
        UILabel pUVar9;
        UISprite pUVar10;
        float fVar11;
        Vector3 VVar12;
        Rect RVar13;

        pGVar1 = this.HPEFCIDBNGL;
        this.BIHIAPIOELA = DJGAFAIEFOB;
        pGVar1 = LMEHBNOGEKN;
        this.ClearPawn();
        pTVar3 = TableManager.Instance;
        piVar8 = this.HPEFCIDBNGL.mCharGroup;
        var GStack_200 = pTVar3.GetCharacterTableByGroupId(piVar8);
        var GStack_138 = GStack_200;
        var auStack_250 = pGVar1;
        var GStack_2c8 = auStack_250;
        var auStack_278 = UtilityClass.ChangeToInitEquipmentCostumeStr(GStack_2c8);
        var auStack_380 = auStack_278;
        CharRscTableStr auStack_350 = new();
        Inlined.FUN_01a25648(ref auStack_350, GStack_138, auStack_380);
        this_00 = UPResourceManager.Instance;
        this_01 = this_00.LoadResource<GameObject>(auStack_350.mPrefabNameStr, null, -(1), null, UPSoundManager.Type.None);
        pVVar4 = this_01.AddComponent<ViewPawn>();
        var GStack_3f8 = pGVar1;
        var auStack_3a8 = UtilityClass.ChangeToInitEquipmentCostumeStr(GStack_3f8);
        var auStack_420 = auStack_3a8;
        pVVar4.SetCostume(auStack_420);
        pVVar4.SetCharacterTable(GStack_138.mID, false);
        this_02 = pVVar4.transform;
        VVar12 = this_02.localScale;
        this_03 = UIManager.Instance;
        RVar13 = this_03.mViewportRect;
        var RStack_148 = RVar13;
        fVar11 = Inlined.FUN_02667870(RStack_148);
        VVar12 = VVar12 *(fVar11) * (1.1f);
        this_02.localScale = VVar12;
        pVVar4.StartAnimation_Stand();
        this.OKFAOBPLMEH = pVVar4;
        this.RefreshPawn();
        pUVar9 = this.ENLBAILPJHC;
        pTVar3 = TableManager.Instance;
        this_04 = pTVar3.GetCharacterTableListByGroupId(this.HPEFCIDBNGL.mCharGroup);
        var GStack_4d8 = this_04[0];
        pTVar3 = TableManager.Instance;
        pSVar5 = pTVar3.GetDescription(this.HPEFCIDBNGL.mDescTitle);
        pSVar5 = UtilityClass.StrFormat_1("{0} {1}", GStack_4d8.mCharNameStr, pSVar5);
        pUVar9.text = pSVar5;
        pUVar10 = this.OJAPPJFBEMN;
        UIUtilityClass.SetSprite(auStack_350.mPortraitSprite, pUVar10);
        pTVar3 = TableManager.Instance;
        var GStack_4f8 = pTVar3.GetCommonRscInfoByKeyWithLanguage(this.HPEFCIDBNGL.mIcon);
        pUVar10 = this.CGFIBDJOPEO;
        LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_4f8.mRsc1);
        pUVar10.atlas = LNENGBAHBKI;
        this.CGFIBDJOPEO.spriteName = GStack_4f8.mRsc1_Sprite;
        pUVar10 = this.GGDNKHGICDC;
        pSVar5 = UIUtilityClass.GetSpriteName_EquipBackground((this.HPEFCIDBNGL.mGrade) + (-(1)));
        pUVar10.spriteName = pSVar5;
        pUVar9 = this.NLMOLIBPBDL;
        pTVar3 = TableManager.Instance;
        pSVar5 = pTVar3.GetDescription("guardianmanage_0610");
        pTVar3 = TableManager.Instance;
        pSVar6 = Inlined.FUN_024e61d4(piVar8);
        pSVar6 = pTVar3.GetDescription(pSVar6);
        pSVar5 = UtilityClass.StrFormat(pSVar5, pSVar6);
        pUVar9.text = pSVar5;
        pUVar9 = this.BJKCMHODJGN;
        pTVar3 = TableManager.Instance;
        pSVar5 = UtilityClass.GetStatTypeDescriptionID(GStack_138.mCharacterStatType, ECHARACTER_STAT_TYPE.HP);
        pSVar5 = pTVar3.GetDescription(pSVar5);
        var iStack_4fc = this.HPEFCIDBNGL.mMainOptionValue;
        pSVar5 = UtilityClass.StrFormat_1("{0} {1}%", pSVar5, iStack_4fc);
        pUVar9.text = pSVar5;
        pUVar9 = this.CMNFNLHNELN;
        pTVar3 = TableManager.Instance;
        pSVar5 = pTVar3.GetDescription(this.HPEFCIDBNGL.mDescDetail);
        pUVar9.text = pSVar5;
        pTVar3 = TableManager.Instance;
        bVar2 = pTVar3.IsBlockedFunctionControl("133_7_1");
        if (bVar2)
        {
            pGVar7 = this.FNLGIMJHHAA.gameObject;
            pGVar7.SetActive((GStack_138.mLegendType) == ELEGEND_CHAR_TYPE.NORMAL);
        }
        pUVar9 = this.HMGMLAPEKHK;
        pTVar3 = TableManager.Instance;
        pSVar5 = pTVar3.GetDescription("shop0071");
        pUVar9.text = pSVar5;
        pVVar4 = this.OKFAOBPLMEH;
        KIKPINKHBOO = this.HJNNPIKBPHB;
        routine = UIUtilityClass.SetCostumeCharPosition(pVVar4, KIKPINKHBOO, false, false);
        this.StartCoroutine(routine);
        this.PKDJNOMFNPB.SetViewPawn(this.OKFAOBPLMEH);
        pGVar7 = this.OBAFMHOBHAD.gameObject;
        pGVar7.SetActive(true);
        pGVar7 = this.EGMCKICJMMH.gameObject;
        pGVar7.SetActive(false);
        pGVar7 = this.DKPJJKCFKLM.gameObject;
        pGVar7.SetActive(false);
        return;
    }
}