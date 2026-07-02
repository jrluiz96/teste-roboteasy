using FluentValidation;
using MediatR;
using RoboteasyChat.Application.Common.Behaviors;
using RoboteasyChat.Application.Common.Responses;

namespace RoboteasyChat.Application.UnitTests.Common.Behaviors;

public sealed class ValidationBehaviorTests
{
    private sealed record SampleRequest(string? Value) : IRequest<ResponseBase>;

    private sealed class SampleRequestValidator : AbstractValidator<SampleRequest>
    {
        public SampleRequestValidator()
        {
            RuleFor(x => x.Value).NotEmpty();
        }
    }

    [Fact]
    public async Task Should_Return_Unprocessable_When_Validation_Fails()
    {
        var behavior = new ValidationBehavior<SampleRequest, ResponseBase>([new SampleRequestValidator()]);

        var response = await behavior.Handle(
            new SampleRequest(null),
            () => Task.FromResult<ResponseBase>(new OkResponse<string>("should not be reached")),
            CancellationToken.None);

        response.Should().BeOfType<UnprocessableResponse>();
    }

    [Fact]
    public async Task Should_Call_Next_When_Validation_Succeeds()
    {
        var behavior = new ValidationBehavior<SampleRequest, ResponseBase>([new SampleRequestValidator()]);

        var response = await behavior.Handle(
            new SampleRequest("valid"),
            () => Task.FromResult<ResponseBase>(new OkResponse<string>("ok")),
            CancellationToken.None);

        response.Should().BeOfType<OkResponse<string>>();
    }
}
