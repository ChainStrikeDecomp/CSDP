using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Char_Trans_Legend : BaseSubUI
{
    private UI_PortraitInfo LHALJGKIHAE;
    private UI_Char_Enchant_MatSlot BIEPMBNKOLB;
    private UILabel PMMGHCAMOFN;
    private Effect MOLCDOICJMO;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private UI_Char_Trans_List OKJNIBNOIEH;
    private GameObject DNFLBBJKEIA;
    private GameObject EJOBJHPGAKJ;
    private GameObject BEGLGMGFPKJ;
    private UILabel EELCOFBAMOL;
    private UILabel ONEMJEMEHBD;
    private bool APHKNKIECDM;
    private GameObject BOJEDACNLGE;
    private Material BCGEIILAKCJ;

    internal void OffSlotActivation()
    {
        throw new NotImplementedException();
    }

    public struct Effect
    {
        public ParticleSystem[] mPss;
        public UIPlayTween mPt;
        public TweenAlpha mTa;
    }

    public struct Material
    {
        public UISprite mSpIcon;
        public UILabel mLbNeedNum;
        public UILabel mLbCurNum_enough;
        public UILabel mLbCurNum_notEnough;
        public UILabel mLbName;
        public Transform mTrPos;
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

    public override void Awake()
    {
        Transform pTVar2;
        GameObject pGVar3;
        UI_PortraitInfo this_00;
        UIButton pUVar4;
        ParticleSystem[] pSVar5;
        TweenAlpha pTVar6;
        UI_Char_Enchant_MatSlot pUVar8;
        UILabel pUVar10;
        TableManager pTVar11;
        string pSVar12;
        UIManager this_02;
        UI_Char_Trans_List this_03;
        UIPlayTween pUVar15;
        int uVar17;
        long lVar18;

        base.Awake();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_material/Btn_Slot1/Item/Skill");
        UIUtilityClass.SetTextImageSprite_1(pTVar2);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Slot/Common_CharacterInfo");
        pGVar3 = pTVar2.gameObject;
        this_00 = pGVar3.AddComponent<UI_PortraitInfo>();
        this.LHALJGKIHAE = this_00;
        this_00.Init();
        this.MOLCDOICJMO.mPt = null;
        this.MOLCDOICJMO.mTa = null;
        this.MOLCDOICJMO.mPss = null;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Level/Trans_Play");
        var pUVar4_tw = pTVar2.GetComponent<UIPlayTween>();
        this.MOLCDOICJMO.mPt = pUVar4_tw;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Level/Trans_Play");
        pSVar5 = pTVar2.GetComponentsInChildren<ParticleSystem>(true);
        pUVar15 = this.MOLCDOICJMO.mPt;
        this.MOLCDOICJMO.mPss = pSVar5;
        pGVar3 = pUVar15.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Level/Trans_Play/SunBurst 4");
        pTVar6 = pTVar2.GetComponent<TweenAlpha>();
        pUVar15 = this.MOLCDOICJMO.mPt;
        this.MOLCDOICJMO.mTa = pTVar6;
        var pSVar5_tw = pUVar15.GetComponentsInChildren<UITweener>(true);
        uVar17 = 0;
        while (true)
        {
            if ((pSVar5_tw.Length) <= (uVar17))
            {
                break;
            }
            lVar18 = uVar17;
            uVar17 = (uVar17) + (1);
            pSVar5_tw[lVar18].ignoreTimeScale = false;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_material/Btn_Slot1");
        pGVar3 = pTVar2.gameObject;
        pUVar8 = pGVar3.AddComponent<UI_Char_Enchant_MatSlot>();
        this.BIEPMBNKOLB = pUVar8;
        pUVar8.Init(ShowSelectedMatList, SetNextInfo);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Cost/Label_Cost");
        pUVar10 = pTVar2.GetComponent<UILabel>();
        this.PMMGHCAMOFN = pUVar10;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Cost/Btn_Enchant/Label_Enchant");
        pUVar10 = pTVar2.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("guardianmanage_0202");
        pUVar10.text = pSVar12;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Cost/Btn_Enchant");
        pUVar4 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar4.onClick, ClickTrans);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Cost/Btn_Enchant/Dimd");
        pGVar3 = pTVar2.gameObject;
        this.DNFLBBJKEIA = pGVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Level/Btn_guide");
        pUVar4 = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar4.onClick, () =>
        {
            UIManager this_00;
            UI_Settings_Help this_01;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
            this_01.Init(0x271c8, false, null);
            return;
        });
        this_02 = UIManager.Instance;
        this_03 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Char_Trans_List) as UI_Char_Trans_List;
        this.OKJNIBNOIEH = this_03;
        pUVar8 = this.BIEPMBNKOLB;
        this_03.Init(pUVar8, SetNextInfo, UI_Char_Trans_List.eTYPE.LEGEND);
        pTVar2 = this.OKJNIBNOIEH.transform;
        pTVar2.parent = this.LOOBBJGDEEF;
        pGVar3 = this.OKJNIBNOIEH.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Level/Label_Level");
        pUVar10 = pTVar2.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("guardianmanage_0125");
        pUVar10.text = pSVar12;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_RelicOpen/Slot_Relic/Label_Name");
        pUVar10 = pTVar2.GetComponent<UILabel>();
        pTVar11 = TableManager.Instance;
        pSVar12 = pTVar11.GetDescription("guardianmanage_0200_enter");
        pUVar10.text = pSVar12;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_RelicOpen");
        pGVar3 = pTVar2.gameObject;
        this.EJOBJHPGAKJ = pGVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Trans1");
        pGVar3 = pTVar2.gameObject;
        this.BEGLGMGFPKJ = pGVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Level/Label_Level/Label_data");
        pUVar10 = pTVar2.GetComponent<UILabel>();
        this.EELCOFBAMOL = pUVar10;
        pTVar2 = this.transform;
        if ((pTVar2) != (null))
        {
            pTVar2 = pTVar2.Find("Group_Level/Label_Level/Label_data_Next");
            pUVar10 = pTVar2.GetComponent<UILabel>();
            this.ONEMJEMEHBD = pUVar10;
            pTVar2 = this.BEGLGMGFPKJ.transform;
            pTVar2 = pTVar2.Find("Slot_Relic/Label_Name");
            if ((pTVar2) != (null))
            {
                pUVar10 = pTVar2.GetComponent<UILabel>();
                pTVar11 = TableManager.Instance;
                var method_00 = pTVar11.GetDescription("guardianmanage_0259");
                if ((pUVar10) != (null))
                {
                    pUVar10.text = method_00;
                    this.InitMats();
                    return;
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

    private void ClickTrans()
    {
        throw new NotImplementedException();
    }
}