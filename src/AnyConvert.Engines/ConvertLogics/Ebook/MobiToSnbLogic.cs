using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for MOBI → SNB.</summary>
public sealed class MobiToSnbLogic : ConversionPairLogicBase
{
    public override string From => "mobi";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "MOBI to SNB";
}
