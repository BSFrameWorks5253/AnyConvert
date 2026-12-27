using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → PSB.</summary>
public sealed class MngToPsbLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to PSB";
}
