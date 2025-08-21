using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;

public class EvenConstraint : IRouteConstraint
{
    public bool Match(HttpContext httpContext, IRouter route, string routeKey, RouteValueDictionary values, RouteDirection routeDirection)
    {
        if (httpContext == null || route == null || values == null || string.IsNullOrEmpty(routeKey))
        {
            return false;
        }

        if(int.TryParse(values[routeKey]?.ToString(), out int intValue))
        {
            return intValue % 2 == 0;
        }
        return false;
    }
}      