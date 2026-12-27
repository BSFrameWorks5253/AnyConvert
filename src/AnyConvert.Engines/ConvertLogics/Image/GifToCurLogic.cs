using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → CUR.</summary>
public sealed class GifToCurLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to CUR";
}
