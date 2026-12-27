using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → MIFF.</summary>
public sealed class PcdToMiffLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to MIFF";
}
