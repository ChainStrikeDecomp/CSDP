using UnityEngine;

public class UI_GMSNotice : BaseSubUI
{
    private UILabel BJBLIMPOEOH;

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group/Panel/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        this.BJBLIMPOEOH = pUVar2;
        return;
    }

    public void Set(GameDefine.GmsNoticeObj BGPFPBHEKJL)
    {
        bool bVar1;
        UIManager this_00;
        UILabel this_01;
        string pSVar2;
        string IPJKHGDPJFJ;
        bVar1 = string.IsNullOrEmpty(BGPFPBHEKJL.mMessage);
        if (bVar1)
        {
            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_GMSNotice);
            return;
        }
        this_01 = this.BJBLIMPOEOH;
        IPJKHGDPJFJ = BGPFPBHEKJL.mColor;
        pSVar2 = BGPFPBHEKJL.mMessage;
        pSVar2 = UtilityClass.StrFormat("[{0}]{1}[-]", IPJKHGDPJFJ, pSVar2);
        this_01.text = pSVar2;
        if ((BGPFPBHEKJL.mRepeatType) == (2))
        {
            return;
        }
        this.StartCoroutine("AutoOffCoroutine");
        return;
    }

}