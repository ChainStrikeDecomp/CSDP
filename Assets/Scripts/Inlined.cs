
using static GameDefine;

/** Use this for anything which was fully inlined (i.e. converted to a FUN_ call) */
public static class Inlined
{
    public static int UserInfoObj_GetLanguageCode(UserInfoObj param_1)
    {
        bool bVar1;
        GameInfo pPVar2;
        string pSVar3;
        int GVar5;
        string this_00;
        ELANGUAGE_TYPE local_34;

        local_34 = GameDefine.ELANGUAGE_TYPE.English;
        pPVar2 = GameInfo.Instance;
        this_00 = pPVar2.AHENHAPBAPI;
        local_34 = GameDefine.ELANGUAGE_TYPE.Korean;
        pSVar3 = local_34.ToString();
        bVar1 = this_00.Equals(pSVar3);
        if (bVar1)
        {
            GVar5 = 1;
        }
        else
        {
            local_34 = GameDefine.ELANGUAGE_TYPE.Japanese;
            pSVar3 = local_34.ToString();
            bVar1 = this_00.Equals(pSVar3);
            if (bVar1)
            {
                GVar5 = 2;
            }
            else
            {
                local_34 = GameDefine.ELANGUAGE_TYPE.Thai;
                pSVar3 = local_34.ToString();
                bVar1 = this_00.Equals(pSVar3);
                GVar5 = 3;
                if (!(bVar1))
                {
                    local_34 = GameDefine.ELANGUAGE_TYPE.ChineseSimplified;
                    pSVar3 = local_34.ToString();
                    bVar1 = this_00.Equals(pSVar3);
                    GVar5 = 4;
                    if (!(bVar1))
                    {
                        local_34 = GameDefine.ELANGUAGE_TYPE.ChineseTraditional;
                        pSVar3 = local_34.ToString();
                        bVar1 = this_00.Equals(pSVar3);
                        if (bVar1)
                        {
                            GVar5 = 5;
                        }
                        else
                        {
                            local_34 = GameDefine.ELANGUAGE_TYPE.German;
                            pSVar3 = local_34.ToString();
                            bVar1 = this_00.Equals(pSVar3);
                            if (bVar1)
                            {
                                GVar5 = 7;
                            }
                            else
                            {
                                local_34 = GameDefine.ELANGUAGE_TYPE.Spanish;
                                pSVar3 = local_34.ToString();
                                bVar1 = this_00.Equals(pSVar3);
                                if (bVar1)
                                {
                                    GVar5 = 8;
                                }
                                else
                                {
                                    local_34 = GameDefine.ELANGUAGE_TYPE.French;
                                    pSVar3 = local_34.ToString();
                                    bVar1 = this_00.Equals(pSVar3);
                                    GVar5 = 9;
                                    if (!(bVar1))
                                    {
                                        local_34 = GameDefine.ELANGUAGE_TYPE.Portuguese;
                                        pSVar3 = local_34.ToString();
                                        bVar1 = this_00.Equals(pSVar3);
                                        if (bVar1)
                                        {
                                            GVar5 = 10;
                                        }
                                        else
                                        {
                                            local_34 = GameDefine.ELANGUAGE_TYPE.Russian;
                                            pSVar3 = local_34.ToString();
                                            bVar1 = this_00.Equals(pSVar3);
                                            GVar5 = 11;
                                            if (!(bVar1))
                                            {
                                                GVar5 = 6;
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
        return GVar5;
    }

}