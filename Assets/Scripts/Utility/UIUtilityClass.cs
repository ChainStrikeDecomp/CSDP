using Goto;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tutorial;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;
using static UIRect;

public class UIUtilityClass
{
    private static readonly string KENFCJPGHAG;
    private static readonly string CABBFFNICNE;
    private static readonly string OCIKCOPBIEG;
    private static readonly string MEFMMIIIECI;
    private static readonly string LOFGNBACJFJ;
    private static readonly string DCIHLDPFENK;
    private static readonly string AFFGPLACPCC;
    private static readonly string OCCMKGLGMEL;
    private static readonly string HPILHODBELG;
    private static readonly string FGGHDNMFNMJ;
    private static readonly string AEBMCOINPAL;
    private static readonly string CBGBLMNDNDH;
    private static readonly string KANNGPLLAPI;
    private static readonly string IEJFPCLIKGE;
    private static readonly string NBPBJPGNJPG;
    private static readonly string OHINKNMCALN;
    private static readonly string KENOGJGJPCO;
    private static readonly string BGMOHJPOGFD;
    private static readonly string ACLPKPNFNJK;
    private static readonly string IHACGFBKMBD;
    private static readonly string DCJDLBGCGPI;
    private static readonly string KIKCPJKBANE;
    private static readonly string JAOLPPEGLEM;
    private static readonly string IFOHCDGBHKF;
    private static readonly string CIFLCOHNNOH;
    public static readonly int WORLD_BOSS_ATTACK_COMMON_EQUIP;

