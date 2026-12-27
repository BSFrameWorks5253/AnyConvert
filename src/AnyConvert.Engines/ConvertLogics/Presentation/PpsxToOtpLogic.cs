using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPSX → OTP.</summary>
public sealed class PpsxToOtpLogic : ConversionPairLogicBase
{
    public override string From => "ppsx";
    public override string To => "otp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPSX to OTP";
}
