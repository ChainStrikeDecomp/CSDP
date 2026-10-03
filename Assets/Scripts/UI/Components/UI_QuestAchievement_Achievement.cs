using Quest.Table;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static GameDefine;

public class UI_QuestAchievement_Achievement : MonoBehaviour
{
    private Transform LOOBBJGDEEF;
    private GameObject APDFIGMBDHP;
    private GameObject MNJPEEJCNNJ;
    private UIPanel DIPAEFNKOJG;
    private UITable ODAMIKCNFEE;
    private UIScrollView IHNKHGMGELB;
    private SortedDictionary<int, UI_QuestAchievement_Achievement_Slot_Bar> KILHFNHHFDC;
    private SortedDictionary<int, GroupSubject> EKHHMPLDNCC;
    private SpringPanel BIEPIENJNAN;
    private float _HDABIKBNEOG_k__BackingField;

    public class GroupSubject
    {
        public List<GameDefine.QuestArchievementStr> mTableItems;

        public void AddItem(QuestArchievementStr NANGLKLGNPF)
        {
            bool bVar2;
            List<QuestArchievementStr> pLVar3;
            QuestArchievementStr GStack_78;

            if ((this.mTableItems) == (null))
            {
                pLVar3 = new();
                this.mTableItems = pLVar3;
            }
            bVar2 = Application.isEditor;
            if (bVar2)
            {
                pLVar3 = this.mTableItems;
                var auStack_c0 = NANGLKLGNPF;
                GStack_78 = auStack_c0;
                bVar2 = pLVar3.Contains(GStack_78);
                if (bVar2)
                {
                    LogClass.DebugLogError("ê°?ì?? ë??ì ?ê³¼ì ?ê°? ì?´ë¯¸ ë¦¬ì?¤í?¸ì?? ì¡´ì?¬í??ë?¤. ì²´í?¬ì??ë§?!", null);
                }
            }
            pLVar3 = this.mTableItems;
            var auStack_c0_1 = NANGLKLGNPF;
            GStack_78 = auStack_c0_1;
            pLVar3.Add(GStack_78);
            return;
        }

        public void Sort()
        {
            List<QuestArchievementStr> this_00;

            this_00 = this.mTableItems;
            if ((this_00) != (null))
            {
                this_00.Sort((QuestArchievementStr FJEDBJAPJOF, QuestArchievementStr OIHJFBFCPOI) =>
                {
                    bool bVar1;
                    int iVar2;
                    int iVar3;
                    bool uVar4;
                    int iStack_3c;

                    iStack_3c = 0;
                    iVar2 = FJEDBJAPJOF.mID;
                    var auStack_34 = Quest.Manager.IsClear(iVar2);
                    bVar1 = Quest.Manager.IsClear(OIHJFBFCPOI.mID);
                    uVar4 = Inlined.FUN_012402dc(auStack_34, bVar1);
                    if (!uVar4)
                    {
                        iVar3 = Inlined.FUN_012403e4(auStack_34, bVar1);
                        iVar3 = -(iVar3);
                    }
                    else
                    {
                        iVar2 = FJEDBJAPJOF.mID;
                        var auStack_38 = Quest.Manager.IsComplete(iVar2);
                        bVar1 = Quest.Manager.IsComplete(OIHJFBFCPOI.mID);
                        uVar4 = Inlined.FUN_012402dc(auStack_38, bVar1);
                        if (!uVar4)
                        {
                            iVar3 = Inlined.FUN_012403e4(auStack_38, bVar1);
                        }
                        else
                        {
                            iVar2 = FJEDBJAPJOF.mID;
                            iStack_3c = Quest.Manager.ProcessRate(iVar2);
                            iVar2 = Quest.Manager.ProcessRate(OIHJFBFCPOI.mID);
                            uVar4 = Inlined.FUN_024e61bc(iStack_3c, iVar2);
                            if (!uVar4)
                            {
                                iVar3 = Inlined.FUN_024e6118(iStack_3c, iVar2);
                                iVar3 = -(iVar3);
                            }
                            else
                            {
                                uVar4 = Inlined.FUN_024e61bc(FJEDBJAPJOF.mID, OIHJFBFCPOI.mID);
                                if (!uVar4)
                                {
                                    iVar3 = Inlined.FUN_024e6118(FJEDBJAPJOF.mID, OIHJFBFCPOI.mID);
                                }
                                else
                                {
                                    iVar3 = 0;
                                }
                            }
                        }
                    }
                    return iVar3;
                });
                return;
            }
            return;
        }
    }

