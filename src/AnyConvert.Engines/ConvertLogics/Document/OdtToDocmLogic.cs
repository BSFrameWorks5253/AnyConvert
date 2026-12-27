using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ODT → DOCM.</summary>
public sealed class OdtToDocmLogic : ConversionPairLogicBase
{
    public override string From => "odt";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ODT to DOCM";
}
