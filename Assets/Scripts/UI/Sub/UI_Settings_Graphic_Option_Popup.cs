using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UPSceneManager;

[CanBack]
public class UI_Settings_Graphic_Option_Popup : BaseSubUI
{
    private bool BBFJAHPHKLF;
    private bool IPJMNOBJBAJ;
    private UIToggle JLFNKLBDMFL;
    private UIToggle IFAELEEPCGM;
    private UIToggle AGGENEFFFBH;
    private UIToggle HODBMFJLECF;
    private UIToggle BLPDMGCEKBE;
    private UIToggle PDMFLNBGBBM;
    private UIToggle NGJCPBOAHAD;
    private UIToggle JDMKHNHLHAC;
    private UIToggle MPOBIDFCDII;
    private UIToggle CIFFIAGKLHB;
    private UIToggle LGECANLMGEP;
    private UIToggle BGNBDKMODFD;
    private UIToggle JFPIBLGPCCF;

    public override void Awake()
    {
        Transform pTVar1;
        UIButton pUVar2;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        this.BBFJAHPHKLF = false;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Ok");
        pUVar2 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar2.onClick;
        EventDelegate.Add(GKMEFHBPPKM, this.ClickOk);
        this.InitMenu();
        this.InitGraphic3D();
        this.InitGraphicEffect();
        this.InitResolution();
        this.InitFrame();
        this.InitHDR();
        return;
    }

    public void Update()
    {
        if ((this.BBFJAHPHKLF) != (false))
        {
            return;
        }
        this.BBFJAHPHKLF = true;
        return;
    }

