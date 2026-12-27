using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → PNG.</summary>
public sealed class PcxToPngLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to PNG";
}
