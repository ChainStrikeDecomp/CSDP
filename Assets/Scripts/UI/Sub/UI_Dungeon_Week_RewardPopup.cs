using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Dungeon_Week_RewardPopup : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private UILabel[] DDNLDGNMECP;
    private UISprite[][] BCLALINODKO;
    private UILabel[][] GDCFBNFIOJP;
    private UIEventTrigger[][] FNMCEJAGEGL;
    private Transform[][] CMOMDPDGBGL;
    private Transform MGDABBANCJN;
    private GameObject AEIKNLPACNK;
    private UIGrid MKAFBIPKBEB;
    private UISprite KKNLALIODLO;
    private UIButton KMDJAIPJBHF;
    private UIButton NFILMAPLOJP;
    private GameObject GAJDMMLPMCP;
    private List<DropListSlot> LJEGEMGKJPL;
    private UILabel ALCNLCILNOK;
    private int FADBKAHLMGI;

    private class DropListSlot : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private UIButton GEEBCHFPLPA;
        private GameObject AJFHKKHAJKB;
        private UILabel[] DDNLDGNMECP;

        public void Awake()
        {
            Transform pTVar1;
            UIButton pUVar2;
            GameObject pGVar3;
            UILabel[] pUVar4;
            UILabel pUVar5;

            pTVar1 = this.transform;
            this.JJMOAMBLDHO = pTVar1;
            pUVar2 = pTVar1.GetComponent<UIButton>();
            this.GEEBCHFPLPA = pUVar2;
            pTVar1 = this.JJMOAMBLDHO.Find("Block");
            pGVar3 = pTVar1.gameObject;
            this.AJFHKKHAJKB = pGVar3;
            pUVar4 = new UILabel[2];
            pTVar1 = this.JJMOAMBLDHO.Find("Block/Label");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            pUVar4[0] = pUVar5;
            pTVar1 = this.JJMOAMBLDHO.Find("Label");
            pUVar5 = pTVar1.GetComponent<UILabel>();
            if ((1) < (pUVar4.Length))
            {
                pUVar4[1] = pUVar5;
                this.DDNLDGNMECP = pUVar4;
                return;
            }
        }

        public void Set(int IDMNGAEOCBB, int HKBCDPHEEEA, string IBNNNEKJJJF, Action<int> HPKAGJKGDMC)
        {
            int iVar1;
            GameObject BGPFPBHEKJL;
            List<EventDelegate> GKMEFHBPPKM;
            UILabel[] pUVar3;

            var action = HPKAGJKGDMC;
            var index = IDMNGAEOCBB;
            GKMEFHBPPKM = this.GEEBCHFPLPA.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                action.Invoke(index);
                return;
            });
            pUVar3 = this.DDNLDGNMECP;
            pUVar3[0].text = IBNNNEKJJJF;
            pUVar3 = this.DDNLDGNMECP;
            pUVar3[1].text = IBNNNEKJJJF;
            BGPFPBHEKJL = this.AJFHKKHAJKB;
            iVar1 = index;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) == (HKBCDPHEEEA));
            return;
        }
    }

    public override void Awake()
    {
        Transform pTVar1;
        UILabel[] pUVar2;
        UILabel pUVar3;
        UISprite[][] pUVar6;
        UISprite[] pUVar7;
        UISprite pUVar8;
        UILabel[][] pUVar9;
        UIEventTrigger[][] pUVar10;
        UIEventTrigger[] pUVar11;
        UIEventTrigger pUVar12;
        Transform[][] pTVar13;
        Transform[] pTVar14;
        GameObject pGVar15;
        UIButton pUVar16;
        UIButton pUVar17;
        TableManager pTVar18;
        string pSVar19;
        List<EventDelegate> GKMEFHBPPKM;
        int uVar20;
        int iStack_64;

        base.Awake();
        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        pUVar2 = new UILabel[7];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[0] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[1] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[2] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_3/Bar/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[3] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_4/Bar/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[4] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_5/Bar/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[5] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_6/Bar/Label_Name");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[6] = pUVar3;
        this.DDNLDGNMECP = pUVar2;
        pUVar6 = new UISprite[3][];
        pUVar7 = new UISprite[7];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Group_Reward/Reward_1/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[0] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Group_Reward/Reward_1/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[1] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Group_Reward/Reward_1/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[2] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_3/Bar/Group_Reward/Reward_1/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[3] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_4/Bar/Group_Reward/Reward_1/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[4] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_5/Bar/Group_Reward/Reward_1/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[5] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_6/Bar/Group_Reward/Reward_1/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[6] = pUVar8;
        pUVar6[0] = pUVar7;
        pUVar7 = new UISprite[7];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Group_Reward/Reward_2/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[0] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Group_Reward/Reward_2/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[1] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Group_Reward/Reward_2/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[2] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_3/Bar/Group_Reward/Reward_2/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[3] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_4/Bar/Group_Reward/Reward_2/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[4] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_5/Bar/Group_Reward/Reward_2/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[5] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_6/Bar/Group_Reward/Reward_2/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[6] = pUVar8;
        pUVar6[1] = pUVar7;
        pUVar7 = new UISprite[7];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Group_Reward/Reward_3/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[0] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Group_Reward/Reward_3/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[1] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Group_Reward/Reward_3/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[2] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_3/Bar/Group_Reward/Reward_3/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[3] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_4/Bar/Group_Reward/Reward_3/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[4] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_5/Bar/Group_Reward/Reward_3/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[5] = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_6/Bar/Group_Reward/Reward_3/Item_Bg/Item");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        pUVar7[6] = pUVar8;
        pUVar6[2] = pUVar7;
        this.BCLALINODKO = pUVar6;
        pUVar9 = new UILabel[3][];
        pUVar2 = new UILabel[7];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Group_Reward/Reward_1/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[0] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Group_Reward/Reward_1/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[1] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Group_Reward/Reward_1/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[2] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_3/Bar/Group_Reward/Reward_1/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[3] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_4/Bar/Group_Reward/Reward_1/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[4] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_5/Bar/Group_Reward/Reward_1/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[5] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_6/Bar/Group_Reward/Reward_1/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[6] = pUVar3;
        pUVar9[0] = pUVar2;
        pUVar2 = new UILabel[7];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Group_Reward/Reward_2/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[0] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Group_Reward/Reward_2/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[1] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Group_Reward/Reward_2/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[2] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_3/Bar/Group_Reward/Reward_2/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[3] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_4/Bar/Group_Reward/Reward_2/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[4] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_5/Bar/Group_Reward/Reward_2/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[5] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_6/Bar/Group_Reward/Reward_2/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[6] = pUVar3;
        pUVar9[1] = pUVar2;
        pUVar2 = new UILabel[7];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Group_Reward/Reward_3/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[0] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Group_Reward/Reward_3/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[1] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Group_Reward/Reward_3/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[2] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_3/Bar/Group_Reward/Reward_3/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[3] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_4/Bar/Group_Reward/Reward_3/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[4] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_5/Bar/Group_Reward/Reward_3/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[5] = pUVar3;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_6/Bar/Group_Reward/Reward_3/Item_Bg/Label_Num");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pUVar2[6] = pUVar3;
        pUVar9[2] = pUVar2;
        this.GDCFBNFIOJP = pUVar9;
        pUVar10 = new UIEventTrigger[3][];
        pUVar11 = new UIEventTrigger[7];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Group_Reward/Reward_1");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[0] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Group_Reward/Reward_1");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[1] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Group_Reward/Reward_1");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[2] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_3/Bar/Group_Reward/Reward_1");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[3] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_4/Bar/Group_Reward/Reward_1");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[4] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_5/Bar/Group_Reward/Reward_1");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[5] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_6/Bar/Group_Reward/Reward_1");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[6] = pUVar12;
        pUVar10[0] = pUVar11;
        pUVar11 = new UIEventTrigger[7];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Group_Reward/Reward_2");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[0] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Group_Reward/Reward_2");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[1] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Group_Reward/Reward_2");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[2] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_3/Bar/Group_Reward/Reward_2");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[3] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_4/Bar/Group_Reward/Reward_2");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[4] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_5/Bar/Group_Reward/Reward_2");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[5] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_6/Bar/Group_Reward/Reward_2");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[6] = pUVar12;
        pUVar10[1] = pUVar11;
        pUVar11 = new UIEventTrigger[7];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Group_Reward/Reward_3");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[0] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Group_Reward/Reward_3");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[1] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Group_Reward/Reward_3");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[2] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_3/Bar/Group_Reward/Reward_3");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[3] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_4/Bar/Group_Reward/Reward_3");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[4] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_5/Bar/Group_Reward/Reward_3");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[5] = pUVar12;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_6/Bar/Group_Reward/Reward_3");
        pUVar12 = pTVar1.GetComponent<UIEventTrigger>();
        pUVar11[6] = pUVar12;
        pUVar10[2] = pUVar11;
        this.FNMCEJAGEGL = pUVar10;
        pTVar13 = new Transform[3][];
        pTVar14 = new Transform[7];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Group_Reward/Reward_1/Tooltip_Position");
        pTVar14[0] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Group_Reward/Reward_1/Tooltip_Position");
        pTVar14[1] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Group_Reward/Reward_1/Tooltip_Position");
        pTVar14[2] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_3/Bar/Group_Reward/Reward_1/Tooltip_Position");
        pTVar14[3] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_4/Bar/Group_Reward/Reward_1/Tooltip_Position");
        pTVar14[4] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_5/Bar/Group_Reward/Reward_1/Tooltip_Position");
        pTVar14[5] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_6/Bar/Group_Reward/Reward_1/Tooltip_Position");
        pTVar14[6] = pTVar1;
        pTVar13[0] = pTVar14;
        pTVar14 = new Transform[7];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Group_Reward/Reward_2/Tooltip_Position");
        pTVar14[0] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Group_Reward/Reward_2/Tooltip_Position");
        pTVar14[1] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Group_Reward/Reward_2/Tooltip_Position");
        pTVar14[2] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_3/Bar/Group_Reward/Reward_2/Tooltip_Position");
        pTVar14[3] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_4/Bar/Group_Reward/Reward_2/Tooltip_Position");
        pTVar14[4] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_5/Bar/Group_Reward/Reward_2/Tooltip_Position");
        pTVar14[5] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_6/Bar/Group_Reward/Reward_2/Tooltip_Position");
        pTVar14[6] = pTVar1;
        pTVar13[1] = pTVar14;
        pTVar14 = new Transform[7];
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_0/Bar/Group_Reward/Reward_3/Tooltip_Position");
        pTVar14[0] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_1/Bar/Group_Reward/Reward_3/Tooltip_Position");
        pTVar14[1] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_2/Bar/Group_Reward/Reward_3/Tooltip_Position");
        pTVar14[2] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_3/Bar/Group_Reward/Reward_3/Tooltip_Position");
        pTVar14[3] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_4/Bar/Group_Reward/Reward_3/Tooltip_Position");
        pTVar14[4] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_5/Bar/Group_Reward/Reward_3/Tooltip_Position");
        pTVar14[5] = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_List_Info/Grid/In_List_6/Bar/Group_Reward/Reward_3/Tooltip_Position");
        pTVar14[6] = pTVar1;
        pTVar13[2] = pTVar14;
        this.CMOMDPDGBGL = pTVar13;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_top/Btn_DropList_Rank/DropList/Grid");
        this.MGDABBANCJN = pTVar1;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_top/Btn_DropList_Rank/DropList");
        pGVar15 = pTVar1.gameObject;
        this.AEIKNLPACNK = pGVar15;
        var pUVar16_00 = this.MGDABBANCJN.GetComponent<UIGrid>();
        this.MKAFBIPKBEB = pUVar16_00;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_top/Btn_DropList_Rank/DropList/Base");
        pUVar8 = pTVar1.GetComponent<UISprite>();
        this.KKNLALIODLO = pUVar8;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_top/Btn_DropList_Rank/DropList/BackgroundBlack");
        pUVar17 = pTVar1.GetComponent<UIButton>();
        this.KMDJAIPJBHF = pUVar17;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_top/Btn_DropList_Rank");
        pUVar17 = pTVar1.GetComponent<UIButton>();
        this.NFILMAPLOJP = pUVar17;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_top/Btn_DropList_Rank/DropList/Grid/Slot");
        pGVar15 = pTVar1.gameObject;
        this.GAJDMMLPMCP = pGVar15;
        pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_top/Btn_DropList_Rank/Label");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        this.ALCNLCILNOK = pUVar3;
        pGVar15 = this.AEIKNLPACNK;
        UtilityClass.SetActiveSafe(pGVar15, false);
        UtilityClass.SetActiveSafe(this.GAJDMMLPMCP, false);
        pTVar1 = this.JJMOAMBLDHO.Find("Btn_Exit");
        pUVar16 = pTVar1.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar16.onClick;
        EventDelegate.Set(GKMEFHBPPKM, this.ClickBack);
        uVar20 = 0;
        while (true)
        {
            if ((this.DDNLDGNMECP.Length) <= (uVar20))
            {
                break;
            }
            pUVar2 = this.DDNLDGNMECP;
            pUVar3 = pUVar2[uVar20];
            pTVar18 = TableManager.Instance;
            iStack_64 = (((uVar20) + (7)) % (7)) + (0x3d5);
            pSVar19 = UtilityClass.StrFormat("selectstage_{0:D4}", iStack_64);
            pSVar19 = pTVar18.GetDescription(pSVar19);
            pUVar3.text = pSVar19;
            uVar20 = (uVar20) + (1);
        }
        pTVar1 = this.JJMOAMBLDHO.Find("Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar18 = TableManager.Instance;
        pSVar19 = pTVar18.GetDescription("cronous_tower_txt_06");
        pUVar3.text = pSVar19;
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_top/Info_Rank/Info_Rank_Label_Title");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            pTVar18 = TableManager.Instance;
            pSVar19 = pTVar18.GetDescription("battleresult_0026");
            pUVar3.text = pSVar19;
            pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_top/Info_Rank/Info_Rank_Label_B");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            pTVar18 = TableManager.Instance;
            pSVar19 = pTVar18.GetDescription("battleresult_0048");
            pUVar3.text = pSVar19;
            if ((this.JJMOAMBLDHO) != (null))
            {
                pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_top/Info_Rank/Info_Rank_Label_A");
                pUVar3 = pTVar1.GetComponent<UILabel>();
                pTVar18 = TableManager.Instance;
                pSVar19 = pTVar18.GetDescription("battleresult_0049");
                pUVar3.text = pSVar19;
                if ((this.JJMOAMBLDHO) != (null))
                {
                    pTVar1 = this.JJMOAMBLDHO.Find("Group_Info_top/Info_Rank/Info_Rank_Label_S");
                    pUVar3 = pTVar1.GetComponent<UILabel>();
                    pTVar18 = TableManager.Instance;
                    if ((pTVar18) != (null))
                    {
                        pSVar19 = pTVar18.GetDescription("battleresult_0047");
                        if ((pUVar3) != (null))
                        {
                            pUVar3.text = pSVar19;
                            this.Set(0);
                            return;
                        }
                    }
                }
            }
        }
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickBack();
        return;
    }

    public UI_Dungeon_Week_RewardPopup()
    {
        List<DropListSlot> this_00;

        this_00 = new();
        this.LJEGEMGKJPL = this_00;
        return;
    }

    public void ClickBack()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Dungeon_Week_RewardPopup);
        return;
    }

    public void Set(int FMBLEFHFHMD)
    {
        int uVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        TableManager pTVar5;
        List<StageStr> pLVar6;
        ChapterStr[] pGVar8;
        List<RewardTableStr> this_01;
        object[] BHHJNHCDMPF;
        string pSVar10;
        UILabel pUVar13;
        List<EventDelegate> pLVar14;
        int uVar16;
        UILabel[][] pUVar17;
        UILabel[] pUVar18;
        int NBFKAKBLABM;
        UISprite[][] pUVar19;
        UISprite[] pUVar20;
        UISprite pUVar21;
        UIEventTrigger[][] pUVar22;
        UIEventTrigger[] pUVar23;
        ChapterStr pGVar25;
        int iVar26;

        this.FADBKAHLMGI = FMBLEFHFHMD;
        pUVar13 = this.ALCNLCILNOK;
        pTVar5 = TableManager.Instance;
        pLVar6 = pTVar5.GetStageList(0xc4);
        var auStack_188 = pLVar6[this.FADBKAHLMGI];
        pUVar13.text = auStack_188.mStage_NameStr;
        pLVar14 = this.NFILMAPLOJP.onClick;
        EventDelegate.Set(pLVar14, () =>
        {
            bool bVar1;
            int iVar2;
            int iVar3;
            int iVar4;
            Callback this_00;
            TableManager this_01;
            List<StageStr> this_02;
            UIGrid pUVar5;
            List<EventDelegate> GKMEFHBPPKM;
            UISprite this_04;
            GameObject pGVar6;
            StageStr GStack_250;
            StageStr GStack_158;

            bVar1 = this.AEIKNLPACNK.activeSelf;
            pGVar6 = this.AEIKNLPACNK;
            UtilityClass.SetActiveSafe(pGVar6, !(bVar1));
            pGVar6 = this.KMDJAIPJBHF.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, !(bVar1));
            GKMEFHBPPKM = this.KMDJAIPJBHF.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                GameObject pGVar1;

                pGVar1 = this.AEIKNLPACNK;
                UtilityClass.SetActiveSafe(pGVar1, false);
                pGVar1 = this.KMDJAIPJBHF.gameObject;
                UtilityClass.SetActiveSafe(pGVar1, false);
                return;
            });
            if (!(bVar1))
            {
                this_01 = TableManager.Instance;
                this_02 = this_01.GetStageList(0xc4);
                iVar4 = 0;
                while (true)
                {
                    iVar2 = this_02.Count;
                    if ((iVar2) <= (iVar4))
                    {
                        break;
                    }
                    GStack_158 = this_02[iVar4];
                    GStack_250 = GStack_158;
                    this.SetSlot(GStack_250, iVar4);
                    iVar4 = (iVar4) + (1);
                }
                iVar2 = this.LJEGEMGKJPL.Count;
                iVar3 = this_02.Count;
                if ((iVar3) < (iVar2))
                {
                    iVar4 = this_02.Count;
                    while (true)
                    {
                        iVar2 = this.LJEGEMGKJPL.Count;
                        if ((iVar2) <= (iVar4))
                        {
                            break;
                        }
                        var this_03 = this.LJEGEMGKJPL[iVar4];
                        pGVar6 = this_03.gameObject;
                        UtilityClass.SetActiveSafe(pGVar6, false);
                        iVar4 = (iVar4) + (1);
                    }
                }
                this_04 = this.KKNLALIODLO;
                iVar2 = this_02.Count;
                this_04.height = (int)(((iVar2) * (this.MKAFBIPKBEB.cellHeight)) + (10));
                pUVar5 = this.MKAFBIPKBEB;
                pUVar5.Reposition();
            }
            return;
        });
        pTVar5 = TableManager.Instance;
        pGVar8 = pTVar5.GetChapters(ChapterType.Week);
        uVar16 = 0;
        do
        {
            if ((pGVar8.Length) <= (uVar16))
            {
                return;
            }
            pTVar5 = TableManager.Instance;
            pGVar25 = pGVar8[uVar16];
            pLVar6 = pTVar5.GetStageList(pGVar25.mID);
            auStack_188 = pLVar6[this.FADBKAHLMGI];
            iVar4 = auStack_188.mAdditional_reward_3;
            iVar3 = auStack_188.mAdditional_reward_2;
            iVar2 = auStack_188.mAdditional_reward_1;
            var lVar15 = 4;
            do
            {
                var uVar27 = (lVar15) - (4);
                iVar26 = uVar27;
                
                if (iVar26 == 2)
                {
                    NBFKAKBLABM = iVar2;
                }
                else if (iVar26 == 1)
                {
                    NBFKAKBLABM = iVar3;
                }
                else if (iVar26 == 0)
                {
                    NBFKAKBLABM = iVar4;
                }
                else
                {
                    NBFKAKBLABM = 0;
                }
                pTVar5 = TableManager.Instance;
                this_01 = pTVar5.GetRewardTable(NBFKAKBLABM);
                var auStack_188_00 = this_01[0];
                var uStack_90 = auStack_188_00;
                var selectedIndex_j = iVar26;
                var selectedIndex_i = uVar16;
                var tooltipTitle = string.Empty;
                var tooltipDesc = string.Empty;
                if ((pGVar25.mID) == (0xc3))
                {
                    pUVar19 = this.BCLALINODKO;
                    pUVar20 = pUVar19[(lVar15) + (-(4))];
                    pUVar21 = pUVar20[uVar16];
                    BHHJNHCDMPF = Array.Empty<object>();
                    pSVar10 = UtilityClass.StrFormat_6("item_random", BHHJNHCDMPF);
                    pUVar21.spriteName = pSVar10;
                    pTVar5 = TableManager.Instance;
                    pSVar10 = pTVar5.GetDescription("dungeon_popup_txt_27");
                    tooltipTitle = pSVar10;
                    pTVar5 = TableManager.Instance;
                    var pOVar11 = pTVar5.GetDescription("dungeon_popup_txt_28");
                    tooltipDesc = pOVar11;
                }
                else
                {
                    if ((pGVar25.mID) == (0xc4))
                    {
                        pUVar19 = this.BCLALINODKO;
                        pUVar20 = pUVar19[(lVar15) + (-(4))];
                        pUVar21 = pUVar20[uVar16];
                        BHHJNHCDMPF = Array.Empty<object>();
                        pSVar10 = UtilityClass.StrFormat_6("item_random", BHHJNHCDMPF);
                        pUVar21.spriteName = pSVar10;
                        pTVar5 = TableManager.Instance;
                        pSVar10 = pTVar5.GetDescription("dungeon_popup_txt_27");
                        tooltipTitle = pSVar10;
                        pTVar5 = TableManager.Instance;
                        var pOVar11 = pTVar5.GetDescription("dungeon_popup_txt_28");
                        tooltipDesc = pOVar11;
                    }
                    else
                    {
                        pUVar19 = this.BCLALINODKO;
                        pUVar20 = pUVar19[(lVar15) + (-(4))];
                        pUVar21 = pUVar20[uVar16];
                        var uStack_18c = (int)auStack_188_00.mType;
                        pSVar10 = UtilityClass.StrFormat("item_{0}", uStack_18c);
                        pUVar21.spriteName = pSVar10;
                        pTVar5 = TableManager.Instance;
                        var auStack_188_01 = pTVar5.GetGoodsTable(uStack_90.mType);
                        tooltipTitle = auStack_188_01.mNameDesStr;
                        tooltipDesc = auStack_188_01.mDescriptionStr;
                    }
                }
                pUVar22 = this.FNMCEJAGEGL;
                pUVar23 = pUVar22[selectedIndex_j];
                uVar1 = selectedIndex_i;
                pLVar14 = pUVar23[uVar1].onPress;
                EventDelegate.Set(pLVar14, () =>
                {
                    bool bVar2;
                    UIManager pUVar3;
                    UI_Popup_Material_Tooltip this_00;
                    Transform[][] pTVar5;
                    Transform[] pTVar6;

                    pUVar3 = UIManager.Instance;
                    this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                    bVar2 = this_00 == null;
                    if (bVar2)
                    {
                        pUVar3 = UIManager.Instance;
                        this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                    }
                    pTVar5 = this.CMOMDPDGBGL;
                    pTVar6 = pTVar5[selectedIndex_j];
                    if ((pTVar6) != (null))
                    {
                        if ((this_00) != (null))
                        {
                            this_00.Set_1(pTVar6[selectedIndex_i], tooltipTitle, tooltipDesc);
                            return;
                        }
                    }
                });
                pUVar22 = this.FNMCEJAGEGL;
                pUVar23 = pUVar22[selectedIndex_j];
                uVar1 = selectedIndex_i;
                EventDelegate.Set(pUVar23[uVar1].onDragOver, () =>
                {
                    bool bVar2;
                    UIManager pUVar3;
                    UI_Popup_Material_Tooltip this_00;
                    Transform[][] pTVar5;
                    Transform[] pTVar6;

                    pUVar3 = UIManager.Instance;
                    this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                    bVar2 = this_00 == null;
                    if (bVar2)
                    {
                        pUVar3 = UIManager.Instance;
                        this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                    }
                    pTVar5 = this.CMOMDPDGBGL;
                    pTVar6 = pTVar5[selectedIndex_j];
                    if ((pTVar6) != (null))
                    {
                        if ((this_00) != (null))
                        {
                            this_00.Set_1(pTVar6[selectedIndex_i], tooltipTitle, tooltipDesc);
                            return;
                        }
                    }
                });
                pUVar22 = this.FNMCEJAGEGL;
                pUVar23 = pUVar22[selectedIndex_j];
                uVar1 = selectedIndex_i;
                pLVar14 = pUVar23[uVar1].onRelease;
                EventDelegate.Set(pLVar14, () =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                    return;
                });
                pUVar22 = this.FNMCEJAGEGL;
                pUVar23 = pUVar22[selectedIndex_j];
                uVar1 = selectedIndex_i;
                pLVar14 = pUVar23[uVar1].onDragOut;
                EventDelegate.Set(pLVar14, () =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                    return;
                });
                pUVar17 = this.GDCFBNFIOJP;
                pUVar18 = pUVar17[(lVar15) + (-(4))];
                pUVar13 = pUVar18[uVar16];
                pSVar10 = Inlined.FUN_024e61d4(uStack_90.mReward_value);
                pUVar13.text = pSVar10;
                lVar15 = (lVar15) + (1);
            } while ((lVar15) != (7));
            uVar16 = (uVar16) + (1);
        } while (true);
    }

    public void SetSlot(StageStr KGLIBNHAPHA, int FGNBLEPEEJI)
    {
        int iVar1;
        DropListSlot this_00;
        GameObject pGVar2;
        Transform pTVar3;
        string pSVar4;
        GameObject pUVar5;
        Vector3 value;
        int iStack_54;

        iVar1 = this.LJEGEMGKJPL.Count;
        if ((FGNBLEPEEJI) < (iVar1))
        {
            this_00 = this.LJEGEMGKJPL[FGNBLEPEEJI];
            pGVar2 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
        }
        else
        {
            pUVar5 = this.GAJDMMLPMCP;
            pUVar5 = Instantiate<GameObject>(pUVar5);
            this_00 = pUVar5.AddComponent<DropListSlot>();
            pGVar2 = this_00.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            iStack_54 = this.LJEGEMGKJPL.Count;
            pSVar4 = UtilityClass.StrFormat("item_{0}", iStack_54);
            this_00.name = pSVar4;
            pTVar3 = this_00.transform;
            pTVar3.parent = this.MGDABBANCJN;
            pTVar3 = this_00.transform;
            value = Vector3.one;
            pTVar3.localScale = value;
            this.LJEGEMGKJPL.Add(this_00);
        }
        iVar1 = this.FADBKAHLMGI;
        pSVar4 = KGLIBNHAPHA.mStage_NameStr;
        this_00.Set(FGNBLEPEEJI, iVar1, pSVar4, (int JPJMAICOPIE) =>
        {
            GameObject pGVar1;

            pGVar1 = this.AEIKNLPACNK;
            UtilityClass.SetActiveSafe(pGVar1, false);
            pGVar1 = this.KMDJAIPJBHF.gameObject;
            UtilityClass.SetActiveSafe(pGVar1, false);
            this.Set(JPJMAICOPIE);
            return;
        });
        return;
    }
}