using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using JSON;
using Logging_ClientFriendly.Messages;

namespace LogServer.Controllers
{
    //[FeatureGate(Features.LogServer)]
    [EnableCors("LogServerCors")]
    public class LoggerController : ControllerBase
    {
        public LoggerController() :base(){ 
        
        }
        [HttpPost]
        [Route(Configurations.Routes.LOG_SERVER_LOG_ERROR)]
        [RequestSizeLimit(1000000)]
        public ActionResult Error()
        {
            string body = new StreamReader(Request.Body).ReadToEnd();
            LoggedError loggedError = Json.Deserialize<LoggedError>(body);
            Logger.Instance.Log(loggedError);
            return Ok();
        }
        [HttpPost]
        [Route(Configurations.Routes.LOG_SERVER_LOG_SESSION)]
        [RequestSizeLimit(100000)]
        public ActionResult LogSession()
        {
            string body = new StreamReader(Request.Body).ReadToEnd();
            LoggedSession loggedSession = Json.Deserialize<LoggedSession>(body);
            long sessionId = Logger.Instance.Log(loggedSession);
            return new ContentResult
            {
                ContentType = "application/json",
                Content = sessionId.ToString()
            };
        }
        [HttpPost]
        [Route(Configurations.Routes.LOG_SERVER_LOG_BREADCRUMB)]
        [RequestSizeLimit(100000)]
        public ActionResult LogBreadcrumb()
        {
            string body = new StreamReader(Request.Body).ReadToEnd();
            Breadcrumb breadcrumb = Json.Deserialize<Breadcrumb>(body);
            Logger.Instance.Log(breadcrumb);
            return Ok();
        }
        [HttpGet]
        [Route("testLogger/")]
        public ContentResult Test()
        {
            return new ContentResult
            {
                ContentType = "text/html",
                Content = "Hi"
            };
        }
    }
}