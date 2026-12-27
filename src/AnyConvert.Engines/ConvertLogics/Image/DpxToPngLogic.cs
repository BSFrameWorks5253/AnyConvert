using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DPX → PNG.</summary>
public sealed class DpxToPngLogic : ConversionPairLogicBase
{
    public override string From => "dpx";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DPX to PNG";
}
