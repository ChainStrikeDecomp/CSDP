using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class XNGUISetRenderQueue : MonoBehaviour
{
    public UIWidget target;
    public int target_offset;
    public bool force;
    public int render_queue;
    public int sorting_order;
    public List<Renderer> renderer_list;

    public void Start()
    {
        int iVar1;

        iVar1 = this.renderer_list.Count;
        if ((iVar1) < (1))
        {
            this.MakeRendererList(this.transform);
        }
        if ((this.force) != (false))
        {
            this.UpdateOrderForce();
            return;
        }
        this.UpdateOrder();
        return;
    }

    public void MakeRendererList(Transform LBMMGPPOFME)
    {
        bool bVar1;
        int iVar2;
        Renderer item;
        Material x;
        Transform LBMMGPPOFME_00;
        int index;

        item = LBMMGPPOFME.GetComponent<Renderer>();
        bVar1 = item != null;
        if (bVar1)
        {
            x = item.material;
            bVar1 = x != null;
            if (bVar1)
            {
                this.renderer_list.Add(item);
            }
        }
        index = 0;
        while (true)
        {
            iVar2 = LBMMGPPOFME.childCount;
            if ((iVar2) <= (index))
            {
                break;
            }
            LBMMGPPOFME_00 = LBMMGPPOFME.GetChild(index);
            this.MakeRendererList(LBMMGPPOFME_00);
            index = (index) + (1);
        }
        return;
    }

    public void Update()
    {
        if ((this.force) != (false))
        {
            return;
        }
        this.UpdateOrder();
        return;
    }


    public void OnValidate()
    {
        if ((this.force) != (false))
        {
            this.UpdateOrderForce();
            return;
        }
        this.UpdateOrder();
        return;
    }

    public void UpdateOrder()
    {
        int iVar1;
        bool bVar2;
        int iVar3;
        UIWidget exists;
        UIDrawCall pUVar4;

        iVar3 = this.renderer_list.Count;
        if ((0) < (iVar3))
        {
            exists = this.target;
            bVar2 = exists != null;
            if (bVar2)
            {
                pUVar4 = this.target.drawCall;
                bVar2 = pUVar4 != null;
                if (bVar2)
                {
                    pUVar4 = this.target.drawCall;
                    iVar3 = pUVar4.renderQueue;
                    pUVar4 = this.target.drawCall;
                    iVar1 = (this.target_offset) + (iVar3);
                    iVar3 = pUVar4.sortingOrder;
                    if (((iVar3) != (this.sorting_order)) || ((iVar1) != (this.render_queue)))
                    {
                        this.render_queue = iVar1;
                        this.sorting_order = iVar3;
                        this.SetRenderQueue();
                        return;
                    }
                }
            }
        }
        return;
    }

    public void UpdateOrderForce()
    {
        int iVar1;

        iVar1 = this.renderer_list.Count;
        if ((0) < (iVar1))
        {
            this.SetRenderQueue();
            return;
        }
        return;
    }

    public XNGUISetRenderQueue()
    {
        List<Renderer> this_00;

        this_00 = new();
        this.renderer_list = this_00;
        return;
    }

    public void SetRenderQueue()
    {
        bool bVar1;
        bool uVar2;
        Renderer x;
        Material x_00;
        Material this_00;

        var LStack_78 = this.renderer_list.GetEnumerator();
        var pLStack_60 = LStack_78;
        while (true)
        {
            do
            {
                do
                {
                    uVar2 = pLStack_60.MoveNext();
                    if (!uVar2)
                    {
                        pLStack_60.Dispose();
                        return;
                    }
                    x = pLStack_60.Current;
                    bVar1 = x == null;
                } while (bVar1);
                x.sortingOrder = this.sorting_order;
                x_00 = x.material;
                bVar1 = x_00 != null;
            } while (!(bVar1));
            this_00 = x.material;
            if ((this_00) == (null))
            {
                break;
            }
            this_00.renderQueue = this.render_queue;
        }
    }
}