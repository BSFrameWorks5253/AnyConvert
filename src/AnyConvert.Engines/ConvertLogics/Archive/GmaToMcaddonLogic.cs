using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Garry's Mod addon (GMA) → Minecraft add-on.</summary>
public sealed class GmaToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "gma";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Garry's Mod addon (GMA) to Minecraft add-on";
}
