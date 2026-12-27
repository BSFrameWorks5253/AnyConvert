using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → DDS.</summary>
public sealed class HgtToDdsLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to DDS";
}
