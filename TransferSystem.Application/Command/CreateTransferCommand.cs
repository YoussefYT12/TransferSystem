using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using TransferSystem.Application.Dto;
using TransferSystem.Application.Result;

namespace TransferSystem.Application.Command
{
    public class CreateTransferCommand : IRequest<TransferResult>
    {
        public List<TransferEventDto> Events { get; set; }

    }
}
