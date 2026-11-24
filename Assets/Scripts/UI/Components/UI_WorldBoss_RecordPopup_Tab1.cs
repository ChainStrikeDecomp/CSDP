using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UI_WorldBoss_RecordPopup;

public class UI_WorldBoss_RecordPopup_Tab1 : MonoBehaviour
{
    private UI_WorldBoss_RecordPopup MOOJKBHHAIH;
    private List<UI_WorldBoss_RecordPopup_Tab_Slot> IGBLIAPOKPH;
    private List<Transform> ENHBNCOJOCA;
    private Slot EGACLIHAPHO;
    private UIToggle[] PFENGCLAGCC;
    private UILabel IJBOHNPBJHO;
    private GameObject JMBGHLBGIAF;
    private bool MKAPDAMKIGP;
    private UI_WorldBoss_RecordPopup.Current_Season FNEDCPPCJAL;

    public class Slot : MonoBehaviour
    {
        private UISprite MGHIAHPGFPB;
        private UILabel PCEANLHIDFD;
        private UISprite BCOELJHJLHC;
        private UILabel KHFLALBJNGK;
        private UILabel JDPIFFCIGMI;
        private UILabel MGAMMOBCNBC;

        public void Awake()
        {
            Transform pTVar1;
            Transform this_00;
            UISprite pUVar2;

            pTVar1 = this.transform;
            this_00 = pTVar1.Find("Ranking/Icon_Num");
            pUVar2 = this_00.GetComponent<UISprite>();
            this.MGHIAHPGFPB = pUVar2;
            pTVar1 = pTVar1.Find("Ranking/Label_Num");
            var param_1 = pTVar1;

            UILabel pUVar1;
            Transform pTVar2;
            UISprite pUVar3;
            TableManager this_01;
            string LNENGBAHBKI;
            Transform unaff_x20 = this_00;

            pUVar1 = param_1.GetComponent<UILabel>();
            this.PCEANLHIDFD = pUVar1;
            pTVar2 = this.transform.Find("League_Grade/Icon_Rank");
            pUVar3 = pTVar2.GetComponent<UISprite>();
            this.BCOELJHJLHC = pUVar3;
            pTVar2 = this.transform.Find("League_Grade/Label_Class");
            pUVar1 = pTVar2.GetComponent<UILabel>();
            this.KHFLALBJNGK = pUVar1;
            pTVar2 = this.transform.Find("Label_Score");
            pUVar1 = pTVar2.GetComponent<UILabel>();
            this.JDPIFFCIGMI = pUVar1;
            pTVar2 = this.transform.Find("Label_Num");
            pUVar1 = pTVar2.GetComponent<UILabel>();
            this.MGAMMOBCNBC = pUVar1;
            pTVar2 = this.transform.Find("Line/Label_Title");
            pUVar1 = pTVar2.GetComponent<UILabel>();
            this_01 = TableManager.Instance;
            LNENGBAHBKI = this_01.GetDescription("worldboss018");
            pUVar1.text = LNENGBAHBKI;

            return;
        }

        public void SetData(Current_Season HHHAAPFAKPI)
        {
            Current_Season UStack_80;
            Current_Season UStack_60;
            Current_Season UStack_40;

            UStack_40 = HHHAAPFAKPI;
            this.SetRank(UStack_40);
            UStack_60 = HHHAAPFAKPI;
            this.SetGrade(UStack_60);
            UStack_80 = HHHAAPFAKPI;
            this.SetInfo(UStack_80);
            return;
        }

        public void SetGrade(Current_Season HHHAAPFAKPI)
        {
            int iVar1;
            UILabel EPJCBLKHBGN;
            UISprite AFGHGGHIJIN;

            AFGHGGHIJIN = this.BCOELJHJLHC;
            EPJCBLKHBGN = this.KHFLALBJNGK;
            iVar1 = HHHAAPFAKPI.best_damage;
            UIUtilityClass.SetWorldBossGrade_Boss(AFGHGGHIJIN, EPJCBLKHBGN, iVar1);
            return;
        }

