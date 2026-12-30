using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Unity.Mathematics;
using UnityEngine;
using Random=UnityEngine.Random;

public class SpecialScript : MonoBehaviour {

    // Main Variables
    public string TypeOfSpecial = "";
    public float lifetime = 0f;
    // Main Variables

    // Explosion scripts
    public GameObject CausedBy;
    public GameObject ExplosionEffect;
    public GameObject WaterExplosionEffect;
    public GameObject FlashbangEffect;
    public GameObject MolotowEffect;
    public GameObject Lightning;
    public SpriteRenderer RadioactivityZone;

    public GameObject Firework;
    public GameObject[] Firework_Objects;
    public GameObject[] Firework_Crackling;
    public Firework_Stage[] Firework_Procedure;
    public int Firework_Spectatle;
    public Light Firework_Light;
    public float2 Firework_FlashTime;
    public float3 Firework_FlashFlicker;
    public Material[] Firework_Materials_Stars;

    Transform SB;
    public float ExplosionRange = 1f;
    public float[] Struck;
    Color32 OriginalSkyColor;
    GameScript GS;
    RoundScript RS;
    PlayerScript PS;
    // Explosion scripts

    // Use this for initialization
    void Start() {

        GS = GameObject.Find("_GameScript").GetComponent<GameScript>();
        RS = GameObject.Find("_RoundScript").GetComponent<RoundScript>();

        if (GameObject.FindWithTag("Player"))
            PS = GameObject.FindWithTag("Player").GetComponent<PlayerScript>();

        switch (TypeOfSpecial) {
            case "Explosion":
                this.transform.position += Vector3.up / 10f;
                bool AboveWater = true;
                Ray CheckForWater = new Ray(this.transform.position, Vector3.up);
                foreach (RaycastHit CheckForWaterHIT in Physics.RaycastAll(CheckForWater, Mathf.Infinity)) {
                    if (CheckForWaterHIT.collider.gameObject.layer == 16) {
                        AboveWater = false;
                    }
                }
                if (AboveWater == true) {
                    ExplosionEffect.SetActive(true);
                    ExplosionEffect.transform.localScale = Vector3.one * ExplosionRange;
                    lifetime = 3f;
                    BoomDetect(this.transform.position);
                    this.GetComponent<Light>().enabled = true;
                    this.GetComponent<Light>().intensity = 10f;
                    this.GetComponent<Light>().range = ExplosionRange * 3f;
                    this.GetComponent<Light>().color = new Color32(255, 125, 0, 255);
                } else {
                    ExplosionRange *= 2f;
                    WaterExplosionEffect.SetActive(true);
                    ParticleSystem.MainModule SetCol = WaterExplosionEffect.GetComponent<ParticleSystem>().main;
                    SetCol.startColor = RenderSettings.fogColor;
                    ParticleSystem.MainModule SetColB = WaterExplosionEffect.transform.GetChild(0).GetComponent<ParticleSystem>().main;
                    SetColB.startColor = RenderSettings.fogColor;
                    WaterExplosionEffect.transform.localScale = Vector3.one * ExplosionRange * 2f;
                    lifetime = 3f;
                    BoomDetect(this.transform.position);
                }
                break;
            case "Flashbang":
                this.transform.position += Vector3.up / 10f;
                bool AboveWater_Flashbang = true;
                Ray CheckForWater_Flashbang = new Ray(this.transform.position, Vector3.up);
                foreach (RaycastHit CheckForWaterHIT in Physics.RaycastAll(CheckForWater_Flashbang, Mathf.Infinity)) {
                    if (CheckForWaterHIT.collider.gameObject.layer == 16) {
                        AboveWater_Flashbang = false;
                    }
                }
                if (AboveWater_Flashbang == true) {
                    FlashbangEffect.SetActive(true);
                    lifetime = 3f;
                    Flashbeng(this.transform.position, ExplosionRange);
                    this.GetComponent<Light>().enabled = true;
                    this.GetComponent<Light>().intensity = 50f;
                    this.GetComponent<Light>().range = ExplosionRange;
                    this.GetComponent<Light>().color = new Color32(255, 255, 255, 255);
                } else {
                    ExplosionRange /= 4f;
                    WaterExplosionEffect.SetActive(true);
                    ParticleSystem.MainModule SetCol = WaterExplosionEffect.GetComponent<ParticleSystem>().main;
                    SetCol.startColor = RenderSettings.fogColor;
                    ParticleSystem.MainModule SetColB = WaterExplosionEffect.transform.GetChild(0).GetComponent<ParticleSystem>().main;
                    SetColB.startColor = RenderSettings.fogColor;
                    lifetime = 3f;
                    BoomDetect(this.transform.position);
                }
                break;
            case "Molotow":
                this.transform.position += Vector3.up / 10f;
                bool AboveWater_Molotow = true;
                Ray CheckForWater_Molotow = new Ray(this.transform.position, Vector3.up);
                foreach (RaycastHit CheckForWaterHIT in Physics.RaycastAll(CheckForWater_Molotow, Mathf.Infinity)) {
                    if (CheckForWaterHIT.collider.gameObject.layer == 16) {
                        AboveWater_Molotow = false;
                    }
                }
                if (AboveWater_Molotow == true) {
                    MolotowEffect.SetActive(true);
                    MolotowEffect.transform.localScale = Vector3.one * ExplosionRange;
                    lifetime = 3f;
                    Molotow(this.transform.position, ExplosionRange);
                    this.GetComponent<Light>().enabled = true;
                    this.GetComponent<Light>().intensity = 1f;
                    this.GetComponent<Light>().range = ExplosionRange;
                    this.GetComponent<Light>().color = new Color32(255, 125, 0, 255);
                } else {
                    Destroy(this.gameObject);
                }
                break;
            case "Lightning":
                Lightning.SetActive(true);
                ExplosionRange = 12f;
                lifetime = 10f;
                Struck = new float[]{ 0f, Random.Range(1f, 4f)};
                OriginalSkyColor = GameObject.Find("MainCamera").GetComponent<Camera>().backgroundColor;
                this.GetComponent<Light>().enabled = true;
                this.GetComponent<Light>().intensity = 10f;
                this.GetComponent<Light>().range = 500f;
                this.GetComponent<Light>().color = new Color32(0, 125, 255, 255);

                SB = GameObject.Find("Skybox").transform;
                if(SB)
                    Lightning.transform.GetChild(2).transform.localScale *= 0.001f;
                break;
            case "Radioactivity":
                RadioactivityZone.gameObject.SetActive(true);
                lifetime = float.MaxValue;
                RadioactivityZone.color = new (0f, .5f, 0f, ExplosionRange > 0f ? Mathf.Lerp(0.25f, 1f, ExplosionRange / 10f) : 0f);
                break;
            case "Firework":
                Firework.SetActive(true);
                lifetime = 5f;

                // Lethal
                Flashbeng(this.transform.position, 5f);
                Molotow(this.transform.position, 10f);

                // Visual
                bool addSparkles = Random.value > .9f;

                float timeToNext = 0f;
                float intensity = Random.Range(.1f, 1f);

                int stages = Mathf.Max((int)Random.Range(-2, Mathf.Lerp(10, 2, intensity)), 1);

                float clusterRadius = Random.value * Mathf.Lerp(0f, 10f, intensity * intensity);
                Vector3 BangPosition = this.transform.position;

                Firework_Spectatle = 0;
                Firework_Procedure = new Firework_Stage [stages];

                for (int ast = 1; ast <= stages; ast++) {
                    bool thisOneSparks = ast == stages && addSparkles;
                    if (thisOneSparks)
                        timeToNext += 1f;

                    Firework_Procedure[ast - 1] = new Firework_Stage {
                        BangPosition = BangPosition,
                        FireworkObject = thisOneSparks 
                            ? Random.Range(1, Firework_Crackling.Length) 
                            : Random.Range(1, Firework_Objects.Length),
                        FireworkTime = timeToNext,
                        DoesSpark = thisOneSparks
                    };

                    BangPosition += new Vector3 (Random.Range(-1f, 1f), Random.value, Random.Range(-1f, 1f)) * clusterRadius;
                    timeToNext += intensity;
                }

                lifetime = timeToNext * 1.5f;
                break;
        }
		
	}
	
