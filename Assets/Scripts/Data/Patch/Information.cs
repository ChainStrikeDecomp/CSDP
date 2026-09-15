using MiniJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

namespace Patch
{
    [Serializable]
    public class Information
    {
        public List<Form> files;

        public Form this[int index]
        {
            get { return files[index]; }
        }

        public int Count
        {
            get { return files.Count; }
        }

        public bool HasPatchFiles
        {
            get => files.Count > 0;
        }

        public long TotalBytes
        {
            get
            {
                var index = 0;
                long lVar3 = 0;
                while (true)
                {
                    var iVar1 = files.Count;
                    if (iVar1 <= index)
                    {
                        return lVar3;
                    }

                    lVar3 += files[index].mSize;
                    index += 1;
                }
            }
        }

        public Information()
        {
            files = new();
            files.Clear();
        }

        public void AddForm(Form NJMKJFAGHOM)
        {
            this.files.Add(NJMKJFAGHOM);
            return;
        }

        public static Information DeserializeFromFile(string BDNEBCDDBPH)
        {
#if CSDP_BUNDLES_AS_TEXT
            Information pIVar2 = new();

            var information = Json.Deserialize(File.ReadAllText(BDNEBCDDBPH)) as Dictionary<string, object>;
            if (information != null && information.ContainsKey("files"))
            {
                var allFiles = information["files"] as List<object>;
                foreach (var fileObj in allFiles)
                {
                    var file = fileObj as Dictionary<string, object>;
                    var form = new Form()
                    {
                        mName = file["mName"] as string,
                        mVersion = file["mVersion"] as string,
                        mHash = file["mHash"] as string,
                        mSize = Convert.ToInt64(file["mSize"]),
                        mIsCompressed = false,
                        mHash128 = file["mHash128"] as string
                    };
                    pIVar2.AddForm(form);
                }
            }

            return pIVar2;
#else
            FileStream this_fs;
            BinaryFormatter this_00;
            Information pIVar2;

            this_fs = new(BDNEBCDDBPH, FileMode.Open);
            if ((this_fs) == (null))
            {
                return null;
            }
            this_00 = new();
            pIVar2 = this_00.Deserialize(this_fs) as Information;
            this_fs.Dispose();
            return pIVar2;
#endif
        }

        public Form GetForm(string IBNNNEKJJJF)
        {
            int iVar1;
            Form pDVar2;
            Form pFVar3;
            int index;

            index = 0;
            while (true)
            {
                iVar1 = this.files.Count;
                if ((iVar1) <= (index))
                {
                    return null;
                }
                pDVar2 = this.files[index];
                if ((pDVar2) == (null))
                {
                    break;
                }
                iVar1 = pDVar2.mName.CompareTo(IBNNNEKJJJF);
                if ((iVar1) == (0))
                {
                    if ((this.files) != (null))
                    {
                        pFVar3 = this.files[index];
                        return pFVar3;
                    }
                }
                index = (index) + (1);
            }
            return null;
        }

        public void SerializeToFile(string BDNEBCDDBPH)
        {
            FileStream this_00;
            BinaryFormatter this_01;

            this_00 = new(BDNEBCDDBPH, FileMode.Create);
            this_01 = new();
            this_01.Serialize(this_00, this);
            if ((this_00) != (null))
            {
                this_00.Dispose();
            }
            return;
        }

        public void AddFileInfo(FileInfo ENFEJOHFFOH, string MIGCMAOJOLF, string ODFIHABPHEM)
        {
            Form this_00;
            List<Form> this_01;

            this_01 = this.files;
            this_00 = new(ENFEJOHFFOH, MIGCMAOJOLF, ODFIHABPHEM);
            this_01.Add(this_00);
            return;
        }

        public void Remove(string IBNNNEKJJJF)
        {
            int iVar1;
            Form pDVar2;
            int index;
            index = 0;
            while (true)
            {
                iVar1 = this.files.Count;
                if ((iVar1) <= (index))
                {
                    return;
                }
                pDVar2 = this.files[index];
                if ((pDVar2) == (null))
                {
                    break;
                }
                iVar1 = pDVar2.mName.CompareTo(IBNNNEKJJJF);
                if ((iVar1) == (0))
                {
                    this.files.RemoveAt(index);
                    return;
                }
                index = (index) + (1);
            }
        }

    }
}