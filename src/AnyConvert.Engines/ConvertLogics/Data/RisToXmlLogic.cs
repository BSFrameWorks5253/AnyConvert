using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for RIS references → XML.</summary>
public sealed class RisToXmlLogic : ConversionPairLogicBase
{
    public override string From => "ris";
    public override string To => "xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "RIS references to XML";
}
