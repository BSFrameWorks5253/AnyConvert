using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Windows program icon (EXE, DLL) → MNG.</summary>
public sealed class ExeToMngLogic : ConversionPairLogicBase
{
    public override string From => "exe";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Windows program icon (EXE, DLL) to MNG";
}
