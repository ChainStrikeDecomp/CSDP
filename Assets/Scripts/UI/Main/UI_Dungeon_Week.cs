using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UI_TopInfo;

public class UI_Dungeon_Week : BaseMainUI
{
    private Transform JJMOAMBLDHO;
    private UIButton[] FCIMOFOGEMI;
    private EnterCount_Week KEJHEEBNHIM;
    private List<Slot> ADDKAAINAKP;
    private UIPlayTween IKHDIKFPGGC;
    private bool HEIHHOAJNHK;
    private bool IIFPKPHGCJE;
    public static readonly int WEEKDAY;
    private bool KEKECOABPHG;
    private GameDefine.ChapterStr DLOCLEDHCED;
    private GameDefine.DungeonLimitTalbeStr MCMGJNIGGKO;
    private List<GameDefine.StageStr> JDDKHGAKNBH;
    private GameDefine.SeasonalScheduleTable FKEGIJJCGEK;
    private DateTime BBKINDDKFEF;
    private GameObject NELPNOHAGDB;
    private GameDefine.DayDungeonMissionObj BJFKMCEIOKK;

    public enum Type
    {
        EASY = 0,
        NORMAL = 1,
        HARD = 2,
        VERY_HARD = 3
    }

    public class EnterCount_Week : EnterCount
    {
        public override void Awake()
        {
            Transform pTVar1;
            GameObject pGVar2;
            Transform pTVar3;
            UILabel pUVar4;
            UIButton pUVar5;
            UIButtonScale pUVar6;
            TableManager this_00;
            string LNENGBAHBKI;

            pTVar1 = this.transform;
            pGVar2 = this.gameObject;
            this.mGo = pGVar2;
            pTVar3 = pTVar1.Find("UI_Dungeon_Week_Enter_Count_Label_Enter");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            this.mLbEnter = pUVar4;
            pTVar3 = pTVar1.Find("UI_Dungeon_Week_Enter_Count_Label_Num");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            this.mLbNum = pUVar4;
            pTVar3 = pTVar1.Find("UI_Dungeon_Week_Enter_Count_Btn_Add");
            pUVar5 = pTVar3.GetComponent<UIButton>();
            this.mBtAdd = pUVar5;
            pTVar1 = pTVar1.Find("UI_Dungeon_Week_Enter_Count_Btn_Add/Dim");
            pGVar2 = pTVar1.gameObject;
            this.mGoDim = pGVar2;
            pUVar6 = this.mBtAdd.GetComponent<UIButtonScale>();
            this.mButtonScale = pUVar6;
            pUVar4 = this.mLbEnter;
            this_00 = TableManager.Instance;
            LNENGBAHBKI = this_00.GetDescription("awaken_dungeon_txt_04");
            pUVar4.text = LNENGBAHBKI;
            return;
        }
    }

    public class Slot : MonoBehaviour
    {
        private static readonly string[] CNLPKGNEMBF;
        private UILabel HIBIGFCJFCG;
        private UISprite OLLMLCOJMCB;
        private UILabel EOLOHDPJMDN;
        private UILabel MBJGNHEMEEI;
        private UILabel LGEBCOBCGLP;
        private UISprite OJNIOGKPKGB;
        private GameObject[] IHGLLDNIPHC;
        private UILabel OCOCOLEJEBE;
        private UISprite NGHACDICHHK;
        private UIEventTrigger KOFCIGJMGEP;
        private GameObject LLKBDJEJDPH;
        private Transform MGFFOECPGKJ;

