using UnityEngine;
using static GameDefine;

public class UI_Pvp_BattleSlot : MonoBehaviour
{
    private UILabel LJGPIBIDCMC;
    private UILabel HHPMOPKIMHJ;
    private UILabel OEEBKFALDBH;
    private UILabel CPEHKBJNIEP;
    private UILabel DBFEOLNAMEC;
    private UISprite BCOELJHJLHC;
    private GameObject CGHFMICOPLB;
    private GameObject CLKPONIAOBK;
    private UI_PortraitInfo[] CIOICHDIEAK;
    private GameDefine.BattleListData CHCKFMNHMMI;

    public void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UILabel pUVar3;
        UISprite pUVar4;
        TableManager pTVar5;
        string pSVar6;
        UI_PortraitInfo[] pUVar7;
        UI_PortraitInfo pUVar8;
        int uVar11;
        int uStack_54;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Name@New01");
        pGVar2 = pTVar1.gameObject;
        pGVar2.SetActive(true);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Name");
        pGVar2 = pTVar1.gameObject;
        pGVar2.SetActive(false);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Name@New01/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.LJGPIBIDCMC = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Rank/Box/Label_Point-data");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.OEEBKFALDBH = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Rank/Box/Label_Point");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.HHPMOPKIMHJ = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Name@New01/Label_GuildName_Empty");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.CPEHKBJNIEP = pUVar3;
        pUVar3.text = string.Empty;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Name@New01/Label_GuildName");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.DBFEOLNAMEC = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Rank/Icon");
        pUVar4 = pTVar1.GetComponent<UISprite>();
        this.BCOELJHJLHC = pUVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Btn_Lose");
        pGVar2 = pTVar1.gameObject;
        this.CGHFMICOPLB = pGVar2;
        pTVar1 = pGVar2.transform;
        pTVar1 = pTVar1.Find("Label_Fight");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("rankgame_0001");
        pUVar3.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Group_Btn/Btn_Win");
        pGVar2 = pTVar1.gameObject;
        this.CLKPONIAOBK = pGVar2;
        pTVar1 = pGVar2.transform;
        pTVar1 = pTVar1.Find("Label_Fight");
        if ((pTVar1) != (null))
        {
            pUVar3 = pTVar1.GetComponent<UILabel>();
            pTVar5 = TableManager.Instance;
            pSVar6 = pTVar5.GetDescription("rankgame_0009");
            pUVar3.text = pSVar6;
            pUVar7 = new UI_PortraitInfo[4];
            this.CIOICHDIEAK = pUVar7;
            uVar11 = 0;
            while (true)
            {
                if ((pUVar7.Length) <= (uVar11))
                {
                    return;
                }
                pUVar7 = this.CIOICHDIEAK;
                pTVar1 = this.transform;
                uStack_54 = uVar11;
                pSVar6 = UtilityClass.StrFormat("Group_Character/{0}", uStack_54);
                pTVar1 = pTVar1.Find(pSVar6);
                pGVar2 = pTVar1.gameObject;
                pUVar8 = pGVar2.AddComponent<UI_PortraitInfo>();
                pUVar7[uVar11] = pUVar8;
                pUVar7 = this.CIOICHDIEAK;
                if ((pUVar7) == (null))
                {
                    break;
                }
                pUVar7[uVar11].Init();
                pUVar7 = this.CIOICHDIEAK;
                uVar11 = (uVar11) + (1);
            }
        }
    }

    public void SetData(BattleListData BNMJIEOGOEG)
    {
        int piVar1;
        bool bVar2;
        int iVar3;
        TableManager pTVar4;
        string pSVar5;
        TableManager this_00;
        GameObject pGVar7;
        int index;
        UILabel pUVar8;
        int uVar9;
        UISprite this_01;
        UI_PortraitInfo[] pUVar10;
        UI_PortraitInfo this_02;
        PvpGrade aGStack_238;
        PvPBattleCharacterInfoStr GStack_178;
        int iStack_64;

        this.CHCKFMNHMMI = BNMJIEOGOEG;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("battleready0021");
        iStack_64 = BNMJIEOGOEG.mLevel;
        pSVar5 = UtilityClass.StrFormat(pSVar5, iStack_64);
        pUVar8 = this.LJGPIBIDCMC;
        pSVar5 = UtilityClass.StrFormat_1("{0} {1}", pSVar5, BNMJIEOGOEG.mGameNickName);
        pUVar8.text = pSVar5;
        pUVar8 = this.OEEBKFALDBH;
        piVar1 = BNMJIEOGOEG.mScore;
        pSVar5 = Inlined.FUN_024e6208(piVar1, "N0");
        pUVar8.text = pSVar5;
        this_01 = this.BCOELJHJLHC;
        pTVar4 = TableManager.Instance;
        var GStack_178_00 = pTVar4.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, piVar1);
        pSVar5 = UIUtilityClass.GetSpriteName_PvpGrade(GStack_178_00.mPvp_grade);
        this_01.spriteName = pSVar5;
        pUVar8 = this.HHPMOPKIMHJ;
        pTVar4 = TableManager.Instance;
        this_00 = TableManager.Instance;
        aGStack_238 = this_00.GetPvpGradeByScore(PVP_GRADE_TYPE.PVP, piVar1);
        if ((pTVar4) != (null))
        {
            pSVar5 = pTVar4.GetDescription(aGStack_238.mDescription);
            pUVar8.text = pSVar5;
            UtilityClass.SetActiveSafe(this.CGHFMICOPLB, (BNMJIEOGOEG.mBattleState) == EPvPBattleResultType.FAIL);
            UtilityClass.SetActiveSafe(this.CLKPONIAOBK, (BNMJIEOGOEG.mBattleState) == EPvPBattleResultType.SUCCESS);
            uVar9 = 0;
            while (true)
            {
                if ((this.CIOICHDIEAK.Length) <= (uVar9))
                {
                    break;
                }
                pUVar10 = this.CIOICHDIEAK;
                pGVar7 = pUVar10[uVar9].gameObject;
                UtilityClass.SetActiveSafe(pGVar7, false);
                uVar9 = (uVar9) + (1);
            }
            index = 0;
            uVar9 = 0;
            do
            {
                iVar3 = BNMJIEOGOEG.mCharacterInfos.Count;
                if ((iVar3) <= (index))
                {
                    pGVar7 = this.DBFEOLNAMEC.gameObject;
                    pGVar7.SetActive(false);
                    pGVar7 = this.CPEHKBJNIEP.gameObject;
                    if ((pGVar7) != (null))
                    {
                        pGVar7.SetActive(false);
                        bVar2 = string.IsNullOrEmpty(BNMJIEOGOEG.mGuild_name);
                        if (bVar2)
                        {
                            pUVar8 = this.CPEHKBJNIEP;
                        }
                        else
                        {
                            this.DBFEOLNAMEC.text = BNMJIEOGOEG.mGuild_name;
                            pUVar8 = this.DBFEOLNAMEC;
                        }
                        pGVar7 = pUVar8.gameObject;
                        pGVar7.SetActive(true);
                        return;
                    }
                }
                GStack_178 = BNMJIEOGOEG.mCharacterInfos[index];
                if ((GStack_178.mCharObj.mChar_type) == (0))
                {
                    pUVar10 = this.CIOICHDIEAK;
                    this_02 = pUVar10[uVar9];
                    GStack_178 = BNMJIEOGOEG.mCharacterInfos[index];
                    var aGStack_238_00 = GStack_178;
                    var GStack_2f8_00 = aGStack_238_00;
                    this_02.SetData(GStack_2f8_00.mCharObj, EPARTY_TYPE.ENEMY, null);
                    pUVar10 = this.CIOICHDIEAK;
                    pGVar7 = pUVar10[uVar9].gameObject;
                    UtilityClass.SetActiveSafe(pGVar7, true);
                    uVar9 = (uVar9) + (1);
                }
                index = (index) + (1);
            } while (true);
        }
    }
}