using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for SNB → RB.</summary>
public sealed class SnbToRbLogic : ConversionPairLogicBase
{
    public override string From => "snb";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "SNB to RB";
}
