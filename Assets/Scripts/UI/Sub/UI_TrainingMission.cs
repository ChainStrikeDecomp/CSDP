using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;
using static GameDefine;

public class UI_TrainingMission : BaseSubUI
{
    private Transform JJMOAMBLDHO;
    private UILabel AMNLFKFICHP;
    private UILabel DMBIEIPENAA;
    private UIProgressBar CHAPBOLHCMK;
    private UILabel MGMCBAPCKHO;
    private TopToggle[] AFLFIPOJLAL;
    private UI_UPGridReuse OKANNJAGFLH;
    private UI_UPScrollViewReuse GKOPGHOILOC;
    private int JFILDFFPCIM;
    private List<GameDefine.TrainingMissionInfo>[] AMMLDDNHKGJ;
    private List<int> MONIHPCAAEL;
    private GameObject[] GCBNHLGIAIK;

    public enum GroupId
    {
        MISSION_LV1 = 1,
        MISSION_LV2 = 2,
        MISSION_LV3 = 3,
        MISSION_LV4 = 4
    }

    public enum GroupState
    {
        LOCKED = 0,
        PROGRESS = 1,
        COMPLETE = 2
    }

    private struct TopToggle
    {
        public Transform mTr;
        public UIToggle mTg;
        public UILabel[] mLabels;
        public GameObject[] mGoNormal;
        public GameObject[] mGoCheck;
    }

