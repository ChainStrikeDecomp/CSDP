using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

public class UI_Pvp_Record_Defense : MonoBehaviour
{
    private List<GameDefine.BattleDefenseLogObj> JMOMHKEBNGP;
    private UI_UPGridReuse OKANNJAGFLH;
    private UILabel HHDJMKKAHHG;

    public class Slot : MonoBehaviour
    {
        private UILabel GIIEPEOJPPI;
        private UILabel HCMHCBLNACC;
        private GameObject JOLCJGFBGPH;
        private GameObject JJIJLKKAJNC;
        private UIGrid BJJCBPOFBAN;
        private UIGrid IAPHNJHAFGE;
        private UI_PortraitInfo[] AGAEOCFGLNK;
        private UI_PortraitInfo[] IEEPLMPKHDI;
        private GameObject BFAKFDJPKBC;
        private GameObject GKMFMEKFCDN;
        private UILabel LNLJIMOEFGK;
        private UILabel HAIHKJNDICI;
        private GameDefine.BattleDefenseLogObj JANMKAPJJPP;

        public void Awake()
        {
            Transform pTVar1;
            UILabel pUVar2;
            GameObject pGVar3;
            UIGrid pUVar4;
            UI_PortraitInfo[] pUVar5;
            UI_PortraitInfo pUVar7;
            TableManager pTVar10;
            string pSVar11;
            int uVar12;
            int uStack_68;
            int uStack_64;

            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Player/Label_Name");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.GIIEPEOJPPI = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Enemy/Label_Name");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            this.HCMHCBLNACC = pUVar2;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Result/Win");
            pGVar3 = pTVar1.gameObject;
            this.JOLCJGFBGPH = pGVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Result/Lose");
            pGVar3 = pTVar1.gameObject;
            this.JJIJLKKAJNC = pGVar3;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Player/Group_Character");
            pUVar4 = pTVar1.GetComponent<UIGrid>();
            this.BJJCBPOFBAN = pUVar4;
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Enemy/Group_Character");
            pUVar4 = pTVar1.GetComponent<UIGrid>();
            this.IAPHNJHAFGE = pUVar4;
            pUVar5 = new UI_PortraitInfo[4];
            this.AGAEOCFGLNK = pUVar5;
            uVar12 = 0;
            while (true)
            {
                if ((pUVar5.Length) <= (uVar12))
                {
                    break;
                }
                pUVar5 = this.AGAEOCFGLNK;
                pTVar1 = this.transform;
                uStack_64 = uVar12;
                pSVar11 = UtilityClass.StrFormat("Group_Player/Group_Character/{0}/UI_PortraitInfo", uStack_64);
                pTVar1 = pTVar1.Find(pSVar11);
                pGVar3 = pTVar1.gameObject;
                pUVar7 = pGVar3.AddComponent<UI_PortraitInfo>();
                pUVar5[uVar12] = pUVar7;
                pUVar5 = this.AGAEOCFGLNK;
                pUVar5[uVar12].Init();
                pUVar5 = this.AGAEOCFGLNK;
                uVar12 = (uVar12) + (1);
            }
            pUVar5 = new UI_PortraitInfo[4];
            this.IEEPLMPKHDI = pUVar5;
            uVar12 = 0;
            while (true)
            {
                if ((pUVar5.Length) <= (uVar12))
                {
                    break;
                }
                pUVar5 = this.IEEPLMPKHDI;
                pTVar1 = this.transform;
                uStack_68 = uVar12;
                pSVar11 = UtilityClass.StrFormat("Group_Enemy/Group_Character/{0}/UI_PortraitInfo", uStack_68);
                pTVar1 = pTVar1.Find(pSVar11);
                pGVar3 = pTVar1.gameObject;
                pUVar7 = pGVar3.AddComponent<UI_PortraitInfo>();
                pUVar5[uVar12] = pUVar7;
                pUVar5 = this.IEEPLMPKHDI;
                pUVar5[uVar12].Init();
                pUVar5 = this.IEEPLMPKHDI;
                uVar12 = (uVar12) + (1);
            }
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Group_Class/Group_Class_Lose");
            pGVar3 = pTVar1.gameObject;
            this.BFAKFDJPKBC = pGVar3;
            pTVar1 = pGVar3.transform;
            pTVar1 = pTVar1.Find("Label_Lose");
            pUVar2 = pTVar1.GetComponent<UILabel>();
            pTVar10 = TableManager.Instance;
            pSVar11 = pTVar10.GetDescription("arena_0114");
            pUVar2.text = pSVar11;
            if ((this.BFAKFDJPKBC) != (null))
            {
                pTVar1 = this.BFAKFDJPKBC.transform;
                pTVar1 = pTVar1.Find("Icon_Coin/Label");
                pUVar2 = pTVar1.GetComponent<UILabel>();
                this.HAIHKJNDICI = pUVar2;
                pTVar1 = this.transform;
                pTVar1 = pTVar1.Find("Group_Class/Group_Class_Win");
                pGVar3 = pTVar1.gameObject;
                this.GKMFMEKFCDN = pGVar3;
                pTVar1 = pGVar3.transform;
                pTVar1 = pTVar1.Find("Label_Succese");
                pUVar2 = pTVar1.GetComponent<UILabel>();
                pTVar10 = TableManager.Instance;
                if ((pTVar10) != (null))
                {
                    pSVar11 = pTVar10.GetDescription("arena_0113");
                    pUVar2.text = pSVar11;
                    pTVar1 = this.GKMFMEKFCDN.transform;
                    pTVar1 = pTVar1.Find("Icon_Coin/Label");
                    if ((pTVar1) != (null))
                    {
                        pUVar2 = pTVar1.GetComponent<UILabel>();
                        this.LNLJIMOEFGK = pUVar2;
                        return;
                    }
                }
            }
        }

