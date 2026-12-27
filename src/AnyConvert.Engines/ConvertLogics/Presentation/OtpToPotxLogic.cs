using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for OTP → POTX.</summary>
public sealed class OtpToPotxLogic : ConversionPairLogicBase
{
    public override string From => "otp";
    public override string To => "potx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "OTP to POTX";
}
