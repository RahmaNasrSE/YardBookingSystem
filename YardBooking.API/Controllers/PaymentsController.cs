using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using YardBooking.BLL.Dtos.Payment;
using YardBooking.BLL.IServices;

namespace YardBooking.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentsController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        // GET: api/Payments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> GetPayments()
        {
            var payments = await _paymentService.GetAllPaymentsAsync();
            return Ok(payments);
        }

        // GET: api/Payments/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentDto>> GetPayment(int id)
        {
            var payment = await _paymentService.GetPaymentByIdAsync(id);

            if (payment == null)
                return NotFound();

            return Ok(payment);
        }

        // GET: api/Payments/booking/5
        [HttpGet("booking/{bookingId}")]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> GetPaymentsByBookingId(int bookingId)
        {
            var payments = await _paymentService.GetPaymentsByBookingIdAsync(bookingId);
            return Ok(payments);
        }

        // POST: api/Payments
        [HttpPost]
        public async Task<ActionResult<PaymentDto>> CreatePayment(CreatePaymentDto paymentDto)
        {
            try
            {
                var createdPayment = await _paymentService.CreatePaymentAsync(paymentDto);
                return CreatedAtAction(nameof(GetPayment), new { id = createdPayment.PaymentID }, createdPayment);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT: api/Payments/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePayment(int id, UpdatePaymentDto paymentDto)
        {
            try
            {
                var updatedPayment = await _paymentService.UpdatePaymentAsync(id, paymentDto);
                return Ok(updatedPayment);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE: api/Payments/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePayment(int id)
        {
            var result = await _paymentService.DeletePaymentAsync(id);

            if (!result)
                return NotFound();

            return NoContent();
        }

        // GET: api/Payments/statistics
        [HttpGet("statistics")]
        public async Task<ActionResult<PaymentStatisticsDto>> GetPaymentStatistics(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            var statistics = await _paymentService.GetPaymentStatisticsAsync(startDate, endDate);
            return Ok(statistics);
        }

        // POST: api/Payments/process
        [HttpPost("process")]
        public async Task<ActionResult<PaymentDto>> ProcessPayment(CreatePaymentDto paymentDto)
        {
            try
            {
                var processedPayment = await _paymentService.ProcessPaymentAsync(paymentDto);
                return Ok(processedPayment);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // GET: api/Payments/daterange
        [HttpGet("daterange")]
        public async Task<ActionResult<IEnumerable<PaymentDto>>> GetPaymentsByDateRange(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            var payments = await _paymentService.GetPaymentsByDateRangeAsync(startDate, endDate);
            return Ok(payments);
        }

        // GET: api/Payments/booking/5/total
        [HttpGet("booking/{bookingId}/total")]
        public async Task<ActionResult<decimal>> GetTotalPaymentsByBookingId(int bookingId)
        {
            var total = await _paymentService.GetTotalPaymentsAmountByBookingIdAsync(bookingId);
            return Ok(total);
        }
    }
}
