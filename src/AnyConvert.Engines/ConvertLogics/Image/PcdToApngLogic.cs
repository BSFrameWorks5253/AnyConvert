using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → APNG.</summary>
public sealed class PcdToApngLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to APNG";
}
