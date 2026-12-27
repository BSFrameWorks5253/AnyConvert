using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OTT → DOC.</summary>
public sealed class OttToDocLogic : ConversionPairLogicBase
{
    public override string From => "ott";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OTT to DOC";
}
