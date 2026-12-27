using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CHM → RB.</summary>
public sealed class ChmToRbLogic : ConversionPairLogicBase
{
    public override string From => "chm";
    public override string To => "rb";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CHM to RB";
}
