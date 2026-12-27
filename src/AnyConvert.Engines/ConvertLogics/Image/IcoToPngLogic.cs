using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → PNG.</summary>
public sealed class IcoToPngLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to PNG";
}
