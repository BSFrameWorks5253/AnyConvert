using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Split Archive → 7Z.</summary>
public sealed class SplitToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "split";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Split Archive to 7Z";
}
