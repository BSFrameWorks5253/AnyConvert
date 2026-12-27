using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for FB2 → SNB.</summary>
public sealed class Fb2ToSnbLogic : ConversionPairLogicBase
{
    public override string From => "fb2";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "FB2 to SNB";
}
