using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using static GameDefine;

public class UI_Battle_BossHp : MonoBehaviour
{
    private int _BMEKKHBMEKE_k__BackingField;
    private UIProgressBar[] DICKHPENJEO;
    private UIProgressBar JNLPDNHPKHJ;
    private HpColor GPDMKIPAJPE;
    private UIProgressBar KCKDADJIIEE;
    private int MDAIDABPPII;
    private int IOEECAEDGCN;
    private int IIFKFICLNAN;
    private UI_Battle_AppliedSpell[] PIOLBHIEADE;
    private UI_Battle_SpellInfo LIFKBOKJIDF;
    private Dictionary<int, GameDefine.AppliedSpellStr> KJPKJOHFADL;
    private UILabel NANLNGMJAPP;
    private TweenScale HALIKHCCKLE;
    private UILabel PDCNFBAHOHI;
    private TweenScale AODMBDBFCGH;
    private UIPlayTween IAJBPCNIJPH;
    private bool NHDDFOFOJDD;
    private int KPHMMMDLIIA;
    private int HNCFEPOAJJP;
    private GameObject LGIHHKGHMEA;
    private UILabel GNGNHJCEIIG;
    private UILabel OALIDDKJODG;
    private UILabel LBJOFAHHBBK;
    private UILabel BJMHGFOIIJI;
    private UILabel CMKNOLDNGBB;
    private UILabel AMHAENFLHPD;
    private UILabel FOPHIPBCEGE;
    private UILabel EOOKGMPLPLG;
    private UILabel BAOCLBPCOKF;
    private UILabel ICNJIEFMHCB;
    private GameObject PADDKGCHLAF;
    private UILabel NCABGAFLHPJ;
    private GameObject NCFLDDDPIDE;
    private UILabel FPHOFBGECDE;
    private UILabel LHGBFDFLIFC;
    private IEnumerator EJCDMFMJNFM;
    private Coroutine GBCJMGHKGPM;

    public class HpColor
    {
        private Color[] EGJMFCPBEJJ;
        private int LAKCHBIFDOA;

        public HpColor()
        {
            EGJMFCPBEJJ = new Color[5]
            {
                new(0.7843f, 0f, 1f, 1f),
                new(0f, 0.5019f, 1f, 1f),
                new(0.196f, 0.666f, 0f, 1f),
                new(1f, 0.549f, 0f, 1f),
                new(1f, 0f, 0f, 1f)
            };
        }

        public Color GetCurColor()
        {
            Color[] pCVar2;
            int uVar3;

            uVar3 = this.LAKCHBIFDOA;
            if ((this.EGJMFCPBEJJ.Length) <= (uVar3))
            {
                uVar3 = (uVar3) - (this.EGJMFCPBEJJ.Length);
                this.LAKCHBIFDOA = uVar3;
            }
            pCVar2 = this.EGJMFCPBEJJ;
            return pCVar2[uVar3];
        }

        public Color GetNextColor()
        {
            int uVar2;
            Color CVar3;

            uVar2 = (this.LAKCHBIFDOA) + (1);
            if ((this.EGJMFCPBEJJ.Length) <= (uVar2))
            {
                uVar2 = (uVar2) - (this.EGJMFCPBEJJ.Length);
            }
            CVar3 = this.EGJMFCPBEJJ[uVar2];
            return CVar3;
        }

        public void SetNextColor()
        {
            int iVar1;

            iVar1 = (this.LAKCHBIFDOA) + (1);
            this.LAKCHBIFDOA = iVar1;
            if ((this.EGJMFCPBEJJ.Length) <= (iVar1))
            {
                this.LAKCHBIFDOA = (iVar1) - (this.EGJMFCPBEJJ.Length);
            }
            return;
        }

    }

