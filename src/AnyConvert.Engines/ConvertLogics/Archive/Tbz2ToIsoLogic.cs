using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for TAR.BZ2 → ISO.</summary>
public sealed class Tbz2ToIsoLogic : ConversionPairLogicBase
{
    public override string From => "tbz2";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "TAR.BZ2 to ISO";
}
