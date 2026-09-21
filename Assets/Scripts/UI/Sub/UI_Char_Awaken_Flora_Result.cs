using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Char_Awaken_Flora_Result : BaseSubUI
{
    private UI_UPGridReuse OKANNJAGFLH;
    private List<GameDefine.CharacterObj> FDGKBPBCIPO;
    private List<int> CGDEOOBEHGJ;
    private Action AFFKGKJAOPD;

    public class Slot : MonoBehaviour
    {
        public void SetData(CharacterObj EANLOPNHBIE, int IKNPJEDDCOB)
        {
            int uVar1;
            int BNIBFABJFMI;
            GameObject pGVar2;
            TableManager pTVar3;
            Transform pTVar4;
            UILabel pUVar5;
            UISprite AFGHGGHIJIN;
            string ppSVar7;
            string pSVar8;
            int iVar9;
            int iStack_1d4;
            CharacterTableStr GStack_118;

            pGVar2 = this.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, (0) < (IKNPJEDDCOB));
            pTVar3 = TableManager.Instance;
            var auStack_1d0 = pTVar3.GetCharacterTable(EANLOPNHBIE.mID);
            GStack_118 = auStack_1d0;
            uVar1 = (GStack_118.mGrade) - (1);
            if ((uVar1) < (3))
            {
                ppSVar7 = new string[] { "shop_51001_f", "shop_51002_f", "shop_51003" }[uVar1];
            }
            else
            {
                ppSVar7 = "shop_51004";
                if ((GStack_118.mGrade) != (4))
                {
                    ppSVar7 = "shop_51005";
                }
            }
            pSVar8 = ppSVar7;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Label_Name");
            pUVar5 = pTVar4.GetComponent<UILabel>();
            pTVar3 = TableManager.Instance;
            pSVar8 = pTVar3.GetDescription(pSVar8);
            pUVar5.text = pSVar8;
            iVar9 = 0;
            do
            {
                pSVar8 = UtilityClass.StrFormat("Flora_Awaken/GradeGroup/Grade{0}", iVar9);
                pTVar4 = this.transform;
                pTVar4 = pTVar4.Find(pSVar8);
                pGVar2 = pTVar4.gameObject;
                UtilityClass.SetActiveSafe(pGVar2, (iVar9) < (GStack_118.mGrade));
                iVar9 = (iVar9) + (1);
            } while ((iVar9) != (5));
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Label_Name/Label_Count");
            pUVar5 = pTVar4.GetComponent<UILabel>();
            iStack_1d4 = IKNPJEDDCOB;
            pSVar8 = UtilityClass.StrFormat("x{0}", iStack_1d4);
            pUVar5.text = pSVar8;
            pTVar3 = TableManager.Instance;
            BNIBFABJFMI = Inlined.FUN_01a25718(GStack_118);
            var auStack_1d0_1 = pTVar3.GetCharResourceTable(BNIBFABJFMI);
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Flora_Awaken/Portrait");
            if ((pTVar4) != (null))
            {
                AFGHGGHIJIN = pTVar4.GetComponent<UISprite>();
                UIUtilityClass.SetSprite(auStack_1d0_1.mPortraitSprite, AFGHGGHIJIN);
                return;
            }
        }
    }

    public override void CustomBackFunction()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Flora_Result);
        if ((this.AFFKGKJAOPD) != (null))
        {
            this.AFFKGKJAOPD.Invoke();
            return;
        }
        return;
    }

    public void SetData(List<CharacterObj> IHIGGLEEMHF, List<int> OEHFFOJANAO, Action GOMPDKDLENA)
    {
        int NFCBLLCLGHM;
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UI_UPGridReuse pUVar5;
        UI_UPGridReuse this_02;
        List<EventDelegate> GKMEFHBPPKM;

        this.CGDEOOBEHGJ = OEHFFOJANAO;
        this.AFFKGKJAOPD = GOMPDKDLENA;
        this.FDGKBPBCIPO = IHIGGLEEMHF;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Title/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_260_f");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/List/Grid");
        pUVar5 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = pUVar5;
        pUVar5.InitSlots<Slot>(this.InitScrollItem);
        this_02 = this.OKANNJAGFLH;
        NFCBLLCLGHM = this.FDGKBPBCIPO.Count;
        this_02.UpdateSlotDatas(NFCBLLCLGHM);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/UI_Char_Awaken_Flora_Result_Btn_Ok");
        var pUVar5_1 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar5_1.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickOk);
        pTVar1 = pUVar5_1.transform;
        pTVar1 = pTVar1.Find("Label_No");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("common0001");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base");
        var pUVar5_2 = pTVar1.GetComponent<UIPlayTween>();
        pUVar5_2.Play(true);
        SoundHelper.Play("se_ui_pop", 0.0f);
        return;
    }

    public void InitScrollItem(GameObject KPABBBGBLAP, int LCGDOCKGKMG)
    {
        int IKNPJEDDCOB;
        Slot this_00;
        CharacterObj GStack_1c0;
        CharacterObj GStack_100;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        GStack_100 = this.FDGKBPBCIPO[LCGDOCKGKMG];
        IKNPJEDDCOB = this.CGDEOOBEHGJ[LCGDOCKGKMG];
        GStack_1c0 = GStack_100;
        this_00.SetData(GStack_1c0, IKNPJEDDCOB);
        return;
    }

    public void ClickOk()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Char_Awaken_Flora_Result);
        if ((this.AFFKGKJAOPD) != (null))
        {
            this.AFFKGKJAOPD.Invoke();
            return;
        }
        return;
    }

}