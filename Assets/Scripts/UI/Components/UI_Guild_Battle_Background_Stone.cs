using UnityEngine;

public class UI_Guild_Battle_Background_Stone : MonoBehaviour
{
    private UI_Guild_Battle_Background MKPKINNLJFM;
    private UI_Guild_Battle_Stat KGGHMJMPDAL;
    private GameObject BCPFBEJLAKP;
    private GameObject MNNFIOPAEHD;
    private GameObject KCMCOACNOPC;
    private GameObject NFJIEBGHLBH;
    private int LAKCHBIFDOA;
    private MeshRenderer[] NNJAAOHPHDB;
    private TweenRate GKNCNEIMAGG;

    public void Init(UI_Guild_Battle_Background HBDFEDKCEIE, UI_Guild_Battle_Stat KEKDNOLEMIH)
    {
        Transform pTVar1;
        GameObject pGVar2;
        MeshRenderer[] pUVar3;
        Material this_00;
        TweenRate pTVar5;
        int uVar6;
        GuildBattleLobbyBackGroundData pGVar7;

        this.MKPKINNLJFM = HBDFEDKCEIE;
        this.KGGHMJMPDAL = KEKDNOLEMIH;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("bg_fbx_guardstone");
        pGVar2 = pTVar1.gameObject;
        this.BCPFBEJLAKP = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("bg_fbx_guardstone_fail");
        pGVar2 = pTVar1.gameObject;
        this.MNNFIOPAEHD = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("fx/half");
        pGVar2 = pTVar1.gameObject;
        this.KCMCOACNOPC = pGVar2;
        pTVar1 = this.transform;
        pTVar1 = pTVar1.Find("fx/fail");
        pGVar2 = pTVar1.gameObject;
        this.NFJIEBGHLBH = pGVar2;
        pUVar3 = this.MNNFIOPAEHD.GetComponentsInChildren<MeshRenderer>();
        uVar6 = 0;
        while (true)
        {
            if ((pUVar3.Length) <= (uVar6))
            {
                pUVar3 = this.BCPFBEJLAKP.GetComponentsInChildren<MeshRenderer>();
                this.NNJAAOHPHDB = pUVar3;
                pTVar5 = this.GetComponent<TweenRate>();
                this.GKNCNEIMAGG = pTVar5;
                return;
            }
            if ((pUVar3[uVar6]) == (null))
            {
                break;
            }
            this_00 = pUVar3[uVar6].material;
            pGVar7 = this.MKPKINNLJFM.HKHKBIJKFJP;
            this_00.SetFloat(CommonRscEnumData.mID_DimmedShaderVariableName, pGVar7.failStoneDimmed);
            uVar6 = (uVar6) + (1);
        }
    }

    public void Update()
    {
        Color pCVar1;
        Color pCVar2;
        Color pCVar3;
        Material this_00;
        Color pCVar5;
        GuildBattleLobbyBackGroundData pGVar6;
        MeshRenderer[] pMVar7;
        UI_Guild_Battle_Background pUVar8;
        int uVar9;
        float b;
        float fVar14;
        float fVar15;
        float fVar16;
        float fVar17;
        Color a;
        Color value;

        pUVar8 = this.MKPKINNLJFM;
        pGVar6 = pUVar8.HKHKBIJKFJP;
        if ((pUVar8.GGGJBGHGDBM) == (0))
        {
            pCVar5 = pGVar6.outLineColorFriend;
            pCVar1 = pGVar6.outLineColorFriend;
            pCVar2 = pGVar6.outLineColorFriend;
            pCVar3 = pGVar6.outLineColorFriend;
        }
        else
        {
            pCVar5 = pGVar6.outLineColorEnemy;
            pCVar1 = pGVar6.outLineColorEnemy;
            pCVar2 = pGVar6.outLineColorEnemy;
            pCVar3 = pGVar6.outLineColorEnemy;
        }
        fVar14 = pCVar2.b;
        fVar15 = pCVar1.g;
        fVar17 = pCVar5.r;
        fVar16 = pCVar3.a;
        b = this.GKNCNEIMAGG.value;
        a.g = fVar15;
        a.r = fVar17;
        a.a = fVar16;
        a.b = fVar14;
        a = a * b;
        uVar9 = 0;
        while (true)
        {
            if ((this.NNJAAOHPHDB.Length) <= (uVar9))
            {
                return;
            }
            pMVar7 = this.NNJAAOHPHDB;
            if ((pMVar7.Length) <= (uVar9))
            {
                break;
            }
            this_00 = pMVar7[uVar9].material;
            value = a;
            this_00.SetColor(CommonRscEnumData.mID_CharacterRimColorName, value);
            uVar9 = (uVar9) + (1);
        }
    }
}