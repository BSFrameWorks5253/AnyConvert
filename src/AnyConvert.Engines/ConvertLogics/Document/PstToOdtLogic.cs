using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PST → ODT.</summary>
public sealed class PstToOdtLogic : ConversionPairLogicBase
{
    public override string From => "pst";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PST to ODT";
}
