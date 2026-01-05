
using QuickType.GemBundles;
using QuickType.Hats;
using QuickType.Sets;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace The_Clue_Master_Server
{

    public class ItemsManager
    {

        public static Dictionary<int,Hat> hatsDictionary = new Dictionary<int, Hat>();
        public static Dictionary<int, Set> setsDictionary = new Dictionary<int, Set>();
        public static Dictionary<int, GemBundle> gemBundlesDictionary = new Dictionary<int, GemBundle>();
        public static void InitializeItems()
        {
            InitializeHats();
            InitializeSets();
            InitializeGemBundles();
        }
        private static void InitializeHats()
        {
            using StreamReader r = new StreamReader(Constants.HATS_JSON_PATH);
            string json = r.ReadToEnd();
            var allHats = Hats.FromJson(json);
            foreach (var hat in allHats.Items)
            {
                hatsDictionary.Add((int)hat.Id, hat);
            }
        }
        private static void InitializeSets()
        {
            using StreamReader r = new StreamReader(Constants.SETS_JSON_PATH);
            string json = r.ReadToEnd();
            var allSets = Sets.FromJson(json);
            foreach (var set in allSets.Items)
            {
                setsDictionary.Add((int)set.Id, set);
            }
        }
        private static void InitializeGemBundles()
        {
            using StreamReader r = new StreamReader(Constants.GEM_BUNDLES_JSON_PATH);
            string json = r.ReadToEnd();
            var allGemBundles = GemBundles.FromJson(json);
            foreach (var gemBundle in allGemBundles.Items)
            {
                gemBundlesDictionary.Add((int)gemBundle.Id, gemBundle);
            }
        }
        public static IPurchasableWithGold GetItemWithId(int _itemId)
        {
            if (hatsDictionary.ContainsKey(_itemId))
                return hatsDictionary[_itemId];
            else if (setsDictionary.ContainsKey(_itemId))
                return setsDictionary[_itemId];
            else if (gemBundlesDictionary.ContainsKey(_itemId))
                return gemBundlesDictionary[_itemId];
            return null;
        }
    }
}
