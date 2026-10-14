using System;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

[CanBack]
public class UI_Dungeon_Evolution_MaterialPopup : BaseSubUI
{
    private UIButton NFILMAPLOJP;
    private GameObject AEIKNLPACNK;
    private GameObject GEKPKFMEDJL;
    private GameObject APMOJHFCDNK;
    private Transform GDMMCJBOOBK;
    private UIGrid GIIJLEGBJJI;
    private UISprite KKNLALIODLO;
    private UILabel NNFDPFBJEBI;
    private GameDefine.ChapterType LNPHCMEBFEK;
    private List<DropListSlot> IKBAPMMLKFI;
    private readonly int NNIGHNJIEFA;

    private class DropListSlot : MonoBehaviour
    {
        private Transform JJMOAMBLDHO;
        private UIButton GEEBCHFPLPA;
        private GameObject AJFHKKHAJKB;
        private UILabel[] DDNLDGNMECP;
        private GameDefine.ChapterType IJJNPDEFMJL;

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
                pGVar3 = this.AJFHKKHAJKB;
                UtilityClass.SetActiveSafe(pGVar3, false);
                return;
            }
        }

        public void Set(ChapterType OMFLOJFMKNO, Action<ChapterType> JPGPDLFDICI)
        {
            string ppSVar1;
            TableManager pTVar3;
            string LNENGBAHBKI;
            string pSVar4;
            List<EventDelegate> GKMEFHBPPKM;
            UILabel[] pUVar5;
            UILabel pUVar6;

            var type = OMFLOJFMKNO;
            var setChapter = JPGPDLFDICI;
            this.IJJNPDEFMJL = OMFLOJFMKNO;
            GKMEFHBPPKM = this.GEEBCHFPLPA.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                setChapter.Invoke(type);
                return;
            });
            pUVar5 = this.DDNLDGNMECP;
            ppSVar1 = "chapter_name_0170_1";
            if (type != ChapterType.Legend_Material)
            {
                ppSVar1 = "help_161110";
            }
            pSVar4 = ppSVar1;
            pUVar6 = pUVar5[0];
            pTVar3 = TableManager.Instance;
            LNENGBAHBKI = pTVar3.GetDescription(pSVar4);
            pUVar6.text = LNENGBAHBKI;
            pUVar5 = this.DDNLDGNMECP;
            pUVar6 = pUVar5[1];
            pTVar3 = TableManager.Instance;
            pSVar4 = pTVar3.GetDescription(pSVar4);
            pUVar6.text = pSVar4;
            return;
        }

        public void SetSelectedBg(bool KFANMCOGEGM)
        {
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.AJFHKKHAJKB;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, KFANMCOGEGM);
            return;
        }
    }

    public override void Awake()
    {
        string ppSVar1;
        bool bVar2;
        Transform pTVar3;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        UIButton pUVar7;
        GameObject pGVar9;
        UISprite pUVar10;
        List<EventDelegate> pLVar11;

        base.Awake();
        pTVar3 = this.transform;
        this.LOOBBJGDEEF = pTVar3;
        pTVar3 = pTVar3.Find("Base/Title/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("guardianmanage_0103");
        pUVar4.text = pSVar6;
        pTVar3 = this.LOOBBJGDEEF.Find("Base/Btn_x");
        pUVar7 = pTVar3.GetComponent<UIButton>();
        pLVar11 = pUVar7.onClick;
        EventDelegate.Set(pLVar11, this.ClickBack);
        pTVar3 = this.LOOBBJGDEEF.Find("Btn_DropList");
        pUVar7 = pTVar3.GetComponent<UIButton>();
        pLVar11 = pUVar7.onClick;
        EventDelegate.Set(pLVar11, this.ClickDropList);
        pTVar5 = TableManager.Instance;
        bVar2 = pTVar5.IsBlockedFunctionControl("135_9_1");
        if (bVar2)
        {
            pTVar3 = this.LOOBBJGDEEF.Find("Btn_DropList");
            pGVar9 = pTVar3.gameObject;
            UtilityClass.SetActiveSafe(pGVar9, false);
        }
        pTVar3 = this.LOOBBJGDEEF.Find("Btn_DropList/DropList");
        pGVar9 = pTVar3.gameObject;
        this.AEIKNLPACNK = pGVar9;
        pTVar3 = this.LOOBBJGDEEF.Find("Btn_DropList/DropList/BackgroundBlack");
        pGVar9 = pTVar3.gameObject;
        this.GEKPKFMEDJL = pGVar9;
        pTVar3 = this.LOOBBJGDEEF.Find("Btn_DropList/DropList/Grid");
        this.GDMMCJBOOBK = pTVar3;
        var pUVar7_00 = pTVar3.GetComponent<UIGrid>();
        this.GIIJLEGBJJI = pUVar7_00;
        pTVar3 = this.LOOBBJGDEEF.Find("Btn_DropList/DropList/Slot");
        pGVar9 = pTVar3.gameObject;
        this.APMOJHFCDNK = pGVar9;
        pTVar3 = this.LOOBBJGDEEF.Find("Btn_DropList/DropList/Base");
        pUVar10 = pTVar3.GetComponent<UISprite>();
        this.KKNLALIODLO = pUVar10;
        pTVar3 = this.LOOBBJGDEEF.Find("Btn_DropList/Label");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.NNFDPFBJEBI = pUVar4;
        pGVar9 = this.APMOJHFCDNK;
        UtilityClass.SetActiveSafe(pGVar9, false);
        pUVar4 = this.NNFDPFBJEBI;
        ppSVar1 = "chapter_name_0170_1";
        if ((this.LNPHCMEBFEK) != ChapterType.Legend_Material)
        {
            ppSVar1 = "help_161110";
        }
        pSVar6 = ppSVar1;
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription(pSVar6);
        pUVar4.text = pSVar6;
        return;
    }

    public override void CustomBackFunction()
    {
        base.CustomBackFunction();
        this.ClickBack();
        return;
    }

    public UI_Dungeon_Evolution_MaterialPopup()
    {
        List<DropListSlot> this_00;

        this.LNPHCMEBFEK = ChapterType.Evolution_Material;
        this_00 = new();
        this.IKBAPMMLKFI = this_00;
        this.NNIGHNJIEFA = 7;
        return;
    }

    public void ClickBack()
    {
        UIManager pUVar1;

        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
        pUVar1 = UIManager.Instance;
        pUVar1.DeleteSubUI(UIManager.eSUB_UI.UI_Dungeon_Evolution_MaterialPopup);
        return;
    }

    public void ClickDropList()
    {
        ChapterType OMFLOJFMKNO;
        bool bVar1;
        int iVar2;
        UIButton pUVar3;
        DropListSlot this_01;
        UIGrid pUVar4;
        int iVar5;
        GameObject pGVar6;

        bVar1 = this.AEIKNLPACNK.activeSelf;
        pGVar6 = this.AEIKNLPACNK;
        UtilityClass.SetActiveSafe(pGVar6, !(bVar1));
        UtilityClass.SetActiveSafe(this.GEKPKFMEDJL, !(bVar1));
        pUVar3 = this.GEKPKFMEDJL.GetComponent<UIButton>();
        var GKMEFHBPPKM = pUVar3.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            GameObject BGPFPBHEKJL;

            BGPFPBHEKJL = this.AEIKNLPACNK;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            UtilityClass.SetActiveSafe(this.GEKPKFMEDJL, false);
            return;
        });
        if (bVar1)
        {
            return;
        }
        iVar5 = 0;
        do
        {
            OMFLOJFMKNO = ChapterType.Evolution_Material;
            if ((iVar5) != (0))
            {
                OMFLOJFMKNO = ChapterType.Legend_Material;
            }
            this.SetChapterSlot(OMFLOJFMKNO, iVar5);
            iVar5 = (iVar5) + (1);
        } while ((iVar5) != (2));
        iVar2 = this.IKBAPMMLKFI.Count;
        if ((2) < (iVar2))
        {
            iVar5 = 0;
            while (true)
            {
                iVar2 = this.IKBAPMMLKFI.Count;
                if ((iVar2) <= (iVar5))
                {
                    break;
                }
                this_01 = this.IKBAPMMLKFI[iVar5];
                pGVar6 = this_01.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, false);
                iVar5 = (iVar5) + (1);
            }
        }
        this.KKNLALIODLO.height = (((int)this.GIIJLEGBJJI.cellHeight) * (2)) + (10);
        pUVar4 = this.GIIJLEGBJJI;
        pUVar4.Reposition();
        return;
    }

    public void SetChapterSlot(ChapterType OMFLOJFMKNO, int FGNBLEPEEJI)
    {
        ChapterType OMFLOJFMKNO_00;
        int iVar1;
        DropListSlot this_01;
        GameObject pGVar2;
        string value;
        Transform pTVar3;
        GameObject pUVar4;
        Vector3 value_00;
        int iStack_54;

        var type = OMFLOJFMKNO;
        iVar1 = this.IKBAPMMLKFI.Count;
        if ((FGNBLEPEEJI) < (iVar1))
        {
            this_01 = this.IKBAPMMLKFI[FGNBLEPEEJI];
            pGVar2 = this_01.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
        }
        else
        {
            pUVar4 = this.APMOJHFCDNK;
            pUVar4 = Instantiate<GameObject>(pUVar4);
            this_01 = pUVar4.AddComponent<DropListSlot>();
            pGVar2 = this_01.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, true);
            iStack_54 = this.IKBAPMMLKFI.Count;
            value = UtilityClass.StrFormat("item_{0}", iStack_54);
            this_01.name = value;
            pTVar3 = this_01.transform;
            pTVar3.parent = this.GDMMCJBOOBK;
            pTVar3 = this_01.transform;
            value_00 = Vector3.one;
            pTVar3.localScale = value_00;
            this.IKBAPMMLKFI.Add(this_01);
        }
        OMFLOJFMKNO_00 = type;
        this_01.Set(OMFLOJFMKNO_00, (ChapterType JPJMAICOPIE) =>
        {
            GameObject pGVar1;

            pGVar1 = this.AEIKNLPACNK;
            UtilityClass.SetActiveSafe(pGVar1, false);
            pGVar1 = this.GEKPKFMEDJL;
            pGVar1 = pGVar1.gameObject;
            UtilityClass.SetActiveSafe(pGVar1, false);
            this.SetDungeonType(type);
            return;
        });
        this_01.SetSelectedBg(type == (this.LNPHCMEBFEK));
        return;
    }

    public void SetDungeonType(ChapterType OMFLOJFMKNO)
    {
        string ppSVar1;
        TableManager this_00;
        List<MaterialPopupItem> this_01;
        Transform pTVar2;
        UISprite pUVar3;
        UILabel pUVar4;
        UILabel pUVar5;
        UIEventTrigger pUVar6;
        MaterialPopupItem FPFPKMALOOM;
        int CLIIBHNPNHP;
        int iVar8;
        UILabel pUVar10;
        int iVar11;
        string pSVar12;
        List<EventDelegate> pLVar13;
        Transform pTVar14;
        int iVar16;
        MaterialPopupItem GStack_150;
        MaterialPopupItem GStack_130;
        MaterialPopupItem GStack_110;
        MaterialPopupItem GStack_f0;
        MaterialPopupItem GStack_d0;
        MaterialPopupItem GStack_b0;
        int iStack_84;
        MaterialPopupItem GStack_80;

        this.LNPHCMEBFEK = OMFLOJFMKNO;
        pUVar10 = this.NNFDPFBJEBI;
        ppSVar1 = "chapter_name_0170_1";
        if ((OMFLOJFMKNO) != (ChapterType.Legend_Material))
        {
            ppSVar1 = "help_161110";
        }
        pSVar12 = ppSVar1;
        this_00 = TableManager.Instance;
        pSVar12 = this_00.GetDescription(pSVar12);
        pUVar10.text = pSVar12;
        this_01 = new();
        if ((0) < (this.NNIGHNJIEFA))
        {
            iVar16 = 1;
            iVar11 = 8000;
            do
            {
                pTVar14 = this.LOOBBJGDEEF;
                iStack_84 = iVar16;
                pSVar12 = UtilityClass.StrFormat("Base/List/Grid/Item{0}", iStack_84);
                pTVar14 = pTVar14.Find(pSVar12);
                pTVar2 = pTVar14.Find("Slot/Icon");
                pUVar3 = pTVar2.GetComponent<UISprite>();
                pTVar2 = pTVar14.Find("UI_Dungeon_Evolution_MaterialPopup_Label_Name/UI_Dungeon_Evolution_MaterialPopup_Label_Quantity");
                pUVar10 = pTVar2.GetComponent<UILabel>();
                pTVar2 = pTVar14.Find("UI_Dungeon_Evolution_MaterialPopup_Label_Name/UI_Dungeon_Evolution_MaterialPopup_Label_Count");
                pUVar4 = pTVar2.GetComponent<UILabel>();
                pTVar2 = pTVar14.Find("UI_Dungeon_Evolution_MaterialPopup_Label_Name");
                pUVar5 = pTVar2.GetComponent<UILabel>();
                GStack_80.mSpIcon = pUVar3;
                GStack_80.mLbName = pUVar5;
                GStack_80.mLbMaterialText = pUVar10;
                GStack_80.mLbMaterialCount = pUVar4;
                this_01.Add(GStack_80);
                var selectedItemId = 0;
                if ((this.LNPHCMEBFEK) == ChapterType.Evolution_Material)
                {
                    if ((iVar16) == (1))
                    {
                        iVar8 = 1000;
                    }
                    else if (iVar16 == 7)
                    {
                        iVar8 = 2000;
                    }
                    else
                    {
                        iVar8 = ((iVar16) * (100)) + (0x76c);
                    }
                }
                else if (iVar16 == 1)
                {
                    iVar8 = 0x2198;
                }
                else
                {
                    iVar8 = iVar11;
                    if ((iVar16) == (7))
                    {
                        iVar8 = 8000;
                    }
                }
                selectedItemId = iVar8;
                pTVar2 = pTVar14.Find("Slot");
                pUVar6 = pTVar2.GetComponent<UIEventTrigger>();
                pTVar14 = pTVar14.Find("Slot/TooltipPos");
                var tooltipPos = pTVar14;
                pLVar13 = pUVar6.onPress;
                EventDelegate.Set(pLVar13, () =>
                {
                    bool bVar2;
                    UIManager pUVar3;
                    UI_Popup_Material_Tooltip this_00;
                    TableManager this_01;
                    ItemTableStr GStack_90;

                    pUVar3 = UIManager.Instance;
                    this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                    bVar2 = this_00 == null;
                    if (bVar2)
                    {
                        pUVar3 = UIManager.Instance;
                        this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                    }
                    this_01 = TableManager.Instance;
                    if ((this_01) != (null))
                    {
                        GStack_90 = this_01.GetItemInfo(selectedItemId);
                        if ((this_00) != (null))
                        {
                            this_00.Set_1(tooltipPos, GStack_90.mNameStr, GStack_90.mDescriptionStr);
                            return;
                        }
                    }
                });
                EventDelegate.Set(pUVar6.onDragOver, () =>
                {
                    bool bVar2;
                    UIManager pUVar3;
                    UI_Popup_Material_Tooltip this_00;
                    TableManager this_01;
                    ItemTableStr GStack_90;

                    pUVar3 = UIManager.Instance;
                    this_00 = pUVar3.GetSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                    bVar2 = this_00 == null;
                    if (bVar2)
                    {
                        pUVar3 = UIManager.Instance;
                        this_00 = pUVar3.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip) as UI_Popup_Material_Tooltip;
                    }
                    this_01 = TableManager.Instance;
                    if ((this_01) != (null))
                    {
                        GStack_90 = this_01.GetItemInfo(selectedItemId);
                        if ((this_00) != (null))
                        {
                            this_00.Set_1(tooltipPos, GStack_90.mNameStr, GStack_90.mDescriptionStr);
                            return;
                        }
                    }
                });
                pLVar13 = pUVar6.onRelease;
                EventDelegate.Set(pLVar13, () =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                    return;
                });
                pLVar13 = pUVar6.onDragOut;
                EventDelegate.Set(pLVar13, () =>
                {
                    UIManager this_00;

                    this_00 = UIManager.Instance;
                    this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Popup_Material_Tooltip);
                    return;
                });
                iVar16 = (iVar16) + (1);
                iVar11 = (iVar11) + (100);
            } while ((iVar16) <= (this.NNIGHNJIEFA));
        }
        if ((this.LNPHCMEBFEK) == ChapterType.Evolution_Material)
        {
            GStack_80 = this_01[0];
            GStack_b0.mLbName = GStack_80.mLbName;
            GStack_b0.mSpIcon = GStack_80.mSpIcon;
            GStack_b0.mLbMaterialCount = GStack_80.mLbMaterialCount;
            GStack_b0.mLbMaterialText = GStack_80.mLbMaterialText;
            UIUtilityClass.ShowMaterialPopupItem(GStack_b0, 1000, false);
            iVar16 = 1;
            iVar11 = 0x834;
            while (true)
            {
                if ((5) < (iVar16))
                {
                    break;
                }
                GStack_80 = this_01[iVar16];
                GStack_d0.mLbName = GStack_80.mLbName;
                GStack_d0.mSpIcon = GStack_80.mSpIcon;
                GStack_d0.mLbMaterialCount = GStack_80.mLbMaterialCount;
                GStack_d0.mLbMaterialText = GStack_80.mLbMaterialText;
                UIUtilityClass.ShowMaterialPopupItem(GStack_d0, iVar11, false);
                iVar16 = (iVar16) + (1);
                iVar11 = (iVar11) + (100);
            }
            GStack_80 = this_01[6];
            CLIIBHNPNHP = 2000;
            GStack_f0.mLbName = GStack_80.mLbName;
            GStack_f0.mSpIcon = GStack_80.mSpIcon;
            GStack_f0.mLbMaterialCount = GStack_80.mLbMaterialCount;
            GStack_f0.mLbMaterialText = GStack_80.mLbMaterialText;
            FPFPKMALOOM = GStack_f0;
        }
        else
        {
            GStack_80 = this_01[0];
            GStack_110.mLbName = GStack_80.mLbName;
            GStack_110.mSpIcon = GStack_80.mSpIcon;
            GStack_110.mLbMaterialCount = GStack_80.mLbMaterialCount;
            GStack_110.mLbMaterialText = GStack_80.mLbMaterialText;
            UIUtilityClass.ShowMaterialPopupItem(GStack_110, 0x2198, false);
            iVar16 = 1;
            iVar11 = 0x1fa4;
            while (true)
            {
                if ((5) < (iVar16))
                {
                    break;
                }
                GStack_80 = this_01[iVar16];
                GStack_130.mLbName = GStack_80.mLbName;
                GStack_130.mSpIcon = GStack_80.mSpIcon;
                GStack_130.mLbMaterialCount = GStack_80.mLbMaterialCount;
                GStack_130.mLbMaterialText = GStack_80.mLbMaterialText;
                UIUtilityClass.ShowMaterialPopupItem(GStack_130, iVar11, false);
                iVar16 = (iVar16) + (1);
                iVar11 = (iVar11) + (100);
            }
            GStack_80 = this_01[6];
            CLIIBHNPNHP = 8000;
            GStack_150.mLbName = GStack_80.mLbName;
            GStack_150.mSpIcon = GStack_80.mSpIcon;
            GStack_150.mLbMaterialCount = GStack_80.mLbMaterialCount;
            GStack_150.mLbMaterialText = GStack_80.mLbMaterialText;
            FPFPKMALOOM = GStack_150;
        }
        UIUtilityClass.ShowMaterialPopupItem(FPFPKMALOOM, CLIIBHNPNHP, false);
        return;
    }
}