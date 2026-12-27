using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Windows program icon (EXE, DLL) → Sun Raster.</summary>
public sealed class ExeToRasLogic : ConversionPairLogicBase
{
    public override string From => "exe";
    public override string To => "ras";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Windows program icon (EXE, DLL) to Sun Raster";
}
