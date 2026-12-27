using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for GIF → MIFF.</summary>
public sealed class GifToMiffLogic : ConversionPairLogicBase
{
    public override string From => "gif";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "GIF to MIFF";
}
