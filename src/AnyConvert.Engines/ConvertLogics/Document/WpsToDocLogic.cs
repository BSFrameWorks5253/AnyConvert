using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPS → DOC.</summary>
public sealed class WpsToDocLogic : ConversionPairLogicBase
{
    public override string From => "wps";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPS to DOC";
}
