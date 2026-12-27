using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for PRC → SNB.</summary>
public sealed class PrcToSnbLogic : ConversionPairLogicBase
{
    public override string From => "prc";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "PRC to SNB";
}
