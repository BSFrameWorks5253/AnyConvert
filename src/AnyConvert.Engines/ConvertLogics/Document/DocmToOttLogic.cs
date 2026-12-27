using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOCM → OTT.</summary>
public sealed class DocmToOttLogic : ConversionPairLogicBase
{
    public override string From => "docm";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOCM to OTT";
}
