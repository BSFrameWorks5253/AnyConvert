using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for AZW → SNB.</summary>
public sealed class AzwToSnbLogic : ConversionPairLogicBase
{
    public override string From => "azw";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "AZW to SNB";
}
