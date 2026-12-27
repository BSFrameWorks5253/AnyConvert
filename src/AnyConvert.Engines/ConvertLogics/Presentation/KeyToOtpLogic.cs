using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Presentation;

/// <summary>Conversion logic script for Keynote → OTP.</summary>
public sealed class KeyToOtpLogic : ConversionPairLogicBase
{
    public override string From => "key";
    public override string To => "otp";
    public override FormatCategory Category => FormatCategory.Presentation;
    public override string DisplayName => "Keynote to OTP";
}
