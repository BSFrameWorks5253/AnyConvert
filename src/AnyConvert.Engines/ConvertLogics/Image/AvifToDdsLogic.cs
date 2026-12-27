using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for AVIF → DDS.</summary>
public sealed class AvifToDdsLogic : ConversionPairLogicBase
{
    public override string From => "avif";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "AVIF to DDS";
}
