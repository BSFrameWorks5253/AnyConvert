using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → PNG.</summary>
public sealed class PamToPngLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "png";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to PNG";
}
