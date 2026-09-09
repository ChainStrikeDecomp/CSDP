using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_MessageBox_Collection_Recommend : BaseSubUI
{
    private UIToggle[] LIPHGIDDDMA;
    private UILabel OEEBKFALDBH;
    private GameDefine.CharacterTableStr NGGAIBLPEGG;
    private Action<int> NOOEFOBAILD;
    private Action<Dictionary<string, object>> NBBONOHKNIE;
    private int DJFFFDOALDJ;

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIToggle pUVar5;
        UIButton pUVar9;
        List<EventDelegate> pLVar11;
        UIToggle[] pUVar12;
        int uVar13;
        int iStack_68;
        int iStack_64;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("MessageBox/Title/Label_Title");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("collection_txt_0020");
        pUVar2.text = pSVar4;
        uVar13 = 0;
        while (true)
        {
            if ((this.LIPHGIDDDMA.Length) <= (uVar13))
            {
                break;
            }
            var idx = uVar13;
            pUVar12 = this.LIPHGIDDDMA;
            pTVar1 = this.transform;
            iStack_64 = (uVar13) + (1);
            pSVar4 = string.Format("MessageBox/Toggle{0:D2}", iStack_64);
            pTVar1 = pTVar1.Find(pSVar4);
            pUVar5 = pTVar1.GetComponent<UIToggle>();
            pUVar12[uVar13] = pUVar5;
            pUVar12 = this.LIPHGIDDDMA;
            pTVar1 = pUVar12[uVar13].transform;
            pUVar9 = pTVar1.GetComponent<UIButton>();
            pLVar11 = pUVar9.onClick;
            EventDelegate.Set(pLVar11, () => this.SetUserPoint(idx));
            uVar13 = (uVar13) + (1);
        }
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("MessageBox/Label_Score");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.OEEBKFALDBH = pUVar2;
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guild_default_09_4");
        iStack_68 = this.DJFFFDOALDJ;
        pSVar4 = UtilityClass.StrFormat(pSVar4, iStack_68);
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("MessageBox/UI_MessageBox_Recommend_Btn_No");
        pUVar9 = pTVar1.GetComponent<UIButton>();
        pLVar11 = pUVar9.onClick;
        EventDelegate.Set(pLVar11, this.CustomBackFunction);
        pTVar1 = pUVar9.transform;
        pTVar1 = pTVar1.Find("Label_No");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0008");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("MessageBox/UI_MessageBox_Recommend_Btn_Yes");
        pUVar9 = pTVar1.GetComponent<UIButton>();
        pLVar11 = pUVar9.onClick;
        EventDelegate.Set(pLVar11, this.ClickOk);
        pTVar1 = pUVar9.transform;
        pTVar1 = pTVar1.Find("Label_Yes");
        if ((pTVar1) != (null))
        {
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("common0001");
            if ((pUVar2) != (null))
            {
                pUVar2.text = pSVar4;
                return;
            }
        }
    }

    public override void CustomBackFunction()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_MessageBox_Collection_Recommend);
        return;
    }

    public UI_MessageBox_Collection_Recommend()
    {
        UIToggle[] pUVar1;

        pUVar1 = new UIToggle[5];
        this.LIPHGIDDDMA = pUVar1;
        return;
    }

    public void ClickOk()
    {
        int IHPAGGKEFLD;
        short sVar1;
        short sVar2;
        NetworkManager this_00;
        HttpData_CollectionCharacterWriteGrade this_01;

        this_00 = NetworkManager.Instance;
        IHPAGGKEFLD = this.DJFFFDOALDJ;
        sVar1 = this.NGGAIBLPEGG.mCharacterGroupUID;
        sVar2 = this.NGGAIBLPEGG.mAttackRangeTableID;
        this_01 = new(sVar1, sVar2, IHPAGGKEFLD);
        this_00.SendPacket<HttpData_CollectionCharacterWriteGrade>(this_01, (KPKFOPLHEJN) =>
        {
            if ((this.NBBONOHKNIE) != (null))
            {
                this.NBBONOHKNIE.Invoke(KPKFOPLHEJN);
            }
            if ((this.NOOEFOBAILD) != (null))
            {
                this.NOOEFOBAILD.Invoke(this.DJFFFDOALDJ);
            }
            this.CustomBackFunction();
            return;
        }, true);
        return;
    }

    public void SetCharInfo(CharacterTableStr OAPADMMDIGJ, int IMGKIIOIJLD, Action<int> KJDLAMCDLFA, Action<Dictionary<string, object>> CLMJEMIFADL)
    {
        this.NGGAIBLPEGG = OAPADMMDIGJ;
        this.NOOEFOBAILD = KJDLAMCDLFA;
        this.NBBONOHKNIE = CLMJEMIFADL;
        this.DJFFFDOALDJ = IMGKIIOIJLD;
        this.SetUserPoint((IMGKIIOIJLD) + (-(1)));
        return;
    }

    public void SetUserPoint(int LCGDOCKGKMG)
    {
        TableManager this_00;
        string pSVar2;
        UILabel this_01;
        UIToggle[] pUVar3;
        uint uVar4;
        int iStack_44;

        uVar4 = 0;
        this.DJFFFDOALDJ = (LCGDOCKGKMG) + (1);
        while (true)
        {
            if ((this.LIPHGIDDDMA.Length) <= (uVar4))
            {
                break;
            }
            pUVar3 = this.LIPHGIDDDMA;
            pUVar3[uVar4].value = (uVar4) <= (LCGDOCKGKMG);
            uVar4 = (uVar4) + (1);
        }
        this_01 = this.OEEBKFALDBH;
        this_00 = TableManager.Instance;
        pSVar2 = this_00.GetDescription("guild_default_09_4");
        iStack_44 = (LCGDOCKGKMG) + (1);
        pSVar2 = UtilityClass.StrFormat(pSVar2, iStack_44);
        this_01.text = pSVar2;
        return;
    }
}