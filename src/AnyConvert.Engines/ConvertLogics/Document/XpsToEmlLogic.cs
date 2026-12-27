using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for XPS → EML.</summary>
public sealed class XpsToEmlLogic : ConversionPairLogicBase
{
    public override string From => "xps";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "XPS to EML";
}