    public void SetHp(BattlePawn IGBLBAECHJP, GameDefine.DamageStr OHHLEPDKMCN, bool FNLABJLIBFA)
    {
        int iVar1;
        int iVar2;
        int iVar3;
        bool bVar5;
        int iVar6;
        GameDefine.EMultiHPType GVar7;
        int iVar8;
        int iVar9;
        BattlePawnStatus pBVar10;
        BattlePartyManager this_00;
        GameInfo this_01;
        string LNENGBAHBKI = string.Empty;
        WorldBossManager pAVar11;
        Transform pTVar12;
        GameObject pGVar13;
        IEnumerator pIVar14;
        Coroutine pCVar15;
        bool cVar16;
        UILabel this_02;
        StageStr GStack_148;

        iVar6 = IGBLBAECHJP.GetUID();
        this._BMEKKHBMEKE_k__BackingField = iVar6;
        iVar1 = OHHLEPDKMCN.mDamageValue;
        iVar2 = this.IOEECAEDGCN;
        pBVar10 = IGBLBAECHJP.GetStatus();
        iVar6 = pBVar10.GetHPValue_Current();
        if ((((iVar1) < (1)) && (!(FNLABJLIBFA))) && ((iVar2) == (iVar6)))
        {
            iVar1 = this.IOEECAEDGCN;
            pBVar10 = IGBLBAECHJP.GetStatus();
            iVar6 = pBVar10.GetHPValue_Current();
            if ((iVar1) != (iVar6))
            {
                pBVar10 = IGBLBAECHJP.GetStatus();
                pBVar10.GetHPValue_Origin();
                GVar7 = IGBLBAECHJP.GetMultiHPType();
                if ((GVar7) < ((GameDefine.EMultiHPType.COUNT) | (GameDefine.EMultiHPType.INFINITE)))
                {
                    pGVar13 = this.gameObject;
                    bVar5 = pGVar13.activeSelf;
                    if (bVar5)
                    {
                        if ((this.GBCJMGHKGPM) != (null))
                        {
                            this.StopCoroutine(this.GBCJMGHKGPM);
                            this.GBCJMGHKGPM = null;
                        }
                        pIVar14 = this.DoDamagedAni(IGBLBAECHJP);
                        pCVar15 = this.StartCoroutine(pIVar14);
                        this.GBCJMGHKGPM = pCVar15;
                    }
                    else
                    {
                        pIVar14 = this.DoDamagedAni(IGBLBAECHJP);
                        this.EJCDMFMJNFM = pIVar14;
                    }
                }
            }
            return;
        }
        pBVar10 = IGBLBAECHJP.GetStatus();
        iVar6 = pBVar10.GetHPValue_Origin();
        GVar7 = IGBLBAECHJP.GetMultiHPType();
        if ((GVar7) == (GameDefine.EMultiHPType.NONE))
        {
            this_02 = this.NANLNGMJAPP;
            pBVar10 = IGBLBAECHJP.GetStatus();
            iVar6 = pBVar10.GetHPValue_Current();
        }
        else
        {
            if ((GVar7) == (GameDefine.EMultiHPType.INFINITE))
            {
                this_00 = BattlePartyManager.Instance;
                iVar6 = this_00.GetGuildBossAccrueDamage();
                this_01 = GameInfo.Instance;
                GStack_148 = this_01.CurrentStage;
                if (GStack_148.mStage_type == ESTAGE_TYPE.WORLD_BOSS)
                {
                    if ((this.NHDDFOFOJDD) == (false))
                    {
                        pAVar11 = WorldBossManager.Instance;
                        if (0 < pAVar11.mBoss_best_damage)
                        {
                            iVar1 = iVar6;
                            pAVar11 = WorldBossManager.Instance;
                            if (pAVar11.mBoss_best_damage < iVar1)
                            {
                                this.NHDDFOFOJDD = true;
                                pTVar12 = this.NANLNGMJAPP.transform;
                                pTVar12 = pTVar12.parent;
                                pGVar13 = pTVar12.gameObject;
                                pGVar13.SetActive(false);
                                pTVar12 = this.PDCNFBAHOHI.transform;
                                pTVar12 = pTVar12.parent;
                                pGVar13 = pTVar12.gameObject;
                                pGVar13.SetActive(true);
                                this.IAJBPCNIJPH.Play(true);
                            }
                        }
                        cVar16 = this.NHDDFOFOJDD;
                    } else
                    {
                        cVar16 = true;
                    }
                }
                else
                {
                    cVar16 = this.NHDDFOFOJDD;
                }
                iVar1 = this.HNCFEPOAJJP;
                iVar2 = 0;
                if ((iVar1) != (0))
                {
                    iVar2 = (this.KPHMMMDLIIA) / (iVar1);
                }
                iVar3 = 0;
                if ((iVar1) != (0))
                {
                    iVar3 = (iVar6) / (iVar1);
                }
                if ((cVar16) == false)
                {
                    if ((iVar2) < (iVar3))
                    {
                        this.HALIKHCCKLE.ResetToBeginning();
                        this.HALIKHCCKLE.PlayForward();
                    }
                    this_02 = this.NANLNGMJAPP;
                }
                else
                {
                    if ((iVar2) < (iVar3))
                    {
                        this.AODMBDBFCGH.ResetToBeginning();
                        this.AODMBDBFCGH.PlayForward();
                    }
                    this_02 = this.PDCNFBAHOHI;
                }
                this.KPHMMMDLIIA = iVar6;
                LNENGBAHBKI = iVar6.ToString();
            } else
            {
                if ((GVar7) != (GameDefine.EMultiHPType.COUNT))
                {
                    iVar1 = this.IOEECAEDGCN;
                    pBVar10 = IGBLBAECHJP.GetStatus();
                    iVar6 = pBVar10.GetHPValue_Current();
                    if ((iVar1) != (iVar6))
                    {
                        pBVar10 = IGBLBAECHJP.GetStatus();
                        pBVar10.GetHPValue_Origin();
                        GVar7 = IGBLBAECHJP.GetMultiHPType();
                        if ((GVar7) < ((GameDefine.EMultiHPType.COUNT) | (GameDefine.EMultiHPType.INFINITE)))
                        {
                            pGVar13 = this.gameObject;
                            bVar5 = pGVar13.activeSelf;
                            if (bVar5)
                            {
                                if ((this.GBCJMGHKGPM) != (null))
                                {
                                    this.StopCoroutine(this.GBCJMGHKGPM);
                                    this.GBCJMGHKGPM = null;
                                }
                                pIVar14 = this.DoDamagedAni(IGBLBAECHJP);
                                pCVar15 = this.StartCoroutine(pIVar14);
                                this.GBCJMGHKGPM = pCVar15;
                            }
                            else
                            {
                                pIVar14 = this.DoDamagedAni(IGBLBAECHJP);
                                this.EJCDMFMJNFM = pIVar14;
                            }
                        }
                    }
                    return;
                }
                this_02 = this.NANLNGMJAPP;
                iVar8 = IGBLBAECHJP.GetMultiHPCount_Current();
                pBVar10 = IGBLBAECHJP.GetStatus();
                iVar9 = pBVar10.GetHPValue_Current();
                var local_48 = (iVar9) + (((iVar8) + (-(1))) * (iVar6));
                LNENGBAHBKI = local_48.ToString();
            }
        }
        this_02.text = LNENGBAHBKI;
        iVar1 = this.IOEECAEDGCN;
        pBVar10 = IGBLBAECHJP.GetStatus();
        iVar6 = pBVar10.GetHPValue_Current();
        if ((iVar1) != (iVar6))
        {
            pBVar10 = IGBLBAECHJP.GetStatus();
            pBVar10.GetHPValue_Origin();
            GVar7 = IGBLBAECHJP.GetMultiHPType();
            if ((GVar7) < ((GameDefine.EMultiHPType.COUNT) | (GameDefine.EMultiHPType.INFINITE)))
            {
                pGVar13 = this.gameObject;
                bVar5 = pGVar13.activeSelf;
                if (bVar5)
                {
                    if ((this.GBCJMGHKGPM) != (null))
                    {
                        this.StopCoroutine(this.GBCJMGHKGPM);
                        this.GBCJMGHKGPM = null;
                    }
                    pIVar14 = this.DoDamagedAni(IGBLBAECHJP);
                    pCVar15 = this.StartCoroutine(pIVar14);
                    this.GBCJMGHKGPM = pCVar15;
                }
                else
                {
                    pIVar14 = this.DoDamagedAni(IGBLBAECHJP);
                    this.EJCDMFMJNFM = pIVar14;
                }
            }
        }
        return;
    }