    public void Awake()
    {
        Transform pTVar1;
        UIPanel pUVar2;
        UITable pTVar3;
        GameObject pGVar4;
        UIScrollView pUVar5;
        BoxCollider this_00;
        SpringPanel pSVar6;
        Vector3 VVar7;

        pTVar1 = this.transform;
        this.LOOBBJGDEEF = pTVar1;
        pUVar2 = this.GetComponentInChildren<UIPanel>();
        this.DIPAEFNKOJG = pUVar2;
        pTVar3 = this.GetComponentInChildren<UITable>();
        this.ODAMIKCNFEE = pTVar3;
        pTVar1 = this.LOOBBJGDEEF.Find("Scroll View/Slot_Subject");
        pGVar4 = pTVar1.gameObject;
        this.APDFIGMBDHP = pGVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Scroll View/Slot");
        pGVar4 = pTVar1.gameObject;
        this.MNJPEEJCNNJ = pGVar4;
        pTVar1 = this.LOOBBJGDEEF.Find("Scroll View");
        pUVar5 = pTVar1.GetComponent<UIScrollView>();
        this.IHNKHGMGELB = pUVar5;
        this_00 = this.APDFIGMBDHP.GetComponentInChildren<BoxCollider>();
        VVar7 = this_00.size;
        this._HDABIKBNEOG_k__BackingField = VVar7.y;
        pGVar4 = this.DIPAEFNKOJG.gameObject;
        VVar7 = Vector3.zero;
        pSVar6 = SpringPanel.Begin(pGVar4, VVar7, 10.0f);
        this.BIEPIENJNAN = pSVar6;
        this.MakeInfos();
        this.MakeSlots();
        //this.IHNKHGMGELB.IsSpringContinue = true;
        return;
    }

    public UI_QuestAchievement_Achievement()
    {
        SortedDictionary<int, UI_QuestAchievement_Achievement_Slot_Bar> this_00;
        SortedDictionary<int, GroupSubject> this_01;

        this_00 = new();
        this.KILHFNHHFDC = this_00;
        this_01 = new();
        this.EKHHMPLDNCC = this_01;
        return;
    }

    public void SetVisible(bool EHBAEIFKANF)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        UIScrollView x;

