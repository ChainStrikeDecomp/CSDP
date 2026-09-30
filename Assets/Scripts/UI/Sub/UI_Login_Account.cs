using hive;
using static EventDelegate;
using UnityEngine;
using static hive.AuthV4;
using System;
using Unity.VisualScripting;

public class UI_Login_Account : BaseSubUI
{
    private AuthV4.onAuthV4SignIn MLGGBJFANOP;

    public void Init(onAuthV4SignIn CLMJEMIFADL)
    {
        this.MLGGBJFANOP = CLMJEMIFADL;
        return;
    }

    public override void Awake()
    {
        bool bVar1;
        bool bVar2;
        bool bVar3;
        Transform pTVar4;
        UILabel pUVar5;
        TableManager pTVar6;
        string pSVar7;
        GameObject pGVar8;
        UIButton pUVar9;
        int uVar11;
        int ALEHIMACIFI;

        base.Awake();
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Title/Label_Title");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("title0008");
        pUVar5.text = pSVar7;
        pTVar4 = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_Hive");
        pGVar8 = pTVar4.gameObject;
        pTVar4 = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_Hive/Label_Hive");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("game_option_008");
        pUVar5.text = pSVar7;
        pUVar9 = pGVar8.GetComponent<UIButton>();
        EventDelegate.Set(pUVar9.onClick, () =>
        {
            this.OnClick_IDP_Selection(AuthV4.ProviderType.HIVE);
            return;
        });
        bVar1 = HiveV4Info.IsProvidedType(AuthV4.ProviderType.HIVE);
        UtilityClass.SetActiveSafe(pGVar8, bVar1);
        bVar1 = HiveV4Info.IsProvidedType(AuthV4.ProviderType.HIVE);
        pTVar4 = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_Facebook");
        pGVar8 = pTVar4.gameObject;
        pTVar4 = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_Facebook/Label_Facebook");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("title0009");
        pUVar5.text = pSVar7;
        pUVar9 = pGVar8.GetComponent<UIButton>();
        EventDelegate.Set(pUVar9.onClick, () =>
        {
            this.OnClick_IDP_Selection(AuthV4.ProviderType.FACEBOOK);
            return;
        });
        bVar2 = HiveV4Info.IsProvidedType(AuthV4.ProviderType.FACEBOOK);
        UtilityClass.SetActiveSafe(pGVar8, bVar2);
        bVar2 = HiveV4Info.IsProvidedType(AuthV4.ProviderType.FACEBOOK);
        uVar11 = 1;
        if ((bVar1) != false)
        {
            uVar11 = 2;
        }
        if (!(bVar2))
        {
            uVar11 = bVar1 ? 1 : 0;
        }
        pTVar4 = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_Google");
        pGVar8 = pTVar4.gameObject;
        pTVar4 = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_Google/Label_Google");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("title0011");
        pUVar5.text = pSVar7;
        pUVar9 = pGVar8.GetComponent<UIButton>();
        EventDelegate.Set(pUVar9.onClick, () =>
        {
            this.OnClick_IDP_Selection(AuthV4.ProviderType.GOOGLE);
            return;
        });
        bVar1 = HiveV4Info.IsProvidedType(AuthV4.ProviderType.GOOGLE);
        UtilityClass.SetActiveSafe(pGVar8, bVar1);
        bVar1 = HiveV4Info.IsProvidedType(AuthV4.ProviderType.GOOGLE);
        pTVar4 = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_IOS");
        pGVar8 = pTVar4.gameObject;
        pTVar4 = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_IOS/Label_IOS");
        pUVar5 = pTVar4.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("title0010");
        pUVar5.text = pSVar7;
        pUVar9 = pGVar8.GetComponent<UIButton>();
        EventDelegate.Set(pUVar9.onClick, () =>
        {
            this.OnClick_IDP_Selection(AuthV4.ProviderType.APPLE);
            return;
        });
        bVar2 = HiveV4Info.IsProvidedType(AuthV4.ProviderType.APPLE);
        UtilityClass.SetActiveSafe(pGVar8, bVar2);
        bVar2 = HiveV4Info.IsProvidedType(AuthV4.ProviderType.APPLE);
        pTVar4 = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_Apple");
        pGVar8 = pTVar4.gameObject;
        pUVar9 = pGVar8.GetComponent<UIButton>();
        EventDelegate.Set(pUVar9.onClick, () =>
        {
            this.OnClick_IDP_Selection(AuthV4.ProviderType.SIGNIN_APPLE);
            return;
        });
        bVar3 = HiveV4Info.IsProvidedType(AuthV4.ProviderType.SIGNIN_APPLE);
        UtilityClass.SetActiveSafe(pGVar8, bVar3);
        bVar3 = HiveV4Info.IsProvidedType(AuthV4.ProviderType.SIGNIN_APPLE);
        pTVar4 = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_Guest");
        pGVar8 = pTVar4.gameObject;
        ALEHIMACIFI = (uVar11) + ((bVar1 ? 1 : 0) + ((bVar2 ? 1 : 0) + (bVar3 ? 1 : 0)));
        bVar1 = HiveV4Info.IsBlockCreateGuestUser;
        if (bVar1)
        {
            UtilityClass.SetActiveSafe(pGVar8, false);
        }
        else
        {
            pTVar4 = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_Guest/Label_Guest");
            pUVar5 = pTVar4.GetComponent<UILabel>();
            pTVar6 = TableManager.Instance;
            pSVar7 = pTVar6.GetDescription("server_msg0019");
            pUVar5.text = pSVar7;
            pUVar9 = pGVar8.GetComponent<UIButton>();
            EventDelegate.Set(pUVar9.onClick, () =>
            {
                CommonMessageBox this_00;
                TableManager this_01;
                string NIALLLEJJJA;
                string AACDGMKJPIM;

                this_00 = CommonMessageBox.Instance;
                this_01 = TableManager.Instance;
                NIALLLEJJJA = this_01.GetDescription("common_msg0038");
                AACDGMKJPIM = String.Empty;
                this_00.ShowYesNo_1(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, "common0011", "common0012", (PIMCCONDLBI) =>
                {
                    if ((PIMCCONDLBI) == (UI_MessageBox.Action.Yes))
                    {
                        OnClick_IDP_Selection(AuthV4.ProviderType.GUEST);
                        return;
                    }
                    return;
                });
                return;
            });
            bVar1 = HiveV4Info.IsProvidedType(AuthV4.ProviderType.GUEST);
            UtilityClass.SetActiveSafe(pGVar8, bVar1);
            bVar1 = HiveV4Info.IsProvidedType(AuthV4.ProviderType.GUEST);
            ALEHIMACIFI = (ALEHIMACIFI) + (bVar1 ? 1 : 0);
        }
#if CSDP_CUSTOM_SERVER_LIST
        this.SetupLocalLogin(ref ALEHIMACIFI);
#endif
        this.AdjustLayout(ALEHIMACIFI);
        return;
    }

#if CSDP_CUSTOM_SERVER_LIST
    public void SetupLocalLogin(ref int buttonCount)
    {
        var localButton = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_Local");
        var localLabel = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_Local/Label_Guest");
        localLabel.GetComponent<UILabel>().text = "Local User";
        var buttonObject = localButton.gameObject.GetComponent<UIButton>();
        EventDelegate.Set(buttonObject.onClick, () =>
        {
            this.OnClick_IDP_Selection(AuthV4.ProviderType.LOCAL);
            return;
        });
        var bVar2 = HiveV4Info.IsProvidedType(AuthV4.ProviderType.LOCAL);
        UtilityClass.SetActiveSafe(localButton.gameObject, bVar2);
        buttonCount += bVar2 ? 1 : 0;

        localButton = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_Local_Other");
        localLabel = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_Local_Other/Label_Guest");
        localLabel.GetComponent<UILabel>().text = "Local User (Alt ID)";
        buttonObject = localButton.gameObject.GetComponent<UIButton>();
        EventDelegate.Set(buttonObject.onClick, () =>
        {
            this.OnClick_IDP_Selection(AuthV4.ProviderType.LOCAL_OTHER);
            return;
        });
        bVar2 = HiveV4Info.IsProvidedType(AuthV4.ProviderType.LOCAL_OTHER);
        UtilityClass.SetActiveSafe(localButton.gameObject, bVar2);
        buttonCount += bVar2 ? 1 : 0;

        localButton = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_Unity");
        localLabel = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_Unity/Label_Guest");
        localLabel.GetComponent<UILabel>().text = "Unity Login";
        buttonObject = localButton.gameObject.GetComponent<UIButton>();
        EventDelegate.Set(buttonObject.onClick, () =>
        {
            this.OnClick_IDP_Selection(AuthV4.ProviderType.UNITY);
            return;
        });
        bVar2 = HiveV4Info.IsProvidedType(AuthV4.ProviderType.UNITY);
        UtilityClass.SetActiveSafe(localButton.gameObject, bVar2);
        buttonCount += bVar2 ? 1 : 0;
    }
#endif