    public static void Resolution_1(UIRect ACCOIFOFCHO, Transform DONECJAPPHF, GameDefine.DeviceScreenTableDataStr CDFBHCACHFI, Transform FHKGDJFLLPL, Transform IBNKMPLPCIK, Camera ABNFLBGGMOM)
    {
        bool bVar1;
        bool bVar2;
        string pSVar3;
        Transform pTVar4;
        AnchorPoint pUVar5;
        float fVar6;

        bVar2 = CDFBHCACHFI.mNotch;
        pTVar4 = ACCOIFOFCHO.bottomAnchor.target;
        bVar1 = pTVar4 == DONECJAPPHF;
        if (bVar1)
        {
            pTVar4 = FHKGDJFLLPL;
            if ((bVar2) == (false))
            {
                pUVar5 = ACCOIFOFCHO.bottomAnchor;
            } else
            {
                pSVar3 = ACCOIFOFCHO.tag;
                bVar1 = pSVar3.Equals("UIResolutionBackground");
                if (bVar1)
                {
                    fVar6 = ACCOIFOFCHO.bottomAnchor.relative;
                    if (((fVar6) == (0.5)) || ((fVar6) != (1.0)))
                    {
                        pUVar5 = ACCOIFOFCHO.bottomAnchor;
                    }
                    else
                    {
                        fVar6 = ACCOIFOFCHO.bottomAnchor.relative;
                        if (((fVar6) == (0.5)) || ((fVar6) != (1.0)))
                        {
                            pUVar5 = ACCOIFOFCHO.bottomAnchor;
                        } 
                        else
                        {
                            pUVar5 = ACCOIFOFCHO.bottomAnchor;
                            pTVar4 = IBNKMPLPCIK;
                        }
                    }
                }
                else
                {
                    pSVar3 = ACCOIFOFCHO.tag;
                    bVar1 = pSVar3.Equals("UIResolutionScrollView");
                    if (bVar1)
                    {
                        pUVar5 = ACCOIFOFCHO.bottomAnchor;
                    } 
                    else
                    {
                        pSVar3 = ACCOIFOFCHO.tag;
                        bVar1 = pSVar3.Equals("UIResolutionImage");
                        pUVar5 = ACCOIFOFCHO.bottomAnchor;
                        if (!(bVar1))
                        {
                            pTVar4 = IBNKMPLPCIK;
                        }
                    }
                }
            }
            pUVar5.target = pTVar4;
            ACCOIFOFCHO.bottomAnchor.targetCam = ABNFLBGGMOM;
        }
        pTVar4 = ACCOIFOFCHO.leftAnchor.target;
        bVar1 = pTVar4 == DONECJAPPHF;
        if (bVar1)
        {
            if ((bVar2) == (false))
            {
                ACCOIFOFCHO.leftAnchor.target = FHKGDJFLLPL;
            }
            else
            {
                pSVar3 = ACCOIFOFCHO.tag;
                bVar1 = pSVar3.Equals("UIResolutionScrollView");
                pUVar5 = ACCOIFOFCHO.leftAnchor;
                if (bVar1)
                {
                    pUVar5.target = FHKGDJFLLPL;
                }
                else
                {
                    pUVar5.target = IBNKMPLPCIK;
                }
            }
            ACCOIFOFCHO.leftAnchor.targetCam = ABNFLBGGMOM;
        }
        pTVar4 = ACCOIFOFCHO.rightAnchor.target;
        bVar1 = pTVar4 == DONECJAPPHF;
        if (bVar1)
        {
            if ((bVar2) == (false))
            {
                ACCOIFOFCHO.rightAnchor.target = FHKGDJFLLPL;
            }
            else
            {
                pSVar3 = ACCOIFOFCHO.tag;
                bVar1 = pSVar3.Equals("UIResolutionScrollView");
                pUVar5 = ACCOIFOFCHO.rightAnchor;
                if (bVar1)
                {
                    pUVar5.target = FHKGDJFLLPL;
                }
                else
                {
                    pUVar5.target = IBNKMPLPCIK;
                }
            }
            ACCOIFOFCHO.rightAnchor.targetCam = ABNFLBGGMOM;
        }
        pTVar4 = ACCOIFOFCHO.topAnchor.target;
        bVar1 = pTVar4 == DONECJAPPHF;
        if (!(bVar1))
        {
            return;
        }
        if ((bVar2) == (false))
        {
            pUVar5 = ACCOIFOFCHO.topAnchor;
        }
        else
        {
            pSVar3 = ACCOIFOFCHO.tag;
            bVar2 = pSVar3.Equals("UIResolutionBackground");
            if (bVar2)
            {
                fVar6 = ACCOIFOFCHO.topAnchor.relative;
                if ((((fVar6) != (0.5)) && ((fVar6) != (1.0))) && ((fVar6) == (0.0)))
                {
                    fVar6 = ACCOIFOFCHO.topAnchor.relative;
                    if ((((fVar6) != (0.5)) && ((fVar6) != (1.0))) && ((fVar6) == (0.0)))
                    {
                        pUVar5 = ACCOIFOFCHO.topAnchor;
                        FHKGDJFLLPL = IBNKMPLPCIK;
                        pUVar5.target = FHKGDJFLLPL;
                        if ((ACCOIFOFCHO.topAnchor) != (null))
                        {
                            ACCOIFOFCHO.topAnchor.targetCam = ABNFLBGGMOM;
                            return;
                        }
                        return;
                    }
                }
                pUVar5 = ACCOIFOFCHO.topAnchor;
                pUVar5.target = FHKGDJFLLPL;
                if ((ACCOIFOFCHO.topAnchor) != (null))
                {
                    ACCOIFOFCHO.topAnchor.targetCam = ABNFLBGGMOM;
                    return;
                }
                return;
            }
            pSVar3 = ACCOIFOFCHO.tag;
            bVar2 = pSVar3.Equals("UIResolutionScrollView");
            if (!(bVar2))
            {
                pSVar3 = ACCOIFOFCHO.tag;
                bVar2 = pSVar3.Equals("UIResolutionImage");
                pUVar5 = ACCOIFOFCHO.topAnchor;
                if (!(bVar2))
                {
                    FHKGDJFLLPL = IBNKMPLPCIK;
                }
                pUVar5.target = FHKGDJFLLPL;
                if ((ACCOIFOFCHO.topAnchor) != (null))
                {
                    ACCOIFOFCHO.topAnchor.targetCam = ABNFLBGGMOM;
                    return;
                }
                return;
            }
            pUVar5 = ACCOIFOFCHO.topAnchor;
            FHKGDJFLLPL = IBNKMPLPCIK;
        }

        pUVar5.target = FHKGDJFLLPL;
        if ((ACCOIFOFCHO.topAnchor) != (null))
        {
            ACCOIFOFCHO.topAnchor.targetCam = ABNFLBGGMOM;
            return;
        }
        return;
    }

