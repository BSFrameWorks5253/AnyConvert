using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → JPG.</summary>
public sealed class PfmToJpgLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to JPG";
}
