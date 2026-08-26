using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using static GameDefine;
using static MediaPlayerCtrl;
using static Story.Enum;

namespace Story
{
    public static class Manager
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

        public static void AddStory(StoryTableStr FPFPKMALOOM)
        {
            int key;
            bool bVar1;
            List<StoryTableStr> pLVar3;
            Dictionary<int, Dictionary<MainType, List<StoryTableStr>>> pDVar4;
            Dictionary<MainType, List<StoryTableStr>> pDVar2;
            StoryTableStr GStack_90;

            pDVar4 = Manager.FLLIHNPKMPI;
            bVar1 = pDVar4.ContainsKey(FPFPKMALOOM.mID);
            if (!(bVar1))
            {
                key = FPFPKMALOOM.mID;
                pDVar4 = Manager.FLLIHNPKMPI;
                pDVar2 = new();
                pDVar4[key] = pDVar2;
            }
            pDVar4 = Manager.FLLIHNPKMPI;
            pDVar2 = pDVar4[FPFPKMALOOM.mID];
            bVar1 = pDVar2.ContainsKey(FPFPKMALOOM.mMainType);
            if (!(bVar1))
            {
                pDVar4 = Manager.FLLIHNPKMPI;
                pDVar2 = pDVar4[FPFPKMALOOM.mID];
                var key_00 = FPFPKMALOOM.mMainType;
                pLVar3 = new();
                pDVar2[key_00] = pLVar3;
            }
            pDVar4 = Manager.FLLIHNPKMPI;
            pDVar2 = pDVar4[FPFPKMALOOM.mID];
            pLVar3 = pDVar2[FPFPKMALOOM.mMainType];
            var auStack_e0 = FPFPKMALOOM;
            GStack_90 = auStack_e0;
            pLVar3.Add(GStack_90);
            return;
        }

        public static void AddStoryRsc(StoryRscTableStr FPFPKMALOOM)
        {
            List<StoryRscTableStr> this_00;
            StoryRscTableStr GStack_40;

            GStack_40.mAwakenCharRscID = FPFPKMALOOM.mAwakenCharRscID;
            GStack_40.mNormalCharRscID = FPFPKMALOOM.mNormalCharRscID;
            this_00 = Manager.PEJICLLFFHL;
            GStack_40.mAwakenIDs = FPFPKMALOOM.mAwakenIDs;
            GStack_40.textID = FPFPKMALOOM.textID;
            this_00.Add(GStack_40);
            return;
        }

        public static void ClearRsc()
        {
            List<StoryRscTableStr> this_00;
            this_00 = Manager.PEJICLLFFHL;
            this_00.Clear();
            return;
        }

        public static void Release()
        {
            foreach(var kp in FLLIHNPKMPI) 
            {
                foreach(var kp2 in kp.Value)
                {
                    kp2.Value.Clear();
                }
                kp.Value.Clear();
            }
            FLLIHNPKMPI.Clear();
        }

