using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → SGI.</summary>
public sealed class GifToSgiLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to SGI";
}
