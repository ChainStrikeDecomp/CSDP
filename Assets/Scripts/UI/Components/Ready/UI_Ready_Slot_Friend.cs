using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Ready_Slot_Friend : MonoBehaviour
{
    private GameDefine.FriendRepresentativeObj _JCMNDPAGFHA_k__BackingField;
    private GameObject LHJJKAPOCFC;
    private GameObject FGONILJPICI;
    private GameObject LPMAADBCPKP;
    private GameObject CLGEOICJKAM;
    private GameObject HIGHHHAMKAN;
    private GameObject BJLJJJKBLBE;
    private UI_PortraitInfo LHALJGKIHAE;
    private UILabel BOGGBGHDJBG;
    private Action<GameDefine.FriendRepresentativeObj> OOEDPDKLLFK;
    private Action<GameDefine.FriendRepresentativeObj> LFGIIBGILDI;
    private UI_UPScrollViewReuse IHNKHGMGELB;
    private GameObject BOJEDACNLGE;

    public FriendRepresentativeObj mFriendRepObj
    {
        get => _JCMNDPAGFHA_k__BackingField;
        set => _JCMNDPAGFHA_k__BackingField = value;
    }

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UILabel pUVar3;
        TableManager this_00;
        string LNENGBAHBKI;
        UIEventTrigger pUVar4;
        UI_PortraitInfo this_01;
        UI_UPScrollViewReuse pUVar6;
        int iStack_5c;
        FriendshipStr GStack_58;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Selection");
        pGVar2 = pTVar1.gameObject;
        this.LHJJKAPOCFC = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Selecting");
        pGVar2 = pTVar1.gameObject;
        this.FGONILJPICI = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Dimmed");
        pGVar2 = pTVar1.gameObject;
        this.LPMAADBCPKP = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("New");
        pGVar2 = pTVar1.gameObject;
        this.CLGEOICJKAM = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Friend_Point");
        pGVar2 = pTVar1.gameObject;
        this.HIGHHHAMKAN = pGVar2;
        pTVar1 = pGVar2.transform;
        pTVar1 = pTVar1.Find("Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this_00 = TableManager.Instance;
        GStack_58 = this_00.GetFriendshipTable(100);
        iStack_5c = GStack_58.mValue;
        LNENGBAHBKI = UtilityClass.StrFormat("-{0}", iStack_5c.ToString());
        pUVar3.text = LNENGBAHBKI;
        pTVar1 = this.transform;
        pUVar4 = pTVar1.GetComponent<UIEventTrigger>();
        EventDelegate.Set(pUVar4.onClick, DoClick);
        EventDelegate.Set(pUVar4.onLongTouch, this.DoLongTouch);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Common_CharacterInfo");
        pGVar2 = pTVar1.gameObject;
        this_01 = pGVar2.AddComponent<UI_PortraitInfo>();
        this.LHALJGKIHAE = this_01;
        this_01.Init();
        pTVar1 = this.LHALJGKIHAE.transform;
        pTVar1 = pTVar1.Find("Unchoose");
        pGVar2 = pTVar1.gameObject;
        this.BJLJJJKBLBE = pGVar2;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Frame_Legend");
        pGVar2 = pTVar1.gameObject;
        this.BOJEDACNLGE = pGVar2;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Friend_ID/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.BOGGBGHDJBG = pUVar3;
        pUVar6 = this.GetComponentInParent<UI_UPScrollViewReuse>();
        this.IHNKHGMGELB = pUVar6;
        return;
    }

    public void DoClick()
    {
        bool bVar1;
        UPTutorialManager this_00;
        Action<FriendRepresentativeObj> this_01;
        FriendRepresentativeObj auStack_260;
        FriendRepresentativeObj GStack_148;

        this_00 = UPTutorialManager.Instance;
        bVar1 = this_00.IsInputType(Tutorial.Enum.InputType.Click, string.Empty);
        if (bVar1)
        {
            this_01 = this.OOEDPDKLLFK;
            auStack_260 = this._JCMNDPAGFHA_k__BackingField;
            GStack_148 = auStack_260;
            this_01.Invoke(GStack_148);
        }
        return;
    }

    public void DoLongTouch()
    {
        bool bVar1;
        UPTutorialManager pUVar2;
        Action<FriendRepresentativeObj> this_00;
        FriendRepresentativeObj GStack_158;


        bVar1 = this.IHNKHGMGELB.isDragging;
        if (!(bVar1))
        {
            pUVar2 = UPTutorialManager.Instance;
            bVar1 = pUVar2.IsInputType(Tutorial.Enum.InputType.LongTouch, string.Empty);
            if (bVar1)
            {
                pUVar2 = UPTutorialManager.Instance;
                pUVar2.CheckToInput(Tutorial.Enum.InputType.LongTouch);
                this_00 = this.LFGIIBGILDI;
                var auStack_270 = this._JCMNDPAGFHA_k__BackingField;
                GStack_158 = auStack_270;
                this_00.Invoke(GStack_158);
            }
        }
        return;
    }

    public void SetData(FriendRepresentativeObj DNKFKEHJGCF, Action<FriendRepresentativeObj> NNKJNLIBJIB, Action<FriendRepresentativeObj> PPPNKMCJEEL)
    {
        bool uVar4;
        GameObject pGVar6;
        UI_PortraitInfo this_01;
        FriendRepresentativeObj GStack_3f0;
        CharacterObj GStack_2d8;

        this._JCMNDPAGFHA_k__BackingField = DNKFKEHJGCF;
        this.OOEDPDKLLFK = NNKJNLIBJIB;
        this.LFGIIBGILDI = PPPNKMCJEEL;
        pGVar6 = this.BOJEDACNLGE;
        UtilityClass.SetActiveSafe(pGVar6, false);
        uVar4 = DNKFKEHJGCF.Equals(new FriendRepresentativeObj());
        pGVar6 = this.gameObject;
        if (!uVar4)
        {
            UtilityClass.SetActiveSafe(pGVar6, true);
            UtilityClass.SetActiveSafe(this.BOJEDACNLGE, false);
            this_01 = this.LHALJGKIHAE;
            var auStack_158 = DNKFKEHJGCF;
            var auStack_218 = auStack_158.mCharObj;
            GStack_2d8 = auStack_218;
            this_01.SetData(GStack_2d8, GameDefine.EPARTY_TYPE.USER, () =>
            {
                GameObject BGPFPBHEKJL;

                BGPFPBHEKJL = this.BOJEDACNLGE;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                return;
            });
            UtilityClass.SetActiveSafe(this.LHJJKAPOCFC, false);
            UtilityClass.SetActiveSafe(this.FGONILJPICI, false);
            UtilityClass.SetActiveSafe(this.LPMAADBCPKP, false);
            UtilityClass.SetActiveSafe(this.CLGEOICJKAM, false);
            GStack_3f0 = DNKFKEHJGCF;
            this.SetNickName(GStack_3f0);
        }
        else
        {
            UtilityClass.SetActiveSafe(pGVar6, false);
        }
        return;
    }

    public void SetDimmed(bool EFAKPPHOECD)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.LPMAADBCPKP;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, EFAKPPHOECD);
        return;
    }

    public void SetPoint(bool EFAKPPHOECD)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.HIGHHHAMKAN;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, EFAKPPHOECD);
        return;
    }

    public void SetSelecting(bool EFAKPPHOECD)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.FGONILJPICI;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, EFAKPPHOECD);
        return;
    }

    public void SetSelection(bool EFAKPPHOECD)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.LHJJKAPOCFC;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, EFAKPPHOECD);
        return;
    }

    public void SetNickName(FriendRepresentativeObj DNKFKEHJGCF)
    {
        int iVar1;
        UILabel this_00;
        string pSVar2;

        iVar1 = DNKFKEHJGCF.mNickname.Length;
        if ((iVar1) < (9))
        {
            this_00 = this.BOGGBGHDJBG;
            pSVar2 = DNKFKEHJGCF.mNickname;
        }
        else
        {
            pSVar2 = DNKFKEHJGCF.mNickname.Substring(0, 8);
            this_00 = this.BOGGBGHDJBG;
            pSVar2 = UtilityClass.StrFormat("{0}..", pSVar2);
        }
        this_00.text = pSVar2;
        return;
    }

    public void SetCronusBan(bool EFAKPPHOECD)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        GameObject x;

        x = this.BJLJJJKBLBE;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.BJLJJJKBLBE;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, EFAKPPHOECD);
            return;
        }
        return;
    }
}