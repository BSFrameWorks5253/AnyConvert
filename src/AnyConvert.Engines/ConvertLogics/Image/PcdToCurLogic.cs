using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → CUR.</summary>
public sealed class PcdToCurLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to CUR";
}
