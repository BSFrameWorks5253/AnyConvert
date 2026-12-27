using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → DDS.</summary>
public sealed class PcxToDdsLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to DDS";
}
