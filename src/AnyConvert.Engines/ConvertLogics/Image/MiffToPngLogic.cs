using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → PNG.</summary>
public sealed class MiffToPngLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to PNG";
}
