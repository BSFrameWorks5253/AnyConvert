using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ZIP → ISO.</summary>
public sealed class ZipToIsoLogic : ConversionPairLogicBase
{
    public override string From => "zip";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ZIP to ISO";
}
