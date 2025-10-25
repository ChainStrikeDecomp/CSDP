using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MapData_Extend : MonoBehaviour
{
    public GameObject EnemyDieDirectionAnimatorObject;
    public List<EnemyDieMapDirectionInfoStr> EnemyDieMapDirectionList;
    private Dictionary<int, EnemyDieMapDirectionInfoStr> AEHPAGLGFCK;
    private List<EffectData> JAOFGGJKFOE;
    private int OILICENFIDF;
    private Animator CFBCKMACCFE;

    [Serializable]
    public struct EnemyDieMapDirectionInfoStr
    {
        public int mRemainEnemyCount;
        public string mPlayStateName;
        public string mPlayStateLoopName;
        public List<GameObject> mPlayEffectObject;
        [HideInInspector]
        public List<EffectData> mPlayEffectList;
    }

    public void Awake()
    {
        string pSVar1;
        string pSVar2;
        bool bVar3;
        int iVar4;
        List<GameObject> this_00;
        GameObject pDVar5;
        GameObject pDVar6;
        List<EffectData> this_03;
        GameObject this_02;
        EffectData pUVar5;
        Animator pUVar6;
        int index;
        UnityEngine.Object x;
        List<EnemyDieMapDirectionInfoStr> this_04;
        int iVar5;
        EnemyDieMapDirectionInfoStr MStack_100;
        EnemyDieMapDirectionInfoStr MStack_d8;
        EnemyDieMapDirectionInfoStr MStack_b0;
        EnemyDieMapDirectionInfoStr auStack_88;

        this_04 = this.EnemyDieMapDirectionList;
        this.OILICENFIDF = 100;
        if ((this_04) != (null))
        {
            index = 0;
            while (true)
            {
                iVar4 = this_04.Count;
                if ((iVar4) <= (index))
                {
                    break;
                }
                auStack_88 = this.EnemyDieMapDirectionList[index];
                MStack_b0 = this.EnemyDieMapDirectionList[index];
                pSVar2 = MStack_b0.mPlayStateName;
                MStack_d8 = this.EnemyDieMapDirectionList[index];
                pSVar1 = MStack_d8.mPlayStateLoopName;
                MStack_100 = this.EnemyDieMapDirectionList[index];
                if ((MStack_100.mPlayEffectObject) == (null))
                {
                    this_00 = null;
                    this_03 = null;
                }
                else
                {
                    this_00 = new();
                    iVar5 = 0;
                    while (true)
                    {
                        auStack_88 = this.EnemyDieMapDirectionList[index];
                        iVar4 = auStack_88.mPlayEffectObject.Count;
                        if ((iVar4) <= (iVar5))
                        {
                            break;
                        }
                        auStack_88 = this.EnemyDieMapDirectionList[index];
                        pDVar5 = auStack_88.mPlayEffectObject[iVar5];
                        bVar3 = pDVar5 != null;
                        if (bVar3)
                        {
                            auStack_88 = this.EnemyDieMapDirectionList[index];
                            pDVar6 = auStack_88.mPlayEffectObject[iVar5];
                            this_00.Add(pDVar6);
                        }
                        iVar5 = (iVar5) + (1);
                    }
                    if ((this_00) == (null))
                    {
                        this_03 = null;
                    } else
                    {
                        this_03 = new();
                        iVar4 = this_00.Count;
                        if ((0) < (iVar4))
                        {
                            iVar5 = 0;
                            do
                            {
                                this_02 = this_00[iVar5];
                                pUVar5 = this_02.GetComponent<EffectData>();
                                this_03.Add(pUVar5);
                                iVar5 = (iVar5) + (1);
                                iVar4 = this_00.Count;
                            } while ((iVar5) < (iVar4));
                        }
                    }
                }
                auStack_88 = new();
                auStack_88.mPlayStateName = pSVar2;
                auStack_88.mPlayStateLoopName = pSVar1;
                auStack_88.mPlayEffectObject = this_00;
                auStack_88.mPlayEffectList = this_03;
                this.AEHPAGLGFCK.Add(auStack_88.mRemainEnemyCount, auStack_88);
                this_04 = this.EnemyDieMapDirectionList;
                index = (index) + (1);
            }
        }
        x = this.EnemyDieDirectionAnimatorObject;
        bVar3 = x != null;
        if (bVar3)
        {
            pUVar6 = this.EnemyDieDirectionAnimatorObject.GetComponent<Animator>();
            this.CFBCKMACCFE = pUVar6;
        }
        return;
    }

    public void OnDestroy()
    {
        int iVar1;
        bool uVar2;
        int index;
        List<EnemyDieMapDirectionInfoStr> this_00;
        EnemyDieMapDirectionInfoStr auStack_140;
        Dictionary<int, EnemyDieMapDirectionInfoStr>.Enumerator auStack_118;
        EnemyDieMapDirectionInfoStr auStack_118_1;
        Dictionary<int, EnemyDieMapDirectionInfoStr>.Enumerator auStack_98;

        auStack_98 = new();
        if ((this.AEHPAGLGFCK) != (null))
        {
            auStack_118 = this.AEHPAGLGFCK.GetEnumerator();
            auStack_98 = auStack_118;
            uVar2 = auStack_98.MoveNext();
            while (uVar2)
            {
                auStack_118_1 = auStack_98.Current.Value;
                auStack_140 = auStack_118_1;
                if ((auStack_140.mPlayEffectList) != (null))
                {
                    auStack_118_1 = auStack_98.Current.Value;
                    auStack_140 = auStack_118_1;
                    auStack_140.mPlayEffectList.Clear();
                }
                uVar2 = auStack_98.MoveNext();
            }
            this.AEHPAGLGFCK.Clear();
            this.AEHPAGLGFCK = null;
        }
        if ((this.EnemyDieMapDirectionList) != (null))
        {
            iVar1 = this.EnemyDieMapDirectionList.Count;
            index = 0;
            while (true)
            {
                this_00 = this.EnemyDieMapDirectionList;
                if ((iVar1) <= (index))
                {
                    break;
                }
                auStack_118_1 = this_00[index];
                auStack_118_1.mPlayEffectObject.Clear();
                index = (index) + (1);
            }
            this_00.Clear();
        }
        this.CFBCKMACCFE = null;
        return;
    }

    public MapData_Extend()
    {
        List<EnemyDieMapDirectionInfoStr> this_00;
        Dictionary<int, EnemyDieMapDirectionInfoStr> this_01;
        List<EffectData> this_02;

        this_00 = new();
        this.EnemyDieMapDirectionList = this_00;
        this_01 = new();
        this.AEHPAGLGFCK = this_01;
        this_02 = new();
        this.JAOFGGJKFOE = this_02;
    }

    public void NotifyDiePawnByCheckMission(int PFKCOOFLJKJ)
    {
        bool bVar2;
        int iVar3;
        EffectData pDVar4;
        EffectData this_00;
        Animator pAVar5;
        Animator x;
        int index;
        List<EffectData> this_01;
        EnemyDieMapDirectionInfoStr MStack_98;
        if (((this.AEHPAGLGFCK) != (null)) && AEHPAGLGFCK.ContainsKey(PFKCOOFLJKJ))
        {
            x = this.CFBCKMACCFE;
            if ((this.OILICENFIDF) == (PFKCOOFLJKJ))
            {
                bVar2 = x != null;
                if (bVar2)
                {
                    this.CFBCKMACCFE.enabled = true;
                    pAVar5 = this.CFBCKMACCFE;
                    MStack_98 = this.AEHPAGLGFCK[PFKCOOFLJKJ];
                    pAVar5.Play(MStack_98.mPlayStateLoopName, 0, 0.0f);
                }
            }
            else
            {
                bVar2 = x != null;
                if (bVar2)
                {
                    this.CFBCKMACCFE.enabled = true;
                    pAVar5 = this.CFBCKMACCFE;
                    MStack_98 = this.AEHPAGLGFCK[PFKCOOFLJKJ];
                    pAVar5.Play(MStack_98.mPlayStateName, 0, 0.0f);
                }
                MStack_98 = this.AEHPAGLGFCK[PFKCOOFLJKJ];
                if ((MStack_98.mPlayEffectList) != (null))
                {
                    iVar3 = MStack_98.mPlayEffectList.Count;
                    if ((0) < (iVar3))
                    {
                        index = 0;
                        do
                        {
                            pDVar4 = MStack_98.mPlayEffectList[index];
                            bVar2 = pDVar4 != null;
                            if (bVar2)
                            {
                                this_01 = this.JAOFGGJKFOE;
                                pDVar4 = MStack_98.mPlayEffectList[index];
                                this_01.Add(pDVar4);
                                this_00 = MStack_98.mPlayEffectList[index];
                                this_00.Play(1.0f, Vector3.zero, false, null);
                            }
                            index = (index) + (1);
                            iVar3 = MStack_98.mPlayEffectList.Count;
                        } while ((index) < (iVar3));
                    }
                }
                this.OILICENFIDF = PFKCOOFLJKJ;
            }
        }
        return;
    }
}