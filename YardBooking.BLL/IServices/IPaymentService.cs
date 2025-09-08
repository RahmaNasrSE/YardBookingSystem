using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YardBooking.BLL.Dtos.Payment;

namespace YardBooking.BLL.IServices
{
    public interface IPaymentService
    {
        Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync();
        Task<PaymentDto> GetPaymentByIdAsync(int id);
        Task<IEnumerable<PaymentDto>> GetPaymentsByBookingIdAsync(int bookingId);
        Task<PaymentDto> CreatePaymentAsync(CreatePaymentDto paymentDto);
        Task<PaymentDto> UpdatePaymentAsync(int id, UpdatePaymentDto paymentDto);
        Task<bool> DeletePaymentAsync(int id);
        Task<IEnumerable<PaymentDto>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<decimal> GetTotalPaymentsAmountByBookingIdAsync(int bookingId);
        Task<PaymentStatisticsDto> GetPaymentStatisticsAsync(DateTime? startDate = null, DateTime? endDate = null);
        Task<PaymentDto> ProcessPaymentAsync(CreatePaymentDto paymentDto);
    }
}
