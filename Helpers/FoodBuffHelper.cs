using System;
using StardewValley;

namespace ChefsDelivery.Helpers;

internal static class FoodBuffHelper
{
    public static bool HasActiveDish(Farmer farmer, string dishItemId)
    {
        if (string.IsNullOrWhiteSpace(dishItemId))
        {
            throw new ArgumentException("Value cannot be null or whitespace.", nameof(dishItemId));
        }

        if (farmer == null)
        {
            throw new ArgumentNullException(nameof(farmer));
        }

        farmer.buffs.AppliedBuffs.TryGetValue("food", out var food);
        return food?.source == dishItemId;
    }
}
