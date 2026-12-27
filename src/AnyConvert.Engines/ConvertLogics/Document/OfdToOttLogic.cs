using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OFD → OTT.</summary>
public sealed class OfdToOttLogic : ConversionPairLogicBase
{
    public override string From => "ofd";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OFD to OTT";
}
