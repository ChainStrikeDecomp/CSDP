using System;
using System.Collections.Generic;
using UnityEngine;

public class XArgParser
{
    public Dictionary<string, string> dict;

    public XArgParser()
    {
        dict = new();
    }

    public void DoParse(string BGJPPJGAGKJ)
    {
        bool bVar1;
        char[] pCVar2;
        string[] pSVar4;
        string[] pSVar5;
        string pSVar6;
        string value;
        Dictionary<string, string> this_00;
        int uStack_64;

        uStack_64 = 0;
        this.Clear();
        bVar1 = string.IsNullOrEmpty(BGJPPJGAGKJ);
        if (!(bVar1))
        {
            pCVar2 = new char[1];
            pCVar2[0] = ';';
            pSVar4 = BGJPPJGAGKJ.Split(pCVar2, StringSplitOptions.RemoveEmptyEntries);
            uStack_64 = 0;
            while (true)
            {
                if ((pSVar4.Length) <= (uStack_64))
                {
                    break;
                }
                pSVar6 = pSVar4[uStack_64];
                pCVar2 = new char[1];
                pCVar2[0] = '=';
                pSVar5 = pSVar6.Split(pCVar2, StringSplitOptions.RemoveEmptyEntries);
                if ((pSVar5.Length) == (1))
                {
                    this_00 = this.dict;
                    pSVar6 = Inlined.FUN_024e61d4(uStack_64);
                    value = pSVar5[0];
                    this_00.Add(pSVar6, value);
                }
                else
                {
                    if ((pSVar5.Length) == (2))
                    {
                        this_00 = this.dict;
                        pSVar6 = pSVar5[0];
                        value = pSVar5[1];
                        this_00.Add(pSVar6, value);
                    }
                    else
                    {
                        pSVar6 = string.Concat("XArgParser is Error!!!	", BGJPPJGAGKJ);
                        Debug.Log(pSVar6);
                    }
                }
                uStack_64 = (uStack_64) + (1);
            }
        }
        return;
    }

    public bool ContainsKey(string LHMIFGOPIPP)
    {
        bool bVar1;
        bVar1 = this.dict.ContainsKey(LHMIFGOPIPP);
        return bVar1;
    }

    public string GetString(string LHMIFGOPIPP, string JPDKHJEEECE)
    {
        bool bVar1;
        bVar1 = this.dict.ContainsKey(LHMIFGOPIPP);
        if (bVar1)
        {
            JPDKHJEEECE = this.dict[LHMIFGOPIPP];
        }
        return JPDKHJEEECE;
    }

    public void Clear()
    {
        this.dict.Clear();
        return;
    }

}