using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOCM → DOC.</summary>
public sealed class DocmToDocLogic : ConversionPairLogicBase
{
    public override string From => "docm";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOCM to DOC";
}
