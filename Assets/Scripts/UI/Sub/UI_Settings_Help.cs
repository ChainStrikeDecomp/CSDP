using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Settings_Help : BaseSubUI
{
    private UITable AKEFAOBMOBO;
    private Dictionary<int, ButtonSlot> FDPMPJIDIJN;
    private UIPanel DIPAEFNKOJG;
    private float NIGIPOFIOOH;
    private Action ICEOKCMKBKM;
    private ButtonSlot GEDPAJLAIJM;

    private class ButtonSlot : MonoBehaviour
    {
        private UILabel PLDKKHCGNEL;
        private UITable ODAMIKCNFEE;
        private GameObject CJNGHJODPOM;
        private UIToggle MIKBNPOEIEL;
        public float LKKJGOKPEGI;
        public float LIDJFKEBMGE;
        private GameObject[] HIJFIMFOGDD;
        private GameObject[] EGNPAEIIFJO;
        private GameObject[] MFJCLFCMKKJ;
        private GameObject[] GGKFPPENNDG;

        public void Awake()
        {
            int iVar1;
            Transform pTVar2;
            UILabel pUVar3;
            UITable pUVar4;
            GameObject pGVar5;
            GameObject[] pGVar6;
            StringBuilder this_00;
            StringBuilder this_01;
            StringBuilder this_02;
            StringBuilder this_03;
            string pSVar8;
            UIToggle pUVar11;
            int iVar12;
            int lVar13;
            int uVar14;
            int iStack_70;
            int iStack_6c;
            int iStack_68;
            int iStack_64;

            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Label");
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.PLDKKHCGNEL = pUVar3;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Grid/Back");
            pUVar4 = pTVar2.GetComponent<UITable>();
            this.ODAMIKCNFEE = pUVar4;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Grid/Back");
            pGVar5 = pTVar2.gameObject;
            this.CJNGHJODPOM = pGVar5;
            pGVar6 = new GameObject[5];
            this.HIJFIMFOGDD = pGVar6;
            pGVar6 = new GameObject[5];
            this.EGNPAEIIFJO = pGVar6;
            pGVar6 = new GameObject[5];
            this.MFJCLFCMKKJ = pGVar6;
            pGVar6 = new GameObject[5];
            this.GGKFPPENNDG = pGVar6;
            this_00 = new();
            this_01 = new();
            this_02 = new();
            this_03 = new();
            lVar13 = 4;
            while (true)
            {
                iVar1 = this_00.Length;
                this_00.Remove(0, iVar1);
                iVar1 = this_01.Length;
                this_01.Remove(0, iVar1);
                iVar1 = this_02.Length;
                this_02.Remove(0, iVar1);
                iVar1 = this_03.Length;
                this_03.Remove(0, iVar1);
                iVar12 = (lVar13) + (-(3));
                iStack_64 = iVar12;
                this_00.AppendFormat("Grid/Back/Sprite_{0}", iStack_64);
                iStack_68 = iVar12;
                this_01.AppendFormat("Grid/Back/List_Text_Bg_{0}", iStack_68);
                iStack_6c = iVar12;
                this_02.AppendFormat("Grid/Back/Label_Contents_{0}", iStack_6c);
                iStack_70 = iVar12;
                this_03.AppendFormat("Grid/Back/Custom_Pos_{0}", iStack_70);
                pGVar6 = this.HIJFIMFOGDD;
                pTVar2 = this.transform;
                pSVar8 = this_00.ToString();
                pTVar2 = pTVar2.Find(pSVar8);
                pGVar5 = pTVar2.gameObject;
                uVar14 = (lVar13) - (4);
                pGVar6[(lVar13) + (-(4))] = pGVar5;
                pGVar6 = this.EGNPAEIIFJO;
                pTVar2 = this.transform;
                pSVar8 = this_01.ToString();
                pTVar2 = pTVar2.Find(pSVar8);
                pGVar5 = pTVar2.gameObject;
                pGVar6[(lVar13) + (-(4))] = pGVar5;
                pGVar6 = this.MFJCLFCMKKJ;
                pTVar2 = this.transform;
                pSVar8 = this_02.ToString();
                pTVar2 = pTVar2.Find(pSVar8);
                pGVar5 = pTVar2.gameObject;
                pGVar6[(lVar13) + (-(4))] = pGVar5;
                pGVar6 = this.GGKFPPENNDG;
                pTVar2 = this.transform;
                pSVar8 = this_03.ToString();
                pTVar2 = pTVar2.Find(pSVar8);
                pGVar5 = pTVar2.gameObject;
                pGVar6[(lVar13) + (-(4))] = pGVar5;
                lVar13 = (lVar13) + (1);
                if ((lVar13) == (9))
                {
                    pUVar11 = this.GetComponent<UIToggle>();
                    this.MIKBNPOEIEL = pUVar11;
                    return;
                }
            }
        }

        public void OnDestroy()
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Help_Direction);
            return;
        }

        public void SetEnableToggle()
        {
            this.MIKBNPOEIEL.value = true;
            return;
        }

        public void Init(HelpStr FHHJKAKFHGM, Action MEFKOMIDNNN)
        {
            Vector3 value;
            bool bVar2;
            UILabel pUVar4;
            UIManager this_01;
            UI_Settings_Help_Direction this_02;
            Transform pTVar5;
            Transform value_00;
            UISprite this_03;
            UIAtlas LNENGBAHBKI;
            BoxCollider pUVar6;
            BoxCollider this_04;
            List<EventDelegate> GKMEFHBPPKM;
            UITable pUVar7;
            InnerHelpStr[] pGVar8;
            GameObject[] pGVar9;
            GameObject pGVar10;
            string pSVar11;
            ulong uVar12;
            long lVar13;
            float fVar16;
            float fVar24;
            Vector3 VVar25;
            Vector3 VVar26;
            Vector3 local_a0;
            Vector3 local_90;

            var clickToggle = MEFKOMIDNNN;
            this.PLDKKHCGNEL.text = FHHJKAKFHGM.mHelpTitleDescription;
            uVar12 = 0;
            fVar24 = 0.0f;
            lVar13 = 0;
            do
            {
                pGVar8 = FHHJKAKFHGM.mInnerDataArray;
                bVar2 = string.IsNullOrEmpty(pGVar8[lVar13].mSubTitleDescriptionStr);
                if (bVar2)
                {
                    pGVar9 = this.EGNPAEIIFJO;
                    pGVar10 = pGVar9[uVar12];
                    UtilityClass.SetActiveSafe(pGVar10, false);
                    pGVar9 = this.MFJCLFCMKKJ;
                    UtilityClass.SetActiveSafe(pGVar9[uVar12], false);
                }
                else
                {
                    pGVar8 = FHHJKAKFHGM.mInnerDataArray;
                    bVar2 = string.IsNullOrEmpty(pGVar8[lVar13].mDescritionStr);
                    if (bVar2)
                    {
                        pGVar9 = this.EGNPAEIIFJO;
                        pGVar10 = pGVar9[uVar12];
                        UtilityClass.SetActiveSafe(pGVar10, false);
                        pGVar9 = this.MFJCLFCMKKJ;
                        UtilityClass.SetActiveSafe(pGVar9[uVar12], false);
                    }
                    else
                    {
                        pGVar9 = this.EGNPAEIIFJO;
                        pTVar5 = pGVar9[uVar12].transform;
                        pTVar5 = pTVar5.Find("Label_Title");
                        pUVar4 = pTVar5.GetComponent<UILabel>();
                        pGVar8 = FHHJKAKFHGM.mInnerDataArray;
                        pUVar4.text = pGVar8[lVar13].mSubTitleDescriptionStr;
                        pGVar9 = this.MFJCLFCMKKJ;
                        pUVar4 = pGVar9[uVar12].GetComponent<UILabel>();
                        pGVar8 = FHHJKAKFHGM.mInnerDataArray;
                        pUVar4.text = pGVar8[lVar13].mDescritionStr;
                        pGVar9 = this.EGNPAEIIFJO;
                        pUVar6 = pGVar9[uVar12].GetComponent<BoxCollider>();
                        VVar26 = pUVar6.size;
                        pGVar9 = this.MFJCLFCMKKJ;
                        pUVar6 = pGVar9[uVar12].GetComponent<BoxCollider>();
                        VVar25 = pUVar6.size;
                        pUVar7 = this.ODAMIKCNFEE;
                        fVar24 = (fVar24) + ((VVar26.y) + ((VVar25.y) + ((pUVar7.padding.y) + (pUVar7.padding.y))));
                    }
                }
                pGVar8 = FHHJKAKFHGM.mInnerDataArray;
                bVar2 = string.IsNullOrEmpty(pGVar8[lVar13].mAtlasStr);
                if (bVar2)
                {
                    pGVar9 = this.HIJFIMFOGDD;
                    pGVar10 = pGVar9[uVar12];
                    UtilityClass.SetActiveSafe(pGVar10, false);
                    fVar24 = (fVar24) + (this.ODAMIKCNFEE.padding.y);
                }
                else
                {
                    pGVar8 = FHHJKAKFHGM.mInnerDataArray;
                    bVar2 = string.IsNullOrEmpty(pGVar8[lVar13].mSpriteStr);
                    if (bVar2)
                    {
                        pGVar9 = this.HIJFIMFOGDD;
                        pGVar10 = pGVar9[uVar12];
                        UtilityClass.SetActiveSafe(pGVar10, false);
                        fVar24 = (fVar24) + (this.ODAMIKCNFEE.padding.y);
                    }
                    else
                    {
                        pGVar8 = FHHJKAKFHGM.mInnerDataArray;
                        pSVar11 = pGVar8[lVar13].mSpriteStr;
                        bVar2 = pSVar11.Equals("help-07");
                        if (bVar2)
                        {
                            this_01 = UIManager.Instance;
                            this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help_Direction) as UI_Settings_Help_Direction;
                            pTVar5 = this_02.transform;
                            pGVar9 = this.GGKFPPENNDG;
                            value_00 = pGVar9[uVar12].transform;
                            pTVar5.parent = value_00;
                            pTVar5 = this_02.transform;
                            VVar26 = Vector3.one;
                            pTVar5.localScale = VVar26;
                            pTVar5 = this_02.transform;
                            VVar26 = Vector3.zero;
                            pTVar5.localPosition = VVar26;
                            pGVar9 = this.HIJFIMFOGDD;
                            pGVar10 = pGVar9[uVar12];
                        }
                        else
                        {
                            pGVar9 = this.HIJFIMFOGDD;
                            this_03 = pGVar9[uVar12].GetComponent<UISprite>();
                            pGVar8 = FHHJKAKFHGM.mInnerDataArray;
                            pSVar11 = pGVar8[lVar13].mAtlasStr;
                            LNENGBAHBKI = UIUtilityClass.LoadAtlas(pSVar11);
                            this_03.atlas = LNENGBAHBKI;
                            pGVar8 = FHHJKAKFHGM.mInnerDataArray;
                            this_03.spriteName = pGVar8[lVar13].mSpriteStr;
                            this_03.keepAspectRatio = 0;
                            this_03.MakePixelPerfect();
                            this_03.keepAspectRatio = UIWidget.AspectRatioSource.BasedOnWidth;
                            this_03.width = 0x290;
                            pGVar9 = this.HIJFIMFOGDD;
                            pUVar6 = pGVar9[uVar12].GetComponent<BoxCollider>();
                            VVar26 = pUVar6.size;
                            pGVar9 = this.GGKFPPENNDG;
                            pGVar10 = pGVar9[uVar12];
                            fVar24 = (fVar24) + (VVar26.y);
                        }
                        UtilityClass.SetActiveSafe(pGVar10, false);
                    }
                }
                uVar12 = (uVar12) + (1);
                lVar13 = (lVar13) + (1);
                if ((uVar12) == (5))
                {
                    pGVar10 = this.CJNGHJODPOM.gameObject;
                    pUVar6 = pGVar10.GetComponent<BoxCollider>();
                    pGVar10 = this.CJNGHJODPOM.gameObject;
                    this_04 = pGVar10.GetComponent<BoxCollider>();
                    VVar26 = pUVar6.size;
                    VVar25.x = VVar26.x;
                    VVar26 = pUVar6.size;
                    VVar25.z = VVar26.z;
                    VVar25.y = fVar24;
                    local_90 = new(VVar25.x, VVar25.y, VVar25.z);
                    VVar26.z = local_90.z;
                    VVar26.x = local_90.x;
                    VVar26.y = local_90.y;
                    this_04.size = VVar26;
                    pGVar10 = this.CJNGHJODPOM.gameObject;
                    pUVar6 = pGVar10.GetComponent<BoxCollider>();
                    local_a0 = new(0, (fVar24) * (-(0.5f)), 0);
                    value.y = local_a0.y;
                    value.x = local_a0.x;
                    value.z = local_a0.z;
                    fVar16 = local_a0.y;
                    pUVar6.center = value;
                    this.LIDJFKEBMGE = fVar24;
                    pGVar10 = this.MIKBNPOEIEL.gameObject;
                    var pUVar6_1 = pGVar10.GetComponent<UIWidget>();
                    pUVar7 = this.ODAMIKCNFEE;
                    this.LKKJGOKPEGI = pUVar6_1.localSize.y;
                    pUVar7.Reposition();
                    pGVar10 = this.CJNGHJODPOM;
                    UtilityClass.SetActiveSafe(pGVar10, false);
                    GKMEFHBPPKM = this.MIKBNPOEIEL.onChange;
                    EventDelegate.Add(GKMEFHBPPKM, () => clickToggle.Invoke());
                    return;
                }
            } while (true);
        }

        public bool IsToggled()
        {
            bool bVar1;
            bVar1 = this.MIKBNPOEIEL.value;
            return bVar1;
        }

        public void ToggleButton(bool KFANMCOGEGM)
        {
            bool LNENGBAHBKI;
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.CJNGHJODPOM;
            if (KFANMCOGEGM)
            {
                LNENGBAHBKI = true;
            }
            else
            {
                LNENGBAHBKI = false;
            }
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, LNENGBAHBKI);
            return;
        }

    }

    public new void OnDestroy()
    {
        this.FDPMPJIDIJN.Clear();
        if ((this.ICEOKCMKBKM) != (null))
        {
            this.ICEOKCMKBKM.Invoke();
            return;
        }
        return;
    }

    public void Init(int MONNNIMCBIJ, bool MHBLODGLLFL, Action PJHADGLDCNE)
    {
        int iVar1;
        int iVar2;
        Transform pTVar3;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        UITable pUVar7;
        UIPanel pUVar8;
        GameObject original;
        Dictionary<int, HelpStr> this_00;
        StringBuilder this_01;
        GameObject this_02;
        ButtonSlot this_03;
        Transform value;
        bool uVar9;
        UITable pUVar10;
        List<EventDelegate> GKMEFHBPPKM;
        Dictionary<int, ButtonSlot> this_06;
        Vector3 VVar12;
        Quaternion value_00;
        int local_204;

        this.ICEOKCMKBKM = PJHADGLDCNE;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Title/Label_Title");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("lobby_0018");
        pUVar4.text = pSVar6;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Scroll/Grid");
        pUVar7 = pTVar3.GetComponent<UITable>();
        this.AKEFAOBMOBO = pUVar7;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Scroll");
        pUVar8 = pTVar3.GetComponent<UIPanel>();
        this.DIPAEFNKOJG = pUVar8;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Scroll/Grid_Btn_List/Toggle_List01");
        original = pTVar3.gameObject;
        pTVar3 = this.DIPAEFNKOJG.transform;
        VVar12 = pTVar3.localPosition;
        this.NIGIPOFIOOH = VVar12.y;
        pTVar5 = TableManager.Instance;
        this_00 = pTVar5.GetHelpDictionary();
        var local_178 = this_00.GetEnumerator();
        var auStack_c8 = local_178;
        this_01 = new();
        local_204 = 1;
        while (true)
        {
            uVar9 = auStack_c8.MoveNext();
            if (uVar9)
            {
                if (MHBLODGLLFL)
                {
                    var local_178_1 = auStack_c8.Current;
                    var local_120 = local_178_1;
                    var local_200_1 = local_120.Value;
                    if ((local_200_1.mBattle_hide) == (0))
                    {
                        iVar1 = this_01.Length;
                        this_01.Remove(0, iVar1);
                        var local_17c = local_204;
                        this_01.AppendFormat("Toggle_List0{0}", local_17c);
                        this_02 = GameObject.Instantiate<GameObject>(original);
                        pSVar6 = this_01.ToString();
                        this_02.name = pSVar6;
                        this_03 = this_02.AddComponent<ButtonSlot>();
                        pTVar3 = this_02.transform;
                        value = this.AKEFAOBMOBO.transform;
                        pTVar3.parent = value;
                        pTVar3 = this_02.transform;
                        VVar12 = Vector3.zero;
                        pTVar3.localPosition = VVar12;
                        pTVar3 = this_02.transform;
                        VVar12 = Vector3.zero;
                        value_00 = Quaternion.Euler(VVar12);
                        pTVar3.localRotation = value_00;
                        pTVar3 = this_02.transform;
                        VVar12 = Vector3.one;
                        pTVar3.localScale = VVar12;
                        local_178_1 = auStack_c8.Current;
                        local_120 = local_178_1;
                        var local_1a8 = local_120.Value;
                        local_204 = (local_204) + (1);
                        var local_1d0 = local_1a8;
                        this_03.Init(local_1d0, this.ClickToggle);
                        this_06 = this.FDPMPJIDIJN;
                        var local_200_2 = auStack_c8.Current;
                        local_120 = local_200_2;
                        iVar1 = local_120.Key;
                        this_06.Add(iVar1, this_03);
                    }
                }
                else
                {
                    iVar1 = this_01.Length;
                    this_01.Remove(0, iVar1);
                    var local_17c = local_204;
                    this_01.AppendFormat("Toggle_List0{0}", local_17c);
                    this_02 = GameObject.Instantiate<GameObject>(original);
                    pSVar6 = this_01.ToString();
                    this_02.name = pSVar6;
                    this_03 = this_02.AddComponent<ButtonSlot>();
                    pTVar3 = this_02.transform;
                    value = this.AKEFAOBMOBO.transform;
                    pTVar3.parent = value;
                    pTVar3 = this_02.transform;
                    VVar12 = Vector3.zero;
                    pTVar3.localPosition = VVar12;
                    pTVar3 = this_02.transform;
                    VVar12 = Vector3.zero;
                    value_00 = Quaternion.Euler(VVar12);
                    pTVar3.localRotation = value_00;
                    pTVar3 = this_02.transform;
                    VVar12 = Vector3.one;
                    pTVar3.localScale = VVar12;
                    var local_178_1 = auStack_c8.Current;
                    var local_120 = local_178_1;
                    var local_1a8 = local_120.Value;
                    local_204 = (local_204) + (1);
                    var local_1d0 = local_1a8;
                    this_03.Init(local_1d0, this.ClickToggle);
                    this_06 = this.FDPMPJIDIJN;
                    var local_200_2 = auStack_c8.Current;
                    local_120 = local_200_2;
                    iVar1 = local_120.Key;
                    this_06.Add(iVar1, this_03);
                }
            }
            else
            {
                break;
            }
        }
        UtilityClass.SetActiveSafe(original, false);
        pUVar10 = this.AKEFAOBMOBO;
        pUVar10.Reposition();
        var local_f0 = this.FDPMPJIDIJN.GetEnumerator();
        do
        {
            uVar9 = local_f0.MoveNext();
            if (!uVar9)
            {
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Btn_Ok");
                var pUVar7_2 = pTVar3.GetComponent<UIButton>();
                GKMEFHBPPKM = pUVar7_2.onClick;
                EventDelegate.Add(GKMEFHBPPKM, () =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Help);
                    return;
                });
                pTVar3 = pUVar7_2.transform;
                pTVar3 = pTVar3.Find("Label");
                pUVar4 = pTVar3.GetComponent<UILabel>();
                pTVar5 = TableManager.Instance;
                pSVar6 = pTVar5.GetDescription("common0001");
                pUVar4.text = pSVar6;
                return;
            }
            var local_130_1 = local_f0.Current;
            iVar2 = local_130_1.Key;
        } while ((iVar2) != (MONNNIMCBIJ));
        var local_130 = local_f0.Current;
        local_130.Value.SetEnableToggle();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Btn_Ok");
        var pUVar7_1 = pTVar3.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar7_1.onClick;
        EventDelegate.Add(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Settings_Help);
            return;
        });
        pTVar3 = pUVar7_1.transform;
        pTVar3 = pTVar3.Find("Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common0001");
        pUVar4.text = pSVar6;
        return;
    }

    public UI_Settings_Help()
    {
        Dictionary<int, ButtonSlot> this_00;

        this_00 = new();
        this.FDPMPJIDIJN = this_00;
    }

    public void ClickToggle()
    {
        bool bVar1;
        bool bVar2;
        ButtonSlot pUVar3;
        IEnumerator routine;

        var auStack_78 = this.FDPMPJIDIJN.GetEnumerator();
        var auVar4 = auStack_78.MoveNext();
        if (!auVar4)
        {
            this.RepositionTable();
            pUVar3 = this.GEDPAJLAIJM;
            bVar2 = pUVar3 != null;
            if (!(bVar2))
            {
                return;
            }
        }
        else
        {
            bVar2 = true;
            do
            {
                while (true)
                {
                    var auStack_88 = auStack_78.Current;
                    var auVar4_1 = auStack_88.Value;
                    bVar1 = auVar4_1.IsToggled();
                    auStack_88 = auStack_78.Current;
                    pUVar3 = auStack_88.Value;
                    if (bVar1)
                    {
                        break;
                    }
                    pUVar3.ToggleButton(false);
                    auVar4 = auStack_78.MoveNext();
                    if (!auVar4)
                    {
                        this.RepositionTable();
                        if (!(bVar2))
                        {
                            routine = this.AutoSlotFocusing();
                            this.StartCoroutine(routine);
                            return;
                        }
                        pUVar3 = this.GEDPAJLAIJM;
                        bVar2 = pUVar3 != null;
                        if (!(bVar2))
                        {
                            return;
                        }
                        routine = this.AutoSlotFocusing();
                        this.StartCoroutine(routine);
                        return;
                    }
                }
                pUVar3.ToggleButton(true);
                var auStack_88_1 = auStack_78.Current;
                pUVar3 = auStack_88_1.Value;
                this.GEDPAJLAIJM = pUVar3;
                auVar4 = auStack_78.MoveNext();
                bVar2 = false;
            } while (auVar4);
            this.RepositionTable();
        }
        routine = this.AutoSlotFocusing();
        this.StartCoroutine(routine);
        return;
    }

    public IEnumerator AutoSlotFocusing()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        Vector3 AOBHAHKJLNJ;
        bool bVar2;
        bool uVar3;
        ButtonSlot x;
        float lVar4;
        GameObject KPABBBGBLAP;
        ButtonSlot y;
        UI_Settings_Help pUVar5;
        float fVar6;
        Vector3 VStack_98;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                pUVar5 = this;
                DKPPOLODFOJ = -(1);
                var auStack_78 = pUVar5.FDPMPJIDIJN.GetEnumerator();
                uVar3 = auStack_78.MoveNext();
                fVar6 = 0.0f;
                if (uVar3)
                {
                    fVar6 = 0.0f;
                    do
                    {
                        var auStack_88 = auStack_78.Current;
                        var auVar7 = auStack_88.Value;
                        bVar2 = auVar7.IsToggled();
                        if (bVar2)
                        {
                            break;
                        }
                        auStack_88 = auStack_78.Current;
                        x = auStack_88.Value;
                        y = pUVar5.GEDPAJLAIJM;
                        bVar2 = x == y;
                        if (bVar2)
                        {
                            pUVar5.GEDPAJLAIJM = null;
                            break;
                        }
                        auStack_88 = auStack_78.Current;
                        lVar4 = auStack_88.Value.LKKJGOKPEGI;
                        fVar6 = (fVar6) + (lVar4 + (pUVar5.AKEFAOBMOBO.padding.y));
                        uVar3 = auStack_78.MoveNext();
                    } while (uVar3);
                }
                KPABBBGBLAP = pUVar5.DIPAEFNKOJG.gameObject;
                VStack_98 = new(0, (fVar6) + (pUVar5.NIGIPOFIOOH), 0);
                AOBHAHKJLNJ.z = VStack_98.z;
                AOBHAHKJLNJ.x = VStack_98.x;
                AOBHAHKJLNJ.y = VStack_98.y;
                SpringPanel.Begin(KPABBBGBLAP, AOBHAHKJLNJ, 1000.0f);
            }
            else if (DKPPOLODFOJ == 0)
            {
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public void RepositionTable()
    {
        IEnumerator routine;
        UITable pUVar1;

        pUVar1 = this.AKEFAOBMOBO;
        pUVar1.Reposition();
        routine = this.ScrollItemSizeCheck();
        this.StartCoroutine(routine);
        return;
    }

    public IEnumerator ScrollItemSizeCheck()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar3;
        bool uVar4;
        ButtonSlot lVar5;
        UIScrollView pUVar6;
        GameObject KPABBBGBLAP;
        UI_Settings_Help pUVar7;
        float fVar9;
        float fVar10;

        while (true)
        {
            if ((DKPPOLODFOJ) != (1))
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            pUVar7 = this;
            DKPPOLODFOJ = -(1);
            var auStack_b8 = pUVar7.FDPMPJIDIJN.GetEnumerator();
            var pDStack_80 = auStack_b8;
            uVar4 = pDStack_80.MoveNext();
            fVar9 = 0;
            fVar10 = 0.0f;
            if (uVar4)
            {
                fVar10 = 0.0f;
                do
                {
                    var auStack_90 = pDStack_80.Current;
                    lVar5 = auStack_90.Value;
                    fVar9 = lVar5.LKKJGOKPEGI;
                    auStack_90 = pDStack_80.Current;
                    var auVar11 = auStack_90.Value;
                    fVar10 = (fVar10) + (fVar9);
                    bVar3 = auVar11.IsToggled();
                    if (bVar3)
                    {
                        auStack_90 = pDStack_80.Current;
                        lVar5 = auStack_90.Value;
                        fVar10 = (fVar10) + lVar5.LIDJFKEBMGE;
                    }
                    uVar4 = pDStack_80.MoveNext();
                } while (uVar4);
            }
            pUVar7.DIPAEFNKOJG.GetViewSize();
            pUVar6 = pUVar7.DIPAEFNKOJG.GetComponent<UIScrollView>();
            if ((fVar9) <= (fVar10))
            {
                bVar3 = pUVar6 != null;
                if (!(bVar3))
                {
                    if ((pUVar7.DIPAEFNKOJG) != (null))
                    {
                        KPABBBGBLAP = pUVar7.DIPAEFNKOJG.gameObject;
                        var auStack_b8_1 = new Vector3(0, pUVar7.NIGIPOFIOOH, 0);
                        SpringPanel.Begin(KPABBBGBLAP, auStack_b8_1, 1000.0f);
                        yield break;
                    }
                }
                pUVar6 = pUVar7.DIPAEFNKOJG.GetComponent<UIScrollView>();
                bVar3 = true;
            }
            else
            {
                bVar3 = pUVar6 != null;
                if (!(bVar3))
                {
                    if ((pUVar7.DIPAEFNKOJG) != (null))
                    {
                        KPABBBGBLAP = pUVar7.DIPAEFNKOJG.gameObject;
                        var auStack_b8_1 = new Vector3(0, pUVar7.NIGIPOFIOOH, 0);
                        SpringPanel.Begin(KPABBBGBLAP, auStack_b8_1, 1000.0f);
                        yield break;
                    }
                }
                pUVar6 = pUVar7.DIPAEFNKOJG.GetComponent<UIScrollView>();
                bVar3 = false;
            }
            pUVar6.enabled = bVar3;
            if ((pUVar7.DIPAEFNKOJG) != (null))
            {
                KPABBBGBLAP = pUVar7.DIPAEFNKOJG.gameObject;
                var auStack_b8_1 = new Vector3(0, pUVar7.NIGIPOFIOOH, 0);
                SpringPanel.Begin(KPABBBGBLAP, auStack_b8_1, 1000.0f);
                yield break;
            }
        }
    }
}