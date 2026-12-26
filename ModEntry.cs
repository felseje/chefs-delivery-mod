namespace ChefsDelivery;

using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData.Buffs;
using StardewValley.GameData.Objects;
using StardewValley.Menus;
using SObject = StardewValley.Object;
using ChefsDelivery.Interfaces;
using ChefsDelivery.Models;
using ChefsDelivery.Helpers;

internal sealed class ModEntry : Mod
{
    private LogHelper _log = null!;
    private ModConfig _config = null!;
    private TranslationHelper _translation = null!;

    internal static readonly Dish[] Dishes =
    [
        new("DeepDelversStew", 0, 5000, 125, 480,
            new BuffAttributesData { LuckLevel = 1, Attack = 2, MiningLevel = 3, MagneticRadius = 160 }),

        new("BountifulHarvestPie", 1, 5000, 50, 480,
            new BuffAttributesData { FarmingLevel = 2, ForagingLevel = 2, Speed = 2, MagneticRadius = 256 }),

        new("TidalFeast", 2, 1000, 25, 240,
            new BuffAttributesData { LuckLevel = 3, FishingLevel = 3 }),

        new("EnchantedForestPicnic", 3, 2500, 75, 240,
            new BuffAttributesData { LuckLevel = 1, Speed = 2, ForagingLevel = 2, MagneticRadius = 192 }),

        new("BraveheartSoup", 4, 7500, 150, 480,
            new BuffAttributesData { Speed = 2, Defense = 2, Immunity = 2, MaxStamina = 330 })
    ];

    public override void Entry(IModHelper helper)
    {
        _log = new LogHelper(this.Monitor);
        _config = helper.ReadConfig<ModConfig>();
        _translation = new TranslationHelper(helper.Translation);

        helper.Events.Input.ButtonPressed += OnButtonPressed;
        helper.Events.Content.AssetRequested += OnAssetRequested;
        helper.Events.Content.LocaleChanged += OnLocaleChanged;
        helper.Events.GameLoop.GameLaunched += OnGameLaunched;
        helper.Events.Display.MenuChanged += OnMenuChanged;
    }

    private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
    {
        var api = Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");

        if (api is null)
        {
            _log.Info(_translation.Get("log.gmcm.not-detected"));
            return;
        }

        api.Register(
            manifest: ModManifest,
            reset: () => _config = new ModConfig(),
            save: () => Helper.WriteConfig(_config)
        );

        api.AddKeybind(
            manifest: ModManifest,
            getValue: () => _config.OpenMenuKey,
            setValue: value => _config.OpenMenuKey = value,
            name: () => Helper.Translation.Get("config.open-menu-key.name"),
            tooltip: () => Helper.Translation.Get("config.open-menu-key.description")
        );
    }

    private void OnLocaleChanged(object? sender, LocaleChangedEventArgs e)
    {
        Helper.GameContent.InvalidateCache("Data/Objects");
    }

    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        foreach (var dish in Dishes.Where(dish => e.NameWithoutLocale.IsEquivalentTo(GetTextureAsset(dish))))
        {
            e.LoadFromModFile<Texture2D>($"assets/{NamingHelper.ToSnakeCase(dish.Key)}.png", AssetLoadPriority.Medium);
        }

        if (!e.NameWithoutLocale.IsEquivalentTo("Data/Objects"))
        {
            return;
        }

        e.Edit(asset =>
        {
            var data = asset.AsDictionary<string, ObjectData>().Data;

            foreach (var dish in Dishes)
            {
                var dishKey = NamingHelper.ToSnakeCase(dish.Key);

                data[dish.ItemId] = new ObjectData
                {
                    Name = dish.ItemId,
                    DisplayName = Helper.Translation.Get($"dish.{dishKey}.name"),
                    Description = Helper.Translation.Get($"dish.{dishKey}.description"),
                    Type = "Cooking",
                    Category = SObject.CookingCategory,
                    Price = dish.ShopPrice / 2,
                    Texture = GetTextureAsset(dish),
                    SpriteIndex = 0,
                    Edibility = dish.Edibility,
                    Buffs =
                    [
                        new ObjectBuffData
                        {
                            Id = $"{dish.ItemId}_Buff",
                            Duration = dish.BuffDuration,
                            CustomAttributes = dish.Buff
                        }
                    ]
                };
            }
        });
    }

    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (!Context.IsWorldReady || !Context.IsPlayerFree || Game1.activeClickableMenu != null)
        {
            return;
        }

        if (e.Button != _config.OpenMenuKey)
        {
            return;
        }

        OpenChefsMenu();
    }

    private void OnMenuChanged(object? sender, MenuChangedEventArgs e)
    {
        if (e.NewMenu is not BobberBar bobberBar)
        {
            return;
        }

        Game1.player.buffs.AppliedBuffs.TryGetValue("food", out var food);

        if (food?.source != Dishes[2].ItemId) // TidalFeast
        {
            return;
        }

        bobberBar.bobberBarHeight = Math.Min((int)(bobberBar.bobberBarHeight * 1.45f), 568);
        bobberBar.bobberBarPos = 568 - bobberBar.bobberBarHeight;
    }

    private void OpenChefsMenu()
    {
        var stock = new Dictionary<ISalable, ItemStockInformation>();

        foreach (var dish in Dishes)
        {
            if (ItemRegistry.Create("(O)" + dish.ItemId, allowNull: true) is not { } item)
            {
                _log.Warn(_translation.Get("log.item.create-failed", new { itemId = dish.ItemId }));
                continue;
            }

            stock[item] = new ItemStockInformation(dish.ShopPrice, ShopMenu.infiniteStock);
        }

        if (stock.Count == 0)
        {
            _log.Error(_translation.Get("log.menu.no-valid-items"));
            return;
        }

        Game1.activeClickableMenu = new ShopMenu("ChefsDeliveryShop", stock, 0);
    }

    private static string GetTextureAsset(Dish dish)
    {
        return $"Mods/ChefsDelivery/{dish.Key}";
    }

}
