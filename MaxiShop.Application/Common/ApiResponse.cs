using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace MaxiShop.Application.Common
{
    public class ApiResponse
    {
        public HttpStatusCode statusCode {  get; set; }

        public bool IsSuccess { get; set; } = false;

        public object Result { get; set; }

        public string DisplayMessage { get; set; } = "";

        public List<ApiError> Errors { get; set; } = new();
        public List<ApiWarning> Warnings { get; set; } = new(); 

        public void AddError(string errorMessage)
        {
         ApiError error = new ApiError(description: errorMessage);
            Errors.Add(error);
        }
        public void AddWarning(string warningMessage)
        {
          ApiWarning warning = new ApiWarning(description: warningMessage);
            Warnings.Add(warning);
        }
    }
}
