using WebBanCaPhe.ViewModels;

namespace WebBanCaPhe.Helpers
{
    public interface IVNPayService
    {
        string taoPaymentUrl(HttpContext context, VnPaymentRequestModel model);
        VnPaymentResponseModel paymentExcute(IQueryCollection collection);
    }
}
