using Kino;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UI_TopInfo;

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

    public ECHAR_ATTACK_RANGE_TYPE CurrentMove
    {
        get
        {
            ECHAR_ATTACK_RANGE_TYPE uVar1;
            bool bVar2;
            UIToggle[] pUVar4;
            UIToggle x;
            ECHAR_ATTACK_RANGE_TYPE uVar5;
            int uVar6;

            uVar6 = 0;
            uVar5 = 0;
            while (true)
            {
                if ((this.KHIAKEKODBG.Length) <= (uVar6))
                {
                    return (uVar5) + 1;
                }
                pUVar4 = this.KHIAKEKODBG;
                if ((pUVar4.Length) <= (uVar6))
                {
                    break;
                }
                x = pUVar4[uVar6];
                bVar2 = x != null;
                uVar1 = uVar5;
                if (bVar2)
                {
                    pUVar4 = this.KHIAKEKODBG;
                    bVar2 = pUVar4[uVar6].value;
                    uVar1 = (ECHAR_ATTACK_RANGE_TYPE)uVar6;
                    if (!(bVar2))
                    {
                        uVar1 = uVar5;
                    }
                }
                uVar5 = uVar1;
                uVar6 = (uVar6) + (1);
            }
            return ECHAR_ATTACK_RANGE_TYPE.NONE;
        }
    }

    public int CurrentGrade
    {
        get
        {
            int uVar1;
            bool bVar2;
            UIToggle[] pUVar4;
            UIToggle x;
            int uVar5;
            int uVar6;

            uVar6 = 0;
            uVar5 = 0;
            while (true)
            {
                if ((this.IJKMFCGDECC.Length) <= (uVar6))
                {
                    return (uVar5) + (1);
                }
                pUVar4 = this.IJKMFCGDECC;
                if ((pUVar4.Length) <= (uVar6))
                {
                    break;
                }
                x = pUVar4[uVar6];
                bVar2 = x != null;
                uVar1 = uVar5;
                if (bVar2)
                {
                    pUVar4 = this.IJKMFCGDECC;
                    bVar2 = pUVar4[uVar6].value;
                    uVar1 = uVar6;
                    if (!(bVar2))
                    {
                        uVar1 = uVar5;
                    }
                }
                uVar5 = uVar1;
                uVar6 = (uVar6) + (1);
            }
            return 0;
        }
    }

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
        bool bVar2;
        EGRAPHIC_QUALITY_TYPE EODEHPPLFGM;
        UIManager pUVar3;
        SystemOption this_00;
        GameObject BGPFPBHEKJL;
        UI_TopInfo this_01;
        eGOODS[] MKIHBKGJBNC;
        UI_Popup_Skill_Tooltip x;

        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Collection_Effect_Popup);
        if ((this.ENKPJPCKABC) == (false))
        {
            EODEHPPLFGM = (EGRAPHIC_QUALITY_TYPE) LocalPlayerData.GetInt(LocalPlayerData.Type.GRAPHIC_QUALITY);
            this_00 = SystemOption.Instance;
            this_00.SetGraphicQualityShader(EODEHPPLFGM, -(1));
            x = this.JGFBBHBALBD;
            bVar2 = x != null;
            if (bVar2)
            {
                BGPFPBHEKJL = this.JGFBBHBALBD.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                this.JGFBBHBALBD = null;
                pUVar3 = UIManager.Instance;
                pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
            }
            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup);
            pUVar3 = UIManager.Instance;
            this_01 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
            bVar2 = this_01 == null;
            if (bVar2)
            {
                pUVar3 = UIManager.Instance;
                this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
            }
            MKIHBKGJBNC = new UI_TopInfo.eGOODS[2];
            MKIHBKGJBNC[1] = UI_TopInfo.eGOODS.CASH;
            this_01.ShowOtherType(MKIHBKGJBNC);
            if ((this.MLGGBJFANOP) != (null))
            {
                this.MLGGBJFANOP.Invoke();
            }
        }
        return;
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
            this.JGFBBHBALBD = this_01;
            ppUVar36 = this.JGFBBHBALBD;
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

    public void Set3DCamera()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        Transform pTVar4;
        Camera this_00;
        UIManager pUVar5;
        float fVar6;
        Rect RVar8;
        Vector3 VVar9;
        Rect RStack_60;
        Rect RStack_50;

        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("3DChar/PosMove/Camera");
        this_00 = pTVar4.GetComponent<Camera>();
        pUVar5 = UIManager.Instance;
        RVar8 = pUVar5.mViewportRect;
        RStack_50 = RVar8;
        iVar2 = Screen.height;
        iVar3 = Screen.width;
        fVar6 = Inlined.FUN_02667870(RStack_50);
        fVar6 = (fVar6) * (((iVar2) / ((float)iVar3)) * (0.548f));
        RStack_60 = new();
        Inlined.FUN_026676e8(((1.0f) - (fVar6)) * (0.5f), 0.0f, fVar6, 1.0f, ref RStack_60);
        RVar8 = RStack_60;
        this_00.rect = RVar8;
        pUVar5 = UIManager.Instance;
        bVar1 = pUVar5.IsMoreThanDefaultRatio();
        if (bVar1)
        {
            iVar2 = Screen.height;
            iVar3 = Screen.width;
            if (((iVar2) / ((float)iVar3)) <= (2.1f))
            {
                fVar6 = 35.0f;
            }
            else
            {
                fVar6 = 40.0f;
            }
            this_00.fieldOfView = fVar6;
            pTVar4 = this_00.transform;
            VVar9 = pTVar4.localPosition;
            pTVar4 = this_00.transform;
            VVar9.y = 1.65f;
            pTVar4.localPosition = VVar9;
        }
        return;
    }

    public void CharCollectionEffectClick()
    {
        UIManager this_00;
        UI_Collection_Effect_Popup this_01;
        GameObject pGVar3;
        Transform pTVar4;
        CharacterObj GStack_1c0;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Effect_Popup) as UI_Collection_Effect_Popup;
        var auStack_100 = this.FHKHNNOKAMK;
        GStack_1c0 = auStack_100;
        this_01.CollectionFromCollectionEffectSetting(GStack_1c0);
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

    public void ClickForum()
    {
        UIManager this_00;
        UI_Collection_Forum_Popup this_01;
        ViewPawn pVVar4;
        CharacterTableStr GStack_1a8;

        if ((this.ENKPJPCKABC) == (false))
        {
            pVVar4 = this.FEALHMHJPAO;
            this.ENKPJPCKABC = true;
            pVVar4.PlayShader_Base();
            this.FEALHMHJPAO.SetShaderValue_Dissolve(0.0f);
            this.JGFBBHBALBD.FadeOut();
            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Forum_Popup) as UI_Collection_Forum_Popup;
            var auStack_f0 = this.NGGAIBLPEGG;
            GStack_1a8 = auStack_f0;
            this_01.Set(GStack_1a8, () =>
            {
                this.ENKPJPCKABC = false;
                this.SetHide(true);
                return;
            });
        }
        return;
    }

    public void Pause3DCharAni()
    {
        bool bVar1;
        GameObject x;

        x = this.NKLBAGOIKLK;
        bVar1 = x != null;
        if (bVar1)
        {
            this.PKDJNOMFNPB.PauseAnimation();
            return;
        }
        return;
    }

    public void Resume3DCharAni()
    {
        bool bVar1;
        GameObject x;

        x = this.NKLBAGOIKLK;
        bVar1 = x != null;
        if (bVar1)
        {
            this.PKDJNOMFNPB.ResumeAnimation();
            return;
        }
        return;
    }

    public void Set(CharacterTableStr HPFPEOIINDC)
    {
        bool bVar2;
        int iVar3;
        TableManager this_00;
        UserInfo this_01;
        List<int> this_02;
        GameObject pGVar7;
        CharacterTableStr HPFPEOIINDC_00;
        UIGrid pUVar8;
        UIToggle[] pUVar9;
        int uVar10;
        UI_Char_Info_Btn_Collection_Effect this_03;
        string this_04;
        UIToggle this_05;
        List<EventDelegate> pLVar11;
        int uVar12;
        CharacterObj GStack_358;
        CharacterObj GStack_1d8;
        CharacterTableStr GStack_118;

        this.NGGAIBLPEGG = HPFPEOIINDC;
        this_00 = TableManager.Instance;
        var GStack_1d8_00 = this_00.GetAttackRangeTable(this.NGGAIBLPEGG.mAttackRangeTableID);
        pUVar9 = this.KHIAKEKODBG;
        uVar12 = 0;
        if ((GStack_1d8_00.mAttackRangeTypeEnum) != (0))
        {
            uVar12 = ((int)GStack_1d8_00.mAttackRangeTypeEnum) - (1);
        }
        pUVar9[uVar12].Set(true, false);
        uVar12 = 0;
        while (true)
        {
            if ((this.KHIAKEKODBG.Length) <= (uVar12))
            {
                break;
            }
            var toggleIndex = uVar12;
            pUVar9 = this.KHIAKEKODBG;
            pLVar11 = pUVar9[uVar12].onChange;
            EventDelegate.Set(pLVar11, () =>
            {
                this.ToggleMove(toggleIndex);
                return;
            });
            uVar12 = (uVar12) + (1);
        }
        if ((this.NGGAIBLPEGG.mIsAwaken) == (false))
        {
            pUVar9 = this.IJKMFCGDECC;
            var bVar1_00 = this.NGGAIBLPEGG.mGrade;
            this_05 = pUVar9[(bVar1_00) - (1)];
        }
        else
        {
            pUVar9 = this.IJKMFCGDECC;
            if ((this.NGGAIBLPEGG.mLegendType) == (0))
            {
                this_05 = pUVar9[6];
            }
            else
            {
                this_05 = pUVar9[7];
            }
        }
        this_05.Set(true, false);
        uVar10 = 0;
        do
        {
            var gradeIndex = uVar10;
            pUVar9 = this.IJKMFCGDECC;
            pLVar11 = pUVar9[uVar10].onChange;
            EventDelegate.Set(pLVar11, () =>
            {
                this.ToggleGrade(gradeIndex);
                return;
            });
            uVar10 = (uVar10) + (1);
        } while ((uVar10) != (8));
        this.CreateCharList();
        this.SetGradeToggle();
        this.SetInfo();
        this.SetSkill();
        GStack_118 = this.NGGAIBLPEGG;
        HPFPEOIINDC_00 = GStack_118;
        this.Set3dChar(HPFPEOIINDC_00);
        this.SetTest();
        iVar3 = this.NGGAIBLPEGG.mID;
        var bVar1 = this.NGGAIBLPEGG.mMaxLevel;
        GStack_1d8 = UtilityClass.ChangeToInitCharObj(iVar3, bVar1);
        this.FHKHNNOKAMK = GStack_1d8;
        this_01 = UserInfo.Instance;
        var auStack_298 = this.FHKHNNOKAMK;
        GStack_358 = auStack_298;
        this_02 = this_01.GetMyCharDirection(GStack_358);
        this.FHKHNNOKAMK.mDirectionList = this_02;
        this_03 = this.JHLLCPPOHNF;
        if ((HPFPEOIINDC.mMaterial_type) == (0))
        {
            iVar3 = this_02.Count;
            this_03.MedalShow(iVar3);
            pGVar7 = this.JHLLCPPOHNF.gameObject;
            bVar2 = true;
        }
        else
        {
            pGVar7 = this_03.gameObject;
            bVar2 = false;
        }
        pGVar7.SetActive(bVar2);
        bVar2 = string.IsNullOrEmpty(this.NGGAIBLPEGG.mCollectionCharStoryDescStr);
        if (!(bVar2))
        {
            this_04 = this.NGGAIBLPEGG.mCollectionCharStoryDescStr;
            iVar3 = this_04.Length;
            if ((1) < (iVar3))
            {
                pGVar7 = this.OCDAJEPOGFG.gameObject;
                bVar2 = true;
                UtilityClass.SetActiveSafe(pGVar7, bVar2);
                pUVar8 = this.JHPCPNGINAI;
                pUVar8.Reposition();
                return;
            }
        }
        pGVar7 = this.OCDAJEPOGFG.gameObject;
        bVar2 = false;
        UtilityClass.SetActiveSafe(pGVar7, bVar2);
        pUVar8 = this.JHPCPNGINAI;
        pUVar8.Reposition();
        return;
    }

    public void SetDirectionOnly(CharacterTableStr HPFPEOIINDC, Action CLMJEMIFADL)
    {
        int uVar1;
        int iVar3;
        TableManager this_00;
        Callback pEVar6;
        UserInfo this_01;
        List<int> this_02;
        GameObject pGVar7;
        bool value;
        CharacterTableStr HPFPEOIINDC_00;
        int uVar8;
        UIToggle[] pUVar9;
        UI_Char_Info_Btn_Collection_Effect this_03;
        UIToggle this_04;
        List<EventDelegate> pLVar11;
        CharacterObj GStack_358;
        CharacterObj GStack_1d8;
        CharacterTableStr GStack_118;

        this.NGGAIBLPEGG = HPFPEOIINDC;
        this.MLGGBJFANOP = CLMJEMIFADL;
        this_00 = TableManager.Instance;
        var GStack_1d8_00 = this_00.GetAttackRangeTable(this.NGGAIBLPEGG.mAttackRangeTableID);
        pUVar9 = this.KHIAKEKODBG;
        uVar1 = 0;
        if ((GStack_1d8_00.mAttackRangeTypeEnum) != (0))
        {
            uVar1 = ((int)GStack_1d8_00.mAttackRangeTypeEnum) - (1);
        }
        pUVar9[uVar1].Set(true, false);
        uVar8 = 0;
        while (true)
        {
            if ((this.KHIAKEKODBG.Length) <= (uVar8))
            {
                if ((this.NGGAIBLPEGG.mIsAwaken) == (false))
                {
                    pUVar9 = this.IJKMFCGDECC;
                    var bVar2_00 = this.NGGAIBLPEGG.mGrade;
                    this_04 = pUVar9[(bVar2_00) - (1)];
                }
                else
                {
                    pUVar9 = this.IJKMFCGDECC;
                    if ((this.NGGAIBLPEGG.mLegendType) == ELEGEND_CHAR_TYPE.NORMAL)
                    {
                        this_04 = pUVar9[6];
                    }
                    else
                    {
                        this_04 = pUVar9[7];
                    }
                }
                this_04.Set(true, false);
                var uVar10 = 0;
                do
                {
                    var gradeIndex = uVar10;
                    pUVar9 = this.IJKMFCGDECC;
                    pLVar11 = pUVar9[uVar10].onChange;
                    EventDelegate.Set(pLVar11, () =>
                    {
                        this.ToggleGrade(gradeIndex);
                        return;
                    });
                    uVar10 = (uVar10) + (1);
                } while ((uVar10) != (8));
                this.CreateCharList();
                this.SetGradeToggle();
                this.SetInfo();
                this.SetSkill();
                GStack_118 = this.NGGAIBLPEGG;
                HPFPEOIINDC_00 = GStack_118;
                this.Set3dChar(HPFPEOIINDC_00);
                this.SetTest();
                iVar3 = this.NGGAIBLPEGG.mID;
                var bVar2 = this.NGGAIBLPEGG.mMaxLevel;
                GStack_1d8 = UtilityClass.ChangeToInitCharObj(iVar3, bVar2);
                this.FHKHNNOKAMK = GStack_1d8;
                this_01 = UserInfo.Instance;
                var auStack_298 = this.FHKHNNOKAMK;
                GStack_358 = auStack_298;
                this_02 = this_01.GetMyCharDirection(GStack_358);
                this.FHKHNNOKAMK.mDirectionList = this_02;
                this_03 = this.JHLLCPPOHNF;
                if ((HPFPEOIINDC.mMaterial_type) == (0))
                {
                    iVar3 = this_02.Count;
                    this_03.MedalShow(iVar3);
                    pGVar7 = this.JHLLCPPOHNF.gameObject;
                    value = true;
                }
                else
                {
                    pGVar7 = this_03.gameObject;
                    value = false;
                }
                pGVar7.SetActive(value);
                return;
            }
            var toggleIndex = uVar8;
            pUVar9 = this.KHIAKEKODBG;
            if ((pUVar9[uVar8]) == (null))
            {
                break;
            }
            pLVar11 = pUVar9[uVar8].onChange;
            EventDelegate.Set(pLVar11, () =>
            {
                this.ToggleMove(toggleIndex);
                return;
            });
            if ((uVar1) != (uVar8))
            {
                pUVar9 = this.KHIAKEKODBG;
                pGVar7 = pUVar9[uVar8].gameObject;
                UtilityClass.SetActiveSafe(pGVar7, false);
            }
            uVar8 = (uVar8) + (1);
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

    public void CreateCharList()
    {
        bool bVar2;
        int iVar3;
        TableManager pTVar4;
        Dictionary<int, CharacterTableStr> pDVar5;
        bool uVar6;
        int key;
        Dictionary<ECHAR_ATTACK_RANGE_TYPE, Dictionary<int, CharacterTableStr>> this_00;
        
        iVar3 = this.OCCEDKJKDOM.Count;
        if ((iVar3) == (0))
        {
            pTVar4 = TableManager.Instance;
            pDVar5 = pTVar4.GetAllCharacterTable();
            var DStack_2d0_00 = pDVar5.GetEnumerator();
            var auStack_138 = DStack_2d0_00;
            uVar6 = auStack_138.MoveNext();
            while (uVar6)
            {
                var DStack_2d0 = auStack_138.Current;
                var auStack_1f8 = DStack_2d0;
                var GStack_478 = auStack_1f8.Value;
                if ((GStack_478.mCollection) != (0))
                {
                    DStack_2d0 = auStack_138.Current;
                    auStack_1f8 = DStack_2d0;
                    GStack_478 = auStack_1f8.Value;
                    if ((((GStack_478.mHideColliection) != (1)) || EditorGameOption.IsAbiMode || Application.isEditor))
                    {
                        pTVar4 = TableManager.Instance;
                        DStack_2d0 = auStack_138.Current;
                        auStack_1f8 = DStack_2d0;
                        var auStack_388 = auStack_1f8.Value;
                        var GStack_3b8 = pTVar4.GetAttackRangeTable(auStack_388.mAttackRangeTableID);
                        var bVar1 = GStack_3b8.mAttackRangeTypeEnum;
                        auStack_1f8 = auStack_138.Current;
                        var auStack_530 = auStack_1f8.Value;
                        key = auStack_530.mGrade;
                        var auStack_5f0 = auStack_138.Current;
                        auStack_1f8 = auStack_5f0;
                        var auStack_6a8 = auStack_1f8.Value;
                        if (auStack_6a8.mIsAwaken != false)
                        {
                            DStack_2d0 = auStack_138.Current;
                            auStack_1f8 = DStack_2d0;
                            GStack_478 = auStack_1f8.Value;
                            key = 7;
                            if ((GStack_478.mLegendType) != (0))
                            {
                                key = 8;
                            }
                        }
                        DStack_2d0 = auStack_138.Current;
                        auStack_1f8 = DStack_2d0;
                        GStack_478 = auStack_1f8.Value;
                        if ((GStack_478.mCharacterGroupUID) == (this.NGGAIBLPEGG.mCharacterGroupUID))
                        {
                            bVar2 = this.OCCEDKJKDOM.ContainsKey(bVar1);
                            if (!(bVar2))
                            {
                                this_00 = this.OCCEDKJKDOM;
                                pDVar5 = new();
                                this_00.Add(bVar1, pDVar5);
                            }
                            pDVar5 = this.OCCEDKJKDOM[bVar1];
                            DStack_2d0 = auStack_138.Current;
                            auStack_1f8 = DStack_2d0;
                            GStack_478 = auStack_1f8.Value;
                            pDVar5[key] = GStack_478;
                        }
                    }
                }
                uVar6 = auStack_138.MoveNext();
            }
        }
        return;
    }

    public void Set3dChar(CharacterTableStr HPFPEOIINDC)
    {
        bool bVar1;
        int BNIBFABJFMI;
        GameObject obj;
        TableManager this_00;
        UPResourceManager this_01;
        GameObject this_02;
        GameObject this_03;
        Animator this_04;
        Transform this_05;
        Transform value;
        IEnumerator pIVar2;
        ViewPawn pVVar4;
        UI_CommonRolling KIKPINKHBOO;
        CharRscTableStr GStack_b8;

        pVVar4 = this.FEALHMHJPAO;
        bVar1 = pVVar4 != null;
        if (bVar1)
        {
            obj = this.FEALHMHJPAO.gameObject;
            DestroyImmediate(obj);
        }
        this.StopAllCoroutines();
        this_00 = TableManager.Instance;
        BNIBFABJFMI = Inlined.FUN_01a25718(HPFPEOIINDC);
        GStack_b8 = this_00.GetCharResourceTable(BNIBFABJFMI);
        bVar1 = string.IsNullOrEmpty(GStack_b8.mTableIDStr);
        if (!(bVar1))
        {
            this_01 = UPResourceManager.Instance;
            this_02 = this_01.LoadResource<GameObject>(GStack_b8.mPrefabNameStr, null, -(1), null, UPSoundManager.Type.None);
            pVVar4 = this_02.AddComponent<ViewPawn>();
            this.FEALHMHJPAO = pVVar4;
            pVVar4.SetCharacterTable(HPFPEOIINDC.mID, false);
            this_03 = this.FEALHMHJPAO.gameObject;
            this_04 = this_03.GetComponentInChildren<Animator>();
            this_04.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            this_05 = this.FEALHMHJPAO.transform;
            value = this.HJNNPIKBPHB.transform;
            this_05.parent = value;
            this.FEALHMHJPAO.InActiveBottomShadow();
            var this_06 = this.PKDJNOMFNPB;
            this_06.SetViewPawn(this.FEALHMHJPAO);
            pIVar2 = this.SetDissolve(this.FEALHMHJPAO);
            this.StartCoroutine(pIVar2);
            pIVar2 = this.PlayAni(this.FEALHMHJPAO);
            this.StartCoroutine(pIVar2);
            pVVar4 = this.FEALHMHJPAO;
            KIKPINKHBOO = this.HJNNPIKBPHB;
            pIVar2 = UIUtilityClass.SetCharPosition(pVVar4, KIKPINKHBOO, false, true);
            this.StartCoroutine(pIVar2);
        }
        return;
    }

    public void SetGradeToggle()
    {
        ELEGEND_CHAR_TYPE iVar1;
        bool bVar2;
        int iVar3;
        TableManager this_00;
        List<CharacterTableStr> pLVar4;
        GameObject BGPFPBHEKJL;
        int iVar6;
        UIGrid pUVar7;
        int uVar8;
        UIToggle[] pUVar9;
        int uVar10;

        uVar10 = 0;
        do
        {
            if ((this.IJKMFCGDECC.Length) <= (uVar10))
            {
                pUVar7 = this.BBEOEJDINAH;
                if ((pUVar7) != (null))
                {
                    pUVar7.Reposition();
                    return;
                }
            }
            iVar1 = this.NGGAIBLPEGG.mLegendType;
            if ((iVar1) == ELEGEND_CHAR_TYPE.NONE)
            {
                this_00 = TableManager.Instance;
                pLVar4 = this_00.GetCharacterTableListByGroupId(this.NGGAIBLPEGG.mCharacterGroupUID);
                pLVar4 = pLVar4.FindAll((CharacterTableStr LGMPNDOONNL) =>
                {
                    if ((LGMPNDOONNL.mCharacterGroupUID) == (this.NGGAIBLPEGG.mCharacterGroupUID))
                    {
                        return (LGMPNDOONNL.mLegendType) == ELEGEND_CHAR_TYPE.NORMAL;
                    }
                    return false;
                });
                iVar3 = pLVar4.Count;
                if ((0) < (iVar3))
                {
                    iVar6 = (this.NGGAIBLPEGG.mBorn_grade) - (1);
                    bVar2 = (iVar6) <= (uVar10);
                }
                else
                {
                    if ((uVar10) < ((this.IJKMFCGDECC.Length) + (-(1))))
                    {
                        bVar2 = ((this.NGGAIBLPEGG.mBorn_grade) - (1)) <= (uVar10);
                    }
                    else
                    {
                        bVar2 = false;
                    }
                    bVar2 = !(bVar2);
                    bVar2 = !(bVar2);
                }
            }
            else
            {
                iVar6 = (this.NGGAIBLPEGG.mBorn_grade) - (1);
                if ((iVar1) == ELEGEND_CHAR_TYPE.NORMAL)
                {
                    bVar2 = (iVar6) <= (uVar10);
                }
                else
                {
                    if ((iVar6) <= (uVar10))
                    {
                        bVar2 = (uVar10) == ((this.IJKMFCGDECC.Length) - (2U));
                        bVar2 = !(bVar2);
                    }
                    else
                    {
                        bVar2 = false;
                    }
                }
            }
            pUVar9 = this.IJKMFCGDECC;
            BGPFPBHEKJL = pUVar9[uVar10].gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar2);
            if ((this.NGGAIBLPEGG.mIsAwaken) == (false))
            {
                uVar8 = (this.NGGAIBLPEGG.mBorn_grade) - (1);
            }
            else
            {
                uVar8 = 6;
                if ((this.NGGAIBLPEGG.mLegendType) != (0))
                {
                    uVar8 = 7;
                }
            }
            pUVar9 = this.IJKMFCGDECC;
            pUVar9[uVar10].Set((uVar10) == (uVar8), true);
            uVar10 = (uVar10) + (1);
        } while (true);
    }

    public void SetInfo()
    {
        ELEGEND_CHAR_TYPE OMFLOJFMKNO;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO_00;
        int iVar2;
        TableManager pTVar3;
        string pSVar4;
        List<EquipmentObj> this_00;
        UILabel pUVar7;
        UISprite pUVar8;
        GameObject[] pGVar9;
        GameObject pGVar10;
        UISprite[] pUVar11;
        bool bVar12;
        UILabel[] pUVar16;

        this.LJGPIBIDCMC.text = this.NGGAIBLPEGG.mCharNameStr;
        this.HMGMLAPEKHK.text = this.NGGAIBLPEGG.mCharNameStr;
        pUVar7 = this.JNOCGLGJCKH;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battleready0021");
        pSVar4 = UtilityClass.StrFormat(pSVar4, this.NGGAIBLPEGG.mMaxLevel);
        pUVar7.text = pSVar4;
        pTVar3 = TableManager.Instance;
        OMFLOJFMKNO_00 = pTVar3.GetAttackRangeType(this.NGGAIBLPEGG.mAttackRangeTableID);
        pUVar8 = this.FBINJOPMAGP;
        pSVar4 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO_00, EPARTY_TYPE.USER, false);
        pUVar8.spriteName = pSVar4;
        var lVar13 = 4;
        var lVar14 = 9;
        do
        {
            pGVar9 = this.PMOLNNEONDE;
            pGVar10 = pGVar9[(lVar14) + (-(4))];
            var uVar15 = (lVar13) - (4);
            if ((this.NGGAIBLPEGG.mIsAwaken) == (false))
            {
                bVar12 = (uVar15) < (this.NGGAIBLPEGG.mGrade);
            }
            else
            {
                bVar12 = false;
            }
            UtilityClass.SetActiveSafe(pGVar10, bVar12);
            pUVar11 = this.OIFEHGJDJHF;
            pGVar10 = pUVar11[(lVar13) + (-(4))].gameObject;
            UtilityClass.SetActiveSafe(pGVar10, this.NGGAIBLPEGG.mIsAwaken);
            if ((this.NGGAIBLPEGG.mIsAwaken) != (false))
            {
                pUVar11 = this.OIFEHGJDJHF;
                pUVar8 = pUVar11[(lVar13) + (-(4))];
                OMFLOJFMKNO = this.NGGAIBLPEGG.mLegendType;
                bVar12 = this.NGGAIBLPEGG.mIsAwaken;
                pSVar4 = UIUtilityClass.GetSpriteName_CollectionGrade(OMFLOJFMKNO, (bVar12) != (false));
                pUVar8.spriteName = pSVar4;
            }
            lVar14 = (lVar14) + (-(1));
            lVar13 = (lVar13) + (1);
        } while ((lVar14) != (3));
        pUVar7 = this.BKLIDFGFKDM;
        pTVar3 = TableManager.Instance;
        var uStack_64 = this.NGGAIBLPEGG.mCharacterStatType;
        pSVar4 = UtilityClass.StrFormat("character_stat_type_txt_0{0}", uStack_64);
        pSVar4 = pTVar3.GetDescription(pSVar4);
        pUVar7.text = pSVar4;
        iVar2 = this.NGGAIBLPEGG.mID;
        var bVar1 = this.NGGAIBLPEGG.mMaxLevel;
        this_00 = new();
        var auStack_108 = UtilityClass.GetStat_Total(iVar2, bVar1, 0, this_00, this.NGGAIBLPEGG.mCharacterStatType, 0, new(), 0);
        pUVar16 = this.EMFHFFAKFHO;
        pUVar7 = pUVar16[0];
        iVar2 = auStack_108.mAttackValue;
        pSVar4 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.ATTACK, iVar2);
        pUVar7.text = pSVar4;
        pUVar16 = this.EMFHFFAKFHO;
        pUVar7 = pUVar16[1];
        iVar2 = auStack_108.mDefenseValue;
        pSVar4 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.DEFENSE, iVar2);
        pUVar7.text = pSVar4;
        pUVar16 = this.EMFHFFAKFHO;
        pUVar7 = pUVar16[2];
        iVar2 = auStack_108.mCoopAttackValue;
        pSVar4 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.COOP_ATTACK, iVar2);
        pUVar7.text = pSVar4;
        pUVar16 = this.EMFHFFAKFHO;
        pUVar7 = pUVar16[3];
        iVar2 = auStack_108.mHPValue;
        pSVar4 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.HP, iVar2);
        pUVar7.text = pSVar4;
        pUVar16 = this.EMFHFFAKFHO;
        pUVar7 = pUVar16[4];
        iVar2 = auStack_108.mCriticalRate;
        pSVar4 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.CRITICAL_HIT, iVar2);
        pUVar7.text = pSVar4;
        pUVar16 = this.EMFHFFAKFHO;
        pUVar7 = pUVar16[5];
        iVar2 = auStack_108.mCriticalDamageRate;
        pSVar4 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.CRITICAL_DAMAGE, iVar2);
        pUVar7.text = pSVar4;
        pUVar16 = this.EMFHFFAKFHO;
        pUVar7 = pUVar16[6];
        iVar2 = auStack_108.mSpellHitRate;
        pSVar4 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.SPELL_HIT, iVar2);
        pUVar7.text = pSVar4;
        pUVar16 = this.EMFHFFAKFHO;
        pUVar7 = pUVar16[7];
        iVar2 = auStack_108.mSpellResistanceRate;
        pSVar4 = UIUtilityClass.GetDescription_StatValue(ECHAR_STAT_TYPE.SPELL_RESISTANCE, iVar2);
        pUVar7.text = pSVar4;
        pUVar16 = this.MCPOPIKIDAP;
        pUVar16[0].text = string.Empty;
        pUVar16 = this.MCPOPIKIDAP;
        pUVar16[1].text = string.Empty;
        pUVar16 = this.MCPOPIKIDAP;
        pUVar16[2].text = string.Empty;
        pUVar16 = this.MCPOPIKIDAP;
        pUVar16[3].text = string.Empty;
        pUVar16 = this.MCPOPIKIDAP;
        pUVar16[4].text = string.Empty;
        pUVar16 = this.MCPOPIKIDAP;
        pUVar16[5].text = string.Empty;
        pUVar16 = this.MCPOPIKIDAP;
        pUVar16[6].text = string.Empty;
        pUVar16 = this.MCPOPIKIDAP;
        pUVar16[7].text = string.Empty;
        return;
    }

    public void SetSkill()
    {
        GameObject pGVar2;
        UI_Char_InfoSkill[] pUVar3;
        List<EventDelegate> GKMEFHBPPKM;
        int uVar4;

        uVar4 = 0;
        while (true)
        {
            if ((this.IEMADAJBJKD.Length) <= (uVar4))
            {
                break;
            }
            pUVar3 = this.IEMADAJBJKD;
            pGVar2 = pUVar3[uVar4].gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            uVar4 = (uVar4) + (1);
        }
        uVar4 = 0;
        while (true)
        {
            if ((this.OBOJMFPMHFL.Length) <= (uVar4))
            {
                break;
            }
            pUVar3 = this.OBOJMFPMHFL;
            pGVar2 = pUVar3[uVar4].gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            uVar4 = (uVar4) + (1);
        }
        pGVar2 = this.NKELNODMFJO.gameObject;
        pGVar2.SetActive(false);
        if ((((this.NGGAIBLPEGG.mLegendType) == (0)) || ((this.NGGAIBLPEGG.mIsAwaken) == (false))) || ((this.NGGAIBLPEGG.mMaterial_type) != (0)))
        {
            this.SetNormalSkill(this.IEMADAJBJKD, this.MCAPKFLCOGM);
            return;
        }
        pGVar2 = this.NKELNODMFJO.gameObject;
        pGVar2.SetActive(true);
        GKMEFHBPPKM = this.NKELNODMFJO.onChange;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            bool bVar1;

            bVar1 = this.NKELNODMFJO.value;
            if (bVar1)
            {
                this.SetChainSkill(this.OBOJMFPMHFL, this.JOEJCJLAIOM);
                return;
            }
            this.SetNormalSkill(this.OBOJMFPMHFL, this.JOEJCJLAIOM);
            return;
        });
        this.NKELNODMFJO.value = false;
        EventDelegate.Execute(this.NKELNODMFJO.onChange);
        return;
    }

    public void SetTest()
    {
        Transform this_00;
        GameObject BGPFPBHEKJL;

        this_00 = this.JJMOAMBLDHO.Find("Group_Test");
        BGPFPBHEKJL = this_00.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public IEnumerator PlayAni(ViewPawn pawn)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        IEnumerator routine;
        WaitForSeconds pWVar1;
        UI_Collection_Info_Popup this_00;
        ViewPawn this_01;

        while (true)
        {
            this_00 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                this_01 = pawn;
                DKPPOLODFOJ = -(1);
                this_01.StartAnimation_Idle();
                routine = this.EndAni(pawn);
                this_00.StartCoroutine(routine);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                pawn.StartAnimation_Stand();
            }
            if ((this_00) != (null))
            {
                pWVar1 = this_00.FMIIAJDMFPK;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar1;
                yield return HNDLHAEMIJF; continue;
            }
        }
    }

    public void SetHide(bool CCACEAKKMLO)
    {
        float fVar1;
        float fVar2;
        float fVar3;
        bool bVar4;
        Transform pTVar5;
        Transform this_00;
        GameObject pGVar6;
        Vector3 VVar7;
        Vector3 VStack_60;

        bVar4 = this == null;
        if (!(bVar4))
        {
            pTVar5 = this.transform;
            if (CCACEAKKMLO)
            {
                VStack_60 = new(0.0f, 10000.0f, 0.0f);
                fVar1 = VStack_60.z;
                fVar2 = VStack_60.y;
                fVar3 = VStack_60.x;
            }
            else
            {
                VVar7 = Vector3.zero;
                fVar1 = VVar7.z;
                fVar2 = VVar7.y;
                fVar3 = VVar7.x;
            }
            VVar7.y = fVar2;
            VVar7.x = fVar3;
            VVar7.z = fVar1;
            pTVar5.localPosition = VVar7;
            this_00 = pTVar5.Find("3DChar/PosMove/Camera");
            pGVar6 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, !(CCACEAKKMLO));
            pTVar5 = pTVar5.Find("2D/Camera");
            pGVar6 = pTVar5.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, !(CCACEAKKMLO));
        }
        return;
    }

    public void SetNormalSkill(UI_Char_InfoSkill[] GDOBMJEAJEM, UIGrid HHAEOMCMMJM)
    {
        CharacterTableStr pGVar1;
        int iVar3;
        int iVar4;
        int iVar5;
        TableManager pTVar7;
        GameObject pGVar11;
        int uVar12;
        List<SkillInfoInCharacterTableStr> pLVar13;
        UI_Char_InfoSkill pUVar14;
        SkillInfoInCharacterTableStr GVar16;

        iVar4 = 0;
        pGVar1 = this.NGGAIBLPEGG;
        while (true)
        {
            pLVar13 = this.NGGAIBLPEGG.mSkillInfoList;
            iVar3 = pLVar13.Count;
            if ((iVar3) <= (iVar4))
            {
                break;
            }
            pLVar13 = this.NGGAIBLPEGG.mSkillInfoList;
            GVar16 = pLVar13[iVar4];
            if (GVar16.mNaturalTypeEnum == ESKILL_NATURAL_TYPE.LEADER_SKILL)
            {
                pTVar7 = TableManager.Instance;
                iVar3 = Inlined.FUN_01a257f8(pGVar1);
                var GStack_c8 = pTVar7.GetSkillTable(iVar3);
                var tableLeaderSkill = GStack_c8;
                if (tableLeaderSkill.mIsHideSkill == false)
                {
                    var skillLevel = 1;
                    pUVar14 = GDOBMJEAJEM[0];
                    GStack_c8 = tableLeaderSkill;
                    var GStack_158 = GStack_c8;
                    pUVar14.SetData(GStack_158, 1, () =>
                    {
                        this.ShowSkillInfo(tableLeaderSkill, skillLevel);
                        return;
                    }, false, new(), false);
                    pGVar11 = GDOBMJEAJEM[0].gameObject;
                    UtilityClass.SetActiveSafe(pGVar11, true);
                }
            }
            iVar4 = (iVar4) + (1);
        }
        iVar4 = Inlined.FUN_01a258dc(pGVar1);
        if ((0) < (iVar4))
        {
            uVar12 = 0;
            iVar4 = 0;
            do
            {
                if ((((this.NGGAIBLPEGG.mHideColliection) != (1)) || EditorGameOption.IsAbiMode || Application.isEditor))
                {
                    pTVar7 = TableManager.Instance;
                    iVar5 = Inlined.FUN_01a259a0(pGVar1, iVar4, out _);
                    var GStack_c8 = pTVar7.GetSkillTable(iVar5);
                    var skillTable = GStack_c8;
                    if (skillTable.mIsHideSkill == false)
                    {
                        uVar12 = (uVar12) + (1);
                        var skillLevel = 1;
                        pUVar14 = GDOBMJEAJEM[uVar12];
                        GStack_c8 = skillTable;
                        var GStack_1e8 = GStack_c8;
                        pUVar14.SetData(GStack_1e8, 1, () =>
                        {
                            this.ShowSkillInfo(skillTable, skillLevel);
                            return;
                        }, false, new(), false);
                        pUVar14 = GDOBMJEAJEM[uVar12];
                        pGVar11 = pUVar14.gameObject;
                        UtilityClass.SetActiveSafe(pGVar11, true);
                    }
                }
                iVar4 = (iVar4) + (1);
                iVar5 = Inlined.FUN_01a258dc(pGVar1);
            } while ((iVar4) < (iVar5));
        }
        HHAEOMCMMJM.Reposition();
        return;
    }

    public void ToggleGrade(int FGNBLEPEEJI)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        Dictionary<int, CharacterTableStr> this_00;
        UIToggle[] pUVar4;
        UI_Popup_Skill_Tooltip x;
        Dictionary<ECHAR_ATTACK_RANGE_TYPE, Dictionary<int, CharacterTableStr>> this_01;
        CharacterTableStr GStack_280;
        
        pUVar4 = this.IJKMFCGDECC;
        bVar1 = pUVar4[FGNBLEPEEJI].value;
        if (bVar1)
        {
            x = this.JGFBBHBALBD;
            bVar1 = x != null;
            if (bVar1)
            {
                BGPFPBHEKJL = this.JGFBBHBALBD.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            }
            this_01 = this.OCCEDKJKDOM;
            var key = this.CurrentMove;
            this_00 = this_01[key];
            var auStack_1c8 = this_00[(FGNBLEPEEJI) + (1)];
            if (((auStack_1c8.mIsAwaken) != (false)) == ((this.NGGAIBLPEGG.mIsAwaken) != (false)))
            {
                bVar1 = (this.NGGAIBLPEGG.mLegendType) != (auStack_1c8.mLegendType);
            }
            else
            {
                bVar1 = true;
            }
            if ((this.NGGAIBLPEGG.mID) != (auStack_1c8.mID))
            {
                this.NGGAIBLPEGG = auStack_1c8;
                this.SetInfo();
                this.SetSkill();
                if (bVar1)
                {
                    GStack_280 = this.NGGAIBLPEGG;
                    this.Set3dChar(GStack_280);
                }
            }
        }
        return;
    }

    public void ToggleMove(int FGNBLEPEEJI)
    {
        bool bVar1;
        int key;
        GameObject BGPFPBHEKJL;
        Dictionary<int, CharacterTableStr> this_00;
        UIToggle[] pUVar4;
        UI_Popup_Skill_Tooltip x;
        CharacterTableStr GStack_270;

        pUVar4 = this.KHIAKEKODBG;
        bVar1 = pUVar4[FGNBLEPEEJI].value;
        if (bVar1)
        {
            x = this.JGFBBHBALBD;
            bVar1 = x != null;
            if (bVar1)
            {
                BGPFPBHEKJL = this.JGFBBHBALBD.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            }
            this_00 = this.OCCEDKJKDOM[(ECHAR_ATTACK_RANGE_TYPE)FGNBLEPEEJI + 1];
            key = this.CurrentGrade;
            var auStack_1b8 = this_00[key];
            if ((this.NGGAIBLPEGG.mID) != (auStack_1b8.mID))
            {
                bVar1 = this.NGGAIBLPEGG.mIsAwaken;
                this.NGGAIBLPEGG = auStack_1b8;
                this.SetInfo();
                this.SetSkill();
                if (((auStack_1b8.mIsAwaken) != (false)) != ((bVar1) != (false)))
                {
                    GStack_270 = this.NGGAIBLPEGG;
                    this.Set3dChar(GStack_270);
                }
            }
        }
        return;
    }

    public void SetChainSkill(UI_Char_InfoSkill[] GDOBMJEAJEM, UIGrid HHAEOMCMMJM)
    {
        bool bVar1;
        int iVar2;
        TableManager this_01;
        GameObject this_03;
        int FGNBLEPEEJI;
        UI_Char_InfoSkill pUVar4;
        SkillTableStr GStack_450;
        CharacterObj GStack_3c0;
        CharacterObj GStack_300;
        SkillTableStr GStack_180;
        CharacterTableStr GStack_118;

        FGNBLEPEEJI = 0;
        do
        {
            if ((GDOBMJEAJEM.Length) <= (FGNBLEPEEJI))
            {
                HHAEOMCMMJM.Reposition();
                return;
            }
            var auStack_240 = this.NGGAIBLPEGG;
            GStack_118 = auStack_240;
            iVar2 = UIUtilityClass.GetChainSkillId(GStack_118, FGNBLEPEEJI);
            if ((iVar2) == (0))
            {
                this_03 = GDOBMJEAJEM[FGNBLEPEEJI].gameObject;
                bVar1 = false;
            }
            else
            {
                this_01 = TableManager.Instance;
                GStack_180 = this_01.GetSkillTable(iVar2);
                var skillTable = GStack_180;
                GStack_300 = this.FHKHNNOKAMK;
                iVar2 = UIUtilityClass.GetChainSkillLv(GStack_300, FGNBLEPEEJI);
                if ((iVar2) == (0))
                {
                    iVar2 = 1;
                }
                GStack_3c0 = this.FHKHNNOKAMK;
                bVar1 = UIUtilityClass.IsOpenedChainSkill(GStack_3c0, FGNBLEPEEJI);
                pUVar4 = GDOBMJEAJEM[FGNBLEPEEJI];
                GStack_180 = skillTable;
                GStack_450 = GStack_180;
                pUVar4.SetData(GStack_450, iVar2, () =>
                {
                    this.ShowSkillInfo(skillTable, iVar2);
                    return;
                }, false, new(), false);
                pUVar4 = GDOBMJEAJEM[FGNBLEPEEJI];
                this_03 = pUVar4.gameObject;
                bVar1 = true;
            }
            this_03.SetActive(bVar1);
            FGNBLEPEEJI = (FGNBLEPEEJI) + (1);
        } while (true);
    }

    public IEnumerator EndAni(ViewPawn pawn)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool uVar1;
        ViewPawn pVVar2;

        while (true)
        {
            if ((DKPPOLODFOJ) < (2))
            {
                pVVar2 = pawn;
                DKPPOLODFOJ = -(1);
                uVar1 = pVVar2.IsEndPlayAnimation(EPAWN_ANIMATION_TYPE.IDLE_LOBBY);
                if (!uVar1)
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
                pawn.StartAnimation_Stand();
            }
            yield break;
        }
    }

    public IEnumerator SetDissolve(ViewPawn viewPawn)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        ViewPawn pVVar2;
        float fVar3;
        float fVar4;

        bool KAMIKOOKHKG = false;
        float BCLFKKDDFOJ = 0;
        bool GMEBAMPBJEA = false;

        while (true)
        {
            iVar1 = DKPPOLODFOJ;
            if ((iVar1) == (2))
            {
                DKPPOLODFOJ = -(1);
                if ((KAMIKOOKHKG) == (false))
                {
                    HNDLHAEMIJF = null;
                    KAMIKOOKHKG = true;
                    BCLFKKDDFOJ = 1.0f;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            else
            {
                if ((iVar1) != (1))
                {
                    if ((iVar1) != (0))
                    {
                        yield break;
                    }
                    DKPPOLODFOJ = -(1);
                    BCLFKKDDFOJ = 1.0f;
                    KAMIKOOKHKG = false;
                    GMEBAMPBJEA = false;
                    HNDLHAEMIJF = null;
                    KAMIKOOKHKG = true;
                    BCLFKKDDFOJ = 1.0f;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
                DKPPOLODFOJ = -(1);
            }
            if ((GMEBAMPBJEA) == (false))
            {
                viewPawn.PlayShader_Appear();
                GMEBAMPBJEA = true;
            }
            fVar4 = BCLFKKDDFOJ;
            if ((fVar4) <= (0.0f))
            {
                pVVar2 = viewPawn;
                if ((pVVar2) != (null))
                {
                    pVVar2.PlayShader_Base();
                    yield break;
                }
            }
            fVar3 = Time.deltaTime;
            fVar4 = (fVar4) + ((fVar3) * (-(1.5f)));
            BCLFKKDDFOJ = fVar4;
            viewPawn.SetShaderValue_Dissolve(fVar4);
            HNDLHAEMIJF = null;
            DKPPOLODFOJ = 2;
            yield return HNDLHAEMIJF; continue;
        }
    }

    public void ShowSkillInfo(SkillTableStr MJKPKLFIFEJ, int LCCGMBFNJPJ)
    {
        bool bVar1;
        GameObject this_00;
        IEnumerator routine;

        this_00 = this.gameObject;
        bVar1 = this_00.activeSelf;
        if (bVar1)
        {
            routine = this.StartShowSKillInfo();
            this.StartCoroutine(routine);
            return;
        }
        return;
    }

    public IEnumerator StartShowSKillInfo()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar3;
        int ABHFMFJJJKM;
        UIManager this_00;
        UI_Popup_Skill_Tooltip pUVar4;
        UI_Char_InfoSkill this_02;
        Transform this_03;
        Transform pTVar6;
        UI_Char_InfoSkill y;
        UI_Collection_Info_Popup pUVar8;
        Vector3 value;
        SkillTableStr GStack_2c0;
        CharacterTableStr GStack_258;
        SkillTableStr GStack_1a0;

        UI_Char_InfoSkill PBOMDDGEJFK = null;

        while (true)
        {
            pUVar8 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                this_00 = UIManager.Instance;
                pUVar4 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip) as UI_Popup_Skill_Tooltip;
                pUVar8.JGFBBHBALBD = pUVar4;
                pUVar4.Init();
                PBOMDDGEJFK = null;
            }
            var this_01 = Inlined.FUN_0161ee04(UICamera.lastHit);
            this_02 = this_01.GetComponent<UI_Char_InfoSkill>();
            bVar3 = this_02 != null;
            if (bVar3)
            {
                y = PBOMDDGEJFK;
                bVar3 = this_02 != y;
                if (bVar3)
                {
                    pUVar4 = pUVar8.JGFBBHBALBD;
                    var auStack_138 = pUVar8.NGGAIBLPEGG;
                    var sVar2 = pUVar8.NGGAIBLPEGG.mAttackRangeTableID;
                    GStack_1a0 = this_02.mTableSkill;
                    ABHFMFJJJKM = this_02.mSkillLevel;
                    GStack_258 = auStack_138;
                    GStack_2c0 = GStack_1a0;
                    pUVar4.SetData_1(GStack_258, sVar2, GStack_2c0, ABHFMFJJJKM);
                    pUVar4 = pUVar8.JGFBBHBALBD;
                    this_03 = pUVar4.transform;
                    pTVar6 = pUVar8.JJMOAMBLDHO.Find("Group_Skill/ToolTipPosition");
                    pTVar6 = pTVar6.transform;
                    value = pTVar6.position;
                    this_03.position = value;
                    PBOMDDGEJFK = this_02;
                }
            }
            bVar3 = this_02 == null;
            if (!(bVar3))
            {
                bVar3 = UtilityClass.GetMouseButtonUp();
                if (!(bVar3))
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            if ((pUVar8.JGFBBHBALBD) != (null))
            {
                pUVar8.JGFBBHBALBD.FadeOut();
                yield break;
            }
        }
    }
}