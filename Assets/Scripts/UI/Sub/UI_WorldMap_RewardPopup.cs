using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UIManager;

[CanBack]
public class UI_WorldMap_RewardPopup : BaseSubUI
{
    private UIGrid COILIDDAJFF;
    private UIGrid DFPNBNBIJHK;
    private Transform OKLPOHPLGNC;
    private readonly int OPKFGMKCOAG;
    private readonly int MMMMKOAJECP;
    private GameDefine.ComplexType LKBCFOJINHN;
    private GameDefine.ChapterIndex LEBLAOKLPNN;
    private List<Slot_Char> PGMCPOPBIOA;
    private List<Slot_Item> OCCKOLFGJNB;

    private class Slot_Char : MonoBehaviour
    {
        private int NEKPGNGJGGJ;
        private int PIMKIMIKPID;
        private int NOLBLLLMFOP;
        private UISprite IDACADBEKMA;
        private List<UISprite> CLFLBMLPJMB;
        private UIEventTrigger IJFPGGFCKDE;

        public void Init(int IJFECOHNEDK)
        {
            int iVar1;
            int iVar2;
            TableManager pTVar3;
            char[] separator;
            string[] pSVar5;
            UIAtlas LNENGBAHBKI;
            UISprite this_00;
            GameObject this_01;
            int index;
            UISprite this_02;
            string IKJABLBJKOG;
            CharRscTableStr GStack_260;
            CharacterTableStr GStack_1b0;
            CharacterTableStr GStack_f8;

            this.NEKPGNGJGGJ = IJFECOHNEDK;
            pTVar3 = TableManager.Instance;
            GStack_1b0 = pTVar3.GetCharacterTable(IJFECOHNEDK);
            GStack_f8 = GStack_1b0;
            iVar2 = Inlined.FUN_01a25488(GStack_f8, new());
            this.PIMKIMIKPID = iVar2;
            this.NOLBLLLMFOP = GStack_f8.mGrade;
            pTVar3 = TableManager.Instance;
            GStack_260 = pTVar3.GetCharResourceTable(this.PIMKIMIKPID);
            separator = new char[1];
            separator[0] = '#';
            pSVar5 = GStack_260.mPortraitSprite.Split(separator);
            this_02 = this.IDACADBEKMA;
            IKJABLBJKOG = pSVar5[0];
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(IKJABLBJKOG);
            this_02.atlas = LNENGBAHBKI;
            this.IDACADBEKMA.spriteName = pSVar5[1];
            index = 0;
            do
            {
                iVar1 = this.NOLBLLLMFOP;
                this_00 = this.CLFLBMLPJMB[index];
                this_01 = this_00.gameObject;
                this_01.SetActive((index) < (iVar1));
                index = (index) + (1);
            } while ((index) != (6));
            return;
        }

