using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → PSB.</summary>
public sealed class GifToPsbLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to PSB";
}
