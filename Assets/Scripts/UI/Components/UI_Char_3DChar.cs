using System;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;

public class UI_Char_3DChar : MonoBehaviour
{
    private UI_CommonRolling HJNNPIKBPHB;
    private GameDefine.CharacterObj FHKHNNOKAMK;
    private ViewPawn NIJLCLJGDBC;
    private CharInfo FMIGHDHKNDB;
    private UI_Common_PlayIdle PKDJNOMFNPB;
    private EffectData MIGEGPEIKBJ;
    private UIPlayTween NCCLCNOFBMK;
    private UIPlayTween JEANHNMPALP;
    private UIPlayTween EFCNLEMMGJC;
    private Animator JCHLLNBKMEL;
    private int OFOBKPOIHHO;
    private int HBCDIGMEHNI;
    private ViewPawn FCGKGBBJFHD;
    private WaitForSeconds JPKKJFKKJKF;
    private Action JAHGLNCDPHA;
    private UIGrid HEFGBIACHNB;
    private GameObject[] NKKGLKLBDMI;
    private GameDefine.CharacterTableStr NGGAIBLPEGG;
    private bool MEGNHAAFECE;

    public class ReceiveAnimEvent : MonoBehaviour
    {
        public UI_Char_3DChar mParentObj;

        public void Init(UI_Char_3DChar OKLHMFEOJBN)
        {
            this.mParentObj = OKLHMFEOJBN;
            return;
        }
    }

    public struct CharInfo
    {
        public UISprite[] mSpGrades;
        public UISprite mSpRange;
        public UILabel mLbName;
        public UILabel mLbEnchant;
        public UIGrid mGrid;
    }

    public UI_Char_3DChar()
    {
        WaitForSeconds this_00;
        GameObject[] pGVar1;

        this_00 = new(10.0f);
        this.JPKKJFKKJKF = this_00;
        pGVar1 = new GameObject[6];
        this.NKKGLKLBDMI = pGVar1;
        return;
    }

    public void Update()
    {
        bool bVar1;

        if ((this.MEGNHAAFECE) != (false))
        {
            bVar1 = UtilityClass.GetMouseButtonDown();
            if (bVar1)
            {
                Time.timeScale = 100.0f;
                this.MEGNHAAFECE = false;
            }
        }
        return;
    }

    public void Init()
    {
        throw new NotImplementedException();
    }

    internal void SetCharInfo(GameDefine.CharacterObj EANLOPNHBIE, bool HPGGBLNDMAN)
    {
        throw new NotImplementedException();
    }

    internal void SetPreload()
    {
        throw new NotImplementedException();
    }
}