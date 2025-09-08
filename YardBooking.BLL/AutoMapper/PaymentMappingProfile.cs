using AutoMapper;
using YardBooking.BLL.Dtos.Payment;
using YardBooking.DAL.Data.Models;

namespace YardBooking.BLL.AutoMapper
{
    public class PaymentMappingProfile : Profile
    {
        public PaymentMappingProfile()
        {
            // Payment model -> PaymentDto
            CreateMap<Payment, PaymentDto>();

            // CreatePaymentDto -> Payment model
            CreateMap<CreatePaymentDto, Payment>()
                .ForMember(dest => dest.PaymentID, opt => opt.Ignore())
                .ForMember(dest => dest.Status, opt => opt.Ignore())
                .ForMember(dest => dest.Booking, opt => opt.Ignore());

            // UpdatePaymentDto -> Payment (optional, if needed for patching)
            CreateMap<UpdatePaymentDto, Payment>()
                .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
        }
    }
}
