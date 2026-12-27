using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPS → EML.</summary>
public sealed class WpsToEmlLogic : ConversionPairLogicBase
{
    public override string From => "wps";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPS to EML";
}
