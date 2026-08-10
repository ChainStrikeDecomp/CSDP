using System;
using UnityEngine;
using static GameDefine;

[CanBack]
public class UI_Result_Guild_Battle_Stone : Base_UI_Result
{
    private UIPlayTween KBAIKKALGIM; // 0x88
    private ParticleSystem[] GLODAFGNEEK; // 0x90
    private Info PHMAMCCLJGI; // 0x98
    private Info MPFDOFICBHK; // 0xD0
    private GameObject KBLCPOFANKO; // 0x108
    private GameObject PHGLNIGAENG; // 0x110
    private UILabel JOJCLCKLDDG; // 0x118
    private UILabel CNAGPHGOKIG; // 0x120
    private UILabel DMBDINOAPLL; // 0x128
    private UILabel DKDHFJCKBFH; // 0x130
    private Action IIJDCKKAKBD; // 0x138
    private GameObject MJOFOBFFBLO; // 0x140
    private GameObject BDKJJJDFEGJ; // 0x148
    private GameObject HPCOBOGNPMO; // 0x150
    private GameObject MGEKNEHNFPP; // 0x158

    public struct Info
    {
        public UILabel mLbLevel; // 0x00
        public UILabel mLbName; // 0x08
        public GameObject mGoWin; // 0x10
        public GameObject mGoLose; // 0x18
        public UILabel mLbScore; // 0x20
        public UILabel mLbScore_minus; // 0x28
        public Char[] mChars; // 0x30
    }

    public struct Char
    {
        public UISprite mSpChar; // 0x00
        public UISprite mSpRange; // 0x08
        public UILabel mLbLevel; // 0x10
        public UISprite[] mSpGrades; // 0x18
        public GameObject mGo; // 0x20
        public GameObject mGoDie; // 0x28
        public GameObject mGoLegendFrame; // 0x30
    }

    public UI_Result_Guild_Battle_Stone()
    {
        throw new NotImplementedException();
    }

    public override void Awake()
    {
        base.Awake();
    }

    public override void CustomBackFunction()
    {
        throw new NotImplementedException();
    }

    public void Show(EBATTLE_RESULT_TYPE ABGAJNCDLLL, GuildBattleEnd AGCNEMNAKBJ)
    {
        throw new NotImplementedException();
    }

    public void Init()
    {
        throw new NotImplementedException();
    }
}