using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → ICO.</summary>
public sealed class CurToIcoLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "ico";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to ICO";
}
