using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Windows program icon (EXE, DLL) → PSD.</summary>
public sealed class ExeToPsdLogic : ConversionPairLogicBase
{
    public override string From => "exe";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Windows program icon (EXE, DLL) to PSD";
}