        public static void Preload(int ONFEJCNFMCD)
        {
            StoryTableStr.Narrator[] pSVar1;
            bool bVar2;
            bool bVar3;
            int iVar4;
            Dictionary<MainType, List<StoryTableStr>> this_01;
            List<StoryTableStr> this_00;
            TableManager pTVar6;
            UPResourceManager pUVar7;
            char[] separator;
            string[] pSVar8;
            string pSVar10;
            Dictionary<int, Dictionary<MainType, List<StoryTableStr>>> pDVar12;
            string pSVar13;
            int index;
            string piVar14;
            string pSVar15;
            int uVar16;
            CharRscTableStr GStack_f0;
            EmotionType iStack_64;

            iStack_64 = EmotionType.None;
            pDVar12 = Manager.FLLIHNPKMPI;
            bVar2 = pDVar12.ContainsKey(ONFEJCNFMCD);
            if (bVar2)
            {
                pDVar12 = Manager.FLLIHNPKMPI;
                this_01 = pDVar12[ONFEJCNFMCD];
                this_00 = this_01[MainType.Dialogue];
                index = 0;
                while (true)
                {
                    iVar4 = this_00.Count;
                    if ((iVar4) <= (index))
                    {
                        break;
                    }
                    var GStack_f0_st = this_00[index];
                    pSVar1 = GStack_f0_st.mNarrators;
                    uVar16 = 0;
                    do
                    {
                        piVar14 = pSVar1[uVar16].mRscName;
                        pSVar13 = piVar14;
                        bVar3 = Manager.IsAwaken(pSVar13);
                        bVar2 = pSVar1.Length <= (uVar16);
                        var method_00 = string.Empty;
                        if (bVar3)
                        {
                            pSVar13 = piVar14;
                            var GStack_f0_srs = Manager.GetRsc(pSVar13);
                            method_00 = GStack_f0_srs.mAwakenCharRscID;
                        }
                        else
                        {
                            pSVar13 = piVar14;
                            var GStack_f0_srs = Manager.GetRsc(pSVar13);
                            method_00 = GStack_f0_srs.mNormalCharRscID;
                        }
                        pTVar6 = TableManager.Instance;
                        iVar4 = pTVar6.GetCharacterResourceTabelID(method_00);
                        if ((iVar4) != (0))
                        {
                            pTVar6 = TableManager.Instance;
                            GStack_f0 = pTVar6.GetCharResourceTable(iVar4);
                            pSVar13 = GStack_f0.mPortraitDirection;
                            pUVar7 = UPResourceManager.Instance;
                            pUVar7.PreloadResource(pSVar13);
                            separator = new char[1];
                            separator[0] = '/';
                            pSVar8 = pSVar13.Split(separator);
                            pSVar13 = pSVar8[pSVar8.Length - 1];
                            iStack_64 = EmotionType.Normal;
                            do
                            {
                                pUVar7 = UPResourceManager.Instance;
                                pSVar15 = Manager.CHAR_TEXTURE_HEAD_PATH_FORMAT;
                                pSVar10 = iStack_64.ToString();
                                pSVar10 = pSVar10.ToLower();
                                pSVar15 = UtilityClass.StrFormat("{0}{1}_{2}", pSVar15, pSVar13, pSVar10);
                                pUVar7.PreloadResource(pSVar15);
                                pUVar7 = UPResourceManager.Instance;
                                pSVar15 = Manager.CHAR_TEXTURE_HEAD_PATH_FORMAT;
                                pSVar10 = iStack_64.ToString();
                                pSVar10 = pSVar10.ToLower();
                                method_00 = UtilityClass.StrFormat("{0}{1}_{2}_a", pSVar15, pSVar13, pSVar10);
                                pUVar7.PreloadResource(method_00);
                                iStack_64 = (iStack_64) + (1);
                            } while ((iStack_64) < EmotionType.Max);
                        }
                        uVar16 = (uVar16) + (1);
                    } while ((uVar16) != (3));
                    index = (index) + (1);
                }
            }
            return;
        }

        public static StoryRscTableStr GetRsc(string HCPBCOOIEFM)
        {
            List<StoryRscTableStr> this_01;

            this_01 = Manager.PEJICLLFFHL;
            // HCPBCOOIEFM
            return this_01.Find((IHDIMAPMCNH) =>
            {
                return IHDIMAPMCNH.textID.CompareTo(HCPBCOOIEFM) == 0;
            });
        }

        public static bool IsAwaken(string IBNNNEKJJJF)
        {
            bool bVar1;
            bool uVar2;
            UserInfo this_00;
            List<int> this_01;
            int iVar3;
            StoryRscTableStr GStack_80;

            GStack_80 = Manager.GetRsc(IBNNNEKJJJF);
            uVar2 = false;
            if (GStack_80.mAwakenIDs != null)
            {
                uVar2 = GStack_80.mAwakenIDs[0] != 0;
            }
            if (uVar2)
            {
                this_00 = UserInfo.Instance;
                this_01 = this_00.GetCollectionIdList();
                if ((this_01) == (null))
                {
                    return false;
                }
                if (GStack_80.mAwakenIDs != (null))
                {
                    iVar3 = 0;
                    while (true)
                    {
                        var pIVar5 = GStack_80.mAwakenIDs;
                        if (pIVar5.Length <= (iVar3))
                        {
                            return false;
                        }
                        // GStack_80, iVar3
                        bVar1 = this_01.Exists((IHDIMAPMCNH) =>
                        {
                            return IHDIMAPMCNH == GStack_80.mAwakenIDs[iVar3];
                        });
                        if (bVar1)
                        {
                            break;
                        }
                        iVar3 = iVar3 + (1);
                    }
                    return true;
                }
            }
            return false;
        }

