using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_GuildReceiveSlot : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private UISprite PMMKEBLHHKF;
    private UILabel LJGPIBIDCMC;
    private UILabel NDABBJBOLIL;
    private UISprite JDALNKJBBFG;
    private UILabel OKKNEEEMFFN;
    private UILabel MLEAPCECIFC;
    private UIButton CNPKJOIKLAJ;
    private UIButton JCPPCIKAJKM;
    private Action ALENGOLELHN;
    private GameDefine.GuildUserObj OFLKLGGPAJH;

    public void Awake()
    {
        Transform pTVar1;
        UISprite pUVar2;
        UILabel pUVar3;
        UIButton pUVar4;
        TableManager pTVar6;
        string pSVar7;
        List<EventDelegate> pLVar8;

        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pTVar1 = pTVar1.Find("Item/Profile/Image");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.PMMKEBLHHKF = pUVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Item/Lv_Guild/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Item/Lv_Guild/Label_Last");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.NDABBJBOLIL = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Item/League/Icon_Rank");
        pUVar2 = pTVar1.GetComponent<UISprite>();
        this.JDALNKJBBFG = pUVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Item/League/Label_Class");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.OKKNEEEMFFN = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Item/League/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.MLEAPCECIFC = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Item/Btn_Ok_No/Btn_Ok");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.CNPKJOIKLAJ = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Item/Btn_Ok_No/Btn_No");
        pUVar4 = pTVar1.GetComponent<UIButton>();
        this.JCPPCIKAJKM = pUVar4;
        pLVar8 = this.CNPKJOIKLAJ.onClick;
        EventDelegate.Set(pLVar8, this.ClickAccept);
        pLVar8 = this.JCPPCIKAJKM.onClick;
        EventDelegate.Set(pLVar8, this.ClickRefuse);
        pTVar1 = this.JJMOAMBLDHO.Find("Item/Btn_Ok_No/Btn_Ok/Background/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("friend_default_014");
        pUVar3.text = pSVar7;
        pTVar1 = this.JJMOAMBLDHO.Find("Item/Btn_Ok_No/Btn_No/Background/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar6 = TableManager.Instance;
        pSVar7 = pTVar6.GetDescription("friend_default_017");
        pUVar3.text = pSVar7;
        return;
    }

    public void ClickAccept()
    {
        throw new NotImplementedException();
    }

    public void ClickRefuse()
    {
        throw new NotImplementedException();
    }

    public void Set(GuildUserObj HCOOKEDGMBE, Action NCIODAOGKLP)
    {
        int DHNFBELIMPJ;
        int AKHHOHBLDIO;
        int iVar2;
        TableManager pTVar3;
        string pSVar4;
        TableManager this_00;
        UISprite pUVar6;
        UILabel pUVar7;
        long GCLCHDOCDKG;
        int piVar8;
        PvpGrade GStack_a8;
        PvpGrade GStack_80;
        TimeSpan TStack_58;
        int GStack_80_00;

        this.OFLKLGGPAJH = HCOOKEDGMBE;
        this.ALENGOLELHN = NCIODAOGKLP;
        pUVar6 = this.PMMKEBLHHKF;
        DHNFBELIMPJ = this.OFLKLGGPAJH.mRepresentativeCharId;
        AKHHOHBLDIO = this.OFLKLGGPAJH.mRepresentativeCostumeId;
        UIUtilityClass.SetSprite_RepresentativeCharacter(DHNFBELIMPJ, pUVar6, AKHHOHBLDIO);
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("battleready0021");
        pSVar4 = UtilityClass.StrFormat(pSVar4, this.OFLKLGGPAJH.mLevel);
        pUVar7 = this.LJGPIBIDCMC;
        pSVar4 = UtilityClass.StrFormat_1("{0} {1}", pSVar4, this.OFLKLGGPAJH.mNickname);
        pUVar7.text = pSVar4;
        GCLCHDOCDKG = this.OFLKLGGPAJH.mLastLoginTime;
        TStack_58 = ServerTimeInfo.TempGetLastTimeSpan(GCLCHDOCDKG);
        iVar2 = Inlined.FUN_00fafb4c(TStack_58);
        pUVar7 = this.NDABBJBOLIL;
        if ((iVar2) < (1))
        {
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("friend_default_010");
            iVar2 = Inlined.FUN_00fafb78(TStack_58);
            if ((iVar2) < (1))
            {
                GStack_80_00 = 1;
            }
            else
            {
                GStack_80_00 = Inlined.FUN_00fafb78(TStack_58);
            }
        }
        else
        {
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription("friend_default_011");
            GStack_80_00 = Inlined.FUN_00fafb4c(TStack_58);
        }
        pSVar4 = UtilityClass.StrFormat(pSVar4, GStack_80_00);
        pUVar7.text = pSVar4;
        pUVar6 = this.JDALNKJBBFG;
        pTVar3 = TableManager.Instance;
        piVar8 = this.OFLKLGGPAJH.mBattleScore;
        GStack_80 = pTVar3.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, piVar8);
        pSVar4 = UIUtilityClass.GetSpriteName_PvpGrade(GStack_80.mPvp_grade);
        pUVar6.spriteName = pSVar4;
        pUVar7 = this.OKKNEEEMFFN;
        pTVar3 = TableManager.Instance;
        this_00 = TableManager.Instance;
        GStack_a8 = this_00.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, this.OFLKLGGPAJH.mBattleScore);
        pSVar4 = pTVar3.GetDescription(GStack_a8.mDescription);
        pUVar7.text = pSVar4;
        pUVar7 = this.MLEAPCECIFC;
        pSVar4 = Inlined.FUN_024e6208(piVar8, "N0");
        pUVar7.text = pSVar4;
        return;
    }
}