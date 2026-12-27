using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for OTP → POTM.</summary>
public sealed class OtpToPotmLogic : ConversionPairLogicBase
{
    public override string From => "otp";
    public override string To => "potm";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "OTP to POTM";
}
