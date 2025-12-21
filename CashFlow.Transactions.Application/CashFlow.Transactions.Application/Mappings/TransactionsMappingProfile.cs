using AutoMapper;
using CashFlow.Transactions.Application.DTOs;
using CashFlow.Transactions.Domain.Entities;

namespace CashFlow.Transactions.Application.Mappings;

public sealed class TransactionsMappingProfile : Profile
{
    public TransactionsMappingProfile()
    {
        CreateMap<Transaction, TransactionResponseDto>()
            .ForMember(d => d.Id, opt => opt.MapFrom(s => s.Id))
            .ForMember(d => d.Date, opt => opt.MapFrom(s => s.Date))
            .ForMember(d => d.Type, opt => opt.MapFrom(s => (int)s.Type))
            .ForMember(d => d.Amount, opt => opt.MapFrom(s => s.Amount.Amount))
            .ForMember(d => d.Currency, opt => opt.MapFrom(s => s.Amount.Currency))
            .ForMember(d => d.Description, opt => opt.MapFrom(s => s.Description))
            .ForMember(d => d.CategoryCode, opt => opt.MapFrom(s => s.Category.Code))
            .ForMember(d => d.CategoryName, opt => opt.MapFrom(s => s.Category.Name));
    }
}
