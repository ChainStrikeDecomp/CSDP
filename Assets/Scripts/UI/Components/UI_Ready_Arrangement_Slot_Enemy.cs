using System.Collections.Generic;
using System;
using UnityEngine;
using static EventDelegate;
using System.Linq;
using System.Collections;
using static GameDefine;

public class UI_Ready_Arrangement_Slot_Enemy : MonoBehaviour
{
    public GameDefine.CharacterPlacementTableStr EnemyTable;
    public Vector2 _LDFJLLMAGKE_k__BackingField;
    private UILabel JNOCGLGJCKH;
    private UISprite JBEBMNLOEAA;
    private List<UISprite> MCAHEPGLOOO;
    private UISprite CFKLGCLNNGO;
    private GameObject PCOGMOHJNCL;
    private UILabel PDEIGAGHPCD;
    private bool CJOODFKECHI;
    private Action<int, Vector2, GameDefine.EDIRECTION> GGDKKKEJLNG;
    private GameObject KLILFDIPAHP;
    private bool PEPKIBHAJFO;
    private GameObject FMIGHDHKNDB;
    private GameObject FHFELOKIFPL;
    private WaitForSeconds HHCNOOGABGG;
    private bool AEBLGJOPHCP;
    private GameObject DACMHDIKLMA;
    private GameObject NBCHCEKHCNA;
    private TweenColor JJMIGCDLDIC;
    private TweenAlpha[] JDNFNKALGKL;

    public Vector2 V2Position { get => _LDFJLLMAGKE_k__BackingField; }

    public UI_Ready_Arrangement_Slot_Enemy()
    {
        WaitForSeconds this_00;

        this.PEPKIBHAJFO = true;
        this_00 = new(0.3f);
        this.HHCNOOGABGG = this_00;
        this.AEBLGJOPHCP = true;
    }

