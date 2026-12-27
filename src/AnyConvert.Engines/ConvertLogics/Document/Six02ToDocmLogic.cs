using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for T602 → DOCM.</summary>
public sealed class Six02ToDocmLogic : ConversionPairLogicBase
{
    public override string From => "602";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "T602 to DOCM";
}
