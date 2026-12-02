using UnityEngine.AddressableAssets;

namespace Archero.Template.Scripts.Utils
{
    public static class AddressableExtensions
    {
        public static string GetPath(this AssetReference reference)
        {
            return reference?.RuntimeKey?.ToString();
        }
    
        public static bool IsValid(this AssetReference reference)
        {
            return !string.IsNullOrEmpty(reference?.RuntimeKey?.ToString());
        }
    }
}