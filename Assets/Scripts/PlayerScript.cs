using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using Unity.Mathematics;
using Random=UnityEngine.Random;
using System;

public class PlayerScript : MonoBehaviour {

    // Main Variables
    public int State = 0; // 0 InActive   1 Alive   2 Dead
    public bool IsCasual = false;
    // Stats
    public float[] Health = new float[] { 100f, 100f };
    public float[] Food = new float[] { 0f, 30f };
    public float[] FoodLimits = new float[]{0f, 0f}; // below hungry, below normal
    public float[] Energy = new float[] { 100f, 100f };
    public float[] Oxygen = new float[] { 20f, 20f };
    public float Speed = 5f; // meters per second
    public Vector2 Jump = new (10f, -10f);
    public float SwimmingSpeed = 5f;
    public float IsCrouching = 0f;
    public string ArmType = "ConscriptJacket";
    // Stats
    // Inventory
    public JClass InvEqCache;
    public JClass[] Inventory; // id for ids, va for variable a, at for attachment, cl for color, sw scan what
    public JClass[] Equipment; // ct for category, tr for turn on/off
    public int CurrentItemHeld = 0;
    public int MaxInventorySlots = 4;
    // Achievement stuff
    float Ach_Umbrella = 0f;
    public int Ach_Liquidators = 0;
    // Inventory
    // Building
    public string currBuild = "";
    int styleBuild = 0;
    float maxBuildAngle = 0f;
    bool plant = false;
    public GameObject[] Buildings;
    public Transform objBuild;
    public Vector3 posBuild;
    public float rotBuild;
    public Material buildMat;
    // Building
    // Buffs
    public string BuffsText = "";
    public float Bleeding = 0f;
    public float Hydration = 0f;
    public float Infection = 0f;
    public float Tiredness = 0f;
    public float Radioactivity = 0f;
    public float Coldness = 0f;
    public float Adrenaline = 0f;
    public float Drunkenness = 0f;
    public int BrokenBone = 0;
    public float Wet = 0f;
    float PrevWet = -10f;
    public float Hot = 0f;
    public float Fire = 0f;
    public GameObject FireObj;
    float Afterburner;
    public float Campfire = 0f;
    public float Dirty = 0f;
    public bool Nicotined;
    // Buffs
    // Look
    public int HairColor = 0;
    public int SkinColor = 0;
    public string GasMask = "Standard";
    public string Shirt = "ConscriptJacket";
    public JClass KitInUse;
    string PrevShirt = "";
    public string Hat = "";
    public string Bonus = "";
    // Look
    // Main Variables

    // References
    public GameScript GS;
    public RoundScript RS;
    public Transform MainCamera;
    public Transform MinimapCamera;
    public CanvasScript MainCanvas;
    public Transform LookDir;
    public Transform AngleCheck;
    public Light NightVisionLight;
    public GameObject Raining;
    public GameObject Bubbles;
    public GameObject ItemsShown;
    public float[] TempItemShown = new float[]{ 0f, 0f };
    public GameObject GroundDetectorObj;
    public AnimationEventDetector AnimationEvent;
    public Transform Soundbank;
    public AudioClip[] SoundBankAudios;
    public AudioSource[] GeigerCounter;
    public GameObject ItemPrefab;
    public GameObject EffectPrefab;
    //public GameObject AttackPrefab;
    public GameObject SpecialPrefab;
    public GameObject RagdollPrefab;
    public GameObject[] Gibs;
    // References

    // Misc
    public GameObject InteractedGameobject;
    public bool IsGrounded = false;
    float lastGroundY = 0f;
    float2 normalizeMidAir;
    Vector3 MoveDirNorm, MoveDirSpeed;
    bool InWater = false;
    public bool IsSwimming = false;
    public bool IsNV = false;
    public bool IsHS = false;
    public bool IsST = false;
    public bool IsAiming = false;
    int BulletsLoaded = 0;
    public bool InBox = false;
    int[] previousItem;
    public FootstepConfig MaterialBank;
    public AudioSource Footstep;
    float FootstepCooldown = 1f;
    int FootstepSequence = 0;
    float JumpCooldown = 0f;
    string WhatWalkingOn = "";
    public float[] CameraShakeForce;
    public GameObject DamageIndicator;
    public GameObject SlimEnd;
    public Vector3 HoloSight;
    public Vector3 AimPart;
    public GameObject BulletChamber;
    public GameObject Scanner;
    public GameObject ScannersScan;
    public string KilledBy;
    public float[] MicroSiverts;
    public float[] ZoomValues;
    public float GunSpreadPC;
    float[] DrunkFluctuations;   // Cooldown FOV Rotation
    float ParryingDamage = 0f;
    bool PermissionToFireBow = false;
    bool MapRead = false;
    public Color32 LaserColor;
    public Vector3 Pushback_Force;
    public Vector2 Pushback_Return;
    float DropWater = 1f;
    int BulletLoad = 0;
    float DropOrThrow = 0f;
    bool DropButtonHeld = false;
    public GameObject FishingRodBait;
    public bool IsFishing = false;
    public Vector2 FishingStatus;
    float CheckForInteractables = 1f;
    public List<GameObject> ScannedInteractables;
    public int ReloadInfo_Amount = 0;
    public string ReloadInfo_Animation = "";
    // Camera position variables
    public string POV = "FPP";
    public float ReleaseCamera = 0f;
    public float LookX = 0f;
    public float LookY = 0f;
    float CBAxis = 0f;
    float BonusZ = 0f;
    public Vector3 ItemShakePos;
    int CBDir = 1;
    public Vector3 CameraRecoil;                                // CHANGE THESE TWO FOR IMPROVED RECOIL MECHANICS
    public float[] CameraRecoilVars = new float[] { 0f, 1f };   // CHANGE THESE TWO FOR IMPROVED RECOIL MECHANICS
    public float[] FOVoffset = {0f, 0f};
    public Vector3[] CAMvectors;
    public float[] CAMvariables = {1f, 1f, 60f};
    // Camera position variables
    List<GameObject> scans;
    float scanBuffer = 0f;
    bool Gib = false;

    // Cants
    public float Hidden = 0f;
    public float CantMove = 0f;
    public float CantLook = 0f;
    public float CantUseItem = 0f;
    public float CantSwitchItem = 0f;
    //public float CantPickOrDrop = 0f;
    public float CantInteract = 0f;
    public float CantCraft = 0f;
    float IsOpeningChest = 0f;
    float IsReloading = 0f;
    float EnergyRegen = 0f;
    float GunSpreadRegain = 0f;
    float[] UseDelay = {0f,0f};
    // Cants
    GameObject NullTester = null;
    static int SmokeWarning = -1;
    int boomwackerHoldoff = 0;
    // Misc

    // Use this for initialization
    void Start() {

        if (GS == null || RS == null || MainCamera == null) {
            if(GameObject.Find("_GameScript")) GS = GameObject.Find("_GameScript").GetComponent<GameScript>();
            if(GameObject.Find("_RoundScript")) RS = GameObject.Find("_RoundScript").GetComponent<RoundScript>();

            if(GameObject.Find("MainCamera")) MainCamera = GameObject.Find("MainCamera").transform;
            MainCamera.SetParent(LookDir);
            MainCamera.localPosition = Vector3.zero;
            MainCamera.rotation = LookDir.rotation;
            ItemsShown.transform.SetParent(MainCamera.transform);
            MinimapCamera = MainCamera.GetChild(2);

            if(GameObject.Find("MainCanvas")) MainCanvas = GameObject.Find("MainCanvas").GetComponent<CanvasScript>();
        }

        State = 1;
        IsCasual = RS.IsCausual;
        CameraShakeForce = new float[] { 0f, 0f, 0f };
        previousItem = new int[] { 0, 0 };
        MicroSiverts = new float[] { 0f, 0f, 0f };
        ZoomValues = new float[] { 0f, 0f, 0f, 0f };  // ZoomedFOV CurrentFOV NormalFOV AimCooldown
        DrunkFluctuations = new float[] { 10f, 0f, 0f };
        CameraRecoilVars = new float[] { 0f, 1f };
        CAMvectors = new Vector3[]{Vector3.zero, Vector3.zero};

        // Set up class arrays
        for (int c = 0; c < 10; c++)
            if (Inventory[c] == null || Inventory[c].Values == null)
                Inventory[c] = new (0, JTemplate.JustID);
        
        for (int c = 0; c < 4; c++)
            if (Equipment[c] == null || Equipment[c].Values == null)
                Equipment[c] = new (0, JTemplate.JustID);
        // Set up class arrays

        // Sleeping Bag
        if (Tiredness > 0f) {
            for (int CheckINV = 0; CheckINV <= 9; CheckINV++) {
                if (Inventory[CheckINV].GetInt(JType.ID) == 50){//GS.GetSemiClass(Inventory[CheckINV].GetInt(JType.ID) == "50") {
                    InvGet(CheckINV, 1); //Inventory[CheckINV] = "id";
                    Tiredness = 0f;
                    GS.Mess(GS.SetString("Sleeping Bag used", "Użyto śpiworu"));
                    break;
                }
            }
        }
        // Sleeping Bag

        foreach (Interactions GetInt in GameObject.FindObjectsOfType<Interactions>()) {
            ScannedInteractables.Add(GetInt.gameObject);
        }

        // Wear clothes
        Shirt = GS.PS.cl_Clothes.GetString(JType.Profile_Item_ID);
        Hat = GS.PS.cl_Hat.GetString(JType.Profile_Item_ID);
        Bonus = GS.PS.cl_Misc.GetString(JType.Profile_Item_ID);
        SkinColor = GS.PS.cl_Skin;
        HairColor = GS.PS.cl_Hair;
        SetArmModel(Shirt, true);

        // Use kit
        if (GS.Round == 1) {
            if (GS.RoundSetting.GetInt(JType.RoundSettings_ProfileDependance) != 1) {
                string usedKit = "";

                for (int gk = 0; gk < GS.PS.InUse.Length; gk++) {
                    if (GS.PS.InUse[gk].GetString(JType.Profile_Item_Type) == "Kits") {
                        KitInUse = GS.PS.InUse[gk];
                        usedKit = KitInUse.GetString(JType.Profile_Item_ID);
                        break;
                    }
                }

                JEntry casualAmmo = RS.IsCausual ? new JString(JType.Item_Cacheable, "Ammo") : new JTag(JType.Item_AmmoStack);
                
                switch (usedKit) {
                    case "StarterKit":
                        InvGet(GS.ItemCache[29].startVariables, 0, 1);
                        InvGet(new JClass(new JEntry[]{
                            new JInt (JType.ID, 30),
                            new JFloat (JType.VariableA, 16),
                            casualAmmo
                        }), 0, 1);
                        InvGet(GS.ItemCache[16].startVariables, 0, 1);
                        InvGet(GS.ItemCache[4].startVariables, 0, 2);
                        // Two mags for pistol 28

                        Equipment[0] = GS.ItemCache[46].startVariables;
                        break;
                    case "SurvivalKit":
                        InvGet(GS.ItemCache[16].startVariables, 0, 1);
                        InvGet(GS.ItemCache[4].startVariables, 0, 4);
                        // Fireaxe 16
                        // Cans of sup x4 4

                        // Backpack 46
                        Equipment[0] = GS.ItemCache[46].startVariables;
                        break;
                    case "HuntingKit":
                        InvGet(new JClass(new JEntry []{
                            new JInt (JType.ID, 65),
                            new JFloat (JType.VariableA, 0),
                            new JInt (JType.Item_Attachment, 100)
                        }), 0, 1);
                        InvGet(new JClass(new JEntry[]{
                            new JInt (JType.ID, 33),
                            new JFloat (JType.VariableA, 30),
                            casualAmmo
                        }), 0, 1);
                        InvGet(GS.ItemCache[93].startVariables, 0, 1);
                        // Hunting rifle 34 with suppressor 100 and 30 rounds 33
                        // Cowbell 93
                        break;
                    case "AthletesKit":
                        InvGet(GS.ItemCache[51].startVariables, 0, 1);
                        InvGet(GS.ItemCache[180].startVariables, 0, 1);
                        InvGet(GS.ItemCache[18].startVariables, 0, 10);
                        // Sport shoes 51
                        // Lunar shoes 180
                        // Energy drink x10 18

                        // Fanny pack 45
                        Equipment[0] = GS.ItemCache[45].startVariables;
                        break;
                    case "ExplosiveKit":
                        // 4 random explosive items
                        int[,] explosives = {
                            {66, 10},
                            {67, 10},
                            {110, 10},
                            {111, 1},
                            {131, 10},
                            {133, 10},
                            {139, 1}
                        };

                        int explosiveID = Random.Range(0, explosives.GetLength(0));
                        for (int e = 0; e < 4; e++) {
                            explosiveID = (explosiveID + 1) % explosives.GetLength(0);
                            InvGet(
                                GS.ItemCache[explosives[explosiveID, 0]].startVariables,
                                0,
                                explosives[explosiveID, 1]
                            );
                        }
                        break;
                    case "ExplorationKit":
                        // Map with 10 uses 99
                        // Crank flashlight 127
                        // Scanner 130
                        InvGet(new JClass(new JEntry [] {
                            new JInt (JType.ID, 99),
                            new JFloat (JType.VariableA, 10)
                        }), 0, 1);
                        InvGet(GS.ItemCache[127].startVariables, 0, 1);
                        InvGet(GS.ItemCache[130].startVariables, 0, 1);
                        InvGet(GS.ItemCache[92].startVariables, 0, 1);

                        // Military backpack 47
                        Equipment[0] = GS.ItemCache[47].startVariables;
                        break;
                    case "MilitaryKit":
                        // Military vest 49
                        Equipment[0] = GS.ItemCache[49].startVariables;
                        EquipmentFunctions();

                        // A firearm with 3 mags
                        // A melee weapon
                        // A grenade
                        int[,] guns = {
                            {32, 33},
                            {34, 33},
                            {36, 37},
                            {38, 39},
                            {40, 33},
                            {41, 37},
                            {42, 39},
                            {55, 37},
                            {56, 33},
                            {57, 39},
                            {59, 39},
                            {60, 39},
                            {61, 33},
                            {62, 63},
                            {65, 33},
                            {137, 39}
                        };

                        int[] melees = {14, 15, 115, 152, 156, 189, 190, };

                        int[] grenade = {66, 67, 110, 131};

                        int4 picks = new int4(
                            Random.Range(0, guns.GetLength(0)),
                            0,
                            melees[Random.Range(0, melees.Length)],
                            grenade[Random.Range(0, grenade.Length)]
                        );

                        picks.y = guns[picks.x, 1];
                        picks.x = guns[picks.x, 0];

                        for (int gi = 0; gi < 4; gi++)
                            InvGet(GS.ItemCache[picks[gi]].startVariables, 0, 1);
                        break;
                    case "ThiefsKit":
                        // cardboard 96
                        // lockpick x10 97
                        // Flares 12 x5
                        InvGet(GS.ItemCache[96].startVariables, 0, 1);
                        InvGet(GS.ItemCache[97].startVariables, 0, 10);
                        InvGet(GS.ItemCache[12].startVariables, 0, 1);
                        InvGet(GS.ItemCache[12].startVariables, 0, 1);

                        // Backpack 46
                        // night vision goggles 53
                        Equipment[0] = GS.ItemCache[46].startVariables;
                        Equipment[1] = new JClass(new JEntry[]{
                            new JInt (JType.ID, 53),
                            new JFloat (JType.VariableA, 100f),
                            new JInt (JType.Item_ClothingCategory, 4),
                            new JInt (JType.Item_NightVision, 0)
                        });
                        EquipmentFunctions();
                        break;
                    case "DivingKit":
                        // Flippers 126
                        // Scuba tank 125
                        // Sea scooter 177
                        // Lifebuoy87
                        InvGet(GS.ItemCache[87].startVariables, 0, 1);
                        InvGet(GS.ItemCache[177].startVariables, 0, 1);
                        InvGet(GS.ItemCache[125].startVariables, 0, 1);

                        Equipment[0] = GS.ItemCache[126].startVariables;
                        break;
                    case "WickedKit":
                        Equipment[0] = GS.ItemCache[46].startVariables;
                        EquipmentFunctions();

                        // Random 6 items
                        for (int gr = 0; gr < 6; gr++) {
                            int GivenID = RS.TotalItems[(int)Random.Range(0f, RS.TotalItems.Length - 0.1f)];
                            InvGet(GS.ItemCache[GivenID].startVariables, 0);
                        }
                        break;
                    case "":
                        // No kit in use
                        break;
                    default:
                        Debug.LogError($"Unknown kit iD {usedKit}");
                        break;
                }

                // Carboard 96 lockpic 97
            }
        }

        // Prepare buildings
        Material[] setMats(MeshRenderer sm){
            Material[] res = new Material[sm.materials.Length];
            for(int repMat = 0; repMat < res.Length; repMat++) res[repMat] = buildMat;
            return res;
        }

        foreach(Transform getObj in objBuild){
            if(getObj.GetComponent<MeshRenderer>()) getObj.GetComponent<MeshRenderer>().materials = setMats(getObj.GetComponent<MeshRenderer>());
            else foreach(Transform subMesh in getObj) if (subMesh.GetComponent<MeshRenderer>()) {
                subMesh.GetComponent<MeshRenderer>().materials = setMats(subMesh.GetComponent<MeshRenderer>());
            }
            getObj.gameObject.SetActive(false);
        }
        // Prepare buildings

        // Get spawn position
        for (int gp = 0; gp < 10; gp++) {
            bool finalTry = gp == 9;
            if (finalTry)
                Debug.Log("Couldn't find a fair spawn point");

            float nearest = 0f;
            Vector3 theSP = new Vector3(
                Random.Range(-15f, 15f), 0f, Random.Range(-15f, 15f)
            );

            if (GS.GameModePrefab.x == 0) {
                if (RS.SpawnPoints != null && RS.SpawnPoints.Count > 0)
                    foreach (Vector3 findSP in RS.SpawnPoints) {
                        Vector3 frac = Vector3.up / 10f;
                        bool colCheck = Physics.CheckCapsule(findSP + frac, findSP + (Vector3.up * 2f) - frac, .5f);

                        if (Vector3.Distance(Vector3.zero, findSP) < nearest) {
                            nearest = Vector3.Distance(Vector3.zero, findSP);
                            theSP = findSP;
                            break;
                        }
                    }
                    
                if (Physics.Raycast(theSP + (Vector3.up * 1000f), Vector3.down, out RaycastHit hit)) {
                    Vector3 frac = Vector3.up / 10f;
                    bool colCheck = Physics.CheckCapsule(hit.point + frac, hit.point + (Vector3.up * 2f) - frac, .5f);

                    if (finalTry || (Vector3.Angle(hit.normal, Vector3.up) < 15f && colCheck)) {
                        this.transform.position = hit.point + (Vector3.up / 10f);
                        break;
                    }
                }
            }
        }

        // Get rewards and punishments
        if (GS.PlaythroughStats.Exists(JType.RoundReward_Item)){
            for(int ByThatMuch = GS.PlaythroughStats.GetInt(JType.RoundReward_Item); ByThatMuch > 0; ByThatMuch--){
                int GivenID = RS.TotalItems[(int)Random.Range(0f, RS.TotalItems.Length - 0.1f)];
                InvGet(GS.ItemCache[GivenID].startVariables, 0);
            }
            GS.PlaythroughStats.Remove(JType.RoundReward_Item);
        }

        if (GS.PlaythroughStats.Exists(JType.RoundReward_Treasure)){
            for(int ByThatMuch = GS.PlaythroughStats.GetInt(JType.RoundReward_Treasure); ByThatMuch > 0; ByThatMuch--){
                int GivenID = (int)Random.Range(990f, 999.9f);
                InvGet(GS.ItemCache[GivenID].startVariables, 0);
            }
            GS.PlaythroughStats.Remove(JType.RoundReward_Treasure);
        }
        // Get rewards and punishments

    }

    void Update(){

        Looking();
        BuildingFunctions();
        LaserColor = Color.HSVToRGB((float)GS.LaserColor / 10f, 1f, 1f);

    }
    

