using BSS;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;


public class Authentication : ControllerBase
{
    //private readonly ICacheUserToken _cacheUserToken;
    public Result ResultCheckToken = null;
    public UserToken userToken = new UserToken();
    public bool checkIsOwner = false;
    //public string Lang;
    public StepDurations step;
    public int isDomain = 1;
    public Authentication(IHttpContextAccessor httpContextAccessor)
    {
        ResultCheckToken = CacheUserToken.GetResultUserToken(out userToken, httpContextAccessor.HttpContext);
        isDomain = httpContextAccessor.HttpContext.Request.Query["IsDomain"].ObjToString().ToNumber(1);
        step = new StepDurations();
        step.Start();
    }
}