using System;
using System.Collections.Generic;
using static EventDelegate;
using static GameDefine;
using UnityEngine;
using System.ComponentModel;

public class UI_Start_Server_Popup : BaseSubUI
{
    private GameDefine.EGAME_SERVER HEOGMEBCOEE;
    private Action MLGGBJFANOP;
    private Dictionary<GameDefine.EGAME_SERVER, UIToggle> GGELHKCFNAA;

    public UI_Start_Server_Popup()
    {
        GGELHKCFNAA = new();
    }

    public override void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        UIToggle pUVar6;
        UIToggle pOVar7;
        UnityEngine.Component pCVar9;
        NetworkManager this_00;
        UIToggle this_01;
        Dictionary<EGAME_SERVER, UIToggle> pDVar11;
        EGAME_SERVER BVar10;

        base.Awake();
        pTVar2 = this.LOOBBJGDEEF.Find("Title/Label_Title");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("title0001");
        pUVar3.text = pSVar5;
        pTVar2 = this.LOOBBJGDEEF.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("title0002");
        pUVar3.text = pSVar5;
        this.GGELHKCFNAA.Clear();
        pDVar11 = this.GGELHKCFNAA;
        pTVar2 = this.LOOBBJGDEEF.Find("Toggle_Nation01");
        pUVar6 = pTVar2.GetComponent<UIToggle>();
        pDVar11[EGAME_SERVER.GLOBAL] = pUVar6;
        pOVar7 = this.GGELHKCFNAA[EGAME_SERVER.GLOBAL];
        EventDelegate.Add(pOVar7.onChange, () =>
        {
            bool bVar1;
            UIToggle this_00;

            this_00 = this.GGELHKCFNAA[EGAME_SERVER.GLOBAL];
            bVar1 = this_00.value;
            if (bVar1)
            {
                this.HEOGMEBCOEE = EGAME_SERVER.GLOBAL;
            }
            return;
        });
        pCVar9 = this.GGELHKCFNAA[EGAME_SERVER.GLOBAL];
        pTVar2 = pCVar9.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_015");
        pUVar3.text = pSVar5;
        pCVar9 = this.GGELHKCFNAA[EGAME_SERVER.GLOBAL];
        pTVar2 = pCVar9.transform;
        pTVar2 = pTVar2.Find("Label_GMT");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_083");
        pUVar3.text = pSVar5;
        pDVar11 = this.GGELHKCFNAA;
        pTVar2 = this.LOOBBJGDEEF.Find("Toggle_Nation02");
        pUVar6 = pTVar2.GetComponent<UIToggle>();
        pDVar11[EGAME_SERVER.ASIA] = pUVar6;
        pOVar7 = this.GGELHKCFNAA[EGAME_SERVER.ASIA];
        EventDelegate.Add(pOVar7.onChange, () =>
        {
            bool bVar1;
            UIToggle this_00;

            this_00 = this.GGELHKCFNAA[EGAME_SERVER.ASIA];
            bVar1 = this_00.value;
            if (bVar1)
            {
                this.HEOGMEBCOEE = EGAME_SERVER.ASIA;
            }
            return;
        });
        pCVar9 = this.GGELHKCFNAA[EGAME_SERVER.ASIA];
        pTVar2 = pCVar9.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_016");
        pUVar3.text = pSVar5;
        pCVar9 = this.GGELHKCFNAA[EGAME_SERVER.ASIA];
        pTVar2 = pCVar9.transform;
        pTVar2 = pTVar2.Find("Label_GMT");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_084");
        pUVar3.text = pSVar5;
        pDVar11 = this.GGELHKCFNAA;
        pTVar2 = this.LOOBBJGDEEF.Find("Toggle_Nation03");
        pUVar6 = pTVar2.GetComponent<UIToggle>();
        pDVar11[EGAME_SERVER.EUROPE] = pUVar6;
        pOVar7 = this.GGELHKCFNAA[EGAME_SERVER.EUROPE];
        EventDelegate.Add(pOVar7.onChange, () =>
        {
            bool bVar1;
            UIToggle this_00;

            this_00 = this.GGELHKCFNAA[EGAME_SERVER.EUROPE];
            bVar1 = this_00.value;
            if (bVar1)
            {
                this.HEOGMEBCOEE = EGAME_SERVER.EUROPE;
            }
            return;
        });
        pCVar9 = this.GGELHKCFNAA[EGAME_SERVER.EUROPE];
        pTVar2 = pCVar9.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_082");
        pUVar3.text = pSVar5;
        pCVar9 = this.GGELHKCFNAA[EGAME_SERVER.EUROPE];
        pTVar2 = pCVar9.transform;
        pTVar2 = pTVar2.Find("Label_GMT");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_085");
        pUVar3.text = pSVar5;
        pDVar11 = this.GGELHKCFNAA;
        pTVar2 = this.LOOBBJGDEEF.Find("Toggle_Nation04");
        pUVar6 = pTVar2.GetComponent<UIToggle>();
        pDVar11[EGAME_SERVER.JAPAN] = pUVar6;
        pOVar7 = this.GGELHKCFNAA[EGAME_SERVER.JAPAN];
        EventDelegate.Add(pOVar7.onChange, () =>
        {
            bool bVar1;
            UIToggle this_00;

            this_00 = this.GGELHKCFNAA[EGAME_SERVER.JAPAN];
            bVar1 = this_00.value;
            if (bVar1)
            {
                this.HEOGMEBCOEE = EGAME_SERVER.JAPAN;
            }
            return;
        });
        pCVar9 = this.GGELHKCFNAA[EGAME_SERVER.JAPAN];
        pTVar2 = pCVar9.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_018");
        pUVar3.text = pSVar5;
        pCVar9 = this.GGELHKCFNAA[EGAME_SERVER.JAPAN];
        pTVar2 = pCVar9.transform;
        pTVar2 = pTVar2.Find("Label_GMT");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_103");
        pUVar3.text = pSVar5;
        pDVar11 = this.GGELHKCFNAA;
        pTVar2 = this.LOOBBJGDEEF.Find("Toggle_Nation05");
        pUVar6 = pTVar2.GetComponent<UIToggle>();
        pDVar11[EGAME_SERVER.KOREA] = pUVar6;
        pOVar7 = this.GGELHKCFNAA[EGAME_SERVER.KOREA];
        EventDelegate.Add(pOVar7.onChange, () =>
        {
            bool bVar1;
            UIToggle this_00;

            this_00 = this.GGELHKCFNAA[EGAME_SERVER.KOREA];
            bVar1 = this_00.value;
            if (bVar1)
            {
                this.HEOGMEBCOEE = EGAME_SERVER.KOREA;
            }
            return;
        });
        pCVar9 = this.GGELHKCFNAA[EGAME_SERVER.KOREA];
        pTVar2 = pCVar9.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_019");
        pUVar3.text = pSVar5;
        pCVar9 = this.GGELHKCFNAA[EGAME_SERVER.KOREA];
        pTVar2 = pCVar9.transform;
        pTVar2 = pTVar2.Find("Label_GMT");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_103");
        pUVar3.text = pSVar5;
        pDVar11 = this.GGELHKCFNAA;
        pTVar2 = this.LOOBBJGDEEF.Find("Toggle_Nation06");
        pUVar6 = pTVar2.GetComponent<UIToggle>();
        pDVar11[EGAME_SERVER.CHINA] = pUVar6;
        pOVar7 = this.GGELHKCFNAA[EGAME_SERVER.CHINA];
        EventDelegate.Add(pOVar7.onChange, () =>
        {
            bool bVar1;
            UIToggle this_00;

            this_00 = this.GGELHKCFNAA[EGAME_SERVER.CHINA];
            bVar1 = this_00.value;
            if (bVar1)
            {
                this.HEOGMEBCOEE = EGAME_SERVER.CHINA;
            }
            return;
        });
        pCVar9 = this.GGELHKCFNAA[EGAME_SERVER.CHINA];
        pTVar2 = pCVar9.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_017");
        pUVar3.text = pSVar5;
        pCVar9 = this.GGELHKCFNAA[EGAME_SERVER.CHINA];
        pTVar2 = pCVar9.transform;
        pTVar2 = pTVar2.Find("Label_GMT");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_084");
        pUVar3.text = pSVar5;
        pTVar2 = this.LOOBBJGDEEF.Find("Btn_Ok");
        var pUVar6_butt = pTVar2.GetComponent<UIButton>();
        EventDelegate.Set(pUVar6_butt.onClick, () =>
        {
            NetworkManager this_00;
            UIManager this_01;

            this_00 = NetworkManager.Instance;
            this_00.GameServerType = this.HEOGMEBCOEE;
            this.MLGGBJFANOP.Invoke();
            this_01 = UIManager.Instance;
            this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Start_Server_Popup);
            return;
        });
        pTVar2 = pUVar6_butt.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0001");
        pUVar3.text = pSVar5;
        bVar1 = HiveV4Info.IsIP_China;
        if (bVar1)
        {
            this.SetEnableState(GameDefine.EGAME_SERVER.ASIA, false);
            this.SetEnableState(GameDefine.EGAME_SERVER.GLOBAL, false);
            this.SetEnableState(GameDefine.EGAME_SERVER.KOREA, false);
            this.SetEnableState(GameDefine.EGAME_SERVER.JAPAN, false);
            this.SetEnableState(GameDefine.EGAME_SERVER.EUROPE, false);
            BVar10 = EGAME_SERVER.CHINA;
        }
        else
        {
            this_00 = NetworkManager.Instance;
            BVar10 = this_00.GetGameServerTypeByAccessedIP();
        }