    public void Init()
    {
        int iVar1;
        UIProgressBar[] pUVar2;
        Transform pTVar4;
        UIProgressBar pUVar5;
        GameObject pGVar6;
        UI_Battle_AppliedSpell[] pUVar7;
        UI_Battle_AppliedSpell pUVar9;
        UI_Battle_SpellInfo this_00;
        UILabel pUVar11;
        string pSVar12;
        GameInfo pGVar13;
        TableManager pTVar14;
        TweenScale pTVar15;
        uint uVar16;
        GameDefine.GameTableDataStr GVar18;
        StageStr local_168;

        pUVar2 = new UIProgressBar[2];
        this.DICKHPENJEO = pUVar2;
        uVar16 = 0;
        while (true)
        {
            iVar1 = pUVar2.Length;
            pTVar4 = this.transform;
            if ((iVar1) <= (uVar16))
            {
                break;
            }
            pSVar12 = UtilityClass.StrFormat("Gauge_base/Gauge{0}", uVar16 + 1);
            pTVar4 = pTVar4.Find(pSVar12);
            pUVar5 = pTVar4.GetComponent<UIProgressBar>();
            pUVar5.value = 1.0f;
            pUVar2 = this.DICKHPENJEO;
            pUVar2[uVar16] = pUVar5;
            pUVar2 = this.DICKHPENJEO;
            uVar16 = (uVar16) + (1);
        }
        pTVar4 = pTVar4.Find("Gauge_base/Gauge_Damaged");
        pUVar5 = pTVar4.GetComponent<UIProgressBar>();
        this.JNLPDNHPKHJ = pUVar5;
        pUVar5.value = 1.0f;
        var auVar17 = new HpColor();
        this.GPDMKIPAJPE = auVar17;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("EtcGauges/GaugeShield");
        pUVar5 = pTVar4.GetComponent<UIProgressBar>();
        this.KCKDADJIIEE = pUVar5;
        pUVar5.value = 0.0f;
        pGVar6 = this.KCKDADJIIEE.gameObject;
        UtilityClass.SetActiveSafe(pGVar6, false);
        pUVar7 = new UI_Battle_AppliedSpell[12];
        this.PIOLBHIEADE = pUVar7;
        uVar16 = 0;
        while (true)
        {
            if ((pUVar7.Length) <= (uVar16))
            {
                break;
            }
            pUVar7 = this.PIOLBHIEADE;
            pTVar4 = this.transform;
            pSVar12 = UtilityClass.StrFormat("Spells/{0}", uVar16.ToString());
            pTVar4 = pTVar4.Find(pSVar12);
            pGVar6 = pTVar4.gameObject;
            pUVar9 = pGVar6.AddComponent<UI_Battle_AppliedSpell>();
            pUVar7[uVar16] = pUVar9;
            pUVar7 = this.PIOLBHIEADE;
            pUVar7[uVar16].Init();
            pUVar7 = this.PIOLBHIEADE;
            pGVar6 = pUVar7[uVar16].gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            pUVar7 = this.PIOLBHIEADE;
            uVar16 = (uVar16) + (1);
        }
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Spells/SpellInfo");
        pGVar6 = pTVar4.gameObject;
        this_00 = pGVar6.AddComponent<UI_Battle_SpellInfo>();
        this.LIFKBOKJIDF = this_00;
        this_00.Init();
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Damagedata/Label_HP");
        pUVar11 = pTVar4.GetComponent<UILabel>();
        this.NANLNGMJAPP = pUVar11;
        pSVar12 = IOEECAEDGCN.ToString();
        pUVar11.text = pSVar12;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Damagedata/Label_Totaldamage");
        pUVar11 = pTVar4.GetComponent<UILabel>();
        pGVar13 = GameInfo.Instance;
        local_168 = pGVar13.CurrentStage;
        if (local_168.mStage_type == ESTAGE_TYPE.GUILD_WAR_BOSS)
        {
            pTVar4 = this.NANLNGMJAPP.transform;
            pTVar4 = pTVar4.parent;
            pGVar6 = pTVar4.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, true);
            pTVar14 = TableManager.Instance;
            pSVar12 = pTVar14.GetDescription("guild_battle_05");
        }
        else
        {
            pGVar13 = GameInfo.Instance;
            local_168 = pGVar13.CurrentStage;
            if (local_168.mStage_type == ESTAGE_TYPE.WORLD_BOSS)
            {
                pTVar4 = this.NANLNGMJAPP.transform;
                pTVar4 = pTVar4.parent;
                pGVar6 = pTVar4.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, true);
                pTVar14 = TableManager.Instance;
                pSVar12 = pTVar14.GetDescription("guild_battle_05");
            } else
            {
                pGVar13 = GameInfo.Instance;
                local_168 = pGVar13.CurrentStage;
                if (local_168.mStage_type == ESTAGE_TYPE.WORLD_BOSS_ATTACK)
                {
                    pTVar4 = this.NANLNGMJAPP.transform;
                    pTVar4 = pTVar4.parent;
                    pGVar6 = pTVar4.gameObject;
                    UtilityClass.SetActiveSafe(pGVar6, true);
                    pTVar14 = TableManager.Instance;
                    pSVar12 = pTVar14.GetDescription("guild_battle_05");
                } else
                {
                    pTVar4 = this.NANLNGMJAPP.transform;
                    pTVar4 = pTVar4.parent;
                    pGVar6 = pTVar4.gameObject;
                    UtilityClass.SetActiveSafe(pGVar6, false);
                    pSVar12 = string.Empty;
                }
            }
        }
        pUVar11.text = pSVar12;
        pTVar15 = this.NANLNGMJAPP.GetComponent<TweenScale>();
        this.HALIKHCCKLE = pTVar15;
        pTVar15.enabled = false;
        pTVar14 = TableManager.Instance;
        GVar18 = pTVar14.GetGameInfo(0x61b16, 0);
        this.HNCFEPOAJJP = GVar18.mValue01;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Damagedata_Best");
        var pUVar5_Tween = pTVar4.GetComponent<UIPlayTween>();
        this.IAJBPCNIJPH = pUVar5_Tween;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Damagedata_Best/Label_HP_Best");
        pUVar11 = pTVar4.GetComponent<UILabel>();
        this.PDCNFBAHOHI = pUVar11;
        pSVar12 = IOEECAEDGCN.ToString();
        pUVar11.text = pSVar12;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("Group_Damagedata_Best/Label_Totaldamage_Best");
        pUVar11 = pTVar4.GetComponent<UILabel>();
        pGVar13 = GameInfo.Instance;
        local_168 = pGVar13.CurrentStage;
        if (local_168.mStage_type != ESTAGE_TYPE.GUILD_WAR_BOSS)
        {
            pGVar13 = GameInfo.Instance;
            local_168 = pGVar13.CurrentStage;
            if (local_168.mStage_type != ESTAGE_TYPE.WORLD_BOSS)
            {
                pTVar4 = this.PDCNFBAHOHI.transform;
                pTVar4 = pTVar4.parent;
                pGVar6 = pTVar4.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, false);
                pSVar12 = string.Empty;
            } else
            {
                pTVar4 = this.PDCNFBAHOHI.transform;
                pTVar4 = pTVar4.parent;
                pGVar6 = pTVar4.gameObject;
                UtilityClass.SetActiveSafe(pGVar6, false);
                pTVar14 = TableManager.Instance;
                pSVar12 = pTVar14.GetDescription("guild_battle_05");
            }
        } else
        {
            pTVar4 = this.PDCNFBAHOHI.transform;
            pTVar4 = pTVar4.parent;
            pGVar6 = pTVar4.gameObject;
            UtilityClass.SetActiveSafe(pGVar6, false);
            pTVar14 = TableManager.Instance;
            pSVar12 = pTVar14.GetDescription("guild_battle_05");
        }
        pUVar11.text = pSVar12;
        pTVar15 = this.PDCNFBAHOHI.GetComponent<TweenScale>();
        this.AODMBDBFCGH = pTVar15;
        pTVar15.enabled = false;
        pTVar4 = this.transform;
        pTVar4 = pTVar4.Find("UI_QA_Test_Ability");
        pGVar6 = pTVar4.gameObject;
        this.LGIHHKGHMEA = pGVar6;
        pTVar4 = pGVar6.transform;
        pTVar4 = pTVar4.Find("Label_HP/Label_Num01");
        pUVar11 = pTVar4.GetComponent<UILabel>();
        this.GNGNHJCEIIG = pUVar11;
        pTVar4 = this.LGIHHKGHMEA.transform;
        pTVar4 = pTVar4.Find("Label_HP/Label_Num02");
        pUVar11 = pTVar4.GetComponent<UILabel>();
        this.OALIDDKJODG = pUVar11;
        pTVar4 = this.LGIHHKGHMEA.transform;
        pTVar4 = pTVar4.Find("Label_Attact/Label_Num");
        pUVar11 = pTVar4.GetComponent<UILabel>();
        this.LBJOFAHHBBK = pUVar11;
        pTVar4 = this.LGIHHKGHMEA.transform;
        pTVar4 = pTVar4.Find("Label_Defense/Label_Num");
        pUVar11 = pTVar4.GetComponent<UILabel>();
        this.BJMHGFOIIJI = pUVar11;
        pTVar4 = this.LGIHHKGHMEA.transform;
        pTVar4 = pTVar4.Find("Label_PincerAttact/Label_Num");
        pUVar11 = pTVar4.GetComponent<UILabel>();
        this.CMKNOLDNGBB = pUVar11;
        pTVar4 = this.LGIHHKGHMEA.transform;
        pTVar4 = pTVar4.Find("Label_FatalityRate/Label_Num");
        pUVar11 = pTVar4.GetComponent<UILabel>();
        this.AMHAENFLHPD = pUVar11;
        pTVar4 = this.LGIHHKGHMEA.transform;
        pTVar4 = pTVar4.Find("Label_CriticalityDamage/Label_Num");
        pUVar11 = pTVar4.GetComponent<UILabel>();
        this.FOPHIPBCEGE = pUVar11;
        pTVar4 = this.LGIHHKGHMEA.transform;
        pTVar4 = pTVar4.Find("Label_Accuracy/Label_Num");
        pUVar11 = pTVar4.GetComponent<UILabel>();
        this.EOOKGMPLPLG = pUVar11;
        pTVar4 = this.LGIHHKGHMEA.transform;
        pTVar4 = pTVar4.Find("Label_Resistance/Label_Num");
        pUVar11 = pTVar4.GetComponent<UILabel>();
        this.BAOCLBPCOKF = pUVar11;
        if ((this.LGIHHKGHMEA) != (null))
        {
            pTVar4 = this.LGIHHKGHMEA.transform;
            pTVar4 = pTVar4.Find("Label_CriticalResistance/Label_Num");
            pUVar11 = pTVar4.GetComponent<UILabel>();
            this.ICNJIEFMHCB = pUVar11;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("UI_QA_Test_Power");
            pGVar6 = pTVar4.gameObject;
            this.PADDKGCHLAF = pGVar6;
            pTVar4 = pGVar6.transform;
            pTVar4 = pTVar4.Find("Label_Power/Label_Num");
            pUVar11 = pTVar4.GetComponent<UILabel>();
            this.NCABGAFLHPJ = pUVar11;
            pTVar4 = this.transform;
            pTVar4 = pTVar4.Find("UI_QA_Test_Shield");
            pGVar6 = pTVar4.gameObject;
            this.NCFLDDDPIDE = pGVar6;
            pTVar4 = pGVar6.transform;
            pTVar4 = pTVar4.Find("Label_HP");
            pUVar11 = pTVar4.GetComponent<UILabel>();
            this.FPHOFBGECDE = pUVar11;
            pTVar4 = this.NCFLDDDPIDE.transform;
            pTVar4 = pTVar4.Find("Label_Shield");
            pUVar11 = pTVar4.GetComponent<UILabel>();
            this.LHGBFDFLIFC = pUVar11;
            if ((this.LGIHHKGHMEA) != (null))
            {
                this.LGIHHKGHMEA.SetActive(false);
                return;
            }
        }
    }

    public IEnumerator DoDamagedAni(BattlePawn battlePawn)
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        int iVar1;
        GameDefine.EMultiHPType GVar3;
        int iVar4;
        BattlePawnStatus pBVar5;
        UIWidget pUVar6;
        UIProgressBar pUVar9;
        BattlePawn pBVar10;
        UIProgressBar[] pUVar11;
        int iVar12;
        UI_Battle_BossHp pUVar13;
        int iVar14;
        float fVar15;
        float fVar16;
        float fVar17;
        float fVar18;
        float fVar20;
        Color CVar21;
        Color LNENGBAHBKI;
        Color LNENGBAHBKI_00;
        Color LNENGBAHBKI_01;
        Color CStack_80;
        float uVar19;
        float uVar2;

        GameDefine.EMultiHPType GIMPAHDIMGB = EMultiHPType.NONE;
        int AGOEKLNLKJA = 0;
        int FPHJIADCHDB = 0;
        int BCHMGOAPOLM = 0;
        float INMKHNCABPI = 0;
        float HHBHMJKJNKL = 0;
        int JOBGKIDDKGI = 0;

        while (true)
        {
            iVar12 = DKPPOLODFOJ;
            pUVar13 = this;
            if ((iVar12) == (2))
            {
                DKPPOLODFOJ = -(1);
                pUVar11 = pUVar13.DICKHPENJEO;
                fVar18 = pUVar11[0].value;
                if ((0.0) < (fVar18))
                {
                    fVar18 = (AGOEKLNLKJA) / (BCHMGOAPOLM);
                    if ((JOBGKIDDKGI) == (FPHJIADCHDB))
                    {
                        pUVar11 = pUVar13.DICKHPENJEO;
                        fVar15 = pUVar11[0].value;
                        if ((fVar15) <= (fVar18))
                        {
                            fVar15 = pUVar13.JNLPDNHPKHJ.value;
                            if ((fVar15) <= (fVar18))
                            {
                                iVar12 = FPHJIADCHDB;
                                iVar4 = (JOBGKIDDKGI) + (-(1));
                                JOBGKIDDKGI = iVar4;
                                if ((iVar12) <= (iVar4))
                                {
                                    pUVar13.IIFKFICLNAN = iVar4;
                                    HNDLHAEMIJF = null;
                                    DKPPOLODFOJ = 1;
                                    yield return HNDLHAEMIJF; continue;
                                }
                                pBVar10 = battlePawn;
                                pBVar5 = pBVar10.GetStatus();
                                iVar4 = pBVar5.GetHPValue_Current();
                                pUVar13.IOEECAEDGCN = iVar4;
                                pBVar10 = battlePawn;
                                iVar4 = pBVar10.GetMultiHPCount_Current();
                                pUVar13.IIFKFICLNAN = iVar4;
                                pUVar11 = pUVar13.DICKHPENJEO;
                                if ((pUVar11) != (null))
                                {
                                    fVar18 = (pUVar13.IOEECAEDGCN) / (BCHMGOAPOLM);
                                    if ((pUVar11[0]) != (null))
                                    {
                                        pUVar11[0].value = fVar18;
                                        if ((pUVar13.JNLPDNHPKHJ) != (null))
                                        {
                                            pUVar13.JNLPDNHPKHJ.value = fVar18;
                                            yield break;
                                        }
                                    }
                                }
                            }
                        }
                        continue;
                    }
                    iVar12 = FPHJIADCHDB;
                    iVar14 = JOBGKIDDKGI;
                    if ((iVar12) < (iVar14))
                    {
                        pUVar11 = pUVar13.DICKHPENJEO;
                        pUVar9 = pUVar11[0];
                        fVar15 = pUVar9.value;
                        fVar20 = INMKHNCABPI;
                        fVar16 = Time.deltaTime;
                        if ((iVar12) == (iVar14))
                        {
                            pUVar11 = pUVar13.DICKHPENJEO;
                            fVar17 = pUVar11[0].value;
                            fVar20 = Mathf.Min((fVar20) * (fVar16), (fVar17) - (fVar18));
                        }
                        else
                        {
                            fVar20 = (fVar20) * (fVar16);
                        }
                        pUVar9.value = (fVar15) - (fVar20);
                    }
                    else
                    {
                        pUVar11 = pUVar13.DICKHPENJEO;
                        fVar15 = pUVar11[0].value;
                        if ((fVar18) <= (fVar15))
                        {
                            iVar12 = FPHJIADCHDB;
                            iVar14 = JOBGKIDDKGI;
                            pUVar11 = pUVar13.DICKHPENJEO;
                            pUVar9 = pUVar11[0];
                            fVar15 = pUVar9.value;
                            fVar20 = INMKHNCABPI;
                            fVar16 = Time.deltaTime;
                            if ((iVar12) == (iVar14))
                            {
                                pUVar11 = pUVar13.DICKHPENJEO;
                                fVar17 = pUVar11[0].value;
                                fVar20 = Mathf.Min((fVar20) * (fVar16), (fVar17) - (fVar18));
                            }
                            else
                            {
                                fVar20 = (fVar20) * (fVar16);
                            }
                            pUVar9.value = (fVar15) - (fVar20);
                            iVar12 = FPHJIADCHDB;
                            iVar14 = JOBGKIDDKGI;
                            if ((iVar14) <= (iVar12))
                            {
                                fVar15 = pUVar13.JNLPDNHPKHJ.value;
                                if ((fVar15) < (fVar18))
                                {
                                    HNDLHAEMIJF = null;
                                    DKPPOLODFOJ = 2;
                                    yield return HNDLHAEMIJF; continue;
                                }
                                iVar12 = FPHJIADCHDB;
                                iVar14 = JOBGKIDDKGI;
                            }
                            pUVar9 = pUVar13.JNLPDNHPKHJ;
                            fVar15 = pUVar9.value;
                            fVar20 = HHBHMJKJNKL;
                            fVar16 = Time.deltaTime;
                            if ((iVar12) == (iVar14))
                            {
                                fVar17 = pUVar13.JNLPDNHPKHJ.value;
                                fVar20 = Mathf.Min((fVar20) * (fVar16), (fVar17) - (fVar18));
                            }
                            else
                            {
                                fVar20 = (fVar20) * (fVar16);
                            }
                            pUVar9.value = (fVar15) - (fVar20);
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 2;
                            yield return HNDLHAEMIJF; continue;
                        }
                    }
                    iVar12 = FPHJIADCHDB;
                    iVar14 = JOBGKIDDKGI;
                    if ((iVar14) <= (iVar12))
                    {
                        fVar15 = pUVar13.JNLPDNHPKHJ.value;
                        if ((fVar15) < (fVar18))
                        {
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 2;
                            yield return HNDLHAEMIJF; continue;
                        }
                        iVar12 = FPHJIADCHDB;
                        iVar14 = JOBGKIDDKGI;
                    }
                    pUVar9 = pUVar13.JNLPDNHPKHJ;
                    fVar15 = pUVar9.value;
                    fVar20 = HHBHMJKJNKL;
                    fVar16 = Time.deltaTime;
                    if ((iVar12) == (iVar14))
                    {
                        fVar17 = pUVar13.JNLPDNHPKHJ.value;
                        fVar20 = Mathf.Min((fVar20) * (fVar16), (fVar17) - (fVar18));
                    }
                    else
                    {
                        fVar20 = (fVar20) * (fVar16);
                    }
                    pUVar9.value = (fVar15) - (fVar20);
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 2;
                    yield return HNDLHAEMIJF; continue;
                }
                fVar18 = pUVar13.JNLPDNHPKHJ.value;
                if ((0.0) < (fVar18))
                {
                    fVar18 = (AGOEKLNLKJA) / (BCHMGOAPOLM);
                    if ((JOBGKIDDKGI) == (FPHJIADCHDB))
                    {
                        pUVar11 = pUVar13.DICKHPENJEO;
                        fVar15 = pUVar11[0].value;
                        if ((fVar15) <= (fVar18))
                        {
                            fVar15 = pUVar13.JNLPDNHPKHJ.value;
                            if ((fVar15) <= (fVar18))
                            {
                                iVar12 = FPHJIADCHDB;
                                iVar4 = (JOBGKIDDKGI) + (-(1));
                                JOBGKIDDKGI = iVar4;
                                if ((iVar12) <= (iVar4))
                                {
                                    pUVar13.IIFKFICLNAN = iVar4;
                                    HNDLHAEMIJF = null;
                                    DKPPOLODFOJ = 1;
                                    yield return HNDLHAEMIJF; continue;
                                }
                                pBVar10 = battlePawn;
                                pBVar5 = pBVar10.GetStatus();
                                iVar4 = pBVar5.GetHPValue_Current();
                                pUVar13.IOEECAEDGCN = iVar4;
                                pBVar10 = battlePawn;
                                iVar4 = pBVar10.GetMultiHPCount_Current();
                                pUVar13.IIFKFICLNAN = iVar4;
                                pUVar11 = pUVar13.DICKHPENJEO;
                                if ((pUVar11) != (null))
                                {
                                    fVar18 = (pUVar13.IOEECAEDGCN) / (BCHMGOAPOLM);
                                    if ((pUVar11[0]) != (null))
                                    {
                                        pUVar11[0].value = fVar18;
                                        if ((pUVar13.JNLPDNHPKHJ) != (null))
                                        {
                                            pUVar13.JNLPDNHPKHJ.value = fVar18;
                                            yield break;
                                        }
                                    }
                                }
                            }
                        }
                        continue;
                    }
                    iVar12 = FPHJIADCHDB;
                    iVar14 = JOBGKIDDKGI;
                    if ((iVar12) < (iVar14))
                    {
                        pUVar11 = pUVar13.DICKHPENJEO;
                        pUVar9 = pUVar11[0];
                        fVar15 = pUVar9.value;
                        fVar20 = INMKHNCABPI;
                        fVar16 = Time.deltaTime;
                        if ((iVar12) == (iVar14))
                        {
                            pUVar11 = pUVar13.DICKHPENJEO;
                            fVar17 = pUVar11[0].value;
                            fVar20 = Mathf.Min((fVar20) * (fVar16), (fVar17) - (fVar18));
                        }
                        else
                        {
                            fVar20 = (fVar20) * (fVar16);
                        }
                        pUVar9.value = (fVar15) - (fVar20);
                    }
                    else
                    {
                        pUVar11 = pUVar13.DICKHPENJEO;
                        fVar15 = pUVar11[0].value;
                        if ((fVar18) <= (fVar15))
                        {
                            iVar12 = FPHJIADCHDB;
                            iVar14 = JOBGKIDDKGI;
                            pUVar11 = pUVar13.DICKHPENJEO;
                            pUVar9 = pUVar11[0];
                            fVar15 = pUVar9.value;
                            fVar20 = INMKHNCABPI;
                            fVar16 = Time.deltaTime;
                            if ((iVar12) == (iVar14))
                            {
                                pUVar11 = pUVar13.DICKHPENJEO;
                                fVar17 = pUVar11[0].value;
                                fVar20 = Mathf.Min((fVar20) * (fVar16), (fVar17) - (fVar18));
                            }
                            else
                            {
                                fVar20 = (fVar20) * (fVar16);
                            }
                            pUVar9.value = (fVar15) - (fVar20);
                            iVar12 = FPHJIADCHDB;
                            iVar14 = JOBGKIDDKGI;
                            if ((iVar14) <= (iVar12))
                            {
                                fVar15 = pUVar13.JNLPDNHPKHJ.value;
                                if ((fVar15) < (fVar18))
                                {
                                    HNDLHAEMIJF = null;
                                    DKPPOLODFOJ = 2;
                                    yield return HNDLHAEMIJF; continue;
                                }
                                iVar12 = FPHJIADCHDB;
                                iVar14 = JOBGKIDDKGI;
                            }
                            pUVar9 = pUVar13.JNLPDNHPKHJ;
                            fVar15 = pUVar9.value;
                            fVar20 = HHBHMJKJNKL;
                            fVar16 = Time.deltaTime;
                            if ((iVar12) == (iVar14))
                            {
                                fVar17 = pUVar13.JNLPDNHPKHJ.value;
                                fVar20 = Mathf.Min((fVar20) * (fVar16), (fVar17) - (fVar18));
                            }
                            else
                            {
                                fVar20 = (fVar20) * (fVar16);
                            }
                            pUVar9.value = (fVar15) - (fVar20);
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 2;
                            yield return HNDLHAEMIJF; continue;
                        }
                    }
                    iVar12 = FPHJIADCHDB;
                    iVar14 = JOBGKIDDKGI;
                    if ((iVar14) <= (iVar12))
                    {
                        fVar15 = pUVar13.JNLPDNHPKHJ.value;
                        if ((fVar15) < (fVar18))
                        {
                            HNDLHAEMIJF = null;
                            DKPPOLODFOJ = 2;
                            yield return HNDLHAEMIJF; continue;
                        }
                        iVar12 = FPHJIADCHDB;
                        iVar14 = JOBGKIDDKGI;
                    }
                    pUVar9 = pUVar13.JNLPDNHPKHJ;
                    fVar15 = pUVar9.value;
                    fVar20 = HHBHMJKJNKL;
                    fVar16 = Time.deltaTime;
                    if ((iVar12) == (iVar14))
                    {
                        fVar17 = pUVar13.JNLPDNHPKHJ.value;
                        fVar20 = Mathf.Min((fVar20) * (fVar16), (fVar17) - (fVar18));
                    }
                    else
                    {
                        fVar20 = (fVar20) * (fVar16);
                    }
                    pUVar9.value = (fVar15) - (fVar20);
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 2;
                    yield return HNDLHAEMIJF; continue;
                }
                if ((GIMPAHDIMGB) == EMultiHPType.COUNT)
                {
                    if ((1) < (JOBGKIDDKGI))
                    {
                        pUVar11 = pUVar13.DICKHPENJEO;
                        pUVar11[0].value = 1.0f;
                        pUVar13.JNLPDNHPKHJ.value = 1.0f;
                        pUVar13.GPDMKIPAJPE.SetNextColor();
                    }
                }
                else if (GIMPAHDIMGB == EMultiHPType.INFINITE)
                {
                    pUVar11 = pUVar13.DICKHPENJEO;
                    pUVar11[0].value = 1.0f;
                    pUVar13.JNLPDNHPKHJ.value = 1.0f;
                    pUVar13.GPDMKIPAJPE.SetNextColor();
                }
                iVar12 = FPHJIADCHDB;
                iVar4 = (JOBGKIDDKGI) + (-(1));
            }
            else
            {
                if ((iVar12) == (1))
                {
                    DKPPOLODFOJ = -(1);
                    pUVar11 = pUVar13.DICKHPENJEO;
                    pUVar6 = pUVar11[0].foregroundWidget;
                    if ((GIMPAHDIMGB) == (0))
                    {
                        CStack_80 = new(1, 0, 0);
                    }
                    else
                    {
                        CStack_80 = pUVar13.GPDMKIPAJPE.GetCurColor();
                    }
                    pUVar6.color = CStack_80;
                    pUVar11 = pUVar13.DICKHPENJEO;
                    pUVar6 = pUVar11[1].foregroundWidget;
                    CVar21 = pUVar13.GPDMKIPAJPE.GetNextColor();
                    LNENGBAHBKI = CVar21;
                    pUVar6.color = LNENGBAHBKI;
                    pUVar11 = pUVar13.DICKHPENJEO;
                    pUVar6 = pUVar11[1].foregroundWidget;
                    uVar2 = 0;
                    if ((0) < ((JOBGKIDDKGI) + (-(1))))
                    {
                        uVar2 = 1.0f;
                    }
                    pUVar6.alpha = uVar2;
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 2;
                    yield return HNDLHAEMIJF; continue;
                }
                if ((iVar12) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                GVar3 = battlePawn.GetMultiHPType();
                GIMPAHDIMGB = GVar3;
                pBVar5 = battlePawn.GetStatus();
                iVar4 = pBVar5.GetHPValue_Current();
                AGOEKLNLKJA = iVar4;
                iVar4 = battlePawn.GetMultiHPCount_Current();
                FPHJIADCHDB = iVar4;
                pBVar5 = battlePawn.GetStatus();
                iVar4 = pBVar5.GetHPValue_Origin();
                BCHMGOAPOLM = iVar4;
                if (GIMPAHDIMGB != EMultiHPType.INFINITE)
                {
                    iVar12 = pUVar13.IIFKFICLNAN;
                    if ((iVar12) == (0))
                    {
                        iVar12 = 1;
                    }
                    pUVar13.IIFKFICLNAN = iVar12;
                    iVar12 = FPHJIADCHDB;
                    if ((iVar12) == (0))
                    {
                        iVar12 = 1;
                    }
                    FPHJIADCHDB = iVar12;
                }
                iVar12 = FPHJIADCHDB;
                iVar14 = BCHMGOAPOLM;
                iVar1 = ((pUVar13.IOEECAEDGCN) + ((iVar14) * ((pUVar13.IIFKFICLNAN) - (iVar12)))) - (AGOEKLNLKJA);
                if ((iVar1) < (1))
                {
                    pUVar11 = pUVar13.DICKHPENJEO;
                    fVar18 = (AGOEKLNLKJA) / (iVar14);
                    uVar19 = fVar18;
                    pUVar11[0].value = fVar18;
                    pUVar13.JNLPDNHPKHJ.value = fVar18;
                    pUVar11 = pUVar13.DICKHPENJEO;
                    pUVar6 = pUVar11[0].foregroundWidget;
                    if ((GIMPAHDIMGB) == (0))
                    {
                        CStack_80 = new(1, 0, 0);
                    }
                    else
                    {
                        CStack_80 = pUVar13.GPDMKIPAJPE.GetCurColor();
                    }
                    LNENGBAHBKI_00 = CStack_80;
                    pUVar6.color = LNENGBAHBKI_00;
                    pUVar11 = pUVar13.DICKHPENJEO;
                    pUVar6 = pUVar11[1].foregroundWidget;
                    CVar21 = pUVar13.GPDMKIPAJPE.GetNextColor();
                    LNENGBAHBKI_01 = CVar21;
                    pUVar6.color = LNENGBAHBKI_01;
                    pUVar11 = pUVar13.DICKHPENJEO;
                    pUVar6 = pUVar11[1].foregroundWidget;
                    uVar2 = 0;
                    if ((0) < ((FPHJIADCHDB) + (-(1))))
                    {
                        uVar2 = 1;
                    }
                    pUVar6.alpha = uVar2;
                    pBVar10 = battlePawn;
                    pBVar5 = pBVar10.GetStatus();
                    iVar4 = pBVar5.GetHPValue_Current();
                    pUVar13.IOEECAEDGCN = iVar4;
                    pBVar10 = battlePawn;
                    iVar4 = pBVar10.GetMultiHPCount_Current();
                    pUVar13.IIFKFICLNAN = iVar4;
                    pUVar11 = pUVar13.DICKHPENJEO;
                    if ((pUVar11) != (null))
                    {
                        fVar18 = (pUVar13.IOEECAEDGCN) / (BCHMGOAPOLM);
                        if ((pUVar11[0]) != (null))
                        {
                            pUVar11[0].value = fVar18;
                            if ((pUVar13.JNLPDNHPKHJ) != (null))
                            {
                                pUVar13.JNLPDNHPKHJ.value = fVar18;
                                yield break;
                            }
                        }
                    }
                    continue;
                }
                fVar18 = ((iVar1) / (iVar14)) * (5.5f);
                INMKHNCABPI = fVar18;
                HHBHMJKJNKL = (fVar18) / (5.5f);
                iVar4 = pUVar13.IIFKFICLNAN;
            }
            JOBGKIDDKGI = iVar4;
            if ((iVar12) <= (iVar4))
            {
                pUVar13.IIFKFICLNAN = iVar4;
                HNDLHAEMIJF = null;
                DKPPOLODFOJ = 1;
                yield return HNDLHAEMIJF; continue;
            }
            pBVar10 = battlePawn;
            pBVar5 = pBVar10.GetStatus();
            iVar4 = pBVar5.GetHPValue_Current();
            pUVar13.IOEECAEDGCN = iVar4;
            pBVar10 = battlePawn;
            iVar4 = pBVar10.GetMultiHPCount_Current();
            pUVar13.IIFKFICLNAN = iVar4;
            pUVar11 = pUVar13.DICKHPENJEO;
            if ((pUVar11) != (null))
            {
                fVar18 = (pUVar13.IOEECAEDGCN) / (BCHMGOAPOLM);
                if ((pUVar11[0]) != (null))
                {
                    pUVar11[0].value = fVar18;
                    if ((pUVar13.JNLPDNHPKHJ) != (null))
                    {
                        pUVar13.JNLPDNHPKHJ.value = fVar18;
                        yield break;
                    }
                }
            }
        }
    }

    public void SetShield(int AEFDBCOBABA, bool OHEFFFCCAHP)
    {
        GameObject BGPFPBHEKJL;
        int iVar1;
        BGPFPBHEKJL = this.KCKDADJIIEE.gameObject;
        UtilityClass.SetActiveSafe(BGPFPBHEKJL, (AEFDBCOBABA) != (0));
        if (OHEFFFCCAHP)
        {
            this.MDAIDABPPII = AEFDBCOBABA;
            iVar1 = AEFDBCOBABA;
        }
        else
        {
            iVar1 = this.MDAIDABPPII;
        }
        this.KCKDADJIIEE.value = (AEFDBCOBABA) / (iVar1);
        return;
    }

    public void SetSpell(BattlePawn AJJEPFPPHON)
    {
        bool bVar1;
        int iVar2;
        List<AppliedSpellStr> this_00;
        TableManager this_01;
        GameObject pGVar5;
        int index;
        int uVar7;
        UI_Battle_AppliedSpell[] pUVar8;
        UI_Battle_AppliedSpell pUVar9;
        Dictionary<int, AppliedSpellStr> pDVar10;
        AppliedSpellStr GStack_8f8;
        AppliedSpellStr GStack_740;
        AppliedSpellStr local_588;
        AppliedSpellStr GStack_3d0;
        AppliedSpellStr local_218;

        this_00 = UIUtilityClass.GetSortedAppliedSpells(AJJEPFPPHON);
        uVar7 = 0;
        while (true)
        {
            if ((this.PIOLBHIEADE.Length) <= (uVar7))
            {
                break;
            }
            pUVar8 = this.PIOLBHIEADE;
            pGVar5 = pUVar8[uVar7].gameObject;
            UtilityClass.SetActiveSafe(pGVar5, false);
            uVar7 = (uVar7) + (1);
        }
        this_01 = TableManager.Instance;
        bVar1 = this_01.IsBlockedFunctionControl("103003");
        if (bVar1)
        {
            uVar7 = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                if (((0xb) < (uVar7)) || ((iVar2) <= (uVar7)))
                {
                    break;
                }
                pUVar8 = this.PIOLBHIEADE;
                pUVar9 = pUVar8[uVar7];
                local_218 = this_00[uVar7];
                GStack_8f8 = local_218;
                pUVar9.SetData(GStack_8f8, ShowSpellInfo);
                pDVar10 = this.KJPKJOHFADL;
                local_588 = this_00[uVar7];
                bVar1 = pDVar10.ContainsKey(local_588.mUID);
                if (!(bVar1))
                {
                    pDVar10 = this.KJPKJOHFADL;
                    local_588 = this_00[uVar7];
                    iVar2 = local_588.mUID;
                    GStack_740 = this_00[uVar7];
                    local_218 = GStack_740;
                    pDVar10.Add(iVar2, local_218);
                }
                pUVar8 = this.PIOLBHIEADE;
                pGVar5 = pUVar8[uVar7].gameObject;
                UtilityClass.SetActiveSafe(pGVar5, true);
                uVar7 = (uVar7) + (1);
            }
        }
        else
        {
            index = 0;
            uVar7 = 0;
            while (true)
            {
                iVar2 = this_00.Count;
                if (((0xb) < (uVar7)) || ((iVar2) <= (index)))
                {
                    break;
                }
                pUVar8 = this.PIOLBHIEADE;
                pUVar9 = pUVar8[uVar7];
                local_218 = this_00[index];
                GStack_3d0 = local_218;
                bVar1 = pUVar9.SetData(GStack_3d0, ShowSpellInfo);
                if (bVar1)
                {
                    pUVar8 = this.PIOLBHIEADE;
                    pGVar5 = pUVar8[uVar7].gameObject;
                    UtilityClass.SetActiveSafe(pGVar5, true);
                    uVar7 = (uVar7) + (1);
                }
                pDVar10 = this.KJPKJOHFADL;
                local_218 = this_00[index];
                bVar1 = pDVar10.ContainsKey(local_218.mUID);
                if (!(bVar1))
                {
                    pDVar10 = this.KJPKJOHFADL;
                    local_588 = this_00[index];
                    iVar2 = local_588.mUID;
                    GStack_740 = this_00[index];
                    local_218 = GStack_740;
                    pDVar10.Add(iVar2, local_218);
                }
                index = (index) + (1);
            }
        }
        return;
    }

    public void ShowSpellInfo()
    {
        bool bVar1;
        GameObject this_00;
        IEnumerator routine;

        this_00 = this.gameObject;
        bVar1 = this_00.activeSelf;
        if (bVar1)
        {
            routine = this.StartShowSpellInfo();
            this.StartCoroutine(routine);
            return;
        }
        return;
    }

    public IEnumerator StartShowSpellInfo()
    {
        int DKPPOLODFOJ = 0;
        object HNDLHAEMIJF = null;

        bool bVar1;
        Collider this_00;
        UI_Battle_AppliedSpell x;
        UI_Battle_AppliedSpell y;
        UI_Battle_SpellInfo this_01;
        UI_Battle_BossHp pUVar2;
        AppliedSpellStr GStack_3b0;
        UI_Battle_AppliedSpell DDKNGJMBFDF = null;

        while (true)
        {
            pUVar2 = this;
            if ((DKPPOLODFOJ) == (1))
            {
                DKPPOLODFOJ = -(1);
            }
            else
            {
                if ((DKPPOLODFOJ) != (0))
                {
                    yield break;
                }
                DKPPOLODFOJ = -(1);
                DDKNGJMBFDF = null;
            }
            this_00 = Inlined.FUN_0161ee04(UICamera.lastHit);
            x = this_00.GetComponent<UI_Battle_AppliedSpell>();
            bVar1 = x != null;
            if (bVar1)
            {
                y = DDKNGJMBFDF;
                bVar1 = x != y;
                if (bVar1)
                {
                    this_01 = pUVar2.LIFKBOKJIDF;
                    var auStack_1f8 = x._BDENEAPNLOF_k__BackingField;
                    GStack_3b0 = auStack_1f8;
                    this_01.SetData(GStack_3b0);
                    DDKNGJMBFDF = x;
                }
            }
            bVar1 = x == null;
            if (!(bVar1))
            {
                bVar1 = UtilityClass.GetMouseButtonUp();
                if (!(bVar1))
                {
                    HNDLHAEMIJF = null;
                    DKPPOLODFOJ = 1;
                    yield return HNDLHAEMIJF; continue;
                }
            }
            if ((pUVar2.LIFKBOKJIDF) != (null))
            {
                pUVar2.LIFKBOKJIDF.FadeOut();
                yield break;
            }
        }
    }

    public void ShowHpText(bool ONABENKMFJP)
    {
        GameInfo this_00;
        Transform pTVar1;
        GameObject BGPFPBHEKJL;
        StageStr GStack_128;
        this_00 = GameInfo.Instance;
        GStack_128 = this_00.CurrentStage;
        if (GStack_128.mStage_type != ESTAGE_TYPE.REALTIME_PVP_STAGE && GStack_128.mStage_type != ESTAGE_TYPE.FRIENDSHIP_BATTLE && GStack_128.mStage_type != ESTAGE_TYPE.WEEK && GStack_128.mStage_type != ESTAGE_TYPE.WORLD_BOSS)
        {
            pTVar1 = this.NANLNGMJAPP.transform;
            pTVar1 = pTVar1.parent;
            BGPFPBHEKJL = pTVar1.gameObject;
            UtilityClass.SetActiveSafe(BGPFPBHEKJL, ONABENKMFJP);
        }
        return;
    }
}