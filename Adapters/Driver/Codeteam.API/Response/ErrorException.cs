using System;
using System.Collections.Generic;
using System.Net;
using System.Text.Json.Serialization;

namespace Codeteam.API.Response
{
    public class ErrorException : Exception
    {
        [JsonPropertyName("error")]
        public ICollection<Error> Errors { get; set; }
        public ErrorException(string message, Exception innerException) : base(message, innerException)
        {
            Errors = new List<Error>();
            var error = new Error();
            error.Code = ((int)HttpStatusCode.BadRequest).ToString();
            error.Message=innerException?.Message ?? message;
            Errors.Add(error);
        }
    }
}
