using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → QOI.</summary>
public sealed class PamToQoiLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "qoi";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to QOI";
}
