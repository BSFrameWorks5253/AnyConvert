using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → PAM.</summary>
public sealed class IcnsToPamLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to PAM";
}
