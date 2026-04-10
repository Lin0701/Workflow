using MediatR;
using Newtonsoft.Json;
using NJsonSchema.Converters;
using System.Runtime.Serialization;

namespace Workflow.Application.Commands
{
    [JsonConverter(typeof(JsonInheritanceConverter), "discriminator")]
    [KnownType(typeof(ApproveFormCommand))]
    [KnownType(typeof(CancelFormCommand))]
    [KnownType(typeof(ReturnFormCommand))]
    [KnownType(typeof(RejectFormCommand))]
    [KnownType(typeof(ApplyFormCommand))]
    public abstract class ReviewFormInstanceCommand : IRequest<bool>
    {
        public string FormInstanceId { get; set; } = null!;
        public string ApproverId { get; set; } = null!;
        public string subStageId { get; set; } = null!;
    }

    public class ApproveFormCommand : ReviewFormInstanceCommand 
    {
        public string Comment { get; set; } = null!;
    }

    public class CancelFormCommand : ReviewFormInstanceCommand 
    {
        public string Comment { get; set; } = null!;
    }

    public class ReturnFormCommand : ReviewFormInstanceCommand 
    {
        public string Comment { get; set; } = null!;
        public int ReturnType { get; set; }
    }

    public class RejectFormCommand : ReviewFormInstanceCommand 
    {
        public string Comment { get; set; } = null!;
    }

    public class ApplyFormCommand : ReviewFormInstanceCommand
    {
        public string Comment { get; set; } = null!;
    }
}

