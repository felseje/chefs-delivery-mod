namespace ChefsDelivery.Helpers;

using System;
using System.Collections.Generic;
using ChefsDelivery.Models;
using StardewValley;
using StardewValley.Menus;

/// <summary>
/// Abre o menu remoto de pedidos do chef do deserto.
/// </summary>
internal static class OrderMenuHelper
{
    public static void OpenChefsMenu(
        Dish[] dishes,
        Func<Dish, int> getPrice,
        LogHelper log,
        TranslationHelper translation)
    {
        var stock = new Dictionary<ISalable, ItemStockInformation>();

        foreach (var dish in dishes)
        {
            if (ItemRegistry.Create("(O)" + dish.ItemId, allowNull: true) is not { } item)
            {
                log.Warn(translation.Get("log.item.create-failed", new { itemId = dish.ItemId }));
                continue;
            }

            stock[item] = new ItemStockInformation(getPrice(dish), ShopMenu.infiniteStock);
        }

        if (stock.Count == 0)
        {
            log.Error(translation.Get("log.menu.no-valid-items"));
            return;
        }

        Game1.activeClickableMenu = new ShopMenu("ChefsDeliveryShop", stock, 0);
    }
}
