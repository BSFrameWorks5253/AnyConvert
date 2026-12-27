using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for OTP → PPTX.</summary>
public sealed class OtpToPptxLogic : ConversionPairLogicBase
{
    public override string From => "otp";
    public override string To => "pptx";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "OTP to PPTX";
}
