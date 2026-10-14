using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Dungeon_Equip_RewardPopup : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private GameObject LLJPLIMGGHF;
    private Transform BHLKLDPIONH;
    private UIGrid KNLGJKILICE;

    private class Slot : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private GameObject[] GDINECDOCEF;
        private UILabel LJGPIBIDCMC;
        private GameObject[] PEMIFMANBPP;
        private UISprite[] GMBDMMHBGHI;
        private GameObject[] FNJLACJMENL;
        private UISprite[] HGHMBKMDKCE;
        private GameObject[] GCGBFDIKENE;
        private GameObject[] DBDNEEFLMMG;
        private GameObject[] AGHPABAOOEN;
        private UIGrid KNLGJKILICE;
        private GameObject[] LFEOFJPLOCM;
        private UIEventTrigger[] EMDOKJILLGL;
        private Transform[] MGFFOECPGKJ;
        private List<GameDefine.RewardTableStr> KHPHNMJNDJK;
        private List<GameDefine.RewardTableStr> OCJGMIAHKOA;

        public void Awake()
        {
            Transform pTVar1;
            GameObject[] pGVar2;
            GameObject pGVar3;
            UILabel pUVar6;
            string pSVar9;
            UISprite pUVar10;
            UIEventTrigger pUVar11;
            int uVar12;
            UISprite[] pUVar13;
            UIEventTrigger[] pUVar14;
            Transform[] pTVar15;
            int iStack_7c;
            int iStack_78;
            int iStack_74;
            int iStack_70;
            int iStack_6c;
            int iStack_68;
            int iStack_64;

            pTVar1 = this.transform;
            this.JJMOAMBLDHO = pTVar1;
            pGVar2 = new GameObject[3];
            pTVar1 = this.JJMOAMBLDHO.Find("Dungeon_Name/Icon_List/Icon_Item_6001");
            pGVar3 = pTVar1.gameObject;
            pGVar2[0] = pGVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("Dungeon_Name/Icon_List/Icon_Item_6002");
            pGVar3 = pTVar1.gameObject;
            pGVar2[1] = pGVar3;
            pTVar1 = this.JJMOAMBLDHO.Find("Dungeon_Name/Icon_List/Icon_Item_6003");
            pGVar3 = pTVar1.gameObject;
            pGVar2[2] = pGVar3;
            this.GDINECDOCEF = pGVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Dungeon_Name/Label_Name");
            pUVar6 = pTVar1.GetComponent<UILabel>();
            this.LJGPIBIDCMC = pUVar6;
            pTVar1 = this.JJMOAMBLDHO.Find("Reward");
            var pUVar7_00 = pTVar1.GetComponent<UIGrid>();
            this.KNLGJKILICE = pUVar7_00;
            uVar12 = 0;
            while (true)
            {
                if ((this.PEMIFMANBPP.Length) <= (uVar12))
                {
                    return;
                }
                pGVar2 = this.PEMIFMANBPP;
                pTVar1 = this.JJMOAMBLDHO;
                iStack_64 = (uVar12) + (1);
                pSVar9 = UtilityClass.StrFormat("Reward/Item_Slot{0:00}/Item_Equip", iStack_64);
                pTVar1 = pTVar1.Find(pSVar9);
                pGVar3 = pTVar1.gameObject;
                pGVar2[uVar12] = pGVar3;
                pGVar2 = this.PEMIFMANBPP;
                UtilityClass.SetActiveSafe(pGVar2[uVar12], false);
                pUVar13 = this.GMBDMMHBGHI;
                pTVar1 = this.JJMOAMBLDHO;
                iStack_68 = (uVar12) + (1);
                pSVar9 = UtilityClass.StrFormat("Reward/Item_Slot{0:00}/Item_Equip/Set_Mark", iStack_68);
                pTVar1 = pTVar1.Find(pSVar9);
                pUVar10 = pTVar1.GetComponent<UISprite>();
                pUVar13[uVar12] = pUVar10;
                pGVar2 = this.GCGBFDIKENE;
                pTVar1 = this.JJMOAMBLDHO;
                iStack_6c = (uVar12) + (1);
                pSVar9 = UtilityClass.StrFormat("Reward/Item_Slot{0:00}/Item_Water_Light", iStack_6c);
                pTVar1 = pTVar1.Find(pSVar9);
                pGVar3 = pTVar1.gameObject;
                pGVar2[uVar12] = pGVar3;
                pGVar2 = this.GCGBFDIKENE;
                UtilityClass.SetActiveSafe(pGVar2[uVar12], false);
                pGVar2 = this.DBDNEEFLMMG;
                pTVar1 = this.JJMOAMBLDHO;
                iStack_70 = (uVar12) + (1);
                pSVar9 = UtilityClass.StrFormat("Reward/Item_Slot{0:00}/Item_Water_Dark", iStack_70);
                pTVar1 = pTVar1.Find(pSVar9);
                pGVar3 = pTVar1.gameObject;
                pGVar2[uVar12] = pGVar3;
                pGVar2 = this.DBDNEEFLMMG;
                UtilityClass.SetActiveSafe(pGVar2[uVar12], false);
                pGVar2 = this.AGHPABAOOEN;
                pTVar1 = this.JJMOAMBLDHO;
                iStack_74 = (uVar12) + (1);
                pSVar9 = UtilityClass.StrFormat("Reward/Item_Slot{0:00}/Item_Water_Chaos", iStack_74);
                pTVar1 = pTVar1.Find(pSVar9);
                pGVar3 = pTVar1.gameObject;
                pGVar2[uVar12] = pGVar3;
                pGVar2 = this.AGHPABAOOEN;
                UtilityClass.SetActiveSafe(pGVar2[uVar12], false);
                pGVar2 = this.FNJLACJMENL;
                pTVar1 = this.JJMOAMBLDHO;
                iStack_78 = (uVar12) + (1);
                pSVar9 = UtilityClass.StrFormat("Reward/Item_Slot{0:00}/Relic_Stone", iStack_78);
                pTVar1 = pTVar1.Find(pSVar9);
                pGVar3 = pTVar1.gameObject;
                pGVar2[uVar12] = pGVar3;
                pGVar2 = this.FNJLACJMENL;
                UtilityClass.SetActiveSafe(pGVar2[uVar12], false);
                pGVar2 = this.FNJLACJMENL;
                pUVar13 = this.HGHMBKMDKCE;
                pUVar10 = pGVar2[uVar12].GetComponent<UISprite>();
                pUVar13[uVar12] = pUVar10;
                pGVar2 = this.LFEOFJPLOCM;
                pTVar1 = this.JJMOAMBLDHO;
                iStack_7c = (uVar12) + (1);
                pSVar9 = UtilityClass.StrFormat("Reward/Item_Slot{0:00}", iStack_7c);
                pTVar1 = pTVar1.Find(pSVar9);
                pGVar3 = pTVar1.gameObject;
                pGVar2[uVar12] = pGVar3;
                pGVar2 = this.LFEOFJPLOCM;
                pUVar14 = this.EMDOKJILLGL;
                pUVar11 = pGVar2[uVar12].GetComponent<UIEventTrigger>();
                pUVar14[uVar12] = pUVar11;
                pGVar2 = this.LFEOFJPLOCM;
                pTVar15 = this.MGFFOECPGKJ;
                if ((pGVar2[uVar12]) == (null))
                {
                    break;
                }
                pTVar1 = pGVar2[uVar12].transform;
                pTVar1 = pTVar1.Find("Tooltip_Position");
                pTVar15[uVar12] = pTVar1;
                uVar12 = (uVar12) + (1);
            }
        }

        public Slot()
        {
            GameObject[] pGVar1;
            UISprite[] pUVar2;
            UIEventTrigger[] pUVar3;
            Transform[] pTVar4;

            pGVar1 = new GameObject[9];
            this.PEMIFMANBPP = pGVar1;
            pUVar2 = new UISprite[9];
            this.GMBDMMHBGHI = pUVar2;
            pGVar1 = new GameObject[9];
            this.FNJLACJMENL = pGVar1;
            pUVar2 = new UISprite[9];
            this.HGHMBKMDKCE = pUVar2;
            pGVar1 = new GameObject[9];
            this.GCGBFDIKENE = pGVar1;
            pGVar1 = new GameObject[9];
            this.DBDNEEFLMMG = pGVar1;
            pGVar1 = new GameObject[9];
            this.AGHPABAOOEN = pGVar1;
            pGVar1 = new GameObject[9];
            this.LFEOFJPLOCM = pGVar1;
            pUVar3 = new UIEventTrigger[9];
            this.EMDOKJILLGL = pUVar3;
            pTVar4 = new Transform[9];
            this.MGFFOECPGKJ = pTVar4;
            return;
        }

        public void Set(ChapterStr PGMCCKBHNJN, StageStr KGLIBNHAPHA, StageStr BCEEPLKGJDO)
        {
            int uVar1;
            bool bVar3;
            int iVar4;
            UIManager.eMAIN_UI UVar5;
            TableManager pTVar6;
            List<RewardTableStr> pLVar7;
            string pSVar13;
            UIManager this_01;
            UIGrid pUVar16;
            Transform pTVar17;
            GameObject[] pGVar18;
            UIEventTrigger[] pUVar19;
            int iVar20;
            GameObject pGVar21;
            List<EventDelegate> pLVar23;
            UISprite[] pUVar25;
            UISprite pUVar26;
            List<int> pLVar27;

            pTVar6 = TableManager.Instance;
            pLVar7 = pTVar6.GetRewardTable(KGLIBNHAPHA.mAdditional_reward_1);
            this.KHPHNMJNDJK = pLVar7;
            this.LJGPIBIDCMC.text = PGMCCKBHNJN.mTapNameStr;
            if (((this.KHPHNMJNDJK) == (null)) || KHPHNMJNDJK.Count < 1)
            {
                return;
            }
            var pOVar8 = new List<int>();
            var setTypeList = pOVar8;
            var coreId = 0;
            iVar20 = 0;
            do
            {
                iVar4 = this.KHPHNMJNDJK.Count;
                if ((iVar4) <= (iVar20))
                {
                    pGVar18 = this.GDINECDOCEF;
                    pGVar21 = pGVar18[0];
                    iVar20 = coreId;
                    UtilityClass.SetActiveSafe(pGVar21, (iVar20) == (0x1771));
                    pGVar18 = this.GDINECDOCEF;
                    UtilityClass.SetActiveSafe(pGVar18[1], (coreId) == (0x1772));
                    pGVar18 = this.GDINECDOCEF;
                    UtilityClass.SetActiveSafe(pGVar18[2], (coreId) == (0x1773));
                    pGVar18 = this.GCGBFDIKENE;
                    UtilityClass.SetActiveSafe(pGVar18[0], (coreId) == (0x1771));
                    pGVar18 = this.DBDNEEFLMMG;
                    UtilityClass.SetActiveSafe(pGVar18[0], (coreId) == (0x1772));
                    pGVar18 = this.AGHPABAOOEN;
                    UtilityClass.SetActiveSafe(pGVar18[0], (coreId) == (0x1773));
                    pGVar18 = this.PEMIFMANBPP;
                    iVar20 = coreId;
                    pGVar21 = pGVar18[0];
                    UtilityClass.SetActiveSafe(pGVar21, ((iVar20) != (0x1773)) && (iVar20 > 0x1772));
                    pUVar19 = this.EMDOKJILLGL;
                    pLVar23 = pUVar19[0].onPress;
                    EventDelegate.Set(pLVar23, () =>
                    {
                        bool bVar2;
                        UIManager pUVar3;
                        UI_Popup_Material_Tooltip this_00;
                        TableManager this_01;
                        Transform[] pTVar5;
                        ItemTableStr GStack_90;

                        pUVar3 = UIManager.Instance;
                        this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                        bVar2 = this_00 == null;
                        if (bVar2)
                        {
                            pUVar3 = UIManager.Instance;
                            this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                        }
                        this_01 = TableManager.Instance;
                        GStack_90 = this_01.GetItemInfo(coreId);
                        pTVar5 = this.MGFFOECPGKJ;
                        if ((pTVar5) != (null))
                        {
                            if ((this_00) != (null))
                            {
                                this_00.Set_1(pTVar5[0], GStack_90.mNameStr, GStack_90.mDescriptionStr);
                                return;
                            }
                        }
                    });
                    pUVar19 = this.EMDOKJILLGL;
                    EventDelegate.Set(pUVar19[0].onDragOver, () =>
                    {
                        bool bVar2;
                        UIManager pUVar3;
                        UI_Popup_Material_Tooltip this_00;
                        TableManager this_01;
                        Transform[] pTVar5;
                        ItemTableStr GStack_90;

                        pUVar3 = UIManager.Instance;
                        this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                        bVar2 = this_00 == null;
                        if (bVar2)
                        {
                            pUVar3 = UIManager.Instance;
                            this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                        }
                        this_01 = TableManager.Instance;
                        GStack_90 = this_01.GetItemInfo(coreId);
                        pTVar5 = this.MGFFOECPGKJ;
                        if ((pTVar5) != (null))
                        {
                            if ((this_00) != (null))
                            {
                                this_00.Set_1(pTVar5[0], GStack_90.mNameStr, GStack_90.mDescriptionStr);
                                return;
                            }
                        }
                    });
                    pUVar19 = this.EMDOKJILLGL;
                    pLVar23 = pUVar19[0].onRelease;
                    EventDelegate.Set(pLVar23, () =>
                    {
                        UIManager this_00;

                        this_00 = UIManager.Instance;
                        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                        return;
                    });
                    pUVar19 = this.EMDOKJILLGL;
                    pLVar23 = pUVar19[0].onDragOut;
                    EventDelegate.Set(pLVar23, () =>
                    {
                        UIManager this_00;

                        this_00 = UIManager.Instance;
                        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                        return;
                    });
                    var lVar22 = 0;
                    do
                    {
                        pGVar18 = this.PEMIFMANBPP;
                        var uVar2 = (lVar22) + (1);
                        pGVar21 = pGVar18[(lVar22) + (1)];
                        iVar4 = setTypeList.Count;
                        UtilityClass.SetActiveSafe(pGVar21, (uVar2) <= (iVar4));
                        pGVar18 = this.PEMIFMANBPP;
                        bVar3 = pGVar18[(lVar22) + (1)].activeSelf;
                        if (bVar3)
                        {
                            pGVar18 = this.LFEOFJPLOCM;
                            pGVar21 = pGVar18[(lVar22) + (1)];
                            UtilityClass.SetActiveSafe(pGVar21, true);
                            pUVar25 = this.GMBDMMHBGHI;
                            pUVar26 = pUVar25[(lVar22) + (1)];
                            pLVar27 = setTypeList;
                            pSVar13 = UtilityClass.StrFormat("ui_common_set_icon_{0:00}", pLVar27[lVar22]);
                            pUVar26.spriteName = pSVar13;
                            var selectedIndex = (lVar22) + (1);
                            pUVar19 = this.EMDOKJILLGL;
                            pLVar23 = pUVar19[selectedIndex].onPress;
                            EventDelegate.Set(pLVar23, () =>
                            {
                                bool bVar2;
                                int iVar3;
                                UIManager pUVar4;
                                UI_Popup_Material_Tooltip this_00;
                                TableManager pTVar5;
                                string pSVar7;
                                string pSVar8;
                                List<int> pLVar10;
                                Transform[] pTVar12;
                                int iStack_58;
                                int iStack_54;

                                pUVar4 = UIManager.Instance;
                                this_00 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                                bVar2 = this_00 == null;
                                if (bVar2)
                                {
                                    pUVar4 = UIManager.Instance;
                                    this_00 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                                }
                                pTVar5 = TableManager.Instance;
                                pLVar10 = setTypeList;
                                iVar3 = pLVar10[(selectedIndex) + (-(1))];
                                iStack_54 = (iVar3) + (1);
                                pSVar7 = UtilityClass.StrFormat("rewardinfo_{0}_title", iStack_54);
                                pSVar7 = pTVar5.GetDescription(pSVar7);
                                pTVar5 = TableManager.Instance;
                                pLVar10 = setTypeList;
                                iVar3 = pLVar10[(selectedIndex) + (-(1))];
                                iStack_58 = (iVar3) + (1);
                                pSVar8 = UtilityClass.StrFormat("rewardinfo_{0}_description", iStack_58);
                                pSVar8 = pTVar5.GetDescription(pSVar8);
                                pTVar12 = this.MGFFOECPGKJ;
                                this_00.Set_1(pTVar12[selectedIndex], pSVar7, pSVar8);
                                return;
                            });
                            pUVar19 = this.EMDOKJILLGL;
                            EventDelegate.Set(pUVar19[selectedIndex].onDragOver, () =>
                            {
                                bool bVar2;
                                int iVar3;
                                UIManager pUVar4;
                                UI_Popup_Material_Tooltip this_00;
                                TableManager pTVar5;
                                string pSVar7;
                                string pSVar8;
                                List<int> pLVar10;
                                Transform[] pTVar12;
                                int iStack_58;
                                int iStack_54;

                                pUVar4 = UIManager.Instance;
                                this_00 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                                bVar2 = this_00 == null;
                                if (bVar2)
                                {
                                    pUVar4 = UIManager.Instance;
                                    this_00 = pUVar4.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                                }
                                pTVar5 = TableManager.Instance;
                                pLVar10 = setTypeList;
                                iVar3 = pLVar10[(selectedIndex) + (-(1))];
                                iStack_54 = (iVar3) + (1);
                                pSVar7 = UtilityClass.StrFormat("rewardinfo_{0}_title", iStack_54);
                                pSVar7 = pTVar5.GetDescription(pSVar7);
                                pTVar5 = TableManager.Instance;
                                pLVar10 = setTypeList;
                                iVar3 = pLVar10[(selectedIndex) + (-(1))];
                                iStack_58 = (iVar3) + (1);
                                pSVar8 = UtilityClass.StrFormat("rewardinfo_{0}_description", iStack_58);
                                pSVar8 = pTVar5.GetDescription(pSVar8);
                                pTVar12 = this.MGFFOECPGKJ;
                                this_00.Set_1(pTVar12[selectedIndex], pSVar7, pSVar8);
                                return;
                            });
                            pUVar19 = this.EMDOKJILLGL;
                            pLVar23 = pUVar19[selectedIndex].onRelease;
                            EventDelegate.Set(pLVar23, () =>
                            {
                                UIManager this_00;

                                this_00 = UIManager.Instance;
                                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                                return;
                            });
                            pUVar19 = this.EMDOKJILLGL;
                            pLVar23 = pUVar19[selectedIndex].onDragOut;
                            EventDelegate.Set(pLVar23, () =>
                            {
                                UIManager this_00;

                                this_00 = UIManager.Instance;
                                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                                return;
                            });
                        }
                        else
                        {
                            pGVar18 = this.LFEOFJPLOCM;
                            pGVar21 = pGVar18[(lVar22) + (1)];
                            UtilityClass.SetActiveSafe(pGVar21, false);
                        }
                        lVar22 = (lVar22) + (1);
                    } while ((lVar22) != (4));
                    pTVar6 = TableManager.Instance;
                    pLVar7 = pTVar6.GetRewardTable(BCEEPLKGJDO.mAdditional_reward_1);
                    this.OCJGMIAHKOA = pLVar7;
                    pLVar27 = new();
                    var hardSetTypeList = pLVar27;
                    iVar20 = 0;
                    while (true)
                    {
                        iVar4 = this.OCJGMIAHKOA.Count;
                        if ((iVar4) <= (iVar20))
                        {
                            break;
                        }
                        var auStack_f0 = this.OCJGMIAHKOA[iVar20];
                        if ((auStack_f0.mType) == EGAME_GOODS_TYPE.EQUIPMENT)
                        {
                            pTVar6 = TableManager.Instance;
                            var GStack_88 = this.OCJGMIAHKOA[iVar20];
                            var auStack_f0_00 = pTVar6.GetEquipmentMainTable(GStack_88.mRewardID);
                            var setTypeId = (int)(auStack_f0_00.mSetType) - (1);
                            pLVar27 = hardSetTypeList;
                            bVar3 = pLVar27.Exists((int LGMPNDOONNL) =>
                            {
                                return (setTypeId) == (LGMPNDOONNL);
                            });
                            if (!(bVar3))
                            {
                                hardSetTypeList.Add(setTypeId);
                            }
                        }
                        iVar20 = (iVar20) + (1);
                    }
                    lVar22 = 0;
                    do
                    {
                        pGVar18 = this.FNJLACJMENL;
                        var uVar2 = (lVar22) + (5);
                        pGVar21 = pGVar18[(lVar22) + (5)];
                        iVar4 = hardSetTypeList.Count;
                        UtilityClass.SetActiveSafe(pGVar21, (lVar22) <= (iVar4));
                        iVar4 = hardSetTypeList.Count;
                        if ((lVar22) < (iVar4))
                        {
                            pUVar25 = this.HGHMBKMDKCE;
                            pUVar26 = pUVar25[(lVar22) + (5)];
                            pLVar27 = hardSetTypeList;
                            iVar4 = pLVar27[lVar22];
                            pSVar13 = UtilityClass.StrFormat("equip_30{0:00}1", (iVar4) + (1));
                            pUVar26.spriteName = pSVar13;
                            var selectedIndex = lVar22;
                            pUVar19 = this.EMDOKJILLGL;
                            uVar1 = (selectedIndex) + (5);
                            pLVar23 = pUVar19[uVar1].onPress;
                            EventDelegate.Set(pLVar23, () =>
                            {
                                int uVar1;
                                bool bVar3;
                                int iVar4;
                                UIManager pUVar5;
                                UI_Popup_Material_Tooltip this_00;
                                TableManager pTVar6;
                                string pSVar8;
                                string pSVar9;
                                List<int> pLVar11;
                                Transform[] pTVar13;
                                int iStack_58;
                                int iStack_54;

                                pUVar5 = UIManager.Instance;
                                this_00 = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                                bVar3 = this_00 == null;
                                if (bVar3)
                                {
                                    pUVar5 = UIManager.Instance;
                                    this_00 = pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                                }
                                pTVar6 = TableManager.Instance;
                                pLVar11 = hardSetTypeList;
                                iVar4 = pLVar11[selectedIndex];
                                iStack_54 = (iVar4) + (0x14);
                                pSVar8 = UtilityClass.StrFormat("rewardinfo_{0}_title", iStack_54);
                                pSVar8 = pTVar6.GetDescription(pSVar8);
                                pTVar6 = TableManager.Instance;
                                pLVar11 = hardSetTypeList;
                                iVar4 = pLVar11[selectedIndex];
                                iStack_58 = (iVar4) + (0x14);
                                pSVar9 = UtilityClass.StrFormat("rewardinfo_{0}_description", iStack_58);
                                pSVar9 = pTVar6.GetDescription(pSVar9);
                                pTVar13 = this.MGFFOECPGKJ;
                                uVar1 = (selectedIndex) + (5);
                                this_00.Set_1(pTVar13[uVar1], pSVar8, pSVar9);
                                return;
                            });
                            pUVar19 = this.EMDOKJILLGL;
                            uVar1 = (selectedIndex) + (5);
                            EventDelegate.Set(pUVar19[uVar1].onDragOver, () =>
                            {
                                int uVar1;
                                bool bVar3;
                                int iVar4;
                                UIManager pUVar5;
                                UI_Popup_Material_Tooltip this_00;
                                TableManager pTVar6;
                                string pSVar8;
                                string pSVar9;
                                List<int> pLVar11;
                                Transform[] pTVar13;
                                int iStack_58;
                                int iStack_54;

                                pUVar5 = UIManager.Instance;
                                this_00 = pUVar5.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                                bVar3 = this_00 == null;
                                if (bVar3)
                                {
                                    pUVar5 = UIManager.Instance;
                                    this_00 = pUVar5.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                                }
                                pTVar6 = TableManager.Instance;
                                pLVar11 = hardSetTypeList;
                                iVar4 = pLVar11[selectedIndex];
                                iStack_54 = (iVar4) + (0x14);
                                pSVar8 = UtilityClass.StrFormat("rewardinfo_{0}_title", iStack_54);
                                pSVar8 = pTVar6.GetDescription(pSVar8);
                                pTVar6 = TableManager.Instance;
                                pLVar11 = hardSetTypeList;
                                iVar4 = pLVar11[selectedIndex];
                                iStack_58 = (iVar4) + (0x14);
                                pSVar9 = UtilityClass.StrFormat("rewardinfo_{0}_description", iStack_58);
                                pSVar9 = pTVar6.GetDescription(pSVar9);
                                pTVar13 = this.MGFFOECPGKJ;
                                uVar1 = (selectedIndex) + (5);
                                this_00.Set_1(pTVar13[uVar1], pSVar8, pSVar9);
                                return;
                            });
                            pUVar19 = this.EMDOKJILLGL;
                            uVar1 = (selectedIndex) + (5);
                            pLVar23 = pUVar19[uVar1].onRelease;
                            EventDelegate.Set(pLVar23, () =>
                            {
                                UIManager this_00;

                                this_00 = UIManager.Instance;
                                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                                return;
                            });
                            pUVar19 = this.EMDOKJILLGL;
                            uVar1 = (selectedIndex) + (5);
                            pLVar23 = pUVar19[uVar1].onDragOut;
                            EventDelegate.Set(pLVar23, () =>
                            {
                                UIManager this_00;

                                this_00 = UIManager.Instance;
                                this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                                return;
                            });
                        }
                        else
                        {
                            pGVar18 = this.FNJLACJMENL;
                            pGVar21 = pGVar18[(lVar22) + (5)];
                            UtilityClass.SetActiveSafe(pGVar21, false);
                        }
                        lVar22 = (lVar22) + (1);
                        if ((lVar22) == (4))
                        {
                            this_01 = UIManager.Instance;
                            UVar5 = this_01.GetCurrentMainUiType();
                            if ((UVar5) == (UIManager.eMAIN_UI.UI_Expedition))
                            {
                                iVar20 = 6;
                                do
                                {
                                    pTVar17 = this.JJMOAMBLDHO;
                                    pSVar13 = UtilityClass.StrFormat("Reward/Item_Slot{0:00}", iVar20);
                                    pTVar17 = pTVar17.Find(pSVar13);
                                    pGVar21 = pTVar17.gameObject;
                                    UtilityClass.SetActiveSafe(pGVar21, false);
                                    iVar20 = (iVar20) + (1);
                                } while ((iVar20) != (10));
                            }
                            else
                            {
                                pTVar6 = TableManager.Instance;
                                bVar3 = pTVar6.IsBlockedFunctionControl("DungeonEquipHardHide");
                                if (bVar3)
                                {
                                    iVar20 = 6;
                                    do
                                    {
                                        pTVar17 = this.JJMOAMBLDHO;
                                        pSVar13 = UtilityClass.StrFormat("Reward/Item_Slot{0:00}", iVar20);
                                        pTVar17 = pTVar17.Find(pSVar13);
                                        pGVar21 = pTVar17.gameObject;
                                        UtilityClass.SetActiveSafe(pGVar21, false);
                                        iVar20 = (iVar20) + (1);
                                    } while ((iVar20) != (10));
                                }
                            }
                            pUVar16 = this.KNLGJKILICE;
                            if ((pUVar16) != (null))
                            {
                                pUVar16.Reposition();
                                return;
                            }
                        }
                    } while (true);
                }
                var auStack_f0_01 = this.KHPHNMJNDJK[iVar20];
                if (auStack_f0_01.mType == EGAME_GOODS_TYPE.EQUIPMENT)
                {
                    pTVar6 = TableManager.Instance;
                    var GStack_88 = this.KHPHNMJNDJK[iVar20];
                    var auStack_f0_02 = pTVar6.GetEquipmentMainTable(GStack_88.mRewardID);
                    var setTypeId = (int)(auStack_f0_02.mSetType) - (1);
                    pOVar8 = setTypeList;
                    bVar3 = pOVar8.Exists((int LGMPNDOONNL) =>
                    {
                        return (setTypeId) == (LGMPNDOONNL);
                    });
                    if (!(bVar3))
                    {
                        setTypeList.Add(setTypeId);
                    }
                }
                else
                {
                    auStack_f0_01 = this.KHPHNMJNDJK[iVar20];
                    if ((auStack_f0_01.mType) == EGAME_GOODS_TYPE.ITEM)
                    {
                        auStack_f0_01 = this.KHPHNMJNDJK[iVar20];
                        if ((auStack_f0_01.mRewardID) != (0x1771))
                        {
                            auStack_f0_01 = this.KHPHNMJNDJK[iVar20];
                            if ((auStack_f0_01.mRewardID) != (0x1773))
                            {
                                auStack_f0_01 = this.KHPHNMJNDJK[iVar20];
                                if ((auStack_f0_01.mRewardID) != (0x1772))
                                {
                                    iVar20 = (iVar20) + (1);
                                    continue;
                                }
                            }
                        }
                        auStack_f0_01 = this.KHPHNMJNDJK[iVar20];
                        coreId = auStack_f0_01.mRewardID;
                    }
                }
                iVar20 = (iVar20) + (1);
            } while (true);
        }
    }

    public override void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UIButton pUVar3;
        TableManager pTVar4;
        ChapterStr[] pGVar5;
        List<StageStr> this_01;
        Slot this_02;
        UILabel this_03;
        string pSVar7;
        List<EventDelegate> GKMEFHBPPKM;
        UIGrid pUVar8;
        ChapterStr pGVar9;
        GameObject pUVar10;
        int uVar11;
        Vector3 value;

        base.Awake();
        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pTVar1 = pTVar1.Find("Group_List_Info/Slot");
        pGVar2 = pTVar1.gameObject;
        this.LLJPLIMGGHF = pGVar2;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid");
        this.BHLKLDPIONH = pTVar1;
        var pUVar3_00 = pTVar1.GetComponent<UIGrid>();
        this.KNLGJKILICE = pUVar3_00;
        pTVar1 = this.JJMOAMBLDHO.Find("Btn_Exit");
        pUVar3 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar3.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickBack);
        pTVar4 = TableManager.Instance;
        pGVar5 = pTVar4.GetChapters(ChapterType.Equipment);
        uVar11 = 0;
        while (true)
        {
            if ((pGVar5.Length) <= (uVar11))
            {
                pUVar8 = this.KNLGJKILICE;
                pUVar8.Reposition();
                pTVar1 = this.JJMOAMBLDHO.Find("Label_Title");
                this_03 = pTVar1.GetComponent<UILabel>();
                pTVar4 = TableManager.Instance;
                pSVar7 = pTVar4.GetDescription("cronous_tower_txt_06");
                this_03.text = pSVar7;
                return;
            }
            pTVar4 = TableManager.Instance;
            pGVar9 = pGVar5[uVar11];
            var GStack_368 = pTVar4.GetStage(pGVar9.mID, StageIndex.Stage1);
            var auStack_178 = GStack_368;
            pTVar4 = TableManager.Instance;
            this_01 = pTVar4.GetStageList(pGVar9.mID);
            GStack_368 = this_01.Find((StageStr LGMPNDOONNL) =>
            {
                return (LGMPNDOONNL.mTicket_type) != EGAME_GOODS_TYPE.PVE_TICKET;
            });
            var auStack_270 = GStack_368;
            pUVar10 = this.LLJPLIMGGHF;
            pUVar10 = Instantiate<GameObject>(pUVar10);
            this_02 = pUVar10.AddComponent<Slot>();
            var uStack_74 = uVar11;
            pSVar7 = UtilityClass.StrFormat("item_{0}", uStack_74);
            this_02.name = pSVar7;
            pGVar2 = this_02.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            pTVar1 = this_02.transform;
            if ((pTVar1) == (null))
            {
                break;
            }
            pTVar1.parent = this.BHLKLDPIONH;
            pTVar1 = this_02.transform;
            value = Vector3.one;
            pTVar1.localScale = value;
            var auStack_3f0 = pGVar9;
            var auStack_4e8 = auStack_178;
            var auStack_5e0 = auStack_270;
            var GStack_668 = auStack_3f0;
            var GStack_760 = auStack_4e8;
            var GStack_858 = auStack_5e0;
            this_02.Set(GStack_668, GStack_760, GStack_858);
            uVar11 = (uVar11) + (1);
        }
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
        UPTutorialManager this_00;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Dungeon_Equip_RewardPopup);
        this_00 = UPTutorialManager.Instance;
        this_00.CheckToInput(Tutorial.Enum.InputType.Click);
        return;
    }
}