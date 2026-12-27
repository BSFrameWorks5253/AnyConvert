using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for JPG → DPX.</summary>
public sealed class JpgToDpxLogic : ConversionPairLogicBase
{
    public override string From => "jpg";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "JPG to DPX";
}
