using QRCoder;

namespace Shithead.Shared.Services
{
    public class GenerateQRCodeService : IGenerateQRCodeService
    {
        public string GenerateQRCode(string url)
        {
            using (QRCodeGenerator qrGenerator = new())
            {
                // Generate the QR code as a PNG image
                QRCodeData qRCodeData = qrGenerator.CreateQrCode(url, QRCoder.QRCodeGenerator.ECCLevel.Q);

                // Generate base64 from QR code data
                Base64QRCode qRCode = new(qRCodeData);
                return $"data:image/png;base64,{qRCode.GetGraphic(20)}";
            }
        }
    }
}
