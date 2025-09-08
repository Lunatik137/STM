using iText.Html2pdf;
using iText.StyledXmlParser.Css.Media;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Routing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace STM.Services
{
    public interface ITemplateService
    {
        Task<string> RenderAsync<TViewModel>(string templateFileName, TViewModel viewModel);
        public string Print(string html, out string _path, out MemoryStream memoryStream);
    }


    public interface ITemplateSingleTonService
    {
        Task<string> RenderAsync<TViewModel>(string templateFileName, TViewModel viewModel);
    }

    public class TemplateService : ITemplateService,ITemplateSingleTonService
    {
        private IRazorViewEngine _viewEngine;
        private readonly IServiceProvider _serviceProvider;
        private readonly ITempDataProvider _tempDataProvider;
        //private readonly ILogger<TemplateService> _logger;

        public TemplateService
        (
            IRazorViewEngine viewEngine,
            IServiceProvider serviceProvider,
            ITempDataProvider tempDataProvider
        //ILogger<TemplateService> logger
        )
        {
            _viewEngine = viewEngine;
            _serviceProvider = serviceProvider;
            _tempDataProvider = tempDataProvider;
            //_logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<string> RenderAsync<TViewModel>(string filename, TViewModel viewModel)
        {
            var httpContext = new DefaultHttpContext
            {
                RequestServices = _serviceProvider
            };

            var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());

            await using var outputWriter = new StringWriter();
            var viewResult = _viewEngine.FindView(actionContext, filename, false);
            var viewDictionary = new ViewDataDictionary<TViewModel>(new EmptyModelMetadataProvider(), new ModelStateDictionary())
            {
                Model = viewModel
            };

            var tempDataDictionary = new TempDataDictionary(httpContext, _tempDataProvider);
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
                //_logger.LogError(ex, "Không thể hiển thị HTML do lỗi!!");
                Ultils.AddErrorLog(ex.Message + $". Inner: {ex.InnerException}. Stacktrace: {ex.StackTrace}");
                return string.Empty;
            }
        }

        public string Print(string html, out string _path, out MemoryStream memoryStream)
        {
            _path = null;
            memoryStream = new MemoryStream();


            try
            {
                //var Renderer = new ChromePdfRenderer(); // Instantiates Chrome Renderer
                //var pdf = Renderer.RenderHtmlAsPdf(html);
                //memoryStream = pdf.Stream;
                //C2:
                var stream = new MemoryStream();
                HtmlConverter.ConvertToPdf(html, stream, new ConverterProperties().SetMediaDeviceDescription(new MediaDeviceDescription(iText.StyledXmlParser.Css.Media.MediaType.ALL)));
                memoryStream = new MemoryStream(stream.ToArray());



            }
            catch (Exception ex)
            {
                return ex.Message;
            }
            finally
            {
            }
            return "";
        }
    }
}