        public void SetInfo(Current_Season HHHAAPFAKPI)
        {
            string pSVar1;
            TableManager this_00;
            GameObject this_01;
            UILabel pUVar2;
            int iStack_34;

            pUVar2 = this.MGAMMOBCNBC;
            pSVar1 = Inlined.FUN_024e6208(HHHAAPFAKPI.best_damage, "N0");
            pUVar2.text = pSVar1;
            pUVar2 = this.JDPIFFCIGMI;
            this_00 = TableManager.Instance;
            pSVar1 = this_00.GetDescription("guild_default_51");
            iStack_34 = HHHAAPFAKPI.season;
            pSVar1 = UtilityClass.StrFormat(pSVar1, iStack_34);
            pUVar2.text = pSVar1;
            this_01 = this.JDPIFFCIGMI.gameObject;
            this_01.SetActive((HHHAAPFAKPI.season) != (0));
            return;
        }

        public void SetRank(Current_Season HHHAAPFAKPI)
        {
            GameObject pGVar1;
            string LNENGBAHBKI;
            string ppSVar2;
            UISprite this_00;
            UILabel pUVar3;

            pGVar1 = this.MGHIAHPGFPB.gameObject;
            pGVar1.SetActive(false);
            pGVar1 = this.PCEANLHIDFD.gameObject;
            pGVar1.SetActive(false);
            switch (HHHAAPFAKPI.rank)
            {
                case 0:
                    pUVar3 = this.PCEANLHIDFD;
                    LNENGBAHBKI = "-";
                    pUVar3.text = LNENGBAHBKI;
                    pUVar3 = this.PCEANLHIDFD;
                    pGVar1 = pUVar3.gameObject;
                    pGVar1.SetActive(true);
                    return;
                case 1:
                    this_00 = this.MGHIAHPGFPB;
                    ppSVar2 = "ui_guild_rank_icon01";
                    break;
                case 2:
                    this_00 = this.MGHIAHPGFPB;
                    ppSVar2 = "ui_guild_rank_icon02";
                    break;
                case 3:
                    this_00 = this.MGHIAHPGFPB;
                    ppSVar2 = "ui_guild_rank_icon03";
                    break;
                default:
                    pUVar3 = this.PCEANLHIDFD;
                    LNENGBAHBKI = Inlined.FUN_024e6208(HHHAAPFAKPI.rank, "N0");
                    pUVar3.text = LNENGBAHBKI;
                    pUVar3 = this.PCEANLHIDFD;
                    pGVar1 = pUVar3.gameObject;
                    pGVar1.SetActive(true);
                    return;
            }
            this_00.spriteName = ppSVar2;
            pGVar1 = this.MGHIAHPGFPB.gameObject;
            pGVar1.SetActive(true);
            return;
        }
    }

