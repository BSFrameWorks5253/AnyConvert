using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → JPG.</summary>
public sealed class ApngToJpgLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to JPG";
}
