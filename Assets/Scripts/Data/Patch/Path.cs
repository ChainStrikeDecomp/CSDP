using System;
using UnityEngine;
using static NetworkManager;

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

        public static string CDN_VERSION_INDEX_PATH
        {
            get
            {
                GameInfo this_00 = GameInfo.Instance;
                string arg0 = this_00.CDN_BASE_URL;
                NetworkManager.ServerType MINPAJKLNIK = EditorGameOption.ServerType;
                string pSVar1 = GetTargetRootNameForCDN(MINPAJKLNIK);
                RuntimePlatform FPLGEJNOGJI = Application.platform;
                string arg2 = GetPlatformFolderForAssetBundles(FPLGEJNOGJI);
                return string.Format("{0}/{1}/{2}", arg0, pSVar1, arg2);
            }
        }

        public static string GetPlatformFolderForAssetBundles(RuntimePlatform FPLGEJNOGJI)
        {
            GameDefine.EditorRuntimePlatform GVar1;
            string ppSVar2;
            if ((FPLGEJNOGJI) == (RuntimePlatform.IPhonePlayer))
            {
                ppSVar2 = "iOS";
            }
            else if (FPLGEJNOGJI == RuntimePlatform.Android)
            {
                ppSVar2 = "Android";
            }
            else
            {
                GVar1 = EditorGameOption.CDNPlatformForEditor;
                ppSVar2 = "iOS";
                if ((GVar1) != (GameDefine.EditorRuntimePlatform.IOS_ENT))
                {
                    GVar1 = EditorGameOption.CDNPlatformForEditor;
                    if ((GVar1) != (GameDefine.EditorRuntimePlatform.IOS_UNIVERSAL))
                    {
                        ppSVar2 = "Android";
                    }
                }
            }
            return ppSVar2;
        }

        public static string GetTargetRootNameForCDN(ServerType MINPAJKLNIK)
        {
            object arg1;
            string message;
            string ppSVar1;
            ServerType NStack_24;
            switch (MINPAJKLNIK)
            {
                case NetworkManager.ServerType.DEV:
                    ppSVar1 = "ProjectS_Dev";
                    break;
                case NetworkManager.ServerType.QA:
                case NetworkManager.ServerType.QA2:
                    ppSVar1 = "ProjectS_QA";
                    break;
                case NetworkManager.ServerType.STAGING:
                case NetworkManager.ServerType.SERVICE:
                    ppSVar1 = "ProjectS_Service";
                    break;
                default:
                    NStack_24 = MINPAJKLNIK;
                    arg1 = NStack_24;
                    message = string.Concat("failed convert ServerType-type to string! ServerType is ", arg1);
                    LogClass.DebugLogWarning(message, null);
                    ppSVar1 = String.Empty;
                    break;
            }
            return ppSVar1;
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