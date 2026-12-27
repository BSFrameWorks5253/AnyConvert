using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Split Archive → ISO.</summary>
public sealed class SplitToIsoLogic : ConversionPairLogicBase
{
    public override string From => "split";
    public override string To => "iso";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Split Archive to ISO";
}
