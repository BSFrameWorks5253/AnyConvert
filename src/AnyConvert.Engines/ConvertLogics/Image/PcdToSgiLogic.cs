using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → SGI.</summary>
public sealed class PcdToSgiLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "sgi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to SGI";
}
