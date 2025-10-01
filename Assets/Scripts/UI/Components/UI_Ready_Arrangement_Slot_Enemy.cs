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
    private Vector2 _LDFJLLMAGKE_k__BackingField;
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

    private void SetChainDisable(bool HMJKFJGNEOP)
    {
        throw new NotImplementedException();
    }

    private void SetChainEnable(bool HMJKFJGNEOP)
    {
        throw new NotImplementedException();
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
}