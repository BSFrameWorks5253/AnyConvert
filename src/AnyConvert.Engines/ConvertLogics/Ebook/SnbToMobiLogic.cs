using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for SNB → MOBI.</summary>
public sealed class SnbToMobiLogic : ConversionPairLogicBase
{
    public override string From => "snb";
    public override string To => "mobi";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "SNB to MOBI";
}
