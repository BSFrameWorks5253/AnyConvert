using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for NUPKG (NuGet package) → ISO.</summary>
public sealed class NupkgToIsoLogic : ConversionPairLogicBase
{
    public override string From => "nupkg";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "NUPKG (NuGet package) to ISO";
}
