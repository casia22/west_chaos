using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace DevelopTools
{
    public class ToolsByLbj
    {
        public bool InRegion(Vector3 mousePoint, LayerMask layerMask)
        {
            Collider2D collider = Physics2D.OverlapPoint(mousePoint, layerMask);
            if (collider is not null) return true;
            else return false;
        }
    }
}