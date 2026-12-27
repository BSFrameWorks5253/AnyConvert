using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OpenXPS → DOC.</summary>
public sealed class OxpsToDocLogic : ConversionPairLogicBase
{
    public override string From => "oxps";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OpenXPS to DOC";
}
