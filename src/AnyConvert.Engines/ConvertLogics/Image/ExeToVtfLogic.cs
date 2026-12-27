using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Windows program icon (EXE, DLL) → Valve Texture (VTF).</summary>
public sealed class ExeToVtfLogic : ConversionPairLogicBase
{
    public override string From => "exe";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Windows program icon (EXE, DLL) to Valve Texture (VTF)";
}
