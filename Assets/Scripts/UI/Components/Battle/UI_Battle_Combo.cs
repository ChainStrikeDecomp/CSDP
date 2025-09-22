using UnityEngine;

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

}