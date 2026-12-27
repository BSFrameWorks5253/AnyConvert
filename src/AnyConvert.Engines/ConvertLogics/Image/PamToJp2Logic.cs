using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → JPEG 2000.</summary>
public sealed class PamToJp2Logic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to JPEG 2000";
}
