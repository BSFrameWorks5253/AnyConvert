using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Split Archive → GZ.</summary>
public sealed class SplitToGzLogic : ConversionPairLogicBase
{
    public override string From => "split";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Split Archive to GZ";
}
