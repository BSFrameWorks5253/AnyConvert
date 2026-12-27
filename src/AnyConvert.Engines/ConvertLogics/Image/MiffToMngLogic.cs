using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → MNG.</summary>
public sealed class MiffToMngLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to MNG";
}