    public void Init(Vector2 POPOPJDMDDO)
    {
        bool bVar1;
        Transform pTVar2;
        UILabel pUVar3;
        UISprite pUVar4;
        GameObject pGVar5;
        List<UISprite> pLVar6;
        string n;
        UISprite pUVar7;
        int iVar10;
        int iStack_74;

        this._LDFJLLMAGKE_k__BackingField.x = POPOPJDMDDO.x;
        this._LDFJLLMAGKE_k__BackingField.y = POPOPJDMDDO.y;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo/Level");
        pUVar3 = pTVar2.GetComponent<UILabel>();
        this.JNOCGLGJCKH = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo/Moverange");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        this.JBEBMNLOEAA = pUVar4;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("InAttackRange");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar5 = pTVar2.gameObject;
            this.PCOGMOHJNCL = pGVar5;
        }
        pLVar6 = new();
        this.MCAHEPGLOOO = pLVar6;
        iVar10 = 0;
        do
        {
            iStack_74 = iVar10;
            n = UtilityClass.StrFormat("Common_CharacterInfo/GradeGroup/Grade{0}", iStack_74.ToString());
            pLVar6 = this.MCAHEPGLOOO;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find(n);
            pUVar7 = pTVar2.GetComponent<UISprite>();
            pLVar6.Add(pUVar7);
            iVar10 = (iVar10) + (1);
        } while ((iVar10) != (6));
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo/Portrait");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        this.CFKLGCLNNGO = pUVar4;
        pTVar2 = this.transform;
        var pUVar7_et = pTVar2.GetComponent<UIEventTrigger>();
        EventDelegate.Set(pUVar7_et.onPress, DoPress);
        EventDelegate.Set(pUVar7_et.onRelease, DoRelease);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Boss");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar5 = pTVar2.gameObject;
            this.KLILFDIPAHP = pGVar5;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo");
        pGVar5 = pTVar2.gameObject;
        this.FMIGHDHKNDB = pGVar5;
        UtilityClass.SetActiveSafe(pGVar5, false);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Secret");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar5 = pTVar2.gameObject;
            this.FHFELOKIFPL = pGVar5;
            UtilityClass.SetActiveSafe(pGVar5, false);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo/Inchant");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pUVar3 = pTVar2.GetComponent<UILabel>();
            this.PDEIGAGHPCD = pUVar3;
        }
        this.InitChainSkill();
        return;
    }

    public void DoPress()
    {
        IEnumerator routine;
        routine = this.StartPress();
        this.StartCoroutine(routine);
        return;
    }

    public void DoRelease()
    {
        bool bVar1;
        UPTutorialManager pUVar2;

        this.StopAllCoroutines();
        if ((this.CJOODFKECHI) == (false))
        {
            pUVar2 = UPTutorialManager.Instance;
            bVar1 = pUVar2.IsInputType(Tutorial.Enum.InputType.LongTouch, string.Empty);
            if (bVar1)
            {
                pUVar2 = UPTutorialManager.Instance;
                pUVar2.PressCancel();
            }
            pUVar2 = UPTutorialManager.Instance;
            bVar1 = pUVar2.IsInputType(Tutorial.Enum.InputType.Click, string.Empty);
            if ((bVar1) && ((this.GGDKKKEJLNG) != (null)))
            {
                this.GGDKKKEJLNG.Invoke(this.EnemyTable.mCharacterTableID, this._LDFJLLMAGKE_k__BackingField, GameDefine.EDIRECTION.DIRECTION_DOWN);
                return;
            }
        }
        return;
    }

    public void InitChainSkill()
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        TweenColor pTVar4;
        TweenAlpha[] pTVar5;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_ChainSkill");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_ChainSkill");
            pGVar3 = pTVar2.gameObject;
            pGVar3.SetActive(true);
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_ChainSkill/Group_Enable");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_ChainSkill/Group_Enable");
            pGVar3 = pTVar2.gameObject;
            this.DACMHDIKLMA = pGVar3;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_ChainSkill/Group_Disable");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_ChainSkill/Group_Disable");
            pGVar3 = pTVar2.gameObject;
            this.NBCHCEKHCNA = pGVar3;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_ChainSkill/Group_Enable/Icon_Chain");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_ChainSkill/Group_Enable/Icon_Chain");
            pTVar4 = pTVar2.GetComponent<TweenColor>();
            this.JJMIGCDLDIC = pTVar4;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Group_ChainSkill/Group_Enable");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Group_ChainSkill/Group_Enable");
            pTVar5 = pTVar2.GetComponentsInChildren<TweenAlpha>();
            this.JDNFNKALGKL = pTVar5;
        }
        this.SetChainEnable(false);
        this.SetChainDisable(false);
        return;
    }

    public void SetChainDisable(bool HMJKFJGNEOP)
    {
        bool bVar1;
        GameObject pOVar2;

        if (HMJKFJGNEOP)
        {
            pOVar2 = this.DACMHDIKLMA;
            bVar1 = pOVar2 != null;
            if (bVar1)
            {
                this.DACMHDIKLMA.SetActive(false);
            }
        }
        pOVar2 = this.NBCHCEKHCNA;
        bVar1 = pOVar2 != null;
        if (bVar1)
        {
            this.NBCHCEKHCNA.SetActive(HMJKFJGNEOP);
            return;
        }
        return;
    }

    public void SetChainEnable(bool HMJKFJGNEOP)
    {
        bool bVar1;
        GameObject pOVar3;
        TweenAlpha[] pTVar4;
        TweenColor x;
        uint uVar5;
        if (HMJKFJGNEOP)
        {
            pOVar3 = this.NBCHCEKHCNA;
            bVar1 = pOVar3 != null;
            if (bVar1)
            {
                this.NBCHCEKHCNA.SetActive(false);
            }
        }
        pOVar3 = this.DACMHDIKLMA;
        bVar1 = pOVar3 != null;
        if (!(bVar1))
        {
            return;
        }
        bVar1 = this.DACMHDIKLMA.activeSelf;
        if ((!(bVar1)) && JDNFNKALGKL != null)
        {
            pTVar4 = JDNFNKALGKL;
            uVar5 = 0;
            while (true)
            {
                if ((pTVar4.Length) <= (uVar5))
                {
                    break;
                }
                pTVar4 = this.JDNFNKALGKL;
                pTVar4[uVar5].ResetToBeginning();
                pTVar4 = this.JDNFNKALGKL;
                pTVar4[uVar5].PlayForward();
                pTVar4 = this.JDNFNKALGKL;
                uVar5 = (uVar5) + (1);
            }
        }
        x = this.JJMIGCDLDIC;
        bVar1 = x != null;
        if (bVar1)
        {
            this.JJMIGCDLDIC.ResetToBeginning();
        }
        this.DACMHDIKLMA.SetActive(HMJKFJGNEOP);
        return;
    }

    public void SetInAttackRange(bool EFAKPPHOECD)
    {
        GameObject BGPFPBHEKJL;
        BGPFPBHEKJL = this.PCOGMOHJNCL;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, EFAKPPHOECD);
        return;
    }

    public IEnumerator StartPress()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar2;
        GameDefine.ESTAGE_TYPE GVar3;
        UPTutorialManager pUVar4;
        GameInfo this_00;
        UIManager this_01;
        UI_Popup_EnemyInfo this_02;
        WaitForSeconds pWVar6;
        UI_Ready_Arrangement_Slot_Enemy pUVar8;
        CharacterPlacementTableStr GStack_330;
        CharacterPlacementTableStr auStack_1b8;

        while (true)
        {
            pUVar8 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                pUVar8.CJOODFKECHI = true;
                if ((pUVar8.AEBLGJOPHCP) != (false))
                {
                    pUVar4 = UPTutorialManager.Instance;
                    bVar2 = pUVar4.IsInputType(Tutorial.Enum.InputType.LongTouch, string.Empty);
                    if (bVar2)
                    {
                        pUVar4 = UPTutorialManager.Instance;
                        pUVar4.CheckToInput(Tutorial.Enum.InputType.LongTouch);
                        this_01 = UIManager.Instance;
                        this_02 = this_01.CreateSubUI(UIManager.eSUB_UI.UI_Popup_EnemyInfo) as UI_Popup_EnemyInfo;
                        bVar2 = this_02 != null;
                        if (bVar2)
                        {
                            auStack_1b8 = pUVar8.EnemyTable;
                            bVar2 = pUVar8.PEPKIBHAJFO;
                            GStack_330 = auStack_1b8;
                            this_02.Init(GStack_330, (bVar2) != (false));
                        }
                    }
                }
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                pUVar4 = UPTutorialManager.Instance;
                bVar2 = pUVar4.IsInputType(Tutorial.Enum.InputType.LongTouch, string.Empty);
                if (bVar2)
                {
                    pUVar4 = UPTutorialManager.Instance;
                    pUVar4.PressStart();
                }
                pUVar8.CJOODFKECHI = false;
                this_00 = GameInfo.Instance;
                GVar3 = this_00.GetStageType();
                if (GVar3 != ESTAGE_TYPE.REALTIME_PVP_STAGE)
                {
                    pWVar6 = pUVar8.HHCNOOGABGG;
                    DKPPOLODFOJ = 1;
                    HNDLHAEMIJF = pWVar6;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            yield break;
        }
    }

    public void SetData(CharacterPlacementTableStr PMNDNFFJJIM, Action<int, Vector2, EDIRECTION> OLILNLMFBCB, bool OAEBEAEAGNJ)
    {
        bool bVar3;
        bool bVar4;
        ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO;
        int iVar5;
        TableManager pTVar6;
        string pSVar7;
        UISprite this_00;
        int iVar8;
        UISprite pUVar9;
        UILabel pUVar10;
        GameObject pGVar11;
        CharacterTableStr GStack_400;
        CharacterTableStr GStack_1d0;

        pGVar11 = this.FMIGHDHKNDB;
        UtilityClass.SetActiveSafe(pGVar11, true);
        this.EnemyTable = PMNDNFFJJIM;
        this.GGDKKKEJLNG = OLILNLMFBCB;
        this.PEPKIBHAJFO = OAEBEAEAGNJ;
        pTVar6 = TableManager.Instance;
        GStack_1d0 = pTVar6.GetCharacterTable(PMNDNFFJJIM.mCharacterTableID);
        var auStack_118 = GStack_1d0;
        GStack_400 = GStack_1d0;
        var local_348 = PMNDNFFJJIM;
        EquipmentCostumeStr local_430 = new();
        pSVar7 = Helper.GetCharPortraitSprite_1(GStack_400, local_430);
        pUVar9 = this.CFKLGCLNNGO;
        UIUtilityClass.SetSprite(pSVar7, pUVar9);
        pTVar6 = TableManager.Instance;
        OMFLOJFMKNO = pTVar6.GetAttackRangeType(auStack_118.mAttackRangeTableID);
        pUVar9 = this.JBEBMNLOEAA;
        pSVar7 = UIUtilityClass.GetSpriteName_Pattern_2(OMFLOJFMKNO, GameDefine.EPARTY_TYPE.ENEMY, false);
        pUVar9.spriteName = pSVar7;
        pUVar9 = this.JBEBMNLOEAA;
        if ((pUVar9) != (null))
        {
            pSVar7 = pUVar9.spriteName;
            bVar3 = string.IsNullOrEmpty(pSVar7);
            pUVar9.enabled = !bVar3;
            pUVar10 = this.JNOCGLGJCKH;
            pSVar7 = Inlined.FUN_024e61d4(PMNDNFFJJIM.mLevel);
            pUVar10.text = pSVar7;
            bVar3 = this.EnemyTable.mIsNexus;
            pGVar11 = this.JNOCGLGJCKH.gameObject;
            if (bVar3)
            {
                OAEBEAEAGNJ = false;
            }
            UtilityClass.SetActiveSafe(pGVar11, OAEBEAEAGNJ);
            iVar8 = 0;
            while (true)
            {
                iVar5 = this.MCAHEPGLOOO.Count;
                if ((iVar5) <= (iVar8))
                {
                    pUVar10 = this.PDEIGAGHPCD;
                    bVar3 = pUVar10 != null;
                    if (bVar3)
                    {
                        iVar8 = PMNDNFFJJIM.mEnchantLevel;
                        pGVar11 = this.PDEIGAGHPCD.gameObject;
                        if ((iVar8) == (0))
                        {
                            UtilityClass.SetActiveSafe(pGVar11, false);
                        }
                        else
                        {
                            UtilityClass.SetActiveSafe(pGVar11, true);
                            pUVar10 = this.PDEIGAGHPCD;
                            pSVar7 = UtilityClass.StrFormat("+{0}", PMNDNFFJJIM.mEnchantLevel);
                            pUVar10.text = pSVar7;
                        }
                    }
                    pGVar11 = this.gameObject;
                    UtilityClass.SetActiveSafe(pGVar11, true);
                    var x = this.KLILFDIPAHP;
                    bVar3 = x != null;
                    if (bVar3)
                    {
                        pGVar11 = this.KLILFDIPAHP;
                        bVar4 = Inlined.FUN_01a25b84(auStack_118);
                        UtilityClass.SetActiveSafe(pGVar11, bVar4);
                    }
                    this.SetChainEnable(false);
                    this.SetChainDisable(false);
                    return;
                }
                pUVar9 = this.MCAHEPGLOOO[iVar8];
                var cVar2 = auStack_118.mIsAwaken;
                if (((auStack_118.mLegendType) == (0)) || ((auStack_118.mIsAwaken) == false))
                {
                    pSVar7 = UIUtilityClass.GetSpriteName_Grade((cVar2) != false);
                }
                else
                {
                    pSVar7 = UIUtilityClass.GetSpriteName_GradeLegend(true);
                }
                if ((pUVar9) == (null))
                {
                    break;
                }
                pUVar9.spriteName = pSVar7;
                this_00 = this.MCAHEPGLOOO[iVar8];
                pGVar11 = this_00.gameObject;
                UtilityClass.SetActiveSafe(pGVar11, (iVar8) < (auStack_118.mGrade));
                iVar8 = (iVar8) + (1);
            }
        }
    }

    public void InitGuildWarGod(Vector2 POPOPJDMDDO)
    {
        bool bVar1;
        Transform pTVar2;
        GameObject pGVar3;
        UISprite pUVar4;
        UIEventTrigger pUVar5;
        List<EventDelegate> pLVar7;

        this._LDFJLLMAGKE_k__BackingField.x = POPOPJDMDDO.x;
        this._LDFJLLMAGKE_k__BackingField.y = POPOPJDMDDO.y;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("InAttackRange");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            this.PCOGMOHJNCL = pGVar3;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo/Portrait");
        pUVar4 = pTVar2.GetComponent<UISprite>();
        this.CFKLGCLNNGO = pUVar4;
        pTVar2 = this.transform;
        pUVar5 = pTVar2.GetComponent<UIEventTrigger>();
        pLVar7 = pUVar5.onPress;
        EventDelegate.Set(pLVar7, this.DoPress);
        pLVar7 = pUVar5.onRelease;
        EventDelegate.Set(pLVar7, this.DoRelease);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Boss");
        bVar1 = pTVar2 != null;
        if (bVar1)
        {
            pGVar3 = pTVar2.gameObject;
            this.KLILFDIPAHP = pGVar3;
        }
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Common_CharacterInfo");
        pGVar3 = pTVar2.gameObject;
        this.FMIGHDHKNDB = pGVar3;
        UtilityClass.SetActiveSafe(pGVar3, false);
        this.InitChainSkill();
        return;
    }

    public void SetDataGuildWarBoss(CharacterPlacementTableStr PMNDNFFJJIM, Action<int, Vector2, EDIRECTION> OLILNLMFBCB, bool OAEBEAEAGNJ, bool BKDFFAGIAKH)
    {
        bool bVar1;
        TableManager this_00;
        string BGJPPJGAGKJ;
        UISprite AFGHGGHIJIN;
        GameObject pGVar3;
        CharacterTableStr GStack_3f0;
        CharacterTableStr GStack_1c0;
        CharacterTableStr GStack_108;

        pGVar3 = this.FMIGHDHKNDB;
        UtilityClass.SetActiveSafe(pGVar3, true);
        this.EnemyTable = PMNDNFFJJIM;
        this.GGDKKKEJLNG = OLILNLMFBCB;
        this.PEPKIBHAJFO = OAEBEAEAGNJ;
        this.AEBLGJOPHCP = BKDFFAGIAKH;
        this_00 = TableManager.Instance;
        GStack_1c0 = this_00.GetCharacterTable(PMNDNFFJJIM.mCharacterTableID);
        GStack_108 = GStack_1c0;
        GStack_3f0 = GStack_1c0;
        var auStack_338 = PMNDNFFJJIM;
        BGJPPJGAGKJ = Helper.GetCharPortraitSprite_1(GStack_3f0, auStack_338.mEquipmentCostume);
        AFGHGGHIJIN = this.CFKLGCLNNGO;
        UIUtilityClass.SetSprite(BGJPPJGAGKJ, AFGHGGHIJIN);
        pGVar3 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, true);
        var x = this.KLILFDIPAHP;
        bVar1 = x != null;
        if (bVar1)
        {
            pGVar3 = this.KLILFDIPAHP;
            var bVar2 = Inlined.FUN_01a25b84(GStack_108);
            UtilityClass.SetActiveSafe(pGVar3, bVar2);
        }
        this.SetChainEnable(false);
        this.SetChainDisable(false);
        return;
    }
}