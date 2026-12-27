using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for PPTX → OTP.</summary>
public sealed class PptxToOtpLogic : ConversionPairLogicBase
{
    public override string From => "pptx";
    public override string To => "otp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "PPTX to OTP";
}
