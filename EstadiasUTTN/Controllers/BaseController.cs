using EstadiasUTTN.Models;
using EstadiasUTTN.ViewModel;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
public class BaseController : Controller
{
    protected override void OnActionExecuting(ActionExecutingContext filterContext)
    {
        DBConnection db = new DBConnection();
        var carreras = db.GetCarrera(); 
        ViewBag.Carreras = carreras;
        base.OnActionExecuting(filterContext);
    }
}