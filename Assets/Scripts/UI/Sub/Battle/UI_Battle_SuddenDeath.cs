using System;
using UnityEngine;

public class UI_Battle_SuddenDeath : BaseSubUI
{
    private Animation MDBHEJDOKFK; 
    private UILabel CPJBNAHENGN;
    private int OPHLMJDDDIN;
    private string KDGGBKLPGHI;
    private GameObject KKOJDOGJGBK;
    private TweenAlpha CJFHKOCHLFA;

    public UI_Battle_SuddenDeath()
    {
        KDGGBKLPGHI = string.Empty;
    }

    public void Init(Transform KBIEAJADNKN)
    {
        GameInfo this_00;
        string pSVar2;
        SystemLanguage pOVar3;
        UPResourceManager this_01;
        GameObject this_02;
        Transform pTVar6;
        Transform pTVar7;
        UIManager this_03;
        Animation pUVar8;
        TweenAlpha pTVar9;
        UILabel pUVar10;
        GameObject this_04;
        string ppSVar12;
        string ppSVar13;
        Vector3 VVar14;

        this_00 = GameInfo.Instance;
        pSVar2 = this_00.CurrentLanguage;
        pOVar3 = Enum.Parse<SystemLanguage>(pSVar2);
        if ((pOVar3) != SystemLanguage.Chinese)
        {
            if ((pOVar3) == SystemLanguage.Russian)
            {
                ppSVar12 = "-rus";
                ppSVar13 = "UI/Prefab/UI_Battle_SuddenDeath-rus";
            }
            else if ((pOVar3) != SystemLanguage.ChineseSimplified)
            {
                ppSVar12 = string.Empty;
                ppSVar13 = "UI/Prefab/UI_Battle_SuddenDeath-default";
            }
            else
            {
                ppSVar12 = "-zhcn";
                ppSVar13 = "UI/Prefab/UI_Battle_SuddenDeath-zhcn";
            }
        } else
        {
            ppSVar12 = "-zhcn";
            ppSVar13 = "UI/Prefab/UI_Battle_SuddenDeath-zhcn";
        }
        pSVar2 = ppSVar13;
        this.KDGGBKLPGHI = ppSVar12;
        this_01 = UPResourceManager.Instance;
        this_02 = this_01.LoadResource<GameObject>(pSVar2, null, -(1), null, UPSoundManager.Type.None);
        this.KKOJDOGJGBK = this_02;
        pTVar6 = this_02.transform;
        pTVar7 = this.transform;
        pTVar6.parent = pTVar7;
        VVar14 = Vector3.zero;
        pTVar6.localPosition = VVar14;
        VVar14 = Vector3.one;
        pTVar6.localScale = VVar14;
        this_03 = UIManager.Instance;
        this_03.SetOtherFont(pTVar6);
        pTVar7 = pTVar6.Find("Base");
        pUVar8 = pTVar7.GetComponent<Animation>();
        this.MDBHEJDOKFK = pUVar8;
        pTVar9 = KBIEAJADNKN.GetComponent<TweenAlpha>();
        this.CJFHKOCHLFA = pTVar9;
        pTVar7 = KBIEAJADNKN.Find("Label");
        pUVar10 = pTVar7.GetComponent<UILabel>();
        this.CPJBNAHENGN = pUVar10;
        pTVar7 = pTVar6.Find("Base/Text/Text01");
        UIUtilityClass.SetTextImageSprite(pTVar7);
        pTVar6 = pTVar6.Find("Base/Text/Text02");
        UIUtilityClass.SetTextImageSprite(pTVar6);
        this.KKOJDOGJGBK.SetActive(false);
        this_04 = this.CJFHKOCHLFA.gameObject;
        this_04.SetActive(false);
        return;
    }

}