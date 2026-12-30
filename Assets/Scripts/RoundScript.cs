using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using Unity.Mathematics;
using Random=UnityEngine.Random;

public class RoundScript : MonoBehaviour {

    // Round Variables
    public float TimeSinceRoundStart;
    public string RoundState = "Prepeare";
    public float RoundTime = 0f;
    public int[] HordeVariables = new int[] { 8, 2, 0, 0 };   // Total Amount - At Once - Power - Special Mutant Chance
    public int HordeAmount = 0;
    public bool IsCausual = false;
    public JClass TempStats = new JClass();
    // References
    public GameObject PlayerPrefab;
    public GameObject ItemPrefab;
    public Transform ItemBank;
    public string[] GunRecoilAndSpreadValues;
    public int[] TotalItems;
    public int[] FoodItems;
    public int[] Utilities;
    public int[] HealingItems;
    public int[] Weapons;
    public int[] AmmoItems;
    public int[] AttachmentItems;
    public int[] CraftingItems;
    public int[] BuildingItems;
    public int[] PlantItems;
    public GameObject InteractablePrefab;
    public GameObject MobPrefab;
    public GameObject MobPHprefab;
    public GameObject SpecialPrefab;
    // Attacks
    int AttackQuerryID = 0;
    GameObject[] AttackQuerry = new GameObject[10];
    public GameObject GeneralAttack;
    public GameObject InvisibleAttack;
    public GameObject GunAttack;
    public AudioClip[] GunfireSounds;

    public List<Vector3> FragElements;
    GameObject FragTransform;
    // Attacks
    // Effects
    int EffectQuerryID = 0;
    GameObject[] EffectQuerry = new GameObject[25];
    public GameObject EffectPrefab;
    // Effects
    public GameObject MainTerrain;
    public NavMeshSurface NavigationSurface_Humanoid;
    public NavMeshSurface NavigationSurface_Mutant;
    public PlayerScript MainPlayer;
    public GameScript GS;
    public CanvasScript CS;
    //public GameObject BiomeList;
    public Transform BiomeObj;
    public BiomeConfig[] ListOfBiomes;
    public GameObject HordeMapList;
    public GameObject[] HordeWaypoints;

    public BiomeConfig Map_Biome;
    public int Map_BiomeAtmosphere;
    public int Map_BiomeNoiseMap;
    public int3 Map_BiomeNoiseMapRotation;

    public MapInfo Map_Horde;
    public GameObject SkyboxObj;
    public Texture[] SkyboxImages;
    public Sprite[] CloudImages;
    public Transform SkyboxPhantom;
    float2 FogSizes;

    public List<Vector3> SpawnPoints;
    bool SetUpClouds;
    public MobPH[] MobPHeses;
    int currentMobPHscan = 0;
    public List<DestructionScript> ActiveDestructs;
    public List<BuildingScript> ActiveBuildings;
    // Ambiences
    public GameObject[] Ambients;
    public GameObject NukeAlarm;
    public float DrawDistance = 0f;
    // Ambiences
    // References

    // Nuke variables
    public GameObject NukeObj;
    public float NukeDistance = 0f;
    public Vector3 NukePosition;
    // Nuke variables

    public float DetectionRange = 0f;
    public float DifficultySliderA = 0f; // De facto slider
    public float DifficultySliderB = 0f; // Effective slider
    public float DifficultySliderC = 0f; // Unclamped de facto slider
    public float Sunnyness = 1f;
    public float[] TimeOfDay = {0, 0, 0}; // Time of day, hour (is displayed in minutes), dynamic time change
    public int Weather = 0;
    public float[] DefCST = {0f, 0f, 0f};
    public Color32 DefPPC;
    float LightningBang = 5f;
    float AltilleryFire = 5f;
    public int TealState = 0;
    public bool[] IsSwimming = new bool[] { false, false };
    float HordeSpawnCooldown = 0f;
    int Odds = 2;
    bool SetShops = true;
    public float ResetHeight = -5f;
    float SwimDepth = 0f;

    int DonePrepare = 0;

    public static List<InteractableScript> CachedInteractables;
    public static List<PlantScript> CachedPlants;
    public static List<ChestScript> CachedChest;
    public static List<MobScript> CachedMobs;
    public static List<Spawner> CachedSpawner;
    public static List<DiscoveryScript> CachedDiscoveries;

    public bool SunHidden = false;

    float CountSecond = 1f;
    // public float Sunnyness = 1f;

	// Use this for initialization
	void Start () {

        if(GameObject.Find("_GameScript")) GS = GameObject.Find("_GameScript").GetComponent<GameScript>();
        if(GameObject.Find("MainCanvas")) CS = GameObject.Find("MainCanvas").GetComponent<CanvasScript>();

        if (GS.WhatOnStart == 0 || GS.WhatOnStart == -1) {
            GS.Score = 0;
            GS.Money = 0;
            GS.Ammo = 0;
            if (GS.WhatOnStart != -1) {
                GS.Round = 1;
                GS.Biome = 1;
            }

            Random.InitState(GS.FileSeed);
            GS.RoundsSeed = GS.FileSeed;

            GS.HealthSave = new Vector2(100f, 100f);
            GS.HungerSave = new Vector2(240f, 240f);
            GS.PlayerSpeed = 5f;
            GS.MaxInventory = 4;
            GS.PlayerBuffs = "";
        }

        CachedInteractables = new List<InteractableScript>();
        CachedChest = new List<ChestScript>();
        CachedMobs = new List<MobScript>();
        CachedDiscoveries = new List<DiscoveryScript>();
        CachedPlants = new List<PlantScript>();

        ActiveDestructs = new List<DestructionScript>();
        ActiveBuildings = new List<BuildingScript>();
        FragElements = new List<Vector3>();
        FragTransform = new ("FragTransform");

        SpawnPoints = new List<Vector3>();

        switch (GS.RoundSetting.GetInt(JType.RoundSettings_GameMode).ToString()) {
            case "0": 
                GS.GameModePrefab = new (0, 0);
                break;
            case "1": 
                GS.GameModePrefab = new (1, 0);
                break;
            case "2": 
                GS.GameModePrefab = new (0, 1);
                IsCausual = true;
                break;
        }

        SetItemArrays();
        GS.setItemData(IsCausual);
    }
	
