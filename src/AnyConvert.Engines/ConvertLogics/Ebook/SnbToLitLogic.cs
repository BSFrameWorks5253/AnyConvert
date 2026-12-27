using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for SNB → LIT.</summary>
public sealed class SnbToLitLogic : ConversionPairLogicBase
{
    public override string From => "snb";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "SNB to LIT";
}
