using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace RepuestosTech.Web.Helpers;

//Si el Web API esta apagado, HttpClient lanza HttpRequestException
public class ErrorApiFilter(IModelMetadataProvider metadata) : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is not HttpRequestException) return;

        context.Result = new ViewResult
        {
            ViewName = "ErrorApi",
            ViewData = new ViewDataDictionary(metadata, context.ModelState)
        };
        context.ExceptionHandled = true;
    }
}
