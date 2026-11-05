using hive;
using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Settings_Server_Popup : BaseSubUI
{
    private GameDefine.EGAME_SERVER HEOGMEBCOEE;
    private UIButton FNDJPIJPDOK;
    private GameObject NAPHJFMDPAP;

    public override void Awake()
    {
        EGAME_SERVER GVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        NetworkManager this_01;
        UIToggle pUVar8;
        CommonMessageBox this_02;
        List<EventDelegate> pLVar13;

        base.Awake();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Title/Label_Title");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_007");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_013");
        pUVar3.text = pSVar5;
        this_01 = NetworkManager.Instance;
        GVar1 = this_01.GameServerType;
        this.HEOGMEBCOEE = GVar1;
        var puVar11 = this.HEOGMEBCOEE;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Toggle_Nation01");
        var pOVar6 = pTVar2.GetComponent<UIToggle>();
        var tgGlobal = pOVar6;
        var pIVar12 = tgGlobal.onChange;
        EventDelegate.Add(pIVar12, () =>
        {
            bool bVar1;

            bVar1 = tgGlobal.value;
            if (bVar1)
            {
                this.ChangeGameServer(EGAME_SERVER.GLOBAL);
                return;
            }
            return;
        });
        pTVar2 = tgGlobal.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_015");
        pUVar3.text = pSVar5;
        pTVar2 = tgGlobal.transform;
        pTVar2 = pTVar2.Find("Label_GMT");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_083");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Toggle_Nation02");
        pOVar6 = pTVar2.GetComponent<UIToggle>();
        var tgAsia = pOVar6;
        pIVar12 = tgAsia.onChange;
        EventDelegate.Add(pIVar12, () =>
        {
            bool bVar1;

            bVar1 = tgAsia.value;
            if (bVar1)
            {
                this.ChangeGameServer(EGAME_SERVER.ASIA);
                return;
            }
            return;
        });
        pTVar2 = tgAsia.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_016");
        pUVar3.text = pSVar5;
        pTVar2 = tgAsia.transform;
        pTVar2 = pTVar2.Find("Label_GMT");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_084");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Toggle_Nation03");
        pUVar8 = pTVar2.GetComponent<UIToggle>();
        var tgEurope = pUVar8;
        pLVar13 = pUVar8.onChange;
        EventDelegate.Add(pLVar13, () =>
        {
            bool bVar1;

            bVar1 = tgEurope.value;
            if (bVar1)
            {
                this.ChangeGameServer(EGAME_SERVER.EUROPE);
                return;
            }
            return;
        });
        pTVar2 = tgEurope.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_082");
        pUVar3.text = pSVar5;
        pTVar2 = tgEurope.transform;
        pTVar2 = pTVar2.Find("Label_GMT");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_085");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Toggle_Nation04");
        pOVar6 = pTVar2.GetComponent<UIToggle>();
        var tgJapan = pOVar6;
        pIVar12 = tgJapan.onChange;
        EventDelegate.Add(pIVar12, () =>
        {
            bool bVar1;

            bVar1 = tgJapan.value;
            if (bVar1)
            {
                this.ChangeGameServer(EGAME_SERVER.JAPAN);
                return;
            }
            return;
        });
        pTVar2 = tgJapan.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_018");
        pUVar3.text = pSVar5;
        pTVar2 = tgJapan.transform;
        pTVar2 = pTVar2.Find("Label_GMT");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_103");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Toggle_Nation05");
        pUVar8 = pTVar2.GetComponent<UIToggle>();
        var tgKorea = pUVar8;
        pLVar13 = pUVar8.onChange;
        EventDelegate.Add(pLVar13, () =>
        {
            bool bVar1;

            bVar1 = tgKorea.value;
            if (bVar1)
            {
                this.ChangeGameServer(EGAME_SERVER.KOREA);
                return;
            }
            return;
        });
        pTVar2 = tgKorea.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_019");
        pUVar3.text = pSVar5;
        pTVar2 = tgKorea.transform;
        pTVar2 = pTVar2.Find("Label_GMT");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_103");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Toggle_Nation06");
        pOVar6 = pTVar2.GetComponent<UIToggle>();
        var tgChina = pOVar6;
        pIVar12 = tgChina.onChange;
        EventDelegate.Add(pIVar12, () =>
        {
            bool bVar1;

            bVar1 = tgChina.value;
            if (bVar1)
            {
                this.ChangeGameServer(EGAME_SERVER.CHINA);
                return;
            }
            return;
        });
        pTVar2 = tgChina.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_017");
        pUVar3.text = pSVar5;
        pTVar2 = tgChina.transform;
        pTVar2 = pTVar2.Find("Label_GMT");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_084");
        pUVar3.text = pSVar5;
        switch (puVar11)
        {
            case EGAME_SERVER.GLOBAL:
                pOVar6 = tgGlobal;
                break;
            case EGAME_SERVER.ASIA:
                pOVar6 = tgAsia;
                break;
            case EGAME_SERVER.EUROPE:
                pOVar6 = tgEurope;
                break;
            case EGAME_SERVER.JAPAN:
                pOVar6 = tgJapan;
                break;
            case EGAME_SERVER.KOREA:
                pOVar6 = tgKorea;
                break;
            case EGAME_SERVER.CHINA:
                pOVar6 = tgChina;
                break;
            default:
                this_02 = CommonMessageBox.Instance;
                pSVar5 = puVar11.ToString();
                this_02.ShowDebug("ê²?ì?? ì??ë²? ì ?ë³´ê°? ì??ì?µë??ë?¤.", pSVar5);
                goto LAB_01cfafc0;
        }
        pOVar6.value = true;
    LAB_01cfafc0:
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Ok");
        if ((pTVar2) != (null))
        {
            var pUVar1 = pTVar2.GetComponent<UIButton>();
            FNDJPIJPDOK = pUVar1;
            var pLVar7 = pUVar1.onClick;
            EventDelegate.Set(pLVar7, this.ClickOk);
            var pTVar3 = FNDJPIJPDOK.transform;
            pTVar3 = pTVar3.Find("Label");
            var pUVar4 = pTVar3.GetComponent<UILabel>();
            pUVar4.text = TableManager.Instance.GetDescription("game_option_020");
            pTVar3 = this.transform.Find("Btn_Ok/Disable");
            var BGPFPBHEKJL = pTVar3.gameObject;
            NAPHJFMDPAP = BGPFPBHEKJL;
            UtilityClass.SetActiveSafe(NAPHJFMDPAP, true);
            pTVar3 = this.transform.Find("Btn_Cancel");
            pUVar1 = pTVar3.GetComponent<UIButton>();
            pLVar7 = pUVar1.onClick;
            EventDelegate.Set(pLVar7, this.ClickCancel);
            pTVar3 = pUVar1.transform.Find("Label");
            var pUVar4_00 = pTVar3.GetComponent<UILabel>();
            pUVar4_00.text = TableManager.Instance.GetDescription("common0008");
#if CSDP_CUSTOM_SERVER_LIST
            this.SetCustomServerList();
#endif
            return;
        }
    }

    public void ClickCancel()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Server_Popup);
        return;
    }

    public void ClickOk()
    {
        CommonMessageBox this_00;
        TableManager this_01;
        string NIALLLEJJJA;
        string AACDGMKJPIM;

        this_00 = CommonMessageBox.Instance;
        this_01 = TableManager.Instance;
        NIALLLEJJJA = this_01.GetDescription("game_option_014");
        AACDGMKJPIM = String.Empty;
        this_00.ShowYesNo(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, this.MessageBoxAction_ConfirmChangeServer);
        return;
    }

    public void ChangeGameServer(EGAME_SERVER KHEMOHMACFJ)
    {
        EGAME_SERVER GVar1;
        NetworkManager this_00;
        GameObject pGVar3;
        UIButton pUVar4;

        this_00 = NetworkManager.Instance;
        GVar1 = this_00.GameServerType;
        pUVar4 = this.FNDJPIJPDOK;
        if (GVar1 == KHEMOHMACFJ)
        {
            pUVar4.isEnabled = false;
            pGVar3 = this.NAPHJFMDPAP;
            UtilityClass.SetActiveSafe(pGVar3, true);
            return;
        }
        pUVar4.isEnabled = true;
        pGVar3 = this.NAPHJFMDPAP;
        UtilityClass.SetActiveSafe(pGVar3, false);
        this.HEOGMEBCOEE = KHEMOHMACFJ;
        return;
    }

    public void MessageBoxAction_ConfirmChangeServer(UI_MessageBox.Action HPKAGJKGDMC)
    {
        NetworkManager this_00;
        UIManager this_01;
        UPSceneManager this_02;

        if ((HPKAGJKGDMC) != (UI_MessageBox.Action.Yes))
        {
            return;
        }
        // this blocks changing login when changing server.
        //HiveV4Info.IsChangedGameServer = true;
        this_00 = NetworkManager.Instance;
        this_00.GameServerType = this.HEOGMEBCOEE;
        this_01 = UIManager.Instance;
        this_01.DeleteSubUI(UIManager.eSUB_UI.UI_Settings);
        LocalPlayerData.ResetLocalDataByAccount();
#if CSDP_EXTEND_URLS
        DecompDefine.Instance.ServiceUrl = string.Empty;
        DecompDefine.Instance.AuthUrl = string.Empty;
        AuthV4.signOut(_ => 
        {
            HiveV4Info.IsShowIDPList = true;
            this_02 = UPSceneManager.Instance;
            this_02.GameStart(true);
        });
#else
        this_02 = UPSceneManager.Instance;
        this_02.GameStart(true);
        return;
#endif
    }

#if CSDP_CUSTOM_SERVER_LIST
    public void SetCustomServerList()
    {
        // this disables several of the server selections,
        // and adjusts the labels on the supported ones.
        foreach (EGAME_SERVER serverType in Enum.GetValues(typeof(EGAME_SERVER)))
        {
            var iType = (int)serverType;
            switch (serverType)
            {
                case EGAME_SERVER.GLOBAL:
                    this.transform.Find($"Toggle_Nation0{iType}/Label").GetComponent<UILabel>().text = "Local Server";
                    this.transform.Find($"Toggle_Nation0{iType}/Label_GMT").GetComponent<UILabel>().text = "";
                    break;
                case EGAME_SERVER.ASIA:
                    this.transform.Find($"Toggle_Nation0{iType}/Label").GetComponent<UILabel>().text = "CSPS Global";
                    this.transform.Find($"Toggle_Nation0{iType}/Label_GMT").GetComponent<UILabel>().text = "";
                    break;
                default:
                    if (this.transform.Find($"Toggle_Nation0{iType}") != null)
                        UtilityClass.SetActiveSafe(this.transform.Find($"Toggle_Nation0{iType}").gameObject, false);
                    break;
            }
        }
    }
#endif
}