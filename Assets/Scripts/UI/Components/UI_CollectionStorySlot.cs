using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_CollectionStorySlot : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private UILabel HMGMLAPEKHK;
    private GameObject OAPCGHNCEBJ;
    private CharPortrait[] GJIMFJJDMGE;
    private UISprite BCLALINODKO;
    private UILabel IHEBNLFCBGK;
    private GameObject CDGNLNPENGI;
    private UIButton KIOJCFGNONG;
    private UIButton MLIAOKKNBIG;
    private int LAKCHBIFDOA;
    private GameObject LFEOMOLLPPE;
    private GameDefine.CollectionStoryStr KEJOBOIHDOJ;
    private GameDefine.CharCollectionStoryObj KBIKKAHPMCF;

    private class CharPortrait : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private GameObject OAPCGHNCEBJ;
        private GameObject[] PMOLNNEONDE;
        private GameObject[] DFNLIHPOEKD;
        private UISprite ADPGKHJFOIO;
        private GameObject LPMAADBCPKP;

        public void Awake()
        {
            int uVar1;
            Transform pTVar2;
            GameObject pGVar3;
            object pOVar4;
            string pSVar5;
            UISprite pUVar8;
            int uVar9;
            GameObject[] pGVar10;
            int uStack_58;
            int uStack_54;

            pTVar2 = this.transform;
            this.JJMOAMBLDHO = pTVar2;
            pTVar2 = pTVar2.Find("Portrait_Finish");
            pGVar3 = pTVar2.gameObject;
            this.OAPCGHNCEBJ = pGVar3;
            uVar9 = 0;
            do
            {
                pGVar10 = this.PMOLNNEONDE;
                pTVar2 = this.JJMOAMBLDHO;
                uStack_54 = uVar9;
                pOVar4 = uStack_54.ToString();
                pSVar5 = UtilityClass.StrFormat("Portrait_Bg/GradeGroup_Birth/Grade{0}", pOVar4);
                pTVar2 = pTVar2.Find(pSVar5);
                pGVar3 = pTVar2.gameObject;
                pGVar10[uVar9] = pGVar3;
                pGVar10 = this.DFNLIHPOEKD;
                pTVar2 = this.JJMOAMBLDHO;
                uStack_58 = uVar9;
                pOVar4 = uStack_58.ToString();
                pSVar5 = UtilityClass.StrFormat("Portrait_Bg/GradeGroup_Awaken/Grade{0}", pOVar4);
                pTVar2 = pTVar2.Find(pSVar5);
                pGVar3 = pTVar2.gameObject;
                uVar1 = (uVar9) + (1);
                pGVar10[uVar9] = pGVar3;
                uVar9 = uVar1;
            } while ((uVar1) != (6));
            pTVar2 = this.JJMOAMBLDHO.Find("Portrait_Bg/Cha");
            pUVar8 = pTVar2.GetComponent<UISprite>();
            this.ADPGKHJFOIO = pUVar8;
            pTVar2 = this.JJMOAMBLDHO.Find("Portrait_Bg/Dim");
            if ((pTVar2) != (null))
            {
                pGVar3 = pTVar2.gameObject;
                this.LPMAADBCPKP = pGVar3;
                return;
            }
        }

        public CharPortrait()
        {
            GameObject[] pGVar1;
            pGVar1 = new GameObject[6];
            this.PMOLNNEONDE = pGVar1;
            pGVar1 = new GameObject[6];
            this.DFNLIHPOEKD = pGVar1;
        }
    }

    public void Awake()
    {
        bool bVar2;
        Transform pTVar3;
        UILabel pUVar4;
        GameObject pGVar5;
        CharPortrait[] pUVar6;
        CharPortrait pUVar7;
        UISprite pUVar10;
        UIButton pUVar11;
        UIManager this_00;
        UI_Collection x;
        TableManager pTVar13;
        string pSVar14;
        List<EventDelegate> pLVar15;

        pTVar3 = this.transform;
        this.JJMOAMBLDHO = pTVar3;
        pTVar3 = pTVar3.Find("Acc_Icon/Label_Tit");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.HMGMLAPEKHK = pUVar4;
        pTVar3 = this.JJMOAMBLDHO.Find("Acc_Icon/Label_Tit/Finish");
        pGVar5 = pTVar3.gameObject;
        this.OAPCGHNCEBJ = pGVar5;
        pUVar6 = new CharPortrait[4];
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Cha1");
        pGVar5 = pTVar3.gameObject;
        pUVar7 = pGVar5.AddComponent<CharPortrait>();
        pUVar6[0] = pUVar7;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Cha2");
        pGVar5 = pTVar3.gameObject;
        pUVar7 = pGVar5.AddComponent<CharPortrait>();
        pUVar6[1] = pUVar7;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Cha3");
        pGVar5 = pTVar3.gameObject;
        pUVar7 = pGVar5.AddComponent<CharPortrait>();
        pUVar6[2] = pUVar7;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_List/Group_Cha4");
        pGVar5 = pTVar3.gameObject;
        pUVar7 = pGVar5.AddComponent<CharPortrait>();
        pUVar6[3] = pUVar7;
        this.GJIMFJJDMGE = pUVar6;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Reward/Label_Item/Icon");
        pUVar10 = pTVar3.GetComponent<UISprite>();
        this.BCLALINODKO = pUVar10;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Reward/Label_Item");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.IHEBNLFCBGK = pUVar4;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Reward/Label_Ing");
        pGVar5 = pTVar3.gameObject;
        this.CDGNLNPENGI = pGVar5;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Reward/Btn_Clear");
        pUVar11 = pTVar3.GetComponent<UIButton>();
        this.KIOJCFGNONG = pUVar11;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Reward/Btn_Story");
        pUVar11 = pTVar3.GetComponent<UIButton>();
        this.MLIAOKKNBIG = pUVar11;
        pLVar15 = this.KIOJCFGNONG.onClick;
        EventDelegate.Set(pLVar15, ClearAction);
        pLVar15 = this.MLIAOKKNBIG.onClick;
        EventDelegate.Set(pLVar15, StoryAction);
        this_00 = UIManager.Instance;
        x = this_00.GetCurrentMainUI() as UI_Collection;
        bVar2 = x != null;
        if (bVar2)
        {
            this.LFEOMOLLPPE = x.mGoStoryBg;
        }
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Reward/Label_Ing");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        pSVar14 = pTVar13.GetDescription("achievement_btn_0004");
        pUVar4.text = pSVar14;
        pTVar3 = this.JJMOAMBLDHO.Find("Group_Reward/Btn_Clear/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar13 = TableManager.Instance;
        if ((pTVar13) != (null))
        {
            pSVar14 = pTVar13.GetDescription("selectstage_0016");
            pUVar4.text = pSVar14;
            pTVar3 = this.JJMOAMBLDHO.Find("Group_Reward/Btn_Story/Background/Label");
            pUVar4 = pTVar3.GetComponent<UILabel>();
            pTVar13 = TableManager.Instance;
            if ((pTVar13) != (null))
            {
                pSVar14 = pTVar13.GetDescription("collection_btn_0008");
                if ((pUVar4) != (null))
                {
                    pUVar4.text = pSVar14;
                    return;
                }
            }
        }
    }

    private void ClearAction()
    {
        throw new NotImplementedException();
    }

    private void StoryAction()
    {
        throw new NotImplementedException();
    }
}