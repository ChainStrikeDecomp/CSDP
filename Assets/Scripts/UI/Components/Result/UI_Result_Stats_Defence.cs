using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

public class UI_Result_Stats_Defence : MonoBehaviour
{
    private List<UI_Result_Stats_Defence_Slot> IGBLIAPOKPH;
    private List<Transform> ENHBNCOJOCA;
    private bool KBMPEEPIHBP;

    public enum eTAB
    {
        TAB1 = 0,
        TAB2 = 1,
        TAB3 = 2
    }

    public void Init()
    {
        List<Transform> pLVar1;
        List<UI_Result_Stats_Defence_Slot> pLVar2;

        pLVar1 = this.InitPoss();
        this.ENHBNCOJOCA = pLVar1;
        pLVar2 = this.InitSlots(pLVar1);
        this.IGBLIAPOKPH = pLVar2;
        this.InitTabs();
        return;
    }


    public UI_Result_Stats_Defence()
    {
        List<UI_Result_Stats_Defence_Slot> this_00;
        List<Transform> this_01;

        this_00 = new();
        this.IGBLIAPOKPH = this_00;
        this_01 = new();
        this.ENHBNCOJOCA = this_01;
        this.KBMPEEPIHBP = true;
        return;
    }

    public List<Transform> InitPoss()
    {
        List<Transform> this_00;
        Transform pTVar1;
        string n;
        Transform item;
        int iVar2;
        int iStack_54;

        this_00 = new();
        iVar2 = 1;
        while (true)
        {
            pTVar1 = this.transform;
            iStack_54 = iVar2;
            n = UtilityClass.StrFormat("Defence_List/Pos{0}", iStack_54);
            pTVar1 = pTVar1.Find(n);
            item = pTVar1.transform;
            if ((this_00) == (null))
            {
                break;
            }
            this_00.Add(item);
            iVar2 = (iVar2) + (1);
            if ((iVar2) == (6))
            {
                return this_00;
            }
        }
        return this_00;
    }

