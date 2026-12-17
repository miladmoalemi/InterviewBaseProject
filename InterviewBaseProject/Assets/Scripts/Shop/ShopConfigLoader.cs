using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Shop
{
    public static class ShopConfigLoader
    {
        private const string ResourcePath = "ShopConfig";

        public static ShopSection[] Load()
        {
            TextAsset asset = Resources.Load<TextAsset>(ResourcePath);
            if (asset == null)
                return Fail($"Missing Resources/{ResourcePath}.json.");

            return Parse(asset.text);
        }

        public static ShopSection[] Parse(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return Fail("Empty JSON.");

            ShopConfig config;
            try
            {
                config = JsonUtility.FromJson<ShopConfig>(json);
            }
            catch (ArgumentException exception)
            {
                return Fail(exception.Message);
            }

            if (config?.sections == null)
                return Fail("Missing sections array.");

            var sectionIds = new HashSet<string>(StringComparer.Ordinal);
            var itemIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (ShopSection section in config.sections)
            {
                if (string.IsNullOrWhiteSpace(section?.id))
                    return Fail("Missing section ID.");

                section.id = section.id.Trim();
                if (!sectionIds.Add(section.id))
                    return Fail($"Duplicate section ID '{section.id}'.");

                if (section.items == null)
                    return Fail($"Missing items array in section '{section.id}'.");

                foreach (ShopItem item in section.items)
                {
                    if (string.IsNullOrWhiteSpace(item?.id))
                        return Fail($"Missing item ID in section '{section.id}'.");

                    item.id = item.id.Trim();
                    if (!itemIds.Add(item.id))
                        return Fail($"Duplicate item ID '{item.id}'.");

                    if (!item.TryValidate(out string error))
                        return Fail(error);
                }

                section.items = section.items.OrderBy(item => item.displayOrder).ToArray();
            }

            return config.sections.OrderBy(section => section.displayOrder).ToArray();
        }

        private static ShopSection[] Fail(string message)
        {
            Debug.LogError($"Shop configuration error: {message}");
            return Array.Empty<ShopSection>();
        }
    }
}
