using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_Char_Equip_Relic_Trans : BaseSubUI
{
    private GameDefine.EquipmentObj IADMJNAMAEE;
    private Mat GGNOOIAMCLA;
    private Mat NLPOBBCNCJI;
    private GameObject[] BPBCGCCPDHF;
    private UILabel IJNGANLJIPE;
    private Effect GCLJANJBAHG;
    private GameObject[] LDJIHFENCFO;
    private Effect OAJBEDDHDBP;
    private Effect JGHMIKGHKKL;
    private Effect EMMJHCHNBKF;
    private GameObject[] JOLIJLEFPIC;
    private TweenAlpha PGGAKAFLKFK;
    private TweenAlpha KPHKGAHIIDK;
    private Stat[] OGELHBGPHBJ;
    private UILabel PMMGHCAMOFN;
    private GameObject DNFLBBJKEIA;
    private bool AONKEDEMDPK;

    public enum eSTATE
    {
        SUCCESS = 0,
        FAIL = 1
    }

    public struct Stat
    {
        public UILabel mLbName;
        public UILabel mLbValue;
    }

    public struct Mat
    {
        public UILabel mLbNeed;
        public UILabel mLbCur_enough;
        public UILabel mLbCur_notEnough;
        public UISprite mSpIcon;
        public UILabel mLbName;
        public Transform mTooltipPos;
        public UIEventTrigger mEt;
    }

    public struct Effect
    {
        public UIPlayTween mPt;
        public ParticleSystem[] mPss;
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel pUVar2;
        TableManager pTVar3;
        string pSVar4;
        UIButton pUVar5;
        GameObject pGVar7;
        List<EventDelegate> pLVar9;

        base.Awake();
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Base/Title/Label");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0214");
        pUVar2.text = pSVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_x");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar5.onClick;
        EventDelegate.Set(pLVar9, this.ClickClose);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_Enchat_Trans");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar5.onClick;
        EventDelegate.Set(pLVar9, this.ClickEnchant);
        pTVar1 = pUVar5.transform;
        pTVar1 = pTVar1.Find("Label_Trans");
        pUVar2 = pTVar1.GetComponent<UILabel>();
        pTVar3 = TableManager.Instance;
        pSVar4 = pTVar3.GetDescription("guardianmanage_0202");
        pUVar2.text = pSVar4;
        pTVar1 = pUVar5.transform;
        pTVar1 = pTVar1.Find("Dimmed");
        pGVar7 = pTVar1.gameObject;
        this.DNFLBBJKEIA = pGVar7;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Btn_guide");
        pUVar5 = pTVar1.GetComponent<UIButton>();
        pLVar9 = pUVar5.onClick;
        EventDelegate.Set(pLVar9, UI_Char_Equip_Relic_Trans_c__Awake_b__21_0);
        this.InitEnchantInfo();
        this.InitStats();
        this.InitEffects();
        this.InitMats();
        this.InitInfo();
        return;
    }

    public override void CustomBackFunction()
    {
        if ((this.AONKEDEMDPK) != (false))
        {
            return;
        }
        this.ClickClose();
        return;
    }
}