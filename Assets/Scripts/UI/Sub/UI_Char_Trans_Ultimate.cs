using System;
using UnityEngine;

public class UI_Char_Trans_Ultimate : BaseSubUI
{
    private UI_PortraitInfo LHALJGKIHAE;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private UILabel EELCOFBAMOL;
    private UILabel ONEMJEMEHBD;
    private GameObject GEHGJONFBOD;
    private UISprite EGOILMGHPNI;
    private UIEventTrigger DJPACCILBLH;
    private Transform MGFFOECPGKJ;
    private GameObject ECIECMIDCCO;
    private UI_Char_Enchant_MatSlot BIEPMBNKOLB;
    private UI_Char_Trans_List OKJNIBNOIEH;
    private Material GGNOOIAMCLA;
    private Material NLPOBBCNCJI;
    private UILabel PMMGHCAMOFN;
    private UIButton PJHDLCGEPLD;
    private GameObject HLHFFILNJLI;
    private Effect MOLCDOICJMO;
    private bool APHKNKIECDM;

    internal void OffSlotActivation()
    {
        throw new NotImplementedException();
    }

    public struct Material
    {
        public UISprite mSpIcon;
        public UILabel mLbNeedNum;
        public UILabel mLbCurNum_enough;
        public UILabel mLbCurNum_notEnough;
        public UILabel mLbName;
        public Transform mTrPos;
        public UIEventTrigger mEt;
    }

    public struct Effect
    {
        public ParticleSystem[] mPss;
        public UIPlayTween mPt;
        public TweenAlpha mTa;
    }

    public override void Awake()
    {
        byte bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UI_PortraitInfo this_00;
        UILabel pUVar4;
        UISprite pUVar5;
        UIEventTrigger this_01;
        UI_Char_Enchant_MatSlot pUVar6;
        UIManager this_03;
        UI_Char_Trans_List this_04;
        TableManager pTVar8;
        string pSVar9;

        base.Awake();
        pTVar2 = this.LOOBBJGDEEF.Find("Slot/Common_CharacterInfo");
        pGVar3 = pTVar2.gameObject;
        this_00 = pGVar3.AddComponent<UI_PortraitInfo>();
        this.LHALJGKIHAE = this_00;
        this_00.Init();
        pTVar2 = this.LOOBBJGDEEF.Find("Group_Level/Label_Level/Label_data");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.EELCOFBAMOL = pUVar4;
        pTVar2 = this.LOOBBJGDEEF.Find("Group_Level/Label_Level/Label_data_Next");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.ONEMJEMEHBD = pUVar4;
        pTVar2 = this.LOOBBJGDEEF.Find("Group_RelicOpen/Slot_Get_Skill");
        pGVar3 = pTVar2.gameObject;
        this.GEHGJONFBOD = pGVar3;
        pTVar2 = pGVar3.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo/Portrait");
        pUVar5 = pTVar2.GetComponent<UISprite>();
        this.EGOILMGHPNI = pUVar5;
        pTVar2 = this.GEHGJONFBOD.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo");
        this_01 = pTVar2.GetComponent<UIEventTrigger>();
        this.DJPACCILBLH = this_01;
        pTVar2 = this_01.transform;
        pTVar2 = pTVar2.Find("Tooltip_Position");
        this.MGFFOECPGKJ = pTVar2;
        pTVar2 = this.LOOBBJGDEEF.Find("Group_RelicOpen/Slot_Ability");
        pGVar3 = pTVar2.gameObject;
        this.ECIECMIDCCO = pGVar3;
        pTVar2 = this.LOOBBJGDEEF.Find("Group_material/Slot1");
        pGVar3 = pTVar2.gameObject;
        pUVar6 = pGVar3.AddComponent<UI_Char_Enchant_MatSlot>();
        this.BIEPMBNKOLB = pUVar6;
        pUVar6.Init(ShowSelectedMatList, SetNextInfo);
        this_03 = UIManager.Instance;
        this_04 = this_03.CreateSubUI(UIManager.eSUB_UI.UI_Char_Trans_List) as UI_Char_Trans_List;
        this.OKJNIBNOIEH = this_04;
        pUVar6 = this.BIEPMBNKOLB;
        this_04.Init(pUVar6, SetNextInfo, UI_Char_Trans_List.eTYPE.ULTIMATE);
        pTVar2 = this.OKJNIBNOIEH.transform;
        var pMVar10 = this.LOOBBJGDEEF;
        pTVar2.parent = pMVar10;
        this.InitMats();
        pTVar2 = this.LOOBBJGDEEF.Find("Group_Cost/Label_Cost");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.PMMGHCAMOFN = pUVar4;
        this.InitUltimateBt();
        this.InitEffect();
        this.InitHelp();
        pTVar2 = this.LOOBBJGDEEF.Find("Slot/Frame_Legend");
        pGVar3 = pTVar2.gameObject;
        pGVar3.SetActive(true);
        pTVar2 = this.LOOBBJGDEEF.Find("Group_Level/Label_Level");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0125");
        pUVar4.text = pSVar9;
        pTVar2 = this.LOOBBJGDEEF.Find("Group_RelicOpen/Slot_Level_Up/Label_Name");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("guardianmanage_0259");
        pUVar4.text = pSVar9;
        if ((this.LOOBBJGDEEF) != (null))
        {
            pTVar2 = this.LOOBBJGDEEF.Find("Group_RelicOpen/Slot_Get_Skill/Label_Name");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("guardianmanage_0161_1");
            pUVar4.text = pSVar9;
            pTVar2 = this.LOOBBJGDEEF.Find("Group_RelicOpen/Slot_Ability/Label_Ability");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("guardianmanage_0054_1");
            pUVar4.text = pSVar9;
            if ((this.LOOBBJGDEEF) != (null))
            {
                pTVar2 = this.LOOBBJGDEEF.Find("Group_Cost/Btn_Evolution/Label_Evolution");
                pUVar4 = pTVar2.GetComponent<UILabel>();
                pTVar8 = TableManager.Instance;
                if ((pTVar8) != (null))
                {
                    pSVar9 = pTVar8.GetDescription("guardianmanage_0202_1");
                    if ((pUVar4) != (null))
                    {
                        pUVar4.text = pSVar9;
                        return;
                    }
                }
            }
        }
    }

    private void ShowSelectedMatList()
    {
        throw new NotImplementedException();
    }

    private void SetNextInfo()
    {
        throw new NotImplementedException();
    }

    private void InitMats()
    {
        throw new NotImplementedException();
    }

    private void InitUltimateBt()
    {
        throw new NotImplementedException();
    }

    private void InitEffect()
    {
        throw new NotImplementedException();
    }

    private void InitHelp()
    {
        throw new NotImplementedException();
    }

    public new void OnDestroy()
    {
        bool bVar1;
        GameObject obj;
        UI_Char_Trans_List x;

        x = this.OKJNIBNOIEH;
        bVar1 = x != null;
        if (bVar1)
        {
            obj = this.OKJNIBNOIEH.gameObject;
            GameObject.DestroyImmediate(obj);
            return;
        }
        return;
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
}