    public void AdjustLayout(int ALEHIMACIFI)
    {
        Vector3 value;
        int iVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        string MOBPMGIGFHI;
        Transform pTVar5;
        UIWidget pUVar6;
        Transform pTVar7;
        UIWidget this_00;
        Transform pTVar8;
        float fVar11;
        Vector3 VVar12;
        Vector3 VVar13;
        Vector3 VVar14;
        Vector3 VStack_90;
        Vector3 VStack_80;
        int iStack_44;

        iStack_44 = ALEHIMACIFI;
        MOBPMGIGFHI = iStack_44.ToString();
        UtilityClass.DeviceTestLogger("IDP UI", MOBPMGIGFHI);
        pTVar5 = this.LOOBBJGDEEF.Find("Buttons/Grid/Button_Hive/Background");
        pUVar6 = pTVar5.GetComponent<UISprite>();
        iVar2 = pUVar6.height;
        pTVar5 = this.LOOBBJGDEEF.Find("Buttons");
        pTVar7 = this.LOOBBJGDEEF.Find("Title");
        pUVar6 = pTVar7.GetComponent<UISprite>();
        pTVar7 = this.LOOBBJGDEEF.Find("Background");
        this_00 = pTVar7.GetComponent<UISprite>();
        iVar3 = this_00.height;
        iVar1 = iStack_44;
        iVar4 = pUVar6.height;
        this_00.height = (iVar4) + (((iVar1) * ((iVar2) + (0x19))) + (0x19));
        iVar2 = this_00.height;
        pTVar7 = pUVar6.transform;
        pTVar8 = pUVar6.transform;
        VVar12 = pTVar8.localPosition;
        pTVar8 = pUVar6.transform;
        VVar13 = pTVar8.localPosition;
        fVar11 = ((iVar3) - (iVar2)) * (0.5f);
        pTVar8 = pUVar6.transform;
        VVar14 = pTVar8.localPosition;
        VVar12.z = VVar14.z;
        VVar12.y = (VVar13.y) - (fVar11);
        VStack_80 = VVar12;
        VVar13.z = VStack_80.z;
        VVar13.x = VStack_80.x;
        VVar13.y = VStack_80.y;
        pTVar7.localPosition = VVar13;
        if ((pTVar5) != (null))
        {
            VVar12 = pTVar5.localPosition;
            VVar14.x = VVar12.x;
            VVar12 = pTVar5.localPosition;
            VVar13 = pTVar5.localPosition;
            VVar14.z = VVar13.z;
            VVar14.y = (VVar12.y) - (fVar11);
            VStack_90 = VVar14;
            value.z = VStack_90.z;
            value.x = VStack_90.x;
            value.y = VStack_90.y;
            pTVar5.localPosition = value;
            return;
        }
    }

