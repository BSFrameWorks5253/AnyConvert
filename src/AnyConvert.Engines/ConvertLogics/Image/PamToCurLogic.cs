using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → CUR.</summary>
public sealed class PamToCurLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to CUR";
}
