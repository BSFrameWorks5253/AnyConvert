using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → PNG.</summary>
public sealed class PsbToPngLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to PNG";
}
