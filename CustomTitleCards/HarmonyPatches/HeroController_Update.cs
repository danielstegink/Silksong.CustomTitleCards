using HarmonyLib;
using System.Linq;
using UnityEngine;

namespace CustomTitleCards.HarmonyPatches
{
    [HarmonyPatch(typeof(HeroController), "Update")]
    public static class HeroController_Update
    {
        [HarmonyPostfix]
        public static void Postfix(HeroController __instance)
        {
            GrandMotherSilk();
        }

        #region Grand Mother Silk
        /// <summary>
        /// Stores the title image
        /// </summary>
        private static GameObject? gmsImage;

        /// <summary>
        /// Stores the title text
        /// </summary>
        private static GameObject? gmsText;

        /// <summary>
        /// GMS uses custom title card logic for English localisations, but uses the regular logic for other localisations.
        /// So after we enter Cradle_03, we need to disable the custom logic and enable the regular logic.
        /// </summary>
        private static void GrandMotherSilk()
        {
            // If we aren't in Cradle_03, we don't have to do anything
            if (!GameManager.instance.sceneName.Equals("Cradle_03"))
            {
                gmsImage = null;
                gmsText = null;
                return;
            }

            // If the cached objects are null, we need to get them
            if (gmsImage == null &&
                gmsText == null)
            {
                GameObject[] gameObjects = UnityEngine.Object.FindObjectsByType<GameObject>(UnityEngine.FindObjectsSortMode.InstanceID).ToArray();
                GameObject bossTitle = gameObjects.Where(x => x.name.Equals("Boss Title")).First();
                Transform titleText = bossTitle.transform.Find("Title Text");
                Transform silkTitleImage = titleText.Find("Silk_Title_Image");
                gmsImage = silkTitleImage.gameObject;
                Transform silkTitleText = titleText.Find("Silk_Title_Text");
                gmsText = silkTitleText.gameObject;
            }


#pragma warning disable CS8602 // Dereference of a possibly null reference.
            gmsImage.SetActive(false);
            gmsText.SetActive(true);
#pragma warning restore CS8602 // Dereference of a possibly null reference.
        }
        #endregion
    }
}
