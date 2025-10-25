using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

public class UI_Loading : BaseSubUI
{
    private UIProgressBar AFIPMJGDDFH;
    private GameDefine.LoadingTable OEGPPKIBHGG;

    public override void Awake()
    {
        Transform pTVar1;
        UIProgressBar this_00;

        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("progressbar");
        this_00 = pTVar1.GetComponent<UIProgressBar>();
        this.AFIPMJGDDFH = this_00;
        this_00.value = 0.0f;
        this.SetDescription();
        this.SetImage();
        return;
    }

    public void SetDescription()
    {
        Transform pTVar1;
        UILabel this_00;
        TableManager this_01;
        string LNENGBAHBKI;
        LoadingTable GStack_50;

        GStack_50 = GetLoadingTable();
        this.OEGPPKIBHGG = GStack_50;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("Label_Desc");
        this_00 = pTVar1.GetComponent<UILabel>();
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription(this.OEGPPKIBHGG.mDescription);
        this_00.text = LNENGBAHBKI;
        return;
    }

    public void SetImage()
    {
        int iVar1;
        ushort uVar2;
        Transform pTVar3;
        UISprite pUVar4;
        GameObject pGVar5;
        UILabel pUVar6;
        TableManager pTVar7;
        string pSVar8;
        int iVar9;
        Loading_rscTable auStack_118;

        auStack_118 = this.GetLoadingRscTable();
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("background");
        pUVar4 = pTVar3.GetComponent<UISprite>();
        UIUtilityClass.SetSprite(auStack_118.mChar_rsc, pUVar4);
        pGVar5 = pUVar4.gameObject;
        UtilityClass.SetActiveSafe(pGVar5, true);
        if ((auStack_118.mCondition) == Loading_rscTable.CONDITION.ATTACK_RANGE)
        {
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Char");
            pGVar5 = pTVar3.gameObject;
            pGVar5.SetActive(true);
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Char/Group_Grade");
            pGVar5 = pTVar3.gameObject;
            pGVar5.SetActive(false);
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Char/Label_Name");
            pUVar6 = pTVar3.GetComponent<UILabel>();
            pTVar7 = TableManager.Instance;
            pSVar8 = pTVar7.GetDescription(auStack_118.mTitle_Desc);
            pUVar6.text = pSVar8;
        }
        else
        {
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Char");
            pGVar5 = pTVar3.gameObject;
            if ((auStack_118.mChar_id) == (0))
            {
                pGVar5.SetActive(false);
            }
            else
            {
                pGVar5.SetActive(true);
                pTVar7 = TableManager.Instance;
                var auStack_118_ch = pTVar7.GetCharacterTable(auStack_118.mChar_id);
                pTVar3 = this.transform;
                pTVar3 = pTVar3.Find("Char/Label_Name");
                pUVar6 = pTVar3.GetComponent<UILabel>();
                pUVar6.text = auStack_118_ch.mCharNameStr;
                iVar9 = 0;
                do
                {
                    pTVar3 = this.transform;
                    iVar1 = (iVar9) + (1);
                    pSVar8 = UtilityClass.StrFormat("Char/Group_Grade/{0}", iVar1);
                    pTVar3 = pTVar3.Find(pSVar8);
                    pUVar4 = pTVar3.GetComponent<UISprite>();
                    if ((auStack_118_ch.mLegendType) == ELEGEND_CHAR_TYPE.NONE)
                    {
                        pSVar8 = UIUtilityClass.GetSpriteName_Grade(auStack_118_ch.mIsAwaken != (false));
                    }
                    else
                    {
                        pSVar8 = UIUtilityClass.GetSpriteName_GradeLegend(auStack_118_ch.mIsAwaken != (false));
                    }
                    pUVar4.spriteName = pSVar8;
                    pGVar5 = pUVar4.gameObject;
                    UtilityClass.SetActiveSafe(pGVar5, (iVar9) < auStack_118_ch.mGrade);
                    iVar9 = iVar1;
                } while ((iVar1) != (6));
            }
        }
        return;
    }

    public void SetProgress(float IJMABHLMILL)
    {
        this.AFIPMJGDDFH.value = IJMABHLMILL;
        return;
    }

