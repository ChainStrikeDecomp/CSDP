using System;
using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;
using static GameDefine;
using static UIScrollView;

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

    }

    public class SpecialLogin : MonoBehaviour
    {
        private GameObject ENEKFMAFFDB;
        private UIButton AFLAPIBNIEB;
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
    }

    public class WorldBossAttack : MonoBehaviour
    {
        private UILabel INEJCLDLMMF;
        private UISprite ADPGKHJFOIO;
        private GameObject EIHBECNPLHF;
        private IconOrder PJJLJMCNPNN;
        private WaitForSeconds MGKEPHIOJBG;
        private List<GameObject> DMMFELOBPHN;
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

    private void CheckPosition()
    {
        throw new NotImplementedException();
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
        pUVar3.onMomentumMove = UI_Lobby_RightButtons__Init_b__22_0;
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
        EventDelegate.Set(GKMEFHBPPKM, UI_Lobby_RightButtons_c__Init_b__22_1);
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

        bVar1 = this.IsValidGPGS;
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
}