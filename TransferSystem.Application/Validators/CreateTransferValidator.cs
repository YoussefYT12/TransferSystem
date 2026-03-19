using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;
using TransferSystem.Application.Command;

namespace TransferSystem.Application.Validators
{
    public class CreateTransferValidator : AbstractValidator<CreateTransferCommand>
    {
        public CreateTransferValidator()
        {
            RuleFor(x => x.Events)
                .NotEmpty().WithMessage("Events list cannot be empty");

            RuleForEach(x => x.Events).ChildRules(events =>
            {
                events.RuleFor(e => e.EventId)
                    .NotEmpty().WithMessage("EventId is required");

                events.RuleFor(e => e.StationId)
                    .NotEmpty().WithMessage("StationId is required");

                events.RuleFor(e => e.Amount)
                    .GreaterThanOrEqualTo(0).WithMessage("Amount must be >= 0");

                events.RuleFor(e => e.CreatedAt)
                    .NotEmpty().WithMessage("CreatedAt is required");
            });
        }
    }
}
