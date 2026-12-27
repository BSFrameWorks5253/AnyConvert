using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.Z → ISO.</summary>
public sealed class TzToIsoLogic : ConversionPairLogicBase
{
    public override string From => "tz";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.Z to ISO";
}
