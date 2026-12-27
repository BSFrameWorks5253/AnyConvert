using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for XPS → DOC.</summary>
public sealed class XpsToDocLogic : ConversionPairLogicBase
{
    public override string From => "xps";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "XPS to DOC";
}
