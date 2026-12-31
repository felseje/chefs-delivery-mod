namespace ChefsDelivery.Tests;

using System;
using System.Linq;
using System.Reflection;
using ChefsDelivery.Models;
using StardewValley.GameData.Buffs;
using Xunit;

public sealed class DishTests
{
    [Fact]
    public void DishesContainExpectedKeys()
    {
        // Arrange
        string[] expected =
        [
            "DeepDelversStew",
            "BountifulHarvestPie",
            "TidalFeast",
            "EnchantedForestPicnic",
            "BraveheartSoup"
        ];

        // Act
        var actualKeys = DishCatalog.Dishes.Select(dish => dish.Key).ToHashSet();

        // Assert
        Assert.Equal(expected.Length, actualKeys.Count);
        Assert.True(expected.All(key => actualKeys.Contains(key)));
    }

    [Fact]
    public void ItemIdPrefixesKey()
    {
        // Arrange

        // Act
        var prefixed = DishCatalog.Dishes
            .Select(dish => dish.ItemId == "chefsdelivery_" + dish.Key)
            .ToArray();

        // Assert
        Assert.True(prefixed.Length > 0);
        Assert.True(prefixed.All(isPrefixed => isPrefixed));
    }

    [Fact]
    public void DishesHaveUniqueKeysAndItemIds()
    {
        // Arrange

        // Act
        var distinctKeys = DishCatalog.Dishes.Select(dish => dish.Key).Distinct().Count();
        var distinctItemIds = DishCatalog.Dishes.Select(dish => dish.ItemId).Distinct().Count();

        // Assert
        Assert.Equal(DishCatalog.Dishes.Length, distinctKeys);
        Assert.Equal(DishCatalog.Dishes.Length, distinctItemIds);
    }

    [Fact]
    public void DishesHaveValidValuesAndAtLeastOneBuff()
    {
        // Arrange
        var numericTypes = new[] { typeof(int), typeof(int?), typeof(float), typeof(float?) };
        var buffFields = typeof(BuffAttributesData)
            .GetFields(BindingFlags.Public | BindingFlags.Instance)
            .Where(field => numericTypes.Contains(field.FieldType))
            .ToArray();

        // Act
        var allDishesValid = true;
        var allDishesHaveBuff = true;

        foreach (var dish in DishCatalog.Dishes)
        {
            if (dish.SpriteIndex < 0)
            {
                allDishesValid = false;
            }

            if (dish.ShopPrice <= 0)
            {
                allDishesValid = false;
            }

            if (dish.Edibility <= 0)
            {
                allDishesValid = false;
            }

            if (dish.BuffDuration <= 0)
            {
                allDishesValid = false;
            }

            if (dish.Buff is null)
            {
                allDishesHaveBuff = false;
            }

            var buffValues = buffFields
                .Select(field => field.GetValue(dish.Buff))
                .Where(value => value is not null)
                .Select(Convert.ToSingle);

            if (!buffValues.Any(value => value > 0))
            {
                allDishesHaveBuff = false;
            }
        }

        // Assert
        Assert.True(allDishesValid);
        Assert.True(allDishesHaveBuff);
    }
}
