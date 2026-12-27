using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for NUPKG (NuGet package) → Minecraft add-on.</summary>
public sealed class NupkgToMcaddonLogic : ConversionPairLogicBase
{
    public override string From => "nupkg";
    public override string To => "mcaddon";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "NUPKG (NuGet package) to Minecraft add-on";
}
