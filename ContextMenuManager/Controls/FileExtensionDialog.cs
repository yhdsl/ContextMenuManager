using BluePointLilac.Controls;
using BluePointLilac.Methods;
using ContextMenuManager.Methods;
using System;
using System.Linq;

namespace ContextMenuManager.Controls
{
    sealed class FileExtensionDialog : SelectDialog
    {
        public string Extension
        {
            get => Selected.Trim();
            set => Selected = value?.Trim();
        }

        public FileExtensionDialog(string[] candidateList = null)
        {
            this.CanEdit = true;
            this.Title = AppString.Dialog.SelectExtension;
            try
            {
                this.Items = (candidateList ?? CustomExtensionNavigation.GetExtensions())
                    .Select(extension => extension.Substring(1)).ToArray();
            }
            catch(Exception ex) when(CustomExtensionNavigation.IsRegistryReadError(ex))
            {
                this.Items = new string[0];
            }
        }

        protected override bool RunDialog(IntPtr hwndOwner)
        {
            bool flag = base.RunDialog(hwndOwner);
            if(flag)
            {
                string extension = ObjectPath.RemoveIllegalChars(this.Extension);
                int index = extension.LastIndexOf('.');
                if(index >= 0) this.Extension = extension.Substring(index);
                else this.Extension = $".{extension}";
            }
            return flag;
        }
    }
}