	// Update is called once per frame
	void FixedUpdate () {

        if (lifetime > 0f) {
            lifetime -= 0.02f;
        } else {
            Destroy(this.gameObject);
        }

        if (!PS && GameObject.FindGameObjectWithTag("Player"))
            PS = GameObject.FindObjectOfType<PlayerScript>();

        switch (TypeOfSpecial) {
            case "Explosion":
                if (lifetime < 2.95f) {
                    this.GetComponent<Light>().intensity = 0f;
                } else {
                    float ShakePerCent = Mathf.Clamp(1f - (Vector3.Distance(this.transform.position, PS.transform.position) / (ExplosionRange * 4f)), 0f, 1f);
                    if (Vector3.Distance(this.transform.position, PS.transform.position) < ExplosionRange * 4f) {
                        PS.ShakeCam(ShakePerCent, 1f);
                        GS.Earpiercing[1] = 5f;
                        GS.Earpiercing[0] = 5f * Mathf.Clamp(-1f + (ShakePerCent * 2f), 0f, 1f);
                    }
                    if (ExplosionEffect.activeInHierarchy == true) {
                        for (int Debris = Random.Range(1, 4); Debris > 0; Debris--) {
                            if (Vector3.Distance(this.transform.position, GameObject.Find("MainCamera").transform.position) < ExplosionRange * 2f) {
                                GameObject CreateCanvasSplash = Instantiate(GameObject.Find("MainCanvas").GetComponent<CanvasScript>().EnvSplash);
                                CreateCanvasSplash.GetComponent<EnvEffectScript>().EffectName = "Dirt";
                                CreateCanvasSplash.GetComponent<EnvEffectScript>().Size = Random.Range(320f, 640f);
                                CreateCanvasSplash.GetComponent<EnvEffectScript>().Epicentrum = 1f - (Vector3.Distance(this.transform.position, GameObject.Find("MainCamera").transform.position) / (ExplosionRange * 2f));
                                CreateCanvasSplash.GetComponent<EnvEffectScript>().EffectColor = Color32.Lerp(new Color32(10, 10, 10, 255), new Color32(25, 25, 25, 255), Random.Range(0f, 1f));
                            }
                        }
                    } else if (WaterExplosionEffect.activeInHierarchy == true) {
                        for (int Debris = Random.Range(5, 10); Debris > 0; Debris--) {
                            if (Vector3.Distance(this.transform.position, GameObject.Find("MainCamera").transform.position) < ExplosionRange * 2f) {
                                GameObject CreateCanvasSplash = Instantiate(GameObject.Find("MainCanvas").GetComponent<CanvasScript>().EnvSplash);
                                CreateCanvasSplash.GetComponent<EnvEffectScript>().EffectName = "WaterDrop";
                                CreateCanvasSplash.GetComponent<EnvEffectScript>().EffectColor = RenderSettings.fogColor;
                            }
                        }
                    }
                }
                break;
            case "Flashbang":
                if (lifetime < 2.9f) {
                    this.GetComponent<Light>().intensity = 0f;
                } else {
                    if (ExplosionEffect.activeInHierarchy == true) {
                        for (int Debris = Random.Range(1, 4); Debris > 0; Debris--) {
                            if (Vector3.Distance(this.transform.position, GameObject.Find("MainCamera").transform.position) < ExplosionRange * 2f) {
                                GameObject CreateCanvasSplash = Instantiate(GameObject.Find("MainCanvas").GetComponent<CanvasScript>().EnvSplash);
                                CreateCanvasSplash.GetComponent<EnvEffectScript>().EffectName = "Dirt";
                                CreateCanvasSplash.GetComponent<EnvEffectScript>().Size = Random.Range(320f, 640f);
                                CreateCanvasSplash.GetComponent<EnvEffectScript>().Epicentrum = 1f - (Vector3.Distance(this.transform.position, GameObject.Find("MainCamera").transform.position) / (ExplosionRange * 2f));
                                CreateCanvasSplash.GetComponent<EnvEffectScript>().EffectColor = Color32.Lerp(new Color32(10, 10, 10, 255), new Color32(25, 25, 25, 255), Random.Range(0f, 1f));
                            }
                        }
                    } else if (WaterExplosionEffect.activeInHierarchy == true) {
                        for (int Debris = Random.Range(5, 10); Debris > 0; Debris--) {
                            if (Vector3.Distance(this.transform.position, GameObject.Find("MainCamera").transform.position) < ExplosionRange * 2f) {
                                GameObject CreateCanvasSplash = Instantiate(GameObject.Find("MainCanvas").GetComponent<CanvasScript>().EnvSplash);
                                CreateCanvasSplash.GetComponent<EnvEffectScript>().EffectName = "WaterDrop";
                                CreateCanvasSplash.GetComponent<EnvEffectScript>().EffectColor = RenderSettings.fogColor;
                            }
                        }
                    }
                }
                break;
            case "Molotow":
                if (lifetime > 2f) {
                    this.GetComponent<Light>().intensity = (lifetime - 2f) * 3f;
                } else {
                    this.GetComponent<Light>().intensity = 0f;
                }
                break;
            case "Lightning":
                if (Struck[0] <= 0f && Struck[1] > 0f) {
                    Struck[0] = Random.Range(0f, 0.05f);
                    Struck[1] -= 1f;
                    this.transform.LookAt(this.transform.position - (Vector3.up * 100f) + new Vector3(Random.Range(-12f, 12f), 0f, Random.Range(-12f, 12f)));
                    //this.transform.localScale = new Vector3(Random.Range(1f, 3f), 1f, 1f);
                    //this.transform.Rotate(new Vector3(0f, 0f, Random.Range(0f, 360f)));
                    Lightning.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, Random.Range(0.5f, 1f));
                    Ray CheckStruck = new Ray(this.transform.position, this.transform.forward);
                    RaycastHit CheckStruckHIT;
                    if (Physics.Raycast(CheckStruck, out CheckStruckHIT, 200f, GS.IgnoreMaks1)) {
                        BoomDetect(CheckStruckHIT.point);
                        this.transform.localScale = new Vector3(Random.Range(0.1f, 4f), CheckStruckHIT.distance / 100f, 1f);
                        Lightning.transform.GetChild(0).transform.position = CheckStruckHIT.point;
                        if (Vector3.Distance(CheckStruckHIT.point, PS.transform.position) < 25f) {
                            float ShakePerCent = 1f - (Vector3.Distance(this.transform.position, PS.transform.position) / (ExplosionRange * 4f));
                            PS.ShakeCam(ShakePerCent, ShakePerCent);
                        }
                    }
                    Lightning.transform.GetChild(1).GetComponent<AudioSource>().pitch = Random.Range(0.25f, 1f);
                    this.GetComponent<Light>().intensity = Random.Range(1f, 10f);
                    RS.AmbientSet("ThunderFlash");
                    GameObject.Find("MainCamera").GetComponent<Camera>().backgroundColor = Color.Lerp(OriginalSkyColor, Color.white, this.GetComponent<Light>().intensity / 10f);
                } else if (Struck[0] > 0f){
                    Struck[0] -= 0.02f;
                } else if (Struck[1] <= 0f) {
                    Lightning.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 1f, 0f);
                    RS.AmbientSet("Normal");
                    this.GetComponent<Light>().enabled = false;
                } 
                break;
            case "Radioactivity":
                if (PS) {
                    float2 pos = new (PS.transform.position.x, PS.transform.position.z);
                    
                    bool checkX = pos.x > transform.position.x - transform.localScale.x / 2f && pos.x < transform.position.x + transform.localScale.x / 2f;
                    bool checkY = pos.y > transform.position.z - transform.localScale.z / 2f && pos.y < transform.position.z + transform.localScale.z / 2f;
                    
                    if (checkX && checkY) {
                        PS.MicroSiverts[1] = ExplosionRange;
                        PS.MicroSiverts[2] = 1f;
                    }
                }
                break;
            case "Firework":
                if (Firework_Spectatle < Firework_Procedure.Length) {
                    Firework_Stage stage = Firework_Procedure[Firework_Spectatle];

                    // Stage control
                    if (stage.FireworkTime > 0)
                        stage.FireworkTime -= Time.fixedDeltaTime;
                    else {
                        Firework_Spectatle += 1;

                        GameObject newFirework = GameObject.Instantiate(stage.DoesSpark 
                            ? Firework_Crackling[stage.FireworkObject]
                            : Firework_Objects[stage.FireworkObject]
                        );

                        ParticleSystem part = newFirework.GetComponent<ParticleSystem>();
                        ParticleSystem.MainModule partMain = part.main;
                        ParticleSystem.TrailModule partTrail = part.trails;
                        ParticleSystemRenderer partRend = part.GetComponent<ParticleSystemRenderer>();

                        string fireworkName = stage.DoesSpark 
                            ? Firework_Crackling[stage.FireworkObject].name
                            : Firework_Objects[stage.FireworkObject].name;

                        newFirework.transform.position = stage.BangPosition;
                        newFirework.transform.Rotate(new Vector3 (
                            Random.Range(-15f, 15f),
                            Random.Range(-15f, 15f),
                            Random.Range(-15f, 15f)
                        ));

                        // Firework specific
                        float FlashTime = 0f;
                        float3 FlashFlicker = new float3 (0f, 0f, 0f);
                        float2 scaleModifier = new float2(1f, 2f);

                        switch (fireworkName) {
                            case "Crackling1":
                                partMain.startColor = FireworkColor_Metalic(Random.value, Random.Range(0f, 1f));
                                FlashTime = 1f;
                                FlashFlicker = new float3 (1f, 5f, 10f);
                                break;
                            case "Crackling2":
                                partMain.startColor = FireworkColor_Metalic(Random.value, Random.Range(0f, 1f));
                                FlashTime = 1f;
                                FlashFlicker = new float3 (1f, 5f, 10f);
                                break;
                            
                            case "Dahlia":
                                partMain.startColor = FireworkColor_Hue(Random.value);
                                partRend.material = Firework_Materials_Stars[Random.Range(0, Firework_Materials_Stars.Length)];

                                FlashTime = 4f;
                                FlashFlicker = new float3 (10f, 10f, 1f);
                                break;
                            case "Palm":
                                partTrail.colorOverTrail = FireworkColor_Metalic(Random.value, 1f);

                                FlashTime = 4f;
                                FlashFlicker = new float3 (5f, 5f, 1f);
                                break;
                            case "Horsetail": case "Willow": case "Comet": case "Brocade":
                                partMain.startColor = FireworkColor_Hue(Random.value);
                                partTrail.colorOverTrail = new ParticleSystem.MinMaxGradient(FireworkColor_Metalic(Random.value, 1f));
                                partRend.material = Firework_Materials_Stars[Random.Range(0, Firework_Materials_Stars.Length)];

                                FlashTime = 2f;
                                FlashFlicker = new float3 (5f, 5f, 1f);
                                break;
                            case "Strobbing":
                                partMain.startColor = FireworkColor_Hue(Random.value);
                                partRend.material = Firework_Materials_Stars[Random.Range(0, Firework_Materials_Stars.Length)];

                                FlashTime = 4f;
                                FlashFlicker = new float3 (1f, 5f, 2f);
                                break;
                        }

                        Firework_Light.transform.position = stage.BangPosition;
                        Firework_Light.color = partMain.startColor.color;

                        newFirework.transform.localScale = Vector3.one * Random.Range(scaleModifier.x, scaleModifier.y);

                        Firework_FlashTime = new float2 (FlashTime, FlashTime);
                        Firework_FlashFlicker = FlashFlicker;

                        if (Vector3.Distance(GameObject.Find("MainCamera").transform.position, stage.BangPosition) > RenderSettings.fogEndDistance) {
                            newFirework.transform.localScale *= 1.5f;
                            newFirework.layer = RS.SkyboxObj.layer;
                        }

                        part.GetComponent<AudioSource>().Play();

                        part.Clear();
                        part.Play();

                        Molotow(stage.BangPosition, 5f);
                        Flashbeng(stage.BangPosition, 5f);
                    }
                }

