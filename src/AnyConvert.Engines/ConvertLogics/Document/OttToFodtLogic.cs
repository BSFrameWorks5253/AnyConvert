using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OTT → FODT.</summary>
public sealed class OttToFodtLogic : ConversionPairLogicBase
{
    public override string From => "ott";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OTT to FODT";
}
