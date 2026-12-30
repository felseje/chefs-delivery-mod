namespace ChefsDelivery.Tests;

using System;
using System.Linq;
using System.Reflection;
using StardewValley.GameData.Buffs;
using Xunit;

public sealed class DishTests
{
    [Fact]
    public void Dishes_ContainExpectedKeys()
    {
        string[] expected =
        [
            "DeepDelversStew",
            "BountifulHarvestPie",
            "TidalFeast",
            "EnchantedForestPicnic",
            "BraveheartSoup"
        ];

        var actual = ModEntry.Dishes.Select(dish => dish.Key).ToHashSet();
        Assert.Equal(expected.Length, actual.Count);
        Assert.True(expected.All(key => actual.Contains(key)));
    }

    [Fact]
    public void ItemId_PrefixesKey()
    {
        Assert.All(ModEntry.Dishes, dish => Assert.Equal("chefsdelivery_" + dish.Key, dish.ItemId));
    }

    [Fact]
    public void Dishes_HaveUniqueKeysAndItemIds()
    {
        Assert.Equal(ModEntry.Dishes.Length, ModEntry.Dishes.Select(dish => dish.Key).Distinct().Count());
        Assert.Equal(ModEntry.Dishes.Length, ModEntry.Dishes.Select(dish => dish.ItemId).Distinct().Count());
    }

    [Fact]
    public void Dishes_HaveValidValuesAndAtLeastOneBuff()
    {
        var numericTypes = new[] { typeof(int), typeof(int?), typeof(float), typeof(float?) };
        var buffFields = typeof(BuffAttributesData)
            .GetFields(BindingFlags.Public | BindingFlags.Instance)
            .Where(field => numericTypes.Contains(field.FieldType))
            .ToArray();

        Assert.NotEmpty(buffFields);

        foreach (var dish in ModEntry.Dishes)
        {
            Assert.True(dish.SpriteIndex >= 0);
            Assert.True(dish.ShopPrice > 0);
            Assert.True(dish.Edibility > 0);
            Assert.True(dish.BuffDuration > 0);
            Assert.NotNull(dish.Buff);

            var buffValues = buffFields
                .Select(field => field.GetValue(dish.Buff))
                .Where(value => value is not null)
                .Select(Convert.ToSingle);
            Assert.Contains(buffValues, value => value > 0);
        }
    }
}
