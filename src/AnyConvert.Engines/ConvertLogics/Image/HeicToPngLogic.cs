using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → PNG.</summary>
public sealed class HeicToPngLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to PNG";
}
