using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Dungeon_Evolution_RewardPopup : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private Transform DIAEHPGDGCL;
    private Transform MHKIJHHMEPP;
    private GameObject LLJPLIMGGHF;
    private GameObject OCHPLEGLPAE;
    private Transform BHLKLDPIONH;
    private UIGrid KNLGJKILICE;
    private UIGrid FMOCMDFJDNG;

    private class Slot : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private UISprite EKLBKAFFAFF;
        private UISprite PHLKOKIHKLC;
        private UILabel DDNLDGNMECP;
        private GameObject[] IFKFMHPPAAL;
        private UISprite[] GLHMIFJLEDJ;
        private Transform[] CMOMDPDGBGL;
        private UIEventTrigger[] FNMCEJAGEGL;
        private GameDefine.ChapterType IJJNPDEFMJL;

        public void Init(ChapterType OMFLOJFMKNO)
        {
            Transform pTVar1;
            UISprite pUVar2;
            UILabel pUVar3;
            GameObject[] pGVar4;
            UISprite[] pUVar5;
            Transform[] pTVar6;
            UIEventTrigger[] pUVar7;
            string pSVar9;
            GameObject pGVar10;
            UIEventTrigger pUVar12;

            pTVar1 = this.transform;
            this.IJJNPDEFMJL = OMFLOJFMKNO;
            var uVar13 = 2;
            if ((OMFLOJFMKNO) != (ChapterType.Evolution_Material))
            {
                uVar13 = 5;
            }
            var uVar15 = uVar13;
            this.JJMOAMBLDHO = pTVar1;
            pTVar1 = pTVar1.Find("Bar/Left_bg/Icon_List");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.EKLBKAFFAFF = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Bar/Left_bg/Icon_List/Item");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.PHLKOKIHKLC = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Bar/Left_bg/Label_Name");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            this.DDNLDGNMECP = pUVar3;
            pGVar4 = new GameObject[uVar15];
            this.IFKFMHPPAAL = pGVar4;
            pUVar5 = new UISprite[uVar15];
            this.GLHMIFJLEDJ = pUVar5;
            pTVar6 = new Transform[uVar15];
            this.CMOMDPDGBGL = pTVar6;
            pUVar7 = new UIEventTrigger[uVar15];
            this.FNMCEJAGEGL = pUVar7;
            var lVar16 = 4;
            while (true)
            {
                pGVar4 = this.IFKFMHPPAAL;
                pTVar1 = this.JJMOAMBLDHO;
                var uVar18 = (lVar16) - (4);
                var uVar17 = uVar18;
                var uStack_64 = uVar17;
                pSVar9 = string.Format("Bar/Group_Reward/Reward{0:D2}", uStack_64);
                pTVar1 = pTVar1.Find(pSVar9);
                pGVar10 = pTVar1.gameObject;
                pGVar4[(lVar16) + (-(4))] = pGVar10;
                pUVar5 = this.GLHMIFJLEDJ;
                pTVar1 = this.JJMOAMBLDHO;
                var uStack_68 = uVar17;
                pSVar9 = string.Format("Bar/Group_Reward/Reward{0:D2}/Item_Bg/Item", uStack_68);
                pTVar1 = pTVar1.Find(pSVar9);
                pUVar2 = pTVar1.GetComponent<UISprite>();
                if ((pUVar5) == (null))
                {
                    break;
                }
                pUVar5[(lVar16) + (-(4))] = pUVar2;
                pTVar6 = this.CMOMDPDGBGL;
                pTVar1 = this.JJMOAMBLDHO;
                var uStack_6c = uVar17;
                pSVar9 = string.Format("Bar/Group_Reward/Reward{0:D2}/Tooltip_Position", uStack_6c);
                pTVar1 = pTVar1.Find(pSVar9);
                pTVar6[(lVar16) + (-(4))] = pTVar1;
                pUVar7 = this.FNMCEJAGEGL;
                pTVar1 = this.JJMOAMBLDHO;
                var uStack_70 = uVar17;
                pSVar9 = string.Format("Bar/Group_Reward/Reward{0:D2}", uStack_70);
                pTVar1 = pTVar1.Find(pSVar9);
                pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
                var lVar14 = (lVar16) + (-(3));
                pUVar7[(lVar16) + (-(4))] = pUVar12;
                lVar16 = (lVar16) + (1);
                if ((uVar15) <= (lVar14))
                {
                    return;
                }
            }
        }

        public Slot()
        {
            this.IJJNPDEFMJL = ChapterType.Evolution_Material;
            return;
        }

        public void Set(ChapterStr PGMCCKBHNJN, StageStr KGLIBNHAPHA)
        {
            bool bVar1;
            int iVar2;
            TableManager pTVar3;
            List<RewardTableStr> this_00;
            List<RewardTableStr> this_01;
            string pSVar5;
            List<RewardTableStr> FGIDDIALBHN;
            int uVar8;
            UISprite[] pUVar11;
            GameObject[] pGVar12;
            UIEventTrigger[] pUVar13;
            int index;
            UISprite pUVar14;
            GameObject pGVar15;
            List<EventDelegate> pLVar16;
            string pSStack_1a0;
            CharacterTableStr GStack_140;
            RewardTableStr GStack_88;
            Action pEVar7;

            pTVar3 = TableManager.Instance;
            this_00 = pTVar3.GetRewardTable(KGLIBNHAPHA.mAdditional_reward_1);
            this_01 = null;
            if ((this.IJJNPDEFMJL) == ChapterType.Legend_Material)
            {
                pTVar3 = TableManager.Instance;
                this_01 = pTVar3.GetRewardTable(KGLIBNHAPHA.mAdditional_reward_2);
            }
            pUVar14 = this.EKLBKAFFAFF;
            var icon = 0;
            if ((PGMCCKBHNJN.mChapter_button) == (0))
            {
                icon = 4;
            }
            else
            {
                icon = 3;
            }
            pSVar5 = UtilityClass.StrFormat("ui_icon_{0:00}", icon);
            pUVar14.spriteName = pSVar5;
            pUVar11 = this.GLHMIFJLEDJ;
            pUVar14 = pUVar11[0];
            var GStack_140_00 = this_00[0];
            pSVar5 = UtilityClass.StrFormat("item_{0}", GStack_140_00.mRewardID);
            pUVar14.spriteName = pSVar5;
            iVar2 = this_00.Count;
            if ((1) < (iVar2))
            {
                pUVar11 = this.GLHMIFJLEDJ;
                pUVar14 = pUVar11[1];
                GStack_140_00 = this_00[1];
                pSVar5 = UtilityClass.StrFormat("item_{0}", GStack_140_00.mRewardID);
                pUVar14.spriteName = pSVar5;
            }
            index = 0;
            do
            {
                if ((this.IFKFMHPPAAL.Length) <= (index))
                {
                    pUVar14 = this.PHLKOKIHKLC;
                    pSVar5 = UtilityClass.StrFormat("ui_icon_{0:00}", (PGMCCKBHNJN.mChapter_button) + (5));
                    pUVar14.spriteName = pSVar5;
                    this.DDNLDGNMECP.text = PGMCCKBHNJN.mTapNameStr;
                    return;
                }
                if ((((PGMCCKBHNJN.mID) == (0x10e)) && ((1) < (index))) && ((this.IJJNPDEFMJL) == ChapterType.Legend_Material))
                {
                    pGVar12 = this.IFKFMHPPAAL;
                    pGVar15 = pGVar12[index];
                    UtilityClass.SetActiveSafe(pGVar15, false);
                }
                else
                {
                    pGVar12 = this.IFKFMHPPAAL;
                    pGVar15 = pGVar12[index];
                    UtilityClass.SetActiveSafe(pGVar15, true);
                    pGVar12 = this.IFKFMHPPAAL;
                    bVar1 = pGVar12[index].activeSelf;
                    if (bVar1)
                    {
                        var selectedIndex = index;
                        if ((index) < (2))
                        {
                            if (((index) == (1)) && ((KGLIBNHAPHA.mID) == (0x1388a)))
                            {
                                uVar8 = 1;
                                iVar2 = 0;
                                FGIDDIALBHN = this_00;
                                pEVar7 = this.GoodsSetting(FGIDDIALBHN, uVar8, iVar2);
                            }
                            else
                            {
                                pTVar3 = TableManager.Instance;
                                var auStack_1c8 = this_00[index];
                                var GStack_140_01 = pTVar3.GetItemInfo(auStack_1c8.mRewardID);
                                var item = GStack_140_01;
                                pEVar7 = () =>
                                {
                                    int uVar2;
                                    Vector3 value;
                                    bool bVar3;
                                    UIManager pUVar4;
                                    UI_Popup_Material_Tooltip this_00;
                                    Transform this_01;
                                    Transform[] pTVar7;
                                    Vector3 VStack_50;

                                    pUVar4 = UIManager.Instance;
                                    this_00 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                                    bVar3 = this_00 == null;
                                    if (bVar3)
                                    {
                                        pUVar4 = UIManager.Instance;
                                        this_00 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                                    }
                                    pTVar7 = this.CMOMDPDGBGL;
                                    uVar2 = selectedIndex;
                                    this_00.Set_1(pTVar7[uVar2], item.mNameStr, item.mDescriptionStr);
                                    if ((this.IJJNPDEFMJL) == ChapterType.Legend_Material)
                                    {
                                        this_01 = this_00.transform;
                                        VStack_50 = new(1.5f, 1.5f, 1.0f);
                                        value.z = VStack_50.z;
                                        value.x = VStack_50.x;
                                        value.y = VStack_50.y;
                                        this_01.localScale = value;
                                    }
                                    return;
                                };
                            }
                        }
                        else
                        {
                            if ((index) == (2))
                            {
                                pTVar3 = TableManager.Instance;
                                GStack_88 = this_01[0];
                                GStack_140 = pTVar3.GetCharacterTable(GStack_88.mRewardID);
                                var charTable = GStack_140;
                                pTVar3 = TableManager.Instance;
                                iVar2 = Inlined.FUN_01a25718(charTable);
                                var auStack_1c8 = pTVar3.GetCharResourceTable(iVar2);
                                pSVar5 = auStack_1c8.mPortraitSprite;
                                pUVar11 = this.GLHMIFJLEDJ;
                                pUVar14 = pUVar11[index];
                                UIUtilityClass.SetSprite(pSVar5, pUVar14);
                                pEVar7 = () =>
                                {
                                    int uVar2;
                                    Vector3 value;
                                    bool bVar3;
                                    UIManager pUVar4;
                                    UI_Popup_Material_Tooltip this_00;
                                    Transform this_01;
                                    Transform[] pTVar7;
                                    Vector3 VStack_50;

                                    pUVar4 = UIManager.Instance;
                                    this_00 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                                    bVar3 = this_00 == null;
                                    if (bVar3)
                                    {
                                        pUVar4 = UIManager.Instance;
                                        this_00 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                                    }
                                    pTVar7 = this.CMOMDPDGBGL;
                                    uVar2 = selectedIndex;
                                    this_00.Set_1(pTVar7[uVar2], charTable.mCharNameStr, charTable.mCharInfoStr);
                                    if ((this.IJJNPDEFMJL) == ChapterType.Legend_Material)
                                    {
                                        this_01 = this_00.transform;
                                        VStack_50 = new(1.5f, 1.5f, 1.0f);
                                        value.z = VStack_50.z;
                                        value.x = VStack_50.x;
                                        value.y = VStack_50.y;
                                        this_01.localScale = value;
                                    }
                                    return;
                                };
                            }
                            else
                            {
                                iVar2 = -(2);
                                FGIDDIALBHN = this_01;
                                uVar8 = index;
                                pEVar7 = this.GoodsSetting(FGIDDIALBHN, uVar8, iVar2);
                            }
                        }
                        pUVar13 = this.FNMCEJAGEGL;
                        uVar8 = selectedIndex;
                        pLVar16 = pUVar13[uVar8].onPress;
                        EventDelegate.Set(pLVar16, pEVar7);
                        pUVar13 = this.FNMCEJAGEGL;
                        uVar8 = selectedIndex;
                        EventDelegate.Set(pUVar13[uVar8].onDragOver, pEVar7);
                        pUVar13 = this.FNMCEJAGEGL;
                        uVar8 = selectedIndex;
                        pLVar16 = pUVar13[uVar8].onRelease;
                        EventDelegate.Set(pLVar16, () =>
                        {
                            UIManager this_00;

                            this_00 = UIManager.Instance;
                            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                            return;
                        });
                        pUVar13 = this.FNMCEJAGEGL;
                        uVar8 = selectedIndex;
                        pLVar16 = pUVar13[uVar8].onDragOut;
                        EventDelegate.Set(pLVar16, () =>
                        {
                            UIManager this_00;

                            this_00 = UIManager.Instance;
                            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                            return;
                        });
                    }
                }
                index = (index) + (1);
            } while (true);
        }

        public Action GoodsSetting(List<RewardTableStr> FGIDDIALBHN, int HKBCDPHEEEA, int BFAHOGNLMOJ)
        {
            TableManager pTVar1;
            UIAtlas LNENGBAHBKI;
            UISprite[] pUVar3;
            UISprite this_02;
            CommonRscStr GStack_e0;
            GoodsStr GStack_c0;
            RewardTableStr GStack_78;

            var selectedIndex = HKBCDPHEEEA;
            pTVar1 = TableManager.Instance;
            GStack_78 = FGIDDIALBHN[selectedIndex + (BFAHOGNLMOJ)];
            GStack_c0 = pTVar1.GetGoodsTable(GStack_78.mType);
            var goods = GStack_c0;
            pTVar1 = TableManager.Instance;
            GStack_e0 = pTVar1.GetCommonRscInfo(goods.mResourceID);
            pUVar3 = this.GLHMIFJLEDJ;
            this_02 = pUVar3[selectedIndex];
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_e0.mRsc1);
            this_02.atlas = LNENGBAHBKI;
            pUVar3 = this.GLHMIFJLEDJ;
            pUVar3[selectedIndex].spriteName = GStack_e0.mRsc1_Sprite;
            return () =>
            {
                Vector3 value;
                bool bVar2;
                UIManager pUVar3;
                UI_Popup_Material_Tooltip this_00;
                Transform this_01;
                Transform[] pTVar5;
                Vector3 VStack_50;

                pUVar3 = UIManager.Instance;
                this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                bVar2 = this_00 == null;
                if (bVar2)
                {
                    pUVar3 = UIManager.Instance;
                    this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                }
                pTVar5 = this.CMOMDPDGBGL;
                if ((this_00) != (null))
                {
                    this_00.Set_1(pTVar5[selectedIndex], goods.mNameDesStr, goods.mDescriptionStr);
                    if ((this.IJJNPDEFMJL) == ChapterType.Legend_Material)
                    {
                        this_01 = this_00.transform;
                        VStack_50 = new(1.5f, 1.5f, 1.0f);
                        value.z = VStack_50.z;
                        value.x = VStack_50.x;
                        value.y = VStack_50.y;
                        this_01.localScale = value;
                    }
                    return;
                }
            };
        }
    }

    public override void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UIButton pUVar3;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pTVar1 = pTVar1.Find("Group_List_Info");
        this.DIAEHPGDGCL = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info02");
        this.MHKIJHHMEPP = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Slot");
        pGVar2 = pTVar1.gameObject;
        this.LLJPLIMGGHF = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info02/Slot");
        pGVar2 = pTVar1.gameObject;
        this.OCHPLEGLPAE = pGVar2;
        pGVar2 = this.LLJPLIMGGHF;
        UtilityClass.SetActiveSafe(pGVar2, false);
        UtilityClass.SetActiveSafe(this.OCHPLEGLPAE, false);
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid");
        this.BHLKLDPIONH = pTVar1;
        var pUVar3_00 = pTVar1.GetComponent<UIGrid>();
        this.KNLGJKILICE = pUVar3_00;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info02/Grid");
        pUVar3_00 = pTVar1.GetComponent<UIGrid>();
        this.FMOCMDFJDNG = pUVar3_00;
        pTVar1 = this.JJMOAMBLDHO.Find("Btn_Exit");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar3.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickBack);
        pTVar1 = this.JJMOAMBLDHO.Find("Label_Title");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("cronous_tower_txt_06");
        pUVar4.text = pSVar6;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_top/Text01");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("dungeon_popup_txt_07");
        pUVar4.text = pSVar6;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_top/Text02");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("dungeon_popup_txt_09");
        pUVar4.text = pSVar6;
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
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Dungeon_Evolution_RewardPopup);
        return;
    }

    public void SetChapterType(ChapterType OMFLOJFMKNO)
    {
        GameObject ppGVar1;
        GameObject pGVar2;
        TableManager pTVar3;
        ChapterStr[] pGVar4;
        GameObject this_00;
        Slot this_01;
        string value;
        Transform pTVar6;
        UIGrid pUVar7;
        GameObject original;
        Transform value_00;
        int uVar8;
        Vector3 value_01;
        StageStr GStack_478;
        ChapterStr GStack_380;
        StageStr GStack_270;

        pGVar2 = this.DIAEHPGDGCL.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, (OMFLOJFMKNO) == (ChapterType.Evolution_Material));
        pGVar2 = this.MHKIJHHMEPP.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, (OMFLOJFMKNO) != (ChapterType.Evolution_Material));
        pTVar3 = TableManager.Instance;
        pGVar4 = pTVar3.GetChapters(OMFLOJFMKNO);
        ppGVar1 = this.LLJPLIMGGHF;
        if ((OMFLOJFMKNO) != (ChapterType.Evolution_Material))
        {
            ppGVar1 = this.OCHPLEGLPAE;
        }
        original = ppGVar1;
        uVar8 = 0;
        while (true)
        {
            if ((pGVar4.Length) <= (uVar8))
            {
                pUVar7 = this.KNLGJKILICE;
                pUVar7.Reposition();
                return;
            }
            pTVar3 = TableManager.Instance;
            GStack_270 = pTVar3.GetStage(pGVar4[uVar8].mID, StageIndex.Stage1);
            var auStack_178 = GStack_270;
            this_00 = Instantiate<GameObject>(original);
            this_01 = this_00.AddComponent<Slot>();
            value = UtilityClass.StrFormat("item_{0}", uVar8);
            this_01.name = value;
            pTVar6 = this_01.transform;
            if ((OMFLOJFMKNO) == (ChapterType.Evolution_Material))
            {
                value_00 = this.BHLKLDPIONH;
            }
            else
            {
                value_00 = this.FMOCMDFJDNG.transform;
            }
            pTVar6.parent = value_00;
            pTVar6 = this_01.transform;
            value_01 = Vector3.one;
            pTVar6.localScale = value_01;
            pGVar2 = this_01.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            if ((this_01) == (null))
            {
                break;
            }
            this_01.Init(OMFLOJFMKNO);
            var auStack_2f8 = pGVar4[uVar8];
            GStack_270 = auStack_178;
            GStack_380 = auStack_2f8;
            GStack_478 = GStack_270;
            this_01.Set(GStack_380, GStack_478);
            uVar8 = (uVar8) + (1);
        }
    }
}