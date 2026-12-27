using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → PNG.</summary>
public sealed class CurToPngLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to PNG";
}
