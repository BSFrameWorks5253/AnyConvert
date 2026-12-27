using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for OTP → PDF.</summary>
public sealed class OtpToPdfLogic : ConversionPairLogicBase
{
    public override string From => "otp";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "OTP to PDF";
}
