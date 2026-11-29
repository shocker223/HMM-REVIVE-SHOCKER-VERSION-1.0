using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Assets.ClientApiObjects;
using Assets.ClientApiObjects.Components;
using HeavyMetalMachines;
using HeavyMetalMachines.DataTransferObjects.Battlepass;
using HeavyMetalMachines.Items.DataTransferObjects;
using HeavyMetalMachines.Match;
using Hoplon.Unity.Loading;
using Pocketverse;
using UnityEngine;

namespace HmmRevive
{
    public static class Sprays
    {
        private static readonly Dictionary<string, Guid> Wishes = new Dictionary<string, Guid>();

        public static Guid ParseId(string value)
        {
            // The Steam build uses .NET 3.5, which has no Guid.TryParseExact.
            if (value == null || value.Length != 32 || !value.All(Uri.IsHexDigit)) return Guid.Empty;
            return new Guid(value);
        }

        public static Dictionary<Guid, string> WriteCatalog()
        {
            var textures = new Dictionary<Guid, string>();
            try
            {
                var collection = GameHubBehaviour.Hub?.InventoryColletion;
                if (collection == null || collection.AllItemTypes.Count == 0) return textures;
                var shipped = new HashSet<string>(Loading.Content.content.Select(c => c.AssetName), StringComparer.OrdinalIgnoreCase);
                var lines = new List<string>();
                foreach (var item in collection.AllItemTypes.Values.OrderBy(i => i.Name, StringComparer.Ordinal))
                {
                    string texture = TextureOf(item);
                    if (string.IsNullOrEmpty(texture) || !shipped.Contains(texture)) continue;
                    var category = collection.GetCategoryById(item.ItemCategoryId);
                    if (category?.CustomizationSlots == null || !category.CustomizationSlots.Any()) continue;
                    textures[item.Id] = texture;
                    lines.Add(item.Id.ToString("N") + "\t" + Effects.Title(item));
                }
                string path = Path.Combine(Path.GetDirectoryName(Application.dataPath) ?? ".", "hmmrevive-sprays.txt");
                File.WriteAllLines(path, lines.ToArray());
                Log.Info($"sprays: {lines.Count} shipped");
            }
            catch (Exception e) { Log.Error("spray catalog failed: " + e); }
            return textures;
        }

        private static string TextureOf(ItemTypeScriptableObject item)
        {
            try { return item.GetComponent<SprayItemTypeComponent>()?.Texture; }
            catch { return null; }
        }

        public static void Wish(string name, string value)
        {
            if (string.IsNullOrEmpty(name)) return;
            Guid id = ParseId(value);
            if (id == Guid.Empty) Wishes.Remove(name);
            else Wishes[name] = id;
        }

        public static void ApplyToPlayer(PlayerData player)
        {
            if (player == null || player.IsBot || player.IsNarrator) return;
            if (Wishes.TryGetValue(player.Name, out Guid id)) Apply(player.Customizations, id);
        }

        public static void Apply(CustomizationContent customizations, Guid id)
        {
            if (id == Guid.Empty || customizations == null) return;
            try
            {
                var collection = GameHubBehaviour.Hub?.InventoryColletion;
                if (collection == null || !collection.AllItemTypes.TryGetValue(id, out var item)) return;
                string texture = TextureOf(item);
                if (string.IsNullOrEmpty(texture) || !Loading.Content.content.Any(c =>
                    string.Equals(c.AssetName, texture, StringComparison.OrdinalIgnoreCase))) return;
                var category = collection.GetCategoryById(item.ItemCategoryId);
                if (category?.CustomizationSlots == null) return;
                foreach (var slot in category.CustomizationSlots)
                    customizations.SetGuidAndSlot(slot, id);
                Log.Info("equipped spray: " + item.Name);
            }
            catch (Exception e) { Log.Error("could not equip spray: " + e); }
        }
    }
}