    public static void CheckFlickMotion(float NBBDCCHOLEN, float JLJFNKBLPKK, Action CLMJEMIFADL)
    {
        UserInfo pUVar1;
        float fVar2;

        pUVar1 = UserInfo.Instance;
        fVar2 = pUVar1.Drag_Check_Tick;
        if ((NBBDCCHOLEN) <= (fVar2))
        {
            pUVar1 = UserInfo.Instance;
            fVar2 = pUVar1.Drag_Check_MoveAmount;
            if (((CLMJEMIFADL) != (null)) && ((fVar2) <= (JLJFNKBLPKK)))
            {
                CLMJEMIFADL.Invoke();
                return;
            }
        }
        return;
    }


    static UIUtilityClass()
    {
        UIUtilityClass.KENFCJPGHAG = "ui_common_star";
        UIUtilityClass.CABBFFNICNE = "ui_common_star-2";
        UIUtilityClass.OCIKCOPBIEG = "ui_common_star-3";
        UIUtilityClass.MEFMMIIIECI = "ui_comm_portrait_p";
        UIUtilityClass.LOFGNBACJFJ = "ui_comm_portrait_e";
        UIUtilityClass.DCIHLDPFENK = "ui_common_mark-1";
        UIUtilityClass.AFFGPLACPCC = "ui_common_mark-2";
        UIUtilityClass.OCCMKGLGMEL = "ui_common_mark-3";
        UIUtilityClass.HPILHODBELG = "ui_common_mark-4";
        UIUtilityClass.FGGHDNMFNMJ = "ui_common_mark-5";
        UIUtilityClass.AEBMCOINPAL = "ui_common_mark-p1";
        UIUtilityClass.CBGBLMNDNDH = "ui_common_mark-p2";
        UIUtilityClass.KANNGPLLAPI = "ui_common_mark-p3";
        UIUtilityClass.IEJFPCLIKGE = "ui_common_mark-p4";
        UIUtilityClass.NBPBJPGNJPG = "ui_common_mark-p5";
        UIUtilityClass.OHINKNMCALN = "ui_common_mark-p-small";
        UIUtilityClass.KENOGJGJPCO = "ui_common_mark-e1";
        UIUtilityClass.BGMOHJPOGFD = "ui_common_mark-e2";
        UIUtilityClass.ACLPKPNFNJK = "ui_common_mark-e3";
        UIUtilityClass.IHACGFBKMBD = "ui_common_mark-e4";
        UIUtilityClass.DCJDLBGCGPI = "ui_common_mark-e5";
        UIUtilityClass.KIKCPJKBANE = "ui_common_mark-e-small";
        UIUtilityClass.JAOLPPEGLEM = "ui_star_1";
        UIUtilityClass.IFOHCDGBHKF = "ui_star_2";
        UIUtilityClass.CIFLCOHNNOH = "ui_star_3";
        UIUtilityClass.WORLD_BOSS_ATTACK_COMMON_EQUIP = 0x271a;
        return;
    }

    public static UISprite SetTextImageSprite(Transform OHJPMCMDAFE)
    {
        bool bVar1;
        UISprite AFGHGGHIJIN;

        bVar1 = OHJPMCMDAFE != null;
        AFGHGGHIJIN = null;
        if (bVar1)
        {
            AFGHGGHIJIN = OHJPMCMDAFE.GetComponent<UISprite>();
            UIUtilityClass.SetTextImageSprite(AFGHGGHIJIN);
        }
        return AFGHGGHIJIN;
    }

