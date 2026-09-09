using Kino;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Collection_Info_Popup : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private UIToggle[] KHIAKEKODBG;
    private UI_Char_InfoSkill[] IEMADAJBJKD;
    private UI_Char_InfoSkill[] OBOJMFPMHFL;
    private UIToggle NKELNODMFJO;
    private UIGrid MCAPKFLCOGM;
    private UIGrid JOEJCJLAIOM;
    private UILabel JNOCGLGJCKH;
    private UISprite FBINJOPMAGP;
    private UILabel LJGPIBIDCMC;
    private UILabel BKLIDFGFKDM;
    private GameObject[] PMOLNNEONDE;
    private UISprite[] OIFEHGJDJHF;
    private UIButton MPBPMADGLJI;
    private UIToggle[] IJKMFCGDECC;
    private UIGrid BBEOEJDINAH;
    private UILabel[] EMFHFFAKFHO;
    private UILabel[] MCPOPIKIDAP;
    private UILabel HMGMLAPEKHK;
    private ViewPawn FEALHMHJPAO;
    private UI_Common_PlayIdle PKDJNOMFNPB;
    private UIGrid JHPCPNGINAI;
    private UI_CommonRolling HJNNPIKBPHB;
    private UI_Popup_Skill_Tooltip JGFBBHBALBD;
    private GameDefine.CharacterTableStr NGGAIBLPEGG;
    private Dictionary<GameDefine.ECHAR_ATTACK_RANGE_TYPE, Dictionary<int, GameDefine.CharacterTableStr>> OCCEDKJKDOM;
    private WaitForSeconds FMIIAJDMFPK;
    private bool ENKPJPCKABC;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private UI_Char_Info_Btn_Collection_Effect JHLLCPPOHNF;
    private GameObject NKLBAGOIKLK;
    private UIButton ENILOOKMOIE;
    private UIButton OCDAJEPOGFG;
    private Action MLGGBJFANOP;

    public UI_Collection_Info_Popup()
    {
        GameObject[] pGVar1;
        UISprite[] pUVar2;
        UIToggle[] pUVar3;
        Dictionary<ECHAR_ATTACK_RANGE_TYPE, Dictionary<int, CharacterTableStr>> this_00;
        WaitForSeconds this_01;

        pGVar1 = new GameObject[6];
        this.PMOLNNEONDE = pGVar1;
        pUVar2 = new UISprite[6];
        this.OIFEHGJDJHF = pUVar2;
        pUVar3 = new UIToggle[8];
        this.IJKMFCGDECC = pUVar3;
        this_00 = new();
        this.OCCEDKJKDOM = this_00;
        this_01 = new(10.0f);
        this.FMIIAJDMFPK = this_01;
    }

    public override void EndTutorial()
    {
        bool bVar1;
        GameObject x;

        x = this.NKLBAGOIKLK;
        bVar1 = x != null;
        if (bVar1)
        {
            this.NKLBAGOIKLK.SetActive(true);
        }
        this.ENILOOKMOIE.enabled = true;
        return;
    }

    public override void BeginTutorial()
    {
        bool bVar1;
        GameObject x;

        x = this.NKLBAGOIKLK;
        bVar1 = x != null;
        if (bVar1)
        {
            this.NKLBAGOIKLK.SetActive(false);
            return;
        }
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickBack();
        return;
    }

    public void ClickBack()
    {
        throw new NotImplementedException();
    }

    public new void OnDestroy()
    {
        bool bVar1;
        SystemOption this_00;
        UIManager pUVar2;
        UICamera pUVar3;
        GameObject this_01;
        Bloom obj;

        this_00 = SystemOption.Instance;
        bVar1 = this_00.IsEnableBloom();
        if (bVar1)
        {
            pUVar2 = UIManager.Instance;
            pUVar3 = pUVar2.mUiCamera;
            bVar1 = pUVar3 != null;
            if (bVar1)
            {
                pUVar2 = UIManager.Instance;
                pUVar3 = pUVar2.mUiCamera;
                this_01 = pUVar3.gameObject;
                obj = this_01.GetComponent<Bloom>();
                GameObject.Destroy(obj);
                return;
            }
        }
        return;
    }

    public override void Awake()
    {
        int uVar1;
        bool bVar3;
        SystemOption pSVar4;
        UIManager pUVar5;
        UICamera pUVar6;
        GameObject pGVar7;
        Transform pTVar8;
        UIToggle[] pUVar9;
        UIToggle pUVar10;
        long lVar11;
        UI_Char_InfoSkill[] pUVar13;
        UI_Char_InfoSkill pUVar14;
        UIGrid pUVar15;
        UILabel pUVar16;
        UISprite pUVar17;
        string pSVar19;
        UIButton pUVar21;
        UILabel[] pUVar23;
        UI_CommonRolling pUVar24;
        UPTutorialManager this_00;
        UI_Common_PlayIdle pUVar25;
        UI_Popup_Skill_Tooltip this_01;
        Transform pTVar26;
        UI_TopInfo this_02;
        TableManager pTVar27;
        string pSVar28;
        string pSVar29;
        string pSVar30;
        UI_Char_Info_Btn_Collection_Effect pUVar31;
        UI_TopInfo.eGOODS[] MKIHBKGJBNC;
        int uVar35;
        UI_Popup_Skill_Tooltip ppUVar36;
        float fVar37;
        GameObject[] pGVar38;
        UISprite[] pUVar39;
        Vector3 VVar40;
        Vector3 VStack_90;
        float fStack_74;

        base.Awake();
        pSVar4 = SystemOption.Instance;
        bVar3 = pSVar4.IsEnableBloom();
        if (bVar3)
        {
            pUVar5 = UIManager.Instance;
            pUVar6 = pUVar5.mUiCamera;
            bVar3 = pUVar6 != null;
            if (bVar3)
            {
                pUVar5 = UIManager.Instance;
                pUVar6 = pUVar5.mUiCamera;
                pGVar7 = pUVar6.gameObject;
                pGVar7.AddComponent<Bloom>();
            }
        }
        pSVar4 = SystemOption.Instance;
        pSVar4.SetGraphicQualityShader(GameDefine.EGRAPHIC_QUALITY_TYPE.NONE, 900);
        pTVar8 = this.transform;
        pTVar8 = pTVar8.Find("2D");
        this.JJMOAMBLDHO = pTVar8;
        pUVar9 = new UIToggle[5];
        pTVar8 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab1");
        pUVar10 = pTVar8.GetComponent<UIToggle>();
        pUVar9[0] = pUVar10;
        pTVar8 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab2");
        pUVar10 = pTVar8.GetComponent<UIToggle>();
        pUVar9[1] = pUVar10;
        pTVar8 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab3");
        pUVar10 = pTVar8.GetComponent<UIToggle>();
        pUVar9[2] = pUVar10;
        pTVar8 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab4");
        pUVar10 = pTVar8.GetComponent<UIToggle>();
        pUVar9[3] = pUVar10;
        pTVar8 = this.JJMOAMBLDHO.Find("Menu_Tab/Btn_Tab5");
        pUVar10 = pTVar8.GetComponent<UIToggle>();
        pUVar9[4] = pUVar10;
        this.KHIAKEKODBG = pUVar9;
        pUVar13 = new UI_Char_InfoSkill[5];
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Skill/Skills/Skill0");
        pGVar7 = pTVar8.gameObject;
        pUVar14 = pGVar7.AddComponent<UI_Char_InfoSkill>();
        pUVar13[0] = pUVar14;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Skill/Skills/Skill1");
        pGVar7 = pTVar8.gameObject;
        pUVar14 = pGVar7.AddComponent<UI_Char_InfoSkill>();
        pUVar13[1] = pUVar14;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Skill/Skills/Skill2");
        pGVar7 = pTVar8.gameObject;
        pUVar14 = pGVar7.AddComponent<UI_Char_InfoSkill>();
        pUVar13[2] = pUVar14;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Skill/Skills/Skill3");
        pGVar7 = pTVar8.gameObject;
        pUVar14 = pGVar7.AddComponent<UI_Char_InfoSkill>();
        pUVar13[3] = pUVar14;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Skill/Skills/Skill4");
        pGVar7 = pTVar8.gameObject;
        pUVar14 = pGVar7.AddComponent<UI_Char_InfoSkill>();
        pUVar13[4] = pUVar14;
        this.IEMADAJBJKD = pUVar13;
        pUVar13 = new UI_Char_InfoSkill[5];
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Skill/Skills2/Skill0");
        pGVar7 = pTVar8.gameObject;
        pUVar14 = pGVar7.AddComponent<UI_Char_InfoSkill>();
        pUVar13[0] = pUVar14;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Skill/Skills2/Skill1");
        pGVar7 = pTVar8.gameObject;
        pUVar14 = pGVar7.AddComponent<UI_Char_InfoSkill>();
        pUVar13[1] = pUVar14;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Skill/Skills2/Skill2");
        pGVar7 = pTVar8.gameObject;
        pUVar14 = pGVar7.AddComponent<UI_Char_InfoSkill>();
        pUVar13[2] = pUVar14;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Skill/Skills2/Skill3");
        pGVar7 = pTVar8.gameObject;
        pUVar14 = pGVar7.AddComponent<UI_Char_InfoSkill>();
        pUVar13[3] = pUVar14;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Skill/Skills2/Skill4");
        pGVar7 = pTVar8.gameObject;
        pUVar14 = pGVar7.AddComponent<UI_Char_InfoSkill>();
        pUVar13[4] = pUVar14;
        this.OBOJMFPMHFL = pUVar13;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Skill/UI_Collection_Info_Popup_Btn_Change");
        pUVar10 = pTVar8.GetComponent<UIToggle>();
        this.NKELNODMFJO = pUVar10;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Skill/Skills");
        pUVar15 = pTVar8.GetComponent<UIGrid>();
        this.MCAPKFLCOGM = pUVar15;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Skill/Skills2");
        pUVar15 = pTVar8.GetComponent<UIGrid>();
        this.JOEJCJLAIOM = pUVar15;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Cha/Class/Label_Lv");
        pUVar16 = pTVar8.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar16;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Cha/Class/Label_Lv/Mark");
        pUVar17 = pTVar8.GetComponent<UISprite>();
        this.FBINJOPMAGP = pUVar17;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Cha/Class/Label_Name");
        pUVar16 = pTVar8.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar16;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Cha/Class/Label_StatType");
        pUVar16 = pTVar8.GetComponent<UILabel>();
        this.BKLIDFGFKDM = pUVar16;
        lVar11 = 4;
        do
        {
            pGVar38 = this.PMOLNNEONDE;
            pTVar8 = this.JJMOAMBLDHO;
            fVar37 = (lVar11) + (-(3));
            pSVar19 = UtilityClass.StrFormat("Group_Cha/Class/Birth/Star{0}", ((int)fVar37).ToString());
            pTVar8 = pTVar8.Find(pSVar19);
            pGVar7 = pTVar8.gameObject;
            pGVar38[(lVar11) + (-(4))] = pGVar7;
            pUVar39 = this.OIFEHGJDJHF;
            pTVar8 = this.JJMOAMBLDHO;
            fStack_74 = fVar37;
            pSVar19 = UtilityClass.StrFormat("Group_Cha/Class/Awaken/Star{0}", ((int)fStack_74).ToString());
            pTVar8 = pTVar8.Find(pSVar19);
            pUVar17 = pTVar8.GetComponent<UISprite>();
            pUVar39[(lVar11) + (-(4))] = pUVar17;
            lVar11 = (lVar11) + (1);
        } while ((lVar11) != (10));
        uVar35 = 0;
        do
        {
            pUVar9 = this.IJKMFCGDECC;
            pTVar8 = this.JJMOAMBLDHO;
            pSVar19 = UtilityClass.StrFormat("Group_Toggle/Grid/Toggle{0}", uVar35.ToString());
            pTVar8 = pTVar8.Find(pSVar19);
            pUVar10 = pTVar8.GetComponent<UIToggle>();
            uVar1 = (uVar35) + (1);
            pUVar9[uVar35] = pUVar10;
            uVar35 = uVar1;
        } while ((uVar1) != (8));
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Cha/Grid/Btn_User");
        pUVar21 = pTVar8.GetComponent<UIButton>();
        this.MPBPMADGLJI = pUVar21;
        EventDelegate.Set(pUVar21.onClick, ClickForum);
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Cha/Grid/UI_Collection_Info_Popup_Btn_Story");
        pUVar21 = pTVar8.GetComponent<UIButton>();
        this.OCDAJEPOGFG = pUVar21;
        EventDelegate.Set(pUVar21.onClick, () =>
        {
            UIManager this_00;
            UI_Collection_Story_Popup this_01;
            Transform this_02;
            Vector3 LBIEJNHOAKH;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Story_Popup) as UI_Collection_Story_Popup;
            this_02 = this.JJMOAMBLDHO.transform;
            LBIEJNHOAKH = this_02.localPosition;
            this_01.Init(LBIEJNHOAKH, this.NGGAIBLPEGG.mID);
            return;
        });
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Cha/Grid");
        pUVar15 = pTVar8.GetComponent<UIGrid>();
        this.JHPCPNGINAI = pUVar15;
        pUVar15.Reposition();
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Toggle/Grid");
        pUVar15 = pTVar8.GetComponent<UIGrid>();
        this.BBEOEJDINAH = pUVar15;
        pUVar23 = new UILabel[8];
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Data_Attack");
        pUVar16 = pTVar8.GetComponent<UILabel>();
        pUVar23[0] = pUVar16;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Data_Defence");
        pUVar16 = pTVar8.GetComponent<UILabel>();
        pUVar23[1] = pUVar16;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Data_Coop");
        pUVar16 = pTVar8.GetComponent<UILabel>();
        pUVar23[2] = pUVar16;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Data_HP");
        pUVar16 = pTVar8.GetComponent<UILabel>();
        pUVar23[3] = pUVar16;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Data_Property");
        pUVar16 = pTVar8.GetComponent<UILabel>();
        pUVar23[4] = pUVar16;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Data_Damage");
        pUVar16 = pTVar8.GetComponent<UILabel>();
        pUVar23[5] = pUVar16;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Data_Hit");
        pUVar16 = pTVar8.GetComponent<UILabel>();
        pUVar23[6] = pUVar16;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Data_Resistance");
        pUVar16 = pTVar8.GetComponent<UILabel>();
        pUVar23[7] = pUVar16;
        this.EMFHFFAKFHO = pUVar23;
        pUVar23 = new UILabel[8];
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Data_Attack_Add");
        pUVar16 = pTVar8.GetComponent<UILabel>();
        pUVar23[0] = pUVar16;
        pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Data_Defence_Add");
        pUVar16 = pTVar8.GetComponent<UILabel>();
        pUVar23[1] = pUVar16;
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Data_Coop_Add");
            pUVar16 = pTVar8.GetComponent<UILabel>();
            pUVar23[2] = pUVar16;
            pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Data_HP_Add");
            pUVar16 = pTVar8.GetComponent<UILabel>();
            pUVar23[3] = pUVar16;
            pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Data_Property_Add");
            pUVar16 = pTVar8.GetComponent<UILabel>();
            pUVar23[4] = pUVar16;
            pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Data_Damage_Add");
            pUVar16 = pTVar8.GetComponent<UILabel>();
            pUVar23[5] = pUVar16;
            pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Data_Hit_Add");
            pUVar16 = pTVar8.GetComponent<UILabel>();
            pUVar23[6] = pUVar16;
            pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Data_Resistance_Add");
            pUVar16 = pTVar8.GetComponent<UILabel>();
            pUVar23[7] = pUVar16;
            this.MCPOPIKIDAP = pUVar23;
            pTVar8 = this.JJMOAMBLDHO.Find("Title/Label_Title");
            pUVar16 = pTVar8.GetComponent<UILabel>();
            this.HMGMLAPEKHK = pUVar16;
            pTVar8 = this.transform;
            pTVar8 = pTVar8.Find("3DChar/PosMove/Position");
            pGVar7 = pTVar8.gameObject;
            pUVar24 = pGVar7.AddComponent<UI_CommonRolling>();
            this.HJNNPIKBPHB = pUVar24;
            pTVar8 = this.JJMOAMBLDHO.Find("Btn_Exit");
            pUVar21 = pTVar8.GetComponent<UIButton>();
            this.ENILOOKMOIE = pUVar21;
            EventDelegate.Set(pUVar21.onClick, ClickBack);
            pUVar21 = this.ENILOOKMOIE;
            this_00 = UPTutorialManager.Instance;
            bVar3 = this_00.IsRunning;
            pUVar21.enabled = !bVar3;
            pTVar8 = this.transform;
            pTVar8 = pTVar8.Find("3DChar/PosNotMove/Btn_PlayIdle");
            pGVar7 = pTVar8.gameObject;
            pUVar25 = pGVar7.AddComponent<UI_Common_PlayIdle>();
            this.PKDJNOMFNPB = pUVar25;
            pUVar5 = UIManager.Instance;
            this_01 = pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip) as UI_Popup_Skill_Tooltip;
            if ((this_01) == (null))
            {
                this.JGFBBHBALBD = null;
            }
            ppUVar36 = this.JGFBBHBALBD;
            ppUVar36 = this_01;
            this_01.Init();
            pTVar8 = this.JJMOAMBLDHO.Find("Group_Skill/ToolTipPosition");
            pTVar26 = ppUVar36.transform;
            pTVar26.parent = pTVar8;
            pTVar26 = ppUVar36.transform;
            VVar40 = pTVar8.position;
            pTVar26.position = VVar40;
            pGVar7 = ppUVar36.gameObject;
            UtilityClass.SetActiveSafe(pGVar7, false);
            pUVar5 = UIManager.Instance;
            this_02 = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
            MKIHBKGJBNC = null;
            bVar3 = this_02 != null;
            if (bVar3)
            {
                MKIHBKGJBNC = Array.Empty<UI_TopInfo.eGOODS>();
                this_02.ShowOtherType(MKIHBKGJBNC);
            }
            this.Set3DCamera();
            this.ENKPJPCKABC = false;
            pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Category_Main");
            pUVar16 = pTVar8.GetComponent<UILabel>();
            pTVar27 = TableManager.Instance;
            pSVar19 = pTVar27.GetDescription("common1001");
            pTVar27 = TableManager.Instance;
            pSVar28 = pTVar27.GetDescription("common1002");
            pTVar27 = TableManager.Instance;
            pSVar29 = pTVar27.GetDescription("common1003");
            pTVar27 = TableManager.Instance;
            pSVar30 = pTVar27.GetDescription("common1004");
            pSVar19 = UtilityClass.StrFormat("{0}\n{1}\n{2}\n{3}", pSVar19, pSVar28, pSVar29, pSVar30);
            pUVar16.text = pSVar19;
            pTVar8 = this.JJMOAMBLDHO.Find("Group_Label_Stat/Label_Category_Sub");
            pUVar16 = pTVar8.GetComponent<UILabel>();
            pTVar27 = TableManager.Instance;
            pSVar19 = pTVar27.GetDescription("common1005");
            pTVar27 = TableManager.Instance;
            pSVar28 = pTVar27.GetDescription("common1006");
            pTVar27 = TableManager.Instance;
            pSVar29 = pTVar27.GetDescription("common1007");
            pTVar27 = TableManager.Instance;
            pSVar30 = pTVar27.GetDescription("common1008");
            pSVar19 = UtilityClass.StrFormat("{0}\n{1}\n{2}\n{3}", pSVar19, pSVar28, pSVar29, pSVar30);
            pUVar16.text = pSVar19;
            pTVar8 = this.transform;
            pTVar8 = pTVar8.Find("2D/Group_Cha/Grid/UI_Collection_Info_Popup_Btn_Collect_Effect");
            pGVar7 = pTVar8.gameObject;
            pUVar31 = pGVar7.AddComponent<UI_Char_Info_Btn_Collection_Effect>();
            this.JHLLCPPOHNF = pUVar31;
            pUVar31.mEvent = CharCollectionEffectClick;
            pTVar8 = this.LOOBBJGDEEF.Find("3DChar/PosNotMove/Btn_PlayIdle");
            pGVar7 = pTVar8.gameObject;
            this.NKLBAGOIKLK = pGVar7;
            pTVar8 = this.transform;
            if ((pTVar8) != (null))
            {
                pTVar8 = pTVar8.Find("3DChar/PosMove");
                pTVar8 = pTVar8.transform;
                VStack_90 = new(100, 0, 0);
                if ((pTVar8) != (null))
                {
                    VVar40 = VStack_90;
                    pTVar8.localPosition = VVar40;
                    return;
                }
            }
        }
    }

    private void Set3DCamera()
    {
        throw new NotImplementedException();
    }

    private void CharCollectionEffectClick()
    {
        throw new NotImplementedException();
    }

    private void ClickForum()
    {
        throw new NotImplementedException();
    }

    internal void Pause3DCharAni()
    {
        throw new NotImplementedException();
    }

    internal void Resume3DCharAni()
    {
        throw new NotImplementedException();
    }

    public void Set(CharacterTableStr HPFPEOIINDC)
    {
        throw new NotImplementedException();
    }

    public void SetDirectionOnly(CharacterTableStr HPFPEOIINDC, Action CLMJEMIFADL)
    {
        throw new NotImplementedException();
    }
}