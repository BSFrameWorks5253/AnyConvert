using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for NUPKG (NuGet package) → Minecraft world template.</summary>
public sealed class NupkgToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "nupkg";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "NUPKG (NuGet package) to Minecraft world template";
}
