using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital_Management_System.Model
{
    internal class Result<T>
    {
        public bool isSuccess { get; private set; } = false;

        public T? Value { get; private set; }
        public string ErrorMessage { get; private set; } = "Something went wrong!";
        
        public static Result<T> withSuccess(T value)
        {
            Result<T> result = new Result<T>();
            result.isSuccess = true;
            result.Value = value;
            return result;
        }
        public static Result<T> withError(string ErrorMessage = "Something went wrong!")
        {
            Result<T> result = new Result<T>();
            result.isSuccess = false;
            result.ErrorMessage = ErrorMessage;
            return result;
        }

    }

}
