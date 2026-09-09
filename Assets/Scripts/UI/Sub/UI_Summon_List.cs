using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Summon_List : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private GameObject JNBBENINIGL;
    private UIToggle[] HGEFLJGAPJC;
    private UI_UPGridReuse OKANNJAGFLH;
    private List<GameDefine.CharacterTableStr> GJIMFJJDMGE;

    public class Slot : MonoBehaviour
    {
        private UIButton AFLAPIBNIEB;
        private UISprite ADPGKHJFOIO;
        private GameObject[] BELCOHBOAAI;

        public void Awake()
        {
            Transform pTVar1;
            UIButton pUVar2;
            Transform pTVar3;
            UISprite pUVar4;
            string n;
            GameObject pGVar5;
            int uVar7;
            GameObject[] pGVar8;
            long lVar9;
            int uStack_54;

            pTVar1 = this.transform;
            pUVar2 = pTVar1.GetComponent<UIButton>();
            this.AFLAPIBNIEB = pUVar2;
            pTVar1 = pTVar1.Find("UI_Summon_List_Scroll View_UI_PortraitInfo");
            pTVar3 = pTVar1.Find("Portrait");
            if ((pTVar3) != (null))
            {
                pUVar4 = pTVar3.GetComponent<UISprite>();
                this.ADPGKHJFOIO = pUVar4;
                uVar7 = 0;
                while (true)
                {
                    if ((this.BELCOHBOAAI.Length) <= (uVar7))
                    {
                        return;
                    }
                    pGVar8 = this.BELCOHBOAAI;
                    uStack_54 = uVar7;
                    n = UtilityClass.StrFormat("GradeGroup/Grade{0}", uStack_54);
                    pTVar3 = pTVar1.Find(n);
                    pGVar5 = pTVar3.gameObject;
                    if ((pGVar8) == (null))
                    {
                        break;
                    }
                    lVar9 = uVar7;
                    uVar7 = (uVar7) + (1);
                    pGVar8[lVar9] = pGVar5;
                }
            }
        }

        public Slot()
        {
            GameObject[] pGVar1;
            pGVar1 = new GameObject[6];
            this.BELCOHBOAAI = pGVar1;
            return;
        }

        public void Set(CharacterTableStr FFEKAPCOBDE)
        {
            byte bVar1;
            int BNIBFABJFMI;
            TableManager this_02;
            GameObject[] pGVar3;
            GameObject BGPFPBHEKJL;
            uint uVar4;
            List<EventDelegate> GKMEFHBPPKM;
            UISprite AFGHGGHIJIN;
            CharRscTableStr GStack_190;

            var auStack_108 = FFEKAPCOBDE;
            GKMEFHBPPKM = this.AFLAPIBNIEB.onClick;
            // auStack_108
            var tb = auStack_108;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                int EEMBMICGNJJ;
                UIManager this_00;
                UI_Popup_PlayerInfo this_01;
                CharacterObj GStack_1b8;

                this_00 = UIManager.Instance;
                this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Popup_PlayerInfo) as UI_Popup_PlayerInfo;
                EEMBMICGNJJ = tb.mID;
                GStack_1b8 = new();
                this_01.Init(EEMBMICGNJJ, 1, true, GStack_1b8);
                return;
            });
            this_02 = TableManager.Instance;
            BNIBFABJFMI = Inlined.FUN_01a25718(auStack_108);
            GStack_190 = this_02.GetCharResourceTable(BNIBFABJFMI);
            AFGHGGHIJIN = this.ADPGKHJFOIO;
            UIUtilityClass.SetSprite(GStack_190.mPortraitSprite, AFGHGGHIJIN);
            uVar4 = 0;
            while (true)
            {
                if ((this.BELCOHBOAAI.Length) <= (uVar4))
                {
                    return;
                }
                pGVar3 = this.BELCOHBOAAI;
                if ((pGVar3.Length) <= (uVar4))
                {
                    break;
                }
                BGPFPBHEKJL = pGVar3[uVar4];
                bVar1 = tb.mBorn_grade;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, (uVar4) < (bVar1));
                uVar4 = (uVar4) + (1);
            }
        }
    }

    public void Init(int IMEAMOALBLN)
    {
        int GCPIDCNDDJD;
        bool bVar1;
        int NFCBLLCLGHM;
        UI_UPGridReuse this_00;
        GameObject BGPFPBHEKJL;
        UIToggle[] pUVar3;

        GCPIDCNDDJD = (IMEAMOALBLN) - (3000);
        this.MakeData(GCPIDCNDDJD);
        BGPFPBHEKJL = this.JNBBENINIGL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        pUVar3 = this.HGEFLJGAPJC;
        bVar1 = pUVar3[GCPIDCNDDJD].value;
        if (bVar1)
        {
            return;
        }
        pUVar3 = this.HGEFLJGAPJC;
        pUVar3[GCPIDCNDDJD].Start();
        pUVar3 = this.HGEFLJGAPJC;
        pUVar3[GCPIDCNDDJD].Set(true, false);
        this_00 = this.OKANNJAGFLH;
        NFCBLLCLGHM = this.GJIMFJJDMGE.Count;
        this_00.UpdateSlotDatas(NFCBLLCLGHM);
        this.OKANNJAGFLH.SetPosition(0, false);
        return;
    }

    public override void Awake()
    {
        Transform pTVar1;
        GameObject pGVar2;
        UILabel pUVar3;
        TableManager pTVar4;
        string pSVar5;
        UIButton pUVar6;
        UIToggle pUVar8;
        List<EventDelegate> pLVar11;
        int uVar12;
        UIToggle[] pUVar13;
        int iStack_64;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("UI_Summon_List_Background");
        this.JJMOAMBLDHO = pTVar1;
        pGVar2 = this.gameObject;
        this.JNBBENINIGL = pGVar2;
        pTVar1 = this.JJMOAMBLDHO.Find("UI_Summon_List_Title/UI_Summon_List_Label_Title");
        pUVar3 = pTVar1.GetComponent<UILabel>();
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("summon_0133");
        pUVar3.text = pSVar5;
        if ((this.JJMOAMBLDHO) != (null))
        {
            pTVar1 = this.JJMOAMBLDHO.Find("UI_Summon_List_Label_List");
            pUVar3 = pTVar1.GetComponent<UILabel>();
            pTVar4 = TableManager.Instance;
            pSVar5 = pTVar4.GetDescription("dungeon_popup_txt_25");
            pUVar3.text = pSVar5;
            pTVar1 = this.JJMOAMBLDHO.Find("Btn_Exit");
            pUVar6 = pTVar1.GetComponent<UIButton>();
            pLVar11 = pUVar6.onClick;
            EventDelegate.Set(pLVar11, this.Close);
            uVar12 = 0;
            while (true)
            {
                if ((this.HGEFLJGAPJC.Length) <= (uVar12))
                {
                    pTVar1 = this.JJMOAMBLDHO.Find("UI_Summon_List_Scroll View/UI_Summon_List_Scroll View_Grid");
                    if ((pTVar1) != (null))
                    {
                        var pUVar6_1 = pTVar1.GetComponent<UI_UPGridReuse>();
                        this.OKANNJAGFLH = pUVar6_1;
                        if ((pUVar6) != (null))
                        {
                            pUVar6_1.InitSlots<Slot>(this.InitSlots);
                            pGVar2 = this.JNBBENINIGL;
                            UtilityClass.SetActiveSafe(pGVar2, false);
                            return;
                        }
                    }
                }
                pUVar13 = this.HGEFLJGAPJC;
                pTVar1 = this.JJMOAMBLDHO;
                iStack_64 = (uVar12) + (1);
                pSVar5 = UtilityClass.StrFormat("UI_Summon_List_Menu_Tab/UI_Summon_List_Btn_Tab{0}", iStack_64);
                pTVar1 = pTVar1.Find(pSVar5);
                pUVar8 = pTVar1.GetComponent<UIToggle>();
                pUVar13[uVar12] = pUVar8;
                pUVar13 = this.HGEFLJGAPJC;
                if ((pUVar13) == (null))
                {
                    break;
                }
                pLVar11 = pUVar13[uVar12].onChange;
                // uVar12
                var i = uVar12;
                EventDelegate.Set(pLVar11, () => this.ToggleMenu(i));
                uVar12 = (uVar12) + (1);
            }
        }
    }


    public UI_Summon_List()
    {
        UIToggle[] pUVar1;
        List<CharacterTableStr> this_00;

        pUVar1 = new UIToggle[5];
        this.HGEFLJGAPJC = pUVar1;
        this_00 = new();
        this.GJIMFJJDMGE = this_00;
        return;
    }

    public void Close()
    {
        UIManager this_00;

        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Summon_List);
        return;
    }

    public void InitSlots(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        Slot this_00;
        CharacterTableStr GStack_1b0;
        CharacterTableStr GStack_f8;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        GStack_f8 = this.GJIMFJJDMGE[FGNBLEPEEJI];
        GStack_1b0 = GStack_f8;
        this_00.Set(GStack_1b0);
        return;
    }

    public void MakeData(int GCPIDCNDDJD)
    {
        bool bVar1;
        int iVar2;
        TableManager pTVar3;
        Dictionary<int, SummonInfoStr> this_00;
        List<RewardTableStr> this_01;
        int uVar4;
        int index;
        List<CharacterTableStr> pLVar5;

        this.GJIMFJJDMGE.Clear();
        pTVar3 = TableManager.Instance;
        this_00 = pTVar3.GetSummonTableInfo();
        var auStack_118 = this_00[(GCPIDCNDDJD) + (3000)];
        uVar4 = 0;
        do
        {
            iVar2 = auStack_118.mRewardProductList.Count;
            if ((iVar2) <= (uVar4))
            {
                return;
            }
            pTVar3 = TableManager.Instance;
            iVar2 = auStack_118.mRewardProductList.Count;
            iVar2 = auStack_118.mRewardProductList[(iVar2) + (~(uVar4))];
            this_01 = pTVar3.GetRewardTable(iVar2);
            index = 0;
            while (true)
            {
                iVar2 = this_01.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pTVar3 = TableManager.Instance;
                var aGStack_1d0 = this_01[index];
                var auStack_118_1 = pTVar3.GetCharacterTable(aGStack_1d0.mRewardID);
                pLVar5 = this.GJIMFJJDMGE;
                // auStack_118_1
                var charTb = auStack_118_1;
                bVar1 = pLVar5.Exists((LGMPNDOONNL) =>
                {
                    if ((LGMPNDOONNL.mCharacterGroupUID) == (charTb.mCharacterGroupUID))
                    {
                        return (LGMPNDOONNL.mGrade) == (charTb.mGrade);
                    }
                    return false;
                });
                if (!(bVar1))
                {
                    pLVar5 = this.GJIMFJJDMGE;
                    pLVar5.Add(auStack_118_1);
                }
                index = (index) + (1);
            }
            uVar4 = (uVar4) + (1);
        } while (true);
    }

    public void ToggleMenu(int GCPIDCNDDJD)
    {
        bool bVar1;
        int NFCBLLCLGHM;
        UI_UPGridReuse this_00;
        UIToggle[] pUVar3;

        pUVar3 = this.HGEFLJGAPJC;
        bVar1 = pUVar3[GCPIDCNDDJD].value;
        if (!(bVar1))
        {
            return;
        }
        this.MakeData(GCPIDCNDDJD);
        this_00 = this.OKANNJAGFLH;
        NFCBLLCLGHM = this.GJIMFJJDMGE.Count;
        this_00.UpdateSlotDatas(NFCBLLCLGHM);
        this.OKANNJAGFLH.SetPosition(0, false);
        return;
    }
}