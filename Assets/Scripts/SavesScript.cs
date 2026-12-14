using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SavesScript : MonoBehaviour {
    
    [System.Serializable]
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
            new JFloat (JType.Options_SoundVolume, 1f),
            new JFloat (JType.Options_MusicVolume, .5f),
            new JFloat (JType.Options_FieldOfView, 90f),
            new JInt (JType.Options_LaserColor, 0),
            new JInt (JType.Options_HoloSight, 0),
            new JInt (JType.Options_GraphicsQuality, 2),
            new JInt (JType.Options_FoliageQuality, 0),
            new JInt (JType.Options_ParticlesQuality, 1),
            new JInt (JType.Options_LightingQuality, 1),
            new JInt (JType.Options_FrameRateCap, 60),
            new JInt (JType.Options_DestructionQuality, 1),
            new JInt (JType.Options_EffectsQuality, 1),
            new JString (JType.Options_HudColor, "White"),
            new JString (JType.Options_Hints, ""),
            new JInt (JType.Options_SkyboxType, 0),
            new JInt (JType.Options_MainResolutionX, 800),
            new JInt (JType.Options_MainResolutionY, 600),
            new JInt (JType.Options_UiResolutionX, 800),
            new JInt (JType.Options_UiResolutionY, 600)
        });
    }

    // TODO: Save profiles
    public class SaveData_Profiles {
        public SaveData_ProfileEntry[] Profiles;
    }

    [System.Serializable]
    public class SaveData_ProfileEntry {
        public int ProfileID = 0;
        public string Profilename = "";

        public int[] Exp = {1,0,0};

        public JClass Statistics = new JClass();
        public int RecordDate = 0;
        public List<JClass> Records = new List<JClass>();

        public JClass cl_Clothes = new JClass();
        public JClass cl_Hat = new JClass();
        public JClass cl_Misc = new JClass();
        public int cl_Skin = 0;
        public Color[] SkinColors;
        public int cl_Hair = 0;
        public Color[] HairColors;
        public float cl_Body = 0.5f;

        public JClass[] InUse = {};
        public JClass[] MiscItems = {};
        public JClass[] Clothes = {};
        public JClass[] Kits = {};

        public JClass[] Achievements = {};
        public JClass[] Trophies = {};
    }

    [System.Serializable]
    public class SaveData_Saves {
        public SaveData_SaveEntry[] Saves = new SaveData_SaveEntry[0];
    }

    [System.Serializable]
    public class SaveData_SaveEntry {
        public int ID = 0;
        public string Name = "";
        public int Round = 0;
        public int Score = 0;
        public int Biome = 0;
        public int Money = 0;
        public int Ammo = 0;
        public int FileSeed = 0;
        public int RoundsSeed = 0;
        public float HealthCurrent = 0f;
        public float HealthMaximum = 0f;
        public float HungerCurrent = 0f;
        public float HungerMaximum = 0f;
        public float PlayerSpeed = 0f;
        public JClass Inventory = new JClass();
        public int MaxInventory = 4;
        public string Buffs = "";
        public JClass RoundSettings = new JClass();
        public JClass PlaythroughStats = new JClass();
    }

}