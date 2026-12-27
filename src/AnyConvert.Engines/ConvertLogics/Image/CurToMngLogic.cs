using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → MNG.</summary>
public sealed class CurToMngLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "mng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to MNG";
}
