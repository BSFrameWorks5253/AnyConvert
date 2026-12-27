using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → PNG.</summary>
public sealed class ApngToPngLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to PNG";
}
