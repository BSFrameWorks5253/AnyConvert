using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → DPX.</summary>
public sealed class ApngToDpxLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to DPX";
}
