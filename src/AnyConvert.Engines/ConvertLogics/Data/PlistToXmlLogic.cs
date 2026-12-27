using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Property list → XML.</summary>
public sealed class PlistToXmlLogic : ConversionPairLogicBase
{
    public override string From => "plist";
    public override string To => "xml";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Property list to XML";
}
