using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSET_MANAGEMENT.Application
{
    public class ApiResponse<T> 
    {
        public int Statuscode { get; set; }
        public string Message { get; set; }
        public T? Data { get; set; }

        public ApiResponse(int statuscode ,string msg , T data = default)
        {
            Statuscode = statuscode;
            Message = msg;
            Data = data;
        }
    }
}
