using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static EventDelegate;

[CanBack]
public class UI_WorldBoss_RecordPopup : BaseSubUI
{
    private List<Current_Season> PAEMIGFMPNA;
    private List<Best_Season> LLJMGJEGNPK;

    public struct Current_Season
    {
        public int season;
        public int boss_id;
        public int best_damage;
        public int rank;
        public int delta_rank;
        public List<Char> char_list;
    }

    public struct Best_Season
    {
        public int season;
        public int boss_id;
        public int best_damage;
        public int rank;
        public int delta_rank;
        public List<Char> char_list;
    }

    public struct Char
    {
        public int char_id;
        public int level;
        public int to_damage;
        public int assist;
        public int heal;
        public int costume_id;
    }

    public override void Awake()
    {
        Transform pTVar1;
        Transform pTVar2;
        UILabel pUVar4;
        TableManager pTVar5;
        string pSVar6;
        GameObject pGVar7;
        UI_WorldBoss_RecordPopup_Tab1 this_00;
        List<EventDelegate> GKMEFHBPPKM;

        base.Awake();
        pTVar1 = this.transform;
        pTVar2 = pTVar1.Find("Btn_Exit");
        var pUVar3 = pTVar2.GetComponent<UIButton>();
        GKMEFHBPPKM = pUVar3.onClick;
        EventDelegate.Set(GKMEFHBPPKM, () =>
        {
            UIManager this_00;

            this_00 = UIManager.Instance;
            this_00.DeleteSubUI(UIManager.eSUB_UI.UI_WorldBoss_RecordPopup);
            return;
        });
        pTVar2 = pTVar1.Find("Title");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("rankgame_0004");
        pUVar4.text = pSVar6;
        pTVar2 = pTVar1.Find("Group_Tab/UI_WorldBoss_RecordPopup_Btn_Tab1/Checkmark/Label");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("worldboss017");
        pUVar4.text = pSVar6;
        pTVar2 = pTVar1.Find("Group_Tab/UI_WorldBoss_RecordPopup_Btn_Tab1/Background/Label");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("worldboss017");
        pUVar4.text = pSVar6;
        pTVar2 = pTVar1.Find("Group_Tab/UI_WorldBoss_RecordPopup_Btn_Tab2/Checkmark/Label");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("arena_0021");
        pUVar4.text = pSVar6;
        pTVar2 = pTVar1.Find("Group_Tab/UI_WorldBoss_RecordPopup_Btn_Tab2/Background/Label");
        pUVar4 = pTVar2.GetComponent<UILabel>();
        pTVar5 = TableManager.Instance;
        pSVar6 = pTVar5.GetDescription("arena_0021");
        pUVar4.text = pSVar6;
        pTVar2 = pTVar1.Find("Group_Record_Recent");
        pGVar7 = pTVar2.gameObject;
        this_00 = pGVar7.AddComponent<UI_WorldBoss_RecordPopup_Tab1>();
        this_00.Init(this);
        pTVar1 = pTVar1.Find("Group_Record_Best");
        pGVar7 = pTVar1.gameObject;
        var pHVar8 = pGVar7.AddComponent<UI_WorldBoss_RecordPopup_Tab2>();
        pHVar8.MOOJKBHHAIH = this;
        return;
    }

    public UI_WorldBoss_RecordPopup()
    {
        List<Current_Season> this_00;
        List<Best_Season> this_01;

        this_00 = new();
        this.PAEMIGFMPNA = this_00;
        this_01 = new();
        this.LLJMGJEGNPK = this_01;
        return;
    }

