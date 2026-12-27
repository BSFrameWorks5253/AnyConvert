using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for OBJ → 3MF.</summary>
public sealed class ObjToThreemfLogic : ConversionPairLogicBase
{
    public override string From => "obj";
    public override string To => "3mf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "OBJ to 3MF";
}
