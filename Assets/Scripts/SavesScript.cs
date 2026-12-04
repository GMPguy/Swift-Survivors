using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SavesScript : MonoBehaviour {
    
    public class SaveData_Basic {
        public JClass Options = new ( new JEntry [] {
            new JString (JType.Options_Language, "English"),
            new JFloat (JType.Options_MouseSensitivity, 0f),
            new JFloat (JType.Options_MouseSmoothness, 0f),
            new JInt (JType.Options_InvertedMouse, 1),
            new JFloat (JType.Options_EarPiercing, 1f),
            new JBool (JType.Options_Ragdolls, true),
            new JFloat (JType.Options_CameraBobbing, 1f),
            new JFloat (JType.Options_CameraShifting, 1f),
            new JFloat (JType.Options_MasterVolume, 1f),
            new JFloat (JType.SoundVolume, 1f),
            new JFloat (JType.Options_MusicVolume, .5f),
            new JFloat (JType.Options_FieldOfView, 90f)
        });
    }

}
