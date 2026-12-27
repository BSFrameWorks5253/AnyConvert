using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CB7 → SNB.</summary>
public sealed class Cb7ToSnbLogic : ConversionPairLogicBase
{
    public override string From => "cb7";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CB7 to SNB";
}
