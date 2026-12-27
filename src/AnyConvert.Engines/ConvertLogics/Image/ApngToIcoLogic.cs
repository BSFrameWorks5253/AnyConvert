using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → ICO.</summary>
public sealed class ApngToIcoLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to ICO";
}
