using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPD → EML.</summary>
public sealed class WpdToEmlLogic : ConversionPairLogicBase
{
    public override string From => "wpd";
    public override string To => "eml";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPD to EML";
}
