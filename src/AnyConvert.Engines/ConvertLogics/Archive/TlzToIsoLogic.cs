using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.LZ → ISO.</summary>
public sealed class TlzToIsoLogic : ConversionPairLogicBase
{
    public override string From => "tlz";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.LZ to ISO";
}