        public void SetData(BattleDefenseLogObj MKOEIFAADBF)
        {
            UserInfo pUVar1;
            GameObject this_00;
            string LNENGBAHBKI;
            UILabel pUVar2;
            GameObject BGPFPBHEKJL;
            UserInfoObj GStack_1e0;
            UserInfoObj GStack_118;

            this.JANMKAPJJPP = MKOEIFAADBF;
            pUVar2 = this.GIIEPEOJPPI;
            pUVar1 = UserInfo.Instance;
            GStack_118 = pUVar1.UserInfoObj;
            pUVar2.text = GStack_118.mGameNickName;
            this.HCMHCBLNACC.text = MKOEIFAADBF.mOffense_nickname;
            var lVar3 = MKOEIFAADBF.mWinner_id;
            pUVar1 = UserInfo.Instance;
            GStack_1e0 = pUVar1.UserInfoObj;
            BGPFPBHEKJL = this.JOLCJGFBGPH;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (GStack_1e0.mUserId) == (lVar3));
            this_00 = this.JJIJLKKAJNC;
            UtilityClass.SetActiveSafe(this_00, (GStack_1e0.mUserId) != (lVar3));
            this.SetCharInfos(this.AGAEOCFGLNK, MKOEIFAADBF.mDefense_char_list, MKOEIFAADBF.mDefense_char_level, MKOEIFAADBF.mDefense_costume_list, this.BJJCBPOFBAN, EPARTY_TYPE.USER);
            this.SetCharInfos(this.IEEPLMPKHDI, MKOEIFAADBF.mOffense_char_list, MKOEIFAADBF.mOffense_char_level, MKOEIFAADBF.mOffense_costume_list, this.IAPHNJHAFGE, EPARTY_TYPE.ENEMY);
            if ((GStack_1e0.mUserId) == (lVar3))
            {
                this.GKMFMEKFCDN.SetActive(true);
                this.BFAKFDJPKBC.SetActive(false);
                pUVar2 = this.LNLJIMOEFGK;
            }
            else
            {
                this.BFAKFDJPKBC.SetActive(true);
                this.GKMFMEKFCDN.SetActive(false);
                pUVar2 = this.HAIHKJNDICI;
            }
            LNENGBAHBKI = Inlined.FUN_024e6208(MKOEIFAADBF.mDefense_honor_point, "N0");
            pUVar2.text = LNENGBAHBKI;
            return;
        }

        public void SetCharInfos(UI_PortraitInfo[] DBHIPOAJBOO, List<int> CNKIKNHGFJJ, List<int> IIJCGKALFEO, List<int> BIFIKMKBAGJ, UIGrid HHAEOMCMMJM, EPARTY_TYPE KEKGGPKAPND)
        {
            int iVar1;
            List<int> this_00;
            List<int> this_01;
            List<int> this_02;
            TableManager this_03;
            Transform pTVar3;
            GameObject pGVar4;
            UI_PortraitInfo pUVar5;
            int uVar6;
            int index;
            CharacterObj GStack_2a0;
            CharacterObj GStack_1e0;
            CharacterObj auStack_120;

            this_00 = new();
            this_01 = new();
            this_02 = new();
            index = 0;
            while (true)
            {
                iVar1 = CNKIKNHGFJJ.Count;
                if ((iVar1) <= (index))
                {
                    break;
                }
                this_03 = TableManager.Instance;
                iVar1 = CNKIKNHGFJJ[index];
                var GStack_1e0_00 = this_03.GetCharacterTable(iVar1);
                if (GStack_1e0_00.mCharacterTypeEnum == ECHARACTER_TYPE.CHARACTER)
                {
                    iVar1 = CNKIKNHGFJJ[index];
                    this_00.Add(iVar1);
                    iVar1 = IIJCGKALFEO[index];
                    this_01.Add(iVar1);
                    iVar1 = BIFIKMKBAGJ[index];
                    this_02.Add(iVar1);
                }
                index = (index) + (1);
            }
            uVar6 = 0;
            while (true)
            {
                if ((DBHIPOAJBOO.Length) <= (uVar6))
                {
                    break;
                }
                pTVar3 = DBHIPOAJBOO[uVar6].transform;
                pTVar3 = pTVar3.parent;
                pGVar4 = pTVar3.gameObject;
                UtilityClass.SetActiveSafe(pGVar4, false);
                uVar6 = (uVar6) + (1);
            }
            uVar6 = 0;
            do
            {
                iVar1 = this_00.Count;
                if ((iVar1) <= (uVar6))
                {
                    HHAEOMCMMJM.Reposition();
                    return;
                }
                if ((uVar6) < (DBHIPOAJBOO.Length))
                {
                    pUVar5 = DBHIPOAJBOO[uVar6];
                    pTVar3 = pUVar5.transform;
                    pTVar3 = pTVar3.parent;
                    pGVar4 = pTVar3.gameObject;
                    UtilityClass.SetActiveSafe(pGVar4, true);
                    auStack_120 = new();
                    auStack_120.mID = this_00[uVar6];
                    auStack_120.mLevel = this_01[uVar6];
                    Inlined.FUN_01a2538c(ref auStack_120.mEquipmentCostume);
                    auStack_120.mEquipmentCostume.mTableID = this_02[uVar6];
                    pUVar5 = DBHIPOAJBOO[uVar6];
                    GStack_1e0 = auStack_120;
                    GStack_2a0 = GStack_1e0;
                    pUVar5.SetData(GStack_2a0, KEKGGPKAPND, null);
                }
                uVar6 = (uVar6) + (1);
            } while (true);
        }
    }

    public void Init()
    {
        Transform pTVar1;
        UI_UPGridReuse this_00;
        UILabel this_02;
        TableManager this_03;
        string LNENGBAHBKI;
        GameObject BGPFPBHEKJL;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Scroll View/Grid");
        this_00 = pTVar1.GetComponent<UI_UPGridReuse>();
        this.OKANNJAGFLH = this_00;
        this_00.InitSlots<Slot>(this.InitSlot);
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Notice/Label_Notice");
        this_02 = pTVar1.GetComponent<UILabel>();
        this.HHDJMKKAHHG = this_02;
        this_03 = TableManager.Instance;
        LNENGBAHBKI = this_03.GetDescription("rankgame_0021");
        this_02.text = LNENGBAHBKI;
        pTVar1 = this.HHDJMKKAHHG.transform;
        pTVar1 = pTVar1.parent;
        BGPFPBHEKJL = pTVar1.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int FGNBLEPEEJI)
    {
        Slot this_00;
        BattleDefenseLogObj GStack_e0;
        BattleDefenseLogObj GStack_88;

        this_00 = KPABBBGBLAP.GetComponent<Slot>();
        GStack_88 = this.JMOMHKEBNGP[FGNBLEPEEJI];
        GStack_e0 = GStack_88;
        this_00.SetData(GStack_e0);
        return;
    }

    public void SetData()
    {
        int iVar1;
        PvPManager this_00;
        List<BattleDefenseLogObj> this_01;
        Transform pTVar2;
        GameObject BGPFPBHEKJL;
        UI_UPGridReuse this_02;
        BattleInfo GStack_b8;

        this_00 = PvPManager.Instance;
        GStack_b8 = this_00.mBattleInfo;
        this.JMOMHKEBNGP = GStack_b8.mBattleDefenseLogObjs;
        if ((GStack_b8.mBattleDefenseLogObjs) == (null))
        {
            this_01 = new();
            this_02 = this.OKANNJAGFLH;
            this.JMOMHKEBNGP = this_01;
        }
        else
        {
            this_02 = this.OKANNJAGFLH;
            this_01 = GStack_b8.mBattleDefenseLogObjs;
        }
        iVar1 = this_01.Count;
        this_02.UpdateSlotDatas(iVar1);
        pTVar2 = this.HHDJMKKAHHG.transform;
        pTVar2 = pTVar2.parent;
        BGPFPBHEKJL = pTVar2.gameObject;
        iVar1 = this.JMOMHKEBNGP.Count;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (iVar1) == (0));
        return;
    }

    public void SetCharInfos(UI_PortraitInfo[] DBHIPOAJBOO, List<int> CNKIKNHGFJJ, List<int> IIJCGKALFEO, List<int> BIFIKMKBAGJ, UIGrid HHAEOMCMMJM, EPARTY_TYPE KEKGGPKAPND)
    {
        int iVar1;
        List<int> this_00;
        List<int> this_01;
        List<int> this_02;
        TableManager this_03;
        Transform pTVar3;
        GameObject pGVar4;
        UI_PortraitInfo pUVar5;
        int uVar6;
        int index;
        CharacterObj GStack_2a0;
        CharacterTableStr GStack_1e0;

        this_00 = new();
        this_01 = new();
        this_02 = new();
        index = 0;
        while (true)
        {
            iVar1 = CNKIKNHGFJJ.Count;
            if ((iVar1) <= (index))
            {
                break;
            }
            this_03 = TableManager.Instance;
            iVar1 = CNKIKNHGFJJ[index];
            GStack_1e0 = this_03.GetCharacterTable(iVar1);
            if ((GStack_1e0.mCharacterTypeEnum) == (0))
            {
                iVar1 = CNKIKNHGFJJ[index];
                this_00.Add(iVar1);
                iVar1 = IIJCGKALFEO[index];
                this_01.Add(iVar1);
                iVar1 = BIFIKMKBAGJ[index];
                this_02.Add(iVar1);
            }
            index = (index) + (1);
        }
        uVar6 = 0;
        while (true)
        {
            if ((DBHIPOAJBOO.Length) <= (uVar6))
            {
                break;
            }
            pTVar3 = DBHIPOAJBOO[uVar6].transform;
            pTVar3 = pTVar3.parent;
            pGVar4 = pTVar3.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            uVar6 = (uVar6) + (1);
        }
        uVar6 = 0;
        do
        {
            iVar1 = this_00.Count;
            if ((iVar1) <= (uVar6))
            {
                HHAEOMCMMJM.Reposition();
                return;
            }
            if ((uVar6) < (DBHIPOAJBOO.Length))
            {
                pUVar5 = DBHIPOAJBOO[uVar6];
                pTVar3 = pUVar5.transform;
                pTVar3 = pTVar3.parent;
                pGVar4 = pTVar3.gameObject;
                UtilityClass.SetActiveSafe(pGVar4, true);
                CharacterObj auStack_120 = new();
                auStack_120.mID = this_00[uVar6];
                auStack_120.mLevel = this_01[uVar6];
                Inlined.FUN_01a2538c(ref auStack_120.mEquipmentCostume);
                auStack_120.mEquipmentCostume.mTableID = this_02[uVar6];
                pUVar5 = DBHIPOAJBOO[uVar6];
                var GStack_1e0_00 = auStack_120;
                GStack_2a0 = GStack_1e0_00;
                pUVar5.SetData(GStack_2a0, KEKGGPKAPND, null);
            }
            uVar6 = (uVar6) + (1);
        } while (true);
    }
}