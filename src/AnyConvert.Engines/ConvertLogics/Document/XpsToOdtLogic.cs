using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for XPS → ODT.</summary>
public sealed class XpsToOdtLogic : ConversionPairLogicBase
{
    public override string From => "xps";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "XPS to ODT";
}
