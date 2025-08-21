using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

public class OddConstraint : IRouteConstraint
{
    public bool Match(HttpContext? httpContext, IRouter? route, string routeKey,
                      RouteValueDictionary values, RouteDirection routeDirection)
    {
        if (values[routeKey] != null &&
            int.TryParse(values[routeKey].ToString(), out int intValue))
        {
            return intValue % 2 != 0; 
        }
        return false;
    }
}
