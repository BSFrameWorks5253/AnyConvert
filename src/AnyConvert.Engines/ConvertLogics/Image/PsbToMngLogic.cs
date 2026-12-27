using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PSB → MNG.</summary>
public sealed class PsbToMngLogic : ConversionPairLogicBase
{
    public override string From => "psb";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PSB to MNG";
}
