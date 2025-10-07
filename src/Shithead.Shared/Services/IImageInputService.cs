using Microsoft.AspNetCore.Components.Forms;
using Shithead.Shared.Models;

namespace Shithead.Shared.Services
{
    public interface IImageInputService
    {
        Task<Image> CompressToBase64(InputFileChangeEventArgs args);
    }
}
