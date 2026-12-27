using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOT → ODT.</summary>
public sealed class DotToOdtLogic : ConversionPairLogicBase
{
    public override string From => "dot";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOT to ODT";
}
