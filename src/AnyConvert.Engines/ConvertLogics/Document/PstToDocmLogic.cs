using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PST → DOCM.</summary>
public sealed class PstToDocmLogic : ConversionPairLogicBase
{
    public override string From => "pst";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PST to DOCM";
}
