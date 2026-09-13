using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Skill : BaseSubUI
{
    private UISprite GBACGFILNNI;
    private UILabel LJGPIBIDCMC;
    private UILabel GNJINHONFGN;
    private UILabel JNOCGLGJCKH;
    private UILabel IDGPIDGNFGG;
    private UILabel IEAGDBNLNAA;
    private UIToggle EJEJOGPCGAL;
    private UI_Char_SkillSlot[] MNJPEEJCNNJ;
    private UIGrid IIOLLOEBJGH;
    private Skill_Opened GOGHAFCDJLI;
    private Skill_Locked JNCBOMCEANH;
    private GameDefine.CharacterObj FHKHNNOKAMK;

    public struct EvoValue
    {
        public GameObject mGo;
        public UILabel mLbValue;
        public UILabel mLbInfo;
    }

    public struct Skill_Opened
    {
        public GameObject mGo;
        public UILabel mLbDescription;
        public EvoValue mUnLock;
        public EvoValue mLock;
        public UIScrollView mSvLevelInfo;
        public UILabel mLbLevelInfo;
        public UILabel mLbLevelInfo_cur;
    }

    public struct Skill_Locked
    {
        public GameObject mGo;
        public UILabel mLbDescription;
        public UILabel mLbInfo;
    }

    public override void Awake()
    {
        bool bVar1;
        UIManager this_00;
        Transform pTVar2;
        UISprite pUVar3;
        UISprite pUVar5;
        UILabel pUVar6;
        TableManager this_01;
        string pSVar7;
        UI_Char_SkillSlot pUVar8;
        GameObject pGVar10;
        UIScrollView pUVar11;
        UIToggle pUVar12;
        long lVar14;
        List<EventDelegate> pLVar16;
        UI_Char_SkillSlot[] pUVar17;
        int uVar18;
        int uStack_64;

        this_00 = UIManager.Instance;
        bVar1 = this_00.IsMoreThanDefaultRatio();
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Dimd");
            pUVar3 = pTVar2.GetComponent<UISprite>();
            pUVar3.bottomAnchor.absolute = (pUVar3.bottomAnchor.absolute) + (-(0x2a));
        }
        this.Awake();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_x");
        var pUVar3_1 = pTVar2.GetComponent<UIButton>();
        pLVar16 = pUVar3_1.onClick;
        EventDelegate.Set(pLVar16, this.ClickClose);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box/Area");
        pUVar5 = pTVar2.GetComponent<UISprite>();
        this.GBACGFILNNI = pUVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box/Label_Skillname");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box/Label_Skillname/Label_Skillvalue");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        this.GNJINHONFGN = pUVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box/Label_Level/Label_data");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box/Label_Level");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        pSVar7 = this_01.GetDescription("guardianmanage_0125");
        pUVar6.text = pSVar7;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box/AP/Label_data");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        this.IDGPIDGNFGG = pUVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box/Label_Cool");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        this.IEAGDBNLNAA = pUVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box/Group_Skill");
        var pUVar3_2 = pTVar2.GetComponent<UIGrid>();
        this.IIOLLOEBJGH = pUVar3_2;
        uVar18 = 0;
        while (true)
        {
            if ((this.MNJPEEJCNNJ.Length) <= (uVar18))
            {
                break;
            }
            pUVar17 = this.MNJPEEJCNNJ;
            pTVar2 = this.transform;
            uStack_64 = uVar18;
            pSVar7 = UtilityClass.StrFormat("Base/Box/Group_Skill/Slot{0}", uStack_64);
            pTVar2 = pTVar2.Find(pSVar7);
            pGVar10 = pTVar2.gameObject;
            pUVar8 = pGVar10.AddComponent<UI_Char_SkillSlot>();
            lVar14 = uVar18;
            uVar18 = (uVar18) + (1);
            pUVar17[lVar14] = pUVar8;
        }
        this.GOGHAFCDJLI = new();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box/Group_Skill_Open");
        pGVar10 = pTVar2.gameObject;
        this.GOGHAFCDJLI.mGo = pGVar10;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box/Group_Skill_Open/Label_Data");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        this.GOGHAFCDJLI.mLbDescription = pUVar6;
        this.GOGHAFCDJLI.mLock.mLbValue = null;
        this.GOGHAFCDJLI.mLock.mLbInfo = null;
        this.GOGHAFCDJLI.mLock.mGo = null;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box/Group_Skill_Open/Group_Skill_Add_Locked");
        pGVar10 = pTVar2.gameObject;
        this.GOGHAFCDJLI.mLock.mGo = pGVar10;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box/Group_Skill_Open/Group_Skill_Add_Locked/Label_Add");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        this.GOGHAFCDJLI.mLock.mLbValue = pUVar6;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box/Group_Skill_Open/Group_Skill_Add_Locked/Label_Condition");
        pUVar6 = pTVar2.GetComponent<UILabel>();
        this.GOGHAFCDJLI.mLock.mLbInfo = pUVar6;
        this.GOGHAFCDJLI.mUnLock.mLbValue = null;
        this.GOGHAFCDJLI.mUnLock.mLbInfo = null;
        this.GOGHAFCDJLI.mUnLock.mGo = null;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Base/Box/Group_Skill_Open/Group_Skill_Add_Open");
        if ((pTVar2) != (null))
        {
            pGVar10 = pTVar2.gameObject;
            this.GOGHAFCDJLI.mUnLock.mGo = pGVar10;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Base/Box/Group_Skill_Open/Group_Skill_Add_Open/Label_Add");
            pUVar6 = pTVar2.GetComponent<UILabel>();
            this.GOGHAFCDJLI.mUnLock.mLbValue = pUVar6;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Base/Box/Group_Skill_Open/Group_SkillLevel");
            pUVar11 = pTVar2.GetComponent<UIScrollView>();
            this.GOGHAFCDJLI.mSvLevelInfo = pUVar11;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Base/Box/Group_Skill_Open/Group_SkillLevel/Label_Level");
            pUVar6 = pTVar2.GetComponent<UILabel>();
            this.GOGHAFCDJLI.mLbLevelInfo = pUVar6;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Base/Box/Group_Skill_Open/Group_SkillLevel/Label_Level_on");
            pUVar6 = pTVar2.GetComponent<UILabel>();
            this.GOGHAFCDJLI.mLbLevelInfo_cur = pUVar6;
            this.JNCBOMCEANH.mGo = null;
            this.JNCBOMCEANH.mLbDescription = null;
            this.JNCBOMCEANH.mLbInfo = null;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Base/Box/Group_Skill_Locked");
            pGVar10 = pTVar2.gameObject;
            this.JNCBOMCEANH.mGo = pGVar10;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Base/Box/Group_Skill_Locked/Label_Data");
            pUVar6 = pTVar2.GetComponent<UILabel>();
            this.JNCBOMCEANH.mLbDescription = pUVar6;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Base/Box/Group_Skill_Locked/Label_Condition (1)");
            pUVar6 = pTVar2.GetComponent<UILabel>();
            pTVar2 = this.LOOBBJGDEEF;
            this.JNCBOMCEANH.mLbInfo = pUVar6;
            pTVar2 = pTVar2.Find("UI_Char_Skill_Btn_Change");
            if ((pTVar2) != (null))
            {
                pUVar12 = pTVar2.GetComponent<UIToggle>();
                this.EJEJOGPCGAL = pUVar12;
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("Btn_guide");
                if ((pTVar2) != (null))
                {
                    pUVar3_1 = pTVar2.GetComponent<UIButton>();
                    if ((pUVar3_1) != (null))
                    {
                        pLVar16 = pUVar3_1.onClick;
                        EventDelegate.Add(pLVar16, () =>
                        {
                            UIManager this_00;
                            UI_Settings_Help this_01;

                            this_00 = UIManager.Instance;
                            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
                            this_01.Init(0x271c8, false, null);
                            return;
                        });
                        return;
                    }
                }
            }
        }
    }

    public UI_Char_Skill()
    {
        UI_Char_SkillSlot[] pUVar1;

        pUVar1 = new UI_Char_SkillSlot[5];
        this.MNJPEEJCNNJ = pUVar1;
        return;
    }

    public void ClickClose()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Skill);
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        TableManager this_00;
        GameObject pGVar1;
        UIToggle this_02;
        List<EventDelegate> GKMEFHBPPKM;
        CharacterTableStr GStack_e8;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        this_00 = TableManager.Instance;
        GStack_e8 = this_00.GetCharacterTable(EANLOPNHBIE.mID);
        this_02 = this.EJEJOGPCGAL;
        if ((((GStack_e8.mMaterial_type) == (0)) && ((GStack_e8.mLegendType) != (0))) && ((GStack_e8.mIsAwaken) != (false)))
        {
            pGVar1 = this_02.gameObject;
            pGVar1.SetActive(true);
            this.EJEJOGPCGAL.value = false;
            GKMEFHBPPKM = this.EJEJOGPCGAL.onChange;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                bool bVar1;

                bVar1 = this.EJEJOGPCGAL.value;
                if (bVar1)
                {
                    this.SetChainSkill();
                    return;
                }
                this.SetNormalSkill();
                return;
            });
            EventDelegate.Execute(this.EJEJOGPCGAL.onChange);
        }
        else
        {
            pGVar1 = this_02.gameObject;
            pGVar1.SetActive(false);
            this.SetNormalSkill();
        }
        return;
    }

    public void SetNormalSkill()
    {
        int iVar5;
        int iVar6;
        TableManager pTVar7;
        bool uVar10;
        GameObject pGVar13;
        CharacterTableStr pGVar15;
        UIGrid pUVar16;
        int uVar17;
        UI_Char_SkillSlot[] pUVar18;
        UI_Char_SkillSlot pUVar19;
        int uVar20;
        int[] pIVar21;

        pTVar7 = TableManager.Instance;
        var GStack_1d0 = pTVar7.GetCharacterTable(this.FHKHNNOKAMK.mID);
        var charTable = GStack_1d0;
        uVar17 = 0;
        while (true)
        {
            if ((this.MNJPEEJCNNJ.Length) <= (uVar17))
            {
                break;
            }
            pUVar18 = this.MNJPEEJCNNJ;
            pGVar13 = pUVar18[uVar17].gameObject;
            UtilityClass.SetActiveSafe(pGVar13, false);
            uVar17 = (uVar17) + (1);
        }
        var GStack_288 = charTable;
        GStack_1d0 = this.GetLastCharTable(GStack_288);
        var GStack_118 = GStack_1d0;
        iVar5 = Inlined.FUN_01a258dc(GStack_118);
        if ((iVar5) < (1))
        {
            uVar17 = 0;
        }
        else
        {
            uVar17 = 0;
            uVar20 = 0;
            do
            {
                iVar5 = Inlined.FUN_01a258dc(charTable);
                var have = (uVar20) < (iVar5);
                if ((uVar20) < (iVar5))
                {
                    pTVar7 = TableManager.Instance;
                    pGVar15 = charTable;
                }
                else
                {
                    pTVar7 = TableManager.Instance;
                    pGVar15 = GStack_118;
                }
                iVar5 = Inlined.FUN_01a259a0(pGVar15, uVar20, out var _);
                var GStack_1d0_1 = pTVar7.GetSkillTable(iVar5);
                var skillTable = GStack_1d0_1;
                if (skillTable.mIsHideSkill == false)
                {
                    pIVar21 = this.FHKHNNOKAMK.mSkillLevels;
                    if ((pIVar21[uVar20]) == (0))
                    {
                        iVar6 = 1;
                    }
                    else
                    {
                        pIVar21 = this.FHKHNNOKAMK.mSkillLevels;
                        iVar6 = pIVar21[uVar20];
                    }
                    var nSkillLevel = iVar6;
                    var index = uVar17;
                    pUVar18 = this.MNJPEEJCNNJ;
                    pUVar19 = pUVar18[uVar17];
                    var GStack_1d0_2 = skillTable;
                    var MVar2 = have;
                    var local_2b0 = Inlined.FUN_01a25344(this.FHKHNNOKAMK);
                    var GStack_318 = GStack_1d0_2;
                    var local_340 = local_2b0;
                    pUVar19.SetData(GStack_318, (MVar2) != (false), pGVar15, 0, local_340, () =>
                    {
                        int ABHFMFJJJKM;
                        int IDMNGAEOCBB;
                        bool bVar1;
                        SkillTableStr GStack_110;

                        var auStack_a8 = skillTable;
                        ABHFMFJJJKM = nSkillLevel;
                        bVar1 = have;
                        IDMNGAEOCBB = index;
                        GStack_110 = auStack_a8;
                        this.ShowSkillInfo(GStack_110, ABHFMFJJJKM, (bVar1) != (false), false, IDMNGAEOCBB);
                        return;
                    });
                    pUVar18 = this.MNJPEEJCNNJ;
                    pGVar13 = pUVar18[uVar17].gameObject;
                    UtilityClass.SetActiveSafe(pGVar13, true);
                    uVar17 = (uVar17) + (1);
                }
                uVar20 = (uVar20) + (1);
                iVar5 = Inlined.FUN_01a258dc(GStack_118);
            } while ((uVar20) < (iVar5));
        }
        uVar10 = Inlined.FUN_01a25728(GStack_118);
        if (uVar10)
        {
            iVar5 = this.FHKHNNOKAMK.mSkill_leader_level;
            if ((iVar5) == (0))
            {
                iVar5 = 1;
            }
            var nSkillLevel = iVar5;
            uVar10 = Inlined.FUN_01a25728(charTable);
            if (!uVar10)
            {
                pTVar7 = TableManager.Instance;
                pGVar15 = GStack_118;
            }
            else
            {
                pTVar7 = TableManager.Instance;
                pGVar15 = charTable;
            }
            iVar6 = Inlined.FUN_01a257f8(pGVar15);
            var GStack_1d0_2 = pTVar7.GetSkillTable(iVar6);
            var skillTable = GStack_1d0_2;
            var index = uVar17;
            pUVar18 = this.MNJPEEJCNNJ;
            pUVar19 = pUVar18[uVar17];
            GStack_1d0_2 = skillTable;
            var bVar4 = Inlined.FUN_01a25728(charTable);
            var local_2b0 = Inlined.FUN_01a25344(this.FHKHNNOKAMK);
            var GStack_3a8 = GStack_1d0_2;
            var local_3d0 = local_2b0;
            pUVar19.SetData(GStack_3a8, bVar4, pGVar15, 0, local_3d0, () =>
            {
                int ABHFMFJJJKM;
                int IDMNGAEOCBB;
                SkillTableStr GStack_110;

                var auStack_a8 = skillTable;
                ABHFMFJJJKM = nSkillLevel;
                var bVar1 = Inlined.FUN_01a25728(charTable);
                IDMNGAEOCBB = index;
                GStack_110 = auStack_a8;
                this.ShowSkillInfo(GStack_110, ABHFMFJJJKM, bVar1, false, IDMNGAEOCBB);
                return;
            });
            pUVar18 = this.MNJPEEJCNNJ;
            pGVar13 = pUVar18[uVar17].gameObject;
            UtilityClass.SetActiveSafe(pGVar13, true);
        }
        pUVar18 = this.MNJPEEJCNNJ;
        pUVar18[0].SetSelected(true);
        pUVar16 = this.IIOLLOEBJGH;
        if ((pUVar16) != (null))
        {
            pUVar16.Reposition();
            return;
        }
    }

    public CharacterTableStr GetLastCharTable(CharacterTableStr HPFPEOIINDC)
    {
        TableManager this_00;
        int KLNBJIGCNCJ;

        var local_80 = HPFPEOIINDC;
        KLNBJIGCNCJ = HPFPEOIINDC.mCharacterTableID_Upgrade;
        if ((KLNBJIGCNCJ) != (0))
        {
            do
            {
                this_00 = TableManager.Instance;
                var local_1c8 = this_00.GetCharacterTable(KLNBJIGCNCJ);
                KLNBJIGCNCJ = local_1c8.mCharacterTableID_Upgrade;
                local_80 = local_1c8;
            } while ((KLNBJIGCNCJ) != (0));
        }
        return local_80;
    }

    public void SetChainSkill()
    {
        CharacterObj pGVar1;
        bool bVar3;
        int iVar4;
        TableManager pTVar5;
        GameObject pGVar6;
        UIGrid pUVar8;
        UI_Char_SkillSlot[] pUVar9;
        int uVar10;
        UI_Char_SkillSlot this_02;

        pTVar5 = TableManager.Instance;
        pGVar1 = this.FHKHNNOKAMK;
        var GStack_2f8 = pTVar5.GetCharacterTable(this.FHKHNNOKAMK.mID);
        var auStack_118 = GStack_2f8;
        uVar10 = 0;
        while (true)
        {
            if ((this.MNJPEEJCNNJ.Length) <= (uVar10))
            {
                break;
            }
            pUVar9 = this.MNJPEEJCNNJ;
            pGVar6 = pUVar9[uVar10].gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            uVar10 = (uVar10) + (1);
        }
        uVar10 = 0;
        while (true)
        {
            if ((this.MNJPEEJCNNJ.Length) <= (uVar10))
            {
                break;
            }
            GStack_2f8 = auStack_118;
            var GStack_1d0 = GStack_2f8;
            iVar4 = UIUtilityClass.GetChainSkillId(GStack_1d0, uVar10);
            if ((iVar4) == (0))
            {
                pUVar9 = this.MNJPEEJCNNJ;
                pGVar6 = pUVar9[uVar10].gameObject;
                bVar3 = false;
            }
            else
            {
                pTVar5 = TableManager.Instance;
                var GStack_238 = pTVar5.GetSkillTable(iVar4);
                var skillTable = GStack_238;
                var GStack_3b8 = pGVar1;
                iVar4 = UIUtilityClass.GetChainSkillLv(GStack_3b8, uVar10);
                var skillLv = iVar4;
                if ((iVar4) == (0))
                {
                    iVar4 = 1;
                }
                skillLv = iVar4;
                var GStack_478 = pGVar1;
                bVar3 = UIUtilityClass.IsOpenedChainSkill(GStack_478, uVar10);
                var have = bVar3;
                var index = uVar10;
                pUVar9 = this.MNJPEEJCNNJ;
                this_02 = pUVar9[uVar10];
                GStack_238 = skillTable;
                var cVar2 = have;
                var auStack_4a0 = Inlined.FUN_01a25344(pGVar1);
                var auStack_530 = auStack_4a0;
                var GStack_508 = GStack_238;
                this_02.SetData(GStack_508, cVar2, new(), 0, auStack_530, () =>
                {
                    int ABHFMFJJJKM;
                    int IDMNGAEOCBB;
                    bool bVar1;
                    SkillTableStr GStack_110;

                    var auStack_a8 = skillTable;
                    ABHFMFJJJKM = skillLv;
                    bVar1 = have;
                    IDMNGAEOCBB = index;
                    GStack_110 = auStack_a8;
                    this.ShowSkillInfo(GStack_110, ABHFMFJJJKM, (bVar1) != (false), true, IDMNGAEOCBB);
                    return;
                });
                pUVar9 = this.MNJPEEJCNNJ;
                pGVar6 = pUVar9[uVar10].gameObject;
                bVar3 = true;
            }
            UtilityClass.SetActiveSafe(pGVar6, bVar3);
            uVar10 = (uVar10) + (1);
        }
        pUVar9 = this.MNJPEEJCNNJ;
        pUVar9[0].SetSelected(true);
        pUVar8 = this.IIOLLOEBJGH;
        pUVar8.Reposition();
        return;
    }

    public void ShowSkillInfo(SkillTableStr MJKPKLFIFEJ, int ABHFMFJJJKM, bool MOOOJNKCGEJ, bool NGHPIEMODME, int IDMNGAEOCBB)
    {
        bool bVar2;
        TableManager pTVar4;
        string pSVar5;
        Transform pTVar7;
        GameObject pGVar8;
        string ppSVar10;
        UI_Char_SkillSlot[] pUVar11;
        int uVar12;
        UILabel pUVar13;
        UISprite this_00;
        SkillTableStr GStack_3e0;

        uVar12 = 0;
        while (true)
        {
            if ((this.MNJPEEJCNNJ.Length) <= (uVar12))
            {
                break;
            }
            pUVar11 = this.MNJPEEJCNNJ;
            pUVar11[uVar12].SetSelected(false);
            uVar12 = (uVar12) + (1);
        }
        pTVar4 = TableManager.Instance;
        var auStack_118 = pTVar4.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar4 = TableManager.Instance;
        var auStack_1a0 = pTVar4.GetSkillTableLevelData(MJKPKLFIFEJ.mTableID, ABHFMFJJJKM);
        this_00 = this.GBACGFILNNI;
        var auStack_208 = MJKPKLFIFEJ;
        var uStack_240 = auStack_1a0;
        var GStack_2e8 = auStack_208;
        var auStack_370 = uStack_240;
        pSVar5 = UIUtilityClass.GetSpriteName_GetAttackRange(auStack_118.mAttackRangeTableID, GStack_2e8, auStack_370);
        if ((this_00) != (null))
        {
            this_00.spriteName = pSVar5;
            pUVar13 = this.LJGPIBIDCMC;
            pSVar5 = Inlined.FUN_01b28974(MJKPKLFIFEJ);
            pUVar13.text = pSVar5;
            pUVar13 = this.JNOCGLGJCKH;
            pSVar5 = UtilityClass.StrFormat_1("{0}/{1}", ABHFMFJJJKM, MJKPKLFIFEJ.mMaxLevel);
            pUVar13.text = pSVar5;
            if ((MJKPKLFIFEJ.mIsLeaderSkill) == (false))
            {
                pUVar13 = this.GNJINHONFGN;
                if ((MJKPKLFIFEJ.mIsPassive) == (false))
                {
                    pTVar4 = TableManager.Instance;
                    ppSVar10 = "common0014";
                }
                else
                {
                    pTVar4 = TableManager.Instance;
                    ppSVar10 = "common0015";
                }
            }
            else
            {
                pUVar13 = this.GNJINHONFGN;
                pTVar4 = TableManager.Instance;
                ppSVar10 = "common0013";
            }
            pSVar5 = pTVar4.GetDescription(ppSVar10);
            pUVar13.text = pSVar5;
            if (((MJKPKLFIFEJ.mIsPassive) == (false)) && ((MJKPKLFIFEJ.mIsLeaderSkill) == (false)))
            {
                pTVar7 = this.IDGPIDGNFGG.transform;
                pTVar7 = pTVar7.parent;
                pGVar8 = pTVar7.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, true);
                pUVar13 = this.IDGPIDGNFGG;
                pSVar5 = Inlined.FUN_01241c68(MJKPKLFIFEJ.mUseAP);
                pUVar13.text = pSVar5;
            }
            else
            {
                pTVar7 = this.IDGPIDGNFGG.transform;
                pTVar7 = pTVar7.parent;
                pGVar8 = pTVar7.gameObject;
                UtilityClass.SetActiveSafe(pGVar8, false);
            }
            pGVar8 = this.IEAGDBNLNAA.gameObject;
            if ((auStack_1a0.mCoolTime) == (0))
            {
                UtilityClass.SetActiveSafe(pGVar8, false);
            }
            else
            {
                UtilityClass.SetActiveSafe(pGVar8, true);
                pUVar13 = this.IEAGDBNLNAA;
                pTVar4 = TableManager.Instance;
                pSVar5 = pTVar4.GetDescription("guardianmanage_0195");
                pSVar5 = UtilityClass.StrFormat(pSVar5, auStack_1a0.mCoolTime);
                pUVar13.text = pSVar5;
            }
            pGVar8 = this.JNCBOMCEANH.mGo;
            UtilityClass.SetActiveSafe(pGVar8, false);
            UtilityClass.SetActiveSafe(this.GOGHAFCDJLI.mGo, false);
            if (MOOOJNKCGEJ)
            {
                pGVar8 = this.GOGHAFCDJLI.mGo;
                UtilityClass.SetActiveSafe(pGVar8, true);
                pUVar13 = this.GOGHAFCDJLI.mLbDescription;
                if ((auStack_118.mGrade) < (MJKPKLFIFEJ.mCharNeedGrade))
                {
                    pSVar5 = UtilityClass.ChangeText(auStack_1a0.mDescriptionStr);
                    pUVar13.text = pSVar5;
                    UtilityClass.SetActiveSafe(this.GOGHAFCDJLI.mLock.mGo, true);
                    UtilityClass.SetActiveSafe(this.GOGHAFCDJLI.mUnLock.mGo, false);
                    pUVar13 = this.GOGHAFCDJLI.mLock.mLbValue;
                    pUVar13.text = MJKPKLFIFEJ.mEvoMessageStr;
                    pUVar13 = this.GOGHAFCDJLI.mLock.mLbInfo;
                    pTVar4 = TableManager.Instance;
                    pSVar5 = pTVar4.GetDescription("guardianmanage_0163");
                    pSVar5 = UtilityClass.StrFormat(pSVar5, MJKPKLFIFEJ.mCharNeedGrade);
                }
                else
                {
                    pSVar5 = UtilityClass.ChangeText(auStack_1a0.mEvoDescriptionStr);
                    pUVar13.text = pSVar5;
                    UtilityClass.SetActiveSafe(this.GOGHAFCDJLI.mLock.mGo, false);
                    pGVar8 = this.GOGHAFCDJLI.mUnLock.mGo;
                    bVar2 = string.IsNullOrEmpty(MJKPKLFIFEJ.mEvoMessageStr);
                    UtilityClass.SetActiveSafe(pGVar8, !bVar2);
                    pUVar13 = this.GOGHAFCDJLI.mUnLock.mLbValue;
                    pSVar5 = MJKPKLFIFEJ.mEvoMessageStr;
                }
                pUVar13.text = pSVar5;
                GStack_3e0 = MJKPKLFIFEJ;
                this.SetSkillLevelInfo(GStack_3e0, ABHFMFJJJKM);
            }
            else
            {
                pGVar8 = this.JNCBOMCEANH.mGo;
                UtilityClass.SetActiveSafe(pGVar8, true);
                pUVar13 = this.JNCBOMCEANH.mLbDescription;
                var description = string.Empty;
                if ((auStack_118.mGrade < MJKPKLFIFEJ.mCharNeedGrade) || (MJKPKLFIFEJ.mCharNeedGrade == 1))
                {
                    description = auStack_1a0.mDescriptionStr;
                }
                else
                {
                    description = auStack_1a0.mEvoDescriptionStr;
                }
                pUVar13.text = description;
                pUVar13 = this.JNCBOMCEANH.mLbInfo;
                var ii = 0;
                if (NGHPIEMODME)
                {
                    pTVar4 = TableManager.Instance;
                    pSVar5 = pTVar4.GetDescription("guardianmanage_0196_1");
                    ii = (IDMNGAEOCBB) + (1);
                }
                else
                {
                    pTVar4 = TableManager.Instance;
                    pSVar5 = pTVar4.GetDescription("guardianmanage_0196");
                    ii = this.GetNeedLevel(MJKPKLFIFEJ.mTableID);
                }
                pSVar5 = UtilityClass.StrFormat(pSVar5, ii);
                pUVar13.text = pSVar5;
            }
            return;
        }
    }

    public int GetNeedLevel(int JPGKACHKPCD)
    {
        byte bVar1;
        int KLNBJIGCNCJ;
        List<SkillInfoInCharacterTableStr> this_00;
        int iVar2;
        TableManager pTVar3;
        int index;
        SkillInfoInCharacterTableStr GVar4;
        CharacterTableStr GStack_118;

        pTVar3 = TableManager.Instance;
        GStack_118 = pTVar3.GetCharacterTable(this.FHKHNNOKAMK.mID);
        bVar1 = GStack_118.mGrade;
        KLNBJIGCNCJ = GStack_118.mCharacterTableID_Upgrade;
        this_00 = GStack_118.mSkillInfoList;
        do
        {
            if ((KLNBJIGCNCJ) == (0))
            {
                return 0;
            }
            index = 0;
            GStack_118.mGrade = bVar1;
            GStack_118.mCharacterTableID_Upgrade = KLNBJIGCNCJ;
            GStack_118.mSkillInfoList = this_00;
            while (true)
            {
                iVar2 = this_00.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                GVar4 = this_00[index];
                index = (index) + (1);
                if ((GVar4.mSkillTableID) == (JPGKACHKPCD))
                {
                    return bVar1;
                }
            }
            pTVar3 = TableManager.Instance;
            GStack_118 = pTVar3.GetCharacterTable(KLNBJIGCNCJ);
            bVar1 = GStack_118.mGrade;
            KLNBJIGCNCJ = GStack_118.mCharacterTableID_Upgrade;
            this_00 = GStack_118.mSkillInfoList;
        } while (true);
    }

    public void SetSkillLevelInfo(SkillTableStr MJKPKLFIFEJ, int BIIGDMAJPNI)
    {
        bool bVar1;
        TableManager this_00;
        string pSVar2;
        string str0;
        string str0_00;
        UIScrollView this_01;
        UILabel pUVar3;
        int JAGEBEIHFIP;
        SkillTableLevelDataStr GStack_e8;

        str0 = string.Empty;
        str0_00 = string.Empty;
        if ((0) < (MJKPKLFIFEJ.mMaxLevel))
        {
            JAGEBEIHFIP = 1;
            do
            {
                this_00 = TableManager.Instance;
                GStack_e8 = this_00.GetSkillTableLevelData(MJKPKLFIFEJ.mTableID, JAGEBEIHFIP);
                pSVar2 = GStack_e8.mNextLevelExplanationDescriptionStr;
                bVar1 = string.IsNullOrEmpty(GStack_e8.mNextLevelExplanationDescriptionStr);
                if (!(bVar1))
                {
                    pSVar2 = UtilityClass.StrFormat(pSVar2, JAGEBEIHFIP);
                    if ((JAGEBEIHFIP) <= (BIIGDMAJPNI))
                    {
                        str0 = string.Concat(str0, pSVar2);
                    }
                    str0_00 = string.Concat(str0_00, pSVar2);
                    if ((JAGEBEIHFIP) != (MJKPKLFIFEJ.mMaxLevel))
                    {
                        str0_00 = string.Concat(str0_00, "\n");
                        str0 = string.Concat(str0, "\n");
                    }
                }
                JAGEBEIHFIP = (JAGEBEIHFIP) + (1);
            } while ((JAGEBEIHFIP) <= (MJKPKLFIFEJ.mMaxLevel));
        }
        pUVar3 = this.GOGHAFCDJLI.mLbLevelInfo;
        pUVar3.text = str0_00;
        pUVar3 = this.GOGHAFCDJLI.mLbLevelInfo_cur;
        if ((pUVar3) != (null))
        {
            pUVar3.text = str0;
            this_01 = this.GOGHAFCDJLI.mSvLevelInfo;
            if ((this_01) != (null))
            {
                this_01.ResetPosition();
                return;
            }
        }
    }
}