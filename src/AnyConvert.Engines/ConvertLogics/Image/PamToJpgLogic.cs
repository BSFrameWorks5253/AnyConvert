using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → JPG.</summary>
public sealed class PamToJpgLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to JPG";
}
