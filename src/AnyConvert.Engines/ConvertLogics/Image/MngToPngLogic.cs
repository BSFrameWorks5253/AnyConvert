using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → PNG.</summary>
public sealed class MngToPngLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to PNG";
}
