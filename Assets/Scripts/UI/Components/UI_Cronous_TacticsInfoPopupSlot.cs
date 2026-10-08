using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_Cronous_TacticsInfoPopupSlot : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private GameObject MBNBKNGBOMA;
    private GameObject NPCOFAKAPFG;
    private GameObject BBMIHHJDODE;
    private UISprite GLNLHOINGJC;
    private UISprite CFKLGCLNNGO;
    private UISlider MEOACMJMLLG;
    private UILabel BHJEEDFHFCN;
    private UILabel KMALEPPILAC;
    private UILabel EGJIGMICOPE;
    private GameObject[] NOJCHPLNNHJ;
    private GameObject BOJEDACNLGE;
    private UILabel NKPLCBINCLH;
    private GameDefine.CharacterRankObj BMFLIMBEEEO;
    private GameDefine.InnerDungeonRankMissionTableStr AOHPJJAGANP;
    private int JNGNLKAOGGM;
    private UIEventTrigger FNMCEJAGEGL;

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UISprite pUVar3;
        UISlider pUVar4;
        UILabel pUVar5;
        GameObject[] pGVar6;
        UIEventTrigger pUVar9;
        TableManager pTVar10;
        string pSVar11;

        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pTVar1 = pTVar1.Find("Group_Rank");
        pGVar2 = pTVar1.gameObject;
        this.MBNBKNGBOMA = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Open");
        pGVar2 = pTVar1.gameObject;
        this.NPCOFAKAPFG = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Lock");
        pGVar2 = pTVar1.gameObject;
        this.BBMIHHJDODE = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Common_CharacterInfo/Moverange");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.GLNLHOINGJC = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Common_CharacterInfo/Portrait");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.CFKLGCLNNGO = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Group_Info/Progress Bar");
        pUVar4 = pTVar1.GetComponent<UISlider>();
        this.MEOACMJMLLG = pUVar4;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Group_Info/Progress Bar/Label_Per");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.BHJEEDFHFCN = pUVar5;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Group_Info/Label_Cha_Name");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.KMALEPPILAC = pUVar5;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Group_Info/Ranking_Icon/Label_Icon_Num");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.EGJIGMICOPE = pUVar5;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Common_CharacterInfo/Frame_Legend");
        pGVar2 = pTVar1.gameObject;
        this.BOJEDACNLGE = pGVar2;
        UtilityClass.SetActiveSafe(pGVar2, false);
        pGVar6 = new GameObject[3];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Group_Info/Ranking_Icon/Icon01");
        pGVar2 = pTVar1.gameObject;
        pGVar6[0] = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Group_Info/Ranking_Icon/Icon02");
        pGVar2 = pTVar1.gameObject;
        pGVar6[1] = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Group_Info/Ranking_Icon/Icon03");
        pGVar2 = pTVar1.gameObject;
        pGVar6[2] = pGVar2;
        this.NOJCHPLNNHJ = pGVar6;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Open/Text_info");
        pUVar5 = pTVar1.GetComponent<UILabel>();
        this.NKPLCBINCLH = pUVar5;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Rank/Common_CharacterInfo");
        pUVar9 = pTVar1.GetComponent<UIEventTrigger>();
        this.FNMCEJAGEGL = pUVar9;
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Open/Terms/Tit");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            pTVar10 = TableManager.Instance;
            pSVar11 = pTVar10.GetDescription("cronous_tower_txt_37");
            pUVar5.text = pSVar11;
            if ((this.JJMOAMBLDHO) != (null))
            {
                pTVar1 = this.JJMOAMBLDHO.Find("Group_Lock/Terms/Tit");
                pUVar5 = pTVar1.GetComponent<UILabel>();
                pTVar10 = TableManager.Instance;
                if ((pTVar10) != (null))
                {
                    pSVar11 = pTVar10.GetDescription("cronous_tower_txt_37");
                    if ((pUVar5) != (null))
                    {
                        pUVar5.text = pSVar11;
                        return;
                    }
                }
            }
        }
    }

    public void SetNormal(CharacterRankObj HHHAAPFAKPI, int FGNBLEPEEJI)
    {
        this.BMFLIMBEEEO = HHHAAPFAKPI;
        this.JNGNLKAOGGM = (FGNBLEPEEJI) + (1);
        this.SetRank(true);
        this.SetOpen(false, 0);
        this.SetLock(false);
        return;
    }

    public void SetHidden(InnerDungeonRankMissionTableStr HHHAAPFAKPI, int FGNBLEPEEJI, GameDefine.CRONUS_STAGE_STATE IINBFAGPPKF, int[] PLAKJIOFJMB)
    {
        this.AOHPJJAGANP = HHHAAPFAKPI;
        this.SetRank(false);
        this.SetOpen((IINBFAGPPKF) == (CRONUS_STAGE_STATE.OPEN), PLAKJIOFJMB[FGNBLEPEEJI]);
        this.SetLock((IINBFAGPPKF) == (CRONUS_STAGE_STATE.LOCK));
        return;
    }

    public void SetLock(bool KFANMCOGEGM)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.BBMIHHJDODE;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, KFANMCOGEGM);
        return;
    }

    public void SetOpen(bool KFANMCOGEGM, int BOPIODIANLI)
    {
        TableManager this_00;
        DungeonRankMissionManager this_01;
        string pSVar1;
        UILabel this_02;
        GameObject BGPFPBHEKJL;
        InnerDungeonRankMissionTableStr GStack_1c0;

        BGPFPBHEKJL = this.NPCOFAKAPFG;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, KFANMCOGEGM);
        if (((BOPIODIANLI) != (0)) && (KFANMCOGEGM))
        {
            this_00 = TableManager.Instance;
            var GStack_138 = this_00.GetStage_1(BOPIODIANLI);
            this_02 = this.NKPLCBINCLH;
            this_01 = DungeonRankMissionManager.Instance;
            GStack_1c0 = this.AOHPJJAGANP;
            pSVar1 = this_01.GetDescription(GStack_1c0);
            pSVar1 = UtilityClass.StrFormat_1("{0} {1}", GStack_138.mStage_NameStr, pSVar1);
            this_02.text = pSVar1;
        }
        return;
    }

    public void SetRank(bool KFANMCOGEGM)
    {
        int BNIBFABJFMI;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        TableManager pTVar3;
        string pSVar4;
        List<EventDelegate> GKMEFHBPPKM;
        GameObject pGVar7;
        UILabel pUVar8;
        GameObject[] pGVar9;
        UISprite pUVar10;
        CharRscTableStr GStack_1a0;
        CharacterTableStr GStack_118;
        int iStack_58;
        float fStack_54;

        pGVar7 = this.MBNBKNGBOMA;
        UtilityClass.SetActiveSafe(pGVar7, KFANMCOGEGM);
        if (KFANMCOGEGM)
        {
            pTVar3 = TableManager.Instance;
            GStack_118 = pTVar3.GetCharacterTable(this.BMFLIMBEEEO.mId);
            var character = GStack_118;
            pTVar3 = TableManager.Instance;
            BNIBFABJFMI = Inlined.FUN_01a25718(character);
            GStack_1a0 = pTVar3.GetCharResourceTable(BNIBFABJFMI);
            pUVar10 = this.CFKLGCLNNGO;
            UIUtilityClass.SetSprite(GStack_1a0.mPortraitSprite, pUVar10);
            pGVar7 = this.BOJEDACNLGE;
            var iVar1 = character.mLegendType;
            UtilityClass.SetActiveSafe(pGVar7, (iVar1) != (0));
            pTVar3 = TableManager.Instance;
            OMFLOJFMKNO = pTVar3.GetAttackRangeType(character.mAttackRangeTableID);
            pUVar10 = this.GLNLHOINGJC;
            pSVar4 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, EPARTY_TYPE.USER, false);
            pUVar10.spriteName = pSVar4;
            this.MEOACMJMLLG.Set((this.BMFLIMBEEEO.mPercent) * (0.01f), true);
            pUVar8 = this.BHJEEDFHFCN;
            fStack_54 = this.BMFLIMBEEEO.mPercent;
            pSVar4 = UtilityClass.StrFormat("{0:0.##}%", fStack_54);
            pUVar8.text = pSVar4;
            this.KMALEPPILAC.text = character.mCharNameStr;
            pUVar8 = this.EGJIGMICOPE;
            iStack_58 = this.JNGNLKAOGGM;
            pSVar4 = UtilityClass.StrFormat("{0}", iStack_58);
            pUVar8.text = pSVar4;
            pGVar9 = this.NOJCHPLNNHJ;
            pGVar7 = pGVar9[0];
            UtilityClass.SetActiveSafe(pGVar7, (this.JNGNLKAOGGM) == (1));
            pGVar9 = this.NOJCHPLNNHJ;
            pGVar7 = pGVar9[1];
            UtilityClass.SetActiveSafe(pGVar7, this.JNGNLKAOGGM == 2 || this.JNGNLKAOGGM == 3);
            pGVar9 = this.NOJCHPLNNHJ;
            pGVar7 = pGVar9[2];
            UtilityClass.SetActiveSafe(pGVar7, (3) < (this.JNGNLKAOGGM));
            GKMEFHBPPKM = this.FNMCEJAGEGL.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                int EEMBMICGNJJ;
                UIManager this_00;
                UI_Popup_PlayerInfo this_01;

                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo) as UI_Popup_PlayerInfo;
                EEMBMICGNJJ = character.mID;
                this_01.Init(EEMBMICGNJJ, 1, false, new());
                return;
            });
        }
        return;
    }
}