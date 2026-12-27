using Il2CppScheduleOne.ItemFramework;
using Il2CppScheduleOne.NPCs;
using Il2CppScheduleOne.Property;
using Il2CppScheduleOne.Quests;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace Narcopelago
{
    /// <summary>
    /// Translates game objects into the names used by the APWorld data files.
    ///
    /// Game 0.4.9 added localization. Display names now follow the player's language, and many
    /// English strings were reworded, so display text can no longer be matched against
    /// locations.json/items.json. Everything here is keyed on IDs the game does not translate:
    /// NPC.ID, Property.PropertyCode, ItemDefinition.ID, and quest StaticGUID + entry index.
    /// Display text is only a fallback for objects the APWorld does not know about.
    /// </summary>
    public static class NarcopelagoGameNames
    {
        private sealed class QuestNames
        {
            public readonly string Title;
            public readonly string[] Entries;

            public QuestNames(string title, params string[] entries)
            {
                Title = title;
                Entries = entries;
            }
        }

        /// <summary>Game NPC IDs (normalized) that do not match the APWorld's spelling.</summary>
        private static readonly Dictionary<string, string> _npcAliases = new Dictionary<string, string>
        {
            ["gregfliggle"] = "Greg Figgle",
            ["marcobaron"] = "Marco Barone",
            ["ming"] = "Mrs. Ming",
        };

        /// <summary>Game item IDs (normalized) that do not match the APWorld's spelling.</summary>
        private static readonly Dictionary<string, string> _itemAliases = new Dictionary<string, string>
        {
            ["electrictrimmers"] = "Electric Plant Trimmers",
            ["packagingstationmk2"] = "Packaging Station Mk II",
        };

        /// <summary>
        /// APWorld filler names whose game item ID cannot be derived from the name. Kept separate from
        /// <see cref="_itemAliases"/> because items.json calls one item both "Viagra" (filler) and
        /// "Viagor Unlock" (shop unlock).
        /// </summary>
        private static readonly Dictionary<string, string> _fillerItemIds = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Viagra"] = "viagor",
        };

        /// <summary>
        /// Quest StaticGUID to APWorld quest title and entry titles, in game entry order.
        /// A null entry exists in the game but has no Archipelago location.
        /// </summary>
        private static readonly Dictionary<string, QuestNames> _quests = new Dictionary<string, QuestNames>(StringComparer.OrdinalIgnoreCase)
        {
            ["1aec12d5-4d6d-46b5-bab8-c12bafe91390"] = new QuestNames("Welcome to Hyland Point",
                "Open your phone and read your messages",
                "Talk to 'U.N.' at a payphone",
                "Collect the stash near the fountain",
                "Collect the stash near the canal",
                "Collect the stash behind the supermarket",
                "Head back to the RV",
                "Investigate the explosion",
                "Read the note",
                "Talk to Uncle Nelson at a payphone"),
            ["62bc41c0-a130-4b48-b7c9-08574b6dc331"] = new QuestNames("Getting Started",
                "Talk to the manager in the motel office",
                "Rent a motel room",
                "Check out your motel room"),
            ["8c44ad67-83a8-45c5-aeb1-8fed14cf3d71"] = new QuestNames("Gearing Up",
                "Go to the hardware store",
                "Buy 1x grow tent",
                "Buy 1x soil",
                "Buy 1x watering can",
                "Head back to the motel room",
                "Place the grow tent and fill it with soil",
                "Talk to Uncle Nelson at a payphone",
                "Order 1x OG Kush Seed from Albert Hoover",
                "Wait for the dead drop",
                "Collect the dead drop",
                "Sow a weed seed",
                "Water the weed plant",
                "Harvest the weed plant once fully grown",
                "Package at least 3x weed",
                "List OG Kush for sale in the product manager app"),
            ["948de7e1-6b87-49ba-bf84-4e56217817e3"] = new QuestNames("Packin'",
                "Buy 1x plant trimmers",
                "Buy 1x packaging station",
                "Buy 10x baggies",
                "Place the packaging station in the motel room"),
            ["4c3a4a78-5697-4b68-a8fd-8bfbe7ee57e0"] = new QuestNames("Keeping it Fresh",
                "Place the soil bag and seed vial in the motel room trash can",
                "Buy a trash bag from the hardware store",
                "Bag the contents of the trash can",
                "Dispose of the trash bag"),
            ["a1c3b3d6-e9ec-4153-9ee4-da7e93349f3b"] = new QuestNames("On the Grind",
                "Wait for a message from a customer",
                "Schedule your first deal",
                "Complete your first deal",
                "Buy and place another grow tent",
                "Complete 3 deals",
                "Talk to Uncle Nelson at a payphone",
                null /* no location: Open the contacts app */,
                null /* no location: Select a friend of an unlocked customer in your contacts app */,
                "Open the map app to see your potential customers",
                "Offer a free sample to a potential customer"),
            ["9ada39cf-8ad7-48b7-ad56-b81847650e4d"] = new QuestNames("Moving Up",
                "Save $800 for a new property",
                "Talk to Mrs. Ming at the Chinese restaurant",
                "Purchase the room above the Chinese Restaurant",
                "Move the grow tents and packaging station to the new room",
                "Unlock 10 customers"),
            ["04b6e82d-fb51-4caa-baf1-4724e16cf155"] = new QuestNames("Dodgy Dealing",
                "Talk to Uncle Nelson at a payphone",
                "Unlock Chloe, Ludwig, or Beth as customers",
                "Reach 'friendly' relationship status with Chloe, Ludwig, or Beth",
                "Talk to Benji Coleman in Motel Room #2",
                "Recruit Benji Coleman as a dealer",
                "Provide Benji with at least 10x Weed",
                "Assign at least 3 customers to Benji",
                "Wait for Benji to complete a deal",
                "Collect the cash from Benji"),
            ["7187a66d-0359-4caa-93bc-8dcae901e679"] = new QuestNames("Mixing Mania",
                "Talk to Uncle Nelson at a payphone",
                "Purchase a mixing station from the hardware store",
                "Place the mixing station",
                "Go to Gas-Mart",
                "Purchase at least one mixing ingredient",
                "Start a new mix at the mixing station",
                "Wait for the mix to complete",
                "Collect the new product",
                null /* no location: Talk to {NPCShortName(uncle_nelson)} at a payphone */,
                "Mix a strain worth at least $60"),
            ["830e2efe-b98f-495d-a44e-c17c7c94f517"] = new QuestNames("Making the Rounds",
                "Talk to the real estate agent",
                "Talk to the dealership manager",
                "Talk to the mechanic"),
            ["e5314966-09b3-42a0-9757-cb1a09acf999"] = new QuestNames("Needin' the Green",
                "Earn $10,000"),
            ["9b192cde-b87f-4ee7-8f43-b8e3775a04c7"] = new QuestNames("Wretched Hive of Scum and Villainy",
                "Talk to Uncle Nelson at a payphone",
                "Gain access to the warehouse",
                "Talk to the merchant",
                "Talk to the arms dealer",
                "Talk to the fixer"),
            ["a63d0e02-84fa-4922-96a3-18cad4c05fc9"] = new QuestNames("We Need To Cook",
                "Talk to Uncle Nelson at a payphone",
                "Unlock the pseudo supplier in Westville",
                "Purchase a chemistry station from Oscar",
                "Purchase a lab oven from Oscar",
                "Purchase acid from Oscar",
                "Purchase phosphorus from Oscar",
                "Message Shirley about buying some pseudo",
                "Cook liquid meth at the chemistry station",
                "Bake the liquid meth with the lab oven"),
            ["004e1462-b447-4c46-a8b8-74a4f48ff6a9"] = new QuestNames("Money Management",
                "Deposit cash at an ATM"),
            ["a3f6ef26-47eb-462a-ad58-8767d45a1737"] = new QuestNames("Clean Cash",
                "Talk to Uncle Nelson at a payphone",
                "Purchase a business at Ray's Realty",
                "Go to your new business",
                "Use the laundering station to start a new laundering operation",
                "Wait for the laundering operation to complete"),
            ["1a719086-5f4b-4495-8153-852994bc65d3"] = new QuestNames("Vibin' on the 'Cybin",
                "Purchase a grain bag from Fungal Phil",
                "Purchase a spore syringe from Fungal Phil",
                "Purchase a mushroom spawn station from Oscar",
                "Use the mushroom spawn station to inocculate a grain bag",
                "Purchase a mushroom bed from Oscar",
                "Purchase mushroom substrate from Fungal Phil",
                "Mix the shroom spawn into a mushroom bed",
                "Purchase an AC unit from a hardware store",
                "Use the AC unit to cool the mushroom bed",
                "Harvest the shrooms once fully grown"),
            ["85bc22f9-c4c9-438c-b38d-e046e84330b6"] = new QuestNames("Cleaners",
                "Use the management clipboard to assign the cleaner to a locker",
                "Assign a trash can to the cleaner",
                "Place cash in the cleaner's locker"),
            ["c7c962c4-e486-4161-95e2-49ba01f49e49"] = new QuestNames("Botanists",
                "Use the management clipboard to assign the botanist to a locker",
                "Assign a supplies source to the botanist",
                "Assign a pot or grow tent to the botanist",
                "Set the pot/grow tent destination",
                "Place cash in the botanist's locker"),
            ["8e9bf6c1-9c89-4abe-9ac2-f01602e03404"] = new QuestNames("Handlers",
                "Use the management clipboard to assign the handler to a locker",
                "Assign a packaging station to the handler",
                "Place cash in the handler's locker"),
            ["0de99478-27ef-4cc5-83a0-d6c62cb7001d"] = new QuestNames("Chemists",
                "Use the management clipboard to assign the chemist to a locker",
                "Assign a station to the chemist",
                "Place cash in the chemist's locker"),
            ["1a5e1096-bf76-4f61-8564-8217665dc943"] = new QuestNames("Unfavourable Agreements",
                "Read the message from the unknown contact",
                "Meet the stranger at the parking lot next to Taco Ticklers"),
            ["57540e44-dcb9-49d1-99e1-8c35783bbdc0"] = new QuestNames("Finishing the Job",
                "Talk to Uncle Nelson at a payphone",
                "Talk to Billy at the chemical plant about buying explosives",
                "Trade Billy 20x cocaine in return for RDX",
                "Get Sam to dig access to the tunnel under Hyland Manor",
                "Wait for Sam to dig access to the tunnel",
                "Talk to Stan about turning the RDX into a bomb",
                "Kill the thief who keeps stealing Stan's supplies. He is often seen at the docks at night.",
                "Get Stan to turn the RDX into a bomb",
                "Plant the bomb under Hyland Manor",
                "Wait for the bomb to detonate"),
        };

        /// <summary>
        /// Resolved NPC names by object pointer, so repeated lookups skip reading the ID from the game.
        /// Only valid within one scene - see <see cref="ClearNpcCache"/>.
        /// </summary>
        private static readonly ConcurrentDictionary<IntPtr, string> _npcNamesByPointer = new ConcurrentDictionary<IntPtr, string>();

        private static Dictionary<string, string> _npcNames;
        private static Dictionary<string, string> _propertyNames;
        private static Dictionary<string, string> _itemNames;

        #region Game object lookups

        /// <summary>Gets the APWorld name of an NPC, or its display name if the APWorld has none.</summary>
        public static string GetNpcName(NPC npc, string fallback = "")
        {
            if (npc == null) return fallback;

            IntPtr pointer = npc.Pointer;
            if (_npcNamesByPointer.TryGetValue(pointer, out string name)) return name;

            name = ResolveNpcName(Try(() => npc.ID));
            if (!string.IsNullOrEmpty(name))
            {
                _npcNamesByPointer[pointer] = name;
                return name;
            }

            name = Try(() => npc.LongDisplayName);
            return string.IsNullOrEmpty(name) ? fallback : name;
        }

        /// <summary>Forgets cached NPC objects. Call on every scene change, when they are destroyed.</summary>
        public static void ClearNpcCache()
        {
            _npcNamesByPointer.Clear();
        }

        /// <summary>Gets the APWorld name of a property or business.</summary>
        public static string GetPropertyName(Property property)
        {
            if (property == null) return "";
            return ResolvePropertyName(Try(() => property.PropertyCode)) ?? Try(() => property.PropertyName) ?? "";
        }

        /// <summary>Gets the APWorld name of an item (without the " Unlock" suffix).</summary>
        public static string GetItemName(ItemDefinition item)
        {
            if (item == null) return "";
            return ResolveItemName(Try(() => item.ID)) ?? Try(() => item.Name) ?? "";
        }

        /// <summary>Gets the APWorld title of a quest.</summary>
        public static string GetQuestTitle(Quest quest)
        {
            if (quest == null) return "Unknown";

            return FindQuest(quest)?.Title
                ?? Try(() => quest.EnglishTitle)
                ?? Try(() => quest.DisplayTitle)
                ?? Try(() => quest.name)
                ?? "Unknown";
        }

        /// <summary>Gets the APWorld title of a quest entry.</summary>
        public static string GetQuestEntryTitle(QuestEntry entry)
        {
            if (entry == null) return "Unknown";

            string title = null;
            try
            {
                var quest = entry.ParentQuest;
                if (quest == null) quest = entry.GetComponentInParent<Quest>();
                if (quest != null)
                {
                    var names = FindQuest(quest);
                    int index = entry.QuestEntryIndex;
                    if (names != null && index >= 0 && index < names.Entries.Length)
                        title = names.Entries[index];
                }
            }
            catch
            {
                // Entry is not attached to a quest yet - use its display title
            }

            return title ?? Try(() => entry.DisplayTitle) ?? Try(() => entry.name) ?? "Unknown";
        }

        #endregion

        #region ID resolution (no game types, so it can be tested outside the game)

        /// <summary>Gets the APWorld name for a game NPC ID, or null if the APWorld has none.</summary>
        public static string ResolveNpcName(string npcId)
        {
            if (_npcNames == null && Core.DataLoaded)
            {
                var names = new List<string>();
                foreach (var item in Data_Items.GetItemsByAnyTag("Customer", "Dealer", "Supplier"))
                {
                    names.Add(StripSuffix(StripSuffix(item, " Unlocked"), " Recruited"));
                }
                _npcNames = BuildMap(names, _npcAliases);
            }
            return Lookup(_npcNames, npcId);
        }

        /// <summary>Gets the APWorld name for a game property code, or null if the APWorld has none.</summary>
        public static string ResolvePropertyName(string propertyCode)
        {
            if (_propertyNames == null && Core.DataLoaded)
            {
                _propertyNames = BuildMap(Data_Items.GetItemsByAnyTag("Drug Making Property", "Business Property"), null);
            }
            return Lookup(_propertyNames, propertyCode);
        }

        /// <summary>Gets the APWorld name for a game item ID, or null if the APWorld has none.</summary>
        public static string ResolveItemName(string itemId)
        {
            if (_itemNames == null && Core.DataLoaded)
            {
                var names = new List<string>();
                foreach (var item in Data_Items.GetItemsByTag("Level Up Reward"))
                {
                    if (item.EndsWith(" Unlock", StringComparison.Ordinal)) names.Add(StripSuffix(item, " Unlock"));
                }
                _itemNames = BuildMap(names, _itemAliases);
            }
            return Lookup(_itemNames, itemId);
        }

        /// <summary>Gets the game item ID for an APWorld item name the game spells differently.</summary>
        public static bool TryGetRenamedItemId(string itemName, out string itemId)
        {
            return _fillerItemIds.TryGetValue(itemName, out itemId);
        }

        /// <summary>Gets the APWorld location name for a quest entry, or null if it has none.</summary>
        public static string ResolveQuestLocation(string questGuid, int entryIndex)
        {
            if (questGuid == null || !_quests.TryGetValue(questGuid, out var quest)) return null;
            if (entryIndex < 0 || entryIndex >= quest.Entries.Length || quest.Entries[entryIndex] == null) return null;
            return $"{quest.Title}|{quest.Entries[entryIndex]}";
        }

        #endregion

        private static QuestNames FindQuest(Quest quest)
        {
            string guid = Try(() => quest.StaticGUID);
            if (!string.IsNullOrEmpty(guid) && _quests.TryGetValue(guid, out var names)) return names;

            guid = Try(() => quest.GUID.ToString());
            return guid != null && _quests.TryGetValue(guid, out names) ? names : null;
        }

        private static Dictionary<string, string> BuildMap(IEnumerable<string> names, Dictionary<string, string> aliases)
        {
            var map = new Dictionary<string, string>();
            foreach (var name in names) map[Normalize(name)] = name;
            if (aliases != null)
            {
                foreach (var kvp in aliases) map[kvp.Key] = kvp.Value;
            }
            return map;
        }

        private static string Lookup(Dictionary<string, string> map, string id)
        {
            if (map == null || string.IsNullOrEmpty(id)) return null;
            return map.TryGetValue(Normalize(id), out var name) ? name : null;
        }

        /// <summary>Reduces a name or ID to lowercase letters and digits without accents.</summary>
        private static string Normalize(string text)
        {
            var result = new StringBuilder(text.Length);
            foreach (char c in StringHelper.NormalizeForComparison(text))
            {
                if (char.IsLetterOrDigit(c)) result.Append(c);
            }
            return result.ToString();
        }

        private static string StripSuffix(string text, string suffix)
        {
            return text.EndsWith(suffix, StringComparison.Ordinal) ? text.Substring(0, text.Length - suffix.Length) : text;
        }

        /// <summary>
        /// Reads a game string, treating errors and empty text as null. Localized getters throw
        /// when an object has no localized string assigned.
        /// </summary>
        private static string Try(Func<string> getter)
        {
            try
            {
                string value = getter();
                return string.IsNullOrEmpty(value) ? null : value;
            }
            catch
            {
                return null;
            }
        }
    }
}
