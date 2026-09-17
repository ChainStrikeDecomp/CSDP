using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_GuildMemberSlot : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private UISprite PMMKEBLHHKF;
    private UILabel LJGPIBIDCMC;
    private UILabel AMNGKIHHBAB;
    private UILabel FCPJALFIOKD;
    private UISprite MGHIAHPGFPB;
    private UILabel EDPMJOLCNFH;
    private UILabel OEEBKFALDBH;
    private UIButton JHENLFLHMDE;
    private UIButton IHICMIKPLJM;
    private UIButton FKAPBEFNLDH;
    private UIToggle MIICLAINCEL;
    private GameObject[] DMPCMDKELOG;
    private Action BIHIAPIOELA;
    private GameDefine.GuildUserObj OFLKLGGPAJH;
    private GameObject BFMEINFIHNB;
    private GameObject BNKCPCLJOOD;
    private int PBPGMLGEAFP;
    private UI_Community KPOHJPCKGGA;

    public void Awake()
    {
        Transform pTVar2;
        UISprite pUVar3;
        UILabel pUVar4;
        UIButton pUVar5;
        GameObject pGVar6;
        UIToggle pUVar7;
        GameObject[] pGVar9;
        UIManager this_00;
        UI_Community pUVar12;
        TableManager pTVar13;
        string pSVar14;
        List<EventDelegate> pLVar15;

        pTVar2 = this.transform;
        this.JJMOAMBLDHO = pTVar2;
        pTVar2 = pTVar2.Find("Item/Profile/Image");
        pUVar3 = pTVar2.GetComponent<UISprite>();
        this.PMMKEBLHHKF = pUVar3;
        pTVar2 = this.JJMOAMBLDHO.Find("Item/Lv_Guild/Label_Name");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Item/Lv_Guild/Label_Online");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.AMNGKIHHBAB = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Item/Lv_Guild/Label_Last");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.FCPJALFIOKD = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Item/League/Icon_Rank");
        pUVar3 = pTVar2.GetComponent<UISprite>();
        this.MGHIAHPGFPB = pUVar3;
        pTVar2 = this.JJMOAMBLDHO.Find("Item/League/Label_Class");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.EDPMJOLCNFH = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Item/League/Label_Num");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        this.OEEBKFALDBH = pUVar4;
        pTVar2 = this.JJMOAMBLDHO.Find("Item/Btn_Battle");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        this.JHENLFLHMDE = pUVar5;
        pTVar2 = this.JJMOAMBLDHO.Find("Item/Btn_Battle/Btn_Dim");
        pGVar6 = pTVar2.gameObject;
        this.BNKCPCLJOOD = pGVar6;
        pTVar2 = this.JJMOAMBLDHO.Find("Item/Btn_Visit");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        this.IHICMIKPLJM = pUVar5;
        pTVar2 = this.JJMOAMBLDHO.Find("Item/Btn_Visit/Btn_Dim");
        pGVar6 = pTVar2.gameObject;
        this.BFMEINFIHNB = pGVar6;
        pTVar2 = this.JJMOAMBLDHO.Find("Item/Btn_Delete");
        pUVar5 = pTVar2.GetComponent<UIButton>();
        this.FKAPBEFNLDH = pUVar5;
        pTVar2 = this.JJMOAMBLDHO.Find("Item/Toggle_Check");
        pUVar7 = pTVar2.GetComponent<UIToggle>();
        this.MIICLAINCEL = pUVar7;
        pLVar15 = this.JHENLFLHMDE.onClick;
        EventDelegate.Set(pLVar15, this.ClickBattle);
        pLVar15 = this.IHICMIKPLJM.onClick;
        EventDelegate.Set(pLVar15, this.ClickVisit);
        pLVar15 = this.FKAPBEFNLDH.onClick;
        EventDelegate.Set(pLVar15, this.ClickDelete);
        pGVar9 = new GameObject[2];
        pTVar2 = this.JJMOAMBLDHO.Find("Item/Lv_Guild/Label_Name/Guild_Master_Icon");
        pGVar6 = pTVar2.gameObject;
        pGVar9[0] = pGVar6;
        pTVar2 = this.JJMOAMBLDHO.Find("Item/Lv_Guild/Label_Name/Guild_Manager_Icon");
        pGVar6 = pTVar2.gameObject;
        pGVar9[1] = pGVar6;
        this.DMPCMDKELOG = pGVar9;
        this_00 = UIManager.Instance;
        pUVar12 = this_00.GetSubUI(UIManager.eSUB_UI.UI_Community) as UI_Community;
        this.KPOHJPCKGGA = pUVar12;
        pTVar2 = this.JJMOAMBLDHO.Find("Item/Btn_Battle/Background/Label");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("rankgame_0002");
        pUVar4.text = pSVar14;
        pTVar2 = this.JJMOAMBLDHO.Find("Item/Btn_Delete/Background/Label");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("friend_default_016");
        pUVar4.text = pSVar14;
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar2 = this.JJMOAMBLDHO.Find("Item/Btn_Visit/Background/Label");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            pTVar13 = TableManager.Instance;
            if ((pTVar13) != (null))
            {
                pSVar14 = pTVar13.GetDescription("friend_default_007");
                if ((pUVar4) != (null))
                {
                    pUVar4.text = pSVar14;
                    return;
                }
            }
        }
    }

    public void ClickBattle()
    {
        throw new NotImplementedException();
    }

    public void ClickVisit()
    {
        throw new NotImplementedException();
    }

    public void ClickDelete()
    {
        throw new NotImplementedException();
    }

    public void Set(GuildUserObj OCLHBGGKJHF, int HNIPGCBLNMK, bool GBEEMDMOJMC, int NPHNLACHIPH, Action DJGAFAIEFOB)
    {
        int piVar1;
        int AKHHOHBLDIO;
        bool bVar3;
        int uVar5;
        int iVar6;
        int iVar7;
        TableManager pTVar8;
        string pSVar9;
        UserInfo pUVar12;
        bool uVar13;
        GameObject pGVar14;
        ChatManager this_00;
        TableManager this_01;
        RealTimePvPManager this_02;
        List<RealTimePvpOpenTimeInfo> this_03;
        List<EventDelegate> GKMEFHBPPKM;
        UI_Community x;
        List<bool> pLVar15;
        long GCLCHDOCDKG;
        UIButton pUVar16;
        UIToggle pUVar17;
        UISprite pUVar18;
        UILabel pUVar19;
        GameObject[] pGVar20;
        long lVar21;
        PvpGrade GStack_158;
        string pSStack_118;
        TimeSpan TStack_68;
        int auStack_130_00;

        bVar3 = this == null;
        if (bVar3)
        {
            return;
        }
        this.PBPGMLGEAFP = NPHNLACHIPH;
        this.OFLKLGGPAJH = OCLHBGGKJHF;
        this.BIHIAPIOELA = DJGAFAIEFOB;
        pUVar18 = this.PMMKEBLHHKF;
        iVar7 = this.OFLKLGGPAJH.mRepresentativeCharId;
        AKHHOHBLDIO = this.OFLKLGGPAJH.mRepresentativeCostumeId;
        UIUtilityClass.SetSprite_RepresentativeCharacter(iVar7, pUVar18, AKHHOHBLDIO);
        pTVar8 = TableManager.Instance;
        pSVar9 = pTVar8.GetDescription("battleready0021");
        pSVar9 = UtilityClass.StrFormat(pSVar9, this.OFLKLGGPAJH.mLevel);
        pUVar19 = this.LJGPIBIDCMC;
        pSVar9 = UtilityClass.StrFormat_1("{0} {1}", pSVar9, this.OFLKLGGPAJH.mNickname);
        pUVar19.text = pSVar9;
        pGVar20 = this.DMPCMDKELOG;
        UtilityClass.SetActiveSafe(pGVar20[0], (this.OFLKLGGPAJH.mGrade) == (1));
        pGVar20 = this.DMPCMDKELOG;
        UtilityClass.SetActiveSafe(pGVar20[1], (this.OFLKLGGPAJH.mGrade) == (2));
        pUVar12 = UserInfo.Instance;
        var auStack_130 = pUVar12.UserInfoObj;
        uVar13 = Inlined.FUN_024e6cac(this.OFLKLGGPAJH.mUserId, auStack_130.mUserId);
        pGVar14 = this.AMNGKIHHBAB.gameObject;
        if (!uVar13)
        {
            bVar3 = HNIPGCBLNMK < 0;
            UtilityClass.SetActiveSafe(pGVar14, !bVar3);
            pGVar14 = this.FCPJALFIOKD.gameObject;
            UtilityClass.SetActiveSafe(pGVar14, bVar3);
            if ((HNIPGCBLNMK) < (0))
            {
                GCLCHDOCDKG = this.OFLKLGGPAJH.mLastLoginTime;
                TStack_68 = ServerTimeInfo.TempGetLastTimeSpan(GCLCHDOCDKG);
                iVar6 = Inlined.FUN_00fafb4c(TStack_68);
                pUVar19 = this.FCPJALFIOKD;
                if ((iVar6) < (1))
                {
                    pTVar8 = TableManager.Instance;
                    pSVar9 = pTVar8.GetDescription("friend_default_010");
                    iVar6 = Inlined.FUN_00fafb78(TStack_68);
                    if ((iVar6) < (1))
                    {
                        auStack_130_00 = 1;
                    }
                    else
                    {
                        auStack_130_00 = Inlined.FUN_00fafb78(TStack_68);
                    }
                }
                else
                {
                    pTVar8 = TableManager.Instance;
                    pSVar9 = pTVar8.GetDescription("friend_default_011");
                    auStack_130_00 = Inlined.FUN_00fafb4c(TStack_68);
                }
            }
            else
            {
                pUVar19 = this.AMNGKIHHBAB;
                pTVar8 = TableManager.Instance;
                pSVar9 = pTVar8.GetDescription("friend_default_012");
                auStack_130_00 = HNIPGCBLNMK;
            }
            pSVar9 = UtilityClass.StrFormat(pSVar9, auStack_130_00);
        }
        else
        {
            UtilityClass.SetActiveSafe(pGVar14, true);
            pGVar14 = this.FCPJALFIOKD.gameObject;
            UtilityClass.SetActiveSafe(pGVar14, false);
            this_00 = ChatManager.Instance;
            uVar5 = this_00.GetJoinedChannel();
            pUVar19 = this.AMNGKIHHBAB;
            pTVar8 = TableManager.Instance;
            pSVar9 = pTVar8.GetDescription("friend_default_012");
            auStack_130_00 = uVar5;
            pSVar9 = UtilityClass.StrFormat(pSVar9, auStack_130_00);
        }
        pUVar19.text = pSVar9;
        pUVar19 = this.OEEBKFALDBH;
        piVar1 = this.OFLKLGGPAJH.mBattleScore;
        pSVar9 = Inlined.FUN_024e6208(piVar1, "N0");
        pUVar19.text = pSVar9;
        pUVar19 = this.EDPMJOLCNFH;
        pTVar8 = TableManager.Instance;
        this_01 = TableManager.Instance;
        var auStack_130_01 = this_01.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, piVar1);
        pSVar9 = pTVar8.GetDescription(auStack_130_01.mDescription);
        pUVar19.text = pSVar9;
        pUVar18 = this.MGHIAHPGFPB;
        pTVar8 = TableManager.Instance;
        GStack_158 = pTVar8.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, this.OFLKLGGPAJH.mBattleScore);
        pSVar9 = UIUtilityClass.GetSpriteName_PvpGrade(GStack_158.mPvp_grade);
        pUVar18.spriteName = pSVar9;
        iVar6 = this.OFLKLGGPAJH.mGrade;
        pUVar16 = this.FKAPBEFNLDH;
        var uVar5_00 = false;
        if ((iVar6) == (1))
        {
            uVar5_00 = false;
        }
        else
        {
            pUVar12 = UserInfo.Instance;
            auStack_130 = pUVar12.UserInfoObj;
            uVar5_00 = auStack_130_01.mPvp_grade != (iVar6);
        }
        pUVar16.isEnabled = uVar5_00;
        iVar6 = this.OFLKLGGPAJH.mGrade;
        pUVar17 = this.MIICLAINCEL;
        if ((iVar6) == (1))
        {
            bVar3 = false;
        }
        else
        {
            pUVar12 = UserInfo.Instance;
            auStack_130 = pUVar12.UserInfoObj;
            bVar3 = auStack_130_01.mPvp_grade != (iVar6);
        }
        pUVar17.enabled = bVar3;
        pUVar16 = this.JHENLFLHMDE;
        lVar21 = this.OFLKLGGPAJH.mUserId;
        pUVar12 = UserInfo.Instance;
        auStack_130 = pUVar12.UserInfoObj;
        uVar5_00 = false;
        if (((-(1)) < (HNIPGCBLNMK)) && ((lVar21) != auStack_130.mUserId))
        {
            iVar6 = this.OFLKLGGPAJH.mGrade;
            pUVar12 = UserInfo.Instance;
            auStack_130 = pUVar12.UserInfoObj;
            uVar5_00 = auStack_130_01.mPvp_grade != (iVar6);
        }
        pUVar16.isEnabled = (uVar5_00);
        pUVar16 = this.IHICMIKPLJM;
        lVar21 = this.OFLKLGGPAJH.mUserId;
        pUVar12 = UserInfo.Instance;
        auStack_130 = pUVar12.UserInfoObj;
        pUVar16.isEnabled = ((lVar21) != auStack_130.mUserId);
        pUVar16 = this.JHENLFLHMDE;
        pGVar14 = this.BNKCPCLJOOD;
        var bVar4 = pUVar16.isEnabled;
        UtilityClass.SetActiveSafe(pGVar14, !bVar4);
        pUVar16 = this.IHICMIKPLJM;
        pGVar14 = this.BFMEINFIHNB;
        bVar4 = pUVar16.isEnabled;
        UtilityClass.SetActiveSafe(pGVar14, !bVar4);
        pGVar14 = this.JHENLFLHMDE.gameObject;
        UtilityClass.SetActiveSafe(pGVar14, !(GBEEMDMOJMC));
        pGVar14 = this.IHICMIKPLJM.gameObject;
        UtilityClass.SetActiveSafe(pGVar14, !(GBEEMDMOJMC));
        pGVar14 = this.FKAPBEFNLDH.gameObject;
        UtilityClass.SetActiveSafe(pGVar14, GBEEMDMOJMC);
        pGVar14 = this.MIICLAINCEL.gameObject;
        UtilityClass.SetActiveSafe(pGVar14, GBEEMDMOJMC);
        this_02 = RealTimePvPManager.Instance;
        this_03 = this_02.GetListOpenTimeInfo();
        iVar7 = this_03.Count;
        if ((iVar7) < (1))
        {
            pGVar14 = this.JHENLFLHMDE.gameObject;
            UtilityClass.SetActiveSafe(pGVar14, false);
        }
        GKMEFHBPPKM = this.MIICLAINCEL.onChange;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            int index;
            bool bVar1;
            int iVar2;
            UI_Community x;
            List<bool> pLVar3;

            x = this.KPOHJPCKGGA;
            bVar1 = x != null;
            if (bVar1)
            {
                pLVar3 = this.KPOHJPCKGGA.mGuildChoose;
                iVar2 = pLVar3.Count;
                index = this.PBPGMLGEAFP;
                if ((index) < (iVar2))
                {
                    pLVar3 = this.KPOHJPCKGGA.mGuildChoose;
                    bVar1 = this.MIICLAINCEL.value;
                    pLVar3[index] = bVar1;
                    return;
                }
            }
            return;
        });
        pUVar17 = this.MIICLAINCEL;
        x = this.KPOHJPCKGGA;
        bVar3 = x != null;
        if (bVar3)
        {
            pLVar15 = this.KPOHJPCKGGA.mGuildChoose;
            iVar7 = pLVar15.Count;
            if ((this.PBPGMLGEAFP) < (iVar7))
            {
                pLVar15 = this.KPOHJPCKGGA.mGuildChoose;
                bVar3 = pLVar15[this.PBPGMLGEAFP];
                pUVar17.Set(bVar3, true);
                return;
            }
        }
        bVar3 = false;
        pUVar17.Set(bVar3, true);
        return;
    }
}