using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OFD → ODT.</summary>
public sealed class OfdToOdtLogic : ConversionPairLogicBase
{
    public override string From => "ofd";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OFD to ODT";
}
