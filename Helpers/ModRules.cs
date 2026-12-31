namespace ChefsDelivery;

using System;

internal static class ModRules
{
    public const float BarHeightMultiplier = 1.55f;
    public const int MaxBarHeight = 568;

    public static bool HasHorseBonus(bool isRiding, bool hasPie, bool hasSoup) =>
        isRiding && (hasPie || hasSoup);

    public static int BoostedBarHeight(int height) =>
        Math.Min((int)(height * BarHeightMultiplier), MaxBarHeight);
}
