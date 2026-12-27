using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for OTP → PPSX.</summary>
public sealed class OtpToPpsxLogic : ConversionPairLogicBase
{
    public override string From => "otp";
    public override string To => "ppsx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "OTP to PPSX";
}
