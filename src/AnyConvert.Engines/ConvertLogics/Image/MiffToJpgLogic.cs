using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → JPG.</summary>
public sealed class MiffToJpgLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to JPG";
}
