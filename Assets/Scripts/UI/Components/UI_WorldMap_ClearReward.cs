using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_WorldMap_ClearReward : MonoBehaviour
{
    private UISprite PHLKOKIHKLC;
    private UIProgressBar MBHCEFCIDOL;
    private UILabel JNJHONPEEPC;
    private GameObject JJBEGHDKADI;
    private UIButton PLMGLMGOCNB;
    private UILabel GFGAADFGLEE;
    private UIPlayTween DMEIKBMANDK;
    private UIToggle IFCAJIIDHPM;

    public void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UISprite pUVar5;
        UIProgressBar pUVar6;
        GameObject pGVar7;
        UIButton pUVar8;
        UIToggle this_00;
        List<EventDelegate> pLVar10;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Clear_Reward_Item/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("scenario_sclass_reward2");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Bar/Label_Reward");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("scenario_sclass_reward1");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Box_Event/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("scenario_sclass_reward1");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Clear_Reward_Icon/Background");
        pUVar5 = pTVar1.GetComponent<UISprite>();
        this.PHLKOKIHKLC = pUVar5;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Gauge_Base/Guage");
        pUVar6 = pTVar1.GetComponent<UIProgressBar>();
        this.MBHCEFCIDOL = pUVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Gauge_Base/Label_Score");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.JNJHONPEEPC = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Gauge_Base/Sprite");
        pGVar7 = pTVar1.gameObject;
        this.JJBEGHDKADI = pGVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Box_Event/Label_Description");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.GFGAADFGLEE = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Box_Event");
        var pUVar6_1 = pTVar1.GetComponent<UIPlayTween>();
        this.DMEIKBMANDK = pUVar6_1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Clear_Reward_Item");
        pUVar8 = pTVar1.GetComponent<UIButton>();
        this.PLMGLMGOCNB = pUVar8;
        pLVar10 = pUVar8.onClick;
        EventDelegate.Set(pLVar10, this.ClickGet);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Clear_Reward_Icon");
        this_00 = pTVar1.GetComponent<UIToggle>();
        this.IFCAJIIDHPM = this_00;
        this_00.Set(false, true);
        pLVar10 = this.IFCAJIIDHPM.onChange;
        EventDelegate.Set(pLVar10, () =>
        {
            bool ELPCBILDDOO;

            ELPCBILDDOO = this.IFCAJIIDHPM.value;
            this.ClickTooltip(ELPCBILDDOO);
            return;
        });
        return;
    }

    public void ClickGet()
    {
        ComplexType GVar1;
        object this_00;
        GameInfo this_01;
        NetworkManager this_02;
        HttpData_GetDungeonSRankReward BMNGCPCMGPJ;

        this_01 = GameInfo.Instance;
        GVar1 = this_01.CurrentComplex;
        this_02 = NetworkManager.Instance;
        BMNGCPCMGPJ = new(GVar1);
        // GVar1
        this_02.SendPacket<HttpData_GetDungeonSRankReward>(BMNGCPCMGPJ, UI_WorldMap_ClearReward_c_DisplayClass17_0__ClickGet_b__0, true);
        return;
    }

    public void Refresh()
    {
        bool bVar1;
        int uVar2;
        int iVar3;
        GameObject pGVar4;
        string LNENGBAHBKI;
        GameObject this_00;
        UISprite this_01;
        UIProgressBar this_02;
        UILabel this_03;
        UILabel this_04;
        UIToggle this_05;

        bVar1 = this.GotReward();
        if (bVar1)
        {
            pGVar4 = this.gameObject;
            bVar1 = false;
        }
        else
        {
            this_01 = this.PHLKOKIHKLC;
            this_01.spriteName = this.GetSpriteName();
            this_02 = this.MBHCEFCIDOL;
            uVar2 = this.GetSRankCount();
            iVar3 = this.GetNeedCount();
            this_02.value = (uVar2) / ((float)iVar3);
            this_03 = this.JNJHONPEEPC;
            this_03.text = this.GetProgressText();
            this_04 = this.GFGAADFGLEE;
            LNENGBAHBKI = this.GetTooltipText();
            this_04.text = LNENGBAHBKI;
            this_05 = this.IFCAJIIDHPM;
            this_05.value = false;
            pGVar4 = this.JJBEGHDKADI;
            uVar2 = this.GetNeedCount();
            iVar3 = this.GetSRankCount();
            pGVar4.SetActive((uVar2) <= (iVar3));
            this_00 = this.PLMGLMGOCNB.gameObject;
            uVar2 = this.GetNeedCount();
            iVar3 = this.GetSRankCount();
            this_00.SetActive((uVar2) <= (iVar3));
            pGVar4 = this.DMEIKBMANDK.gameObject;
            pGVar4.SetActive(false);
            pGVar4 = this.gameObject;
            bVar1 = true;
        }
        pGVar4.SetActive(bVar1);
        return;
    }
}