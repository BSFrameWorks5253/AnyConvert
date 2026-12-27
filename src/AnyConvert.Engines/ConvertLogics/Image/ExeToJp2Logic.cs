using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Windows program icon (EXE, DLL) → JPEG 2000.</summary>
public sealed class ExeToJp2Logic : ConversionPairLogicBase
{
    public override string From => "exe";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Windows program icon (EXE, DLL) to JPEG 2000";
}
