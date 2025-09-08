using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using System.IO;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.DependencyInjection;

namespace STM.Ultilities
{
    public static class RenderRazor
    {
        public static async Task<string> RenderToStringAsync<TViewModel>(IServiceProvider _service, string filename, TViewModel viewModel)
        {
            var httpContext = new DefaultHttpContext
            {
                RequestServices = _service.CreateScope().ServiceProvider
            };
            var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());
            //var serviceProvider = httpContext.HttpContext.RequestServices;
            var razorViewEngine = _service.CreateScope().ServiceProvider.GetService(typeof(IRazorViewEngine)) as IRazorViewEngine;
            var tempDataProvider = _service.CreateScope().ServiceProvider.GetService(typeof(ITempDataProvider)) as ITempDataProvider;

            var serviceCollection = new Microsoft.Extensions.DependencyInjection.ServiceCollection();
            //var abc = serviceCollection.get
            await using var outputWriter = new StringWriter();

            var viewResult = razorViewEngine.FindView(actionContext, filename, false);
            var viewDictionary = new ViewDataDictionary<TViewModel>(new EmptyModelMetadataProvider(), new ModelStateDictionary())
            {
                Model = viewModel
            };

            var tempDataDictionary = new TempDataDictionary(httpContext, tempDataProvider);
            if (!viewResult.Success)
            {
                throw new KeyNotFoundException(
                    $"Không thể hiển thị html, file mẫu {filename} không tồn tại");
            }

            try
            {
                var viewContext = new ViewContext(actionContext, viewResult.View, viewDictionary,
                    tempDataDictionary, outputWriter, new HtmlHelperOptions());

                await viewResult.View.RenderAsync(viewContext);
                return outputWriter.ToString();
            }
            catch (Exception ex)
            {
                Ultils.AddErrorLog(ex.Message + $". Inner: {ex.InnerException}. Stacktrace: {ex.StackTrace}");
                return string.Empty;
            }
        }
    }
}
