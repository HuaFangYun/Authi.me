using Microsoft.UI.Xaml;

namespace Authi.App.WinUI.Converters
{
    public partial class ConvertersDictionary : ResourceDictionary
    {
        public ConvertersDictionary()
        {
            this["EnumToBool"] = new EnumToBoolConverter();
            this["EnumToVisibility"] = new EnumToVisibilityConverter();
            this["Inverse"] = new InverseConverter();
            this["StringIsNotNullOrEmptyToBool"] = new StringIsNotNullOrEmptyToBoolConverter();
            this["StringIsNotNullOrEmptyToVisibility"] = new StringIsNotNullOrEmptyToVisibilityConverter();
            this["SyncStatusToColor"] = new SyncStatusToColorConverter();
            this["SyncStatusToTitle"] = new SyncStatusToTitleConverter();
        }
    }
}
