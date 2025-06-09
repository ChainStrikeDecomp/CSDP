using System;
using UnityEngine;

public class UI_GuildEmblem : MonoBehaviour
{
    private readonly Color[] FPKFOLLMNPC;
    private readonly Color[] GECENFFKNGI;
    private readonly Color[] IAPMFADCGKA;
    private Transform JJMOAMBLDHO;
    private UISprite[] PDKKJLDGLAN;
    private Frame[] BNOCKNLHLCI;
    private int MGAHPLNAENI; 
    private int PBAEAKDHEBN;
    private int OEOOABPMJDC;
    private int MHKHEDMGLNP;

    private struct Frame
    {
        public GameObject mGo;
        public UISprite[] mSpBack;
    }

    public void Awake()
    {
        Transform pTVar1;
        object pOVar2;
        string pSVar3;
        GameObject pGVar4;
        UISprite[] pUVar6;
        UISprite pUVar7;
        long lVar8;
        Frame[] pUVar9;
        int uVar10;
        Frame[] pUVar11;
        int iStack_68;
        int iStack_64;

        pTVar1 = this.transform;
        this.JJMOAMBLDHO = pTVar1;
        uVar10 = 0;
        while (true)
        {
            if ((this.PDKKJLDGLAN.Length) <= (uVar10))
            {
                break;
            }
            pTVar1 = this.JJMOAMBLDHO;
            pUVar6 = this.PDKKJLDGLAN;
            iStack_64 = (uVar10) + (1);
            pOVar2 = iStack_64.ToString();
            pSVar3 = UtilityClass.StrFormat("Symbol/{0:00}", pOVar2);
            pTVar1 = pTVar1.Find(pSVar3);
            pUVar7 = pTVar1.GetComponent<UISprite>();
            lVar8 = uVar10;
            uVar10 = (uVar10) + (1);
            pUVar6[lVar8] = pUVar7;
        }
        uVar10 = 0;
        while (true)
        {
            if ((this.BNOCKNLHLCI.Length) <= (uVar10))
            {
                return;
            }
            pUVar11 = this.BNOCKNLHLCI;
            pTVar1 = this.JJMOAMBLDHO;
            iStack_68 = (uVar10) + (1);
            pOVar2 = iStack_68.ToString();
            pSVar3 = UtilityClass.StrFormat("Frame{0:00}", pOVar2);
            pTVar1 = pTVar1.Find(pSVar3);
            pGVar4 = pTVar1.gameObject;
            pUVar11[uVar10].mGo = pGVar4;
            pUVar11 = this.BNOCKNLHLCI;
            pUVar6 = new UISprite[2];
            pUVar9 = this.BNOCKNLHLCI;
            pGVar4 = pUVar9[uVar10].mGo;
            pTVar1 = pGVar4.transform;
            pTVar1 = pTVar1.Find("Bg01");
            pUVar7 = pTVar1.GetComponent<UISprite>();
            pUVar6[0] = pUVar7;
            pUVar9 = this.BNOCKNLHLCI;
            if ((pUVar9) == (null))
            {
                break;
            }
            pGVar4 = pUVar9[uVar10].mGo;
            pTVar1 = pGVar4.transform;
            pTVar1 = pTVar1.Find("Bg02");
            pUVar7 = pTVar1.GetComponent<UISprite>();
            pUVar6[1] = pUVar7;
            pUVar11[uVar10].mSpBack = pUVar6;
            uVar10 = (uVar10) + (1);
        }
    }

