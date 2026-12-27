using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for XPS → DOCM.</summary>
public sealed class XpsToDocmLogic : ConversionPairLogicBase
{
    public override string From => "xps";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "XPS to DOCM";
}
