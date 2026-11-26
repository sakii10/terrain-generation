using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingLogic : MonoBehaviour
{
    public TerrainGenerator terrain;
    
    public void SetDepth(float Depth)
    {
        terrain.depth = (int)Depth;
    }

    public void SetScale(float Scale)
    {
        terrain.scale = Scale;
    }
}