    public Loading_rscTable GetLoadingRscTable()
    {
        bool bVar1;
        int iVar2;
        int iVar3;
        TableManager pTVar4;
        List<Loading_rscTable> this_00;
        List<Loading_rscTable> this_01;
        UserInfo pUVar5;
        GameInfo pGVar6;
        RandomClass this_02;
        int iVar7;
        Loading_rscTable.CONDITION iVar7_c;
        Loading_rscTable auStack_98;
        UserInfoObj auStack_190;
        Loading_rscTable auStack_190_rsc;
        ChapterStr auStack_190_chp;
        StageStr auStack_190_stg;

        pTVar4 = TableManager.Instance;
        this_00 = pTVar4.GetLoading_rscTables();
        this_01 = new();
        iVar3 = 0;
        while (true)
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (iVar3))
            {
                break;
            }
            auStack_98 = this_00[iVar3];
            iVar7 = auStack_98.mLevel_min;
            pUVar5 = UserInfo.Instance;
            auStack_190 = pUVar5.UserInfoObj;
            if ((auStack_190.mLevel) < (iVar7))
            {
                iVar3 = (iVar3) + (1);
                continue;
            }
            pUVar5 = UserInfo.Instance;
            auStack_190 = pUVar5.UserInfoObj;
            iVar7 = auStack_190.mLevel;
            auStack_98 = this_00[iVar3];
            if ((auStack_98.mLevel_max) < (iVar7))
            {
                iVar3 = (iVar3) + (1);
                continue;
            }
            auStack_190_rsc = this_00[iVar3];
            switch (auStack_190_rsc.mCondition)
            {
                case Loading_rscTable.CONDITION.NONE:
                    auStack_98 = this_00[iVar3];
                    auStack_190_rsc = auStack_98;
                    this_01.Add(auStack_190_rsc);
                    break;
                case Loading_rscTable.CONDITION.CHAPTER_ID:
                    auStack_98 = this_00[iVar3];
                    iVar7 = auStack_98.mCondition_value;
                    pGVar6 = GameInfo.Instance;
                    auStack_190_chp = pGVar6.CurrentChapter;
                    if ((iVar7) == (auStack_190_chp.mID))
                    {
                        auStack_98 = this_00[iVar3];
                        auStack_190_rsc = auStack_98;
                        this_01.Add(auStack_190_rsc);
                    }
                    break;
                case Loading_rscTable.CONDITION.DUNGEON_STAGE:
                    auStack_98 = this_00[iVar3];
                    iVar7 = auStack_98.mCondition_value;
                    pGVar6 = GameInfo.Instance;
                    auStack_190_stg = pGVar6.CurrentStage;
                    if ((iVar7) == (auStack_190_stg.mID))
                    {
                        auStack_98 = this_00[iVar3];
                        auStack_190_rsc = auStack_98;
                        this_01.Add(auStack_190_rsc);
                    }
                    break;
                case Loading_rscTable.CONDITION.ATTACK_RANGE:
                    auStack_190_rsc = this_00[iVar3];
                    if (((auStack_190_rsc.mCondition_value) == (this.OEGPPKIBHGG.mContdition_value)) && ((this.OEGPPKIBHGG.mCondition) == LoadingTable.CONDITION.ATTACK_RANGE))
                    {
                        auStack_98 = this_00[iVar3];
                        auStack_190_rsc = auStack_98;
                        this_01.Add(auStack_190_rsc);
                    }
                    break;
            }
            iVar3 = (iVar3) + (1);
        }
        iVar2 = this_01.Count;
        if ((iVar2) == (0))
        {
            LogClass.DebugLogWarning("No loading_rsc found for loading UI", null);
            this_01 = this_00;
        }
        iVar3 = 0;
        iVar7_c = 0;
        while (true)
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (iVar3))
            {
                break;
            }
            auStack_190_rsc = this_01[iVar3];
            if ((iVar7_c) < (auStack_190_rsc.mCondition))
            {
                auStack_190_rsc = this_01[iVar3];
                iVar7_c = auStack_190_rsc.mCondition;
            }
            iVar3 = (iVar3) + (1);
        }
        iVar3 = 0;
        while (true)
        {
            iVar2 = this_01.Count;
            if ((iVar2) <= (iVar3))
            {
                break;
            }
            auStack_190_rsc = this_01[iVar3];
            if ((auStack_190_rsc.mCondition) < (iVar7_c))
            {
                this_01.RemoveAt(iVar3);
                iVar3 = (iVar3) + (-(1));
            }
            iVar3 = (iVar3) + (1);
        }
        pTVar4 = TableManager.Instance;
        bVar1 = pTVar4.IsBlockedFunctionControl("201_7_1");
        iVar3 = 0;
        if (!(bVar1))
        {
            var DStack_68 = ServerTimeInfo.GetServerCurrentTime(true);
            iVar3 = DStack_68.Month;
            if (((iVar3) < (6)) || 8 < iVar3)
            {
                iVar3 = this_01.Count;
            }
        }
        // WARN: i had to screw with this a lot to satisfy goto's.
        // it's very possible this code is incorrect.
        do
        {
            iVar3 = (iVar3) + (-(1));
            while ((-(1)) < (iVar3))
            {
                auStack_190_rsc = this_01[iVar3];
                bVar1 = auStack_190_rsc.mId == "22";
                if (!(bVar1))
                {
                    auStack_190_rsc = this_01[iVar3];
                    bVar1 = auStack_190_rsc.mId == "23";
                    if (bVar1)
                    {
                        iVar2 = this_01.Count;
                        if ((1) < (iVar2))
                        {
                            this_01.RemoveAt(iVar3);
                        }
                    }
                }
                else
                {
                    iVar2 = this_01.Count;
                    if ((1) < (iVar2))
                    {
                        this_01.RemoveAt(iVar3);
                    }
                }
                iVar3 = (iVar3) + (-(1));
            }
            this_02 = RandomClass.Instance;
            iVar2 = this_01.Count;
            iVar2 = this_02.Random_BaseInt(0, iVar2, false);
            if ((this_01) != (null))
            {
                return this_01[iVar2];
            }
            auStack_190_rsc = this_01[iVar3];
            bVar1 = auStack_190_rsc.mId == "23";
            if (bVar1)
            {
                iVar2 = this_01.Count;
                if ((1) < (iVar2))
                {
                    this_01.RemoveAt(iVar3);
                }
            }
        } while (true);
    }

    public LoadingTable GetLoadingTable()
    {
        int iVar1;
        TableManager this_00;
        List<LoadingTable> this_01;
        List<LoadingTable> this_02;
        UserInfo pUVar2;
        GameInfo pGVar3;
        RandomClass this_03;
        LoadingTable.CONDITION iVar4;
        int iVar5;
        LoadingTable GStack_80;
        LoadingTable auStack_180;
        UserInfoObj auStack_180_user;

        this_00 = TableManager.Instance;
        this_01 = this_00.GetLoadingTables();
        this_02 = new();
        iVar5 = 0;
        do
        {
            iVar1 = this_01.Count;
            if ((iVar1) <= (iVar5))
            {
                iVar1 = this_02.Count;
                if ((iVar1) == (0))
                {
                    LogClass.DebugLogWarning("There are no loading tables!", null);
                    this_02 = this_01;
                }
                iVar5 = 0;
                iVar4 = LoadingTable.CONDITION.NONE;
                while (true)
                {
                    iVar1 = this_02.Count;
                    if ((iVar1) <= (iVar5))
                    {
                        break;
                    }
                    auStack_180 = this_02[iVar5];
                    if ((iVar4) < (auStack_180.mCondition))
                    {
                        auStack_180 = this_02[iVar5];
                        iVar4 = auStack_180.mCondition;
                    }
                    iVar5 = (iVar5) + (1);
                }
                iVar5 = 0;
                while (true)
                {
                    iVar1 = this_02.Count;
                    if ((iVar1) <= (iVar5))
                    {
                        break;
                    }
                    auStack_180 = this_02[iVar5];
                    if ((auStack_180.mCondition) < (iVar4))
                    {
                        this_02.RemoveAt(iVar5);
                        iVar5 = (iVar5) + (-(1));
                    }
                    iVar5 = (iVar5) + (1);
                }
                this_03 = RandomClass.Instance;
                if ((this_02) != (null))
                {
                    iVar1 = this_02.Count;
                    iVar1 = this_03.Random_BaseInt(0, iVar1, false);
                    if ((this_02) != (null))
                    {
                        return this_02[iVar1];
                    }
                }
            }
            GStack_80 = this_01[iVar5];
            var iVar4_i = GStack_80.mLevel_min;
            pUVar2 = UserInfo.Instance;
            auStack_180_user = pUVar2.UserInfoObj;
            if ((iVar4_i) <= (auStack_180_user.mLevel))
            {
                pUVar2 = UserInfo.Instance;
                auStack_180_user = pUVar2.UserInfoObj;
                iVar4_i = auStack_180_user.mLevel;
                GStack_80 = this_01[iVar5];
                if ((GStack_80.mLevel_max) < (iVar4_i))
                {
                    iVar5 = (iVar5) + (1);
                    continue;
                }
                auStack_180 = this_01[iVar5];
                int inner_mid = 0;
                switch (auStack_180.mCondition)
                {
                    case LoadingTable.CONDITION.NONE:
                    case LoadingTable.CONDITION.ATTACK_RANGE:
                        GStack_80 = this_01[iVar5];
                        auStack_180 = GStack_80;
                        this_02.Add(auStack_180);
                        iVar5 = (iVar5) + (1);
                        continue;
                    case LoadingTable.CONDITION.CHAPTER_ID:
                        GStack_80 = this_01[iVar5];
                        iVar4_i = GStack_80.mContdition_value;
                        pGVar3 = GameInfo.Instance;
                        inner_mid = pGVar3.CurrentChapter.mID;
                        break;
                    case LoadingTable.CONDITION.DUNGEON_STAGE:
                        GStack_80 = this_01[iVar5];
                        iVar4_i = GStack_80.mContdition_value;
                        pGVar3 = GameInfo.Instance;
                        inner_mid = pGVar3.CurrentStage.mID;
                        break;
                    default:
                        iVar5 = (iVar5) + (1);
                        continue;
                }
                if ((iVar4_i) == (inner_mid))
                {
                    GStack_80 = this_01[iVar5];
                    auStack_180 = GStack_80;
                    this_02.Add(auStack_180);
                }
            }
            iVar5 = (iVar5) + (1);
        } while (true);
    }

}