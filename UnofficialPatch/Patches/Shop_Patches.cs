using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using TotS;
using TotS.BuySell;
using TotS.Data;
using TotS.DateTime;
using TotS.Items;

namespace UnofficialPatch.Patches;

/// <summary>
/// U-05: Willow Took sells Windfall Wood, the Fire Pit (U-04) and the Outside Shed (U-02). No shop in the game sells
/// any of them; Willow is its woodworker (she sells the furniture) and the one villager whose trades take Windfall Wood,
/// so she is the one to sell wood, a ring of stones to burn it in and a shed to keep it in.
/// <list type="bullet">
/// <item>A shop's stock is rolled at each restock from the game's shop stock database (<see cref="ShopStockDatabase"/>),
/// entry by entry: owner, item, friendship range, season chances, quality weights, how many, price. Entries of this
/// mod's are added to that database, once, before the shop stock handler first reads it (a new world's shops, or a
/// save's shops being read). So a save made before this mod sees them from Willow's next restock.</item>
/// <item>What she has in stock is the game's own items, saved as its other stock, so a save still loads without this
/// mod; her next restock then leaves them out.</item>
/// </list>
/// </summary>
[HarmonyPatch]
public static class Shop_Patches
{
    internal const string WillowId = "Willow_Took";

    /// <summary>
    /// One piece of wood: more than it sells for (20) and than her trades give for it (a nut, selling for 8-10, for one;
    /// a coney, 30 a star, for five), so buying wood to sell or trade is no coin loop.
    /// </summary>
    internal const float WoodPrice = 30f;

    internal const float FirePitPrice = 150f;

    /// <summary>A small building: about her dearer furniture (cabinets 200-240, wardrobes 360).</summary>
    internal const float ShedPrice = 250f;

    private static readonly List<string> s_Added = new();
    private static string s_Problem;

    private sealed class Stock
    {
        public string ItemId;
        public float Price;
        public int Min;
        public int Max;
    }

    private static readonly Stock[] s_Stock =
    {
        new() { ItemId = FirePit_Patches.WoodTypeId, Price = WoodPrice, Min = 6, Max = 9 },
        new() { ItemId = FirePit_Patches.FirePitTypeId, Price = FirePitPrice, Min = 1, Max = 1 },
        new() { ItemId = Shed_Patches.ShedTypeId, Price = ShedPrice, Min = 1, Max = 1 },
    };

    [HarmonyPatch(typeof(ShopStockHandler), "CheckShopRegistered")]
    [HarmonyPrefix]
    private static void CheckShopRegistered_Prefix(ShopStockHandler __instance) => AddStock(__instance.m_ShopStockDatabase);

    [HarmonyPatch(typeof(ShopStockHandler), nameof(ShopStockHandler.GetShopStockEntries))]
    [HarmonyPrefix]
    private static void GetShopStockEntries_Prefix(ShopStockHandler __instance) => AddStock(__instance.m_ShopStockDatabase);

    /// <summary>Adds Willow's entries to the database, once (it is the game's asset, kept for the whole session).</summary>
    private static void AddStock(ShopStockDatabase database)
    {
        if (database == null || database.m_Entries == null || !Singleton<ItemManager>.TryGetInstance(out ItemManager items) || items == null)
        {
            return;
        }

        List<ShopStockDatabase.ShopStockDatabaseEntry> entries = database.m_Entries.ToList();
        bool changed = false;
        foreach (Stock stock in s_Stock)
        {
            if (entries.Any(e => e != null && e.OwnerID == WillowId && e.ItemType != null && e.ItemType.name == stock.ItemId))
            {
                continue;
            }

            ItemType type = items.m_ItemTypes.Values.FirstOrDefault(t => t != null && t.name == stock.ItemId);
            if (type == null)
            {
                s_Problem = $"no item type {stock.ItemId}";
                continue;
            }

            entries.Add(new ShopStockDatabase.ShopStockDatabaseEntry(type, WillowId, Entry(stock)));
            if (!s_Added.Contains(stock.ItemId))
            {
                s_Added.Add(stock.ItemId);
            }

            changed = true;
        }

        if (changed)
        {
            database.Replace(entries);
            Plugin.Log.LogInfo($"[Shop] Willow Took sells {string.Join(" and ", s_Added)}.");
        }
    }

