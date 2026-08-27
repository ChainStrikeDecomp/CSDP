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

    private void MakeRendererList(Transform transform)
    {
        throw new NotImplementedException();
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

    private void UpdateOrder()
    {
        throw new NotImplementedException();
    }

    private void UpdateOrderForce()
    {
        throw new NotImplementedException();
    }

    public XNGUISetRenderQueue()
    {
        List<Renderer> this_00;

        this_00 = new();
        this.renderer_list = this_00;
        return;
    }
}