    public static UISprite SetTextImageSprite(UISprite AFGHGGHIJIN)
    {
        bool bVar2;
        UIAtlas pIVar3;
        TableManager this_01;
        string pSVar4;
        UIAtlas this_00;
        char[] separator;
        string[] pSVar6;
        UIAtlas LNENGBAHBKI;
        string value;
        GameDefine.DescriptionImageTableStr GVar7;
        string method_00;

        bVar2 = AFGHGGHIJIN != null;
        if (!(bVar2))
        {
            return AFGHGGHIJIN;
        }
        pIVar3 = AFGHGGHIJIN.atlas;
        if ((pIVar3) == (null))
        {
            return AFGHGGHIJIN;
        }
        this_01 = TableManager.Instance;
        pSVar4 = AFGHGGHIJIN.spriteName;
        GVar7 = this_01.GetDescriptionImageStr(pSVar4);
        value = GVar7.mSpriteName;
        pSVar4 = GVar7.mAtlasPath;
        this_00 = AFGHGGHIJIN.atlas;
        method_00 = null;
        if ((this_00) != (null))
        {
            method_00 = this_00.name;
        }
        bVar2 = string.IsNullOrEmpty(pSVar4);
        if (!(bVar2))
        {
            bVar2 = pSVar4.Equals(method_00);
            if (!(bVar2))
            {
                separator = new char[1];
                separator[0] = '/';
                pSVar6 = pSVar4.Split(separator);
                bVar2 = pSVar6[0].Equals(method_00);
                if (!(bVar2))
                {
                    LNENGBAHBKI = UIUtilityClass.LoadAtlas(pSVar4);
                    AFGHGGHIJIN.atlas = LNENGBAHBKI;
                }
            }
        }
        bVar2 = string.IsNullOrEmpty(value);
        if (!(bVar2))
        {
            pSVar4 = AFGHGGHIJIN.spriteName;
            bVar2 = value.Equals(pSVar4);
            if (!(bVar2))
            {
                AFGHGGHIJIN.spriteName = value;
                AFGHGGHIJIN.MakePixelPerfect();
            }
        }
        return AFGHGGHIJIN;
    }

    public static UIAtlas LoadAtlas(string IKJABLBJKOG)
    {
        UPResourceManager this_00;
        UIAtlas pUVar1;

        this_00 = UPResourceManager.Instance;
        pUVar1 = this_00.LoadComponentLimit<UIAtlas>(IKJABLBJKOG, 1, null);
        return pUVar1;
    }

    public static float CalcUserLevelPercent(float IMDELPKHBKF, float EGHCAGIMICJ, bool MIKHMANCDAB)
    {
        bool bVar1;
        TableManager this_00;
        float fVar2;

        fVar2 = 0.0f;
        if ((EGHCAGIMICJ) != (0.0))
        {
            fVar2 = (IMDELPKHBKF) / (EGHCAGIMICJ);
        }
        if (MIKHMANCDAB)
        {
            this_00 = TableManager.Instance;
            bVar1 = this_00.IsBlockedFunctionControl("201_7_5");
            if (!(bVar1))
            {
                if (fVar2 == 1.0f)
                {
                    fVar2 = 0.995f;
                    if (IMDELPKHBKF == EGHCAGIMICJ)
                    {
                        fVar2 = 1.0f;
                    }
                }
            }
        }
        return fVar2;
    }

