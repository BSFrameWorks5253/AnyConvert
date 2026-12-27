using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for SNB → FB2.</summary>
public sealed class SnbToFb2Logic : ConversionPairLogicBase
{
    public override string From => "snb";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "SNB to FB2";
}
