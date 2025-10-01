using System;
using UnityEngine;

public class UI_Result_Sub_Reward : MonoBehaviour
{
    private Reward[] HHKMPDFEDAG;
    private UILabel LLIMFFJHENA;
    private UILabel FCDIOPONOKN;
    private UILabel KCEEOHCFJBA;
    private UISprite GEEGEJJPFEB;
    private UIGrid AOKMGKLPDOE;
    private Action PJDOFJMDGOC;
    private Action ANKIALENEAE;
    private float[] PDPPBNOMDCB;

    public struct Reward
    {
        public GameDefine.RewardItemObj mRewardItemObj;
        public UI_PortraitInfo mChar;
        public UIEventTrigger mEtChar;
        public UI_PortraitInfo_Equip mEquip;
        public UIEventTrigger mEtEquip;
        public UISprite mSpItem;
        public UILabel mLbNum;
        public UIEventTrigger mEtItem;
        public GameObject mGoThis;
        public GameObject mGoNone;
        public GameObject mGoNotOpen;
        public GameObject mGoSrank;
    }

    public UI_Result_Sub_Reward()
    {
        // note: cannot know for sure if this is correct.
        // adjust from PrivateImplementationDetails later if this is garbage.
        this.PDPPBNOMDCB = new float[] { 180, 205, 230, 255, 280 };
    }