    /// <summary>Every season, at any friendship, always stocked; one star (the wood's quality), the price as it is.</summary>
    private static ShopStockEntryData Entry(Stock stock)
    {
        ShireDateTimeConstants.Season[] seasons = (ShireDateTimeConstants.Season[])Enum.GetValues(typeof(ShireDateTimeConstants.Season));
        return new ShopStockEntryData(
            unlockID: null,
            conditionOnlyIfNotOwned: false,
            minRelationshipLevel: 1,
            maxRelationshipLevel: 10,
            seasonalChances: seasons.Select(s => new SeasonalChance(s, 1f)),
            qualityWeightings: new[] { new QualityWeighting(1, 1f), new QualityWeighting(2, 0f), new QualityWeighting(3, 0f) },
            minStock: stock.Min,
            maxStock: stock.Max,
            baseCost: stock.Price,
            qualityMultipliers: new[] { new QualityCostMultiplier(1, 1f), new QualityCostMultiplier(2, 1.5f), new QualityCostMultiplier(3, 2f) },
            seasonalMultipliers: seasons.Select(s => new SeasonalCostMultiplier(s, 1f)));
    }

    // ------------------------------------------------------------------ for the control tool

    /// <summary>Parts of the item type IDs compared: the stock, and what Willow's trades give for wood (nuts, a coney).</summary>
    private static readonly string[] s_Compared = { FirePit_Patches.WoodTypeId, FirePit_Patches.FirePitTypeId, "Hazelnut", "Chestnut", "Walnut", "Rabbit", "Coney", Shed_Patches.ShedTypeId };

    /// <summary>Willow's shop: the entries added, her stock now, and the sell values of what her trades and this stock touch.</summary>
    public static object Report(bool restock)
    {
        ShopStockHandler handler = UnityEngine.Object.FindObjectOfType<ShopStockHandler>();
        if (handler == null)
        {
            throw new InvalidOperationException("no shop stock handler (no world loaded)");
        }

        ShopStockHandler.ShopStock shop = handler.m_ShopStocks.FirstOrDefault(s => s.ShopsDatabaseEntry.ShopOwnerID == WillowId);
        if (restock)
        {
            if (shop == null)
            {
                throw new InvalidOperationException("Willow Took's shop is not registered");
            }

            shop.RefreshShopStockDebug();
        }

        Singleton<ItemManager>.TryGetInstance(out ItemManager items);
        return new
        {
            added = s_Added,
            problem = s_Problem,
            inDatabase = handler.m_ShopStockDatabase.Entries.Where(e => e.OwnerID == WillowId && e.ItemType != null && s_Stock.Any(s => s.ItemId == e.ItemType.name))
                .Select(e => new { item = e.ItemType.name, e.ShopStockEntryData.BaseCost }).ToList(),
            shop = shop == null ? null : new
            {
                id = shop.ShopsDatabaseEntry.ShopID,
                refreshEvery = shop.ShopsDatabaseEntry.StockRefreshRate,
                daysActive = shop.CurrentStockDaysActive,
                count = shop.ShopInventory.Count,
                ours = shop.ShopInventory.Where(i => i != null && s_Stock.Any(s => s.ItemId == i.ItemType.name))
                    .GroupBy(i => i.ItemType.name)
                    .Select(g => new { item = g.Key, count = g.Count(), price = handler.GetStockCost(shop.ShopsDatabaseEntry.ShopID, g.First()) }).ToList(),
            },
            sellValues = items == null ? null : items.m_ItemTypes.Values
                .Where(t => t != null && s_Compared.Any(part => t.name.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0))
                .Select(t => new { item = t.name, sell = t.TryGetAspect(out SellableAspect sellable) && sellable != null ? sellable.BaseSellValue : (float?)null })
                .ToList(),
        };
    }
}
