using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for SNB → CBZ.</summary>
public sealed class SnbToCbzLogic : ConversionPairLogicBase
{
    public override string From => "snb";
    public override string To => "cbz";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "SNB to CBZ";
}
