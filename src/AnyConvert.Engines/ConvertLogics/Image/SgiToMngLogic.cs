using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → MNG.</summary>
public sealed class SgiToMngLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to MNG";
}
