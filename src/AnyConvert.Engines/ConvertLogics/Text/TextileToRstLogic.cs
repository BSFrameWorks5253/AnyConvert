using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Textile → reStructuredText.</summary>
public sealed class TextileToRstLogic : ConversionPairLogicBase
{
    public override string From => "textile";
    public override string To => "rst";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Textile to reStructuredText";
}
