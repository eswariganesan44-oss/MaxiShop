using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MaxiShop.Application.ApplicationConstants
{
    public class ApplicationConstant
    {
    }
    public class CommonMessage
    {
        public const string CreateOperationSuccess = "The operation was successful";
        public const string UpdateOperationSuccess = "The operation was successful";
        public const string DeleteOperationSuccess = "The operation was successful";

        public const string CreateOperationFailed = "The operation was failed";
        public const string UpdateOperationFailed = "The operation was failed";
        public const string DeleteOperationFailed = "The operation was failed";

        public const string RecordNotFound = "The Record was not found";
        public const string SystemError = "Something went wrong, please try again later";
    }
}
