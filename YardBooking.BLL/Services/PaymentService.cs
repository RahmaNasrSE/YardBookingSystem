using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using YardBooking.BLL.Dtos.Payment;
using YardBooking.BLL.IServices;
using YardBooking.DAL.Data.Models;
using YardBooking.DAL.Inerfaces;
using YardBooking.DAL.Interfaces;

namespace YardBooking.BLL.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IMapper _mapper;

        public PaymentService(
            IPaymentRepository paymentRepository,
            IBookingRepository bookingRepository,
            IMapper mapper)
        {
            _paymentRepository = paymentRepository;
            _bookingRepository = bookingRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync()
        {
            var payments = await _paymentRepository.GetAllPaymentsAsync();
            return _mapper.Map<IEnumerable<PaymentDto>>(payments);
        }

        public async Task<PaymentDto> GetPaymentByIdAsync(int id)
        {
            var payment = await _paymentRepository.GetPaymentByIdAsync(id);
            if (payment == null)
                throw new KeyNotFoundException($"Payment with ID {id} not found");

            return _mapper.Map<PaymentDto>(payment);
        }

        public async Task<IEnumerable<PaymentDto>> GetPaymentsByBookingIdAsync(int bookingId)
        {
            var payments = await _paymentRepository.GetPaymentsByBookingIdAsync(bookingId);
            return _mapper.Map<IEnumerable<PaymentDto>>(payments);
        }

        public async Task<PaymentDto> CreatePaymentAsync(CreatePaymentDto paymentDto)
        {
            var booking = await _bookingRepository.GetBookingByIdAsync(paymentDto.BookingID);
            if (booking == null)
                throw new KeyNotFoundException($"Booking with ID {paymentDto.BookingID} not found");

            var payment = _mapper.Map<Payment>(paymentDto);

            payment.PaymentDate = paymentDto.PaymentDate ?? DateTime.Now;
            payment.Status = "Completed";

            var createdPayment = await _paymentRepository.CreatePaymentAsync(payment);
            return _mapper.Map<PaymentDto>(createdPayment);
        }

        public async Task<PaymentDto> UpdatePaymentAsync(int id, UpdatePaymentDto paymentDto)
        {
            var existingPayment = await _paymentRepository.GetPaymentByIdAsync(id);
            if (existingPayment == null)
                throw new KeyNotFoundException($"Payment with ID {id} not found");

            if (paymentDto.Amount.HasValue)
                existingPayment.Amount = paymentDto.Amount.Value;

            if (!string.IsNullOrWhiteSpace(paymentDto.PaymentMethod))
                existingPayment.PaymentMethod = paymentDto.PaymentMethod;

            if (!string.IsNullOrWhiteSpace(paymentDto.Status))
                existingPayment.Status = paymentDto.Status;

            if (!string.IsNullOrWhiteSpace(paymentDto.TransactionID))
                existingPayment.TransactionID = paymentDto.TransactionID;

            var updatedPayment = await _paymentRepository.UpdatePaymentAsync(existingPayment);
            return _mapper.Map<PaymentDto>(updatedPayment);
        }

        public async Task<bool> DeletePaymentAsync(int id)
        {
            var existingPayment = await _paymentRepository.GetPaymentByIdAsync(id);
            if (existingPayment == null)
                throw new KeyNotFoundException($"Payment with ID {id} not found");

            return await _paymentRepository.DeletePaymentAsync(id);
        }

        public async Task<IEnumerable<PaymentDto>> GetPaymentsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var payments = await _paymentRepository.GetPaymentsByDateRangeAsync(startDate, endDate);
            return _mapper.Map<IEnumerable<PaymentDto>>(payments);
        }

        public async Task<decimal> GetTotalPaymentsAmountByBookingIdAsync(int bookingId)
        {
            return await _paymentRepository.GetTotalPaymentsAmountByBookingIdAsync(bookingId);
        }

        public async Task<PaymentStatisticsDto> GetPaymentStatisticsAsync(DateTime? startDate = null, DateTime? endDate = null)
        {
            IEnumerable<Payment> payments;

            if (startDate.HasValue && endDate.HasValue)
                payments = await _paymentRepository.GetPaymentsByDateRangeAsync(startDate.Value, endDate.Value);
            else
                payments = await _paymentRepository.GetAllPaymentsAsync();

            if (!payments.Any())
            {
                return new PaymentStatisticsDto
                {
                    TotalAmount = 0,
                    TotalPayments = 0,
                    PaymentsByMethod = new Dictionary<string, decimal>(),
                    PaymentsByStatus = new Dictionary<string, decimal>()
                };
            }

            var statistics = new PaymentStatisticsDto
            {
                TotalAmount = payments.Sum(p => p.Amount),
                TotalPayments = payments.Count(),
                PaymentsByMethod = payments
                    .GroupBy(p => p.PaymentMethod ?? "Unknown")
                    .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount)),
                PaymentsByStatus = payments
                    .GroupBy(p => p.Status ?? "Unknown")
                    .ToDictionary(g => g.Key, g => g.Sum(p => p.Amount))
            };

            return statistics;
        }

        public async Task<PaymentDto> ProcessPaymentAsync(CreatePaymentDto paymentDto)
        {
            var booking = await _bookingRepository.GetBookingByIdAsync(paymentDto.BookingID);
            if (booking == null)
                throw new KeyNotFoundException($"Booking with ID {paymentDto.BookingID} not found");

            var payment = _mapper.Map<Payment>(paymentDto);
            payment.PaymentDate = paymentDto.PaymentDate ?? DateTime.Now;
            payment.Status = "Completed";

            var createdPayment = await _paymentRepository.CreatePaymentAsync(payment);

            if (createdPayment.Status == "Completed")
            {
                booking.Status = "Paid";
                await _bookingRepository.UpdateBookingAsync(booking);
            }

            return _mapper.Map<PaymentDto>(createdPayment);
        }
    }
}
