using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → JPG.</summary>
public sealed class PcdToJpgLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to JPG";
}