    public void GetData_Best(int AHPCPBNADJJ, Action<Best_Season> ACNMKHLKKMF)
    {
        int KNDBPBKEGJA;
        bool bVar1;
        NetworkManager this_01;
        HttpData_GetWorldBossUserRecord BMNGCPCMGPJ;
        List<Best_Season> pLVar3;

        var bossId = AHPCPBNADJJ;
        var onFinish = ACNMKHLKKMF;
        pLVar3 = this.LLJMGJEGNPK;
        bVar1 = pLVar3.Exists((Best_Season LGMPNDOONNL) =>
        {
            return (LGMPNDOONNL.boss_id) == (bossId);
        });
        if (bVar1)
        {
            pLVar3 = this.LLJMGJEGNPK;
            var auStack_90 = pLVar3.Find((Best_Season LGMPNDOONNL) =>
            {
                return (LGMPNDOONNL.boss_id) == (bossId);
            });
            var auStack_70 = auStack_90;
            onFinish.Invoke(auStack_70);
            return;
        }
        this_01 = NetworkManager.Instance;
        KNDBPBKEGJA = bossId;
        BMNGCPCMGPJ = new(KNDBPBKEGJA);
        this_01.SendPacket<HttpData_GetWorldBossUserRecord>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            List<Best_Season> this_01;

            this.ParseData(KPKFOPLHEJN);
            var this_00 = onFinish;
            this_01 = this.LLJMGJEGNPK;
            var auStack_70 = this_01.Find((Best_Season LGMPNDOONNL) =>
            {
                return (LGMPNDOONNL.boss_id) == (bossId);
            });
            var auStack_50 = auStack_70;
            this_00.Invoke(auStack_50);
            return;
        }, true);
        return;
    }

    public void GetData_Cur(int AHPCPBNADJJ, Action<Current_Season> ACNMKHLKKMF)
    {
        int KNDBPBKEGJA;
        bool bVar1;
        NetworkManager this_01;
        HttpData_GetWorldBossUserRecord BMNGCPCMGPJ;
        List<Current_Season> pLVar3;

        var bossId = AHPCPBNADJJ;
        var onFinish = ACNMKHLKKMF;
        pLVar3 = this.PAEMIGFMPNA;
        bVar1 = pLVar3.Exists((Current_Season LGMPNDOONNL) =>
        {
            return (LGMPNDOONNL.boss_id) == (bossId);
        });
        if (bVar1)
        {
            pLVar3 = this.PAEMIGFMPNA;
            var auStack_90 = pLVar3.Find((Current_Season LGMPNDOONNL) =>
            {
                return (LGMPNDOONNL.boss_id) == (bossId);
            });
            var auStack_70 = auStack_90;
            onFinish.Invoke(auStack_70);
            return;
        }
        this_01 = NetworkManager.Instance;
        KNDBPBKEGJA = bossId;
        BMNGCPCMGPJ = new(KNDBPBKEGJA);
        this_01.SendPacket<HttpData_GetWorldBossUserRecord>(BMNGCPCMGPJ, (Dictionary<string, object> KPKFOPLHEJN) =>
        {
            List<Current_Season> this_01;

            this.ParseData(KPKFOPLHEJN);
            var this_00 = onFinish;
            this_01 = this.PAEMIGFMPNA;
            var auStack_70 = this_01.Find((Current_Season LGMPNDOONNL) =>
            {
                return (LGMPNDOONNL.boss_id) == (bossId);
            });
            var auStack_50 = auStack_70;
            this_00.Invoke(auStack_50);
            return;
        }, true);
        return;
    }

    public void ParseData(Dictionary<string, object> KPKFOPLHEJN)
    {
        int iVar1;
        int iVar3;
        bool bVar4;
        int iVar5;
        int iVar6;
        int iVar7;
        int iVar8;
        int iVar9;
        int iVar10;
        int iVar11;
        int iVar12;
        int iVar13;
        int iVar14;
        List<object> pLVar15;
        Dictionary<string, object> pDVar16;
        object pOVar17;
        object pUVar18;
        List<Char> pLVar19;
        List<object> pLVar20;
        Dictionary<string, object> pDVar21;
        List<Current_Season> this_02;
        List<Best_Season> this_03;
        int iVar22;
        int iVar23;

        pLVar15 = KPKFOPLHEJN["current_season"] as List<object>;
        iVar22 = 0;
        while (true)
        {
            iVar5 = pLVar15.Count;
            if ((iVar5) <= (iVar22))
            {
                break;
            }
            pDVar16 = pLVar15[iVar22] as Dictionary<string, object>;
            if ((pDVar16) != (null))
            {
                pUVar18 = pDVar16["boss_id"];
                iVar5 = Convert.ToInt32(pUVar18);
                var bossId = iVar5;
                if ((iVar5) != (0))
                {
                    this_02 = this.PAEMIGFMPNA;
                    bVar4 = this_02.Exists((Current_Season LGMPNDOONNL) =>
                    {
                        return (LGMPNDOONNL.boss_id) == (bossId);
                    });
                    if (!(bVar4))
                    {
                        Current_Season auStack_80 = new();
                        pUVar18 = pDVar16["season"];
                        iVar5 = Convert.ToInt32(pUVar18);
                        iVar1 = bossId;
                        pUVar18 = pDVar16["best_damage"];
                        iVar6 = Convert.ToInt32(pUVar18);
                        pUVar18 = pDVar16["rank"];
                        iVar7 = Convert.ToInt32(pUVar18);
                        pUVar18 = pDVar16["delta_rank"];
                        iVar8 = Convert.ToInt32(pUVar18);
                        pLVar19 = new();
                        pLVar20 = pDVar16["char_list"] as List<object>;
                        iVar23 = 0;
                        while (true)
                        {
                            Char auStack_80_00 = new();
                            iVar14 = pLVar20.Count;
                            if ((iVar14) <= (iVar23))
                            {
                                break;
                            }
                            pDVar21 = pLVar20[iVar23] as Dictionary<string, object>;
                            pUVar18 = pDVar21["char_id"];
                            iVar14 = Convert.ToInt32(pUVar18);
                            pUVar18 = pDVar21["level"];
                            iVar9 = Convert.ToInt32(pUVar18);
                            pUVar18 = pDVar21["to_damage"];
                            iVar10 = Convert.ToInt32(pUVar18);
                            pUVar18 = pDVar21["assist"];
                            iVar11 = Convert.ToInt32(pUVar18);
                            pUVar18 = pDVar21["heal"];
                            iVar12 = Convert.ToInt32(pUVar18);
                            bVar4 = pDVar21.ContainsKey("costume_id");
                            if (bVar4)
                            {
                                pUVar18 = pDVar21["costume_id"];
                                iVar13 = Convert.ToInt32(pUVar18);
                            }
                            else
                            {
                                iVar13 = 0;
                            }
                            auStack_80_00.costume_id = iVar13;
                            auStack_80_00.char_id = iVar14;
                            auStack_80_00.level = iVar9;
                            auStack_80_00.to_damage = iVar10;
                            auStack_80_00.assist = iVar11;
                            auStack_80_00.heal = iVar12;
                            pLVar19.Add(auStack_80_00);
                            iVar23 = (iVar23) + (1);
                        }
                        auStack_80.season = iVar5;
                        auStack_80.boss_id = iVar1;
                        auStack_80.best_damage = iVar6;
                        auStack_80.rank = iVar7;
                        auStack_80.delta_rank = iVar8;
                        auStack_80.char_list = pLVar19;
                        this.PAEMIGFMPNA.Add(auStack_80);
                    }
                }
            }
            iVar22 = (iVar22) + (1);
        }
        pLVar15 = KPKFOPLHEJN["best_season"] as List<object>;
        iVar22 = 0;
        do
        {
            iVar5 = pLVar15.Count;
            if ((iVar5) <= (iVar22))
            {
                return;
            }
            pDVar16 = pLVar15[iVar22] as Dictionary<string, object>;
            if ((pDVar16) != (null))
            {
                pUVar18 = pDVar16["boss_id"];
                iVar5 = Convert.ToInt32(pUVar18);
                var bossId = iVar5;
                if ((iVar5) != (0))
                {
                    this_03 = this.LLJMGJEGNPK;
                    bVar4 = this_03.Exists((Best_Season LGMPNDOONNL) =>
                    {
                        return (LGMPNDOONNL.boss_id) == (bossId);
                    });
                    if (!(bVar4))
                    {
                        Best_Season auStack_80 = new();
                        pUVar18 = pDVar16["season"];
                        iVar5 = Convert.ToInt32(pUVar18);
                        iVar1 = bossId;
                        pUVar18 = pDVar16["best_damage"];
                        iVar6 = Convert.ToInt32(pUVar18);
                        pUVar18 = pDVar16["rank"];
                        iVar7 = Convert.ToInt32(pUVar18);
                        pUVar18 = pDVar16["delta_rank"];
                        iVar8 = Convert.ToInt32(pUVar18);
                        pLVar19 = new();
                        pLVar20 = pDVar16["char_list"] as List<object>;
                        iVar23 = 0;
                        while (true)
                        {
                            Char auStack_80_00 = new();
                            iVar14 = pLVar20.Count;
                            if ((iVar14) <= (iVar23))
                            {
                                break;
                            }
                            pDVar21 = pLVar20[iVar23] as Dictionary<string, object>;
                            pUVar18 = pDVar21["char_id"];
                            iVar14 = Convert.ToInt32(pUVar18);
                            pUVar18 = pDVar21["level"];
                            iVar9 = Convert.ToInt32(pUVar18);
                            pUVar18 = pDVar21["to_damage"];
                            iVar10 = Convert.ToInt32(pUVar18);
                            pUVar18 = pDVar21["assist"];
                            iVar11 = Convert.ToInt32(pUVar18);
                            pUVar18 = pDVar21["heal"];
                            iVar12 = Convert.ToInt32(pUVar18);
                            bVar4 = pDVar21.ContainsKey("costume_id");
                            if (bVar4)
                            {
                                pUVar18 = pDVar21["costume_id"];
                                iVar13 = Convert.ToInt32(pUVar18);
                            }
                            else
                            {
                                iVar13 = 0;
                            }
                            auStack_80_00.costume_id = iVar13;
                            auStack_80_00.char_id = iVar14;
                            auStack_80_00.level = iVar9;
                            auStack_80_00.to_damage = iVar10;
                            auStack_80_00.assist = iVar11;
                            auStack_80_00.heal = iVar12;
                            pLVar19.Add(auStack_80_00);
                            iVar23 = (iVar23) + (1);
                        }
                        auStack_80.season = iVar5;
                        auStack_80.boss_id = iVar1;
                        auStack_80.best_damage = iVar6;
                        auStack_80.rank = iVar7;
                        auStack_80.delta_rank = iVar8;
                        auStack_80.char_list = pLVar19;
                        this.LLJMGJEGNPK.Add(auStack_80);
                    }
                }
            }
            iVar22 = (iVar22) + (1);
        } while (true);
    }
}