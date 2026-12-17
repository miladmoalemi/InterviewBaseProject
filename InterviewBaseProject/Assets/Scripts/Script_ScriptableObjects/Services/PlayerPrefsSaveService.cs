using Currency;
using Export;
using Shop;
using UnityEngine;

namespace ScriptableObjects.Services
{
    [CreateAssetMenu(menuName = "Services/Player Prefs Save Service", fileName = "PlayerPrefsSaveService")]
    public class PlayerPrefsSaveService : ScriptableObject
    {
        public static PlayerPrefsSaveService Main
        {
            get
            {
                if (!_main)
                {
                    _main = Resources.Load<PlayerPrefsSaveService>("PlayerPrefsSaveService");
                }
                return _main;
            }
        }
        private static PlayerPrefsSaveService _main;
        public PlayerCoins Coins { get; private set; }

        public ShopService Shop { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void LoadPlayerData()
        {
            Main.Coins = new PlayerCoins(Main);
            Main.Shop = new ShopService(Main);
        }

        
        public void SaveInt(string key, int value)
        {
            PlayerPrefs.SetInt(key, value);
            PlayerPrefs.Save();
            PlayerDataJsonExporter.SaveJsonFromPlayerPrefs();
        }

        // Commit both sides of a purchase before notifying balance listeners.
        internal void SaveInts(string firstKey, int firstValue, string secondKey, int secondValue)
        {
            PlayerPrefs.SetInt(firstKey, firstValue);
            SaveInt(secondKey, secondValue);
        }

        public int LoadInt(string key, int defaultValue = 0)
        {
            return PlayerPrefs.GetInt(key, defaultValue);
        }

        public void SaveFloat(string key, float value)
        {
            PlayerPrefs.SetFloat(key, value);
            PlayerPrefs.Save();
            PlayerDataJsonExporter.SaveJsonFromPlayerPrefs();
        }

        public float LoadFloat(string key, float defaultValue = 0f)
        {
            return PlayerPrefs.GetFloat(key, defaultValue);
        }

        public void SaveString(string key, string value)
        {
            PlayerPrefs.SetString(key, value);
            PlayerPrefs.Save();
            PlayerDataJsonExporter.SaveJsonFromPlayerPrefs();
        }

        public string LoadString(string key, string defaultValue = "")
        {
            return PlayerPrefs.GetString(key, defaultValue);
        }
    }
}
