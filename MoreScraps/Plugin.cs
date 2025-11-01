using BepInEx;
using BepInEx.Logging;
using LethalLib.Modules;
using MoreScraps.Behaviors;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace MoreScraps
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    public class Plugin : BaseUnityPlugin
    {
        public static Plugin Instance { get; private set; } = null!;
        internal new static ManualLogSource Logger { get; private set; } = null!;
       
        private void Awake()
        {
            Logger = base.Logger;
            Instance = this;

            AssetBundle assetBundle = AssetBundle.LoadFromFile(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "morescrapsbundle"));

            Item ricardScrap = assetBundle.LoadAsset<Item>("Assets/Items/Bouteille_Ricard/Ricard.asset");
            ricardScrap.minValue = 110;
            ricardScrap.maxValue = 150;

            GrabbableObject ricardScript = ricardScrap.spawnPrefab.AddComponent<Ricard>();
            ricardScript.grabbable = true;
            ricardScript.grabbableToEnemies = true;
            ricardScript.isInFactory = true;
            ricardScript.itemProperties = ricardScrap;

            NetworkPrefabs.RegisterNetworkPrefab(ricardScrap.spawnPrefab);
            Utilities.FixMixerGroups(ricardScrap.spawnPrefab);
            Items.RegisterScrap(ricardScrap, 65, Levels.LevelTypes.All);
        }

        private void NetcodePatcher()
        {
            var types = Assembly.GetExecutingAssembly().GetTypes();
            foreach (var type in types)
            {
                var methods = type.GetMethods(BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                foreach (var method in methods)
                {
                    var attributes = method.GetCustomAttributes(typeof(RuntimeInitializeOnLoadMethodAttribute), false);
                    if (attributes.Length > 0)
                    {
                        method.Invoke(null, null);
                    }
                }
            }
        }
    }
}
