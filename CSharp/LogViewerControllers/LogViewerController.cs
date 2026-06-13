using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using Authentication;
using LogServerCore.Requests;
using LogServerCore.Responses;

namespace LogServer.Controllers
{

    [EnableCors("LogServerCors")]
    public class LogViewerController : ControllerBase
    {
        private const string HASH = "$2a$11$AOLFbrmSh1GzhqoMyxzX4eu3MrFtR3W9fE4ZuUv/hvgnc4sYks9Jy";

        private static ControllerSimpleAuthenticationManager _AuthenticationManager = new ControllerSimpleAuthenticationManager(HASH); 
        public LogViewerController() :base(){
        }/*
        [HttpGet]
        [Route("testLogViewerController/")]
        public ActionResult Test()
        {
            return new ContentResult() {
                Content="hi",
                ContentType="text/html",
            };
        }*/
        [HttpPost]
        [Route(Configurations.Routes.LOG_VIEWER_AUTHENTICATE_WITH_TOKEN)]
        public ActionResult AuthenticateWithToken()
        {
            return _AuthenticationManager.AuthenticateWithToken(Request, Response);
        }
        [HttpPost]
        [Route(Configurations.Routes.LOG_VIEWER_SIGN_IN)]
        public ActionResult SignIn()
        {
            return _AuthenticationManager.SignIn(Request, Response, HttpContext);
        }
        [HttpPost]
        [Route(Configurations.Routes.LOG_VIEWER_GET_ERROR)]
        public ActionResult GetError()
        {
            return _AuthenticationManager.AuthenticatedJsonToJson<GetErrorRequest, GetErrorResponse>(Request , (request) => {
                return new GetErrorResponse(Logger.Instance.GetError(request.Id), 0);
            });
        }
        [HttpPost]
        [Route(Configurations.Routes.LOG_VIEWER_GET_ERROR_IDS)]
        public ActionResult GetErrorIds()
        {
            return _AuthenticationManager.AuthenticatedJsonToJson<GetErrorIdsRequest, GetErrorIdsResponse>(Request, (request) => {
                if (request.SessionId==null)
                    return new GetErrorIdsResponse(Logger.Instance.GetErrorIds(100), 0);
                return new GetErrorIdsResponse(Logger.Instance.GetErrorIdsForSession((long)request.SessionId), 0);
            });
        }
        [HttpPost]
        [Route(Configurations.Routes.LOG_VIEWER_GET_SESSION)]
        public ActionResult GetSession()
        {
            return _AuthenticationManager.AuthenticatedJsonToJson<GetSessionRequest, GetSessionResponse>(Request, (request) => {
                return new GetSessionResponse(Logger.Instance.GetSession(request.Id), 0);
            });
        }
        [HttpPost]
        [Route(Configurations.Routes.LOG_VIEWER_GET_SESSION_IDS)]
        public ActionResult GetSessionIds()
        {
            return _AuthenticationManager.AuthenticatedJsonToJson<GetSessionIdsRequest, GetSessioniDsResponse>(Request, (request) => {
                return new GetSessioniDsResponse(Logger.Instance.GetSessionIds(100), 0);
            });
        }
        [HttpPost]
        [Route(Configurations.Routes.LOG_VIEWER_GET_BREADCRUMB)]
        public ActionResult GetBreadcrumb()
        {
            return _AuthenticationManager.AuthenticatedJsonToJson<GetBreadcrumbRequest, GetBreadcrumbResponse>(Request, (request) => {
                return new GetBreadcrumbResponse(Logger.Instance.GetBreadcrumb(request.Id), 0);
            });
        }
        [HttpPost]
        [Route(Configurations.Routes.LOG_VIEWER_GET_BREADCRUMB_IDS)]
        public ActionResult GetBreadcrumbIds()
        {
            return _AuthenticationManager.AuthenticatedJsonToJson<GetBreadcrumbIdsRequest, GetBreadcrumbIdsResponse>(Request, (request) => {
                return new GetBreadcrumbIdsResponse(Logger.Instance.GetBreadcrumbIdsForSession(request.SessionId), 0);
            });
        }
    }
}