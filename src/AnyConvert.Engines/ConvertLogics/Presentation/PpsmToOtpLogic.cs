using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPSM → OTP.</summary>
public sealed class PpsmToOtpLogic : ConversionPairLogicBase
{
    public override string From => "ppsm";
    public override string To => "otp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPSM to OTP";
}
