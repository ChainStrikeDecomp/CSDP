using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Settings_Reset_Popup : BaseSubUI
{
    private const int EMPGLGHOKHJ = 6;
    private UILabel MNAPDPFHGHC;
    private UIInput AKIBHPAOGNL;
    private string ILGAKCJIMCL;

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIInput pUVar5;
        UIButton pUVar6;
        List<EventDelegate> pLVar8;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Title/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("game_option_033");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Info");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("game_option_050");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Caution/Icon01/Label_Delete");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("game_option_052");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Caution/Icon02/Label_Impossible");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("game_option_053");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Key_Input/Label_Key");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("game_option_054");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Key_Input/Label_Num");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.MNAPDPFHGHC = pUVar2;
        this.SetRandomKey();
        this.MNAPDPFHGHC.text = this.ILGAKCJIMCL;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Key_Input/Input_Bg");
        pUVar5 = pTVar1.GetComponent<UIInput>();
        this.AKIBHPAOGNL = pUVar5;
        pUVar5.selectAllTextOnFocus = false;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Ok");
        pUVar6 = pTVar1.GetComponent<UIButton>();
        pLVar8 = pUVar6.onClick;
        EventDelegate.Add(pLVar8, () =>
        {
            bool bVar2;
            string pSVar3;
            string pSVar4;
            CommonMessageBox pCVar5;
            TableManager pTVar6;

            pSVar3 = this.AKIBHPAOGNL.value;
            pSVar4 = Environment.NewLine;
            pSVar3 = pSVar3.Replace(pSVar4, string.Empty);
            bVar2 = this.ILGAKCJIMCL.Equals(pSVar3);
            if (bVar2)
            {
                pCVar5 = CommonMessageBox.Instance;
                pTVar6 = TableManager.Instance;
                pSVar3 = pTVar6.GetDescription("game_option_070");
                pSVar4 = String.Empty;
                pCVar5.ShowYesNo(pSVar3, pSVar4, pSVar4, (UI_MessageBox.Action HAIGDEJKPGC) =>
                {
                    if ((HAIGDEJKPGC) == (UI_MessageBox.Action.Yes))
                    {
                        this.GameReset();
                        return;
                    }
                    return;
                });
                return;
            }
            pCVar5 = CommonMessageBox.Instance;
            pTVar6 = TableManager.Instance;
            pSVar3 = pTVar6.GetDescription("game_option_057");
            pSVar4 = String.Empty;
            pCVar5.ShowOk(pSVar3, pSVar4, pSVar4, (_) => { });
            return;
        });
        pTVar1 = pUVar6.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("game_option_055");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Cancel");
        pUVar6 = pTVar1.GetComponent<UIButton>();
        pLVar8 = pUVar6.onClick;
        EventDelegate.Add(pLVar8, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Reset_Popup);
            return;
        });
        pTVar1 = pUVar6.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0008");
        pUVar2.text = pSVar4;
        return;
    }

    public void SetRandomKey()
    {
        int value;
        StringBuilder this_00;
        RandomClass this_01;
        string pSVar1;
        int iVar2;

        this_00 = new();
        iVar2 = 6;
        do
        {
            this_01 = RandomClass.Instance;
            value = this_01.Random_BaseInt(0, 10, false);
            this_00.Append(value);
            iVar2 = (iVar2) + (-(1));
        } while ((iVar2) != (0));
        pSVar1 = this_00.ToString();
        this.ILGAKCJIMCL = pSVar1;
        return;
    }

    public void GameReset()
    {
        NetworkManager this_00;
        HttpData_DBReset BMNGCPCMGPJ;

        this_00 = NetworkManager.Instance;
        BMNGCPCMGPJ = new();
        this_00.SendPacket<HttpData_DBReset>(BMNGCPCMGPJ, (Dictionary<string, object> IHDIMAPMCNH) =>
        {
            CommonMessageBox this_00;
            TableManager this_01;
            string NIALLLEJJJA;
            string AACDGMKJPIM;

            this_00 = CommonMessageBox.Instance;
            this_01 = TableManager.Instance;
            NIALLLEJJJA = this_01.GetDescription("game_option_056");
            AACDGMKJPIM = String.Empty;
            this_00.ShowOk(NIALLLEJJJA, AACDGMKJPIM, AACDGMKJPIM, (UI_MessageBox.Action HAIGDEJKPGC) =>
            {
                GameInfo pGVar1;
                UPSceneManager this_00;

                pGVar1 = GameInfo.Instance;
                pGVar1.RemoveMyPartyMemberAll();
                pGVar1 = GameInfo.Instance;
                pGVar1.DeleteMyPartySlotPos();
                LocalPlayerData.ResetLocalDataByAccount();
                this_00 = UPSceneManager.Instance;
                this_00.GameStart(true);
                return;
            });
            return;
        }, true);
        return;
    }
}