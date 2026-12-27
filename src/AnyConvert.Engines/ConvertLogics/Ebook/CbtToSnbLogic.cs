using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBT → SNB.</summary>
public sealed class CbtToSnbLogic : ConversionPairLogicBase
{
    public override string From => "cbt";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBT to SNB";
}
