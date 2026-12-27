using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for OTP → PPSM.</summary>
public sealed class OtpToPpsmLogic : ConversionPairLogicBase
{
    public override string From => "otp";
    public override string To => "ppsm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "OTP to PPSM";
}
