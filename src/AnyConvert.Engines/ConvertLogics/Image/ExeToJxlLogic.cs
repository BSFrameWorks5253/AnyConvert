using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Windows program icon (EXE, DLL) → JPEG XL.</summary>
public sealed class ExeToJxlLogic : ConversionPairLogicBase
{
    public override string From => "exe";
    public override string To => "jxl";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Windows program icon (EXE, DLL) to JPEG XL";
}