    public static void SetHelpButton(Transform CJHIHJKMNKJ, int MONNNIMCBIJ)
    {
        bool bVar1;
        UIButton x;
        List<EventDelegate> GKMEFHBPPKM;

        bVar1 = CJHIHJKMNKJ == null;
        if (!(bVar1))
        {
            x = CJHIHJKMNKJ.GetComponent<UIButton>();
            bVar1 = x == null;
            if (!(bVar1))
            {
                GKMEFHBPPKM = x.onClick;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    UIManager this_00;
                    UI_Settings_Help this_01;

                    this_00 = UIManager.Instance;
                    this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Settings_Help) as UI_Settings_Help;
                    this_01.Init(MONNNIMCBIJ, false, null);
                });
                return;
            }
        }
        return;
    }

    public static void SetPlayableRival(GameObject IHDCCOJMFME)
    {
        long lVar1;
        bool bVar2;
        int iVar3;
        List<StageStr> this_01;
        GameInfo pGVar4;
        TableManager this_00;
        DateTime t1;
        DateTime t2;
        int index;
        int iVar6;
        GameDefine.GameTableDataStr GVar7;
        StageStr local_288;
        DungeonStageObj GStack_190;
        StageStr local_158;

        this_01 = UIUtilityClass.GetRivalStages();
        index = 0;
        iVar6 = 0;
        while (true)
        {
            iVar3 = this_01.Count;
            if ((iVar3) <= (index))
            {
                UtilityClass.SetActiveSafe(IHDCCOJMFME, (0) < (iVar6));
                return;
            }
            pGVar4 = GameInfo.Instance;
            local_158 = this_01[index];
            GStack_190 = pGVar4.GetStageInProgress(local_158.mID);
            lVar1 = GStack_190.mEndTime;
            this_00 = TableManager.Instance;
            if ((this_01) == (null))
            {
                break;
            }
            local_288 = this_01[index];
            GVar7 = this_00.GetGameInfo(0x31128, local_288.mID);
            t1 = ServerTimeInfo.TempTimestampToDateTime((lVar1) + (GVar7.mValue01));
            t2 = ServerTimeInfo.TempGetServerTime();
            bVar2 = t1 < t2;
            if (bVar2)
            {
                pGVar4 = GameInfo.Instance;
                local_158 = this_01[index];
                bVar2 = pGVar4.IsClearedStage(local_158.mOpen_condition, true);
                iVar6 = (iVar6) + (bVar2 ? 1 : 0);
            }
            index = (index) + (1);
        }
    }

    public static List<GameDefine.StageStr> GetRivalStages()
    {
        bool bVar7;
        int iVar8;
        TableManager pTVar9;
        ChapterStr[] pGVar10;
        List<StageStr> pLVar11;
        List<StageStr> pLVar13;
        GameInfo this_01;
        int iVar16;
        uint uVar17;
        StageStr GStack_350;
        StageStr auStack_254;

        auStack_254 = new();
        pTVar9 = TableManager.Instance;
        pGVar10 = pTVar9.GetChapters(GameDefine.ChapterType.Rival);
        pLVar11 = new();
        uVar17 = 0;
        while (true)
        {
            if ((pGVar10.Length) <= (uVar17))
            {
                break;
            }
            pTVar9 = TableManager.Instance;
            pLVar13 = pTVar9.GetStageList(pGVar10[uVar17].mID);
            pLVar11.AddRange(pLVar13);
            uVar17 = (uVar17) + (1);
        }
        pLVar13 = new();
        iVar16 = 0;
        while (true)
        {
            iVar8 = pLVar11.Count;
            if ((iVar8) <= (iVar16))
            {
                break;
            }
            auStack_254 = pLVar11[iVar16];
            if (auStack_254.mStage_type == ESTAGE_TYPE.RIVAL)
            {
                GStack_350 = pLVar11[iVar16];
                pLVar13.Add(GStack_350);
            }
            iVar16 = (iVar16) + (1);
        }
        pLVar13.Sort((x, y) =>
        {
            if (x.mID < y.mID) return -1;
            return y.mID < x.mID ? 1 : 0;
        });
        pLVar11 = new();
        iVar16 = 0;
        while (true)
        {
            iVar8 = pLVar13.Count;
            if ((iVar8) <= (iVar16))
            {
                break;
            }
            auStack_254 = pLVar13[iVar16];
            if (auStack_254.mNext_stage == 0)
            {
                GStack_350 = pLVar13[iVar16];
                pLVar11.Add(GStack_350);
            }
            iVar16 = (iVar16) + (1);
        }
        pLVar13 = new();
        iVar16 = 0;
        do
        {
            iVar8 = pLVar11.Count;
            if ((iVar8) <= (iVar16))
            {
                return pLVar13;
            }
            auStack_254 = pLVar11[iVar16];
            while (true)
            {
                this_01 = GameInfo.Instance;
                bVar7 = this_01.IsClearedStage(auStack_254.mOpen_condition, true);
                if (bVar7)
                {
                    GStack_350 = auStack_254;
                    pLVar13.Add(auStack_254);
                    iVar16 = (iVar16) + (1);
                    break;
                }
                if (auStack_254.mPrev_stage == (0))
                {
                    pLVar13.Add(auStack_254);
                    iVar16 = (iVar16) + (1);
                    break;
                }
                pTVar9 = TableManager.Instance;
                auStack_254 = pTVar9.GetStage_1(auStack_254.mPrev_stage);
            }
        } while (true);
    }

    public static string GetRemainTimeShortText(TimeSpan ILCBCFCLFLA)
    {
        throw new NotImplementedException();
    }

    public static void SetSprite(string BGJPPJGAGKJ, UISprite AFGHGGHIJIN)
    {
        bool bVar1;
        GameObject BGPFPBHEKJL;
        char[] separator;
        string[] pSVar3;
        UIAtlas LNENGBAHBKI;
        string IKJABLBJKOG;

        bVar1 = AFGHGGHIJIN != null;
        if (!(bVar1))
        {
            return;
        }
        bVar1 = string.IsNullOrEmpty(BGJPPJGAGKJ);
        if (!(bVar1))
        {
            bVar1 = BGJPPJGAGKJ.Equals("0");
            if (!(bVar1))
            {
                separator = new char[1];
                separator[0] = '#';
                pSVar3 = BGJPPJGAGKJ.Split(separator);
                if ((1) < (pSVar3.Length))
                {
                    IKJABLBJKOG = pSVar3[0];
                    LNENGBAHBKI = UIUtilityClass.LoadAtlas(IKJABLBJKOG);
                    AFGHGGHIJIN.atlas = LNENGBAHBKI;
                    AFGHGGHIJIN.spriteName = pSVar3[1];
                }
                BGPFPBHEKJL = AFGHGGHIJIN.gameObject;
                bVar1 = true;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar1);
                return;
            }
        }
        BGPFPBHEKJL = AFGHGGHIJIN.gameObject;
        bVar1 = false;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar1);
        return;
    }

    public static void GotoScene(ActionPack HOEKIKJFBFP, bool LIJDJPINDEC, bool AFDKOAIAINK, GameDefine.ELOADING_DESCRIPTION_TYPE JBJAIONCGEF)
    {
        bool bVar1;
        BattleRule this_00;
        UPTutorialManager this_01;
        UPSceneManager this_02;

        bVar1 = ToMove.IsRunning;
        if (bVar1)
        {
            return;
        }
        this_00 = BattleRule.Instance;
        this_00.NotifyEnd_BattleResult();
        Flag.EnumBattleResult = GameDefine.EBATTLE_RESULT_TYPE.NONE;
        this_01 = UPTutorialManager.Instance;
        bVar1 = this_01.IsRunning;
        if (bVar1)
        {
            ToMove.Excute(HOEKIKJFBFP.mType, LIJDJPINDEC, HOEKIKJFBFP.mValue1, HOEKIKJFBFP.mValue2);
            return;
        }
        this_02 = UPSceneManager.Instance;
        this_02.BeginFade(() =>
        {
            ToMove.Excute(HOEKIKJFBFP.mType, LIJDJPINDEC, HOEKIKJFBFP.mValue1, HOEKIKJFBFP.mValue2);
        }, 0.1f, AFDKOAIAINK, JBJAIONCGEF);
        return;
    }

}
