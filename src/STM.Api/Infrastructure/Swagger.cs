using System.Collections.Generic;
using System.Linq;
using NSwag;
using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Contexts;

namespace STM.Api.Infrastructure.Swagger
{
    /// <summary>
    /// Chỉ ép Swagger hiển thị khóa cho API có [RequireJwtInSwagger]
    /// </summary>
    public class RequireSecuritySchemeProcessorAlways : IOperationProcessor
    {
        private readonly string _schemeName;

        public RequireSecuritySchemeProcessorAlways(string schemeName)
        {
            _schemeName = schemeName;
        }

        public bool Process(OperationProcessorContext context)
        {
            // 🔹 Chỉ áp dụng nếu action hoặc controller có attribute [RequireJwtInSwagger]
            var hasAttr =
                context.MethodInfo.DeclaringType?.GetCustomAttributes(true)
                    .OfType<OptionalJWT>().Any() == true
                || context.MethodInfo.GetCustomAttributes(true)
                    .OfType<OptionalJWT>().Any();

            if (!hasAttr)
                return true; // bỏ qua API không có attribute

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
