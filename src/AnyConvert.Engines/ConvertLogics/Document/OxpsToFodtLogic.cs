using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OpenXPS → FODT.</summary>
public sealed class OxpsToFodtLogic : ConversionPairLogicBase
{
    public override string From => "oxps";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OpenXPS to FODT";
}
