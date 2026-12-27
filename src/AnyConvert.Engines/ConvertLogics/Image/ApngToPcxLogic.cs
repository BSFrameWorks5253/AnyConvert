using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → PCX.</summary>
public sealed class ApngToPcxLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to PCX";
}
