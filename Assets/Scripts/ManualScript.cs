using System.Collections;
using System.Collections.Generic;
using System.Transactions;
using UnityEngine;

public class ManualScript : MonoBehaviour
{

    // References
    GameScript GS;
    NewMenuScript NMS;
    public Sprite[] mImages;

    // Manual structs
    public List<mOption> StoredRoots;
    public List<mOption> Displayed;
    public class mOption {
        public string ID;
        public bool Show;
        public int ParentID = 0;

        public mOption(string setID, bool setShow, int setParentID, List<mOption> PassHere){
            ID = setID; Show = setShow; ParentID = setParentID; PassHere.Add(this);
        }
    }


    void Start(){
        StoredRoots = new List<mOption>();
        Displayed = new List<mOption>();

        if(GameObject.Find("_GameScript")) GS = GameObject.Find("_GameScript").GetComponent<GameScript>();
        NMS = this.GetComponent<NewMenuScript>();

        // Implement options
        new mOption("Intro", true, 0, StoredRoots); // Works
        new mOption("", true, 0, StoredRoots); // Works
        new mOption("GameModes", true, 0, StoredRoots);
        new mOption("Classic", true, 1, StoredRoots);
        new mOption("Horde", true, 1, StoredRoots);
        new mOption("Casual", true, 1, StoredRoots);
        new mOption("", true, 0, StoredRoots);
        new mOption("Mechanics", true, 0, StoredRoots);
        new mOption("Movement", true, 1, StoredRoots);
        new mOption("Swimming", true, 1, StoredRoots);
        new mOption("Health", true, 1, StoredRoots);
        new mOption("Hunger", true, 1, StoredRoots);
        new mOption("Inventory", true, 1, StoredRoots);
        new mOption("Crafting", true, 1, StoredRoots);
        new mOption("", true, 0, StoredRoots);
        new mOption("Interface", true, 0, StoredRoots);
        new mOption("Main", true, 1, StoredRoots);
        new mOption("Tab", true, 1, StoredRoots);
        new mOption("", true, 0, StoredRoots);
        new mOption("Interacting", true, 0, StoredRoots);
        new mOption("Barrels", true, 1, StoredRoots);
        new mOption("Exits", true, 1, StoredRoots);
        new mOption("EmergencyBox", true, 1, StoredRoots);
        new mOption("Cowbell", true, 1, StoredRoots);
        new mOption("VendingMachines", true, 1, StoredRoots);
        new mOption("", true, 0, StoredRoots);
        new mOption("Items", true, 0, StoredRoots);
        new mOption("FoodItems", true, 1, StoredRoots);
        new mOption("UtilityItems", true, 1, StoredRoots);
        new mOption("Weapons", true, 1, StoredRoots);
        new mOption("Melee", true, 2, StoredRoots);
        new mOption("Guns", true, 2, StoredRoots);
        new mOption("", true, 0, StoredRoots);
        new mOption("Map", true, 0, StoredRoots);
        new mOption("Radiation", true, 1, StoredRoots);
        new mOption("Monuments", true, 1, StoredRoots);
        new mOption("DayNight", true, 1, StoredRoots);
        new mOption("", true, 0, StoredRoots);
        new mOption("Mobs", true, 0, StoredRoots);
        new mOption("Survivors", true, 1, StoredRoots);
        new mOption("Bandits", true, 1, StoredRoots);
        new mOption("Mutants", true, 1, StoredRoots);
        new mOption("Guards", true, 1, StoredRoots);
        new mOption("Liquidators", true, 1, StoredRoots);

    }

    public void Display(){
        Displayed.Clear();

        foreach(mOption passRoot in StoredRoots) if (passRoot.Show)
            Displayed.Add(passRoot);
    }

    public void ShowData(string thisID){
        NMS.mTextes[0].text = RetriveMOdata(thisID, 0); NMS.mTextes[1].text = RetriveMOdata(thisID, 1);
        if(RetriveMOdata(thisID, 2) == ""){
            NMS.mImage.transform.localScale = Vector3.zero;
        } else {
            NMS.mImage.transform.localScale = Vector3.one;
            for(int gim = 0; gim < mImages.Length; gim++) if (mImages[gim].name == RetriveMOdata(thisID, 2)) {
                NMS.mImage.sprite = mImages[gim];
                break;
            }
        }
    }

    public void Unravel(string ID){
        for(int fID = 0; fID < StoredRoots.ToArray().Length; fID++) if(StoredRoots[fID].ID == ID) {
            StoredRoots[fID].Show = true;
            break;
        }
    }