        public void Awake()
        {
            string pSVar1;
            Transform pTVar2;
            string pSVar3;
            Transform pTVar4;
            Transform this_01;
            UILabel pUVar5;
            UISprite pUVar6;
            GameObject[] pGVar7;
            GameObject pGVar8;
            UIEventTrigger pUVar11;
            TableManager this_02;

            var this_00 = this.gameObject;
            pSVar1 = this_00.name;
            pTVar2 = this.transform;
            pSVar3 = UtilityClass.StrFormat("{0}_Sub", pSVar1);
            pTVar4 = pTVar2.Find(pSVar3);
            pSVar3 = UtilityClass.StrFormat("{0}_Main", pSVar1);
            this_01 = pTVar2.Find(pSVar3);
            pSVar3 = UtilityClass.StrFormat("{0}_Label_Week", pSVar1);
            pTVar4 = pTVar4.Find(pSVar3);
            pUVar5 = pTVar4.GetComponent<UILabel>();
            this.HIBIGFCJFCG = pUVar5;
            pTVar2 = pTVar2.Find("Char");
            pUVar6 = pTVar2.GetComponent<UISprite>();
            this.OLLMLCOJMCB = pUVar6;
            pSVar3 = UtilityClass.StrFormat("{0}_Label_Week", pSVar1);
            pTVar2 = this_01.Find(pSVar3);
            pUVar5 = pTVar2.GetComponent<UILabel>();
            this.EOLOHDPJMDN = pUVar5;
            pSVar3 = UtilityClass.StrFormat("{0}_Today", pSVar1);
            pTVar2 = this_01.Find(pSVar3);
            pUVar5 = pTVar2.GetComponent<UILabel>();
            this.MBJGNHEMEEI = pUVar5;
            pSVar1 = UtilityClass.StrFormat("{0}_Reward_Item_Label_Reward", pSVar1);
            pTVar2 = this_01.Find(pSVar1);
            pUVar5 = pTVar2.GetComponent<UILabel>();
            this.LGEBCOBCGLP = pUVar5;
            pTVar2 = this_01.Find("Reward_Item");
            pUVar6 = pTVar2.GetComponent<UISprite>();
            this.OJNIOGKPKGB = pUVar6;
            pGVar7 = new GameObject[3];
            pTVar2 = this_01.Find("Group_Reward/Dot_00");
            pGVar8 = pTVar2.gameObject;
            pGVar7[0] = pGVar8;
            pTVar2 = this_01.Find("Group_Reward/Dot_01");
            pGVar8 = pTVar2.gameObject;
            pGVar7[1] = pGVar8;
            pTVar2 = this_01.Find("Group_Reward/Dot_02");
            pGVar8 = pTVar2.gameObject;
            pGVar7[2] = pGVar8;
            this.IHGLLDNIPHC = pGVar7;
            pTVar2 = this_01.Find("Group_Reward/Label_Daily_Reward_Num");
            pUVar5 = pTVar2.GetComponent<UILabel>();
            this.OCOCOLEJEBE = pUVar5;
            pTVar2 = this_01.Find("Group_Reward/Right_reward_Icon");
            pUVar6 = pTVar2.GetComponent<UISprite>();
            this.NGHACDICHHK = pUVar6;
            if ((this_01) != (null))
            {
                pTVar2 = this_01.Find("Group_Reward/Right_reward_Icon");
                pUVar11 = pTVar2.GetComponent<UIEventTrigger>();
                this.KOFCIGJMGEP = pUVar11;
                pTVar2 = this_01.Find("Group_Reward/Right_reward_Icon_Clear");
                pGVar8 = pTVar2.gameObject;
                this.LLKBDJEJDPH = pGVar8;
                pTVar2 = this_01.Find("Group_Reward/Tooltip_Position");
                this.MGFFOECPGKJ = pTVar2;
                pTVar2 = this_01.Find("Group_Reward/Label_Daily_Reward");
                pUVar5 = pTVar2.GetComponent<UILabel>();
                this_02 = TableManager.Instance;
                if ((this_02) != (null))
                {
                    pSVar1 = this_02.GetDescription("day_daily_reward_01");
                    if ((pUVar5) != (null))
                    {
                        pUVar5.text = pSVar1;
                        return;
                    }
                }
            }
        }

        static Slot()
        {
            string[] pSVar1;

            pSVar1 = new string[7];
            pSVar1[0] = "portrait_mon";
            pSVar1[1] = "portrait_tue";
            pSVar1[2] = "portrait_wed";
            pSVar1[3] = "portrait_thu";
            pSVar1[4] = "portrait_fri";
            pSVar1[5] = "portrait_sat";
            pSVar1[6] = "portrait_sun";
            CNLPKGNEMBF = pSVar1;
            return;
        }

