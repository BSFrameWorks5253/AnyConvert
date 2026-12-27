using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OpenXPS → DOCM.</summary>
public sealed class OxpsToDocmLogic : ConversionPairLogicBase
{
    public override string From => "oxps";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OpenXPS to DOCM";
}
