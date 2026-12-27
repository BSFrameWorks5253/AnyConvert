using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for HAR → XML.</summary>
public sealed class HarToXmlLogic : ConversionPairLogicBase
{
    public override string From => "har";
    public override string To => "xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "HAR to XML";
}
