using System.Collections;
using UnityEngine;
using static GameDefine;

public class UI_Battle_Combo : MonoBehaviour
{
    private Combo DAELAGIFEEA;
    private Combo BOHLDLMALOD;
    private WaitForSeconds DCIAIOJBGEG;

    public struct Combo
    {
        public UIPlayTween mPt;
        public UISprite mSpNum1;
        public UISprite mSpNum2;
        public Transform mTrCombo;
        public UILabel mLbAddValue1;
        public UILabel mLbAddValue2;
    }

    public UI_Battle_Combo()
    {
        DCIAIOJBGEG = new(1.0f);
    }

    public void Init()
    {
        Transform pTVar1;
        UIPlayTween pUVar2;
        UISprite pUVar3;
        UILabel pUVar4;
        GameObject pGVar5;
        UIPlayTween pUVar6;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/Combo/Combo");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy/Combo/Combo");
        UIUtilityClass.SetTextImageSprite(pTVar1);
        this.DAELAGIFEEA.mLbAddValue1 = null;
        this.DAELAGIFEEA.mLbAddValue2 = null;
        this.DAELAGIFEEA.mSpNum2 = null;
        this.DAELAGIFEEA.mTrCombo = null;
        this.DAELAGIFEEA.mPt = null;
        this.DAELAGIFEEA.mSpNum1 = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.DAELAGIFEEA.mPt = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/Combo/Count");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.DAELAGIFEEA.mSpNum1 = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/Combo/Count_Add");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.DAELAGIFEEA.mSpNum2 = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/Combo");
        this.DAELAGIFEEA.mTrCombo = pTVar1;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/Label_Add/Label_Add1");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        this.DAELAGIFEEA.mLbAddValue1 = pUVar4;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Player/Label_Add/Label_Add2");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pUVar6 = this.DAELAGIFEEA.mPt;
        this.DAELAGIFEEA.mLbAddValue2 = pUVar4;
        pGVar5 = pUVar6.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, false);
        this.BOHLDLMALOD.mLbAddValue2 = null;
        this.BOHLDLMALOD.mLbAddValue1 = null;
        this.BOHLDLMALOD.mTrCombo = null;
        this.BOHLDLMALOD.mSpNum2 = null;
        this.BOHLDLMALOD.mSpNum1 = null;
        this.BOHLDLMALOD.mPt = null;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy");
        pUVar2 = pTVar1.GetComponent<UIPlayTween>();
        this.BOHLDLMALOD.mPt = pUVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy/Count");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        this.BOHLDLMALOD.mSpNum1 = pUVar3;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Enemy/Count_Add");
        pUVar3 = pTVar1.GetComponent<UISprite>();
        pUVar6 = this.BOHLDLMALOD.mPt;
        this.BOHLDLMALOD.mSpNum2 = pUVar3;
        pGVar5 = pUVar6.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, false);
        pGVar5 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, true);
        return;
    }

    public void ShowCombo(EPARTY_TYPE KEKGGPKAPND, int NPKGEJBHFOE, bool EDIFHAKIJBE, int LHKNLIHHPLM, int FKEFEGDKGHK)
    {
        GameObject pGVar1;
        IEnumerator routine;
        UIPlayTween pUVar2;
        Combo pUVar3;
        Combo local_110;
        Combo local_e0;
        Combo local_b0;
        Combo local_80;

        switch (KEKGGPKAPND)
        {
            case EPARTY_TYPE.USER:
            case EPARTY_TYPE.USER_FRIEND:
                pUVar3 = this.BOHLDLMALOD;
                pGVar1 = pUVar3.mPt.gameObject;
                UtilityClass.SetActiveSafe(pGVar1, true);
                pUVar2 = pUVar3.mPt;
                pUVar2.Play(true);
                local_80 = this.BOHLDLMALOD;
                local_80.mPt = pUVar3.mPt;
                SetComboNum(local_80, NPKGEJBHFOE, LHKNLIHHPLM, FKEFEGDKGHK);
                if (!(EDIFHAKIJBE))
                {
                    return;
                }
                local_b0 = this.BOHLDLMALOD;
                local_b0.mPt = pUVar3.mPt;
                routine = this.HideCombo(local_b0);
                break;
            case EPARTY_TYPE.ENEMY:
            case EPARTY_TYPE.ENEMY_FRIEND:
                pUVar3 = this.DAELAGIFEEA;
                pGVar1 = pUVar3.mPt.gameObject;
                UtilityClass.SetActiveSafe(pGVar1, true);
                pUVar2 = pUVar3.mPt;
                pUVar2.Play(true);
                local_e0 = this.DAELAGIFEEA;
                local_e0.mPt = pUVar3.mPt;
                SetComboNum(local_e0, NPKGEJBHFOE, LHKNLIHHPLM, FKEFEGDKGHK);
                if (!(EDIFHAKIJBE))
                {
                    return;
                }
                local_110 = this.DAELAGIFEEA;
                local_110.mPt = pUVar3.mPt;
                routine = this.HideCombo(local_110);
                break;
            default:
                return;
        }
        this.StartCoroutine(routine);
        return;
    }

    public void SetComboNum(Combo OPLBLGDDFGA, int PKDMEJBCGEI, int LHKNLIHHPLM, int FKEFEGDKGHK)
    {
        bool bVar1;
        string pSVar3;
        TableManager pTVar4;
        GameObject pGVar5;
        UILabel pUVar6;
        float fVar9;
        Vector3 VVar10;
        int local_6c;
        int local_68;
        int local_64;
        Vector2 in_d1;

        local_64 = PKDMEJBCGEI;
        pSVar3 = UtilityClass.StrFormat("ui_in_combo{0}", local_64);
        OPLBLGDDFGA.mSpNum1.spriteName = pSVar3;
        OPLBLGDDFGA.mSpNum2.spriteName = pSVar3;
        pUVar6 = OPLBLGDDFGA.mLbAddValue1;
        bVar1 = pUVar6 != null;
        if (bVar1)
        {
            pUVar6 = OPLBLGDDFGA.mLbAddValue2;
            bVar1 = pUVar6 != null;
            if (bVar1)
            {
                pUVar6 = OPLBLGDDFGA.mLbAddValue1;
                if ((LHKNLIHHPLM) == (0))
                {
                    pGVar5 = pUVar6.gameObject;
                    pGVar5.SetActive(false);
                    pUVar6 = OPLBLGDDFGA.mLbAddValue1;
                    in_d1 = pUVar6.localSize;
                    fVar9 = (0.0f) - (in_d1.y);
                }
                else
                {
                    pTVar4 = TableManager.Instance;
                    pSVar3 = pTVar4.GetDescription("common0062");
                    local_68 = LHKNLIHHPLM;
                    pSVar3 = UtilityClass.StrFormat(pSVar3, local_68);
                    pUVar6.text = pSVar3;
                    pGVar5 = OPLBLGDDFGA.mLbAddValue1.gameObject;
                    pGVar5.SetActive(true);
                    fVar9 = 0.0f;
                }
                pUVar6 = OPLBLGDDFGA.mLbAddValue2;
                if ((FKEFEGDKGHK) == (0))
                {
                    pGVar5 = pUVar6.gameObject;
                    pGVar5.SetActive(false);
                    pUVar6 = OPLBLGDDFGA.mLbAddValue2;
                    in_d1 = pUVar6.localSize;
                    fVar9 = (fVar9) - (in_d1.y);
                }
                else
                {
                    pTVar4 = TableManager.Instance;
                    pSVar3 = pTVar4.GetDescription("common0063");
                    local_6c = FKEFEGDKGHK;
                    pSVar3 = UtilityClass.StrFormat(pSVar3, local_6c);
                    pUVar6.text = pSVar3;
                    pGVar5 = OPLBLGDDFGA.mLbAddValue2.gameObject;
                    pGVar5.SetActive(true);
                }
                VVar10 = OPLBLGDDFGA.mTrCombo.localPosition;
                VVar10.y = fVar9;
                OPLBLGDDFGA.mTrCombo.localPosition = VVar10;
            }
        }
        return;
    }

    public IEnumerator HideCombo(Combo combo)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        GameObject BGPFPBHEKJL;
        WaitForSeconds pWVar1;
        UIPlayTween this_00;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                this_00 = combo.mPt;
                DKPPOLODFOJ = -(1);
                BGPFPBHEKJL = this_00.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                if ((this) != (null))
                {
                    pWVar1 = this.DCIAIOJBGEG;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }
}