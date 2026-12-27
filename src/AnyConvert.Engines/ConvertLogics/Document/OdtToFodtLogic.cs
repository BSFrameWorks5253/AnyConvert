using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for ODT → FODT.</summary>
public sealed class OdtToFodtLogic : ConversionPairLogicBase
{
    public override string From => "odt";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "ODT to FODT";
}
