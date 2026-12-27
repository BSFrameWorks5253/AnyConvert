using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICNS → PSD.</summary>
public sealed class IcnsToPsdLogic : ConversionPairLogicBase
{
    public override string From => "icns";
    public override string To => "psd";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICNS to PSD";
}
