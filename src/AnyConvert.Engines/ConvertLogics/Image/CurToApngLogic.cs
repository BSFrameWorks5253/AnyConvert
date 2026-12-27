using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → APNG.</summary>
public sealed class CurToApngLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "apng";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to APNG";
}
