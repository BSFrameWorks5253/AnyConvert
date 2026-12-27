using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CBC → SNB.</summary>
public sealed class CbcToSnbLogic : ConversionPairLogicBase
{
    public override string From => "cbc";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CBC to SNB";
}