    public UI_GuildEmblem()
    {
        Color[] pCVar1;
        UISprite[] pUVar3;
        Frame[] pUVar4;
        Color CStack_260;
        Color CStack_250;
        Color CStack_240;
        Color CStack_230;
        Color CStack_220;
        Color CStack_210;
        Color CStack_200;
        Color CStack_1f0;
        Color CStack_1e0;
        Color CStack_1d0;
        Color CStack_1c0;
        Color CStack_1b0;
        Color CStack_1a0;
        Color CStack_190;
        Color CStack_180;
        Color CStack_170;
        Color CStack_160;
        Color CStack_150;
        Color CStack_140;
        Color CStack_130;
        Color CStack_120;
        Color CStack_110;
        Color CStack_100;
        Color CStack_f0;
        Color CStack_e0;
        Color CStack_d0;
        Color CStack_c0;
        Color CStack_b0;
        Color CStack_a0;
        Color CStack_90;

        pCVar1 = new Color[10];
        CStack_90 = new(0.87f, 0.87f, 0.87f);
        pCVar1[0] = CStack_90;
        CStack_a0 = new(0.86f, 0.8f, 0.68f);
        pCVar1[1] = CStack_a0;
        CStack_b0 = new(1.0f, 0.52f, 0.52f);
        pCVar1[2] = CStack_b0;
        CStack_c0 = new(1.0f, 0.69f, 0.43f);
        pCVar1[3] = CStack_c0;
        CStack_d0 = new(1.0f, 1.0f, 0.52f);
        pCVar1[4] = CStack_d0;
        CStack_e0 = new(0.82f, 0.99f, 0.22f);
        pCVar1[5] = CStack_e0;
        CStack_f0 = new(0.22f, 0.99f, 0.64f);
        pCVar1[6] = CStack_f0;
        CStack_100 = new(0.53f, 0.69f, 1.0f);
        pCVar1[7] = CStack_100;
        CStack_110 = new(0.74f, 0.53f, 1.0f);
        pCVar1[8] = CStack_110;
        CStack_120 = new(0.95f, 0.53f, 1.0f);
        pCVar1[9] = CStack_120;
        this.FPKFOLLMNPC = pCVar1;

        pCVar1 = new Color[10];
        CStack_130 = new(0.35f, 0.01f, 0.01f);
        pCVar1[0] = CStack_130;
        CStack_140 = new(0.69f, 0.36f, 0.04f);
        pCVar1[1] = CStack_140;
        CStack_150 = new(0.19f, 0.33f, 0.03f);
        pCVar1[2] = CStack_150;
        CStack_160 = new(0.32f, 0.04f, 0.02f);
        pCVar1[3] = CStack_160;
        CStack_170 = new(0.36f, 0.0f, 0.14f);
        pCVar1[4] = CStack_170;
        CStack_180 = new(0.47f, 0.04f, 0.66f);
        pCVar1[5] = CStack_180;
        CStack_190 = new(0.11f, 0.04f, 0.66f);
        pCVar1[6] = CStack_190;
        CStack_1a0 = new(0.03f, 0.37f, 0.13f);
        pCVar1[7] = CStack_1a0;
        CStack_1b0 = new(0.71f, 0.25f, 0.0f);
        pCVar1[8] = CStack_1b0;
        CStack_1c0 = new(0.38f, 0.38f, 0.38f);
        pCVar1[9] = CStack_1c0;
        this.GECENFFKNGI = pCVar1;

        pCVar1 = new Color[10];
        CStack_1d0 = new(0.7f, 0.09f, 0.09f);
        pCVar1[0] = CStack_1d0;
        CStack_1e0 = new(0.31f, 0.13f, 0.0f);
        pCVar1[1] = CStack_1e0;
        CStack_1f0 = new(0.7f, 0.53f, 0.0f);
        pCVar1[2] = CStack_1f0;
        CStack_200 = new(0.18f, 0.18f, 0.18f);
        pCVar1[3] = CStack_200;
        CStack_210 = new(0.7f, 0.0f, 0.36f);
        pCVar1[4] = CStack_210;
        CStack_220 = new(0.21f, 0.0f, 0.42f);
        pCVar1[5] = CStack_220;
        CStack_230 = new(0.11f, 0.12f, 0.23f);
        pCVar1[6] = CStack_230;
        CStack_240 = new(0.0f, 0.27f, 0.5f);
        pCVar1[7] = CStack_240;
        CStack_250 = new(0.16f, 0.37f, 0.0f);
        pCVar1[8] = CStack_250;
        CStack_260 = new(0.17f, 0.17f, 0.17f);
        pCVar1[9] = CStack_260;
        this.IAPMFADCGKA = pCVar1;

        pUVar3 = new UISprite[GameDefine.GUILD_EMBLEM_SYMBOL_NUMBER];
        this.PDKKJLDGLAN = pUVar3;
        pUVar4 = new Frame[GameDefine.GUILD_EMBLEM_FRAME_NUMBER];
        this.BNOCKNLHLCI = pUVar4;
    }

