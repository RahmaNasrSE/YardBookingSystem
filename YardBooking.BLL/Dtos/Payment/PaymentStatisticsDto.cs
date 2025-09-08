using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YardBooking.BLL.Dtos.Payment
{
    public class PaymentStatisticsDto
    {
        public decimal TotalAmount { get; set; }
        public int TotalPayments { get; set; }
        public Dictionary<string, decimal> PaymentsByMethod { get; set; }
        public Dictionary<string, decimal> PaymentsByStatus { get; set; }
    }
}
