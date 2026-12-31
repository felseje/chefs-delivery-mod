namespace ChefsDelivery.Helpers;

using System;
using ChefsDelivery.Models;
using ChefsDelivery;

internal static class DishPriceResolver
{
    public static int GetDishPrice(Dish dish, ModConfig config)
    {
        return dish.Key switch
        {
            "TidalFeast" => Math.Max(250, config.TidalFeastPrice),
            "EnchantedForestPicnic" => Math.Max(250, config.EnchantedForestPicnicPrice),
            "DeepDelversStew" => Math.Max(500, config.DeepDelversStewPrice),
            "BountifulHarvestPie" => Math.Max(750, config.BountifulHarvestPiePrice),
            "BraveheartSoup" => Math.Max(1000, config.BraveheartSoupPrice),
            _ => dish.ShopPrice
        };
    }
}