        public void Awake()
        {
            int length;
            Transform pTVar1;
            UISprite pUVar2;
            List<UISprite> this_00;
            StringBuilder this_01;
            string n;
            UISprite item;
            GameObject this_03;
            UIEventTrigger pUVar3;
            List<EventDelegate> GKMEFHBPPKM;
            int iVar4;
            int iStack_54;

            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Reward/Char/Portrait");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.IDACADBEKMA = pUVar2;
            this_00 = new();
            this.CLFLBMLPJMB = this_00;
            this_01 = new();
            iVar4 = 0;
            do
            {
                length = this_01.Length;
                this_01.Remove(0, length);
                iStack_54 = iVar4;
                this_01.AppendFormat("Reward/Char/GradeGroup/Grade{0}", iStack_54);
                pTVar1 = this.transform;
                n = this_01.ToString();
                pTVar1 = pTVar1.Find(n);
                item = pTVar1.GetComponent<UISprite>();
                this.CLFLBMLPJMB.Add(item);
                iVar4 = (iVar4) + (1);
            } while ((iVar4) != (6));
            this_03 = this.gameObject;
            pUVar3 = this_03.GetComponent<UIEventTrigger>();
            this.IJFPGGFCKDE = pUVar3;
            GKMEFHBPPKM = pUVar3.onLongTouch;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                int EEMBMICGNJJ;
                UIManager this_00;
                UI_Popup_PlayerInfo this_01;

                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo) as UI_Popup_PlayerInfo;
                EEMBMICGNJJ = this.NEKPGNGJGGJ;
                this_01.Init(EEMBMICGNJJ, 1, true, new());
                return;
            });
            return;
        }

        public void OnDestroy()
        {
            int iVar1;
            int index;
            List<UISprite> this_00;
            index = 0;
            while (true)
            {
                iVar1 = this.CLFLBMLPJMB.Count;
                this_00 = this.CLFLBMLPJMB;
                if ((this_00) == (null))
                {
                    break;
                }
                if ((iVar1) <= (index))
                {
                    this_00.Clear();
                    this.IDACADBEKMA = null;
                    return;
                }
                this_00[index] = null;
                index = (index) + (1);
            }
        }
    }

    private class Slot_Item : MonoBehaviour
    {
        private int BNGBMHIJGOH;
        private bool FHBBPCCFAND;
        private UISprite IDACADBEKMA;
        private UIEventTrigger IJFPGGFCKDE;

        public void Init(int NBFKAKBLABM, bool BKKIPIEFHKL, Transform IECJCNJEKKJ)
        {
            bool bVar3;
            int iVar4;
            TableManager pTVar5;
            UIAtlas LNENGBAHBKI;
            GameObject this_01;
            UIEventTrigger pUVar7;
            List<EventDelegate> pLVar9;
            UISprite this_02;
            ItemTableStr GStack_c0;
            CommonRscStr GStack_70;
            string pOVar10;
            string pOVar11;

            var tooltipTransform = IECJCNJEKKJ;
            this.BNGBMHIJGOH = NBFKAKBLABM;
            this.FHBBPCCFAND = BKKIPIEFHKL;
            var titleStr = string.Empty;
            var descStr = string.Empty;
            var resource = string.Empty;
            if ((this.FHBBPCCFAND) == (false))
            {
                pTVar5 = TableManager.Instance;
                GStack_c0 = pTVar5.GetItemInfo(this.BNGBMHIJGOH);
                pOVar10 = GStack_c0.mNameStr;
                pOVar11 = GStack_c0.mDescriptionStr;
                resource = GStack_c0.mCommonRscTableIDStr;
            }
            else
            {
                pTVar5 = TableManager.Instance;
                var GStack_c0_00 = pTVar5.GetGoodsTable((EGAME_GOODS_TYPE)this.BNGBMHIJGOH);
                pOVar10 = GStack_c0_00.mNameDesStr;
                pOVar11 = GStack_c0_00.mDescriptionStr;
                resource = GStack_c0_00.mResourceIDStr;
            }
            pTVar5 = TableManager.Instance;
            GStack_70 = pTVar5.GetCommonRscInfoByKey(resource);
            bVar3 = string.IsNullOrEmpty(GStack_70.mRsc1);
            if (!(bVar3))
            {
                iVar4 = GStack_70.mRsc1.Length;
                if (((1) < (iVar4)) && !string.IsNullOrEmpty(GStack_70.mRsc1_Sprite))
                {
                    iVar4 = GStack_70.mRsc1_Sprite.Length;
                    if ((1) < (iVar4))
                    {
                        this_02 = this.IDACADBEKMA;
                        LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_70.mRsc1);
                        this_02.atlas = LNENGBAHBKI;
                        this.IDACADBEKMA.spriteName = GStack_70.mRsc1_Sprite;
                        titleStr = pOVar10;
                        descStr = pOVar11;
                    }
                }
            }
            this_01 = this.gameObject;
            pUVar7 = this_01.GetComponent<UIEventTrigger>();
            this.IJFPGGFCKDE = pUVar7;
            pLVar9 = pUVar7.onLongTouch;
            EventDelegate.Set(pLVar9, () =>
            {
                UIManager this_00;
                UI_Popup_Material_Tooltip this_01;

                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                this_01.Set_1(tooltipTransform, titleStr, descStr);
                return;
            });
            pLVar9 = this.IJFPGGFCKDE.onRelease;
            EventDelegate.Set(pLVar9, () =>
            {
                UIManager this_00;

                this_00 = UIManager.Instance;
                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                return;
            });
            return;
        }

        public void Awake()
        {
            Transform pTVar1;
            UISprite pUVar2;

            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Reward/Item/Item");
            pUVar2 = pTVar1.GetComponent<UISprite>();
            this.IDACADBEKMA = pUVar2;
            return;
        }
    }

    private struct InnerItemTypeStr
    {
        public bool mIsGoodsType;
        public int mTableID;
    }

    public override void Awake()
    {
        int iVar1;
        eMAIN_UI UVar2;
        ComplexType GVar3;
        UIManager pUVar4;
        Transform pTVar5;
        UIButton pUVar6;
        GameObject pGVar7;
        BaseDropList pBVar8;
        Action<int> pAVar9;
        GameInfo pGVar10;
        List<EventDelegate> GKMEFHBPPKM;
        ChapterStr GStack_170;
        ChapterStr GStack_e8;

        base.Awake();
        pUVar4 = UIManager.Instance;
        UVar2 = pUVar4.GetCurrentMainUiType();
        if ((UVar2) == (UIManager.eMAIN_UI.UI_Expedition))
        {
            this.LKBCFOJINHN = ComplexType.NORMAL;
            this.LEBLAOKLPNN = ChapterIndex.Chapter1;
            GVar3 = ComplexType.NORMAL;
            GStack_170.mChapter_button = (int)ChapterIndex.Chapter1;
        }
        else
        {
            pGVar10 = GameInfo.Instance;
            GVar3 = pGVar10.CurrentComplex;
            this.LKBCFOJINHN = GVar3;
            pGVar10 = GameInfo.Instance;
            GStack_e8 = pGVar10.CurrentChapter;
            this.LEBLAOKLPNN = (ChapterIndex) GStack_e8.mChapter_button;
            pGVar10 = GameInfo.Instance;
            GVar3 = pGVar10.CurrentComplex;
            pGVar10 = GameInfo.Instance;
            GStack_170 = pGVar10.CurrentChapter;
        }
        this.Show(GVar3, (ChapterIndex)GStack_170.mChapter_button);
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Btn_Exit");
        pUVar6 = pTVar5.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar6.onClick;
        EventDelegate.Add(GKMEFHBPPKM, () =>
        {
            UIManager pUVar1;

            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
            pUVar1 = UIManager.Instance;
            pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_WorldMap_RewardPopup);
            return;
        });
        pUVar4 = UIManager.Instance;
        UVar2 = pUVar4.GetCurrentMainUiType();
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Btn_DropList_Level");
        pGVar7 = pTVar5.gameObject;
        pBVar8 = pGVar7.AddComponent<BaseDropList>();
        iVar1 = this.OPKFGMKCOAG;
        pBVar8.InitDropListSlot(iVar1, "DropList", "Slot", "Label", "Block/Label", "Block", "selectstage_000", this.ClickLevelSlot, 1, 1);
        if ((UVar2) == (UIManager.eMAIN_UI.UI_Expedition))
        {
            pBVar8.SelectSetting((int)(this.LKBCFOJINHN) + (-(1)));
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("Btn_DropList_Chapter");
            pGVar7 = pTVar5.gameObject;
            pBVar8 = pGVar7.AddComponent<BaseDropList>();
            iVar1 = this.MMMMKOAJECP;
            pBVar8.InitDropListSlot(iVar1, "DropList", "Slot", "Label", "Block/Label", "Block", "chapterbutton_000", this.ClickChapterSlot, 1, 1);
            GStack_e8.mChapter_button = (int)this.LEBLAOKLPNN;
        }
        else
        {
            pGVar10 = GameInfo.Instance;
            GVar3 = pGVar10.CurrentComplex;
            pBVar8.SelectSetting((int)(GVar3) - 1);
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("Btn_DropList_Chapter");
            pGVar7 = pTVar5.gameObject;
            pBVar8 = pGVar7.AddComponent<BaseDropList>();
            iVar1 = this.MMMMKOAJECP;
            pBVar8.InitDropListSlot(iVar1, "DropList", "Slot", "Label", "Block/Label", "Block", "chapterbutton_000", this.ClickChapterSlot, 1, 1);
            pGVar10 = GameInfo.Instance;
            GStack_e8 = pGVar10.CurrentChapter;
        }
        pBVar8.SelectSetting((GStack_e8.mChapter_button) + (-(1)));
        return;
    }

    public void Show(ComplexType BAJJAJDOBKB, ChapterIndex PIKLFOEBMPF)
    {
        int iVar1;
        int JCCKOJJLIHL;
        int uVar2;
        bool bVar3;
        int iVar4;
        int iVar5;
        int iVar6;
        TableManager pTVar7;
        string pSVar8;
        Transform pTVar9;
        UILabel pUVar10;
        List<int> this_00;
        List<InnerItemTypeStr> this_01;
        List<RewardTableStr> this_02;
        InnerItemTypeStr UVar11;
        UISprite pUVar13;
        UIGrid pUVar14;
        GameObject pUVar15;
        GameObject pGVar16;
        Slot_Char this_03;
        IEnumerator pIVar18;
        Slot_Item this_04;
        Slot_Char pDVar19;
        GameObject pUVar20;
        Transform pTVar21;
        InnerItemTypeStr UVar22;
        string ppSVar24;
        UIGrid pUVar25;
        int index;
        int uVar26;
        int iVar27;
        Vector3 VVar28;

        pTVar7 = TableManager.Instance;
        var auStack_108 = pTVar7.GetChapter(ChapterType.NormalBattle, PIKLFOEBMPF, BAJJAJDOBKB);
        uVar2 = (int)auStack_108.mChapter_button;
        if ((BAJJAJDOBKB) == (ComplexType.NORMAL))
        {
            pTVar7 = TableManager.Instance;
            ppSVar24 = "selectstage_0001";
            pSVar8 = pTVar7.GetDescription(ppSVar24);
        }
        else if (BAJJAJDOBKB == ComplexType.HARD)
        {
            pTVar7 = TableManager.Instance;
            ppSVar24 = "selectstage_0002";
            pSVar8 = pTVar7.GetDescription(ppSVar24);
        }
        else
        {
            pSVar8 = string.Empty;
            if ((BAJJAJDOBKB) == (ComplexType.HELL))
            {
                pTVar7 = TableManager.Instance;
                ppSVar24 = "selectstage_0003";
                pSVar8 = pTVar7.GetDescription(ppSVar24);
            }
        }
        pSVar8 = UtilityClass.StrFormat_1("{0}({1})", auStack_108.mChapter_NameStr, pSVar8);
        pTVar9 = this.transform;
        pTVar9 = pTVar9.Find("Back/Line_Top/Label_Title");
        pUVar10 = pTVar9.GetComponent<UILabel>();
        pUVar10.text = pSVar8;
        this_00 = new();
        this_01 = new();
        JCCKOJJLIHL = 0;
        iVar6 = 0;
        do
        {
            pTVar7 = TableManager.Instance;
            this_02 = pTVar7.GetRewardTable((iVar6) + (((((int)BAJJAJDOBKB) * (100)) + ((uVar2) * (10))) | (1)));
            if ((((this_02) != (null)) && 0 < this_02.Count))
            {
                index = 0;
                do
                {
                    if ((JCCKOJJLIHL) < (1))
                    {
                        var auStack_108_00 = this_02[index];
                        if ((auStack_108_00.mType) == EGAME_GOODS_TYPE.EQUIPMENT)
                        {
                            auStack_108_00 = this_02[index];
                            JCCKOJJLIHL = auStack_108_00.mRewardID;
                        }
                    }
                    var auStack_108_01 = this_02[index];
                    if ((auStack_108_01.mType) == EGAME_GOODS_TYPE.CHAR)
                    {
                        auStack_108_01 = this_02[index];
                        uVar26 = auStack_108_01.mRewardID;
                        iVar4 = Mathf.FloorToInt((uVar26) * (0.1f));
                        iVar27 = 1;
                        do
                        {
                            bVar3 = this_00.Contains(((iVar4) * (10)) + (iVar27));
                            if (bVar3)
                            {
                                goto LAB_016a195c;
                            }
                            iVar1 = (iVar27) + (-(1));
                            iVar27 = (iVar27) + (1);
                        } while ((iVar1) < (4));
                        auStack_108_01 = this_02[index];
                        this_00.Add(auStack_108_01.mRewardID);
                    }
                LAB_016a195c:
                    auStack_108_01 = this_02[index];
                    if ((auStack_108_01.mType) == EGAME_GOODS_TYPE.ITEM)
                    {
                        iVar27 = 0;
                        do
                        {
                            iVar4 = this_01.Count;
                            if ((iVar4) <= (iVar27))
                            {
                                auStack_108_01 = this_02[index];
                                UVar11 = new() { mIsGoodsType = false, mTableID = auStack_108_01.mRewardID };
                                this_01.Add(UVar11);
                                index = (index) + (1);
                                iVar4 = this_02.Count;
                                continue;
                            }
                            UVar11 = this_01[iVar27];
                            auStack_108_01 = this_02[index];
                            iVar27 = (iVar27) + (1);
                        } while ((auStack_108_01.mRewardID) != (UVar11.mTableID));
                    }
                    else
                    {
                        auStack_108_01 = this_02[index];
                        if ((EGAME_GOODS_TYPE.GOLD) <= (auStack_108_01.mType))
                        {
                            auStack_108_01 = this_02[index];
                            uVar26 = auStack_108_01.mRewardID;
                            if ((0) < (auStack_108_01.mRewardID))
                            {
                                iVar27 = 0;
                                iVar4 = this_01.Count;
                                while ((iVar27) < (iVar4))
                                {
                                    UVar11 = this_01[iVar27];
                                    iVar27 = (iVar27) + (1);
                                    if ((uVar26) == (UVar11.mTableID))
                                    {
                                        index = (index) + (1);
                                        iVar4 = this_02.Count;
                                        goto _bottom;
                                    }
                                }
                                UVar11 = new() { mIsGoodsType = true, mTableID = auStack_108_01.mRewardID };
                                this_01.Add(UVar11);
                            _bottom:
                                index = (index) + (1);
                                iVar4 = this_02.Count;
                                continue;
                            }
                            auStack_108_01 = this_02[index];
                            uVar26 = (int)auStack_108_01.mType;
                            if ((auStack_108_01.mType) != (0))
                            {
                                iVar27 = 0;
                                iVar4 = this_01.Count;
                                while ((iVar27) < (iVar4))
                                {
                                    UVar11 = this_01[iVar27];
                                    iVar27 = (iVar27) + (1);
                                    if ((uVar26) == (UVar11.mTableID))
                                    {
                                        index = (index) + (1);
                                        iVar4 = this_02.Count;
                                        goto _bottom;
                                    }
                                }
                                UVar11 = new() { mIsGoodsType = true, mTableID = uVar26 };
                                this_01.Add(UVar11);
                            _bottom:
                                index = (index) + (1);
                                iVar4 = this_02.Count;
                                continue;
                            }
                        }
                    }
                    index = (index) + (1);
                    iVar4 = this_02.Count;
                } while ((index) < (iVar4));
            }
            iVar6 = (iVar6) + (1);
            if ((iVar6) == (9))
            {
                pTVar9 = this.transform;
                pTVar9 = pTVar9.Find("Group_List_Info_Equip/Label_Equip");
                pUVar10 = pTVar9.GetComponent<UILabel>();
                pTVar7 = TableManager.Instance;
                pSVar8 = pTVar7.GetDescription("dungeon_popup_txt_24");
                pUVar10.text = pSVar8;
                if ((JCCKOJJLIHL) < (1))
                {
                    pTVar9 = this.transform;
                    pTVar9 = pTVar9.Find("Group_List_Info_Equip/Slot/Reward/Equip/SetIcon");
                    pUVar13 = pTVar9.GetComponent<UISprite>();
                    pUVar13.spriteName = string.Empty;
                    pTVar9 = this.transform;
                    pTVar9 = pTVar9.Find("Group_List_Info_Equip/Slot/Label_Equip_Name");
                    pUVar10 = pTVar9.GetComponent<UILabel>();
                    pUVar10.text = String.Empty;
                    pTVar9 = this.transform;
                    pTVar9 = pTVar9.Find("Group_List_Info_Equip/Slot/Label_Equip_Info");
                    pUVar10 = pTVar9.GetComponent<UILabel>();
                    pUVar10.text = String.Empty;
                }
                else
                {
                    pTVar7 = TableManager.Instance;
                    var auStack_108_02 = pTVar7.GetEquipmentMainTable(JCCKOJJLIHL);
                    var iStack_74 = ((int)auStack_108_02.mSetType) - (1);
                    pSVar8 = UtilityClass.StrFormat("ui_common_set_icon_0{0}", iStack_74);
                    pTVar9 = this.transform;
                    pTVar9 = pTVar9.Find("Group_List_Info_Equip/Slot/Reward/Equip/SetIcon");
                    pUVar13 = pTVar9.GetComponent<UISprite>();
                    pUVar13.spriteName = pSVar8;
                    pTVar9 = this.transform;
                    pTVar9 = pTVar9.Find("Group_List_Info_Equip/Slot/Label_Equip_Name");
                    pUVar10 = pTVar9.GetComponent<UILabel>();
                    pTVar7 = TableManager.Instance;
                    var uStack_78 = (int)auStack_108_02.mSetType;
                    pSVar8 = UtilityClass.StrFormat("rewardinfo_{0}_title", uStack_78);
                    pSVar8 = pTVar7.GetDescription(pSVar8);
                    pUVar10.text = pSVar8;
                    pTVar9 = this.transform;
                    pTVar9 = pTVar9.Find("Group_List_Info_Equip/Slot/Label_Equip_Info");
                    pUVar10 = pTVar9.GetComponent<UILabel>();
                    pTVar7 = TableManager.Instance;
                    var uStack_10c = (int)auStack_108_02.mSetType;
                    pSVar8 = UtilityClass.StrFormat("rewardinfo_{0}_description", uStack_10c);
                    pSVar8 = pTVar7.GetDescription(pSVar8);
                    pUVar10.text = pSVar8;
                }
                pTVar9 = this.transform;
                pTVar9 = pTVar9.Find("Group_List_Info_Char/Label_Char");
                pUVar10 = pTVar9.GetComponent<UILabel>();
                pTVar7 = TableManager.Instance;
                pSVar8 = pTVar7.GetDescription("dungeon_popup_txt_25");
                pUVar10.text = pSVar8;
                pTVar9 = this.transform;
                pTVar9 = pTVar9.Find("Group_List_Info_Char/ScrollView/Grid");
                pUVar14 = pTVar9.GetComponent<UIGrid>();
                this.COILIDDAJFF = pUVar14;
                pTVar9 = this.transform;
                pTVar9 = pTVar9.Find("Group_List_Info_Char/ScrollView/Slot");
                pUVar15 = pTVar9.gameObject;
                pGVar16 = pUVar15.gameObject;
                pGVar16.SetActive(true);
                iVar4 = this.PGMCPOPBIOA.Count;
                iVar5 = this_00.Count;
                if ((iVar5) < (iVar4))
                {
                    iVar6 = this_00.Count;
                    while (true)
                    {
                        iVar4 = this.PGMCPOPBIOA.Count;
                        if ((iVar4) <= (iVar6))
                        {
                            break;
                        }
                        pDVar19 = this.PGMCPOPBIOA[iVar6];
                        pGVar16 = pDVar19.gameObject;
                        pGVar16.SetActive(false);
                        iVar6 = (iVar6) + (1);
                    }
                }
                iVar6 = 0;
                while (true)
                {
                    iVar4 = this_00.Count;
                    if ((iVar4) <= (iVar6))
                    {
                        break;
                    }
                    iVar4 = this.PGMCPOPBIOA.Count;
                    if ((iVar6) < (iVar4))
                    {
                        this_03 = this.PGMCPOPBIOA[iVar6];
                        pDVar19 = this.PGMCPOPBIOA[iVar6];
                        pGVar16 = pDVar19.gameObject;
                        pGVar16.SetActive(true);
                    }
                    else
                    {
                        pUVar20 = GameObject.Instantiate<GameObject>(pUVar15);
                        pTVar9 = pUVar20.transform;
                        pGVar16 = this.COILIDDAJFF.gameObject;
                        pTVar21 = pGVar16.transform;
                        pTVar9.parent = pTVar21;
                        pTVar9 = pUVar20.transform;
                        VVar28 = Vector3.one;
                        pTVar9.localScale = VVar28;
                        this_03 = pUVar20.AddComponent<Slot_Char>();
                        this.PGMCPOPBIOA.Add(this_03);
                    }
                    iVar4 = this_00[iVar6];
                    this_03.Init(iVar4);
                    iVar6 = (iVar6) + (1);
                }
                pUVar25 = this.COILIDDAJFF;
                pUVar25.Reposition();
                pTVar9 = this.COILIDDAJFF.transform;
                var pUVar17 = pTVar9.parent;
                pIVar18 = this.RePositionScrollView(pUVar17);
                this.StartCoroutine(pIVar18);
                UtilityClass.SetActiveSafe(pUVar15, false);
                pTVar9 = this.transform;
                pTVar9 = pTVar9.Find("Group_List_Info_Item/Label_Item");
                pUVar10 = pTVar9.GetComponent<UILabel>();
                pTVar7 = TableManager.Instance;
                pSVar8 = pTVar7.GetDescription("dungeon_popup_txt_26");
                pUVar10.text = pSVar8;
                pTVar9 = this.transform;
                pTVar9 = pTVar9.Find("Group_List_Info_Item/ScrollView/Grid");
                pUVar14 = pTVar9.GetComponent<UIGrid>();
                this.DFPNBNBIJHK = pUVar14;
                pTVar9 = this.transform;
                pTVar9 = pTVar9.Find("Group_List_Info_Item/Tooltip_Position");
                pTVar9 = pTVar9.transform;
                this.OKLPOHPLGNC = pTVar9;
                pTVar9 = this.transform;
                pTVar9 = pTVar9.Find("Group_List_Info_Item/ScrollView/Slot");
                pUVar15 = pTVar9.gameObject;
                pGVar16 = pUVar15.gameObject;
                pGVar16.SetActive(true);
                iVar4 = this.OCCKOLFGJNB.Count;
                iVar5 = this_01.Count;
                if ((iVar5) < (iVar4))
                {
                    iVar6 = this_01.Count;
                    while (true)
                    {
                        iVar4 = this.OCCKOLFGJNB.Count;
                        if ((iVar4) <= (iVar6))
                        {
                            break;
                        }
                        var pDVar19_00 = this.OCCKOLFGJNB[iVar6];
                        pGVar16 = pDVar19_00.gameObject;
                        pGVar16.SetActive(false);
                        iVar6 = (iVar6) + (1);
                    }
                }
                iVar6 = 0;
                do
                {
                    iVar4 = this_01.Count;
                    if ((iVar4) <= (iVar6))
                    {
                        pUVar25 = this.DFPNBNBIJHK;
                        pUVar25.Reposition();
                        if ((this.DFPNBNBIJHK) != (null))
                        {
                            pTVar9 = this.DFPNBNBIJHK.transform;
                            if ((pTVar9) != (null))
                            {
                                pUVar17 = pTVar9.parent;
                                pIVar18 = this.RePositionScrollView(pUVar17);
                                this.StartCoroutine(pIVar18);
                                UtilityClass.SetActiveSafe(pUVar15, false);
                                return;
                            }
                        }
                    }
                    iVar4 = this.OCCKOLFGJNB.Count;
                    if ((iVar6) < (iVar4))
                    {
                        this_04 = this.OCCKOLFGJNB[iVar6];
                        var pDVar19_00 = this.OCCKOLFGJNB[iVar6];
                        pGVar16 = pDVar19_00.gameObject;
                        pGVar16.SetActive(true);
                    }
                    else
                    {
                        pUVar20 = GameObject.Instantiate<GameObject>(pUVar15);
                        pTVar9 = pUVar20.transform;
                        pGVar16 = this.DFPNBNBIJHK.gameObject;
                        pTVar21 = pGVar16.transform;
                        pTVar9.parent = pTVar21;
                        pTVar9 = pUVar20.transform;
                        VVar28 = Vector3.one;
                        pTVar9.localScale = VVar28;
                        this_04 = pUVar20.AddComponent<Slot_Item>();
                        this.OCCKOLFGJNB.Add(this_04);
                    }
                    UVar11 = this_01[iVar6];
                    UVar22 = this_01[iVar6];
                    bVar3 = UVar22.mIsGoodsType != false;
                    this_04.Init(UVar11.mTableID, bVar3, this.OKLPOHPLGNC);
                    iVar6 = (iVar6) + (1);
                } while (true);
            }
        } while (true);
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickExit();
        return;
    }

    public UI_WorldMap_RewardPopup()
    {
        List<Slot_Char> this_00;
        List<Slot_Item> this_01;

        this.OPKFGMKCOAG = 3;
        this.MMMMKOAJECP = 8;
        this_00 = new();
        this.PGMCPOPBIOA = this_00;
        this_01 = new();
        this.OCCKOLFGJNB = this_01;
        return;
    }

    public void ClickChapterSlot(int FGNBLEPEEJI)
    {
        this.LEBLAOKLPNN = (ChapterIndex)(FGNBLEPEEJI) + 1;
        this.Show(this.LKBCFOJINHN, this.LEBLAOKLPNN);
        return;
    }

    public void ClickExit()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_WorldMap_RewardPopup);
        return;
    }

    public void ClickLevelSlot(int FGNBLEPEEJI)
    {
        this.LKBCFOJINHN = (ComplexType)(FGNBLEPEEJI) + 1;
        this.Show(this.LKBCFOJINHN, this.LEBLAOKLPNN);
        return;
    }

    public IEnumerator RePositionScrollView(Transform tfScrollView)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        UIScrollView this_00;
        UIPanel this_01;
        Transform this_02;
        Vector3 VVar2;
        Vector3 VVar3;
        Vector3 VStack_40;
        Vector2 VStack_28;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00 = tfScrollView.GetComponent<UIScrollView>();
                this_01 = this_00.panel;
                VStack_28 = new(0.0f, 0.0f);
                this_01.clipOffset = VStack_28;
                this_02 = tfScrollView;
                VVar2 = this_02.localPosition;
                VVar3 = tfScrollView.localPosition;
                VStack_40 = new(0.0f, VVar2.y, VVar3.z);
                VVar2.z = VStack_40.z;
                VVar2.x = VStack_40.x;
                VVar2.y = VStack_40.y;
                this_02.localPosition = VVar2;
            }
            else if (DKPPOLODFOJ == 0)
            {
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }
}