using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PAM → DPX.</summary>
public sealed class PamToDpxLogic : ConversionPairLogicBase
{
    public override string From => "pam";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PAM to DPX";
}
