using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → HEIC.</summary>
public sealed class PcdToHeicLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to HEIC";
}
