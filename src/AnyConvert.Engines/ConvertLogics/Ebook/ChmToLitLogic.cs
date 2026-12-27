using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CHM → LIT.</summary>
public sealed class ChmToLitLogic : ConversionPairLogicBase
{
    public override string From => "chm";
    public override string To => "lit";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CHM to LIT";
}
