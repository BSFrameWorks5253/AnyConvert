using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Windows program icon (EXE, DLL) → XBM.</summary>
public sealed class ExeToXbmLogic : ConversionPairLogicBase
{
    public override string From => "exe";
    public override string To => "xbm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Windows program icon (EXE, DLL) to XBM";
}
