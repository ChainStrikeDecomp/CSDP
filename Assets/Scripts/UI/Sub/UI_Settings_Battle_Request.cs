using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Settings_Battle_Request : BaseSubUI
{
    private GameObject PONGDKFEINL;
    private GameObject IGOKOFELLFG;
    private GameObject POHINEMDHHD;
    private GameObject KGODCKJHILF;
    private GameObject IKAIFDMOEKO;
    private GameObject JDBBAMNNOLF;
    private GameObject PEMHENOENCJ;
    private GameObject GEOGAAGBCHN;
    private GameObject HNFHPJLCMGL;
    private UIToggle JLANDGGMJLA;
    private UIToggle IHNBNJOHGFC;
    private UIToggle ICHJHNNGLNI;
    private bool NDHFONCDOFH;
    private bool EJJFDHJFIHD;
    private bool HDJLMIKNCBH;
    private bool DCEGPPOKGHM;

    public override void Awake()
    {
        bool bVar1;
        Transform pTVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        UIToggle pUVar6;
        GameInfo pGVar8;
        GameObject pGVar9;
        UIButton this_01;
        List<EventDelegate> pLVar10;

        base.Awake();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Title/Label_Title");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_030");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Battle_Request/Toggle_On");
        pUVar6 = pTVar2.GetComponent<UIToggle>();
        var tgRecievePvP_All = pUVar6;
        pLVar10 = pUVar6.onChange;
        EventDelegate.Add(pLVar10, () =>
        {
            bool HKLNDFMNOHD;

            HKLNDFMNOHD = tgRecievePvP_All.value;
            this.ChangeReceivePvP_All(HKLNDFMNOHD);
            return;
        });
        pGVar8 = GameInfo.Instance;
        bVar1 = pGVar8.IsReceivePVP_All;
        this.NDHFONCDOFH = bVar1;
        tgRecievePvP_All.value = bVar1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Battle_Request/Icon/Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("game_option_030");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Request_List/Friend/Toggle_Friend");
        pUVar6 = pTVar2.GetComponent<UIToggle>();
        this.JLANDGGMJLA = pUVar6;
        pLVar10 = pUVar6.onChange;
        EventDelegate.Add(pLVar10, () =>
        {
            bool NAOHLPFNBHH;

            NAOHLPFNBHH = JLANDGGMJLA.value;
            this.ChangeReceivePvP_Friend(NAOHLPFNBHH);
            return;
        });
        pGVar8 = GameInfo.Instance;
        bVar1 = pGVar8.IsReceivePVP_Friend;
        this.EJJFDHJFIHD = bVar1;
        this.JLANDGGMJLA.value = bVar1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Request_List/Friend/Background_Disable");
        pGVar9 = pTVar2.gameObject;
        this.PONGDKFEINL = pGVar9;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Request_List/Friend/Label_Friend_Disable");
        pGVar9 = pTVar2.gameObject;
        this.POHINEMDHHD = pGVar9;
        pUVar3 = pGVar9.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("friend_default_001");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Request_List/Friend/Checkmark_Disable");
        pGVar9 = pTVar2.gameObject;
        this.IGOKOFELLFG = pGVar9;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Request_List/Friend/Label_Friend");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("friend_default_001");
        pUVar3.text = pSVar5;
        if ((this.EJJFDHJFIHD) == (false))
        {
            pGVar9 = this.IGOKOFELLFG;
            UtilityClass.SetActiveSafe(pGVar9, false);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Request_List/Guild/Toggle_Guild");
        pUVar6 = pTVar2.GetComponent<UIToggle>();
        this.IHNBNJOHGFC = pUVar6;
        pLVar10 = pUVar6.onChange;
        EventDelegate.Add(pLVar10, () =>
        {
            bool IKJOGONMNCP;

            IKJOGONMNCP = IHNBNJOHGFC.value;
            this.ChangeReceivePvP_Guild(IKJOGONMNCP);
            return;
        });
        pGVar8 = GameInfo.Instance;
        bVar1 = pGVar8.IsReceivePVP_Guild;
        this.HDJLMIKNCBH = bVar1;
        this.IHNBNJOHGFC.value = bVar1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Request_List/Guild/Background_Disable");
        pGVar9 = pTVar2.gameObject;
        this.KGODCKJHILF = pGVar9;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Request_List/Guild/Label_Guild_Disable");
        pGVar9 = pTVar2.gameObject;
        this.JDBBAMNNOLF = pGVar9;
        pUVar3 = pGVar9.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("guild_info_11");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Request_List/Guild/Checkmark_Disable");
        pGVar9 = pTVar2.gameObject;
        this.IKAIFDMOEKO = pGVar9;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Request_List/Guild/Label_Guild");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("guild_info_11");
        pUVar3.text = pSVar5;
        if ((this.HDJLMIKNCBH) == (false))
        {
            pGVar9 = this.IKAIFDMOEKO;
            UtilityClass.SetActiveSafe(pGVar9, false);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Request_List/Normal/Toggle_Normal");
        pUVar6 = pTVar2.GetComponent<UIToggle>();
        this.ICHJHNNGLNI = pUVar6;
        pLVar10 = pUVar6.onChange;
        EventDelegate.Add(pLVar10, () =>
        {
            bool FJKNDHEKEOC;

            FJKNDHEKEOC = ICHJHNNGLNI.value;
            this.ChangeReceivePvP_Normal(FJKNDHEKEOC);
            return;
        });
        pGVar8 = GameInfo.Instance;
        bVar1 = pGVar8.IsReceivePVP_Normal;
        this.DCEGPPOKGHM = bVar1;
        this.ICHJHNNGLNI.value = bVar1;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Request_List/Normal/Background_Disable");
        pGVar9 = pTVar2.gameObject;
        this.PEMHENOENCJ = pGVar9;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Request_List/Normal/Label_Normal_Disable");
        pGVar9 = pTVar2.gameObject;
        this.HNFHPJLCMGL = pGVar9;
        pUVar3 = pGVar9.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("chat_default_001");
        pUVar3.text = pSVar5;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Request_List/Normal/Checkmark_Disable");
        pGVar9 = pTVar2.gameObject;
        this.GEOGAAGBCHN = pGVar9;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Request_List/Normal/Label_Normal");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("chat_default_001");
        pUVar3.text = pSVar5;
        if ((this.DCEGPPOKGHM) == (false))
        {
            pGVar9 = this.GEOGAAGBCHN;
            UtilityClass.SetActiveSafe(pGVar9, false);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Ok");
        this_01 = pTVar2.GetComponent<UIButton>();
        pLVar10 = this_01.onClick;
        EventDelegate.Add(pLVar10, this.ClickOk);
        pTVar2 = this_01.transform;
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
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Battle_Request);
        return;
    }

    public void ChangeReceivePvP_All(bool HKLNDFMNOHD)
    {
        GameInfo this_00;
        bool LNENGBAHBKI;
        UIToggle this_01;
        GameObject pGVar1;

        this.NDHFONCDOFH = HKLNDFMNOHD;
        this_00 = GameInfo.Instance;
        this_00.IsReceivePVP_All = (this.NDHFONCDOFH) != (false);
        this_01 = this.JLANDGGMJLA;
        if ((this.NDHFONCDOFH) == (false))
        {
            this_01.enabled = false;
            this.IHNBNJOHGFC.enabled = false;
            this.ICHJHNNGLNI.enabled = false;
            pGVar1 = this.PONGDKFEINL;
            UtilityClass.SetActiveSafe(pGVar1, true);
            if ((this.EJJFDHJFIHD) != (false))
            {
                pGVar1 = this.IGOKOFELLFG;
                UtilityClass.SetActiveSafe(pGVar1, true);
            }
            pGVar1 = this.POHINEMDHHD;
            UtilityClass.SetActiveSafe(pGVar1, true);
            UtilityClass.SetActiveSafe(this.KGODCKJHILF, true);
            if ((this.HDJLMIKNCBH) != (false))
            {
                pGVar1 = this.IKAIFDMOEKO;
                UtilityClass.SetActiveSafe(pGVar1, true);
            }
            pGVar1 = this.JDBBAMNNOLF;
            UtilityClass.SetActiveSafe(pGVar1, true);
            UtilityClass.SetActiveSafe(this.PEMHENOENCJ, true);
            if ((this.DCEGPPOKGHM) != (false))
            {
                pGVar1 = this.GEOGAAGBCHN;
                UtilityClass.SetActiveSafe(pGVar1, true);
            }
            pGVar1 = this.HNFHPJLCMGL;
            LNENGBAHBKI = true;
        }
        else
        {
            this_01.enabled = true;
            this.IHNBNJOHGFC.enabled = true;
            this.ICHJHNNGLNI.enabled = true;
            pGVar1 = this.PONGDKFEINL;
            UtilityClass.SetActiveSafe(pGVar1, false);
            UtilityClass.SetActiveSafe(this.IGOKOFELLFG, false);
            UtilityClass.SetActiveSafe(this.POHINEMDHHD, false);
            UtilityClass.SetActiveSafe(this.KGODCKJHILF, false);
            UtilityClass.SetActiveSafe(this.IKAIFDMOEKO, false);
            UtilityClass.SetActiveSafe(this.JDBBAMNNOLF, false);
            UtilityClass.SetActiveSafe(this.PEMHENOENCJ, false);
            UtilityClass.SetActiveSafe(this.GEOGAAGBCHN, false);
            pGVar1 = this.HNFHPJLCMGL;
            LNENGBAHBKI = false;
        }
        UtilityClass.SetActiveSafe(pGVar1, LNENGBAHBKI);
        return;
    }

    public void ChangeReceivePvP_Friend(bool NAOHLPFNBHH)
    {
        GameInfo this_00;

        if ((this.NDHFONCDOFH) == (false))
        {
            return;
        }
        this.EJJFDHJFIHD = NAOHLPFNBHH;
        this_00 = GameInfo.Instance;
        this_00.IsReceivePVP_Friend = (this.EJJFDHJFIHD) != (false);
        return;
    }

    public void ChangeReceivePvP_Guild(bool IKJOGONMNCP)
    {
        GameInfo this_00;
        if ((this.NDHFONCDOFH) == (false))
        {
            return;
        }
        this.HDJLMIKNCBH = IKJOGONMNCP;
        this_00 = GameInfo.Instance;
        this_00.IsReceivePVP_Guild = (this.HDJLMIKNCBH) != (false);
        return;
    }

    public void ChangeReceivePvP_Normal(bool FJKNDHEKEOC)
    {
        GameInfo this_00;

        if ((this.NDHFONCDOFH) == (false))
        {
            return;
        }
        this.DCEGPPOKGHM = FJKNDHEKEOC;
        this_00 = GameInfo.Instance;
        this_00.IsReceivePVP_Normal = (this.DCEGPPOKGHM) != (false);
        return;
    }
}