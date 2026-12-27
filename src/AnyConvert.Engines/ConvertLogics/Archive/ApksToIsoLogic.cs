using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for APKS (Android split APKs) → ISO.</summary>
public sealed class ApksToIsoLogic : ConversionPairLogicBase
{
    public override string From => "apks";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "APKS (Android split APKs) to ISO";
}
