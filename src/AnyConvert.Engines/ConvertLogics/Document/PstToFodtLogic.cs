using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for PST → FODT.</summary>
public sealed class PstToFodtLogic : ConversionPairLogicBase
{
    public override string From => "pst";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "PST to FODT";
}
