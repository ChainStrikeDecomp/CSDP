using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace Patch
{
    [Serializable]
    public class Form
    {
        public string mName;
        public string mVersion;
        public string mHash;
        public long mSize;
        public bool mIsCompressed;
        public string mHash128;

        public Form() { }

        public Form(FileInfo PHCIOFDAIAM, string MIGCMAOJOLF, string ODFIHABPHEM)
        {
            bool bVar1;
            long iVar2;
            string pSVar3;
            bool uVar4;
            FileStream this_00;
            MD5 this_01;
            byte[] pBVar5;
            StringBuilder this_02;
            uint uVar11;

            iVar2 = PHCIOFDAIAM.Length;
            this.mSize = iVar2;
            pSVar3 = PHCIOFDAIAM.Name;
            this.mName = pSVar3;
            this.mVersion = MIGCMAOJOLF;
            this.mHash128 = ODFIHABPHEM;
            pSVar3 = PHCIOFDAIAM.Extension;
            pSVar3 = pSVar3.ToLower();
            bVar1 = pSVar3.Equals(".zip");
            this.mIsCompressed = bVar1;
            uVar4 = PHCIOFDAIAM.Exists;
            if (uVar4)
            {
                pSVar3 = PHCIOFDAIAM.FullName;
                this_00 = new(pSVar3, FileMode.Open, FileAccess.Read);
                if ((this_00) != (null))
                {
                    this_01 = MD5.Create();
                    pBVar5 = this_01.ComputeHash(this_00);
                    this_02 = new();
                    uVar11 = 0;
                    while (true)
                    {
                        if ((pBVar5.Length) <= (uVar11))
                        {
                            break;
                        }
                        pSVar3 = pBVar5[uVar11].ToString("X2");
                        this_02.Append(pSVar3);
                        uVar11 = (uVar11) + (1);
                    }
                    pSVar3 = this_02.ToString();
                    this.mHash = pSVar3;
                    if ((this_00) != (null))
                    {
                        this_00.Dispose();
                    }
                }
            }
            return;
        }

        public string GetCDNPath()
        {
            return string.Format("{0}/{1}/{2}", Patch.Path.CDN_VERSION_INDEX_PATH, mVersion, mName);
        }

        public bool Equals(Form PHCIOFDAIAM)
        {
            bool bVar1;
            int iVar2;

            if ((PHCIOFDAIAM) != (null))
            {
                iVar2 = this.mHash.CompareTo(PHCIOFDAIAM.mHash);
                if ((iVar2) == (0))
                {
                    return true;
                }
                bVar1 = string.IsNullOrEmpty(this.mHash128);
                if (!(bVar1))
                {
                    iVar2 = this.mHash128.CompareTo(PHCIOFDAIAM.mHash128);
                    if ((iVar2) == (0))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

    }
}