	// Update is called once per frame
	void Update () {

        if (GS == null) {
            if(GameObject.Find("_GameScript")) GS = GameObject.Find("_GameScript").GetComponent<GameScript>();
        } else {

            DetectionRange = GameObject.Find("MainCamera").GetComponent<Camera>().farClipPlane * 1.25f;

            if (GameObject.FindGameObjectWithTag("Player") != null) {
                IsSwimming[0] = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerScript>().IsSwimming;
                if (IsSwimming[0] == true && IsSwimming[1] == false) {
                    IsSwimming[1] = true;
                }
                if (GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerScript>().IsSwimming == true) {
                    SwimDepth = Mathf.Clamp(GameObject.Find("MainCamera").transform.position.y / -25f, 0f, 1f);
                } else {
                    SwimDepth = 0f;
                }
            } else {
                IsSwimming = new bool[] { false, false };
            }

            // Manage destructors
            if (RoundState != "Prepeare" && Time.timeScale > 0f) {
                    
                if(ActiveDestructs.ToArray().Length >= 1f)
                    for(int ad = 0; ad < ActiveDestructs.ToArray().Length; ad++) 
                        if(ActiveDestructs[ad]) 
                            ActiveDestructs[ad].Do();

                // Manage buildings
                if(ActiveBuildings.ToArray().Length >= 1f)
                    for(int ad = 0; ad < ActiveBuildings.ToArray().Length; ad++) 
                        if(ActiveBuildings[ad]) 
                            ActiveBuildings[ad].Do();

                CachedUpdates();
            }

            // Fragment elements
            if(FragElements.ToArray().Length >= 1f && Time.time > 0f){
                for (int shoot = Mathf.Clamp(2, 0, FragElements.ToArray().Length); shoot > 0; shoot--) {
                    int fragID = FragElements.ToArray().Length;
                    string[] Ids = new string[]{"Flintlock", "BakerRifle", "NockGun", "Garand", "Revolver", "M4", "Scar", "AK-47"};
                    int Yturn = fragID % 8;
                    int Xturn = fragID % 32 / 8;
                    FragTransform.transform.position = FragElements[0] + new Vector3(Random.Range(-1f, 1f), Random.Range(0.25f, 1f), Random.Range(-1f, 1f));
                    FragTransform.transform.eulerAngles = new Vector3((Xturn * -11) + Random.Range(-5f, 5f), (Yturn * 45f) + Random.Range(-22f, 22f), 0f);
                    GameObject.Find("_RoundScript").GetComponent<RoundScript>().Attack(new string[]{Ids[(int)Random.Range(0f, 7.9f)], "CanHurtSelf", "Power100;"}, FragTransform.transform.position, FragTransform.transform.forward);
                    FragElements.RemoveAt(0);
                    FragElements.TrimExcess();
                }
            }

            if (RoundState == "Normal" || RoundState == "Nuked" || RoundState == "BeforeWave" || RoundState == "HordeWave"){
                // Count survived time
                if (CountSecond > 0f) 
                    CountSecond -= Time.deltaTime;
                else {
                    CountSecond = 1f;
                    SetScore(JType.RoundScore_Stats_SurvivedTime, "/+1");
                }

                TimeSinceRoundStart += Time.deltaTime;
            }

            // Timeofday[1] is hour, but if it changes, an AmbientSet must be called, for the visual changes to set in
            if(RoundState == "Normal" || RoundState == "Nuked"){
                TimeOfDay[1] += Time.deltaTime/2f;
                if(TimeOfDay[1] > TimeOfDay[2] + 1f){
                    TimeOfDay[2] = TimeOfDay[1] + 1f;
                    if(GS.SkyboxType == 2) AmbientSet("Normal");
                }

                if(MobPHeses.Length > 0) {
                    if (MobPHeses[currentMobPHscan]) MobPHeses[currentMobPHscan].DoAnUpdate();
                    currentMobPHscan = (currentMobPHscan+1) % MobPHeses.Length;
                }
            }

            if (RoundState == "Prepeare" && DonePrepare != -1) {

                bool playerPermission = false;
                Random.InitState(GS.RoundsSeed);

                DifficultySliderC = GS.Round / (30f - (GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty) * 5f));
                DifficultySliderA = Mathf.Clamp(DifficultySliderC, 0f, 1f);
                
                if (IsCausual)
                    DifficultySliderB = GS.Round > 1 ? Mathf.Lerp(Random.Range(0f, .75f), Random.Range(.75f, 1f), DifficultySliderA * .66f) : .1f;
                else
                    DifficultySliderB = DifficultySliderA;

                // Set Terrain Stuff
                if (GS.GameModePrefab.x == 0) {

                    switch (DonePrepare) {
                        case 0: // Default world spawn
                            // GTODO - This is where generation of default worlds begin
                            Map_Biome = ListOfBiomes[GS.Biome];
                            Map_BiomeAtmosphere = Random.Range(0, Map_Biome.Atmospheres.Length);
                            Map_BiomeNoiseMap = Random.Range(0, Map_Biome.Noises.Length);
                            Map_BiomeNoiseMapRotation = new int3 (
                                Map_Biome.Noises[Map_BiomeNoiseMap].FlipLongitude && Random.value > .5f ? -1 : 1,
                                Map_Biome.Noises[Map_BiomeNoiseMap].FlipLatitude && Random.value > .5f ? -1 : 1,
                                Map_Biome.Noises[Map_BiomeNoiseMap].Rotations[Random.Range(0,  Map_Biome.Noises[Map_BiomeNoiseMap].Rotations.Length)]
                            );

                            Map_Horde = null;

                            if (GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty) == 1) {
                                RoundTime = 300f;
                            } else if (GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty) == 2) {
                                RoundTime = Mathf.Clamp(300f - (DifficultySliderA * 180f), 120f, 300f);
                            } else if (GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty) == 3) {
                                RoundTime = Mathf.Clamp(240f - (DifficultySliderA * 120f), 120f, 240f);
                            } else if (GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty) == 4) {
                                RoundTime = Mathf.Clamp(180f - (DifficultySliderA * 60f), 120f, 240f);
                            } else if (GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty) == 5) {
                                RoundTime = 120f;
                            }

                            TimeOfDay[0] = GS.Round;
                            TimeOfDay[0] -= (GS.Round / 4) * 4;

                            switch(TimeOfDay[0]){
                                case 0: 
                                    TimeOfDay[1] = (int)(60f * Random.Range(0f, 3.9f));// Mathf.Lerp(0f, 3f, GS.SeedPerlin(GS.RoundSeed)));
                                    TimeOfDay[1] = (int)Mathf.Clamp(TimeOfDay[1], 0f, (3f * 60f) - (RoundTime / 2f));
                                    break;
                                case 1: 
                                    TimeOfDay[1] = (int)(60f * Random.Range(7f, 12f));//Mathf.Lerp(7f, 12f, GS.SeedPerlin(GS.RoundSeed)));
                                    TimeOfDay[1] = (int)Mathf.Clamp(TimeOfDay[1], 7f * 60f, (12f * 60f) - (RoundTime / 2f));
                                    break;
                                case 2: 
                                    TimeOfDay[1] = (int)(60f * Random.Range(12f, 18f));//Mathf.Lerp(12f, 18f, GS.SeedPerlin(GS.RoundSeed))); 
                                    TimeOfDay[1] = (int)Mathf.Clamp(TimeOfDay[1], 12f * 60f, (18f * 60f) - (RoundTime / 2f));
                                    break;
                                case 3: 
                                    TimeOfDay[1] = (int)(60f * Random.Range(18f, 21f));//Mathf.Lerp(18f, 21f, GS.SeedPerlin(GS.RoundSeed))); 
                                    TimeOfDay[1] = (int)Mathf.Clamp(TimeOfDay[1], 18f * 60f, (21f * 60f) - (RoundTime / 2f));
                                    break;
                            }

                            // GTODO - Weather code is here
                            if (Weather == -1) {
                                Weather = Random.Range(0, 6);
                                //Weather = Mathf.Clamp((int)Mathf.Lerp(-0.5f, 6.5f, GS.SeedPerlin(GS.RoundSeed + "89665776")), 0, 5);
                                if ((GS.Biome == 5 || GS.Round == 1) && (Weather >= 2)) {
                                    Weather = 1;
                                }
                            }

                            if (Weather == 0) {
                                Sunnyness = Random.Range(.75f, 1f);// Mathf.Lerp(0.75f, 1f, GS.SeedPerlin(GS.RoundSeed + "23455543"));
                            } else if (Weather == 1) {
                                Sunnyness = Random.Range(.5f, .75f);// Mathf.Lerp(0.5f, 0.75f, GS.SeedPerlin(GS.RoundSeed + "23455543"));
                            } else if (Weather == 2) {
                                Sunnyness = Random.Range(.25f, .5f);// Mathf.Lerp(0.25f, 0.5f, GS.SeedPerlin(GS.RoundSeed + "23455543"));
                            } else if (Weather == 3) {
                                Sunnyness = Random.Range(0f, .25f);//Mathf.Lerp(0f, 0.25f, GS.SeedPerlin(GS.RoundSeed + "23455543"));
                            } else if (Weather == 4) {
                                Sunnyness = Random.Range(-.25f, .5f);
                            } else if (Weather == 5) {
                                Sunnyness = Random.Range(-.25f, .5f);
                            }

                            Sunnyness = Mathf.Clamp01(Sunnyness);

                            AmbientSet("Normal");
                            MainTerrain.GetComponent<LandScript>().TheStart(Map_Biome, DifficultySliderB);

                            // Clean from too much
                            if (GameObject.FindGameObjectsWithTag("Item").Length > 150) {
                                for (int TooClean = GameObject.FindGameObjectsWithTag("Item").Length - 150; TooClean > 0; TooClean--) {
                                    GameObject ItemToDestroy = GameObject.FindGameObjectsWithTag("Item")[(int)Random.Range(0f, GameObject.FindGameObjectsWithTag("Item").Length - 0.1f)];
                                    if (ItemToDestroy.GetComponent<ItemScript>().Variables.GetInt(JType.ID) == 990) {
                                        Destroy(ItemToDestroy);
                                    }
                                }
                            }
                            if (GameObject.FindGameObjectsWithTag("Interactable").Length > 25) {
                                for (int TooClean = GameObject.FindGameObjectsWithTag("Interactable").Length - 25; TooClean > 0; TooClean--) {
                                    GameObject InteractableToDestroy = GameObject.FindGameObjectsWithTag("Interactable")[(int)Random.Range(0f, GameObject.FindGameObjectsWithTag("Interactable").Length - 0.1f)];
                                    if (InteractableToDestroy.GetComponent<InteractableScript>().Variables.GetInt(JType.ID) != 2f) {
                                        Destroy(InteractableToDestroy);
                                    }
                                }
                            }
                            // Clean from too much

                            // Set Terrain Stuff

                            // Set nuke options
                            int PickNukePos = (int)Random.Range(1f, 4.9f);
                            if (PickNukePos == 1) {
                                NukePosition = new Vector3(400f, 0f, 400f);
                            } else if (PickNukePos == 2) {
                                NukePosition = new Vector3(-400f, 0f, 400f);
                            } else if (PickNukePos == 3) {
                                NukePosition = new Vector3(-400f, 0f, -400f);
                            } else if (PickNukePos == 4) {
                                NukePosition = new Vector3(400f, 0f, -400f);
                            }
                            NukeObj.transform.LookAt(new Vector3(0f, NukeObj.transform.position.y, 0f));
                            NukeObj.transform.position = NukePosition;
                            // Set nuke options

                            DonePrepare = 1;
                            break;
                        case 1: // Default world spawned - wait for delayed updates
                            if (MainTerrain.GetComponent<LandScript>().Generated)
                                DonePrepare = 2;
                            break;
                        case 2: // After default world spawn
                            // Spawn mobs
                            List<MobPH> newMobPHs = new List<MobPH>();
                            for(int spawnMPH = (int)Mathf.Lerp(Map_Biome.AmountOfMobs[0], Map_Biome.AmountOfMobs[1], DifficultySliderB); spawnMPH > 0; spawnMPH--){
                                GameObject SpawnMobPH = Instantiate(MobPHprefab) as GameObject;
                                SpawnMobPH.GetComponent<MobPH>().spawnType = Map_Biome.MobPHsuggestion;
                                SpawnMobPH.GetComponent<MobPH>().DifficultyLevel = DifficultySliderB;
                                newMobPHs.Add(SpawnMobPH.GetComponent<MobPH>());
                            }
                            MobPHeses = newMobPHs.ToArray();
                            // Spawn mobs

                            for (int cs = 0; cs < CachedSpawner.Count; cs++)
                                CachedSpawner[cs].Spawn();

                            DonePrepare = -1;
                            RoundState = "Normal";
                            playerPermission = true;
                            TimeSinceRoundStart = 0f;
                            break;
                    }

                } else if (GS.GameModePrefab.x == 1) {

                    switch (DonePrepare) {
                        case 0:
                            foreach (Transform SetMap in HordeMapList.transform) {
                                if (int.Parse(SetMap.name.Substring(0, 2)) == GS.RoundSetting.GetInt(JType.RoundSettings_HordeMap)) {
                                    SetMap.gameObject.SetActive(true);
                                    Map_Horde = SetMap.gameObject.GetComponent<MapInfo>();
                                    Map_Biome = null;
                                    HordeWaypoints = Map_Horde.HordeWayPoints;
                                    Map_Horde.TheStart();
                                }
                            }

                            AmbientSet("Horde");
                            NewMenuScript.LoadingAdditionalInfo = GS.SetString("Baking navigation surfaces", "Tworzenie powierzchni do nawigowania SI");
                            DonePrepare = 1;
                            break;
                        case 1:
                            NavigationSurface_Mutant.BuildNavMesh();
                            RoundState = "BeforeWave";
                            RoundTime = 60f;
                            playerPermission = true;
                            DonePrepare = -1;
                            TimeSinceRoundStart = 0f;
                            break;
                    }

                }

                if (playerPermission) {
                    // Set Player Stuff
                    GameObject NewPlayer = Instantiate(PlayerPrefab) as GameObject;
                    NewPlayer.transform.position = new Vector3(1f, 3f, 1f);
                    MainPlayer = NewPlayer.GetComponent<PlayerScript>();
                    switch(GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty).ToString()){
                        case "1": MainPlayer.FoodLimits = new float[]{0.25f, 0.5f}; break;
                        case "2": MainPlayer.FoodLimits = new float[]{0.33f, 0.66f}; break;
                        case "3": MainPlayer.FoodLimits = new float[]{0.5f, 0.75f}; break;
                        case "4": case "5": MainPlayer.FoodLimits = new float[]{0.5f, 0.99f}; break;
                    }

                    if (GS.GetComponent<GameScript>().WhatOnStart == 1) {
                        // Load
                        MainPlayer.RS = this;
                        MainPlayer.GS = GameObject.Find("_GameScript").GetComponent<GameScript>();
                        MainPlayer.Health[0] = GS.HealthSave.x;
                        MainPlayer.Health[1] = GS.HealthSave.y;
                        MainPlayer.Food[0] = GS.HungerSave.x;
                        MainPlayer.Food[1] = GS.HungerSave.y;
                        MainPlayer.InvEq_load(GS.PlayerInvEq);
                        MainPlayer.MaxInventorySlots = GS.MaxInventory;
                        MainPlayer.Buffs(GS.PlayerBuffs);
                        MainPlayer.Speed = GS.PlayerSpeed;

                        // Adding hunger
                        if(MainPlayer.Food[0] < MainPlayer.Food[1] * MainPlayer.FoodLimits[0]){
                            MainPlayer.Food[0] = 0;
                            MainPlayer.Food[1] *= 0.5f;
                        } else if(MainPlayer.Food[0] < MainPlayer.Food[1] * MainPlayer.FoodLimits[1]){
                            MainPlayer.Food[0] = 0;
                            MainPlayer.Food[1] *= 1.25f;
                        } else if(MainPlayer.Food[0] <= MainPlayer.Food[1]){
                            MainPlayer.Food[0] = 0;
                            MainPlayer.Food[1] *= 1.5f;
                        } else if(MainPlayer.Food[0] > MainPlayer.Food[1]){
                            MainPlayer.Food[0] -= MainPlayer.Food[1];
                            MainPlayer.Food[1] *= 2f;
                        }

                        if(MainPlayer.Food[0] > MainPlayer.Food[1]) GS.PS.AchProg("Ach_Dinner", -1);

                        MainPlayer.FoodLimits = new float[]{MainPlayer.Food[1] * MainPlayer.FoodLimits[0], MainPlayer.Food[1] * MainPlayer.FoodLimits[1]};

                    } else {
                        MainPlayer.Food = new float[]{0f, 100f};
                        MainPlayer.FoodLimits = new float[]{MainPlayer.Food[1] * MainPlayer.FoodLimits[0], MainPlayer.Food[1] * MainPlayer.FoodLimits[1]};

                        if (GS.GameModePrefab.x == 1) {
                            MainPlayer.MaxInventorySlots = 6;
                            GS.Ammo = 100;
                        }
                    }
                    // Set Player Stuff

                    // Enable cached objects
                    for (int ci = CachedInteractables.Count - 1; ci >= 0; ci--)
                        if (!CachedInteractables[ci])
                            CachedInteractables.RemoveAt(ci);
                        else
                            CachedInteractables[ci].TheStart();
                    
                    for (int ci = CachedChest.Count - 1; ci >= 0; ci--)
                        if (!CachedChest[ci])
                            CachedChest.RemoveAt(ci);
                        else
                            CachedChest[ci].TheStart();
                    
                    for (int ci = CachedPlants.Count - 1; ci >= 0; ci--)
                        if (!CachedPlants[ci])
                            CachedPlants.RemoveAt(ci);
                        else
                            CachedPlants[ci].TheStart();
                    // Enable cached objects

                    NewMenuScript.LoadingAdditionalInfo = "";
                }

            } else if (RoundState == "Normal") {

                if (RoundTime > 0f) {
                    RoundTime -= Time.deltaTime;
                    // Before getting nuked
                    if (RoundTime <= 30f) {
                        if (GS.SkyboxType == 2) {
                            AmbientSet("NormalEnding");
                        }
                    }
                    // Before getting nuked
                } else {
                    RoundState = "Nuked";
                    GameObject.Find("MainCanvas").GetComponent<CanvasScript>().Flash(new Color32(255, 255, 255, 255), new float[]{1f, 1f});
                    GameObject.Find("MainCanvas").GetComponent<CanvasScript>().PlaySoundBank("S_Nuke");

                    
                    GameObject.Find("MainCamera").GetComponent<Camera>().backgroundColor = new Color32(255, 255, 255, 255);
                    GameObject.Find("Sun").GetComponent<Light>().intensity = 10f;
                    GameObject.Find("Sun").transform.position = NukeObj.transform.position + Vector3.up * 250f;
                    GameObject.Find("Sun").transform.LookAt(Vector3.zero);
                    AmbientSet("Nuked");

                    MainPlayer.Hurt(Random.Range(0f, 10f), "Nuke", false, NukePosition);
                    foreach (GameObject FleeMob in GameObject.FindGameObjectsWithTag("Mob")) {
                        int Chance = Random.Range(0, 3);
                        if (Chance == 0) {
                            FleeMob.GetComponent<MobScript>().Hurt(9999f, null, true, Vector3.zero, "Nuked");
                        }
                    }

                }

                // Ambient sounds
                foreach (GameObject Ambient in Ambients) {
                    if ((IsSwimming[0] == true && Ambient.name == "UnderwaterAmbience") || (Weather != 4 && Ambient.name == Map_Biome.Ambience && IsSwimming[0] != true) || (Weather == 4 && Ambient.name == "RainingAmbience" && IsSwimming[0] != true)) {
                        if (IsSwimming[0] == true) {
                            Ambient.GetComponent<AudioSource>().volume = 1f;
                        } else {
                            Ambient.GetComponent<AudioSource>().volume = Mathf.Clamp(RoundTime / 60f, 0f, 1f);
                        }
                    } else {
                        Ambient.GetComponent<AudioSource>().volume = 0f;
                    }
                }
                if (RoundTime < 30f && NukeAlarm.GetComponent<AudioSource>().isPlaying == false) {
                    NukeAlarm.GetComponent<AudioSource>().Play();
                    NukeAlarm.transform.position = NukePosition;
                }

                // Mobs fleeing
                if (RoundTime < 30f && RoundTime > 29f) {
                    foreach (GameObject FleeMob in GameObject.FindGameObjectsWithTag("Mob")) {
                        GameObject Exit = null;
                        float NearestExit = Mathf.Infinity;
                        foreach (GameObject AcquireExit in GameObject.FindGameObjectsWithTag("Interactable")) {
                            if (AcquireExit.GetComponent<InteractableScript>().Variables.GetInt(JType.ID) == 2 && Vector3.Distance(FleeMob.transform.position, AcquireExit.transform.position) < NearestExit) {
                                Exit = AcquireExit;
                                NearestExit = Vector3.Distance(FleeMob.transform.position, AcquireExit.transform.position);
                            }
                        }
                        if (FleeMob.GetComponent<MobScript>().Curious <= 0f && (FleeMob.GetComponent<MobScript>().TypeOfMob == 2f || FleeMob.GetComponent<MobScript>().TypeOfMob == 3f)) {
                            FleeMob.GetComponent<MobScript>().React("Curious", 30f, Exit.transform.position);
                            if (Vector3.Distance(FleeMob.transform.position, Exit.transform.position) < 5f) {
                                Destroy(FleeMob);
                            }
                        }
                    }
                }

                // Lightning
                if (Weather == 5 && LightningBang > 0f) {
                    LightningBang -= Time.deltaTime;
                } else if (Weather == 5) {
                    LightningBang = Random.Range(5f, 15f);
                    GameObject Bang = Instantiate(SpecialPrefab) as GameObject;
                    Bang.transform.position = new Vector3(Random.Range(-225f, 225f), 100f, Random.Range(-225f, 225f));
                    Bang.GetComponent<SpecialScript>().TypeOfSpecial = "Lightning";
                }

                // Alrillery and Gunfire
                if (AltilleryFire > 0f) {
                    AltilleryFire -= Time.deltaTime;
                } else if (GS.GetComponent<GameScript>().Biome == 10) {
                    AltilleryFire = Random.Range(1f, 3f);
                    //GameObject Alt = Instantiate(AttackPrefab) as GameObject;
                    //Alt.transform.position = new Vector3(Random.Range(-225f, 225f), 50f, Random.Range(-225f, 225f));
                    //Alt.transform.LookAt(this.transform.position + new Vector3(Random.Range(-50f, 50f), -50f, Random.Range(-50f, 50f)));
                    //Alt.GetComponent<AttackScript>().GunName = "Rocket";
                    //Alt.GetComponent<AttackScript>().Slimend = Alt;
                    Attack(new string[]{"Rocket"}, new Vector3(Random.Range(-225f, 225f), 50f, Random.Range(-225f, 225f)), new Vector3(Random.Range(-50f, 50f), -50f, Random.Range(-50f, 50f)));
                }

                // Music
                int TimeOfDay = GS.Round * 6;
                TimeOfDay -= (TimeOfDay / 24) * 24;

                /*float MusicObscure = Mathf.Clamp(1f - (SwimDepth * 2f), 0f, 1f);
                if (GameObject.Find("MainCanvas").GetComponent<CanvasScript>().DialogedMob != null) {
                    foreach (GameObject Music in Musics) {
                        if (Music.name == "M_Bossa Antigua" && MainPlayer.State == 1) {
                            if (Music.GetComponent<AudioSource>().isPlaying == false) {
                                Music.GetComponent<AudioSource>().Play();
                            }
                        } else {
                            if (Music.GetComponent<AudioSource>().isPlaying == true) {
                                Music.GetComponent<AudioSource>().Stop();
                            }
                        }
                    }
                } else {
                    foreach (GameObject Music in Musics) {
                        if (((Music.name == Map_Biome.Music && TimeOfDay != 0) || (Music.name == "Lightless Dawn" && TimeOfDay == 0)) && MainPlayer.State == 1) {
                            if (Music.GetComponent<AudioSource>().isPlaying == false) {
                                Music.GetComponent<AudioSource>().Play();
                            }
                            Music.GetComponent<AudioSource>().volume = Mathf.Clamp((RoundTime - 30f) / 10f, 0f, 1f) * 0.5f * MusicObscure;
                        } else {
                            if (Music.GetComponent<AudioSource>().isPlaying == true) {
                                Music.GetComponent<AudioSource>().Stop();
                            }
                        }
                    }
                }*/



            } else if (RoundState == "Nuked") {

                NukeObj.SetActive(true);
                NukeObj.transform.localScale = new Vector3(NukeDistance, 1f, NukeDistance);
                GameObject.Find("Sun").transform.position = NukeObj.transform.position + Vector3.up * 250f;
                GameObject.Find("Sun").transform.LookAt(Vector3.zero);
                NukeDistance += Time.deltaTime * 25f;

                if (MainPlayer.Radioactivity >= -1f && MainPlayer.IsHS == false) {
                    MainPlayer.Radioactivity += Time.deltaTime;
                }

                if (Vector3.Distance(MainPlayer.transform.position, NukePosition) < NukeDistance) {
                    MainPlayer.Hurt(MainPlayer.Health[1], "Nuke", false, NukePosition);
                }
                foreach (GameObject Mob in GameObject.FindGameObjectsWithTag("Mob")) {
                    if (Vector3.Distance(Mob.transform.position, NukePosition) < NukeDistance) {
                        Mob.GetComponent<MobScript>().Hurt(Mob.GetComponent<MobScript>().MobHealth[0], null, true, Vector3.zero, "Nuked");
                    }
                }

                if (GameObject.Find("Sun").GetComponent<Light>().intensity > 1f) {
                    GameObject.Find("Sun").GetComponent<Light>().intensity = Mathf.Lerp(GameObject.Find("Sun").GetComponent<Light>().intensity, 1f, 0.01f);
                    GameObject.Find("MainCamera").GetComponent<Camera>().backgroundColor = Color32.Lerp(new Color32(75, 25, 0, 255), new Color32(255, 255, 255, 255), (GameObject.Find("Sun").GetComponent<Light>().intensity - 1f) / 9f);
                }

                // Ambient sounds
                foreach (GameObject Ambient in Ambients) {
                    if (Ambient.name == "NukeAmbience") {
                        Ambient.GetComponent<AudioSource>().volume = 1f;
                    } else {
                        Ambient.GetComponent<AudioSource>().volume = 0f;
                    }
                }

                // Music
                /*foreach (GameObject Music in Musics) {
                    if (Music.name == "Corruption" && MainPlayer.State == 1) {
                        if (Music.GetComponent<AudioSource>().isPlaying == false) {
                            Music.GetComponent<AudioSource>().Play();
                        }
                    } else {
                        if (Music.GetComponent<AudioSource>().isPlaying == true) {
                            Music.GetComponent<AudioSource>().Stop();
                        }
                    }
                }*/

            } else if (RoundState == "TealState") {

                /*foreach (GameObject Music in Musics) {
                    if (Music.name == "Almost New" && MainPlayer.State == 1) {
                        if (Music.GetComponent<AudioSource>().isPlaying == false) {
                            Music.GetComponent<AudioSource>().Play();
                        }
                    } else {
                        if (Music.GetComponent<AudioSource>().isPlaying == true) {
                            Music.GetComponent<AudioSource>().Stop();
                        }
                    }
                }*/

            } else if (RoundState == "BeforeWave") {

                if (RoundTime > 0f) {
                    RoundTime -= Time.deltaTime;
                    if (RoundTime < 5f) {
                        if(GS.SkyboxType == 2) AmbientSet("Horde");
                    } else {
                        CS.MMsafe = 1f;
                    }
                    if (SetShops == true) {
                        SetShops = false;

                        Random.InitState(GS.RoundsSeed + GS.Round);

                        // Clean From Items
                        foreach (GameObject CleanItem in GameObject.FindGameObjectsWithTag("Item")) {
                            Destroy(CleanItem);
                        }
                        foreach (GameObject CleanItem in GameObject.FindGameObjectsWithTag("HordeDrop")) {
                            Destroy(CleanItem);
                        }
                        foreach (RagdollScript CleanItem in GameObject.FindObjectsOfType<RagdollScript>()) {
                            if (CleanItem.GetComponent<RagdollScript>().Freeze <= 0f) {
                                Destroy(CleanItem.gameObject);
                            }
                        }

                        if (GS.GetComponent<GameScript>().Round > 1) {
                            DifficultySliderA = Mathf.Clamp(GS.Round / (55f - (GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty) * 5f)), 0f, 1f);
                        } else {
                            DifficultySliderA = 0;
                        }
                        float DifficultyDifference = 1f;
                        if (GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty) == 1) {
                            DifficultyDifference = 0.5f;
                        } else if (GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty) == 2) {
                            DifficultyDifference = 1f;
                        } else if (GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty) == 3) {
                            DifficultyDifference = 2f;
                        } else if (GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty) == 4 || GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty) == 5) {
                            DifficultyDifference = 3f;
                        }
                        HordeVariables = new int[] {
                            (int)(Mathf.Lerp(10f, 100f, DifficultySliderA) * DifficultyDifference),
                            (int)(Mathf.Lerp(5f, 30f, DifficultySliderA)),
                            (int)Mathf.Clamp((DifficultySliderA * 3f) * 100f, 0f, 100f),
                            (int)Mathf.Clamp((DifficultySliderA * 3f) * 100f, 0f, 100f)
                        };
                        if (GS.Platform == 2 && HordeVariables[1] > 10f) {
                            HordeVariables[1] = 10;
                        }
                        foreach (GameObject GetInt in GameObject.FindGameObjectsWithTag("Interactable")){
                            if (GetInt.GetComponent<InteractableScript>().Variables.GetInt(JType.ID) == 5) {
                                int pickItem = Random.Range(0, GetInt.GetComponent<InteractableScript>().SelectedModel.transform.GetChild(1).childCount);//(int)Mathf.Clamp(GS.SeedPerlin2D(GS.RoundSeed, GetInt.transform.position.x + GS.Round, GetInt.transform.position.y + GS.Round) * GetInt.GetComponent<InteractableScript>().SelectedModel.transform.GetChild(1).childCount, 0f, GetInt.GetComponent<InteractableScript>().SelectedModel.transform.GetChild(1).childCount - 0.1f);
                                if (GS.Round <= 1 && (pickItem == 3 || pickItem == 4 || pickItem == 6 || pickItem == 7 || pickItem == 8)) {
                                    pickItem = 0;
                                }
                                GetInt.GetComponent<InteractableScript>().Interaction("SetItem", pickItem);
                            } else if (GetInt.GetComponent<InteractableScript>().Variables.GetInt(JType.ID) == 4) {
                                for (int AddTradeOptions = 5; AddTradeOptions >= 0; AddTradeOptions--) {
                                    List<int> AvailableOffers = new List<int>();
                                    //int WhichCategory = (int)(Mathf.PerlinNoise(GS.GetComponent<GameScript>().LandSeed.y + GS.GetComponent<GameScript>().Round + (float)AddTradeOptions, GS.GetComponent<GameScript>().LandSeed.y + GS.GetComponent<GameScript>().Round + (float)AddTradeOptions) * 3.9f);
                                    //int WhichCategory = (int)Random.Range(0f, 3.9f);
                                    int WhichCategory =  Random.Range(0, 6);//(int)(Mathf.Clamp(GS.SeedPerlin2D(GS.RoundSeed, (int)GetInt.transform.position.x + GS.Round + AddTradeOptions, (int)GetInt.transform.position.y + GS.Round + AddTradeOptions), 0f, 1f) * 5.9f);
                                    if (WhichCategory <= 2) {
                                        foreach (int GetWeapon in Weapons) {
                                            AvailableOffers.Add(GetWeapon);
                                        }
                                    } else if (WhichCategory == 3) {
                                        foreach (int GetAttachment in AttachmentItems) {
                                            AvailableOffers.Add(GetAttachment);
                                        }
                                    } else if (WhichCategory == 4) {
                                        foreach (int GetHealingItems in HealingItems) {
                                            AvailableOffers.Add(GetHealingItems);
                                        }
                                    } else if (WhichCategory == 5) {
                                        AvailableOffers.Add(80);
                                        AvailableOffers.Add(81);
                                    }

                                    float PickBargain = Random.value;
                                    float PickPrice = Random.value;

                                    GetInt.GetComponent<InteractableScript>().TradeOptions[AddTradeOptions] = AvailableOffers.ToArray()[(int)(PickBargain * AvailableOffers.ToArray().Length - 0.1f)];
                                    GetInt.GetComponent<InteractableScript>().TradePrices[AddTradeOptions] = (int)(Mathf.Lerp(5f, 100f, DifficultySliderA) + (PickPrice * Mathf.Lerp(20f, 750f, DifficultySliderA)));
                                }
                            }
                        }
                    }
                } else {
                    DifficultySliderA = Mathf.Clamp(GS.Round / (25f - (GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty) * 2f)), 0f, 1f);
                    HordeAmount = HordeVariables[0];
                    Odds = 2;
                    RoundState = "HordeWave";
                    AmbientSet("Horde");
                }

                // Ambiences
                foreach (GameObject Ambient in Ambients) {
                    if (Ambient.name == Map_Horde.Ambience) {
                        Ambient.GetComponent<AudioSource>().volume = 1f;
                    } else {
                        Ambient.GetComponent<AudioSource>().volume = 0f;
                    }
                }

                // Music
                /*foreach (GameObject Music in Musics) {
                    if (Music.name == Map_Horde.Music && MainPlayer.State == 1) {
                        if (Music.GetComponent<AudioSource>().volume > 0f) {
                            Music.GetComponent<AudioSource>().volume -= Time.deltaTime/10f;
                        }
                    } else {
                        Music.GetComponent<AudioSource>().Stop();
                    }
                }*/

            } else if (RoundState == "HordeWave") {

                int BAmountOfHorde = 0;
                foreach (GameObject MutantFound in GameObject.FindGameObjectsWithTag("Mob")) {
                    if (MutantFound.GetComponent<MobScript>().State == 0) {
                        BAmountOfHorde += 1;
                    }
                }

                if (HordeSpawnCooldown > 0f) {
                    HordeSpawnCooldown -= Time.deltaTime;
                } else if (HordeAmount > 0 && BAmountOfHorde < HordeVariables[1]) {
                    GameObject NewCustomer = Instantiate(MobPrefab) as GameObject;
                    GameObject CustomerSpawnPoint = Map_Horde.HordeSpawnPoints[(int)Random.Range(0, Map_Horde.HordeSpawnPoints.Length - 0.1f)];
                    NewCustomer.transform.position = CustomerSpawnPoint.transform.position;
                    NewCustomer.GetComponent<MobScript>().AiMovePosition = NewCustomer.transform.position;
                    NewCustomer.GetComponent<MobScript>().CurrentWaypoint = CustomerSpawnPoint;
                    HordeAmount -= 1;
                    if (Odds == 1 && HordeVariables[3] > 0f) {
                        int[] MutantTypes = new int[] { 1, 4, 5, 6, 7, 9, 10, 11, 12, 13 };
                        NewCustomer.GetComponent<MobScript>().TypeOfMob = MutantTypes[(int)Random.Range(0f, MutantTypes.Length - 0.1f)];
                        Odds = (int)Mathf.Round(HordeVariables[0] / (HordeVariables[0] * (HordeVariables[3] / 100f)));
                    } else  {
                        NewCustomer.GetComponent<MobScript>().TypeOfMob = 1;
                        Odds -= 1;
                        
                    }
                    HordeSpawnCooldown = 5.5f - GS.RoundSetting.GetInt(JType.RoundSettings_Difficulty);
                }

                if (HordeAmount <= 0f && BAmountOfHorde <= 0f) {
                    GS.Round += 1;
                    GS.Money += 10 * GS.Round;
                    GS.AddToScore(10*GS.Round);
                    SetShops = true;
                    RoundTime = 60f;
                    RoundState = "BeforeWave";
                    MainPlayer.InvEq_save();
                    MainPlayer.Buffs("");
                    SpecialEvent("SaveHordeProgress");
                    GameObject.Find("MainCanvas").GetComponent<CanvasScript>().Flash(new Color32(255, 255, 255, 255), new float[]{4f, 4f});
                    GameObject.Find("MainCanvas").GetComponent<CanvasScript>().RoundStartInfo.transform.GetChild(0).GetComponent<Text>().color = new Color(1f, 1f, 1f, 1f);
                    GameObject.Find("MainCanvas").GetComponent<CanvasScript>().RoundStartInfo.transform.GetChild(1).GetComponent<Text>().color = new Color(1f, 1f, 1f, 1f);
                    GS.SetText(GameObject.Find("MainCanvas").GetComponent<CanvasScript>().RoundStartInfo.transform.GetChild(0).GetComponent<Text>(), "Wave survived!", "Fala przeżyta!");
                    GS.SetText(GameObject.Find("MainCanvas").GetComponent<CanvasScript>().RoundStartInfo.transform.GetChild(1).GetComponent<Text>(), "Money +" + (10 * GS.Round), "Pieniądze +" + (10 * GS.Round));

                    AmbientSet("Horde");

                    for (int RagdollsToClean = (int)Mathf.Clamp(GameObject.FindObjectsOfType<RagdollScript>().Length - 5, 0f, Mathf.Infinity); RagdollsToClean > 0; RagdollsToClean --) {
                        Destroy(GameObject.FindObjectOfType<RagdollScript>().gameObject);
                    }

                }

                // Music
                /*foreach (GameObject Music in Musics) {
                    if (Music.name == Map_Horde.Music && MainPlayer.State == 1) {
                        if (Music.GetComponent<AudioSource>().isPlaying == false || Music.GetComponent<AudioSource>().volume <= 0f) {
                            Music.GetComponent<AudioSource>().Play();
                            Music.GetComponent<AudioSource>().time = 0f;
                        }
                    } else {
                        if (Music.GetComponent<AudioSource>().isPlaying == true) {
                            Music.GetComponent<AudioSource>().Stop();
                        }
                    }
                }*/

            }

            if (TealState == 1) {
                TealState = 2;
                RoundState = "TealState";
                NukeObj.SetActive(false);
                AmbientSet("TealState");
                foreach (GameObject MobRemove in GameObject.FindGameObjectsWithTag("Mob")) {
                    Destroy(MobRemove);
                }
                RoundTime = 0f;
            }

            if (IsSwimming[0] == true && TealState != 2) {

                AmbientSet("Swimming");
                if (QualitySettings.GetQualityLevel() > 0) {
                    MainPlayer.Bubbles.SetActive(true);
                    ParticleSystem.MainModule SetCol = MainPlayer.Bubbles.GetComponent<ParticleSystem>().main;
                    SetCol.startColor = RenderSettings.fogColor;
                }

            } else if (IsSwimming[1] == true && TealState != 2) {

                IsSwimming[1] = false;
                AmbientSet("Normal");
                MainPlayer.Bubbles.SetActive(false);

            }

            // Suns
            Light Sun = null;
            Light SubSun = null;
            if(GameObject.Find("Sun")) {Sun = GameObject.Find("Sun").GetComponent<Light>(); SubSun = GameObject.Find("Sun").transform.GetChild(0).GetComponent<Light>();}
            if (Sun && Sun.transform.GetChild(0) != null) {
                if (QualitySettings.GetQualityLevel() != 0) {
                    bool InShadows = true;
                    if (GameObject.FindGameObjectWithTag("Player") != null) {
                        SubSun.transform.position = GameObject.FindGameObjectWithTag("Player").transform.position + (Sun.transform.forward * -1000f);
                        SubSun.transform.LookAt(GameObject.FindGameObjectWithTag("Player").transform.position);
                    }
                    Ray CheckForShadow = new Ray(SubSun.transform.position, SubSun.transform.forward);
                    RaycastHit CheckForShadowHIT;
                    if (Physics.Raycast(CheckForShadow, out CheckForShadowHIT, Mathf.Infinity)) {
                        if (CheckForShadowHIT.collider.tag == "Player") {
                            InShadows = false;
                        }
                    }
                    SunHidden = InShadows;
                    if (InShadows == false) {
                        if (SubSun.intensity != Sun.intensity || SubSun.color != Sun.color) {
                            SubSun.color = Sun.color;
                            SubSun.intensity = Mathf.MoveTowards(SubSun.intensity, Sun.intensity, 0.06f * (Time.deltaTime * 50f));
                        }
                    } else {
                        if (SubSun.intensity != 0f || SubSun.color != Sun.color) {
                            SubSun.color = Sun.color;
                            SubSun.intensity = Mathf.MoveTowards(SubSun.intensity, 0f, 0.06f * (Time.deltaTime * 50f));
                        }
                    }
                } else if (SubSun.intensity != Sun.intensity || SubSun.color != Sun.color) {
                    SubSun.color = Sun.color;
                    SubSun.intensity = 1f;
                }
            }

        }
		
	}

    void LateUpdate(){

        if(MainPlayer) {
            SkyboxObj.transform.position = MainPlayer.MainCamera.position;

            // Skybox control
            for(int SC = 0; SC < SkyboxObj.transform.GetChild(1).childCount; SC ++){
                GameObject SkyboxChild = SkyboxObj.transform.GetChild(1).GetChild(SC).gameObject;
                if(SkyboxChild.name == "Fog") {
                    SkyboxChild.transform.eulerAngles = new Vector3(0f, MainPlayer.MainCamera.eulerAngles.y, 0f);
                    SkyboxChild.transform.GetChild(0).GetComponent<MeshRenderer>().material.color = RenderSettings.fogColor;
                    SkyboxChild.transform.localScale = new Vector3(
                        1f, Mathf.Lerp(FogSizes.y, FogSizes.x, Quaternion.Angle(SkyboxChild.transform.rotation, SkyboxObj.transform.rotation) / 180f), 1f
                    );
                } else if (SkyboxChild.name == "Clouds1" || SkyboxChild.name == "Clouds2"){
                    float CRotation = GS.FixedPerlinNoise(GS.Round + (Time.time / 10000f) + (TimeOfDay[1] / 100f), GS.Round + (Time.time / 10000f)) * 360f;
                    float CAlpha = GS.FixedPerlinNoise(GS.Round + (Time.time / 10000f), GS.Round + (Time.time / 10000f) + (TimeOfDay[1] / 100f)) * 0.75f;
                    if(SkyboxChild.name == "Clouds1"){
                        CRotation = GS.FixedPerlinNoise(GS.Round + (Time.time / 20000f), -GS.Round + (Time.time / 20000f) + (TimeOfDay[1] / 200f)) * 360f;
                        CAlpha = GS.FixedPerlinNoise(-GS.Round + (Time.time / 20000f) + (TimeOfDay[1] / 200f), GS.Round + (Time.time / 20000f)) * 0.75f;
                    }
                    SkyboxChild.transform.localEulerAngles = new Vector3(90f, 0f, CRotation);
                    Color SetAlpha = SkyboxChild.GetComponent<SpriteRenderer>().color;
                    if(SkyboxChild.name == "Clouds2") SetAlpha.a = Mathf.Lerp(1f, 0f, (Sunnyness-0.5f)*4f ) * CAlpha;
                    else if(SkyboxChild.name == "Clouds1") SetAlpha.a = Mathf.Lerp(1f, 0f, Sunnyness * 2f) * CAlpha;
                    SkyboxChild.GetComponent<SpriteRenderer>().color = SetAlpha;
                } else if (SkyboxChild.name == "Sun" || SkyboxChild.name == "Nuke"){
                    if(QualitySettings.GetQualityLevel() != 0){
                        float AltSunnyness = Mathf.Clamp(Sunnyness, 0.25f, 0.5f); 
                        AltSunnyness = Mathf.Clamp(AltSunnyness, 0f, GameObject.Find("Sun").GetComponent<Light>().intensity);
                        float Blinding = 0f;
                        AltSunnyness = (AltSunnyness - 0.25f) / 0.25f;
                        Blinding = Mathf.Clamp((Vector3.Angle(SkyboxChild.transform.forward, GameObject.Find("MainCamera").transform.forward) - 135f) / 45f, 0f, GameObject.Find("Sun").transform.GetChild(0).GetComponent<Light>().intensity);
                        Blinding = Mathf.Clamp(Blinding, 0, (SkyboxChild.transform.eulerAngles.x - 10f) / 20f);
                        Blinding = Mathf.Clamp(Blinding, 0f, SkyboxChild.transform.GetChild(0).GetComponent<SpriteRenderer>().color.a);
                        Color BlindColor = SkyboxChild.transform.GetChild(1).GetComponent<SpriteRenderer>().color;
                        BlindColor.a = AltSunnyness * Blinding;
                        SkyboxChild.transform.GetChild(1).GetComponent<SpriteRenderer>().color = BlindColor;
                        if(SkyboxChild.name == "Nuke") {
                            SkyboxChild.transform.rotation = GameObject.Find("Sun").transform.rotation;
                            SkyboxChild.transform.eulerAngles = new Vector3(25f, SkyboxChild.transform.eulerAngles.y, SkyboxChild.transform.eulerAngles.z);
                        }
                    } else if (SkyboxChild.transform.GetChild(1).GetComponent<SpriteRenderer>().color.a > 0){
                        SkyboxChild.transform.GetChild(1).GetComponent<SpriteRenderer>().color = new Color32(0, 0, 0, 0);
                    }
                }
            }

            // Phantom plane control
            float3 offsets = new float3(
                MainPlayer.MainCamera.position.x / 250f,
                MainPlayer.MainCamera.position.y / 250f,
                MainPlayer.MainCamera.position.z / 250f
            );

            SkyboxPhantom.localPosition = new Vector3 (
                offsets.x * -.5f,
                offsets.y * -.5f,
                offsets.z * -.5f
            );
        }

    }

    public void SpecialEvent(string Event){
        if (Event == "Escape") {
            MainPlayer.InvEq_save();
            MainPlayer.Buffs("");
            GameObject.Find("MainCanvas").GetComponent<CanvasScript>().PauseMenu.LoadingTime = Random.Range(0.5f, 1f);
            GameObject.Find("MainCanvas").GetComponent<CanvasScript>().PauseMenu.AfterLoading = "f_EscapeMap";
            //GS.GetComponent<GameScript>().ChangeLevel("EscapeMap");
        } else if (Event == "Reset") {
            MainPlayer.InvEq_save();
            MainPlayer.Buffs("");
            GameObject.Find("MainCanvas").GetComponent<CanvasScript>().PauseMenu.LoadingTime = Random.Range(0.5f, 1f);
            GameObject.Find("MainCanvas").GetComponent<CanvasScript>().PauseMenu.AfterLoading = "f_ResetMap";
            //GS.GetComponent<GameScript>().ChangeLevel("ResetMap");
        } else if (Event == "GameOver") {
            MainPlayer.InvEq_save();
            MainPlayer.Buffs("");
            GameObject.Find("MainCanvas").GetComponent<CanvasScript>().PauseMenu.LoadingTime = Random.Range(0.5f, 1f);
            GameObject.Find("MainCanvas").GetComponent<CanvasScript>().PauseMenu.AfterLoading = "f_GameOver";
        } else if (Event == "SaveHordeProgress") {
            GS.RoundsSeed = Random.Range(int.MinValue / 2, int.MaxValue / 2);
            GS.HealthSave = new Vector2(MainPlayer.Health[0], MainPlayer.Health[1]);
            GS.PlayerSpeed = MainPlayer.Speed;

            GS.PlayerInvEq.CopyFrom(MainPlayer.InvEqCache);

            GS.MaxInventory = MainPlayer.MaxInventorySlots;
            GS.PlayerBuffs = MainPlayer.BuffsText;
            GS.SaveManipulation(GS.CurrentSave, 0);
        } else if (Event.Substring(0, 3) == "ESC"){

            bool screwFood = IsCausual || MainPlayer.Nicotined;

            if(MainPlayer.Food[0] <= 0f && !screwFood){

                MainPlayer.ReleaseCamera = 0f;
                int SelfEat = (int)Random.Range(1f, MainPlayer.FoodLimits[0]);
                MainPlayer.Hurt(SelfEat, "Canibalism", true, MainPlayer.transform.position);
                MainPlayer.Food[0] += SelfEat;

            } else {

                MainPlayer.State = 0;

                if (!screwFood) {

                    string[] Punishments = {"0", "012345"};
                    string[] Rewards = {"0", "012345"};

                    if(MainPlayer.Food[0] < MainPlayer.FoodLimits[0]){
                        // Hungry
                        SetScore(JType.RoundScore_Hunger, "0");
                        Punishments[0] = "1";
                    } else if(MainPlayer.Food[0] < MainPlayer.FoodLimits[1]){
                        // Normal
                        SetScore(JType.RoundScore_Hunger, "1");
                    } else if(MainPlayer.Food[0] < MainPlayer.Food[1]){
                        // Well fed
                        SetScore(JType.RoundScore_Hunger, "2");
                        Rewards[0] = "1";
                    } else {
                        // Full
                        SetScore(JType.RoundScore_Hunger, "3");
                        Rewards[0] = "2";
                    }

                    // Punish
                    for(int Punish = int.Parse(Punishments[0]); Punish > 0; Punish--){
                        int ReceivedPunish = (int)Random.Range(0f, Punishments[1].Length - 0.1f);

                        // Getting punishments
                        switch(Punishments[1].Substring(ReceivedPunish, 1)){
                            case "0":
                                // Lose items
                                SetScore(JType.RoundPunishment_ItemLost, "1");
                                int CheckThisOne = Random.Range(0, MainPlayer.MaxInventorySlots);
                                for(int Unlucky = MainPlayer.MaxInventorySlots; Unlucky > 0; Unlucky --){
                                    int offset = CheckThisOne + Unlucky;
                                    if(offset > MainPlayer.MaxInventorySlots) offset -= MainPlayer.MaxInventorySlots;
                                    if(MainPlayer.Inventory[offset].GetInt(JType.ID) != 0) {
                                        MainPlayer.Inventory[offset] = new (0,JTemplate.JustID);
                                        break;
                                    }
                                }
                                break;
                            case "1":
                                // Tired
                                int HowMuch = (int)Random.Range(5f, 25f);
                                MainPlayer.Tiredness = Mathf.Clamp(MainPlayer.Tiredness + HowMuch, 0, 75);
                                SetScore(JType.RoundPunishment_Tired, HowMuch.ToString());
                                break;
                            case "2":
                                // Wet
                                MainPlayer.Wet = 100;
                                SetScore(JType.RoundPunishment_Wet, "1");
                                break;
                            case "3":
                                // Damaged
                                float HealthToLose = Random.Range(0f, Mathf.Clamp(25f, MainPlayer.Health[0] - 1f, 25f));
                                MainPlayer.Health[0] -= HealthToLose;
                                SetScore(JType.RoundPunishment_Damaged, ((int)HealthToLose).ToString());
                                break;
                            case "4":
                                // NoAmmo
                                for(int LoseAmmo = 0; LoseAmmo < MainPlayer.MaxInventorySlots; LoseAmmo ++){
                                    if(MainPlayer.Inventory[LoseAmmo].Exists(JType.VariableA)) {
                                        float prevVarA = MainPlayer.Inventory[LoseAmmo].GetFloat(JType.VariableA);
                                        MainPlayer.Inventory[LoseAmmo].SetFloat(JType.VariableA, Mathf.Clamp01(prevVarA));
                                    }
                                }
                                SetScore(JType.RoundPunishment_NoAmmo, "1");
                                break;
                            case "5":
                                // Dirty
                                int HowMuchDirt = (int)Random.Range(5f, 25f);
                                MainPlayer.Dirty = Mathf.Clamp(MainPlayer.Dirty + HowMuchDirt, 0, 100);
                                SetScore(JType.RoundPunishment_Dirty, HowMuchDirt.ToString());
                                break;
                        }

                        if(ReceivedPunish == Punishments.Length - 1 && Punishments.Length > 1)
                            Punishments[1] = Punishments[1].Substring(0, ReceivedPunish);
                        else if (Punishments.Length > 1)
                            Punishments[1] = Punishments[1].Substring(0, ReceivedPunish) + Punishments[1].Substring(ReceivedPunish + 1);
                        else
                            break;

                    }

                    // Reward
                    for(int Reward = int.Parse(Rewards[0]); Reward > 0; Reward--){
                        int ReceiveReward = (int)Random.Range(0f, Rewards[1].Length - 0.1f);

                        // Getting punishments
                        switch(Rewards[1].Substring(ReceiveReward, 1)){
                            case "0":
                                // Random item
                                int ByThatMuch = (int)Random.Range(1f, 2.9f);
                                SetScore(JType.RoundReward_Item, ByThatMuch.ToString());
                                break;
                            case "1":
                                // Healed
                                SetScore(JType.RoundReward_Healed, "1");
                                MainPlayer.Health[0] = MainPlayer.Health[1];
                                break;
                            case "2":
                                // Adrenalined
                                SetScore(JType.RoundReward_Adrenaline, "1");
                                MainPlayer.Adrenaline = 100f;
                                break;
                            case "3":
                                // Treasure
                                SetScore(JType.RoundReward_Treasure, "1");
                                break;
                            case "4":
                                // Drunk
                                float DrunkBy = (int)Random.Range(25f, 75f);
                                MainPlayer.Drunkenness = DrunkBy;
                                SetScore(JType.RoundReward_Drunk, DrunkBy.ToString());
                                break;
                            case "5":
                                // Money
                                int MoneyGot = Random.Range(1, 11) * 5;
                                GS.Money += MoneyGot;
                                SetScore(JType.RoundReward_Money, MoneyGot.ToString());
                                break;
                        }

                        if(ReceiveReward == Rewards.Length - 1 && Rewards.Length > 1)
                            Rewards[1] = Rewards[1].Substring(0, ReceiveReward);
                        else if (Rewards.Length > 1)
                            Rewards[1] = Rewards[1].Substring(0, ReceiveReward) + Rewards[1].Substring(ReceiveReward + 1);
                        else
                            break;

                    }

                }

                MainPlayer.InvEq_save();
                MainPlayer.Buffs("");

                RoundState = Event;

            }

        }
    }

    void SetItemArrays() {

        FoodItems = new int[] { 1, 3, 4, 5, 6, 7, 8, 9, 10, 17, 18, 19, 20, 21, 70, 71, 72, 73, 74, 75, 76, 77, 78, 79, 80, 81, 82, 83, 84, 119, 120, 121, 122, 123, 161, 162, 163, 164, 165, 166, 167, 168, 169, 170, 194 };
        Utilities = new int[] { 2, 11, 12, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 85, 86, 87, 88, 89, 90, 91, 92, 93, 94, 95, 96, 97, 98, 99, 124, 125, 126, 127, 128, 129, 176, 177, 178, 179, 180};
        Weapons = new int[] { 14, 15, 16, 27, 28, 29, 31, 32, 34, 35, 36, 38, 40, 41, 42, 55, 56, 57, 58, 59, 60, 61, 62, 64, 65, 66, 67, 68, 69, 108, 109, 110, 111, 112, 113, 114, 115, 132, 133, 134, 135, 136, 137, 138, 139, 152, 153, 154, 155, 156, 157, 159, 160, 189, 190, 191, 192, 198};
        AmmoItems = new int[] { 30, 33, 37, 39, 63, 158 };
        HealingItems = new int[] { 22, 23, 24, 25, 26, 106, 107 };
        AttachmentItems = new int[] { 100, 101, 102, 103, 104, 105 };
        CraftingItems = new int[] { 140, 141, 142, 143, 144, 145, 146, 147, 171, 172, 173, 174, 175 };
        BuildingItems = new int[] { 148, 149, 150, 151 };
        PlantItems = new int[] { 181, 182, 183, 184, 185, 186, 187, 188};

        List<int> SetTotal = new List<int>();
        foreach (int GiveF in FoodItems) {
            SetTotal.Add(GiveF);
        }
        foreach (int GiveU in Utilities) {
            SetTotal.Add(GiveU);
        }
        foreach (int GiveW in Weapons) {
            SetTotal.Add(GiveW);
        }
        foreach (int GiveA in AmmoItems) {
            SetTotal.Add(GiveA);
        }
        foreach (int GiveH in HealingItems) {
            SetTotal.Add(GiveH);
        }
        foreach (int GiveAT in AttachmentItems) {
            SetTotal.Add(GiveAT);
        }
        TotalItems = SetTotal.ToArray();

        // Gun ID >> WhenStanding (Angle) > WhenWalking (Angle) > WhenwayOff (Angle) >> FiringMax (Angle) > FiringPerShot (Per cent) > RecoilY (Angle) > RecoilX (Angle)
        GunRecoilAndSpreadValues = new string[] {
        "029/010-030-060/040-002/050-050",
        "031/020-040-060/100-002/050-050",
        "032/010-040-060/100-010/450-010",
        "034/005-020-100/020-010/050-025",
        "035/050-060-100/150-010/300-050",
        "036/020-030-040/020-002/015-025",
        "038/010-050-100/100-001/060-060",
        "996/010-050-100/100-001/060-060",
        "040/050-060-100/150-003/300-050",
        "041/030-040-040/020-002/015-025",
        "042/005-030-080/080-001/040-040",
        "055/020-030-040/020-002/015-025",
        "056/005-030-080/040-002/300-010",
        "057/020-060-100/100-001/060-060",
        "058/040-050-050/030-001/020-030",
        "059/002-030-060/060-001/040-040",
        "060/007-040-100/100-001/080-080",
        "061/050-060-100/100-003/450-450",
        "062/010-100-200/020-001/075-100",
        "064/020-100-200/010-001/030-050",
        "065/000-050-100/010-010/300-010",
        "113/015-060-100/000-000/300-050",
        "135/020-050-100/050-001/010-020",
        "137/005-030-080/040-002/020-020",
        "157/030-060-120/040-000/300-050",
        "159/000-030-060/000-000/300-050",
        "160/030-060-120/100-001/060-060",};
    }

    public Vector4 ReceiveGunSpred(int GunID, float MaxSpeed, float Spread) {

        Spread = Mathf.Clamp(Spread, 0f, 1f);
        MaxSpeed = Mathf.Clamp(MaxSpeed, 0f, 2f);

        // x > Received gun spread (Angle)
        // y > gun spread to add (Per cent)
        // z > Recoil Y (Angle.y)
        // w > Recoil X (Angle.x)

        float[] GRASValues = new float[] { 0, 0, 0, 0, 0, 0, 0, 0 };
        foreach (string CheckGRAS in GunRecoilAndSpreadValues) {
            if (int.Parse(CheckGRAS.Substring(0, 3)) == GunID) {
                GRASValues[0] = int.Parse(CheckGRAS.Substring(4, 3)); // When standing
                GRASValues[1] = int.Parse(CheckGRAS.Substring(8, 3)); // When walking
                GRASValues[2] = int.Parse(CheckGRAS.Substring(12, 3)); // When way off
                GRASValues[3] = int.Parse(CheckGRAS.Substring(16, 3)); // Firing max
                GRASValues[4] = int.Parse(CheckGRAS.Substring(20, 3)); // Firing per shot
                GRASValues[5] = int.Parse(CheckGRAS.Substring(24, 3)); // Recoil Y
                GRASValues[6] = int.Parse(CheckGRAS.Substring(28, 3)); // Recoil X
            }
        }

        float SpreadCausedBySpread = 0f;
        float SpreadCausedByMovement = 0f;

        SpreadCausedBySpread = GRASValues[3] * Spread;
        if (MaxSpeed <= 1f) {
            SpreadCausedByMovement = Mathf.Lerp(GRASValues[0], GRASValues[1], MaxSpeed);
        } else {
            SpreadCausedByMovement = Mathf.Lerp(GRASValues[1], GRASValues[2], MaxSpeed - 1f);
        }

        return new Vector4((SpreadCausedBySpread + SpreadCausedByMovement) / 10f, GRASValues[4] / 10f, GRASValues[5] / 10f, GRASValues[6] / 10f);

    }

    public void Attack(string[] Args, Vector3 From, Vector3 To, GameObject Attacker = null, GameObject Slimend = null, GameObject BulletChamber = null){

        GameObject ThisAttack = GeneralAttack;
        switch(Args[0]){
            case "Flashlight": case "Knife": case  "Bayonet": case  "Crowbar": case  "FireAxe": case  "Machete": case  "BaseballBat": case "SapphireSpear": case "Katana": case "Spear": case "Shovel": case "FryingPan": case "Sledgehammer": case "Plunger": case "Chainsaw": case "MutantBite": case "StrongMutantBite": case "StoneAxe": case "Fokos": case "Sword": case "Pickaxe": case "Torch": case "Baton": case "Boomwhacker": case "BoxingGloves": case "Bouquet": case "Prod":
                ThisAttack = InvisibleAttack;
                break;
            case "Colt": case  "Luger": case "Revolver": case "HunterRifle": case "DBShotgun": case "Thompson": case "AK-47": case "Shotgun": case "MP5": case "M4": case "Sten": case "Garand": case "GarandR": case "Famas": case "Uzi": case "G3": case "Scar": case "SPAS": case "SAW": case "Minigun": case "MosinNagant": case "Musket": case "G18": case "M1Carbine": case "Flintlock": case "BakerRifle": case "NockGun":
                ThisAttack = GunAttack;
                break;
            default:
                ThisAttack = GeneralAttack;
                break;
        }
        
        GameObject Attack = Instantiate(ThisAttack) as GameObject;
        Attack.transform.position = From;
        Attack.transform.LookAt(From + To);
        Attack.GetComponent<AttackScript>().GunName = Args[0];
        Attack.GetComponent<AttackScript>().Attacker = Attacker;
        Attack.GetComponent<AttackScript>().Slimend = Slimend;
        Attack.GetComponent<AttackScript>().BulletChamber = BulletChamber;

        // Additional arguments
        // TODO: Turn this into JClass
        bool ClampDP = true;
        for(int ScanArg = 1; ScanArg < Args.Length; ScanArg ++){
            if(GS.ExistSemiClass(Args[ScanArg], "Inventory")) 
                Attack.GetComponent<AttackScript>().WchichItemWasHeld = int.Parse(GS.GetSemiClass(Args[ScanArg], "Inventory"), CultureInfo.InvariantCulture);
            if(GS.ExistSemiClass(Args[ScanArg], "Power")) 
                Attack.GetComponent<AttackScript>().DrunknessPower = float.Parse(GS.GetSemiClass(Args[ScanArg], "Power"), CultureInfo.InvariantCulture);
            if(GS.ExistSemiClass(Args[ScanArg], "GunSpread")) 
                Attack.GetComponent<AttackScript>().SpecialGunSpread = float.Parse(GS.GetSemiClass(Args[ScanArg], "GunSpread"), CultureInfo.InvariantCulture);
            if(GS.ExistSemiClass(Args[ScanArg], "MeleeDurability")) 
                Attack.GetComponent<AttackScript>().MeleeDurability = float.Parse(GS.GetSemiClass(Args[ScanArg], "MeleeDurability"), CultureInfo.InvariantCulture);
            if(Args[ScanArg] == "HideGunFire") 
                Attack.GetComponent<AttackScript>().GunFire = false;
            if(GS.ExistSemiClass(Args[ScanArg], "Boomwhacker")) 
                Attack.GetComponent<AttackScript>().BoomwhackerScale = int.Parse(GS.GetSemiClass(Args[ScanArg], "Boomwhacker"), CultureInfo.InvariantCulture);
            if(Args[ScanArg] == "Ricochet" || Args[ScanArg] == "Penetration"){
                Attack.GetComponent<AttackScript>().DrunknessPower = Mathf.Clamp(Attack.GetComponent<AttackScript>().DrunknessPower / 2f, 0f, 1f);
                Attack.GetComponent<AttackScript>().PenetrationStatus = Args[ScanArg];
                ClampDP = false;
            }
            if(Args[ScanArg] == "CanHurtSelf") 
                Attack.GetComponent<AttackScript>().CanHurtSelf = true;
            if(Args[ScanArg] == "IsSilenced") 
                Attack.GetComponent<AttackScript>().IsSilenced = true;
        }
        if(ClampDP) Attack.GetComponent<AttackScript>().DrunknessPower = Mathf.Clamp(Attack.GetComponent<AttackScript>().DrunknessPower, 1f, Mathf.Infinity);

        // querrying
        if(AttackQuerry[AttackQuerryID] == null){
            AttackQuerry[AttackQuerryID] = Attack;
        } else {
            Destroy(AttackQuerry[AttackQuerryID]);
            AttackQuerry[AttackQuerryID] = Attack;
        }
        AttackQuerryID = (AttackQuerryID+1)%10;

    }

    public void SetScore(JType scoreType, string Score){

        bool Permission = true;

        if(Permission){
            int value = Score.StartsWith("/+") ? int.Parse(Score.Substring(2), CultureInfo.InvariantCulture) : int.Parse(Score, CultureInfo.InvariantCulture);
            TempStats.SetInt(scoreType, value, Score.StartsWith("/+") ? Maths.Add : Maths.Set);
            GS.PlaythroughStats.SetInt(scoreType, value, Score.StartsWith("/+") ? Maths.Add : Maths.Set);
        }

    }

    public void AmbientSet(string WhatSet) {

        bool Default = true;
        bool HasSet = false;
        string WhichSkybox = "";
        if (RoundState == "TealState" || RoundState == "Nuked") {
            Default = false;
        }
        if(WhatSet == "Normal" && GS.GameModePrefab.x == 1) WhatSet = "Horde";

        AtmosphereConfig Atmosphere = Map_Biome ? Map_Biome.Atmospheres[Map_BiomeAtmosphere] : null;
        Color32 FogColor = new Color32(0, 0, 0, 0);
        Color32 SkyColor = new Color32(0, 0, 0, 0);
        Color32 CloudColor = new Color32(0, 0, 0, 0);
        Color32[] SunColors = new Color32[2];
        Color32 AmbientColor = new Color32(0, 0, 0, 0);
        Color32 PostProcessingColor = new Color32(0, 0, 0, 0);
        Vector4 PPV = Vector4.zero;
        float[] ColorLerpValues = new float[]{0f, 0f, 0f};
        Vector3 SunRotation = new Vector3(45f, 45f, 0f);

        float SunPower = Sunnyness;
        SunPower = Sunnyness > .5f ? 1f : 0f;//Mathf.Lerp(0f, 1f, (Sunnyness - 0.2f) / 0.3f);
        if(TimeOfDay[1] > 390 && TimeOfDay[1] < 420f) SunPower *= ((TimeOfDay[1] - 390) / 30f);
        else if(TimeOfDay[1] > 1140 && TimeOfDay[1] < 1200) SunPower *= (1f - ((TimeOfDay[1] - 1140) / 60f));
        else if((TimeOfDay[1] >= 1200 && TimeOfDay[1] <= 1260) || (TimeOfDay[1] >= 360f && TimeOfDay[1] <= 390)) SunPower = 0f;

        if(Map_Biome && (WhatSet == "Normal" || WhatSet == "NormalEnding" || WhatSet == "Swimming")){
            if(Default){
                if(TimeOfDay[1] >= 360f && TimeOfDay[1] <= 480){
                    // Morning NIGHT-DUSK-DAY
                    if(TimeOfDay[1] < 360f) ColorLerpValues = new float[]{2f, 1f, ((float)TimeOfDay[1] - 360f) / 60f};
                    else ColorLerpValues = new float[]{1f, 0f, ((float)TimeOfDay[1] - 360f) / 60f};
                    DrawDistance = Mathf.Lerp(
                        Mathf.Lerp(Atmosphere.FogDistance.z, Atmosphere.FogDistance.w, Sunnyness),
                        Mathf.Lerp(Atmosphere.FogDistance.x, Atmosphere.FogDistance.y, Sunnyness),
                        ((float)TimeOfDay[1] - 360f) / 60f
                    );
                    SunRotation = Vector3.Lerp(new Vector3(0, -90, 0f), new Vector3(30f, -45f, 0f), (TimeOfDay[1] - 360f) / 120f);
                } else if (TimeOfDay[1] > 480 && TimeOfDay[1] < 1080){
                    // Day
                    ColorLerpValues = new float[]{0f, 0f, 0f};
                    DrawDistance = Mathf.Lerp(Atmosphere.FogDistance.x, Atmosphere.FogDistance.y, Sunnyness);

                    if(TimeOfDay[1] < 750) SunRotation = Vector3.Lerp(new Vector3(30f, -45, 0f), new Vector3(60f, 0, 0f), (TimeOfDay[1] - 480) / 270f);
                    else SunRotation = Vector3.Lerp(new Vector3(60f, 0, 0f), new Vector3(30f, 90f, 0f), (TimeOfDay[1] - 750) / 270f);
                } else if (TimeOfDay[1] >= 1080f && TimeOfDay[1] <= 1320f){
                    // Evening DAY-DUSK-NIGHT
                    if(TimeOfDay[1] < 1200f) ColorLerpValues = new float[]{0f, 1f, ((float)TimeOfDay[1] - 1080f) / 120f};
                    else ColorLerpValues = new float[]{1f, 2f, ((float)TimeOfDay[1] - 1200f) / 120f};
                    SunRotation = Vector3.Lerp(new Vector3(30f, 90f, 0f), new Vector3(0f, 135f, 0f), (TimeOfDay[1] - 1080) / 240f);
                    DrawDistance = Mathf.Lerp(
                        Mathf.Lerp(Atmosphere.FogDistance.x, Atmosphere.FogDistance.y, Sunnyness),
                        Mathf.Lerp(Atmosphere.FogDistance.z, Atmosphere.FogDistance.w, Sunnyness),
                        ((float)TimeOfDay[1] - 1080f) / 120f
                    );
                } else {
                    // Night
                    ColorLerpValues = new float[]{2f, 2f, 0f};
                    DrawDistance = Mathf.Lerp(Atmosphere.FogDistance.z, Atmosphere.FogDistance.w, Sunnyness);

                    if(TimeOfDay[1] > 1260) SunRotation = Vector3.Lerp(new Vector3(0f, -90f, 0f), new Vector3(60f, 0f, 0f), (TimeOfDay[1] - 1260) / 180f);
                    else SunRotation = Vector3.Lerp(new Vector3(60f, 0f, 0f), new Vector3(0f, 135f, 0f), TimeOfDay[1] / 480f);
                }
            }

            if(QualitySettings.GetQualityLevel() == 0)
                DrawDistance = Mathf.Clamp(DrawDistance, 0f, 50f);

            float fogSizeX = Mathf.Lerp( 
                Mathf.Lerp(Atmosphere.FogSize[(int)ColorLerpValues[0] + 3].x, Atmosphere.FogSize[(int)ColorLerpValues[1] + 3].x, ColorLerpValues[2]), 
                Mathf.Lerp(Atmosphere.FogSize[(int)ColorLerpValues[0]].x, Atmosphere.FogSize[(int)ColorLerpValues[1]].x, ColorLerpValues[2]), 
                Sunnyness);
            float fogSizeY = Mathf.Lerp( 
                Mathf.Lerp(Atmosphere.FogSize[(int)ColorLerpValues[0] + 3].y, Atmosphere.FogSize[(int)ColorLerpValues[1] + 3].y, ColorLerpValues[2]), 
                Mathf.Lerp(Atmosphere.FogSize[(int)ColorLerpValues[0]].y, Atmosphere.FogSize[(int)ColorLerpValues[1]].y, ColorLerpValues[2]), 
                Sunnyness);
            
            FogSizes = new (fogSizeX, fogSizeY);
            
            FogColor = Color32.Lerp( 
                Color32.Lerp(Atmosphere.FogColors[(int)ColorLerpValues[0] + 3], Atmosphere.FogColors[(int)ColorLerpValues[1] + 3], ColorLerpValues[2]), 
                Color32.Lerp(Atmosphere.FogColors[(int)ColorLerpValues[0]], Atmosphere.FogColors[(int)ColorLerpValues[1]], ColorLerpValues[2]), 
                Sunnyness);
            SkyColor = Color32.Lerp( 
                Color32.Lerp(Atmosphere.AtmosphereColors[(int)ColorLerpValues[0] + 3], Atmosphere.AtmosphereColors[(int)ColorLerpValues[1] + 3], ColorLerpValues[2]), 
                Color32.Lerp(Atmosphere.AtmosphereColors[(int)ColorLerpValues[0]], Atmosphere.AtmosphereColors[(int)ColorLerpValues[1]], ColorLerpValues[2]), 
                Sunnyness);
            CloudColor = Color32.Lerp(
                //Color32.Lerp(GitBI.CloudColors[(int)ColorLerpValues[0] + 3], GitBI.CloudColors[(int)ColorLerpValues[1] + 3], ColorLerpValues[2]),
                Color32.Lerp(Atmosphere.CloudColors[(int)ColorLerpValues[0] + 3], Atmosphere.CloudColors[(int)ColorLerpValues[1] + 3], ColorLerpValues[2]),
                Color32.Lerp(Atmosphere.CloudColors[(int)ColorLerpValues[0]], Atmosphere.CloudColors[(int)ColorLerpValues[1]], ColorLerpValues[2]),
                Sunnyness * 2f);
            SunColors[0] = Color32.Lerp(Atmosphere.SunColors[(int)ColorLerpValues[0]], Atmosphere.SunColors[(int)ColorLerpValues[1]], ColorLerpValues[2]);
            SunColors[1] = Color32.Lerp( 
                new Color32(0, 0, 0, 255), 
                Color32.Lerp(Atmosphere.SunColors[(int)ColorLerpValues[0]], Atmosphere.SunColors[(int)ColorLerpValues[1]], ColorLerpValues[2]), 
                Sunnyness*1.3f);
            AmbientColor = Color.Lerp(Atmosphere.AmbientColors[(int)ColorLerpValues[0]], Atmosphere.AmbientColors[(int)ColorLerpValues[1]], ColorLerpValues[2]) / (1f + (Sunnyness / 2f));
            PostProcessingColor = Color32.Lerp( 
                Color32.Lerp(Atmosphere.PostProcessingColors[(int)ColorLerpValues[0] + 3], Atmosphere.PostProcessingColors[(int)ColorLerpValues[1] + 3], ColorLerpValues[2]), 
                Color32.Lerp(Atmosphere.PostProcessingColors[(int)ColorLerpValues[0]], Atmosphere.PostProcessingColors[(int)ColorLerpValues[1]], ColorLerpValues[2]), 
                Sunnyness * 2f);
            PPV = Vector4.Lerp(
                Vector4.Lerp(Atmosphere.PostProcessingVariables[(int)ColorLerpValues[0] + 3], Atmosphere.PostProcessingVariables[(int)ColorLerpValues[1] + 3], ColorLerpValues[2]),
                Vector4.Lerp(Atmosphere.PostProcessingVariables[(int)ColorLerpValues[0]], Atmosphere.PostProcessingVariables[(int)ColorLerpValues[1]], ColorLerpValues[2]),
                Sunnyness * 2f);
        }

        if (WhatSet == "Normal" && Default == true && IsSwimming[0] == false) {
            GameObject.Find("MainCamera").GetComponent<Camera>().backgroundColor = FogColor;
            RenderSettings.fogColor = FogColor;
            GS.SetDrawDistance(GameObject.Find("MainCamera").GetComponent<Camera>(), DrawDistance);

            float ambientBias = Mathf.Lerp(.1f, .5f, Sunnyness);
            RenderSettings.ambientSkyColor = Color.Lerp(AmbientColor, SkyColor, ambientBias);
            RenderSettings.ambientEquatorColor = AmbientColor;
            RenderSettings.ambientGroundColor = Color.Lerp(AmbientColor, FogColor, ambientBias);

            GameObject.Find("Sun").transform.eulerAngles = SunRotation;
            GameObject.Find("Sun").GetComponent<Light>().color = SunColors[1];
            GameObject.Find("Sun").GetComponent<Light>().intensity = 1f;
            GameObject.Find("Sun").GetComponent<LightControlScript>().SetLight();
            DefPPC = PostProcessingColor;
            DefCST = new float[]{PPV.x, PPV.y, PPV.z, PPV.w};
            WhichSkybox = "Standard";
            HasSet = true;
        } else if (WhatSet == "NormalEnding" && Default == true) {
            float LerpValue = RoundTime / 30f;
            Sunnyness = Mathf.Clamp(Sunnyness, 0f, LerpValue);
            SkyColor = Color32.Lerp(new Color32(0, 0, 0, 0), SkyColor, (LerpValue + 0.25f) / 1.25f);
            AmbientColor = Color32.Lerp(new Color32(0, 0, 0, 255), AmbientColor, (LerpValue + 0.25f) / 1.25f);
            FogColor = Color32.Lerp(new Color32(0, 0, 0, 255), FogColor, (LerpValue + 0.25f) / 1.25f);
            CloudColor = Color.Lerp(FogColor, CloudColor, (LerpValue + 0.25f) / 1.25f);

            GameObject.Find("MainCamera").GetComponent<Camera>().backgroundColor = FogColor;
            RenderSettings.fogColor = FogColor;
            GS.SetDrawDistance(GameObject.Find("MainCamera").GetComponent<Camera>(), DrawDistance);

            float ambientBias = Mathf.Lerp(.1f, .5f, Sunnyness);
            RenderSettings.ambientSkyColor = Color.Lerp(AmbientColor, SkyColor, ambientBias);
            RenderSettings.ambientEquatorColor = AmbientColor;
            RenderSettings.ambientGroundColor = Color.Lerp(AmbientColor, FogColor, ambientBias);

            GameObject.Find("Sun").transform.eulerAngles = SunRotation;
            GameObject.Find("Sun").GetComponent<Light>().color = Color32.Lerp(new Color32(0, 0, 0, 255), SunColors[1], (LerpValue + 0.5f) / 1.5f);
            GameObject.Find("Sun").GetComponent<Light>().intensity = Mathf.Lerp(0f, 1f, (LerpValue + 0.5f) / 1.5f);
            GameObject.Find("Sun").GetComponent<LightControlScript>().SetLight();
            DefPPC = PostProcessingColor;
            DefCST = new float[]{PPV.x, PPV.y, PPV.z, PPV.w};
            WhichSkybox = "Standard";
            HasSet = true;
        } else if (WhatSet == "Horde"){
            float LerpValue = RoundTime / 5f;
            if(GS.SkyboxType < 2) LerpValue = 0f;

            FogColor = Color32.Lerp(Map_Horde.SkyColors[1], Map_Horde.SkyColors[0], LerpValue);
            GameObject.Find("MainCamera").GetComponent<Camera>().backgroundColor = FogColor;
            RenderSettings.fogColor = FogColor;
            GS.SetDrawDistance(GameObject.Find("MainCamera").GetComponent<Camera>(), Mathf.Lerp(Map_Horde.FogDistances[1], Map_Horde.FogDistances[0], LerpValue));
            
            float ambientBias = Mathf.Lerp(.1f, .5f, LerpValue);
            AmbientColor = Color32.Lerp(Map_Horde.AmbientColors[1], Map_Horde.AmbientColors[0], LerpValue);
            SkyColor = Color32.Lerp(Map_Horde.LightColors[1], Map_Horde.LightColors[0], LerpValue);
            RenderSettings.ambientSkyColor = Color.Lerp(AmbientColor, SkyColor, ambientBias);
            RenderSettings.ambientEquatorColor = AmbientColor;
            RenderSettings.ambientGroundColor = Color.Lerp(AmbientColor, FogColor, ambientBias);
            
            GameObject.Find("Sun").GetComponent<Light>().color = SkyColor;
            GameObject.Find("Sun").GetComponent<LightControlScript>().SetLight();
            DefPPC = Color.white;
            DefCST = new float[]{0f, 0f, 0f, 0f};
            
            WhichSkybox = "Plain";
            HasSet = true;
        } else if (WhatSet == "Swimming" && Default == true) {
            float SwimDepthA = SwimDepth;
            if (TimeOfDay[1] == 3) {
                SwimDepthA = Mathf.Lerp(SwimDepth, 1f, 0.5f);
            } else if (TimeOfDay[1] == 0) {
                SwimDepthA = 1f;
            }
            RenderSettings.fogColor = Color32.Lerp(FogColor, new Color32(0, 0, 25, 255), SwimDepthA);

            RenderSettings.ambientSkyColor = Color32.Lerp(SkyColor, new Color32(0, 0, 0, 255), SwimDepthA);
            RenderSettings.ambientEquatorColor = Color32.Lerp(AmbientColor, new Color32(0, 0, 0, 255), SwimDepthA);
            RenderSettings.ambientGroundColor = Color32.Lerp(FogColor, new Color32(0, 0, 0, 255), SwimDepthA);

            GameObject.Find("MainCamera").GetComponent<Camera>().backgroundColor = RenderSettings.fogColor;
            GameObject.Find("Sun").transform.eulerAngles = SunRotation;
            GameObject.Find("Sun").GetComponent<Light>().intensity = Mathf.Lerp(1f, 0f, SwimDepthA);
            GameObject.Find("Sun").GetComponent<Light>().color = Color.black;//Color32.Lerp(FogColor, new Color32(0, 0, 25, 255), SwimDepthA);
            GameObject.Find("Sun").GetComponent<LightControlScript>().SetLight();
            DefPPC = Color32.Lerp(FogColor, new Color32(125, 200, 255, 255), SwimDepthA);
            DefCST = new float[]{Mathf.Lerp(0f, 25f, SwimDepthA), Mathf.Lerp(0f, 100f, SwimDepthA), 0f, 0.5f};
            GS.SetDrawDistance(GameObject.Find("MainCamera").GetComponent<Camera>(), Mathf.Lerp(DrawDistance * 0.75f, 10f, SwimDepthA));
            WhichSkybox = "Plain";
            HasSet = true;
        } else if (WhatSet == "TealState") {
            GameObject.Find("MainCamera").GetComponent<Camera>().backgroundColor = new Color32(100, 175, 255, 255);
            RenderSettings.fogColor = GameObject.Find("MainCamera").GetComponent<Camera>().backgroundColor;
            GS.SetDrawDistance(GameObject.Find("MainCamera").GetComponent<Camera>(), 75f);

            RenderSettings.ambientSkyColor = new Color32(0, 0, 55, 255);
            RenderSettings.ambientEquatorColor = new Color32(0, 0, 55, 255);
            RenderSettings.ambientGroundColor = new Color32(0, 0, 55, 255);

            GameObject.Find("Sun").transform.eulerAngles = SunRotation;
            GameObject.Find("Sun").GetComponent<Light>().color = new Color32(0, 0, 255, 255);
            GameObject.Find("Sun").GetComponent<Light>().intensity = 0.5f;
            GameObject.Find("Sun").GetComponent<LightControlScript>().SetLight();
            DefPPC = new Color32(0, 125, 255, 255);
            DefCST = new float[]{50f, -50f, 0f, 0f};
            WhichSkybox = "Plain";
            HasSet = true;
        } else if (WhatSet == "Nuked" || (WhatSet == "Normal" && RoundState == "Nuked")) {
            GameObject.Find("MainCamera").GetComponent<Camera>().backgroundColor = new Color32(125, 75, 0, 255);
            RenderSettings.fogColor = GameObject.Find("MainCamera").GetComponent<Camera>().backgroundColor;
            GS.SetDrawDistance(GameObject.Find("MainCamera").GetComponent<Camera>(), 250f);
            RenderSettings.ambientLight = new Color32(255, 75, 0, 255);
            //GameObject.Find("Sun").transform.eulerAngles = SunRotation;
            GameObject.Find("Sun").GetComponent<Light>().color = new Color32(255, 155, 55, 255);
            GameObject.Find("Sun").GetComponent<Light>().intensity = 1f;
            GameObject.Find("Sun").GetComponent<LightControlScript>().SetLight();
            DefPPC = new Color32(255, 125, 125, 255);
            DefCST = new float[]{50f, 50f, 0f, 0.5f};
            WhichSkybox = "Nuked";
            HasSet = true;
        }
        if (GS.SkyboxType == 0) WhichSkybox = "Plain";

        if(HasSet){

            //SkyboxObj.transform.eulerAngles = new Vector3(0f, GameObject.Find("Sun").transform.eulerAngles.y - 180f, 0f);
            for(int GetSB = 1; GetSB < SkyboxObj.transform.childCount; GetSB ++){
                GameObject GotSkybox = SkyboxObj.transform.GetChild(GetSB).gameObject;
                if(GotSkybox.name == WhichSkybox){
                    GotSkybox.SetActive(true);
                    GotSkybox.transform.SetSiblingIndex(1);
                    string SkyboxImage = "Plain";

                    switch(WhichSkybox){
                        case "Standard":
                            GotSkybox.transform.GetChild(0).GetComponent<MeshRenderer>().material.color = SkyColor;
                            switch(Weather){
                                case 0: SkyboxImage = "ClearSky"; break;
                                case 1: SkyboxImage = "MostlyClearSky"; break;
                                case 2: SkyboxImage = "PartlyCloudy"; break;
                                case 3: case 4: case 5: SkyboxImage = "Cloudy"; break;
                            }
                            break;
                        case "Plain":
                            GotSkybox.transform.GetChild(0).GetComponent<MeshRenderer>().material.color = RenderSettings.fogColor;
                            SkyboxImage = "Plain";
                            break;
                        case "Nuked":
                            GotSkybox.transform.GetChild(0).GetComponent<MeshRenderer>().material.color = Color.white;
                            SkyboxImage = "Nuked";
                            break;
                    }

                    foreach(Texture SetSkybox in SkyboxImages){
                        if(SetSkybox.name == SkyboxImage) {
                            GotSkybox.transform.GetChild(0).GetComponent<MeshRenderer>().material.mainTexture = SetSkybox; 
                        }
                    }

                    for(int GC = 1; GC < GotSkybox.transform.childCount; GC ++){
                        GameObject GetCloud = GotSkybox.transform.GetChild(GC).gameObject;
                        switch(GetCloud.name){
                            case "Clouds1": case "Clouds2":
                                GetCloud.transform.localEulerAngles = new Vector3(0f, 0f, Mathf.PerlinNoise1D(TimeSinceRoundStart / (GetCloud.name == "Clouds2" ? 120f : 60f)) * 720f);
                                Color CloudColorToSet = CloudColor;
                                GetCloud.GetComponent<SpriteRenderer>().color = CloudColorToSet;

                                if (!SetUpClouds) {
                                    GetCloud.GetComponent<SpriteRenderer>().sprite = CloudImages[Random.Range(0, CloudImages.Length)];
                                    SetUpClouds = true;
                                }
                                break;
                            case "Sun":
                                if(TimeOfDay[1] > 360 && TimeOfDay[1] < 1260) {
                                    GetCloud.transform.rotation = GameObject.Find("Sun").transform.rotation; 
                                    GetCloud.transform.localScale = Vector3.one;
                                    GetCloud.transform.GetChild(0).GetComponent<SpriteRenderer>().color = GetCloud.transform.GetChild(1).GetComponent<SpriteRenderer>().color = Color32.Lerp( 
                                        new Color32( SunColors[0].r, SunColors[0].g, SunColors[0].b, (byte)(SunPower * 255f)),
                                        new Color32(255, 255, 255, (byte)(SunPower * 255f)),
                                        (SunRotation.x - 20f) / 45f
                                    );
                                } else GetCloud.transform.localScale = Vector3.zero;
                                break;
                            case "Moon":
                                if(TimeOfDay[1] <= 480 || TimeOfDay[1] >= 1020) {
                                    if(TimeOfDay[1] >= 1020) GetCloud.transform.eulerAngles = Vector3.Lerp(new Vector3(0f, -90f, 0f), new Vector3(60f, 0f, 0f), (TimeOfDay[1] - 1020) / 420f);
                                    else GetCloud.transform.eulerAngles = Vector3.Lerp(new Vector3(60f, 0f, 0f), new Vector3(0f, 135f, 0f), TimeOfDay[1] / 480f);
                                    GetCloud.transform.localScale = Vector3.one;
                                } else GetCloud.transform.localScale = Vector3.zero;
                                break;
                            case "Nuke":
                                GetCloud.transform.rotation = GameObject.Find("Sun").transform.rotation; 
                                GetCloud.transform.eulerAngles = new Vector3(15f, GetCloud.transform.eulerAngles.y, GetCloud.transform.eulerAngles.z);
                                GetCloud.transform.localScale = Vector3.one;
                                GetCloud.transform.GetChild(0).GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0.5f);
                                break;
                        }
                    }

                } else {
                    GotSkybox.SetActive(false);
                }
            }
        }

    }

    // Moves object into skybox' phantom field
    public void SkyboxMakePhantom (Transform phantom, float mapEdge = 250f) {
        float phantomPlaneSize = 1f;

        // Set parent and position
        float xScalar = phantom.position.x / mapEdge;
        float yScalar = phantom.position.y / mapEdge;
        float zScalar = phantom.position.z / mapEdge;

        phantom.SetParent(SkyboxPhantom);
        phantom.localPosition = new Vector3 (xScalar, yScalar, zScalar) * phantomPlaneSize;

        // Set scale
        phantom.localScale /= mapEdge;
        phantom.localScale /= phantomPlaneSize;
    }

    public GameObject GetItemModel (string ItemID, JClass additionalData = default) {
        
        for (int gi = 0; gi < ItemBank.childCount; gi++)
            if (ItemBank.GetChild(gi).name == ItemID) {
                GameObject newObject = GameObject.Instantiate(ItemBank.GetChild(gi).gameObject);

                if (additionalData != default) {
                    if (additionalData.Exists(JType.Item_Attachment)) {
                        int attachment = additionalData.GetInt(JType.Item_Attachment);
                        foreach (Transform Attachment in newObject.transform.GetChild(0)) {
                            if (Attachment.name == attachment.ToString()) {
                                Attachment.gameObject.SetActive(true);
                                if (Attachment.GetComponent<MeshRenderer>() != null) {
                                    foreach (Material GetMat in Attachment.GetComponent<MeshRenderer>().materials) {
                                        if (GetMat.name == "LASER (Instance)") {
                                            GetMat.color = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerScript>().LaserColor;
                                        }
                                    }
                                }
                            } else {
                                Attachment.gameObject.SetActive(false);
                            }
                        }
                    }
                }

                return newObject;
            }
        
        Debug.LogError($"GetItemModel() incorrect itemID {ItemID}");
        return null;

    }

    // Update cached entities
    void CachedUpdates () {

        // Interactables
        for (int ui = CachedInteractables.Count - 1; ui >= 0; ui--) {
            if (!CachedInteractables[ui])
                CachedInteractables.RemoveAt(ui);
            else
                CachedInteractables[ui].TheUpdate();
        }

        // Chest
        for (int ui = CachedChest.Count - 1; ui >= 0; ui--) {
            if (!CachedChest[ui])
                CachedChest.RemoveAt(ui);
            else
                CachedChest[ui].TheUpdate();
        }

        // Mobs
        for (int um = CachedMobs.Count - 1; um >= 0; um--) {
            if (!CachedMobs[um])
                CachedMobs.RemoveAt(um);
            else
                CachedMobs[um].TheUpdate();
        }

        // Discoveries
        for (int ud = CachedDiscoveries.Count - 1; ud >= 0; ud--) {
            if (!CachedDiscoveries[ud])
                CachedDiscoveries.RemoveAt(ud);
            else
                CachedDiscoveries[ud].TheUpdate();
        }

    }

}
