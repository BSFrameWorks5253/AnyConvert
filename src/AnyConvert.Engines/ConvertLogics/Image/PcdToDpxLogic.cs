using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → DPX.</summary>
public sealed class PcdToDpxLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to DPX";
}