    public void OnClick_IDP_Selection(ProviderType OMFLOJFMKNO)
    {
        bool bVar2;
        NetworkManager this_00;
        UIManager this_01;
        UI_Title this_02;
        CommonMessageBox this_03;
        TableManager this_04;
        string NIALLLEJJJA;
        ProviderType this_05;
        onAuthV4SignIn EDOCOAAIJMP;

        this_05 = OMFLOJFMKNO;
        this_00 = NetworkManager.Instance;
        bVar2 = this_00.CheckNetworkState();
        if (!(bVar2))
        {
            this_03 = CommonMessageBox.Instance;
            this_04 = TableManager.Instance;
            if ((this_04) != (null))
            {
                NIALLLEJJJA = this_04.GetDescription("common_msg0022");
                if ((this_03) != (null))
                {
                    this_03.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                    return;
                }
            }
        }
        if ((this.MLGGBJFANOP) == (null))
        {
            return;
        }
        bVar2 = EditorGameOption.IsValidAccountSimulatorInEditor;
        if (!(bVar2))
        {
            HiveV4Info.LastAttemptedProviderType = OMFLOJFMKNO;
            EDOCOAAIJMP = this.MLGGBJFANOP;
            AuthV4.signIn(OMFLOJFMKNO, EDOCOAAIJMP);
            Close();
            return;
        }
        this_01 = UIManager.Instance;
        this_02 = this_01.GetCurrentMainUI() as UI_Title;
        EDOCOAAIJMP = null;
        bVar2 = this_02 != null;
        if (bVar2)
        {
            this_02.SetStateForTest(UI_Title.eSTATE.TOUCH_TO_SCREEN);
        }
        Close();
        return;
    }
    
    private void Close()
    {
        var this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Login_Account);
        return;
    }
}