using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → JPG.</summary>
public sealed class IcnsToJpgLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to JPG";
}
