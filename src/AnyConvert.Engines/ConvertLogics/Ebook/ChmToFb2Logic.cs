using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Ebook;

/// <summary>Conversion logic script for CHM → FB2.</summary>
public sealed class ChmToFb2Logic : ConversionPairLogicBase
{
    public override string From => "chm";
    public override string To => "fb2";
    public override FormatCategory Category => FormatCategory.Ebook;
    public override string DisplayName => "CHM to FB2";
}
