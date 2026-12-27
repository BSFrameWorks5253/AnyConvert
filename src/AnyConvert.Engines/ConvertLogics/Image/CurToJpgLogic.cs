using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → JPG.</summary>
public sealed class CurToJpgLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to JPG";
}
