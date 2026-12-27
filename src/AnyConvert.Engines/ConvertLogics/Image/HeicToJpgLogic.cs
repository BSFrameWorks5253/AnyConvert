using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → JPG.</summary>
public sealed class HeicToJpgLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to JPG";
}
