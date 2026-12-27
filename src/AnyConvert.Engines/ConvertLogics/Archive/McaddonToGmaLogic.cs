using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft add-on → Garry's Mod addon (GMA).</summary>
public sealed class McaddonToGmaLogic : ConversionPairLogicBase
{
    public override string From => "mcaddon";
    public override string To => "gma";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft add-on to Garry's Mod addon (GMA)";
}
