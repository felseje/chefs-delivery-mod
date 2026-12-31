namespace ChefsDelivery;

using System.IO;
using System.Linq;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData;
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
    private HorseMusicHelper _horseMusic = null!;

    private const string HorseCueIdSuffix = "_HorseMusic";
    private const string HorseBuffIdSuffix = "_HorseBonus";

    public override void Entry(IModHelper helper)
    {
        _log = new LogHelper(this.Monitor);
        _config = helper.ReadConfig<ModConfig>();
        _translation = new TranslationHelper(helper.Translation);

        string horseCueId = $"{ModManifest.UniqueID}{HorseCueIdSuffix}";
        string horseBuffId = $"{ModManifest.UniqueID}{HorseBuffIdSuffix}";
        _horseMusic = new HorseMusicHelper(horseCueId, horseBuffId);

        helper.Events.Input.ButtonPressed += OnButtonPressed;
        helper.Events.Content.AssetRequested += OnAssetRequested;
        helper.Events.Content.LocaleChanged += OnLocaleChanged;
        helper.Events.GameLoop.GameLaunched += OnGameLaunched;
        helper.Events.Display.MenuChanged += OnMenuChanged;
        helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
    }

    private void OnGameLaunched(object? sender, GameLaunchedEventArgs e)
    {
        Helper.GameContent.InvalidateCache("Data/AudioChanges");
        var api = Helper.ModRegistry.GetApi<IGenericModConfigMenuApi>("spacechase0.GenericModConfigMenu");

        if (api is null)
        {
            _log.Info(_translation.Get("log.gmcm.not-detected"));
            return;
        }

        api.Register(
            manifest: ModManifest,
            reset: () => _config = new ModConfig(),
            save: () =>
            {
                Helper.WriteConfig(_config);
                Helper.GameContent.InvalidateCache("Data/Objects");
            }
        );

        api.AddKeybind(
            manifest: ModManifest,
            getValue: () => _config.OpenMenuKey,
            setValue: value => _config.OpenMenuKey = value,
            name: () => Helper.Translation.Get("config.open-menu-key.name"),
            tooltip: () => Helper.Translation.Get("config.open-menu-key.description")
        );

        api.AddBoolOption(
            manifest: ModManifest,
            getValue: () => _config.EnableHorseMusic,
            setValue: value => _config.EnableHorseMusic = value,
            name: () => Helper.Translation.Get("config.horse-music.name"),
            tooltip: () => Helper.Translation.Get("config.horse-music.description")
        );

        RegisterDishPriceOptions(api);
    }

    private void RegisterDishPriceOptions(IGenericModConfigMenuApi api)
    {
        // Tidal Feast
        api.AddNumberOption(
            manifest: ModManifest,
            getValue: () => _config.TidalFeastPrice,
            setValue: value => _config.TidalFeastPrice = value,
            name: () => Helper.Translation.Get("config.dish.tidal-feast-price"),
            min: 250,
            max: 250000,
            interval: 250
        );

        // Enchanted Forest Picnic
        api.AddNumberOption(
            manifest: ModManifest,
            getValue: () => _config.EnchantedForestPicnicPrice,
            setValue: value => _config.EnchantedForestPicnicPrice = value,
            name: () => Helper.Translation.Get("config.dish.enchanted-forest-picnic-price"),
            min: 250,
            max: 250000,
            interval: 250
        );

        // Deep Delver's Stew
        api.AddNumberOption(
            manifest: ModManifest,
            getValue: () => _config.DeepDelversStewPrice,
            setValue: value => _config.DeepDelversStewPrice = value,
            name: () => Helper.Translation.Get("config.dish.deep-delvers-stew-price"),
            min: 500,
            max: 500000,
            interval: 500
        );

        // Bountiful Harvest Pie
        api.AddNumberOption(
            manifest: ModManifest,
            getValue: () => _config.BountifulHarvestPiePrice,
            setValue: value => _config.BountifulHarvestPiePrice = value,
            name: () => Helper.Translation.Get("config.dish.bountiful-harvest-pie-price"),
            min: 750,
            max: 750000,
            interval: 250
        );

        // Braveheart Soup
        api.AddNumberOption(
            manifest: ModManifest,
            getValue: () => _config.BraveheartSoupPrice,
            setValue: value => _config.BraveheartSoupPrice = value,
            name: () => Helper.Translation.Get("config.dish.braveheart-soup-price"),
            min: 1000,
            max: 1000000,
            interval: 500
        );
    }

    private void OnLocaleChanged(object? sender, LocaleChangedEventArgs e)
    {
        Helper.GameContent.InvalidateCache("Data/Objects");
    }

    private void OnAssetRequested(object? sender, AssetRequestedEventArgs e)
    {
        foreach (var dish in DishCatalog.Dishes.Where(dish => e.NameWithoutLocale.IsEquivalentTo(DishCatalog.GetTextureAsset(dish))))
        {
            e.LoadFromModFile<Texture2D>($"assets/{NamingHelper.ToSnakeCase(dish.Key)}.png", AssetLoadPriority.Medium);
        }

        if (e.NameWithoutLocale.IsEquivalentTo("Data/AudioChanges"))
        {
            e.Edit(asset =>
            {
                var data = asset.AsDictionary<string, AudioCueData>().Data;
                data[$"{ModManifest.UniqueID}{HorseCueIdSuffix}"] = new AudioCueData
                {
                    Id = $"{ModManifest.UniqueID}{HorseCueIdSuffix}",
                    Category = "Music",
                    FilePaths = [Path.Combine(Helper.DirectoryPath, "assets", "william_tell_overture_finale_v3.ogg")],
                    StreamedVorbis = true,
                    Looped = true
                };
            });
            return;
        }

        if (!e.NameWithoutLocale.IsEquivalentTo("Data/Objects"))
        {
            return;
        }

        e.Edit(asset =>
        {
            var data = asset.AsDictionary<string, ObjectData>().Data;

            foreach (var dish in DishCatalog.Dishes)
            {
                var dishKey = NamingHelper.ToSnakeCase(dish.Key);

                data[dish.ItemId] = new ObjectData
                {
                    Name = dish.ItemId,
                    DisplayName = Helper.Translation.Get($"dish.{dishKey}.name"),
                    Description = Helper.Translation.Get($"dish.{dishKey}.description"),
                    Type = "Cooking",
                    Category = SObject.CookingCategory,
                    Price = DishPriceResolver.GetDishPrice(dish, _config) / 2,
                    Texture = DishCatalog.GetTextureAsset(dish),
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

        OrderMenuHelper.OpenChefsMenu(
            DishCatalog.Dishes,
            dish => DishPriceResolver.GetDishPrice(dish, _config),
            _log,
            _translation);
    }

    private void OnMenuChanged(object? sender, MenuChangedEventArgs e)
    {
        if (e.NewMenu is not BobberBar bobberBar)
        {
            return;
        }

        if (FoodBuffHelper.HasActiveDish(Game1.player, DishCatalog.Dishes[0].ItemId) is false) // TidalFeast
        {
            return;
        }

        bobberBar.bobberBarHeight = ModRules.BoostedBarHeight(bobberBar.bobberBarHeight);
        bobberBar.bobberBarPos = ModRules.MaxBarHeight - bobberBar.bobberBarHeight;
    }

    private void OnUpdateTicked(object? sender, UpdateTickedEventArgs e)
    {
        if (!Context.IsWorldReady)
        {
            _horseMusic.Stop();
            return;
        }

        var player = Game1.player;

        bool shouldHaveBonus = ModRules.HasHorseBonus(
            isRiding: player.isRidingHorse(),
            hasPie: FoodBuffHelper.HasActiveDish(player, DishCatalog.Dishes[3].ItemId),   // BountifulHarvestPie
            hasSoup: FoodBuffHelper.HasActiveDish(player, DishCatalog.Dishes[4].ItemId)); // BraveheartSoup

        _horseMusic.Update(
            shouldHaveBonus: shouldHaveBonus,
            enableHorseMusic: _config.EnableHorseMusic,
            player: player
        );
    }
}
