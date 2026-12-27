using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for SDW → DOC.</summary>
public sealed class SdwToDocLogic : ConversionPairLogicBase
{
    public override string From => "sdw";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "SDW to DOC";
}
