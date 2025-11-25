using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;
using Wish;

namespace MoreBooks
{
    public static class PluginInformation
    {
        public const string ID = "com.eisen.morebooks";
        public const string NAME = "More Books";
        public const string VERSION = "1.0.0";
    }

    [BepInPlugin(PluginInformation.ID, PluginInformation.NAME, PluginInformation.VERSION)]
    public class MoreBooksPlugin : BaseUnityPlugin
    {
        public static ManualLogSource logger;

        private void Awake()
        {
            logger = this.Logger;
            try
            {
                Logger.LogInfo($"Patching '{PluginInformation.NAME}' plugin, Id: '{PluginInformation.ID}', Version: '{PluginInformation.VERSION}'");
                Harmony harmony = new Harmony(PluginInformation.ID);
                harmony.PatchAll();
            }
            catch (Exception e)
            {
                logger.LogError("MoreBooks plugin failed to patch:\n" + e.ToString());
            }
        }

        [HarmonyPatch(typeof(MineGenerator2))]
        [HarmonyPatch("AttemptToDropBook")]
        public static class MineGenerator2_Patch
        {

            private const float _baseBookDropRate = 0.0025f; // 1 in 400 (0.25%)

#if X2
            public static float BookDropRate = _baseBookDropRate * 2f; // 1 in 200 (0.5%)
#elif X4
            public static float BookDropRate = _baseBookDropRate * 4f; // 1 in 100 (1%)
#elif X8
            public static float BookDropRate = _baseBookDropRate * 8f; // 1 in 50 (2%)
#elif X16
            public static float BookDropRate = _baseBookDropRate * 16f; // 1 in 25 (4%)
#elif X0
            public static float BookDropRate = 0f; // 0%
#endif

            [HarmonyPrefix]
            public static bool AttemptToDropBookPrefix(MineGenerator2 __instance, Vector3 position)
            {
                try
                {
                    if (BookDropRate != 0f && __instance.canDropBook && SceneSettingsManager.Instance.sceneDictionary[ScenePortalManager.ActiveSceneIndex].mapType == MapType.Mine && Utilities.Chance(BookDropRate))
                    {
                        __instance.SpawnBook(position);
                    }
                    return false;
                }
                catch (Exception e)
                {
                    logger.LogError("MoreBooks Plugin exception on AttemptToDropBookPrefix:\n" + e.ToString());
                    return true;
                }
            }


            // Original code below for reference

            //public void AttemptToDropBook(Vector3 position)
            //{
            //    if (canDropBook && SceneSettingsManager.Instance.sceneDictionary[ScenePortalManager.ActiveSceneIndex].mapType == MapType.Mine && Utilities.Chance(0.0025f))
            //    {
            //        SpawnBook(position);
            //    }
            //}

            //public void SpawnBook(Vector3 position)
            //{
            //    int num = UnityEngine.Random.Range(0, _bookDrop.Count);
            //    if (!GameSave.CurrentCharacter.Encylopdeia.ContainsKey((short)num) || !Utilities.Chance(0.6666f))
            //    {
            //        Pickup.Spawn(position.x, position.y, position.z, _bookDrop[num].id, 1, homeIn: false, 1f);
            //    }
            //}
        }
    }
}