    public void Set(GameDefine.GuildEmblemObj ANOKFBIHBDN)
    {
        this.Set_1(ANOKFBIHBDN.mSymbol, ANOKFBIHBDN.mSymbolColor, ANOKFBIHBDN.mFrame, ANOKFBIHBDN.mFrameColor);
        return;
    }

    public void Set_1(int EGEKENCFFHB, int JPFKNANMDCP, int JNCIKPDGEGH, int HEFDCHKAKPJ)
    {
        int uVar1;
        bool bVar2;
        GameObject pGVar3;
        UISprite[] pUVar5;
        Frame[] pUVar6;
        int uVar7;

        pGVar3 = this.gameObject;
        UtilityClass.SetActiveSafe(pGVar3, true);
        uVar7 = 0;
        this.MGAHPLNAENI = EGEKENCFFHB;
        this.PBAEAKDHEBN = JPFKNANMDCP;
        this.OEOOABPMJDC = JNCIKPDGEGH;
        this.MHKHEDMGLNP = HEFDCHKAKPJ;
        while (true)
        {
            if ((this.PDKKJLDGLAN.Length) <= (uVar7))
            {
                break;
            }
            pUVar5 = this.PDKKJLDGLAN;
            pGVar3 = pUVar5[uVar7].gameObject;
            uVar1 = this.MGAHPLNAENI;
            bVar2 = (uVar7) == (uVar1);
            UtilityClass.SetActiveSafe(pGVar3, bVar2);
            uVar7 = (uVar7) + (1);
        }
        uVar7 = 0;
        while (true)
        {
            if ((this.BNOCKNLHLCI.Length) <= (uVar7))
            {
                this.SetSymbolColor();
                this.SetFrameColor();
                return;
            }
            pUVar6 = this.BNOCKNLHLCI;
            if ((pUVar6.Length) <= (uVar7))
            {
                break;
            }
            pGVar3 = pUVar6[uVar7].mGo;
            uVar1 = this.OEOOABPMJDC;
            bVar2 = (uVar7) == (uVar1);
            UtilityClass.SetActiveSafe(pGVar3, bVar2);
            uVar7 = (uVar7) + (1);
        }
    }

    public void SetFrameColor()
    {
        Frame[] pUVar2;
        UISprite[] pUVar3;
        Color[] pCVar4;
        pUVar2 = this.BNOCKNLHLCI;
        pUVar3 = pUVar2[this.OEOOABPMJDC].mSpBack;
        pCVar4 = this.GECENFFKNGI;
        pUVar3[0].color = pCVar4[this.MHKHEDMGLNP];
        pUVar2 = this.BNOCKNLHLCI;
        pUVar3 = pUVar2[this.OEOOABPMJDC].mSpBack;
        pCVar4 = this.IAPMFADCGKA;
        pUVar3[1].color = pCVar4[this.MHKHEDMGLNP];
        return;
    }

    public void SetSymbolColor()
    {
        UISprite[] pUVar2;
        Color[] pCVar3;
        pUVar2 = this.PDKKJLDGLAN;
        pCVar3 = this.FPKFOLLMNPC;
        pUVar2[this.MGAHPLNAENI].color = pCVar3[this.PBAEAKDHEBN];
        return;
    }
}