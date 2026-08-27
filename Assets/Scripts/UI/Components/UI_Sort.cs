using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Sort : MonoBehaviour
{
    private UILabel CJJNNELDLNO;
    private GameObject[] JGDKIPGJKKE;
    private UIButton[] HFLAEKONGMJ;
    private UILabel[] KJGADODFBJE;
    private GameObject AEIKNLPACNK;
    private int GBOGIEMEFPO;

    public struct MenuData
    {
        public string mName;
        public Action mCallback;

        public MenuData(string NPFEHFHMOEK, Action CLMJEMIFADL)
        {
            this.mName = NPFEHFHMOEK;
            this.mCallback = CLMJEMIFADL;
        }
    }

    public void Init(MenuData[] EEMFCPFOACA)
    {
        bool bVar1;
        Transform pTVar2;
        UILabel pUVar3;
        GameObject pGVar5;
        GameObject[] pGVar6;
        UILabel[] pUVar7;
        UIButton[] pUVar8;
        string n;
        UIButton this_02;
        BoxCollider this_03;
        UIButton pUVar9;
        List<EventDelegate> pLVar11;
        long lVar14;
        int uVar16;
        int local_64;

        var menuDatas = EEMFCPFOACA;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Label");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.CJJNNELDLNO = pUVar3;
        if ((menuDatas.Length) != (0))
        {
            this.CJJNNELDLNO.text = menuDatas[0].mName;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("DropList");
        pGVar5 = pTVar2.gameObject;
        this.AEIKNLPACNK = pGVar5;
        pGVar6 = new GameObject[menuDatas.Length];
        this.JGDKIPGJKKE = pGVar6;
        pUVar7 = new UILabel[menuDatas.Length];
        this.KJGADODFBJE = pUVar7;
        pUVar8 = new UIButton[menuDatas.Length];
        uVar16 = 0;
        this.HFLAEKONGMJ = pUVar8;
        while (true)
        {
            if (menuDatas.Length <= (uVar16))
            {
                pUVar9 = this.GetComponent<UIButton>();
                pLVar11 = pUVar9.onClick;
                EventDelegate.Set(pLVar11, this.ClickThis);
                pTVar2 = this.transform;
                pTVar2 = pTVar2.Find("DropList/BackgroundBlack");
                pUVar9 = pTVar2.GetComponent<UIButton>();
                if ((pUVar9) != (null))
                {
                    pLVar11 = pUVar9.onClick;
                    EventDelegate.Set(pLVar11, this.ClickBackground);
                    return;
                }
            }
            var nIndex = uVar16;
            pTVar2 = this.transform;
            local_64 = uVar16;
            n = UtilityClass.StrFormat("DropList/Menu{0}", local_64);
            pTVar2 = pTVar2.Find(n);
            this_02 = pTVar2.GetComponent<UIButton>();
            pLVar11 = this_02.onClick;
            EventDelegate.Set(pLVar11, () =>
            {
                int FGNBLEPEEJI;
                MenuData[] pUVar3;

                pUVar3 = menuDatas;
                FGNBLEPEEJI = nIndex;
                this.ClickMenu(FGNBLEPEEJI, pUVar3[FGNBLEPEEJI].mCallback);
                return;
            });
            pUVar7 = this.KJGADODFBJE;
            pTVar2 = this_02.transform;
            pTVar2 = pTVar2.Find("Label");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            lVar14 = uVar16;
            pUVar7[lVar14] = pUVar3;
            pUVar7 = this.KJGADODFBJE;
            pUVar7[lVar14].text = menuDatas[lVar14].mName;
            pGVar6 = this.JGDKIPGJKKE;
            pTVar2 = this_02.transform;
            pTVar2 = pTVar2.Find("Block");
            pGVar5 = pTVar2.gameObject;
            pGVar6[lVar14] = pGVar5;
            pGVar6 = this.JGDKIPGJKKE;
            pGVar5 = pGVar6[lVar14].gameObject;
            this_03 = pGVar5.GetComponent<BoxCollider>();
            if ((this_03) == (null))
            {
                break;
            }
            this_03.enabled = false;
            pUVar8 = this.HFLAEKONGMJ;
            // this Inlined function seems off.
            //var lVar13 = Inlined.FUN_00c5b994(this_02, pUVar8.klass._0.element_class);
            pUVar8[lVar14] = this_02;
            pGVar6 = this.JGDKIPGJKKE;
            pTVar2 = pGVar6[lVar14].transform;
            pTVar2 = pTVar2.Find("Label");
            bVar1 = pTVar2 != null;
            if (bVar1)
            {
                pUVar3 = pTVar2.GetComponent<UILabel>();
                pUVar3.text = menuDatas[lVar14].mName;
            }
            uVar16 = (uVar16) + (1);
        }
    }

    public void ClickBackground()
    {
        GameObject BGPFPBHEKJL;

        BGPFPBHEKJL = this.AEIKNLPACNK.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }

    public void ClickThis()
    {
        GameObject pGVar1;
        uint uVar3;
        GameObject[] pGVar4;

        pGVar1 = this.AEIKNLPACNK.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, true);
        uVar3 = 0;
        while (true)
        {
            pGVar4 = this.JGDKIPGJKKE;
            if ((pGVar4.Length) <= (uVar3))
            {
                break;
            }
            pGVar1 = pGVar4[uVar3];
            UtilityClass.SetActiveSafe(pGVar1, false);
            uVar3 = (uVar3) + (1);
        }
        pGVar1 = pGVar4[this.GBOGIEMEFPO];
        UtilityClass.SetActiveSafe(pGVar1, true);
        return;
    }

    public void SetState(int IDMNGAEOCBB)
    {
        List<EventDelegate> GKMEFHBPPKM;
        UIButton[] pUVar2;

        if ((this.HFLAEKONGMJ.Length) <= (IDMNGAEOCBB))
        {
            return;
        }
        pUVar2 = this.HFLAEKONGMJ;
        GKMEFHBPPKM = pUVar2[IDMNGAEOCBB].onClick;
        EventDelegate.Execute(GKMEFHBPPKM);
        return;
    }

    public void ClickMenu(int FGNBLEPEEJI, Action CLMJEMIFADL)
    {
        string LNENGBAHBKI;
        GameObject BGPFPBHEKJL;
        UILabel this_00;
        UILabel[] pUVar2;

        if ((CLMJEMIFADL) != (null))
        {
            CLMJEMIFADL.Invoke();
        }
        pUVar2 = this.KJGADODFBJE;
        this_00 = this.CJJNNELDLNO;
        this.GBOGIEMEFPO = FGNBLEPEEJI;
        LNENGBAHBKI = pUVar2[FGNBLEPEEJI].text;
        this_00.text = LNENGBAHBKI;
        BGPFPBHEKJL = this.AEIKNLPACNK.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
        return;
    }
}