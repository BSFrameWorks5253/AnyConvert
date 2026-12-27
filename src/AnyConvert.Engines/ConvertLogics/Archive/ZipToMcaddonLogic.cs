using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZIP → Minecraft add-on.</summary>
public sealed class ZipToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "zip";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZIP to Minecraft add-on";
}
