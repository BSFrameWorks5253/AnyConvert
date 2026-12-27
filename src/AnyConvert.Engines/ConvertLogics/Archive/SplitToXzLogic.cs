using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Split Archive → XZ.</summary>
public sealed class SplitToXzLogic : ConversionPairLogicBase
{
    public override string From => "split";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Split Archive to XZ";
}
