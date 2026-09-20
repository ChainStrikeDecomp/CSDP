using System;
using System.Collections.Generic;
using System.Linq;
using Tutorial;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Char_Evolution : BaseSubUI
{
	private readonly string BKDPCBLANHN;
	private readonly string KBBGLIBIACA;
	private readonly string KODAMLLJOJH;
	private GameDefine.CharacterObj FHKHNNOKAMK;
	private UI_PortraitInfo LHALJGKIHAE;
	private Stat GPMJFCPNEFK;
	private Stat CJEEPMNKMMN;
	private Material GGNOOIAMCLA;
	private Material NLPOBBCNCJI;
	private Skill NLGFHFKMGBL;
	private UILabel PMMGHCAMOFN;
	private UIPlayTween NHIAEGBPANJ;
	private GameObject DNFLBBJKEIA;
	private Transform MGFFOECPGKJ;
	private Action NPMPFDMFFAH;
	private GameObject BOJEDACNLGE;
	private bool APHKNKIECDM;

	public enum eCOLOR
	{
		NONE = 0,
		UP = 1,
		DOWN = 2
	}

	public enum eSTATE
	{
		NOT_MAX = 0,
		NOT_ENOUGH_MATERIAL = 1,
		NOT_ENOUGH_GOLD = 2,
		NOT_ENOUGH_SLOT = 3,
		CAN = 4
	}

	public struct Stat
	{
		public Dictionary<GameDefine.ECHAR_STAT_TYPE, UILabel> mDicStats;
		public UILabel mLbLv;
		public Star[] mStars;
		public UIGrid mGridGrade;
	}

	public struct Star
	{
		public UISprite mSp;
		public Effect mEffect_ready;
		public Effect mEffect_start;
	}

	public struct Effect
	{
		public UIPlayTween mPt;
		public ParticleSystem[] mPss;
	}

	public struct Material
	{
		public UISprite mSpIcon;
		public UILabel mLbCurNum_enough;
		public UILabel mLbCurNum_notEnough;
		public UILabel mLbNeedNum;
		public UILabel mLbName;
		public Transform mTrPos;
	}

	public struct Skill
	{
		public GameObject mGo;
		public UISprite mSpIcon;
		public UILabel mLbInfo;
	}

	public override void Awake()
	{
		bool bVar1;
		Transform pTVar2;
		GameObject pGVar3;
		UI_PortraitInfo this_00;
		UILabel pUVar4;
		TableManager pTVar5;
		string pSVar6;
		Dictionary<ECHAR_STAT_TYPE, UILabel> pDVar7;
		UILabel pUVar8;
		Star[] pUVar9;
		UISprite pUVar11;
        UITweener[] pSVar13;
		UIPlayTween pUVar16;
		List<EventDelegate> pLVar17;
		int uVar18;
        int lVar20;
		int uVar21;
		int uStack_68;
		int uStack_64;

		base.Awake();
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Slot/Common_CharacterInfo");
		pGVar3 = pTVar2.gameObject;
		this_00 = pGVar3.AddComponent<UI_PortraitInfo>();
		this.LHALJGKIHAE = this_00;
		this_00.Init();
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Slot/Frame_Legend");
		pGVar3 = pTVar2.gameObject;
		this.BOJEDACNLGE = pGVar3;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Star/Label_Level");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		pTVar5 = TableManager.Instance;
		pSVar6 = pTVar5.GetDescription("guardianmanage_0125");
		pUVar4.text = pSVar6;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat1");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		pTVar5 = TableManager.Instance;
		pSVar6 = pTVar5.GetDescription("common1001");
		pUVar4.text = pSVar6;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat2");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		pTVar5 = TableManager.Instance;
		pSVar6 = pTVar5.GetDescription("common1002");
		pUVar4.text = pSVar6;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat3");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		pTVar5 = TableManager.Instance;
		pSVar6 = pTVar5.GetDescription("common1003");
		pUVar4.text = pSVar6;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat4");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		pTVar5 = TableManager.Instance;
		pSVar6 = pTVar5.GetDescription("common1004");
		pUVar4.text = pSVar6;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat5");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		pTVar5 = TableManager.Instance;
		pSVar6 = pTVar5.GetDescription("common1005");
		pUVar4.text = pSVar6;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat6");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		pTVar5 = TableManager.Instance;
		pSVar6 = pTVar5.GetDescription("common1006");
		pUVar4.text = pSVar6;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat7");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		pTVar5 = TableManager.Instance;
		pSVar6 = pTVar5.GetDescription("common1007");
		pUVar4.text = pSVar6;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat8");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		pTVar5 = TableManager.Instance;
		pSVar6 = pTVar5.GetDescription("common1008");
		pUVar4.text = pSVar6;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Star/Label_Level/Label_data");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		this.GPMJFCPNEFK.mLbLv = pUVar4;
		pDVar7 = new();
		this.GPMJFCPNEFK.mDicStats = pDVar7;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat1/Label_data");
		pUVar8 = pTVar2.GetComponent<UILabel>();
		pDVar7.Add(ECHAR_STAT_TYPE.ATTACK, pUVar8);
		pDVar7 = this.GPMJFCPNEFK.mDicStats;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat2/Label_data");
		pUVar8 = pTVar2.GetComponent<UILabel>();
		pDVar7.Add(ECHAR_STAT_TYPE.DEFENSE, pUVar8);
		pDVar7 = this.GPMJFCPNEFK.mDicStats;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat3/Label_data");
		pUVar8 = pTVar2.GetComponent<UILabel>();
		pDVar7.Add(ECHAR_STAT_TYPE.COOP_ATTACK, pUVar8);
		pDVar7 = this.GPMJFCPNEFK.mDicStats;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat4/Label_data");
		pUVar8 = pTVar2.GetComponent<UILabel>();
		pDVar7.Add(ECHAR_STAT_TYPE.HP, pUVar8);
		pDVar7 = this.GPMJFCPNEFK.mDicStats;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat5/Label_data");
		pUVar8 = pTVar2.GetComponent<UILabel>();
		pDVar7.Add(ECHAR_STAT_TYPE.CRITICAL_HIT, pUVar8);
		pDVar7 = this.GPMJFCPNEFK.mDicStats;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat6/Label_data");
		pUVar8 = pTVar2.GetComponent<UILabel>();
		pDVar7.Add(ECHAR_STAT_TYPE.CRITICAL_DAMAGE, pUVar8);
		pDVar7 = this.GPMJFCPNEFK.mDicStats;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat7/Label_data");
		pUVar8 = pTVar2.GetComponent<UILabel>();
		pDVar7.Add(ECHAR_STAT_TYPE.SPELL_HIT, pUVar8);
		pDVar7 = this.GPMJFCPNEFK.mDicStats;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat8/Label_data");
		pUVar8 = pTVar2.GetComponent<UILabel>();
		pDVar7.Add(ECHAR_STAT_TYPE.SPELL_RESISTANCE, pUVar8);
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Star/Group_Grade/Recent");
		var pUVar8_00 = pTVar2.GetComponent<UIGrid>();
		this.GPMJFCPNEFK.mGridGrade = pUVar8_00;
		pUVar9 = new Star[6];
		this.GPMJFCPNEFK.mStars = pUVar9;
		uVar18 = 0;
		while (true)
		{
			if ((pUVar9.Length) <= (uVar18))
			{
				break;
			}
			pUVar9 = this.GPMJFCPNEFK.mStars;
			pTVar2 = this.transform;
			uStack_64 = uVar18;
			pSVar6 = UtilityClass.StrFormat("Group_Star/Group_Grade/Recent/Star{0}", uStack_64);
			pTVar2 = pTVar2.Find(pSVar6);
			pUVar11 = pTVar2.GetComponent<UISprite>();
			pUVar9[uVar18].mSp = pUVar11;
			pUVar9 = this.GPMJFCPNEFK.mStars;
			uVar18 = (uVar18) + (1);
		}
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Star/Label_Level/Label_data_Next");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		this.CJEEPMNKMMN.mLbLv = pUVar4;
		pDVar7 = new();
		this.CJEEPMNKMMN.mDicStats = pDVar7;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat1/Label_data_Next");
		pUVar8 = pTVar2.GetComponent<UILabel>();
		pDVar7.Add(ECHAR_STAT_TYPE.ATTACK, pUVar8);
		pDVar7 = this.CJEEPMNKMMN.mDicStats;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat2/Label_data_Next");
		pUVar8 = pTVar2.GetComponent<UILabel>();
		pDVar7.Add(ECHAR_STAT_TYPE.DEFENSE, pUVar8);
		pDVar7 = this.CJEEPMNKMMN.mDicStats;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat3/Label_data_Next");
		pUVar8 = pTVar2.GetComponent<UILabel>();
		pDVar7.Add(ECHAR_STAT_TYPE.COOP_ATTACK, pUVar8);
		pDVar7 = this.CJEEPMNKMMN.mDicStats;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat4/Label_data_Next");
		pUVar8 = pTVar2.GetComponent<UILabel>();
		pDVar7.Add(ECHAR_STAT_TYPE.HP, pUVar8);
		pDVar7 = this.CJEEPMNKMMN.mDicStats;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat5/Label_data_Next");
		pUVar8 = pTVar2.GetComponent<UILabel>();
		pDVar7.Add(ECHAR_STAT_TYPE.CRITICAL_HIT, pUVar8);
		pDVar7 = this.CJEEPMNKMMN.mDicStats;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat6/Label_data_Next");
		pUVar8 = pTVar2.GetComponent<UILabel>();
		pDVar7.Add(ECHAR_STAT_TYPE.CRITICAL_DAMAGE, pUVar8);
		pDVar7 = this.CJEEPMNKMMN.mDicStats;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat7/Label_data_Next");
		pUVar8 = pTVar2.GetComponent<UILabel>();
		pDVar7.Add(ECHAR_STAT_TYPE.SPELL_HIT, pUVar8);
		pDVar7 = this.CJEEPMNKMMN.mDicStats;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Stat/Group_stat/Label_stat8/Label_data_Next");
		pUVar8 = pTVar2.GetComponent<UILabel>();
		pDVar7.Add(ECHAR_STAT_TYPE.SPELL_RESISTANCE, pUVar8);
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Star/Group_Grade/Next");
        pUVar8_00 = pTVar2.GetComponent<UIGrid>();
		this.CJEEPMNKMMN.mGridGrade = pUVar8_00;
		pUVar9 = new Star[6];
		this.CJEEPMNKMMN.mStars = pUVar9;
		uVar18 = 0;
		while (true)
		{
			if ((pUVar9.Length) <= (uVar18))
			{
				break;
			}
			pUVar9 = this.CJEEPMNKMMN.mStars;
			pTVar2 = this.transform;
			uStack_68 = uVar18;
			pSVar6 = UtilityClass.StrFormat("Group_Star/Group_Grade/Next/Star{0}", uStack_68);
			pTVar2 = pTVar2.Find(pSVar6);
			pUVar11 = pTVar2.GetComponent<UISprite>();
			pUVar9[uVar18].mSp = pUVar11;
			pUVar9 = this.CJEEPMNKMMN.mStars;
			pUVar11 = pUVar9[uVar18].mSp;
			pTVar2 = pUVar11.transform;
			pTVar2 = pTVar2.Find("Fx_Ready");
			bVar1 = pTVar2 != null;
			if (bVar1)
			{
				pUVar9 = this.CJEEPMNKMMN.mStars;
				var pUVar8_01 = pTVar2.GetComponent<UIPlayTween>();
				pUVar9[uVar18].mEffect_ready.mPt = pUVar8_01;
				pUVar9 = this.CJEEPMNKMMN.mStars;
				var pSVar13_00 = pTVar2.GetComponentsInChildren<ParticleSystem>(true);
				pUVar9[uVar18].mEffect_ready.mPss = pSVar13_00;
				pUVar9 = this.CJEEPMNKMMN.mStars;
				pUVar16 = pUVar9[uVar18].mEffect_ready.mPt;
				pSVar13 = pUVar16.GetComponentsInChildren<UITweener>(true);
				uVar21 = 0;
				while (true)
				{
					if ((pSVar13.Length) <= (uVar21))
					{
						break;
					}
					lVar20 = uVar21;
					uVar21 = (uVar21) + (1);
					pSVar13[lVar20].ignoreTimeScale = false;
				}
			}
			pUVar9 = this.CJEEPMNKMMN.mStars;
			pUVar11 = pUVar9[uVar18].mSp;
			pTVar2 = pUVar11.transform;
			pTVar2 = pTVar2.Find("Fx_Start");
			bVar1 = pTVar2 != null;
			if (bVar1)
			{
				pUVar9 = this.CJEEPMNKMMN.mStars;
                var pUVar8_01 = pTVar2.GetComponent<UIPlayTween>();
				pUVar9[uVar18].mEffect_start.mPt = pUVar8_01;
				pUVar9 = this.CJEEPMNKMMN.mStars;
				var pSVar13_00 = pTVar2.GetComponentsInChildren<ParticleSystem>(true);
				pUVar9[uVar18].mEffect_start.mPss = pSVar13_00;
				pUVar9 = this.CJEEPMNKMMN.mStars;
				pUVar16 = pUVar9[uVar18].mEffect_start.mPt;
				pSVar13 = pUVar16.GetComponentsInChildren<UITweener>(true);
				uVar21 = 0;
				while (true)
				{
					if ((pSVar13.Length) <= (uVar21))
					{
						break;
					}
					lVar20 = uVar21;
					uVar21 = (uVar21) + (1);
					pSVar13[lVar20].ignoreTimeScale = false;
				}
			}
			pUVar9 = this.CJEEPMNKMMN.mStars;
			uVar18 = (uVar18) + (1);
		}
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_material/Slot1/Label_data");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		this.GGNOOIAMCLA.mLbNeedNum = pUVar4;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_material/Slot1/Label_data/Label_data2");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		this.GGNOOIAMCLA.mLbCurNum_enough = pUVar4;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_material/Slot1/Label_data/Label_data3");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		this.GGNOOIAMCLA.mLbCurNum_notEnough = pUVar4;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_material/Slot1/Item");
		pUVar11 = pTVar2.GetComponent<UISprite>();
		this.GGNOOIAMCLA.mSpIcon = pUVar11;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_material/Slot1/Label_Name");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		this.GGNOOIAMCLA.mLbName = pUVar4;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_material/Slot1/Tooltip_Position");
		this.GGNOOIAMCLA.mTrPos = pTVar2;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_material/Slot1");
		var pUVar8_02 = pTVar2.GetComponent<UIEventTrigger>();
		pLVar17 = pUVar8_02.onPress;
		EventDelegate.Set(pLVar17, () =>
		{
            TableManager pTVar1;
            UI_Char_Evolution this_00;
            Transform OHJPMCMDAFE;
            ItemTableStr GStack_228;
            ItemTableStr GStack_1d8;
            CharGradeTable GStack_188;
            CharacterTableStr GStack_108;

            pTVar1 = TableManager.Instance;
            GStack_108 = pTVar1.GetCharacterTable(this.FHKHNNOKAMK.mID);
            pTVar1 = TableManager.Instance;
            GStack_188 = pTVar1.GetCharGradeTable(GStack_108.mBorn_grade, GStack_108.mGrade, GStack_108.mAttackRangeTableID, GStack_108.mLegendType);
            pTVar1 = TableManager.Instance;
            GStack_1d8 = pTVar1.GetItemInfo(GStack_188.mEvo_material_1_id);
            OHJPMCMDAFE = this.GGNOOIAMCLA.mTrPos;
			GStack_228 = GStack_1d8;
            this.ShowMatTooltip(OHJPMCMDAFE, GStack_228);
            return;
        });
		pLVar17 = pUVar8_02.onRelease;
		EventDelegate.Set(pLVar17, () =>
		{
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location);
            return;
        });
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_material/Slot2/Label_data");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		this.NLPOBBCNCJI.mLbNeedNum = pUVar4;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_material/Slot2/Label_data/Label_data2");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		this.NLPOBBCNCJI.mLbCurNum_enough = pUVar4;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_material/Slot2/Label_data/Label_data3");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		this.NLPOBBCNCJI.mLbCurNum_notEnough = pUVar4;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_material/Slot2/Item");
		pUVar11 = pTVar2.GetComponent<UISprite>();
		this.NLPOBBCNCJI.mSpIcon = pUVar11;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_material/Slot2/Label_Name");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		this.NLPOBBCNCJI.mLbName = pUVar4;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_material/Slot2/Tooltip_Position");
		this.NLPOBBCNCJI.mTrPos = pTVar2;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_material/Slot2");
        pUVar8_02 = pTVar2.GetComponent<UIEventTrigger>();
		pLVar17 = pUVar8_02.onPress;
		EventDelegate.Set(pLVar17, () =>
		{
            TableManager pTVar1;
            Transform OHJPMCMDAFE;
            ItemTableStr GStack_228;
            ItemTableStr GStack_1d8;
            CharGradeTable GStack_188;
            CharacterTableStr GStack_108;

            pTVar1 = TableManager.Instance;
            GStack_108 = pTVar1.GetCharacterTable(this.FHKHNNOKAMK.mID);
            pTVar1 = TableManager.Instance;
            GStack_188 = pTVar1.GetCharGradeTable(GStack_108.mBorn_grade, GStack_108.mGrade, GStack_108.mAttackRangeTableID, GStack_108.mLegendType);
            pTVar1 = TableManager.Instance;
            GStack_1d8 = pTVar1.GetItemInfo(GStack_188.mEvo_material_2_id);
            OHJPMCMDAFE = this.NLPOBBCNCJI.mTrPos;
			GStack_228 = GStack_1d8;
            this.ShowMatTooltip(OHJPMCMDAFE, GStack_228);
            return;
        });
		pLVar17 = pUVar8_02.onRelease;
		EventDelegate.Set(pLVar17, () =>
		{
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location);
            return;
        });
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Cost/Label_Cost");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		this.PMMGHCAMOFN = pUVar4;
		this.InitSkill();
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Cost/Btn_Evolution");
		var pUVar8_03 = pTVar2.GetComponent<UIButton>();
		pLVar17 = pUVar8_03.onClick;
		EventDelegate.Set(pLVar17, this.ClickEvolution);
		pTVar2 = pUVar8_03.transform;
		pTVar2 = pTVar2.Find("Label_Evolution");
		pUVar4 = pTVar2.GetComponent<UILabel>();
		pTVar5 = TableManager.Instance;
		pSVar6 = pTVar5.GetDescription("guardianmanage_0047");
		pUVar4.text = pSVar6;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Cost/Btn_Evolution/Dimd");
		pGVar3 = pTVar2.gameObject;
		this.DNFLBBJKEIA = pGVar3;
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Group_Star/Btn_guide");
        pUVar8_03 = pTVar2.GetComponent<UIButton>();
		pLVar17 = pUVar8_03.onClick;
		EventDelegate.Set(pLVar17, () =>
		{
            UIManager this_00;
            UI_Settings_Help this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
            this_01.Init(0x271c8, false, null);
            return;
        });
		pTVar2 = this.transform;
		pTVar2 = pTVar2.Find("Fx/Fx_Sunburst 1");
		var pUVar8_04 = pTVar2.GetComponent<UIPlayTween>();
		this.NHIAEGBPANJ = pUVar8_04;
		pSVar13 = pUVar8_04.GetComponentsInChildren<UITweener>(true);
		uVar18 = 0;
		while (true)
		{
			if ((pSVar13.Length) <= (uVar18))
			{
				pTVar2 = this.transform;
				pTVar2 = pTVar2.Find("Group_Cost/Slot_Skill/TooltipPos");
				this.MGFFOECPGKJ = pTVar2;
				return;
			}
			lVar20 = uVar18;
			if ((pSVar13[lVar20]) == (null))
			{
				break;
			}
			uVar18 = (uVar18) + (1);
			pSVar13[lVar20].ignoreTimeScale = false;
		}
	}

	public void Update()
	{
		bool bVar1;

		if ((this.APHKNKIECDM) != (false))
		{
			bVar1 = UtilityClass.GetMouseButtonDown();
			if (bVar1)
			{
				this.APHKNKIECDM = false;
				Time.timeScale = 100.0f;
				return;
			}
		}
		return;
	}

	public UI_Char_Evolution()
	{
		this.BKDPCBLANHN = "FFB900";
		this.KBBGLIBIACA = "9FF21E";
		this.KODAMLLJOJH = "FFFFFF";
		return;
	}

    public void InitSkill()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UISprite pUVar3;
        UILabel pUVar4;
        UIEventTrigger pUVar5;
        List<EventDelegate> pLVar7;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Cost/Slot_Skill");
        pGVar2 = pTVar1.gameObject;
        this.NLGFHFKMGBL.mGo = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Cost/Slot_Skill/Port/Icon");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.NLGFHFKMGBL.mSpIcon = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Cost/Slot_Skill/Label_Name");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.NLGFHFKMGBL.mLbInfo = pUVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Cost/Slot_Skill");
        pUVar5 = pTVar1.GetComponent<UIEventTrigger>();
        pLVar7 = pUVar5.onPress;
        EventDelegate.Set(pLVar7, this.PressSkill);
        pLVar7 = pUVar5.onRelease;
        EventDelegate.Set(pLVar7, this.ReleaseSkill);
        return;
    }

    public void SetData(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        int iVar2;
        TableManager pTVar3;
        CharacterTableStr pGVar4;
        CharacterTableStr IPFEBJIGHIO;
        GameObject pGVar5;
        UI_PortraitInfo this_01;
        CharacterTableStr GStack_948;
        CharacterTableStr GStack_7d8;
        CharacterTableStr GStack_668;
        Stat local_5b0;
        CharacterTableStr GStack_590;
        Stat local_420;
        CharacterObj GStack_348;

        this.FHKHNNOKAMK = EANLOPNHBIE;
        pGVar5 = this.BOJEDACNLGE;
        UtilityClass.SetActiveSafe(pGVar5, false);
        this_01 = this.LHALJGKIHAE;
        var auStack_288 = EANLOPNHBIE;
        GStack_348 = auStack_288;
        this_01.SetData(GStack_348, GameDefine.EPARTY_TYPE.USER, () =>
		{
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.BOJEDACNLGE;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
            return;
        });
        pTVar3 = TableManager.Instance;
        var local_400 = pTVar3.GetCharacterTable(EANLOPNHBIE.mID);
        local_420 = this.GPMJFCPNEFK;
        iVar1 = EANLOPNHBIE.mEnchant_level;
        iVar2 = EANLOPNHBIE.mUltimate_transcendence_level;
        var local_4d8 = local_400;
        this.SetStats(local_420, local_4d8, local_400.mMaxLevel, iVar1, iVar2);
        pTVar3 = TableManager.Instance;
        GStack_590 = pTVar3.GetCharacterTable(local_400.mCharacterTableID_Upgrade);
        var auStack_1c8 = GStack_590;
        local_5b0 = this.CJEEPMNKMMN;
        GStack_668 = GStack_590;
        this.SetStats(local_5b0, GStack_668, 1, EANLOPNHBIE.mEnchant_level, EANLOPNHBIE.mUltimate_transcendence_level);
        GStack_7d8 = auStack_1c8;
        iVar1 = EANLOPNHBIE.mEnchant_level;
        iVar2 = EANLOPNHBIE.mUltimate_transcendence_level;
        var local_720 = local_400;
        pGVar4 = local_720;
        IPFEBJIGHIO = GStack_7d8;
        this.SetStatColor(pGVar4, local_400.mMaxLevel, IPFEBJIGHIO, 1, iVar1, iVar2);
        this.SetMat();
        this.SetPrice();
        GStack_948 = auStack_1c8;
        var local_890 = local_400;
        pGVar4 = local_890;
        this.SetSkill(pGVar4, GStack_948);
        this.SetButtonDimmed();
        pGVar5 = this.NHIAEGBPANJ.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, false);
        return;
    }

    public void ClickEvolution()
    {
        bool bVar1;
        UI_Char_Evolution.eSTATE UVar2;
        TableManager pTVar3;
        CommonMessageBox pCVar4;
        string pSVar5;
        string AACDGMKJPIM;
        string ppSVar6;

        pTVar3 = TableManager.Instance;
        bVar1 = pTVar3.IsBlockedFunctionControl("CharEvolution");
        if (bVar1)
        {
            pCVar4 = CommonMessageBox.Instance;
            pTVar3 = TableManager.Instance;
            pSVar5 = pTVar3.GetDescription("common_msg0052");
            pCVar4.ShowOk(pSVar5, string.Empty, string.Empty, null);
            return;
        }
        UVar2 = this.GetState();
        switch (UVar2)
        {
            case eSTATE.NOT_MAX:
                pTVar3 = TableManager.Instance;
                ppSVar6 = "guardianmanage_0049";
                break;
            case eSTATE.NOT_ENOUGH_MATERIAL:
                pTVar3 = TableManager.Instance;
                ppSVar6 = "guardianmanage_0052";
                break;
            case eSTATE.NOT_ENOUGH_GOLD:
                pTVar3 = TableManager.Instance;
                pSVar5 = pTVar3.GetDescription("common_msg0009");
                pCVar4 = CommonMessageBox.Instance;
                AACDGMKJPIM = string.Empty;
                pCVar4.ShowYesNo(pSVar5, AACDGMKJPIM, AACDGMKJPIM, (HPKAGJKGDMC) =>
				{
                    UIManager this_00;
                    UI_Shop this_01;

                    if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
                    {
                        return;
                    }
                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateMainUI(UIManager.eMAIN_UI.UI_Shop) as UI_Shop;
                    this_01.Init(UI_Shop.TabType.ChargeGoods, false);
                    return;
                });
                return;
            case eSTATE.NOT_ENOUGH_SLOT:
                pTVar3 = TableManager.Instance;
                ppSVar6 = "common_msg0048";
                break;
            case eSTATE.CAN:
                pTVar3 = TableManager.Instance;
                pSVar5 = pTVar3.GetDescription("guardianmanage_0050");
                pCVar4 = CommonMessageBox.Instance;
                AACDGMKJPIM = string.Empty;
                pCVar4.ShowYesNo(pSVar5, AACDGMKJPIM, AACDGMKJPIM, (HPKAGJKGDMC) =>
				{
                    int AGDONBEFDEF;
                    NetworkManager this_00;
                    HttpData_SetCharEvolution BMNGCPCMGPJ;

                    if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
                    {
                        return;
                    }
                    this_00 = NetworkManager.Instance;
                    AGDONBEFDEF = this.FHKHNNOKAMK.mUID;
                    BMNGCPCMGPJ = new(AGDONBEFDEF);
                    this_00.SendPacket<HttpData_SetCharEvolution>(BMNGCPCMGPJ, this.ReceiveEvolution, true);
                    return;
                });
                return;
            default:
                return;
        }
        pSVar5 = pTVar3.GetDescription(ppSVar6);
        pCVar4 = CommonMessageBox.Instance;
        pCVar4.ShowOk(pSVar5, string.Empty, string.Empty, null);
        return;
    }

    public eSTATE GetState()
    {
        bool bVar1;
        UI_Char_Evolution.eSTATE UVar2;
        int iVar3;
        int iVar4;
        TableManager pTVar5;
        UserInfo pUVar6;
        ItemObj GVar7;
        CharGradeTable GStack_198;
        CharacterTableStr GStack_118;

        pTVar5 = TableManager.Instance;
        GStack_118 = pTVar5.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar5 = TableManager.Instance;
        GStack_198 = pTVar5.GetCharGradeTable(GStack_118.mBorn_grade, GStack_118.mGrade, GStack_118.mAttackRangeTableID, GStack_118.mLegendType);
        if (((this.FHKHNNOKAMK.mLevel) == (GStack_118.mMaxLevel)) && ((this.FHKHNNOKAMK.mEnchant_level) == (5)))
        {
            pUVar6 = UserInfo.Instance;
            GVar7 = pUVar6.GetItemObj(GStack_198.mEvo_material_1_id);
            if ((GStack_198.mEvo_material_1_count) <= (GVar7.mCount))
            {
                pUVar6 = UserInfo.Instance;
                GVar7 = pUVar6.GetItemObj(GStack_198.mEvo_material_2_id);
                if ((GStack_198.mEvo_material_2_count) <= (GVar7.mCount))
                {
                    pUVar6 = UserInfo.Instance;
                    iVar3 = pUVar6.GetGoodsCount(EGAME_GOODS_TYPE.GOLD);
                    iVar4 = this.GetPrice();
                    if ((iVar3) < (iVar4))
                    {
                        return eSTATE.NOT_ENOUGH_GOLD;
                    }
                    bVar1 = UIUtilityClass.IsEnoughSlot(1);
                    if (!(bVar1))
                    {
                        return eSTATE.NOT_ENOUGH_SLOT;
                    }
                    return eSTATE.CAN;
                }
            }
            UVar2 = eSTATE.NOT_ENOUGH_MATERIAL;
        }
        else
        {
            UVar2 = eSTATE.NOT_MAX;
        }
        return UVar2;
    }

    public void PressSkill()
    {
        if ((this.NPMPFDMFFAH) != (null))
        {
            this.NPMPFDMFFAH.Invoke();
            return;
        }
        return;
    }

    public void ReleaseSkill()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip);
        return;
    }

    public void SetButtonDimmed()
    {
        UI_Char_Evolution.eSTATE UVar1;
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.DNFLBBJKEIA;
        UVar1 = this.GetState();
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (UVar1) == (eSTATE.NOT_MAX));
        return;
    }

    public void SetMat()
    {
        TableManager pTVar1;
        string pSVar2;
        UILabel pUVar3;
        int local_1f4;
        ItemTableStr local_1f0;
        CharGradeTable GStack_1a0;
        CharacterTableStr GStack_120;

        pTVar1 = TableManager.Instance;
        GStack_120 = pTVar1.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar1 = TableManager.Instance;
        GStack_1a0 = pTVar1.GetCharGradeTable(GStack_120.mBorn_grade, GStack_120.mGrade, GStack_120.mAttackRangeTableID, GStack_120.mLegendType);
        pTVar1 = TableManager.Instance;
        local_1f0 = pTVar1.GetItemInfo(GStack_1a0.mEvo_material_1_id);
        pUVar3 = this.GGNOOIAMCLA.mLbNeedNum;
        local_1f4 = GStack_1a0.mEvo_material_1_count;
        pSVar2 = UtilityClass.StrFormat("/{0}", local_1f4);
        pUVar3.text = pSVar2;
        pUVar3 = this.GGNOOIAMCLA.mLbName;
        pTVar1 = TableManager.Instance;
        pSVar2 = UtilityClass.StrFormat("{0}_enter", local_1f0.mNameDescriptionIDStr);
        pSVar2 = pTVar1.GetDescription(pSVar2);
        pUVar3.text = pSVar2;

		var pUVar1 = UserInfo.Instance;
		var GVar2 = pUVar1.GetItemObj(local_1f0.mTableID);
		var x29_00 = GVar2.mCount;
		var pUVar7 = GGNOOIAMCLA.mLbCurNum_enough;
		var pSVar3 = Inlined.FUN_024e61d4(x29_00);
		pUVar7.text = pSVar3;
        pUVar7 = GGNOOIAMCLA.mLbCurNum_notEnough;
		pUVar7.text = pSVar3;
        pUVar7 = GGNOOIAMCLA.mLbCurNum_enough;
		UtilityClass.SetActiveSafe(pUVar7.gameObject, GStack_1a0.mEvo_material_1_count <= x29_00);
        pUVar7 = GGNOOIAMCLA.mLbCurNum_notEnough;
        UtilityClass.SetActiveSafe(pUVar7.gameObject, GStack_1a0.mEvo_material_1_count > x29_00);
		var stack38 = TableManager.Instance.GetItemInfo(GStack_1a0.mEvo_material_2_id);
		pUVar7 = NLPOBBCNCJI.mLbNeedNum;
		var pSVar6 = UtilityClass.StrFormat("/{0}", GStack_1a0.mEvo_material_2_count);
		pUVar7.text = pSVar6;
		pUVar7 = NLPOBBCNCJI.mLbName;
		pSVar3 = UtilityClass.StrFormat("{0}_enter", stack38.mNameDescriptionIDStr);
		pSVar3 = TableManager.Instance.GetDescription(pSVar3);
		pUVar7.text = pSVar3;
		var stack10 = TableManager.Instance.GetCommonRscInfo(stack38.mCommonRscTableId);
		var pUVar8 = NLPOBBCNCJI.mSpIcon;
		var LNEN = UIUtilityClass.LoadAtlas(stack10.mRsc1);
		pUVar8.atlas = LNEN;
		pUVar8.spriteName = stack10.mRsc1_Sprite;
		GVar2 = pUVar1.GetItemObj(stack38.mTableID);
		var x29_01 = GVar2.mCount;
        pUVar7 = NLPOBBCNCJI.mLbCurNum_enough;
        pSVar3 = Inlined.FUN_024e61d4(x29_01);
        pUVar7.text = pSVar3;
        pUVar7 = NLPOBBCNCJI.mLbCurNum_notEnough;
        pUVar7.text = pSVar3;
        pUVar7 = NLPOBBCNCJI.mLbCurNum_enough;
        UtilityClass.SetActiveSafe(pUVar7.gameObject, GStack_1a0.mEvo_material_2_count <= x29_01);
        pUVar7 = NLPOBBCNCJI.mLbCurNum_notEnough;
        UtilityClass.SetActiveSafe(pUVar7.gameObject, GStack_1a0.mEvo_material_2_count > x29_01);

        return;
    }

    public void SetPrice()
    {
        string LNENGBAHBKI;
        UILabel this_00;
        int local_24;

        this_00 = this.PMMGHCAMOFN;
        local_24 = this.GetPrice();
        LNENGBAHBKI = Inlined.FUN_024e6208(local_24, "N0");
        this_00.text = LNENGBAHBKI;
        return;
    }

    public void SetSkill(CharacterTableStr KEBIHCCLMBL, CharacterTableStr DFDMMNKELBO)
    {
        bool uVar4;
        string pSVar5;
        TableManager pTVar6;
        UISprite pUVar8;
        UILabel pUVar9;
        GameObject pGVar10;
        CharacterTableStr GStack_520;
        CharacterTableStr GStack_3f8;
        CharacterTableStr GStack_340;

        var auStack_160 = DFDMMNKELBO;
        var nextCharTable = auStack_160;
        var auStack_218 = KEBIHCCLMBL;
        GStack_3f8 = nextCharTable;
        GStack_340 = auStack_218;
        var NStack_288 = this.GetNewSkill(GStack_340, GStack_3f8);
        var skillTable_new = NStack_288;
		GStack_520 = nextCharTable;
        var NStack_468 = this.GetUpgradeSkill(GStack_520);
        var skillTable_upgrade = NStack_468;
		uVar4 = skillTable_new.HasValue;
        if (!uVar4)
        {
			uVar4 = skillTable_upgrade.HasValue;
            pGVar10 = this.NLGFHFKMGBL.mGo;
            if (!uVar4)
            {
                UtilityClass.SetActiveSafe(pGVar10, false);
                return;
            }
            UtilityClass.SetActiveSafe(pGVar10, true);
			var auStack_160_00 = skillTable_upgrade.Value;
            var GStack_a8 = auStack_160_00;
            pSVar5 = Inlined.FUN_01b28a60(GStack_a8, new());
            pUVar8 = this.NLGFHFKMGBL.mSpIcon;
            UIUtilityClass.SetSprite(pSVar5, pUVar8);
            pUVar9 = this.NLGFHFKMGBL.mLbInfo;
            pTVar6 = TableManager.Instance;
            pSVar5 = pTVar6.GetDescription("guardianmanage_0199_enter");
            pUVar9.text = pSVar5;
            this.NPMPFDMFFAH = () =>
            {
                SkillTableStr GStack_4c0;
                CharacterTableStr GStack_458;
                SkillTableStr GStack_3a0;
                CharacterTableStr GStack_338;

                var auStack_f8 = nextCharTable;
                var auStack_160 = skillTable_upgrade.Value;
                auStack_218 = nextCharTable;
                var auStack_280 = skillTable_upgrade.Value;
                GStack_338 = auStack_218;
                GStack_3a0 = auStack_280;
                this.GetSkillLevel(GStack_338, GStack_3a0);
                GStack_458 = auStack_f8;
                GStack_4c0 = auStack_160;
                this.ShowSkillTooltip(GStack_458, GStack_4c0, 0);
                return;
            };
        }
        else
        {
            pGVar10 = this.NLGFHFKMGBL.mGo;
            UtilityClass.SetActiveSafe(pGVar10, true);
			var auStack_160_00 = skillTable_new.Value;
            var GStack_a8 = auStack_160_00;
            pSVar5 = Inlined.FUN_01b28a60(GStack_a8, new());
            pUVar8 = this.NLGFHFKMGBL.mSpIcon;
            UIUtilityClass.SetSprite(pSVar5, pUVar8);
            pUVar9 = this.NLGFHFKMGBL.mLbInfo;
            pTVar6 = TableManager.Instance;
            pSVar5 = pTVar6.GetDescription("guardianmanage_0132_enter");
            pUVar9.text = pSVar5;
            this.NPMPFDMFFAH = () =>
            {
                SkillTableStr GStack_270;
                CharacterTableStr GStack_208;

                var auStack_e8 = nextCharTable;
                var auStack_150 = skillTable_new.Value;
                GStack_208 = auStack_e8;
                GStack_270 = auStack_150;
                this.ShowSkillTooltip(GStack_208, GStack_270, 0);
                return;
            };
        }
        return;
    }

    public void SetStatColor(CharacterTableStr INCOBEEFPFN, int LFCLOMCFHKF, CharacterTableStr IPFEBJIGHIO, int PIHMJNNFJLG, int ODIBFCIBNMM, int KDOKMHPKKFB)
    {
        int iVar1;
        int iVar2;
        UILabel pUVar3;
        Dictionary<ECHAR_STAT_TYPE, UILabel> pDVar4;

        iVar1 = INCOBEEFPFN.mID;
        var local_100 = UtilityClass.GetStat_Normal(iVar1, LFCLOMCFHKF, ODIBFCIBNMM, KDOKMHPKKFB);
        var local_1a0 = UtilityClass.GetStat_Normal(IPFEBJIGHIO.mID, PIHMJNNFJLG, ODIBFCIBNMM, KDOKMHPKKFB);
        pDVar4 = this.CJEEPMNKMMN.mDicStats;
        pUVar3 = pDVar4[ECHAR_STAT_TYPE.ATTACK];
        iVar1 = local_100.mAttackValue;
        iVar2 = local_1a0.mAttackValue;
        this.SetColor(pUVar3, iVar1, iVar2);
        pDVar4 = this.CJEEPMNKMMN.mDicStats;
        pUVar3 = pDVar4[ECHAR_STAT_TYPE.DEFENSE];
        iVar1 = local_100.mDefenseValue;
        iVar2 = local_1a0.mDefenseValue;
        this.SetColor(pUVar3, iVar1, iVar2);
        pDVar4 = this.CJEEPMNKMMN.mDicStats;
        pUVar3 = pDVar4[ECHAR_STAT_TYPE.COOP_ATTACK];
        iVar1 = local_100.mCoopAttackValue;
        iVar2 = local_1a0.mCoopAttackValue;
        this.SetColor(pUVar3, iVar1, iVar2);
        pDVar4 = this.CJEEPMNKMMN.mDicStats;
        pUVar3 = pDVar4[ECHAR_STAT_TYPE.HP];
        iVar1 = local_100.mHPValue;
        iVar2 = local_1a0.mHPValue;
        this.SetColor(pUVar3, iVar1, iVar2);
        pDVar4 = this.CJEEPMNKMMN.mDicStats;
        pUVar3 = pDVar4[ECHAR_STAT_TYPE.CRITICAL_HIT];
        iVar1 = local_100.mCriticalRate;
        iVar2 = local_1a0.mCriticalRate;
        this.SetColor(pUVar3, iVar1, iVar2);
        pDVar4 = this.CJEEPMNKMMN.mDicStats;
        pUVar3 = pDVar4[ECHAR_STAT_TYPE.CRITICAL_DAMAGE];
        iVar1 = local_100.mCriticalDamageRate;
        iVar2 = local_1a0.mCriticalDamageRate;
        this.SetColor(pUVar3, iVar1, iVar2);
        pDVar4 = this.CJEEPMNKMMN.mDicStats;
        pUVar3 = pDVar4[ECHAR_STAT_TYPE.SPELL_HIT];
        iVar1 = local_100.mSpellHitRate;
        iVar2 = local_1a0.mSpellHitRate;
        this.SetColor(pUVar3, iVar1, iVar2);
        pDVar4 = this.CJEEPMNKMMN.mDicStats;
        pUVar3 = pDVar4[ECHAR_STAT_TYPE.SPELL_RESISTANCE];
        iVar1 = local_100.mSpellResistanceRate;
        iVar2 = local_1a0.mSpellResistanceRate;
        this.SetColor(pUVar3, iVar1, iVar2);
        return;
    }

    public void SetStats(Stat MANPOHAALAB, CharacterTableStr DMKNENCCNBM, int ABHFMFJJJKM, int ODIBFCIBNMM, int KDOKMHPKKFB)
    {
        int ODPHBOANMFA;
        ObscuredInt value;
        int ABHFMFJJJKM_00;
        bool bVar2;
        int uVar3;
        string LNENGBAHBKI;
        GameObject pGVar5;
        UIGrid pUVar6;
        Star[] pUVar7;
        UISprite this_00;
        UIPlayTween pUVar8;
        UILabel this_01;
        Stat local_230;
        Stat local_210;
        Stat local_1f0;
        Stat local_1d0;
        Stat local_1b0;
        Stat local_190;
        Stat local_170;
        Stat local_150;
        Dictionary<ECHAR_STAT_TYPE, UILabel> local_130;
        UILabel pUStack_128;
        Star[] local_120;
        UIGrid pUStack_118;
        int local_64;

        local_64 = ABHFMFJJJKM;
        this_01 = MANPOHAALAB.mLbLv;
        LNENGBAHBKI = Inlined.FUN_024e61d4(local_64);
        this_01.text = LNENGBAHBKI;
        ABHFMFJJJKM_00 = local_64;
        ODPHBOANMFA = DMKNENCCNBM.mID;
        var local_108 = UtilityClass.GetStat_Normal(ODPHBOANMFA, ABHFMFJJJKM_00, ODIBFCIBNMM, KDOKMHPKKFB);
        pUStack_118 = MANPOHAALAB.mGridGrade;
        local_120 = MANPOHAALAB.mStars;
        pUStack_128 = MANPOHAALAB.mLbLv;
        local_130 = MANPOHAALAB.mDicStats;
        uVar3 = local_108.mAttackValue;
        local_150.mLbLv = pUStack_128;
        local_150.mDicStats = local_130;
        local_150.mGridGrade = pUStack_118;
        local_150.mStars = local_120;
        this.SetStat(local_150, ECHAR_STAT_TYPE.ATTACK, uVar3);
        local_170.mGridGrade = MANPOHAALAB.mGridGrade;
        local_170.mStars = MANPOHAALAB.mStars;
        local_170.mLbLv = MANPOHAALAB.mLbLv;
        local_170.mDicStats = MANPOHAALAB.mDicStats;
        uVar3 = local_108.mDefenseValue;
        this.SetStat(local_170, ECHAR_STAT_TYPE.DEFENSE, uVar3);
        local_190.mGridGrade = MANPOHAALAB.mGridGrade;
        local_190.mStars = MANPOHAALAB.mStars;
        local_190.mLbLv = MANPOHAALAB.mLbLv;
        local_190.mDicStats = MANPOHAALAB.mDicStats;
        uVar3 = local_108.mCoopAttackValue;
        this.SetStat(local_190, ECHAR_STAT_TYPE.COOP_ATTACK, uVar3);
        local_1b0.mGridGrade = MANPOHAALAB.mGridGrade;
        local_1b0.mStars = MANPOHAALAB.mStars;
        local_1b0.mLbLv = MANPOHAALAB.mLbLv;
        local_1b0.mDicStats = MANPOHAALAB.mDicStats;
        uVar3 = local_108.mHPValue;
        this.SetStat(local_1b0, ECHAR_STAT_TYPE.HP, uVar3);
        local_1d0.mGridGrade = MANPOHAALAB.mGridGrade;
        local_1d0.mStars = MANPOHAALAB.mStars;
        local_1d0.mLbLv = MANPOHAALAB.mLbLv;
        local_1d0.mDicStats = MANPOHAALAB.mDicStats;
        uVar3 = local_108.mCriticalRate;
        this.SetStat(local_1d0, ECHAR_STAT_TYPE.CRITICAL_HIT, uVar3);
        local_1f0.mGridGrade = MANPOHAALAB.mGridGrade;
        local_1f0.mStars = MANPOHAALAB.mStars;
        local_1f0.mLbLv = MANPOHAALAB.mLbLv;
        local_1f0.mDicStats = MANPOHAALAB.mDicStats;
        uVar3 = local_108.mCriticalDamageRate;
        this.SetStat(local_1f0, ECHAR_STAT_TYPE.CRITICAL_DAMAGE, uVar3);
        local_210.mGridGrade = MANPOHAALAB.mGridGrade;
        local_210.mStars = MANPOHAALAB.mStars;
        local_210.mLbLv = MANPOHAALAB.mLbLv;
        local_210.mDicStats = MANPOHAALAB.mDicStats;
        uVar3 = local_108.mSpellHitRate;
        this.SetStat(local_210, ECHAR_STAT_TYPE.SPELL_HIT, uVar3);
        local_230.mGridGrade = MANPOHAALAB.mGridGrade;
        local_230.mStars = MANPOHAALAB.mStars;
        local_230.mLbLv = MANPOHAALAB.mLbLv;
        local_230.mDicStats = MANPOHAALAB.mDicStats;
        uVar3 = local_108.mSpellResistanceRate;
        this.SetStat(local_230, ECHAR_STAT_TYPE.SPELL_RESISTANCE, uVar3);
        uVar3 = 0;
        do
        {
            if ((MANPOHAALAB.mStars.Length) <= (uVar3))
            {
                pUVar6 = MANPOHAALAB.mGridGrade;
                pUVar6.Reposition();
                return;
            }
            pUVar7 = MANPOHAALAB.mStars;
            this_00 = pUVar7[uVar3].mSp;
            pGVar5 = this_00.gameObject;
            var bVar1 = DMKNENCCNBM.mGrade;
            UtilityClass.SetActiveSafe(pGVar5, (uVar3) < (bVar1));
            pUVar7 = MANPOHAALAB.mStars;
            pUVar8 = pUVar7[uVar3].mEffect_ready.mPt;
            bVar2 = pUVar8 != null;
            if (bVar2)
            {
                pUVar7 = MANPOHAALAB.mStars;
                pUVar8 = pUVar7[uVar3].mEffect_ready.mPt;
                pGVar5 = pUVar8.gameObject;
                bVar1 = DMKNENCCNBM.mGrade;
                UtilityClass.SetActiveSafe(pGVar5, (uVar3) == ((bVar1) - (1)));
                pUVar7 = MANPOHAALAB.mStars;
                pUVar8 = pUVar7[uVar3].mEffect_ready.mPt;
                pUVar8.Play(true);
            }
            pUVar7 = MANPOHAALAB.mStars;
            pUVar8 = pUVar7[uVar3].mEffect_start.mPt;
            bVar2 = pUVar8 != null;
            if (bVar2)
            {
                pUVar7 = MANPOHAALAB.mStars;
                pUVar8 = pUVar7[uVar3].mEffect_start.mPt;
                pGVar5 = pUVar8.gameObject;
                UtilityClass.SetActiveSafe(pGVar5, false);
            }
            uVar3 = (uVar3) + (1);
        } while (true);
    }

    public void ShowMatTooltip(Transform OHJPMCMDAFE, ItemTableStr IEKHCBHNJPG)
    {
        UIManager this_00;
        UI_Popup_Material_Tooltip_Location this_01;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip_Location) as UI_Popup_Material_Tooltip_Location;
        this_01.Set_1(OHJPMCMDAFE, IEKHCBHNJPG.mNameStr, IEKHCBHNJPG.mDrop_infoStr);
        return;
    }

    public SkillTableStr? GetNewSkill(CharacterTableStr KEBIHCCLMBL, CharacterTableStr DFDMMNKELBO)
    {
        int iVar2;
        TableManager this_00;
        CharacterTableStr pGVar3;
        int index;
        int index_00;
        SkillInfoInCharacterTableStr GVar5;
        SkillInfoInCharacterTableStr GVar6;
        SkillTableStr GStack_130;

        pGVar3 = KEBIHCCLMBL;
        index = 0;
        do
        {
            iVar2 = DFDMMNKELBO.mSkillInfoList.Count;
            if ((iVar2) <= (index))
            {
                return null;
            }
            index_00 = 0;
            do
            {
                iVar2 = KEBIHCCLMBL.mSkillInfoList.Count;
                if ((iVar2) <= (index_00))
                {
                    this_00 = TableManager.Instance;
                    if ((DFDMMNKELBO.mSkillInfoList) != (null))
                    {
                        GVar5 = DFDMMNKELBO.mSkillInfoList[index];
                        if ((this_00) != (null))
                        {
                            GStack_130 = this_00.GetSkillTable(GVar5.mSkillTableID);
                            var auStack_c8 = GStack_130;
                            return Inlined.FUN_0240fd54(auStack_c8);
                        }
                    }
                }
                GVar5 = DFDMMNKELBO.mSkillInfoList[index];
                GVar6 = KEBIHCCLMBL.mSkillInfoList[index_00];
                //pGVar3 = CONCAT44(uVar4, GVar6._8_4_);
                index_00 = (index_00) + (1);
            } while ((GVar5.mSkillTableID) != (GVar6.mSkillTableID));
            index = (index) + (1);
        } while (true);
    }

    public int GetPrice()
    {
        TableManager pTVar1;
        CharGradeTable GStack_178;
        CharacterTableStr GStack_f8;

        pTVar1 = TableManager.Instance;
        GStack_f8 = pTVar1.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar1 = TableManager.Instance;
        GStack_178 = pTVar1.GetCharGradeTable(GStack_f8.mBorn_grade, GStack_f8.mGrade, GStack_f8.mAttackRangeTableID, GStack_f8.mLegendType);
        return GStack_178.mEvo_gold_price;
    }

    public SkillTableStr? GetUpgradeSkill(CharacterTableStr HPFPEOIINDC)
    {
        int iVar3;
        TableManager this_00;
        int index;
        SkillInfoInCharacterTableStr GVar5;
        SkillTableStr auStack_d0;
        SkillTableStr local_f0;

        index = 0;
        do
        {
            iVar3 = HPFPEOIINDC.mSkillInfoList.Count;
            if ((iVar3) <= (index))
            {
                return null;
            }
            this_00 = TableManager.Instance;
            GVar5 = HPFPEOIINDC.mSkillInfoList[index];
            auStack_d0 = this_00.GetSkillTable(GVar5.mSkillTableID);
            local_f0 = auStack_d0;
            index = (index) + (1);
        } while ((auStack_d0.mCharNeedGrade) != (HPFPEOIINDC.mGrade));
        auStack_d0 = local_f0;
        return Inlined.FUN_0240fd54(auStack_d0);
    }

    public void ReceiveEvolution(Dictionary<string, object> GDCDAPAAKAG)
    {
        int KLNBJIGCNCJ;
        bool bVar3;
        int iVar4;
        TableManager pTVar5;
        UserInfo pUVar6;
        ItemObj GVar7;
        Dictionary<string, object> pDVar8;
        GameInfo pPVar9;
        GameInfo this_00;
        bool uVar10;
        List<RewardItemObj.Item> this_01;
        int index;
        RewardItemObj GVar11;
        CharGradeTable GStack_408;

        pTVar5 = TableManager.Instance;
        var auStack_348 = pTVar5.GetCharacterTable(this.FHKHNNOKAMK.mID);
        pTVar5 = TableManager.Instance;
        GStack_408 = pTVar5.GetCharGradeTable(auStack_348.mBorn_grade, auStack_348.mGrade, auStack_348.mAttackRangeTableID, auStack_348.mLegendType);
        pUVar6 = UserInfo.Instance;
        GVar7 = pUVar6.GetItemObj(GStack_408.mEvo_material_1_id);
        pUVar6 = UserInfo.Instance;
        GVar7.mCount = GVar7.mCount - GStack_408.mEvo_material_1_count;
        pUVar6.UpdateItem(GVar7);
        pUVar6 = UserInfo.Instance;
        GVar7 = pUVar6.GetItemObj(GStack_408.mEvo_material_2_id);
        pUVar6 = UserInfo.Instance;
        GVar7.mCount = GVar7.mCount - GStack_408.mEvo_material_2_count;
        pUVar6.UpdateItem(GVar7);
        bVar3 = GDCDAPAAKAG.ContainsKey("char");
        if (!(bVar3))
        {
            return;
        }
        bVar3 = GDCDAPAAKAG.ContainsKey("evo_reward_item_obj");
        if (!(bVar3))
        {
            return;
        }
        pUVar6 = UserInfo.Instance;
        pDVar8 = GDCDAPAAKAG["char"] as Dictionary<string, object>;
        var auStack_348_00 = pUVar6.UpdateCharacter(pDVar8);
        KLNBJIGCNCJ = auStack_348_00.mID;
        pDVar8 = GDCDAPAAKAG["evo_reward_item_obj"] as Dictionary<string, object>;
        var auStack_210 = auStack_348_00;
        this.StartEffect(auStack_210, pDVar8);
        if ((pDVar8) != (null))
        {
            GVar11 = ServerObjectParser.ParseRewardItemObj(pDVar8, false);
            this_01 = GVar11.mReward_item_obj_list;
            index = 0;
            while (true)
            {
                iVar4 = this_01.Count;
                if ((iVar4) <= (index))
                {
                    break;
                }
                pUVar6 = UserInfo.Instance;
                var auStack_348_01 = this_01[index];
                var GStack_4c8_00 = auStack_348_01;
                pUVar6.AddNewChar(GStack_4c8_00.mCharObj);
                index = (index) + (1);
            }
        }
        pTVar5 = TableManager.Instance;
        if ((pTVar5) != (null))
        {
            auStack_348 = pTVar5.GetCharacterTable(KLNBJIGCNCJ);
            if ((auStack_348.mGrade) == (6))
            {
                pPVar9 = GameInfo.Instance;
                pPVar9.mIsOpenAwakenDungeon = true;
                bVar3 = EditorGameOption.IsValid_HiveModule;
                if (bVar3)
                {
                    MarketAnalytics.SendEvent(MarketAnalytics.Event.First_6_Revolution);
                    this_00 = GameInfo.Instance;
                    var auStack_348_02 = this_00.GetStageInProgress(0xb3);
                    var auStack_150 = auStack_348_02;
                    uVar10 = Inlined.FUN_01a269d0(auStack_150);
                    if (uVar10 && ((auStack_150.mRank) != (0)))
                    {
                        MarketAnalytics.SendEvent(MarketAnalytics.Event.All_Contents_Open);
                    }
                }
            }
            return;
        }
    }

    public void SetColor(UILabel EPJCBLKHBGN, int OGHMKNFCGFE, int FDOIJPENNCO)
    {
        int iVar1;
        string IBCMBJBAJOD;
        string pSVar2;

        iVar1 = ((FDOIJPENNCO) < (OGHMKNFCGFE)) ? 2 : 0;
        if ((OGHMKNFCGFE) < (FDOIJPENNCO))
        {
            iVar1 = 1;
        }
        if ((iVar1) == (2))
        {
            pSVar2 = this.BKDPCBLANHN;
        }
        else if (iVar1 == 1)
        {
            pSVar2 = this.KBBGLIBIACA;
        }
        else
        {
            if ((iVar1) != (0))
            {
                return;
            }
            pSVar2 = this.KODAMLLJOJH;
        }
        if ((EPJCBLKHBGN) != (null))
        {
            IBCMBJBAJOD = EPJCBLKHBGN.text;
            pSVar2 = UtilityClass.StrFormat_1("[{0}]{1}[-]", pSVar2, IBCMBJBAJOD);
            EPJCBLKHBGN.text = pSVar2;
            return;
        }
    }

    public void SetStat(Stat MANPOHAALAB, GameDefine.ECHAR_STAT_TYPE HFGKJGGEGHD, int GJFGDJHLAGM)
    {
        UILabel this_00;
        string LNENGBAHBKI;
        this_00 = MANPOHAALAB.mDicStats[HFGKJGGEGHD];
        LNENGBAHBKI = UIUtilityClass.GetDescription_StatValue(HFGKJGGEGHD, GJFGDJHLAGM);
        this_00.text = LNENGBAHBKI;
        return;
    }

    public int GetSkillLevel(CharacterTableStr HPFPEOIINDC, SkillTableStr MJKPKLFIFEJ)
    {
        int iVar1;
        int uVar3;
        int[] pIVar4;

        iVar1 = Inlined.FUN_01a258dc(HPFPEOIINDC);
        if ((0) < (iVar1))
        {
            uVar3 = 0;
            do
            {
                iVar1 = Inlined.FUN_01a259a0(HPFPEOIINDC, uVar3, out _);
                if ((MJKPKLFIFEJ.mTableID) == (iVar1))
                {
                    pIVar4 = this.FHKHNNOKAMK.mSkillLevels;
                    if ((uVar3) < (pIVar4.Length))
                    {
                        return pIVar4[uVar3];
                    }
                }
                uVar3 = (uVar3) + (1);
                iVar1 = Inlined.FUN_01a258dc(HPFPEOIINDC);
            } while ((uVar3) < (iVar1));
        }
        return 1;
    }

    public void ShowSkillTooltip(CharacterTableStr HPFPEOIINDC, SkillTableStr MJKPKLFIFEJ, int EEAKLCHELOB)
    {
        UIManager this_00;
        UI_Popup_Skill_Tooltip this_01;
        Transform pTVar4;
        Vector3 value;
        SkillTableStr GStack_2a0;
        CharacterTableStr GStack_238;

        this_00 = UIManager.Instance;
        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Skill_Tooltip) as UI_Popup_Skill_Tooltip;
        this_01.Init();
        pTVar4 = this_01.transform;
        pTVar4.parent = this.MGFFOECPGKJ;
        pTVar4 = this_01.transform;
        value = Vector3.zero;
        if ((pTVar4) != (null))
        {
            pTVar4.localPosition = value;
            var auStack_118 = HPFPEOIINDC;
            var sVar2 = HPFPEOIINDC.mAttackRangeTableID;
            var auStack_180 = MJKPKLFIFEJ;
            GStack_238 = auStack_118;
            GStack_2a0 = auStack_180;
            this_01.SetData_1(GStack_238, sVar2, GStack_2a0, 1);
            return;
        }
    }

    public void StartEffect(CharacterObj EANLOPNHBIE, Dictionary<string, object> NAGKEIFMGHE)
    {
        UIManager this_01;
        TableManager this_02;
        GameObject pGVar2;
        List<EventDelegate> GKMEFHBPPKM;
        Star[] pUVar3;
        UIPlayTween pUVar4;
        byte uVar5;
        ParticleSystem[] pPVar6;
        int uVar7;
        CharacterTableStr GStack_1c8;

        var auStack_110 = EANLOPNHBIE;
        var charObj = EANLOPNHBIE;
        var dicReward = NAGKEIFMGHE;
        this.APHKNKIECDM = true;
        this_01 = UIManager.Instance;
        this_01.CreateSubUI(UIManager.eSUB_UI.UI_Block);
        this_02 = TableManager.Instance;
        GStack_1c8 = this_02.GetCharacterTable(charObj.mID);
        pUVar3 = this.CJEEPMNKMMN.mStars;
        uVar5 = GStack_1c8.mGrade;
        pUVar4 = pUVar3[(uVar5) - (1)].mEffect_ready.mPt;
        pGVar2 = pUVar4.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pUVar3 = this.CJEEPMNKMMN.mStars;
        pUVar4 = pUVar3[(uVar5) - (1)].mEffect_start.mPt;
        pPVar6 = pUVar3[(uVar5) - (1)].mEffect_start.mPss;
        pGVar2 = pUVar4.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        pUVar4.Play(true);
        uVar7 = 0;
        while (true)
        {
            if ((pPVar6.Length) <= (uVar7))
            {
                break;
            }
            pPVar6[uVar7].Play();
            uVar7 = (uVar7) + (1);
        }
        SoundHelper.Play("se_ui_evolve_01", 60.0f);
        pGVar2 = this.NHIAEGBPANJ.gameObject;
        UtilityClass.SetActiveSafe(pGVar2, true);
        this.NHIAEGBPANJ.Play(true);
        GKMEFHBPPKM = this.NHIAEGBPANJ.onFinished;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            Dictionary<string, object> NAGKEIFMGHE;
            CharacterObj GStack_1b0;

            var auStack_f0 = charObj;
            NAGKEIFMGHE = dicReward;
            GStack_1b0 = auStack_f0;
            this.FinishEffect(GStack_1b0, NAGKEIFMGHE);
            return;
        });
        SoundHelper.Play("se_ui_evolve_02", 210.0f);
        return;
    }

    public void FinishEffect(CharacterObj EANLOPNHBIE, Dictionary<string, object> NAGKEIFMGHE)
    {
        UIManager pUVar3;
        UI_Char_Evolution_Finish this_01;
        UI_Char this_03;
        CharacterObj GStack_408;
        CharacterObj GStack_288;

        var dicReward = NAGKEIFMGHE;
        var auStack_108 = EANLOPNHBIE;
        var charObj = auStack_108;
        this.APHKNKIECDM = false;
        Time.timeScale = 1.0f;
        pUVar3 = UIManager.Instance;
        this_01 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Char_Evolution_Finish) as UI_Char_Evolution_Finish;
        var auStack_1c8 = charObj;
        GStack_288 = auStack_1c8;
        this_01.Init(GStack_288, () =>
        {
            TableManager pTVar2;
            string pSVar3;
            UIManager this_00;
            UI_Popup_Reward this_01;
            string GAFAKDPMIEG;
            RewardItemObj LDINNJBBFJJ;
            CharacterTableStr GStack_1d0;
            CharacterTableStr GStack_118;

            if ((dicReward) != (null))
            {
                LDINNJBBFJJ = ServerObjectParser.ParseRewardItemObj(dicReward, false);
                pTVar2 = TableManager.Instance;
                GStack_118 = pTVar2.GetCharacterTable(charObj.mID);
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("battleresult_0109");
                pSVar3 = UtilityClass.StrFormat(pSVar3, GStack_118.mGrade);
                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Reward) as UI_Popup_Reward;
                pTVar2 = TableManager.Instance;
                GAFAKDPMIEG = pTVar2.GetDescription("selectstage_0011");
                this_01.Init(GAFAKDPMIEG, pSVar3, LDINNJBBFJJ, null, 0, string.Empty);
                pTVar2 = TableManager.Instance;
                GStack_1d0 = pTVar2.GetCharacterTable(charObj.mID);
                if ((GStack_1d0.mGrade) == (6))
                {
                    Flag.IsEndEvolution = true;
                }
            }
            return;
        });
        pUVar3 = UIManager.Instance;
        this_03 = pUVar3.GetCurrentMainUI() as UI_Char;
        var auStack_348 = charObj;
        GStack_408 = auStack_348;
        this_03.Refresh(GStack_408, false);
        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Block);
        return;
    }
}