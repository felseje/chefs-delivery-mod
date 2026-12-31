namespace ChefsDelivery;

using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.GameData;
using StardewValley.Buffs;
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
    private bool _horseMusicActive;
    private int _fadeTicksLeft;
    private string HorseCueId => $"{ModManifest.UniqueID}_HorseMusic";
    private string HorseBuffId => $"{ModManifest.UniqueID}_HorseBonus";
    private const int ExtraHorseSpeed = 7;
    private const int FadeOutTicks = 15; // 60 ticks = 1 segundo

    internal static readonly Dish[] Dishes =
    [
        new("TidalFeast", 2, 2500, 25, 258, new BuffAttributesData { LuckLevel = 3, FishingLevel = 3 }),
        new("EnchantedForestPicnic", 3, 2500, 75, 343, new BuffAttributesData { LuckLevel = 1, Speed = 2, ForagingLevel = 2, MagneticRadius = 192 }),
        new("DeepDelversStew", 0, 5000, 125, 429, new BuffAttributesData { LuckLevel = 1, Attack = 2, MiningLevel = 3, MagneticRadius = 160 }),
        new("BountifulHarvestPie", 1, 7500, 50, 429, new BuffAttributesData { FarmingLevel = 2, ForagingLevel = 2, Speed = 2, MagneticRadius = 256 }),
        new("BraveheartSoup", 4, 10000, 150, 686, new BuffAttributesData { LuckLevel = 1, Defense = 2, Speed = 2, Immunity = 3, MaxStamina = 330 })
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

        // Tidal Feast
        api.AddNumberOption(
            manifest: ModManifest,
            getValue: () => _config.TidalFeastPrice,
            setValue: value => _config.TidalFeastPrice = value,
            name: () => Helper.Translation.Get("config.dish.tidal-feast-price"),
            min: 250,
            max: 1000000,
            interval: 250
        );

        // Enchanted Forest Picnic
        api.AddNumberOption(
            manifest: ModManifest,
            getValue: () => _config.EnchantedForestPicnicPrice,
            setValue: value => _config.EnchantedForestPicnicPrice = value,
            name: () => Helper.Translation.Get("config.dish.enchanted-forest-picnic-price"),
            min: 250,
            max: 1000000,
            interval: 250
        );

        // Deep Delver's Stew
        api.AddNumberOption(
            manifest: ModManifest,
            getValue: () => _config.DeepDelversStewPrice,
            setValue: value => _config.DeepDelversStewPrice = value,
            name: () => Helper.Translation.Get("config.dish.deep-delvers-stew-price"),
            min: 500,
            max: 1000000,
            interval: 500
        );

        // Bountiful Harvest Pie
        api.AddNumberOption(
            manifest: ModManifest,
            getValue: () => _config.BountifulHarvestPiePrice,
            setValue: value => _config.BountifulHarvestPiePrice = value,
            name: () => Helper.Translation.Get("config.dish.bountiful-harvest-pie-price"),
            min: 750,
            max: 1000000,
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
        foreach (var dish in Dishes.Where(dish => e.NameWithoutLocale.IsEquivalentTo(GetTextureAsset(dish))))
        {
            e.LoadFromModFile<Texture2D>($"assets/{NamingHelper.ToSnakeCase(dish.Key)}.png", AssetLoadPriority.Medium);
        }

        if (e.NameWithoutLocale.IsEquivalentTo("Data/AudioChanges"))
        {
            e.Edit(asset =>
            {
                var data = asset.AsDictionary<string, AudioCueData>().Data;
                data[HorseCueId] = new AudioCueData
                {
                    Id = HorseCueId,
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
                    Price = GetDishPrice(dish) / 2,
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

        if (FoodBuffHelper.HasActiveDish(Game1.player, Dishes[0].ItemId) is false) // TidalFeast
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
            StopHorseMusic();
            return;
        }

        var player = Game1.player;

        bool shouldHaveBonus = ModRules.HasHorseBonus(
            isRiding: player.isRidingHorse(),
            hasPie: FoodBuffHelper.HasActiveDish(player, Dishes[3].ItemId),   // BountifulHarvestPie
            hasSoup: FoodBuffHelper.HasActiveDish(player, Dishes[4].ItemId)); // BraveheartSoup

        bool hasBonus = player.hasBuff(HorseBuffId);

        if (shouldHaveBonus && !hasBonus)
        {
            player.applyBuff(new Buff(
                id: HorseBuffId,
                duration: Buff.ENDLESS,
                effects: new BuffEffects { Speed = { ExtraHorseSpeed } })
            {
                visible = false
            });
        }
        else if (!shouldHaveBonus && hasBonus)
        {
            player.buffs.Remove(HorseBuffId);
        }

        if (shouldHaveBonus && _config.EnableHorseMusic)
        {
            EnsureHorseMusicPlaying();
        }
        else
        {
            FadeOutHorseMusic();
        }
    }

    private void EnsureHorseMusicPlaying()
    {
        if (_horseMusicActive)
        {
            // Montou de novo no meio do fade: volta ao volume cheio.
            if (_fadeTicksLeft > 0)
            {
                _fadeTicksLeft = 0;
                SetHorseMusicVolume(1f);
            }

            return;
        }

        Game1.changeMusicTrack(HorseCueId, track_interruptable: false, MusicContext.MusicPlayer);
        _horseMusicActive = true;
    }

    private void FadeOutHorseMusic()
    {
        if (!_horseMusicActive)
        {
            return;
        }

        if (_fadeTicksLeft == 0)
        {
            _fadeTicksLeft = FadeOutTicks;
        }

        _fadeTicksLeft--;
        SetHorseMusicVolume(_fadeTicksLeft / (float)FadeOutTicks);

        if (_fadeTicksLeft == 0)
        {
            StopHorseMusic();
        }
    }

    private void SetHorseMusicVolume(float volume)
    {
        // Só mexe no volume se a faixa tocando for a do cavalo.
        if (Game1.currentSong is { } song && song.Name == HorseCueId)
        {
            song.Volume = volume;
        }
    }

    private void StopHorseMusic()
    {
        if (!_horseMusicActive)
        {
            return;
        }

        Game1.stopMusicTrack(MusicContext.MusicPlayer);
        _horseMusicActive = false;
        _fadeTicksLeft = 0;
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

            stock[item] = new ItemStockInformation(GetDishPrice(dish), ShopMenu.infiniteStock);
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


    private int GetDishPrice(Dish dish)
    {
        int price = dish.Key switch
        {
            "TidalFeast" => _config.TidalFeastPrice,
            "EnchantedForestPicnic" => _config.EnchantedForestPicnicPrice,
            "DeepDelversStew" => _config.DeepDelversStewPrice,
            "BountifulHarvestPie" => _config.BountifulHarvestPiePrice,
            "BraveheartSoup" => _config.BraveheartSoupPrice,
            _ => dish.ShopPrice
        };

        return Math.Max(0, price);
    }
}
