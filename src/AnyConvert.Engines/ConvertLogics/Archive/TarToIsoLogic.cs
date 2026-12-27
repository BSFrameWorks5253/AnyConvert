using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR → ISO.</summary>
public sealed class TarToIsoLogic : ConversionPairLogicBase
{
    public override string From => "tar";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR to ISO";
}
