using Microsoft.Maui.Controls;

namespace Authi.App.Maui.Converters
{
    public class ConvertersDictionary : ResourceDictionary
    {
        public ConvertersDictionary()
        {
            this["EnumToBool"] = new EnumToBoolConverter();
            this["Inverse"] = new InverseConverter();
            this["InverseEnumToBool"] = new InverseEnumToBoolConverter();
            this["StringIsNotNullOrEmptyToBool"] = new StringIsNotNullOrEmptyToBoolConverter();
            this["SyncStatusToColor"] = new SyncStatusToColorConverter();
            this["SyncStatusToTitle"] = new SyncStatusToTitleConverter();
        }
    }
}
