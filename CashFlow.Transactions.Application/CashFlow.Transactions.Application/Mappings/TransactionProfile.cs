using AutoMapper;
using CashFlow.Transactions.Application.Commands.RecordTransaction;
using CashFlow.Transactions.Application.DTOs;
using CashFlow.Transactions.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashFlow.Transactions.Application.Mappings
{
    public sealed class TransactionProfile : Profile
    {
        public TransactionProfile()
        {
            CreateMap<TransactionRequestDto, RecordTransactionCommand>();

            CreateMap<Transaction, TransactionResponseDto>()
                .ForMember(dest => dest.Amount,
                    opt => opt.MapFrom(src => src.Amount.Amount))
                .ForMember(dest => dest.Currency,
                    opt => opt.MapFrom(src => src.Amount.Currency))
                .ForMember(dest => dest.Type,
                    opt => opt.MapFrom(src => (int)src.Type))
                .ForMember(dest => dest.CategoryCode,
                    opt => opt.MapFrom(src => src.Category.Code))
                .ForMember(dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category.Name));
        }
    }
}
