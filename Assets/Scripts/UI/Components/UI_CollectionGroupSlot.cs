using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_CollectionGroupSlot : MonoBehaviour
{
    private Transform JJMOAMBLDHO;
    private UIGrid DFNLCNAPPKK;
    private Transform CHHMOAPFPIA;
    private UILabel GLOFABOOAOL;
    private GameObject NFFCNMCBAKC;
    private GameObject[] PMOLNNEONDE;
    private GameObject DPDEKHCNFGN;
    private UISprite[] OIFEHGJDJHF;
    private UISprite KHMNBGHIMDF;
    private GameObject LNOGGIFDBNK;
    private List<CharPortrait> GJIMFJJDMGE;
    private Dictionary<GameDefine.ECHAR_ATTACK_RANGE_TYPE, List<GameDefine.CharacterTableStr>> OCCEDKJKDOM;

    private class CharPortrait : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private UISprite HEMFNBDPEHC;
        private GameObject[] PMOLNNEONDE;
        private UISprite[] MLHCNPEOELE;
        private UISprite BIFBPKFIGOL;
        private GameObject[] JIAHFOFFIBG;
        private UIButton BLPLCMNDAPE;
        private GameObject LPMAADBCPKP;
        private GameDefine.CharacterTableStr NGGAIBLPEGG;
        private GameObject CLGEOICJKAM;
        private GameObject BOJEDACNLGE;
        private List<GameObject> MIBHFJJJMOP;

        public void Awake()
        {
            bool bVar1;
            UISprite pUVar2;
            GameObject[] pGVar3;
            GameObject pGVar4;
            UIButton pUVar7;
            GameObject pDVar8;
            string pSVar10;
            Transform pTVar11;
            List<EventDelegate> GKMEFHBPPKM;
            List<GameObject> pLVar12;
            UISprite[] pUVar13;
            int iVar14;
            int uVar15;
            int iStack_6c;
            int uStack_68;
            int uStack_64;

            pTVar11 = this.JJMOAMBLDHO;
            bVar1 = pTVar11 != null;
            if (!(bVar1))
            {
                pTVar11 = this.transform;
                this.JJMOAMBLDHO = pTVar11;
                pTVar11 = pTVar11.Find("Portrait_Finish");
                pUVar2 = pTVar11.GetComponent<UISprite>();
                this.HEMFNBDPEHC = pUVar2;
                uVar15 = 0;
                while (true)
                {
                    if ((this.PMOLNNEONDE.Length) <= (uVar15))
                    {
                        break;
                    }
                    pGVar3 = this.PMOLNNEONDE;
                    pTVar11 = this.JJMOAMBLDHO;
                    uStack_64 = uVar15;
                    pSVar10 = UtilityClass.StrFormat("GradeGroup_Birth/Grade{0}", uStack_64);
                    pTVar11 = pTVar11.Find(pSVar10);
                    pGVar4 = pTVar11.gameObject;
                    pGVar3[uVar15] = pGVar4;
                    pUVar13 = this.MLHCNPEOELE;
                    pTVar11 = this.JJMOAMBLDHO;
                    uStack_68 = uVar15;
                    pSVar10 = UtilityClass.StrFormat("GradeGroup_Awaken/Grade{0}", uStack_68);
                    pTVar11 = pTVar11.Find(pSVar10);
                    pUVar2 = pTVar11.GetComponent<UISprite>();
                    pUVar13[uVar15] = pUVar2;
                    uVar15 = (uVar15) + (1);
                }
                pTVar11 = this.JJMOAMBLDHO.Find("Portrait_Bg/Cha");
                pUVar2 = pTVar11.GetComponent<UISprite>();
                this.BIFBPKFIGOL = pUVar2;
                pGVar3 = new GameObject[5];
                pTVar11 = this.JJMOAMBLDHO.Find("Portrait_Bg/Group/Mark-1/Dimed");
                pGVar4 = pTVar11.gameObject;
                pGVar3[0] = pGVar4;
                pTVar11 = this.JJMOAMBLDHO.Find("Portrait_Bg/Group/Mark-2/Dimed");
                pGVar4 = pTVar11.gameObject;
                pGVar3[1] = pGVar4;
                pTVar11 = this.JJMOAMBLDHO.Find("Portrait_Bg/Group/Mark-3/Dimed");
                pGVar4 = pTVar11.gameObject;
                pGVar3[2] = pGVar4;
                pTVar11 = this.JJMOAMBLDHO.Find("Portrait_Bg/Group/Mark-4/Dimed");
                pGVar4 = pTVar11.gameObject;
                pGVar3[3] = pGVar4;
                pTVar11 = this.JJMOAMBLDHO.Find("Portrait_Bg/Group/Mark-5/Dimed");
                pGVar4 = pTVar11.gameObject;
                pGVar3[4] = pGVar4;
                this.JIAHFOFFIBG = pGVar3;
                pUVar7 = this.JJMOAMBLDHO.GetComponent<UIButton>();
                this.BLPLCMNDAPE = pUVar7;
                GKMEFHBPPKM = pUVar7.onClick;
                EventDelegate.Set(GKMEFHBPPKM, this.ButtonAction);
                pTVar11 = this.JJMOAMBLDHO.Find("Dim");
                pGVar4 = pTVar11.gameObject;
                pLVar12 = this.MIBHFJJJMOP;
                this.LPMAADBCPKP = pGVar4;
                pTVar11 = this.HEMFNBDPEHC.transform;
                pTVar11 = pTVar11.Find("Icon_Defult");
                pDVar8 = pTVar11.gameObject;
                pLVar12.Add(pDVar8);
                iVar14 = 1;
                do
                {
                    pLVar12 = this.MIBHFJJJMOP;
                    pTVar11 = this.HEMFNBDPEHC.transform;
                    iStack_6c = iVar14;
                    pSVar10 = UtilityClass.StrFormat("Icon0{0}", iStack_6c);
                    pTVar11 = pTVar11.Find(pSVar10);
                    pDVar8 = pTVar11.gameObject;
                    pLVar12.Add(pDVar8);
                    iVar14 = (iVar14) + (1);
                } while ((iVar14) != (6));
                pTVar11 = this.JJMOAMBLDHO.Find("New");
                bVar1 = pTVar11 != null;
                if (bVar1)
                {
                    pTVar11 = this.JJMOAMBLDHO.Find("New");
                    pGVar4 = pTVar11.gameObject;
                    this.CLGEOICJKAM = pGVar4;
                }
                pTVar11 = this.transform;
                pTVar11 = pTVar11.Find("Frame_Legend");
                pGVar4 = pTVar11.gameObject;
                this.BOJEDACNLGE = pGVar4;
                UtilityClass.SetActiveSafe(pGVar4, false);
            }
            return;
        }

        public CharPortrait()
        {
            GameObject[] pGVar1;
            UISprite[] pUVar2;
            List<GameObject> this_00;

            pGVar1 = new GameObject[6];
            this.PMOLNNEONDE = pGVar1;
            pUVar2 = new UISprite[6];
            this.MLHCNPEOELE = pUVar2;
            this_00 = new();
            this.MIBHFJJJMOP = this_00;
            return;
        }

        public void ButtonAction()
        {
            UIManager this_00;
            UI_Collection_Info_Popup this_01;
            CharacterTableStr GStack_1a0;

            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup) as UI_Collection_Info_Popup;
            var auStack_e8 = this.NGGAIBLPEGG;
            GStack_1a0 = auStack_e8;
            this_01.Set(GStack_1a0);
            return;
        }

        public void SetData(List<CharacterTableStr> GKMEFHBPPKM)
        {
            ELEGEND_CHAR_TYPE OMFLOJFMKNO;
            bool bVar4;
            int iVar5;
            UserInfo pUVar6;
            CharacterObj[] pGVar7;
            List<int> pLVar8;
            Dictionary<int, List<int>> pDVar10;
            GameObject this_00;
            GameObject pGVar11;
            string LNENGBAHBKI;
            TableManager pTVar13;
            UIManager this_01;
            UI_Collection x;
            List<CharacterTableStr> pLVar14;
            UILabel this_03;
            Transform pTVar15;
            GameObject[] pGVar16;
            UISprite[] pUVar17;
            UISprite pUVar18;
            int uVar20;

            pTVar15 = this.JJMOAMBLDHO;
            bVar4 = pTVar15 == null;
            if (bVar4)
            {
                this.Awake();
            }
            var auStack_1d0 = GKMEFHBPPKM[0];
            var iStack_1d8 = auStack_1d0.mLegendType;
            var uStack_80 = auStack_1d0;
            pUVar6 = UserInfo.Instance;
            pGVar7 = pUVar6.GetCharObjs();
            var iVar19 = 0;
            while (true)
            {
                iVar5 = GKMEFHBPPKM.Count;
                if ((iVar5) <= (iVar19))
                {
                    break;
                }
                uVar20 = 0;
                var lVar9 = 0;
                do
                {
                    if ((pGVar7.Length) <= (uVar20))
                    {
                        goto LAB_01c91f7c;
                    }
                    auStack_1d0 = GKMEFHBPPKM[iVar19];
                    lVar9 = uVar20;
                    uVar20 = (uVar20) + (1);
                } while ((auStack_1d0.mID) != (pGVar7[lVar9].mID));
                auStack_1d0 = GKMEFHBPPKM[iVar19];
                uStack_80 = auStack_1d0;
            LAB_01c91f7c:
                iVar19 = (iVar19) + (1);
            }
            this.NGGAIBLPEGG = uStack_80;
            pUVar6 = UserInfo.Instance;
            pLVar8 = pUVar6.GetCollectionIdList();
            iVar5 = GKMEFHBPPKM.Count;
            var lVar9_00 = new bool[iVar5];
            uVar20 = 0;
            var iStack_1d4 = 0;
            while (true)
            {
                iVar5 = GKMEFHBPPKM.Count;
                if ((iVar5) <= (uVar20))
                {
                    break;
                }
                auStack_1d0 = GKMEFHBPPKM[uVar20];
                bVar4 = pLVar8.Contains(auStack_1d0.mID);
                lVar9_00[uVar20] = bVar4;
                pGVar16 = this.JIAHFOFFIBG;
                if (bVar4)
                {
                    iStack_1d4 = (iStack_1d4) + (1);
                }
                pGVar11 = pGVar16[uVar20];
                var cVar1 = lVar9_00[uVar20];
                UtilityClass.SetActiveSafe(pGVar11, (cVar1) == false);
                uVar20 = (uVar20) + (1);
            }
            pUVar6 = UserInfo.Instance;
            pDVar10 = pUVar6.GetCharGroupIDDirectionList();
            bVar4 = pDVar10.ContainsKey(this.NGGAIBLPEGG.mCharacterGroupUID);
            if (bVar4)
            {
                iVar19 = 1;
                while (true)
                {
                    iVar5 = this.MIBHFJJJMOP.Count;
                    if ((iVar5) <= (iVar19))
                    {
                        break;
                    }
                    pUVar6 = UserInfo.Instance;
                    pDVar10 = pUVar6.GetCharGroupIDDirectionList();
                    pLVar8 = pDVar10[this.NGGAIBLPEGG.mCharacterGroupUID];
                    iVar5 = pLVar8.Count;
                    this_00 = this.MIBHFJJJMOP[iVar19];
                    this_00.SetActive((iVar19) == (iVar5));
                    iVar19 = (iVar19) + (1);
                }
            }
            this.HEMFNBDPEHC.enabled = (iStack_1d4) == lVar9_00.Length;
            pGVar11 = this.HEMFNBDPEHC.gameObject;
            pGVar11.SetActive((0) < (iStack_1d4));
            pGVar11 = this.LPMAADBCPKP;
            UtilityClass.SetActiveSafe(pGVar11, (iStack_1d4) == (0));
            uVar20 = 0;
            while (true)
            {
                if ((this.PMOLNNEONDE.Length) <= (uVar20))
                {
                    break;
                }
                pGVar16 = this.PMOLNNEONDE;
                pGVar11 = pGVar16[uVar20];
                if ((this.NGGAIBLPEGG.mIsAwaken) == (false))
                {
                    bVar4 = (uVar20) < (this.NGGAIBLPEGG.mGrade);
                }
                else
                {
                    bVar4 = false;
                }
                UtilityClass.SetActiveSafe(pGVar11, bVar4);
                pUVar17 = this.MLHCNPEOELE;
                pGVar11 = pUVar17[uVar20].gameObject;
                UtilityClass.SetActiveSafe(pGVar11, this.NGGAIBLPEGG.mIsAwaken);
                if ((this.NGGAIBLPEGG.mIsAwaken) != (false))
                {
                    pUVar17 = this.MLHCNPEOELE;
                    pUVar18 = pUVar17[uVar20];
                    OMFLOJFMKNO = this.NGGAIBLPEGG.mLegendType;
                    bVar4 = this.NGGAIBLPEGG.mIsAwaken;
                    LNENGBAHBKI = UIUtilityClass.GetSpriteName_CollectionGrade(OMFLOJFMKNO, (bVar4) != (false));
                    pUVar18.spriteName = LNENGBAHBKI;
                }
                uVar20 = (uVar20) + (1);
            }
            pTVar13 = TableManager.Instance;
            iVar5 = Inlined.FUN_01a25718(this.NGGAIBLPEGG);
            var auStack_1d0_00 = pTVar13.GetCharResourceTable(iVar5);
            pUVar18 = this.BIFBPKFIGOL;
            UIUtilityClass.SetSprite(auStack_1d0_00.mPortraitSprite, pUVar18);
            this_01 = UIManager.Instance;
            x = this_01.GetCurrentMainUI() as UI_Collection;
            bVar4 = x != null;
            if ((bVar4) && ((this.NGGAIBLPEGG.mCharacterGroupUID) == (0xab)))
            {
                var x_00 = x.mGoValkyrie;
                bVar4 = x_00 == null;
                if (bVar4)
                {
                    pGVar11 = this.gameObject;
                    x.mGoValkyrie = pGVar11;
                }
            }
            pTVar13 = TableManager.Instance;
            bVar4 = pTVar13.IsBlockedFunctionControl("Enable_Collection_Improve");
            if (bVar4)
            {
                pGVar11 = this.CLGEOICJKAM;
                var uVar3 = this.NGGAIBLPEGG.mCollection;
                UtilityClass.SetActiveSafe(pGVar11, (uVar3) == (2));
            }
            pTVar13 = TableManager.Instance;
            pLVar14 = pTVar13.GetCharacterTableListByGroupId(this.NGGAIBLPEGG.mCharacterGroupUID);
            pLVar14 = pLVar14.FindAll((CharacterTableStr LGMPNDOONNL) =>
            {
                if ((LGMPNDOONNL.mCharacterGroupUID) == (this.NGGAIBLPEGG.mCharacterGroupUID))
                {
                    return (LGMPNDOONNL.mLegendType) == ELEGEND_CHAR_TYPE.NORMAL;
                }
                return false;
            });
            iVar5 = pLVar14.Count;
            pGVar11 = this.BOJEDACNLGE;
            UtilityClass.SetActiveSafe(pGVar11, ((0) < (iVar5)) || ((iStack_1d8) != (0)));
            pTVar13 = TableManager.Instance;
            bVar4 = pTVar13.IsBlockedFunctionControl("135_1_1");
            if (!(bVar4))
            {
                pTVar15 = this.JJMOAMBLDHO.Find("Label_Name");
                bVar4 = pTVar15 != null;
                if (bVar4)
                {
                    this_03 = pTVar15.GetComponent<UILabel>();
                    bVar4 = this_03 != null;
                    if (bVar4)
                    {
                        this_03.text = this.NGGAIBLPEGG.mCharNameStr;
                        pGVar11 = this_03.gameObject;
                        pGVar11.SetActive(true);
                    }
                }
            }
            return;
        }
    }

    public void Awake()
    {
        bool bVar1;
        UIGrid this_00;
        UILabel pUVar2;
        GameObject pGVar3;
        GameObject[] pGVar4;
        UISprite[] pUVar7;
        UISprite pUVar8;
        Transform pTVar9;

        pTVar9 = this.JJMOAMBLDHO;
        bVar1 = pTVar9 != null;
        if (!(bVar1))
        {
            pTVar9 = this.transform;
            this.JJMOAMBLDHO = pTVar9;
            pTVar9 = pTVar9.Find("List");
            this_00 = pTVar9.GetComponent<UIGrid>();
            this.DFNLCNAPPKK = this_00;
            pTVar9 = this_00.transform;
            this.CHHMOAPFPIA = pTVar9;
            pTVar9 = this.JJMOAMBLDHO.Find("Group_Collect/Label_Collect_Num");
            pUVar2 = pTVar9.GetComponent<UILabel>();
            this.GLOFABOOAOL = pUVar2;
            pTVar9 = this.JJMOAMBLDHO.Find("GradeGroup_Birth");
            pGVar3 = pTVar9.gameObject;
            this.NFFCNMCBAKC = pGVar3;
            pGVar4 = new GameObject[6];
            pTVar9 = this.JJMOAMBLDHO.Find("GradeGroup_Birth/Grade0");
            pGVar3 = pTVar9.gameObject;
            pGVar4[0] = pGVar3;
            pTVar9 = this.JJMOAMBLDHO.Find("GradeGroup_Birth/Grade1");
            pGVar3 = pTVar9.gameObject;
            pGVar4[1] = pGVar3;
            pTVar9 = this.JJMOAMBLDHO.Find("GradeGroup_Birth/Grade2");
            pGVar3 = pTVar9.gameObject;
            pGVar4[2] = pGVar3;
            pTVar9 = this.JJMOAMBLDHO.Find("GradeGroup_Birth/Grade3");
            pGVar3 = pTVar9.gameObject;
            pGVar4[3] = pGVar3;
            pTVar9 = this.JJMOAMBLDHO.Find("GradeGroup_Birth/Grade4");
            pGVar3 = pTVar9.gameObject;
            pGVar4[4] = pGVar3;
            pTVar9 = this.JJMOAMBLDHO.Find("GradeGroup_Birth/Grade5");
            pGVar3 = pTVar9.gameObject;
            pGVar4[5] = pGVar3;
            this.PMOLNNEONDE = pGVar4;
            pTVar9 = this.JJMOAMBLDHO.Find("GradeGroup_Awaken");
            pGVar3 = pTVar9.gameObject;
            this.DPDEKHCNFGN = pGVar3;
            pUVar7 = new UISprite[6];
            pTVar9 = this.JJMOAMBLDHO.Find("GradeGroup_Awaken/Grade0");
            pUVar8 = pTVar9.GetComponent<UISprite>();
            pUVar7[0] = pUVar8;
            pTVar9 = this.JJMOAMBLDHO.Find("GradeGroup_Awaken/Grade1");
            pUVar8 = pTVar9.GetComponent<UISprite>();
            pUVar7[1] = pUVar8;
            pTVar9 = this.JJMOAMBLDHO.Find("GradeGroup_Awaken/Grade2");
            pUVar8 = pTVar9.GetComponent<UISprite>();
            pUVar7[2] = pUVar8;
            pTVar9 = this.JJMOAMBLDHO.Find("GradeGroup_Awaken/Grade3");
            pUVar8 = pTVar9.GetComponent<UISprite>();
            pUVar7[3] = pUVar8;
            pTVar9 = this.JJMOAMBLDHO.Find("GradeGroup_Awaken/Grade4");
            pUVar8 = pTVar9.GetComponent<UISprite>();
            pUVar7[4] = pUVar8;
            pTVar9 = this.JJMOAMBLDHO.Find("GradeGroup_Awaken/Grade5");
            pUVar8 = pTVar9.GetComponent<UISprite>();
            pUVar7[5] = pUVar8;
            this.OIFEHGJDJHF = pUVar7;
            pTVar9 = this.JJMOAMBLDHO.Find("List/Char");
            pGVar3 = pTVar9.gameObject;
            this.LNOGGIFDBNK = pGVar3;
            UtilityClass.SetActiveSafe(pGVar3, false);
            pTVar9 = this.JJMOAMBLDHO.Find("List_bg_Bottom_Light");
            pUVar8 = pTVar9.GetComponent<UISprite>();
            this.KHMNBGHIMDF = pUVar8;
        }
        return;
    }

    public UI_CollectionGroupSlot()
    {
        List<CharPortrait> this_00;
        Dictionary<ECHAR_ATTACK_RANGE_TYPE, List<CharacterTableStr>> this_01;

        this_00 = new();
        this.GJIMFJJDMGE = this_00;
        this_01 = new();
        this.OCCEDKJKDOM = this_01;
        return;
    }

    public void SetData(int IHPAGGKEFLD, bool KFKHBGHGGEE, Dictionary<ECHAR_ATTACK_RANGE_TYPE, List<CharacterTableStr>> LKOBEGMOCCD, int FODBNBLMMHD, int MDDMCPIDMPB)
    {
        int iVar1;
        int iVar2;
        ELEGEND_CHAR_TYPE OMFLOJFMKNO;
        bool bVar3;
        int iVar4;
        int iVar5;
        List<CharacterTableStr> pLVar6;
        TableManager this_00;
        string pSVar7;
        CharPortrait this_01;
        GameObject pGVar9;
        List<CharacterTableStr> this_02;
        int iVar12;
        int uVar13;
        UIGrid pUVar14;
        GameObject[] pGVar15;
        UISprite[] pUVar16;
        UISprite this_03;
        Transform pTVar18;
        UILabel this_04;
        float fVar20;
        Vector3 VVar21;
        Vector3 VVar22;
        CharacterTableStr GStack_1e0;
        ELEGEND_CHAR_TYPE GStack_10c;

        pTVar18 = this.JJMOAMBLDHO;
        bVar3 = pTVar18 == null;
        if (bVar3)
        {
            this.Awake();
        }
        this.OCCEDKJKDOM = LKOBEGMOCCD;
        pLVar6 = LKOBEGMOCCD[ECHAR_ATTACK_RANGE_TYPE.ROOK];
        iVar4 = pLVar6.Count;
        uVar13 = 1;
        var BVar17 = ECHAR_ATTACK_RANGE_TYPE.ROOK;
        do
        {
            pLVar6 = this.OCCEDKJKDOM[BVar17];
            pLVar6.Sort((CharacterTableStr LEMPMCEDILC, CharacterTableStr NJMBLOOJCCK) =>
            {
                int iVar1;
                int iVar2;
                bool uVar3;

                uVar3 = Inlined.FUN_024e61bc(LEMPMCEDILC.mID, NJMBLOOJCCK.mID);
                if (!uVar3)
                {
                    if ((LEMPMCEDILC.mCharacterGroupUID) == (0xab))
                    {
                        return -(1);
                    }
                    if ((NJMBLOOJCCK.mCharacterGroupUID) == (0xab))
                    {
                        return 0;
                    }
                }
                uVar3 = Inlined.FUN_01241938(LEMPMCEDILC.mBorn_grade, NJMBLOOJCCK.mBorn_grade);
                if (!uVar3)
                {
                    iVar2 = Inlined.FUN_012418a4(LEMPMCEDILC.mBorn_grade, NJMBLOOJCCK.mBorn_grade);
                    return -(iVar2);
                }
                iVar1 = string.Compare(LEMPMCEDILC.mCharNameStr, NJMBLOOJCCK.mCharNameStr, true);
                return iVar1;
            });
            BVar17 = (BVar17) + (1);
            uVar13 = (int)BVar17;
        } while ((uVar13) != (6));
        this_04 = this.GLOFABOOAOL;
        this_00 = TableManager.Instance;
        pSVar7 = this_00.GetDescription("collection_txt_0002");
        pSVar7 = UtilityClass.StrFormat_2("{0} {1} / {2}", pSVar7, FODBNBLMMHD, (iVar4) * (5));
        this_04.text = pSVar7;
        UtilityClass.SetActiveSafe(this.NFFCNMCBAKC, !(KFKHBGHGGEE));
        UtilityClass.SetActiveSafe(this.DPDEKHCNFGN, KFKHBGHGGEE);
        uVar13 = 0;
        while (true)
        {
            if ((this.PMOLNNEONDE.Length) <= (uVar13))
            {
                iVar12 = 0;
                while (true)
                {
                    iVar5 = this.GJIMFJJDMGE.Count;
                    if ((iVar5) <= (iVar12))
                    {
                        break;
                    }
                    this_01 = this.GJIMFJJDMGE[iVar12];
                    pGVar9 = this_01.gameObject;
                    UtilityClass.SetActiveSafe(pGVar9, false);
                    iVar12 = (iVar12) + (1);
                }
                if ((0) < (iVar4))
                {
                    iVar12 = 0;
                    do
                    {
                        pLVar6 = new();
                        uVar13 = 1;
                        BVar17 = ECHAR_ATTACK_RANGE_TYPE.ROOK;
                        do
                        {
                            this_02 = this.OCCEDKJKDOM[BVar17];
                            GStack_1e0 = this_02[iVar12];
                            var auStack_128_00 = GStack_1e0;
                            pLVar6.Add(auStack_128_00);
                            BVar17 = (BVar17) + (1);
                            uVar13 = (int)BVar17;
                        } while ((uVar13) != (6));
                        this.AddChar(iVar12, pLVar6);
                        iVar12 = (iVar12) + (1);
                    } while ((iVar12) != (iVar4));
                }
                pUVar14 = this.DFNLCNAPPKK;
                iVar12 = Mathf.FloorToInt((MDDMCPIDMPB) / (pUVar14.cellWidth));
                pUVar14.maxPerLine = iVar12;
                this.DFNLCNAPPKK.repositionNow = true;
                pUVar14 = this.DFNLCNAPPKK;
                pUVar14.Reposition();
                pTVar18 = this.CHHMOAPFPIA;
                fVar20 = this.DFNLCNAPPKK.cellWidth;
                VVar21 = pTVar18.localPosition;
                VVar22 = this.CHHMOAPFPIA.localPosition;
                var auStack_128 = new Vector3((fVar20) * (((iVar12) + (-(1))) * (-(0.5f))), VVar21.y, VVar22.z);
                VVar21 = auStack_128;
                pTVar18.localPosition = VVar21;
                pUVar14 = this.DFNLCNAPPKK;
                iVar12 = pUVar14.maxPerLine;
                iVar1 = 0;
                if ((pUVar14.maxPerLine) != (0))
                {
                    iVar1 = (iVar4) / (pUVar14.maxPerLine);
                }
                iVar2 = 0;
                if ((iVar12) != (0))
                {
                    iVar2 = (iVar4) / (iVar12);
                }
                var tmp = ((iVar4) != ((iVar2) * (iVar12))) ? 1 : 0;
                this.KHMNBGHIMDF.height = ((iVar1) + tmp) * (0xd2);
                return;
            }
            pGVar15 = this.PMOLNNEONDE;
            pGVar9 = pGVar15[uVar13];
            UtilityClass.SetActiveSafe(pGVar9, ((uVar13) < (IHPAGGKEFLD)) && (!(KFKHBGHGGEE)));
            pUVar16 = this.OIFEHGJDJHF;
            if ((pUVar16[uVar13]) == (null))
            {
                break;
            }
            pGVar9 = pUVar16[uVar13].gameObject;
            UtilityClass.SetActiveSafe(pGVar9, KFKHBGHGGEE);
            if (KFKHBGHGGEE)
            {
                iVar5 = this.OCCEDKJKDOM.Count;
                if (((0) < (iVar5)) && ((this.OCCEDKJKDOM) != (null)))
                {
                    pUVar16 = this.OIFEHGJDJHF;
                    this_03 = pUVar16[uVar13];
                    pLVar6 = this.OCCEDKJKDOM[ECHAR_ATTACK_RANGE_TYPE.ROOK];
                    var auStack_128 = pLVar6[0];
                    OMFLOJFMKNO = auStack_128.mLegendType;
                    pLVar6 = this.OCCEDKJKDOM[ECHAR_ATTACK_RANGE_TYPE.ROOK];
                    GStack_1e0 = pLVar6[0];
                    bVar3 = GStack_1e0.mIsAwaken;
                    pSVar7 = UIUtilityClass.GetSpriteName_CollectionGrade(OMFLOJFMKNO, (bVar3) != (false));
                    this_03.spriteName = pSVar7;
                }
            }
            uVar13 = (uVar13) + (1);
        }
    }

    public void AddChar(int FGNBLEPEEJI, List<CharacterTableStr> GKMEFHBPPKM)
    {
        int iVar1;
        CharPortrait this_00;
        Transform pTVar2;
        Transform value;
        string value_00;
        GameObject BGPFPBHEKJL;
        GameObject pUVar3;
        Vector3 value_01;
        int iStack_54;

        iVar1 = this.GJIMFJJDMGE.Count;
        if ((FGNBLEPEEJI) < (iVar1))
        {
            this_00 = this.GJIMFJJDMGE[FGNBLEPEEJI];
        }
        else
        {
            pUVar3 = this.LNOGGIFDBNK;
            pUVar3 = GameObject.Instantiate<GameObject>(pUVar3);
            this_00 = pUVar3.AddComponent<CharPortrait>();
            pTVar2 = this_00.transform;
            value = this.CHHMOAPFPIA.transform;
            pTVar2.parent = value;
            pTVar2 = this_00.transform;
            value_01 = Vector3.one;
            pTVar2.localScale = value_01;
            iStack_54 = this.GJIMFJJDMGE.Count;
            value_00 = UtilityClass.StrFormat("item_{0}", iStack_54);
            this_00.name = value_00;
            this.GJIMFJJDMGE.Add(this_00);
        }
        BGPFPBHEKJL = this_00.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        this_00.SetData(GKMEFHBPPKM);
        return;
    }
}