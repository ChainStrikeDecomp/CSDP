using System.Collections.Generic;
using UnityEngine;
using static EventDelegate;

public class UI_Battle_Damage : MonoBehaviour
{
    private Camera NPOOICPFOPE;
    private UIPlayTween KBAIKKALGIM;
    private UILabel GOPLGLDLDDO;
    private UILabel JEDPACACOPO;
    private UILabel FDGFFPGECGF;
    private Spell_WithValue ACIDIJJMNLF;
    private DamageCritical PCKAJMJCKCC;
    private Notify HDMBABNAMBK;
    private Vector3 BDBIMBDFEOI;
    private bool GHFBFNBOAMI;
    private BattlePawn FILHEECGAEO;
    private int LAKCHBIFDOA;
    private bool _EHMACIIIMED_k__BackingField;

    public struct Spell_WithValue
    {
        public GameObject mGoThis;
        public UILabel mLbValue;
        public UILabel mLbName;
    }

    public struct DamageCritical
    {
        public GameObject mGoThis;
        public UILabel mLbValue;
        public UILabel mLbValueAdded;
    }

    public struct Notify
    {
        public GameObject mGoThis;
        public UISprite mSpIcon;
        public UILabel mLbSkillName;
    }

    public void MoveToTarget()
    {
        bool bVar1;
        Camera pCVar2;
        BattlePartyManager this_00;
        Transform this_01;
        BattlePawn x;
        Camera this_02;
        int iVar3;
        Vector3 VVar10;
        Vector3 b;
        Vector3 VVar11;

        x = this.FILHEECGAEO;
        bVar1 = x != null;
        if (bVar1)
        {
            pCVar2 = Camera.main;
            bVar1 = pCVar2 != null;
            if (bVar1)
            {
                if ((this._EHMACIIIMED_k__BackingField) == (false))
                {
                    pCVar2 = null;
                }
                else
                {
                    this_00 = BattlePartyManager.Instance;
                    pCVar2 = this_00.GetCurSkillCamera();
                }
                bVar1 = pCVar2 == null;
                if (bVar1)
                {
                    pCVar2 = Camera.main;
                }
                this_02 = this.NPOOICPFOPE;
                VVar10 = this.BDBIMBDFEOI;
                VVar11 = this.FILHEECGAEO.GetOffsetForUISpell();
                b = VVar11;
                VVar10 += b;
                VVar10 = pCVar2.WorldToViewportPoint(VVar10);
                VVar10 = this_02.ViewportToWorldPoint(VVar10);
                VVar11.x = VVar10.x;
                iVar3 = this.LAKCHBIFDOA;
                this_01 = this.transform;
                VVar11.y = (VVar10.y) + ((iVar3) * (0.05f));
                VVar11.z = 0.0f;
                this_01.position = VVar11;
                return;
            }
        }
        return;
    }

    public void Update()
    {
        MoveToTarget();
    }

    public void Init(Camera ABNFLBGGMOM)
    {
        GameObject pGVar1;
        UIPlayTween pUVar2;
        Transform pTVar3;
        UILabel pUVar4;
        UISprite pUVar5;
        TableManager this_01;
        string LNENGBAHBKI;

        pGVar1 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        this.NPOOICPFOPE = ABNFLBGGMOM;
        pUVar2 = this.GetComponent<UIPlayTween>();
        this.KBAIKKALGIM = pUVar2;
        EventDelegate.Set(pUVar2.onFinished, _Init_b__20_0);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("SpellName");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.GOPLGLDLDDO = pUVar4;
        pGVar1 = pUVar4.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("SpellName_WithValue");
        pGVar1 = pTVar3.gameObject;
        this.ACIDIJJMNLF.mGoThis = pGVar1;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("SpellName_WithValue/Name");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.ACIDIJJMNLF.mLbName = pUVar4;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("SpellName_WithValue/Value");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.ACIDIJJMNLF.mLbValue = pUVar4;
        UtilityClass.SetActiveSafe(this.ACIDIJJMNLF.mGoThis, false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Value_Critical");
        pGVar1 = pTVar3.gameObject;
        this.PCKAJMJCKCC.mGoThis = pGVar1;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Value_Critical");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.PCKAJMJCKCC.mLbValue = pUVar4;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Value_Critical/Additive");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.PCKAJMJCKCC.mLbValueAdded = pUVar4;
        UtilityClass.SetActiveSafe(this.PCKAJMJCKCC.mGoThis, false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Value_Damage");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.JEDPACACOPO = pUVar4;
        pGVar1 = pUVar4.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("NotifySkill");
        pGVar1 = pTVar3.gameObject;
        this.HDMBABNAMBK.mGoThis = pGVar1;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("NotifySkill/Frame/SkillIcon");
        pUVar5 = pTVar3.GetComponent<UISprite>();
        this.HDMBABNAMBK.mSpIcon = pUVar5;
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("NotifySkill/SkillName");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.HDMBABNAMBK.mLbSkillName = pUVar4;
        UtilityClass.SetActiveSafe(this.HDMBABNAMBK.mGoThis, false);
        pTVar3 = this.transform;
        pTVar3 = pTVar3.Find("Miss");
        pUVar4 = pTVar3.GetComponent<UILabel>();
        this.FDGFFPGECGF = pUVar4;
        this_01 = TableManager.Instance;
        LNENGBAHBKI = this_01.GetDescription("battle0037");
        pUVar4.text = LNENGBAHBKI;
        pGVar1 = this.FDGFFPGECGF.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        return;
    }

    public void _Init_b__20_0()
    {
        GameObject pGVar1;

        pGVar1 = this.KBAIKKALGIM.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.GOPLGLDLDDO.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        pGVar1 = this.JEDPACACOPO.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        UtilityClass.SetActiveSafe(this.ACIDIJJMNLF.mGoThis, false);
        UtilityClass.SetActiveSafe(this.PCKAJMJCKCC.mGoThis, false);
        UtilityClass.SetActiveSafe(this.HDMBABNAMBK.mGoThis, false);
        pGVar1 = this.FDGFFPGECGF.gameObject;
        UtilityClass.SetActiveSafe(pGVar1, false);
        this.GHFBFNBOAMI = false;
        this.LAKCHBIFDOA = 0;
        return;
    }

}