#if CSDP_CUSTOM_SERVER_LIST
        BVar10 = EGAME_SERVER.ASIA;
#endif
        this.HEOGMEBCOEE = BVar10;
        bVar1 = this.GGELHKCFNAA.ContainsKey(BVar10);
        if (bVar1)
        {
            BVar10 = this.HEOGMEBCOEE;
        }
        else
        {
            BVar10 = EGAME_SERVER.GLOBAL;
            this.HEOGMEBCOEE = EGAME_SERVER.GLOBAL;
        }
        this_01 = this.GGELHKCFNAA[BVar10];
        this_01.value = true;
#if CSDP_CUSTOM_SERVER_LIST
        this.SetCustomServerList();
#endif
        return;
    }

    public void SetEnableState(EGAME_SERVER LFEDPDGKNNK, bool BGALPLCENOO)
    {
        UIToggle pCVar1;
        BoxCollider this_00;
        UISprite[] pUVar2;
        uint uVar5;
        UIWidget pUVar6;
        Color CVar7;
        Color LNENGBAHBKI;
        int iVar4;

        pCVar1 = this.GGELHKCFNAA[LFEDPDGKNNK];
        this_00 = pCVar1.GetComponent<BoxCollider>();
        this_00.enabled = BGALPLCENOO;
        pCVar1 = this.GGELHKCFNAA[LFEDPDGKNNK];
        pUVar2 = pCVar1.GetComponentsInChildren<UISprite>();
        if (((pUVar2) != (null)))
        {
            iVar4 = pUVar2.Length;
            if (0 < iVar4)
            {
                uVar5 = 0;
                do
                {
                    pUVar6 = pUVar2[uVar5];
                    if (BGALPLCENOO)
                    {
                        CVar7 = Color.white;
                    }
                    else
                    {
                        CVar7 = Color.gray;
                    }
                    pUVar6.color = CVar7;
                    iVar4 = pUVar2.Length;
                    uVar5 = (uVar5) + (1);
                } while ((uVar5) < (iVar4));
            }
        }
        pCVar1 = this.GGELHKCFNAA[LFEDPDGKNNK];
        var pUVar2_lb = pCVar1.GetComponentsInChildren<UILabel>();
        if (((pUVar2_lb) != (null)))
        {
            iVar4 = pUVar2_lb.Length;
            if (0 < iVar4)
            {
                uVar5 = 0;
                do
                {
                    pUVar6 = pUVar2[uVar5];
                    if (BGALPLCENOO)
                    {
                        CVar7 = Color.white;
                    }
                    else
                    {
                        CVar7 = Color.gray;
                    }
                    LNENGBAHBKI = CVar7;
                    pUVar6.color = LNENGBAHBKI;
                    iVar4 = pUVar2.Length;
                    uVar5 = (uVar5) + (1);
                } while ((uVar5) < (iVar4));
            }
        }
        return;
    }

    public void Show(Action CLMJEMIFADL)
    {
        GameObject BGPFPBHEKJL;
        this.MLGGBJFANOP = CLMJEMIFADL;
        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        return;
    }

#if CSDP_CUSTOM_SERVER_LIST
    public void SetCustomServerList() 
    {
        // this disables several of the server selections,
        // and adjusts the labels on the supported ones.
        foreach(EGAME_SERVER serverType in Enum.GetValues(typeof(EGAME_SERVER)))
        {
            if (!this.GGELHKCFNAA.ContainsKey(serverType)) continue;
            var toggle = this.GGELHKCFNAA[serverType];
            switch (serverType)
            {
                case EGAME_SERVER.GLOBAL:
                    toggle.transform.Find("Label").GetComponent<UILabel>().text = "Local Server";
                    toggle.transform.Find("Label_GMT").GetComponent<UILabel>().text = "";
                    break;
                case EGAME_SERVER.ASIA:
                    toggle.transform.Find("Label").GetComponent<UILabel>().text = "CSPS Global";
                    toggle.transform.Find("Label_GMT").GetComponent<UILabel>().text = "";
                    break;
                default:
                    UtilityClass.SetActiveSafe(toggle.gameObject, false);
                    break;
            }
        }
    }
#endif
}