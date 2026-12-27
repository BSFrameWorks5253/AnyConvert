using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → JPG.</summary>
public sealed class DpxToJpgLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to JPG";
}
