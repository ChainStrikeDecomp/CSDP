using UnityEngine;

namespace Patch
{
    public static class Path
    {
        public static readonly string DOWNLOAD_ARCHIVE_FOLDER_NAME;
        public static readonly string BUILD_TARGET_ARCHIVE_FOLDER_NAME;
        public static readonly string VERSION_INDEX_FILE_EXTENSION;
        public static readonly string DATA_INFO_FILE_NAME;
        public static readonly string DATA_INFO_FILE_NAME_LOCAL;

        public static string DOWNLOAD_ARCHIVE_FULL_PATH
        {
            get
            {
                return System.IO.Path.Combine(Application.persistentDataPath, DOWNLOAD_ARCHIVE_FOLDER_NAME);
            }
        }

        static Path()
        {
            DOWNLOAD_ARCHIVE_FOLDER_NAME = "AssetBundles";
            BUILD_TARGET_ARCHIVE_FOLDER_NAME = "AssetBundleOutput";
            VERSION_INDEX_FILE_EXTENSION = ".idx";
            DATA_INFO_FILE_NAME = "patch_datas.inf";
            DATA_INFO_FILE_NAME_LOCAL = "local.inf";
            return;
        }
    }
}