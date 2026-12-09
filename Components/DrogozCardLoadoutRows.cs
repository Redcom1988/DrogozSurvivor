using DrogozSurvivor.Modules;
using RoR2;
using RoR2.UI;
using UnityEngine;
using LoadoutPanelController = RoR2.UI.LoadoutPanelController;
using OnLoadoutPanelController = On.RoR2.UI.LoadoutPanelController;

namespace DrogozSurvivor.Components
{
    public static class DrogozCardLoadoutRows
    {
        private static bool hooked;
        private static GameObject rowPrefab;
        private static GameObject buttonPrefab;

        public static void Init()
        {
            if (hooked)
                return;

            OnLoadoutPanelController.Rebuild += OnRebuild;
            hooked = true;
        }

        private static void OnRebuild(OnLoadoutPanelController.orig_Rebuild orig, LoadoutPanelController self)
        {
            DrogozCardLoadoutRow[] oldRows = self.GetComponentsInChildren<DrogozCardLoadoutRow>(true);
            for (int i = 0; i < oldRows.Length; i++)
            {
                if (!oldRows[i])
                    continue;

                oldRows[i].gameObject.SetActive(false);
                Object.Destroy(oldRows[i].gameObject);
            }

            try
            {
                orig(self);
            }
            catch (System.Exception e)
            {
                Log.Error("LoadoutPanelController.Rebuild failed. Skipping Drogoz card row for this rebuild. " + e.Message);
                return;
            }

            if (!self || !DrogozConfig.LoadoutCardsEnabledAtStartup)
                return;

            MPEventSystemLocator locator = self.GetComponent<MPEventSystemLocator>();
            LocalUser localUser = locator && locator.eventSystem ? locator.eventSystem.localUser : null;
            NetworkUser networkUser = localUser != null ? localUser.currentNetworkUser : null;
            if (networkUser == null)
                return;

            CharacterBody body = BodyCatalog.GetBodyPrefabBodyComponent(networkUser.bodyIndexPreference);
            if (!body || !body.GetComponent<DrogozCardLoadoutComponent>())
                return;

            LoadPrefabs();
            if (!rowPrefab || !buttonPrefab)
                return;

            GameObject rowObject = Object.Instantiate(rowPrefab, self.transform);
            rowObject.name = "DrogozCardLoadoutRow";
            DrogozCardLoadoutRow row = rowObject.AddComponent<DrogozCardLoadoutRow>();
            row.Build(self, body, buttonPrefab);
        }

        private static void LoadPrefabs()
        {
            if (!rowPrefab)
                rowPrefab = LegacyResourcesAPI.Load<GameObject>("Prefabs/UI/Loadout/Row");

            if (!buttonPrefab)
                buttonPrefab = LegacyResourcesAPI.Load<GameObject>("Prefabs/UI/Loadout/LoadoutButton");
        }
    }
}
