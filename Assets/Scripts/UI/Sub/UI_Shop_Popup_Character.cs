using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Shop_Popup_Character : BaseSubUI
{
    private UILabel HMGMLAPEKHK;
    private UISprite PHLKOKIHKLC;
    private UISprite[] IEMFBGKJJGJ;
    private UIGrid LGMENAHJBHM;
    private UISprite GLNLHOINGJC;
    private UILabel JNOCGLGJCKH;
    private UISprite[] MFHADMLGMNN;
    private UIGrid PHDJNLJCJNK;
    private Stat[] ALPHFFEPNIC;
    private UIGrid IIOLLOEBJGH;
    private UI_Char_InfoSkill[] MBLPBEKAGNN;
    private Transform CJLBMPLCAEL;
    private UIButton KDCOCEDKADD;
    private GameDefine.CharacterTableStr NGGAIBLPEGG;

    private struct Stat
    {
        public UILabel mLbName;
        public UILabel mLbValue;
    }

    public override void Awake()
    {
        Transform pTVar1;
        Transform pTVar2;
        UILabel pUVar3;
        UISprite pUVar4;
        UISprite[] pUVar5;
        UIButton pUVar8;
        Stat[] pUVar9;
        UI_Char_InfoSkill[] pUVar10;
        GameObject pGVar11;
        UI_Char_InfoSkill pUVar12;
        UIButton pUVar13;
        TableManager pTVar14;
        string pSVar15;
        List<EventDelegate> GKMEFHBPPKM;
        int uVar17;
        int iStack_64;

        base.Awake();
        pTVar1 = this.LOOBBJGDEEF.Find("Base");
        pTVar2 = pTVar1.Find("Title/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar3;
        pTVar2 = pTVar1.Find("Char/Portrait");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar4;
        pUVar5 = new UISprite[6];
        pTVar2 = pTVar1.Find("Char/GradeGroup/Grade0");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[0] = pUVar4;
        pTVar2 = pTVar1.Find("Char/GradeGroup/Grade1");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[1] = pUVar4;
        pTVar2 = pTVar1.Find("Char/GradeGroup/Grade2");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[2] = pUVar4;
        pTVar2 = pTVar1.Find("Char/GradeGroup/Grade3");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[3] = pUVar4;
        pTVar2 = pTVar1.Find("Char/GradeGroup/Grade4");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[4] = pUVar4;
        pTVar2 = pTVar1.Find("Char/GradeGroup/Grade5");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[5] = pUVar4;
        this.IEMFBGKJJGJ = pUVar5;
        pTVar2 = pTVar1.Find("Char/GradeGroup");
        var pUVar8_00 = pTVar2.GetComponent<UIGrid>();
        this.LGMENAHJBHM = pUVar8_00;
        pTVar2 = pTVar1.Find("Char/Moverange");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        this.GLNLHOINGJC = pUVar4;
        pTVar2 = pTVar1.Find("Char/Level");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar3;
        pUVar5 = new UISprite[6];
        pTVar2 = pTVar1.Find("Group_Data/GradeGroup/Grade0");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[0] = pUVar4;
        pTVar2 = pTVar1.Find("Group_Data/GradeGroup/Grade1");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[1] = pUVar4;
        pTVar2 = pTVar1.Find("Group_Data/GradeGroup/Grade2");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[2] = pUVar4;
        pTVar2 = pTVar1.Find("Group_Data/GradeGroup/Grade3");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[3] = pUVar4;
        pTVar2 = pTVar1.Find("Group_Data/GradeGroup/Grade4");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[4] = pUVar4;
        pTVar2 = pTVar1.Find("Group_Data/GradeGroup/Grade5");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        pUVar5[5] = pUVar4;
        this.MFHADMLGMNN = pUVar5;
        pTVar2 = pTVar1.Find("Group_Data/GradeGroup");
        pUVar8_00 = pTVar2.GetComponent<UIGrid>();
        this.PHDJNLJCJNK = pUVar8_00;
        pUVar9 = new Stat[4];
        this.ALPHFFEPNIC = pUVar9;
        uVar17 = 0;
        while (true)
        {
            if ((pUVar9.Length) <= (uVar17))
            {
                break;
            }
            pUVar9 = this.ALPHFFEPNIC;
            iStack_64 = (uVar17) + (1);
            pSVar15 = UtilityClass.StrFormat("Group_Data/Group_stat_Main/Label_stat{0}", iStack_64);
            pTVar2 = pTVar1.Find(pSVar15);
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pUVar9[uVar17].mLbName = pUVar3;
            pUVar9 = this.ALPHFFEPNIC;
            pUVar3 = pUVar9[uVar17].mLbName;
            pTVar2 = pUVar3.transform;
            pTVar2 = pTVar2.Find("Label_data");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            pUVar9[uVar17].mLbValue = pUVar3;
            pUVar9 = this.ALPHFFEPNIC;
            uVar17 = (uVar17) + (1);
        }
        pTVar2 = pTVar1.Find("Group_Data/Group_stat_Main");
        pUVar8_00 = pTVar2.GetComponent<UIGrid>();
        this.IIOLLOEBJGH = pUVar8_00;
        pTVar2 = pTVar1.Find("Skill_Tooltip_Position");
        this.CJLBMPLCAEL = pTVar2;
        pUVar10 = new UI_Char_InfoSkill[4];
        pTVar2 = pTVar1.Find("Skills/Skill0");
        pGVar11 = pTVar2.gameObject;
        pUVar12 = pGVar11.AddComponent<UI_Char_InfoSkill>();
        pUVar10[0] = pUVar12;
        pTVar2 = pTVar1.Find("Skills/Skill1");
        pGVar11 = pTVar2.gameObject;
        pUVar12 = pGVar11.AddComponent<UI_Char_InfoSkill>();
        pUVar10[1] = pUVar12;
        pTVar2 = pTVar1.Find("Skills/Skill2");
        pGVar11 = pTVar2.gameObject;
        pUVar12 = pGVar11.AddComponent<UI_Char_InfoSkill>();
        pUVar10[2] = pUVar12;
        pTVar2 = pTVar1.Find("Skills/Skill3");
        pGVar11 = pTVar2.gameObject;
        pUVar12 = pGVar11.AddComponent<UI_Char_InfoSkill>();
        pUVar10[3] = pUVar12;
        this.MBLPBEKAGNN = pUVar10;
        pTVar2 = pTVar1.Find("Btn_Buy");
        pUVar13 = pTVar2.GetComponent<UIButton>();
        this.KDCOCEDKADD = pUVar13;
        pTVar2 = pTVar1.Find("Btn_Cancel");
        pUVar8 = pTVar2.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar8.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager pUVar1;

            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Shop_Popup_Character);
            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
            return;
        });
        pTVar2 = pTVar1.Find("Btn_Buy/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        pSVar15 = pTVar14.GetDescription("shop0046");
        pUVar3.text = pSVar15;
        pTVar1 = pTVar1.Find("Btn_Cancel/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar14 = TableManager.Instance;
        pSVar15 = pTVar14.GetDescription("common0008");
        pUVar3.text = pSVar15;
        return;
    }

    public void Set(MagicShopSlotObj IEFBJBIHLOJ, Action<MagicShopSlotObj> KECDAHMHGMD)
    {
        CharacterTableStr pGVar1;
        bool bVar8;
        int iVar9;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        int iVar10;
        int iVar11;
        int iVar12;
        TableManager pTVar13;
        GameObject pGVar16;
        Transform pTVar17;
        List<EventDelegate> GKMEFHBPPKM;
        UISprite[] pUVar18;
        Stat[] pUVar19;
        UIGrid pUVar20;
        UILabel pUVar21;
        UISprite pUVar22;
        int uVar23;
        string pSVar24;
        List<SkillInfoInCharacterTableStr> pLVar25;
        UI_Char_InfoSkill[] pUVar26;
        UI_Char_InfoSkill pUVar27;
        SkillInfoInCharacterTableStr GVar28;
        Vector3 VVar29;

        var buyAction = KECDAHMHGMD;
        var auStack_1b8 = IEFBJBIHLOJ;
        var slotObj = auStack_1b8;
        pTVar13 = TableManager.Instance;
        var auStack_270 = pTVar13.GetCharacterTable(slotObj.mRewardId);
        this.NGGAIBLPEGG = auStack_270;
        pGVar1 = auStack_270;
        var iStack_74 = 1;
        iVar9 = this.NGGAIBLPEGG.mID;
        var auStack_310 = UtilityClass.GetStat_Normal(iVar9, 1, 0, 0);
        pUVar21 = this.HMGMLAPEKHK;
        pSVar24 = this.NGGAIBLPEGG.mCharNameStr;
        pSVar24 = UtilityClass.StrFormat_1("{0} x{1}", pSVar24, slotObj.mRewardValue);
        pUVar21.text = pSVar24;
        pTVar13 = TableManager.Instance;
        iVar9 = Inlined.FUN_01a25718(pGVar1);
        var auStack_398 = pTVar13.GetCharResourceTable(iVar9);
        pUVar22 = this.PHLKOKIHKLC;
        UIUtilityClass.SetSprite(auStack_398.mPortraitSprite, pUVar22);
        uVar23 = 0;
        while (true)
        {
            if ((this.IEMFBGKJJGJ.Length) <= (uVar23))
            {
                break;
            }
            pUVar18 = this.IEMFBGKJJGJ;
            pUVar22 = pUVar18[uVar23];
            bVar8 = this.NGGAIBLPEGG.mIsAwaken;
            pSVar24 = UIUtilityClass.GetSpriteName_Grade((bVar8) != (false));
            pUVar22.spriteName = pSVar24;
            pUVar18 = this.IEMFBGKJJGJ;
            pGVar16 = pUVar18[uVar23].gameObject;
            var bVar2 = this.NGGAIBLPEGG.mGrade;
            UtilityClass.SetActiveSafe(pGVar16, (uVar23) < (bVar2));
            pUVar18 = this.MFHADMLGMNN;
            pUVar22 = pUVar18[uVar23];
            pSVar24 = UIUtilityClass.GetSpriteName_Grade(this.NGGAIBLPEGG.mIsAwaken);
            pUVar22.spriteName = pSVar24;
            pUVar18 = this.MFHADMLGMNN;
            pGVar16 = pUVar18[uVar23].gameObject;
            UtilityClass.SetActiveSafe(pGVar16, (uVar23) < (this.NGGAIBLPEGG.mGrade));
            uVar23 = (uVar23) + (1);
        }
        pUVar20 = this.LGMENAHJBHM;
        pUVar20.Reposition();
        pUVar20 = this.PHDJNLJCJNK;
        pUVar20.Reposition();
        pUVar22 = this.GLNLHOINGJC;
        pTVar13 = TableManager.Instance;
        OMFLOJFMKNO = pTVar13.GetAttackRangeType(this.NGGAIBLPEGG.mAttackRangeTableID);
        pSVar24 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, EPARTY_TYPE.USER, false);
        pUVar22.spriteName = pSVar24;
        pUVar21 = this.JNOCGLGJCKH;
        pSVar24 = Inlined.FUN_024e61d4(iStack_74);
        pUVar21.text = pSVar24;
        pUVar19 = this.ALPHFFEPNIC;
        pUVar21 = pUVar19[0].mLbName;
        pSVar24 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.ATTACK);
        pUVar21.text = pSVar24;
        pUVar19 = this.ALPHFFEPNIC;
        pUVar21 = pUVar19[0].mLbValue;
        iVar9 = auStack_310.mAttackValue;
        pSVar24 = UIUtilityClass.GetDescription_StatValue_1(EEQUIPMENT_STAT_TYPE.ATTACK, iVar9);
        pUVar21.text = pSVar24;
        pUVar19 = this.ALPHFFEPNIC;
        pUVar21 = pUVar19[1].mLbName;
        pSVar24 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.DEFENSE);
        pUVar21.text = pSVar24;
        pUVar19 = this.ALPHFFEPNIC;
        pUVar21 = pUVar19[1].mLbValue;
        iVar9 = auStack_310.mDefenseValue;
        pSVar24 = UIUtilityClass.GetDescription_StatValue_1(EEQUIPMENT_STAT_TYPE.DEFENSE, iVar9);
        pUVar21.text = pSVar24;
        pUVar19 = this.ALPHFFEPNIC;
        pUVar21 = pUVar19[2].mLbName;
        pSVar24 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.HP);
        pUVar21.text = pSVar24;
        pUVar19 = this.ALPHFFEPNIC;
        pUVar21 = pUVar19[2].mLbValue;
        iVar9 = auStack_310.mHPValue;
        pSVar24 = UIUtilityClass.GetDescription_StatValue_1(EEQUIPMENT_STAT_TYPE.HP, iVar9);
        pUVar21.text = pSVar24;
        pUVar19 = this.ALPHFFEPNIC;
        pUVar21 = pUVar19[3].mLbName;
        pSVar24 = UIUtilityClass.GetDescription_StatName(EEQUIPMENT_STAT_TYPE.COOPATTACK);
        pUVar21.text = pSVar24;
        pUVar19 = this.ALPHFFEPNIC;
        pUVar21 = pUVar19[3].mLbValue;
        iVar9 = auStack_310.mCoopAttackValue;
        pSVar24 = UIUtilityClass.GetDescription_StatValue_1(EEQUIPMENT_STAT_TYPE.COOPATTACK, iVar9);
        pUVar21.text = pSVar24;
        uVar23 = 0;
        while (true)
        {
            if ((this.MBLPBEKAGNN.Length) <= (uVar23))
            {
                break;
            }
            pUVar26 = this.MBLPBEKAGNN;
            pGVar16 = pUVar26[uVar23].gameObject;
            UtilityClass.SetActiveSafe(pGVar16, false);
            uVar23 = (uVar23) + (1);
        }
        iVar10 = 0;
        while (true)
        {
            pLVar25 = this.NGGAIBLPEGG.mSkillInfoList;
            iVar9 = pLVar25.Count;
            if ((iVar9) <= (iVar10))
            {
                break;
            }
            pLVar25 = this.NGGAIBLPEGG.mSkillInfoList;
            GVar28 = pLVar25[iVar10];
            if (GVar28.mNaturalTypeEnum == ESKILL_NATURAL_TYPE.LEADER_SKILL)
            {
                pTVar13 = TableManager.Instance;
                iVar9 = Inlined.FUN_01a257f8(pGVar1);
                var auStack_270_00 = pTVar13.GetSkillTable(iVar9);
                bVar8 = auStack_270_00.mIsHideSkill;
                var uStack_90 = auStack_270_00;
                if ((bVar8) == (false))
                {
                    pUVar26 = this.MBLPBEKAGNN;
                    pUVar27 = pUVar26[0];
                    var auStack_398_00 = uStack_90;
                    var auStack_400 = auStack_398_00;
                    pUVar27.SetData(auStack_400, 1, this.ShowSkillInfo, true, new(), false);
                    pUVar26 = this.MBLPBEKAGNN;
                    pGVar16 = pUVar26[0].gameObject;
                    UtilityClass.SetActiveSafe(pGVar16, true);
                }
            }
            iVar10 = (iVar10) + (1);
        }
        iVar10 = Inlined.FUN_01a258dc(pGVar1);
        if ((0) < (iVar10))
        {
            iVar10 = 0;
            uVar23 = 1;
            do
            {
                pTVar13 = TableManager.Instance;
                iVar11 = Inlined.FUN_01a259a0(pGVar1, iVar10, out _);
                var auStack_270_00 = pTVar13.GetSkillTable(iVar11);
                bVar8 = auStack_270_00.mIsHideSkill;
                var uStack_f8 = auStack_270_00;
                if ((bVar8) == (false))
                {
                    pUVar26 = this.MBLPBEKAGNN;
                    pUVar27 = pUVar26[uVar23];
                    var auStack_398_00 = uStack_f8;
                    iVar9 = iStack_74;
                    var auStack_498 = auStack_398_00;
                    pUVar27.SetData(auStack_498, iVar9, this.ShowSkillInfo, true, new(), false);
                    pUVar26 = this.MBLPBEKAGNN;
                    pGVar16 = pUVar26[uVar23].gameObject;
                    UtilityClass.SetActiveSafe(pGVar16, true);
                    uVar23 = (uVar23) + (1);
                }
                iVar12 = Inlined.FUN_01a258dc(pGVar1);
                iVar11 = (iVar10) + (2);
                iVar10 = (iVar10) + (1);
            } while ((iVar11) <= (iVar12));
        }
        pTVar17 = this.IIOLLOEBJGH.transform;
        var auStack_270_01 = new Vector3(0.8f, 0.8f, 0.8f);
        VVar29 = auStack_270_01;
        pTVar17.localScale = VVar29;
        uVar23 = 0;
        do
        {
            if ((this.MBLPBEKAGNN.Length) <= (uVar23))
            {
                pUVar20 = this.IIOLLOEBJGH;
                pUVar20.Reposition();
                GKMEFHBPPKM = this.KDCOCEDKADD.onClick;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    bool bVar1;
                    CommonMessageBox this_00;
                    TableManager this_01;
                    string NIALLLEJJJA;
                    MagicShopSlotObj GStack_80;

                    bVar1 = UIUtilityClass.IsEnoughSlot(1);
                    if (bVar1)
                    {
                        var auStack_e0 = slotObj;
                        GStack_80 = auStack_e0;
                        buyAction.Invoke(GStack_80);
                        return;
                    }
                    this_00 = CommonMessageBox.Instance;
                    this_01 = TableManager.Instance;
                    NIALLLEJJJA = this_01.GetDescription("shop0011");
                    this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                    return;
                });
                return;
            }
            pUVar26 = this.MBLPBEKAGNN;
            pGVar16 = pUVar26[uVar23].gameObject;
            bVar8 = pGVar16.activeSelf;
            uVar23 = (uVar23) + (1);
        } while (bVar8);
        pTVar17 = this.IIOLLOEBJGH.transform;
        VVar29 = Vector3.one;
        pTVar17.localScale = VVar29;
        pUVar20 = this.IIOLLOEBJGH;
        pUVar20.Reposition();
        GKMEFHBPPKM = this.KDCOCEDKADD.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            bool bVar1;
            CommonMessageBox this_00;
            TableManager this_01;
            string NIALLLEJJJA;
            MagicShopSlotObj GStack_80;

            bVar1 = UIUtilityClass.IsEnoughSlot(1);
            if (bVar1)
            {
                var auStack_e0 = slotObj;
                GStack_80 = auStack_e0;
                buyAction.Invoke(GStack_80);
                return;
            }
            this_00 = CommonMessageBox.Instance;
            this_01 = TableManager.Instance;
            NIALLLEJJJA = this_01.GetDescription("shop0011");
            this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
            return;
        });
        return;
    }

    public void ShowSkillInfo()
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
        UI_Char_InfoSkill y;
        UI_Shop_Popup_Character pUVar7;
        Vector3 value;
        SkillTableStr GStack_2b0;
        CharacterTableStr GStack_248;
        SkillTableStr GStack_190;

        UI_Popup_Skill_Tooltip IOMKFNNJCEB = null;
        UI_Char_InfoSkill OGABLPCPKMI = null;

        while (true)
        {
            pUVar7 = this;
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
                if ((pUVar4) == (null))
                {
                    IOMKFNNJCEB = null;
                }
                IOMKFNNJCEB = pUVar4;
                pUVar4.Init();
                OGABLPCPKMI = null;
            }
            var this_01 = Inlined.FUN_0161ee04(UICamera.lastHit);
            this_02 = this_01.GetComponent<UI_Char_InfoSkill>();
            bVar3 = this_02 != null;
            if (bVar3)
            {
                y = OGABLPCPKMI;
                bVar3 = this_02 != y;
                if (bVar3)
                {
                    pUVar4 = IOMKFNNJCEB;
                    var auStack_128 = pUVar7.NGGAIBLPEGG;
                    var sVar2 = pUVar7.NGGAIBLPEGG.mAttackRangeTableID;
                    GStack_190 = this_02.mTableSkill;
                    ABHFMFJJJKM = this_02.mSkillLevel;
                    GStack_248 = auStack_128;
                    GStack_2b0 = GStack_190;
                    pUVar4.SetData_1(GStack_248, sVar2, GStack_2b0, ABHFMFJJJKM);
                    this_03 = IOMKFNNJCEB.transform;
                    value = pUVar7.CJLBMPLCAEL.position;
                    this_03.position = value;
                    OGABLPCPKMI = this_02;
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
            if ((IOMKFNNJCEB) != (null))
            {
                IOMKFNNJCEB.FadeOut();
                yield break;
            }
        }
    }
}