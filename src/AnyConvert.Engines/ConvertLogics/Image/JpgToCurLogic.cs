using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → CUR.</summary>
public sealed class JpgToCurLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to CUR";
}
