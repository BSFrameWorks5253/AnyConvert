using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for OTP → PPTM.</summary>
public sealed class OtpToPptmLogic : ConversionPairLogicBase
{
    public override string From => "otp";
    public override string To => "pptm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "OTP to PPTM";
}
