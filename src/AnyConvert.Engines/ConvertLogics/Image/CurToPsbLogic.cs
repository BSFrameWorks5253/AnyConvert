using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → PSB.</summary>
public sealed class CurToPsbLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to PSB";
}
