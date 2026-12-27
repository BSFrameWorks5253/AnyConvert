using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → GIF.</summary>
public sealed class PamToGifLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "gif";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to GIF";
}
