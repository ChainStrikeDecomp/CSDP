using Kino;
using System;
using System.Collections.Generic;
using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Collection_Story_Popup : BaseSubUI
{
    private UISprite OIKFGFLMBJM;
    private UILabel CIHCEMCJGFE;
    private UILabel DLNKFFJECAG;
    private UILabel LKAFHGLEGJF;

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickClose();
        return;
    }

    public void ClickClose()
    {
        bool bVar2;
        UIManager pUVar3;
        UI_Collection_Info_Popup this_00;

        pUVar3 = UIManager.Instance;
        pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Collection_Story_Popup);
        pUVar3 = UIManager.Instance;
        this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup) as UI_Collection_Info_Popup;
        bVar2 = this_00 != null;
        if (!(bVar2))
        {
            return;
        }
        if ((this_00) != (null))
        {
            this_00.Resume3DCharAni();
            return;
        }
    }

    public new void OnDestroy()
    {
        bool bVar1;
        UIManager pUVar2;
        UI_Collection_Info_Popup x;
        SystemOption this_00;
        UICamera this_01;
        GameObject this_02;

        pUVar2 = UIManager.Instance;
        x = pUVar2.GetSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup) as UI_Collection_Info_Popup;
        bVar1 = x != null;
        if (bVar1)
        {
            this_00 = SystemOption.Instance;
            bVar1 = this_00.IsEnableBloom();
            if (bVar1)
            {
                pUVar2 = UIManager.Instance;
                this_01 = pUVar2.mUiCamera;
                this_02 = this_01.gameObject;
                this_02.AddComponent<Bloom>();
                return;
            }
        }
        return;
    }

    public new void Awake()
    {
        bool bVar2;
        Transform pTVar3;
        UISprite pUVar4;
        UILabel pUVar5;
        UIButton pUVar6;
        UIManager pUVar7;
        UI_Collection_Info_Popup this_01;
        SystemOption this_02;
        UICamera this_03;
        GameObject this_04;
        Bloom obj;

        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Character");
        pUVar4 = pTVar3.GetComponent<UISprite>();
        this.OIKFGFLMBJM = pUVar4;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Group_Text/UI_Collection_Story_Popup_Label_Name");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        this.CIHCEMCJGFE = pUVar5;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Group_Text/UI_Collection_Story_Popup_Label_Sub");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        this.DLNKFFJECAG = pUVar5;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Base/Group_Text/UI_Collection_Story_Popup_Label_Description");
        pUVar5 = pTVar3.GetComponent<UILabel>();
        this.LKAFHGLEGJF = pUVar5;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("UI_Collection_Story_Popup_Btn_Exit");
        pUVar6 = pTVar3.GetComponent<UIButton>();
        EventDelegate.Set(pUVar6.onClick, () =>
        {
            bool bVar2;
            UIManager pUVar3;
            UI_Collection_Info_Popup this_00;

            pUVar3 = UIManager.Instance;
            pUVar3.DeleteSubUI(UIManager.eSUB_UI.UI_Collection_Story_Popup);
            pUVar3 = UIManager.Instance;
            this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup) as UI_Collection_Info_Popup;
            bVar2 = this_00 != null;
            if (!(bVar2))
            {
                return;
            }
            if ((this_00) != (null))
            {
                this_00.Resume3DCharAni();
                return;
            }
        });
        pUVar7 = UIManager.Instance;
        this_01 = pUVar7.GetSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup) as UI_Collection_Info_Popup;
        bVar2 = this_01 != null;
        if (bVar2)
        {
            this_01.Pause3DCharAni();
            this_02 = SystemOption.Instance;
            bVar2 = this_02.IsEnableBloom();
            if (bVar2)
            {
                pUVar7 = UIManager.Instance;
                this_03 = pUVar7.mUiCamera;
                this_04 = this_03.gameObject;
                if ((this_04) != (null))
                {
                    obj = this_04.GetComponent<Bloom>();
                    GameObject.Destroy(obj);
                    return;
                }
            }
        }
        return;
    }

    public void Init(Vector3 LBIEJNHOAKH, int BPFMJAGIOGM)
    {
        int BNIBFABJFMI;
        Transform this_00;
        Transform pTVar1;
        TableManager pTVar2;
        UISprite AFGHGGHIJIN;
        Vector3 VVar3;
        Vector3 other;
        CharRscTableStr GStack_258;
        CharacterTableStr GStack_1d0;
        Vector3 VStack_118;
        CharacterTableStr GStack_108;

        other.x = LBIEJNHOAKH.x;
        GStack_108 = new();
        this_00 = this.transform;
        pTVar1 = this.transform;
        VVar3 = pTVar1.localPosition;
        other.y = VVar3.y;
        pTVar1 = this.transform;
        VVar3 = pTVar1.localPosition;
        other.z = VVar3.z;
        VStack_118 = new(other.x, other.y, other.z);
        VVar3 = VStack_118;
        this_00.localPosition = VVar3;
        pTVar2 = TableManager.Instance;
        GStack_1d0 = pTVar2.GetCharacterTable(BPFMJAGIOGM);
        GStack_108 = GStack_1d0;
        pTVar2 = TableManager.Instance;
        BNIBFABJFMI = Inlined.FUN_01a25718(GStack_108);
        GStack_258 = pTVar2.GetCharResourceTable(BNIBFABJFMI);
        AFGHGGHIJIN = this.OIKFGFLMBJM;
        UIUtilityClass.SetSprite(GStack_258.mPortraitCollectionCharStory, AFGHGGHIJIN);
        this.CIHCEMCJGFE.text = GStack_108.mCharNameStr;
        this.DLNKFFJECAG.text = GStack_108.mCharInfoStr;
        this.LKAFHGLEGJF.text = GStack_108.mCollectionCharStoryDescStr;
        return;
    }
}