    void FixedUpdate () {

        // Null tester
        if (Input.GetKey(KeyCode.RightBracket)) {
            NullTester.transform.position += Vector3.up;
        }
        // Null tester

        // Prevent Leaving map
        this.transform.position = new Vector3(
            Mathf.Clamp(this.transform.position.x, -250f, 250f),
            this.transform.position.y,
            Mathf.Clamp(this.transform.position.z, -250f, 250f));
        // Prevent Leaving map

        // Reset map if not loaded
        if (this.transform.position.y < GameObject.Find("_RoundScript").GetComponent<RoundScript>().ResetHeight && IsSwimming == false && GS.GameModePrefab.x == 0) {
            GameObject.Find("_RoundScript").GetComponent<RoundScript>().SpecialEvent("Reset");
            GameObject.Find("_RoundScript").GetComponent<RoundScript>().ResetHeight = -Mathf.Infinity;
        }
        // Reset map if not loaded

        if (GS == null || RS == null || MainCamera == null) {
            if(GameObject.Find("_GameScript")) GS = GameObject.Find("_GameScript").GetComponent<GameScript>();
            if(GameObject.Find("_RoundScript")) RS = GameObject.Find("_RoundScript").GetComponent<RoundScript>();
            if(GameObject.Find("MainCamera")) MainCamera = GameObject.Find("MainCamera").transform;
            MainCamera.transform.SetParent(LookDir);
            MainCamera.transform.localPosition = Vector3.zero;
            MainCamera.transform.rotation = LookDir.rotation;
            ItemsShown.transform.SetParent(MainCamera.transform);
            SetArmModel(Shirt, true);
            if(GameObject.Find("MainCanvas")) MainCanvas = GameObject.Find("MainCanvas").GetComponent<CanvasScript>();
        } else {

            // Cants
            if (Hidden > 0f) Hidden -= 0.02f;
            if (CantMove > 0f) CantMove -= 0.02f;
            if (CantLook > 0f) CantLook -= 0.02f;
            if (CantUseItem > 0f) CantUseItem -= 0.02f;
            if (CantSwitchItem > 0f) CantSwitchItem -= 0.02f;
            if (CantCraft > 0f)  CantCraft -= 0.02f;
            if (CantInteract > 0f) CantInteract -= 0.02f;
            if (EnergyRegen > 0f) EnergyRegen -= 0.02f;
            if (IsReloading > 0f) IsReloading -= 0.02f;
            if (IsOpeningChest > 0f) IsOpeningChest -= 0.02f;
            if (GunSpreadRegain > 0f) GunSpreadRegain -= 0.02f;
            if (GunSpreadPC > 0f && GunSpreadRegain <= 0f) GunSpreadPC -= 0.02f;
            if (JumpCooldown > 0f) JumpCooldown -= 0.2f;
            // Cants

            // Night Vision
            if (IsNV == true && State == 1) {
                NightVisionLight.enabled = true;
            } else {
                NightVisionLight.enabled = false;
            }
            // Night Vision

            // Fishing rod
            if (IsFishing == true && Inventory[CurrentItemHeld].GetInt(JType.ID) == 129) {
                FishingRodBait.SetActive(true);
                FishingRodBait.transform.SetParent(null);
                FishingRodBait.transform.GetChild(0).LookAt(SlimEnd.transform.position + (SlimEnd.transform.forward / 6f));
                FishingRodBait.transform.GetChild(0).localScale = new Vector3(1f, 1f, Vector3.Distance(FishingRodBait.transform.position, SlimEnd.transform.position + (SlimEnd.transform.forward / 8f)));
                if (Inventory[CurrentItemHeld].GetInt(JType.ID) != 129 || Vector3.Distance(this.transform.position, FishingRodBait.transform.position) > 25f) {
                    IsFishing = false;
                }
                if (FishingStatus.x == 0f) {
                    Ray CheckWhatHit = new Ray(FishingRodBait.transform.position, FishingRodBait.GetComponent<Rigidbody>().velocity.normalized);
                    RaycastHit CheckWhatHitHIT;
                    if (Physics.Raycast(CheckWhatHit, out CheckWhatHitHIT, 1f)) {
                        if (CheckWhatHitHIT.collider.gameObject.layer == 4 || CheckWhatHitHIT.collider.gameObject.layer == 16) {
                            // Water
                            FishingStatus = new Vector2(2f, Random.Range(5f, 30f));
                            GameObject Splash = Instantiate(EffectPrefab) as GameObject;
                            Splash.GetComponent<EffectScript>().EffectName = "BullethitWater";
                            Splash.transform.position = FishingRodBait.transform.position;
                        } else if (CheckWhatHitHIT.collider.transform.root.tag == "Mob") {
                            // Mob
                            FishingStatus = new Vector2(3f, Random.Range(0f, 10f));
                            CheckWhatHitHIT.collider.transform.root.GetComponent<MobScript>().PushbackForce = FishingRodBait.transform.GetChild(0).forward * 15f;
                            CheckWhatHitHIT.collider.transform.root.GetComponent<MobScript>().ReturnPushBack = 1f;

                            if(CheckWhatHitHIT.collider.transform.root.GetComponent<MobScript>().Panic > 0f)
                                GS.PS.AchProg("Ach_Fisherman", 0, ("vnpc_", 1));
                        } else {
                            // Nothing
                            FishingStatus = new Vector2(1f, Random.Range(0f, 10f));
                            GameObject Splash = Instantiate(EffectPrefab) as GameObject;
                            Splash.GetComponent<EffectScript>().EffectName = "BullethitBlock";
                            Splash.transform.position = FishingRodBait.transform.position;
                        }
                    }
                } else if (FishingStatus.x == 2f) {
                    FishingRodBait.GetComponent<Rigidbody>().velocity = Vector3.zero;
                    if (FishingStatus.y > 0f) {
                        FishingStatus.y -= 0.02f;
                    } else {
                        IsFishing = false;
                        ItemsShown.GetComponent<Animator>().Play("FishingRod-Pull", 0, 0f);
                        GameObject Ring = Instantiate(EffectPrefab) as GameObject;
                        Ring.transform.position = this.transform.position;
                        Ring.GetComponent<EffectScript>().EffectName = "Crank";
                        int Chance = (int)Random.Range(0f, 6.9f);
                        if (Chance == 0 || Chance == 1) {
                            GS.Mess(GS.SetString("You caught nothing", "Nic nie złowiłeś"), "Error");
                        } else if (Chance == 2) {
                            GS.Mess(GS.SetString("Your fishing rod broke!", "Twoja wędka się popsuła!"), "ItemBroke");
                            InvGet(CurrentItemHeld, 1);//Inventory[CurrentItemHeld] = "";
                        } else if (Chance == 3 || Chance == 4 || Chance == 5) {
                            int[] FishesChance = new int[] { 116, 116, 116, 116, 117, 117, 118 };
                            GS.Mess(GS.SetString("You caught a fish!", "Złowiłeś rybę!"), "Good");
                            GameObject SpawnFish = Instantiate(ItemPrefab) as GameObject;
                            SpawnFish.transform.position = FishingRodBait.transform.position;
                            int pickedFish = (int)Random.Range(0f, FishesChance.Length - 0.1f);
                            SpawnFish.GetComponent<ItemScript>().Variables.CopyFrom(GS.ItemCache[FishesChance[pickedFish]].startVariables);
                            SpawnFish.GetComponent<ItemScript>().State = 2;
                            SpawnFish.GetComponent<ItemScript>().ThrownDirection = FishingRodBait.transform.GetChild(0).forward;
                            if(pickedFish == 6) 
                                GS.PS.AchProg("Ach_Fisherman", 0, ("vcarp_", 1));
                        } else if (Chance == 6) {
                            GS.Mess(GS.SetString("You caught some trash!", "Złowiłeś jakiś przedmiot!"), "Good");
                            GameObject SpawnFish = Instantiate(ItemPrefab) as GameObject;
                            SpawnFish.transform.position = FishingRodBait.transform.position;
                            SpawnFish.GetComponent<ItemScript>().Variables.CopyFrom(GS.ItemCache[RS.TotalItems[(int)Random.Range(0f, RS.TotalItems.Length - 0.1f)]].startVariables);
                            SpawnFish.GetComponent<ItemScript>().State = 2;
                            SpawnFish.GetComponent<ItemScript>().ThrownDirection = FishingRodBait.transform.GetChild(0).forward + FishingRodBait.transform.GetChild(0).up;
                            GS.PS.AchProg("Ach_Fisherman", 0, ("vgarbage_", 1));
                        }
                    }
                } else if (FishingStatus.x == 1f) {
                    if (FishingStatus.y <= 1f) {
                        GS.Mess(GS.SetString("Your fishing rod broke!", "Twoja wędka się popsuła!"), "ItemBroke");
                        InvGet(CurrentItemHeld, 1); //Inventory[CurrentItemHeld] = "id";
                        ItemsShown.GetComponent<Animator>().Play("Fishing-Catch", 0, 0f);
                        GameObject Ring = Instantiate(EffectPrefab) as GameObject;
                        Ring.transform.position = this.transform.position;
                        Ring.GetComponent<EffectScript>().EffectName = "Crank";
                    }
                    FishingRodBait.GetComponent<Rigidbody>().velocity = new Vector3(0f, FishingRodBait.GetComponent<Rigidbody>().velocity.y, 0f);
                } else if (FishingStatus.x == 3f) {
                    if (FishingStatus.y <= 1f) {
                        GS.Mess(GS.SetString("Your fishing rod broke!", "Twoja wędka się popsuła!"), "ItemBroke");
                        InvGet(CurrentItemHeld, 1); //Inventory[CurrentItemHeld] = "id";
                        ItemsShown.GetComponent<Animator>().Play("Fishing-Catch", 0, 0f);
                        GameObject Ring = Instantiate(EffectPrefab) as GameObject;
                        Ring.transform.position = this.transform.position;
                        Ring.GetComponent<EffectScript>().EffectName = "Crank";
                    } else {
                        IsFishing = false;
                        ItemsShown.GetComponent<Animator>().Play("Fishing-Catch", 0, 0f);
                        GameObject Ring = Instantiate(EffectPrefab) as GameObject;
                        Ring.transform.position = this.transform.position;
                        Ring.GetComponent<EffectScript>().EffectName = "Crank";
                    }
                    FishingRodBait.GetComponent<Rigidbody>().velocity = new Vector3(0f, FishingRodBait.GetComponent<Rigidbody>().velocity.y, 0f);
                }
            } else {
                if (IsFishing == true) {
                    IsFishing = false;
                }
                FishingStatus = Vector2.zero;
                if (Vector3.Distance(FishingRodBait.transform.position, this.transform.position) < 1f || Inventory[CurrentItemHeld].GetInt(JType.ID) != 129) {
                    FishingRodBait.transform.position = this.transform.position;
                    FishingRodBait.GetComponent<Rigidbody>().velocity = Vector3.zero;
                    FishingRodBait.SetActive(false);
                    FishingRodBait.transform.SetParent(this.transform);
                } else {
                    FishingRodBait.transform.position = Vector3.Lerp(FishingRodBait.transform.position, this.transform.position, 0.2f);
                    FishingRodBait.transform.GetChild(0).LookAt(SlimEnd.transform.position + (SlimEnd.transform.forward / 6f));
                    FishingRodBait.transform.GetChild(0).localScale = new Vector3(1f, 1f, Vector3.Distance(FishingRodBait.transform.position, SlimEnd.transform.position + (SlimEnd.transform.forward / 8f)));
                    FishingRodBait.SetActive(true);
                    FishingRodBait.transform.SetParent(null);
                }
            }
            // Fishing rod

            // Grounded State
            if (GroundDetectorObj.GetComponent<GroundDetector>().DetectedObject != null) {
                lastGroundY = this.transform.position.y;
                // Check for water
                if (GroundDetectorObj.GetComponent<GroundDetector>().DetectedObject.GetComponent<FootstepMaterial>() != null) {
                    WhatWalkingOn = GroundDetectorObj.GetComponent<GroundDetector>().DetectedObject.GetComponent<FootstepMaterial>().WhatToPlay;
                    if (GroundDetectorObj.GetComponent<GroundDetector>().DetectedObject.GetComponent<FootstepMaterial>().WhatToPlay == "Water") {
                        InWater = true;
                        if (Inventory[CurrentItemHeld].GetInt(JType.ID) != 87 && GS.GameModePrefab.x != 1) {
                            Wet += 0.04f;
                            if (GS.Biome == 6)
                                Dirty += 0.02f;
                        }
                    } else {
                        InWater = false;
                    }
                } else {
                    InWater = false;
                }

                // Set grounded
                if (IsGrounded == false) {
                    if (this.GetComponent<Rigidbody>().velocity.y < -3f) {
                        GameObject Footstep = Instantiate(EffectPrefab) as GameObject;
                        Footstep.transform.position = this.transform.position;
                        if (InWater == true) {
                            Footstep.GetComponent<EffectScript>().EffectName = "BullethitWater";
                        } else {
                            Footstep.GetComponent<EffectScript>().EffectName = "BodyDrop";
                        }
                        RecoilCam(new Vector3(Mathf.Lerp(1f, 30f, (this.GetComponent<Rigidbody>().velocity.y + 3f) / Jump.y) * GS.CameraBobbing, 0f, 0f), 1f, 0.1f);
                    }
                    IsGrounded = true;
                }

            } else {
                IsGrounded = false;
                InWater = false;
            }

            // Check for falling damage
            if (this.GetComponent<Rigidbody>().velocity.y < Jump.y) {
                Ray CheckForFD = new Ray(this.transform.position, Vector3.up * -1f);
                RaycastHit CheckForFDHIT;
                if (Physics.Raycast(CheckForFD, out CheckForFDHIT, 1.5f, GS.IngoreMaskWP)) {
                    if (CheckForFDHIT.collider.GetComponent<FootstepMaterial>() != null) {
                        if (CheckForFDHIT.collider.GetComponent<FootstepMaterial>().WhatToPlay != "Water") {
                            Hurt(Mathf.Abs(this.GetComponent<Rigidbody>().velocity.y), "Falling", true, this.transform.position);
                            this.GetComponent<Rigidbody>().velocity = new Vector3(0f, -9f, 0f);
                        } else {
                            Ray CheckForGround = new Ray(new Vector3(this.transform.position.x, CheckForFDHIT.collider.gameObject.transform.position.y, this.transform.position.z), Vector3.down);
                            RaycastHit CheckForGroundHIT;
                            if (!Physics.Raycast(CheckForGround, out CheckForGroundHIT, 2.5f, GS.IngoreMaskWP)) {
                                SwimmingStance(true);
                            }
                        }
                    } else {
                        Hurt(Mathf.Abs(this.GetComponent<Rigidbody>().velocity.y), "Falling", true, this.transform.position);
                        this.GetComponent<Rigidbody>().velocity = new Vector3(0f, -9f, 0f);
                    }
                }
            }

            if (IsGrounded == true) {
                this.GetComponent<Rigidbody>().drag = 10f;
                if (FootstepCooldown <= 0f) {
                    FootstepCooldown = 1f;
                    Footstep.clip = MaterialBank.GetFootstep(IsSwimming ? "Swimming" : WhatWalkingOn, ref FootstepSequence);
                    Footstep.Play();
                } else {
                    FootstepCooldown -= (this.GetComponent<Rigidbody>().velocity.magnitude / Speed) / 30f;
                }
            } else {
                this.GetComponent<Rigidbody>().drag = 0f;
            }
            // Grounded State

            if (CheckForInteractables <= 0f) {
                if (InteractedGameobject != null) {
                    CheckForInteractables = 0.1f;
                } else {
                    CheckForInteractables = 0.25f;
                }
                float ClosestIntAngle = 45f;
                GameObject ClosestIntObj = null;
                for (int CheckSINT = 0; CheckSINT < ScannedInteractables.ToArray().Length; CheckSINT++) {
                    GameObject CheckedInt = ScannedInteractables.ToArray()[CheckSINT];
                    if (CheckedInt != null) {
                        Vector3 ActualPos = CheckedInt.transform.position + (CheckedInt.transform.right * CheckedInt.GetComponent<Interactions>().Offset.x) + (CheckedInt.transform.forward * CheckedInt.GetComponent<Interactions>().Offset.z) + (CheckedInt.transform.up * CheckedInt.GetComponent<Interactions>().Offset.y);
                        AngleCheck.LookAt(ActualPos);
                        Ray CheckIfSeen = new Ray(AngleCheck.position, AngleCheck.forward);
                        RaycastHit CheckIfSeenHIT;
                        if (Vector3.Distance(ActualPos, this.transform.position) < CheckedInt.GetComponent<Interactions>().InteractDistance && Quaternion.Angle(LookDir.rotation, AngleCheck.rotation) < ClosestIntAngle) {
                            if (Physics.Raycast(CheckIfSeen, out CheckIfSeenHIT, Mathf.Infinity, GS.IngoreMaskWP) && CheckIfSeenHIT.collider.gameObject == CheckedInt) {
                                ClosestIntAngle = Quaternion.Angle(LookDir.rotation, AngleCheck.rotation);
                                ClosestIntObj = CheckedInt.gameObject;
                            }
                        }
                    } else {
                        ScannedInteractables.Remove(CheckedInt);
                        CheckSINT -= 1;
                    }
                }
                if (ClosestIntObj != null) {
                    InteractedGameobject = ClosestIntObj;
                } else {
                    InteractedGameobject = null;
                }
            } else {
                CheckForInteractables -= 0.02f;
            }

            // Check For Interacted Gameobject

            // State Specific
            if (State == 1) {

                Movement();
                InteractionFunctioning();
                InventoryFunctions();
                EquipmentFunctions();
                Buffs("");

                // Stats
                Health[0] = Mathf.Clamp(Health[0], 0f, Mathf.Infinity);
                if (Health[0] > Health[1]) 
                    Health[0] = Mathf.Clamp(Health[0] - 0.02f, 100f, Mathf.Infinity);
                Food[0] = Mathf.Clamp(Food[0], 0f, Mathf.Infinity);
                Energy[0] = Mathf.Clamp(Energy[0], 0f, Energy[1]);
                Oxygen[0] = Mathf.Clamp(Oxygen[0], 0f, Oxygen[1]);

                if (Health[0] <= 0f) {
                    State = 2;
                    GS.Mess(KilledBy);

                    GS.RemoveRoundRewardsAndPunishments(GS.PlaythroughStats);
                    GS.RemoveRoundRewardsAndPunishments(RS.TempStats);

                    if(GS.Round > 1) 
                        GS.PS.AchProg("Ach_TheCycleBegins", -1);
                    if(GS.Round == 19 && GS.GameModePrefab.x == 0) 
                        GS.PS.AchProg("Ach_AWholeWeek", -1);

                    Debug.LogError("Here, add a new game over screen!");

                    GS.NeueScore = new JClass[]{
                        new (new JEntry[] {
                            new JInt (JType.RoundSettings_Score, GS.Score),
                            new JInt (JType.RoundSettings_Round, GS.Round),
                            new JInt (JType.RoundSettings_GameMode, GS.RoundSetting.GetInt(JType.RoundSettings_GameMode)),
                            new JInt (JType.RoundSettings_Difficulty, GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty)),
                            new JString (JType.RoundSettings_FileName, GS.RoundSetting.GetString(JType.RoundSettings_FileName)),
                            new JInt (JType.RoundSettings_ProfileDependance, GS.RoundSetting.GetInt(JType.RoundSettings_ProfileDependance)),
                        }),
                        new (GS.PlaythroughStats)
                    };

                    GS.SaveManipulation(GS.CurrentSave, 2);
                }

                if (EnergyRegen <= 0f && Energy[0] < Energy[1]) {
                    float DrunkSlowDown = Mathf.Clamp(1f - (Drunkenness / 100f), 0.25f, 1f);
                    if (Hydration > 0f) {
                        Energy[0] += 1f * DrunkSlowDown;
                    } else {
                        Energy[0] += 0.5f * DrunkSlowDown;
                    }
                }

                if (IsSwimming == true || IsST == true) {
                    if (Oxygen[0] > 0f && IsST == false) {
                        Oxygen[0] -= 0.02f;
                    } else if (Oxygen[0] <= 0f) {
                        Hurt(0.25f, "Drowning", false, Vector3.zero);
                    }
                } else {
                    if (Oxygen[0] < Oxygen[1]) {
                        Oxygen[0] += Oxygen[1] / 100f;
                    }
                }

                // Stats
            } else if (State == 2) {

                if (GS.Ragdolls) {

                    if (this.GetComponent<CapsuleCollider>().enabled == true) {
                        this.GetComponent<CapsuleCollider>().enabled = false;

                        if (!Gib) {
                            GameObject DropRagdoll = Instantiate(RagdollPrefab) as GameObject;
                            DropRagdoll.transform.position = this.transform.position;
                            DropRagdoll.GetComponent<RagdollScript>().DroppedBy = this.gameObject;
                            DropRagdoll.GetComponent<RagdollScript>().DeadPush = Vector3.zero;
                        }

                        this.GetComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeAll;
                    }

                    if (LookDir.parent != Gibs[0].transform && Gibs[0].activeInHierarchy) {
                        LookDir.SetParent(Gibs[Gib ? 1 : 0].transform);
                        LookDir.transform.localPosition = (Vector3.up * (Gib ? .2f : .9f)) + (Vector3.forward / 8f);
                    }

                    //LookDir.LookAt(Gibs[1].transform.position);
                    this.transform.position = Gibs[1].transform.position;
                    ItemsShown.SetActive(false);

                } else {

                    LookDir.localPosition = Vector3.MoveTowards(LookDir.localPosition, new Vector3(0, -0.75f, 0f), 0.025f * (Time.deltaTime * 50f));
                    ItemsShown.SetActive(false);

                }

                bool OnDeepWater = false;
                Ray CheckForWater = new Ray(LookDir.position, Vector3.down);
                RaycastHit CheckForWaterHIT;
                if (Physics.Raycast(CheckForWater, out CheckForWaterHIT, 0.6f)) {
                    if (CheckForWaterHIT.collider.gameObject.layer == 16) {
                        OnDeepWater = true;
                    }
                }
                if (OnDeepWater == true && IsSwimming == false) {
                    SwimmingStance(true);
                    this.GetComponent<Rigidbody>().useGravity = false;
                }
            } else if (State == 0){

                ReleaseCamera = 10f;
                ItemsShown.SetActive(false);

            }
            // State Specific

        }

    }

    void Looking() {

        if (ReleaseCamera > 0f) {
            ReleaseCamera -= 0.02f * (Time.deltaTime * 50f);
        } else if (POV != "FPP"){
            POV = "FPP";
        }

        float mouseDelta = Time.timeScale;

        // Rotation and zoom stuff specific for FPP camera and maybe third person camera
        if (POV == "FPP"){
            BonusZ = Mathf.Lerp(BonusZ, 0f, 0.1f);
            BonusZ = Mathf.Lerp(BonusZ, Vector3.Dot(this.GetComponent<Rigidbody>().velocity, this.transform.right) * GS.CameraShifting, 0.25f);
            if (CantLook <= 0f) {
                if (GS.InvertedMouse == false) {
                    LookX -= (Input.GetAxis("Mouse Y") * GS.MouseSensitivity) * mouseDelta;
                } else {
                    LookX += (Input.GetAxis("Mouse Y") * GS.MouseSensitivity) * mouseDelta;
                }
                LookX = Mathf.Clamp(LookX, -89f, 89f);
                float BonusAdd = ((Input.GetAxis("Mouse X") * GS.MouseSensitivity) * mouseDelta) * GS.CameraShifting;
                if (BonusZ + BonusAdd > -15f && BonusZ + BonusAdd < 15f) {
                    BonusZ = Mathf.Lerp(BonusZ, BonusZ + BonusAdd, 0.25f);
                }
                LookY += (Input.GetAxis("Mouse X") * GS.MouseSensitivity) * mouseDelta;
            }

            // Camera rotation
            if (CameraRecoilVars[0] > 0f) {
                float CRVPower = Mathf.Clamp((CameraRecoilVars[0] / CameraRecoilVars[1]) - (CameraRecoilVars[2] / CameraRecoilVars[3]), 0.0001f, Mathf.Infinity);
                if (CameraRecoilVars[2] > 0f) {
                    CameraRecoilVars[2] = Mathf.Clamp(CameraRecoilVars[2] - (0.02f * (Time.deltaTime * 50f)), 0f, CameraRecoilVars[3]);
                } else if (CameraRecoilVars[0] > 0f) {
                    CameraRecoilVars[0] = Mathf.Clamp(CameraRecoilVars[0] - (0.02f * (Time.deltaTime * 50f)), 0f, CameraRecoilVars[1]);
                }
                if (DrunkFluctuations[2] != 0f) {
                    MainCamera.localRotation = Quaternion.Euler((new Vector3(CameraRecoil.x * CRVPower, CameraRecoil.y * CRVPower, (CameraRecoil.z * CRVPower) + BonusZ + DrunkFluctuations[2])) * GS.CameraBobbing);
                } else {
                    MainCamera.localRotation = Quaternion.Euler((new Vector3(CameraRecoil.x * CRVPower, CameraRecoil.y * CRVPower, (CameraRecoil.z * CRVPower) + BonusZ)) * GS.CameraBobbing);
                }
            } else {
                if (DrunkFluctuations[2] != 0f) {
                    MainCamera.localRotation = Quaternion.Euler(new Vector3(0f, 0f, BonusZ + DrunkFluctuations[2]) * GS.CameraBobbing);
                } else {
                    MainCamera.localRotation = Quaternion.Euler(new Vector3(0f, 0f, BonusZ));
                }
            }
            ItemsShown.transform.localRotation = Quaternion.Euler(new Vector3(0f, 0f, -BonusZ));
            // Camera rotation

            // Zoom manipulation
            float ZoomShrink = Mathf.Lerp(0.66f, 1f, (ZoomValues[1] - ZoomValues[0]) / (ZoomValues[2] - ZoomValues[0]) );
            if (DrunkFluctuations[1] > 0f) {
                MainCamera.GetComponent<Camera>().fieldOfView = ZoomValues[1] * DrunkFluctuations[1];
                MainCamera.GetChild(0).GetComponent<Camera>().fieldOfView = Mathf.Clamp(ZoomValues[1] * ZoomShrink, 0f, 60f) * DrunkFluctuations[1];
                MainCamera.GetChild(1).GetComponent<Camera>().fieldOfView = MainCamera.GetComponent<Camera>().fieldOfView;
            } else {
                MainCamera.GetComponent<Camera>().fieldOfView = ZoomValues[1];
                MainCamera.GetChild(0).GetComponent<Camera>().fieldOfView = Mathf.Clamp(ZoomValues[1] * ZoomShrink, 0f, 60f);
                MainCamera.GetChild(1).GetComponent<Camera>().fieldOfView = MainCamera.GetComponent<Camera>().fieldOfView;
            }

            if(FOVoffset[1] > 0f) {FOVoffset[1] -= 0.02f; ZoomValues[0] = 0f; ZoomValues[3] = 0f;}
            else if(FOVoffset[0] != 0f) FOVoffset[0] = Mathf.Lerp(FOVoffset[0], 0f, 0.1f);
            ZoomValues[2] = GS.FOV + FOVoffset[0];
            if (ZoomValues[3] > 0f) {
                ZoomValues[3] -= 0.02f * (Time.unscaledDeltaTime * 50f);
                ZoomValues[1] = Mathf.MoveTowards(ZoomValues[1], ZoomValues[0], (Mathf.Abs(ZoomValues[2] - ZoomValues[0]) / 15f) * (Time.unscaledDeltaTime * 100f));
            } else {
                ZoomValues[1] = Mathf.MoveTowards(ZoomValues[1], ZoomValues[2], (Mathf.Abs(ZoomValues[2] - ZoomValues[0]) / 15f) * (Time.unscaledDeltaTime * 100f));
            }
            // Zoom manipulation

        }

        if (POV == "FPP") {

            if (MainCamera.parent != LookDir) {
                MainCamera.SetParent(LookDir);
            }

            if (State == 1) {

                LookDir.transform.localRotation = Quaternion.Lerp(LookDir.transform.localRotation, Quaternion.Euler(new Vector3(LookX, 0f, 0f)), (1f - GS.MouseSmoothness * 0.8f) * (Time.deltaTime * 50f));
                this.transform.rotation = Quaternion.Lerp(this.transform.rotation, Quaternion.Euler(new Vector3(0f, LookY, 0f)), (1f - GS.MouseSmoothness * 0.8f) * (Time.deltaTime * 50f));

                // Camera when crouching
                if (IsSwimming == false) {
                    LookDir.transform.localPosition = Vector3.Lerp(new Vector3(0f, 0.75f, 0f), new Vector3(0f, -0.1f, 0f), IsCrouching);
                } else {
                    LookDir.transform.localPosition = Vector3.zero;
                }

                // Item held shake
                if (GS.CameraBobbing > 0f) {
                    if (CantLook <= 0f) {
                        ItemShakePos += new Vector3((Input.GetAxis("Mouse X") / 1000f) * (Time.deltaTime * 100f), (Input.GetAxis("Mouse Y") / 1000f) * (Time.deltaTime * 100f), 0f) * GS.CameraBobbing;
                    }
                    ItemShakePos = Vector3.Lerp(ItemShakePos, Vector3.zero, 0.5f);
                } else {
                    ItemShakePos = Vector3.zero;
                }
                ItemShakePos = Vector3.ClampMagnitude(ItemShakePos /* GS.CameraBobbing*/, 0.01f);

                // DrunknessFluctuations
                if (DrunkFluctuations[0] > 0f && GS.CameraBobbing > 0f) {
                    DrunkFluctuations[0] -= 0.01f * (Time.deltaTime * 100f);
                    if (DrunkFluctuations[0] < 5f) {
                        DrunkFluctuations[1] = Mathf.Lerp(
                            Mathf.Lerp(1f, 0.5f, (Drunkenness / 100f)),
                            Mathf.Lerp(1f, 1.5f, (Drunkenness / 100f)), DrunkFluctuations[0] / 5f);
                        DrunkFluctuations[2] = Mathf.Lerp(-30f * (Drunkenness / 100f), 30f * (Drunkenness / 100f), DrunkFluctuations[0] / 5f);
                    } else {
                        DrunkFluctuations[1] = Mathf.Lerp(
                            Mathf.Lerp(1f, 1.5f, (Drunkenness / 100f)),
                            Mathf.Lerp(1f, 0.5f, (Drunkenness / 100f)), (DrunkFluctuations[0] - 5f) / 5f);
                        DrunkFluctuations[2] = Mathf.Lerp(30f * (Drunkenness / 100f), -30f * (Drunkenness / 100f), (DrunkFluctuations[0] - 5f) / 5f);
                    }
                } else if (Drunkenness > 0f && GS.CameraBobbing > 0f) {
                    DrunkFluctuations[0] = 10f;
                } else {
                    DrunkFluctuations = new float[] { 0f, 0f, 0f };
                }

                // Zooming
                float ZoomVar = 1f;
                float ZoomShakeScaler = 1f;
                Vector3 PosChange = Vector3.zero;
                float LerpSpeed = 0.2f;
                if (ZoomValues[1] != ZoomValues[2] && AimPart != null) {
                    ZoomVar = (ZoomValues[1] - ZoomValues[0]) / (ZoomValues[2] - ZoomValues[0]);
                    ZoomShakeScaler = Mathf.Lerp(0.1f, 1f, ZoomVar);
                    PosChange += Vector3.Lerp(AimPart, Vector3.zero, ZoomVar);
                }
                if (ZoomVar > 0f && ZoomVar < 1f) {
                    LerpSpeed = 1f;
                }

                float EnableCB = 1f;
                if (GS.CameraBobbing > 0f) {
                    EnableCB = GS.CameraBobbing;
                } else {
                    EnableCB = 0f;
                }
                //CBAxis *= EnableCB;
                if (IsGrounded == true && IsSwimming == false) {
                    MainCamera.localPosition = Vector3.Lerp(MainCamera.localPosition, new Vector3(CBAxis / 3f, Mathf.Abs(CBAxis) / 4f, 0f), 0.1f * (Time.deltaTime * 50f));
                    ItemsShown.transform.localPosition = Vector3.Lerp(ItemsShown.transform.localPosition + (ItemShakePos * ZoomShakeScaler), (new Vector3(CBAxis / -40f, Mathf.Abs(CBAxis) / 80f, 0f) * ZoomShakeScaler) + PosChange, LerpSpeed * (Time.deltaTime * 50f));
                    if (this.GetComponent<Rigidbody>().velocity.magnitude > 0.1f) {
                        CBAxis += ((this.GetComponent<Rigidbody>().velocity.magnitude / Speed) / 15f * CBDir) * (Time.deltaTime * 50f) * GS.CameraBobbing;
                        if (CBAxis > EnableCB) {
                            CBDir = -1;
                        } else if (CBAxis < -EnableCB) {
                            CBDir = 1;
                        }
                    } else {
                        CBAxis = Mathf.Lerp(0f, CBAxis, Time.deltaTime);
                    }
                } else {
                    float YshakeScaler = 0f;
                    if (GS.CameraShifting > 0f) {
                        YshakeScaler = ((this.GetComponent<Rigidbody>().velocity.y / 200f) * ZoomShakeScaler) * GS.CameraShifting;
                    }
                    MainCamera.localPosition = Vector3.Lerp(MainCamera.localPosition, Vector3.zero, 0.1f * (Time.deltaTime * 50f));
                    ItemsShown.transform.localPosition = Vector3.Lerp(ItemsShown.transform.localPosition + (ItemShakePos * ZoomShakeScaler), new Vector3(0f, Mathf.Clamp(YshakeScaler, -0.03f, 0.03f), 0f) + PosChange, LerpSpeed * (Time.deltaTime * 50f));
                }

                // Camera Bobbing

                // Camera Shake
                if (CameraShakeForce[1] > 0f) {
                    MainCamera.localPosition = new Vector3(Random.Range(-CameraShakeForce[0], CameraShakeForce[0]), Random.Range(-CameraShakeForce[0], CameraShakeForce[0]), Random.Range(-CameraShakeForce[0], CameraShakeForce[0])) * (CameraShakeForce[1] / CameraShakeForce[2]);
                }
                if (CameraShakeForce[1] > 0f) {
                    CameraShakeForce[1] -= 0.01f * (Time.deltaTime * 50f);
                }
                // Camera Shake
            } else {
                MainCamera.localPosition = Vector3.zero;
            }

        } else if (POV == "Spectate"){

            if (MainCamera.parent == LookDir) {
                MainCamera.SetParent(null);
            }

            MainCamera.transform.position = Vector3.Lerp(MainCamera.transform.position, CAMvectors[0], CAMvariables[0]);
            MainCamera.transform.rotation = Quaternion.Lerp(MainCamera.transform.rotation, Quaternion.LookRotation(CAMvectors[1] - MainCamera.transform.position), CAMvariables[1]);

            MainCamera.GetChild(0).GetComponent<Camera>().fieldOfView = MainCamera.GetChild(1).GetComponent<Camera>().fieldOfView = MainCamera.GetComponent<Camera>().fieldOfView = Mathf.Lerp( MainCamera.GetComponent<Camera>().fieldOfView, CAMvariables[2], 0.2f * (Time.deltaTime * 50f));

        } else {

            if (MainCamera.parent == LookDir) {
                MainCamera.SetParent(null);
            }

        }

        // Minimap correction
        MinimapCamera.LookAt(MinimapCamera.position + Vector3.Cross(MainCamera.right, Vector3.up));

    }

    bool CheckStamina(float amount, int importance) {
        // Importance: 0 - normal action 1 - sprinting and jumping
        if(IsCasual){
            if (importance == 0 || CantUseItem <= 0f || Hydration > 0f || Adrenaline > 0f)
                return true;
        } else {
            if (Energy[0] >= amount)
                return true;
        }
        return false;
    }

    void StaminaDrain(float amount) {
        if(!IsCasual) {
            Energy[0] -= amount;
            EnergyRegen = 1f;
        }
    }

    void Movement() {

        // Normal vs Swimming state
        if (IsSwimming == false) {
            this.GetComponent<Rigidbody>().useGravity = true;
            this.GetComponent<CapsuleCollider>().height = Mathf.Lerp(2f, 1f, IsCrouching);
            this.GetComponent<CapsuleCollider>().center = Vector3.Lerp(new Vector3(0f, 0f, 0f), new Vector3(0f, -0.5f, 0f), IsCrouching);
            GroundDetectorObj.SetActive(true);
        } else {
            this.GetComponent<Rigidbody>().useGravity = false;
            this.GetComponent<CapsuleCollider>().height = 0.5f;
            this.GetComponent<CapsuleCollider>().center = Vector3.zero;
            GroundDetectorObj.SetActive(false);
            InWater = true;
            this.GetComponent<Rigidbody>().drag = 0f;
        }

        // Check if should swim
        Ray CheckIfSwimUP = new Ray(this.transform.position, Vector3.up);
        Ray CheckIfSwimDOWN = new Ray(this.transform.position, Vector3.down);
        List<RaycastHit> Hits = new List<RaycastHit>();
        Hits.AddRange(Physics.RaycastAll(CheckIfSwimUP, Mathf.Infinity, GS.GetComponent<GameScript>().IngoreMaskWP));
        Hits.AddRange(Physics.RaycastAll(CheckIfSwimDOWN, Mathf.Infinity, GS.GetComponent<GameScript>().IngoreMaskWP));
        foreach (RaycastHit CheckIfSwimHIT in Hits) {
            if (CheckIfSwimHIT.collider.gameObject.layer == 16) {
                if (this.transform.position.y < CheckIfSwimHIT.transform.position.y && IsSwimming == false) {
                    SwimmingStance(true);
                } else if (this.transform.position.y > CheckIfSwimHIT.transform.position.y && IsSwimming == true) {
                    SwimmingStance(false);
                }
            }
        }

        // Pushback
        if (Pushback_Return.x > 0f)
            Pushback_Return.x -= Time.fixedDeltaTime;
        float pushLerp = Mathf.Clamp01((Pushback_Return.x * 2f) / Pushback_Return.y);

        if (CantMove <= 0f && IsSwimming == false) {

            // Enter Swimming state
            if (GS.ReceiveButtonPress("Crouch", "Hold") > 0f && GroundDetectorObj.GetComponent<GroundDetector>().DetectedObject != null) {
                if (GroundDetectorObj.GetComponent<GroundDetector>().DetectedObject.name == "DeepWater") {
                    Ray CheckForGround = new Ray(new Vector3(this.transform.position.x, GroundDetectorObj.GetComponent<GroundDetector>().DetectedObject.transform.position.y, this.transform.position.z), Vector3.down);
                    RaycastHit CheckForGroundHIT;
                    if (!Physics.Raycast(CheckForGround, out CheckForGroundHIT, 2.5f, GS.IngoreMaskWP)) {
                        SwimmingStance(true);
                    }
                }
            }

            //if (IsGrounded == true) {

            // Crouching
            if ((GS.ReceiveButtonPress("Crouch", "Hold") > 0f && InWater == false) || InBox == true) {
                IsCrouching = Mathf.MoveTowards(IsCrouching, 1f, 0.2f);
            } else {
                IsCrouching = Mathf.MoveTowards(IsCrouching, 0f, 0.2f);
            }

            if (IsCrouching > 0f) {
                Ray CheckForRoof = new Ray(this.transform.position, Vector3.up);
                RaycastHit CheckForRoofHIT;
                if (Physics.Raycast(CheckForRoof, out CheckForRoofHIT, 1f, GS.IngoreMaskWP)) {
                    IsCrouching = 1f;
                }
            }
            // Crouching

            // Walking
            float GotSpeed = 0f;
            int moved = 0;
            int SlowDown = 0; // 0 Normal   1 Can't sprint   2 Slow Movement   3 Can't jump

            if ((InWater == true && Inventory[CurrentItemHeld].GetInt(JType.ID) != 87) || IsCrouching > 0f || Inventory[CurrentItemHeld].GetInt(JType.ID) == 998 || IsOpeningChest > 0f) {
                SlowDown = 3;
            } else if (ZoomValues[1] != ZoomValues[2]) {
                SlowDown = 2;
            } else if (IsHS == true || RS.RoundState == "TealState") {
                SlowDown = 1;
            } else if (BrokenBone == 1) {
                SlowDown = 4;
            } else {
                SlowDown = 0;
            }


            if (IsCrouching <= 0f && IsGrounded && GS.ReceiveButtonPress("Sprint", "Hold") > 0f && GS.ReceiveButtonPress("Sprint", "Hold") > 0f && CheckStamina(10f, 1) && SlowDown == 0){
                // Sprinting
                MoveDirNorm = Vector3.MoveTowards(MoveDirNorm, this.transform.forward, 0.25f);
                moved = 2;
            } else if (IsGrounded){
                // Walking
                MoveDirNorm = Vector3.MoveTowards(MoveDirNorm, (this.transform.forward * GS.ReceiveButtonPress("MoveForward", "Hold")) + (this.transform.forward * -GS.ReceiveButtonPress("MoveBackwards", "Hold")) + (this.transform.right * GS.ReceiveButtonPress("MoveRight", "Hold")) + (this.transform.right * -GS.ReceiveButtonPress("MoveLeft", "Hold")), 0.25f);
                moved = 1;
            } else if (GS.ReceiveButtonPress("MoveForward", "Hold") > 0f ||GS.ReceiveButtonPress("MoveBackwards", "Hold") > 0f||GS.ReceiveButtonPress("MoveRight", "Hold") > 0f || GS.ReceiveButtonPress("MoveLeft", "Hold") > 0f) {
                // Prevent surfing
                if (this.GetComponent<Rigidbody>().velocity.y > Jump.x) {
                    normalizeMidAir = new (1f, this.GetComponent<Rigidbody>().velocity.y);
                    MoveDirNorm = -MoveDirNorm;
                } else if (normalizeMidAir.x <= 0f) {
                    // Midair
                    MoveDirNorm = Vector3.MoveTowards(MoveDirNorm, (this.transform.forward * GS.ReceiveButtonPress("MoveForward", "Hold")) + (this.transform.forward * -GS.ReceiveButtonPress("MoveBackwards", "Hold")) + (this.transform.right * GS.ReceiveButtonPress("MoveRight", "Hold")) + (this.transform.right * -GS.ReceiveButtonPress("MoveLeft", "Hold")), 0.05f);
                    moved = 1;
                }
                    
                    
            }

                MoveDirNorm = Vector3.ClampMagnitude(MoveDirNorm, 1f);

                if (InWater == true) {
                    GotSpeed = SwimmingSpeed;
                } else {
                    GotSpeed = Speed;
                }

                float WetSlowDown = 1f;
                if (InWater != true && Wet > 0f) {
                    WetSlowDown = (1f - (Wet / 150f));
                } else if (InWater == true && Wet > 0f) {
                    WetSlowDown = (1f + (Wet / 300f));
                }

                if (moved == 2) {
                    StaminaDrain(.25f);
                    MoveDirSpeed = (MoveDirNorm * (GotSpeed * 2f)) * (1f - (Drunkenness / 150f)) * WetSlowDown;
                    FOVoffset = new float[]{Mathf.Lerp(FOVoffset[0], 7.5f, 0.2f), 0.1f};
                } else if (moved == 1) {
                    if (SlowDown >= 2) MoveDirSpeed = (MoveDirNorm * (GotSpeed / 2f)) * (1f - (Drunkenness / 150f)) * WetSlowDown;
                    else MoveDirSpeed = (MoveDirNorm * GotSpeed) * (1f - (Drunkenness / 150f)) * WetSlowDown;
                }

            if(moved != 0 || Pushback_Return.x > 0f || normalizeMidAir.x > 0f) {
                normalizeMidAir.x = Mathf.Max(normalizeMidAir.x - Time.fixedDeltaTime * 2f, 0f);

                this.GetComponent<Rigidbody>().velocity = new Vector3(
                    Mathf.Lerp(MoveDirSpeed.x, Pushback_Force.x, pushLerp),
                    normalizeMidAir.x > 0f
                        ? Mathf.Lerp(-normalizeMidAir.y, normalizeMidAir.y, normalizeMidAir.x)
                        : Mathf.Lerp(this.GetComponent<Rigidbody>().velocity.y, Pushback_Force.y, pushLerp),
                    Mathf.Lerp(MoveDirSpeed.z, Pushback_Force.z, pushLerp)
                );
            }
                // Walking

                // Jumping
                if ((IsGrounded || this.GetComponent<Rigidbody>().velocity.magnitude <= 0f) && GS.ReceiveButtonPress("Jump", "Hold") > 0f && CheckStamina(25f, 1) && JumpCooldown <= 0f && SlowDown is not 3 or 4) {
                    JumpCooldown = 1f;
                    StaminaDrain(25f);
                    this.transform.position += Vector3.up * 0.25f;
                    this.GetComponent<Rigidbody>().velocity = new Vector3(this.GetComponent<Rigidbody>().velocity.x, 0f, this.GetComponent<Rigidbody>().velocity.z);
                    this.GetComponent<Rigidbody>().AddForce(this.transform.up * Jump.x, ForceMode.VelocityChange);
                    GameObject JumpEffect = Instantiate(EffectPrefab) as GameObject;
                    JumpEffect.transform.position = this.transform.position;
                    JumpEffect.GetComponent<EffectScript>().EffectName = "Jumping";
                    RecoilCam(new Vector3(-10f * GS.CameraBobbing, 0f, 0f), 1f, 0.1f);
                }
                // Jumping

            /*} else {

                // Mid air control
                Vector3 midAir = (this.transform.forward * GS.ReceiveButtonPress("MoveForward", "Hold")) + (this.transform.forward * -GS.ReceiveButtonPress("MoveBackwards", "Hold")) + (this.transform.right * GS.ReceiveButtonPress("MoveRight", "Hold")) + (this.transform.right * -GS.ReceiveButtonPress("MoveLeft", "Hold"));
                float momentum = this.GetComponent<Rigidbody>().velocity.magnitude;
                Vector3 midAirA = Vector3.ClampMagnitude(midAir, 1f) * Mathf.Clamp(momentum, Speed, Speed*2f);
                midAirA.y = this.GetComponent<Rigidbody>().velocity.y;
                if(midAir.magnitude > 0.1f)
                    this.GetComponent<Rigidbody>().velocity = Vector3.MoveTowards(this.GetComponent<Rigidbody>().velocity, midAirA, 0.5f);

            }*/

        } else if (CantMove <= 0f && IsSwimming == true) {

            // Leave swimming state
            Ray CheckForSurface = new Ray(this.transform.position, this.transform.up);
            RaycastHit CheckForSurfaceHIT;
            if (Physics.Raycast(CheckForSurface, out CheckForSurfaceHIT, 0.6f, GS.IngoreMaskWP)) {
                if (CheckForSurfaceHIT.collider.name == "DeepWater") {
                    SwimmingStance(false);
                }
            }

            // Swimming
            float Drown = -0.25f;
            if (GS.ReceiveButtonPress("Jump", "Hold") > 0f || Inventory[CurrentItemHeld].GetInt(JType.ID) == 87) {
                Drown = 1f;
            }
            Vector3 SwimDir = Vector3.ClampMagnitude(MainCamera.forward * Input.GetAxis("Vertical") + MainCamera.right * Input.GetAxis("Horizontal") + this.transform.up * Drown, 1f);
            Vector3 SwimDirA = (SwimDir * (SwimmingSpeed / 2f)) * (1f - (Drunkenness / 150f));
            this.GetComponent<Rigidbody>().velocity = Vector3.Lerp (
                Vector3.Lerp(this.GetComponent<Rigidbody>().velocity, SwimDirA, 0.1f),
                Pushback_Force,
                pushLerp
            );

        }

    }

    void InteractionFunctioning(){

        if (InteractedGameobject != null) {
            if (InteractedGameobject.transform.parent != null && InteractedGameobject.transform.parent.tag == "Interactable" && GS.ReceiveButtonPress("Interaction", "Hold") > 0f) {
                if (InteractedGameobject.GetComponent<Interactions>().Options[InteractedGameobject.GetComponent<Interactions>().ThisOption] == "BreakBarel" && CantInteract <= 0f && CheckStamina(10f, 0)) {
                    CantInteract = 1f;
                    StaminaDrain(10f);
                    InteractedGameobject.transform.parent.GetComponent<InteractableScript>().Interaction("Break", 1f);
                } else if (InteractedGameobject.GetComponent<Interactions>().Options[InteractedGameobject.GetComponent<Interactions>().ThisOption] == "EscapeTunel" && CantInteract <= 0f) {
                    CantInteract = 1f;
                    ReleaseCamera = 9999f;
                    POV = "Spectate";
                    CAMvectors = new Vector3[]{
                        InteractedGameobject.transform.position + (InteractedGameobject.transform.right * 30f) + (InteractedGameobject.transform.forward * 10f) + (InteractedGameobject.transform.up * Random.Range(-15f, 15f)),
                        InteractedGameobject.transform.position};
                    CAMvariables = new float[]{0.05f, 0.05f, 60f};
                    RS.SpecialEvent("ESCtunnel");
                    if(GS.Round == 5 && GS.GameModePrefab.x == 0) 
                        GS.PS.AchProg("Ach_TheNextDay", -1);
                    
                    // Remove kit in use - after escaping
                    if (KitInUse.GetString(JType.Profile_Item_ID) != "")
                        GS.PS.RemoveItem(KitInUse, 1);
                } else if (InteractedGameobject.GetComponent<Interactions>().Options[InteractedGameobject.GetComponent<Interactions>().ThisOption] == "Door" && CantInteract <= 0f) {
                    CantInteract = 0.5f;
                    InteractedGameobject.transform.parent.GetComponent<InteractableScript>().Interaction("Door", 0f);
                } else if (InteractedGameobject.GetComponent<Interactions>().Options[InteractedGameobject.GetComponent<Interactions>().ThisOption] == "VendingMachine" && CantInteract <= 0f) {
                    MainCanvas.DialogedMob = InteractedGameobject.transform.parent.gameObject;
                    MainCanvas.DialogSetting = "VendingMachine";
                } else if (InteractedGameobject.GetComponent<Interactions>().Options[InteractedGameobject.GetComponent<Interactions>().ThisOption] == "EmergencyItem" && InteractedGameobject.transform.parent.GetComponent<InteractableScript>().Variables.GetFloat(JType.VariableA) >= 0f && CantInteract <= 0f) {
                    CantInteract = 0.5f;
                    InteractedGameobject.transform.parent.GetComponent<InteractableScript>().Interaction("GetItem", 0f);
                } else if (InteractedGameobject.GetComponent<Interactions>().Options[InteractedGameobject.GetComponent<Interactions>().ThisOption] == "RingBell" && InteractedGameobject.transform.parent.GetComponent<InteractableScript>().Variables.GetFloat(JType.VariableA) == 0f && CantInteract <= 0f) {
                    CantInteract = 0.5f;
                    InteractedGameobject.transform.parent.GetComponent<InteractableScript>().Interaction("RingTheBell", 0f);
                } else if (InteractedGameobject.GetComponent<Interactions>().Options[InteractedGameobject.GetComponent<Interactions>().ThisOption] == "GrabAmmo" && InteractedGameobject.transform.parent.GetComponent<InteractableScript>().Variables.GetFloat(JType.VariableA) > 0f && CantInteract <= 0f) {
                    CantInteract = 0.25f;
                    InteractedGameobject.transform.parent.GetComponent<InteractableScript>().Interaction("GatherAmmo", 0f);
                }
            } else if (InteractedGameobject.transform.parent != null && InteractedGameobject.transform.parent.tag == "Chest" && GS.ReceiveButtonPress("Interaction", "Hold") > 0f && CantInteract <= 0f) {
                if (InteractedGameobject.GetComponent<Interactions>().Options[InteractedGameobject.GetComponent<Interactions>().ThisOption] == "OpenChest" && InteractedGameobject.transform.parent.GetComponent<ChestScript>().State == 0 && CantInteract <= 0f) {
                    InteractedGameobject.transform.parent.GetComponent<ChestScript>().Open(this);
                    CantUseItem = Mathf.Max(CantUseItem, .1f);
                    CantSwitchItem = Mathf.Max(CantSwitchItem, .1f);
                    IsOpeningChest = Mathf.Max(IsOpeningChest, .1f);
                    ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Pullup", Inventory[CurrentItemHeld].GetInt(JType.ID), ""), 0, 0f);
                }
            } else if (InteractedGameobject.transform.parent != null && InteractedGameobject.transform.parent.tag == "Plant" && GS.ReceiveButtonPress("Interaction", "Hold") > 0f && CantInteract <= 0f) {
                if (InteractedGameobject.GetComponent<Interactions>().Options[InteractedGameobject.GetComponent<Interactions>().ThisOption] == "Harvest") {
                    InteractedGameobject.transform.parent.GetComponent<PlantScript>().Harvest();
                    CantUseItem = Mathf.Max(CantUseItem, .1f);
                    CantSwitchItem = Mathf.Max(CantSwitchItem, .1f);
                    IsOpeningChest = Mathf.Max(IsOpeningChest, .1f);
                }
            } else if (InteractedGameobject.tag == "Mob" && GS.ReceiveButtonPress("Interaction", "Hold") > 0f) {
                if (InteractedGameobject.GetComponent<Interactions>().Options[InteractedGameobject.GetComponent<Interactions>().ThisOption] == "TalkTo" && CantInteract <= 0f) {
                    MainCanvas.DialogedMob = InteractedGameobject;
                    MainCanvas.DialogSetting = "Default";
                    InteractedGameobject.GetComponent<MobScript>().AiMovePosition = this.transform.position;
                }
            }
        }

    }

    public void InvGet(int Where, int Spec, int stackAmount = 1){

        switch(Spec){
            case 1: // remove item
                if(Inventory[Where].Exists(JType.Item_StackQuantity) && Inventory[Where].GetInt(JType.Item_StackQuantity) > stackAmount) {
                    
                    int itemID = Inventory[Where].GetInt(JType.ID);
                    int keepStack = Inventory[Where].GetInt(JType.Item_StackQuantity) - stackAmount;
                    Inventory[Where] = new JClass(GS.ItemCache[itemID].startVariables);
                    Inventory[Where].SetInt(JType.Item_StackQuantity, keepStack);//= GS.SetSemiClass(Inventory[at], "sq", keepStack.ToString());
                
                } else 
                    Inventory[Where] = new (0, JTemplate.JustID);
                break;
            case 2: case -1: case -2: // drop item - drop item by player - throw item by player
                    stackAmount = (int)Mathf.Clamp(stackAmount, 0, Inventory[Where].GetInt(JType.Item_StackQuantity));
                    GameObject DropItem = Instantiate(ItemPrefab) as GameObject;
                    DropItem.transform.position = this.transform.position + LookDir.forward * 0.5f;
                    DropItem.GetComponent<ItemScript>().Variables.CopyFrom(Inventory[Where]);

                    if(DropItem.GetComponent<ItemScript>().Variables.Exists(JType.Item_StackQuantity)) 
                        DropItem.GetComponent<ItemScript>().Variables.SetInt(JType.Item_StackQuantity, stackAmount);// = GS.SetSemiClass(DropItem.GetComponent<ItemScript>().Variables, "sq", stackAmount.ToString());
                    
                    DropItem.GetComponent<ItemScript>().DroppedBy = this.gameObject;
                    if (Spec == -1) DropItem.GetComponent<ItemScript>().DroppedBy = this.gameObject;
                    else if (Spec == -2){
                        DropItem.transform.position = LookDir.position + LookDir.forward * 0.5f;
                        DropItem.GetComponent<ItemScript>().ThrownDirection = LookDir.forward;
                        DropItem.GetComponent<ItemScript>().State = 2;
                        DropItem.GetComponent<ItemScript>().DroppedBy = this.gameObject;
                        DropItem.GetComponent<ItemScript>().transform.forward = LookDir.forward;
                        ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Throw", Inventory[CurrentItemHeld].GetInt(JType.ID), ""), 0, 0f);
                    }
                    InvGet(Where, 1, stackAmount);
                break;
        }

    }


    public void InvGet(JClass What, int Spec, int stackAmount = 1){

        switch(Spec){
            case 0: // Add item
                What = new JClass(What);
                string cash = What.GetString(JType.Item_Cacheable);

                if(cash == ""){

                    int stackable = 0;
                    int ammostack = 0;

                    if (stackAmount > 1) {
                        stackable = 1;
                        What.SetInt(JType.Item_StackQuantity, stackAmount);
                    } else if(What.Exists(JType.Item_StackQuantity)) {
                        stackable = 1;
                        stackAmount = What.GetInt(JType.Item_StackQuantity);
                    } else if(What.Exists(JType.Item_AmmoStack)) {
                        ammostack = (int)What.GetFloat(JType.VariableA);
                    }

                    if(stackable == 1) {
                        for (int cfq = 0; cfq <= MaxInventorySlots; cfq++) {
                            if(cfq == MaxInventorySlots) 
                                stackable = 2;
                            else if ( Inventory[cfq].GetInt(JType.ID) == What.GetInt(JType.ID)) {// && GS.RemoveSemiClass(Inventory[cfq], "sq") == GS.RemoveSemiClass(What, "sq") ) {
                                JClass checkA = new ();
                                checkA.CopyFrom(Inventory[cfq]);
                                checkA.Remove(JType.Item_StackQuantity);

                                JClass checkB = new ();
                                checkB.CopyFrom(What);
                                checkB.Remove(JType.Item_StackQuantity);

                                if (checkA.CompareTo(checkB))
                                    Inventory[cfq].SetInt(JType.Item_StackQuantity, stackAmount, Maths.Add);// = GS.SetSemiClass(Inventory[cfq], "sq", "/+" + stackAmount);
                                else
                                    stackable = 2;

                                break;
                            }
                        }
                    } else if (ammostack > 0) {
                        for (int fmag = 0; fmag <= MaxInventorySlots; fmag++) {
                            if(fmag == MaxInventorySlots) 
                                ammostack = 0;
                            else if ( Inventory[fmag].GetInt(JType.ID) == What.GetInt(JType.ID) ) {
                                Inventory[fmag].SetFloat(JType.VariableA, ammostack, Maths.Add);//GS.SetSemiClass(Inventory[fmag], "va", "/+" + ammostack);
                                break;
                            }
                        }
                    }

                    if(stackable != 1 && ammostack <= 0){
                        if(Inventory[CurrentItemHeld].GetInt(JType.ID) == 0){
                            Inventory[CurrentItemHeld] = What;
                        } else {
                            for (int ci = 0; ci <= MaxInventorySlots; ci++) {
                                if(ci == MaxInventorySlots) {
                                    GameObject DropItem = Instantiate(ItemPrefab) as GameObject;
                                    DropItem.transform.position = this.transform.position + LookDir.forward * 1f;
                                    DropItem.GetComponent<ItemScript>().Variables.CopyFrom(What);
                                    DropItem.GetComponent<ItemScript>().DroppedBy = this.gameObject;
                                } else if (Inventory[ci].GetInt(JType.ID) == 0) {
                                    Inventory[ci] = What;
                                    break;
                                }
                            }
                        }
                    }

                } else {

                    switch (cash) {
                        case "Money":
                            GS.Money += (int)What.GetFloat(JType.VariableA);
                            break;
                        case "Ammo":
                            GS.Ammo += (int)What.GetFloat(JType.VariableA);
                            break;
                    }

                }
                break;
            case 1: // remove item
                for(int rs = 0; rs < MaxInventorySlots; rs++) 
                    if (Inventory[rs].CompareTo(What)) {
                        if(Inventory[rs].Exists(JType.Item_StackQuantity) && Inventory[rs].GetInt(JType.Item_StackQuantity) > stackAmount) {
                            int itemID = Inventory[rs].GetInt(JType.ID);
                            int keepStack = Inventory[rs].GetInt(JType.Item_StackQuantity) - stackAmount;
                            Inventory[rs] = new JClass(GS.ItemCache[itemID].startVariables);
                            Inventory[rs].SetInt(JType.ID, itemID);
                            Inventory[rs].SetInt(JType.Item_StackQuantity, keepStack);// = GS.SetSemiClass(Inventory[rs], "sq", keepStack.ToString());
                        } else // ] == null
                            Inventory[rs] = new (0, JTemplate.JustID);
                        break;
                    }
                break;
            case 2: case -1: case -2: // drop item - drop item by player - throw item by player
                for(int rs = 0; rs < MaxInventorySlots; rs++) {
                    if (Inventory[rs] == What) {
                        stackAmount = (int)Mathf.Clamp(stackAmount, 0, Inventory[rs].GetInt(JType.Item_StackQuantity));
                        GameObject DropItem = Instantiate(ItemPrefab) as GameObject;
                        DropItem.transform.position = this.transform.position + LookDir.forward * 0.5f;
                        DropItem.GetComponent<ItemScript>().Variables.CopyFrom(What);

                        if(DropItem.GetComponent<ItemScript>().Variables.Exists(JType.Item_StackQuantity))//GS.ExistSemiClass(DropItem.GetComponent<ItemScript>().Variables, "sq")) 
                            DropItem.GetComponent<ItemScript>().Variables.SetInt(JType.Item_StackQuantity, stackAmount);//= GS.SetSemiClass(DropItem.GetComponent<ItemScript>().Variables, "sq", stackAmount.ToString());
                        
                        if (Spec == -1) 
                            DropItem.GetComponent<ItemScript>().DroppedBy = this.gameObject;
                        else if (Spec == -2){
                            DropItem.transform.position = LookDir.position + LookDir.forward * 0.5f;
                            DropItem.GetComponent<ItemScript>().ThrownDirection = LookDir.forward;
                            DropItem.GetComponent<ItemScript>().State = 2;
                            DropItem.GetComponent<ItemScript>().DroppedBy = this.gameObject;
                            DropItem.GetComponent<ItemScript>().transform.forward = LookDir.forward;
                            ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Throw", Inventory[CurrentItemHeld].GetInt(JType.ID), ""), 0, 0f);
                        }

                        InvGet(rs, 1, stackAmount);
                        break;
                    }
                }
                break;
        }

    }

    // Save inventory and equipment into JClass with two JLists
    public void InvEq_save () {
        List<JClass> getInv = new ();
        for (int gi = 0; gi < 10; gi++)
            getInv.Add(Inventory[gi]);

        List<JClass> getEq = new ();
        for (int ge = 0; ge < 4; ge++)
            getEq.Add(Equipment[ge]);

        InvEqCache = new(new JEntry[]{
            new JList(JType.InvEqCache_Inventory, getInv),
            new JList(JType.InvEqCache_Equipment, getEq)
        });
    }

    // Get JClass with two JLists, and load their values into inventory and equipment
    public void InvEq_load (JClass loadedData) {
        List<JClass> getInv = loadedData.GetList(JType.InvEqCache_Inventory).Value;
        List<JClass> getEq = loadedData.GetList(JType.InvEqCache_Equipment).Value;

        for (int gi = 0; gi < 10; gi++)
            Inventory[gi].CopyFrom(getInv[gi]);
        for (int ge = 0; ge < 4; ge++)
            Equipment[ge].CopyFrom(getEq[ge]);
    }

    public void InventoryFunctions(){

            string AnimationAddition = "";

            // BackPack Limitation
            CurrentItemHeld = (int)Mathf.Clamp(0f, CurrentItemHeld, 9f);
            // BackPack Limitation

            // SwitchItemSlots
            string SwitchItemSound = CurrentItemHeld.ToString();
            if (CantSwitchItem <= 0f) {

                int ChangeTo = -1;
                if (Input.GetKey(KeyCode.Alpha1) & MaxInventorySlots >= 1) {
                    ChangeTo = 0;
                } else if (Input.GetKey(KeyCode.Alpha2) & MaxInventorySlots >= 2) {
                    ChangeTo = 1;
                } else if (Input.GetKey(KeyCode.Alpha3) & MaxInventorySlots >= 3) {
                    ChangeTo = 2;
                } else if (Input.GetKey(KeyCode.Alpha4) & MaxInventorySlots >= 4) {
                    ChangeTo = 3;
                } else if (Input.GetKey(KeyCode.Alpha5) & MaxInventorySlots >= 5) {
                    ChangeTo = 4;
                } else if (Input.GetKey(KeyCode.Alpha6) & MaxInventorySlots >= 6) {
                    ChangeTo = 5;
                } else if (Input.GetKey(KeyCode.Alpha7) & MaxInventorySlots >= 7) {
                    ChangeTo = 6;
                } else if (Input.GetKey(KeyCode.Alpha8) & MaxInventorySlots >= 8) {
                    ChangeTo = 7;
                } else if (Input.GetKey(KeyCode.Alpha9) & MaxInventorySlots >= 9) {
                    ChangeTo = 8;
                } else if (Input.GetKey(KeyCode.Alpha0) & MaxInventorySlots >= 10) {
                    ChangeTo = 9;
                }

                if (Input.mouseScrollDelta.y > 0f && CurrentItemHeld + 1 < MaxInventorySlots) {
                    ChangeTo = CurrentItemHeld + 1;
                    CantSwitchItem = 0.05f;
                } else if (Input.mouseScrollDelta.y < 0f && CurrentItemHeld > 0) {
                    ChangeTo = CurrentItemHeld - 1;
                    CantSwitchItem = 0.05f;
                }

                if(ChangeTo != -1){
                    CurrentItemHeld = ChangeTo;
                    DropOrThrow = 0f;
                    SwitchItemSound = ChangeTo.ToString();
                    switch(Inventory[ChangeTo].GetInt(JType.ID)){
                        case 34: case 35: case 38: case 40: case 42: case 56: case 59: case 62: case 64: case 65: case 61: case 60: case 113: case 137: case 996: case 69: case 157: case 159: case 160:
                            CantUseItem = 1f;
                            break;
                        case 189:
                            CantUseItem = 0.01f;
                            break;
                        default:
                            CantUseItem = 0.5f;
                            break;
                    }
                    BulletsLoaded = 0;
                    UseDelay = new[]{0f, 0f};
                }

            }

            switch(Inventory[int.Parse(SwitchItemSound, CultureInfo.InvariantCulture)].GetInt(JType.ID)){
                case 38: case 42: case 59: case 60: case 137: case 34: case 65: case 113: case 157: case 159: case 160:
                    if(Inventory[int.Parse(SwitchItemSound)].GetInt(JType.Item_Attachment) == 101) 
                        SwitchItemSound = "SwitchItem";
                    else 
                        SwitchItemSound = "SwitchItem-AR";
                    break;
                case 29: case 31: case 32: case 58: case 135:
                    if(Inventory[int.Parse(SwitchItemSound)].GetInt(JType.Item_Attachment) == 101) 
                        SwitchItemSound = "SwitchItem";
                    else 
                        SwitchItemSound = "SwitchItem-Pistol";
                    break;
                case 189:
                    SwitchItemSound = "SwitchItem-Pistol";
                    break;
                default:
                    SwitchItemSound = "SwitchItem";
                    break;
            }
            // SwitchItemSlots

            // Temp item show
            if(CantSwitchItem > 0f){
                TempItemShown[1] = CantSwitchItem;
            } else if (TempItemShown[1] > 0f){
                TempItemShown[1] -= 0.02f;
            } else {
                TempItemShown[1] = 0f;
                TempItemShown[0] = Inventory[CurrentItemHeld].GetInt(JType.ID);
            }
            // Temp item show

            if(UseDelay[0] < UseDelay[1])
                UseDelay[0] += 0.02f;

            // Drop/Pickup/Throw Item
            bool CanAttach = false;
            if (InteractedGameobject != null && InteractedGameobject.tag == "Item") {
                if (InteractedGameobject.GetComponent<ItemScript>() != null) {
                    if (InteractedGameobject.GetComponent<ItemScript>().CanHaveAttachments == true && (Inventory[CurrentItemHeld].GetInt(JType.ID) == 14 && Inventory[CurrentItemHeld].GetFloat(JType.VariableA) == 100) || (Inventory[CurrentItemHeld].GetInt(JType.ID) >= 100 && Inventory[CurrentItemHeld].GetInt(JType.ID) <= 105)) {
                        CanAttach = true;
                    }
                }
            }

            if (InteractedGameobject != null && InteractedGameobject.GetComponent<Interactions>().Options[InteractedGameobject.GetComponent<Interactions>().ThisOption] == "PickUp" && GS.GetComponent<GameScript>().ReceiveButtonPress("Interaction", "Hold") > 0f && CantUseItem <= 0f && CantInteract <= 0f) {
                CantUseItem = Mathf.Clamp(CantUseItem, 0.5f, Mathf.Infinity);
                CantSwitchItem = CantUseItem;
                CantInteract = 0.5f;
                JClass newItemVars = InteractedGameobject.GetComponent<ItemScript>().Variables;
                bool MustSwitch = false;
                if(Inventory[CurrentItemHeld].GetInt(JType.ID) == 0){
                    ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("PickUpA", Inventory[CurrentItemHeld].GetInt(JType.ID), AnimationAddition), 0, 0f);
                } else {
                    MustSwitch = true;
                    ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("PickUpB",Inventory[CurrentItemHeld].GetInt(JType.ID), AnimationAddition), 0, 0f);
                    for(int cfq = 0; cfq < MaxInventorySlots; cfq++) {
                        if(Inventory[cfq].GetInt(JType.ID) == 0 || newItemVars.Exists(JType.Item_Cacheable) || (newItemVars.Exists(JType.Item_StackQuantity) && Inventory[cfq].GetInt(JType.ID) == newItemVars.GetInt(JType.ID))){
                            MustSwitch = false;
                            break;
                        }
                    }
                }

                if(InteractedGameobject.TryGetComponent<ItemScript>(out ItemScript item) && item.DroppedBy == null) 
                    RS.SetScore(item.PickupReward, "/+1");

                if(InteractedGameobject.GetComponent<ItemScript>().InWater && InteractedGameobject.GetComponent<ItemScript>().State == 1) 
                    GS.PS.AchProg("Ach_UnderwaterTreasure", -1);

                Destroy(InteractedGameobject.gameObject);
                PlaySoundBank("PickupItem", 1, Random.Range(0.75f, 1f), 0f, "Only");

                if(MustSwitch){
                    if(Inventory[CurrentItemHeld].Exists(JType.Item_StackQuantity)) 
                        InvGet(CurrentItemHeld, 2, Inventory[CurrentItemHeld].GetInt(JType.Item_StackQuantity) );
                    else 
                        InvGet(CurrentItemHeld, 2);
                    InvGet(newItemVars, 0);
                    GS.Mess(GS.SetString("Inventory is full; switching items", "Inwentarz jest pełen; zamieniono przedmioty"), "MidError");
                } else {
                    InvGet(newItemVars, 0);
                }

            } else if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CanAttach == true && CantUseItem <= 0f) {
                bool Compatible = false;
                foreach (Transform CheckC in InteractedGameobject.GetComponent<ItemScript>().SelectedMesh.transform.GetChild(0)) {
                    if (CheckC.name == Inventory[CurrentItemHeld].GetInt(JType.ID).ToString()) {
                        Compatible = true;
                    }
                }
                if (Compatible == true) {
                    int prevAt = InteractedGameobject.GetComponent<ItemScript>().Variables.GetInt(JType.ID);
                    JClass newItem = null;
                    if (prevAt != 0) {
                        newItem = new (GS.ItemCache[prevAt].startVariables);
                    }
                    InteractedGameobject.GetComponent<ItemScript>().Variables.SetInt(JType.Item_Attachment, Inventory[CurrentItemHeld].GetInt(JType.ID)) ;//= GS.SetSemiClass(InteractedGameobject.GetComponent<ItemScript>().Variables, "at", GS.GetSemiClass(Inventory[CurrentItemHeld].GetInt(JType.ID)); //InteractedGameobject.GetComponent<ItemScript>().Variables.z = GS.GetSemiClass(Inventory[CurrentItemHeld].GetInt(JType.ID);
                    InteractedGameobject.GetComponent<ItemScript>().setAtt();
                    GS.Mess(GS.SetString(GS.ItemCache[Inventory[CurrentItemHeld].GetInt(JType.ID)].getName() + " attached to weapon", "Dodano " + GS.ItemCache[Inventory[CurrentItemHeld].GetInt(JType.ID)].getName() + " do broni"));
                    InvGet(CurrentItemHeld, 1);
                    if(prevAt != 0)
                        InvGet(prevAt, 0);
                } else {
                    CantUseItem = 0.5f;
                    CantSwitchItem = CantUseItem;
                    GS.Mess(GS.SetString("That attachment is not compatible with this!", "Ten dodatek nie jest kompatybilny!"), "Error");
                }
            }

            if (GS.ReceiveButtonPress("DropItem", "Hold") > 0f && DropOrThrow < 0.5f && CantUseItem <= 0f && Inventory[CurrentItemHeld].GetInt(JType.ID) != 0) {
                DropButtonHeld = true;
                DropOrThrow = Mathf.Clamp(DropOrThrow += 0.02f, 0f, 3f);
                //CantSwitchItem = Mathf.Clamp(CantSwitchItem, 0.1f, Mathf.Infinity);
            } else {
                DropButtonHeld = false;
            }

            if (DropOrThrow > 0f && Inventory[CurrentItemHeld].GetInt(JType.ID) != 0 && DropButtonHeld == false) {
                if (DropOrThrow < 0.5f) {
                    // Drop
                    InvGet(CurrentItemHeld, -1);
                    CantSwitchItem = 0f;
                } else {
                    // Throw
                    InvGet(CurrentItemHeld, -2);
                    CantUseItem = Mathf.Clamp(CantUseItem, 0.5f, Mathf.Infinity);
                    CantSwitchItem = CantUseItem;
                }
                DropOrThrow = 0f;
            }
            // Drop/Pickup/Throw Item

            // Set Item Models
            bool HasEquipped = false;
            if(Inventory[CurrentItemHeld].GetInt(JType.ID) == TempItemShown[0]) HasEquipped = true;
            foreach (Transform GetItem in ItemsShown.transform.GetChild(0)) {
                if (GetItem.gameObject.name == ((int)TempItemShown[0]).ToString()) {
                    GetItem.gameObject.SetActive(true);
                    if(HasEquipped)
                    foreach (Transform GetChild in GetItem.transform) {
                        if (GetChild.name == "SlimEnd") {
                            SlimEnd = GetChild.gameObject;
                        } else if (GetChild.name == "AimPart") {
                            Vector3 SetAP = GetChild.transform.localPosition;
                            SetAP.z = -ItemsShown.transform.GetChild(0).localPosition.z;
                            AimPart = (ItemsShown.transform.GetChild(0).localPosition / -4f) + (SetAP / -4f);
                        } else if (GetChild.name == "BulletChamber") {
                            BulletChamber = GetChild.gameObject;
                        } else if (GetChild.name == "Scanner") {
                            Scanner = GetChild.gameObject;
                        } else if (GetChild.name == "Attachment") {
                            foreach (Transform GetAttachment in GetChild.transform) {
                                if (GetAttachment.name == Inventory[CurrentItemHeld].GetInt(JType.Item_Attachment).ToString()) {
                                    GetAttachment.gameObject.SetActive(true);
                                    if(GetAttachment.name == "101"){
                                        AnimationAddition = "Grip";
                                    } else if (GetAttachment.name == "103") {
                                        Vector3 SetAP = GetAttachment.transform.parent.localPosition + (GetAttachment.transform.localPosition + new Vector3(0f, 1f, 8f));
                                        SetAP.z = -ItemsShown.transform.GetChild(0).localPosition.z;
                                        AimPart = (ItemsShown.transform.GetChild(0).localPosition / -4f) + (SetAP / -4f);
                                    } else if (GetAttachment.name == "104") {
                                        Vector3 SetAP = GetAttachment.transform.parent.localPosition + (GetAttachment.transform.localPosition + new Vector3(0f, 0.02f, 8f));
                                        SetAP.z = -ItemsShown.transform.GetChild(0).localPosition.z;
                                        AimPart = (ItemsShown.transform.GetChild(0).localPosition / -4f) + (SetAP / -4f);
                                        HoloSight = GetAttachment.position;
                                    }
                                } else {
                                    GetAttachment.gameObject.SetActive(false);
                                }
                            }
                        } else if (GetChild.name == "Glowstick") {
                            GetChild.GetComponent<MeshRenderer>().materials[1].color = Color.HSVToRGB(Inventory[CurrentItemHeld].GetFloat(JType.Item_Color) / 10f, 1f, 1f);
                            GetChild.GetComponent<Light>().color = Color.HSVToRGB(Inventory[CurrentItemHeld].GetFloat(JType.Item_Color) / 10f, 1f, 1f);
                        } else if (GetChild.name == "Berries") {
                            GetChild.GetComponent<MeshRenderer>().materials[0].color = PlantScript.GetBerryColor(Inventory[CurrentItemHeld].GetFloat(JType.VariableA));
                        } else if (GetChild.name == "Flare") {
                            GetChild.GetComponent<MeshRenderer>().materials[0].color = Color.HSVToRGB(Inventory[CurrentItemHeld].GetFloat(JType.Item_Color) / 10f, 1f, 1f);
                            if (GetChild.GetComponent<Light>() != null) {
                                GetChild.GetComponent<Light>().color = Color.HSVToRGB(Inventory[CurrentItemHeld].GetFloat(JType.Item_Color) / 10f, 1f, 1f);
                                ParticleSystem.MainModule SetCol = GetChild.transform.GetChild(0).GetChild(0).GetComponent<ParticleSystem>().main;
                                SetCol.startColor = Color.HSVToRGB(Inventory[CurrentItemHeld].GetFloat(JType.Item_Color) / 10f, 1f, 1f);
                            }
                        } else if (GetChild.name == "Boomwhacker") {
                            int color = Inventory[CurrentItemHeld].GetInt(JType.Item_Color);

                            GetChild.GetComponent<MeshRenderer>().materials[0].color = ItemScript.GetBoomwhackerColor(color);
                            GetChild.localScale = new Vector3 (1f, Mathf.Lerp(.5f, 1.5f, color / 6f), 1f);
                        } else if (GetChild.name == "CrankFlashlight"){
                            float crankIntensity = 0f;

                            if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) > 80f) {
                                crankIntensity = Mathf.Lerp(0.5f, 2f, (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) - 80f) / 20f);
                            } else {
                                crankIntensity = Mathf.Lerp(0f, 0.5f, Inventory[CurrentItemHeld].GetFloat(JType.VariableA) / 80f);
                            }

                            GetChild.transform.GetChild(0).GetComponent<Light>().intensity = crankIntensity;
                            ParticleSystem.MainModule crankMain = GetChild.transform.GetChild(0).GetComponent<ParticleSystem>().main;
                            crankMain.startColor = new Color(1f, 1f, 1f, Mathf.Min(crankIntensity, .5f));
                        } else if (GetChild.GetComponent<MeshRenderer>() != null) {
                            foreach (Material mat in GetChild.GetComponent<MeshRenderer>().materials) {
                                if (mat.name == "LASER (Instance)") {
                                    mat.color = LaserColor;
                                } else if (mat.name == "SeaScooter3 (Instance)") {
                                    float power = Inventory[CurrentItemHeld].GetFloat(JType.VariableA);
                                    mat.color = IsSwimming 
                                        ? (power > 50f 
                                            ? Color.Lerp(Color.yellow, Color.green, (power - 50f) / 50f)
                                            : Color.Lerp(Color.red, Color.yellow, power / 50f))
                                        : Color.black;
                                }
                            }
                        } else if (GetChild.name == "S_Minigun") {
                            if (Inventory[CurrentItemHeld].GetInt(JType.ID) == 64) {
                                GetChild.GetComponent<AudioSource>().pitch = 1f - (ZoomValues[1] - ZoomValues[0]) / (ZoomValues[2] - ZoomValues[0]);
                            } else {
                                GetChild.GetComponent<AudioSource>().pitch = 0f;
                            }
                        } else if (GetChild.name == "Minigun") {
                            GetChild.GetChild(0).Rotate(new Vector3((1f - (ZoomValues[1] - ZoomValues[0]) / (ZoomValues[2] - ZoomValues[0])) * 10f, 0f, 0f));
                        } else if (GetChild.name == "Laser") {
                            ParticleSystem.MainModule SetCol = GetChild.GetComponent<ParticleSystem>().main;
                            SetCol.startColor = new Color(LaserColor.r, LaserColor.g, LaserColor.b, 0.1f);
                        } else if (GetChild.name == "FishingRod"){
                            SlimEnd = GetChild.GetChild(0).gameObject;
                        } else if (GetChild.name == "BaitPos" && IsFishing == false) {
                            FishingRodBait.GetComponent<Rigidbody>().velocity = Vector3.zero;
                            FishingRodBait.transform.position = Vector3.Lerp(FishingRodBait.transform.position, GetChild.position, 0.5f);
                        } else if (GetChild.name == "SmokingWarning") {
                            GetChild.GetChild(0).GetComponent<Text>().text = SmokeWarning switch {
                                1 => GS.SetString("Seriously, don't smoke in real life", "Poważnie, nie palcie w prawdziwym życiu"),
                                2 => GS.SetString("Smoking is gay", "Palenie jest dla ciot"),
                                3 => GS.SetString("Smoking makes you fat and ugly", "Palenie robi z ciebie grubasa i brzydala"),
                                4 => GS.SetString("Smoking kills, but it doesn't matter, since you're about to die anyway", "Palenie zabija, ale to jest ważne, bo i tak zaraz zginiesz"),
                                5 => GS.SetString("This product contains nicotine... duh", "Ten produkt zawiera nikotynę... kto by się spodziewał"),
                                _ => GS.SetString("Smoking kills", "Palenie zabija")
                            };
                        } else if (GetChild.name == "ScooterLight") {
                            if (GetChild.gameObject.activeInHierarchy != IsSwimming)
                                GetChild.gameObject.SetActive(IsSwimming);
                        } else if (GetChild.childCount > 0){
                            foreach(Transform SetChild in GetChild){
                                if (SetChild.GetComponent<MeshRenderer>() != null) {
                                    foreach (Material GetLaser in SetChild.GetComponent<MeshRenderer>().materials) {
                                        if (GetLaser.name == "LASER (Instance)") {
                                            GetLaser.color = LaserColor;
                                        }
                                    }
                                }
                            }
                        }
                    }
                } else {
                    GetItem.gameObject.SetActive(false);
                }
            }
            // Set Item Models

            // Play Switch animations
            if(Inventory[CurrentItemHeld].GetInt(JType.ID) == 101)
                AnimationAddition = "Grip";

            if (TempItemShown[1] <= 0f && (Inventory[CurrentItemHeld].GetInt(JType.ID) != previousItem[0] || CurrentItemHeld != previousItem[1] || ItemsShown.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("PlaySwitchItem"))) {
                if(Inventory[CurrentItemHeld].GetInt(JType.ID) != 0)
                    PlaySoundBank(SwitchItemSound, 1, Random.Range(0.75f, 1f), 0f, "Only");
                else 
                    PlaySoundBank("", 1, Random.Range(0.75f, 1f), 0f, "Only");

                ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("SwitchItem", Inventory[CurrentItemHeld].GetInt(JType.ID), AnimationAddition), 0, 0f);
                TempItemShown = new float[]{ Inventory[CurrentItemHeld].GetInt(JType.ID), 0f };
                CantUseItem = 0.5f;
                previousItem[0] = Inventory[CurrentItemHeld].GetInt(JType.ID);
                previousItem[1] = CurrentItemHeld;
                if (Inventory[CurrentItemHeld].GetInt(JType.ID) == 167)
                    SmokeWarning = (SmokeWarning + 1) % 6;
            } else if (ItemsShown.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("PlayPullUp")) {
                ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Pullup", Inventory[CurrentItemHeld].GetInt(JType.ID), AnimationAddition), 0, 0f);
                TempItemShown = new float[]{ Inventory[CurrentItemHeld].GetInt(JType.ID), 0f };
                previousItem[0] = Inventory[CurrentItemHeld].GetInt(JType.ID);
                previousItem[1] = CurrentItemHeld;
            }
            // Play switch animations

            // Specifics for items
            if(State != 0)
            for (int CheckInventory = 0; CheckInventory <= 9; CheckInventory++) {
                if (CheckInventory >= MaxInventorySlots && Inventory[CheckInventory].GetInt(JType.ID) > 0)
                    InvGet(CheckInventory, 2);

                if (Inventory[CheckInventory].GetInt(JType.ID) == 13 && CurrentItemHeld != CheckInventory) {
                    GameObject DropItem = Instantiate(ItemPrefab) as GameObject;
                    DropItem.transform.position = this.transform.position;
                    DropItem.GetComponent<ItemScript>().Variables.CopyFrom( Inventory[CheckInventory] );
                    InvGet(CheckInventory, 1);
                    GS.Mess(GS.SetString("Flare must be held in hand!", "Flara musi być trzymana w ręce!"), "Error");
                } else if (Inventory[CheckInventory].GetInt(JType.ID) == 997 && Inventory[CheckInventory].GetFloat(JType.VariableA) < 100f) {
                    Inventory[CheckInventory].SetFloat(JType.VariableA, .005f, Maths.Add);
                } else if ((Inventory[CheckInventory].GetInt(JType.ID) == 66 || Inventory[CheckInventory].GetInt(JType.ID) == 11 || Inventory[CheckInventory].GetInt(JType.ID) == 131) && Inventory[CheckInventory].GetFloat(JType.VariableA) > 0f) {
                    Inventory[CheckInventory].SetFloat(JType.VariableA, .4f, Maths.Add);
                    if (Inventory[CheckInventory].GetFloat(JType.VariableA) > 100f) {
                        GameObject Boom = Instantiate(SpecialPrefab) as GameObject;
                        Boom.transform.position = this.transform.position;
                        if (Inventory[CurrentItemHeld].GetInt(JType.ID) == 131) {
                            Boom.GetComponent<SpecialScript>().TypeOfSpecial = "Flashbang";
                            Boom.GetComponent<SpecialScript>().ExplosionRange = 20f;
                        } else {
                            Boom.GetComponent<SpecialScript>().TypeOfSpecial = "Explosion";
                            Boom.GetComponent<SpecialScript>().ExplosionRange = 6f;
                        }
                        InvGet(CheckInventory, 1);
                        if (Inventory[CheckInventory].GetInt(JType.ID) == 110) {
                            Boom.GetComponent<SpecialScript>().ExplosionRange = 4f;
                            for (int shootFrag = Random.Range(10, 15); shootFrag > 0; shootFrag--) {
                                RS.Attack(new string[]{"MosinNagant"}, this.transform.position + Vector3.up * 0.25f, new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)));
                            }
                        }
                    }
                }
            }

            if (Inventory[CurrentItemHeld].GetInt(JType.ID) != 96 || GS.ReceiveButtonPress("Action", "Hold") <= 0f) {
                InBox = false;
            }
            // Specifics for held items
            currBuild = "";
            int currID = Inventory[CurrentItemHeld].GetInt(JType.ID);
            switch(currID) {
                case 1: case 3: case 4: case 5: case 6: case 7: case 8: case 9: case 10: case 17: case 18: case 19: case 20: case 21: case 22: case 23: case 24: case 25: case 26: case 70: case 71: case 72: case 73: case 74: case 75: case 76: case 77: case 78: case 79: case 80: case 81: case 82: case 83: case 84: case 106: case 116: case 117: case 118: case 119: case 120: case 121: case 122: case 123: case 161: case 163: case 164: case 165: case 166: case 167: case 169: case 170: case 181: case 182: case 184: case 187: case 194: case 195: case 196: case 197:
                    // Check if using
                    int use = 0;

                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f)
                        use = 0;
                    else if (GS.ReceiveButtonPress("AltAction", "Hold") > 0f)
                        use = 1;
                    else
                        break;
                    
                    // Get Food info
                    int DrinkOrWhat = 0; // 0 Eat   1 Drink   2 Other
                    float HungerToAddSub = 0f;
                    float MaxFoodPointsToAddSub = 0f;
                    float HealthToAddSub = 0f;
                    string HealthDamage = "";
                    float HydrationToAdd = 0f;
                    float TirednessToAdd = 0f;
                    float InfectionToAdd = 0f;
                    float RadioactivityToAdd = 0f;
                    float DrunkToAdd = 0f;
                    float StaminaToAdd = 0f;
                    float ColdnessToAdd = 0f;
                    bool NicotineToAdd = false;
                    Color32 FoodColor = new Color32(0, 0, 0, 0);
                    Color32 FlashColor = new Color32(0, 0, 0, 0);
                    string FoodName = "";
                    string ConsumeAnimation = "Eat";
                    bool CanUse = true;
                    bool Multiuse = false;
                    JClass LeftOver = null;
                    float LeftOverChance = 0f;
                    switch(currID) {
                        case 1:
                            FoodName = GS.SetString("Apple", "Jabłko");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 30f;
                            FoodColor = new Color32(200, 0, 0, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 3:
                            FoodName = GS.SetString("Bread", "Chleb");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 120f;
                            FoodColor = new Color32(234, 203, 174, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 4:
                            FoodName = GS.SetString("Soup", "Zupę");
                            ConsumeAnimation = "Drink";
                            DrinkOrWhat = 0;
                            HungerToAddSub = 240f;
                            FoodColor = new Color32(255, 155, 0, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            LeftOver = new JClass (new JEntry [] {
                                new JInt(JType.ID, 174),
                                new JFloat(JType.VariableA, 0f),
                                new JInt(JType.Item_StackQuantity, 1)
                            });
                            LeftOverChance = .5f;
                            break;
                        case 5:
                            FoodName = GS.SetString("Mackerel", "Makrelę");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 60f;
                            FoodColor = new Color32(200, 225, 255, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            LeftOver = new JClass (new JEntry [] {
                                new JInt(JType.ID, 174),
                                new JFloat(JType.VariableA, 0f),
                                new JInt(JType.Item_StackQuantity, 1)
                            });
                            LeftOverChance = .1f;
                            break;
                        case 6:
                            FoodName = GS.SetString("Chocolate", "Czekoladę");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 60f;
                            FoodColor = new Color32(155, 92, 85, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 7:
                            FoodName = GS.SetString("Sausage", "Kiełbasę");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 180f;
                            FoodColor = new Color32(140, 46, 66, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 8:
                            FoodName = GS.SetString("Jam", "Dżem");
                            ConsumeAnimation = "Drink";
                            DrinkOrWhat = 0;
                            HungerToAddSub = 120f;
                            FoodColor = new Color32(158, 0, 17, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 9:
                            FoodName = GS.SetString("Chips", "Czipsy");
                            ConsumeAnimation = "Chips";
                            DrinkOrWhat = 0;
                            HungerToAddSub = 120f;
                            FoodColor = new Color32(232, 214, 65, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 10:
                            FoodName = GS.SetString("Cheese", "Ser");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 120f;
                            FoodColor = new Color32(242, 222, 130, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 17:
                            FoodName = GS.SetString("Water", "Wodę");
                            ConsumeAnimation = "Drink";
                            DrinkOrWhat = 1;
                            HydrationToAdd = 60f;
                            FoodColor = new Color32(0, 155, 255, 255);
                            FlashColor = new Color32(128, 255, 255, 155);
                            LeftOver = new JClass (new JEntry [] {
                                new JInt(JType.ID, 173),
                                new JFloat(JType.VariableA, 0f),
                                new JInt(JType.Item_StackQuantity, 1)
                            });
                            LeftOverChance = .25f;
                            break;
                        case 18:
                            FoodName = GS.SetString("Energy Drink", "Energetyka");
                            ConsumeAnimation = "Drink";
                            DrinkOrWhat = 1;
                            HydrationToAdd = 30f;
                            TirednessToAdd = -25f;
                            FoodColor = new Color32(200, 255, 0, 255);
                            FlashColor = new Color32(128, 255, 255, 155);
                            LeftOver = new JClass (new JEntry [] {
                                new JInt(JType.ID, 174),
                                new JFloat(JType.VariableA, 0f),
                                new JInt(JType.Item_StackQuantity, 1)
                            });
                            LeftOverChance = .5f;
                            break;
                        case 19:
                            FoodName = GS.SetString("Candy Bar", "Batonik");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 60f;
                            FoodColor = new Color32(255, 75, 0, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 20:
                            FoodName = GS.SetString("Beans", "Fasolki");
                            ConsumeAnimation = "Chips";
                            DrinkOrWhat = 0;
                            HungerToAddSub = 240f;
                            FoodColor = new Color32(255, 155, 0, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            LeftOver = new JClass (new JEntry [] {
                                new JInt(JType.ID, 174),
                                new JFloat(JType.VariableA, 0f),
                                new JInt(JType.Item_StackQuantity, 1)
                            });
                            LeftOverChance = .5f;
                            break;
                        case 21:
                            FoodName = GS.SetString("MRE", "MRE");
                            ConsumeAnimation = "Chips";
                            DrinkOrWhat = 0;
                            HungerToAddSub = Mathf.Max(Food[1] - Food[0], 50f);
                            FoodColor = new Color32(200, 225, 255, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 22:
                            FoodName = GS.SetString("Bandage", "Bandażu");
                            ConsumeAnimation = "Bandage";
                            DrinkOrWhat = 2;
                            HealthToAddSub = 25;
                            FoodColor = new Color32(200, 225, 255, 0);
                            FlashColor = new Color32(0, 255, 0, 155);
                            break;
                        case 23:
                            FoodName = GS.SetString("Antibiotics", "Antybiotyki");
                            ConsumeAnimation = "Chips";
                            DrinkOrWhat = 1;
                            InfectionToAdd = -25f;
                            RadioactivityToAdd = -25f;
                            FoodColor = new Color32(117, 158, 130, 255);
                            FlashColor = new Color32(0, 255, 0, 155);
                            LeftOver = new JClass (new JEntry [] {
                                new JInt(JType.ID, 173),
                                new JFloat(JType.VariableA, 0f),
                                new JInt(JType.Item_StackQuantity, 1)
                            });
                            LeftOverChance = .1f;
                            if (Infection <= 0f && Radioactivity <= 0f)
                                CanUse = false;
                            break;
                        case 24:
                            FoodName = GS.SetString("Vaccine", "Szczepionkę");
                            DrinkOrWhat = 2;
                            InfectionToAdd = -Infection;
                            FoodColor = new Color32(117, 158, 130, 0);
                            FlashColor = new Color32(0, 255, 0, 155);
                            if (Infection <= 0f)
                                CanUse = false;
                            break;
                        case 25:
                            FoodName = GS.SetString("Lugol's Solution", "Płyn Lugola");
                            ConsumeAnimation = "Drink";
                            DrinkOrWhat = 1;
                            RadioactivityToAdd = -Radioactivity - 60f;
                            FoodColor = new Color32(181, 97, 124, 255);
                            FlashColor = new Color32(0, 255, 0, 155);
                            if (Radioactivity <= 0f)
                                CanUse = false;
                            LeftOver = new JClass (new JEntry [] {
                                new JInt(JType.ID, 173),
                                new JFloat(JType.VariableA, 0f),
                                new JInt(JType.Item_StackQuantity, 1)
                            });
                            LeftOverChance = .1f;
                            break;
                        case 26:
                            FoodName = GS.SetString("First Aid Kit", "Apteczka Pierwszej Pomocy");
                            ConsumeAnimation = "Bandage";
                            DrinkOrWhat = 2;
                            HealthToAddSub = 50f;
                            Bleeding = 0f;
                            FoodColor = new Color32(181, 97, 124, 0);
                            FlashColor = new Color32(0, 255, 0, 155);
                            break;
                        case 70:
                            FoodName = GS.SetString("Baguette", "Bagietę");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 120f;
                            FoodColor = new Color32(204, 148, 109, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 71:
                            FoodName = GS.SetString("Pickles", "Ogórki Kiszone");
                            ConsumeAnimation = "Chips";
                            DrinkOrWhat = 0;
                            HungerToAddSub = 60f;
                            FoodColor = new Color32(102, 127, 58, 255);
                            FlashColor = new Color32(128, 255, 255, 155);
                            break;
                        case 72:
                            FoodName = GS.SetString("Meat", "Mięso");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 180f;
                            FoodColor = new Color32(166, 116, 81, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 73:
                            FoodName = GS.SetString("Pretzel", "Precla");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 60f;
                            FoodColor = new Color32(204, 148, 109, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 74:
                            FoodName = GS.SetString("Cheeseburger", "Cheeseburgera");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 120f;
                            FoodColor = new Color32(255, 155, 0, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 75:
                            FoodName = GS.SetString("Waffle", "Gofra");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 60f;
                            FoodColor = new Color32(226, 193, 127, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 76:
                            FoodName = GS.SetString("Donut", "Donuta");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 60f;
                            FoodColor = new Color32(249, 147, 228, 255);
                            FlashColor = new Color32(128, 255, 255, 155);
                            break;
                        case 77:
                            FoodName = GS.SetString("Pâté", "Pasztet");
                            ConsumeAnimation = "Chips";
                            DrinkOrWhat = 0;
                            HungerToAddSub = 60f;
                            FoodColor = new Color32(234, 203, 174, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            LeftOver = new JClass (new JEntry [] {
                                new JInt(JType.ID, 174),
                                new JFloat(JType.VariableA, 0f),
                                new JInt(JType.Item_StackQuantity, 1)
                            });
                            LeftOverChance = .05f;
                            break;
                        case 78:
                            FoodName = GS.SetString("Crackers", "Krakersy");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 60f;
                            FoodColor = new Color32(226, 192, 133, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 79:
                            FoodName = GS.SetString("Cola", "Colę");
                            ConsumeAnimation = "Drink";
                            DrinkOrWhat = 1;
                            HydrationToAdd = 30f;
                            TirednessToAdd = -10f;
                            FoodColor = new Color32(0, 0, 0, 255);
                            FlashColor = new Color32(128, 255, 255, 155);
                            LeftOver = new JClass (new JEntry [] {
                                new JInt(JType.ID, 174),
                                new JFloat(JType.VariableA, 0f),
                                new JInt(JType.Item_StackQuantity, 1)
                            });
                            LeftOverChance = .5f;
                            break;
                        case 80:
                            FoodName = GS.SetString("Beer", "Piwo");
                            ConsumeAnimation = "Drink";
                            DrinkOrWhat = 1;
                            DrunkToAdd = 25f;
                            FoodColor = new Color32(255, 75, 0, 255);
                            FlashColor = new Color32(128, 255, 255, 155);
                            break;
                        case 81:
                            FoodName = GS.SetString("Vodka", "Wódkę");
                            ConsumeAnimation = "Drink";
                            DrinkOrWhat = 1;
                            DrunkToAdd = 45f;
                            FoodColor = new Color32(255, 75, 0, 255);
                            FlashColor = new Color32(128, 255, 255, 155);
                            break;
                        case 82:
                            FoodName = GS.SetString("Potato", "Ziemniaka");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 30f;
                            FoodColor = new Color32(234, 203, 174, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 83:
                            FoodName = GS.SetString("Milk", "Mleko");
                            ConsumeAnimation = "Drink";
                            DrinkOrWhat = 1;
                            HydrationToAdd = 60f;
                            FoodColor = new Color32(255, 255, 255, 255);
                            FlashColor = new Color32(128, 255, 255, 155);
                            break;
                        case 84:
                            FoodName = GS.SetString("Biscuits", "Herbatniki");
                            ConsumeAnimation = "Chips";
                            DrinkOrWhat = 0;
                            HungerToAddSub = 60f;
                            FoodColor = new Color32(226, 211, 139, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 106:
                            FoodName = GS.SetString("Med Kit", "Apteczka");
                            ConsumeAnimation = "Bandage";
                            DrinkOrWhat = 2;
                            HealthToAddSub = 75f;
                            Bleeding = 0f;
                            Infection = Mathf.Clamp(Random.Range(0f, 50f), 0f, Infection);
                            Radioactivity = Mathf.Clamp(Random.Range(0f, 50f), 0f, Radioactivity);
                            FoodColor = new Color32(181, 97, 124, 0);
                            FlashColor = new Color32(0, 255, 0, 155);
                            break;
                        case 116:
                            FoodName = GS.SetString("Herring", "Śledzia");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 30f;
                            FoodColor = new Color32(180, 190, 200, 0);
                            FlashColor = new Color32(0, 255, 0, 155);
                            break;
                        case 117:
                            FoodName = GS.SetString("Salmon", "Łososia");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 120f;
                            FoodColor = new Color32(216, 224, 234, 0);
                            FlashColor = new Color32(0, 255, 0, 155);
                            break;
                        case 118:
                            FoodName = GS.SetString("Carp", "Karpia");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 300f;
                            FoodColor = new Color32(172, 188, 120, 0);
                            FlashColor = new Color32(0, 255, 0, 155);
                            break;
                        case 119:
                            FoodName = GS.SetString("Coconut", "Kokosa");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 240f;
                            HydrationToAdd = 30f;
                            FoodColor = new Color32(172, 188, 120, 0);
                            FlashColor = new Color32(0, 255, 0, 155);
                            break;
                        case 120:
                            FoodName = GS.SetString("Banana", "Banana");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 30f;
                            FoodColor = new Color32(255, 225, 100, 0);
                            FlashColor = new Color32(0, 255, 0, 155);
                            break;
                        case 121:
                            FoodName = GS.SetString("Sandwich", "Kanapkę");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 240f;
                            FoodColor = new Color32(255, 241, 202, 0);
                            FlashColor = new Color32(0, 255, 0, 155);
                            break;
                        case 122:
                            FoodName = GS.SetString("Coffee", "Kawa");
                            DrinkOrWhat = 1;
                            HydrationToAdd = 30f;
                            FoodColor = new Color32(255, 225, 100, 0);
                            FlashColor = new Color32(128, 255, 255, 155);
                            StaminaToAdd = Energy[1] - Energy[0];
                            break;
                        case 123:
                            FoodName = GS.SetString("Popsicle", "Loda na patyku");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 240f;
                            FoodColor = new Color32(255, 241, 202, 0);
                            FlashColor = new Color32(0, 255, 0, 155);
                            ColdnessToAdd = 25f;
                            break;
                        case 161:
                            FoodName = GS.SetString("Fish fillet", "Filet z ryby");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 100f;
                            FoodColor = new Color32(204, 100, 81, 0);
                            FlashColor = new Color32(0, 255, 0, 155);
                            break;
                        case 163:
                            FoodName = GS.SetString("Pizza slice", "Kawałek pizzy");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 120f;
                            FoodColor = new Color32(255, 198, 109, 0);
                            FlashColor = new Color32(0, 255, 0, 155);
                            break;
                        case 164:
                            FoodName = GS.SetString("Slice of cake", "Kawałek tortu");
                            ConsumeAnimation = "EatCake";
                            DrinkOrWhat = 0;
                            HungerToAddSub = 100f;
                            FoodColor = new Color32(232, 209, 142, 0);
                            FlashColor = new Color32(0, 255, 0, 155);
                            Multiuse = true;
                            break;
                        case 165:
                            FoodName = GS.SetString("Cheap wine", "Tanie wino");
                            ConsumeAnimation = "Drink";
                            DrinkOrWhat = 1;
                            DrunkToAdd = 30f;
                            FoodColor = new Color32(96, 24, 34, 255);
                            FlashColor = new Color32(128, 255, 255, 155);
                            LeftOver = new JClass (new JEntry [] {
                                new JInt(JType.ID, 173),
                                new JFloat(JType.VariableA, 0f),
                                new JInt(JType.Item_StackQuantity, 1)
                            });
                            LeftOverChance = .25f;
                            break;
                        case 166:
                            // TODO: add food poisoning
                            FoodName = GS.SetString("Raw meat", "Surowe mięso");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 45f;
                            HealthToAddSub = -15f;
                            HealthDamage = "FoodPoisoning";
                            FoodColor = new Color32(166, 116, 81, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 167:
                            FoodName = GS.SetString("Cigarette", "Papierosa");
                            ConsumeAnimation = "Smoke";
                            DrinkOrWhat = 3;
                            HealthToAddSub = Random.Range(0, 3) * -5f;
                            HealthDamage = "Smoking";
                            FoodColor = new Color32(255, 255, 0, 255);
                            FlashColor = new Color32(100, 100, 100, 155);
                            Multiuse = true;
                            if (Nicotined)
                                CanUse = false;
                            else
                                NicotineToAdd = true;
                            break;
                        case 169:
                            FoodName = GS.SetString("Watermelon slice", "Kawałek arbuza");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 100f;
                            HydrationToAdd = Mathf.Max(Random.Range(-2, 4), 0) * 10f;
                            FoodColor = new Color32(166, 116, 81, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 170:
                            FoodName = GS.SetString("Carrot", "Marchew");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 30f;
                            FoodColor = new Color32(200, 114, 56, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 181:
                            if (use == 0) {
                                FoodName = GS.SetString("Nettle", "Pokrzywę");
                                DrinkOrWhat = 0;
                                HungerToAddSub = 10f;
                                FoodColor = new Color32(63, 111, 74, 255);
                                FlashColor = new Color32(128, 255, 0, 155);
                            } else {
                                FoodName = GS.SetString("Nettle", "Pokrzywy");
                                ConsumeAnimation = "Bandage";
                                DrinkOrWhat = 2;
                                HealthToAddSub = 10f;
                                InfectionToAdd = -10f;
                                Bleeding = Mathf.Max(Bleeding - 10f, 0f);
                                FoodColor = new Color32(181, 97, 124, 0);
                                FlashColor = new Color32(0, 255, 0, 155);
                            }
                            break;
                        case 182:
                            FoodName = GS.SetString("Mint", "Miętę");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 5f;
                            StaminaToAdd = Energy[1] - Energy[0];
                            FoodColor = new Color32(96, 147, 132, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 184:
                            FoodName = GS.SetString("Boletus", "Borowika");
                            DrinkOrWhat = 0;
                            HungerToAddSub = 300f;
                            FoodColor = new Color32(200, 114, 56, 255);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 187:
                            FoodName = GS.SetString("Berries", "Jagody");
                            ConsumeAnimation = "Chips";
                            DrinkOrWhat = 0;

                            float safety = Inventory[CurrentItemHeld].GetFloat(JType.VariableA);

                            if (safety > .95f) {
                                // Olive - emerald
                                if (Random.value < .9f) {
                                    HealthToAddSub = -Health[1];
                                    HealthDamage = "LiverFailure";
                                } else {
                                    HungerToAddSub = 300;
                                    HydrationToAdd = 60;
                                }
                            } else if (safety > .75f) {
                                // Yellow - white
                                HungerToAddSub = 10f;

                                HealthToAddSub = Mathf.Lerp(-50f, -Health[1] - 1f, (safety - .75f) / .1f);
                                HealthDamage = "LiverFailure";
                            } else if (safety > .5f) {
                                // Red - yellow
                                HungerToAddSub = Mathf.Lerp(50f, 10f, safety - .5f / .25f);
                                if (Random.Range(.5f, .75f) < safety) {
                                    HealthToAddSub = Mathf.Lerp(-10f, -50f, (safety - .5f) / .25f);
                                    HealthDamage = "LiverFailure";
                                }
                            } else if (safety > .25f) {
                                // Blue - red
                                HungerToAddSub = Mathf.Lerp(50f, 25f, (safety - .25f) / .25f);
                            } else {
                                // Black - Blue
                                HungerToAddSub = Mathf.Lerp(100f, 50f, safety / .25f);
                                HydrationToAdd = Mathf.Lerp(30f, 0f, safety / .25f);
                            }

                            FoodColor = PlantScript.GetBerryColor(safety);
                            FlashColor = new Color32(128, 255, 0, 155);
                            break;
                        case 194:
                            FoodName = GS.SetString("Tea", "Herbatę");
                            DrinkOrWhat = 1;
                            HydrationToAdd = 30f;
                            TirednessToAdd = -25f;
                            ColdnessToAdd = -25f;
                            FoodColor = new Color32(164, 88, 72, 0);
                            FlashColor = new Color32(128, 255, 255, 155);
                            break;
                        case 195:
                            FoodName = GS.SetString("Sage tea", "Herbatę z szałwią");
                            DrinkOrWhat = 1;
                            HydrationToAdd = 30f;
                            InfectionToAdd = -30f;
                            RadioactivityToAdd = -30f;
                            FoodColor = new Color32(177, 178, 145, 0);
                            FlashColor = new Color32(128, 255, 255, 155);
                            break;
                        case 196:
                            FoodName = GS.SetString("Nettle tea", "Herbatę z pokrzywą");
                            DrinkOrWhat = 1;
                            HydrationToAdd = 30f;
                            HealthToAddSub = 30f;
                            HungerToAddSub = 30f;
                            FoodColor = new Color32(185, 171, 75, 0);
                            FlashColor = new Color32(128, 255, 255, 155);
                            break;
                        case 197:
                            FoodName = GS.SetString("Mint tea", "Herbatę z miętą");
                            DrinkOrWhat = 1;
                            HydrationToAdd = 30f;
                            MaxFoodPointsToAddSub = -Mathf.Floor(Food[1] / 2f);
                            StaminaToAdd = Energy[1] - Energy[0];
                            FoodColor = new Color32(217, 149, 101, 0);
                            FlashColor = new Color32(128, 255, 255, 155);
                            break;
                    }

                    // Get Food info
                    if (CantUseItem <= 0f && CanUse == true) {
                        CantUseItem = 1f;
                        CantSwitchItem = CantUseItem;

                        if(IsCasual){
                            HealthToAddSub += HungerToAddSub / 10f;
                            HungerToAddSub = 0f;
                        }

                        if (!Nicotined)
                            Food[0] += HungerToAddSub;
                        Hydration += HydrationToAdd;
                        Tiredness += TirednessToAdd;
                        Infection += InfectionToAdd;
                        Radioactivity += RadioactivityToAdd;
                        Drunkenness += DrunkToAdd;
                        Energy[0] += StaminaToAdd;
                        Coldness += ColdnessToAdd;
                        Food[1] = Math.Max(Food[1] + MaxFoodPointsToAddSub, 10);

                        if (NicotineToAdd) {
                            Nicotined = true;
                            Food[0] = 0;
                            Food[1] = 200;
                        }

                        if (HealthToAddSub >= 0)
                            Health[0] += HealthToAddSub * (Health[1] / 100f);
                        else
                            Hurt(HealthToAddSub * (Health[1] / -100f), HealthDamage, false, Vector3.zero);

                        if (currID == 83) {
                            int UnbrokeBone = Random.Range(0, 4);
                            if (UnbrokeBone == 0) {
                                BrokenBone = 0;
                            }
                        } else if (currID == 106) {
                            int UnbrokeBone = Random.Range(0, 2);
                            if (UnbrokeBone == 0) {
                                BrokenBone = 0;
                            }
                            Coldness -= Mathf.Clamp(Random.Range(0f, 50f), 0f, Coldness);
                            Hot -= Mathf.Clamp(Random.Range(0f, 50f), 0f, Hot);
                        }

                        string MessageAboutIt = "";
                        if (DrinkOrWhat == 0)
                            MessageAboutIt += GS.SetString(FoodName + " consumed:", "Spożyto " + FoodName + ":");
                        else if (DrinkOrWhat == 1)
                            MessageAboutIt += GS.SetString(FoodName + " drank:", "Wypito " + FoodName + ":");
                        else if (DrinkOrWhat == 2)
                            MessageAboutIt += GS.SetString(FoodName + " used:", "Użyto " + FoodName + ":");
                        else if (DrinkOrWhat == 3)
                            MessageAboutIt += GS.SetString(FoodName + " smoked:", "Zjarano " + FoodName + ":");

                        if (HungerToAddSub != 0)
                            MessageAboutIt += GS.SetString(" (Hunger " + (int)HungerToAddSub + ")", " (Głód " + (int)HungerToAddSub + ")");
                        if (HealthToAddSub != 0)
                            MessageAboutIt += GS.SetString(" (Health " + (int)HealthToAddSub + ")", " (Zdrowie " + (int)HealthToAddSub + ")");
                        if (HydrationToAdd != 0)
                            MessageAboutIt += GS.SetString(" (Hydration " + (int)HydrationToAdd + ")", " (Nawodnienie " + (int)Hydration + ")");
                        if (TirednessToAdd != 0)
                            MessageAboutIt += GS.SetString(" (Tiredness " + (int)TirednessToAdd + ")", " (Zmęczenie " + (int)Hydration + ")");
                        if (InfectionToAdd != 0)
                            MessageAboutIt += GS.SetString(" (Infection " + (int)InfectionToAdd + ")", " (Infekcja " + (int)InfectionToAdd + ")");
                        if (RadioactivityToAdd != 0)
                            MessageAboutIt += GS.SetString(" (Radioactivity " + (int)RadioactivityToAdd + ")", " (Radioaktywność " + (int)RadioactivityToAdd + ")");
                        if (DrunkToAdd != 0)
                            MessageAboutIt += GS.SetString(" (Drunkenness " + (int)DrunkToAdd + ")", " (Pijaństwo " + (int)DrunkToAdd + ")");
                        if (ColdnessToAdd != 0)
                            MessageAboutIt += GS.SetString(" (Coldness " + (int)ColdnessToAdd + ")", " (Zimno " + (int)ColdnessToAdd + ")");
                        if (StaminaToAdd != 0) 
                            MessageAboutIt += GS.SetString(" (Stamina " + (int)StaminaToAdd + ")", " (Wytrzymałość " + (int)StaminaToAdd + ")");
                        if (NicotineToAdd)
                            MessageAboutIt += GS.SetString(" (Hunger suppressed)", " (Głód stłumiony)");
                        if (MaxFoodPointsToAddSub != 0) 
                            MessageAboutIt += GS.SetString(" (Max hunger " + (int)StaminaToAdd + ")", " (Maks. głód " + (int)StaminaToAdd + ")");

                        MainCanvas.Flash(FlashColor, new float[]{0.5f, 0.5f});
                        GS.Mess(MessageAboutIt, "Good");

                        // Left overs from food
                        if (LeftOver != null && Random.Range(0f, 1f) < LeftOverChance) {
                            InvGet(LeftOver, 0);
                            MessageAboutIt = GS.SetString("Leftover: ", "Pozostałość: ");
                            MessageAboutIt += LeftOver.GetInt(JType.ID) switch {
                                173 => GS.SetString("an empty bottle", "pusta butelka"),
                                174 => GS.SetString("an empty can", "pusta puszka"),
                                _ => ""
                            };
                            GS.Mess(MessageAboutIt, "Good");
                        }

                        ItemsShown.GetComponent<Animator>().Play(PlayItemAnim(ConsumeAnimation, Inventory[CurrentItemHeld].GetInt(JType.ID), AnimationAddition));
                        if (DrinkOrWhat == 0 || DrinkOrWhat == 1) {
                            GameObject Crumbs = Instantiate(EffectPrefab) as GameObject;
                            Crumbs.transform.position = LookDir.position - LookDir.up * 0.25f;
                            Crumbs.transform.rotation = LookDir.rotation;
                            if (DrinkOrWhat == 0) {
                                Crumbs.GetComponent<EffectScript>().EffectName = "Eating";
                            } else if (DrinkOrWhat == 1) {
                                Crumbs.GetComponent<EffectScript>().EffectName = "Drinking";
                            }
                            Crumbs.GetComponent<EffectScript>().EffectColor = FoodColor;
                        } else if (DrinkOrWhat == 2) {
                            GameObject PatchUp = Instantiate(EffectPrefab) as GameObject;
                            PatchUp.transform.position = LookDir.position - LookDir.up * 0.25f;
                            PatchUp.transform.rotation = LookDir.rotation;
                            PatchUp.GetComponent<EffectScript>().EffectColor = FoodColor;
                            PatchUp.GetComponent<EffectScript>().EffectName = "PatchUp";
                        } else if (DrinkOrWhat == 3) {
                            GameObject Smoke = Instantiate(EffectPrefab) as GameObject;
                            Smoke.transform.position = LookDir.position - LookDir.forward * 0.25f;
                            Smoke.transform.rotation = LookDir.rotation;
                            Smoke.GetComponent<EffectScript>().EffectName = "Smoking";
                        }
                        
                        if (!Multiuse)
                            InvGet(CurrentItemHeld, 1);
                        else {
                            Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -1, Maths.Add);
                            if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) == 0)
                                InvGet(CurrentItemHeld, 1);
                        }
                    }
                    break;
                case 12:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        GameObject Matches = Instantiate(EffectPrefab) as GameObject;
                        Matches.transform.position = this.transform.position;
                        Matches.GetComponent<EffectScript>().EffectName = "Matches";
                        Inventory[CurrentItemHeld]  = new JClass (new JEntry [] {
                            new JInt(JType.ID, 13),
                            new JFloat(JType.VariableA, 30f),
                            new JFloat(JType.Item_Color, Inventory[CurrentItemHeld].GetFloat(JType.Item_Color))
                        });
                        //Inventory[CurrentItemHeld] = "id13;va30;cl" + GS.GetSemiClass(Inventory[CurrentItemHeld], "cl"); //new Vector3(13f, 30f, Inventory[CurrentItemHeld].z);
                    }
                    break;
                case 13:
                    //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-0.02"); //Inventory[CurrentItemHeld].y -= 0.02f;
                    Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -.02f, Maths.Add);
                    Coldness -= 0.02f;
                    if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                        InvGet(CurrentItemHeld, 1); //Inventory[CurrentItemHeld] = "id";
                        GS.Mess(GS.SetString("Flare burnt out!", "Flara się wypaliła!"), "Error");
                    } else if (IsSwimming == true) {
                        InvGet(CurrentItemHeld, 1); //Inventory[CurrentItemHeld] = "id";
                        GS.Mess(GS.SetString("Flare got extinguished!", "Flara się zgasiła!"), "Error");
                    }
                    break;
                case 2: case 14: case 15: case 16: case 27: case 28: case 993: case 68: case 108: case 115: case 132: case 134: case 136: case 138: case 152: case 153: case 154: case 155: case 156: case 179: case 189: case 191: case 192: case 193:

                    // Get Melee info
                    string AttackType = "";
                    string AttackBonus = "";

                    float AttackCooldown = 1f;
                    float ParryCooldown = 1f;
                    float EnergyDrain = 0f;
                    float ParryDrain = -1f;
                    float UseDamage = 0f;
                    switch (currID) {
                        case 2:
                            UseDamage = 5f;
                            AttackType = "Flashlight";
                            AttackCooldown = 0.5f;
                            EnergyDrain = 5f;
                            break;
                        case 14:
                            UseDamage = 5f;
                            AttackType = "Knife";
                            AttackCooldown = 0.5f;
                            EnergyDrain = 5f;
                            break;
                        case 15:
                            UseDamage = 3f;
                            AttackType = "Crowbar";
                            AttackCooldown = 0.75f;
                            EnergyDrain = 25f;
                            ParryDrain = 5f;
                            break;
                        case 16:
                            UseDamage = 3f;
                            AttackType = "FireAxe";
                            AttackCooldown = 0.75f;
                            EnergyDrain = 25f;
                            ParryDrain = 5f;
                            break;
                        case 27:
                            UseDamage = 3f;
                            AttackType = "Machete";
                            AttackCooldown = 0.5f;
                            EnergyDrain = 5f;
                            ParryDrain = 15f;
                            break;
                        case 28:
                            UseDamage = 5f;
                            AttackType = "BaseballBat";
                            AttackCooldown = 0.75f;
                            EnergyDrain = 10f;
                            ParryDrain = 15f;
                            break;
                        case 993:
                            UseDamage = 10f;
                            AttackType = "SapphireSpear";
                            AttackCooldown = 2f;
                            EnergyDrain = 50f;
                            ParryDrain = 0f;
                            break;
                        case 68:
                            UseDamage = 0f;
                            AttackType = "Chainsaw";
                            AttackCooldown = 0.05f;
                            EnergyDrain = 0f;
                            break;
                        case 108:
                            UseDamage = 5f;
                            AttackType = "Plunger";
                            AttackCooldown = 0.5f;
                            EnergyDrain = 5f;
                            ParryDrain = 15f;
                            break;
                        case 115:
                            UseDamage = 5f;
                            AttackType = "Shovel";
                            AttackCooldown = 0.75f;
                            EnergyDrain = 25f;
                            ParryDrain = 10f;
                            break;
                        case 132:
                            UseDamage = 5f;
                            AttackType = "Katana";
                            AttackCooldown = 0.25f;
                            EnergyDrain = 5f;
                            ParryDrain = 25f;
                            break;
                        case 134:
                            UseDamage = 3f;
                            AttackType = "Spear";
                            AttackCooldown = 1f;
                            EnergyDrain = 10f;
                            ParryDrain = 15f;
                            break;
                        case 136:
                            UseDamage = 5f;
                            AttackType = "FryingPan";
                            AttackCooldown = 0.5f;
                            EnergyDrain = 5f;
                            break;
                        case 138:
                            UseDamage = 1f;
                            AttackType = "Sledgehammer";
                            AttackCooldown = 2f;
                            EnergyDrain = 50f;
                            ParryDrain = 2f;
                            break;
                        case 152:
                            UseDamage = 3f;
                            AttackType = "FireAxe";
                            AttackCooldown = 0.75f;
                            EnergyDrain = 25f;
                            ParryDrain = 5f;
                            break;
                        case 153:
                            UseDamage = 5f;
                            AttackType = "StoneAxe";
                            AttackCooldown = 0.75f;
                            EnergyDrain = 25f;
                            ParryDrain = 5f;
                            break;
                        case 154:
                            UseDamage = 3f;
                            AttackType = "Fokos";
                            AttackCooldown = 0.5f;
                            EnergyDrain = 10f;
                            ParryDrain = 0f;
                            ParryCooldown = .525f;
                            break;
                        case 155:
                            UseDamage = 3f;
                            AttackType = "Sword";
                            AttackCooldown = 2f;
                            EnergyDrain = 25f;
                            ParryDrain = 25f;
                            break;
                        case 156:
                            UseDamage = 2f;
                            AttackType = "Pickaxe";
                            AttackCooldown = 0.5f;
                            EnergyDrain = 10f;
                            ParryDrain = 10f;
                            break;
                        case 179:
                            UseDamage = 5f;
                            AttackType = "Torch";
                            AttackCooldown = 0.5f;
                            EnergyDrain = 5f;
                            break;
                        case 189:
                            UseDamage = 5f;
                            AttackType = "Baton";
                            AttackCooldown = 0.5f;
                            EnergyDrain = 10f;
                            ParryDrain = 15f;
                            break;
                        case 191:
                            UseDamage = 1f;
                            AttackType = "Boomwhacker";
                            AttackCooldown = 0.5f;
                            EnergyDrain = 2f;
                            ParryDrain = 10f;
                            AttackBonus = "Boomwhacker" + Inventory[CurrentItemHeld].GetInt(JType.Item_Color);
                            
                            if (boomwackerHoldoff > 0)
                                boomwackerHoldoff -= 1;
                            break;
                        case 192:
                            UseDamage = 1f;
                            AttackType = "BoxingGloves";
                            AttackCooldown = 0.75f;
                            EnergyDrain = 10f;
                            ParryDrain = 10f;
                            break;
                        case 193:
                            UseDamage = 5f;
                            AttackType = "Bouquet";
                            AttackCooldown = 0.75f;
                            EnergyDrain = 2f;
                            break;
                    }

                    // Get Melee info
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f && CheckStamina(EnergyDrain, 0)) {
                        CantUseItem = AttackCooldown;
                        CantSwitchItem = CantUseItem;
                        StaminaDrain(EnergyDrain);
                        ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Swing", Inventory[CurrentItemHeld].GetInt(JType.ID), AnimationAddition), 0, 0f);
                        RS.Attack(
                            new string[]{
                                AttackType,
                                "MeleeDurability" + UseDamage,
                                "Power" + (Drunkenness / 10f),
                                "Inventory" + CurrentItemHeld,
                                AttackBonus
                            },
                            LookDir.position,
                            LookDir.forward,
                            this.gameObject,
                            SlimEnd
                        );
                    }

                   if (GS.ReceiveButtonPress("AltAction", "Hold") > 0f) {
                        if (currID == 191) {
                            // Boomwhacker boom
                            if (boomwackerHoldoff <= 0) {
                                int bwScale = Inventory[CurrentItemHeld].GetInt(JType.Item_Color);
                                ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Boomwhacker", Inventory[CurrentItemHeld].GetInt(JType.ID), AnimationAddition), 0, 0f);
                                GameObject whack = Instantiate(EffectPrefab) as GameObject;
                                whack.transform.position = SlimEnd.transform.position;
                                whack.GetComponent<EffectScript>().EffectName = "Boomwhacker" + bwScale;
                            }
                            boomwackerHoldoff = 2;
                        } else if (CantUseItem <= 0f && CheckStamina(ParryDrain, 0) && ParryDrain> -1f) {
                            // Parry
                            CantUseItem = ParryCooldown;
                            CantSwitchItem = ParryCooldown;
                            StaminaDrain(ParryDrain);
                            ParryingDamage = UseDamage;
                            ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Parry", Inventory[CurrentItemHeld].GetInt(JType.ID), AnimationAddition));
                            GameObject Swoosh = Instantiate(EffectPrefab) as GameObject;
                            Swoosh.transform.position = SlimEnd.transform.position;
                            Swoosh.GetComponent<EffectScript>().EffectName = "Parry";
                        }
                   }

                    if (currID == 2) {
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-0.0066"); //Inventory[CurrentItemHeld].y -= 0.032f;
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -.0066f, Maths.Add);
                        if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                            InvGet(CurrentItemHeld, 1); //Inventory[CurrentItemHeld] = "id";
                            GS.Mess(GS.SetString("Flashlight ran out of battery!", "Latarce wyczerpała się bateria!"), "Error");
                        }
                    } else if (currID == 68) {
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-0.032"); //Inventory[CurrentItemHeld].y -= 0.032f;
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -.032f, Maths.Add);
                        if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                            InvGet(CurrentItemHeld, 1); //Inventory[CurrentItemHeld] = "id";
                            GS.Mess(GS.SetString("Chainsaw ran out of fuel!", "Pile łańcuchowej wyczerpało się paliwo!"), "Error");
                        }
                    } else if (currID == 179) {
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-0.032"); //Inventory[CurrentItemHeld].y -= 0.032f;
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -.032f, Maths.Add);
                        Coldness -= 0.02f;
                        if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                            InvGet(CurrentItemHeld, 1); //Inventory[CurrentItemHeld] = "id";
                            GS.Mess(GS.SetString("Torch went out!", "Pochodnia się wypaliła!"), "Error");
                        }
                        if (IsSwimming == true) {
                            InvGet(CurrentItemHeld, 1); //Inventory[CurrentItemHeld] = "id";
                            GS.Mess(GS.SetString("Torch got extinguished!", "Pochodnia się zgasiła!"), "Error");
                        }
                    } else if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                        InvGet(CurrentItemHeld, 1); //Inventory[CurrentItemHeld] = "id";
                        GS.Mess(GS.SetString("Your weapon broke!", "Broń się popsuła!"), "ItemBroke");
                    }

                    if (Energy[0] < EnergyDrain) {
                        MainCanvas.CSAlert = new float[] { 1f, 1f };
                    }

                    break;
                case 29: case 31: case 32: case 34: case 35: case 36: case 38: case 40: case 41: case 42: case 55: case 56: case 57: case 58: case 59: case 60: case 61: case 62: case 64: case 65: case 996: case 113: case 135: case 137: case 157: case 159: case 160:
                    // Get ranged info
                    string GunType = "";
                    string[] FireAnimation = new string[]{"", ""};
                    float[] GunCooldown = {1f, 1f};
                    float AmmoInUse = 1f;
                    float AimZoom = 0f;
                    string[] ReloadingAnimation = new string[] { "ItemReload", "Reloading" };
                    string[] AimingAnimation = new[]{"", ""};
                    float[] ReloadVariables = new float[] { 0f, 0f, 0f };
                    int AmountToShoot = 1;
                    int AmountOfGunFires = 1;
                    int BurstFire = 1;
                    float[] RecoilPhysics = new float[]{1f, 1f};
                    float DelayFire = 0f;
                    string[] DelayFireEffects = new string [0];
                    float WetThreshold = 50f;
                    switch (currID) {
                        case 29:
                            GunType = "Colt";
                            FireAnimation = new string[]{"Pistol-Shoot", ""};
                            AimingAnimation = new string[]{"Pistol-Aim", "Pistol-AimShoot"};
                            GunCooldown[0] = 0.25f;
                            AimZoom = 55f;
                            ReloadingAnimation = new string[] { "Pistol-Reload", "ReloadingShort", "FullLoad" };
                            ReloadVariables = new float[] { 7f, 30f, 2f };
                            break;
                        case 31:
                            GunType = "Luger";
                            FireAnimation = new string[]{"Pistol-Shoot", ""};
                            AimingAnimation = new string[]{"Pistol-Aim", "Pistol-AimShoot"};
                            GunCooldown[0] = 0.25f;
                            AimZoom = 55f;
                            ReloadingAnimation = new string[] { "Pistol-Reload", "ReloadingShort", "FullLoad" };
                            ReloadVariables = new float[] { 8f, 30f, 2f };
                            break;
                        case 32:
                            GunType = "Revolver";
                            FireAnimation = new string[]{"Pistol-Shoot", ""};
                            AimingAnimation = new string[]{"Pistol-Aim", "Pistol-AimShoot"};
                            GunCooldown[0] = 1f;
                            AimZoom = 55f;
                            ReloadingAnimation = new string[] { "Revolver-Reload", "ReloadingShort", "FullLoad" };
                            ReloadVariables = new float[] { 6f, 33f, 2f };
                            RecoilPhysics = new float[]{0f, 100f};
                            break;
                        case 34:
                            GunType = "HunterRifle";
                            FireAnimation = new string[]{"BoltAction-Shoot", "BoltAction-ShootNoReload"};
                            AimingAnimation = new string[]{"", "BoltAction-Shoot"};
                            GunCooldown[0] = 1f;
                            AimZoom = 25f;
                            ReloadingAnimation = new string[] { "BoltAction-Reload", "Reloading1BL", "OneByOne" };
                            ReloadVariables = new float[] { 5f, 33f, 2f };
                            RecoilPhysics = new float[]{0f, 100f};
                            break;
                        case 35:
                            GunType = "DBShotgun";
                            FireAnimation = new string[]{"DBshotgun-Shoot", ""};
                            GunCooldown[0] = 0.5f;
                            AimZoom = 55f;
                            ReloadingAnimation = new string[] { "DBshotgun-Reload", "Reloading1BL", "FullLoad" };
                            ReloadVariables = new float[] { 2f, 33f, 2f };
                            RecoilPhysics = new float[]{0f, 100f};
                            AmountToShoot = 3;
                            break;
                        case 36:
                            GunType = "Thompson";
                            FireAnimation = new string[]{"Thompson-Shoot", ""};
                            GunCooldown[0] = 0.075f;
                            AimZoom = 55f;
                            ReloadingAnimation = new string[] { "Thompson-Reload", "ReloadingShort", "FullLoad" };
                            ReloadVariables = new float[] { 30f, 37f, 2f };
                            break;
                        case 38: case 996:
                            GunType = "AK-47";
                            FireAnimation = new string[]{"AR-Shoot", ""};
                            GunCooldown[0] = 0.08f;
                            AimZoom = 40f;
                            ReloadingAnimation = new string[] { "AK-Reload", "Reloading", "FullLoad" };
                            ReloadVariables = new float[] { 30f, 39f, 3f };
                            break;
                        case 40:
                            GunType = "Shotgun";
                            FireAnimation = new string[]{"Shotgun-Shoot", "Shotgun-ShootNoReload"};
                            AimingAnimation = new string[]{"", "Shotgun-Shoot"};
                            GunCooldown[0] = 1.5f;
                            AimZoom = 55f;
                            ReloadingAnimation = new string[] { "Shotgun-Reload", "Reloading1BL", "OneByOne" };
                            ReloadVariables = new float[] { 5f, 33f, 2f };
                            RecoilPhysics = new float[]{0f, 100f};
                            AmountToShoot = 3;
                            break;
                        case 41:
                            GunType = "MP5";
                            FireAnimation = new string[]{"Thompson-Shoot", ""};
                            GunCooldown[0] = 0.05f;
                            AimZoom = 55f;
                            ReloadingAnimation = new string[] { "MP5-Reload", "ReloadingShort", "FullLoad" };
                            ReloadVariables = new float[] { 30f, 37f, 2f };
                            break;
                        case 42:
                            GunType = "M4";
                            FireAnimation = new string[]{"AR-Shoot", ""};
                            GunCooldown[0] = 0.1f;
                            AimZoom = 40f;
                            ReloadingAnimation = new string[] { "M4-Reload", "Reloading", "FullLoad" };
                            ReloadVariables = new float[] { 30f, 39f, 3f };
                            break;
                        case 55:
                            GunType = "Sten";
                            FireAnimation = new string[]{"Sten-Shoot", ""};
                            AimingAnimation = new string[]{"Sten-Aim", ""};
                            GunCooldown[0] = 0.075f;
                            AimZoom = 55f;
                            ReloadingAnimation = new string[] { "Sten-Reload", "ReloadingShort", "FullLoad" };
                            ReloadVariables = new float[] { 32f, 37f, 2f };
                            break;
                        case 56:
                            if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) > 1f) {
                                GunType = "Garand";
                            } else {
                                GunType = "GarandR";
                            }
                            FireAnimation = new string[]{"BoltAction-ShootNoReload", ""};
                            GunCooldown[0] = 0.25f;
                            AimZoom = 30f;
                            ReloadingAnimation = new string[] { "Garand-Reload", "ReloadingShort", "FullLoad" };
                            ReloadVariables = new float[] { 8f, 33f, 2f };
                            RecoilPhysics = new float[]{0f, 100f};
                            break;
                        case 57:
                            GunType = "Famas";
                            FireAnimation = new string[]{"AR-Shoot", ""};
                            GunCooldown = new[] {0.5f, 0.075f};
                            BurstFire = 3;
                            AimZoom = 40f;
                            ReloadingAnimation = new string[] { "FAMAS-Reload", "Reloading", "FullLoad" };
                            ReloadVariables = new float[] { 25f, 39f, 3f };
                            break;
                        case 58:
                            GunType = "Uzi";
                            FireAnimation = new string[]{"Pistol-Shoot", ""};
                            AimingAnimation = new string[]{"Pistol-Aim", "Pistol-AimShoot"};
                            GunCooldown[0] = 0.075f;
                            AimZoom = 55f;
                            ReloadingAnimation = new string[] { "Uzi-Reload", "ReloadingShort", "FullLoad" };
                            ReloadVariables = new float[] { 25, 37f, 1.5f };
                            break;
                        case 59:
                            GunType = "G3";
                            FireAnimation = new string[]{"AR-Shoot", ""};
                            GunCooldown[0] = 0.1f;
                            AimZoom = 40f;
                            ReloadingAnimation = new string[] { "G3-Reload", "Reloading", "FullLoad" };
                            ReloadVariables = new float[] { 20f, 39f, 3f };
                            break;
                        case 60:
                            GunType = "Scar";
                            FireAnimation = new string[]{"AR-Shoot", ""};
                            GunCooldown[0] = 0.08f;
                            AimZoom = 40f;
                            ReloadingAnimation = new string[] { "SCAR-Reload", "Reloading", "FullLoad" };
                            ReloadVariables = new float[] { 28f, 39f, 3f };
                            break;
                        case 61:
                            GunType = "SPAS";
                            FireAnimation = new string[]{"Shotgun-ShootNoReload", ""};
                            GunCooldown[0] = 0.5f;
                            AimZoom = 55f;
                            ReloadingAnimation = new string[] { "Shotgun-Reload", "Reloading1BL", "OneByOne" };
                            ReloadVariables = new float[] { 8f, 33f, 2f };
                            RecoilPhysics = new float[]{0f, 100f};
                            AmountToShoot = 3;
                            break;
                        case 62:
                            GunType = "SAW";
                            FireAnimation = new string[]{"AR-Shoot", ""};
                            GunCooldown[0] = 0.05f;
                            AimZoom = 55f;
                            ReloadingAnimation = new string[] { "SAW-Reload", "ReloadingMG", "FullLoad" };
                            ReloadVariables = new float[] { 100f, 63f, 7f };
                            break;
                        case 64:
                            GunType = "Minigun";
                            FireAnimation = new string[]{"Minigun-Shoot", ""};
                            GunCooldown[0] = 0.025f;
                            AimZoom = 55f;
                            ReloadingAnimation = new string[] { "Minigun-Reload", "ReloadingMG", "FullLoad" };
                            ReloadVariables = new float[] { 500f, 63f, 7f };
                            break;
                        case 65:
                            GunType = "MosinNagant";
                            FireAnimation = new string[]{"BoltAction-Shoot", "BoltAction-ShootNoReload"};
                            AimingAnimation = new string[]{"", "BoltAction-Shoot"};
                            GunCooldown[0] = 1.5f;
                            AimZoom = 25f;
                            ReloadingAnimation = new string[] { "BoltAction-Reload", "Reloading1BL", "OneByOne" };
                            ReloadVariables = new float[] { 5f, 33f, 2f };
                            break;
                        case 113:
                            GunType = "Musket";
                            FireAnimation = new string[]{"BoltAction-ShootNoReload", ""};
                            GunCooldown[0] = 0.1f;
                            AimZoom = 30f;
                            ReloadingAnimation = new string[] { "BoltAction-Reload", "Reloading1BL", "FullLoad" };
                            ReloadVariables = new float[] { 1f, 33f, 2f };
                            break;
                        case 135:
                            GunType = "G18";
                            FireAnimation = new string[]{"Pistol-Shoot", ""};
                            AimingAnimation = new string[]{"Pistol-Aim", "Pistol-AimShoot"};
                            GunCooldown = new []{0.5f, 0.08f};
                            BurstFire = 3;
                            AimZoom = 55f;
                            ReloadingAnimation = new string[] { "Pistol-Reload", "ReloadingShort", "FullLoad" };
                            ReloadVariables = new float[] { 17f, 30f, 1.5f };
                            break;
                        case 137:
                            GunType = "M1Carbine";
                            FireAnimation = new string[]{"AR-Shoot", ""};
                            GunCooldown[0] = 0.15f;
                            AimZoom = 30f;
                            ReloadingAnimation = new string[] { "AK-Reload", "Reloading", "FullLoad" };
                            ReloadVariables = new float[] { 15f, 39f, 3f };
                            break;
                        case 157:
                            GunType = "Flintlock";
                            FireAnimation = new string[]{"Flintlock-Shoot", ""};
                            AimingAnimation = new string[]{"", "Flintlock-Shoot"};
                            GunCooldown[0] = 1f;
                            AimZoom = 55f;
                            ReloadingAnimation = new string[] { "Flintlock-Reload", "ReloadingFlintlock", "FullLoad" };
                            ReloadVariables = new float[] { 1f, 158f, 5f };
                            DelayFire = Random.Range(.1f, .5f);
                            DelayFireEffects = new string[] {"Trigger", "GunEmpty"};
                            WetThreshold = .1f;
                            break;
                        case 159:
                            GunType = "BakerRifle";
                            FireAnimation = new string[]{"BakerRifle-Shoot", ""};
                            GunCooldown[0] = 1f;
                            AimZoom = 25f;
                            ReloadingAnimation = new string[] { "BakerRifle-Reload", "ReloadingBakerRifle", "FullLoad" };
                            ReloadVariables = new float[] { 1f, 158f, 10f };
                            DelayFire = Random.Range(.1f, .5f);
                            DelayFireEffects = new string[] {"Trigger", "GunEmpty"};
                            WetThreshold = .1f;
                            break;
                        case 160:
                            GunType = "NockGun";
                            FireAnimation = new string[]{"NockGun-Shoot", ""};
                            GunCooldown = new[] {1f, Random.Range(0f, .1f)};
                            BurstFire = 7;
                            AimZoom = 55f;
                            ReloadingAnimation = new string[] { "NockGun-Reload", "ReloadingNockGun", "OneByOne" };
                            ReloadVariables = new float[] { 7f, 158f, 10f };
                            DelayFire = Random.Range(.1f, .5f);
                            DelayFireEffects = new string[] {"Trigger", "GunEmpty"};
                            WetThreshold = .1f;
                            break;
                    }
                    if(FireAnimation[1] == "") FireAnimation[1] = FireAnimation[0];
                    // Get range info

                    // Attachment stats change
                    if(Inventory[CurrentItemHeld].GetInt(JType.Item_Attachment) == 101){
                        FireAnimation[0] = "Grip" + FireAnimation[0];
                        FireAnimation[1] = "Grip" + FireAnimation[1];
                        ReloadingAnimation[0] = "Grip" + ReloadingAnimation[0];
                        AimingAnimation = new [] {"", FireAnimation[0]};
                        if(currID == 55) 
                            FireAnimation = new string[]{"GripThompson-Shoot", "GripTHompson-Shoot"};
                    } else if (Inventory[CurrentItemHeld].GetInt(JType.Item_Attachment) == 103) {
                        AimZoom = 5f;
                        BurstFire = 1;
                        GunCooldown[0] = 1f;
                        GunSpreadPC = 0f;
                    } else if (Inventory[CurrentItemHeld].GetInt(JType.Item_Attachment) == 104) {
                        AimZoom = 25f;
                    }
                    GunSpreadPC = Mathf.Clamp(GunSpreadPC, 0f, 1f);

                    if (GS.GetComponent<GameScript>().ReceiveButtonPress("AltAction", "Hold") > 0f) {
                        if (Inventory[CurrentItemHeld].GetInt(JType.Item_Attachment) == 14) {
                            if (CantUseItem <= 0f) {
                                CantUseItem = 0.5f;
                                CantSwitchItem = 0.5f;
                                ItemsShown.GetComponent<Animator>().Play(FireAnimation[1], 0, 0f);
                                RS.Attack(new string[]{ "Bayonet", "Power" + (Drunkenness / 10f), "Inventory" + CurrentItemHeld }, LookDir.position, MainCamera.forward, this.gameObject, SlimEnd, SlimEnd);
                            }
                        } else if (Inventory[CurrentItemHeld].GetInt(JType.Item_Attachment) == 102) {
                            if (CantUseItem <= 0f && Inventory[CurrentItemHeld].GetFloat(JType.VariableA) >= (int)(ReloadVariables[0] / 2f)) {
                                //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-" + ((int)(ReloadVariables[0] / 2f)).ToString(CultureInfo.InvariantCulture));//Inventory[CurrentItemHeld].y -= (int)(ReloadVariables[0] / 2f);
                                Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -(ReloadVariables[0] / 2f), Maths.Add);
                                CantUseItem = 1f;
                                CantSwitchItem = 1f;
                                ItemsShown.GetComponent<Animator>().Play(FireAnimation[1], 0, 0f);
                                RS.Attack(new string[]{ "GrenadeLauncher", "Power" + (Drunkenness / 10f), "Inventory" + CurrentItemHeld }, LookDir.position, MainCamera.forward, this.gameObject, SlimEnd, SlimEnd);
                            }   
                        } else {
                            if (IsReloading <= 0f) {
                                ZoomValues[0] = AimZoom + FOVoffset[0];
                                ZoomValues[3] = 0.03f;
                                if (AimingAnimation[0] == "" || Inventory[CurrentItemHeld].GetInt(JType.ID) == 101) {
                                    if (ItemsShown.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName(PlayItemAnim("Idle", Inventory[CurrentItemHeld].GetInt(JType.ID), AnimationAddition)) && ItemsShown.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).normalizedTime > 0.001f) {
                                        ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Idle", Inventory[CurrentItemHeld].GetInt(JType.ID), AnimationAddition), 0, 0f);
                                    }
                                } else {
                                    if (ItemsShown.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName(PlayItemAnim("Idle", Inventory[CurrentItemHeld].GetInt(JType.ID), AnimationAddition)))
                                        ItemsShown.GetComponent<Animator>().Play(AimingAnimation[0], 0, 0f);
                                    else if (ItemsShown.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).normalizedTime > 0.5f)
                                        ItemsShown.GetComponent<Animator>().Play(AimingAnimation[0], 0, 0.45f);
                                }
                            }
                        }
                    }

                    bool CanFire = true;
                    if (((Inventory[CurrentItemHeld].GetInt(JType.ID) == 103) && ZoomValues[1] > ZoomValues[0]) || (Inventory[CurrentItemHeld].GetInt(JType.ID) == 64 && ZoomValues[1] > ZoomValues[0]) || Wet >= WetThreshold) {
                        CanFire = false;
                    }

                    if(GS.GetComponent<GameScript>().ReceiveButtonPress("Action", "Hold") > 0f && BulletsLoaded <= 0 && CantUseItem <= 0f && Inventory[CurrentItemHeld].GetFloat(JType.VariableA) >= AmmoInUse && CanFire == true){
                        BulletsLoaded = Mathf.Clamp(BurstFire, 1, (int)Inventory[CurrentItemHeld].GetFloat(JType.VariableA));
                        UseDelay = new float[] {0f, DelayFire};
                        CantUseItem = UseDelay[1];
                        if(DelayFireEffects.Length >= 1) {
                            ItemsShown.GetComponent<Animator>().Play(PlayItemAnim(DelayFireEffects[0], Inventory[CurrentItemHeld].GetInt(JType.ID), AnimationAddition), 0, 0f);
                            if(DelayFireEffects.Length == 2)
                                PlaySoundBank(DelayFireEffects[1], 1);
                        }
                    }

                    if (BulletsLoaded > 0 && UseDelay[0] >= UseDelay[1] && CantUseItem <= 0f) {
                        BulletsLoaded -= 1;
                        CantUseItem = BulletsLoaded == 0 ? GunCooldown[0] : GunCooldown[1];
                        CantSwitchItem = CantUseItem;
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-" + AmmoInUse);
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -AmmoInUse, Maths.Add);

                        if (ZoomValues[1] <= ZoomValues[0] + 1) {
                            if (Inventory[CurrentItemHeld].GetInt(JType.Item_Attachment) == 103) {
                                ItemsShown.GetComponent<Animator>().Play(FireAnimation[0], 0, 0f);
                            } else if (AimingAnimation[1] != "") {
                                ItemsShown.GetComponent<Animator>().Play(AimingAnimation[1], 0, 0f);
                            }
                        } else {
                            ItemsShown.GetComponent<Animator>().Play(FireAnimation[0], 0, 0f);
                        }

                        for (int BulletsToSpanw = AmountToShoot; BulletsToSpanw > 0; BulletsToSpanw--) {
                            List<string> Additionals = new List<string>();
                            Additionals.Add(GunType);
                            float Gunspread = 0f;
                            if(RS.IsCausual) Gunspread = RS.ReceiveGunSpred((int)Inventory[CurrentItemHeld].GetInt(JType.ID), 0f, GunSpreadPC).x / 2f;
                            else Gunspread = RS.ReceiveGunSpred((int)Inventory[CurrentItemHeld].GetInt(JType.ID), this.GetComponent<Rigidbody>().velocity.magnitude / Speed, GunSpreadPC).x;
                            if(ZoomValues[1] <= ZoomValues[0] + 1) Gunspread /= 3f;
                            Additionals.Add("GunSpread" + Gunspread.ToString(CultureInfo.InvariantCulture));
                            Additionals.Add("Inventory" + CurrentItemHeld);
                            if (Inventory[CurrentItemHeld].GetInt(JType.Item_Attachment) == 103) {
                                Additionals.Add("Power10");
                            } else {
                                Additionals.Add("Power" + (Drunkenness / 10f));
                            }
                            if (BulletsToSpanw > AmountOfGunFires) {
                                Additionals.Add("HideGunFire");
                            }
                            if (Inventory[CurrentItemHeld].GetInt(JType.Item_Attachment) == 100) {
                                Additionals.Add("IsSilenced");
                            }
                            RS.Attack(Additionals.ToArray(), LookDir.position, MainCamera.forward, this.gameObject, SlimEnd, BulletChamber);
                        }
                        if (!(IsCrouching >= 1f && Inventory[CurrentItemHeld].GetInt(JType.Item_Attachment) == 105)) {
                            float[] RecoilMP = new float[] { Mathf.Lerp(1f, Random.Range(-0.25f, 0.25f), Mathf.Clamp(GunSpreadPC * RecoilPhysics[0], 0f, 1f) ) , Mathf.Lerp(0f, 2f, Mathf.Clamp(GunSpreadPC * RecoilPhysics[1], 0f, 1f) ) };
                            float GunspreadMP = 1f;
                            float YrecoilRandomizer = (Mathf.PerlinNoise(Time.time / 3f, Time.time / -3f) * 2f) - 1f;
                            if (Inventory[CurrentItemHeld].GetInt(JType.ID) == 101) RecoilMP = new float[] { 0.3f, 0.3f };
                            if (IsCasual) {
                                RecoilMP = new float[] {RecoilMP[0] / 2f, RecoilMP[1] / 2f};
                            }
                            if (ZoomValues[1] <= ZoomValues[0] + 1) { 
                                RecoilMP = new float[]{RecoilMP[0] / 2f, RecoilMP[1] / 2f}; 
                                GunspreadMP /= 3f;
                            }
                            float RecX = (RS.ReceiveGunSpred(currID, this.GetComponent<Rigidbody>().velocity.magnitude / Speed, GunSpreadPC).z) * RecoilMP[0];
                            float RecY = (RS.ReceiveGunSpred(currID, this.GetComponent<Rigidbody>().velocity.magnitude / Speed, GunSpreadPC).w * YrecoilRandomizer) * RecoilMP[1];

                            GunSpreadPC += RS.ReceiveGunSpred(currID, this.GetComponent<Rigidbody>().velocity.magnitude / Speed, GunSpreadPC).y;
                            ItemShakePos = new Vector3(
                                (RS.ReceiveGunSpred(currID, this.GetComponent<Rigidbody>().velocity.magnitude / Speed, GunSpreadPC).w * RecoilMP[1] * -YrecoilRandomizer), 
                                RS.ReceiveGunSpred(currID, this.GetComponent<Rigidbody>().velocity.magnitude / Speed, GunSpreadPC).z * RecoilMP[0], 0f) * 10f;

                            if(IsCasual){
                                RecoilCam(new Vector3(RecX * -(GunSpreadPC * 5f), RecY * -(GunSpreadPC * 5f), 0f), 0.25f, 0f);
                                GunSpreadPC = Mathf.Clamp(GunSpreadPC, 0f, 0.5f);
                            } else {
                                RecoilCam(new Vector3(RecX / -2f, RecY / -2f, 0f), 0.25f, 0f);
                                LookX -= RecX / 2f;
                                LookY -= RecY / 2f;
                            }
                            GunSpreadRegain = GunCooldown[0] * 0.75f;
                        }
                    } else if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f && ((Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0 && CanFire == true) || Wet >= WetThreshold)) {
                        CantUseItem = 1f;
                        PlaySoundBank("GunEmpty", 1);
                    }

                    bool CanReload = false;
                    if (currID == 56) {
                        if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) == 0) {
                            CanReload = true;
                        } else if (GS.ReceiveButtonPress("Reload", "Hold") > 0f && CantUseItem <= 0f && Inventory[CurrentItemHeld].GetFloat(JType.VariableA) < ReloadVariables[0]) {
                            GS.Mess(GS.SetString("It must be empty first!", "Magazynek musi zostać opróżniony!"), "Error");
                            CantUseItem = 0.5f;
                        }
                    } else if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) < ReloadVariables[0]) {
                        CanReload = true;
                    }

                    // Reloading

                    // Get permission for reloading
                    if (GS.ReceiveButtonPress("Reload", "Hold") > 0f && CantUseItem <= 0f && CanReload == true) {
                        bool goldenGun = Inventory[CurrentItemHeld].GetInt(JType.ID) == 996;

                        if (GS.GameModePrefab.x == 1 || IsCasual) {

                            int ToLoad = (int)Mathf.Clamp(ReloadVariables[0] - Inventory[CurrentItemHeld].GetFloat(JType.VariableA), 0, GS.Ammo);
                            
                            if (ToLoad > 0 || goldenGun) {
                                //ReloadInfo = new string[]{goldenGun ? "0" : ToLoad.ToString(), ReloadingAnimation[2]};
                                ReloadInfo_Amount = goldenGun ? 0 : ToLoad;
                                ReloadInfo_Animation = ReloadingAnimation[2];
                                ItemsShown.GetComponent<Animator>().Play(ReloadingAnimation[0], 0, 0f);
                                PlaySoundBank(ReloadingAnimation[1], 1, 1f, 0f, "Override");
                                CantUseItem = ReloadVariables[2];
                                IsReloading = ReloadVariables[2];
                            } else {
                                CantUseItem = 0.5f;
                                GS.Mess(GS.SetString("You don't have any spare ammo!", "Nie masz zapasowej amunicji!"), "Error");
                            }

                        } else {

                            int[] ToLoad = new int[] { (int)(ReloadVariables[0] - Inventory[CurrentItemHeld].GetFloat(JType.VariableA)), 0 };
                            for (int CheckInv = 0; CheckInv < MaxInventorySlots; CheckInv++) {
                                if (Inventory[CheckInv].GetInt(JType.ID) == ReloadVariables[1]) {
                                    if (Inventory[CheckInv].GetFloat(JType.VariableA) >= ToLoad[0] - ToLoad[1]) {
                                        ToLoad[1] += ToLoad[0] - ToLoad[1];
                                    } else if (Inventory[CheckInv].GetFloat(JType.VariableA) < ToLoad[0] - ToLoad[1]) {
                                        ToLoad[1] += (int)Inventory[CheckInv].GetFloat(JType.VariableA);
                                    }
                                }
                                if (ToLoad[1] == ToLoad[0]) {
                                    break;
                                }
                            }
                            if(ToLoad[1] > 0 || goldenGun){
                                //ReloadInfo = new string[]{ToLoad[1].ToString(), ReloadingAnimation[2]};
                                ReloadInfo_Amount = ToLoad[1];
                                ReloadInfo_Animation = ReloadingAnimation[2];
                                ItemsShown.GetComponent<Animator>().Play(ReloadingAnimation[0], 0, 0f);
                                PlaySoundBank(ReloadingAnimation[1], 1, 1f, 0f, "Override");
                                CantUseItem = ReloadVariables[2];
                                IsReloading = ReloadVariables[2];
                            } else {
                                CantUseItem = 0.5f;
                                GS.Mess(GS.SetString("You need " + GS.ItemCache[(int)ReloadVariables[1]].getName() + "!", "Potrzebujesz " + GS.ItemCache[(int)ReloadVariables[1]].getName() + "!"), "Error");
                            }
                                
                        }
                    }

                    // Actually reload
                    if(ItemsShown.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName(ReloadingAnimation[0])){
                        if(ReloadInfo_Animation == "FullLoad"){

                            MainCanvas.CSWait = new float[]{ ItemsShown.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).normalizedTime, 0.2f};

                            if(ItemsShown.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.9f){
                                
                                if(GS.GameModePrefab.x == 1 || IsCasual){
                                    if (currID == 996) {
                                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "30");
                                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, 30);
                                    } else {
                                        int ToLoad = Mathf.Clamp(ReloadInfo_Amount, 0, GS.Ammo);
                                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+" + int.Parse(ReloadInfo[0])); //Inventory[CurrentItemHeld].y += int.Parse(ReloadInfo[0]);
                                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, ReloadInfo_Amount, Maths.Add);
                                        GS.Ammo -= ToLoad;
                                    }
                                } else {
                                    int ToLoad = 0;
                                    List<Vector2> ConsumedAmmo = new List<Vector2>();
                                    for (int CheckInv = 0; CheckInv < MaxInventorySlots; CheckInv++) {
                                        if (Inventory[CheckInv].GetInt(JType.ID) == ReloadVariables[1]) {
                                            if (Inventory[CheckInv].GetFloat(JType.VariableA) >= ReloadInfo_Amount - ToLoad) {
                                                ConsumedAmmo.Add(new Vector2(CheckInv, ReloadInfo_Amount - ToLoad));
                                                ToLoad += ReloadInfo_Amount - ToLoad;
                                            } else if (Inventory[CheckInv].GetFloat(JType.VariableA) < ReloadInfo_Amount - ToLoad) {
                                                ConsumedAmmo.Add(new Vector2(CheckInv, Inventory[CheckInv].GetFloat(JType.VariableA)));
                                                ToLoad += (int)Inventory[CheckInv].GetFloat(JType.VariableA);
                                            }
                                        }
                                        if (ToLoad == ReloadInfo_Amount) break;
                                    }
                                    if (ToLoad > 0 || currID == 996) {
                                        if (currID == 996) {
                                            //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", ReloadVariables[0].ToString()); //Inventory[CurrentItemHeld].y = ReloadVariables[0];
                                            Inventory[CurrentItemHeld].SetFloat(JType.VariableA, ReloadVariables[0]);
                                        } else {
                                            //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+" + ToLoad.ToString()); //Inventory[CurrentItemHeld].y += ToLoad;
                                            Inventory[CurrentItemHeld].SetFloat(JType.VariableA, ToLoad, Maths.Add);
                                            foreach (Vector2 WipeMag in ConsumedAmmo) {
                                                //Inventory[(int)WipeMag.x] = GS.SetSemiClass(Inventory[(int)WipeMag.x], "va", "/+-" + WipeMag.y.ToString());//Inventory[(int)WipeMag.x].y -= WipeMag.y;
                                                Inventory[(int)WipeMag.x].SetFloat(JType.VariableA, -WipeMag.y, Maths.Add);
                                            }
                                        }
                                    }
                                }

                                ReloadInfo_Amount = 0;// = new string[]{"0", "None"};
                                ReloadInfo_Animation = "";

                            }

                        } else if (ReloadInfo_Animation == "OneByOne"){

                            MainCanvas.CSWait = new float[]{ 1f - (ReloadInfo_Amount / (float)ReloadVariables[0]), 0.2f};

                            if(AnimationEvent.ReadMessage == "LoadGun"){
                                bool Stop = false;
                                AnimationEvent.ReadMessage = "";

                                if(GS.GameModePrefab.x == 1 || IsCasual){
                                    //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+1");//Inventory[CurrentItemHeld].y += 1;
                                    Inventory[CurrentItemHeld].SetFloat(JType.VariableA, 1, Maths.Add);
                                    ReloadInfo_Amount = ReloadInfo_Amount - 1;
                                    GS.Ammo -= 1;
                                    CantUseItem = (ReloadVariables[2] / 3f) * 1.1f;
                                    IsReloading = (ReloadVariables[2] / 3f) * 1.1f;
                                    if(ReloadInfo_Amount == 0 || GS.Ammo <= 0) 
                                        Stop = true;
                                } else {
                                    bool HasABullet = false;
                                    for (int CheckInv = 0; CheckInv < MaxInventorySlots; CheckInv++) {
                                        if (Inventory[CheckInv].GetInt(JType.ID) == ReloadVariables[1]) {
                                            if (Inventory[CheckInv].GetFloat(JType.VariableA) > 0) {
                                                //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+1");//Inventory[CurrentItemHeld].y += 1;
                                                Inventory[CurrentItemHeld].SetFloat(JType.VariableA, 1, Maths.Add);
                                                ReloadInfo_Amount = ReloadInfo_Amount - 1;
                                                //Inventory[CheckInv] = GS.SetSemiClass(Inventory[CheckInv], "va", "/+-1");//Inventory[CheckInv].y -= 1;
                                                Inventory[CheckInv].SetFloat(JType.VariableA, -1, Maths.Add);
                                                CantUseItem = (ReloadVariables[2] / 3f) * 1.1f;
                                                IsReloading = (ReloadVariables[2] / 3f) * 1.1f;
                                                HasABullet = true;
                                            }
                                        }
                                    }
                                    if(!HasABullet || ReloadInfo_Amount == 0) Stop = true;
                                }

                                if(!Stop){
                                    ItemsShown.GetComponent<Animator>().Play(ReloadingAnimation[0], 0, 0.33f);
                                    PlaySoundBank(ReloadingAnimation[1], 1, 1f, ReloadVariables[2] * 0.33f, "Override");
                                } else {
                                    ReloadInfo_Amount = 0;
                                    ReloadInfo_Animation = "";// = new string[]{"0", "None"};
                                }

                            }

                        }
                    }
                    // Reloading

                    if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                        MainCanvas.CSAlert = new float[] { 2f, 1f };
                    } else if (Wet >= WetThreshold) {
                        MainCanvas.CSAlert = new float[] { 3f, 1f };
                    }

                    break;
                case 43:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f && Coldness > 0f) {
                        Coldness = -60f;
                        GameObject Matches = Instantiate(EffectPrefab) as GameObject;
                        Matches.transform.position = this.transform.position;
                        Matches.GetComponent<EffectScript>().EffectName = "Matches";
                        MainCanvas.Flash(new Color32(255, 128, 0, 255), new float[]{0.5f, 0.5f});
                        GS.Mess(GS.SetString("You feel warm", "Jest ci ciepło"), "Good");
                        InvGet(CurrentItemHeld, 1);
                    }
                    break;
                case 44:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        Hurt(5f, "Overdose", false, Vector3.zero);
                        Adrenaline += 15f;
                        GameObject Matches = Instantiate(EffectPrefab) as GameObject;
                        Matches.transform.position = this.transform.position;
                        Matches.GetComponent<EffectScript>().EffectName = "PatchUp";
                        MainCanvas.Flash(new Color32(255, 128, 0, 255), new float[]{0.5f, 0.5f});
                        GS.Mess(GS.SetString("You feel energetic", "Czujesz się energetycznie"), "Good");
                        InvGet(CurrentItemHeld, 1);
                        ItemsShown.GetComponent<Animator>().Play("Syringe-Eat", 0, 0f);
                        CantUseItem = CantSwitchItem = 1f;
                    }
                    break;
                case 45: case 46: case 47: case 48: case 49: case 994: case 51: case 53: case 86: case 94: case 125: case 126: case 180:
                    // Get Clothing Infos
                    string ClothingName = GS.ItemCache[currID].getName();
                    Color32 WearColor = new Color32(255, 255, 255, 255);

                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {

                        int Category = Inventory[CurrentItemHeld].GetInt(JType.Item_ClothingCategory);

                        int AddHere = -1;
                        for (int CheckEq = 0; CheckEq < 4; CheckEq ++) {
                            if (Equipment[CheckEq].GetInt(JType.Item_ClothingCategory) == Category) {
                                AddHere = -2;
                                CantUseItem = 0.5f;
                                string WhatCategory = "";
                                if (Category == 1) {
                                    WhatCategory = GS.ItemCache[Equipment[CheckEq].GetInt(JType.ID)].getName();
                                }
                                GS.Mess(GS.SetString("Can't wear that, unequip " + GS.ItemCache[Equipment[CheckEq].GetInt(JType.ID)].getName() + " first!", "Nie można tego ubrać, " + GS.ItemCache[Equipment[CheckEq].GetInt(JType.ID)].getName() + " zajmuje miejsce!"), "Error");
                                break;
                            } else if (Equipment[CheckEq].GetInt(JType.ID) == 0) {
                                AddHere = CheckEq;
                                break;
                            }
                        }

                        if (AddHere >= 0) {

                            Equipment[AddHere] = Inventory[CurrentItemHeld];//new Vector4(Inventory[CurrentItemHeld].x, Inventory[CurrentItemHeld].y, Inventory[CurrentItemHeld].z, Category);

                            MainCanvas.Flash(new Color32(255, 255, 255, 75), new float[]{0.5f, 0.5f});
                            GS.Mess(GS.SetString(ClothingName + " worn", "Ubrano: " + ClothingName), "Wear");
                            InvGet(CurrentItemHeld, 1);

                        } else if (AddHere == -1) {
                            CantUseItem = 0.5f;
                            GS.Mess(GS.SetString("You can't wear more than 4 items at once!", "Nie możesz mieć więcej niż 4 ubrań na raz!"), "Error");
                        }
                    
                    }
                    break;
                case 990:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        if (RS.RoundState != "TealState") {
                            CantUseItem = 1f;
                            InvGet(CurrentItemHeld, 1);
                            RS.TealState = 1;
                            MainCanvas.Flash(new Color32(255, 255, 255, 255), new float[]{4f, 2f});
                            GS.Mess(GS.SetString("You're under teal state", "Jesteś pod wpływem cyjanu"), "Teal");
                        } else {
                            CantUseItem = 0.5f;
                            GS.Mess(GS.SetString("You're already under teal state", "Już jesteś pod wpływem cyjanu"), "Error");
                        }
                    }
                    break;
                case 991:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        CantSwitchItem = 1f;
                        CantUseItem = 1f;
                        CantSwitchItem = 1f;
                        Infection = 0f;
                        Bleeding = 0f;
                        Radioactivity = 0f;
                        Coldness = 0f;
                        Tiredness = 0f;
                        BrokenBone = 0;
                        Wet = 0f;
                        Oxygen[0] = Oxygen[1];
                        Health[0] = Health[1];
                        Energy[0] = Energy[1];
                        Food[0] = Food[1];
                        GameObject Gulp = Instantiate(EffectPrefab) as GameObject;
                        Gulp.transform.position = LookDir.position - LookDir.up * 0.25f;
                        Gulp.transform.rotation = LookDir.rotation;
                        Gulp.GetComponent<EffectScript>().EffectName = "Drinking";
                        Gulp.GetComponent<EffectScript>().EffectColor = new Color32(255, 0, 255, 255);
                        MainCanvas.Flash(new Color32(255, 128, 0, 255), new float[]{0.5f, 0.5f});
                        GS.Mess(GS.SetString("You feel way better", "Czujesz się o wiele lepiej"), "Good");
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-34");//Inventory[CurrentItemHeld].y -= 34f;
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -34, Maths.Add);
                        if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                            InvGet(CurrentItemHeld, 1);
                        }
                    }
                    break;
                case 997:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f && Inventory[CurrentItemHeld].GetFloat(JType.VariableA) >= 10f) {
                        CantUseItem = 0.25f;
                        CantSwitchItem = CantUseItem;
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-10");//Inventory[CurrentItemHeld].y -= 10f;
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -10, Maths.Add);
                        ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Shoot", 997, AnimationAddition), 0, 0f);
                        RS.Attack(new string[]{ "LightningBolt", "Power" + (Drunkenness / 10f), "ItemID" + CurrentItemHeld }, LookDir.position, LookDir.forward, this.gameObject, SlimEnd);
                    }
                    break;
                case 999:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        for (int DropItems = 10; DropItems > 0; DropItems--) {
                            GameObject Present = Instantiate(ItemPrefab) as GameObject;
                            Present.transform.position = this.transform.position + new Vector3(Random.Range(-3f, 3f), 2f, Random.Range(-3f, 3f));
                            Present.GetComponent<ItemScript>().Variables.CopyFrom(GS.ItemCache[RS.TotalItems[(int)Random.Range(0f, RS.TotalItems.Length - 0.1f)]].startVariables);
                        }
                        MainCanvas.Flash(new Color32(255, 255, 255, 75), new float[]{0.5f, 0.5f});
                        GS.Mess(GS.SetString("Here are some items", "Masz tu kilka przedmiotów"), "Wear");
                        InvGet(CurrentItemHeld, 1);
                    }
                    break;
                case 66: case 110: case 131:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && Inventory[CurrentItemHeld].GetFloat(JType.VariableA) == 0 && CantUseItem <= 0f) {
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "1"); //Inventory[CurrentItemHeld].y = 1f;
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, 1, Maths.Add);
                        GameObject Matches = Instantiate(EffectPrefab) as GameObject;
                        Matches.transform.position = this.transform.position;
                        Matches.GetComponent<EffectScript>().EffectName = "Unpin";
                        GS.Mess(GS.SetString("Hold Q to throw!", "Przytrzymaj Q by rzucić!"));
                        ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Grenade", Inventory[CurrentItemHeld].GetInt(JType.ID)));
                    }
                    break;
                case 67: case 114: case 198:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        CantUseItem = 1.5f;

                        if (Inventory[CurrentItemHeld].GetInt(JType.ID) == 67) {
                            ItemsShown.GetComponent<Animator>().Play("Panzerfaust-Shoot", 0, 0f);
                            CantSwitchItem = 1f;
                            RS.Attack(new string[]{ "Rocket", "Inventory" + CurrentItemHeld }, LookDir.position, LookDir.forward, this.gameObject, SlimEnd);
                        } else if (Inventory[CurrentItemHeld].GetInt(JType.ID) == 198) {
                            ItemsShown.GetComponent<Animator>().Play("Panzerfaust-Shoot", 0, 0f);
                            CantSwitchItem = 1f;
                            RS.Attack(new string[]{ "Firework", "Inventory" + CurrentItemHeld }, LookDir.position, LookDir.forward, this.gameObject, SlimEnd);
                        } else if (Inventory[CurrentItemHeld].GetInt(JType.ID) == 114) {
                            GameObject.Find("MainCanvas").GetComponent<CanvasScript>().Flash(new Color32(255, 255, 255, 128), new float[]{0.5f, 0.5f});
                            RS.Attack(new string[]{ "LightningBolt", "Inventory" + CurrentItemHeld, "GunSpread0" }, LookDir.position, LookDir.forward, this.gameObject, SlimEnd);
                        }
                        InvGet(CurrentItemHeld, 1);
                    }
                    break;
                case 69:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Shoot", 69, AnimationAddition), 0, 0f);
                        PlaySoundBank("BowLoad", 1);
                        CantUseItem = 1f;
                        CantSwitchItem = 1f;
                        PermissionToFireBow = true;
                        UseDelay = new[] {0f, 1f};
                    }
                    if (UseDelay[0] >= 0.9f && PermissionToFireBow == true) {
                        PermissionToFireBow = false;
                        RS.Attack( new string[]{ "Arrow" , "Inventory" + CurrentItemHeld }, LookDir.position, MainCamera.forward, this.gameObject, SlimEnd );
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-1");//Inventory[CurrentItemHeld].y -= 1;
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -1, Maths.Add);
                        if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0) {
                            InvGet(CurrentItemHeld, 1);
                        }
                    }
                    break;
                case 85:
                    if (this.GetComponent<Rigidbody>().velocity.y < -6f) {
                        this.GetComponent<Rigidbody>().velocity = new Vector3(this.GetComponent<Rigidbody>().velocity.x, -6f, this.GetComponent<Rigidbody>().velocity.z);
                        Ach_Umbrella += 0.02f;
                        if(Ach_Umbrella >= 5f) GS.PS.AchProg("Ach_Airborne", -1);
                    } else {
                        Ach_Umbrella = 0f;
                    }
                    break;
                case 88: case 89: case 90:
                    float AmountToFix = 0f;
                    float Uses = 1f;
                    string SoundToPlay = "";
                    string AnimationToPlay = "";
                    if (Inventory[CurrentItemHeld].GetInt(JType.ID) == 88) {
                        AmountToFix = 50f;
                        Uses = 100f;
                        SoundToPlay = "Ducktape";
                        AnimationToPlay = "DuckTape";
                    } else if (Inventory[CurrentItemHeld].GetInt(JType.ID) == 89) {
                        AmountToFix = 100f;
                        Uses = 33f;
                        SoundToPlay = "BlowTorch";
                        AnimationToPlay = "BlowTorch";
                    } else if (Inventory[CurrentItemHeld].GetInt(JType.ID) == 90) {
                        AmountToFix = 5f;
                        Uses = 0f;
                        SoundToPlay = "Ducktape";
                        AnimationToPlay = "Wrench";
                    }
                    if (InteractedGameobject != null) {
                        if (InteractedGameobject.tag == "Item") {
                            if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f && InteractedGameobject.GetComponent<ItemScript>().Variables.GetFloat(JType.VariableA) < 100f && InteractedGameobject.GetComponent<ItemScript>().CanBeFixed == true) {
                                CantUseItem = 0.5f;
                                CantSwitchItem = 0.5f;
                                ItemsShown.GetComponent<Animator>().Play(PlayItemAnim(AnimationToPlay, Inventory[CurrentItemHeld].GetInt(JType.ID), AnimationAddition), 0, 0f);
                                InteractedGameobject.GetComponent<ItemScript>().Variables.SetFloat(JType.VariableA, Mathf.Clamp(InteractedGameobject.GetComponent<ItemScript>().Variables.GetFloat(JType.VariableA) + AmountToFix, 0f, 100f) );//InteractedGameobject.GetComponent<ItemScript>().Variables.y = Mathf.Clamp(InteractedGameobject.GetComponent<ItemScript>().Variables.y + AmountToFix, 0f, 100f);
                                if (SoundToPlay != "") {
                                    GameObject RepairEffect = Instantiate(EffectPrefab) as GameObject;
                                    RepairEffect.transform.position = InteractedGameobject.transform.position;
                                    RepairEffect.transform.LookAt(RepairEffect.transform.position + Vector3.up * 1f);
                                    RepairEffect.GetComponent<EffectScript>().EffectName = SoundToPlay;
                                }
                                if (Uses == 100f) {
                                    InvGet(CurrentItemHeld, 1);
                                } else if (Uses != 0f) {
                                    //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-" + Uses.ToString());//Inventory[CurrentItemHeld].y -= Uses;
                                    Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -Uses, Maths.Add);
                                    if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) - Uses <= 0f) {
                                        InvGet(CurrentItemHeld, 1);
                                    }
                                }
                            }
                        }
                    }
                    break;
                case 91:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        CantUseItem = 2f;
                        CantSwitchItem = 2f;
                        GameObject Flash = Instantiate(EffectPrefab) as GameObject;
                        Flash.transform.position = this.transform.position;
                        Flash.transform.rotation = LookDir.rotation;
                        Flash.GetComponent<EffectScript>().EffectName = "Flash";
                        ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Pullup", 91, AnimationAddition), 0, 0f);
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-1");//Inventory[CurrentItemHeld].y -= 1f;
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -1, Maths.Add);
                        if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                            InvGet(CurrentItemHeld, 1);
                        }
                    }
                    break;
                case 92:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f) {
                        ZoomValues[0] = 10f;
                        ZoomValues[3] = 0.03f;
                    }
                    break;
                case 93:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        CantUseItem = 1f;
                        CantSwitchItem = 1f;
                        GameObject Ring = Instantiate(EffectPrefab) as GameObject;
                        Ring.transform.position = this.transform.position;
                        Ring.GetComponent<EffectScript>().EffectName = "Cowbell";
                        ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Ring", 93, AnimationAddition), 0, 0f);
                    }
                    break;
                case 95:
                    if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                        InvGet(CurrentItemHeld, 1);
                        GS.Mess(GS.SetString("Your shield broke!", "Tarcza się popsuła!"), "ItemBroke");
                    }
                    break;
                case 96:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        InBox = true;
                        ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("SwitchItem", 96, AnimationAddition), 0, 0f);
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-0.1");//Inventory[CurrentItemHeld].y -= 0.1f;
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -.1f, Maths.Add);
                        CantUseItem = 0.5f;
                        CantSwitchItem = 0.5f;
                        if (this.GetComponent<Rigidbody>().velocity.magnitude > 0.01f) {
                            //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-1");//Inventory[CurrentItemHeld].y -= 1f;
                            Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -1, Maths.Add);
                        }
                    }
                    if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                        InvGet(CurrentItemHeld, 1);
                        GS.Mess(GS.SetString("The cardboard box broke!", "Karton się popsuł!"), "ItemBroke");
                    }
                    break;
                case 97:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f && InteractedGameobject != null) {
                        Transform picked = null;
                        bool success = false;

                        if (InteractedGameobject.TryGetComponent<Interactions>(out Interactions inter)) {
                            if (inter.CanBePicklocked) {
                                picked = InteractedGameobject.transform.parent;
                            }
                        }

                        if (picked != null) {
                            CantUseItem = 1f;
                            CantSwitchItem = 1f;

                            switch (Random.Range(0, 5)) {
                                case 0: case 1:
                                    success = true;
                                    break;
                                case 2:
                                    InvGet(CurrentItemHeld, 1);
                                    MainCanvas.Flash(new Color32(255, 255, 255, 75), new float[]{0.5f, 0.5f});
                                    GS.Mess(GS.SetString("Lockpick broke!", "Wytrych się złamał!"), "ItemBroke");
                                    ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("LockpickFail", 97, AnimationAddition), 0, 0f);
                                    break;
                                default:
                                    GS.Mess(GS.SetString("Nothing...", "Nic..."));
                                    ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Lockpick", 97, AnimationAddition), 0, 0f);
                                    break;
                            };
                        }

                        if (success) {
                            RS.SetScore(JType.RoundScore_Stats_PickedLocks, "/+1");

                            GameObject Ring = Instantiate(EffectPrefab) as GameObject;
                            Ring.transform.position = this.transform.position;
                            Ring.GetComponent<EffectScript>().EffectName = "Unpin";
                            MainCanvas.Flash(new Color32(255, 255, 255, 75), new float[]{0.02f, 0.02f});
                            ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Lockpick", 97, AnimationAddition), 0, 0f);

                            if (picked.TryGetComponent<InteractableScript>(out InteractableScript interactable)) {
                                if (interactable.Variables.GetInt(JType.ID) == 1) {
                                    GS.Mess(GS.SetString("Barrel has been opened", "Beczka została otwarta"), "Good");
                                    interactable.Interaction("Break", 9999f);
                                } else if (interactable.Variables.GetInt(JType.ID) == 3) {
                                    GS.Mess(GS.SetString("Door has been opened", "Drzwi zostały otwarte"), "Good");
                                    interactable.Variables.SetInt(JType.Interactable_Type, 0);
                                }
                            } else if (picked.TryGetComponent<ChestScript>(out ChestScript chest)) {
                                GS.Mess(GS.SetString(chest.Name[0] + " has been opened", "Otwarto " + chest.Name[1]), "Good");
                                chest.Unlock(this);
                            }
                            
                        }
                        
                    }
                    break;
                case 98: case 178:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Wipe", currID, AnimationAddition), 0, 0f);
                        CantUseItem = 1f;
                        CantSwitchItem = 1f;

                        switch (currID) {
                            case 98:
                                if (Bleeding > 0f)
                                    Bleeding -= 5f;
                                if (Wet > 0f)
                                    Wet -= 25f;
                                if (Radioactivity > 0f)
                                    Radioactivity -= 5f;
                                break;
                            case 178:
                                if (Dirty > 0f)
                                    Dirty -= 25f;
                                break;
                        }
                        
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-10");//Inventory[CurrentItemHeld].y -= 10f;
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -10, Maths.Add);
                        if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                            InvGet(CurrentItemHeld, 1);
                            GS.Mess(currID switch {
                                178 => GS.SetString("The soap got used up!", "Mydełko się zużyło!"),
                                _ => GS.SetString("The towel got too dirty!", "Ręcznik stał się zbyt brudny!")
                            }, "Error");
                        }
                    }
                    break;
                case 99:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        bool SeenSomething = false;
                        CantUseItem = 0.5f;
                        CantSwitchItem = 0.5f;

                        foreach (DiscoveryScript FoundDisc in RoundScript.CachedDiscoveries) {
                            if (FoundDisc.Found(false))
                                SeenSomething = true;
                        }

                        if (SeenSomething == true) {
                            GS.Mess(GS.SetString("You found some new places", "Poznałeś kilka nowych miejsc"), "Draw");
                            //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-1");//Inventory[CurrentItemHeld].y -= 1f;
                            Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -1, Maths.Add);
                            if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                                InvGet(CurrentItemHeld, 1);
                            }
                        } else {
                            GS.Mess(GS.SetString("You've already found everything on the map!", "Już poznałeś wszystko z mapy!"), "Error");
                        }

                    }
                    break;
                case 107:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f && BrokenBone != 0) {
                        BrokenBone = 0;
                        CantUseItem = 0.5f;
                        CantSwitchItem = 0.5f;
                        GameObject Ring = Instantiate(EffectPrefab) as GameObject;
                        Ring.transform.position = this.transform.position;
                        Ring.GetComponent<EffectScript>().EffectName = "Zip";
                        InvGet(CurrentItemHeld, 1);
                        MainCanvas.Flash(new Color32(255, 255, 255, 75), new float[]{0.5f, 0.5f});
                        GS.Mess(GS.SetString("Your bones are no longer broken!", "Twoje kości nie są już połamane!"), "Good");
                        ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Bandage", 107));
                    }
                    break;
                case 109: case 190:
                    string outOfMessage = GS.SetString("Out of fuel!", "Koniec paliwa!");
                    float cooldown = .1f;
                    string attackType = "FlameThrower";
                    string animationType = "Pullup";
                    float animationTime = .9f;

                    switch (currID) {
                        case 190:
                            cooldown = .1f;
                            attackType = "Prod";
                            outOfMessage = GS.SetString("Out of battery!", "Konie baterii!");
                            animationType = "Taser";
                            animationTime = 0f;
                            break;
                    }

                    if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                        InvGet(CurrentItemHeld, 1);
                        GS.Mess(outOfMessage, "Error");
                    }

                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        CantUseItem = cooldown;
                        CantSwitchItem = cooldown;
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-1"); //Inventory[CurrentItemHeld].y -= 1f;
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -1, Maths.Add);
                        RS.Attack(new string[]{attackType, "Inventory" + CurrentItemHeld}, LookDir.position, LookDir.forward, this.gameObject, SlimEnd);
                        ItemsShown.GetComponent<Animator>().Play(PlayItemAnim(animationType, currID, AnimationAddition), 0, animationTime);
                    }
                    break;
                case 111:
                    if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                        InvGet(CurrentItemHeld, 1);
                    }
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        CantUseItem = 1f;
                        CantSwitchItem = 1f;
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-1"); //Inventory[CurrentItemHeld].y -= 1f;
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -1, Maths.Add);
                        RS.Attack(new string[]{"GrenadeLauncher", "Inventory" + CurrentItemHeld}, LookDir.position, LookDir.forward, this.gameObject, SlimEnd);
                        if(Inventory[CurrentItemHeld].GetFloat(JType.VariableA) > 0f) ItemsShown.GetComponent<Animator>().Play("M97-Shoot", 0, 0f);
                        else ItemsShown.GetComponent<Animator>().Play("M97-LastShot", 0, 0f);
                    }
                    break;
                case 112:
                    if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                        InvGet(CurrentItemHeld, 1);
                    }

                    if (GS.ReceiveButtonPress("AltAction", "Hold") > 0f) {
                        if (IsReloading <= 0f) {
                            ZoomValues[0] = 30f;
                            ZoomValues[3] = 0.03f;
                            if (ItemsShown.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName(PlayItemAnim("Idle", 112, AnimationAddition)) && ItemsShown.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).normalizedTime > 0.01f) {
                                ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Idle", 112, AnimationAddition), 0, 0f);
                            }
                        }
                    }
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        CantUseItem = 2f;
                        CantSwitchItem = 2f;
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-1"); //Inventory[CurrentItemHeld].y -= 1f;
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -1, Maths.Add);
                        RS.Attack(new string[]{"Arrow", "Inventory" + CurrentItemHeld}, LookDir.position, LookDir.forward, this.gameObject, SlimEnd);
                        
                        if(Inventory[CurrentItemHeld].GetFloat(JType.VariableA) > 0f) 
                            ItemsShown.GetComponent<Animator>().Play("Crossbow-Shoot", 0, 0f);
                        else
                            ItemsShown.GetComponent<Animator>().Play("Crossbow-LastShot", 0, 0f);
                    }
                    break;
                case 30: case 33: case 37: case 39: case 63:
                            
                        /*int[] LoadVariables = new int[] { 0, 0 };
                        if (Inventory[CurrentItemHeld].GetInt(JType.ID) == 30) {
                            LoadVariables = new int[] { 4, 16 };
                        } else if (Inventory[CurrentItemHeld].GetInt(JType.ID) == 37 || Inventory[CurrentItemHeld].GetInt(JType.ID) == 39) {
                            LoadVariables = new int[] { 15, 60 };
                        }

                        if (GS.ReceiveButtonPress("Reload", "Hold") > 0f && CantUseItem <= 0f && Inventory[CurrentItemHeld].GetFloat(JType.VariableA) < LoadVariables[1]) {
                            int[] ToLoad = new int[] { LoadVariables[0], 0 };
                            if (ToLoad[0] + Inventory[CurrentItemHeld].GetFloat(JType.VariableA) > LoadVariables[1]) {
                                ToLoad[0] -= (int)(ToLoad[0] + Inventory[CurrentItemHeld].GetFloat(JType.VariableA)) - LoadVariables[1];
                            }
                            for (int CheckInv = 0; CheckInv < MaxInventorySlots; CheckInv++) {
                                if (Inventory[CurrentItemHeld].GetInt(JType.ID) == 33 && Inventory[CurrentItemHeld].GetFloat(JType.VariableA) >= ToLoad[0]) {
                                    ToLoad[1] = ToLoad[0];
                                    //Inventory[CheckInv] = GS.SetSemiClass(Inventory[CheckInv], "va", "/+-" + ToLoad[0].ToString());//Inventory[CheckInv].y -= ToLoad[0];
                                    Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -ToLoad[0], Maths.Add);
                                    if (Inventory[CheckInv].GetInt(JType.ID) == 33 && Inventory[CheckInv].GetFloat(JType.VariableA) <= 0) {
                                        InvGet(CheckInv, 1);
                                    }
                                break;
                                } else if (Inventory[CheckInv].GetInt(JType.ID) == 33 && Inventory[CheckInv].GetFloat(JType.VariableA) < ToLoad[0]) {
                                    ToLoad[1] = (int)Inventory[CurrentItemHeld].GetFloat(JType.VariableA);
                                    InvGet(CheckInv, 1); //Inventory[CheckInv] = "";
                                break;
                                }
                            }
                            if (ToLoad[1] > 0) {
                                //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+" + ToLoad[1].ToString());//Inventory[CurrentItemHeld].y += ToLoad[1];
                                Inventory[CurrentItemHeld].SetFloat(JType.VariableA, ToLoad[1], Maths.Add);
                                CantUseItem = 3f;
                                CantSwitchItem = 3f;
                                BulletLoad = ToLoad[1];
                                ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Idle", Inventory[CurrentItemHeld].GetInt(JType.ID), AnimationAddition), 0, 0f);
                                PlaySoundBank("Reloading", 1, 1f, 0f, "Override");
                            } else {
                                CantUseItem = 0.5f;
                                GS.Mess(GS.SetString("You need ammo pack!", "Potrzebujesz paczki z amunicją!"), "Error");
                            }
                        } else if (Input.GetButton("Reload") && CantUseItem <= 0f && Inventory[CurrentItemHeld].GetFloat(JType.VariableA) < LoadVariables[1]) {
                            CantUseItem = 0.5f;
                            GS.Mess(GS.SetString("You can't load more!", "Nie możesz więcej ładować!"), "Error");
                        }

                        if (BulletLoad > 0) {
                            if (ItemsShown.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName(PlayItemAnim("Reload", Inventory[CurrentItemHeld].GetInt(JType.ID), AnimationAddition)) && ItemsShown.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).normalizedTime > 0.2f) {
                                ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Reload", Inventory[CurrentItemHeld].GetInt(JType.ID), AnimationAddition), 0, 0.15f);
                                CantUseItem = 2f;
                                CantSwitchItem = 2f;
                                PlaySoundBank("GunEmpty", 1);
                                BulletLoad -= 1;
                            }
                        }*/

                    break;
                case 124:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        CantUseItem = 1f;
                        CantSwitchItem = 1f;

                        if (IsCasual)
                            Adrenaline += 5f;
                        else
                            Energy[0] = Energy[1];

                        ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Puffer", 124, AnimationAddition), 0, 0f);
                        GameObject Ring = Instantiate(EffectPrefab) as GameObject;
                        Ring.transform.position = this.transform.position;
                        Ring.GetComponent<EffectScript>().EffectName = "Puffer";
                        MainCanvas.Flash(new Color32(200, 225, 255, 128), new float[]{0.5f, 0.5f});
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-10");//Inventory[CurrentItemHeld].y -= 10f;
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -10, Maths.Add);
                        if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                            InvGet(CurrentItemHeld, 1); //Inventory[CurrentItemHeld] = "";
                        }
                    }
                    break;
                case 127:
                    //Inventory[CurrentItemHeld] = Inventory[CurrentItemHeld], "va", (Mathf.Clamp( Inventory[CurrentItemHeld].GetFloat(JType.VariableA) - 0.1f, 0f, 100f )).ToString(CultureInfo.InvariantCulture) );//Inventory[CurrentItemHeld].y = Mathf.Clamp(Inventory[CurrentItemHeld].y - 0.1f, 0f, 100f);
                    Inventory[CurrentItemHeld].SetFloat(JType.VariableA, Mathf.Clamp( Inventory[CurrentItemHeld].GetFloat(JType.VariableA) - 0.1f, 0f, 100f ));
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        CantUseItem = 0.5f;
                        CantSwitchItem = 0.5f;
                        //Inventory[CurrentItemHeld] = Inventory[CurrentItemHeld], "va", (Mathf.Clamp( Inventory[CurrentItemHeld].GetFloat(JType.VariableA) + 10f, 0f, 100f )).ToString(CultureInfo.InvariantCulture) );//Inventory[CurrentItemHeld].y = Mathf.Clamp(Inventory[CurrentItemHeld].y + 10f, 0f, 100f);
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, Mathf.Clamp( Inventory[CurrentItemHeld].GetFloat(JType.VariableA) + 10f, 0f, 100f ));
                        ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Pullup", 127, AnimationAddition), 0, 0.8f);
                        GameObject Ring = Instantiate(EffectPrefab) as GameObject;
                        Ring.transform.position = this.transform.position;
                        Ring.GetComponent<EffectScript>().EffectName = "Crank";
                    }
                    break;
                case 128:
                    if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                        InvGet(CurrentItemHeld, 1); //Inventory[CurrentItemHeld] = "";
                    }
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        CantUseItem = 0.1f;
                        CantSwitchItem = 0.1f;
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-5"); //Inventory[CurrentItemHeld].y -= 5f;
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -5f, Maths.Add);
                        //GameObject SpawnAttack = Instantiate(AttackPrefab) as GameObject;
                        //SpawnAttack.transform.position = LookDir.position;
                        //SpawnAttack.transform.eulerAngles = LookDir.eulerAngles;
                        //SpawnAttack.GetComponent<AttackScript>().GunName = "FireExtinguisher";
                        //SpawnAttack.GetComponent<AttackScript>().Attacker = this.gameObject;
                        //SpawnAttack.GetComponent<AttackScript>().WchichItemWasHeld = CurrentItemHeld;
                        //SpawnAttack.GetComponent<AttackScript>().Slimend = SlimEnd;
                        RS.Attack(new string[]{"FireExtinguisher", "Inventory" + CurrentItemHeld}, LookDir.position, LookDir.forward, this.gameObject, SlimEnd);
                        ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Pullup", 128, AnimationAddition), 0, 0.5f);
                        Pushback_Force = LookDir.forward * -4f;
                        Pushback_Return = Vector2.one;
                        Fire = Mathf.Clamp(Fire - 5f, 0f, 100f);
                        if (this.transform.position.y > lastGroundY+10f) GS.PS.AchProg("Ach_RocketMan", -1);
                    }
                    break;
                case 129:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        if (IsFishing == false) {
                            CantUseItem = 1f;
                            CantSwitchItem = 1f;
                            IsFishing = true;
                            FishingRodBait.transform.position += LookDir.forward * 1.25f;
                            FishingRodBait.GetComponent<Rigidbody>().velocity = LookDir.forward * 10f;
                            ItemsShown.GetComponent<Animator>().Play("FishingRod-Throw", 0, 0f);
                            GameObject Ring = Instantiate(EffectPrefab) as GameObject;
                            Ring.transform.position = this.transform.position;
                            Ring.GetComponent<EffectScript>().EffectName = "Swing";
                        } else {
                            CantUseItem = 1f;
                            CantSwitchItem = 1f;
                            IsFishing = false;
                            ItemsShown.GetComponent<Animator>().Play("FishingRod-Pull", 0, 0f);
                            GameObject Ring = Instantiate(EffectPrefab) as GameObject;
                            Ring.transform.position = this.transform.position;
                            Ring.GetComponent<EffectScript>().EffectName = "Crank";
                        }
                    }
                    break;
                case 130:
                    if (Scanner != null) {
                        if (GS.ReceiveButtonPress("Action", "Hold") > 0f) {
                            if (Scanner.transform.GetChild(0).GetChild(0).localScale == Vector3.zero) {
                                MainCanvas.PlaySoundBank("S_NVON");
                            }
                            Scanner.transform.GetChild(0).GetChild(0).localScale = Vector3.one;
                            Scanner.transform.GetChild(0).GetChild(1).localScale = Vector3.zero;
                            Scanner.transform.GetChild(1).GetComponent<Camera>().backgroundColor = MainCamera.GetComponent<Camera>().backgroundColor;
                            ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Idle", 130, AnimationAddition), 0, 0f);
                            ZoomValues[0] = 15f;
                            ZoomValues[3] = 0.03f;
                            if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) > 0f) {
                                //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-0.02");//Inventory[CurrentItemHeld].y -= 0.02f;
                                Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -.02f, Maths.Add);
                            } else {
                                InvGet(CurrentItemHeld, 1); //Inventory[CurrentItemHeld] = "";
                            }

                            // Scanning
                            if(scanBuffer <= 0f){
                                scanBuffer = 1f;
                                scans = new ();

                                foreach (Transform ClearScans in Scanner.transform.GetChild(1)) {
                                    Destroy(ClearScans.gameObject);
                                }

                                if (Inventory[CurrentItemHeld].GetInt(JType.Item_ScanOption) == 0) {
                                    // Items
                                    Scanner.transform.GetChild(0).GetChild(0).GetChild(1).GetComponent<Text>().text = "ItemScan-" + LookDir.transform.eulerAngles.x + ";" + LookDir.transform.eulerAngles.y;
                                    foreach (GameObject ScanItem in GameObject.FindGameObjectsWithTag("Item")) {
                                        if (Vector3.Distance(this.transform.position, ScanItem.transform.position) < 200f) {
                                            scans.Add(ScanItem);
                                        }
                                    }
                                } else if (Inventory[CurrentItemHeld].GetInt(JType.Item_ScanOption) == 1) {
                                    // Mobs
                                    Scanner.transform.GetChild(0).GetChild(0).GetChild(1).GetComponent<Text>().text = "PulseScan-" + LookDir.transform.eulerAngles.x + ";" + LookDir.transform.eulerAngles.y;
                                    foreach (GameObject ScanItem in GameObject.FindGameObjectsWithTag("Mob")) {
                                        if (Vector3.Distance(this.transform.position, ScanItem.transform.position) < 200f) {
                                            scans.Add(ScanItem);
                                        }
                                    }
                                    foreach (GameObject ScanItem in GameObject.FindGameObjectsWithTag("MobPH"))
                                        scans.Add(ScanItem);
                                } else if (Inventory[CurrentItemHeld].GetInt(JType.Item_ScanOption) == 2) {
                                    // Interactables
                                    Scanner.transform.GetChild(0).GetChild(0).GetChild(1).GetComponent<Text>().text = "UtilityScan-" + LookDir.transform.eulerAngles.x + ";" + LookDir.transform.eulerAngles.y;
                                    foreach (GameObject ScanItem in GameObject.FindGameObjectsWithTag("Interactable")) {
                                        if (Vector3.Distance(this.transform.position, ScanItem.transform.position) < 200f && ((int)ScanItem.GetComponent<InteractableScript>().Variables.GetInt(JType.ID) == 1 || (int)ScanItem.GetComponent<InteractableScript>().Variables.GetInt(JType.ID) == 4)) {
                                            scans.Add(ScanItem);
                                        }
                                    }
                                } else if (Inventory[CurrentItemHeld].GetInt(JType.Item_ScanOption) == 3) {
                                    // Exit
                                    Scanner.transform.GetChild(0).GetChild(0).GetChild(1).GetComponent<Text>().text = "ExitScan-" + LookDir.transform.eulerAngles.x + ";" + LookDir.transform.eulerAngles.y;
                                    foreach (GameObject ScanItem in GameObject.FindGameObjectsWithTag("Interactable"))
                                        if ((int)ScanItem.GetComponent<InteractableScript>().Variables.GetInt(JType.ID) == 2)
                                            scans.Add(ScanItem);
                                } else if (Inventory[CurrentItemHeld].GetInt(JType.Item_ScanOption) == 4) {
                                    // Chest
                                    Scanner.transform.GetChild(0).GetChild(0).GetChild(1).GetComponent<Text>().text = "ChestScan-" + LookDir.transform.eulerAngles.x + ";" + LookDir.transform.eulerAngles.y;
                                    foreach (GameObject ScanItem in GameObject.FindGameObjectsWithTag("Chest"))
                                        if ((int)ScanItem.GetComponent<ChestScript>().State == 0 && Vector3.Distance(this.transform.position, ScanItem.transform.position) < 200f)
                                            scans.Add(ScanItem);
                                } else if (Inventory[CurrentItemHeld].GetInt(JType.Item_ScanOption) == 5) {
                                    // Plant
                                    Scanner.transform.GetChild(0).GetChild(0).GetChild(1).GetComponent<Text>().text = "PlantScan-" + LookDir.transform.eulerAngles.x + ";" + LookDir.transform.eulerAngles.y;
                                    foreach (GameObject ScanItem in GameObject.FindGameObjectsWithTag("Plant"))
                                        if (Vector3.Distance(this.transform.position, ScanItem.transform.position) < 200f)
                                            scans.Add(ScanItem);
                                }

                                // TODO: add plant and chest scans

                                for (int spawnScan = 0; spawnScan < scans.Count; spawnScan++) {
                                    GameObject CreateScan = Instantiate(ScannersScan) as GameObject;
                                    CreateScan.transform.position = Scanner.transform.GetChild(1).position;
                                    CreateScan.transform.SetParent(Scanner.transform.GetChild(1));
                                }

                            } else {

                                scanBuffer -= 0.02f;

                                for (int updateScan = 0; updateScan < scans.Count; updateScan++) if (scans[updateScan]) {
                                    Transform getScan = Scanner.transform.GetChild(1).GetChild(updateScan);
                                    getScan.LookAt(scans[updateScan].transform.position);
                                    getScan.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, Mathf.Clamp((15f - Quaternion.Angle(Scanner.transform.GetChild(1).rotation, getScan.transform.rotation)) / 15f, 0f, 1f));
                                    getScan.Rotate(new Vector3(0f, 0f, Random.Range(0f, 360f)));
                                }

                            }
                            
                        } else {
                            Scanner.transform.GetChild(0).GetChild(0).localScale = Vector3.zero;
                            Scanner.transform.GetChild(0).GetChild(1).localScale = Vector3.one;
                            // ClearScans
                            if (scans != null && scans.Count > 0){
                                foreach (Transform ClearScans in Scanner.transform.GetChild(1)) {
                                    Destroy(ClearScans.gameObject);
                                }
                                scans = new List<GameObject>();
                            }
                        }
                        if (GS.ReceiveButtonPress("AltAction", "Hold") > 0f && CantUseItem <= 0f) {
                            CantUseItem = 0.5f;
                            CantSwitchItem = 0.5f;
                            MainCanvas.PlaySoundBank("S_NVON");
                            Inventory[CurrentItemHeld].SetInt(JType.Item_ScanOption, (Inventory[CurrentItemHeld].GetInt(JType.Item_ScanOption) + 1) % 6);
                            scanBuffer = 0f;
                        }
                    }
                    break;
                case 139:
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f && Inventory[CurrentItemHeld].GetFloat(JType.VariableA) > 0f) {
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-1"); //Inventory[CurrentItemHeld].y -= 1f;
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -1, Maths.Add);
                        //GameObject SpawnAttack = Instantiate(AttackPrefab) as GameObject;
                        //SpawnAttack.transform.position = LookDir.position;
                        //SpawnAttack.transform.eulerAngles = LookDir.eulerAngles;   
                        //SpawnAttack.GetComponent<AttackScript>().Attacker = this.gameObject;
                        //SpawnAttack.GetComponent<AttackScript>().WchichItemWasHeld = CurrentItemHeld;
                        //SpawnAttack.GetComponent<AttackScript>().Slimend = SlimEnd;
                        //SpawnAttack.GetComponent<AttackScript>().GunName = "Bazooka";
                        //SpawnAttack.GetComponent<AttackScript>().SpecialGunSpread = 3f;
                        RS.Attack(new string[]{"Bazooka", "Inventory" + CurrentItemHeld, "GunSpread3"}, LookDir.position, LookDir.forward, this.gameObject, SlimEnd);
                        if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) > 0f) {
                            CantUseItem = 2f;
                            CantSwitchItem = 2f;
                            ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Shoot", 139, AnimationAddition), 0, 0f);
                            PlaySoundBank("BazookaReload", 1, 1f);
                        } else {
                            InvGet(CurrentItemHeld, 1); //Inventory[CurrentItemHeld] = "id";
                            CantUseItem = 2f;
                            CantSwitchItem = 2f;
                            ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Shoot", 139, AnimationAddition), 0, 0f);
                            PlaySoundBank("Bazooka", 1, 1f);
                        }
                    }
                    break;
                case 148: case 149: case 150: case 151:
                    if(GS.ReceiveButtonPress("Reload", "Hold") > 0f && CantUseItem <= 0f){
                        rotBuild += 45f;
                        CantUseItem = 0.2f;
                    }

                    string[] styles = {};
                    switch(currID){
                        case 149:
                            styles = new[]{"WoodenWall", "WoodenFloor", "WoodenRamp"};
                            maxBuildAngle = 180f;
                            plant = false;
                            break;
                        case 151:
                            styles = new[]{"MetalWall", "MetalFloor", "MetalRamp"};
                            maxBuildAngle = 180f;
                            plant = false;
                            break;
                        default:
                            currBuild = GS.ItemCache[currID].getNameEng();
                            plant = true;
                            maxBuildAngle = 10f;
                            break;
                    }
                    if(styles.Length > 0){
                        if(styleBuild > styles.Length) styleBuild = 0;
                        currBuild = styles[styleBuild];
                        if(GS.ReceiveButtonPress("AltAction", "Hold") > 0f && CantUseItem <= 0f){
                            styleBuild = (styleBuild+1) % styles.Length;
                            CantUseItem = 0.5f;
                        }
                    }
                    break;
                case 177:
                    if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f) {
                        InvGet(CurrentItemHeld, 1);
                    }
                    if (IsSwimming && GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        CantUseItem = 0.1f;
                        CantSwitchItem = 0.1f;
                        //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-0.01");
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -.01f, Maths.Add);
                        Pushback_Force = LookDir.forward * 10f;
                        Pushback_Return = new (.1f, .2f);
                    }
                    break;
                case 176:
                    bool hasWater = false;
                    if (Physics.Raycast(LookDir.position, LookDir.forward, out RaycastHit checkWaterHit, 4f))
                        hasWater = checkWaterHit.collider.gameObject.layer is 4 or 16;
                    
                    if (GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f) {
                        if (hasWater || IsSwimming) {
                            CantUseItem = 2f;
                            CantSwitchItem = 2f;
                            ItemsShown.GetComponent<Animator>().Play(PlayItemAnim("Filter", 176, AnimationAddition), 0, 0f);

                            EffectScript waterSplash = GameObject.Instantiate(EffectPrefab).GetComponent<EffectScript>();
                            waterSplash.EffectName = "BullethitWater";
                            waterSplash.transform.position = checkWaterHit.point;                            
                        } else {
                            CantUseItem = .5f;
                            GS.Mess(GS.SetString("Aim at a water body!", "Celuj w zbiornik wodny!"), "Error");
                        }
                    }

                    if (AnimationEvent.ReadMessage == "WaterFilter") {
                        AnimationEvent.ReadMessage = "";
                        Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -10f, Maths.Add);

                        InvGet(new JClass(new JEntry[]{
                            new JInt(JType.ID, 17),
                            new JInt(JType.Item_StackQuantity, 1)
                        }), 0);
                        GS.Mess(GS.SetString("Bottle of water acquired", "Nabyto butelkę wody"), "Good");

                        if (Inventory[CurrentItemHeld].GetFloat(JType.VariableA) <= 0f)
                            InvGet(CurrentItemHeld, 1);
                    }
                    break;
                default:
                    break;
            }
            // Specifics for held items


    }

    public void EquipmentFunctions(){

            // Scan equipment
            int MIStoset = 4;
            if (GS.GameModePrefab.x == 1) {
                MIStoset = 6;
            }
            float Healthtoset = 100f;
            float SpeedMultip = 7f;
            Vector2 JumpMultip = new (10f, -10f);
            float SwimMultip = 7f;
            bool SetST = false;
            bool SetNV = false;
            bool SetHZ = false;
            int MoveDownPos = -1;
            for (int ScanEq = 0; ScanEq < 4; ScanEq ++) {
                if (MoveDownPos != -1 && Equipment[ScanEq].GetInt(JType.ID) != 0) {
                    Equipment[MoveDownPos] = Equipment[ScanEq];
                    Equipment[ScanEq] = new (0, JTemplate.JustID);
                    ScanEq = MoveDownPos;
                    MoveDownPos = -1;
                }
                if (Equipment[ScanEq].GetInt(JType.ID) == 0) {
                    MoveDownPos = ScanEq;
                } else if (Equipment[ScanEq].GetInt(JType.ID) == 45) {
                    MIStoset += 1;
                } else if (Equipment[ScanEq].GetInt(JType.ID) == 46) {
                    MIStoset += 2;
                } else if (Equipment[ScanEq].GetInt(JType.ID) == 47) {
                    MIStoset += 4;
                } else if (Equipment[ScanEq].GetInt(JType.ID) == 48) {
                    Healthtoset = 175f;
                } else if (Equipment[ScanEq].GetInt(JType.ID) == 49) {
                    Healthtoset = 250f;
                    MIStoset += 4;
                    SpeedMultip -= 3f;
                } else if (Equipment[ScanEq].GetInt(JType.ID) == 51) {
                    SpeedMultip += 3f;
                } else if (Equipment[ScanEq].GetInt(JType.ID) == 53) {
                    if (Equipment[ScanEq].GetInt(JType.Item_NightVision) != 1){//(int)Equipment[ScanEq].z == 0) {
                        SetNV = false;
                    } else {
                        SetNV = true;
                        //Equipment[ScanEq] = GS.SetSemiClass(Equipment[ScanEq], "va", "/+-0.011");//Equipment[ScanEq].y -= 0.04f;
                        Equipment[ScanEq].SetFloat(JType.VariableA, -.011f, Maths.Add);
                    }
                    if (Equipment[ScanEq].GetFloat(JType.VariableA) <= 0f) {
                        SetNV = false;
                        Equipment[ScanEq] = new (0, JTemplate.JustID);
                    }
                } else if (Equipment[ScanEq].GetInt(JType.ID) == 86) {
                    SetHZ = true;
                    if (Equipment[ScanEq].GetFloat(JType.VariableA) > 0f) {
                        if(MicroSiverts[0] > 0f)
                            //Equipment[ScanEq] = GS.SetSemiClass(Equipment[ScanEq], "va", "/+-0.02" );//Equipment[ScanEq].y -= MicroSiverts[0] / 500f;
                            Equipment[ScanEq].SetFloat(JType.VariableA, -.02f, Maths.Add);
                        if (Fire > 0f) {
                            //Equipment[ScanEq] = GS.SetSemiClass(Equipment[ScanEq], "va", "/+-" + Fire.ToString());//Equipment[ScanEq].y -= Fire;
                            Equipment[ScanEq].SetFloat(JType.VariableA, -Fire, Maths.Add);
                            Fire = 0f;
                        }
                    } else {
                        SetHZ = false;
                        Equipment[ScanEq] = new (0, JTemplate.JustID);
                    }
                } else if (Equipment[ScanEq].GetInt(JType.ID) == 94) {
                    if (GS.GameModePrefab.x == 0) {
                        if (RS.Map_Biome != null) {
                            if (RS.Map_Biome.BiomeName[0] == "Snowy Area") {
                                Coldness = Mathf.Clamp(Coldness - 0.04f, -1f, 100f);
                            } else {
                                Hot = Mathf.Clamp(Hot + 0.04f, 0f, 100f); 
                            }
                        }
                    }
                } else if (Equipment[ScanEq].GetInt(JType.ID) == 994) {
                    Healthtoset = 300f;
                    MIStoset += 6;
                    SpeedMultip += 3f;
                } else if (Equipment[ScanEq].GetInt(JType.ID) == 125) {
                    SetST = true;
                    if (Equipment[ScanEq].GetFloat(JType.VariableA) > 0f) {
                        //Equipment[ScanEq] = GS.SetSemiClass(Equipment[ScanEq], "va", "/+-0.00666");//Equipment[ScanEq].y -= 0.00666f;
                        Equipment[ScanEq].SetFloat(JType.VariableA, -.00666f, Maths.Add);
                        Oxygen[1] = 300f;
                        Oxygen[0] = Equipment[ScanEq].GetFloat(JType.VariableA) * 3f;
                    } else {
                        SetST = false;
                        Equipment[ScanEq] = new (0, JTemplate.JustID);
                    }
                } else if (Equipment[ScanEq].GetInt(JType.ID) == 126) {
                    SwimMultip += 7f;
                } else if (Equipment[ScanEq].GetInt(JType.ID) == 180) {
                    JumpMultip = new (JumpMultip.x + 6f,JumpMultip.y - 6f);
                }
            }

            MaxInventorySlots = Mathf.Clamp(MIStoset, 1, 10);
            Speed = SpeedMultip;
            SwimmingSpeed = SwimMultip;
            Jump = JumpMultip;
            if (Healthtoset != Health[1]) {
                float healthratio = Healthtoset / Health[1];
                Health[1] = Healthtoset;
                Health[0] *= healthratio;
            }

            // NV
            if (IsNV == false && SetNV == true) {
                IsNV = true;
                MainCanvas.Flash(new Color32(255, 255, 255, 128), new float[]{0.5f, 0.5f});
                MainCanvas.PlaySoundBank("S_NVON");
            } else if (IsNV == true && SetNV == false) {
                IsNV = false;
                MainCanvas.PlaySoundBank("S_NVOFF");
            }

            // HZ
            if (IsHS == false && SetHZ == true) {
                IsHS = true;
                MainCanvas.Flash(new Color32(0, 0, 0, 255), new float[]{1f, 1f});
                SetArmModel("HazmatSuit", false);
            } else if (IsHS == true && SetHZ == false) {
                IsHS = false;
                MainCanvas.Flash(new Color32(0, 0, 0, 255), new float[]{1f, 1f});
                SetArmModel(Shirt, false);
            }

            // ST
            if (IsST == false && SetST == true) {
                IsST = true;
                MainCanvas.Flash(new Color32(0, 0, 0, 255), new float[]{1f, 1f});
            } else if (IsST == true && SetST == false) {
                IsST = false;
                MainCanvas.Flash(new Color32(0, 0, 0, 255), new float[]{1f, 1f});
                Oxygen[1] = 30f;
            }

            if(!IsST && IsSwimming == true) {MainCanvas.CameraBlur = 7f;}

    }

    void BuildingFunctions(){
        bool avaBuild = true;

        if(currBuild != ""){

            if(State != 1) currBuild = "";

            // Place check
            objBuild.gameObject.SetActive(true);

            RaycastHit hitBuild;
            DestructionScript potAnchor = null;
            if(Physics.Raycast(LookDir.position, LookDir.forward, out hitBuild, Mathf.Infinity)){
                posBuild = hitBuild.point;
                if (plant) 
                    objBuild.up = hitBuild.normal; 
                else 
                    objBuild.up = Vector3.up;
                
                if (Vector3.Angle(Vector3.up, hitBuild.normal) > maxBuildAngle) 
                    avaBuild = false;

                if (Vector3.Distance(this.transform.position, hitBuild.point) > 6f) 
                    avaBuild = false;

                if (hitBuild.collider.GetComponent<DestructionScript>()) 
                    potAnchor = hitBuild.collider.GetComponent<DestructionScript>();
                else if (hitBuild.collider.gameObject.layer == 24) 
                    potAnchor = hitBuild.collider.transform.parent.GetComponent<DestructionScript>();
                
                if (hitBuild.collider.gameObject.layer is 4 or 16 || IsSwimming)
                    avaBuild = false;
            } else {
                objBuild.up = Vector3.up;
                avaBuild = false;
            }

            objBuild.position = posBuild;
            objBuild.Rotate(Vector3.up * rotBuild);

            // Create building
            if(!avaBuild) buildMat.color = new Color32(100, 0, 0, 255);
            else buildMat.color = new Color32(0, 100, 0, 255);

            if(objBuild.GetChild(0).name != currBuild || !objBuild.GetChild(0).gameObject.activeInHierarchy){
                int thir = -1;
                for(int setBuild = 0; setBuild <= objBuild.childCount; setBuild++) 
                    if (setBuild == objBuild.childCount) {
                        if(thir == -1) Debug.LogError("No building of name " + currBuild + " has been found!");
                        else objBuild.GetChild(thir).SetSiblingIndex(0);
                    } else if (objBuild.GetChild(setBuild).gameObject.name == currBuild){
                        thir = setBuild;
                        if(!objBuild.GetChild(setBuild).gameObject.activeInHierarchy) objBuild.GetChild(setBuild).gameObject.SetActive(true);
                    } else {
                        if(objBuild.GetChild(setBuild).gameObject.activeInHierarchy) objBuild.GetChild(setBuild).gameObject.SetActive(false);
                    }
            }

            if(GS.ReceiveButtonPress("Action", "Hold") > 0f && CantUseItem <= 0f && avaBuild){
                for(int gp = 0; gp <= Buildings.Length; gp++) if (Buildings[gp].name == currBuild) {
                    GameObject newBuild = Instantiate(Buildings[gp]);
                    newBuild.transform.position = objBuild.GetChild(0).position;
                    newBuild.transform.eulerAngles = objBuild.GetChild(0).eulerAngles;
                    if(potAnchor && newBuild.GetComponent<DestructionScript>()) potAnchor.Anchor(newBuild.GetComponent<DestructionScript>());
                    switch(currBuild){
                        default: break;
                    }
                    break;
                }
                CantUseItem = 0.5f;
                InvGet(CurrentItemHeld, 1);
                currBuild = "";

                GS.PS.AchProg("Ach_Engineer", 0, ("vbuild_", 1));
            }
        } else {
            objBuild.gameObject.SetActive(false);
        }

    } 

    public void Buffs(string BuffsToSet){
    
        if (BuffsToSet != "") {

                string bleeding = GS.GetSemiClass(BuffsToSet, "Bl_");
                if (bleeding != "")
                    Bleeding = float.Parse(bleeding);

                string hydration = GS.GetSemiClass(BuffsToSet, "Hy_");
                if (hydration != "")
                    Hydration = float.Parse(hydration);

                string infection = GS.GetSemiClass(BuffsToSet, "In_");
                if (infection != "")
                    Infection = float.Parse(infection);

                string tiredness = GS.GetSemiClass(BuffsToSet, "Ti_");
                if (tiredness != "")
                    Tiredness = float.Parse(tiredness);
                
                string radioactivity = GS.GetSemiClass(BuffsToSet, "Ra_");
                if (radioactivity != "")
                    Radioactivity = float.Parse(radioactivity);

                string coldness = GS.GetSemiClass(BuffsToSet, "Co_");
                if (coldness != "")
                    Coldness = float.Parse(coldness);

                string adrenaline = GS.GetSemiClass(BuffsToSet, "Ad_");
                if (adrenaline != "")
                    Adrenaline = float.Parse(adrenaline);

                string drunkenness = GS.GetSemiClass(BuffsToSet, "Du_");
                if (drunkenness != "")
                    Drunkenness = float.Parse(drunkenness);

                string brokenbones = GS.GetSemiClass(BuffsToSet, "Bb_");
                if (brokenbones != "")
                    BrokenBone = int.Parse(brokenbones);

                string wet = GS.GetSemiClass(BuffsToSet, "We_");
                if (wet != "")
                    Wet = float.Parse(wet);

                string hot = GS.GetSemiClass(BuffsToSet, "Ho_");
                if (hot != "")
                    Hot = float.Parse(hot);

                string fire = GS.GetSemiClass(BuffsToSet, "Fi_");
                if (fire != "")
                    Fire = float.Parse(fire);

                string dirty = GS.GetSemiClass(BuffsToSet, "Di_");
                if (dirty != "")
                    Dirty = float.Parse(dirty);

        } else {

            string TextShortcuts = "";
            if (Bleeding > 0f) {
                if (IsCasual){
                    Hurt(Bleeding / 4f, "Bleeding", false, Vector3.zero);
                    Bleeding = 0f;
                } else {
                    Bleeding -= 0.02f;
                    Hurt(0.02f, "Bleeding", false, Vector3.zero);
                    TextShortcuts += "Bl_" + Bleeding + ";";
                }
            }
            if (Hydration > 0f) {
                Hydration -= 0.02f;
                EnergyRegen -= 0.02f;
                TextShortcuts += "Hy_" + Hydration + ";";
            }
            if (Infection > 0f) {
                Health[0] = Mathf.Clamp(Health[0], 0f, Health[1] - (Health[1] * (Infection / 100f)));
                TextShortcuts += "In_" + Infection + ";";
            }
            Tiredness = Mathf.Clamp(Tiredness, 0f, 75f);
            if (Tiredness > 0f) {
                if (IsCasual) {
                    Tiredness = 0;
                } else {
                    Energy[0] = Mathf.Clamp(Energy[0], 0f, Energy[1] - (Energy[1] * (Tiredness / 100f)));
                    TextShortcuts += "Ti_" + Tiredness + ";";
                }
            }

            if (GS.GameModePrefab.x == 0) {
                if (RS.Map_Biome != null) {
                    if (RS.Map_Biome.BiomeName[0] == "Snowy Area" && Coldness > -1f) {
                        Coldness += 0.03f;
                    }
                }
            }
            
            if (Coldness > 0f) {
                if (Coldness > 50f) {
                    Hurt(0.02f, "Cold", false, Vector3.zero);
                }
                Coldness = Mathf.Clamp(Coldness, 0f, 100f);
                Coldness -= 0.02f;
                TextShortcuts += "Co_" + Coldness + ";";
            } else if (Coldness < -1f) {
                Coldness += 0.02f;
            }
            if (Adrenaline > 0f) {
                Energy[0] = Energy[1];
                Adrenaline = Mathf.Clamp(Adrenaline, 0f, 100f);
                Adrenaline -= 0.02f;
                TextShortcuts += "Ad_" + Adrenaline + ";";
            }

            if (MicroSiverts[2] > 0f)
                MicroSiverts[2] -= Time.fixedDeltaTime;
            else
                MicroSiverts[1] = 0f;

            MicroSiverts[0] = Mathf.MoveTowards(MicroSiverts[0], MicroSiverts[1], 0.025f);
            if (IsHS == false && Radioactivity > -1f) {
                Radioactivity += MicroSiverts[0] / 50f;
            }
            for (int PickGeiger = 0; PickGeiger <= 4; PickGeiger ++) {
                if (MicroSiverts[0] > PickGeiger * 2f && MicroSiverts[0] <= (PickGeiger + 1) * 2f) {
                    if (GeigerCounter[PickGeiger].isPlaying == false) {
                        GeigerCounter[PickGeiger].Play();
                    }
                } else {
                    if (GeigerCounter[PickGeiger].isPlaying == true) {
                        GeigerCounter[PickGeiger].Stop();
                    }
                }
            }

            if (Radioactivity > 0f) {
                Radioactivity = Mathf.Clamp(Radioactivity, 0f, 100f);
                Radioactivity -= 0.02f;
                Hurt(0.001f * Radioactivity, "Radioactivity", false, Vector3.zero);
                TextShortcuts += "Ra_" + Radioactivity + ";";
            } else if (Radioactivity < -1f) {
                Radioactivity += 0.02f;
                MicroSiverts[0] = 0f;
            }
            Drunkenness = Mathf.Clamp(Drunkenness, 0f, 100f);
            if (Drunkenness > 0f) {
                Drunkenness -= 0.02f;
                if (Coldness > 0f) {
                    Coldness -= 0.06f;
                }
                TextShortcuts += "Du_" + Drunkenness + ";";
            }
            if (BrokenBone == 1) {
                if (IsCasual) BrokenBone = 0;
                TextShortcuts += "Bb_" + (int)BrokenBone + ";";
            }
            if (Dirty > 0f) {
                TextShortcuts += "Di_" + Dirty + ";";
            }

            if (RS.Weather == 4) {
                Ray CheckForRoof = new Ray(this.transform.position, Vector3.up);
                RaycastHit CheckForRoofHIT;
                if (Physics.Raycast(CheckForRoof, out CheckForRoofHIT, Mathf.Infinity)) {
                    if (Raining.GetComponent<ParticleSystem>().isPlaying == true) {
                        Raining.GetComponent<ParticleSystem>().Stop();
                    }
                } else {
                    if (Inventory[CurrentItemHeld].GetInt(JType.ID) != 85) {
                        Wet += 0.03f;
                    }
                    DropWater -= Mathf.Lerp(0.01f, 0.1f, Mathf.Clamp(QualitySettings.GetQualityLevel() / 2f, 0f, 1f));
                    if (Raining.GetComponent<ParticleSystem>().isPlaying == false) {
                        Raining.GetComponent<ParticleSystem>().Play();
                        ParticleSystem.MainModule SetCol = Raining.GetComponent<ParticleSystem>().main;
                        if (MainCamera)
                            SetCol.startColor = MainCamera.GetComponent<Camera>().backgroundColor * 0.75f;
                    }
                }
            }

            if (Wet > 0f) {
                Wet = Mathf.Clamp(Wet, 0f, 100f);
                Wet -= 0.02f;
                if (Coldness > 25f) {
                    Hurt(0.01f, "Cold", false, Vector3.zero);
                }
                TextShortcuts += "We_" + Wet + ";";
            }

            if (DropWater <= 0f) {
                DropWater = 1f;
                GameObject CreateCanvasSplash = Instantiate(GameObject.Find("MainCanvas").GetComponent<CanvasScript>().EnvSplash);
                CreateCanvasSplash.GetComponent<EnvEffectScript>().EffectName = "WaterDrop";
                CreateCanvasSplash.GetComponent<EnvEffectScript>().EffectColor = MainCamera.GetComponent<Camera>().backgroundColor;
            }

            if (GS.GameModePrefab.x == 0) {
                if (RS.Map_Biome != null) {
                    if (RS.Map_Biome.BiomeName[0] == "Desert" && RS.TimeOfDay[0] != 0 && Hot > -1f && Hydration <= 0f && Wet <= 0f) {
                        Hot += 0.03f;
                    }
                }
            }
            
            if (Hot > 0f) {
                if (Hot > 25f) {
                    Hurt(0.01f, "Hot", false, Vector3.zero);
                }
                Hot = Mathf.Clamp(Hot, 0f, 100f);
                Hot -= 0.02f;
                if (Wet > 0f) {
                    Hot -= 0.02f;
                }
                if (Hydration > 0f) {
                    Hot -= 0.02f;
                }
                TextShortcuts += "Ho_" + Hot + ";";
            } else if (Hot < -1f) {
                Hot += 0.02f;
            }

            if (Fire > 0f) {
                FireObj.GetComponent<ParticleSystem>().Play();
                if (FireObj.GetComponent<AudioSource>().isPlaying == false) {
                    FireObj.GetComponent<AudioSource>().Play();
                }

                Hurt(0.04f, "Fire", false, Vector3.zero);
                LookX += Random.Range(Fire / -10f, Fire / 10f);
                LookY += Random.Range(Fire / -10f, Fire / 10f);
                Fire = Mathf.Clamp(Fire - .04f, 0f, 100f);

                if (Wet > 0f) {
                    Fire = 0f;
                }

                if (Hydration > 0f) {
                    Fire -= Hydration;
                    Hydration = 0f;
                }

                if (Afterburner < Fire)
                    Afterburner = Fire;

                TextShortcuts += "Fi_" + Fire.ToString() + ";";
            } else {
                FireObj.GetComponent<ParticleSystem>().Stop();
                FireObj.GetComponent<AudioSource>().Stop();
            }

            if (Afterburner > 0f && (Wet > 0f || Hydration > 0f))
                Afterburner = Mathf.Clamp(Afterburner - .04f, 0f, 100f);

            // Even out cold and hot
            if (Coldness > 0f && Hot > 0f) {
                if (Coldness > Hot) {
                    Coldness -= Hot;
                    Hot = 0f;
                } else if (Hot > Coldness) {
                    Hot -= Coldness;
                    Coldness = 0f;
                } else {
                    Coldness = 0f;
                    Hot = 0f;
                }
            }

            if (Campfire > 0f) {
                Campfire -= 0.02f;
                Coldness = Mathf.Clamp(Coldness - .04f, 0f, 100f);
                Wet = Mathf.Clamp(Wet - .02f, 0f, 100f);
            }

            if(Fire > 0f && PrevWet != (int)Fire){
                PrevWet = (int)Fire;
                SetArmModel("", false);
            } else if(Wet > 0f && PrevWet != (int)(Wet / 5f)){
                PrevWet = (int)(Wet / 5f);
                SetArmModel("", false);
            } else if (Wet <= 0f && Fire <= 0f && PrevWet > 0f){
                PrevWet = 0f;
                SetArmModel("", false);
            }

            BuffsText = TextShortcuts;

        }

    }

    public void Hurt(float GotDamage, string DamageType, bool Indicate, Vector3 DamageDirection){

        if (Health[0] > 0f && RS.RoundState != "TealState" && State == 1) {
            if (DamageType == "Melee" && ItemsShown.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName(PlayItemAnim("Parry", Inventory[CurrentItemHeld].GetInt(JType.ID))) ) {
                //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-" + ParryingDamage.ToString()); //Inventory[CurrentItemHeld].y -= ParryingDamage;
                Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -ParryingDamage, Maths.Add);
                GameObject Blood = Instantiate(EffectPrefab) as GameObject;
                Blood.transform.position = this.transform.position;
                Blood.transform.Rotate(new Vector3(Random.Range(0f, 360f), Random.Range(0f, 360f), 0f));
                Blood.GetComponent<EffectScript>().EffectName = "BullethitMetal";
            } else if (Inventory[CurrentItemHeld].GetInt(JType.ID) == 95 && (DamageType == "MutantBite" || DamageType == "MutantSpit" || DamageType == "Melee" || DamageType == "Gun" || DamageType == "Explosion")) {
                int Damage = Random.Range(1, 3);
                if (DamageType == "Explosion") {
                    Damage = 100;
                }
                //Inventory[CurrentItemHeld] = GS.SetSemiClass(Inventory[CurrentItemHeld], "va", "/+-" + Damage.ToString()); //Inventory[CurrentItemHeld].y -= Damage;
                Inventory[CurrentItemHeld].SetFloat(JType.VariableA, -Damage, Maths.Add);
                GameObject Blood = Instantiate(EffectPrefab) as GameObject;
                Blood.transform.position = this.transform.position;
                Blood.transform.Rotate(new Vector3(Random.Range(0f, 360f), Random.Range(0f, 360f), 0f));
                Blood.GetComponent<EffectScript>().EffectName = "BullethitMetal";
            } else if (Inventory[CurrentItemHeld].GetInt(JType.ID) == 998 && DamageType != "Nuke" && DamageType != "Suicide") {
                GameObject Blood = Instantiate(EffectPrefab) as GameObject;
                Blood.transform.position = this.transform.position;
                Blood.transform.Rotate(new Vector3(Random.Range(0f, 360f), Random.Range(0f, 360f), 0f));
                if (Indicate == true) {
                    Blood.GetComponent<EffectScript>().EffectName = "BloodSplat";
                }
            } else {

                if (Indicate == true) {
                    if (GS.GameModePrefab.x == 1 && !MainCanvas.HintsTold.Contains("Hurt")) {
                        MainCanvas.HintsCooldown.Add("Hurt");
                    }

                    float damageBias = GotDamage / Health[0];
                    if (IsCasual) {
                        ShakeCam(damageBias / 4f, damageBias / 4f);
                    } else {
                        ShakeCam(damageBias / 2f, damageBias * damageBias / 4f);
                        RecoilCam(
                            new Vector3(Random.Range(-15f, 15f), Random.Range(-15f, 15f), Random.Range(-15f, 15f)),
                            Mathf.Max((damageBias - .5f) * 4f, 0f),
                            0f
                        );
                    }

                    MainCanvas.DamagedPosition = DamageDirection;
                    MainCanvas.DamageIndicator.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
                    MainCanvas.Flash(new Color32(255, 0, 0, 75), new float[]{0.25f, 0.25f});
                    MainCanvas.CameraBlur = GotDamage / (Health[1] / 2f);
                    GameObject Blood = Instantiate(EffectPrefab) as GameObject;
                    Blood.transform.position = this.transform.position;
                    Blood.transform.Rotate(new Vector3(Random.Range(0f, 360f), Random.Range(0f, 360f), 0f));
                    Blood.GetComponent<EffectScript>().EffectName = "BloodSplat";
                    if (Health[0] < Health[1] / 4f && !MainCanvas.HintsTold.Contains("Dying")) {
                        MainCanvas.HintsCooldown.Add("Dying");
                    }
                }

                bool HardcoreInstaKill = false;
                int CasualEase = 1;
                Gib = false;
                
                if (DamageType == "Nuke") {
                    KilledBy = GS.SetString("You've been obliterated by a nuke.", "Zostałeś zdezintegrowany przez bombę atomową.");
                } else if (DamageType == "Starvation") {
                    KilledBy = GS.SetString("You've starved to death.", "Umarłeś z głodu.");
                } else if (DamageType == "Canibalism") {
                    KilledBy = GS.SetString("You ate yourself.", "Zagryzłeś się na śmierć.");
                } else if (DamageType == "Bleeding") {
                    KilledBy = GS.SetString("You've bled to death.", "Wykrwawiłeś się.");
                } else if (DamageType == "Radioactivity") {
                    KilledBy = GS.SetString("You died due to radiation sickness.", "Zmarłeś na chorobę popromienną.");
                } else if (DamageType == "Cold") {
                    KilledBy = GS.SetString("You died due to hypothermia.", "Zmarłeś na hipotermię.");
                } else if (DamageType == "Hot") {
                    KilledBy = GS.SetString("You died due to heat stroke.", "Dostałeś udaru cieplnego.");
                } else if (DamageType == "Fire") {
                    KilledBy = GS.SetString("You burned to death.", "Spaliłeś się.");
                } else if (DamageType == "Overdose") {
                    KilledBy = GS.SetString("You died due to overdose.", "Umarłeś z przedawkowania.");
                } else if (DamageType == "Drowning") {
                    KilledBy = GS.SetString("You've suffocated.", "Udusiłeś się.");
                } else if (DamageType == "Falling") {
                    KilledBy = GS.SetString("You've fallen to your death.", "Spadłeś i umarłeś.");
                    HardcoreInstaKill = true;
                    Gib = true;
                    int BoneBreakChance = Random.Range(0, 4);
                    if (BoneBreakChance == 0) {
                        BrokenBone = 1;
                    }
                } else if (DamageType == "Electricity") {
                    KilledBy = GS.SetString("You were electrocuted.", "Poraził cię prąd.");
                    HardcoreInstaKill = true;
                    CasualEase = 4;
                    Gib = true;
                } else if (DamageType == "Suicide") {
                    KilledBy = GS.SetString("You gave up and died.", "Poddałeś się i umarłeś.");
                    Health[0] = 0f;
                    Gib = true;
                } else if (DamageType == "MutantBite") {
                    KilledBy = GS.SetString("You were eaten by mutants.", "Zostałeś pożarty przez mutantów.");
                    HardcoreInstaKill = true;
                    CasualEase = 2;
                    int InfectionChance = Random.Range(0, 5);
                    if (InfectionChance == 0) {
                        Infection += Random.Range(5f, 10f) * GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty);
                    }
                } else if (DamageType == "MutantSpit") {
                    KilledBy = GS.SetString("You were melted by an acid mutant.", "Zostałeś zabity przez trującego mutanta.");
                    GameObject CreateCanvasSplash = Instantiate(GameObject.Find("MainCanvas").GetComponent<CanvasScript>().EnvSplash);
                    CreateCanvasSplash.GetComponent<EnvEffectScript>().EffectName = "AcidSplash";
                    HardcoreInstaKill = true;
                    CasualEase = 2;
                    int InfectionChance = Random.Range(0, 2);
                    if (InfectionChance == 0) {
                        Infection += Random.Range(10f, 25f) * GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty);
                    }
                } else if (DamageType == "Melee") {
                    KilledBy = GS.SetString("You died in a melee fight.", "Zostałeś zabity bronią białą.");
                    HardcoreInstaKill = true;
                    CasualEase = 2;
                    int InfectionChance = Random.Range(0, 10);
                    if (InfectionChance == 0) {
                        Bleeding += Random.Range(5f, 20f) * GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty);
                    }
                } else if (DamageType == "Gun" || DamageType == "Arrow") {
                    KilledBy = GS.SetString("You were shot.", "Zostałeś zastrzelony.");
                    HardcoreInstaKill = true;
                    CasualEase = 4;
                    int InfectionChance = Random.Range(0, 10);
                    if (InfectionChance == 0) {
                        Bleeding += Random.Range(5f, 20f) * GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty);
                    }
                } else if (DamageType == "Explosion") {
                    KilledBy = GS.SetString("You blew up.", "Zostałeś wysadzony w powietrze.");
                    HardcoreInstaKill = true;
                    CasualEase = 4;
                    Gib = true;
                    int InfectionChance = Random.Range(0, 2);
                    if (InfectionChance == 0) {
                        Bleeding += Random.Range(1f, 5f) * GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty);
                    }
                } else if (DamageType == "BarbedWire") {
                    KilledBy = GS.SetString("You were caught in barbed wire.", "Utknąłeś w drucie kolczastym.");
                    HardcoreInstaKill = true;
                    CantMove = Mathf.Clamp(5f, CantMove, Mathf.Infinity);
                    Bleeding += Random.Range(5f, 20f) * GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty);
                } else if (DamageType == "FoodPoisoning") {
                    KilledBy = GS.SetString("You died due to food poisoning.", "Umarłeś w wyniku zatrucia pokarmowego.");
                } else if (DamageType == "Smoking") {
                    KilledBy = GS.SetString("You died due to nicotine poisoning.", "Umarłeś w wyniku zatrucia nikotyną.");
                } else if (DamageType == "LiverFailure") {
                    KilledBy = GS.SetString("You were poisoned.", "Otrułeś się.");
                } else {
                    KilledBy = GS.SetString("You died.", "Umarłeś.");
                }

                if (IsCasual)
                    GotDamage /= CasualEase;
                else
                    GotDamage *= 1f + (Dirty / 50f);

                if(DamageType == "Canibalism"){
                    Health[0] -= GotDamage;
                    if(Health[0] <= 0f) GS.PS.AchProg("Ach_StarveDeath", -1);
                } else if (GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty) == 1) { 
                    Health[0] -= GotDamage * 0.5f;
                } else if (GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty) == 2) {
                    Health[0] -= GotDamage;
                } else if (GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty) == 3) {
                    Health[0] -= GotDamage * 2f;
                } else {
                    Health[0] -= GotDamage * 4f;
                }

                if (HardcoreInstaKill == true && GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty) == 5) {
                    Health[0] = 0f;
                }

                if (Gib == true && Health[0] <= 0f) {
                    GameObject GibMe = Instantiate(EffectPrefab) as GameObject;
                    GibMe.transform.position = this.transform.position;
                    GibMe.GetComponent<EffectScript>().EffectName = "Gibs";
                    GibMe.GetComponent<EffectScript>().Gibs = Gibs;
                    this.GetComponent<Rigidbody>().AddForce(new Vector3(Random.Range(-4f, 4f), 4f, Random.Range(-4f, 4f)), ForceMode.VelocityChange);
                    this.GetComponent<Rigidbody>().AddTorque(new Vector3(Random.Range(0f, 360f), Random.Range(0f, 360f), Random.Range(0f, 360f)), ForceMode.VelocityChange);
                }

            }

        }

    }

    public void ShakeCam(float Power, float ShakeTime){
        CameraShakeForce = new float[] { Power, ShakeTime, ShakeTime };
    }

    public void RecoilCam(Vector3 Power, float RecoilTime, float Delay) {
        CameraRecoil = Power;
        CameraRecoilVars = new float[] { RecoilTime, Mathf.Clamp(RecoilTime, 0.01f, Mathf.Infinity), Delay, Mathf.Clamp(Delay, 0.01f, Mathf.Infinity) };
    }

    public void PlaySoundBank(string SoundName, int Priority, float pitch = 1f, float From = 0f, string Override = "") {

        // Override methods: "" - play normaly "ifnot" - play if isn't playing "overrride" - stop all that are of the same clip "only" - stop all others

        int PlayThisone = -1;
        int LastOfSamePriority = -1;

        for(int PSB = 0; PSB < Soundbank.childCount; PSB++){
            AudioSource CheckSB = Soundbank.GetChild(PSB).GetComponent<AudioSource>();
            if(CheckSB.isPlaying == false){
                if(PlayThisone == -1) PlayThisone = PSB;
            } else if (int.Parse(CheckSB.name.Substring(2)) <= Priority){
                LastOfSamePriority = PSB;
            }
            if(Override == "Only" || (Override == "Override" && CheckSB.clip && CheckSB.clip.name == SoundName)) CheckSB.Stop();
            else if (Override == "ifnot" && CheckSB.clip && CheckSB.clip.name == SoundName) {PlayThisone = -1; LastOfSamePriority = -1;}
        }

        if(PlayThisone == -1 && LastOfSamePriority > -1) PlayThisone = LastOfSamePriority;

        if(PlayThisone != -1)
        foreach (AudioClip FoundSound in SoundBankAudios) {
            if (FoundSound.name == SoundName) {
                Soundbank.GetChild(PlayThisone).name = "S_" + Priority;
                Soundbank.GetChild(PlayThisone).GetComponent<AudioSource>().clip = FoundSound;
                Soundbank.GetChild(PlayThisone).GetComponent<AudioSource>().pitch = pitch;
                Soundbank.GetChild(PlayThisone).GetComponent<AudioSource>().Play();
                Soundbank.GetChild(PlayThisone).GetComponent<AudioSource>().time = From;
            }
        }

    }

    public void SwimmingStance(bool Swim) {

        if (Swim == true) {

            IsSwimming = true;
            this.transform.position -= Vector3.up * 2f;
            this.GetComponent<Rigidbody>().velocity = new Vector3(this.GetComponent<Rigidbody>().velocity.x, -0.25f, this.GetComponent<Rigidbody>().velocity.z);
            MainCanvas.Flash(Color.black, new float[]{1f, 1f});
            MainCanvas.PlaySoundBank("S_SwimmingStart");
            CantMove = 1f;

        } else {

            IsSwimming = false;
            this.transform.position += Vector3.up * 2f;
            MainCanvas.Flash(new Color32(255, 255, 255, 155), new float[]{0.5f, 0.5f});
            MainCanvas.PlaySoundBank("S_SwimmingStop");

            if (State == 1) {
                for (int Debris = Random.Range(5, 10); Debris > 0; Debris--) {
                    GameObject CreateCanvasSplash = Instantiate(GameObject.Find("MainCanvas").GetComponent<CanvasScript>().EnvSplash);
                    CreateCanvasSplash.GetComponent<EnvEffectScript>().EffectName = "WaterDrop";
                    CreateCanvasSplash.GetComponent<EnvEffectScript>().EffectColor = RenderSettings.fogColor;
                }
            }

        }

    }

    void SetArmModel(string ArmModel, bool RemoveNotNeeded) {

        if(ArmModel == "") ArmModel = PrevShirt;
        else if (ArmModel != PrevShirt) PrevShirt = ArmModel;

        float WetDark = 0f;
        if(Afterburner > 0f){
            WetDark = Mathf.Clamp(Afterburner / 50f, 0f, 10f);
        } else if (Wet > 0f){
            WetDark = Mathf.Clamp(Wet / 50f, 0f, 1f);
        }

        Color32 SkinColorA = GS.PS.SkinColors[SkinColor];

        // Set hand colors
        GameObject[] Hands = new GameObject[] { ItemsShown.transform.GetChild(1).GetChild(0).gameObject, ItemsShown.transform.GetChild(2).GetChild(0).gameObject };
        for (int GitArm = 1; GitArm <= 2; GitArm++) {
            for (int InHand = 0; InHand < 5; InHand ++) {
                for (int SetHandColor = 0; SetHandColor < 5; SetHandColor++) {
                    Material MatRef = Hands[GitArm - 1].transform.GetChild(InHand).GetComponent<MeshRenderer>().materials[SetHandColor];
                    switch (ArmModel) {
                        case "ClassicClothes":
                            switch (MatRef.name) {
                                case "HAND (Instance)": case "LOWER (Instance)": case "FINGERS (Instance)":
                                    MatRef.color = new Color32(110, 130, 130, 255);
                                    MatRef.color *= 1f - WetDark;
                                    break;
                                default:
                                    MatRef.color = SkinColorA;
                                    break;
                            }
                            break;
                        case "HazmatSuit":
                            switch (MatRef.name) {
                                case "TIPS2 (Instance)":
                                    MatRef.color = new Color32(255, 240, 124, 255);
                                    break;
                                default:
                                    MatRef.color = new Color32(55, 55, 55, 255);
                                    break;
                            }
                            break;
                    }
                }
            }
        }

        // Set arm models
        for (int GetArm = 1; GetArm <= 2; GetArm ++) {
            foreach (Transform GetModel in ItemsShown.transform.GetChild(GetArm).GetChild(1)) {
                if (GetModel.name == ArmModel) {
                    GetModel.gameObject.SetActive(true);
                    GetModel.GetComponent<ArmTextureControl>().Set(WetDark);
                } else {
                    if(RemoveNotNeeded && !GetModel.GetComponent<ArmTextureControl>().Needed){
                        Destroy(GetModel.gameObject);
                    } else {
                        GetModel.gameObject.SetActive(false);
                    }
                }
            }
        }

    }

    public string PlayItemAnim(string WhatAnim, int ItemID, string Aditional = "") {

        string PlayThis = "";
        if(WhatAnim == "Throw" || WhatAnim == "PickUpA" || WhatAnim == "PickUpB"){
            PlayThis = WhatAnim;
            if(WhatAnim == "Throw"){
                RecoilCam(new Vector3(25f, -15f, -10f), 0.3f, 0.1f);
            } else if (WhatAnim == "PickUpA" || WhatAnim == "PickUpB"){
                RecoilCam(new Vector3(0f, -5f, -2f), 0.2f, 0.1f);
            }
            TempItemShown = new float[]{ 0f, 0.3f };
        } else {
            int ItemIDint = ItemID;
            switch (ItemIDint) {
            case 1: case 3: case 4: case 5: case 6: case 7: case 8: case 9: case 10: case 17: case 18: case 20: case 21: case 23: case 25: case 26: case 45: case 991: case 992: case 53: case 63: case 70: case 71: case 73: case 74: case 75: case 76: case 77: case 78: case 79: case 82: case 83: case 84: case 88: case 89: case 99: case 94: case 98: case 102: case 103: case 104: case 107: case 117: case 119: case 120: case 121: case 141: case 142: case 143: case 144: case 145: case 147: case 158: case 161: case 163: case 165: case 169: case 171: case 173: case 174: case 176: case 178: case 181: case 182: case 183: case 184: case 185: case 186:
                PlayThis = "Hold-" + WhatAnim;
                break;
            case 12: case 19: case 22: case 30: case 33: case 37: case 39: case 43: case 52: case 54: case 72: case 80: case 81: case 85: case 90: case 97: case 100: case 101: case 105: case 114: case 116: case 123: case 124: case 166: case 170: case 188: case 190:
                PlayThis = "Grab-" + WhatAnim;
                break;
            case 50: case 118: case 125: case 140:
                PlayThis = "Bag-" + WhatAnim;
                break;
            case 13:
                PlayThis = "Flare-" + WhatAnim;
                break;
            case 998:
                PlayThis = "Ring-" + WhatAnim;
                break;
            case 95:
                PlayThis = "Shield-" + WhatAnim;
                break;
            case 11: case 93: case 106: case 172:
                PlayThis = "Handle-" + WhatAnim;
                break;
            case 46: case 47: case 48: case 49: case 994: case 51: case 86: case 126: case 999: case 168: case 180:
                PlayThis = "Clothing-" + WhatAnim;
                break;
            case 24: case 44: case 990:
                PlayThis = "Syringe-" + WhatAnim;
                break;
            case 29: case 31: case 32: case 135: case 58: case 130:
                PlayThis = "Pistol-" + WhatAnim;
                if(ItemIDint == 32 && WhatAnim == "SwitchItem") PlayThis = "Revolver-" + WhatAnim;
                else if(ItemIDint == 58 && (WhatAnim == "SwitchItem")) PlayThis = "Uzi-" + WhatAnim;
                if(Aditional == "Grip") PlayThis = "GripPistol-" + WhatAnim;
                break;
            case 34: case 56: case 65: case 113: case 159: case 160:
                PlayThis = "BoltAction-" + WhatAnim;
                if(WhatAnim == "SwitchItem"){
                    if((ItemIDint == 56 || ItemIDint == 113)) PlayThis = "Garand-" + WhatAnim;
                    else if (ItemIDint == 159 || ItemIDint == 160) PlayThis = "BakerRifle-" + WhatAnim;
                }
                if(Aditional == "Grip") PlayThis = "GripBoltAction-" + WhatAnim;
                if(WhatAnim == "Trigger") PlayThis = Aditional + "BakerRifle-" + WhatAnim;
                else if(Aditional == "Bayonet" && PlayThis == "BoltAction-Shoot") PlayThis = "BoltAction-ShootNoReload";
                break;
            case 35: case 997:
                PlayThis = "DBshotgun-" + WhatAnim;
                break;
            case 36: case 41:
                PlayThis = "Thompson-" + WhatAnim;
                if(Aditional == "Grip") PlayThis = "Grip" + PlayThis;
                break;
            case 38: case 42: case 57: case 59: case 60: case 62: case 137: case 996:
                PlayThis = "AR-" + WhatAnim;
                if((ItemIDint == 38 || ItemIDint == 60 || ItemIDint == 137 || ItemIDint == 996) && (WhatAnim == "SwitchItem")) PlayThis = "AK-" + WhatAnim;
                else if(ItemIDint == 42 && (WhatAnim == "SwitchItem")) PlayThis = "M4-" + WhatAnim;
                else if(ItemIDint == 57 && (WhatAnim == "SwitchItem")) PlayThis = "FAMAS-" + WhatAnim;
                else if(ItemIDint == 59 && (WhatAnim == "SwitchItem")) PlayThis = "G3-" + WhatAnim;
                else if(ItemIDint == 62 && (WhatAnim == "SwitchItem")) PlayThis = "SAW-" + WhatAnim;
                if(Aditional == "Grip") PlayThis = "GripAR-" + WhatAnim;
                break;
            case 40: case 61:
                PlayThis = "Shotgun-" + WhatAnim;
                break;
            case 55:
                PlayThis = "Sten-" + WhatAnim;
                if(Aditional == "Grip") PlayThis = "GripThompson-" + WhatAnim;
                break;
            case 64:
                PlayThis = "Minigun-" + WhatAnim;
                break;
            case 68:
                PlayThis = "Chainsaw-" + WhatAnim;
                if (WhatAnim == "Swing") {
                    PlayThis = "Chainsaw-Attack";
                    ShakeCam(0.1f, 0.1f);
                }
                break;
            case 157:
                PlayThis = "Flintlock-" + WhatAnim;
                break;
            case 134: case 993:
                PlayThis = "Spear-" + WhatAnim;
                if(WhatAnim == "Swing"){
                    RecoilCam(new Vector3(15f, -5f, 0f), 0.25f, 0.1f);
                }
                break;
            case 2: case 127:
                PlayThis = "Flashlight-" + WhatAnim;
                if(WhatAnim == "Swing")
                    RecoilCam(new Vector3(-10f, -25f, 0f), 0.25f, 0.1f);
                break;
            case 14:
                PlayThis = "Knife-" + WhatAnim;
                if(WhatAnim == "Swing"){
                    PlayThis = "Knife-" + WhatAnim + (int)Random.Range(1f, 4.9f);
                    switch(PlayThis){
                        case "Knife-Swing1": case "Knife-Swing3":
                            RecoilCam(new Vector3(-5f, -10f, 0f), 0.25f, 0.1f);
                            break;
                        case "Knife-Swing2":
                            RecoilCam(new Vector3(-5f, 10f, 0f), 0.25f, 0.1f);
                            break;
                        case "Knife-Swing4":
                            RecoilCam(new Vector3(10f, 0f, 0f), 0.25f, 0.1f);
                            break;
                    }
                }
                break;
            case 15: case 27: case 108: case 136: case 152: case 153: case 154: case 156: case 179: case 189: case 191: case 193:
                PlayThis = "MOH-" + WhatAnim;
                if(WhatAnim == "Swing"){
                    PlayThis = "MOH-" + WhatAnim + (int)Random.Range(1f, 4.9f);
                    switch(PlayThis){
                        case "MOH-Swing1":
                            RecoilCam(new Vector3(10f, -5f, 0f), 0.25f, 0.1f);
                            break;
                        case "MOH-Swing2":
                            RecoilCam(new Vector3(-5f, -10f, 0f), 0.25f, 0.1f);
                            break;
                        case "MOH-Swing3":
                            RecoilCam(new Vector3(-5f, 10f, 0f), 0.25f, 0.1f);
                            break;
                        case "MOH-Swing4":
                            RecoilCam(new Vector3(-25f, 0f, 0f), 0.25f, 0.1f);
                            break;
                    }
                } else if (WhatAnim == "SwitchItem" && ItemIDint == 189)
                    PlayThis = "MOH-QuickPullout";
                break;
            case 16: case 28: case 115: case 132: case 138: case 155:
                PlayThis = "MTH-" + WhatAnim;
                if(WhatAnim == "Swing"){
                    PlayThis = "MTH-" + WhatAnim + (int)Random.Range(1f, 4.9f);
                    switch(PlayThis){
                        case "MTH-Swing1": case "MTH-Swing4":
                            RecoilCam(new Vector3(-5f, -10f, 0f), 0.25f, 0.1f);
                            break;
                        case "MTH-Swing2":
                            RecoilCam(new Vector3(-5f, 10f, 0f), 0.25f, 0.1f);
                            break;
                        case "MTH-Swing3":
                            RecoilCam(new Vector3(-25f, 0f, 0f), 0.25f, 0.1f);
                            break;
                    }
                }
                break;
            case 192:
                PlayThis = "Boxing-" + WhatAnim;
                if(WhatAnim == "Swing"){
                    PlayThis = "Boxing-" + WhatAnim + (int)Random.Range(1f, 4.9f);
                    switch(PlayThis){
                        case "Boxing-Swing1": case "Boxing-Swing3":
                            RecoilCam(new Vector3(5f, -10f, -5f), 0.25f, 0.1f);
                            break;
                        case "Boxing-Swing2":
                            RecoilCam(new Vector3(5f, 10f, 5f), 0.25f, 0.1f);
                            break;
                        case "Boxing-Swing4":
                            RecoilCam(new Vector3(-25f, 0f, 0f), 0.25f, 0.1f);
                            break;
                    }
                }
                break;
            case 995: case 146: case 162: case 164: case 175: case 187:
                PlayThis = "Spark-" + WhatAnim;
                if (WhatAnim == "Chips")
                    PlayThis = "Hold-Chips";
                break;
            case 66: case 110: case 131: case 133:
                PlayThis = "Grenade-" + WhatAnim;
                break;
            case 67: case 198:
                PlayThis = "Panzerfaust-" + WhatAnim;
                break;
            case 87:
                PlayThis = "Lifebuoy-" + WhatAnim;
                break;
            case 91: case 92:
                PlayThis = "Binoculars-" + WhatAnim;
                break;
            case 109:
                PlayThis = "FlameThrower-" + WhatAnim;
                break;
            case 111:
                PlayThis = "M97-" + WhatAnim;
                break;
            case 112:
                PlayThis = "Crossbow-" + WhatAnim;
                break;
            case 122: case 194: case 195: case 196: case 197:
                PlayThis = "Cup-" + WhatAnim;
                break;
            case 128:
                PlayThis = "FireExtinguisher-" + WhatAnim;
                break;
            case 129:
                PlayThis = "FishingRod-" + WhatAnim;
                break;
            case 139:
                PlayThis = "Bazooka-" + WhatAnim;
                break;
            case 69:
                PlayThis = "Bow-" + WhatAnim;
                break;
            case 167:
                PlayThis = "Smokes-" + WhatAnim;
                break;
            case 177:
                PlayThis = "SeaScooter-" + WhatAnim;
                break;
            default:
                if(WhatAnim == "Parry"){
                    PlayThis = "None-Parry";
                } else {
                    PlayThis = "None";
                }
                break;
            }

            if(WhatAnim != "SwitchItem" && WhatAnim != "Pullup"){
                TempItemShown = new float[]{ ItemIDint, 0.02f };
            }

        }

        return PlayThis;

    }

}
