using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;
using static UPResourceManager;

public class UI_Lobby_RightButtons : MonoBehaviour
{
    private UIScrollView IHNKHGMGELB;
    private UIGrid AIMFLHEKDOC;
    private UIProgressBar MPJIMOAOEAM;
    private int GMBCEGOAKKP;
    private int HGOCAEAFDLF;
    private List<GameObject> ODBFHJPMAAP;
    private List<IconOrder> MDGBAMHGHIL;
    private Transform NJMAPOCMEAD;
    private Special KOGOAMGJBFL;
    private SpecialLogin AABPGEECJJG;
    private Hot_Exp KKGEPOLCFKJ;
    private Hot_Gold NGFGHGDEHAJ;
    private Hot_Shoe GAEECLNIAMC;
    private Hot_Equip HDDKOGPNNOJ;
    private Boost_Exp EADCLNLACOJ;
    private Gpgs KIGADEMIMCO;
    private GuardianMission IAEBDBPKOMC;
    private WorldBossAttack HCPPFOKCELC;
    private Coroutine FJIPPLDFCJA;
    private readonly int FOOADKAPMHP;

    public class Special : MonoBehaviour
    {
        private GameObject PEHAIJOKMCH;
        private UIButton AFLAPIBNIEB;

        public bool IsAllClear()
        {
            bool bVar1;
            bVar1 = this.IsClear_Training();
            if (bVar1)
            {
                bVar1 = this.IsClear_Boss();
                if (bVar1)
                {
                    bVar1 = this.IsClear_Level();
                    if (bVar1)
                    {
                        bVar1 = this.IsClear_Chapter();
                        if (bVar1)
                        {
                            bVar1 = this.IsClear_Pvp();
                            return bVar1;
                        }
                    }
                }
            }
            return false;
        }

        public bool IsClear_Boss()
        {
            int iVar1;
            int iVar2;
            TableManager this_00;
            List<SpecialMissionStr> this_01;
            UserInfo pPVar3;
            List<SpecialMissionLogObj> this_02;

            this_00 = TableManager.Instance;
            this_01 = this_00.GetSpecialMissionTable(0x3e9);
            iVar1 = this_01.Count;
            pPVar3 = UserInfo.Instance;
            var this_03 = pPVar3.mSpecialMissionObjList;
            this_02 = this_03.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mId == 0x3e9);
            iVar2 = this_02.Count;
            return (iVar1) <= (iVar2);
        }