    public void Init()
    {
        int iVar1;
        bool bVar2;
        Reward[] pUVar3;
        string pSVar5;
        GameObject pGVar6;
        Transform pTVar8;
        UITweener[] pUVar9;
        UI_PortraitInfo pUVar10;
        UIEventTrigger pUVar11;
        UI_PortraitInfo_Equip pUVar12;
        TableManager this_00;
        Transform pTVar13;
        UIGrid pUVar14;
        UILabel pUVar15;
        UISprite pUVar16;
        GameObject pUVar17;
        uint uVar18;
        UITweener pUVar19;
        float[] pSVar20;
        uint uVar21;
        Vector3 value;
        uint local_88;
        uint local_84;

        pUVar3 = new Reward[5];
        this.HHKMPDFEDAG = pUVar3;
        pUVar17 = null;
        uVar21 = 0;
        while (true)
        {
            iVar1 = pUVar3.Length;
            pTVar13 = this.transform;
            if ((iVar1) <= (uVar21))
            {
                pTVar13 = pTVar13.Find("Base/Group_BonusReward");
                pUVar14 = pTVar13.GetComponent<UIGrid>();
                this.AOKMGKLPDOE = pUVar14;
                pTVar13 = this.transform;
                pTVar13 = pTVar13.Find("Base/Item_00/Label_Info");
                pUVar15 = pTVar13.GetComponent<UILabel>();
                this.LLIMFFJHENA = pUVar15;
                pTVar13 = this.transform;
                pTVar13 = pTVar13.Find("Base/Item_01/Label_Info");
                pUVar15 = pTVar13.GetComponent<UILabel>();
                this.FCDIOPONOKN = pUVar15;
                pTVar13 = this.transform;
                pTVar13 = pTVar13.Find("Base/Item_02/Label_Info");
                pUVar15 = pTVar13.GetComponent<UILabel>();
                this.KCEEOHCFJBA = pUVar15;
                pTVar13 = this.transform;
                pTVar13 = pTVar13.Find("Base/Item_02");
                pUVar16 = pTVar13.GetComponent<UISprite>();
                this.GEEGEJJPFEB = pUVar16;
                return;
            }
            local_84 = uVar21;
            pSVar5 = UtilityClass.StrFormat("Base/Group_BonusReward/Reward_{0}", local_84.ToString());
            pTVar13 = pTVar13.Find(pSVar5);
            bVar2 = pTVar13 != null;
            pUVar3 = this.HHKMPDFEDAG;
            if (bVar2)
            {
                pTVar13 = this.transform;
                local_88 = uVar21;
                pSVar5 = UtilityClass.StrFormat("Base/Group_BonusReward/Reward_{0}", local_88.ToString());
                pTVar13 = pTVar13.Find(pSVar5);
                pGVar6 = pTVar13.gameObject;
                pUVar3[uVar21].mGoThis = pGVar6;
            }
            else
            {
                pUVar17 = GameObject.Instantiate<GameObject>(pUVar17);
                pUVar3[uVar21].mGoThis = pUVar17;
                pUVar3 = this.HHKMPDFEDAG;
                pGVar6 = pUVar3[uVar21].mGoThis;
                pTVar13 = pGVar6.transform;
                pTVar8 = this.transform;
                pTVar8 = pTVar8.Find("Base/Group_BonusReward");
                pTVar13.parent = pTVar8;
                pUVar3 = this.HHKMPDFEDAG;
                pGVar6 = pUVar3[uVar21].mGoThis;
                pTVar13 = pGVar6.transform;
                value = Vector3.one;
                pTVar13.localScale = value;
            }
            pUVar3 = this.HHKMPDFEDAG;
            pGVar6 = pUVar3[uVar21].mGoThis;
            pUVar9 = pGVar6.GetComponentsInChildren<UITweener>(true);
            uVar18 = 0;
            while (true)
            {
                if ((pUVar9.Length) <= (uVar18))
                {
                    break;
                }
                pUVar19 = pUVar9[uVar18];
                if ((pUVar19.duration) != (0.0))
                {
                    pSVar20 = this.PDPPBNOMDCB;
                    pUVar19 = pUVar9[uVar18];
                    pUVar19.delay = (pSVar20[uVar21]) / (100.0f);
                }
                uVar18 = (uVar18) + (1);
            }
            pUVar3 = this.HHKMPDFEDAG;
            pGVar6 = pUVar3[uVar21].mGoThis;
            pTVar13 = pGVar6.transform;
            pTVar13 = pTVar13.Find("Char");
            pGVar6 = pTVar13.gameObject;
            pUVar10 = pGVar6.AddComponent<UI_PortraitInfo>();
            pUVar3[uVar21].mChar = pUVar10;
            pUVar3 = this.HHKMPDFEDAG;
            pUVar10 = pUVar3[uVar21].mChar;
            pUVar10.Init();
            pUVar3 = this.HHKMPDFEDAG;
            pUVar10 = pUVar3[uVar21].mChar;
            pGVar6 = pUVar10.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            pUVar3 = this.HHKMPDFEDAG;
            pUVar10 = pUVar3[uVar21].mChar;
            pUVar11 = pUVar10.GetComponent<UIEventTrigger>();
            pUVar3[uVar21].mEtChar = pUVar11;
            pUVar3 = this.HHKMPDFEDAG;
            pGVar6 = pUVar3[uVar21].mGoThis;
            pTVar13 = pGVar6.transform;
            pTVar13 = pTVar13.Find("Equip");
            pGVar6 = pTVar13.gameObject;
            pUVar12 = pGVar6.AddComponent<UI_PortraitInfo_Equip>();
            pUVar3[uVar21].mEquip = pUVar12;
            pUVar3 = this.HHKMPDFEDAG;
            pUVar12 = pUVar3[uVar21].mEquip;
            pUVar12.Init();
            pUVar3 = this.HHKMPDFEDAG;
            pUVar12 = pUVar3[uVar21].mEquip;
            pGVar6 = pUVar12.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            pUVar3 = this.HHKMPDFEDAG;
            pUVar12 = pUVar3[uVar21].mEquip;
            pUVar11 = pUVar12.GetComponent<UIEventTrigger>();
            pUVar3[uVar21].mEtEquip = pUVar11;
            pUVar3 = this.HHKMPDFEDAG;
            if ((pUVar3.Length) <= (uVar21))
            {
                break;
            }
            pGVar6 = pUVar3[uVar21].mGoThis;
            pTVar13 = pGVar6.transform;
            pTVar13 = pTVar13.Find("Item/Item");
            pUVar16 = pTVar13.GetComponent<UISprite>();
            pUVar3[uVar21].mSpItem = pUVar16;
            pUVar3 = this.HHKMPDFEDAG;
            pGVar6 = pUVar3[uVar21].mGoThis;
            pTVar13 = pGVar6.transform;
            pTVar13 = pTVar13.Find("Item/Label_Info");
            pGVar6 = pTVar13.gameObject;
            pUVar15 = pGVar6.GetComponent<UILabel>();
            pUVar3[uVar21].mLbNum = pUVar15;
            pUVar3 = this.HHKMPDFEDAG;
            pUVar16 = pUVar3[uVar21].mSpItem;
            pTVar13 = pUVar16.transform;
            pTVar13 = pTVar13.parent;
            pGVar6 = pTVar13.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            pUVar3 = this.HHKMPDFEDAG;
            pUVar16 = pUVar3[uVar21].mSpItem;
            pTVar13 = pUVar16.transform;
            pTVar13 = pTVar13.parent;
            pUVar11 = pTVar13.GetComponent<UIEventTrigger>();
            pUVar3[uVar21].mEtItem = pUVar11;
            pUVar3 = this.HHKMPDFEDAG;
            pGVar6 = pUVar3[uVar21].mGoThis;
            pTVar13 = pGVar6.transform;
            pTVar13 = pTVar13.Find("Defeat");
            pGVar6 = pTVar13.gameObject;
            pUVar3[uVar21].mGoNone = pGVar6;
            pUVar3 = this.HHKMPDFEDAG;
            UtilityClass.SetActiveSafe(pUVar3[uVar21].mGoNone, false);
            pUVar3 = this.HHKMPDFEDAG;
            pGVar6 = pUVar3[uVar21].mGoThis;
            pTVar13 = pGVar6.transform;
            pTVar13 = pTVar13.Find("Not Open");
            pGVar6 = pTVar13.gameObject;
            pUVar3[uVar21].mGoNotOpen = pGVar6;
            pUVar3 = this.HHKMPDFEDAG;
            UtilityClass.SetActiveSafe(pUVar3[uVar21].mGoNotOpen, false);
            pUVar3 = this.HHKMPDFEDAG;
            pGVar6 = pUVar3[uVar21].mGoThis;
            pTVar13 = pGVar6.transform;
            pTVar13 = pTVar13.Find("S rank Title");
            bVar2 = pTVar13 != null;
            if (bVar2)
            {
                pUVar3 = this.HHKMPDFEDAG;
                pGVar6 = pTVar13.gameObject;
                pUVar3[uVar21].mGoSrank = pGVar6;
                pUVar3 = this.HHKMPDFEDAG;
                pGVar6 = pUVar3[uVar21].mGoSrank;
                pTVar13 = pGVar6.transform;
                pTVar13 = pTVar13.Find("Label_Srank");
                pUVar15 = pTVar13.GetComponent<UILabel>();
                this_00 = TableManager.Instance;
                pSVar5 = this_00.GetDescription("battleresult_0041");
                pUVar15.text = pSVar5;
                pUVar3 = this.HHKMPDFEDAG;
                pGVar6 = pUVar3[uVar21].mGoSrank;
                UtilityClass.SetActiveSafe(pGVar6, false);
            }
            pUVar3 = this.HHKMPDFEDAG;
            pGVar6 = pUVar3[uVar21].mGoThis;
            UtilityClass.SetActiveSafe(pGVar6, false);
            pUVar3 = this.HHKMPDFEDAG;
            pUVar17 = pUVar3[uVar21].mGoThis;
            pUVar3 = this.HHKMPDFEDAG;
            uVar21 = (uVar21) + (1);
        }
    }
}