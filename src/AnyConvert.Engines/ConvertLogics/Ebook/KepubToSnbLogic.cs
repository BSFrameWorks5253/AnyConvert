using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for KEPUB → SNB.</summary>
public sealed class KepubToSnbLogic : ConversionPairLogicBase
{
    public override string From => "kepub";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "KEPUB to SNB";
}
