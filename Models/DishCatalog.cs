namespace ChefsDelivery.Models;

using System;
using StardewValley.GameData.Buffs;

public static class DishCatalog
{
    public static readonly Dish[] Dishes =
    [
        new("TidalFeast", 2, 2500, 25, 258, new BuffAttributesData { LuckLevel = 3, FishingLevel = 3 }),
        new("EnchantedForestPicnic", 3, 2500, 75, 343, new BuffAttributesData { LuckLevel = 1, Speed = 2, ForagingLevel = 2, MagneticRadius = 192 }),
        new("DeepDelversStew", 0, 5000, 125, 429, new BuffAttributesData { LuckLevel = 1, Attack = 2, MiningLevel = 3, MagneticRadius = 160 }),
        new("BountifulHarvestPie", 1, 7500, 50, 429, new BuffAttributesData { FarmingLevel = 2, ForagingLevel = 2, Speed = 2, MagneticRadius = 256 }),
        new("BraveheartSoup", 4, 10000, 150, 686, new BuffAttributesData { LuckLevel = 1, Defense = 2, Speed = 2, Immunity = 3, MaxStamina = 330 })
    ];

    public static string GetTextureAsset(Dish dish)
    {
        ArgumentNullException.ThrowIfNull(dish);
        return $"Mods/ChefsDelivery/{dish.Key}";
    }
}
