using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → DDS.</summary>
public sealed class GifToDdsLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to DDS";
}
