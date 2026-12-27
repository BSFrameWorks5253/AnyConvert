using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for OBJ → STL.</summary>
public sealed class ObjToStlLogic : ConversionPairLogicBase
{
    public override string From => "obj";
    public override string To => "stl";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "OBJ to STL";
}
