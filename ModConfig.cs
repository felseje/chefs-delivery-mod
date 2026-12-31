using StardewModdingAPI;

namespace ChefsDelivery;

public sealed class ModConfig
{
    public SButton OpenMenuKey { get; set; } = SButton.K;

    public bool EnableHorseMusic { get; set; } = true;

    public int TidalFeastPrice { get; set; } = 2500;
    public int EnchantedForestPicnicPrice { get; set; } = 2500;
    public int DeepDelversStewPrice { get; set; } = 5000;
    public int BountifulHarvestPiePrice { get; set; } = 7500;
    public int BraveheartSoupPrice { get; set; } = 10000;
}