        BGPFPBHEKJL = this.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, EHBAEIFKANF);
        if (EHBAEIFKANF)
        {
            this.SetBarExpendedState(0, false);
        }
        x = this.IHNKHGMGELB;
        bVar1 = x != null;
        if (bVar1)
        {
            this.IHNKHGMGELB.ResetPosition();
            return;
        }
        return;
    }

    public void MakeSlots()
    {
        bool bVar1;
        int EIOFOHLMAKM;
        int iVar2;
        bool uVar3;
        Transform pTVar4;
        GameObject pUVar5;
        Transform pTVar6;
        UI_QuestAchievement_Achievement_Slot this_01;
        GroupSubject pOVar7;
        UITable pUVar8;
        GameObject pGVar9;
        int index;
        UI_QuestAchievement_Achievement_Slot_Bar this_02;
        Vector3 VVar11;
        Quaternion QVar12;
        QuestArchievementStr GStack_150;

        pGVar9 = this.APDFIGMBDHP;
        UtilityClass.SetActiveSafe(pGVar9, true);
        UtilityClass.SetActiveSafe(this.MNJPEEJCNNJ, true);
        var pSStack_108 = this.EKHHMPLDNCC.GetEnumerator();
        var pSStack_b0 = pSStack_108;
        uVar3 = pSStack_b0.MoveNext();
        do
        {
            if (!uVar3)
            {
                pGVar9 = this.APDFIGMBDHP;
                UtilityClass.SetActiveSafe(pGVar9, false);
                UtilityClass.SetActiveSafe(this.MNJPEEJCNNJ, false);
                pUVar8 = this.ODAMIKCNFEE;
                pUVar8.Reposition();
                return;
            }
            var auVar10 = pSStack_b0.Current;
            var auStack_c0 = auVar10;
            EIOFOHLMAKM = auStack_c0.Key;
            pTVar4 = this.LOOBBJGDEEF.Find("Scroll View/Slot_Subject");
            pUVar5 = pTVar4.gameObject;
            pUVar5 = GameObject.Instantiate<GameObject>(pUVar5);
            bVar1 = pUVar5 != null;
            this_02 = null;
            if (bVar1)
            {
                pTVar4 = pUVar5.transform;
                pTVar6 = this.ODAMIKCNFEE.transform;
                pTVar4.parent = pTVar6;
                pTVar4 = pUVar5.transform;
                VVar11 = Vector3.zero;
                pTVar4.localPosition = VVar11;
                pTVar4 = pUVar5.transform;
                VVar11 = Vector3.zero;
                QVar12 = Quaternion.Euler(VVar11);
                pTVar4.localRotation = QVar12;
                pTVar4 = pUVar5.transform;
                VVar11 = Vector3.one;
                pTVar4.localScale = VVar11;
                pUVar5.name = "Slot_Subject";
                this_02 = pUVar5.AddComponent<UI_QuestAchievement_Achievement_Slot_Bar>();
                this_02.SetData(EIOFOHLMAKM, this.OnChangeState);
            }
            index = 0;
            while (true)
            {
                pOVar7 = this.EKHHMPLDNCC[EIOFOHLMAKM];
                iVar2 = pOVar7.mTableItems.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                pTVar4 = this.LOOBBJGDEEF.Find("Scroll View/Slot");
                pUVar5 = pTVar4.gameObject;
                pUVar5 = GameObject.Instantiate<GameObject>(pUVar5);
                bVar1 = pUVar5 != null;
                if (bVar1)
                {
                    pTVar4 = pUVar5.transform;
                    pTVar6 = this.ODAMIKCNFEE.transform;
                    pTVar4.parent = pTVar6;
                    pTVar4 = pUVar5.transform;
                    VVar11 = Vector3.zero;
                    pTVar4.localPosition = VVar11;
                    pTVar4 = pUVar5.transform;
                    VVar11 = Vector3.zero;
                    QVar12 = Quaternion.Euler(VVar11);
                    pTVar4.localRotation = QVar12;
                    pTVar4 = pUVar5.transform;
                    VVar11 = Vector3.one;
                    pTVar4.localScale = VVar11;
                    pUVar5.name = "Slot";
                    this_01 = pUVar5.AddComponent<UI_QuestAchievement_Achievement_Slot>();
                    pOVar7 = this.EKHHMPLDNCC[EIOFOHLMAKM];
                    var pSStack_108_1 = pOVar7.mTableItems[index];
                    GStack_150 = pSStack_108_1;
                    this_01.SetData(GStack_150);
                    this_02.AddMember(this_01);
                }
                index = (index) + (1);
            }
            bVar1 = this_02 != null;
            if (bVar1)
            {
                this_02.SetGroupInfo();
            }
            this.KILHFNHHFDC[EIOFOHLMAKM] = this_02;
            uVar3 = pSStack_b0.MoveNext();
        } while (true);
    }

    public void MakeInfos()
    {
        bool bVar1;
        int iVar2;
        List<QuestArchievementStr> this_00;
        bool uVar3;
        GroupSubject pUVar4;
        int index;
        SortedDictionary<int, GroupSubject> this_01;
        QuestArchievementStr GStack_138;
        QuestArchievementStr GStack_f0;
        List<QuestArchievementStr> pLStack_68;

        this.EKHHMPLDNCC.Clear();
        this_00 = new();
        pLStack_68 = this_00;
        Achievenment.GetValidAchievementsInTable(pLStack_68);
        if ((pLStack_68) == (null))
        {
            LogClass.DebugLogError("nothing achievement valied items", null);
        }
        else
        {
            index = 0;
            while (true)
            {
                iVar2 = pLStack_68.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                GStack_f0 = pLStack_68[index];
                iVar2 = GStack_f0.mSubjectID;
                bVar1 = this.EKHHMPLDNCC.ContainsKey(GStack_f0.mSubjectID);
                if (!(bVar1))
                {
                    this_01 = this.EKHHMPLDNCC;
                    pUVar4 = new();
                    this_01[iVar2] = pUVar4;
                }
                pUVar4 = this.EKHHMPLDNCC[iVar2];
                GStack_f0 = pLStack_68[index];
                GStack_138 = GStack_f0;
                pUVar4.AddItem(GStack_138);
                index = (index) + (1);
            }
            var auStack_98 = this.EKHHMPLDNCC.GetEnumerator();
            uVar3 = auStack_98.MoveNext();
            while (uVar3)
            {
                var auStack_a8 = auStack_98.Current;
                pUVar4 = auStack_a8.Value;
                pUVar4.Sort();
                uVar3 = auStack_98.MoveNext();
            }
        }
        return;
    }

    public void OnChangeState(int EIOFOHLMAKM, bool LDBIJCFMPLJ)
    {
        this.SetBarExpendedState(EIOFOHLMAKM, LDBIJCFMPLJ);
        return;
    }

    public void SetBarExpendedState(int IDIMPCAPCMC, bool LDBIJCFMPLJ)
    {
        int iVar2;
        bool uVar3;
        UI_QuestAchievement_Achievement_Slot_Bar this_00;
        SpringPanel pSVar4;
        UITable pUVar5;
        int iVar6;
        int iVar7;
        int iVar8;

        var auStack_90 = this.KILHFNHHFDC.GetEnumerator();
        uVar3 = auStack_90.MoveNext();
        if (!uVar3)
        {
            iVar7 = 0;
        }
        else
        {
            iVar8 = 0;
            iVar6 = 0;
            do
            {
                var auStack_a0 = auStack_90.Current;
                iVar2 = auStack_a0.Key;
                iVar7 = iVar8;
                if (((iVar2) != (IDIMPCAPCMC)) || (!(LDBIJCFMPLJ)))
                {
                    iVar7 = iVar6;
                }
                this_00 = auStack_a0.Value;
                this_00.SetExpend(((iVar2) == (IDIMPCAPCMC)) && (LDBIJCFMPLJ));
                iVar8 = (iVar8) + (1);
                uVar3 = auStack_90.MoveNext();
                iVar6 = iVar7;
            } while (uVar3);
        }
        pUVar5 = this.ODAMIKCNFEE;
        pUVar5.Reposition();
        if ((iVar7) == (0))
        {
            this.IHNKHGMGELB.ResetPosition();
        }
        else
        {
            pSVar4 = this.BIEPIENJNAN;
            var VStack_b0 = new Vector3(0, (this._HDABIKBNEOG_k__BackingField) * (iVar7), 0);
            pSVar4.target = VStack_b0;
            this.BIEPIENJNAN.strength = 10.0f;
            this.BIEPIENJNAN.enabled = true;
        }
        return;
    }

    public void UpdateContents()
    {
        int key;
        bool uVar1;
        UI_QuestAchievement_Achievement_Slot_Bar this_00;
        GroupSubject ILIFILGDBCJ;
        SortedDictionary<int, GroupSubject> this_01;

        this.MakeInfos();
        if ((this.KILHFNHHFDC) != (null))
        {
            var auStack_90 = this.KILHFNHHFDC.GetEnumerator();
            uVar1 = auStack_90.MoveNext();
            while (true)
            {
                if (!uVar1)
                {
                    return;
                }
                var auVar2 = auStack_90.Current;
                var auStack_a0 = auVar2;
                this_00 = auStack_a0.Value;
                this_01 = this.EKHHMPLDNCC;
                auVar2 = auStack_90.Current;
                auStack_a0 = auVar2;
                key = auStack_a0.Key;
                if ((this_01) == (null))
                {
                    break;
                }
                ILIFILGDBCJ = this_01[key];
                this_00.Refresh(ILIFILGDBCJ);
                uVar1 = auStack_90.MoveNext();
            }
        }
    }
}