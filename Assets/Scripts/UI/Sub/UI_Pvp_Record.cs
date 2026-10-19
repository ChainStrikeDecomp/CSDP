using UnityEngine;
using static UI_Sort;

public class UI_Pvp_Record : BaseSubUI
{
    private UI_Pvp_Record_Defense DOPBHBIJDHF;
    private UI_Pvp_Record_Record IMIHPIJEAPK;
    private UI_Sort DBCNKGIAGDM;

    public enum eSTATE
    {
        DEFENSE = 0,
        RECORD = 1
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager pTVar2;
        string pSVar3;
        GameObject pGVar4;
        UI_Sort this_01;
        MenuData[] EEMFCPFOACA;
        UI_Pvp_Record_Defense this_02;
        UI_Pvp_Record_Record pUVar7;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_List_Defence/Scroll View/Bar00/Group_Result/Lose/Icon");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_List_Defence/Scroll View/Bar00/Group_Result/Win/Icon");
        UIUtilityClass.SetTextImageSprite_1(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("TitleBar/Label_TabTitle");
        this_00 = pTVar1.GetComponent<UILabel>();
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("rankgame_0015");
        this_00.text = pSVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("TitleBar/Btn_DropList");
        pGVar4 = pTVar1.gameObject;
        this_01 = pGVar4.AddComponent<UI_Sort>();
        this.DBCNKGIAGDM = this_01;
        EEMFCPFOACA = new UI_Sort.MenuData[2];
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("rankgame_0015");
        var pSStack_60 = new MenuData();
        Inlined.FUN_01db5c10(ref pSStack_60, pSVar3, () =>
        {
            this.SetState(eSTATE.DEFENSE);
            return;
        });
        EEMFCPFOACA[0] = pSStack_60;
        pTVar2 = TableManager.Instance;
        pSVar3 = pTVar2.GetDescription("rankgame_0016");
        var pSStack_70 = new MenuData();
        Inlined.FUN_01db5c10(ref pSStack_70, pSVar3, () =>
        {
            this.SetState(eSTATE.RECORD);
            return;
        });
        EEMFCPFOACA[1] = pSStack_70;
        this_01.Init(EEMFCPFOACA);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_List_Defence");
        pGVar4 = pTVar1.gameObject;
        this_02 = pGVar4.AddComponent<UI_Pvp_Record_Defense>();
        this.DOPBHBIJDHF = this_02;
        pGVar4 = this_02.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, true);
        this.DOPBHBIJDHF.Init();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_List_Record");
        pGVar4 = pTVar1.gameObject;
        pUVar7 = pGVar4.AddComponent<UI_Pvp_Record_Record>();
        this.IMIHPIJEAPK = pUVar7;
        pGVar4 = this.DOPBHBIJDHF.gameObject;
        UtilityClass.SetActiveSafe(pGVar4, true);
        this.IMIHPIJEAPK.Init();
        return;
    }

    public void SetData()
    {
        bool bVar1;
        PvPManager this_00;

        this_00 = PvPManager.Instance;
        bVar1 = this_00.IsChangedSeason();
        if ((this.DBCNKGIAGDM) != (null))
        {
            this.DBCNKGIAGDM.SetState(bVar1 ? 1 : 0);
            return;
        }
    }

    public void SetState(UI_Pvp_Record.eSTATE HJPNBNKHEJO)
    {
        GameObject pGVar1;

        pGVar1 = this.DOPBHBIJDHF.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.IMIHPIJEAPK.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        if ((HJPNBNKHEJO) == (eSTATE.RECORD))
        {
            pGVar1 = this.IMIHPIJEAPK.gameObject;
            UtilityClass.SetActiveSafe(pGVar1, true);
            this.IMIHPIJEAPK.SetData();
            return;
        }
        if ((HJPNBNKHEJO) != (eSTATE.DEFENSE))
        {
            return;
        }
        pGVar1 = this.DOPBHBIJDHF.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        this.DOPBHBIJDHF.SetData();
        return;
    }
}