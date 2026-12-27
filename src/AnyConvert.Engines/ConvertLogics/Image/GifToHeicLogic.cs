using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → HEIC.</summary>
public sealed class GifToHeicLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to HEIC";
}
