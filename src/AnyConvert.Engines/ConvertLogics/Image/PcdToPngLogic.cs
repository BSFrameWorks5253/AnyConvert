using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → PNG.</summary>
public sealed class PcdToPngLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to PNG";
}
