using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → PSD.</summary>
public sealed class CurToPsdLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to PSD";
}
