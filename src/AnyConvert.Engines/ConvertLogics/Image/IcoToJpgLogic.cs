using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → JPG.</summary>
public sealed class IcoToJpgLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to JPG";
}
