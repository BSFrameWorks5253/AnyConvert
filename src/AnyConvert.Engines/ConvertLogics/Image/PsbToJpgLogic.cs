using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → JPG.</summary>
public sealed class PsbToJpgLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to JPG";
}