    public void InitTabs()
    {
        Transform pTVar1;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Defence_Sub_Menu/Toggle_Get_Damage");
        var pOVar2 = pTVar1.GetComponent<UIToggle>();
        var toggleTab1 = pOVar2;
        EventDelegate.Set(pOVar2.onChange, () =>
        {
            bool bVar1;

            bVar1 = toggleTab1.value;
            if (bVar1)
            {
                this.SetState(eTAB.TAB1);
                return;
            }
            return;
        });
        pTVar1 = pOVar2.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle_stat_09");
        pUVar4.text = pSVar6;
        pTVar1 = pOVar2.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle_stat_09");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Defence_Sub_Menu/Toggle_Defence_Damage");
        pOVar2 = pTVar1.GetComponent<UIToggle>();
        var toggleTab2 = pOVar2;
        EventDelegate.Set(pOVar2.onChange, () =>
        {
            bool bVar1;

            bVar1 = toggleTab2.value;
            if (bVar1)
            {
                this.SetState(eTAB.TAB2);
                return;
            }
            return;
        });
        pTVar1 = pOVar2.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle_stat_10");
        pUVar4.text = pSVar6;
        pTVar1 = pOVar2.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle_stat_10");
        pUVar4.text = pSVar6;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Defence_Sub_Menu/Toggle_Heal");
        var pUVar7 = pTVar1.GetComponent<UIToggle>();
        var toggleTab3 = pUVar7;
        EventDelegate.Set(pUVar7.onChange, () =>
        {
            bool bVar1;

            bVar1 = toggleTab3.value;
            if (bVar1)
            {
                this.SetState(eTAB.TAB3);
                return;
            }
            return;
        });
        pTVar1 = pUVar7.transform;
        pTVar1 = pTVar1.Find("Background/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle_stat_11");
        pUVar4.text = pSVar6;
        pTVar1 = pUVar7.transform;
        pTVar1 = pTVar1.Find("Checkmark/Label");
        pUVar4 = pTVar1.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("battle_stat_11");
        pUVar4.text = pSVar6;
        toggleTab1.value = true;
        return;
    }

    public List<UI_Result_Stats_Defence_Slot> InitSlots(List<Transform> CCBLCKAHBBO)
    {
        bool bVar2;
        int iVar3;
        List<UI_Result_Stats_Defence_Slot> this_00;
        Transform pTVar4;
        string n;
        GameObject pGVar5;
        UI_Result_Stats_Defence_Slot pDVar6;
        BattleChartManager this_01;
        Dictionary<int, BattleChartStr> this_02;
        bool uVar7;
        UI_Result_Stats_Defence_Slot this_03;
        BattlePartyManager this_04;
        BattlePawn this_05;
        UserInfo pUVar8;
        CharacterObj EANLOPNHBIE;
        BattleChartStr GMIBDMICMBP;
        int iVar9;
        BattleChartStr GStack_500;
        CharacterObj GStack_4d0;
        BattleChartStr GStack_410;
        CharacterObj GStack_3e0;

        this_00 = new();
        iVar9 = 1;
        do
        {
            pTVar4 = this.transform;
            n = UtilityClass.StrFormat("Defence_List/List0{0}", iVar9);
            pTVar4 = pTVar4.Find(n);
            pGVar5 = pTVar4.gameObject;
            pDVar6 = pGVar5.AddComponent<UI_Result_Stats_Defence_Slot>();
            this_00.Add(pDVar6);
            iVar9 = (iVar9) + (1);
        } while ((iVar9) != (6));
        this_01 = BattleChartManager.Instance;
        this_02 = this_01.GetBattleCharDictionary();
        var auStack_1f8 = this_02.GetEnumerator();
        var auStack_a8 = auStack_1f8;
        uVar7 = auStack_a8.MoveNext();
        if (uVar7)
        {
            iVar9 = 0;
            do
            {
                this_03 = this_00[iVar9];
                this_04 = BattlePartyManager.Instance;
                var auStack_1f8_1 = auStack_a8.Current;
                var uStack_e0 = auStack_1f8_1;
                iVar3 = uStack_e0.Key;
                this_05 = this_04.GetPawnByUID(iVar3, true);
                bVar2 = this_05.IsFriend();
                if (bVar2)
                {
                    pUVar8 = UserInfo.Instance;
                    var auStack_1f8_2 = pUVar8.mFriendRepObj;
                    var uStack_2b8 = auStack_1f8_2.mCharObj;
                    var uStack_2f0 = auStack_a8.Current;
                    uStack_e0 = uStack_2f0;
                    var uStack_320 = uStack_e0.Value;
                    GStack_3e0 = uStack_2b8;
                    EANLOPNHBIE = GStack_3e0;
                    GStack_410 = uStack_320;
                    GMIBDMICMBP = GStack_410;
                }
                else
                {
                    pUVar8 = UserInfo.Instance;
                    iVar3 = this_05.GetServerUID();
                    var auStack_1f8_2 = pUVar8.GetCharObj(iVar3);
                    var uStack_2b8 = auStack_a8.Current;
                    uStack_e0 = uStack_2b8;
                    var uStack_2f0 = uStack_e0.Value;
                    GStack_4d0 = auStack_1f8_2;
                    EANLOPNHBIE = GStack_4d0;
                    GStack_500 = uStack_2f0;
                    GMIBDMICMBP = GStack_500;
                }
                this_03.Init(EANLOPNHBIE, GMIBDMICMBP);
                iVar9 = (iVar9) + (1);
                uVar7 = auStack_a8.MoveNext();
            } while (uVar7);
        }
        iVar9 = 0;
        do
        {
            iVar3 = this_00.Count;
            if ((iVar3) <= (iVar9))
            {
                return this_00;
            }
            pDVar6 = this_00[iVar9];
            if ((pDVar6._OFMEKMBOEKI_k__BackingField) == (0))
            {
                pDVar6 = this_00[iVar9];
                pGVar5 = pDVar6.gameObject;
                pGVar5.SetActive(false);
                this_00.RemoveAt(iVar9);
                iVar9 = (iVar9) + (-(1));
            }
            iVar9 = (iVar9) + (1);
        } while (true);
    }

    public void SetState(eTAB OJONMFMKKMO)
    {
        int iVar1;
        List<UI_Result_Stats_Defence_Slot> this_01;
        UI_Result_Stats_Defence_Slot pUVar2;
        UI_Result_Stats_Defence_Slot pDVar3;
        UI_Result_Stats_Defence.eTAB OJONMFMKKMO_00;
        bool CLKPBIDJEKB;
        eTAB iVar4;
        int iVar4_1;
        int iVar5;

        this_01 = new();
        iVar5 = 0;
        while (true)
        {
            iVar1 = this.IGBLIAPOKPH.Count;
            if ((iVar1) <= (iVar5))
            {
                break;
            }
            pDVar3 = this.IGBLIAPOKPH[iVar5];
            this_01.Add(pDVar3);
            iVar5 = (iVar5) + (1);
        }
        this_01.Sort((LHFMFAOOPCM, NIDCLJJAJMN) =>
        {
            int iVar1;
            int piVar2;
            int puVar3;

            if ((OJONMFMKKMO) == (eTAB.TAB3))
            {
                var uStack_50 = NIDCLJJAJMN._KGCCDPEKGJH_k__BackingField;
                puVar3 = uStack_50.mTotalGiveHealValue;
                piVar2 = LHFMFAOOPCM._KGCCDPEKGJH_k__BackingField.mTotalGiveHealValue;
            }
            else
            {
                if ((OJONMFMKKMO) == (eTAB.TAB2))
                {
                    var uStack_50 = NIDCLJJAJMN._KGCCDPEKGJH_k__BackingField;
                    return Inlined.FUN_01208248(uStack_50.mTotalDefensePercent, LHFMFAOOPCM._KGCCDPEKGJH_k__BackingField.mTotalDefensePercent);
                }
                if ((OJONMFMKKMO) != (eTAB.TAB1))
                {
                    return 0;
                }
                else
                {
                    var uStack_50 = NIDCLJJAJMN._KGCCDPEKGJH_k__BackingField;
                    puVar3 = uStack_50.mTotalDamageValue;
                    piVar2 = LHFMFAOOPCM._KGCCDPEKGJH_k__BackingField.mTotalDamageValue;
                }
            }
            iVar1 = Inlined.FUN_024e6118(puVar3, piVar2);
            return iVar1;
        });
        iVar5 = 0;
        do
        {
            iVar1 = this.IGBLIAPOKPH.Count;
            if ((iVar1) <= (iVar5))
            {
                iVar5 = 0;
                while (true)
                {
                    iVar1 = this_01.Count;
                    if ((iVar1) <= (iVar5))
                    {
                        this.KBMPEEPIHBP = false;
                        return;
                    }
                    pUVar2 = this_01[iVar5];
                    if ((this.ENHBNCOJOCA) == (null))
                    {
                        break;
                    }
                    var pDVar3_1 = this.ENHBNCOJOCA[iVar5];
                    pUVar2.MovePos(pDVar3_1, (this.KBMPEEPIHBP) != (false));
                    iVar5 = (iVar5) + (1);
                }
            }
            pUVar2 = this.IGBLIAPOKPH[iVar5];
            pUVar2.SetBackground(OJONMFMKKMO);
            iVar4 = OJONMFMKKMO;
            if ((iVar4) == eTAB.TAB1)
            {
                pDVar3 = this.IGBLIAPOKPH[iVar5];
                iVar4_1 = pDVar3._KGCCDPEKGJH_k__BackingField.mTotalDamageValue;
                pDVar3 = this_01[0];
                if ((iVar4_1) != (pDVar3._KGCCDPEKGJH_k__BackingField.mTotalDamageValue))
                {
                    iVar4 = OJONMFMKKMO;
                    if ((iVar4) == eTAB.TAB2)
                    {
                        pDVar3 = this.IGBLIAPOKPH[iVar5];
                        var iVar4_2 = pDVar3._KGCCDPEKGJH_k__BackingField.mTotalDefensePercent;
                        pDVar3 = this_01[0];
                        if ((iVar4_2) == (pDVar3._KGCCDPEKGJH_k__BackingField.mTotalDefensePercent))
                        {
                            pUVar2 = this.IGBLIAPOKPH[iVar5];
                            OJONMFMKKMO_00 = OJONMFMKKMO;
                            CLKPBIDJEKB = true;
                            pUVar2.SetNo1(OJONMFMKKMO_00, CLKPBIDJEKB);
                            iVar5 = (iVar5) + (1);
                            continue;
                        }
                    }
                    if ((iVar4) == eTAB.TAB3)
                    {
                        pDVar3 = this.IGBLIAPOKPH[iVar5];
                        var iVar4_2 = pDVar3._KGCCDPEKGJH_k__BackingField.mTotalGiveHealValue;
                        pDVar3 = this_01[0];
                        if ((iVar4_2) == (pDVar3._KGCCDPEKGJH_k__BackingField.mTotalGiveHealValue))
                        {
                            pUVar2 = this.IGBLIAPOKPH[iVar5];
                            OJONMFMKKMO_00 = OJONMFMKKMO;
                            CLKPBIDJEKB = true;
                            pUVar2.SetNo1(OJONMFMKKMO_00, CLKPBIDJEKB);
                            iVar5 = (iVar5) + (1);
                            continue;
                        }
                    }
                    pUVar2 = this.IGBLIAPOKPH[iVar5];
                    OJONMFMKKMO_00 = OJONMFMKKMO;
                    CLKPBIDJEKB = false;
                    pUVar2.SetNo1(OJONMFMKKMO_00, CLKPBIDJEKB);
                    iVar5 = (iVar5) + (1);
                    continue;
                }
                pUVar2 = this.IGBLIAPOKPH[iVar5];
                OJONMFMKKMO_00 = OJONMFMKKMO;
                CLKPBIDJEKB = true;
            }
            else
            {
                if ((iVar4) == eTAB.TAB2)
                {
                    pDVar3 = this.IGBLIAPOKPH[iVar5];
                    var iVar4_2 = pDVar3._KGCCDPEKGJH_k__BackingField.mTotalDefensePercent;
                    pDVar3 = this_01[0];
                    if ((iVar4_2) == (pDVar3._KGCCDPEKGJH_k__BackingField.mTotalDefensePercent))
                    {
                        pUVar2 = this.IGBLIAPOKPH[iVar5];
                        OJONMFMKKMO_00 = OJONMFMKKMO;
                        CLKPBIDJEKB = true;
                        pUVar2.SetNo1(OJONMFMKKMO_00, CLKPBIDJEKB);
                        iVar5 = (iVar5) + (1);
                        continue;
                    }
                }
                if ((iVar4) == eTAB.TAB3)
                {
                    pDVar3 = this.IGBLIAPOKPH[iVar5];
                    var iVar4_2 = pDVar3._KGCCDPEKGJH_k__BackingField.mTotalGiveHealValue;
                    pDVar3 = this_01[0];
                    if ((iVar4_2) == (pDVar3._KGCCDPEKGJH_k__BackingField.mTotalGiveHealValue))
                    {
                        pUVar2 = this.IGBLIAPOKPH[iVar5];
                        OJONMFMKKMO_00 = OJONMFMKKMO;
                        CLKPBIDJEKB = true;
                        pUVar2.SetNo1(OJONMFMKKMO_00, CLKPBIDJEKB);
                        iVar5 = (iVar5) + (1);
                        continue;
                    }
                }
                pUVar2 = this.IGBLIAPOKPH[iVar5];
                OJONMFMKKMO_00 = OJONMFMKKMO;
                CLKPBIDJEKB = false;
            }
            pUVar2.SetNo1(OJONMFMKKMO_00, CLKPBIDJEKB);
            iVar5 = (iVar5) + (1);
        } while (true);
    }
}