    public string RetriveMOdata(string moID, int What = 0){
        switch(moID){
            case "":
                if(What == 0) return GS.SetString("", ""); 
                else if (What == 1) return GS.SetString("", ""); 
                else return "";
            case "GameModes":
                if(What == 0) return GS.SetString("Game modes", "Tryby gry"); 
                else if (What == 1) return GS.SetString("In Swift Survivors, you can choose to play one of three game modes:\n\n- Classic\n- Horde mode\n- Casual", "W grze Swift Survivors możesz wybrać jeden z trzech trybów gry:\n\n- Klasyczny\n- Tryb hordy\n- Niedzielny");
                else return "";
            case "Classic":
                if(What == 0) return GS.SetString("Classic mode", "Tryb klasyczny"); 
                else if (What == 1) return GS.SetString("Classic mode is the default game mode.\n\nThe game is divided into rounds. At the start of each round, you spawn in the middle of a map. Your goal is to find an exit at the edge of the map before the nuke drops.\n\nYou need to find and eat food. Trying to escape on an empty stomach can get you killed.\n\nEscaping the map ends the current round and starts a new one.\n\nThis mode is endless; you can keep improving your score.", "Tryb klasyczny jest domyślnym trybem gry.\n\nGra jest podzielona na rundy. Na początku każdej rundy pojawiasz się na środku mapy. Twoim celem jest znalezienie wyjścia na jej skraju, zanim spadnie bomba atomowa.\n\nMusisz znaleźć jedzenie i jeść, aby nie uciekać z pustym żołądkiem, co może doprowadzić do twojej śmierci.\n\nUcieczka z mapy kończy rundę i rozpoczyna następną.\n\nTo tryb bez końca — możesz stale poprawiać swój wynik.");
                else return "";
            case "Horde":
                if(What == 0) return GS.SetString("Horde mode", "Tryb hordy"); 
                else if (What == 1) return GS.SetString("In horde mode, you spawn on a premade map and must defend yourself against waves of mutants.\n\nBefore each wave, you get a short intermission during which you can acquire weapons and items.\n\nDuring each wave, you must kill a set number of mutants. Each new wave brings more mutants, stronger enemies, and more special mutants.\n\nYou don't need to worry about food or ammo. This mode is endless; you can keep improving your score.", "W trybie hordy pojawiasz się na gotowej mapie i musisz bronić się przed falami mutantów.\n\nPrzed każdą falą masz krótką przerwę, podczas której możesz zdobyć broń i przedmioty.\n\nPodczas każdej fali musisz zabić określoną liczbę mutantów. Z każdą kolejną falą pojawia się ich więcej, rośnie ich siła i przybywa specjalnych odmian.\n\nNie musisz martwić się o jedzenie ani amunicję. To tryb bez końca — możesz stale poprawiać swój wynik.");
                else return "";
            case "Casual":
                if(What == 0) return GS.SetString("Casual mode", "Tryb niedzielny"); 
                else if (What == 1) return GS.SetString("This mode is similar to classic mode, but some elements have been simplified or changed:\n\n- Hunger and injury debuffs are disabled\n- Guns are easier to handle\n- Enemies take longer to kill you\n- Maps don't degrade over time\n- Disposable items may have more uses\n\nThis mode is recommended for people who find the base game too demanding.", "Ten tryb jest podobny do klasycznego, ale niektóre elementy zostały uproszczone lub zmienione:\n\n- Nie ma głodu ani kar za obrażenia\n- Łatwiej posługiwać się bronią palną\n- Przeciwnicy potrzebują więcej czasu, by cię zabić\n- Mapy nie ulegają degradacji z czasem\n- Przedmioty jednorazowe mogą mieć więcej zastosowań\n\nTen tryb jest polecany osobom, które uznały podstawową wersję gry za zbyt wymagającą.");
                else return "";
            case "Intro":
                if(What == 0) return GS.SetString("Introduction", "Wprowadzenie"); 
                else if (What == 1) return GS.SetString("Welcome to the ''Survival Manual'' - this booklet contains all the information you'll need to stay alive a little longer.\n\nEDIT: Two years after it was added, I think all the text needs to be rewritten. The visuals could probably use some improvement too.", "Witamy w ''Podręczniku przetrwania'' - ta książeczka zawiera informacje, które pomogą ci przeżyć trochę dłużej.\n\nEDYCJA: Dwa lata po jego dodaniu uważam, że cały tekst trzeba napisać od nowa. Wygląd również można nieco poprawić.");
                else return "";
            case "Mechanics":
                if(What == 0) return GS.SetString("Mechanics", "Mechanika");
                else if (What == 1) return GS.SetString("Aside from the basic WSAD to move and LMB to shoot stuff, the game contains a fair share of mechanics, which may need a more complex explanation.\n\nREMEMBER - you can change key binding in options!", "Poza poruszaniem się WSAD'em i strzelaniem PPM, gra posiada kilka mechanik, które mogą wymagać dokładniejszego wytłumaczenia.\n\nPAMIĘTAJ - możesz zmieniać przypisane klawisze w opcjach!"); 
                else return "";
            case "Movement":
                if(What == 0) return GS.SetString("Movement", "Poruszanie się"); 
                else if (What == 1) return GS.SetString("As in most first-person games, you can control your character with these keys:\n\nW - Move forward\nS - Move backward\nA - Move left\nD - Move right\nSPACE - Jump\nC - Crouch\nLEFT SHIFT - Sprint\n\nJumping and sprinting drain stamina, so use them wisely.", "Podobnie jak w większości gier z perspektywy pierwszej osoby, postacią sterujesz za pomocą tych klawiszy:\n\nW - Do przodu\nS - Do tyłu\nA - W lewo\nD - W prawo\nSPACJA - Skok\nC - Kucanie\nLEWY SHIFT - Sprint\n\nSkakanie i sprintowanie zużywają wytrzymałość, więc używaj ich rozsądnie.");
                else return "";
            case "Swimming":
                if(What == 0) return GS.SetString("Swimming", "Pływanie"); 
                else if (What == 1) return GS.SetString("You can walk through water, but it will slow you down and make you wet.\n\nYou can't crouch in shallow water, but crouching in deep water makes you dive.\n\nYou use the same keys to swim underwater, but forward and backward movement depends on the direction you're facing.\n\nWithout special equipment, you can stay underwater for only 30 seconds. After that, your character will slowly suffocate.", "Możesz poruszać się w wodzie, ale spowolni cię ona i zmoczy twoją postać.\n\nNie możesz kucać w płytkiej wodzie, ale kucanie w głębokiej wodzie powoduje nurkowanie.\n\nPod wodą używasz tych samych klawiszy, ale ruch do przodu i do tyłu zależy od kierunku, w którym patrzysz.\n\nBez specjalnego wyposażenia możesz przebywać pod wodą tylko przez 30 sekund. Potem twoja postać zacznie się dusić.");
                else return "";
            case "Health":
                if(What == 0) return GS.SetString("Health", "Zdrowie"); 
                else if (What == 1) return GS.SetString("The most important thing to keep an eye on is your health!\n\nTaking damage from enemies, falling, or escaping on an empty stomach will reduce your health. Conditions such as bleeding, cold, and radiation also reduce your health over time, without warning.\n\nWhen your health reaches zero, your character dies and the game ends.", "Najważniejsze jest pilnowanie poziomu zdrowia!\n\nObrażenia od wrogów, upadki i ucieczka z pustym żołądkiem obniżają poziom zdrowia. Krwawienie, zimno i promieniowanie również stopniowo odbierają zdrowie.\n\nGdy poziom zdrowia spadnie do zera, twoja postać umiera, a gra się kończy.");
                else return "";
            case "Hunger":
                if(What == 0) return GS.SetString("Food points", "Punkty jedzenia"); 
                else if (What == 1) return GS.SetString("Since this is a survival game, you'll need to make sure you stay fed.\n\nAt the beginning of each round, you'll start with 0 food points and a ''maximum'' food-point capacity. To escape the map, you'll need at least one food point; otherwise, you'll lose health.\n\nEating food increases your food points. You can exceed the maximum, and food points don't deplete over time.\n\nDepending on your food points, you'll have one of five food levels:\n\nStarving - you lose health\nHungry - you receive a punishment\nFine - nothing happens\nWell fed - you receive one reward\nFull - you receive two rewards, and excess food carries over to the next round\n\nYour maximum food-point capacity can also increase or decrease.", "To gra survivalowa, więc musisz dbać o to, by nie być głodnym.\n\nNa początku każdej rundy masz 0 punktów jedzenia i określony maksymalny limit tych punktów. Aby uciec z mapy, potrzebujesz co najmniej jednego punktu jedzenia; w przeciwnym razie stracisz zdrowie.\n\nJedzenie zwiększa liczbę punktów jedzenia. Możesz przekroczyć limit, a punkty nie zmniejszają się z czasem.\n\nW zależności od liczby punktów jedzenia możesz mieć jeden z pięciu poziomów:\n\nWygłodzenie - tracisz zdrowie\nGłód - otrzymujesz karę\nW porządku - nic się nie dzieje\nNajedzenie - otrzymujesz jedną nagrodę\nPełny żołądek - otrzymujesz dwie nagrody, a nadmiar jedzenia przechodzi na następną rundę\n\nMaksymalny limit punktów jedzenia również może się zwiększać lub zmniejszać.");
                else return "";
            case "Inventory":
                if(What == 0) return GS.SetString("Inventory and equipment", "Ekwipunek i wyposażenie"); 
                else if (What == 1) return GS.SetString("INVENTORY\nYou can carry items with you. Switch between them using the 0-9 keys or the scroll wheel. You start with 4 inventory slots, but can increase that to 10.\n\nEQUIPMENT\nYou can wear certain items, which are then added to your equipment. You can equip up to 4 items at a time. Check your equipment in the information tab; click an item there to unequip it.", "EKWIPUNEK\nMożesz nosić przy sobie przedmioty i wybierać je klawiszami 0-9 lub kółkiem myszy. Zaczynasz z 4 miejscami w ekwipunku, ale możesz zwiększyć ich liczbę do 10.\n\nWYPOSAŻENIE\nNiektóre przedmioty możesz założyć. Możesz mieć założone maksymalnie 4 przedmioty naraz. Sprawdź wyposażenie w menu informacyjnym; kliknij przedmiot, aby go zdjąć.");
                else return "";
            case "Crafting":
                if(What == 0) return GS.SetString("Crafting", "Tworzenie"); 
                else if (What == 1) return GS.SetString("Hold B to open the crafting menu.\n\nIf you have an item used in a crafting recipe, that recipe will appear in the menu.\n\nTo craft an item, you need all the required resources and must hold the craft button.\n\nRecipes take different amounts of time to complete and may require special conditions or tools, such as being near a campfire or having a sharp tool.", "Przytrzymaj klawisz B, aby otworzyć menu tworzenia.\n\nJeśli masz przedmiot potrzebny w danej recepturze, pojawi się ona w menu.\n\nAby stworzyć przedmiot, musisz mieć wszystkie wymagane składniki i przytrzymać przycisk tworzenia.\n\nCzas tworzenia zależy od receptury. Niektóre wymagają specjalnych warunków lub narzędzi, na przykład przebywania przy ognisku albo posiadania ostrego narzędzia.");
                else return "";
            case "Interface":
                if(What == 0) return GS.SetString("Game's interface", "Interfejs gry"); 
                else if (What == 1) return GS.SetString("Besides the main HUD, which displays the most important information, there are several tabs you can open during the game to view details or interact with various game systems.", "Oprócz głównego HUD-u, który wyświetla najważniejsze informacje, możesz otworzyć kilka dodatkowych kart, aby sprawdzić szczegóły lub skorzystać z różnych funkcji gry.");
                else return "";
            case "Main":
                if(What == 0) return GS.SetString("Main HUD", "HUD główny"); 
                else if (What == 1) return GS.SetString("The main HUD contains following elements:\n\nHealth bar - shows your current and maximum health\nFood bar - shows your current and maximum food points, as well as food level\nMinimap - shows your field of view, and nearby map elements (like mobs and exits)\nInventory - shows your items, and variables of currently held item\nStamina and oxygen bars - bars which appear when either stamina or oxygen are being depleted", "Główny HUD posiada następujące elementy:\n\nPasek zdrowia - pokazuje obecny i maksymalny poziom zdrowia\nPasek jedzenia - pokazuje obecny i maksymalny poziom jedzenia\nMinimapa - pokazuje twoje pole widzenia, jak i pobliskie elementy (jak moby i wyjścia)\nEkwipunek - pokazuje twoje przedmioty, oraz wartości obecnie trzymanego przedmiotu\nPasek staminy i tlenu - paski pojawiające się gdy stamina lub tlen są czerpane"); 
                else return "";
            case "Tab":
                if(What == 0) return GS.SetString("Information tab", "Menu informacyjne"); 
                else if (What == 1) return GS.SetString("Information tab can be opened in-game by holding TAB button. It contains some useful information, like:\n\nMap - shows your position on game's map, and where certain landmarks are\nEquipment - shows the items you're wearing\nBuffs - shows your buffs in more detail. You can hover cursor over the icons to read their descriptions\nRound information - stuff like current round, day time, and your objectives\nItem information - shows description of the item you're currently holding", "Menu informacyjne można otworzyć przytrzymując TABULATOR. Posiada przydatne informacje, takie jak:\n\nMapa - pokazuje twoją pozycję na mapie gry, i gdzie są punkty warte uwagi\nWyposażenie - pokazuje wyposażone przedmioty\nBuffy - pokazuje twoje buffy. Możesz najechać kursorem na ich ikonki, żeby przeczytać ich opis\nInformacje odnośnie rundy - takie jak obecna runda, czas dnia, i twoje zadania\nInformacje odnośnie przedmiotów - pokazuje opis trzymanego przedmiotu"); 
                else return "";
            case "Interacting":
                if(What == 0) return GS.SetString("Interacting", "Interakcje"); 
                else if (What == 1) return GS.SetString("Press E to interact with nearby objects when the interaction icon appears.\n\nThe icon appears when you approach an object you can interact with.\n\nIf several objects are nearby, the one closest to the center of your screen will be selected.", "Gdy pojawi się ikona interakcji, naciśnij E, aby wejść w interakcję z pobliskim obiektem.\n\nIkona pojawi się, gdy podejdziesz do obiektu, z którym można wejść w interakcję.\n\nJeśli w pobliżu znajduje się kilka obiektów, wybrany zostanie ten najbliższy środkowi ekranu.");
                else return "";
            case "Barrels":
                if(What == 0) return GS.SetString("Barrels", "Beczki"); 
                else if (What == 1) return GS.SetString("Barrels are scattered across the map. Breaking one releases some items.\n\nInteracting with a barrel deals 1 point of damage, but you can also damage it in other ways to break it open.\n\nThere are many types of barrels, each with different loot and durability. Better barrels appear the more rounds you survive.\n\nWatch out for barrels with white labels. They're easier to break and contain good loot, but they can also explode in your face.", "Beczki są rozrzucone po całej mapie. Po zniszczeniu wypadają z nich przedmioty.\n\nInterakcja z beczką zadaje jej 1 punkt obrażeń, ale możesz ją uszkodzić również w inny sposób.\n\nIstnieje wiele rodzajów beczek, które różnią się zawartością i wytrzymałością. Lepsze beczki pojawiają się po przeżyciu większej liczby rund.\n\nUważaj na beczki z białymi etykietami. Łatwiej je zniszczyć i zawierają dobre łupy, ale mogą też wybuchnąć ci prosto w twarz.");
                else return "";
            case "Exits":
                if(What == 0) return GS.SetString("Exits", "Wyjścia"); 
                else if (What == 1) return GS.SetString("In order to finish a round in classic and casual modes, you'll have to escape the map. In order to escape a map, you'll need to find an exit.\n\nESCAPE TUNNEL - The most common exit. They appear somewhere in the middle of the map borders - and there can be up to 4 of them.\n\nREMEMBER - Make sure you have at least 1 food point before escaping!", "Żeby zakończyć rundę w trybie klasycznym i niedzielnym, musisz uciec z mapy. Żeby tego dokonać, musisz odnaleźć jakieś wyjście.\n\nTUNEL EWAKUACYJNY - Najpopularniejsze wyjście. Pojawiają się w środku granic mapy - i może ich być od 1 do 4.\n\nPAMIĘTAJ - Miej przynajmniej 1 punkt jedzenia przed wyjściem!"); 
                else return "";
            case "EmergencyBox":
                if(What == 0) return GS.SetString("Emergency item box", "Skrzynka z przedmiotem"); 
                else if (What == 1) return GS.SetString("A small red box containing an item.\n\nInteract with it to break the glass and take the item inside.\n\nThese are mostly used in horde mode, where they provide starting items.", "Mała czerwona skrzynka z przedmiotem.\n\nWejdź z nią w interakcję, aby rozbić szybę i zabrać zawartość.\n\nSkrzynki te występują głównie w trybie hordy i zawierają przedmioty początkowe.");
                else return "";
            case "Cowbell":
                if(What == 0) return GS.SetString("Cowbell", "Dzwonek"); 
                else if (What == 1) return GS.SetString("It skips the intermission stage in horde mode.", "Pomija przerwę w trybie hordy."); 
                else return "";
            case "VendingMachines":
                if(What == 0) return GS.SetString("Vending machines", "Automaty"); 
                else if (What == 1) return GS.SetString("Vending machines appear in every game mode, and you can buy items from them.\n\nIn classic mode, different machines sell specific types of items, such as weapons or medicine.\n\nIn horde mode, the machines offer different items and prices after each wave.", "Automaty z przedmiotami pojawiają się we wszystkich trybach gry i pozwalają kupować różne rzeczy.\n\nW trybie klasycznym poszczególne automaty sprzedają określone rodzaje przedmiotów, na przykład broń lub lekarstwa.\n\nW trybie hordy po każdej fali automaty oferują inne przedmioty w różnych cenach.");
                else return "";
            case "Items":
                if(What == 0) return GS.SetString("Items", "Przedmioty"); 
                else if (What == 1) return GS.SetString("Items can be found throughout the world and carried in your inventory. They let you interact with the world around you.\n\nPress E to pick up a nearby item. Press Q to drop it, or hold Q to throw it.\n\nUse an item by pressing the left or right mouse button.", "Przedmioty można znaleźć w całym świecie i nosić w ekwipunku. Pozwalają wchodzić w interakcje ze światem.\n\nNaciśnij E, aby podnieść pobliski przedmiot. Naciśnij Q, aby go upuścić, lub przytrzymaj Q, aby nim rzucić.\n\nUżyj przedmiotu, naciskając lewy lub prawy przycisk myszy.");
                else return "";
            case "FoodItems":
                if(What == 0) return GS.SetString("Food items", "Przedmioty spożywcze"); 
                else if (What == 1) return GS.SetString("Food is one of the three main item categories. Food items can only be used once: they are consumed.\n\nThey restore a certain number of food points and then disappear from your inventory. Some also provide bonus buffs.\n\nMedical items are similar, but restore health instead of food points and may remove debuffs such as bleeding or broken bones.", "Jedzenie to jedna z trzech głównych kategorii przedmiotów. Można je wykorzystać tylko raz, ponieważ po spożyciu znika z ekwipunku.\n\nPrzywraca określoną liczbę punktów jedzenia, a niektóre produkty zapewniają także dodatkowe efekty.\n\nPodobnie działają przedmioty medyczne, ale zamiast punktów jedzenia przywracają zdrowie i mogą usuwać negatywne efekty, takie jak krwawienie lub złamania.");
                else return "";
            case "UtilityItems":
                if(What == 0) return GS.SetString("Utility items", "Przedmioty użytkowe"); 
                else if (What == 1) return GS.SetString("Utility items are one of the three main item categories.\n\nEach has a different use, so check the information tab to learn more.", "Przedmioty użytkowe to jedna z trzech głównych kategorii przedmiotów.\n\nKażdy z nich ma inne zastosowanie, więc szczegóły znajdziesz w menu informacyjnym.");
                else return "";
            case "Weapons":
                if(What == 0) return GS.SetString("Weapons", "Bronie"); 
                else if (What == 1) return GS.SetString("Weapons are one of the three main item categories. They deal damage and can be used to destroy objects, defend yourself, and kill other creatures. There are many different types of weapons.\n\nIf you find a weapon, try not to overuse it. Weapons can be hard to find, and some run out of uses quickly.\n\nUse them wisely!", "Broń to jedna z trzech głównych kategorii przedmiotów. Zadaje obrażenia i może służyć do niszczenia obiektów, obrony oraz zabijania innych stworzeń. Istnieje wiele rodzajów broni.\n\nStaraj się nie nadużywać znalezionej broni. Broń może być trudna do znalezienia, a niektóre jej rodzaje szybko się zużywają.\n\nKorzystaj z niej rozsądnie!");
                else return "";
            case "Melee":
                if(What == 0) return GS.SetString("Melee weapons", "Broń biała"); 
                else if (What == 1) return GS.SetString("When you use a melee weapon, your character swings it and hits anything standing about 3 meters in front of them. Swinging uses stamina; if you don't have enough, you can't attack. Hitting objects reduces the weapon's durability, and it breaks when durability reaches 0.\n\nSome weapons can parry incoming melee attacks. Parrying also uses stamina and reduces durability when successful.", "Podczas ataku postać wymachuje bronią i uderza obiekty znajdujące się około 3 metrów przed nią. Wymachy zużywają wytrzymałość; jeśli masz jej za mało, nie możesz zaatakować. Uderzanie obiektów zmniejsza trwałość broni, a gdy spadnie do zera, broń się złamie.\n\nNiektórymi rodzajami broni można parować nadchodzące ataki wręcz. Udane parowanie również zużywa wytrzymałość i zmniejsza trwałość broni.");
                else return "";
            case "Guns":
                if(What == 0) return GS.SetString("Guns", "Broń palna"); 
                else if (What == 1) return GS.SetString("Guns are ranged weapons that use ammunition to fire fast, deadly projectiles.\n\nPress R to reload (if you have the correct ammunition), then fire.\n\nMoving and sustained fire reduce accuracy. Gun types differ in accuracy, rate of fire, effective range, recoil, and ammunition type.\n\nHorde mode is a good place to test weapons and learn how they work.", "Broń palna wykorzystuje amunicję do wystrzeliwania szybkich i niebezpiecznych pocisków.\n\nNaciśnij R, aby przeładować broń, jeśli masz odpowiednią amunicję.\n\nRuch i ciągły ostrzał zmniejszają celność. Rodzaje broni różnią się celnością, szybkostrzelnością, zasięgiem, odrzutem i typem używanej amunicji.\n\nTryb hordy to dobre miejsce, aby wypróbować broń i poznać jej działanie.");
                else return "";
            case "Map":
                if(What == 0) return GS.SetString("Game's map", "Mapa gry"); 
                else if (What == 1) return GS.SetString("In classic and casual modes, you spawn on a randomly generated map covering 500 square meters. The map is divided into 10x10 tiles. The tile types, number of items and enemies, and radiation levels depend on the map's biome.\n\nIn horde mode, you choose a premade map.", "W trybach klasycznym i niedzielnym pojawiasz się na losowo generowanej mapie o powierzchni 500 metrów kwadratowych. Mapa jest podzielona na siatkę 10x10 pól. Rodzaj pól, liczba przedmiotów i przeciwników oraz poziom promieniowania zależą od biomu.\n\nW trybie hordy wybierasz gotową mapę.");
                else return "";
            case "Radiation":
                if(What == 0) return GS.SetString("Radiation", "Promieniowanie"); 
                else if (What == 1) return GS.SetString("Radiation is dangerous and can cause radiation sickness. You can view contaminated areas on the map in the information tab.\n\nRadiation levels and severity vary by biome and the number of rounds played.", "Promieniowanie jest niebezpieczne i może wywołać chorobę popromienną. Skażone obszary możesz sprawdzić na mapie w menu informacyjnym.\n\nPoziom i siła promieniowania zależą od biomu oraz liczby rozegranych rund.");
                else return "";
            case "Monuments":
                if(What == 0) return GS.SetString("Monuments", "Monumenty"); 
                else if (What == 1) return GS.SetString("Monuments are large structures containing special, rare items called ''Treasures''. Treasures have powerful effects, but can also be sold to other survivors.\n\nBEWARE - Monuments are guarded by sentries who will try to kill anyone who approaches.", "Monumenty to duże konstrukcje zawierające wyjątkowe, rzadkie przedmioty zwane ''skarbami''. Skarby mają potężne działanie, ale można je również sprzedać innym niedobitkom.\n\nUWAGA - Monumentów strzegą strażnicy, którzy zaatakują każdego, kto się do nich zbliży.");
                else return "";
            case "DayNight":
                if(What == 0) return GS.SetString("Day and night cycle", "Cykl dnia i nocy"); 
                else if (What == 1) return GS.SetString("The day-night cycle has four stages:\n\nMorning - round 1, from 6:00 to 12:00\nAfternoon - round 2, from 12:00 to 18:00\nEvening - round 3, from 18:00 to 21:00. It starts getting dark.\nNight - round 4, from 0:00 to 3:00. It is completely dark.\n\nAfter round 4, the cycle repeats. The minimap is disabled at night.", "Cykl dnia i nocy składa się z czterech etapów:\n\nPoranek - runda 1, od 6:00 do 12:00\nPopołudnie - runda 2, od 12:00 do 18:00\nWieczór - runda 3, od 18:00 do 21:00. Zaczyna się ściemniać.\nNoc - runda 4, od 0:00 do 3:00. Jest wtedy zupełnie ciemno.\n\nPo rundzie 4 cykl się powtarza. Nocą minimapa jest wyłączona.");
                else return "";
            case "Mobs":
                if(What == 0) return GS.SetString("Mobs", "Moby"); 
                else if (What == 1) return GS.SetString("Mobs are living creatures that roam the map.\n\nWith some of them, you can interact, but others might be hostile.\n\nMobs near you are shown on the minimap - the red ones are hostile, and will try to kill you.", "Moby to żywe istoty które chodzą po mapach.\n\nZ niektórymi można wchodzić w interakcje, inne zaś mogą być wrogo nastawione.\n\nPobliskie moby są wyświetlane na minimapie - te na czerwono są wrogie, i będą próbować cię zabić."); 
                else return "";
            case "Survivors":
                if(What == 0) return GS.SetString("Survivors", "Niedobitki"); 
                else if (What == 1) return GS.SetString("Your fellow survivors\nColor - lime green\n\nThey wear gas masks, appear solo or in packs, and are friendly. You can talk to them, trade with them, gain information, or sell your treasures.\n\nYou can also attack them - they will become hostile though, alert nearby survivors, and will try to kill you (even if you run away, and then reappear).", "Niedobitki takie jak ty\nKolor - limonkowy zielony\n\nNoszą maski gazowe, chodzą solo lub w grupach, i są przyjaźni. Możesz z nimi rozmawiać, handlować, zdobywać informacje, i sprzedawać skarby.\n\nMożesz również ich atakować - staną się wrogo nastawieni, zawiadomią o tym pobliskich niedobitków, i spróbują cię zabić (nawet jak znikniesz i się pojawisz na nowo)."); 
                else return "";
            case "Bandits":
                if(What == 0) return GS.SetString("Bandits", "Bandyci"); 
                else if (What == 1) return GS.SetString("Hostile survivors\nColor - red\n\nBandits are the second most common enemy you'll encounter. They are human survivors, usually found in groups. They carry many kinds of weapons, and like mutants, some are specialized.\n\nThe more rounds you play, the deadlier their weapons become, and the more specialized bandits you'll encounter.\n\nIf you don't have a firearm, it's best to avoid them.", "Wrogo nastawieni niedobitkowie\nKolor - czerwony\n\nBandyci to drugi najczęściej spotykany rodzaj przeciwników. Są ludźmi, których zwykle można spotkać w grupach. Noszą różne rodzaje broni i, podobnie jak mutanci, mogą mieć specjalizacje.\n\nIm więcej rund rozegrasz, tym groźniejszą broń będą mieć bandyci i tym częściej spotkasz ich wyspecjalizowane odmiany.\n\nJeśli nie masz broni palnej, lepiej ich unikać.");
                else return "";
            case "Mutants":
                if(What == 0) return GS.SetString("Mutants", "Mutanci"); 
                else if (What == 1) return GS.SetString("These people didn't die... they changed.\nColor - red\n\nMutants are the most common enemies you'll encounter. They were once human, but certain circumstances turned them into zombie-like creatures.\n\nThey aren't very intelligent, but they'll try to kill any human they see. The more rounds you play, the faster, stronger, and more specialized they become.", "Ci ludzie nie umarli... zmienili się.\nKolor - czerwony\n\nMutanci to najczęściej spotykani przeciwnicy. Kiedyś byli ludźmi, ale z powodu różnych okoliczności zmienili się w istoty przypominające zombie.\n\nNie są zbyt inteligentni, ale próbują zabić każdego napotkanego człowieka. Im więcej rund rozegrasz, tym szybsi, silniejsi i bardziej wyspecjalizowani się staną.");
                else return "";
            case "Guards":
                if(What == 0) return GS.SetString("Guards", "Strażnicy"); 
                else if (What == 1) return GS.SetString("Very dangerous sentries\nColor - blue\n\nGuards are highly professional, highly organized, members of some kind of a paramilitary organization. They are equipped with very powerful firearms, are tough to kill, and don't panic.\n\nThey can be usually found protecting some key locations on the map, mainly monuments.\n\nWho are they, who are they working for, and why - in spite of all this chaos - there is an organized group like them? No one knows.", "Bardzo niebezpieczni wartownicy\nKolor - niebieski\n\nStrażnicy to wysoce profesjonalni, zorganizowani, członkowie jakiejś grupy paramilitarnej. Są wyposażeni w potężne bronie palne, trudno ich jest zabić, i nie panikują.\n\nPrzeważnie bronią kluczowych lokacji na mapie, głównie monumentów.\n\nKim oni są, dla kogo pracują, i dlaczego - w tym całym chaosie - znajduje się zorganizowana grupa jaką są oni? Nikt tego nie wie.");
                else return "";
            case "Liquidators":
                if(What == 0) return GS.SetString("Liquidators", "Likwidatorzy"); 
                else if (What == 1) return GS.SetString("Extremely dangerous cleanup crew\nColor - red\n\nLiquidators are highly professional, highly organized, members of some kind of a paramilitary organization. They are equipped with very powerful firearms, are tough to kill, and don't panic.\n\nThey appear once too many rounds have been played, and will try to kill everyone in their way.\n\nDue to their strength and hostility, encounters are usually fatal. But then again - if you see them - you were supposed to be dead a long time ago.", "Ekstremalnie niebezpieczna ekipa utylizacyjna\nKolor - czerwony\n\nLikwidatorzy to wysoce profesjonalni, zorganizowani, członkowie jakiejś grupy paramilitarnej. Są wyposażeni w potężne bronie palne, trudno ich jest zabić, i nie panikują.\n\nPojawiają się po przegraniu zbyt dużej liczby tur, i zabiją każdego kto stanie im na ich drodze.\n\nPrzez ich dużą siłę i agresywność, spotkania przeważnie kończą się śmiercią. Ale i tak - gdy ich napotkasz - to i tak już powinieneś nie żyć."); 
                else return "";
            default:
                if(What == 0) return "Unknown entry ''" + moID + "''"; else if (What == 1) return ""; else return "";
        }
    }

}
