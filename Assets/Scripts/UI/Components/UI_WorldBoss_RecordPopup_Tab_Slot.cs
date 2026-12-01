using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

public class UI_WorldBoss_RecordPopup_Tab_Slot : MonoBehaviour
{
    public UI_WorldBoss_RecordPopup.Char _JBFPHIKECIF_k__BackingField;
    private List<Column> NHNLMOJBDEJ;
    private TweenTransform IOFNFBOPFJB;
    private UI_PortraitInfo LHALJGKIHAE;

    public struct Column
    {
        public GameObject mGoBackground;
        public UILabel mLbNormal;
        public UILabel mLbNo1;
    }

    public void Awake()
    {
        TweenTransform pTVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UI_PortraitInfo this_00;
        UILabel pUVar4;
        UILabel pUVar5;
        Column UStack_68;

        pTVar1 = this.GetComponent<TweenTransform>();
        this.IOFNFBOPFJB = pTVar1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Portrait/UI_PortraitInfo");
        pGVar3 = pTVar2.gameObject;
        this_00 = pGVar3.AddComponent<UI_PortraitInfo>();
        this.LHALJGKIHAE = this_00;
        this_00.Init();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Value1/Bg_Over");
        pGVar3 = pTVar2.gameObject;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Value1/Label_Normal");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Value1/Label_No1");
        UStack_68.mLbNo1 = pTVar2.GetComponent<UILabel>();
        UStack_68.mGoBackground = pGVar3;
        UStack_68.mLbNormal = pUVar4;
        this.NHNLMOJBDEJ.Add(UStack_68);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Value2/Bg_Over");
        pGVar3 = pTVar2.gameObject;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Value2/Label_Normal");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Value2/Label_No1");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        UStack_68.mGoBackground = pGVar3;
        UStack_68.mLbNormal = pUVar4;
        UStack_68.mLbNo1 = pUVar5;
        this.NHNLMOJBDEJ.Add(UStack_68);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Value3/Bg_Over");
        pGVar3 = pTVar2.gameObject;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Value3/Label_Normal");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Value3/Label_No1");
        pUVar5 = pTVar2.GetComponent<UILabel>();
        UStack_68.mGoBackground = pGVar3;
        UStack_68.mLbNormal = pUVar4;
        UStack_68.mLbNo1 = pUVar5;
        this.NHNLMOJBDEJ.Add(UStack_68);
        return;
    }

    public UI_WorldBoss_RecordPopup_Tab_Slot()
    {
        List<Column> this_00;

        this_00 = new();
        this.NHNLMOJBDEJ = this_00;
        return;
    }

    public void MovePos(Transform OHJPMCMDAFE, bool DEGGANFGBPI)
    {
        float fVar1;

        this.IOFNFBOPFJB.to = OHJPMCMDAFE;
        this.IOFNFBOPFJB.ResetToBeginning();
        this.IOFNFBOPFJB.PlayForward();
        fVar1 = 0.01f;
        if (!(DEGGANFGBPI))
        {
            fVar1 = 1.0f;
        }
        this.IOFNFBOPFJB.duration = fVar1;
        return;
    }

    public void SetBackground(int IDMNGAEOCBB)
    {
        int iVar1;
        int index;
        List<Column> this_00;
        Column UStack_68;

        index = 0;
        while (true)
        {
            iVar1 = this.NHNLMOJBDEJ.Count;
            this_00 = this.NHNLMOJBDEJ;
            if ((this_00) == (null))
            {
                break;
            }
            if ((iVar1) <= (index))
            {
                UStack_68 = this_00[IDMNGAEOCBB];
                UStack_68.mGoBackground.SetActive(true);
                return;
            }
            UStack_68 = this_00[index];
            UStack_68.mGoBackground.SetActive(false);
            index = (index) + (1);
        }
    }

    public void SetNo1(int IDMNGAEOCBB, bool CLKPBIDJEKB)
    {
        int iVar1;
        GameObject pGVar2;
        int index;
        List<Column> this_00;
        Column UStack_80;
        Column UStack_68;

        index = 0;
        while (true)
        {
            iVar1 = this.NHNLMOJBDEJ.Count;
            this_00 = this.NHNLMOJBDEJ;
            if ((iVar1) <= (index))
            {
                break;
            }
            UStack_68 = this_00[index];
            pGVar2 = UStack_68.mLbNormal.gameObject;
            pGVar2.SetActive(true);
            UStack_80 = this.NHNLMOJBDEJ[index];
            pGVar2 = UStack_80.mLbNo1.gameObject;
            pGVar2.SetActive(false);
            index = (index) + (1);
        }
        UStack_68 = this_00[IDMNGAEOCBB];
        pGVar2 = UStack_68.mLbNormal.gameObject;
        pGVar2.SetActive(!CLKPBIDJEKB);
        UStack_80 = this.NHNLMOJBDEJ[IDMNGAEOCBB];
        pGVar2 = UStack_80.mLbNo1.gameObject;
        pGVar2.SetActive(CLKPBIDJEKB);
        return;
    }

    public void SetData(UI_WorldBoss_RecordPopup.Char COGHNJFOMPJ)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        TableManager this_00;
        UI_PortraitInfo this_01;
        Column UStack_240;
        Column UStack_228;
        Column UStack_210;
        Column UStack_1f8;
        Column UStack_1e0;
        Column UStack_1c8;

        iVar1 = COGHNJFOMPJ.costume_id;
        iVar2 = COGHNJFOMPJ.to_damage;
        iVar3 = COGHNJFOMPJ.assist;
        iVar4 = COGHNJFOMPJ.char_id;
        iVar5 = COGHNJFOMPJ.level;
        this._JBFPHIKECIF_k__BackingField.heal = COGHNJFOMPJ.heal;
        this._JBFPHIKECIF_k__BackingField.costume_id = iVar1;
        this._JBFPHIKECIF_k__BackingField.to_damage = iVar2;
        this._JBFPHIKECIF_k__BackingField.assist = iVar3;
        this._JBFPHIKECIF_k__BackingField.char_id = iVar4;
        this._JBFPHIKECIF_k__BackingField.level = iVar5;
        var uVar11 = COGHNJFOMPJ.Equals(new UI_WorldBoss_RecordPopup.Char());
        if (!uVar11)
        {
            this_01 = this.LHALJGKIHAE;
            this_00 = TableManager.Instance;
            var auStack_f8 = this_00.GetCharacterTable(COGHNJFOMPJ.char_id);
            iVar1 = COGHNJFOMPJ.level;
            iVar2 = COGHNJFOMPJ.costume_id;
            var GStack_1b0 = auStack_f8;
            this_01.SetData_2(GStack_1b0, EPARTY_TYPE.USER, iVar1, iVar2);
            var pUVar14 = this.NHNLMOJBDEJ;
            UStack_1c8 = pUVar14[0];
            UStack_1e0.mLbNormal = UStack_1c8.mLbNormal;
            UStack_1e0.mGoBackground = UStack_1c8.mGoBackground;
            UStack_1e0.mLbNo1 = UStack_1c8.mLbNo1;
            this.SetText(UStack_1e0, COGHNJFOMPJ.to_damage);
            pUVar14 = this.NHNLMOJBDEJ;
            UStack_1f8 = pUVar14[1];
            UStack_210.mLbNormal = UStack_1f8.mLbNormal;
            UStack_210.mGoBackground = UStack_1f8.mGoBackground;
            UStack_210.mLbNo1 = UStack_1f8.mLbNo1;
            this.SetText(UStack_210, COGHNJFOMPJ.assist);
            pUVar14 = this.NHNLMOJBDEJ;
            UStack_228 = pUVar14[2];
            UStack_240.mLbNormal = UStack_228.mLbNormal;
            UStack_240.mGoBackground = UStack_228.mGoBackground;
            UStack_240.mLbNo1 = UStack_228.mLbNo1;
            this.SetText(UStack_240, COGHNJFOMPJ.heal);
        }
        return;
    }

    public void SetText(Column BAECHAPIMFI, float FFKGAOKGKID)
    {
        string pSVar1;
        UILabel pUVar2;
        float fStack_34;
        fStack_34 = FFKGAOKGKID;
        pUVar2 = BAECHAPIMFI.mLbNo1;
        pSVar1 = Inlined.FUN_0120842c(fStack_34, "N0");
        pUVar2.text = pSVar1;
        pUVar2 = BAECHAPIMFI.mLbNormal;
        pSVar1 = Inlined.FUN_0120842c(fStack_34, "N0");
        pUVar2.text = pSVar1;
        return;
    }
}