    public void Init(UI_WorldBoss_RecordPopup LKBLDNIFNCF)
    {
        List<Transform> pLVar1;
        List<UI_WorldBoss_RecordPopup_Tab_Slot> pLVar2;
        Transform pTVar3;
        GameObject pGVar4;
        Slot this_00;
        UILabel this_01;
        TableManager this_02;
        string LNENGBAHBKI;

        this.MOOJKBHHAIH = LKBLDNIFNCF;
        pLVar1 = this.InitPoss();
        this.ENHBNCOJOCA = pLVar1;
        pLVar2 = this.InitSlots(null);
        this.IGBLIAPOKPH = pLVar2;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Group_Top_Info/Bar00");
        pGVar4 = pTVar3.gameObject;
        this_00 = pGVar4.AddComponent<Slot>();
        this.EGACLIHAPHO = this_00;
        pGVar4 = this_00.gameObject;
        pGVar4.SetActive(false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Label_Default");
        this_01 = pTVar3.GetComponent<UILabel>();
        this.IJBOHNPBJHO = this_01;
        this_02 = TableManager.Instance;
        LNENGBAHBKI = this_02.GetDescription("worldboss039");
        this_01.text = LNENGBAHBKI;
        pGVar4 = this.IJBOHNPBJHO.gameObject;
        pGVar4.SetActive(true);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Character_Record");
        pGVar4 = pTVar3.gameObject;
        this.JMBGHLBGIAF = pGVar4;
        pGVar4.SetActive(false);
        this.InitTabs();
        this.InitDropList();
        return;
    }

    public UI_WorldBoss_RecordPopup_Tab1()
    {
        List<UI_WorldBoss_RecordPopup_Tab_Slot> this_00;
        UIToggle[] pUVar1;

        this_00 = new();
        this.IGBLIAPOKPH = this_00;
        var this_01 = new List<Transform>();
        this.ENHBNCOJOCA = this_01;
        pUVar1 = new UIToggle[3];
        this.PFENGCLAGCC = pUVar1;
        return;
    }

    public void InitDropList()
    {
        TableManager pTVar1;
        ChapterStr[] pGVar2;
        List<StageStr> this_01;
        Transform pTVar5;
        GameObject this_02;
        UI_Sort this_03;
        UI_Sort.MenuData[] EEMFCPFOACA;
        int uVar7;

        pTVar1 = TableManager.Instance;
        pGVar2 = pTVar1.GetChapters(ChapterType.World_Boss);
        var stages = new StageStr[pGVar2.Length];
        if ((0) < (pGVar2.Length))
        {
            uVar7 = 0;
            while (true)
            {
                pTVar1 = TableManager.Instance;
                this_01 = pTVar1.GetStageList(pGVar2[uVar7].mID);
                var auStack_158_00 = this_01[0];
                var auStack_250 = auStack_158_00;
                stages[uVar7] = auStack_250;
                uVar7 = (uVar7) + (1);
                if ((pGVar2.Length) <= (uVar7))
                {
                    break;
                }
            }
        }
        pTVar5 = this.transform;
        pTVar5 = pTVar5.Find("Group_Top_Info/Btn_DropList");
        this_02 = pTVar5.gameObject;
        this_03 = this_02.AddComponent<UI_Sort>();
        EEMFCPFOACA = new UI_Sort.MenuData[3];
        UI_Sort.MenuData auStack_158 = new();
        Inlined.FUN_01db5c10(ref auStack_158, stages[0].mStage_NameStr, () =>
        {
            StageStr[] pGVar2;
            pGVar2 = stages;
            this.SetState(pGVar2[0].mID);
            return;
        });
        EEMFCPFOACA[0] = auStack_158;
        auStack_158 = new();
        Inlined.FUN_01db5c10(ref auStack_158, stages[1].mStage_NameStr, () =>
        {
            StageStr[] pGVar2;
            pGVar2 = stages;
            this.SetState(pGVar2[1].mID);
            return;
        });
        EEMFCPFOACA[1] = auStack_158;
        auStack_158 = new();
        Inlined.FUN_01db5c10(ref auStack_158, stages[2].mStage_NameStr, () =>
        {
            StageStr[] pGVar2;
            pGVar2 = stages;
            this.SetState(pGVar2[2].mID);
            return;
        });
        EEMFCPFOACA[2] = auStack_158;
        if ((this_03) != (null))
        {
            this_03.Init(EEMFCPFOACA);
            this_03.SetState(0);
            return;
        }
    }

    public List<Transform> InitPoss()
    {
        List<Transform> this_00;
        Transform pTVar1;
        string n;
        Transform item;
        int iVar2;
        int iStack_54;

        this_00 = new();
        iVar2 = 1;
        while (true)
        {
            pTVar1 = this.transform;
            iStack_54 = iVar2;
            n = UtilityClass.StrFormat("Character_Record/Defence_List/Pos{0}", iStack_54);
            pTVar1 = pTVar1.Find(n);
            item = pTVar1.transform;
            if ((this_00) == (null))
            {
                break;
            }
            this_00.Add(item);
            iVar2 = (iVar2) + (1);
            if ((iVar2) == (6))
            {
                return this_00;
            }
        }
        return this_00;
    }

    public List<UI_WorldBoss_RecordPopup_Tab_Slot> InitSlots(List<Transform> CCBLCKAHBBO)
    {
        List<UI_WorldBoss_RecordPopup_Tab_Slot> this_00;
        Transform pTVar1;
        string n;
        GameObject this_01;
        UI_WorldBoss_RecordPopup_Tab_Slot item;
        int iVar2;
        int iStack_64;

        this_00 = new();
        iVar2 = 1;
        while (true)
        {
            pTVar1 = this.transform;
            iStack_64 = iVar2;
            n = UtilityClass.StrFormat("Character_Record/Defence_List/List0{0}", iStack_64);
            pTVar1 = pTVar1.Find(n);
            this_01 = pTVar1.gameObject;
            if ((this_01) == (null))
            {
                break;
            }
            item = this_01.AddComponent<UI_WorldBoss_RecordPopup_Tab_Slot>();
            this_00.Add(item);
            iVar2 = (iVar2) + (1);
            if ((iVar2) == (6))
            {
                return this_00;
            }
        }
        return this_00;
    }

    public void InitTabs()
    {
        Transform pTVar1;
        UIToggle pUVar2;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        List<EventDelegate> pLVar9;
        UIToggle[] pUVar10;

        pUVar10 = this.PFENGCLAGCC;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Character_Record/Defence_Sub_Menu/Toggle_Get_Damage");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        pUVar10[0] = pUVar2;
        pUVar10 = this.PFENGCLAGCC;
        pTVar1 = pUVar10[0].transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("worldboss019");
        pUVar4.text = pSVar6;
        pUVar10 = this.PFENGCLAGCC;
        pTVar1 = pUVar10[0].transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("worldboss019");
        pUVar4.text = pSVar6;
        pUVar10 = this.PFENGCLAGCC;
        pLVar9 = pUVar10[0].onChange;
        EventDelegate.Set(pLVar9, () =>
        {
            bool bVar1;
            UIToggle[] pUVar3;

            pUVar3 = this.PFENGCLAGCC;
            bVar1 = pUVar3[0].value;
            if (bVar1)
            {
                this.SortSlot();
                return;
            }
            return;
        });
        pUVar10 = this.PFENGCLAGCC;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Character_Record/Defence_Sub_Menu/Toggle_Defence_Damage");
        pUVar2 = pTVar1.GetComponent<UIToggle>();
        pUVar10[1] = pUVar2;
        pUVar10 = this.PFENGCLAGCC;
        pTVar1 = pUVar10[1].transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("worldboss020");
        pUVar4.text = pSVar6;
        pUVar10 = this.PFENGCLAGCC;
        pTVar1 = pUVar10[1].transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        if ((pTVar5) != (null))
        {
            pSVar6 = pTVar5.GetDescription("worldboss020");
            pUVar4.text = pSVar6;
            pUVar10 = this.PFENGCLAGCC;
            pLVar9 = pUVar10[1].onChange;
            EventDelegate.Set(pLVar9, () =>
            {
                bool bVar1;
                UIToggle[] pUVar3;

                pUVar3 = this.PFENGCLAGCC;
                bVar1 = pUVar3[1].value;
                if (bVar1)
                {
                    this.SortSlot();
                    return;
                }
                return;
            });
            pUVar10 = this.PFENGCLAGCC;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Character_Record/Defence_Sub_Menu/Toggle_Heal");
            pUVar2 = pTVar1.GetComponent<UIToggle>();
            pUVar10[2] = pUVar2;
            pUVar10 = this.PFENGCLAGCC;
            pTVar1 = pUVar10[2].transform;
            pTVar1 = pTVar1.Find("Background/Label");
            pUVar4 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("worldboss021");
            if ((pUVar4) != (null))
            {
                pUVar4.text = pSVar6;
                pUVar10 = this.PFENGCLAGCC;
                pTVar1 = pUVar10[2].transform;
                pTVar1 = pTVar1.Find("Checkmark/Label");
                pUVar4 = pTVar1.GetComponent<UILabel>();
                pTVar5 = TableManager.Instance;
                pSVar6 = pTVar5.GetDescription("worldboss021");
                pUVar4.text = pSVar6;
                pUVar10 = this.PFENGCLAGCC;
                if ((pUVar10) != (null))
                {
                    if ((pUVar10[2]) != (null))
                    {
                        pLVar9 = pUVar10[2].onChange;
                        EventDelegate.Set(pLVar9, () =>
                        {
                            bool bVar1;
                            UIToggle[] pUVar3;

                            pUVar3 = this.PFENGCLAGCC;
                            bVar1 = pUVar3[2].value;
                            if (bVar1)
                            {
                                this.SortSlot();
                                return;
                            }
                            return;
                        });
                        return;
                    }
                }
            }
        }
    }

    public void SetState(int AHPCPBNADJJ)
    {
        UI_WorldBoss_RecordPopup this_01;

        this_01 = this.MOOJKBHHAIH;
        this_01.GetData_Cur(AHPCPBNADJJ, (Current_Season HHHAAPFAKPI) =>
        {
            int iVar1;
            int iVar3;
            int iVar4;
            int iVar5;
            int iVar6;
            int uVar9;
            GameObject pGVar14;
            List<EventDelegate> GKMEFHBPPKM;
            UIToggle[] pUVar16;

            iVar3 = HHHAAPFAKPI.best_damage;
            iVar4 = HHHAAPFAKPI.rank;
            iVar5 = HHHAAPFAKPI.season;
            iVar6 = HHHAAPFAKPI.boss_id;
            iVar1 = HHHAAPFAKPI.delta_rank;
            this.FNEDCPPCJAL.char_list = HHHAAPFAKPI.char_list;
            this.FNEDCPPCJAL.delta_rank = iVar1;
            this.FNEDCPPCJAL.best_damage = iVar3;
            this.FNEDCPPCJAL.rank = iVar4;
            this.FNEDCPPCJAL.season = iVar5;
            this.FNEDCPPCJAL.boss_id = iVar6;
            var uVar12 = HHHAAPFAKPI.Equals(new Current_Season());
            pGVar14 = this.EGACLIHAPHO.gameObject;
            if (!uVar12)
            {
                pGVar14.SetActive(true);
                this.JMBGHLBGIAF.SetActive(true);
                pGVar14 = this.IJBOHNPBJHO.gameObject;
                pGVar14.SetActive(false);
                var pIStack_70 = HHHAAPFAKPI;
                this.EGACLIHAPHO.SetData(pIStack_70);
                this.SetSlot();
                if ((this.MKAPDAMKIGP) != (false))
                {
                    pUVar16 = this.PFENGCLAGCC;
                    uVar9 = this.GetTabIndex();
                    GKMEFHBPPKM = pUVar16[uVar9].onChange;
                    EventDelegate.Execute(GKMEFHBPPKM);
                }
            }
            else
            {
                pGVar14.SetActive(false);
                this.JMBGHLBGIAF.SetActive(false);
                pGVar14 = this.IJBOHNPBJHO.gameObject;
                pGVar14.SetActive(true);
            }
            return;
        });
        return;
    }

    public void SortSlot()
    {
        bool bVar1;
        int iVar2;
        List<UI_WorldBoss_RecordPopup_Tab_Slot> this_00;
        UI_WorldBoss_RecordPopup_Tab_Slot pUVar8;
        int iVar11;
        int index;
        UIToggle[] pUVar12;

        this_00 = new();
        iVar11 = 0;
        while (true)
        {
            iVar2 = this.IGBLIAPOKPH.Count;
            if ((iVar2) <= (iVar11))
            {
                break;
            }
            var pDVar9 = this.IGBLIAPOKPH[iVar11];
            var pSStack_80 = pDVar9._JBFPHIKECIF_k__BackingField;
            var uVar5 = pSStack_80.Equals(new UI_WorldBoss_RecordPopup.Char());
            if (!uVar5)
            {
                pDVar9 = this.IGBLIAPOKPH[iVar11];
                this_00.Add(pDVar9);
            }
            iVar11 = (iVar11) + (1);
        }
        this_00.Sort((UI_WorldBoss_RecordPopup_Tab_Slot LHFMFAOOPCM, UI_WorldBoss_RecordPopup_Tab_Slot NIDCLJJAJMN) =>
        {
            bool bVar1;
            int iVar2;
            int piVar4;
            UIToggle[] pUVar6;
            int puVar5;

            pUVar6 = this.PFENGCLAGCC;
            bVar1 = pUVar6[0].value;
            if (bVar1)
            {
                puVar5 = LHFMFAOOPCM._JBFPHIKECIF_k__BackingField.to_damage;
                piVar4 = NIDCLJJAJMN._JBFPHIKECIF_k__BackingField.to_damage;
            }
            else
            {
                pUVar6 = this.PFENGCLAGCC;
                bVar1 = pUVar6[1].value;
                if (bVar1)
                {
                    puVar5 = LHFMFAOOPCM._JBFPHIKECIF_k__BackingField.assist;
                    piVar4 = NIDCLJJAJMN._JBFPHIKECIF_k__BackingField.assist;
                }
                else
                {
                    pUVar6 = this.PFENGCLAGCC;
                    bVar1 = pUVar6[2].value;
                    if (!(bVar1))
                    {
                        return 0;
                    }
                    puVar5 = LHFMFAOOPCM._JBFPHIKECIF_k__BackingField.heal;
                    piVar4 = NIDCLJJAJMN._JBFPHIKECIF_k__BackingField.heal;
                }
            }
            iVar2 = Inlined.FUN_024e6118(puVar5, piVar4);
            return -(iVar2);
        });
        this.GetTabIndex();
        index = 0;
        do
        {
            iVar2 = this.IGBLIAPOKPH.Count;
            if ((iVar2) <= (index))
            {
                iVar11 = 0;
                while (true)
                {
                    iVar2 = this_00.Count;
                    if ((iVar2) <= (iVar11))
                    {
                        this.MKAPDAMKIGP = true;
                        return;
                    }
                    pUVar8 = this_00[iVar11];
                    if ((this.ENHBNCOJOCA) == (null))
                    {
                        break;
                    }
                    var pDVar9 = this.ENHBNCOJOCA[iVar11];
                    pUVar8.MovePos(pDVar9, (this.MKAPDAMKIGP) == (false));
                    iVar11 = (iVar11) + (1);
                }
            }
            pUVar8 = this.IGBLIAPOKPH[index];
            iVar2 = this.GetTabIndex();
            pUVar8.SetBackground(iVar2);
            pUVar12 = this.PFENGCLAGCC;
            bVar1 = pUVar12[0].value;
            if (bVar1)
            {
                var pDVar9 = this.IGBLIAPOKPH[index];
                iVar11 = pDVar9._JBFPHIKECIF_k__BackingField.to_damage;
                pDVar9 = this_00[0];
                if ((iVar11) != (pDVar9._JBFPHIKECIF_k__BackingField.to_damage))
                {
                    pUVar12 = this.PFENGCLAGCC;
                    bVar1 = pUVar12[1].value;
                    if (bVar1)
                    {
                        pDVar9 = this.IGBLIAPOKPH[index];
                        iVar11 = pDVar9._JBFPHIKECIF_k__BackingField.assist;
                        pDVar9 = this_00[0];
                        if ((iVar11) == (pDVar9._JBFPHIKECIF_k__BackingField.assist))
                        {
                            pUVar8 = this.IGBLIAPOKPH[index];
                            iVar2 = this.GetTabIndex();
                            bVar1 = true;
                            pUVar8.SetNo1(iVar2, bVar1);
                            index = (index) + (1);
                            continue;
                        }
                    }
                    pUVar12 = this.PFENGCLAGCC;
                    bVar1 = pUVar12[2].value;
                    if (bVar1)
                    {
                        pDVar9 = this.IGBLIAPOKPH[index];
                        iVar11 = pDVar9._JBFPHIKECIF_k__BackingField.heal;
                        pDVar9 = this_00[0];
                        if ((iVar11) == (pDVar9._JBFPHIKECIF_k__BackingField.heal))
                        {
                            pUVar8 = this.IGBLIAPOKPH[index];
                            iVar2 = this.GetTabIndex();
                            bVar1 = true;
                            pUVar8.SetNo1(iVar2, bVar1);
                            index = (index) + (1);
                            continue;
                        }
                    }
                    pUVar8 = this.IGBLIAPOKPH[index];
                    iVar2 = this.GetTabIndex();
                    bVar1 = false;
                }
                else
                {
                    pUVar8 = this.IGBLIAPOKPH[index];
                    iVar2 = this.GetTabIndex();
                    bVar1 = true;
                }
            }
            else
            {
                pUVar12 = this.PFENGCLAGCC;
                bVar1 = pUVar12[1].value;
                if (bVar1)
                {
                    var pDVar9 = this.IGBLIAPOKPH[index];
                    iVar11 = pDVar9._JBFPHIKECIF_k__BackingField.assist;
                    pDVar9 = this_00[0];
                    if ((iVar11) == (pDVar9._JBFPHIKECIF_k__BackingField.assist))
                    {
                        pUVar8 = this.IGBLIAPOKPH[index];
                        iVar2 = this.GetTabIndex();
                        bVar1 = true;
                        pUVar8.SetNo1(iVar2, bVar1);
                        index = (index) + (1);
                        continue;
                    }
                }
                pUVar12 = this.PFENGCLAGCC;
                bVar1 = pUVar12[2].value;
                if (bVar1)
                {
                    var pDVar9 = this.IGBLIAPOKPH[index];
                    iVar11 = pDVar9._JBFPHIKECIF_k__BackingField.heal;
                    pDVar9 = this_00[0];
                    if ((iVar11) == (pDVar9._JBFPHIKECIF_k__BackingField.heal))
                    {
                        pUVar8 = this.IGBLIAPOKPH[index];
                        iVar2 = this.GetTabIndex();
                        bVar1 = true;
                        pUVar8.SetNo1(iVar2, bVar1);
                        index = (index) + (1);
                        continue;
                    }
                }
                pUVar8 = this.IGBLIAPOKPH[index];
                iVar2 = this.GetTabIndex();
                bVar1 = false;
            }
            pUVar8.SetNo1(iVar2, bVar1);
            index = (index) + (1);
        } while (true);
    }

    public int GetTabIndex()
    {
        bool bVar1;
        int uVar3;
        UIToggle[] pUVar4;

        uVar3 = 0;
        while (true)
        {
            if ((this.PFENGCLAGCC.Length) <= (uVar3))
            {
                return 0;
            }
            pUVar4 = this.PFENGCLAGCC;
            if ((pUVar4.Length) <= (uVar3))
            {
                break;
            }
            bVar1 = pUVar4[uVar3].value;
            if (bVar1)
            {
                return uVar3;
            }
            uVar3 = (uVar3) + (1);
        }
        return uVar3;
    }

    public void SetSlot()
    {
        int iVar1;
        GameObject pGVar3;
        UI_WorldBoss_RecordPopup_Tab_Slot pUVar4;
        int iVar6;

        iVar6 = 0;
        while (true)
        {
            iVar1 = this.IGBLIAPOKPH.Count;
            if ((iVar1) <= (iVar6))
            {
                break;
            }
            var pDVar2 = this.IGBLIAPOKPH[iVar6];
            pGVar3 = pDVar2.gameObject;
            pGVar3.SetActive(false);
            pUVar4 = this.IGBLIAPOKPH[iVar6];
            pUVar4.SetData(new());
            iVar6 = (iVar6) + (1);
        }
        var pLVar7 = this.FNEDCPPCJAL.char_list;
        if ((pLVar7) != (null))
        {
            iVar6 = 0;
            while (true)
            {
                iVar1 = pLVar7.Count;
                if ((iVar1) <= (iVar6))
                {
                    break;
                }
                var pDVar2 = this.IGBLIAPOKPH[iVar6];
                pGVar3 = pDVar2.gameObject;
                pGVar3.SetActive(true);
                pUVar4 = this.IGBLIAPOKPH[iVar6];
                pLVar7 = this.FNEDCPPCJAL.char_list;
                var UStack_68 = pLVar7[iVar6];
                var UStack_a0 = UStack_68;
                pUVar4.SetData(UStack_a0);
                pLVar7 = this.FNEDCPPCJAL.char_list;
                iVar6 = (iVar6) + (1);
            }
        }
        return;
    }
}