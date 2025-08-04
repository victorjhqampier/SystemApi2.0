using Application.Adapters.Internals;
using Domain.Exceptions;

/* ********************************************************************************************************          
# * Copyright © 2025 Arify Labs - All rights reserved.   
# * 
# * Info                  : System API Template.
# *
# * By                    : Victor Jhampier Caxi Maquera
# * Email/Mobile/Phone    : victorjhampier@gmail.com | 968991*14
# *
# * Creation date         : 03/08/2025
# * 
# **********************************************************************************************************/

namespace Application.Helpers;

public static class EasyResponseHelper
{
    public static ResponseInternalAdapter EasyInternalErrorRespond(int nErrorCode, int nStatusCode = 500)
    {
        return new ResponseInternalAdapter()
        {            
            StatusCode = nStatusCode,            
            Errors = new List<FieldErrorInternalAdapter>()
            {
                new FieldErrorInternalAdapter
                {
                    Status_code = nErrorCode.ToString(),
                    Message = MessageException.GetErrorByCode(nErrorCode)
                }
            }
        };
    }
    public static ResponseInternalAdapter EasyListErrorRespond(List<FieldErrorInternalAdapter> errorList, int nStatusCode = 400)
    {
        return new ResponseInternalAdapter() {            
            StatusCode = nStatusCode,
            Errors = errorList
        };
    }
    public static ResponseInternalAdapter EasyEmptyRespond(int statusCode = 204)
    {
        return new ResponseInternalAdapter() {            
            StatusCode = statusCode
        };
    }
    public static ResponseInternalAdapter EasySuccessRespond(dynamic dataResponse)
    {
        return new ResponseInternalAdapter()
        {            
            StatusCode = 200,
            Response = dataResponse
        };
    }

    public static T EasySuccessRespond<T>(dynamic dataResponse) where T : ResponseInternalAdapter, new()
    {
        var result = new T();        
        result.StatusCode = 200;

        var newProp = typeof(T).GetProperties()
            .Where(prop => prop.Name != "statusCode" && prop.Name != "errors")
            .FirstOrDefault();

        if (newProp != null) newProp.SetValue(result, dataResponse);

        return result;
    }
}
