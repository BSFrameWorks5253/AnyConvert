using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Textile → Man page.</summary>
public sealed class TextileToManLogic : ConversionPairLogicBase
{
    public override string From => "textile";
    public override string To => "man";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Textile to Man page";
}
