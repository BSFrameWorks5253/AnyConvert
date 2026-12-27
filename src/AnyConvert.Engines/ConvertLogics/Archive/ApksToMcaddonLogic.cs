using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for APKS (Android split APKs) → Minecraft add-on.</summary>
public sealed class ApksToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "apks";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "APKS (Android split APKs) to Minecraft add-on";
}
