using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Windows program icon (EXE, DLL) → GIMP (XCF).</summary>
public sealed class ExeToXcfLogic : ConversionPairLogicBase
{
    public override string From => "exe";
    public override string To => "xcf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Windows program icon (EXE, DLL) to GIMP (XCF)";
}
