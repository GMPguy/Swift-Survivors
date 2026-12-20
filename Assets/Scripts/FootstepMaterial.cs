using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FootstepMaterial : MonoBehaviour {

    public string WhatToPlay = "";
    public bool IsTerrain = false;
    public FloraType TypeOfFlora;

    public enum FloraType {
        None,
        Grass,
        Sponges_Shallow,
        Sponges_Deep,
        Prevent
    }

}
