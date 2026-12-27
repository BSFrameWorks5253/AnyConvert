using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for RB → SNB.</summary>
public sealed class RbToSnbLogic : ConversionPairLogicBase
{
    public override string From => "rb";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "RB to SNB";
}
