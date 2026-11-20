using Goto;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Tutorial;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static Goto.ToMove;
using static UIManager;
using static UIRect;
using static UPSceneManager;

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
        bool bVar1;
        int iVar3;
        TableManager pTVar5;
        string pSVar6;
        string pSVar10;
        int uVar12;
        int piVar14;
        int iStack_6c;
        TimeSpan TStack_68;

        TStack_68 = ILCBCFCLFLA;
        pSVar10 = string.Empty;
        var plVar4 = new string[3];
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common0043");
        plVar4[0] = pSVar6;
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("common0044");
        plVar4[1] = pSVar6;
        pTVar5 = TableManager.Instance;
        if ((pTVar5) != (null))
        {
            pSVar6 = pTVar5.GetDescription("common0045");
            plVar4[2] = pSVar6;
            var lVar7 = new int[3];
            var uVar2 = Inlined.FUN_00fafb4c(TStack_68);
            lVar7[0] = uVar2;
            uVar2 = Inlined.FUN_00fafb78(TStack_68);
            lVar7[1] = uVar2;
            uVar2 = Inlined.FUN_00fafbc0(TStack_68);
            uVar12 = lVar7.Length;
            lVar7[2] = uVar2;
            if ((uVar12) != (0))
            {
                var uVar9 = Inlined.FUN_024e61bc(lVar7[0], 0);
                if (uVar9)
                {
                    uVar9 = Inlined.FUN_024e61bc(lVar7[1], 0);
                    if (uVar9)
                    {
                        uVar9 = Inlined.FUN_024e61bc(lVar7[2], 0);
                        if (uVar9)
                        {
                            pTVar5 = TableManager.Instance;
                            if ((pTVar5) != (null))
                            {
                                pSVar10 = pTVar5.GetDescription("game_option_097");
                                pSVar10 = UtilityClass.StrFormat(" {0}", pSVar10);
                                return pSVar10;
                            }
                        }
                    }
                }
                iVar3 = Inlined.FUN_00fafb4c(TStack_68);
                if ((iVar3) < (1))
                {
                    if ((1) < plVar4.Length)
                    {
                        uVar12 = 1;
                        do
                        {
                            var lVar15 = uVar12;
                            piVar14 = lVar7[lVar15];
                            if ((0) < (piVar14))
                            {
                                bVar1 = string.IsNullOrEmpty(pSVar10);
                                iStack_6c = piVar14;
                                if (bVar1)
                                {
                                    pSVar10 = UtilityClass.StrFormat_1("{0:00}{1}", iStack_6c, plVar4[lVar15]);
                                }
                                else
                                {
                                    pSVar10 = UtilityClass.StrFormat_2("{0} {1:00}{2}", pSVar10, iStack_6c, plVar4[lVar15]);
                                }
                            }
                            uVar12 = (uVar12) + (1);
                        } while ((uVar12) < plVar4.Length);
                    }
                }
                else if (0 < plVar4.Length - 1)
                {
                    uVar12 = 0;
                    do
                    {
                        var lVar15 = uVar12;
                        piVar14 = lVar7[lVar15];
                        if ((0) < (piVar14))
                        {
                            bVar1 = string.IsNullOrEmpty(pSVar10);
                            iStack_6c = piVar14;
                            if (bVar1)
                            {
                                pSVar10 = UtilityClass.StrFormat_1("{0:00}{1}", iStack_6c, plVar4[lVar15]);
                            }
                            else
                            {
                                pSVar10 = UtilityClass.StrFormat_2("{0} {1:00}{2}", pSVar10, iStack_6c, plVar4[lVar15]);
                            }
                        }
                        uVar12 = (uVar12) + (1);
                    } while ((uVar12) < (plVar4.Length + (-(1))));
                }
                return pSVar10;
            }
        }
        return string.Empty;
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

    public static int GetCombatPower(int ODPHBOANMFA, int NIJBKGIKGEP, int ODIBFCIBNMM, List<EquipmentObj> HCHCKCGKCCE, int EEIGDBEGHGG, int KDOKMHPKKFB)
    {
        int iVar1;
        TableManager this_00;
        BattlePawnStatStr GStack_340;
        BattlePawnStatStr auStack_2a0;
        EquipmentCostumeStr local_200;
        BattlePawnStatStr GStack_1d0;
        EquipmentCostumeStr local_130;
        CharacterTableStr GStack_108;

        this_00 = TableManager.Instance;
        GStack_108 = this_00.GetCharacterTable(ODPHBOANMFA);
        local_130 = new();
        local_200 = local_130;
        GStack_1d0 = UtilityClass.GetStat_Total(ODPHBOANMFA, NIJBKGIKGEP, ODIBFCIBNMM, HCHCKCGKCCE, GStack_108.mCharacterStatType, 0, local_200, KDOKMHPKKFB);
        auStack_2a0 = GStack_1d0;
        GStack_340 = auStack_2a0;
        iVar1 = UIUtilityClass.CalculateCombatPower(ODPHBOANMFA, EEIGDBEGHGG, GStack_340);
        return iVar1;
    }

    public static int CalculateCombatPower(int ODPHBOANMFA, int EEIGDBEGHGG, BattlePawnStatStr PEBPMBBMIEP)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        ObscuredInt value;
        byte bVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        TableManager pTVar13;
        object IPJKHGDPJFJ;
        object IBCMBJBAJOD;
        object FJIFEIABLFE;
        string message;
        float fVar15;
        GameDefine.CombatPowerTable GVar16;
        GameDefine.CombatPowerTable GVar17;
        GameDefine.CombatPowerTable GVar18;
        GameDefine.CombatPowerTable GVar19;
        GameDefine.CombatPowerTable GVar20;
        CharacterTableStr local_1f0;
        GameDefine.CharacterTableStr auStack_138;
        float local_78;
        int local_74;

        pTVar13 = TableManager.Instance;
        local_1f0 = pTVar13.GetCharacterTable(ODPHBOANMFA);
        auStack_138 = local_1f0;
        pTVar13 = TableManager.Instance;
        GVar16 = pTVar13.GetCombatPowerTable(1);
        iVar5 = Mathf.FloorToInt(10.0f);
        pTVar13 = TableManager.Instance;
        GVar17 = pTVar13.GetCombatPowerTable(2);
        iVar6 = Mathf.FloorToInt(10.0f);
        pTVar13 = TableManager.Instance;
        GVar18 = pTVar13.GetCombatPowerTable(2);
        iVar7 = Mathf.FloorToInt(10.0f);
        pTVar13 = TableManager.Instance;
        GVar19 = pTVar13.GetCombatPowerTable(3);
        iVar8 = Mathf.FloorToInt(10.0f);
        pTVar13 = TableManager.Instance;
        GVar20 = pTVar13.GetCombatPowerTable(4);
        iVar9 = Mathf.FloorToInt(10.0f);
        pTVar13 = TableManager.Instance;
        iVar1 = (iVar6) * (GVar17.mValue_1);
        iVar2 = (iVar7) * (GVar18.mValue_2);
        iVar3 = (iVar9) * (GVar20.mValue_1);
        GVar17 = pTVar13.GetCombatPowerTable(5);
        iVar6 = Mathf.FloorToInt(10.0f);
        value = PEBPMBBMIEP.mAttackValue;
        iVar7 = value;
        bVar4 = auStack_138.mBorn_grade;

        iVar10 = FUN_01a258dc(auStack_138);

        if ((auStack_138.mIsAwaken) == false)
        {
            iVar3 = 0;
        }
        iVar5 = Mathf.FloorToInt((((iVar2) + (((iVar5) * (GVar16.mValue_1)) + ((iVar3) + ((((bVar4) - (1)) * (iVar1)) + ((iVar8) * ((GVar19.mValue_1) * ((EEIGDBEGHGG) - (iVar10)))))))) * (iVar7)) * (0.001f));
        iVar7 = PEBPMBBMIEP.mCriticalRate;
        iVar8 = Mathf.FloorToInt(10.0f);
        iVar9 = Mathf.FloorToInt(1000.0f);
        iVar11 = PEBPMBBMIEP.mCriticalDamageRate;
        iVar12 = Mathf.FloorToInt(10.0f);
        iVar7 = Mathf.FloorToInt(((iVar8) * ((iVar7) * ((iVar9) + ((iVar12) * (iVar11))))) * (0.001f));
        iVar8 = Mathf.FloorToInt(1000.0f);
        iVar5 = Mathf.FloorToInt((((iVar8) + (iVar7)) * (iVar5)) * (0.001f));
        iVar7 = PEBPMBBMIEP.mCoopAttackValue;
        iVar6 = Mathf.FloorToInt(((iVar6) * ((GVar17.mValue_1) * (iVar7))) * (0.001f));
        pTVar13 = TableManager.Instance;
        GVar16 = pTVar13.GetCombatPowerTable(6);
        iVar7 = Mathf.FloorToInt(10.0f);
        pTVar13 = TableManager.Instance;
        GVar17 = pTVar13.GetCombatPowerTable(7);
        iVar8 = Mathf.FloorToInt(10.0f);
        iVar3 = (iVar8) * (GVar17.mValue_1);
        pTVar13 = TableManager.Instance;
        GVar17 = pTVar13.GetCombatPowerTable(8);
        iVar8 = Mathf.FloorToInt(10.0f);
        iVar9 = PEBPMBBMIEP.mDefenseValue;
        iVar9 = Mathf.FloorToInt((iVar9) * (1000.0f));
        iVar10 = 0;
        if ((iVar3) != (0))
        {
            iVar10 = (iVar9) / (iVar3);
        }
        iVar9 = Mathf.FloorToInt(iVar10);
        fVar15 = (iVar7) * (GVar16.mValue_1);
        iVar7 = Mathf.FloorToInt(((iVar9) * (1000.0f)) + (fVar15));
        iVar8 = Mathf.FloorToInt(((iVar8) * (GVar17.mValue_1)) * (0.001f));
        iVar9 = Mathf.FloorToInt((fVar15) * (0.001f));
        iVar11 = PEBPMBBMIEP.mHPValue;
        iVar3 = 0;
        if (((iVar9) * (iVar8)) != (0))
        {
            iVar3 = (iVar7) / ((iVar9) * (iVar8));
        }
        iVar7 = Mathf.FloorToInt(((iVar3) * (iVar11)) * (0.001f));
        pTVar13 = TableManager.Instance;
        GVar16 = pTVar13.GetCombatPowerTable(9);
        iVar8 = Mathf.FloorToInt(10.0f);
        pTVar13 = TableManager.Instance;
        GVar17 = pTVar13.GetCombatPowerTable(10);
        iVar9 = Mathf.FloorToInt(10.0f);
        iVar11 = PEBPMBBMIEP.mSpellHitRate;
        iVar12 = PEBPMBBMIEP.mSpellResistanceRate;
        iVar8 = Mathf.FloorToInt((((iVar8) * ((GVar16.mValue_1) * (iVar11))) + ((iVar9) * ((GVar17.mValue_1) * (iVar12)))) * (0.001f));
        iVar3 = (iVar6) + ((iVar5) + ((iVar7) + (iVar8)));
        local_1f0.mTranscendence = ODPHBOANMFA;
        IPJKHGDPJFJ = local_1f0.ToString();
        local_74 = iVar3;
        IBCMBJBAJOD = local_74.ToString();
        iVar5 = Mathf.FloorToInt((iVar2) + (((auStack_138.mBorn_grade) - (1)) * (iVar1)));
        local_78 = (iVar5) * (0.001f);
        FJIFEIABLFE = local_78.ToString();
        message = UtilityClass.StrFormat("GetCombatPower ID: {0}, Power: {1}, Extra: {2}", IPJKHGDPJFJ, IBCMBJBAJOD, FJIFEIABLFE);
        LogClass.DebugLog(message, LogClass.EDEBUG_CATEGORY.DEBUG_BATTLE, 0, null);
        return iVar3;
    }

    private static int FUN_01a258dc(GameDefine.CharacterTableStr auStack_138)
    {
        var index = 0;
        var iVar2_ = 0;
        while (true)
        {
            var iVar1_ = auStack_138.mSkillInfoList.Count;
            if (iVar1_ <= index) break;
            var GVar3 = auStack_138.mSkillInfoList[index];
            if (GVar3.mNaturalTypeEnum == ESKILL_NATURAL_TYPE.NORMAL_SKILL)
            {
                iVar2_ += 1;
            }
            index += 1;
        }
        return iVar2_;
    }

    public static int GetTotalNormalSKillLv(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        int iVar2;
        TableManager this_00;
        uint uVar4;
        int[] pIVar5;
        long lVar6;
        CharacterTableStr GStack_1b0;
        CharacterTableStr GStack_f8;

        this_00 = TableManager.Instance;
        GStack_1b0 = this_00.GetCharacterTable(EANLOPNHBIE.mID);
        GStack_f8 = GStack_1b0;
        iVar1 = FUN_01a258dc(GStack_f8);

        if ((iVar1) < (1))
        {
            iVar1 = 0;
        }
        else
        {
            iVar1 = 0;
            uVar4 = 0;
            do
            {
                pIVar5 = EANLOPNHBIE.mSkillLevels;
                lVar6 = uVar4;
                uVar4 = (uVar4) + (1);
                iVar1 = (pIVar5[lVar6]) + (iVar1);
                iVar2 = FUN_01a258dc(GStack_f8);
            } while ((uVar4) < (iVar2));
        }
        return iVar1;
    }

    public static void SetScale(Transform OHJPMCMDAFE)
    {
        bool bVar1;
        int iVar2;
        UIManager pUVar3;
        UIRoot this_01;
        Transform this_00;
        Vector3 VVar4;
        Vector3 value;

        pUVar3 = UIManager.Instance;
        bVar1 = pUVar3.IsMoreThanDefaultRatio();
        if (!(bVar1))
        {
            return;
        }
        pUVar3 = UIManager.Instance;
        this_01 = pUVar3.mUiRoot;
        iVar2 = this_01.activeHeight;
        VVar4 = OHJPMCMDAFE.localScale;
        value.z = VVar4.z;
        this_00 = OHJPMCMDAFE.transform;
        value.y = ((iVar2) / (1280.0f)) * (VVar4.y);
        value.x = ((iVar2) / (1280.0f)) * (VVar4.x);
        this_00.localScale = value;
        return;
    }

    public static String GetFlagName(string GJBLMBNFIIE)
    {
        bool bVar1;
        UserInfo this_01;
        string this_00;
        UserInfoObj GStack_108;

        bVar1 = string.IsNullOrEmpty(GJBLMBNFIIE);
        this_00 = "default_flag";
        if (!(bVar1))
        {
            this_01 = UserInfo.Instance;
            GStack_108 = this_01.UserInfoObj;
            bVar1 = GStack_108.mCountry.Equals("TW");
            this_00 = GJBLMBNFIIE.ToUpper();
            if (!(bVar1))
            {
                bVar1 = this_00.Equals("TW");
                this_00 = "GLOBAL_TW";
                if (!(bVar1))
                {
                    this_00 = GJBLMBNFIIE.ToUpper();
                }
            }
        }
        return this_00;
    }

    public static List<FriendRepresentativeObj> GetSortedFriendRepObjs(List<FriendRepresentativeObj> DBMKPGFABDJ, GameDefine.ESORT_ORDER HJPNBNKHEJO, GameDefine.ESORT_DIRECTION NJCBOPDJKFA)
    {
        int uVar1;

        uVar1 = (int) NJCBOPDJKFA;
        if ((uVar1) != (int) ESORT_DIRECTION.INCREASE)
        {
            uVar1 = -1;
        }
        var nDirection = uVar1;
        switch (HJPNBNKHEJO)
        {
            case GameDefine.ESORT_ORDER.GRADE:
                DBMKPGFABDJ.Sort((BLJCFGBHGPC, PCOGMMOIOAG) =>
                {
                    int KLNBJIGCNCJ;
                    int iVar1;
                    int iVar2;
                    int iVar3 = 0;
                    TableManager pTVar4;
                    bool uVar5;
                    CharacterObj pGVar9;
                    CharacterTableStr GStack_460;
                    CharacterTableStr GStack_3a8;
                    FriendRepresentativeObj aiStack_2f0;
                    CharacterTableStr auStack_1d8;
                    CharacterObj auStack_120;

                    auStack_1d8 = new();
                    aiStack_2f0 = BLJCFGBHGPC;
                    auStack_120 = aiStack_2f0.mCharObj;
                    iVar2 = PCOGMMOIOAG.mCharObj.mUID;
                    KLNBJIGCNCJ = PCOGMMOIOAG.mCharObj.mID;
                    iVar1 = PCOGMMOIOAG.mCharObj.mLevel;
                    pTVar4 = TableManager.Instance;
                    GStack_3a8 = pTVar4.GetCharacterTable(auStack_120.mID);
                    auStack_1d8 = GStack_3a8;
                    pTVar4 = TableManager.Instance;
                    GStack_460 = pTVar4.GetCharacterTable(KLNBJIGCNCJ);
                    uVar5 = auStack_1d8.mGrade == GStack_460.mGrade;
                    if (!uVar5)
                    {
                        iVar3 = auStack_1d8.mGrade - GStack_460.mGrade;
                    }
                    else
                    {
                        uVar5 = auStack_1d8.mLegendType.Equals(GStack_460.mLegendType);
                        if (!uVar5)
                        {
                            iVar2 = auStack_1d8.mLegendType.CompareTo(GStack_460.mLegendType);
                            return nDirection * (iVar2);
                        }

                        uVar5 = auStack_1d8.mIsAwaken == GStack_460.mIsAwaken;
                        if (!uVar5)
                        {
                            iVar3 = (auStack_1d8.mIsAwaken ? 1 : 0) - (GStack_460.mIsAwaken ? 1 : 0);
                        }
                        else
                        {
                            uVar5 = auStack_120.mLevel == iVar1;
                            if (uVar5)
                            {
                                uVar5 = auStack_1d8.mAttackRangeTableID == GStack_460.mAttackRangeTableID;
                                if (!uVar5)
                                {
                                    iVar3 = auStack_1d8.mAttackRangeTableID - GStack_460.mAttackRangeTableID;
                                    return nDirection * iVar3;
                                }
                                if (uVar5)
                                {
                                    return 0;
                                }
                                pGVar9 = auStack_120;
                                iVar1 = iVar2;
                            } else
                            {
                                iVar3 = auStack_120.mLevel - iVar1;
                            }
                        }
                    }
                    return nDirection * iVar3;
                });
                return DBMKPGFABDJ;
            case GameDefine.ESORT_ORDER.LEVEL:
                DBMKPGFABDJ.Sort((BLJCFGBHGPC, PCOGMMOIOAG) =>
                {
                    int KLNBJIGCNCJ;
                    int iVar1;
                    int iVar2 = 0;
                    int iVar3;
                    bool uVar4;
                    TableManager pTVar5;
                    CharacterObj pGVar9;
                    CharacterTableStr GStack_3a8;
                    FriendRepresentativeObj auStack_2f0;
                    CharacterTableStr auStack_1d8;
                    CharacterObj auStack_120;

                    auStack_1d8 = new();
                    auStack_2f0 = BLJCFGBHGPC;
                    auStack_120 = auStack_2f0.mCharObj;
                    iVar3 = PCOGMMOIOAG.mCharObj.mUID;
                    KLNBJIGCNCJ = PCOGMMOIOAG.mCharObj.mID;
                    iVar1 = PCOGMMOIOAG.mCharObj.mLevel;
                    uVar4 = auStack_120.mLevel == iVar1;
                    if (uVar4)
                    {
                        pTVar5 = TableManager.Instance;
                        auStack_1d8 = pTVar5.GetCharacterTable(auStack_120.mID);
                        pTVar5 = TableManager.Instance;
                        GStack_3a8 = pTVar5.GetCharacterTable(KLNBJIGCNCJ);
                        uVar4 = auStack_1d8.mGrade == GStack_3a8.mGrade;
                        if (!uVar4)
                        {
                            iVar2 = auStack_1d8.mGrade - GStack_3a8.mGrade;
                            return (nDirection) * (iVar2);
                        }
                        uVar4 = auStack_1d8.mLegendType.Equals(GStack_3a8.mLegendType);
                        if (!uVar4)
                        {
                            iVar3 = auStack_1d8.mLegendType.CompareTo(GStack_3a8.mLegendType);
                            return (nDirection) * (iVar3);
                        }
                        uVar4 = auStack_1d8.mIsAwaken == GStack_3a8.mIsAwaken;
                        if (!uVar4)
                        {
                            iVar2 = (auStack_1d8.mIsAwaken ? 1 : 0) - (GStack_3a8.mIsAwaken ? 1 : 0);
                            return (nDirection) * (iVar2);
                        }
                        uVar4 = auStack_1d8.mAttackRangeTableID == GStack_3a8.mAttackRangeTableID;
                        if (!uVar4)
                        {
                            iVar2 = auStack_1d8.mAttackRangeTableID - GStack_3a8.mAttackRangeTableID;
                            return (nDirection) * (iVar2);
                        }
                        if (uVar4)
                        {
                            return 0;
                        }
                        pGVar9 = auStack_120;
                        iVar1 = iVar3;
                    }
                    return (nDirection) * (iVar2);
                });
                return DBMKPGFABDJ;
            case GameDefine.ESORT_ORDER.RANGE:
                DBMKPGFABDJ.Sort((BLJCFGBHGPC, PCOGMMOIOAG) =>
                {
                    int KLNBJIGCNCJ;
                    int iVar1;
                    int iVar2;
                    int iVar3 = 0;
                    TableManager pTVar4;
                    bool uVar5;
                    CharacterTableStr GStack_460;
                    CharacterTableStr GStack_3a8;
                    FriendRepresentativeObj aiStack_2f0;
                    CharacterTableStr auStack_1d8;
                    CharacterObj auStack_120;

                    auStack_1d8 = new();
                    aiStack_2f0 = BLJCFGBHGPC;
                    auStack_120 = aiStack_2f0.mCharObj;
                    iVar2 = PCOGMMOIOAG.mCharObj.mUID;
                    KLNBJIGCNCJ = PCOGMMOIOAG.mCharObj.mID;
                    iVar1 = PCOGMMOIOAG.mCharObj.mLevel;
                    pTVar4 = TableManager.Instance;
                    GStack_3a8 = pTVar4.GetCharacterTable(auStack_120.mID);
                    auStack_1d8 = GStack_3a8;
                    pTVar4 = TableManager.Instance;
                    GStack_460 = pTVar4.GetCharacterTable(KLNBJIGCNCJ);
                    uVar5 = auStack_1d8.mAttackRangeTableID == GStack_460.mAttackRangeTableID;
                    if (!uVar5)
                    {
                        iVar3 = auStack_1d8.mAttackRangeTableID - GStack_460.mAttackRangeTableID;
                    }
                    else
                    {
                        uVar5 = auStack_1d8.mLegendType.Equals(GStack_460.mLegendType);
                        if (!uVar5)
                        {
                            iVar2 = auStack_1d8.mLegendType.CompareTo(GStack_460.mLegendType);
                            return nDirection * (iVar2);
                        }

                        uVar5 = auStack_1d8.mIsAwaken == GStack_460.mIsAwaken;
                        if (!uVar5)
                        {
                            iVar3 = (auStack_1d8.mIsAwaken ? 1 : 0) - (GStack_460.mIsAwaken ? 1 : 0);
                        }
                        else
                        {
                            uVar5 = auStack_120.mLevel == iVar1;
                            if (uVar5)
                            {
                                return 0;
                            }
                            else
                            {
                                iVar3 = auStack_120.mLevel - iVar1;
                            }
                        }
                    }
                    return nDirection * iVar3;
                });
                return DBMKPGFABDJ;
            case GameDefine.ESORT_ORDER.ATTACK:
                DBMKPGFABDJ.Sort((BLJCFGBHGPC, PCOGMMOIOAG) =>
                {
                    int iVar1;
                    ECHARACTER_STAT_TYPE GVar2;
                    int iVar3;
                    int iVar4;
                    int iVar5;
                    int iVar6;
                    int iVar7;
                    TableManager pTVar8;
                    UserInfo pUVar9;
                    bool uVar10;
                    int pGVar14;
                    List<EquipmentObj> pLVar15;
                    BattlePawnStatStr GStack_c60;
                    EquipmentCostumeStr auStack_bc0;
                    BattlePawnStatStr GStack_b98;
                    EquipmentCostumeStr auStack_af8;
                    CharacterObj GStack_ad0;
                    CharacterObj auStack_a10;
                    BattlePawnStatStr GStack_950;
                    EquipmentCostumeStr auStack_8b0;
                    BattlePawnStatStr GStack_888;
                    EquipmentCostumeStr auStack_7e8;
                    CharacterObj GStack_7c0;
                    CharacterObj auStack_700;
                    CharacterTableStr GStack_640;
                    CharacterTableStr GStack_588;
                    FriendRepresentativeObj auStack_4d0;
                    FriendRepresentativeObj aiStack_3b8;
                    int auStack_29c;
                    CharacterTableStr auStack_298;
                    CharacterObj GStack_1e0;
                    CharacterObj GStack_120;

                    auStack_298 = new();
                    auStack_29c = 0;
                    aiStack_3b8 = BLJCFGBHGPC;
                    GStack_120 = aiStack_3b8.mCharObj;
                    auStack_4d0 = PCOGMMOIOAG;
                    GStack_1e0 = auStack_4d0.mCharObj;
                    pTVar8 = TableManager.Instance;
                    GStack_588 = pTVar8.GetCharacterTable(GStack_120.mID);
                    auStack_298 = GStack_588;
                    pTVar8 = TableManager.Instance;
                    GStack_640 = pTVar8.GetCharacterTable(GStack_1e0.mID);
                    iVar1 = GStack_120.mEnchant_level;
                    iVar6 = GStack_120.mLevel;
                    iVar5 = GStack_120.mID;
                    pLVar15 = BLJCFGBHGPC.mEquipObjs;
                    pUVar9 = UserInfo.Instance;
                    auStack_700 = GStack_120;
                    GStack_7c0 = auStack_700;
                    GVar2 = pUVar9.GetCollectionEffectStat(GStack_7c0);
                    iVar3 = GStack_120.mDirectionList.Count;
                    iVar4 = GStack_120.mUltimate_transcendence_level;
                    auStack_7e8 = GStack_120.mEquipmentCostume;
                    auStack_8b0 = auStack_7e8;
                    GStack_888 = UtilityClass.GetStat_Total(iVar5, iVar6, iVar1, pLVar15, GVar2, iVar3, auStack_8b0, iVar4);
                    iVar4 = GStack_888.mAttackValue;
                    GStack_950 = UtilityClass.GetStat_Set(GStack_120.mID, GStack_120.mLevel, GStack_120.mEnchant_level, BLJCFGBHGPC.mEquipObjs, GStack_120.mUltimate_transcendence_level);
                    iVar3 = GStack_950.mAttackValue;
                    iVar1 = GStack_1e0.mEnchant_level;
                    iVar6 = GStack_1e0.mLevel;
                    iVar5 = GStack_1e0.mID;
                    auStack_29c = (iVar3) + (iVar4);
                    pLVar15 = PCOGMMOIOAG.mEquipObjs;
                    pUVar9 = UserInfo.Instance;
                    auStack_a10 = GStack_1e0;
                    GStack_ad0 = auStack_a10;
                    GVar2 = pUVar9.GetCollectionEffectStat(GStack_ad0);
                    iVar4 = GStack_1e0.mDirectionList.Count;
                    auStack_af8 = GStack_1e0.mEquipmentCostume;
                    auStack_bc0 = auStack_af8;
                    GStack_b98 = UtilityClass.GetStat_Total(iVar5, iVar6, iVar1, pLVar15, GVar2, iVar4, auStack_bc0, GStack_1e0.mUltimate_transcendence_level);
                    iVar5 = GStack_b98.mAttackValue;
                    GStack_c60 = UtilityClass.GetStat_Set(GStack_1e0.mID, GStack_1e0.mLevel, GStack_1e0.mEnchant_level, PCOGMMOIOAG.mEquipObjs, GStack_1e0.mUltimate_transcendence_level);
                    iVar6 = GStack_c60.mAttackValue;
                    iVar7 = (iVar6) + (iVar5);
                    uVar10 = auStack_29c == iVar7;
                    if (!uVar10)
                    {
                        pGVar14 = auStack_29c;
                    }
                    else
                    {
                        uVar10 = auStack_298.mGrade == GStack_640.mGrade;
                        if (!uVar10)
                        {
                            iVar7 = auStack_298.mGrade - GStack_640.mGrade;
                            return nDirection * iVar7;
                        }
                        uVar10 = auStack_298.mLegendType.Equals(GStack_640.mLegendType);
                        if (!uVar10)
                        {
                            iVar5 = auStack_298.mLegendType.CompareTo(GStack_640.mLegendType);
                            return nDirection * (iVar5);
                        }
                        uVar10 = auStack_298.mIsAwaken == GStack_640.mIsAwaken;
                        if (!uVar10)
                        {
                            iVar7 = (auStack_298.mIsAwaken ? 1 : 0) - (GStack_640.mIsAwaken ? 1 : 0);
                            return nDirection * iVar7;
                        }
                        pGVar14 = GStack_120.mLevel;
                        uVar10 = pGVar14 == GStack_1e0.mLevel;
                        iVar7 = GStack_1e0.mLevel;
                        if (uVar10)
                        {
                            uVar10 = auStack_298.mAttackRangeTableID == GStack_640.mAttackRangeTableID;
                            if (!uVar10)
                            {
                                iVar7 = auStack_298.mAttackRangeTableID - GStack_640.mAttackRangeTableID;
                                return nDirection * iVar7;
                            }
                            uVar10 = GStack_120.mUID == GStack_1e0.mUID;
                            if (uVar10)
                            {
                                return 0;
                            }
                            pGVar14 = GStack_120.mUID;
                            iVar7 = GStack_1e0.mUID;
                        }
                    }
                    iVar7 = pGVar14 - iVar7;
                    return nDirection * iVar7;
                });
                return DBMKPGFABDJ;
            case GameDefine.ESORT_ORDER.HP:
                DBMKPGFABDJ.Sort((BLJCFGBHGPC, PCOGMMOIOAG) =>
                {
                    int iVar1;
                    ECHARACTER_STAT_TYPE GVar2;
                    int iVar3;
                    int iVar4;
                    int iVar5;
                    int iVar6;
                    int iVar7;
                    TableManager pTVar8;
                    UserInfo pUVar9;
                    bool uVar10;
                    int pGVar14;
                    List<EquipmentObj> pLVar15;
                    BattlePawnStatStr GStack_c60;
                    EquipmentCostumeStr auStack_bc0;
                    BattlePawnStatStr GStack_b98;
                    EquipmentCostumeStr auStack_af8;
                    CharacterObj GStack_ad0;
                    CharacterObj auStack_a10;
                    BattlePawnStatStr GStack_950;
                    EquipmentCostumeStr auStack_8b0;
                    BattlePawnStatStr GStack_888;
                    EquipmentCostumeStr auStack_7e8;
                    CharacterObj GStack_7c0;
                    CharacterObj auStack_700;
                    CharacterTableStr GStack_640;
                    CharacterTableStr GStack_588;
                    FriendRepresentativeObj auStack_4d0;
                    FriendRepresentativeObj aiStack_3b8;
                    int auStack_29c;
                    CharacterTableStr auStack_298;
                    CharacterObj GStack_1e0;
                    CharacterObj GStack_120;

                    auStack_298 = new();
                    auStack_29c = 0;
                    aiStack_3b8 = BLJCFGBHGPC;
                    GStack_120 = aiStack_3b8.mCharObj;
                    auStack_4d0 = PCOGMMOIOAG;
                    GStack_1e0 = auStack_4d0.mCharObj;
                    pTVar8 = TableManager.Instance;
                    GStack_588 = pTVar8.GetCharacterTable(GStack_120.mID);
                    auStack_298 = GStack_588;
                    pTVar8 = TableManager.Instance;
                    GStack_640 = pTVar8.GetCharacterTable(GStack_1e0.mID);
                    iVar1 = GStack_120.mEnchant_level;
                    iVar6 = GStack_120.mLevel;
                    iVar5 = GStack_120.mID;
                    pLVar15 = BLJCFGBHGPC.mEquipObjs;
                    pUVar9 = UserInfo.Instance;
                    auStack_700 = GStack_120;
                    GStack_7c0 = auStack_700;
                    GVar2 = pUVar9.GetCollectionEffectStat(GStack_7c0);
                    iVar3 = GStack_120.mDirectionList.Count;
                    iVar4 = GStack_120.mUltimate_transcendence_level;
                    auStack_7e8 = GStack_120.mEquipmentCostume;
                    auStack_8b0 = auStack_7e8;
                    GStack_888 = UtilityClass.GetStat_Total(iVar5, iVar6, iVar1, pLVar15, GVar2, iVar3, auStack_8b0, iVar4);
                    iVar4 = GStack_888.mHPValue;
                    GStack_950 = UtilityClass.GetStat_Set(GStack_120.mID, GStack_120.mLevel, GStack_120.mEnchant_level, BLJCFGBHGPC.mEquipObjs, GStack_120.mUltimate_transcendence_level);
                    iVar3 = GStack_950.mHPValue;
                    iVar1 = GStack_1e0.mEnchant_level;
                    iVar6 = GStack_1e0.mLevel;
                    iVar5 = GStack_1e0.mID;
                    auStack_29c = (iVar3) + (iVar4);
                    pLVar15 = PCOGMMOIOAG.mEquipObjs;
                    pUVar9 = UserInfo.Instance;
                    auStack_a10 = GStack_1e0;
                    GStack_ad0 = auStack_a10;
                    GVar2 = pUVar9.GetCollectionEffectStat(GStack_ad0);
                    iVar4 = GStack_1e0.mDirectionList.Count;
                    auStack_af8 = GStack_1e0.mEquipmentCostume;
                    auStack_bc0 = auStack_af8;
                    GStack_b98 = UtilityClass.GetStat_Total(iVar5, iVar6, iVar1, pLVar15, GVar2, iVar4, auStack_bc0, GStack_1e0.mUltimate_transcendence_level);
                    iVar5 = GStack_b98.mHPValue;
                    GStack_c60 = UtilityClass.GetStat_Set(GStack_1e0.mID, GStack_1e0.mLevel, GStack_1e0.mEnchant_level, PCOGMMOIOAG.mEquipObjs, GStack_1e0.mUltimate_transcendence_level);
                    iVar6 = GStack_c60.mHPValue;
                    iVar7 = (iVar6) + (iVar5);
                    uVar10 = auStack_29c == iVar7;
                    if (!uVar10)
                    {
                        pGVar14 = auStack_29c;
                    }
                    else
                    {
                        uVar10 = auStack_298.mGrade == GStack_640.mGrade;
                        if (!uVar10)
                        {
                            iVar7 = auStack_298.mGrade - GStack_640.mGrade;
                            return nDirection * iVar7;
                        }
                        uVar10 = auStack_298.mLegendType.Equals(GStack_640.mLegendType);
                        if (!uVar10)
                        {
                            iVar5 = auStack_298.mLegendType.CompareTo(GStack_640.mLegendType);
                            return nDirection * (iVar5);
                        }
                        uVar10 = auStack_298.mIsAwaken == GStack_640.mIsAwaken;
                        if (!uVar10)
                        {
                            iVar7 = (auStack_298.mIsAwaken ? 1 : 0) - (GStack_640.mIsAwaken ? 1 : 0);
                            return nDirection * iVar7;
                        }
                        pGVar14 = GStack_120.mLevel;
                        uVar10 = pGVar14 == GStack_1e0.mLevel;
                        iVar7 = GStack_1e0.mLevel;
                        if (uVar10)
                        {
                            uVar10 = auStack_298.mAttackRangeTableID == GStack_640.mAttackRangeTableID;
                            if (!uVar10)
                            {
                                iVar7 = auStack_298.mAttackRangeTableID - GStack_640.mAttackRangeTableID;
                                return nDirection * iVar7;
                            }
                            uVar10 = GStack_120.mUID == GStack_1e0.mUID;
                            if (uVar10)
                            {
                                return 0;
                            }
                            pGVar14 = GStack_120.mUID;
                            iVar7 = GStack_1e0.mUID;
                        }
                    }
                    iVar7 = pGVar14 - iVar7;
                    return nDirection * iVar7;
                });
                return DBMKPGFABDJ;
            case GameDefine.ESORT_ORDER.NAME:
                DBMKPGFABDJ.Sort((BLJCFGBHGPC, PCOGMMOIOAG) =>
                {
                    int iVar1;
                    int iVar2;
                    bool bVar3;
                    int iVar4;
                    int iVar5;
                    TableManager pTVar6;
                    bool uVar7;
                    int KLNBJIGCNCJ;
                    int pGVar11;
                    CharacterTableStr GStack_460;
                    CharacterTableStr GStack_3a8;
                    FriendRepresentativeObj aiStack_2f0;
                    CharacterTableStr auStack_1d8;
                    CharacterObj auStack_120;

                    auStack_1d8 = new();
                    aiStack_2f0 = BLJCFGBHGPC;
                    auStack_120 = aiStack_2f0.mCharObj;
                    iVar5 = PCOGMMOIOAG.mCharObj.mUID;
                    KLNBJIGCNCJ = PCOGMMOIOAG.mCharObj.mID;
                    iVar1 = PCOGMMOIOAG.mCharObj.mLevel;
                    iVar2 = PCOGMMOIOAG.mCharObj.mEnchant_level;
                    pTVar6 = TableManager.Instance;
                    GStack_3a8 = pTVar6.GetCharacterTable(auStack_120.mID);
                    auStack_1d8 = GStack_3a8;
                    pTVar6 = TableManager.Instance;
                    GStack_460 = pTVar6.GetCharacterTable(KLNBJIGCNCJ);
                    bVar3 = auStack_1d8.mCharNameStr.Equals(GStack_460.mCharNameStr);
                    if (!(bVar3))
                    {
                        iVar4 = auStack_1d8.mCharNameStr.CompareTo(GStack_460.mCharNameStr);
                        return nDirection * iVar4;
                    }
                    pGVar11 = auStack_120.mID;
                    uVar7 = pGVar11 == KLNBJIGCNCJ;
                    if (uVar7)
                    {
                        uVar7 = auStack_1d8.mGrade == GStack_460.mGrade;
                        if (!uVar7)
                        {
                            iVar4 = auStack_1d8.mGrade - GStack_460.mGrade;
                            return nDirection * iVar4;
                        }
                        uVar7 = auStack_1d8.mLegendType.Equals(GStack_460.mLegendType);
                        if (!uVar7)
                        {
                            iVar5 = auStack_1d8.mLegendType.CompareTo(GStack_460.mLegendType);
                            return (nDirection) * (iVar5);
                        }
                        uVar7 = auStack_1d8.mIsAwaken == GStack_460.mIsAwaken;
                        if (!uVar7)
                        {
                            iVar4 = (auStack_1d8.mIsAwaken ? 1 : 0) - (GStack_460.mIsAwaken ? 1 : 0);
                            return nDirection * iVar4;
                        }
                        pGVar11 = auStack_120.mLevel;
                        uVar7 = pGVar11 == iVar1;
                        KLNBJIGCNCJ = iVar1;
                        if (uVar7)
                        {
                            pGVar11 = auStack_120.mEnchant_level;
                            uVar7 = pGVar11 == iVar2;
                            KLNBJIGCNCJ = iVar2;
                            if (uVar7)
                            {
                                uVar7 = auStack_1d8.mAttackRangeTableID == GStack_460.mAttackRangeTableID;
                                if (!uVar7)
                                {
                                    iVar4 = auStack_1d8.mAttackRangeTableID - GStack_460.mAttackRangeTableID;
                                    return nDirection * iVar4;
                                }
                                uVar7 = auStack_120.mUID == iVar5;
                                if (uVar7)
                                {
                                    return 0;
                                }
                                pGVar11 = auStack_120.mUID;
                                KLNBJIGCNCJ = iVar5;
                            }
                        }
                    }
                    iVar4 = pGVar11 - KLNBJIGCNCJ;
                    return nDirection * iVar4;
                });
                return DBMKPGFABDJ;
            case GameDefine.ESORT_ORDER.COMBATPOWER:
                DBMKPGFABDJ.Sort((BLJCFGBHGPC, PCOGMMOIOAG) =>
                {
                    int ODIBFCIBNMM;
                    int KDOKMHPKKFB;
                    int EEIGDBEGHGG;
                    int iVar2;
                    int iVar3;
                    int iVar4;
                    int iVar5;
                    TableManager pTVar6;
                    UserInfo pUVar7;
                    List<EquipmentObj> pLVar8;
                    bool uVar9;
                    int pGVar13;
                    int NIJBKGIKGEP;
                    CharacterObj auStack_750;
                    CharacterObj GStack_690;
                    CharacterObj auStack_5d0;
                    CharacterTableStr GStack_510;
                    CharacterTableStr GStack_458;
                    FriendRepresentativeObj aiStack_3a0;
                    int auStack_284;
                    CharacterTableStr auStack_280;
                    int[] pIStack_138;
                    CharacterObj iStack_120;

                    auStack_280 = new();
                    auStack_284 = 0;
                    aiStack_3a0 = BLJCFGBHGPC;
                    iStack_120 = aiStack_3a0.mCharObj;
                    iVar2 = PCOGMMOIOAG.mCharObj.mGrade;
                    iVar5 = PCOGMMOIOAG.mCharObj.mUID;
                    iVar3 = PCOGMMOIOAG.mCharObj.mID;
                    NIJBKGIKGEP = PCOGMMOIOAG.mCharObj.mLevel;
                    ODIBFCIBNMM = PCOGMMOIOAG.mCharObj.mEnchant_level;
                    KDOKMHPKKFB = PCOGMMOIOAG.mCharObj.mUltimate_transcendence_level;
                    pIStack_138 = PCOGMMOIOAG.mCharObj.mSkillLevels;
                    pTVar6 = TableManager.Instance;
                    GStack_458 = pTVar6.GetCharacterTable(iStack_120.mID);
                    auStack_280 = GStack_458;
                    pTVar6 = TableManager.Instance;
                    GStack_510 = pTVar6.GetCharacterTable(iVar3);
                    pUVar7 = UserInfo.Instance;
                    pLVar8 = pUVar7.GetInstalledEquips(iStack_120.mUID);
                    auStack_5d0 = iStack_120;
                    GStack_690 = auStack_5d0;
                    EEIGDBEGHGG = UIUtilityClass.GetTotalNormalSKillLv(GStack_690);
                    auStack_284 = UIUtilityClass.GetCombatPower(iStack_120.mID, iStack_120.mLevel, iStack_120.mEnchant_level, pLVar8, EEIGDBEGHGG, iStack_120.mUltimate_transcendence_level);
                    pUVar7 = UserInfo.Instance;
                    pLVar8 = pUVar7.GetInstalledEquips(iVar5);
                    auStack_750 = PCOGMMOIOAG.mCharObj;
                    iVar2 = UIUtilityClass.GetTotalNormalSKillLv(auStack_750);
                    iVar3 = UIUtilityClass.GetCombatPower(iVar3, NIJBKGIKGEP, ODIBFCIBNMM, pLVar8, iVar2, KDOKMHPKKFB);
                    uVar9 = auStack_284 == iVar3;
                    if (!uVar9)
                    {
                        pGVar13 = auStack_284;
                        NIJBKGIKGEP = iVar3;
                    }
                    else
                    {
                        uVar9 = auStack_280.mGrade == GStack_510.mGrade;
                        if (!uVar9)
                        {
                            iVar4 = auStack_280.mGrade - GStack_510.mGrade;
                            return nDirection * iVar4;
                        }
                        
                        if (!uVar9)
                        {
                            iVar5 = auStack_280.mLegendType.CompareTo(GStack_510.mLegendType);
                            return nDirection * (iVar5);
                        }
                        uVar9 = auStack_280.mIsAwaken == GStack_510.mIsAwaken;
                        if (!uVar9)
                        {
                            iVar4 = (auStack_280.mIsAwaken ? 1 : 0) - (GStack_510.mIsAwaken ? 1 : 0);
                            return nDirection * iVar4;
                        }
                        pGVar13 = iStack_120.mLevel;
                        uVar9 = pGVar13 == NIJBKGIKGEP;
                        if (uVar9)
                        {
                            uVar9 = auStack_280.mAttackRangeTableID == GStack_510.mAttackRangeTableID;
                            if (!uVar9)
                            {
                                iVar4 = auStack_280.mAttackRangeTableID - GStack_510.mAttackRangeTableID;
                                return nDirection * iVar4;
                            }
                            uVar9 = iStack_120.mUID == iVar5;
                            if (uVar9)
                            {
                                return 0;
                            }
                            pGVar13 = iStack_120.mUID;
                            NIJBKGIKGEP = iVar5;
                        }
                    }
                    iVar4 = pGVar13 - NIJBKGIKGEP;
                    return nDirection * iVar4;
                });
                return DBMKPGFABDJ;
            case GameDefine.ESORT_ORDER.MATERIAL:
                DBMKPGFABDJ.Sort((BLJCFGBHGPC, PCOGMMOIOAG) =>
                {
                    int iVar1;
                    int KLNBJIGCNCJ;
                    int iVar2;
                    int iVar3 = 0;
                    TableManager pTVar4;
                    bool uVar5;
                    int pGVar6;
                    CharacterTableStr GStack_450;
                    CharacterTableStr GStack_398;
                    FriendRepresentativeObj auStack_2e0;
                    CharacterTableStr auStack_1c8;
                    CharacterObj auStack_110;

                    auStack_1c8 = new();
                    auStack_2e0 = BLJCFGBHGPC;
                    auStack_110 = auStack_2e0.mCharObj;
                    iVar1 = PCOGMMOIOAG.mCharObj.mUID;
                    KLNBJIGCNCJ = PCOGMMOIOAG.mCharObj.mID;
                    iVar2 = PCOGMMOIOAG.mCharObj.mLevel;
                    pTVar4 = TableManager.Instance;
                    GStack_398 = pTVar4.GetCharacterTable(auStack_110.mID);
                    auStack_1c8 = GStack_398;
                    pTVar4 = TableManager.Instance;
                    GStack_450 = pTVar4.GetCharacterTable(KLNBJIGCNCJ);
                    uVar5 = auStack_1c8.mGrade == GStack_450.mGrade;
                    if (!uVar5)
                    {
                        iVar3 = auStack_1c8.mGrade - GStack_450.mGrade;
                    }
                    else
                    {
                        uVar5 = auStack_1c8.mIsAwaken == GStack_450.mIsAwaken;
                        if (!uVar5)
                        {
                            iVar3 = (auStack_1c8.mIsAwaken ? 1 : 0) - (GStack_450.mIsAwaken ? 1 : 0);
                        }
                        else
                        {
                            pGVar6 = auStack_110.mLevel;
                            uVar5 = pGVar6 == iVar2;
                            if (uVar5)
                            {
                                uVar5 = auStack_1c8.mAttackRangeTableID == GStack_450.mAttackRangeTableID;
                                if (!uVar5)
                                {
                                    iVar3 = auStack_1c8.mAttackRangeTableID - GStack_450.mAttackRangeTableID;
                                    return nDirection * (iVar3);
                                }
                                uVar5 = auStack_110.mUID == iVar1;
                                if (uVar5)
                                {
                                    return 0;
                                }
                                pGVar6 = auStack_110.mUID;
                                iVar2 = iVar1;
                            }
                            iVar3 = pGVar6 - iVar2;
                        }
                    }
                    return nDirection * (iVar3);
                });
                return DBMKPGFABDJ;
            default:
                break;
        }
        return DBMKPGFABDJ;
    }

    public static String GetSpriteName_Pattern_2(ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO, EPARTY_TYPE NPOJGFKGIFE, bool CEHHNHMMBAB)
    {
        string ppSVar1;

        switch (NPOJGFKGIFE)
        {
            case GameDefine.EPARTY_TYPE.NEUTRAL:
            case GameDefine.EPARTY_TYPE.ENEMY_FRIEND:
                switch (OMFLOJFMKNO)
                {
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.NONE:
                        if (CEHHNHMMBAB)
                        {
                            ppSVar1 = "ui_common_mark-e-n";
                            return ppSVar1;
                        }
                        break;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.ROOK:
                        ppSVar1 = UIUtilityClass.KENOGJGJPCO;
                        return ppSVar1;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.BISHOP:
                        ppSVar1 = UIUtilityClass.BGMOHJPOGFD;
                        return ppSVar1;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.KING:
                        ppSVar1 = UIUtilityClass.ACLPKPNFNJK;
                        return ppSVar1;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.KNIGHT:
                        ppSVar1 = UIUtilityClass.IHACGFBKMBD;
                        return ppSVar1;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.QUEEN:
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.WIDE_QUEEN:
                        ppSVar1 = UIUtilityClass.DCJDLBGCGPI;
                        return ppSVar1;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.REDUCTION:
                        ppSVar1 = UIUtilityClass.KIKCPJKBANE;
                        return ppSVar1;
                }
                break;
            case GameDefine.EPARTY_TYPE.USER:
            case GameDefine.EPARTY_TYPE.USER_FRIEND:
                switch (OMFLOJFMKNO)
                {
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.ROOK:
                        ppSVar1 = UIUtilityClass.AEBMCOINPAL;
                        break;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.BISHOP:
                        ppSVar1 = UIUtilityClass.CBGBLMNDNDH;
                        break;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.KING:
                        ppSVar1 = UIUtilityClass.KANNGPLLAPI;
                        break;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.KNIGHT:
                        ppSVar1 = UIUtilityClass.IEJFPCLIKGE;
                        break;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.QUEEN:
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.WIDE_QUEEN:
                        ppSVar1 = UIUtilityClass.NBPBJPGNJPG;
                        break;
                    default:
                        ppSVar1 = string.Empty;
                        return ppSVar1;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.REDUCTION:
                        ppSVar1 = UIUtilityClass.OHINKNMCALN;
                        return ppSVar1;
                }
                return ppSVar1;
            case GameDefine.EPARTY_TYPE.ENEMY:
                switch (OMFLOJFMKNO)
                {
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.ROOK:
                        ppSVar1 = UIUtilityClass.KENOGJGJPCO;
                        return ppSVar1;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.BISHOP:
                        ppSVar1 = UIUtilityClass.BGMOHJPOGFD;
                        return ppSVar1;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.KING:
                        ppSVar1 = UIUtilityClass.ACLPKPNFNJK;
                        return ppSVar1;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.KNIGHT:
                        ppSVar1 = UIUtilityClass.IHACGFBKMBD;
                        return ppSVar1;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.QUEEN:
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.WIDE_QUEEN:
                        ppSVar1 = UIUtilityClass.DCJDLBGCGPI;
                        return ppSVar1;
                    case GameDefine.ECHAR_ATTACK_RANGE_TYPE.REDUCTION:
                        ppSVar1 = UIUtilityClass.KIKCPJKBANE;
                        return ppSVar1;
                }
                if (CEHHNHMMBAB)
                {
                    ppSVar1 = "ui_common_mark-e-n";
                    return ppSVar1;
                }
                break;
        }
        ppSVar1 = string.Empty;
        return ppSVar1;
    }

    public static string GetSpriteName_Pattern(ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO)
    {
        string ppSVar1;

        ppSVar1 = "ui_comm_move_8";
        switch (OMFLOJFMKNO)
        {
            case GameDefine.ECHAR_ATTACK_RANGE_TYPE.NONE:
                break;
            case GameDefine.ECHAR_ATTACK_RANGE_TYPE.ROOK:
                ppSVar1 = UIUtilityClass.DCIHLDPFENK;
                break;
            case GameDefine.ECHAR_ATTACK_RANGE_TYPE.BISHOP:
                ppSVar1 = UIUtilityClass.AFFGPLACPCC;
                break;
            case GameDefine.ECHAR_ATTACK_RANGE_TYPE.KING:
                ppSVar1 = UIUtilityClass.OCCMKGLGMEL;
                break;
            case GameDefine.ECHAR_ATTACK_RANGE_TYPE.KNIGHT:
                ppSVar1 = UIUtilityClass.HPILHODBELG;
                break;
            case GameDefine.ECHAR_ATTACK_RANGE_TYPE.QUEEN:
            case GameDefine.ECHAR_ATTACK_RANGE_TYPE.WIDE_QUEEN:
                ppSVar1 = UIUtilityClass.FGGHDNMFNMJ;
                break;
            default:
                ppSVar1 = String.Empty;
                break;
            case GameDefine.ECHAR_ATTACK_RANGE_TYPE.REDUCTION:
                ppSVar1 = "ui_common_mark-small";
                break;
        }
        return ppSVar1;
    }

    public static string GetSpriteName_PatternGimmik(EPARTY_TYPE KEKGGPKAPND)
    {
        string ppSVar1;
        var opts = new string[] { "ui_common_mark-p-n", "ui_common_mark-e-n", "ui_common_mark-p-n", "ui_common_mark-e-n" };
        int index = (int)KEKGGPKAPND - 1;
        if (index < 4)
        {
            ppSVar1 = opts[index];
        }
        else
        {
            ppSVar1 = string.Empty;
        }
        return ppSVar1;
    }

    public static String GetCharStatType(ECHARACTER_STAT_TYPE AAABOICJFBE)
    {
        TableManager this_00;
        string pSVar1;
        string ppSVar2;

        switch (AAABOICJFBE)
        {
            case GameDefine.ECHARACTER_STAT_TYPE.NONE:
                this_00 = TableManager.Instance;
                ppSVar2 = "character_stat_type_txt_00";
                break;
            case GameDefine.ECHARACTER_STAT_TYPE.HP:
                this_00 = TableManager.Instance;
                ppSVar2 = "character_stat_type_txt_01";
                break;
            case GameDefine.ECHARACTER_STAT_TYPE.ATTACK:
                this_00 = TableManager.Instance;
                ppSVar2 = "character_stat_type_txt_02";
                break;
            case GameDefine.ECHARACTER_STAT_TYPE.DEFENSE:
                this_00 = TableManager.Instance;
                ppSVar2 = "character_stat_type_txt_03";
                break;
            case GameDefine.ECHARACTER_STAT_TYPE.SUPPORT:
                this_00 = TableManager.Instance;
                ppSVar2 = "character_stat_type_txt_04";
                break;
            default:
                return string.Empty;
            case GameDefine.ECHARACTER_STAT_TYPE.BOSS:
                this_00 = TableManager.Instance;
                ppSVar2 = "character_stat_type_txt_08";
                break;
            case GameDefine.ECHARACTER_STAT_TYPE.GIMMICK:
                this_00 = TableManager.Instance;
                ppSVar2 = "character_stat_type_txt_09";
                break;
        }
        pSVar1 = this_00.GetDescription(ppSVar2);
        return pSVar1;
    }

    public static GameDefine.ECOMBAT_POWER_LEVEL GetCombatLevel(int PGDDNDHADKL, int HKFPJJNBHKM)
    {
        TableManager pTVar1;
        float fVar4;
        CombatPowerTable GVar5;

        fVar4 = ((PGDDNDHADKL) * (100.0f)) / (HKFPJJNBHKM);
        pTVar1 = TableManager.Instance;
        GVar5 = pTVar1.GetCombatPowerTable(0xf);
        if ((GVar5.mValue_1) <= (fVar4))
        {
            pTVar1 = TableManager.Instance;
            GVar5 = pTVar1.GetCombatPowerTable(0xf);
            if ((fVar4) < (GVar5.mValue_2))
            {
                return GameDefine.ECOMBAT_POWER_LEVEL.VERY_HARD;
            }
        }
        pTVar1 = TableManager.Instance;
        GVar5 = pTVar1.GetCombatPowerTable(0xe);
        if ((GVar5.mValue_1) <= (fVar4))
        {
            pTVar1 = TableManager.Instance;
            GVar5 = pTVar1.GetCombatPowerTable(0xe);
            if ((fVar4) < (GVar5.mValue_2))
            {
                return GameDefine.ECOMBAT_POWER_LEVEL.HARD;
            }
        }
        pTVar1 = TableManager.Instance;
        if ((pTVar1) != (null))
        {
            GVar5 = pTVar1.GetCombatPowerTable(0xd);
            if ((GVar5.mValue_1) <= (fVar4))
            {
                pTVar1 = TableManager.Instance;
                GVar5 = pTVar1.GetCombatPowerTable(0xd);
                if ((fVar4) < (GVar5.mValue_2))
                {
                    return GameDefine.ECOMBAT_POWER_LEVEL.NORMAL;
                }
            }
            pTVar1 = TableManager.Instance;
            GVar5 = pTVar1.GetCombatPowerTable(0xc);
            if ((GVar5.mValue_1) <= (fVar4))
            {
                pTVar1 = TableManager.Instance;
                GVar5 = pTVar1.GetCombatPowerTable(0xc);
                if ((fVar4) < (GVar5.mValue_2))
                {
                    return GameDefine.ECOMBAT_POWER_LEVEL.EASY;
                }
            }
            return GameDefine.ECOMBAT_POWER_LEVEL.VERY_EASY;
        }
        return GameDefine.ECOMBAT_POWER_LEVEL.NONE;
    }

    public static int GetCombatPower_Arranged(List<CharacterObj> IAJBENMNGCK, CharacterObj DPFGFDPPIML)
    {
        int POPKGMBANNF;
        int ABHFMFJJJKM;
        ECHAR_ATTACK_RANGE_TYPE uVar39;
        ECHARACTER_STAT_TYPE FMDDJCAMENP;
        int iVar43;
        int iVar40;
        int iVar41;
        int iVar42;
        TableManager pTVar44;
        UserInfo pUVar45;
        List<EquipmentObj> NAHAAJADCNH;
        bool uVar46;
        int iVar47;
        int index;
        ObscuredInt OVar48;
        ObscuredInt OVar49;
        ObscuredInt OVar50;
        ObscuredInt value;
        ObscuredInt OVar51;
        ObscuredInt value_00;
        ObscuredInt value_01;
        ObscuredInt OVar52;
        ObscuredInt value_02;
        ObscuredInt value_03;
        ObscuredInt OVar53;
        ObscuredInt value_04;
        ObscuredInt OVar54;
        ObscuredInt value_05;
        ObscuredInt value_06;
        ObscuredInt value_07;
        ObscuredInt OVar55;
        ObscuredInt value_08;
        ObscuredInt OVar56;
        ObscuredInt value_09;
        ObscuredInt value_10;
        ObscuredInt OVar57;
        BattlePawnStatStr local_d30;
        CharacterObj GStack_c90;
        EquipmentCostumeStr local_bd0;
        BattlePawnStatStr local_ba0;
        CharacterObj GStack_b00;
        EquipmentCostumeStr local_a40;
        CharacterObj GStack_a18;
        CharacterObj GStack_958;
        CharacterObj GStack_898;
        CharacterObj GStack_7d8;
        CharacterObj local_718;
        CharacterObj GStack_658;
        BattlePawnStatStr local_598;
        CharacterObj GStack_4d8;
        CharacterTableStr GStack_418;
        CharacterTableStr GStack_360;
        CharacterObj GStack_2a8;
        CharacterObj GStack_1e8;
        CharacterTableStr auStack_128;

        auStack_128 = new();
        GStack_1e8 = new();
        if ((DPFGFDPPIML.mID) == (0))
        {
            iVar47 = 0;
        }
        else
        {
            index = 0;
            iVar47 = 0;
            while (true)
            {
                iVar43 = IAJBENMNGCK.Count;
                if ((iVar43) <= (index))
                {
                    break;
                }
                pTVar44 = TableManager.Instance;
                GStack_2a8 = IAJBENMNGCK[index];
                GStack_360 = pTVar44.GetCharacterTable(GStack_2a8.mID);
                pTVar44 = TableManager.Instance;
                GStack_418 = pTVar44.GetCharacterTable(DPFGFDPPIML.mID);
                auStack_128 = GStack_418;
                GStack_4d8 = IAJBENMNGCK[index];
                iVar43 = GStack_4d8.mID;
                var local_598_ch = IAJBENMNGCK[index];
                ABHFMFJJJKM = local_598_ch.mLevel;
                GStack_658 = IAJBENMNGCK[index];
                iVar41 = GStack_658.mEnchant_level;
                pUVar45 = UserInfo.Instance;
                local_718 = IAJBENMNGCK[index];
                NAHAAJADCNH = pUVar45.GetInstalledEquips(local_718.mUID);
                pUVar45 = UserInfo.Instance;
                GStack_7d8 = IAJBENMNGCK[index];
                GStack_898 = GStack_7d8;
                FMDDJCAMENP = pUVar45.GetCollectionEffectStat(GStack_898);
                GStack_958 = IAJBENMNGCK[index];
                iVar40 = GStack_958.mDirectionList.Count;
                GStack_a18 = IAJBENMNGCK[index];
                GStack_1e8 = GStack_a18;
                local_a40 = GStack_1e8.mEquipmentCostume;
                GStack_b00 = IAJBENMNGCK[index];
                iVar42 = GStack_b00.mUltimate_transcendence_level;
                local_bd0 = local_a40;
                local_ba0 = UtilityClass.GetStat_Total(iVar43, ABHFMFJJJKM, iVar41, NAHAAJADCNH, FMDDJCAMENP, iVar40, local_bd0, iVar42);
                OVar56 = local_ba0.mAttackValue;
                uVar46 = false;
                var idx = 0;
                while (true)
                {
                    if (auStack_128.mSkillInfoList.Count <= idx)
                    {
                        break;
                    }
                    var GVar3 = auStack_128.mSkillInfoList[idx];
                    if (GVar3.mNaturalTypeEnum == ESKILL_NATURAL_TYPE.LEADER_SKILL)
                    {
                        uVar46 = true;
                        break;
                    }
                    idx = idx + 1;
                }
                uVar39 = (ECHAR_ATTACK_RANGE_TYPE)GStack_360.mAttackRangeTableID;
                if (!uVar46)
                {
                    iVar43 = 0;
                } else
                {
                    idx = 0;
                    iVar43 = 0;
                    while (true)
                    {
                        if (auStack_128.mSkillInfoList.Count <= idx)
                        {
                            break;
                        }
                        var GVar3 = auStack_128.mSkillInfoList[idx];
                        if (GVar3.mNaturalTypeEnum == ESKILL_NATURAL_TYPE.LEADER_SKILL)
                        {
                            iVar43 = GVar3.mSkillTableID;
                            break;
                        }
                        idx = idx + 1;
                    }
                }
                iVar41 = DPFGFDPPIML.mID;
                POPKGMBANNF = DPFGFDPPIML.mSkill_leader_level;
                local_598 = BattleUtility.GetAddStatByLeaderSkill(uVar39, iVar41, iVar43, POPKGMBANNF);
                OVar48 = local_598.mAttackValue;
                iVar43 = OVar56;
                iVar41 = OVar56;
                iVar40 = OVar48;
                iVar42 = Mathf.FloorToInt(10.0f);
                iVar41 = Mathf.FloorToInt(((iVar40) * ((iVar41) * (iVar42))) * (0.001f));
                OVar48 = iVar41 + iVar43;
                OVar49 = local_ba0.mCoopAttackValue;
                iVar43 = OVar49;
                OVar50 = local_ba0.mCoopAttackValue;
                iVar41 = OVar50;
                OVar51 = local_598.mCoopAttackValue;
                iVar40 = OVar51;
                iVar42 = Mathf.FloorToInt(10.0f);
                iVar41 = Mathf.FloorToInt(((iVar40) * ((iVar41) * (iVar42))) * (0.001f));
                OVar49 = iVar41 + iVar43;
                OVar52 = local_ba0.mCriticalDamageDecreaseRate;
                iVar43 = OVar52;
                OVar53 = local_598.mCriticalDamageDecreaseRate;
                iVar41 = OVar53;
                OVar50 = iVar41 + iVar43;
                OVar57 = local_ba0.mCriticalDamageRate;
                iVar43 = OVar57;
                value = local_598.mCriticalDamageRate;
                iVar41 = value;
                OVar51 = iVar41 + iVar43;
                value_00 = local_ba0.mCriticalDefenseRate;
                iVar43 = value_00;
                value_01 = local_598.mCriticalDefenseRate;
                iVar41 = value_01;
                OVar52 = iVar41 + iVar43;
                value_02 = local_ba0.mCriticalRate;
                iVar43 = value_02;
                value_03 = local_598.mCriticalRate;
                iVar41 = value_03;
                OVar53 = iVar41 + iVar43;
                OVar55 = local_ba0.mDefenseValue;
                OVar54 = local_ba0.mDefenseValue;
                iVar43 = OVar54;
                iVar41 = OVar55;
                value_04 = local_598.mDefenseValue;
                iVar40 = value_04;
                iVar42 = Mathf.FloorToInt(10.0f);
                iVar41 = Mathf.FloorToInt(((iVar40) * ((iVar41) * (iVar42))) * (0.001f));
                OVar54 = iVar41 + iVar43;
                value_05 = local_ba0.mHPValue;
                iVar43 = value_05;
                value_06 = local_ba0.mHPValue;
                iVar41 = value_06;
                value_07 = local_598.mHPValue;
                iVar40 = value_07;
                iVar42 = Mathf.FloorToInt(10.0f);
                iVar41 = Mathf.FloorToInt(((iVar40) * ((iVar41) * (iVar42))) * (0.001f));
                OVar55 = iVar41 + iVar43;
                value_08 = local_ba0.mSpellHitRate;
                iVar43 = value_08;
                OVar56 = local_598.mSpellHitRate;
                iVar41 = OVar56;
                OVar56 = iVar41 + iVar43;
                value_09 = local_ba0.mSpellResistanceRate;
                iVar43 = value_09;
                value_10 = local_598.mSpellResistanceRate;
                iVar41 = value_10;
                OVar57 = iVar41 + iVar43;
                GStack_2a8 = IAJBENMNGCK[index];
                iVar43 = GStack_2a8.mID;
                GStack_4d8 = IAJBENMNGCK[index];
                GStack_c90 = GStack_4d8;
                iVar41 = UIUtilityClass.GetTotalNormalSKillLv(GStack_c90);
                local_d30.mHPValue = OVar55;
                local_d30.mSpellResistanceRate = OVar57;
                local_d30.mSpellHitRate = OVar56;
                local_d30.mAttackValue = OVar48;
                local_d30.mCoopAttackValue = OVar49;
                local_d30.mCriticalDamageDecreaseRate = OVar50;
                local_d30.mCriticalDamageRate = OVar51;
                local_d30.mCriticalDefenseRate = OVar52;
                local_d30.mCriticalRate = OVar53;
                local_d30.mDefenseValue = OVar54;
                iVar43 = UIUtilityClass.CalculateCombatPower(iVar43, iVar41, local_d30);
                iVar47 = (iVar43) + (iVar47);
                index = (index) + (1);
            }
        }
        return iVar47;
    }

    public static int GetNeedTicket()
    {
        GameInfo pGVar1;
        UserInfo this_00;
        bool uVar4;
        GmsHotTimeEventObj local_178;
        StageStr GStack_158;

        pGVar1 = GameInfo.Instance;
        GStack_158 = pGVar1.CurrentStage;
        if ((GStack_158.mTicket_type) == EGAME_GOODS_TYPE.PVE_TICKET)
        {
            this_00 = UserInfo.Instance;
            pGVar1 = GameInfo.Instance;
            var GStack_158_ch = pGVar1.CurrentChapter;
            local_178 = this_00.GetGmsHotTimeEvent(GStack_158_ch.mType, GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.FREE_STAMINA);
            var local_60 = local_178;
            uVar4 = local_60.Equals(new GmsHotTimeEventObj());
            if (!uVar4)
            {
                return 0;
            }
        }
        pGVar1 = GameInfo.Instance;
        if ((pGVar1) != (null))
        {
            GStack_158 = pGVar1.CurrentStage;
            return GStack_158.mTicket_value;
        }
        return 0;
    }

    public static String GetSpriteName_Grade(bool KFKHBGHGGEE)
    {
        if (KFKHBGHGGEE)
        {
            return UIUtilityClass.CABBFFNICNE;
        }

        return KENFCJPGHAG;
    }

    public static String GetSpriteName_GradeLegend(bool MLBKIHDFDGI)
    {
        if (MLBKIHDFDGI)
        {
            return OCIKCOPBIEG;
        }
        return KENFCJPGHAG;
    }

    public static List<Vector2> CalculateMoveRange(int LICNBJEPMHB, Vector2 BGKHMODOFIN, GameDefine.EDIRECTION GFOIJOCPIHG, int OKONKKACMDM, List<Vector2> DAMBMMOOFIC)
    {
        List<Vector2> pLVar2;
        float fVar15;
        float fVar16;
        Vector2 unaff_x29_98;

        pLVar2 = new();
        var pTVar5 = TableManager.Instance;
        var fStack90 = pTVar5.GetCharacterTable(LICNBJEPMHB);
        var stack60 = pTVar5.GetAttackRangeTable(fStack90.mAttackRangeTableID);
        var uVar2 = stack60.mAttackRangeTypeEnum;
        var this_02 = stack60.mCheckPositionYList;
        var this_01 = stack60.mCheckPositionXList;
        var pIVar1 = stack60.mCheckDirectionValue;
        var uStack14 = stack60.mIsRotThrough;

        var stack18 = pTVar5.GetMapTable(OKONKKACMDM);
        if (uVar2 == ECHAR_ATTACK_RANGE_TYPE.NONE)
        {
            pLVar2.Clear();
            return pLVar2;
        }
        if (uVar2 == ECHAR_ATTACK_RANGE_TYPE.KNIGHT)
        {
            fVar16 = stack18.mHeight;
            var iVar8 = 0;
            fVar15 = stack18.mWidth;

            do
            {
                var iVar4 = this_01.Count;
                if (iVar4 <= iVar8) return pLVar2;
                var fVar10 = this_01[iVar8];
                var fVar11 = this_02[iVar8];
                var fStack90_v = new Vector2(fVar10, fVar11);
                var VVar19 = BattleUtility.ConvertVector2ToInt(fStack90_v);
                fVar10 = VVar19.y;
                fVar11 = VVar19.x;
                unaff_x29_98 = new(fVar11, fVar10);
                if ((fVar11 < 100.0f) && (fVar10 < 100.0f))
                {
                    if (uVar2 == ECHAR_ATTACK_RANGE_TYPE.BOSS_FIXED)
                    {
                        if (GFOIJOCPIHG == EDIRECTION.DIRECTION_RIGHT)
                        {
                            fVar10 = -fVar10;
                            unaff_x29_98 = new(fVar11, fVar10);
                        }
                        else if (GFOIJOCPIHG == EDIRECTION.DIRECTION_LEFT)
                        {
                            fVar11 = -fVar11;
                            unaff_x29_98 = new(fVar11, fVar10);
                        }
                        else if(GFOIJOCPIHG == EDIRECTION.DIRECTION_DOWN)
                        {
                            var fVar12 = -fVar11;
                            fVar11 = -fVar10;
                            fVar10 = fVar12;
                            unaff_x29_98 = new(fVar11, fVar10);
                        }
                    }
                    VVar19 = unaff_x29_98;
                    // there is a Vector2_op_Addition here that I do not understand.
                    // maybe +BGKHMODOFIN? this is the monster placement pos.
                    VVar19 = BattleUtility.ConvertVector2ToInt(BGKHMODOFIN + VVar19);
                    if (0.0f <= VVar19.x && VVar19.y < fVar16 && 0.0f <= VVar19.y && VVar19.x < fVar15)
                    {
                        pLVar2.Add(VVar19);
                    }
                }
                iVar8 += 1;
            } while (true);
        }
        else if (uVar2 == ECHAR_ATTACK_RANGE_TYPE.REDUCTION || uVar2 == ECHAR_ATTACK_RANGE_TYPE.BOSS_FIXED || uVar2 == ECHAR_ATTACK_RANGE_TYPE.BOSS_MOVE_STRAIGHTLINE || uVar2 == ECHAR_ATTACK_RANGE_TYPE.BOSS_MOVE_DIAGONAL || uVar2 == ECHAR_ATTACK_RANGE_TYPE.BOSS_MOVE_JUMP)
        {
            if (uVar2 != ECHAR_ATTACK_RANGE_TYPE.BOSS_FIXED && uVar2 != ECHAR_ATTACK_RANGE_TYPE.BOSS_MOVE_STRAIGHTLINE)
            {
                return pLVar2;
            }
            fVar16 = stack18.mHeight;
            var iVar8 = 0;
            fVar15 = stack18.mWidth;

            do
            {
                var iVar4 = this_01.Count;
                if (iVar4 <= iVar8) return pLVar2;
                var fVar10 = this_01[iVar8];
                var fVar11 = this_02[iVar8];
                var fStack90_v = new Vector2(fVar10, fVar11);
                var VVar19 = BattleUtility.ConvertVector2ToInt(fStack90_v);
                fVar10 = VVar19.y;
                fVar11 = VVar19.x;
                unaff_x29_98 = new(fVar11, fVar10);
                if ((fVar11 < 100.0f) && (fVar10 < 100.0f))
                {
                    if (uVar2 == ECHAR_ATTACK_RANGE_TYPE.BOSS_FIXED)
                    {
                        if (GFOIJOCPIHG == EDIRECTION.DIRECTION_RIGHT)
                        {
                            fVar10 = -fVar10;
                            unaff_x29_98 = new(fVar11, fVar10);
                        }
                        else if (GFOIJOCPIHG == EDIRECTION.DIRECTION_LEFT)
                        {
                            fVar11 = -fVar11;
                            unaff_x29_98 = new(fVar11, fVar10);
                        }
                        else if (GFOIJOCPIHG == EDIRECTION.DIRECTION_DOWN)
                        {
                            var fVar12 = -fVar11;
                            fVar11 = -fVar10;
                            fVar10 = fVar12;
                            unaff_x29_98 = new(fVar11, fVar10);
                        }
                    }
                    VVar19 = unaff_x29_98;
                    // there is a Vector2_op_Addition here that I do not understand.
                    // maybe +BGKHMODOFIN? this is the monster placement pos.
                    VVar19 = BattleUtility.ConvertVector2ToInt(BGKHMODOFIN + VVar19);
                    if (0.0f <= VVar19.x && VVar19.y < fVar16 && 0.0f <= VVar19.y && VVar19.x < fVar15)
                    {
                        pLVar2.Add(VVar19);
                    }
                }
                iVar8 += 1;
            } while (true);
        }

        var uVar9 = 0;
        fVar15 = stack18.mWidth;
        fVar16 = stack18.mHeight;
        do
        {
            if (pIVar1.Length <= uVar9) return pLVar2;
            var pVVar7 = BattleUtility.mArr_Direction;
            var VVar19 = pVVar7[uVar9];
            var iVar8 = 0;
            while(true)
            {
                if (pIVar1[uVar9] <= iVar8) break;
                // another vector addition I don't understand.
                var IMPDMNPAFLN = (VVar19 * (iVar8 + 1)) + BGKHMODOFIN;
                var VVar18 = BattleUtility.ConvertVector2ToInt(IMPDMNPAFLN);
                var fVar10 = VVar18.y;
                if ((((VVar18.x < 0.0f) || (fVar16 <= fVar10)) || (fVar10 < 0.0f)) || (fVar15 <= VVar18.x)) break;
                pLVar2.Add(VVar18);

                if (!uStack14)
                {
                    var index = 0;
                    while (true)
                    {
                        var iVar4 = DAMBMMOOFIC.Count;
                        if (iVar4 <= index) break;
                        var VVar17 = DAMBMMOOFIC[index];
                        var bVar3 = VVar18 == VVar17;
                        index += 1;
                        if (bVar3) goto LAB_019c7318;
                    }
                }
                iVar8 += 1;
            }
        LAB_019c7318:
            uVar9 += 1;
        } while (true);
    }

    public static String GetFormatDescription(string DACPJPKFMAG, object BBKDNMIGAFA)
    {
        TableManager this_00;
        string pSVar1;

        this_00 = TableManager.Instance;
        pSVar1 = this_00.GetDescription(DACPJPKFMAG);
        pSVar1 = string.Format(pSVar1, BBKDNMIGAFA);
        return pSVar1;
    }

    private static bool SBORROW4(int b1, int b2)
    {
        // this is borrowed from https://stackoverflow.com/questions/12870058/determining-borrow-when-subtracting-binary-numbers
        // it's unclear if this is 100% correct.
        bool borrow = false;
        for (long mask = 0x01; mask <= 0x80000000; mask <<= 1)
        {
            if ((b2 & mask) > (b1 & mask))
            {
                borrow = true;
            }
        }
        return borrow;
    }

    public static String GetSkillDescription(int IHPAGGKEFLD, SkillTableStr MJKPKLFIFEJ, int OMAHPJCPLCM)
    {
        string ppSVar1;
        byte bVar2;
        bool bVar3;
        bool bVar4;
        int startIndex;
        TableManager this_00;
        int uVar5;
        string pSVar6;
        SkillTableLevelDataStr GStack_c8;

        this_00 = TableManager.Instance;
        GStack_c8 = this_00.GetSkillTableLevelData(MJKPKLFIFEJ.mTableID, OMAHPJCPLCM);
        bVar2 = MJKPKLFIFEJ.mCharNeedGrade;
        uVar5 = bVar2;
        bVar3 = false;
        bVar4 = false;
        if ((uVar5) != (1))
        {
            bVar3 = ((bVar2) - (IHPAGGKEFLD)) < (0);
            bVar4 = (bVar2) == (IHPAGGKEFLD);
        }
        ppSVar1 = GStack_c8.mDescriptionStr;
        if ((bVar4) || ((bVar3) != (((uVar5) != (1)) && (SBORROW4(uVar5, IHPAGGKEFLD)))))
        {
            ppSVar1 = GStack_c8.mEvoDescriptionStr;
        }
        pSVar6 = ppSVar1;
        startIndex = pSVar6.IndexOf(" ");
        if ((0) < (startIndex))
        {
            pSVar6 = pSVar6.Remove(startIndex, 1);
            pSVar6 = pSVar6.Insert(startIndex, "[ffffff00].[-]");
        }
        return pSVar6;
    }

    public static String GetSpriteName_GetAttackRange(int CKEHIMNGLNM, SkillTableStr MJKPKLFIFEJ, SkillTableLevelDataStr PPJCIBKJBBJ)
    {
        ESKILL_RANGE_TYPE iVar1;
        int iVar2;
        ESKILL_TARGET_TYPE sVar3;
        uint uVar4;
        int uVar5;
        bool bVar6;
        bool bVar7;
        bool bVar8;
        TableManager this_00;
        string pSVar9;
        int iVar10;
        SkillTableLevelDataStr local_c8;
        int mLevel = 0;

        var DAT_0356b280 = new int[] { 0x65, 0x66, 0x67, 0x65, 0x69 };

        pSVar9 = "ui_common_skillarea-{0}";
        uVar4 = (uint)((CKEHIMNGLNM) - (0xbU));
        if ((uVar4) < (5))
        {
            CKEHIMNGLNM = DAT_0356b280[uVar4];
        }
        if (((int)PPJCIBKJBBJ.mRangeTypeEnum) < (3))
        {
            this_00 = TableManager.Instance;
            local_c8 = this_00.GetSkillTableLevelData(MJKPKLFIFEJ.mTableID, 1);
            if ((local_c8.mAdditionalCoolTime) < (1))
            {
                if ((MJKPKLFIFEJ.mIsPassive) == (false))
                {
                    if ((MJKPKLFIFEJ.mIsLeaderSkill) == (false))
                    {
                        sVar3 = PPJCIBKJBBJ.mTargetTypeEnum;
                        iVar10 = (int)sVar3;
                        uVar4 = (uint)((iVar10) - (0x1eU));
                        if ((iVar10) == (0x1e))
                        {
                            mLevel = 5000;
                        }
                        else
                        {
                            iVar1 = PPJCIBKJBBJ.mRangeTypeEnum;
                            iVar2 = PPJCIBKJBBJ.mTargetCount;
                            uVar5 = (iVar10) - (10);
                            if (iVar2 == 1) mLevel = CKEHIMNGLNM;
                            if ((iVar2) != (1) || iVar1 != ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE || 9 < uVar5)
                            {
                                if (((iVar2) != (100)) || (((iVar1) != ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE) || ((9) < (uVar5))))
                                {
                                    if (((iVar2) != (1)) || (((iVar1) != ESKILL_RANGE_TYPE.ALL) || ((9) < (uVar5))))
                                    {
                                        if (((iVar2) != (100)) || (((iVar1) != ESKILL_RANGE_TYPE.ALL) || ((9) < (uVar5))))
                                        {
                                            iVar10 = (int)sVar3;
                                            if ((iVar1) == ESKILL_RANGE_TYPE.CHAR_ATTACK_RANGE)
                                            {
                                                bVar6 = (uint)((iVar10) - (0x14U)) < (0x14);
                                                bVar7 = (uint)((iVar10) - (0x28U)) < (0x28);
                                                bVar8 = (uint)((iVar10) - (100U)) < (100);
                                                if (((iVar2) == (1)) && ((bVar8) || ((bVar7) || ((bVar6) || ((uVar4) < (0x1e))))))
                                                {
                                                    mLevel = (CKEHIMNGLNM) + (200);
                                                    pSVar9 = UtilityClass.StrFormat(pSVar9, mLevel);
                                                    return pSVar9;
                                                }
                                                if (((iVar2) == (100)) && ((bVar8) || ((bVar7) || ((bVar6) || ((uVar4) < (0x1e))))))
                                                {
                                                    mLevel = (CKEHIMNGLNM) + (300);
                                                    pSVar9 = UtilityClass.StrFormat(pSVar9, mLevel);
                                                    return pSVar9;
                                                }
                                            }
                                            if ((iVar1) != ESKILL_RANGE_TYPE.ALL)
                                            {
                                                return string.Empty;
                                            }
                                            bVar6 = (0x13) < (uint)((iVar10) - (0x14U));
                                            bVar7 = (0x27) < (uint)((iVar10) - (0x28U));
                                            bVar8 = (99) < (uint)((iVar10) - (100U));
                                            if (((iVar2) != (1)) || ((bVar8) && ((bVar7) && ((bVar6) && ((0x1d) < (uVar4))))))
                                            {
                                                if (((iVar2) != (100)) || ((bVar8) && ((bVar7) && ((bVar6) && ((0x1d) < (uVar4))))))
                                                {
                                                    return string.Empty;
                                                }
                                                mLevel = 4000;
                                            }
                                            else
                                            {
                                                mLevel = 3000;
                                            }
                                        }
                                        else
                                        {
                                            mLevel = 2000;
                                        }
                                    }
                                    else
                                    {
                                        mLevel = 1000;
                                    }
                                }
                                else
                                {
                                    mLevel = (CKEHIMNGLNM) + (100);
                                }
                            }
                        }
                    }
                    else
                    {
                        mLevel = 1;
                    }
                }
                else
                {
                    mLevel = 2;
                }
                pSVar9 = UtilityClass.StrFormat(pSVar9, mLevel);
                return pSVar9;
            }
        }
        mLevel = 3;
        pSVar9 = UtilityClass.StrFormat(pSVar9, mLevel);
        return pSVar9;
    }

    public static bool IsEnoughEquipSlot(GameDefine.EQUIPMENT_TYPE OGFDFNAAFMB, int ICCHFBBAFKP)
    {
        int iVar2;
        UserInfo pUVar3;
        EquipmentObj[] pGVar4;

        if ((OGFDFNAAFMB) == (GameDefine.EQUIPMENT_TYPE.EQUIP))
        {
            pUVar3 = UserInfo.Instance;
            iVar2 = pUVar3.GetMaxEquipCount();
        }
        else
        {
            pUVar3 = UserInfo.Instance;
            iVar2 = pUVar3.GetMaxRelicCount();
        }
        pUVar3 = UserInfo.Instance;
        pGVar4 = pUVar3.GetUnInstalledEquips_1(OGFDFNAAFMB);
        return ((pGVar4.Length) + (ICCHFBBAFKP)) <= (iVar2);
    }

    public static bool IsValidRepeatStage()
    {
        bool bVar1;
        GameInfo pGVar2;
        GameInfo this_02;
        TableManager this_00;
        UserInfo this_01;
        DungeonLimitTalbeStr GVar3;
        DungeonStageObj auStack_170;
        StageStr auStack_138;

        pGVar2 = GameInfo.Instance;
        this_02 = GameInfo.Instance;
        auStack_138 = this_02.CurrentStage;
        auStack_170 = pGVar2.GetStageInProgress(auStack_138.mID);
        if (auStack_170.mRank == BattleRank.S)
        {
            bVar1 = true;
        }
        else
        {
            pGVar2 = GameInfo.Instance;
            var auStack_138_ch = pGVar2.CurrentChapter;
            if ((auStack_138_ch.mType) == ChapterType.Event)
            {
                this_00 = TableManager.Instance;
                pGVar2 = GameInfo.Instance;
                auStack_138_ch = pGVar2.CurrentChapter;
                GVar3 = this_00.GetDungeonLimitTable(auStack_138_ch.mDungeonLimitId);
                this_01 = UserInfo.Instance;
                var auStack_170_l = this_01.GetDungeonEnterLimitObj(GVar3.id);
                bVar1 = (0) < (auStack_170_l.mLimitCount);
            }
            else
            {
                bVar1 = false;
            }
        }
        return bVar1;
    }

    public static string GetSpriteName_EquipBackground(int BONFCMBAJPH)
    {
        if (BONFCMBAJPH >= 0 && (BONFCMBAJPH) < (5))
        {
            return new string[] { "ui_item_back_01", "ui_item_back_02", "ui_item_back_03", "ui_item_back_04", "ui_item_back_05" }[BONFCMBAJPH];
        }
        return string.Empty;
    }

    public static void SetCommonRsc(UISprite AFGHGGHIJIN, int JBNCBFNHGKH)
    {
        bool bVar2;
        TableManager this_00;
        UIAtlas x;
        string pSVar3;
        string value;
        CommonRscStr GStack_60;

        bVar2 = AFGHGGHIJIN != null;
        if (!(bVar2))
        {
            return;
        }
        this_00 = TableManager.Instance;
        GStack_60 = this_00.GetCommonRscInfo(JBNCBFNHGKH);
        x = UIUtilityClass.LoadAtlas(GStack_60.mRsc1);
        var x_00 = AFGHGGHIJIN.atlas as UIAtlas;
        bVar2 = x != null;
        if (bVar2)
        {
            bVar2 = x_00 != null;
            if (bVar2)
            {
                pSVar3 = x_00.name;
                value = x.name;
                bVar2 = pSVar3.Equals(value);
                if (!(bVar2))
                {
                    AFGHGGHIJIN.atlas = x;
                }
            }
        }
        pSVar3 = AFGHGGHIJIN.spriteName;
        if ((pSVar3) != (null))
        {
            bVar2 = pSVar3.Equals(GStack_60.mRsc1_Sprite);
            if (!(bVar2))
            {
                AFGHGGHIJIN.spriteName = GStack_60.mRsc1_Sprite;
            }
            return;
        }
    }


    public static void SetSprite_EquipSetOption(UISprite DECODEPLDBM, EEQUIPMENT_SET_TYPE BOKHNFODICG)
    {
        string LNENGBAHBKI;

        LNENGBAHBKI = UIUtilityClass.GetSpriteName_EquipSetOption(BOKHNFODICG);
        DECODEPLDBM.spriteName = LNENGBAHBKI;
        return;
    }

    public static string GetSpriteName_EquipSetOption(EEQUIPMENT_SET_TYPE BOKHNFODICG)
    {
        if (BOKHNFODICG >= EEQUIPMENT_SET_TYPE.ATTACK_UP && BOKHNFODICG <= EEQUIPMENT_SET_TYPE.SWOON)
        {
            var index = (int)BOKHNFODICG - 2;
            return new string[] {
                "ui_common_set_icon_01", "ui_common_set_icon_02", "ui_common_set_icon_03", "ui_common_set_icon_04",
                "ui_common_set_icon_05", "ui_common_set_icon_06", "ui_common_set_icon_07", "ui_common_set_icon_08",
                "ui_common_set_icon_09", "ui_common_set_icon_10", "ui_common_set_icon_11", "ui_common_set_icon_12"
            }[index];
        }
        return string.Empty;
    }


    public static void SetSprite_RepresentativeCharacter(int DHNFBELIMPJ, UISprite AFGHGGHIJIN, int AKHHOHBLDIO)
    {
        TableManager pTVar1;
        string auStack_1b0_40;

        if ((AKHHOHBLDIO) < (1))
        {
            if ((DHNFBELIMPJ) < (1))
            {
                return;
            }
            pTVar1 = TableManager.Instance;
            var auStack_1b0 = pTVar1.GetCharRscTable(DHNFBELIMPJ);
            auStack_1b0_40 = auStack_1b0.mPortraitSprite;
        }
        else
        {
            if ((DHNFBELIMPJ) < (1))
            {
                return;
            }
            pTVar1 = TableManager.Instance;
            var auStack_1b0 = pTVar1.GetCharacterTable(DHNFBELIMPJ);
            var auStack_f8 = auStack_1b0;
            var auStack_238 = Inlined.FUN_01a25d58(auStack_f8, AKHHOHBLDIO);
            auStack_1b0_40 = auStack_238.mPortraitSprite;
        }
        UIUtilityClass.SetSprite(auStack_1b0_40, AFGHGGHIJIN);
        return;
    }

    public static string GetSpriteName_PvpGrade(int MBIPNOLBBLM)
    {
        string pSVar1;
        int local_24;

        local_24 = MBIPNOLBBLM;
        pSVar1 = UtilityClass.StrFormat("ui_pvp_rank{0}", local_24);
        return pSVar1;
    }


    public static UISprite SetTextImageSprite_1(Transform t) => SetTextImageSprite(t);

    public static string GetCostumeSortName(UI_CommonSort_Costume.eMENU EODEHPPLFGM)
    {
        TableManager this_00;
        string pSVar1;
        int iStack_24;

        this_00 = TableManager.Instance;
        iStack_24 = ((int)EODEHPPLFGM) + (4);
        var IBCMBJBAJOD = Inlined.FUN_024e6208(iStack_24, "00");
        pSVar1 = UtilityClass.StrFormat_1("{0}{1}", "guardianmanage_06", IBCMBJBAJOD);
        pSVar1 = this_00.GetDescription(pSVar1);
        return pSVar1;
    }

    public static List<AppliedSpellStr> GetSortedAppliedSpells(BattlePawn AJJEPFPPHON)
    {
        int iVar1;
        List<AppliedSpellStr> this_01;
        int IDMNGAEOCBB;
        AppliedSpellStr GStack_3b0;
        AppliedSpellStr GStack_1f8;

        this_01 = new();
        IDMNGAEOCBB = 0;
        while (true)
        {
            iVar1 = AJJEPFPPHON.GetAppliedSpellCount();
            if ((iVar1) <= (IDMNGAEOCBB))
            {
                this_01.Sort((KJOJJBHEJKK, IIJLIKGFOGN) =>
                {
                    int iVar1;
                    iVar1 = Inlined.FUN_024e6118(KJOJJBHEJKK.mKeepTurn_Current, IIJLIKGFOGN.mKeepTurn_Current);
                    return -(iVar1);
                });
                return this_01;
            }
            GStack_3b0 = AJJEPFPPHON.GetAppliedSpell(IDMNGAEOCBB);
            if ((this_01) == (null))
            {
                break;
            }
            GStack_1f8 = GStack_3b0;
            this_01.Add(GStack_1f8);
            IDMNGAEOCBB = (IDMNGAEOCBB) + (1);
        }
        return null;
    }

    public static string GetCharacterPortrait(int AEPPHDCCIFG, EquipmentCostumeStr CJHEOPAAPAC)
    {
        TableManager pTVar6;
        bool uVar9;
        EquipmentCostumeStr local_210;
        CharacterTableStr GStack_108;
        CharRscTableStr auStack_1c0_1 = new();

        GStack_108 = new();
        pTVar6 = TableManager.Instance;
        var auStack_1c0 = pTVar6.GetCharacterTable(AEPPHDCCIFG);
        GStack_108 = auStack_1c0;
        uVar9 = CJHEOPAAPAC.Equals(new EquipmentCostumeStr());
        if (!uVar9)
        {
            local_210 = CJHEOPAAPAC;
            Inlined.FUN_01a25648(ref auStack_1c0_1, GStack_108, local_210);
        }
        else
        {
            pTVar6 = TableManager.Instance;
            auStack_1c0_1 = pTVar6.GetCharRscTable(AEPPHDCCIFG);
        }
        return auStack_1c0_1.mPortraitSprite;
    }

    public static bool IsValidCronousSeriesBattle(int DKFIDMMMPEN)
    {
        GameInfo pGVar1;
        TableManager this_00;
        CronusRecordObj GStack_148;

        if ((DKFIDMMMPEN) == (0))
        {
            pGVar1 = GameInfo.Instance;
            var auStack_128 = pGVar1.CurrentStage;
            DKFIDMMMPEN = auStack_128.mID;
        }
        this_00 = TableManager.Instance;
        var auStack_128_00 = this_00.GetCronustowerInfo(DKFIDMMMPEN);
        pGVar1 = GameInfo.Instance;
        GStack_148 = pGVar1.GetCronusRecordData(auStack_128_00.mGrade);
        return (auStack_128_00.mFloor) <= (GStack_148.mLastFloor);
    }

    public static int GetEquipEnchant(EquipmentObj DKEENLDPPDI)
    {
        int iVar1;

        iVar1 = 0xf;
        if ((DKEENLDPPDI.mEnchantLevel) != (0x10))
        {
            iVar1 = DKEENLDPPDI.mEnchantLevel;
        }
        return iVar1;
    }

    public static string GetDescription_EquipPrefix(GameDefine.EEQUIPMENT_STAT_TYPE CILHICBJAPH)
    {
        TableManager this_00;
        string pSVar1;
        string ppSVar2;

        switch (CILHICBJAPH )
        {
            case GameDefine.EEQUIPMENT_STAT_TYPE.ATTACK:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_prefix_0001";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.ATTACK_RATE:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_prefix_0002";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.DEFENSE:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_prefix_0003";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.DEFENSE_RATE:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_prefix_0004";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.HP:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_prefix_0005";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.HP_RATE:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_prefix_0006";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.COOPATTACK:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_prefix_0007";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.COOPATTACK_RATE:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_prefix_0008";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.CRITICAL_HIT_RATE:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_prefix_0009";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.CRITICAL_DAMAGE_RATE:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_prefix_0010";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.SPELL_HIT_RATE:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_prefix_0011";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.SPELL_RESISTANCE_RATE:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_prefix_0012";
                break;
            default:
                return String.Empty;
        }
        pSVar1 = this_00.GetDescription(ppSVar2);
        return pSVar1;
    }

    public static string GetDescription_EquipSetEffect_Full(EEQUIPMENT_SET_TYPE OGDMNBKFDAK)
    {
        TableManager this_00;
        string pSVar1;
        string ppSVar2;

        switch (OGDMNBKFDAK)
        {
            case GameDefine.EEQUIPMENT_SET_TYPE.ATTACK_UP:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_set_0001";
                break;
            case GameDefine.EEQUIPMENT_SET_TYPE.DEFENSE_UP:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_set_0002";
                break;
            case GameDefine.EEQUIPMENT_SET_TYPE.COOPATTACK_UP:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_set_0003";
                break;
            case GameDefine.EEQUIPMENT_SET_TYPE.HP_UP:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_set_0004";
                break;
            case GameDefine.EEQUIPMENT_SET_TYPE.CRITICAL_HIT_UP:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_set_0005";
                break;
            case GameDefine.EEQUIPMENT_SET_TYPE.CRITICAL_DAMAGE_UP:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_set_0006";
                break;
            case GameDefine.EEQUIPMENT_SET_TYPE.SPELL_HIT_UP:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_set_0007";
                break;
            case GameDefine.EEQUIPMENT_SET_TYPE.SPELL_RESISTANCE_UP:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_set_0008";
                break;
            case GameDefine.EEQUIPMENT_SET_TYPE.COUNTER_ATTACK:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_set_0009";
                break;
            case GameDefine.EEQUIPMENT_SET_TYPE.BLOOD_SUCK:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_set_0010";
                break;
            case GameDefine.EEQUIPMENT_SET_TYPE.DESTROY:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_set_0011";
                break;
            case GameDefine.EEQUIPMENT_SET_TYPE.SWOON:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_set_0012";
                break;
            default:
                return String.Empty;
        }
        pSVar1 = this_00.GetDescription(ppSVar2);
        return pSVar1;
    }

    public static string GetDescription_StatName(GameDefine.EEQUIPMENT_STAT_TYPE EMJMHOGCCFE)
    {
        TableManager this_00;
        string pSVar1;
        string ppSVar2;

        switch (EMJMHOGCCFE)
        {
            case GameDefine.EEQUIPMENT_STAT_TYPE.ATTACK:
            case GameDefine.EEQUIPMENT_STAT_TYPE.ATTACK_RATE:
                this_00 = TableManager.Instance;
                ppSVar2 = "common1001";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.DEFENSE:
            case GameDefine.EEQUIPMENT_STAT_TYPE.DEFENSE_RATE:
                this_00 = TableManager.Instance;
                ppSVar2 = "common1002";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.HP:
            case GameDefine.EEQUIPMENT_STAT_TYPE.HP_RATE:
                this_00 = TableManager.Instance;
                ppSVar2 = "common1004";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.COOPATTACK:
            case GameDefine.EEQUIPMENT_STAT_TYPE.COOPATTACK_RATE:
                this_00 = TableManager.Instance;
                ppSVar2 = "common1003";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.CRITICAL_HIT_RATE:
                this_00 = TableManager.Instance;
                ppSVar2 = "common1005";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.CRITICAL_DAMAGE_RATE:
                this_00 = TableManager.Instance;
                ppSVar2 = "common1006";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.SPELL_HIT_RATE:
                this_00 = TableManager.Instance;
                ppSVar2 = "common1007";
                break;
            case GameDefine.EEQUIPMENT_STAT_TYPE.SPELL_RESISTANCE_RATE:
                this_00 = TableManager.Instance;
                ppSVar2 = "common1008";
                break;
            default:
                return String.Empty;
        }
        pSVar1 = this_00.GetDescription(ppSVar2);
        return pSVar1;
    }

    public static string GetDescription_StatValue_1(GameDefine.EEQUIPMENT_STAT_TYPE EMJMHOGCCFE, int LNENGBAHBKI)
    {
        string pSVar2;
        int local_28;
        int local_24;

        local_24 = LNENGBAHBKI;
        if (EMJMHOGCCFE == EEQUIPMENT_STAT_TYPE.NONE)
        {
            pSVar2 = String.Empty;
        }
        else if (EMJMHOGCCFE == EEQUIPMENT_STAT_TYPE.ATTACK || EMJMHOGCCFE == EEQUIPMENT_STAT_TYPE.DEFENSE || EMJMHOGCCFE == EEQUIPMENT_STAT_TYPE.HP || EMJMHOGCCFE == EEQUIPMENT_STAT_TYPE.COOPATTACK)
        {
            pSVar2 = Inlined.FUN_024e61d4(local_24);
        }
        else
        {
            local_28 = LNENGBAHBKI;
            pSVar2 = UtilityClass.StrFormat("{0}%", local_28);
        }
        return pSVar2;
    }

    public static int GetEquipDismantlePrice(EquipmentObj DKEENLDPPDI)
    {
        TableManager this_00;
        EquipmentGradeTable GStack_88;

        this_00 = TableManager.Instance;
        if ((this_00) != (null))
        {
            GStack_88 = this_00.GetEquipmentGrade(DKEENLDPPDI.mGrade, DKEENLDPPDI.mEnchantLevel);
            if ((DKEENLDPPDI.mSub_opt_value_list) != (null))
            {
                switch (DKEENLDPPDI.mSub_opt_value_list.Length)
                {
                    case 1:
                        GStack_88.mExtract_price = GStack_88.mExtract_price_01;
                        break;
                    case 2:
                        GStack_88.mExtract_price = GStack_88.mExtract_price_02;
                        break;
                    case 3:
                        GStack_88.mExtract_price = GStack_88.mExtract_price_03;
                        break;
                    case 4:
                        GStack_88.mExtract_price = GStack_88.mExtract_price_04;
                        break;
                }
                return GStack_88.mExtract_price;
            }
        }
        return 0;
    }

    public static int GetEquipPrice(EquipmentObj DKEENLDPPDI)
    {
        int uVar1;
        TableManager pTVar2;
        List<EquipmentSet> this_00;
        int iVar4;
        float fVar5;
        EquipmentOptionCountStr GVar6;
        EquipmentSet GStack_140;
        EquipmentMainStr GStack_120;
        EquipmentGradeTable GStack_b8;

        pTVar2 = TableManager.Instance;
        GStack_b8 = pTVar2.GetEquipmentGrade(DKEENLDPPDI.mGrade, DKEENLDPPDI.mEnchantLevel);
        pTVar2 = TableManager.Instance;
        GVar6 = pTVar2.GetEquipmentOptionCount(DKEENLDPPDI.mSub_opt_type_list.Length);
        pTVar2 = TableManager.Instance;
        GStack_120 = pTVar2.GetEquipmentMainTable(DKEENLDPPDI.mID);
        pTVar2 = TableManager.Instance;
        this_00 = pTVar2.GetEquipmentSets(GStack_120.mSetType);
        GStack_140 = this_00[0];
        fVar5 = 0.0f;
        if ((DKEENLDPPDI.mPrefix_opt_type) != (0))
        {
            fVar5 = 0.15f;
        }
        if ((DKEENLDPPDI.mSub_opt_type_list) != (null))
        {
            uVar1 = DKEENLDPPDI.mSub_opt_type_list.Length;
            iVar4 = GStack_140.mSet_weights[uVar1];
            return Mathf.FloorToInt((((((GVar6.mOption_count_weight) / (100.0f)) + ((fVar5) + (((iVar4) / (100.0f)) + (1.0f)))) * (GStack_b8.mSell_price)) / (10.0f)) * (10.0f));
        }
        return 0;
    }

    public static string GetDescription_StatValue(GameDefine.ECHAR_STAT_TYPE EMJMHOGCCFE, int LNENGBAHBKI)
    {
        object IPJKHGDPJFJ;
        string pSVar1;
        int local_24;
        local_24 = LNENGBAHBKI;
        if (EMJMHOGCCFE == ECHAR_STAT_TYPE.ATTACK || EMJMHOGCCFE == ECHAR_STAT_TYPE.DEFENSE || EMJMHOGCCFE == ECHAR_STAT_TYPE.COOP_ATTACK || EMJMHOGCCFE == ECHAR_STAT_TYPE.HP)
        {
            pSVar1 = Inlined.FUN_024e6208(local_24, "N0");
        }
        else
        {
            pSVar1 = "?";
            if (EMJMHOGCCFE != ECHAR_STAT_TYPE.NONE)
            {
                IPJKHGDPJFJ = Inlined.FUN_024e6208(local_24, "N0");
                pSVar1 = UtilityClass.StrFormat("{0}%", IPJKHGDPJFJ);
            }
        }
        return pSVar1;
    }

    public static string GetSpriteName_Frame(EPARTY_TYPE MHFOPKHOGND)
    {
        string ppSVar1;

        if (MHFOPKHOGND == (GameDefine.EPARTY_TYPE.ENEMY))
        {
            ppSVar1 = UIUtilityClass.LOFGNBACJFJ;
        }
        else if (MHFOPKHOGND == GameDefine.EPARTY_TYPE.USER)
        {
            ppSVar1 = UIUtilityClass.MEFMMIIIECI;
        }
        else
        {
            ppSVar1 = String.Empty;
        }
        return ppSVar1;
    }

    public static bool IsEnoughSlot(int ICCHFBBAFKP)
    {
        int iVar1;
        UserInfo pUVar2;
        UserInfoObj GStack_108;

        pUVar2 = UserInfo.Instance;
        GStack_108 = pUVar2.UserInfoObj;
        pUVar2 = UserInfo.Instance;
        iVar1 = pUVar2.GetCharCount();
        return ((iVar1) + (ICCHFBBAFKP)) <= (GStack_108.mCharSlotNum);
    }

    public static bool IsEnoughTicket()
    {
        bool bVar2;
        int iVar3;
        CRONUS_GRADE IHPAGGKEFLD;
        GameInfo pGVar4;
        UserInfo pUVar5;
        UserGoodsObj pGVar6;
        GuildWarManager pGVar7;
        TableManager this_02;
        UIManager this_00;
        UI_Cronous this_01;
        int iVar8;
        CronustowerStr GStack_168;
        StageStr local_138;

        pGVar4 = GameInfo.Instance;
        local_138 = pGVar4.CurrentStage;
        if ((local_138.mTicket_type) < EGAME_GOODS_TYPE.SEAL_OF_MOONLIGHT)
        {
            if ((local_138.mTicket_type) < EGAME_GOODS_TYPE.NORMAL_SUMMON_TICKET)
            {
                if ((local_138.mTicket_type) == EGAME_GOODS_TYPE.PVP_TICKET)
                {
                    pUVar5 = UserInfo.Instance;
                    pGVar6 = pUVar5.Goods;
                    iVar8 = pGVar6.mPvpTicket;
                }
                else if (local_138.mTicket_type == EGAME_GOODS_TYPE.PVE_TICKET)
                {
                    pUVar5 = UserInfo.Instance;
                    pGVar6 = pUVar5.Goods;
                    iVar8 = pGVar6.mPveTicket;
                }
                else
                {
                    iVar8 = 0;
                    iVar3 = UIUtilityClass.GetNeedTicket();
                    if ((iVar8) < (iVar3))
                    {
                        pGVar4 = GameInfo.Instance;
                        var local_138_2 = pGVar4.CurrentChapter;
                        if ((local_138_2.mType) == ChapterType.Cronous)
                        {
                            this_02 = TableManager.Instance;
                            pGVar4 = GameInfo.Instance;
                            local_138 = pGVar4.CurrentStage;
                            GStack_168 = this_02.GetCronustowerInfo(local_138.mID);
                            this_00 = UIManager.Instance;
                            this_01 = this_00.GetCurrentMainUI() as UI_Cronous;
                            IHPAGGKEFLD = this_01.CurrentGrade;
                            if ((GStack_168.mIsHidden) == (0))
                            {
                                pGVar4 = GameInfo.Instance;
                                var local_138_3 = pGVar4.GetCronusRecordData((int)IHPAGGKEFLD);
                                if ((GStack_168.mFloor) <= (local_138_3.mCurrentFloor))
                                {
                                    return true;
                                }
                            }
                        }
                        bVar2 = false;
                    }
                    else
                    {
                        bVar2 = true;
                    }
                    return bVar2;
                }
            }
            else if (local_138.mTicket_type == EGAME_GOODS_TYPE.CHALLENGE_TICKET)
            {
                pUVar5 = UserInfo.Instance;
                pGVar6 = pUVar5.Goods;
                iVar8 = pGVar6.mChallenge;
            }
            else
            {
                if ((local_138.mTicket_type) != EGAME_GOODS_TYPE.EQUIP_CHALLENGE_TICKET)
                {
                    iVar8 = 0;
                    iVar3 = UIUtilityClass.GetNeedTicket();
                    if ((iVar8) < (iVar3))
                    {
                        pGVar4 = GameInfo.Instance;
                        var local_138_2 = pGVar4.CurrentChapter;
                        if ((local_138_2.mType) == ChapterType.Cronous)
                        {
                            this_02 = TableManager.Instance;
                            pGVar4 = GameInfo.Instance;
                            local_138 = pGVar4.CurrentStage;
                            GStack_168 = this_02.GetCronustowerInfo(local_138.mID);
                            this_00 = UIManager.Instance;
                            this_01 = this_00.GetCurrentMainUI() as UI_Cronous;
                            IHPAGGKEFLD = this_01.CurrentGrade;
                            if ((GStack_168.mIsHidden) == (0))
                            {
                                pGVar4 = GameInfo.Instance;
                                var local_138_3 = pGVar4.GetCronusRecordData((int)IHPAGGKEFLD);
                                if ((GStack_168.mFloor) <= (local_138_3.mCurrentFloor))
                                {
                                    return true;
                                }
                            }
                        }
                        bVar2 = false;
                    }
                    else
                    {
                        bVar2 = true;
                    }
                    return bVar2;
                }
                pUVar5 = UserInfo.Instance;
                pGVar6 = pUVar5.Goods;
                iVar8 = pGVar6.mEquipChallenge;
            }
        }
        else if (local_138.mTicket_type < EGAME_GOODS_TYPE.GUILD_WAR_COIN)
        {
            if ((local_138.mTicket_type) == EGAME_GOODS_TYPE.GUILD_WAR_STONE_TICKET)
            {
                pGVar7 = GuildWarManager.Instance;
                var local_138_1 = pGVar7.GetGuildBattleCommonInfo();
                iVar8 = local_138_1.mStoneTicket;
            }
            else
            {
                if ((local_138.mTicket_type) != EGAME_GOODS_TYPE.GUILD_WAR_GOD_TICKET)
                {
                    iVar8 = 0;
                    iVar3 = UIUtilityClass.GetNeedTicket();
                    if ((iVar8) < (iVar3))
                    {
                        pGVar4 = GameInfo.Instance;
                        var local_138_2 = pGVar4.CurrentChapter;
                        if ((local_138_2.mType) == ChapterType.Cronous)
                        {
                            this_02 = TableManager.Instance;
                            pGVar4 = GameInfo.Instance;
                            local_138 = pGVar4.CurrentStage;
                            GStack_168 = this_02.GetCronustowerInfo(local_138.mID);
                            this_00 = UIManager.Instance;
                            this_01 = this_00.GetCurrentMainUI() as UI_Cronous;
                            IHPAGGKEFLD = this_01.CurrentGrade;
                            if ((GStack_168.mIsHidden) == (0))
                            {
                                pGVar4 = GameInfo.Instance;
                                var local_138_3 = pGVar4.GetCronusRecordData((int)IHPAGGKEFLD);
                                if ((GStack_168.mFloor) <= (local_138_3.mCurrentFloor))
                                {
                                    return true;
                                }
                            }
                        }
                        bVar2 = false;
                    }
                    else
                    {
                        bVar2 = true;
                    }
                    return bVar2;
                }
                pGVar7 = GuildWarManager.Instance;
                var local_138_1 = pGVar7.GetGuildBattleCommonInfo();
                iVar8 = local_138_1.mGodTicket;
            }
        }
        else if (local_138.mTicket_type == EGAME_GOODS_TYPE.DIMENSION_ENERGY)
        {
            pUVar5 = UserInfo.Instance;
            pGVar6 = pUVar5.Goods;
            iVar8 = pGVar6.mEnergyOfDimensionTotal;
        }
        else
        {
            if ((local_138.mTicket_type) != EGAME_GOODS_TYPE.DIMENSION_ENERGY_ATTACK)
            {
                iVar8 = 0;
                iVar3 = UIUtilityClass.GetNeedTicket();
                if ((iVar8) < (iVar3))
                {
                    pGVar4 = GameInfo.Instance;
                    var local_138_2 = pGVar4.CurrentChapter;
                    if ((local_138_2.mType) == ChapterType.Cronous)
                    {
                        this_02 = TableManager.Instance;
                        pGVar4 = GameInfo.Instance;
                        local_138 = pGVar4.CurrentStage;
                        GStack_168 = this_02.GetCronustowerInfo(local_138.mID);
                        this_00 = UIManager.Instance;
                        this_01 = this_00.GetCurrentMainUI() as UI_Cronous;
                        IHPAGGKEFLD = this_01.CurrentGrade;
                        if ((GStack_168.mIsHidden) == (0))
                        {
                            pGVar4 = GameInfo.Instance;
                            var local_138_3 = pGVar4.GetCronusRecordData((int)IHPAGGKEFLD);
                            if ((GStack_168.mFloor) <= (local_138_3.mCurrentFloor))
                            {
                                return true;
                            }
                        }
                    }
                    bVar2 = false;
                }
                else
                {
                    bVar2 = true;
                }
                return bVar2;
            }
            pUVar5 = UserInfo.Instance;
            pGVar6 = pUVar5.Goods;
            iVar8 = pGVar6.mEnergyOfDimensionAttack;
        }
        iVar3 = UIUtilityClass.GetNeedTicket();
        if ((iVar8) < (iVar3))
        {
            pGVar4 = GameInfo.Instance;
            var local_138_2 = pGVar4.CurrentChapter;
            if ((local_138_2.mType) == ChapterType.Cronous)
            {
                this_02 = TableManager.Instance;
                pGVar4 = GameInfo.Instance;
                local_138 = pGVar4.CurrentStage;
                GStack_168 = this_02.GetCronustowerInfo(local_138.mID);
                this_00 = UIManager.Instance;
                this_01 = this_00.GetCurrentMainUI() as UI_Cronous;
                IHPAGGKEFLD = this_01.CurrentGrade;
                if ((GStack_168.mIsHidden) == (0))
                {
                    pGVar4 = GameInfo.Instance;
                    var local_138_3 = pGVar4.GetCronusRecordData((int)IHPAGGKEFLD);
                    if ((GStack_168.mFloor) <= (local_138_3.mCurrentFloor))
                    {
                        return true;
                    }
                }
            }
            bVar2 = false;
        }
        else
        {
            bVar2 = true;
        }
        return bVar2;
    }

    public static bool IsValidRepeatBattle(EBATTLE_RESULT_TYPE ABGAJNCDLLL, List<CharacterObj> IBJCCAGHOBK)
    {
        bool bVar1;
        int iVar2;
        GameInfo pGVar3;
        SaveData_RepeatOption GVar4;
        ChapterStr GStack_c8;

        pGVar3 = GameInfo.Instance;
        bVar1 = pGVar3.IsPlayingRepeatBattle();
        if (bVar1)
        {
            pGVar3 = GameInfo.Instance;
            iVar2 = pGVar3.GetCount_CurRepeatBattle();
            if ((0) < (iVar2))
            {
                pGVar3 = GameInfo.Instance;
                GVar4 = pGVar3.LoadRepeatOption();
                if (GVar4.mCharMaxLv)
                {
                    bVar1 = UIUtilityClass.IsExistMaxLv(IBJCCAGHOBK);
                    if (bVar1)
                    {
                        return false;
                    }
                }
                pGVar3 = GameInfo.Instance;
                GStack_c8 = pGVar3.CurrentChapter;
                return ((ABGAJNCDLLL) != (GameDefine.EBATTLE_RESULT_TYPE.FAIL) || GVar4.mIgnoreDepeat || GStack_c8.mType == ChapterType.Event);
            }
        }
        return false;
    }

    public static bool IsEnoughGoods(EGAME_GOODS_TYPE JMPKOIFLIHL, int OIBALPNOHPD)
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        UserInfo pUVar4;
        UserGoodsObj pGVar5;
        EGAME_GOODS_TYPE EODEHPPLFGM;

        bVar2 = true;
        switch (JMPKOIFLIHL)
        {
            case GameDefine.EGAME_GOODS_TYPE.GOLD:
                pUVar4 = UserInfo.Instance;
                EODEHPPLFGM = GameDefine.EGAME_GOODS_TYPE.GOLD;
                iVar3 = pUVar4.GetGoodsCount(EODEHPPLFGM);
                iVar1 = (iVar3) - (OIBALPNOHPD);
                bVar2 = iVar3 >= OIBALPNOHPD;
                return bVar2;
            case GameDefine.EGAME_GOODS_TYPE.ELYON:
                pUVar4 = UserInfo.Instance;
                EODEHPPLFGM = GameDefine.EGAME_GOODS_TYPE.ELYON;
                iVar3 = pUVar4.GetGoodsCount(EODEHPPLFGM);
                iVar1 = (iVar3) - (OIBALPNOHPD);
                bVar2 = iVar3 >= OIBALPNOHPD;
                return bVar2;
            default:
                return true;
            case GameDefine.EGAME_GOODS_TYPE.NORMAL_SUMMON_TICKET:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mNormalSummonTicket;
                break;
            case GameDefine.EGAME_GOODS_TYPE.HIGH_SUMMON_TICKET:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mHighSummonTicket;
                break;
            case GameDefine.EGAME_GOODS_TYPE.FRIENDSHIP_POINT:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mFriendshipPoint;
                break;
            case GameDefine.EGAME_GOODS_TYPE.LEGEND_SUMMON_TICKET:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mLegendSummonTicket;
                break;
            case GameDefine.EGAME_GOODS_TYPE.CHALLENGE_TICKET:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mChallenge;
                break;
            case GameDefine.EGAME_GOODS_TYPE.HONOR_POINT:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mHonorPoint;
                break;
            case GameDefine.EGAME_GOODS_TYPE.ROOK_SUMMON_TICKET:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mRookSummonTicket;
                break;
            case GameDefine.EGAME_GOODS_TYPE.BISHOP_SUMMON_TICKET:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mBishopSummonTicket;
                break;
            case GameDefine.EGAME_GOODS_TYPE.KING_SUMMON_TICKET:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mKingSummonTicket;
                break;
            case GameDefine.EGAME_GOODS_TYPE.KNIGHT_SUMMON_TICKET:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mKnightSummonTicket;
                break;
            case GameDefine.EGAME_GOODS_TYPE.QUEEN_SUMMON_TICKET:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mQueenSummonTicket;
                break;
            case GameDefine.EGAME_GOODS_TYPE.ANCIENT_SUMMON_TICKET:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mAncientSummonTicket;
                break;
            case GameDefine.EGAME_GOODS_TYPE.ANCIENT_RUNE_TICKET:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mAncientRunePoint;
                break;
            case GameDefine.EGAME_GOODS_TYPE.FRIENDLY_MATCH_TICKET:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mFriendlyMatchTicket;
                break;
            case GameDefine.EGAME_GOODS_TYPE.FOURSTAR_SUMMON_TICKET:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mFourstarSummonTicket;
                break;
            case GameDefine.EGAME_GOODS_TYPE.EQUIP_CHALLENGE_TICKET:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mEquipChallenge;
                break;
            case GameDefine.EGAME_GOODS_TYPE.GUILD_WAR_COIN:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mGuildWarCoin;
                break;
            case GameDefine.EGAME_GOODS_TYPE.SOUL_STONE:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mSoulStone;
                break;
            case GameDefine.EGAME_GOODS_TYPE.MOON_PIECE:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mPieceOfStar;
                break;
            case GameDefine.EGAME_GOODS_TYPE.EVENT_CASH:
                pUVar4 = UserInfo.Instance;
                pGVar5 = pUVar4.Goods;
                iVar3 = pGVar5.mEventCash;
                break;
        }
        iVar1 = (iVar3) - (OIBALPNOHPD);
        bVar2 = iVar3 >= OIBALPNOHPD;
        return bVar2;
    }

    public static bool IsExistMaxLv(List<CharacterObj> IBJCCAGHOBK)
    {
        int iVar1;
        int KLNBJIGCNCJ;
        int iVar2;
        int iVar3;
        int iVar4;
        int iVar5;
        UserInfo this_01;
        TableManager this_00;
        int index;

        index = 0;
        while (true)
        {
            iVar5 = IBJCCAGHOBK.Count;
            if ((iVar5) <= (index))
            {
                return false;
            }
            this_01 = UserInfo.Instance;
            var GStack_1d0 = IBJCCAGHOBK[index];
            var auStack_290 = this_01.GetCharObj(GStack_1d0.mUID);
            iVar3 = auStack_290.mLevel;
            iVar2 = auStack_290.mGrade;
            KLNBJIGCNCJ = auStack_290.mID;
            iVar5 = auStack_290.mUID;
            this_00 = TableManager.Instance;
            if ((this_00) == (null))
            {
                break;
            }
            var GStack_350 = this_00.GetCharacterTable(KLNBJIGCNCJ);
            var GStack_350_1 = IBJCCAGHOBK[index];
            iVar1 = GStack_350_1.mLevel;
            var auStack_4c0 = GStack_350;
            iVar4 = UIUtilityClass.GetCharMaxLv(auStack_290);
            if ((iVar1) < (iVar4))
            {
                var auStack_580 = GStack_350;
                iVar5 = UIUtilityClass.GetCharMaxLv(auStack_290);
                if ((iVar5) <= (iVar3))
                {
                    return true;
                }
            }
            index = (index) + (1);
        }
        return false;
    }

    public static void ShowNotEnoughGoodsPopup(EGAME_GOODS_TYPE JJCBDGAEEIK, Action IHJNPBMCGIO, Action ANFKMANNJAB)
    {
        UIManager this_00;
        TableManager pTVar1;
        string pSVar2;
        UserInfo pPVar3;
        string pSVar4;
        CommonMessageBox pCVar5;
        string ppSVar7;

        var yesAction = IHJNPBMCGIO;
        var noAction = ANFKMANNJAB;
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Indicator);
        switch (JJCBDGAEEIK)
        {
            case GameDefine.EGAME_GOODS_TYPE.GOLD:
                pCVar5 = CommonMessageBox.Instance;
                pTVar1 = TableManager.Instance;
                pSVar2 = pTVar1.GetDescription("common0006");
                pSVar4 = String.Empty;
                pCVar5.ShowYesNo(pSVar2, pSVar4, pSVar4, (IBBPOMENDNK) =>
                {
                    eMAIN_UI UVar3;
                    UIManager pUVar4;
                    UI_Shop pUVar5;
                    Action pAVar6;
                    UPSceneManager this_00;

                    if ((IBBPOMENDNK) == (UI_MessageBox.Action.Yes))
                    {
                        pUVar4 = UIManager.Instance;
                        UVar3 = pUVar4.GetCurrentMainUiType();
                        if ((UVar3) == (UIManager.eMAIN_UI.UI_Shop))
                        {
                            pUVar4 = UIManager.Instance;
                            pUVar5 = pUVar4.GetCurrentMainUI() as UI_Shop;
                            pUVar5.Init(UI_Shop.TabType.ChargeGoods, false);
                            pUVar5.SetFocus(1.0f);
                        }
                        else
                        {
                            pUVar4 = UIManager.Instance;
                            UVar3 = pUVar4.GetCurrentMainUiType();
                            if ((UVar3) == (UIManager.eMAIN_UI.UI_Summon))
                            {
                                this_00 = UPSceneManager.Instance;
                                this_00.BeginFade(() =>
                                {
                                    UPSceneManager this_00;
                                    ToMove.Excute(Goto.Type.Shop_Normal, true, 1, 0);
                                    this_00 = UPSceneManager.Instance;
                                    this_00.LoadSceneLobbyOther("Lobby", null);
                                    return;
                                }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                                return;
                            }
                            pUVar4 = UIManager.Instance;
                            UVar3 = pUVar4.GetCurrentMainUiType();
                            if ((UVar3) == (UIManager.eMAIN_UI.UI_Guild_Battle))
                            {
                                this_00 = UPSceneManager.Instance;
                                this_00.BeginFade(() =>
                                {
                                    UPSceneManager this_00;
                                    ToMove.Excute(Goto.Type.Shop_Normal, true, 1, 0);
                                    this_00 = UPSceneManager.Instance;
                                    this_00.LoadSceneLobbyOther("Lobby", null);
                                    return;
                                }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                                return;
                            }
                            pUVar4 = UIManager.Instance;
                            pUVar5 = pUVar4.CreateMainUI(UIManager.eMAIN_UI.UI_Shop) as UI_Shop;
                            pUVar5.Init(UI_Shop.TabType.ChargeGoods, false);
                        }
                        pAVar6 = yesAction;
                    }
                    else
                    {
                        pAVar6 = noAction;
                    }
                    if ((pAVar6) != (null))
                    {
                        pAVar6.Invoke();
                        return;
                    }
                    return;
                });
                return;
            case GameDefine.EGAME_GOODS_TYPE.ELYON:
                pCVar5 = CommonMessageBox.Instance;
                pTVar1 = TableManager.Instance;
                pSVar2 = pTVar1.GetDescription("common0007");
                pSVar4 = String.Empty;
                pCVar5.ShowYesNo(pSVar2, pSVar4, pSVar4, (IBBPOMENDNK) =>
                {
                    eMAIN_UI UVar3;
                    SceneType UVar4;
                    UIManager pUVar5;
                    UI_Shop this_00;
                    UPSceneManager pUVar6;
                    Action pAVar7;

                    if ((IBBPOMENDNK) != (UI_MessageBox.Action.Yes))
                    {
                        pAVar7 = noAction;
                        if ((pAVar7) != (null))
                        {
                            pAVar7.Invoke();
                            return;
                        }
                        return;
                    }
                    pUVar5 = UIManager.Instance;
                    UVar3 = pUVar5.GetCurrentMainUiType();
                    if ((UVar3) != (UIManager.eMAIN_UI.UI_Shop))
                    {
                        pUVar5 = UIManager.Instance;
                        UVar3 = pUVar5.GetCurrentMainUiType();
                        if ((UVar3) != (UIManager.eMAIN_UI.UI_Summon))
                        {
                            pUVar5 = UIManager.Instance;
                            UVar3 = pUVar5.GetCurrentMainUiType();
                            if ((UVar3) != (UIManager.eMAIN_UI.UI_Guild_Battle))
                            {
                                pUVar6 = UPSceneManager.Instance;
                                UVar4 = pUVar6.CurrentSceneType;
                                if ((UVar4) == (UPSceneManager.SceneType.Battle))
                                {
                                    pUVar6 = UPSceneManager.Instance;
                                    pUVar6.BeginFade(() =>
                                    {
                                        ActionPack HOEKIKJFBFP;
                                        ActionPack uStack_30 = new();

                                        Inlined.FUN_01c238e4(ref uStack_30, Goto.Type.Shop_Normal, 1, 0);
                                        HOEKIKJFBFP = uStack_30;
                                        UIUtilityClass.GotoScene(HOEKIKJFBFP, false, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                                        return;
                                    }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                                    return;
                                }
                                pUVar5 = UIManager.Instance;
                                this_00 = pUVar5.CreateMainUI(UIManager.eMAIN_UI.UI_Shop) as UI_Shop;
                                this_00.Init(UI_Shop.TabType.ChargeGoods, false);
                                pAVar7 = yesAction;
                                if ((pAVar7) != (null))
                                {
                                    pAVar7.Invoke();
                                    return;
                                }
                                return;
                            }
                        }
                        pUVar6 = UPSceneManager.Instance;
                        if ((pUVar6) != (null))
                        {
                            pUVar6.BeginFade(() =>
                            {
                                UPSceneManager this_00;
                                ToMove.Excute(Goto.Type.Shop_Normal, true, 1, 0);
                                this_00 = UPSceneManager.Instance;
                                this_00.LoadSceneLobbyOther("Lobby", null);
                                return;
                            }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                            return;
                        }
                    }
                    pUVar5 = UIManager.Instance;
                    this_00 = pUVar5.GetCurrentMainUI() as UI_Shop;
                    this_00.Init(UI_Shop.TabType.ChargeGoods, false);
                    pAVar7 = yesAction;
                    if ((pAVar7) != (null))
                    {
                        pAVar7.Invoke();
                        return;
                    }
                    return;
                });
                return;
            default:
                return;
            case GameDefine.EGAME_GOODS_TYPE.NORMAL_SUMMON_TICKET:
            case GameDefine.EGAME_GOODS_TYPE.HIGH_SUMMON_TICKET:
            case GameDefine.EGAME_GOODS_TYPE.LEGEND_SUMMON_TICKET:
            case GameDefine.EGAME_GOODS_TYPE.ROOK_SUMMON_TICKET:
            case GameDefine.EGAME_GOODS_TYPE.BISHOP_SUMMON_TICKET:
            case GameDefine.EGAME_GOODS_TYPE.KING_SUMMON_TICKET:
            case GameDefine.EGAME_GOODS_TYPE.KNIGHT_SUMMON_TICKET:
            case GameDefine.EGAME_GOODS_TYPE.QUEEN_SUMMON_TICKET:
            case GameDefine.EGAME_GOODS_TYPE.ANCIENT_SUMMON_TICKET:
            case GameDefine.EGAME_GOODS_TYPE.SEAL_OF_MOONLIGHT:
            case GameDefine.EGAME_GOODS_TYPE.SEAL_OF_FLAME:
            case GameDefine.EGAME_GOODS_TYPE.SEAL_OF_AQUA:
            case GameDefine.EGAME_GOODS_TYPE.SEAL_OF_PLANT:
            case GameDefine.EGAME_GOODS_TYPE.SEAL_OF_SUN:
            case GameDefine.EGAME_GOODS_TYPE.MORIA_PIECE:
                pCVar5 = CommonMessageBox.Instance;
                pTVar1 = TableManager.Instance;
                ppSVar7 = "summon_0007";
                break;
            case GameDefine.EGAME_GOODS_TYPE.FRIENDSHIP_POINT:
                pCVar5 = CommonMessageBox.Instance;
                pTVar1 = TableManager.Instance;
                ppSVar7 = "common0067";
                break;
            case GameDefine.EGAME_GOODS_TYPE.HONOR_POINT:
                pCVar5 = CommonMessageBox.Instance;
                pTVar1 = TableManager.Instance;
                ppSVar7 = "shop0028";
                break;
            case GameDefine.EGAME_GOODS_TYPE.ANCIENT_RUNE_TICKET:
                pCVar5 = CommonMessageBox.Instance;
                pTVar1 = TableManager.Instance;
                ppSVar7 = "shop0029";
                break;
            case GameDefine.EGAME_GOODS_TYPE.GUILD_WAR_COIN:
                pCVar5 = CommonMessageBox.Instance;
                pTVar1 = TableManager.Instance;
                ppSVar7 = "shop0066";
                break;
            case GameDefine.EGAME_GOODS_TYPE.SOUL_STONE:
                pCVar5 = CommonMessageBox.Instance;
                pTVar1 = TableManager.Instance;
                ppSVar7 = "shop0078";
                break;
            case GameDefine.EGAME_GOODS_TYPE.MOON_PIECE:
                pCVar5 = CommonMessageBox.Instance;
                pTVar1 = TableManager.Instance;
                ppSVar7 = "shop0077";
                break;
            case GameDefine.EGAME_GOODS_TYPE.EVENT_CASH:
                pTVar1 = TableManager.Instance;
                pSVar2 = pTVar1.GetDescription("need_eventcash");
                pTVar1 = TableManager.Instance;
                pPVar3 = UserInfo.Instance;
                var local_34 = pPVar3.mEventGoodsType;
                pSVar4 = string.Format("event_item_{0:D2}", local_34);
                pSVar4 = pTVar1.GetDescription(pSVar4);
                pSVar2 = UtilityClass.StrFormat(pSVar2, pSVar4);
                pCVar5 = CommonMessageBox.Instance;
                pSVar4 = String.Empty;
                pCVar5.ShowOk(pSVar2, pSVar4, pSVar4, null);
                return;
        }
        pSVar2 = pTVar1.GetDescription(ppSVar7);
        pSVar4 = String.Empty;
        if ((pCVar5) != (null))
        {
            pCVar5.ShowOk(pSVar2, pSVar4, pSVar4, null);
            return;
        }
    }

    public static int GetChainSkillLv(CharacterObj EANLOPNHBIE, int IDMNGAEOCBB)
    {
        int iVar1;
        if (((EANLOPNHBIE.mChain_skill_level_list) != (null)) && IDMNGAEOCBB < EANLOPNHBIE.mChain_skill_level_list.Count)
        {
            iVar1 = EANLOPNHBIE.mChain_skill_level_list[IDMNGAEOCBB];
            return iVar1;
        }
        return 0;
    }

    public static int GetChainSkillId(CharacterTableStr HPFPEOIINDC, int FGNBLEPEEJI)
    {
        int iVar1;
        TableManager this_01;
        List<int> this_00;
        Char_Chainskill GVar2;

        this_01 = TableManager.Instance;
        GVar2 = this_01.GetChainSkillTable(HPFPEOIINDC.mCharacterGroupUID);
        this_00 = GVar2.mListChainSkill;
        if ((((FGNBLEPEEJI) != (-(1))) && ((this_00) != (null))) && FGNBLEPEEJI < this_00.Count)
        {
            iVar1 = this_00[FGNBLEPEEJI];
            return iVar1;
        }
        return 0;
    }

    public static bool IsAwaken(string KCDIIDGGDKF)
    {
        bool bVar1;
        bool uVar3;
        UserInfo this_03;
        List<int> this_00;
        int iVar4;
        int[] pIVar5;
        StoryRscTableStr GStack_80;

        GStack_80 = Story.Manager.GetRsc(KCDIIDGGDKF);
        var storyRsc = GStack_80;
        uVar3 = Inlined.FUN_01b28bbc(storyRsc);
        if (uVar3)
        {
            this_03 = UserInfo.Instance;
            this_00 = this_03.GetCollectionIdList();
            if ((this_00) == (null))
            {
                return false;
            }
            if ((storyRsc.mAwakenIDs) != (null))
            {
                iVar4 = 0;
                while (true)
                {
                    var i = iVar4;
                    pIVar5 = storyRsc.mAwakenIDs;
                    if ((pIVar5.Length) <= (iVar4))
                    {
                        return false;
                    }
                    bVar1 = this_00.Exists((IHDIMAPMCNH) =>
                    {
                        bool bVar1;
                        int[] pIVar3;
                        int iStack_24;

                        iStack_24 = IHDIMAPMCNH;
                        pIVar3 = storyRsc.mAwakenIDs;
                        bVar1 = Inlined.FUN_024e61bc(iStack_24, pIVar3[i]);
                        return (bVar1);
                    });
                    if (bVar1)
                    {
                        break;
                    }
                    iVar4 = (i) + (1);
                }
                return true;
            }
        }
        this_00 = null;
        return false;
    }

    public static bool IsOpenedChainSkill(CharacterObj EANLOPNHBIE, int IDMNGAEOCBB)
    {
        int iVar1;
        List<int> this_00;

        this_00 = EANLOPNHBIE.mChain_skill_level_list;
        if ((this_00) != (null))
        {
            iVar1 = this_00.Count;
            if ((IDMNGAEOCBB) < (iVar1))
            {
                iVar1 = EANLOPNHBIE.mChain_skill_level_list[IDMNGAEOCBB];
                return (0) < (iVar1);
            }
            else
            {
                return false;
            }
        }
        return false;
    }

    public static int GetCharMaxLv(CharacterObj EANLOPNHBIE)
    {
        TableManager pTVar2;
        CharacterTableStr GStack_d8;

        if ((EANLOPNHBIE.mUltimate_transcendence_level) < (1))
        {
            pTVar2 = TableManager.Instance;
            GStack_d8 = pTVar2.GetCharacterTable(EANLOPNHBIE.mID);
            return GStack_d8.mMaxLevel;
        }
        else
        {
            pTVar2 = TableManager.Instance;
            var GStack_d8_1 = pTVar2.GetUltimateTable(EANLOPNHBIE.mUltimate_transcendence_level);
            return GStack_d8_1.mMax_level;
        }
    }

    public static List<int> GetUids_RepeatReward(GameDefine.eREPEAT_EQUIP EODEHPPLFGM, List<RepeatReward> AFHDMBEDCCC)
    {
        int iVar1;
        EEQUIPMENT_SLOT bVar2;
        int item;
        int[] pIVar3;
        bool bVar4;
        int iVar5;
        List<int> pLVar6;
        List<int> this_00;
        List<int> this_01;
        List<int> this_02;
        List<int> this_03;
        List<int> pLVar7;
        GameInfo this_04;
        bool uVar10;
        TableManager this_05;
        EEQUIPMENT_STAT_TYPE uVar13;
        EEQUIPMENT_SET_TYPE uVar14;
        int iVar18;
        List<bool> pLVar20;

        pLVar6 = new();
        this_00 = new();
        this_01 = new();
        this_02 = new();
        this_03 = new();
        pLVar7 = new();
        var uids_result = pLVar7;
        this_04 = GameInfo.Instance;
        var local_90 = this_04.LoadRepeatOption_Equip(EODEHPPLFGM);
        uVar10 = local_90.Equals(new SaveData_RepeatOption_Equip());

        if (!uVar10 && local_90.mGrades != null && local_90.mQualities != null && local_90.mSets != null && local_90.mOptions != null)
        {
            iVar18 = 0;
            while (true)
            {
                iVar5 = AFHDMBEDCCC.Count;
                if ((iVar5) <= (iVar18))
                {
                    break;
                }
                var local_1e8 = AFHDMBEDCCC[iVar18];
                if ((local_1e8.mState) == (0))
                {
                    local_1e8 = AFHDMBEDCCC[iVar18];
                    if ((local_1e8.mRewardItemObj.mItemType) == EGAME_GOODS_TYPE.EQUIPMENT)
                    {
                        var GStack_b0 = AFHDMBEDCCC[iVar18];
                        var local_1e8_1 = GStack_b0.mRewardItemObj.mReward_item_obj_list[0];
                        pIVar3 = local_1e8_1.mEquipObj.mSub_opt_value_list;
                        item = local_1e8_1.mEquipObj.mUID;
                        iVar5 = local_1e8_1.mEquipObj.mID;
                        uVar13 = local_1e8_1.mEquipObj.mMain_opt_type;
                        this_05 = TableManager.Instance;
                        var local_250 = this_05.GetEquipmentMainTable(iVar5);
                        iVar1 = local_250.mGrade;
                        bVar2 = local_250.mSlot;
                        uVar14 = local_250.mSetType;
                        uids_result.Add(item);
                        pLVar20 = local_90.mTypes;
                        bVar4 = pLVar20.Exists((LGMPNDOONNL) => LGMPNDOONNL);
                        if (bVar4)
                        {
                            if (bVar2 >= EEQUIPMENT_SLOT.WEAPON)
                            {
                                //pLVar6 = (DAT_0356b1fc) + ((DAT_0356b1fc) + (((bVar2) - (2)) * (4)))();
                                //return pLVar6;
                                // TODO: possibly wrong!
                                pLVar6.Add(item);
                            }
                        }
                        else
                        {
                            pLVar6.Add(item);
                        }
                        pLVar20 = local_90.mGrades;
                        bVar4 = pLVar20.Exists((LGMPNDOONNL) => LGMPNDOONNL);
                        if (bVar4)
                        {
                            bVar4 = local_90.mGrades[(iVar1) + (-(1))];
                            if (bVar4)
                            {
                                this_00.Add(item);
                            }
                        }
                        else
                        {
                            this_00.Add(item);
                        }
                        pLVar20 = local_90.mQualities;
                        bVar4 = pLVar20.Exists((LGMPNDOONNL) => LGMPNDOONNL);
                        if (bVar4)
                        {
                            bVar4 = local_90.mQualities[pIVar3.Length];
                            if (bVar4)
                            {
                                this_01.Add(item);
                            }
                        }
                        else
                        {
                            this_01.Add(item);
                        }
                        pLVar20 = local_90.mSets;
                        bVar4 = pLVar20.Exists((LGMPNDOONNL) => LGMPNDOONNL);
                        if (bVar4)
                        {
                            bVar4 = local_90.mSets[((int)uVar14) - (2)];
                            if (bVar4)
                            {
                                this_02.Add(item);
                            }
                        }
                        else
                        {
                            this_02.Add(item);
                        }
                        pLVar20 = local_90.mOptions;
                        bVar4 = pLVar20.Exists((LGMPNDOONNL) => LGMPNDOONNL);
                        if (bVar4)
                        {
                            bVar4 = local_90.mOptions[0];
                            if (!(bVar4) || (uVar13 != EEQUIPMENT_STAT_TYPE.ATTACK_RATE && uVar13 != EEQUIPMENT_STAT_TYPE.DEFENSE_RATE && uVar13 != EEQUIPMENT_STAT_TYPE.HP_RATE && uVar13 < EEQUIPMENT_STAT_TYPE.COOPATTACK_RATE))
                            {
                                bVar4 = local_90.mOptions[1];
                                if ((bVar4) && (uVar13 == EEQUIPMENT_STAT_TYPE.ATTACK || uVar13 == EEQUIPMENT_STAT_TYPE.DEFENSE || uVar13 == EEQUIPMENT_STAT_TYPE.HP || uVar13 == EEQUIPMENT_STAT_TYPE.COOPATTACK))
                                {
                                    this_03.Add(item);
                                }
                                iVar18 = (iVar18) + (1);
                                continue;
                            }
                        }
                        this_03.Add(item);
                    }
                }
                iVar18 = (iVar18) + (1);
            }
        }
        uVar10 = local_90.Equals(new SaveData_RepeatOption_Equip());
        pLVar20 = local_90.mTypes;
        if (!uVar10)
        {
            bVar4 = pLVar20.Exists((LGMPNDOONNL) => LGMPNDOONNL);
            pLVar20 = local_90.mGrades;
            if (!(bVar4))
            {
                bVar4 = pLVar20.Exists((LGMPNDOONNL) => LGMPNDOONNL);
                pLVar20 = local_90.mQualities;
                if (!(bVar4))
                {
                    bVar4 = pLVar20.Exists((LGMPNDOONNL) => LGMPNDOONNL);
                    pLVar20 = local_90.mSets;
                    if (!(bVar4))
                    {
                        bVar4 = pLVar20.Exists((LGMPNDOONNL) => LGMPNDOONNL);
                        pLVar20 = local_90.mOptions;
                        if (!(bVar4))
                        {
                            bVar4 = pLVar20.Exists((LGMPNDOONNL) => LGMPNDOONNL);
                            if (!(bVar4))
                            {
                                uids_result.Clear();
                                return uids_result;
                            }
                        }
                    }
                }
            }
            pLVar7 = uids_result;
            iVar5 = pLVar7.Count;
            iVar18 = (iVar5) + (-(1));
            var i = iVar18;
            while ((-(1)) < (iVar18))
            {
                bVar4 = pLVar6.Exists((LGMPNDOONNL) =>
                {
                    int iVar1;
                    List<int> this_00;
                    this_00 = uids_result;
                    iVar1 = this_00[i];
                    return (iVar1) == (LGMPNDOONNL);
                });
                if (bVar4)
                {
                    bVar4 = this_00.Exists((LGMPNDOONNL) =>
                    {
                        int iVar1;
                        List<int> this_00;
                        this_00 = uids_result;
                        iVar1 = this_00[i];
                        return (iVar1) == (LGMPNDOONNL);
                    });
                    if (!(bVar4))
                    {
                        pLVar7 = uids_result;
                        pLVar7.RemoveAt(i);
                        iVar18 = (i) + (-(1));
                        i = iVar18;
                        continue;
                    }
                    bVar4 = this_01.Exists((LGMPNDOONNL) =>
                    {
                        int iVar1;
                        List<int> this_00;
                        this_00 = uids_result;
                        iVar1 = this_00[i];
                        return (iVar1) == (LGMPNDOONNL);
                    });
                    if (!(bVar4))
                    {
                        pLVar7 = uids_result;
                        pLVar7.RemoveAt(i);
                        iVar18 = (i) + (-(1));
                        i = iVar18;
                        continue;
                    }
                    bVar4 = this_02.Exists((LGMPNDOONNL) =>
                    {
                        int iVar1;
                        List<int> this_00;
                        this_00 = uids_result;
                        iVar1 = this_00[i];
                        return (iVar1) == (LGMPNDOONNL);
                    });
                    if (!(bVar4))
                    {
                        pLVar7 = uids_result;
                        pLVar7.RemoveAt(i);
                        iVar18 = (i) + (-(1));
                        i = iVar18;
                        continue;
                    }
                    bVar4 = this_03.Exists((LGMPNDOONNL) =>
                    {
                        int iVar1;
                        List<int> this_00;
                        this_00 = uids_result;
                        iVar1 = this_00[i];
                        return (iVar1) == (LGMPNDOONNL);
                    });
                    if (!(bVar4))
                    {
                        pLVar7 = uids_result;
                        pLVar7.RemoveAt(i);
                        iVar18 = (i) + (-(1));
                        i = iVar18;
                        continue;
                    }
                }
                else
                {
                    pLVar7 = uids_result;
                    pLVar7.RemoveAt(i);
                }
                iVar18 = (i) + (-(1));
                i = iVar18;
            }
        }
        else
        {
            uids_result.Clear();
        }
        return uids_result;
    }

    public static bool CheckSubUI_For_InputTouch()
    {
        bool bVar2;
        eSUB_UI iVar3;
        UIManager pUVar4;
        BaseSubUI x;
        UI_Fading this_03;
        Dictionary<eSUB_UI, BaseSubUI> this_00;
        bool uVar5;
        string this_01;
        BaseSubUI pOVar8;
        BaseSubUI pCVar9;
        GameObject this_02;

        pUVar4 = UIManager.Instance;
        x = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Fading);
        bVar2 = x != null;
        if (bVar2)
        {
            pUVar4 = UIManager.Instance;
            this_03 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Fading) as UI_Fading;
            bVar2 = this_03.IsRunning;
            if (bVar2)
            {
                return true;
            }
        }
        pUVar4 = UIManager.Instance;
        this_00 = pUVar4.GetSubUIDictionary();
        var local_c8 = this_00.GetEnumerator();
        var local_90 = local_c8;
        uVar5 = local_90.MoveNext();
        do
        {
            if (!uVar5)
            {
                return false;
            }
            var local_a0 = local_90.Current;
            iVar3 = local_a0.Key;
            if ((iVar3) != (0))
            {
                if ((iVar3) != eSUB_UI.UI_ChatBar)
                {
                    if ((iVar3) != eSUB_UI.UI_Tutorial)
                    {
                        if ((iVar3) != eSUB_UI.UI_Fade)
                        {
                            if ((iVar3) != eSUB_UI.UI_Fading)
                            {
                                if ((iVar3) != eSUB_UI.UI_GMSNotice)
                                {
                                    if ((iVar3) != eSUB_UI.UI_Popup_Reward_Simple)
                                    {
                                        var local_54 = local_a0.Key;
                                        this_01 = local_54.ToString();
                                        bVar2 = this_01.Contains("UI_Profiler_");
                                        if (!(bVar2))
                                        {
                                            pOVar8 = local_a0.Value;
                                            bVar2 = pOVar8 != null;
                                            if (bVar2)
                                            {
                                                pCVar9 = local_a0.Value;
                                                var pOVar8_1 = pCVar9.gameObject;
                                                bVar2 = pOVar8_1 != null;
                                                if (bVar2)
                                                {
                                                    this_02 = pCVar9.gameObject;
                                                    bVar2 = this_02.activeSelf;
                                                    if (bVar2)
                                                    {
                                                        return true;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            uVar5 = local_90.MoveNext();
        } while (true);
    }

    public static int GetCurSRanks(ComplexType GEEGHNBBNDO, SpecialMissionStr LDMCABCFPEJ)
    {
        int iVar1;
        int[] array;
        List<StageStr> this_02;
        TableManager this_00;
        List<StageStr> collection;
        GameInfo this_01;
        int iVar4;
        int index;
       int uVar5;
        DungeonStageObj GStack_190;
        StageStr local_158;
        if ((GEEGHNBBNDO) == (GameDefine.ComplexType.HARD))
        {
            array = new int[8] { 21, 22, 23, 24, 25, 26, 27, 28 };
        }
        else if (GEEGHNBBNDO == GameDefine.ComplexType.HELL)
        {
            array = new int[8] { 31, 32, 33, 34, 35, 36, 37, 38 };
        }
        else if (GEEGHNBBNDO == GameDefine.ComplexType.MAX)
        {
            array = new int[24] { 
                11, 12, 13, 14, 15, 16, 17, 18,
                21, 22, 23, 24, 25, 26, 27, 28,
                31, 32, 33, 34, 35, 36, 37, 38
            };
        }
        else
        {
            array = new int[8] { 11, 12, 13, 14, 15, 16, 17, 18 };
        }
        this_02 = new();
        uVar5 = 0;
        while (true)
        {
            if ((array.Length) <= (uVar5))
            {
                index = 0;
                iVar4 = 0;
                while (true)
                {
                    iVar1 = this_02.Count;
                    if ((iVar1) <= (index))
                    {
                        break;
                    }
                    this_01 = GameInfo.Instance;
                    local_158 = this_02[index];
                    GStack_190 = this_01.GetStageInProgress(local_158.mID);
                    index = (index) + (1);
                    if ((GStack_190.mRank) == BattleRank.S)
                    {
                        iVar4 = (iVar4) + (1);
                    }
                }
                return iVar4;
            }
            this_00 = TableManager.Instance;
            collection = this_00.GetStageList(array[uVar5]);
            if ((this_02) == (null))
            {
                break;
            }
            this_02.AddRange(collection);
            uVar5 = (uVar5) + (1);
        }
        return 0;
    }

    public static void LoadUISpriteInfomationToReward(EGAME_GOODS_TYPE OMFLOJFMKNO, int OPKIMJLJJJD, UISprite AFGHGGHIJIN)
    {
        EGAME_GOODS_TYPE uVar1;
        int BNIBFABJFMI;
        TableManager pTVar2;
        UIAtlas LNENGBAHBKI;
        UISprite pUVar4;
        CharRscTableStr GStack_238;
        CharacterTableStr GStack_1b0;
        CharacterTableStr GStack_f8;

        int rsc;

        GStack_f8 = new();
        uVar1 = OMFLOJFMKNO;
        if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
        {
            pTVar2 = TableManager.Instance;
            var GStack_1b0_1 = pTVar2.GetEquipmentMainTable(OPKIMJLJJJD);
            pUVar4 = AFGHGGHIJIN;
            UIUtilityClass.SetCommonRsc(pUVar4, GStack_1b0_1.mResource);
        }
        else
        {
            if ((uVar1) == EGAME_GOODS_TYPE.ITEM)
            {
                pTVar2 = TableManager.Instance;
                var GStack_1b0_2 = pTVar2.GetItemInfo(OPKIMJLJJJD);
                rsc = GStack_1b0_2.mCommonRscTableId;
            }
            else
            {
                if ((uVar1) == EGAME_GOODS_TYPE.CHAR)
                {
                    pTVar2 = TableManager.Instance;
                    if ((pTVar2) != (null))
                    {
                        GStack_1b0 = pTVar2.GetCharacterTable(OPKIMJLJJJD);
                        GStack_f8 = GStack_1b0;
                        pTVar2 = TableManager.Instance;
                        BNIBFABJFMI = Inlined.FUN_01a25718(GStack_f8);
                        if ((pTVar2) != (null))
                        {
                            GStack_238 = pTVar2.GetCharResourceTable(BNIBFABJFMI);
                            pUVar4 = AFGHGGHIJIN;
                            UIUtilityClass.SetSprite(GStack_238.mPortraitSprite, pUVar4);
                            return;
                        }
                    }
                }
                pTVar2 = TableManager.Instance;
                var GStack_1b0_3 = pTVar2.GetGoodsTable(OMFLOJFMKNO);
                rsc = GStack_1b0_3.mResourceID;
            }
            pTVar2 = TableManager.Instance;
            var GStack_238_4 = pTVar2.GetCommonRscInfo(rsc);
            pUVar4 = AFGHGGHIJIN;
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_238_4.mRsc1);
            pUVar4.atlas = LNENGBAHBKI;
            AFGHGGHIJIN.spriteName = GStack_238_4.mRsc1_Sprite;
        }
        return;
    }

    public static void UnlockScreen()
    {
        UIManager this_00;
        this_00 = UIManager.Instance;
        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Indicator);
        return;
    }

    public static List<ChainSkillDetail> GetChainSkillDetail(ChainSkillCheckData FAGNJPACHJC, int GKGJFHNICHJ, List<int> INHKDHCDKFK, List<ChainSkillCheckData> DCPCEFDPKPP, List<ChainSkillCheckData> CEAAJDNGEMG, List<ChainSkillCheckData> MNGAHALLHNK)
    {
        List<SkillHitInfoStr> this_04;
        int iVar4;
        TableManager pTVar5;
        List<ChainSkillDetail> this_00;
        List<SkillTableLevelDataStr> this_01;
        SkillHitInfoStr this_02;
        List<int> this_03;
        int iVar6;

        pTVar5 = TableManager.Instance;
        var auStack_2b0 = pTVar5.GetCharacterTable(FAGNJPACHJC.mCharId);
        iVar6 = auStack_2b0.mCharacterGroupUID;
        this_00 = new();
        this_01 = UIUtilityClass.GetChainSkillLevelDataList(iVar6, GKGJFHNICHJ, INHKDHCDKFK);
        int local_2b4 = 0;
        EFRIEND_FOE_TYPE local_2b8 = 0;
        iVar4 = this_01.Count;
        if ((iVar4) < (1))
        {
            this_00 = null;
        }
        else
        {
            var local_748 = 0;
            while (true)
            {
                iVar4 = this_01.Count;
                if ((iVar4) <= (local_748))
                {
                    break;
                }
                var auStack_2b0_1 = this_01[local_748];
                this_04 = auStack_2b0_1.mHitInfoList;
                this_02 = this_04[0];
                iVar6 = 0;
                while (true)
                {
                    iVar4 = this_02.mSpellTableIDList.Count;
                    if ((iVar4) <= (iVar6))
                    {
                        break;
                    }
                    pTVar5 = TableManager.Instance;
                    iVar4 = this_02.mSpellTableIDList[iVar6];
                    var auStack_2b0_2 = pTVar5.GetSpellTable(iVar4);
                    iVar4 = auStack_2b0_2.mTermsTypeValue;
                    BattleUtility.GetChainSkillTersmCharGroup(iVar4, out local_2b8, out local_2b4);
                    iVar6 = (iVar6) + (1);
                }
                var auStack_4f8 = FAGNJPACHJC;
                this_03 = new();
                this_03.AddRange(this_02.mSpellTableIDList);
                iVar4 = local_2b4;
                ChainSkillDetail local_2b0 = new()
                {
                    mCharGroupId = iVar4,
                    mFoeType = local_2b8,
                    mListChainSkill = this_03,
                    mCasterCharObj = FAGNJPACHJC
                };
                this_00.Add(local_2b0);
                local_748 = (local_748) + (1);
            }
        }
        return this_00;
    }

    public static List<SkillTableLevelDataStr> GetChainSkillLevelDataList(int NGPNPLKMJHJ, int GKGJFHNICHJ, List<int> MAIFJOEGLMM)
    {
        int iVar2;
        int iVar3;
        TableManager pTVar4;
        List<SkillTableLevelDataStr> this_01;
        List<int> this_00;
        Char_Chainskill GVar5;
        SkillTableLevelDataStr GStack_170;

        pTVar4 = TableManager.Instance;
        GVar5 = pTVar4.GetChainSkillTable(NGPNPLKMJHJ);
        this_00 = GVar5.mListChainSkill;
        this_01 = new();
        if ((0) < (GKGJFHNICHJ))
        {
            pTVar4 = TableManager.Instance;
            var auStack_e8 = pTVar4.GetUltimateTable(GKGJFHNICHJ);
            if (((this_00) != (null)) && ((0) < (auStack_e8.mChain_skill)))
            {
                iVar2 = this_00.Count;
                if ((0) < (iVar2))
                {
                    pTVar4 = TableManager.Instance;
                    iVar2 = this_00[0];
                    iVar3 = MAIFJOEGLMM[0];
                    GStack_170 = pTVar4.GetSkillTableLevelData(iVar2, iVar3);
                    var auStack_e8_1 = GStack_170;
                    this_01.Add(auStack_e8_1);
                }
                if ((1) < (auStack_e8.mChain_skill))
                {
                    iVar2 = this_00.Count;
                    if ((1) < (iVar2))
                    {
                        pTVar4 = TableManager.Instance;
                        iVar2 = this_00[1];
                        iVar3 = MAIFJOEGLMM[1];
                        GStack_170 = pTVar4.GetSkillTableLevelData(iVar2, iVar3);
                        var auStack_e8_1 = GStack_170;
                        this_01.Add(auStack_e8_1);
                    }
                    if ((2) < (auStack_e8.mChain_skill))
                    {
                        iVar2 = this_00.Count;
                        if ((2) < (iVar2))
                        {
                            pTVar4 = TableManager.Instance;
                            iVar2 = this_00[2];
                            iVar3 = MAIFJOEGLMM[2];
                            GStack_170 = pTVar4.GetSkillTableLevelData(iVar2, iVar3);
                            var auStack_e8_1 = GStack_170;
                            this_01.Add(auStack_e8_1);
                        }
                        if ((3) < (auStack_e8.mChain_skill))
                        {
                            iVar2 = this_00.Count;
                            if ((3) < (iVar2))
                            {
                                pTVar4 = TableManager.Instance;
                                iVar2 = this_00[3];
                                iVar3 = MAIFJOEGLMM[3];
                                GStack_170 = pTVar4.GetSkillTableLevelData(iVar2, iVar3);
                                var auStack_e8_1 = GStack_170;
                                this_01.Add(auStack_e8_1);
                            }
                            if (((4) < (auStack_e8.mChain_skill)) && 4 < this_00.Count)
                            {
                                pTVar4 = TableManager.Instance;
                                iVar2 = this_00[4];
                                iVar3 = MAIFJOEGLMM[4];
                                GStack_170 = pTVar4.GetSkillTableLevelData(iVar2, iVar3);
                                var auStack_e8_1 = GStack_170;
                                this_01.Add(auStack_e8_1);
                            }
                        }
                    }
                }
            }
        }
        return this_01;
    }

    public static bool IsIgnoreChainSkill(int DJDJIIIGHLF, int GKGJFHNICHJ, List<int> INHKDHCDKFK, List<ChainSkillCheckData> KNGAFILMFOC, List<ChainSkillCheckData> JNIOIHKOCCN)
    {
        List<SkillHitInfoStr> pLVar1;
        List<int> pLVar2;
        bool bVar3;
        int iVar4;
        List<int> this_00;
        TableManager pTVar5;
        List<SkillTableLevelDataStr> pLVar6;
        SkillHitInfoStr GVar7;
        int iVar8;
        int iVar9;
        int iVar10;

        this_00 = new();
        if ((KNGAFILMFOC) == (null))
        {
            iVar8 = 0;
            while (true)
            {
                iVar4 = JNIOIHKOCCN.Count;
                if ((iVar4) <= (iVar8))
                {
                    break;
                }
                var auStack_2a8 = JNIOIHKOCCN[iVar8];
                pLVar2 = auStack_2a8.mCharObj.mChain_skill_level_list;
                iVar9 = auStack_2a8.mCharObj.mUltimate_transcendence_level;
                iVar4 = auStack_2a8.mCharObj.mID;
                if ((GKGJFHNICHJ) < (auStack_2a8.mCharObj.mUltimate_transcendence_level))
                {
                    pTVar5 = TableManager.Instance;
                    var auStack_2a8_1 = pTVar5.GetCharacterTable(iVar4);
                    iVar10 = auStack_2a8_1.mCharacterGroupUID;
                    pLVar6 = UIUtilityClass.GetChainSkillLevelDataList(iVar10, iVar9, pLVar2);
                    iVar4 = pLVar6.Count;
                    if ((0) < (iVar4))
                    {
                        iVar9 = 0;
                        while (true)
                        {
                            iVar4 = pLVar6.Count;
                            if ((iVar4) <= (iVar9))
                            {
                                break;
                            }
                            var auStack_2a8_2 = pLVar6[iVar9];
                            pLVar1 = auStack_2a8_2.mHitInfoList;
                            GVar7 = pLVar1[0];
                            this_00.AddRange(GVar7.mSpellTableIDList);
                            iVar9 = (iVar9) + (1);
                        }
                    }
                }
                iVar8 = (iVar8) + (1);
            }
        }
        else
        {
            iVar4 = KNGAFILMFOC.Count;
            if ((0) < (iVar4))
            {
                iVar8 = 0;
                do
                {
                    var auStack_2a8 = KNGAFILMFOC[iVar8];
                    pLVar2 = auStack_2a8.mPlacementTable.mChainSkillLevelList;
                    iVar9 = auStack_2a8.mPlacementTable.mUltimate_Transcendence_Level;
                    iVar4 = auStack_2a8.mPlacementTable.mCharacterTableID;
                    if ((GKGJFHNICHJ) < (auStack_2a8.mPlacementTable.mUltimate_Transcendence_Level))
                    {
                        pTVar5 = TableManager.Instance;
                        var auStack_2a8_1 = pTVar5.GetCharacterTable(iVar4);
                        iVar10 = auStack_2a8_1.mCharacterGroupUID;
                        pLVar6 = UIUtilityClass.GetChainSkillLevelDataList(iVar10, iVar9, pLVar2);
                        iVar4 = pLVar6.Count;
                        if ((0) < (iVar4))
                        {
                            iVar9 = 0;
                            while (true)
                            {
                                iVar4 = pLVar6.Count;
                                if ((iVar4) <= (iVar9))
                                {
                                    break;
                                }
                                var auStack_2a8_2 = pLVar6[iVar9];
                                pLVar1 = auStack_2a8_2.mHitInfoList;
                                GVar7 = pLVar1[0];
                                this_00.AddRange(GVar7.mSpellTableIDList);
                                iVar9 = (iVar9) + (1);
                            }
                        }
                    }
                    iVar8 = (iVar8) + (1);
                    iVar4 = KNGAFILMFOC.Count;
                } while ((iVar8) < (iVar4));
            }
        }
        iVar8 = 0;
        while (true)
        {
            iVar4 = this_00.Count;
            if ((iVar4) <= (iVar8))
            {
                break;
            }
            pTVar5 = TableManager.Instance;
            iVar4 = this_00[iVar8];
            var auStack_2a8 = pTVar5.GetSpellTable(iVar4);
            iVar4 = auStack_2a8.mTermsTypeValue;
            if ((auStack_2a8.mTypeEnum) == ESPELL_TYPE.IGNORE_CHAIN_SKILL)
            {
                bVar3 = BattleUtility.GetChainSkillTersmCharGroup(iVar4, out var local_64, out var local_68);
                if ((bVar3) && ((local_68) == (DJDJIIIGHLF)))
                {
                    return true;
                }
            }
            iVar8 = (iVar8) + (1);
        }
        return false;
    }

    public static void ShowNotEnoughTicket(Action ACNMKHLKKMF)
    {
        GameInfo this_00;
        StageStr GStack_220;
        StageStr GStack_128;

        this_00 = GameInfo.Instance;
        GStack_128 = this_00.CurrentStage;
        GStack_220 = GStack_128;
        UIUtilityClass.ShowNotEnoughTicket_1(GStack_220, ACNMKHLKKMF);
        return;
    }

    public static void ShowNotEnoughTicket_1(StageStr MEHEJGAEDNF, Action ACNMKHLKKMF)
    {
        TableManager pTVar2;
        string pSVar3;
        CommonMessageBox pCVar4;
        string pSVar7;

        var onFinish = ACNMKHLKKMF;
        pSVar3 = string.Empty;
        var bVar1 = MEHEJGAEDNF.mTicket_type;
        if ((bVar1) < EGAME_GOODS_TYPE.NORMAL_SUMMON_TICKET)
        {
            if ((bVar1) == EGAME_GOODS_TYPE.PVP_TICKET)
            {
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("common_msg0011");
                pCVar4 = CommonMessageBox.Instance;
                pSVar7 = String.Empty;
                pCVar4.ShowSelectTwoAndClose(pSVar3, pSVar7, pSVar7, "battleready0066", "lobby_0004", (HAIGDEJKPGC) =>
                {
                    UIManager pUVar2;
                    UI_Shop_EaseShop_Popup this_00;
                    if ((HAIGDEJKPGC) != (UI_MessageBox.Action.Select_2))
                    {
                        if ((HAIGDEJKPGC) != (UI_MessageBox.Action.Select_1))
                        {
                            return;
                        }
                        pUVar2 = UIManager.Instance;
                        if ((pUVar2) != (null))
                        {
                            pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Mailbox);
                            return;
                        }
                    }
                    pUVar2 = UIManager.Instance;
                    this_00 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Shop_EaseShop_Popup) as UI_Shop_EaseShop_Popup;
                    this_00.Set(GameDefine.Shop_Tab_Tmp.Item, onFinish);
                    return;
                });
                return;
            }
            else
            {
                if ((bVar1) != EGAME_GOODS_TYPE.PVE_TICKET)
                {
                    pCVar4 = CommonMessageBox.Instance;
                    pSVar7 = String.Empty;
                    pCVar4.ShowYesNo(pSVar3, pSVar7, pSVar7, (HAIGDEJKPGC) =>
                    {
                        UIManager this_00;
                        UI_Shop_EaseShop_Popup this_01;
                        if ((HAIGDEJKPGC) != (UI_MessageBox.Action.Yes))
                        {
                            return;
                        }
                        this_00 = UIManager.Instance;
                        this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Shop_EaseShop_Popup) as UI_Shop_EaseShop_Popup;
                        this_01.Set(GameDefine.Shop_Tab_Tmp.Item, onFinish);
                        return;
                    });
                    return;
                }
                pTVar2 = TableManager.Instance;
                pSVar3 = pTVar2.GetDescription("common_msg0012");
                pCVar4 = CommonMessageBox.Instance;
                pSVar7 = String.Empty;
                pCVar4.ShowSelectTwoAndClose(pSVar3, pSVar7, pSVar7, "battleready0066", "lobby_0004", (HAIGDEJKPGC) =>
                {
                    UIManager pUVar2;
                    UI_Shop_EaseShop_Popup this_00;
                    if ((HAIGDEJKPGC) != (UI_MessageBox.Action.Select_2))
                    {
                        if ((HAIGDEJKPGC) != (UI_MessageBox.Action.Select_1))
                        {
                            return;
                        }
                        pUVar2 = UIManager.Instance;
                        if ((pUVar2) != (null))
                        {
                            pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Mailbox);
                            return;
                        }
                    }
                    pUVar2 = UIManager.Instance;
                    this_00 = pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Shop_EaseShop_Popup) as UI_Shop_EaseShop_Popup;
                    this_00.Set(GameDefine.Shop_Tab_Tmp.Item, onFinish);
                    return;
                });
                return;
            }
        }
        if ((bVar1) == EGAME_GOODS_TYPE.EQUIP_CHALLENGE_TICKET)
        {
            pTVar2 = TableManager.Instance;
            pSVar3 = pTVar2.GetDescription("advanced_dunegeon_02");
            pCVar4 = CommonMessageBox.Instance;
            pCVar4.ShowOk(pSVar3, string.Empty, string.Empty, null);
            return;
        }
        pCVar4 = CommonMessageBox.Instance;
        pSVar7 = String.Empty;
        pCVar4.ShowYesNo(pSVar3, pSVar7, pSVar7, (HAIGDEJKPGC) =>
        {
            UIManager this_00;
            UI_Shop_EaseShop_Popup this_01;
            if ((HAIGDEJKPGC) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            this_00 = UIManager.Instance;
            this_01 = this_00.CreateSubUI(UIManager.eSUB_UI.UI_Shop_EaseShop_Popup) as UI_Shop_EaseShop_Popup;
            this_01.Set(GameDefine.Shop_Tab_Tmp.Item, onFinish);
            return;
        });
        return;
    }

    public static string GetRemainTimeText(TimeSpan ILCBCFCLFLA)
    {
        bool bVar1;
        string[] plVar3;
        TableManager pTVar4;
        string pSVar5;
        int[] lVar6;
        bool uVar8;
        string pSVar9;
        int uVar11;
        object pOVar12;
        int piVar13;
        int lVar14;
        int iStack_6c;
        TimeSpan TStack_68;

        TStack_68 = ILCBCFCLFLA;
        pSVar9 = string.Empty;
        plVar3 = new string[3];
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0043");
        plVar3[0] = pSVar5;
        pTVar4 = TableManager.Instance;
        pSVar5 = pTVar4.GetDescription("common0044");
        plVar3[1] = pSVar5;
        pTVar4 = TableManager.Instance;
        if ((pTVar4) != (null))
        {
            pSVar5 = pTVar4.GetDescription("common0045");
            plVar3[2] = pSVar5;
            lVar6 = new int[3];
            var uVar2 = Inlined.FUN_00fafb4c(TStack_68);
            lVar6[0] = uVar2;
            uVar2 = Inlined.FUN_00fafb78(TStack_68);
            lVar6[1] = uVar2;
            uVar2 = Inlined.FUN_00fafbc0(TStack_68);
            uVar11 = lVar6.Length;
            lVar6[2] = uVar2;
            if ((uVar11) != (0))
            {
                uVar8 = Inlined.FUN_024e61bc(lVar6[0], 0);
                if (uVar8)
                {
                    uVar8 = Inlined.FUN_024e61bc(lVar6[1], 0);
                    if (uVar8)
                    {
                        uVar8 = Inlined.FUN_024e61bc(lVar6[2], 0);
                        if (uVar8)
                        {
                            pTVar4 = TableManager.Instance;
                            if ((pTVar4) != (null))
                            {
                                pSVar9 = pTVar4.GetDescription("game_option_097");
                                pSVar9 = UtilityClass.StrFormat(" {0}", pSVar9);
                                return pSVar9;
                            }
                        }
                    }
                }
                if ((0) < plVar3.Length)
                {
                    uVar11 = 0;
                    do
                    {
                        lVar14 = uVar11;
                        piVar13 = lVar6[lVar14];
                        if ((0) < (piVar13))
                        {
                            bVar1 = string.IsNullOrEmpty(pSVar9);
                            iStack_6c = piVar13;
                            if (bVar1)
                            {
                                pOVar12 = plVar3[lVar14];
                                pSVar9 = UtilityClass.StrFormat("{0:00}{1}", iStack_6c, pOVar12);
                            }
                            else
                            {
                                pOVar12 = plVar3[lVar14];
                                pSVar9 = UtilityClass.StrFormat("{0} {1:00}{2}", pSVar9, iStack_6c, pOVar12);
                            }
                        }
                        uVar11 = (uVar11) + (1);
                    } while ((uVar11) < plVar3.Length);
                }
                return pSVar9;
            }
        }
        return string.Empty;
    }

    public static IEnumerator SetCharPosition(ViewPawn viewPawn, UI_CommonRolling rolling, bool immediatly, bool bTempPosition = true)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        Transform pTVar2;
        bool uVar3;
        CharacterData pUVar4;
        Transform this_00;
        ViewPawn pVVar5;
        Vector3 VVar12;
        Vector3 VVar13;
        Vector3 VVar14;
        Vector3 VVar15;
        Vector3 VVar16;
        Vector3 other;
        Vector3 VStack_60;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                if ((bTempPosition) != (false))
                {
                    pTVar2 = viewPawn.transform;
                    VStack_60 = new(1000, 1000, 0);
                    VVar12.z = VStack_60.z;
                    VVar12.x = VStack_60.x;
                    VVar12.y = VStack_60.y;
                    pTVar2.localPosition = VVar12;
                }
                if ((immediatly) == (false))
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            pVVar5 = viewPawn;
            uVar3 = pVVar5.GetFollowRootboneRolling();
            pVVar5 = viewPawn;
            if (!uVar3)
            {
                pTVar2 = pVVar5.transform;
                VVar12 = Vector3.zero;
                pTVar2.position = VVar12;
                pTVar2 = viewPawn.transform;
                this_00 = viewPawn.transform;
                VVar12 = this_00.localPosition;
                VStack_60 = new(0, VVar12.y, 0);
                VVar13.z = VStack_60.z;
                VVar13.x = VStack_60.x;
                VVar13.y = VStack_60.y;
                pTVar2.localPosition = VVar13;
            }
            else
            {
                pUVar4 = pVVar5.GetComponent<CharacterData>();
                pTVar2 = pUVar4.RootboneTransform;
                VVar12 = pTVar2.position;
                pTVar2 = rolling.transform;
                VVar13 = pTVar2.position;
                pTVar2 = viewPawn.transform;
                VVar14 = pTVar2.position;
                pTVar2 = rolling.transform;
                VVar15 = pTVar2.position;
                pTVar2 = viewPawn.transform;
                VVar16 = pTVar2.position;
                pTVar2 = viewPawn.transform;
                other.y = 0.0f;
                other.x = ((VVar13.x) + (VVar14.x)) - (VVar12.x);
                other.z = ((VVar15.z) + (VVar16.z)) - (VVar12.z);
                VStack_60 = new(other.x, other.y, other.z);
                VVar14.z = VStack_60.z;
                VVar14.x = VStack_60.x;
                VVar14.y = VStack_60.y;
                pTVar2.position = VVar14;
            }
            yield break;
        }
    }

    public static string GetAttackRangeTypeDescription(ECHAR_ATTACK_RANGE_TYPE OMFLOJFMKNO)
    {
        bool bVar1;
        DescriptionTableStr GVar2;
        string pSVar4;
        TableManager this_00;
        string ppSVar5;

        var auStack_24 = OMFLOJFMKNO;
        switch (OMFLOJFMKNO)
        {
            case ECHAR_ATTACK_RANGE_TYPE.ROOK:
                this_00 = TableManager.Instance;
                ppSVar5 = "common0052";
                break;
            case ECHAR_ATTACK_RANGE_TYPE.BISHOP:
                this_00 = TableManager.Instance;
                ppSVar5 = "common0053";
                break;
            case ECHAR_ATTACK_RANGE_TYPE.KING:
                this_00 = TableManager.Instance;
                ppSVar5 = "common0055";
                break;
            case ECHAR_ATTACK_RANGE_TYPE.KNIGHT:
                this_00 = TableManager.Instance;
                ppSVar5 = "common0054";
                break;
            case ECHAR_ATTACK_RANGE_TYPE.QUEEN:
                this_00 = TableManager.Instance;
                ppSVar5 = "common0056";
                break;
            default:
                pSVar4 = auStack_24.ToString();
                return pSVar4;
        }
        pSVar4 = ppSVar5;
        bVar1 = string.IsNullOrEmpty(pSVar4);
        if (bVar1)
        {
            GVar2.mText = String.Empty;
        }
        else
        {
            bVar1 = this_00.OPGEHBMFCID.ContainsKey(pSVar4);
            if (!(bVar1))
            {
                pSVar4 = this_00.GetDescription_Local(pSVar4);
                return pSVar4;
            }
            GVar2 = this_00.OPGEHBMFCID[pSVar4];
        }
        return GVar2.mText;
    }

    public static string GetFormatDescription_1(string DACPJPKFMAG, object BBKDNMIGAFA, object FJIFEIABLFE)
    {
        TableManager this_00;
        string pSVar1;

        this_00 = TableManager.Instance;
        pSVar1 = this_00.GetDescription(DACPJPKFMAG);
        pSVar1 = string.Format(pSVar1, BBKDNMIGAFA, FJIFEIABLFE);
        return pSVar1;
    }

    public static bool IsEnoughCostumeSlot(int ICCHFBBAFKP)
    {
        int iVar1;
        UserInfo pUVar2;
        UserInfoObj GStack_108;

        pUVar2 = UserInfo.Instance;
        GStack_108 = pUVar2.UserInfoObj;
        pUVar2 = UserInfo.Instance;
        iVar1 = pUVar2.AllCostumeCount();
        return ((iVar1) + (ICCHFBBAFKP)) <= (GStack_108.mCostumeSlotNum);
    }

    public static string GetDescription_EquipSetEffect_Simple(EEQUIPMENT_SET_TYPE OGDMNBKFDAK)
    {
        TableManager this_00;
        string pSVar1;
        string ppSVar2;

        switch (OGDMNBKFDAK)
        {
            case EEQUIPMENT_SET_TYPE.ATTACK_UP:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_apply_set_0001";
                break;
            case EEQUIPMENT_SET_TYPE.DEFENSE_UP:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_apply_set_0002";
                break;
            case EEQUIPMENT_SET_TYPE.COOPATTACK_UP:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_apply_set_0003";
                break;
            case EEQUIPMENT_SET_TYPE.HP_UP:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_apply_set_0004";
                break;
            case EEQUIPMENT_SET_TYPE.CRITICAL_HIT_UP:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_apply_set_0005";
                break;
            case EEQUIPMENT_SET_TYPE.CRITICAL_DAMAGE_UP:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_apply_set_0006";
                break;
            case EEQUIPMENT_SET_TYPE.SPELL_HIT_UP:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_apply_set_0007";
                break;
            case EEQUIPMENT_SET_TYPE.SPELL_RESISTANCE_UP:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_apply_set_0008";
                break;
            case EEQUIPMENT_SET_TYPE.COUNTER_ATTACK:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_apply_set_0009";
                break;
            case EEQUIPMENT_SET_TYPE.BLOOD_SUCK:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_apply_set_0010";
                break;
            case EEQUIPMENT_SET_TYPE.DESTROY:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_apply_set_0011";
                break;
            case EEQUIPMENT_SET_TYPE.SWOON:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_apply_set_0012";
                break;
            default:
                return String.Empty;
        }
        pSVar1 = this_00.GetDescription(ppSVar2);
        return pSVar1;
    }

    public static string GetDescription_SetNum(EEQUIPMENT_SET_TYPE OGDMNBKFDAK)
    {
        TableManager pTVar2;
        List<EquipmentSet> this_00;
        string pSVar3;
        string ppSVar4;
        EquipmentSet GStack_50;

        pTVar2 = TableManager.Instance;
        this_00 = pTVar2.GetEquipmentSets(OGDMNBKFDAK);
        GStack_50 = this_00[0];
        if ((GStack_50.mVolume) == (2))
        {
            pTVar2 = TableManager.Instance;
            ppSVar4 = "equipment10";
        }
        else
        {
            pTVar2 = TableManager.Instance;
            ppSVar4 = "equipment11";
        }
        pSVar3 = pTVar2.GetDescription(ppSVar4);
        return pSVar3;
    }

    public static string GetEquipName(EquipmentObj DKEENLDPPDI)
    {
        TableManager this_00;
        string IPJKHGDPJFJ;
        EquipmentMainStr GStack_98;

        this_00 = TableManager.Instance;
        GStack_98 = this_00.GetEquipmentMainTable(DKEENLDPPDI.mID);
        var bVar1 = DKEENLDPPDI.mPrefix_opt_type;
        if ((bVar1) != (GameDefine.EEQUIPMENT_STAT_TYPE.NONE))
        {
            IPJKHGDPJFJ = UIUtilityClass.GetDescription_EquipPrefix(bVar1);
            GStack_98.mNameDesStr = UtilityClass.StrFormat_1("{0} {1}", IPJKHGDPJFJ, GStack_98.mNameDesStr);
        }
        return GStack_98.mNameDesStr;
    }

    public static void InsertToInven(RewardItemObj EOLKNNEFNDK)
    {
        int iVar2;
        UserInfo pUVar3;
        List<RewardItemObj.Item> this_00;
        int index;
        EquipmentObj GStack_360;
        CharacterObj GStack_318;

        this_00 = EOLKNNEFNDK.mReward_item_obj_list;
        index = 0;
        var uVar1 = EOLKNNEFNDK.mItemType;
        while (true)
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
            {
                pUVar3 = UserInfo.Instance;
                var auStack_198 = this_00[index];
                GStack_360 = auStack_198.mEquipObj;
                pUVar3.AddNewEquip(GStack_360);
            }
            else if (uVar1 == EGAME_GOODS_TYPE.ITEM)
            {
                pUVar3 = UserInfo.Instance;
                var auStack_198 = this_00[index];
                pUVar3.AddItemObj(auStack_198.mItemObj);
            }
            else if (uVar1 == EGAME_GOODS_TYPE.CHAR)
            {
                pUVar3 = UserInfo.Instance;
                var auStack_198 = this_00[index];
                var auStack_258 = auStack_198;
                GStack_318 = auStack_258.mCharObj;
                pUVar3.AddNewChar(GStack_318);
            }
            index = (index) + (1);
        }
        return;
    }

    public static bool IsMaxSkillLv(CharacterObj EANLOPNHBIE)
    {
        int iVar1;
        TableManager pTVar2;
        int uVar4;
        int[] pIVar5;
        CharacterTableStr GStack_1c0;
        CharacterTableStr GStack_108;

        GStack_108 = new();
        pTVar2 = TableManager.Instance;
        GStack_1c0 = pTVar2.GetCharacterTable(EANLOPNHBIE.mID);
        GStack_108 = GStack_1c0;
        iVar1 = Inlined.FUN_01a258dc(GStack_108);
        if ((0) < (iVar1))
        {
            uVar4 = 0;
            do
            {
                pTVar2 = TableManager.Instance;
                iVar1 = Inlined.FUN_01a259a0(GStack_108, uVar4, out var _);
                var GStack_1c0_1 = pTVar2.GetSkillTable(iVar1);
                pIVar5 = EANLOPNHBIE.mSkillLevels;
                if ((pIVar5[uVar4]) < (GStack_1c0_1.mMaxLevel))
                {
                    return false;
                }
                uVar4 = (uVar4) + (1);
                iVar1 = Inlined.FUN_01a258dc(GStack_108);
            } while ((uVar4) < (iVar1));
        }
        return true;
    }

    public static void VisitAction(long HBKDNMBEJPE, string MALGFADEIPN, bool GIFKIEKEMAL)
    {
        TableManager this_00;
        string pSVar1;
        CommonMessageBox this_01;
        NetworkManager this_03;
        HttpData_GetVisitFriend this_04;
        string IPJKHGDPJFJ;
        long HBKDNMBEJPE_00;

        var nVisitUserId = HBKDNMBEJPE;
        var strVisitUserName = MALGFADEIPN;
        if (!(GIFKIEKEMAL))
        {
            this_03 = NetworkManager.Instance;
            HBKDNMBEJPE_00 = nVisitUserId;
            this_04 = new(HBKDNMBEJPE_00);
            this_03.SendPacket<HttpData_GetVisitFriend>(this_04, (HGHKHGHPLOG) =>
            {
                UPSceneManager this_01;
                
                var recvData = HGHKHGHPLOG;
                this_01 = UPSceneManager.Instance;
                this_01.BeginFade(() =>
                {
                    SceneType UVar1;
                    eMAIN_UI UVar2;
                    UPSceneManager pUVar3;
                    UIManager pUVar4;

                    Action load = () => UIUtilityClass_c_DisplayClass79_1__VisitAction_b__3(recvData);
                    pUVar3 = UPSceneManager.Instance;
                    UVar1 = pUVar3.CurrentSceneType;
                    if ((UVar1) == (UPSceneManager.SceneType.Lobby))
                    {
                        pUVar4 = UIManager.Instance;
                        UVar2 = pUVar4.GetCurrentMainUiType();
                        if ((UVar2) != (UIManager.eMAIN_UI.UI_Summon))
                        {
                            pUVar4 = UIManager.Instance;
                            UVar2 = pUVar4.GetCurrentMainUiType();
                            if ((UVar2) != (UIManager.eMAIN_UI.UI_Guild_Battle))
                            {
                                load.Invoke();
                                return;
                            }
                        }
                        pUVar3 = UPSceneManager.Instance;
                        pUVar3.LoadSceneLobbyOther("Lobby", () => load.Invoke());
                        return;
                    }
                    pUVar3 = UPSceneManager.Instance;
                    pUVar3.ChangeScene(UPSceneManager.SceneType.Lobby, false, load);
                    return;
                }, 0.1f, false, GameDefine.ELOADING_DESCRIPTION_TYPE.NONE);
                return;
            }, true);
            return;
        }
        this_00 = TableManager.Instance;
        pSVar1 = this_00.GetDescription("common_msg0024");
        IPJKHGDPJFJ = strVisitUserName;
        pSVar1 = UtilityClass.StrFormat(pSVar1, IPJKHGDPJFJ);
        this_01 = CommonMessageBox.Instance;
        this_01.ShowYesNo(pSVar1, string.Empty, string.Empty, (IHDIMAPMCNH) =>
        {
            bool bVar2;
            eMAIN_UI UVar3;
            UIManager pUVar4;
            BaseSubUI pBVar5;
            string MALGFADEIPN;
            long HBKDNMBEJPE;

            if ((IHDIMAPMCNH) != (UI_MessageBox.Action.Yes))
            {
                return;
            }
            pUVar4 = UIManager.Instance;
            UVar3 = pUVar4.GetCurrentMainUiType();
            if ((UVar3) == (UIManager.eMAIN_UI.UI_Collection))
            {
                pUVar4 = UIManager.Instance;
                bVar2 = pUVar4.IsExistSubUI(UIManager.eSUB_UI.UI_Collection_Forum_Popup);
                if (bVar2)
                {
                    pUVar4 = UIManager.Instance;
                    pBVar5 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Collection_Forum_Popup);
                    pBVar5.CustomBackFunction();
                }
                pUVar4 = UIManager.Instance;
                bVar2 = pUVar4.IsExistSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup);
                if (bVar2)
                {
                    pUVar4 = UIManager.Instance;
                    pBVar5 = pUVar4.GetSubUI(UIManager.eSUB_UI.UI_Collection_Info_Popup);
                    pBVar5.CustomBackFunction();
                    HBKDNMBEJPE = nVisitUserId;
                    MALGFADEIPN = strVisitUserName;
                    UIUtilityClass.VisitAction(HBKDNMBEJPE, MALGFADEIPN, false);
                    return;
                }
            }
            HBKDNMBEJPE = nVisitUserId;
            MALGFADEIPN = strVisitUserName;
            UIUtilityClass.VisitAction(HBKDNMBEJPE, MALGFADEIPN, false);
            return;
        });
        return;
    }

    private static void UIUtilityClass_c_DisplayClass79_1__VisitAction_b__3(Dictionary<string, object> recvData)
    {
        bool bVar2;
        ChatManager this_00;
        UserInfo pUVar4;
        Dictionary<int, List<int>> IOGPDGMAHAP;
        UIManager this_01;
        UI_Lobby this_02;
        GameInfo pGVar5;
        TableManager this_03;
        UPSceneManager this_04;
        ActionPack TVar11;
        ActionPack TVar12;
        ActionPack TVar13;
        bool bVar3;

        this_00 = ChatManager.Instance;
        this_00.CloseMainUI();
        pUVar4 = UserInfo.Instance;
        pUVar4.ParseVisitInfo(recvData);
        pUVar4 = UserInfo.Instance;
        IOGPDGMAHAP = ServerObjectParser.CharGroupIDDirectionSetting(recvData);
        pUVar4.AllCharDirectionSetting(IOGPDGMAHAP);
        this_01 = UIManager.Instance;
        this_02 = this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Lobby) as UI_Lobby;
        this_02.SetCameraStateMain();
        pUVar4 = UserInfo.Instance;
        bVar2 = pUVar4.IsDoingVisit();
        if (bVar2)
        {
            this_04 = UPSceneManager.Instance;
            this_04.EndFade(null, 0.5f);
            return;
        }
        pGVar5 = GameInfo.Instance;
        TVar11 = pGVar5.VisitFromWhere;
        if ((TVar11.mType) == Goto.Type.Lobby)
        {
            this_04 = UPSceneManager.Instance;
            this_04.EndFade(null, 0.5f);
            return;
        }
        pGVar5 = GameInfo.Instance;
        TVar11 = pGVar5.VisitFromWhere;
        if ((TVar11.mType) == Goto.Type.StageNotReady)
        {
            this_03 = TableManager.Instance;
            pGVar5 = GameInfo.Instance;
            TVar11 = pGVar5.VisitFromWhere;
            var auStack_a0 = this_03.GetCronustowerInfo(TVar11.mValue1);
            var lStack_70 = auStack_a0;
            bVar3 = lStack_70.Equals(new CronustowerStr());
            bVar3 = !bVar3;
        }
        else
        {
            pGVar5 = GameInfo.Instance;
            TVar11 = pGVar5.VisitFromWhere;
            if ((TVar11.mType) == Goto.Type.Community)
            {
                pGVar5 = GameInfo.Instance;
                TVar11 = pGVar5.VisitFromWhere;
                bVar3 = (TVar11.mValue1) == (1);
            }
            else
            {
                pGVar5 = GameInfo.Instance;
                TVar11 = pGVar5.VisitFromWhere;
                if ((TVar11.mType) != (Goto.Type.GUILD_BATTLE))
                {
                    pGVar5 = GameInfo.Instance;
                    TVar11 = pGVar5.VisitFromWhere;
                    if ((TVar11.mType) != (Goto.Type.WORLD_BOSS))
                    {
                        pGVar5 = GameInfo.Instance;
                        TVar11 = pGVar5.VisitFromWhere;
                        if ((TVar11.mType) != (Goto.Type.WORLD_BOSS_ATTACK))
                        {
                            pGVar5 = GameInfo.Instance;
                            TVar11 = pGVar5.VisitFromWhere;
                            bVar3 = (TVar11.mType) == (Goto.Type.COLLECTION_FORUM);
                            pGVar5 = GameInfo.Instance;
                            TVar11 = pGVar5.VisitFromWhere;
                            pGVar5 = GameInfo.Instance;
                            TVar12 = pGVar5.VisitFromWhere;
                            pGVar5 = GameInfo.Instance;
                            TVar13 = pGVar5.VisitFromWhere;
                            ToMove.Excute(TVar11.mType, false, TVar12.mValue1, TVar13.mValue2);
                            pGVar5 = GameInfo.Instance;
                            pGVar5.VisitFromWhere = new();
                            if (bVar3)
                            {
                                return;
                            }
                            this_04 = UPSceneManager.Instance;
                            this_04.EndFade(null, 0.5f);
                            return;
                        }
                    }
                }
                bVar3 = true;
            }
        }
        pGVar5 = GameInfo.Instance;
        TVar11 = pGVar5.VisitFromWhere;
        pGVar5 = GameInfo.Instance;
        TVar12 = pGVar5.VisitFromWhere;
        pGVar5 = GameInfo.Instance;
        TVar13 = pGVar5.VisitFromWhere;
        ToMove.Excute(TVar11.mType, false, TVar12.mValue1, TVar13.mValue2);
        pGVar5 = GameInfo.Instance;
        pGVar5.VisitFromWhere = new();
        if (bVar3)
        {
            return;
        }
        this_04 = UPSceneManager.Instance;
        this_04.EndFade(null, 0.5f);
        return;
    }

    public static string GetSetName(EEQUIPMENT_SET_TYPE EODEHPPLFGM)
    {
        TableManager this_00;
        string pSVar2;
        int local_24;

        local_24 = 0;
        if (EODEHPPLFGM == EEQUIPMENT_SET_TYPE.NONE)
        {
            this_00 = TableManager.Instance;
            pSVar2 = "equipment_set_name_0099";
        }
        else
        {
            this_00 = TableManager.Instance;
            local_24 = (int)EODEHPPLFGM - (1);
            var IBCMBJBAJOD = Inlined.FUN_024e6208(local_24, "00");
            pSVar2 = UtilityClass.StrFormat_1("{0}{1}", "equipment_set_name_00", IBCMBJBAJOD);
        }
        pSVar2 = this_00.GetDescription(pSVar2);
        return pSVar2;
    }

    public static int GetRelicPrice(EquipmentObj DKEENLDPPDI)
    {
        UserInfo this_01;
        bool uVar3;
        TableManager this_00;
        GmsHotTimeEventObj GStack_c8;

        this_01 = UserInfo.Instance;
        GStack_c8 = this_01.GetGmsHotTimeEvent(ChapterType.None, GmsHotTimeEventObj.eEVENT_TYPE.EQUIP);
        var lStack_60 = GStack_c8;
        uVar3 = lStack_60.Equals(new GmsHotTimeEventObj());
        if (uVar3)
        {
            this_00 = TableManager.Instance;
            var GStack_c8_00 = this_00.GetEquipmentGrade(DKEENLDPPDI.mGrade, DKEENLDPPDI.mEnchantLevel);
            switch (DKEENLDPPDI.mSub_opt_type_list.Length)
            {
                case 0:
                    return GStack_c8_00.mRelease_price;
                case 1:
                    return GStack_c8_00.mRelease_price_01;
                case 2:
                    return GStack_c8_00.mRelease_price_02;
                case 3:
                    return GStack_c8_00.mRelease_price_03;
                case 4:
                    return GStack_c8_00.mRelease_price_04;
            }
        }
        return 0;
    }

    public static string GetEquipQuality(EquipmentObj DKEENLDPPDI)
    {
        TableManager this_00;
        string pSVar1;
        string ppSVar2;

        switch (DKEENLDPPDI.mSub_opt_type_list.Length)
        {
            case 0:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_quality_0001";
                break;
            case 1:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_quality_0002";
                break;
            case 2:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_quality_0003";
                break;
            case 3:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_quality_0004";
                break;
            case 4:
                this_00 = TableManager.Instance;
                ppSVar2 = "equipment_quality_0005";
                break;
            default:
                return string.Empty;
        }
        pSVar1 = this_00.GetDescription(ppSVar2);
        return pSVar1;
    }

    public static IEnumerator SetCostumeCharPosition(ViewPawn viewPawn, UI_CommonRolling rolling, bool unk1, bool unk2)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        Transform this_00;
        UI_CommonRolling KIKPINKHBOO;
        ViewPawn EFMKCBFLOGN;
        Vector3 value;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_00 = viewPawn.transform;
                value = Vector3.zero;
                this_00.localPosition = value;
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                EFMKCBFLOGN = viewPawn;
                KIKPINKHBOO = rolling;
                UIUtilityClass.SetCharPosition(EFMKCBFLOGN, KIKPINKHBOO, false, true);
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }

    public static string GetSpriteName_CollectionGrade(ELEGEND_CHAR_TYPE OMFLOJFMKNO, bool HPEGPDPLHKA)
    {
        string ppSVar2;

        if (((OMFLOJFMKNO) == (ELEGEND_CHAR_TYPE.BIRTH)) || ((OMFLOJFMKNO) == (ELEGEND_CHAR_TYPE.NORMAL)))
        {
            if (HPEGPDPLHKA)
            {
                ppSVar2 = UIUtilityClass.CIFLCOHNNOH;
                return ppSVar2;
            }
        }
        else
        {
            if ((OMFLOJFMKNO) == (ELEGEND_CHAR_TYPE.NONE))
            {
                if (HPEGPDPLHKA)
                {
                    ppSVar2 = UIUtilityClass.IFOHCDGBHKF;
                    return ppSVar2;
                }
            }
        }
        ppSVar2 = UIUtilityClass.JAOLPPEGLEM;
        return ppSVar2;
    }

    public static string GetRewardName(RewardTableStr FHPCICGCMNM)
    {
        TableManager pTVar2;
        string pSStack_98;

        var uVar1 = FHPCICGCMNM.mType;
        if ((uVar1) == EGAME_GOODS_TYPE.EQUIPMENT)
        {
            pTVar2 = TableManager.Instance;
            var auStack_d8 = pTVar2.GetEquipmentMainTable(FHPCICGCMNM.mRewardID);
            pSStack_98 = auStack_d8.mNameDesStr;
        }
        else
        {
            if ((uVar1) == EGAME_GOODS_TYPE.ITEM)
            {
                pTVar2 = TableManager.Instance;
                var auStack_d8 = pTVar2.GetItemInfo(FHPCICGCMNM.mRewardID);
                pSStack_98 = auStack_d8.mNameStr;
            }
            if ((uVar1) == EGAME_GOODS_TYPE.CHAR)
            {
                pTVar2 = TableManager.Instance;
                var auStack_d8 = pTVar2.GetCharacterTable(FHPCICGCMNM.mRewardID);
                pSStack_98 = auStack_d8.mCharNameStr;
            }
            else
            {
                pTVar2 = TableManager.Instance;
                var auStack_d8 = pTVar2.GetGoodsTable(FHPCICGCMNM.mType);
                pSStack_98 = auStack_d8.mNameDesStr;
            }
        }
        return pSStack_98;
    }

    public static string GetGoodsIcon_Small(EGAME_GOODS_TYPE JMPKOIFLIHL)
    {
        TableManager pTVar1;
        CommonRscStr GStack_98;
        GoodsStr GStack_78;

        pTVar1 = TableManager.Instance;
        GStack_78 = pTVar1.GetGoodsTable(JMPKOIFLIHL);
        pTVar1 = TableManager.Instance;
        GStack_98 = pTVar1.GetCommonRscInfo(GStack_78.mReward_ResourceId);
        return GStack_98.mRsc1_Sprite;
    }

    public static string GetSpriteName_Pattern_1(GameDefine.ESKILL_TARGET_TYPE OMFLOJFMKNO)
    {
        string ppSVar1;

        switch ((short)OMFLOJFMKNO)
        {
            case 0x3e9:
                ppSVar1 = UIUtilityClass.AEBMCOINPAL;
                break;
            case 0x3ea:
                ppSVar1 = UIUtilityClass.CBGBLMNDNDH;
                break;
            case 0x3eb:
                ppSVar1 = UIUtilityClass.KANNGPLLAPI;
                break;
            case 0x3ec:
                ppSVar1 = UIUtilityClass.IEJFPCLIKGE;
                break;
            case 0x3ed:
                ppSVar1 = UIUtilityClass.NBPBJPGNJPG;
                break;
            default:
                ppSVar1 = String.Empty;
                break;
        }
        return ppSVar1;
    }

    public static void SetEventDelegate(MonoBehaviour JKGLKJNPHNO, List<EventDelegate> GKMEFHBPPKM, string PFBICBDNPFF, object LNENGBAHBKI, System.Type OMFLOJFMKNO)
    {
        EventDelegate this_01;
        Parameter this_00;
        Parameter[] pEVar1;

        this_01 = new(JKGLKJNPHNO, PFBICBDNPFF);
        this_00 = new()
        {
            value = LNENGBAHBKI,
            expectedType = OMFLOJFMKNO
        };
        pEVar1 = this_01.parameters;
        pEVar1[0] = this_00;
        EventDelegate.Set(GKMEFHBPPKM, this_01);
        return;
    }

    public static int GetPackageRscId(EGAME_GOODS_TYPE OMFLOJFMKNO, int LNENGBAHBKI)
    {
        int iVar1;
        TableManager pTVar2;
        int NBFKAKBLABM;
        GameTableDataStr GVar4;
        int uVar3_00;

        var uVar3 = OMFLOJFMKNO;
        uVar3_00 = (int)uVar3;
        if ((uVar3) == EGAME_GOODS_TYPE.GOLD)
        {
            pTVar2 = TableManager.Instance;
            NBFKAKBLABM = 0x496a6;
        }
        else
        {
            if ((uVar3) == EGAME_GOODS_TYPE.HIGH_SUMMON_TICKET)
            {
                pTVar2 = TableManager.Instance;
                if ((pTVar2) != (null))
                {
                    GVar4 = pTVar2.GetGameInfo(0x496b0, 0);
                    uVar3_00 = 1;
                    if ((GVar4.mValue01) < (LNENGBAHBKI))
                    {
                        uVar3_00 = 2;
                    }
                    return uVar3_00 + 170000;
                }
            }
            if ((uVar3) != EGAME_GOODS_TYPE.ELYON)
            {
                return ((uVar3_00) * (10000)) + 1;
            }
            pTVar2 = TableManager.Instance;
            NBFKAKBLABM = 0x4969c;
        }
        GVar4 = pTVar2.GetGameInfo(NBFKAKBLABM, 0);
        iVar1 = 0;
        if ((GVar4.mValue01) != (0))
        {
            iVar1 = (LNENGBAHBKI) / (GVar4.mValue01);
        }
        return (iVar1) + ((uVar3_00) * (10000));
    }

    public static void SetWorldBossGrade_Boss(UISprite AFGHGGHIJIN, UILabel EPJCBLKHBGN, long OHHLEPDKMCN)
    {
        bool bVar1;
        int iVar2;
        TableManager pTVar3;
        List<WorldBoss_Grade> this_00;
        string pSVar4;
        int index;
        WorldBoss_Grade GStack_90;

        pTVar3 = TableManager.Instance;
        this_00 = pTVar3.GetWorldBoss_Grade();
        bVar1 = AFGHGGHIJIN != null;
        if (bVar1)
        {
            iVar2 = this_00.Count;
            GStack_90 = this_00[(iVar2) + (-(1))];
            pSVar4 = GStack_90.mGrade_rsc;
            UIUtilityClass.SetSprite(pSVar4, AFGHGGHIJIN);
        }
        bVar1 = EPJCBLKHBGN != null;
        if (bVar1)
        {
            pTVar3 = TableManager.Instance;
            iVar2 = this_00.Count;
            GStack_90 = this_00[(iVar2) + (-(1))];
            pSVar4 = pTVar3.GetDescription(GStack_90.mGrade_desc);
            EPJCBLKHBGN.text = pSVar4;
        }
        index = 0;
        while (true)
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            GStack_90 = this_00[index];
            if ((GStack_90.mGrade_score) <= (OHHLEPDKMCN))
            {
                break;
            }
            index = (index) + (1);
        }
        bVar1 = AFGHGGHIJIN != null;
        if (bVar1)
        {
            GStack_90 = this_00[index];
            UIUtilityClass.SetSprite(GStack_90.mGrade_rsc, AFGHGGHIJIN);
        }
        bVar1 = EPJCBLKHBGN != null;
        if (!(bVar1))
        {
            return;
        }
        pTVar3 = TableManager.Instance;
        GStack_90 = this_00[index];
        pSVar4 = pTVar3.GetDescription(GStack_90.mGrade_desc);
        if ((EPJCBLKHBGN) != (null))
        {
            EPJCBLKHBGN.text = pSVar4;
            return;
        }
    }

    public static void SetWorldBossGrade_Season(UISprite AFGHGGHIJIN, UILabel EPJCBLKHBGN, long OHHLEPDKMCN)
    {
        bool bVar1;
        int iVar2;
        TableManager pTVar3;
        List<WorldBoss_Grade> this_00;
        string pSVar4;
        int index;
        WorldBoss_Grade GStack_90;

        pTVar3 = TableManager.Instance;
        this_00 = pTVar3.GetWorldBoss_Grade();
        bVar1 = AFGHGGHIJIN != null;
        if (bVar1)
        {
            iVar2 = this_00.Count;
            GStack_90 = this_00[(iVar2) + (-(1))];
            pSVar4 = GStack_90.mGrade_rsc;
            UIUtilityClass.SetSprite(pSVar4, AFGHGGHIJIN);
        }
        bVar1 = EPJCBLKHBGN != null;
        if (bVar1)
        {
            pTVar3 = TableManager.Instance;
            iVar2 = this_00.Count;
            GStack_90 = this_00[(iVar2) + (-(1))];
            pSVar4 = pTVar3.GetDescription(GStack_90.mGrade_desc);
            EPJCBLKHBGN.text = pSVar4;
        }
        index = 0;
        while (true)
        {
            iVar2 = this_00.Count;
            if ((iVar2) <= (index))
            {
                return;
            }
            GStack_90 = this_00[index];
            if ((GStack_90.mGrade_score_season) <= (OHHLEPDKMCN))
            {
                break;
            }
            index = (index) + (1);
        }
        bVar1 = AFGHGGHIJIN != null;
        if (bVar1)
        {
            GStack_90 = this_00[index];
            UIUtilityClass.SetSprite(GStack_90.mGrade_rsc, AFGHGGHIJIN);
        }
        bVar1 = EPJCBLKHBGN != null;
        if (!(bVar1))
        {
            return;
        }
        pTVar3 = TableManager.Instance;
        GStack_90 = this_00[index];
        pSVar4 = pTVar3.GetDescription(GStack_90.mGrade_desc);
        if ((EPJCBLKHBGN) != (null))
        {
            EPJCBLKHBGN.text = pSVar4;
            return;
        }
    }

    public static string TrimSearchCostumeText(string CNHKICJNAIF, bool GCDMIILKJDJ)
    {
        string pSVar1;
        string oldValue;

        pSVar1 = CNHKICJNAIF.Trim();
        oldValue = Environment.NewLine;
        pSVar1 = pSVar1.Replace(oldValue, string.Empty);
        pSVar1 = pSVar1.Replace("\n", string.Empty);
        if (!(GCDMIILKJDJ))
        {
            return pSVar1;
        }
        pSVar1 = pSVar1.ToLower();
        return pSVar1;
    }

    public static void LockScreen()
    {
        bool bVar1;
        UIManager pUVar2;
        BaseSubUI x;

        pUVar2 = UIManager.Instance;
        x = pUVar2.GetSubUI(UIManager.eSUB_UI.UI_Indicator);
        bVar1 = x == null;
        if (bVar1)
        {
            pUVar2 = UIManager.Instance;
            pUVar2.CreateSubUI(UIManager.eSUB_UI.UI_Indicator);
            return;
        }
        return;
    }

    public static void ShowMaterialPopupItem(MaterialPopupItem FPFPKMALOOM, int CLIIBHNPNHP, bool ADOCAEBNLCN)
    {
        TableManager pTVar1;
        string pSVar2;
        UserInfo this_01;
        ItemObj GVar3;
        UIAtlas LNENGBAHBKI;
        UISprite this_00;
        UILabel pUVar4;
        CommonRscStr GStack_c8;
        int iStack_a4;
        ItemTableStr GStack_a0;

        pTVar1 = TableManager.Instance;
        GStack_a0 = pTVar1.GetItemInfo(CLIIBHNPNHP);
        pUVar4 = FPFPKMALOOM.mLbMaterialText;
        pTVar1 = TableManager.Instance;
        pSVar2 = pTVar1.GetDescription("refinery_0018");
        pUVar4.text = pSVar2;
        pUVar4 = FPFPKMALOOM.mLbMaterialCount;
        this_01 = UserInfo.Instance;
        GVar3 = this_01.GetItemObj(CLIIBHNPNHP);
        iStack_a4 = GVar3.mCount;
        pSVar2 = UtilityClass.StrFormat("x{0}", iStack_a4);
        pUVar4.text = pSVar2;
        FPFPKMALOOM.mLbName.text = GStack_a0.mNameStr;
        pTVar1 = TableManager.Instance;
        GStack_c8 = pTVar1.GetCommonRscInfo(GStack_a0.mCommonRscTableId);
        if (ADOCAEBNLCN)
        {
            this_00 = FPFPKMALOOM.mSpIcon;
            LNENGBAHBKI = UIUtilityClass.LoadAtlas(GStack_c8.mRsc1);
            this_00.atlas = LNENGBAHBKI;
        }
        FPFPKMALOOM.mSpIcon.spriteName = GStack_c8.mRsc1_Sprite;
        return;
    }

    public static List<CharacterObj> GetSelectKeepChar(List<int> EDHGAHBIAKO)
    {
        bool bVar1;
        int iVar2;
        List<CharacterObj>  this_00;
        UserInfo pUVar3;
        int index;
        CharacterObj GStack_1e0;
        CharacterObj GStack_120;

        this_00 = new();
        index = 0;
        do
        {
            iVar2 = EDHGAHBIAKO.Count;
            if ((iVar2) <= (index))
            {
                return this_00;
            }
            pUVar3 = UserInfo.Instance;
            iVar2 = EDHGAHBIAKO[index];
            bVar1 = pUVar3.HasChar(iVar2);
            if (bVar1)
            {
                pUVar3 = UserInfo.Instance;
                iVar2 = EDHGAHBIAKO[index];
                GStack_1e0 = pUVar3.GetCharObj(iVar2);
                GStack_120 = GStack_1e0;
                this_00.Add(GStack_120);
            }
            index = (index) + (1);
        } while (true);
    }

    public static bool IsOverlap(CharacterObj PFNNHDEAADG, List<CharacterObj> PLMKCJHJENF)
    {
        int iVar1;
        TableManager pTVar6;
        int index;
        int iVar7;
        CharacterTableStr GStack_298;

        var uVar4 = PFNNHDEAADG.Equals(new CharacterObj());
        if (!uVar4)
        {
            var this_00 = GameInfo.Instance;
            var auStack_1e0 = this_00.CurrentChapter;
            if ((auStack_1e0.mAdmission_char) != (0))
            {
                pTVar6 = TableManager.Instance;
                var auStack_1e0_00 = pTVar6.GetCharacterTable(PFNNHDEAADG.mID);
                index = 0;
                iVar7 = 0;
                while (true)
                {
                    iVar1 = PLMKCJHJENF.Count;
                    if ((iVar1) <= (index))
                    {
                        break;
                    }
                    var auStack_1e0_01 = PLMKCJHJENF[index];
                    var auStack_120 = auStack_1e0_01;
                    uVar4 = Inlined.FUN_024e61bc(auStack_120.mUID, PFNNHDEAADG.mUID);
                    if (!uVar4)
                    {
                        pTVar6 = TableManager.Instance;
                        auStack_1e0_01 = PLMKCJHJENF[index];
                        GStack_298 = pTVar6.GetCharacterTable(auStack_1e0_01.mID);
                        if ((auStack_1e0_00.mCharacterGroupUID) == (GStack_298.mCharacterGroupUID))
                        {
                            iVar7 = (iVar7) + (1);
                        }
                    }
                    index = (index) + (1);
                }
                return (auStack_1e0.mAdmission_char) <= (iVar7);
            }
        }
        return false;
    }

    public static bool IsOverlapDirection(CharacterObj PFNNHDEAADG, List<CharacterObj> PLMKCJHJENF)
    {
        int iVar1;
        TableManager pTVar6;
        int index;

        var uVar4 = PFNNHDEAADG.Equals(new CharacterObj());
        if (!uVar4)
        {
            var this_00 = GameInfo.Instance;
            var auStack_218 = this_00.CurrentStage;
            if ((auStack_218.mRangeCharacterRestriction) != (0))
            {
                pTVar6 = TableManager.Instance;
                var auStack_218_00 = pTVar6.GetCharacterTable(PFNNHDEAADG.mID);
                index = 0;
                var iVar7 = 0;
                while (true)
                {
                    iVar1 = PLMKCJHJENF.Count;
                    if ((iVar1) <= (index))
                    {
                        break;
                    }
                    var auStack_218_01 = PLMKCJHJENF[index];
                    var auStack_120 = auStack_218_01;
                    var GStack_2d8 = PFNNHDEAADG;
                    uVar4 = auStack_120.Equals(GStack_2d8);
                    if (!uVar4)
                    {
                        pTVar6 = TableManager.Instance;
                        auStack_218_01 = PLMKCJHJENF[index];
                        var GStack_2d8_00 = pTVar6.GetCharacterTable(auStack_218_01.mID);
                        if (((auStack_218_00.mAttackRangeTableID) == (GStack_2d8_00.mAttackRangeTableID)))
                        {
                            iVar7 = iVar7 + 1;
                            if (auStack_218.mRangeCharacterRestriction <= iVar7)
                            {
                                return true;
                            }
                        }
                    }
                    index = (index) + (1);
                }
            }
        }
        return false;
    }

    public static bool IsValidPvpSeriesBattle()
    {
        bool bVar1;
        PvPManager this_00;

        bVar1 = UIUtilityClass.IsEnoughTicket();
        if (bVar1)
        {
            this_00 = PvPManager.Instance;
            bVar1 = this_00.IsSeason();
            return bVar1;
        }
        return false;
    }

    public static List<RewardItemObj> GetRewardItemObjList(int MJAPFAOHEPC)
    {
        int iVar8;
        List<RewardItemObj> this_03;
        TableManager this_00;
        List<RewardTableStr> this_01;
        List<RewardItemObj.Item> this_02;
        int[] pIVar9 = null;
        int uStack_3cc = 0;
        int uVar11;
        int uVar12 = 0;
        int index;
        int uVar13 = 0;
        RewardItemObj item;

        this_03 = new();
        this_00 = TableManager.Instance;
        this_01 = this_00.GetRewardTable(MJAPFAOHEPC);
        index = 0;
        do
        {
            iVar8 = this_01.Count;
            if ((iVar8) <= (index))
            {
                return this_03;
            }
            var auStack_198 = this_01[index];
            item.mItemType = auStack_198.mType;
            this_02 = new();
            if (item.mItemType == EGAME_GOODS_TYPE.COSTUME)
            {
                auStack_198 = this_01[index];
                uVar12 = auStack_198.mRewardID;
            }
            else
            {
                if (item.mItemType == EGAME_GOODS_TYPE.EQUIPMENT)
                {
                    auStack_198 = this_01[index];
                    uVar13 = auStack_198.mRewardID;
                }
                else
                {
                    if ((item.mItemType) == EGAME_GOODS_TYPE.CHAR)
                    {
                        auStack_198 = this_01[index];
                        uStack_3cc = auStack_198.mRewardID;
                        pIVar9 = new int[7];
                        uVar11 = 0;
                        int lVar14 = 0;
                        while (true)
                        {
                            if ((pIVar9.Length) <= (uVar11))
                            {
                                break;
                            }
                            lVar14 = uVar11;
                            uVar11 = (uVar11) + (1);
                            pIVar9[lVar14] = 1;
                        }
                        goto LAB_019d1f90;
                    }
                    auStack_198 = this_01[index];
                    uVar11 = auStack_198.mRewardID;
                    var aGStack_350 = this_01[index];
                    iVar8 = aGStack_350.mReward_value;
                }
            }
        LAB_019d1f90:
            var auStack_198_00 = new RewardItemObj.Item()
            {
                mCharObj = new()
                {
                    mID = uStack_3cc,
                    mLevel = 1,
                    mSkillLevels = pIVar9
                },
                mCostumeObj = new()
                {
                    mTableID = uVar12
                },
                mEquipObj = new()
                {
                    mID = uVar13
                },
                mItemObj = new()
                {
                    mId = (int)auStack_198.mType,
                    mCount = iVar8
                }
            };
            this_02.Add(auStack_198_00);
            item.mReward_item_obj_list = this_02;
            this_03.Add(item);
            index = (index) + (1);
        } while (true);
    }
}
