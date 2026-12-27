using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → JPG.</summary>
public sealed class MngToJpgLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to JPG";
}
