using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using static GameDefine;

public class Base_UI_Result : BaseSubUI
{
    protected UILabel KCEEOHCFJBA; // 0x30
    protected UISprite GEEGEJJPFEB; // 0x38
    protected UISprite KHMNBGHIMDF; // 0x40
    protected UILabel KDAOKAALEGF; // 0x48
    protected UISprite COIHBMHDJDM; // 0x50
    protected GameObject BFLHGBCGCLO; // 0x58
    protected ICheckEventShop GKGLANCIDLL; // 0x60
    protected UI_Result_Sub_RepeatBattle HBIILPJGMLF; // 0x68
    private WaitForSeconds NMCHHCHCDLJ; // 0x70
    private Coroutine LKNPJICBPJF; // 0x78
    private bool _ILDEJFGEGOP_k__BackingField; // 0x80

    public bool CanUseBackFunction { get => _ILDEJFGEGOP_k__BackingField; }

    public override void CustomBackFunction()
    {
        return;
    }


    public override void OnRefreshMidNight()
    {
        bool bVar1;
        int JCCKOJJLIHL;
        Transform pTVar2;
        UISprite x;
        TableManager pTVar3;
        string LHMIFGOPIPP;
        CommonRscStr GStack_60;
        DateTime DStack_38;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Root/Goods_Info2/Icon");
        x = pTVar2.GetComponent<UISprite>();
        this.COIHBMHDJDM = x;
        bVar1 = x != null;
        if (bVar1)
        {
            pTVar3 = TableManager.Instance;
            DStack_38 = ServerTimeInfo.GetServerCurrentTime(true);
            var uStack_3c = DStack_38.Month;
            LHMIFGOPIPP = string.Format("small_event_item_{0:D2}", uStack_3c);
            JCCKOJJLIHL = pTVar3.GetCommonRscUID(LHMIFGOPIPP);
            pTVar3 = TableManager.Instance;
            GStack_60 = pTVar3.GetCommonRscInfo(JCCKOJJLIHL);
            this.COIHBMHDJDM.spriteName = GStack_60.mRsc1_Sprite;
        }
        return;
    }


    public virtual new void OnDestroy()
    {
        this.StopAllCoroutines();
        return;
    }


    public Base_UI_Result() : base()
    {
        WaitForSeconds this_00;

        this_00 = new(1.0f);
        this.NMCHHCHCDLJ = this_00;
        return;
    }

}