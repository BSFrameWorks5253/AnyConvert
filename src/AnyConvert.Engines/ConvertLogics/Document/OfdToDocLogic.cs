using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OFD → DOC.</summary>
public sealed class OfdToDocLogic : ConversionPairLogicBase
{
    public override string From => "ofd";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OFD to DOC";
}
