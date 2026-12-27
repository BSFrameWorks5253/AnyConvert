using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for OBJ → glTF.</summary>
public sealed class ObjToGltfLogic : ConversionPairLogicBase
{
    public override string From => "obj";
    public override string To => "gltf";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "OBJ to glTF";
}
