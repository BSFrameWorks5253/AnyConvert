using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → HEIC.</summary>
public sealed class CurToHeicLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to HEIC";
}
