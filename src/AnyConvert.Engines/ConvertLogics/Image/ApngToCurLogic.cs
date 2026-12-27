using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → CUR.</summary>
public sealed class ApngToCurLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to CUR";
}
