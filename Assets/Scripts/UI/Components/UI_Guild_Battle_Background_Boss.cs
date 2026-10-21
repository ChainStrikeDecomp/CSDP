using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static GameDefine;

public class UI_Guild_Battle_Background_Boss : MonoBehaviour
{
    protected CharacterData EHOLBFPCOKE;
    protected List<SkinnedMeshRenderer> CJPHDBIJGMP;
    protected Animator NCNGDGDJIJN;
    protected UI_Guild_Battle_Background MKPKINNLJFM;
    private bool GMAIDDBFMIC;

    public void Init(UI_Guild_Battle_Background HBDFEDKCEIE)
    {
        this.MKPKINNLJFM = HBDFEDKCEIE;
        return;
    }

    public void Awake()
    {
        bool bVar1;
        int iVar2;
        GameObject pGVar3;
        CharacterData this_00;
        SkinnedMeshRenderer[] pUVar5;
        Animator pMVar7;
        int index;
        int uVar8;

        PawnMeshRendererInfoStr GStack_b8;
        pGVar3 = this.gameObject;
        this_00 = pGVar3.GetComponent<CharacterData>();
        this.EHOLBFPCOKE = this_00;
        var this_01 = this_00.GetCharacterSkinnedMeshRenderer();
        var pLVar4 = new List<SkinnedMeshRenderer>();
        this.CJPHDBIJGMP = pLVar4;
        iVar2 = this_01.Count;
        if ((0) < (iVar2))
        {
            GStack_b8 = this_01[0];
            var x = GStack_b8.mSkinnedMeshRenderer;
            bVar1 = x != null;
            if (bVar1)
            {
                index = 0;
                while (true)
                {
                    iVar2 = this_01.Count;
                    if ((iVar2) <= (index))
                    {
                        break;
                    }
                    pLVar4 = this.CJPHDBIJGMP;
                    GStack_b8 = this_01[index];
                    pLVar4.Add(GStack_b8.mSkinnedMeshRenderer);
                    index = (index) + (1);
                }
                pGVar3 = this.gameObject;
                pMVar7 = pGVar3.GetComponentInChildren<Animator>();
                this.NCNGDGDJIJN = pMVar7;
                return;
            }
        }
        pGVar3 = this.gameObject;
        pUVar5 = pGVar3.GetComponentsInChildren<SkinnedMeshRenderer>();
        uVar8 = 0;
        while (true)
        {
            if ((pUVar5.Length) <= (uVar8))
            {
                break;
            }
            this.CJPHDBIJGMP.Add(pUVar5[uVar8]);
            uVar8 = (uVar8) + (1);
        }
        pGVar3 = this.gameObject;
        pMVar7 = pGVar3.GetComponentInChildren<Animator>();
        this.NCNGDGDJIJN = pMVar7;
        return;
    }

    internal void OnClick()
    {
        throw new NotImplementedException();
    }
}