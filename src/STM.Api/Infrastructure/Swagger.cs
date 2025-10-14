using System.Collections.Generic;
using System.Linq;
using NSwag;
using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Contexts;

namespace STM.Api.Infrastructure.Swagger
{
    
    public class RequireSecuritySchemeProcessorAlways : IOperationProcessor
    {
        private readonly string _schemeName;

        public RequireSecuritySchemeProcessorAlways(string schemeName)
        {
            _schemeName = schemeName;
        }

        public bool Process(OperationProcessorContext context)
        {
            
            var hasAttr =
                context.MethodInfo.DeclaringType?.GetCustomAttributes(true)
                    .OfType<OptionalAuthorize>().Any() == true
                || context.MethodInfo.GetCustomAttributes(true)
                    .OfType<OptionalAuthorize>().Any();

            if (!hasAttr)
                return true;

            context.OperationDescription.Operation.Security ??= new List<OpenApiSecurityRequirement>();

            context.OperationDescription.Operation.Security.Add(
                new OpenApiSecurityRequirement
                {
                    {
                        _schemeName,
                        new List<string>()
                    }
                });

            return true;
        }
    }
}
