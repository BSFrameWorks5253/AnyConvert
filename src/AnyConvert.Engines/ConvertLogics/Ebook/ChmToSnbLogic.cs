using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CHM → SNB.</summary>
public sealed class ChmToSnbLogic : ConversionPairLogicBase
{
    public override string From => "chm";
    public override string To => "snb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CHM to SNB";
}
