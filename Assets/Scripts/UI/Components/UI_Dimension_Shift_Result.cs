using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Dimension_Shift_Result : MonoBehaviour
{
    private UI_Dimension_Shift OFNAAPICEEA;
    private UI_Summon_Result.CharInfoUI DPNMMMHCLOH;
    private GameDefine.CharacterObj FNFGNLGLPEC;
    private ViewPawn NIJLCLJGDBC;
    private UI_CommonRolling HJNNPIKBPHB;
    private UI_Char_InfoSkill[] IDBNGPNOMIO;
    private UIGrid IIOLLOEBJGH;
    private UI_Popup_Skill_Tooltip MBBMIOKPGNM;
    private WaitForSeconds ABCMJKIIJCN;
    private WaitForSeconds FMIIAJDMFPK;
    private bool PLCAAACILCN;
    private GameObject _GKHDJBCBNFH_k__BackingField;
    private UIProgressBar FAEEHLGHCHL;
    private UILabel AEPCGLJFFNM;
    private UILabel DLJPABNLDDM;
    private GameObject JAPNOIAKFPK;
    private TweenPosition MCDIFOIDLFH;
    private TweenAlpha LLABGHCAHLL;
    private TweenScale NGMBECMDHAB;
    private GameObject NCDBBGIDAIO;
    private UI_Dimension_Shift_Result_BornList KAAPHIAOJHH;
    private UILabel OFKKCJGMHKJ;
    private UILabel HFKOCOFJOGC;
    private UIButton KOLPIAEHLGF;
    private UILabel KLBAELNPGKJ;
    private GameObject CNDBGDAEJHG;
    private bool NKKHGLBAIJB;

    public void Awake()
    {
        throw new NotImplementedException();
    }


    public UI_Dimension_Shift_Result()
    {
        WaitForSeconds pWVar1;

        pWVar1 = new(0.4f);
        this.ABCMJKIIJCN = pWVar1;
        pWVar1 = new(10.0f);
        this.FMIIAJDMFPK = pWVar1;
        return;
    }

    public void ClickOK()
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        UI_Popup_Skill_Tooltip x;

        this.NIJLCLJGDBC.SetActive(false);
        this.OFNAAPICEEA.ClickResultOK();
        x = this.MBBMIOKPGNM;
        bVar1 = x != null;
        if (bVar1)
        {
            BGPFPBHEKJL = this.MBBMIOKPGNM.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            return;
        }
        return;
    }

    public void SetMainUI(UI_Dimension_Shift PNPPLPPNAAA)
    {
        this.OFNAAPICEEA = PNPPLPPNAAA;
        return;
    }
}