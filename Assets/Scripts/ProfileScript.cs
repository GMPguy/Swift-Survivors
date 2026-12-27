using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProfileScript : MonoBehaviour{

    // Variables
    GameScript GS;
    public static SavesScript.SaveData_ProfileEntry[] Profiles = new SavesScript.SaveData_ProfileEntry[0];

    // Profile variables
    public int ProfileID = 0;
    public string Profilename = "";

    public int[] Exp = {1,0,0};

    public JClass Statistics = new JClass();
    public int RecordDate = 0;
    public List<JClass> Records = new List<JClass>();

    // Character loadout
    public JClass cl_Clothes = new JClass();
    public JClass cl_Hat = new JClass();
    public JClass cl_Misc = new JClass();
    public int cl_Skin = 0;
    public Color[] SkinColors;
    public int cl_Hair = 0;
    public Color[] HairColors;
    public float cl_Body = 0.5f;

    // Inventories - id is the string identifiactor - mr is place in memory - am is amount
    public JClass[] InUse = {};
    public JClass[] MiscItems = {};
    public JClass[] Clothes = {};
    public JClass[] Kits = {};

    // Achievements
    public JClass[] Achievements = {};
    public JClass[] Trophies = {};

    void Start(){

        SkinColors = new Color[]{
            new Color32(245, 240, 235, 255),
            new Color32(225, 200, 190, 255),
            new Color32(216, 194, 188, 255),
            new Color32(255, 200, 200, 255),
            new Color32(224, 185, 158, 255),
            new Color32(233, 180, 145, 255),
            new Color32(196, 163, 153, 255),
            new Color32(130, 87, 74, 255),
            new Color32(75, 55, 55, 255),
            new Color32(112, 146, 190, 255)
        };

        HairColors = new Color[]{
            new Color32(0,0,0, 255),
            new Color32(95, 63, 54, 255),
            new Color32(160, 108, 84, 255),
            new Color32(210, 134, 87, 255),
            new Color32(209, 172, 131, 255),
            new Color32(218, 187, 122, 255),
            new Color32(226, 221, 184, 255),
            new Color32(200, 200, 200, 255),
            new Color32(234, 234, 234, 255),
            new Color32(255, 255, 255, 255)
        };
        

        GS = this.GetComponent<GameScript>();
        if(ProfileID == 1337){
            SaveProfile(1337);
        }
        Exp[2] = Exp[0] * 5000;
    }

    void Update(){
        if(Time.timeSinceLevelLoad > 3600f && !hasAch("Ach_Hour")) 
            AchProg("Ach_Hour", -1);
    }

    public void GitExp(int HowMuch){
        Exp[2] = Exp[0] * 1500;
        Exp[1] += HowMuch;
        for(int cu = 0; cu < 9999; cu++){
            if (Exp[1] >= Exp[2]){

                // Rewards
                int nItems = (int)Random.Range(0f, 2.9f);
                string nRewards = GS.SetString("\n\nRewards:", "\n\nNagrody:");

                if(nItems > 0) {
                    nRewards += "\n- " + nItems + GS.SetString(" new items in inventory", " nowe przedmioty w ekwipunku");
                
                    // Actually give rewards
                    string[,] items = {
                        {"SurvivalKit", "Kits", "Kits"},
                        {"HuntingKit", "Kits", "Kits"},
                        {"AtheletesKit", "Kits", "Kits"},
                        {"ExplosiveKit", "Kits", "Kits"},
                        {"ExplorationKit", "Kits", "Kits"},
                        {"MilitaryKit", "Kits", "Kits"},
                        {"ThiefsKit", "Kits", "Kits"},
                        {"DivingKit", "Kits", "Kits"},
                        {"WickedKit", "Kits", "Kits"}
                    };
                    
                    for (int gi = 0; gi < nItems; gi++) {
                        int ri = Random.Range(0, items.GetLength(0));

                        AddItem(items[ri, 0], items[ri, 1], items[ri, 2], 1);
                        nRewards += "\n+ " + GetProfileItemName(items[ri, 0]);
                    }

                } else if(nItems <= 0) 
                    nRewards = "";

                Exp[0] += 1;
                Exp[1] -= Exp[2];
                Exp[2] = Exp[0] * 1500;
                GameObject.Find("_NewMenu").GetComponent<NewMenuScript>().PopupQueue.Add("type_LevelUp;level_" + Exp[0]);
                profMessage(GS.SetString("Level " + Exp[0], "Poziom " + Exp[0]), GS.SetString(
                    "Congratulations on achieving level " + Exp[0] + "! Good luck acquiring " + Exp[2] + " experience points for the next level.", 
                    "Gratulujemy zdobycia poziomu " + Exp[0] + "! Powodzenia w zdobywaniu " + Exp[2] + " punktów doświadczenia na następny.") + nRewards, 
                    1, "PMpromoted");
                if(Exp[0] == 10) 
                    AchProg("Ach_10level", -1);
            } else {
                break;
            }
        }
        
    }

    public void profMessage(string title, string desc, int importance = 0, string icon = "PMmessage", string spec = "PMdefault"){
        GS.Messages.Insert(0, "ti_" + title + ";de_" + desc + ";im_" + importance + ";vi_" + icon + ";sp_" + spec + ";");
    }

    public void SaveProfile(int What){
        GS = this.GetComponent<GameScript>();

        SavesScript.SaveData_ProfileEntry[] PrevProfs = Profiles;
        switch(What){
            case -1: // Save profile

                SavesScript.SaveData_ProfileEntry DataToSave = new SavesScript.SaveData_ProfileEntry{
                    ProfileID = ProfileID,
                    Profilename = Profilename,
                    Exp = Exp,
                    Statistics = Statistics,
                    RecordDate = RecordDate,
                    Records = Records,
                    cl_Clothes = cl_Clothes,
                    cl_Hat = cl_Hat,
                    cl_Misc = cl_Misc,
                    cl_Skin = cl_Skin,
                    SkinColors = SkinColors,
                    cl_Hair = cl_Hair,
                    HairColors = HairColors,
                    cl_Body = cl_Body,
                    InUse = InUse,
                    MiscItems = MiscItems,
                    Clothes = Clothes,
                    Kits = Kits,
                    Achievements = Achievements,
                    Trophies = Trophies
                };

                List<SavesScript.SaveData_ProfileEntry> UpdatedProfiles = new List<SavesScript.SaveData_ProfileEntry>();
                foreach(SavesScript.SaveData_ProfileEntry profile in PrevProfs)
                    if(profile != null && profile.ProfileID != ProfileID)
                        UpdatedProfiles.Add(profile);
                UpdatedProfiles.Add(DataToSave);
                Profiles = UpdatedProfiles.ToArray();
                break;
            default: // Load or delete profile of ID
                if(What < 0){

                    List<SavesScript.SaveData_ProfileEntry> RemainingProfiles = new List<SavesScript.SaveData_ProfileEntry>();
                    foreach(SavesScript.SaveData_ProfileEntry profile in PrevProfs)
                        if(profile != null && profile.ProfileID != Mathf.Abs(What))
                            RemainingProfiles.Add(profile);
                    Profiles = RemainingProfiles.ToArray();

                } else {

                    SavesScript.SaveData_ProfileEntry GottenProfile = null;
                    foreach(SavesScript.SaveData_ProfileEntry profile in PrevProfs)
                        if(profile != null && profile.ProfileID == What){
                            GottenProfile = profile;
                            break;
                        }

                    if (GottenProfile != null){
                        // Loading that profile
                        ProfileID = GottenProfile.ProfileID;
                        Profilename = GottenProfile.Profilename;
                        Exp = GottenProfile.Exp;
                        Statistics = GottenProfile.Statistics;
                        RecordDate = GottenProfile.RecordDate;
                        Records = GottenProfile.Records;
                        cl_Clothes = GottenProfile.cl_Clothes;
                        cl_Hat = GottenProfile.cl_Hat;
                        cl_Misc = GottenProfile.cl_Misc;
                        cl_Skin = GottenProfile.cl_Skin;
                        SkinColors = GottenProfile.SkinColors;
                        cl_Hair = GottenProfile.cl_Hair;
                        HairColors = GottenProfile.HairColors;
                        cl_Body = GottenProfile.cl_Body;
                        InUse = GottenProfile.InUse;
                        MiscItems = GottenProfile.MiscItems;
                        Clothes = GottenProfile.Clothes;
                        Kits = GottenProfile.Kits;
                        Achievements = GottenProfile.Achievements;
                        Trophies = GottenProfile.Trophies;

                    } else {
                        // That profile does not exist, creating a new one
                        if(ProfileID == 1337) Profilename = "Generic Profile";
                        ProfileID = Random.Range(100000, 999999);
                        Statistics = new JClass();
                        RecordDate = 0;
                        Records = new List<JClass>();
                        Exp = new int[]{1, 0, 5000};

                        cl_Clothes = CreateItem("ClassicClothes", "Clothes");
                        cl_Hat = cl_Misc = CreateItem("Null");
                        cl_Hair = (int)Random.Range(0f, 9.9f);
                        cl_Skin = (int)Random.Range(0f, 5.9f);
                        cl_Body = Random.Range(0.25f, 0.75f);

                        Achievements = InUse = MiscItems = Clothes = Kits = new JClass[]{};
                        AddItem("ClassicClothes", "Clothes", "Clothes", 0);
                        AddItem("StarterKit", "Kits", "Kits", 10);

                        AddItem("SurvivalKit", "Kits", "Kits", 5);
                        AddItem("HuntingKit", "Kits", "Kits", 5);
                        AddItem("AthletesKit", "Kits", "Kits", 5);
                        AddItem("ExplosiveKit", "Kits", "Kits", 5);
                        AddItem("ExplorationKit", "Kits", "Kits", 5);
                        AddItem("MilitaryKit", "Kits", "Kits", 5);
                        AddItem("ThiefsKit", "Kits", "Kits", 5);
                        AddItem("DivingKit", "Kits", "Kits", 5);
                        AddItem("WickedKit", "Kits", "Kits", 5);

                        AddAchievementsAndStuff("Add");
                        SaveProfile(-1);
                    }

                }
                break;
        }

    }

    string AddAchievementsAndStuff(string what){
        switch (what){
            case "Add": // Add achievements
                Achievements = new JClass[]{};
                AddItem("Ach_Headshot", "Achievements", "Achievements", 0, "va_1;"); // Works
                AddItem("Ach_Hour", "Achievements", "Achievements", 0, "va_1;"); // Works
                AddItem("Ach_Dinner", "Achievements", "Achievements", 0, "va_1;"); // Works
                AddItem("Ach_TheCycleBegins", "Achievements", "Achievements", 0, "va_1;"); // Works
                AddItem("Ach_TheNextDay", "Achievements", "Achievements", 0, "va_1;"); // Works

                AddItem("Ach_AWholeWeek", "Achievements", "Achievements", 0, "va_1;"); // Works
                AddItem("Ach_StarveDeath", "Achievements", "Achievements", 0, "va_1;"); // Works
                AddItem("Ach_BeatIntoSubmission", "Achievements", "Achievements", 0, "va_1;"); // Works
                AddItem("Ach_Merchant", "Achievements", "Achievements", 0, "va_10;"); // Works
                AddItem("Ach_RocketMan", "Achievements", "Achievements", 0, "va_1;"); // Works

                AddItem("Ach_Fisherman", "Achievements", "Achievements", 0, "va_1;vcarp_0;vgarbage_0;vnpc_0;"); //
                AddItem("Ach_Liquidator", "Achievements", "Achievements", 0, "va_100;"); // Works
                AddItem("Ach_Murderer", "Achievements", "Achievements", 0, "va_50;"); // Works
                AddItem("Ach_Collectioner", "Achievements", "Achievements", 0, "va_10;"); // Works
                AddItem("Ach_Airborne", "Achievements", "Achievements", 0, "va_1;"); // Works

                AddItem("Ach_Birthday", "Achievements", "Achievements", 0, "va_1;"); //
                AddItem("Ach_10level", "Achievements", "Achievements", 0, "va_1;"); // Works
                AddItem("Ach_UnderwaterTreasure", "Achievements", "Achievements", 0, "va_5;"); // Works
                AddItem("Ach_EmergencyFlare", "Achievements", "Achievements", 0, "va_1;"); // Works
                AddItem("Ach_Shanked", "Achievements", "Achievements", 0, "va_1;"); //

                AddItem("Ach_Herbalist", "Achievements", "Achievements", 0, "va_10;"); // Works?
                AddItem("Ach_Friendship", "Achievements", "Achievements", 0, "va_5;"); // Works?
                AddItem("Ach_Liquidators", "Achievements", "Achievements", 0, "va_1;"); // Works?
                AddItem("Ach_Engineer", "Achievements", "Achievements", 0, "va_1;vcraft_0;vbuild_0;"); // Works?
                return "";
            case "Save":
                return "";
            default:
                return "";
        }
        
    }

    public void AchProg(string achName, int scValue, (string, int) bonusValue = default){
        for(int ap = 0; ap <= Achievements.Length; ap++){
            if(ap == Achievements.Length){
                Debug.LogError("No achievement of name " + achName);
            } else if (Achievements[ap].GetString(JType.Profile_Item_ID) == achName) {
                if(bonusValue != default){
                    SetAchievementValue(Achievements[ap], bonusValue.Item1, bonusValue.Item2);
                    Achievements[ap].SetInt(JType.Profile_Achievement_Completed, 1);

                    switch(achName){
                        case "Ach_Fisherman":
                            if(Achievements[ap].GetInt(JType.Profile_Achievement_Carp) == 1 && Achievements[ap].GetInt(JType.Profile_Achievement_Garbage) == 1 && Achievements[ap].GetInt(JType.Profile_Achievement_Npc) == 1) 
                                AchProg("Ach_Fisherman", -1);
                            break;
                        case "Ach_Engineer":
                            if(Achievements[ap].GetInt(JType.Profile_Achievement_Crafted) >= 15 && Achievements[ap].GetInt(JType.Profile_Achievement_Builded) >= 15) 
                                AchProg("Ach_Engineer", -1);
                            break;
                    }
                } else if (Achievements[ap].GetInt(JType.Profile_Achievement_Progress) > 0){
                    Achievements[ap].SetInt(JType.Profile_Achievement_Progress, scValue, Maths.Add);
                    if (Achievements[ap].GetInt(JType.Profile_Achievement_Progress) <= 0){
                        Achievements[ap].SetInt(JType.Profile_Achievement_Completed, 1);
                        GameObject.Find("_NewMenu").GetComponent<NewMenuScript>().PopupQueue.Add("type_Achievement;achname_" + achName);
                    }
                }
                break;
            }
        }
    }

    public JClass getAch(string achName){
        for(int gA = 0; gA < Achievements.Length; gA++) if(Achievements[gA].GetString(JType.Profile_Item_ID) == achName)
            return Achievements[gA];
        return new JClass();
    }

    public bool hasAch(string achName){
        if(GetAchievement(achName).GetInt(JType.Profile_Achievement_Progress) <= 0) return true;
        else return false;
    }

    JClass GetAchievement(string achName){
        for(int index = 0; index < Achievements.Length; index++)
            if(Achievements[index].GetString(JType.Profile_Item_ID) == achName) return Achievements[index];
        return new JClass();
    }

    void SetAchievementValue(JClass achievement, string key, int value){
        switch(key){
            case "vcarp_": achievement.SetInt(JType.Profile_Achievement_Carp, value); break;
            case "vgarbage_": achievement.SetInt(JType.Profile_Achievement_Garbage, value); break;
            case "vnpc_": achievement.SetInt(JType.Profile_Achievement_Npc, value); break;

            case "vcraft_": achievement.SetInt(JType.Profile_Achievement_Crafted, value); break;
            case "vbuild_": achievement.SetInt(JType.Profile_Achievement_Builded, value); break;
        }
    }

    // This function creates an instance of a JClass item, for practical use, use AddItem()
    public JClass CreateItem(string id, string type = "", string additionalData = ""){
        JClass item = new JClass();

        item.SetString(JType.Profile_Item_ID, id);
        item.SetInt(JType.Profile_Item_MemoryReference, (int)Random.Range(100000000, 999999999));

        if(type != "") 
            item.SetString(JType.Profile_Item_Type, type);

        foreach(string value in additionalData.Split(';')){
            if(value.StartsWith("va_")) 
                item.SetInt(JType.Profile_Achievement_Progress, int.Parse(value.Substring(3)));
            else if(value.StartsWith("vcarp_")) 
                item.SetInt(JType.Profile_Achievement_Carp, int.Parse(value.Substring(6)));
            else if(value.StartsWith("vgarbage_")) 
                item.SetInt(JType.Profile_Achievement_Garbage, int.Parse(value.Substring(9)));
            else if(value.StartsWith("vnpc_")) 
                item.SetInt(JType.Profile_Achievement_Npc, int.Parse(value.Substring(5)));
            else if(value.StartsWith("vcraft_")) 
                item.SetInt(JType.Profile_Achievement_Crafted, int.Parse(value.Substring(7)));
            else if(value.StartsWith("vbuild_")) 
                item.SetInt(JType.Profile_Achievement_Builded, int.Parse(value.Substring(7)));
        }
        return item;
    }

    // Before adding item create pm message about new items
    public void AddItem(string ID, string Array, string Type = "", int Stackable = 0, string AdditionalData = ""){

        List<JClass> theList = new List<JClass>();
        switch(Array){
            case "InUse": theList = new List<JClass>(InUse); break;
            case "MiscItems": theList = new List<JClass>(MiscItems); break;
            case "Clothes": theList = new List<JClass>(Clothes); break;
            case "Kits": theList = new List<JClass>(Kits); break;
            case "Achievements": theList = new List<JClass>(Achievements); break;
        }

        string theType = "";
        if(Type != "") theType = "tp_" + Type + ";";

        bool okPlace = true;
        if(Stackable != 0){
            for(int lS = 0; lS < theList.ToArray().Length; lS++)
                if(theList[lS].GetString(JType.Profile_Item_ID) == ID) {
                    okPlace = false;
                    theList[lS].SetInt(JType.Profile_Item_Amount, Stackable, Maths.Add);
                    break;
                }

            if(okPlace) {
                JClass newItem = CreateItem(ID, Type, AdditionalData);
                newItem.SetInt(JType.Profile_Item_Amount, Stackable);
                theList.Add(newItem);
            }

        } else {
            theList.Add(CreateItem(ID, Type, AdditionalData));
        }

        switch(Array){
            case "InUse": InUse = theList.ToArray(); break;
            case "MiscItems": MiscItems = theList.ToArray(); break;
            case "Clothes": Clothes = theList.ToArray(); break;
            case "Kits": Kits = theList.ToArray(); break;
            case "Achievements": Achievements = theList.ToArray(); break;
        }

    }

    public string FindParentArray(JClass itemData){
        for(int ca = 0; ca <= 5; ca++){
            string havIt = "";
            switch(ca){
                case 0: for (int cihi = 0; cihi < InUse.Length; cihi++) if (InUse[cihi] == itemData)
                    havIt = "InUse";
                    break;
                case 1: for (int cihi = 0; cihi < MiscItems.Length; cihi++) if (MiscItems[cihi] == itemData)
                    havIt = "MiscItems";
                    break;
                case 2: for (int cihi = 0; cihi < Clothes.Length; cihi++) if (Clothes[cihi] == itemData)
                    havIt = "Clothes";
                    break;
                case 3: for (int cihi = 0; cihi < Kits.Length; cihi++) if (Kits[cihi] == itemData)
                    havIt = "Kits";
                    break;
                case 4: for (int cihi = 0; cihi < Achievements.Length; cihi++) if (Achievements[cihi] == itemData)
                    havIt = "Achievements";
                    break;
                case 5:
                    havIt = "Null";
                    break;
            }
            if (havIt != "") return havIt;
        }
        return "shit";
    }

    public void MoveItem(JClass itemData, string toArray){

        RemoveItem(itemData);

        List<JClass> theList = new List<JClass>();
        switch(toArray){
            case "InUse": theList = new List<JClass>(InUse); break;
            case "MiscItems": theList = new List<JClass>(MiscItems); break;
            case "Clothes": theList = new List<JClass>(Clothes); break;
            case "Kits": theList = new List<JClass>(Kits); break;
            case "Achievements": theList = new List<JClass>(Achievements); break;
        }

        theList.Add(itemData);

        switch(toArray){
            case "InUse": InUse = theList.ToArray(); break;
            case "MiscItems": MiscItems = theList.ToArray(); break;
            case "Clothes": Clothes = theList.ToArray(); break;
            case "Kits": Kits = theList.ToArray(); break;
            case "Achievements": Achievements = theList.ToArray(); break;
        }
        
    }

    public void RemoveItem(JClass item, int amount = 0){
        // amount0 = remove completely, else remove as much as in amount
        for(int wA = 0; wA <= 4; wA++){

            if(wA == 4){
                Debug.LogError("Could not find item " + item.GetString(JType.Profile_Item_ID) + " in any of the arrays.");
            } else {
                JClass[] checkThisOne = new JClass[]{};
                switch(wA){
                    case 0: checkThisOne = InUse; break;
                    case 1: checkThisOne = MiscItems; break;
                    case 2: checkThisOne = Clothes; break;
                    case 3: checkThisOne = Kits; break;
                }

                List<JClass> renew = new List<JClass>();
                bool updateNeeded = false;

                for (int hi = 0; hi < checkThisOne.Length; hi++)
                    if (checkThisOne[hi] == item) {
                        bool remove = amount == 0;

                        if (amount != 0) {
                            item.SetInt(JType.Profile_Item_Amount, -amount, Maths.Add);

                            if (item.GetInt(JType.Profile_Item_Amount) <= 0)
                                remove = true;
                            else
                                return;
                        }

                        if (!remove)
                            renew.Add(checkThisOne[hi]);
                        else
                            updateNeeded = true;
                    } else
                        renew.Add(checkThisOne[hi]);

                /*bool hasIt = false;
                List<JClass> renew = new List<JClass>();
                for(int hi = 0; hi < checkThisOne.Length; hi++){
                    if(checkThisOne[hi] == item) {
                        hasIt = true;
                    } else {
                        renew.Add(checkThisOne[hi]);
                    }
                }*/

                if(updateNeeded){
                    switch(wA){
                        case 0: InUse = renew.ToArray(); break;
                        case 1: MiscItems = renew.ToArray(); break;
                        case 2: Clothes = renew.ToArray(); break;
                        case 3: Kits = renew.ToArray(); break;
                    }
                    return;
                }
            }

        }
    }

    // Functions that retrive inventory items info
    public string GetProfileItemName(string ID){
        switch(ID){

            case "ClassicClothes": return GS.SetString("Classic clothes", "Klasyczny ubiór");
            case "SoldierClothes": return GS.SetString("Soldier clothes", "Mundur żołnierza");

            case "StarterKit": return GS.SetString("Starter kit", "Zestaw startowy");
            case "SurvivalKit": return GS.SetString("Survival kit", "Zestaw przetrwania");
            case "HuntingKit": return GS.SetString("Hunting kit", "Zestaw myśliwego");
            case "AthletesKit": return GS.SetString("Athlete's kit", "Zestaw atlety");
            case "ExplosiveKit": return GS.SetString("Explosive kit", "Zestaw wybuchowy");
            case "ExplorationKit": return GS.SetString("Explorer's kit", "Zestaw podróżnika");
            case "MilitaryKit": return GS.SetString("Military kit", "Zestaw wojskowy");
            case "ThiefsKit": return GS.SetString("Thief's kit", "Zestaw złodzieja");
            case "DivingKit": return GS.SetString("Diving kit", "Zestaw do nurkowania");
            case "WickedKit": return GS.SetString("Wicked kit", "Zwariowany Zestaw");

            case "Ach_Headshot": return GS.SetString("Boom headshot", "Bum, strzał w głowę");
            case "Ach_Hour": return GS.SetString("One hour", "Jedna godzina");
            case "Ach_Dinner": return GS.SetString("Dinner", "Obiad");
            case "Ach_TheCycleBegins": return GS.SetString("The cycle begins", "Cykl rozpoczęty");
            case "Ach_TheNextDay": return GS.SetString("The next day", "Następny dzień");
            case "Ach_AWholeWeek": return GS.SetString("Weekend", "Fajrant");
            case "Ach_StarveDeath": return GS.SetString("Starvation", "Śmierć głodowa");
            case "Ach_BeatIntoSubmission": return GS.SetString("Beaten into submission", "Przemówiono do rozsądku");
            case "Ach_Merchant": return GS.SetString("Merchant", "Kupiec");
            case "Ach_RocketMan": return GS.SetString("Rocket man", "Pan od rakietów");
            case "Ach_Fisherman": return GS.SetString("Fishing fanatic", "Fanatyk wędkarstwa");
            case "Ach_Liquidator": return GS.SetString("Liquidator", "Likwidator");
            case "Ach_Murderer": return GS.SetString("Murderer", "Morderca");
            case "Ach_Collectioner": return GS.SetString("Collector", "Kolekcjoner");
            case "Ach_Airborne": return GS.SetString("Airborne", "Desantowiec");
            case "Ach_Birthday": return GS.SetString("Birthday", "Urodziny");
            case "Ach_10level": return GS.SetString("10th level", "10 poziom");
            case "Ach_UnderwaterTreasure": return GS.SetString("Underwater treasures", "Podwodne skarby");
            case "Ach_EmergencyFlare": return GS.SetString("Emergency flare", "Flara awaryjna");
            case "Ach_Shanked": return GS.SetString("Shanked", "Shanked");
            case "Ach_Herbalist": return GS.SetString("Herbalist", "Zielarz");
            case "Ach_Friendship": return GS.SetString("Friendship", "Przyjaciele");
            case "Ach_Liquidators": return GS.SetString("Invincible", "Niezwyciężony");
            case "Ach_Engineer": return GS.SetString("Engineer", "Inżynier");

            default: return "";
        }
    }

    // Functions that retrive inventory items desc
    public string GetProfileItemDesc(string ID){
        string achDesc = GS.SetString("(Description hidden)", "(Opis ukryty)");
        switch(ID){

            case "ClassicClothes":
                return GS.SetString("A pair of pale blue jeans, woolen sweater, and an old conscript jacket.\n\nIt should do.", "Para bladych dżinsów, wełniany sweter, i stara kurtka poborowego.\n\nPowinno wystarczyć.");
            case "SoldierClothes":
                return GS.SetString("Soldier clothes", "Mundur żołnierza");

            case "StarterKit":
                return GS.SetString(
                    "This kit gives you:\n- Colt with two mags\n- Backpack\n- Fireaxe\n- Cans of soup x2\n\nIntended for new players, to make the first few runs easier.",
                    "Zestaw zawiera:\n- Pistolet colt z dwoma magazynkami\n- Plecak\n- Siekierę strażacką\n- Puszki z zupą x2\n\nPrzeznaczone dla nowych graczy, w celu ułatwienia pierwszych kilku gier.");
            case "SurvivalKit":
                return GS.SetString(
                    "This kit gives you:\n- Backpack\n- Fireaxe\n- Cans of soup x4\n\nIt will help you stay alive for a bit longer.", 
                    "Zestaw zawiera:\n- Plecak\n- Siekierę strażacką\n- Puszki z zupą x4\n\nPozwoli pozostać ci przy życiu trochę dłużej.");
            case "HuntingKit":
                return GS.SetString(
                    "This kit gives you:\n- Mosin-Nagant rifle with a suppressor and 30 rounds\n- Cowbell\n\nUse the cowbell to attract wildlife (and other enemies), then hunt them with the rifle for loot!",
                    "Zestaw zawiera:\n- Karabin Mosin-Nagant z tłumikiem i 30 nabojami\n- Dzwonek\n\nUżyj dzwonka, aby zwabić zwierzęta i innych przeciwników, a następnie upoluj je, by zdobyć łupy!");
            case "AthletesKit":
                return GS.SetString(
                    "This kit gives you:\n- Sport shoes\n- Lunar shoes\n- Energy drinks x10\n- Fanny pack\n\nIt will help you travel around the world much faster.",
                    "Zestaw zawiera:\n- Buty sportowe\n- Buty kosmiczne\n- Energetyki x10\n- Torbę na pas\n\nZnacznie ułatwi ci podróżowanie po świecie.");
            case "ExplosiveKit":
                return GS.SetString(
                    "This kit gives you 4 random explosive items, among them:\n- Bazooka or a grenade launcher\n- Grenades and frag grenades\n- Flashbangs and molotows",
                    "Zestaw zawiera 4 losowe przedmioty wybuchowe, takie jak:\n- Bazooka czy wyrzutnik granatów\n- Granaty i granaty odłamkowe\n- Granaty hukowe i mołotowy");
            case "ExplorationKit":
                return GS.SetString(
                    "This kit gives you:\n- Military backpack\n- Map with 10 uses\n- Crank flashlight\n- Scanner\n- Binoculars\n\nMakes exploration much easier.",
                    "Zestaw zawiera:\n- Plecak wojskowy\n- Mapę którą można użyć 10 razy\n- Latarka na korbkę\n- Skaner\n- Lornetki\n\nUłatwia eksplorację świata.");
            case "MilitaryKit":
                return GS.SetString(
                    "This kit gives you:\n- A firearm with three mags\n- A melee weapon\n- One random grenade\n- Military vest\n\nPerfect for people who prefer violence as universal solution.",
                    "Zestaw zawiera:\n- Broń palna z trzema magazynkami\n- Broń biała\n- Losowy granat\n- Kamizelka wojskowa\n\nIdealne dla ludzi, preferujących przemoc jako uniwersalne rozwiązanie.");
            case "ThiefsKit":
                return GS.SetString(
                    "This kit gives you:\n- Lockpicks x10\n- Cardboard box\n- Flares x5\n- Backpack and night vision goggles\n\nA perfect gift, for a fan of a stealth approach.",
                    "Zestaw zawiera:\n- Wytrychy x10\n- Karton\n- Flary x5\n- Plecak i noktowizor\n\nIdealny prezent, dla fanów skradania się.");
            case "DivingKit":
                return GS.SetString(
                    "This kit gives you:\n- Flippers\n- Scuba tank\n- Sea scooter\n- Lifebuoy\n\nUseful for underwater exploration.",
                    "Zestaw zawiera:\n- Płetwy\n- Butlę do nurkowania\n- Skuter podwodny\n- Koło ratunkowe\n\nPrzydatne do podwodnych eksploracji.");
            case "WickedKit":
                return GS.SetString(
                    "This kit gives you 6 random items.\n\nHave fun!",
                    "Zestaw zawiera 6 losowych przedmiotów.\n\nMiłej zabawy!");

            case "Ach_Headshot-A":
                return GS.SetString(
                    "Surprisingly, it's very hard to kill someone this way.\n\n- Kill someone with one shot to the head",
                    "O dziwo, taka metoda zabójstwa jest trudna do wykonania.\n\n- Zabij kogoś jednym strzałem w głowę");
            case "Ach_Headshot-B":
                return achDesc + GS.SetString(
                    "\n\n- Kill someone with one shot to the head",
                    "\n\n- Zabij kogoś jednym strzałem w głowę");
            case "Ach_Hour-A":
                return GS.SetString(
                    "You have managed to play for an hour straight! This isn't really impressive.\n\n- Play for an hour straight",
                    "Udało ci się grać w tę grę przez godzinę! Nie jesteśmy pod wrażeniem.\n\n- Graj przez godzinę bez przerw");
            case "Ach_Hour-B":
                return achDesc + GS.SetString(
                    "\n\n- Play for an hour straight",
                    "\n\n- Graj przez godzinę bez przerw");
            case "Ach_Dinner-A":
                return GS.SetString(
                    "If you want to escape the nuclear holocaust, make sure you're well fed before you leave!\n\n- Have enough excess food point to get a full stomach the next round",
                    "Jeśli zamierzasz uciec przed nuklearną zagładą, przed wyruszeniem warto się najeść!\n\n- Miej wystarczająco zapasowych punktów jedzenia, by mieć pełen brzuch w następnej rundzie");
            case "Ach_Dinner-B":
                return achDesc + GS.SetString(
                    "\n\n- Have enough excess food point to get a full stomach the next round",
                    "\n\n- Miej wystarczająco zapasowych punktów jedzenia, by mieć pełen brzuch w następnej rundzie");
            case "Ach_TheCycleBegins-A":
                return GS.SetString(
                    "That survivor has died. This wasn't the first nor the last one to go in this whole ordeal, but it's the first time that has happened to you.\n\n- Die",
                    "Twój niedobitek zginął. W tym całym chaosie nie był ani pierwszy, ani ostatni — ale po raz pierwszy przydarzyło się to tobie.\n\n- Zgiń");
            case "Ach_TheCycleBegins-B":
                return achDesc + GS.SetString(
                    "\n\n- Die",
                    "\n\n- Zgiń");
            case "Ach_TheNextDay-A":
                return GS.SetString(
                    "So you've managed to survive your first day. I hope you've slept well during the night!\n\n- Play on classic mode\n- Survive 5 rounds in a row",
                    "Udało ci się przeżyć pierwszy dzień. Mam nadzieję, że dobrze spałeś tej nocy!\n\n- Graj w trybie klasycznym\n- Przeżyj 5 pierwszych rund");
            case "Ach_TheNextDay-B":
                return achDesc + GS.SetString(
                    "\n\n- Play on classic mode\n- Survive 5 rounds in a row",
                    "\n\n- Graj w trybie klasycznym\n- Przeżyj 5 pierwszych rund");
            case "Ach_AWholeWeek-A":
                return GS.SetString(
                    "You died on the evening of the fifth day of your run. I know it's the weekend, but you didn't have to die on a Friday night.\n\n- Play on classic mode\n- Die on the 19th round",
                    "Udało ci się zginąć wieczorem piątego dnia rozgrywki. Wiem, że jest weekend, ale nie musiałeś umierać w piątkowy wieczór.\n\n- Graj w trybie klasycznym\n- Zgiń podczas rundy 19");
            case "Ach_AWholeWeek-B":
                return achDesc + GS.SetString(
                    "\n\n- Play on classic mode\n- Die on the 19th round",
                    "\n\n- Graj w trybie klasycznym\n- Zgiń podczas rundy 19");
            case "Ach_StarveDeath-A":
                return GS.SetString(
                    "You know what happens when you try to leave a map on an empty stomach. The only question now is whether you died of starvation or... you know...\n\n- Try to escape while starving\n- Die",
                    "Wiesz, co się dzieje, gdy próbujesz uciec z mapy z pustym żołądkiem. Pozostaje tylko pytanie: czy zginąłeś z głodu, czy... no wiesz...\n\n- Spróbuj uciec będąc głodnym\n- Zgiń");
            case "Ach_StarveDeath-B":
                return achDesc + GS.SetString(
                    "\n\n- Try to escape while starving\n- Die",
                    "\n\n- Spróbuj uciec będąc głodnym\n- Zgiń");
            case "Ach_BeatIntoSubmission-A":
                return GS.SetString(
                    "Considering what you've done, I'm surprised they didn't run away the first time they saw you!\n\n- Attack a bandit with a gun, using a melee weapon\n- Make the bandit run away from fear",
                    "Biorąc pod uwagę twoje czyny, dziwię się, że bandyci nie uciekają na twój widok!\n\n- Zaatakuj bandytę z bronią palną, przy użyciu broni białej\n- Spraw, by bandyta uciekł od ciebie");
            case "Ach_BeatIntoSubmission-B":
                return achDesc + GS.SetString(
                    "\n\n- Attack a bandit with a gun, using a melee weapon\n- Make the bandit run away from fear",
                    "\n\n- Zaatakuj bandytę z bronią palną, przy użyciu broni białej\n- Spraw, by bandyta uciekł od ciebie");
            case "Ach_Merchant-A":
                return GS.SetString(
                    "You've made quite a lot of trades during your playthrough. Whether they were worth it is less important.\n\n- Trade items with other survivors a total of 10 times",
                    "Udało ci się dokonać sporej ilości transakcji podczas grania. To czy były tego warte czy nie, nie jest istotne.\n\n- Dokonaj handlu z innymi niedobitkami 10 razy w sumie");
            case "Ach_Merchant-B":
                return achDesc + GS.SetString(
                    "\n\n- Trade items with other survivors a total of 10 times",
                    "\n\n- Dokonaj handlu z innymi niedobitkami 10 razy w sumie");
            case "Ach_RocketMan-A":
                return GS.SetString(
                    "The 'extinguisher' part of that item wasn't enough, so we added another use for it.\n\n- Fly using fire extinguisher at an altitude of 10m",
                    "Samo gaszenie, nie starczało. Dlatego dodaliśmy dodatkową funkcję dla gaśnicy.\n\n- Poleć 10m do góry używając gaśnicy");
            case "Ach_RocketMan-B":
                return achDesc + GS.SetString(
                    "\n\n- Fly using fire extinguisher at an altitude of 10m",
                    "\n\n- Poleć 10m do góry używając gaśnicy");
            case "Ach_Fisherman-A":
                return GS.SetString(
                    "Fishing is a very useful skill! With it, you can achieve a lot in desperate situations.\n\n- Fish out a carp\n- Fish out a garbage\n- Pull a fleeing NPC using fishing rod",
                    "Wędkarstwo to przydatna umiejętność! Dzięki niemu możesz wiele osiągnąć w trudnych sytuacjach.\n\n- Wyłów karpia\n- Wyłów jakiegoś śmiecia\n- Przyciągnij uciekającego NPC wędką");
            case "Ach_Fisherman-B":
                return achDesc + GS.SetString(
                    "\n\n- Fish out a carp\n- Fish out a garbage\n- Pull a fleeing NPC using fishing rod",
                    "\n\n- Wyłów karpia\n- Wyłów jakiegoś śmiecia\n- Przyciągnij uciekającego NPC wędką");
            case "Ach_Liquidator-A":
                return GS.SetString(
                    "That's a lot of dead mutants. And yet, there's still a lot of them out there.\n\n- Kill 100 mutants in classic mode",
                    "To sporo martwych mutantów. A jednak, wciąż jest ich sporo na zewnątrz.\n\n- Zabij 100 mutantów w klasycznym trybie");
            case "Ach_Liquidator-B":
                return achDesc + GS.SetString(
                    "\n\n- Kill 100 mutants in classic mode",
                    "\n\n- Zabij 100 mutantów w klasycznym trybie");
            case "Ach_Murderer-A":
                return GS.SetString(
                    "We're not sure that many killings were necessary... But given that there was no functioning government where you were, you'll probably get off easy.\n\n- Kill 50 people",
                    "Nie wiemy, czy aż tyle zabójstw było koniecznych... Ale skoro nie ma tam żadnego działającego rządu, prawdopodobnie ujdzie ci to na sucho.\n\n- Zabij 50 ludzi");
            case "Ach_Murderer-B":
                return achDesc + GS.SetString(
                    "\n\n- Kill 50 people",
                    "\n\n- Zabij 50 ludzi");
            case "Ach_Collectioner-A":
                return GS.SetString(
                    "Pretty things, aren't they? No idea why you'd want to sell them, but you did anyway, filling a niche in the market.\n\n- Sell 4 treasures found at monuments",
                    "Ładne rzeczy, prawda? Nie wiem, po co chcesz je sprzedawać, ale i tak to robisz — wypełniasz niszę na rynku.\n\n- Sprzedaj 4 skarby które można znaleźć w monumentach");
            case "Ach_Collectioner-B":
                return achDesc + GS.SetString(
                    "\n\n- Sell 4 treasures found at monuments",
                    "\n\n- Sprzedaj 4 skarby które można znaleźć w monumentach");
            case "Ach_Airborne-A":
                return GS.SetString(
                    "The frame must be made of pure titanium. You know what? I won't bother guessing how that would work in real life.\n\n- Use umbrella to glide for 5 seconds",
                    "Stelaż musi być chyba z czystego tytanu. Wiesz co? Nie będę zgadywać, jak miałoby to działać w prawdziwym życiu.\n\n- Użyj parasolu do szybowania przez 5 sekund");
            case "Ach_Airborne-B":
                return achDesc + GS.SetString(
                    "\n\n- Use umbrella to glide for 5 seconds",
                    "\n\n- Użyj parasolu do szybowania przez 5 sekund");
            case "Ach_Birthday-A":
                return GS.SetString(
                    "Happy birthday me! Here's a cake for you.\n\n- Play this game on 19th of May",
                    "Wszystkiego najlepszego dla mnie! Mam dla ciebie tort.\n\n- Zagraj w tą grę 19 maja");
            case "Ach_Birthday-B":
                return achDesc + GS.SetString(
                    "\n\n- Play this game on 19th of May",
                    "\n\n- Zagraj w tą grę 19 maja");
            case "Ach_10level-A":
                return GS.SetString(
                    "Congratulations! The progress that you've managed to achieve so far is pretty decent.\n\n- Get the 10th level on your profile",
                    "Gratulacje! Osiągnięty przez ciebie postęp jest całkiem niezły.\n\n- Zdobądź 10 poziom na tym profilu");
            case "Ach_10level-B":
                return achDesc + GS.SetString(
                    "\n\n- Get the 10th level on your profile",
                    "\n\n- Zdobądź 10 poziom na tym profilu");
            case "Ach_UnderwaterTreasure-A":
                return GS.SetString(
                    "These dark and treacherous caves contain treasures... which can also be found easily on the surface. And yet, you prepared for all those deep-diving expeditions. You must have felt the depths calling to you...\n\n- Collect 5 items from caves under water",
                    "Te ciemne i zdradliwe jaskinie kryją skarby... które można łatwo znaleźć na powierzchni. Mimo to przygotowałeś się do podwodnych wypraw. Głębiny najwyraźniej cię wzywały...\n\n- Zdobądź 5 przedmiotów z podwodnych jaskiń");
            case "Ach_UnderwaterTreasure-B":
                return achDesc + GS.SetString(
                    "\n\n- Collect 5 items from caves under water",
                    "\n\n- Zdobądź 5 przedmiotów z podwodnych jaskiń");
            case "Ach_EmergencyFlare-A":
                return GS.SetString(
                    "Flares can light and mark areas, but they can also set things on fire. Not the most efficient way to kill someone, but it works.\n\n- Kill someone by throwing flare at them",
                    "Flary mogą oświetlać i oznaczać teren, ale można nimi też coś podpalić. To niezbyt skuteczny sposób na zabicie kogoś, ale działa.\n\n- Zabij kogoś rzucając w niego flarą");
            case "Ach_EmergencyFlare-B":
                return achDesc + GS.SetString(
                    "\n\n- Kill someone by throwing flare at them",
                    "\n\n- Zabij kogoś rzucając w niego flarą");
            case "Ach_Shanked-A":
                return GS.SetString(
                    "God save the que... king!\n\n- Get drunk\n- Kill someone with 1 hit using a knife",
                    "Niech żyje królow... król!\n\n- Upij się\n- Zabij kogoś 1 uderzeniem noża");
            case "Ach_Shanked-B":
                return achDesc + GS.SetString(
                    "\n\n- Get drunk\n- Kill someone with 1 hit using a knife",
                    "\n\n- Upij się\n- Zabij kogoś 1 uderzeniem noża");
            case "Ach_Herbalist-A":
                return GS.SetString(
                    "Everyone can pick up flowers, but only skilled survivalists can use them to their fullest potential.\n\n- Craft 10 items from harvested plants",
                    "Każdy potrafi zbierać kwiatki, ale tylko profesjonaliści potrafią używać ich w pełni ich możliwości.\n\n- Stwórz 10 przedmiotów z zebranych roślin");
            case "Ach_Herbalist-B":
                return achDesc + GS.SetString(
                    "\n\n- Craft 10 items from harvested plants",
                    "\n\n- Stwórz 10 przedmiotów z zebranych roślin");
            case "Ach_Friendship-A":
                return GS.SetString(
                    "The true swift survivors were the friends we made along the way.\n\n- Give bouquet to 5 bandits",
                    "Prawdziwymi niedobitkami są przyjaciele których spotkaliśmy na drodze.\n\n- Przekaż bukiety 5 bandytom");
            case "Ach_Friendship-B":
                return achDesc + GS.SetString(
                    "\n\n- Give bouquet to 5 bandits",
                    "\n\n- Przekaż bukiety 5 bandytom");
            case "Ach_Invincible-A":
                return GS.SetString(
                    "You don't fear death, you actively chase it. Even better: you are death incarnate!\n\n- Kill 6 liquidators in one playthrough",
                    "Nie boisz się śmierci, ty ganiasz za nią. Jeszcze lepiej: to ty jesteś śmiercią!\n\n- Zabij 6 likwidatorów w jednej grze");
            case "Ach_Invincible-B":
                return achDesc + GS.SetString(
                    "\n\n- Kill 5 liquidators in one round",
                    "\n\n- Zabij 5 likwidatorów w jednej rundzie");
            case "Ach_Engineer-A":
                return achDesc + GS.SetString(
                    "... with epic skill and epic gear. Trust me, I'm an engineer! Oh shi...\n\n- Craft 15 items\n- Place 15 buildings",
                    "... z epickim skillem I gearem. Zaufaj mi, jestem inżynierem! O cie chu...\n\n- Stwórz 15 przedmiotów\n- Postaw 15 budowli");
            case "Ach_Engineer-B":
                return achDesc + GS.SetString(
                    "\n\n- Craft 15 items\n- Place 15 buildings",
                    "\n\n- Stwórz 15 przedmiotów\n- Postaw 15 budowli");

            default:
                return "";
        }
    }

}
