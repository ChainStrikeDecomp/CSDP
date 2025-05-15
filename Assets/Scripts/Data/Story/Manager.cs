using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace Story
{
    public class Manager
    {
        public static readonly string CHAR_TEXTURE_HEAD_PATH_FORMAT;
        private static Dictionary<int, Dictionary<Story.Enum.MainType, List<GameDefine.StoryTableStr>>> FLLIHNPKMPI;
        private static List<GameDefine.StoryRscTableStr> PEJICLLFFHL;
        private static Action BDCDACHIIOE;
        private static bool _HGKOLFNOMHD_k__BackingField;

        public static bool IsPlay { get => _HGKOLFNOMHD_k__BackingField; set => _HGKOLFNOMHD_k__BackingField = value; }

        static Manager()
        {
            CHAR_TEXTURE_HEAD_PATH_FORMAT = "Direction/Texture/";
            FLLIHNPKMPI = new();
            PEJICLLFFHL = new();
            BDCDACHIIOE = null;
        }
    }
}