                // Light control
                if (Firework_FlashTime.x > 0f) {
                    Firework_FlashTime.x -= Time.fixedDeltaTime;

                    float timePower = Firework_FlashTime.x / Firework_FlashTime.y;
                    float flickerPower = Mathf.Lerp(
                        Firework_FlashFlicker.x,
                        Firework_FlashFlicker.y,
                        Mathf.PerlinNoise1D(Time.timeSinceLevelLoad / Firework_FlashFlicker.z)
                    );

                    Firework_Light.intensity = Mathf.Pow(timePower, 3f) * flickerPower;
                }
                break;
        }
		
	}

    void LateUpdate(){
        if(TypeOfSpecial == "Lightning" && SB){
            Lightning.transform.GetChild(2).transform.position = Vector3.Lerp(SB.position, this.transform.position, 0.001f);
            Lightning.transform.GetChild(2).GetComponent<SpriteRenderer>().color = Lightning.GetComponent<SpriteRenderer>().color;
        }
    }

    void BoomDetect(Vector3 Where) {

        if (Vector3.Distance(PS.transform.position, Where) < ExplosionRange) {
            bool GotHit = false;
            this.transform.LookAt(PS.transform.position);
            Ray CheckForHit = new Ray(this.transform.position, this.transform.forward);
            RaycastHit CheckForHitA;
            if(Vector3.Distance(PS.transform.position, Where) < 1.25f){
                GotHit = true;
            } else if (Physics.Raycast(CheckForHit, out CheckForHitA, ExplosionRange, GS.IgnoreMaks1)) {
                if (CheckForHitA.collider.transform.root.gameObject == PS.gameObject) {
                    GotHit = true;
                }
            }
            if (GotHit == true) {
                PS.Hurt(Mathf.Clamp(((1f - (Vector3.Distance(PS.transform.position, Where) / ExplosionRange)) * 200f), 0f, 100f), "Explosion", true, Where);
            }
        }

        foreach (GameObject FoundMob in GameObject.FindGameObjectsWithTag("Mob")) {
            if (Vector3.Distance(FoundMob.transform.position, Where) < ExplosionRange) {
                bool GotHit = false;
                this.transform.LookAt(FoundMob.transform.position);
                Ray CheckForHit = new Ray(this.transform.position, this.transform.forward);
                RaycastHit CheckForHitA;
                if (Vector3.Distance(FoundMob.transform.position, Where) < 1.25f) {
                    GotHit = true;
                } else if (Physics.Raycast(CheckForHit, out CheckForHitA, ExplosionRange, GS.IgnoreMaks1)) {
                    if (CheckForHitA.collider.gameObject == FoundMob) {
                        GotHit = true;
                    }
                }
                if (GotHit == true) {
                    FoundMob.GetComponent<MobScript>().Hurt(Mathf.Clamp(((1f - (Vector3.Distance(FoundMob.transform.position, Where) / ExplosionRange)) * 200f), 0f, 100f), CausedBy, true, this.transform.forward, "Explosion");
                }
            } else if (Vector3.Distance(FoundMob.transform.position, Where) < ExplosionRange * 10f) {
                FoundMob.GetComponent<MobScript>().React("Curious", 10f, Where);
            }
        }

        foreach (GameObject FoundInteractable in GameObject.FindGameObjectsWithTag("Interactable")) {
            if (Vector3.Distance(FoundInteractable.transform.position, Where) < ExplosionRange) {
                FoundInteractable.GetComponent<InteractableScript>().Interaction("Break", 1000f);
            }
        }

        foreach (GameObject FoundChest in GameObject.FindGameObjectsWithTag("Chest")) {
            if (Vector3.Distance(FoundChest.transform.position, Where) < ExplosionRange) {
                if (FoundChest.TryGetComponent<ChestScript>(out ChestScript chest))
                    chest.Damage(1000f, new []{"Boom"}, null, Where);
            }
        }

        foreach (GameObject FoundItem in GameObject.FindGameObjectsWithTag("Item")) {
            if (Vector3.Distance(FoundItem.transform.position, Where) > 0.01f && Vector3.Distance(FoundItem.transform.position, Where) < ExplosionRange) {
                int specID = FoundItem.GetComponent<ItemScript>().Variables.GetInt(JType.ID);
                if((specID == 110 || specID == 66) && FoundItem.GetComponent<ItemScript>().Variables.GetFloat(JType.VariableA) == 0){
                    FoundItem.GetComponent<ItemScript>().Variables.SetFloat(JType.VariableA, Random.Range(0, 99));
                    FoundItem.GetComponent<ItemScript>().enabled = true;
                }
            }
        }

        foreach(Rigidbody ThrewAway in GameObject.FindObjectsOfType<Rigidbody>()){
            if(Vector3.Distance(ThrewAway.transform.position, Where) < ExplosionRange) 
                ThrewAway.velocity = new Vector3(Random.Range(-4f, 4f), Random.Range(4f, 16f), Random.Range(-4f, 4f));
        }

        foreach(DestructionScript Destruct in GameObject.FindObjectsOfType<DestructionScript>()){
            if(Vector3.Distance(Destruct.transform.position, Where) < ExplosionRange)
                Destruct.Hit(Mathf.Clamp(Vector3.Distance(Destruct.transform.position, Where) * 200f, 0f, 100f), new[]{"Explosion"}, Where);
        }

        foreach(RagdollScript RagdollFlip in GameObject.FindObjectsOfType<RagdollScript>()){
            if(Vector3.Distance(RagdollFlip.transform.position, Where) < ExplosionRange) 
                RagdollFlip.Freeze = 9999f;
        }

    }

    void Flashbeng(Vector3 Where, float range) {

        if (Vector3.Distance(PS.transform.position, Where) < range) {
            float DistPerCent = 1f - (Vector3.Distance(PS.transform.position, Where) / range);
            bool GotHit = false;
            this.transform.LookAt(PS.transform.position);
            Ray CheckForHit = new Ray(this.transform.position, this.transform.forward);
            RaycastHit CheckForHitA;
            if(Vector3.Distance(PS.transform.position, Where) < 1.25f){
                GotHit = true;
            } else if (Physics.Raycast(CheckForHit, out CheckForHitA, range, GS.IgnoreMaks1)) {
                if (CheckForHitA.collider.transform.root.gameObject == PS.gameObject) {
                    GotHit = true;
                }
            }
            if (DistPerCent < 0.5f && GotHit == true) {
                GS.Earpiercing[1] = 2.5f;
                GS.Earpiercing[0] = ((DistPerCent - 0.5f) / 0.5f) * 5f;
                GameObject.Find("MainCanvas").GetComponent<CanvasScript>().Flash(new Color32(255, 255, 255, 255), new float[]{((DistPerCent - 0.25f) / 0.75f) * 5f, 2.5f});
            } else if (GotHit == true) {
                GS.Earpiercing[0] = 5f;
                GS.Earpiercing[1] = 2.5f;
                GameObject.Find("MainCanvas").GetComponent<CanvasScript>().Flash(new Color32(255, 255, 255, 255), new float[]{5f, 2.5f});
            } else {
                GS.Earpiercing[1] = 1f;
                GS.Earpiercing[0] = ((DistPerCent - 0.25f) / 0.75f) * 1f;
                GameObject.Find("MainCanvas").GetComponent<CanvasScript>().Flash(new Color32(255, 255, 255, 55), new float[]{1f, 1f});
            }
        }

        foreach (GameObject FoundMob in GameObject.FindGameObjectsWithTag("Mob")) {
            if (Vector3.Distance(FoundMob.transform.position, Where) < range) {
                float DistPerCent = 1f - (Vector3.Distance(FoundMob.transform.position, Where) / range);
                bool GotHit = false;
                this.transform.LookAt(FoundMob.transform.position);
                Ray CheckForHit = new Ray(this.transform.position, this.transform.forward);
                RaycastHit CheckForHitA;
                if (Vector3.Distance(FoundMob.transform.position, Where) < 1.25f) {
                    GotHit = true;
                } else if (Physics.Raycast(CheckForHit, out CheckForHitA, range, GS.IgnoreMaks1)) {
                    if (CheckForHitA.collider.gameObject == FoundMob) {
                        GotHit = true;
                    }
                }
                if (DistPerCent < 0.5f && GotHit == true) {
                    FoundMob.GetComponent<MobScript>().React("Blinded", Mathf.Lerp(1f, 10f, (DistPerCent - 0.25f) / 0.75f), this.transform.position);
                } else if (GotHit == true) {
                    FoundMob.GetComponent<MobScript>().React("Blinded", 10f, this.transform.position);
                } else {
                    FoundMob.GetComponent<MobScript>().React("Blinded", 1f, this.transform.position);
                }
            }
        }

        this.transform.eulerAngles = Vector3.zero;

    }

    void Molotow(Vector3 Where, float range) {

        if (Vector3.Distance(PS.transform.position, Where) < range) {
            float DistPerCent = 1f - (Vector3.Distance(PS.transform.position, Where) / range);
            bool GotHit = false;
            this.transform.LookAt(PS.transform.position);
            Ray CheckForHit = new Ray(this.transform.position, this.transform.forward);
            RaycastHit CheckForHitA;
            if(Vector3.Distance(PS.transform.position, Where) < 1.25f){
                GotHit = true;
            } else if (Physics.Raycast(CheckForHit, out CheckForHitA, range, GS.IgnoreMaks1)) {
                if (CheckForHitA.collider.transform.root.gameObject == PS.gameObject) {
                    GotHit = true;
                }
            }
            if (GotHit == true) {
                PS.Fire = Mathf.Clamp(Mathf.Lerp(0f, 100f, DistPerCent), PS.Fire, 100f);
            }
        }

        foreach (GameObject FoundMob in GameObject.FindGameObjectsWithTag("Mob")) {
            if (Vector3.Distance(FoundMob.transform.position, Where) < range) {
                float DistPerCent = 1f - (Vector3.Distance(FoundMob.transform.position, Where) / range);
                bool GotHit = false;
                this.transform.LookAt(FoundMob.transform.position);
                Ray CheckForHit = new Ray(this.transform.position, this.transform.forward);
                RaycastHit CheckForHitA;
                if (Vector3.Distance(FoundMob.transform.position, Where) < 1.25f) {
                    GotHit = true;
                } else if (Physics.Raycast(CheckForHit, out CheckForHitA, range, GS.IgnoreMaks1)) {
                    if (CheckForHitA.collider.gameObject == FoundMob) {
                        GotHit = true;
                    }
                }
                if (GotHit == true) {
                    FoundMob.GetComponent<MobScript>().Fire = Mathf.Clamp(Mathf.Lerp(0f, 100f, DistPerCent), FoundMob.GetComponent<MobScript>().Fire, 100f);
                }
            }
        }

        this.transform.eulerAngles = Vector3.zero;

    }

    public class Firework_Stage {
        public Vector3 BangPosition;
        public int FireworkObject;
        public float FireworkTime;
        public bool DoesSpark; 
    }

    public Color FireworkColor_Hue (float value) =>
        Color.HSVToRGB(value % 1f, 1f, 1f);

    public Color FireworkColor_Metalic (float metal, float whitelerp) {
        Color32[] metals = {
            new Color32 (255, 170, 155, 255), // Iron
            new Color32 (255, 175, 25, 255), // Bronze
            new Color32 (255, 225, 0, 255), // Gold
            new Color32 (255, 255, 200, 255), // White gold
            new Color32 (100, 100, 155, 255), // Silver
            new Color32 (100, 225, 155, 255), // Copper
            new Color32 (155, 225, 255, 255), // Steel
        };

        return Color.Lerp(Color.white, metals[(int)(metal * metals.Length)], whitelerp);
    }

}
