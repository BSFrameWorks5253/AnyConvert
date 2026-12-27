using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for WBMP → PAM.</summary>
public sealed class WbmpToPamLogic : ConversionPairLogicBase
{
    public override string From => "wbmp";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "WBMP to PAM";
}