    public override void Awake()
    {
        int BNIBFABJFMI;
        Transform pTVar1;
        UserInfo this_00;
        UserInfo this_01;
        TableManager pTVar2;
        UISprite AFGHGGHIJIN;
        string pSVar4;
        UIToggle pUVar6;
        UILabel[] pUVar7;
        GameObject[] pGVar9;
        GameObject pGVar10;
        UILabel pUVar11;
        UI_UPGridReuse pUVar12;
        UI_UPScrollViewReuse pUVar13;
        List<EventDelegate> GKMEFHBPPKM;
        TopToggle[] pUVar14;
        TopToggle[] pUVar15;
        int uVar16;
        int iStack_130;
        UserInfoObj GStack_128;

        base.Awake();
        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        this_00 = UserInfo.Instance;
        this_01 = UserInfo.Instance;
        GStack_128 = this_01.UserInfoObj;
        BNIBFABJFMI = this_00.GetRepresentativeCharResourceTableID_ByCharUID(GStack_128.mRepresentative);
        if ((0) < (BNIBFABJFMI))
        {
            pTVar2 = TableManager.Instance;
            var GStack_128_00 = pTVar2.GetCharResourceTable(BNIBFABJFMI);
            pTVar1 = this.transform;
            pTVar1 = pTVar1.Find("Top_Info/Profile/Portrait");
            AFGHGGHIJIN = pTVar1.GetComponent<UISprite>();
            UIUtilityClass.SetSprite(GStack_128_00.mPortraitSprite, AFGHGGHIJIN);
        }
        uVar16 = 0;
        while (true)
        {
            if ((this.AFLFIPOJLAL.Length) <= (uVar16))
            {
                pTVar1 = this.JJMOAMBLDHO.Find("Top_Info/Profile/Label");
                pUVar11 = pTVar1.GetComponent<UILabel>();
                this.AMNLFKFICHP = pUVar11;
                pTVar1 = this.JJMOAMBLDHO.Find("Top_Sub/Title_Quest/Label");
                pUVar11 = pTVar1.GetComponent<UILabel>();
                this.DMBIEIPENAA = pUVar11;
                pTVar1 = this.JJMOAMBLDHO.Find("Top_Sub/Aim/Progress_Bg");
                var pUVar12_00 = pTVar1.GetComponent<UIProgressBar>();
                this.CHAPBOLHCMK = pUVar12_00;
                pTVar1 = this.JJMOAMBLDHO.Find("Top_Sub/Aim/Label_Num");
                if ((pTVar1) != (null))
                {
                    pUVar11 = pTVar1.GetComponent<UILabel>();
                    this.MGMCBAPCKHO = pUVar11;
                    pTVar1 = this.JJMOAMBLDHO.Find("List/Scroll View");
                    pUVar13 = pTVar1.GetComponent<UI_UPScrollViewReuse>();
                    this.GKOPGHOILOC = pUVar13;
                    pTVar1 = this.JJMOAMBLDHO.Find("List/Scroll View/Grid");
                    if ((pTVar1) != (null))
                    {
                        pUVar12 = pTVar1.GetComponent<UI_UPGridReuse>();
                        this.OKANNJAGFLH = pUVar12;
                        if ((pUVar12) != (null))
                        {
                            pUVar12.InitSlots<UI_TrainingMissionSlot>(this.InitSlot);
                            this.SetDataList(-(1));
                            this.SetUserLevel();
                            this.SetFirstToggle();
                            this.SetTopToggleBadge();
                            return;
                        }
                    }
                }
            }
            pUVar15 = this.AFLFIPOJLAL;
            pTVar1 = this.JJMOAMBLDHO;
            pSVar4 = UtilityClass.StrFormat("Menu_Tab/Btn_Tab{0}", (uVar16) + (1));
            pTVar1 = pTVar1.Find(pSVar4);
            pUVar15[uVar16].mTr = pTVar1;
            pUVar15 = this.AFLFIPOJLAL;
            pTVar1 = pUVar15[uVar16].mTr;
            pUVar6 = pTVar1.GetComponent<UIToggle>();
            pUVar15[uVar16].mTg = pUVar6;
            pUVar15 = this.AFLFIPOJLAL;
            pUVar7 = new UILabel[2];
            pUVar14 = this.AFLFIPOJLAL;
            pTVar1 = pUVar14[uVar16].mTr;
            pTVar1 = pTVar1.Find("Background/Label");
            pUVar11 = pTVar1.GetComponent<UILabel>();
            pUVar7[0] = pUVar11;
            pUVar14 = this.AFLFIPOJLAL;
            pTVar1 = pUVar14[uVar16].mTr;
            pTVar1 = pTVar1.Find("Checkmark/Label");
            pUVar11 = pTVar1.GetComponent<UILabel>();
            pUVar7[1] = pUVar11;
            pUVar15[uVar16].mLabels = pUVar7;
            pUVar15 = this.AFLFIPOJLAL;
            pUVar7 = pUVar15[uVar16].mLabels;
            pUVar11 = pUVar7[0];
            pTVar2 = TableManager.Instance;
            pSVar4 = UtilityClass.StrFormat("training_mission_00{0}0", (uVar16) + (1));
            pSVar4 = pTVar2.GetDescription(pSVar4);
            pUVar11.text = pSVar4;
            pUVar15 = this.AFLFIPOJLAL;
            pUVar7 = pUVar15[uVar16].mLabels;
            pUVar11 = pUVar7[1];
            pTVar2 = TableManager.Instance;
            iStack_130 = (uVar16) + (1);
            pSVar4 = UtilityClass.StrFormat("training_mission_00{0}0", iStack_130);
            pSVar4 = pTVar2.GetDescription(pSVar4);
            pUVar11.text = pSVar4;
            pUVar15 = this.AFLFIPOJLAL;
            pGVar9 = new GameObject[3];
            pUVar14 = this.AFLFIPOJLAL;
            pTVar1 = pUVar14[uVar16].mTr;
            pTVar1 = pTVar1.Find("Background/Icon01");
            pGVar10 = pTVar1.gameObject;
            pGVar9[0] = pGVar10;
            pUVar14 = this.AFLFIPOJLAL;
            pTVar1 = pUVar14[uVar16].mTr;
            pTVar1 = pTVar1.Find("Background/Icon02");
            pGVar10 = pTVar1.gameObject;
            pGVar9[1] = pGVar10;
            pUVar14 = this.AFLFIPOJLAL;
            pTVar1 = pUVar14[uVar16].mTr;
            pTVar1 = pTVar1.Find("Background/Icon03");
            pGVar10 = pTVar1.gameObject;
            pGVar9[2] = pGVar10;
            pUVar15[uVar16].mGoNormal = pGVar9;
            pUVar15 = this.AFLFIPOJLAL;
            pGVar9 = new GameObject[3];
            pUVar14 = this.AFLFIPOJLAL;
            if ((pUVar14) == (null))
            {
                break;
            }
            pTVar1 = pUVar14[uVar16].mTr;
            pTVar1 = pTVar1.Find("Checkmark/Icon01");
            pGVar10 = pTVar1.gameObject;
            pGVar9[0] = pGVar10;
            pUVar14 = this.AFLFIPOJLAL;
            pTVar1 = pUVar14[uVar16].mTr;
            pTVar1 = pTVar1.Find("Checkmark/Icon02");
            pGVar10 = pTVar1.gameObject;
            pGVar9[1] = pGVar10;
            pUVar14 = this.AFLFIPOJLAL;
            pTVar1 = pUVar14[uVar16].mTr;
            pTVar1 = pTVar1.Find("Checkmark/Icon03");
            pGVar10 = pTVar1.gameObject;
            pGVar9[2] = pGVar10;
            pUVar15[uVar16].mGoCheck = pGVar9;
            var toggleIndex = uVar16;
            pUVar15 = this.AFLFIPOJLAL;
            pUVar6 = pUVar15[uVar16].mTg;
            GKMEFHBPPKM = pUVar6.onChange;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                this.SetTopToggle(toggleIndex);
                return;
            });
            pUVar15 = this.AFLFIPOJLAL;
            pGVar9 = this.GCBNHLGIAIK;
            pTVar1 = pUVar15[uVar16].mTr;
            pTVar1 = pTVar1.Find("Badge");
            pGVar10 = pTVar1.gameObject;
            pGVar9[uVar16] = pGVar10;
            uVar16 = (uVar16) + (1);
        }
    }

    public override void UpdateTarget()
    {
        base.UpdateTarget();
        this.RefreshAction();
        return;
    }

    public UI_TrainingMission()
    {
        TopToggle[] pUVar1;
        List<TrainingMissionInfo>[] pLVar2;
        List<int> this_00;
        GameObject[] pGVar3;

        pUVar1 = new TopToggle[4];
        this.AFLFIPOJLAL = pUVar1;
        pLVar2 = new List<TrainingMissionInfo>[4];
        this.AMMLDDNHKGJ = pLVar2;
        this_00 = new();
        this.MONIHPCAAEL = this_00;
        pGVar3 = new GameObject[4];
        this.GCBNHLGIAIK = pGVar3;
        return;
    }

    public void InitSlot(GameObject KPABBBGBLAP, int IDMNGAEOCBB)
    {
        UI_TrainingMissionSlot this_00;
        List<TrainingMissionInfo>[] pLVar2;
        TrainingMissionInfo GStack_d0;
        TrainingMissionInfo GStack_80;

        this_00 = KPABBBGBLAP.GetComponent<UI_TrainingMissionSlot>();
        pLVar2 = this.AMMLDDNHKGJ;
        GStack_80 = pLVar2[this.JFILDFFPCIM][IDMNGAEOCBB];
        GStack_d0 = GStack_80;
        this_00.Set(GStack_d0);
        return;
    }

    public void RefreshAction()
    {
        int iVar1;
        int iVar2;
        TableManager this_00;
        string pSVar4;
        UILabel this_01;
        UIProgressBar this_02;
        List<TrainingMissionInfo>[] pLVar6;
        int iStack_48;
        int iStack_44;

        this.SetDataList(-(1));
        this.SetUserLevel();
        this_01 = this.MGMCBAPCKHO;
        iStack_44 = this.MONIHPCAAEL[this.JFILDFFPCIM];
        pLVar6 = this.AMMLDDNHKGJ;
        iStack_48 = pLVar6[this.JFILDFFPCIM].Count;
        this_00 = TableManager.Instance;
        pSVar4 = this_00.GetDescription("training_mission_0007");
        pSVar4 = UtilityClass.StrFormat_2("{0}/{1} {2}", iStack_44, iStack_48, pSVar4);
        this_01.text = pSVar4;
        this_02 = this.CHAPBOLHCMK;
        iVar1 = this.MONIHPCAAEL[this.JFILDFFPCIM];
        pLVar6 = this.AMMLDDNHKGJ;
        iVar2 = pLVar6[this.JFILDFFPCIM].Count;
        this_02.value = (iVar1) / ((float)iVar2);
        this.SetScrollList(0);
        this.SetTopToggleBadge();
        return;
    }

    public void SetDataList(int IDMNGAEOCBB)
    {
        int iVar1;
        TableManager pTVar2;
        List<TrainingMissionInfo> pLVar3;
        List<int> pLVar7;
        int uVar8;
        List<TrainingMissionInfo>[] pLVar9;

        if ((IDMNGAEOCBB) < (0))
        {
            this.MONIHPCAAEL.Clear();
            uVar8 = 0;
            while (true)
            {
                if ((this.AMMLDDNHKGJ.Length) <= (uVar8))
                {
                    return;
                }
                pLVar9 = this.AMMLDDNHKGJ;
                pTVar2 = TableManager.Instance;
                pLVar3 = pTVar2.GetSortedTrainigMissionInfoByGroupId((uVar8) + (1));
                pLVar9[uVar8] = pLVar3;
                pLVar9 = this.AMMLDDNHKGJ;
                pLVar7 = this.MONIHPCAAEL;
                pLVar3 = pLVar9[uVar8];
                if ((pLVar3) == (null))
                {
                    break;
                }
                pLVar3 = pLVar3.FindAll((TrainingMissionInfo LGMPNDOONNL) =>
                {
                    if ((LGMPNDOONNL.mIsComplete) != (false))
                    {
                        return true;
                    }
                    return (LGMPNDOONNL.mIsGetReward) != (false);
                });
                iVar1 = pLVar3.Count;
                pLVar7.Add(iVar1);
                uVar8 = (uVar8) + (1);
            }
        }
        pLVar9 = this.AMMLDDNHKGJ;
        pTVar2 = TableManager.Instance;
        pLVar3 = pTVar2.GetSortedTrainigMissionInfoByGroupId((IDMNGAEOCBB) + (1));
        pLVar9[IDMNGAEOCBB] = pLVar3;
        pLVar9 = this.AMMLDDNHKGJ;
        pLVar7 = this.MONIHPCAAEL;
        pLVar3 = pLVar9[IDMNGAEOCBB];
        pLVar3 = pLVar3.FindAll((TrainingMissionInfo LGMPNDOONNL) =>
        {
            if ((LGMPNDOONNL.mIsComplete) != (false))
            {
                return true;
            }
            return (LGMPNDOONNL.mIsGetReward) != (false);
        });
        iVar1 = pLVar3.Count;
        pLVar7[IDMNGAEOCBB] = iVar1;
        return;
    }

    public void SetFirstToggle()
    {
        int uVar1;
        bool bVar2;
        int iVar3;
        int index;
        UserInfo this_00;
        TableManager pTVar4;
        List<int> this_01;
        TopToggle[] pUVar7;
        UIToggle this_02;
        UserInfoObj GStack_118;

        this_00 = UserInfo.Instance;
        GStack_118 = this_00.UserInfoObj;
        pTVar4 = TableManager.Instance;
        this_01 = pTVar4.GetTrainingMissionGroupOpenLevel();
        pTVar4 = TableManager.Instance;
        iVar3 = pTVar4.GetTrainingMissionRewardCount();
        index = this_01.Count;
        if ((iVar3) == (0))
        {
            do
            {
                index = (index) - (1);
                if ((index) < (0))
                {
                    return;
                }
                iVar3 = this_01[index];
            } while ((GStack_118.mLevel) < (iVar3));
            pUVar7 = this.AFLFIPOJLAL;
            if ((index) < (pUVar7.Length))
            {
                this_02 = pUVar7[index].mTg;
                if ((this_02) != (null))
                {
                    this_02.Set(true, true);
                    return;
                }
                return;
            }
        }
        else
        {
            do
            {
                uVar1 = (index) - (1);
                if ((uVar1) < (0))
                {
                    return;
                }
                pTVar4 = TableManager.Instance;
                bVar2 = pTVar4.GetTrainingMissionCanGetRewardByGroupId(index);
                index = uVar1;
            } while (!(bVar2));
            pUVar7 = this.AFLFIPOJLAL;
            if ((uVar1) < (pUVar7.Length))
            {
                this_02 = pUVar7[index].mTg;
                if ((this_02) != (null))
                {
                    this_02.Set(true, true);
                    return;
                }
                return;
            }
        }
    }

    public void SetTopToggleBadge()
    {
        int iVar1;
        TableManager this_00;
        GameObject BGPFPBHEKJL;
        int uVar3;
        GameObject[] pGVar4;

        uVar3 = 0;
        while (true)
        {
            if ((this.GCBNHLGIAIK.Length) <= (uVar3))
            {
                return;
            }
            this_00 = TableManager.Instance;
            iVar1 = this_00.GetTrainingMissionRewardCount_1((uVar3) + (1));
            pGVar4 = this.GCBNHLGIAIK;
            if ((pGVar4.Length) <= (uVar3))
            {
                break;
            }
            BGPFPBHEKJL = pGVar4[uVar3];
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (0) < (iVar1));
            uVar3 = (uVar3) + (1);
        }
    }

    public void SetUserLevel()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        int iVar4;
        UserInfo this_00;
        TableManager pTVar5;
        string pSVar6;
        List<int> this_01;
        UILabel this_02;
        int index;
        List<TrainingMissionInfo>[] pLVar8;
        TopToggle[] pUVar9;
        GameObject[] pGVar10;
        GameObject pGVar11;
        int iStack_12c;
        UserInfoObj GStack_128;

        this_00 = UserInfo.Instance;
        GStack_128 = this_00.UserInfoObj;
        this_02 = this.AMNLFKFICHP;
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common0027");
        iStack_12c = GStack_128.mLevel;
        pSVar6 = UtilityClass.StrFormat(pSVar6, iStack_12c);
        this_02.text = pSVar6;
        pTVar5 = TableManager.Instance;
        this_01 = pTVar5.GetTrainingMissionGroupOpenLevel();
        if (((this_01) != (null)) && this_01.Count != 0)
        {
            index = 0;
            while (true)
            {
                if ((this.AFLFIPOJLAL.Length) <= (index))
                {
                    break;
                }
                iVar2 = this_01[index];
                pLVar8 = this.AMMLDDNHKGJ;
                iVar3 = pLVar8[index].Count;
                iVar4 = this.MONIHPCAAEL[index];
                pUVar9 = this.AFLFIPOJLAL;
                pGVar10 = pUVar9[index].mGoNormal;
                pGVar11 = pGVar10[0];
                UtilityClass.SetActiveSafe(pGVar11, (GStack_128.mLevel) < (iVar2));
                pUVar9 = this.AFLFIPOJLAL;
                pGVar10 = pUVar9[index].mGoCheck;
                UtilityClass.SetActiveSafe(pGVar10[0], (GStack_128.mLevel) < (iVar2));
                pUVar9 = this.AFLFIPOJLAL;
                pGVar10 = pUVar9[index].mGoNormal;
                pGVar11 = pGVar10[1];
                bVar1 = ((iVar2) <= (GStack_128.mLevel)) && ((iVar4) < (iVar3));
                UtilityClass.SetActiveSafe(pGVar11, bVar1);
                pUVar9 = this.AFLFIPOJLAL;
                pGVar10 = pUVar9[index].mGoCheck;
                pGVar11 = pGVar10[1];
                UtilityClass.SetActiveSafe(pGVar11, bVar1);
                pUVar9 = this.AFLFIPOJLAL;
                pGVar10 = pUVar9[index].mGoNormal;
                pGVar11 = pGVar10[2];
                bVar1 = ((iVar3) <= (iVar4)) && ((iVar2) <= (GStack_128.mLevel));
                UtilityClass.SetActiveSafe(pGVar11, bVar1);
                pUVar9 = this.AFLFIPOJLAL;
                pGVar10 = pUVar9[index].mGoCheck;
                pGVar11 = pGVar10[2];
                UtilityClass.SetActiveSafe(pGVar11, bVar1);
                index = (index) + (1);
            }
        }
        return;
    }

    public void SetScrollList(int IDMNGAEOCBB)
    {
        int NFCBLLCLGHM;
        UI_UPScrollViewReuse pUVar2;
        UI_UPGridReuse this_00;
        List<TrainingMissionInfo>[] pLVar3;

        this_00 = this.OKANNJAGFLH;
        pLVar3 = this.AMMLDDNHKGJ;
        NFCBLLCLGHM = pLVar3[this.JFILDFFPCIM].Count;
        this_00.UpdateSlotDatas(NFCBLLCLGHM);
        pUVar2 = this.GKOPGHOILOC;
        pUVar2.SetDragAmount(0, 0, false, true);
        return;
    }

    public void SetTopToggle(int GCPIDCNDDJD)
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        TableManager pTVar5;
        string pSVar7;
        int IDMNGAEOCBB;
        UILabel pUVar8;
        UIProgressBar this_00;
        TopToggle[] pUVar9;
        UIToggle this_01;
        List<TrainingMissionInfo>[] pLVar10;
        int iStack_5c;
        int iStack_58;
        int iStack_54;

        pUVar9 = this.AFLFIPOJLAL;
        this_01 = pUVar9[GCPIDCNDDJD].mTg;
        bVar1 = this_01.value;
        if (bVar1)
        {
            this.JFILDFFPCIM = GCPIDCNDDJD;
            pUVar8 = this.DMBIEIPENAA;
            pTVar5 = TableManager.Instance;
            iStack_54 = (this.JFILDFFPCIM) + (1);
            pSVar7 = UtilityClass.StrFormat("training_mission_00{0}1", iStack_54);
            pSVar7 = pTVar5.GetDescription(pSVar7);
            pUVar8.text = pSVar7;
            pUVar8 = this.MGMCBAPCKHO;
            iStack_58 = this.MONIHPCAAEL[this.JFILDFFPCIM];
            pLVar10 = this.AMMLDDNHKGJ;
            iStack_5c = pLVar10[this.JFILDFFPCIM].Count;
            pTVar5 = TableManager.Instance;
            pSVar7 = pTVar5.GetDescription("training_mission_0007");
            pSVar7 = UtilityClass.StrFormat_2("{0}/{1} {2}", iStack_58, iStack_5c, pSVar7);
            pUVar8.text = pSVar7;
            this_00 = this.CHAPBOLHCMK;
            iVar2 = this.MONIHPCAAEL[this.JFILDFFPCIM];
            pLVar10 = this.AMMLDDNHKGJ;
            iVar3 = pLVar10[this.JFILDFFPCIM].Count;
            IDMNGAEOCBB = 0;
            this_00.value = (iVar2) / ((float)iVar3);
            this.SetScrollList(IDMNGAEOCBB);
        }
        return;
    }
}