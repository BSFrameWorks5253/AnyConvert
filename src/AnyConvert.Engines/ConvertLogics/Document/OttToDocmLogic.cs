using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OTT → DOCM.</summary>
public sealed class OttToDocmLogic : ConversionPairLogicBase
{
    public override string From => "ott";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OTT to DOCM";
}
