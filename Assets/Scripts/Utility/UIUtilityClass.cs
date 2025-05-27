using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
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
}
