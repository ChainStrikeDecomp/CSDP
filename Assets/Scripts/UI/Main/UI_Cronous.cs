using System;
using System.Collections.Generic;
using UnityEngine;

public class UI_Cronous : BaseMainUI
{
    private readonly int CMBNCEGJFPD;
    private readonly Color[] BMJLIPIMOIG;
    private readonly Color PCCEDPMFEBA;
    private readonly Color ABGPDONHNFN;
    private readonly float[] LFJKANODBAP;
    private readonly float LCLFMHOMLFK;
    private readonly float NODOKDABLPB;
    private Transform JJMOAMBLDHO;
    private UIToggle[] HPLLEAHIAJK;
    private UILabel HMGMLAPEKHK;
    private UILabel EELKLOKEAOI;
    private UILabel DJKAFAGBDAE;
    private UIProgressBar FCEPKBDPGMM;
    private UILabel DGMOBEOLHIJ;
    private UIButton DNBAIBBHJAP;
    private UIButton LOPIEPLLKEK;
    private UIButton GONDNBIELLL;
    private Transform KBDKFJDIPLP;
    private Transform GNCNEHKLGIK;
    private UILabel HMNMJIBBJLN;
    private UIButton BKJPHJINGAN;
    private UI_UPScrollViewReuse GKOPGHOILOC;
    private UI_UPGridReuse OKANNJAGFLH;
    private bool AOLAGCODDJP;
    private List<GameDefine.StageStr> GLDIOJMJLAC;
    private List<GameDefine.StageStr> GHPAKFIDLFK;
    private Material ECBCHJCFJKF;
    private Transform[] MADKEMONNAN;
    private UISprite[] AJCNGFJKLAL;
    private Vector3[] JEGCFPIGOGP;
    private float KNKMJJFJMFO;
    private bool AGCGLHHNGCP;
    private bool HNKKLLAIMLE;
    private bool ENOHKIKLFBK;
    private bool CEAAPCEGMHB;
    private int EKOENGHJCOH;
    private readonly int CNLKLIFPHHP;
    private Dictionary<EANI_STATE, int> IOPNOHMAOJC;
    private Animator MGCOBAINGHL;
    private EANI_STATE GNFLDCBCGIJ;
    private bool KAALEOEEOAJ;
    private bool BNCIHCBPNJP;
    private bool LMEJHEKKEMH;
    private GameObject NELPNOHAGDB;
    private WaitForSeconds OGDDBFNNNHG;

    public GameDefine.CRONUS_GRADE CurrentGrade
    {
        get
        {
            if (HPLLEAHIAJK != null)
            {
                if (HPLLEAHIAJK[1] != null)
                {
                    if (HPLLEAHIAJK[1].value) return GameDefine.CRONUS_GRADE.HARD;
                }
            }
            return GameDefine.CRONUS_GRADE.NORMAL;
        }
    }

    public enum EANI_STATE
    {
        NORMAL = 0,
        HARD = 1,
        NORMALTOHARD = 2,
        HARDTONORMAL = 3
    }

    public override void Awake()
    {
        throw new NotImplementedException();
    }

    public void OnDestroy()
    {
        this.AOLAGCODDJP = false;
        return;
    }


    public void Update()
    {
        this.UpdateBackground();
        this.UpdateAnimation();
        return;
    }

    private void UpdateAnimation()
    {
        throw new NotImplementedException();
    }

    private void UpdateBackground()
    {
        throw new NotImplementedException();
    }

    public UI_Cronous()
    {
        throw new NotImplementedException();
    }

    public void SetParticleObjects(bool HMJKFJGNEOP)
    {
        UI_CronousSlot this_00;
        GameObject[] pGVar2;
        int uVar3;

        uVar3 = 0;
        while (true)
        {
            pGVar2 = this.OKANNJAGFLH.Slots;
            if ((pGVar2.Length) <= (uVar3))
            {
                return;
            }
            pGVar2 = this.OKANNJAGFLH.Slots;
            this_00 = pGVar2[uVar3].GetComponent<UI_CronousSlot>();
            if ((this_00) == (null))
            {
                break;
            }
            this_00.SetAniActive(HMJKFJGNEOP);
            uVar3 = (uVar3) + (1);
        }
    }

}