        public static void Check(MainType OMFLOJFMKNO, Action CLMJEMIFADL)
        {
            string AIAGJMGMGMO;
            int key;
            MainType iVar5;
            bool bVar6;
            int iVar7;
            EDevicePerformanceType GVar8;
            string pSVar10;
            GameInfo pGVar12;
            List<StoryTableStr> pLVar14;
            BattleCamera this_05;
            UPResourceManager this_00;
            UIManager pUVar16;
            UI_Video this_01;
            UI_Story this_02;
            ChatManager this_03;
            Dictionary<int, Dictionary<MainType, List<StoryTableStr>>> pDVar21;
            Vector2 VVar22;
            StageStr local_170;
            Dictionary<MainType, List<StoryTableStr>> pDVar13;
            MainType local_74;
            StoryTableStr local_170_story;

            local_74 = OMFLOJFMKNO;
            pSVar10 = OMFLOJFMKNO.ToString();
            pSVar10 = string.Concat("Check StoryEvent : ", pSVar10);
            LogClass.DebugLog(pSVar10, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
            Manager.BDCDACHIIOE = CLMJEMIFADL;
            pGVar12 = GameInfo.Instance;
            local_170 = pGVar12.CurrentStage;
            key = local_170.mID;
            pDVar21 = Manager.FLLIHNPKMPI;
            bVar6 = pDVar21.ContainsKey(local_170.mID);
            if (bVar6)
            {
                pDVar21 = Manager.FLLIHNPKMPI;
                pDVar13 = pDVar21[key];
                bVar6 = pDVar13.ContainsKey(local_74);
                if (!(bVar6))
                {
                    Manager.Close();
                    return;
                }
                pDVar21 = Manager.FLLIHNPKMPI;
                pDVar13 = pDVar21[key];
                pLVar14 = pDVar13[local_74];
                local_170_story = pLVar14[0];
                iVar5 = local_170_story.mMainType;
                bVar6 = string.IsNullOrEmpty(local_170_story.mValues[1]);
                if (bVar6)
                {
                    pGVar12 = GameInfo.Instance;
                    bVar6 = pGVar12.IsRepeatStory;
                    if (!bVar6)
                    {
                        pGVar12 = GameInfo.Instance;
                        bVar6 = pGVar12.IsClearedStage(key, false);
                        if (bVar6)
                        {
                            Manager.Close();
                            return;
                        }
                    }
                }
                else
                {
                    pSVar10 = local_170_story.mValues[1];
                    iVar7 = Convert.ToInt32(pSVar10);
                    if ((iVar7) == (0))
                    {
                        pGVar12 = GameInfo.Instance;
                        bVar6 = pGVar12.IsRepeatStory;
                        if (!bVar6)
                        {
                            pGVar12 = GameInfo.Instance;
                            bVar6 = pGVar12.IsClearedStage(key, false);
                            if (bVar6)
                            {
                                Manager.Close();
                                return;
                            }
                        }
                    }
                }

                if ((iVar5) == MainType.GameLeave_Movie)
                {
                    Manager.IsPlay = true;
                    GVar8 = DeviceInfo.GetDeviceMemoryType();
                    if ((GVar8) < (GameDefine.EDevicePerformanceType.Normal))
                    {
                        pGVar12 = GameInfo.Instance;
                        local_170 = pGVar12.CurrentStage;
                        if ((local_170.mID) == (0xbd))
                        {
                            this_05 = BattleCamera.Instance;
                            this_05.Release();
                            BattleComponents.Release();
                            this_00 = UPResourceManager.Instance;
                            this_00.ResetResource(true);
                        }
                    }
                    pUVar16 = UIManager.Instance;
                    VVar22 = pUVar16.GetFullScreenSize();
                    pUVar16 = UIManager.Instance;
                    this_01 = pUVar16.CreateSubUI(UIManager.eSUB_UI.UI_Video) as UI_Video;
                    pSVar10 = local_170_story.mValues[0];
                    AIAGJMGMGMO = "ending";
                    this_01.PlayVideo(pSVar10, AIAGJMGMGMO, true, (int) VVar22.x, (int) VVar22.y, () =>
                    {
                        UIManager this_00;

                        this_00 = UIManager.Instance;
                        this_00.DeleteSubUI(UIManager.eSUB_UI.UI_Video);
                        Close();
                        return;
                    });
                    return;
                }
                pUVar16 = UIManager.Instance;
                this_02 = pUVar16.CreateSubUI(UIManager.eSUB_UI.UI_Story) as UI_Story;
                bVar6 = this_02 != null;
                if (bVar6)
                {
                    Manager.IsPlay = true;
                    this_03 = ChatManager.Instance;
                    this_03.CloseMainUI();
                    pSVar10 = local_74.ToString();
                    pSVar10 = string.Concat("Run StoryEvent : ", pSVar10);
                    LogClass.DebugLog(pSVar10, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                    var pAVar17 = Delegate.Combine(this_02.DoCloser, (Action) Close);
                    var OMFLOJFMKNO_00 = local_74;
                    this_02.DoCloser = (Action)pAVar17;
                    pDVar21 = Manager.FLLIHNPKMPI;
                    pDVar13 = pDVar21[key];
                    if ((pDVar13) != (null))
                    {
                        pLVar14 = pDVar13[local_74];
                        this_02.Run(OMFLOJFMKNO_00, pLVar14);
                        return;
                    }
                }
                LogClass.DebugLogError("Failed create UI_Story", null);
            }
            Manager.Close();
            return;
        }

        public static void Close()
        {
            IsPlay = false;
            if ((BDCDACHIIOE) != (null))
            {
                BDCDACHIIOE.Invoke();
                return;
            }
            return;
        }

        public static void ShowDirect(int ONFEJCNFMCD, MainType OMFLOJFMKNO, Action CLMJEMIFADL)
        {
            bool bVar2;
            UIManager this_02;
            UI_Story this_00;
            ChatManager this_01;
            string pSVar6;
            List<StoryTableStr> NPCGMCIPLPE;
            Dictionary<int, Dictionary<MainType, List<StoryTableStr>>> pDVar11;
            Action a;

            var IStack_54 = OMFLOJFMKNO;
            Manager.BDCDACHIIOE = CLMJEMIFADL;
            pDVar11 = FLLIHNPKMPI;
            bVar2 = pDVar11.ContainsKey(ONFEJCNFMCD);
            if (bVar2)
            {
                pDVar11 = Manager.FLLIHNPKMPI;
                var pDVar3 = pDVar11[ONFEJCNFMCD];
                bVar2 = pDVar3.ContainsKey(OMFLOJFMKNO);
                if (bVar2)
                {
                    this_02 = UIManager.Instance;
                    this_00 = this_02.CreateSubUI(UIManager.eSUB_UI.UI_Story) as UI_Story;
                    bVar2 = this_00 != null;
                    if (bVar2)
                    {
                        this_01 = ChatManager.Instance;
                        this_01.CloseMainUI();
                        pSVar6 = IStack_54.ToString();
                        pSVar6 = string.Concat("Run StoryEvent : ", pSVar6);
                        LogClass.DebugLog(pSVar6, LogClass.EDEBUG_CATEGORY.DEBUG_NONE, 0, null);
                        a = this_00.DoCloser;
                        var pAVar8 = Delegate.Combine(a, (Action) Close);
                        var OMFLOJFMKNO_00 = IStack_54;
                        this_00.DoCloser = (Action) pAVar8;
                        pDVar11 = Manager.FLLIHNPKMPI;
                        pDVar3 = pDVar11[ONFEJCNFMCD];
                        NPCGMCIPLPE = pDVar3[IStack_54];
                        this_00.Run(OMFLOJFMKNO_00, NPCGMCIPLPE);
                        Manager.IsPlay = true;
                    }
                    else
                    {
                        LogClass.DebugLogError("Failed create UI_Story", null);
                        Manager.Close();
                    }
                }
            }
            return;
        }

    }
}