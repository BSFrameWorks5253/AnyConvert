using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for NUPKG (NuGet package) → Modrinth modpack.</summary>
public sealed class NupkgToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "nupkg";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "NUPKG (NuGet package) to Modrinth modpack";
}
