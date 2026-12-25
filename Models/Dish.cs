namespace ChefsDelivery.Models;

using StardewValley.GameData.Buffs;

public sealed record Dish(string Key, int SpriteIndex, int ShopPrice, int Edibility, int BuffDuration, BuffAttributesData Buff)
{
    public string ItemId => "chefsdelivery_" + Key;
}
