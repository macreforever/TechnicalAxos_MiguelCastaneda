using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Media;

namespace TechnicalAxos_MiguelCastaneda.Services
{
    public class PhotoPickerService: IPhotoPickerService
    {
        public async Task<string?> PickPhotoAsync()
        {
            try
            {
                var result = await FilePicker.Default.PickAsync(new PickOptions
                {
                    PickerTitle = "Select an image",
                    FileTypes = FilePickerFileType.Images
                });

                return result?.FullPath;
            }
            catch
            {
                return null;
            }
        }
    }
}
