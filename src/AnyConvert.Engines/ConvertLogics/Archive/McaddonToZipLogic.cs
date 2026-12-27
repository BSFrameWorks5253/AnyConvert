using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft add-on → ZIP.</summary>
public sealed class McaddonToZipLogic : ConversionPairLogicBase
{
    public override string From => "mcaddon";
    public override string To => "zip";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft add-on to ZIP";
}