        public void Set(int IDMNGAEOCBB, int HLOMEPNKAIN, bool OHFMFOLBLNP, DayDungeonMissionObj AIHPGLDHEEB)
        {
            int iVar2;
            Vector3 value;
            int iVar4;
            TableManager pTVar5;
            string pSVar7;
            GameObject this_01;
            Transform this_02;
            UIAtlas pUVar9;
            Dictionary<int, SummonInfoStr> this_03;
            TableManager this_04;
            string LNENGBAHBKI;
            int iVar12;
            List<EventDelegate> pLVar13;
            GameObject[] pGVar15;
            int uVar16;
            UILabel pUVar17;
            string[] pSVar18;
            UISprite pUVar19;

            if (OHFMFOLBLNP)
            {
                iVar4 = UI_Dungeon_Week.WEEKDAY;
                iVar12 = 9;
            }
            else
            {
                iVar4 = UI_Dungeon_Week.WEEKDAY;
                iVar12 = 10;
            }
            iVar12 = ((iVar12) - (IDMNGAEOCBB)) + (HLOMEPNKAIN);
            iVar2 = 0;
            if ((iVar4) != (0))
            {
                iVar2 = (iVar12) / (iVar4);
            }
            uVar16 = (iVar12) - ((iVar2) * (iVar4));
            pTVar5 = TableManager.Instance;
            pSVar7 = UtilityClass.StrFormat("selectstage_{0:D4}", (uVar16) + (0x3d5));
            pSVar7 = pTVar5.GetDescription(pSVar7);
            this.HIBIGFCJFCG.text = pSVar7;
            this.EOLOHDPJMDN.text = pSVar7;
            pUVar17 = this.MBJGNHEMEEI;
            pTVar5 = TableManager.Instance;
            pSVar7 = pTVar5.GetDescription("selectstage_0700");
            pUVar17.text = pSVar7;
            pSVar18 = CNLPKGNEMBF;
            pSVar7 = UtilityClass.StrFormat("UI/Atlas/atlas_dungeon_week_portrait_A#{0}", pSVar18[uVar16]);
            pUVar19 = this.OLLMLCOJMCB;
            UIUtilityClass.SetSprite(pSVar7, pUVar19);
            if ((uVar16) != (HLOMEPNKAIN))
            {
                this_01 = this.OLLMLCOJMCB.gameObject;
                this_02 = this_01.transform;
                var auStack_130 = new Vector3(0.63f, 0.63f, 1.0f);
                value = auStack_130;
                this_02.localScale = value;
            }
            if (((uVar16) + (3000)) < (0xbbd))
            {
                pTVar5 = TableManager.Instance;
                this_03 = pTVar5.GetSummonTableInfo();
                var auStack_130 = this_03[(uVar16) + (3000)];
                var bVar3 = auStack_130.mPriceType;
                pUVar17 = this.LGEBCOBCGLP;
                pTVar5 = TableManager.Instance;
                var uStack_54 = (int)bVar3;
                pSVar7 = UtilityClass.StrFormat("goods_{0}", uStack_54);
                pSVar7 = pTVar5.GetDescription(pSVar7);
                pUVar17.text = pSVar7;
                pTVar5 = TableManager.Instance;
                this_04 = TableManager.Instance;
                iVar4 = this_04.GetCommonRscUID(auStack_130.mResultRscTableIDStr);
                var auStack_158 = pTVar5.GetCommonRscInfo(iVar4);
                LNENGBAHBKI = auStack_158.mRsc1_Sprite;
                pSVar7 = auStack_158.mRsc1;
                pUVar19 = this.OJNIOGKPKGB;
                pUVar9 = UIUtilityClass.LoadAtlas(pSVar7);
                pUVar19.atlas = pUVar9;
                pUVar19 = this.OJNIOGKPKGB;
            }
            else
            {
                pUVar17 = this.LGEBCOBCGLP;
                pTVar5 = TableManager.Instance;
                pSVar7 = pTVar5.GetDescription("selectstage_0702");
                pUVar17.text = pSVar7;
                pUVar19 = this.OJNIOGKPKGB;
                pUVar9 = UIUtilityClass.LoadAtlas("UI/Atlas/atlas_dungeon_week_A");
                pUVar19.atlas = pUVar9;
                pUVar19 = this.OJNIOGKPKGB;
                LNENGBAHBKI = "item_random";
            }
            pUVar19.spriteName = LNENGBAHBKI;
            uVar16 = 0;
            while (true)
            {
                if ((this.IHGLLDNIPHC.Length) <= (uVar16))
                {
                    break;
                }
                pGVar15 = this.IHGLLDNIPHC;
                pGVar15[uVar16].SetActive(false);
                uVar16 = (uVar16) + (1);
            }
            if ((0) < (AIHPGLDHEEB.mCount))
            {
                var uVar20 = 0;
                do
                {
                    pGVar15 = this.IHGLLDNIPHC;
                    pGVar15[uVar20].SetActive(true);
                    uVar20 = (uVar20) + (1);
                } while (AIHPGLDHEEB.mCount != (uVar20));
            }
            this.LLKBDJEJDPH.SetActive((AIHPGLDHEEB.mCount) == (3));
            pTVar5 = TableManager.Instance;
            var this_05 = pTVar5.GetRewardTable(AIHPGLDHEEB.mReward_id);
            var rewardTables = this_05;
            var pOVar21 = rewardTables;
            iVar4 = this_05.Count;
            if ((iVar4) == (1))
            {
                pUVar19 = this.NGHACDICHHK;
                var auStack_130 = pOVar21[0];
                var uStack_54 = (int)auStack_130.mType;
                pSVar7 = UtilityClass.StrFormat("item_{0}", uStack_54);
                pUVar19.spriteName = pSVar7;
                pUVar17 = this.OCOCOLEJEBE;
                var auStack_158 = pOVar21[0];
                var pSStack_90 = auStack_158;
                pSVar7 = Inlined.FUN_024e6208(pSStack_90.mReward_value, "N0");
                pUVar17.text = pSVar7;
                pLVar13 = this.KOFCIGJMGEP.onPress;
                EventDelegate.Set(pLVar13, () =>
                {
                    TableManager this_00;
                    UIManager this_01;
                    UI_Popup_Material_Tooltip this_02;
                    GoodsStr GStack_b0;
                    RewardTableStr GStack_68;

                    this_00 = TableManager.Instance;
                    GStack_68 = rewardTables[0];
                    GStack_b0 = this_00.GetGoodsTable(GStack_68.mType);
                    this_01 = UIManager.Instance;
                    if ((this_01) != (null))
                    {
                        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                        this_02.Set_1(this.MGFFOECPGKJ, GStack_b0.mNameDesStr, GStack_b0.mDescriptionStr);
                        return;
                    }
                });
                pLVar13 = this.KOFCIGJMGEP.onRelease;
                EventDelegate.Set(pLVar13, () =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                    return;
                });
            }
            else
            {
                iVar4 = pOVar21.Count;
                if ((iVar4) < (1))
                {
                    return;
                }
                this.NGHACDICHHK.spriteName = "item_random";
                pUVar17 = this.OCOCOLEJEBE;
                var auStack_130 = pOVar21[0];
                var pSStack_90 = auStack_130;
                pSVar7 = Inlined.FUN_024e6208(pSStack_90.mReward_value, "N0");
                pUVar17.text = pSVar7;
                pLVar13 = this.KOFCIGJMGEP.onPress;
                EventDelegate.Set(pLVar13, () =>
                {
                    UIManager this_00;
                    UI_Popup_Material_Tooltip this_01;
                    TableManager pTVar2;
                    string IBNNNEKJJJF;
                    string MJIIKLLPGPJ;
                    Transform DMPCKJLPPBC;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                    DMPCKJLPPBC = this.MGFFOECPGKJ;
                    pTVar2 = TableManager.Instance;
                    if ((pTVar2) != (null))
                    {
                        IBNNNEKJJJF = pTVar2.GetDescription("dungeon_popup_txt_27");
                        pTVar2 = TableManager.Instance;
                        MJIIKLLPGPJ = pTVar2.GetDescription("dungeon_popup_txt_28");
                        this_01.Set_1(DMPCKJLPPBC, IBNNNEKJJJF, MJIIKLLPGPJ);
                        return;
                    }
                });
                pLVar13 = this.KOFCIGJMGEP.onRelease;
                EventDelegate.Set(pLVar13, () =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                    return;
                });
            }
            return;
        }
    }

    public override void Awake()
    {
        Transform pTVar2;
        GameObject pGVar3;
        UIButton[] pUVar4;
        UIButton pUVar5;
        EnterCount_Week pUVar8;
        UIButton pUVar9;
        Slot item;
        UILabel pUVar11;
        TableManager pTVar12;
        string pSVar13;
        UIManager this_00;
        UI_ChatBar this_01;
        SubscribeWhisperBadge this_02;
        NetworkManager this_03;
        HttpData_GetCharList BMNGCPCMGPJ;
        List<EventDelegate> pLVar15;
        int iVar16;
        int iStack_64;

        base.Awake();
        pTVar2 = this.transform;
        this.JJMOAMBLDHO = pTVar2;
        pTVar2 = pTVar2.Find("UI_Dungeon_Week_Group_Btn");
        pGVar3 = pTVar2.gameObject;
        pGVar3.SetActive(false);
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Group_Btn@New01");
        pGVar3 = pTVar2.gameObject;
        pGVar3.SetActive(true);
        pUVar4 = new UIButton[4];
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Group_Btn@New01/UI_Dungeon_Week_Btn_Level1");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        pUVar4[0] = pUVar5;
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Group_Btn@New01/UI_Dungeon_Week_Btn_Level2");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        pUVar4[1] = pUVar5;
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Group_Btn@New01/UI_Dungeon_Week_Btn_Level3");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        pUVar4[2] = pUVar5;
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Group_Btn@New01/UI_Dungeon_Week_Btn_Level4");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        pUVar4[3] = pUVar5;
        this.FCIMOFOGEMI = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Enter_Count");
        pGVar3 = pTVar2.gameObject;
        pUVar8 = pGVar3.AddComponent<EnterCount_Week>();
        this.KEJHEEBNHIM = pUVar8;
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Group_List");
        var pUVar9_00 = pTVar2.GetComponent<UIPlayTween>();
        this.IKHDIKFPGGC = pUVar9_00;
        pLVar15 = pUVar9_00.onFinished;
        EventDelegate.Set(pLVar15, () =>
        {
            this.HEIHHOAJNHK = true;
            this.IIFPKPHGCJE = false;
            return;
        });
        iVar16 = 0;
        while (true)
        {
            pTVar2 = this.JJMOAMBLDHO;
            if ((UI_Dungeon_Week.WEEKDAY) <= (iVar16))
            {
                break;
            }
            iStack_64 = iVar16;
            pSVar13 = UtilityClass.StrFormat("UI_Dungeon_Week_Group_List/UI_Dungeon_Week_Group_List_{0}", iStack_64);
            pTVar2 = pTVar2.Find(pSVar13);
            pGVar3 = pTVar2.gameObject;
            item = pGVar3.AddComponent<Slot>();
            this.ADDKAAINAKP.Add(item);
            iVar16 = (iVar16) + (1);
        }
        pTVar2 = pTVar2.Find("UI_Dungeon_Week_Btn_Reward");
        pUVar9 = pTVar2.GetComponent<UIButton>();
        pLVar15 = pUVar9.onClick;
        EventDelegate.Set(pLVar15, this.ClickReward);
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Btn_Guide");
        pUVar9 = pTVar2.GetComponent<UIButton>();
        pLVar15 = pUVar9.onClick;
        EventDelegate.Set(pLVar15, this.ClickHelp);
        pUVar4 = this.FCIMOFOGEMI;
        pLVar15 = pUVar4[0].onClick;
        EventDelegate.Set(pLVar15, () =>
        {
            this.ClickEnter(Type.EASY);
            return;
        });
        pUVar4 = this.FCIMOFOGEMI;
        pLVar15 = pUVar4[1].onClick;
        EventDelegate.Set(pLVar15, () =>
        {
            this.ClickEnter(Type.NORMAL);
            return;
        });
        pUVar4 = this.FCIMOFOGEMI;
        pLVar15 = pUVar4[2].onClick;
        EventDelegate.Set(pLVar15, () =>
        {
            this.ClickEnter(Type.HARD);
            return;
        });
        pUVar4 = this.FCIMOFOGEMI;
        pLVar15 = pUVar4[3].onClick;
        EventDelegate.Set(pLVar15, () =>
        {
            this.ClickEnter(Type.VERY_HARD);
            return;
        });
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Btn_Back");
        pUVar9 = pTVar2.GetComponent<UIButton>();
        pLVar15 = pUVar9.onClick;
        EventDelegate.Set(pLVar15, () =>
        {
            ChatManager this_00;
            UIManager this_01;

            this_00 = ChatManager.Instance;
            this_00.UnSubscribeWhisper(this.NELPNOHAGDB);
            this_01 = UIManager.Instance;
            this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Lobby);
            return;
        });
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Btn_Summon");
        pUVar9 = pTVar2.GetComponent<UIButton>();
        pLVar15 = pUVar9.onClick;
        EventDelegate.Set(pLVar15, this.ClickRewardSummon);
        pTVar2 = this.JJMOAMBLDHO.Find("Group_Top/Label_Title");
        pUVar11 = pTVar2.GetComponent<UILabel>();
        pTVar12 = TableManager.Instance;
        pSVar13 = pTVar12.GetDescription("chapter_name_0190");
        pUVar11.text = pSVar13;
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Btn_Reward/Label_No");
        pUVar11 = pTVar2.GetComponent<UILabel>();
        pTVar12 = TableManager.Instance;
        pSVar13 = pTVar12.GetDescription("selectstage_0004");
        pUVar11.text = pSVar13;
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Btn_Summon/Label_Summon");
        pUVar11 = pTVar2.GetComponent<UILabel>();
        pTVar12 = TableManager.Instance;
        pSVar13 = pTVar12.GetDescription("summon_0133");
        pUVar11.text = pSVar13;
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Label_Info");
        pUVar11 = pTVar2.GetComponent<UILabel>();
        pTVar12 = TableManager.Instance;
        pSVar13 = pTVar12.GetDescription("selectstage_0703");
        pUVar11.text = pSVar13;
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Group_Btn/UI_Dungeon_Week_Btn_Level1/UI_Dungeon_Week_Btn_Level1_Label_No");
        pUVar11 = pTVar2.GetComponent<UILabel>();
        pTVar12 = TableManager.Instance;
        pSVar13 = pTVar12.GetDescription("dungeon_popup_txt_11");
        pUVar11.text = pSVar13;
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Group_Btn/UI_Dungeon_Week_Btn_Level2/UI_Dungeon_Week_Btn_Level2_Label_No");
        pUVar11 = pTVar2.GetComponent<UILabel>();
        pTVar12 = TableManager.Instance;
        pSVar13 = pTVar12.GetDescription("dungeon_popup_txt_12");
        pUVar11.text = pSVar13;
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Group_Btn/UI_Dungeon_Week_Btn_Level3/UI_Dungeon_Week_Btn_Level3_Label_No");
        pUVar11 = pTVar2.GetComponent<UILabel>();
        pTVar12 = TableManager.Instance;
        pSVar13 = pTVar12.GetDescription("dungeon_popup_txt_13");
        pUVar11.text = pSVar13;
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Group_Btn@New01/UI_Dungeon_Week_Btn_Level1/UI_Dungeon_Week_Btn_Level1_Label_No");
        pUVar11 = pTVar2.GetComponent<UILabel>();
        pTVar12 = TableManager.Instance;
        pSVar13 = pTVar12.GetDescription("awaken_dungeon_txt_01");
        pUVar11.text = pSVar13;
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Group_Btn@New01/UI_Dungeon_Week_Btn_Level2/UI_Dungeon_Week_Btn_Level2_Label_No");
        pUVar11 = pTVar2.GetComponent<UILabel>();
        pTVar12 = TableManager.Instance;
        pSVar13 = pTVar12.GetDescription("awaken_dungeon_txt_02");
        pUVar11.text = pSVar13;
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Group_Btn@New01/UI_Dungeon_Week_Btn_Level3/UI_Dungeon_Week_Btn_Level3_Label_No");
        pUVar11 = pTVar2.GetComponent<UILabel>();
        pTVar12 = TableManager.Instance;
        pSVar13 = pTVar12.GetDescription("awaken_dungeon_txt_03");
        pUVar11.text = pSVar13;
        pTVar2 = this.JJMOAMBLDHO.Find("UI_Dungeon_Week_Group_Btn@New01/UI_Dungeon_Week_Btn_Level4/UI_Dungeon_Week_Btn_Level4_Label_No");
        pUVar11 = pTVar2.GetComponent<UILabel>();
        pTVar12 = TableManager.Instance;
        pSVar13 = pTVar12.GetDescription("awaken_dungeon_txt_08");
        pUVar11.text = pSVar13;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_chat");
        pUVar9 = pTVar2.GetComponent<UIButton>();
        pLVar15 = pUVar9.onClick;
        EventDelegate.Set(pLVar15, () =>
        {
            ChatManager this_00;

            this_00 = ChatManager.Instance;
            this_00.OpenMainUI();
            return;
        });
        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_ChatBar) as UI_ChatBar;
        pTVar2 = pUVar9.transform;
        this_01.Init_1(pTVar2, UI_ChatBar.eCHAT_TYPE.TYPE_A);
        pTVar2 = pUVar9.transform;
        pTVar2 = pTVar2.Find("Background/Badge");
        pGVar3 = pTVar2.gameObject;
        this.NELPNOHAGDB = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pGVar3 = this.NELPNOHAGDB;
        this_02 = new(pGVar3);
        this.mIWhisper = this_02;
        this.HEIHHOAJNHK = false;
        this.IIFPKPHGCJE = false;
        this_03 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_03.SendPacket<HttpData_GetCharList>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            bool bVar2;
            int iVar3;
            List<object> this_00;
            UserInfo this_01;
            Dictionary<string, object> DGHADNOFDPD;
            UIManager this_02;
            UI_Dungeon_Week this_03;
            int index;
            CharacterObj GStack_120;

            bVar2 = KPKFOPLHEJN.ContainsKey("char_list");
            if (bVar2)
            {
                this_00 = KPKFOPLHEJN["char_list"] as List<object>;
                index = 0;
                while (true)
                {
                    iVar3 = this_00.Count;
                    if ((iVar3) <= (index))
                    {
                        break;
                    }
                    this_01 = UserInfo.Instance;
                    DGHADNOFDPD = this_00[index] as Dictionary<string, object>;
                    GStack_120 = this_01.UpdateCharacter(DGHADNOFDPD);
                    index = (index) + (1);
                }
            }
            this_02 = UIManager.Instance;
            this_03 = this_02.GetCurrentMainUI() as UI_Dungeon_Week;
            this_03.Init();
            return;
        }, true);
        return;
    }

    public void Init()
    {
        NetworkManager this_00;
        HttpData_GetDayDungeonInfo BMNGCPCMGPJ;

        this_00 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_00.SendPacket<HttpData_GetDayDungeonInfo>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            DateTime pDVar1;
            int HLOMEPNKAIN;
            bool bVar4;
            System.DayOfWeek NDHDPAFBIAI;
            int iVar5;
            int iVar6;
            Dictionary<string, object> GDCDAPAAKAG;
            UIManager pUVar7;
            UI_TopInfo pUVar8;
            TableManager pTVar10;
            ChapterStr[] pGVar11;
            DateTime DVar12;
            List<StageStr> pLVar13;
            eGOODS[] pUVar14;
            UPSceneManager pUVar15;
            Slot this_00;
            UserInfo this_01;
            GameObject pGVar17;
            GameInfo pGVar18;
            CommonMessageBox this_02;
            string NIALLLEJJJA;
            UIButton this_03;
            EnterCount_Week x;
            EnterCount this_04;
            List<InnerDungeonLimitTalbeStr> pLVar21;
            DungeonLimitTalbeStr GVar23;
            DayDungeonMissionObj GVar24;
            string pSStack_e8;
            string pSStack_e0;
            string pSStack_d8;
            InnerDungeonLimitTalbeStr GStack_78;

            GDCDAPAAKAG = KPKFOPLHEJN["daydungeon_daily_mission_obj"] as Dictionary<string, object>;
            GVar24 = ServerObjectParser.ParseDayDungeonMissionObj(GDCDAPAAKAG);
            this.BJFKMCEIOKK = GVar24;
            if ((this.HEIHHOAJNHK) != (false))
            {
                pUVar7 = UIManager.Instance;
                if ((pUVar7) != (null))
                {
                    pUVar7.CreateMainUI(UIManager.eMAIN_UI.UI_Dungeon_Week);
                    return;
                }
            }
            if ((this.IIFPKPHGCJE) == (false))
            {
                this.IIFPKPHGCJE = true;
                pTVar10 = TableManager.Instance;
                pGVar11 = pTVar10.GetChapters(ChapterType.Week);
                DVar12 = ServerTimeInfo.GetServerCurrentTime(true);
                this.BBKINDDKFEF = DVar12;
                pDVar1 = this.BBKINDDKFEF;
                pTVar10 = TableManager.Instance;
                NDHDPAFBIAI = Inlined.FUN_013a5800(pDVar1);
                var auStack_100 = pTVar10.GetSeasonalScheduleByStartDay(4, NDHDPAFBIAI);
                this.FKEGIJJCGEK = auStack_100;
                HLOMEPNKAIN = (this.FKEGIJJCGEK.mSeason) - (1);
                this.DLOCLEDHCED = pGVar11[HLOMEPNKAIN];
                pTVar10 = TableManager.Instance;
                pLVar13 = pTVar10.GetStageList(this.DLOCLEDHCED.mID);
                this.JDDKHGAKNBH = pLVar13;
                pTVar10 = TableManager.Instance;
                GVar23 = pTVar10.GetDungeonLimitTable(this.DLOCLEDHCED.mDungeonLimitId);
                this.MCMGJNIGGKO = GVar23;
                iVar5 = LocalPlayerData.GetInt(LocalPlayerData.Type.WEEK_DUNGEOON_LAST_DAY);
                iVar6 = Inlined.FUN_013a57f8(pDVar1);
                this.KEKECOABPHG = (iVar5) != (iVar6);
                if ((iVar5) != (iVar6))
                {
                    iVar5 = Inlined.FUN_013a57f8(pDVar1);
                    LocalPlayerData.SetData_3(LocalPlayerData.Type.WEEK_DUNGEOON_LAST_DAY, iVar5);
                }
                pUVar7 = UIManager.Instance;
                pUVar8 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
                bVar4 = pUVar8 == null;
                if (bVar4)
                {
                    pUVar7 = UIManager.Instance;
                    pUVar8 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
                }
                pUVar14 = new UI_TopInfo.eGOODS[1];
                pUVar14[0] = UI_TopInfo.eGOODS.PVE;
                pUVar8.ShowOtherType(pUVar14);
                iVar6 = 0;
                while (true)
                {
                    iVar5 = this.ADDKAAINAKP.Count;
                    if ((iVar5) <= (iVar6))
                    {
                        break;
                    }
                    this_00 = this.ADDKAAINAKP[iVar6];
                    this_00.Set(iVar6, HLOMEPNKAIN, (this.KEKECOABPHG) != (false), this.BJFKMCEIOKK);
                    iVar6 = (iVar6) + (1);
                }
                this_01 = UserInfo.Instance;
                var auStack_100_00 = this_01.GetDungeonEnterLimitObj(this.MCMGJNIGGKO.id);
                iVar5 = auStack_100_00.mLimitCount;
                x = this.KEJHEEBNHIM;
                if ((auStack_100_00.mId) == (0))
                {
                    bVar4 = x != null;
                    if (bVar4)
                    {
                        var pOVar16 = this.KEJHEEBNHIM.gameObject;
                        bVar4 = pOVar16 != null;
                        if (bVar4)
                        {
                            pGVar17 = this.KEJHEEBNHIM.gameObject;
                            bVar4 = pGVar17.activeSelf;
                            if (bVar4)
                            {
                                pLVar21 = this.MCMGJNIGGKO.list;
                                this_04 = this.KEJHEEBNHIM;
                                var auStack_100_01 = pLVar21[0];
                                pLVar21 = this.MCMGJNIGGKO.list;
                                GStack_78 = pLVar21[0];
                                iVar5 = auStack_100_01.enterLimit;
                                this_04.Set(iVar5, GStack_78.enterLimit, () => { });
                                this_03 = this.KEJHEEBNHIM.mBtAdd;
                                pGVar17 = this_03.gameObject;
                                UtilityClass.SetActiveSafe(pGVar17, false);
                            }
                        }
                    }
                }
                else
                {
                    bVar4 = x != null;
                    if (bVar4)
                    {
                        var pOVar16 = this.KEJHEEBNHIM.gameObject;
                        bVar4 = pOVar16 != null;
                        if (bVar4)
                        {
                            pGVar17 = this.KEJHEEBNHIM.gameObject;
                            bVar4 = pGVar17.activeSelf;
                            if (bVar4)
                            {
                                pLVar21 = this.MCMGJNIGGKO.list;
                                this_04 = this.KEJHEEBNHIM;
                                var auStack_100_01 = pLVar21[0];
                                GStack_78.enterLimit = auStack_100_01.enterLimit;
                                this_04.Set(iVar5, GStack_78.enterLimit, () => { });
                                this_03 = this.KEJHEEBNHIM.mBtAdd;
                                pGVar17 = this_03.gameObject;
                                UtilityClass.SetActiveSafe(pGVar17, false);
                            }
                        }
                    }
                }
                pGVar18 = GameInfo.Instance;
                bVar4 = pGVar18.NeedOpenReady;
                if (bVar4)
                {
                    pGVar18 = GameInfo.Instance;
                    var auStack_100_02 = pGVar18.CurrentChapter;
                    if ((auStack_100_02.mID) == (this.DLOCLEDHCED.mID))
                    {
                        pGVar18 = GameInfo.Instance;
                        pGVar18.NeedOpenReady = false;
                        this.SetStage();
                        pUVar15 = UPSceneManager.Instance;
                        pUVar15.EndFade(null, 0.5f);
                        return;
                    }
                }
                pUVar15 = UPSceneManager.Instance;
                pUVar15.EndFade(null, 0.5f);
                if ((this.KEKECOABPHG) == (false))
                {
                    this.IIFPKPHGCJE = false;
                }
                else
                {
                    this.IKHDIKFPGGC.Play(true);
                }
                pGVar18 = GameInfo.Instance;
                bVar4 = pGVar18.NeedOpenReady;
                if (bVar4)
                {
                    this_02 = CommonMessageBox.Instance;
                    pTVar10 = TableManager.Instance;
                    NIALLLEJJJA = pTVar10.GetDescription("cronous_tower_txt_20");
                    this_02.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                    pGVar18 = GameInfo.Instance;
                    pGVar18.NeedOpenReady = false;
                }
            }
            else
            {
                pUVar7 = UIManager.Instance;
                pUVar8 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
                bVar4 = pUVar8 == null;
                if (bVar4)
                {
                    pUVar7 = UIManager.Instance;
                    pUVar8 = pUVar7.CreateSubUI(UIManager.eSUB_UI.UI_TopInfo) as UI_TopInfo;
                }
                pUVar14 = new UI_TopInfo.eGOODS[1];
                pUVar14[0] = UI_TopInfo.eGOODS.PVE;
                pUVar8.ShowOtherType(pUVar14);
                pUVar15 = UPSceneManager.Instance;
                pUVar15.EndFade(null, 0.5f);
            }
            return;
        }, true);
        return;
    }

    public override void OnRefreshMidNight()
    {
        bool bVar1;
        UIManager this_00;
        BaseSubUI x;

        this_00 = UIManager.Instance;
        x = this_00.GetSubUI(UIManager.eSUB_UI.UI_Ready_Cronous);
        bVar1 = x == null;
        if (bVar1)
        {
            this.Init();
            return;
        }
        return;
    }

    public UI_Dungeon_Week()
    {
        List<Slot> this_00;

        this_00 = new();
        this.ADDKAAINAKP = this_00;
        return;
    }

    static UI_Dungeon_Week()
    {
        WEEKDAY = 7;
        return;
    }

    public bool CheckValidDay()
    {
        bool bVar1;
        TableManager pTVar2;
        CommonMessageBox this_00;
        string NIALLLEJJJA;
        UIManager pUVar3;
        BaseSubUI x;
        SeasonalScheduleTable pGVar4;
        SeasonalScheduleTable GStack_90;

        pGVar4 = this.FKEGIJJCGEK;
        if ((pGVar4.mId) != (0))
        {
            pTVar2 = TableManager.Instance;
            GStack_90 = this.FKEGIJJCGEK;
            bVar1 = pTVar2.IsSeasonOpened_LocalTime(GStack_90);
            if (!(bVar1))
            {
                this_00 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                NIALLLEJJJA = pTVar2.GetDescription("cronous_tower_txt_20");
                this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                pUVar3 = UIManager.Instance;
                if ((pUVar3) != (null))
                {
                    x = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Ready_Cronous);
                    bVar1 = x != null;
                    if (bVar1)
                    {
                        pUVar3 = UIManager.Instance;
                        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Ready_Cronous);
                    }
                    return false;
                }
            }
        }
        return true;
    }

    public void ClickHelp()
    {
        UIManager this_00;
        UI_Settings_Help this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
        this_01.Init(0x29234, false, null);
        return;
    }

    public void ClickReward()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.CreateSubUI(UIManager.eSUB_UI.UI_Dungeon_Week_RewardPopup);
        return;
    }

    public void ClickRewardSummon()
    {
        System.DayOfWeek NDHDPAFBIAI;
        UIManager this_00;
        UI_Summon_List this_01;
        TableManager this_02;
        SeasonalScheduleTable GStack_60;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Summon_List) as UI_Summon_List;
        this_02 = TableManager.Instance;
        NDHDPAFBIAI = Inlined.FUN_013a5800(this.BBKINDDKFEF);
        GStack_60 = this_02.GetSeasonalScheduleByStartDay(4, NDHDPAFBIAI);
        if ((4) < ((GStack_60.mSeason) + (-(1))))
        {
            GStack_60.mSeason = 3000;
            this_01.Init(GStack_60.mSeason);
            return;
        }
        GStack_60.mSeason = (GStack_60.mSeason) + (2999);
        this_01.Init(GStack_60.mSeason);
        return;
    }

    public void ClickEnter(UI_Dungeon_Week.Type OMFLOJFMKNO)
    {
        bool bVar1;
        GameObject x;
        UserInfo this_00;
        TableManager pTVar2;
        CommonMessageBox this_01;
        GameInfo pGVar3;
        NetworkManager this_02;
        HttpData_GetCharList BMNGCPCMGPJ;
        string NIALLLEJJJA;
        string ppSVar4;
        StageStr GStack_350;
        ChapterStr GStack_258;
        StageStr GStack_148;

        x = this.gameObject;
        bVar1 = x != null;
        if ((!(bVar1)) || !this.CheckValidDay())
        {
            this_00 = UserInfo.Instance;
            var GStack_148_00 = this_00.GetDungeonEnterLimitObj(this.MCMGJNIGGKO.id);
            if ((((GStack_148_00.mId) == (0)) || ((GStack_148_00.mId) == (10000))) || ((0) < (GStack_148_00.mLimitCount)))
            {
                pTVar2 = TableManager.Instance;
                GStack_148 = this.JDDKHGAKNBH[(int)OMFLOJFMKNO];
                bVar1 = pTVar2.IsBlockedFunctionControlInt("Week_Dungeon_Detail", GStack_148.mID);
                if (!(bVar1))
                {
                    pGVar3 = GameInfo.Instance;
                    var auStack_1d0 = this.DLOCLEDHCED;
                    GStack_258 = auStack_1d0;
                    pGVar3.CurrentChapter = GStack_258;
                    pGVar3 = GameInfo.Instance;
                    GStack_148 = this.JDDKHGAKNBH[(int)OMFLOJFMKNO];
                    if ((pGVar3) != (null))
                    {
                        GStack_350 = GStack_148;
                        pGVar3.CurrentStage = GStack_350;
                        pGVar3 = GameInfo.Instance;
                        pGVar3.CurrentComplex = this.DLOCLEDHCED.mGrade;
                        this_02 = NetworkManager.Instance;
                        BMNGCPCMGPJ = new();
                        if ((this_02) != (null))
                        {
                            this_02.SendPacket<HttpData_GetCharList>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
                            {
                                bool bVar2;
                                int iVar3;
                                List<object> this_00;
                                UserInfo this_01;
                                Dictionary<string, object> DGHADNOFDPD;
                                UIManager this_02;
                                UI_Ready_Cronous this_03;
                                int index;
                                CharacterObj GStack_120;

                                bVar2 = KPKFOPLHEJN.ContainsKey("char_list");
                                if (bVar2)
                                {
                                    this_00 = KPKFOPLHEJN["char_list"] as List<object>;
                                    index = 0;
                                    while (true)
                                    {
                                        iVar3 = this_00.Count;
                                        if ((iVar3) <= (index))
                                        {
                                            break;
                                        }
                                        this_01 = UserInfo.Instance;
                                        DGHADNOFDPD = this_00[index] as Dictionary<string, object>;
                                        GStack_120 = this_01.UpdateCharacter(DGHADNOFDPD);
                                        index = (index) + (1);
                                    }
                                }
                                this_02 = UIManager.Instance;
                                this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Ready_Cronous) as UI_Ready_Cronous;
                                this_03.Init();
                                return;
                            }, false);
                            return;
                        }
                    }
                }
                this_01 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                ppSVar4 = "common_msg0052";
            }
            else
            {
                this_01 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                ppSVar4 = "dungeon_popup_txt_29";
            }
            NIALLLEJJJA = pTVar2.GetDescription(ppSVar4);
            this_01.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
        }
        return;
    }

    public void SetStage()
    {
        GameInfo pGVar1;
        StageStr GStack_230;
        StageStr GStack_138;

        pGVar1 = GameInfo.Instance;
        var GStack_230_00 = pGVar1.CurrentChapter;
        if ((GStack_230_00.mType) == ChapterType.Week)
        {
            pGVar1 = GameInfo.Instance;
            GStack_230 = pGVar1.CurrentStage;
            GStack_138 = GStack_230;
            var uVar2 = Inlined.FUN_01b28bac(GStack_138);
            if (uVar2)
            {
                pGVar1 = GameInfo.Instance;
                GStack_230 = pGVar1.CurrentStage;
                this.ClickEnter((Type)(GStack_230.mStage_button - 1));
            }
        }
        return;
    }
}