        public bool IsClear_Chapter()
        {
            int iVar1;
            int iVar2;
            TableManager pTVar3;
            List<SpecialMissionStr> pLVar4;
            UserInfo pPVar5;
            List<SpecialMissionLogObj> pLVar6;

            pTVar3 = TableManager.Instance;
            pLVar4 = pTVar3.GetSpecialMissionTable(0x3eb);
            iVar1 = pLVar4.Count;
            pPVar5 = UserInfo.Instance;
            var pPVar8 = pPVar5.mSpecialMissionObjList;
            pLVar6 = pPVar8.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mId == 0x3eb);
            iVar2 = pLVar6.Count;
            if ((iVar1) <= (iVar2))
            {
                pTVar3 = TableManager.Instance;
                pLVar4 = pTVar3.GetSpecialMissionTable(0x3ec);
                iVar1 = pLVar4.Count;
                pPVar5 = UserInfo.Instance;
                pLVar6 = pPVar8.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mId == 0x3ec);
                iVar2 = pLVar6.Count;
                if ((iVar1) <= (iVar2))
                {
                    pTVar3 = TableManager.Instance;
                    pLVar4 = pTVar3.GetSpecialMissionTable(0x3ed);
                    iVar1 = pLVar4.Count;
                    pPVar5 = UserInfo.Instance;
                    pLVar6 = pPVar8.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mId == 0x3ed);
                    iVar2 = pLVar6.Count;
                    if ((iVar1) <= (iVar2))
                    {
                        pTVar3 = TableManager.Instance;
                        pLVar4 = pTVar3.GetSpecialMissionTable(0x3ee);
                        iVar1 = pLVar4.Count;
                        pPVar5 = UserInfo.Instance;
                        pLVar6 = pPVar8.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mId == 0x3ee);
                        iVar2 = pLVar6.Count;
                        if ((iVar1) <= (iVar2))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public bool IsClear_Level()
        {
            int iVar1;
            int iVar2;
            TableManager this_00;
            List<SpecialMissionStr> this_01;
            UserInfo pPVar3;
            List<SpecialMissionLogObj> this_02;

            this_00 = TableManager.Instance;
            this_01 = this_00.GetSpecialMissionTable(0x3ea);
            iVar1 = this_01.Count;
            pPVar3 = UserInfo.Instance;
            var this_03 = pPVar3.mSpecialMissionObjList;
            this_02 = this_03.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mId == 0x3ea);
            iVar2 = this_02.Count;
            return (iVar1) <= (iVar2);
        }

        public bool IsClear_Pvp()
        {
            int iVar1;
            UserInfo pPVar2;
            List<SpecialMissionLogObj> pLVar3;

            pPVar2 = UserInfo.Instance;
            var pPVar5 = pPVar2.mSpecialMissionObjList;
            pLVar3 = pPVar5.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mId == 0x3ef && 0 < LGMPNDOONNL.mRewardId);
            iVar1 = pLVar3.Count;
            if ((0) < (iVar1))
            {
                pPVar2 = UserInfo.Instance;
                pLVar3 = pPVar5.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mId == 0x3f0 && 0 < LGMPNDOONNL.mRewardId);
                iVar1 = pLVar3.Count;
                if ((0) < (iVar1))
                {
                    pPVar2 = UserInfo.Instance;
                    pLVar3 = pPVar5.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mId == 0x3f1 && 0 < LGMPNDOONNL.mRewardId);
                    iVar1 = pLVar3.Count;
                    if ((0) < (iVar1))
                    {
                        pPVar2 = UserInfo.Instance;
                        pLVar3 = pPVar5.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mId == 0x3f2 && 0 < LGMPNDOONNL.mRewardId);
                        iVar1 = pLVar3.Count;
                        if ((0) < (iVar1))
                        {
                            pPVar2 = UserInfo.Instance;
                            pLVar3 = pPVar5.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mId == 0x3f3 && 0 < LGMPNDOONNL.mRewardId);
                            iVar1 = pLVar3.Count;
                            if ((0) < (iVar1))
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

        public bool IsClear_Training()
        {
            bool bVar1;
            bVar1 = Quest.Manager.IsComplete(0x100f);
            return bVar1;
        }

        public bool HasReward()
        {
            bool bVar1;
            bVar1 = this.CanGetReward_Training();
            if (!(bVar1))
            {
                bVar1 = this.CanGetReward_Boss();
                if (!(bVar1))
                {
                    bVar1 = this.CanGetReward_Level();
                    if (!(bVar1))
                    {
                        bVar1 = this.CanGetReward_Chapter();
                        if (!(bVar1))
                        {
                            bVar1 = this.CanGetReward_Pvp();
                            return bVar1;
                        }
                    }
                }
            }
            return true;
        }

        public bool CanGetReward_Boss()
        {
            bool bVar1;
            int iVar2;
            TableManager this_01;
            List<SpecialMissionStr> pLVar3;
            UserInfo pPVar4;
            GameInfo this_04;
            int iVar6;
            SpecialMissionLogObj GVar7;
            SpecialMissionStr GStack_a8;

            this_01 = TableManager.Instance;
            pLVar3 = this_01.GetSpecialMissionTable(0x3e9);
            var table = pLVar3;
            iVar6 = 0;
            while (true)
            {
                var i = iVar6;
                pLVar3 = table;
                iVar2 = pLVar3.Count;
                if ((iVar2) <= (iVar6))
                {
                    return false;
                }
                pPVar4 = UserInfo.Instance;
                if ((pPVar4) == (null))
                {
                    break;
                }
                var this_05 = pPVar4.mSpecialMissionObjList;
                GVar7 = this_05.Find((LGMPNDOONNL) =>
                {
                    bool bVar1;
                    List<SpecialMissionStr> this_00;
                    SpecialMissionStr GStack_78;

                    if ((LGMPNDOONNL.mId) == (0x3e9))
                    {
                        this_00 = table;
                        GStack_78 = this_00[i];
                        bVar1 = (GStack_78.mClearValue) == (LGMPNDOONNL.mClearValue);
                    }
                    else
                    {
                        bVar1 = false;
                    }
                    return bVar1;
                });
                if ((GVar7.mRewardId) < (1))
                {
                    this_04 = GameInfo.Instance;
                    pLVar3 = table;
                    GStack_a8 = pLVar3[i];
                    bVar1 = this_04.IsClearedStage(GStack_a8.mClearValue, false);
                    if (bVar1)
                    {
                        return true;
                    }
                }
                iVar6 = (i) + (1);
            }
            return false;
        }

        public bool CanGetReward_Chapter()
        {
            SpecialMissionStr pGVar1;
            int iVar2;
            int iVar3;
            TableManager pTVar4;
            List<SpecialMissionStr> pLVar5;
            UserInfo pPVar6;
            bool bVar8;
            SpecialMissionLogObj GVar10;
            SpecialMissionStr GStack_1c8;
            SpecialMissionStr GStack_180;
            SpecialMissionStr GStack_138;
            SpecialMissionStr GStack_f0;
            SpecialMissionStr GStack_a8;

            pTVar4 = TableManager.Instance;
            pLVar5 = pTVar4.GetSpecialMissionTable(0x3eb);
            GStack_a8 = pLVar5[0];
            pGVar1 = GStack_a8;
            var table = pGVar1;
            pPVar6 = UserInfo.Instance;
            var pPVar9 = pPVar6.mSpecialMissionObjList;
            GVar10 = pPVar9.Find((LGMPNDOONNL) =>
            {
                if ((table.mId) == (LGMPNDOONNL.mId))
                {
                    return (table.mClearValue) == (LGMPNDOONNL.mClearValue);
                }
                return false;
            });
            if ((GVar10.mRewardId) < (1))
            {
                iVar2 = table.mClearValue;
                GStack_a8 = pGVar1;
                GStack_f0 = GStack_a8;
                iVar3 = UIUtilityClass.GetCurSRanks(GameDefine.ComplexType.NORMAL, GStack_f0);
                if ((iVar2) <= (iVar3))
                {
                    return true;
                }
            }
            pTVar4 = TableManager.Instance;
            pLVar5 = pTVar4.GetSpecialMissionTable(0x3ec);
            GStack_a8 = pLVar5[0];
            pGVar1 = GStack_a8;
            table = pGVar1;
            pPVar6 = UserInfo.Instance;
            pPVar9 = pPVar6.mSpecialMissionObjList;
            GVar10 = pPVar9.Find((LGMPNDOONNL) =>
            {
                if ((table.mId) == (LGMPNDOONNL.mId))
                {
                    return (table.mClearValue) == (LGMPNDOONNL.mClearValue);
                }
                return false;
            });
            if ((GVar10.mRewardId) < (1))
            {
                iVar2 = table.mClearValue;
                GStack_a8 = pGVar1;
                GStack_138 = GStack_a8;
                iVar3 = UIUtilityClass.GetCurSRanks(GameDefine.ComplexType.HARD, GStack_138);
                if ((iVar3) < (iVar2))
                {
                    pTVar4 = TableManager.Instance;
                    pLVar5 = pTVar4.GetSpecialMissionTable(0x3ed);
                    GStack_a8 = pLVar5[0];
                    pGVar1 = GStack_a8;
                    table = pGVar1;
                    pPVar6 = UserInfo.Instance;
                    pPVar9 = pPVar6.mSpecialMissionObjList;
                    GVar10 = pPVar9.Find((LGMPNDOONNL) =>
                    {
                        if ((table.mId) == (LGMPNDOONNL.mId))
                        {
                            return (table.mClearValue) == (LGMPNDOONNL.mClearValue);
                        }
                        return false;
                    });
                    if ((GVar10.mRewardId) < (1))
                    {
                        iVar2 = table.mClearValue;
                        GStack_a8 = pGVar1;
                        GStack_180 = GStack_a8;
                        iVar3 = UIUtilityClass.GetCurSRanks(GameDefine.ComplexType.HELL, GStack_180);
                        if ((iVar2) <= (iVar3))
                        {
                            return true;
                        }
                    }
                    pTVar4 = TableManager.Instance;
                    pLVar5 = pTVar4.GetSpecialMissionTable(0x3ee);
                    GStack_a8 = pLVar5[0];
                    pGVar1 = GStack_a8;
                    table = pGVar1;
                    pPVar6 = UserInfo.Instance;
                    pPVar9 = pPVar6.mSpecialMissionObjList;
                    GVar10 = pPVar9.Find((LGMPNDOONNL) =>
                    {
                        if ((table.mId) == (LGMPNDOONNL.mId))
                        {
                            return (table.mClearValue) == (LGMPNDOONNL.mClearValue);
                        }
                        return false;
                    });
                    if ((GVar10.mRewardId) < (1))
                    {
                        iVar2 = table.mClearValue;
                        GStack_a8 = pGVar1;
                        GStack_1c8 = GStack_a8;
                        iVar3 = UIUtilityClass.GetCurSRanks(GameDefine.ComplexType.MAX, GStack_1c8);
                        if ((iVar2) <= (iVar3))
                        {
                            return true;
                        }
                    }
                    bVar8 = false;
                }
                else
                {
                    bVar8 = true;
                }
            }
            else
            {
                pTVar4 = TableManager.Instance;
                pLVar5 = pTVar4.GetSpecialMissionTable(0x3ed);
                GStack_a8 = pLVar5[0];
                pGVar1 = GStack_a8;
                table = pGVar1;
                pPVar6 = UserInfo.Instance;
                pPVar9 = pPVar6.mSpecialMissionObjList;
                GVar10 = pPVar9.Find((LGMPNDOONNL) =>
                {
                    if ((table.mId) == (LGMPNDOONNL.mId))
                    {
                        return (table.mClearValue) == (LGMPNDOONNL.mClearValue);
                    }
                    return false;
                });
                if ((GVar10.mRewardId) < (1))
                {
                    iVar2 = table.mClearValue;
                    GStack_a8 = pGVar1;
                    GStack_180 = GStack_a8;
                    iVar3 = UIUtilityClass.GetCurSRanks(GameDefine.ComplexType.HELL, GStack_180);
                    if ((iVar2) <= (iVar3))
                    {
                        return true;
                    }
                }
                pTVar4 = TableManager.Instance;
                pLVar5 = pTVar4.GetSpecialMissionTable(0x3ee);
                GStack_a8 = pLVar5[0];
                pGVar1 = GStack_a8;
                table = pGVar1;
                pPVar6 = UserInfo.Instance;
                pPVar9 = pPVar6.mSpecialMissionObjList;
                GVar10 = pPVar9.Find((LGMPNDOONNL) =>
                {
                    if ((table.mId) == (LGMPNDOONNL.mId))
                    {
                        return (table.mClearValue) == (LGMPNDOONNL.mClearValue);
                    }
                    return false;
                });
                if ((GVar10.mRewardId) < (1))
                {
                    iVar2 = table.mClearValue;
                    GStack_a8 = pGVar1;
                    GStack_1c8 = GStack_a8;
                    iVar3 = UIUtilityClass.GetCurSRanks(GameDefine.ComplexType.MAX, GStack_1c8);
                    if ((iVar2) <= (iVar3))
                    {
                        return true;
                    }
                }
                bVar8 = false;
            }
            return bVar8;
        }

        public bool CanGetReward_Level()
        {
            int iVar1;
            TableManager this_01;
            List<SpecialMissionStr> pLVar2;
            UserInfo pPVar3;
            UserInfo this_04;
            int iVar4;
            SpecialMissionLogObj GVar6;
            UserInfoObj GStack_170;
            SpecialMissionStr GStack_a8;

            this_01 = TableManager.Instance;
            pLVar2 = this_01.GetSpecialMissionTable(0x3ea);
            var specialMissions = pLVar2;
            iVar4 = 0;
            while (true)
            {
                var i = iVar4;
                pLVar2 = specialMissions;
                iVar1 = pLVar2.Count;
                if ((iVar1) <= (iVar4))
                {
                    return false;
                }
                pPVar3 = UserInfo.Instance;
                if ((pPVar3) == (null))
                {
                    break;
                }
                var this_05 = pPVar3.mSpecialMissionObjList;
                GVar6 = this_05.Find((LGMPNDOONNL) =>
                {
                    bool bVar1;
                    List<SpecialMissionStr> this_00;
                    SpecialMissionStr GStack_78;

                    if ((LGMPNDOONNL.mId) == (0x3ea))
                    {
                        this_00 = specialMissions;
                        GStack_78 = this_00[i];
                        bVar1 = (GStack_78.mClearValue) == (LGMPNDOONNL.mClearValue);
                    }
                    else
                    {
                        bVar1 = false;
                    }
                    return bVar1;
                });
                if ((GVar6.mRewardId) < (1))
                {
                    pLVar2 = specialMissions;
                    GStack_a8 = pLVar2[i];
                    iVar4 = GStack_a8.mClearValue;
                    this_04 = UserInfo.Instance;
                    GStack_170 = this_04.UserInfoObj;
                    if ((iVar4) <= (GStack_170.mLevel))
                    {
                        return true;
                    }
                }
                iVar4 = (i) + (1);
            }
            return false;
        }

        public bool CanGetReward_Pvp()
        {
            bool bVar1;
            int[] array;
            TableManager this_01;
            List<SpecialMissionStr> this_02;
            UserInfo pPVar3;
            int uVar7;
            SpecialMissionStr GStack_b8;
            SpecialMissionLogObj local_70;

            array = new int[5] { 1007, 1008, 1009, 1010, 1011 };
            uVar7 = 0;
            while (true)
            {
                if ((array.Length) <= (uVar7))
                {
                    return false;
                }
                this_01 = TableManager.Instance;
                this_02 = this_01.GetSpecialMissionTable(array[uVar7]);
                GStack_b8 = this_02[0];
                var table = GStack_b8;
                pPVar3 = UserInfo.Instance;
                var this_04 = pPVar3.mSpecialMissionObjList;
                local_70 = this_04.Find((LGMPNDOONNL) =>
                {
                    if ((table.mId) == (LGMPNDOONNL.mId))
                    {
                        return (table.mClearValue) <= (LGMPNDOONNL.mClearValue);
                    }
                    return false;
                });
                bVar1 = local_70.Equals(new SpecialMissionLogObj());
                uVar7 = (uVar7) + (1);
                if ((bVar1 || (0) < local_70.mRewardId) == false)
                {
                    return true;
                }
            }
        }

        public bool CanGetReward_Training()
        {
            int iVar1;
            TableManager this_00;

            this_00 = TableManager.Instance;
            iVar1 = this_00.GetTrainingMissionRewardCount();
            return (0) < (iVar1);
        }

        public void CheckAllClear()
        {
            bool bVar1;
            UserInfo this_00;
            GameObject pGVar2;

            bVar1 = this.IsAllClear();
            if (!(bVar1))
            {
                this_00 = UserInfo.Instance;
                bVar1 = this_00.IsDoingVisit();
                if (!(bVar1))
                {
                    pGVar2 = this.AFLAPIBNIEB.gameObject;
                    pGVar2.SetActive(true);
                    return;
                }
            }
            pGVar2 = this.AFLAPIBNIEB.gameObject;
            UtilityClass.SetActiveSafe(pGVar2, false);
            return;
        }

        public void Init(Action OHCCBEDEIME)
        {
            bool bVar1;
            UserInfo this_01;
            GameObject pGVar2;
            Transform pTVar3;
            UIButton pUVar4;
            UILabel this_03;
            TableManager this_04;
            string LNENGBAHBKI;
            List<EventDelegate> GKMEFHBPPKM;
            
            var onCloseMenus = OHCCBEDEIME;
            this_01 = UserInfo.Instance;
            bVar1 = this_01.IsDoingVisit();
            if (bVar1)
            {
                pGVar2 = this.gameObject;
                pGVar2.SetActive(false);
            }
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Panel");
            bVar1 = pTVar3 != null;
            if (bVar1)
            {
                pGVar2 = pTVar3.gameObject;
                pGVar2.SetActive(false);
            }
            pUVar4 = this.GetComponent<UIButton>();
            this.AFLAPIBNIEB = pUVar4;
            GKMEFHBPPKM = pUVar4.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                bool bVar2;
                UIManager this_00;
                UI_Lobby this_01;

                onCloseMenus.Invoke();
                this_00 = UIManager.Instance;
                this_01 = this_00.GetCurrentMainUI() as UI_Lobby;
                bVar2 = this_01 != null;
                if (!(bVar2))
                {
                    return;
                }
                if ((this_01) != (null))
                {
                    this_01.ClickSpecialMission();
                    return;
                }
            });
            pTVar3 = this.AFLAPIBNIEB.transform;
            pTVar3 = pTVar3.Find("Label");
            this_03 = pTVar3.GetComponent<UILabel>();
            this_04 = TableManager.Instance;
            LNENGBAHBKI = this_04.GetDescription("special_mission_001");
            this_03.text = LNENGBAHBKI;
            pTVar3 = this.AFLAPIBNIEB.transform;
            pTVar3 = pTVar3.Find("Badge");
            pGVar2 = pTVar3.gameObject;
            this.PEHAIJOKMCH = pGVar2;
            pGVar2.SetActive(false);
            this.RefreshBadge();
            pGVar2 = this.gameObject;
            bVar1 = this.IsAllClear();
            pGVar2.SetActive(!bVar1);
            return;
        }

        public void RefreshBadge()
        {
            bool bVar1;
            GameInfo this_00;
            GameObject this_01;

            this_01 = this.PEHAIJOKMCH;
            bVar1 = this.HasReward();
            this_01.SetActive(bVar1);
            this_00 = GameInfo.Instance;
            bVar1 = this_00.IsClearedStage(0x79, false);
            if (bVar1)
            {
                bVar1 = LocalPlayerData.GetBool(LocalPlayerData.Type.SPECIAL_MISSION_PVP_OPENED);
                if (!(bVar1))
                {
                    this.PEHAIJOKMCH.SetActive(true);
                    return;
                }
            }
            return;
        }
    }

    public class SpecialLogin : MonoBehaviour
    {
        private GameObject ENEKFMAFFDB;
        private UIButton AFLAPIBNIEB;

        public void Init(Action OHCCBEDEIME)
        {
            bool bVar1;
            UserInfo this_01;
            GameObject pGVar2;
            UIButton pUVar3;
            Transform pTVar4;
            UILabel this_03;
            TableManager this_04;
            string LNENGBAHBKI;
            List<EventDelegate> GKMEFHBPPKM;
            
            var onCloseMenus = OHCCBEDEIME;
            this_01 = UserInfo.Instance;
            bVar1 = this_01.IsDoingVisit();
            if (bVar1)
            {
                pGVar2 = this.gameObject;
                pGVar2.SetActive(false);
            }
            pUVar3 = this.GetComponent<UIButton>();
            this.AFLAPIBNIEB = pUVar3;
            GKMEFHBPPKM = pUVar3.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                int iVar1;
                UserInfo pPVar2;
                UIManager this_00;

                onCloseMenus.Invoke();
                pPVar2 = UserInfo.Instance;
                iVar1 = pPVar2.mSpecialAttendanceObjList.Count;
                if ((0) < (iVar1))
                {
                    this_00 = UIManager.Instance;
                    this_00.CreateSubUI(UIManager.eSUB_UI.UI_Login_Special_Popup);
                    return;
                }
                return;
            });
            pTVar4 = this.AFLAPIBNIEB.transform;
            pTVar4 = pTVar4.Find("Label");
            this_03 = pTVar4.GetComponent<UILabel>();
            this_04 = TableManager.Instance;
            LNENGBAHBKI = this_04.GetDescription("lobby_0032");
            this_03.text = LNENGBAHBKI;
            pTVar4 = this.AFLAPIBNIEB.transform;
            pTVar4 = pTVar4.Find("Badge");
            pGVar2 = pTVar4.gameObject;
            this.ENEKFMAFFDB = pGVar2;
            pGVar2.SetActive(false);
            return;
        }

        public void RefreshBadge()
        {
            int iVar1;
            UserInfo pPVar2;
            GameObject BGPFPBHEKJL;
            List<SpecialAttendanceRewardObj> pLVar4;

            pPVar2 = UserInfo.Instance;
            iVar1 = pPVar2.mSpecialAttendanceObjList.Count;
            if ((iVar1) < (1))
            {
                return;
            }
            BGPFPBHEKJL = this.ENEKFMAFFDB;
            pPVar2 = UserInfo.Instance;
            pLVar4 = pPVar2.mSpecialAttendanceObjList;
            pLVar4 = pLVar4.FindAll((LGMPNDOONNL) => LGMPNDOONNL.mRewardId == 0);
            iVar1 = pLVar4.Count;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, (0) < (iVar1));
            return;
        }
    }

    public class Hot_Exp : MonoBehaviour
    {
        public bool _MPDDKINAHAG_k__BackingField;
        private UIButton AFLAPIBNIEB;
        private UILabel DFFBJPFIEDJ;
        private List<GameDefine.GmsHotTimeEventObj> EEJCCNIPFBJ;
        private UILabel OKECODHKCIO;
        private UISprite KHMNBGHIMDF;
        private IconOrder PJJLJMCNPNN;

        public void Init(UI_Lobby_RightButtons LKBLDNIFNCF, Action OHCCBEDEIME)
        {
            UIButton pUVar1;
            Transform pTVar2;
            TweenScale pUVar3;
            UILabel pUVar4;
            TableManager this_02;
            string LNENGBAHBKI;
            UISprite pUVar5;
            List<EventDelegate> GKMEFHBPPKM;

            var onCloseMenus = OHCCBEDEIME;
            var uiParent = LKBLDNIFNCF;
            pUVar1 = this.GetComponent<UIButton>();
            this.AFLAPIBNIEB = pUVar1;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box_Event");
            pUVar3 = pTVar2.GetComponent<TweenScale>();
            var ts = pUVar3;
            GKMEFHBPPKM = this.AFLAPIBNIEB.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                GameObject this_00;
                TweenScale this_01;
                List<EventDelegate> pLVar2;

                this_01 = ts;
                if ((this._MPDDKINAHAG_k__BackingField) == (false))
                {
                    this_00 = this_01.gameObject;
                    this_00.SetActive(true);
                    ts.PlayForward();
                    pLVar2 = ts.onFinished;
                    pLVar2.Clear();
                    onCloseMenus.Invoke();
                    uiParent.SetChapterName(this.OKECODHKCIO, this.KHMNBGHIMDF, this.EEJCCNIPFBJ, GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.EXP);
                }
                else
                {
                    this_01.PlayReverse();
                    pLVar2 = ts.onFinished;
                    EventDelegate.Set(pLVar2, () =>
                    {
                        GameObject this_00;
                        this_00 = ts.gameObject;
                        this_00.SetActive((this._MPDDKINAHAG_k__BackingField) != (false));
                        return;
                    });
                }
                this._MPDDKINAHAG_k__BackingField = !this._MPDDKINAHAG_k__BackingField;
            });
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box_Event/Label_Title");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this_02 = TableManager.Instance;
            LNENGBAHBKI = this_02.GetDescription("event_hottime_06");
            pUVar4.text = LNENGBAHBKI;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box_Event/Label_Description");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.OKECODHKCIO = pUVar4;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Label");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.DFFBJPFIEDJ = pUVar4;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box_Event");
            pUVar5 = pTVar2.GetComponent<UISprite>();
            this.KHMNBGHIMDF = pUVar5;
            pUVar5 = this.GetComponent<UISprite>();
            UIUtilityClass.SetTextImageSprite(pUVar5);
            pTVar2 = this.transform;
            var pUVar3_1 = pTVar2.GetComponent<IconOrder>();
            this.PJJLJMCNPNN = pUVar3_1;
            return;
        }

        public void SetData(List<GmsHotTimeEventObj> HDOCPFKHJJF)
        {
            DateTime t2;
            bool bVar1;
            int iVar2;
            UserInfo this_00;
            bool uVar6;
            DateTime DVar8;
            GameObject pGVar9;
            string pSVar10;
            TableManager this_01;
            long iVar11;
            IconOrder pUVar12;
            UILabel this_02;
            double dVar13;
            TimeSpan TStack_48;

            this.EEJCCNIPFBJ = HDOCPFKHJJF;
            iVar2 = HDOCPFKHJJF.Count;
            if ((0) < (iVar2))
            {
                this_00 = UserInfo.Instance;
                bVar1 = this_00.IsDoingVisit();
                if (!(bVar1))
                {
                    var uStack_90 = HDOCPFKHJJF[0];
                    var lStack_70 = uStack_90;
                    uVar6 = lStack_70.Equals(new GmsHotTimeEventObj());
                    if (!uVar6)
                    {
                        uStack_90 = HDOCPFKHJJF[0];
                        DVar8 = ServerTimeInfo.TempGetServerTime();
                        bVar1 = uStack_90.mStart_time <= DVar8;
                        if (bVar1)
                        {
                            DVar8 = ServerTimeInfo.TempGetServerTime();
                            uStack_90 = HDOCPFKHJJF[0];
                            t2 = uStack_90.mEnd_time;
                            bVar1 = DVar8 <= t2;
                            if (bVar1)
                            {
                                pGVar9 = this.gameObject;
                                pGVar9.SetActive(true);
                                uStack_90 = HDOCPFKHJJF[0];
                                DVar8 = ServerTimeInfo.TempGetServerTime();
                                TStack_48 = uStack_90.mEnd_time - DVar8;
                                dVar13 = Inlined.FUN_00fafc6c(TStack_48);
                                this_02 = this.DFFBJPFIEDJ;
                                if ((24.0) <= (dVar13))
                                {
                                    this_01 = TableManager.Instance;
                                    pSVar10 = this_01.GetDescription("shop0017");
                                    pSVar10 = UtilityClass.StrFormat(pSVar10, Inlined.FUN_00fafb4c(TStack_48));
                                }
                                else
                                {
                                    var uVar4 = Inlined.FUN_00fafb78(TStack_48);
                                    var uVar3 = Inlined.FUN_00fafbc0(TStack_48);
                                    var uStack_b4 = Inlined.FUN_00fafc08(TStack_48);
                                    pSVar10 = UtilityClass.StrFormat("{0:D2}:{1:D2}:{2:D2}", uVar4, uVar3, uStack_b4);
                                }
                                this_02.text = pSVar10;
                                pUVar12 = this.PJJLJMCNPNN;
                                if ((pUVar12) != (null))
                                {
                                    iVar11 = Inlined.FUN_00fafb44(TStack_48);
                                    pUVar12.mIconValue.mRemainTime = iVar11;
                                    return;
                                }
                            }
                        }
                    }
                }
            }
            pGVar9 = this.gameObject;
            if ((pGVar9) != (null))
            {
                pGVar9.SetActive(false);
                return;
            }
        }

        public void ClickButton()
        {
            List<EventDelegate> GKMEFHBPPKM;

            GKMEFHBPPKM = this.AFLAPIBNIEB.onClick;
            EventDelegate.Execute(GKMEFHBPPKM);
            return;
        }
    }

    public class Hot_Gold : MonoBehaviour
    {
        public bool _MPDDKINAHAG_k__BackingField;
        private UIButton AFLAPIBNIEB;
        private UILabel DFFBJPFIEDJ;
        private List<GameDefine.GmsHotTimeEventObj> EEJCCNIPFBJ;
        private UILabel OKECODHKCIO;
        private UISprite KHMNBGHIMDF;
        private IconOrder PJJLJMCNPNN;

        public void Init(UI_Lobby_RightButtons LKBLDNIFNCF, Action OHCCBEDEIME)
        {
            UIButton pUVar1;
            Transform pTVar2;
            TweenScale pUVar3;
            UILabel pUVar4;
            TableManager this_02;
            string LNENGBAHBKI;
            UISprite pUVar5;
            List<EventDelegate> GKMEFHBPPKM;

            var onCloseMenus = OHCCBEDEIME;
            var uiParent = LKBLDNIFNCF;
            pUVar1 = this.GetComponent<UIButton>();
            this.AFLAPIBNIEB = pUVar1;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box_Event");
            pUVar3 = pTVar2.GetComponent<TweenScale>();
            var ts = pUVar3;
            GKMEFHBPPKM = this.AFLAPIBNIEB.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                GameObject this_00;
                TweenScale this_01;
                List<EventDelegate> pLVar2;

                this_01 = ts;
                if ((this._MPDDKINAHAG_k__BackingField) == (false))
                {
                    this_00 = this_01.gameObject;
                    this_00.SetActive(true);
                    ts.PlayForward();
                    pLVar2 = ts.onFinished;
                    pLVar2.Clear();
                    onCloseMenus.Invoke();
                    uiParent.SetChapterName(this.OKECODHKCIO, this.KHMNBGHIMDF, this.EEJCCNIPFBJ, GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.GOLD);
                }
                else
                {
                    this_01.PlayReverse();
                    pLVar2 = ts.onFinished;
                    EventDelegate.Set(pLVar2, () =>
                    {
                        GameObject this_00;
                        this_00 = ts.gameObject;
                        this_00.SetActive((this._MPDDKINAHAG_k__BackingField) != (false));
                        return;
                    });
                }
                this._MPDDKINAHAG_k__BackingField = !this._MPDDKINAHAG_k__BackingField;
            });
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box_Event/Label_Title");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this_02 = TableManager.Instance;
            LNENGBAHBKI = this_02.GetDescription("event_hottime_07");
            pUVar4.text = LNENGBAHBKI;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box_Event/Label_Description");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.OKECODHKCIO = pUVar4;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Label");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.DFFBJPFIEDJ = pUVar4;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box_Event");
            pUVar5 = pTVar2.GetComponent<UISprite>();
            this.KHMNBGHIMDF = pUVar5;
            pUVar5 = this.GetComponent<UISprite>();
            UIUtilityClass.SetTextImageSprite(pUVar5);
            pTVar2 = this.transform;
            var pUVar3_1 = pTVar2.GetComponent<IconOrder>();
            this.PJJLJMCNPNN = pUVar3_1;
            return;
        }

        public void SetData(List<GmsHotTimeEventObj> HDOCPFKHJJF)
        {
            DateTime t2;
            bool bVar1;
            int iVar2;
            UserInfo this_00;
            bool uVar6;
            DateTime DVar8;
            GameObject pGVar9;
            string pSVar10;
            TableManager this_01;
            long iVar11;
            IconOrder pUVar12;
            UILabel this_02;
            double dVar13;
            TimeSpan TStack_48;

            this.EEJCCNIPFBJ = HDOCPFKHJJF;
            iVar2 = HDOCPFKHJJF.Count;
            if ((0) < (iVar2))
            {
                this_00 = UserInfo.Instance;
                bVar1 = this_00.IsDoingVisit();
                if (!(bVar1))
                {
                    var uStack_90 = HDOCPFKHJJF[0];
                    var lStack_70 = uStack_90;
                    uVar6 = lStack_70.Equals(new GmsHotTimeEventObj());
                    if (!uVar6)
                    {
                        uStack_90 = HDOCPFKHJJF[0];
                        DVar8 = ServerTimeInfo.TempGetServerTime();
                        bVar1 = uStack_90.mStart_time <= DVar8;
                        if (bVar1)
                        {
                            DVar8 = ServerTimeInfo.TempGetServerTime();
                            uStack_90 = HDOCPFKHJJF[0];
                            t2 = uStack_90.mEnd_time;
                            bVar1 = DVar8 <= t2;
                            if (bVar1)
                            {
                                pGVar9 = this.gameObject;
                                pGVar9.SetActive(true);
                                uStack_90 = HDOCPFKHJJF[0];
                                DVar8 = ServerTimeInfo.TempGetServerTime();
                                TStack_48 = uStack_90.mEnd_time - DVar8;
                                dVar13 = Inlined.FUN_00fafc6c(TStack_48);
                                this_02 = this.DFFBJPFIEDJ;
                                if ((24.0) <= (dVar13))
                                {
                                    this_01 = TableManager.Instance;
                                    pSVar10 = this_01.GetDescription("shop0017");
                                    pSVar10 = UtilityClass.StrFormat(pSVar10, Inlined.FUN_00fafb4c(TStack_48));
                                }
                                else
                                {
                                    var uVar4 = Inlined.FUN_00fafb78(TStack_48);
                                    var uVar3 = Inlined.FUN_00fafbc0(TStack_48);
                                    var uStack_b4 = Inlined.FUN_00fafc08(TStack_48);
                                    pSVar10 = UtilityClass.StrFormat("{0:D2}:{1:D2}:{2:D2}", uVar4, uVar3, uStack_b4);
                                }
                                this_02.text = pSVar10;
                                pUVar12 = this.PJJLJMCNPNN;
                                if ((pUVar12) != (null))
                                {
                                    iVar11 = Inlined.FUN_00fafb44(TStack_48);
                                    pUVar12.mIconValue.mRemainTime = iVar11;
                                    return;
                                }
                            }
                        }
                    }
                }
            }
            pGVar9 = this.gameObject;
            if ((pGVar9) != (null))
            {
                pGVar9.SetActive(false);
                return;
            }
        }

        public void ClickButton()
        {
            List<EventDelegate> GKMEFHBPPKM;

            GKMEFHBPPKM = this.AFLAPIBNIEB.onClick;
            EventDelegate.Execute(GKMEFHBPPKM);
            return;
        }
    }

    public class Hot_Shoe : MonoBehaviour
    {
        public bool _MPDDKINAHAG_k__BackingField;
        private UIButton AFLAPIBNIEB;
        private UILabel DFFBJPFIEDJ;
        private List<GameDefine.GmsHotTimeEventObj> EEJCCNIPFBJ;
        private UILabel OKECODHKCIO;
        private UISprite KHMNBGHIMDF;
        private IconOrder PJJLJMCNPNN;

        public void Init(UI_Lobby_RightButtons LKBLDNIFNCF, Action OHCCBEDEIME)
        {
            UIButton pUVar1;
            Transform pTVar2;
            TweenScale pUVar3;
            UILabel pUVar4;
            TableManager this_02;
            string LNENGBAHBKI;
            UISprite pUVar5;
            List<EventDelegate> GKMEFHBPPKM;

            var onCloseMenus = OHCCBEDEIME;
            var uiParent = LKBLDNIFNCF;
            pUVar1 = this.GetComponent<UIButton>();
            this.AFLAPIBNIEB = pUVar1;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box_Event");
            pUVar3 = pTVar2.GetComponent<TweenScale>();
            var ts = pUVar3;
            GKMEFHBPPKM = this.AFLAPIBNIEB.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                GameObject this_00;
                TweenScale this_01;
                List<EventDelegate> pLVar2;

                this_01 = ts;
                if ((this._MPDDKINAHAG_k__BackingField) == (false))
                {
                    this_00 = this_01.gameObject;
                    this_00.SetActive(true);
                    ts.PlayForward();
                    pLVar2 = ts.onFinished;
                    pLVar2.Clear();
                    onCloseMenus.Invoke();
                    uiParent.SetChapterName(this.OKECODHKCIO, this.KHMNBGHIMDF, this.EEJCCNIPFBJ, GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.FREE_STAMINA);
                }
                else
                {
                    this_01.PlayReverse();
                    pLVar2 = ts.onFinished;
                    EventDelegate.Set(pLVar2, () =>
                    {
                        GameObject this_00;
                        this_00 = ts.gameObject;
                        this_00.SetActive((this._MPDDKINAHAG_k__BackingField) != (false));
                        return;
                    });
                }
                this._MPDDKINAHAG_k__BackingField = !this._MPDDKINAHAG_k__BackingField;
            });
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box_Event/Label_Title");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this_02 = TableManager.Instance;
            LNENGBAHBKI = this_02.GetDescription("event_hottime_08");
            pUVar4.text = LNENGBAHBKI;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box_Event/Label_Description");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.OKECODHKCIO = pUVar4;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Label");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.DFFBJPFIEDJ = pUVar4;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box_Event");
            pUVar5 = pTVar2.GetComponent<UISprite>();
            this.KHMNBGHIMDF = pUVar5;
            pUVar5 = this.GetComponent<UISprite>();
            UIUtilityClass.SetTextImageSprite(pUVar5);
            pTVar2 = this.transform;
            var pUVar3_1 = pTVar2.GetComponent<IconOrder>();
            this.PJJLJMCNPNN = pUVar3_1;
            return;
        }

        public void SetData(List<GmsHotTimeEventObj> HDOCPFKHJJF)
        {
            DateTime t2;
            bool bVar1;
            int iVar2;
            UserInfo this_00;
            bool uVar6;
            DateTime DVar8;
            GameObject pGVar9;
            string pSVar10;
            TableManager this_01;
            long iVar11;
            IconOrder pUVar12;
            UILabel this_02;
            double dVar13;
            TimeSpan TStack_48;

            this.EEJCCNIPFBJ = HDOCPFKHJJF;
            iVar2 = HDOCPFKHJJF.Count;
            if ((0) < (iVar2))
            {
                this_00 = UserInfo.Instance;
                bVar1 = this_00.IsDoingVisit();
                if (!(bVar1))
                {
                    var uStack_90 = HDOCPFKHJJF[0];
                    var lStack_70 = uStack_90;
                    uVar6 = lStack_70.Equals(new GmsHotTimeEventObj());
                    if (!uVar6)
                    {
                        uStack_90 = HDOCPFKHJJF[0];
                        DVar8 = ServerTimeInfo.TempGetServerTime();
                        bVar1 = uStack_90.mStart_time <= DVar8;
                        if (bVar1)
                        {
                            DVar8 = ServerTimeInfo.TempGetServerTime();
                            uStack_90 = HDOCPFKHJJF[0];
                            t2 = uStack_90.mEnd_time;
                            bVar1 = DVar8 <= t2;
                            if (bVar1)
                            {
                                pGVar9 = this.gameObject;
                                pGVar9.SetActive(true);
                                uStack_90 = HDOCPFKHJJF[0];
                                DVar8 = ServerTimeInfo.TempGetServerTime();
                                TStack_48 = uStack_90.mEnd_time - DVar8;
                                dVar13 = Inlined.FUN_00fafc6c(TStack_48);
                                this_02 = this.DFFBJPFIEDJ;
                                if ((24.0) <= (dVar13))
                                {
                                    this_01 = TableManager.Instance;
                                    pSVar10 = this_01.GetDescription("shop0017");
                                    pSVar10 = UtilityClass.StrFormat(pSVar10, Inlined.FUN_00fafb4c(TStack_48));
                                }
                                else
                                {
                                    var uVar4 = Inlined.FUN_00fafb78(TStack_48);
                                    var uVar3 = Inlined.FUN_00fafbc0(TStack_48);
                                    var uStack_b4 = Inlined.FUN_00fafc08(TStack_48);
                                    pSVar10 = UtilityClass.StrFormat("{0:D2}:{1:D2}:{2:D2}", uVar4, uVar3, uStack_b4);
                                }
                                this_02.text = pSVar10;
                                pUVar12 = this.PJJLJMCNPNN;
                                if ((pUVar12) != (null))
                                {
                                    iVar11 = Inlined.FUN_00fafb44(TStack_48);
                                    pUVar12.mIconValue.mRemainTime = iVar11;
                                    return;
                                }
                            }
                        }
                    }
                }
            }
            pGVar9 = this.gameObject;
            if ((pGVar9) != (null))
            {
                pGVar9.SetActive(false);
                return;
            }
        }

        public void ClickButton()
        {
            List<EventDelegate> GKMEFHBPPKM;

            GKMEFHBPPKM = this.AFLAPIBNIEB.onClick;
            EventDelegate.Execute(GKMEFHBPPKM);
            return;
        }
    }

    public class Hot_Equip : MonoBehaviour
    {
        public bool _MPDDKINAHAG_k__BackingField;
        private UIButton AFLAPIBNIEB;
        private UILabel DFFBJPFIEDJ;
        private UILabel OKECODHKCIO;
        private IconOrder PJJLJMCNPNN;

        public void Init(UI_Lobby_RightButtons LKBLDNIFNCF, Action OHCCBEDEIME)
        {
            UIButton pUVar1;
            Transform pTVar2;
            UILabel pUVar4;
            TableManager this_02;
            string LNENGBAHBKI;
            UISprite AFGHGGHIJIN;
            List<EventDelegate> GKMEFHBPPKM;

            var onCloseMenus = OHCCBEDEIME;
            pUVar1 = this.GetComponent<UIButton>();
            this.AFLAPIBNIEB = pUVar1;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box_Event");
            var pUVar3_ts = pTVar2.GetComponent<TweenScale>();
            var ts = pUVar3_ts;
            GKMEFHBPPKM = this.AFLAPIBNIEB.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                GameObject this_00;
                TableManager this_01;
                string LNENGBAHBKI;
                TweenScale this_02;
                List<EventDelegate> pLVar2;
                UILabel this_03;

                this_02 = ts;
                if ((this._MPDDKINAHAG_k__BackingField) == (false))
                {
                    this_00 = this_02.gameObject;
                    this_00.SetActive(true);
                    ts.PlayForward();
                    pLVar2 = ts.onFinished;
                    pLVar2.Clear();
                    onCloseMenus.Invoke();
                    this_03 = this.OKECODHKCIO;
                    this_01 = TableManager.Instance;
                    LNENGBAHBKI = this_01.GetDescription("event_hottime_12");
                    this_03.text = LNENGBAHBKI;
                }
                else
                {
                    this_02.PlayReverse();
                    pLVar2 = ts.onFinished;
                    EventDelegate.Set(pLVar2, () =>
                    {
                        GameObject this_00;
                        this_00 = ts.gameObject;
                        this_00.SetActive((this._MPDDKINAHAG_k__BackingField) != (false));
                        return;
                    });
                }
                this._MPDDKINAHAG_k__BackingField = !this._MPDDKINAHAG_k__BackingField;
                return;
            });
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box_Event/Label_Title");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this_02 = TableManager.Instance;
            LNENGBAHBKI = this_02.GetDescription("event_hottime_11");
            pUVar4.text = LNENGBAHBKI;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box_Event/Label_Description");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.OKECODHKCIO = pUVar4;
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Label");
            pUVar4 = pTVar2.GetComponent<UILabel>();
            this.DFFBJPFIEDJ = pUVar4;
            AFGHGGHIJIN = this.GetComponent<UISprite>();
            UIUtilityClass.SetTextImageSprite(AFGHGGHIJIN);
            pTVar2 = this.transform;
            var pUVar3_1 = pTVar2.GetComponent<IconOrder>();
            this.PJJLJMCNPNN = pUVar3_1;
            return;
        }

        public void SetData(List<GmsHotTimeEventObj> HDOCPFKHJJF)
        {
            DateTime t2;
            bool bVar1;
            int iVar2;
            UserInfo this_00;
            bool uVar6;
            DateTime DVar8;
            GameObject pGVar9;
            string pSVar10;
            TableManager this_01;
            long iVar11;
            IconOrder pUVar12;
            UILabel this_02;
            double dVar13;
            TimeSpan TStack_48;

            iVar2 = HDOCPFKHJJF.Count;
            if ((0) < (iVar2))
            {
                this_00 = UserInfo.Instance;
                bVar1 = this_00.IsDoingVisit();
                if (!(bVar1))
                {
                    var uStack_90 = HDOCPFKHJJF[0];
                    var lStack_70 = uStack_90;
                    uVar6 = lStack_70.Equals(new GmsHotTimeEventObj());
                    if (!uVar6)
                    {
                        uStack_90 = HDOCPFKHJJF[0];
                        DVar8 = ServerTimeInfo.TempGetServerTime();
                        bVar1 = uStack_90.mStart_time <= DVar8;
                        if (bVar1)
                        {
                            DVar8 = ServerTimeInfo.TempGetServerTime();
                            uStack_90 = HDOCPFKHJJF[0];
                            t2 = uStack_90.mEnd_time;
                            bVar1 = DVar8 <= t2;
                            if (bVar1)
                            {
                                pGVar9 = this.gameObject;
                                pGVar9.SetActive(true);
                                uStack_90 = HDOCPFKHJJF[0];
                                DVar8 = ServerTimeInfo.TempGetServerTime();
                                TStack_48 = uStack_90.mEnd_time - DVar8;
                                dVar13 = Inlined.FUN_00fafc6c(TStack_48);
                                this_02 = this.DFFBJPFIEDJ;
                                if ((24.0) <= (dVar13))
                                {
                                    this_01 = TableManager.Instance;
                                    pSVar10 = this_01.GetDescription("shop0017");
                                    pSVar10 = UtilityClass.StrFormat(pSVar10, Inlined.FUN_00fafb4c(TStack_48));
                                }
                                else
                                {
                                    var uVar4 = Inlined.FUN_00fafb78(TStack_48);
                                    var uVar3 = Inlined.FUN_00fafbc0(TStack_48);
                                    var uStack_b4 = Inlined.FUN_00fafc08(TStack_48);
                                    pSVar10 = UtilityClass.StrFormat("{0:D2}:{1:D2}:{2:D2}", uVar4, uVar3, uStack_b4);
                                }
                                this_02.text = pSVar10;
                                pUVar12 = this.PJJLJMCNPNN;
                                if ((pUVar12) != (null))
                                {
                                    iVar11 = Inlined.FUN_00fafb44(TStack_48);
                                    pUVar12.mIconValue.mRemainTime = iVar11;
                                    return;
                                }
                            }
                        }
                    }
                }
            }
            pGVar9 = this.gameObject;
            if ((pGVar9) != (null))
            {
                pGVar9.SetActive(false);
                return;
            }
        }

        public void ClickButton()
        {
            List<EventDelegate> GKMEFHBPPKM;

            GKMEFHBPPKM = this.AFLAPIBNIEB.onClick;
            EventDelegate.Execute(GKMEFHBPPKM);
            return;
        }
    }

    public class Gpgs : MonoBehaviour
    {
        private GameObject LFBCJKKPJGL;
        public bool _JBNIPBKPCLM_k__BackingField;

        public bool IsValidGPGS
        {
            get
            {
                if (Application.platform == RuntimePlatform.Android)
                {
                    return !UserInfo.Instance.IsDoingVisit();
                }
                return false;
            }
        }

        public void ClickGPGS_Achievement()
        {
            bool bVar1;
            TableManager pTVar2;
            CommonMessageBox this_00;
            string NIALLLEJJJA;

            bVar1 = this.IsValidGPGS;
            if (bVar1)
            {
                pTVar2 = TableManager.Instance;
                bVar1 = pTVar2.IsBlockedFunctionControl("lobby_GPGS_Achievement");
                if (bVar1)
                {
                    this_00 = CommonMessageBox.Instance;
                    pTVar2 = TableManager.Instance;
                    NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
                    this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                    return;
                }
                bVar1 = EditorGameOption.IsValid_HiveModule;
                if ((bVar1) && this._JBNIPBKPCLM_k__BackingField)
                {
                    this.ClickGPGS();
                    return;
                }
            }
            return;
        }

        public void ClickGPGS_LearderBoard()
        {
            bool bVar1;
            TableManager pTVar2;
            CommonMessageBox this_00;
            string NIALLLEJJJA;

            bVar1 = this.IsValidGPGS;
            if (bVar1)
            {
                pTVar2 = TableManager.Instance;
                bVar1 = pTVar2.IsBlockedFunctionControl("lobby_GPGS_LearderBoard");
                if (bVar1)
                {
                    this_00 = CommonMessageBox.Instance;
                    pTVar2 = TableManager.Instance;
                    NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
                    this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                    return;
                }
                bVar1 = EditorGameOption.IsValid_HiveModule;
                if ((bVar1) && this._JBNIPBKPCLM_k__BackingField)
                {
                    this.ClickGPGS();
                    return;
                }
            }
            return;
        }


        public void Init()
        {
            bool bVar1;
            Transform pTVar2;
            UIButton pUVar3;
            GameObject BGPFPBHEKJL;
            List<EventDelegate> pLVar6;

            pTVar2 = this.transform;
            pUVar3 = pTVar2.GetComponent<UIButton>();
            bVar1 = this.IsValidGPGS;
            UtilityClass.SetActiveSafe(pUVar3.gameObject, bVar1);
            bVar1 = this.IsValidGPGS;
            if (!(bVar1))
            {
                return;
            }
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box");
            BGPFPBHEKJL = pTVar2.gameObject;
            this.LFBCJKKPJGL = BGPFPBHEKJL;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            pLVar6 = pUVar3.onClick;
            EventDelegate.Set(pLVar6, this.ClickGPGS);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box/Btn_1");
            pUVar3 = pTVar2.GetComponent<UIButton>();
            pLVar6 = pUVar3.onClick;
            EventDelegate.Set(pLVar6, this.ClickGPGS_LearderBoard);
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Box/Btn_2");
            pUVar3 = pTVar2.GetComponent<UIButton>();
            pLVar6 = pUVar3.onClick;
            EventDelegate.Set(pLVar6, this.ClickGPGS_Achievement);
            return;
        }

        public void ClickGPGS()
        {
            bool bVar1;
            TableManager pTVar2;
            CommonMessageBox this_00;
            string NIALLLEJJJA;
            GameObject pGVar3;

            bVar1 = this.IsValidGPGS;
            if ((bVar1) && EditorGameOption.IsValid_HiveModule)
            {
                pTVar2 = TableManager.Instance;
                bVar1 = pTVar2.IsBlockedFunctionControl("lobby_GPGS");
                if (bVar1)
                {
                    this_00 = CommonMessageBox.Instance;
                    pTVar2 = TableManager.Instance;
                    NIALLLEJJJA = pTVar2.GetDescription("common_msg0052");
                    this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                    return;
                }
                pGVar3 = this.LFBCJKKPJGL;
                UtilityClass.SetActiveSafe(pGVar3, false);
                bVar1 = this._JBNIPBKPCLM_k__BackingField;
                this._JBNIPBKPCLM_k__BackingField = !bVar1;
                if ((bVar1) == (false))
                {
                    pGVar3 = this.LFBCJKKPJGL;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                    return;
                }
            }
            return;
        }

    }

    public class Boost_Exp : MonoBehaviour
    {
        public bool _MPDDKINAHAG_k__BackingField;
        private UIButton AFLAPIBNIEB;
        private UILabel DFFBJPFIEDJ;
        private UISprite KHMNBGHIMDF;
        private IconOrder PJJLJMCNPNN;
        private UILabel OKECODHKCIO;

        public void Init(Action OHCCBEDEIME)
        {
            bool bVar1;
            UserInfo this_01;
            GameObject BGPFPBHEKJL;
            UIButton pUVar2;
            Transform pTVar3;
            TweenScale pUVar4;
            TableManager pTVar5;
            UILabel pUVar6;
            string LNENGBAHBKI;
            UISprite pUVar7;
            List<EventDelegate> GKMEFHBPPKM;

            var onCloseMenus = OHCCBEDEIME;
            this_01 = UserInfo.Instance;
            bVar1 = this_01.IsDoingVisit();
            if (bVar1)
            {
                BGPFPBHEKJL = this.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            }
            pUVar2 = this.GetComponent<UIButton>();
            this.AFLAPIBNIEB = pUVar2;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Box_Event");
            pUVar4 = pTVar3.GetComponent<TweenScale>();
            var ts = pUVar4;
            GKMEFHBPPKM = this.AFLAPIBNIEB.onClick;
            EventDelegate.Set(GKMEFHBPPKM, () =>
            {
                GameObject this_00;
                TweenScale this_01;
                List<EventDelegate> pLVar2;

                this_01 = ts;
                if ((this._MPDDKINAHAG_k__BackingField) == (false))
                {
                    this_00 = this_01.gameObject;
                    this_00.SetActive(true);
                    ts.PlayForward();
                    pLVar2 = ts.onFinished;
                    pLVar2.Clear();
                    onCloseMenus.Invoke();
                }
                else
                {
                    this_01.PlayReverse();
                    pLVar2 = ts.onFinished;
                    EventDelegate.Set(pLVar2, () =>
                    {
                        GameObject this_00;
                        this_00 = ts.gameObject;
                        this_00.SetActive((this._MPDDKINAHAG_k__BackingField) != (false));
                        return;
                    });
                }
                this._MPDDKINAHAG_k__BackingField = !this._MPDDKINAHAG_k__BackingField;
                return;
            });
            pTVar5 = TableManager.Instance;
            pTVar5.GetDescription("exp_boost_04");
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Box_Event/Label_Description");
            pUVar6 = pTVar3.GetComponent<UILabel>();
            this.OKECODHKCIO = pUVar6;
            pTVar5 = TableManager.Instance;
            LNENGBAHBKI = pTVar5.GetDescription("exp_boost_04");
            pUVar6.text = LNENGBAHBKI;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Label");
            pUVar6 = pTVar3.GetComponent<UILabel>();
            this.DFFBJPFIEDJ = pUVar6;
            pTVar3 = this.transform;
            pTVar3 = pTVar3.Find("Box_Event");
            pUVar7 = pTVar3.GetComponent<UISprite>();
            this.KHMNBGHIMDF = pUVar7;
            pUVar7 = this.GetComponent<UISprite>();
            UIUtilityClass.SetTextImageSprite(pUVar7);
            pUVar7 = this.KHMNBGHIMDF;
            var VVar9 = this.OKECODHKCIO.printedSize;
            pUVar7.height = ((int)VVar9.y) + (0x32);
            pTVar3 = this.transform;
            var pUVar4_1 = pTVar3.GetComponent<UI_Lobby_RightButtons.IconOrder>();
            this.PJJLJMCNPNN = pUVar4_1;
            return;
        }

        public void SetData(List<UserBoosterObj> KNKPPNNFKLB)
        {
            bool bVar1;
            UserInfo this_00;
            DateTime DVar3;
            DateTime t1;
            GameObject pGVar4;
            string pSVar6;
            TableManager this_01;
            long iVar7;
            IconOrder pUVar8;
            UILabel this_02;
            double dVar9;
            UserBoosterObj GStack_70;
            TimeSpan TStack_58;

            if ((KNKPPNNFKLB) != (null))
            {
                this_00 = UserInfo.Instance;
                bVar1 = this_00.IsDoingVisit();
                if ((!(bVar1)) && KNKPPNNFKLB.Count > 0)
                {
                    GStack_70 = KNKPPNNFKLB[0];
                    DVar3 = ServerTimeInfo.TempGetServerTime();
                    bVar1 = GStack_70.mStart_time <= DVar3;
                    if (bVar1)
                    {
                        t1 = ServerTimeInfo.TempGetServerTime();
                        GStack_70 = KNKPPNNFKLB[0];
                        DVar3 = GStack_70.mEnd_time;
                        bVar1 = t1 <= DVar3;
                        if (bVar1)
                        {
                            pGVar4 = this.gameObject;
                            UtilityClass.SetActiveSafe(pGVar4, true);
                            GStack_70 = KNKPPNNFKLB[0];
                            DVar3 = ServerTimeInfo.TempGetServerTime();
                            TStack_58 = GStack_70.mEnd_time - DVar3;
                            dVar9 = Inlined.FUN_00fafc6c(TStack_58);
                            this_02 = this.DFFBJPFIEDJ;
                            if ((24.0) <= (dVar9))
                            {
                                this_01 = TableManager.Instance;
                                pSVar6 = this_01.GetDescription("shop0017");
                                var uStack_70 = Inlined.FUN_00fafb4c(TStack_58);
                                pSVar6 = UtilityClass.StrFormat(pSVar6, uStack_70);
                            }
                            else
                            {
                                var uStack_70 = Inlined.FUN_00fafb78(TStack_58);
                                var uStack_74 = Inlined.FUN_00fafbc0(TStack_58);
                                var uStack_78 = Inlined.FUN_00fafc08(TStack_58);
                                pSVar6 = UtilityClass.StrFormat("{0:D2}:{1:D2}:{2:D2}", uStack_70, uStack_74, uStack_78);
                            }
                            this_02.text = pSVar6;
                            pUVar8 = this.PJJLJMCNPNN;
                            if ((pUVar8) != (null))
                            {
                                iVar7 = Inlined.FUN_00fafb44(TStack_58);
                                pUVar8.mIconValue.mRemainTime = iVar7;
                                return;
                            }
                        }
                    }
                }
            }
            pGVar4 = this.gameObject;
            UtilityClass.SetActiveSafe(pGVar4, false);
            return;
        }

        public void ClickButton()
        {
            List<EventDelegate> GKMEFHBPPKM;

            GKMEFHBPPKM = this.AFLAPIBNIEB.onClick;
            EventDelegate.Execute(GKMEFHBPPKM);
            return;
        }
    }

    public class IconOrder : MonoBehaviour
    {
        public GameDefine.LobbyIconOrder mIconValue;
    }

    public class GuardianMission : MonoBehaviour
    {
        private GameObject PNCCOKDMHEJ;
        private UILabel INEJCLDLMMF;
        private UISprite ADPGKHJFOIO;
        private GameObject EIHBECNPLHF;
        private IconOrder PJJLJMCNPNN;
        private WaitForSeconds MGKEPHIOJBG;

        public void Init(UI_Lobby_RightButtons LKBLDNIFNCF, Action OHCCBEDEIME)
        {
            bool bVar1;
            UserInfo pUVar2;
            GameInfo this_01;
            TableManager pTVar3;
            GameObject pGVar4;
            Transform pTVar5;
            UISprite this_02;
            UILabel pUVar6;
            string LNENGBAHBKI;
            UIButton pUVar7;
            NetworkManager this_04;
            HttpData_GetGuardianMissionInfo BMNGCPCMGPJ;
            List<EventDelegate> GKMEFHBPPKM;
            GameTableDataStr GVar9;

            var onCloseMenus = OHCCBEDEIME;
            pUVar2 = UserInfo.Instance;
            bVar1 = pUVar2.IsDoingVisit();
            if (!(bVar1))
            {
                this_01 = GameInfo.Instance;
                pTVar3 = TableManager.Instance;
                GVar9 = pTVar3.GetGameInfo(0xc3690, 0);
                bVar1 = this_01.IsClearedStage(GVar9.mValue01, true);
                if (!bVar1)
                {
                    pGVar4 = this.gameObject;
                    pGVar4.SetActive(false);
                }
            } 
            else
            {
                pGVar4 = this.gameObject;
                pGVar4.SetActive(false);
            }
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("Background");
            this_02 = pTVar5.GetComponent<UISprite>();
            this.ADPGKHJFOIO = this_02;
            this_02.spriteName = String.Empty;
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("Label");
            pUVar6 = pTVar5.GetComponent<UILabel>();
            pTVar3 = TableManager.Instance;
            LNENGBAHBKI = pTVar3.GetDescription("lobby_0034");
            pUVar6.text = LNENGBAHBKI;
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("Remain");
            pGVar4 = pTVar5.gameObject;
            this.PNCCOKDMHEJ = pGVar4;
            pGVar4.SetActive(false);
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("Remain/Label_Time");
            pUVar6 = pTVar5.GetComponent<UILabel>();
            this.INEJCLDLMMF = pUVar6;
            pTVar5 = this.transform;
            pTVar5 = pTVar5.Find("Badge");
            pGVar4 = pTVar5.gameObject;
            this.EIHBECNPLHF = pGVar4;
            pGVar4.SetActive(false);
            pUVar2 = UserInfo.Instance;
            bVar1 = pUVar2.IsDoingVisit();
            if (!(bVar1))
            {
                pUVar7 = this.GetComponent<UIButton>();
                GKMEFHBPPKM = pUVar7.onClick;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    NetworkManager this_00;
                    HttpData_GetGuardianMissionInfo BMNGCPCMGPJ;

                    this_00 = NetworkManager.Instance;
                    BMNGCPCMGPJ = new();
                    this_00.SendPacket<HttpData_GetGuardianMissionInfo>(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
                    {
                        UserInfo this_00;
                        UIManager this_01;

                        this_00 = UserInfo.Instance;
                        this_00.ParseGuardianMissionInfo(KPKFOPLHEJN);
                        this_01 = UIManager.Instance;
                        this_01.CreateSubUI(UIManager.eSUB_UI.UI_Popup_Event_Char);
                        return;
                    }, false);
                    onCloseMenus.Invoke();
                    return;
                });
                this_04 = NetworkManager.Instance;
                BMNGCPCMGPJ = new();
                this_04.SendPacket<HttpData_GetGuardianMissionInfo>(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
                {
                    UserInfo this_00;
                    GameObject BGPFPBHEKJL;

                    this_00 = UserInfo.Instance;
                    this_00.ParseGuardianMissionInfo(KPKFOPLHEJN);
                    if (this != null)
                    {
                        BGPFPBHEKJL = this.gameObject;
                        UtilityClass.SetActiveSafe(BGPFPBHEKJL, true);
                    }
                    return;
                }, false);
            }
            pTVar5 = this.transform;
            var pUVar7_1 = pTVar5.GetComponent<IconOrder>();
            this.PJJLJMCNPNN = pUVar7_1;
            return;
        }

        public void RefreshBadge()
        {
            bool bVar1;
            int iVar2;
            UserInfo pUVar3;
            GameInfo this_00;
            TableManager pTVar4;
            GameObject BGPFPBHEKJL;
            UserInfo pPVar5;
            UISprite pUVar7;
            GameObject x;
            GameTableDataStr GVar8;
            GuardianMissionRewardStr GStack_78;

            pUVar3 = UserInfo.Instance;
            bVar1 = pUVar3.IsDoingVisit();
            if (!(bVar1))
            {
                this_00 = GameInfo.Instance;
                pTVar4 = TableManager.Instance;
                GVar8 = pTVar4.GetGameInfo(0xc3690, 0);
                bVar1 = this_00.IsClearedStage(GVar8.mValue01, true);
                if (!bVar1)
                {
                    BGPFPBHEKJL = this.gameObject;
                    UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                }
            }
            else
            {
                BGPFPBHEKJL = this.gameObject;
                UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            }
            pUVar7 = this.ADPGKHJFOIO;
            bVar1 = pUVar7 != null;
            if (bVar1)
            {
                pUVar7 = this.ADPGKHJFOIO;
                pTVar4 = TableManager.Instance;
                pPVar5 = UserInfo.Instance;
                GStack_78 = pTVar4.GetGuardianMissionReward(pPVar5.mGuardianMissionInfo.mRewardID);
                pUVar7.spriteName = GStack_78.mIconRes;
            }
            pUVar3 = UserInfo.Instance;
            iVar2 = pUVar3.GetCountGuardianMissionReward();
            x = this.EIHBECNPLHF;
            bVar1 = x != null;
            if (bVar1)
            {
                this.EIHBECNPLHF.SetActive((0) < (iVar2));
                iVar2 = LocalPlayerData.GetInt(LocalPlayerData.Type.GUARDIAN_MISSION_SET_ID);
                pPVar5 = UserInfo.Instance;
                if (((iVar2) != (0)) && ((iVar2) != (pPVar5.mGuardianMissionInfo.mSetID)))
                {
                    pPVar5 = UserInfo.Instance;
                    if ((pPVar5.mGuardianMissionInfo.mMissions) != (null))
                    {
                        this.EIHBECNPLHF.SetActive(true);
                        pPVar5 = UserInfo.Instance;
                        iVar2 = pPVar5.mGuardianMissionInfo.mSetID;
                        LocalPlayerData.SetData_3(LocalPlayerData.Type.GUARDIAN_MISSION_SET_ID, iVar2);
                    }
                }
            }
            return;
        }

        public void RefreshRemainTime()
        {
            bool bVar1;
            GameObject this_00;
            GameObject x;

            this_00 = this.gameObject;
            bVar1 = this_00.activeSelf;
            if (bVar1)
            {
                x = this.PNCCOKDMHEJ;
                bVar1 = x == null;
                if (!(bVar1))
                {
                    var pPVar2 = UserInfo.Instance;
                    var POLJIIDCPPP = (pPVar2.mGuardianMissionInfo).mRemainTime;
                    var d1 = ServerTimeInfo.GetTimeStamp(POLJIIDCPPP, true);
                    var d2 = ServerTimeInfo.GetServerCurrentTime(true);
                    var stack08 = d1 - d2;
                    var iVar1 = Inlined.FUN_00fafb4c(stack08);
                    if (iVar1 != 0 || stack08.Ticks <= 0)
                    {
                        PNCCOKDMHEJ.SetActive(false);
                        StopCoroutine(this.UpdateRemainTime());
                    }
                    else
                    {
                        PNCCOKDMHEJ.SetActive(true);
                        StartCoroutine(this.UpdateRemainTime());
                    }
                    return;
                }
            }
            return;
        }

        public IEnumerator UpdateRemainTime()
        {
            int DKPPOLODFOJ = 0;
            object HNDLHAEMIJF = null;

            UserInfo pPVar1;
            DateTime d1;
            DateTime d2;
            string LNENGBAHBKI;
            NetworkManager this_00;
            HttpData_GetGuardianMissionInfo BMNGCPCMGPJ;
            long iVar2;
            WaitForSeconds pWVar3;
            UILabel this_02;
            IconOrder pUVar4;
            double dVar5;
            TimeSpan TStack_48;

            bool BLOJAADLLBK = false;

            while (true)
            {
                if ((DKPPOLODFOJ) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    if ((BLOJAADLLBK) != (false))
                    {
                        yield break;
                    }
                }
                else
                {
                    if ((DKPPOLODFOJ) != (0))
                    {
                        yield break;
                    }
                    BLOJAADLLBK = false;
                    DKPPOLODFOJ = -(1);
                }
                pPVar1 = UserInfo.Instance;
                var POLJIIDCPPP = pPVar1.mGuardianMissionInfo.mRemainTime;
                d1 = ServerTimeInfo.GetTimeStamp(POLJIIDCPPP, true);
                d2 = ServerTimeInfo.GetServerCurrentTime(true);
                TStack_48 = d1 - d2;
                dVar5 = TStack_48.Ticks;
                if ((dVar5) <= 0)
                {
                    BLOJAADLLBK = true;
                    INEJCLDLMMF.text = String.Empty;
                    this_00 = NetworkManager.Instance;
                    BMNGCPCMGPJ = new();
                    this_00.SendPacket<HttpData_GetGuardianMissionInfo>(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
                    {
                        Inlined.FUN_01a46434(this, KPKFOPLHEJN);
                        return;
                    }, false);
                }
                else
                {
                    this_02 = INEJCLDLMMF;
                    var uStack_4c = Inlined.FUN_00fafb78(TStack_48);
                    var uStack_50 = Inlined.FUN_00fafbc0(TStack_48);
                    var uStack_54 = Inlined.FUN_00fafc08(TStack_48);
                    LNENGBAHBKI = UtilityClass.StrFormat("{0:D2}:{1:D2}:{2:D2}", uStack_4c, uStack_50, uStack_54);
                    this_02.text = LNENGBAHBKI;
                }
                pUVar4 = PJJLJMCNPNN;
                iVar2 = Inlined.FUN_00fafb44(TStack_48);
                pUVar4.mIconValue.mRemainTime = iVar2;
                pWVar3 = MGKEPHIOJBG;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar3;
                yield return HNDLHAEMIJF; continue;
            }
        }
    }


    public class WorldBossAttack : MonoBehaviour
    {
        private UILabel INEJCLDLMMF;
        private UISprite ADPGKHJFOIO;
        private GameObject EIHBECNPLHF;
        private IconOrder PJJLJMCNPNN;
        private WaitForSeconds MGKEPHIOJBG;
        private List<GameObject> DMMFELOBPHN;

        public WorldBossAttack()
        {
            this.MGKEPHIOJBG = new(1.0f);
            this.DMMFELOBPHN = new();
        }

        public void Init(UI_Lobby_RightButtons LKBLDNIFNCF, Action OHCCBEDEIME)
        {
            bool bVar1;
            UserInfo pUVar2;
            GameObject pGVar3;
            Transform pTVar4;
            UISprite pUVar5;
            string pSVar6;
            UILabel pUVar7;
            TableManager this_01;
            GameObject pDVar8;
            UIButton pUVar9;
            List<EventDelegate> GKMEFHBPPKM;
            List<GameObject> pLVar10;
            int local_44;
            
            var onCloseMenus = OHCCBEDEIME;
            pUVar2 = UserInfo.Instance;
            bVar1 = pUVar2.IsDoingVisit();
            if (bVar1)
            {
                pGVar3 = this.gameObject;
                pGVar3.SetActive(false);
            }
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Background");
            pUVar5 = pTVar4.GetComponent<UISprite>();
            this.ADPGKHJFOIO = pUVar5;
            pUVar5.spriteName = String.Empty;
            local_44 = UnityEngine.Random.Range(1, 4);
            pUVar5 = this.ADPGKHJFOIO;
            pSVar6 = UtilityClass.StrFormat("ui_icon_lobby_boss0{0}", local_44);
            pUVar5.spriteName = pSVar6;
            pUVar5 = this.ADPGKHJFOIO;
            pUVar5.MakePixelPerfect();
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Label");
            pUVar7 = pTVar4.GetComponent<UILabel>();
            this_01 = TableManager.Instance;
            pSVar6 = this_01.GetDescription("worldboss_attack_0002_1");
            pUVar7.text = pSVar6;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Label_Time");
            pUVar7 = pTVar4.GetComponent<UILabel>();
            this.INEJCLDLMMF = pUVar7;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Badge");
            pGVar3 = pTVar4.gameObject;
            this.EIHBECNPLHF = pGVar3;
            pGVar3.SetActive(false);
            pLVar10 = this.DMMFELOBPHN;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("fx");
            pDVar8 = pTVar4.gameObject;
            pLVar10.Add(pDVar8);
            pLVar10 = this.DMMFELOBPHN;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("fx2");
            pDVar8 = pTVar4.gameObject;
            pLVar10.Add(pDVar8);
            pLVar10 = this.DMMFELOBPHN;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Fx3");
            pDVar8 = pTVar4.gameObject;
            pLVar10.Add(pDVar8);
            pLVar10 = this.DMMFELOBPHN;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("Fx3 (1)");
            pDVar8 = pTVar4.gameObject;
            pLVar10.Add(pDVar8);
            pUVar2 = UserInfo.Instance;
            bVar1 = pUVar2.IsDoingVisit();
            if (!(bVar1))
            {
                pUVar9 = this.GetComponent<UIButton>();
                GKMEFHBPPKM = pUVar9.onClick;
                EventDelegate.Set(GKMEFHBPPKM, () =>
                {
                    bool bVar2;
                    UIManager this_01;
                    NetworkManager this_02;
                    HttpData_GetWorldBossAttackMain BMNGCPCMGPJ;

                    this_01 = UIManager.Instance;
                    var x = this_01.GetCurrentMainUI();
                    var ui_lobby = x as UI_Lobby;
                    bVar2 = x == null;
                    if (bVar2)
                    {
                        return;
                    }
                    this_02 = NetworkManager.Instance;
                    BMNGCPCMGPJ = new();
                    if ((this_02) != (null))
                    {
                        this_02.SendPacket<HttpData_GetWorldBossAttackMain>(BMNGCPCMGPJ, (KPKFOPLHEJN) =>
                        {
                            WorldBossAttackManager pAVar1;
                            pAVar1 = WorldBossAttackManager.Instance;
                            pAVar1.mDicWorldBossAttackMainRecv = KPKFOPLHEJN;
                            pAVar1 = WorldBossAttackManager.Instance;
                            pAVar1.mVisit = false;
                            ui_lobby.ClickChapter(GameDefine.ChapterType.World_Boss_Attack, false, true);
                            return;
                        }, true);
                        if ((onCloseMenus) != (null))
                        {
                            onCloseMenus.Invoke();
                            return;
                        }
                    }
                });
            }
            return;
        }

        public void RefreshBadge()
        {
            bool bVar1;
            int iVar2;
            UserInfo pUVar3;
            GameInfo this_00;
            TableManager this_01;
            GameObject pGVar4;
            WorldBossAttackManager pWVar5;
            string LNENGBAHBKI;
            UISprite pUVar7;
            GameObject x;
            GameTableDataStr GVar8;
            int iStack_94;
            WorldBossAttackManager.WorldBossAttackSeasonObj WStack_90;

            pUVar3 = UserInfo.Instance;
            bVar1 = pUVar3.IsDoingVisit();
            if (!(bVar1))
            {
                this_00 = GameInfo.Instance;
                this_01 = TableManager.Instance;
                GVar8 = this_01.GetGameInfo(0xc3690, 0);
                bVar1 = this_00.IsClearedStage(GVar8.mValue01, true);
                if (!bVar1)
                {
                    pGVar4 = this.gameObject;
                    UtilityClass.SetActiveSafe(pGVar4, false);
                }
            }
            else
            {
                pGVar4 = this.gameObject;
                UtilityClass.SetActiveSafe(pGVar4, false);
            }
            pUVar7 = this.ADPGKHJFOIO;
            bVar1 = pUVar7 != null;
            if (bVar1)
            {
                pWVar5 = WorldBossAttackManager.Instance;
                WStack_90 = pWVar5.mWorldBossAttackSeasonObj;
                pUVar7 = this.ADPGKHJFOIO;
                iStack_94 = (WStack_90.mBossID) % (100);
                LNENGBAHBKI = UtilityClass.StrFormat("ui_icon_lobby_boss0{0}", iStack_94);
                pUVar7.spriteName = LNENGBAHBKI;
                pUVar7 = this.ADPGKHJFOIO;
                pUVar7.MakePixelPerfect();
            }
            x = this.EIHBECNPLHF;
            bVar1 = x != null;
            if (bVar1)
            {
                pGVar4 = this.EIHBECNPLHF;
                pWVar5 = WorldBossAttackManager.Instance;
                WStack_90 = pWVar5.mWorldBossAttackSeasonObj;
                if ((WStack_90.mCurrentStep) == WorldBossAttackManager.eSTATE.SEASON)
                {
                    pUVar3 = UserInfo.Instance;
                    iVar2 = pUVar3.GetGoodsCount(GameDefine.EGAME_GOODS_TYPE.DIMENSION_ENERGY_ATTACK);
                    bVar1 = (0) < (iVar2);
                }
                else
                {
                    bVar1 = false;
                }
                pGVar4.SetActive(bVar1);
            }
            return;
        }

        public void RefreshRemainTime()
        {
            bool bVar2;
            int iVar3;
            GameObject this_00;
            UIManager this_01;
            UI_Lobby this_02;
            WorldBossAttackManager this_03;
            DateTime d1;
            DateTime d2;
            UILabel pUVar4;
            double dVar5;
            WorldBossAttackManager.WorldBossAttackSeasonObj WStack_88;
            TimeSpan TStack_38;

            this_00 = this.gameObject;
            bVar2 = this_00.activeSelf;
            if (!(bVar2))
            {
                return;
            }
            pUVar4 = this.INEJCLDLMMF;
            bVar2 = pUVar4 == null;
            if (bVar2)
            {
                return;
            }
            this_01 = UIManager.Instance;
            this_02 = this_01.GetCurrentMainUI() as UI_Lobby;
            bVar2 = this_02 != null;
            if (bVar2)
            {
                iVar3 = this_02.PageIndex;
                if ((iVar3) == (2))
                {
                    return;
                }
            }
            this_03 = WorldBossAttackManager.Instance;
            WStack_88 = this_03.mWorldBossAttackSeasonObj;
            d1 = ServerTimeInfo.TempTimestampToDateTime(WStack_88.mEndTime);
            d2 = ServerTimeInfo.GetServerCurrentTime(true);
            TStack_38 = d1 - d2;
            dVar5 = TStack_38.Ticks;
            pUVar4 = this.INEJCLDLMMF;
            if ((pUVar4) != (null))
            {
                if ((dVar5) <= (0.0))
                {
                    pUVar4.enabled = false;
                    this.StopCoroutine("UpdateRemainTime");
                }
                else
                {
                    pUVar4.enabled = true;
                    this.StartCoroutine("UpdateRemainTime");
                }
                return;
            }
        }

        public void OpenWorldBossAttack()
        {
            int iVar1;
            WorldBossAttackManager this_00;
            GameObject pDVar2;
            GameObject pGVar3;
            int iVar4;
            WorldBossAttackManager.WorldBossAttackSeasonObj WStack_90;

            this_00 = WorldBossAttackManager.Instance;
            WStack_90 = this_00.mWorldBossAttackSeasonObj;
            if ((WStack_90.mCurrentStep) == WorldBossAttackManager.eSTATE.SEASON)
            {
                iVar4 = 0;
                while (true)
                {
                    iVar1 = this.DMMFELOBPHN.Count;
                    if ((iVar1) <= (iVar4))
                    {
                        break;
                    }
                    pDVar2 = this.DMMFELOBPHN[iVar4];
                    pGVar3 = pDVar2.gameObject;
                    pGVar3.SetActive(true);
                    iVar4 = (iVar4) + (1);
                }
                pGVar3 = this.gameObject;
                UtilityClass.SetActiveSafe(pGVar3, true);
                this.RefreshRemainTime();
            }
            else
            {
                if (WStack_90.mCurrentStep == WorldBossAttackManager.eSTATE.BOSS_DIE || WStack_90.mCurrentStep == WorldBossAttackManager.eSTATE.SEASON_POST)
                {
                    iVar4 = 0;
                    while (true)
                    {
                        iVar1 = this.DMMFELOBPHN.Count;
                        if ((iVar1) <= (iVar4))
                        {
                            break;
                        }
                        pDVar2 = this.DMMFELOBPHN[iVar4];
                        pGVar3 = pDVar2.gameObject;
                        pGVar3.SetActive(false);
                        iVar4 = (iVar4) + (1);
                    }
                    pGVar3 = this.gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, true);
                }
                else
                {
                    pGVar3 = this.gameObject;
                    UtilityClass.SetActiveSafe(pGVar3, false);
                }
            }
            this.RefreshBadge();
            return;
        }

        public IEnumerator UpdateRemainTime()
        {
            int DKPPOLODFOJ = 0;
            object HNDLHAEMIJF = null;

            int iVar2;
            WorldBossAttackManager pWVar3;
            DateTime d1;
            DateTime d2;
            string LNENGBAHBKI;
            NetworkManager this_00;
            HttpData_SetRefreshServerInfo BMNGCPCMGPJ;
            WaitForSeconds pWVar4;
            WorldBossAttack object_00;
            UILabel this_02;
            double dVar5;
            TimeSpan TStack_48;

            bool BLOJAADLLBK = false;

            while (true)
            {
                object_00 = this;
                if ((DKPPOLODFOJ) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    if ((BLOJAADLLBK) != (false))
                    {
                        yield break;
                    }
                }
                else
                {
                    if ((DKPPOLODFOJ) != (0))
                    {
                        yield break;
                    }
                    BLOJAADLLBK = false;
                    DKPPOLODFOJ = -(1);
                }
                pWVar3 = WorldBossAttackManager.Instance;
                var WStack_98 = pWVar3.mWorldBossAttackSeasonObj;
                if ((WStack_98.mCurrentStep) == WorldBossAttackManager.eSTATE.SEASON_POST)
                {
                    pWVar3 = WorldBossAttackManager.Instance;
                    WStack_98 = pWVar3.mWorldBossAttackSeasonObj;
                    WStack_98.mEndTime = WStack_98.mIconTime;
                }
                else
                {
                    pWVar3 = WorldBossAttackManager.Instance;
                    WStack_98 = pWVar3.mWorldBossAttackSeasonObj;
                }
                d1 = ServerTimeInfo.TempTimestampToDateTime(WStack_98.mEndTime);
                d2 = ServerTimeInfo.GetServerCurrentTime(true);
                TStack_48 = d1 - d2;
                dVar5 = TStack_48.Ticks;
                if ((dVar5) <= (0.0))
                {
                    BLOJAADLLBK = true;
                    object_00.INEJCLDLMMF.text = String.Empty;
                    this_00 = NetworkManager.Instance;
                    BMNGCPCMGPJ = new();
                    this_00.SendPacket<HttpData_SetRefreshServerInfo>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
                    {
                        bool bVar2;
                        object pUVar3;
                        GameObject BGPFPBHEKJL;
                        WorldBossAttackManager this_00;
                        Dictionary<string, object> KPKFOPLHEJN_00;
                        WorldBossAttackManager.WorldBossAttackSeasonObj WStack_90;

                        bVar2 = KPKFOPLHEJN.ContainsKey("world_boss_attack_info");
                        if (!(bVar2))
                        {
                            return;
                        }
                        pUVar3 = KPKFOPLHEJN["world_boss_attack_info"];
                        var uVar5 = pUVar3.Equals(null);
                        if (uVar5)
                        {
                            BGPFPBHEKJL = this.gameObject;
                            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
                            return;
                        }
                        this_00 = WorldBossAttackManager.Instance;
                        KPKFOPLHEJN_00 = KPKFOPLHEJN["world_boss_attack_info"] as Dictionary<string, object>;
                        WStack_90 = this_00.ParseWorldBossAttackSeasonObj(KPKFOPLHEJN_00);
                        return;
                    }, false);
                }
                else
                {
                    this_02 = object_00.INEJCLDLMMF;
                    iVar2 = Inlined.FUN_00fafb4c(TStack_48);
                    var WStack_98_00 = Inlined.FUN_00fafb78(TStack_48) + ((iVar2) * 24);
                    var uStack_9c = Inlined.FUN_00fafbc0(TStack_48);
                    var uStack_a0 = Inlined.FUN_00fafc08(TStack_48);
                    LNENGBAHBKI = UtilityClass.StrFormat_2("{0:D2}:{1:D2}:{2:D2}", WStack_98_00, uStack_9c, uStack_a0);
                    this_02.text = LNENGBAHBKI;
                }
                pWVar4 = object_00.MGKEPHIOJBG;
                DKPPOLODFOJ = 1;
                HNDLHAEMIJF = pWVar4;
                yield return HNDLHAEMIJF; continue;
            }
        }
    }

    public void Update()
    {
        UserInfo pUVar1;
        List<GmsHotTimeEventObj> pLVar2;
        List<GameDefine.UserBoosterObj> pMVar3;
        Hot_Exp this_00;
        Hot_Gold this_01;
        Hot_Shoe this_02;
        Hot_Equip this_03;
        Boost_Exp this_04;

        this_00 = this.KKGEPOLCFKJ;
        pUVar1 = UserInfo.Instance;
        pLVar2 = pUVar1.GetGmsHotTimeEvents(GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.EXP);
        this_00.SetData(pLVar2);
        this_01 = this.NGFGHGDEHAJ;
        pUVar1 = UserInfo.Instance;
        pLVar2 = pUVar1.GetGmsHotTimeEvents(GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.GOLD);
        this_01.SetData(pLVar2);
        this_02 = this.GAEECLNIAMC;
        pUVar1 = UserInfo.Instance;
        pLVar2 = pUVar1.GetGmsHotTimeEvents(GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.FREE_STAMINA);
        this_02.SetData(pLVar2);
        this_03 = this.HDDKOGPNNOJ;
        pUVar1 = UserInfo.Instance;
        pLVar2 = pUVar1.GetGmsHotTimeEvents(GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.EQUIP);
        this_03.SetData(pLVar2);
        this_04 = this.EADCLNLACOJ;
        pUVar1 = UserInfo.Instance;
        pMVar3 = pUVar1.GetUserBooster(GameDefine.UserBoosterObj.eBOOST_TYPE.EXP);
        this_04.SetData(pMVar3);
        this.CheckPosition();
        return;
    }

    public void CheckPosition()
    {
        bool bVar1;
        int iVar2;
        GameObject this_00;
        GameObject pGVar3;
        int index;
        UIGrid pUVar4;
        bool uVar5;
        UIProgressBar this_01;
        int iVar6;
        float fVar7;

        index = 0;
        iVar6 = 0;
        while (true)
        {
            iVar2 = this.ODBFHJPMAAP.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            this_00 = this.ODBFHJPMAAP[index];
            bVar1 = this_00.activeSelf;
            iVar6 = (iVar6) + (bVar1 ? 1 : 0);
            index = (index) + (1);
        }
        if ((this.GMBCEGOAKKP) == (iVar6))
        {
            return;
        }
        pUVar4 = this.AIMFLHEKDOC;
        pUVar4.Reposition();
        this.GMBCEGOAKKP = iVar6;
        pGVar3 = this.NJMAPOCMEAD.gameObject;
        this_01 = this.IHNKHGMGELB.verticalScrollBar;
        fVar7 = this_01.value;
        if ((0.95f) <= (fVar7))
        {
            uVar5 = false;
        }
        else
        {
            uVar5 = (this.FOOADKAPMHP) < (iVar6);
        }
        UtilityClass.SetActiveSafe(pGVar3, uVar5);
        if ((this.FOOADKAPMHP) < (iVar6))
        {
            this.IHNKHGMGELB.disableDragIfFits = false;
        }
        else
        {
            this.MPJIMOAOEAM.value = 0.0f;
            this.IHNKHGMGELB.UpdatePosition();
            this.IHNKHGMGELB.disableDragIfFits = true;
            pGVar3 = this.NJMAPOCMEAD.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
        }
        this.SetGpgsPos();
        return;
    }

    public void ClickBoost_Exp()
    {
        this.EADCLNLACOJ.ClickButton();
        return;
    }

    public bool IsOpenedHot_Equip()
    {
        return this.HDDKOGPNNOJ._MPDDKINAHAG_k__BackingField;
    }

    public void ClickHot_Equip()
    {
        this.HDDKOGPNNOJ.ClickButton();
        return;
    }

    internal bool IsOpenBoost_Exp()
    {
        return this.EADCLNLACOJ._MPDDKINAHAG_k__BackingField;
    }

    public void ClickHot_Shoe()
    {
        this.GAEECLNIAMC.ClickButton();
        return;
    }

    public bool IsOpenedHot_Shoe()
    {
        return this.GAEECLNIAMC._MPDDKINAHAG_k__BackingField;
    }

    public void ClickHot_Gold()
    {
        this.NGFGHGDEHAJ.ClickButton();
        return;
    }

    public bool IsOpenedHot_Gold()
    {
        return this.NGFGHGDEHAJ._MPDDKINAHAG_k__BackingField;
    }

    public void ClickHot_Exp()
    {
        this.KKGEPOLCFKJ.ClickButton();
        return;
    }

    public bool IsOpenedHot_Exp()
    {
        return this.KKGEPOLCFKJ._MPDDKINAHAG_k__BackingField;
    }

    public void Init(Action OHCCBEDEIME)
    {
        bool bVar1;
        Transform pTVar2;
        UIScrollView pUVar3;
        UIProgressBar pUVar4;
        GameObject pGVar5;
        UIProgressBar pUVar6;
        UIGrid pUVar7;
        List<GameObject> pLVar8;
        Special this_02;
        SpecialLogin this_03;
        Hot_Exp this_04;
        Hot_Gold this_05;
        Hot_Shoe this_06;
        Hot_Equip this_07;
        Gpgs this_08;
        GuardianMission this_09;
        WorldBossAttack this_10;
        UILabel this_11;
        TableManager this_12;
        string LNENGBAHBKI;
        Boost_Exp this_13;
        List<EventDelegate> GKMEFHBPPKM;

        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scrollview");
        pUVar3 = pTVar2.GetComponent<UIScrollView>();
        this.IHNKHGMGELB = pUVar3;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("ProgressBar");
        pUVar4 = pTVar2.GetComponent<UIProgressBar>();
        this.MPJIMOAOEAM = pUVar4;
        bVar1 = pUVar4 == null;
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("ProgressBar");
            pGVar5 = pTVar2.gameObject;
            pUVar6 = pGVar5.AddComponent<UIProgressBar>();
            this.MPJIMOAOEAM = pUVar6;
        }
        else
        {
            pUVar6 = this.MPJIMOAOEAM;
        }
        this.IHNKHGMGELB.verticalScrollBar = pUVar6;
        this.MPJIMOAOEAM.fillDirection = UIProgressBar.FillDirection.TopToBottom;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("UI_Lobby_Group_Btn_Right_Arrow");
        this.NJMAPOCMEAD = pTVar2;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scrollview/Grid");
        var pUVar4_1 = pTVar2.GetComponent<UIGrid>();
        this.AIMFLHEKDOC = pUVar4_1;
        bVar1 = pUVar4_1 == null;
        if (bVar1)
        {
            pTVar2 = this.transform;
            pTVar2 = pTVar2.Find("Scrollview/Grid");
            pGVar5 = pTVar2.gameObject;
            pUVar7 = pGVar5.AddComponent<UIGrid>();
            this.AIMFLHEKDOC = pUVar7;
        }
        pLVar8 = this.GetChildren();
        this.ODBFHJPMAAP = pLVar8;
        this.AIMFLHEKDOC.sorting = UIGrid.Sorting.Custom;
        pUVar7 = this.AIMFLHEKDOC;
        pUVar7.onCustomSort = this.CustumSort;
        pUVar3 = this.IHNKHGMGELB;
        pUVar3.onMomentumMove = () =>
        {
            GameObject pGVar1;
            UIProgressBar pUVar2;
            float fVar3;

            pGVar1 = this.NJMAPOCMEAD.gameObject;
            pUVar2 = this.IHNKHGMGELB.verticalScrollBar;
            fVar3 = pUVar2.value;
            UtilityClass.SetActiveSafe(pGVar1, (0.01f) <= (fVar3));
            pGVar1 = this.NJMAPOCMEAD.gameObject;
            pUVar2 = this.IHNKHGMGELB.verticalScrollBar;
            fVar3 = pUVar2.value;
            UtilityClass.SetActiveSafe(pGVar1, (fVar3) < (0.95f));
            return;
        };
        this.MPJIMOAOEAM.value = 0.0f;
        this.IHNKHGMGELB.UpdatePosition();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scrollview/Grid/Btn_Special");
        pGVar5 = pTVar2.gameObject;
        this_02 = pGVar5.AddComponent<Special>();
        this.KOGOAMGJBFL = this_02;
        this_02.Init(OHCCBEDEIME);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scrollview/Grid/Btn_Special_Login");
        pGVar5 = pTVar2.gameObject;
        this_03 = pGVar5.AddComponent<SpecialLogin>();
        this.AABPGEECJJG = this_03;
        this_03.Init(OHCCBEDEIME);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scrollview/Grid/Btn_Exp");
        pGVar5 = pTVar2.gameObject;
        this_04 = pGVar5.AddComponent<Hot_Exp>();
        this.KKGEPOLCFKJ = this_04;
        this_04.Init(this, OHCCBEDEIME);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scrollview/Grid/Btn_Gold");
        pGVar5 = pTVar2.gameObject;
        this_05 = pGVar5.AddComponent<Hot_Gold>();
        this.NGFGHGDEHAJ = this_05;
        this_05.Init(this, OHCCBEDEIME);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scrollview/Grid/Btn_Shoe");
        pGVar5 = pTVar2.gameObject;
        this_06 = pGVar5.AddComponent<Hot_Shoe>();
        this.GAEECLNIAMC = this_06;
        this_06.Init(this, OHCCBEDEIME);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scrollview/Grid/Btn_Equip");
        pGVar5 = pTVar2.gameObject;
        this_07 = pGVar5.AddComponent<Hot_Equip>();
        this.HDDKOGPNNOJ = this_07;
        this_07.Init(this, OHCCBEDEIME);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Btn_Google");
        pGVar5 = pTVar2.gameObject;
        this_08 = pGVar5.AddComponent<Gpgs>();
        this.KIGADEMIMCO = this_08;
        this_08.Init();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scrollview/Grid/Btn_CharacterMission");
        pGVar5 = pTVar2.gameObject;
        this_09 = pGVar5.AddComponent<GuardianMission>();
        this.IAEBDBPKOMC = this_09;
        this_09.Init(this, OHCCBEDEIME);
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scrollview/Grid/Btn_WorldBossAttack");
        pGVar5 = pTVar2.gameObject;
        this_10 = pGVar5.AddComponent<WorldBossAttack>();
        this.HCPPFOKCELC = this_10;
        this_10.Init(this, OHCCBEDEIME);
        this.SetGpgsPos();
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scrollview/Grid/Btn_Eventdungeon");
        var pUVar4_2 = pTVar2.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar4_2.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            bool bVar1;
            TableManager pTVar2;
            CommonMessageBox this_00;
            string NIALLLEJJJA;
            UIManager this_01;

            pTVar2 = TableManager.Instance;
            bVar1 = pTVar2.IsBlockedFunctionControl("Event_Dungeon_Hide");
            if (bVar1)
            {
                return;
            }
            pTVar2 = TableManager.Instance;
            bVar1 = pTVar2.IsBlockedFunctionControl("Event_Dungeon");
            if (bVar1)
            {
                this_00 = CommonMessageBox.Instance;
                pTVar2 = TableManager.Instance;
                NIALLLEJJJA = pTVar2.GetDescription("server_msg0029");
                this_00.ShowOk(NIALLLEJJJA, string.Empty, string.Empty, null);
                return;
            }
            this_01 = UIManager.Instance;
            this_01.CreateMainUI(UIManager.eMAIN_UI.UI_Dungeon_Event);
            return;
        });
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scrollview/Grid/Btn_Eventdungeon/Label");
        this_11 = pTVar2.GetComponent<UILabel>();
        this_12 = TableManager.Instance;
        LNENGBAHBKI = this_12.GetDescription("lobby_0033");
        this_11.text = LNENGBAHBKI;
        pTVar2 = this.transform;
        pTVar2 = pTVar2.Find("Scrollview/Grid/Btn_Exp_Booster");
        pGVar5 = pTVar2.gameObject;
        this_13 = pGVar5.AddComponent<Boost_Exp>();
        this.EADCLNLACOJ = this_13;
        this_13.Init(OHCCBEDEIME);

        var index = 0;
        while (true)
        {
            if (ODBFHJPMAAP.Count <= index) break;
            var BGPFPBHEKJL = ODBFHJPMAAP[index];
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, false);
            index = index + 1;
        }
        this.SetEventDungeon();

        return;
    }

    public void SetEventDungeon()
    {
        bool bVar1;
        int iVar2;
        UserInfo this_00;
        Transform pTVar3;
        GameObject BGPFPBHEKJL;
        GameObject BGPFPBHEKJL_00;
        TableManager pTVar4;
        GameInfo this_01;
        GameDefine.GameTableDataStr GVar6;

        this_00 = UserInfo.Instance;
        bVar1 = this_00.IsDoingVisit();
        if (bVar1)
        {
            return;
        }
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Scrollview/Grid/Btn_Eventdungeon");
        BGPFPBHEKJL = pTVar3.gameObject;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Scrollview/Grid/Btn_Eventdungeon/Badge");
        BGPFPBHEKJL_00 = pTVar3.gameObject;
        pTVar4 = TableManager.Instance;
        bVar1 = pTVar4.IsBlockedFunctionControl("Event_Dungeon_Hide");
        if (bVar1)
        {
            bVar1 = false;
        }
        else
        {
            this_01 = GameInfo.Instance;
            pTVar4 = TableManager.Instance;
            GVar6 = pTVar4.GetGameInfo(0xc3691, 0);
            bVar1 = this_01.IsClearedStage(GVar6.mValue01, true);
        }
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar1);
        if ((bVar1) == (false))
        {
            bVar1 = false;
        }
        else
        {
            iVar2 = UtilityClass.GetCountAbleToEnterLimitedDungeon(GameDefine.ChapterType.Event);
            bVar1 = (0) < (iVar2);
        }
        UtilityClass.SetActiveSafe(BGPFPBHEKJL_00, bVar1);
        return;
    }

    public bool HasSpecialMissionReward()
    {
        bool bVar1;
        bVar1 = this.KOGOAMGJBFL.HasReward();
        return bVar1;
    }

    public void Refresh()
    {
        bool bVar1;
        Special x;
        SpecialLogin x_00;
        GuardianMission x_01;

        x = this.KOGOAMGJBFL;
        bVar1 = x != null;
        if (bVar1)
        {
            this.KOGOAMGJBFL.RefreshBadge();
            this.KOGOAMGJBFL.CheckAllClear();
        }
        x_00 = this.AABPGEECJJG;
        bVar1 = x_00 != null;
        if (bVar1)
        {
            this.AABPGEECJJG.RefreshBadge();
        }
        x_01 = this.IAEBDBPKOMC;
        bVar1 = x_01 != null;
        if (bVar1)
        {
            this.IAEBDBPKOMC.RefreshBadge();
        }
        bVar1 = this.isActiveAndEnabled;
        if (bVar1)
        {
            this.IAEBDBPKOMC.RefreshRemainTime();
        }
        this.RepositionIcon();
        return;
    }

    public void ClickGpgs()
    {
        bool bVar1;

        bVar1 = this.KIGADEMIMCO.IsValidGPGS;
        if (bVar1)
        {
            if ((this.KIGADEMIMCO._JBNIPBKPCLM_k__BackingField) != (false))
            {
                this.KIGADEMIMCO.ClickGPGS();
                return;
            }
        }
        return;
    }

    public void RePositionProgressBar()
    {
        bool bVar1;
        GameObject pGVar2;
        Transform pTVar3;

        pGVar2 = this.gameObject;
        bVar1 = pGVar2.activeSelf;
        if (bVar1)
        {
            pGVar2 = this.gameObject;
            pTVar3 = pGVar2.transform;
            pTVar3 = pTVar3.parent;
            pGVar2 = pTVar3.gameObject;
            bVar1 = pGVar2.activeSelf;
            if (bVar1)
            {
                this.StartCoroutine("UpdateProgressBar");
                return;
            }
        }
        return;
    }

    public int CustumSort(Transform ALCGNKCIFDK, Transform CIKACIDGOHK)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        bool bVar4;
        bool bVar5;
        int uVar6;
        IconOrder pUVar7;
        IconOrder pUVar8;
        long lVar9;
        long lVar10;

        pUVar7 = ALCGNKCIFDK.GetComponent<IconOrder>();
        pUVar8 = CIKACIDGOHK.GetComponent<IconOrder>();
        if ((pUVar7.mIconValue.mUsePurchase) == false)
        {
            if (pUVar8.mIconValue.mUsePurchase == false)
            {
                return 1;
            }
        }
        if ((pUVar8.mIconValue.mUsePurchase) == false)
        {
            return -(1);
        }
        if ((pUVar7.mIconValue.mUsePurchase) == false)
        {
            if (pUVar8.mIconValue.mUsePurchase == false)
                return 1;
        }
        if ((pUVar7.mIconValue.mUseTime) == (false))
        {
            if ((pUVar8.mIconValue.mUseTime) != (false))
            {
                return 1;
            }
            iVar1 = pUVar7.mIconValue.mIconType;
            iVar2 = pUVar8.mIconValue.mIconType;
            if ((iVar1) < (iVar2))
            {
                return -(1);
            }
            iVar3 = pUVar7.mIconValue.mIconType;
            bVar4 = Inlined.SBORROW4(iVar3, iVar2);
            iVar1 = (iVar3) - (iVar2);
            bVar5 = (iVar3) == (iVar2);
        }
        else
        {
            if ((pUVar8.mIconValue.mUseTime) == (false))
            {
                return -(1);
            }
            if ((pUVar7.mIconValue.mUseTime) == (false))
            {
                if ((pUVar8.mIconValue.mUseTime) != (false))
                {
                    return 1;
                }
                iVar1 = pUVar7.mIconValue.mIconType;
                iVar2 = pUVar8.mIconValue.mIconType;
                if ((iVar1) < (iVar2))
                {
                    return -(1);
                }
                iVar3 = pUVar7.mIconValue.mIconType;
                bVar4 = Inlined.SBORROW4(iVar3, iVar2);
                iVar1 = (iVar3) - (iVar2);
                bVar5 = (iVar3) == (iVar2);
                uVar6 = (!(bVar5)) && (((iVar1) < (0)) == (bVar4)) ? 1 : 0;
                return uVar6;
            }
            lVar9 = pUVar7.mIconValue.mRemainTime;
            lVar10 = pUVar8.mIconValue.mRemainTime;
            if ((lVar9) < (lVar10))
            {
                return -(1);
            }
            if ((lVar10) < (lVar9))
            {
                return 1;
            }
            iVar2 = pUVar7.mIconValue.mIconType;
            iVar3 = pUVar8.mIconValue.mIconType;
            bVar4 = Inlined.SBORROW4(iVar2, iVar3);
            iVar1 = (iVar2) - (iVar3);
            bVar5 = (iVar2) == (iVar3);
            if ((iVar2) < (iVar3))
            {
                return -(1);
            }
        }
        uVar6 = (!(bVar5)) && (((iVar1) < (0)) == (bVar4)) ? 1 : 0;
        return uVar6;
    }

    public List<GameObject> GetChildren()
    {
        bool bVar1;
        int iVar2;
        List<GameObject> this_00;
        Transform this_01;
        Transform pTVar3;
        GameObject item;
        IconOrder item_00;
        GameObject this_02;
        TableManager this_03;
        string NBABEGECFDE;
        int index;

        this_00 = new();
        this_01 = this.AIMFLHEKDOC.transform;
        this.MDGBAMHGHIL.Clear();
        index = 0;
        while (true)
        {
            iVar2 = this_01.childCount;
            if ((iVar2) <= (index))
            {
                return this_00;
            }
            pTVar3 = this_01.GetChild(index);
            item = pTVar3.gameObject;
            this_00.Add(item);
            pTVar3 = this_01.GetChild(index);
            item_00 = pTVar3.GetComponent<IconOrder>();
            bVar1 = item_00 == null;
            if (bVar1)
            {
                pTVar3 = this_01.GetChild(index);
                this_02 = pTVar3.gameObject;
                item_00 = this_02.AddComponent<IconOrder>();
            }
            this_03 = TableManager.Instance;
            pTVar3 = this_01.GetChild(index);
            NBABEGECFDE = pTVar3.name;
            if ((this_03) == (null))
            {
                break;
            }
            var local_78 = this_03.GetIconValues(NBABEGECFDE);
            item_00.mIconValue = local_78;
            this.MDGBAMHGHIL.Add(item_00);
            index = (index) + (1);
        }
        return this_00;
    }

    public void RepositionIcon()
    {
        bool bVar1;
        int iVar2;
        GameObject this_00;
        GameObject pGVar3;
        int index;
        UIGrid pUVar4;
        bool uVar5;
        UIProgressBar this_01;
        int iVar6;
        float fVar7;

        index = 0;
        iVar6 = 0;
        while (true)
        {
            iVar2 = this.ODBFHJPMAAP.Count;
            if ((iVar2) <= (index))
            {
                break;
            }
            this_00 = this.ODBFHJPMAAP[index];
            bVar1 = this_00.activeSelf;
            iVar6 = (iVar6) + (bVar1 ? 1 : 0);
            index = (index) + (1);
        }
        pUVar4 = this.AIMFLHEKDOC;
        pUVar4.Reposition();
        this.GMBCEGOAKKP = iVar6;
        pGVar3 = this.NJMAPOCMEAD.gameObject;
        this_01 = this.IHNKHGMGELB.verticalScrollBar;
        fVar7 = this_01.value;
        if ((0.95f) <= (fVar7))
        {
            uVar5 = false;
        }
        else
        {
            uVar5 = (this.FOOADKAPMHP) < (iVar6);
        }
        UtilityClass.SetActiveSafe(pGVar3, uVar5);
        if ((this.FOOADKAPMHP) < (iVar6))
        {
            this.IHNKHGMGELB.disableDragIfFits = false;
        }
        else
        {
            this.MPJIMOAOEAM.value = 0.0f;
            this.IHNKHGMGELB.UpdatePosition();
            this.IHNKHGMGELB.disableDragIfFits = true;
            pGVar3 = this.NJMAPOCMEAD.gameObject;
            UtilityClass.SetActiveSafe(pGVar3, false);
        }
        if ((this.HGOCAEAFDLF) != (this.GMBCEGOAKKP))
        {
            this.HGOCAEAFDLF = this.GMBCEGOAKKP;
            this.RePositionProgressBar();
        }
        this.SetGpgsPos();
        return;
    }

    public void SetGpgsPos()
    {
        bool bVar1;
        int iVar2;
        GameObject this_00;
        Transform this_01;
        Transform pTVar3;
        int index;
        int iVar4;
        float fVar7;
        Vector3 VVar9;
        Vector3 VVar10;
        Vector3 local_60;

        bVar1 = KIGADEMIMCO.IsValidGPGS;
        if (bVar1)
        {
            index = 0;
            iVar4 = 0;
            while (true)
            {
                iVar2 = this.ODBFHJPMAAP.Count;
                if ((iVar2) <= (index))
                {
                    break;
                }
                this_00 = this.ODBFHJPMAAP[index];
                bVar1 = this_00.activeSelf;
                iVar4 = (iVar4) + (bVar1 ? 1 : 0);
                index = (index) + (1);
            }
            if ((iVar4) < (this.FOOADKAPMHP))
            {
                fVar7 = -((this.AIMFLHEKDOC.cellHeight) * (iVar4));
            }
            else
            {
                fVar7 = -(585.0f);
            }
            this_01 = this.KIGADEMIMCO.transform;
            pTVar3 = this.KIGADEMIMCO.transform;
            VVar9 = pTVar3.localPosition;
            pTVar3 = this.KIGADEMIMCO.transform;
            VVar10 = pTVar3.localPosition;
            VVar9.z = VVar10.z;
            VVar9.y = fVar7;
            local_60 = new(VVar9.x, VVar9.y, VVar9.z);
            VVar10.z = local_60.z;
            VVar10.x = local_60.x;
            VVar10.y = local_60.y;
            this_01.localPosition = VVar10;
        }
        return;
    }

    public void CheckSpecialLoginReward()
    {
        SpecialLogin x;
        bool bVar2;
        TableManager this_00;
        GameObject BGPFPBHEKJL;
        UserInfo this_01;

        this_00 = TableManager.Instance;
        bVar2 = this_00.IsBlockedFunctionControl("9003");
        x = this.AABPGEECJJG;
        if (bVar2)
        {
            bVar2 = x != null;
            if (!(bVar2))
            {
                return;
            }
            BGPFPBHEKJL = this.AABPGEECJJG.gameObject;
            bVar2 = false;
        }
        else
        {
            bVar2 = x != null;
            if (!(bVar2))
            {
                return;
            }
            BGPFPBHEKJL = this.AABPGEECJJG.gameObject;
            this_01 = UserInfo.Instance;
            bVar2 = this_01.IsAbleToGetSpecialLoginReward();
        }
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, bVar2);
        return;
    }

    public bool IsDragingScrollView()
    {
        bool bVar1;
        bVar1 = this.IHNKHGMGELB.isDragging;
        return bVar1;
    }

    public void OpenWorldBossAttack()
    {
        this.HCPPFOKCELC.OpenWorldBossAttack();
        return;
    }

    public void SetChapterName(UILabel EPJCBLKHBGN, UISprite AHAHALDCIME, List<GmsHotTimeEventObj> KMDFEBGHKDH, GmsHotTimeEventObj.eEVENT_TYPE KDOLOMBDOCN)
    {
        bool bVar3;
        int iVar4;
        List<string> this_00;
        ChapterStr[] pGVar5;
        string IBCMBJBAJOD;
        string pDVar7;
        Font pFVar8;
        TableManager pTVar9;
        string pSVar10;
        int iVar11;
        string pDVar12;
        float fVar13;
        float fVar14;
        Vector2 VVar15;
        GmsHotTimeEventObj GStack_90;

        // TODO: idk the right initial value for fVar14!
        fVar14 = 0;
        this_00 = new();
        iVar11 = 0;
        while (true)
        {
            iVar4 = KMDFEBGHKDH.Count;
            if ((iVar4) <= (iVar11))
            {
                break;
            }
            GStack_90 = KMDFEBGHKDH[iVar11];
            if ((GStack_90.mDungeon_chapter_type) == (ChapterType.NormalBattle))
            {
                pTVar9 = TableManager.Instance;
                pSVar10 = pTVar9.GetDescription("chapter_name_0110");
            }
            else
            {
                pTVar9 = TableManager.Instance;
                GStack_90 = KMDFEBGHKDH[iVar11];
                pGVar5 = pTVar9.GetChapters(GStack_90.mDungeon_chapter_type);
                pSVar10 = pGVar5[0].mChapter_NameStr;
            }
            GStack_90 = KMDFEBGHKDH[iVar11];
            if ((GStack_90.mDungeon_chapter_type) == (ChapterType.Evolution_Material))
            {
                pTVar9 = TableManager.Instance;
                IBCMBJBAJOD = pTVar9.GetDescription("event_hottime_09_1");
                pDVar12 = UtilityClass.StrFormat("<{0}> {1}", pSVar10, IBCMBJBAJOD);
            }
            else
            {
                pDVar12 = UtilityClass.StrFormat("<{0}>", pSVar10);
            }
            this_00.Add(pDVar12);
            iVar11 = (iVar11) + (1);
        }
        iVar11 = 0;
        pDVar12 = String.Empty;
        while (true)
        {
            iVar4 = this_00.Count;
            if ((iVar4) <= (iVar11))
            {
                break;
            }
            bVar3 = pDVar12 == String.Empty;
            pDVar7 = this_00[iVar11];
            if (!(bVar3))
            {
                fVar13 = fVar14;
                pDVar7 = UtilityClass.StrFormat("{0}  {1}", pDVar12, pDVar7);
                iVar4 = EPJCBLKHBGN.finalFontSize;
                NGUIText.fontSize = iVar4;
                pFVar8 = EPJCBLKHBGN.trueTypeFont;
                NGUIText.dynamicFont = pFVar8;
                NGUIText.regionWidth = 100000;
                NGUIText.Update();
                NGUIText.CalculatePrintedSize(pDVar7);
                fVar14 = EPJCBLKHBGN.localSize.x;
                if ((fVar14) < (fVar13))
                {
                    pDVar7 = this_00[iVar11];
                    pDVar7 = UtilityClass.StrFormat("{0}\n{1}", pDVar12, pDVar7);
                }
            }
            pDVar12 = pDVar7;
            iVar11 = (iVar11) + (1);
        }
        if (KDOLOMBDOCN == (GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.EXP) || KDOLOMBDOCN == (GameDefine.GmsHotTimeEventObj.eEVENT_TYPE.GOLD))
        {
            iVar11 = 0;
            do
            {
                iVar4 = KMDFEBGHKDH.Count;
                if ((iVar4) <= (iVar11))
                {
                    EPJCBLKHBGN.text = pDVar12;
                    VVar15 = EPJCBLKHBGN.printedSize;
                    if ((AHAHALDCIME) != (null))
                    {
                        AHAHALDCIME.height = Mathf.FloorToInt((VVar15.y) + (0x50));
                        return;
                    }
                    return;
                }
                GStack_90 = KMDFEBGHKDH[iVar11];
                if ((GStack_90.mDungeon_chapter_type) == (ChapterType.NormalBattle))
                {
                    break;
                }
                GStack_90 = KMDFEBGHKDH[iVar11];
                iVar11 = (iVar11) + (1);
            } while ((GStack_90.mDungeon_chapter_type) != (ChapterType.Cronous));
            pTVar9 = TableManager.Instance;
            pSVar10 = pTVar9.GetDescription("event_hottime_10");
            pDVar12 = UtilityClass.StrFormat("{0}\n{1}", pDVar12, pSVar10);
        }
        EPJCBLKHBGN.text = pDVar12;
        VVar15 = EPJCBLKHBGN.printedSize;
        if ((AHAHALDCIME) != (null))
        {
            AHAHALDCIME.height = Mathf.FloorToInt((VVar15.y) + (0x50));
            return;
        }
        return;
    }

    public UI_Lobby_RightButtons()
    {
        this.MDGBAMHGHIL = new();
        this.FOOADKAPMHP = 5;
    }

    public IEnumerator UpdateProgressBar()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        WaitForSeconds this_00;
        UIProgressBar this_01;

        while (true)
        {
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
                this_01 = this.MPJIMOAOEAM;
                this_01.value = 0.0f;
            }
            else if (DKPPOLODFOJ == 0)
            {
                DKPPOLODFOJ = -(1);
                this_00 = new(0.1f);
                HNDLHAEMIJF = this_00;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            yield break;
        }
    }
}