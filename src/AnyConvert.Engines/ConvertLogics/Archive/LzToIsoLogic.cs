using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LZ → ISO.</summary>
public sealed class LzToIsoLogic : ConversionPairLogicBase
{
    public override string From => "lz";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LZ to ISO";
}
