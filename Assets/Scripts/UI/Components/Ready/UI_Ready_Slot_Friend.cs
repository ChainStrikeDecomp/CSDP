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
}