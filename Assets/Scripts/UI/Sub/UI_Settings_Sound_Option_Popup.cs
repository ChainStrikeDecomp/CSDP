using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Settings_Sound_Option_Popup : BaseSubUI
{
    private UISlider FBIEGIPBODI;
    private UISlider CIHLMKBENPP;

    public override void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        UISlider pUVar6;
        Callback pEVar7;
        UIButton this_00;
        List<EventDelegate> pLVar8;
        float fVar9;

        base.Awake();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Title/Label_Title");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_077");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Slider_Bar");
        pUVar6 = pTVar2.GetComponent<UISlider>();
        this.FBIEGIPBODI = pUVar6;
        fVar9 = SoundHelper.GetVolumeBg();
        pUVar6.value = fVar9;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Background/Icon/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battle0022");
        pUVar3.text = pSVar5;
        pLVar8 = this.FBIEGIPBODI.onChange;
        EventDelegate.Set(pLVar8, () =>
        {
            bool bVar1;
            TableManager this_00;
            UISlider this_01;
            float NHNKIBAMAFI;

            this_00 = TableManager.Instance;
            bVar1 = this_00.IsBlockedFunctionControl("sound");
            this_01 = this.FBIEGIPBODI;
            if (bVar1)
            {
                this_01.value = 0.0f;
                return;
            }
            NHNKIBAMAFI = this_01.value;
            SoundHelper.SetVolumeBg(NHNKIBAMAFI);
            return;
        });
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Effect/Slider_Bar");
        pUVar6 = pTVar2.GetComponent<UISlider>();
        this.CIHLMKBENPP = pUVar6;
        fVar9 = SoundHelper.GetVolumeFx();
        pUVar6.value = fVar9;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Effect/Icon/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battle0023");
        pUVar3.text = pSVar5;
        pLVar8 = this.CIHLMKBENPP.onChange;
        EventDelegate.Set(pLVar8, () =>
        {
            bool bVar1;
            TableManager this_00;
            UISlider this_01;
            float NHNKIBAMAFI;

            this_00 = TableManager.Instance;
            bVar1 = this_00.IsBlockedFunctionControl("sound");
            this_01 = this.FBIEGIPBODI;
            if (bVar1)
            {
                this_01.value = 0.0f;
                return;
            }
            NHNKIBAMAFI = this_01.value;
            SoundHelper.SetVolumeFx(NHNKIBAMAFI);
            return;
        });
        pTVar4 = TableManager.Instance;
        bVar1 = pTVar4.IsBlockedFunctionControl("sound");
        if (bVar1)
        {
            this.FBIEGIPBODI.value = 0.0f;
            this.CIHLMKBENPP.value = 0.0f;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Ok");
        this_00 = pTVar2.GetComponent<UIButton>();
        pLVar8 = this_00.onClick;
        EventDelegate.Add(pLVar8, this.ClickOk);
        pTVar2 = this_00.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0001");
        pUVar3.text = pSVar5;
        return;
    }

    public void ClickOk()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Sound_Option_Popup);
        return;
    }

}