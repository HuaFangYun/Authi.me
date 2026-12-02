using Microsoft.Maui.Controls;

namespace Authi.App.Maui.Extensions
{
    public static class ResourceDictionaryExt
    {
        public static ResourceDictionary Merge<T>(this ResourceDictionary resources) where T : ResourceDictionary, new()
        {
            resources.MergedDictionaries.Add(new T());
            return resources;
        }
    }
}