    public new void InitResolution()
    {
        int uVar1;
        Transform pTVar2;
        UIToggle pUVar3;
        UI_Button_Tip pUVar5;
        List<EventDelegate> pLVar6;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Option/Resolution/Toggle_High");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        this.MPOBIDFCDII = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Option/Resolution/Toggle_Normal");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        this.CIFFIAGKLHB = pUVar3;
        pLVar6 = this.MPOBIDFCDII.onChange;
        EventDelegate.Add(pLVar6, this.OnChangeResolution);
        pLVar6 = this.CIFFIAGKLHB.onChange;
        EventDelegate.Add(pLVar6, this.OnChangeResolution);
        uVar1 = LocalPlayerData.GetInt(LocalPlayerData.Type.GRAPHIC_RESOLUTION);
        if (uVar1 == (1))
        {
            pUVar3 = this.MPOBIDFCDII;
        }
        else
        {
            pUVar3 = this.CIFFIAGKLHB;
        }
        pUVar3.value = true;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Option/Resolution/Icon/Btn_Help");
        pUVar5 = pTVar2.GetComponent<UI_Button_Tip>();
        pUVar5.mDescriptionID = "graphic_option_desc_03";
        return;
    }

    public void ClickOk()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Graphic_Option_Popup);
        return;
    }

    public void InitFrame()
    {
        bool bVar1;
        Transform pTVar2;
        UIToggle pUVar3;
        Callback pEVar4;
        GameInfo this_00;
        UI_Button_Tip pUVar5;
        List<EventDelegate> pLVar6;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Option/Frame/Toggle_High");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        this.LGECANLMGEP = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Option/Frame/Toggle_Normal");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        this.BGNBDKMODFD = pUVar3;
        pLVar6 = this.LGECANLMGEP.onChange;
        EventDelegate.Add(pLVar6, this.OnChangeFrame);
        pLVar6 = this.BGNBDKMODFD.onChange;
        EventDelegate.Add(pLVar6, this.OnChangeFrame);
        this_00 = GameInfo.Instance;
        bVar1 = this_00.IsHighMode;
        if (bVar1)
        {
            pUVar3 = this.LGECANLMGEP;
        }
        else
        {
            pUVar3 = this.BGNBDKMODFD;
        }
        pUVar3.value = true;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Option/Frame/Icon/Btn_Help");
        pUVar5 = pTVar2.GetComponent<UI_Button_Tip>();
        pUVar5.mDescriptionID = "graphic_option_desc_04";
        return;
    }

    public void InitGraphic3D()
    {
        int uVar1;
        Transform pTVar2;
        UIToggle pUVar3;
        UI_Button_Tip pUVar5;
        List<EventDelegate> pLVar6;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Option/3d/Toggle_High");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        this.BLPDMGCEKBE = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Option/3d/Toggle_Normal");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        this.PDMFLNBGBBM = pUVar3;
        pLVar6 = this.BLPDMGCEKBE.onChange;
        EventDelegate.Add(pLVar6, this.OnChangeGraphic3D);
        pLVar6 = this.PDMFLNBGBBM.onChange;
        EventDelegate.Add(pLVar6, this.OnChangeGraphic3D);
        uVar1 = LocalPlayerData.GetInt(LocalPlayerData.Type.GRAPHIC_QUALITY);
        if (uVar1 == (1))
        {
            pUVar3 = this.BLPDMGCEKBE;
        }
        else
        {
            pUVar3 = this.PDMFLNBGBBM;
        }
        pUVar3.value = true;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Option/3d/Icon/Btn_Help");
        pUVar5 = pTVar2.GetComponent<UI_Button_Tip>();
        pUVar5.mDescriptionID = "graphic_option_desc_01";
        return;
    }

    public void InitGraphicEffect()
    {
        int uVar1;
        Transform pTVar2;
        UIToggle pUVar3;
        UI_Button_Tip pUVar5;
        List<EventDelegate> pLVar6;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Option/Effect/Toggle_High");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        this.NGJCPBOAHAD = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Option/Effect/Toggle_Normal");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        this.JDMKHNHLHAC = pUVar3;
        pLVar6 = this.NGJCPBOAHAD.onChange;
        EventDelegate.Add(pLVar6, this.OnChangeGraphicEffect);
        pLVar6 = this.JDMKHNHLHAC.onChange;
        EventDelegate.Add(pLVar6, this.OnChangeGraphicEffect);
        uVar1 = LocalPlayerData.GetInt(LocalPlayerData.Type.GRAPHIC_QUALITY_EFFECT);
        if (uVar1 == (1))
        {
            pUVar3 = this.NGJCPBOAHAD;
        }
        else
        {
            pUVar3 = this.JDMKHNHLHAC;
        }
        pUVar3.value = true;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Option/Effect/Icon/Btn_Help");
        pUVar5 = pTVar2.GetComponent<UI_Button_Tip>();
        pUVar5.mDescriptionID = "graphic_option_desc_02";
        return;
    }

    public void InitHDR()
    {
        bool bVar1;
        Transform pTVar2;
        UIToggle pUVar3;
        Callback this_00;
        GameInfo pGVar4;
        TableManager this_01;
        UI_Button_Tip pUVar5;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Option/Bloom/Toggle_On");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        this.JFPIBLGPCCF = pUVar3;
        GKMEFHBPPKM = pUVar3.onChange;
        EventDelegate.Add(GKMEFHBPPKM, this.OnChangeHDR);
        pGVar4 = GameInfo.Instance;
        bVar1 = pGVar4.IsHDRMode;
        this.JFPIBLGPCCF.value = bVar1;
        this_01 = TableManager.Instance;
        bVar1 = this_01.IsBlockedFunctionControl("option_HDR");
        if (bVar1)
        {
            this.JFPIBLGPCCF.value = false;
            pGVar4 = GameInfo.Instance;
            pGVar4.IsHDRMode = false;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Option/Bloom/Icon/Btn_Help");
        pUVar5 = pTVar2.GetComponent<UI_Button_Tip>();
        pUVar5.mDescriptionID = "graphic_option_desc_05";
        return;
    }

    public void InitMenu()
    {
        int uVar1;
        Transform pTVar2;
        UIToggle pUVar3;
        List<EventDelegate> pLVar5;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Menu/Toggle_Menu01");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        this.JLFNKLBDMFL = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Menu/Toggle_Menu02");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        this.IFAELEEPCGM = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_Menu/Toggle_Menu03");
        pUVar3 = pTVar2.GetComponent<UIToggle>();
        this.AGGENEFFFBH = pUVar3;
        pTVar2 = this.transform;
        if ((pTVar2) != (null))
        {
            pTVar2 = pTVar2.Find("Group_Menu/Toggle_Menu04");
            pUVar3 = pTVar2.GetComponent<UIToggle>();
            this.HODBMFJLECF = pUVar3;
            pLVar5 = this.JLFNKLBDMFL.onChange;
            EventDelegate.Add(pLVar5, this.OnChangeMenu);
            pLVar5 = this.IFAELEEPCGM.onChange;
            EventDelegate.Add(pLVar5, this.OnChangeMenu);
            pLVar5 = this.AGGENEFFFBH.onChange;
            EventDelegate.Add(pLVar5, this.OnChangeMenu);
            if ((this.HODBMFJLECF) != (null))
            {
                pLVar5 = this.HODBMFJLECF.onChange;
                EventDelegate.Add(pLVar5, this.OnChangeMenu);
                uVar1 = LocalPlayerData.GetInt(LocalPlayerData.Type.GRAPHIC_OPTION);
                if (uVar1 == (3))
                {
                    pUVar3 = this.AGGENEFFFBH;
                }
                else if (uVar1 == 2)
                {
                    pUVar3 = this.IFAELEEPCGM;
                }
                else if (uVar1 == 1)
                {
                    pUVar3 = this.JLFNKLBDMFL;
                }
                else
                {
                    if (uVar1 != (0))
                    {
                        return;
                    }
                    pUVar3 = this.HODBMFJLECF;
                }
                if ((pUVar3) != (null))
                {
                    pUVar3.value = true;
                    return;
                }
            }
        }
    }

    public void OnChangeResolution()
    {
        bool bVar1;
        TableManager this_00;
        EGRAPHIC_QUALITY_TYPE CGBOECLNIED;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("option_Resolution");
        if (bVar1)
        {
            this.MPOBIDFCDII.value = false;
            this.CIFFIAGKLHB.value = true;
        }
        if ((this.BBFJAHPHKLF) == (false))
        {
            return;
        }
        if ((this.IPJMNOBJBAJ) == (false))
        {
            this.SetCustom();
        }
        if ((this.MPOBIDFCDII) != (null))
        {
            bVar1 = this.MPOBIDFCDII.value;
            if (bVar1)
            {
                CGBOECLNIED = GameDefine.EGRAPHIC_QUALITY_TYPE.HIGH;
            }
            else
            {
                bVar1 = this.CIFFIAGKLHB.value;
                if (!(bVar1))
                {
                    return;
                }
                CGBOECLNIED = GameDefine.EGRAPHIC_QUALITY_TYPE.LOW;
            }
            this.SetResolution(CGBOECLNIED);
            return;
        }
    }

    public void OnChangeFrame()
    {
        bool bVar1;
        TableManager this_00;
        bool EDINCBBDHJH;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("option_HighMode");
        if (bVar1)
        {
            this.LGECANLMGEP.value = false;
            this.BGNBDKMODFD.value = true;
        }
        if ((this.BBFJAHPHKLF) == (false))
        {
            return;
        }
        if ((this.IPJMNOBJBAJ) == (false))
        {
            this.SetCustom();
        }
        if ((this.LGECANLMGEP) != (null))
        {
            bVar1 = this.LGECANLMGEP.value;
            if (bVar1)
            {
                EDINCBBDHJH = true;
            }
            else
            {
                bVar1 = this.BGNBDKMODFD.value;
                if (!(bVar1))
                {
                    return;
                }
                EDINCBBDHJH = false;
            }
            this.SetFrame(EDINCBBDHJH);
            return;
        }
    }

    public void OnChangeGraphic3D()
    {
        bool bVar1;
        TableManager this_00;
        EGRAPHIC_QUALITY_TYPE CGBOECLNIED;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("option_GraphicQuality");
        if (bVar1)
        {
            this.BLPDMGCEKBE.value = false;
            this.PDMFLNBGBBM.value = true;
        }
        if ((this.BBFJAHPHKLF) == (false))
        {
            return;
        }
        if ((this.IPJMNOBJBAJ) == (false))
        {
            this.SetCustom();
        }
        if ((this.BLPDMGCEKBE) != (null))
        {
            bVar1 = this.BLPDMGCEKBE.value;
            if (bVar1)
            {
                CGBOECLNIED = GameDefine.EGRAPHIC_QUALITY_TYPE.HIGH;
            }
            else
            {
                bVar1 = this.PDMFLNBGBBM.value;
                if (!(bVar1))
                {
                    return;
                }
                CGBOECLNIED = GameDefine.EGRAPHIC_QUALITY_TYPE.LOW;
            }
            this.SetGraphic3D(CGBOECLNIED);
            return;
        }
    }

    public void OnChangeGraphicEffect()
    {
        bool bVar1;
        TableManager this_00;
        EGRAPHIC_QUALITY_TYPE CGBOECLNIED;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("option_GraphicQuality");
        if (bVar1)
        {
            this.NGJCPBOAHAD.value = false;
            this.JDMKHNHLHAC.value = true;
        }
        if ((this.BBFJAHPHKLF) == (false))
        {
            return;
        }
        if ((this.IPJMNOBJBAJ) == (false))
        {
            this.SetCustom();
        }
        if ((this.NGJCPBOAHAD) != (null))
        {
            bVar1 = this.NGJCPBOAHAD.value;
            if (bVar1)
            {
                CGBOECLNIED = GameDefine.EGRAPHIC_QUALITY_TYPE.HIGH;
            }
            else
            {
                bVar1 = this.JDMKHNHLHAC.value;
                if (!(bVar1))
                {
                    return;
                }
                CGBOECLNIED = GameDefine.EGRAPHIC_QUALITY_TYPE.LOW;
            }
            this.SetGraphicEffect(CGBOECLNIED);
            return;
        }
    }

    public void OnChangeHDR()
    {
        bool bVar1;
        TableManager this_00;

        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("option_HDR");
        if (bVar1)
        {
            this.JFPIBLGPCCF.value = false;
        }
        if ((this.BBFJAHPHKLF) != (false))
        {
            if ((this.IPJMNOBJBAJ) == (false))
            {
                this.SetCustom();
            }
            bVar1 = this.JFPIBLGPCCF.value;
            this.SetHDR(bVar1);
            return;
        }
        return;
    }

    public void OnChangeMenu()
    {
        bool bVar1;
        int HHHAAPFAKPI;

        if ((this.BBFJAHPHKLF) == (false))
        {
            return;
        }
        bVar1 = this.JLFNKLBDMFL.value;
        if (bVar1)
        {
            this.PDMFLNBGBBM.value = true;
            this.JDMKHNHLHAC.value = true;
            this.CIFFIAGKLHB.value = true;
            this.BGNBDKMODFD.value = true;
            this.JFPIBLGPCCF.value = false;
            HHHAAPFAKPI = 1;
        }
        else
        {
            bVar1 = this.IFAELEEPCGM.value;
            if (bVar1)
            {
                this.BLPDMGCEKBE.value = true;
                this.NGJCPBOAHAD.value = true;
                this.MPOBIDFCDII.value = true;
                this.BGNBDKMODFD.value = true;
                this.JFPIBLGPCCF.value = false;
                HHHAAPFAKPI = 2;
            }
            else
            {
                bVar1 = this.AGGENEFFFBH.value;
                if (!(bVar1))
                {
                    //this.HODBMFJLECF.value;
                    this.IPJMNOBJBAJ = true;
                    HHHAAPFAKPI = 0;
                    LocalPlayerData.SetData_3(LocalPlayerData.Type.GRAPHIC_OPTION, HHHAAPFAKPI);
                    this.IPJMNOBJBAJ = false;
                    return;
                }
                this.BLPDMGCEKBE.value = true;
                this.NGJCPBOAHAD.value = true;
                this.MPOBIDFCDII.value = true;
                this.LGECANLMGEP.value = true;
                this.JFPIBLGPCCF.value = true;
                HHHAAPFAKPI = 3;
            }
        }
        this.IPJMNOBJBAJ = true;
        this.OnChangeGraphic3D();
        this.OnChangeGraphicEffect();
        this.OnChangeFrame();
        this.OnChangeResolution();
        this.OnChangeHDR();
        LocalPlayerData.SetData_3(LocalPlayerData.Type.GRAPHIC_OPTION, HHHAAPFAKPI);
        this.IPJMNOBJBAJ = false;
        return;
    }

    public void SetCustom()
    {
        this.HODBMFJLECF.value = true;
        LocalPlayerData.SetData_3(LocalPlayerData.Type.GRAPHIC_OPTION, 0);
        return;
    }

    public void SetResolution(EGRAPHIC_QUALITY_TYPE CGBOECLNIED)
    {
        SystemOption this_00;
        this_00 = SystemOption.Instance;
        this_00.ChangeGraphicResolution(CGBOECLNIED, true);
        return;
    }

    public void SetFrame(bool EDINCBBDHJH)
    {
        bool bVar1;
        TableManager this_00;
        GameInfo this_01;
        this_00 = TableManager.Instance;
        bVar1 = this_00.IsBlockedFunctionControl("option_HighMode");
        this_01 = GameInfo.Instance;
        this_01.IsHighMode = (!(bVar1)) && (EDINCBBDHJH);
        return;
    }

    public void SetGraphic3D(EGRAPHIC_QUALITY_TYPE CGBOECLNIED)
    {
        bool bVar1;
        SceneType UVar2;
        int iVar3;
        SystemOption this_00;
        UPSceneManager this_01;
        BattlePartyManager this_02;
        List<BattlePawn> this_03;
        Pawn this_04;
        int index;
        this_00 = SystemOption.Instance;
        this_00.SetGraphicQuality(CGBOECLNIED);
        this_01 = UPSceneManager.Instance;
        UVar2 = this_01.CurrentSceneType;
        if ((UVar2) == (UPSceneManager.SceneType.Battle))
        {
            bVar1 = BattlePartyManager.hasInstance();
            if (bVar1)
            {
                this_02 = BattlePartyManager.Instance;
                this_03 = this_02.GetCurrentRoundAllPawnList(false);
                iVar3 = this_03.Count;
                if ((0) < (iVar3))
                {
                    index = 0;
                    do
                    {
                        this_04 = this_03[index];
                        bVar1 = this_04.GetVisible();
                        if (bVar1)
                        {
                            this_04.SetEnableAllCloths(CGBOECLNIED == EGRAPHIC_QUALITY_TYPE.HIGH);
                        }
                        index = (index) + (1);
                    } while ((iVar3) != (index));
                }
            }
        }
        return;
    }

    public void SetGraphicEffect(EGRAPHIC_QUALITY_TYPE CGBOECLNIED)
    {
        SystemOption this_00;
        this_00 = SystemOption.Instance;
        this_00.SetGraphicQuality_Effect(CGBOECLNIED);
        return;
    }

    public void SetHDR(bool FKGJPLKCKMK)
    {
        EDevicePerformanceType GVar2;
        GameInfo pGVar3;
        CommonMessageBox this_00;
        TableManager this_01;
        string pSVar4;
        EDevicePerformanceType GStack_24;

        GVar2 = DeviceInfo.GetDevicePerformanceType();
        if ((GameDefine.EDevicePerformanceType.Normal) < (GVar2))
        {
            pGVar3 = GameInfo.Instance;
            pGVar3.IsHDRMode = FKGJPLKCKMK;
            return;
        }
        pGVar3 = GameInfo.Instance;
        pGVar3.IsHDRMode = false;
        this.JFPIBLGPCCF.Set(false, true);
        if ((this.IPJMNOBJBAJ) == (false))
        {
            this_00 = CommonMessageBox.Instance;
            this_01 = TableManager.Instance;
            pSVar4 = this_01.GetDescription("game_option_098");
            this_00.ShowOk(pSVar4, string.Empty, string.Empty, null);
            GStack_24 = DeviceInfo.GetDevicePerformanceType();
            pSVar4 = UtilityClass.StrFormat("devicePerformanceType : {0}", GStack_24);
            LogClass.DebugLog(pSVar4, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
        }
        return;
    }

}